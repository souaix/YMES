using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Npgsql;
using YMes.Api.Quality;

// This is an isolated, synthetic host, not the product login or cookie configuration.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Development" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Pooling=false"));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => {
    o.Cookie.Name = "qc-synthetic-cookie";
    o.Cookie.SecurePolicy = CookieSecurePolicy.None;
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
});
builder.Services.AddAuthorization();
builder.Services.AddControllers().AddApplicationPart(typeof(Qc101Controller).Assembly);
await using var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization();
app.MapGet("/__synthetic/signin/{identity}", async (HttpContext ctx, string identity) => {
    Claim[] claims = identity switch {
        "valid" => [new(ClaimTypes.NameIdentifier, "QA-A"), new(ClaimTypes.Name, "QA-ALIAS")],
        "blank" => [new(ClaimTypes.NameIdentifier, "   "), new(ClaimTypes.Name, "QA-ALIAS")],
        "name-only" => [new(ClaimTypes.Name, "QA-ALIAS")],
        "missing" => [new("qa", "authenticated-without-name")],
        _ => throw new InvalidOperationException("unexpected test identity")
    };
    await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
});
app.MapGet("/__synthetic/signout", async (HttpContext ctx) => await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme));
app.MapGet("/__synthetic/state", () => Results.Json(new {
    QC101 = new { Qc101Repository.Reads, Qc101Repository.Writes, Qc101Repository.LastActor },
    QC102 = new { Qc102Repository.Reads, Qc102Repository.Writes, Qc102Repository.LastActor },
    QC107 = new { Qc107Repository.Reads, Qc107Repository.Writes, Qc107Repository.LastActor },
    QC108 = new { Qc108Repository.Reads, Qc108Repository.Writes, Qc108Repository.LastActor }
}));
app.MapGet("/", () => Results.Content(File.ReadAllText(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../index.html"))), "text/html; charset=utf-8"));
app.MapControllers().RequireAuthorization();
await app.StartAsync();
try {
    var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (args.SequenceEqual(["--browser"])) {
        Console.WriteLine($"SYNTHETIC BROWSER HOST {address} (loopback only; no database)");
        await app.WaitForShutdownAsync();
        return;
    }
    if (args.Length != 0) throw new ArgumentException("Use no arguments for assertions or --browser for the isolated test page.");
    var clients = new Dictionary<string, HttpClient>();
    foreach (string identity in new[] { "anonymous", "valid", "blank", "name-only", "missing" }) {
        var client = new HttpClient(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false, CookieContainer = new CookieContainer() }) { BaseAddress = address };
        clients.Add(identity, client);
        if (identity != "anonymous") {
            using var signedIn = await client.GetAsync("/__synthetic/signin/" + identity);
            if (signedIn.StatusCode != HttpStatusCode.OK) throw new Exception("synthetic sign-in failed");
        }
    }
    const string a = "/api/qc/sampling-tables", b = "/api/qc/sampling-1916", c = "/api/qc/attribute-rule-bases", d = "/api/qc/rule-bases";
    string ver = "?issueState=0&version=" + new string('a', 64);
    var groups = new[] {
        new Group("QC101", new { samplingTable = "QA", minNum = 1, maxNum = 2, sampleNum = 1, rejectNum = 0, sourceSamplingTable = "QA", targetSamplingTable = "QA2" },
            [(HttpMethod.Post,a),(HttpMethod.Post,a+"/copy"),(HttpMethod.Put,a+"/QA/1/2?dataStampIsNull=true"),(HttpMethod.Delete,a+"/QA/1/2?dataStampIsNull=true")], () => (Qc101Repository.Reads,Qc101Repository.Writes,Qc101Repository.LastActor)),
        new Group("QC102", new { samplingType = "QA", minNum = 1, maxNum = 2, sLevel = "L1", sampleNum = 1, rejectNum = 0 },
            [(HttpMethod.Post,b),(HttpMethod.Put,b+"/QA/1/2/L1?dataStampIsNull=true"),(HttpMethod.Delete,b+"/QA/1/2/L1?dataStampIsNull=true")], () => (Qc102Repository.Reads,Qc102Repository.Writes,Qc102Repository.LastActor)),
        new Group("QC107", new { ruleNo = "QA", componentCollect = 0, details = Array.Empty<object>() },
            [(HttpMethod.Post,c),(HttpMethod.Put,c+"/QA"+ver),(HttpMethod.Delete,c+"/QA"+ver),(HttpMethod.Post,c+"/QA/approve"+ver)], () => (Qc107Repository.Reads,Qc107Repository.Writes,Qc107Repository.LastActor)),
        new Group("QC108", new { ruleNo = "QA-RULE", ruleName = "Synthetic", ruleType = 0 },
            [(HttpMethod.Post,d),(HttpMethod.Put,d+"/QA-RULE?issueState=0&dataStamp=1"),(HttpMethod.Delete,d+"/QA-RULE?issueState=0&dataStamp=1"),(HttpMethod.Post,d+"/QA-RULE/approve?issueState=0&dataStamp=1")], () => (Qc108Repository.Reads,Qc108Repository.Writes,Qc108Repository.LastActor))
    };
    int count = 0;
    foreach (var group in groups) foreach (var (method, path) in group.Actions) foreach (var (identity, client) in clients) {
        var before = group.Counters();
        using var req = new HttpRequestMessage(method, path);
        req.Headers.Add("X-QA-Identity", "QA-FORGED");
        if (method == HttpMethod.Post || method == HttpMethod.Put) req.Content = JsonContent.Create(group.Body);
        using var response = await client.SendAsync(req);
        var after = group.Counters();
        bool ok = identity == "valid"
            ? response.StatusCode == HttpStatusCode.OK && after.Writes == before.Writes + 1 && after.Actor == "QA-A"
            : response.StatusCode == HttpStatusCode.Unauthorized && after.Writes == before.Writes && after.Reads == before.Reads;
        if (!ok) throw new Exception($"{group.Name} {method} {path} {identity}: status {(int)response.StatusCode}, before {before}, after {after}");
        count++;
        Console.WriteLine($"PASS {group.Name} {method} {path} {identity}");
    }
    foreach (var client in clients.Values) client.Dispose();
    Console.WriteLine($"PASS {count} cookie/MVC checks with synthetic repositories; no database");
} finally { await app.StopAsync(); }

record Group(string Name, object Body, (HttpMethod Method, string Path)[] Actions, Func<(int Reads, int Writes, string? Actor)> Counters);

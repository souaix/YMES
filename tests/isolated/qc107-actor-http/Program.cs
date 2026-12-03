using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Quality;

// Source-linked actual controller; fake auth and an in-memory repository.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Pooling=false"));
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers().AddApplicationPart(typeof(Qc107Controller).Assembly);
await using var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization();
await app.StartAsync();
try
{
    var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(address) };
    const string route = "/api/qc/attribute-rule-bases";
    var conditions = "?issueState=0&version=" + new string('a', 64);
    var body = new { ruleNo = "QA", componentCollect = 0, details = Array.Empty<object>() };
    var actions = new (HttpMethod Method, string Path)[] {
        (HttpMethod.Post, route), (HttpMethod.Put, route + "/QA" + conditions),
        (HttpMethod.Delete, route + "/QA" + conditions), (HttpMethod.Post, route + "/QA/approve" + conditions) };
    string[] reads = [route, route + "/QA", route + "/QA/details", route + "/options/actions", route + "/options/reason-types", route + "/options/aql"];
    int checks = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
    async Task<HttpStatusCode> Send(HttpMethod method, string path, string identity)
    {
        using var req = new HttpRequestMessage(method, path);
        if (identity != "anonymous") req.Headers.Add("X-QA-Identity", identity);
        if (method == HttpMethod.Post || method == HttpMethod.Put) req.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(req);
        return response.StatusCode;
    }
    if (args.Contains("--baseline"))
    {
        foreach (var (method, path) in actions)
        {
            int before = Qc107Repository.Writes;
            var status = await Send(method, path, "name-only");
            Check(status == HttpStatusCode.OK && Qc107Repository.Writes == before + 1 && Qc107Repository.LastActor == "QA-ALIAS",
                $"baseline {method} {path} writes synthetic data as Name");
        }
    }
    else
    {
        foreach (string identity in new[] { "anonymous", "missing", "blank", "name-only" })
            foreach (var (method, path) in actions)
            {
                int before = Qc107Repository.Writes, beforeReads = Qc107Repository.Reads;
                var status = await Send(method, path, identity);
                Check(status == HttpStatusCode.Unauthorized && Qc107Repository.Writes == before && Qc107Repository.Reads == beforeReads,
                    $"{identity} {method} {path} denied before repository");
            }
        foreach (var (method, path) in actions)
        {
            int before = Qc107Repository.Writes;
            var status = await Send(method, path, "valid");
            Check(status == HttpStatusCode.OK && Qc107Repository.Writes == before + 1 && Qc107Repository.LastActor == "QA-A", $"valid {method} {path} uses NameIdentifier");
        }
        foreach (var path in reads)
        {
            int before = Qc107Repository.Reads;
            Check(await Send(HttpMethod.Get, path, "name-only") == HttpStatusCode.OK && Qc107Repository.Reads == before + 1, $"GET {path} unchanged");
            before = Qc107Repository.Reads;
            Check(await Send(HttpMethod.Get, path, "anonymous") == HttpStatusCode.Unauthorized && Qc107Repository.Reads == before, $"anonymous GET {path} rejected");
        }
    }
    Console.WriteLine($"PASS {checks} MVC checks; synthetic auth/repository; no database");
}
finally { await app.StopAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string mode = Request.Headers["X-QA-Identity"].ToString();
        if (mode.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims = mode switch {
            "valid" => [new(ClaimTypes.NameIdentifier, "QA-A"), new(ClaimTypes.Name, "QA-ALIAS")],
            "blank" => [new(ClaimTypes.NameIdentifier, "   "), new(ClaimTypes.Name, "QA-ALIAS")],
            "name-only" => [new(ClaimTypes.Name, "QA-ALIAS")],
            _ => [new("qa", "authenticated-without-name")],
        };
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name)), Scheme.Name)));
    }
}

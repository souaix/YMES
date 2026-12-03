using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Quality;

#if QC108_BASELINE
bool baseline = true;
#else
bool baseline = false;
#endif
if (!(baseline && args.SequenceEqual(["--baseline"]) || !baseline && args.Length == 0))
    throw new Exception("compiled mode and requested mode disagree");
var testDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../.."));
var sourcePath = baseline ? Path.Combine(testDir, "Qc108Controller.baseline.cs.txt")
    : Path.GetFullPath(Path.Combine(testDir, "../../../src/YMes.Api/Quality/Qc108Controller.cs"));
string actualSha = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(sourcePath))).ToLowerInvariant();
string[] expectedShas = baseline ? ["f56ac45eb83bb2878f89f5074a8e5df8aae9fa458d7c030a47f93b2206252ef4"]
    : ["116dbb35b9d1a1e241468a6f0eb51070653c4041ac9bcf06145c6c2003be2c66", "aaecd51e4c3470411b6bea0524a37731b3ea95df6753e54de62be26653e0b7a8"];
if (!expectedShas.Contains(actualSha, StringComparer.Ordinal)) throw new Exception("unexpected controller source SHA");
// Real controller and MVC routing, fake authentication and in-memory repository.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Pooling=false"));
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers().AddApplicationPart(typeof(Qc108Controller).Assembly);
await using var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization();
await app.StartAsync();
try
{
    var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(address) };
    const string route = "/api/qc/rule-bases";
    var body = new { ruleNo = "QA-RULE", ruleName = "Synthetic", ruleType = 0 };
    var actions = new (HttpMethod Method, string Path)[] {
        (HttpMethod.Post, route), (HttpMethod.Put, route + "/QA-RULE?issueState=0&dataStamp=1"),
        (HttpMethod.Delete, route + "/QA-RULE?issueState=0&dataStamp=1"),
        (HttpMethod.Post, route + "/QA-RULE/approve?issueState=0&dataStamp=1") };
    int checks = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
    async Task<HttpStatusCode> Send(HttpMethod method, string path, string identity, bool malformed = false)
    {
        using var req = new HttpRequestMessage(method, path);
        if (identity != "anonymous") req.Headers.Add("X-QA-Identity", identity);
        if (method == HttpMethod.Put || method == HttpMethod.Post && path == route)
            req.Content = malformed ? new StringContent("{", System.Text.Encoding.UTF8, "application/json") : JsonContent.Create(body);
        using var response = await client.SendAsync(req);
        return response.StatusCode;
    }
    if (baseline)
    {
        foreach (var (method, path) in actions)
        {
            int before = Qc108Repository.Writes;
            var status = await Send(method, path, "name-only");
            Check(status == HttpStatusCode.OK && Qc108Repository.Writes == before + 1 && Qc108Repository.LastActor == "QA-ALIAS",
                $"baseline {method} synthetic write uses Name fallback");
        }
    }
    else
    {
        foreach (string identity in new[] { "anonymous", "missing", "blank", "name-only" })
            foreach (var (method, path) in actions)
            {
                int before = Qc108Repository.Writes, reads = Qc108Repository.Reads;
                var status = await Send(method, path, identity);
                Check(status == HttpStatusCode.Unauthorized && Qc108Repository.Writes == before && Qc108Repository.Reads == reads,
                    $"{identity} {method} denied before repository");
            }
        foreach (var (method, path) in actions)
        {
            int before = Qc108Repository.Writes;
            var status = await Send(method, path, "valid");
            Check(status == HttpStatusCode.OK && Qc108Repository.Writes == before + 1 && Qc108Repository.LastActor == "QA-A", $"valid {method} uses NameIdentifier");
        }
        int readsBeforeGet = Qc108Repository.Reads;
        Check(await Send(HttpMethod.Get, route, "name-only") == HttpStatusCode.OK && Qc108Repository.Reads == readsBeforeGet + 1, "GET retains existing authorization");
        Check(await Send(HttpMethod.Get, route, "anonymous") == HttpStatusCode.Unauthorized, "anonymous GET rejected");
        int beforeMalformed = Qc108Repository.Writes;
        Check(await Send(HttpMethod.Post, route, "name-only", malformed:true) == HttpStatusCode.Unauthorized && Qc108Repository.Writes == beforeMalformed, "missing ID rejected before malformed body");
        Check(await Send(HttpMethod.Post, route, "valid", malformed:true) == HttpStatusCode.BadRequest && Qc108Repository.Writes == beforeMalformed, "valid ID retains malformed body validation");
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

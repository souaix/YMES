using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Quality;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
// Required by the real controller constructor; the replaced executor never opens it.
builder.Services.AddSingleton(NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Timeout=1"));
builder.Services.AddAuthentication("Synthetic").AddScheme<AuthenticationSchemeOptions, SyntheticAuth>("Synthetic", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
await app.StartAsync();
try
{
    var uri = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(uri.Host, out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("HTTP is not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = uri };
    var body = new { rows = new[] { new { QCItemNo = "QA-1" }, new { QCItemNo = "QA-2" }, new { QCItemNo = "QA-3" } } };
    int checks = 0;
    void Check(bool condition, string label) { if (!condition) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
    async Task<(HttpStatusCode Status, string Body)> Send(string mode)
    {
        SyntheticExecutor.Reset(mode);
        using var response = await client.PostAsJsonAsync("/api/qc/attribute-item-import/import", body);
        return (response.StatusCode, await response.Content.ReadAsStringAsync());
    }
    var ok = await Send("success");
    Check(ok.Status == HttpStatusCode.OK, "all-success status");
    using (var json = JsonDocument.Parse(ok.Body))
        Check(json.RootElement.GetProperty("rows").EnumerateArray().Count(row => row.GetProperty("succeeded").GetBoolean()) == 3, "all three results returned");
    Check(SyntheticExecutor.Effects.SequenceEqual(["QA-1", "QA-2", "QA-3"]), "all synthetic effects recorded");
    var handled = await Send("rule");
    Check(handled.Status == HttpStatusCode.OK, "known rule error returns rows");
    using (var json = JsonDocument.Parse(handled.Body))
    {
        var rows = json.RootElement.GetProperty("rows");
        Check(rows.GetArrayLength() == 3 && rows[0].GetProperty("succeeded").GetBoolean() && !rows[1].GetProperty("succeeded").GetBoolean() && rows[2].GetProperty("succeeded").GetBoolean(), "known rule error continues and reports each row");
    }
    foreach (var mode in new[] { "before", "after" })
    {
        var result = await Send(mode);
        Check(result.Status == HttpStatusCode.InternalServerError, mode + ": connection exception returns 500");
        Check(!result.Body.Contains("QA-1", StringComparison.Ordinal) && !result.Body.Contains("rows", StringComparison.OrdinalIgnoreCase), mode + ": completed row results absent");
        Check(SyntheticExecutor.Visited.SequenceEqual(["QA-1", "QA-2"]), mode + ": third row not attempted");
        Check(SyntheticExecutor.Effects.Contains("QA-1"), mode + ": first synthetic effect completed");
        Check(SyntheticExecutor.Effects.Contains("QA-2") == (mode == "after"), mode + ": second synthetic effect matches injected point");
    }
    foreach (var mode in new[] { "pg-before", "pg-after", "unique-after" })
    {
        var result = await Send(mode);
        Check(result.Status == HttpStatusCode.OK, mode + ": baseline incorrectly returns HTTP 200");
        using var json = JsonDocument.Parse(result.Body);
        var rows = json.RootElement.GetProperty("rows");
        Check(rows.GetArrayLength() == 3 && rows[0].GetProperty("succeeded").GetBoolean() && !rows[1].GetProperty("succeeded").GetBoolean() && rows[2].GetProperty("succeeded").GetBoolean(), mode + ": second labeled failed and third succeeds");
        Check(rows[1].GetProperty("execute").GetString()!.Contains("交易已回復", StringComparison.Ordinal), mode + ": unproven rollback asserted");
        Check(SyntheticExecutor.Visited.SequenceEqual(["QA-1", "QA-2", "QA-3"]), mode + ": third write attempted");
        Check(SyntheticExecutor.Effects.Contains("QA-2") == (mode != "pg-before"), mode + ": synthetic effect models before/after");
    }
    var ruleAfter = await Send("rule-after");
    Check(ruleAfter.Status == HttpStatusCode.OK && SyntheticExecutor.Visited.SequenceEqual(["QA-1", "QA-2", "QA-3"]) && SyntheticExecutor.Effects.Contains("QA-2"), "baseline loop cannot distinguish a rule exception after synthetic effect");
    Console.WriteLine($"PASS {checks} synthetic MVC/batch control-flow checks");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class SyntheticAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(AuthenticateResult.Success(
        new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "QA-A")], Scheme.Name)), Scheme.Name)));
}

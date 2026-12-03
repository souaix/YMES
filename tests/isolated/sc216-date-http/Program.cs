using System.Net;
using System.Reflection;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Quality;

// Source-linked real controller and repository validation. No PostgreSQL server is started.
var baseline = args.SequenceEqual(["--baseline"]);
if (!baseline && args.Length != 0) throw new ArgumentException("Use no argument or --baseline");
if (IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(endpoint => endpoint.Port == 1))
    throw new InvalidOperationException("QA port 1 has a TCP listener; refusing to contact it.");
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Timeout=1;Pooling=false"));
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers().AddApplicationPart(typeof(Qc216QcItemBindingHistoryController).Assembly);
await using var app = builder.Build();
// QA-only translation: the deliberately unavailable local source proves validation was passed,
// not that a query succeeded. Never used by the product application.
app.Use(async (context, next) => { try { await next(); } catch (NpgsqlException) { context.Response.StatusCode = 503; context.Response.Headers["X-QA-Source-Unavailable"] = "1"; } });
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
await app.StartAsync();
try
{
    var url = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(url), Timeout = TimeSpan.FromSeconds(5) };
    const string route = "/api/spc/qc-item-binding-history?bindType=1";
    const string date = "2026-12-03T12%3A00%3A00";
    int checks = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
    async Task<(HttpStatusCode Status, bool ReachedSource)> Get(string query)
    {
        using var response = await client.GetAsync(route + query);
        return (response.StatusCode, response.Headers.Contains("X-QA-Source-Unavailable"));
    }
    var same = await Get("&fromDate=" + date + "&endDate=" + date);
    if (baseline) { Check(same.Status == HttpStatusCode.BadRequest && !same.ReachedSource, "baseline same second rejected before source"); return; }
    Check(same == (HttpStatusCode.ServiceUnavailable, true), "same second passes validation and reaches unavailable test source");
    var reversed = await Get("&fromDate=2026-12-03T12%3A00%3A01&endDate=" + date);
    Check(reversed == (HttpStatusCode.BadRequest, false), "reversed seconds rejected before source");
    var missing = await Get("&fromDate=" + date);
    Check(missing == (HttpStatusCode.BadRequest, false), "missing endpoint rejected before source");
    var exactLimit = await Get("&fromDate=2025-01-01T00%3A00%3A00&endDate=2026-01-02T00%3A00%3A00");
    Check(exactLimit == (HttpStatusCode.ServiceUnavailable, true), "exactly 366 days passes validation");
    var beyond = await Get("&fromDate=2025-01-01T00%3A00%3A00&endDate=2026-01-02T00%3A00%3A01");
    Check(beyond == (HttpStatusCode.BadRequest, false), "over 366 days rejected before source");
    var invalidBind = await client.GetAsync("/api/spc/qc-item-binding-history?bindType=0&fromDate=" + date + "&endDate=" + date);
    Check(invalidBind.StatusCode == HttpStatusCode.BadRequest && !invalidBind.Headers.Contains("X-QA-Source-Unavailable"), "invalid bind type remains rejected");
    invalidBind.Dispose();
    // Verify the real fixed SQL filter, but do not claim execution against PostgreSQL.
    var filter = (string)typeof(Qc216QcItemBindingHistoryRepository).GetField("Filter", BindingFlags.Static | BindingFlags.NonPublic)!.GetRawConstantValue()!;
    Check(filter.Contains("b.executedate>=@fromDate", StringComparison.Ordinal) && filter.Contains("b.executedate<=@endDate", StringComparison.Ordinal), "SQL filter includes both endpoints");
    Console.WriteLine($"PASS {checks} synthetic MVC checks; no PostgreSQL server");
}
finally { await app.StopAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(AuthenticateResult.Success(
        new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "QA-A")], Scheme.Name)), Scheme.Name)));
}

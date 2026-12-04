using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.SystemSettings.LotProperty;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<ILotPropertyReadPermission>(s => s.GetRequiredService<Fixture>().GatePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddTransient<ILotPropertyReadSource>(s => { var fixture = s.GetRequiredService<Fixture>(); fixture.SourceResolves++; return fixture.SourcePresent ? fixture : null!; });
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
var app = builder.Build();
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
await app.StartAsync();
try
{
    var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(address.Host, out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("test must listen on loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = address, Timeout = TimeSpan.FromSeconds(10) };
    var f = app.Services.GetRequiredService<Fixture>(); var checks = 0;
    void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
    const string path = "/api/system/lot-properties";
    Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "anonymous denied without source access");
    client.DefaultRequestHeaders.Add("X-QA-Actor", "NAME_ONLY");
    Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "authenticated name without identifier denied");
    foreach (var actor in new[] { "TWO_CLAIMS", "TWO_IDS", "BAD_ID" })
    {
        client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", actor);
        Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0 && f.SourceResolves == 0, "ambiguous or invalid identity denied: " + actor);
    }
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", "QA-A");
    f.GatePresent = false; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing gate fails closed"); f.GatePresent = true;
    f.SourcePresent = false; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing source fails closed"); f.SourcePresent = true;
    var resolves = f.SourceResolves;
    f.Allow = false; Check((await client.GetAsync(path + "?actor=FORGED&scope=all")).StatusCode == HttpStatusCode.Forbidden && f.Reads == 0 && f.Actor == "QA-A" && f.SourceResolves == resolves, "server identity and full-scope denial without source resolution"); f.Allow = true;
    f.FailGate = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "gate failure fails closed"); f.FailGate = false;
    foreach (var bad in new[] { "?propertyNo=", "?propertyNo=%20%20", "?propertyNo=A&propertyNo=B", "?issueState=3", "?issueState=0&issueState=2", "?page=0", "?page=10001", "?pageSize=0", "?pageSize=101", "?propertyNo=" + new string('X', 21), "?propertyNo=A%00B" })
    {
        var before = f.Reads; var beforeResolves = f.SourceResolves;
        Check((await client.GetAsync(path + bad)).StatusCode == HttpStatusCode.BadRequest && f.Reads == before && f.SourceResolves == beforeResolves, "invalid " + bad);
    }
    var response = await client.GetAsync(path + "?propertyNo=QA-A&issueState=0&page=2&pageSize=1");
    using (var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()))
        Check(response.StatusCode == HttpStatusCode.OK && body.RootElement.GetArrayLength() == 1 && body.RootElement[0].GetProperty("propertyNo").GetString() == "QA-A" && body.RootElement[0].GetProperty("dataStamp").ValueKind == JsonValueKind.Null, "exact key and nullable version");
    Check(response.Headers.CacheControl?.NoStore == true && f.Query is { PropertyNo: "QA-A", IssueState: 0, Page: 2, PageSize: 1, Offset: 1 }, "bounded query and no-store");
    f.BadKey = true; Check((await client.GetAsync(path + "?propertyNo=QA-A")).StatusCode == HttpStatusCode.ServiceUnavailable, "case-changed source result rejected"); f.BadKey = false;
    f.BadState = true; Check((await client.GetAsync(path + "?issueState=0")).StatusCode == HttpStatusCode.ServiceUnavailable, "wrong-state source result rejected"); f.BadState = false;
    f.OverLimit = true; Check((await client.GetAsync(path + "?pageSize=1")).StatusCode == HttpStatusCode.ServiceUnavailable, "over-limit source result rejected"); f.OverLimit = false;
    f.Duplicate = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable, "duplicate source keys rejected"); f.Duplicate = false;
    f.Unsorted = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable, "unsorted source rejected"); f.Unsorted = false;
    f.Utf8Order = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.OK, "UTF-8 byte order handles supplementary Unicode"); f.Utf8Order = false;
    f.FailSource = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable, "source failure fails closed"); f.FailSource = false;
    Check((await client.PostAsync(path, new StringContent("{}"))).StatusCode == HttpStatusCode.MethodNotAllowed, "write route absent");
    Check((await LotPropertyReadHandler.ListAsync("QA", "\ud800", null, 1, 10, f, f)).Status == 400, "unpaired surrogate rejected");
    Check((await LotPropertyReadHandler.ListAsync("QA", string.Concat(Enumerable.Repeat("\U0001F600", 20)), null, 1, 10, f, f)).Status == 200, "20 Unicode scalar key accepted by validation");
    using var cancelled = new CancellationTokenSource(); cancelled.Cancel(); bool observed = false;
    try { await LotPropertyReadHandler.ListAsync("QA", null, null, 1, 10, f, f, cancelled.Token); }
    catch (OperationCanceledException) { observed = true; }
    Check(observed, "request cancellation propagated");
    Console.WriteLine($"PASS {checks} synthetic MVC/HTTP checks");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var actor = Request.Headers["X-QA-Actor"].ToString();
        if (actor.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
        var claims = actor switch
        {
            "NAME_ONLY" => new[] { new Claim(ClaimTypes.Name, "display") },
            "TWO_CLAIMS" => new[] { new Claim(ClaimTypes.NameIdentifier, "QA-A"), new Claim(ClaimTypes.NameIdentifier, "QA-A") },
            "BAD_ID" => new[] { new Claim(ClaimTypes.NameIdentifier, "QA\0A") },
            _ => new[] { new Claim(ClaimTypes.NameIdentifier, actor) }
        };
        var identities = new List<ClaimsIdentity> { new(claims, Scheme.Name) };
        if (actor == "TWO_IDS") identities.Add(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "QA-B")], Scheme.Name));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identities), Scheme.Name)));
    }
}

sealed class Fixture : ILotPropertyReadPermission, ILotPropertyReadSource
{
    public bool GatePresent = true, SourcePresent = true, Allow = true, FailGate, FailSource, BadKey, BadState, OverLimit, Duplicate, Unsorted, Utf8Order;
    public int Reads, SourceResolves; public string? Actor; public LotPropertyQuery? Query;
    public Task<bool> CanReadFullScopeAsync(string actor, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested(); Actor = actor;
        if (FailGate) throw new InvalidOperationException("synthetic gate failure");
        return Task.FromResult(Allow);
    }
    public Task<IReadOnlyList<LotPropertyRow>> ListAsync(LotPropertyQuery query, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested(); Reads++; Query = query;
        if (FailSource) throw new InvalidOperationException("synthetic source failure");
        var key = BadKey ? "qa-a" : query.PropertyNo ?? "QA-A";
        var row = new LotPropertyRow(key, "Synthetic", 1, 0, 0, null, null, null,
            BadState ? 2 : query.IssueState ?? 0, null, null, "QA", null, null, null);
        IReadOnlyList<LotPropertyRow> result = OverLimit || Duplicate ? [row, row]
            : Unsorted ? [row with { PropertyNo = "QA-B" }, row with { PropertyNo = "QA-A" }]
            : Utf8Order ? [row with { PropertyNo = "\uE000" }, row with { PropertyNo = "\U00010000" }]
            : [row];
        return Task.FromResult(result);
    }
}

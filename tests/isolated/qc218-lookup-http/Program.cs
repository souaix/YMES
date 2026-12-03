using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using NpgsqlTypes;
using YMes.Api.Qc;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton<Fixture>();
builder.Services.AddTransient<IQc218LookupPermission>(s => { var f = s.GetRequiredService<Fixture>(); f.GateResolves++; if (f.FailGateResolve) throw new Exception("synthetic gate factory failure"); return f.GatePresent ? f : null!; });
builder.Services.AddTransient<IQc218LookupSource>(s => { var f = s.GetRequiredService<Fixture>(); f.SourceResolves++; if (f.FailSourceResolve) throw new Exception("synthetic source factory failure"); return f.SourcePresent ? f : null!; });
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
try
{
    var uri = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(uri.Host, out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = uri, Timeout = TimeSpan.FromSeconds(10) };
    var f = app.Services.GetRequiredService<Fixture>(); var checks = 0;
    void Check(bool ok, string name) { checks++; if (!ok) throw new Exception(name); }
    const string root = "/api/qc/item-product-reasons/";
    string[] paths = [root + "qc-items?issueState=2", root + "reasons?issueState=2", root + "products?issueState=2&currentVersion=1"];
    foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "anonymous");
    client.DefaultRequestHeaders.Add("X-QA-Actor", "MISSING");
    foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "missing claim");
    Check(f.GateResolves == 0 && f.SourceResolves == 0, "missing identity resolves neither dependency");
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", "QA-A");
    f.GatePresent = false;
    foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing gate");
    Check(f.SourceResolves == 0, "missing gate does not resolve source");
    f.GatePresent = true; f.SourcePresent = false;
    foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing source");
    f.SourcePresent = true; f.SourceResolves = 0; f.Access = Qc218LookupAccess.Denied;
    foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Forbidden && f.Reads == 0, "deny");
    Check(f.SourceResolves == 0, "denied gate does not resolve source");
    f.FailGate = true;
    foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "gate error");
    Check(f.SourceResolves == 0, "failed gate does not resolve source");
    f.FailGate = false; f.FailGateResolve = true;
    Check((await client.GetAsync(paths[0])).StatusCode == HttpStatusCode.ServiceUnavailable && f.SourceResolves == 0, "gate factory error sanitized before source");
    f.FailGateResolve = false; f.Access = Qc218LookupAccess.Full; f.FailSourceResolve = true;
    Check((await client.GetAsync(paths[0])).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "source factory error sanitized");
    f.FailSourceResolve = false; f.SourceResolves = 0;
    Check((await client.GetAsync(root + "qc-items?issueState=0")).StatusCode == HttpStatusCode.BadRequest && f.Reads == 0, "wrong issue state");
    Check((await client.GetAsync(root + "reasons")).StatusCode == HttpStatusCode.BadRequest && f.Reads == 0, "missing issue state");
    Check((await client.GetAsync(root + "products?issueState=2&currentVersion=0")).StatusCode == HttpStatusCode.BadRequest && f.Reads == 0, "wrong current version");
    Check((await client.GetAsync(root + "qc-items?issueState=2&qcItemNo=%00")).StatusCode == HttpStatusCode.BadRequest && f.Reads == 0, "NUL");
    Check((await client.GetAsync(root + "products?issueState=2&currentVersion=1&search=" + new string('a', 201))).StatusCode == HttpStatusCode.BadRequest && f.Reads == 0, "length");
    Check(f.SourceResolves == 0, "invalid query does not resolve source");
    foreach (var path in paths)
    {
        var response = await client.GetAsync(path + "&actor=EVIL&scope=full");
        Check(response.StatusCode == HttpStatusCode.OK && f.Actor == "QA-A" && response.Headers.CacheControl?.NoStore == true, "allowed with server actor/no-store");
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Check(json.RootElement.GetArrayLength() == 1, "one row");
    }
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", "QA-B");
    var item = await client.GetAsync(paths[0] + "&qcItemNo=%25_%27");
    using (var json = JsonDocument.Parse(await item.Content.ReadAsStringAsync()))
        Check(item.StatusCode == HttpStatusCode.OK && f.Actor == "QA-B" && f.Search == "%_'" && json.RootElement[0].GetProperty("planNo").ValueKind == JsonValueKind.Null, "second actor literal/nullable");
    f.Count = 500; foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.OK, "500 accepted");
    f.Count = 501; foreach (var path in paths) { var response = await client.GetAsync(path); Check((int)response.StatusCode == 413 && !(await response.Content.ReadAsStringAsync()).Contains("QA-ROW"), "501 rejects entire payload"); }
    f.Count = 1; f.FailSource = true;
    foreach (var path in paths) Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable, "source failure");
    Check((await client.PostAsync(root + "qc-items", new StringContent("{}"))).StatusCode == HttpStatusCode.MethodNotAllowed, "no mutation");
    f.FailSource = false;
    foreach (var kind in Enum.GetValues<Qc218LookupKind>())
    {
        using var cmd = Qc218LookupCommand.Create(kind, "%' OR 1=1--_");
        Check(!cmd.CommandText.Contains("%' OR 1=1--_") && cmd.CommandText.Contains("LIMIT 501") && cmd.CommandText.Contains("COLLATE \"C\"") && cmd.Connection is null, "fixed SQL");
        if (kind != Qc218LookupKind.Reasons) Check(cmd.Parameters["search"].NpgsqlDbType == NpgsqlDbType.Text && (string)cmd.Parameters["search"].Value! == "%' OR 1=1--_", "literal bound");
    }
    var before = f.Reads;
    Check((await Qc218LookupHandler.ReadAsync("QA", Qc218LookupKind.Items, 2, null, "\ud800", f, f, default)).Status == 400 && f.Reads == before, "surrogate");
    using var cts = new CancellationTokenSource(); cts.Cancel(); bool canceled = false;
    try { await Qc218LookupHandler.ReadAsync("QA", Qc218LookupKind.Items, 2, null, null, f, f, cts.Token); } catch (OperationCanceledException) { canceled = true; }
    Check(canceled && f.Reads == before, "cancellation");
    Console.WriteLine($"PASS {checks} QC218 isolated MVC/handler/command checks");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o, ILoggerFactory l, UrlEncoder e) : AuthenticationHandler<AuthenticationSchemeOptions>(o, l, e)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var actor = Request.Headers["X-QA-Actor"].ToString();
        if (actor.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
        var claims = actor == "MISSING" ? Array.Empty<Claim>() : [new Claim(ClaimTypes.NameIdentifier, actor)];
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name)), Scheme.Name)));
    }
}
sealed class Fixture : IQc218LookupPermission, IQc218LookupSource
{
    public bool GatePresent = true, SourcePresent = true, FailGate, FailSource, FailGateResolve, FailSourceResolve;
    public Qc218LookupAccess Access = Qc218LookupAccess.Full; public int Reads, Count = 1, GateResolves, SourceResolves; public string? Actor, Search;
    public Task<Qc218LookupAccess> AuthorizeFullAsync(string actor, Qc218LookupKind kind, CancellationToken ct)
    { ct.ThrowIfCancellationRequested(); Actor = actor; if (FailGate) throw new Exception("synthetic gate error"); return Task.FromResult(Access); }
    public Task<IReadOnlyList<object>> ReadAsync(Qc218LookupKind kind, string search, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested(); Reads++; Search = search; if (FailSource) throw new Exception("synthetic source error");
        IReadOnlyList<object> rows = Enumerable.Range(0, Count).Select(i => kind switch
        {
            Qc218LookupKind.Items => (object)new Qc218Item("QA-ROW" + i, null, null, null, null, null, null, null, null, null, null),
            Qc218LookupKind.Reasons => new Qc218Reason("QA-ROW" + i, "QA", 1, 0, null, 2),
            _ => new Qc218Product("QA-ROW" + i, "QA", 2, 1, "01")
        }).ToArray();
        return Task.FromResult(rows);
    }
}

using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Wip.BumpMap;

// Only a fresh dedicated local cluster, identified before any fixture DDL/DML.
const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\wpp06-http-pg-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/wpp06-http-pg-qa/data";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster ID");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15583" || pass[3] != "postgres") throw new Exception("Unsafe credentials target");
var db = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15583, Database = "ymes", Username = "postgres", Password = pass[4], Pooling = false, Timeout = 3 };
await using var admin = new NpgsqlConnection(db.ConnectionString); await admin.OpenAsync();
await using (var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()", admin))
await using (var r = await cmd.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0) != id || r.GetString(1) != data || r.GetString(2) != "ymes" || r.GetString(3) != "127.0.0.1" || r.GetInt32(4) != 15583) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql) { await using var cmd = new NpgsqlCommand(sql, admin); await cmd.ExecuteNonQueryAsync(); }
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE wpp06_http_reader;
CREATE TABLE "YMES".tbl_pwipbumpmapfilestate (
 waferlot varchar(50) NOT NULL CHECK(octet_length(waferlot)<=50), waferid numeric(4,0) NOT NULL,
 orgfilename varchar(200) NOT NULL, bumpcode varchar(50), filename varchar(200) NOT NULL, filelength numeric(10,0) NOT NULL,
 filepath varchar(500) NOT NULL, uploaduserno varchar(10) NOT NULL, uploaddate timestamp NOT NULL, PRIMARY KEY(waferlot,waferid));
CREATE TABLE "YMES".tbl_pwipbumpmapfilelog (
 waferlot varchar(50) NOT NULL CHECK(octet_length(waferlot)<=50), waferid numeric(4,0) NOT NULL,
 orgfilename varchar(50) NOT NULL, bumpcode varchar(50), filename varchar(50) NOT NULL, filelength numeric(10,0) NOT NULL,
 filepath varchar(500) NOT NULL, uploaduserno varchar(10) NOT NULL, uploaddate timestamp NOT NULL, PRIMARY KEY(waferlot,waferid,uploaddate));
GRANT USAGE ON SCHEMA "YMES" TO wpp06_http_reader;
GRANT SELECT ON "YMES".tbl_pwipbumpmapfilestate,"YMES".tbl_pwipbumpmapfilelog TO wpp06_http_reader;
INSERT INTO "YMES".tbl_pwipbumpmapfilestate VALUES
 ('QA-A',2,'org',NULL,'a2',1,'/synthetic','QA','2026-12-03 00:00:00'),('QA-A',1,'org',NULL,'a1',1,'/synthetic','QA','2026-12-03 23:59:59'),
 ('qa-a',1,'org',NULL,'lower',1,'/synthetic','QA','2026-12-03 23:59:59.5'),('QA-%_',1,'org',NULL,'literal',1,'/synthetic','QA','2026-12-03 12:00:00'),
 ('晶🙂',1,'org',NULL,'unicode',1,'/synthetic','QA','2026-12-03 12:00:00');
INSERT INTO "YMES".tbl_pwipbumpmapfilelog VALUES
 ('QA-A',1,'org',NULL,'first',1,'/synthetic','QA','2026-12-03 00:00:00'),('QA-A',1,'org',NULL,'last',1,'/synthetic','QA','2026-12-03 23:59:59'),
 ('QA-A',1,'org',NULL,'fraction',1,'/synthetic','QA','2026-12-03 23:59:59.5');
""");
db.Options = "-c role=wpp06_http_reader"; await using var ds = NpgsqlDataSource.Create(db.ConnectionString);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(new Fixture(new PostgresBumpSource(ds)));
builder.Services.AddTransient<IBumpStateReadPermission>(s => s.GetRequiredService<Fixture>().StatePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddTransient<IBumpHistoryReadPermission>(s => s.GetRequiredService<Fixture>().HistoryPresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddTransient<IBumpSource>(s => s.GetRequiredService<Fixture>().SourcePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => {}); builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
try
{
    var url = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(url.Host, out var address) || !IPAddress.IsLoopback(address)) throw new Exception("HTTP not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = url, Timeout = TimeSpan.FromSeconds(10) };
    var f = app.Services.GetRequiredService<Fixture>(); var n = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); n++; Console.WriteLine("PASS " + label); }
    const string state = "/api/wip/bump-map-files/state"; const string history = "/api/wip/bump-map-files/history";
    Check((await client.GetAsync(state)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "anonymous");
    client.DefaultRequestHeaders.Add("X-QA-Actor", "blank"); Check((await client.GetAsync(state)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "blank actor");
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", "QA-A");
    f.StatePresent = false; Check((await client.GetAsync(state + "?prefix=QA")).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing state gate");
    Check((await client.GetAsync(history + "?prefix=QA")).StatusCode == HttpStatusCode.OK && f.HistoryChecks == 1 && f.StateChecks == 0, "history independent of missing state gate"); f.StatePresent = true;
    f.HistoryPresent = false; var before = f.Reads; Check((await client.GetAsync(history + "?prefix=QA")).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == before, "missing history gate");
    Check((await client.GetAsync(state + "?prefix=QA")).StatusCode == HttpStatusCode.OK, "state independent of missing history gate"); f.HistoryPresent = true;
    f.SourcePresent = false; before = f.Reads; Check((await client.GetAsync(state + "?prefix=QA")).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == before, "missing source"); f.SourcePresent = true;
    f.StateAllow = false; before = f.Reads; Check((await client.GetAsync(state + "?prefix=QA&actor=forged")).StatusCode == HttpStatusCode.Forbidden && f.Reads == before && f.Actor == "QA-A", "server actor and state denied before source"); f.StateAllow = true;
    f.HistoryAllow = false; before = f.Reads; Check((await client.GetAsync(history + "?prefix=QA")).StatusCode == HttpStatusCode.Forbidden && f.Reads == before, "history denied before source"); f.HistoryAllow = true;
    f.FailState = true; Check((await client.GetAsync(state + "?prefix=QA")).StatusCode == HttpStatusCode.ServiceUnavailable, "gate exception"); f.FailState = false;
    foreach (var query in new[] { "", "?prefix=%20", "?prefix=QA&page=0", "?prefix=QA&pageSize=101", "?prefix=A%00B", "?from=2026-12-03T00:00:00", "?from=2026-12-04T00:00:00&to=2026-12-03T00:00:00", "?from=2026-10-01T00:00:00&to=2026-12-03T00:00:00", "?from=2026-12-03T00:00:00.5&to=2026-12-03T01:00:00" })
    { before = f.Reads; Check((await client.GetAsync(state + query)).StatusCode == HttpStatusCode.BadRequest && f.Reads == before, "validation " + query); }
    var rows = await client.GetAsync(state + "?prefix=QA-A"); using (var doc = JsonDocument.Parse(await rows.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetArrayLength() == 2 && doc.RootElement[0].EnumerateObject().Count() == 5 && doc.RootElement[0].GetProperty("waferId").GetInt32() == 1 && doc.RootElement[1].GetProperty("waferId").GetInt32() == 2 && !doc.RootElement[0].TryGetProperty("filePath", out _), "state 5 fields and key order");
    Check(rows.Headers.CacheControl?.NoStore == true, "no-store");
    var literal = await client.GetAsync(state + "?prefix=QA-%25_"); using (var doc = JsonDocument.Parse(await literal.Content.ReadAsStringAsync())) Check(doc.RootElement.GetArrayLength() == 1 && doc.RootElement[0].GetProperty("fileName").GetString() == "literal", "literal percent underscore");
    var unicode = await client.GetAsync(state + "?prefix=" + Uri.EscapeDataString("晶🙂")); using (var doc = JsonDocument.Parse(await unicode.Content.ReadAsStringAsync())) Check(doc.RootElement.GetArrayLength() == 1, "Unicode prefix");
    var page1 = await client.GetAsync(state + "?prefix=QA-A&pageSize=1&page=1"); var page2 = await client.GetAsync(state + "?prefix=QA-A&pageSize=1&page=2");
    using (var a = JsonDocument.Parse(await page1.Content.ReadAsStringAsync())) using (var b = JsonDocument.Parse(await page2.Content.ReadAsStringAsync())) Check(a.RootElement[0].GetProperty("waferId").GetInt32() == 1 && b.RootElement[0].GetProperty("waferId").GetInt32() == 2, "two page order");
    var log = await client.GetAsync(history + "?prefix=QA-A&from=2026-12-03T00:00:00&to=2026-12-03T23:59:59"); using (var doc = JsonDocument.Parse(await log.Content.ReadAsStringAsync())) Check(doc.RootElement.GetArrayLength() == 2 && doc.RootElement[0].GetProperty("fileName").GetString() == "first" && doc.RootElement[1].GetProperty("fileName").GetString() == "last", "inclusive seconds exclude fractional tail");
    var all = await client.GetAsync(history + "?prefix=QA-A"); using (var doc = JsonDocument.Parse(await all.Content.ReadAsStringAsync())) Check(doc.RootElement.GetArrayLength() == 3 && doc.RootElement[2].GetProperty("fileName").GetString() == "fraction", "history timestamp order");
    Check((await client.PostAsync(state, new StringContent("{}"))).StatusCode == HttpStatusCode.MethodNotAllowed, "no mutation route");
    await Exec("REVOKE SELECT ON \"YMES\".tbl_pwipbumpmapfilestate FROM wpp06_http_reader");
    var fail = await client.GetAsync(state + "?prefix=QA"); Check(fail.StatusCode == HttpStatusCode.ServiceUnavailable && !(await fail.Content.ReadAsStringAsync()).Contains("permission denied", StringComparison.OrdinalIgnoreCase), "state SELECT missing sanitized");
    Check((await client.GetAsync(history + "?prefix=QA")).StatusCode == HttpStatusCode.OK, "history unaffected by state SELECT revoke");
    await Exec("GRANT SELECT ON \"YMES\".tbl_pwipbumpmapfilestate TO wpp06_http_reader; REVOKE SELECT ON \"YMES\".tbl_pwipbumpmapfilelog FROM wpp06_http_reader");
    Check((await client.GetAsync(history + "?prefix=QA")).StatusCode == HttpStatusCode.ServiceUnavailable && (await client.GetAsync(state + "?prefix=QA")).StatusCode == HttpStatusCode.OK, "history SELECT revoke does not block state");
    using var cancelled = new CancellationTokenSource(); cancelled.Cancel(); var propagated = false;
    try { await new PostgresBumpSource(ds).ReadAsync(new(ReadMode.State, "QA", null, null, 1, 50), cancelled.Token); } catch (OperationCanceledException) { propagated = true; } Check(propagated, "source pre-cancellation");
    Console.WriteLine($"{n} actual MVC and synthetic PG checks passed.");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() { var value = Request.Headers["X-QA-Actor"].ToString(); if (value.Length == 0) return Task.FromResult(AuthenticateResult.NoResult()); return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, value == "blank" ? " " : value)], Scheme.Name)), Scheme.Name))); }
}
sealed class Fixture(IBumpSource inner) : IBumpStateReadPermission, IBumpHistoryReadPermission, IBumpSource
{
    public bool StatePresent = true, HistoryPresent = true, SourcePresent = true, StateAllow = true, HistoryAllow = true, FailState; public int Reads, StateChecks, HistoryChecks; public string? Actor;
    public Task<bool> CanState(string actor, CancellationToken ct) { ct.ThrowIfCancellationRequested(); StateChecks++; Actor = actor; if (FailState) throw new Exception("fake gate failure"); return Task.FromResult(StateAllow); }
    Task<bool> IBumpStateReadPermission.CanReadAsync(string actor, CancellationToken ct) => CanState(actor, ct);
    Task<bool> IBumpHistoryReadPermission.CanReadAsync(string actor, CancellationToken ct) { ct.ThrowIfCancellationRequested(); HistoryChecks++; Actor = actor; return Task.FromResult(HistoryAllow); }
    public async Task<IReadOnlyList<BumpRow>> ReadAsync(ReadQuery query, CancellationToken ct) { Reads++; return await inner.ReadAsync(query, ct); }
}

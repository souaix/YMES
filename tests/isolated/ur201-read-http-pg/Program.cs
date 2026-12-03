using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Users;

// Only a freshly created disposable cluster; verify identity before any fixture DDL/DML.
const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\ur201-http-pg-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/ur201-http-pg-qa/data";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster ID");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15580" || pass[3] != "postgres") throw new Exception("Unsafe credentials target");
var db = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15580, Database = "ymes", Username = "postgres", Password = pass[4], Pooling = false, Timeout = 3 };
await using var admin = new NpgsqlConnection(db.ConnectionString); await admin.OpenAsync();
await using (var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()", admin))
await using (var r = await cmd.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0) != id || r.GetString(1) != data || r.GetString(2) != "ymes" || r.GetString(3) != "127.0.0.1" || r.GetInt32(4) != 15580) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql) { await using var cmd = new NpgsqlCommand(sql, admin); await cmd.ExecuteNonQueryAsync(); }
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE ur201_http_reader;
CREATE TABLE "YMES".tblusrdepartmentbasis (
 departmentno varchar(20) PRIMARY KEY, departmentname varchar(50) NOT NULL, description varchar(255), creator varchar(10),
 createdate timestamp, issuestate numeric(1,0) NOT NULL DEFAULT 0, departmentsname varchar(60) NOT NULL,
 costcenter varchar(30), erpno varchar(50), controldtconect numeric(1,0) NOT NULL DEFAULT 0,
 dtconectqty numeric(3,0) NOT NULL DEFAULT 0, datastamp numeric(11,0) DEFAULT 0, reviser varchar(10), revisedate timestamp);
GRANT USAGE ON SCHEMA "YMES" TO ur201_http_reader; GRANT SELECT ON "YMES".tblusrdepartmentbasis TO ur201_http_reader;
INSERT INTO "YMES".tblusrdepartmentbasis (departmentno,departmentname,departmentsname,issuestate,datastamp,createdate,controldtconect,dtconectqty) VALUES
 ('QA-0','zero','z',0,NULL,'2026-12-03 01:02:03',1,123),('QA-1','one','o',1,1,NULL,0,0),
 ('QA-2','two','t',2,2,NULL,0,0),('qa-legacy','legacy','l',-1,3,NULL,0,0),('Q%_LIT','literal','w',0,0,NULL,0,0);
""");
db.Options = "-c role=ur201_http_reader"; await using var ds = NpgsqlDataSource.Create(db.ConnectionString);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(new Fixture(new PostgresDepartmentReadSource(ds)));
builder.Services.AddTransient<IDepartmentReadPermission>(s => s.GetRequiredService<Fixture>().GatePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddTransient<IDepartmentReadSource>(s => s.GetRequiredService<Fixture>().SourcePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => {}); builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
try
{
    var url = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(url.Host, out var address) || !IPAddress.IsLoopback(address)) throw new Exception("HTTP not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = url, Timeout = TimeSpan.FromSeconds(10) };
    var f = app.Services.GetRequiredService<Fixture>(); var n = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); n++; Console.WriteLine("PASS " + label); }
    const string path = "/api/usr/departments";
    Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "anonymous");
    client.DefaultRequestHeaders.Add("X-QA-Actor", "blank"); Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "blank actor");
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", "QA-A");
    f.GatePresent = false; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing gate"); f.GatePresent = true;
    f.SourcePresent = false; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing source"); f.SourcePresent = true;
    f.Allow = false; Check((await client.GetAsync(path + "?actor=forged")).StatusCode == HttpStatusCode.Forbidden && f.Reads == 0 && f.Actor == "QA-A", "server identity and denied before read"); f.Allow = true;
    f.FailGate = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "gate error"); f.FailGate = false;
    foreach (var query in new[] { "?page=0", "?page=100001", "?pageSize=101", "?pageSize=0", "?issueState=3", "?search=A%00B", "?search=" + new string('a', 201) })
        Check((await client.GetAsync(path + query)).StatusCode == HttpStatusCode.BadRequest && f.Reads == 0, "validation " + query[..Math.Min(25, query.Length)]);
    var result = await client.GetAsync(path + "?search=qa-");
    using (var doc = JsonDocument.Parse(await result.Content.ReadAsStringAsync()))
    {
        var rows = doc.RootElement; var first = rows.EnumerateArray().Single(x => x.GetProperty("departmentNo").GetString() == "QA-0");
        Check(result.StatusCode == HttpStatusCode.OK && rows.GetArrayLength() == 4 && first.EnumerateObject().Count() == 14 &&
            first.GetProperty("dataStamp").ValueKind == JsonValueKind.Null && first.GetProperty("dtConectQty").GetInt32() == 123, "14 columns and NULL");
        Check(rows.EnumerateArray().Select(x => x.GetProperty("issueState").GetInt32()).Distinct().Count() == 4, "four states");
        Check(rows.EnumerateArray().Any(x => x.GetProperty("departmentNo").GetString() == "qa-legacy"), "preserve lower-case key");
    }
    Check(result.Headers.CacheControl?.NoStore == true, "no-store");
    var literal = await client.GetAsync(path + "?search=%25_"); using (var doc = JsonDocument.Parse(await literal.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetArrayLength() == 1 && doc.RootElement[0].GetProperty("departmentNo").GetString() == "Q%_LIT", "literal wildcard");
    var filtered = await client.GetAsync(path + "?issueState=2"); using (var doc = JsonDocument.Parse(await filtered.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetArrayLength() == 1 && doc.RootElement[0].GetProperty("departmentNo").GetString() == "QA-2", "state filter");
    var page1 = await client.GetAsync(path + "?page=1&pageSize=2"); var page2 = await client.GetAsync(path + "?page=2&pageSize=2");
    using (var a = JsonDocument.Parse(await page1.Content.ReadAsStringAsync())) using (var b = JsonDocument.Parse(await page2.Content.ReadAsStringAsync()))
        Check(a.RootElement.GetArrayLength() == 2 && b.RootElement.GetArrayLength() == 2 && a.RootElement[1].GetProperty("departmentNo").GetString() != b.RootElement[0].GetProperty("departmentNo").GetString(), "pagination");
    Check((await client.PostAsync(path, new StringContent("{}"))).StatusCode == HttpStatusCode.MethodNotAllowed, "no mutation route");
    await Exec("REVOKE SELECT ON \"YMES\".tblusrdepartmentbasis FROM ur201_http_reader");
    var fail = await client.GetAsync(path); Check(fail.StatusCode == HttpStatusCode.ServiceUnavailable && !(await fail.Content.ReadAsStringAsync()).Contains("permission denied", StringComparison.OrdinalIgnoreCase), "missing SELECT sanitized");
    using var cancelled = new CancellationTokenSource(); cancelled.Cancel(); var propagated = false;
    try { await DepartmentReadHandler.ReadAsync("QA-A", null, null, 1, 50, f, f, cancelled.Token); } catch (OperationCanceledException) { propagated = true; }
    Check(propagated, "pre-cancellation");
    Console.WriteLine($"{n} actual MVC and synthetic PG checks passed.");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() { var value = Request.Headers["X-QA-Actor"].ToString(); if (value.Length == 0) return Task.FromResult(AuthenticateResult.NoResult()); return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, value == "blank" ? " " : value)], Scheme.Name)), Scheme.Name))); }
}
sealed class Fixture(IDepartmentReadSource inner) : IDepartmentReadPermission, IDepartmentReadSource
{
    public bool GatePresent = true, SourcePresent = true, Allow = true, FailGate; public int Reads; public string? Actor;
    public Task<bool> CanReadAsync(string actor, CancellationToken ct) { ct.ThrowIfCancellationRequested(); Actor = actor; if (FailGate) throw new Exception("fake gate failure"); return Task.FromResult(Allow); }
    public async Task<IReadOnlyList<DepartmentRow>> ReadAsync(DepartmentQuery query, CancellationToken ct) { Reads++; return await inner.ReadAsync(query, ct); }
}

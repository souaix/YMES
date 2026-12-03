using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.SystemSettings;

// The fixture may perform DDL/DML only after identifying a fresh dedicated local cluster.
const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\ss309-http-pg-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/ss309-http-pg-qa/data";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster ID");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15582" || pass[3] != "postgres") throw new Exception("Unsafe credentials target");
var db = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15582, Database = "ymes", Username = "postgres", Password = pass[4], Pooling = false, Timeout = 3 };
await using var admin = new NpgsqlConnection(db.ConnectionString); await admin.OpenAsync();
await using (var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()", admin))
await using (var r = await cmd.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0) != id || r.GetString(1) != data || r.GetString(2) != "ymes" || r.GetString(3) != "127.0.0.1" || r.GetInt32(4) != 15582) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql) { await using var cmd = new NpgsqlCommand(sql, admin); await cmd.ExecuteNonQueryAsync(); }
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE ss309_http_reader;
CREATE TABLE "YMES".tblsysserialrulebasis(serialtype varchar(50) NOT NULL,enable numeric(1,0) DEFAULT 0 NOT NULL,creator varchar(10) NOT NULL,createdate timestamp NOT NULL,reviser varchar(10),revisedate timestamp,description varchar(255),serialtypeno varchar(50) DEFAULT 'DEFAULT' NOT NULL,datastamp numeric(11,0) DEFAULT 0,PRIMARY KEY(serialtype,serialtypeno));
CREATE TABLE "YMES".tblsysserialruledetail(serialtype varchar(50) NOT NULL,itemno numeric(2,0) NOT NULL,sourcetype varchar(50) NOT NULL,seriallength numeric(2,0) NOT NULL,searchstart numeric(2,0) NOT NULL,decimaltype numeric(1,0),userdefine varchar(50),serialcodeflag numeric(1,0),description varchar(255),serialtypeno varchar(50) DEFAULT 'DEFAULT' NOT NULL,getdata numeric(1,0) DEFAULT 0,functionname varchar(100),padleft numeric(1,0),PRIMARY KEY(serialtype,serialtypeno,itemno));
GRANT USAGE ON SCHEMA "YMES" TO ss309_http_reader;
GRANT SELECT ON "YMES".tblsysserialrulebasis,"YMES".tblsysserialruledetail TO ss309_http_reader;
INSERT INTO "YMES".tblsysserialrulebasis(serialtype,serialtypeno,enable,creator,createdate,description,datastamp) VALUES
 ('QA%_','A',1,'QA','2026-12-03 01:02:03.123456','before',NULL),('QA%_','B',0,'QA','2026-12-03 01:02:03','empty',0),
 ('QA%_','晶🙂',0,'QA','2026-12-03 01:02:03','unicode',0),('NAN','A',0,'QA','2026-12-03 01:02:03','numeric NaN','NaN');
INSERT INTO "YMES".tblsysserialruledetail(serialtype,serialtypeno,itemno,sourcetype,seriallength,searchstart,decimaltype,userdefine,serialcodeflag,description,getdata,functionname,padleft) VALUES
 ('QA%_','A',2,'Y2',2,-1,NULL,NULL,NULL,NULL,NULL,NULL,NULL),('QA%_','A',1,'SN',3,-1,1,'-',1,'fixture',0,'NEVER_EXECUTE',1);
""");
db.Options = "-c role=ss309_http_reader"; await using var ds = NpgsqlDataSource.Create(db.ConnectionString);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(new Fixture(new PostgresSnapshotFactory(ds)));
builder.Services.AddTransient<IRulePermission>(s => s.GetRequiredService<Fixture>().GatePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddTransient<IRuleSnapshotFactory>(s => s.GetRequiredService<Fixture>().SourcePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => {}); builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
try
{
    var url = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(url.Host, out var address) || !IPAddress.IsLoopback(address)) throw new Exception("HTTP not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = url, Timeout = TimeSpan.FromSeconds(10) };
    var f = app.Services.GetRequiredService<Fixture>(); var n = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); n++; Console.WriteLine("PASS " + label); }
    const string path = "/api/system/serial-rules"; const string key = "serialType=QA%25_";
    Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Opens == 0, "anonymous");
    client.DefaultRequestHeaders.Add("X-QA-Actor", "blank"); Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Opens == 0, "blank actor");
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", "QA-A");
    f.GatePresent = false; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Opens == 0, "missing gate"); f.GatePresent = true;
    f.SourcePresent = false; Check((await client.GetAsync(path + "/detail?" + key + "&serialTypeNo=A")).StatusCode == HttpStatusCode.ServiceUnavailable && f.Opens == 0, "missing source"); f.SourcePresent = true;
    f.Allow = false; Check((await client.GetAsync(path + "?actor=forged&" + key)).StatusCode == HttpStatusCode.Forbidden && f.Opens == 0 && f.Actor == "QA-A", "server actor and denied before source"); f.Allow = true;
    f.FailGate = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Opens == 0, "gate failure"); f.FailGate = false;
    foreach (var query in new[] { "", "?" + key + "&page=0", "?" + key + "&page=100001", "?" + key + "&pageSize=101", "?serialType=A%00B", "?serialType=" + new string('x', 51) })
        Check((await client.GetAsync(path + query)).StatusCode == HttpStatusCode.BadRequest && f.Opens == 0, "validation " + query[..Math.Min(25, query.Length)]);
    var list = await client.GetAsync(path + "?" + key + "&pageSize=2&page=1");
    using (var doc = JsonDocument.Parse(await list.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetArrayLength() == 2 && doc.RootElement[0].GetProperty("serialTypeNo").GetString() == "A" && doc.RootElement[1].GetProperty("serialTypeNo").GetString() == "B" && doc.RootElement[0].EnumerateObject().Count() == 9, "literal key C order and 9 fields");
    Check(list.Headers.CacheControl?.NoStore == true, "no-store");
    var page = await client.GetAsync(path + "?" + key + "&pageSize=2&page=2"); using (var doc = JsonDocument.Parse(await page.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetArrayLength() == 1 && doc.RootElement[0].GetProperty("serialTypeNo").GetString() == "晶🙂", "pagination Unicode key");
    var lowercase = await client.GetAsync(path + "?serialType=qa%25_"); using (var doc = JsonDocument.Parse(await lowercase.Content.ReadAsStringAsync())) Check(doc.RootElement.GetArrayLength() == 0, "case-sensitive raw key");
    Check((await client.GetAsync(path + "/detail?" + key + "&serialTypeNo=missing")).StatusCode == HttpStatusCode.NotFound, "missing header");
    var empty = await client.GetAsync(path + "/detail?" + key + "&serialTypeNo=B"); using (var doc = JsonDocument.Parse(await empty.Content.ReadAsStringAsync())) Check(doc.RootElement.GetProperty("details").GetArrayLength() == 0, "empty details");
    var detail = await client.GetAsync(path + "/detail?" + key + "&serialTypeNo=A");
    using (var doc = JsonDocument.Parse(await detail.Content.ReadAsStringAsync()))
    {
        var header = doc.RootElement.GetProperty("header"); var details = doc.RootElement.GetProperty("details");
        Check(detail.StatusCode == HttpStatusCode.OK && header.GetProperty("dataStamp").ValueKind == JsonValueKind.Null && header.GetProperty("serialType").GetString() == "QA%_" && details.GetArrayLength() == 2 && details[0].EnumerateObject().Count() == 13 && details[0].GetProperty("itemNo").GetInt32() == 1 && details[1].GetProperty("itemNo").GetInt32() == 2 && details[0].GetProperty("functionName").GetString() == "NEVER_EXECUTE", "header detail mapping and order");
    }
    Check((await client.PostAsync(path, new StringContent("{}"))).StatusCode == HttpStatusCode.MethodNotAllowed, "no mutation route");
    Check((await client.GetAsync(path + "/detail?serialType=NAN&serialTypeNo=A")).StatusCode == HttpStatusCode.ServiceUnavailable, "NaN sanitized failure");
    await using (var snapshot = await new PostgresSnapshotFactory(ds).OpenAsync(default))
    {
        var before = await snapshot.HeaderAsync("QA%_", "A", default);
        await Exec("UPDATE \"YMES\".tblsysserialrulebasis SET description='after' WHERE serialtype='QA%_' AND serialtypeno='A'; UPDATE \"YMES\".tblsysserialruledetail SET sourcetype='NEW' WHERE serialtype='QA%_' AND serialtypeno='A' AND itemno=1");
        var old = await snapshot.DetailsAsync("QA%_", "A", 201, default);
        Check(before?.Description == "before" && old[0].SourceType == "SN", "repeatable-read snapshot");
    }
    var after = await client.GetAsync(path + "/detail?" + key + "&serialTypeNo=A"); using (var doc = JsonDocument.Parse(await after.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetProperty("header").GetProperty("description").GetString() == "after" && doc.RootElement.GetProperty("details")[0].GetProperty("sourceType").GetString() == "NEW", "new snapshot sees commit");
    await Exec("REVOKE SELECT ON \"YMES\".tblsysserialruledetail FROM ss309_http_reader");
    var failed = await client.GetAsync(path + "/detail?" + key + "&serialTypeNo=A"); Check(failed.StatusCode == HttpStatusCode.ServiceUnavailable && !(await failed.Content.ReadAsStringAsync()).Contains("permission denied", StringComparison.OrdinalIgnoreCase), "detail SELECT absent sanitized");
    Check((await client.GetAsync(path + "?" + key)).StatusCode == HttpStatusCode.OK, "basis list remains readable");
    using var cancelled = new CancellationTokenSource(); cancelled.Cancel(); var propagated = false;
    try { await CandidateHandler.ListAsync("QA-A", "QA%_", 1, 50, f, f, cancelled.Token); } catch (OperationCanceledException) { propagated = true; }
    Check(propagated, "pre-cancellation");
    Console.WriteLine($"{n} actual MVC and synthetic PG checks passed.");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() { var value = Request.Headers["X-QA-Actor"].ToString(); if (value.Length == 0) return Task.FromResult(AuthenticateResult.NoResult()); return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, value == "blank" ? " " : value)], Scheme.Name)), Scheme.Name))); }
}
sealed class Fixture(IRuleSnapshotFactory inner) : IRulePermission, IRuleSnapshotFactory
{
    public bool GatePresent = true, SourcePresent = true, Allow = true, FailGate; public int Opens; public string? Actor;
    public Task<bool> CanReadAsync(string actor, CancellationToken ct) { ct.ThrowIfCancellationRequested(); Actor = actor; if (FailGate) throw new Exception("fake gate failure"); return Task.FromResult(Allow); }
    public Task<IRuleReadSnapshot> OpenAsync(CancellationToken ct) { Opens++; return inner.OpenAsync(ct); }
}

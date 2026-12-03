using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Systems;

// Fresh, dedicated local test cluster. Check identity before any test-only DDL/DML.
const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\ss308-http-pg-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/ss308-http-pg-qa/data";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster ID");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15581" || pass[3] != "postgres") throw new Exception("Unsafe credentials target");
var db = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15581, Database = "ymes", Username = "postgres", Password = pass[4], Pooling = false, Timeout = 3 };
await using var admin = new NpgsqlConnection(db.ConnectionString); await admin.OpenAsync();
await using (var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()", admin))
await using (var r = await cmd.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0) != id || r.GetString(1) != data || r.GetString(2) != "ymes" || r.GetString(3) != "127.0.0.1" || r.GetInt32(4) != 15581) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql) { await using var cmd = new NpgsqlCommand(sql, admin); await cmd.ExecuteNonQueryAsync(); }
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE ss308_http_reader;
CREATE TABLE "YMES".tblsysbin(binno varchar(10) PRIMARY KEY,binorder numeric(3,0) DEFAULT 99,
 datastamp numeric(11,0) DEFAULT 0,creator varchar(10),createdate timestamp(0),reviser varchar(10),revisedate timestamp(0));
GRANT USAGE ON SCHEMA "YMES" TO ss308_http_reader; GRANT SELECT ON "YMES".tblsysbin TO ss308_http_reader;
INSERT INTO "YMES".tblsysbin(binno,binorder,datastamp,creator,createdate) VALUES
 ('LOW',1,3,'QA','2026-12-03 01:02:03'),('A%',2,NULL,NULL,NULL),('A_',2,2,NULL,NULL),
 ('NULL',NULL,NULL,NULL,NULL),('é',3,1,NULL,NULL),('晶🙂',4,1,NULL,NULL);
""");
db.Options = "-c role=ss308_http_reader"; await using var ds = NpgsqlDataSource.Create(db.ConnectionString);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(new Fixture(new PostgresBinSource(ds)));
builder.Services.AddTransient<IBinPermission>(s => s.GetRequiredService<Fixture>().GatePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddTransient<IBinSource>(s => s.GetRequiredService<Fixture>().SourcePresent ? s.GetRequiredService<Fixture>() : null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => {}); builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
try
{
    var url = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(url.Host, out var address) || !IPAddress.IsLoopback(address)) throw new Exception("HTTP not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = url, Timeout = TimeSpan.FromSeconds(10) };
    var f = app.Services.GetRequiredService<Fixture>(); var n = 0;
    void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); n++; Console.WriteLine("PASS " + label); }
    const string path = "/api/sys/bins";
    Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "anonymous");
    client.DefaultRequestHeaders.Add("X-QA-Actor", "blank"); Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.Unauthorized && f.Reads == 0, "blank actor");
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor", "QA-A");
    f.GatePresent = false; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing gate"); f.GatePresent = true;
    f.SourcePresent = false; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "missing source"); f.SourcePresent = true;
    f.Allow = false; Check((await client.GetAsync(path + "?actor=forged")).StatusCode == HttpStatusCode.Forbidden && f.Reads == 0 && f.Actor == "QA-A", "server actor and deny before source"); f.Allow = true;
    f.FailGate = true; Check((await client.GetAsync(path)).StatusCode == HttpStatusCode.ServiceUnavailable && f.Reads == 0, "gate error"); f.FailGate = false;
    foreach (var query in new[] { "?page=0", "?page=100001", "?pageSize=101", "?pageSize=0", "?search=A%00B", "?search=ABCDEFGHIJK" })
        Check((await client.GetAsync(path + query)).StatusCode == HttpStatusCode.BadRequest && f.Reads == 0, "validation " + query);
    var result = await client.GetAsync(path + "?pageSize=100");
    using (var doc = JsonDocument.Parse(await result.Content.ReadAsStringAsync()))
    {
        var rows = doc.RootElement; var names = rows.EnumerateArray().Select(x => x.GetProperty("binNo").GetString()).ToArray();
        var first = rows[0]; var last = rows[rows.GetArrayLength()-1];
        Check(result.StatusCode == HttpStatusCode.OK && first.EnumerateObject().Count() == 7 && first.GetProperty("binNo").GetString() == "LOW" && first.GetProperty("binOrder").GetDecimal() == 1 && first.GetProperty("createDate").ValueKind == JsonValueKind.String, "seven fields and timestamp");
        Check(names.SequenceEqual(["LOW","A%","A_","é","晶🙂","NULL"]) && last.GetProperty("binOrder").ValueKind == JsonValueKind.Null && last.GetProperty("dataStamp").ValueKind == JsonValueKind.Null, "order tie and null last");
    }
    Check(result.Headers.CacheControl?.NoStore == true, "no-store");
    var literal = await client.GetAsync(path + "?search=%25"); using (var doc = JsonDocument.Parse(await literal.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetArrayLength() == 1 && doc.RootElement[0].GetProperty("binNo").GetString() == "A%", "literal percent");
    var unicode = await client.GetAsync(path + "?search=" + Uri.EscapeDataString("晶🙂")); using (var doc = JsonDocument.Parse(await unicode.Content.ReadAsStringAsync()))
        Check(doc.RootElement.GetArrayLength() == 1 && doc.RootElement[0].GetProperty("binNo").GetString() == "晶🙂", "Unicode literal");
    var p1 = await client.GetAsync(path + "?search=A&pageSize=1&page=1"); var p2 = await client.GetAsync(path + "?search=A&pageSize=1&page=2");
    using (var a = JsonDocument.Parse(await p1.Content.ReadAsStringAsync())) using (var b = JsonDocument.Parse(await p2.Content.ReadAsStringAsync()))
        Check(a.RootElement[0].GetProperty("binNo").GetString() == "A%" && b.RootElement[0].GetProperty("binNo").GetString() == "A_", "stable two-page tie order");
    Check((await client.PostAsync(path, new StringContent("{}"))).StatusCode == HttpStatusCode.MethodNotAllowed, "no mutation route");
    await Exec("INSERT INTO \"YMES\".tblsysbin(binno,binorder,datastamp) VALUES('NAN',5,'NaN')");
    Check((await client.GetAsync(path + "?search=NAN")).StatusCode == HttpStatusCode.ServiceUnavailable, "numeric NaN fails closed");
    await Exec("REVOKE SELECT ON \"YMES\".tblsysbin FROM ss308_http_reader");
    var fail = await client.GetAsync(path); Check(fail.StatusCode == HttpStatusCode.ServiceUnavailable && !(await fail.Content.ReadAsStringAsync()).Contains("permission denied", StringComparison.OrdinalIgnoreCase), "missing SELECT sanitized");
    using var cancelled = new CancellationTokenSource(); cancelled.Cancel(); var propagated = false;
    try { await CandidateHandler.ReadAsync("QA-A", null, 1, 50, f, f, cancelled.Token); } catch (OperationCanceledException) { propagated = true; }
    Check(propagated, "pre-cancellation");
    Console.WriteLine($"{n} actual MVC and synthetic PG checks passed.");
}
finally { await app.StopAsync(); await app.DisposeAsync(); }
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() { var value = Request.Headers["X-QA-Actor"].ToString(); if (value.Length == 0) return Task.FromResult(AuthenticateResult.NoResult()); return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, value == "blank" ? " " : value)], Scheme.Name)), Scheme.Name))); }
}
sealed class Fixture(IBinSource inner) : IBinPermission, IBinSource
{
    public bool GatePresent = true, SourcePresent = true, Allow = true, FailGate; public int Reads; public string? Actor;
    public Task<bool> CanReadAsync(string actor, CancellationToken ct) { ct.ThrowIfCancellationRequested(); Actor = actor; if (FailGate) throw new Exception("fake gate failure"); return Task.FromResult(Allow); }
    public async Task<IReadOnlyList<BinRow>> ReadAsync(BinQuery query, CancellationToken ct) { Reads++; return await inner.ReadAsync(query, ct); }
}

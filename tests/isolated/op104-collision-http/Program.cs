using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Npgsql;

// Fixed disposable loopback target; not configurable via environment or HTTP.
const string root = @"D:\YMes\.tools\pg14-local-qa-20261202\op104-http-qa";
const string dataDir = "D:/YMes/.tools/pg14-local-qa-20261202/op104-http-qa/data";
var id = File.ReadAllText(Path.Combine(root, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Invalid test cluster ID");
var cb = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15566, Database = "op104_http_qa", Username = "postgres", Pooling = false, Timeout = 5, CommandTimeout = 10 };
cb["Passfile"] = Path.Combine(root, "pgpass.txt");
await using var admin = new NpgsqlConnection(cb.ConnectionString); await admin.OpenAsync();
await using (var check = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')", admin))
await using (var row = await check.ExecuteReaderAsync())
    if (!await row.ReadAsync() || row.GetString(0) != id || row.GetString(1) != "127.0.0.1" || row.GetInt32(2) != 15566 || row.GetString(3) != "op104_http_qa" || row.GetString(4).Replace('\\', '/') != dataDir) throw new Exception("Refusing target");

await using (var setup = new NpgsqlCommand("""
CREATE ROLE op104_browser_role NOLOGIN; CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblopbasis (
 opno varchar(20) PRIMARY KEY,opname varchar(200) NOT NULL,optype varchar(20),opclass numeric(1,0) NOT NULL,
 opshortname varchar(200),oporder numeric(6,0),description varchar(255),psno varchar(50),materialoption numeric(1,0),
 multioperatormode numeric(1,0),printoutonruncard numeric(1,0),spcinspabnormalholdlot numeric(1,0),
 stdunitruntime numeric(6,2) NOT NULL,countopunitqty numeric(6,0) NOT NULL,stdqueuetime numeric(6,2) NOT NULL,
 issuestate numeric(1,0) NOT NULL,datastamp numeric(11,0),createdate timestamp,reviser varchar(10),revisedate timestamp);
INSERT INTO "YMES".tblopbasis(opno,opname,optype,opclass,stdunitruntime,countopunitqty,stdqueuetime,issuestate,datastamp)
VALUES ('QA-TEST','upper','T',0,0,1,0,0,5),('qa-test','lower','T',0,0,1,0,0,5),('QA-TEST-ONE','single','T',0,0,1,0,0,5),
       ('QA-BROWSER','upper','T',0,0,1,0,0,5),('qa-browser','lower','T',0,0,1,0,0,5),('QA-BROWSER-ONE','single','T',0,0,1,0,0,5);
GRANT USAGE ON SCHEMA "YMES" TO op104_browser_role;
GRANT SELECT, UPDATE ON "YMES".tblopbasis TO op104_browser_role;
""", admin)) await setup.ExecuteNonQueryAsync();

var worker = new NpgsqlConnectionStringBuilder(cb.ConnectionString) { Options = "-c role=op104_browser_role", ApplicationName = "op104-http-qa" };
await using var dataSource = NpgsqlDataSource.Create(worker.ConnectionString);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = [], EnvironmentName = "Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 53632));
builder.Services.AddSingleton(dataSource);
builder.Services.AddSingleton<IOperationRepository, PostgresOperationRepository>();
builder.Services.AddSingleton<IMasterDataRepository, PostgresMasterDataRepository>();
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _ => { });
builder.Services.AddAuthorization(); builder.Services.AddControllers().AddApplicationPart(typeof(MasterDataController).Assembly);
var app = builder.Build();
app.Use(async (context, next) => {
    var path = context.Request.Path.Value ?? "";
    var allowed = (context.Request.Method == "GET" && (path == "/" || path == "/qa/status")) ||
        (context.Request.Method == "POST" && new[] { "/api/operations/QA-TEST/approve", "/api/operations/QA-TEST-ONE/approve", "/api/operations/QA-BROWSER/approve", "/api/operations/QA-BROWSER-ONE/approve" }.Contains(path, StringComparer.Ordinal));
    if (!allowed) { context.Response.StatusCode = 404; return; }
    await next();
});
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers().RequireAuthorization();
app.MapGet("/qa/status", async () => {
    var rows = new List<object>();
    await using var c = await dataSource.OpenConnectionAsync();
    await using var q = new NpgsqlCommand("SELECT opno,issuestate::int,datastamp::bigint FROM \"YMES\".tblopbasis WHERE lower(opno) IN ('qa-browser','qa-browser-one') ORDER BY opno COLLATE \"C\"", c);
    await using var r = await q.ExecuteReaderAsync();
    while (await r.ReadAsync()) rows.Add(new { no = r.GetString(0), state = r.GetInt32(1), stamp = r.GetInt64(2) });
    return Results.Ok(rows);
});
app.MapGet("/", () => Results.Content("""
<!doctype html><meta charset="utf-8"><title>作業站鍵值隔離測試</title>
<h1>作業站鍵值隔離測試</h1><p>本機合成資料與隔離資料庫，沒有連線正式系統。</p>
<button onclick="run()">核對衝突與單筆核准</button><pre id="result">等待測試</pre>
<script>async function run(){let a=await fetch('/api/operations/QA-BROWSER/approve',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({dataStamp:5})});let b=await fetch('/api/operations/QA-BROWSER-ONE/approve',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({dataStamp:5})});let rows=await (await fetch('/qa/status')).json();document.querySelector('#result').textContent='大小寫衝突核准：'+a.status+'（預期 409）\n唯一作業站核准：'+b.status+'（預期 200）\n'+JSON.stringify(rows,null,2)}</script>
""", "text/html; charset=utf-8"));
await app.StartAsync();
try {
    using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri("http://127.0.0.1:53632"), Timeout = TimeSpan.FromSeconds(10) };
    var conflict = await client.PostAsJsonAsync("/api/operations/QA-TEST/approve", new { dataStamp = 5 });
    if (conflict.StatusCode != HttpStatusCode.Conflict) throw new Exception("Expected conflict for ambiguous keys");
    await using (var q = new NpgsqlCommand("SELECT count(*) FROM \"YMES\".tblopbasis WHERE lower(opno)='qa-test' AND issuestate=0 AND datastamp=5", admin))
        if ((long)(await q.ExecuteScalarAsync())! != 2) throw new Exception("Ambiguous rows changed");
    var ok = await client.PostAsJsonAsync("/api/operations/QA-TEST-ONE/approve", new { dataStamp = 5 });
    if (ok.StatusCode != HttpStatusCode.OK) throw new Exception("Expected unique approval success");
    await using (var q = new NpgsqlCommand("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno='QA-TEST-ONE' AND issuestate=2 AND datastamp=6", admin))
        if ((long)(await q.ExecuteScalarAsync())! != 1) throw new Exception("Unique row did not update exactly once");
    Console.WriteLine("PASS real MVC conflict 409 with both rows unchanged; unique approval 200 with one exact update; synthetic PG only. Host ready: http://127.0.0.1:53632/");
    await app.WaitForShutdownAsync();
} finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "QA"), new Claim(ClaimTypes.Name, "QA")], Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}

using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using Ss401EventReadHttpPg;

const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\ss401-http-pg-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/ss401-http-pg-qa/data";
const string dbName = "ss401_event_qa";
const int port = 15587;
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster identity");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != port.ToString() || pass[3] != "postgres") throw new Exception("Unexpected credentials target");
var cs = new NpgsqlConnectionStringBuilder { Host="127.0.0.1", Port=port, Database=dbName, Username="postgres", Password=pass[4], Pooling=false, Timeout=3 };
await using var admin = new NpgsqlConnection(cs.ConnectionString);
await admin.OpenAsync();
await using (var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()", admin))
await using (var r = await cmd.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0)!=id || r.GetString(1)!=data || r.GetString(2)!=dbName || r.GetString(3)!="127.0.0.1" || r.GetInt32(4)!=port) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql) { await using var cmd = new NpgsqlCommand(sql, admin); await cmd.ExecuteNonQueryAsync(); }
await Exec("""
DROP SCHEMA IF EXISTS "YMES" CASCADE;
DROP ROLE IF EXISTS ss401_test_reader;
CREATE SCHEMA "YMES";
CREATE ROLE ss401_test_reader NOLOGIN;
CREATE TABLE "YMES".tblsyseventlog(userid varchar(10) NOT NULL,recorddate timestamp(0) NOT NULL,
 servicename varchar(30) NOT NULL,description text,keyfield varchar(1000),keyvalue varchar(1000),computername varchar(50));
GRANT USAGE ON SCHEMA "YMES" TO ss401_test_reader;
GRANT SELECT ON "YMES".tblsyseventlog TO ss401_test_reader;
INSERT INTO "YMES".tblsyseventlog VALUES
 ('QA','2026-12-01 10:00:00','S','first','TYPE','X%_\literal',NULL),
 ('QA','2026-12-01 10:00:00','S',NULL,'TYPE','X%_\literal','PC'),
 ('QB','2026-12-01 10:01:00','S','last',NULL,NULL,NULL),
 ('QC','2026-12-01 10:01:01','S','outside',NULL,NULL,NULL);
""");
cs.Options = "-c role=ss401_test_reader";
await using var ds = NpgsqlDataSource.Create(cs.ConnectionString);
var fixture = new Fixture(ds);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args=[], EnvironmentName="Production" });
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));
builder.Services.AddSingleton(fixture);
builder.Services.AddTransient<IEventPermission>(s => { var f=s.GetRequiredService<Fixture>(); f.GateResolves++; if(f.GateFactoryFails)throw new Exception("synthetic"); return f.GatePresent ? f : null!; });
builder.Services.AddTransient<IEventSource>(s => { var f=s.GetRequiredService<Fixture>(); f.SourceResolves++; if(f.SourceFactoryFails)throw new Exception("synthetic"); return f.SourcePresent ? f : null!; });
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions, QaAuth>("QA", _=>{});
builder.Services.AddAuthorization(); builder.Services.AddControllers();
var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
if (args.Contains("--serve"))
{
    app.MapGet("/", () => Results.Content("""
        <!doctype html><html lang="zh-Hant"><meta charset="utf-8"><meta http-equiv="Content-Security-Policy" content="connect-src 'self'; img-src 'self' data: blob:"><title>SS401 隔離測試</title>
        <h1>SS401 合成事件查詢</h1><p>真 MVC 與專屬本機測試資料庫；假身分、假授權。所有事件皆為合成資料。</p>
        <button id="valid">有效查詢</button> <button id="denied">拒絕授權</button> <button id="overflow">101 筆上限</button>
        <pre id="result" role="status">尚未查詢</pre>
        <script>
        for(const mode of ['valid','denied','overflow']) document.getElementById(mode).onclick=async()=>{
          const buttons=[...document.querySelectorAll('button')];buttons.forEach(x=>x.disabled=true);
          try{
            const setup=await fetch('/qa/scenario/'+mode,{method:'POST'});if(!setup.ok)throw Error('合成資料初始化失敗');
            const response=await fetch('/api/system/event-log?from=2026-12-01T10:00:00&to=2026-12-01T10:01:00',{headers:{'X-QA-Actor':'QA-A'}});
            const body=await response.json();document.getElementById('result').textContent='HTTP '+response.status+'\n回傳事件筆數：'+(Array.isArray(body)?body.length:0)+'\n'+(Array.isArray(body)?JSON.stringify(body):'未回傳事件資料');
          }catch(e){document.getElementById('result').textContent='測試入口錯誤：'+e}
          finally{buttons.forEach(x=>x.disabled=false)}
        };
        </script></html>
        """, "text/html; charset=utf-8"));
    app.MapPost("/qa/scenario/{mode}", async (string mode) =>
    {
        if (mode is not ("valid" or "denied" or "overflow")) return Results.BadRequest();
        fixture.Access = mode == "denied" ? EventAccess.Denied : EventAccess.Full;
        await Exec("""
            TRUNCATE "YMES".tblsyseventlog;
            INSERT INTO "YMES".tblsyseventlog(userid,recorddate,servicename,description,keyvalue)
            VALUES('QA','2026-12-01 10:00:00','TEST','synthetic event','QA-KEY'),
                  ('QA','2026-12-01 10:00:00','TEST','synthetic duplicate','QA-KEY');
            """);
        if (mode == "overflow") await Exec("""
            INSERT INTO "YMES".tblsyseventlog(userid,recorddate,servicename,description)
            SELECT 'QA','2026-12-01 10:00:00','TEST','synthetic overflow' FROM generate_series(1,99);
            """);
        return Results.Ok();
    });
}
await app.StartAsync();
try
{
    var uri = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
    if (!IPAddress.TryParse(uri.Host,out var ip) || !IPAddress.IsLoopback(ip)) throw new Exception("HTTP not loopback");
    using var client = new HttpClient(new HttpClientHandler { UseProxy=false }) { BaseAddress=uri, Timeout=TimeSpan.FromSeconds(20) };
    const string route="/api/system/event-log";
    const string valid="?from=2026-12-01T10:00:00&to=2026-12-01T10:01:00";
    var n=0;
    void Check(bool condition,string label) { if (!condition) throw new Exception("FAIL "+label); n++; Console.WriteLine("PASS "+label); }
    Check((await client.GetAsync(route+valid)).StatusCode==HttpStatusCode.Unauthorized && fixture.SourceResolves==0,"anonymous denied");
    client.DefaultRequestHeaders.Add("X-QA-Actor","MISSING");
    Check((await client.GetAsync(route+valid)).StatusCode==HttpStatusCode.Unauthorized && fixture.SourceResolves==0,"missing actor");
    client.DefaultRequestHeaders.Remove("X-QA-Actor"); client.DefaultRequestHeaders.Add("X-QA-Actor","QA-A");
    fixture.GatePresent=false;
    Check((await client.GetAsync(route+valid)).StatusCode==HttpStatusCode.ServiceUnavailable && fixture.SourceResolves==0,"missing gate");
    fixture.GatePresent=true; fixture.Access=EventAccess.Denied;
    Check((await client.GetAsync(route+valid+"&actor=forged&scope=all")).StatusCode==HttpStatusCode.Forbidden && fixture.SourceResolves==0 && fixture.Actor=="QA-A","deny and server identity");
    fixture.Access=EventAccess.Full; fixture.GateFails=true;
    Check((await client.GetAsync(route+valid)).StatusCode==HttpStatusCode.ServiceUnavailable && fixture.SourceResolves==0,"gate failure before source");
    fixture.GateFails=false;
    fixture.GateFactoryFails=true;
    Check((await client.GetAsync(route+valid)).StatusCode==HttpStatusCode.ServiceUnavailable && fixture.SourceResolves==0,"gate factory failure");
    fixture.GateFactoryFails=false;
    Check((await client.GetAsync(route+"?from=2026-12-01T10:00:00Z&to=2026-12-01T10:01:00")).StatusCode==HttpStatusCode.BadRequest && fixture.SourceResolves==0,"timezone suffix rejected");
    Check((await client.GetAsync(route+"?from=2026-12-02T00:00:00&to=2026-12-01T00:00:00")).StatusCode==HttpStatusCode.BadRequest && fixture.SourceResolves==0,"reverse date rejected");
    Check((await client.GetAsync(route+"?from=2026-01-01T00:00:00&to=2026-02-02T00:00:00")).StatusCode==HttpStatusCode.BadRequest && fixture.SourceResolves==0,"date span cap");
    Check((await client.GetAsync(route+valid+"&prefix=%00")).StatusCode==HttpStatusCode.BadRequest && fixture.SourceResolves==0,"NUL rejected");
    fixture.SourcePresent=false;
    Check((await client.GetAsync(route+valid)).StatusCode==HttpStatusCode.ServiceUnavailable,"missing source");
    fixture.SourcePresent=true; fixture.SourceFactoryFails=true;
    Check((await client.GetAsync(route+valid)).StatusCode==HttpStatusCode.ServiceUnavailable,"source factory failure");
    fixture.SourceFactoryFails=false;
    var result=await client.GetAsync(route+valid);
    using (var json=JsonDocument.Parse(await result.Content.ReadAsStringAsync()))
    {
        Check(result.StatusCode==HttpStatusCode.OK && json.RootElement.GetArrayLength()==3,"inclusive endpoints, outside excluded");
        Check(json.RootElement.EnumerateArray().Count(x=>x.GetProperty("userId").GetString()=="QA")==2,"same-second duplicate preserved");
        Check(json.RootElement.EnumerateArray().Any(x=>x.GetProperty("description").ValueKind==JsonValueKind.Null && x.GetProperty("computerName").GetString()=="PC"),"nullable fields preserved");
    }
    Check(result.Headers.CacheControl?.NoStore==true,"no-store");
    var literal=await client.GetAsync(route+valid+"&prefix="+Uri.EscapeDataString("X%_\\"));
    using (var json=JsonDocument.Parse(await literal.Content.ReadAsStringAsync()))
        Check(json.RootElement.GetArrayLength()==2,"prefix percent underscore backslash literal");
    var exact=await client.GetAsync(route+valid+"&userId=QB");
    using (var json=JsonDocument.Parse(await exact.Content.ReadAsStringAsync())) Check(json.RootElement.GetArrayLength()==1,"exact userid");
    await Exec("""INSERT INTO "YMES".tblsyseventlog(userid,recorddate,servicename,keyvalue) VALUES ('UN','2026-12-01 10:00:00','S','😀prefix');""");
    var unicode=await client.GetAsync(route+valid+"&prefix="+Uri.EscapeDataString("😀"));
    using (var json=JsonDocument.Parse(await unicode.Content.ReadAsStringAsync())) Check(json.RootElement.GetArrayLength()==1,"non-BMP literal prefix");
    var previousResolves=fixture.SourceResolves;
    var invalidUnicode=await EventReadHandler.ReadAsync("QA","2026-12-01T10:00:00","2026-12-01T10:01:00",null,null,null,"\ud800",()=>fixture,()=>{fixture.SourceResolves++;return fixture;},CancellationToken.None);
    Check(invalidUnicode.Status==400 && fixture.SourceResolves==previousResolves,"unpaired surrogate rejected before source");
    Check((await client.PostAsync(route,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no mutation route");
    await Exec("""TRUNCATE "YMES".tblsyseventlog; INSERT INTO "YMES".tblsyseventlog(userid,recorddate,servicename,description) SELECT 'U','2026-12-01 10:00:00','S','x' FROM generate_series(1,100);""");
    result=await client.GetAsync(route+valid);
    using (var json=JsonDocument.Parse(await result.Content.ReadAsStringAsync())) Check(json.RootElement.GetArrayLength()==100,"100 same-second rows accepted");
    await Exec("""INSERT INTO "YMES".tblsyseventlog(userid,recorddate,servicename) VALUES ('U','2026-12-01 10:00:00','S');""");
    var materializations=fixture.Materializations;
    result=await client.GetAsync(route+valid);
    Check((int)result.StatusCode==413 && fixture.Materializations==materializations && !(await result.Content.ReadAsStringAsync()).Contains("userid",StringComparison.OrdinalIgnoreCase),"101 rejected before row materialization");
    await Exec("""TRUNCATE "YMES".tblsyseventlog; INSERT INTO "YMES".tblsyseventlog(userid,recorddate,servicename,description) VALUES('U','2026-12-01 10:00:00','S',repeat('x',131070));""");
    result=await client.GetAsync(route+valid); Check(result.StatusCode==HttpStatusCode.OK,"exactly 128 KiB UTF8 accepted");
    await Exec("""UPDATE "YMES".tblsyseventlog SET description=repeat('x',131071);""");
    materializations=fixture.Materializations; result=await client.GetAsync(route+valid);
    Check((int)result.StatusCode==413 && fixture.Materializations==materializations,"text cap rejected before row materialization");
    await Exec("""UPDATE "YMES".tblsyseventlog SET description=repeat(chr(1),100000);""");
    materializations=fixture.Materializations; result=await client.GetAsync(route+valid);
    Check((int)result.StatusCode==413 && fixture.Materializations==materializations+1,"JSON escaping size separately bounded");
    await Exec("""UPDATE "YMES".tblsyseventlog SET description='snapshot-before';""");
    fixture.AfterPreflight = async ct => { await Exec("""UPDATE "YMES".tblsyseventlog SET description=repeat('x',200000);"""); };
    result=await client.GetAsync(route+valid);
    using(var json=JsonDocument.Parse(await result.Content.ReadAsStringAsync()))
        Check(result.StatusCode==HttpStatusCode.OK && json.RootElement[0].GetProperty("description").GetString()=="snapshot-before","repeatable read holds preflight snapshot despite concurrent update");
    fixture.AfterPreflight=null;
    materializations=fixture.Materializations; result=await client.GetAsync(route+valid);
    Check((int)result.StatusCode==413 && fixture.Materializations==materializations,"next transaction sees oversized update");
    await Exec("""UPDATE "YMES".tblsyseventlog SET description='cancel-test';""");
    using(var midCancel=new CancellationTokenSource())
    {
        var observed=0;
        var source=new PostgresEventSource(ds, _=>{midCancel.Cancel();return Task.CompletedTask;}, ()=>observed++);
        var interrupted=false;
        try { await source.ReadAsync(new EventQuery(new DateTime(2026,12,1,10,0,0),new DateTime(2026,12,1,10,1,0),"","","",""),midCancel.Token); }
        catch(OperationCanceledException){interrupted=true;}
        Check(interrupted && observed==0,"cancel after preflight before row materialization");
    }
    await Exec("""REVOKE SELECT ON "YMES".tblsyseventlog FROM ss401_test_reader;""");
    result=await client.GetAsync(route+valid);
    Check(result.StatusCode==HttpStatusCode.ServiceUnavailable && !(await result.Content.ReadAsStringAsync()).Contains("permission denied",StringComparison.OrdinalIgnoreCase),"revoked select sanitized");
    using var cancel = new CancellationTokenSource(); cancel.Cancel();
    var cancelled=false;try { await EventReadHandler.ReadAsync("QA","2026-12-01T10:00:00","2026-12-01T10:01:00",null,null,null,null,()=>fixture,()=>fixture,cancel.Token); } catch(OperationCanceledException){cancelled=true;}
    Check(cancelled,"pre-cancellation propagated");
    Console.WriteLine($"{n} isolated actual MVC and PostgreSQL assertions passed.");
    if (args.Contains("--serve"))
    {
        await Exec("""GRANT SELECT ON "YMES".tblsyseventlog TO ss401_test_reader;""");
        fixture.Access = EventAccess.Full;
        Console.WriteLine("SS401 QA URL " + uri);
        await app.WaitForShutdownAsync();
    }
}
finally { await app.StopAsync(); await app.DisposeAsync(); }

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var value=Request.Headers["X-QA-Actor"].ToString();
        if(value.Length==0)return Task.FromResult(AuthenticateResult.NoResult());
        Claim[] claims=value=="MISSING" ? [] : [new Claim(ClaimTypes.NameIdentifier,value)];
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));
    }
}
sealed class Fixture(NpgsqlDataSource ds):IEventPermission,IEventSource
{
    public bool GatePresent=true,SourcePresent=true,GateFactoryFails,SourceFactoryFails,GateFails;
    public EventAccess Access=EventAccess.Full;
    public int GateResolves,SourceResolves,Materializations;
    public string? Actor;
    public Func<CancellationToken,Task>? AfterPreflight;
    public Task<EventAccess> AuthorizeFullAsync(string actor,CancellationToken ct) { ct.ThrowIfCancellationRequested();Actor=actor;if(GateFails)throw new Exception("synthetic");return Task.FromResult(Access); }
    public Task<EventBatch> ReadAsync(EventQuery query,CancellationToken ct) =>
        new PostgresEventSource(ds,AfterPreflight,()=>Materializations++).ReadAsync(query,ct);
}

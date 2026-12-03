using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;
using YMes.Api.Quality;

// Test-only fixture. Verify a freshly-created, disposable local cluster before any DDL/DML.
const string run=@"D:\YMes\.tools\pg14-local-qa-20261202\qc405-http-pg-qa";
const string data="D:/YMes/.tools/pg14-local-qa-20261202/qc405-http-pg-qa/data";
var id=File.ReadAllText(Path.Combine(run,"cluster-id.txt")).Trim();
if(!ulong.TryParse(id,out _)||id=="7483802566828922547")throw new Exception("Unsafe cluster identity");
var pass=File.ReadAllText(Path.Combine(run,"pgpass.txt")).Trim().Split(':',5);
if(pass.Length!=5||pass[0]!="127.0.0.1"||pass[1]!="15579"||pass[3]!="postgres")throw new Exception("Unexpected credentials target");
var db=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15579,Database="ymes",Username="postgres",Password=pass[4],Pooling=false,Timeout=3};
await using var admin=new NpgsqlConnection(db.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()",admin))
await using(var r=await cmd.ExecuteReaderAsync())
    if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!=data||r.GetString(2)!="ymes"||r.GetString(3)!="127.0.0.1"||r.GetInt32(4)!=15579)throw new Exception("Cluster identity mismatch");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE qc405_http_reader;
CREATE TABLE "YMES".tblqcholddispgroupbasis(groupno varchar(20) PRIMARY KEY,groupname varchar(50) NOT NULL,
 departmentno varchar(20),description varchar(255),creator varchar(10),createdate timestamp,
 issuestate numeric(1,0) NOT NULL DEFAULT 0,datastamp numeric(11,0) DEFAULT 0,reviser varchar(10),revisedate timestamp);
GRANT USAGE ON SCHEMA "YMES" TO qc405_http_reader;
GRANT SELECT ON "YMES".tblqcholddispgroupbasis TO qc405_http_reader;
INSERT INTO "YMES".tblqcholddispgroupbasis(groupno,groupname,issuestate,datastamp,createdate) VALUES
 ('QA-0','zero',0,NULL,'2026-12-03 01:02:03'),('QA-1','one',1,1,NULL),('QA-2','two',2,2,NULL),('QA-X','unused',-1,3,NULL),('Q%_LIT','literal',0,0,NULL);
""");
db.Options="-c role=qc405_http_reader";await using var ds=NpgsqlDataSource.Create(db.ConnectionString);
var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton(new Fixture(new PostgresHoldDispositionGroupReadSource(ds)));
builder.Services.AddTransient<IHoldDispositionGroupReadPermission>(s=>s.GetRequiredService<Fixture>().GatePresent?s.GetRequiredService<Fixture>():null!);
builder.Services.AddTransient<IHoldDispositionGroupReadSource>(s=>s.GetRequiredService<Fixture>().SourcePresent?s.GetRequiredService<Fixture>():null!);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try
{
 var url=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
 if(!IPAddress.TryParse(url.Host,out var address)||!IPAddress.IsLoopback(address))throw new Exception("HTTP not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=url,Timeout=TimeSpan.FromSeconds(10)};
 var f=app.Services.GetRequiredService<Fixture>();var n=0;void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);n++;Console.WriteLine("PASS "+label);}
 const string path="/api/qc/hold-disposition-groups";
 Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized&&f.Reads==0,"anonymous denied");
 client.DefaultRequestHeaders.Add("X-QA-Actor","blank");Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized&&f.Reads==0,"blank claim denied");client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","QA-A");
 f.GatePresent=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing gate");f.GatePresent=true;
 f.SourcePresent=false;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"missing source");f.SourcePresent=true;
 f.Allow=false;Check((await client.GetAsync(path+"?actor=forged&scope=all")).StatusCode==HttpStatusCode.Forbidden&&f.Reads==0&&f.Actor=="QA-A","deny before source and server actor");f.Allow=true;
 f.FailGate=true;Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.ServiceUnavailable&&f.Reads==0,"gate failure");f.FailGate=false;
 Check((await client.GetAsync(path+"?searchFieldName=Description&searchFieldValue=x")).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"field allowlist");
 Check((await client.GetAsync(path+"?searchFieldValue=x")).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"search requires field");
 Check((await client.GetAsync(path+"?searchFieldName=GroupNo&searchFieldValue="+new string('a',201))).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"search length");
 Check((await client.GetAsync(path+"?searchFieldName=GroupNo&searchFieldValue=A%00B")).StatusCode==HttpStatusCode.BadRequest&&f.Reads==0,"NUL rejected");
 var result=await client.GetAsync(path+"?searchFieldName=GroupNo&searchFieldValue=qa-");
 using(var doc=JsonDocument.Parse(await result.Content.ReadAsStringAsync()))
 {
  var rows=doc.RootElement;var row=rows.EnumerateArray().Single(x=>x.GetProperty("groupNo").GetString()=="QA-0");
  Check(result.StatusCode==HttpStatusCode.OK&&rows.GetArrayLength()==4&&row.EnumerateObject().Count()==10&&row.GetProperty("dataStamp").ValueKind==JsonValueKind.Null&&row.GetProperty("createDate").ValueKind==JsonValueKind.String,"real PG 10-field JSON and null");
  Check(rows.EnumerateArray().Select(x=>x.GetProperty("issueState").GetInt32()).Distinct().Count()==4,"four states preserved");
 }
 Check(result.Headers.CacheControl?.NoStore==true,"no-store header");
 var literal=await client.GetAsync(path+"?searchFieldName=GroupNo&searchFieldValue=%25_");
 using(var doc=JsonDocument.Parse(await literal.Content.ReadAsStringAsync()))Check(doc.RootElement.GetArrayLength()==1&&doc.RootElement[0].GetProperty("groupNo").GetString()=="Q%_LIT","literal wildcard search");
 Check((await client.PostAsync(path,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"no mutation route");
 await Exec("DELETE FROM \"YMES\".tblqcholddispgroupbasis; INSERT INTO \"YMES\".tblqcholddispgroupbasis(groupno,groupname) SELECT 'Q-'||lpad(i::text,4,'0'),'QA' FROM generate_series(1,500) i");
 var cap=await client.GetAsync(path);using(var doc=JsonDocument.Parse(await cap.Content.ReadAsStringAsync()))Check(cap.StatusCode==HttpStatusCode.OK&&doc.RootElement.GetArrayLength()==500,"500 unique rows accepted");
 await Exec("INSERT INTO \"YMES\".tblqcholddispgroupbasis(groupno,groupname) VALUES('Q-0501','QA')");
 var overflow=await client.GetAsync(path);Check((int)overflow.StatusCode==413&&!(await overflow.Content.ReadAsStringAsync()).Contains("Q-0001"),"501 rejected without partial data");
 await Exec("REVOKE SELECT ON \"YMES\".tblqcholddispgroupbasis FROM qc405_http_reader");
 var failed=await client.GetAsync(path);Check(failed.StatusCode==HttpStatusCode.ServiceUnavailable&&!(await failed.Content.ReadAsStringAsync()).Contains("permission denied",StringComparison.OrdinalIgnoreCase),"missing SELECT sanitized");
 using var cancelled=new CancellationTokenSource();cancelled.Cancel();var propagated=false;try{await HoldDispositionGroupReadHandler.ReadAsync("QA-A",null,null,f,f,cancelled.Token);}catch(OperationCanceledException){propagated=true;}Check(propagated,"pre-cancellation propagated");
 Console.WriteLine($"{n} actual MVC and synthetic PG checks passed.");
}
finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder):AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
{
 protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var value=Request.Headers["X-QA-Actor"].ToString();if(value.Length==0)return Task.FromResult(AuthenticateResult.NoResult());var actor=value=="blank"?" ":value;return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,actor)],Scheme.Name)),Scheme.Name)));}
}
sealed class Fixture(IHoldDispositionGroupReadSource inner):IHoldDispositionGroupReadPermission,IHoldDispositionGroupReadSource
{
 public bool GatePresent=true,SourcePresent=true,Allow=true,FailGate;public int Reads;public string? Actor;
 public Task<bool> CanReadAsync(string actor,CancellationToken ct){ct.ThrowIfCancellationRequested();Actor=actor;if(FailGate)throw new Exception("fake gate failure");return Task.FromResult(Allow);}
 public async Task<IReadOnlyList<HoldDispositionGroupRow>> ReadAsync(HoldDispositionGroupQuery q,CancellationToken ct){Reads++;return await inner.ReadAsync(q,ct);}
}

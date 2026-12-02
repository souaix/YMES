using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MES.Api.Controllers;
using MES.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Npgsql;

const string root=@"D:\YMes\.tools\pg14-local-qa-20261202\mtlfeature-actor-qa";
const string dataDir="D:/YMes/.tools/pg14-local-qa-20261202/mtlfeature-actor-qa/data";
var id=File.ReadAllText(Path.Combine(root,"cluster-id.txt")).Trim();
if(!ulong.TryParse(id,out _)||id=="7483802566828922547")throw new Exception("invalid test cluster");
var cb=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15558,Database="mtlfeature_actor_test2",Username="postgres",Pooling=false,Timeout=5,CommandTimeout=5};cb["Passfile"]=Path.Combine(root,"pgpass.txt");
await using var admin=new NpgsqlConnection(cb.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",admin))await using(var r=await cmd.ExecuteReaderAsync())if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15558||r.GetString(3)!="mtlfeature_actor_test2"||r.GetString(4).Replace('\\','/')!=dataDir)throw new Exception("wrong PG target");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
if(!args.Contains("--baseline")) await Exec("""
CREATE ROLE mtlfeature_actor2 NOLOGIN;CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblmtlmaterialbasis(materialno varchar(50) PRIMARY KEY,materialtype varchar(50) NOT NULL,materialname text,materialspec text,description text,putinplace numeric,countway numeric,checklotno numeric,unittype text,unitno text,safeqty numeric,keymaterials numeric,openlimittimeflag numeric,openlimittime numeric,resetopendate numeric,expiredateflag numeric,erpno text,issuestate numeric NOT NULL,datastamp numeric,createdate timestamp);
CREATE TABLE "YMES".tblmtlmaterialvendormap(materialno varchar(50) NOT NULL,vendorno varchar(20) NOT NULL,description varchar(255),datastamp numeric,creator varchar(10),createdate timestamp,reviser varchar(10),revisedate timestamp,PRIMARY KEY(materialno,vendorno));
CREATE TABLE "YMES".tblmtlmaterialvendor(vendorno varchar(20) PRIMARY KEY,vendorname varchar(220) NOT NULL);
INSERT INTO "YMES".tblmtlmaterialbasis(materialno,materialtype,issuestate) VALUES('QA-MAT','QA',0);
INSERT INTO "YMES".tblmtlmaterialvendor VALUES('QA-V','QA supplier');
GRANT USAGE ON SCHEMA "YMES" TO mtlfeature_actor2;GRANT SELECT ON "YMES".tblmtlmaterialbasis,"YMES".tblmtlmaterialvendor TO mtlfeature_actor2;GRANT SELECT,INSERT,UPDATE,DELETE ON "YMES".tblmtlmaterialvendormap TO mtlfeature_actor2;
""");
var worker=new NpgsqlConnectionStringBuilder(cb.ConnectionString){Options="-c role=mtlfeature_actor2",ApplicationName="mtlfeature-actor-qa"};
await using var ds=NpgsqlDataSource.Create(worker.ConnectionString);
var b=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});b.Logging.ClearProviders();b.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,53640));
b.Services.AddSingleton(ds);b.Services.AddSingleton(_=>new PostgresMasterDataRepository(ds,null!));b.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});b.Services.AddAuthorization();b.Services.AddControllers().AddApplicationPart(typeof(MaterialFeaturesController).Assembly);
var app=b.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();
app.MapGet("/",()=>Results.Content("""
<!doctype html><meta charset="utf-8"><h1>物料子資料身分隔離測試</h1><p>真 MVC／本機合成 PG／假登入；不連正式資料。</p><button onclick="run()">測試缺身分及正常身分</button><pre id="result"></pre><script>async function run(){let out=[];for(const [label,actor] of [['缺身分','missing'],['正常身分','valid']]){let r=await fetch('/api/materials/import',{method:'POST',headers:{'Content-Type':'application/json','X-QA-Actor':actor},body:'[]'});out.push(label+': '+r.status)}document.querySelector('#result').textContent=out.join('\n')}</script>
""","text/html; charset=utf-8"));await app.StartAsync();
try{
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=new Uri("http://127.0.0.1:53640"),Timeout=TimeSpan.FromSeconds(8)};int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
 bool baseline=args.Contains("--baseline");client.DefaultRequestHeaders.Add("X-QA-Actor","missing");
 if(baseline){var before=await client.PostAsJsonAsync("/api/materials/import",Array.Empty<object>());Check(before.StatusCode==HttpStatusCode.OK,"baseline missing actor accepts import");}
 else{
 var paths=new (HttpMethod method,string path,object? body)[]{
 (HttpMethod.Post,"/api/materials/QA-MAT/properties",new {propertyNo="P",value="V",sequence=1,dataStamp=0}),
 (HttpMethod.Delete,"/api/materials/QA-MAT/properties/P?dataStamp=0",null),
 (HttpMethod.Post,"/api/materials/QA-MAT/properties/P/approve",new {dataStamp=0}),
 (HttpMethod.Put,"/api/materials/QA-MAT/qc-items",new {items=Array.Empty<object>()}),
 (HttpMethod.Post,"/api/materials/QA-MAT/vendors",new {vendorNo="QA-V",description="QA",dataStamp=0}),
 (HttpMethod.Put,"/api/materials/QA-MAT/vendors/QA-V",new {vendorNo="QA-V",description="QA",dataStamp=1}),
 (HttpMethod.Delete,"/api/materials/QA-MAT/vendors/QA-V?dataStamp=1",null),
 (HttpMethod.Put,"/api/materials/QA-MAT/gum-hour",new {accMin=0,accMax=0,refrozenFlag=false,frozenMin=(int?)null,reForzenTimes=0,reacclimateFlag=false,reAccMin=(int?)null,reAccMax=(int?)null,dataStamp=0}),
 (HttpMethod.Post,"/api/materials/import",Array.Empty<object>())};
 foreach(var actor in new[]{"missing","blank"}){client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor",actor);foreach(var (method,path,body) in paths){using var req=new HttpRequestMessage(method,path);if(body is not null)req.Content=JsonContent.Create(body);var r=await client.SendAsync(req);Check(r.StatusCode==HttpStatusCode.Unauthorized,actor+" "+method+" "+path);await using var probe=new NpgsqlCommand("SELECT count(*) FROM pg_stat_activity WHERE application_name='mtlfeature-actor-qa'",admin);Check((long)(await probe.ExecuteScalarAsync())! == 0,"no repository connection "+actor+" "+method+" "+path);}}
 var read=await client.GetAsync("/api/materials/QA-MAT/vendors");Check(read.StatusCode==HttpStatusCode.OK,"GET retains existing auth behavior");
 client.DefaultRequestHeaders.Remove("X-QA-Actor");client.DefaultRequestHeaders.Add("X-QA-Actor","valid");
 var create=await client.PostAsJsonAsync("/api/materials/QA-MAT/vendors",new{vendorNo="QA-V",description="QA",dataStamp=0});Check(create.StatusCode==HttpStatusCode.OK,"valid actor insert through actual repository");
 await using(var cmd=new NpgsqlCommand("SELECT creator FROM \"YMES\".tblmtlmaterialvendormap WHERE materialno='QA-MAT' AND vendorno='QA-V'",admin))Check((string?)await cmd.ExecuteScalarAsync()=="QA-ACTOR","creator matches NameIdentifier");
 var update=await client.PutAsJsonAsync("/api/materials/QA-MAT/vendors/QA-V",new{vendorNo="QA-V",description="updated",dataStamp=1});Check(update.StatusCode==HttpStatusCode.OK,"valid actor update through actual repository");
 await using(var cmd=new NpgsqlCommand("SELECT reviser FROM \"YMES\".tblmtlmaterialvendormap WHERE materialno='QA-MAT' AND vendorno='QA-V'",admin))Check((string?)await cmd.ExecuteScalarAsync()=="QA-ACTOR","reviser matches NameIdentifier");
 }
 Console.WriteLine($"PASS {checks} baseline={baseline}; host 53640 ready");if(!baseline)await app.WaitForShutdownAsync();
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){string v=Request.Headers["X-QA-Actor"].ToString();if(v.Length==0)return Task.FromResult(AuthenticateResult.NoResult());var claims=v=="valid"?new[]{new Claim(ClaimTypes.NameIdentifier,"QA-ACTOR"),new Claim(ClaimTypes.Name,"display-only")}:v=="blank"?new[]{new Claim(ClaimTypes.NameIdentifier,"   ")}:new[]{new Claim(ClaimTypes.Name,"display-only")};return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims,Scheme.Name)),Scheme.Name)));}}

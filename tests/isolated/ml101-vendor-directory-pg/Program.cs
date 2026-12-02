using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Security.Cryptography;
using MES.Api.Data;
using MES.Api.Controllers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Npgsql;
const string root=@"D:\YMes\.tools\pg14-local-qa-20261202\ml101-vendor-qa";
const string dataDir="D:/YMes/.tools/pg14-local-qa-20261202/ml101-vendor-qa/data";
var src=Path.GetFullPath(Path.Combine(Environment.CurrentDirectory,"src","YMes.Api","MasterData","Data","PostgresMasterDataRepository.MaterialFeatures.cs"));
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(src))).ToLowerInvariant()!="0649d7eb472e50ddc359e4d91f7672b71ead684eb2a7ac084eb2603136a52c23")throw new Exception("on-disk source changed");
var id=File.ReadAllText(Path.Combine(root,"cluster-id.txt")).Trim();if(!ulong.TryParse(id,out _)||id=="7483802566828922547")throw new Exception("wrong cluster id");
var cb=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15557,Database="ml101_vendor_qa",Username="postgres",Pooling=false,Timeout=5,CommandTimeout=5};cb["Passfile"]=Path.Combine(root,"pgpass.txt");
await using var admin=new NpgsqlConnection(cb.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",admin))await using(var r=await cmd.ExecuteReaderAsync())if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15557||r.GetString(3)!="ml101_vendor_qa"||r.GetString(4).Replace('\\','/')!=dataDir)throw new Exception("target mismatch");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE ROLE ml101_reader NOLOGIN;CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblmtlmaterialbasis(materialno varchar(50) PRIMARY KEY,materialtype varchar(50) NOT NULL,materialname text,materialspec text,description text,putinplace numeric,countway numeric,checklotno numeric,unittype text,unitno text,safeqty numeric,keymaterials numeric,openlimittimeflag numeric,openlimittime numeric,resetopendate numeric,expiredateflag numeric,erpno text,issuestate numeric NOT NULL,datastamp numeric,createdate timestamp);
CREATE TABLE "YMES".tblmtlmaterialvendormap(materialno varchar(50) NOT NULL,vendorno varchar(20) NOT NULL,description varchar(255),datastamp numeric,PRIMARY KEY(materialno,vendorno));
CREATE TABLE "YMES".tblmtlmaterialvendor(vendorno varchar(20) PRIMARY KEY,vendorname varchar(220) NOT NULL);
CREATE TABLE "YMES".tbleqpvendor(vendorno varchar(20) PRIMARY KEY,vendorname varchar(220) NOT NULL);
INSERT INTO "YMES".tblmtlmaterialbasis(materialno,materialtype,issuestate) VALUES('QA-MAT','QA',0),('QA-EMPTY','QA',0);
INSERT INTO "YMES".tblmtlmaterialvendormap VALUES('QA-MAT','V001','mapped',7),('QA-MAT','EQONLY','only eqp',1),('QA-MAT','MISS','no match',NULL),('QA-MAT','DUP','case ambiguous',0);
INSERT INTO "YMES".tblmtlmaterialvendor VALUES('V001','Material directory'),('DUP','Material Upper'),('dup','Material Lower');
INSERT INTO "YMES".tbleqpvendor VALUES('V001','Equipment WRONG'),('EQONLY','Equipment ONLY');
GRANT USAGE ON SCHEMA "YMES" TO ml101_reader;GRANT SELECT ON ALL TABLES IN SCHEMA "YMES" TO ml101_reader;
""");
var reader=new NpgsqlConnectionStringBuilder(cb.ConnectionString){Options="-c role=ml101_reader"};await using var ds=NpgsqlDataSource.Create(reader.ConnectionString);
var b=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});b.Logging.ClearProviders();b.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,53629));b.Services.AddSingleton(ds);b.Services.AddSingleton(_=>new PostgresMasterDataRepository(ds,null!));b.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});b.Services.AddAuthorization();b.Services.AddControllers().AddApplicationPart(typeof(MaterialFeaturesController).Assembly);
var app=b.Build();app.Use(async(ctx,next)=>{ctx.Response.Headers.ContentSecurityPolicy="default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; connect-src 'self'; form-action 'none'; base-uri 'none'; frame-src 'none'";if(!HttpMethods.IsGet(ctx.Request.Method)){ctx.Response.StatusCode=405;return;}await next();});app.UseAuthentication();app.UseAuthorization();app.MapControllers().RequireAuthorization();
app.MapGet("/",()=>Results.Content("""
<!doctype html><html lang="zh-Hant"><head><meta charset="utf-8"><title>ML101 合成 QA</title></head><body><h1>物料供應商目錄修正：合成 QA</h1><p>真 controller/repository，僅本機合成資料，不連正式資料庫。</p><button onclick="run('QA-MAT')">查 QA-MAT</button> <button onclick="run('QA-EMPTY')">查空物料</button><h2 id="status">尚未查詢</h2><pre id="body"></pre><script>async function run(no){const r=await fetch('/api/materials/'+encodeURIComponent(no)+'/vendors',{headers:{'X-QA-Actor':'QA'}});document.getElementById('status').textContent=no+' → '+r.status;document.getElementById('body').textContent=JSON.stringify(await r.json(),null,2)}</script></body></html>
""","text/html; charset=utf-8"));await app.StartAsync();
try{
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=new Uri("http://127.0.0.1:53629"),Timeout=TimeSpan.FromSeconds(10)};int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
 const string path="/api/materials/QA-MAT/vendors";Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized,"anonymous");client.DefaultRequestHeaders.Add("X-QA-Actor","QA");
 var response=await client.GetAsync(path);var body=JsonDocument.Parse(await response.Content.ReadAsStringAsync());var rows=body.RootElement.EnumerateArray().ToArray();Check(response.StatusCode==HttpStatusCode.OK&&rows.Length==5,"five mapped results including known ambiguity");
 string Name(JsonElement row)=>row.GetProperty("vendorName").GetString()!;
 var one=rows.Single(r=>r.GetProperty("vendorNo").GetString()=="V001");Check(Name(one)=="Material directory"&&one.GetProperty("description").GetString()=="mapped"&&one.GetProperty("dataStamp").GetInt32()==7,"material directory, dto metadata");
 Check(rows.Single(r=>r.GetProperty("vendorNo").GetString()=="EQONLY").GetProperty("vendorName").GetString()=="","equipment-only not used");Check(rows.Single(r=>r.GetProperty("vendorNo").GetString()=="MISS").GetProperty("vendorName").GetString()=="","unmatched blank");
 var duplicates=rows.Where(r=>r.GetProperty("vendorNo").GetString()=="DUP").Select(Name).Order().ToArray();Check(duplicates.SequenceEqual(new[]{"Material Lower","Material Upper"}),"existing lower-case ambiguity retained");
 var empty=await client.GetAsync("/api/materials/QA-EMPTY/vendors");using(var doc=JsonDocument.Parse(await empty.Content.ReadAsStringAsync()))Check(empty.StatusCode==HttpStatusCode.OK&&doc.RootElement.GetArrayLength()==0,"empty mapping");
 Check((await client.GetAsync("/api/materials/UNKNOWN/vendors")).StatusCode==HttpStatusCode.NotFound,"unknown material");
 await Exec("ALTER TABLE \"YMES\".tblmtlmaterialvendor RENAME TO qa_temporarily_hidden");var missing=await client.GetAsync(path);using(var doc=JsonDocument.Parse(await missing.Content.ReadAsStringAsync()))Check(missing.StatusCode==HttpStatusCode.OK&&doc.RootElement.GetArrayLength()==4&&doc.RootElement.EnumerateArray().All(r=>r.GetProperty("vendorName").GetString()==""),"missing material directory fallback");
 await Exec("ALTER TABLE \"YMES\".qa_temporarily_hidden RENAME TO tblmtlmaterialvendor");Check((await client.PostAsync(path,new StringContent("{}"))).StatusCode==HttpStatusCode.MethodNotAllowed,"QA GET only");
 Console.WriteLine($"PASS {checks} local PG/actual controller+repository checks; browser host 53629 ready");
 await app.WaitForShutdownAsync();
}finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var a=Request.Headers["X-QA-Actor"].ToString();if(a.Length==0)return Task.FromResult(AuthenticateResult.NoResult());return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,a)},Scheme.Name)),Scheme.Name)));}}

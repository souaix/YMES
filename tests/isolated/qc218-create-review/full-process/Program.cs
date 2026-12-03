using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using Npgsql;

// Test-only synthetic schema; identify the dedicated local cluster before DDL/DML.
const string run=@"D:\YMes\.tools\pg14-local-qa-20261202\qc218-product-reason-qa";
const string data="D:/YMes/.tools/pg14-local-qa-20261202/qc218-product-reason-qa/data";
var id=File.ReadAllText(Path.Combine(run,"cluster-id.txt")).Trim();
if(!ulong.TryParse(id,out _) || id=="7483802566828922547")throw new Exception("Unsafe cluster ID");
var pass=File.ReadAllText(Path.Combine(run,"pgpass.txt")).Trim().Split(':',5);
if(pass.Length!=5 || pass[0]!="127.0.0.1" || pass[1]!="15583" || pass[3]!="postgres")throw new Exception("Unsafe credentials target");
var cs=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15583,Database="ymes",Username="postgres",Password=pass[4],Pooling=false,Timeout=3};
await using var admin=new NpgsqlConnection(cs.ConnectionString);await admin.OpenAsync();
await using(var c=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()",admin))
await using(var r=await c.ExecuteReaderAsync())
 if(!await r.ReadAsync() || r.GetString(0)!=id || r.GetString(1)!=data || r.GetString(2)!="ymes" || r.GetString(3)!="127.0.0.1" || r.GetInt32(4)!=15583)throw new Exception("Cluster identity mismatch");
async Task Exec(string sql){await using var c=new NpgsqlCommand(sql,admin);await c.ExecuteNonQueryAsync();}
async Task<long> Count(string table){await using var c=new NpgsqlCommand($"SELECT count(*) FROM \"YMES\".{table} WHERE qcitemno='QA-ITEM'",admin);return (long)(await c.ExecuteScalarAsync())!;}
async Task<string?> MainName(){await using var c=new NpgsqlCommand("SELECT qcitemname FROM \"YMES\".tblqcitemforattributes WHERE qcitemno='QA-ITEM'",admin);return (string?)await c.ExecuteScalarAsync();}

// Prior private cleanup harness creates these eight tables; all others here are minimal synthetic fixtures.
var generic=new[]{"tblqcitemforvariables","tblopqcitem","tblwiptemp_qcitem","tblspcattbasislog","tblmtlqcitem","tblmtltypeqcitem","tblopgqcitemdetail","tblprdqcitem","tblqcitemattgorderdetail","tblqcitemgroupdetail","tblqcspecbasis","tblspcqcchartbasis","tblqcattrulebasis","tblqcmclassbasis","tblopbasis","tblqcreasonbasis","tblqcitemgroupbasis","tblqcitemgroupbasis_pmi","tblqcitemattgrouporderbasis"};
foreach(var t in generic)await Exec($"CREATE TABLE \"YMES\".{t}(qcitemno text,groupno text,qcitemtype integer,issuestate integer);");
await Exec("CREATE TABLE \"YMES\".tblqcsamplingplan_wafer(planno text,issuestate integer); CREATE TABLE \"YMES\".tblsysmesparameter(parameterno text,tablename text,fieldname text,parameterclass integer,issuestate integer);");
await Exec("ALTER TABLE \"YMES\".tblqcitemforattributes ADD COLUMN qcitemname text, ADD COLUMN lotisvalid numeric, ADD COLUMN planno text, ADD COLUMN ruleno text, ADD COLUMN formname text, ADD COLUMN description text, ADD COLUMN issuestate integer, ADD COLUMN creator text, ADD COLUMN createdate timestamp, ADD COLUMN samplesize numeric, ADD COLUMN limitlotnum numeric, ADD COLUMN componentcollect numeric, ADD COLUMN mclassno text, ADD COLUMN datastamp numeric;");
var all=generic.Concat(new[]{"tblqcsamplingplan_wafer","tblsysmesparameter","tblqcitemparameter","tblqcitemfactor","tblqcitemreasonmap","tblqcsampleplanchange","tblqcitemrule","tblqccalculatescript","tblspcattlimit","tblqcitemforattributes"});
foreach(var t in all)await Exec($"GRANT SELECT,INSERT,UPDATE,DELETE ON \"YMES\".{t} TO ymes_app;");
await Exec("REVOKE DELETE ON \"YMES\".tblqcitemprdreasonmap FROM ymes_app; REVOKE SELECT(qcitemno) ON \"YMES\".tblqcitemprdreasonmap FROM ymes_app;");
await Exec("INSERT INTO \"YMES\".tblqcsamplingplan_wafer VALUES('QA-PLAN',2); INSERT INTO \"YMES\".tblsysmesparameter VALUES('QA-FACTOR',NULL,NULL,1,2); INSERT INTO \"YMES\".tblqcitemforattributes(qcitemno,qcitemname,issuestate) VALUES('QA-ITEM','Old',0); INSERT INTO \"YMES\".tblqcitemparameter(qcitemno,groupno) VALUES('QA-ITEM','N/A'); INSERT INTO \"YMES\".tblqcitemprdreasonmap(qcitemno,productno,reasonno) VALUES('QA-ITEM','QA-PRODUCT','QA-REASON');");

cs.Options="-c role=ymes_app";await using var source=NpgsqlDataSource.Create(cs.ConnectionString);
var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders();builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
builder.Services.AddSingleton(source);builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});builder.Services.AddAuthorization();builder.Services.AddControllers();
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try{
 var url=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
 if(!IPAddress.TryParse(url.Host,out var address)||!IPAddress.IsLoopback(address))throw new Exception("HTTP not loopback");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=url,Timeout=TimeSpan.FromSeconds(15)};
 var body=new{rows=new[]{new Dictionary<string,object>{{"QCItemNo","QA-ITEM"},{"QCItemName","QA New"},{"LotIsVaild",1},{"PlanNo","QA-PLAN"},{"LimitLotNum",1},{"ComponentCollect",1}}}};
 async Task<bool> Import(){using var res=await client.PostAsJsonAsync("/api/qc/attribute-item-import/import",body);using var doc=JsonDocument.Parse(await res.Content.ReadAsStringAsync());if(res.StatusCode!=HttpStatusCode.OK)throw new Exception("unexpected HTTP status: "+(int)res.StatusCode);var row=doc.RootElement.GetProperty("rows")[0];var succeeded=row.GetProperty("succeeded").GetBoolean();if(!succeeded && !(row.GetProperty("execute").GetString()??"").Contains("資料庫操作失敗"))throw new Exception("failure is not database operation failure");return succeeded;}
 async Task Preserved(){if(await Count("tblqcitemforattributes")!=1||await MainName()!="Old"||await Count("tblqcitemparameter")!=1||await Count("tblqcitemprdreasonmap")!=1)throw new Exception("failure did not roll back");}
 if(await Import())throw new Exception("no target grant should fail");await Preserved();Console.WriteLine("PASS actual MVC/Process: no target grant -> HTTP 200 failed row, rollback preserves synthetic rows");
 await Exec("GRANT DELETE ON \"YMES\".tblqcitemprdreasonmap TO ymes_app;");
 if(await Import())throw new Exception("DELETE-only should fail");await Preserved();Console.WriteLine("PASS actual MVC/Process: DELETE-only -> HTTP 200 failed row, rollback preserves synthetic rows");
 await Exec("GRANT SELECT(qcitemno) ON \"YMES\".tblqcitemprdreasonmap TO ymes_app;");
 if(!await Import())throw new Exception("minimal target grants should allow import");
 if(await Count("tblqcitemforattributes")!=1||await MainName()!="QA New"||await Count("tblqcitemparameter")!=0||await Count("tblqcitemprdreasonmap")!=0)throw new Exception("successful import state mismatch");
 Console.WriteLine("PASS actual MVC/Process: test DELETE plus SELECT(qcitemno) -> HTTP 200 success row and synthetic replacement");
 await Exec("REVOKE DELETE ON \"YMES\".tblqcitemprdreasonmap FROM ymes_app; REVOKE SELECT(qcitemno) ON \"YMES\".tblqcitemprdreasonmap FROM ymes_app; INSERT INTO \"YMES\".tblqcitemparameter(qcitemno,groupno) VALUES('QA-ITEM','N/A');");
 if(await Import())throw new Exception("empty target without grants should fail");
 if(await Count("tblqcitemforattributes")!=1||await MainName()!="QA New"||await Count("tblqcitemparameter")!=1||await Count("tblqcitemprdreasonmap")!=0)throw new Exception("empty-target failure did not roll back");
 Console.WriteLine("PASS actual MVC/Process: empty new table without grants still causes HTTP 200 failed row and rollback");
}finally{await app.StopAsync();await app.DisposeAsync();}

sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){
 protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA-A")],Scheme.Name)),Scheme.Name)));
}

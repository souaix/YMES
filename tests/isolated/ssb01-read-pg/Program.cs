using Npgsql;
using YMes.Api.SystemSettings;
using System.Security.Cryptography;
// Disposable loopback PG only; run from repository root, no production credentials.
const string root=@"D:\YMes\.tools\pg14-local-qa-20261202\ssb01-read-qa";
const string datadir="D:/YMes/.tools/pg14-local-qa-20261202/ssb01-read-qa/data";
var src=Path.GetFullPath(Path.Combine(Environment.CurrentDirectory,"src","YMes.Api","SystemSettings","TestRecipeBasisRead.cs"));
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(src))).ToLowerInvariant()!="57e6aaf3399997d41888db3e87a9de324b4d8ce6bf8f3f56b05540157644ab38")throw new Exception("on-disk source changed");
var id=File.ReadAllText(Path.Combine(root,"cluster-id.txt")).Trim();if(!ulong.TryParse(id,out _)||id=="7483802566828922547")throw new Exception("wrong cluster id");
var cb=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15555,Database="ssb01_read_qa",Username="postgres",Pooling=false,Timeout=5,CommandTimeout=5};cb["Passfile"]=Path.Combine(root,"pgpass.txt");
await using var admin=new NpgsqlConnection(cb.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",admin))await using(var r=await cmd.ExecuteReaderAsync())if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15555||r.GetString(3)!="ssb01_read_qa"||r.GetString(4).Replace('\\','/')!=datadir)throw new Exception("target mismatch");
async Task Exec(string text){await using var cmd=new NpgsqlCommand(text,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE ROLE ssb01_reader NOLOGIN;CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblsystestrecipebasis(testrecipetype varchar(20) NOT NULL,testrecipeno varchar(50) NOT NULL,testrecipename varchar(100) NOT NULL,testrecipeclass numeric(1,0) NOT NULL,psno varchar(50) NOT NULL,description varchar(255),defaultvalue varchar(255),transfertype numeric(1,0) NOT NULL,datatype numeric(1,0) NOT NULL,summarytablename varchar(30),creator varchar(10) NOT NULL,createdate timestamp NOT NULL,issuestate numeric(1,0) NOT NULL,reviser varchar(10),revisedate timestamp,conversionfield varchar(50) NOT NULL DEFAULT 'N/A',datastamp numeric(11,0) DEFAULT 0,PRIMARY KEY(testrecipetype,testrecipeno));
GRANT USAGE ON SCHEMA "YMES" TO ssb01_reader;GRANT SELECT ON "YMES".tblsystestrecipebasis TO ssb01_reader;
INSERT INTO "YMES".tblsystestrecipebasis VALUES
('A%_\','NO-A','Full',1,'PS','description','DEFAULT',2,1,'SUMMARY','QA','2026-12-03 01:02:03',0,'REV','2026-12-03 04:05:06','CONV',99999999999),
('Z','NO-B','Null',2,'N/A',NULL,NULL,0,0,NULL,'QA','2026-12-03',0,NULL,NULL,'N/A',NULL),
('A%_\','NO-C','Another',1,'PS',NULL,NULL,0,0,NULL,'QA','2026-12-03',0,NULL,NULL,'N/A',NULL),
('STATE','NEG','s',1,'PS',NULL,NULL,0,0,NULL,'QA','2026-12-03',-1,NULL,NULL,'N/A',NULL),
('STATE','PENDING','s',1,'PS',NULL,NULL,0,0,NULL,'QA','2026-12-03',1,NULL,NULL,'N/A',NULL),
('STATE','ACTIVE','s',1,'PS',NULL,NULL,0,0,NULL,'QA','2026-12-03',2,NULL,NULL,'N/A',NULL),
('é','No','s',1,'PS',NULL,NULL,0,0,NULL,'QA','2026-12-03',0,NULL,NULL,'N/A',NULL),('É','No','s',1,'PS',NULL,NULL,0,0,NULL,'QA','2026-12-03',0,NULL,NULL,'N/A',NULL);
""");
var reader=new NpgsqlConnectionStringBuilder(cb.ConnectionString){Options="-c role=ssb01_reader"};await using var ds=NpgsqlDataSource.Create(reader.ConnectionString);var source=new PostgresTestRecipeBasisReadSource(ds);var permission=new Allow();int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
async Task<TestRecipeBasisResult> Query(int state=0,string term="")=>await TestRecipeBasisReadHandler.ReadAsync("QA",state,term,permission,source);
var all=await Query();Check(all.Status==200&&all.Rows!.Count==5,"state filtered");Check(all.Rows![0].TestRecipeType=="A%_\\"&&all.Rows[0].TestRecipeNo=="NO-A"&&all.Rows[1].TestRecipeNo=="NO-C"&&all.Rows[2].TestRecipeType=="Z"&&all.Rows[3].TestRecipeType=="É"&&all.Rows[4].TestRecipeType=="é","C ordering both keys");
var full=all.Rows![0];Check(full.TestRecipeName=="Full"&&full.TestRecipeClass==1&&full.PsNo=="PS"&&full.Description=="description"&&full.DefaultValue=="DEFAULT"&&full.TransferType==2&&full.DataType==1&&full.SummaryTableName=="SUMMARY"&&full.Creator=="QA"&&full.CreateDate==new DateTime(2026,12,3,1,2,3)&&full.IssueState==0&&full.Reviser=="REV"&&full.ReviseDate==new DateTime(2026,12,3,4,5,6)&&full.ConversionField=="CONV"&&full.DataStamp==99999999999m,"17 mapped fields");
var n=all.Rows[2];Check(n.Description is null&&n.DefaultValue is null&&n.SummaryTableName is null&&n.Reviser is null&&n.ReviseDate is null&&n.DataStamp is null,"nullable fields");
foreach(var v in new[]{(-1,"NEG"),(1,"PENDING"),(2,"ACTIVE")}){var x=await Query(v.Item1,"STATE");Check(x.Status==200&&x.Rows!.Single().TestRecipeNo==v.Item2&&x.Rows![0].IssueState==v.Item1,"state "+v.Item1);}
Check((await Query(0,"%_")).Rows!.Count==2,"percent underscore literal");Check((await Query(0,"\\")).Rows!.Count==2,"backslash literal");Check((await Query(0,"a%_")).Rows!.Count==2,"ASCII case insensitive");Check((await Query(0,"no-a")).Rows!.Single().TestRecipeNo=="NO-A","No field search");Check((await Query(0,"' OR 1=1--")).Rows!.Count==0,"SQL shaped literal");Check((await Query(0,"é")).Rows!.Single().TestRecipeType=="é"&&(await Query(0,"É")).Rows!.Single().TestRecipeType=="É","C locale accent limitation");
await Exec("INSERT INTO \"YMES\".tblsystestrecipebasis(testrecipetype,testrecipeno,testrecipename,testrecipeclass,psno,transfertype,datatype,creator,createdate,issuestate) SELECT 'BULK',lpad(n::text,4,'0'),'s',1,'PS',0,0,'QA','2026-12-03',0 FROM generate_series(1,500) n");
var cap=await Query(0,"BULK");Check(cap.Status==200&&cap.Rows!.Count==500,"500 accepted");await Exec("INSERT INTO \"YMES\".tblsystestrecipebasis(testrecipetype,testrecipeno,testrecipename,testrecipeclass,psno,transfertype,datatype,creator,createdate,issuestate) VALUES('BULK','0501','s',1,'PS',0,0,'QA','2026-12-03',0)");Check((await Query(0,"BULK")).Status==413,"501 rejected");
await Exec("REVOKE SELECT ON \"YMES\".tblsystestrecipebasis FROM ssb01_reader");Check((await Query()).Status==503,"missing SELECT fails closed");
Console.WriteLine($"PASS {checks} isolated PG/Npgsql checks; C locale and fake gate; no real ACL or HTTP");
sealed class Allow:ITestRecipeBasisReadPermission{public Task<bool> CanReadAsync(string actor,CancellationToken ct)=>Task.FromResult(true);}

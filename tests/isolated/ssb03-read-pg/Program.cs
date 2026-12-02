using Npgsql;
using YMes.Api.SystemSettings;
using System.Security.Cryptography;
const string root=@"D:\YMes\.tools\pg14-local-qa-20261202\ssb03-read-qa";
const string datadir="D:/YMes/.tools/pg14-local-qa-20261202/ssb03-read-qa/data";
var src=Path.GetFullPath(Path.Combine(Environment.CurrentDirectory,"src","YMes.Api","SystemSettings","MoChooseWaferRead.cs"));
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(src))).ToLowerInvariant()!="fcf22744175fa581aff49e0b9b4586bb1f36e331f7c1c fba85473e9f8c08dd84".Replace(" ","")) throw new Exception("on-disk source changed");
var id=File.ReadAllText(Path.Combine(root,"cluster-id.txt")).Trim(); if(!ulong.TryParse(id,out _)||id=="7483802566828922547") throw new Exception("wrong cluster id");
var cb=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15553,Database="ssb03_read_qa",Username="postgres",Pooling=false,Timeout=5,CommandTimeout=5};cb["Passfile"]=Path.Combine(root,"pgpass.txt");
await using var admin=new NpgsqlConnection(cb.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",admin))await using(var r=await cmd.ExecuteReaderAsync())if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15553||r.GetString(3)!="ssb03_read_qa"||r.GetString(4).Replace('\\','/')!=datadir)throw new Exception("target mismatch");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE ROLE ssb03_reader NOLOGIN; CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblsysmochoosewafertable(functionno varchar(50) NOT NULL PRIMARY KEY,assinginventoryno varchar(4000) NOT NULL,assingvendorno varchar(4000),assingtablename varchar(4000),psno varchar(50) NOT NULL,mustchoosewafer numeric(1,0) NOT NULL,moclass varchar(20) NOT NULL,description varchar(255),creator varchar(10) NOT NULL,createdate timestamp(0) NOT NULL,mustsamecassette numeric(1,0),usedoubleunit varchar(1),datastamp numeric(11,0),reviser varchar(10),revisedate timestamp(0));
GRANT USAGE ON SCHEMA "YMES" TO ssb03_reader; GRANT SELECT ON "YMES".tblsysmochoosewafertable TO ssb03_reader;
INSERT INTO "YMES".tblsysmochoosewafertable VALUES
('A%_\','INV','VENDOR','TABLE','PS',-1,'M','description','QA','2026-12-03 01:02:03',9,'Y',99999999999,'REV','2026-12-03 04:05:06'),
('Z_OTHER','INV2',NULL,NULL,'PS2',0,'C',NULL,'QA','2026-12-03 00:00:00',NULL,NULL,NULL,NULL,NULL),
('é','INV',NULL,NULL,'PS',0,'C',NULL,'QA','2026-12-03',NULL,NULL,NULL,NULL,NULL),('É','INV',NULL,NULL,'PS',0,'C',NULL,'QA','2026-12-03',NULL,NULL,NULL,NULL,NULL);
""");
var reader=new NpgsqlConnectionStringBuilder(cb.ConnectionString){Options="-c role=ssb03_reader"};await using var ds=NpgsqlDataSource.Create(reader.ConnectionString);var source=new PostgresMoChooseWaferSource(ds);var permission=new Allow();int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
async Task<MoChooseWaferResult> Query(string term="")=>await MoChooseWaferHandler.ReadAsync("QA",term,permission,source);
var first=await Query();Check(first.Status==200&&first.Rows!.Count==4,"four rows");Check(first.Rows![0].FunctionNo=="A%_\\"&&first.Rows[1].FunctionNo=="Z_OTHER"&&first.Rows[2].FunctionNo=="É"&&first.Rows[3].FunctionNo=="é","C ordering UTF8");
var full=first.Rows![0];Check(full.AssingInventoryNo=="INV"&&full.AssingVendorNo=="VENDOR"&&full.AssingTableName=="TABLE"&&full.PsNo=="PS"&&full.MustChooseWafer==-1&&full.MoClass=="M"&&full.Description=="description"&&full.Creator=="QA"&&full.CreateDate==new DateTime(2026,12,3,1,2,3)&&full.MustSameCassette==9&&full.UseDoubleUnit=="Y"&&full.DataStamp==99999999999m&&full.Reviser=="REV"&&full.ReviseDate==new DateTime(2026,12,3,4,5,6),"all populated fields");
var nullable=first.Rows[1];Check(nullable.AssingVendorNo==null&&nullable.AssingTableName==null&&nullable.Description==null&&nullable.MustSameCassette==null&&nullable.UseDoubleUnit==null&&nullable.DataStamp==null&&nullable.Reviser==null&&nullable.ReviseDate==null,"all nullable fields");
Check((await Query("%_")).Rows!.Single().FunctionNo=="A%_\\","percent and underscore literal");Check((await Query("\\")).Rows!.Single().FunctionNo=="A%_\\","backslash literal");Check((await Query("a%_")).Rows!.Single().FunctionNo=="A%_\\","ASCII case fold");Check((await Query("' OR 1=1--")).Rows!.Count==0,"SQL shaped literal");
Check((await Query("é")).Rows!.Single().FunctionNo=="é"&&(await Query("É")).Rows!.Single().FunctionNo=="É","C locale non-ASCII limitation");
await Exec("INSERT INTO \"YMES\".tblsysmochoosewafertable(functionno,assinginventoryno,psno,mustchoosewafer,moclass,creator,createdate) SELECT 'BULK'||lpad(n::text,4,'0'),'INV','PS',0,'M','QA','2026-12-03' FROM generate_series(1,500) n");
var capped=await Query("BULK");Check(capped.Status==200&&capped.Rows!.Count==500,"500 accepted");await Exec("INSERT INTO \"YMES\".tblsysmochoosewafertable(functionno,assinginventoryno,psno,mustchoosewafer,moclass,creator,createdate) VALUES('BULK0501','INV','PS',0,'M','QA','2026-12-03')");Check((await Query("BULK")).Status==413,"501 rejected");
await Exec("REVOKE SELECT ON \"YMES\".tblsysmochoosewafertable FROM ssb03_reader");Check((await Query()).Status==503,"missing SELECT returns 503");
Console.WriteLine($"PASS {checks} isolated PG/Npgsql checks; C locale and fake permission; no real authorization or HTTP");
sealed class Allow:IMoChooseWaferPermission{public Task<bool> CanReadAsync(string actor,CancellationToken ct)=>Task.FromResult(true);}

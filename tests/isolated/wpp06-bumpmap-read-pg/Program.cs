using Npgsql;
using Wpp06BumpMapRead;

// An exclusively disposable cluster is required; identity is checked before DDL/DML.
const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\wpp06-read-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/wpp06-read-qa/data";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster identity");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15575" || pass[3] != "postgres") throw new Exception("Unexpected credentials target");
var builder = new NpgsqlConnectionStringBuilder { Host="127.0.0.1", Port=15575, Database="ymes", Username="postgres", Password=pass[4], Pooling=false, Timeout=3 };
await using var admin = new NpgsqlConnection(builder.ConnectionString); await admin.OpenAsync();
await using (var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text, current_setting('data_directory'), current_database(), host(inet_server_addr()), inet_server_port()", admin))
await using (var reader = await cmd.ExecuteReaderAsync())
    if (!await reader.ReadAsync() || reader.GetString(0)!=id || reader.GetString(1)!=data || reader.GetString(2)!="ymes" || reader.GetString(3)!="127.0.0.1" || reader.GetInt32(4)!=15575) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql) { await using var cmd = new NpgsqlCommand(sql,admin); await cmd.ExecuteNonQueryAsync(); }
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE wpp06_reader;
CREATE TABLE "YMES".tbl_pwipbumpmapfilestate (
 waferlot varchar(50) NOT NULL CHECK(octet_length(waferlot)<=50), waferid numeric(4,0) NOT NULL,
 orgfilename varchar(200) NOT NULL CHECK(octet_length(orgfilename)<=200), bumpcode varchar(50) CHECK(octet_length(bumpcode)<=50),
 filename varchar(200) NOT NULL CHECK(octet_length(filename)<=200), filelength numeric(10,0) NOT NULL,
 filepath varchar(500) NOT NULL CHECK(octet_length(filepath)<=500), uploaduserno varchar(10) NOT NULL CHECK(octet_length(uploaduserno)<=10),
 uploaddate timestamp NOT NULL, PRIMARY KEY(waferlot,waferid));
CREATE TABLE "YMES".tbl_pwipbumpmapfilelog (
 waferlot varchar(50) NOT NULL CHECK(octet_length(waferlot)<=50), waferid numeric(4,0) NOT NULL,
 orgfilename varchar(50) NOT NULL CHECK(octet_length(orgfilename)<=50), bumpcode varchar(50) CHECK(octet_length(bumpcode)<=50),
 filename varchar(50) NOT NULL CHECK(octet_length(filename)<=50), filelength numeric(10,0) NOT NULL,
 filepath varchar(500) NOT NULL CHECK(octet_length(filepath)<=500), uploaduserno varchar(10) NOT NULL CHECK(octet_length(uploaduserno)<=10),
 uploaddate timestamp NOT NULL, PRIMARY KEY(waferlot,waferid,uploaddate));
GRANT USAGE ON SCHEMA "YMES" TO wpp06_reader;
GRANT SELECT ON "YMES".tbl_pwipbumpmapfilestate, "YMES".tbl_pwipbumpmapfilelog TO wpp06_reader;
INSERT INTO "YMES".tbl_pwipbumpmapfilestate VALUES
 ('QA-A',2,'org',NULL,'a2',1,'/synthetic','QA','2026-12-03 00:00:00'),
 ('QA-A',1,'org',NULL,'a1',1,'/synthetic','QA','2026-12-03 23:59:59'),
 ('qa-a',1,'org',NULL,'lower',1,'/synthetic','QA','2026-12-03 23:59:59.5'),
 ('QA-%_',1,'org',NULL,'literal',1,'/synthetic','QA','2026-12-03 12:00:00'),
 ('晶🙂',1,'org',NULL,'unicode',1,'/synthetic','QA','2026-12-03 12:00:00');
INSERT INTO "YMES".tbl_pwipbumpmapfilelog VALUES
 ('QA-A',1,'org',NULL,'first',1,'/synthetic','QA','2026-12-03 00:00:00'),
 ('QA-A',1,'org',NULL,'last',1,'/synthetic','QA','2026-12-03 23:59:59'),
 ('QA-A',1,'org',NULL,'fraction',1,'/synthetic','QA','2026-12-03 23:59:59.5');
""");
builder.Options="-c role=wpp06_reader";
await using var ds=NpgsqlDataSource.Create(builder.ConnectionString);
var source=new PostgresBumpSource(ds); var gate=new AllowGate(); var checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
ReadQuery Q(ReadMode mode,string prefix="",DateTime? from=null,DateTime? to=null,int page=1,int size=100)=>new(mode,prefix,from,to,page,size);
var state=await source.ReadAsync(Q(ReadMode.State,"QA-A"),default);
Check(state.Count==2 && state[0].WaferId==1m && state[1].WaferId==2m,"state key order and numeric mapping");
Check(state[0].FileName=="a1" && state[0].UploadUserNo=="QA" && state[0].UploadDate.Kind==DateTimeKind.Unspecified,"selected fields and timestamp kind");
Check((await source.ReadAsync(Q(ReadMode.State,"QA-%_"),default)).Single().FileName=="literal","percent underscore literal");
Check((await source.ReadAsync(Q(ReadMode.State,"qa-"),default)).Single().FileName=="lower","case-sensitive prefix");
Check((await source.ReadAsync(Q(ReadMode.State,"晶🙂"),default)).Single().FileName=="unicode","Unicode literal prefix");
Check((await source.ReadAsync(Q(ReadMode.State,"' OR 1=1 --"),default)).Count==0,"SQL-like prefix literal");
var first=new DateTime(2026,12,3,0,0,0);var last=new DateTime(2026,12,3,23,59,59);
var log=await source.ReadAsync(Q(ReadMode.History,"QA-A",first,last),default);
Check(log.Count==2 && log[0].FileName=="first" && log[1].FileName=="last","inclusive date endpoints and fractional exclusion");
Check((await source.ReadAsync(Q(ReadMode.History,"QA-A"),default)).Select(x=>x.FileName).SequenceEqual(["first","last","fraction"]),"history timestamp ordering");
Check((await source.ReadAsync(Q(ReadMode.State,"QA-A",page:1,size:1),default)).Single().WaferId==1m && (await source.ReadAsync(Q(ReadMode.State,"QA-A",page:2,size:1),default)).Single().WaferId==2m,"two pages");
var denied=await CandidateHandler.ReadAsync("QA",ReadMode.State,"QA",null,null,1,10,new DenyGate(),source);
Check(denied.Status==403,"fake gate denies");
using(var cancelled=new CancellationTokenSource()) { cancelled.Cancel(); try { await source.ReadAsync(Q(ReadMode.State,"QA"),cancelled.Token); throw new Exception("cancellation accepted"); } catch(OperationCanceledException) { Check(true,"cancelled request propagates"); } }
await Exec("REVOKE SELECT ON \"YMES\".tbl_pwipbumpmapfilestate FROM wpp06_reader");
Check((await CandidateHandler.ReadAsync("QA",ReadMode.State,"QA",null,null,1,10,gate,source)).Status==503,"missing SELECT fails closed");
Check((await CandidateHandler.ReadAsync("QA",ReadMode.History,"QA",null,null,1,10,gate,source)).Status==200,"other relation remains readable");
Console.WriteLine($"{checks} synthetic PG assertions passed.");
sealed class AllowGate : IFakePermission { public Task<bool> CanReadAsync(string actor,ReadMode mode,CancellationToken token)=>Task.FromResult(true); }
sealed class DenyGate : IFakePermission { public Task<bool> CanReadAsync(string actor,ReadMode mode,CancellationToken token)=>Task.FromResult(false); }

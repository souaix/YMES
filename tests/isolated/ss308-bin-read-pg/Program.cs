using Npgsql;
using Ss308BinRead;

// Fresh disposable local cluster only; identity is checked before test setup.
const string run=@"D:\YMes\.tools\pg14-local-qa-20261202\ss308-adapter-qa";
const string data="D:/YMes/.tools/pg14-local-qa-20261202/ss308-adapter-qa/data";
var id=File.ReadAllText(Path.Combine(run,"cluster-id.txt")).Trim();
if(!ulong.TryParse(id,out _) || id=="7483802566828922547")throw new Exception("Unsafe cluster identity");
var pass=File.ReadAllText(Path.Combine(run,"pgpass.txt")).Trim().Split(':',5);
if(pass.Length!=5 || pass[0]!="127.0.0.1" || pass[1]!="15578" || pass[3]!="postgres")throw new Exception("Unexpected credentials target");
var b=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15578,Database="ymes",Username="postgres",Password=pass[4],Pooling=false,Timeout=3};
await using var admin=new NpgsqlConnection(b.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()",admin))
await using(var r=await cmd.ExecuteReaderAsync())
    if(!await r.ReadAsync() || r.GetString(0)!=id || r.GetString(1)!=data || r.GetString(2)!="ymes" || r.GetString(3)!="127.0.0.1" || r.GetInt32(4)!=15578)throw new Exception("Cluster identity mismatch");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE ss308_reader;
CREATE TABLE "YMES".tblsysbin(binno varchar(10) PRIMARY KEY,binorder numeric(3,0) DEFAULT 99,
 datastamp numeric(11,0) DEFAULT 0,creator varchar(10),createdate timestamp(0),reviser varchar(10),revisedate timestamp(0));
GRANT USAGE ON SCHEMA "YMES" TO ss308_reader; GRANT SELECT ON "YMES".tblsysbin TO ss308_reader;
INSERT INTO "YMES".tblsysbin(binno,binorder,datastamp,creator,createdate,reviser,revisedate) VALUES
 ('LOW',1,3,'QA','2026-12-03 01:02:03',NULL,NULL),('A%',2,NULL,NULL,NULL,NULL,NULL),
 ('A_',2,2,NULL,NULL,NULL,NULL),('A\',2,0,NULL,NULL,NULL,NULL),('NULL',NULL,NULL,NULL,NULL,NULL,NULL),
 ('é',3,1,NULL,NULL,NULL,NULL),('晶🙂',4,1,NULL,NULL,NULL,NULL);
""");
b.Options="-c role=ss308_reader";await using var ds=NpgsqlDataSource.Create(b.ConnectionString);
var source=new PostgresBinSource(ds);var gate=new Allow();var n=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);n++;Console.WriteLine("PASS "+label);}
var ordered=await source.ReadAsync(new("A",1,100),default);
Check(ordered.Select(x=>x.BinNo).SequenceEqual(["A%","A\\","A_"]),"C tie order and search");
var low=await CandidateHandler.ReadAsync("QA","low",1,10,gate,source);
Check(low.Status==200 && low.Rows?.Single().BinOrder==1m && low.Rows[0].DataStamp==3m && low.Rows[0].Creator=="QA" && low.Rows[0].CreateDate?.Kind==DateTimeKind.Unspecified,"numeric timestamp mappings");
var nulls=await CandidateHandler.ReadAsync("QA","NULL",1,10,gate,source);var nullRow=nulls.Rows?.Single();
Check(nullRow is not null && nullRow.BinOrder is null && nullRow.DataStamp is null && nullRow.Creator is null && nullRow.ReviseDate is null,"nullable mappings");
Check((await source.ReadAsync(new("",1,100),default)).Last().BinNo=="NULL","null bin order last");
Check((await CandidateHandler.ReadAsync("QA","%",1,10,gate,source)).Rows?.Single().BinNo=="A%","percent literal");
Check((await CandidateHandler.ReadAsync("QA","_",1,10,gate,source)).Rows?.Single().BinNo=="A_","underscore literal");
Check((await CandidateHandler.ReadAsync("QA","\\",1,10,gate,source)).Rows?.Single().BinNo=="A\\","backslash literal");
Check((await CandidateHandler.ReadAsync("QA","晶🙂",1,10,gate,source)).Rows?.Single().BinNo=="晶🙂","Unicode literal");
Check((await CandidateHandler.ReadAsync("QA","É",1,10,gate,source)).Rows?.Count==0 && (await CandidateHandler.ReadAsync("QA","é",1,10,gate,source)).Rows?.Count==1,"accent distinction in C locale");
Check((await CandidateHandler.ReadAsync("QA","' OR 1--",1,10,gate,source)).Rows?.Count==0,"SQL-like literal");
var p1=await CandidateHandler.ReadAsync("QA","A",1,2,gate,source);var p2=await CandidateHandler.ReadAsync("QA","A",2,2,gate,source);
Check(p1.Rows?.Select(x=>x.BinNo).SequenceEqual(["A%","A\\"])==true && p2.Rows?.Select(x=>x.BinNo).SequenceEqual(["A_"])==true,"paged results");
await Exec("INSERT INTO \"YMES\".tblsysbin(binno,binorder,datastamp) VALUES('NAN',5,'NaN')");
Check((await CandidateHandler.ReadAsync("QA","NAN",1,10,gate,source)).Status==503,"DataStamp NaN fails closed rather than zero");
Check((await CandidateHandler.ReadAsync(null,"A",1,10,gate,source)).Status==401,"anonymous denied");
Check((await CandidateHandler.ReadAsync("QA","A",1,10,new Deny(),source)).Status==403,"fake gate denied");
using(var cancelled=new CancellationTokenSource()){cancelled.Cancel();try{await source.ReadAsync(new("A",1,10),cancelled.Token);throw new Exception("Cancellation accepted");}catch(OperationCanceledException){Check(true,"pre-cancelled request");}}
await Exec("REVOKE SELECT ON \"YMES\".tblsysbin FROM ss308_reader");
Check((await CandidateHandler.ReadAsync("QA","LOW",1,10,gate,source)).Status==503,"missing SELECT fails closed");
Console.WriteLine($"{n} synthetic PG assertions passed.");
sealed class Allow:IBinPermission{public Task<bool> CanReadAsync(string actor,CancellationToken token)=>Task.FromResult(true);}
sealed class Deny:IBinPermission{public Task<bool> CanReadAsync(string actor,CancellationToken token)=>Task.FromResult(false);}

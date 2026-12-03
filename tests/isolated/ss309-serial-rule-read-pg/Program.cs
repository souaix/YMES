using Npgsql;
using Ss309SerialRuleRead;

// Fresh, disposable local cluster only. Validate identity before any DDL or DML.
const string run=@"D:\YMes\.tools\pg14-local-qa-20261202\ss309-adapter-qa";
const string data="D:/YMes/.tools/pg14-local-qa-20261202/ss309-adapter-qa/data";
var id=File.ReadAllText(Path.Combine(run,"cluster-id.txt")).Trim();
if(!ulong.TryParse(id,out _) || id=="7483802566828922547")throw new Exception("Unsafe cluster identity");
var pass=File.ReadAllText(Path.Combine(run,"pgpass.txt")).Trim().Split(':',5);
if(pass.Length!=5 || pass[0]!="127.0.0.1" || pass[1]!="15577" || pass[3]!="postgres")throw new Exception("Unexpected credentials target");
var b=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15577,Database="ymes",Username="postgres",Password=pass[4],Pooling=false,Timeout=3};
await using var admin=new NpgsqlConnection(b.ConnectionString);await admin.OpenAsync();
await using(var command=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()",admin))
await using(var r=await command.ExecuteReaderAsync())
    if(!await r.ReadAsync() || r.GetString(0)!=id || r.GetString(1)!=data || r.GetString(2)!="ymes" || r.GetString(3)!="127.0.0.1" || r.GetInt32(4)!=15577)throw new Exception("Cluster identity mismatch");
async Task Exec(string sql){await using var command=new NpgsqlCommand(sql,admin);await command.ExecuteNonQueryAsync();}
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE ss309_reader;
CREATE TABLE "YMES".tblsysserialrulebasis(serialtype varchar(50) NOT NULL,enable numeric(1,0) DEFAULT 0 NOT NULL,creator varchar(10) NOT NULL,createdate timestamp NOT NULL,reviser varchar(10),revisedate timestamp,description varchar(255),serialtypeno varchar(50) DEFAULT 'DEFAULT' NOT NULL,datastamp numeric(11,0) DEFAULT 0,PRIMARY KEY(serialtype,serialtypeno));
CREATE TABLE "YMES".tblsysserialruledetail(serialtype varchar(50) NOT NULL,itemno numeric(2,0) NOT NULL,sourcetype varchar(50) NOT NULL,seriallength numeric(2,0) NOT NULL,searchstart numeric(2,0) NOT NULL,decimaltype numeric(1,0),userdefine varchar(50),serialcodeflag numeric(1,0),description varchar(255),serialtypeno varchar(50) DEFAULT 'DEFAULT' NOT NULL,getdata numeric(1,0) DEFAULT 0,functionname varchar(100),padleft numeric(1,0),PRIMARY KEY(serialtype,serialtypeno,itemno));
GRANT USAGE ON SCHEMA "YMES" TO ss309_reader;
GRANT SELECT ON "YMES".tblsysserialrulebasis,"YMES".tblsysserialruledetail TO ss309_reader;
INSERT INTO "YMES".tblsysserialrulebasis(serialtype,serialtypeno,enable,creator,createdate,description,datastamp) VALUES
 ('QA%_','A',1,'QA','2026-12-03 01:02:03.123456','before',NULL),('QA%_','B',0,'QA','2026-12-03 01:02:03','empty',0),
 ('QA%_','晶🙂',0,'QA','2026-12-03 01:02:03','unicode',0),('NAN','A',0,'QA','2026-12-03 01:02:03','numeric NaN','NaN');
INSERT INTO "YMES".tblsysserialruledetail(serialtype,serialtypeno,itemno,sourcetype,seriallength,searchstart,decimaltype,userdefine,serialcodeflag,description,getdata,functionname,padleft) VALUES
 ('QA%_','A',2,'Y2',2,-1,NULL,NULL,NULL,NULL,NULL,NULL,NULL),('QA%_','A',1,'SN',3,-1,1,'-',1,'fixture',0,'NEVER_EXECUTE',1);
""");
b.Options="-c role=ss309_reader";
await using var ds=NpgsqlDataSource.Create(b.ConnectionString);var factory=new PostgresSnapshotFactory(ds);var gate=new Allow();var n=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);n++;Console.WriteLine("PASS "+label);}
var list=await CandidateHandler.ListAsync("QA","QA%_",1,100,gate,factory);
Check(list.Status==200 && list.Rows?.Select(x=>x.SerialTypeNo).SequenceEqual(["A","B","晶🙂"])==true,"literal key, C order");
Check((await CandidateHandler.ListAsync("QA","qa%_",1,100,gate,factory)).Rows?.Count==0,"case distinction in C locale");
Check((await CandidateHandler.ListAsync("QA","' OR 1=1 --",1,100,gate,factory)).Rows?.Count==0,"SQL-like literal key");
var page=await CandidateHandler.ListAsync("QA","QA%_",2,1,gate,factory);Check(page.Rows?.Single().SerialTypeNo=="B","bounded pagination");
var missing=await CandidateHandler.GetAsync("QA","QA%_","missing",gate,factory);Check(missing.Status==404 && missing.Rule is null,"missing header");
var empty=await CandidateHandler.GetAsync("QA","QA%_","B",gate,factory);Check(empty.Status==200 && empty.Rule?.Details.Count==0,"empty details");
var read=await CandidateHandler.GetAsync("QA","QA%_","A",gate,factory);
Check(read.Status==200 && read.Rule?.Header.Description=="before" && read.Rule.Header.DataStamp is null && read.Rule.Header.CreateDate.Kind==DateTimeKind.Unspecified && read.Rule.Header.CreateDate.Ticks%TimeSpan.TicksPerSecond==1234560,"header mappings and microseconds");
Check(read.Rule?.Details.Select(x=>x.ItemNo).SequenceEqual([1m,2m])==true && read.Rule.Details[0].FunctionName=="NEVER_EXECUTE" && read.Rule.Details[1].DecimalType is null && read.Rule.Details[1].SearchStart==-1m,"detail mappings and order");
Check((await CandidateHandler.GetAsync("QA","NAN","A",gate,factory)).Status==503,"numeric NaN fails closed rather than zero");
Check((await CandidateHandler.GetAsync(null,"QA%_","A",gate,factory)).Status==401,"anonymous denied");
Check((await CandidateHandler.GetAsync("QA","QA%_","A",new Deny(),factory)).Status==403,"fake gate denied");
using(var cancelled=new CancellationTokenSource()){cancelled.Cancel();try{await factory.OpenAsync(cancelled.Token);throw new Exception("Cancellation accepted");}catch(OperationCanceledException){Check(true,"pre-cancelled request");}}
await using(var snapshot=await factory.OpenAsync(default)){
 var before=await snapshot.HeaderAsync("QA%_","A",default);
 await Exec("UPDATE \"YMES\".tblsysserialrulebasis SET description='after' WHERE serialtype='QA%_' AND serialtypeno='A'; UPDATE \"YMES\".tblsysserialruledetail SET sourcetype='NEW' WHERE serialtype='QA%_' AND serialtypeno='A' AND itemno=1");
 var oldHeader=await snapshot.HeaderAsync("QA%_","A",default);var oldDetails=await snapshot.DetailsAsync("QA%_","A",201,default);
 Check(before?.Description=="before" && oldHeader?.Description=="before" && oldDetails[0].SourceType=="SN","adapter snapshot survives concurrent committed changes");
}
var after=await CandidateHandler.GetAsync("QA","QA%_","A",gate,factory);
Check(after.Rule?.Header.Description=="after" && after.Rule.Details[0].SourceType=="NEW","new snapshot sees changes");
await Exec("REVOKE SELECT ON \"YMES\".tblsysserialruledetail FROM ss309_reader");
Check((await CandidateHandler.GetAsync("QA","QA%_","A",gate,factory)).Status==503,"detail SELECT missing fails closed");
Check((await CandidateHandler.ListAsync("QA","QA%_",1,10,gate,factory)).Status==200,"basis list remains readable");
Console.WriteLine($"{n} synthetic PG assertions passed.");
sealed class Allow:IRulePermission { public Task<bool> CanReadAsync(string actor,CancellationToken token)=>Task.FromResult(true); }
sealed class Deny:IRulePermission { public Task<bool> CanReadAsync(string actor,CancellationToken token)=>Task.FromResult(false); }

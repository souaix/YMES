using Npgsql;
using Ss202ParameterRead;

// Only a freshly-created, disposable loopback cluster; identity guard before all DDL/DML.
const string run=@"D:\YMes\.tools\pg14-local-qa-20261202\ss202-read-qa";
const string data="D:/YMes/.tools/pg14-local-qa-20261202/ss202-read-qa/data";
var id=File.ReadAllText(Path.Combine(run,"cluster-id.txt")).Trim();
if(!ulong.TryParse(id,out _) || id=="7483802566828922547")throw new Exception("Unsafe cluster identity");
var pass=File.ReadAllText(Path.Combine(run,"pgpass.txt")).Trim().Split(':',5);
if(pass.Length!=5 || pass[0]!="127.0.0.1" || pass[1]!="15576" || pass[3]!="postgres")throw new Exception("Unexpected credentials target");
var b=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15576,Database="ymes",Username="postgres",Password=pass[4],Pooling=false,Timeout=3};
await using var admin=new NpgsqlConnection(b.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()",admin))
await using(var r=await cmd.ExecuteReaderAsync())
    if(!await r.ReadAsync() || r.GetString(0)!=id || r.GetString(1)!=data || r.GetString(2)!="ymes" || r.GetString(3)!="127.0.0.1" || r.GetInt32(4)!=15576)throw new Exception("Cluster identity mismatch");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE ss202_reader;
CREATE TABLE "YMES".tblsysmesparameter(
 parameterno varchar(30) PRIMARY KEY, parametername varchar(50) NOT NULL, tablename varchar(50), fieldname varchar(50),
 condition varchar(50), description varchar(255), issuestate numeric(1,0) NOT NULL DEFAULT 0,
 parametertype numeric(1,0) NOT NULL DEFAULT 0, functionname varchar(50), parameterclass numeric(1,0) NOT NULL,
 showname varchar(50) DEFAULT 'N/A', datastamp numeric(11,0) DEFAULT 0, creator varchar(10),
 createdate timestamp, reviser varchar(10), revisedate timestamp);
GRANT USAGE ON SCHEMA "YMES" TO ss202_reader;
GRANT SELECT ON "YMES".tblsysmesparameter TO ss202_reader;
INSERT INTO "YMES".tblsysmesparameter(parameterno,parametername,issuestate,parametertype,parameterclass,datastamp,createdate,condition) VALUES
 ('QA-Z','zero',0,0,1,NULL,'2026-12-03 01:02:03','DROP TABLE pretend'),
 ('QA-A','pending',1,1,0,1,NULL,NULL),('QA-B','active',2,2,0,2,NULL,NULL),
 ('QA-C','unused',-1,0,1,3,NULL,NULL),('Q%_LIT','literal',0,0,0,4,NULL,NULL),('é','accent',0,0,0,5,NULL,NULL);
""");
b.Options="-c role=ss202_reader";
await using var ds=NpgsqlDataSource.Create(b.ConnectionString);var source=new PostgresSource(ds);var gate=new Allow();var n=0;
void Check(bool x,string label){if(!x)throw new Exception("FAIL "+label);n++;Console.WriteLine("PASS "+label);}
var rows=await source.ReadAsync(new("",null,1,100),default);
Check(rows.Count==6 && rows.Select(x=>x.IssueState).Distinct().Count()==4,"four states");
Check(rows.Select(x=>x.ParameterNo).SequenceEqual(["Q%_LIT","QA-A","QA-B","é","QA-C","QA-Z"]),"class then C key ordering");
var z=rows.Single(x=>x.ParameterNo=="QA-Z");
Check(z.DataStamp is null && z.TableName is null && z.Condition=="DROP TABLE pretend" && z.CreateDate?.Kind==DateTimeKind.Unspecified,"nullable, literal condition and timestamp");
Check(rows.Single(x=>x.ParameterNo=="QA-A").DataStamp==1m && rows.Single(x=>x.ParameterNo=="QA-B").ParameterType==2,"decimal and numeric mappings");
Check((await source.ReadAsync(new("%_",null,1,100),default)).Single().ParameterNo=="Q%_LIT","wildcards literal");
Check((await source.ReadAsync(new("qa-",null,1,100),default)).Count==4,"ASCII case folding");
Check((await source.ReadAsync(new("É",null,1,100),default)).Count==0,"C locale accented distinction");
Check((await source.ReadAsync(new("' OR 1=1 --",null,1,100),default)).Count==0,"SQL-like search literal");
Check((await source.ReadAsync(new("",-1,1,100),default)).Single().ParameterNo=="QA-C","state filter");
var p1=await Handler.ReadAsync("QA","",null,1,2,gate,source);var p2=await Handler.ReadAsync("QA","",null,2,2,gate,source);
Check(p1.Status==200 && p1.HasMore && p1.Rows?.Count==2 && p2.Rows?.Count==2 && p1.Rows[0].ParameterNo!=p2.Rows[0].ParameterNo,"paged results");
using(var cancelled=new CancellationTokenSource()){cancelled.Cancel();try{await source.ReadAsync(new("",null,1,10),cancelled.Token);throw new Exception("Cancellation accepted");}catch(OperationCanceledException){Check(true,"pre-cancelled request");}}
await Exec("REVOKE SELECT ON \"YMES\".tblsysmesparameter FROM ss202_reader");
Check((await Handler.ReadAsync("QA","",null,1,10,gate,source)).Status==503,"missing SELECT fails closed");
Console.WriteLine($"{n} synthetic PG assertions passed.");
sealed class Allow:IPermission { public Task<bool> CanReadAsync(string actor,CancellationToken token)=>Task.FromResult(true); }

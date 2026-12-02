using Ep202MasterRead;
using Npgsql;
using System.Security.Cryptography;

// Disposable loopback PG and synthetic fixtures only; not a production adapter or authorization test.
const string root=@"D:\YMes\.tools\pg14-local-qa-20261202\ep202-master-qa";
const string dataDir="D:/YMes/.tools/pg14-local-qa-20261202/ep202-master-qa/data";
// Run from the repository root so the on-disk check refers to this checkout.
var sourceFile=Path.GetFullPath(Path.Combine(Environment.CurrentDirectory,"tests","isolated","ep202-master-read","Candidate.cs"));
const string expectedSource="14024e0462a35d2559e7635070bf6ca506dfb9580644e0c2819e5bd0c398660a";
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(sourceFile))).ToLowerInvariant()!=expectedSource) throw new Exception("on-disk candidate changed");
var id=File.ReadAllText(Path.Combine(root,"cluster-id.txt")).Trim();if(!ulong.TryParse(id,out _) || id=="7483802566828922547")throw new Exception("bad test cluster ID");
var cb=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15550,Database="ep202_master_qa",Username="postgres",Pooling=false,Timeout=5,CommandTimeout=5};cb["Passfile"]=Path.Combine(root,"pgpass.txt");
await using var admin=new NpgsqlConnection(cb.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",admin))
await using(var r=await cmd.ExecuteReaderAsync())
 if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15550||r.GetString(3)!="ep202_master_qa"||r.GetString(4).Replace('\\','/')!=dataDir)throw new Exception("test target mismatch");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE ROLE ep202_reader NOLOGIN;
CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tbleqpaccessorytype (accessorytype varchar(50) PRIMARY KEY,description varchar(255),creator varchar(10),createdate timestamp,issuestate numeric(1,0) NOT NULL DEFAULT 0,accessorycategory varchar(50) NOT NULL DEFAULT 'NA',datastamp numeric(11,0) DEFAULT 0,reviser varchar(10),revisedate timestamp);
GRANT USAGE ON SCHEMA "YMES" TO ep202_reader; GRANT SELECT ON "YMES".tbleqpaccessorytype TO ep202_reader;
INSERT INTO "YMES".tbleqpaccessorytype VALUES
('Z_ACTIVE','z',NULL,NULL,2,'B',0,NULL,NULL),('a%_\','alpha','QA','2026-12-03 01:02:03',2,'A',NULL,'REV',NULL),
('UNUSED',NULL,NULL,NULL,-1,'NA',NULL,NULL,NULL),('NEW',NULL,NULL,NULL,0,'NA',NULL,NULL,NULL),('PENDING',NULL,NULL,NULL,1,'NA',NULL,NULL,NULL),
('é',NULL,NULL,NULL,2,'B',NULL,NULL,NULL),('É',NULL,NULL,NULL,2,'B',NULL,NULL,NULL);
""");
var readerSettings=new NpgsqlConnectionStringBuilder(cb.ConnectionString){Options="-c role=ep202_reader"};
await using var ds=NpgsqlDataSource.Create(readerSettings.ConnectionString);var source=new PostgresSource(ds);var permission=new Allow();var count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;}
async Task<ReadResult> Query(int state,string? term="")=>await Handler.ReadAsync("TEST",state,term,permission,source);
foreach(var pair in new (int,string)[]{(-1,"UNUSED"),(0,"NEW"),(1,"PENDING"),(2,"Z_ACTIVE")})
{var r=await Query(pair.Item1,pair.Item2);Check(r.Status==200&&r.Rows!.Single().AccessoryType==pair.Item2,"four states");}
var active=await Query(2);Check(active.Status==200&&active.Rows!.Count==4,"active count");
Check(active.Rows![0].AccessoryType=="a%_\\"&&active.Rows[1].AccessoryType=="Z_ACTIVE","C ordering categories");
var row=active.Rows[0];Check(row.Description=="alpha"&&row.DataStamp is null&&row.Creator=="QA"&&row.CreateDate==new DateTime(2026,12,3,1,2,3)&&row.Reviser=="REV"&&row.ReviseDate is null,"nullable and timestamp mapping");
Check((await Query(2,"%_")).Rows!.Single().AccessoryType=="a%_\\","wildcards literal");
Check((await Query(2,"A%_")).Rows!.Single().AccessoryType=="a%_\\","ASCII case fold");
Check((await Query(2,"' OR 1=1--")).Rows!.Count==0,"SQL-shaped literal");
Check((await Query(2,"é")).Rows!.Count==1 && (await Query(2,"É")).Rows!.Count==1,"C locale non-ASCII case limitation");
await Exec("INSERT INTO \"YMES\".tbleqpaccessorytype(accessorytype,issuestate,accessorycategory) SELECT 'BULK'||lpad(n::text,4,'0'),0,'NA' FROM generate_series(1,500) n");
var cap=await Query(0,"BULK");Check(cap.Status==200&&cap.Rows!.Count==500,"500 accepted");
await Exec("INSERT INTO \"YMES\".tbleqpaccessorytype(accessorytype,issuestate,accessorycategory) VALUES('BULK0501',0,'NA')");
Check((await Query(0,"BULK")).Status==413,"501 rejected");
await Exec("REVOKE SELECT ON \"YMES\".tbleqpaccessorytype FROM ep202_reader");
Check((await Query(2)).Status==503,"missing SELECT fails closed");
Console.WriteLine($"PASS {count} local PostgreSQL/Npgsql synthetic checks; C locale; no production DB or real ACL");
sealed class Allow:IPermission{public Task<bool> CanReadAsync(string actor,CancellationToken ct)=>Task.FromResult(true);}

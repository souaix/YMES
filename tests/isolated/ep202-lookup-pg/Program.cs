using Npgsql;
using YMes.Api.Equipment;
const string baseDir=@"D:\YMes\.tools\pg14-local-qa-20261202\ep202-lookup-qa";
const string dataDir="D:/YMes/.tools/pg14-local-qa-20261202/ep202-lookup-qa/data";
var expected=File.ReadAllText(Path.Combine(baseDir,"cluster-id.txt")).Trim();
if(!ulong.TryParse(expected,out _)||expected=="7483802566828922547")throw new Exception("invalid local cluster identity");
var cs=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15546,Username="postgres",Database="ep202_lookup_qa",Pooling=false,Timeout=5,CommandTimeout=5};cs["Passfile"]=Path.Combine(baseDir,"pgpass.txt");
await using var ds=NpgsqlDataSource.Create(cs.ConnectionString);await using var conn=await ds.OpenConnectionAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",conn))
await using(var r=await cmd.ExecuteReaderAsync()){if(!await r.ReadAsync()||r.GetString(0)!=expected||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15546||r.GetString(3)!="ep202_lookup_qa"||r.GetString(4).Replace('\\','/')!=dataDir)throw new Exception("local cluster mismatch");}
async Task Exec(string sql){await using var c=new NpgsqlCommand(sql,conn);await c.ExecuteNonQueryAsync();}
await Exec("CREATE SCHEMA \"YMES\"; CREATE TABLE \"YMES\".tbleqpaccessorytype(accessorytype varchar(50) PRIMARY KEY, description varchar(255),creator varchar(10),createdate timestamp,issuestate numeric(1,0) NOT NULL,accessorycategory varchar(50) NOT NULL,datastamp numeric(11,0),reviser varchar(10),revisedate timestamp); CREATE ROLE ep202_no_read; GRANT USAGE ON SCHEMA \"YMES\" TO ep202_no_read;");
await Exec("INSERT INTO \"YMES\".tbleqpaccessorytype(accessorytype,issuestate,accessorycategory) VALUES('A',2,'治具'),('Z',2,'QA'),('NONE',0,'NOT_ACTIVE'),('HOLD',1,'NOT_ACTIVE'),('STOP',-1,'NOT_ACTIVE')");
var store=new PostgresAccessoryTypeLookupStore(ds);var checks=0;void Check(bool b,string name){if(!b)throw new Exception(name);checks++;}
var list=await store.ListAsync(default);Check(list.Count==2,"approved only");Check(list[0].AccessoryType=="A"&&list[1].AccessoryType=="Z","C sorted");Check(list[0].AccessoryCategory=="治具","non-ascii category");
await Exec("SET ROLE ep202_no_read");var denied=false;try{await using var c=PostgresAccessoryTypeLookupStore.CreateCommand();c.Connection=conn;await using var ignored=await c.ExecuteReaderAsync();}catch(PostgresException e) when(e.SqlState==PostgresErrorCodes.InsufficientPrivilege){denied=true;}finally{await Exec("RESET ROLE");}Check(denied,"missing SELECT denied");
await Exec("INSERT INTO \"YMES\".tbleqpaccessorytype(accessorytype,issuestate,accessorycategory) SELECT 'bulk-'||n::text,2,'QA' FROM generate_series(1,510) n");
Check((await store.ListAsync(default)).Count==501,"SQL max+1");
Console.WriteLine($"{checks} isolated PostgreSQL/Npgsql lookup checks passed");

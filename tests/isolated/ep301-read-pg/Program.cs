using Npgsql;
using YMes.Api.Equipment;

// Reject all non-isolated targets before creating any synthetic fixture.
const string baseDir=@"D:\YMes\.tools\pg14-local-qa-20261202\ep301-read-qa";
const string dataDir="D:/YMes/.tools/pg14-local-qa-20261202/ep301-read-qa/data";
var expected=File.ReadAllText(Path.Combine(baseDir,"cluster-id.txt")).Trim();
if(!ulong.TryParse(expected,out _)||expected=="7483802566828922547")throw new Exception("invalid cluster identity");
var cs=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15545,Username="postgres",Database="ep301_read_qa",Pooling=false,Timeout=5,CommandTimeout=5};
cs["Passfile"]=Path.Combine(baseDir,"pgpass.txt");
await using var ds=NpgsqlDataSource.Create(cs.ConnectionString);
await using var conn=await ds.OpenConnectionAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",conn))
await using(var r=await cmd.ExecuteReaderAsync()){
 if(!await r.ReadAsync()||r.GetString(0)!=expected||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15545||r.GetString(3)!="ep301_read_qa"||r.GetString(4).Replace('\\','/')!=dataDir)throw new Exception("cluster mismatch");
}
async Task Exec(string sql){await using var c=new NpgsqlCommand(sql,conn);await c.ExecuteNonQueryAsync();}
await Exec("CREATE SCHEMA \"YMES\"; CREATE TABLE \"YMES\".tbleqpcarriercategory (carriercategory varchar(50) PRIMARY KEY,description varchar(255),creator varchar(10),createdate timestamp,issuestate numeric(1,0) NOT NULL,datastamp numeric(11,0),reviser varchar(10),revisedate timestamp); CREATE ROLE ep301_no_read; GRANT USAGE ON SCHEMA \"YMES\" TO ep301_no_read;");
await using(var insert=new NpgsqlCommand("INSERT INTO \"YMES\".tbleqpcarriercategory(carriercategory,description,issuestate,datastamp) VALUES(@name,@description,@state,@stamp)",conn)){
 insert.Parameters.Add("name",NpgsqlTypes.NpgsqlDbType.Text);insert.Parameters.Add("description",NpgsqlTypes.NpgsqlDbType.Text);insert.Parameters.Add("state",NpgsqlTypes.NpgsqlDbType.Numeric);insert.Parameters.Add("stamp",NpgsqlTypes.NpgsqlDbType.Numeric);
 foreach(var (name,state,stamp) in new (string,int,decimal?)[]{("%_\\literal",0,null),("O'Hare",0,0m),("A🙂",-1,99m),("ordinary",2,3m)}){insert.Parameters["name"].Value=name;insert.Parameters["description"].Value=DBNull.Value;insert.Parameters["state"].Value=state;insert.Parameters["stamp"].Value=stamp is null?DBNull.Value:stamp.Value;await insert.ExecuteNonQueryAsync();}
}
var store=new PostgresCarrierCategoryReadStore(ds);var checks=0;void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
var all=await store.ListAsync(0,null,default);Check(all.Count==2,"state filter");
Check(all.Single(x=>x.CarrierCategory=="%_\\literal").DataStamp is null&&all[0].Description is null,"nullable unchanged");
Check((await store.ListAsync(0,"%_\\",default)).Single().CarrierCategory=="%_\\literal","wildcards literal");
Check((await store.ListAsync(0,"' OR 1=1--",default)).Count==0,"SQL-like text literal");
Check((await store.ListAsync(0,"hare",default)).Single().CarrierCategory=="O'Hare","case-insensitive term");
Check((await store.ListAsync(-1,"🙂",default)).Single().CarrierCategory=="A🙂","non-BMP search");
Check((await store.ListAsync(1,null,default)).Count==0,"empty result");
await Exec("SET ROLE ep301_no_read");
var denied=false;try{await using var c=PostgresCarrierCategoryReadStore.CreateCommand(0,null);c.Connection=conn;await using var ignored=await c.ExecuteReaderAsync();}catch(PostgresException e) when(e.SqlState==PostgresErrorCodes.InsufficientPrivilege){denied=true;}finally{await Exec("RESET ROLE");}
Check(denied,"missing SELECT denied");
await Exec("INSERT INTO \"YMES\".tbleqpcarriercategory(carriercategory,issuestate) SELECT 'bulk-' || n::text,0 FROM generate_series(1,510) AS n");
var bounded=await store.ListAsync(0,"bulk-",default);Check(bounded.Count==501,"SQL cap fetches 501");
Console.WriteLine($"{checks} isolated PostgreSQL/Npgsql repository checks passed");

using System.Reflection;
using Npgsql;
using YMes.Api.Quality;

// Synthetic PG only. Identity is checked before fixture DDL or DML.
const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\qc218-product-reason-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/qc218-product-reason-qa/data";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster ID");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15583" || pass[3] != "postgres") throw new Exception("Unsafe credentials target");
var cs = new NpgsqlConnectionStringBuilder { Host="127.0.0.1",Port=15583,Database="ymes",Username="postgres",Password=pass[4],Pooling=false,Timeout=3 };
await using var admin = new NpgsqlConnection(cs.ConnectionString); await admin.OpenAsync();
await using(var cmd = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()",admin))
await using(var reader = await cmd.ExecuteReaderAsync())
 if(!await reader.ReadAsync() || reader.GetString(0)!=id || reader.GetString(1)!=data || reader.GetString(2)!="ymes" || reader.GetString(3)!="127.0.0.1" || reader.GetInt32(4)!=15583) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql){await using var c=new NpgsqlCommand(sql,admin);await c.ExecuteNonQueryAsync();}
async Task<long> Scalar(string sql){await using var c=new NpgsqlCommand(sql,admin);return (long)(await c.ExecuteScalarAsync())!;}
var tables = new[]{"tblqcitemparameter","tblqcitemfactor","tblqcitemreasonmap","tblqcsampleplanchange","tblqcitemrule","tblqccalculatescript","tblspcattlimit","tblqcitemforattributes"};
await Exec("GRANT USAGE ON SCHEMA \"YMES\" TO ymes_app;");
foreach(var table in tables){await Exec($"CREATE TABLE \"YMES\".{table}(qcitemno text NOT NULL,groupno text); GRANT SELECT,DELETE ON \"YMES\".{table} TO ymes_app;");}
async Task Seed(){foreach(var table in tables)await Exec($"INSERT INTO \"YMES\".{table} VALUES('QA-ITEM','N/A');");}
var method=typeof(Qc215Repository).GetMethod("DeleteExistingItem",BindingFlags.NonPublic|BindingFlags.Static) ?? throw new Exception("QC215 method not found");
cs.Options="-c role=ymes_app";
async Task Run(bool expectDenied){
 await using var c=new NpgsqlConnection(cs.ConnectionString);await c.OpenAsync();await using var tx=await c.BeginTransactionAsync();
 try {method.Invoke(null,new object[]{c,tx,"QA-ITEM"}); if(expectDenied) throw new Exception("Expected permission failure"); await tx.CommitAsync();}
 catch(TargetInvocationException ex) when(expectDenied && ex.InnerException is PostgresException pg && pg.SqlState==PostgresErrorCodes.InsufficientPrivilege){await tx.RollbackAsync();return;}
 if(expectDenied) throw new Exception("Missing denial");
}
// Rename only the synthetic QA relation to model a catalog where the optional table is absent.
await Exec("ALTER TABLE \"YMES\".tblqcitemprdreasonmap RENAME TO qa_held_product_reason_map;");
await Seed();await Run(false);
foreach(var table in tables)if(await Scalar($"SELECT count(*) FROM \"YMES\".{table}")!=0)throw new Exception("absent-table branch did not commit");
Console.WriteLine("PASS actual QC215 cleanup with optional relation absent");
await Exec("ALTER TABLE \"YMES\".qa_held_product_reason_map RENAME TO tblqcitemprdreasonmap;");
await Seed();await Exec("INSERT INTO \"YMES\".tblqcitemprdreasonmap(qcitemno,productno,reasonno) VALUES('QA-ITEM','QA-PRODUCT','QA-REASON');");
await Run(true);
foreach(var table in tables)if(await Scalar($"SELECT count(*) FROM \"YMES\".{table}")!=1)throw new Exception("prior deletion was not rolled back");
if(await Scalar("SELECT count(*) FROM \"YMES\".tblqcitemprdreasonmap")!=1)throw new Exception("target changed");
Console.WriteLine("PASS actual QC215 cleanup sees present relation, DELETE denied 42501 and transaction preserves all synthetic rows");
// These grants are to the disposable synthetic cluster's role only, never the production role.
await Exec("GRANT DELETE ON \"YMES\".tblqcitemprdreasonmap TO ymes_app;");
await Run(true);
foreach(var table in tables)if(await Scalar($"SELECT count(*) FROM \"YMES\".{table}")!=1)throw new Exception("DELETE-only failure did not roll back");
if(await Scalar("SELECT count(*) FROM \"YMES\".tblqcitemprdreasonmap")!=1)throw new Exception("DELETE-only target changed");
Console.WriteLine("PASS local DELETE-only grant remains insufficient; SQLSTATE 42501 and all rows preserved");
await Exec("GRANT SELECT(qcitemno) ON \"YMES\".tblqcitemprdreasonmap TO ymes_app;");
await Run(false);
foreach(var table in tables)if(await Scalar($"SELECT count(*) FROM \"YMES\".{table}")!=0)throw new Exception("cleanup did not commit after minimal test grants");
if(await Scalar("SELECT count(*) FROM \"YMES\".tblqcitemprdreasonmap")!=0)throw new Exception("target row not deleted after test grants");
Console.WriteLine("PASS local DELETE plus SELECT(qcitemno) allows actual QC215 cleanup");

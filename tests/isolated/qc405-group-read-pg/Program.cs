using Npgsql;
using Qc405GroupRead;

// Fixed disposable home-PC cluster only; identity guard precedes all DDL/DML.
const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\qc405-read-qa";
const string data = "D:/YMes/.tools/pg14-local-qa-20261202/qc405-read-qa/data";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster identity");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15574" || pass[3] != "postgres") throw new Exception("Unexpected credential target");
var builder = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15574, Database = "ymes", Username = "postgres", Password = pass[4], Pooling = false, Timeout = 3 };
await using var admin = new NpgsqlConnection(builder.ConnectionString); await admin.OpenAsync();
await using (var identity = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text, current_setting('data_directory'), current_database(), host(inet_server_addr()), inet_server_port()", admin))
await using (var r = await identity.ExecuteReaderAsync())
{
    if (!await r.ReadAsync() || r.GetString(0) != id || r.GetString(1) != data || r.GetString(2) != "ymes" || r.GetString(3) != "127.0.0.1" || r.GetInt32(4) != 15574) throw new Exception("Cluster identity mismatch");
}
async Task Exec(string sql) { await using var cmd = new NpgsqlCommand(sql, admin); await cmd.ExecuteNonQueryAsync(); }
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE qc405_reader;
CREATE TABLE "YMES".tblqcholddispgroupbasis (
 groupno varchar(20) PRIMARY KEY, groupname varchar(50) NOT NULL, departmentno varchar(20), description varchar(255),
 creator varchar(10), createdate timestamp, issuestate numeric(1,0) NOT NULL DEFAULT 0, datastamp numeric(11,0) DEFAULT 0,
 reviser varchar(10), revisedate timestamp);
GRANT USAGE ON SCHEMA "YMES" TO qc405_reader;
GRANT SELECT ON "YMES".tblqcholddispgroupbasis TO qc405_reader;
INSERT INTO "YMES".tblqcholddispgroupbasis(groupno,groupname,issuestate,datastamp,createdate,departmentno) VALUES
 ('QA-0','zero',0,NULL,'2026-12-03 01:02:03',NULL),('QA-1','one',1,1,NULL,'D'),
 ('QA-2','two',2,2,NULL,NULL),('QA-X','unused',-1,3,NULL,NULL),('Q%_LIT','literal',0,0,NULL,NULL),('é','accent',0,0,NULL,NULL);
""");
builder.Options = "-c role=qc405_reader";
await using var sourceData = NpgsqlDataSource.Create(builder.ConnectionString);
var source = new PostgresSource(sourceData); var gate = new AllowGate(); var checks=0;
void Check(bool ok, string label) { if (!ok) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
var rows = await source.ReadAsync(new(""), default);
Check(rows.Count == 6 && rows.Select(x => x.IssueState).Distinct().Count() == 4, "all four states");
var zero=rows.Single(x=>x.GroupNo=="QA-0");
Check(zero.DataStamp is null && zero.DepartmentNo is null && zero.CreateDate == new DateTime(2026,12,3,1,2,3) && zero.CreateDate.Value.Kind == DateTimeKind.Unspecified, "nullable fields and timestamp");
Check(rows.Single(x=>x.GroupNo=="QA-1").DataStamp == 1m && rows.Single(x=>x.GroupNo=="QA-1").DepartmentNo == "D", "decimal and optional field");
Check((await source.ReadAsync(new("%_"),default)).Select(x=>x.GroupNo).SequenceEqual(["Q%_LIT"]), "wildcard characters literal");
Check((await source.ReadAsync(new("qa-"),default)).Count == 4, "ASCII case search");
Check((await source.ReadAsync(new("' OR 1=1 --"),default)).Count == 0, "SQL-like input literal");
Check((await source.ReadAsync(new("É"),default)).Count == 0, "C locale accented case difference documented");
Check(rows.Select(x=>x.GroupNo).SequenceEqual(rows.Select(x=>x.GroupNo).OrderBy(x=>x, StringComparer.Ordinal)), "C ordering for fixture");
await Exec("DELETE FROM \"YMES\".tblqcholddispgroupbasis; INSERT INTO \"YMES\".tblqcholddispgroupbasis(groupno,groupname) SELECT 'Q-'||lpad(i::text,4,'0'),'QA' FROM generate_series(1,500) i;");
Check((await Handler.ReadAsync("QA", null, null, gate, source)).Rows?.Count == 500, "500 accepted from PG");
await Exec("INSERT INTO \"YMES\".tblqcholddispgroupbasis(groupno,groupname) VALUES('Q-0501','QA')");
var overflow = await Handler.ReadAsync("QA", null, null, gate, source);
Check(overflow.Status == 413 && overflow.Rows is null, "501 rejected without partial PG rows");
await Exec("REVOKE SELECT ON \"YMES\".tblqcholddispgroupbasis FROM qc405_reader");
Check((await Handler.ReadAsync("QA", null, null, gate, source)).Status == 503, "missing SELECT is fail-closed");
Console.WriteLine($"{checks} PG assertions passed; synthetic data only.");

sealed class AllowGate : IPermission { public Task<bool> CanReadAsync(string actor, CancellationToken token) => Task.FromResult(true); }

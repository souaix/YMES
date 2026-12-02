using Microsoft.AspNetCore.DataProtection;
using Npgsql;
using YMes.Api.Wip;

// Fixed disposable loopback cluster only. Never supply a connection string or credentials here.
const string root = @"D:\YMes\.tools\pg14-local-qa-20261202\wp303-race-qa";
const string datadir = "D:/YMes/.tools/pg14-local-qa-20261202/wp303-race-qa/data";
const int port = 15552;
const string database = "wp303_race_qa";
var id = File.ReadAllText(Path.Combine(root, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Refusing cluster identity");
var cb = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = port, Database = database, Username = "postgres", Pooling = false, Timeout = 5, CommandTimeout = 20 };
cb["Passfile"] = Path.Combine(root, "pgpass.txt");
await using var admin = new NpgsqlConnection(cb.ConnectionString);
await admin.OpenAsync();
await using (var guard = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')", admin))
await using (var r = await guard.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0) != id || r.GetString(1) != "127.0.0.1" || r.GetInt32(2) != port || r.GetString(3) != database || r.GetString(4).Replace('\\', '/') != datadir) throw new Exception("Refusing target");

async Task Exec(NpgsqlConnection c, string sql) { await using var cmd = new NpgsqlCommand(sql, c); await cmd.ExecuteNonQueryAsync(); }
async Task<T> Scalar<T>(NpgsqlConnection c, string sql) { await using var cmd = new NpgsqlCommand(sql, c); return (T)(await cmd.ExecuteScalarAsync())!; }
void Check(bool ok, string description) { if (!ok) throw new Exception(description); Console.WriteLine("PASS " + description); }

// Minimal isolated fixtures: the two status/log keys match the checked-in CREATE-only reference.
await Exec(admin, """
CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tbleqpequipmentbasis(equipmentno varchar(50) PRIMARY KEY,equipmenttype varchar(50),issuestate numeric(1,0));
CREATE TABLE "YMES".tbleqpconsumebasis(equipmenttype varchar(50),consumeno varchar(25),quantity numeric,toleranceqty numeric,period numeric,toleranceperiod numeric,PRIMARY KEY(equipmenttype,consumeno));
CREATE TABLE "YMES".tblwipeqpconsumestatus(equipmentno varchar(50) NOT NULL,consumeno varchar(25) NOT NULL,consumeseq varchar(30) NOT NULL,curqty numeric(8,0) NOT NULL,curperiod numeric(7,2) NOT NULL,creator varchar(10),createdate timestamp,revisor varchar(10),revisedate timestamp,PRIMARY KEY(equipmentno,consumeno));
CREATE TABLE "YMES".tblwipeqpconsumelog(equipmentno varchar(50) NOT NULL,consumeno varchar(25) NOT NULL,consumeseq varchar(30) NOT NULL,creator varchar(10),createdate timestamp,accqty numeric(8,0),accperiod numeric(7,2),PRIMARY KEY(equipmentno,consumeno,consumeseq));
INSERT INTO "YMES".tbleqpequipmentbasis VALUES('QA-A','QA-T',2);
INSERT INTO "YMES".tbleqpconsumebasis VALUES('QA-T','QA-U',100,0,100,0),('QA-T','QA-C',100,0,100,0);
-- Test-only latch: CreateAsync has finished its history query before this trigger waits.
CREATE FUNCTION "YMES".test_latch() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN PERFORM pg_advisory_xact_lock(95210001); RETURN NEW; END $$;
CREATE TRIGGER test_latch BEFORE INSERT ON "YMES".tblwipeqpconsumestatus FOR EACH ROW EXECUTE FUNCTION "YMES".test_latch();
""");

var workerBuilder = new NpgsqlConnectionStringBuilder(cb.ConnectionString) { ApplicationName = "wp303-race-candidate" };
await using var ds = NpgsqlDataSource.Create(workerBuilder.ConnectionString);
var repository = new Wp303EquipmentConsumeStatusRepository(ds, new Wp303VersionTokens(new EphemeralDataProtectionProvider()));

async Task RunCase(string consume, bool cooperates)
{
    await using var latch = new NpgsqlConnection(cb.ConnectionString);
    await using var other = new NpgsqlConnection(cb.ConnectionString);
    await latch.OpenAsync(); await other.OpenAsync();
    await Exec(latch, "SELECT pg_advisory_lock(95210001)");
    var candidate = repository.CreateAsync(new Wp303EquipmentConsumeStatusAddRequest { EquipmentNo = "QA-A", ConsumeNo = consume, ConsumeSeq = "QA-SEQ", CurQty = 0, CurPeriod = 0 }, "QA", CancellationToken.None);
    try
    {
        // pg_stat_activity confirms the real candidate has reached the post-check insert latch.
        var atLatch = false;
        for (var i = 0; i < 100 && !atLatch; i++)
        {
            atLatch = await Scalar<bool>(admin, "SELECT EXISTS (SELECT FROM pg_stat_activity WHERE application_name='wp303-race-candidate' AND wait_event_type='Lock' AND wait_event='advisory')");
            if (!atLatch) await Task.Delay(100);
        }
        Check(atLatch, consume + " real CreateAsync reached post-check barrier");
        await using var tx = await other.BeginTransactionAsync();
        if (cooperates)
        {
            var available = await Scalar<bool>(other, "SELECT pg_try_advisory_xact_lock(hashtextextended('YMES:WP303:ConsumeNo:QA-C',0))");
            Check(!available, "cooperating writer cannot acquire candidate lock before commit");
            var lockTask = Exec(other, "SELECT pg_advisory_xact_lock(hashtextextended('YMES:WP303:ConsumeNo:QA-C',0))");
            await Exec(latch, "SELECT pg_advisory_unlock(95210001)");
            await candidate;
            await lockTask;
            await Exec(other, "INSERT INTO \"YMES\".tblwipeqpconsumelog(equipmentno,consumeno,consumeseq) VALUES('QA-B','QA-C','QA-SEQ')");
            await tx.CommitAsync();
            Console.WriteLine("ORDER cooperating: candidate check -> blocked by advisory lock -> candidate commit -> other history commit");
        }
        else
        {
            await Exec(other, "INSERT INTO \"YMES\".tblwipeqpconsumelog(equipmentno,consumeno,consumeseq) VALUES('QA-B','QA-U','QA-SEQ')");
            await tx.CommitAsync();
            Check(!candidate.IsCompleted, "uncooperative history committed while candidate paused");
            await Exec(latch, "SELECT pg_advisory_unlock(95210001)");
            await candidate;
            Console.WriteLine("ORDER uncooperative: candidate check -> other history commit -> candidate commit");
        }
        await using var cmd = new NpgsqlCommand("SELECT (SELECT count(*) FROM \"YMES\".tblwipeqpconsumestatus WHERE consumeno=@c AND consumeseq='QA-SEQ'), (SELECT count(*) FROM \"YMES\".tblwipeqpconsumelog WHERE consumeno=@c AND upper(consumeseq)=upper('QA-SEQ'))", admin);
        cmd.Parameters.AddWithValue("c", consume);
        await using var result = await cmd.ExecuteReaderAsync();
        Check(await result.ReadAsync() && result.GetInt64(0) == 1 && result.GetInt64(1) == 1, consume + " final synthetic status=1 history=1 for same sequence");
    }
    finally { await Exec(latch, "SELECT pg_advisory_unlock_all()"); }
}
await RunCase("QA-U", false);
await RunCase("QA-C", true);
Console.WriteLine("Only synthetic CreateAsync and direct history INSERT schedules were tested; not Reset, full workflows, ACL, or production.");

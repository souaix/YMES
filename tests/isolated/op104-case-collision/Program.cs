using MES.Api.Data;
using MES.Contracts;
using Npgsql;

// Disposable loopback PG only. No user-supplied connection string or production credentials.
const string root = @"D:\YMes\.tools\pg14-local-qa-20261202\op104-case-qa";
const string dataDir = "D:/YMes/.tools/pg14-local-qa-20261202/op104-case-qa/data";
var id = File.ReadAllText(Path.Combine(root, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Invalid disposable cluster ID");
var cb = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15565, Database = "op104_case_qa", Username = "postgres", Pooling = false, Timeout = 5, CommandTimeout = 10 };
cb["Passfile"] = Path.Combine(root, "pgpass.txt");
await using var admin = new NpgsqlConnection(cb.ConnectionString);
await admin.OpenAsync();
await using (var command = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')", admin))
await using (var row = await command.ExecuteReaderAsync())
    if (!await row.ReadAsync() || row.GetString(0) != id || row.GetString(1) != "127.0.0.1" || row.GetInt32(2) != 15565 || row.GetString(3) != "op104_case_qa" || row.GetString(4).Replace('\\', '/') != dataDir) throw new Exception("Refusing non-disposable target");

async Task Exec(string sql) { await using var command = new NpgsqlCommand(sql, admin); await command.ExecuteNonQueryAsync(); }
async Task<long> Count(string sql) { await using var command = new NpgsqlCommand(sql, admin); return (long)(await command.ExecuteScalarAsync())!; }
void Check(bool condition, string message) { if (!condition) throw new Exception(message); Console.WriteLine("PASS " + message); }

// Minimal synthetic table, preserving source-compatible case-sensitive varchar PK.
await Exec("""
CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblopbasis (
 opno varchar(20) PRIMARY KEY,opname varchar(200) NOT NULL,optype varchar(20),opclass numeric(1,0) NOT NULL,
 opshortname varchar(200),oporder numeric(6,0),description varchar(255),psno varchar(50),materialoption numeric(1,0),
 multioperatormode numeric(1,0),printoutonruncard numeric(1,0),spcinspabnormalholdlot numeric(1,0),
 stdunitruntime numeric(6,2) NOT NULL,countopunitqty numeric(6,0) NOT NULL,stdqueuetime numeric(6,2) NOT NULL,
 issuestate numeric(1,0) NOT NULL,datastamp numeric(11,0),creator varchar(10),createdate timestamp,reviser varchar(10),revisedate timestamp,osoption numeric(1,0));
INSERT INTO "YMES".tblopbasis(opno,opname,optype,opclass,stdunitruntime,countopunitqty,stdqueuetime,issuestate,datastamp)
VALUES ('QA-APP','UPPER','T',0,0,1,0,0,5),('qa-app','lower','T',0,0,1,0,0,5),
       ('QA-RET','UPPER','T',0,0,1,0,2,5),('qa-ret','lower','T',0,0,1,0,2,5),
       ('QA-DEL','UPPER','T',0,0,1,0,0,5),('qa-del','lower','T',0,0,1,0,0,5),
       ('QA-SAFE','single','T',0,0,1,0,0,5),(' QA-PAD ','legacy','T',0,0,1,0,2,5),
       ('QA-REF','referenced','T',0,0,1,0,0,5),('QA-ONE','delete','T',0,0,1,0,0,5),(' qa-edit ','legacy edit','T',0,0,1,0,0,5),
       ('QA-CONC','concurrent','T',0,0,1,0,0,5),('QA-SUP','suppressed','T',0,0,1,0,0,5),('QA-PHANTOM','target','T',0,0,1,0,0,5);
CREATE TABLE "YMES".tbloptype(optype varchar(20) PRIMARY KEY);
INSERT INTO "YMES".tbloptype VALUES ('T');
CREATE TABLE "YMES".tblsysflownodebasis(opno varchar(20));
CREATE TABLE "YMES".tbleqplocatordetail(opno varchar(20));
CREATE TABLE "YMES".tblprdrecipedetail(opno varchar(20));
CREATE TABLE "YMES".tblprdesopbasis(opno varchar(20));
CREATE TABLE "YMES".tblopgroupdetail(opno varchar(20));
CREATE TABLE "YMES".tblprsopapsdetail(opno varchar(20));
CREATE TABLE "YMES".tblprdprsopapsbasedetail(opno varchar(20));
CREATE TABLE "YMES".tblprdprsopapssetupdetail(opno varchar(20));
INSERT INTO "YMES".tblopgroupdetail VALUES (' qa-ref ');
CREATE TABLE "YMES".rollbackprobe(value integer NOT NULL);
INSERT INTO "YMES".rollbackprobe VALUES (0);
CREATE FUNCTION "YMES".test_suppress_update() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF OLD.opno='QA-SUP' THEN UPDATE "YMES".rollbackprobe SET value=1; RETURN NULL; END IF;
 IF OLD.opno='QA-PHANTOM' THEN PERFORM pg_advisory_xact_lock(95210002); END IF;
 RETURN NEW;
END $$;
CREATE TRIGGER test_suppress_update BEFORE UPDATE ON "YMES".tblopbasis FOR EACH ROW EXECUTE FUNCTION "YMES".test_suppress_update();
""");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE lower(opno)='qa-app'") == 2, "two distinct source-compatible keys exist");
var worker = new NpgsqlConnectionStringBuilder(cb.ConnectionString) { ApplicationName = "op104-case-worker" };
await using var ds = NpgsqlDataSource.Create(worker.ConnectionString);
var repository = new PostgresOperationRepository(ds);
var single = repository.Approve("QA-SAFE", 5, "QA");
Check(single.IssueState == 2 && await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno='QA-SAFE' AND issuestate=2 AND datastamp=6") == 1, "normal single-row approval succeeds");
void Conflict(Action action, string description)
{
    try { action(); throw new Exception("unexpected success: " + description); }
    catch (MasterDataRuleException e) when (e.StatusCode == 409) { Console.WriteLine("PASS " + description); }
}
Conflict(() => repository.Get("QA-APP"), "ambiguous GET refuses arbitrary row");
Conflict(() => repository.Approve("QA-APP", 5, "QA"), "ambiguous approval fails closed");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE lower(opno)='qa-app' AND issuestate=0 AND datastamp=5") == 2, "failed approval leaves both rows unchanged");
OperationWriteRequest Request(string no, string name) => new() { OperationNo=no, OperationName=name, OperationType="T", ProductionSegmentNo="PS", CountOperationUnitQty=1, DataStamp=5 };
Conflict(() => repository.Update("QA-APP", Request("QA-APP", "changed"), "QA"), "ambiguous update fails closed");
Conflict(() => repository.Create(Request("QA-APP", "duplicate"), "QA"), "create rejects existing folded namespace");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE lower(opno)='qa-app' AND opname IN ('UPPER','lower') AND datastamp=5") == 2, "failed update/create preserve both rows");
Conflict(() => repository.DeleteOrRetire("QA-RET", 2, 5, "QA"), "ambiguous retire fails closed");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE lower(opno)='qa-ret' AND issuestate=2 AND datastamp=5") == 2, "failed retire leaves both rows unchanged");
Conflict(() => repository.DeleteOrRetire("QA-DEL", 0, 5, "QA"), "ambiguous physical delete fails closed");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE lower(opno)='qa-del' AND issuestate=0 AND datastamp=5") == 2, "failed physical delete leaves both rows unchanged");
Check(repository.Get("qa-pad").OperationNo == " QA-PAD ", "unique padded legacy key is returned exactly");
var edited = repository.Update("QA-EDIT", Request("QA-EDIT", "updated"), "QA");
Check(edited.OperationNo == " qa-edit " && await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno COLLATE \"C\"=' qa-edit ' AND opname='updated' AND datastamp=6") == 1, "unique lowercase padded update preserves raw key");
var created = repository.Create(Request("QA-NEW", "new"), "QA");
Check(created.OperationNo == "QA-NEW" && await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno='QA-NEW'") == 1, "unique operation create succeeds");
repository.DeleteOrRetire("qa-pad", 2, 5, "QA");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno COLLATE \"C\"=' QA-PAD ' AND issuestate=-1 AND datastamp=6") == 1, "unique padded legacy retire updates the raw key");
Conflict(() => repository.DeleteOrRetire("QA-REF", 0, 5, "QA"), "padded operation group reference still blocks deletion");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno='QA-REF'") == 1, "referenced row preserved");
repository.DeleteOrRetire("QA-ONE", 0, 5, "QA");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno='QA-ONE'") == 0, "unreferenced single row deleted");
Conflict(() => repository.Approve("QA-SAFE", 5, "QA"), "stale stamp approval rejected");
Conflict(() => repository.Approve("QA-SUP", 5, "QA"), "zero affected row approval rejected");
Check(await Count("SELECT count(*) FROM \"YMES\".rollbackprobe WHERE value=0") == 1 && await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno='QA-SUP' AND issuestate=0 AND datastamp=5") == 1, "zero-row failure rolls back trigger side effect");

// Hold a group-writer-style parent SHARE lock so two stale approvals genuinely wait.
await using var holder = new NpgsqlConnection(cb.ConnectionString);
await holder.OpenAsync();
await using var holdTx = await holder.BeginTransactionAsync();
await using (var hold = new NpgsqlCommand("SELECT opno FROM \"YMES\".tblopbasis WHERE opno='QA-CONC' FOR SHARE", holder, holdTx)) await hold.ExecuteScalarAsync();
int Attempt() { try { repository.Approve("QA-CONC", 5, "QA"); return 200; } catch (MasterDataRuleException e) { return e.StatusCode; } }
var first = Task.Run(Attempt); var second = Task.Run(Attempt);
bool bothWaiting = false;
for (var i = 0; i < 100 && !bothWaiting; i++)
{
    bothWaiting = await Count("SELECT count(*) FROM pg_stat_activity WHERE application_name='op104-case-worker' AND wait_event_type='Lock'") >= 2;
    if (!bothWaiting) await Task.Delay(100);
}
Check(bothWaiting, "two approvals wait for existing parent SHARE lock");
await holdTx.CommitAsync();
var outcomes = await Task.WhenAll(first, second);
Check(outcomes.Order().SequenceEqual(new[] { 200, 409 }), "one concurrent approval succeeds and stale second fails");
Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno='QA-CONC' AND issuestate=2 AND datastamp=6") == 1, "concurrent approval increments exactly once");
// Synthetic trigger pauses *after* the candidate resolved the raw key. A direct,
// non-cooperating writer can add a folded alias; exact update must not touch it.
await using var latch = new NpgsqlConnection(cb.ConnectionString);
await latch.OpenAsync();
await using (var lockCommand = new NpgsqlCommand("SELECT pg_advisory_lock(95210002)", latch)) await lockCommand.ExecuteNonQueryAsync();
try
{
    var pending = Task.Run(() => repository.Approve("QA-PHANTOM", 5, "QA"));
    bool paused = false;
    for (var i = 0; i < 100 && !paused; i++)
    {
        paused = await Count("SELECT count(*) FROM pg_stat_activity WHERE application_name='op104-case-worker' AND wait_event_type='Lock' AND wait_event='advisory'") == 1;
        if (!paused) await Task.Delay(100);
    }
    Check(paused, "approval paused after target row lock before update");
    await Exec("INSERT INTO \"YMES\".tblopbasis(opno,opname,optype,opclass,stdunitruntime,countopunitqty,stdqueuetime,issuestate,datastamp) VALUES('qa-phantom','alias','T',0,0,1,0,0,5)");
    await using (var unlock = new NpgsqlCommand("SELECT pg_advisory_unlock(95210002)", latch)) await unlock.ExecuteNonQueryAsync();
    var phantomResult = await pending;
    Check(phantomResult.OperationNo == "QA-PHANTOM" && await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno COLLATE \"C\"='QA-PHANTOM' AND issuestate=2 AND datastamp=6") == 1, "approval updates original raw key");
    Check(await Count("SELECT count(*) FROM \"YMES\".tblopbasis WHERE opno COLLATE \"C\"='qa-phantom' AND issuestate=0 AND datastamp=5") == 1, "concurrently inserted alias is untouched");
    Conflict(() => repository.Get("QA-PHANTOM"), "subsequent ambiguous lookup fails closed");
}
finally { await using var unlockAll = new NpgsqlCommand("SELECT pg_advisory_unlock_all()", latch); await unlockAll.ExecuteNonQueryAsync(); }
Console.WriteLine("Only isolated synthetic repository and defined lock schedules tested; no production rows or HTTP.");

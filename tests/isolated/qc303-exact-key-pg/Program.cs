using System.Security.Cryptography;
using Npgsql;
using YMes.Api.Quality;

const string qa = @"D:\YMes\.tools\qc303-key-pgqa";
var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
#if QC303_BASELINE
var baseline = true;
var source = Path.Combine(root, "tests", "isolated", "qc303-exact-key-pg", "Qc303Repository.baseline.cs.txt");
string[] expectedSource = ["18dfdecd92934729cf2ae06872c8c7f49978ec94af5b667fa0b40029c015a5de"];
#else
var baseline = false;
var source = Path.Combine(root, "src", "YMes.Api", "Quality", "Qc303Repository.cs");
string[] expectedSource = ["124988bbee559be8f2d9983032a3adc8ea15ed160c332485925856856a14c15f", "4850d7e922da415f42265c73d8ef6ff87ae35c75d74a0b4f9d0c0f0d8cee8b33"];
#endif
if (!expectedSource.Contains(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(source))), StringComparer.OrdinalIgnoreCase)) throw new Exception("source SHA mismatch");
#if !QC303_BASELINE
if (args.SequenceEqual(["--offline-contract"]))
{
    using var unusedSource = NpgsqlDataSource.Create("Host=127.0.0.1;Port=1;Database=synthetic;Username=synthetic;Pooling=false");
    var repo = new Qc303Repository(unusedSource);
    var tests = new (string Label, Action Run)[] {
        ("update state missing", () => repo.Update("Q", new() { DataStamp=0 }, "QA")),
        ("update stamp missing", () => repo.Update("Q", new() { IssueState=0 }, "QA")),
        ("delete state missing", () => repo.Delete("Q", new() { DataStamp=0 }, "QA")),
        ("delete stamp missing", () => repo.Delete("Q", new() { IssueState=0 }, "QA")),
        ("approve stamp missing", () => repo.Approve("Q", new(), "QA")),
        ("disapprove state missing", () => repo.Disapprove("Q", new() { DataStamp=0 }, "QA")),
        ("disapprove stamp missing", () => repo.Disapprove("Q", new() { IssueState=2 }, "QA"))
    };
    foreach (var (label, run) in tests)
    {
        try { run(); throw new Exception("expected guard: " + label); }
        catch (Qc303RuleException e) when (e.StatusCode == 400) { Console.WriteLine("PASS offline " + label); }
    }
    Console.WriteLine("PASS 7 repository guards before any database connection");
    return;
}
#endif
if (!args.SequenceEqual([baseline ? "--baseline" : "--candidate"])) throw new Exception("compiled mode and requested mode disagree");
var expectedId = File.ReadAllText(Path.Combine(qa, "cluster-id.txt")).Trim();
if (!ulong.TryParse(expectedId, out _) || expectedId == "7483802566828922547") throw new Exception("invalid synthetic cluster identity");
var pass = File.ReadAllText(Path.Combine(qa, "pgpass")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15588" || pass[2] != "*" || pass[3] != "postgres") throw new Exception("wrong test credential target");
var cs = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = 15588, Database = "qc303_key_qa", Username = "postgres", Password = pass[4], Pooling = false, Timeout = 3 };
await using var ds = NpgsqlDataSource.Create(cs.ConnectionString);
await using var db = await ds.OpenConnectionAsync();
await using (var id = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port(),current_setting('transaction_read_only')", db))
await using (var r = await id.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0) != expectedId || r.GetString(1) != "D:/YMes/.tools/qc303-key-pgqa/data" || r.GetString(2) != "qc303_key_qa" || r.GetString(3) != "127.0.0.1" || r.GetInt32(4) != 15588 || r.GetString(5) != "off") throw new Exception("synthetic database identity mismatch");
void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); Console.WriteLine("PASS " + label); }
void Sql(string sql) { using var c = new NpgsqlCommand(sql, db); c.ExecuteNonQuery(); }
string Scalar(string sql) { using var c = new NpgsqlCommand(sql, db); return Convert.ToString(c.ExecuteScalar()) ?? ""; }
void ExpectRule(int code, Action action, string label) { try { action(); throw new Exception("expected failure: " + label); } catch (Qc303RuleException e) when (e.StatusCode == code) { Check(true, label); } }
if (baseline)
{
    Sql("""
        CREATE SCHEMA "YMES";
        CREATE TABLE "YMES".tblqcitemforvariables(qcitemno varchar(25) PRIMARY KEY,qcitemname text NOT NULL,charttype numeric,speclinetype numeric,componentcollect numeric,unit text,lotisvalid numeric);
        CREATE TABLE "YMES".tblqcitemfactor(qcitemno varchar(25),factorno varchar(30),factoronline text,factorspec text);
        CREATE TABLE "YMES".tblqcspecbasis(qcitemno varchar(25) NOT NULL,qcspecserialno varchar(35) PRIMARY KEY,issuestate numeric(1,0) NOT NULL DEFAULT 0,datastamp numeric(11,0) DEFAULT 0,description varchar(255),creator varchar(10),createdate timestamp,reviser varchar(10),revisedate timestamp,factorvalues jsonb NOT NULL DEFAULT '{}'::jsonb,UNIQUE(qcitemno,factorvalues));
        CREATE TABLE "YMES".tblqcspecdetail(spcid numeric(2,0) NOT NULL DEFAULT 0,us numeric(12,4),ls numeric(12,4),cs numeric(12,4),qcspecserialno varchar(35) NOT NULL,ucl varchar(15),cl varchar(15),lcl varchar(15),memo varchar(255),PRIMARY KEY(qcspecserialno,spcid));
        INSERT INTO "YMES".tblqcitemforvariables VALUES ('QA-A','Synthetic A',-1,0,0,'',0),('QA-B','Synthetic B',-1,0,0,'',0),('QA-C','Synthetic C',-1,0,0,'',0),('QA-D','Synthetic D',-1,0,0,'',0);
        INSERT INTO "YMES".tblqcspecbasis(qcitemno,qcspecserialno,issuestate,datastamp) VALUES ('QA-A','Q',0,0),('QA-B',' Q ',0,0),('QA-C','QA-CASE',0,0),('QA-D','qa-case',0,0);
        INSERT INTO "YMES".tblqcspecdetail(spcid,qcspecserialno,us,ls,memo) VALUES (0,'Q',10,1,'plain'),(0,' Q ',20,2,'spaced'),(0,'QA-CASE',30,3,'upper'),(0,'qa-case',40,4,'lower');
        """);
    var repo = new Qc303Repository(ds);
    var detail = repo.Details(" Q ");
    Check(detail.Single().Memo == "plain", "baseline trims requested spaced key and reads a different parent detail");
    Check(Scalar("SELECT count(*) FROM \"YMES\".tblqcspecbasis") == "4", "baseline only reads synthetic parents");
    return;
}
Check(Scalar("SELECT count(*) FROM \"YMES\".tblqcspecbasis") == "4", "fresh baseline fixture required");
var candidate = new Qc303Repository(ds);
Check(candidate.Details(" Q ").Single().Memo == "spaced", "spaced original key reaches own detail");
Check(candidate.Details("Q").Single().Memo == "plain", "plain original key reaches own detail");
Check(candidate.Details("QA-CASE").Single().Memo == "upper", "upper case key reaches own detail");
Check(candidate.Details("qa-case").Single().Memo == "lower", "lower case key reaches own detail");
ExpectRule(404, () => candidate.Details("Qa-CaSe"), "nonexistent mixed case rejects");
ExpectRule(400, () => candidate.Details("  "), "blank key rejects");
var req = new Qc303SpecWriteRequest { QcItemNo = "QA-B", IssueState = 0, DataStamp = 0, Description = "changed", Details = [new() { SpcId = 0, Us = "22", Ls = "2", Memo = "updated" }] };
var updated = candidate.Update(" Q ", req, "QA");
Check(updated.QcSpecSerialNo == " Q " && updated.DataStamp == 1, "update returned DTO retains exact spaced serial");
Check(candidate.Details(" Q ").Single().Memo == "updated" && candidate.Details("Q").Single().Memo == "plain", "update only changes precise parent detail");
ExpectRule(409, () => candidate.Update(" Q ", req, "QA"), "stale stamp rejects");
Check(candidate.Details(" Q ").Single().Memo == "updated", "stale failure preserves detail");
ExpectRule(404, () => candidate.Details("q"), "single different-case alias is not accepted");
Sql("""
    CREATE FUNCTION "YMES".qa_reject_detail() RETURNS trigger LANGUAGE plpgsql AS $$
    BEGIN IF NEW.memo = 'force-fail' THEN RAISE EXCEPTION 'synthetic child failure'; END IF; RETURN NEW; END $$;
    CREATE TRIGGER qa_reject_detail BEFORE INSERT ON "YMES".tblqcspecdetail FOR EACH ROW EXECUTE FUNCTION "YMES".qa_reject_detail();
    """);
var failReq = new Qc303SpecWriteRequest { QcItemNo="QA-A", IssueState=0, DataStamp=0, Description="should rollback", Details=[new() { SpcId=0, Us="10", Ls="1", Memo="force-fail" }] };
try { candidate.Update("Q", failReq, "QA"); throw new Exception("expected synthetic detail failure"); }
catch (PostgresException e) when (e.SqlState == "P0001") { Check(true, "synthetic failure after parent update"); }
Check(candidate.Details("Q").Single().Memo == "plain" && Scalar("SELECT datastamp FROM \"YMES\".tblqcspecbasis WHERE qcspecserialno='Q'") == "0", "child failure rolls back parent and old child");
// Simulate a readback failure after parent/child writes. The synthetic trigger
// removes the referenced item in the same transaction; DTO construction must
// fail before commit, restoring the item, parent and old detail together.
Sql("""
    INSERT INTO "YMES".tblqcitemforvariables VALUES ('QA-E','Synthetic E',-1,0,0,'',0);
    CREATE FUNCTION "YMES".qa_break_readback() RETURNS trigger LANGUAGE plpgsql AS $$
    BEGIN
        IF NEW.memo = 'force-read-fail' THEN
            DELETE FROM "YMES".tblqcitemforvariables WHERE qcitemno =
              (SELECT qcitemno FROM "YMES".tblqcspecbasis WHERE qcspecserialno = NEW.qcspecserialno);
        END IF;
        RETURN NEW;
    END $$;
    CREATE TRIGGER qa_break_readback AFTER INSERT ON "YMES".tblqcspecdetail FOR EACH ROW EXECUTE FUNCTION "YMES".qa_break_readback();
    """);
var readFailUpdate = new Qc303SpecWriteRequest { QcItemNo="QA-A", IssueState=0, DataStamp=0, Description="readback failure", Details=[new() { SpcId=0, Us="10", Ls="1", Memo="force-read-fail" }] };
ExpectRule(404, () => candidate.Update("Q", readFailUpdate, "QA"), "update readback failure before commit");
Check(Scalar("SELECT count(*) FROM \"YMES\".tblqcitemforvariables WHERE qcitemno='QA-A'") == "1" && Scalar("SELECT datastamp FROM \"YMES\".tblqcspecbasis WHERE qcspecserialno='Q'") == "0" && candidate.Details("Q").Single().Memo == "plain", "update readback failure rolls back item, parent and detail");
var readFailCreate = new Qc303SpecWriteRequest { QcItemNo="QA-E", Details=[new() { SpcId=0, Us="10", Ls="1", Memo="force-read-fail" }] };
ExpectRule(404, () => candidate.Create(readFailCreate, "QA"), "create readback failure before commit");
Check(Scalar("SELECT count(*) FROM \"YMES\".tblqcitemforvariables WHERE qcitemno='QA-E'") == "1" && Scalar("SELECT count(*) FROM \"YMES\".tblqcspecbasis WHERE qcitemno='QA-E'") == "0", "create readback failure restores item and leaves no parent");
var upperReq = new Qc303SpecWriteRequest { QcItemNo="QA-C", IssueState=0, DataStamp=0, Description="upper only", Details=[new() { SpcId=0, Us="30", Ls="3", Memo="upper-updated" }] };
Check(candidate.Update("QA-CASE", upperReq, "QA").QcSpecSerialNo == "QA-CASE" && candidate.Details("qa-case").Single().Memo == "lower", "update upper alias preserves lower parent and child");
var deleted = candidate.Delete("qa-case", new() { IssueState = 0, DataStamp = 0 }, "QA");
Check(deleted.QcSpecSerialNo == "qa-case" && candidate.Details("QA-CASE").Single().Memo == "upper-updated", "delete exact lower key retains upper parent and child");
ExpectRule(404, () => candidate.Details("qa-case"), "deleted exact key is absent");
var approved = candidate.Approve("QA-CASE", new() { DataStamp = 1 }, "QA");
Check(approved.QcSpecSerialNo == "QA-CASE" && approved.IssueState == 2, "approve exact key without workflow");
Sql("CREATE TABLE \"YMES\".tblissuejobbasis(test int)");
ExpectRule(503, () => candidate.Disapprove("QA-CASE", new() { IssueState = 2, DataStamp = 2 }, "QA"), "existing workflow refuses disapprove");
Check(Scalar("SELECT issuestate FROM \"YMES\".tblqcspecbasis WHERE qcspecserialno='QA-CASE'") == "2", "workflow failure leaves state unchanged");
Console.WriteLine("PASS synthetic QC303 exact-key candidate");

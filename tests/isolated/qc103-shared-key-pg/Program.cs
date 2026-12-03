using System.Security.Cryptography;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using YMes.Api.Quality;

const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\qc103-shared-key-qa";
const string source = @"D:\YMes\.tools\rt310-20261130\src\YMes.Api\Quality\QcSamplingPlanReference.cs";
const string sha = "8e075d8a78045c9bc3e5adfae6f65055e17fa354a344dbd248ffa1cae9d65631";
#if QC201_BASELINE
const bool compiledBaseline = true;
const string relations = @"D:\YMes\.tools\rt310-20261130\tests\isolated\qc103-shared-key-pg\Qc201Repository.Relations.baseline.cs.txt";
#else
const bool compiledBaseline = false;
const string relations = @"D:\YMes\.tools\rt310-20261130\src\YMes.Api\Quality\Qc201Repository.Relations.cs";
#endif
var candidate = args.SequenceEqual(["--candidate"]);
if (!candidate && args.Length != 0) throw new Exception("invalid mode");
if (candidate == compiledBaseline) throw new Exception("compiled source and requested test mode disagree");
if (!string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(source))), sha, StringComparison.OrdinalIgnoreCase)) throw new Exception("helper source differs; refusing test");
var relationsSha = candidate ? "4bd126cfc2ea5abea1032169b75d3500ac12744fc777f9adfff6c98ecb4ee53e" : "177a2f485beaa5a9dc87244f83eb2be7ba200242d18b26acc1ab34eb28b6921a";
if (!string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(relations))), relationsSha, StringComparison.OrdinalIgnoreCase)) throw new Exception("QC201 source differs; refusing test");
var expected = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(expected, out _) || expected == "7483802566828922547") throw new Exception("unexpected cluster ID");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != "15586" || pass[3] != "postgres") throw new Exception("unexpected QA pass target");
var cs = new NpgsqlConnectionStringBuilder { Host="127.0.0.1", Port=15586, Database="qc103_shared_qa", Username="postgres", Password=pass[4], Pooling=false, Timeout=3 };
await using var ds = NpgsqlDataSource.Create(cs.ConnectionString);
await using var connection = await ds.OpenConnectionAsync();
await using (var id = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()", connection))
await using (var r = await id.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0)!=expected || r.GetString(1)!="D:/YMes/.tools/pg14-local-qa-20261202/qc103-shared-key-qa/data" || r.GetString(2)!="qc103_shared_qa" || r.GetString(3)!="127.0.0.1" || r.GetInt32(4)!=15586) throw new Exception("QA identity mismatch");
await using (var setup = new NpgsqlCommand("""
    CREATE SCHEMA "YMES";
    CREATE TABLE "YMES".tblqcsamplingplan(planno varchar(25) PRIMARY KEY,plantype numeric NOT NULL,issuestate numeric NOT NULL);
    CREATE TABLE "YMES".tblqcsamplingparameter(planno varchar(25) NOT NULL,parameterno varchar(20) NOT NULL,parametervalue varchar(255),PRIMARY KEY(planno,parameterno));
    CREATE TABLE "YMES".tblqcitemforvariables(qcitemno varchar(25));
    CREATE TABLE "YMES".tblqcitemforattributes(qcitemno varchar(25) PRIMARY KEY,qcitemname text,lotisvalid numeric,componentcollect numeric,planno varchar(25),ruleno text,formname text,description text,limitlotnum numeric,issamplesizeinteger numeric,qcclass text,mclassno text,issuestate numeric,datastamp numeric,creator text,createdate timestamp,reviser text,revisedate timestamp,executionfile text);
    CREATE TABLE "YMES".tblqcitemparameter(qcitemno varchar(25),parameterno varchar(20),parametervalue varchar(255));
    CREATE TABLE "YMES".tblqcitemfactor(qcitemno varchar(25));
    CREATE TABLE "YMES".tblqcitemreasonmap(qcitemno varchar(25));
    CREATE TABLE "YMES".tblqcsampleplanchange(qcitemno varchar(25));
    CREATE TABLE "YMES".tblopqcitem(qcitemno varchar(25));
    INSERT INTO "YMES".tblqcsamplingplan VALUES ('PLAN',0,2),(' PLAN ',0,0),('CASE',0,2),('case',0,2),('LEGACY',0,2);
    INSERT INTO "YMES".tblqcsamplingparameter VALUES ('PLAN','SampleQty','1'),(' PLAN ','SampleQty','2'),('legacy','SampleQty','3');
    INSERT INTO "YMES".tblqcitemforattributes(qcitemno,qcitemname,componentcollect,planno,issuestate,datastamp) VALUES ('QA-ITEM','Synthetic',0,' PLAN ',0,0),('QA-CASE','Synthetic',0,'CASE',0,0),('QA-LEGACY','Synthetic',0,'LEGACY',0,0),('QA-ALIAS','Synthetic',0,'legacy',0,0);
    INSERT INTO "YMES".tblqcitemparameter VALUES ('QA-ITEM','SampleQty','before'),('QA-CASE','SampleQty','before'),('QA-LEGACY','SampleQty','before'),('QA-ALIAS','SampleQty','before');
    """, connection)) await setup.ExecuteNonQueryAsync();
static void Check(bool ok, string message) { if (!ok) throw new Exception("FAIL " + message); Console.WriteLine("PASS " + message); }
static Exception Rule(int status, string message) => new Qc201RuleException(status, message);
using (var tx = connection.BeginTransaction())
{
    var picked = QcSamplingPlanReference.ReadGeneral(connection, tx, " PLAN ", 0, 2, Rule);
    Check(picked.PlanNo == "PLAN" && picked.Parameters.Single().ParameterValue == "1", "baseline helper redirects spaced identity to distinct approved parent");
    tx.Rollback();
}
using (var tx = connection.BeginTransaction())
{
    try { _=QcSamplingPlanReference.ReadGeneral(connection, tx, "CASE", 0, 2, Rule); throw new Exception("FAIL duplicate parent should reject"); }
    catch (Qc201RuleException e) when (e.StatusCode == 409) { Console.WriteLine("PASS case-colliding parents rejected"); }
    tx.Rollback();
}
using (var tx = connection.BeginTransaction())
{
    var legacy = QcSamplingPlanReference.ReadGeneral(connection, tx, "LEGACY", 0, 2, Rule, preservePlanNo:true);
    Check(legacy.Parameters.Single().ParameterValue == "3", "single legacy parent retains case-different child"); tx.Rollback();
}
var repo = new Qc201Repository(ds, new ConfigurationBuilder().Build(), NullLogger<Qc201Repository>.Instance);
var before = repo.GetParameters("QA-ITEM");
var request = new Qc201RowsRequest<Qc201ParameterRow> { IssueState=before.IssueState, DataStamp=before.DataStamp, Version=before.Version, Rows=[new() { ParameterNo="SampleQty", ParameterValue="after" }] };
if (!candidate)
{
    var after = repo.SaveParameters("QA-ITEM", request, "QA");
    Check(after.Items.Single().ParameterValue == "after" && after.DataStamp == 1, "baseline real QC201 caller commits despite referenced spaced parent being unapproved");
    Console.WriteLine("BASELINE REPRODUCED using synthetic data only");
}
else
{
    try { _=repo.SaveParameters("QA-ITEM", request, "QA"); throw new Exception("FAIL unapproved precise parent should reject"); }
    catch (Qc201RuleException e) when (e.StatusCode == 422) { Console.WriteLine("PASS exact spaced unapproved parent rejected"); }
    var unchanged = repo.GetParameters("QA-ITEM");
    Check(unchanged.DataStamp == 0 && unchanged.Items.Single().ParameterValue == "before", "rejected transaction preserves data and stamp");
    using (var tx = connection.BeginTransaction())
    {
        using var update = new NpgsqlCommand("UPDATE \"YMES\".tblqcsamplingplan SET issuestate=2 WHERE planno=' PLAN '", connection, tx);
        Check(update.ExecuteNonQuery() == 1, "approve only synthetic spaced plan"); tx.Commit();
    }
    using (var tx = connection.BeginTransaction())
    {
        var exact = QcSamplingPlanReference.ReadGeneral(connection, tx, " PLAN ", 0, 2, Rule, preservePlanNo:true);
        Check(exact.PlanNo == " PLAN " && exact.Parameters.Single().ParameterValue == "2", "exact parent returns spaced child"); tx.Rollback();
    }
    var updated = repo.SaveParameters("QA-ITEM", request, "QA");
    Check(updated.DataStamp == 1 && updated.Items.Single().ParameterValue == "after", "approved exact spaced parent permits intended QC201 update");
    var caseBefore = repo.GetParameters("QA-CASE");
    var caseRequest = new Qc201RowsRequest<Qc201ParameterRow> { IssueState=caseBefore.IssueState,DataStamp=caseBefore.DataStamp,Version=caseBefore.Version,Rows=[new(){ParameterNo="SampleQty",ParameterValue="after"}] };
    try { _=repo.SaveParameters("QA-CASE", caseRequest, "QA"); throw new Exception("FAIL ambiguous parent should reject"); }
    catch (Qc201RuleException e) when (e.StatusCode == 409) { Console.WriteLine("PASS real QC201 caller rejects case-colliding parents"); }
    var caseAfter=repo.GetParameters("QA-CASE");
    Check(caseAfter.DataStamp == 0 && caseAfter.Items.Single().ParameterValue == "before", "ambiguous parent leaves child and stamp unchanged");
    var legacyBefore=repo.GetParameters("QA-LEGACY");
    var legacyRequest=new Qc201RowsRequest<Qc201ParameterRow>{IssueState=legacyBefore.IssueState,DataStamp=legacyBefore.DataStamp,Version=legacyBefore.Version,Rows=[new(){ParameterNo="SampleQty",ParameterValue="after"}]};
    var legacyAfter=repo.SaveParameters("QA-LEGACY",legacyRequest,"QA");
    Check(legacyAfter.DataStamp == 1 && legacyAfter.Items.Single().ParameterValue == "after", "real QC201 accepts exact parent with legacy differently-cased child");
    var aliasBefore=repo.GetParameters("QA-ALIAS");
    var aliasRequest=new Qc201RowsRequest<Qc201ParameterRow>{IssueState=aliasBefore.IssueState,DataStamp=aliasBefore.DataStamp,Version=aliasBefore.Version,Rows=[new(){ParameterNo="SampleQty",ParameterValue="after"}]};
    try { _=repo.SaveParameters("QA-ALIAS",aliasRequest,"QA"); throw new Exception("FAIL mismatched persisted parent key should reject"); }
    catch (Qc201RuleException e) when (e.StatusCode == 422) { Console.WriteLine("PASS non-exact persisted parent reference rejected"); }
    var aliasAfter=repo.GetParameters("QA-ALIAS");
    Check(aliasAfter.DataStamp == 0 && aliasAfter.Items.Single().ParameterValue == "before", "non-exact reference preserves child and stamp");
    Console.WriteLine("CANDIDATE VERIFIED using synthetic data only");
}

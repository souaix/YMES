using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using YMes.Api.Quality;

const string run = @"D:\YMes\.tools\pg14-local-qa-20261202\qc112-numeric-qa";
const string expectedData = "D:/YMes/.tools/pg14-local-qa-20261202/qc112-numeric-qa/data";
const int port = 15586;
const string database = "qc112_numeric_qa";
var id = File.ReadAllText(Path.Combine(run, "cluster-id.txt")).Trim();
if (!ulong.TryParse(id, out _) || id == "7483802566828922547") throw new Exception("Unsafe cluster identity");
var pass = File.ReadAllText(Path.Combine(run, "pgpass.txt")).Trim().Split(':', 5);
if (pass.Length != 5 || pass[0] != "127.0.0.1" || pass[1] != port.ToString() || pass[3] != "postgres") throw new Exception("Unexpected credentials target");
var cs = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = port, Database = database, Username = "postgres", Password = pass[4], Pooling = false, Timeout = 3 };
await using var admin = new NpgsqlConnection(cs.ConnectionString);
await admin.OpenAsync();
await using (var check = new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()", admin))
await using (var r = await check.ExecuteReaderAsync())
    if (!await r.ReadAsync() || r.GetString(0) != id || r.GetString(1) != expectedData || r.GetString(2) != database || r.GetString(3) != "127.0.0.1" || r.GetInt32(4) != port) throw new Exception("Cluster identity mismatch");
async Task Exec(string sql) { await using var c = new NpgsqlCommand(sql, admin); await c.ExecuteNonQueryAsync(); }
await Exec("""
CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblprdproductbasis(productno varchar(50), productversion varchar(5), productname varchar(300), issuestate numeric(1,0), curversion numeric(1,0));
CREATE TABLE "YMES".tblqcreasonbasis(reasonno varchar(20), issuestate numeric(1,0));
CREATE TABLE "YMES".tblqcreasonprdsopfile(reasonno varchar(20), productno varchar(50), sopfilename varchar(100), sopfilepath varchar(2000), PRIMARY KEY(reasonno, productno));
INSERT INTO "YMES".tblqcreasonbasis VALUES('R',2),('DRAFT',1);
INSERT INTO "YMES".tblprdproductbasis VALUES
 ('QA-CURRENT','A','Current',2,1),('QA-OLD','A','Old',2,0),('QA-NULL','A','Null',2,NULL),
 ('QA-ODD','A','Odd',2,9),('QA-DRAFT','A','Draft',1,1),('QA-LITERAL%_','A','Literal',2,1);
""");
await using var ds = NpgsqlDataSource.Create(cs.ConnectionString);
var storage = new FakeStorage();
var repo = new Qc112Repository(ds, storage, NullLogger<Qc112Repository>.Instance);
var n = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception("FAIL: " + label); n++; Console.WriteLine("PASS " + label); }
var all = repo.FindApprovedCurrentProducts("*");
Check(all.Count == 2 && all.Any(x => x.ProductNo == "QA-CURRENT") && all.Any(x => x.ProductNo == "QA-LITERAL%_"), "only state 2 and numeric 1");
Check(all.All(x => x.CurrentVersion && x.IssueState == 2), "numeric current mapped to bool true");
Check(repo.FindApprovedCurrentProducts("%_").Single().ProductNo == "QA-LITERAL%_", "search is literal");
Check(repo.FindApprovedCurrentProducts("qa-current").Single().ProductName == "Current", "ASCII case insensitive");
try { repo.FindApprovedCurrentProducts(" "); throw new Exception("blank search accepted"); } catch (Qc112RuleException ex) { Check(ex.StatusCode == 400, "blank search rejected"); }
try { repo.FindApprovedCurrentProducts(new string('a',51)); throw new Exception("long search accepted"); } catch (Qc112RuleException ex) { Check(ex.StatusCode == 400, "long search rejected"); }
async Task Add(string reason, string product) { using var input = new MemoryStream([1,2,3]); var file = new FormFile(input, 0, 3, "file", "qa.txt"); await repo.AddFileAsync(reason, product, "qa.txt", file, CancellationToken.None); }
await Add("R", "QA-CURRENT");
Check(storage.Saved == 1 && repo.GetFiles("R").Single().ProductNo == "QA-CURRENT", "eligible attachment binding succeeds using fake storage");
foreach (var product in new[] { "QA-OLD", "QA-NULL", "QA-ODD", "QA-DRAFT", "QA-MISSING" }) {
    try { await Add("R", product); throw new Exception("ineligible product accepted"); }
    catch (Qc112RuleException ex) { Check(ex.StatusCode == 422 && storage.Saved == 1, "reject " + product + " before storage"); }
}
try { await Add("DRAFT", "QA-LITERAL%_"); throw new Exception("draft reason accepted"); } catch (Qc112RuleException ex) { Check(ex.StatusCode == 422 && storage.Saved == 1, "draft reason rejected before storage"); }
try { await Add("R", "QA-CURRENT"); throw new Exception("duplicate accepted"); } catch (Qc112RuleException ex) { Check(ex.StatusCode == 409 && storage.Saved == 1, "duplicate rejected before storage"); }
Console.WriteLine($"{n} real repository synthetic PostgreSQL assertions passed.");

sealed class FakeStorage : IYmesQc112FileStorage
{
    public int Saved;
    public Task<Qc112StoredFile> SaveAsync(IFormFile upload, string displayFileName, CancellationToken cancellationToken) { Saved++; return Task.FromResult(new Qc112StoredFile("QC112/qa/test.txt")); }
    public string? MoveToPendingDelete(string displayPath) => throw new NotSupportedException();
    public void RestorePendingDelete(string token, string displayPath) => throw new NotSupportedException();
    public void FinalizePendingDelete(string token) => throw new NotSupportedException();
    public void Delete(string displayPath) => throw new NotSupportedException();
}

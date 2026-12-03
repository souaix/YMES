using System.Security.Cryptography;
using Npgsql;
using YMes.Api.Qc;

// Run from repository root; this only checks source on disk, not the compiled DLL provenance.
const string sourceSha="b3f2391dceee9321f4c86f2575d3ac68a660654c955ae858e425b3357301b54b";
var source=Path.GetFullPath("src/YMes.Api/Qc/Qc218Lookup.cs");
if(!Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(source))).Equals(sourceSha,StringComparison.OrdinalIgnoreCase))throw new Exception("Source SHA mismatch");
const string run=@"D:\YMes\.tools\pg14-local-qa-20261202\qc218-lookup-qa";
const string data="D:/YMes/.tools/pg14-local-qa-20261202/qc218-lookup-qa/data";
var id=File.ReadAllText(Path.Combine(run,"cluster-id.txt")).Trim();
if(!ulong.TryParse(id,out _)||id=="7483802566828922547")throw new Exception("Unsafe cluster identity");
var pass=File.ReadAllText(Path.Combine(run,"pgpass.txt")).Trim().Split(':',5);
if(pass.Length!=5||pass[0]!="127.0.0.1"||pass[1]!="15584"||pass[3]!="postgres")throw new Exception("Unexpected credentials target");
var db=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15584,Database="qc218_lookup_qa",Username="postgres",Password=pass[4],Pooling=false,Timeout=3};
await using var admin=new NpgsqlConnection(db.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,current_setting('data_directory'),current_database(),host(inet_server_addr()),inet_server_port()",admin))
await using(var r=await cmd.ExecuteReaderAsync())
 if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!=data||r.GetString(2)!="qc218_lookup_qa"||r.GetString(3)!="127.0.0.1"||r.GetInt32(4)!=15584)throw new Exception("Cluster identity mismatch");
async Task Exec(string sql){await using var cmd=new NpgsqlCommand(sql,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE SCHEMA "YMES"; CREATE ROLE qc218_lookup_reader NOLOGIN;
CREATE TABLE "YMES".tblqcitemforattributes(qcitemno varchar(25) PRIMARY KEY,qcitemname varchar(500),lotisvalid numeric(1),componentcollect numeric(1),planno varchar(25),issamplesizeinteger numeric(1),ruleno varchar(20),creator varchar(10),createdate timestamp,reviser varchar(10),revisedate timestamp,issuestate numeric(1));
CREATE TABLE "YMES".tblqcreasonbasis(reasonno varchar(20) PRIMARY KEY,reasonname varchar(100) NOT NULL,reasontype numeric(1) NOT NULL,reasonlevel numeric(1) NOT NULL,description varchar(255),issuestate numeric(1) NOT NULL);
CREATE TABLE "YMES".tblprdproductbasis(productno varchar(50) NOT NULL,productname varchar(300) NOT NULL,issuestate numeric(1) NOT NULL,curversion numeric(1) NOT NULL,productversion varchar(5) NOT NULL,PRIMARY KEY(productno,productversion));
GRANT USAGE ON SCHEMA "YMES" TO qc218_lookup_reader;
GRANT SELECT ON "YMES".tblqcitemforattributes,"YMES".tblqcreasonbasis,"YMES".tblprdproductbasis TO qc218_lookup_reader;
INSERT INTO "YMES".tblqcitemforattributes(qcitemno,qcitemname,lotisvalid,issuestate,createdate) VALUES ('I-A','alpha',1,2,'2026-12-03 01:02:03'),('I%_''Q',NULL,NULL,2,NULL),('I-DRAFT','draft',0,0,NULL),('I-UNUSED','unused',0,-1,NULL),('I-PENDING','pending',0,1,NULL);
INSERT INTO "YMES".tblqcreasonbasis VALUES ('R-A','alpha',0,1,NULL,2),('R%_''Q','literal',1,0,'text',2),('R-DRAFT','draft',0,0,NULL,0),('R-UNUSED','unused',0,0,NULL,-1),('R-PENDING','pending',0,0,NULL,1);
INSERT INTO "YMES".tblprdproductbasis VALUES ('P-A','current',2,1,'1'),('P-A','other current',2,1,'2'),('P-A','historical',2,0,'3'),('P%_''Q','literal',2,1,'1'),('P-DRAFT','draft',0,1,'1'),('P-PENDING','pending',1,1,'1'),('P-UNUSED','unused',-1,1,'1');
""");
db.Options="-c role=qc218_lookup_reader";await using var ds=NpgsqlDataSource.Create(db.ConnectionString);
var sourceAdapter=new PostgresQc218LookupSource(ds);var gate=new FullGate();var n=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);n++;Console.WriteLine("PASS "+label);}
async Task<IReadOnlyList<object>> Read(Qc218LookupKind kind,string search="")=>await sourceAdapter.ReadAsync(kind,search,CancellationToken.None);
var items=(await Read(Qc218LookupKind.Items)).Cast<Qc218Item>().ToArray();
Check(items.Length==2&&items.All(x=>!x.QcItemNo.Contains("DRAFT")&&!x.QcItemNo.Contains("UNUSED")&&!x.QcItemNo.Contains("PENDING")),"items state=2 only");
var nullItem=items.Single(x=>x.QcItemNo=="I%_'Q");Check(nullItem.QcItemName is null&&nullItem.LotIsValid is null&&nullItem.CreateDate is null&&nullItem.Reviser is null,"item nullable fields");
var typed=items.Single(x=>x.QcItemNo=="I-A");Check(typed.LotIsValid==1m&&typed.CreateDate==new DateTime(2026,12,3,1,2,3),"item numeric/date mapping");
Check((await Read(Qc218LookupKind.Items,"%_'" )).Cast<Qc218Item>().Single().QcItemNo=="I%_'Q", "item wildcard and quote literal");
foreach(var literal in new[]{"%","_","'"}) Check((await Read(Qc218LookupKind.Items,literal)).Cast<Qc218Item>().Single().QcItemNo=="I%_'Q",$"item literal {literal}");
Check((await Read(Qc218LookupKind.Items,"i-a")).Count==1,"item ASCII case search");
Check(items.Select(x=>x.QcItemNo).SequenceEqual(items.Select(x=>x.QcItemNo).Order(StringComparer.Ordinal)),"item C ordering");
var reasons=(await Read(Qc218LookupKind.Reasons)).Cast<Qc218Reason>().ToArray();
Check(reasons.Length==2&&reasons.All(x=>x.IssueState==2m),"reason approved only");
Check(reasons.Single(x=>x.ReasonNo=="R-A") is {ReasonType:0m,ReasonLevel:1m,Description:null},"reason decimal and null mapping");
Check(reasons.Select(x=>x.ReasonNo).SequenceEqual(reasons.Select(x=>x.ReasonNo).Order(StringComparer.Ordinal)),"reason C ordering");
var products=(await Read(Qc218LookupKind.Products)).Cast<Qc218Product>().ToArray();
Check(products.Length==3&&products.All(x=>x.IssueState==2m&&x.CurrentVersion==1m),"product approved/current only");
Check(products.Count(x=>x.ProductNo=="P-A")==2&&products.Where(x=>x.ProductNo=="P-A").Select(x=>x.ProductVersion).SequenceEqual(new[]{"1","2"}),"duplicate current versions preserved ordered");
Check((await Read(Qc218LookupKind.Products,"%_'" )).Cast<Qc218Product>().Single().ProductNo=="P%_'Q", "product wildcard and quote literal");
foreach(var literal in new[]{"%","_","'"}) Check((await Read(Qc218LookupKind.Products,literal)).Cast<Qc218Product>().Single().ProductNo=="P%_'Q",$"product literal {literal}");
Check(products.Select(x=>(x.ProductNo,x.ProductVersion)).SequenceEqual(products.OrderBy(x=>x.ProductNo,StringComparer.Ordinal).ThenBy(x=>x.ProductVersion,StringComparer.Ordinal).Select(x=>(x.ProductNo,x.ProductVersion))),"product C composite ordering");
Check((await Read(Qc218LookupKind.Products,"p-a")).Count==2,"product ASCII case search");
foreach(var kind in Enum.GetValues<Qc218LookupKind>())
{
 var (table,insert)=kind switch
 {
  Qc218LookupKind.Items => ("tblqcitemforattributes","INSERT INTO \"YMES\".tblqcitemforattributes(qcitemno,issuestate) SELECT 'Q-'||lpad(i::text,4,'0'),2 FROM generate_series(1,500)i"),
  Qc218LookupKind.Reasons => ("tblqcreasonbasis","INSERT INTO \"YMES\".tblqcreasonbasis(reasonno,reasonname,reasontype,reasonlevel,issuestate) SELECT 'Q-'||lpad(i::text,4,'0'),'QA',0,0,2 FROM generate_series(1,500)i"),
  _ => ("tblprdproductbasis","INSERT INTO \"YMES\".tblprdproductbasis(productno,productname,issuestate,curversion,productversion) SELECT 'Q-'||lpad(i::text,4,'0'),'QA',2,1,'1' FROM generate_series(1,500)i")
 };
 await Exec($"TRUNCATE \"YMES\".{table}; {insert}");
 var ok=await Qc218LookupHandler.ReadAsync("QA",kind,2,kind==Qc218LookupKind.Products?1:null,"",gate,sourceAdapter,CancellationToken.None);
 Check(ok.Status==200&&ok.Rows?.Count==500,$"{kind} 500 accepted");
 await Exec(insert.Replace("generate_series(1,500)","generate_series(501,501)"));
 var overflow=await Qc218LookupHandler.ReadAsync("QA",kind,2,kind==Qc218LookupKind.Products?1:null,"",gate,sourceAdapter,CancellationToken.None);
 Check(overflow.Status==413&&overflow.Rows is null,$"{kind} 501 refused");
 await Exec($"REVOKE SELECT ON \"YMES\".{table} FROM qc218_lookup_reader");
 var denied=await Qc218LookupHandler.ReadAsync("QA",kind,2,kind==Qc218LookupKind.Products?1:null,"",gate,sourceAdapter,CancellationToken.None);
 Check(denied.Status==503&&denied.Rows is null,$"{kind} missing SELECT fails closed");
 await Exec($"GRANT SELECT ON \"YMES\".{table} TO qc218_lookup_reader");
}
Console.WriteLine($"{n} isolated actual Npgsql adapter checks passed.");
sealed class FullGate:IQc218LookupPermission { public Task<Qc218LookupAccess> AuthorizeFullAsync(string actor,Qc218LookupKind kind,CancellationToken ct)=>Task.FromResult(Qc218LookupAccess.Full); }

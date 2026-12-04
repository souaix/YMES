using MES.Api.Data;
using MES.Contracts;
using Npgsql;

var passed=0;
void Check(bool test,string name){if(!test)throw new Exception("FAIL "+name);passed++;Console.WriteLine("PASS "+name);}
MaterialWriteRequest Request()=>new(){MaterialNo=" qa-a ",MaterialType="TYPE",MaterialName="Material",UnitNo="EA",UnitType="QTY",PutInPlace="0"};
FakeDb.Reset();var repository=new PostgresMasterDataRepository();var created=repository.CreateMaterial(Request(),"USER");
Check(created.MaterialNo=="QA-A" && created.MaterialName=="Material" && created.DataStamp==1,"same-transaction DTO reflects actual mapped row");
Check(FakeDb.Events.SequenceEqual(["precheck","begin","insert","properties","qc","select","commit","dispose"]),"create and dependent writes precede transaction read and commit");
Check(FakeDb.SelectSql.Contains("materialno COLLATE pg_catalog.\"C\" = @no COLLATE pg_catalog.\"C\"") && Equals(FakeDb.SelectKey,"QA-A"),"select uses exact normalized inserted key");
Check(!FakeDb.AfterCommitRead,"no post-commit read");
foreach(var fault in new[]{"insert","properties","qc","select","missing","duplicate","map"}){
 FakeDb.Reset(fault);bool failed=false;try{repository.CreateMaterial(Request(),"USER");}catch(Exception){failed=true;}
 Check(failed && !FakeDb.Events.Contains("commit") && FakeDb.Events.Contains("rollback"),fault+" fails before commit");
}
FakeDb.Reset("commit-unknown");bool commitThrew=false;try{repository.CreateMaterial(Request(),"USER");}catch(InvalidOperationException){commitThrew=true;}
Check(commitThrew && FakeDb.Events.Contains("commit") && !FakeDb.AfterCommitRead,"commit response loss propagates and does not requery");
Console.WriteLine($"{passed} passed; source-linked real repository + in-memory Npgsql substitute; no database");

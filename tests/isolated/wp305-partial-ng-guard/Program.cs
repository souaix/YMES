using System.Reflection;
using System.Security.Cryptography;
using YMes.Api.Wip;

// Executes actual source-linked Calculate and pre-insert guard only; no DB/HTTP.
var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../.."));
string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,p)))).ToLowerInvariant();
if(Hash("src/YMes.Api/Wip/Wp305EquipmentOnlineQcRepository.cs")!="2663d7d76aab63be2b0f8e61e5c4b52d46a24e6c7c8bcd612564a050bca29c88" ||
   Hash("src/YMes.Api/Wip/Wp305EquipmentOnlineQcModels.cs")!="7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995")
    throw new Exception("candidate source differs; inspect before updating the test pin");
var calculate=typeof(Wp305EquipmentOnlineQcRepository).GetMethod("Calculate",BindingFlags.NonPublic|BindingFlags.Static)!;
var guard=typeof(Wp305EquipmentOnlineQcRepository).GetMethod("GuardCalculatedResult",BindingFlags.NonPublic|BindingFlags.Static)!;
int passed=0,failed=0;
void Check(bool ok,string name){if(ok){passed++;Console.WriteLine("PASS "+name);}else{failed++;Console.Error.WriteLine("FAIL "+name);}}
(int? Overall,int? Error) Run(string[] values,bool allowPartial,int? action)
{
    var specs=values.Select((_,i)=>new Wp305QcListDetail(i+1,"ITEM-"+i,0,1,"1",null,null,null,null)).ToArray();
    var inputs=values.Select((value,i)=>new Wp305InspectionInput{QcOrder=i+1,InputValue=value}).ToArray();
    try{
        var calculated=calculate.Invoke(null,[specs,inputs])!;
        var overall=(int)guard.Invoke(null,[calculated,allowPartial,action])!;
        return (overall,null);
    }catch(TargetInvocationException e) when(e.InnerException is Wp305EquipmentOnlineQcRuleException r){return (null,r.StatusCode);}
}
Check(Run(["","2"],true,0).Error==409,"partial plus explicit NG blocks unsafe action 0");
Check(Run(["2",""],true,2).Error==409,"NG then partial blocks unsafe action 2");
Check(Run(["","2"],false,0).Error==400,"unconfirmed partial remains rejected");
Check(Run(["2"],true,0).Error==409,"pure NG still blocks unsafe action");
Check(Run(["","1"],true,0).Overall==-1,"partial without NG keeps partial result");
Check(Run(["","2"],true,null).Overall==-1,"partial NG without configured action keeps partial result");
Check(Run(["","2"],true,-1).Overall==-1,"partial NG with no-action sentinel keeps partial result");
Check(Run(["1"],true,0).Overall==0,"pure OK stays OK");
Check(Run(["","1.00006"],true,0).Error==409,"partial plus value outside rounded threshold blocks");
Check(Run(["","1.00004"],true,0).Overall==-1,"partial plus rounded OK keeps partial result");
Console.WriteLine($"{passed} passed; {failed} failed; synthetic Calculate plus actual pre-insert guard, no DB");
if(failed>0)Environment.ExitCode=1;

using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using YMes.Api.Wip;

// Real Calculate, synthetic inputs. No data source, HTTP, or credentials.
var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../.."));
string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,p)))).ToLowerInvariant();
if(Hash("src/YMes.Api/Wip/Wp305EquipmentOnlineQcRepository.cs")!="2663d7d76aab63be2b0f8e61e5c4b52d46a24e6c7c8bcd612564a050bca29c88" ||
   Hash("src/YMes.Api/Wip/Wp305EquipmentOnlineQcModels.cs")!="7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995")
    throw new Exception("candidate source differs; inspect before updating the test pin");
var calculate=typeof(Wp305EquipmentOnlineQcRepository).GetMethod("Calculate",BindingFlags.NonPublic|BindingFlags.Static)!;
int passed=0,failed=0;
void Check(bool ok,string label){if(ok){passed++;Console.WriteLine("PASS "+label);}else{failed++;Console.Error.WriteLine("FAIL "+label);}}
(int Result,string? Saved,string?[] Readings) Run(int type,string[] values,string? std=null,string? min=null,string? max=null,string? choice=null)
{
    var spec=new Wp305QcListDetail(1,"SYNTHETIC",type,values.Length,std,min,max,null,null);
    var input=new Wp305InspectionInput { QcOrder=1,InputValue=type==2?null:values.Length==1?values[0]:null,
        Readings=type==2||values.Length==1?null:values,MessageChoice=choice };
    try{
        var row=((IEnumerable)calculate.Invoke(null,[new[]{spec},new[]{input}])!).Cast<object>().Single();
        return ((int)row.GetType().GetProperty("QcResult")!.GetValue(row)!,
            (string?)row.GetType().GetProperty("InputValue")!.GetValue(row),
            ((IEnumerable)row.GetType().GetProperty("Readings")!.GetValue(row)!).Cast<string?>().ToArray());
    }catch(TargetInvocationException e){throw e.InnerException??e;}
}
var s=Run(0,["1.00004"],std:"1");
Check(s.Result==0 && s.Saved=="1.00004","single rounds before equality and preserves supplied value");
Check(Run(1,["1.00004"],min:"0",max:"1").Result==0,"single upper value rounded to inclusive endpoint");
Check(Run(1,["0.99996"],min:"1",max:"2").Result==0,"single lower value rounded to inclusive endpoint");
Check(Run(0,["1.00005"],std:"1.0001").Result==0,"positive midpoint rounds away from zero");
Check(Run(0,["-1.00005"],std:"-1.0001").Result==0,"negative midpoint rounds away from zero");
Check(Run(0,["1.00006"],std:"1").Result==1,"single beyond four-decimal tolerance stays NG");
Check(Run(1,["1.00006"],min:"0",max:"1").Result==1,"single beyond rounded upper stays NG");
var multi=Run(0,["1.00004","1"],std:"1");
Check(multi.Result==1 && multi.Readings.Take(2).SequenceEqual(new[]{"1.00004","1"}),"multiple values remain unrounded and retain readings");
Check(Run(1,["1.00004","1"],min:"0",max:"1").Result==1,"multi range remains unrounded");
Check(Run(0,[""],std:"1").Result==-1,"empty remains incomplete");
Check(Run(2,[""],choice:"Y").Result==0 && Run(2,[""],choice:"N").Result==1,"message choices unchanged");
Check(Run(3,["free text"]).Result==0,"text item remains unrounded");
Check(Run(0,["1e0"],std:"1").Result==0,"existing invariant exponent handling unchanged");
var group=false;try{Run(0,["1,234"],std:"1234");}catch(Wp305EquipmentOnlineQcRuleException e){group=e.StatusCode==400;}
Check(group,"existing invariant grouping rejection unchanged");
var overflow=false;try{Run(0,["79228162514264337593543950336"],std:"1");}catch(Wp305EquipmentOnlineQcRuleException e){overflow=e.StatusCode==400;}
Check(overflow,"decimal overflow remains rejected");
var longInput=Run(0,["1.00000000000000000000000000001"],std:"1");
Check(longInput.Result==0 && longInput.Saved=="1.00000000000000000000000000001","long input decimal parsing and saved text unchanged");
Check(Run(1,["1"],min:"0",max:"1").Result==0 && Run(1,["1"],min:"1",max:"2").Result==0,"both range endpoints remain inclusive");
var invalidBounds=false;try{Run(1,["1"],min:"2",max:"1");}catch(Wp305EquipmentOnlineQcRuleException e){invalidBounds=e.StatusCode==409;}
Check(invalidBounds,"invalid reversed bounds remain rejected");
Console.WriteLine($"{passed} passed; {failed} failed; synthetic real Calculate, no DB");
if(failed>0)Environment.ExitCode=1;

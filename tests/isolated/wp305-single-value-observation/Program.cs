using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using YMes.Api.Wip;

// Real source-linked Calculate with synthetic inputs only; no database or HTTP.
var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../.."));
string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,p)))).ToLowerInvariant();
var repository=Hash("src/YMes.Api/Wip/Wp305EquipmentOnlineQcRepository.cs");
var models=Hash("src/YMes.Api/Wip/Wp305EquipmentOnlineQcModels.cs");
if(repository!="70e3c844f0d65bee193ab791dafe6806d5a14ce2428ad811290e49917ca5b996" ||
   models!="7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995")
    throw new Exception("source SHA changed; inspect before updating the pin");
var calculate=typeof(Wp305EquipmentOnlineQcRepository).GetMethod("Calculate",BindingFlags.NonPublic|BindingFlags.Static)!;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
(int Result,string? Saved) Run(int type,string[] values,string? std=null,string? min=null,string? max=null)
{
    var spec=new Wp305QcListDetail(1,"SYNTHETIC",type,values.Length,std,min,max,null,null);
    var input=new Wp305InspectionInput { QcOrder=1, InputValue=values.Length==1?values[0]:null,
        Readings=values.Length==1?null:values };
    try
    {
        var result=((IEnumerable)calculate.Invoke(null,[new[]{spec},new[]{input}])!).Cast<object>().Single();
        return ((int)result.GetType().GetProperty("QcResult")!.GetValue(result)!,
            (string?)result.GetType().GetProperty("InputValue")!.GetValue(result));
    }
    catch(TargetInvocationException e){throw e.InnerException??e;}
}
Check(Run(0,["1.00004"],std:"1") is {Result:1,Saved:"1.00004"},"single above standard is NG; raw input retained");
Check(Run(1,["1.00004"],min:"0",max:"1").Result==1,"single above upper bound is NG");
Check(Run(0,["1.00004","1"],std:"1").Result==1,"multi above standard is NG");
Check(Run(1,["1.00004","1"],min:"0",max:"1").Result==1,"multi above upper bound is NG");
Check(Run(0,["1.00005"],std:"1.0001").Result==1,"positive midpoint differs from four-decimal source example");
Check(Run(0,["-1.00005"],std:"-1.0001").Result==1,"negative midpoint differs from four-decimal source example");
Check(Run(0,["1e0"],std:"1").Result==0,"invariant exponent accepted");
var groupingRejected=false;
try{Run(0,["1,234"],std:"1234");}catch(Wp305EquipmentOnlineQcRuleException e){groupingRejected=e.StatusCode==400;}
Check(groupingRejected,"invariant grouping separator rejected");
Check(Run(0,["1.00000000000000000000000000001"],std:"1").Result==0,"long fraction rounds during decimal parsing");
Check(Run(0,["1"],std:"1").Result==0 && Run(1,["1"],min:"0",max:"1").Result==0,"exact and inclusive upper bound remain OK");
Console.WriteLine($"PASS {checks} real Calculate synthetic observations; repository={repository} models={models}; no DB");

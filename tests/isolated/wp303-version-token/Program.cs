using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using YMes.Api.Wip;

var checks=0;
void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks++;}
void Rejected(Action run,string label){try{run();throw new InvalidOperationException(label+": accepted");}catch(Wp303EquipmentConsumeStatusRuleException e){Check(e.StatusCode==409,label);}}
var provider=new EphemeralDataProtectionProvider();
var tokens=new Wp303VersionTokens(provider);
var version=tokens.Issue("EQP ","耗品🙂","42");
Check(tokens.Read(version,"EQP ","耗品🙂")=="42","round-trip exact keys");
Rejected(()=>tokens.Read(version,"EQP","耗品🙂"),"space identity");
Rejected(()=>tokens.Read(version,"eqp ","耗品🙂"),"case identity");
Rejected(()=>tokens.Read(version,"EQP ","耗品"),"consume identity");
Rejected(()=>tokens.Read(null,"EQP ","耗品🙂"),"missing token");
Rejected(()=>tokens.Read(new string('x',2049),"EQP ","耗品🙂"),"length cap");
Rejected(()=>tokens.Read("!"+version[1..],"EQP ","耗品🙂"),"tamper");
Rejected(()=>new Wp303VersionTokens(provider).Read(version,"EQP ","耗品🙂"),"different instance purpose");
var max=tokens.Issue("A","B","4294967295");Check(tokens.Read(max,"A","B")=="4294967295","max xid");
foreach(var bad in new[]{"0","01","-1","4294967296","1 ","abc",""}) Rejected(()=>tokens.Read(tokens.Issue("A","B",bad),"A","B"),"invalid xid "+bad);
// Deterministic passthrough fake is used only to construct timestamps/JSON; it does not test authentication.
var fake=new PassThroughProtector(); var clockTokens=new Wp303VersionTokens(fake);var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
string Make(string xmin,long issued,string? equipment="A",string? consume="B")=>fake.Protect(JsonSerializer.Serialize(new{EquipmentNo=equipment,ConsumeNo=consume,Xmin=xmin,IssuedAt=issued}));
Check(clockTokens.Read(Make("10",now-300),"A","B")=="10","within lifetime");
Rejected(()=>clockTokens.Read(Make("10",now-611),"A","B"),"expired");
Rejected(()=>clockTokens.Read(Make("10",now+300),"A","B"),"future");
Rejected(()=>clockTokens.Read(Make("10",now,null),"A","B"),"null equipment");
Rejected(()=>clockTokens.Read(fake.Protect("not json"),"A","B"),"invalid json");
Console.WriteLine($"{checks} isolated WP303 version token assertions passed");
sealed class PassThroughProtector:IDataProtectionProvider,IDataProtector{
 public IDataProtector CreateProtector(string purpose)=>this;
 public byte[] Protect(byte[] plaintext)=>plaintext;
 public byte[] Unprotect(byte[] protectedData)=>protectedData;
}
namespace YMes.Api.Wip { public sealed class Wp303EquipmentConsumeStatusRuleException(int code,string message):Exception(message){public int StatusCode {get;}=code;} }

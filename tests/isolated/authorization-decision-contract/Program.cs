using System.Security.Claims;
using IsolatedAuthorization;
var count=0;
void Check(bool value,string message){if(!value)throw new Exception(message);count++;}
ClaimsPrincipal Principal(params Claim[] claims)=>new(new ClaimsIdentity(claims,"fixture-auth"));
Claim Id(string value)=>new(ClaimTypes.NameIdentifier,value);
var user=Principal(Id("QA-USER"));var request=new AccessRequest(Endpoint.CarrierCategoryRead,Operation.Read);var facts=new FakeFacts();
Task<AccessDecision> Decide(ClaimsPrincipal? p,AccessRequest? r=null,IPermissionFacts? f=null)=>AuthorizationDecision.DecideAsync(p,r??request,f??facts);
Check((await Decide(null)).Outcome==Outcome.Deny&&facts.Calls==0,"anonymous");
Check((await Decide(new ClaimsPrincipal(new ClaimsIdentity([Id("QA")])))).Outcome==Outcome.Deny&&facts.Calls==0,"unauthenticated claim");
Check((await Decide(Principal())).Outcome==Outcome.Deny&&facts.Calls==0,"missing actor");
Check((await Decide(Principal(Id("QA"),Id("other")))).Outcome==Outcome.Deny&&facts.Calls==0,"ambiguous identity");
Check((await Decide(Principal(Id(" ")))).Outcome==Outcome.Deny&&facts.Calls==0,"blank actor");
Check((await Decide(Principal(Id("QA\0X")))).Outcome==Outcome.Deny&&facts.Calls==0,"NUL identity");
Check((await Decide(Principal(Id("\ud800")))).Outcome==Outcome.Deny&&facts.Calls==0,"invalid UTF16 identity");
var duplicatePrincipal=new ClaimsPrincipal([new ClaimsIdentity([Id("A")],"a"),new ClaimsIdentity([Id("B")],"b")]);
Check((await Decide(duplicatePrincipal)).Outcome==Outcome.Deny&&facts.Calls==0,"multiple authenticated identities");
Check((await AuthorizationDecision.DecideAsync(user,request,null)).Outcome==Outcome.Unavailable,"missing facts");
Check((await AuthorizationDecision.DecideAsync(user,null,facts)).Outcome==Outcome.Unavailable,"missing endpoint");
Check((await Decide(user,new AccessRequest((Endpoint)999,Operation.Read))).Outcome==Outcome.Unavailable,"unknown endpoint");
Check((await Decide(user,new AccessRequest(Endpoint.CarrierCategoryRead,(Operation)999))).Outcome==Outcome.Unavailable,"unknown action");
facts.Fact=new(FactKind.Deny);Check((await Decide(user)).Outcome==Outcome.Deny&&facts.Actor=="QA-USER"&&facts.Request==request,"deny and principal identity");
facts.Fact=new(FactKind.Full);Check((await Decide(user)).Outcome==Outcome.AllowFull,"authorized full");
var forged=new FakeClientInput("ADMIN",["ALL"]);facts.Fact=new(FactKind.Deny);
var forgedResult=await FakeWebBoundary.DecideCarrierAsync(user,forged,facts);
Check(forgedResult.Outcome==Outcome.Deny&&facts.Actor=="QA-USER"&&facts.Request==request,"fake client actor and scope ignored by server boundary");
var scope=new List<string>{"QA-UNIT-A","QA-UNIT-B"};facts.Fact=new(FactKind.Scoped,new(ScopeDimension.ExampleUnit,scope));var scoped=await Decide(user);
Check(scoped.Outcome==Outcome.AllowScoped&&scoped.Dimension==ScopeDimension.ExampleUnit&&scoped.Values!.SequenceEqual(scope),"scope");
scope[0]="ATTACK";Check(scoped.Values![0]=="QA-UNIT-A","immutable returned snapshot");
facts.Fact=new(FactKind.Scoped,new(ScopeDimension.ExampleUnit,Array.Empty<string>()));Check((await Decide(user)).Outcome==Outcome.Unavailable,"empty scope closed");
facts.Fact=new(FactKind.Scoped,new(ScopeDimension.ExampleUnit,new[]{"QA","QA"}));Check((await Decide(user)).Outcome==Outcome.Unavailable,"duplicate scope closed");
facts.Fact=new(FactKind.Scoped,new(ScopeDimension.ExampleUnit,Enumerable.Range(0,1001).Select(x=>x.ToString()).ToArray()));Check((await Decide(user)).Outcome==Outcome.Unavailable,"scope cap closed");
facts.Fact=new(FactKind.Scoped,new(ScopeDimension.ExampleUnit,new[]{"QA\0"}));Check((await Decide(user)).Outcome==Outcome.Unavailable,"invalid scope closed");
facts.Fact=new(FactKind.Scoped,new((ScopeDimension)999,new[]{"QA"}));Check((await Decide(user)).Outcome==Outcome.Unavailable,"unknown dimension");
facts.Fact=new(FactKind.Full,new(ScopeDimension.ExampleUnit,new[]{"QA"}));Check((await Decide(user)).Outcome==Outcome.Unavailable,"contradictory full and scope");
facts.Fact=new((FactKind)999);Check((await Decide(user)).Outcome==Outcome.Unavailable,"unknown fact");
facts.Fact=null;Check((await Decide(user)).Outcome==Outcome.Unavailable,"null fact");
facts.Throw=true;Check((await Decide(user)).Outcome==Outcome.Unavailable,"failure closed");facts.Throw=false;
using var cts=new CancellationTokenSource();cts.Cancel();var cancelled=false;try{await AuthorizationDecision.DecideAsync(user,request,facts,cts.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancelled");
using var lateCts=new CancellationTokenSource();facts.Fact=new(FactKind.Full);facts.CancelOnReturn=lateCts;cancelled=false;try{await AuthorizationDecision.DecideAsync(user,request,facts,lateCts.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancellation during backend");
Console.WriteLine($"PASS {count} isolated authorization contract assertions");
sealed class FakeFacts:IPermissionFacts{
 public PermissionFact? Fact;public bool Throw;public int Calls;public string? Actor;public AccessRequest? Request;public CancellationTokenSource? CancelOnReturn;
 public Task<PermissionFact?> ResolveAsync(string actor,AccessRequest request,CancellationToken ct){Calls++;Actor=actor;Request=request;if(Throw)throw new Exception("sensitive backend failure");CancelOnReturn?.Cancel();return Task.FromResult(Fact);}
}
sealed record FakeClientInput(string Actor,string[] Scope);
static class FakeWebBoundary{
 public static Task<AccessDecision> DecideCarrierAsync(ClaimsPrincipal principal,FakeClientInput ignored,IPermissionFacts facts) =>
  AuthorizationDecision.DecideAsync(principal,new(Endpoint.CarrierCategoryRead,Operation.Read),facts);
}

using Ss502FilterAst;
using NpgsqlTypes;
var checks=0;
void Check(bool b,string name){if(!b)throw new Exception(name); checks++;}
var acl=new FakeAcl();
var expr=new Group(false,new Node[]{new Compare("id","eq","' OR 1=1 --"),new Compare("state","eq","2")});
Check((await Handler.Build(null,"QA_A",expr,acl)).Status==401 && acl.Calls==0,"anonymous");
acl.Allow=false; Check((await Handler.Build("tester","QA_A",expr,acl)).Status==403,"denied"); acl.Allow=true;
acl.Failure=true; Check((await Handler.Build("tester","QA_A",expr,acl)).Status==503,"acl error"); acl.Failure=false;
var good=await Handler.Build("tester","QA_A",expr,acl);
Check(good.Status==200 && good.Command is not null,"valid");
using(var cmd=good.Command!){
 Check(cmd.CommandText.Contains("\"QA\".\"mock_a\"") && !cmd.CommandText.Contains("' OR 1=1 --"),"fixed table and no interpolation");
 Check(cmd.Parameters.Count==2 && (string)cmd.Parameters[0].Value! == "' OR 1=1 --" && cmd.Parameters[0].NpgsqlDbType==NpgsqlDbType.Text,"typed string");
 Check((int)cmd.Parameters[1].Value! == 2 && cmd.Parameters[1].NpgsqlDbType==NpgsqlDbType.Integer,"typed numeric");
}
Check((await Handler.Build("tester","QA_A; DROP TABLE x",expr,acl)).Status==400,"unknown function");
Check((await Handler.Build("tester","QA_A",new Compare("id; DROP TABLE x","eq","x"),acl)).Status==400,"unknown field");
Check((await Handler.Build("tester","QA_A",new Compare("id","= 'x' OR 1=1","x"),acl)).Status==400,"unknown operator");
Check((await Handler.Build("tester","QA_A",new Compare("state","eq","2 OR true"),acl)).Status==400,"invalid numeric");
Check((await Handler.Build("tester","QA_A",new Compare("id","eq","x\0y"),acl)).Status==400,"nul");
Check((await Handler.Build("tester","QA_A",new Compare("id","eq","\ud800"),acl)).Status==400,"surrogate");
Check((await Handler.Build("tester","QA_A",new Compare("id","eq",new string('a',129)),acl)).Status==400,"length");
Check((await Handler.Build("tester","QA_A",new Group(false,Array.Empty<Node>()),acl)).Status==400,"empty group");
Node deep=new Compare("id","eq","x");for(var i=0;i<5;i++)deep=new Group(false,new[]{deep});
Check((await Handler.Build("tester","QA_A",deep,acl)).Status==400,"depth limit");
var many=new Group(false,Enumerable.Repeat<Node>(new Compare("id","eq","x"),21).ToArray());
Check((await Handler.Build("tester","QA_A",many,acl)).Status==400,"node limit");
var literal=await Handler.Build("tester","QA_B",new Compare("id","contains","%_\\"),acl);
using(var cmd=literal.Command!){Check(literal.Status==200 && cmd.CommandText.Contains("position(@p0 in \"id\")") && (string)cmd.Parameters[0].Value! == "%_\\","literal wildcard");}
var both=await Handler.Build("tester","QA_A",new Group(true,new Node[]{new Compare("id","eq","A"),new Compare("id","eq","B")}),acl);
using(var cmd=both.Command!)Check(cmd.CommandText.Contains(" OR "),"OR grouping");
using var cts=new CancellationTokenSource();cts.Cancel();var cancelled=false;try{await Handler.Build("tester","QA_A",expr,acl,cts.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancellation");
Console.WriteLine($"{checks} synthetic assertions passed");
sealed class FakeAcl:IAcl { public bool Allow=true,Failure; public int Calls; public Task<bool> AllowAsync(string actor,string function,CancellationToken ct){Calls++;ct.ThrowIfCancellationRequested();if(Failure)throw new InvalidOperationException();return Task.FromResult(Allow);} }

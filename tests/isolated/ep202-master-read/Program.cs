using Ep202MasterRead;
using NpgsqlTypes;

var checks=0;
void Check(bool pass,string label){checks++;if(!pass)throw new Exception(label);}
var acl=new FakePermission();var source=new FakeSource();
Task<ReadResult> Get(string? actor="QA",int state=0,string? search="") => Handler.ReadAsync(actor,state,search,acl,source);
Check((await Get(actor:null)).Status==401&&acl.Calls==0&&source.Calls==0,"anonymous");
Check((await Get(actor:"DENIED")).Status==403&&source.Calls==0,"denied ACL before data");
acl.Fail=true;Check((await Get()).Status==503&&source.Calls==0,"ACL error fails closed");acl.Fail=false;
foreach(var bad in new[]{-2,3,int.MaxValue})Check((await Get(state:bad)).Status==400,"invalid state");
foreach(var bad in new[]{new string('a',51),"a\0b","\ud800","\udc00"})Check((await Get(search:bad)).Status==400,"invalid search");
Check(source.Calls==0,"invalid inputs never reach source");
foreach(var state in new[]{-1,0,1,2})Check((await Get(state:state)).Rows!.Single().IssueState==state,"four state filters");
Check((await Get(search:"' OR 1=1--")).Rows!.Count==0,"literal SQL-like search");
Check((await Get(search:"%_\\")).Rows!.Count==0,"literal wildcard search");
Check((await Get(search:"\U0001f600")).Status==200,"valid non-BMP accepted");
var nullable=(await Get()).Rows!.Single();Check(nullable.DataStamp is null&&nullable.CreateDate is null&&nullable.Description is null,"nullable mapping contract");
source.Count=500;Check((await Get()).Rows!.Count==500,"limit exactly 500 accepted");source.Count=501;var overflow=await Get();Check(overflow.Status==413&&overflow.Rows is null,"overflow no partial data");source.Count=0;
source.Fail=true;Check((await Get()).Status==503,"sanitized source failure");source.Fail=false;
using(var cmd=CommandFactory.Create(new(2,"' OR 1=1--"))){
  Check(!cmd.CommandText.Contains("' OR 1=1--")&&cmd.CommandText.Contains("LIMIT 501"),"fixed parameterized SQL and cap");
  Check(cmd.Parameters["state"].NpgsqlDbType==NpgsqlDbType.Integer&&(int)cmd.Parameters["state"].Value! == 2,"typed state");
  Check(cmd.Parameters["search"].NpgsqlDbType==NpgsqlDbType.Varchar&&(string)cmd.Parameters["search"].Value! == "' OR 1=1--","typed text");
  Check(cmd.CommandTimeout==5&&cmd.Connection is null,"timeout and no connection");
}
using var cancel=new CancellationTokenSource();cancel.Cancel();var cancelled=false;
try{await Handler.ReadAsync("QA",0,"",acl,source,cancel.Token);}catch(OperationCanceledException){cancelled=true;}
Check(cancelled,"cancellation propagated");
Console.WriteLine($"PASS {checks} synthetic handler and SQL-command assertions; no DB or HTTP");

sealed class FakePermission:IPermission {
 public int Calls;public bool Fail;
 public Task<bool> CanReadAsync(string actor,CancellationToken ct){Calls++;ct.ThrowIfCancellationRequested();if(Fail)throw new Exception("QA ACL failure");return Task.FromResult(actor=="QA");}
}
sealed class FakeSource:ISource {
 public int Calls,Count;public bool Fail;
 public Task<IReadOnlyList<AccessoryTypeRow>> ReadAsync(ReadQuery query,CancellationToken ct){Calls++;ct.ThrowIfCancellationRequested();if(Fail)throw new Exception("QA source failure");
  IReadOnlyList<AccessoryTypeRow> rows=Count>0?Enumerable.Range(0,Count).Select(i=>new AccessoryTypeRow("QA"+i,null,query.IssueState,"QA",null,null,null,null,null)).ToArray():query.Search.Length>0?Array.Empty<AccessoryTypeRow>():new[]{new AccessoryTypeRow("QA",null,query.IssueState,"QA",null,null,null,null,null)};
  return Task.FromResult(rows);}
}

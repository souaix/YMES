using NpgsqlTypes;
using Ss202ParameterRead;

var n=0; void Check(bool value,string label){if(!value)throw new Exception("FAIL "+label);n++;Console.WriteLine("PASS "+label);}
var gate=new FakeGate();var source=new FakeSource();
var row=new ParameterRow("QA-01","QA",null,null,null,null,0,0,null,0,null,null,null,null,null,null);
Check((await Handler.ReadAsync(null,null,null,1,10,gate,source)).Status==401 && source.Calls==0,"anonymous before source");
Check((await Handler.ReadAsync(" ",null,null,1,10,gate,source)).Status==401,"blank actor");
Check((await Handler.ReadAsync("QA",null,null,1,10)).Status==503,"missing dependencies");
Check((await Handler.ReadAsync("QA",null,null,1,10,gate)).Status==503,"missing source");
gate.Allow=false;Check((await Handler.ReadAsync("QA",null,null,1,10,gate,source)).Status==403 && source.Calls==0,"denial before source");
gate.Allow=true;gate.Throw=true;Check((await Handler.ReadAsync("QA",null,null,1,10,gate,source)).Status==503 && source.Calls==0,"gate failure closed");gate.Throw=false;
foreach(var state in new int?[]{-1,0,1,2,null})Check((await Handler.ReadAsync("QA",null,state,1,10,gate,source)).Status==200,"accepted state "+state);
Check((await Handler.ReadAsync("QA",null,3,1,10,gate,source)).Status==400,"invalid state");
Check((await Handler.ReadAsync("QA",null,null,0,10,gate,source)).Status==400,"page lower bound");
Check((await Handler.ReadAsync("QA",null,null,10001,10,gate,source)).Status==400,"page upper bound");
Check((await Handler.ReadAsync("QA",null,null,1,101,gate,source)).Status==400,"page size bound");
Check((await Handler.ReadAsync("QA",new string('x',201),null,1,10,gate,source)).Status==400,"search length");
foreach(var invalid in new[]{"\0","\ud800","\udc00"})Check((await Handler.ReadAsync("QA",invalid,null,1,10,gate,source)).Status==400,"invalid text");
source.Rows=[row,row,row];var page=await Handler.ReadAsync("QA","😀%_",null,1,2,gate,source);
Check(page.Status==200 && page.Rows?.Count==2 && page.HasMore && source.Last?.Search=="😀%_","literal unicode and extra row");
source.Rows=[row];page=await Handler.ReadAsync("QA",null,null,1,2,gate,source);Check(page.Status==200 && page.Rows?.Single().DataStamp is null && !page.HasMore,"nullable and last page");
source.Rows=Enumerable.Repeat(row,4).ToArray();Check((await Handler.ReadAsync("QA",null,null,1,2,gate,source)).Status==503,"source exceeds bound");
source.Throw=true;Check((await Handler.ReadAsync("QA",null,null,1,10,gate,source)).Status==503,"source failure hidden");source.Throw=false;
using var cancelled=new CancellationTokenSource();cancelled.Cancel();source.Cancel=true;var propagated=false;
try{await Handler.ReadAsync("QA",null,null,1,10,gate,source,cancelled.Token);}catch(OperationCanceledException){propagated=true;}Check(propagated,"cancellation");
var input="%' OR 1=1 --_";using var cmd=CommandFactory.Create(new(input,2,2,10));
Check(!cmd.CommandText.Contains(input,StringComparison.Ordinal) && cmd.CommandText.Contains("position(",StringComparison.Ordinal),"fixed literal SQL");
Check(cmd.Parameters["search"].NpgsqlDbType==NpgsqlDbType.Varchar && (string)cmd.Parameters["search"].Value! == input && cmd.Parameters["state"].NpgsqlDbType==NpgsqlDbType.Numeric && (decimal)cmd.Parameters["state"].Value! == 2m,"typed parameters");
Check((int)cmd.Parameters["take"].Value! == 11 && (int)cmd.Parameters["offset"].Value! == 10,"bounded offset and extra row");
Console.WriteLine($"{n} synthetic checks passed; no DB or network.");
sealed class FakeGate:IPermission { public bool Allow=true,Throw; public Task<bool> CanReadAsync(string actor,CancellationToken t)=>Throw?throw new Exception():Task.FromResult(Allow); }
sealed class FakeSource:ISource { public int Calls;public bool Throw,Cancel;public Query? Last;public IReadOnlyList<ParameterRow> Rows=[];public Task<IReadOnlyList<ParameterRow>> ReadAsync(Query q,CancellationToken t){Calls++;Last=q;if(Cancel)t.ThrowIfCancellationRequested();if(Throw)throw new Exception();return Task.FromResult(Rows);} }

using System.Text.Json;
using QcOptionsCandidate;

var source = new FakeSource(); var auth = new FakeAuthorization(); var h = new OptionsHandler(source, auth);
int count = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception(label); count++; Console.WriteLine("PASS " + label); }
foreach (var group in new[] { GroupKind.First, GroupKind.Final })
{
    var m = await h.Get(group, OptionKind.MachineClasses, "2", default);
    var o = await h.Get(group, OptionKind.Operations, "2", default);
    var g = await h.Get(group, OptionKind.HoldGroups, "2", default);
    var mr = JsonDocument.Parse(m.Body).RootElement[0]; var or = JsonDocument.Parse(o.Body).RootElement[0]; var gr = JsonDocument.Parse(g.Body).RootElement[0];
    Check(m.Status == 200 && mr.GetProperty("mClassNo").GetString() == "DEV-CLASS" && mr.GetProperty("description").ValueKind == JsonValueKind.Null, $"{group} machine classes shape");
    Check(o.Status == 200 && or.GetProperty("opNo").GetString() == "DEV-OP" && or.GetProperty("opName").GetString() == "DEV", $"{group} operation shape");
    Check(g.Status == 200 && gr.GetProperty("groupNo").GetString() == "DEV-GROUP" && gr.GetProperty("groupName").GetString() == "DEV-NAME" && gr.GetProperty("description").ValueKind == JsonValueKind.Null, $"{group} hold group shape");
}
Check((await h.Get(GroupKind.First, OptionKind.Operations, null, default)).Status == 400, "missing issueState rejected");
Check((await h.Get(GroupKind.First, OptionKind.Operations, "0", default)).Status == 400, "non-approved state rejected");
Check((await h.Get(GroupKind.First, OptionKind.Operations, "2,2", default)).Status == 400, "duplicate state rejected");
auth.Allow = false;
var before = source.Calls;
Check((await h.Get(GroupKind.Final, OptionKind.Operations, "2", default)).Status == 403 && source.Calls == before, "denied before source access");
auth.Fail = true;
var authFailure = await h.Get(GroupKind.Final, OptionKind.Operations, "2", default);
Check(authFailure.Status == 503 && authFailure.Body == "" && source.Calls == before, "policy failure sanitized and source not read");
auth.Fail = false;
auth.Allow = true; source.Failed = OptionKind.HoldGroups;
Check((await h.Get(GroupKind.First, OptionKind.HoldGroups, "2", default)).Status == 503, "failed source returns sanitized 503");
Check((await h.Get(GroupKind.First, OptionKind.MachineClasses, "2", default)).Status == 200, "machine class unaffected by hold group failure");
Check((await h.Get(GroupKind.First, OptionKind.Operations, "2", default)).Status == 200, "operations unaffected by hold group failure");
source.Failed = null;
foreach (var kind in new[] { OptionKind.MachineClasses, OptionKind.Operations, OptionKind.HoldGroups })
{
    source.Size = 0;
    var empty = await h.Get(GroupKind.First, kind, "2", default);
    Check(empty.Status == 200 && JsonDocument.Parse(empty.Body).RootElement.GetArrayLength() == 0, $"{kind} empty array");
    source.Size = 500;
    Check((await h.Get(GroupKind.Final, kind, "2", default)).Status == 200, $"{kind} 500 rows accepted");
    source.Size = 501;
    var excessive = await h.Get(GroupKind.Final, kind, "2", default);
    Check(excessive.Status == 422 && excessive.Body == "", $"{kind} 501 rows fail without partial data");
}
Check((await h.Get((GroupKind)99, OptionKind.Operations, "2", default)).Status == 404, "invalid group rejected");
Check((await h.Get(GroupKind.First, (OptionKind)99, "2", default)).Status == 404, "invalid kind rejected");
using (var cancelled = new CancellationTokenSource())
{
    cancelled.Cancel();
    var cancelledDuringAuth = false;
    try { await h.Get(GroupKind.First, OptionKind.Operations, "2", cancelled.Token); }
    catch (OperationCanceledException) { cancelledDuringAuth = true; }
    Check(cancelledDuringAuth, "request cancellation during policy propagates");
    auth.IgnoreCancellation = true;
    var cancelledDuringSource = false;
    try { await h.Get(GroupKind.First, OptionKind.Operations, "2", cancelled.Token); }
    catch (OperationCanceledException) { cancelledDuringSource = true; }
    Check(cancelledDuringSource, "request cancellation during source propagates");
}
Console.WriteLine($"{count} checks passed");

sealed class FakeAuthorization : IOptionAuthorization
{
    public bool Allow; public bool Fail; public bool IgnoreCancellation;
    public FakeAuthorization() => Allow = true;
    public Task<bool> MayRead(GroupKind group, OptionKind option, CancellationToken ct) { if (!IgnoreCancellation) ct.ThrowIfCancellationRequested(); return Fail ? throw new Exception("synthetic policy error") : Task.FromResult(Allow); }
}
sealed class FakeSource : IOptionSource
{
    public OptionKind? Failed; public int Calls; public int Size = 1;
    void Check(OptionKind kind, CancellationToken ct) { ct.ThrowIfCancellationRequested(); Calls++; if (Failed == kind) throw new Exception("synthetic unavailable source"); }
    public Task<IReadOnlyList<MachineClass>> MachineClasses(CancellationToken ct) { Check(OptionKind.MachineClasses, ct); return Task.FromResult<IReadOnlyList<MachineClass>>(Enumerable.Range(0, Size).Select(_ => new MachineClass("DEV-CLASS", null)).ToArray()); }
    public Task<IReadOnlyList<Operation>> Operations(CancellationToken ct) { Check(OptionKind.Operations, ct); return Task.FromResult<IReadOnlyList<Operation>>(Enumerable.Range(0, Size).Select(_ => new Operation("DEV-OP", "DEV" )).ToArray()); }
    public Task<IReadOnlyList<HoldGroup>> HoldGroups(CancellationToken ct) { Check(OptionKind.HoldGroups, ct); return Task.FromResult<IReadOnlyList<HoldGroup>>(Enumerable.Range(0, Size).Select(_ => new HoldGroup("DEV-GROUP", "DEV-NAME", null)).ToArray()); }
}

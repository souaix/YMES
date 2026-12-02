using NpgsqlTypes;
using Ss309SerialRuleRead;

var count = 0;
void Check(bool value, string message) { count++; if (!value) throw new InvalidOperationException(message); }
var permission = new FakePermission();
var factory = new FakeFactory();
Task<ListResponse> List(string? actor = "QA", string? type = "LOTNO", int page = 1, int size = 2, CancellationToken ct = default)
    => CandidateHandler.ListAsync(actor, type, page, size, permission, factory, ct);
Task<DetailResponse> Get(string? actor = "QA", string? type = "LOTNO", string? no = "A", CancellationToken ct = default)
    => CandidateHandler.GetAsync(actor, type, no, permission, factory, ct);
Check((await List(actor: null)).Status == 401 && permission.Calls == 0 && factory.Opens == 0, "anonymous does not query permission or data");
Check((await Get(actor: "OTHER")).Status == 403 && factory.Opens == 0, "denied never opens snapshot");
permission.Fail = true;
Check((await Get()).Status == 503 && factory.Opens == 0, "permission failure closed"); permission.Fail = false;
Check((await List(type: "")).Status == 400 && (await Get(no: " ")).Status == 400, "empty keys");
Check((await Get(type: new string('x', 51))).Status == 400 && (await Get(no: "\ud800")).Status == 400
    && (await Get(no: "\udc00")).Status == 400 && (await Get(no: "x\0y")).Status == 400, "invalid key format");
Check((await List(page: 0)).Status == 400 && (await List(page: 100001)).Status == 400
    && (await List(size: 0)).Status == 400 && (await List(size: 101)).Status == 400, "pagination bounds");
Check(factory.Opens == 0, "invalid request does not open source");
var p1 = await List(); var p2 = await List(page: 2);
Check(p1.Status == 200 && p1.Rows!.Select(x => x.SerialTypeNo).SequenceEqual(new[] { "A", "B" }), "first page sorted");
Check(p2.Rows!.Select(x => x.SerialTypeNo).SequenceEqual(new[] { "C" }), "second page sorted");
Check((await List(type: "missing")).Rows!.Count == 0, "empty list");
Check((await List(page: 100000, size: 100)).Rows!.Count == 0, "maximum offset safe");
Check((await Get(no: "missing")).Status == 404 && factory.LastDetailsCalls == 0, "missing header skips detail");
var empty = await Get(no: "B");
Check(empty.Status == 200 && empty.Rule!.Details.Count == 0, "existing header without details");
var one = await Get();
Check(one.Status == 200 && one.Rule!.Details.Select(d => d.ItemNo).SequenceEqual(new[] { 1m, 2m }), "detail sequence");
Check(one.Rule!.Header.Description is null && one.Rule.Header.DataStamp is null && one.Rule.Header.Reviser is null
    && one.Rule.Details[0].DecimalType is null && one.Rule.Details[0].PadLeft is null, "nullable fields preserved");
Check(factory.LastHeaderCalls == 1 && factory.LastDetailsCalls == 1 && factory.LastDisposed, "single snapshot used and disposed");
factory.MutateAfterHeader = true;
var consistent = await Get();
Check(consistent.Rule!.Header.Description is null && consistent.Rule.Details.Count == 2, "fake snapshot isolated from later mutation");
factory.MutateAfterHeader = false;
factory.ResetLiveDetails();
factory.DetailCountOverride = CandidateHandler.MaximumDetails;
Check((await Get()).Rule!.Details.Count == CandidateHandler.MaximumDetails, "detail limit accepted without truncation");
factory.DetailCountOverride = CandidateHandler.MaximumDetails + 1;
Check((await Get()).Status == 422, "excess details explicitly refused");
factory.DetailCountOverride = null;
factory.Fail = true;
Check((await Get()).Status == 503, "source error sanitized"); factory.Fail = false;
using var cts = new CancellationTokenSource(); cts.Cancel(); var cancelled = false;
try { await Get(ct: cts.Token); } catch (OperationCanceledException) { cancelled = true; }
Check(cancelled, "cancellation propagated");
using (var list = RuleCommands.List(new ListQuery("' OR 1=1--", 3, 25)))
using (var head = RuleCommands.Header("LOTNO", "A%_\\"))
using (var detail = RuleCommands.Details("LOTNO", "A%_\\"))
{
    Check(!list.CommandText.Contains("' OR 1=1--", StringComparison.Ordinal) && !head.CommandText.Contains("A%_\\", StringComparison.Ordinal), "keys never interpolated");
    Check(list.CommandText.Contains("serialtype = @type", StringComparison.Ordinal) && list.CommandText.Contains("ORDER BY serialtypeno COLLATE \"C\"", StringComparison.Ordinal), "list fixed exact key and order");
    Check(list.Parameters["type"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)list.Parameters["type"].Value! == "' OR 1=1--"
        && (int)list.Parameters["limit"].Value! == 25 && (int)list.Parameters["offset"].Value! == 50, "typed list parameters");
    Check(head.Parameters["no"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)head.Parameters["no"].Value! == "A%_\\", "typed exact detail key");
    Check(detail.CommandText.Contains("ORDER BY itemno ASC", StringComparison.Ordinal) && (int)detail.Parameters["limit"].Value! == CandidateHandler.MaximumDetails + 1, "detail ordered and overflow probe");
    Check(list.CommandTimeout == 5 && head.CommandTimeout == 5 && detail.CommandTimeout == 5
        && list.Connection is null && head.Connection is null && detail.Connection is null, "timeout and no DB connection");
}
Console.WriteLine($"PASS {count} SS309 synthetic checks; no listener or database connection.");

sealed class FakePermission : IRulePermission
{
    public int Calls; public bool Fail;
    public Task<bool> CanReadAsync(string actor, CancellationToken token) { Calls++; token.ThrowIfCancellationRequested(); if (Fail) throw new InvalidOperationException(); return Task.FromResult(actor == "QA"); }
}
sealed class FakeFactory : IRuleSnapshotFactory
{
    public int Opens; public int LastHeaderCalls; public int LastDetailsCalls; public bool LastDisposed;
    public bool Fail; public bool MutateAfterHeader; public int? DetailCountOverride;
    public RuleDetail[] LiveDetails = SeedDetails();
    private static RuleDetail[] SeedDetails() => [
        new("LOTNO", 2, "SN", 6, 1, null, null, null, null, "A", null, null, null),
        new("LOTNO", 1, "Y2", 2, 1, null, null, null, null, "A", null, null, null),
    ];
    public void ResetLiveDetails() => LiveDetails = SeedDetails();
    public Task<IRuleReadSnapshot> OpenAsync(CancellationToken token)
    {
        Opens++; token.ThrowIfCancellationRequested(); if (Fail) throw new InvalidOperationException();
        LastHeaderCalls = 0; LastDetailsCalls = 0; LastDisposed = false;
        return Task.FromResult<IRuleReadSnapshot>(new Snapshot(this));
    }
    private sealed class Snapshot(FakeFactory owner) : IRuleReadSnapshot
    {
        private readonly RuleHeader[] headers = [
            new("LOTNO", 1, "QA", new DateTime(2026, 1, 1), null, null, null, "C", null),
            new("LOTNO", 1, "QA", new DateTime(2026, 1, 1), null, null, null, "A", null),
            new("LOTNO", 0, "QA", new DateTime(2026, 1, 1), null, null, null, "B", null),
        ];
        private readonly RuleDetail[] details = owner.LiveDetails.Select(row => row with { }).ToArray();
        public Task<IReadOnlyList<RuleHeader>> ListAsync(ListQuery query, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<RuleHeader>>(headers.Where(h => h.SerialType == query.SerialType).OrderBy(h => h.SerialTypeNo, StringComparer.Ordinal).Skip(query.Offset).Take(query.PageSize).ToArray());
        }
        public Task<RuleHeader?> HeaderAsync(string type, string no, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); owner.LastHeaderCalls++;
            var result = headers.FirstOrDefault(h => h.SerialType == type && h.SerialTypeNo == no);
            // A separate future snapshot sees mutation, this object retains its own copies.
            if (owner.MutateAfterHeader) owner.LiveDetails = [];
            return Task.FromResult(result);
        }
        public Task<IReadOnlyList<RuleDetail>> DetailsAsync(string type, string no, int take, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); owner.LastDetailsCalls++;
            if (owner.DetailCountOverride is { } amount)
                return Task.FromResult<IReadOnlyList<RuleDetail>>(Enumerable.Repeat(details[0], Math.Min(amount, take)).ToArray());
            return Task.FromResult<IReadOnlyList<RuleDetail>>(details.Where(d => d.SerialType == type && d.SerialTypeNo == no).OrderBy(d => d.ItemNo).Take(take).ToArray());
        }
        public ValueTask DisposeAsync() { owner.LastDisposed = true; return ValueTask.CompletedTask; }
    }
}

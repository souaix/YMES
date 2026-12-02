using NpgsqlTypes;
using Ss308BinRead;

var count = 0;
void Check(bool value, string label) { count++; if (!value) throw new InvalidOperationException(label); }
var acl = new FakePermission();
var source = new FakeSource();
Task<CandidateResponse> Query(string? actor = "QA", string? search = null, int page = 1, int size = 2, CancellationToken ct = default)
    => CandidateHandler.ReadAsync(actor, search, page, size, acl, source, ct);
Check((await Query(actor: null)).Status == 401 && acl.Calls == 0 && source.Calls == 0, "anonymous before permission/source");
Check((await Query(actor: "OTHER")).Status == 403 && source.Calls == 0, "denied before source");
acl.Fail = true;
Check((await Query()).Status == 503 && source.Calls == 0, "ACL failure closed");
acl.Fail = false;
Check((await Query(page: 0)).Status == 400 && (await Query(page: 100001)).Status == 400, "page limits");
Check((await Query(size: 0)).Status == 400 && (await Query(size: 101)).Status == 400, "page size limits");
Check((await Query(search: new string('a', 11))).Status == 400 && (await Query(search: "a\0b")).Status == 400, "search limits and NUL");
Check((await Query(search: "\ud800")).Status == 400 && (await Query(search: "\udc00")).Status == 400, "unpaired surrogates");
Check(source.Calls == 0, "invalid requests do not read source");
var first = await Query();
var second = await Query(page: 2);
var third = await Query(page: 3);
Check(first.Status == 200 && first.Rows!.Select(x => x.BinNo).SequenceEqual(new[] { "LOW", "A%" }), "first page order");
Check(second.Rows!.Select(x => x.BinNo).SequenceEqual(new[] { "A\\", "A_" }), "equal order C ASCII tie break");
Check(third.Rows!.Select(x => x.BinNo).SequenceEqual(new[] { "NULL" }), "nullable order sorted last");
Check(third.Rows![0].BinOrder is null && third.Rows[0].DataStamp is null && third.Rows[0].Creator is null
    && third.Rows[0].CreateDate is null && third.Rows[0].Reviser is null && third.Rows[0].ReviseDate is null, "nulls preserved");
Check(first.Rows![0].BinOrder == 1m && first.Rows[0].DataStamp == 3m, "numeric values preserved");
Check((await Query(search: "%")).Rows!.Single().BinNo == "A%", "percent literal");
Check((await Query(search: "_")).Rows!.Single().BinNo == "A_", "underscore literal");
Check((await Query(search: "\\")).Rows!.Single().BinNo == "A\\", "backslash literal");
Check((await Query(search: "low")).Rows!.Single().BinNo == "LOW", "ASCII case folding");
Check((await Query(search: "' OR 1=1--")).Rows!.Count == 0, "SQL-like value literal");
Check((await Query(search: new string('a', 10))).Status == 200 && (await Query(search: "\U0001F642")).Status == 200, "max and non-BMP search accepted");
Check((await Query(page: 100000, size: 100)).Rows!.Count == 0, "maximum offset safe");
using (var command = BinCommand.Create(new BinQuery("' OR 1=1--", 3, 25)))
{
    Check(!command.CommandText.Contains("' OR 1=1--", StringComparison.Ordinal), "no SQL interpolation");
    Check(command.CommandText.Contains("position(upper(@search) in upper(binno))", StringComparison.Ordinal)
       && command.CommandText.Contains("ORDER BY binorder ASC NULLS LAST, binno COLLATE \"C\"", StringComparison.Ordinal), "fixed ordering and literal search");
    Check(command.Parameters["search"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)command.Parameters["search"].Value! == "' OR 1=1--", "typed search");
    Check(command.Parameters["limit"].NpgsqlDbType == NpgsqlDbType.Integer && (int)command.Parameters["limit"].Value! == 25
       && command.Parameters["offset"].NpgsqlDbType == NpgsqlDbType.Integer && (int)command.Parameters["offset"].Value! == 50, "typed pagination");
    Check(command.CommandTimeout == 5 && command.Connection is null, "timeout and no database");
}
source.Fail = true;
Check((await Query()).Status == 503, "source error sanitized");
source.Fail = false;
using var cts = new CancellationTokenSource(); cts.Cancel();
var cancelled = false;
try { await Query(ct: cts.Token); } catch (OperationCanceledException) { cancelled = true; }
Check(cancelled, "cancellation propagated");
Console.WriteLine($"PASS {count} SS308 synthetic checks; no listener or database connection.");

sealed class FakePermission : IBinPermission
{
    public int Calls; public bool Fail;
    public Task<bool> CanReadAsync(string actor, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic ACL failure");
        return Task.FromResult(actor == "QA");
    }
}
sealed class FakeSource : IBinSource
{
    private readonly BinRow[] rows = [
        new("A_", 2m, 2m, "DEV", null, null, null),
        new("NULL", null, null, null, null, null, null),
        new("A%", 2m, null, null, null, null, null),
        new("LOW", 1m, 3m, "DEV", null, null, null),
        new("A\\", 2m, 0m, null, null, null, null),
    ];
    public int Calls; public bool Fail;
    public Task<IReadOnlyList<BinRow>> ReadAsync(BinQuery query, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic source failure");
        var result = rows.Where(row => row.BinNo.Contains(query.Search, StringComparison.OrdinalIgnoreCase))
            .OrderBy(row => row.BinOrder is null).ThenBy(row => row.BinOrder).ThenBy(row => row.BinNo, StringComparer.Ordinal)
            .Skip(query.Offset).Take(query.PageSize).ToArray();
        return Task.FromResult<IReadOnlyList<BinRow>>(result);
    }
}

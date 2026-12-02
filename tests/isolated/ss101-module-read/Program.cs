using NpgsqlTypes;
using Ss101ModuleRead;

var count = 0;
void Check(bool value, string name)
{
    count++;
    if (!value) throw new InvalidOperationException(name);
}

var permission = new FakePermission();
var source = new FakeSource();
async Task<CandidateResponse> Query(string? actor = "SYNTHETIC", string? search = null, int page = 1, int size = 2)
    => await CandidateHandler.ReadAsync(actor, search, page, size, permission, source);

Check((await Query(actor: null)).Status == 401, "anonymous must fail");
Check(permission.Calls == 0 && source.Calls == 0, "anonymous must not consult ACL or data");
Check((await Query(actor: "OTHER")).Status == 403, "unknown actor denied");
Check(source.Calls == 0, "denied must not read");
permission.Fail = true;
Check((await Query()).Status == 503 && source.Calls == 0, "ACL failure fails closed");
permission.Fail = false;
Check((await Query(page: 0)).Status == 400 && (await Query(size: 101)).Status == 400, "page limits");
Check((await Query(search: new string('A', 11))).Status == 400, "search max");
Check((await Query(search: "A\0B")).Status == 400, "NUL is invalid before provider");
Check((await Query(search: "\ud800")).Status == 400, "unpaired high surrogate is invalid");
Check((await Query(search: "\udc00")).Status == 400, "unpaired low surrogate is invalid");
Check(source.Calls == 0, "invalid request never reads");

var first = await Query();
var second = await Query(page: 2);
Check(first.Status == 200 && first.Rows!.Select(x => x.ModuleNo).SequenceEqual(new[] { "A%", "A\\" }), "first stable page");
Check(second.Status == 200 && second.Rows!.Select(x => x.ModuleNo).SequenceEqual(new[] { "A_", "SYS" }), "second stable page");
Check(first.Rows![0].ModuleOrder == 1.5m && first.Rows[0].DataStamp is null && first.Rows[0].Creator is null
    && first.Rows[0].CreateDate is null && first.Rows[0].Reviser is null && first.Rows[0].ReviseDate is null, "decimal and nullable roundtrip");
Check((await Query(search: "%")).Rows!.Single().ModuleNo == "A%", "percent literal");
Check((await Query(search: "_")).Rows!.Single().ModuleNo == "A_", "underscore literal");
Check((await Query(search: "\\")).Rows!.Single().ModuleNo == "A\\", "backslash literal");
Check((await Query(search: "' OR 1=1--")).Rows!.Count == 0, "SQL-like input remains literal");
Check((await Query(search: "missing")).Rows!.Count == 0, "empty result");

using (var command = ModuleCommand.Create(new ModuleQuery("' OR 1=1--", 3, 25)))
{
    Check(!command.CommandText.Contains("' OR 1=1--", StringComparison.Ordinal), "search not in SQL");
    Check(command.CommandText.Contains("position(@search in moduleno)", StringComparison.Ordinal)
        && command.CommandText.Contains("ORDER BY moduleorder, moduleno COLLATE \"C\"", StringComparison.Ordinal), "fixed search and order");
    Check(command.Parameters["search"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)command.Parameters["search"].Value! == "' OR 1=1--", "typed search binding");
    Check(command.Parameters["limit"].NpgsqlDbType == NpgsqlDbType.Integer && (int)command.Parameters["limit"].Value! == 25
        && (int)command.Parameters["offset"].Value! == 50, "typed pagination binding");
    Check(command.CommandTimeout == 5, "bounded query timeout");
    Check(command.Connection is null, "no DB connection");
}
source.Fail = true;
Check((await Query()).Status == 503, "source failure sanitized");
using var cancelled = new CancellationTokenSource();
cancelled.Cancel();
var wasCancelled = false;
try { await CandidateHandler.ReadAsync("SYNTHETIC", "", 1, 2, permission, source, cancelled.Token); }
catch (OperationCanceledException) { wasCancelled = true; }
Check(wasCancelled, "cancel propagates");
Console.WriteLine($"PASS {count} synthetic handler/command checks; no DB or listener.");

sealed class FakePermission : IModulePermission
{
    public int Calls;
    public bool Fail;
    public Task<bool> CanReadAsync(string actor, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic ACL failure");
        return Task.FromResult(actor == "SYNTHETIC");
    }
}
sealed class FakeSource : IModuleSource
{
    private readonly ModuleRow[] rows = [
        new("SYS", 2m, 3m, "DEV", new DateTime(2026, 12, 1), "DEV", null),
        new("A_", 1.5m, 0m, null, null, null, null),
        new("A%", 1.5m, null, null, null, null, null),
        new("A\\", 1.5m, 1m, null, null, null, null),
    ];
    public int Calls;
    public bool Fail;
    public Task<IReadOnlyList<ModuleRow>> ReadAsync(ModuleQuery query, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic provider failure");
        var result = rows.Where(row => row.ModuleNo.Contains(query.Search, StringComparison.Ordinal))
            .OrderBy(row => row.ModuleOrder).ThenBy(row => row.ModuleNo, StringComparer.Ordinal)
            .Skip(query.Offset).Take(query.PageSize).ToArray();
        return Task.FromResult<IReadOnlyList<ModuleRow>>(result);
    }
}

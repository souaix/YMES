using NpgsqlTypes;
using Ss306ComponentPropertyRead;

var count = 0;
void Check(bool condition, string label) { count++; if (!condition) throw new InvalidOperationException(label); }
var permission = new FakePermission();
var source = new FakeSource();
Task<CandidateResponse> Query(string? actor = "QA", string? search = null, int state = 0, int page = 1, int size = 2, CancellationToken cancellationToken = default)
    => CandidateHandler.ReadAsync(actor, search, state, page, size, permission, source, cancellationToken);

Check((await Query(actor: null)).Status == 401 && permission.Calls == 0 && source.Calls == 0, "anonymous blocked before permission/source");
Check((await Query(actor: "OTHER")).Status == 403 && source.Calls == 0, "denied before source");
permission.Fail = true;
Check((await Query()).Status == 503 && source.Calls == 0, "permission failure closed");
permission.Fail = false;
Check((await Query(state: 3)).Status == 400 && (await Query(state: -2)).Status == 400, "state validation");
Check((await Query(page: 0)).Status == 400 && (await Query(page: 100001)).Status == 400, "page validation");
Check((await Query(size: 0)).Status == 400 && (await Query(size: 101)).Status == 400, "page size validation");
Check((await Query(search: new string('a', 21))).Status == 400 && (await Query(search: "a\0b")).Status == 400, "search validation");
Check((await Query(search: "\ud800")).Status == 400 && (await Query(search: "\udc00")).Status == 400, "unpaired UTF-16 surrogates rejected");
Check(source.Calls == 0, "invalid parameters never read source");
var first = await Query();
var second = await Query(page: 2);
Check(first.Status == 200 && first.Rows!.Select(x => x.PropertyNo).SequenceEqual(new[] { "A%", "A\\" }), "page one stable order");
Check(second.Status == 200 && second.Rows!.Select(x => x.PropertyNo).SequenceEqual(new[] { "A_", "CASE" }), "page two stable order");
Check((await Query(search: "%")).Rows!.Single().PropertyNo == "A%", "percent literal");
Check((await Query(search: "_")).Rows!.Single().PropertyNo == "A_", "underscore literal");
Check((await Query(search: "\\")).Rows!.Single().PropertyNo == "A\\", "backslash literal");
Check((await Query(search: "case")).Rows!.Single().PropertyNo == "CASE", "ASCII case-insensitive search");
Check((await Query(search: "' OR 1=1--")).Rows!.Count == 0, "SQL-like value remains literal");
Check((await Query(search: new string('a', 20))).Status == 200, "maximum search accepted");
Check((await Query(search: "\U0001F642")).Status == 200, "well-formed non-BMP search accepted");
Check((await Query(state: -1)).Rows!.Single().PropertyNo == "OLD", "unused state");
Check((await Query(state: 1)).Rows!.Single().PropertyNo == "PENDING", "pending state");
Check((await Query(state: 2)).Rows!.Single().PropertyNo == "ACTIVE", "active state");
var nullable = first.Rows![0];
Check(nullable.PropertyName is null && nullable.TableName is null && nullable.FieldName is null && nullable.Description is null
    && nullable.UpdateType is null && nullable.DataStamp is null && nullable.Creator is null && nullable.CreateDate is null
    && nullable.Reviser is null && nullable.ReviseDate is null, "nullable values retained");
Check(nullable.DataType == 1m && nullable.TransferType == 0m && nullable.TableType == 0m && nullable.IssueState == 0m, "numeric fields retained");
Check((await Query(page: 100000, size: 100)).Rows!.Count == 0, "largest offset is safe and empty");
using (var command = PropertyCommand.Create(new PropertyQuery("' OR 1=1--", -1, 3, 25)))
{
    Check(!command.CommandText.Contains("' OR 1=1--", StringComparison.Ordinal), "no interpolated SQL");
    Check(command.CommandText.Contains("position(upper(@search) in upper(propertyno))", StringComparison.Ordinal)
        && command.CommandText.Contains("ORDER BY propertyno COLLATE \"C\"", StringComparison.Ordinal), "fixed search and ordering");
    Check(command.Parameters["search"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)command.Parameters["search"].Value! == "' OR 1=1--", "search binding");
    Check(command.Parameters["state"].NpgsqlDbType == NpgsqlDbType.Numeric && (decimal)command.Parameters["state"].Value! == -1m, "numeric state binding");
    Check(command.Parameters["limit"].NpgsqlDbType == NpgsqlDbType.Integer && (int)command.Parameters["limit"].Value! == 25
        && command.Parameters["offset"].NpgsqlDbType == NpgsqlDbType.Integer && (int)command.Parameters["offset"].Value! == 50, "pagination binding");
    Check(command.CommandTimeout == 5 && command.Connection is null, "timeout and no connection");
}
source.Fail = true;
Check((await Query()).Status == 503, "source error sanitized");
source.Fail = false;
using var cts = new CancellationTokenSource();
cts.Cancel();
var cancelled = false;
try { await Query(cancellationToken: cts.Token); } catch (OperationCanceledException) { cancelled = true; }
Check(cancelled, "cancel propagation");
Console.WriteLine($"PASS {count} SS306 synthetic handler/command checks; no listener or DB connection.");

sealed class FakePermission : IPropertyPermission
{
    public int Calls;
    public bool Fail;
    public Task<bool> CanReadAsync(string actor, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic ACL failure");
        return Task.FromResult(actor == "QA");
    }
}
sealed class FakeSource : IPropertySource
{
    private readonly PropertyRow[] rows = [
        new("A_", "underline", 1m, 0m, 0m, null, null, null, 0m, 0m, 2m, "DEV", null, null, null),
        new("A%", null, 1m, 0m, 0m, null, null, null, 0m, null, null, null, null, null, null),
        new("A\\", "slash", 0m, 0m, 1m, "T", "F", "D", 0m, 1m, 1m, "DEV", null, null, null),
        new("CASE", "case", 1m, 1m, 0m, null, null, null, 0m, 0m, 0m, "DEV", null, null, null),
        new("OLD", "old", 1m, 0m, 0m, null, null, null, -1m, 0m, 0m, "DEV", null, null, null),
        new("PENDING", "pending", 1m, 0m, 0m, null, null, null, 1m, 0m, 0m, "DEV", null, null, null),
        new("ACTIVE", "active", 1m, 0m, 0m, null, null, null, 2m, 0m, 0m, "DEV", null, null, null),
    ];
    public int Calls;
    public bool Fail;
    public Task<IReadOnlyList<PropertyRow>> ReadAsync(PropertyQuery query, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic source failure");
        var found = rows.Where(row => row.IssueState == query.IssueState && row.PropertyNo.Contains(query.Search, StringComparison.OrdinalIgnoreCase))
            .OrderBy(row => row.PropertyNo, StringComparer.Ordinal).Skip(query.Offset).Take(query.PageSize).ToArray();
        return Task.FromResult<IReadOnlyList<PropertyRow>>(found);
    }
}

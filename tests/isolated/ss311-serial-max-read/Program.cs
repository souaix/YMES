using System.Text.Json;
using NpgsqlTypes;
using Ss311SerialMaxRead;

var count = 0;
void Check(bool value, string label) { count++; if (!value) throw new InvalidOperationException(label); }
var permission = new FakePermission();
var source = new FakeSource();
Task<CandidateResponse> Query(string? actor = "QA", string? type = "MONO", string? search = null, int page = 1, int size = 2, CancellationToken ct = default)
    => CandidateHandler.ListAsync(actor, type, search, page, size, permission, source, ct);
Check((await Query(actor: null)).Status == 401 && permission.Calls == 0 && source.Calls == 0, "anonymous before permission/source");
Check((await Query(actor: "OTHER")).Status == 403 && source.Calls == 0, "denied before source");
permission.Fail = true; Check((await Query()).Status == 503 && source.Calls == 0, "permission failure closed"); permission.Fail = false;
Check((await Query(type: "INVALID")).Status == 400 && (await Query(type: null)).Status == 400, "type whitelist");
Check((await Query(page: 0)).Status == 400 && (await Query(page: 100001)).Status == 400
    && (await Query(size: 0)).Status == 400 && (await Query(size: 101)).Status == 400, "pagination bounds");
Check((await Query(search: new string('a', 51))).Status == 400 && (await Query(search: "a\0b")).Status == 400
    && (await Query(search: "\ud800")).Status == 400 && (await Query(search: "\udc00")).Status == 400, "search bounds and encoding");
Check(source.Calls == 0, "invalid requests never reach source");
var p1 = await Query(); var p2 = await Query(page: 2);
Check(p1.Status == 200 && p1.Rows!.Select(x => x.SerialString).SequenceEqual(new[] { "A%", "A_" }), "first page stable C order");
Check(p2.Rows!.Count == 2 && p2.Rows[0].SerialString == "SAME" && p2.Rows[1].SerialString == "SAME"
    && p2.Rows[0].SerialLength == 4m && p2.Rows[1].SerialLength == 5m, "distinct four-column keys retained and sorted");
Check(p1.Rows![0].MaxSerialNo is null && p1.Rows[0].XxBu is null, "nullable fields retained");
Check(p2.Rows[1].MaxSerialNo == "9999999999999999999" && p2.Rows[1].XxBu == "QA_BU", "19-digit precision and field mapping");
var json = JsonSerializer.Serialize(p2.Rows[1]);
Check(json.Contains("\"MaxSerialNo\":\"9999999999999999999\"", StringComparison.Ordinal), "large number serialized as JSON string");
Check(MaxValue.ToExactString(9007199254740993m) == "9007199254740993" && MaxValue.ToExactString(-9999999999999999999m) == "-9999999999999999999"
    && MaxValue.ToExactString(null) is null, "exact conversion limits");
var rejectedFraction = false; var rejectedOverflow = false;
try { MaxValue.ToExactString(1.5m); } catch (ArgumentOutOfRangeException) { rejectedFraction = true; }
try { MaxValue.ToExactString(10000000000000000000m); } catch (ArgumentOutOfRangeException) { rejectedOverflow = true; }
Check(rejectedFraction && rejectedOverflow, "malformed numeric values rejected, not rounded");
Check((await Query(search: "%")).Rows!.Single().SerialString == "A%" && (await Query(search: "_")).Rows!.Single().SerialString == "A_", "wildcards literal");
Check((await Query(search: "' OR 1=1--")).Rows!.Count == 0, "SQL-like string literal");
Check((await Query(search: new string('a', 50))).Status == 200 && (await Query(search: "\U0001F642")).Status == 200, "max and non-BMP inputs accepted");
Check((await Query(type: "LOTNO")).Rows!.Single().SerialType == "LOTNO" && (await Query(type: "ERFNO")).Rows!.Count == 0
    && (await Query(type: "COMPONENTNO")).Rows!.Count == 0, "all four permitted types");
Check((await Query(page: 100000, size: 100)).Rows!.Count == 0, "max offset safe");
using (var command = MaxCommand.Create(new MaxQuery("MONO", "' OR 1=1--", 3, 25)))
{
    Check(!command.CommandText.Contains("' OR 1=1--", StringComparison.Ordinal), "no interpolated SQL");
    Check(command.CommandText.Contains("serialtype = @type", StringComparison.Ordinal) && command.CommandText.Contains("position(@search in serialstring)", StringComparison.Ordinal)
        && command.CommandText.Contains("ORDER BY serialstring COLLATE \"C\", seriallength, decimaltype", StringComparison.Ordinal), "fixed SQL and four-key ordering");
    Check(command.Parameters["type"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)command.Parameters["type"].Value! == "MONO"
        && command.Parameters["search"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)command.Parameters["search"].Value! == "' OR 1=1--", "typed inputs");
    Check(command.Parameters["limit"].NpgsqlDbType == NpgsqlDbType.Integer && (int)command.Parameters["limit"].Value! == 25
        && command.Parameters["offset"].NpgsqlDbType == NpgsqlDbType.Integer && (int)command.Parameters["offset"].Value! == 50, "typed paging");
    Check(command.CommandTimeout == 5 && command.Connection is null, "timeout and no database connection");
}
source.Fail = true; Check((await Query()).Status == 503, "source error sanitized"); source.Fail = false;
using var cts = new CancellationTokenSource(); cts.Cancel(); var cancelled = false;
try { await Query(ct: cts.Token); } catch (OperationCanceledException) { cancelled = true; }
Check(cancelled, "cancellation propagated");
Console.WriteLine($"PASS {count} SS311 synthetic checks; no listener, DB connection or counter writes.");

sealed class FakePermission : IMaxPermission
{
    public int Calls; public bool Fail;
    public Task<bool> CanReadAsync(string actor, CancellationToken token) { Calls++; token.ThrowIfCancellationRequested(); if (Fail) throw new InvalidOperationException(); return Task.FromResult(actor == "QA"); }
}
sealed class FakeSource : IMaxSource
{
    private readonly (string Type, string Text, decimal Length, decimal Base, decimal? Max, string? Bu)[] data = [
        ("MONO", "SAME", 5m, 1m, 9999999999999999999m, "QA_BU"),
        ("MONO", "A_", 6m, 1m, 100m, null),
        ("MONO", "SAME", 4m, 2m, 9007199254740993m, null),
        ("MONO", "A%", 6m, 1m, null, null),
        ("LOTNO", "LOT", 4m, 1m, 1m, null),
    ];
    public int Calls; public bool Fail;
    public Task<IReadOnlyList<MaxRow>> ReadAsync(MaxQuery query, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested(); if (Fail) throw new InvalidOperationException();
        var result = data.Where(row => row.Type == query.SerialType && row.Text.Contains(query.Search, StringComparison.Ordinal))
            .OrderBy(row => row.Text, StringComparer.Ordinal).ThenBy(row => row.Length).ThenBy(row => row.Base)
            .Skip(query.Offset).Take(query.PageSize)
            .Select(row => new MaxRow(row.Type, row.Text, row.Length, row.Base, MaxValue.ToExactString(row.Max), row.Bu)).ToArray();
        return Task.FromResult<IReadOnlyList<MaxRow>>(result);
    }
}

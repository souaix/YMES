using NpgsqlTypes;
using Wpp06BumpMapRead;

var checks = 0;
void Check(bool condition, string name) { checks++; if (!condition) throw new InvalidOperationException(name); }
var acl = new SyntheticPermission();
var source = new SyntheticSource();
var start = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
var end = new DateTime(2026, 12, 1, 23, 59, 59, DateTimeKind.Unspecified);
Task<CandidateResponse> Query(string? actor = "SYNTHETIC", ReadMode mode = ReadMode.State, string? prefix = "L",
    DateTime? from = null, DateTime? to = null, int page = 1, int size = 2, CancellationToken token = default)
    => CandidateHandler.ReadAsync(actor, mode, prefix, from, to, page, size, acl, source, token);

Check((await Query(actor: null)).Status == 401 && acl.Calls == 0 && source.Calls == 0, "anonymous fails before lookup");
Check((await Query(actor: "OTHER")).Status == 403 && source.Calls == 0, "unknown principal denied");
acl.DenyHistory = true;
Check((await Query(mode: ReadMode.History)).Status == 403 && source.Calls == 0, "scope denied");
acl.DenyHistory = false;
acl.Fail = true;
Check((await Query()).Status == 503 && source.Calls == 0, "failed ACL is closed");
acl.Fail = false;
Check((await Query(mode: (ReadMode)123)).Status == 400, "unknown mode rejected");
Check((await Query(prefix: null)).Status == 400 && (await Query(prefix: " ")).Status == 400, "unbounded and blank rejected");
Check((await Query(prefix: new string('a', 51))).Status == 400, "prefix bound");
Check((await Query(prefix: "L\0A")).Status == 400, "NUL prefix rejected");
Check((await Query(prefix: "L\ud800")).Status == 400 && (await Query(prefix: "L\udc00")).Status == 400, "unpaired surrogate rejected");
Check((await Query(page: 0)).Status == 400 && (await Query(size: 101)).Status == 400, "page bounds");
Check((await Query(prefix: null, from: start)).Status == 400, "incomplete time range");
Check((await Query(from: end, to: start)).Status == 400, "reversed range");
Check((await Query(from: start, to: start.AddDays(31).AddSeconds(1))).Status == 400, "range bound");
Check((await Query(from: DateTime.SpecifyKind(start, DateTimeKind.Utc), to: end)).Status == 400, "timezone must be unspecified");
Check((await Query(from: start.AddTicks(1), to: end)).Status == 400, "second boundary validated");
Check(source.Calls == 0, "invalid request never reads");

var page1 = await Query(prefix: "L", size: 2);
var page2 = await Query(prefix: "L", page: 2, size: 2);
Check(page1.Status == 200 && page1.Rows!.Select(x => x.WaferLot).SequenceEqual(new[] { "L%", "LOT" }), "state stable first page");
Check(page2.Status == 200 && page2.Rows!.Select(x => x.WaferLot).SequenceEqual(new[] { "L\\", "L_" }), "state stable second page");
Check((await Query(prefix: "L%")).Rows!.Single().WaferLot == "L%", "percent is literal");
Check((await Query(prefix: "l%")).Rows!.Count == 0, "fake source is case sensitive");
Check((await Query(prefix: "L_")).Rows!.Single().WaferLot == "L_", "underscore is literal");
Check((await Query(prefix: "L\\")).Rows!.Single().WaferLot == "L\\", "backslash is literal");
Check((await Query(prefix: "L' OR 1=1--")).Rows!.Count == 0, "SQL-looking prefix is literal");
Check((await Query(prefix: "晶圓")).Rows!.Single().WaferLot == "晶圓", "Unicode prefix preserved");
Check((await Query(prefix: "\U0001f642")).Status == 200, "valid supplementary prefix accepted");
var timed = await Query(mode: ReadMode.History, prefix: null, from: start, to: end, size: 100);
Check(timed.Rows!.Count == 2 && timed.Rows[0].UploadDate == start && timed.Rows[1].UploadDate == end, "history start/end inclusive");
var inter = await Query(mode: ReadMode.History, prefix: "L%", from: start, to: end, size: 100);
Check(inter.Rows!.Count == 2 && inter.Rows.All(x => x.WaferLot == "L%"), "prefix/time intersect");
Check(typeof(BumpRow).GetProperties().Select(p => p.Name).SequenceEqual(new[] { "WaferLot", "WaferId", "FileName", "UploadUserNo", "UploadDate" }), "only five output fields");

foreach (var mode in new[] { ReadMode.State, ReadMode.History })
{
    using var command = BumpCommand.Create(new(mode, "L%_\\", start, end, 3, 20));
    Check(command.Connection is null && command.CommandTimeout == 5, "disconnected command and timeout");
    Check(!command.CommandText.Contains("L%_\\", StringComparison.Ordinal)
        && command.CommandText.Contains("@prefix COLLATE \"C\" = '' COLLATE \"C\"", StringComparison.Ordinal)
        && command.CommandText.Contains("left(waferlot, char_length(@prefix)) COLLATE \"C\" = @prefix COLLATE \"C\"", StringComparison.Ordinal), "bound literal prefix with explicit collation");
    Check(command.Parameters["prefix"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)command.Parameters["prefix"].Value! == "L%_\\", "prefix parameter");
    Check(command.Parameters["from"].NpgsqlDbType == NpgsqlDbType.Timestamp && (DateTime)command.Parameters["from"].Value! == start
        && (DateTime)command.Parameters["to"].Value! == end, "typed dates");
    Check((int)command.Parameters["limit"].Value! == 20 && (int)command.Parameters["offset"].Value! == 40, "bound pagination");
    Check(command.CommandText.Contains(mode == ReadMode.State ? "tbl_pwipbumpmapfilestate" : "tbl_pwipbumpmapfilelog", StringComparison.Ordinal), "closed relation selection");
    Check(!command.CommandText.Contains("filepath", StringComparison.OrdinalIgnoreCase), "no file path selection");
}
using (var command = BumpCommand.Create(new(ReadMode.State, "L", null, null, 1, 50)))
    Check(command.Parameters["from"].Value == DBNull.Value && command.Parameters["to"].Value == DBNull.Value, "typed null dates");
source.Fail = true;
Check((await Query()).Status == 503, "source failure sanitized");
using var cancellation = new CancellationTokenSource(); cancellation.Cancel();
var cancelled = false;
try { await Query(token: cancellation.Token); } catch (OperationCanceledException) { cancelled = true; }
Check(cancelled, "cancellation propagated");
acl.IgnoreCancellation = true;
cancelled = false;
try { await Query(token: cancellation.Token); } catch (OperationCanceledException) { cancelled = true; }
Check(cancelled, "source cancellation propagated");
Console.WriteLine($"PASS {checks} synthetic handler/command checks; no DB or listener.");

sealed class SyntheticPermission : IFakePermission
{
    public int Calls;
    public bool Fail;
    public bool DenyHistory;
    public bool IgnoreCancellation;
    public Task<bool> CanReadAsync(string actor, ReadMode mode, CancellationToken token)
    {
        Calls++; if (!IgnoreCancellation) token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic ACL failure");
        return Task.FromResult(actor == "SYNTHETIC" && Enum.IsDefined(mode) && (!DenyHistory || mode != ReadMode.History));
    }
}
sealed class SyntheticSource : IBumpSource
{
    private static readonly DateTime DayStart = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
    private static readonly BumpRow[] State = [
        new("L_", 1, "under.txt", "DEV", DayStart), new("L%", 1, "percent.txt", "DEV", DayStart),
        new("L\\", 1, "slash.txt", "DEV", DayStart), new("LOT", 2, "file.txt", "DEV", DayStart),
        new("晶圓", 1, "unicode.txt", "DEV", DayStart),
    ];
    private static readonly BumpRow[] History = [
        new("L%", 1, "early.txt", "DEV", DayStart), new("L%", 1, "late.txt", "DEV", DayStart.AddHours(23).AddMinutes(59).AddSeconds(59)),
        new("L%", 1, "fraction.txt", "DEV", DayStart.AddDays(1).AddTicks(-1)),
        new("L%", 1, "next.txt", "DEV", DayStart.AddDays(1)),
    ];
    public int Calls;
    public bool Fail;
    public Task<IReadOnlyList<BumpRow>> ReadAsync(ReadQuery query, CancellationToken token)
    {
        Calls++; token.ThrowIfCancellationRequested();
        if (Fail) throw new InvalidOperationException("synthetic source failure");
        var rows = (query.Mode == ReadMode.State ? State : History)
            .Where(row => row.WaferLot.StartsWith(query.Prefix, StringComparison.Ordinal)
                && (!query.From.HasValue || row.UploadDate >= query.From)
                && (!query.To.HasValue || row.UploadDate <= query.To))
            .OrderBy(row => row.WaferLot, StringComparer.Ordinal).ThenBy(row => row.WaferId).ThenBy(row => row.UploadDate)
            .Skip(query.Offset).Take(query.PageSize).ToArray();
        return Task.FromResult<IReadOnlyList<BumpRow>>(rows);
    }
}

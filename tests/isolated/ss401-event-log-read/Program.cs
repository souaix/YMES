using NpgsqlTypes;
using Ss401EventLogRead;
using EventHandler = Ss401EventLogRead.EventHandler;

var permission = new FakePermission();
var source = new FakeSource();
var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
var end = start.AddDays(1);
var checks = 0;
void Check(bool value, string label) { if (!value) throw new InvalidOperationException(label); checks++; }
Task<EventResponse> Query(string? actor = "QA", DateTime? from = null, DateTime? to = null,
    string? user = null, string? service = null, string? field = null, string? prefix = null, CancellationToken ct = default) =>
    EventHandler.ListAsync(actor, from ?? start, to ?? end, user, service, field, prefix, permission, source, ct);

Check((await Query(actor: null)).Status == 401 && permission.Calls == 0 && source.Calls == 0, "anonymous denied");
Check((await Query(actor: "NO")).Status == 403 && source.Calls == 0, "ACL denied before source");
permission.Fail = true; Check((await Query()).Status == 503 && source.Calls == 0, "ACL error closed"); permission.Fail = false;
Check((await EventHandler.ListAsync("QA", null, end, null, null, null, null, permission, source)).Status == 400, "date required");
Check((await Query(from: end, to: start)).Status == 400 && (await Query(to: start.AddDays(31).AddTicks(1))).Status == 400, "range validation");
Check((await Query(from: DateTime.SpecifyKind(start, DateTimeKind.Utc))).Status == 400, "timezone must be explicitly mapped");
Check((await Query(user: new string('x', 11))).Status == 400 && (await Query(service: new string('x', 31))).Status == 400 &&
      (await Query(field: new string('x', 1001))).Status == 400 && (await Query(prefix: "\0")).Status == 400, "input lengths and NUL");
Check((await Query(prefix: "\ud800")).Status == 400 && (await Query(prefix: "\udc00")).Status == 400, "malformed UTF16");
Check(source.Calls == 0, "invalid queries do not reach source");
var all = await Query();
Check(all.Status == 200 && all.Rows!.Count == 5, "bounded read success");
Check(all.Rows!.Count(r => r.UserId == "A" && r.RecordDate == start && r.ServiceName == "S") == 2, "same-second duplicate rows retained");
Check(all.Rows!.Any(r => r.Description is null && r.KeyField is null && r.KeyValue is null && r.ComputerName is null), "nullable fields retained");
Check(all.Rows!.Any(r => r.RecordDate == start) && all.Rows!.Any(r => r.RecordDate == end), "inclusive time boundaries");
Check((await Query(user: "A", service: "S", field: "F")).Rows!.Count == 2, "exact filters");
Check((await Query(prefix: "%_")).Rows!.Single().KeyValue == "%_literal", "prefix wildcard characters are literal");
Check((await Query(prefix: "🙂")).Rows!.Single().KeyValue == "🙂value", "non-BMP prefix");
Check((await Query(prefix: "' OR 1=1--")).Rows!.Count == 0, "SQL-like input is literal");
Check((await Query(to: start.AddDays(31))).Status == 200, "31 day upper boundary allowed");
source.Mode = "100"; Check((await Query()).Rows!.Count == 100, "cap accepts exactly 100");
source.Mode = "101"; var capped = await Query(); Check(capped.Status == 413 && capped.Rows is null, "overflow denied without partial data");
source.Mode = "large"; var large = await Query(); Check(large.Status == 413 && large.Rows is null, "oversized text denied");
source.Mode = "error"; Check((await Query()).Status == 503, "source failure sanitized"); source.Mode = "normal";
using (var cmd = EventCommand.Create(new EventQuery(start, end, "' OR 1=1--", "S", "F", "%_")))
{
    Check(!cmd.CommandText.Contains("' OR 1=1--", StringComparison.Ordinal) && cmd.CommandText.Contains("left(keyvalue, char_length(@prefix)) = @prefix", StringComparison.Ordinal), "fixed SQL and literal prefix");
    Check(cmd.Parameters["user"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)cmd.Parameters["user"].Value! == "' OR 1=1--" &&
          cmd.Parameters["prefix"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)cmd.Parameters["prefix"].Value! == "%_", "typed search parameters");
    Check(cmd.Parameters["from"].NpgsqlDbType == NpgsqlDbType.Timestamp && cmd.Parameters["limit"].NpgsqlDbType == NpgsqlDbType.Integer &&
          (int)cmd.Parameters["limit"].Value! == 101 && cmd.Connection is null && cmd.CommandTimeout == 5, "typed dates and fixed cap, no connection");
}
using var cts = new CancellationTokenSource(); cts.Cancel(); var cancelled = false;
try { await Query(ct: cts.Token); } catch (OperationCanceledException) { cancelled = true; }
Check(cancelled, "caller cancellation propagates");
Console.WriteLine($"PASS {checks} SS401 synthetic checks; no listener or database connection.");

sealed class FakePermission : IPermission
{
    public int Calls; public bool Fail;
    public Task<bool> CanReadAsync(string actor, CancellationToken ct) { Calls++; ct.ThrowIfCancellationRequested(); if (Fail) throw new InvalidOperationException(); return Task.FromResult(actor == "QA"); }
}
sealed class FakeSource : IEventSource
{
    public int Calls; public string Mode = "normal";
    private static readonly DateTime T = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
    private readonly EventRow[] rows = [
        new("A", T, "S", "synthetic-1", "F", "%_literal", null),
        new("A", T, "S", "synthetic-2", "F", "ABC", "PC"),
        new("B", T.AddHours(2), "S2", null, null, null, null),
        new("B", T.AddHours(3), "S2", "text", "F2", "🙂value", null),
        new("C", T.AddDays(1), "S3", "end", null, "END", null),
    ];
    public Task<IReadOnlyList<EventRow>> ReadAsync(EventQuery q, CancellationToken ct)
    {
        Calls++; ct.ThrowIfCancellationRequested();
        if (Mode == "error") throw new InvalidOperationException("synthetic");
        if (Mode == "large") return Task.FromResult<IReadOnlyList<EventRow>>([rows[0] with { Description = new string('x', EventHandler.MaxTextBytes + 1) }]);
        if (Mode == "100" || Mode == "101") return Task.FromResult<IReadOnlyList<EventRow>>(Enumerable.Repeat(rows[0], int.Parse(Mode)).ToArray());
        return Task.FromResult<IReadOnlyList<EventRow>>(rows.Where(r => r.RecordDate >= q.From && r.RecordDate <= q.To &&
            (q.UserId == "" || r.UserId == q.UserId) && (q.ServiceName == "" || r.ServiceName == q.ServiceName) &&
            (q.KeyField == "" || r.KeyField == q.KeyField) && (q.Prefix == "" || (r.KeyValue?.StartsWith(q.Prefix, StringComparison.Ordinal) ?? false)))
            .OrderBy(r => r.RecordDate).Take(EventHandler.MaxRows + 1).ToArray());
    }
}

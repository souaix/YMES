using System.Data;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;

namespace Ss401EventReadHttpPg;

public sealed record EventRow(string UserId, DateTime RecordDate, string ServiceName,
    string? Description, string? KeyField, string? KeyValue, string? ComputerName);
public sealed record EventQuery(DateTime From, DateTime To, string UserId, string ServiceName, string KeyField, string Prefix);
public sealed record EventBatch(bool Exceeded, IReadOnlyList<EventRow> Rows);
public sealed record EventResult(int Status, byte[]? Json = null);
public enum EventAccess { Denied, Full }
public interface IEventPermission { Task<EventAccess> AuthorizeFullAsync(string actor, CancellationToken ct); }
public interface IEventSource { Task<EventBatch> ReadAsync(EventQuery query, CancellationToken ct); }

public static class EventReadHandler
{
    public const int MaxRows = 100;
    public const int MaxTextBytes = 128 * 1024;
    public const int MaxJsonBytes = 512 * 1024;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public static async Task<EventResult> ReadAsync(string? actor, string? from, string? to,
        string? user, string? service, string? field, string? prefix,
        Func<IEventPermission?> permissionFactory, Func<IEventSource?> sourceFactory, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            ct.ThrowIfCancellationRequested();
            var gate = permissionFactory();
            if (gate is null) return new(503);
            if (await gate.AuthorizeFullAsync(actor, ct) != EventAccess.Full) return new(403);
            if (!Date(from, out var start) || !Date(to, out var end) || start > end || end-start > TimeSpan.FromDays(31) ||
                !Valid(user, 10) || !Valid(service, 30) || !Valid(field, 1000) || !Valid(prefix, 1000)) return new(400);
            ct.ThrowIfCancellationRequested();
            var source = sourceFactory();
            if (source is null) return new(503);
            var result = await source.ReadAsync(new EventQuery(start, end, user ?? "", service ?? "", field ?? "", prefix ?? ""), ct);
            if (result.Exceeded || result.Rows.Count > MaxRows) return new(413);
            long bytes = 0;
            foreach (var row in result.Rows)
                foreach (var value in new[] { row.UserId, row.ServiceName, row.Description, row.KeyField, row.KeyValue, row.ComputerName })
                    if (value is not null && (bytes += Encoding.UTF8.GetByteCount(value)) > MaxTextBytes) return new(413);
            var json = JsonSerializer.SerializeToUtf8Bytes(result.Rows, JsonOptions);
            if (json.Length > MaxJsonBytes) return new(413);
            return new(200, json);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool Date(string? value, out DateTime date) =>
        DateTime.TryParseExact(value, ["yyyy-MM-dd'T'HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF"],
            CultureInfo.InvariantCulture, DateTimeStyles.None, out date) && date.Kind == DateTimeKind.Unspecified;
    private static bool Valid(string? value, int max)
    {
        if (value is null) return true;
        if (value.Length > max || value.Contains('\0')) return false;
        for (var i = 0; i < value.Length; i++) {
            if (char.IsHighSurrogate(value[i])) { if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false; }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}

public static class EventSql
{
    private const string Filter = """
        FROM "YMES".tblsyseventlog
        WHERE userid IS NOT NULL AND recorddate >= @from AND recorddate <= @to
          AND (@user = '' OR userid = @user)
          AND (@service = '' OR servicename = @service)
          AND (@field = '' OR keyfield = @field)
          AND (@prefix = '' OR left(keyvalue, char_length(@prefix)) = @prefix)
        ORDER BY recorddate LIMIT @limit
        """;
    public static NpgsqlCommand Preflight(EventQuery query) => Command("""
        SELECT count(*), COALESCE(sum(bytes),0)
        FROM (SELECT COALESCE(octet_length(userid),0)::bigint + COALESCE(octet_length(servicename),0)::bigint
          + COALESCE(octet_length(description),0)::bigint + COALESCE(octet_length(keyfield),0)::bigint
          + COALESCE(octet_length(keyvalue),0)::bigint + COALESCE(octet_length(computername),0)::bigint AS bytes
        """ + "\n" + Filter + ") limited", query);
    public static NpgsqlCommand Rows(EventQuery query) => Command("""
        SELECT userid, recorddate, servicename, description, keyfield, keyvalue, computername
        """ + "\n" + Filter, query);
    private static NpgsqlCommand Command(string sql, EventQuery query)
    {
        var c = new NpgsqlCommand(sql) { CommandTimeout = 5 };
        c.Parameters.AddWithValue("from", NpgsqlDbType.Timestamp, query.From);
        c.Parameters.AddWithValue("to", NpgsqlDbType.Timestamp, query.To);
        c.Parameters.AddWithValue("user", NpgsqlDbType.Varchar, query.UserId);
        c.Parameters.AddWithValue("service", NpgsqlDbType.Varchar, query.ServiceName);
        c.Parameters.AddWithValue("field", NpgsqlDbType.Varchar, query.KeyField);
        c.Parameters.AddWithValue("prefix", NpgsqlDbType.Varchar, query.Prefix);
        c.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, EventReadHandler.MaxRows + 1);
        return c;
    }
}

// Tests-only hooks coordinate a concurrent write and count whether text materialization was attempted.
public sealed class PostgresEventSource(NpgsqlDataSource ds, Func<CancellationToken,Task>? afterPreflight = null, Action? beforeRead = null) : IEventSource
{
    public async Task<EventBatch> ReadAsync(EventQuery query, CancellationToken ct)
    {
        await using var c = await ds.OpenConnectionAsync(ct);
        await using var t = await c.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        await using (var command = new NpgsqlCommand("SET TRANSACTION READ ONLY", c, t)) await command.ExecuteNonQueryAsync(ct);
        await using (var command = new NpgsqlCommand("SHOW server_encoding", c, t))
            if (!string.Equals((string?)await command.ExecuteScalarAsync(ct), "UTF8", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Unexpected database encoding");
        await using (var check = EventSql.Preflight(query))
        {
            check.Connection = c; check.Transaction = t;
            await using var r = await check.ExecuteReaderAsync(ct);
            if (!await r.ReadAsync(ct)) throw new InvalidOperationException("Missing preflight");
            if (r.GetInt64(0) > EventReadHandler.MaxRows || r.GetDecimal(1) > EventReadHandler.MaxTextBytes) return new(true, []);
        }
        if (afterPreflight is not null) await afterPreflight(ct);
        ct.ThrowIfCancellationRequested();
        beforeRead?.Invoke();
        await using var cmd = EventSql.Rows(query); cmd.Connection = c; cmd.Transaction = t;
        await using var rows = await cmd.ExecuteReaderAsync(ct);
        var result = new List<EventRow>();
        while (await rows.ReadAsync(ct))
            result.Add(new(rows.GetString(0), rows.GetDateTime(1), rows.GetString(2),
                rows.IsDBNull(3)?null:rows.GetString(3), rows.IsDBNull(4)?null:rows.GetString(4),
                rows.IsDBNull(5)?null:rows.GetString(5), rows.IsDBNull(6)?null:rows.GetString(6)));
        return new(false, result);
    }
}

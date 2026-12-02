using Npgsql;
using NpgsqlTypes;
using System.Text;

namespace Ss401EventLogRead;

// Isolated candidate only: no registered endpoint, DB adapter, production ACL or credentials.
public sealed record EventRow(string UserId, DateTime RecordDate, string ServiceName,
    string? Description, string? KeyField, string? KeyValue, string? ComputerName);
public sealed record EventQuery(DateTime From, DateTime To, string UserId, string ServiceName, string KeyField, string Prefix);
public sealed record EventResponse(int Status, IReadOnlyList<EventRow>? Rows = null);
public interface IPermission { Task<bool> CanReadAsync(string actor, CancellationToken ct); }
// The source must return at most MaxRows + 1; returning the extra row signals that the complete set exceeds the cap.
public interface IEventSource { Task<IReadOnlyList<EventRow>> ReadAsync(EventQuery query, CancellationToken ct); }

public static class EventHandler
{
    public const int MaxRows = 100;
    public const int MaxTextBytes = 128 * 1024;
    public static async Task<EventResponse> ListAsync(string? actor, DateTime? from, DateTime? to,
        string? userId, string? serviceName, string? keyField, string? prefix,
        IPermission permission, IEventSource source, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, ct)) return new(403);
            if (from is null || to is null || from.Value.Kind != DateTimeKind.Unspecified || to.Value.Kind != DateTimeKind.Unspecified ||
                from > to || to.Value - from.Value > TimeSpan.FromDays(31) ||
                !Valid(userId, 10) || !Valid(serviceName, 30) || !Valid(keyField, 1000) || !Valid(prefix, 1000)) return new(400);
            var rows = await source.ReadAsync(new EventQuery(from.Value, to.Value, userId ?? "", serviceName ?? "", keyField ?? "", prefix ?? ""), ct);
            if (rows.Count > MaxRows) return new(413);
            long bytes = 0;
            foreach (var row in rows)
            {
                foreach (var value in new[] { row.UserId, row.ServiceName, row.Description, row.KeyField, row.KeyValue, row.ComputerName })
                    if (value is not null) bytes += Encoding.UTF8.GetByteCount(value);
                if (bytes > MaxTextBytes) return new(413);
            }
            return new(200, rows);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool Valid(string? input, int max)
    {
        if (input is null) return true;
        if (input.Length > max || input.Contains('\0')) return false;
        for (var i = 0; i < input.Length; i++)
        {
            if (char.IsHighSurrogate(input[i])) { if (++i >= input.Length || !char.IsLowSurrogate(input[i])) return false; }
            else if (char.IsLowSurrogate(input[i])) return false;
        }
        return true;
    }
}

public static class EventCommand
{
    public static NpgsqlCommand Create(EventQuery query)
    {
        var command = new NpgsqlCommand("""
            SELECT userid, recorddate, servicename, description, keyfield, keyvalue, computername
            FROM "YMES".tblsyseventlog
            WHERE recorddate >= @from AND recorddate <= @to
              AND (@user = '' OR userid = @user)
              AND (@service = '' OR servicename = @service)
              AND (@field = '' OR keyfield = @field)
              AND (@prefix = '' OR left(keyvalue, char_length(@prefix)) = @prefix)
            ORDER BY recorddate
            LIMIT @limit
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("from", NpgsqlDbType.Timestamp, query.From);
        command.Parameters.AddWithValue("to", NpgsqlDbType.Timestamp, query.To);
        command.Parameters.AddWithValue("user", NpgsqlDbType.Varchar, query.UserId);
        command.Parameters.AddWithValue("service", NpgsqlDbType.Varchar, query.ServiceName);
        command.Parameters.AddWithValue("field", NpgsqlDbType.Varchar, query.KeyField);
        command.Parameters.AddWithValue("prefix", NpgsqlDbType.Varchar, query.Prefix);
        command.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, EventHandler.MaxRows + 1);
        return command;
    }
}

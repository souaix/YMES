using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Equipment;

// EP202 master access requires both an explicitly registered Function gate and data source.
public sealed record AccessoryTypeMasterRow(string AccessoryType, string? Description, int IssueState,
    string AccessoryCategory, decimal? DataStamp, string? Creator, DateTime? CreateDate,
    string? Reviser, DateTime? ReviseDate);
public sealed record AccessoryTypeMasterQuery(int IssueState, string Search);
public sealed record AccessoryTypeMasterResult(int Status, IReadOnlyList<AccessoryTypeMasterRow>? Rows = null);
public interface IAccessoryTypeMasterPermission { Task<bool> CanReadAsync(string actor, CancellationToken ct); }
public interface IAccessoryTypeMasterSource { Task<IReadOnlyList<AccessoryTypeMasterRow>> ReadAsync(AccessoryTypeMasterQuery query, CancellationToken ct); }

public static class AccessoryTypeMasterHandler
{
    public const int Limit = 500;
    public static async Task<AccessoryTypeMasterResult> ReadAsync(string? actor, int issueState, string? search,
        IAccessoryTypeMasterPermission permission, IAccessoryTypeMasterSource source, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, ct)) return new(403);
            if (issueState is not (-1 or 0 or 1 or 2) || (search?.Length ?? 0) > 50 || !ValidText(search)) return new(400);
            var rows = await source.ReadAsync(new(issueState, search ?? ""), ct);
            return rows.Count > Limit ? new(413) : new(200, rows);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool ValidText(string? text)
    {
        if (text is null) return true;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\0') return false;
            if (char.IsHighSurrogate(text[i])) { if (++i >= text.Length || !char.IsLowSurrogate(text[i])) return false; }
            else if (char.IsLowSurrogate(text[i])) return false;
        }
        return true;
    }
}

public static class AccessoryTypeMasterCommandFactory
{
    public static NpgsqlCommand Create(AccessoryTypeMasterQuery query)
    {
        var command = new NpgsqlCommand("""
            SELECT accessorytype, description, issuestate, accessorycategory, datastamp,
                   creator, createdate, reviser, revisedate
            FROM "YMES".tbleqpaccessorytype
            WHERE issuestate = @state
              AND (@search = '' OR position(upper(@search) in upper(accessorytype)) > 0)
            ORDER BY accessorycategory COLLATE "C", accessorytype COLLATE "C"
            LIMIT 501
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("state", NpgsqlDbType.Integer, query.IssueState);
        command.Parameters.AddWithValue("search", NpgsqlDbType.Varchar, query.Search);
        return command;
    }
}

// Registration must follow verified Function/data authorization and a least-privilege data source.
public sealed class PostgresAccessoryTypeMasterSource(NpgsqlDataSource dataSource) : IAccessoryTypeMasterSource
{
    public async Task<IReadOnlyList<AccessoryTypeMasterRow>> ReadAsync(AccessoryTypeMasterQuery query, CancellationToken ct)
    {
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await using (var guard = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            await guard.ExecuteNonQueryAsync(ct);
        await using var command = AccessoryTypeMasterCommandFactory.Create(query);
        command.Connection = connection;
        command.Transaction = transaction;
        await using var reader = await command.ExecuteReaderAsync(ct);
        var rows = new List<AccessoryTypeMasterRow>();
        while (await reader.ReadAsync(ct))
            rows.Add(new(reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetString(1),
                checked((int)reader.GetDecimal(2)), reader.GetString(3), reader.IsDBNull(4) ? null : reader.GetDecimal(4),
                reader.IsDBNull(5) ? null : reader.GetString(5), reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                reader.IsDBNull(7) ? null : reader.GetString(7), reader.IsDBNull(8) ? null : reader.GetDateTime(8)));
        return rows;
    }
}

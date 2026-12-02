using Npgsql;
using NpgsqlTypes;

namespace Qc405GroupRead;

// Isolated only. A boolean permission is insufficient for a scoped production reader.
public sealed record GroupRow(string GroupNo, string GroupName, string? DepartmentNo, string? Description,
    string? Creator, DateTime? CreateDate, int IssueState, decimal? DataStamp, string? Reviser, DateTime? ReviseDate);
public sealed record ReadQuery(string Search);
public sealed record Result(int Status, IReadOnlyList<GroupRow>? Rows = null);
public interface IPermission { Task<bool> CanReadAsync(string actor, CancellationToken token); }
public interface ISource { Task<IReadOnlyList<GroupRow>> ReadAsync(ReadQuery query, CancellationToken token); }

public static class Handler
{
    public const int Limit = 500;
    public static async Task<Result> ReadAsync(string? actor, string? field, string? search,
        IPermission? permission = null, ISource? source = null, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        if (permission is null || source is null) return new(503);
        try
        {
            if (!await permission.CanReadAsync(actor, token)) return new(403);
            if ((!string.IsNullOrEmpty(field) && !string.Equals(field, "GroupNo", StringComparison.Ordinal)) ||
                (string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(search)) ||
                (search?.Length ?? 0) > 200 || !ValidText(search)) return new(400);
            var rows = await source.ReadAsync(new(search ?? ""), token);
            return rows.Count > Limit ? new(413) : new(200, rows);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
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

public static class CommandFactory
{
    public static NpgsqlCommand Create(ReadQuery query)
    {
        var command = new NpgsqlCommand("""
            SELECT groupno, groupname, departmentno, description, creator, createdate,
                   issuestate, datastamp, reviser, revisedate
            FROM "YMES".tblqcholddispgroupbasis
            WHERE (@search = '' OR position(upper(@search) in upper(groupno)) > 0)
            ORDER BY groupno COLLATE "C"
            LIMIT 501
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("search", NpgsqlDbType.Varchar, query.Search);
        return command;
    }
}

// Not registered or connected. Caller must supply an explicitly authorized data source.
public sealed class PostgresSource(NpgsqlDataSource dataSource) : ISource
{
    public async Task<IReadOnlyList<GroupRow>> ReadAsync(ReadQuery query, CancellationToken token)
    {
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(token);
        await using (var guard = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            await guard.ExecuteNonQueryAsync(token);
        await using var command = CommandFactory.Create(query);
        command.Connection = connection; command.Transaction = transaction;
        await using var reader = await command.ExecuteReaderAsync(token);
        var rows = new List<GroupRow>();
        while (await reader.ReadAsync(token))
            rows.Add(new(reader.GetString(0), reader.GetString(1), Text(reader, 2), Text(reader, 3),
                Text(reader, 4), Time(reader, 5), checked((int)reader.GetDecimal(6)),
                reader.IsDBNull(7) ? null : reader.GetDecimal(7), Text(reader, 8), Time(reader, 9)));
        return rows;
    }
    private static string? Text(NpgsqlDataReader reader, int i) => reader.IsDBNull(i) ? null : reader.GetString(i);
    private static DateTime? Time(NpgsqlDataReader reader, int i) => reader.IsDBNull(i) ? null : reader.GetDateTime(i);
}

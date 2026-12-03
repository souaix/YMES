using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Users;

// Never registered by default. A future gate must cover the source's entire row scope.
public sealed record DepartmentRow(string DepartmentNo, string DepartmentName, string? Description,
    string? Creator, DateTime? CreateDate, int IssueState, string DepartmentSName, string? CostCenter,
    string? ErpNo, int ControlDTConect, int DTConectQty, decimal? DataStamp, string? Reviser, DateTime? ReviseDate);
public sealed record DepartmentQuery(string Search, int? IssueState, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record DepartmentResult(int Status, IReadOnlyList<DepartmentRow>? Rows = null);
public interface IDepartmentReadPermission { Task<bool> CanReadAsync(string actor, CancellationToken ct); }
public interface IDepartmentReadSource { Task<IReadOnlyList<DepartmentRow>> ReadAsync(DepartmentQuery query, CancellationToken ct); }

public static class DepartmentReadHandler
{
    public static async Task<DepartmentResult> ReadAsync(string? actor, string? search, int? issueState, int page, int pageSize,
        IDepartmentReadPermission? permission, IDepartmentReadSource? source, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        if (permission is null || source is null) return new(503);
        try
        {
            if (!await permission.CanReadAsync(actor, ct)) return new(403);
            if (page is < 1 or > 100000 || pageSize is < 1 or > 100 ||
                (issueState is not null && issueState is not (-1 or 0 or 1 or 2)) ||
                (search?.Length ?? 0) > 200 || !ValidText(search)) return new(400);
            return new(200, await source.ReadAsync(new(search ?? "", issueState, page, pageSize), ct));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }

    private static bool ValidText(string? text)
    {
        if (text is null) return true;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\0' || char.IsLowSurrogate(text[i])) return false;
            if (char.IsHighSurrogate(text[i]) && (++i >= text.Length || !char.IsLowSurrogate(text[i]))) return false;
        }
        return true;
    }
}

public static class DepartmentReadCommand
{
    public static NpgsqlCommand Create(DepartmentQuery query)
    {
        var cmd = new NpgsqlCommand("""
            SELECT departmentno,departmentname,description,creator,createdate,issuestate,departmentsname,
                   costcenter,erpno,controldtconect,dtconectqty,datastamp,reviser,revisedate
            FROM "YMES".tblusrdepartmentbasis
            WHERE (@search='' OR position(upper(@search) in upper(departmentno)) > 0)
              AND (@state IS NULL OR issuestate=@state)
            ORDER BY departmentno COLLATE "C" LIMIT @limit OFFSET @offset
            """) { CommandTimeout = 5 };
        cmd.Parameters.AddWithValue("search", NpgsqlDbType.Varchar, query.Search);
        cmd.Parameters.AddWithValue("state", NpgsqlDbType.Numeric, query.IssueState is int value ? (object)(decimal)value : DBNull.Value);
        cmd.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, query.PageSize);
        cmd.Parameters.AddWithValue("offset", NpgsqlDbType.Integer, query.Offset);
        return cmd;
    }
}

public sealed class PostgresDepartmentReadSource(NpgsqlDataSource dataSource) : IDepartmentReadSource
{
    public async Task<IReadOnlyList<DepartmentRow>> ReadAsync(DepartmentQuery query, CancellationToken ct)
    {
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await using (var guard = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction)) await guard.ExecuteNonQueryAsync(ct);
        await using var cmd = DepartmentReadCommand.Create(query); cmd.Connection = connection; cmd.Transaction = transaction;
        await using var r = await cmd.ExecuteReaderAsync(ct); var rows = new List<DepartmentRow>();
        while (await r.ReadAsync(ct)) rows.Add(new(r.GetString(0), r.GetString(1), Text(r,2), Text(r,3), Time(r,4),
            checked((int)r.GetDecimal(5)), r.GetString(6), Text(r,7), Text(r,8), checked((int)r.GetDecimal(9)),
            checked((int)r.GetDecimal(10)), r.IsDBNull(11) ? null : r.GetDecimal(11), Text(r,12), Time(r,13)));
        return rows;
    }
    private static string? Text(NpgsqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
    private static DateTime? Time(NpgsqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetDateTime(i);
}

using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Systems;

// Gate and source are not registered by default; a future gate must authorize the full result scope.
public sealed record BinRow(string BinNo, decimal? BinOrder, decimal? DataStamp,
    string? Creator, DateTime? CreateDate, string? Reviser, DateTime? ReviseDate);
public sealed record BinQuery(string Search, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record CandidateResponse(int Status, IReadOnlyList<BinRow>? Rows = null);
public interface IBinPermission { Task<bool> CanReadAsync(string actor, CancellationToken cancellationToken); }
public interface IBinSource { Task<IReadOnlyList<BinRow>> ReadAsync(BinQuery query, CancellationToken cancellationToken); }
public static class CandidateHandler
{
    public static async Task<CandidateResponse> ReadAsync(string? actor, string? search, int page, int pageSize,
        IBinPermission permission, IBinSource source, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, cancellationToken)) return new(403);
            if (page < 1 || page > 100000 || pageSize < 1 || pageSize > 100 ||
                (search?.Length ?? 0) > 10 || (search?.Contains('\0') ?? false) ||
                (search is not null && !IsWellFormedUtf16(search))) return new(400);
            return new(200, await source.ReadAsync(new BinQuery(search ?? "", page, pageSize), cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool IsWellFormedUtf16(string value)
    {
        for (var i = 0; i < value.Length; i++)
        {
            if (char.IsHighSurrogate(value[i]))
            {
                if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false;
            }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}
public static class BinCommand
{
    public static NpgsqlCommand Create(BinQuery query)
    {
        // Search and NULL placement are candidate choices; Oracle/PG collation parity is unverified.
        var command = new NpgsqlCommand("""
            SELECT binno, binorder, datastamp, creator, createdate, reviser, revisedate
            FROM "YMES".tblsysbin
            WHERE position(upper(@search) in upper(binno)) > 0 OR @search = ''
            ORDER BY binorder ASC NULLS LAST, binno COLLATE "C"
            LIMIT @limit OFFSET @offset
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("search", NpgsqlDbType.Varchar, query.Search);
        command.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, query.PageSize);
        command.Parameters.AddWithValue("offset", NpgsqlDbType.Integer, query.Offset);
        return command;
    }
}

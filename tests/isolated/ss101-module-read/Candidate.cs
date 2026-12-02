using Npgsql;
using NpgsqlTypes;

namespace Ss101ModuleRead;

// Only an isolated proposal. No route registration, identity binding or production DB connection.
public sealed record ModuleRow(string ModuleNo, decimal ModuleOrder, decimal? DataStamp,
    string? Creator, DateTime? CreateDate, string? Reviser, DateTime? ReviseDate);
public sealed record ModuleQuery(string Search, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record CandidateResponse(int Status, IReadOnlyList<ModuleRow>? Rows = null);

public interface IModulePermission
{
    // Test-only abstraction; real implementation must bind actor to server-side identity.
    Task<bool> CanReadAsync(string actor, CancellationToken cancellationToken);
}
public interface IModuleSource
{
    Task<IReadOnlyList<ModuleRow>> ReadAsync(ModuleQuery query, CancellationToken cancellationToken);
}

public static class CandidateHandler
{
    public static async Task<CandidateResponse> ReadAsync(string? actor, string? search, int page, int pageSize,
        IModulePermission permission, IModuleSource source, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, cancellationToken)) return new(403);
            if (page < 1 || page > 100000 || pageSize < 1 || pageSize > 100 || (search?.Length ?? 0) > 10 || !ValidSearch(search))
                return new(400);
            var query = new ModuleQuery(search ?? "", page, pageSize);
            return new(200, await source.ReadAsync(query, cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch { return new(503); } // Sanitized failure; do not leak provider or policy details.
    }

    private static bool ValidSearch(string? search)
    {
        if (search is null) return true;
        for (var i = 0; i < search.Length; i++)
        {
            if (search[i] == '\0') return false;
            if (char.IsHighSurrogate(search[i]))
            {
                if (++i >= search.Length || !char.IsLowSurrogate(search[i])) return false;
            }
            else if (char.IsLowSurrogate(search[i])) return false;
        }
        return true;
    }
}

public static class ModuleCommand
{
    // Contains is an explicit candidate contract, not a claim of Oracle UI parity.
    // POSITION treats %, _ and backslash as literal characters; no user-supplied SQL is interpolated.
    public static NpgsqlCommand Create(ModuleQuery query)
    {
        var cmd = new NpgsqlCommand("""
            SELECT moduleno, moduleorder, datastamp, creator, createdate, reviser, revisedate
            FROM "YMES".tblsysmodule
            WHERE position(@search in moduleno) > 0 OR @search = ''
            ORDER BY moduleorder, moduleno COLLATE "C"
            LIMIT @limit OFFSET @offset
            """);
        cmd.CommandTimeout = 5;
        cmd.Parameters.AddWithValue("search", NpgsqlDbType.Varchar, query.Search);
        cmd.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, query.PageSize);
        cmd.Parameters.AddWithValue("offset", NpgsqlDbType.Integer, query.Offset);
        return cmd;
    }
}

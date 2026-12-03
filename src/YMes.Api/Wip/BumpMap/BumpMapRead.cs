using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip.BumpMap;

// Permission and source are not registered by default; enforce the authorized row scope before reading.
public enum ReadMode { State, History }
public sealed record BumpRow(string WaferLot, decimal WaferId, string FileName, string UploadUserNo, DateTime UploadDate);
public sealed record ReadQuery(ReadMode Mode, string Prefix, DateTime? From, DateTime? To, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record CandidateResponse(int Status, IReadOnlyList<BumpRow>? Rows = null);
public interface IBumpReadPermission { Task<bool> CanReadAsync(string actor, ReadMode mode, CancellationToken token); }
public interface IBumpSource { Task<IReadOnlyList<BumpRow>> ReadAsync(ReadQuery query, CancellationToken token); }

public static class CandidateHandler
{
    public static async Task<CandidateResponse> ReadAsync(string? actor, ReadMode mode, string? prefix,
        DateTime? from, DateTime? to, int page, int size, IBumpReadPermission permission,
        IBumpSource source, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        if (!Enum.IsDefined(mode)) return new(400);
        try
        {
            if (!await permission.CanReadAsync(actor, mode, token)) return new(403);
            if (page < 1 || page > 100000 || size < 1 || size > 100 || (prefix?.Length ?? 0) > 50)
                return new(400);
            if (prefix is not null && !IsValidPrefix(prefix)) return new(400);
            if (prefix is not null && prefix.Length > 0 && string.IsNullOrWhiteSpace(prefix)) return new(400);
            if (from.HasValue != to.HasValue) return new(400);
            if (from.HasValue && (from.Value.Kind != DateTimeKind.Unspecified || to!.Value.Kind != DateTimeKind.Unspecified
                || from.Value.Ticks % TimeSpan.TicksPerSecond != 0 || to.Value.Ticks % TimeSpan.TicksPerSecond != 0
                || from.Value > to.Value || to.Value - from.Value > TimeSpan.FromDays(31))) return new(400);
            if (string.IsNullOrEmpty(prefix) && !from.HasValue) return new(400);
            return new(200, await source.ReadAsync(new(mode, prefix ?? "", from, to, page, size), token));
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }

    private static bool IsValidPrefix(string value)
    {
        for (var i = 0; i < value.Length; i++)
        {
            var current = value[i];
            if (current == '\0' || char.IsLowSurrogate(current)) return false;
            if (!char.IsHighSurrogate(current)) continue;
            if (i + 1 >= value.Length || !char.IsLowSurrogate(value[i + 1])) return false;
            i++;
        }
        return true;
    }
}

public static class BumpCommand
{
    public static NpgsqlCommand Create(ReadQuery query)
    {
        // Relation and ORDER BY come from a closed enum; search, dates and pagination are bound parameters.
        var table = query.Mode switch
        {
            ReadMode.State => "\"YMES\".tbl_pwipbumpmapfilestate",
            ReadMode.History => "\"YMES\".tbl_pwipbumpmapfilelog",
            _ => throw new ArgumentOutOfRangeException(nameof(query)),
        };
        var order = query.Mode == ReadMode.State ? "waferlot COLLATE \"C\", waferid" : "waferlot COLLATE \"C\", waferid, uploaddate";
        var cmd = new NpgsqlCommand($"""
            SELECT waferlot, waferid, filename, uploaduserno, uploaddate
            FROM {table}
            WHERE (@prefix COLLATE "C" = '' COLLATE "C" OR left(waferlot, char_length(@prefix)) COLLATE "C" = @prefix COLLATE "C")
              AND (@from IS NULL OR uploaddate >= @from)
              AND (@to IS NULL OR uploaddate <= @to)
            ORDER BY {order}
            LIMIT @limit OFFSET @offset
            """) { CommandTimeout = 5 };
        cmd.Parameters.AddWithValue("prefix", NpgsqlDbType.Varchar, query.Prefix);
        cmd.Parameters.AddWithValue("from", NpgsqlDbType.Timestamp, (object?)query.From ?? DBNull.Value);
        cmd.Parameters.AddWithValue("to", NpgsqlDbType.Timestamp, (object?)query.To ?? DBNull.Value);
        cmd.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, query.PageSize);
        cmd.Parameters.AddWithValue("offset", NpgsqlDbType.Integer, query.Offset);
        return cmd;
    }
}

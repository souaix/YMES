using System.Globalization;
using Npgsql;
using NpgsqlTypes;

namespace Ss311SerialMaxRead;

// Unregistered candidate. No DB connection, HTTP listener, write, or credentials.
public sealed record MaxRow(string SerialType, string SerialString, decimal SerialLength,
    decimal DecimalType, string? MaxSerialNo, string? XxBu);
public sealed record MaxQuery(string SerialType, string Search, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record CandidateResponse(int Status, IReadOnlyList<MaxRow>? Rows = null);
public interface IMaxPermission { Task<bool> CanReadAsync(string actor, CancellationToken cancellationToken); }
public interface IMaxSource { Task<IReadOnlyList<MaxRow>> ReadAsync(MaxQuery query, CancellationToken cancellationToken); }
public static class CandidateHandler
{
    public static async Task<CandidateResponse> ListAsync(string? actor, string? serialType, string? search,
        int page, int pageSize, IMaxPermission permission, IMaxSource source, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, ct)) return new(403);
            if (serialType is not ("MONO" or "LOTNO" or "ERFNO" or "COMPONENTNO") ||
                page < 1 || page > 100000 || pageSize < 1 || pageSize > 100 ||
                (search?.Length ?? 0) > 50 || (search?.Contains('\0') ?? false) ||
                (search is not null && !IsWellFormedUtf16(search))) return new(400);
            var rows = await source.ReadAsync(new MaxQuery(serialType, search ?? "", page, pageSize), ct);
            return new(200, rows);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool IsWellFormedUtf16(string value)
    {
        for (var i = 0; i < value.Length; i++)
        {
            if (char.IsHighSurrogate(value[i])) { if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false; }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}
public static class MaxValue
{
    private const decimal MaxNumeric19 = 9999999999999999999m;
    public static string? ToExactString(decimal? value)
    {
        if (value is null) return null;
        if (decimal.Truncate(value.Value) != value.Value || value.Value < -MaxNumeric19 || value.Value > MaxNumeric19)
            throw new ArgumentOutOfRangeException(nameof(value));
        return value.Value.ToString("0", CultureInfo.InvariantCulture);
    }
}
public static class MaxCommand
{
    public static NpgsqlCommand Create(MaxQuery query)
    {
        // Literal substring: % and _ are not LIKE wildcards. Original LIKE parity remains unverified.
        var command = new NpgsqlCommand("""
            SELECT serialtype, serialstring, seriallength, decimaltype, maxserialno, xx_bu
            FROM "YMES".tblsysserialcreatemax
            WHERE serialtype = @type
              AND (position(@search in serialstring) > 0 OR @search = '')
            ORDER BY serialstring COLLATE "C", seriallength, decimaltype
            LIMIT @limit OFFSET @offset
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("type", NpgsqlDbType.Varchar, query.SerialType);
        command.Parameters.AddWithValue("search", NpgsqlDbType.Varchar, query.Search);
        command.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, query.PageSize);
        command.Parameters.AddWithValue("offset", NpgsqlDbType.Integer, query.Offset);
        return command;
    }
}

using System.Globalization;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.SystemSettings;

// Read-only candidate: no default permission/source registration or write behavior.
public sealed record MaxRow(string SerialType, string SerialString, decimal SerialLength,
    decimal DecimalType, string? MaxSerialNo, string? XxBu);
public sealed record MaxQuery(string SerialType, string Search, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record SerialMaxReadResponse(int Status, IReadOnlyList<MaxRow>? Rows = null);
public interface ISerialMaxReadPermission { Task<bool> CanReadAsync(string actor, CancellationToken cancellationToken); }
public interface ISerialMaxReadSource { Task<IReadOnlyList<MaxRow>> ReadAsync(MaxQuery query, CancellationToken cancellationToken); }
public static class SerialMaxReadHandler
{
    public static async Task<SerialMaxReadResponse> ListAsync(string? actor, string? serialType, string? search,
        int page, int pageSize, ISerialMaxReadPermission permission, ISerialMaxReadSource source, CancellationToken ct = default)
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

// Caller must provide a restricted source and independently authorize the full result scope.
public sealed class PostgresSerialMaxReadSource(NpgsqlDataSource dataSource):ISerialMaxReadSource
{
    public async Task<IReadOnlyList<MaxRow>> ReadAsync(MaxQuery query,CancellationToken ct)
    {
        await using var connection=await dataSource.OpenConnectionAsync(ct);
        await using var transaction=await connection.BeginTransactionAsync(ct);
        await using(var guard=new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction)) await guard.ExecuteNonQueryAsync(ct);
        await using var cmd=MaxCommand.Create(query);cmd.Connection=connection;cmd.Transaction=transaction;
        await using var r=await cmd.ExecuteReaderAsync(ct);var rows=new List<MaxRow>();
        while(await r.ReadAsync(ct)) rows.Add(new(r.GetString(0),r.GetString(1),r.GetDecimal(2),r.GetDecimal(3),
            r.IsDBNull(4)?null:MaxValue.ToExactString(r.GetDecimal(4)),r.IsDBNull(5)?null:r.GetString(5)));
        return rows;
    }
}

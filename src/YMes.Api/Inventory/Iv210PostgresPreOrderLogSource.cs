using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Inventory;

// Unregistered candidate. Target schema, date behavior and permissions require
// independent verification before use.
public sealed class Iv210PostgresPreOrderLogSource(NpgsqlDataSource dataSource) : IPreOrderLogSource
{
    private const string HeaderSql = """
        SELECT b.preorderno,b.inventoryno,b.state::integer,b.confirmdate,b.description,b.creator,b.createdate,
               CASE WHEN @invfrom IS NULL THEN true ELSE EXISTS (
                   SELECT 1 FROM "YMES".tblinvtransactionlog AS l
                   WHERE l.source=4 AND l.ticketno COLLATE pg_catalog."C" = b.preorderno COLLATE pg_catalog."C"
                     AND l.createdate >= @invfrom AND l.createdate <= @invthrough
               ) END AS transaction_date_matched
        FROM "YMES".tblinvpreorderbasis AS b
        WHERE (@ticket IS NULL OR b.preorderno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C")
          AND (@inventory IS NULL OR b.inventoryno COLLATE pg_catalog."C" = @inventory COLLATE pg_catalog."C")
          AND (@state IS NULL OR b.state = @state)
          AND (@createfrom IS NULL OR (b.createdate >= @createfrom AND b.createdate <= @createthrough))
          AND (@invfrom IS NULL OR EXISTS (
              SELECT 1 FROM "YMES".tblinvtransactionlog AS l
              WHERE l.source=4 AND l.ticketno COLLATE pg_catalog."C" = b.preorderno COLLATE pg_catalog."C"
                AND l.createdate >= @invfrom AND l.createdate <= @invthrough
          ))
        ORDER BY b.preorderno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;
    private const string DetailSql = """
        SELECT d.preorderno,d.materialno,d.unitno,d.qty
        FROM "YMES".tblinvpreorderdetail AS d
        INNER JOIN "YMES".tblinvpreorderbasis AS b
          ON b.preorderno COLLATE pg_catalog."C" = d.preorderno COLLATE pg_catalog."C"
        WHERE d.preorderno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C"
        ORDER BY d.materialno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    public Task<IReadOnlyList<PreOrderLogHeader>> HeadersAsync(PreOrderLogQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.PreOrderNo is not null) CheckKey(query.PreOrderNo);
        if (query.InventoryNo is not null) CheckKey(query.InventoryNo);
        if (query.State is < 0 or > 4) throw new ArgumentOutOfRangeException(nameof(query));
        CheckRange(query.CreateFrom, query.CreateThrough);
        CheckRange(query.InvFrom, query.InvThrough);
        return ReadAsync(HeaderSql, query.PreOrderNo, query, query.Page,
            r => new PreOrderLogHeader(r.GetString(0), r.GetString(1), r.GetInt32(2), Date(r,3),
                Text(r,4), Text(r,5), Date(r,6), r.GetBoolean(7)), ct);
    }

    public Task<IReadOnlyList<PreOrderLogDetail>> DetailsAsync(string preOrderNo, PreOrderLogPage page, CancellationToken ct)
    {
        CheckKey(preOrderNo);
        return ReadAsync(DetailSql, preOrderNo, null, page,
            r => new PreOrderLogDetail(r.GetString(0), r.GetString(1), r.GetString(2), r.GetDecimal(3)), ct);
    }

    private async Task<IReadOnlyList<T>> ReadAsync<T>(string sql, string? ticket, PreOrderLogQuery? query,
        PreOrderLogPage page, Func<NpgsqlDataReader,T> map, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(page);
        if (page.Page is < 1 or > 10000 || page.PageSize is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(page));
        ct.ThrowIfCancellationRequested();
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            await readOnly.ExecuteNonQueryAsync(ct);
        await using (var encoding = new NpgsqlCommand("SHOW server_encoding", connection, transaction))
            if (!string.Equals(await encoding.ExecuteScalarAsync(ct) as string, "UTF8", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("UTF-8 required.");
        await using var command = new NpgsqlCommand(sql, connection, transaction) { CommandTimeout = 5 };
        Add(command,"ticket",NpgsqlDbType.Text,ticket);
        if (query is not null)
        {
            Add(command,"inventory",NpgsqlDbType.Text,query.InventoryNo);
            Add(command,"state",NpgsqlDbType.Integer,query.State);
            Add(command,"createfrom",NpgsqlDbType.Timestamp,query.CreateFrom);
            Add(command,"createthrough",NpgsqlDbType.Timestamp,query.CreateThrough);
            Add(command,"invfrom",NpgsqlDbType.Timestamp,query.InvFrom);
            Add(command,"invthrough",NpgsqlDbType.Timestamp,query.InvThrough);
        }
        Add(command,"limit",NpgsqlDbType.Integer,page.Limit);
        Add(command,"offset",NpgsqlDbType.Integer,page.Offset);
        var rows = new List<T>(page.Limit);
        await using (var reader = await command.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct)) rows.Add(map(reader));
        await transaction.CommitAsync(ct);
        return rows;
    }

    private static void Add(NpgsqlCommand command,string name,NpgsqlDbType type,object? value) =>
        command.Parameters.Add(name,type).Value = value ?? DBNull.Value;
    private static void CheckKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Contains('\0')) throw new ArgumentException("An exact key is required.");
        try
        {
            if (new UTF8Encoding(false,true).GetByteCount(key) > 20) throw new ArgumentException("Key exceeds source length.");
        }
        catch (EncoderFallbackException) { throw new ArgumentException("Invalid key."); }
    }
    private static void CheckRange(DateTime? from,DateTime? through)
    {
        if (from.HasValue != through.HasValue || (from.HasValue &&
            (from.Value.Kind != DateTimeKind.Unspecified || through!.Value.Kind != DateTimeKind.Unspecified || from.Value > through.Value)))
            throw new ArgumentException("Invalid timestamp range.");
    }
    private static string? Text(NpgsqlDataReader reader,int index) =>
        reader.IsDBNull(index) ? null : reader.GetString(index);
    private static DateTime? Date(NpgsqlDataReader reader,int index)
    {
        if (reader.IsDBNull(index)) return null;
        var value = reader.GetDateTime(index);
        return value.Kind == DateTimeKind.Unspecified ? value :
            throw new InvalidOperationException("Timestamp without timezone required.");
    }
}

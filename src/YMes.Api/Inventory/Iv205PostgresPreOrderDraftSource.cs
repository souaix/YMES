using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Inventory;

// Candidate only: not registered. Target schema, DATE behavior and permissions
// must be independently verified before this source is used.
public sealed class Iv205PostgresPreOrderDraftSource(NpgsqlDataSource dataSource) : IPreOrderDraftReadSource
{
    private const string HeaderSql = """
        SELECT b.preorderno,b.state::integer,b.inventoryno,b.description,b.creator,b.createdate,
               b.confirmdate,b.reviser,b.revisedate,b.datastamp
        FROM "YMES".tblinvpreorderbasis AS b
        WHERE b.state=0
          AND (@ticket IS NULL OR b.preorderno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C")
        ORDER BY b.preorderno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;
    private const string DetailSql = """
        SELECT d.preorderno,d.materialno,d.unitno,d.qty,d.creator,d.createdate,
               d.reviser,d.revisedate,d.datastamp,b.state::integer
        FROM "YMES".tblinvpreorderdetail AS d
        INNER JOIN "YMES".tblinvpreorderbasis AS b
          ON b.preorderno COLLATE pg_catalog."C" = d.preorderno COLLATE pg_catalog."C"
         AND b.state=0
        WHERE d.preorderno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C"
        ORDER BY d.materialno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    public Task<IReadOnlyList<PreOrderDraftHeader>> HeadersAsync(string? preOrderNo, PreOrderDraftReadPage page, CancellationToken ct)
    {
        if (preOrderNo is not null) CheckKey(preOrderNo);
        return ReadAsync(HeaderSql, preOrderNo, page, r => new PreOrderDraftHeader(
            r.GetString(0), r.GetInt32(1), r.GetString(2), Text(r,3), Text(r,4), Date(r,5), Date(r,6),
            Text(r,7), Date(r,8), Decimal(r,9)), ct);
    }

    public Task<IReadOnlyList<PreOrderDraftDetail>> DetailsAsync(string preOrderNo, PreOrderDraftReadPage page, CancellationToken ct)
    {
        CheckKey(preOrderNo);
        return ReadAsync(DetailSql, preOrderNo, page, r => new PreOrderDraftDetail(
            r.GetString(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), Text(r,4), Date(r,5),
            Text(r,6), Date(r,7), Decimal(r,8), r.GetInt32(9)), ct);
    }

    private async Task<IReadOnlyList<T>> ReadAsync<T>(string sql, string? key, PreOrderDraftReadPage page,
        Func<NpgsqlDataReader,T> map, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(page);
        if (page.Page is < 1 or > 10000 || page.PageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(page));
        ct.ThrowIfCancellationRequested();
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            await readOnly.ExecuteNonQueryAsync(ct);
        await using (var encoding = new NpgsqlCommand("SHOW server_encoding", connection, transaction))
            if (!string.Equals(await encoding.ExecuteScalarAsync(ct) as string, "UTF8", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("UTF-8 required.");

        await using var command = new NpgsqlCommand(sql, connection, transaction) { CommandTimeout = 5 };
        command.Parameters.Add("ticket", NpgsqlDbType.Text).Value = (object?)key ?? DBNull.Value;
        command.Parameters.Add("limit", NpgsqlDbType.Integer).Value = page.Limit;
        command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = page.Offset;
        var rows = new List<T>(page.Limit);
        await using (var reader = await command.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct)) rows.Add(map(reader));
        await transaction.CommitAsync(ct);
        return rows;
    }

    private static void CheckKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Contains('\0'))
            throw new ArgumentException("An exact preorder number is required.");
        try
        {
            if (new UTF8Encoding(false,true).GetByteCount(key) > 20)
                throw new ArgumentException("Preorder number exceeds source length.");
        }
        catch (EncoderFallbackException) { throw new ArgumentException("Invalid preorder number."); }
    }
    private static string? Text(NpgsqlDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : reader.GetString(index);
    private static decimal? Decimal(NpgsqlDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : reader.GetDecimal(index);
    private static DateTime? Date(NpgsqlDataReader reader, int index)
    {
        if (reader.IsDBNull(index)) return null;
        var value = reader.GetDateTime(index);
        return value.Kind == DateTimeKind.Unspecified ? value :
            throw new InvalidOperationException("Timestamp without timezone required.");
    }
}

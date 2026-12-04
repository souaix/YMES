using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Inventory;

// Candidate only: not registered with the production application.
// Its source schema and privileges must be verified before use.
public sealed class Iv201PostgresReadSource(NpgsqlDataSource dataSource) : IRawInventoryReadSource
{
    private const string LookupSql = """
        SELECT b.inventoryno, b.inventoryname, b.inventorytype::integer, b.issuestate::integer
        FROM "YMES".tblinvinventorybasis AS b
        WHERE b.inventorytype = 0 AND b.issuestate = 2
        ORDER BY b.inventoryno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    private const string StockSql = """
        SELECT r.inventoryno, r.materialno, r.safeqty, r.curqty, r.allocateqty, r.unitno
        FROM "YMES".tblinvrawinventory AS r
        WHERE r.inventoryno COLLATE pg_catalog."C" = @inventory COLLATE pg_catalog."C"
          AND r.curqty > 0
          AND EXISTS (
              SELECT 1 FROM "YMES".tblinvinventorybasis AS b
              WHERE b.inventoryno COLLATE pg_catalog."C" = r.inventoryno COLLATE pg_catalog."C"
                AND b.inventorytype = 0 AND b.issuestate = 2
          )
        ORDER BY r.materialno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    private const string LocationsSql = """
        SELECT l.inventoryno, l.locatorno, l.materialno, m.materialname, l.materiallotno,
               l.locqty, l.inputdate, l.vendorno, l.expiredate, l.manufacturedate, l.gracedate
        FROM "YMES".tblinvrawinventoryloc AS l
        LEFT JOIN "YMES".tblmtlmaterialbasis AS m
          ON m.materialno COLLATE pg_catalog."C" = l.materialno COLLATE pg_catalog."C"
         AND m.issuestate = 2
        WHERE l.inventoryno COLLATE pg_catalog."C" = @inventory COLLATE pg_catalog."C"
          AND l.materialno COLLATE pg_catalog."C" = @material COLLATE pg_catalog."C"
          AND EXISTS (
              SELECT 1 FROM "YMES".tblinvinventorybasis AS b
              WHERE b.inventoryno COLLATE pg_catalog."C" = l.inventoryno COLLATE pg_catalog."C"
                AND b.inventorytype = 0 AND b.issuestate = 2
          )
        ORDER BY l.locatorno COLLATE pg_catalog."C", l.materiallotno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    public Task<IReadOnlyList<RawInventoryLookupRow>> LookupsAsync(RawReadPage page, CancellationToken ct) =>
        ReadAsync(LookupSql, null, null, page,
            r => new RawInventoryLookupRow(r.GetString(0), NullableString(r, 1), r.GetInt32(2), r.GetInt32(3)), ct);

    public Task<IReadOnlyList<RawInventoryStockRow>> StockAsync(string inventoryNo, RawReadPage page, CancellationToken ct) =>
        ReadAsync(StockSql, Required(inventoryNo, 20), null, page,
            r => new RawInventoryStockRow(r.GetString(0), r.GetString(1), r.GetDecimal(2),
                r.GetDecimal(3), r.GetDecimal(4), r.GetString(5)), ct);

    public Task<IReadOnlyList<RawInventoryLocationRow>> LocationsAsync(
        string inventoryNo, string materialNo, RawReadPage page, CancellationToken ct) =>
        ReadAsync(LocationsSql, Required(inventoryNo, 20), Required(materialNo, 50), page,
            r => new RawInventoryLocationRow(r.GetString(0), r.GetString(1), r.GetString(2),
                NullableString(r, 3), r.GetString(4), r.GetDecimal(5), NullableDate(r, 6),
                NullableString(r, 7), NullableDate(r, 8), NullableDate(r, 9), NullableDate(r, 10)), ct);

    private async Task<IReadOnlyList<T>> ReadAsync<T>(string sql, string? inventory, string? material,
        RawReadPage page, Func<NpgsqlDataReader, T> map, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(page);
        if (page.Page is < 1 or > 10000 || page.PageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(page));
        var offset = checked((page.Page - 1) * page.PageSize);
        var limit = checked(page.PageSize + 1);
        ct.ThrowIfCancellationRequested();

        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            await readOnly.ExecuteNonQueryAsync(ct);

        // C collation corresponds to the handler's UTF-8 byte ordering only on UTF-8 databases.
        await using (var encoding = new NpgsqlCommand("SHOW server_encoding", connection, transaction))
        {
            var name = await encoding.ExecuteScalarAsync(ct) as string;
            if (!string.Equals(name, "UTF8", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("IV201 requires a UTF-8 PostgreSQL database.");
        }

        await using var command = new NpgsqlCommand(sql, connection, transaction);
        if (inventory is not null) command.Parameters.Add("inventory", NpgsqlDbType.Text).Value = inventory;
        if (material is not null) command.Parameters.Add("material", NpgsqlDbType.Text).Value = material;
        command.Parameters.Add("limit", NpgsqlDbType.Integer).Value = limit;
        command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = offset;
        var rows = new List<T>(limit);
        await using (var reader = await command.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct))
                rows.Add(map(reader));
        await transaction.CommitAsync(ct);
        return rows;
    }

    private static string Required(string? value, int maxUtf8Bytes)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\0')) throw new ArgumentException("An exact key is required.");
        try
        {
            if (new UTF8Encoding(false, true).GetByteCount(value) > maxUtf8Bytes)
                throw new ArgumentException("The exact key is too long.");
        }
        catch (EncoderFallbackException) { throw new ArgumentException("The exact key is invalid."); }
        return value;
    }

    private static string? NullableString(NpgsqlDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : reader.GetString(index);

    private static DateTime? NullableDate(NpgsqlDataReader reader, int index)
    {
        if (reader.IsDBNull(index)) return null;
        var value = reader.GetDateTime(index);
        if (value.Kind != DateTimeKind.Unspecified)
            throw new InvalidOperationException("IV201 requires timestamps without timezone.");
        return value;
    }
}

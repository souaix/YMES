using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Inventory;

// Candidate only. This source is not registered; target schema and DB permissions
// must be checked separately before it can be used.
public sealed class Iv207PostgresMaterialInLogSource(NpgsqlDataSource dataSource) : IMaterialInLogSource
{
    private const string HeaderSql = """
        SELECT b.materialinno,b.state::integer,b.description,b.creator,b.createdate,b.inventoryno,
               b.vendorno,b.confirmdate,b.reviser,b.revisedate,b.datastamp,TRUE
        FROM "YMES".tblinvmaterialinbasis AS b
        WHERE (@ticket IS NULL OR b.materialinno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C")
          AND (@inventory IS NULL OR b.inventoryno COLLATE pg_catalog."C" = @inventory COLLATE pg_catalog."C")
          AND (@vendor IS NULL OR b.vendorno COLLATE pg_catalog."C" = @vendor COLLATE pg_catalog."C")
          AND (@state IS NULL OR b.state = @state)
          AND (@createfrom IS NULL OR (b.createdate >= @createfrom AND b.createdate <= @createthrough))
          AND (@invfrom IS NULL OR EXISTS (
              SELECT 1 FROM "YMES".tblinvtransactionlog AS l
              WHERE l.source=0
                AND l.ticketno COLLATE pg_catalog."C" = b.materialinno COLLATE pg_catalog."C"
                AND l.createdate >= @invfrom AND l.createdate <= @invthrough
          ))
        ORDER BY b.materialinno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    private const string DetailSql = """
        SELECT d.materialinno,d.materialno,d.materiallotno,d.unitno,d.qty,d.locatorno,d.limittime,d.qcformno,
               d.expiredate,d.manufacturedate,d.gracedate,d.creator,d.createdate,d.reviser,d.revisedate,d.datastamp,
               m.materialname
        FROM "YMES".tblinvmaterialindetail AS d
        INNER JOIN "YMES".tblinvmaterialinbasis AS b
          ON b.materialinno COLLATE pg_catalog."C" = d.materialinno COLLATE pg_catalog."C"
        LEFT JOIN "YMES".tblmtlmaterialbasis AS m
          ON m.materialno COLLATE pg_catalog."C" = d.materialno COLLATE pg_catalog."C" AND m.issuestate=2
        WHERE d.materialinno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C"
        ORDER BY d.materialno COLLATE pg_catalog."C",d.materiallotno COLLATE pg_catalog."C",d.locatorno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    public Task<IReadOnlyList<MaterialInLogHeader>> HeadersAsync(MaterialInLogQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        CheckOptionalKey(query.MaterialInNo);
        CheckOptionalKey(query.InventoryNo);
        CheckOptionalKey(query.VendorNo);
        if (query.State is not null and not (0 or 1 or 2 or 3)) throw new ArgumentException("Invalid state.");
        CheckRange(query.CreateFrom, query.CreateThrough);
        CheckRange(query.InvFrom, query.InvThrough);
        return ReadAsync(HeaderSql, query.MaterialInNo, query.InventoryNo, query.VendorNo, query.State,
            query.CreateFrom, query.CreateThrough, query.InvFrom, query.InvThrough, query.Page,
            r => new MaterialInLogHeader(r.GetString(0), r.GetInt32(1), Text(r, 2), r.GetString(3),
                Date(r, 4) ?? throw new InvalidOperationException("Missing creation timestamp."),
                r.GetString(5), Text(r, 6), Date(r, 7), Text(r, 8), Date(r, 9), Decimal(r, 10), r.GetBoolean(11)), ct);
    }

    public Task<IReadOnlyList<MaterialInLogDetail>> DetailsAsync(string materialInNo, MaterialInLogPage page, CancellationToken ct)
    {
        CheckKey(materialInNo);
        return ReadAsync(DetailSql, materialInNo, null, null, null, null, null, null, null, page,
            r => new MaterialInLogDetail(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3),
                r.GetDecimal(4), r.GetString(5), r.GetDecimal(6), Text(r, 7), Date(r, 8), Date(r, 9), Date(r, 10),
                Text(r, 11), Date(r, 12), Text(r, 13), Date(r, 14), Decimal(r, 15), Text(r, 16)), ct);
    }

    private async Task<IReadOnlyList<T>> ReadAsync<T>(string sql, string? ticket, string? inventory, string? vendor, int? state,
        DateTime? createFrom, DateTime? createThrough, DateTime? invFrom, DateTime? invThrough,
        MaterialInLogPage page, Func<NpgsqlDataReader,T> map, CancellationToken ct)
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
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        Add(command, "ticket", NpgsqlDbType.Text, ticket);
        // Only the header query uses the optional filter parameters.
        if (sql == HeaderSql)
        {
            Add(command, "inventory", NpgsqlDbType.Text, inventory);
            Add(command, "vendor", NpgsqlDbType.Text, vendor);
            Add(command, "state", NpgsqlDbType.Integer, state);
            Add(command, "createfrom", NpgsqlDbType.Timestamp, createFrom);
            Add(command, "createthrough", NpgsqlDbType.Timestamp, createThrough);
            Add(command, "invfrom", NpgsqlDbType.Timestamp, invFrom);
            Add(command, "invthrough", NpgsqlDbType.Timestamp, invThrough);
        }
        Add(command, "limit", NpgsqlDbType.Integer, page.Limit);
        Add(command, "offset", NpgsqlDbType.Integer, page.Offset);
        var rows = new List<T>(page.Limit);
        await using (var reader = await command.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct)) rows.Add(map(reader));
        await transaction.CommitAsync(ct);
        return rows;
    }

    private static void Add(NpgsqlCommand command, string name, NpgsqlDbType type, object? value) =>
        command.Parameters.Add(name, type).Value = value ?? DBNull.Value;
    private static void CheckOptionalKey(string? value) { if (value is not null) CheckKey(value); }
    private static void CheckKey(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\0')) throw new ArgumentException("An exact key is required.");
        try { if (new UTF8Encoding(false, true).GetByteCount(value) > 20) throw new ArgumentException("Key exceeds source length."); }
        catch (EncoderFallbackException) { throw new ArgumentException("Invalid key."); }
    }
    private static void CheckRange(DateTime? from, DateTime? through)
    {
        if (from.HasValue != through.HasValue || (from.HasValue &&
            (from.Value.Kind != DateTimeKind.Unspecified || through!.Value.Kind != DateTimeKind.Unspecified || from.Value > through.Value)))
            throw new ArgumentException("Invalid timestamp range.");
    }
    private static string? Text(NpgsqlDataReader r,int i) => r.IsDBNull(i) ? null : r.GetString(i);
    private static decimal? Decimal(NpgsqlDataReader r,int i) => r.IsDBNull(i) ? null : r.GetDecimal(i);
    private static DateTime? Date(NpgsqlDataReader r,int i)
    {
        if (r.IsDBNull(i)) return null;
        var value = r.GetDateTime(i);
        return value.Kind == DateTimeKind.Unspecified ? value : throw new InvalidOperationException("Timestamp without timezone required.");
    }
}

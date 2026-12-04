using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Inventory;

// Unregistered, read-only candidate. Schema, DATE behavior and permissions require verification.
public sealed class Iv208PostgresMaterialOutReadSource(NpgsqlDataSource dataSource) : IMaterialOutLogReadSource
{
    private const string HeaderSql = """
        SELECT b.materialoutno,b.inventoryno,b.preorderno,b.state::integer,b.confirmdate,b.description,b.creator,b.createdate,b.confirmuserno,
               CASE WHEN @outfrom IS NULL THEN true ELSE EXISTS (
                   SELECT 1 FROM "YMES".tblinvtransactionlog AS l
                   WHERE l.source=1 AND l.ticketno COLLATE pg_catalog."C" = b.materialoutno COLLATE pg_catalog."C"
                     AND l.createdate >= @outfrom AND l.createdate <= @outto
               ) END AS transaction_date_matched
        FROM "YMES".tblinvmaterialoutbasis AS b
        WHERE (@ticket IS NULL OR b.materialoutno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C")
          AND (@inventory IS NULL OR b.inventoryno COLLATE pg_catalog."C" = @inventory COLLATE pg_catalog."C")
          AND (@preorder IS NULL OR b.preorderno COLLATE pg_catalog."C" = @preorder COLLATE pg_catalog."C")
          AND (@state IS NULL OR b.state = @state)
          AND (@createfrom IS NULL OR (b.createdate >= @createfrom AND b.createdate <= @createto))
          AND (@outfrom IS NULL OR EXISTS (
              SELECT 1 FROM "YMES".tblinvtransactionlog AS l
              WHERE l.source=1 AND l.ticketno COLLATE pg_catalog."C" = b.materialoutno COLLATE pg_catalog."C"
                AND l.createdate >= @outfrom AND l.createdate <= @outto
          ))
        ORDER BY b.materialoutno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;
    private const string DetailSql = """
        SELECT d.materialoutno,d.materialno,d.materiallotno,d.locatorno,d.putinplacetype::integer,d.putinplaceno,d.unitno,d.qty,m.materialname
        FROM "YMES".tblinvmaterialoutdetail AS d
        INNER JOIN "YMES".tblinvmaterialoutbasis AS b
          ON b.materialoutno COLLATE pg_catalog."C" = d.materialoutno COLLATE pg_catalog."C"
        LEFT JOIN "YMES".tblmtlmaterialbasis AS m
          ON m.materialno COLLATE pg_catalog."C" = d.materialno COLLATE pg_catalog."C" AND m.issuestate=2
        WHERE d.materialoutno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C"
        ORDER BY d.materialno COLLATE pg_catalog."C",d.materiallotno COLLATE pg_catalog."C",d.locatorno COLLATE pg_catalog."C",
                 d.putinplacetype,d.putinplaceno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;
    private const string ComponentSql = """
        SELECT c.materialoutno,c.materialno,c.materiallotno,c.componentno,c.slotno,c.cassetteno
        FROM "YMES".tblinvmaterialoutcomponent AS c
        INNER JOIN "YMES".tblinvmaterialoutbasis AS b
          ON b.materialoutno COLLATE pg_catalog."C" = c.materialoutno COLLATE pg_catalog."C"
        WHERE c.materialoutno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C"
          AND c.materialno COLLATE pg_catalog."C" = @material COLLATE pg_catalog."C"
          AND c.materiallotno COLLATE pg_catalog."C" = @lot COLLATE pg_catalog."C"
          AND EXISTS (
              SELECT 1 FROM "YMES".tblinvmaterialoutdetail AS d
              WHERE d.materialoutno COLLATE pg_catalog."C" = c.materialoutno COLLATE pg_catalog."C"
                AND d.materialno COLLATE pg_catalog."C" = c.materialno COLLATE pg_catalog."C"
                AND d.materiallotno COLLATE pg_catalog."C" = c.materiallotno COLLATE pg_catalog."C"
          )
        ORDER BY c.componentno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    public Task<IReadOnlyList<MaterialOutLogHeader>> HeadersAsync(MaterialOutLogFilter f, MaterialOutLogPage page, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(f);
        if (f.Ticket is not null) CheckKey(f.Ticket,20);
        if (f.Inventory is not null) CheckKey(f.Inventory,20);
        if (f.PreOrder is not null) CheckKey(f.PreOrder,20);
        if (f.State is < 0 or > 3) throw new ArgumentOutOfRangeException(nameof(f));
        CheckRange(f.CreateFrom,f.CreateTo); CheckRange(f.OutFrom,f.OutTo);
        return ReadAsync(HeaderSql,f.Ticket,null,null,f,page,r => new MaterialOutLogHeader(
            r.GetString(0),r.GetString(1),Text(r,2),r.GetInt32(3),Date(r,4),Text(r,5),Text(r,6),Date(r,7),Text(r,8),r.GetBoolean(9)),ct);
    }
    public Task<IReadOnlyList<MaterialOutLogDetail>> DetailsAsync(string ticket, MaterialOutLogPage page, CancellationToken ct)
    {
        CheckKey(ticket,20);
        return ReadAsync(DetailSql,ticket,null,null,null,page,r => new MaterialOutLogDetail(
            r.GetString(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetInt32(4),r.GetString(5),r.GetString(6),r.GetDecimal(7),Text(r,8)),ct);
    }
    public Task<IReadOnlyList<MaterialOutLogComponent>> ComponentsAsync(string ticket, string material, string lot, MaterialOutLogPage page, CancellationToken ct)
    {
        CheckKey(ticket,20);CheckKey(material,50);CheckKey(lot,50);
        return ReadAsync(ComponentSql,ticket,material,lot,null,page,r => new MaterialOutLogComponent(
            r.GetString(0),r.GetString(1),r.GetString(2),r.GetString(3),Text(r,4),Text(r,5)),ct);
    }
    private async Task<IReadOnlyList<T>> ReadAsync<T>(string sql,string? ticket,string? material,string? lot,MaterialOutLogFilter? f,
        MaterialOutLogPage page,Func<NpgsqlDataReader,T> map,CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(page);
        if (page.Page is < 1 or > 10000 || page.PageSize is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(page));
        ct.ThrowIfCancellationRequested();
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction)) await readOnly.ExecuteNonQueryAsync(ct);
        await using (var encoding = new NpgsqlCommand("SHOW server_encoding",connection,transaction))
            if (!string.Equals(await encoding.ExecuteScalarAsync(ct) as string,"UTF8",StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("UTF-8 required.");
        await using var cmd = new NpgsqlCommand(sql,connection,transaction) { CommandTimeout = 5 };
        void TextParameter(string name,string? value) => cmd.Parameters.Add(name,NpgsqlDbType.Text).Value = (object?)value ?? DBNull.Value;
        void DateParameter(string name,DateTime? value) => cmd.Parameters.Add(name,NpgsqlDbType.Timestamp).Value = (object?)value ?? DBNull.Value;
        TextParameter("ticket",ticket);
        if (f is not null)
        {
            TextParameter("inventory",f.Inventory);TextParameter("preorder",f.PreOrder);
            cmd.Parameters.Add("state",NpgsqlDbType.Integer).Value = (object?)f.State ?? DBNull.Value;
            DateParameter("createfrom",f.CreateFrom);DateParameter("createto",f.CreateTo);DateParameter("outfrom",f.OutFrom);DateParameter("outto",f.OutTo);
        }
        if (material is not null) TextParameter("material",material);
        if (lot is not null) TextParameter("lot",lot);
        cmd.Parameters.Add("limit",NpgsqlDbType.Integer).Value = page.Limit;
        cmd.Parameters.Add("offset",NpgsqlDbType.Integer).Value = page.Offset;
        var rows = new List<T>(page.Limit);
        await using (var reader = await cmd.ExecuteReaderAsync(ct)) while (await reader.ReadAsync(ct)) rows.Add(map(reader));
        await transaction.CommitAsync(ct); return rows;
    }
    private static void CheckKey(string? key,int maxBytes)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Contains('\0')) throw new ArgumentException("An exact key is required.");
        try { if (new UTF8Encoding(false,true).GetByteCount(key) > maxBytes) throw new ArgumentException("Key exceeds source length."); }
        catch (EncoderFallbackException) { throw new ArgumentException("Invalid key."); }
    }
    private static void CheckRange(DateTime? from,DateTime? to)
    {
        if (from.HasValue != to.HasValue || from?.Kind is not (null or DateTimeKind.Unspecified) || to?.Kind is not (null or DateTimeKind.Unspecified) || from > to)
            throw new ArgumentException("Invalid date range.");
    }
    private static string? Text(NpgsqlDataReader r,int i) => r.IsDBNull(i) ? null : r.GetString(i);
    private static DateTime? Date(NpgsqlDataReader r,int i)
    {
        if (r.IsDBNull(i)) return null;
        var value = r.GetDateTime(i);
        return value.Kind == DateTimeKind.Unspecified ? value : throw new InvalidOperationException("Timestamp without timezone required.");
    }
}

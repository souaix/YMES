using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Inventory;

// Candidate only; not registered. Target schema/DATE/ACL require separate verification.
public sealed class Iv202PostgresMaterialInReadSource(NpgsqlDataSource dataSource) : IMaterialInDraftReadSource
{
    private const string HeaderSql = """
        SELECT b.materialinno,b.state::integer,b.description,b.creator,b.createdate,b.inventoryno,
               b.vendorno,b.confirmdate,b.reviser,b.revisedate,b.datastamp
        FROM "YMES".tblinvmaterialinbasis AS b
        WHERE b.state=0 AND (@ticket IS NULL OR b.materialinno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C")
        ORDER BY b.materialinno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;
    private const string DetailSql = """
        SELECT d.materialinno,d.materialno,d.materiallotno,d.unitno,d.qty,d.locatorno,d.limittime,d.qcformno,
               d.expiredate,d.manufacturedate,d.gracedate,d.creator,d.createdate,d.reviser,d.revisedate,d.datastamp,
               m.materialname,b.state::integer
        FROM "YMES".tblinvmaterialindetail AS d
        INNER JOIN "YMES".tblinvmaterialinbasis AS b
          ON b.materialinno COLLATE pg_catalog."C" = d.materialinno COLLATE pg_catalog."C" AND b.state=0
        LEFT JOIN "YMES".tblmtlmaterialbasis AS m
          ON m.materialno COLLATE pg_catalog."C" = d.materialno COLLATE pg_catalog."C" AND m.issuestate=2
        WHERE d.materialinno COLLATE pg_catalog."C" = @ticket COLLATE pg_catalog."C"
        ORDER BY d.materialno COLLATE pg_catalog."C",d.materiallotno COLLATE pg_catalog."C",d.locatorno COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;
    public Task<IReadOnlyList<MaterialInDraftHeader>> HeadersAsync(string? materialInNo, MaterialInReadPage page, CancellationToken ct)
    {
        if (materialInNo is not null) CheckKey(materialInNo);
        return ReadAsync(HeaderSql, materialInNo, page, r => new MaterialInDraftHeader(
            r.GetString(0),r.GetInt32(1),Text(r,2),r.GetString(3),Date(r,4) ?? throw new InvalidOperationException(),
            r.GetString(5),Text(r,6),Date(r,7),Text(r,8),Date(r,9),Decimal(r,10)),ct);
    }
    public Task<IReadOnlyList<MaterialInDraftDetail>> DetailsAsync(string materialInNo, MaterialInReadPage page, CancellationToken ct)
    {
        CheckKey(materialInNo);
        return ReadAsync(DetailSql,materialInNo,page,r => new MaterialInDraftDetail(
            r.GetString(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetDecimal(4),r.GetString(5),r.GetDecimal(6),Text(r,7),
            Date(r,8),Date(r,9),Date(r,10),Text(r,11),Date(r,12),Text(r,13),Date(r,14),Decimal(r,15),Text(r,16),r.GetInt32(17)),ct);
    }
    private async Task<IReadOnlyList<T>> ReadAsync<T>(string sql,string? key,MaterialInReadPage page,Func<NpgsqlDataReader,T> map,CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(page);
        if(page.Page is < 1 or > 10000 || page.PageSize is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(page));
        ct.ThrowIfCancellationRequested();
        await using var connection=await dataSource.OpenConnectionAsync(ct);
        await using var transaction=await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);
        await using(var readOnly=new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction)) await readOnly.ExecuteNonQueryAsync(ct);
        await using(var encoding=new NpgsqlCommand("SHOW server_encoding",connection,transaction))
            if(!string.Equals(await encoding.ExecuteScalarAsync(ct) as string,"UTF8",StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("UTF-8 required.");
        await using var command=new NpgsqlCommand(sql,connection,transaction);
        command.Parameters.Add("ticket",NpgsqlDbType.Text).Value=(object?)key ?? DBNull.Value;
        command.Parameters.Add("limit",NpgsqlDbType.Integer).Value=page.Limit;
        command.Parameters.Add("offset",NpgsqlDbType.Integer).Value=page.Offset;
        var rows=new List<T>(page.Limit);
        await using(var reader=await command.ExecuteReaderAsync(ct))
            while(await reader.ReadAsync(ct)) rows.Add(map(reader));
        await transaction.CommitAsync(ct);
        return rows;
    }
    private static void CheckKey(string? key)
    {
        if(string.IsNullOrWhiteSpace(key) || key.Contains('\0'))throw new ArgumentException("An exact ticket is required.");
        try { if(new UTF8Encoding(false,true).GetByteCount(key)>20)throw new ArgumentException("Ticket exceeds source length."); }
        catch(EncoderFallbackException){throw new ArgumentException("Invalid ticket.");}
    }
    private static string? Text(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetString(i);
    private static decimal? Decimal(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetDecimal(i);
    private static DateTime? Date(NpgsqlDataReader r,int i)
    {
        if(r.IsDBNull(i))return null;
        var d=r.GetDateTime(i);
        return d.Kind==DateTimeKind.Unspecified?d:throw new InvalidOperationException("Timestamp without timezone required.");
    }
}

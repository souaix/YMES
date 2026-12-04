using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Ems;

// Unregistered read-only candidate. The target schema, date type and
// application role must be verified before this source is used.
public sealed class Es108PostgresCapabilityMappingReadSource(NpgsqlDataSource dataSource) : IEs108MappingReadSource
{
    private const string EquipmentSql = """
        SELECT DISTINCT m.equipmentno COLLATE pg_catalog."C" AS equipmentno, TRUE, TRUE
        FROM "YMES".tblemseqpcapmapping AS m
        WHERE (@equipment IS NULL OR m.equipmentno COLLATE pg_catalog."C" = @equipment COLLATE pg_catalog."C")
          AND (@cap IS NULL OR m.capitem COLLATE pg_catalog."C" = @cap COLLATE pg_catalog."C")
          AND (@type IS NULL OR EXISTS (
              SELECT 1 FROM "YMES".tbleqpequipmentbasis AS e
              WHERE e.equipmentno COLLATE pg_catalog."C" = m.equipmentno COLLATE pg_catalog."C"
                AND e.equipmenttype COLLATE pg_catalog."C" = @type COLLATE pg_catalog."C"
          ))
        ORDER BY equipmentno
        LIMIT @limit OFFSET @offset;
        """;

    private const string DetailSql = """
        SELECT m.equipmentno,m.capitem,m.condoperand,m.capvalue,m.openstatus::integer,
               m.creator,m.createdate,m.description,m.reviser,m.revisedate
        FROM "YMES".tblemseqpcapmapping AS m
        WHERE m.equipmentno COLLATE pg_catalog."C" = @equipment COLLATE pg_catalog."C"
        ORDER BY m.capitem COLLATE pg_catalog."C",m.condoperand COLLATE pg_catalog."C",m.capvalue COLLATE pg_catalog."C"
        LIMIT @limit OFFSET @offset;
        """;

    public Task<IReadOnlyList<Es108EquipmentRow>> EquipmentAsync(Es108EquipmentQuery query,CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        CheckOptionalKey(query.EquipmentNo,50);
        CheckOptionalKey(query.EquipmentType,50);
        CheckOptionalKey(query.CapItem,50);
        return ReadAsync(EquipmentSql,query.EquipmentNo,query.EquipmentType,query.CapItem,query.Page,
            reader=>new Es108EquipmentRow(reader.GetString(0),reader.GetBoolean(1),reader.GetBoolean(2)),ct);
    }

    public Task<IReadOnlyList<Es108MappingRow>> DetailsAsync(string equipmentNo,Es108ReadPage page,CancellationToken ct)
    {
        CheckKey(equipmentNo,50);
        return ReadAsync(DetailSql,equipmentNo,null,null,page,reader=>new Es108MappingRow(
            reader.GetString(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),
            reader.GetInt32(4),reader.GetString(5),Date(reader,6) ?? throw new InvalidOperationException("Missing creation timestamp."),
            Text(reader,7),Text(reader,8),Date(reader,9)),ct);
    }

    private async Task<IReadOnlyList<T>> ReadAsync<T>(string sql,string? equipment,string? type,string? cap,
        Es108ReadPage page,Func<NpgsqlDataReader,T> map,CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(page);
        if(page.Page is < 1 or > 10000 || page.PageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(page));
        ct.ThrowIfCancellationRequested();

        await using var connection=await dataSource.OpenConnectionAsync(ct);
        await using var transaction=await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);
        await using(var readOnly=new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction))
            await readOnly.ExecuteNonQueryAsync(ct);
        await using(var encoding=new NpgsqlCommand("SHOW server_encoding",connection,transaction))
            if(!string.Equals(await encoding.ExecuteScalarAsync(ct) as string,"UTF8",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("UTF-8 required.");

        await using var command=new NpgsqlCommand(sql,connection,transaction){CommandTimeout=5};
        AddText(command,"equipment",equipment);
        if(sql==EquipmentSql)
        {
            AddText(command,"type",type);
            AddText(command,"cap",cap);
        }
        command.Parameters.Add("limit",NpgsqlDbType.Integer).Value=page.Limit;
        command.Parameters.Add("offset",NpgsqlDbType.Integer).Value=page.Offset;
        var rows=new List<T>(page.Limit);
        await using(var reader=await command.ExecuteReaderAsync(ct))
            while(await reader.ReadAsync(ct))rows.Add(map(reader));
        await transaction.CommitAsync(ct);
        return rows;
    }

    private static void AddText(NpgsqlCommand command,string name,string? value) =>
        command.Parameters.Add(name,NpgsqlDbType.Text).Value=(object?)value ?? DBNull.Value;
    private static void CheckOptionalKey(string? value,int maxBytes) { if(value is not null)CheckKey(value,maxBytes); }
    private static void CheckKey(string? value,int maxBytes)
    {
        if(value is null || value.Length==0 || value.Contains('\0'))throw new ArgumentException("An exact key is required.");
        try
        {
            if(new UTF8Encoding(false,true).GetByteCount(value)>maxBytes)throw new ArgumentException("Key exceeds source length.");
        }
        catch(EncoderFallbackException){throw new ArgumentException("Invalid key.");}
    }
    private static string? Text(NpgsqlDataReader reader,int index)=>reader.IsDBNull(index)?null:reader.GetString(index);
    private static DateTime? Date(NpgsqlDataReader reader,int index)
    {
        if(reader.IsDBNull(index))return null;
        var value=reader.GetDateTime(index);
        return value.Kind==DateTimeKind.Unspecified?value:throw new InvalidOperationException("Timestamp without timezone required.");
    }
}

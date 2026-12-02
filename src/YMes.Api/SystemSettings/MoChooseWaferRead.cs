using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.SystemSettings;

// Gate and source are not registered by default. Server-derived Function and data-scope
// authorization must be established before registering either for production use.
public sealed record MoChooseWaferRow(string FunctionNo, string AssingInventoryNo, string? AssingVendorNo,
    string? AssingTableName, string PsNo, decimal MustChooseWafer, string MoClass, string? Description,
    string Creator, DateTime CreateDate, decimal? MustSameCassette, string? UseDoubleUnit,
    decimal? DataStamp, string? Reviser, DateTime? ReviseDate);
public sealed record MoChooseWaferQuery(string Search);
public sealed record MoChooseWaferResult(int Status, IReadOnlyList<MoChooseWaferRow>? Rows = null);
public interface IMoChooseWaferPermission { Task<bool> CanReadAsync(string actor, CancellationToken ct); }
public interface IMoChooseWaferSource { Task<IReadOnlyList<MoChooseWaferRow>> ReadAsync(MoChooseWaferQuery query, CancellationToken ct); }

public static class MoChooseWaferHandler
{
    public const int Limit=500;
    public static async Task<MoChooseWaferResult> ReadAsync(string? actor,string? search,IMoChooseWaferPermission gate,IMoChooseWaferSource source,CancellationToken ct=default)
    {
        if(string.IsNullOrWhiteSpace(actor))return new(401);
        try {
            if(!await gate.CanReadAsync(actor,ct))return new(403);
            if((search?.Length??0)>50 || !ValidText(search))return new(400);
            var rows=await source.ReadAsync(new(search??""),ct);
            return rows.Count>Limit?new(413):new(200,rows);
        } catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;} catch {return new(503);}
    }
    private static bool ValidText(string? text){if(text is null)return true;for(var i=0;i<text.Length;i++){
        if(text[i]=='\0')return false;
        if(char.IsHighSurrogate(text[i])){if(++i>=text.Length||!char.IsLowSurrogate(text[i]))return false;}
        else if(char.IsLowSurrogate(text[i]))return false;
    }return true;}
}
public static class MoChooseWaferCommand
{
    public static NpgsqlCommand Create(MoChooseWaferQuery query){
        var cmd=new NpgsqlCommand("""
          SELECT functionno,assinginventoryno,assingvendorno,assingtablename,psno,mustchoosewafer,moclass,description,
                 creator,createdate,mustsamecassette,usedoubleunit,datastamp,reviser,revisedate
          FROM "YMES".tblsysmochoosewafertable
          WHERE @search = '' OR position(upper(@search) in upper(functionno)) > 0
          ORDER BY functionno COLLATE "C" LIMIT 501
          """);
        cmd.CommandTimeout=5;cmd.Parameters.AddWithValue("search",NpgsqlDbType.Varchar,query.Search);return cmd;
    }
}
public sealed class PostgresMoChooseWaferSource(NpgsqlDataSource dataSource):IMoChooseWaferSource
{
    public async Task<IReadOnlyList<MoChooseWaferRow>> ReadAsync(MoChooseWaferQuery query,CancellationToken ct){
        await using var connection=await dataSource.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
        await using(var guard=new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction))await guard.ExecuteNonQueryAsync(ct);
        await using var cmd=MoChooseWaferCommand.Create(query);cmd.Connection=connection;cmd.Transaction=transaction;
        await using var r=await cmd.ExecuteReaderAsync(ct);var rows=new List<MoChooseWaferRow>();
        while(await r.ReadAsync(ct))rows.Add(new(r.GetString(0),r.GetString(1),r.IsDBNull(2)?null:r.GetString(2),r.IsDBNull(3)?null:r.GetString(3),r.GetString(4),r.GetDecimal(5),r.GetString(6),r.IsDBNull(7)?null:r.GetString(7),r.GetString(8),r.GetDateTime(9),r.IsDBNull(10)?null:r.GetDecimal(10),r.IsDBNull(11)?null:r.GetString(11),r.IsDBNull(12)?null:r.GetDecimal(12),r.IsDBNull(13)?null:r.GetString(13),r.IsDBNull(14)?null:r.GetDateTime(14)));
        return rows;
    }
}

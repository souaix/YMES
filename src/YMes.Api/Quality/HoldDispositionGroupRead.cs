using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Quality;

// Not registered by default. The eventual permission must authorize the complete source scope.
public sealed record HoldDispositionGroupRow(string GroupNo,string GroupName,string? DepartmentNo,string? Description,
    string? Creator,DateTime? CreateDate,int IssueState,decimal? DataStamp,string? Reviser,DateTime? ReviseDate);
public sealed record HoldDispositionGroupQuery(string Search);
public sealed record HoldDispositionGroupResult(int Status,IReadOnlyList<HoldDispositionGroupRow>? Rows=null);
public interface IHoldDispositionGroupReadPermission { Task<bool> CanReadAsync(string actor,CancellationToken ct); }
public interface IHoldDispositionGroupReadSource { Task<IReadOnlyList<HoldDispositionGroupRow>> ReadAsync(HoldDispositionGroupQuery query,CancellationToken ct); }

public static class HoldDispositionGroupReadHandler
{
    public const int Limit=500;
    public static async Task<HoldDispositionGroupResult> ReadAsync(string? actor,string? field,string? search,
        IHoldDispositionGroupReadPermission? permission=null,IHoldDispositionGroupReadSource? source=null,CancellationToken ct=default)
    {
        if(string.IsNullOrWhiteSpace(actor)) return new(401);
        if(permission is null || source is null) return new(503);
        try
        {
            if(!await permission.CanReadAsync(actor,ct)) return new(403);
            if((!string.IsNullOrEmpty(field) && !string.Equals(field,"GroupNo",StringComparison.Ordinal)) ||
               (string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(search)) || (search?.Length??0)>200 || !ValidText(search)) return new(400);
            var rows=await source.ReadAsync(new(search??""),ct);
            return rows.Count>Limit?new(413):new(200,rows);
        }
        catch(OperationCanceledException) when(ct.IsCancellationRequested){throw;}
        catch{return new(503);}
    }
    private static bool ValidText(string? value)
    {
        if(value is null)return true;
        for(var i=0;i<value.Length;i++)
        {
            if(value[i]=='\0' || char.IsLowSurrogate(value[i]))return false;
            if(char.IsHighSurrogate(value[i]) && (++i>=value.Length || !char.IsLowSurrogate(value[i])))return false;
        }
        return true;
    }
}
public static class HoldDispositionGroupReadCommand
{
    public static NpgsqlCommand Create(HoldDispositionGroupQuery query)
    {
        var command=new NpgsqlCommand("""
            SELECT groupno,groupname,departmentno,description,creator,createdate,issuestate,datastamp,reviser,revisedate
            FROM "YMES".tblqcholddispgroupbasis
            WHERE (@search='' OR position(upper(@search) in upper(groupno))>0)
            ORDER BY groupno COLLATE "C" LIMIT 501
            """){CommandTimeout=5};
        command.Parameters.AddWithValue("search",NpgsqlDbType.Varchar,query.Search);return command;
    }
}
public sealed class PostgresHoldDispositionGroupReadSource(NpgsqlDataSource dataSource):IHoldDispositionGroupReadSource
{
    public async Task<IReadOnlyList<HoldDispositionGroupRow>> ReadAsync(HoldDispositionGroupQuery query,CancellationToken ct)
    {
        await using var connection=await dataSource.OpenConnectionAsync(ct);
        await using var transaction=await connection.BeginTransactionAsync(ct);
        await using(var guard=new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction))await guard.ExecuteNonQueryAsync(ct);
        await using var cmd=HoldDispositionGroupReadCommand.Create(query);cmd.Connection=connection;cmd.Transaction=transaction;
        await using var r=await cmd.ExecuteReaderAsync(ct);var rows=new List<HoldDispositionGroupRow>();
        while(await r.ReadAsync(ct))rows.Add(new(r.GetString(0),r.GetString(1),Text(r,2),Text(r,3),Text(r,4),Time(r,5),
            checked((int)r.GetDecimal(6)),r.IsDBNull(7)?null:r.GetDecimal(7),Text(r,8),Time(r,9)));
        return rows;
    }
    private static string? Text(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetString(i);
    private static DateTime? Time(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetDateTime(i);
}

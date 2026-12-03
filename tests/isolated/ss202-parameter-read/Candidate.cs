using Npgsql;
using NpgsqlTypes;

namespace Ss202ParameterRead;

// Standalone candidate. A boolean gate cannot express row or field scope.
public sealed record ParameterRow(string ParameterNo, string ParameterName, string? TableName, string? FieldName,
    string? Condition, string? Description, int IssueState, int ParameterType, string? FunctionName,
    int ParameterClass, string? ShowName, decimal? DataStamp, string? Creator, DateTime? CreateDate,
    string? Reviser, DateTime? ReviseDate);
public sealed record Query(string Search, int? State, int Page, int PageSize) { public int Offset => checked((Page-1)*PageSize); }
public sealed record Result(int Status, IReadOnlyList<ParameterRow>? Rows = null, bool HasMore = false);
public interface IPermission { Task<bool> CanReadAsync(string actor, CancellationToken token); }
public interface ISource { Task<IReadOnlyList<ParameterRow>> ReadAsync(Query query, CancellationToken token); }
public static class Handler
{
    public static async Task<Result> ReadAsync(string? actor, string? search, int? state, int page, int size,
        IPermission? permission = null, ISource? source = null, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        if (permission is null || source is null) return new(503);
        try
        {
            if (!await permission.CanReadAsync(actor, token)) return new(403);
            if (page is < 1 or > 10000 || size is < 1 or > 100 || (search?.Length ?? 0) > 200 ||
                !ValidText(search) || (state.HasValue && state.Value is not (-1 or 0 or 1 or 2))) return new(400);
            var rows = await source.ReadAsync(new(search ?? "", state, page, size), token);
            if (rows.Count > size + 1) return new(503);
            return new(200, rows.Take(size).ToArray(), rows.Count > size);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool ValidText(string? value)
    {
        if (value is null) return true;
        for (var i=0;i<value.Length;i++)
        {
            if (value[i]=='\0' || char.IsLowSurrogate(value[i])) return false;
            if (char.IsHighSurrogate(value[i]) && (++i >= value.Length || !char.IsLowSurrogate(value[i]))) return false;
        }
        return true;
    }
}
public static class CommandFactory
{
    public static NpgsqlCommand Create(Query query)
    {
        var cmd=new NpgsqlCommand("""
            SELECT parameterno,parametername,tablename,fieldname,condition,description,issuestate,parametertype,
                   functionname,parameterclass,showname,datastamp,creator,createdate,reviser,revisedate
            FROM "YMES".tblsysmesparameter
            WHERE (@search='' OR position(upper(@search) in upper(parameterno))>0)
              AND (@state IS NULL OR issuestate=@state)
            ORDER BY parameterclass, parameterno COLLATE "C"
            LIMIT @take OFFSET @offset
            """) { CommandTimeout=5 };
        cmd.Parameters.AddWithValue("search",NpgsqlDbType.Varchar,query.Search);
        cmd.Parameters.AddWithValue("state",NpgsqlDbType.Numeric,query.State.HasValue ? (object)(decimal)query.State.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("take",NpgsqlDbType.Integer,query.PageSize+1);
        cmd.Parameters.AddWithValue("offset",NpgsqlDbType.Integer,query.Offset);
        return cmd;
    }
}
public sealed class PostgresSource(NpgsqlDataSource dataSource) : ISource
{
    public async Task<IReadOnlyList<ParameterRow>> ReadAsync(Query query,CancellationToken token)
    {
        await using var c=await dataSource.OpenConnectionAsync(token);
        await using var tx=await c.BeginTransactionAsync(token);
        await using(var guard=new NpgsqlCommand("SET TRANSACTION READ ONLY",c,tx)) await guard.ExecuteNonQueryAsync(token);
        await using var cmd=CommandFactory.Create(query); cmd.Connection=c; cmd.Transaction=tx;
        await using var r=await cmd.ExecuteReaderAsync(token); var rows=new List<ParameterRow>();
        while(await r.ReadAsync(token)) rows.Add(new(r.GetString(0),r.GetString(1),Text(r,2),Text(r,3),Text(r,4),Text(r,5),
            checked((int)r.GetDecimal(6)),checked((int)r.GetDecimal(7)),Text(r,8),checked((int)r.GetDecimal(9)),
            Text(r,10),r.IsDBNull(11)?null:r.GetDecimal(11),Text(r,12),Time(r,13),Text(r,14),Time(r,15)));
        return rows;
    }
    private static string? Text(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetString(i);
    private static DateTime? Time(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetDateTime(i);
}

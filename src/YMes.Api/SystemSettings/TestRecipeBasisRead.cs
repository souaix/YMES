using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.SystemSettings;

// Neither service is registered by default. A true permission must authorize the complete
// result scope, or the registered source must enforce a verified server-derived row scope.
public sealed record TestRecipeBasisRow(string TestRecipeType,string TestRecipeNo,string TestRecipeName,decimal TestRecipeClass,
    string PsNo,string? Description,string? DefaultValue,decimal TransferType,decimal DataType,string? SummaryTableName,
    string Creator,DateTime CreateDate,decimal IssueState,string? Reviser,DateTime? ReviseDate,string ConversionField,decimal? DataStamp);
public sealed record TestRecipeBasisQuery(int IssueState,string Search);
public sealed record TestRecipeBasisResult(int Status,IReadOnlyList<TestRecipeBasisRow>? Rows=null);
public interface ITestRecipeBasisReadPermission { Task<bool> CanReadAsync(string actor,CancellationToken ct); }
public interface ITestRecipeBasisReadSource { Task<IReadOnlyList<TestRecipeBasisRow>> ReadAsync(TestRecipeBasisQuery query,CancellationToken ct); }

public static class TestRecipeBasisReadHandler
{
    public const int Limit=500;
    public static async Task<TestRecipeBasisResult> ReadAsync(string? actor,int state,string? search,ITestRecipeBasisReadPermission gate,ITestRecipeBasisReadSource source,CancellationToken ct=default)
    {
        if(string.IsNullOrWhiteSpace(actor)) return new(401);
        try {
            if(!await gate.CanReadAsync(actor,ct)) return new(403);
            if(state is not (-1 or 0 or 1 or 2) || (search?.Length??0)>50 || !ValidText(search)) return new(400);
            var rows=await source.ReadAsync(new(state,search??""),ct);
            return rows.Count>Limit?new(413):new(200,rows);
        } catch(OperationCanceledException) when(ct.IsCancellationRequested) { throw; } catch { return new(503); }
    }
    private static bool ValidText(string? text){if(text is null)return true;for(var i=0;i<text.Length;i++){
        if(text[i]=='\0')return false;
        if(char.IsHighSurrogate(text[i])){if(++i>=text.Length||!char.IsLowSurrogate(text[i]))return false;}
        else if(char.IsLowSurrogate(text[i]))return false;
    }return true;}
}
public static class TestRecipeBasisReadCommand
{
    public static NpgsqlCommand Create(TestRecipeBasisQuery q){
        var cmd=new NpgsqlCommand("""
          SELECT testrecipetype,testrecipeno,testrecipename,testrecipeclass,psno,description,defaultvalue,transfertype,datatype,
                 summarytablename,creator,createdate,issuestate,reviser,revisedate,conversionfield,datastamp
          FROM "YMES".tblsystestrecipebasis
          WHERE issuestate=@state AND (@search='' OR position(upper(@search) in upper(testrecipetype || ' ' || testrecipeno))>0)
          ORDER BY testrecipetype COLLATE "C", testrecipeno COLLATE "C" LIMIT 501
          """);
        cmd.CommandTimeout=5;cmd.Parameters.AddWithValue("state",NpgsqlDbType.Integer,q.IssueState);
        cmd.Parameters.AddWithValue("search",NpgsqlDbType.Varchar,q.Search);return cmd;
    }
}
// The caller must supply an explicitly approved data source and enforce its authorization scope.
public sealed class PostgresTestRecipeBasisReadSource(NpgsqlDataSource dataSource):ITestRecipeBasisReadSource
{
    public async Task<IReadOnlyList<TestRecipeBasisRow>> ReadAsync(TestRecipeBasisQuery q,CancellationToken ct){
        await using var connection=await dataSource.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
        await using(var guard=new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction))await guard.ExecuteNonQueryAsync(ct);
        await using var cmd=TestRecipeBasisReadCommand.Create(q);cmd.Connection=connection;cmd.Transaction=transaction;
        await using var r=await cmd.ExecuteReaderAsync(ct);var rows=new List<TestRecipeBasisRow>();
        while(await r.ReadAsync(ct))rows.Add(new(r.GetString(0),r.GetString(1),r.GetString(2),r.GetDecimal(3),r.GetString(4),
            r.IsDBNull(5)?null:r.GetString(5),r.IsDBNull(6)?null:r.GetString(6),r.GetDecimal(7),r.GetDecimal(8),
            r.IsDBNull(9)?null:r.GetString(9),r.GetString(10),r.GetDateTime(11),r.GetDecimal(12),r.IsDBNull(13)?null:r.GetString(13),
            r.IsDBNull(14)?null:r.GetDateTime(14),r.GetString(15),r.IsDBNull(16)?null:r.GetDecimal(16)));
        return rows;
    }
}

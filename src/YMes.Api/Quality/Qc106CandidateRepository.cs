using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Quality;

// Local isolated candidate only. No controller or production policy provider.
public interface IQc106CandidatePolicy
{
    Task RequireAccessAsync(string action,string actor,CancellationToken token);
    Task<Qc106CandidateScope> GetScopeAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,string actor,string action,CancellationToken token);
    Task RequireCreateScopeAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,string actor,string reasonNo,Qc106CandidateValues values,CancellationToken token);
    Task RequireWriteScopeAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,string actor,string action,Qc106CandidateRow row,Qc106CandidateValues? proposed,CancellationToken token);
    Task RequireTypeAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,int reasonType,CancellationToken token);
    Task RequireCreateSafeAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,string reasonNo,CancellationToken token);
    Task RequireDeleteSafeAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,string reasonNo,CancellationToken token);
}

public sealed record Qc106CandidateScope(bool AllowAll,IReadOnlyList<string> AllowedKeys);
public sealed record Qc106CandidateRow(string ReasonNo,string ReasonName,int ReasonType,int ReasonLevel,string? Description,
    string? Creator,DateTime? CreateDate,int IssueState,string? ReasonSubType,decimal? DataStamp,string? Reviser,DateTime? ReviseDate,string RowVersion);
public sealed record Qc106CandidateValues(string ReasonName,int ReasonType,int ReasonLevel,string? ReasonSubType,string? Description);
public sealed class Qc106CandidateException(int statusCode,string message):Exception(message){public int StatusCode { get; }=statusCode;}

public sealed class Qc106CandidateRepository(NpgsqlDataSource source,IQc106CandidatePolicy policy)
{
    private const string Columns="reasonno,reasonname,reasontype::int,reasonlevel::int,description,creator,createdate,issuestate::int,reasonsubtype,datastamp,reviser,revisedate,xmin::text";
    public async Task<IReadOnlyList<Qc106CandidateRow>> ListAsync(string actor,string? pattern,CancellationToken token)
    {
        await policy.RequireAccessAsync("read",actor,token);
        if(pattern is {Length:>20} || pattern?.Contains('\0')==true || pattern?.Contains('\\')==true)throw Error(400,"Invalid ReasonNo LIKE pattern.");
        if(pattern is not null)try{_=new UTF8Encoding(false,true).GetByteCount(pattern);}catch(EncoderFallbackException){throw Error(400,"Invalid Unicode pattern.");}
        await using var c=await source.OpenConnectionAsync(token);
        await using var t=await c.BeginTransactionAsync(IsolationLevel.RepeatableRead,token);
        await using(var setup=new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='5s'",c,t))await setup.ExecuteNonQueryAsync(token);
        var scope=await ScopeAsync(c,t,actor,"read",token);
        await using var cmd=new NpgsqlCommand($"SELECT {Columns} FROM \"YMES\".tblqcreasonbasis WHERE (@scopeAll OR reasonno COLLATE \"C\"=ANY(@scopeKeys)) AND (@pattern IS NULL OR reasonno COLLATE \"C\" LIKE @pattern) ORDER BY reasonno COLLATE \"C\" LIMIT 501",c,t);
        BindScope(cmd,scope);Text(cmd,"pattern",pattern);var rows=new List<Qc106CandidateRow>();
        await using(var r=await cmd.ExecuteReaderAsync(token))while(await r.ReadAsync(token))rows.Add(Read(r));
        if(rows.Count>500)throw Error(413,"Too many reason rows; narrow the search.");
        await t.CommitAsync(token);return rows;
    }

    public async Task<Qc106CandidateRow> CreateAsync(string actor,string reasonNo,Qc106CandidateValues values,CancellationToken token)
    {
        await policy.RequireAccessAsync("create",actor,token);actor=Actor(actor);
        var key=NewKey(reasonNo);var v=Validate(values);
        await using var c=await source.OpenConnectionAsync(token);await using var t=await c.BeginTransactionAsync(token);
        await WriteTimeoutsAsync(c,t,token);await policy.RequireCreateScopeAsync(c,t,actor,key,v,token);await policy.RequireTypeAsync(c,t,v.ReasonType,token);
        await policy.RequireCreateSafeAsync(c,t,key,token);
        await RequireSubtypeAsync(c,t,v,token);
        await using var cmd=new NpgsqlCommand($"""
            INSERT INTO "YMES".tblqcreasonbasis(reasonno,reasonname,reasontype,reasonlevel,reasonsubtype,description,creator,createdate,issuestate,datastamp)
            VALUES(@key,@name,@type,@level,@subtype,@description,@actor,now(),0,0) RETURNING {Columns};
            """,c,t);
        BindValues(cmd,key,v,actor);
        try{await using var r=await cmd.ExecuteReaderAsync(token);if(!await r.ReadAsync(token))throw Error(503,"Insert returned no row.");var row=Read(r);await r.DisposeAsync();await t.CommitAsync(token);return row;}
        catch(PostgresException e) when(e.SqlState==PostgresErrorCodes.UniqueViolation){throw Error(409,"ReasonNo already exists.");}
    }

    public async Task<Qc106CandidateRow> UpdateAsync(string actor,string reasonNo,int expectedState,decimal? expectedStamp,string expectedRowVersion,Qc106CandidateValues values,CancellationToken token)
    {
        await policy.RequireAccessAsync("update",actor,token);actor=Actor(actor);
        var key=ExistingKey(reasonNo);var v=Validate(values);Stamp(expectedStamp);Version(expectedRowVersion);
        if(expectedState!=0)throw Error(409,"Only draft edits supported until Issue Control is available.");
        await using var c=await source.OpenConnectionAsync(token);await using var t=await c.BeginTransactionAsync(token);
        await WriteTimeoutsAsync(c,t,token);
        var scope=await ScopeAsync(c,t,actor,"update",token);var current=await LockRowAsync(c,t,key,scope,token);
        if(current.IssueState!=expectedState || current.DataStamp!=expectedStamp || current.RowVersion!=expectedRowVersion)throw Error(409,"Reason row or version changed.");
        await policy.RequireWriteScopeAsync(c,t,actor,"update",current,v,token);
        if(current.DataStamp==99999999999m)throw Error(409,"DataStamp cannot be incremented.");
        await policy.RequireTypeAsync(c,t,v.ReasonType,token);
        await RequireSubtypeAsync(c,t,v,token);
        await using var cmd=new NpgsqlCommand($"""
            UPDATE "YMES".tblqcreasonbasis SET reasonname=@name,reasontype=@type,reasonlevel=@level,reasonsubtype=@subtype,
              description=@description,reviser=@actor,revisedate=now(),datastamp=COALESCE(datastamp,0)+1
            WHERE reasonno COLLATE "C"=@key AND issuestate=0 AND datastamp IS NOT DISTINCT FROM @stamp AND xmin::text=@version
            RETURNING {Columns};
            """,c,t);
        BindValues(cmd,key,v,actor);Number(cmd,"stamp",expectedStamp);Text(cmd,"version",expectedRowVersion);
        await using var r=await cmd.ExecuteReaderAsync(token);if(!await r.ReadAsync(token))throw Error(409,"Reason row or version changed.");
        var row=Read(r);await r.DisposeAsync();await t.CommitAsync(token);return row;
    }

    public async Task<Qc106CandidateRow> DeleteAsync(string actor,string reasonNo,int expectedState,decimal? expectedStamp,string expectedRowVersion,CancellationToken token)
    {
        await policy.RequireAccessAsync("delete",actor,token);actor=Actor(actor);
        var key=ExistingKey(reasonNo);Stamp(expectedStamp);Version(expectedRowVersion);
        if(expectedState is not (-1 or 0 or 2))throw Error(409,"Unsupported issue state.");
        await using var c=await source.OpenConnectionAsync(token);await using var t=await c.BeginTransactionAsync(token);
        await WriteTimeoutsAsync(c,t,token);
        var scope=await ScopeAsync(c,t,actor,"delete",token);var current=await LockRowAsync(c,t,key,scope,token);
        if(current.IssueState!=expectedState || current.DataStamp!=expectedStamp || current.RowVersion!=expectedRowVersion)throw Error(409,"Reason row or version changed.");
        await policy.RequireWriteScopeAsync(c,t,actor,"delete",current,null,token);
        if(expectedState==2 && current.DataStamp==99999999999m)throw Error(409,"DataStamp cannot be incremented.");
        await policy.RequireDeleteSafeAsync(c,t,key,token);
        var sql=expectedState==2
            ? $"UPDATE \"YMES\".tblqcreasonbasis SET issuestate=-1,reviser=@actor,revisedate=now(),datastamp=COALESCE(datastamp,0)+1 WHERE reasonno COLLATE \"C\"=@key AND issuestate=@state AND datastamp IS NOT DISTINCT FROM @stamp AND xmin::text=@version RETURNING {Columns}"
            : $"DELETE FROM \"YMES\".tblqcreasonbasis WHERE reasonno COLLATE \"C\"=@key AND issuestate=@state AND datastamp IS NOT DISTINCT FROM @stamp AND xmin::text=@version RETURNING {Columns}";
        await using var cmd=new NpgsqlCommand(sql,c,t);Text(cmd,"key",key);Text(cmd,"actor",actor);
        cmd.Parameters.AddWithValue("state",NpgsqlDbType.Integer,expectedState);Number(cmd,"stamp",expectedStamp);Text(cmd,"version",expectedRowVersion);
        await using var result=await cmd.ExecuteReaderAsync(token);if(!await result.ReadAsync(token))throw Error(409,"Reason row or version changed.");
        var final=Read(result);await result.DisposeAsync();await t.CommitAsync(token);return final;
    }

    private static async Task RequireSubtypeAsync(NpgsqlConnection c,NpgsqlTransaction t,Qc106CandidateValues v,CancellationToken token)
    {
        if(v.ReasonSubType is null)return;
        await using var cmd=new NpgsqlCommand("SELECT reasonsubtype FROM \"YMES\".tblqcreasonsubtypebasis WHERE reasonsubtype COLLATE \"C\"=@subtype AND reasontype=@type AND issuestate=2 FOR SHARE",c,t);
        Text(cmd,"subtype",v.ReasonSubType);cmd.Parameters.AddWithValue("type",NpgsqlDbType.Integer,v.ReasonType);
        if(await cmd.ExecuteScalarAsync(token) is not string key || !StringComparer.Ordinal.Equals(key,v.ReasonSubType))throw Error(409,"Subtype not approved or type mismatch.");
    }
    private static async Task WriteTimeoutsAsync(NpgsqlConnection c,NpgsqlTransaction t,CancellationToken token)
    {await using var cmd=new NpgsqlCommand("SET LOCAL lock_timeout='3s'; SET LOCAL statement_timeout='5s'",c,t);await cmd.ExecuteNonQueryAsync(token);}
    private async Task<Qc106CandidateScope> ScopeAsync(NpgsqlConnection c,NpgsqlTransaction t,string actor,string action,CancellationToken token)
    {
        var scope=await policy.GetScopeAsync(c,t,actor,action,token) ?? throw Error(503,"Scope provider unavailable.");
        if(scope.AllowedKeys is null || scope.AllowedKeys.Count>10000)throw Error(503,"Invalid authorization scope.");
        foreach(var key in scope.AllowedKeys)_=ExistingKey(key);
        return scope;
    }
    private static void BindScope(NpgsqlCommand cmd,Qc106CandidateScope scope)
    {cmd.Parameters.AddWithValue("scopeAll",NpgsqlDbType.Boolean,scope.AllowAll);cmd.Parameters.AddWithValue("scopeKeys",NpgsqlDbType.Array|NpgsqlDbType.Varchar,scope.AllowedKeys.ToArray());}
    private static async Task<Qc106CandidateRow> LockRowAsync(NpgsqlConnection c,NpgsqlTransaction t,string key,Qc106CandidateScope scope,CancellationToken token)
    {
        await using var cmd=new NpgsqlCommand($"SELECT {Columns} FROM \"YMES\".tblqcreasonbasis WHERE reasonno COLLATE \"C\"=@key AND (@scopeAll OR reasonno COLLATE \"C\"=ANY(@scopeKeys)) FOR UPDATE",c,t);
        BindScope(cmd,scope);Text(cmd,"key",key);await using var r=await cmd.ExecuteReaderAsync(token);
        if(!await r.ReadAsync(token))throw Error(404,"Reason not found.");var row=Read(r);
        if(!StringComparer.Ordinal.Equals(row.ReasonNo,key))throw Error(409,"Reason identity mismatch.");return row;
    }
    private static Qc106CandidateValues Validate(Qc106CandidateValues v)
    {
        ArgumentNullException.ThrowIfNull(v);
        if(v.ReasonType is <-9 or >9 || v.ReasonLevel is <0 or >9)throw Error(400,"Invalid reason type or level.");
        var name=TextValue(v.ReasonName,100,"ReasonName",true)!;
        return v with {ReasonName=name,ReasonSubType=TextValue(v.ReasonSubType,50,"ReasonSubType",false),Description=TextValue(v.Description,255,"Description",false,allowNewlines:true)};
    }
    private static string Actor(string value)=>TextValue(value,10,"Actor",true)!;
    private static string NewKey(string value)
    {
        var result=TextValue(value,20,"ReasonNo",true)!.Trim().ToUpperInvariant();
        if(result.Length>20 || result.Contains(',') || result.Contains('，'))throw Error(400,"Invalid ReasonNo.");
        return result;
    }
    private static string ExistingKey(string value)=>TextValue(value,20,"ReasonNo",true)!;
    private static string? TextValue(string? value,int max,string field,bool required,bool allowNewlines=false)
    {
        if(value is null || value.Length==0){if(required)throw Error(400,$"{field} required.");return null;}
        if(string.IsNullOrWhiteSpace(value)||value.Length>max||value.Contains('\0')||value.Any(c=>char.IsControl(c) && !(allowNewlines && c is '\r' or '\n' or '\t')))throw Error(400,$"Invalid {field}.");
        try{_=new UTF8Encoding(false,true).GetByteCount(value);}catch(EncoderFallbackException){throw Error(400,$"Invalid Unicode in {field}.");}
        return value;
    }
    private static void Stamp(decimal? stamp){if(stamp is not null && (stamp!=decimal.Truncate(stamp.Value) || stamp < -99999999999m || stamp > 99999999999m))throw Error(400,"Invalid DataStamp.");}
    private static void Version(string value){if(!uint.TryParse(value,out _))throw Error(400,"Invalid row version.");}
    private static void BindValues(NpgsqlCommand cmd,string key,Qc106CandidateValues v,string actor)
    {Text(cmd,"key",key);Text(cmd,"name",v.ReasonName);cmd.Parameters.AddWithValue("type",NpgsqlDbType.Integer,v.ReasonType);cmd.Parameters.AddWithValue("level",NpgsqlDbType.Integer,v.ReasonLevel);Text(cmd,"subtype",v.ReasonSubType);Text(cmd,"description",v.Description);Text(cmd,"actor",actor);}
    private static void Text(NpgsqlCommand cmd,string name,string? value)=>cmd.Parameters.Add(name,NpgsqlDbType.Varchar).Value=(object?)value??DBNull.Value;
    private static void Number(NpgsqlCommand cmd,string name,decimal? value)=>cmd.Parameters.Add(name,NpgsqlDbType.Numeric).Value=(object?)value??DBNull.Value;
    private static Qc106CandidateRow Read(NpgsqlDataReader r)=>new(r.GetString(0),r.GetString(1),r.GetInt32(2),r.GetInt32(3),r.IsDBNull(4)?null:r.GetString(4),r.IsDBNull(5)?null:r.GetString(5),r.IsDBNull(6)?null:r.GetDateTime(6),r.GetInt32(7),r.IsDBNull(8)?null:r.GetString(8),r.IsDBNull(9)?null:r.GetDecimal(9),r.IsDBNull(10)?null:r.GetString(10),r.IsDBNull(11)?null:r.GetDateTime(11),r.GetString(12));
    private static Qc106CandidateException Error(int status,string message)=>new(status,message);
}

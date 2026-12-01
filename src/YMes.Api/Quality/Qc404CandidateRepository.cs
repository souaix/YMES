using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Quality;

// Isolated candidate only. No controller/DI or production authorization/Issue workflow.
// State 2 editing fails closed until Issue Control is implemented and authorized.
public sealed class Qc404CandidateRepository(NpgsqlDataSource source)
{
    private const string Columns = "holddescriptionid,mclassno,holddescription,description,creator,createdate,issuestate::int,datastamp,reviser,revisedate,xmin::text";
    private const decimal MaxStamp = 99_999_999_999m;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    public async Task<IReadOnlyList<Qc404CandidateRow>> ListAsync(string? pattern, int limit, CancellationToken ct)
    {
        if (limit is < 1 or > 500) throw new ArgumentOutOfRangeException(nameof(limit));
        if (pattern is not null)
        {
            if (pattern.Contains('\\')) throw new ArgumentException("Invalid search pattern.", nameof(pattern));
            Require(pattern,30,nameof(pattern));
        }
        await using var c = await source.OpenConnectionAsync(ct);
        await using var t = await c.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await ConfigureAsync(c, t, true, ct);
        await using var cmd = new NpgsqlCommand($"SELECT {Columns} FROM \"YMES\".tblqcholddescription WHERE @pattern IS NULL OR mclassno COLLATE \"C\" LIKE @pattern ORDER BY mclassno COLLATE \"C\",holddescriptionid COLLATE \"C\" LIMIT @limit", c, t);
        Text(cmd, "pattern", pattern); cmd.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, limit + 1);
        var rows = new List<Qc404CandidateRow>();
        await using (var r = await cmd.ExecuteReaderAsync(ct)) while (await r.ReadAsync(ct)) rows.Add(Read(r));
        if(rows.Count > limit) throw new Qc404CandidateException("TooManyRows");
        await t.CommitAsync(ct);
        return rows;
    }

    public async Task<Qc404CandidateRow> CreateAsync(string mClassNo, string holdDescription, string? description, string actor, CancellationToken ct)
    {
        Require(mClassNo, 30, nameof(mClassNo)); Require(holdDescription, 4000, nameof(holdDescription));
        Optional(description, 255, nameof(description)); Require(actor, 10, nameof(actor));
        var id = Guid.NewGuid().ToString("D");
        await using var c = await source.OpenConnectionAsync(ct);
        await using var t = await c.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await ConfigureAsync(c, t, false, ct);
        // Share lock prevents deactivation/deletion before this insert commits.
        await using (var parent = new NpgsqlCommand("SELECT 1 FROM \"YMES\".tblqcmclassbasis WHERE mclassno COLLATE \"C\"=@parent AND issuestate=2 FOR SHARE", c, t))
        {
            Text(parent, "parent", mClassNo);
            if (await parent.ExecuteScalarAsync(ct) is null) throw new Qc404CandidateException("ParentNotApproved");
        }
        await using var cmd = new NpgsqlCommand($"INSERT INTO \"YMES\".tblqcholddescription(holddescriptionid,mclassno,holddescription,description,creator,createdate,issuestate,datastamp) VALUES(@id,@parent,@hold,@description,@actor,localtimestamp,0,0) RETURNING {Columns}", c, t);
        Text(cmd, "id", id); Text(cmd, "parent", mClassNo); Text(cmd, "hold", holdDescription); Text(cmd, "description", EmptyToNull(description)); Text(cmd, "actor", actor);
        var row = await OneAsync(cmd, ct); await t.CommitAsync(ct); return row;
    }

    public async Task<Qc404CandidateRow> UpdateAsync(string id, int expectedState, decimal? expectedStamp, string expectedVersion, string? description, string actor, CancellationToken ct)
    {
        ValidateIdentity(id, expectedState, expectedStamp, expectedVersion, actor); Optional(description, 255, nameof(description));
        if (expectedState != 0) throw new Qc404CandidateException("IssueControlUnavailable");
        await using var c = await source.OpenConnectionAsync(ct);
        await using var t = await c.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await ConfigureAsync(c, t, false, ct);
        await using var cmd = new NpgsqlCommand($"UPDATE \"YMES\".tblqcholddescription SET description=@description,reviser=@actor,revisedate=localtimestamp,datastamp=COALESCE(datastamp,0)+1 WHERE holddescriptionid COLLATE \"C\"=@id AND issuestate=@state AND datastamp IS NOT DISTINCT FROM @stamp AND xmin=@version::xid AND (datastamp IS NULL OR datastamp < @max) RETURNING {Columns}", c, t);
        Identity(cmd,id,expectedState,expectedStamp,expectedVersion,actor); Text(cmd,"description",EmptyToNull(description)); cmd.Parameters.AddWithValue("max",NpgsqlDbType.Numeric,MaxStamp);
        var row = await OneAsync(cmd, ct); await t.CommitAsync(ct); return row;
    }

    public async Task<Qc404CandidateRow> DeleteAsync(string id, int expectedState, decimal? expectedStamp, string expectedVersion, string actor, CancellationToken ct)
    {
        ValidateIdentity(id, expectedState, expectedStamp, expectedVersion, actor);
        if (expectedState is not (0 or -1 or 2)) throw new Qc404CandidateException("StateRejected");
        await using var c = await source.OpenConnectionAsync(ct);
        await using var t = await c.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await ConfigureAsync(c, t, false, ct);
        var sql = expectedState == 2
            ? $"UPDATE \"YMES\".tblqcholddescription SET issuestate=-1,reviser=@actor,revisedate=localtimestamp,datastamp=COALESCE(datastamp,0)+1 WHERE holddescriptionid COLLATE \"C\"=@id AND issuestate=@state AND datastamp IS NOT DISTINCT FROM @stamp AND xmin=@version::xid AND (datastamp IS NULL OR datastamp < @max) RETURNING {Columns}"
            : $"DELETE FROM \"YMES\".tblqcholddescription WHERE holddescriptionid COLLATE \"C\"=@id AND issuestate=@state AND datastamp IS NOT DISTINCT FROM @stamp AND xmin=@version::xid RETURNING {Columns}";
        await using var cmd = new NpgsqlCommand(sql, c, t);
        Identity(cmd,id,expectedState,expectedStamp,expectedVersion,actor);
        if(expectedState == 2) cmd.Parameters.AddWithValue("max",NpgsqlDbType.Numeric,MaxStamp);
        var row = await OneAsync(cmd, ct); await t.CommitAsync(ct); return row;
    }

    private static async Task ConfigureAsync(NpgsqlConnection c, NpgsqlTransaction t, bool readOnly, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(readOnly ? "SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='5s';" : "SET LOCAL statement_timeout='5s';", c, t);
        await cmd.ExecuteNonQueryAsync(ct);
    }
    private static async Task<Qc404CandidateRow> OneAsync(NpgsqlCommand cmd, CancellationToken ct)
    {
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) throw new Qc404CandidateException("ConflictOrMissing");
        var row = Read(r);
        if (await r.ReadAsync(ct)) throw new Qc404CandidateException("UnexpectedMultiplicity");
        return row;
    }
    private static Qc404CandidateRow Read(NpgsqlDataReader r) => new(r.GetString(0),r.GetString(1),r.GetString(2),r.IsDBNull(3)?null:r.GetString(3),r.IsDBNull(4)?null:r.GetString(4),r.IsDBNull(5)?null:r.GetDateTime(5),r.GetInt32(6),r.IsDBNull(7)?null:r.GetDecimal(7),r.IsDBNull(8)?null:r.GetString(8),r.IsDBNull(9)?null:r.GetDateTime(9),r.GetString(10));
    private static void Text(NpgsqlCommand cmd, string name, string? value) => cmd.Parameters.Add(new NpgsqlParameter(name,NpgsqlDbType.Varchar){Value=(object?)value ?? DBNull.Value});
    private static void Identity(NpgsqlCommand cmd,string id,int state,decimal? stamp,string version,string actor)
    {
        Text(cmd,"id",id); Text(cmd,"actor",actor); Text(cmd,"version",version); cmd.Parameters.AddWithValue("state",NpgsqlDbType.Integer,state);
        cmd.Parameters.Add(new NpgsqlParameter("stamp",NpgsqlDbType.Numeric){Value=(object?)stamp ?? DBNull.Value});
    }
    private static void ValidateIdentity(string id,int state,decimal? stamp,string version,string actor)
    {
        Require(id,50,nameof(id)); Require(actor,10,nameof(actor));
        if(!uint.TryParse(version,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out _) || state is < -1 or > 2 || stamp is < 0 or > MaxStamp || (stamp.HasValue && decimal.Truncate(stamp.Value)!=stamp.Value)) throw new ArgumentException("Invalid version or state.");
    }
    private static void Require(string s,int bytes,string name)
    {
        if(string.IsNullOrWhiteSpace(s) || s.Contains('\0') || ByteCount(s,name)>bytes) throw new ArgumentException("Invalid required value.",name);
    }
    private static void Optional(string? s,int bytes,string name)
    {
        if(s is not null && (s.Contains('\0') || ByteCount(s,name)>bytes)) throw new ArgumentException("Invalid optional value.",name);
    }
    private static int ByteCount(string value,string name)
    {
        try { return StrictUtf8.GetByteCount(value); }
        catch (EncoderFallbackException) { throw new ArgumentException("Invalid Unicode.",name); }
    }
    private static string? EmptyToNull(string? value) => value is { Length: 0 } ? null : value;
}

public sealed record Qc404CandidateRow(string Id,string MClassNo,string HoldDescription,string? Description,string? Creator,DateTime? CreateDate,int IssueState,decimal? DataStamp,string? Reviser,DateTime? ReviseDate,string Version);
public sealed class Qc404CandidateException(string code) : Exception(code) { public string Code { get; } = code; }

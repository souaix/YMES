using System.Data;
using Npgsql;

namespace Ss309SerialRuleRead;

// Isolated candidate only. Caller must authorize the full row scope before opening a snapshot.
public sealed class PostgresSnapshotFactory(NpgsqlDataSource dataSource) : IRuleSnapshotFactory
{
    public async Task<IRuleReadSnapshot> OpenAsync(CancellationToken token)
    {
        var connection = await dataSource.OpenConnectionAsync(token);
        NpgsqlTransaction? transaction = null;
        try
        {
            transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
            await using var guard = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction);
            await guard.ExecuteNonQueryAsync(token);
            return new PostgresSnapshot(connection, transaction);
        }
        catch
        {
            try { if (transaction is not null) await transaction.DisposeAsync(); }
            finally { await connection.DisposeAsync(); }
            throw;
        }
    }
}

public sealed class PostgresSnapshot(NpgsqlConnection connection, NpgsqlTransaction transaction) : IRuleReadSnapshot
{
    public async Task<IReadOnlyList<RuleHeader>> ListAsync(ListQuery query, CancellationToken token)
    {
        await using var command=RuleCommands.List(query); Bind(command);
        await using var reader=await command.ExecuteReaderAsync(token); var rows=new List<RuleHeader>();
        while(await reader.ReadAsync(token))
        {
            var row=HeaderRow(reader);
            if (!string.Equals(row.SerialType,query.SerialType,StringComparison.Ordinal)) throw new InvalidOperationException("Ambiguous serial type");
            rows.Add(row);
        }
        return rows;
    }
    public async Task<RuleHeader?> HeaderAsync(string serialType,string serialTypeNo,CancellationToken token)
    {
        await using var command=RuleCommands.Header(serialType,serialTypeNo); Bind(command);
        await using var reader=await command.ExecuteReaderAsync(token);
        if(!await reader.ReadAsync(token)) return null;
        var row=HeaderRow(reader);
        if(!string.Equals(row.SerialType,serialType,StringComparison.Ordinal) || !string.Equals(row.SerialTypeNo,serialTypeNo,StringComparison.Ordinal) || await reader.ReadAsync(token))
            throw new InvalidOperationException("Ambiguous rule identity");
        return row;
    }
    public async Task<IReadOnlyList<RuleDetail>> DetailsAsync(string serialType,string serialTypeNo,int take,CancellationToken token)
    {
        if(take is <1 or >CandidateHandler.MaximumDetails+1) throw new ArgumentOutOfRangeException(nameof(take));
        await using var command=RuleCommands.Details(serialType,serialTypeNo); Bind(command); command.Parameters["limit"].Value=take;
        await using var reader=await command.ExecuteReaderAsync(token);var rows=new List<RuleDetail>();
        while(await reader.ReadAsync(token))
        {
            var row=DetailRow(reader);
            if(!string.Equals(row.SerialType,serialType,StringComparison.Ordinal) || !string.Equals(row.SerialTypeNo,serialTypeNo,StringComparison.Ordinal)) throw new InvalidOperationException("Ambiguous rule detail identity");
            rows.Add(row);
        }
        return rows;
    }
    private void Bind(NpgsqlCommand command){command.Connection=connection;command.Transaction=transaction;}
    private static string? Text(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetString(i);
    private static DateTime? Time(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetDateTime(i);
    private static decimal? Number(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetDecimal(i);
    private static RuleHeader HeaderRow(NpgsqlDataReader r)=>new(r.GetString(0),r.GetDecimal(1),r.GetString(2),r.GetDateTime(3),Text(r,4),Time(r,5),Text(r,6),r.GetString(7),Number(r,8));
    private static RuleDetail DetailRow(NpgsqlDataReader r)=>new(r.GetString(0),r.GetDecimal(1),r.GetString(2),r.GetDecimal(3),r.GetDecimal(4),Number(r,5),Text(r,6),Number(r,7),Text(r,8),r.GetString(9),Number(r,10),Text(r,11),Number(r,12));
    public async ValueTask DisposeAsync(){try{await transaction.DisposeAsync();}finally{await connection.DisposeAsync();}}
}

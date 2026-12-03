using Npgsql;

namespace Ss308BinRead;

// Standalone test candidate: no registration, credentials, production grants or writes.
public sealed class PostgresBinSource(NpgsqlDataSource dataSource) : IBinSource
{
    public async Task<IReadOnlyList<BinRow>> ReadAsync(BinQuery query,CancellationToken token)
    {
        await using var connection=await dataSource.OpenConnectionAsync(token);
        await using var transaction=await connection.BeginTransactionAsync(token);
        await using(var guard=new NpgsqlCommand("SET TRANSACTION READ ONLY",connection,transaction)) await guard.ExecuteNonQueryAsync(token);
        await using var command=BinCommand.Create(query); command.Connection=connection;command.Transaction=transaction;
        await using var reader=await command.ExecuteReaderAsync(token);var rows=new List<BinRow>();
        while(await reader.ReadAsync(token)) rows.Add(new(reader.GetString(0),Number(reader,1),Number(reader,2),Text(reader,3),Time(reader,4),Text(reader,5),Time(reader,6)));
        return rows;
    }
    private static decimal? Number(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetDecimal(i);
    private static string? Text(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetString(i);
    private static DateTime? Time(NpgsqlDataReader r,int i)=>r.IsDBNull(i)?null:r.GetDateTime(i);
}

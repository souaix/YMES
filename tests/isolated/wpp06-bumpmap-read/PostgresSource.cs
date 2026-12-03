using Npgsql;

namespace Wpp06BumpMapRead;

// Isolated test candidate. No registration, credentials, or production permission are supplied.
public sealed class PostgresBumpSource(NpgsqlDataSource dataSource) : IBumpSource
{
    public async Task<IReadOnlyList<BumpRow>> ReadAsync(ReadQuery query, CancellationToken token)
    {
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(token);
        await using (var guard = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            await guard.ExecuteNonQueryAsync(token);
        await using var command = BumpCommand.Create(query);
        command.Connection = connection;
        command.Transaction = transaction;
        await using var reader = await command.ExecuteReaderAsync(token);
        var rows = new List<BumpRow>();
        while (await reader.ReadAsync(token))
            rows.Add(new(reader.GetString(0), reader.GetDecimal(1), reader.GetString(2), reader.GetString(3), reader.GetDateTime(4)));
        return rows;
    }
}

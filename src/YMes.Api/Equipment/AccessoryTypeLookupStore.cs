using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Equipment;

public sealed record AccessoryTypeOption(string AccessoryType, string AccessoryCategory);

public interface IAccessoryTypeLookupStore
{
    Task<IReadOnlyList<AccessoryTypeOption>> ListAsync(CancellationToken cancellationToken);
}

public sealed class PostgresAccessoryTypeLookupStore(NpgsqlDataSource dataSource) : IAccessoryTypeLookupStore
{
    public const int MaxRows = 500;
    public static NpgsqlCommand CreateCommand()
    {
        var command = new NpgsqlCommand("""
            SELECT accessorytype,accessorycategory
            FROM "YMES".tbleqpaccessorytype
            WHERE issuestate=@state
            ORDER BY accessorytype COLLATE "C"
            LIMIT 501
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("state", NpgsqlDbType.Integer, 2);
        return command;
    }
    public async Task<IReadOnlyList<AccessoryTypeOption>> ListAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand();
        command.Connection = connection;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var rows = new List<AccessoryTypeOption>();
        while (await reader.ReadAsync(cancellationToken)) rows.Add(new(reader.GetString(0), reader.GetString(1)));
        return rows;
    }
}

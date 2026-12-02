using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Equipment;

public sealed record CarrierCategoryItem(string CarrierCategory, string? Description, int IssueState,
    decimal? DataStamp, string? Creator, DateTime? CreateDate, string? Reviser, DateTime? ReviseDate);

public interface ICarrierCategoryReadStore
{
    Task<IReadOnlyList<CarrierCategoryItem>> ListAsync(int issueState, string? term, CancellationToken cancellationToken);
}

public sealed class PostgresCarrierCategoryReadStore(NpgsqlDataSource dataSource) : ICarrierCategoryReadStore
{
    public const int MaxRows = 500;
    public static NpgsqlCommand CreateCommand(int issueState, string? term)
    {
        var command = new NpgsqlCommand("""
            SELECT carriercategory,description,issuestate::integer,datastamp,creator,createdate,reviser,revisedate
            FROM "YMES".tbleqpcarriercategory
            WHERE issuestate=@state AND (@term IS NULL OR position(lower(@term) in lower(carriercategory))>0)
            ORDER BY carriercategory COLLATE "C"
            LIMIT 501
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("state", NpgsqlDbType.Integer, issueState);
        command.Parameters.AddWithValue("term", NpgsqlDbType.Text, (object?)term ?? DBNull.Value);
        return command;
    }
    public async Task<IReadOnlyList<CarrierCategoryItem>> ListAsync(int issueState, string? term, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(issueState, term);
        command.Connection = connection;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var rows = new List<CarrierCategoryItem>();
        while (await reader.ReadAsync(cancellationToken))
            rows.Add(new(reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetString(1), reader.GetInt32(2),
                reader.IsDBNull(3) ? null : reader.GetDecimal(3), reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetDateTime(5), reader.IsDBNull(6) ? null : reader.GetString(6),
                reader.IsDBNull(7) ? null : reader.GetDateTime(7)));
        return rows;
    }
}

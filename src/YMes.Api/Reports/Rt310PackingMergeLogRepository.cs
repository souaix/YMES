using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Reports;

public sealed class Rt310PackingMergeLogRepository(NpgsqlDataSource dataSource)
{
    private const int CommandTimeoutSeconds = 6;

    private const string SearchSql = """
        SELECT mono,
               frompacklevel, frompackno, frompackname, frompackopno, frompacktype, frompackqty,
               topacklevel, topackno, topackname, topackopno, topacktype, topackqty,
               action, creator, createdate
        FROM "YMES".tblinvpackmergelog
        WHERE (@moNo IS NULL OR mono = @moNo)
          AND (@fromPackNo IS NULL OR left(frompackno, char_length(@fromPackNo)) = @fromPackNo)
          AND (@toPackNo IS NULL OR left(topackno, char_length(@toPackNo)) = @toPackNo)
          AND (@eventAction IS NULL OR action = @eventAction)
          AND (@startDate IS NULL OR (createdate >= @startDate AND createdate <= @endDate))
        ORDER BY createdate ASC,
                 mono ASC,
                 frompacklevel ASC, frompackno ASC, frompackname ASC, frompackopno ASC, frompacktype ASC, frompackqty ASC,
                 topacklevel ASC, topackno ASC, topackname ASC, topackopno ASC, topacktype ASC, topackqty ASC,
                 action ASC, creator ASC
        LIMIT @take;
        """;

    public async Task<Rt310PackingMergeLogSearchResult> SearchAsync(
        Rt310PackingMergeLogFilter filter,
        int maximumRows,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await SetReadOnlyAsync(connection, transaction, cancellationToken);

        var rows = new List<Rt310PackingMergeLogRow>(maximumRows + 1);
        await using (var command = new NpgsqlCommand(SearchSql, connection, transaction)
        {
            CommandTimeout = CommandTimeoutSeconds
        })
        {
            command.Parameters.Add(new NpgsqlParameter("moNo", NpgsqlDbType.Varchar)
            {
                Value = (object?)filter.MoNo ?? DBNull.Value
            });
            command.Parameters.Add(new NpgsqlParameter("fromPackNo", NpgsqlDbType.Varchar)
            {
                Value = (object?)filter.FromPackNo ?? DBNull.Value
            });
            command.Parameters.Add(new NpgsqlParameter("toPackNo", NpgsqlDbType.Varchar)
            {
                Value = (object?)filter.ToPackNo ?? DBNull.Value
            });
            command.Parameters.Add(new NpgsqlParameter("eventAction", NpgsqlDbType.Numeric)
            {
                Value = filter.EventAction is { } action ? (decimal)action : DBNull.Value
            });
            command.Parameters.Add(new NpgsqlParameter("startDate", NpgsqlDbType.Timestamp)
            {
                Value = (object?)filter.StartDate ?? DBNull.Value
            });
            command.Parameters.Add(new NpgsqlParameter("endDate", NpgsqlDbType.Timestamp)
            {
                Value = (object?)filter.EndDate ?? DBNull.Value
            });
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, maximumRows + 1);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add(new Rt310PackingMergeLogRow(
                    reader.GetString(0),
                    DecimalToInt(reader, 1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    DecimalToInt(reader, 5),
                    reader.GetDecimal(6),
                    DecimalToInt(reader, 7),
                    reader.GetString(8),
                    reader.GetString(9),
                    reader.GetString(10),
                    DecimalToInt(reader, 11),
                    reader.GetDecimal(12),
                    DecimalToInt(reader, 13),
                    reader.GetString(14),
                    reader.GetDateTime(15)));
            }
        }

        await transaction.CommitAsync(cancellationToken);
        if (rows.Count > maximumRows)
            return new Rt310PackingMergeLogSearchResult([], true);

        return new Rt310PackingMergeLogSearchResult(rows, false);
    }

    private static async Task SetReadOnlyAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        CancellationToken cancellationToken)
    {
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY;", connection, transaction))
            await readOnly.ExecuteNonQueryAsync(cancellationToken);
        await using (var timeout = new NpgsqlCommand("SET LOCAL statement_timeout = '5s';", connection, transaction))
            await timeout.ExecuteNonQueryAsync(cancellationToken);
    }

    private static int DecimalToInt(NpgsqlDataReader reader, int ordinal) => decimal.ToInt32(reader.GetDecimal(ordinal));
}

public sealed record Rt310PackingMergeLogFilter(
    string? FromPackNo,
    string? ToPackNo,
    string? MoNo,
    int? EventAction,
    DateTime? StartDate,
    DateTime? EndDate)
{
    public bool HasCondition => FromPackNo is not null || ToPackNo is not null || MoNo is not null ||
                                EventAction is not null || (StartDate is not null && EndDate is not null);
}

public sealed record Rt310PackingMergeLogSearchResult(
    IReadOnlyList<Rt310PackingMergeLogRow> Items,
    bool TooMany);

public sealed record Rt310PackingMergeLogRow(
    string MoNo,
    int FromPackLevel,
    string FromPackNo,
    string FromPackName,
    string FromPackOpNo,
    int FromPackType,
    decimal FromPackQty,
    int ToPackLevel,
    string ToPackNo,
    string ToPackName,
    string ToPackOpNo,
    int ToPackType,
    decimal ToPackQty,
    int EventAction,
    string Executor,
    DateTime ProcessDate);

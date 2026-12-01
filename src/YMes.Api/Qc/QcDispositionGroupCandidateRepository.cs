using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Qc;

// Unregistered, read-only candidate. Function/data ACL and source search semantics
// must be defined before any controller exposes these methods.
public sealed class QcDispositionGroupCandidateRepository(NpgsqlDataSource dataSource)
{
    private const int Limit = 500;

    public Task<IReadOnlyList<QcDispositionGroupRow>> ListAsync(QcDispositionGroupKind kind, CancellationToken token) =>
        ListAsync(kind, null, token);

    public async Task<IReadOnlyList<QcDispositionGroupRow>> ListAsync(QcDispositionGroupKind kind, int? issueState, CancellationToken token)
    {
        if(issueState is not null and not (-1 or 0 or 1 or 2))
            throw new ArgumentOutOfRangeException(nameof(issueState));
        // The table name is selected solely from this closed server-side whitelist.
        var table = kind switch
        {
            QcDispositionGroupKind.First => "\"YMES\".tblqcfirstgroup",
            QcDispositionGroupKind.Final => "\"YMES\".tblqcfinalgroup",
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
        var sql = $"""
            SELECT mclassno,opno,groupno,description,creator,createdate,
                   issuestate::int,datastamp,reviser,revisedate
            FROM {table}
            WHERE (@issueState IS NULL OR issuestate=@issueState)
            ORDER BY mclassno COLLATE "C",opno COLLATE "C"
            LIMIT @take;
            """;
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await BeginReadOnlyAsync(connection, token);
        var rows = new List<QcDispositionGroupRow>();
        await using (var command = NewCommand(sql, connection, transaction))
        {
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, Limit + 1);
            command.Parameters.Add(new NpgsqlParameter("issueState",NpgsqlDbType.Integer) {Value=(object?)issueState ?? DBNull.Value});
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
                rows.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    Text(reader, 3), Text(reader, 4), Time(reader, 5), reader.GetInt32(6),
                    reader.IsDBNull(7) ? null : reader.GetDecimal(7), Text(reader, 8), Time(reader, 9)));
        }
        CheckLimit(rows.Count);
        await transaction.CommitAsync(token);
        return rows;
    }

    public async Task<QcDispositionGroupOptions> OptionsAsync(CancellationToken token)
    {
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await BeginReadOnlyAsync(connection, token);
        var classes = new List<QcMachineClassOption>();
        var operations = new List<QcOperationOption>();
        var groups = new List<QcHoldGroupOption>();
        await using (var command = NewCommand("""
            SELECT mclassno,description FROM "YMES".tblqcmclassbasis
            WHERE issuestate=2 ORDER BY mclassno COLLATE "C" LIMIT @take;
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, Limit + 1);
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token)) classes.Add(new(reader.GetString(0), Text(reader, 1)));
        }
        CheckLimit(classes.Count);
        await using (var command = NewCommand("""
            SELECT opno,opname FROM "YMES".tblopbasis
            WHERE issuestate=2 ORDER BY opno COLLATE "C" LIMIT @take;
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, Limit + 1);
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token)) operations.Add(new(reader.GetString(0), reader.GetString(1)));
        }
        CheckLimit(operations.Count);
        await using (var command = NewCommand("""
            SELECT groupno,groupname,description FROM "YMES".tblqcholddispgroupbasis
            WHERE issuestate=2 ORDER BY groupno COLLATE "C" LIMIT @take;
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, Limit + 1);
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token)) groups.Add(new(reader.GetString(0), reader.GetString(1), Text(reader, 2)));
        }
        CheckLimit(groups.Count);
        await transaction.CommitAsync(token);
        return new(classes, operations, groups);
    }

    private static async Task<NpgsqlTransaction> BeginReadOnlyAsync(NpgsqlConnection connection, CancellationToken token)
    {
        var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
        await using var command = new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='5s';", connection, transaction);
        await command.ExecuteNonQueryAsync(token);
        return transaction;
    }
    private static NpgsqlCommand NewCommand(string sql, NpgsqlConnection connection, NpgsqlTransaction transaction) =>
        new(sql, connection, transaction) { CommandTimeout = 6 };
    private static void CheckLimit(int count)
    {
        if (count > Limit) throw new InvalidOperationException("QC candidate result exceeds 500 rows; paging is required.");
    }
    private static string? Text(NpgsqlDataReader reader, int ordinal) => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    private static DateTime? Time(NpgsqlDataReader reader, int ordinal) => reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
}

public enum QcDispositionGroupKind { First, Final }
public sealed record QcDispositionGroupRow(string MClassNo, string OpNo, string GroupNo, string? Description,
    string? Creator, DateTime? CreateDate, int IssueState, decimal? DataStamp, string? Reviser, DateTime? ReviseDate);
public sealed record QcMachineClassOption(string MClassNo, string? Description);
public sealed record QcOperationOption(string OpNo, string OpName);
public sealed record QcHoldGroupOption(string GroupNo, string GroupName, string? Description);
public sealed record QcDispositionGroupOptions(IReadOnlyList<QcMachineClassOption> MachineClasses,
    IReadOnlyList<QcOperationOption> Operations, IReadOnlyList<QcHoldGroupOption> HoldGroups);

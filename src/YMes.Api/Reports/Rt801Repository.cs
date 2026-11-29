using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Reports;

public sealed class Rt801Repository(NpgsqlDataSource dataSource)
{
    private const int CommandTimeoutSeconds = 6;

    private const string ReportSql = """
        SELECT r.loggroupserial, r.lotno, r.opno, op.opname,
               r.inputqty, r.goodqty, r.failqty, r.starttime, r.endtime, lot.mono
        FROM "YMES".tblwiplotlog_report AS r
        JOIN "YMES".tblwiplotbasis AS lot ON lot.baselotno = r.baselotno
        LEFT JOIN "YMES".tblopbasis AS op ON op.opno = r.opno
        WHERE r.lotno = @lotNo
          AND r.status = 1
        ORDER BY r.starttime ASC NULLS LAST,
                 r.loggroupserial ASC NULLS LAST,
                 r.lotno ASC NULLS LAST,
                 r.opno ASC NULLS LAST,
                 r.inputqty ASC NULLS LAST,
                 r.goodqty ASC NULLS LAST,
                 r.failqty ASC NULLS LAST,
                 r.endtime ASC NULLS LAST,
                 lot.mono ASC,
                 op.opname ASC NULLS LAST,
                 r.ctid
        LIMIT @take OFFSET @skip;
        """;

    private const string ParentExistsSql = """
        SELECT EXISTS (
            SELECT 1
            FROM "YMES".tblwiplotlog_report AS r
            JOIN "YMES".tblwiplotbasis AS lot ON lot.baselotno = r.baselotno
            WHERE r.lotno = @lotNo
              AND r.loggroupserial = @logGroupSerial
              AND r.status = 1
        );
        """;

    private const string ParentLotCountSql = """
        SELECT count(DISTINCT r.lotno)
        FROM "YMES".tblwiplotlog_report AS r
        WHERE r.loggroupserial = @logGroupSerial;
        """;

    private const string AdjustmentSql = """
        SELECT NULLIF(a.componentno, ''), a.attribno, element.elementname,
               a.attribvalueorg, a.attribvaluenew, a.description, a.revisor, a.revisedate
        FROM "YMES".tblwipcont_attribadjustlog AS a
        LEFT JOIN "YMES".tblsyselementbasis AS element ON element.elementno = a.attribno
        WHERE a.loggroupserial = @logGroupSerial
          AND EXISTS (
              SELECT 1
              FROM "YMES".tblwiplotlog_report AS report
              WHERE report.lotno = @lotNo
                AND report.loggroupserial = @logGroupSerial
                AND report.status = 1
          )
          AND ((@kind = 'lot' AND NULLIF(a.componentno, '') IS NULL)
            OR (@kind = 'component' AND NULLIF(a.componentno, '') IS NOT NULL))
        ORDER BY NULLIF(a.componentno, '') ASC NULLS FIRST,
                 a.attribno ASC,
                 a.revisedate ASC,
                 a.attribvalueorg ASC NULLS FIRST,
                 a.attribvaluenew ASC NULLS FIRST,
                 a.description ASC NULLS FIRST,
                 a.revisor ASC,
                 a.ctid
        LIMIT @take OFFSET @skip;
        """;

    public async Task<Rt801Page<Rt801ReportRow>> ReportsAsync(
        string lotNo,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await SetReadOnlyAsync(connection, transaction, cancellationToken);

        var rows = new List<Rt801ReportRow>(pageSize + 1);
        await using (var command = new NpgsqlCommand(ReportSql, connection, transaction)
        {
            CommandTimeout = CommandTimeoutSeconds
        })
        {
            command.Parameters.AddWithValue("lotNo", NpgsqlDbType.Varchar, lotNo);
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, pageSize + 1);
            command.Parameters.AddWithValue("skip", NpgsqlDbType.Bigint, Offset(page, pageSize));
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add(new Rt801ReportRow(
                    NullableText(reader, 0),
                    Text(reader, 1),
                    NullableText(reader, 2),
                    NullableText(reader, 3),
                    NullableDecimal(reader, 4),
                    NullableDecimal(reader, 5),
                    NullableDecimal(reader, 6),
                    NullableDate(reader, 7),
                    NullableDate(reader, 8),
                    NullableText(reader, 9)));
            }
        }

        var hasMore = rows.Count > pageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        await transaction.CommitAsync(cancellationToken);
        return new Rt801Page<Rt801ReportRow>(rows, hasMore);
    }

    public async Task<Rt801DetailPage> AdjustmentsAsync(
        string lotNo,
        string logGroupSerial,
        string kind,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await SetReadOnlyAsync(connection, transaction, cancellationToken);

        await using (var parentCommand = new NpgsqlCommand(ParentExistsSql, connection, transaction)
        {
            CommandTimeout = CommandTimeoutSeconds
        })
        {
            parentCommand.Parameters.AddWithValue("lotNo", NpgsqlDbType.Varchar, lotNo);
            parentCommand.Parameters.AddWithValue("logGroupSerial", NpgsqlDbType.Varchar, logGroupSerial);
            var visible = (bool)(await parentCommand.ExecuteScalarAsync(cancellationToken) ?? false);
            if (!visible)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new Rt801DetailPage(false, false, new Rt801Page<Rt801AdjustmentRow>([], false));
            }
        }

        await using (var parentLotCountCommand = new NpgsqlCommand(ParentLotCountSql, connection, transaction)
        {
            CommandTimeout = CommandTimeoutSeconds
        })
        {
            parentLotCountCommand.Parameters.AddWithValue("logGroupSerial", NpgsqlDbType.Varchar, logGroupSerial);
            var parentLotCount = (long)(await parentLotCountCommand.ExecuteScalarAsync(cancellationToken) ?? 0L);
            if (parentLotCount != 1)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new Rt801DetailPage(true, true, new Rt801Page<Rt801AdjustmentRow>([], false));
            }
        }

        var rows = new List<Rt801AdjustmentRow>(pageSize + 1);
        await using (var command = new NpgsqlCommand(AdjustmentSql, connection, transaction)
        {
            CommandTimeout = CommandTimeoutSeconds
        })
        {
            command.Parameters.AddWithValue("logGroupSerial", NpgsqlDbType.Varchar, logGroupSerial);
            command.Parameters.AddWithValue("lotNo", NpgsqlDbType.Varchar, lotNo);
            command.Parameters.AddWithValue("kind", NpgsqlDbType.Varchar, kind);
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, pageSize + 1);
            command.Parameters.AddWithValue("skip", NpgsqlDbType.Bigint, Offset(page, pageSize));
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add(new Rt801AdjustmentRow(
                    NullableText(reader, 0),
                    Text(reader, 1),
                    NullableText(reader, 2),
                    NullableText(reader, 3),
                    NullableText(reader, 4),
                    NullableText(reader, 5),
                    Text(reader, 6),
                    reader.GetDateTime(7)));
            }
        }

        var hasMore = rows.Count > pageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        await transaction.CommitAsync(cancellationToken);
        return new Rt801DetailPage(true, false, new Rt801Page<Rt801AdjustmentRow>(rows, hasMore));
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

    private static long Offset(int page, int pageSize) => ((long)page - 1) * pageSize;
    private static string Text(NpgsqlDataReader reader, int ordinal) => reader.GetString(ordinal);
    private static string? NullableText(NpgsqlDataReader reader, int ordinal) => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    private static decimal? NullableDecimal(NpgsqlDataReader reader, int ordinal) => reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);
    private static DateTime? NullableDate(NpgsqlDataReader reader, int ordinal) => reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
}

public sealed record Rt801Page<T>(IReadOnlyList<T> Items, bool HasMore);
public sealed record Rt801DetailPage(bool ParentVisible, bool AmbiguousParent, Rt801Page<Rt801AdjustmentRow> Page);
public sealed record Rt801ReportRow(
    string? LogGroupSerial,
    string LotNo,
    string? OPNo,
    string? OPName,
    decimal? InputQty,
    decimal? GoodQty,
    decimal? FailQty,
    DateTime? StartTime,
    DateTime? EndTime,
    string? Mono);
public sealed record Rt801AdjustmentRow(
    string? ComponentNo,
    string AttribNo,
    string? AttribName,
    string? AttribValueOrg,
    string? AttribValueNew,
    string? Description,
    string Revisor,
    DateTime ReviseDate);

using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Reports;

// Isolated candidate only: deliberately not registered or exposed by a controller.
// Production requires the RT612 authorization contract and a reviewed SELECT grant.
public sealed class Rt612GumHistoryRepository(NpgsqlDataSource dataSource)
{
    private const int MaximumChildren = 5000;
    private const int MaximumOffset = 10000;
    private const int MaximumRangeDays = 31;
    // Candidate rows are bounded before materializing/grouping. The probe can
    // still scan many nonmatching rows; the timeout is not an IO hard limit.
    private const int MaximumCandidateRows = 10000;

    private const string FilterClause = """
        (@inventory IS NULL OR inventoryno = @inventory)
        AND (@material IS NULL OR materialno = @material)
        AND (@prefix IS NULL OR left(materiallotno, char_length(@prefix)) = @prefix)
        AND (@status IS NULL OR gumtypestatus = @status)
        AND (@start IS NULL OR (eventtime >= @start AND eventtime < @end))
        """;

    private static readonly string ProbeSql = $$"""
        SELECT count(*) FROM (
            SELECT 1 FROM "YMES".tblinvwipinventory_rawlog
            WHERE {{FilterClause}}
            LIMIT @probeLimit
        ) limited;
        """;

    private static readonly string Sql = $$"""
        WITH filtered AS MATERIALIZED (
            SELECT inventoryno, materialno, materiallotno, unitno, materialtype,
                   eventtime, gumtypestatus, qty
            FROM "YMES".tblinvwipinventory_rawlog
            WHERE {{FilterClause}}
        ), groups AS MATERIALIZED (
            SELECT inventoryno, materialno, materiallotno, unitno, materialtype
            FROM filtered
            GROUP BY inventoryno, materialno, materiallotno, unitno, materialtype
            ORDER BY inventoryno COLLATE "C", materialno COLLATE "C", materiallotno COLLATE "C",
                     unitno COLLATE "C", materialtype COLLATE "C"
            OFFSET @skip LIMIT @takePlusOne
        ), selected AS (
            SELECT * FROM groups
            ORDER BY inventoryno COLLATE "C", materialno COLLATE "C", materiallotno COLLATE "C",
                     unitno COLLATE "C", materialtype COLLATE "C"
            LIMIT @take
        )
        SELECT f.inventoryno, f.materialno, f.materiallotno, f.unitno, f.materialtype,
               f.eventtime, f.gumtypestatus, f.qty,
               (SELECT count(*) > @take FROM groups) AS has_more
        FROM filtered f JOIN selected s
          ON f.inventoryno = s.inventoryno AND f.materialno = s.materialno
         AND f.materiallotno = s.materiallotno AND f.unitno = s.unitno
         AND f.materialtype = s.materialtype
        ORDER BY f.inventoryno COLLATE "C", f.materialno COLLATE "C", f.materiallotno COLLATE "C",
                 f.unitno COLLATE "C", f.materialtype COLLATE "C", f.eventtime DESC
        LIMIT @childLimit;
        """;

    public async Task<Rt612HistoryResult> SearchAsync(Rt612HistoryFilter filter, CancellationToken cancellationToken)
    {
        Validate(filter);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await using (var setup = new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout = '5s';", connection, transaction))
            await setup.ExecuteNonQueryAsync(cancellationToken);

        // Both statements share a repeatable-read snapshot: rows cannot appear
        // between the count and the subsequent materialization in this request.
        await using (var probe = new NpgsqlCommand(ProbeSql, connection, transaction) { CommandTimeout = 6 })
        {
            AddFilters(probe, filter);
            probe.Parameters.AddWithValue("probeLimit", NpgsqlDbType.Integer, MaximumCandidateRows + 1);
            if ((long)(await probe.ExecuteScalarAsync(cancellationToken) ?? 0L) > MaximumCandidateRows)
            {
                await transaction.CommitAsync(cancellationToken);
                return new Rt612HistoryResult([], false, false, true);
            }
        }

        var groups = new List<Rt612HistoryGroup>();
        var childCount = 0;
        var hasMore = false;
        await using (var command = new NpgsqlCommand(Sql, connection, transaction) { CommandTimeout = 6 })
        {
            AddFilters(command, filter);
            command.Parameters.AddWithValue("skip", NpgsqlDbType.Integer, (filter.Page - 1) * filter.PageSize);
            command.Parameters.AddWithValue("takePlusOne", NpgsqlDbType.Integer, filter.PageSize + 1);
            command.Parameters.AddWithValue("take", NpgsqlDbType.Integer, filter.PageSize);
            command.Parameters.AddWithValue("childLimit", NpgsqlDbType.Integer, MaximumChildren + 1);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                if (++childCount > MaximumChildren)
                    return new Rt612HistoryResult([], false, true);
                var key = new Rt612HistoryKey(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    reader.GetString(3), reader.GetString(4));
                if (groups.Count == 0 || groups[^1].Key != key)
                    groups.Add(new Rt612HistoryGroup(key, []));
                groups[^1].Events.Add(new Rt612HistoryEvent(reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : decimal.ToInt32(reader.GetDecimal(6)), reader.GetDecimal(7)));
                hasMore = reader.GetBoolean(8);
            }
        }
        await transaction.CommitAsync(cancellationToken);
        return new Rt612HistoryResult(groups, hasMore, false);
    }

    private static void Validate(Rt612HistoryFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        if (!ValidKey(filter.InventoryNo, 20) || !ValidKey(filter.MaterialNo, 50) || !ValidKey(filter.MaterialLotPrefix, 500))
            throw new ArgumentException("Invalid identity filter.", nameof(filter));
        if (filter.InventoryNo is null && filter.MaterialNo is null && filter.MaterialLotPrefix is null &&
            filter.GumTypeStatus is null && filter.From is null)
            throw new ArgumentException("At least one filter is required.", nameof(filter));
        if (filter.GumTypeStatus is < -9 or > 9)
            throw new ArgumentException("Invalid status value.", nameof(filter));
        if ((filter.From is null) != (filter.ToExclusive is null) ||
            filter.From is { Kind: not DateTimeKind.Unspecified } || filter.ToExclusive is { Kind: not DateTimeKind.Unspecified } ||
            (filter.From is { } start && filter.ToExclusive is { } end && (end <= start || end - start > TimeSpan.FromDays(MaximumRangeDays))))
            throw new ArgumentException("Invalid date range.", nameof(filter));
        if (filter.Page < 1 || filter.PageSize is < 1 or > 100 || ((long)filter.Page - 1) * filter.PageSize > MaximumOffset)
            throw new ArgumentException("Invalid page.", nameof(filter));
    }

    private static bool ValidKey(string? value, int maxBytes) =>
        value is null || (!string.IsNullOrWhiteSpace(value) && !value.Contains('\0') && Encoding.UTF8.GetByteCount(value) <= maxBytes);

    private static void AddFilters(NpgsqlCommand command, Rt612HistoryFilter filter)
    {
        AddNullable(command, "inventory", NpgsqlDbType.Varchar, filter.InventoryNo);
        AddNullable(command, "material", NpgsqlDbType.Varchar, filter.MaterialNo);
        AddNullable(command, "prefix", NpgsqlDbType.Varchar, filter.MaterialLotPrefix);
        AddNullable(command, "status", NpgsqlDbType.Numeric, filter.GumTypeStatus is { } status ? (decimal)status : null);
        AddNullable(command, "start", NpgsqlDbType.Timestamp, filter.From);
        AddNullable(command, "end", NpgsqlDbType.Timestamp, filter.ToExclusive);
    }

    private static void AddNullable(NpgsqlCommand command, string name, NpgsqlDbType type, object? value) =>
        command.Parameters.Add(new NpgsqlParameter(name, type) { Value = value ?? DBNull.Value });
}

public sealed record Rt612HistoryFilter(string? InventoryNo, string? MaterialNo, string? MaterialLotPrefix,
    int? GumTypeStatus, DateTime? From, DateTime? ToExclusive, int Page = 1, int PageSize = 50);
public sealed record Rt612HistoryKey(string InventoryNo, string MaterialNo, string MaterialLotNo, string UnitNo, string MaterialType);
public sealed record Rt612HistoryEvent(DateTime EventTime, int? GumTypeStatus, decimal Qty);
public sealed record Rt612HistoryGroup(Rt612HistoryKey Key, List<Rt612HistoryEvent> Events);
public sealed record Rt612HistoryResult(IReadOnlyList<Rt612HistoryGroup> Items, bool HasMore, bool TooManyChildren, bool TooManyCandidates = false);

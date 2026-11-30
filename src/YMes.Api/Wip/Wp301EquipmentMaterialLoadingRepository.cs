using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp301EquipmentMaterialLoadingRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;
    private const int MaxComponentsPerPage = 2_000;

    public async Task<Wp301EquipmentMaterialLoadingPage<Wp301EquipmentLookupItem>> ListEquipmentAsync(
        Wp301EquipmentMaterialLoadingLookupQuery query, CancellationToken cancellationToken)
    {
        var filter = Normalize(query);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT equipmentno, equipmenttype, equipmentname, equipmentclass
            FROM "YMES".tbleqpequipmentbasis
            WHERE issuestate = 2
              AND equipmentclass IS NOT NULL
              AND equipmentclass <> 'VIRTUAL'
              AND (@keyword IS NULL
                   OR strpos(upper(equipmentno), upper(@keyword)) > 0
                   OR strpos(upper(equipmenttype), upper(@keyword)) > 0
                   OR strpos(upper(COALESCE(equipmentname, '')), upper(@keyword)) > 0)
            ORDER BY equipmenttype COLLATE "C", equipmentno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction);
        BindPage(command, filter.Page, filter.PageSize, filter.Keyword);

        var rows = new List<Wp301EquipmentLookupItem>(filter.PageSize + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new Wp301EquipmentLookupItem(reader.GetString(0), reader.GetString(1),
                    NullableString(reader, 2), NullableString(reader, 3)));
        }

        var (items, hasMore) = FinishPage(rows, filter.PageSize);
        await transaction.CommitAsync(cancellationToken);
        return new Wp301EquipmentMaterialLoadingPage<Wp301EquipmentLookupItem>(
            filter.Page, filter.PageSize, hasMore, items);
    }

    public async Task<Wp301EquipmentMaterialLoadingPage<Wp301WorkOrderLookupItem>> ListWorkOrdersAsync(
        Wp301EquipmentMaterialLoadingLookupQuery query, CancellationToken cancellationToken)
    {
        var filter = Normalize(query);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT mono, mostate::integer, issuestate::integer, moqty, mounitno,
                   productno, productversion, description
            FROM "YMES".tbloemobasis
            WHERE mostate IN (0, 1, 2, 3, 6)
              AND (@keyword IS NULL
                   OR strpos(upper(mono), upper(@keyword)) > 0
                   OR strpos(upper(productno), upper(@keyword)) > 0)
            ORDER BY mono COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction);
        BindPage(command, filter.Page, filter.PageSize, filter.Keyword);

        var rows = new List<Wp301WorkOrderLookupItem>(filter.PageSize + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new Wp301WorkOrderLookupItem(reader.GetString(0), reader.GetInt32(1),
                    reader.GetInt32(2), reader.GetDecimal(3), reader.GetString(4), reader.GetString(5),
                    NullableString(reader, 6), NullableString(reader, 7)));
        }

        var (items, hasMore) = FinishPage(rows, filter.PageSize);
        await transaction.CommitAsync(cancellationToken);
        return new Wp301EquipmentMaterialLoadingPage<Wp301WorkOrderLookupItem>(
            filter.Page, filter.PageSize, hasMore, items);
    }

    public async Task<Wp301EquipmentMaterialStatePage> GetCurrentStateAsync(
        string equipmentNoValue,
        Wp301EquipmentMaterialStateQuery query,
        CancellationToken cancellationToken)
    {
        var equipmentNo = RequiredText(equipmentNoValue, 50, "EquipmentNo");
        var filter = NormalizePage(query.Page, query.PageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using (var eligible = new NpgsqlCommand("""
            SELECT EXISTS (
                SELECT 1 FROM "YMES".tbleqpequipmentbasis
                WHERE equipmentno = @equipmentNo
                  AND issuestate = 2
                  AND equipmentclass IS NOT NULL
                  AND equipmentclass <> 'VIRTUAL'
            );
            """, connection, transaction))
        {
            Text(eligible, "equipmentNo", equipmentNo);
            if ((bool)(await eligible.ExecuteScalarAsync(cancellationToken) ?? false) is false)
                throw new Wp301EquipmentMaterialLoadingRuleException(404, "找不到可上料的設備。");
        }

        var parentRows = new List<ParentRow>(filter.PageSize + 1);
        await using (var command = new NpgsqlCommand("""
            SELECT equipmentno, materialno, checklotno::integer, mono, inputmaterialno, materiallotno,
                   seq::integer, inputqty, qty, reviser, revisedate, opendate, expiredate, acclimationdate,
                   putinplaceno, putinplacetype::integer, materiallevel::integer, locatorno,
                   hascomponent::integer, deducttype::integer
            FROM "YMES".tblwipeqpmaterialstate
            WHERE equipmentno = @equipmentNo
            ORDER BY seq, materialno COLLATE "C", inputmaterialno COLLATE "C",
                     materiallotno COLLATE "C", mono COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "equipmentNo", equipmentNo);
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = filter.PageSize + 1;
            command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = filter.Offset;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                parentRows.Add(new ParentRow(
                    new LoadingKey(reader.GetString(0), reader.GetString(1), reader.GetString(4),
                        reader.GetString(5), reader.GetString(3)),
                    new Wp301EquipmentMaterialStateItem(
                        reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetString(3),
                        reader.GetString(4), reader.GetString(5), reader.GetInt32(6), reader.GetDecimal(7),
                        reader.GetDecimal(8), reader.GetString(9), reader.GetDateTime(10),
                        NullableDateTime(reader, 11), NullableDateTime(reader, 12), NullableDateTime(reader, 13),
                        NullableString(reader, 14), NullableInt32(reader, 15), NullableInt32(reader, 16),
                        NullableString(reader, 17), NullableInt32(reader, 18), NullableInt32(reader, 19), [])));
        }

        var hasMore = parentRows.Count > filter.PageSize;
        if (hasMore)
            parentRows.RemoveAt(parentRows.Count - 1);

        var componentMap = parentRows.Count == 0
            ? new Dictionary<LoadingKey, IReadOnlyList<Wp301EquipmentMaterialComponentItem>>()
            : await ReadComponentsAsync(connection, transaction, parentRows, cancellationToken);
        var items = parentRows.Select(row => row.Item with
        {
            Components = componentMap.GetValueOrDefault(row.Key, [])
        }).ToArray();

        await transaction.CommitAsync(cancellationToken);
        return new Wp301EquipmentMaterialStatePage(equipmentNo,
            filter.Page, filter.PageSize, hasMore, items);
    }

    private static async Task<Dictionary<LoadingKey, IReadOnlyList<Wp301EquipmentMaterialComponentItem>>> ReadComponentsAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        IReadOnlyList<ParentRow> parents,
        CancellationToken cancellationToken)
    {
        var predicates = new string[parents.Count];
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        for (var i = 0; i < parents.Count; i++)
        {
            var key = parents[i].Key;
            predicates[i] = $"(equipmentno=@equipment{i} AND materialno=@material{i} " +
                $"AND inputmaterialno=@inputMaterial{i} AND materiallotno=@materialLot{i} AND mono=@mo{i})";
            Text(command, $"equipment{i}", key.EquipmentNo);
            Text(command, $"material{i}", key.MaterialNo);
            Text(command, $"inputMaterial{i}", key.InputMaterialNo);
            Text(command, $"materialLot{i}", key.MaterialLotNo);
            Text(command, $"mo{i}", key.MoNo);
        }

        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxComponentsPerPage + 1;
        command.CommandText = $"""
            SELECT mono, equipmentno, materialno, inputmaterialno, materiallotno, componentno,
                   goodqty, scrapqty, unitno, componentlotno, s_lasermark, b_cassetteno, slotno
            FROM "YMES".tblwipeqpmtlstate_comp
            WHERE {string.Join(" OR ", predicates)}
            ORDER BY mono COLLATE "C", equipmentno COLLATE "C", materialno COLLATE "C",
                     inputmaterialno COLLATE "C", materiallotno COLLATE "C", componentno COLLATE "C"
            LIMIT @take;
            """;

        var rows = new List<(LoadingKey Key, Wp301EquipmentMaterialComponentItem Item)>(MaxComponentsPerPage + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                rows.Add((new LoadingKey(reader.GetString(1), reader.GetString(2), reader.GetString(3),
                        reader.GetString(4), reader.GetString(0)),
                    new Wp301EquipmentMaterialComponentItem(reader.GetString(5), reader.GetDecimal(6),
                        reader.GetDecimal(7), reader.GetString(8), NullableString(reader, 9),
                        NullableString(reader, 10), NullableString(reader, 11), NullableString(reader, 12))));
        }

        if (rows.Count > MaxComponentsPerPage)
            throw new Wp301EquipmentMaterialLoadingRuleException(409,
                $"目前分頁的元件明細超過 {MaxComponentsPerPage} 筆，請縮小 pageSize 後重試。");

        return rows.GroupBy(row => row.Key)
            .ToDictionary(group => group.Key,
                group => (IReadOnlyList<Wp301EquipmentMaterialComponentItem>)group.Select(row => row.Item).ToArray());
    }

    private static async Task<NpgsqlTransaction> BeginReadOnlyAsync(
        NpgsqlConnection connection, CancellationToken cancellationToken)
    {
        var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        try
        {
            await using var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY;", connection, transaction);
            await readOnly.ExecuteNonQueryAsync(cancellationToken);
            await using var timeout = new NpgsqlCommand("SET LOCAL statement_timeout = '5s';", connection, transaction);
            await timeout.ExecuteNonQueryAsync(cancellationToken);
            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }

    private static LookupFilter Normalize(Wp301EquipmentMaterialLoadingLookupQuery query)
    {
        var keyword = OptionalText(query.Keyword, 100, "Keyword");
        var page = NormalizePage(query.Page, query.PageSize);
        return new LookupFilter(keyword, page.Page, page.PageSize, page.Offset);
    }

    private static PageFilter NormalizePage(int? pageValue, int? pageSizeValue)
    {
        var page = pageValue ?? 1;
        var pageSize = pageSizeValue ?? 50;
        if (page is < 1 or > MaxPage)
            throw Bad($"頁碼必須介於 1 到 {MaxPage:N0}。");
        if (pageSize is < 1 or > MaxPageSize)
            throw Bad($"每頁筆數必須介於 1 到 {MaxPageSize}。");
        return new PageFilter(page, pageSize, checked((page - 1) * pageSize));
    }

    private static (IReadOnlyList<T> Items, bool HasMore) FinishPage<T>(List<T> rows, int pageSize)
    {
        var hasMore = rows.Count > pageSize;
        if (hasMore)
            rows.RemoveAt(rows.Count - 1);
        return (rows, hasMore);
    }

    private static void BindPage(NpgsqlCommand command, int page, int pageSize, string? keyword)
    {
        command.Parameters.Add("keyword", NpgsqlDbType.Varchar).Value = (object?)keyword ?? DBNull.Value;
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = pageSize + 1;
        command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = checked((page - 1) * pageSize);
    }

    private static string? OptionalText(string? value, int maxBytes, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;
        return RequiredText(value, maxBytes, field);
    }

    private static string RequiredText(string value, int maxBytes, string field)
    {
        var normalized = value.Trim();
        try
        {
            if (normalized.Length == 0 || new UTF8Encoding(false, true).GetByteCount(normalized) > maxBytes ||
                normalized.Any(char.IsControl))
                throw Bad($"{field} 長度或字元不正確。");
        }
        catch (EncoderFallbackException)
        {
            throw Bad($"{field} 不是有效 UTF-8 字元。");
        }
        return normalized;
    }

    private static string? NullableString(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    private static DateTime? NullableDateTime(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);

    private static int? NullableInt32(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);

    private static void Text(NpgsqlCommand command, string name, string value) =>
        command.Parameters.Add(name, NpgsqlDbType.Varchar).Value = value;

    private static Wp301EquipmentMaterialLoadingRuleException Bad(string message) =>
        new(StatusCodes.Status400BadRequest, message);

    private sealed record LookupFilter(string? Keyword, int Page, int PageSize, int Offset);
    private sealed record PageFilter(int Page, int PageSize, int Offset);
    private sealed record ParentRow(LoadingKey Key, Wp301EquipmentMaterialStateItem Item);
    private sealed record LoadingKey(
        string EquipmentNo, string MaterialNo, string InputMaterialNo, string MaterialLotNo, string MoNo);
}

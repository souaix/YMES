using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp604SemiInventoryRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;
    private const int MaxDetailsPerSelection = 10_000;
    private const int MaxGoodBins = 8;

    public async Task<Wp604Page<Wp604InventoryBasisItem>> GetInventoriesAsync(
        Wp604InventoryLookupQuery query, CancellationToken cancellationToken)
    {
        var search = OptionalText(query.Search, 100, "Search");
        var page = NormalizePage(query.Page, query.PageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        var rows = new List<Wp604InventoryBasisItem>(page.PageSize + 1);

        await using (var command = new NpgsqlCommand("""
            SELECT inventoryno, inventoryname, inventorytype
            FROM "YMES".tblinvinventorybasis
            WHERE inventorytype=2
              AND (@search IS NULL OR strpos(upper(inventoryno),upper(@search))>0
                   OR strpos(upper(inventoryname),upper(@search))>0)
            ORDER BY inventoryno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "search", search);
            PageParameters(command, page);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0), reader.GetString(1), reader.GetDecimal(2)));
        }

        var result = FinishPage(page, rows);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp604Page<Wp604StockItem>> GetStockAsync(
        Wp604StockQuery query, CancellationToken cancellationToken)
    {
        var inventoryNo = RequiredCode(query.InventoryNo, 20, "InventoryNo");
        var page = NormalizePage(query.Page, query.PageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await RequireSemiInventoryAsync(connection, transaction, inventoryNo, cancellationToken);

        var rows = new List<Wp604StockItem>(page.PageSize + 1);
        await using (var command = new NpgsqlCommand("""
            SELECT productno, lotno, locatorno, locqty, unitno, belongtotype, belongtono,
                   inputdate, baselotno, semiinno
            FROM "YMES".tblinvsemiinventory
            WHERE inventoryno=@inventoryNo AND locqty>0
            ORDER BY productno COLLATE "C", lotno COLLATE "C", locatorno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "inventoryNo", inventoryNo);
            PageParameters(command, page);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    reader.GetDecimal(3), NullableString(reader, 4), NullableDecimal(reader, 5),
                    NullableString(reader, 6), NullableDateTime(reader, 7), NullableString(reader, 8),
                    NullableString(reader, 9)));
        }

        var result = FinishPage(page, rows);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp604StockDetails> GetStockDetailsAsync(
        Wp604StockDetailQuery query, CancellationToken cancellationToken)
    {
        var inventoryNo = RequiredCode(query.InventoryNo, 20, "InventoryNo");
        var lotNo = RequiredCode(query.LotNo, 50, "LotNo");
        var locatorNo = RequiredCode(query.LocatorNo, 20, "LocatorNo");
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await RequireSemiInventoryAsync(connection, transaction, inventoryNo, cancellationToken);
        await RequireStockRowAsync(connection, transaction, inventoryNo, lotNo, locatorNo, cancellationToken);

        var components = await LoadInventoryComponentsAsync(
            connection, transaction, inventoryNo, lotNo, locatorNo, cancellationToken);
        Wp604StockDetails result;
        if (components.Count > 0)
        {
            result = new("components", components, Array.Empty<Wp604GoodBinItem>());
        }
        else
        {
            var bins = await LoadGoodBinsAsync(connection, transaction, lotNo, cancellationToken);
            result = new("good-bin", Array.Empty<Wp604InventoryComponentItem>(), bins);
        }

        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp604Page<Wp604SemiInTicketItem>> GetSemiInTicketsAsync(
        Wp604TicketLookupQuery query, CancellationToken cancellationToken)
    {
        var search = OptionalText(query.Search, 100, "Search");
        var page = NormalizePage(query.Page, query.PageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        var rows = new List<Wp604SemiInTicketItem>(page.PageSize + 1);

        await using (var command = new NpgsqlCommand("""
            SELECT semiinno, state, description, creator, createdate, inventoryno,
                   inputdate, source, frominventoryno
            FROM "YMES".tblinvsemiinbasis
            WHERE state=0
              AND (@search IS NULL OR strpos(upper(semiinno),upper(@search))>0
                   OR strpos(upper(inventoryno),upper(@search))>0
                   OR strpos(upper(COALESCE(description,'')),upper(@search))>0)
            ORDER BY createdate, semiinno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "search", search);
            PageParameters(command, page);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0), reader.GetDecimal(1), NullableString(reader, 2),
                    reader.GetString(3), DateTimeValue(reader, 4), reader.GetString(5),
                    NullableDateTime(reader, 6), reader.GetDecimal(7), NullableString(reader, 8)));
        }

        var result = FinishPage(page, rows);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp604SemiInTicketDetails> GetSemiInTicketDetailsAsync(
        string? semiInNoInput, CancellationToken cancellationToken)
    {
        var semiInNo = RequiredCode(semiInNoInput, 20, "SemiInNo");
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        Wp604SemiInTicketItem ticket;

        await using (var command = new NpgsqlCommand("""
            SELECT semiinno, state, description, creator, createdate, inventoryno,
                   inputdate, source, frominventoryno
            FROM "YMES".tblinvsemiinbasis
            WHERE semiinno=@semiInNo AND state=0;
            """, connection, transaction))
        {
            Text(command, "semiInNo", semiInNo);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                throw new Wp604SemiInventoryRuleException(404, "找不到尚未確認的 SEMI In 單據。");
            ticket = new(reader.GetString(0), reader.GetDecimal(1), NullableString(reader, 2),
                reader.GetString(3), DateTimeValue(reader, 4), reader.GetString(5),
                NullableDateTime(reader, 6), reader.GetDecimal(7), NullableString(reader, 8));
        }

        var details = new List<Wp604SemiInDetailItem>();
        await using (var command = new NpgsqlCommand("""
            SELECT productno, lotno, qty, unitno, locatorno, baselotno
            FROM "YMES".tblinvsemiindetail
            WHERE semiinno=@semiInNo
            ORDER BY lotno COLLATE "C", locatorno COLLATE "C"
            LIMIT @take;
            """, connection, transaction))
        {
            Text(command, "semiInNo", semiInNo);
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxDetailsPerSelection + 1;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                details.Add(new(reader.GetString(0), reader.GetString(1), reader.GetDecimal(2),
                    reader.GetString(3), reader.GetString(4), reader.GetString(5)));
        }
        EnsureWithinLimit(details.Count, "SEMI In 明細");

        var components = new List<Wp604SemiInComponentItem>();
        await using (var command = new NpgsqlCommand("""
            SELECT lotno, componentno, goodqty, scrapqty, unitno
            FROM "YMES".tblinvsemiincomponent
            WHERE semiinno=@semiInNo
            ORDER BY lotno COLLATE "C", componentno COLLATE "C"
            LIMIT @take;
            """, connection, transaction))
        {
            Text(command, "semiInNo", semiInNo);
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxDetailsPerSelection + 1;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                components.Add(new(reader.GetString(0), reader.GetString(1), NullableDecimal(reader, 2),
                    NullableDecimal(reader, 3), NullableString(reader, 4)));
        }
        EnsureWithinLimit(components.Count, "SEMI In Component 明細");

        await transaction.CommitAsync(cancellationToken);
        return new(ticket, details, components);
    }

    private static async Task<IReadOnlyList<Wp604InventoryComponentItem>> LoadInventoryComponentsAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string inventoryNo,
        string lotNo, string locatorNo, CancellationToken cancellationToken)
    {
        var rows = new List<Wp604InventoryComponentItem>();
        await using var command = new NpgsqlCommand("""
            SELECT componentno, goodqty, scrapqty, unitno
            FROM "YMES".tblinvsemiinventorycomponent
            WHERE inventoryno=@inventoryNo AND lotno=@lotNo AND locatorno=@locatorNo
            ORDER BY componentno COLLATE "C"
            LIMIT @take;
            """, connection, transaction);
        Text(command, "inventoryNo", inventoryNo);
        Text(command, "lotNo", lotNo);
        Text(command, "locatorNo", locatorNo);
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxDetailsPerSelection + 1;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            rows.Add(new(reader.GetString(0), NullableDecimal(reader, 1), NullableDecimal(reader, 2),
                NullableString(reader, 3)));
        EnsureWithinLimit(rows.Count, "在庫 Component 明細");
        return rows;
    }

    private static async Task<IReadOnlyList<Wp604GoodBinItem>> LoadGoodBinsAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string lotNo,
        CancellationToken cancellationToken)
    {
        var definitions = new List<BinDefinition>();
        await using (var command = new NpgsqlCommand("""
            SELECT binno, binorder
            FROM "YMES".tblsysbin
            ORDER BY binorder NULLS LAST, binno COLLATE "C"
            LIMIT @take;
            """, connection, transaction))
        {
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxGoodBins + 1;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                definitions.Add(new(reader.GetString(0), NullableDecimal(reader, 1)));
        }

        if (definitions.Count > MaxGoodBins)
            throw new Wp604SemiInventoryRuleException(422,
                $"系統 Bin 設定超過來源 Good Bin 欄位上限 {MaxGoodBins}，請先核對來源結構。");
        if (definitions.Count == 0) return Array.Empty<Wp604GoodBinItem>();

        var quantities = new decimal?[MaxGoodBins];
        var found = false;
        await using (var command = new NpgsqlCommand("""
            SELECT bin1, bin2, bin3, bin4, bin5, bin6, bin7, bin8
            FROM "YMES".tblwipgoodbinstate
            WHERE lotno=@lotNo;
            """, connection, transaction))
        {
            Text(command, "lotNo", lotNo);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                found = true;
                for (var i = 0; i < MaxGoodBins; i++)
                    quantities[i] = NullableDecimal(reader, i);
            }
        }

        if (!found) return Array.Empty<Wp604GoodBinItem>();
        return definitions.Select((definition, index) =>
            new Wp604GoodBinItem(definition.BinNo, definition.BinOrder, quantities[index])).ToArray();
    }

    private static async Task RequireSemiInventoryAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string inventoryNo,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT 1 FROM "YMES".tblinvinventorybasis
            WHERE inventoryno=@inventoryNo AND inventorytype=2;
            """, connection, transaction);
        Text(command, "inventoryNo", inventoryNo);
        if (await command.ExecuteScalarAsync(cancellationToken) is null)
            throw new Wp604SemiInventoryRuleException(404, "找不到半成品庫別。");
    }

    private static async Task RequireStockRowAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string inventoryNo,
        string lotNo, string locatorNo, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT 1 FROM "YMES".tblinvsemiinventory
            WHERE inventoryno=@inventoryNo AND lotno=@lotNo AND locatorno=@locatorNo AND locqty>0;
            """, connection, transaction);
        Text(command, "inventoryNo", inventoryNo);
        Text(command, "lotNo", lotNo);
        Text(command, "locatorNo", locatorNo);
        if (await command.ExecuteScalarAsync(cancellationToken) is null)
            throw new Wp604SemiInventoryRuleException(404, "找不到此半成品庫存列。");
    }

    private static async Task<NpgsqlTransaction> BeginReadOnlyAsync(
        NpgsqlConnection connection, CancellationToken cancellationToken)
    {
        var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY;", connection, transaction))
            await readOnly.ExecuteNonQueryAsync(cancellationToken);
        await using (var timeout = new NpgsqlCommand("SET LOCAL statement_timeout='5s';", connection, transaction))
            await timeout.ExecuteNonQueryAsync(cancellationToken);
        return transaction;
    }

    private static void PageParameters(NpgsqlCommand command, NormalizedPage page)
    {
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = page.PageSize + 1;
        command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = page.Offset;
    }

    private static void Text(NpgsqlCommand command, string name, string? value) =>
        command.Parameters.Add(name, NpgsqlDbType.Varchar).Value = (object?)value ?? DBNull.Value;

    private static string? NullableString(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    private static decimal? NullableDecimal(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);

    private static DateTime DateTimeValue(NpgsqlDataReader reader, int ordinal) =>
        DateTime.SpecifyKind(reader.GetDateTime(ordinal), DateTimeKind.Unspecified);

    private static DateTime? NullableDateTime(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : DateTimeValue(reader, ordinal);

    private static Wp604Page<T> FinishPage<T>(NormalizedPage page, List<T> rows)
    {
        var hasMore = rows.Count > page.PageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        return new(page.Page, page.PageSize, hasMore, rows);
    }

    private static NormalizedPage NormalizePage(int? page, int? pageSize)
    {
        var normalizedPage = page ?? 1;
        var normalizedPageSize = pageSize ?? 50;
        if (normalizedPage is < 1 or > MaxPage)
            throw Bad($"頁碼必須介於 1 到 {MaxPage:N0}。");
        if (normalizedPageSize is < 1 or > MaxPageSize)
            throw Bad($"每頁筆數必須介於 1 到 {MaxPageSize}。");
        return new(normalizedPage, normalizedPageSize, checked((normalizedPage - 1) * normalizedPageSize));
    }

    private static string RequiredCode(string? value, int maxLength, string field) =>
        OptionalText(value, maxLength, field)?.ToUpperInvariant() ?? throw Bad($"{field} 為必填欄位。");

    private static string? OptionalText(string? value, int maxLength, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var normalized = value.Trim();
        try
        {
            if (new UTF8Encoding(false, true).GetByteCount(normalized) > maxLength)
                throw Bad($"{field} 長度不可超過 {maxLength} 個 UTF-8 位元組。");
        }
        catch (EncoderFallbackException) { throw Bad($"{field} 含無效 Unicode。"); }
        if (normalized.Contains('\0') || normalized.Any(char.IsControl))
            throw Bad($"{field} 含無效字元。");
        return normalized;
    }

    private static void EnsureWithinLimit(int count, string field)
    {
        if (count > MaxDetailsPerSelection)
            throw new Wp604SemiInventoryRuleException(422,
                $"{field}超過單次查詢上限 {MaxDetailsPerSelection:N0} 筆。");
    }

    private static Wp604SemiInventoryRuleException Bad(string message) => new(400, message);
    private sealed record NormalizedPage(int Page, int PageSize, int Offset);
    private sealed record BinDefinition(string BinNo, decimal? BinOrder);
}

public sealed class Wp604SemiInventoryRuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

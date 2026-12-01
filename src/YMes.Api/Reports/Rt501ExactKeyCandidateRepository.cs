using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Reports;

// GET-only isolated candidate; not registered with DI or a controller.
public sealed class Rt501ExactKeyCandidateRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;
    private const int MaxListValues = 100;

    private const string Sql = """
        SELECT b.productno, e.productname, b.productversion,
               a.lotno, a.opno, a.brno, a.status::int, a.curqty, a.curunitno
        FROM "YMES".tblwiplotstate a
        JOIN "YMES".tblwiplotbasis b ON b.baselotno COLLATE "C" = a.baselotno
        LEFT JOIN "YMES".tblopbasis c ON c.opno COLLATE "C" = a.opno
        LEFT JOIN "YMES".tblprsprocessbasis d
          ON d.processno COLLATE "C" = a.processno AND d.processversion COLLATE "C" = a.processversion
        JOIN "YMES".tblprdproductbasis e
          ON e.productno COLLATE "C" = b.productno AND e.productversion COLLATE "C" = b.productversion
        LEFT JOIN "YMES".tblentcustomerbasis f ON f.customerno COLLATE "C" = b.customerno
        WHERE b.lotstate = 1
          AND (
              a.status BETWEEN 0 AND 5
              OR (a.status = 11 AND EXISTS (
                  SELECT 1 FROM "YMES".tblinvwipinventory_semi semi
                  WHERE semi.baselotno COLLATE "C" = a.baselotno
                  GROUP BY semi.baselotno COLLATE "C"
                  HAVING SUM(semi.qty) > 0
              ))
              OR (a.status = 12 AND (
                  EXISTS (
                      SELECT 1 FROM "YMES".tblinvwip_scrap scrap
                      WHERE scrap.baselotno COLLATE "C" = a.baselotno
                      GROUP BY scrap.baselotno COLLATE "C"
                      HAVING COALESCE(SUM(scrap.scrapqty), 0) > 0
                          OR COALESCE(SUM(scrap.lossqty), 0) > 0
                  )
                  OR EXISTS (
                      SELECT 1 FROM "YMES".tblinvwip_failbin failbin
                      WHERE failbin.baselotno COLLATE "C" = a.baselotno
                  )
                  OR EXISTS (
                      SELECT 1 FROM "YMES".tblinvwip_componentscrap componentscrap
                      WHERE componentscrap.baselotno COLLATE "C" = a.baselotno
                  )
              ))
          )
          AND (@roNo IS NULL OR b.rono ILIKE @roNo)
          AND (@moNo IS NULL OR b.mono ILIKE @moNo)
          AND (@productNo IS NULL OR b.productno ILIKE @productNo)
          AND (cardinality(@productVersions) = 0 OR b.productversion COLLATE "C" = ANY(@productVersions))
          AND (@customerNo IS NULL OR f.customerno COLLATE "C" = @customerNo)
          AND (cardinality(@lotNos) = 0 OR a.lotno COLLATE "C" = ANY(@lotNos))
          AND (@opNo IS NULL OR c.opno COLLATE "C" = @opNo)
          AND (@orgLotNo IS NULL OR b.orglotno ILIKE @orgLotNo)
          AND (@psNo IS NULL OR d.psno COLLATE "C" = @psNo)
        ORDER BY a.lotno COLLATE "C", a.opno COLLATE "C", a.status
        LIMIT @take OFFSET @skip;
        """;

    public async Task<ConfirmLotPage> ListAsync(
        string? rawRoNo,
        string? rawMoNo,
        string? rawProductNo,
        string? rawProductVersions,
        string? rawCustomerNo,
        string? rawLotNos,
        string? rawOpNo,
        string? rawOrgLotNo,
        string? rawPsNo,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (page is < 1 or > MaxPage)
            throw Rule(400, $"頁碼需介於 1 到 {MaxPage}。");
        if (pageSize is < 1 or > MaxPageSize)
            throw Rule(400, $"每頁筆數需介於 1 到 {MaxPageSize}。");

        var roNo = Filter(rawRoNo, "RO No", 25, uppercase: true);
        var moNo = Filter(rawMoNo, "MO No", 50, uppercase: true);
        var productNo = Filter(rawProductNo, "Product No", 50, uppercase: true);
        var customerNo = ExactValue(rawCustomerNo, "Customer No", 50);
        var opNo = ExactValue(rawOpNo, "OP No", 20);
        var orgLotNo = Filter(rawOrgLotNo, "Org Lot No", 50, uppercase: true);
        var psNo = ExactValue(rawPsNo, "PS No", 50);
        var productVersions = ParseExactList(rawProductVersions, "Product Version", 5);
        var lotNos = ParseExactList(rawLotNos, "Lot No", 50);

        if (roNo is null && moNo is null && productNo is null && productVersions.Length == 0 &&
            customerNo is null && lotNos.Length == 0 && opNo is null && orgLotNo is null && psNo is null)
            throw Rule(400, "請至少輸入一項查詢條件後再查詢。");

        var offset = checked((page - 1) * pageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(
            IsolationLevel.RepeatableRead, cancellationToken);
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY;", connection, transaction))
            await readOnly.ExecuteNonQueryAsync(cancellationToken);

        await using var command = new NpgsqlCommand(Sql, connection, transaction);
        AddText(command, "roNo", roNo, 25);
        AddText(command, "moNo", moNo, 50);
        AddText(command, "productNo", productNo, 50);
        AddTextArray(command, "productVersions", productVersions);
        AddText(command, "customerNo", customerNo, 50);
        AddTextArray(command, "lotNos", lotNos);
        AddText(command, "opNo", opNo, 20);
        AddText(command, "orgLotNo", orgLotNo, 50);
        AddText(command, "psNo", psNo, 50);
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = pageSize + 1;
        command.Parameters.Add("skip", NpgsqlDbType.Integer).Value = offset;

        var items = new List<ConfirmLotRow>(pageSize + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add(new ConfirmLotRow(
                    reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    reader.GetString(3), reader.GetString(4), reader.GetString(5),
                    reader.GetInt32(6), reader.GetDecimal(7), reader.GetString(8)));
            }
        }

        var hasMore = items.Count > pageSize;
        if (hasMore) items.RemoveAt(items.Count - 1);
        await transaction.CommitAsync(cancellationToken);
        return new ConfirmLotPage(page, pageSize, hasMore, items);
    }

    private static string? Filter(string? raw, string label, int maxLength, bool uppercase = false)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value)) return null;
        if (value.Length > maxLength)
            throw Rule(400, $"{label}不可超過 {maxLength} 個字元。");
        return uppercase ? value.ToUpperInvariant() : value;
    }

    private static string? ExactValue(string? raw, string label, int maxLength)
    {
        if (raw is null || raw.Length == 0) return null;
        if (string.IsNullOrWhiteSpace(raw) || raw.Contains('\0') || raw.Length > maxLength)
            throw Rule(400, $"{label}鍵值不可為空白或超出長度。");
        try { _ = new UTF8Encoding(false, true).GetByteCount(raw); }
        catch (EncoderFallbackException) { throw Rule(400, $"{label}含無效 Unicode。"); }
        return raw;
    }

    private static string[] ParseExactList(string? raw, string label, int maxLength)
    {
        if (raw is null || raw.Length == 0) return [];
        var parts = raw.Split('|');
        if (parts.Length > MaxListValues) throw Rule(400, $"{label}最多可指定 {MaxListValues} 個值。");
        var values = new List<string>(parts.Length);
        foreach (var part in parts)
            values.Add(ExactValue(part,label,maxLength) ?? throw Rule(400,$"{label}含空白項目。"));
        return values.Distinct(StringComparer.Ordinal).ToArray();
    }

    private static void AddText(NpgsqlCommand command, string name, string? value, int length) =>
        command.Parameters.Add(name, NpgsqlDbType.Varchar, length).Value = (object?)value ?? DBNull.Value;

    private static void AddTextArray(NpgsqlCommand command, string name, string[] values) =>
        command.Parameters.Add(name, NpgsqlDbType.Array | NpgsqlDbType.Varchar).Value = values;

    private static ConfirmLotRuleException Rule(int statusCode, string message) =>
        new(statusCode, message);
}

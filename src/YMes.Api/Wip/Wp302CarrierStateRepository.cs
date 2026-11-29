using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp302CarrierStateRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;
    private const int MaxDetailsPerCarrier = 10_000;

    public async Task<Wp302Page<Wp302CarrierStateItem>> GetCarriersAsync(
        Wp302CarrierStateQuery query, CancellationToken cancellationToken)
    {
        var search = OptionalText(query.Search, 100, "Search");
        var page = NormalizePage(query.Page, query.PageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        var rows = new List<Wp302CarrierStateItem>(page.PageSize + 1);

        await using (var command = new NpgsqlCommand("""
            SELECT carrierno, carriercategory, carriertype, carrierstate, description
            FROM "YMES".tblwipcarrierstate
            WHERE @search IS NULL
               OR strpos(upper(carrierno), upper(@search)) > 0
               OR strpos(upper(carriercategory), upper(@search)) > 0
               OR strpos(upper(carriertype), upper(@search)) > 0
            ORDER BY carrierno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "search", search);
            PageParameters(command, page);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add(new(
                    reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    NullableDecimal(reader, 3), NullableString(reader, 4)));
            }
        }

        var result = FinishPage(page, rows);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<IReadOnlyList<Wp302CarrierStateDetailItem>> GetDetailsAsync(
        string? carrierNoInput, CancellationToken cancellationToken)
    {
        var carrierNo = RequiredText(carrierNoInput, 50, "CarrierNo");
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);

        await using (var exists = new NpgsqlCommand("""
            SELECT 1 FROM "YMES".tblwipcarrierstate WHERE carrierno = @carrierNo;
            """, connection, transaction))
        {
            Text(exists, "carrierNo", carrierNo);
            if (await exists.ExecuteScalarAsync(cancellationToken) is null)
                throw new Wp302CarrierStateRuleException(404, "找不到此載具現況。");
        }

        var rows = new List<Wp302CarrierStateDetailItem>();
        await using (var command = new NpgsqlCommand("""
            SELECT carrierposition, contentid, bcip, componentno, flag
            FROM "YMES".tblwipcarrierstatedetail
            WHERE carrierno = @carrierNo
            ORDER BY carrierposition, contentid COLLATE "C", lotno COLLATE "C",
                     componentno COLLATE "C", bcip COLLATE "C", flag,
                     eventtime NULLS FIRST, s_bindmode NULLS FIRST,
                     s_bindopno COLLATE "C" NULLS FIRST, s_bindtype NULLS FIRST
            LIMIT @take;
            """, connection, transaction))
        {
            Text(command, "carrierNo", carrierNo);
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxDetailsPerCarrier + 1;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add(new(reader.GetDecimal(0), reader.GetString(1), reader.GetString(2),
                    reader.GetString(3), reader.GetDecimal(4)));
            }
        }

        if (rows.Count > MaxDetailsPerCarrier)
            throw new Wp302CarrierStateRuleException(StatusCodes.Status422UnprocessableEntity,
                $"此載具明細超過單次查詢上限 {MaxDetailsPerCarrier:N0} 筆，請先檢查來源資料。");

        await transaction.CommitAsync(cancellationToken);
        return rows;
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

    private static Wp302Page<T> FinishPage<T>(NormalizedPage page, List<T> rows)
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

    private static string RequiredText(string? value, int maxLength, string field) =>
        OptionalText(value, maxLength, field) ?? throw Bad($"{field} 為必填欄位。");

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

    private static Wp302CarrierStateRuleException Bad(string message) => new(400, message);
    private sealed record NormalizedPage(int Page, int PageSize, int Offset);
}

public sealed class Wp302CarrierStateRuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

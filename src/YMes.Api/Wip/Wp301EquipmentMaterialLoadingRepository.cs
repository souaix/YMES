using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp301EquipmentMaterialLoadingRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;

    public async Task<Wp301Page<Wp301EquipmentItem>> GetEquipmentAsync(
        Wp301EquipmentLookupQuery query, CancellationToken cancellationToken)
    {
        var search = OptionalText(query.Search, 100, "Search");
        var page = NormalizePage(query.Page, query.PageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        var rows = new List<Wp301EquipmentItem>(page.PageSize + 1);

        await using (var command = new NpgsqlCommand("""
            SELECT equipmentno,equipmenttype,equipmentname,equipmentclass,issuestate
            FROM "YMES".tbleqpequipmentbasis
            WHERE issuestate=2
              AND equipmentclass <> 'VIRTUAL'
              AND (@search IS NULL OR strpos(upper(equipmentno),upper(@search))>0
                   OR strpos(upper(equipmenttype),upper(@search))>0
                   OR strpos(upper(COALESCE(equipmentname,'')),upper(@search))>0)
            ORDER BY equipmentno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "search", search);
            PageParameters(command, page);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0), reader.GetString(1), NullableString(reader, 2),
                    NullableString(reader, 3), reader.GetDecimal(4)));
        }

        var result = FinishPage(page, rows);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp301Page<Wp301MountedMaterial>> GetMountedMaterialsAsync(
        Wp301MountedMaterialQuery query, CancellationToken cancellationToken)
    {
        var equipmentNo = RequiredText(query.EquipmentNo, 50, "EquipmentNo");
        var page = NormalizePage(query.Page, query.PageSize);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await RequireEquipmentAsync(connection, transaction, equipmentNo, cancellationToken);
        var rows = new List<Wp301MountedMaterial>(page.PageSize + 1);

        await using (var command = new NpgsqlCommand("""
            SELECT equipmentno,materialno,checklotno,mono,inputmaterialno,materiallotno,seq,
                   inputqty,qty,reviser,revisedate,opendate,expiredate,acclimationdate,
                   putinplaceno,putinplacetype,materiallevel,locatorno,hascomponent,deducttype
            FROM "YMES".tblwipeqpmaterialstate
            WHERE equipmentno=@equipmentNo
            ORDER BY putinplacetype NULLS FIRST,materialno COLLATE "C",checklotno,
                     materiallevel NULLS FIRST,seq,inputmaterialno COLLATE "C",
                     materiallotno COLLATE "C",mono COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "equipmentNo", equipmentNo);
            PageParameters(command, page);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0), reader.GetString(1), reader.GetDecimal(2),
                    reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetDecimal(6),
                    reader.GetDecimal(7), reader.GetDecimal(8), reader.GetString(9),
                    DateTime.SpecifyKind(reader.GetDateTime(10), DateTimeKind.Unspecified),
                    NullableDateTime(reader, 11), NullableDateTime(reader, 12), NullableDateTime(reader, 13),
                    NullableString(reader, 14), NullableDecimal(reader, 15), NullableDecimal(reader, 16),
                    NullableString(reader, 17), NullableDecimal(reader, 18), NullableDecimal(reader, 19)));
        }

        var result = FinishPage(page, rows);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp301Page<Wp301MountedComponent>> GetMountedComponentsAsync(
        Wp301MountedComponentQuery query, CancellationToken cancellationToken)
    {
        var equipmentNo = RequiredText(query.EquipmentNo, 50, "EquipmentNo");
        var moNo = RequiredText(query.MoNo, 50, "MoNo");
        var materialNo = RequiredText(query.MaterialNo, 50, "MaterialNo");
        var inputMaterialNo = RequiredText(query.InputMaterialNo, 50, "InputMaterialNo");
        var materialLotNo = RequiredText(query.MaterialLotNo, 50, "MaterialLotNo");
        var page = NormalizePage(query.Page, query.PageSize);

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await RequireEquipmentAsync(connection, transaction, equipmentNo, cancellationToken);
        await RequireMountedMaterialAsync(connection, transaction, equipmentNo, moNo, materialNo,
            inputMaterialNo, materialLotNo, cancellationToken);
        var rows = new List<Wp301MountedComponent>(page.PageSize + 1);

        await using (var command = new NpgsqlCommand("""
            SELECT mono,equipmentno,materialno,inputmaterialno,materiallotno,componentno,
                   goodqty,scrapqty,unitno,componentlotno,s_lasermark,b_cassetteno,slotno
            FROM "YMES".tblwipeqpmtlstate_comp
            WHERE mono=@moNo AND equipmentno=@equipmentNo AND materialno=@materialNo
              AND inputmaterialno=@inputMaterialNo AND materiallotno=@materialLotNo
            ORDER BY componentno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, transaction))
        {
            Text(command, "moNo", moNo);
            Text(command, "equipmentNo", equipmentNo);
            Text(command, "materialNo", materialNo);
            Text(command, "inputMaterialNo", inputMaterialNo);
            Text(command, "materialLotNo", materialLotNo);
            PageParameters(command, page);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetDecimal(6),
                    reader.GetDecimal(7), reader.GetString(8), NullableString(reader, 9),
                    NullableString(reader, 10), NullableString(reader, 11), NullableString(reader, 12)));
        }

        var result = FinishPage(page, rows);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private static async Task RequireEquipmentAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string equipmentNo,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT 1
            FROM "YMES".tbleqpequipmentbasis
            WHERE equipmentno=@equipmentNo AND issuestate=2 AND equipmentclass <> 'VIRTUAL';
            """, connection, transaction);
        Text(command, "equipmentNo", equipmentNo);
        if (await command.ExecuteScalarAsync(cancellationToken) is null)
            throw new Wp301EquipmentMaterialLoadingRuleException(404, "找不到已核准且非虛擬的設備。");
    }

    private static async Task RequireMountedMaterialAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string equipmentNo, string moNo,
        string materialNo, string inputMaterialNo, string materialLotNo,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT 1
            FROM "YMES".tblwipeqpmaterialstate
            WHERE equipmentno=@equipmentNo AND mono=@moNo AND materialno=@materialNo
              AND inputmaterialno=@inputMaterialNo AND materiallotno=@materialLotNo;
            """, connection, transaction);
        Text(command, "equipmentNo", equipmentNo);
        Text(command, "moNo", moNo);
        Text(command, "materialNo", materialNo);
        Text(command, "inputMaterialNo", inputMaterialNo);
        Text(command, "materialLotNo", materialLotNo);
        if (await command.ExecuteScalarAsync(cancellationToken) is null)
            throw new Wp301EquipmentMaterialLoadingRuleException(404, "找不到此設備的指定上料列。");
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

    private static DateTime? NullableDateTime(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : DateTime.SpecifyKind(reader.GetDateTime(ordinal), DateTimeKind.Unspecified);

    private static Wp301Page<T> FinishPage<T>(NormalizedPage page, List<T> rows)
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
        try { if (new UTF8Encoding(false, true).GetByteCount(normalized) > maxLength) throw Bad($"{field} 長度不可超過 {maxLength} 個 UTF-8 位元組。"); }
        catch (EncoderFallbackException) { throw Bad($"{field} 含無效 Unicode。"); }
        if (normalized.Contains('\0') || normalized.Any(char.IsControl))
            throw Bad($"{field} 含無效字元。");
        return normalized;
    }

    private static Wp301EquipmentMaterialLoadingRuleException Bad(string message) => new(400, message);
    private sealed record NormalizedPage(int Page, int PageSize, int Offset);
}

public sealed class Wp301EquipmentMaterialLoadingRuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

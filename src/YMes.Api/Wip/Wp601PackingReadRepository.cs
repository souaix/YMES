using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp601PackingReadRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;
    private const string Schema = "\"YMES\".";

    private static readonly LevelSource[] Levels =
    [
        new(1, "tblwipmolinepackl1", "tblwipmolinepackl1detail", "l1_packingno", "lotno", true),
        new(2, "tblwipmolinepackl2", "tblwipmolinepackl2detail", "l2_packingno", "from_packingno", false),
        new(3, "tblwipmolinepackl3", "tblwipmolinepackl3detail", "l3_packingno", "from_packingno", false),
        new(4, "tblwipmolinepackl4", "tblwipmolinepackl4detail", "l4_packingno", "from_packingno", false),
        new(5, "tblwipmolinepackl5", "tblwipmolinepackl5detail", "l5_packingno", "from_packingno", false),
        new(6, "tblwipmolinepackl6", "tblwipmolinepackl6detail", "l6_packingno", "from_packingno", false)
    ];

    public async Task<Wp601PackagePage> ListPackagesAsync(Wp601PackageQuery query, CancellationToken cancellationToken)
    {
        var filter = Normalize(query);
        var level = Source(filter.Level);
        var offset = checked((filter.Page - 1) * filter.PageSize);
        var conditions = new List<string>();
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };

        if (filter.PackingNo is not null)
        {
            conditions.Add($"{level.PackingNoColumn}=@packingNo");
            AddText(command, "packingNo", filter.PackingNo);
        }
        if (filter.MoNo is not null)
        {
            conditions.Add("mono=@moNo");
            AddText(command, "moNo", filter.MoNo);
        }
        if (filter.PdLineNo is not null)
        {
            conditions.Add("pdlineno=@pdLineNo");
            AddText(command, "pdLineNo", filter.PdLineNo);
        }
        if (filter.CloseFlag is not null)
        {
            conditions.Add("closeflag=@closeFlag");
            command.Parameters.Add("closeFlag", NpgsqlDbType.Numeric).Value = (decimal)filter.CloseFlag.Value;
        }

        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = filter.PageSize + 1;
        command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = offset;
        command.CommandText = $"""
            SELECT {level.PackingNoColumn}, {level.PackingNameColumn}, pdlineno, mono,
                   closeflag::integer, creator, createdate, labelprintid
            FROM {Schema}{level.MasterTable}
            WHERE {string.Join(" AND ", conditions)}
            ORDER BY {level.PackingNoColumn} COLLATE "C"
            LIMIT @take OFFSET @offset;
            """;

        var items = new List<Wp601PackageRow>(filter.PageSize + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                items.Add(new Wp601PackageRow(
                    reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                    reader.GetInt32(4), reader.GetString(5), DateTime.SpecifyKind(reader.GetDateTime(6), DateTimeKind.Unspecified),
                    OptionalText(reader, 7)));
        }

        var hasMore = items.Count > filter.PageSize;
        if (hasMore) items.RemoveAt(items.Count - 1);
        await transaction.CommitAsync(cancellationToken);
        return new Wp601PackagePage(filter.Level, filter.Page, filter.PageSize, hasMore, items);
    }

    public async Task<Wp601PackageContentsPage?> GetContentsAsync(
        int levelNumber, string packingNo, Wp601PackageContentsQuery query, CancellationToken cancellationToken)
    {
        var level = Source(levelNumber);
        var normalizedPackingNo = RequiredText(packingNo, "PackingNo", 50);
        var (page, pageSize) = NormalizePage(query.Page, query.PageSize);
        var offset = checked((page - 1) * pageSize);

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using (var exists = new NpgsqlCommand(
            $"SELECT 1 FROM {Schema}{level.MasterTable} WHERE {level.PackingNoColumn}=@packingNo;", connection, transaction))
        {
            AddText(exists, "packingNo", normalizedPackingNo);
            var found = await exists.ExecuteScalarAsync(cancellationToken);
            if (found is null)
            {
                await transaction.CommitAsync(cancellationToken);
                return null;
            }
        }

        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        AddText(command, "packingNo", normalizedPackingNo);
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = pageSize + 1;
        command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = offset;
        var quantity = level.HasLotQuantity ? "packqty" : "NULL::numeric(12,4)";
        command.CommandText = $"""
            SELECT {level.ItemColumn}, {quantity}, creator, createdate
            FROM {Schema}{level.DetailTable}
            WHERE {level.PackingNoColumn}=@packingNo
            ORDER BY {level.ItemColumn} COLLATE "C"
            LIMIT @take OFFSET @offset;
            """;

        var items = new List<Wp601PackageContentRow>(pageSize + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                items.Add(new Wp601PackageContentRow(
                    reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetDecimal(1),
                    reader.GetString(2), DateTime.SpecifyKind(reader.GetDateTime(3), DateTimeKind.Unspecified)));
        }

        var hasMore = items.Count > pageSize;
        if (hasMore) items.RemoveAt(items.Count - 1);
        await transaction.CommitAsync(cancellationToken);
        return new Wp601PackageContentsPage(levelNumber, normalizedPackingNo, page, pageSize, hasMore, items);
    }

    public async Task<Wp601PackageRelationPage> ListRelationsAsync(Wp601RelationQuery query, CancellationToken cancellationToken)
    {
        var fromPackingNo = OptionalText(query.FromPackingNo, "FromPackingNo", 50);
        var toPackingNo = OptionalText(query.ToPackingNo, "ToPackingNo", 50);
        if (fromPackingNo is null && toPackingNo is null)
            throw Bad("FromPackingNo 或 ToPackingNo 必須至少提供一個精確條件。");
        if (query.FromPackingLevel is < 0 or > 6)
            throw Bad("FromPackingLevel 必須介於 0 到 6。");
        var (page, pageSize) = NormalizePage(query.Page, query.PageSize);
        var offset = checked((page - 1) * pageSize);
        var conditions = new List<string>();

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        if (fromPackingNo is not null)
        {
            conditions.Add("from_packingno=@fromPackingNo");
            AddText(command, "fromPackingNo", fromPackingNo);
        }
        if (query.FromPackingLevel is not null)
        {
            conditions.Add("from_packinglevel=@fromPackingLevel");
            command.Parameters.Add("fromPackingLevel", NpgsqlDbType.Numeric).Value = (decimal)query.FromPackingLevel.Value;
        }
        if (toPackingNo is not null)
        {
            conditions.Add("to_packingno=@toPackingNo");
            AddText(command, "toPackingNo", toPackingNo);
        }
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = pageSize + 1;
        command.Parameters.Add("offset", NpgsqlDbType.Integer).Value = offset;
        command.CommandText = $"""
            SELECT from_packingno, from_packinglevel::integer, to_packingno, to_packinglevel::integer, mono
            FROM {Schema}tblwipmolinepackrelation
            WHERE {string.Join(" AND ", conditions)}
            ORDER BY from_packinglevel, from_packingno COLLATE "C",
                     to_packinglevel, to_packingno COLLATE "C", mono COLLATE "C" NULLS FIRST
            LIMIT @take OFFSET @offset;
            """;

        var items = new List<Wp601PackageRelationRow>(pageSize + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                items.Add(new Wp601PackageRelationRow(
                    reader.GetString(0), reader.GetInt32(1), reader.GetString(2), reader.GetInt32(3), OptionalText(reader, 4)));
        }

        var hasMore = items.Count > pageSize;
        if (hasMore) items.RemoveAt(items.Count - 1);
        await transaction.CommitAsync(cancellationToken);
        return new Wp601PackageRelationPage(page, pageSize, hasMore, items);
    }

    private static async Task<NpgsqlTransaction> BeginReadOnlyAsync(NpgsqlConnection connection, CancellationToken cancellationToken)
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

    private static PackageFilter Normalize(Wp601PackageQuery query)
    {
        if (query.Level is null) throw Bad("Level 必須介於 1 到 6。");
        _ = Source(query.Level.Value);
        var packingNo = OptionalText(query.PackingNo, "PackingNo", 50);
        var moNo = OptionalText(query.MoNo, "MONo", 50);
        var pdLineNo = OptionalText(query.PdLineNo, "PDLineNo", 50);
        if (packingNo is null && moNo is null)
            throw Bad("PackingNo 或 MONo 必須至少提供一個精確條件。");
        if (query.CloseFlag is < 0 or > 2) throw Bad("CloseFlag 必須介於 0 到 2。");
        var (page, pageSize) = NormalizePage(query.Page, query.PageSize);
        return new(query.Level.Value, packingNo, moNo, pdLineNo, query.CloseFlag, page, pageSize);
    }

    private static (int Page, int PageSize) NormalizePage(int? pageValue, int? pageSizeValue)
    {
        var page = pageValue ?? 1;
        var pageSize = pageSizeValue ?? 50;
        if (page is < 1 or > MaxPage) throw Bad($"頁碼必須介於 1 到 {MaxPage:N0}。");
        if (pageSize is < 1 or > MaxPageSize) throw Bad($"每頁筆數必須介於 1 到 {MaxPageSize}。");
        return (page, pageSize);
    }

    private static LevelSource Source(int level) =>
        Levels.FirstOrDefault(item => item.Level == level) ?? throw Bad("Level 必須介於 1 到 6。");

    private static string? OptionalText(string? value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return RequiredText(value, field, maxLength);
    }

    private static string RequiredText(string value, string field, int maxLength)
    {
        var normalized = value.Trim();
        try { _ = new UTF8Encoding(false, true).GetByteCount(normalized); }
        catch (EncoderFallbackException) { throw Bad($"{field} 含無效 Unicode。"); }
        if (normalized.Length == 0 || normalized.Contains('\0') || normalized.Any(char.IsControl) || normalized.EnumerateRunes().Count() > maxLength)
            throw Bad($"{field} 長度或字元不正確（最多 {maxLength} 字元）。");
        return normalized;
    }

    private static void AddText(NpgsqlCommand command, string name, string value) =>
        command.Parameters.Add(name, NpgsqlDbType.Varchar).Value = value;

    private static string? OptionalText(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    private static Wp601PackingRuleException Bad(string message) => new(400, message);

    private sealed record LevelSource(
        int Level,
        string MasterTable,
        string DetailTable,
        string PackingNoColumn,
        string ItemColumn,
        bool HasLotQuantity)
    {
        public string PackingNameColumn => $"l{Level}_packingname";
    }

    private sealed record PackageFilter(
        int Level,
        string? PackingNo,
        string? MoNo,
        string? PdLineNo,
        int? CloseFlag,
        int Page,
        int PageSize);
}

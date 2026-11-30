using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp601PackingReadRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;
    private const int MaxHierarchyNodes = 2_000;
    private const int MaxLabelPrinters = 100;
    private const int MaxPackingAccessories = 200;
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

    public async Task<Wp601PackingHierarchy?> GetHierarchyAsync(
        int levelNumber, string packingNo, CancellationToken cancellationToken)
    {
        var source = Source(levelNumber);
        var normalizedPackingNo = RequiredText(packingNo, "PackingNo", 50);

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        MutableHierarchyNode? root = null;
        await using (var command = new NpgsqlCommand($"""
            SELECT {source.PackingNoColumn}, {source.PackingNameColumn}, pdlineno, mono, closeflag::integer
            FROM {Schema}{source.MasterTable}
            WHERE {source.PackingNoColumn}=@packingNo;
            """, connection, transaction))
        {
            AddText(command, "packingNo", normalizedPackingNo);
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    root = new MutableHierarchyNode(
                        levelNumber,
                        reader.GetString(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetInt32(4));
                }
            }
        }

        if (root is null)
        {
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var nodeCount = 1;
        var lotCount = 0;
        var currentParents = new List<MutableHierarchyNode> { root };
        var seenPackages = new HashSet<(int Level, string PackingNo)> { (levelNumber, normalizedPackingNo) };

        for (var currentLevel = levelNumber; currentLevel >= 1 && currentParents.Count > 0; currentLevel--)
        {
            var currentSource = Source(currentLevel);
            var parentsByNo = currentParents.ToDictionary(node => node.PackingNo!, StringComparer.Ordinal);
            var parentPackingNos = parentsByNo.Keys.ToArray();
            var remainingCapacity = MaxHierarchyNodes - nodeCount;

            await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
            command.Parameters.Add("parentPackingNos", NpgsqlDbType.Array | NpgsqlDbType.Varchar).Value = parentPackingNos;
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = remainingCapacity + 1;

            if (currentLevel == 1)
            {
                command.CommandText = $"""
                    SELECT l1_packingno, lotno, packqty
                    FROM {Schema}{currentSource.DetailTable}
                    WHERE l1_packingno=ANY(@parentPackingNos)
                    ORDER BY l1_packingno COLLATE "C", lotno COLLATE "C"
                    LIMIT @take;
                    """;

                var leafRows = new List<(string Parent, string LotNo, decimal PackQty)>();
                await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                {
                    while (await reader.ReadAsync(cancellationToken))
                        leafRows.Add((reader.GetString(0), reader.GetString(1), reader.GetDecimal(2)));
                }

                if (leafRows.Count > remainingCapacity)
                    throw TooLargeHierarchy();

                foreach (var row in leafRows)
                {
                    if (!parentsByNo.TryGetValue(row.Parent, out var parent))
                        throw InconsistentHierarchy("包裝明細的父箱不在目前查詢階層內。");
                    parent.Children.Add(new MutableHierarchyNode(row.LotNo, row.PackQty));
                    nodeCount++;
                    lotCount++;
                }
                currentParents = [];
                continue;
            }

            var childSource = Source(currentLevel - 1);
            command.CommandText = $"""
                SELECT d.{currentSource.PackingNoColumn}, d.from_packingno,
                       child.{childSource.PackingNoColumn}, child.{childSource.PackingNameColumn},
                       child.pdlineno, child.mono, child.closeflag::integer
                FROM {Schema}{currentSource.DetailTable} AS d
                LEFT JOIN {Schema}{childSource.MasterTable} AS child
                  ON child.{childSource.PackingNoColumn}=d.from_packingno
                WHERE d.{currentSource.PackingNoColumn}=ANY(@parentPackingNos)
                ORDER BY d.{currentSource.PackingNoColumn} COLLATE "C", d.from_packingno COLLATE "C"
                LIMIT @take;
                """;

            var childRows = new List<(string Parent, string PackingNo, string PackingName, string PdLineNo, string MoNo, int CloseFlag)>();
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    if (reader.IsDBNull(2))
                        throw InconsistentHierarchy("包裝明細指向不存在的下一層包裝主檔。");
                    childRows.Add((reader.GetString(0), reader.GetString(2), reader.GetString(3),
                        reader.GetString(4), reader.GetString(5), reader.GetInt32(6)));
                }
            }

            if (childRows.Count > remainingCapacity)
                throw TooLargeHierarchy();

            var nextParents = new List<MutableHierarchyNode>(childRows.Count);
            foreach (var row in childRows)
            {
                if (!parentsByNo.TryGetValue(row.Parent, out var parent))
                    throw InconsistentHierarchy("包裝明細的父箱不在目前查詢階層內。");
                if (!seenPackages.Add((currentLevel - 1, row.PackingNo)))
                    throw InconsistentHierarchy("同一包裝箱出現在多個父箱中，無法建立唯一階層。");

                var child = new MutableHierarchyNode(
                    currentLevel - 1, row.PackingNo, row.PackingName, row.PdLineNo, row.MoNo, row.CloseFlag);
                parent.Children.Add(child);
                nextParents.Add(child);
                nodeCount++;
            }
            currentParents = nextParents;
        }

        await transaction.CommitAsync(cancellationToken);
        return new Wp601PackingHierarchy(levelNumber, normalizedPackingNo, nodeCount, lotCount, root.ToContract());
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

    public async Task<Wp601PackingConfiguration?> GetConfigurationAsync(
        Wp601PackingConfigurationQuery query, CancellationToken cancellationToken)
    {
        var filter = Normalize(query);
        var conditions = new List<string> { "computername=@computerName" };
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        AddText(command, "computerName", filter.ComputerName);
        if (filter.PdLineNo is not null)
        {
            conditions.Add("pdlineno=@pdLineNo");
            AddText(command, "pdLineNo", filter.PdLineNo);
        }
        if (filter.MoNo is not null)
        {
            conditions.Add("mono=@moNo");
            AddText(command, "moNo", filter.MoNo);
        }
        command.CommandText = $"""
            SELECT computername,pdlineno,mono,
                   l1_packflag::integer,l2_packflag::integer,l3_packflag::integer,
                   l4_packflag::integer,l5_packflag::integer,l6_packflag::integer,
                   creator,createdate
            FROM {Schema}tblwipmolinepackconfig
            WHERE {string.Join(" AND ", conditions)};
            """;

        Wp601PackingConfiguration? result = null;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (await reader.ReadAsync(cancellationToken))
                result = new Wp601PackingConfiguration(
                    reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5),
                    reader.GetInt32(6), reader.GetInt32(7), reader.GetInt32(8),
                    reader.GetString(9), DateTime.SpecifyKind(reader.GetDateTime(10), DateTimeKind.Unspecified));
        }

        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp601LabelPrinterList> ListLabelPrintersAsync(
        Wp601LabelPrinterQuery query, CancellationToken cancellationToken)
    {
        var filter = Normalize(query);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        AddText(command, "computerName", filter.ComputerName);
        var where = "computername=@computerName";
        if (filter.LabelType is not null)
        {
            where += " AND labeltype=@labelType";
            AddText(command, "labelType", filter.LabelType);
        }
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxLabelPrinters + 1;
        command.CommandText = $"""
            SELECT packinglevel::integer,labeltype,printername
            FROM {Schema}tblwipmolinepacklabelprinter
            WHERE {where}
            ORDER BY labeltype COLLATE "C"
            LIMIT @take;
            """;

        var items = new List<Wp601LabelPrinterRow>(MaxLabelPrinters + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                items.Add(new Wp601LabelPrinterRow(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
        }
        if (items.Count > MaxLabelPrinters)
            throw new Wp601PackingRuleException(409,
                $"同一電腦標籤印表機設定超過 {MaxLabelPrinters} 筆，請先確認來源資料。");

        await transaction.CommitAsync(cancellationToken);
        return new Wp601LabelPrinterList(filter.ComputerName, items);
    }

    public async Task<Wp601ProductPackingAccessoryList> ListProductAccessoriesAsync(
        string productNoValue, string productVersionValue, CancellationToken cancellationToken)
    {
        var filter = NormalizeProduct(productNoValue, productVersionValue);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        AddText(command, "productNo", filter.ProductNo);
        AddText(command, "productVersion", filter.ProductVersion);
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxPackingAccessories + 1;
        command.CommandText = $"""
            SELECT accessorybarcode,description
            FROM {Schema}tblprdpackingaccessory
            WHERE productno=@productNo AND productversion=@productVersion
            ORDER BY accessorybarcode COLLATE "C"
            LIMIT @take;
            """;

        var items = new List<Wp601PackingAccessoryRow>(MaxPackingAccessories + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                items.Add(new Wp601PackingAccessoryRow(reader.GetString(0), OptionalText(reader, 1)));
        }
        if (items.Count > MaxPackingAccessories)
            throw new Wp601PackingRuleException(409,
                $"產品包裝配件超過 {MaxPackingAccessories} 筆，請先確認來源資料。");

        await transaction.CommitAsync(cancellationToken);
        return new Wp601ProductPackingAccessoryList(filter.ProductNo, filter.ProductVersion, items);
    }

    public async Task<Wp601RulePackingAccessoryList> ListPackingRuleAccessoriesAsync(
        string packingRuleNoValue, string packingRuleVersionValue, CancellationToken cancellationToken)
    {
        var filter = NormalizePackingRule(packingRuleNoValue, packingRuleVersionValue);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        AddText(command, "packingRuleNo", filter.PackingRuleNo);
        AddText(command, "packingRuleVersion", filter.PackingRuleVersion);
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxPackingAccessories + 1;
        command.CommandText = $"""
            SELECT accessorybarcode,description
            FROM {Schema}tblprdpackingruleaccessory
            WHERE packingruleno=@packingRuleNo AND packingruleversion=@packingRuleVersion
            ORDER BY accessorybarcode COLLATE "C"
            LIMIT @take;
            """;

        var items = new List<Wp601PackingAccessoryRow>(MaxPackingAccessories + 1);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                items.Add(new Wp601PackingAccessoryRow(reader.GetString(0), OptionalText(reader, 1)));
        }
        if (items.Count > MaxPackingAccessories)
            throw new Wp601PackingRuleException(409,
                $"包裝規則配件超過 {MaxPackingAccessories} 筆，請先確認來源資料。");

        await transaction.CommitAsync(cancellationToken);
        return new Wp601RulePackingAccessoryList(filter.PackingRuleNo, filter.PackingRuleVersion, items);
    }

    public async Task<Wp601LotPackingState?> GetLotPackingStateAsync(
        string lotNoValue, CancellationToken cancellationToken)
    {
        var lotNo = RequiredText(lotNoValue, "LotNo", 50);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        await using var command = new NpgsqlCommand { Connection = connection, Transaction = transaction };
        AddText(command, "lotNo", lotNo);
        command.CommandText = $"""
            SELECT lotno,baselotno,loggroupserial,lotserial,opno,curqty,curunitno,
                   sysqty,sysunitno,status::integer,brno,lotstamp
            FROM {Schema}tblwiplotstate
            WHERE lotno=@lotNo
            ORDER BY opno COLLATE "C",status
            LIMIT 2;
            """;

        var items = new List<Wp601LotPackingState>(2);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                items.Add(new Wp601LotPackingState(
                    reader.GetString(0), reader.GetString(1), OptionalText(reader, 2), reader.GetString(3),
                    reader.GetString(4), reader.GetDecimal(5), reader.GetString(6), reader.GetDecimal(7),
                    reader.GetString(8), reader.GetInt32(9), reader.GetString(10), reader.GetDecimal(11)));
        }
        if (items.Count > 1)
            throw new Wp601PackingRuleException(409,
                "指定 LotNo 對應多筆 LotState；來源 WP601 查詢條件不足，已拒絕任選一筆。");

        await transaction.CommitAsync(cancellationToken);
        return items.Count == 0 ? null : items[0];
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

    private static (string ComputerName, string? PdLineNo, string? MoNo) Normalize(Wp601PackingConfigurationQuery query)
    {
        var computerName = RequiredText(query.ComputerName ?? string.Empty, "ComputerName", 50);
        return (computerName, OptionalText(query.PdLineNo, "PDLineNo", 50), OptionalText(query.MoNo, "MONo", 50));
    }

    private static (string ComputerName, string? LabelType) Normalize(Wp601LabelPrinterQuery query) =>
        (RequiredText(query.ComputerName ?? string.Empty, "ComputerName", 50), OptionalText(query.LabelType, "LabelType", 5));

    private static (string ProductNo, string ProductVersion) NormalizeProduct(string productNo, string productVersion) =>
        (RequiredText(productNo, "ProductNo", 50), RequiredText(productVersion, "ProductVersion", 5));

    private static (string PackingRuleNo, string PackingRuleVersion) NormalizePackingRule(string ruleNo, string ruleVersion) =>
        (RequiredText(ruleNo, "PackingRuleNo", 50), RequiredText(ruleVersion, "PackingRuleVersion", 5));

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

    private static Wp601PackingRuleException TooLargeHierarchy() =>
        new(409, $"包裝階層超過每次回應 {MaxHierarchyNodes:N0} 個節點；請改用分層明細 API 查詢。");

    private static Wp601PackingRuleException InconsistentHierarchy(string message) => new(409, message);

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

    private sealed class MutableHierarchyNode
    {
        public MutableHierarchyNode(int level, string packingNo, string packingName, string pdLineNo, string moNo, int closeFlag)
        {
            Level = level;
            PackingNo = packingNo;
            PackingName = packingName;
            PdLineNo = pdLineNo;
            MoNo = moNo;
            CloseFlag = closeFlag;
        }

        public MutableHierarchyNode(string lotNo, decimal packQty)
        {
            Level = 0;
            LotNo = lotNo;
            PackQty = packQty;
        }

        public int Level { get; }
        public string? PackingNo { get; }
        public string? PackingName { get; }
        public string? PdLineNo { get; }
        public string? MoNo { get; }
        public int? CloseFlag { get; }
        public string? LotNo { get; }
        public decimal? PackQty { get; }
        public List<MutableHierarchyNode> Children { get; } = [];

        public Wp601PackingHierarchyNode ToContract() => new(
            Level, PackingNo, PackingName, MoNo, PdLineNo, CloseFlag, LotNo, PackQty,
            Children.Select(child => child.ToContract()).ToArray());
    }
}

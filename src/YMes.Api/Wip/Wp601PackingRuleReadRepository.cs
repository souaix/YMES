using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp601PackingRuleReadRepository(NpgsqlDataSource dataSource)
{
    private const string Schema = "\"YMES\".";

    public async Task<Wp601PackingRuleReadResult> GetForProductAsync(
        string productNo, string productVersion, CancellationToken cancellationToken)
    {
        var normalizedProductNo = RequiredText(productNo, "ProductNo", 50);
        var normalizedProductVersion = RequiredText(productVersion, "ProductVersion", 5);

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        var mapping = await FindMappingForProductAsync(
            connection, transaction, normalizedProductNo, normalizedProductVersion, cancellationToken);
        var result = await ReadRuleAsync(
            connection, transaction, null, mapping, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Wp601PackingRuleReadResult> GetForMoAsync(string moNo, CancellationToken cancellationToken)
    {
        var normalizedMoNo = RequiredText(moNo, "MONo", 50);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await BeginReadOnlyAsync(connection, cancellationToken);
        var mapping = await FindMappingForMoAsync(connection, transaction, normalizedMoNo, cancellationToken);
        var result = await ReadRuleAsync(connection, transaction, normalizedMoNo, mapping, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private static async Task<RuleMapping> FindMappingForProductAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string productNo,
        string productVersion,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand($"""
            SELECT productno, productversion, packingruleno, packingruleversion
            FROM {Schema}tblprdpackingrulemap
            WHERE productno=@productNo AND productversion=@productVersion
            LIMIT 2;
            """, connection, transaction);
        AddText(command, "productNo", productNo);
        AddText(command, "productVersion", productVersion);
        return await ReadSingleMappingAsync(command, cancellationToken, "找不到此產品版本的包裝規則對應。");
    }

    private static async Task<RuleMapping> FindMappingForMoAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string moNo,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand($"""
            SELECT mo.productno, mo.productversion, map.packingruleno, map.packingruleversion
            FROM {Schema}tbloemobasis AS mo
            JOIN {Schema}tblprdpackingrulemap AS map
              ON map.productno=mo.productno AND map.productversion=mo.productversion
            WHERE mo.mono=@moNo AND mo.issuestate=2
            LIMIT 2;
            """, connection, transaction);
        AddText(command, "moNo", moNo);

        var mappings = new List<RuleMapping>(2);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                if (reader.IsDBNull(1))
                    throw Conflict("工單產品版本為空，無法解析包裝規則。");
                mappings.Add(new RuleMapping(
                    reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
            }
        }

        return RequireSingleMapping(mappings, "找不到已發行工單或其產品包裝規則對應。");
    }

    private static async Task<RuleMapping> ReadSingleMappingAsync(
        NpgsqlCommand command, CancellationToken cancellationToken, string missingMessage)
    {
        var mappings = new List<RuleMapping>(2);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                mappings.Add(new RuleMapping(
                    reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
        }

        return RequireSingleMapping(mappings, missingMessage);
    }

    private static RuleMapping RequireSingleMapping(IReadOnlyList<RuleMapping> mappings, string missingMessage)
    {
        if (mappings.Count == 0) throw new Wp601PackingRuleException(404, missingMessage);
        if (mappings.Count != 1) throw Conflict("產品包裝規則對應不唯一；請先修正主檔資料。");
        return mappings[0];
    }

    private static async Task<Wp601PackingRuleReadResult> ReadRuleAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string? moNo,
        RuleMapping mapping,
        CancellationToken cancellationToken)
    {
        var usesCurrentVersion = string.Equals(mapping.PackingRuleVersion, "*", StringComparison.Ordinal);
        var levelColumns = string.Join(", ", Enumerable.Range(1, 6).SelectMany(level => new[]
        {
            $"l{level}_name", $"l{level}_qty", $"l{level}_unitno", $"l{level}_num"
        }));
        var versionCondition = usesCurrentVersion
            ? "curversion=1 AND issuestate=2"
            : "packingruleversion=@packingRuleVersion";
        await using var command = new NpgsqlCommand($"""
            SELECT packingruleno, packingruleversion, issuestate, curversion, levelmax,
                   {levelColumns}, inlinepackingflag
            FROM {Schema}tblprdpackingrulebasis
            WHERE packingruleno=@packingRuleNo AND {versionCondition}
            LIMIT 2;
            """, connection, transaction);
        AddText(command, "packingRuleNo", mapping.PackingRuleNo);
        if (!usesCurrentVersion) AddText(command, "packingRuleVersion", mapping.PackingRuleVersion);

        var rows = new List<Wp601PackingRuleReadResult>(2);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var levelMax = Convert.ToInt32(reader.GetDecimal(4));
                if (levelMax is < 1 or > 6)
                    throw Conflict("包裝規則階層數不在 1 到 6 範圍內。");

                var levels = new List<Wp601PackingRuleLevel>(levelMax);
                for (var level = 1; level <= levelMax; level++)
                {
                    var ordinal = 5 + (level - 1) * 4;
                    levels.Add(new Wp601PackingRuleLevel(
                        level,
                        OptionalText(reader, ordinal),
                        OptionalDecimal(reader, ordinal + 1),
                        OptionalText(reader, ordinal + 2),
                        OptionalInt(reader, ordinal + 3)));
                }

                rows.Add(new Wp601PackingRuleReadResult(
                    moNo,
                    mapping.ProductNo,
                    mapping.ProductVersion,
                    mapping.PackingRuleNo,
                    mapping.PackingRuleVersion,
                    reader.GetString(1),
                    usesCurrentVersion,
                    Convert.ToInt32(reader.GetDecimal(3)) == 1,
                    Convert.ToInt32(reader.GetDecimal(2)),
                    levelMax,
                    Convert.ToInt32(reader.GetDecimal(29)),
                    levels));
            }
        }

        if (rows.Count == 0)
            throw new Wp601PackingRuleException(404, "包裝規則版本不存在或尚無已發行的目前版本。");
        if (rows.Count != 1)
            throw Conflict("包裝規則的目前已發行版本不唯一；請先修正主檔資料。");
        return rows[0];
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

    private static string RequiredText(string value, string field, int maxLength)
    {
        var normalized = value.Trim();
        try { _ = new UTF8Encoding(false, true).GetByteCount(normalized); }
        catch (EncoderFallbackException) { throw Bad($"{field} 含無效 Unicode。"); }
        if (normalized.Length == 0 || normalized.Contains('\0') || normalized.Any(char.IsControl) ||
            normalized.EnumerateRunes().Count() > maxLength)
            throw Bad($"{field} 長度或字元不正確（最多 {maxLength} 字元）。");
        return normalized;
    }

    private static void AddText(NpgsqlCommand command, string name, string value) =>
        command.Parameters.Add(name, NpgsqlDbType.Varchar).Value = value;

    private static string? OptionalText(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    private static decimal? OptionalDecimal(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);

    private static int? OptionalInt(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : Convert.ToInt32(reader.GetDecimal(ordinal));

    private static Wp601PackingRuleException Bad(string message) => new(400, message);
    private static Wp601PackingRuleException Conflict(string message) => new(409, message);

    private sealed record RuleMapping(
        string ProductNo,
        string ProductVersion,
        string PackingRuleNo,
        string PackingRuleVersion);
}

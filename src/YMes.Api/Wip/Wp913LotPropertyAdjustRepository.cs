using System.Data;
using System.Text;
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp913LotPropertyAdjustRepository(NpgsqlDataSource dataSource)
{
    private const int TimeoutSeconds = 6;
    private const string LotBasis = "\"YMES\".tblwiplotbasis";
    private const string LotProperty = "\"YMES\".tblwiplotproperty";
    private const string ComponentState = "\"YMES\".tblwipcomponentstate";
    private const string ComponentProperty = "\"YMES\".tblwipcomponentproperty";
    private const string LotPropertyDefinition = "\"YMES\".tblsyslotpropertybasis";
    private const string ComponentPropertyDefinition = "\"YMES\".tblsyscomponentproperty";
    private const string EventLog = "\"YMES\".tblsyseventlog";

    public async Task<Wp913LotDto> LotAsync(string lotNo, CancellationToken token)
    {
        lotNo = Key(lotNo, 50, "LotNo");
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
        await BeginReadOnlyAsync(connection, transaction, token);
        var lot = await ReadLotAsync(connection, transaction, lotNo, token);
        if (lot is null) throw NotFound("找不到指定生產批。");
        await transaction.CommitAsync(token);
        return lot;
    }

    public async Task<Wp913Page<Wp913PropertyDto>> LotPropertiesAsync(
        string lotNo, int page, int pageSize, CancellationToken token)
    {
        lotNo = Key(lotNo, 50, "LotNo");
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
        await BeginReadOnlyAsync(connection, transaction, token);
        if (await ReadLotAsync(connection, transaction, lotNo, token) is null) throw NotFound("找不到指定生產批。");
        var rows = new List<Wp913PropertyDto>(pageSize + 1);
        await using (var command = new NpgsqlCommand($"""
            SELECT p.propertyno,d.propertyname,p.propertyvalue,p.lotserial,d.datatype::integer
            FROM {LotProperty} AS p
            LEFT JOIN {LotPropertyDefinition} AS d ON d.propertyno=p.propertyno
            WHERE p.lotno=@lotNo
            ORDER BY p.propertyno COLLATE "C"
            LIMIT @take OFFSET @skip;
            """, connection, transaction) { CommandTimeout = TimeoutSeconds })
        {
            AddPage(command, page, pageSize); Text(command, "lotNo", lotNo);
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
                rows.Add(new(reader.GetString(0), NullableText(reader, 1), NullableText(reader, 2),
                    NullableText(reader, 3), NullableInt(reader, 4)));
        }
        var hasMore = TrimExtra(rows, pageSize);
        await transaction.CommitAsync(token);
        return new(rows, page, pageSize, hasMore);
    }

    public async Task<Wp913Page<Wp913ComponentDto>> ComponentsAsync(
        string lotNo, int page, int pageSize, CancellationToken token)
    {
        lotNo = Key(lotNo, 50, "LotNo");
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
        await BeginReadOnlyAsync(connection, transaction, token);
        if (await ReadLotAsync(connection, transaction, lotNo, token) is null) throw NotFound("找不到指定生產批。");
        var rows = new List<Wp913ComponentDto>(pageSize + 1);
        await using (var command = new NpgsqlCommand($"""
            SELECT componentno,goodqty,scrapqty,status::integer,lotserial
            FROM {ComponentState}
            WHERE lotno=@lotNo
            ORDER BY componentno COLLATE "C"
            LIMIT @take OFFSET @skip;
            """, connection, transaction) { CommandTimeout = TimeoutSeconds })
        {
            AddPage(command, page, pageSize); Text(command, "lotNo", lotNo);
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
                rows.Add(new(reader.GetString(0), NullableDecimal(reader, 1), NullableDecimal(reader, 2),
                    reader.GetInt32(3), NullableText(reader, 4)));
        }
        var hasMore = TrimExtra(rows, pageSize);
        await transaction.CommitAsync(token);
        return new(rows, page, pageSize, hasMore);
    }

    public async Task<Wp913Page<Wp913PropertyDto>> ComponentPropertiesAsync(
        string lotNo, string componentNo, int page, int pageSize, CancellationToken token)
    {
        lotNo = Key(lotNo, 50, "LotNo"); componentNo = Key(componentNo, 50, "ComponentNo");
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
        await BeginReadOnlyAsync(connection, transaction, token);
        if (await ReadLotAsync(connection, transaction, lotNo, token) is null) throw NotFound("找不到指定生產批。");
        if (!await ComponentExistsAsync(connection, transaction, lotNo, componentNo, token))
            throw NotFound("指定元件不屬於此生產批。");
        var rows = new List<Wp913PropertyDto>(pageSize + 1);
        await using (var command = new NpgsqlCommand($"""
            SELECT p.propertyno,d.propertyname,p.propertyvalue,p.lotserial,d.datatype::integer
            FROM {ComponentProperty} AS p
            LEFT JOIN {ComponentPropertyDefinition} AS d ON d.propertyno=p.propertyno
            WHERE p.lotno=@lotNo AND p.componentno=@componentNo
            ORDER BY p.propertyno COLLATE "C"
            LIMIT @take OFFSET @skip;
            """, connection, transaction) { CommandTimeout = TimeoutSeconds })
        {
            AddPage(command, page, pageSize); Text(command, "lotNo", lotNo); Text(command, "componentNo", componentNo);
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
                rows.Add(new(reader.GetString(0), NullableText(reader, 1), NullableText(reader, 2),
                    NullableText(reader, 3), NullableInt(reader, 4)));
        }
        var hasMore = TrimExtra(rows, pageSize);
        await transaction.CommitAsync(token);
        return new(rows, page, pageSize, hasMore);
    }

    public async Task<Wp913Page<Wp913PropertyDefinitionDto>> DefinitionsAsync(
        string? kindInput, string? searchInput, int page, int pageSize, CancellationToken token)
    {
        var kind = Kind(kindInput);
        var search = OptionalSearch(searchInput, 50, "Search");
        var table = kind == "lot" ? LotPropertyDefinition : ComponentPropertyDefinition;
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
        await BeginReadOnlyAsync(connection, transaction, token);
        var rows = new List<Wp913PropertyDefinitionDto>(pageSize + 1);
        await using (var command = new NpgsqlCommand($"""
            SELECT propertyno,propertyname,datatype::integer,transfertype::integer,description
            FROM {table}
            WHERE propertyno IS NOT NULL AND issuestate=2 AND tabletype=0
              AND (@search IS NULL OR strpos(lower(propertyno),lower(@search))>0
                   OR strpos(lower(coalesce(propertyname,'')),lower(@search))>0)
            ORDER BY propertyno COLLATE "C"
            LIMIT @take OFFSET @skip;
            """, connection, transaction) { CommandTimeout = TimeoutSeconds })
        {
            AddPage(command, page, pageSize); Text(command, "search", search);
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
                rows.Add(new(reader.GetString(0), NullableText(reader, 1), reader.GetInt32(2),
                    reader.GetInt32(3), NullableText(reader, 4)));
        }
        var hasMore = TrimExtra(rows, pageSize);
        await transaction.CommitAsync(token);
        return new(rows, page, pageSize, hasMore);
    }

    public Task<Wp913MutationResult> AddAsync(Wp913PropertyChange request, string actor,
        string? clientAddress, CancellationToken token) => MutateAsync(request, actor, clientAddress, "add", token);

    public Task<Wp913MutationResult> EditAsync(Wp913PropertyChange request, string actor,
        string? clientAddress, CancellationToken token) => MutateAsync(request, actor, clientAddress, "edit", token);

    public Task<Wp913MutationResult> DeleteAsync(Wp913PropertyChange request, string actor,
        string? clientAddress, CancellationToken token) => MutateAsync(request, actor, clientAddress, "delete", token);

    private async Task<Wp913MutationResult> MutateAsync(Wp913PropertyChange request, string actor,
        string? clientAddress, string action, CancellationToken token)
    {
        var change = Normalize(request, actor, clientAddress, action);
        var propertyTable = change.Kind == "lot" ? LotProperty : ComponentProperty;
        var definitionTable = change.Kind == "lot" ? LotPropertyDefinition : ComponentPropertyDefinition;
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable, token);
        await SetWriteTimeoutsAsync(connection, transaction, token);
        var lot = await ReadLotAsync(connection, transaction, change.LotNo, token);
        if (lot is null) throw NotFound("找不到指定生產批。");
        string? lotSerial = lot.LotSerial;
        if (change.Kind == "component")
        {
            var component = await ReadComponentForMutationAsync(connection, transaction,
                change.LotNo, change.ComponentNo!, token);
            if (!component.Exists)
                throw NotFound("指定元件不屬於此生產批。");
            lotSerial = component.LotSerial;
        }
        await EnsureDefinitionAsync(connection, transaction, definitionTable, change.PropertyNo, token);

        var key = change.Kind == "lot"
            ? $"{change.LotNo},{change.PropertyNo}"
            : $"{change.LotNo},{change.ComponentNo},{change.PropertyNo}";
        var oldValue = await ReadPropertyForUpdateAsync(connection, transaction, propertyTable, change, token);
        if (action == "add")
        {
            if (oldValue.Exists) throw Conflict("此屬性已存在，請重新查詢。");
            await InsertPropertyAsync(connection, transaction, propertyTable, change, lotSerial, token);
        }
        else
        {
            if (!oldValue.Exists) throw NotFound("找不到要修改的屬性。");
            if (!StringComparer.Ordinal.Equals(oldValue.Value, change.ExpectedValue))
                throw Conflict("屬性值已被其他操作修改，請重新查詢。");
            if (action == "edit")
                await UpdatePropertyAsync(connection, transaction, propertyTable, change, token);
            else
                await DeletePropertyAsync(connection, transaction, propertyTable, change, token);
        }
        await InsertEventAsync(connection, transaction, change, change.Actor, change.ClientAddress, action, key, token);
        await transaction.CommitAsync(token);
        return new(change.Kind, change.LotNo, change.ComponentNo, change.PropertyNo,
            action == "delete" ? null : change.PropertyValue, action);
    }

    private static async Task<Wp913LotDto?> ReadLotAsync(NpgsqlConnection c, NpgsqlTransaction t,
        string lotNo, CancellationToken token)
    {
        await using var command = new NpgsqlCommand($"""
            SELECT baselotno,orglotno,lotstate::numeric,mono,productno,productversion,lotserial
            FROM {LotBasis} WHERE baselotno=@lotNo;
            """, c, t) { CommandTimeout = TimeoutSeconds };
        Text(command, "lotNo", lotNo);
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        var result = new Wp913LotDto(reader.GetString(0), reader.GetString(1), reader.GetDecimal(2),
            reader.GetString(3), reader.GetString(4), reader.GetString(5), NullableText(reader, 6));
        if (await reader.ReadAsync(token)) throw Conflict("生產批主檔出現重複批號，無法安全操作。");
        return result;
    }

    private static async Task<bool> ComponentExistsAsync(NpgsqlConnection c, NpgsqlTransaction t,
        string lotNo, string componentNo, CancellationToken token)
    {
        await using var command = new NpgsqlCommand($"""
            SELECT EXISTS(SELECT 1 FROM {ComponentState} WHERE lotno=@lotNo AND componentno=@componentNo);
            """, c, t) { CommandTimeout = TimeoutSeconds };
        Text(command, "lotNo", lotNo); Text(command, "componentNo", componentNo);
        return (bool)(await command.ExecuteScalarAsync(token))!;
    }

    private static async Task<(bool Exists, string? LotSerial)> ReadComponentForMutationAsync(
        NpgsqlConnection c, NpgsqlTransaction t,
        string lotNo, string componentNo, CancellationToken token)
    {
        await using var command = new NpgsqlCommand($"""
            SELECT lotserial FROM {ComponentState}
            WHERE lotno=@lotNo AND componentno=@componentNo;
            """, c, t) { CommandTimeout = TimeoutSeconds };
        Text(command, "lotNo", lotNo); Text(command, "componentNo", componentNo);
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return (false, null);
        var lotSerial = NullableText(reader, 0);
        if (await reader.ReadAsync(token)) throw Conflict("元件鍵對應多筆資料，無法安全操作。");
        return (true, lotSerial);
    }

    private static async Task EnsureDefinitionAsync(NpgsqlConnection c, NpgsqlTransaction t,
        string table, string propertyNo, CancellationToken token)
    {
        await using var command = new NpgsqlCommand($"""
            SELECT 1 FROM {table}
            WHERE propertyno=@propertyNo AND tabletype=0;
            """, c, t) { CommandTimeout = TimeoutSeconds };
        Text(command, "propertyNo", propertyNo);
        if (await command.ExecuteScalarAsync(token) is null)
            throw Invalid("只允許 TableType=0 的屬性定義。");
    }

    private static async Task<(bool Exists, string? Value)> ReadPropertyForUpdateAsync(
        NpgsqlConnection c, NpgsqlTransaction t, string table, Wp913NormalizedChange change,
        CancellationToken token)
    {
        var where = change.Kind == "lot"
            ? "lotno=@lotNo AND propertyno=@propertyNo"
            : "lotno=@lotNo AND componentno=@componentNo AND propertyno=@propertyNo";
        await using var command = new NpgsqlCommand($"SELECT propertyvalue FROM {table} WHERE {where} FOR UPDATE;",
            c, t) { CommandTimeout = TimeoutSeconds };
        AddKeyParameters(command, change);
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return (false, null);
        var value = NullableText(reader, 0);
        if (await reader.ReadAsync(token)) throw Conflict("屬性鍵對應多筆資料，無法安全操作。");
        return (true, value);
    }

    private static async Task InsertPropertyAsync(NpgsqlConnection c, NpgsqlTransaction t, string table,
        Wp913NormalizedChange change, string? lotSerial, CancellationToken token)
    {
        var sql = change.Kind == "lot"
            ? $"INSERT INTO {table}(lotno,propertyno,propertyvalue,lotserial) VALUES(@lotNo,@propertyNo,@value,@lotSerial);"
            : $"INSERT INTO {table}(lotno,componentno,propertyno,propertyvalue,lotserial) VALUES(@lotNo,@componentNo,@propertyNo,@value,@lotSerial);";
        await using var command = new NpgsqlCommand(sql, c, t) { CommandTimeout = TimeoutSeconds };
        AddKeyParameters(command, change); Text(command, "value", change.PropertyValue); Text(command, "lotSerial", lotSerial);
        if (await command.ExecuteNonQueryAsync(token) != 1) throw Conflict("新增未影響一筆資料。");
    }

    private static async Task UpdatePropertyAsync(NpgsqlConnection c, NpgsqlTransaction t, string table,
        Wp913NormalizedChange change, CancellationToken token)
    {
        var where = change.Kind == "lot"
            ? "lotno=@lotNo AND propertyno=@propertyNo"
            : "lotno=@lotNo AND componentno=@componentNo AND propertyno=@propertyNo";
        await using var command = new NpgsqlCommand($"UPDATE {table} SET propertyvalue=@value WHERE {where} AND propertyvalue IS NOT DISTINCT FROM @expected;", c, t)
        { CommandTimeout = TimeoutSeconds };
        AddKeyParameters(command, change); Text(command, "value", change.PropertyValue); Text(command, "expected", change.ExpectedValue);
        if (await command.ExecuteNonQueryAsync(token) != 1) throw Conflict("屬性值已變更，請重新查詢。");
    }

    private static async Task DeletePropertyAsync(NpgsqlConnection c, NpgsqlTransaction t, string table,
        Wp913NormalizedChange change, CancellationToken token)
    {
        var where = change.Kind == "lot"
            ? "lotno=@lotNo AND propertyno=@propertyNo"
            : "lotno=@lotNo AND componentno=@componentNo AND propertyno=@propertyNo";
        await using var command = new NpgsqlCommand($"DELETE FROM {table} WHERE {where} AND propertyvalue IS NOT DISTINCT FROM @expected;", c, t)
        { CommandTimeout = TimeoutSeconds };
        AddKeyParameters(command, change); Text(command, "expected", change.ExpectedValue);
        if (await command.ExecuteNonQueryAsync(token) != 1) throw Conflict("屬性值已變更，請重新查詢。");
    }

    private static async Task InsertEventAsync(NpgsqlConnection c, NpgsqlTransaction t,
        Wp913NormalizedChange change, string actor, string? clientAddress, string action,
        string key, CancellationToken token)
    {
        var description = $"WP913 {action.ToUpperInvariant()} {change.Kind.ToUpperInvariant()} property {change.PropertyNo}; reason={change.Reason}";
        await using var command = new NpgsqlCommand($"""
            INSERT INTO {EventLog}(userid,recorddate,servicename,description,keyfield,keyvalue,computername)
            VALUES(@userId,LOCALTIMESTAMP(0),'wsWIP',@description,@keyField,@keyValue,@computerName);
            """, c, t) { CommandTimeout = TimeoutSeconds };
        Text(command, "userId", actor); Text(command, "description", description);
        Text(command, "keyField", change.Kind == "lot" ? "LotNo,PropertyNo" : "LotNo,ComponentNo,PropertyNo");
        Text(command, "keyValue", key); Text(command, "computerName", clientAddress);
        if (await command.ExecuteNonQueryAsync(token) != 1) throw Unavailable("稽核記錄未寫入。");
    }

    private static async Task BeginReadOnlyAsync(NpgsqlConnection c, NpgsqlTransaction t, CancellationToken token)
    {
        await using var command = new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='5s';", c, t)
        { CommandTimeout = TimeoutSeconds };
        await command.ExecuteNonQueryAsync(token);
    }

    private static async Task SetWriteTimeoutsAsync(NpgsqlConnection c, NpgsqlTransaction t, CancellationToken token)
    {
        await using var command = new NpgsqlCommand("SET LOCAL lock_timeout='2s'; SET LOCAL statement_timeout='5s';", c, t)
        { CommandTimeout = TimeoutSeconds };
        await command.ExecuteNonQueryAsync(token);
    }

    private static void AddPage(NpgsqlCommand command, int page, int pageSize)
    {
        command.Parameters.Add("take", NpgsqlDbType.Integer).Value = pageSize + 1;
        command.Parameters.Add("skip", NpgsqlDbType.Bigint).Value = (long)(page - 1) * pageSize;
    }

    private static bool TrimExtra<T>(List<T> rows, int pageSize)
    {
        var more = rows.Count > pageSize;
        if (more) rows.RemoveAt(rows.Count - 1);
        return more;
    }

    private static Wp913NormalizedChange Normalize(Wp913PropertyChange request, string actor,
        string? clientAddress, string action)
    {
        if (request is null) throw Invalid("表單不可為空。");
        var kind = Kind(request.Kind);
        var lotNo = Key(request.LotNo, 50, "LotNo");
        var componentNo = kind == "component" ? Key(request.ComponentNo, 50, "ComponentNo") : null;
        if (kind == "lot" && !string.IsNullOrWhiteSpace(request.ComponentNo))
            throw Invalid("批屬性不可帶入 ComponentNo。");
        var propertyNo = Key(request.PropertyNo, 20, "PropertyNo");
        var value = action == "delete" ? null : PropertyValue(request.PropertyValue);
        var reason = Reason(request.Reason);
        var user = BoundedText(actor, 10, true, "登入使用者")!;
        if (clientAddress is { Length: > 50 }) clientAddress = clientAddress[..50];
        string? expected = null;
        if (action != "add")
        {
            if (request.ExpectedValue.ValueKind == JsonValueKind.Undefined)
                throw Invalid("ExpectedValue 必須明確提供，可為字串或 null。");
            expected = request.ExpectedValue.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.String => ExpectedPropertyValue(request.ExpectedValue.GetString()),
                _ => throw Invalid("ExpectedValue 僅接受字串或 null。")
            };
        }
        return new(kind, lotNo, componentNo, propertyNo, value, reason, expected, user, clientAddress);
    }

    private static string Kind(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "lot" => "lot", "component" => "component", _ => throw Invalid("kind 僅接受 lot 或 component。")
    };

    private static string Key(string? value, int maxBytes, string field)
    {
        var normalized = value?.Trim().ToUpperInvariant();
        return BoundedText(normalized, maxBytes, true, field)!;
    }

    private static string? OptionalSearch(string? value, int maxBytes, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return BoundedText(value.Trim(), maxBytes, true, field);
    }

    private static string? PropertyValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw Invalid("PropertyValue 必填；刪除屬性請使用刪除操作。");
        return BoundedText(value, 255, true, "PropertyValue");
    }

    private static string? ExpectedPropertyValue(string? value) =>
        value is null ? null : BoundedText(value, 255, false, "ExpectedValue");

    private static string Reason(string? value)
    {
        var normalized = value?.Trim();
        return BoundedText(normalized, 255, true, "調整原因")!;
    }

    private static string? BoundedText(string? value, int maxBytes, bool required, string field)
    {
        if (value is null)
        {
            if (required) throw Invalid($"{field} 必填。");
            return null;
        }
        try
        {
            if (value.Contains('\0') || StrictUtf8.GetByteCount(value) > maxBytes)
                throw Invalid($"{field} 超過原始欄位長度或含無效字元。");
        }
        catch (EncoderFallbackException) { throw Invalid($"{field} 含無效 Unicode。"); }
        if (required && value.Trim().Length == 0) throw Invalid($"{field} 必填。");
        return value;
    }

    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    private static void AddKeyParameters(NpgsqlCommand command, Wp913NormalizedChange change)
    {
        Text(command, "lotNo", change.LotNo); Text(command, "componentNo", change.ComponentNo);
        Text(command, "propertyNo", change.PropertyNo);
    }

    private static void Text(NpgsqlCommand command, string name, string? value) =>
        command.Parameters.Add(name, NpgsqlDbType.Varchar).Value = (object?)value ?? DBNull.Value;

    private static string? NullableText(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    private static int? NullableInt(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);

    private static decimal? NullableDecimal(NpgsqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);

    private static Wp913RuleException Invalid(string message) => new(400, message);
    private static Wp913RuleException NotFound(string message) => new(404, message);
    private static Wp913RuleException Conflict(string message) => new(409, message);
    private static Wp913RuleException Unavailable(string message) => new(503, message);
}

public sealed record Wp913LotDto(string LotNo, string OrgLotNo, decimal LotState,
    string MoNo, string ProductNo, string ProductVersion, string? LotSerial);
public sealed record Wp913PropertyDto(string PropertyNo, string? PropertyName,
    string? PropertyValue, string? LotSerial, int? DataType);
public sealed record Wp913ComponentDto(string ComponentNo, decimal? GoodQty,
    decimal? ScrapQty, int Status, string? LotSerial);
public sealed record Wp913PropertyDefinitionDto(string PropertyNo, string? PropertyName,
    int DataType, int TransferType, string? Description);
public sealed record Wp913Page<T>(IReadOnlyList<T> Items, int Page, int PageSize, bool HasMore);
public sealed record Wp913PropertyChange(string? Kind, string? LotNo, string? ComponentNo,
    string? PropertyNo, string? PropertyValue, string? Reason, JsonElement ExpectedValue);
public sealed record Wp913MutationResult(string Kind, string LotNo, string? ComponentNo,
    string PropertyNo, string? PropertyValue, string Action);

internal sealed record Wp913NormalizedChange(string Kind, string LotNo, string? ComponentNo,
    string PropertyNo, string? PropertyValue, string Reason, string? ExpectedValue,
    string Actor, string? ClientAddress);

internal sealed class Wp913RuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

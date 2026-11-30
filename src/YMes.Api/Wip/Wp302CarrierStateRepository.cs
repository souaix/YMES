using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp302CarrierStateRepository(NpgsqlDataSource dataSource)
{
    private const int MaxPage = 10_000;
    private const int MaxPageSize = 100;
    private const int MaxDetails = 1_000;

    public async Task<Wp302CarrierPage> ListAsync(Wp302CarrierListQuery query, CancellationToken ct)
    {
        var page = query.Page ?? 1;
        var pageSize = query.PageSize ?? 50;
        if (page is < 1 or > MaxPage || pageSize is < 1 or > MaxPageSize)
            throw new Wp302CarrierRuleException(400, "頁碼或每頁筆數超出允許範圍。");
        var carrierType = OptionalFilter(query.CarrierType);
        var prefix = OptionalFilter(query.CarrierNoPrefix);
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var tx = await BeginReadAsync(connection, ct);
        await using var cmd = new NpgsqlCommand("""
            SELECT carrierno, carriercategory, carriertype, carrierstate::integer, description
            FROM "YMES".tblwipcarrierstate
            WHERE (@type IS NULL OR carriertype = @type)
              AND (@prefix IS NULL OR strpos(carrierno, @prefix) = 1)
            ORDER BY carrierno COLLATE "C"
            LIMIT @take OFFSET @offset;
            """, connection, tx);
        cmd.Parameters.Add("take", NpgsqlDbType.Integer).Value = pageSize + 1;
        cmd.Parameters.Add("offset", NpgsqlDbType.Integer).Value = checked((page - 1) * pageSize);
        cmd.Parameters.Add("type", NpgsqlDbType.Varchar).Value = (object?)carrierType ?? DBNull.Value;
        cmd.Parameters.Add("prefix", NpgsqlDbType.Varchar).Value = (object?)prefix ?? DBNull.Value;
        var items = new List<Wp302CarrierItem>(pageSize + 1);
        await using (var r = await cmd.ExecuteReaderAsync(ct))
        {
            while (await r.ReadAsync(ct))
                items.Add(new(r.GetString(0), r.GetString(1), r.GetString(2), r.IsDBNull(3) ? null : r.GetInt32(3), r.IsDBNull(4) ? null : r.GetString(4)));
        }
        var hasExtra = items.Count > pageSize;
        if (hasExtra) items.RemoveAt(items.Count - 1);
        var limitReached = page == MaxPage && hasExtra;
        await tx.CommitAsync(ct);
        return new(page, pageSize, hasExtra && !limitReached, limitReached, carrierType, prefix, items);
    }

    public async Task<Wp302CarrierDetails> DetailsAsync(string carrierNo, CancellationToken ct)
    {
        var number = ValidateCarrierNo(carrierNo);
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var tx = await BeginReadAsync(connection, ct);
        await using (var exists = new NpgsqlCommand("SELECT EXISTS (SELECT 1 FROM \"YMES\".tblwipcarrierstate WHERE carrierno=@no);", connection, tx))
        {
            exists.Parameters.Add("no", NpgsqlDbType.Varchar).Value = number;
            if (!(bool)(await exists.ExecuteScalarAsync(ct) ?? false))
                throw new Wp302CarrierRuleException(404, "找不到指定載具。");
        }
        await using var cmd = new NpgsqlCommand("""
            SELECT carrierposition::integer, contentid, bcip, componentno
            FROM "YMES".tblwipcarrierstatedetail
            WHERE carrierno = @no
            ORDER BY carrierposition, contentid COLLATE "C", bcip COLLATE "C", componentno COLLATE "C"
            LIMIT @take;
            """, connection, tx);
        cmd.Parameters.Add("no", NpgsqlDbType.Varchar).Value = number;
        cmd.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxDetails + 1;
        var items = new List<Wp302CarrierDetailItem>();
        await using (var r = await cmd.ExecuteReaderAsync(ct))
        {
            while (await r.ReadAsync(ct))
                items.Add(new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3)));
        }
        if (items.Count > MaxDetails)
            throw new Wp302CarrierRuleException(413, $"此載具內容超過 {MaxDetails} 筆，請聯繫系統管理員。");
        await tx.CommitAsync(ct);
        return new(number, items);
    }

    private static string? OptionalFilter(string? value) => string.IsNullOrEmpty(value) ? null : ValidateCarrierNo(value);

    internal static string ValidateCarrierNo(string value)
    {
        var number = value;
        try
        {
            _ = new UTF8Encoding(false, true).GetByteCount(number);
            if (number.Length == 0 || number.Contains('\0') || number.EnumerateRunes().Count() > 50)
                throw new Wp302CarrierRuleException(400, "載具編號長度或字元不正確。");
        }
        catch (EncoderFallbackException)
        {
            throw new Wp302CarrierRuleException(400, "載具編號不是有效文字。");
        }
        return number;
    }

    private static async Task<NpgsqlTransaction> BeginReadAsync(NpgsqlConnection connection, CancellationToken ct)
    {
        var tx = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        try
        {
            await using var cmd = new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout = '5s';", connection, tx);
            await cmd.ExecuteNonQueryAsync(ct);
            return tx;
        }
        catch { await tx.DisposeAsync(); throw; }
    }
}

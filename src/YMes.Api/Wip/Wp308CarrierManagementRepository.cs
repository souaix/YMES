using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp308CarrierManagementRepository(NpgsqlDataSource dataSource)
{
    private const int MaxDetails = 1_000;

    public async Task<Wp308CarrierDetails> DetailsAsync(string carrierNo, CancellationToken ct)
    {
        var number = Wp302CarrierStateRepository.ValidateCarrierNo(carrierNo);
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var tx = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        await using (var readOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout = '5s';", connection, tx))
            await readOnly.ExecuteNonQueryAsync(ct);

        string carrierType;
        bool typeFound;
        int? layer, capacity, start;
        await using (var cmd = new NpgsqlCommand("""
            SELECT s.carriertype, t.carriertype IS NOT NULL,
                   t.carrierlayer::integer, t.carriercapacity::integer, t.startposition::integer
            FROM "YMES".tblwipcarrierstate s
            LEFT JOIN "YMES".tbleqpcarriertype t ON t.carriertype = s.carriertype
            WHERE s.carrierno = @no;
            """, connection, tx))
        {
            cmd.Parameters.Add("no", NpgsqlDbType.Varchar).Value = number;
            await using var r = await cmd.ExecuteReaderAsync(ct);
            if (!await r.ReadAsync(ct)) throw new Wp302CarrierRuleException(404, "找不到指定載具。");
            carrierType = r.GetString(0); typeFound = r.GetBoolean(1);
            layer = r.IsDBNull(2) ? null : r.GetInt32(2);
            capacity = r.IsDBNull(3) ? null : r.GetInt32(3);
            start = r.IsDBNull(4) ? null : r.GetInt32(4);
        }
        var rows = new List<Wp308CarrierDetailItem>();
        await using (var cmd = new NpgsqlCommand("""
            SELECT carrierposition::integer, lotno, componentno
            FROM "YMES".tblwipcarrierstatedetail
            WHERE carrierno = @no
            ORDER BY carrierposition, lotno COLLATE "C", componentno COLLATE "C"
            LIMIT @take;
            """, connection, tx))
        {
            cmd.Parameters.Add("no", NpgsqlDbType.Varchar).Value = number;
            cmd.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxDetails + 1;
            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct)) rows.Add(new(r.GetInt32(0), r.GetString(1), r.GetString(2)));
        }
        if (rows.Count > MaxDetails)
            throw new Wp302CarrierRuleException(413, $"此載具內容超過 {MaxDetails} 筆，請聯繫系統管理員。");
        await tx.CommitAsync(ct);
        var total = layer is > 0 && capacity is > 0 ? checked(layer.Value * capacity.Value) : (int?)null;
        return new(number, carrierType, typeFound, layer, capacity, start, total, rows);
    }
}

using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

public sealed class Wp507FutureWaitReleaseRepository(NpgsqlDataSource dataSource, Wp507VersionTokens versionTokens)
{
    public async Task<Wp507ReleaseResult> ReleaseAsync(string? idempotencyKey, Wp507ReleaseRequest request, string actor, CancellationToken ct)
    {
        if (!Guid.TryParse(idempotencyKey, out var requestId) || requestId == Guid.Empty)
            throw Bad(400, "Idempotency-Key 必須為非空 UUID。 ");
        var lot = Required(request.LotNo, 50, "LotNo");
        var op = Required(request.OpNo, 20, "OPNo");
        if (string.IsNullOrWhiteSpace(actor)) throw Bad(401, "無法確認登入者。 ");
        actor = Required(actor, 10, "登入者");
        if (request.WaitTime is not (0 or 1)) throw Bad(400, "WaitTime 僅接受 0 或 1。 ");
        var waitTime = request.WaitTime.Value;
        var version = request.Version;
        if (string.IsNullOrEmpty(version) || version.Length > 2048 || version.Contains('\0'))
            throw Bad(400, "資料版本不正確，請重新查詢。 ");

        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var tx = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await using (var limits = new NpgsqlCommand("SET LOCAL lock_timeout='5s'; SET LOCAL statement_timeout='20s';", connection, tx))
            await limits.ExecuteNonQueryAsync(ct);
        if (!await Wp507ProviderGuard.IsReadyAsync(connection, tx, ct))
            throw Bad(503, "解除服務結構或授權尚未就緒。 ");
        await using (var commandLock = new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended(@key, 507));", connection, tx))
        {
            Text(commandLock, "key", requestId.ToString("D"));
            await commandLock.ExecuteNonQueryAsync(ct);
        }
        await using (var lookup = new NpgsqlCommand("""
            SELECT "YMES".ym_wp507_receipt_status(@id,@actor,@lot,@op,@wait,@version);
            """, connection, tx))
        {
            lookup.Parameters.Add("id", NpgsqlDbType.Uuid).Value = requestId;
            Text(lookup, "actor", actor); Text(lookup, "lot", lot); Text(lookup, "op", op); Text(lookup, "version", version);
            lookup.Parameters.Add("wait", NpgsqlDbType.Integer).Value = waitTime;
            var receiptStatus = (int)(await lookup.ExecuteScalarAsync(ct) ?? -2);
            if (receiptStatus == -1) throw Bad(409, "此請求識別碼已用於不同內容或登入者。 ");
            if (receiptStatus == 1) { await tx.CommitAsync(ct); return new(true, true); }
            if (receiptStatus != 0) throw Bad(503, "無法確認先前的解除結果。 ");
        }

        var tokenInfo = versionTokens.Read(version, lot, op, waitTime);
        if (tokenInfo.Expired) throw Bad(409, "資料版本已過期，請重新查詢。 ");

        int status;
        await using (var release = new NpgsqlCommand("""
            SELECT "YMES".ym_wp507_release(@id,@actor,@lot,@op,@wait,@version,@xmin);
            """, connection, tx))
        {
            release.Parameters.Add("id", NpgsqlDbType.Uuid).Value = requestId;
            Text(release, "actor", actor); Text(release, "lot", lot); Text(release, "op", op);
            Text(release, "version", version); Text(release, "xmin", tokenInfo.Xmin);
            release.Parameters.Add("wait", NpgsqlDbType.Integer).Value = waitTime;
            status = (int)(await release.ExecuteScalarAsync(ct) ?? 0);
        }
        if (status == -1) throw Bad(409, "此請求識別碼已用於不同內容或登入者。 ");
        if (status == -2) throw Bad(404, "此預先等待已不存在，請重新查詢。 ");
        if (status == -3) throw Bad(409, "預先等待已變更，請重新查詢。 ");
        if (status is not (1 or 2)) throw Bad(503, "資料或解除服務不符合預期。 ");
        await tx.CommitAsync(ct);
        return new(true, status == 2);
    }

    private static string Required(string? value, int maxLength, string field)
    {
        if (string.IsNullOrEmpty(value)) throw Bad(400, $"{field} 不可空白。 ");
        try { _ = new UTF8Encoding(false, true).GetByteCount(value); }
        catch (EncoderFallbackException) { throw Bad(400, $"{field} 含無效文字。 "); }
        if (value.Contains('\0') || value.EnumerateRunes().Count() > maxLength)
            throw Bad(400, $"{field} 長度或字元不正確。 ");
        return value;
    }
    private static void Text(NpgsqlCommand command, string name, string value) => command.Parameters.Add(name, NpgsqlDbType.Varchar).Value = value;
    private static Wp507FutureWaitRuleException Bad(int code, string message) => new(code, message);
}

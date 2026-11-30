using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace YMes.Api.Wip;

public sealed class Wp507VersionTokens(IDataProtectionProvider provider)
{
    private readonly IDataProtector protector = provider.CreateProtector("YMES.WP507.FutureWait.Version.v1");
    private const long LifetimeSeconds = 600;

    public string Issue(string lotNo, string opNo, int waitTime, string xmin) =>
        protector.Protect(JsonSerializer.Serialize(new Payload(lotNo, opNo, waitTime, xmin, DateTimeOffset.UtcNow.ToUnixTimeSeconds())));

    public VersionInfo Read(string? token, string lotNo, string opNo, int waitTime)
    {
        if (string.IsNullOrEmpty(token) || token.Length > 2048) throw Bad();
        Payload? payload;
        try { payload = JsonSerializer.Deserialize<Payload>(protector.Unprotect(token)); }
        catch (Exception ex) when (ex is CryptographicException or FormatException or JsonException or ArgumentException)
        { throw Bad(); }
        if (payload is null || !StringComparer.Ordinal.Equals(payload.LotNo, lotNo) ||
            !StringComparer.Ordinal.Equals(payload.OpNo, opNo) || payload.WaitTime != waitTime ||
            !uint.TryParse(payload.Xmin, NumberStyles.None, CultureInfo.InvariantCulture, out var xid) || xid == 0 ||
            payload.Xmin != xid.ToString(CultureInfo.InvariantCulture)) throw Bad();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (payload.IssuedAt > now + 60) throw Bad();
        return new(payload.Xmin, now - payload.IssuedAt > LifetimeSeconds);
    }

    private static Wp507FutureWaitRuleException Bad() => new(400, "資料版本不正確，請重新查詢。");
    public sealed record VersionInfo(string Xmin, bool Expired);
    private sealed record Payload(string LotNo, string OpNo, int WaitTime, string Xmin, long IssuedAt);
}

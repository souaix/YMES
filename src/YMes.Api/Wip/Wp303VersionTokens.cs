using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace YMes.Api.Wip;

public sealed class Wp303VersionTokens(IDataProtectionProvider provider)
{
    // Process-local purpose prevents the same token from being replayed into another deployment/database.
    // A restart or a different API replica requires a fresh GET.
    private readonly IDataProtector protector = provider.CreateProtector("YMES.WP303.ConsumeStatus.Version.v1", Guid.NewGuid().ToString("N"));
    private const long LifetimeSeconds = 600;

    public string Issue(string equipmentNo, string consumeNo, string xmin) =>
        protector.Protect(JsonSerializer.Serialize(new Payload(equipmentNo, consumeNo, xmin, DateTimeOffset.UtcNow.ToUnixTimeSeconds())));

    public string Read(string? token, string equipmentNo, string consumeNo)
    {
        if (string.IsNullOrEmpty(token) || token.Length > 2048) throw Bad();
        Payload? p;
        try { p = JsonSerializer.Deserialize<Payload>(protector.Unprotect(token)); }
        catch (Exception e) when (e is CryptographicException or FormatException or JsonException or ArgumentException) { throw Bad(); }
        if (p is null || !StringComparer.Ordinal.Equals(p.EquipmentNo, equipmentNo) || !StringComparer.Ordinal.Equals(p.ConsumeNo, consumeNo)
            || !uint.TryParse(p.Xmin, NumberStyles.None, CultureInfo.InvariantCulture, out var xid) || xid == 0
            || p.Xmin != xid.ToString(CultureInfo.InvariantCulture)) throw Bad();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (p.IssuedAt > now + 60 || now - p.IssuedAt > LifetimeSeconds) throw Bad();
        return p.Xmin;
    }

    private static Wp303EquipmentConsumeStatusRuleException Bad() => new(409, "資料版本無效或已過期，請重新查詢。");
    private sealed record Payload(string EquipmentNo, string ConsumeNo, string Xmin, long IssuedAt);
}

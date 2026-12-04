using YMes.Api.Security;

namespace YMes.Api.Data;

// Test-only in-memory fake. This project has no database driver or connection string.
public sealed class AuthRepository(AuthAccount account)
{
    public AuthAccount Account { get; set; } = account;
    public List<string> Events { get; } = [];
    public bool FailAudit { get; set; }

    public Task<AuthAccount?> FindByUserNoAsync(string userNo, CancellationToken ct)
    { Events.Add("find"); return Task.FromResult<AuthAccount?>(userNo == Account.UserNo ? Account : null); }
    public Task RehashPasswordAsync(string userNo, string hash, CancellationToken ct)
    { Events.Add("rehash"); Account = Account with { PasswordHash = hash }; return Task.CompletedTask; }
    public Task ChangePasswordAsync(string userNo, string hash, CancellationToken ct)
    { Events.Add("change"); Account = Account with { PasswordHash = hash }; return Task.CompletedTask; }
    public Task RecordSuccessfulLoginAsync(string userNo, CancellationToken ct)
    { Events.Add("success"); return Task.CompletedTask; }
    public Task RecordLoginFailureAsync(string userNo, CancellationToken ct)
    { Events.Add("failure"); return Task.CompletedTask; }
    public Task WriteAuditEventAsync(string? userNo, string action, bool succeeded, string environment,
        string? ip, string? userAgent, CancellationToken ct)
    {
        Events.Add(succeeded ? "audit-success" : "audit-failure");
        if (FailAudit) throw new InvalidOperationException("synthetic audit failure");
        return Task.CompletedTask;
    }
}

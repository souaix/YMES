using YMes.Api.Security;

namespace YMes.Api.Data;

// Memory-only test double. Never connects to a database or prints credentials.
public sealed class AuthRepository(AuthAccount account)
{
    public AuthAccount Account { get; private set; } = account;
    public Task<AuthAccount?> FindByUserNoAsync(string userNo, CancellationToken ct) => Task.FromResult<AuthAccount?>(userNo == Account.UserNo ? Account : null);
    public Task RehashPasswordAsync(string userNo, string hash, CancellationToken ct) { Account = Account with { PasswordHash = hash }; return Task.CompletedTask; }
    public Task ChangePasswordAsync(string userNo, string hash, CancellationToken ct) { Account = Account with { PasswordHash = hash }; return Task.CompletedTask; }
    public Task RecordSuccessfulLoginAsync(string userNo, CancellationToken ct) => Task.CompletedTask;
    public Task RecordLoginFailureAsync(string userNo, CancellationToken ct) => Task.CompletedTask;
    public Task WriteAuditEventAsync(string userNo, string action, bool success, string environment, string? ip, string userAgent, CancellationToken ct) => Task.CompletedTask;
}

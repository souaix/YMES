using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ss509Isolated;

// Test-only contracts. No implementation or permission is registered in the real app.
public enum CurrentAccess { Denied, Full }
public sealed record AnnouncementCandidate(string? Caption, string? Content, DateTime? StartDate, DateTime? EndDate, int IssueState);
public sealed record AnnouncementView(string Caption, string? Content, DateTime StartDate, DateTime EndDate);
public sealed record CurrentResult(int Status, IReadOnlyList<AnnouncementView>? Rows = null);
public interface ICurrentPermission { Task<CurrentAccess> AuthorizeFullAsync(string actor, CancellationToken ct); }
public interface ICurrentClock { DateTime Now(); }
// Source must return all eligible authorized rows up to limit, never silently truncate before filtering.
// The calendar/timezone mapping to the original system is intentionally not defined here.
public interface ICurrentSource { Task<IReadOnlyList<AnnouncementCandidate>> ReadAsync(DateTime now, int limit, CancellationToken ct); }

public static class CurrentHandler
{
    public const int Limit = 500;
    public static async Task<CurrentResult> ReadAsync(string? actor, Func<ICurrentPermission?> permissionFactory,
        Func<ICurrentClock?> clockFactory, Func<ICurrentSource?> sourceFactory, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            ct.ThrowIfCancellationRequested();
            var permission = permissionFactory();
            if (permission is null) return new(503);
            if (await permission.AuthorizeFullAsync(actor, ct) != CurrentAccess.Full) return new(403);
            ct.ThrowIfCancellationRequested();
            var clock = clockFactory();
            if (clock is null) return new(503);
            var now = clock.Now(); // once per request; a real provider must define its wall-clock domain.
            if (now.Kind != DateTimeKind.Unspecified) return new(503);
            var source = sourceFactory();
            if (source is null) return new(503);
            var rows = await source.ReadAsync(now, Limit + 1, ct);
            ct.ThrowIfCancellationRequested();
            if (rows.Count > Limit) return new(413);
            if (rows.Any(r => r is null || r.Caption is null || r.IssueState != 2 ||
                r.StartDate is null || r.EndDate is null || r.StartDate.Value.Kind != DateTimeKind.Unspecified ||
                r.EndDate.Value.Kind != DateTimeKind.Unspecified || r.StartDate.Value > now || r.EndDate.Value < now))
                return new(503); // never expose rows violating the provider contract
            return new(200, rows.OrderBy(r => r.StartDate).Select(r =>
                new AnnouncementView(r.Caption!, r.Content, r.StartDate!.Value, r.EndDate!.Value)).ToArray());
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
}

[ApiController]
[Authorize]
[Route("api/system/announcements/current")]
public sealed class CurrentAnnouncementsController(IServiceProvider services) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        var result = await CurrentHandler.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier),
            () => services.GetService<ICurrentPermission>(), () => services.GetService<ICurrentClock>(),
            () => services.GetService<ICurrentSource>(), ct);
        return result.Status == 200 ? Ok(result.Rows) : Problem(statusCode: result.Status, title: "公告目前無法讀取");
    }
}

namespace YMes.Api.SystemSettings.LotProperty;

// Candidate only. A production gate must authorize the actor for the complete
// result scope, not merely decide that the function is visible in a menu.
public interface ILotPropertyReadPermission
{
    Task<bool> CanReadFullScopeAsync(string actor, CancellationToken cancellationToken);
}

// No production source is registered. Implementations must honor the exact-key
// and optional state filters, ascending UTF-8 byte PropertyNo ordering and the requested cap.
public interface ILotPropertyReadSource
{
    Task<IReadOnlyList<LotPropertyRow>> ListAsync(LotPropertyQuery query, CancellationToken cancellationToken);
}

public sealed record LotPropertyRow(
    string PropertyNo, string? PropertyName, decimal DataType, decimal TransferType,
    decimal TableType, string? TableName, string? FieldName, string? Description,
    decimal IssueState, decimal? UpdateType, decimal? DataStamp,
    string? Creator, DateTime? CreateDate, string? Reviser, DateTime? ReviseDate);

public sealed record LotPropertyQuery(string? PropertyNo, int? IssueState, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}

public sealed record LotPropertyResult(int Status, IReadOnlyList<LotPropertyRow>? Rows = null);

public static class LotPropertyReadHandler
{
    public static async Task<LotPropertyResult> ListAsync(string? actor, string? propertyNo, int? issueState,
        int page, int pageSize, ILotPropertyReadPermission permission, ILotPropertyReadSource source,
        CancellationToken cancellationToken = default)
    {
        if (!ValidActor(actor)) return new(401);
        try
        {
            if (!await permission.CanReadFullScopeAsync(actor!, cancellationToken)) return new(403);
            if ((propertyNo is not null && !ValidKey(propertyNo)) ||
                (issueState is not null && issueState is not (-1 or 0 or 1 or 2)) ||
                page is < 1 or > 10000 || pageSize is < 1 or > 100) return new(400);

            var query = new LotPropertyQuery(propertyNo, issueState, page, pageSize);
            var rows = await source.ListAsync(query, cancellationToken);
            // Do not trust a misconfigured source to widen the response or silently
            // substitute a case-folded identity for an exact-key query.
            if (rows is null || rows.Count > pageSize || rows.Any(row => row is null ||
                !ValidKey(row.PropertyNo) ||
                (propertyNo is not null && !string.Equals(row.PropertyNo, propertyNo, StringComparison.Ordinal)) ||
                (issueState is not null && row.IssueState != issueState))) return new(503);
            for (var i = 1; i < rows.Count; i++)
            {
                var previous = System.Text.Encoding.UTF8.GetBytes(rows[i - 1].PropertyNo);
                var current = System.Text.Encoding.UTF8.GetBytes(rows[i].PropertyNo);
                if (previous.AsSpan().SequenceCompareTo(current) >= 0) return new(503);
            }
            return new(200, rows);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }

    public static bool ValidActor(string? value) => ValidText(value, 128);
    private static bool ValidKey(string? value) => ValidText(value, 20);
    private static bool ValidText(string? value, int maxScalars)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\0')) return false;
        var count = 0;
        for (var i = 0; i < value.Length; i++)
        {
            if (++count > maxScalars) return false;
            if (char.IsHighSurrogate(value[i])) { if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false; }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}

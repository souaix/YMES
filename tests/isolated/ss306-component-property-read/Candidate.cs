using Npgsql;
using NpgsqlTypes;

namespace Ss306ComponentPropertyRead;

// Isolated candidate, not registered with the application or connected to a database.
public sealed record PropertyRow(string PropertyNo, string? PropertyName, decimal DataType,
    decimal TransferType, decimal TableType, string? TableName, string? FieldName,
    string? Description, decimal IssueState, decimal? UpdateType, decimal? DataStamp,
    string? Creator, DateTime? CreateDate, string? Reviser, DateTime? ReviseDate);
public sealed record PropertyQuery(string Search, int IssueState, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record CandidateResponse(int Status, IReadOnlyList<PropertyRow>? Rows = null);

// These are fakes until identity, function entitlement and data scope are established.
public interface IPropertyPermission
{
    Task<bool> CanReadAsync(string actor, CancellationToken cancellationToken);
}
public interface IPropertySource
{
    Task<IReadOnlyList<PropertyRow>> ReadAsync(PropertyQuery query, CancellationToken cancellationToken);
}
public static class CandidateHandler
{
    public static async Task<CandidateResponse> ReadAsync(string? actor, string? search, int issueState,
        int page, int pageSize, IPropertyPermission permission, IPropertySource source,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, cancellationToken)) return new(403);
            if (issueState is not (-1 or 0 or 1 or 2) || page < 1 || page > 100000 ||
                pageSize < 1 || pageSize > 100 || (search?.Length ?? 0) > 20 ||
                (search?.Contains('\0') ?? false) || (search is not null && !IsWellFormedUtf16(search))) return new(400);
            var query = new PropertyQuery(search ?? "", issueState, page, pageSize);
            return new(200, await source.ReadAsync(query, cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }

    private static bool IsWellFormedUtf16(string value)
    {
        for (var i = 0; i < value.Length; i++)
        {
            if (char.IsHighSurrogate(value[i]))
            {
                if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false;
            }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}
public static class PropertyCommand
{
    // Literal substring, not LIKE: %, _ and backslash are not patterns.
    // Server collation and upper() Unicode behavior require PostgreSQL testing.
    public static NpgsqlCommand Create(PropertyQuery query)
    {
        var command = new NpgsqlCommand("""
            SELECT propertyno, propertyname, datatype, transfertype, tabletype,
                   tablename, fieldname, description, issuestate, updatetype,
                   datastamp, creator, createdate, reviser, revisedate
            FROM "YMES".tblsyscomponentproperty
            WHERE issuestate = @state
              AND (position(upper(@search) in upper(propertyno)) > 0 OR @search = '')
            ORDER BY propertyno COLLATE "C"
            LIMIT @limit OFFSET @offset
            """);
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("search", NpgsqlDbType.Varchar, query.Search);
        command.Parameters.AddWithValue("state", NpgsqlDbType.Numeric, (decimal)query.IssueState);
        command.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, query.PageSize);
        command.Parameters.AddWithValue("offset", NpgsqlDbType.Integer, query.Offset);
        return command;
    }
}

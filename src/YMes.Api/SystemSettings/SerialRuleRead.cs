using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.SystemSettings;

// Gate and factory are not registered by default; future authorization must cover the complete result scope.
public sealed record RuleHeader(string SerialType, decimal Enable, string Creator, DateTime CreateDate,
    string? Reviser, DateTime? ReviseDate, string? Description, string SerialTypeNo, decimal? DataStamp);
public sealed record RuleDetail(string SerialType, decimal ItemNo, string SourceType, decimal SerialLength,
    decimal SearchStart, decimal? DecimalType, string? UserDefine, decimal? SerialCodeFlag,
    string? Description, string SerialTypeNo, decimal? GetData, string? FunctionName, decimal? PadLeft);
public sealed record ListQuery(string SerialType, int Page, int PageSize)
{
    public int Offset => checked((Page - 1) * PageSize);
}
public sealed record RuleResult(RuleHeader Header, IReadOnlyList<RuleDetail> Details);
public sealed record ListResponse(int Status, IReadOnlyList<RuleHeader>? Rows = null);
public sealed record DetailResponse(int Status, RuleResult? Rule = null);
public interface IRulePermission { Task<bool> CanReadAsync(string actor, CancellationToken cancellationToken); }
// Any future PostgreSQL implementation MUST open one read-only REPEATABLE READ transaction
// and execute both header and detail operations within it. Fake below does not prove that.
public interface IRuleReadSnapshot : IAsyncDisposable
{
    Task<IReadOnlyList<RuleHeader>> ListAsync(ListQuery query, CancellationToken cancellationToken);
    Task<RuleHeader?> HeaderAsync(string serialType, string serialTypeNo, CancellationToken cancellationToken);
    Task<IReadOnlyList<RuleDetail>> DetailsAsync(string serialType, string serialTypeNo, int take, CancellationToken cancellationToken);
}
public interface IRuleSnapshotFactory { Task<IRuleReadSnapshot> OpenAsync(CancellationToken cancellationToken); }
public static class CandidateHandler
{
    public const int MaximumDetails = 200;
    public static async Task<ListResponse> ListAsync(string? actor, string? serialType, int page, int pageSize,
        IRulePermission permission, IRuleSnapshotFactory factory, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, cancellationToken)) return new(403);
            if (!ValidKey(serialType) || page < 1 || page > 100000 || pageSize < 1 || pageSize > 100) return new(400);
            await using var snapshot = await factory.OpenAsync(cancellationToken);
            return new(200, await snapshot.ListAsync(new ListQuery(serialType!, page, pageSize), cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    public static async Task<DetailResponse> GetAsync(string? actor, string? serialType, string? serialTypeNo,
        IRulePermission permission, IRuleSnapshotFactory factory, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await permission.CanReadAsync(actor, cancellationToken)) return new(403);
            if (!ValidKey(serialType) || !ValidKey(serialTypeNo)) return new(400);
            await using var snapshot = await factory.OpenAsync(cancellationToken);
            var header = await snapshot.HeaderAsync(serialType!, serialTypeNo!, cancellationToken);
            if (header is null) return new(404);
            var details = await snapshot.DetailsAsync(serialType!, serialTypeNo!, MaximumDetails + 1, cancellationToken);
            if (details.Count > MaximumDetails) return new(422); // Explicit refusal, never silently truncate.
            return new(200, new(header, details));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool ValidKey(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 50 || value.Contains('\0')) return false;
        for (var i = 0; i < value.Length; i++)
        {
            if (char.IsHighSurrogate(value[i])) { if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false; }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}
public static class RuleCommands
{
    private const string HeaderColumns = "serialtype, enable, creator, createdate, reviser, revisedate, description, serialtypeno, datastamp";
    public static NpgsqlCommand List(ListQuery query)
    {
        var command = new NpgsqlCommand($"SELECT {HeaderColumns} FROM \"YMES\".tblsysserialrulebasis WHERE serialtype = @type ORDER BY serialtypeno COLLATE \"C\" LIMIT @limit OFFSET @offset");
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("type", NpgsqlDbType.Varchar, query.SerialType);
        command.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, query.PageSize);
        command.Parameters.AddWithValue("offset", NpgsqlDbType.Integer, query.Offset);
        return command;
    }
    public static NpgsqlCommand Header(string type, string no)
    {
        var command = new NpgsqlCommand($"SELECT {HeaderColumns} FROM \"YMES\".tblsysserialrulebasis WHERE serialtype = @type AND serialtypeno = @no");
        BindKeys(command, type, no);
        return command;
    }
    public static NpgsqlCommand Details(string type, string no)
    {
        var command = new NpgsqlCommand("""
            SELECT serialtype, itemno, sourcetype, seriallength, searchstart, decimaltype,
                   userdefine, serialcodeflag, description, serialtypeno, getdata, functionname, padleft
            FROM "YMES".tblsysserialruledetail
            WHERE serialtype = @type AND serialtypeno = @no
            ORDER BY itemno ASC
            LIMIT @limit
            """);
        BindKeys(command, type, no);
        command.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, CandidateHandler.MaximumDetails + 1);
        return command;
    }
    private static void BindKeys(NpgsqlCommand command, string type, string no)
    {
        command.CommandTimeout = 5;
        command.Parameters.AddWithValue("type", NpgsqlDbType.Varchar, type);
        command.Parameters.AddWithValue("no", NpgsqlDbType.Varchar, no);
    }
}

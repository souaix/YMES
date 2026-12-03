using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Qc;

// A grant means the actor may see ALL rows returned by this lookup, not an unspecified row scope.
// No implementation of this gate or its source is registered here.
public enum Qc218LookupAccess { Denied, Full }
public enum Qc218LookupKind { Items, Reasons, Products }
public interface IQc218LookupPermission
{
    Task<Qc218LookupAccess> AuthorizeFullAsync(string actor, Qc218LookupKind kind, CancellationToken ct);
}
public interface IQc218LookupSource
{
    Task<IReadOnlyList<object>> ReadAsync(Qc218LookupKind kind, string search, CancellationToken ct);
}
public sealed record Qc218Item(string QcItemNo, string? QcItemName, decimal? LotIsValid,
    decimal? ComponentCollect, string? PlanNo, decimal? SampleSizeInteger, string? RuleNo,
    string? Creator, DateTime? CreateDate, string? Reviser, DateTime? ReviseDate);
public sealed record Qc218Reason(string ReasonNo, string ReasonName, decimal ReasonType,
    decimal ReasonLevel, string? Description, decimal IssueState);
public sealed record Qc218Product(string ProductNo, string ProductName, decimal IssueState,
    decimal CurrentVersion, string ProductVersion);
public sealed record Qc218LookupResult(int Status, IReadOnlyList<object>? Rows = null);

public static class Qc218LookupHandler
{
    public const int Limit = 500;
    public static async Task<Qc218LookupResult> ReadAsync(string? actor, Qc218LookupKind kind,
        int? issueState, int? currentVersion, string? search, IQc218LookupPermission? gate,
        IQc218LookupSource? source, CancellationToken ct) =>
        await ReadAsync(actor, kind, issueState, currentVersion, search, () => gate, () => source, ct);

    public static async Task<Qc218LookupResult> ReadAsync(string? actor, Qc218LookupKind kind,
        int? issueState, int? currentVersion, string? search, Func<IQc218LookupPermission?> gateFactory,
        Func<IQc218LookupSource?> sourceFactory, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            ct.ThrowIfCancellationRequested();
            var gate = gateFactory();
            if (gate is null) return new(503);
            if (await gate.AuthorizeFullAsync(actor, kind, ct) != Qc218LookupAccess.Full) return new(403);
            if (!Enum.IsDefined(kind) || issueState != 2 ||
                (kind == Qc218LookupKind.Products && currentVersion != 1) ||
                (search?.Length ?? 0) > 200 || !ValidText(search)) return new(400);
            ct.ThrowIfCancellationRequested();
            var source = sourceFactory();
            if (source is null) return new(503);
            var rows = await source.ReadAsync(kind, search ?? "", ct);
            return rows.Count > Limit ? new(413) : new(200, rows);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static bool ValidText(string? text)
    {
        if (text is null) return true;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\0') return false;
            if (char.IsHighSurrogate(text[i])) { if (++i >= text.Length || !char.IsLowSurrogate(text[i])) return false; }
            else if (char.IsLowSurrogate(text[i])) return false;
        }
        return true;
    }
}

public static class Qc218LookupCommand
{
    public static NpgsqlCommand Create(Qc218LookupKind kind, string search)
    {
        var sql = kind switch
        {
            Qc218LookupKind.Items => """
                SELECT qcitemno,qcitemname,lotisvalid,componentcollect,planno,issamplesizeinteger,ruleno,creator,createdate,reviser,revisedate
                FROM "YMES".tblqcitemforattributes
                WHERE issuestate=2 AND position(upper(@search) in upper(qcitemno))>0
                ORDER BY qcitemno COLLATE "C" LIMIT 501
                """,
            Qc218LookupKind.Reasons => """
                SELECT reasonno,reasonname,reasontype,reasonlevel,description,issuestate
                FROM "YMES".tblqcreasonbasis WHERE issuestate=2
                ORDER BY reasonno COLLATE "C" LIMIT 501
                """,
            Qc218LookupKind.Products => """
                SELECT productno,productname,issuestate,curversion,productversion
                FROM "YMES".tblprdproductbasis
                WHERE issuestate=2 AND curversion=1 AND position(upper(@search) in upper(productno))>0
                ORDER BY productno COLLATE "C",productversion COLLATE "C" LIMIT 501
                """,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        var command = new NpgsqlCommand(sql) { CommandTimeout = 5 };
        if (kind != Qc218LookupKind.Reasons) command.Parameters.AddWithValue("search", NpgsqlDbType.Text, search);
        return command;
    }
}

public sealed class PostgresQc218LookupSource(NpgsqlDataSource dataSource) : IQc218LookupSource
{
    public async Task<IReadOnlyList<object>> ReadAsync(Qc218LookupKind kind, string search, CancellationToken ct)
    {
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await using (var guard = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            await guard.ExecuteNonQueryAsync(ct);
        await using var cmd = Qc218LookupCommand.Create(kind, search);
        cmd.Connection = connection; cmd.Transaction = transaction;
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var rows = new List<object>();
        while (await r.ReadAsync(ct))
        {
            string? Text(int i) => r.IsDBNull(i) ? null : r.GetString(i);
            decimal? Number(int i) => r.IsDBNull(i) ? null : r.GetDecimal(i);
            DateTime? Time(int i) => r.IsDBNull(i) ? null : r.GetDateTime(i);
            rows.Add(kind switch
            {
                Qc218LookupKind.Items => new Qc218Item(r.GetString(0), Text(1), Number(2), Number(3), Text(4), Number(5), Text(6), Text(7), Time(8), Text(9), Time(10)),
                Qc218LookupKind.Reasons => new Qc218Reason(r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetDecimal(3), Text(4), r.GetDecimal(5)),
                Qc218LookupKind.Products => new Qc218Product(r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetDecimal(3), r.GetString(4)),
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            });
        }
        return rows;
    }
}

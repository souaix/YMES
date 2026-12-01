using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Reports;

// Candidate only. Not registered or exposed: RT301 FunctionKey/data-scope ACL and
// the business meanings of zero-denominator rate and server-local time remain open.
public sealed class Rt301MoStateCandidateRepository(NpgsqlDataSource dataSource)
{
    private const int MaximumDays = 366;
    private const int MaximumOffset = 10_000;

    private const string OrdersSql = """
        SELECT o.mono,o.moqty,o.mofinishqty,
               round(o.mofinishqty / nullif(o.moqty,0),4)::numeric(28,4),
               o.createdate,o.planfinishdate,o.rono,o.itemno,o.productno,
               p.productname,o.productversion,o.customerno
        FROM "YMES".tbloemobasis o
        JOIN "YMES".tblprdproductbasis p
          ON p.productno=o.productno AND p.productversion=o.productversion
        WHERE o.planfinishdate>=@from AND o.planfinishdate<@to
          AND (@ro IS NULL OR o.rono=@ro) AND (@mo IS NULL OR o.mono=@mo)
          AND (@product IS NULL OR o.productno=@product)
          AND (@customer IS NULL OR o.customerno=@customer)
        ORDER BY o.mono COLLATE "C"
        LIMIT @take OFFSET @skip;
        """;

    private const string LotsSql = """
        SELECT o.mono,s.opno,op.opname,s.lotno,s.curqty,
               extract(epoch FROM (localtimestamp-s.eventtime))/60.0,s.status
        FROM "YMES".tblwiplotstate s
        JOIN "YMES".tblwiplotbasis b ON b.baselotno=s.baselotno
        JOIN "YMES".tbloemobasis o ON o.mono=b.mono
        -- Only expose details for MOs that could appear in the summary. Legacy
        -- detail SQL alone did not have this join; its Form filtered by selection.
        JOIN "YMES".tblprdproductbasis p
          ON p.productno=o.productno AND p.productversion=o.productversion
        LEFT JOIN "YMES".tblopbasis op ON op.opno=s.opno
        WHERE s.status NOT IN (11,99) AND o.mostate<>99
          AND o.planfinishdate>=@from AND o.planfinishdate<@to
          AND (@ro IS NULL OR o.rono=@ro) AND o.mono=@mo
          AND (@product IS NULL OR o.productno=@product)
          AND (@customer IS NULL OR o.customerno=@customer)
        ORDER BY s.lotno COLLATE "C",s.opno COLLATE "C",s.status
        LIMIT @take OFFSET @skip;
        """;

    public async Task<Rt301Page<Rt301Order>> SearchOrdersAsync(Rt301Filter filter, CancellationToken cancellationToken)
    {
        Validate(filter, false);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await SetupAsync(connection, transaction, cancellationToken);
        await using var cmd = Command(OrdersSql, connection, transaction, filter);
        var rows = new List<Rt301Order>();
        await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0), reader.GetDecimal(1), Number(reader,2), Number(reader,3),
                    Date(reader,4), Date(reader,5), reader.GetString(6), reader.GetDecimal(7),
                    reader.GetString(8), reader.GetString(9), Text(reader,10), Text(reader,11)));
        await transaction.CommitAsync(cancellationToken);
        return Page(rows, filter.PageSize);
    }

    public async Task<Rt301Page<Rt301Lot>> SearchLotsAsync(Rt301Filter filter, CancellationToken cancellationToken)
    {
        Validate(filter, true);
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await SetupAsync(connection, transaction, cancellationToken);
        await using var cmd = Command(LotsSql, connection, transaction, filter);
        var rows = new List<Rt301Lot>();
        await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0),reader.GetString(1),Text(reader,2),reader.GetString(3),
                    reader.GetDecimal(4),Number(reader,5),reader.GetDecimal(6)));
        await transaction.CommitAsync(cancellationToken);
        return Page(rows, filter.PageSize);
    }

    private static async Task SetupAsync(NpgsqlConnection c, NpgsqlTransaction t, CancellationToken ct)
    {
        await using var setup = new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout = '5s';",c,t);
        await setup.ExecuteNonQueryAsync(ct);
    }

    private static NpgsqlCommand Command(string sql,NpgsqlConnection c,NpgsqlTransaction t,Rt301Filter f)
    {
        var cmd = new NpgsqlCommand(sql,c,t) { CommandTimeout=6 };
        cmd.Parameters.AddWithValue("from",NpgsqlDbType.Timestamp,f.From);
        cmd.Parameters.AddWithValue("to",NpgsqlDbType.Timestamp,f.ToExclusive);
        AddText(cmd,"ro",f.RoNo); AddText(cmd,"mo",f.MoNo);
        AddText(cmd,"product",f.ProductNo); AddText(cmd,"customer",f.CustomerNo);
        cmd.Parameters.AddWithValue("take",NpgsqlDbType.Integer,f.PageSize+1);
        cmd.Parameters.AddWithValue("skip",NpgsqlDbType.Integer,(f.Page-1)*f.PageSize);
        return cmd;
    }

    private static void Validate(Rt301Filter f,bool requiresMo)
    {
        ArgumentNullException.ThrowIfNull(f);
        if (f.From.Kind!=DateTimeKind.Unspecified || f.ToExclusive.Kind!=DateTimeKind.Unspecified ||
            f.ToExclusive<=f.From || f.ToExclusive-f.From>TimeSpan.FromDays(MaximumDays))
            throw new ArgumentException("Invalid plan-finish date range.");
        if (!ValidKey(f.RoNo,25) || !ValidKey(f.MoNo,50) || !ValidKey(f.ProductNo,50) || !ValidKey(f.CustomerNo,50) || (requiresMo && f.MoNo is null))
            throw new ArgumentException("Invalid filter or missing selected MO.");
        if (f.Page<1 || f.PageSize is <1 or >100 || ((long)f.Page-1)*f.PageSize>MaximumOffset)
            throw new ArgumentException("Invalid page.");
    }
    private static bool ValidKey(string? value,int maxChars) => value is null ||
        (!string.IsNullOrWhiteSpace(value) && !value.Contains('\0') && value.EnumerateRunes().Count()<=maxChars);
    private static void AddText(NpgsqlCommand cmd,string name,string? value) =>
        cmd.Parameters.Add(new NpgsqlParameter(name,NpgsqlDbType.Varchar) { Value=value ?? (object)DBNull.Value });
    private static string? Text(NpgsqlDataReader r,int i) => r.IsDBNull(i)?null:r.GetString(i);
    private static decimal? Number(NpgsqlDataReader r,int i) => r.IsDBNull(i)?null:r.GetDecimal(i);
    private static DateTime? Date(NpgsqlDataReader r,int i) => r.IsDBNull(i)?null:r.GetDateTime(i);
    private static Rt301Page<T> Page<T>(List<T> items,int size)
    {
        var more=items.Count>size;
        if (more) items.RemoveAt(items.Count-1);
        return new(items,more);
    }
}

public sealed record Rt301Filter(DateTime From, DateTime ToExclusive, string? RoNo=null, string? MoNo=null,
    string? ProductNo=null, string? CustomerNo=null, int Page=1, int PageSize=50);
public sealed record Rt301Page<T>(IReadOnlyList<T> Items, bool HasMore);
public sealed record Rt301Order(string MoNo,decimal MoQty,decimal? CompleteQty,decimal? CompleteRate,
    DateTime? CreateDate,DateTime? PlanFinishDate,string RoNo,decimal ItemNo,string ProductNo,
    string ProductName,string? ProductVersion,string? CustomerNo);
public sealed record Rt301Lot(string MoNo,string OpNo,string? OpName,string LotNo,decimal CurQty,decimal? QueueMinutes,decimal Status);

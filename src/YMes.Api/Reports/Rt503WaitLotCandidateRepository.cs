using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Reports;

// Candidate only: no controller, DI registration, ReportMode connection or ACL.
// Customer/PS predicates fail closed pending confirmation of their source aliases.
public sealed class Rt503WaitLotCandidateRepository(NpgsqlDataSource dataSource)
{
    private const int MaximumOffset=10_000;
    private const int MaximumList=100;
    private const string Sql="""
        SELECT b.productno,p.productname,b.productversion,s.lotno,s.opno,s.brno,
               s.status,s.curqty,s.curunitno
        FROM "YMES".tblwiplotstate s
        JOIN "YMES".tblwiplotbasis b ON b.baselotno COLLATE "C"=s.baselotno COLLATE "C"
        LEFT JOIN "YMES".tblopbasis op ON op.opno COLLATE "C"=s.opno COLLATE "C"
        LEFT JOIN "YMES".tblprsprocessbasis pr ON pr.processno COLLATE "C"=s.processno COLLATE "C" AND pr.processversion COLLATE "C"=s.processversion COLLATE "C"
        JOIN "YMES".tblprdproductbasis p ON p.productno COLLATE "C"=b.productno COLLATE "C" AND p.productversion COLLATE "C"=b.productversion COLLATE "C"
        LEFT JOIN "YMES".tblentcustomerbasis customer ON customer.customerno COLLATE "C"=b.customerno COLLATE "C"
        WHERE s.status=2
          AND (@ro IS NULL OR b.rono COLLATE "C" LIKE @ro)
          AND (@mo IS NULL OR b.mono COLLATE "C" LIKE @mo)
          AND (@product IS NULL OR b.productno COLLATE "C" LIKE @product)
          AND (cardinality(@versions)=0 OR b.productversion COLLATE "C"=ANY(@versions))
          AND (cardinality(@lots)=0 OR s.lotno COLLATE "C"=ANY(@lots))
          AND (@op IS NULL OR op.opno COLLATE "C"=@op)
          AND (@org IS NULL OR b.orglotno COLLATE "C" LIKE @org)
        ORDER BY s.lotno COLLATE "C",s.opno COLLATE "C",s.status
        LIMIT @take OFFSET @skip;
        """;

    public async Task<Rt503WaitPage> SearchAsync(Rt503WaitFilter f,CancellationToken cancellationToken)
    {
        Validate(f);
        await using var c=await dataSource.OpenConnectionAsync(cancellationToken);
        await using var t=await c.BeginTransactionAsync(IsolationLevel.RepeatableRead,cancellationToken);
        await using(var setup=new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='5s';",c,t))
            await setup.ExecuteNonQueryAsync(cancellationToken);
        await using var cmd=new NpgsqlCommand(Sql,c,t){CommandTimeout=6};
        Add(cmd,"ro",f.RoPattern);Add(cmd,"mo",f.MoPattern);Add(cmd,"product",f.ProductPattern);
        Add(cmd,"op",f.OpNo);Add(cmd,"org",f.OrgLotPattern);
        cmd.Parameters.AddWithValue("versions",NpgsqlDbType.Array|NpgsqlDbType.Varchar,(f.ProductVersions??[]).ToArray());
        cmd.Parameters.AddWithValue("lots",NpgsqlDbType.Array|NpgsqlDbType.Varchar,(f.LotNos??[]).ToArray());
        cmd.Parameters.AddWithValue("take",NpgsqlDbType.Integer,f.PageSize+1);
        cmd.Parameters.AddWithValue("skip",NpgsqlDbType.Integer,(f.Page-1)*f.PageSize);
        var rows=new List<Rt503WaitRow>();
        await using(var r=await cmd.ExecuteReaderAsync(cancellationToken))
            while(await r.ReadAsync(cancellationToken))
                rows.Add(new(r.GetString(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetString(5),
                    r.GetDecimal(6),r.GetDecimal(7),r.GetString(8)));
        await t.CommitAsync(cancellationToken);
        var more=rows.Count>f.PageSize;if(more)rows.RemoveAt(rows.Count-1);
        return new(rows,more);
    }

    private static void Validate(Rt503WaitFilter f)
    {
        ArgumentNullException.ThrowIfNull(f);
        if(f.PsNo is not null || f.CustomerNo is not null)
            throw new NotSupportedException("PS and customer alias contract must be confirmed before enabling these filters.");
        if(!Pattern(f.RoPattern,25) || !Pattern(f.MoPattern,50) || !Pattern(f.ProductPattern,50) ||
           !Pattern(f.OrgLotPattern,50) || !Key(f.OpNo,20) || !List(f.ProductVersions,5) || !List(f.LotNos,50))
            throw new ArgumentException("Invalid filter.");
        if(f.RoPattern is null && f.MoPattern is null && f.ProductPattern is null && f.OrgLotPattern is null && f.OpNo is null &&
           (f.ProductVersions?.Count??0)==0 && (f.LotNos?.Count??0)==0)
            throw new ArgumentException("At least one supported filter is required.");
        if(f.Page<1 || f.PageSize is <1 or >100 || ((long)f.Page-1)*f.PageSize>MaximumOffset)
            throw new ArgumentException("Invalid page.");
    }
    private static bool Pattern(string? value,int max) => Key(value,max) &&
        (value is null || (!value.Contains('\\') && value.Any(c=>c is not '%' and not '_')));
    private static bool Key(string? value,int max) => value is null ||
        (!string.IsNullOrWhiteSpace(value) && !value.Contains('\0') && value.EnumerateRunes().Count()<=max);
    private static bool List(IReadOnlyList<string>? values,int max) => values is null ||
        (values.Count<=MaximumList && values.All(v=>v is not null && Key(v,max)));
    private static void Add(NpgsqlCommand c,string name,string? value) =>
        c.Parameters.Add(new NpgsqlParameter(name,NpgsqlDbType.Varchar){Value=value??(object)DBNull.Value});
}

public sealed record Rt503WaitFilter(string? RoPattern=null,string? MoPattern=null,string? ProductPattern=null,
    IReadOnlyList<string>? ProductVersions=null,string? CustomerNo=null,IReadOnlyList<string>? LotNos=null,
    string? OpNo=null,string? OrgLotPattern=null,string? PsNo=null,int Page=1,int PageSize=50);
public sealed record Rt503WaitRow(string ProductNo,string ProductName,string ProductVersion,string LotNo,string OpNo,
    string BrNo,decimal Status,decimal CurQty,string CurUnitNo);
public sealed record Rt503WaitPage(IReadOnlyList<Rt503WaitRow> Items,bool HasMore);

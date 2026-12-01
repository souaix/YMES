using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Reports;

// Isolated candidate only: no controller, DI registration or authorization contract.
// These fixed fields are not a claim that a user may view any particular field.
public sealed class Rt303OpLotQuantityCandidateRepository(NpgsqlDataSource dataSource)
{
    private const int MaximumOffset=10_000;
    private const int MaximumDays=366;
    private const string Sql="""
        SELECT b.productno,p.productname,b.mono,s.lotno,s.opno,op.opname,
               op.oporder,s.status,s.curqty,s.curunitno,b.baselotno,b.wipdate
        FROM "YMES".tblwiplotbasis b
        JOIN "YMES".tblwiplotstate s ON s.baselotno COLLATE "C"=b.baselotno
        JOIN "YMES".tblprdproductbasis p ON p.productno COLLATE "C"=b.productno AND p.productversion COLLATE "C"=b.productversion
        JOIN "YMES".tblopbasis op ON op.opno COLLATE "C"=s.opno
        WHERE s.status IN (0,1,2,3,4,31,5)
          AND left(s.psno,char_length(@ps)) COLLATE "C"=@ps
          AND (@op IS NULL OR left(s.opno,char_length(@op)) COLLATE "C"=@op)
          AND (@ro IS NULL OR left(b.rono,char_length(@ro)) COLLATE "C"=@ro)
          AND (@item IS NULL OR b.itemno=@item)
          AND (@mo IS NULL OR left(b.mono,char_length(@mo)) COLLATE "C"=@mo)
          AND (@product IS NULL OR left(b.productno,char_length(@product)) COLLATE "C"=@product)
          AND (@version IS NULL OR left(b.productversion,char_length(@version)) COLLATE "C"=@version)
          AND (@customer IS NULL OR left(b.customerno,char_length(@customer)) COLLATE "C"=@customer)
          AND (@base IS NULL OR left(b.baselotno,char_length(@base)) COLLATE "C"=@base)
          AND (@lot IS NULL OR left(s.lotno,char_length(@lot)) COLLATE "C"=@lot)
          AND (@from IS NULL OR b.wipdate>=@from)
          AND (@to IS NULL OR b.wipdate<=@to)
        ORDER BY op.oporder NULLS LAST,s.opno COLLATE "C",b.mono COLLATE "C",
                 b.baselotno COLLATE "C",s.lotno COLLATE "C",s.status
        LIMIT @take OFFSET @skip;
        """;

    public async Task<Rt303Page> SearchAsync(Rt303Filter f,CancellationToken cancellationToken)
    {
        Validate(f);
        await using var c=await dataSource.OpenConnectionAsync(cancellationToken);
        await using var t=await c.BeginTransactionAsync(IsolationLevel.RepeatableRead,cancellationToken);
        await using (var setup=new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='5s';",c,t))
            await setup.ExecuteNonQueryAsync(cancellationToken);
        await using var cmd=new NpgsqlCommand(Sql,c,t){CommandTimeout=6};
        Add(cmd,"ps",NpgsqlDbType.Varchar,f.PsNo); Add(cmd,"op",NpgsqlDbType.Varchar,f.OpNo);
        Add(cmd,"ro",NpgsqlDbType.Varchar,f.RoNo); Add(cmd,"item",NpgsqlDbType.Numeric,f.ItemNo is { } n?(decimal)n:null);
        Add(cmd,"mo",NpgsqlDbType.Varchar,f.MoNo); Add(cmd,"product",NpgsqlDbType.Varchar,f.ProductNo);
        Add(cmd,"version",NpgsqlDbType.Varchar,f.ProductVersion); Add(cmd,"customer",NpgsqlDbType.Varchar,f.CustomerNo);
        Add(cmd,"base",NpgsqlDbType.Varchar,f.BaseLotNo); Add(cmd,"lot",NpgsqlDbType.Varchar,f.LotNo);
        Add(cmd,"from",NpgsqlDbType.Timestamp,f.From); Add(cmd,"to",NpgsqlDbType.Timestamp,f.ToInclusive);
        cmd.Parameters.AddWithValue("take",NpgsqlDbType.Integer,f.PageSize+1);
        cmd.Parameters.AddWithValue("skip",NpgsqlDbType.Integer,(f.Page-1)*f.PageSize);
        var rows=new List<Rt303Row>();
        await using (var reader=await cmd.ExecuteReaderAsync(cancellationToken))
            while(await reader.ReadAsync(cancellationToken))
                rows.Add(new(reader.GetString(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),reader.GetString(4),
                    reader.GetString(5),reader.IsDBNull(6)?null:reader.GetDecimal(6),reader.GetDecimal(7),reader.GetDecimal(8),
                    reader.GetString(9),reader.GetString(10),reader.IsDBNull(11)?null:reader.GetDateTime(11)));
        await t.CommitAsync(cancellationToken);
        var more=rows.Count>f.PageSize;
        if(more) rows.RemoveAt(rows.Count-1);
        return new(rows,more);
    }

    private static void Validate(Rt303Filter f)
    {
        ArgumentNullException.ThrowIfNull(f);
        if(f.PsNo is null || !Key(f.PsNo,50) || !Key(f.OpNo,20) || !Key(f.RoNo,25) ||
           !Key(f.MoNo,50) || !Key(f.ProductNo,50) || !Key(f.ProductVersion,5) ||
           !Key(f.CustomerNo,50) || !Key(f.BaseLotNo,50) || !Key(f.LotNo,50) ||
           ((f.RoNo is null)!=(f.ItemNo is null)) || f.ItemNo is < -99 or > 99)
            throw new ArgumentException("Invalid filter or missing PS/RO item pair.");
        if(f.From is {Kind:not DateTimeKind.Unspecified} || f.ToInclusive is {Kind:not DateTimeKind.Unspecified} ||
           (f.From is { } start && f.ToInclusive is { } end && (end<start || end-start>TimeSpan.FromDays(MaximumDays))))
            throw new ArgumentException("Invalid WIP date range.");
        if(f.Page<1 || f.PageSize is <1 or >100 || ((long)f.Page-1)*f.PageSize>MaximumOffset)
            throw new ArgumentException("Invalid page.");
    }
    private static bool Key(string? value,int max) => value is null ||
        (!string.IsNullOrWhiteSpace(value) && !value.Contains('\0') && value.EnumerateRunes().Count()<=max);
    private static void Add(NpgsqlCommand c,string name,NpgsqlDbType type,object? value) =>
        c.Parameters.Add(new NpgsqlParameter(name,type){Value=value??DBNull.Value});
}

public sealed record Rt303Filter(string? PsNo,string? OpNo=null,string? RoNo=null,int? ItemNo=null,string? MoNo=null,
    string? ProductNo=null,string? ProductVersion=null,string? CustomerNo=null,string? BaseLotNo=null,string? LotNo=null,
    DateTime? From=null,DateTime? ToInclusive=null,int Page=1,int PageSize=50);
public sealed record Rt303Row(string ProductNo,string ProductName,string MoNo,string LotNo,string OpNo,string OpName,
    decimal? OpOrder,decimal Status,decimal CurQty,string CurUnitNo,string BaseLotNo,DateTime? WipDate);
public sealed record Rt303Page(IReadOnlyList<Rt303Row> Items,bool HasMore);

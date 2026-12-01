using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

// This candidate is explicitly unavailable outside a development host with its
// opt-in flag. Other filters, lookup and all mutations are intentionally absent.
[ApiController]
[Authorize]
[Route("api/wip/immediate-wait-candidate")]
public sealed class Wp502CandidateController(
    NpgsqlDataSource dataSource, IWebHostEnvironment environment,
    IConfiguration configuration, ILogger<Wp502CandidateController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? lotNo, [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50, CancellationToken cancellationToken = default)
    {
        Response.Headers.CacheControl = "no-store";
        if (!environment.IsDevelopment() || !configuration.GetValue<bool>("Wp502:IsolatedReadCandidate"))
            return NotFound();
        if (Request.Query.Any(entry => entry.Value.Count != 1 ||
            !new[] { "lotNo", "page", "pageSize" }.Contains(entry.Key, StringComparer.OrdinalIgnoreCase)))
            return BadRequest(new { message = "此隔離候選目前只支援單一 Lot No；其他查詢與選擇器尚未開放。" });
        if (string.IsNullOrWhiteSpace(lotNo) || lotNo != lotNo.Trim() || lotNo.Length > 50 || lotNo.Contains('|') ||
            page is < 1 or > 10000 || pageSize is < 1 or > 100)
            return BadRequest(new { message = "請輸入單一 Lot No，並確認頁碼和筆數。" });
        var expectedSystemId = configuration["Wp502:QaSystemId"];
        if (string.IsNullOrWhiteSpace(expectedSystemId) || expectedSystemId.Length > 20 ||
            expectedSystemId.Any(ch => ch is < '0' or > '9') || expectedSystemId == "7483802566828922547")
            return NotFound();

        try
        {
            await using var conn = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var tx = await conn.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
            await using (var guard = new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='10s'; SET LOCAL lock_timeout='2s'", conn, tx))
                await guard.ExecuteNonQueryAsync(cancellationToken);
            await using (var identity = new NpgsqlCommand("SELECT current_database(), system_identifier::text FROM pg_control_system()", conn, tx))
            await using (var reader = await identity.ExecuteReaderAsync(cancellationToken))
            {
                if (!await reader.ReadAsync(cancellationToken) || reader.GetString(0) != "ymes_wp502_qa" || reader.GetString(1) != expectedSystemId)
                    return NotFound();
            }
            await using (var marker = new NpgsqlCommand("SELECT count(*) FROM wp502qa.marker WHERE token='wp502-isolated-test-only-v1'", conn, tx))
                if (Convert.ToInt64(await marker.ExecuteScalarAsync(cancellationToken)) != 1) return NotFound();
            await using var cmd = new NpgsqlCommand("""
                SELECT a.lotno,a.status,a.lotserial,a.areano,a.psno,a.processno,a.opno,
                       a.nodeid,a.brno,a.curqty,a.curunitno,a.sysqty,a.sysunitno,a.baselotno,
                       a.lotstamp,c.partialmode,d.partialtype,a.linkname
                FROM "YMES".tblwiplotstate a
                JOIN "YMES".tblwiplotbasis b ON a.baselotno=b.baselotno
                LEFT JOIN "YMES".tblopbasis c ON a.opno=c.opno
                LEFT JOIN "YMES".tblprsprocessbasis d ON a.processno=d.processno AND a.processversion=d.processversion
                JOIN "YMES".tblprdproductbasis e ON b.productno=e.productno AND b.productversion=e.productversion
                LEFT JOIN "YMES".tblentcustomerbasis f ON b.customerno=f.customerno
                WHERE a.lotno COLLATE "C"=@lot COLLATE "C" AND a.status IN (0,1,4) AND a.curqty>0 AND b.lotstate<>0
                  AND NOT (COALESCE(c.partialmode=1,false) AND COALESCE(d.partialtype IN (0,1),false) AND a.status>1)
                  AND NOT (a.status=4 AND COALESCE(a.linkname IN ('WAIT','HOLD'),false))
                ORDER BY a.lotno COLLATE "C",a.opno COLLATE "C",a.status
                LIMIT @take OFFSET @offset
                """, conn, tx);
            cmd.Parameters.Add("lot", NpgsqlDbType.Varchar).Value = lotNo;
            cmd.Parameters.Add("take", NpgsqlDbType.Integer).Value = pageSize + 1;
            cmd.Parameters.Add("offset", NpgsqlDbType.Integer).Value = checked((page - 1) * pageSize);
            var rows = new List<Wp502CandidateRow>();
            await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                    rows.Add(new(reader.GetString(0), reader.GetDecimal(1), reader.GetString(2), reader.GetString(3),
                        reader.GetString(4), reader.GetString(5), reader.GetString(6), reader.GetString(7), reader.GetString(8),
                        reader.GetDecimal(9), reader.GetString(10), reader.GetDecimal(11), reader.GetString(12), reader.GetString(13),
                        reader.GetDecimal(14), reader.IsDBNull(15) ? null : reader.GetDecimal(15),
                        reader.IsDBNull(16) ? null : reader.GetDecimal(16), reader.IsDBNull(17) ? null : reader.GetString(17)));
            }
            var hasMore = rows.Count > pageSize;
            if (hasMore) rows.RemoveAt(rows.Count - 1);
            await tx.CommitAsync(cancellationToken);
            return Ok(new { page, pageSize, hasMore, items = rows });
        }
        catch (NpgsqlException ex)
        {
            logger.LogWarning("WP502 isolated candidate failed ({ErrorType})", ex.GetType().Name);
            return Problem(statusCode: 503, title: "立即等待查詢尚未就緒");
        }
    }
}

public sealed record Wp502CandidateRow(string LotNo, decimal Status, string LotSerial, string AreaNo,
    string PsNo, string ProcessNo, string OpNo, string NodeId, string BrNo, decimal CurQty, string CurUnitNo,
    decimal SysQty, string SysUnitNo, string BaseLotNo, decimal LotStamp, decimal? PartialMode,
    decimal? PartialType, string? LinkName);

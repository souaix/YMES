using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace YMes.Api.Wip;

// Isolated GET-only candidate. Not registered or exposed; no writer entrypoint.
public sealed class Wp305ExactKeyGetCandidate(NpgsqlDataSource dataSource)
{
    private const int MaxCandidateCount = 200;
    private const int MaxQcListDetails = 500;
    private static readonly TimeZoneInfo TaipeiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Taipei");
    public async Task<IReadOnlyList<Wp305Candidate>> GetCandidatesAsync(
        Wp305CandidateQuery query, CancellationToken token)
    {
        var equipmentNo = RequiredKey(query.EquipmentNo, 50, "EquipmentNo");
        var mode = Mode(query.Mode);
        var lotSerial = OptionalKey(query.LotSerial, 55, "LotSerial");
        var logGroupSerial = OptionalKey(query.LogGroupSerial, 55, "LogGroupSerial");
        if (query.CheckIn && (mode != "wait" || lotSerial is null || logGroupSerial is null))
            throw Bad(400, "報工 Check-in 候檢需要 Wait 模式、LotSerial 與 LogGroupSerial。" );
        if (!query.CheckIn && (lotSerial is not null || logGroupSerial is not null))
            throw Bad(400, "獨立點檢不可指定 LotSerial 或 LogGroupSerial。" );

        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await BeginReadOnlyAsync(connection, token);
        await RequireEquipmentAsync(connection, transaction, equipmentNo, token);
        if (query.CheckIn)
            await RequireCheckInContextAsync(connection, transaction, equipmentNo, lotSerial!, logGroupSerial!, token);

        var candidates = await ReadCandidatesAsync(connection, transaction, equipmentNo, mode, query.CheckIn, token);
        await transaction.CommitAsync(token);
        return candidates;
    }

    public async Task<Wp305QcList> GetQcListAsync(
        string qcListNo, Wp305QcListQuery query, CancellationToken token)
    {
        var equipmentNo = RequiredKey(query.EquipmentNo, 50, "EquipmentNo");
        var normalizedQcListNo = RequiredKey(qcListNo, 100, "QCListNo");
        var mode = Mode(query.Mode);
        var taskNo = OptionalKey(query.QcTaskNo, 30, "QCTaskNo");
        var lotSerial = OptionalKey(query.LotSerial, 55, "LotSerial");
        var logGroupSerial = OptionalKey(query.LogGroupSerial, 55, "LogGroupSerial");
        if (query.CheckIn && (mode != "wait" || taskNo is null || lotSerial is null || logGroupSerial is null))
            throw Bad(400, "報工 Check-in 點檢表需要 Wait 模式、候檢任務、LotSerial 與 LogGroupSerial。" );
        if (!query.CheckIn && (lotSerial is not null || logGroupSerial is not null))
            throw Bad(400, "獨立點檢不可指定 LotSerial 或 LogGroupSerial。" );
        if (mode == "recheck" && taskNo is null)
            throw Bad(400, "補驗點檢表必須指定候選 QCTaskNo。" );

        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await BeginReadOnlyAsync(connection, token);
        await RequireEquipmentAsync(connection, transaction, equipmentNo, token);
        if (query.CheckIn)
            await RequireCheckInContextAsync(connection, transaction, equipmentNo, lotSerial!, logGroupSerial!, token);

        if (taskNo is not null)
            await RequireEligibleTaskAsync(connection, transaction, equipmentNo, normalizedQcListNo, taskNo, mode, query.CheckIn, token);
        else
        {
            if (query.CheckIn || mode != "wait")
                throw Bad(400, "只有獨立 Wait QC 可載入非任務型點檢表。" );
            await RequireManualQcListAsync(connection, transaction, equipmentNo, normalizedQcListNo, token);
        }

        var result = await ReadQcListAsync(connection, transaction, normalizedQcListNo, token);
        await transaction.CommitAsync(token);
        return result;
    }

    private async Task<IReadOnlyList<Wp305Candidate>> ReadCandidatesAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string equipmentNo,
        string mode, bool checkIn, CancellationToken token)
    {
        var rows = new List<Wp305Candidate>(MaxCandidateCount + 1);
        var sql = checkIn ? CheckInCandidatesSql : mode == "recheck" ? RecheckCandidatesSql : WaitCandidatesSql;
        await using (var command = new NpgsqlCommand(sql, connection, transaction))
        {
            Text(command, "equipmentNo", equipmentNo);
            if (checkIn)
            {
                var today = TaipeiNow().Date;
                Timestamp(command, "dayStart", today);
                Timestamp(command, "dayEnd", today.AddDays(1));
            }
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxCandidateCount + 1;
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
            {
                rows.Add(new(
                    NullableText(reader, 0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3),
                    reader.GetString(4), NullableDateTime(reader, 5), NullableText(reader, 6),
                    NullableText(reader, 7), NullableInt(reader, 8)));
            }
        }
        if (rows.Count > MaxCandidateCount)
            throw Bad(413, $"候檢清單超過 {MaxCandidateCount} 筆，請先縮小設備範圍或清理逾期任務。" );
        return rows;
    }

    private const string WaitCandidatesSql = """
        WITH candidates AS (
            SELECT NULL::varchar(30) AS qctaskno,e.qclistno COLLATE "C",q.qctype::int AS insptype,
                   'N/A'::varchar(20) COLLATE "C" AS inspstarttime,NULL::timestamp AS planqctime,
                   NULL::varchar(20) AS shiftno,NULL::varchar(50) AS lotno,NULL::int AS status
            FROM "YMES".tbleqpequipmentbasis e
            JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=e.qclistno
            WHERE e.equipmentno COLLATE "C"=@equipmentNo AND e.issuestate=2 AND NULLIF(btrim(e.qclistno),'') IS NOT NULL
            UNION
            SELECT NULL::varchar(30),s.qclistno COLLATE "C",s.insptype::int,s.inspstarttime COLLATE "C",
                   NULL::timestamp,NULL::varchar(20),NULL::varchar(50),NULL::int
            FROM "YMES".tbleqpqclistsetup s
            JOIN "YMES".tbleqpequipmentbasis e ON e.equipmentno COLLATE "C"=s.equipmentno AND e.issuestate=2
            JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=s.qclistno
            WHERE s.equipmentno COLLATE "C"=@equipmentNo
            UNION
            SELECT t.qctaskno COLLATE "C",t.qcno COLLATE "C",t.insptype::int,
                   COALESCE(t.inspstarttime,'N/A') COLLATE "C",t.planqctime,t.shiftno,t.lotno,t.status::int
            FROM "YMES".tblwipeqpqctask t
            JOIN "YMES".tbleqpequipmentbasis e ON e.equipmentno COLLATE "C"=t.equipmentno AND e.issuestate=2
            JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=t.qcno
            WHERE t.equipmentno COLLATE "C"=@equipmentNo AND t.qctaskclass=1 AND t.status=0
        )
        SELECT c.qctaskno,c.qclistno,q.qclistname,c.insptype,c.inspstarttime,c.planqctime,
               c.shiftno,c.lotno,c.status
        FROM candidates c
        JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=c.qclistno
        ORDER BY c.qclistno COLLATE "C",c.insptype,c.inspstarttime COLLATE "C",
                 c.planqctime DESC NULLS LAST,c.qctaskno COLLATE "C" NULLS FIRST
        LIMIT @take;
        """;

    private const string RecheckCandidatesSql = """
        SELECT t.qctaskno,t.qcno,q.qclistname,t.insptype::int,
               COALESCE(t.inspstarttime,'N/A'),t.planqctime,
               t.shiftno,t.lotno,t.status::int
        FROM "YMES".tblwipeqpqctask t
        JOIN "YMES".tbleqpequipmentbasis e ON e.equipmentno COLLATE "C"=t.equipmentno AND e.issuestate=2
        JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=t.qcno
        WHERE t.equipmentno COLLATE "C"=@equipmentNo AND t.qctaskclass=1 AND t.status=2
        ORDER BY t.qcno COLLATE "C",t.insptype,t.inspstarttime COLLATE "C",
                 t.planqctime DESC NULLS LAST,t.qctaskno COLLATE "C"
        LIMIT @take;
        """;

    private const string CheckInCandidatesSql = """
        WITH scheduled AS (
            SELECT t.qctaskno,t.qcno,t.insptype::int AS insptype,
                   COALESCE(t.inspstarttime,'N/A') AS inspstarttime,
                   t.planqctime,t.shiftno,t.lotno,t.status::int AS status,
                   row_number() OVER (
                       PARTITION BY t.qcno COLLATE "C",t.insptype,t.inspstarttime COLLATE "C"
                       ORDER BY t.planqctime DESC NULLS LAST,t.qctaskno COLLATE "C") AS schedule_rank
            FROM "YMES".tblwipeqpqctask t
            JOIN "YMES".tbleqpqclistsetup s
              ON s.equipmentno COLLATE "C"=t.equipmentno AND s.qclistno COLLATE "C"=t.qcno
             AND s.insptype=t.insptype
             AND s.inspstarttime COLLATE "C"=t.inspstarttime
            JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=t.qcno
            JOIN "YMES".tbleqpequipmentbasis e ON e.equipmentno COLLATE "C"=t.equipmentno AND e.issuestate=2
            WHERE t.equipmentno COLLATE "C"=@equipmentNo AND t.qctaskclass=1 AND t.status=0
              AND t.belongdate>=@dayStart AND t.belongdate<@dayEnd
        )
        SELECT s.qctaskno,s.qcno,q.qclistname,s.insptype,s.inspstarttime,s.planqctime,
               s.shiftno,s.lotno,s.status
        FROM scheduled s
        JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=s.qcno
        WHERE s.schedule_rank=1
        ORDER BY s.qcno COLLATE "C",s.insptype,s.inspstarttime COLLATE "C",s.planqctime DESC NULLS LAST
        LIMIT @take;
        """;

    private async Task<Wp305QcList> ReadQcListAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string qcListNo, CancellationToken token)
    {
        string qcListName;
        int qcType;
        int? unValidAction;
        string? description;
        int afterEventQc;
        await using (var command = new NpgsqlCommand("""
            SELECT qclistname,qctype::int,unvalidaction::int,description,aftereventqc::int
            FROM "YMES".tbleqpqclistbasis WHERE qclistno COLLATE "C"=@qcListNo;
            """, connection, transaction))
        {
            Text(command, "qcListNo", qcListNo);
            await using var reader = await command.ExecuteReaderAsync(token);
            if (!await reader.ReadAsync(token)) throw Bad(404, "找不到指定的設備點檢表。" );
            qcListName = reader.GetString(0);
            qcType = reader.GetInt32(1);
            unValidAction = NullableInt(reader, 2);
            description = NullableText(reader, 3);
            afterEventQc = reader.GetInt32(4);
        }

        var details = new List<Wp305QcListDetail>();
        await using (var command = new NpgsqlCommand("""
            SELECT qcorder,qcitem,qctype::int,inputdatacount::int,stdvalue,minivalue,maxivalue,
                   inspectionmethod,inspectionstandards
            FROM "YMES".tbleqpqclistdetail
            WHERE qclistno COLLATE "C"=@qcListNo
            ORDER BY qcorder,qcitem COLLATE "C"
            LIMIT @take;
            """, connection, transaction))
        {
            Text(command, "qcListNo", qcListNo);
            command.Parameters.Add("take", NpgsqlDbType.Integer).Value = MaxQcListDetails + 1;
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
            {
                details.Add(new(reader.GetDecimal(0),reader.GetString(1),reader.GetInt32(2),reader.GetInt32(3),
                    NullableText(reader, 4),NullableText(reader, 5),NullableText(reader, 6),
                    NullableText(reader, 7),NullableText(reader, 8)));
            }
        }
        if (details.Count > MaxQcListDetails)
            throw Bad(413, $"點檢表超過 {MaxQcListDetails} 個檢查項目。" );
        return new(qcListNo,qcListName,qcType,unValidAction,description,afterEventQc,details);
    }

    private async Task RequireEquipmentAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string equipmentNo, CancellationToken token)
    {
        await using var command = new NpgsqlCommand("""
            SELECT 1 FROM "YMES".tbleqpequipmentbasis
            WHERE equipmentno COLLATE "C"=@equipmentNo AND issuestate=2;
            """, connection, transaction);
        Text(command, "equipmentNo", equipmentNo);
        if (await command.ExecuteScalarAsync(token) is null)
            throw Bad(404, "找不到 Issue=2 的有效設備，請重新查詢設備主檔。" );
    }

    private async Task RequireCheckInContextAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string equipmentNo,
        string lotSerial, string logGroupSerial, CancellationToken token)
    {
        await using var command = new NpgsqlCommand("""
            SELECT EXISTS (
                SELECT 1 FROM "YMES".tblwiptemp_equipment
                WHERE equipmentno COLLATE "C"=@equipmentNo AND lotserial COLLATE "C"=@lotSerial AND loggroupserial COLLATE "C"=@logGroupSerial
            );
            """, connection, transaction);
        Text(command, "equipmentNo", equipmentNo);
        Text(command, "lotSerial", lotSerial);
        Text(command, "logGroupSerial", logGroupSerial);
        var exists = (bool)(await command.ExecuteScalarAsync(token) ?? false);
        if (!exists)
            throw Bad(409, "目前設備、LotSerial 與 LogGroupSerial 不符合有效設備上機資料。" );
    }

    private async Task RequireEligibleTaskAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string equipmentNo, string qcListNo,
        string taskNo, string mode, bool checkIn, CancellationToken token)
    {
        var expectedStatus = mode == "recheck" ? 2 : 0;
        TaskSnapshot? task;
        await using (var command = new NpgsqlCommand("""
            SELECT qctaskno,equipmentno,qctaskclass::int,insptype::int,shiftno,lotno,
                   inspstarttime,qcno,status::int,belongdate,planqctime
            FROM "YMES".tblwipeqpqctask WHERE qctaskno COLLATE "C"=@taskNo;
            """, connection, transaction))
        {
            Text(command, "taskNo", taskNo);
            await using var reader = await command.ExecuteReaderAsync(token);
            if (!await reader.ReadAsync(token)) throw Bad(404, "找不到指定的候檢任務。" );
            task = MapTask(reader);
        }
        if (!StringComparer.Ordinal.Equals(task.EquipmentNo,equipmentNo)
            || task.TaskClass!=1 || task.Status!=expectedStatus
            || !StringComparer.Ordinal.Equals(task.QcListNo,qcListNo))
            throw Bad(409,"候檢任務設備、點檢表或狀態已變更，請重新載入候選清單。" );
        if (checkIn)
            await RequireScheduledCheckInTaskAsync(connection,transaction,task,token);
    }

    private async Task RequireScheduledCheckInTaskAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, TaskSnapshot task, CancellationToken token)
    {
        var today=TaipeiNow().Date;
        await using var verify = new NpgsqlCommand("""
            SELECT EXISTS (
                SELECT 1
                FROM "YMES".tblwipeqpqctask t
                JOIN "YMES".tbleqpqclistsetup s
                  ON s.equipmentno COLLATE "C"=t.equipmentno AND s.qclistno COLLATE "C"=t.qcno AND s.insptype=t.insptype
                 AND s.inspstarttime COLLATE "C"=t.inspstarttime
                WHERE t.qctaskno COLLATE "C"=@taskNo AND t.qctaskclass=1 AND t.status=0
                  AND t.belongdate>=@dayStart AND t.belongdate<@dayEnd
                  AND NOT EXISTS (
                      SELECT 1
                      FROM "YMES".tblwipeqpqctask newer
                      JOIN "YMES".tbleqpqclistsetup newerSetup
                        ON newerSetup.equipmentno COLLATE "C"=newer.equipmentno AND newerSetup.qclistno COLLATE "C"=newer.qcno
                       AND newerSetup.insptype=newer.insptype
                       AND newerSetup.inspstarttime COLLATE "C"=newer.inspstarttime
                      WHERE newer.equipmentno COLLATE "C"=t.equipmentno AND newer.qcno COLLATE "C"=t.qcno
                        AND newer.insptype=t.insptype AND newer.status=0 AND newer.qctaskclass=1
                        AND newer.belongdate>=@dayStart AND newer.belongdate<@dayEnd
                        AND newer.inspstarttime COLLATE "C"=t.inspstarttime
                        AND (newer.planqctime>t.planqctime
                             OR (newer.planqctime IS NOT DISTINCT FROM t.planqctime
                                 AND newer.qctaskno COLLATE "C"<t.qctaskno COLLATE "C")
                             OR (t.planqctime IS NULL AND newer.planqctime IS NOT NULL))
                  )
            );
            """, connection, transaction);
        Text(verify,"taskNo",task.TaskNo);
        Timestamp(verify,"dayStart",today);
        Timestamp(verify,"dayEnd",today.AddDays(1));
        var exists=(bool)(await verify.ExecuteScalarAsync(token) ?? false);
        if(!exists) throw Bad(409,"此任務不符合當日設備點檢設定或頻率，請重新整理候檢清單。" );
    }

    private async Task RequireManualQcListAsync(
        NpgsqlConnection connection,NpgsqlTransaction transaction,string equipmentNo,string qcListNo,CancellationToken token)
    {
        await using var any = new NpgsqlCommand("""
            SELECT EXISTS (
                SELECT 1 FROM "YMES".tbleqpqclistsetup
                WHERE equipmentno COLLATE "C"=@equipmentNo AND qclistno COLLATE "C"=@qcListNo
                UNION ALL
                SELECT 1 FROM "YMES".tbleqpequipmentbasis e
                JOIN "YMES".tbleqpqclistbasis q ON q.qclistno COLLATE "C"=e.qclistno
                WHERE e.equipmentno COLLATE "C"=@equipmentNo AND e.qclistno COLLATE "C"=@qcListNo
            );
            """,connection,transaction);
        Text(any,"equipmentNo",equipmentNo); Text(any,"qcListNo",qcListNo);
        if(!(bool)(await any.ExecuteScalarAsync(token) ?? false))
            throw Bad(404,"此設備沒有設定該點檢表。" );
    }

    private static async Task<NpgsqlTransaction> BeginReadOnlyAsync(NpgsqlConnection connection,CancellationToken token)
    {
        var transaction=await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead,token);
        await using var command=new NpgsqlCommand("SET TRANSACTION READ ONLY; SET LOCAL statement_timeout='30s';",connection,transaction);
        await command.ExecuteNonQueryAsync(token);
        return transaction;
    }

    private static string Mode(string? value)
    {
        if(StringComparer.OrdinalIgnoreCase.Equals(value,"wait")) return "wait";
        if(StringComparer.OrdinalIgnoreCase.Equals(value,"recheck")) return "recheck";
        throw Bad(400,"Mode 僅接受 wait 或 recheck。" );
    }

    private static void Text(NpgsqlCommand command,string name,string? value)
    {
        command.Parameters.Add(name,NpgsqlDbType.Varchar).Value=(object?)value??DBNull.Value;
    }

    private static void Timestamp(NpgsqlCommand command,string name,DateTime value) =>
        command.Parameters.Add(name,NpgsqlDbType.Timestamp).Value=DateTime.SpecifyKind(value,DateTimeKind.Unspecified);

    private static string? NullableText(NpgsqlDataReader reader,int index)=>reader.IsDBNull(index)?null:reader.GetString(index);
    private static int? NullableInt(NpgsqlDataReader reader,int index)=>reader.IsDBNull(index)?null:reader.GetInt32(index);
    private static DateTime? NullableDateTime(NpgsqlDataReader reader,int index)=>reader.IsDBNull(index)?null:DateTime.SpecifyKind(reader.GetDateTime(index),DateTimeKind.Unspecified);
    private static TaskSnapshot MapTask(NpgsqlDataReader reader)=>new(
        reader.GetString(0),reader.GetString(1),reader.GetInt32(2),reader.GetInt32(3),NullableText(reader,4),
        NullableText(reader,5),NullableText(reader,6),NullableText(reader,7),reader.GetInt32(8),
        DateTime.SpecifyKind(reader.GetDateTime(9),DateTimeKind.Unspecified),NullableDateTime(reader,10));
    private static DateTime TaipeiNow()=>TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow,TaipeiTimeZone).DateTime;
    private static Wp305EquipmentOnlineQcRuleException Bad(int status,string message)=>new(status,message);

    private sealed record TaskSnapshot(string TaskNo,string EquipmentNo,int TaskClass,int InspType,string? ShiftNo,
        string? LotNo,string? InspStartTime,string? QcListNo,int Status,DateTime BelongDate,DateTime? PlanQcTime);
    private static string RequiredKey(string? value, int max, string field) =>
        OptionalKey(value, max, field) ?? throw Bad(400, $"{field} 為必填欄位。");

    private static string? OptionalKey(string? value, int max, string field)
    {
        if (value is null) return null;
        if (string.IsNullOrWhiteSpace(value)) throw Bad(400, $"{field} 不可為空白。");
        try { _ = new UTF8Encoding(false, true).GetByteCount(value); }
        catch (EncoderFallbackException) { throw Bad(400, $"{field} 含無效 Unicode。"); }
        if (value.Contains('\0') || value.Any(char.IsControl) || value.EnumerateRunes().Count() > max)
            throw Bad(400, $"{field} 長度或字元不正確（最多 {max} 字元）。");
        return value;
    }
}

# 十大不良原因查詢（RT705）

## 2026-12-04 MESTEST 指定範圍 metadata 補查

- 以下僅為 MESTEST 可見範圍中各連結標示的查詢項目；未讀業務列，未執行 DDL／DML，本批未取 table DDL。部署版一致性及未列出的結構、行為、交易和授權契約仍待核；歷史缺件敘述記錄當時狀態。
- `TBLQCREASONBASIS`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONBASIS_columns_metadata.json)。
- `TBLWIPLOTLOG_REPORT`：[索引](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLOTLOG_REPORT_indexes_metadata.json)。


## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLRPTREPORTBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTBASIS_metadata.json)、[TBLRPTREPORTPRINCIPLE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTPRINCIPLE_metadata.json)、[TBLRPTTABLECONDITION](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTTABLECONDITION_metadata.json)、[TBLRPTVISIBLEFIELD](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTVISIBLEFIELD_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 功能識別

- Function：`ONLINE REASON TOP TEN`
- ReportId：`ON_REASONTOPTEN`
- DLL／Form：`RT_On_ReasonTopTen.dll`／`frmRPT_On_ReasonTopTen`
- DEV 路徑：`/YMES/RPT/OnlineReasonTopTen`
- 類型：Online Report 唯讀查詢；公司端僅使用 Vue DEV 合成資料。

## WinForms、Service、Core 來源

- Form 與 inline Designer：`D:\iMES\CSiMES\STD\MESWin\RPT\RT_On_ReasonTopTen\frmRPT_On_ReasonTopTen.vb`。同檔含查詢 UI、Designer、lookup 與四種圖表。
- Form `funQuery` 組成 `ReportId=ON_REASONTOPTEN` 與條件 XML，經 `invokeSrv("wsReportEngine.Query", InXml)` 呼叫報表引擎；結果 DataSet 名稱為 `On_ReasonTopTen`。七個 `btnGet*` 以 `wsWIP`／`wsOP` 載入 RO／Item、MO、Product／Version、Customer、BaseLot、Lot 與 OP 合成查找窗的對應主檔資料。
- Service：`D:\iMES\CSiMES\STD\MESws_STD\wsSTD\wsRPT\wsReportEngine.cs` 的 `Query` 讀取伺服器端 Report Basis、Report Principle、TableCondition、VisibleField／ACL，再 dispatch 至 Online Report Core。前端不能傳任意 ReportId、FunctionName、Condition SQL、VisibleField 或資料庫連線。
- Core：`D:\iMES\CSiMES\STD\MESud\udOnlineReport\clsOnlineFunction.cs` 的 `funRPTReasonTopTen`。ReportMode 開啟時以設定的 Report DB 連線及 DB type 執行。

## 畫面、查詢與聚合規則

- 首次載入預設選 Scrap、Start Time；From 預設為兩個月前 00:00，To 為當日 23:59:59，Start Time 的兩個 DateTimePicker 由 radio handler 設為勾選。End Time radio 切換時改勾選並啟用 EndTime 起迄欄，取消 StartTime；兩日期 checkbox 可各自取消。切換日期類別時會重設為該類別的兩端都勾選。
- 查詢條件：RO No＋Item No、MO No、Product No＋Version、Customer No、BaseLotNo、LotNo、OPNo，以及 StartTime／EndTime 的 From／To。主欄位文字變更會自動勾選對應 checkbox，取消 checkbox 會清空欄位；離開輸入框時多數代碼轉大寫，BaseLot／Lot 另 Trim。Form 只有在 RO No／Product No 非空時才一起送出 ItemNo／ProductVersion，沒有做配對驗證；DEV 為避免空值造成無效查詢而加入配對驗證。Core 依 `TBLWIPLOTBASIS`／`TBLWIPLOTLOG_REPORT` 資料字典將字串欄位作等值比對、數值欄位作 `IN`；已核對的動態數值條件字串在 `IN (...)` 後少關閉一層外括號，ItemNo 等數值篩選可能產生無效 SQL。正式 API 應固定欄位、驗證 ItemNo 數字並以參數化 equality 查詢，不照抄此 SQL。時間欄位只從 LotLog_Report 日期欄建立含界條件，僅有日期的 To 會補至 23:59:59；WinForms DateTimePicker 顯示秒數，日期時間值則作精確含界比對。`rdoScrap`／`rdoDefect` 至少要選一個，Form 以 `ReasonType=0` 或 `1` 篩選結果；radio 切換後須重新查詢才刷新表格／圖。
- 投入量分母為符合查詢條件的 `TBLWIPLOTLOG_REPORT.InputQty` 合計，與 `TBLWIPLOTBASIS` 以 BaseLotNo 關聯，排除 `OPNo='LOTCREATE'`。不良量分子將 `TBLWIPCONT_ERROR.ErrorQty` 以 `LogGroupSerial` 關聯報工記錄、以 BaseLotNo 關聯批主檔，要求 ErrorNo 非 NULL、彙總 `ErrorNo＋ReasonType`、僅保留正數並依 TotalErrorQty 遞減排序。Legacy 的分子查詢沒有排除 LOTCREATE，也沒有額外 Status 限制。
- Core 0／1（Scrap／Defect）各自取前 9 個 ErrorNo；第 10 項只有在尾項合計大於零時才輸出，ErrorNo=`-999`、ErrorName=`Others`。每一列 TotalInputQty 都是同一查詢分母；ErrorRate 為 ErrorQty／InputQty，零分母時 C# 尾端的重算結果設 0。SQL 對分母為零的資料列在 C# 防護之前先計算 `totalerrorqty / inputqty`，可能先由資料庫拋出除零錯誤。ReasonName 逐筆從 `TBLQCREASONBASIS` 以 ReasonNo 取得，查無時空字串；這是 N+1 查詢。
- 表格顯示排名（內部 Order 欄隱藏）、ReasonNo、ReasonName、Qty、Input Qty、Rate；Rate 顯示百分比至小數二位。初始圖為 Pareto，另可切換直條、圓餅、數量＋比率組合圖；圖型 radio 只重畫已查結果。Pareto bars 為不良數量並顯示累積曲線／值；圓餅顯示各原因百分比。組合圖依方法名／左右軸設定 Qty 與 Rate，但 Infragistics `ColumnData`／`LineData` 的 `IncludeColumn(..., False)` 綁定方向需有原廠 chart runtime 才能實際驗證。
- Core SQL 依 Oracle／非 Oracle 分支選 `NVL`／`ISNULL`，透過字串串接條件和值，未使用 bind parameters；SQL 排序只有數量，數量相同時沒有穩定 tie-breaker。DEV 為可重現顯示而用 ErrorNo 作次排序，此 tie-breaker 不代表 Legacy 規則。

## DEV 實作

`web/src/components/RptOnlineReasonTopTen.vue` 僅在 DEV 預覽開啟時載入 `RptOnlineReasonTopTenDevPreview.vue`。畫面實作七種 checkbox 篩選、RO／Item 與 Product／Version 配對、合成主檔 lookup、Start／End Time 模式及可取消的日期端點；查詢以合成報工／原因事件計算投入總量及 Scrap／Defect 各自 Top 9＋Others，並顯示原因表與 Pareto／直條／圓餅／數量＋比率圖。radio 切換圖型不重跑查詢。資料均為程式內固定合成資料，不呼叫 Oracle、ReportEngine、YMES API 或 PostgreSQL。

`TBLWIPLOTBASIS`、`TBLWIPLOTLOG_REPORT`、`TBLWIPCONT_ERROR`、`TBLQCREASONBASIS` 的 source DDL／CREATE-only 均可在 repo 的 WP101／WP201／WP603／QC218 references 找到，無本功能新增直接業務表 DDL 缺件。公司桌機無受保護 Oracle profile，未 live 查 MESTEST；`ON_REASONTOPTEN` Report Basis／VisibleField／Principle／資料 ACL 設定列與 RPT 設定表 DDL 沿 RT101／RT102 共用待辦追蹤，不猜表結構或 ACL。未連 PostgreSQL、未做正式 API／schema、未部署、未 build／test／browser；完成靜態檢閱。

## 家用端唯讀 API／schema handoff

建議登入保護且唯讀的固定 endpoint：`POST /api/reports/online-reason-top-ten/query`。Request 僅接受 allowlist：`reasonType`（0 Scrap／1 Defect）、`dateField`（start／end）、`dateFrom`、`dateTo`、`roNo`、`itemNo`、`moNo`、`productNo`、`productVersion`、`customerNo`、`baseLotNo`、`lotNo`、`opNo`。RO 與 Item、Product 與 Version 應作明確配對驗證；日期界限採參數化比較並限定合理跨度。API 的欄位來源／報表權限由已核准的 server config 決定，不接受任意欄名、ReportId、FunctionName、ReportScript、XML、SQL、Condition、VisibleField 或連線資訊。

Response 建議包含 `reasonType`、`inputTotalQty`、`rows[]`（`order`、`reasonNo`、`reasonName`、`totalErrorQty`、`totalInputQty`、`errorRate`）及 query time。每個 reasonType 最多 10 列，前 9 原因加上可選 Others；每筆 denominator 使用相同投入總量。使用參數化 JOIN／聚合；一次 JOIN 取得 ReasonName，避免 N+1；用 `NULLIF` 或 `CASE` 防除零；資料庫回傳兩類或服務端篩選一類均可，但需保持同樣排序、分類、others 和分母定義。建議固定 ErrorNo 做穩定 tie-breaker，需記為 YMES 穩定化行為。

家用端先唯讀確認 YMES catalog 及 app SELECT 權限：`tblwiplotbasis`、`tblwiplotlog_report`、`tblwipcont_error`、`tblqcreasonbasis`。既有 Oracle MESTEST DDL／PostgreSQL CREATE-only refs：

- LotBasis：`database/reference/mestest_wip_wp101_source_ddl.sql`、`mestest_wip_wp101_create.sql`。
- LotLog_Report：`database/reference/mestest_wip_wp201_dependency_source_ddl.sql`、`mestest_wip_wp201_create.sql`。
- Cont_Error：`database/reference/mestest_wip_wp603_source_ddl.sql`、`mestest_wip_wp603_create.sql`。Oracle metadata 註明該表沒有 primary key；關聯依 LogGroupSerial，不以 LotSerial 假設一對一。
- QCReasonBasis：`database/reference/mestest_qc218_tblqcreasonbasis_source_ddl.sql`／`mestest_qc_reason_basis_source_ddl.sql`、`mestest_qc_reason_basis_create.sql`。
- RPT Report Basis／Principle／TableCondition／VisibleField／ACL 的 DDL 和實際 `ON_REASONTOPTEN` 設定列，尚無 repo evidence，沿 RT101／RT102 共用追蹤。

本模組沒有額外 table CREATE。正式實作完成後以去識別資料確認篩選、日期含界、ReasonType 分類、前九與 Others、空投入／零不良及穩定排序；家用端才負責 PostgreSQL API／schema。公司端不連 PostgreSQL，不實作或驗收該 API。


## 家用端 PostgreSQL 只讀盤點（2026-12-02）

- 家用端以桌面 PPK／SSH 連到正式 PostgreSQL 14.24 的 `ymes`，以 database、system identifier `7483802566828922547` 守衛及 `BEGIN READ ONLY` 核對 catalog；未讀取業務資料、未更改資料庫。
- `YMES.tblwiplotbasis`／`tblwiplotlog_report`／`tblwipcont_error`／`tblqcreasonbasis` 均為 postgres 擁有的實體表，分別有 38／49／11／12 欄，`ymes_app` 都具有表級 SELECT（可選欄數分別 38／49／11／12）。四表的 WP101／WP201／WP603／QC218 Oracle source DDL 與 PostgreSQL CREATE-only refs 均存在，不重建或向公司重索已交 DDL。
- `tblwiplotbasis.baselotno` 為 PK，`tblqcreasonbasis.reasonno` 為 PK；`tblwiplotlog_report` 與 `tblwipcont_error` 沒有 PK。Error 有 `(loggroupserial,errorno)` 索引；Report 有 `(loggroupserial,endtime)` 索引但日期不是前導鍵。Report 的 BaseLotNo、LogGroupSerial、OPNo、StartTime、EndTime、InputQty 為 nullable；Error 的 LogGroupSerial、ErrorNo、ErrorQty 為 nullable，ReasonType 為 non-null numeric(1,0)，default 0。查詢前需核對 NULL／一對多與重複報工如何影響分子分母，並在代表性資料量評估時間查詢成本；這次沒有讀資料列或做 EXPLAIN ANALYZE。
- `tblrptreportbasis`／`tblrptreportprinciple`／`tblrpttablecondition`／`tblrptvisiblefield` 於 catalog 所查 schema 沒有同名資料表或 view，沿 RT101／RT102 公司待辦追蹤，不猜建；`ON_REASONTOPTEN` 的 ReportMode 同步、報表設定、功能及資料範圍 ACL 尚未核實。未新增 grant、API 或部署。


## 2026-12-02 家用隔離預覽修正與驗證

- 用真實 wrapper／DEV 元件、loopback 5222 合成資料於 app-browser 操作；fetch／XHR 封鎖，沒有正式 API／DB 連線。原版查 Scrap 269／9 項，切 Defect／End 未重查時，舊結果標題仍 Scrap，卻將圖 aria 誤標 Defect、日期誤標 End；單填 Item 並啟用 RO 條件仍可查，未達 DEV 文件的配對要求。
- 候選於成功查詢時保存日期類型與起迄；結果標題、圖 aria、空結果分類均依上次成功查詢，不受尚未執行的輸入更動影響。RO／Item 任一單填拒查且 Item 僅接受數字。這是 YMES DEV 的明確驗證規則，Legacy Form 只在 RO 不空時一起送 Item，沒有此配對驗證。
- app-browser 複驗 Scrap 結果後切 Defect／End 未重查時，圖、標題與日期仍為 Scrap／Start；Item 單填及 RO 單填顯示配對提示、非數字 Item 顯示限制；停用 RO 後重查顯示 Defect／End 197。四種圖形切換已操作；僅上述合成案例，不代表正式 API／實際資料或所有操作完成。wrapper／DEV 元件目標 vue-tsc 通過。
- wrapper SHA-256 `6aafdf1aba7514b372b3b943a521ef01068e256bf613923fa1058fc7b7855d4b`；DEV SHA-256 `4c0894811fa91d57d7cb04b02d9ac578630275f1b681891a96cb1f9050fa586d`。尚未部署；隔離 5222 服務已停止並確認無 listener，最終版獨立靜態複審通過（僅涵蓋查詢快照、配對驗證及相關互動）。

- 補充 Product／Version：隔離 app-browser 先重現 Version 單填未被套用，Product 單填既有提示；依家用 API handoff 明確要求兩欄成對，DEV 已使 Version 輸入啟用條件並雙向驗證。最終版 browser 驗兩種單填均提示須成對，lookup 選 PRD-SIC-04/A 查得投入 2532、原因 135。Legacy Form 只在 ProductNo 非空時才送 Version、沒有配對驗證；此為 YMES DEV／API 設計差異。

## 家用端純計算隔離候選（2026-12-02）

- `tests/isolated/rt705-top-reasons` 為獨立 .NET 9 console 與合成測試；僅處理已授權、已篩選、未截斷並按 ErrorNo／ReasonType 聚合的數值，產生前九及可選 Others，未接入正式 API、UI 或資料庫。程式無法核實上游資料與權限。
- 候選 README 明列分子／分母對 LOTCREATE 的不同處理、上游授權與 join、SQL NULL／零分母、來源 `-999` 可能碰撞及 decimal 限制；同量以 ErrorNo Ordinal 固定排序是 YMES 候選穩定化行為，Legacy 未提供 tie-break。需要取得原生資料設定、釐清 NULL／重複 join 後才能評估正式接線。
- 本機合成測試不代表 Oracle／PostgreSQL parity、完整 API 或 app-browser 驗證，不可據此部署。

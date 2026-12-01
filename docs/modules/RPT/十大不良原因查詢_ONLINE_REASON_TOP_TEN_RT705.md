# 十大不良原因查詢（RT705）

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

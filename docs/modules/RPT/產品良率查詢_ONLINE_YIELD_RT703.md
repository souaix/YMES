# RT703 產品良率查詢（ONLINE YIELD）

## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLRPTREPORTBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTBASIS_metadata.json)、[TBLRPTREPORTPRINCIPLE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTPRINCIPLE_metadata.json)、[TBLRPTTABLECONDITION](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTTABLECONDITION_metadata.json)、[TBLRPTVISIBLEFIELD](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTVISIBLEFIELD_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 範圍與來源

- 功能清冊：`ONLINE YIELD`／「產品良率查詢」，`frmRPT_On_Yield`，`RT_On_Yield.dll`，FunctionKey `RT703`。這是 Online Yield 報表引擎功能，與 RT402 `PRODUCT YIELD` 是不同 Function、不同 Form/Core。
- Form 與 Designer inline source：`D:\iMES\CSiMES\STD\MESWin\RPT\RT_On_Yield\frmRPT_On_Yield.vb`；專案沒有獨立 Designer 檔。
- Service：`D:\iMES\CSiMES\STD\MESws_STD\wsSTD\wsRPT\wsReportEngine.cs` 的 `Query`，依 `ON_YIELD` Report Basis／原則分派 Online Report。
- Core：`D:\iMES\CSiMES\STD\MESud\udOnlineReport\clsOnlineFunction.cs` 的 `ExecuteFunction`／`funRPTYield`。
- 權限、TableCondition、OP 動態欄由 `kcRPT.clsRPTBasis.GetReportBasis`、`GetReportPrinciple`、`ShowVisibleField`、`ShowTableCondition` 提供。
- 公司端 Vue DEV：`/YMES/RPT/OnlineYield`，由 `RptOnlineYield.vue` 與 `RptOnlineYieldDevPreview.vue` 提供。

## WinForms 條件與互動

- Form Load 預設 PS No checkbox 勾選但欄位空白；查詢要求 PS No 非空，不自動選 PS／查詢。輸入非空會勾選 PS；取消會清除輸入。預設 StartTime 模式，From 為兩個月前 00:00:00、To 為今天 23:59:59；EndTime 欄帶相同日期但取消 checkbox。Radio 切換時選中欄的 From／To 勾選，另一組取消；兩個端點也可再各自取消。
- 可輸入 PSNo、OPNo、RO No＋Item No、MONo、ProductNo＋ProductVersion、CustomerNo、BaseLotNo、LotNo 及 StartTime／EndTime 範圍。RO／Item 必須成對，ItemNo 需數字。Product lookup 帶入唯讀 Version／ProductName；字串欄位離開時轉大寫。
- Lookup Service：`wsPRS.LoadProductionSegment`、`wsOP.LoadOPBasis`、`wsWIP.LoadRODetail`、`wsWIP.LoadMOBasis`、`wsPRD.LoadProduct`、`wsENT.LoadCustomerBasis`、`wsWIP.LoadLotBasis`、`wsWIP.LoadLotState`。
- 查詢先移除舊 `On_Yield`／`On_YieldDetail`，送 `ReportId=ON_YIELD` 和 Conditions 到 `wsReportEngine.Query`；Service／Core 回傳含兩張表的 DataSet。
- 主 Grid 為 ProductNo／ProductName 與動態 OP 良率欄；使用者選取一格百分比後按 Detail，顯示該 ProductNo＋OPNo 的 `Yield By Date` 線圖。非百分比格不開圖。Detail group 預設隱藏，可按 Exit 收起；沒有匯出或寫入操作。

## Service／Core 計算口徑

- `Query` 從 Report Basis 取得 ReportType、ReportLevel、ReportDBType、FunctionName、使用者 Report Principle、VisibleField、TableCondition，再由 `ExecuteFunction` 反射呼叫 Core。`ON_YIELD` 的實際 FunctionName／授權設定列不在 repo。
- `funRPTYield` 從 `TBLWIPLOTBASIS`、`TBLWIPLOTLOG`、`TBLPRDPRODUCTBASIS`、`TBLOPBASIS` 查報工資料；`BaseLotNo` 關聯 lot basis，ProductNo＋ProductVersion 對產品名稱，OPNo 對作業站。
- Core 固定條件為 `TBLWIPLOTLOG.Status=1` 且 `GoodQty IS NOT NULL`。第一張 `On_YieldDetail` 依 ProductNo／ProductName／OPNo／EndTime 日期彙總 GoodQty、ScrapQty、DefectQty；第二張 `On_Yield` 再跨日期按 ProductNo＋OPNo 累加三個數量，形成產品×作業站良率矩陣。
- Core 從系統參數 `YieldContainDefect` 取得模式。值 `0`：分子 `Good−Defect`；其他值（預期 `1`）：分子 `Good`；兩種模式分母都是 `Good+Scrap`。分母非 0 時格式化為百分比 `0.##%`。分母為 0 時，既有 Product row 寫空字串；新建 row 分支寫入單引號字串；VisibleField 預建但沒有該產品報工的 OP 欄預設字串 `0`。
- VisibleField 依 ShowOrder 預建 OP 欄並將查詢限定在欄位清單；沒有設定時 Core 依報工列補出 OP 欄。Report Principle Condition 會附加至查詢。使用者不能以 request 自選 VisibleField 或擴大 OP 欄位權限。
- Detail 線圖從 `On_YieldDetail` 取選取 ProductNo／OPNo 的日資料並按 EndTime 日期排序，再依相同參數算每日良率；圖表分母為 0 時畫 0%。Form `RowFilter` 對 OPNo 字串多拼一個尾端空格，可能導致趨勢明細查不到；DEV 以預期精確 OPNo 篩選，並將原始碼差異記為 Legacy 疑點。
- Conditions 依 schema metadata 在 LotBasis／LotLog／OPBasis 對欄：字串前綴 LIKE、數字 IN，日期 From `>=`、To `<=`（端點含界，日期-only To 延至 23:59:59）。StartTime 條件用來篩選報工列，但趨勢仍按符合列的 EndTime 日期分組。
- Core 依 metadata 將欄名和值、Report Principle Condition 字串拼入 SQL；Web API 必須用固定 allowlist 與參數化查詢，不接受任意欄名、SQL／Condition、ReportScript、ReportId 或 XML。
- `funRPTYield` 支援 ReportMode，且 Core 自行讀 `YieldContainDefect`；`wsReportEngine.Query` Online Report 分支呼叫 `ExecuteFunction` 未傳 `blnReportMode`（採預設 false）。由於 `ON_YIELD` 實際 ReportLevel／ReportDBType 未在本機設定資料中，家用端需核對正式 ReportMode／同步來源。

## DDL／metadata 參照

桌機沒有受保護 Oracle profile，未 live 查 MESTEST，未讀業務資料。直接表的可信 source DDL／CREATE-only refs 已存在，供家用端核對正式 catalog，不能當作 live 結構確認：

- `TBLWIPLOTBASIS`：`database/reference/mestest_wip_wp101_source_ddl.sql`、`mestest_wip_wp101_create.sql`。
- `TBLWIPLOTLOG`：Oracle source DDL 在 `database/reference/mestest_qc409_wip_disposition_dependencies_source_ddl.sql`；CREATE-only 在 `database/reference/mestest_wip_lot_log_create.sql`。欄位含 Status、GoodQty、ScrapQty、DefectQty、BaseLotNo、OPNo、StartTime、EndTime。
- `TBLPRDPRODUCTBASIS`：`database/reference/mestest_prd_product_basis_source_ddl.sql`、`mestest_prd_product_basis_create.sql`。
- `TBLOPBASIS`、`TBLSYSPARAMETER`：`database/reference/mestest_operation_and_system_source_ddl.sql`、`mestest_operation_and_system_create.sql`。
- `ON_YIELD` Report Basis／Principle／VisibleField／TableCondition 的資料列與 RPT 設定表 DDL／metadata 不完整，沿 RT101／RT102 缺件追蹤；未猜 FunctionName、可見 OP 清單或報表權限。

## 家用端 API／schema handoff

公司端不連 YMES PostgreSQL、不建 schema／migration、不實作或驗收正式 API。家用端接手時：

- 唯讀核對正式 catalog、同步來源、owner、`ymes_app` SELECT ACL／必要索引：`TBLWIPLOTBASIS`、`TBLWIPLOTLOG`、`TBLPRDPRODUCTBASIS`、`TBLOPBASIS`、`TBLSYSPARAMETER`。重用 WP101／QC409／PRD Product／Operation/System refs，不重建共用表。
- 核實 `ONLINE YIELD` Function ACL、ReportType／ReportLevel／ReportDBType／FunctionName、ReportMode、TableCondition、VisibleField、跨廠或客戶資料範圍；`YieldContainDefect` 由可信系統設定來源在 server 端讀取，不接受 request 覆寫。
- 建議登入保護、唯讀、參數化 `POST /api/reports/online-yield/query`，固定條件為必填 `psNo`、可選 OP、RO＋Item、MO、Product＋Version、Customer、BaseLot、Lot、`timeField`（StartTime／EndTime）及 from／to。Request 不含通用 ReportId、FunctionName、VisibleField、SQL 或 arbitrary Condition。
- Response 一次回傳 `operationColumns[]`、`rows[]`（產品欄與每 OP 的 Good／Scrap／Defect、effective yield／空值狀態）及 `dailyDetails[]`（ProductNo、OPNo、EndDate、Good、Scrap、Defect、日良率），供使用者點選矩陣格後繪線圖；依伺服器授權欄位輸出 OP，不暴露完整參數表。
- 使用 `Status=1 AND GoodQty IS NOT NULL`。按日彙總、跨日合計後按設定計算兩種良率；保留零分母、負良率（Defect > Good）、ProductNo-only 跨版本與缺資料 OP 欄行為的明確 Web policy。限制日期跨度、detail row count、timeout；若超限回明確錯誤，避免查詢把全表拖回。
- 用去識別合成案例覆蓋參數 0／1、Good／Scrap／Defect 日與跨日加總、GoodQty NULL 排除、Status 排除、零分母、Defect>Good、點選 OP 趨勢、Start／End 日期篩選但以 EndTime 分組、ProductNo 跨 Version 與 VisibleField 授權。公司端未驗收正式 API。

## 待核與差異

- `YieldContainDefect` 實際值由系統參數控制，本桌機沒有 Oracle profile，也未從正式 YMES／公司服務讀取；DEV 將 0／1 做成只限預覽的合成參數選項，API 必須以 server 設定計算。
- 線圖 Form RowFilter 對 OPNo 多一個空白字元，可能造成 no-match；DEV 選擇遵照使用者可見意圖以精確 OPNo 篩選。Form Grid 將除 ProductNo 外的欄位一律設成寬 70、靠右，DEV 保留較易讀的 ProductName 欄位寬度。
- ProductName 依 ProductNo＋ProductVersion join，但 Core 的 summary identity 只有 ProductNo，同產品跨 Version 會合併並保留先遇到的名稱。另零分母 summary 對新舊 Product row 的寫值不同，實際行為已列供家用端決定相容策略。
- 本次為來源靜態核對、DEV 合成資料及 handoff 靜態檢閱；未連 Oracle／PostgreSQL、未做正式 API／schema、未部署、未執行 build／test／browser。

## 2026-12-02 家用端 PostgreSQL 唯讀盤點

- 以家用端 PPK／SSH、`BEGIN READ ONLY` 僅查 PostgreSQL catalog，核實目標 `ymes` 為 PG 14.24／system ID `7483802566828922547`，未讀業務列或 `YieldContainDefect` 設定值，也未更動遠端。
- `YMES.tblwiplotbasis`（38 欄）、`tblwiplotlog`（21 欄）、`tblprdproductbasis`（84 欄）、`tblopbasis`（26 欄）、`tblsysparameter`（25 欄）均存在、owner `postgres`，`ymes_app` 均有表級 SELECT；既有 WP101／QC409／PRD／Operation source DDL 已交，不重建共用表。
- LotLog 主鍵 `lotserial`，另有 `loggroupserial`、`lotno` 索引；`baselotno`、`starttime`、`endtime` 無前導索引，需評估查詢計畫。`goodqty`、`scrapqty`、`defectqty` 均為 nullable `numeric(12,4)`，時間及 `status` 可空。Product 主鍵 `(productno,productversion)`；跨版本按 ProductNo 合併與名稱口徑仍需確認。
- `tblrptreportbasis`、`tblrptreportprinciple`、`tblrptvisiblefield`、`tblrpttablecondition` 全 schema 無同名 relation；依 RT101／RT102 公司待辦取得可信來源，不猜建。ReportMode 同步、功能／資料 ACL、參數值與日期／NULL／聚合語意未核實；未註冊或部署 RT703 API。


## 家用隔離預覽驗證（2026-12-02）

- 使用真實 `RptOnlineYield.vue` wrapper／DEV 元件，loopback 5218 合成資料、fetch／XHR 擋除 API；未連正式資料庫、未部署。wrapper 和 DEV 元件目標 `vue-tsc --noEmit` 通過。
- app-browser 驗空 PS 必填；PS-SIC、合成參數 `YieldContainDefect=0` 查 38 筆／2 產品，PRD-SIC-04 的 OP110 為 97.34%，選取後可開每日趨勢。切換參數 1 清除舊結果，重查同格為 98.55%。取消 PS 套用會清空欄位並拒查；單填 RO 顯示須填 Item。
- 本次只驗上述互動與合成數值，不代表正式 API／實際資料或全部操作已驗收。測試服務已停止，5218 無 listener。wrapper SHA-256 `b6b1d74264f32c21cbb4a175ac499b639c4670d8ad0ed511dd87028a492fc4ca`；DEV SHA-256 `4051e77f6d8144498d9cd772382cf75847e90bcc61b3a3a6e92b767e844544f1`。

## 純公式隔離候選（2026-12-02）

- 已在 `tests/isolated/rt703-yield` 保存獨立 decimal 候選：呼叫端先完成授權、篩選及非 NULL 數量彙總；模式 0 為 `(Good-Defect)/(Good+Scrap)`、模式 1 為 `Good/(Good+Scrap)`，跨日先加總再計算。15 項合成測試及獨立靜態複審通過；未接 API、資料庫或部署。
- 零分母回 null 與拒絕未知模式僅為候選設計；Legacy 未知模式走 Good，正式行為需確認。nullable 數量的 SQL SUM、跨日合併、權限、零分母顯示與格式化尚未核實，不能視為正式報表完成。

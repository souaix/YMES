# RT706 描述語言報表查詢（SCRIPT REPORT）

## 2026-12-04 路由參數切換整合候選

本機候選讓 App 同步網址查詢字串，並以查詢字串作 RT706 共用元件識別，避免同一路徑切換報表時沿用舊結果。app-browser 真 App 合成站驗證 RT902 查詢四筆後切 RT903：報表正確且結果清空，瀏覽器歷史後退／前進正確；WIP input 查詢投入圖後切 yield 清空並可重查良率圖；Lot Target 正確且結果清空，RT707 空條件入口仍可開啟。這些均使用 DEV 合成資料，沒有連正式報表 API 或資料庫。

App、RT706 wrapper／DEV 與 RT707 DEV 的 Vue 編譯器 parse/script/template 檢查通過，非完整專案型別檢查；完整 App 型檢因記憶體負載主動中止，Vite production build 在 768 MB heap 限額下 OOM，均未完成。候選尚未部署，正式報表 API、授權及完整 build 待驗。


## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLRPTMESCHARTSETTING](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTMESCHARTSETTING_metadata.json)、[TBLRPTREPORTBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTBASIS_metadata.json)、[TBLRPTREPORTPRINCIPLE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTPRINCIPLE_metadata.json)、[TBLRPTREPORTQUERYLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTQUERYLOG_metadata.json)、[TBLRPTSCRIPTCONDITION](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTSCRIPTCONDITION_metadata.json)、[TBLRPTTABLECONDITION](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTTABLECONDITION_metadata.json)、[TBLRPTVISIBLEFIELD](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTVISIBLEFIELD_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 2026-12-02 家用端正式 catalog 唯讀核對

以桌面 PPK／SSH 對正式 PostgreSQL `ymes` 執行 `BEGIN READ ONLY`，核對目標 system ID `7483802566828922547`。以下七個 relation 在所有 schema 的 `pg_class` 均無同名結果：`TBLRPTREPORTBASIS`、`TBLRPTSCRIPTCONDITION`、`TBLRPTREPORTPRINCIPLE`、`TBLRPTVISIBLEFIELD`、`TBLRPTTABLECONDITION`、`TBLRPTMESCHARTSETTING`、`TBLRPTREPORTQUERYLOG`。因表不存在，owner、`ymes_app` SELECT、欄位與索引均無從核對，不能推論表為空或已有權限；也未看到同名 relation 的索引。沒有讀取業務列、執行 DDL／DML 或調整遠端權限。

本工作樹 `database/reference` 與 `database/migrations` 未找到七表可核實的同版 Oracle DDL／metadata 或既有 migration。請公司端提供原生 DDL、欄位長度語意／nullable／default、PK／unique／FK／index／trigger 與來源註記；另提供去識別已核准報表設定、查詢欄位與條件、Function／資料 ACL、DataSource／Chart 及 ReportMode 同步契約。真實報表及其動態業務來源須逐個審核，不能由 DEV 合成資料推測。

## 範圍

此功能依 `SCRIPT REPORT`／`frmRPT_Script`／`RT_Script.dll`，以報表設定載入動態條件，執行使用者可見的報表並顯示結果表與設定圖表。RT707「訂閱管理」是獨立功能；訂閱入口將目前報表、條件與圖表可用狀態交給 RT707 DEV 新增表單，僅模擬、不建立正式訂閱或寄信。

公司端交付為 Vue DEV 合成資料與互動；不連 YMES PostgreSQL，不實作正式 API/schema。桌機目前沒有可用的 Oracle 受保護 profile，因此沒有連 MESTEST；未從文件猜測 Oracle／PostgreSQL DDL。

## 來源核對

- WinForms 與 inline Designer：`D:\iMES\CSiMES\STD\MESWin\RPT\RT_Script\frmRPT_Script.vb`。
- Service：`D:\iMES\CSiMES\STD\MESws_STD\wsSTD\wsRPT\wsReportEngine.cs`，主要為 `Query_ReturnDataSet`、`LoadScriptConditionData` 及報表查詢紀錄處理。
- Core：`D:\iMES\CSiMES\STD\MESkc\kcRPT\clsReportServer.cs` 的 `Query_Script`／`LoadScriptConditionData`，以及 `clsRPTBasis.cs` 的 `GetReportBasis`、`ShowScriptCondition`、圖表設定讀取。
- Vue：`web/src/components/RptScriptReport.vue`、`RptScriptReportDevPreview.vue`；App route 為 `/YMES/RPT/ScriptReport`。

## WinForms 行為

1. Form 載入 `ReportType=2` 的 Report Basis。若帶入 `TargetID`／`ReportId`，找到設定時鎖定該報表並隱藏選擇按鈕；找不到則重新載入報表清單，允許使用者挑選。帶 `TargetID` 時隱藏訂閱入口。
2. 報表 ID、名稱與 Script 顯示唯讀。選報表後由 `LoadScriptCondition` 載入 `TBLRPTScriptCondition`，依 `ItemNo` 排序，條件欄位包含 `CondField`、`CondDesc`、`CondDataType`、`CondOperand`、`DefaultValue`、`CondHint`、`DataSource`、`CheckNecessary` 及 `InsertName`。
3. 條件表另加 `CheckFlag` 與 lookup 按鈕欄。可選條件預設未勾；必要條件固定勾選且不可編輯。文字值輸入後自動勾選，清空後取消勾選。允許運算子為 `=`、`<>`、`>`、`>=`、`<`、`<=`、`Like`、`In`；資料型別 0 為數值、1 為字串、3 為日期時間。日期不支援 Like／In；In 以逗號分隔多值，字串值加引號，數值不加引號。日期值以 Oracle `To_Date` 格式送出。
4. `DataSource` 有值時顯示選擇鈕，透過 `LoadScriptConditionData` 查選項；`In` 開多選，其餘單選。日期使用含時間的日期時間選擇器。
5. 按查詢前檢查已勾條件不可空白、數值／日期格式正確，並確認全部必要條件已勾選。Form 傳入 ReportId、條件欄位／型別／運算子／值／InsertName、使用者及 ClientStartTime；報表 Script 由伺服器讀設定，不由 Form 把原始 SQL 當查詢內容傳送。
6. 成功回傳的 DataSet 欄位是動態的，直接綁定結果 Grid；若首個日期時間欄存在，Form 依該欄位升冪排序。接著載入設定圖表並建立圖表分頁。Script 按鈕顯示 Core 回傳的最終查詢文字，即使查詢失敗也可能顯示。
7. Core 查詢成功會寫入 `TBLRPTREPORTQUERYLOG`，Form 之後另更新 ClientEndTime。匯出功能把 Grid 與已載入圖表輸出為 `.xlsx`（包含圖表圖片）。訂閱入口先檢查目前使用者是否有電子郵件，再把報表 ID／名稱及目前條件交給 RT707。

## Service／Core 查詢路徑與風險

- `wsReportEngine.Query_ReturnDataSet` 解析 XML 條件、依 ReportId 從 `clsRPTBasis.GetReportBasis` 取 ReportScript／ReportLevel／ReportType／ReportDBType，再將型別化條件組合到 ScriptCond 或 `InsertName` 占位位置。ReportLevel=2 會用 VisibleField 包裝子查詢；ReportDBType 可能改用報表資料庫連線。
- Core `Query_Script` 依 ReportLevel=2 以 `Select <VisibleField> From (<ReportScript>)` 執行，其他層級直接執行 ReportScript；`InsertName` 透過替換 `/*NAME*/` 文字插入條件。Core 將執行文字回傳為 FinalScript，並寫查詢紀錄。
- `LoadScriptConditionData(TableName, DataSource)` 將呼叫端 DataSource 直接送入 `SQLCommandTuning`／`ExecuteSQLQuery_Adapter`；呼叫端把條件項次轉為 `T` + ItemNo 作回傳表名。這是舊系統對受信任設定的執行方式，不能沿用為瀏覽器可任意提供 SQL 的 API。
- Core 將 ReportScript、欄位／運算子／值、報表 ID 及查詢紀錄 SQL 以字串拼接為主，未在 `Query_Script` 看到參數化或唯讀 SQL 驗證。報表型別／權限資料必須由服務端重新驗證；不可只依前端清單或 ReportLevel 字串授權。
- Core 查詢主要資料時可選擇 Report DB 連線，但插入查詢紀錄仍走一般 `strConnectionString`。因此即使查詢角色設唯讀，稽核寫入也須由獨立受控路徑負責。
- Form 產生的條件字串與 Service 依 `InsertName` 組合路徑並非完全相同；家用端須依去識別設定列覆核 Like／Where／占位符行為，不可假設 Form 端組出的條件文字就是正式 API 契約。

## Vue DEV 交付

- `/YMES/RPT/ScriptReport` 可搜尋並選取三個完全合成的報表樣本；顯示 ReportId、名稱、資料來源標籤與 Public／Private／Constricted 標籤。可用 query `TargetID` 預選合成報表（找到時隱藏報表選擇與訂閱），`TargetChartID` 預選圖表頁籤。
- 依選中樣本切換條件欄位；支援必要／選用 checkbox、運算子、字串／數值／日期時間輸入、DataSource lookup 與 `In` 多選／逗號值。開始查詢會依型別與運算子在瀏覽器篩合成列。
- 查詢結果為動態欄位 Grid；切換合成圖表分頁並依 chart config 欄位彙總，顯示查詢筆數及時間。DEV 查詢資訊只顯示非 SQL 的合成條件摘要，避免暴露或誤執行生產 Script。
- DEV 的查詢資訊保留最近一次成功查詢的條件快照；編輯但尚未查詢的條件不會改寫摘要。選定或由 `TargetChartID` 預選的圖表在查詢後維持選取。
- 合成樣本「各站良率」使用各站 `ΣGoodQty / ΣInputQty × 100` 作為預覽推算；其餘合成圖表依數值加總。這僅是 DEV 的展示規則，正式報表的良率與圖表彙總須依實際設定另行確認。
- DEV 合成良率在投入總數為零時顯示 0%，現有樣本沒有零投入列；正式端遇到零分母時的顯示及語意需依報表契約確認。
- 數值條件的輸入保持字串供驗證；`In` 的有效逗號值按數值相等比較，因此 `480`、`480.0`、`0480` 可匹配相同的合成數值。字串欄位仍以不分大小寫的文字相等比較。
- 匯出按鈕下載 UTF-8 CSV，屬於無 XLSX 套件時的 DEV 簡化；正式端應按 WinForms 輸出 `.xlsx` 與圖表圖片。
- 訂閱入口開啟 RT707 假新增表單，帶入目前報表、已勾條件與其值；新增後只放在 RT707 元件記憶體。所有列、報表、lookup 和圖表均為合成資料；未呼叫 API、Oracle 或 PostgreSQL。

### 2026-12-02 家用端隔離驗證

- 以本機 Vite host 載入實際 DEV 元件，封鎖 `fetch`、只使用元件內合成列；未連正式 API 或資料庫。單元件 `vue-tsc --noEmit` 通過。
- app-browser：`TargetID=RPT-WIP-DAILY&TargetChartID=yield` 第一次查詢保留良率頁；七筆樣本的 OP230 為 97.03%、OP110 為 96.15%。查詢後輸入 `PRD-SIC-04` 而未重查時摘要仍保留原查詢；重查後為三筆，摘要才反映新條件。
- app-browser 數值條件：`>= 480` 自動勾選並得四筆；`In 480.0` 得一筆，`In 0480,650.0` 得兩筆；`In 480,abc` 顯示數值錯誤且不增加查詢次數。
- 這些結果只驗證隔離 DEV 合成資料的操作，正式資料、後端查詢契約和其他功能尚待分別驗證。

## 家用端 API／Schema handoff

現有 checkout 的 `database/reference` 找不到以下 RPT 設定／稽核表之可核實 MESTEST source DDL／metadata：`TBLRPTREPORTBASIS`、`TBLRPTSCRIPTCONDITION`、`TBLRPTREPORTPRINCIPLE`、`TBLRPTVISIBLEFIELD`、`TBLRPTTABLECONDITION`、`TBLRPTMESCHARTSETTING`、`TBLRPTREPORTQUERYLOG`。目前 Windows profile 的歷史受保護 Oracle attachment 不存在；未連 MESTEST、未猜 CREATE-only。RT707 subscription tables 不納入 RT706。

家用端先核對 live PostgreSQL schema、既有 migrations、owner／ACL，並按已核實的同版原始 DDL 補 refs；不要只依本清單直接建表。每個可公開報表都要固定白名單 ReportId、報表資料來源、報表層級、欄位／排序／資料範圍、條件運算子和允許值型別。建議 catalog／condition/query API 使用登入者授權；Query request 只接收允許的 ReportId 與欄位值，不接受 ReportScript、DataSource SQL、FunctionName、InsertName、VisibleField、任意欄名或 SQL/XML 片段。伺服器端以固定 query/repository 或經審核的唯讀報表定義執行，套用 row-level scope、日期跨度／timeout／結果筆數上限及參數化查詢。DataSource lookup 依 ReportId + ItemNo 白名單提供，不把 DB 連線或 SQL 下放瀏覽器。查詢稽核使用受控的獨立寫入路徑；另核對 ReportMode／雙資料庫來源授權、VisibleField、圖表設定及跨資料庫同步。

本模組為設定驅動通用報表，沒有可單獨指定的一組固定業務來源表。家用端需從已核准的報表設定與 Script 逐項列出實際讀取表、欄位、查詢範圍及 app 權限；各 ReportId 的正式 API/schema 範圍不得從合成樣本推定。RT707 訂閱、郵件與排程由 RT707 規格獨立處理。

## 尚未完成

- 尚無可用的 Oracle 受保護 profile，因此未查 MESTEST 表結構，也無法從其唯讀確認實際報表／條件／圖表設定列。
- DEV 使用三個匿名合成樣本；尚未接正式報表、正式 ACL、Chart 設定、Excel 匯出或 RT707 正式訂閱 API。RT707 假新增入口已接通。
- 公司端僅靜態檢閱及 `git diff --check`；未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser。

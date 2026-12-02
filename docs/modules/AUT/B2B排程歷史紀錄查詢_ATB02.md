# ATB02 B2B排程歷史紀錄查詢（B_B2B SCHEDULE HISTORY）

## 範圍與來源

- 清冊識別：FunctionNo `B_B2B SCHEDULE HISTORY`、FunctionKey `ATB02`、Form `frmB2BScheduleHistory`、DLL `AT_B_B2BSCHEDULE_HISTORY.DLL`，位於 AUT／B2B平台設定。
- WinForms Form 與 inline Designer：`D:\iMES\CSiMES\Industry_Base\MESWin_Industry_Base\AUT\AT_B_B2BSchedule_History\frmB2BScheduleHistory.vb`。專案沒有獨立 `.Designer.vb`，控制項配置直接寫在同一檔案。
- Service：`D:\iMES\CSiMES\Industry_Base\MESws_Industry_Base\wsAUT\wsAUT_Base.cs` 的 `LoadB2BTransactionLog`、`ShowB2BTransactionXmlLog`。
- Core：`D:\iMES\CSiMES\Industry_Base\MEStc_Industry_Base\tcAUT\clsAUT_Industry_Base.cs` 的同名查詢方法。
- 直接讀取的歷程表為 `tbl_BB2BTransactionLog`；XML payload Core 方法另讀 `tbl_BB2BTransactionDataLog`。Repo 未找到這兩表同版 Oracle DDL／metadata 或可信 CREATE-only。桌機沒有可用受保護 Oracle profile，未查 MESTEST、未猜 schema。

## WinForms 查詢與結果

- Form 啟動時 FromDate 預設當日 00:00:00、EndDate 預設目前時間；兩個日期都會傳給 Service。CustomerNo、JobNo、Result 各有勾選框，勾選且有值時才作為查詢條件。
- `LoadB2BTransactionLog` 由 Service 解析 CustomerNo、JobNo、Result、FromDate、EndDate 及 Additional XML，再呼叫 Core。Service 也接受 JobName、ProgramName、ServerName，但此 Form 的 Query 沒有傳這些參數。
- Core 以 `TransactionID is not null` 查 `tbl_BB2BTransactionLog`。已傳入的 JobNo、ProgramName、CustomerNo、ServerName、ExecutionResult 作相等條件；只有 FromDate 與 EndDate 都不是預設日期時才加 `StartTime >= FromDate AND EndTime <= EndDate`。Form 固定傳兩端日期，所以 EndTime 為 NULL 的執行中記錄不會出現在此日期範圍結果。
- 彈性條件選項固定為 KeyField1／2／3。相同 KeyField 的多個 KeyValue 以 OR 群組，不同 KeyField 群組以 AND 相連；條件以 Additional XML 傳入 Core。空白值不加入，重複 KeyField／KeyValue 不新增。
- Form 載入結果後將 `DefaultView.Sort` 設為 `StartTime`，即用戶端遞增排序；Core 查詢沒有 ORDER BY、分頁或列數上限。
- Grid 顯示 TransactionID、JobNo、CustomerNo、ProgramName（Form 複製成 ProgramName_B2B 顯示）、ServerName、ExecutionResult、StartTime、EndTime、RunTime。舊 Grid 未指定 RunTime 顯示單位。ExecutionResult 的標籤來自 `TBL_BB2BTRANSACTIONLOG.EXECUTIONRESULT` ValueList，完整代碼／標籤目前沒有 metadata 可核對。KeyField1–3、KeyValue1–3 和 Description 在 Grid 隱藏。
- 選列時 AfterRowActivate 會清空下方說明。按 Detail 後，`LoadB2BTransactionXml` 只從已載入列取 Description 放進唯讀文字區，沒有呼叫 payload Service。
- `ShowB2BTransactionXmlLog` Service／Core 仍存在，Core 依 TransactionID 查 `tbl_BB2BTransactionDataLog`；但 Form 對它的 InvokeSrv 呼叫已註解。GetXML 與 SaveXML 按鈕在 Designer 設為隱藏，RequestText 頁籤於 Form Load 被移除。現行畫面因此不會載入 Request／Response XML payload，也不提供有效 XML 匯出流程。

## Core 實作風險與資料缺口

- Core 以字串串接 JobNo、ProgramName、CustomerNo、ServerName、ExecutionResult、日期及 Additional XML 條件；彈性 KeyValue 也由 Form 直接組 SQL 條件。正式 API 必須將欄位固定 allowlist、值全部參數化，不能接受客戶送來的 SQL/XML 條件片段。
- Core 使用 `SELECT *`，沒有日期上限、timeout、分頁或 row limit；Form 取完整 DataSet 後在 client 排序。正式 API 應限制查詢範圍與回傳欄位、提供穩定排序及分頁。
- EndTime NULL 依目前 SQL 不符合上界條件。正式端需明確決定維持歷史畫面語意或另提供執行中紀錄查詢，不能自行把 NULL 補成目前時間。
- `tbl_BB2BTransactionDataLog` 可含完整 Request／Response 文字或內容。現行 WinForms 沒有呼叫其查詢方法；正式端若提供 payload 明細，需另做授權、稽核、敏感欄位遮罩與保留政策，不可隨歷程列表一併回傳。
- `tbl_BB2BTransactionLog`、`tbl_BB2BTransactionDataLog` DDL／欄位型別／鍵／索引／FK／trigger、ExecutionResult ValueList 及資料保留政策都尚未由可信 metadata 核實；未提供推測 CREATE SQL。

## Vue DEV 交付

- 新增 `/YMES/AUT/B2BScheduleHistory` fallback 路由及 `web/src/components/B2BHistoryDevPreview.vue`，放在既有 B2B平台設定子選單。
- 以記憶體合成記錄模擬選用 CustomerNo／JobNo／Result 條件、必填起訖日期、三組彈性鍵、結果 Grid、列選取及 Description 明細。彈性值在同一欄位採 OR、不同欄位採 AND；結果依 StartTime 遞增；EndTime 空值被日期條件排除。
- Result codes、CustomerNo、JobNo、交易識別碼、彈性欄位與 Description 均為 DEV 假值。頁面不呼叫 Service、API、DB 或外部 B2B，且不載入 XML payload。

## 家用端 API／schema handoff

- 先唯讀盤點正式 PostgreSQL 全 schema／migration／owner／app ACL，核對兩張歷程表是否存在及欄位、主鍵／唯一鍵、索引、FK、trigger 與 retention。取得同版去識別 MESTEST 原生 DDL／metadata 及 ExecutionResult ValueList 前，不建表、不猜 CREATE-only。
- 建立登入授權且只讀的歷程 API，欄位採固定投影；CustomerNo／JobNo／Result、FromDate／EndDate 和最多三組 KeyField 條件都參數化。KeyField 只允許固定的 KeyField1–3；同欄位多值採 OR、跨欄位採 AND。禁止接受任意 Additional XML 或 SQL。
- 設定最大日期跨度、query timeout、穩定排序及分頁，記錄範圍外拒絕與稽核。確認是否維持 `StartTime >= from AND EndTime <= end` 及 EndTime NULL 排除行為。
- 預設 API 僅回傳目前 Form Grid／Description 所需資料。若需要 Request／Response payload，先確認 `tbl_BB2BTransactionDataLog` 同版 schema、資料權限、遮罩及 retention，再設獨立授權和稽核的明細端點；不要在列表 API 回傳 payload。
- 公司桌機未連 PostgreSQL、未實作正式 API／schema、未部署；本項未 build／test／browser，完成靜態檢閱與 `git diff --check`。

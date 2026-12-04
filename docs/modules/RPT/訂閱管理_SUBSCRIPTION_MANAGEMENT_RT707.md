# RT707 訂閱管理（SUBSCRIPTION MANAGEMENT）

## 2026-12-04 MESTEST 結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBLRPTSUBSCRIPTION](../../../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTION_metadata.json)、[TBLRPTSUBSCRIPTIONCOND](../../../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTIONCOND_metadata.json)、[TBLRPTSUBSCRIPTIONPERIOD](../../../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTIONPERIOD_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集字典；兩張 WIP Cont 表各有 2 個可見 index，其餘本批各 1 個，均無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。


## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLRPTREPORTBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTBASIS_metadata.json)、[TBLRPTSCRIPTCONDITION](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTSCRIPTCONDITION_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 2026-12-02 家用端正式 catalog 唯讀核對

家用端以 PPK／SSH 對固定 system ID `7483802566828922547` 的 PostgreSQL `ymes` 執行 `BEGIN READ ONLY`，僅查系統 metadata，沒有讀取使用者／訂閱業務列或修改資料庫。三張直接表 `TBLRPTSUBSCRIPTION`、`TBLRPTSUBSCRIPTIONCOND`、`TBLRPTSUBSCRIPTIONPERIOD`，以及 RT102／RT706 共用的 `TBLRPTREPORTBASIS`、`TBLRPTSCRIPTCONDITION`，在所有 schema 均無同名或去底線別名 relation；因此 owner、`ymes_app` SELECT、欄位與索引不適用，不能稱為空表。工作樹 reference／migration 未找到這五表可信同版 Oracle CREATE DDL；三張訂閱表沿公司端 RT102 既有共用缺件交付，ReportBasis／ScriptCondition 沿 RT706／RT102，不重複索取。

另只讀確認共用 `"YMES".tblusruserbasis` 存在，owner `postgres`、21 欄，`ymes_app` 有表 SELECT，`userno varchar(10)` 和 `emailaddress varchar(100)` 均有有效欄級 SELECT；索引是 `pk_tblusruserbasis(userno)`。此為帳號／email 參考的結構快照，不表示已核實任何使用者 Email、資料同步或 RT707 功能權限。

## 範圍

RT707 管理 Script 報表訂閱資料。公司端交付 `/YMES/RPT/SubscriptionManagement` Vue DEV 假資料頁，包含個人訂閱清單、RT102 指定報表篩選清單、編輯／多筆刪除、排程欄位、條件及相對日期區間；RT706 可將目前報表與條件帶入新增訂閱表單。所有資料只存在 Vue 元件記憶體，沒有連資料庫、寄送 Email、輸出報表或啟動排程。

公司端沒有可用的受保護 Oracle profile，未連 MESTEST，也未猜測 Oracle／PostgreSQL DDL。公司端未連 PostgreSQL、未實作正式 API/schema、未部署或執行 build／test／browser。

## 來源核對

- WinForms 主清單與 inline Designer：`D:\iMES\CSiMES\STD\MESWin\RPT\RT_SubscriptionManagement\frmSubscriptionManagement.vb`、`frmSubscriptionManagement.Designer.vb`。
- WinForms 編輯表單與 Designer：同目錄 `frmSubscriptionReport.vb`、`frmSubscriptionReport.Designer.vb`。
- RT102 入口：`D:\iMES\CSiMES\STD\MESWin\RPT\RT_ReportBasis\frmReportBasis.vb` 的 `btnSubscriptionManagement_Click`。
- RT706 入口：`D:\iMES\CSiMES\STD\MESWin\RPT\RT_Script\frmRPT_Script.vb` 的訂閱按鈕處理。
- Service：`D:\iMES\CSiMES\STD\MESws_STD\wsSTD\wsRPT\wsRPT.cs` 的 `AddSubscriptionReport`、`UpdSubscriptionReport`、`LoadSubscriptionReport`、`DelSubscriptionReport`、`LoadSubscriptionCond`、`LoadSubscriptionPeriod` 與 `UpdSubscriptionReportRunTime`。
- Core：`D:\iMES\CSiMES\STD\MESkc\kcRPT\clsRPTBasis.cs` 的同名訂閱方法。
- Vue：`web/src/components/RptSubscriptionManagement.vue`、`RptSubscriptionManagementDevPreview.vue`；RT102／RT706 預覽入口分別位於 `RptReportBasisDevPreview.vue`、`RptScriptReportDevPreview.vue`。
- App route：`/YMES/RPT/SubscriptionManagement`。

## WinForms 行為

1. RT707 主清單預設 `DefMode=1` 使用者模式，以目前 `UserNo` 載入該使用者的訂閱，依 `ReportID, UserNo` 排序。RT102 的 Subscription Management 按鈕只允許 `ReportType=2` Script 報表，通過後傳 `DefMode=0` 與 `ReportID` 開啟同一清單，改為依報表篩選；它不是新增按鈕。
2. 清單可編輯目前作用列、刪除一筆或多筆。多筆刪除逐筆呼叫 `DelSubscriptionReport`，遇到第一筆錯誤即停止；此前成功的刪除不會由表單回復。原生清單沒有新增按鈕。
3. RT706 查詢頁的訂閱入口先檢查登入者 EmailAddress，再以 `ObjectFileHandler` 直接開啟 `frmSubscriptionReport` 的新增模式，帶入 ReportID、ReportName 及目前 ScriptCondition。RT102 則開啟 RT707 ReportID 篩選清單。
4. 編輯會載入報表名稱、ScriptCondition、訂閱條件及日期期間。檔案格式為 `xlsx`／`xls`；若報表沒有 ChartSetting，ExportChart 停用。訂閱名稱必填，使用者來自登入者；Email CC 是可選欄位。
5. 排程頻率為 `OnlyOnce`、`EveryHour`、`EveryDay`、`EveryWeek`、`EveryMonth`、`EveryYear`。各頻率顯示不同 RunYear／RunMonth／RunDay／RunWeek／RunHour／RunMin 欄位；RunDay 可用 `EndDay`。表單會計算並送出 NextRunTime。來源在 EveryHour 編輯載入時將資料列 `RunHour` 指派給分鐘控制項，需由家用端核實舊資料的預期值，不能默默當作新契約。
6. 條件表從 ScriptCondition 起始，CheckFlag 預設未勾；輸入 DefaultValue 會自動勾選，清空會取消勾選。必要條件可以填固定值，也可改用相對日期期間。已勾選條件不得空白；數值／日期需符合資料型別與運算子規則。
7. 日期期間支援 `DayToDate`、`MonthToDate`、`YearToDate`。DayToDate 可設定執行日或之前 N 天及時間；MonthToDate／YearToDate 使用期間結束時間。表單送入 Core 的 FromDays／ToDays 為負值。

## Service／Core 資料行為與風險

- 主表：`TBLRPTSUBSCRIPTION`。由 Core `AddSubscriptionReport` 可確認欄位包括 `SubscriptionID`、`SubscriptionName`、`UserNo`、`ReportID`、`FileType`、`RunFrequent`、`RunMin`、`RunHour`、`RunWeek`、`RunDay`、`RunMonth`、`RunYear`、`NextRunTime`、`CreateDate`、`EmailCC`、`ExportChart`；RunTime 更新另寫 `LastRunTime`。
- 條件子表：`TBLRPTSUBSCRIPTIONCOND`，欄位 `SubscriptionID`、`ItemNo`、`CondField`、`CondDesc`、`CondDataType`、`CondOperand`、`DefaultValue`、`InsertName`。
- 日期期間子表：`TBLRPTSUBSCRIPTIONPERIOD`，欄位 `SubscriptionID`、`ItemNo`、`CondField`、`CondDesc`、`DateTimePeriodType`、`FromDays`、`FromTime`、`ToDays`、`ToTime`、`InsertName`。
- Service 解析 XML 後呼叫 Core，並新增系統事件紀錄。`UpdSubscriptionReportRunTime` 是排程工作獨立呼叫的執行時間更新入口；RT707 表單不執行排程或寄件。
- Core 新增會將主表與條件／期間列組成 SQL collection；更新先刪除同 SubscriptionID 的條件、期間、主表，再重新新增；刪除也依序刪除三表。這些舊 Core SQL 使用字串串接，collection helper 的交易保證未由本次查核確認。
- Service 的 Load 可接收 SubscriptionID、UserNo 或 ReportID；舊刪除介面只接 SubscriptionID。正式 API 必須從登入憑證取得 owner，授權後再以 owner／報表權限限制讀寫，不可接受瀏覽器任意指定 UserNo 或只靠 SubscriptionID 刪除。若提供 RT102 的跨使用者 ReportID 篩選，要額外核對原生 `DefMode=0` 的授權語意並以伺服器端權限守住。
- 正式實作須以交易涵蓋主表與子表替換；使用參數化 SQL、驗證頻率欄位與日期區間，並保護 Email CC／ReportID 所有權。不能直接沿用 Core 的 SQL 字串串接。

## Vue DEV 交付

- 個人清單以登入者假 `UserNo` 過濾；RT102 入口依 ReportID 顯示合成報表篩選清單，並展示合成 owner 欄位。每列可編輯或刪除，checkbox 可多選後確認刪除。
- 新增訂閱只由 RT706 入口開啟，帶入目前報表、條件、必要標記、運算子、既有值與圖表可用狀態。新增後存於目前頁面模組記憶體；列表編輯／刪除也是假資料操作。
- 編輯器支援兩種 Excel 格式、圖表匯出旗標、Email CC、六種頻率的排程欄位、下一次執行時間估算、動態條件值及相對日期期間。必填、數值、日期運算子、Email 格式及必要條件作瀏覽器端提示。
- 合成排程估算不等同舊 Service／排程引擎驗收；Email CC 不寄信，檔案格式不產生實際報表。RT102／RT706 都不會將假訂閱寫入資料庫。

## 家用端 API／Schema handoff

來源程式可確認上述三個 Oracle table 與欄位名稱，但目前 `database/reference` 沒有可核實同版 CREATE DDL／metadata。RT102 交接及 2026-12-02 家用 PostgreSQL catalog 紀錄亦將三表列為缺表；公司桌機的受保護 Oracle attachment 不存在，因此不能提交猜測型 CREATE SQL。家用端先讀取 live catalog、現有 migrations 與 owner／權限，再取得可信 Oracle DDL；在 DDL 到位前不要依本文件臆造欄位型別、長度、PK、FK 或 index。

建議正式端介面：

- `GET /api/reports/subscriptions`：owner 由登入身分推導；可選 ReportID 僅由有權限的 RT102 管理流程使用。
- `GET /api/reports/subscriptions/{id}`、`PUT /api/reports/subscriptions/{id}`、`DELETE /api/reports/subscriptions/{id}`：先驗證 owner／管理權限，更新主表、條件、期間以單一交易完成。
- `POST /api/reports/subscriptions`：只接受已授權的 Script ReportId 及允許的欄位、運算子、頻率與期間；UserNo／CreateDate／NextRunTime 不應由 client 自行授權或信任。
- `POST /api/internal/report-scheduler/subscriptions/{id}/runtime`：若排程服務由家用端實作，使用服務身分更新 LastRunTime／NextRunTime，與使用者 CRUD API 分離。

上述為 API handoff，不是公司端 API/schema 實作。家用端按核實後的正式 schema 補 migration／Create SQL；保護排程服務與 Email 發送流程，不讓一般登入者觸發任意執行。

## 未完成／限制

- `TBLRPTSUBSCRIPTION`、`TBLRPTSUBSCRIPTIONCOND`、`TBLRPTSUBSCRIPTIONPERIOD` 缺同版可信 Oracle DDL／metadata；桌機無 Oracle profile，未 live 查 MESTEST。
- 正式 API、資料庫 schema／migration、背景排程、Email 發送、XLSX／XLS 實體產檔及權限驗收由家用端依其 TODO 接手。
- 公司端僅靜態檢閱及 `git diff --check`；未連 PostgreSQL、未部署、未 build／test／browser。

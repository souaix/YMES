# RT707 訂閱管理（SUBSCRIPTION MANAGEMENT）

## 2026-12-04 最新主線整合驗證

原 RT707 候選三個提交已在獨立工作樹與最新 App 合併，未覆寫其他模組。app-browser 合成站以真 App、DEV 假登入，從 RT706 選報表及 QA-PRODUCT 到 RT707，確認勾選與條件帶入並建立假訂閱；缺入口、舊 nonce、過期、未來、條件錯誤與壞 JSON 均拒絕，合法空條件顯示 0 欄、入口重放失效。以上只使用合成資料，沒有接正式 API、資料庫、寄信或排程。

六個 RT102／RT706／RT707 wrapper 與 DEV 元件局部 vue-tsc 通過；完整 App 型檢於記憶體工作集達約 1.4 GB 時主動中止，Vite production build 在 768 MB heap 限額下 OOM，均未完成。候選尚未部署，正式登入、資料範圍授權、訂閱服務及完整 build 待驗。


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

## 家用端隔離 DEV 驗證（2026-12-02）

- 本機 host 使用 RT102／RT706／RT707 實際 Vue wrapper 與元件內合成資料，封鎖 fetch；頂部測試選單及交接 route 由測試 host 模擬 App，未驗正式 App 選單、API、資料庫、寄信或排程。六個 wrapper／DEV 元件的目標 vue-tsc 通過。
- app-browser 重現並修復：列表已選列被搜尋隱藏後仍可被批次刪除；改為隱藏時解除勾選，複驗刪除選取停用。RT706 帶入 WIP 報表與產品條件正確；新增頁數值輸入原會因 number 呼叫 `.trim()` 出錯，已保留字串輸入，複驗 InputQty=480 可建立假訂閱，`In 480,abc` 拒絕。
- 相對日期同日 20:00 至 10:00 原可加入，現拒絕反序，09:00 至 10:00 可加入。這是 DEV 操作驗證，正式排程語意仍須依來源確認。
- 測試 host 模擬舊的不同 ReportID session context：原新增表單錯用舊報表，現拒絕並要求重新進入；RT102 Script 報表的篩選入口保留非秘密 ReportID／模式參數，重整後仍限該報表，RT706 正常入口與假新增複驗通過。RT102 DEV 移除已不可能的 SettingMode 比較，修復 TS2367。
- 上述瀏覽器測試時 RT707 DEV 元件 SHA-256 為 `059bb53d7c510484d8b8a85a47f1b8ca39e6cc1ff563404e9c3ce8198801e993`；RT102 DEV 元件 SHA-256 `3ffd9cd858c6d7135ec3194e09a8488b102f9077ad2a636721c6f434c1e5eafa`。正式路由授權、排程與寄送尚未驗收。
- 後續強化 DEV 入口：以一次性隨機關聯 ID 綁定 App 導頁與 sessionStorage，暫存失敗不跳頁並顯示錯誤；缺失／舊資料、不符 ReportID、過期 120 秒或條件格式不符時拒絕。讀取時先移除資料再解析；明確保留空條件，不回填合成範例。關聯 ID 不是授權憑證，不應包含條件或密碼。
- 較早入口強化版 RT707 DEV 元件 SHA-256 為 `a01e045463cdeacf959bd90292d78927ff62e8aa335bb501b60728c00b30f45c`；之後身分切換修正及最終候選的 hash 與複驗結果見下方。完整前端 Vite build 曾通過，但開始於最後入口強化之前；完整 App vue-tsc 長時間未結束，為避免影響工作而中止，不能列為通過。
- 先前實際 App 隔離 host 曾發生 service_info／HTTP 逾時及入口 base 路徑錯誤；後續另以 5252 host 針對最終候選完成下述複驗，不能將舊 host 的失敗視為成功。
- 後續仍需重新執行最終版本完整前端 vue-tsc 與 build、正式授權與整合驗證；不要將隔離合成 UI 測試當作正式 API／排程驗收。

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

## 2026-12-02 隔離快照補驗

- 在候選分支的實際 RT707 DEV 元件上，以僅含合成資料且封鎖 fetch 的 app-browser 驗證：起始／結束天數空白及本月／今年空結束時間均拒絕；零天 09:00～10:00 可加入。切換使用者會關閉舊編輯與刪除確認，切回原使用者的假資料不變；報表模式切換身分回個人清單屬 DEV 防護假設，不代表正式授權契約。
- 此次元件 vue-tsc 及獨立靜態複審通過；完整 App typecheck 因記憶體限制未完成。之後對最終候選的入口與實際 App 測試見下方；未部署或連接正式資料庫。

## 2026-12-02 最終候選實際 App 隔離驗證

- 從 `codex/rt707-entry-qa-20261202` 候選工作樹載入真實 `App.vue`、RT706／RT707 wrapper 和 DEV 元件，以 loopback 5252 啟動隔離 host。Demo 登入與 API 皆由 host 回傳假資料、XHR 封鎖，未呼叫正式 API／資料庫／郵件／排程；測試工具列僅存在 host。測試後已停止服務，5252 無 listener。
- app-browser 複驗缺入口、同報表舊 nonce、過期、未來時間、條件格式錯誤與壞 JSON 均拒絕開新增窗；合法空條件可開窗且顯示 0 欄，重放同一入口被拒絕。這些異常入口由 QA host 控制列產生，非正式 API 測試。
- 以開發區假 Demo 登入，在 RT706 選 `RPT-WIP-DAILY`、勾選 ProductNo 並填 `QA-PROD-001`，從實際 App 導至 RT707 新增窗，報表與產品值正確；建立假訂閱後清單顯示 3 筆。沒有驗證正式帳號、資料存取或排程。
- 此次候選實際檔案 SHA-256：`App.vue` `a12d7a2f463a40ab8632fa7695e9755ceed2259e30170ddfcda74a9fb0c3c4f4`；RT707 DEV `a5630dc6c04e3eae56845306ce7565c2204f81947762b9e1e5ed1591b6f68d16`；RT706 DEV `9cfa2aeb232218d5023901996cb1c71f5fe5bf23bce513c084bbb7239c60c85f`；RT102 DEV `3ffd9cd858c6d7135ec3194e09a8488b102f9077ad2a636721c6f434c1e5eafa`。
- 最終候選的六個 RT102／RT706／RT707 wrapper 與 DEV 元件使用獨立 tsconfig 及既有本機相同套件版本執行 vue-tsc 通過；這不含 `App.vue` 或全專案。完整 App typecheck 此次未重跑，先前未完成；最終候選完整 build 此次亦未重跑，均不能列為通過。

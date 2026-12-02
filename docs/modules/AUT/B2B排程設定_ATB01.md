# ATB01 B2B排程設定（B_B2B SCHEDULE）

## 範圍與來源

- 清冊識別：FunctionNo `B_B2B SCHEDULE`、FunctionKey `ATB01`、Form `frmB2BScheduleSet`、DLL `AT_B_B2BSchedule.dll`，位於 AUT／B2B平台設定。
- WinForms 主畫面／Designer：`D:\iMES\CSiMES\Industry_Base\MESWin_Industry_Base\AUT\AT_B_B2BSchedule\frmB2BScheduleSet.vb`、`.designer.vb`。
- Job 維護視窗／Designer：同目錄 `frmB2BScheduleSetDef.vb`、`.designer.vb`。
- Service：`D:\iMES\CSiMES\Industry_Base\MESws_Industry_Base\wsAUT\wsAUT_Base.cs`；Form 呼叫 `Industry_Base.wsAUT.Load/Add/Edit/DelMesAutoRunJob`、`SetJobEnable` 與 Queue methods。
- Core：`D:\iMES\CSiMES\Industry_Base\MEStc_Industry_Base\tcAUT\clsAUT_Industry_Base.cs`。
- Job 主檔／佇列表：`tbl_BB2BScheduleJob`、`tbl_BB2BScheduleQueue`。Core 以 `SELECT *` 載入主檔／佇列，以動態 INSERT／UPDATE 寫入；欄位與關係仍須可信 schema metadata 核實。本機 refs 沒有這兩表的 Oracle DDL／metadata，桌機沒有可用受保護 Oracle profile，未查 MESTEST、未猜 CREATE-only。
- `AT_B_B2BSchedule_History.dll` 是清冊另一項 ATB02，不屬本頁主檔管理。

## Form 欄位與互動

- Form 啟動時載入 AUT 使用者權限，檢查 `FRMSCHEDULESET`；允許後以 CustomerNo／JobNo 搜尋條件呼叫 Job 清單。DEV fallback 新增 `/YMES/AUT/B2BScheduleSet`，放在 B2B平台設定，不放在一般 AutoRun 排程設定。
- Grid 把資料列欄位先全隱藏，再顯示 CustomerNo、JobNo、ExecutionFile、LibrayName（原始拼字）、ProgramName_B2B、ProtocolType、RemoteIPAddress、RemoteURL、RemotePort、RemoteAuthentication、RemoteUserId、RemotePassword、JobEnable、LastRunTime、RunFrequent、RunMin／Hour／WeekDay／Day／Month／Year、RunSec、EachNSec、CreateDate、Creator、EmailAddress、Memo 及 Parameter01–10。ServerName 等未列入顯示集合的欄位仍可由資料列帶入流程。原 Form 會將 RemotePassword 列入 Grid；本 DEV 以遮罩保護。
- Add／Edit／Copy 開啟 `frmB2BScheduleSetDef`。CustomerNo 必須存在客戶主檔；JobNo、JobName、ExecutionFile、LibrayName、Protocol 及排程型別／頻率必填。JobName 由反射 `B2BLibrary_Base.dll`／`B2BLibrary_C.dll` 的 B2B library methods 產生，不是任意字串。DEV 僅提供明確合成的 `funDEV_*` 選項。
- Protocol ValueList 由系統欄位設定載入；Form 程式碼明示 1=FTP、2=Web Service、3=WebAPI、4=Samba、5=B2B Service。舊 Form 依協定要求 CalledIP／Port 或 WebURL，驗證 IP／URL 格式，但不實際連線測試；B2B Service 要求 WebURL。RemoteAuthentication 與 RunFrequent 的完整標籤／值仍取自 ValueList metadata，未取得可信設定前不視為已確認的正式映射。
- 表單包含 ServerName、Email、Description／Memo、Remote account／Password、Remote endpoint、AvoidDuplication 與 Parameter／ParameterDesc 01–10。Form 會依 JobName 載入參數說明。Copy 會清除 RemotePassword；Edit 對已存密碼顯示 `*****`，保留遮罩值時沿用舊值。
- `FrequenceType` 程式碼為 0（依頻率與間隔）、1（指定時間並依頻率）、99（單次）。0 型可輸入 1–999 的 `FrequenceValue`；1 型固定值 1、可選 AvoidDuplication、需要 AssignDateTime；99 型固定 `FrequenceValue=-1`、輸入單次 AssignDateTime。RunFrequent 選項仍依資料字典 ValueList；DEV 值只作 UI 範例。
- Enable 對目前列切換 0／1。刪除支援多選，要求再驗證使用者密碼並確認使用者屬於 `B2BADMIN` 群組；這項舊檢查由 WinForms 執行，正式 Web 不可只信任 client 傳來的使用者／群組。
- EXECUTE 先以 CustomerNo＋JobNo 載入 Queue。現有 Status 1（Standby）或 2（Running）時阻擋重複入列；Status `Pause` 會確認後呼叫 Edit Queue 將 Status 設回 1；查無 Queue 時新增 Status=1，帶入工作、傳輸設定、帳密、Parameter01–10 及 ServerName。舊 Form 對其他已存在 Queue 狀態沒有明確分支，且取第一列沒有排序保證。

## Service／Core 行為及風險

- `wsAUT` XML Service 轉送 Job／Queue 查詢、Add／Edit／Delete、Enable 與手動 Queue 操作至 Industry Base `clsAUT_Industry_Base`。
- Core 主檔以 `(JobNo, CustomerNo)` 查詢／更新；Enable 更新不帶 DataStamp 條件。Job SQL 以字串串接。
- Core `DelMesAutoRunJob` 將同一個主檔 DELETE 加入 SQL collection 兩次；Form 刪除呼叫只帶 JobNo＋CustomerNo。Core 只刪 `tbl_BB2BScheduleJob`，沒有同一方法刪除 Queue，可能留下孤立 Queue。正式端需定義 FK／清理與交易語意，不能照搬此缺陷。
- Form 將 RemotePassword 做 Base64 後送 Service；Base64 不是加密。舊 Core 以字串 SQL 儲存密碼，Queue INSERT 會複製 RemotePassword。正式端需改成 server-side secret reference／密鑰管理，瀏覽器不得回傳既有明文秘密；API／錯誤紀錄不可記錄密碼。
- 手動 Queue 會把 endpoint、protocol、credential 及參數交給遠端 B2B worker。正式端需使用 server allowlist／SSRF 防護和明確 egress policy，client 不可自行提交任意 IP、URL、library 或 DLL method。

## Vue DEV 交付

- 新增 B2B平台設定 fallback 節點與 `/YMES/AUT/B2BScheduleSet`。元件 `web/src/components/B2BScheduleDevPreview.vue` 提供 CustomerNo／JobNo 搜尋、選列、多選、Add／Edit／Copy、Enable 切換、Delete 模擬、協定表單、排程型別、10 個參數及 Queue 預覽。
- 合成客戶、library methods、lookup codes、工作設定及 queue 狀態均在記憶體；IP 只用文件保留測試位址，URL 使用 `example.invalid`。RemotePassword 輸入不保存；已存密碼只保留「已設定」旗標並遮罩。EXECUTE 只模擬 Standby 入列／Pause 恢復，不連網、不呼叫 Service／API／DB、不啟動 worker。
- DEV 的 RunFrequent／RemoteAuthentication lookup 為示意，不宣稱等同正式 ValueList。沒有匯出或 worker 執行按鈕。

## 家用端 API／schema handoff

- 2026-12-02 家用端以 PPK／SSH、`BEGIN READ ONLY` 核對 PostgreSQL `ymes` 全 schema 的 `pg_class`，以小寫並去底線比對 `tblbb2bschedulejob`／`tblbb2bschedulequeue`：兩者均無相符 relation；欄位、索引、owner 和 `ymes_app` SELECT 權限因此不適用。無讀取業務列、無修改遠端。當次 repo `database/migrations` 與 `database/reference` 未找到兩表名稱的建表定義；正式開發前仍需重新核對 catalog，並等待同版 Oracle 原生 DDL／metadata。

- 先唯讀確認 PostgreSQL 全 schema／migration／owner／ACL 中兩張直接表是否存在，再取得同版去識別 MESTEST 原生 `tbl_BB2BScheduleJob`、`tbl_BB2BScheduleQueue` 欄位、鍵、index、FK、trigger 與兩個 ValueList 設定。不要從 `SELECT *` 或 Core 動態 INSERT 推測完整 CREATE。
- 伺服器端重做使用者 Function ACL 與 `B2BADMIN` 刪除授權；client 不能自報 UserNo／群組。建立不可任意選擇 library／endpoint 的 allowlist；以安全 secret vault 管理 remote credential，不回傳明文或寫入 log。
- Query／CRUD 需參數化、驗證客戶／JobNo 唯一性、排程值、DataStamp／競態及每筆 affected rows。刪除時決定孤兒 Queue 的原子清理／狀態處理與 retention；以交易及審計實作。
- Queue API 須在伺服器端按 `(CustomerNo, JobNo)` 原子防重複入列，對 Standby／Running／Pause／其他狀態定義明確狀態機、穩定選列、冪等鍵、claim／lock、重試與逾時恢復。所有傳輸執行須由受控 worker 依 endpoint allowlist 完成；Web request 不直接發出 FTP／HTTP／Samba。
- 公司桌機未連 PostgreSQL、未建立 migration／schema、未實作正式 API／部署；未 build／test／browser，完成靜態檢閱與 `git diff --check`。

## 家用端 DEV 選取修正與驗證（2026-12-02）

- 隔離 app-browser 重現：勾選 001 後搜尋 003，刪除確認仍移除隱藏的 001；只使用本頁假資料，沒有操作正式資料。修正為搜尋清除不可見選取，編輯、啟停、EXECUTE 與刪除依可見選取作用，刪除視窗列出具體目標且核對選取快照。
- 編輯鎖定 CustomerNo／JobNo，防止變更複合鍵後留下原 Queue；搜尋或選取變更時舊視窗失效，視窗開啟期間背景 inert 並有操作防重入。保存後若不再符合搜尋，清除選取；複製不帶原密碼。這些是 DEV 防護，正式鍵與交易仍需來源確認。
- 最終元件 SHA-256 `a6dd608098d88c03c7866cbf48edb9f2b1b616ec0f2611f2822d6e05c0354580`，單元件 vue-tsc 與獨立靜態複審通過。app-browser 隔離複驗隱藏選取清除、編輯鍵鎖與背景 inert、編輯儲存和保存後篩掉、複製密碼空白、單筆啟用、Pause 取消／恢復、Standby 防重複，以及兩筆刪除目標、模擬身份檢核與確認取消／確認。確認回覆由 QA host 模擬；未驗正式 API、遠端 worker、資料庫或部署。

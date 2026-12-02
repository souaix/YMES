# Autoloader 欄名轉換設定（SSB02）

## 復刻範圍與來源

- 清冊 FunctionNo `B_AL FIELD CONVERT SETUP`、FunctionKey `SSB02`，Form `frmALFieldConvertBasis`；選單 IssueTable 為 `tblSYSFieldConvertBasis`。
- Form／inline Designer：`D:\iMES\CSiMES\Industry_Base\MESWin_Industry_Base\SYS\SS_B_FieldConvertBasis\frmALFieldConvertBasis.vb`；新增／編輯 Def 與 inline Designer：同目錄 `frmALFieldConvertBasisDef.vb`。
- Service：`D:\iMES\CSiMES\Industry_Base\MESws_Industry_Base\wsSYS\wsSYS_Base.cs`，含 `LoadALFieldConvertBasis`、`AddALFieldConvertBasis`、`EditALFieldConvertBasis`、`DelALFieldConvertBasis`、`ApproveALFieldConvertBasis`。
- Core：`D:\iMES\CSiMES\Industry_Base\MEStc_Industry_Base\tcSYS\clsSYSEng_Industry_Base.cs`；版本更新在 `D:\iMES\CSiMES\Industry_Base\MEStc_B_Basis_UPD\clsB_Basis_UPD.cs`。
- Runtime consumer：Industry Base／IC_CP_PKG AutoLoader `clsAutoLoaderLibrary` 會用輸入文件 `DocumentField` 查 `ConversionField`，再以轉換後欄名處理匯入。
- 桌機已在本機 `D:\iMES` 找到上述同一份來源並直接核對 Form、Service、Core、AutoLoader 呼叫點；來源不是缺件。

## WinForms 行為

### 清單與狀態

Form 載入時呼叫 `LoadALFieldConvertBasis`，要求全部 IssueState，再在前端以四個狀態頁籤篩選；預設 `Unfrozen`。狀態碼為 `0 Unfrozen`、`1 Pending`、`2 Active`、`-1 Unused`。清單的搜尋欄位為 DocumentField。Core 查 `DocumentField is not null`，以 DocumentField、IssueState 與 Additional 條件組 SQL，未指定排序。

### 新增、編輯、複製

- 欄位：DocumentField、ConversionField、OrgRecipeNo、Description；清單同時顯示 Creator／CreateDate、Reviser／ReviseDate、IssueState、DataStamp。
- DocumentField 必填；送出前轉大寫。Edit 時欄位唯讀；Copy 會先複製舊值，但 DocumentField 可編輯，需輸入新 key。
- ConversionField 必填、去除前後空白、不可為 `N/A`、不可含空格；需以字母開頭，其餘允許字母、數字、底線。來源以 `Char.IsLetter`／`Char.IsNumber` 驗字元，訊息描述為英文／數字／底線。
- OrgRecipeNo 可留白；Core Add／Edit 會以 DocumentField 作為空值預設。Description 可空白。
- Add 產生 IssueState=0；Core 寫入 DocumentField、ConversionField、OrgRecipeNo、Description、Creator、CreateDate，並未明確寫入 DataStamp，因此實際 default／NULL 契約待同版 DDL 確認。Edit 只允許 Unfrozen；Core 以 DocumentField + 預期 DataStamp 更新並要求一列影響，成功後 DataStamp 遞增。Service 若收到非 Unfrozen 狀態，會略過 Core 更新但仍可能回報 success；API 必須在 server 端拒絕非法狀態。
- 多選 Delete 逐筆呼叫 Service，遇第一筆失敗即停止，之前成功的項目不回復，可能部分完成。

### Approve／Delete

- Approve 只處理 Unfrozen。Service 查 Issue 設定 `AL Field Convert Basis`；沒有簽核工作或沒有明細時直接改成 Active（2），否則啟動簽核，先改為 Pending（1）。簽核 callback 核准改為 Active（2），退回改回 Unfrozen（0）。
- Active 刪除不是硬刪，而是以 DataStamp 條件改成 Unused（-1）；Unfrozen 與 Unused 由 Core 硬刪。Service 會讀取並要求 DataStamp，但硬刪 Core 實際只用 DocumentField，沒有版本條件。Pending 不允許刪除。
- 舊簽核 callback SQL 只用 DocumentField 更新 IssueState，未帶 DataStamp；Issue 工作建立、狀態更新、Email 與 EventLog 的交易邊界須由家用端依正式 Issue runtime 核實。
- Service/Core 以字串串接 SQL；多選操作及狀態轉移需要 server-side allowlist、參數化查詢、樂觀版本檢查、交易／逐筆結果及稽核。

## AutoLoader 消費觀察

- Industry Base 與 IC_CP_PKG AutoLoader 皆可見 `SELECT ConversionField FROM tblSYSFieldConvertBasis WHERE DocumentField = ...` 的直接讀取；部分匯入路徑只有在原欄名需要轉換時才查，另有路徑會每欄查詢。
- 這些消費 SQL 沒有 `IssueState=2` 條件。家用端需確認實際部署流程與簽核要求，正式 API／runtime 不應在沒有產品決策下讓 Unfrozen／Pending／Unused 規則影響正式匯入。這是來源行為，不代表 Web 應照搬。
- Service/Core 接受 AdditionalXml 動態條件／欄位；此 Form 的一般互動沒有送任意欄位。Web API 不應暴露任意 SQL 條件或可寫欄位名。

## Vue DEV

- 元件：`web/src/components/AutoloaderFieldConvertBasisDevPreview.vue`；App 以 `function:SYS:B_AL FIELD CONVERT SETUP` route key 開啟。
- 合成資料提供四個狀態、DocumentField 搜尋、單／多選、Add／Edit／Copy、Apply／Confirm、Active 軟刪、Unfrozen／Unused 硬刪示意，以及直接核准／送簽／簽核 callback 模擬。
- 簽核流程切換僅為 DEV 測試控制，不代表讀取了公司 Issue 設定。DataStamp 與狀態只在記憶體更新；不連資料庫、不跑 AutoLoader、不讀取匯入檔、不更新實際規則。

## DDL／metadata 狀態

- 來源程式引用 `TBLSYSFIELDCONVERTBASIS`，選單清冊記為 `tblSYSFieldConvertBasis`；repo 的 `database/reference`、`database/migrations` 沒有此表可核實的 Oracle DDL／字典 metadata／PostgreSQL CREATE-only。可見 Form/Core SQL 只能證明部分欄名與寫入方式，不足以還原長度、型別、NULL/default、PK／UK／FK、index 或 trigger。
- 桌機無可用的受保護 Oracle profile，本輪未 live 查 MESTEST。不得依 WinForms、Service、Core、DataSet 或 navigation catalog 猜 CREATE SQL。
- 家用端先唯讀檢查 YMES 全 schema、migration、indexes、grants、writers 及等價表。若需建立新表，先取得部署同版 Oracle DDL／metadata，再比較 PostgreSQL live schema，僅在確認不存在後評估 CREATE-only migration。

## 家用端 API／schema handoff

1. Pull 最新 main 後核對 `tblSYSFieldConvertBasis` 的真實 key、欄位型別／長度、IssueState 約束、DataStamp default、索引與 writer；確認大小寫及既有等價表。現有文件沒有可信 CREATE。
2. 查詢 API 對 DocumentField 做參數化搜尋與伺服器端狀態篩選；避免載入整表後在瀏覽器分頁。DocumentField 的大小寫／唯一性須以 catalog 確認。
3. Add／Edit／Copy 使用固定欄位 allowlist。Edit 僅允許 IssueState=0，使用 expected DataStamp 並在單一交易內核對 affected row；Add 以核實後的主鍵與 default 寫入 Unfrozen。
4. Approve 對接已授權的 Issue job；明確定義直接核准、送簽、核准、退回與狀態版本。不得把瀏覽器傳入的 IssueState 當作權限依據。
5. Delete 保留已確認的 Unfrozen／Unused 硬刪與 Active 軟刪契約，Pending 拒絕；對多選定義原子性或逐筆結果並記錄 actor。確認 runtime reference 與歷史資料保留要求。
6. AutoLoader runtime 是否只讀 Active 資料需與來源消費者及部署規則共同核對；若加上 IssueState 條件，記錄為安全修正並確認匯入相容性。

## 家用 DEV 畫面保護（2026-12-03）

預覽僅在開發版且開發區顯示；切帳號或離開開發區時還原合成資料、狀態、篩選、選取、編輯草稿與確認視窗。搜尋條件改變會清除選取並暫停操作，編輯與複製只接受可見的單一目標。合成列使用純量快照，避免對 Vue reactive 物件呼叫 `structuredClone`。

Approve 與刪除確認明列目標，並於確認前重驗所選資料、狀態及簽核流程設定；modal 開啟時背景 inert。Edit／Copy 的來源快照也會在保存前重驗，Apply 保持同一筆 Edit。此處只處理 DEV 記憶體資料，不代表正式批次交易、版本、簽核授權或來源主鍵已核實。

單元件 `vue-tsc --noEmit` 通過；隔離 app-browser 與獨立複審尚待完成。原生 DDL 缺件、正式 API、資料庫及 AutoLoader 執行皆未在本次處理。

## 家用端 app-browser 隔離測試（2026-12-03）

在禁止 API 的合成 Vue host 操作元件 SHA-256 `99b1a68936b50386c23cd40df48c551869f1855ad578efb913e3dc91ce1f9af1`：編輯 Unfrozen 欄名並複製為 `QA_COPY` 成功，Approve 確認顯示該目標與 Pending 流程，送簽後顯示 Pending 且 Delete 停用；Active 刪除確認顯示目標，執行後 Active 減少、Unused 增加。變更搜尋條件清空選取並停用操作，切換使用者回復初始假資料；離開 DEV 顯示限制。僅驗以上合成操作，未接正式 API、資料庫或 AutoLoader。

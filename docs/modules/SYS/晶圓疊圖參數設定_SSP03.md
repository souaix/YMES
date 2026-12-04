# 晶圓疊圖參數設定（SSP03）

## 2026-12-04 MESTEST 結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBL_BSYSMAPTPLDETAIL_AOI](../../../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBL_BSYSMAPTPLDETAIL_AOI_metadata.json) 的原生 TABLE DDL 與欄位、約束、索引、trigger、來源字元集字典；有可見 index 的表亦取得 INDEX DDL。`TBLRPTCATCHTABLE`／`TBLRPTCATCHTABLERELATION` 可見 index 為零，其他本批表各 1 個；本批無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。


## 復刻範圍與來源

- 清冊 FunctionNo `P_WAFERMAP MERGE PARAMETER`、FunctionKey `SSP03`，Form `frmMergeMAPParameter`。
- WinForms Form／inline Designer：`D:\iMES\CSiMES\IC_CP_PKG\MESWin_IC_CP_PKG\SYS\SS_P_WaferMAPMergeParameter\frmMergeMAPParameter.vb`。
- MAP 範本編輯 Form／inline Designer：同目錄 `frmMAPTemplateDef.vb`。
- Service：`D:\iMES\CSiMES\IC_CP_PKG\wsIC_CP_PKG\wsSYS\wsSYS.cs`，包含 `LoadMAPTemplate`、`DeleteMAPTemplate`、Text／Binary／AOI 新增編輯、`LoadParameter` 與 `UpdParameter` wrappers。
- Core：`D:\iMES\CSiMES\IC_CP_PKG\MEStc_IC_CP_PKG\tcSYS\clsSYSEng.cs` 負責模板查詢、明細載入及新增／刪除；`D:\iMES\CSiMES\IC_CP_PKG\MEStc_P_Basis_UPD\clsP_Basis_UPD.cs` 負責模板更新及具 DataStamp 條件的系統參數更新。
- 本桌機在 `D:\iMES` 找到上述同一份 MES 原始碼並以 Form、Service、Core 交叉核對；不是因缺來源而推測畫面。

## WinForms 行為

### 疊圖與 CP File Service 參數

Form 載入 `wsSYS.LoadParameter`，依 `ParameterNo` 對應欄位。可編輯的範圍包含：

- File Service：`FileServiceType_CP`、`FileServiceHost_CP`、`FileServicePort_CP`、`FileServiceUserName_CP`、`FileServicePassword_CP`。
- Golden／Bump／UF 檔案路徑及檔名樣板：`GoldenMAPPathPatten`、`GoldenMAPPathPatten_BK`、`BumpMAPPathPatten`、`BumpMAPPathPatten_BK`、`MergeUFMAPPathPatten`、`GoldenMAPFilePatten`、`BumpMAPFilePatten`、`UFMAPFilePatten`。
- Lot 建立／合併行為：`P_LOTCREATE_MERGE_UFMAP`、`P_StorageMergeSourceMAP`、`P_UploadMergedMAP`、`P_MergedMAPPathPatten`、`P_MergedMAPFilePatten`。

`Apply`／`Confirm` 只送有變更的參數，包含舊 `DataStamp`；Core 以 `ParameterNo` 與舊 `DataStamp` 更新單筆並遞增版本，預期每筆各影響一列。Service 另寫事件記錄。舊 Core 以字串組 SQL，正式 API 應固定 allowlist、參數化並以單一交易處理批次及回報版本衝突。

舊程式將 `FileServicePassword_CP` 的 Base64 解碼後放進密碼遮罩輸入框，儲存時再 Base64 編碼。Base64 可逆，並非加密。此 Vue DEV 只用遮罩假值，空白表示不變；正式 API 不得回傳既有密碼或將它寫入一般參數回應，應採 write-only 更新並放在 server protected secret storage。瀏覽器不連 File Service，不操作遠端路徑或 MAP 檔案。

### MAP 範本查詢與維護

- 查詢條件：`MAPTemplateNo` prefix、可選 `MAPType`、可選 CreateDate 起迄；Form 以 checkbox 決定是否送條件，日期控制預設近期範圍。結果按範本編號排序。
- 清單操作：選一筆可 Edit／Copy；可多選後確認 Delete。新增及複製會開啟型別專用編輯頁。
- 型別：來源編輯器明確處理 `1 Bump MAP`（Text）、`2 Standard MAP`（Binary）、`3 Probed MAP`（Binary）、`6 AOI MAP`。Core 在沒有指定 MAPType 時，預設查 1、2、3、6；另有 `blnSSP03=true` 查 4、5 的程式分支，但此 Form 沒有傳該旗標。查詢型別選項由部署端 ValueList 提供；本 DEV 以數值代碼呈現，不假設完整 ValueList。
- Text 明細必填欄位包含 HeaderSplitSymbol、LotNo／WaferID／Notch／X／Y 欄名、MAP prefix、正數 DieTextLength、Dummy／Marking die symbol；Good／Scrap symbol 為附加欄位。
- Standard／Probed Binary 明細包含 LotNo、WaferID、SlotNo 的 start position、data length、data type，另有可選 Test／Pass／Fail dice 欄位。編碼與其他代碼欄以部署 ValueList 為準。
- AOI 明細包含 HeaderSplitSymbol、Equipment／Component／TestTime 欄名、資料起始列，以及 X／Y／Bin 欄索引。起始列及索引範圍為 1–999，三個索引不可重複；Equipment／Component／TestTime 欄名不可含逗號。
- Core Delete 逐一刪除 Basis、Text Detail、Binary Detail、AOI Detail，未做 runtime 引用檢查。正式端需確認 transaction 與既有 WPP06／WPP07／其他 consumer 的引用後再定義刪除策略，不可直接接受任意刪除。

## Vue DEV

- 元件：`web/src/components/WaferMapMergeParameterDevPreview.vue`，由 App 的 `function:SYS:P_WAFERMAP MERGE PARAMETER` route key 開啟。
- 兩個頁籤：File Service／疊圖參數與 MAP 範本。假資料包含遮罩憑證、參數 DataStamp、四類範本、條件查詢、排序、多選、Add／Edit／Copy／Delete、型別欄位驗證及操作摘要。
- 參數 Apply／Confirm 只在頁面記憶體更新合成值及 DataStamp；範本編輯亦只更新合成資料。沒有連 Oracle／PostgreSQL／File Service，沒有讀寫檔案、上傳／下載或執行疊圖。沒有載入真實參數或 secret。

## DDL／metadata

- `tblSYSParameter` 沿用 repo 已有的 MESTEST source DDL／indexes：`database/reference/mestest_wip_wp208_source_ddl.sql`、`mestest_wip_wp208_source_indexes.sql`；該 reference 顯示 `ParameterNo` 為主鍵。無新表需求。
- `tbl_BSYSMAPTemplateBasis`、`tbl_BSYSMAPTemplateDetail`、`tbl_BSYSMAPTemplateDetailB` 沿用 WPP07 的 MESTEST DDL／metadata 及 CREATE-only/migration references：`database/reference/mestest_wip_wpp07_bump_map_source_ddl.sql`、`mestest_wip_wpp07_bump_map_metadata.txt`、`mestest_wip_wpp07_bump_map_create.sql`、`database/migrations/0145_wpp07_bump_map_tables.sql`。不重複建立或擴寫這三張既有 reference。
- Core／Service 明確引用 `tbl_BSYSMAPTPLDetail_AOI`，但 repo 和 WPP07 snapshot 沒有該表原生 DDL／metadata／CREATE-only。桌機沒有可用的受保護 Oracle profile，本輪未 live 查 MESTEST；不依程式欄位猜 CREATE。
- 家用端先查 YMES 所有 schema、migrations、權限與 writers：已存在的表沿用；只有取得部署同版 AOI 原生 DDL／metadata，並確認 live schema 缺表後，才評估 CREATE-only migration。Oracle 參照不可當成可直接套用的 PostgreSQL migration。

## 家用端 API／schema handoff

1. Settings API 僅允許 SSP03 所需 `ParameterNo`，使用參數化 SQL與 expected `DataStamp`；一次批次放在交易內並回報逐筆版本衝突。不要暴露整張 `tblSYSParameter`。
2. `FileServicePassword_CP` 不提供讀取 endpoint 或回傳原始／Base64 值；變更採 write-only secret API，保存在受保護 server storage，事件與一般 log 只記欄位識別，不記值。
3. MAP 範本 API 以明確型別 allowlist 對應 Basis、Text、Binary、AOI 明細；Add／Edit／Copy／Delete 維持主檔與明細的同一交易。Delete 前核對 WPP06／WPP07 等引用及正式保留規則。
4. 取得 AOI 同版原生 DDL 前，不建立 AOI PostgreSQL schema。先查 live PostgreSQL 等價表、權限與 migration history，避免重複建表或暴露未授權設定。
5. SSP03 是設定管理；MAP 實際解析、檔案傳輸、合併及產檔由受控 server runtime 負責，不由瀏覽器呼叫 File Service 或存取 server path。

## 家用 DEV 畫面保護（2026-12-03）

頁面僅在開發版且開發區顯示。切換帳號或環境時還原合成參數、範本、查詢、選取與對話框，並清除密碼草稿；切離參數頁籤或卸載時也清除密碼草稿，密碼不寫入操作紀錄。

範本查詢條件變更時清選取並暫停舊結果操作；啟用日期需有效，兩端啟用時需按順序，失敗清空結果。編輯／複製採純量深快照與來源重驗，Apply 後固定為同筆 Edit；新增後不選取篩選外的資料。刪除視窗列出目標並以快照重驗，視窗開啟時背景 inert。數值型範例欄位只接受安全整數與畫面標示範圍；這是 DEV 限制，不宣稱完整原生規則。

單元件 `vue-tsc --noEmit` 通過；隔離 app-browser 及獨立複審尚待完成。正式 API、DDL／欄位權限、密碼保存、資料庫和 File Service 均未驗證或操作。

## 家用端 app-browser 隔離測試（2026-12-03）

在禁止 API 的合成 Vue host 測試元件 SHA-256 `934274c3f0b0fb5cf2a06a0544eb8d6e7a81dd755218879d861183636a10452a`：密碼欄輸入測試字串後切換使用者，變更計數回 0；編輯 Bump 範本的 LotNoColName 為 `QA_LOT` 後儲存，再複製時同欄保留，Apply 後切為編輯且範本代碼鎖定。刪除確認顯示複製範本目標，取消後修改查詢前綴會清選取並停用操作；離開 DEV 僅顯示限制。僅驗上述合成操作，未連正式 API、資料庫、檔案服務或實際 MAP。

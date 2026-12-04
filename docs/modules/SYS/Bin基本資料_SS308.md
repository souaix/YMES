# SYS SS308 Bin 基本資料（BIN BASIS）

## 2026-12-04 MESTEST 指定範圍 metadata 補查

- 以下僅為 MESTEST 可見範圍中各連結標示的查詢項目；未讀業務列，未執行 DDL／DML，本批未取 table DDL。其中 `TBLWIPLABELPRINTLOG` 與 `BKTBLWIPGOODBINSTATE`／`BKTBLWIPTEMP_SAMPLEBIN` 沿用既有字典及 PG CREATE-only，未取得 Oracle 原生 table DDL。部署版一致性及未列出的結構、行為、交易和授權契約仍待核；歷史缺件敘述記錄當時狀態。
- `BKTBLWIPGOODBINSTATE`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPGOODBINSTATE_columns_metadata.json)、[default](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPGOODBINSTATE_defaults_metadata.json)、[trigger](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPGOODBINSTATE_triggers_metadata.json)。
- `BKTBLWIPTEMP_SAMPLEBIN`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPTEMP_SAMPLEBIN_columns_metadata.json)、[default](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPTEMP_SAMPLEBIN_defaults_metadata.json)、[trigger](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPTEMP_SAMPLEBIN_triggers_metadata.json)。


## 2026-12-04 MESTEST 既有表 metadata 補查

- 唯讀查詢 MESTEST 可見範圍，已補 [TBLWIPTEMP_SAMPLEBIN](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPTEMP_SAMPLEBIN_metadata.json) 的欄位與長度語意、constraints、索引、trigger 狀態及來源字元集；沿用既有 table DDL，本次 TABLE DDL 標記 SKIPPED。未讀業務列、未執行 DDL／DML；部署版本一致性與其他行為、授權及交易契約仍待核。下方歷史缺件敘述記錄當時狀態。


## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLSYSTABLEDESC](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSTABLEDESC_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 真 MVC 唯讀候選（2026-12-03）

- `src/YMes.Api/Systems/BinReadController.cs`、`BinRead.cs`、`PostgresBinReadSource.cs` 將既有隔離候選的七欄固定 SQL 與 Npgsql 唯讀交易帶入候選 `GET /api/sys/bins`，按 BinOrder 升冪、NULL 最後、BinNo C 排序作穩定次序；參數化 BinNo 字面搜尋，頁碼 1–100000、每頁 1–100。沒有回傳總筆數，排序同值／NULL、大小寫、UTF-16 與 Oracle BYTE 語意及 UI 正式契約仍須確認。
- 缺伺服器身分回 401，缺 gate／source 回 503，拒絕授權回 403；沒有改 Program、註冊 gate／source、授權、連正式資料庫或部署。Bool gate 無資料列範圍，正式接線須證明 SS308 完整資料範圍，否則應在 SQL 加入可信 scope；不能以測試 gate 代替正式授權。
- 既有 `MapControllers` 若部署含此 controller 的組件會自動發現路由；repo 搜尋未見既有同名 Bin 主檔 controller，其他功能仍有獨立讀取同一 `tblsysbin` 的查詢。已登入但未配置 gate/source 的新路由回 503；接線前仍須核所有消費者及正式契約，本頁 DEV 尚未接新 API。
- `tests/isolated/ss308-read-http-pg` 以真 MVC、假身分／gate、測試 role 與專屬 PG14 合成資料通過 22 項：fail closed、七欄／NULL／時間、排序及同序分頁、字面與 Unicode 搜尋、DataStamp NaN、無寫路由、撤 SELECT 與預先取消。叢集核對身分後已清理、15581 無 listener；手工合成 schema 與 source link 不證明正式 schema、DLL byte 或真 Cookie／Function／資料 ACL。
- 本次沒有實作 Bin 新增／刪除、動態欄位 DDL、引用／使用量檢查或 UI 接線；其他 NaN、查詢執行中取消、跨頁併發與效能、其他 locale、Oracle 等價性及正式資料仍未驗。

## 2026-12-03 隔離唯讀 adapter

- `tests/isolated/ss308-bin-read/PostgresSource.cs` 加入未註冊的固定七欄 PostgreSQL 唯讀交易與欄位映射；不接正式 route 或資料庫，不執行 Bin 動態欄位、新增／刪除或授權。原 fake handler／command 測試 27 項重新通過。
- 一次性本機 PG14.25／C locale 的手工參考 schema 與合成資料驗真 adapter 16 項通過：BinOrder／同值排序及 NULL、字面搜尋、中文與 emoji、DataStamp NaN 失敗不回 0、分頁、取消及測試 role 無 SELECT 回 503；詳 `tests/isolated/ss308-bin-read-pg/README.md`。僅測預先取消，沒有測 SQL 執行中取消；其他數值欄 NaN、其他 collation、跨頁並發與效能未驗。
- QA 叢集 `7714867814932313108` 已核身分／路徑／DB／port 後停止，合成資料與一次性憑證已清，15578 無 listener。假 gate 不代表真登入、SS308 Function／資料範圍或正式 DB 權限；先前 app SELECT 為歷史盤點，不代表用戶獲授權。真 HTTP、原生排序／搜尋與新增刪除跨表交易仍待核。

## 家用端隔離 PostgreSQL 查詢測試（2026-12-02）

未接線候選 `Candidate.cs` SHA-256 `12af24853c2b1c3e169510132aa347cbceec98abc8227edcfb401139bd065e04` 的 `BinCommand`，以實際 Npgsql 和僅監聽 `127.0.0.1:15536` 的本機 disposable PostgreSQL 14.25 執行 13 項合成資料檢查：百分號／底線／反斜線及類 SQL 輸入的字面搜尋、ASCII 大小寫、重音字元／中文／emoji 精確搜尋、BinOrder 同值的 C 排序及 NULL 最後、分頁，以及 nullable／decimal／timestamp(0) 欄位映射。測試叢集 `lc_ctype=C` 下 `upper('é')` 不等於 `É`；Unicode 大小寫取決於資料庫 locale，不能推定 Oracle 或正式環境行為。

本輪未連正式資料庫、註冊 API 或測真實 HTTP、使用者身份／Function ACL／資料範圍、併發／timeout 或 numeric NaN。測後核對叢集身分並停機，合成資料及臨時憑證已刪除、15536 無 listener；測試 harness 留於 `.tools/ss308-bin-read-pgqa/`。此測試不代替正式整合或授權驗收。

## 0152 Sample Bin 單表正式建置（2026-12-02）

0152 遠端 runner 成功並通過 postverify：`"YMES".tblwiptemp_samplebin` 已建立 13 欄及 8 個 default，0 constraint／index，app 無權限，四容器 ID／健康不變；不得重跑。備份 `/opt/ymes/backups/ymes-before-ss308-0152-VBxs3hLP.dump` SHA-256 `22bdd3bbeedb13e0d4106834a3de8fc96c196d557337ed221fd4fe2d270ad201` 已完整讀取及 hash 驗證，**尚未還原演練**。原生來源一個 nonunique index 的名稱及欄位仍待公司補充；正式 API 未開通，不可因建表開放。

依 WP201 原生 CREATE／PG CREATE-only 準備 `database/migrations/0152_ss308_temp_sample_bin.sql`，只建 `"YMES".tblwiptemp_samplebin`：13 欄全可 NULL，`bin1`–`bin8` DEFAULT 0，不授予 app、不重建其他表。來源註記一個 nonunique index 但缺名稱及欄位，因此候選不臆造該索引；待公司補來源後再處理。rollback 刻意拒絕自動刪表。專用發行候選位於家用 `.tools/ss308-0152-release-review`。

正式套用前，本機隔離 PG 14.25 以只替換三項叢集識別的副本測試正常前置／建表／後檢、錯目標、名稱碰撞、異常 ACL 回滾、意外授權與非空拒絕，另以合成列驗證八個 defaults 為 0、其餘五欄為 NULL；原表索引仍待確認，來源 BYTE／CHAR 與字元集同樣待核。正式 Bin 數量／引用模型、跨表交易與權限尚未完成。

## 家用端隔離 app-browser 驗證（2026-12-02）

使用隔離 5284 入口載入真實 SS308 元件，以合成資料操作：選取 `BIN01` 後搜尋 `SAMPLE` 並按查詢，選取數歸零；多選 `BIN01`／`GOOD_A` 後，刪除確認列出順序與引用數，並取消；減選 `GOOD_A` 後複製 `BIN01` 為 `QA_BIN`，Apply 成功，重複 Apply 被拒絕；切換使用者會關窗並重置資料，切離 DEV 後預覽受閘門限制。

本次僅驗證指定合成互動；刪除真正執行時的數量／引用阻擋、逐筆成功及部分失敗等分支尚未測試，正式 API、資料庫 DDL、權限及跨表交易也尚未完成或驗證。此次未連正式 API 或資料庫。

## 家用端 PostgreSQL 唯讀盤點（2026-12-02）

家用端以 PPK／SSH 查 `ymes` 全 schema catalog，核實叢集識別並使用唯讀交易；未查業務列、未修改遠端。`"YMES".tblsysbin` 已存在、owner `postgres`、7 欄、PK `(binno)` 且僅 PK index；`binorder numeric(3,0) DEFAULT 99`、`datastamp numeric(11,0) DEFAULT 0` 均可 NULL，建立／修改日期為 `timestamp(0)`，其餘欄位／nullable 與已交 dictionary 重建的 PG reference 外觀相符。未見自身 FK、指向本表的 catalog FK 或非系統 trigger；這不代表程式層沒有引用。`ymes_app` 有表級及欄級 SELECT，無表級 INSERT／UPDATE／DELETE，7 欄亦無欄級 INSERT／UPDATE。不得重建此表或直接擴權；Oracle BYTE 長度與 PG 字元長度不等同。

0152 套用前，以全 schema 同名／去底線別名比對 Core 標準 19 張 Bin 數量表，有 7 張 relation 已存在：`tblinvfgdinbin`、`tblinvscrinfailbin`、`tblinvscrinventoryfailbin`、`tblinvwip_failbin`、`tblwipgoodbinstate`、`tblwipmergecontent_bin`、`tblwipsplitcontent_bin`；當時其餘 12 張未找到，其中 `tblwiptemp_samplebin` 現已由 0152 建立。上述原有 7 張 owner 均為 postgres，app 的 SELECT 僅有 `tblinvscrinfailbin`、`tblinvwip_failbin`、`tblwipgoodbinstate` 為 true，其餘為 false，七張的表級 INSERT／UPDATE／DELETE 均為 false。此為 relation／table ACL 快照，不代表已核對每個動態 Bin 欄位或欄級權限。

條件啟用的 `tblwipinvinventory_corr`、`tblsystabledesc` 和九張固定引用檢查表均無同名／去底線別名 relation。**不能因缺表或未查到 FK 就略過 Bin 使用量／引用檢查，亦不能直接重播原系統逐表 ALTER／DROP。** 來源 `TBLSYSBIN` 與 `TBLPRDFTPROGRAMBIN` DDL 已在 `mestest_prd_bin_source_ddl.sql`；缺表中的 `tblwiptemp_samplebin`、`tblprdeqcsamplerule`、`tblprdeqcsamplerulebin`、`tblprdftprogramswbin` 也已有對應 source 參考，均不重索已交 DDL。其餘來源缺件列公司待辦。正式新增／刪除 API、完整引用／數量模型及交易尚未完成。

0152 前標準 12 張缺表進一步比對來源：其中 `bktblinvfgdinbin`、`bktblinvscrinfailbin`、`tblwipcont_bin`、`tblwipcont_rtbin`、`tblwipcont_samplebin`、`tblwiperfbindata`、`tblwipfailbinstate`、`tblwippackinglist_bin`、`tblwipreleaselogbin` 在 repo reference SQL／TXT／MD 未找到同名來源，已請公司補部署同版原生 DDL／dictionary。`bktblwipgoodbinstate`／`bktblwiptemp_samplebin` 已有 WP916 dictionary 欄位／P-U-R constraint／索引欄位與 CREATE-only；尚缺 trigger、default、來源字元集／完整 BYTE 語意、啟用及同版對照，不能把 snapshot 未列視為不存在。`tblwiptemp_samplebin` 已由 0152 建立，WP201 原生 CREATE 記載一個非唯一索引但未載名稱／欄位；請補**原表**索引資料及同版對照，不得借用 BK 表索引推定。這三張既有來源不重索，兩張 BK 資訊不足期間不建立表。

## 狀態與範圍

- FunctionKey：SS308；FunctionNo：BIN BASIS；畫面鍵：function:SYS:BIN BASIS。
- 已核對原生 Form／Def、Standard 與 Customer Production Service、Core，並完成 Vue DEV 假資料互動。
- 公司端只做來源檢閱與 DEV；未連 YMES PostgreSQL、未做 migration/schema、正式 API 或部署。
- 桌機沒有受保護 Oracle profile，這次未 live 查 MESTEST。沿用 repo 已存的 Bin source DDL／CREATE-only reference；該 source DDL 是依 MESTEST dictionary 重建，因 GET_DDL 曾遇 ORA-03135／ORA-12571，不能視為本輪完整即時 metadata。

## 原生 Form／Designer

來源：

- D:\iMES\CSiMES\STD\MESWin\SYS\SS_BinBasis\frmBinBasis.vb
- D:\iMES\CSiMES\STD\MESWin\SYS\SS_BinBasis\frmBinBasisDef.vb
- Form 與 Designer 都內嵌於 .vb，沒有獨立 .Designer.vb。
- Service：STD\MESws_STD\wsSTD\wsSYS\wsSYS.cs；Customer\Production 同區段的 Bin 方法逐段比對一致。
- Core：STD\MESkc\kcSYS\clsSYSEng.cs、STD\MESkc\kcBasis_UPD\clsBasis_UPD.cs。

### 清單與編輯視窗

- Form 設定查詢欄位 BINNO，呼叫 LoadBin；資料在 Form 端依 BinOrder 排序。Grid 顯示 BinNo、BinOrder 與建立／修改者及日期，DataStamp 隱藏；GroupByBox 隱藏。
- 主畫面按鈕為 Add、Del、Copy、Close，另沿用基底查詢操作。雖 DefMode 有 Edit 分支，主畫面沒有 Edit 按鈕，也沒有呼叫 Edit Service。
- Copy 將來源 BinNo、BinOrder 預填入 Def；BinNo 可改，新增時使用目前登入者與現在時間。
- Def 欄位為 BinNo、BinOrder。BinOrder NumericUpDown 範圍 0–999、預設 1；資料庫預設值為 99，但 Form 會明確送出控制項值。
- BinNo 離開欄位轉大寫。Form 要求必填、首字元為字母、不可為 N/A 或含空白，長度最多 10；其他字元檢查限字母、數字與底線。程式中「長度小於 10」訊息與實際 `> 10` 守門不一致，所以 10 碼可通過。
- Apply 執行新增後保留 Def 視窗；Confirm 儲存後關閉。兩者均可在 Add／Copy 使用。沒有主檔 Edit。
- Delete 先確認，再依選取列逐筆呼叫；遇第一筆失敗即停止，不會回復前面已刪除的列。若沒有多選，會選取目前 ActiveRow。

## Service／Core 行為

- Service：LoadBin 讀取 BinNo 與 Additional 條件後呼叫 clsSYSEng.LoadBin。AddBin_ReturnBinErrorLog 解析必填 BinNo／BinOrder，呼叫 clsBasis_UPD.AddBin，傳入登入者、時間及 BinErrorLog；DelBin_ReturnBinErrorLog 呼叫 clsSYSEng.DelBin。
- Standard 與 Customer Production 的 LoadBin、AddBin、AddBin_ReturnBinErrorLog、DelBin、DelBin_ReturnBinErrorLog 區段一致。
- Core LoadBin 從 TBLSYSBIN 取資料；Form 對結果依 BinOrder 排序。API 不應接受任意 AdditionalXml 作為 SQL 條件。
- Core 新增先插入 TBLSYSBIN，再嘗試在標準 19 張既有資料表新增 Bin 數量欄及 TBLSYSTABLEDESC 欄位字典；啟用 IC_FT_PKG 時再包含 tblWIPINVInventory_CORR。特殊欄位包含 RT+BinNo、OBinNo、FromBinNo／ToBinNo。各表 schema 變更分開 try/catch，可能部分成功、部分失敗而主 Bin 已新增；IC_FT 分支另有空 catch。
- Core 刪除先檢查 19 個 Bin 數量欄位（IC_FT 分支可含 tblWIPINVInventory_CORR）是否有大於 0，再檢查固定引用：tblPRDAutoSplitBin、tblPRDEQCSampleRule、tblPRDEQCSampleRuleBin、tblPRDFTProgramBin、tblPRDFTProgramSWBin、tblPRDPKGBinProfileBin、tblWIPCont_SorterMergeLot、tblWIPCorRelationDetail、tblWIPEQPSorterBin。任何正數或引用都拒絕刪除。
- 通過使用量／引用檢查後，Core 先刪除 TBLSYSBIN，再逐表移除 Bin 動態欄及 TBLSYSTABLEDESC 欄位紀錄。單表 schema 失敗會寫入 BinErrorLog 後繼續，主檔列已刪除且其餘表可能仍留動態欄；Service/Core 仍回 success，Form 有 error log 與沒有 error log 時都顯示相同成功訊息。
- Service 只解析 BinNo／BinOrder，沒有為動態 SQL identifier 做同等的 BinNo 字元白名單或長度驗證。正式 API 必須在 server 端驗證，不能把舊 Form 驗證當成安全邊界。

### Core 動態欄位目標

標準 19 張：BKtblINVFGDINBin、BKtblINVSCRINFailBin、BKtblWIPGoodBinState、BKtblWIPTemp_SampleBin、tblINVFGDINBin、tblINVSCRINFailBin、tblINVSCRInventoryFailBin、tblINVWip_FailBin、tblWIPCont_Bin、tblWIPCont_RTBin、tblWIPCont_SampleBin、tblWIPERFBinData、tblWIPFailBinState、tblWIPGoodBinState、tblWIPMergeContent_Bin、tblWIPPackingList_Bin、tblWIPReleaseLogBin、tblWIPSplitContent_Bin、tblWIPTemp_SampleBin。啟用 IC_FT_PKG 時額外目標 tblWIPINVInventory_CORR。

## DDL／metadata

- Repo reference：database/reference/mestest_prd_bin_source_ddl.sql 與 database/reference/mestest_prd_bin_create.sql。source reference 含 MESTEST.TBLSYSBIN 欄位、PK 與 TBLPRDFTPROGRAMBIN 的 reference DDL；PG CREATE-only 也包含兩張表，並註明 Oracle BYTE 與 PostgreSQL 字元長度差異。
- 可由既有 source reference 確認 TBLSYSBIN：BinNo VARCHAR2(10 BYTE) NOT NULL PK、BinOrder NUMBER(3,0) DEFAULT 99、DataStamp NUMBER(11,0) DEFAULT 0、Creator／Reviser VARCHAR2(10 BYTE)、CreateDate／ReviseDate DATE。Dictionary reference 記錄只有 PK index，沒有 FK／trigger；但 GET_DDL 失敗，且本輪無法重新查完整 dictionary，家用端仍須以部署版 catalog 驗證。
- source DDL 不包含 Core 逐筆動態增刪的 19／20 張資料表欄位定義；不要從這份 Bin DDL 推造那些既有表的 CREATE 或 migration。

## Vue DEV

- 元件：web/src/components/SystemBinBasisDevPreview.vue；App 入口 function:SYS:BIN BASIS。
- 假資料只存在瀏覽器記憶體。提供 BinNo 搜尋、BinOrder 排序、新增／複製、Apply／Confirm、勾選多筆刪除與逐筆停止、操作記錄。使用量及引用用合成資料呈現刪除守門。
- 新增／刪除只在本地模擬 19／20 表連動提示；不呼叫 Service、Oracle、PostgreSQL，也不執行 DDL。DEV 驗證採明確 ASCII 字母／數字／底線和 10 字上限，供動態 identifier 安全參考；與來源 `Char.IsLetter` 對部分非 ASCII 字母的細節可能不同。

## 家用端 API／schema handoff

1. Pull 最新 main 後唯讀檢查 YMES catalog、migrations、grants 與部署版 TBLSYSBIN；比對欄位型別、字元／byte 長度、NULL／default、PK／index／FK／trigger。若 relation 已存在，不重建；source DDL reference 僅供比對。
2. 固定 API：GET Bin 清單／BinNo 搜尋（伺服器排序 BinOrder）；POST 僅收 BinNo、BinOrder，actor 與時間從登入 session／server clock 取得；DELETE 接收 BinNo key 或有上限的 key 清單，回傳逐筆結果。沒有來源 Edit 動作，不新增未有的編輯契約。拒絕任意 SQL、AdditionalXml、table／column name。
3. Server 驗證 BinNo 必填、最多 10 個可接受的 ASCII identifier 字元且首字元為字母、拒絕 N/A／空白；BinOrder 為 0–999 整數；主鍵重複回 409。若 YMES 字元長度與 Oracle BYTE 長度不同，以部署版契約為準並明確測量。
4. Delete 前核對所有既有 Bin 數量及來源列列出的九類固定引用；不得只查 UI 選中的表。家用端須用實際 deployed schema 驗證表／欄位是否存在及引用語意。若有使用量或引用，回 409 並列出阻擋來源。
5. 不直接照搬 Oracle Core 對 19／20 張表逐欄 ALTER／DROP 的非原子流程。先盤點 YMES 目前如何保存 Good／Fail／Sample／Split／Merge／Inventory Bin 數量與歷史；維持 BinNo 業務契約，選擇能原子維護既有 YMES 模型的實作。若須 schema 變更，migration／rollback 由家用端依 live catalog 與完整資料表 DDL 編寫，逐表檢查既有資料，不依本文件猜建表。
6. Add/Delete 應使用 transaction／一致性檢查，避免舊 Service 對部分 DDL 失敗仍回 success 的結果。提供清楚的 per-item error／引用原因；actor／時間由 server 寫入。公司端未連 PostgreSQL、未實作或驗收正式 API/schema。

## 家用端隔離唯讀候選（2026-12-02）

`tests/isolated/ss308-bin-read` 提供未接正式路由的七欄固定只讀查詢候選：字面參數搜尋、依 BinOrder 排序（NULL 置後及 BinNo 同序次序為候選選擇）、分頁及假權限失敗不查資料。27 項合成 handler／Npgsql command 檢查通過，沒有正式 DB／憑證、HTTP listener、授權或 schema 修改。

獨立靜態複審候選 `Candidate.cs` SHA-256 `12af24853c2b1c3e169510132aa347cbceec98abc8227edcfb401139bd065e04`／測試 `Program.cs` SHA-256 `aeae2af9fc152ed88f55f253218a9e2b15daa53115bf1568a12948e993492ea5`：假 ACL 拒絕／異常時不讀 source，UTF-16／輸入與 offset 上界、固定參數 SQL、NULL DTO 及候選排序意圖未見阻擋；此為靜態複審，未證明 PostgreSQL 執行或正式權限。

後續真 adapter 的隔離 PostgreSQL 測試見本文件頂端；仍須確認原生搜尋／排序差異、正式登入、Function ACL 與資料範圍，不得把假授權或既有 app SELECT 當成正式 API 授權。詳細範圍見候選 README。

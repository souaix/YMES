# Bump MAP 疊圖作業（WPP07）

## 範圍與已核來源

- 清冊：`P_BUMP MAP MERGE`／Bump MAP疊圖作業，FunctionKey `WPP07`，分類「芯片測試生產管理」；inventory 的 `IssueTable` 為空。
- Form 與 inline Designer：`D:\iMES\CSiMES\IC_CP_PKG\MESWin_IC_CP_PKG\WIP\WP_P_MergeStandardMAP\frmMergeStandardMAP.vb`。MAP 檢視子窗：同目錄 `frmMergeStandardMAP_Viewer.vb` 與 `.Designer.vb`。
- Service：`D:\iMES\CSiMES\IC_CP_PKG\wsIC_CP_PKG\wsWIP\wsWIP.cs`（`LoadBumpMapMergeState`、`AddBumpMAPMergeStateAndLog`）；同專案 `wsPRD\wsPRD.cs`（`LoadMergeMAPRule`／`LoadMergeMAPRuleDetail`）；`wsSYS\wsSYS.cs`（`LoadMAPTemplateDetail`／`LoadMAPTemplateDetailB`）。
- Core：`D:\iMES\CSiMES\IC_CP_PKG\MEStc_IC_CP_PKG\tcWIP\clsLot.cs`（疊圖檔案／狀態／歷程與 component update）；`tcPRD\clsProduct.cs`、`tcSYS\clsSYSEng.cs`（規則與模板查詢）。共同 Lot、ComponentState、ComponentBasis 來源沿用既有 WinForms／Core 與 repository references。
- MAP engine：Form 實際引用 `D:\iMES\CSiMES\IC_CP_PKG\MESWin_IC_CP_PKG\COM\COM_WaferMAPLib\clsMergeMAPHandler.vb`，呼叫 `RenderTextWaferMAP`、`RotateWaferMAP`、`MergeTextWaferMAP_To_TSKMAP`，並使用規則比對與檔名樣板方法。它會驗證文字 MAP header／WaferLot／WaferID／方向／die grid 尺寸，依模板與 Merge Rule 寫入 TSK binary MAP；這不是 WPP06 的 `iMES_Service\iMESWaferMAPLib` parser。
- CP File Service：Form 從 `wsSYS.LoadParameter` 讀 `FileServiceType_CP`、Host、User、Password、Port 和 MAP 路徑樣板；`FTP` 對應 `FileHandlerType.FTP=0`，其餘類型指定 SFTP，接著用 `COM_FileAccessLib.clsFileProvider.CreateHandler`、`IFileManager.LogOn` 與檔案操作介面。provider 在 `D:\iMES\CSiMES\STD\MESWin\COM\COM_FileAccessLib\FTP\clsFileProvider.vb`，FTP／SFTP handler 與介面在同目錄。桌機只追蹤程式契約，沒有設定或連線 FTP(S)，也沒有把系統參數或憑證寫入文件。

## WinForms 流程

1. 使用者輸入 LotNo 後按 Enter。Form 載入 Lot／MO／產品／CustomerLot／OP／目前及系統數量；先檢查 `Status in (0,1,2,3,4,5)`，再另檢查第一筆 `LotState` 不可為 0。此處來源使用兩個欄位判斷；正式端須依實際 Core 回傳契約核實，不能把兩欄視為同一欄。
2. 查產品／版本對應 Golden MAP、CustomerLot 的 Bump MAP、Lot 的 ComponentState 及 ComponentBasis，依 Component 對應 WaferLot／WaferID，並查目前合併狀態。Bump MAP 檔不存在的元件列灰階、不可勾選；全選只選可用 Bump MAP 的列。
3. 取得 IssueState=2 核准 Merge MAP Rule，按下列優先序比對：Customer／ProductType／Product／Version 完全相符、同前三欄且 Version=`*`、同 Customer／ProductType 且 Product／Version=`*`、同 Customer 且後三欄=`*`、全部為 `*`。VendorNo 與 OPNo 在此 Form 固定查 `N/A`。再載入 Source／Reference MAP Template Detail、DetailB、Merge Rule Detail／Sub。
4. 手動 MergeMAP 要求至少一筆選取、每筆有 Bump MAP、Golden MAP 可用、非已凍結狀態，且兩份 Template 與兩份 Merge Rule Detail 均有資料。檔案流程依序下載 Golden/Bump MAP、解析與比對 WaferLot／WaferID、WaferFlat 方向及 X/Y 尺寸、依模板／規則疊圖產生 UFMAP、上傳並確認檔案存在，再新增現況與歷程、更新 `TBLWIPCOMPONENTBASIS.P_BUMPMERGESTATUS=1`。
5. UndoFrozen 只接受所有選取列均為 `FreezingStatus=1`；Core 將現況更新為 0，重建現況／歷程並把 component 的 `P_BumpMergeStatus` 設為 0。現有 UFMAP 檔案不會因解除凍結而刪除。
6. Grid 可查看已存在的 UFMAP 結果；上方「查看 MAP」預覽 Golden MAP。狀態包括 Bump MAP 檔案存在與否、UFMAP 未疊圖／已疊圖／檔案不存在、Merge／Freezing 狀態與時間。

Form 還有 `pMergeMAPMode=1` 的自動疊圖入口：由上游傳入 Lot、元件、數量及產品資料，載入後自動呼叫 Merge；已凍結資料被當成自動模式成功略過，完成後關閉並回傳產品號。本次 DEV 對應清冊手動選單，未接上游自動呼叫者。

## Vue DEV 原型

- 元件 `web/src/components/WipBumpMapMerge.vue`，fallback menu 分類「芯片測試生產管理」，路徑 `/YMES/WIP/BumpMapMerge`。FunctionNo／FunctionKey 沿用清冊 `P_BUMP MAP MERGE`／`WPP07`。
- DEV 假資料可載入生產批、查看 Lot／MO／產品／CustomerLot／OP／數量、顯示規則與模板、逐列／全部選取可用 Bump MAP、查看 Golden／UFMAP 示意圖、模擬 Merge 進度及解除凍結；選取中的 Queue、缺 Golden、缺 Bump、無規則、已凍結等錯誤會呈現。
- 二進位 MAP 解析／旋轉／座標比對、FTP/檔案服務下載上傳及真實 COM 產檔未在瀏覽器執行。DEV 只在記憶體內產生狀態／歷程示意，不讀寫 FTP、Oracle、YMES PostgreSQL 或真實檔案；不代表正式疊圖結果。

## DDL／metadata 狀態

- 已有 Oracle source DDL 與 PostgreSQL CREATE-only：`TBL_BPRDMERGEMAPRULE`、`TBL_BPRDMERGEMAPRULEDETAIL`、`TBL_BPRDMERGEMAPRULE_SUB`（`database/reference/mestest_prd_cp_merge_map_source_ddl.sql`、`mestest_prd_cp_merge_map_create.sql`）；`TBLWIPCOMPONENTSTATE`（WP101 refs）、`TBLWIPCOMPONENTBASIS`（WP215 refs）。
- 2026-12-01 使用 Windows PowerShell 5.1＋ODP.NET 唯讀取得 8 張共用 MAP／模板表的 MESTEST DDL 與字典 metadata：`TBL_PWIPGOLDENMAPFILESTATE`、`TBL_PWIPBUMPMAPFILESTATE`、`TBL_PWIPBUMPMAPMERGESTATE`、`TBL_PWIPBUMPMAPMERGELOG`、`TBL_BSYSMAPTEMPLATEDETAIL`、`TBL_BSYSMAPTEMPLATEDETAILB`、`TBL_PWIPBUMPMAPFILELOG`、`TBL_BSYSMAPTEMPLATEBASIS`。8 表共 104 欄；只見 PK unique index，未見 FK／trigger。原始 DDL、欄位／constraint／index／trigger metadata 與 CREATE-only 分別在 `database/reference/mestest_wip_wpp07_bump_map_source_ddl.sql`、`mestest_wip_wpp07_bump_map_metadata.txt`、`mestest_wip_wpp07_bump_map_create.sql`。
- CREATE-only 保留 `MERGEMAPMODE`、`DATASTAMP` 的 Oracle `DEFAULT 0`。MESTEST `VARCHAR2` 為 BYTE 長度語意，PostgreSQL `varchar(n)` 是字元長度；家用端需結合目標 DB encoding 與 live schema 決定相容長度，不能把 CREATE-only 當成可直接套用的 migration。Oracle `DATE` 對應 `timestamp without time zone`，`NUMBER(p,s)` 對應 `numeric(p,s)`。
- 本次只查資料字典及 `DBMS_METADATA.GET_DDL`，沒有讀任何業務列，也沒有執行 Oracle DDL／DML。WPP05 的 `TBL_PWIPGOLDENMAPFILELOG` 不在本次 8 表清單，仍待同版 DDL／metadata；其他 WPP05/WPP06/WPP07 共用表改依上述 references 核對。

## 家用端 API／檔案服務 handoff

- 先 pull 最新 `main`，比對 YMES live schema 與現有 migrations；保留既有擴充欄位。家用端已於 2026-11-22 只讀核對四張 WPP06 表在所有 schema 均不存在；套用任何 schema 變更前應重新核實目前 live schema/history。不得盲目執行 CREATE-only。
- 提供 WPP07 權限保護的 Lot／component／Bump MAP／Golden MAP／Merge State 查詢，以及 Merge／UndoFrozen commands。伺服器重新驗證 Lot 狀態、Component 對應、檔案版本、已核准規則的 wildcard precedence、模板與凍結狀態；一批涉及檔案和多列 DB 狀態，需可重試／補償的操作記錄與原子資料更新。
- 不把檔案 binary 放在瀏覽器。正式端需由家用端提供受保護的 CP 檔案服務設定及經核准部署的 MAP engine，下載後驗證 WaferLot／WaferID／WaferFlat／X/Y 尺寸，再上傳、確認檔案存在後更新狀態；actor、檔名、檔案 checksum、批次 id 及前後狀態需可追查。公司桌機只讀程式契約，不設定 FTP 憑證或連檔案服務。
- `clsLot.LoadBumpMapMergeState` 的 BumpMergeSerial 條件誤以 WaferLot 作比較值；WaferId 條件也拼接 WaferLot。該查詢並以字串串接且無排序。正式查詢應用參數、正確欄位與穩定順序。
- Core 寫入路徑把多條 SQL 收集後交 `ExecuteSQLNoneQuery_UPD`；需在家用端確認實際交易邊界。Service 在 Core 寫入完成後另呼叫 EventLog，不可假設該事件與狀態更新原子。檔案先上傳後 DB 失敗時，正式 API 需有可恢復／清理策略。

## 家用端 PostgreSQL 0145 建表 migration

- `database/migrations/0145_wpp07_bump_map_tables.sql` 依上述 Oracle DDL 與字典建立 8 張表、104 個欄位，只建立空表，不授予應用程式權限；上線前須再次以唯讀方式確認叢集及所有同名物件。整批包在交易內，碰到同名物件、預設權限洩漏或驗證失敗即回滾。
- Oracle `VARCHAR2` 共 60 欄依 UTF8 byte 數加上 `octet_length` 檢核；三個已確認的 `DEFAULT 0`、PK、欄位型別與可否為 NULL 均依來源保留。Oracle 的空字串與 NULL 行為不同於 PostgreSQL；API 寫入時需依原程式語意另行處理。
- 自動 rollback `0145_wpp07_bump_map_tables.rollback.sql` 固定拒絕執行，須另行評估資料與相依關係。此 migration 只涵蓋結構，WPP06/WPP07 的正式 API、檔案服務及權限仍須依上述 handoff 完成。
- 2026-12-02 隔離 PostgreSQL 14 測試：正式叢集識別 guard、同名物件及資料保留、異常預設授權導致整批回滾、8 表完整欄位與 PK/預設值/index 檢核、重複執行及 rollback 拒絕；60 個 BYTE 欄位測試 ASCII 上限與多位元組超限均成功並回滾測試資料。已於正式建表後回讀核對，見下。
- BYTE 測試前兩次執行器在測試交易已回滾後，分別因 heredoc 結尾與 Windows CR 換行問題回報非零狀態；修正 CR 處理後重新執行，60 欄通過、交易回滾、測試叢集停止與暫存目錄刪除均已確認，最終程序 exit code 0。
- 2026-12-02 正式套用前重新確認 `ymes`／PG 14.24／UTF8／cluster system ID，8 個同名物件均不存在；根目錄可用 1.9 GB。YMES-only 備份 `/opt/ymes/backups/ymes-before-wpp07-0145-20261202-a1.dump` 共 1,056,652 bytes、root:root／0600、SHA-256 `3b289ad04f44a25358b6091b07aa4882b7f641434c747d0e1d9f56dad150cea8`；已獨立核對 hash 並完整讀取 archive，未進行資料庫還原演練。
- 核對 forward SHA-256 `6dbcd36656140aa39b04857fdadb871f1c8e48417cf222aad35b167126b86db6`、rollback SHA-256 `c4c6f7facb79f253e4ac2b355428a3b621f4ad21dbbf4b181ad40e023232d32c` 後，只套用 0145 forward。套用後使用唯讀交易重跑完整結構檢核：8 表、104 欄、60 個 BYTE CHECK、8 個 PK 全部符合，均為空表，`ymes_app` 無表權限。PostgreSQL／Nginx 正常、YMES web/API 容器 healthy、入口 HTTP 200；正式業務資料未寫入。

# WPP05 Golden MAP 檔案管理

## 2026-12-01 Log 表 PostgreSQL 建表

- 家用端以 SSH 唯讀核對正式 `ymes`／5432／PostgreSQL 14.24／UTF8／system ID `7483802566828922547`：`tbl_pwipgoldenmapfilelog` 與 `tbl_pwipgoldenmapfilestate` 在非系統 schema 都無同名 relation。0144 只處理 Log；State 與 File Service 屬後續工作。
- [0144 forward](../../../database/migrations/0144_wpp05_golden_map_log.sql) 依 MESTEST 來源建立 `YMES.tbl_pwipgoldenmapfilelog` 空表：8 欄均 NOT NULL、PK `(productno,productversion,uploaddate)`、6 個字串的 `octet_length` BYTE 上限，保留 UTF8 身分保護、既有物件檢查與交易自檢；沒有業務資料、不授 `ymes_app` 權限。Forward SHA-256 `83243F274EBA8E48F80D108F799A4F91552371584F0B8E5C76F7D27A67224F96`。
- [0144 rollback](../../../database/migrations/0144_wpp05_golden_map_log.rollback.sql) 固定拒絕自動執行；如需回退，須依當時資料、依賴與授權另行審查。Rollback SHA-256 `E1EC8E75AC35E04C64CA7A6D772FF432AC2D3009BAA936E3C13C2E72AC83C7E9`。
- 隔離 PostgreSQL 14.24 QA 使用獨立 cluster、專用 Unix socket 及不同 system ID；測試副本僅替換目標身分 guard，正式 guard 正確拒絕 QA。QA forward、六欄中文 BYTE 上限／超限、重複 PK 與無 app 權限通過；正式 rollback 固定 guard 如期拒絕。僅 QA 模擬人工審查副本驗證非空表、同名錯誤 CHECK 與欄位 grant 均阻擋，還原測試漂移後可回滾；跨 schema 同名物件及非預期 default grant 導致 forward 拒絕，失敗後無表殘留。QA cluster 已停止、專用路徑已清理，正式 PostgreSQL active。
- 2026-12-01 正式套用前再次確認目標 DB／cluster／UTF8、Log／State 同名 relation 均不存在及磁碟空間；只讀 `pg_dump -Fc` 備份保留於 `/opt/ymes/backups/ymes-before-wpp05-maplog-0144-20261201-a1.dump`，1,054,296 bytes、root:root 600、SHA-256 `98bfe73538eb8d9d0795708903ba0e7b5c10bc53a8cbfe45728410bf9a40edda`。備份清單 2,827 項、完整讀取至 `/dev/null` 成功；未執行還原測試。
- 核對 forward／rollback SHA 後，0144 forward 已提交正式 YMES；獨立唯讀確認 Log OID `2491388`、8 欄全 NOT NULL／0 default、三欄 PK、6 個 validated BYTE CHECK、0 列、owner postgres、`ymes_app` 對 SELECT／INSERT／UPDATE／DELETE／TRUNCATE／REFERENCES／TRIGGER 均無權限。State relation 仍不存在、未修改；PostgreSQL active、YMES Web／API 與 yakuyama-web healthy、ymes-master-web Up。沒有更動 API、File Service 或其他專案；rollback 仍固定禁止自動執行。
- Oracle 空字串視為 NULL、`DATE` 為秒精度，PostgreSQL `numeric` 可接受 Oracle `NUMBER` 不接受的 NaN；後續 writer 必須明確處理。尤其 `uploaddate` 是 PK 一部分，應核對同產品／版本同秒重複與衝突策略。Log 的原始更新條件可能命中多列，且檔案服務與資料庫跨系統，需另設精確識別、併發和失敗復原；建空表不代表開放正式 writer。

## 來源與入口

- FunctionKey WPP05，清冊功能 P_GOLDENMAP FILE MANAGEMENT，Form frmGoldenMAPFileManage，分類「芯片測試生產管理」。
- 主 Form／內嵌 Designer：D:\TP-iMes\iMES_THEIL_TP\IC_CP_PKG\MESWin_IC_CP_PKG\WIP\WP_P_GoldenMAPFileManage\frmGoldenMAPFileManage.vb。更新視窗／內嵌 Designer：同目錄 frmFilerSelect_GoldenMAP.vb；沒有獨立 Designer 檔。
- Service：wsIC_CP_PKG\wsWIP\wsWIP.cs 的 LoadGoldenMAPFileState、LoadGoldenMAPFileLog、UpdGoldenMAPFileState、AddGoldenMAPFileLog、ScrapGoldenMAPFile、UpdGoldenMAPFileLog；更新產品另用 wsPRD.LoadProduct，Form Load 以 wsSYS.LoadParameter 讀檔案服務參數。
- Core：MEStc_IC_CP_PKG\tcWIP\clsLot.cs 的同名 Golden MAP 方法。
- Vue DEV fallback：/YMES/WIP/GoldenMapFileManage。DEV 使用固定 fixtures 與 localStorage，不讀取本機檔案、不連 File Service／FTP 或 legacy Web Service。

## 查詢與清單

- Form Load 取得 File Service type／host／user／password／port、Golden MAP State path、backup path。DEV 不讀取或保留這些系統參數。
- 主畫面有 DeviceNo、ProductNo、UploadTime 三組查詢欄位；有兩個 Grid：GoldenMAP File Data 目前檔案與 GoldenMAP File History Data 歷程。Query 先載入 State，成功後才載入 Log。
- Core 從兩表選出 ProductNo、ProductVersion、FileName、UploadUserNo、UploadDate、FilePath、OrgFileName、FileLength。若 Service 收到 DeviceNo，Core 會先查 tblPRDProductBasis 找 distinct ProductNo；DeviceNo、ProductNo 以 LIKE 篩選。日期只在 UploadTime 勾選時送入，日期上限只含日期則擴至當日 23:59:59。
- 主／歷程 Grid 可多選；可見欄為 Select、ProductNo、ProductVersion、FileName、UploadUserNo、UploadDate；FilePath、OrgFileName、FileLength 隱藏。來源把「至少選一個查詢條件」的檢查程式註解掉，且兩個 checkbox 沒有連動控制。更關鍵的是 Form 先把 DeviceNo XML 放入 strParameter，下一行又用 ProductNo 覆蓋；實際 Service 呼叫收不到 DeviceNo，DeviceNo 查詢無效。DEV 依畫面勾選實作 DeviceNo／ProductNo 預期查詢；正式 API 應加查詢範圍守門並保留產品 DeviceNo 映射。

## 更新檔案

- Update File 開啟 frmFilerSelect_GoldenMAP。Org File Update 預設，可多選；預設只列 .dat，勾 All File 才允許其他副檔名。由 ProductNo-ProductVersion.ext 檔名最後一個連字號切出產品及版本。
- Assign Product Info 先用 wsPRD.LoadProduct 選產品／版本，再單選一個來源檔；可勾自動重命名為 ProductNo-ProductVersion.ext，不勾則保留原檔名。來源可用文字欄位讀取產品及版本；DEV 改用固定產品 fixture。
- Confirm 逐檔處理，不是批次原子交易：若 State 路徑已存在同名檔，來源先下載暫存、搬入 backup；backup 尚無同名檔時沿用原檔名，已有同名檔時才續編 _NNNN（來源將編號檔副檔名固定為 .dat），並更新既有 Log 的檔名／路徑，再刪除 State 路徑舊檔並上傳新檔。隨後以 ProductNo+ProductVersion 刪除並重建 State，追加 Log。若 File Service 與資料庫步驟中途失敗，兩端可能暫時不一致；Form 對每個檔案各自記成功／錯誤及更新進度。

## 作廢與下載

- Scrap File 對勾選的 State 列逐筆處理：下載至暫存、移至 backup（重名加 _NNNN）、更新匹配的既有 Log、刪除 State 路徑檔案，再由 Core 依 ProductNo+ProductVersion 刪除 State。來源未顯示作廢確認視窗；各步驟可能部分成功。
- 兩個 Download File 分別下載勾選的 State 或 History 列。先檢查遠端檔案存在，再由使用者選本機資料夾；同名目的檔會詢問覆寫。DEV 只記錄目的資料夾、檔數與覆寫選項，不建立或讀取本機檔案。

## Service／Core 表與資料交接

- Core 對 tbl_PWIPGoldenMAPFileState 直接查詢；UpdGoldenMAPFileState 對相同 ProductNo+ProductVersion 先刪再插入。對 tbl_PWIPGoldenMAPFileLog 查詢／追加歷程；UpdGoldenMAPFileLog 依產品、版本、檔名、舊路徑更新 FileName／FilePath；ScrapGoldenMAPFile 刪除 State。查詢 DeviceNo 使用共享 tblPRDProductBasis，其參考 DDL／metadata 已存在於 database/reference。
- File Service 是受保護伺服器設定所指的外部副作用，不應將 credential、host、state path 或 backup path 傳給瀏覽器，也不可允許 browser 自選遠端路徑。
- 2026-12-01 以 PowerShell 5.1＋ODP.NET 從 Oracle MESTEST 唯讀確認 State／Log 均屬 `MESTEST` owner，兩表存在，`ALL_SYNONYMS` 沒有同名 synonym 或指向這兩張表的 synonym。State 的 Oracle DDL／metadata 沿 `database/reference/mestest_wip_wpp07_bump_map_*`；Log 原始 DDL、字典 metadata、PostgreSQL CREATE-only 分別在 `database/reference/mestest_wip_wpp05_golden_map_log_source_ddl.sql`、`mestest_wip_wpp05_golden_map_log_metadata.txt`、`mestest_wip_wpp05_golden_map_log_create.sql`。Log 有 8 欄且全部 NOT NULL；唯一索引是 PK `(ProductNo, ProductVersion, UploadDate)`，無 FK、trigger、column/table comment 或欄位 default。六個 `VARCHAR2` 欄均 BYTE 語意，MESTEST `NLS_CHARACTERSET=AL32UTF8`；CREATE-only 用 `octet_length` 保留來源 byte 上限，家用端需先確認目標 encoding/live schema。
- 原生 DB 流程補件：`clsLot.UpdGoldenMAPFileState` 先查同 ProductNo／Version 是否存在，再刪除後重插 State；`AddGoldenMAPFileLog` 追加一列；`ScrapGoldenMAPFile` 只刪 State。`UpdGoldenMAPFileLog` 以 ProductNo、ProductVersion、FileName、FilePath 更新 FileName／FilePath，沒有包含 PK 的 UploadDate，若舊條件命中多個歷程列可能一次改多筆。`AddGoldenMAPFileLog` 將 NowTime 格式化到秒，而 Log PK 包含 UploadDate；若同產品／版本於同一秒追加兩次，可能撞 PK（依 schema／時間精度推論）。Form 的 `frmFilerSelect_GoldenMAP.vb` 逐檔先備份舊檔、呼叫 Log 更新、刪舊 state file、上傳新檔，再分別呼叫 State 更新及 Log append；Form 對這些 Service function 使用 `Call`，不檢查回傳值。Scrap 流程亦分別更新 Log、刪遠端原檔及刪 State。File／DB 步驟分開，不能視為單一交易；Service 的 EventLog 在 Core 寫入後另執行。來源行號：Form 452–637、655–786，Service `wsWIP.cs` 6571–7460，Core `clsLot.cs` 14130–14608。`ExecuteSQLNoneQuery_UPD` 實作未在可讀 checkout，無法確認 Core collection 的 rollback／row-count 原子性。
- `wsSYS.LoadParameter` 載入七項 CP 參數：`FILESERVICETYPE_CP`、`FILESERVICEHOST_CP`、`FILESERVICEUSERNAME_CP`、`FILESERVICEPASSWORD_CP`、`GOLDENMAPPATHPATTEN`、`GOLDENMAPPATHPATTEN_BK`、`FILESERVICEPORT_CP`。Form 要求回傳列數與七項相同；`FTP` 對應 FTP handler，其他型別值都落到 SFTP；port 預設 21，僅在可解析整數時覆寫。Host／User／Password、State path、Backup path 缺值會阻止建 handler；未記錄任何實際參數值或憑證。
- 可讀 checkout 中的 `COM_FileAccessLib.clsFileProvider`／`IFileManager` 提供 FTP／SFTP factory、登入、列檔、檔案存在檢查、上／下載、刪除、copy／move 等方法，位於 `STD/MESWin/COM/COM_FileAccessLib`，專案目標為 .NET Framework 4.6.2。此為 WinForms 共用 library；在 WPP05 IC_CP Service／Core 中沒有找到該 provider 的引用，故目前不能認定為可直接部署到 .NET 9 Web API 的正式 provider。介面以 Boolean／例外回報，無統一 API timeout/error contract；家用端須確認相依性與支援，否則另建 server-side provider，憑證及遠端路徑由受保護服務設定管理。
- 家用端 API 建議分離 State／History 查詢、產品 lookup、逐檔 upload、scrap、state/history download。以登入者 audit、參數化條件及產品／版本唯一性處理；歷程識別應使用 UploadDate 或新 row id，不能沿用缺少 UploadDate 的舊更新條件；追加 Log 時也須處理同產品／版本同秒寫入的 PK 衝突。服務端驗證副檔名、檔名與產品版本、大小及儲存路徑。每一檔應有 idempotency key、明確狀態進度、file provider 與 DB 狀態核對、timeout reconciliation 及人工修復軌跡；不可假設 File Service 與 PostgreSQL 可共用一筆交易。

## DEV 頁

- fallback 頁提供 DeviceNo／ProductNo／UploadTime 查詢、State／History 多選、Org File Update 多選與 Assign Product Info 單選、假產品 lookup、All File、副檔名／檔名驗證、更新覆蓋、backup 序號、遠端檔不存在時的 Scrap／download 失敗與兩種下載模擬。DEV 按 checkbox 實作可用的查詢意圖；來源 Form 的 DeviceNo 參數覆蓋缺陷已明列。
- 僅修改本頁固定 DEV rows 及 ymes.dev.wpp05-golden-map-file-manage.v1 localStorage。沒有 fetch／XHR、MES Service、Oracle／PostgreSQL、FTP(S)、File Service 或本機檔案操作。
- 未執行 build、test 或 browser。

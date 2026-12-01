# WP ERP 庫存資料表（WP626／WP627／WP628）

## 來源及範圍

公司端從 Oracle MESTEST 唯讀取得五張表的來源 DDL 與 metadata，詳見 [Oracle DDL](../../../database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql)、[metadata](../../../database/reference/mestest_wip_wp626_wp627_wp628_metadata.txt) 與 [PostgreSQL CREATE-only](../../../database/reference/mestest_wip_wp626_wp627_wp628_create.sql)。CREATE-only 是來源參考，不直接作為正式 migration。

2026-12-01 以 PPK／SSH 唯讀查正式 PostgreSQL，確認資料庫 `ymes`、port 5432、UTF8、system ID `7483802566828922547`。五張表中只有 `"YMES".tblwipgoodbinstate` 已存在，其 10 欄、BIN1–8 的型別及預設值與 LOTNO 主鍵符合來源；其他四張表在非系統 schema 均沒有同名 relation。既有 `tblwipgoodbinstate` 由 migration 0074 建立，本次不變更。

## 0142 候選

[Forward](../../../database/migrations/0142_wp_erp_inventory_sources.sql) 建立 `tblinvfgdinbin`、`tblinvscrinventory`、`tblinvscrinventorycomponent`、`tblinvscrinventoryfailbin` 四張空表及來源主鍵，沒有匯入業務資料、沒有授予 `ymes_app` 權限；不修改現有表。腳本限制指定資料庫、使用者、PG14、port、資料目錄與 system ID，且遇跨 schema 同名 relation 或非預期權限則整個交易失敗。

[Rollback](../../../database/migrations/0142_wp_erp_inventory_sources.rollback.sql) **固定拒絕自動執行**，因此不能直接用它刪除正式表。日後若要回退，需人工檢查當時的資料、依賴、授權及結構，另行準備並審查符合當時狀態的回退腳本。檔內保留供審查的候選檢查：獨占鎖、比對欄位、型別、NULL／default、PK、index、owner、table／column ACL、column comment／collation／identity／generated／statistics、table reloptions／tablespace、trigger／rule／RLS／inheritance，檢查四表均空後才以 RESTRICT 刪除；這不是涵蓋所有可能 PostgreSQL 結構漂移的證明。正式套用 forward 前須依部署流程重新核對 live schema、留存備份及檢查雜湊。

- Forward SHA-256：`B9B50D8B0CEAFA9C5D173B203B6D0807DEF648EDB2396AD217324575FB4D2210`
- Rollback SHA-256：`69A3350C1535D6F269241489D968635A8AFBEC30BA8D558BA2BECD92EE3F4121`
- Oracle metadata 尚未提供欄位 `CHAR_USED`／`CHAR_LENGTH`；目前按來源提供的 `VARCHAR2(n)` 以 PostgreSQL `varchar(n)` 實作，不能宣稱 BYTE 語意已核實。Oracle 空字串／NULL 差異與 GoodBin 對應、ERP 交易副作用仍需後續核對；本 migration 不開放 writer。

## 隔離驗證與正式狀態

- 獨立 PG17 容器使用 `--network none`、專用測試資料庫；另用獨立 PG14.24 叢集，只監聽專用 Unix socket，system ID 與正式不同。測試副本精確替換資料庫、port、資料目錄、system ID（PG17 另換版本）guard；正式腳本的身分 guard 在 QA 正確拒絕，未對正式庫執行。
- 最新版 PG14／PG17 forward 成功；只替換 QA 身分的 rollback 對空表亦固定拒絕。**僅在已確認獨立 QA 的測試副本**，另將固定拒絕改為提示，以驗證其後的預備檢查：PG14／PG17 測試欄位註解、欄位授權及 PK index 改名均拒絕，還原測試漂移後檢查成功。PG17 另測 forward 遇欄位授權時整筆交易回滾。
- 強化前的候選亦測過 PG14 同 session forward→rollback、PK/default、已有 goodbinstate 測試資料保留；PG17 重複 forward、跨 schema 同名物件、非預期 default grant、非空表、額外 index／table grant／改 default 的回滾保護；PG14 RLS 變更拒絕。這些是 QA 版本測試，不代表正式 rollback 可以自動執行，也不代表涵蓋所有物件漂移。
- 專用 PG14 叢集停止並移除、PG17 測試容器已清除，重新確認正式 PostgreSQL active；QA guard 副本保留於本機 `D:\YMes\.tools\erp0142_qa` 供比對。
- 2026-12-01 正式套用前再次唯讀核對 DB／cluster 身分、四表均不存在、`tblwipgoodbinstate` OID `2468492`、0 列與磁碟空間；只讀 `pg_dump -Fc` 備份保留於 `/opt/ymes/backups/ymes-before-wp-erp-0142-20261201-a1.dump`，1,044,551 bytes、root:root 600，SHA-256 `d8964cbb7ffe65b4da6b776b1407982c4f68cd0582546e22db0d029facb4a448`。備份清單 2,807 項，完整讀取至 `/dev/null` 成功；這不是實際還原測試。
- 核對 forward SHA 後已在正式庫提交 0142；獨立唯讀確認四表欄位數依序 10／10／8／11，主鍵與來源一致、各 0 筆、owner postgres、`ymes_app` 對 SELECT／INSERT／UPDATE／DELETE／TRUNCATE／REFERENCES／TRIGGER 無權限；既有 `tblwipgoodbinstate` OID／列數不變。PostgreSQL active，YMES Web／API 與 yakuyama-web healthy、ymes-master-web Up；未修改正式 API 或其他專案。

## 欄位與現有應用查詢核對（2026-12-02）

- 家用端以 SSH 唯讀重查五張表，並自動將 live 49 欄的名稱、順序、型別、NOT NULL 與預設值逐欄比對公司來源的 PostgreSQL reference，均一致；五個主鍵亦逐項回讀。比對不代表 Oracle 尚未提供的 VARCHAR2 BYTE／CHAR 語意、空字串與整段業務交易均已確認。
- `ymes_app` 對四張 0142 新表均無 SELECT 或資料異動等表權限；對既有 `tblwipgoodbinstate` 有 SELECT、無 INSERT／UPDATE／DELETE／TRUNCATE／REFERENCES／TRIGGER。這次沒有讀取庫存業務列或修改正式庫，也沒有給四張新表授權。
- 目前 repo 中直接查詢這五表的 API 是 `InvFgdInventoryRepository.StockDetails`：在指定庫存列確認存在且無 Component 時，以 LotNo 查 `tblwipgoodbinstate` 的 `lotserial` 與 `bin1`–`bin8`；所需欄位與 PostgreSQL 型別存在，nullable 數值由 `Numeric()` 回傳 null，並另取得 `tblsysbin` 定義。其他四表沒有目前 API 原始碼直接查詢；已有表不能視作入庫／取消 ERP 整段交易完成或獲授權。
- 現有 IV501 source 的 `Required()` 對 InventoryNo、LotNo、LocatorNo 執行 `Trim()` 後再查詢：如果原始鍵含前後空白，可能查詢到另一個同名但空白不同的庫存列；此處為本機源碼靜態發現，尚未核對正式 DLL 是否同版，亦未讀正式業務列。後續應先確認 API 合約，改成保留原始精確鍵或明確拒絕會改寫的值，再以隔離資料驗證同名空白鍵及 UI round-trip；不可用 trim 轉換後的鍵當作原始身分。
- 現行 UI 顯示 `bin1`–`bin8` 原欄名，雖 API 回傳 Bin 定義，沒有聲稱已完成 `TBLSYSBIN.BinNo` 動態對應。TipTop 完整入庫 GoodBin 實際搬移與取消回復仍依模組交接待確認，不能以其他 ERP 流程推定。
- IV501 Trim 風險已以實際 C# `Required()` 與獨立 PG14 合成資料分開重現：四種不同鍵均可能落到無空白鍵；未測正式 DLL／HTTP 或正式資料。完整測試方式與來源契約限制見 [IV501 模組](../INV/成品庫庫房資料_IV501.md)。

# YMES / MES 資料庫連線與憑證處理

## 最新：RT310 包裝拆並箱歷程查詢正式唯讀 API（0137，2026-11-30）

- 家用電腦以桌面 PPK／SSH 唯讀核對 PostgreSQL 14 正式 `YMES.tblinvpackmergelog`：16 欄均為來源定義，無 PK／UK／index；本次盤點未讀正式業務列。Migration `0137_rt310_pack_merge_log_read.sql` SHA-256 `5e0f857e96ed95d3b3676a289795a30ef6dbfdf7a76e8b54fd121f3c3a9078f9`；rollback SHA-256 `0862abedf854a093f9268e81b1cd2d89e636c8c5a0c41382c987a6d8265c4db5`。正式套用前交易內演練 forward→rollback→整體 ROLLBACK；0137 只授 `ymes_app` SELECT，INSERT／UPDATE／DELETE／TRUNCATE 仍為 false，rollback 只撤回本次 SELECT grant。
- 套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-rt310-0137-20261130.dump`：1,041,760 bytes、SHA-256 `9e0ce21188262c45acd15edfc9bda91f7179fb025cbf28f69a13fc638b10af8a`、`pg_restore --list` 2,802 entries、root:root／0600。未修改正式表資料或結構。
- 登入保護唯讀 GET 已部署正式 API。正式 app-browser 自行 Demo 登入後 RT310 sentinel 回 `[]`，`/YMES/API/health/ready` 回 ready；匿名 API=401，正式 API container healthy。隔離 QA app-browser 13 項通過；測試完成後 QA DB／role 已移除。發行 image、rollback tag 與完整驗收見 [部署設定檔](../DEPLOYMENT_PROFILES.md)及 [RT310 模組文件](modules/RPT/包裝拆並箱歷程查詢_RT310.md)。

## 最新：WIP WP301 設備上料唯讀 API（2026-11-30；無 schema／ACL 變更）

- 以家用電腦桌面 PPK／SSH 唯讀核對正式 PostgreSQL。設備 basis、MO basis、WP301 equipment state 及 component state 四張來源表皆已存在於 `YMES`，`ymes_app` 均有 SELECT。設備主檔既有額外權限未更動；本版 API 只執行 SELECT，不需要 DML。未查詢或變更正式業務資料列。
- 完成並部署登入保護 API：equipment lookup、MO state lookup、指定設備 current state 與 component children。沒有新增 migration、DDL、schema grant 或 table grant。實作使用參數化 SQL、Repeatable Read／READ ONLY transaction、5 秒 statement timeout；資料查不到／分頁錯誤都 fail closed。
- 正式 app-browser Demo 使用唯一 sentinel 查設備及工單，皆為 200 空集合；虛構設備狀態為 404、超限 pageSize=101 為 400。匿名 endpoint 為 401、readiness 200、API container healthy。公司端已將 Production UI 接上 WP301 唯讀 GET；上料、下料、移序 writer 操作仍停用。
- 正向設備／工單／父子元件資料只在隔離 schema-only `ymes_wp301_read_qa` clone 內建立；app-browser 驗設備與工單資格、NewType=1 現況、父列分頁及巢狀元件。完成後 clone、synthetic rows、schema-only dump 與 candidate container 已移除。正式 API image、rollback tag 與 Web container 不變紀錄見 [部署設定檔](../DEPLOYMENT_PROFILES.md)。
- `TBLINVWIPINVENTORY_RAWLOG` MESTEST DDL／metadata 已於 2026-12-01 由公司端唯讀交付；本次 API 仍是唯讀功能，writer 前置條件尚未完成。家用端需比對 live schema／encoding、決定是否建立 migration；端點與 UI handoff 見 [WP301 模組文件](modules/WIP/設備上料.md)。

## 最新：WIP WP601 LotState／配件唯讀 API（0136，2026-11-30）

- 以家用電腦桌面 PPK／SSH 唯讀盤點正式 PostgreSQL 14.24。MESTEST PD102 `TBLPRDPACKINGACCESSORY` 與 PD112 `TBLPRDPACKINGRULEACCESSORY` 在正式 YMES 所有 schema 均不存在，沒有跨 schema 同名衝突；`YMES.tblwiplotstate` 已存在且 `ymes_app` 具 SELECT。`ymes_app` 對 YMES 有 USAGE、沒有 CREATE。
- Migration `0136_wip_wp601_packing_accessory_read_sources.sql` 依同版 PostgreSQL CREATE-only source 建立兩張空表：各 9 欄；PK 分別為 `(productno,productversion,accessorybarcode)` 與 `(packingruleno,packingruleversion,accessorybarcode)`；source comment 對應 MESTEST PD102／PD112。未建立外來鍵或未核准索引，沒有搬移 Oracle 業務資料。
- 正式變更前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp601-0136-20261130.dump`：1,037,825 bytes、SHA-256 `a8d18a4c8927fee42dbcf4c3d5ce96c705054bf643c16da9d8b0f7b4af86e83a`、`pg_restore --list` 2,792 entries、root:root／0600。正式庫在單一交易內 forward→rollback→整體 ROLLBACK 演練通過；之後才套用 migration。Forward SHA-256 `0E8FAC98978537D8B89A68411AD5B75838955B447D9CA34AAF30972E3F37564E`；rollback SHA-256 `79D711065135F294F3776FC264BB5E02B270621294765780AEB3629A4DA665DA`。
- 套用後 catalog 回讀兩表各 9 欄、來源 PK／comment 正確、列數皆為 0。`ymes_app` 對兩表 SELECT=true，INSERT／UPDATE／DELETE／TRUNCATE=false；未更動既有 `tblwiplotstate` ACL。隔離 QA clone 的 migration rollback→forward rehearsal、正向樣本查詢與歧義案例均通過，QA fixture 已清除。
- 正式 app-browser 以 Demo session 驗證 `/YMES/API/health/ready`=200、產品與規則配件端點回空集合、未知 Lot 回 404、51 字元 ProductNo 回 400；匿名 API 回 401。API 發版與 rollback image 見 [部署設定檔](../DEPLOYMENT_PROFILES.md)，Production UI 接線狀態見 [WP601 模組文件](modules/WIP/包裝作業.md)。

## 最新：WIP WP601 PackConfig／標籤機唯讀權限（0135，2026-11-30）

- 以家用電腦桌面 PPK／SSH 只讀核對正式 PostgreSQL 14.24：`YMES.tblwipmolinepackconfig` 為 11 欄／PK `computername`，`YMES.tblwipmolinepacklabelprinter` 為 4 欄／PK `(computername,labeltype)`，來源註記與 migration 0129 reference 相符。變更前 `ymes_app` 對兩表 SELECT／DML 均為 false，YMES schema USAGE=true、CREATE=false。
- Migration `0135_wip_wp601_config_read_access.sql` 僅授兩表 SELECT，沒有 DML／TRUNCATE。正式變更前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp601-0135-20261130.dump`：1,037,389 bytes，SHA-256 `6025be3438c754c5eb5a86a4fa86f8bf4cfba3efa05837eefb315cd7b0c48116`，`pg_restore --list` 2,790 entries，root:root／0600。正式 transaction rehearsal 以同一交易執行 forward→rollback→整體 ROLLBACK，catalog 確認權限未變；再正式套用 migration。Forward SHA-256 `4BF9D74D181894180D5D1C79C2B747648D89F375ABFBDB978BA969971215834D`；rollback SHA-256 `9AA01EB1DD6F2A079573C38F45DD592F1CD304A08DA9C886C2631CD5E2600115`。
- 套用後正式 ACL 回讀：兩表 SELECT=true，INSERT／UPDATE／DELETE=false；沒有建立／修改業務列。隔離 `ymes_wp601_config_qa` 使用合成設定與印表機列演練 migration rollback→forward，並經 app-browser 驗證端點及篩選；該 QA DB 與合成列隨後清除確認。
- 登入保護唯讀 API：`GET /YMES/API/api/wip/packing-moline/config?computerName=...&pdLineNo=...&moNo=...` 與 `GET /YMES/API/api/wip/packing-moline/label-printers?computerName=...&labelType=...`。正式 Demo session 驗證查無設定 404、無印表機 200 空集合、LabelType 篩選空集合、缺少 ComputerName 400、SQL injection 形式輸入 404；匿名 API=401、readiness=200、container healthy。正式 WP601 頁尚未由公司端 Vue 接入，寫入仍停用。API image／回復 image 與容器資訊見 [部署設定檔](../DEPLOYMENT_PROFILES.md)。

## 最新：WIP WP601 包裝階層樹 API 發行（2026-11-30；API-only）

- 已部署登入保護的 `GET /YMES/API/api/wip/packing-moline/packages/{level}/{packingNo}/hierarchy`。正式 `ymes-api` image 為 `sha256:24da1c1112479f8ec06e817111f6a095ed2d466d99363997e52e41f967bc574f`，container ID `d58ebe057505bd8d17d63a66b5c4854b0744ab12d1bca75663030141299e5f9b`，Docker health healthy；readiness=200、匿名 endpoint=401。發行封裝 SHA-256 `FA919FD856284F281635014A12ACA15A04371A8ED1FFCD862EA6D2B9D594EE3E`，root-only 來源目錄 `/opt/ymes/releases/wp601-packing-hierarchy-api-20261130-a1/`。
- 保留回復 image `sha256:80ad6d0904786de00371c44b3d06c04acd68056902987d15169fca3dacea79e3` 與停止的舊 API container；本次沒有切換 Web／其他專案容器，沒有新增 migration、DDL、ACL 或正式資料列。正式 app-browser 已 Demo 登入並打開 WP601 包裝頁；頁面仍標示 Production API 尚未接入，等待公司端 Vue 接線。
- 合成樹狀資料只存在獨立 `ymes_wp601_hier_qa` 測試資料庫（L3→L2→L1→2 LOT）；測試庫已刪除並回讀確認不存在。唯讀查詢、節點上限與錯誤語意見 [WP601 模組文件](modules/WIP/包裝作業.md)。

## 最新：WIP WP601 包裝查詢權限與規則 API（0133／0134，2026-11-30）

- 以家用電腦 PPK／SSH 只讀核對正式 PostgreSQL 14.24 catalog；既有包裝表欄位數、來源 PK／標記符合 reference。MESTEST 來源的產品包裝規則對應表及工單主檔在正式 YMES 全 schema 均不存在，0133 所需 12 張 L1–L6 主檔／明細表尚無 app SELECT；沒有讀既有業務列。
- 變更前完整 custom-format 備份：/opt/ymes/backups/ymes-before-wp601-0133-0134-20261130.dump，1,025,060 bytes，SHA-256 7948268d92a221d8ecc53d8cffdc653aa612e150c19ea1cb67af0c50238d5d50，pg_restore --list 2,767 entries，root:root／0600。0133、0134 都先在正式環境交易演練並整體 ROLLBACK，再正式套用。
- 0133 SHA-256 3AD315419136C50443119242BCA679DBCEDCB9FB77B853336779F10364E66DA6，rollback 49E90E228FB54234B551E23721A924C2B8F595E19761EA9A443197B7E340324E；只授予 ymes_app 對 12 張包裝層級主檔／明細 SELECT。0134 SHA-256 BBFE746956AD489182DA0B3672F461EF62D497D9BAE0D0275603D28A0790BF2C，rollback 033FCAFFDAF7EFB9C6D9D65F0D0CD55BE51A1B149D3A4F37896F0D6C3D5924E7；依來源建立 9 欄 PK(productno,productversion) 的 tblprdpackingrulemap 與 118 欄 PK(mono) 的 tbloemobasis，另含來源索引。兩表只授 SELECT，沒有 INSERT／UPDATE／DELETE。
- Catalog 回讀：0133 的 12 張表均為 SELECT=true、DML=false；既有 rule basis 41 欄與來源 PK 保持，新增 map／MO 表欄數、PK 與 PD113／OE201 來源註記相符，兩表列數均為 0。沒有建立生產工單或包裝規則資料。
- WP601 登入保護唯讀 API 已部署至正式 ymes-api：產品版本查規則與已發行工單查規則。API image sha256:80ad6d0904786de00371c44b3d06c04acd68056902987d15169fca3dacea79e3；回復 image sha256:bd3b6a4a83c4f7c844466ac140da7332038f477144e371a1a1e022ac23448409，舊容器保留停止狀態。release artifact SHA-256 D2FBB0D89C8284FCE48278429486AD6CA0BCEDDC187AB0A89412BC6583DEF3FD；YMes.Api.dll SHA-256 0677641B8954879F27F5BD28F537DD29626C9313901CD54D674621C0486A52CE。只更新 API，Web、master Web 與 Yakuyama 容器均未變；ready=200、匿名 endpoint=401、API 容器 healthy。
- 正式 app-browser Demo 驗證 WP601 三層選單與頁面仍載入、寫入操作維持 disabled；產品未對應規則及不存在工單回 404，超長產品版次回 400。隔離 QA clone 已驗 wildcard current、明確版次、重複 current 409、非法 LevelMax 409、缺少對應／未發行工單 404、輸入界限 400，以及既有包裝清單／內容端點回歸；測試列與臨時帳號已移除。正式來源表為空，故沒有用假業務資料宣稱正向 mapping 查詢。
- .NET 9 Release publish 成功，只有 NU1900（NuGet vulnerability feed 無法連線）。資料庫紀錄及 API 契約見 [WP601 模組文件](modules/WIP/包裝作業.md)；Vue Production 頁面接線列於 [公司待辦](../todolist_officepc.md)。

## 最新：WIP WP603 在製品庫帳務結構（0131／0132，2026-11-29）

- 從 GitHub `main` `2fc56f2` 接手後，以 PPK／SSH 在 PostgreSQL 14.24 只讀核對九張 WP603 表及相關共享 WIP 表。九張來源表有三張已存在於 `YMES`，六張在所有 schema 均缺少：`tblinvwip_incoming`、`tblwipcont_error`、`tblinvscrinbasis`、`tblinvscrindetail`、`tblinvscrincomponent`、`tblinvscrinfailbin`。既有 `tblinvwip_componentscrap`／`tblinvwip_failbin` 欄位、PK 及 BaseLotNo 索引符合來源；`tblinvwipinventory_component` 的 13 欄與四欄 PK 符合來源，但 migration 0074 漏了 Oracle 的三欄獨立唯一索引 `PK_TBLWIPINV_COMPONENT`。
- 既有 Component Inventory 表在變更前為 0 列、該三欄鍵重複組數為 0；因此以獨立 migration 0132 補回來源索引。0131 建立六張空來源表與 `TBLWIPCONT_ERROR` 的兩個來源非唯一索引。兩份 migration 均依 `database/reference/mestest_wip_wp603_create.sql`，未重建既有表或寫入業務資料。Forward SHA-256：0131 `85F9D398C2845F3BE6242B47CF2B9C4C0FA7120FCBC3E0D8F41A55B03A474155`；0132 `FBACC41396AA038D7746643D9D58D48B3AFEDB8BEA9EE2A9CDBE7C9D66A7DF14`。Rollback SHA-256：0131 `983E9069C3588A10879EB8C5565933835F13ACFD2C67D29CD4DB2828D18DEFEF`；0132 `D235406718B1F82C1E1D02FAC323A15C2530EAF290154F43C90C2D51DCDD1DD5`。
- 正式套用前在 PostgreSQL 交易中分別演練 0131／0132 forward 後整體 rollback。變更前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp603-0131-0132-20261129.dump`：1,009,458 bytes、SHA-256 `d754daad8c9b306b72241101033a6617948bd0655219b96ad434591f393a7b5d`、`pg_restore --list` 2,724 entries、root:root／0600。
- 正式套用並回讀：WP603 九張表全在 `YMES`，來源欄位／PK／索引均符合；六張新增表仍為 0 列。`ymes_app` 對六張新表只有 SELECT，沒有 INSERT／UPDATE／DELETE；既有三張表的 ACL 未由本次變更調整，其中 Component Inventory 原有 UPDATE 權限保留。八張已核對的共享 WIP／Bin 表存在且 `ymes_app` 有 SELECT。
- app-browser 正式站 `/YMES/WIP/WipInventory` 已確認八個可見分頁與現有停用保護仍在；查詢、選列／編輯／新增／刪除及轉庫按鈕皆 disabled，無示範資料，console 無錯誤。這次只變更資料庫結構，未部署或修改 API／Web。庫存查詢 API 與跨表交易仍待補齊；公司端需交付 THEIL 分支 Form 差異及八分頁實際查詢／排序來源，詳 [WP603 規格](modules/WIP/在製品庫帳務維護.md)、[家用待辦](../todolist_homepc.md) 與 [公司待辦](../todolist_officepc.md)。

## 最新：WIP WP301 設備上料來源 schema（0130，2026-11-29）

- 以 PPK／SSH 唯讀盤點 WP301 18 張直接查詢資料表及所有 schema（2026-11-29）：11 張依賴表原已存在；六張缺少但有可信 MESTEST PostgreSQL CREATE reference；當時 `TBLINVWIPINVENTORY_RAWLOG` 也缺少，尚無可信 Oracle DDL／metadata。沒有讀既有業務列，也沒有同名跨 schema 衝突。其 Oracle DDL／metadata 已由公司端於 2026-12-01 後續補交，見本檔最新 RawLog 交接段。
- Migration `0130_wip_wp301_mount_schema.sql` 依已核來源建立四張 WP301 專用表 `TBLWIPEQPMATERIALSTATE`、`TBLWIPEQPMTLSTATE_COMP`、`TBL_BINKLESSMAPSTATE`、`TBL_BSUBSTRATEMAPSTATE`，以及兩張已供其他模組使用來源結構的缺表 `TBLOEMOMATERIALLIST`、`TBLOPAREA`。沒有重建已存在的 `TBLOEMOMATERIALSTATE` 或其他共享表，沒有新增猜測 FK／索引／trigger。正式套用時 SHA-256 為 `F338961AE78E321F622E3269066C0257AE572372C0DD4ACC9726A663E0A19DCF`；套用後只修正檔頭註解、可執行 SQL 未變，repo 檔案 SHA-256 為 `C134E60B6D37A168DB3D369333D5C510EB8A85238F7396D99C75159F2683F7FD`。Rollback SHA-256 `39CB59F2B361FFD62EEB804A1F7DD547D8214D93818473B54B0F6F0409DDEFF5`。
- 套用前在正式 PostgreSQL 交易內演練 0130 forward→rollback→forward，再整體 rollback；之後套用前備份 `/opt/ymes/backups/ymes-before-wp301-0130-20261129.dump`：993,021 bytes、SHA-256 `4480e7a20b0ed6280317ce8a3c6a839dfc5c76e78bb160f307965bc677dbc90f`、`pg_restore --list` 2,693 entries、root:root／0600。
- 套用後 catalog 回讀：四張 WP301 專用表為 20／13／18／19 欄，複合 PK 均依來源；MO Material List 70 欄、PK `(MONO,MATERIALNO,OPNO,SUBSTITUTEMATERIALNO)`；OP Area 4 欄、PK `(OPNO,AREANO)`。六張新表及既有 `TBLSMDSMTAREAEQPMAP` 僅授予 `ymes_app` SELECT；六張新表與該 SMD 對照表均無 INSERT／UPDATE／DELETE 權限，`ymes_app` 無 YMES schema CREATE。
- 六張新表的空列檢查全為空。WP301 Production API、writer commands 與部署尚未完成；app-browser 確認正式頁面顯示服務未提供、查詢／選擇／上料／下料／移序控制停用、console 無錯誤，按「關閉」返回主選單。本 migration 不建立上料交易。RawLog DDL／metadata 後由公司端於 2026-12-01 補交；家用端需先比對 live schema／encoding，詳 [公司待辦](../todolist_officepc.md) 與 [WP301 規格](modules/WIP/設備上料.md)。

## 公司端 WP301 RawLog MESTEST source DDL／metadata（2026-12-01）

- 以 Windows PowerShell 5.1、`Oracle.ManagedDataAccess.dll` 和本機受保護 Oracle profile 唯讀取得 `MESTEST.TBLINVWIPINVENTORY_RAWLOG` 的 `DBMS_METADATA.GET_DDL` 與 dictionary metadata。未查業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，也未輸出或提交連線秘密。
- 20 欄、7 個 NOT NULL、無 DEFAULT；複合 PK／唯一索引為 `(INVENTORYNO, MATERIALNO, MATERIALLOTNO, EVENTTIME)`。沒有 FK、額外 unique/check、trigger、table/column comments；未找到該表 synonym 或符合名稱模式的 sequence。字元集 AL32UTF8，8 個 VARCHAR2 欄位均為 BYTE 語意。原始 Oracle DDL、metadata 和 CREATE-only reference 分別為 `database/reference/mestest_wip_wp301_rawlog_source_ddl.sql`、`mestest_wip_wp301_rawlog_metadata.txt`、`mestest_wip_wp301_rawlog_create.sql`。CREATE-only 以 PostgreSQL UTF8 為前提，含 byte 長度檢查；家用端須先核 live schema／encoding 再判斷 migration。


## 最新：WIP WP601 包裝作業來源 schema（0129，2026-11-29）

- 家用端以桌面 PPK／SSH 唯讀核對 PostgreSQL 14.24 的正式 `YMES` schema 與所有其他 schema。WP601 MESTEST reference 共 19 張功能表；其中 `tblwipmolinepackrelation` 已存在，其餘 18 張都缺少。未讀取業務資料列。
- 套用 migration `0129_wip_wp601_packaging_schema.sql` 建立缺少的 18 張空來源表，直接依 `mestest_wip_wp601_create.sql` 欄位／型別／nullable／default／PK 建立；沒有建立不存在的通用 `TBLWIPMOLINEPACKL`，沒有重建 Relation、加 FK／trigger 或新增猜測索引。Migration SHA-256 `010B5D468B03AF2C3744B8A47EDFEAE5CED7B42316858E52352E96768A99F37F`；rollback SHA-256 `77483A59D90A402DFFC682FC8D2F73FA44CCF8EE6CB4C695CE34A940669A7785`。
- Catalog 回讀確認 19 張表共 202 欄、17 個來源 PK；`TBLWIPMOLINEPACKRELATION` 保持 5 欄、無 PK、兩個來源非唯一索引；`TBLINVPACKMERGELOG` 保持無 PK／索引。18 張新表上的 `ymes_app` SELECT／INSERT／UPDATE／DELETE 均為 false；既有 Relation 維持 SELECT only。未新增資料庫寫入權限，schema CREATE 權限維持 false。
- 以正式站 app-browser 開啟 `/YMES/WIP/PackingMOLine`：頁面顯示 Production API 未接入，資料／寫入按鈕維持停用；按 Close 返回主選單。沒有部署 Web／API，也沒有建立業務資料列。Migration 與 rollback 在同一個 PostgreSQL 交易內演練後 rollback，確認兩份 SQL 可執行且回復保護有效。
- Migration 當時沒有先建立專屬 0129 變更前備份。完成後立即保存目前狀態檢查點 `/opt/ymes/backups/ymes-after-wp601-0129-20261129.dump`：993,021 bytes、SHA-256 `4424eacac25482624896873eec591d7269c2da2605ea0f6644eb1179c4796cba`、`pg_restore --list` 2,678 entries、root:root／0600。較早的 WP913 前置備份不是完整的 0129 回復點；0129 rollback 會在任何新表有資料時拒絕刪表。
- 寫入 API、最小 DML 授權、包裝併箱／拆箱外掛、標籤列印與跨表交易尚未實作；完整待補的原生方法／SQL／外掛契約列於 [WP601 規格](modules/WIP/包裝作業.md)、[家用待辦](../todolist_homepc.md) 與 [公司待辦](../todolist_officepc.md)。

## 最新：WIP WP507 預先等待唯讀查詢（0126，2026-11-28）

- 以桌面 PPK／SSH 對 PostgreSQL 14.24 的 `YMES.tblwipfuturewait` catalog 核對；表已存在，7 欄、PK `(lotno,opno,waittime)`。只查 catalog／權限，未讀業務列。
- Migration `database/migrations/0126_wip_wp507_future_wait_read_access.sql` dry-run 後套用；只授予 `ymes_app` SELECT，回讀為 SELECT=true、INSERT／UPDATE／DELETE=false。rollback 僅撤權、不刪表或資料。套用前備份 `/opt/ymes/backups/ymes-before-wp507-0126-20261128.dump`：957,771 bytes，SHA-256 `92182ceef50a16bab1093b441da1696d03b6b12d2a76d24d7e0010e0e36eb5b0`，`pg_restore --list` 2,607 entries，root:root／0600。Migration SHA `7291CC88488BF9B0281B1D1DBB13EE16980D335C11DF05052E8CEE2A48E86035`；rollback SHA `ABCEDDC604E183A10A2B5E821444B1E76B9C3E4D586759DFE10785B506E46E10`。
- 建置 WP507 GET 查詢與 OP lookup，正式 Vue 查詢／分頁接線。API `.NET 9` Release build 成功，NU1900 僅為 NuGet 弱點 metadata 無法連線；Vue type-check 與 Vite production build 成功，Vite 顯示大型 bundle 警告。已部署 API/Web `wp507-future-wait-20261128-a1`；容器 healthy、readiness 200、匿名 API 401；只更新 YMES API/Web，其他專案容器保持運行。app-browser 驗空查詢提示、Lot／OP sentinel、Start／End 條件與 OP lookup，無結果顯示正確，Close／重進正常。沒有正式列可驗證分頁正向結果；Release POST 仍未開放。
- 完整規格與尚待事項見 [WP507 預先等待解除](modules/WIP/預先等待解除.md)及 [家用待辦](../todolist_homepc.md)。

## 最新：WIP WP509 未解除異常單權限來源表（0125，2026-11-28）

- 以 PPK／SSH 在 PostgreSQL 14.24 對 YMES catalog 執行唯讀檢查：WP509 所需 ERF Basis／BatchLot／LotDisposition／HoldReason／Disposition／OCAP Disposition／附件、Lot／OP／Product／Customer 與 TBLUSRUSERGROUP relation 均已在 `YMES`；唯缺 `XX_TBLQCHOLDPRIV`，其他非系統 schema 也沒有同名表。未讀取既有業務資料列。
- 依公司已提供的 MESTEST DDL／metadata／CREATE-only 建立 migration `0125_wip_wp509_hold_privilege.sql`，SHA-256 `E0340DD46BF409418ADB9F34FBB1E4C4BA945BB823E6A62C1FC5542F9F6F247C`；rollback SHA-256 `B851063A49C48DA3E35788A6DC1C49504800F194FC29A47C35107CF7D8AB6F31`。執行前交易回滾 dry-run 通過，再做正式備份。
- 備份 `/opt/ymes/backups/ymes-before-wp509-0125-20261128.dump`，955,633 bytes，SHA-256 `4697b5fa7bb301f7a2807656fd4e67f93598465340531e8eb0ef1a49c8ae8259`，`pg_restore --list` 2,603 entries，owner root:root／mode 600。套用後 live readback 為 18 欄、全部 NOT NULL、15 個權限旗標 DEFAULT 0、PK `(GROUPNO)`／只有 PK index、無 trigger；新表 0 列。
- `ymes_app` 對新表 SELECT／INSERT／UPDATE／DELETE 全為 false；`TBLUSRUSERGROUP` 也未授予 app 權限。沒有搬入群組或權限資料、沒有開放 WP509 API／command；在可信授權列與群組語意到位前維持 fail closed。migration 與 WP509 模組規格見 [未解除異常單](modules/WIP/未解除異常單.md)。

## 最新：WIP WP511 等待處置授權來源表（0124，2026-11-28）

- 家用端以桌面 PPK／SSH 唯讀核對 PostgreSQL 14.24 的 YMES schema；XX_TBLWAITPRIV 與 TBLUSRUSERGROUP 在所有非系統 schema 均不存在。TBLWIPWAITBASIS、TBLWIPWAITLOTDISPOSITION、Lot／OP／Process 主要來源表已存在。catalog 未找到可辨識的 migration history 表，因此不以 repository 檔案存在推斷 migration 狀態。
- 依 MESTEST 原始 DDL、metadata 與 PostgreSQL CREATE-only reference 建立 0124_wip_wp511_wait_privilege_tables.sql，SHA-256 AC63C5952DDFC8F28E8D950F134340FB4FF199928444FFFAC564FE5F9699F8C3；rollback SHA-256 D488A06E9CDF97B2182D32D240CF1A0F390D6C097D716B4DDCAC95065AA4DB6E。0124 建立 6 欄 TBLUSRUSERGROUP／PK (USERNO,GROUPNO,GROUPTYPE,AGENTOF) 與 14 欄 XX_TBLWAITPRIV／PK GROUPNO；只保留來源主鍵，沒有新增外鍵、trigger 或業務資料，並明確撤銷 PUBLIC／ymes_app 權限。
- forward migration 在正式連線以交易 rollback dry-run 通過，之後才備份並正式套用。套用前完整 custom-format 備份 /opt/ymes/backups/ymes-before-wp511-0124-20261128.dump：952,407 bytes、SHA-256 141cf11ebff0ff525188f723a2bd7eed4d65e7699799f4a5da463ea675f7af95、pg_restore --list 2,595 entries、owner root:root／mode 600。
- live catalog readback 確認兩張表來源註解／欄位／PK 正確、各 0 列；ymes_app 對兩表 SELECT／INSERT／UPDATE／DELETE 全為 false。資料庫只有 schema 已建立，尚未授予 API 權限、建立群組／處置權限資料或部署 WP511 API。
- WP511 原始 Service/Core 邏輯與七個子窗交易仍待家用端核實；目前沒有 WP511 網頁操作可驗。app-browser／GitHub 同步本輪未完成，追蹤於 todolist_homepc.md。


## 最新：WIP WP210 Carrier Detail Log source schema（0113，2026-11-28）

- 以 PPK／SSH 唯讀盤點 WP210 17 張 Core 直接依賴表；正式 YMES 原有 16 張，`TBLWIPCARRIERSTATEDETAILLOG` 在所有 schema 都缺少。依 `database/reference/mestest_wip_wp302_source_ddl.sql`、`mestest_wip_wp302_create.sql` 與 metadata 建立空表，沒有查詢或匯入 MES 業務列。
- Migration `database/migrations/0113_wip_wp210_carrier_detail_log.sql` SHA-256 `2AB8CD2DC883484D07959A787E3FC7A927CD4DCD7678F357FD0287240E1927EC`；rollback SHA-256 `668CD240759BDFBE7251217FFA3398B509DA453B4E62A0D4BDA1DA3F89BFF5A6`。執行前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp210-0113-20261128.dump`，924,211 bytes、SHA-256 `6e15f1559810d5433c68bc982121a1cc10056385efe8a9fc702bae2a709ad600`、`pg_restore --list` 2,541 entries、owner `root:root`／mode 600。
- 0113 forward dry-run 在正式 PostgreSQL 交易中建立後立即 rollback；rollback dry-run 暫時 DROP 後也立即 rollback，獨立回讀確認表仍存在且為空。再於套用前比對遠端 SQL checksum、建立完整備份，最後在 advisory-lock transaction 正式套用。catalog 回讀 18 欄／9 個來源 NOT NULL 欄、無 defaults、PK／unique／FK、索引或 trigger；`ymes_app` 對新表無 SELECT／INSERT／UPDATE／DELETE，YMES schema CREATE 仍為 false。
- 17 張 direct dependency 中其餘 16 張表沿用原有 YMES schema。`ymes_app` 對部分既有表尚無讀寫權限，尚未為 WP210 endpoint 增權；WP210 API／正式交易仍未實作或部署。Helper 間接表及 BR TransferLot 的交易一致性需在寫 API 前持續核實。

## 最新：WIP WP209 Bin／Carrier source schema（0111–0112，2026-11-28）

- 唯讀盤點 WP209 的 25 張 Core 直接依賴表後，確認 `TBLWIPSPLITCONTENT_BIN`、`TBLWIPCARRIERSTATE`、`TBLWIPCARRIERSTATEDETAIL` 在所有 schema 都不存在；另外 21 張已有 YMES source table。依 MESTEST references 建立空表 migration 0111／0112，沒有執行 Oracle DDL/DML、讀取業務列或匯入資料。
- 0111 `database/migrations/0111_wip_wp209_splitcontent_bin.sql` SHA-256 `29439AAD64251995563AB28D54087D77B62808221F1CA877E69C2017D73E8A23`，rollback `C4D2A776370C6E8ACA8F73464D387BB6048B8BD3D731BFB19086501F891B3B2D`。套用前備份 `/opt/ymes/backups/ymes-before-wp209-0111-20261128.dump`，918,809 bytes、SHA-256 `f1de152c3dbb21006affaf76b96bd55aa3ae46528734909da4c4c28ce6a6e20c`、`pg_restore --list` 2,529 entries、owner `postgres:postgres`／mode 600。新表 22 欄、PK `tolotserial`；20 個 numeric bin/pass/fail 欄為來源 `DEFAULT 0 NOT NULL`，`fromlotserial` 為 `DEFAULT 'N/A' NOT NULL`；無 FK／trigger／非 PK index。
- 0112 `database/migrations/0112_wip_wp209_carrier_sources.sql` SHA-256 `E47ACB5CF987C8A5D22DD3B705C9563079A559859395C3B6661BBAFFB68F2A30`，rollback `2FE13A86EC9D773D1A818FE58CD7BFD530CF6B76B5B326FF5DA03AA5A0BEFF96`。套用前備份 `/opt/ymes/backups/ymes-before-wp209-0112-20261128.dump`，921,192 bytes、SHA-256 `cac34a9ada2afef01e6a64f961a80ed7a5d526769d03afce7be13c5fd6802e00`、2,533 entries、owner `postgres:postgres`／mode 600。CarrierState 6 欄、PK `carrierno`；CarrierStateDetail 11 欄、無 PK／unique、保留來源 `componentno` 非唯一 index；兩表均無 FK／trigger。
- 0111／0112 獨立 catalog 回讀三表全空；`ymes_app` 對三表無 SELECT／INSERT／UPDATE／DELETE，也無 YMES schema CREATE。25 張 direct table 中目前唯一未建的是 `TBLWIPSORTERBINDATA`：公司 MESTEST 目錄查無可見物件，repo 也無 source DDL／CREATE-only；LED_PKG 分支保持不交付，不能猜表結構。WP209 正式 API 尚未實作／部署；其它既有 table 的 endpoint 最小權限也尚未新增。

## 最新：WIP WP207／WP208 共用來源表（0110，2026-11-28）

- 家用端用 PPK／SSH 唯讀盤點 WP208 handoff 列出的 26 張直接依賴表：9 張在所有 schema 都缺少，且有已交付的 MESTEST DDL／CREATE-only reference；其餘 17 張沿用 YMES 現有來源表。依可信 references 建立空表 migration `0110_wip_wp207_wp208_shared_sources.sql`，SHA-256 `142421E1906A073691C6543F306AF3FBF39B6A4FF566BA2112E7AAFFB0717F43`；rollback SHA-256 `CFD094BAE65E53A2437DD87365A563B80AB34303FDEB291703787E99C941287B`。套用前備份 `/opt/ymes/backups/ymes-before-wp207-wp208-0110-20261128.dump`，904,287 bytes，SHA-256 `a6d408c98c9522ba28c91a59d71abfcf7c18533d431e7d6958024826c02cd3ab`，`pg_restore --list` 2,496 entries；owner `postgres:postgres`、mode 600。
- 新表欄位數：`TBLPRDOPATTRIB` 14、`TBLWIPCOMPONENTPROPERTY` 5、`TBLWIPCOMPONENTSTATE` 34、`TBLWIPCONT_ATTRIB` 6、`TBLWIPCONT_COMPONENTATTRIB` 6、`TBLWIPLOTPROPERTY` 4、`TBLWIPTEMP_ATTRIB` 14、`TBLWIPTEMP_COMPONENTATTRIB` 12、`TBLWIPTEMP_LOTSTATE` 17。來源 PK 對齊；ComponentState 保留來源兩個非唯一索引。來源未定義 PK／index 的 CONT／TEMP tables 維持無鍵無索引，不造唯一鍵。
- 0110 已在單一 guard／advisory-lock transaction 提交；獨立 catalog 回讀九表均空、無 FK／trigger。`ymes_app` 對九表均無 SELECT／INSERT／UPDATE／DELETE；沒有 YMES schema CREATE。未讀或匯入 Oracle／MES 業務列，也未部署 WP207／WP208 API。
- WP208 handoff 的依賴表段落標稱 27 張、實際枚舉 26 張；`TBLWIPCONT_COMPONENT` 有既有 CREATE-only reference，但未被枚舉為 Core 直接依賴。家用端未建立它；待公司端從原始 Core 確認是否為漏列的第 27 張，再核 live schema。WP207／WP208 handoff 分別見 [WP207](modules/WIP/分批處理.md)、[WP208](modules/WIP/分批處理_元件.md)。

## 最新：WIP WP207 六張 Oracle source 表（0109，2026-11-28）

- 家用端先以 PPK／SSH 唯讀檢查所有 schema，確認 `tblemsdispatchstate`、`tblwipautomerge`、`tblwipcont_employee`、`tblwiplotopecnrecord`、`tblwiposbasis`、`tblwiposdetail` 均不存在；只依 MESTEST source DDL／metadata 建立六張 YMES 空表，migration `0109_wip_wp207_split_source.sql` SHA-256 `8529437E2C27F00C69BA0280286C94B6BF01F7CAA7E7438CCD930406A4015097`，rollback SHA-256 `9A3C658A6C5CAC5F1377F5F08F206218478C8BA0234CBA91605518D9CEEB4735`。套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp207-0109-20261128.dump`，894,281 bytes，SHA-256 `83076aaaec704e53d88bd4cc069d135cb1b99f172c7b40a2cabf48e185ef33e1`，`pg_restore --list` 2,470 entries；備份 owner `postgres:postgres`、mode 600。
- 正式 migration 在單一 guard／advisory-lock transaction 提交。獨立 catalog 回讀欄位數為 3／3／12／9／23／14，PK 與 MESTEST 一致；`TBLWIPCONT_EMPLOYEE` 無 PK／unique，三個來源 index 均 non-unique。六表均無業務列、FK、trigger；`ymes_app` 尚無六表 SELECT／INSERT／UPDATE／DELETE，亦無 YMES schema CREATE。未複製 Oracle 業務資料，未重建既有共用表，未部署拆批 API。
- 0109 rollback 會檢查六表都存在且全空才 DROP，沒有 CASCADE。WP207 API 的最小權限應在各 endpoint／寫入交易完成後另行設計與 migration；此紀錄不代表正式拆批功能已可用。實作脈絡見 [WP207 分批處理模組紀錄](modules/WIP/分批處理.md)。

## 最新：HOME WIP WP303／WP304 schema 與 API（2026-11-28）

- 家用端使用 PPK／SSH 核對正式 YMES PostgreSQL catalog；`tblwipeqpconsumestatus`、`tblwipeqpconsumelog`、`tbleqpconsumebasis` 原先都不存在。依可信 MESTEST source 建立空表：0101 對齊 Status 9 欄／EquipmentNo+ConsumeNo PK、Log 7 欄／EquipmentNo+ConsumeNo+ConsumeSeq PK；0102 對齊 Consume Basis 8 欄／EquipmentType+ConsumeNo PK。欄位、型別、長度、NULL 及 PK 已從 live catalog 回讀；三張新表各 0 列，沒有複製 MES 業務列。
- 0101 SHA-256 `105DDAD6083C0CEF2B1DC541CA63B48EDA3931B0866C2163AE18427923FCA04B`，rollback `682AC0D27034B4A1A77257509EC7C063C7DD025DEDE59AE80E0C3C418BC4C106`。執行前 custom-format 備份 `/opt/ymes/backups/ymes-before-wp303-0101-20261128.dump`，867,821 bytes、SHA-256 `a25ebbc4ac621f68298741b365154ef6e9715cd55c872575cd608dd5a1d21c05`，`pg_restore --list` 2,392 entries。
- 0102 SHA-256 `FCF8C613930FA3683CABE6CEDBBE64AB4FC9AE2085285052D11A3B0D2C707BF2`，rollback `255D529580143D63A347D180F15432B0C6DC4AC23CF082BA842DC7983F2C167E`。執行前備份 `/opt/ymes/backups/ymes-before-wp304-0102-20261128.dump`，873,311 bytes、SHA-256 `fab2daf8aa4421672ae4bcc0f792dc08c04a213f7f79f8ab297871d9b5d722d1`，2,407 entries。
- 0103 SHA-256 `169006B0735B46754F720134894D93DE691806E425E95A94AD65AD63270713BF`，rollback `09050556D25D6078EF5D91A896EC224C0F4CF68032BC0F974989E4D3BC54D742`。在既有設備主檔新增 YMES-only partial index `ix_wp304_equipment_lookup`，支援 IssueState=2／非 Chamber 設備排序；執行前備份 `/opt/ymes/backups/ymes-before-wp304-0103-20261128.dump`，875,695 bytes、SHA-256 `4fac6faf99222076f1a0775599637bde1c4d2aa65c77885748628f966886dd0f`，2,414 entries。上述備份均 root:root、mode 600。所有新增 query index 均非 Oracle source index。
- `ymes_app` 權限已回讀：Status SELECT／INSERT／UPDATE／DELETE，Log SELECT／INSERT，Consume Basis 與既有 Equipment Basis 僅 SELECT；Log UPDATE／DELETE 與 Basis DML 均未授予。三張 WP303／WP304 表 Status／Log／Basis 仍各 0 列，未讀寫或匯入業務資料。
- WP303 最小權限 migration `0104_wip_wp303_consume_status_write_grants.sql` SHA-256 `4CE58E10882EF80D8B7EF5EAFC7A462735FC630111F47C379043FA0F38A9A7ED`，rollback SHA-256 `B8D87AE42310E3E0AB9B6CBE825AB8D823BE56D026F28B196DFD8D6B08ED1D74`。已於 2026-11-28 套用正式 YMES；套用前 custom-format 備份 `/opt/ymes/backups/ymes-before-wp303-0104-20261128.dump`，876,494 bytes、SHA-256 `ca4d7dccd7a179f12ddf0706e5d5a52419e93b2411452a64af3403133bc8d2d3`、`pg_restore --list` 2,416 entries；root:root、mode 600。相同 migration 先在獨立 disposable PostgreSQL QA database 通過 CRUD、CAS 衝突、Reset、併發序號守門、原子刪除與故障回滾，QA DB／role 已移除；未觸及正式業務列。
- API-only release `wp303-wp304-api-20261128-a1`，來源 commit `147f83a2177319d1adc69835850d50e777ce90f8`；封裝 SHA-256 `98EC090D5CA961319B8C44E47CC857AE3A734175E3285F2FF45C0B7C24A84C50`，`YMes.Api.dll` SHA-256 `ACEE4F2B3B44C06B93B7E4591387437F78F3F0F31A273B6075594B996F601A7C`。正式 image `ymes-api:current` 為 `sha256:60212b445a6d0043d20b9a51a65d3990290067a413322f7676ad769b4abb9305`；回復 tag `ymes-api:before-wp303-wp304-api-20261128-a1` 保留前版 `sha256:ef6c55545894a2ae7d9c96adf5e16e3ba61f5bca39246da2bdcba35975b1cc51`。Readiness=200、容器 healthy。Demo session app-browser 查 WP303 現況及設備 lookup、WP304 日期範圍歷程、WP306 日期範圍歷程皆回 `[]`；WP307 filter-options 對合成不存在的 AreaNo 回 404「找不到已核准的區域」。匿名 WP303 API 回 401。沒有新增正式測試列。僅替換 `ymes-api`；`ymes-web`、`ymes-master-web`、`yakuyama-web` 容器 ID 未變。WP303／WP304／WP306／WP307 Production UI 仍由公司端接線；沒有藉空結果宣稱正向資料操作已驗收。
- 主機原根磁碟 100%／392 MiB 可用；唯讀檢查發現 `/var/log/journal` 1.8 GiB。僅輪替並縮減舊 archived journal，釋放 1.1 GiB；另設 systemd journald drop-in `/etc/systemd/journald.conf.d/90-ymes-storage.conf`（`SystemMaxUse=1G`、`SystemKeepFree=2G`），服務 active。發行後根磁碟 98%／1.6 GiB 可用；沒有 prune Docker cache／image 或刪除其他服務、備份、releases。
- 以 `ymes_app` 在 RepeatableRead／READ ONLY 交易執行 `EXPLAIN`；設備 lookup 可走 `ix_wp304_equipment_lookup`，耗品 lookup 可走 `ix_wp304_consume_basis_lookup`，設備精確條件可走 Log equipment index，日期範圍可走 Log createdate index。僅看計畫，未執行 ANALYZE 或讀取既有業務資料。
- .NET 9 API 的登入保護唯讀 WP304 歷程 GET 與 equipment／consumables lookup GET 已隨上述 API image 部署；WP306／WP307 route 也在正式 image 並完成 app-browser API read checks。Production UI 仍 disabled，正式 Log／Basis 與 QC 歷程表均無正向資料。沒有可供 positive WP303 lookup 驗證的 IssueState=2 設備，也沒有以正式假列驗證。詳 [WP304 模組紀錄](modules/WIP/設備耗品歷程.md)、[WP303 模組紀錄](modules/WIP/設備耗品現況.md)。

## 最新：WIP WP106 上工現況唯讀 API 與 schema（2026-11-27）

- 家用端以 PPK／SSH 先唯讀確認正式 PostgreSQL 的 `tblwipoperatorstate`、`tblwipoperatorlog`、`tblwiplotloginstate` 在所有 schema 均不存在；未讀取任何操作員或上工資料。依 MESTEST source DDL（WP104／WP305 reference）建立三張空表，欄位數 7／15／16，PK 與 `i_tblwiplotloginstate_01(loggroupserial)` 對齊來源；migration `0097_wip_wp106_operator_online.sql` SHA-256 `DF1F18CADFFA82E1092084AB2EB7E1A027E02B14874F22CD2EEF645C52D83F8B`，rollback SHA-256 `FAD5F8F198F52A7C4DE73C2A92F5CE8C3F234DBDFAC8AF648E184DC9782D4BAE`。
- 套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-0097-wp106-20261127.dump`，828 KB，SHA-256 `ad1d5acdf118631db1045f7a415e508f31ddbc05d2390c36b5b49ab8d6db01fa`；`pg_restore --list` 通過。套用後 catalog 確認三表合計 0 rows；`ymes_app` 僅 SELECT，INSERT／UPDATE／DELETE 均 false。未匯入或修改業務列。
- 新增登入保護、RepeatableRead／read-only、參數化且有界的 `GET /YMES/API/api/wip/operator-online`：OP／Area／Equipment／外部 Lot 篩選合併為 `LoginPlaceNo` 精確聯集，回傳穩定排序頁面，預設 50、上限 100 列；無條件查詢仍有上限。工作樹中的正式 UI 已接唯讀查詢及前後頁，未接正式 lookup／SignOut。
- API .NET 9 Release 與 Web production build 成功；API 預設 Release 輸出被既有本機程序鎖定，改用隔離輸出目錄建置。唯一警告為離線時無法取得 NuGet vulnerability feed，不影響編譯。家用端本機 app-browser 以正式環境、遠端 PostgreSQL tunnel 驗收：無條件查詢與不存在 OP 條件均回 0 筆；51 字元 LoginPlaceNo 收 400 防呆；無資料時上一頁／下一頁停用，正式 SignOut 與 lookup 停用，Close 返回主選單。未寫入正式業務資料。
- 2026-11-28 正式端回歸：WP106 已由現行 `wp510-wait-read-20261128-a1` API image／`wp510-wait-read-20261128-a2` Web image 提供；readiness 200、匿名 endpoint 401。Demo session 開啟正式頁後空條件與不存在 OP 均回 0 筆，51 字元條件回 400；空資料時分頁／lookup／SignOut 停用，Close 返回主選單。未寫入正式業務資料；2026-11-27「尚未部署」狀態已過期。
- `ExecuteClockOut`／`funSHR_CO_EMP_ClockOut` 的 SID、工時、多人加工及 LotLoginState 副作用尚待公司端來源核實，因此未開放寫入。

## 最新：RPT RT609–RT611 ERP 報工撤銷 live catalog 核對（2026-11-27）

- 家用端以 PPK／SSH 對正式 PostgreSQL 的 catalog 唯讀查詢三個 EAI／ERP 取消報工模組依賴：`tblerpworkrpt_summary`、`tblerpworkrpt_eqpsummary`、`tblerpworkrpt_detail`、`tblwipcont_resource_share`、`tblerpworkrpt_detail_eai`、`tblerpworkrpt_detail_e10icd`、`tblwipcont_employee_multiuser`、`tblmesautorunjob`、`tblmesautorunqueue`。
- 三個模組涉及的九個不同目標表在所有 schema 均不存在；無欄位、PK／unique、索引或業務列可比較，`ymes_app` 權限也無從核對。未執行 migration、未新增 CREATE SQL、未讀寫業務資料。
- 直接 ERP report／AutoRun source DDL 與 metadata 尚缺，故不猜表或實作依賴這些表的 API。公司端待以原生 MESTEST 來源唯讀提供可信 DDL／字典 metadata；詳 [RT609](modules/RPT/取消報工單_TipTop_RT609.md)、[RT610](modules/RPT/取消報工單_T100_RT610.md)、[RT611](modules/RPT/取消報工單_E10ICD_RT611.md)。

## 最新：RPT RT607 預計完工查詢依賴表（2026-11-27）

- 以家用端 PPK／SSH 唯讀核對正式 YMES PostgreSQL；`YMES` schema 缺少 `tblwiplotprocess`、`tblprsnoderelation`、`tblprdopdescription`、`tblprdruntimesetup`、`tblprdproductprocess`、`tblprdoparea`、`tblwiplotoparea`。其欄位及 PK 依 repo 已有 MESTEST source DDL／CREATE-only references，不新增來源以外的 FK／索引。
- migration `0094_rt607_route_dependencies.sql` SHA-256 `EFFBB5BE20934C373C7920CA53110DA77D30659153C8A39663E9F4F0CBBD0F90`，已在正式 `ymes` 以單一交易套用並回讀成功；rollback 位於同目錄，會拒絕在任一表已有資料時刪表。套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-0094-rt607-20261127.dump`，808 KB，SHA-256 `4f5a571a56fcec0820ea612e02e742e52fda01142779624d7f0073d145731af1`，`pg_restore --list` 通過，權限為 root:root 600。
- 回讀新表欄位數依序為 13／7／9／20／16／5／5；原生主鍵均符合 source，只有 TBLPRDRUNTIMESETUP 按來源沒有 PK／index。`ymes_app` 對七表均 SELECT=true，INSERT／UPDATE／DELETE=false。新表均無業務列；原有六張 Lot／PRS／OP／Module／Product 來源表也各 0 列，因此正式 RT607 沒有可查詢／正向驗證的生產批。
- 目前僅完成 RT607 schema 基礎。`LoadRunCardData` 的 PASS graph／分岔／OP group mapping 尚未在 handoff 提供足夠來源；公司端待補實際 helper 程式規則。未新增 API、未部署容器、未改寫業務資料；正式 RT607 頁面與服務維持原狀。詳 [RT607 模組紀錄](modules/RPT/預計完工查詢_RT607.md)。

## 最新：WIP WP803 正式 Web 與 8DQuery 入口（2026-11-28）

- WP803 Web 靜態頁已部署；正式容器目前使用 image `ymes-web:current`，image ID `sha256:40fdfefad6d13b74601e67e03727b29d39e350bdd1300daf7cb6ab852b7c4438`。本版標籤 `ymes-web:wp803-8dquery-20261128-a2`；回復標籤 `ymes-web:before-wp803-8dquery-20261128-a2` 指向前版 WP803 Web image `sha256:a9c6d20fa7931384190fffdececddb62663e2fefe2e8b24edfeffa548378b60e`。候選封裝 SHA-256 `9ED33B86EC06184CC169E0C919ECA991FA69623ED242D103A77AA4A8A679490D`；遠端 nginx 設定與 WP802 元件檔檢查通過。
- 本版啟用既有 WP803 `8DQuery (Q)` 入口：選取結案申請後，帶該 QRSNo 開啟 WP802 十頁唯讀明細；沒有選取列時按鈕停用。`Approve` 仍停用，API 不變。只重建 `ymes-web`，`ymes-api` 維持 `sha256:ef6c55545894a2ae7d9c96adf5e16e3ba61f5bca39246da2bdcba35975b1cc51` 且 healthy；`ymes-master-web` 與其他服務未動。
- 正式 `/YMES/WIP/8DClose` HTTP 200、Web healthy。app-browser Demo 驗收主選單路徑「在製品管理 → 8D 管理 → 8D 矯正單結案作業」、空條件查詢回 0 筆、無效 QRSNo 回 0 筆、Create Date 起日晚於迄日顯示前端防呆、Close 返回主選單。正式四張 8D 表沒有可用主單，未寫測試資料，因此無法驗證選列後的唯讀明細正向流程或結案修改；不在正式庫造列。Approve 的 Issue Job／簽核 callback 來源仍待公司端提供。
- 本機相關 Vue 元件 targeted vue-tsc 檢查與 Vite production build 通過；Vite 轉換 1,292 個模組。正式 Web 為預先建置的 nginx runtime image；遠端只更新 `ymes-web`，正式 API 與資料庫均未變更。

## 最新：WIP WP802／WP804 8D 唯讀查詢與明細（2026-11-28）

- 家用端以 PPK／SSH 唯讀核對正式 PostgreSQL；依 `database/reference/mestest_wip_wp802_create.sql` 套用 `0093_wip_wp802_readonly_detail_schema.sql`，建立正式 schema 缺少的九張空白 8D 子表（Action、ActionDetail、AttachFile、Disposition、Prevention、PreventionTrack、QA、Question、RootCause）。執行前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp802-0093-20261128.dump`，808,491 bytes，SHA-256 `00dc57a20d9fc0091b3e52f87dc1f9efc532ce322318780d1c02c54b984b2707`；`pg_restore --list` 通過。Migration SHA-256 `3CE5AA6C255E690256F8E036D458CE76EC7B39A9C186E5D37B45EDBC02ACE909`。只建結構，未匯入業務資料。
- `ymes_app` 對八張非附件子表僅有 SELECT；附件表只可讀 `qrsno, stageno, attachfilename, creator, createdate`，`attachbody` 不可讀。未授予 INSERT／UPDATE／DELETE。正式 8D Basis 與子表目前無可用主單，未建立測試列。
- 新增登入保護、參數化、RepeatableRead 唯讀 `GET /api/wip/8d-query` 與 `GET /api/wip/8d/{qrsNo}/detail`。WP804 支援 39 欄、分類／文字／日期／結案狀態／ERFNo 篩選、至少一個有效條件、366 天日期上限、固定 QRSNo 排序及最多 100 筆分頁；WP802 明細回傳 Basis、D1–D7、Release／ReleaseLog 與附件 metadata，每段最多 500 列，不回傳附件 BLOB。正式 `8DQuery` 在選取結果後才可呼叫唯讀明細，不提供寫入 API。
- .NET 9 Release API 已部署為 `ymes-api:wp804wp802-20261128-a1`，image `sha256:ef6c55545894a2ae7d9c96adf5e16e3ba61f5bca39246da2bdcba35975b1cc51`；前版保留在 `ymes-api:before-wp804wp802-20261128-a1`。Web 已部署為 `ymes-web:wp804wp802-20261128-a1`，image `sha256:a71cb3e9d8144ce3779c49bf2a5da0ee253a6b47f68dd6fdd409c41c1d1880cf`；前版 image 與停止的舊容器保留。只更新 `ymes-api` 與 `ymes-web`，`ymes-master-web`、`yakuyama-web` 未更動。正式 `/YMES/`、環境設定及 API readiness 均回 200，兩容器 healthy。
- 正式 app-browser Demo 驗證 8D Query 頁可操作、無條件查詢提示、不完整 Create Date 區間提示、明確不存在 QRSNo 回 0 筆；Close 返回主選單。已登入的 WP804 API 查詢回 `totalCount=0`；匿名 WP804／WP802 API 回 401；不存在主單的 WP802 明細回 404。沒有真實 8D 列可供選取，因此尚未正向驗收真實十頁明細。

## 最新：QC215 計數品管項目匯入 API（2026-11-27）

- 家用端以 PPK／SSH 唯讀比對正式 YMES schema，確認 QC215 共用計數 QC Item 主／子表已存在；作為匯入覆寫保護的共用 `tblspcattbasislog` 原本缺少。依已保存 Oracle source DDL 建立來源欄位、PK、default 與索引相符的空表；未重建其他共用表、未複製 MES 業務資料。`ymes_app` 僅新增此表 SELECT。
- 套用 migration `0092_qc215_attribute_measurement_log.sql`（SHA-256 `4D02E3A5BDB015EE474FB06F8B07C5684A7222E0A5595EB405744ED3A6167AFD`）；rollback SHA-256 `D11EBF38AD969C49F0FA87B81ED7DFA5D070782D3EA9470FEF432EE6AE212142`。套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-qc215-0092-20261127.dump`，802,795 bytes，SHA-256 `d123d68703a3d55367e6373777f1646118b22a320380e8a808b6f57e61957487`；`pg_restore --list` 驗證 2,225 entries。部署時遠端磁碟剩餘約 542 MiB（100%）；未清除其他 image/cache 或更新非 API 容器。
- .NET 9 Release API image `sha256:cdf93472be184b0c78e1891c85904453696b833dc780a6d837b0694de44e79bc` 已部署為 `ymes-api:current`。回復標籤 `ymes-api:before-qc215-attribute-import-20261127-a1` 指向前版 QC214 image `sha256:51a385a8280025bee77dc3171e900da7efecca8867c23d7b7ec4dd9959b71fa5`。API readiness=200、容器 running；只更新 `ymes-api`。
- 正式 app-browser 已登入 QC215 頁；合成 Excel Preview／Check、單列勾選、全選／取消全選已核對。無效列回欄位檢核錯誤；Save 確認視窗在送出前取消，未寫入測試業務列。官方 `AttributesQCItem_Template.xls/.xlsx` 尚未從 MES 範本儲存區移轉，`GET /template` 回 503。安全有效 fixture 尚未提供，故正向 Import／覆寫仍待補驗。

## 最新：QC214 計量品管項目匯入 API（2026-11-27）

- PPK／SSH 唯讀比對正式 YMES PostgreSQL catalog，確認 QC214 所需主檔、子表、Plan、Factor、OP、WIP、Material、Product、Group、Spec、Chart、量測與群組引用表均已存在；本功能沒有專屬業務表，不需要 CREATE TABLE。原先 `ymes_app` 僅缺計量主檔 INSERT／DELETE 與兩個引用查詢 SELECT；主檔 `UPDATE(qcitemno)` 欄級權限和 PMI Group SELECT 原已存在。
- migration `0091_qc214_variable_item_import_permissions.sql` 只補上述最小權限；rollback 僅撤銷本次 grants。套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-qc214-0091-20261127.dump`，802,767 bytes，SHA-256 `6f20952a845f6eebdc75ed24e605c520dfbf03f1b565d3fda553f3d01c24d459`；`pg_restore --list` 驗證 2,225 entries。Migration SHA-256 `7E19F8403B2EFEE4168387013F7AC31AC54C8DB93B6194A6735FD2DFFC8361B3`；rollback SHA-256 `0EF66649F50C882FED4A495AD429F875F9B08ACD0D26A29A5AC535FCDA993399`。套用後以 ACL 回讀確認：`tblqcitemforvariables` SELECT／INSERT／DELETE 允許，UPDATE 僅既有 `qcitemno` 欄級權限；`tblprdqcitem`、`tblopgqcitemdetail` 只有所需 SELECT；沒有讀取或修改 QC 業務資料列。
- .NET 9 Release API image `sha256:51a385a8280025bee77dc3171e900da7efecca8867c23d7b7ec4dd9959b71fa5` 已部署。回復映像標籤 `ymes-api:before-qc214-variable-item-import-20261127-a1`，基底為 QC213 image `sha256:13cf84efdbee479a0b381acd6d5cdf01d4cceca10b39b786c6fa853429f20f16`。Readiness=200、匿名 Check API=401、容器 healthy；只更新 `ymes-api`，`ymes-web`／`ymes-master-web` 未重建。主機可用空間約 592 MiB；沒有全域 prune 或刪除 image/cache。
- 正式 app-browser Demo session 載入 `/YMES/QC/VariableItemImport`。合成 `.xlsx` Preview／Check 曾於先前分頁成功，`MinValue=5`、`MaxValue=2` 收到預期欄級錯誤且未寫入；在新分頁直接讀官方 template endpoint 確認回 503（`IMPORT QCITEM VARIABLES` 範本尚未移轉）。正式資料缺少足夠核准 lookup，未建立正向 Import 測試列。舊分頁 27 的 CDP 焦點命令逾時；保持同一 in-app browser 並開新分頁 28 後，頁面與登入恢復正常。正向 Import／覆寫待公司端提供安全測試資料與官方範本。

## PM301–PM303 工單流程 live schema 查核（2026-11-27）

- 家用端以 PPK／SSH 登入正式主機，在 `ymes` database 唯讀查詢 PostgreSQL catalog。`tblpmeqpmaintenanceplan`、`tblpmeqpmaintenanceplanlog`、`tblpmeqptypesopbasis`、`tblpmequipmentstate`、`tblpmwobasis`、`tblpmwobasis_his`、`tblpmwodetail`、`tblpmwodetail_his` 均不存在；未查詢或修改業務資料列。
- repo 的 `database/reference` 沒有上述八表可核實的 Oracle source DDL／PostgreSQL CREATE-only SQL。除 `TBLPMEQPMAINTENANCEPLAN`、`TBLPMEQPMAINTENANCEPLANLOG`、`TBLPMWOBASIS_HIS`、`TBLPMWODETAIL`、`TBLPMWODETAIL_HIS` 已在 PM502／PM506 公司待辦索取外，另已要求原生來源交付 `TBLPMWOBASIS`、`TBLPMEQPTYPESOPBASIS`、`TBLPMEQUIPMENTSTATE`；詳 [公司端待辦](../todolist_officepc.md)。
- 目前不建立猜測欄位的表，也不實作依賴未知欄位的寫入 API。取得 Oracle DDL／鍵及欄位 metadata 後，先比對 catalog，再建立空表 migration、最小權限與交易 API。模組規則見 PM301／PM302／PM303 MD。

## 最新：WIP WP803 8D 結案 schema 與正式 API（2026-11-27）

- 依 repo 中 WP508／WP802 的 Oracle source DDL、metadata 與 PostgreSQL CREATE-only 建立 migration `0088_wip_wp803_close_schema.sql`，正式 YMES 原先缺少 8D Basis／Release／ReleaseLog／TeamMember 四表。Migration checksum `929C1BC4EF4DD708B02DB156ADD4A9A981720D8011AD453D5DC4FAEBAA1344E1`；rollback checksum `BA50B8769989D7A7BACE70E6F95CF0AFF33AFAA34DD6F304C76FDFCCF04C219D`。只建立空結構，不匯入 MES 業務資料。Rollback 只允許在四表均為空時 DROP。
- 套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp803-0088-20261127.dump`，785,646 bytes，SHA-256 `1d484f7bc381341f05143d0720064138e752a625dac466deb334446eaae3065b`，root:root mode 600；`pg_restore --list` 通過（2,162 entries）。
- 套用後 catalog 確認 Basis／Release／ReleaseLog／TeamMember 分別為 43／10／10／14 欄，四表資料筆數均為 0；`ymes_app` 僅取得四表 SELECT，Release 另只對結案編輯六欄授 UPDATE。`SET ROLE ymes_app` 的清單、D1 lookup 及 CAS UPDATE EXPLAIN 通過，未執行 DML。
- 正式 API 實作登入保護的 `GET /api/wip/8d-close`、`GET /{qrsNo}`、`GET /{qrsNo}/team-members`、`PUT /{qrsNo}`；修改以完整 expected snapshot、IssueState=0、主單未結案、Serializable 交易及目前 D1 部門/人員成員驗證保護。`POST /approve` 因 `8D CLOSE` Issue Job／回呼來源未核實，固定回 503，不變更 Release、ReleaseLog 或 Basis。
- .NET 9 Release build 成功（NU1900 僅表示 NuGet 弱點資料來源無法連線）。API-only 發布為 `ymes-api:wp803-close-20261127-a2`，image ID `sha256:d6d40bab48737f28d76c40a634ef61ec836caddf6d0a24d803134c014e73b4fc`；上一版 a1 保留為 `ymes-api:before-wp803-close-20261127-a2`（`sha256:2ad40652f14b8848c339b0399101531ee7a3dfc302d0ed333e3f045c18622357`）。Compose 僅更新 `ymes-api`，其他 Web／專案容器未重建。
- 正式 readiness 回 200、匿名清單 API 回 401；app-browser Demo session 的清單回 `totalCount=0`，不存在的明細及 D1 團隊查詢各回 404。正式表無資料，未寫入測試列，因此尚無法在正式端執行有效資料的修改操作；WP803 `/YMES/WIP/8DClose` GUI 維持 F1 隔離停用。

## 最新：WIP WP803 部門表 Oracle defaults 對齊（2026-11-27）

- 依 MESTEST 唯讀來源 DDL `database/reference/mestest_wip_wp803_department_source_ddl.sql` 與 PostgreSQL CREATE-only 核對正式 `YMES.tblusrdepartmentbasis`。原表欄位、型別、NULL 與 PK 已一致，僅缺 `issuestate`、`controldtconect`、`dtconectqty`、`datastamp` 的來源 `DEFAULT 0`。
- 套用 `0087_wp803_department_source_defaults.sql`，SHA-256 `774FB1FDA215C7634204741107ABA38C9C80562E3CCB247898F64828F847AF5D`；rollback SHA-256 `07106E690D369F2DD7EE25B777560B3E7D9179D826F36D644FDEB2B37A2813CD`。Migration 以交易執行，先驗證目標表、四欄型別／NULL 與現有 default，僅執行 `ALTER COLUMN SET DEFAULT 0`，沒有更新既有資料列。Rollback 也會先驗證四個 default 仍是 migration 值。
- 套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp803-0087-20261127.dump`，785,606 bytes，SHA-256 `2b18371eabf707ec14ae0387614cdedc2d2ea161fc0f6a1f88145a06c39d515a`，root:root mode 600；`pg_restore --list` 2,162 entries。套用後回查：`issuestate numeric(1,0) NOT NULL DEFAULT 0`、`controldtconect numeric(1,0) NOT NULL DEFAULT 0`、`dtconectqty numeric(3,0) NOT NULL DEFAULT 0`、`datastamp numeric(11,0) NULL DEFAULT 0`。
- 本 migration 僅補齊 WP803 部門 lookup 表結構來源；結案查詢/編輯 API 已依上方 0088 紀錄部署。簽核原子性與附件仍依模組規格及待辦接續處理。沒有讀取或修改部門業務資料列。

## 最新：RPT RT205 OP Attribute lookup（2026-11-27）

- PPK／SSH 只讀檢查 `YMES` catalog：`tblopattrib` 原先不存在；`tblwiplotlog_report`、`tblopbasis`、`tblsysparameter` 存在且 `ymes_app` 有 SELECT；`tblrpttimestepbasis` 不存在。未讀取生產 Lot／業務資料列。
- 來源 `database/reference/mestest_operation_and_system_source_ddl.sql` 與 `mestest_operation_and_system_create.sql` 均定義 `TBLOPATTRIB` 的 10 欄、`(OPNo,AttribNo)` PK 及 `AttribValue`／`AttribScript` defaults；live 缺表後套用 migration `0086_rpt_rt205_op_attrib_lookup.sql`，只建立空表並授予 `ymes_app` SELECT。Migration SHA-256 `8D8F046EB4CBC6A349924FC7DD581C9E3B0912E3229B989CAD4BC62A2A324045`；Rollback 會檢查表必須為空才允許刪除。
- 套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-rt205-0086-20261127.dump`，784,059 bytes、SHA-256 `c5efe51f824a623c7b17eda3bf58677e3eb4fb485fd9be276794a49935ce469e`、root:root mode 600；`pg_restore --list` 2,158 entries。資料庫大小 16 MB，備份檔留在遠端主機。
- 套用後以 catalog 核對 10 欄型別／NULL／default、單一 PK 及 `ymes_app` SELECT=true；以 `SET ROLE ymes_app` 執行 StdYield filter `EXPLAIN`，由 `(opno,attribno)` PK index scan，未執行 DML。
- `tblrpttimestepbasis` 與看板設定表仍無可信 DDL，RT205 正式摘要 API 未實作。LotLog live 目前只有 RT410 `(loggroupserial,endtime)` index；OP／EndTime 範圍所需來源 index definition 仍待公司端提供。未讀取業務資料。

## 最新：SMD SD104 區域基本資料 API（2026-11-27）

- 透過 PPK／SSH 唯讀檢查正式 `YMES` catalog：`tblsmdareabasis`、`tblsmdareainventory`、`tblsmdareamap`、`tblsmdarearelation`、`tblsmdsmtareaeqpmap`、`tblusrdepartmentbasis` 均存在；AreaBasis、AreaInventory、AreaMap、AreaRelation、SMT map 欄位／鍵及來源預設核對結果見 `docs/modules/SMD/區域基本資料.md`。沒有讀取或改寫業務列。
- 套用 migration `0085_smd_sd104_area_basis_api_grants.sql`，SQL SHA-256 `AB96442861695675EB16CA176C5B954BB39755B7DFBC3831BFDC2824E0D7FAB9`。只授予 `ymes_app` 對 `YMES.tblsmdareabasis` SELECT／INSERT／UPDATE／DELETE，及對 `YMES.tblusrdepartmentbasis` SELECT；`SET ROLE ymes_app` 回讀確認，另五組清單／options／新增／修改／刪除 EXPLAIN 通過，未執行 DML。
- 套用前完整 PostgreSQL custom-format 備份 `/opt/ymes/backups/ymes-before-sd104-0085-20261127.dump`，777,092 bytes，SHA-256 `99cc14844d45c778f4ae3d3cffcedbee5a83cc59a0c98d514b24fd93abe22ad5`；`pg_restore --list` 通過，檔案 mode 600。資料庫剩餘磁碟空間約 717 MiB，當時使用率 99%。
- .NET 9 API image `ymes-api:sd104-area-basis-20261127-a1`，image ID `sha256:b0d0704331d51a5b68c3910301d2c4ccb8c788466215747a39d1f92f74e5b81e`，已標記為 `ymes-api:current`；回復標籤 `ymes-api:before-sd104-area-basis-20261127-a1`。readiness=200、匿名 options API=401、容器 healthy；Compose 只更新 `ymes-api`，`ymes-web`、`ymes-master-web`、`yakuyama-web` 未重建或重啟。
- 正式 app-browser Demo 登入後，`/YMES/SMD/Areas` 清單載入 0 筆，新增表單可開啟；options API 重載回 `factories=[]`、`baseAreas=[]`、`departments=[]`。正式主檔無可選資料，因此未提交 CRUD。Approve 與 layout options/save 在來源 Issue/Job、`LoadAreaRelationDefine`、`funSaveAreaData` 規則未核實前安全回 503，不會修改資料。

## 最新：SMD SD103 儲位基本資料 API 權限（2026-11-27）

- 家用端以 PPK／SSH 唯讀比對正式 `YMES.tblinvlocatorbasis` 與 Oracle 來源 DDL；12 欄、型別、長度、NULL/default 及 `(inventoryno,locatorno)` 複合 PK 一致。沒有重建表、改結構或寫入業務資料。
- 套用 migration `0084_smd_sd103_locator_basis_api_grants.sql`，只授予 `ymes_app` 對既有儲位表 SELECT／INSERT／UPDATE／DELETE；既有 `tblinvinventorybasis` SELECT 權限沿用。執行前完整備份 `/opt/ymes/backups/ymes-before-sd103-0084-20261127.dump`，776,867 bytes，SHA-256 `b322ed3feb115ebbbc17ae430467520703c1bd8ce593c0097655d0af8fb7e962`，`pg_restore --list` 共 2,156 entries。Migration SHA-256 `44ac484763522049f3dd17f8befa89db04e303aba1953892754abdd9a78133fd`；以 `SET ROLE ymes_app` 回讀四種權限皆有效。
- 以 `ymes_app` 執行清單、選項及新增／修改／刪除 SQL 的 `EXPLAIN`，確認欄位與權限可用；未執行任何 DML。沒有讀取或修改正式儲位／庫存業務列。
- .NET 9 image `ymes-api:sd103-locator-basis-20261127-a1`（`sha256:f8c8752f06eaa7e3cd0c4e3831b02da4caf84f9860988f8cb248256cdef514c1`）已部署，前版保留 `ymes-api:before-sd103-locator-basis-20261127-a1`。readiness=200、匿名 options API=401、容器 healthy；僅更新 YMES API service。
- 正式 app-browser Demo 登入後，`/YMES/SMD/Locators` 正常載入，清單與已核准 Inventory options 均為 `[]`，新增表單及 Inventory 選擇器可開啟；未送出新增或修改。正式資料為空，正向 CRUD 待有效資料同步／核可測試 fixture。`INV LOCATOR` Issue/Job provider 與映射尚待公司端來源證據；approve API 暫回 503 且不改資料。

## 最新：SMD SD101 工廠基本資料 API 權限（2026-11-27）

- 由家用電腦以 PPK／SSH 唯讀比對 `YMES.tblsmdfactorybasis` live catalog 與公司提供的 Oracle/PG 來源 DDL：欄位、型別、長度、NULL/default 與 FactoryNo PK 一致；本次未重建表、改欄位或寫入正式工廠資料。
- 套用 migration `0083_smd_sd101_factory_basis_api_grants.sql`，只授予 `ymes_app` 對既有工廠表 SELECT／INSERT／UPDATE／DELETE。套用前 PostgreSQL custom-format 完整備份 `/opt/ymes/backups/ymes-before-sd101-0083-20261127.dump`，776,846 bytes，SHA-256 `738653a59d0bd9b9873904ee42eaf0d4da703d8fb4193323bee2cc54a13fcaa5`；`pg_restore --list` 通過。Migration SHA-256 `7D9E1EC670CA77C1A0CF8D771398D8F7C260E4E811BFDBEED8B34444620DDA0C`；以 `SET ROLE ymes_app` 核對四種權限皆有效。
- .NET 9 Release image `ymes-api:sd101-factory-basis-20261127-a1`（`sha256:12f3068c4a6a9571acdcc7d4e263fca17df70511a938ae9b464c916fa2e734c0`）已部署，前版保留 `ymes-api:before-sd101-factory-basis-20261127-a1`。readiness=200、匿名 options API=401、容器 healthy；僅替換 YMES API service。
- 正式 app-browser Demo 登入後，`/YMES/SMD/Factories` 正常載入，清單 API 回 `[]`、options API 回 `{"factoryNameEnabled":false}`。正式工廠資料目前為空，沒有新增業務測試列，故正向 CRUD 未在 Production 執行。`IC_FT_PKG` 設定來源與 `FACTORY BASIS` Issue/Job provider 尚待公司端確認。

## 最新：SMD SD105 區域庫房 API 權限（2026-11-27）

- PPK／SSH 先查 PostgreSQL catalog，確認 live `YMES.tblsmdareainventory` 已存在，欄位型別、長度、NULL/default 與來源 DDL 一致，PK 為 `(areano,inventoryno)`。本次沒有重播 CREATE SQL、改欄位或寫入業務資料。
- 套用 migration 0082，只授予 `ymes_app` 對此表 SELECT／INSERT／UPDATE／DELETE。執行前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-sd105-0082-20261127.dump`，736,548 bytes，SHA-256 `04bfdf97b91c93ceede050a77fa7ef1f2910a7a1f8f39cc27b2498a11756bf2d`；`pg_restore --list` 通過。
- 作業執行後以 `SET ROLE ymes_app` 確認四種權限皆有效；使用 `EXPLAIN` 驗證清單／layout 查詢與 DML 欄位相容（DML EXPLAIN 未執行寫入）。沒有讀取或修改正式業務列。
- .NET 9 image `ymes-api:sd105-area-inventory-20261127-a1`（`sha256:56be7eb37631f79b5810a4b7f67716401f088c043593e886d3ef0af05e25038f`）已部署；前版保留 `ymes-api:before-sd105-area-inventory-20261127-a1`。readiness 200、匿名 options API 401、容器 healthy；僅更新 API service。
- app-browser 正式 SD105 options 回傳 `factories=[]`、`baseAreas=[]`；未知 Base Area 的 layout 回 404。Production 目前無有效基底區域可做 CRUD 正向測試，不造正式測試資料；等待 Area／AreaRelation 同步後補 UI 驗收。

## RT201–RT203 看板唯讀 API live schema 核對（2026-11-27）

- 以家用電腦 PPK／SSH 連正式主機，唯讀檢查 YMES.tblwiplotstate、tblwiplotbasis、tblopbasis、tblprdproductbasis；ymes_app 對四表皆有 SELECT。LotState 有既有 i_tblwiplotstate_04(opno)／i_tblwiplotstate_01(baselotno)；LotBasis PK 為 baselotno、ProductBasis PK 為 (productno, productversion)、OPBasis PK 為 opno。producttype 來自 ProductBasis。
- 用 ymes_app 執行四組看板 SQL 的 PREPARE／EXPLAIN；OP 主查詢使用 OPNo index，產品彙總／批次明細使用 BaseLotNo index。沒有實際讀取 WIP 業務列、沒有變更資料或權限，亦未新增 migration／索引；因此不需要 schema backup。
- tblRPTBillBoardOPStateConfig／Content 在 live YMES 和 repo references 均無可信結構。本次未建立或猜測設定表；RT201／202／203 的儲存 scope 及設定 API 待公司端交付 Oracle 原生唯讀 DDL、欄位 metadata、鍵／索引與 HostName／PCNo／SetupType 規則。
- API 端點與限制見 RT201 規格；所有正式 API 查詢使用登入驗證及唯讀交易。
- .NET 9 Release image `ymes-api:rt201-board-20261127-a1`（`sha256:4eadbe4950b9710d2a046b6cace87ef686db2c31bf33e2094e553322851bb`）已取代 YMES API service；前版 image 保留為 `ymes-api:before-rt201-board-20261127-a1`。readiness=200、匿名報表端點=401，Compose 僅重建 `ymes-api`；Web／master Web／Nginx／其他容器未更新。
- 正式 app-browser Demo 登入後檢查三個端點及 groupBy、Status、pageSize 防呆，預期錯誤回應正常。正式 `tblopbasis` 目前 0 筆，無法驗證有效 OP 與有資料回應；沒有新增正式業務測試資料。

## RT204 時段主檔 live catalog 檢查（2026-11-27）

- 由家用電腦以 PPK／SSH 登入正式主機，使用 PostgreSQL 維護帳號在 `ymes` database 唯讀查詢 `pg_catalog.pg_class`／`pg_namespace`；YMES 與其他 schema 均沒有 `tblRPTTimeStepBasis`。
- Repo 的 `database/reference` 亦沒有可信來源 DDL。未建表、未改 schema／權限、未查業務列；需要公司端透過原生 Oracle 唯讀交付完整 DDL／metadata 後才能產生復刻 migration 與 API。

## 最新：0081 RT603／RT604 共用 WIP LotLog 空表（2026-11-27）

- WP101 的 `tblwiplotbasis` Oracle／PostgreSQL CREATE-only refs 已存在，正式 YMES `tblwiplotbasis` 已有 38 欄且 `ymes_app` 僅有查詢權限。QC409 dependency 的 Oracle DDL 與 `database/reference/mestest_wip_lot_log_create.sql` CREATE-only 核實 `TBLWIPLOTLOG` 欄位、`PK(LOTSERIAL)`、`I_TBLWIPLOTLOG_01(LOGGROUPSERIAL)`、`I_TBLWIPLOTLOG_02(LOTNO)`；正式 YMES 原本缺少此表。
- 0081 套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-rt603-604-lotlog-20261127.dump`，773,831 bytes、SHA-256 `e7c54c918b3efff830b477ab1c1b64bf834207721721fdfa2bf361d0179af103`，`pg_restore --list` 2,148 entries。migration [0081](../database/migrations/0081_rpt_wip_lot_log_schema.sql) SHA-256 `1B9B9BD2EC17C0A444B0CDF957B1570131580534DBFE3BE3B9969B35B361FB1F`；原子建立 21 欄空表、來源 PK 與兩來源索引。Catalog 回讀欄位／索引吻合，表列數為 0，`ymes_app` SELECT=true、INSERT／UPDATE／DELETE=false；沒有新增或複製業務資料。
- `TBLWIPCONT_MATERIALLOTCOMP` 尚無可信原生 DDL／metadata／CREATE-only，正式 YMES 亦缺此表。已列公司端只讀 DDL／metadata 交付待辦；收到後才能建該空表及完成 RT603／RT604 API。細節見兩份 RPT 模組文件與 `todolist_officepc.md`。

## 最新：0079／0080 RT410 設備稼動查詢結構與唯讀權限（2026-11-27）

- PPK／SSH 從正式 PostgreSQL catalog 唯讀確認 `tblsmdarearelation` 存在但 `ymes_app` 沒有 SELECT；`tblwipcont_equipment`、`tblwiplotlog_report` 在 YMES 與其他 schema 均缺。設備主檔、狀態 Basis／現況／歷程及 Area Relation 欄位／索引核對完成。
- 0079 套用前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-rt410-20261127.dump`，765,707 bytes、SHA-256 `4f97bf8478cb7167dc195cc0b11ce9fdcf9aeaf8404028715897130aaa1dfc9b`，`pg_restore --list` 2,133 entries。套用 [0079 migration](../database/migrations/0079_rpt_rt410_equipment_daily_utilization_schema.sql)，SHA-256 `D14A0D54186A8204D74AEA5D658C1D8BD97DDD57E5AFA9A64F88B491922C09B6`；建立來源 21／49 欄空表及來源／RT410 支援索引，Area Relation 和兩新表只授 `ymes_app` SELECT，無業務資料寫入。
- 0080 套用前完整備份 `/opt/ymes/backups/ymes-before-rt410-0080-20261127.dump`，773,113 bytes、SHA-256 `b0eb34f96e34a73ff876ed1d7e7118507aace1b600dfb8dd595bbeab0ee5dae9`，`pg_restore --list` 2,146 entries。套用 [0080 migration](../database/migrations/0080_rpt_rt410_equipment_log_lookup_index.sql)，SHA-256 `B238044DF85D1D6B1D096FC2097CF0C582AB6D482C63B2D69E1188793AAFB4EA`；只補 `equipmentno, loggroupserial` 查詢索引，不改表或業務資料。Catalog 回讀兩新表 0 列，SELECT=true、INSERT／UPDATE／DELETE=false。
- .NET 9 Release build 有既有 NU1900（NuGet 弱點來源無法連線）警告。複查後修正 Moves SQL 多餘 SELECT，正式 PostgreSQL 以 `SET ROLE ymes_app`、`PREPARE`／`EXPLAIN` 驗證 Moves／狀態查詢計畫及讀取權限，未寫入資料。修正版 `ymes-api:rt410-20261127-a2`／`ymes-api:current` image ID `sha256:896a4c490aa985ce4db28d777ed75f92b657f021f3309b9055e4e1e812838ced`；a1 回復標籤 `ymes-api:before-rt410-fix-20261127-a1` 保留 `sha256:8307f2936e8e58608da35a89aa3f85bc63909178c30e671705f65ecb85a075aa`，較早 pre-RT410 image 仍保留 `ymes-api:before-rt410-20261127`。僅以 Compose project `ymes` 更新 `ymes-api`；API healthy／readiness 200／未登入 401；`ymes-web`、`ymes-master-web`、`yakuyama-web` 未更新。正式 app-browser 與實際資料列驗收限制見 [RT410 模組紀錄](modules/RPT/設備稼動查詢_RT410.md)。

## 最新：0078 RT501 生產批狀態查詢結構與 API（2026-11-27）

- 以家用電腦 PPK/SSH 連到正式主機，透過正式 API 使用的同一 PostgreSQL instance 唯讀盤點 catalog。WIP／Product／Operation／Process／Customer 主檔及 `tblinvwipinventory_semi` 已存在且 `ymes_app` 有 SELECT；只缺 `tblinvwip_scrap`、`tblinvwip_failbin`、`tblinvwip_componentscrap`，YMES 外無同名來源物件；四個來源／查詢索引名稱沒有衝突。
- 套用前完整 DB custom-format 備份：`/opt/ymes/backups/ymes-before-rt501-20261127.dump`，758,044 bytes、SHA-256 `bdb5a6b93fdef18e0a972f5ed79ea236b67727a6cae0e7416c7f870812d56583`，`pg_restore --list` 通過。由 PostgreSQL 維護帳號建立備份；API `ymes_app` 沒有全庫備份所需讀權，未因此擴大應用權限。
- 原子套用 [0078 RT501 schema migration](../database/migrations/0078_rpt_rt501_confirm_lot_read_schema.sql)，SHA-256 `b6c993e5fc2b6bb8f73c2ff3e6db1711926c16181aff10fce9211335fe4650d6`。建立三張來源 DDL 空表、WP603 來源索引與兩個 BaseLotNo 查詢支援索引；三張新表只授 `ymes_app` SELECT，沒有匯入或更新任何 MES 業務列。Catalog 回讀欄位數為 12／17／18，SELECT=true、INSERT=false。
- RT501 Status 庫存彙總與主查詢於正式資料庫 `EXPLAIN` 通過；正式 API `GET /YMES/API/api/reports/confirm-lots` 由 `ymes-api:rt501-20261127-a2` 提供。Image ID `sha256:b78ebdafce04e378b9697768af2ef9e68e0ade9f82db6090efcf8dc174606880`；前版 API image 保留標籤 `ymes-api:before-rt501-a2-20261127-a1`。Release readiness 200、未登入 endpoint 401；Web／master Web／其他專案未更動。正式 app-browser 驗證回應見 [RT501 模組紀錄](modules/RPT/生產批狀態查詢_RT501.md)。
- API 查詢上限、驗收限制與公司端正式 UI 交接見 [RT501 模組紀錄](modules/RPT/生產批狀態查詢_RT501.md) 與 `todolist_officepc.md`。

## 最新：0077 RT412 設備狀態查詢結構（2026-11-27）

- PPK SSH 以 catalog 唯讀核對後確認 `YMES.tbleqpstatecontrol`、`tblemsequipmentstate`、`tblemsequipmentstatelog` 缺少；既有設備／區域表保留。migration 前 custom-format 備份：`/opt/ymes/backups/ymes-before-rt412-20261127.dump`，752,263 bytes、SHA-256 `fe16b7a1a900a6928daeab29d7c85d7855f92fec4ab66e3b45204f7c3ed27e67`，`pg_restore --list` 通過。
- 原子套用 [0077 RT412 migration](../database/migrations/0077_rpt_rt412_equipment_mttr_schema.sql)，SQL SHA-256 `0f2bbdb9ab980be8713389680b51fbc467dcc607981b9c51119f17fd0602ac0d`。建立三張依來源 DDL 的空表與兩個歷程索引，註記 MES 來源；只授 `ymes_app` SELECT，沒有 seed 或異動任何設備／狀態業務列。
- 獨立 catalog 回讀三張表欄位、PK、索引與 `ymes_app` SELECT grant；控制設定與兩張狀態表目前均無資料列。正式 API 需等有效 Breakdown ControlType 設定與狀態歷程到位，不能用假 state code 回填。
- RT412 candidate／summary SQL 已於正式資料庫以 `PREPARE` + `EXPLAIN` 驗證 schema 欄位與 query plan，未執行寫入。API Release build 通過；部署與正式 endpoint 驗收另記於 RT412 模組紀錄。

## 最新：RT412 唯讀 API 發布（2026-11-27）

- 發布 image `ymes-api:rt412-20261127-a1`，image ID `sha256:8202178c3b12934161fb7f9a08c326700bc20bd6f6503b6ba5a1157950c7cfe5`。正式 `ymes-api` healthy、`/YMES/API/health/ready` 回 200；切換前保留停止的 rollback container `ymes-api-before-rt412-20261127-a1`，原 image 為 `sha256:60ccc746c876b81bf663c9060064dcc54500da298b806ed5824650a96b34781a`。既有 data-protection／QC112 volumes、Web／master Web／其他服務未更動。
- 候選容器 readiness 200、未登入報表端點 401；正式 app-browser 以登入狀態呼叫 RT412 endpoint，因 `tbleqpstatecontrol` 尚無唯一 BreakDown 設定，正確回 503 與具體設定提示。起日大於迄日、367 日查詢各回 400；正式 366 日正向資料範圍待狀態設定／歷程到位後確認。
- Web／正式 RT412 畫面尚未開放，本次只有 API image 發布；其他容器與反向代理沒有變更。

## 最新：IV503 入庫記錄唯讀 API 發布（2026-11-26）

- 獨立部署 API image `ymes-api:iv503-log-20261126-a1`，image ID `sha256:60ccc746c876b81bf663c9060064dcc54500da298b806ed5824650a96b34781a`。正式 `ymes-api` 使用既有 `ymes-dpkeys`／`ymes-qc112-files` volumes、環境設定與 health check，現為 running／healthy；原 API 容器保留為 stopped rollback container `ymes-api-before-iv503-log-20261126-a1`（image `sha256:2fa2ead5c8e11a07f6898f5c8731187719c27332ea965cb762e474a2da0c7f19`）。沒有重建或修改 Web、master Web、Nginx、其他專案或資料庫 schema。
- 正式 health readiness 回 200。app-browser 以正式 Demo 重新登入後，呼叫 `GET /YMES/API/api/inventory/product-in/logs?createDateFrom=2025-11-26&createDateTo=2026-11-26&page=1&pageSize=1` 回 HTTP 200；JSON 為 `items=[]`、`totalCount=0`。更短的單日查詢也回 HTTP 200。正式資料庫目前沒有此範圍的入庫單，故 Detail 正向資料列無法驗證；未插入測試資料、未查改正式業務列。
- 本次只有 API code/image 發布，沒有新 migration／DDL／權限變更。發行前本機 .NET 9 Release build 成功；公開路由的正式登入、bounded read 與健康檢查已透過 app-browser／readiness 驗證。若之後有真實正式單據，再補 Detail／Component 正向驗收。

## 最新：0076 建立 IV304 WIP／MO 支援表（2026-11-26）

- PPK SSH 的結構盤點只查 YMES PostgreSQL catalog，沒有用查詢讀取或修改既有業務資料列。確認有 repo 可信 CREATE-only reference 的 `tblinvwipinventory_raw`、`tblinvsemiinventory`、`tblinvsemiinventorycomponent`、`tbloemomaterialstate`、`tbloemomtlstate_component`、`tbloemocomponent` 均不存在，且 YMES 外無同名 table／view。依 WP201／WP604／OE source references 建立六張空表；未加 FK 或來源之外的索引。
- 套用前完整 custom-format 備份（包含備份時點的資料庫資料快照）：`/opt/ymes/backups/iv304_0076_20261126_a1/ymes_before_0076.dump`，738093 bytes、SHA-256 `8092426244387b7747c6ffbaf76a9a97264f3e1c1ffef2f0dd21d055ce5c0919`；檔案 mode 600，`pg_restore --list` 成功，備份留在遠端。
- 原子套用 [0076 migration](../database/migrations/0076_inv_wip_return_support_schema.sql)，SQL SHA-256 `a867d32ab4d110946fcdd8201e3a51e4627c709edf0b49a39a16fc19a17d4b79`。migration 只建表／註記來源／授 SELECT，沒有匯入或更新業務資料列。新連線 catalog 回讀欄位數／PK：WIP Raw 36、SEMI inventory 11、SEMI component 11、MO material state 16、MO material component 14、MO component 20；`ymes_app` 只有六表 SELECT，INSERT／UPDATE／DELETE 均為 false。
- IV304 尚缺 `tblinvmaterialwipreturnbasis/detail`、`tblinvmtlwipreturncomp`、`tblinvrawinventory`／`tblinvrawinventoryloc`／`tblinvrawinventorycomponent`、`tblinvtemp_component` 與 repo 未找到可信 reference 的 `tblinvwip_raw_component`。既有 `tblinvlocatorbasis` 缺 `ymes_app` SELECT；Transaction State／Log 目前也只有 SELECT，`tblsyseventlog` 只有 INSERT。待 office source DDL 到齊及 writer 交易設計後再建缺表／補最小寫入權限。
- 正式 app-browser Demo 登入並直達 `/YMES/INV/WipReturnConfirm`，頁面正常顯示「正式環境尚未開放此功能」placeholder；本次只建立 schema 基礎，尚未交付 IV304 API 或過帳。

## 最新：0075 修正 IV501 庫房 lookup 的唯讀權限（2026-11-26）

- 正式站初次驗證發現 `ymes_app` 可讀 0074 建立的 FGD 庫存與入庫表，但既有 `YMES.tblinvinventorybasis` 沒有 SELECT，導致成品庫房 lookup 回 503。只補此表 SELECT，不改 schema、資料列或其他 ACL。
- 套用前完整 custom-format 備份：`/opt/ymes/backups/ymes_before_0075_inv_fgd_inventory_read_access_20261126_a1.dump`，737885 bytes、SHA-256 `632a225232f726e292b1cfe99e5fc31773271b76a238d393e249758404e692b1`；mode 600，`pg_restore --list` 成功，備份留在遠端。
- 套用 [0075 migration](../database/migrations/0075_inv_fgd_inventory_read_access.sql)，SQL SHA-256 `48f79c0fb9586bbe7708da7bce30acfea4442c9e23389e030f25a5d54f188f1b`。SSH catalog 回讀 `ymes_app` 的 SELECT 權限由 false 變 true；未讀取或修改業務資料列。
- IV501 唯讀 API／UI release `iv501-read-20261126-a1` 已部署。API image `sha256:2fa2ead5c8e11a07f6898f5c8731187719c27332ea965cb762e474a2da0c7f19`、Web image `sha256:9df7248699948aca03a1335d734ff3fa41cb365a7775efae42d3ac7469a5c55c`；ready 與正式頁 HTTP 200，兩個容器 healthy。`ymes-master-web` 與 `yakuyama-web` 未更動。
- app-browser Demo 登入正式站後驗證 `/YMES/INV/FgdInventory`：入庫待確認顯示 0 筆且明確唯讀；成品庫房 lookup 沒有可選庫房，按查詢會提示先選庫房，無 API 錯誤。正式資料目前無可用成品庫房／待確認單據，因此沒有可做的庫存選列、明細正向驗證。Source=30 過帳與 FunctionKey 細部授權未交付。

## 最新：0074 建立 IV501／IV502 庫存及入庫草稿缺表（2026-11-25）

- PPK SSH 唯讀核對遠端 `ymes`／schema `"YMES"` catalog：15 個有可信 MESTEST Oracle source／PostgreSQL CREATE-only 的功能表均缺少，且 0074 的三個新增 index 名稱無衝突。沒有讀取業務列。
- 套用前完整 custom-format 備份：`/opt/ymes/backups/ymes_before_0074_inv_product_in_20261125_a1.dump`，708182 bytes、SHA-256 `ce333235ee6fb0d814e23560af463e1f7367614e1144ea196bed9b1eac7b13e9`；檔案 mode 600，`pg_restore --list` 成功。資料庫大小 16 MB；備份留在同一遠端伺服器，未下載。
- 原子套用 [0074 migration](../database/migrations/0074_inv_product_in_draft_schema.sql)，migration SHA-256 `277449bbfdd576831cab0c2240deed19ef668452ed8b39b5d9114814637c9f1d`。依 WP604／605、WP201／603、WP601、PRD112、WP215、QC409 MESTEST source，建立 FGD／SEMI 入庫 Basis／Detail／Component、WIP Semi 庫與元件、FGD Inventory／Component、Packing Relation／Rule、SYS Bin、ReverseHistory、GoodBinState；沒有匯入或建立業務資料列。
- SSH／PostgreSQL 獨立讀回 15/15 張表與來源欄位數、PK；`TBLWIPMOLINEPACKRELATION` 保留原生無 PK 並只有兩個非唯一 index，ReverseHistory 的 LotSerial index 也核對完成。`ymes_app` 對 15 張表有 SELECT；僅入庫 Basis／Detail／Component、來源 WIP Inventory BookingFlag 及 ReverseHistory 授予文件所需寫入權限。沒有授予 FGD 庫存表寫入權限。
- `TBLINVFGDINVENTORYBIN` 在 PostgreSQL live 與 MESTEST Oracle 均不存在，沒有建立。正式 IV501 過帳與 IV502 寫入 API 尚未實作／部署；IV502 本機已有登入保護的 GET 列表／父單號明細／來源 Lot Component lookup，尚未部署，不能把目前 UI DEV 當正式帳務。

## 最新：0073 建立共用 INV Transaction State／Log（2026-11-24）

- 遠端 `ymes`／quoted schema `YMES` 初始不存在 `tblinvtransactionstate`、`tblinvtransactionlog`。依 repo 已核對的 WP605 Oracle source DDL 與 PostgreSQL CREATE-only，套用 [0073 migration](../database/migrations/0073_inv_transaction_state_log.sql)，只新增空表與原生單欄主鍵，沒有匯入業務列。
- 套用前完整 custom-format 備份：`/opt/ymes/backups/ymes_before_0073_inv_transaction_state_log_homepc_20261124.dump`，704987 bytes、SHA-256 `3c5e40aea93792160290bccfa1fd88e1ad68900e5adb7ee399b49f4cd77db2a9`；目錄 700、檔案 600，`pg_restore --list` 1979 條目。
- migration 原子完成，SQL SHA-256 `8cec1cd4132275e0a6417768780b128a75e6f0f4fa636e24f3c233fc50335b63`；另一條 SSH／PostgreSQL READ ONLY 連線核對兩表各五欄、欄位順序／型別／長度／nullable、單欄 PK 均與 CREATE-only 相符。`ymes_app` 兩表只有 SELECT，INSERT／UPDATE／DELETE 均未授予；IV201 寫入交易 API 前須依交易契約另行設權。
- IV207 的 Source=0／TicketNo／CreateDate 可依此交易 Log 篩選；MaterialIn Basis／Detail、Incoming QC Header／Item Map 仍缺 live 結構或同版來源 DDL，未猜建。Rollback 僅允許兩表均為空時刪除，正式交易開始使用後不可盲目回退。

本輪讀取版已完成metadata結案及獨立下載核對。新current-checkpoint SHA `7d0bc62f032e2e24f243fe5b016fa629ec781ed603202d5a082770db4492a4b3`，獨立回條SHA `5da236c29ef699108996d31a5946155b67345d47e07e9f762cbfc114098d607e`；完整保留原496 raw備份、50項既有保護資料與歷史前綴。發行對應code X `50cf3a6dfb3cd6b310c35c4e98310b59c30eab0d`、status Y `f0d26dfb1d414786b483faabae545de1d075ce0f` 均通過436來源綁定、正常feature推送與直接ref讀回。此後純文件補記不改本次X／Y發行對應。main仍含Office新8ff工作，`mainSyncPending=true`；下一輪正常整合與新頁驗收，不以force覆寫。下方496／未封存／收尾待辦等段落保留為前一時點；本段是目前狀態。SWR writer與global MES QA未因此完成。

已驗證程式提交 X `50cf3a6dfb3cd6b310c35c4e98310b59c30eab0d` 完成436份來源綁定（SQL6／API172／Web258，回條SHA `2c04f82d3ba5de2e6c2f1f57c14921643160efdbbd8b100e6e59ccd315ed0759`），已正常推送 `codex/homepc-wp109-read-20261120` 並直接讀回GitHub ref一致，未force。驗收後fetch發現Office main已到 `8ff405290a7f55bfd1e2261f8d85dec97f363409`，新增9提交／8個WIP DEV入口與WP109來源；這些尚未混入本輪正式c828。接著正常合併並驗新入口，保留兩端成果；本輪status／metadata收尾與main整合分開記錄。

## 最新：WP109讀取版API172／Web258／DB0062讀取範圍驗收及清理完成（Git／metadata收尾中）

目前實際API為 `502f88704b928ffcfd0b5dedf6e3c469707e301ac7d04e961be59ce19ca8c614`，修正後Web為 `c8284e0ed4482a35ebdebc6de53c5ce5ad063ce517d62fa03604c5a40f677871`；A4活化成功log SHA `4533e0f636cf461f055c59e5c8d76f26898543f8dab91e15507c4ed1d7aae71e`。0062已真備份／單交易COMMIT及另連線獨立讀回，apply SHA1959a9d1…，catalog `62d9f825dd249d679b08f5a4cde21386158aef6c5737d0d86d75efc417e7a6ae`，原生19欄／3PK／3index／6types及Basis、Detail唯讀SELECT保持，Serial未授app權限。API172已交付SWR引用存在／缺席相容及正式查詢／單張／附件串流；完整writer仍未交付。

獨立公開／runtime讀回 `.tools/wp109-layout-public-runtime-independent-root-20261120.json`（11968 bytes，SHA `c577f57474c15c6357f14a767ea6851b9a515b08105ce58e65c18c5b2897f55b`）七項正常TLS檢查全通過：首頁及原生深連結200／text/html並含新JS與CSS參照、兩資產MIME／長度／SHA精確、兩個小寫路徑404、ready200。前後容器ID／image／current tag／running／非root、私有API172＋Web258完整來源與模式、API runtime11及公開6檔、native19／35／61及full16 catalog62d9保持。這是獨立讀回，不代替GUI或清理驗收。

Root已完成並封存本輪正式A4操作驗證：46筆原始事件、45筆有效GUI，原false #8是測試期望誤用Lot插入順序，#9／16已按原生C排序復驗；原紀錄保留。最終proof SHA `0982190be36e9feec7db9485a9bdc590666132b18ff76e66ea292d4faf6b3011`。自行Demo、七條件／四狀態、真查找與焦點／Escape、完整單張／limit1、多選與取消、PDF／binary原生下載交付、Close／重進／deep reload、兩個引用拒刪、設備／站點對應／ECN群組讀取回歸及KD／三層選單／72px圖示均已實作操作；836×891及原缺陷1280×720高度通過。OP原生確認造成工具中斷，使用者確認一次後Root核回409提示與資料保留，不把它寫成全程無人協助；後續不重播刪除。最後fresh logs為空。精確清理真14HTTP／29檢核通過（SHA `f31cec32698ab3ef29f24698f3d010163e38ed308d68f1c58b9070b147c30752`），另一唯讀連線26範圍全0（SHA `40abac063f1ec6ec22891195953a960c02707527096704ca2e1965e2189749d2`）；非GUI SQL主6／明細3清理與API父4筆不混算GUI。436來源對真提交的綁定、Git同步及新checkpoint仍待本輪收尾。

目前current-checkpoint仍是ET101結案原raw `496ae4bdd3c1cd8d4ecea8d8c16bd9ac35bd843118f97ab965e03651737fd7e9`，其中API167／Web256／0061欄位是當時歷史，不回填成現在172／258／0062。只有本輪GUI、精確清理與真Git收尾後，Root才另行更新metadata；下方ET101及更早「目前／pending」均保留為各次時點。HOME負責PG／PPK／API／發行，Office維持原生Oracle唯讀來源／UI。

## 最新：ET101與DB0061結案已完成（2026-11-20）

Root已完成69份私有證據上傳、真正Ready計畫、A2 dry／apply及另一連線獨立下載核對；目前正式checkpoint為 `496ae4bdd3c1cd8d4ecea8d8c16bd9ac35bd843118f97ab965e03651737fd7e9`，獨立讀回收據SHA `3e98979bea11b013ed9e760cdc643fb1f0e4ea50331fd23d4b9c55e5382b534c`，本輪ET101限定結案已完成。API167／3f0bdc7c…、Web256／ade411cc…及DB0061穩定；catalog2349、native35、全部167＋256私有來源、46項原有欄位及history prefixes保持，原2c23 checkpoint的完整raw備份保留。

Code X `f82f183fcd3dfc78d5a690d3c43a15ec64f820b3` 與status Y `faf14b2fd2875464bf280294b681056433b19019` 均完成426來源綁定、正常feature／main推送及直接ref讀回；本批發行對應main提交為Y，`mainSyncConfirmed=true/mainSyncPending=false`。本次結案後文件補記不改本批X／Y紀錄，後續純文件提交不變更此發行對應。

本輪只完成已記錄ET101操作、12個Office WIP入口防護及指定smoke；GUI132raw／124驗證＝117GUI＋5獨立SQL journal項＋2背景API，另3解釋／復驗筆記及五原false保留；六份實際唯讀收據與獨立GUI21範圍全0分開記。global QA／WIP正式providers仍未完成。下一WP109僅reference-compat A2 prepared候選，未執DDL或部署，不代表SWR交易已交付。

以下原文中的收尾／pending為先前時點，完整保留為歷史；本節是目前結案狀態。

HOME負責PG復刻／PPK／API發行；Office維持原生Oracle唯讀來源／UI，不新增Office資料庫或部署工作。


## 0061套用與結案前階段紀錄（2026-11-20；原文保留）

Root在CP `2c23af30…`／API976／Webeb1基準，以新full custom backup639181B（SHA `6ae87759…`）及restore-list1814項後，實際COMMIT0061。只將既有`"YMES".tblentcustomerbasis` IssueState與DataStamp設原生DEFAULT0、將原app SELECT加INSERT／UPDATE／DELETE；原column ACL、資料／NULL、CreateDate無default、其他表與16類目錄保持。apply SHA `d07b40f130d3ddb229ac8e522a454a37a96f136430ca6373066874d334a66301`，另條READ ONLY SHA `43a0144b11f55e243562702a12419c61b3b305a8f0adb7494c043b1186507660`，真after catalog `2349d0f0f8444c675044339ef586e934d6dde091de39560ec263ded0d411590b`；native35亦保持。

目前CP2c23仍是已完成ET106 writer／當時DB0060的歷史紀錄；0061實證另存，待本輪發行紀錄收尾再合併新checkpoint，沒有虛構DB ledger table。新API167／3f0b已真啟動，A4單輪八組228 HTTP／1568 assertions通過（f01774be…），另連線READ ONLY d3db117e…核22自有範圍全0；原A2／A3失敗及獨立恢復證據保持原狀。

Web256已真部署 `ade411cc93a7a13c363bcb5b9c5b67169b93e5471d161bdb43432e99846ca323`，deploy log09abfa62…及獨立公開runtime d1b29b02…核TLS七項／私有167+256來源／live-current／nonroot／ready200，API3f／實DB0061／CP2c23均未因Web切換改變。此collector未執SQL，不能當新鮮schema查核或GUI驗收。另已封存GUI132raw／127true＝124驗證（117GUI＋5唯讀SQL＋2背景API CAS）及3resolution notes，五false原件與復驗保留；GUI SQLfixture／cleanup0，獨立READ ONLY b990e2e4…核21自有範圍全0，不混成API A4的22範圍。獨立peer90df59c8…及Root acceptance c61d5d87…已完成，code Xf82f183已真426綁定並正常推送／直接讀回feature與main；純文件status與新checkpoint待收尾。五個獨立SQL journal事件另有事件49的退休佐證，實際六份GUI範圍唯讀收據，均非SQL fixture／cleanup。ET106 writer已完成codeXebc／statusY24ee的409綁定、正常feature同步與完整metadata／舊raw備份／獨立讀回，其歷史不重寫。十二WIP只驗正式防護，未新增WIP schema或provider。詳[ET101模組](modules/ENT/客戶基本資料.md)及[本輪QA](qa/20261120-et101-office-e5f.md)。


## 最新：ET106 writer A2實證，DB仍0060（2026-11-20）

本批沒有新migration／DDL／seed provider：Address22＋Declaration13及原生35欄／5 defaults維持0060。Root正式API161 `97634eef…` 單輪121 HTTP／961 assertions、API原scope獨立13全0已通過；最終Web246 A2 `eb1f5d2897d44d4498473a20029728df10f75d8c9997f3cdc3f91cb1fbb92f81` 已真部署，A2指定GUI32有效（30GUI＋2SQL）與四工具觀察復驗封存。

GUI跨A1／A2只有同一Customer SQL前置1、最終精準清1；B/F/T3、地址2及報關3均GUI建刪，SQL Address／Declaration／BFT寫入0。Customer清理parser失敗原log／前值保留，後續精準cleanup receipt SHA `4d44eb1af147f6f964f2b690d7c48e6b7cc5ac7a0dbcc87dd8b8b8edbc4ebc41`。另獨立READ ONLY13範圍全0（含Customer七引用）SHA `4e7d124e83886e424ca51adae3df0da3f4ef66dd94b7379ec4fa6f6a96329484`，native35及完整catalog等於A2前置，無DML／自動清理。

歷史F1 checkpoint `b5aa92c6…` 仍是當時466／bd64，不能冒稱已記976／eb1；本輪code X `ebc03a106ebd5d47a1a47bf6dcc172fc3bdb8ef1` 已409來源綁定PASS、正常feature推送與ref讀回；文件Y／combined metadata／main仍待Root實際證據。兩ET106表存在後仍不得回不相容8db。原compat、schema60備份／A2失敗全rollback／A3成功與後續present證據完整保留；詳[ET106 writer QA](qa/20261120-et106-writer.md)。



## F1 Web241／schema0060已完成基準（2026-11-20；本批只換Web）

實際HOME PostgreSQL ymes／quoted YMES維持0060，API155 compat466保持；F1 Web241已正式啟用 `bd6414710b2bcbb60e577903ee306d79f5a682f13253472561de9ba9fd3f3150`（source `4bbbf534…`）。本輪沒有WIP CREATE、DDL、ACL變更、SQLfixture或cleanup。此前ET106 schema60 metadata已完成，Root原子apply／獨立下載 SHA `7f4c5ae33a72c9dd3b9599840523d5e89f600ca61998990b408c399ddf350e47`，schema code800564／status521正常feature同步及394來源綁定已完成；其Web5ff是當時歷史。

新F1正式app-browser封存50raw／46有效＝43GUI＋3nonGUI、4已解工具觀察；WP801–804／ERF guard與Close/deep重進、KD/sidebar／限定既有主檔smoke，GUI Taker1建1硬刪、READ ONLY exact/logical/actorMarkers3scope0、SQLfixture/cleanup0。正常TLS7與UID1654/101/current tags/requiredfiles/ready通過；前後CP7f4c未改。F1 code70722真398綁定與正常feature推送／直接讀回已完成，statusY與F1 metadata待Root。原API155 snapshot／regression、ET106原生35欄／ACL與全歷史保留，不把8D空畫面guard當作其DB／交易provider交付。

詳見[F1 QA](qa/20261120-office-wip-8d-f1.md)。Office新main d96b80d另輪整合、main同步仍pending；ET106 writer161/242僅prepared。HOME只管PG復刻／PPK／API發行，Office只讀原生Oracle／UI，不互換角色。下面舊0059／absent／prepared／status pending段落完整保留為當時歷史。


## ET106 0060 已真建立／三主檔present相容已驗（2026-11-20；最新實況）

實際PostgreSQL `ymes`／quoted schema `"YMES"` 已套 [0060](../database/migrations/0060_et106_customer_ship_address_tables.sql)，原LF SQL SHA `382b6b775de9e3d03df228a9ab63e5be7aa2275e2bbe43bb9d7b303d995ab9de`。Address原生22欄／四NN／PK(customerno,shipaddr)＋一index／三defaults；Declaration原生13欄／八NN／兩defaults，無PK／unique／index／FK。只授兩新表appCRUD，不改父table／column ACL、schema／roles／defaultACL，不回填NULL或加來源外唯一性；35業務欄位及PK index兩attribute的37catalog增量精準檢核。

Root成功A3前完整custom備份 `/opt/ymes/backups/et106_0060_reviewed_6cvkefrw/ymes_before_0060_et106.dump` 635278B，SHA `a498455bc24eddb2eb1eb78e81c1f6a83b01cff418ebec1de72a5c9d317c897e`，restore-list1807、700／600；交易內核對及COMMIT後新連線native35／fullcatalog after保持通過，receipt `022ee4a4…`。另獨立READ ONLY native35／types／PK／default／ACL及fresh fullcatalog等atomic after，receipt `e3eb5e44…`。

原A2真PG14 CASE語法錯誤未COMMIT，證據getacq3m／result `2ce9c7c5…`保留；Root先READ ONLY確認tables/types/index absent、fullpermanent catalog／ACL等失敗前before與CP保持，再以新A3 verifier兩處括號／新備份／新完整交易執行。不是盲重送或事後把原FAIL洗掉。

API155 actual466與E1Web237 actual5ff保持，present55HTTP／299assert PASS，三主檔全API建刪、明載自有SQL地址fixture3／精準cleanup3／獨立16scope0；建表後另15個app-browser checkpoint＝14GUI＋1SQL、GUI建刪Taker1／SQLfixture與cleanup0／獨立3scope0。地址／報關writer未交付，沒有測其業務DML。兩表已present後禁止回8db或再執行absent-only suite。詳見[QA](qa/20261120-et106-schema60.md)。

原CP `7a9191309d3bdb86fb8f496711e24ed87cc70e0f9175ec5b7791b835db4dc324`仍保留前一compat59metadata；code X `800564271c7d92fba7472c28783a6bd4b8d03d49` 已真394來源binding PASS（receipt `16039d4a…`），正常feature `codex/homepc-et106-schema-20261120` 推送並直接讀回相同；status Y及其binding／推送／讀回、本批實際DB60 metadata收尾待Root，未冒稱main同步。下方「schema0059／兩表absent／a2 prepared」段落為當時歷史。HOME維持PG復刻／PPK／API與發行、Office維持Oracle唯讀來源／UI，不互換身份或連線責任。


## ET106前置相容已正式驗證（2026-11-20；最新實況）

Root已正式啟用API155 `466ff88469c70ce08cfd13b6210f986796aa848b8f24d62ee3470da939402487`，canonical `7e795d7013a804b6f8ab848f4d0a5454ec613744ca2c68b6010e6a2273368202`；Web維持E1 Web237 `5ff068fc556b6449485dc40ea5b399ff2f773609c59ee19ee529aab1fbd9faae`。本批只改三個既有主檔的未來出貨地址引用相容性，schema仍0059、ET106兩表／types仍absent，地址／報關writer未交，a2 schema wrapper只是prepared，沒有新增migration／seed或WIP provider。

新466單輪API run `1C17A2F07E944C96AEB072DC13BE25F6`：45HTTP／248assertions PASS，B/F/T三筆全API建刪，獨立九範圍0（receipt `96b8830f…`）。正式app-browser封存43raw／40有效＝39GUI＋1SQL，原3／7／38三個harness false保留並由4／8／39復驗，未修改產品source。三主檔真NewApply／EditApply／Approve／Retire／HardDelete、Forwarder真Broker lookup與引用硬刪409後正確次序刪除、各四態query0均完成；GUI三自有鍵全GUI建刪、SQL fixture／cleanup0、獨立九範圍0（receipt `8535eb0b…`）。fresh穩定Home21、收合72px/icons、展開與該fresh logs[]通過。正常TLS七項、runtime／currenttag／nonroot必要讀檔／ready200與metadata-only缺表讀回PASS（receipt `44a757c1…`）。這不是重用ET105184／1853或E1原proof。

E1完整checkpoint `11bcf89f001a050bd170231bea851e8428eb596d6c2fd863080716f0b193123e`已完成並保留當時API8db／Web5ff歷史；現在live/current API是466，新compat metadata收尾仍pending，不能把舊checkpoint內容改稱已記466。393份來源（SQL1／API155／Web237）綁定已實際PASS，receipt SHA `7bf25a2e1f0b973baeb0bd3f100eba4c97d92e9ee55db65b32c9ef10342a4bab`；code X `817794f07d14e64a4ad1022a5c289aeac00fa9f2` 已正常推送 `refs/heads/codex/homepc-et106-compat-live-20261120` 並直接讀回同值。文件狀態提交與compat metadata收尾仍待完成，main仍待整合公司新提交。Office最新7df39ce的WP803／804另輪接手；WP801／802僅獨立guard來源freeze、未fullbuild／commit／部署，不能混入本批155/237證據。以下E1／D1／ET105及原生source完整保留為當時歷史。

完整實證與限制見 [ET106相容QA](qa/20261120-et106-compat.md)。HOME維持PostgreSQL復刻／PPK SSH／API與DB發行；Office維持MES原生Oracle唯讀來源與UI，不派Office連PG／SSH。


## E1 Web237正式實況（2026-11-20；API154／DB0059未變）

Root 已實際部署 Web `5ff068fc556b6449485dc40ea5b399ff2f773609c59ee19ee529aab1fbd9faae`，237份來源 canonical `25bd965ebc6e71dc41468b9a11102d53a4444a82aadc48ac12985dfdd76dde8a`，API154 `8db4b84024af86a82cac448f38492bfba0122a24b3e0a3369fa90b649af9d04e`／PostgreSQL `ymes` schema `YMES` migration `0059` 保持；本輪只改 Web，不套 WIP CREATE-only、不加權限或完成交易 provider。D1 metadata 已實際套用與獨立下載，checkpoint SHA `8918a1748840b791ac63a618222fc60b7f71465864bf8980a4fdb0439faf4037`，保留原 API154 snapshot／regression／ET105105及所有歷史；下方舊 pending 文字都是當時快照。

四個原生入口 WP505／506／507／508 的正式隔離、空 metadata、KD／單標題、重進／fresh直接路由／Close，以及28項既有頁含區域圖與 direct OperatorLogin 回歸已實測。封存89raw／85有效＝84GUI＋1SQL／四observations：67是真HTTP520傳輸結果不明，雖原passed=true仍有expectedOperationPassed=false，不算New成功；72訊息文案／74空白比對／84reload登入初始化是三個工具觀察。原事件保留，68關閉重查後69新建／70修改／71clean確定／73核准／75篩選／76停用／77篩選／78取消／79硬刪／80–83四狀態空／89獨立SQL零均完成；520根因及第一次提交時點仍未確定。這是帶有已復驗傳輸限制的限定驗收，不是所有流程無異常。

獨立最終正常TLS七項與runtime讀回全通過，正確E1 release receipt SHA `2dc935b8b97fcdaca5ac5e46834c0545f71f475d9a8c2b9e50d2b04b85074c0e`；`GE1T-1120A` exact／logical／actor+兩marker三範圍均0，cleanup receipt SHA `e2047126fd390fa270490df5ac931feb91ebd09873a1631212b005176f6a773a`，全由GUI建刪，SQL fixture0／cleanup0。fresh Home21預設折疊／scrollbar alpha.4、收合寬72／21icons／展開及最後fresh scope logs[]完成。詳見 [E1 QA](qa/20261120-office-wip-next4-e1.md)。

本機已正常合併 D1／a074與Office `f43fac5a0a600a1674e05664ad8156f2107d12b9`，HEAD `47c8e549c9f2b8b75635fd1d5406b2c2b67afcea`，SQL1＋API154＋Web237＝392來源綁定PASS，receipt SHA `4c478e6005a4a9af4a6aa74b3fe798af3e45fb296d8a0ed2136c583617c7b49e`。code 47c8e549c9f2b8b75635fd1d5406b2c2b67afcea 已正常推送 refs/heads/codex/homepc-office-wip-next4-20261120 並直接讀回同值；文件狀態提交與E1 metadata收尾待完成。QA後正常fetch發現Office 6870eaf 的WP801／802兩個8D頁，另輪接手，mainSyncPending=true，未覆蓋公司工作。ET106相容API155另僅候選建置，沒有放進本輪已部署API154實況。HOME維持PG復刻／PPK SSH／API／資料庫／發行；Office維持MES原生Oracle唯讀與UI，原生來源／CREATE-only／所有歷史全文保留。


## D1 Web233 已正式部署與限定驗收（2026-11-20；DB 維持0059）

Root 已完成 Web233 正式部署 `423552b638fe578066905ef72d98b58c50e0645519dc7cfc64ae2ce95a715e75`，source canonical `6a8b5567ca0d633c93c7a0d4d2f92f9d4ceb8bf0e57e9d0e74ded1f013e29590`；API154 `8db4b84024af86a82cac448f38492bfba0122a24b3e0a3369fa90b649af9d04e` 與 PostgreSQL `ymes`／schema `YMES`／migration `0059` 保持。HOME 負責 PostgreSQL 復刻、PPK SSH、API／資料庫與發行；Office 維持原生 MES Oracle 唯讀來源及 UI，沒有 PG／SSH 工作轉派。

ET105 完整 checkpoint 已由 Root 實際套用並下載獨立讀回，SHA `e13f7023a76aca28a2cb7ab2c1d7c94f58c5f5de4f336a47f90d1a511ec1bfc4`；下方「最後套用待 Root」是先期文件合併快照，保留為歷史，不是目前狀態。D1 正式 GUI 封存 93 raw／91 有效 PASS＝90 GUI＋1 SQL，兩工具 observation 75→76、81→82 保留原 false 且復驗完成。九個新入口及重進／Close、兩個 fresh 深路由、既有 19 項含區域圖與 direct OperatorLogin、ET105 真 GUI 建核准停用硬刪回歸完成；末次 fresh Home 21 項預設折疊、收合 icon／提示、透明度 0.4 scrollbar 與該 reload 範圍 logs[] 通過。不是整套 MES 或 WIP 交易 provider 已交付。

獨立正常 TLS 七項與 runtime live/current image、UID1654／101、必要檔案及 ready200 均通過。GUI 唯一 Taker `GD1T-1120A` 全由 GUI 建立／刪除；SQL fixture0、SQL cleanup0，獨立 exact／logical／actor+marker 三範圍各0。詳見 [D1 QA](qa/20261120-office-wip-next9.md)。

code `eff89213ccfbebadb024374487ec4e3410b2456c` 已正常推送 `refs/heads/codex/homepc-office-wip-next9-20261120` 並直接讀回同值；SQL1＋API154＋Web233＝388 份來源綁定 PASS，receipt SHA `e8b6c225b31fd882261c61de14118a76415038e17dedd838a18c14bf558fef2b`。文件 status 提交／D1 metadata 收尾待 Root 實際執行，不預填 commit。main 仍待整合：QA 後 origin 有 `f43fac5…` 的 WP505／506／507／508 四個新 UI handoff，尚未納入本版 merge、build、部署或 GUI；本版不宣稱 main 同步。保留以下原生來源、CREATE-only、歷史紀錄及未完成事項；本輪未套任何九頁 CREATE 或新增資料庫權限。


## 本輪九個 WIP 入口整合中（2026-11-20；尚未建置／部署／驗收）

本節是這次文件合併時的最新狀態：家用基底為已正常同步 feature 的 ET105 code `ab0f8269e9778d88811947512e6753e51437703d`／status `a921b44e9b46aba20f6a8f66f4bd8944d79a18fb`；API `8db4b840…`、Web `0c2852e1…`、DB `0059` 已有前述實證，ET105 完整 checkpoint metadata 的最後套用仍待 Root 親自執行與讀回，不能從本次文件解衝突推斷已完成。

公司端 `095b3d267bc102687c32b25c9a3f593cf1ebfda9` 的九個新 UI、模組規格、來源 DDL／CREATE-only 與家用 handoff 在本工作區整合中；尚未完成這九頁的家用建置、正式部署與 app-browser 驗收，也未因本輪合併套用任何九頁 CREATE／migration 或完成 WIP 交易 provider。既有 reference 不代表 PostgreSQL live 表已建，家用端須先核實 live schema／history 再決定必要差異。

本機維持 HOME PC：PostgreSQL 復刻庫、PPK／SSH、API／資料庫與發行由家用端負責。公司端只讀原生 MES Oracle 來源並復刻 UI；以下公司 handoff 內的「本機」Oracle profile 指公司電腦，不是家用 PostgreSQL。兩側原有內容與歷史均保留，後續狀態以實際 Root 收據為準。

## ET105取貨公司：0059已套用，API與正式頁面已驗（2026-11-20）

本機是HOME PC，維護資料庫`ymes`、schema `"YMES"`的PostgreSQL復刻庫。Root以既有PPK SSH核對原生13欄表已存在，完成備份後，0059只補三個default與ymes_app本表CRUD；沒有重建表、回填舊資料或新增ET106表。custom備份634856 bytes／restore-list1806，SHA`c3200aaf96648827d980f6725ba9a11152d39a649d924754a268a876505af51d`；原子allowlist與額外獨立讀回通過，完整證據見[ET105 QA](qa/20261120-et105.md)。

目前正式API為`8db4b84024af86a82cac448f38492bfba0122a24b3e0a3369fa90b649af9d04e`（154份來源），Web為`0c2852e15d14fe2c1e4a6ac396f7d815feef42695e0f88857cfd1fb7ca5ba815`（224份來源）；正常HTTPS七項、實際UID1654／101、必要檔案讀取與ready200均通過。API八組184HTTP／1853檢查、精準兩scope與Holder清零；GUI105有效檢查、七筆全GUI建刪與獨立七鍵清零完成，SQL僅一筆自有F版本負例，沒有SQL清理。

code `ab0f8269e9778d88811947512e6753e51437703d`已正常推送`refs/heads/codex/homepc-et105-20261120`並直接讀回相同；SQL1／API154／Web224共379份來源綁定通過，receipt SHA `2ac94056c8c82c76eedf698e64fcaa242f388a66f74a0777db1522c9c3690bae`，未允許差異0。後續純文件狀態提交不改本release code或重建產物。 mainSyncPending=true；公司新增九頁UI／來源CREATE尚未合併本次224。公司端維持原生Oracle唯讀來源與UI，沒有PostgreSQL或SSH部署責任。以下C1／舊版本是各次歷史快照；C1完整checkpoint71933b09…已保留，舊0058與API151歷史不改寫成0059證據。

## 公司WIP載具拆批／併批Web224 C1（2026-11-20；無資料庫異動）

Office df10bd08與已驗Web222 release3953bbad正常合併至3f99c172，Web224 canonical `f9bb95660175064e2b0c989df9f09dbe52adf18f85c3a0650bf5753960c072e7` 已完整建置exit0、封裝並部署Web `e2df5e3df9884894f3805f5f454053c8e748c6256314ddc41f0ee4cf27988375`，公開HTTP七項通過。Root限定GUI73檢查點／73events／0observations封存；ET104 smoke兩筆全GUI建刪，SQL fixture writes0、獨立精準Broker／Forwarder皆0，清理SHA256 `3a5c9a4a387a8a8ae44d6a5c7d18aea36877502956eb61da1c2c3c8aac46e36d`；fresh reload空首頁21收合選單／logs[]。C1 code bacf0ee5的376綁定399f648b…與featurebranch正常推送／遠端讀回已完成，main／feature-only checkpoint仍待後續實證。本版API仍6d2501…／151份，DB `ymes`／schema `YMES`仍0058；未新增DDL、grant、資料回填或WIP交易provider，不能把公司新reference當成已套schema。

Office新兩頁0b342616／d5a8bd13未合併／部署本次224；main正常push雖已獲automatic review允許，Git遠端nonFF拒絕後未force，mainSyncPending=true。保持完整A1及220／222歷史，先封存C1分支版本並接ET105 API，不以未驗新頁改寫376來源或資料庫紀錄。

220 dc34／372及222 3953／374正常featurebranch推送與原proof86／69保留；完整A1 checkpoint仍9cbe，220／222 metadata未套用。WIP providers待逐項接手，ET105僅隔離候選與純讀peer，尚未build／migration。C1實證另見[Web224 QA](qa/20261120-office-wip-carrier-merge-integration.md)，mainSyncPending=true。

## 公司WIP拆批Web222（2026-11-20；資料庫仍0058）

Office12c6a2e與已完成分支同步的Web220 dc34ee6正常合併至32d422b5，新Web來源222檔canonical `ee360b1d9fd47f130df900de539402bda2a2e73a1cd5e6acdcdbca1c9f5df0d5` 已完整建置並部署 `b330b9b009670ea092218b8ecffdc6f1c389e9595a572ebf5ab471afd3e377e8`，公開HTTP七項通過。API仍6d2501…／151份，DB `ymes`／schema `YMES`仍0058；本輪未新增DDL、grant、backfill或資料庫交易provider。

Root已封存69通過檢查點／70events／1已解menu timing harness觀察，涵蓋16個native入口＋1個direct、WP307 Grid30×40／四縮放、共用SD108空lookup／Grid／zoom及ET104新Web完整smoke。2筆資料全GUI建刪、SQL fixture writes=0；獨立精準broker／forwarder皆0，cleanup SHA256 `d8075801657e31dfed1aa792ca63a7affc1bb2323738ef0f46b5110d8f619c46`；fresh reload空首頁／21收合選單／logs[]。WIP正式providers均未交付，SD108未驗有資料的layout；ET105僅隔離候選與純讀peer，尚未build／migration。mainSyncPending=true，374來源綁定及main同步待實證，詳見[Web222 QA](qa/20261120-office-wip-split-integration.md)。

Web220 dc34ee6的372綁定／正常featurebranch推送／私有7份證據已完成；其86項proof、原ET104 A1完整checkpoint9cbe與schema0058歷史保持，未套用220 metadata，不改舊證據配新來源。

## 公司WIP Web220整合（2026-11-20；資料庫維持0058）

本輪正常合併公司b3f0f06與家用A1至基底7e71e38，已建置並部署Web `823d0571d6dc82436ae5eeace7a68b8c22e8baf15dcbf0b478260d7a15224194`／220檔canonical `8071ec80f982071775cdcbd40be6d4b0509cf725e2662468bad17b19df049c46`。API仍6d2501…／151份、DB `ymes`／schema `YMES`仍migration0058，這次Web部署沒有新增DDL、grant或backfill；公司新增reference CREATE SQL僅是來源，不代表已在復刻庫套用，GUI若需自有fixture另依實證記錄。

WP203設備收藏與WP307區域WIP等正式provider仍待家用端接手，頁面先明確隔離DEV資料並停用未提供業務操作，不以空畫面宣稱資料庫／API已完成。ET105僅來源及metadata唯讀稽核，尚無API或migration。公司端仍為Oracle唯讀來源／UI角色，不新增公司端PG／SSH任務。

原ET104 A1的0058備份／權限／API169／621／GUI87及featurebranch X65f17a0／Yb015e51、完整9cbe checkpoint保留。新Web限定GUI已封存86通過檢查點／87events／1已解harness觀察，smoke兩筆全GUI建刪、無SQLfixture寫入，獨立精準broker／forwarder皆0；不是重跑A1整套或交付WIP providers。372來源綁定與本版featurebranch推送仍待實際完成，mainSyncPending=true。

Office後續dbebd0f／12c6a2e尚未納本次220部署／驗收，後續另做Web222整合；維持API6d／schema0058及220原始proof，不能為同步新版重寫既有證據或繞過真正main gate。詳見[整合QA](qa/20261120-office-wip-integration.md)。

## ET104 A1 正式驗收：0058既有貨運行預設值與權限（2026-11-20）

ET104 A1 release code `65f17a0c347acd4b5df2a1be1cad712138ececd6` 已正常推送 `refs/heads/codex/homepc-et104-20261120`，直接 `ls-remote` 讀回相同。358份來源綁定通過（SQL1／API151／Web206，未允許差異0；舊API131份僅representation、Web188份僅Git EOL差異），無force push。後續純文件狀態提交不改此release code；actual status SHA與遠端讀回另封存於checkpoint。mainSyncPending=true：公司b3f0f06的14個新WIP Vue／App／AreaShow將正常合併、另建新Web與驗收後再同步main，不能把A1的87項證據套用新產物。

HOME PC以PPK SSH核對資料庫 `ymes`／`"YMES".tblentforwarderbasis`，既有15欄、PK1／index1及NULL型別皆符合來源。只有IssueState DEFAULT0／CreateDate DEFAULT LOCALTIMESTAMP／DataStamp DEFAULT0及本表CRUD缺少，依[0058](../database/migrations/0058_et104_forwarder_defaults_permissions.sql)補齊；原SQL SHA256 `6ac46dfb0c09241c606665556de01a25e12349fd574993487b2ee900e28d38cb`不改。無CREATE／業務回填／FK／額外index／新簽核表。

完整custom備份 `/opt/ymes/backups/ymes_before_0058_et104_20261120T003221Z_TNcGiFLs.dump` 634316 bytes、restore-list1805 entries，root目錄700／檔600。交易內差異只允三DEFAULT與Forwarder CRUD；0057既有brokerno column SELECT、Broker／Customer完整metadata與ACL、schema／defaultACL／roles／membership／原索引約束保持。提交後獨立讀回及零列app probe通過；證據 `/opt/ymes/backups/et104_0058_reviewed_VbtntSyG`，本輪單次成功，不重跑0058。

API151／Web206已正式部署，API169／621通過，11自有scope＋Holder全0。正式app-browser87項＝77GUI＋10SQL，12Forwarder均GUI建刪；9筆Broker查找與一筆Customer引用只作自有SQLfixture，最後11scope獨立全0、三陣列[]，來源15欄／DEFAULT／原欄ACL再次讀回相符。原NULL／raw／signed版本保存及New-parent／既有parent邊界見[模組](modules/ENT/貨運行基本資料.md)與[QA](qa/20261120-et104.md)。

A1來源358份的Git分支同步待actual X/Y讀回；公司新WIP提交另正常整合並驗新Web版本，不能將本節206份證據套到220份來源。

## ENT ET103 既有報關行default與最小權限：0057（2026-11-20）

- Root以PPK READ ONLY核對三schema及全本地catalog，`"YMES".tblentbrokerbasis` 已有原生十三欄、單欄PK及唯一PK index，無user trigger／RLS，僅三來源default與Broker CRUD缺少；不是缺表，不CREATE／重建。真reference為Customer.brokerassigned與Forwarder.brokerno，前者已有SELECT、後者缺column SELECT。
- 成功套用前完整custom-format備份 `/opt/ymes/backups/ymes_before_0057_et103_20261119T231212Z_7Gf2l4zo.dump`，633770 bytes、目錄700／檔600，`pg_restore --list` 成功1803 entries。之後才以原SHA256 `bfd3f93aa70a91e64fed515547c8b84a1b62aa4970938008723704ac22835aa4` 套 [0057 migration](../database/migrations/0057_et103_broker_defaults_permissions.sql)。只補IssueState0／CreateDate LOCALTIMESTAMP／DataStamp0、Broker CRUD及Forwarder `SELECT(brokerno)`，不回填既有NULL、不加FK／index或改Customer權限。
- 原transaction內前後完整metadata allowlist僅允許三default及指定ACL增量，Customer catalog／ACL、schema／defaultACL／roles／membership、原indexes／constraints與無關grants保持；提交後獨立source13／三default／PK1／index1、column differences0及snapshot全等。app role零列SELECT probe通過；Forwarder table SELECT=false、column SELECT=true，無business讀列／DML。
- 前兩次失敗原log保留：PowerShell尾CR令input path不合；direct流程在ALTER前snapshot的零維空ACL array失敗。Root另READ ONLY確認三default與權限仍原baseline，再只修helper為strict `aclexplode(a.attacl)`、重新完整備份後成功，沒有憑ack0盲重跑。私有證據 `/opt/ymes/backups/et103_0057_reviewed_mXDgnSeb`；本機 `.tools/et103-migration-applied-20261120.json`、`et103-migration-apply-fixed-20261120.log`。
- **Schema已0057，ET103 API／Web已正式部署**：API `12f26b18e94a85e16b4192d815f07ea2698b3ec5ddbfc21c8e589fc98a413d10` ready200／nonroot runtime讀取通過；Web `b3949d57fd39db048cfebe566287d4bbc11d47c4c3007e079960893f728ec871`，206私有source canonical070fad5c／700與600、公開755與644／HTTPS資產MIME／bytes／SHA通過，API不變。API單輪八組126HTTP／464斷言通過，11自有資料scope＋holder0、metadata保持／logout204，獨立11項再讀0。
- Root正式GUI封存59項＝56GUI＋3SQL、0 observations（僅最終此範圍）；10筆Broker均GUI建刪，兩個自有Customer／Forwarder引用只由SQL setup／精準清除且Broker R不改。N raw／11NULL及signed stamp前置由SQL調整，真GUI續存與獨立讀回另記；不是完整簽核或其他ENT writer已交付。最終三array `[]`、GUI精確11項獨立計數全0，fresh reload logs `[]` 僅該次範圍。**355份來源綁定通過，release code `0c65a655fae538280244289e281733f612a0eb4f` 已正常推送main並fetch確認相同，沒有force push**；原0057兩FAIL與部署前PK index query修正歷史保留。完整範圍及證據見 [報關行模組](modules/ENT/報關行基本資料.md)、[ET103 QA](qa/20261120-et103.md)。

## ENT ET102 客戶連絡人結構與權限：0056（2026-11-20）

- HOME PC root先以PPK SSH唯讀核對，Contact表／PK index／同名type在所有schema缺少；既有Customer真表41欄、無RLS，0055提供的SELECT及 `UPDATE(customerno)` 實際可用。本批不重建Customer、不擴充其權限。
- 完整 `ymes` custom-format備份 `/opt/ymes/backups/ymes_before_0056_et102_20261119T215151Z_YfRMIaQl.dump`，631972 bytes；目錄700、檔600，`pg_restore --list` 成功、有1799個非空條目，之後才套 [0056 migration](../database/migrations/0056_et102_customer_contactor.sql)。備份檔名採UTC，本節日期採家用端本地日期。
- 原SQL SHA256 `735e8942311c7ab897f9206071229f3e691ee22f14638be0cfdb5e17fdb6356b`；私有凍結副本在備份後先preflight，原BEGIN內再檢不存在後CREATE／GRANT／COMMIT。保留原source與NOT APPLIED歷史註解bytes；實際已套用狀態以本節和root receipt為準，不能直接重跑。
- 提交後獨立READ ONLY讀回 `"YMES".tblentcustomercontactor` 十三欄型別／順序／NULL／default差異0，物理首欄ContactorName、次欄CustomerNo；唯一PK順序 `(customerno,contactorname)`，一個PK index、user triggers0、RLS policies0、ACL差異0。DataStamp原生nullable DEFAULT0，沒有IssueState、FK或額外index。只有新Contact表授app CRUD；Customer完整catalog／ACL、schema／defaultACL／roles／membership前後保持，未seed或匯入業務資料。
- app實際role對Contact十三欄及Customer四個reader欄作 `WHERE false` SELECT probe通過；SHARE所需Customer key UPDATE只讀metadata確認，不在READ ONLY做row-lock。原始證據位於 `/opt/ymes/backups/et102_0056_reviewed_fxGCeyi4`，本機收據 `.tools/et102-migration-applied-20261120.json`、`et102-migration-apply-20261120.log`。
- 隨後ET102 API實際部署為 `0339807d5b7e13be6efeec1ed72cdbaef71619af3f7c3fe46cd88ce9f0d87c2a`，切換前五個runtime檔案通過真nonroot讀取gate，readiness200；切API當時Web仍fc83。之後不可變API145／Web206來源建置與打包均通過，Web實際換為 `6a4f390f37b80c1579b79579dba625a702e753f11f52e71638dbbb8cdb3b3f67`。API八組單輪98HTTP／406斷言通過，七個自有資料scope＋holder0、metadata保持、logout204，獨立七項再讀0。
- Root正式app-browser完成53個通過檢查點（52GUI＋1SQL清理讀回），另兩次過早讀表／空提示tr計數觀察保留，不算產品修正或55次全部通過。六Customer只作SQL lookup，11筆Contact均GUI建立／刪除；A／C stamp與N raw／NULL為自有SQL測試條件，Customer不改。GUI刪完92為 `[]`、91只剩六Customer，90-cleanup後再獨立91七項全0；fresh reload logs `[]` 僅該範圍。**352份來源綁定通過，release code `7b6771e4718a56a950f4a4de5c61564ea8ed4137` 已正常推至main，fetch確認相同，沒有force push**。完整操作、SQL條件及未GUI分支見 [ET102模組](modules/ENT/客戶連絡人資料.md)及 [ET102 QA](qa/20261120-et102.md)，不擴稱完整MES驗收。

## OPB03 客戶站點對應結構與最小查找權限：0055（2026-11-20）

- HOME PC root 以 PPK SSH 唯讀核對所有 schema：`tbl_bopcustopmapbasis`、`tbl_bopcustopmapdetail`、兩個 PK index 名稱均不存在，type 衝突0；真 Customer／PS／OP 已存在。Customer 原無 SELECT／row-lock UPDATE，PS／OP 必要權限原已可用，未另建 lookup 表。
- 完整 `ymes` custom-format 備份 `/opt/ymes/backups/ymes_before_0055_opb03_20261119T201650Z_ztd3uMlC.dump`，627945 bytes；目錄700、檔案600，`pg_restore --list` 成功且有1789個非空條目。檔名採UTC，本節日期採家用端本地日期。
- 備份驗證後套用 [0055 migration](../database/migrations/0055_opb03_customer_op_mapping.sql)，原始 SHA256 `734eca05b5a335b5eafb5e6b4090452791959b761bd4372300a9de65caa54e8d`；同 transaction 內再查物件不存在後 CREATE／GRANT／COMMIT。保留原source SQL bytes與歷史註解，沒有 DROP、搬業務資料或 seed。
- 提交後獨立 READ ONLY readback：Basis11欄、Detail12欄，共23欄的順序／型別／NULL／default差異0；兩個 PK分別2／3欄、兩個 PK index、user triggers0、RLS policies0、ACL差異0。兩個原生 DataStamp 均 nullable DEFAULT0，無 IssueState、FK或額外index；明細 OPNo 可以在不同客戶站點對應重用。
- `ymes_app` 兩個owner表 CRUD；共用 Customer 僅 SELECT及 `UPDATE(customerno)` 供 `FOR SHARE` 鎖，沒有表級 UPDATE或其他欄 UPDATE。PS／OP lookup權限、角色及lookup目錄保持不變。`SET LOCAL ROLE ymes_app` 零列 SELECT probe通過；本次metadata檢查沒有讀取業務內容、沒有在 READ ONLY內做row-lock或DML。
- 收據：`.tools/opb03-migration-apply-20261120.log`、`.tools/opb03-migration-applied-20261120.json`；migration時 API尚未發行。之後 root已正式啟動 OPB03 API `2a2291cc11630c3ff151f0821fe5ef4a789e63cf1933c319069da379765b1b2f`，ready200；相容回退候選 `aab09e841b7b8dd47ed60152aa16edd14fd77ac15631111c25149e34428b4398`。兩候選均通過實際非root讀取gate；切換時 Web仍為既有 `cfa5cf288359`。
- Main142／compatible139份不可變API來源各自完成 .NET9 Release隔離建置，0 warnings／0 errors，詳見 `.tools/opb03-api-manifest-a1.json`。**正式API regression、OPB03 Web發行／app-browser、測試資料最終清理與GitHub同步仍待實證**；不能將 schema與readiness成功寫成主從操作驗收通過。維護/API界線見 [客戶站點對應設定](modules/OP/客戶站點對應設定.md)。

> **本批完成（2026-11-20）：已正常同步GitHub main `487e9d1`。** release code commit為 `487e9d1d15489be5d864c54abc832b81724f579d`；0054、API1d09／Webcfa及實際API／GUI／精確清理證據已與1份migration／139份API／206份Web核對一致後正常推送。下方Git待推保留為同步前歷史；本次純文件狀態補充不改schema、產物或release code，完整Job provider仍未提供。

## OPB02 ECN 作業站群組結構與權限：0054（2026-11-20，schema／本批API及GUI已驗並同步main487e9d1）

- root 先以 PPK 唯讀查所有 schema，兩個 ECN 精確表名及已知 workflow candidate 均不存在；原 OP／PS 查找及 row-lock 權限可用。套用前再次確認表／PK index 名稱無衝突，不接管既有物件。
- 完整 `ymes` 資料庫 custom-format 備份 `/opt/ymes/backups/ymes_before_0054_opb02_20261119T181813Z_kaHec4fs.dump`，**624893 bytes**；目錄700、檔600，`pg_restore --list` 成功且有 **1780** 個非空物件條目，之後才套用0054。備份檔名為UTC時間，本節日期為家用端本地日期。
- 正式套用的原始 [0054 migration](../database/migrations/0054_opb02_ecn_operation_groups.sql) SHA-256 為 `be53744a0177aaa4b422ddea8f45e93c6a33348d1e24f1d016490d33f470c6cd`；保留原LF bytes及開頭DRAFT歷史註解，正式狀態以本節及 `.tools/opb02-migration-applied-20261120.json` 為準。交易內重查ABSENT後原子CREATE／GRANT／COMMIT成功，沒有DROP、seed或重建共用表。
- 獨立READ ONLY讀回 `tblopecngroupbasis` 11欄／`tblopecngroupdetail` 2欄，型別／順序／NULL／default差異0；PK各1、PK index各1、user trigger0。Detail主鍵是全表 **OPNo**，不是群組＋OP；不造child stamp／audit或FK。
- `ymes_app`：Basis CRUD；Detail SELECT／INSERT／DELETE，只有 `UPDATE(opno)` 供row-locking SELECT，沒有表級UPDATE或opgroupno UPDATE。ACL差異0；另 `SET LOCAL ROLE ymes_app` 對兩表 `WHERE false` 真SELECT probe通過，不讀取業務列，也不在READ ONLY做FOR UPDATE。
- 套用當時正式API仍 `16a825af0bea`、Web仍 `722bc259cc81`，**OPB02 API／Web尚未部署、回歸及app-browser待驗**；本次只完成資料庫基礎，未建立示範Job／PS目錄。來源規則與待驗界線見 [ECN作業站群組設定](modules/OP/ECN作業站群組設定.md)。
- 後續已正式部署API `1d09e4febf48`／Web `cfa5cf288359`；API八組分兩輪完成，兩輪各15個精確scope及holder全0。root正式IAB再驗48個檢查點（含1項SQL清理讀回）：六個父列全GUI建立／刪除；cleanup前獨立讀回父與兩方向明細已0，只剩9個自有lookup，精確清理後19項計數全0。NULL／state1／字面`*`／stale等是自有SQL前置值，真GUI保存／異動另有記錄，沒有複製Oracle業務列或造全域PS `*`／Job表。
- API-only及Web-only checkpoint均由root dryvalidate／apply通過：正式metadata的migration已0054；API主來源139檔／相容來源136檔及Web私有來源206檔均保留，Web來源在 `/opt/ymes/checkpoints/web-opb02-20261120-a2`。更新metadata不重啟服務、不改DB；原migration SHA與DRAFT歷史bytes不改。GUI已驗、本批Git待推，完整IssueJob／通知等provider仍未提供，候選存在503分支未實際觸發，不以本節聲稱已驗全部原MES流程。

## OP105來源預設值與權限：0053（2026-11-19）

- PPK READ ONLY獨立比對 `tblopgroupbasis` 11欄與 `tblopgroupdetail` 9欄，順序／型別／NULL／PK差異0；只缺五個來源DEFAULT0。兩表僅各PK index、無其他constraint／user trigger；app當時Basis無CRUD、Detail只有SELECT。
- `/opt/ymes/backups/ymes_before_0053_op105_20261119.dump`（625213 bytes、600，目錄700）通過 `pg_restore --list` 後，套用0053成功。只ALTER五個default並授予兩owner表CRUD，沒有回填真NULL、重建或搬入業務資料。
- 獨立套用後20欄／五default／PK／index／trigger／CRUD權限回讀差異0；證據 `.tools/op105-root-before-audit-20261119.json`、`op105-root-after-audit-20261119.json`。API／Web仍為未部署草稿，不能把schema完成當作功能或GUI通過，見 [作業站群組資料](modules/OP/作業站群組資料.md)。

## QC 共用參數目錄與原因參照鎖：0051–0052（2026-11-19）

- PPK只讀確認所有schema缺少 `tblsysmesparameter`，原生／PG參照／0051的16欄順序、型別、NULL、DEFAULT、PK離線比對差異0；保留ParameterNo首欄、5個NOT NULL、4個DEFAULT，只建PK index。
- 備份 `/opt/ymes/backups/ymes_before_0051_0052_qc_parameters_20261119.dump`（622742 bytes、600，目錄700）通過 `pg_restore --list` 後，依序套用0051、0052成功。只補參數表及SELECT／UPDATE(parameterno)，既有原因表只補UPDATE(reasonno)供FOR SHARE，不授予全表UPDATE。
- 獨立PPK READ ONLY回讀16欄差異0；PK／PK index各1且無其他constraint/index/user trigger。app SELECT=true、表INSERT／UPDATE／DELETE=false，只有parameterno欄UPDATE=true其餘15欄false；新catalog COUNT=0。沒有插入目錄業務資料、猜測ValueList／Table／Function provider、建立FC表或改其他專案。建表不等於QC201／QC202 API或GUI驗收完成，維護界線見 [因子參數目錄相依](modules/QC/因子參數目錄相依.md)。

## OP103 原生結構：0049–0050（2026-11-19）

- PPK再次唯讀查所有schema，確認 `tbloptype`／`tblopproperty` 仍缺少。備份 `/opt/ymes/backups/ymes_before_0049_0050_op103_20261119.dump` 通過 pg_restore --list 後，按0049→0050套用；未連Oracle或複製業務資料。
- 0049類別8欄、PK(optype)；0050共用Property11欄、PK(opno,propertyno)，逐欄型別、順序、NOT NULL與DEFAULT已獨立讀回和來源一致。兩表各僅PK index、沒有其他constraint或user trigger；初始各0筆。
- `ymes_app` 對類別CRUD全true；Property僅SELECT／DELETE=true、INSERT／UPDATE=false，僅供已核實的類別實刪清理。沒有交付Property維護provider，不把建表當完整服務。
- OP103隔離API／Razor Release皆0警告／0錯誤，Web vue-tsc／Vite成功。已部署API `260dfd2ff2bb`／Web `760d6055e519`，正式十組112HTTP／234斷言通過，Type／OP／Property／自有PS與holder皆0；GUI另待。完整版本與測試界線見 [作業站類別資料](modules/OP/作業站類別資料.md)。
- 已核對並將YMES備份目錄 `/opt/ymes/backups` 設為root專用700、本次dump600，再驗證pg_restore清單可讀。後續備份先用 `umask 077`；維護時由root讀檔或以stdin pipe給postgres，不為讀取備份而放寬目錄。應用容器不需存取備份目錄。

## 作業站引用檢查讀取權限：0048（2026-11-19）

- PD206正式父生命週期回歸發現OP硬刪500；家用PPK唯讀catalog查核確認既有 `PostgresOperationRepository.HasDependents` 的八張來源表都存在且有opno，其中六表缺 `ymes_app` SELECT。這是既存相依讀權，不是缺CREATE SQL，也不因無讀權就省略引用防護。
- 主流程完成套用前備份並通過 `pg_restore --list`，再套用 [0048_op_dependency_read_permissions.sql](../database/migrations/0048_op_dependency_read_permissions.sql)，只對 `tblsysflownodebasis`、`tbleqplocatordetail`、`tblprdrecipedetail`、`tblopgroupdetail`、`tblprsopapsdetail`、`tblprdprsopapsbasedetail` 補SELECT。未改schema、業務列、FK/index，未授予這些表的應用DML。
- 獨立readback六表皆SELECT=true、INSERT/UPDATE/DELETE=false；原已在0046補SELECT的 `tblprdesopbasis`／`tblprdprsopapssetupdetail` 不重建。後續PD206完整105項HTTP回歸含真OP硬刪204、規則保留及自身Delete，全scope四表清0，見 [產品抽樣頻率規則](modules/PRD/產品抽樣頻率規則.md)。
- API小修 `269434c2aaf0` 已部署、readiness200，為MasterDataController補通用Npgsql→乾淨503及流程／物料／OP三list包裝，避免未處理DB例外裸500；Web維持 `29139f507e77`／`CKNGXUoB`。新API已做11項無fixture/SQL DML的HTTPS冒煙：四主檔清單匿名各401、登入後各200、登入200、小寫 `/ymes` 404及登出204。未在正式站撤權故障注入，也沒有把正常路徑冒煙寫成所有模組完成。

## 產品類別引用讀取權限：0046–0047（2026-11-19）

- PPK live catalog／grants 確認七張原生表存在但應用角色無 SELECT。先驗證 `/opt/ymes/backups/ymes_before_0046_pd101_grants_20261119.dump`、`ymes_before_0047_prd_module_read_20261119.dump` 可由 pg_restore --list 讀取，再分別套用兩份 forward migration。
- 0046 對 `tblprdesopbasis`、`tblprdproductlabelrulebasis`、`tblprdproductlabelruledetail`、`tblprdproductserialrulebasis`、`tblprdproductserialruledetail`、`tblprdprsopapssetupdetail` 補 SELECT，供 PD101 硬刪前辨識既有 TypeNo／版本 -1 設定。
- 0047 對 `tblprdmodulebasis` 補 SELECT，供新產品與模組編號衝突檢查。獨立讀回七表皆 SELECT=true，INSERT／UPDATE／DELETE=false；沒有改表、業務列、FK 或 index。API 不把無讀取權限當成不存在或無引用。
- 本批日期保存／顯示採 [API 稽核日期契約](API_AUDIT_TIMESTAMPS.md)，僅調整已核實模組的 API 邊界，不變更資料庫時區或回填歷史日期。

## 後續獨立 schema 基礎：0042–0045（2026-11-19）

- 家用 PPK/SSH live metadata確認 `tblprstype` 與 `tblprdtype` 缺少後，分別驗證備份 `ymes_before_0042_ps103_20261119.dump`、`ymes_before_0044_pd101_20261119.dump` 可由 pg_restore --list讀取，再套用0042與0044。備份位於 `/opt/ymes/backups/`。
- 0042 PS103建立原生八欄／單欄PK／來源default／nullable stamp；0044 PD101建立來源dictionary核對的11欄／單欄PK／來源default。兩表皆已獨立讀回欄位、PK、`ymes_app` CRUD權限，沒有加FK／額外索引或複製業務列。
- 後續先驗證 `ymes_before_0043_pd206_20261119.dump` 與 `ymes_before_0045_qc301_20261119.dump` 的 pg_restore --list，再套用0043與0045。實際獨立套用順序為0042→0044→0043→0045，0044不依賴0043，不以檔號推定部署狀態。
- 0043 `tblprdqcrulebasis` 已獨立讀回16欄、4個NOT NULL、0個DEFAULT、三欄PK且只有PK index、應用CRUD全true，初始count0。PD206 API尚未部署；完整父主檔刪除生命週期仍待整合，不以建表當成完成API。
- 0045 `tblspcvardetaillog` 依原生DDL建立27欄、5個NOT NULL、0個DEFAULT、雙欄PK與三個真實來源索引；保留POSION原拼字。已核對app權限SELECT=true、INSERT/UPDATE/DELETE=false，僅供QC301引用檢查，未交付測量writer或其他QC210表。0045後16項硬刪／真量測引用回歸及精確清理通過，見 [管制圖內容](modules/QC/管制圖內容.md)。
- PD101完整類別CRUD／共享設定Copy仍在接續，目前正式產品查找使用其已核准類別目錄。PS103實際API／瀏覽器驗收見 [流程類別資料](modules/PRS/流程類別資料.md)。

## 家用端部署 checkpoint：0034–0041（2026-11-19）

本節記錄家用端主流程已透過 PPK/plink SSH 套用到 `ymes` 資料庫／`YMES` schema 的 forward migrations。公司端 Oracle MESTEST 仍是唯讀原生來源；此次沒有在 Oracle 執行 DDL、沒有複製 MES 業務資料。以下是實際套用範圍，不將「repo 有 SQL」視為已部署，也不將 schema 建立視為對應 API 已驗收。

| Migration | 已套用物件／變更 | 權限與交付界線 |
| --- | --- | --- |
| [0034_qc103_sampling_plan.sql](../database/migrations/0034_qc103_sampling_plan.sql) | 新建 `tblqcsamplingplan`、`tblqcsamplingparameter`。 | `ymes_app` 兩表 CRUD；QC103 API／Web 已部署，已知四類管理實測見模組 MD。 |
| [0035_qc107_attribute_rule_basis.sql](../database/migrations/0035_qc107_attribute_rule_basis.sql) | 新建 `tblqcattrulebasis`、`tblqcattruledetail`。 | 兩表 CRUD；保留來源 nullable IssueState，沒有新增 DataStamp。API／Web 已部署，空 aggregate 與保留既有明細的實測不等於新增明細／核准成功。 |
| [0036_qc108_variable_rule_basis.sql](../database/migrations/0036_qc108_variable_rule_basis.sql) | 新建 `tblqcrulebasis`。 | 表級 CRUD；保留 RuleSerial PK、RuleNo 另欄及 nullable DataStamp，未增 RuleNo unique index。System 七類已實測；FUNQR 目錄未交付。 |
| [0037_qc_aql_lookup.sql](../database/migrations/0037_qc_aql_lookup.sql) | 新建共用空表 `tblqcaql`。 | 僅 SELECT；沒有填入 AQL 業務列，也沒有補成未知的 SYS ValueList／UserDefineAQL 設定。 |
| [0038_prd_product_programs.sql](../database/migrations/0038_prd_product_programs.sql) | 新建 `tblprdproductprograms`；恢復既有 `tblprdprogrambasis.issuestate DEFAULT 0`。 | 指派表 CRUD，Program master SELECT 及 `UPDATE(programno)` 供 row-locking SELECT；本批只有 PRD schema groundwork，Program 指派 API 尚未部署。 |
| [0039_prd_product_recipe.sql](../database/migrations/0039_prd_product_recipe.sql) | 新建 `tblprdrecipe`；恢復既有 Recipe basis 的 recipeversion／issuestate／curversion／datastamp 四個 DEFAULT 0。 | 指派表 CRUD，Recipe master SELECT 及 `UPDATE(recipegroup)` 供 row-locking SELECT；RecipeGroup 指派 API 尚未部署。 |
| [0040_prd_product_source_defaults.sql](../database/migrations/0040_prd_product_source_defaults.sql) | 恢復既有 `tblprdproductbasis` 已核實的 12 個來源 DEFAULT。 | 只改預設，不改既有值、NULL、型別或 PK；不代表 PRD 程式部署完成。 |
| [0041_qc209_default_rule_dependency.sql](../database/migrations/0041_qc209_default_rule_dependency.sql) | 新建七欄的共用 `tblqcitemrule`，PK `(qcitemno,spcid,ruleno)`。 | 表級 CRUD；補 `tblqcitemforvariables` 的 `UPDATE(qcitemno)` 供父列鎖。解開 QC301／QC302 預設 Rule 相依；不因此宣稱 QC209 獨立頁 API 已完成。 |

- 0034–0037 於 live audit 確認六張來源表缺少後才建立；保留核實的欄位、PK／nullable／default，沒有加入來源沒有的 FK 或額外索引。0038–0040 沿用現有 PRD master，只補缺指派表與明確 DEFAULT，不重建或改寫 master 業務列。
- 三份套用前備份均已由主流程執行 `pg_restore --list` 驗證成功：`/opt/ymes/backups/ymes_before_0034_0037_20261119.dump`、`/opt/ymes/backups/ymes_before_0038_0040_20261119.dump`、`/opt/ymes/backups/ymes_before_0041_20261119.dump`。
- QC103、QC107、QC108 的正式 API／app-browser 測試範圍分別記於 [抽樣計劃](modules/QC/抽樣計劃.md)、[計數判別法則](modules/QC/計數判別法則基本資料.md)、[計量品管法則](modules/QC/計量品管法則基本資料.md)。QC103 的分類／Core／FUNSA、QC107 ValueList／SysInfo、QC108 FUNQR 與共用 Issue/Job 缺項仍保留公司端來源交付，沒有用假資料通過。
- 本輪三個 QC 模組的專屬 fixtures 已由 UI／API 逐一刪除，並以精確本輪識別鍵 SQL 總檢：QC103 主檔／參數、QC107 主檔／明細、QC108 法則皆0，包含 QC103 三個合法 route 邊界鍵及 QC101 共用抽樣表測試鍵。這不是宣稱全表無業務資料。QC301／QC302 的另一組 fixtures 與精確清理證據見各自模組文件。

### 更新 2026-11-18：PRS PS103 流程類別資料

- 使用本機受保護 Oracle 設定，以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀查 `MESTEST.TBLPRSTYPE` 的 `DBMS_METADATA.GET_DDL`、`ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`。只有 `PROCESSTYPE` PK unique index，沒有 FK/其他 index。
- Oracle source DDL：`database/reference/mestest_prs103_process_type_source_ddl.sql`；YMES PostgreSQL CREATE-only 對照：`database/reference/mestest_prs103_process_type_create.sql`。只查結構 metadata，未讀業務列、未在 Oracle 執行 DDL/DML、未輸出/提交連線秘密。
- `ISSUESTATE NUMBER(1,0) DEFAULT 0 NOT NULL`；`DATASTAMP NUMBER(11,0) DEFAULT 0` nullable。PS103 是 `TBLPRSTYPE` owner，供 PS104 流程類別 lookup 重用；若 YMES 已有表不重建，先比較 live defaults。
- ProcessType 新增另有程式檢查：不可與 `TBLPRSProcessBasis.PROCESSNO` 大小寫不敏感重複。刪除 0/-1 要在同一交易清 `TBLPRSProcessProperty` 的同 ProcessNo 資料，再刪主檔；Oracle 無 FK。
- Property 由 `PS_ProcessProperty` 共用模組管理，傳入 ProcessNo=ProcessType、ProcessVersion 未指定；核准 IssueNo=`PRS PROPERTY`。Oracle 連線秘密仍只保留本機受保護設定，不寫入 Git 文件或腳本。

### 更新 2026-11-18：PRS PS104 流程基本資料九表

- 使用本機受保護既有 Oracle 設定，以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接連 MESTEST 唯讀取得 `DBMS_METADATA.GET_DDL`，並查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`：`TBLPRSPROCESSBASIS`、`TBLPRSNODEBASIS`、`TBLPRSNODERELATION`、`TBLPRSNODEXML_CLOB`、`TBLPRSPROCESSPROPERTY`、`TBLPRSOPAPSBASE`、`TBLPRSOPAPSDETAIL`、`TBLPRSPRODUCTIONSEGMENT`、`TBLPRSTYPE`。
- Oracle 原始 DDL 在 `database/reference/mestest_prs104_process_basis_source_ddl.sql`；PostgreSQL CREATE-only 對照在 `database/reference/mestest_prs104_process_basis_create.sql`。每表僅 PK unique index，無 FK 或其他 index。
- 只查資料字典與 DDL，未讀 MES 業務列、未在 Oracle 執行 DDL/DML、未輸出/提交連線秘密。Oracle 來源連線值仍只保留在本機受保護設定，不寫進 Git 文件或腳本。
- 第一階段已包含 ProcessBasis、NodeBasis、OPAPSDetail 三表；CREATE IF NOT EXISTS 不會更動已存在表。家用端需先比對 live defaults，再對實際缺 default 的欄位做 forward migration；新增 PS104 專屬 NodeRelation、NodeXML CLOB、ProcessProperty、OPAPSBase 四表；ProductionSegment 由 PS101 建立，ProcessType 由 PS103 建立，PS104 重用。
- NodeBasis SAP/客製欄位為 `VARCHAR2(4 CHAR/10 CHAR/3000 CHAR/10 CHAR)`；資料字典的 DATA_LENGTH 以 bytes 呈現（例如 4 CHAR 對應 16 bytes），不能當字元欄寬並據此擴欄。
- 舊流程圖序列化依賴外部 `iMESXMLFlow.dll`；Excel checker 依賴外部 DataImporter DLL。相容性/部署方式見 `docs/modules/PRS/流程基本資料.md`。

### 更新 2026-11-18：QC408 OCAP 流程三表

- 使用本機受保護的既有連線設定，以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀取得 `MESTEST.TBLQCOCAPBASIS`、`TBLQCOCAPNODEBASIS`、`TBLQCOCAPNODERELATION` 的 `DBMS_METADATA.GET_DDL` 與 PK/index/FK metadata。未讀 MES 業務列，未在 Oracle 執行 DDL，沒有輸出/提交連線秘密。
- Oracle DDL 保存於 `database/reference/mestest_qc408_ocap_source_ddl.sql`；YMES PostgreSQL CREATE-only 對照為 `database/reference/mestest_qc408_ocap_create.sql`。三表只有 PK unique index，沒有 FK/額外索引。Relation 的 `OCAPLINKNAME` 由複合 PK 實際要求 NOT NULL；OCAP Basis 的 DataStamp nullable 且 DEFAULT 0。
- `OCAPXMLSTRING` 是舊 AddFlow serializer CLOB；Flow Form 呼叫 `iMESXMLFlow.dll` 的 `FlowToXML/XMLToFlow`，來源 repository 未含該 serializer 原始碼。家用端需在 API 儲存前確認相容格式，不能直接把 Vue 結構化 payload 當成舊 XML。
- WinForms/UI、刪除/簽核、三表交易及 API handoff 見 `docs/modules/QC/OCAP基本資料.md`。

### 更新 2026-11-18：QC501–QC503 檢測儀器共用資料表

- 使用已保存的本機受保護連線設定，以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀取得 MESTEST 六張表的 CREATE TABLE/PK unique index DDL：`TBLQCINSPMACHINEPARAMETERTYPE`、`TBLQCINSPMACHINETYPE`、`TBLQCINSPMACHINEBASIS`、`TBLQCINSPMACHINEPARAMETER`、`TBLQCINSPMACHINEPROPERTY`、`TBLQCINSPDRIVER`。
- 原始 Oracle DDL：`database/reference/mestest_qc501_inspection_machine_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc501_inspection_machine_create.sql`。來源只有 PK unique index，未查到 FK 或額外獨立索引。CREATE 是 YMES 對照參考，不是 migration；家用端必須查 live schema 後只補缺表。
- 只讀資料字典/DDL，未讀業務資料列，未在 Oracle 執行 DDL；連線秘密未輸出/提交。PS7 載入此舊版 Oracle provider 時遇 BinaryFormatter 平台例外；改用 Windows PowerShell 5.1 後查詢成功。
- QC501 表主鍵實際是 InspMachineType 單欄；來源 `IssueState`/`DataStamp` 可 NULL 且有 DEFAULT，CREATE reference 保留 nullable；`ChNo` 欄位長度為 3，但 WinForms TextBox MaxLength=10，API 需回報超長值錯誤，不得靜默截斷。
- QC502「檢測儀器基本資料」沿用同一批 Oracle source DDL 與 PostgreSQL CREATE 對照；其主要寫入表 `TBLQCINSPMACHINEPARAMETER` 在 QC501 六表清單中已直接查得。本次未重查 Oracle，沒有讀業務列或執行 Oracle DDL。`TBLQCINSPMACHINEBASIS` 不在 QC502 Form/Core 的 Add/Edit/Delete 呼叫內，不要當成 QC502 主表。
- 家用端 2026-11-18 live schema audit 確認六張 `tblqcinsp*` 表皆缺少；先以遠端 `postgres` 維護角色備份 YMES，`/opt/ymes/backups/ymes_before_0027_qc501_20261118.dump` 通過 `pg_restore --list`，再套用 `database/migrations/0027_qc501_qc502_inspection_machines.sql`。六張表已建立並授予 `ymes_app` 表級 CRUD；API 角色本身無 schema CREATE 權限。此 migration 沒有建立額外 FK/index、沒有複製來源業務資料。
- QC503「檢測設備連線程式」主表 `TBLQCINSPDRIVER` 沿用上述已取得的 Oracle source DDL 與 PostgreSQL CREATE 參考；本功能不需另查 Oracle 或新增 CREATE SQL。此回合依 WinForms/wsQC/Core/Driver Function 原始碼核對行為；沒有讀取 MES 業務資料列、連 YMES PostgreSQL、執行 Oracle DDL 或輸出連線秘密。

## 連線用途與邊界

| 資料來源 | 用途 | 應用程式連線方式 |
| --- | --- | --- |
| MES Oracle，來源 schema MESTEST | 由使用者授權後查詢資料字典、原始表結構及必要的來源邏輯；例如 ALL_TABLES、ALL_TAB_COLUMNS、ALL_CONSTRAINTS、DBMS_METADATA.GET_DDL | Vue Web 與 YMES API 不連 MES Oracle。公司電腦的來源查詢使用者提供的既有唯讀連線資訊 |
| YMES PostgreSQL，schema YMES | YMES API 的正式資料庫 | 由 .NET API 透過 Npgsql 連線；資料庫/migration/API 由家用電腦維護 |
| YMES Web | 顯示畫面並呼叫 API | 不保存、不讀取 Oracle 或 PostgreSQL 連線字串 |

MES Oracle MESTEST 是原生 MES 來源；YMES PostgreSQL 是家用端建置的復刻資料庫。兩者是不同資料庫、不同用途：公司端唯讀查 Oracle 的資料字典、原始 DDL 與舊系統規則；家用端透過 PPK SSH 管理 YMES PostgreSQL，將核實過的原生 MES schema 轉成 PostgreSQL 結構並重建 API 行為。`database/reference/*_create.sql` 是這種 PostgreSQL 建表交接，不得在原生 Oracle 執行。這些 CREATE SQL 只包含結構，不會複製 MES 業務資料；任何業務資料匯入都需另外規劃與授權。

## 已確認的 YMES API 設定名稱

.NET API 從設定提供者取得連線字串，支援以下名稱：

- ConnectionStrings__YMes（對應 .NET ConnectionStrings:YMes）
- YMES_DATABASE_URL

實際值只放在部署 Secret Store、受保護的本機環境變數或未追蹤的本機設定檔；不得寫進 Git 追蹤的 appsettings、Markdown、SQL 註解或終端輸出。

## MES Oracle 來源連線

- 使用者先前提供的 Oracle 設定已從本機受保護附件安全讀取，無須再次索取。公司電腦以 Windows PowerShell 5.1 和 Oracle.ManagedDataAccess 直接連線查詢；不可改用 DBeaver 螢幕操作作為主要 DDL 擷取方式。
- 實際 Oracle 主機、帳號及密碼不放在這份受 Git 追蹤的文件中。這是為遵守 docs/DEVELOPMENT_STYLE.md 的憑證規則，並避免 push 到 GitHub。
- Windows PowerShell 5.1 已成功連到 MESTEST；Oracle.ManagedDataAccess 驅動位於舊 MES 工作目錄。查詢只讀取資料字典、DDL 與選單中繼資料，不匯出 MES 業務資料。
- 來源查詢只用於確認結構/規則及產生 CREATE SQL；不得在 MES Oracle 執行 DDL 或寫入業務資料。
- 連線字串只由本機受保護設定提供，不複製到工作目錄、終端輸出或 Git。家用電腦如需直接查來源，先檢查其受保護設定；不得從 Git 文件還原密碼。

### 本次公司電腦盤點狀態（2026-11-13）

- `D:\iMES\CSiMES\.equipment-settings-ddl.tmp.sql` 內含 19 張表的 Oracle DDL，但不含 `TBLEQPEQUIPMENTBASIS` 與 `TBLEQPPARAMETERBASIS`。
- 使用者於 2026-11-13 提供上述兩表的原始 Oracle CREATE TABLE 與主鍵唯一索引 DDL；公司端已轉成 `database/reference/mestest_equipment_basis_create.sql` 及 `database/reference/mestest_equipment_parameter_basis_create.sql`，並校正 bootstrap。這兩張表不再列為待取得 DDL。
- PowerShell 5.1 已以唯讀方式成功查詢 MESTEST 的 1,287 張表；`DBMS_METADATA.GET_DDL` 擷取及轉換成果依模組放在 `database/reference/`。本次已保存 8 張物料表原始 DDL/PG CREATE，以及 18 張作業站相關表和 3 張系統選單表原始 DDL/PG CREATE。
- Oracle `TBLSYSMODULE`、`TBLSYSMENUITEM`、`TBLSYSFUNCTION` 只查系統目錄中繼資料：20 個 Module、601 筆 MenuItem、553 筆 Function；盤點摘要與完整功能列見 `docs/MES_MENU_FUNCTION_INVENTORY.md`。第一層標題已從 `Customer/Production/MESClient/mesresource.zh-cht.resources` 依 `{ModuleNo}Module` 翻譯鍵核實；`TBLSYSMODULE` 沒有 ModuleName 欄位。
- 對應目錄資料的冪等 upsert SQL 為 `database/reference/mestest_navigation_catalog_seed.sql`；僅含 Module/Menu/Function 設定中繼資料，不刪除既有目錄列、不含 MES 業務資料。家用電腦確認 YMES schema 與現有自訂路由後，再整合為 migration。
- 作業站 `TBLOPBASIS`、`TBLOPGROUPDETAIL` 及服務明確使用的 16 張作業站子表原始 Oracle DDL 已擷取並附於 `database/reference/mestest_operation_and_system_source_ddl.sql`；對應 PG 空表 SQL 為 `database/reference/mestest_operation_and_system_create.sql`。
- 已再查這 21 張作業站/系統表的 Oracle index/constraint 字典：每表只有一個 PK unique index，沒有額外獨立索引；29 張作業站、系統、物料表各有一個 PK，沒有 FK (`R`) constraint。NOT NULL constraints 保留在來源 DDL與 PG CREATE SQL。
- 物料主檔 8 張來源表的原始 Oracle DDL 與 PG 空表 SQL 分別為 `database/reference/mestest_mtl_master_source_ddl.sql`、`database/reference/mestest_mtl_master_create.sql`。兩份 CREATE SQL 均只含結構，不含 MES 業務資料；套用前由家用電腦比對實際 YMES schema。



### 更新 2026-11-16：設備類別配件目錄

- 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀查得 MESTEST.TBLEQPACCESSORYTYPE 的 DBMS_METADATA DDL、9 欄 nullable/default、PK、index 與 FK 字典。
- 舊 frmEQPTypeACCType 呼叫 LoadAccessoryType(IssueState=2)；clsAccBasis.ShowAccessoryType 的查詢還排除 AccessoryType IS NULL，沒有指定 AccessoryCategory。
- PK 為 ACCESSORYTYPE，唯一索引僅 PK index，無額外索引/FK。Oracle 原始 DDL 與 PostgreSQL 空表 CREATE SQL 為 database/reference/mestest_equipment_type_accessory_catalog_source_ddl.sql、mestest_equipment_type_accessory_catalog_create.sql。家用端仍需先核對 YMES schema；本次只讀結構，未讀業務資料。

### 更新 2026-11-16：設備群組 SMD 區域映射

- 以 PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀取得 `MESTEST.TBLSMDAREARELATION`、`MESTEST.TBLSMDSMTAREAEQPMAP` 的 DBMS_METADATA DDL，並核對欄位、NULL、PK、索引及 FK。
- `TBLSMDAREARELATION` 有 PK `(BASEAREANO, OBJECTNO)` 及非唯一索引 `(CONTAINAREANO, OBJECTTYPE)`；`TBLSMDSMTAREAEQPMAP` 的 PK 為 `(BASEAREANO, AREANO, EQUIPMENTNO)`。兩表沒有 FK。
- Oracle 原始 DDL 與 PostgreSQL 空表 CREATE SQL 位於 `database/reference/mestest_equipment_group_smd_source_ddl.sql`、`database/reference/mestest_equipment_group_smd_create.sql`。家用端仍須比對實際 YMES schema；本次只讀結構，未讀取業務資料。

### 更新 2026-11-16：SMD SD104 區域基本資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護連線直接唯讀查詢 MESTEST.TBLSMDAREABASIS、TBLSMDAREAINVENTORY、TBLSMDAREAMAP 的 DBMS_METADATA DDL，並核對欄位 NULL/default、PK、索引與 FK 字典。
- 三張表只有 PK unique index，沒有外鍵或其他索引。`TBLSMDAREABASIS.BACKGROUNDIMAGE` 是 BLOB；`TBLSMDAREABASIS.DATASTAMP`、`TBLSMDAREAINVENTORY.DATASTAMP` DEFAULT 0 但 nullable。
- 原始 logical Oracle DDL 與 PostgreSQL 空表 CREATE SQL 已保存於 `database/reference/mestest_smd_area_basis_source_ddl.sql`、`database/reference/mestest_smd_area_basis_create.sql`。`TBLSMDAREARELATION`、`TBLSMDSMTAREAEQPMAP` 的 DDL/CREATE 沿用設備群組來源檔。只查資料字典，沒有讀 MES 業務資料，也沒有在 Oracle 執行 DDL。
- 主表 Form/Service 與配置交易/API 待辦見 `docs/modules/SMD/區域基本資料.md`。SD105「區域庫房基本設定」沿用此處已查的 `TBLSMDAREAINVENTORY` DDL/CREATE SQL，沒有重複查詢或新增 table SQL；規格見 `docs/modules/SMD/區域庫房基本設定.md`。連線值僅使用本機受保護設定，未輸出到文件或 Git。

### 更新 2026-11-16：SMD SD106 過帳電腦之區域

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護連線唯讀取得 `MESTEST.TBLSMDCOMPUTERAREABASIS`、`TBLSMDCOMPUTERAREADETAIL` DBMS_METADATA DDL，並查欄位 NULL/default、PK、索引與 FK 字典。
- 主檔 PK `(ComputerNo,FactoryNo)`；明細 PK `(ComputerNo,FactoryNo,AreaNo)`；兩表僅有 PK unique index，沒有 FK 或額外索引。DataStamp 是 NUMBER(11,0) DEFAULT 0 nullable。
- Oracle logical source DDL 與 PostgreSQL 空表 CREATE SQL 位於 `database/reference/mestest_smd_computer_area_source_ddl.sql`、`mestest_smd_computer_area_create.sql`。只讀資料字典，沒有讀取 MES 業務資料或在 Oracle 執行 DDL；連線值沒有輸出或存檔。
- WinForms、Service/Core、Vue 畫面與 API handoff 規格見 `docs/modules/SMD/過帳電腦之區域.md`。家用端先比對 YMES 現有 schema/migrations，再補缺項；不要把 DEV 假資料寫進正式 DB。

### 更新 2026-11-16：SMD SD101 工廠基本資料

- `MESTEST.TBLSMDFACTORYBASIS` 的 Oracle DDL、欄位 NULL/default、PK/index/FK 已由 PowerShell 5.1 + Oracle.ManagedDataAccess 於 EP303 來源查詢中直接取得；SD101 沿用該次查證，不需重查。
- Oracle logical source DDL、PostgreSQL 空表 CREATE SQL 已在 `database/reference/mestest_carrier_basis_dependencies_source_ddl.sql`、`mestest_carrier_basis_dependencies_create.sql`；first-phase bootstrap 也已包含該表。家用端比對 YMES schema 後，缺少才新增 migration。
- WinForms 狀態、核准/刪除、欄位、DataStamp 與 Vue/API handoff 見 `docs/modules/SMD/工廠基本資料.md`。只使用既有受保護 Oracle 設定查結構，連線值未輸出或寫入 Git。
### 更新 2026-11-16：設備工程群組成員表

- 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀查得 `MESTEST.TBLUSRUSERGROUP` 的 `DBMS_METADATA.GET_DDL`，並查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES` 與 `ALL_IND_COLUMNS`。
- 結構為 6 欄；PK `(USERNO, GROUPNO, GROUPTYPE, AGENTOF)`；`GROUPTYPE NUMBER(1,0) DEFAULT 0`；`AGENTOF` 雖沒有 inline NOT NULL 宣告，仍由 PK 強制 NOT NULL。唯一索引只有 PK index，沒有額外 index/FK。
- 原始 Oracle DDL 與 PostgreSQL 空表 CREATE SQL 位於 `database/reference/mestest_equipment_engineer_group_member_source_ddl.sql`、`database/reference/mestest_equipment_engineer_group_member_create.sql`。目標 YMES schema 尚待家用電腦核對；此查詢只讀結構，未讀取業務資料。

## PostgreSQL / API 操作

- 公司電腦只做 Vue UI、選單、表單及 API 呼叫；不要在 Web 專案加入資料庫驅動或連線字串。
- 家用電腦負責 YMES PostgreSQL migration、API repository、DTO 及部署；先讀本文件與 todolist_homepc.md。
- 家用電腦可經 SSH 使用資料庫管理權限維護 YMES PostgreSQL。API 的 `ymes_app` 是執行帳號，權限不足以執行 DDL 時，應由家用端使用 SSH 管理入口操作；不可因此把資料庫工作交給公司端。
- DATABASE_URL、ConnectionStrings__YMes、SSH 私鑰、Oracle 帳密及其他憑證不得 commit、push、寫入 Markdown 或貼在聊天輸出。
- DDL handoff 只包含 schema 結構；套用到 YMES 前由家用電腦檢查 migration 順序、現有表、權限與備份。

## 相關設定來源

- 開發分工與禁止提交憑證規則：[docs/DEVELOPMENT_STYLE.md](DEVELOPMENT_STYLE.md)
- API 啟動連線設定：src/YMes.Api/Program.cs
- 部署環境範本：deploy/compose.yaml（檢視設定變數名稱時不得輸出 secret 值）
- Oracle CREATE SQL handoff：database/reference/

### 更新 2026-11-16：EP202 配件類別相關表

- 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀查詢 MESTEST 的 TBLEQPACCESSORYTYPE、TBLEQPACCESSORYCATEGORY、TBLEQPACCESSORYPROPERTY、TBLEQPACCESSORYLIFE DDL、欄位 NULL/default、PK、索引與 FK 字典。
- Oracle 原始 DDL/PG 空表 CREATE SQL：database/reference/mestest_equipment_type_accessory_catalog_source_ddl.sql、mestest_equipment_type_accessory_catalog_create.sql、mestest_accessory_type_dependencies_source_ddl.sql、mestest_accessory_type_dependencies_create.sql。
- 四表均無額外索引及 FK；只有 PK 唯一索引。此批查詢只讀結構，未讀 MES 業務資料。家用端執行前需比對實際 YMES schema，缺表才經 migration 建立。

### 更新 2026-11-16：EP201 配件分類與 EP204 可用狀態

- 公司端用 PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護連線唯讀呼叫 DBMS_METADATA.GET_DDL，核實 MESTEST.TBLEQPACCCATEGORYSTATEBASIS、TBLEQPACCSTATEBASIS；另核對 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES。
- EP204 原始 DDL與 PostgreSQL 空表 CREATE SQL：mestest_accessory_category_state_source_ddl.sql、mestest_accessory_category_state_create.sql；lookup DDL/CREATE：mestest_accessory_state_source_ddl.sql、mestest_accessory_state_create.sql。
- TBLEQPACCCATEGORYSTATEBASIS PK 為 (ACCESSORYCATEGORY, ACCESSORYSTATE, OPERATIONNAME)，只有 PK 唯一索引，沒有 FK/額外索引。OPERATIONNAME 因 PK 而 NOT NULL；DATASTAMP DEFAULT 0 但 nullable。
- TBLEQPACCSTATEBASIS PK 為 ACCESSORYSTATE，STATETYPE DEFAULT 1 NOT NULL，DATASTAMP DEFAULT 0 但 nullable；僅 PK 唯一索引，沒有額外 FK/index。
- 已修正 mestest_first_phase_create_tables.sql 中 lookup 表曾以推測註解呈現的欄位/default，並有單表 CREATE SQL 供家用端比對。套用前仍須檢查 YMES 現有 schema；缺表才 migration。本次只查結構，未讀取或匯出 MES 業務資料。
- EP201 主表 TBLEQPACCESSORYCATEGORY 的 DDL/CREATE SQL 已在 EP202 共用依賴檔案中；家用端規格見 todolist_homepc.md 的 EP201/EP204 交接段落。

### 更新 2026-11-16：EP203 配件基本資料 Oracle DDL

- 公司端使用 Windows PowerShell 5.1 與本機已安裝的 Oracle.ManagedDataAccess.dll，從本機受保護設定讀取測試連線，唯讀呼叫 DBMS_METADATA.GET_DDL；以 ALL_INDEXES 取得 6 張表的 8 個 index 名稱，再逐個取 DDL。
- 本次涉及 TBLEQPACCESSORYBASIS、TBLEMSACCESSORYSTATE、TBLEMSACCESSORYSTATELOG、TBLEQPACCSTATECONTROL、TBLEMSEQPACCSTATE、TBLEMSEQPACCSTATELOG；原始 DDL 及 PG 空表 SQL 已交付 database/reference/。
- 僅查結構，沒有查詢 MES 業務資料，也沒有在 Oracle 執行 DDL。連線字串、IP、帳號、密碼及 SID 僅留在本機受保護設定，不寫入 Markdown/Git。

### 更新 2026-11-16：EP301 載具分類資料

- 公司端以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護設定直接查詢 MESTEST.TBLEQPCARRIERCATEGORY 的 DBMS_METADATA.GET_DDL，並查 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES、ALL_IND_COLUMNS。
- 查得 8 欄：CarrierCategory VARCHAR2(50) NOT NULL；Description VARCHAR2(255)；Creator/Reviser VARCHAR2(10)；CreateDate/ReviseDate DATE；IssueState NUMBER(1,0) DEFAULT 0 NOT NULL；DataStamp NUMBER(11,0) DEFAULT 0 nullable。PK 為 CarrierCategory；唯一索引只有 PK index，沒有其他索引或 FK。
- Oracle 原始 DDL/PK index 與 PostgreSQL 空表 CREATE SQL 分別為 `database/reference/mestest_carrier_category_source_ddl.sql`、`database/reference/mestest_carrier_category_create.sql`。只查結構，未讀取業務資料或執行 Oracle DDL；家用端套用前先核對 YMES schema。
- PowerShell 執行時應明確呼叫 Windows PowerShell 5.1；目前互動終端預設 PowerShell 7，直接載入既有 Oracle.ManagedDataAccess.dll 會因 BinaryFormatter runtime 相容性而無法初始化。連線設定仍由本機受保護附件讀取，不輸出或記錄連線值。

### 更新 2026-11-16：EP302 載具類別資料

- 公司端以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護設定直接唯讀查詢 MESTEST.TBLEQPCARRIERTYPE 的 DBMS_METADATA.GET_DDL，並核對 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES、ALL_IND_COLUMNS。
- 查得 13 欄；PK 為 CARRIERTYPE，唯一索引只有 PK index，沒有其他索引或 FK。Oracle 原始 DDL/PG 空表 CREATE SQL 為 `database/reference/mestest_carrier_type_source_ddl.sql`、`database/reference/mestest_carrier_type_create.sql`。
- 只查結構，未讀取 MES 業務資料或執行 Oracle DDL；連線資訊仍只由本機受保護設定讀取，不輸出、不保存到 Git。

### 更新 2026-11-16：EP303 載具基本資料與選項依賴

- 公司端以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護設定唯讀查詢 MESTEST.TBLEQPCARRIERBASIS、TBLWIPCarrierState、TBLSMDFactoryBasis 的 DBMS_METADATA DDL 及欄位、NOT NULL/default、PK、index 字典。
- 載具主表 DataStamp 為 nullable 且 DEFAULT 0；IssueState DEFAULT 0 NOT NULL。WIPCarrierState 主鍵為 CarrierNo；FactoryBasis IssueState DEFAULT 0 NOT NULL，DataStamp DEFAULT 0 nullable。三表均只有 PK unique index，沒有 FK。
- Oracle source DDL 與 PostgreSQL 空表 CREATE SQL 已保存於 database/reference/mestest_carrier_basis_source_ddl.sql、mestest_carrier_basis_create.sql、mestest_carrier_basis_dependencies_source_ddl.sql、mestest_carrier_basis_dependencies_create.sql。同步修正 first-phase CREATE SQL 對這些欄位的預設值，移除未經來源確認的欄位推測註解。
- 本次僅查結構及系統設定，不讀取 MES 業務資料，不在 Oracle 執行 DDL；IP、帳號、密碼與 SID 仍只留在本機受保護設定。

### 更新 2026-11-16：EP401 設備參數資料

- 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從本機受保護連線唯讀查得 `MESTEST.TBLEQPRECIPEBASIS`、`TBLEQPRECIPEDETAIL` 的 DBMS_METADATA DDL、欄位、NOT NULL/default、PK、索引與 FK 字典；另查 TBLSYSVALUELIST 的 Type 系統選項。沒有查 MES 業務資料或在 Oracle 執行 DDL。
- 兩張表各有一個 PK unique index 與一個額外 non-unique index，沒有 Oracle FK。Oracle 原始 DDL 與 PostgreSQL 空表 CREATE SQL 為 `database/reference/mestest_equipment_recipe_source_ddl.sql`、`mestest_equipment_recipe_create.sql`；first-phase bootstrap 已依正式 DDL 校正。
- 查詢時明確啟動 `C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe`；Codex 終端預設 PowerShell 7/.NET 10 不相容於本機舊版 ODP.NET 使用的 BinaryFormatter。連線值仍由受保護附件提供，不在終端、Markdown 或 Git 記錄。

### 更新 2026-11-16：ENT 客戶基本資料

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從既有受保護連線唯讀查得 `TBLENTCUSTOMERBASIS`、`TBLENTCUSTOMERCONTACTOR`、`TBLENTCUSTOMERSHIPADDR` 的 DBMS_METADATA DDL、欄位 NULL/default、PK、索引與 FK 字典。
- 三表僅 PK unique index，沒有外鍵或其他索引。舊 CustomerBasis 刪除程序仍會明確刪除兩個子表；這是 service 行為，不是 Oracle FK cascade。
- Oracle 原始邏輯 DDL 與 PostgreSQL 空表 CREATE SQL 分別存於 `database/reference/mestest_customer_basis_source_ddl.sql`、`database/reference/mestest_customer_basis_create.sql`。本次只查結構，沒有查詢或匯出客戶業務資料，也沒有在 Oracle 執行 CREATE SQL。
- ET102 客戶連絡人資料直接沿用同一批已查 DDL 中的 `TBLENTCUSTOMERCONTACTOR`；不需要再次查詢或另建 Create SQL。其欄位、畫面限制差異與巢狀 API 契約記錄在 `docs/modules/ENT/客戶連絡人資料.md`。

### 更新 2026-11-16：ENT ET106 客戶出貨地址

- 出貨地址表 `TBLENTCUSTOMERSHIPADDR` 已在 ET101 查詢；報關表 `TBLENTCUSTOMERSHIPDECLARATION` 本次由 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從受保護連線直接唯讀查詢 DBMS_METADATA/ALL_TAB_COLUMNS/ALL_CONSTRAINTS/ALL_INDEXES。欄位 DDL 可得，資料字典沒有 PK、unique index、一般 index 或 FK。
- PostgreSQL 空表 CREATE SQL 已追加到 `database/reference/mestest_customer_basis_create.sql`，不加來源未定義的 PK/索引/FK。沒有讀業務列、沒有在來源 Oracle 執行 CREATE。
- DDL 查詢程式仍用 `%TEMP%\ymes-ep302-readonly-ddl.ps1` 中的本機受保護連線資料；本次只替換 helper 的表名為 `TBLENTCUSTOMERSHIPDECLARATION`。憑證未輸出或寫入文件/Git。
- 詳細的雙 Grid、表單限制、無主鍵自然鍵/API 規格見 `docs/modules/ENT/客戶出貨地址資料.md`。

### 更新 2026-11-16：ENT ET103 報關行基本資料

- 使用 Windows PowerShell 5.1 啟動 Oracle.ManagedDataAccess，從先前提供的受保護連線設定直接唯讀查詢 `MESTEST.TBLENTBROKERBASIS` DBMS_METADATA DDL 及 ALL_TAB_COLUMNS/ALL_CONSTRAINTS/ALL_INDEXES/ALL_IND_COLUMNS；沒有讀業務資料或在 Oracle 執行 DDL。
- 查得 BrokerNo 單欄 PK/唯一索引；無 FK/其他索引。Oracle DDL 的 IssueState、CreateDate、DataStamp DEFAULT 與 NULL 性質已逐欄記入 ET103 規格及來源 DDL。既有第一階段 PostgreSQL reference 的該表預設值也已修正。
- PostgreSQL 空表 CREATE SQL 位於 `database/reference/mestest_customer_basis_create.sql`。連線憑證只使用本機受保護設定，未輸出、未寫入文件或 Git。
- WinForms 查詢、狀態、刪除/停用與 IssueNo=`BROKER BASIS` 簽核邏輯見 `docs/modules/ENT/報關行基本資料.md`。

### 更新 2026-11-16：ENT ET104 貨運行基本資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護連線直接唯讀查詢 `MESTEST.TBLENTFORWARDERBASIS` 的 DBMS_METADATA DDL、欄位 NULL/default、constraint、index 與 FK 字典；沒有查業務資料或在 Oracle 執行 DDL。
- 表有 ForwarderNo 單欄 PK/唯一索引，無 FK/其他索引；PostgreSQL 空表 CREATE SQL 已加到 `database/reference/mestest_customer_basis_create.sql`，first-phase reference 也同步補 DEFAULT 與欄位註解。
- DDL 直連方式、欄位與 ET104 邏輯見 `docs/modules/ENT/貨運行基本資料.md`。連線資訊仍僅由本機受保護設定提供，未輸出或寫入 Git。

### 更新 2026-11-16：ENT ET105 取貨公司基本資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護連線唯讀取得 `MESTEST.TBLENTTAKERBASIS` DBMS_METADATA DDL、欄位 NULL/default、constraints 與 indexes；只查資料字典，未讀取業務列，未在 Oracle 執行 DDL。
- 表只有 TakerNo PK unique index，無 FK/其他 index。Oracle source DDL/PG 空表 CREATE SQL 已追加至 customer reference；first-phase table default 與欄位註解已按查得 DDL 校正。
- 完整 DDL、WinForms 欄位/狀態/簽核規則見 `docs/modules/ENT/取貨公司基本資料.md`；Oracle 連線設定仍只留本機受保護設定。

### 更新 2026-11-16：ENT ET201 外包商主檔與連絡人

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過既有本機受保護連線唯讀查詢 `MESTEST.TBLENTSUBCONTRACTOR`、`TBLENTSUBCONTRACTORCONT` 的 DBMS_METADATA DDL、欄位 NULL/default、PK、索引與 FK 字典；沒有查業務資料或在 Oracle 執行 DDL。
- 主檔只有 SubcontractorNo PK unique index；連絡人只有 `(SubcontractorNo, ContactorName)` 複合 PK unique index。Oracle 資料字典兩表均無 FK、無額外索引；舊 Core 仍在刪除主檔時明確刪除連絡人。
- Oracle logical DDL 與 PostgreSQL 空表 CREATE SQL 為 `database/reference/mestest_subcontractor_source_ddl.sql`、`database/reference/mestest_subcontractor_create.sql`。包含 IssueState NOT NULL DEFAULT 0、兩表 DataStamp nullable DEFAULT 0。
- WinForms 雙 Grid、表單欄位、狀態刪除/簽核與 API 規格見 `docs/modules/ENT/外包商基本資料.md`。連線憑證只由本機受保護設定提供，未輸出或提交。

### 更新 2026-11-16：ENT ET202 外包項目設定

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機受保護連線唯讀查詢 `MESTEST.TBLENTOSITEM` 的 DBMS_METADATA DDL、欄位 NULL/default、constraints、indexes 與 index columns；未查業務資料，未在 Oracle 執行 DDL。
- 查得 11 欄、OSITEMNO 單欄 PK；DataStamp nullable DEFAULT 0。Oracle 字典僅有 PK unique index，無 FK、無額外索引。source logical DDL 與 PostgreSQL 空表 CREATE SQL 為 `database/reference/mestest_entositem_source_ddl.sql`、`mestest_entositem_create.sql`。
- 查詢 helper 從 `%TEMP%\ymes-ep302-readonly-ddl.ps1` 讀取受保護連線值，僅將表名改為 TBLENTOSITEM；連線資訊未輸出到文件或提交。本次只查結構，不讀取 MES 業務列，也沒有在來源資料庫執行 DDL。
- WinForms、Service/Core、流程查找、版本差異及 API 契約見 `docs/modules/ENT/外包項目設定.md`。

### 更新 2026-11-16：SMD SD103 儲位基本資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護設定直接唯讀查 MESTEST.TBLINVLOCATORBASIS 的 DBMS_METADATA.GET_DDL、ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES、ALL_IND_COLUMNS。
- 查得複合 PK (INVENTORYNO, LOCATORNO)，僅 PK unique index；沒有 Oracle FK 或其他索引。IssueState DEFAULT 0 NOT NULL、Capacity NUMBER(12,4) DEFAULT 0 nullable、DataStamp NUMBER(11,0) DEFAULT 0 nullable。
- Oracle 原始 DDL 與 PostgreSQL 空表 CREATE SQL 為 database/reference/mestest_smd_locator_basis_source_ddl.sql、mestest_smd_locator_basis_create.sql。first-phase bootstrap 已同步校正預設值，移除尚未有 Oracle column comment 證據的猜測註解。
- 只查資料字典，未讀業務資料、未在 Oracle 執行 DDL；IP、帳號、密碼、SID 僅由受保護設定讀取，未輸出或保存到 Git。庫存挑選沿用既有 TBLINVInventoryBasis，不涉及新增來源 DDL。
### 更新 2026-11-16：SMD SD107 生產線別基本資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機受保護連線唯讀查 MESTEST.TBLSMDPDLINEBASIS 的 DBMS_METADATA DDL、欄位、constraint、PK/index 與 index columns。
- 核實 PDLineStatus NUMBER(1,0) DEFAULT 1 NOT NULL；IssueState NUMBER(1,0) NOT NULL 無 DEFAULT；CreateDate DATE DEFAULT SYSDATE 可 NULL；DataStamp NUMBER(11,0) DEFAULT 0 可 NULL。PDLineNo 是唯一 PK index；無 FK 或其他索引。
- Oracle source DDL 與 PostgreSQL 空表 CREATE SQL 為 database/reference/mestest_smd_pdline_basis_source_ddl.sql、mestest_smd_pdline_basis_create.sql。first-phase bootstrap 已校正來源 defaults 並移除無來源依據的欄位猜測註解；家用端仍須比對實際 schema/migration，缺漏才新增 forward migration。
- 只查結構，未讀業務資料或在 Oracle 執行 DDL；受保護連線資料未輸出或保存至 Git。

### 2026-11-16：SMD SD108、SD109

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 及本機受保護連線，直接唯讀查詢 MESTEST.TBLSMDAREASHIFT、TBLSMDAREAOPERATOR、TBLSMDPDLINEPOSITIONBASIS 的 DBMS_METADATA 與資料字典。
- 新增 Oracle 邏輯來源 DDL 與 PostgreSQL 空表 CREATE SQL：mestest_smd_area_shift_source_ddl.sql / mestest_smd_area_shift_create.sql；mestest_smd_pdline_position_basis_source_ddl.sql / mestest_smd_pdline_position_basis_create.sql。
- 僅查表結構、欄位 null/default、PK/index/FK；未讀業務資料、未在 Oracle 執行 DDL。連線值未輸出或寫入 Git。

### 更新 2026-11-17：MTL ML101 物料供應商

- 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，讀取本機受保護連線，唯讀呼叫 DBMS_METADATA.GET_DDL 查 MESTEST.TBLMTLMATERIALVENDOR、TBLMTLMATERIALVENDORCONTACTOR。
- 再查 ALL_INDEXES 與 ALL_CONSTRAINTS：主檔 PK VendorNo；連絡人 PK (VendorNo, ContactorName)；兩表都只有 PK unique index，沒有 FK 或額外索引。
- Oracle 邏輯 DDL與 PostgreSQL 空表 CREATE SQL：database/reference/mestest_mtl_material_vendor_source_ddl.sql、database/reference/mestest_mtl_material_vendor_create.sql。僅查結構，未讀業務資料、未在 Oracle 執行 DDL，連線值未輸出或提交。
### 更新 2026-11-17：MTL ML106 物料品管項目設定

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機既有受保護設定唯讀查詢 MESTEST.TBLQCITEMFORATTRIBUTES、TBLQCITEMFORVARIABLES、TBLQCITEMGROUPBASIS、TBLQCITEMBINDLOG 的 DBMS_METADATA DDL、欄位、PK 與 index；未查詢業務資料，未在 Oracle 執行 DDL。
- 原始 Oracle DDL 與 PostgreSQL 空表 CREATE SQL 分別為 database/reference/mestest_mtl_qc_item_tables_source_ddl.sql、database/reference/mestest_mtl_qc_item_tables_create.sql。TBLMTLQCITEM 與 TBLOPQCITEM 沿用既有 MTL/OP reference。
- 來源連線仍由本機受保護設定提供；IP、帳號、密碼不寫入 repo、終端或規格文件。家用端先核對 YMES schema/migrations，只新增缺漏結構。

### 更新 2026-11-17：MTL ML104 物料群組資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機既有受保護連線直接唯讀呼叫 DBMS_METADATA.GET_DDL，查得 `MESTEST.TBLMTLMATERIALGROUPBASIS` DDL；另查 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES、ALL_IND_COLUMNS。僅查結構，未讀 MES 業務列、未在 Oracle 執行 DDL。
- GROUPNO 與 MATERIALTYPE 的資料字典 column Nullable 顯示 Y，但各有 ENABLED CHECK constraint 強制非 NULL；DATASTAMP NUMBER(11,0) DEFAULT 0 可 NULL。唯一索引為 GroupNo PK index，無其他索引/FK。
- Oracle source DDL 與 PostgreSQL 空表 CREATE SQL 分別在 `database/reference/mestest_mtl_material_group_source_ddl.sql`、`database/reference/mestest_mtl_material_group_create.sql`；群組明細沿用 `mestest_mtl_master_source_ddl.sql`、`mestest_mtl_master_create.sql`。
- 連線秘密仍只在本機受保護設定中；IP、帳號、密碼、SID 不寫入 repo 或待辦，也不需要重新向使用者索取。

### 更新 2026-11-17：MTL ML107 物料標籤對應

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機既有受保護連線唯讀呼叫 DBMS_METADATA.GET_DDL，查得 `MESTEST.TBLMTLLABELMAP` 與 lookup table `MESTEST.TBLPRDLABELBASIS`；並查 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES、ALL_IND_COLUMNS。
- TBLMTLLABELMAP 主鍵為 (MaterialType, MaterialNo, LabelSource, LabelType)，LabelSource=5 是物料來源；DataStamp nullable DEFAULT 0。TBLPRDLABELBASIS 主鍵為 LabelNo，兩表都只有 PK unique index，沒有 FK/額外索引。
- Source DDL / PostgreSQL 空表參考見 `database/reference/mestest_mtl_label_map_source_ddl.sql`、`mestest_mtl_label_map_create.sql`、`mestest_prd_label_basis_lookup_create.sql`。本次只查資料字典結構，未讀業務列、未在 Oracle 執行 DDL。
- IP、帳號、密碼、SID 仍由本機受保護設定提供，未輸出或寫入文件/Git；下次公司端查 DDL 沿用這個既有 PowerShell/ODP.NET 方式。

### 更新 2026-11-17：MTL MLB01 來料 AutoLoader 格式檔設定

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，讀取本機既有受保護連線，唯讀取得 `MESTEST.TBLMTLVENDORALSCRIPT` 的 `DBMS_METADATA.GET_DDL`，並查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`。
- 主鍵為 `MTLFOLDERPATH`；只有 PK unique index，無外鍵/額外索引。`FORMATScript`、`RAWDATAFORMATSCRIPT` 是 CLOB；`DATASTAMP NUMBER(11,0) DEFAULT 0` 可 NULL；`STORERAWDATA`、`SENDMAIL` 為 NOT NULL DEFAULT 0。
- Oracle 來源 DDL 與 PostgreSQL 空表參考分別在 `database/reference/mestest_mtl_autoloader_source_ddl.sql`、`database/reference/mestest_mtl_autoloader_create.sql`。僅查資料字典結構，未讀 MES 業務列，未在 Oracle 執行 DDL。
- 連線秘密仍只在本機受保護設定中；IP、帳號、密碼、SID 未輸出或寫入文件/Git。家用端建立 migration 前須比對 YMES PostgreSQL live schema 與既有 migrations。

### 更新 2026-11-17：EQP B_EQP AUTOLOADER SETUP 設備 AutoLoader

- 公司端以 PowerShell 5.1 + Oracle.ManagedDataAccess 從本機既有受保護連線唯讀取得四張表 DDL/資料字典：`TBLEQPALSCRIPT`、`TBLEQPALSCRIPT_TESTRECIPE`、`TBLEQPALSCRIPT_UNNUMERICFIELD`、`TBLEQPALSCRIPT_COORDINFO`。沒有讀取 MES 業務列，也沒有在 Oracle 執行 DDL。
- Oracle source DDL 與 YMES 空表參考為 `database/reference/mestest_eqp_autoloader_source_ddl.sql`、`database/reference/mestest_eqp_autoloader_create.sql`。主表沒有 PK constraint，存在唯一索引 `(EquipmentNo,FileNameFormat)`；三個子表各有來源複合 PK unique index。四表間沒有 FK。
- `FormatScript`、`RawDataFormatScript` 為 CLOB；`DataStamp NUMBER(11,0) DEFAULT 0` nullable。子表與主表需由 API transaction 一致維護。DDL/schema 與功能規格見 `docs/modules/EQP/設備AutoLoader格式檔設定.md`。
- IP、帳號、密碼、SID 沒有輸出或寫入 Git；家用端只需核對 YMES PostgreSQL 結構並決定 forward migration，不要連 Oracle 建表。

### 更新 2026-11-17：QC111 8D 原因基本資料來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從既有本機受保護 Oracle 連線直接唯讀查詢 MESTEST.TBLQCREASONBASIS_8D、TBLQCREASONSUBTYPE_8D 的 DBMS_METADATA.GET_DDL 及 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES。
- 來源 DDL / PostgreSQL 空表 CREATE 參考：database/reference/mestest_qc_8d_reason_source_ddl.sql、database/reference/mestest_qc_8d_reason_create.sql。兩張表各只有 PK unique index，沒有外鍵或其他索引；DataStamp 是 nullable DEFAULT 0。Subtype ReasonType 是 NUMBER(1,0)，Reason 明細 ReasonType 是 VARCHAR2(50)。
- 本次只讀取資料字典/DDL，沒有讀取 MES 業務列、沒有在 Oracle 執行 DDL；連線字串及憑證未輸出或寫入 Git。
- 同以 Oracle 唯讀查詢 MESTEST.TBLSYSVALUELIST 的 TBLQCREASONBASIS_8D.REASONTYPE 選項，並核對 Customer/Production/MESClient/mesresource.zh-cht.resources：1 Men、人員；2 Machine_8D、設備；3 Material、物料；4 Method、方法；5 Environment、環境。此為系統字典與語系資源，不是業務資料。
- YMES 家用端先比對 live schema/migrations，缺少時才建立 forward migration；WinForms、簽核流程、API DTO/端點及子類別刪除留下無 FK 明細的行為見 docs/modules/QC/8D原因基本資料.md。

### 更新 2026-11-17：QC406 第一處理群組來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從既有本機受保護 Oracle 連線直接唯讀查詢 MESTEST.TBLQCFIRSTGROUP 的 DBMS_METADATA.GET_DDL 與 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES。
- 來源 DDL / PostgreSQL 空表 CREATE 參考：database/reference/mestest_qc_first_group_source_ddl.sql、mestest_qc_first_group_create.sql。主表 PK 為 `(MCLASSNO, OPNO)`，只有 PK unique index，沒有 FK；DataStamp nullable DEFAULT 0，IssueState NOT NULL DEFAULT 0。
- 查找表 `TBLQCMCLASSBASIS` 與 `TBLQCHOLDDISPGROUPBASIS` 的來源 DDL / PostgreSQL CREATE 參考為 database/reference/mestest_qc_first_group_lookups_source_ddl.sql、mestest_qc_first_group_lookups_create.sql。作業站 `TBLOPBASIS` 已有 `mestest_operation_and_system_source_ddl.sql` / `mestest_operation_and_system_create.sql`。
- 查找來源為 TBLQCMCLASSBASIS、TBLOPBASIS、TBLQCHOLDDISPGROUPBASIS；Form 僅載入 IssueState=2。三表 key 與必要欄位已由 Oracle 資料字典直連核對，本功能不新增查找表。
- 本次只讀取 DDL/資料字典，沒有讀取 MES 業務列、沒有在 Oracle 執行 DDL；連線字串及憑證未輸出或寫入 Git。
- WinForms 多作業站新增/複製、`OPNo='*'` 通用設定、Issue Job `FIRST GROUP`、狀態刪除規則與 API 契約見 docs/modules/QC/第一處理群組.md。

### 更新 2026-11-17：QC407 最後處理群組來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從既有本機受保護連線直連唯讀查詢 MESTEST.TBLQCFINALGROUP 的 DBMS_METADATA.GET_DDL 與 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES。
- 來源 DDL / PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_final_group_source_ddl.sql`、`mestest_qc_final_group_create.sql`。PK 為 `(MCLASSNO, OPNO)`，只有 PK unique index、沒有 FK；DataStamp nullable DEFAULT 0，IssueState NOT NULL DEFAULT 0。
- 主分類、作業站、異常處理群組查找表與 QC406 共用，僅查詢 IssueState=2；不新增重複 lookup table。
- 本次只讀取 DDL/資料字典，沒有讀取 MES 業務列、沒有在 Oracle 執行 DDL；連線字串及憑證未輸出或寫入 Git。UI、狀態與 Issue Job `Final GROUP` 規則見 `docs/modules/QC/最後處理群組.md`。

### 更新 2026-11-17：QC404 異常說明來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從既有本機受保護連線直連唯讀查詢 MESTEST.TBLQCHOLDDESCRIPTION 的 DBMS_METADATA.GET_DDL、`I_TBLQCHOLDDESCRIPTION_01` index DDL，以及 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES。
- 來源 DDL / PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_hold_description_source_ddl.sql`、`mestest_qc_hold_description_create.sql`。PK 是 `HoldDescriptionID`，另有 `MClassNo` 非唯一索引，沒有 FK；`HoldDescription` VARCHAR2(4000) NOT NULL；DataStamp nullable DEFAULT 0。
- 主分類查找重用 `TBLQCMCLASSBASIS`，WinForms LoadMClassBasis 預設 IssueState=2；不新增 lookup table。Core 以 `Guid.NewGuid().ToString()` 產生 HoldDescriptionID。
- 本次只讀 DDL/資料字典，沒有讀取 MES 業務列、沒有在 Oracle 執行 DDL；連線字串及憑證未輸出或寫入 Git。Form、狀態、Issue Job `HOLD DESCRIPTION` 規則見 `docs/modules/QC/異常說明.md`。

### 更新 2026-11-17：QC405 異常處理群組

- `TBLQCHOLDDISPGROUPBASIS` Oracle DDL/欄位/PK/index 已由公司端直連唯讀查得並放在 QC406 共用 lookup source DDL；PostgreSQL 空表 CREATE 也已存在。只有 GroupNo PK index，無其他 index/FK。
- `TBLUSRUSERGROUP` Oracle DDL/欄位/複合 PK/索引已於 2026-11-16 由同一受保護連線直接查得；來源與 PostgreSQL 空表 CREATE 參照放在設備工程群組成員 DDL 檔。其 AgentOf 在 Oracle 欄位屬 nullable，但因納入 PK，實際不得為 NULL。QC405 使用 GroupType=5/6。
- 本次未讀業務資料，未執行 Oracle DDL，沒有輸出或保存連線秘密；沒有新 CREATE SQL 要執行。功能及 API handoff 見 `docs/modules/QC/異常處理群組.md`。

### 更新 2026-11-17：QC403 異常原因基本資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 及本機既有受保護連線，唯讀取得 MESTEST.TBLQCHOLDITEMBASIS 的 DBMS_METADATA DDL、ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES/ALL_IND_COLUMNS。
- Oracle source DDL / PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_hold_item_basis_source_ddl.sql`、`database/reference/mestest_qc_hold_item_basis_create.sql`。PK 為 HoldItemNo，只有 PK unique index，沒有 FK/其他 index；CreateERF nullable DEFAULT 1，HoldSystem NOT NULL DEFAULT 0，DataStamp nullable DEFAULT 0，IssueState NOT NULL DEFAULT 0。
- WinForms `HoldSystem` ValueList 對照由 `STD/MEStc/DataImporter/HoldItemDataImporter.cs` enum 核實：0=MES、1=EAP_Exception、2=EDA_Exception。查找來源是已簽核 MClass/SClass/異常處理群組，及已簽核且目前版本 OCAP；未建立重複查找表。
- 本次僅查 DDL/資料字典，沒有讀 MES 業務資料，沒有在 Oracle 執行 DDL；連線字串/憑證未輸出或寫入 Git。畫面、CRUD、匯入與 Issue Job 規則見 `docs/modules/QC/異常原因基本資料.md`。

### 更新 2026-11-17：QC401 主分類基本資料

- TBLQCMCLASSBASIS Oracle DBMS_METADATA DDL 及 PostgreSQL 空表 CREATE SQL 已由先前 PowerShell 5.1 + Oracle.ManagedDataAccess，使用本機既有受保護連線唯讀查得，納入 QC406 共用查找表 reference：`database/reference/mestest_qc_first_group_lookups_source_ddl.sql`、`mestest_qc_first_group_lookups_create.sql`。本次沿用既有結果，未重複連線查詢。
- 主鍵為 MClassNo，只有 PK unique index，沒有 FK 或其他 index；本功能不新增 DDL/CREATE 檔。資料表欄位與 UI/API 規則見 `docs/modules/QC/主分類基本資料.md`。
- 另由公司端原始碼確認匯入器位於 `STD/MESWin/QC/QC_MClassDataImport` 及 `STD/MEStc/DataImporter/MClassDataImporter.cs`；未找到 template binary。Excel 只讀程式與匯入檢查來源，不使用 Oracle 查業務列。
- 不讀取 MES 業務列、不在 Oracle 執行 DDL；IP、帳號、密碼、SID 未輸出或保存於 Git。家用端只核對 YMES PostgreSQL live schema/migrations。

### 更新 2026-11-17：QC402 次分類基本資料來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護連線唯讀取得 `MESTEST.TBLQCSCLASSBASIS` 的 `DBMS_METADATA.GET_DDL`，並單獨查詢 `PK_TBLQCSCLASSBASIS` unique index DDL。
- DDL 檔案：`database/reference/mestest_qc_s_class_basis_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_s_class_basis_create.sql`。
- Primary Key 是 SClassNo；只有此 PK unique index，沒有 FK 或額外 index。MClassNo 在 Oracle DDL 可為 NULL、沒有 FK，但 WinForms 表單必填且僅允許選 IssueState=2 的主分類；由 QC402 API 驗證，不在 PostgreSQL DDL 自行加 FK。
- 本次只有查 Oracle metadata，沒有讀取 MES 業務列或執行 DDL；連線字串、IP、帳號、密碼、SID 未輸出或寫入 Git。
### 更新 2026-11-17：QC101 抽樣表格來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護連線唯讀取得 MESTEST.TBLQCSAMPLINGTABLE 的 DBMS_METADATA table/index DDL，並查 ALL_CONSTRAINTS。
- 主鍵為 (SAMPLINGTABLE, MINNUM, MAXNUM)；只有 PK unique index；四個 NOT NULL 欄位約束；沒有 FK、其他 unique index 或額外索引。Oracle source DDL 與 PostgreSQL 空表 CREATE 參考為 database/reference/mestest_qc_sampling_table_source_ddl.sql、mestest_qc_sampling_table_create.sql。
- 未讀取 MES 業務列、未在 Oracle 執行 DDL；連線字串、IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations，缺少時才建 migration。
### 更新 2026-11-17：QC102 抽樣計劃設定_1916 來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護連線直接唯讀取得 `MESTEST.TBLQCSAMPLING1916` 的 `DBMS_METADATA.GET_DDL` table/index DDL，並查詢 `ALL_CONSTRAINTS`；沒有讀取業務資料。
- DDL 檔案：`database/reference/mestest_qc_sampling_1916_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_sampling_1916_create.sql`。
- 唯一索引 `(SAMPLINGTYPE, MINNUM, MAXNUM, SLEVEL)` 是獨立 unique index，不是 PK constraint；四個 NOT NULL constraint，沒有 FK/其他 index。欄位 nullable/default 依 Oracle DDL 保留。
- 未在 Oracle 執行 DDL；連線字串、IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations。

### 更新 2026-11-17：QC103 抽樣計劃來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護連線直接唯讀取得 `MESTEST.TBLQCSAMPLINGPLAN`、`TBLQCSAMPLINGPARAMETER` 的 DBMS_METADATA table/index DDL，並查詢 ALL_CONSTRAINTS；未讀取業務資料。
- Oracle source DDL：`database/reference/mestest_qc_sampling_plan_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_sampling_plan_create.sql`。
- 主表以 PlanNo 為 PK；參數表以 (PlanNo,ParameterNo) 為複合 PK。兩表只有 PK unique index，沒有 FK/其他 index；欄位 NULL/default 依 Oracle DDL 保留。
- 未在 Oracle 執行 DDL；連線字串、IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations。

### 更新 2026-11-17：QC104 Wafer 抽樣計劃來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護連線直接唯讀取得 `MESTEST.TBLQCSAMPLINGPLAN_WAFER`、`TBLQCSAMPLINGRANGE`、`TBLQCSAMPLINGAREA_WAFER` 的 DBMS_METADATA table/index DDL，並查詢 ALL_CONSTRAINTS；未讀取業務列。
- Oracle source DDL：`database/reference/mestest_qc_sampling_plan_wafer_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_sampling_plan_wafer_create.sql`。
- 主檔 PK 為 PlanNo；Area PK 為 (PlanNo,Area)；Range 無 PK/index/FK。三表沒有 FK。`TBLQCSAMPLINGRANGE` 由 WinForms QC103/QC104 共用名稱，API/schema 變更前需核對 YMES 現有使用。
- 未在 Oracle 執行 DDL；連線字串、IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations。

### 更新 2026-11-17：QC105 品質原因子類別來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，讀取公司端既有受保護連線設定，直接唯讀取得 `MESTEST.TBLQCREASONSUBTYPEBASIS` 的 DBMS_METADATA table/index DDL 與 ALL_CONSTRAINTS；未查詢業務列。
- Oracle source DDL：`database/reference/mestest_qc_reason_subtype_basis_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_reason_subtype_basis_create.sql`。
- 主鍵為 ReasonSubType；唯一索引只有 PK index，無 FK/其他 index。欄位 NULL/default 依 DDL 記錄於 `docs/modules/QC/品質原因子類別資料.md`。
- 未在 Oracle 執行 DDL；連線字串、IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations。

### 更新 2026-11-17：QC106 品質原因基本資料來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護設定唯讀取得 `MESTEST.TBLQCREASONBASIS` DBMS_METADATA table/index DDL 與 ALL_CONSTRAINTS；未查詢業務列。
- Oracle source DDL：`database/reference/mestest_qc_reason_basis_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_reason_basis_create.sql`。
- 主鍵為 ReasonNo；唯一索引只有 PK index，無 FK/額外 index。欄位 NULL/default 與簽核/API 規則記於 `docs/modules/QC/品質原因基本資料.md`。
- 未在 Oracle 執行 DDL；連線字串、IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations。

### 更新 2026-11-17：QC107 計數判別法則來源表

- 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 透過公司端既有受保護設定唯讀取得 `MESTEST.TBLQCATTRULEBASIS`、`TBLQCATTRULEDETAIL`、`TBLQCAQL` table/index DBMS_METADATA DDL 與 ALL_CONSTRAINTS；未查詢 MES 業務列。
- Oracle source DDL：`database/reference/mestest_qc_att_rule_basis_source_ddl.sql`、`database/reference/mestest_qc_aql_source_ddl.sql`；PG CREATE 參考為對應 `_create.sql`。
- 主表 PK RuleNo；detail PK (RuleNo,Action,ReasonType,ReasonLevel)；AQL PK (AQLType,MinNum,MaxNum,SLevel,AQL)。三表皆無外鍵/額外索引；主與明細皆無 DataStamp。欄位 nullable/default 詳見 `docs/modules/QC/計數判別法則基本資料.md`。
- 本次僅查 metadata、沒有讀取業務列或執行 Oracle DDL；IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations，現有 TBLQCAQL 必須優先重用。

### 更新 2026-11-17：QC108 計量品管法則來源表

- 使用 PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護設定唯讀取得 `MESTEST.TBLQCRULEBASIS` 的 DBMS_METADATA table/index DDL 與 ALL_CONSTRAINTS；未查詢 MES 業務列。
- Oracle source DDL：`database/reference/mestest_qc_variable_rule_basis_source_ddl.sql`；PostgreSQL CREATE 參考：`database/reference/mestest_qc_variable_rule_basis_create.sql`。
- PK 為 RuleSerial；唯一索引只有 PK index，沒有外鍵或額外索引。RuleNo 沒有 DB unique constraint，舊服務以大寫 RuleNo 檢查重複；DataStamp nullable DEFAULT 0。
- 僅查詢 metadata，沒有在 Oracle 執行 DDL；IP、帳號、密碼、SID 未輸出或寫入 Git。家用端只核對 YMES PostgreSQL schema/migrations。

### 更新 2026-11-17：QC109 要因資料維護來源表

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護設定唯讀查 `MESTEST.TBLSYSMESPARAMETER` 與 `ALL_TABLES` 中符合舊程式 `TableName LIKE 'FC_%'` 的表，再用 DBMS_METADATA、ALL_INDEXES、ALL_CONSTRAINTS 取得結構。本次查得 `FC_POSIONLIST`、`FC_QCFORMCALLBACKITEMMAP`、`FC_THICKNESS` 三表。
- Oracle source DDL：`database/reference/mestest_qc_factor_maintain_source_ddl.sql`；PostgreSQL CREATE 參考：`database/reference/mestest_qc_factor_maintain_create.sql`。四表各只有 PK unique index，沒有 FK/額外索引。
- 僅查詢表名與 DDL/資料字典 metadata，沒有讀取 MES 業務列，沒有在 Oracle 執行 DDL；IP、帳號、密碼、SID 未輸出或寫入 Git。家用端核對 YMES PostgreSQL 中既有參數目錄與 FC 表，必要時才建立 forward migration。

### 更新 2026-11-17：QC110 特殊主檔維護

- QC110 使用相同的 `TBLSYSMESPARAMETER` 目錄與 `FC_%` 動態表機制，但篩選 `ParameterClass=0`；QC109 篩選 `ParameterClass=1`。請家用端以獨立 FunctionKey/API 權限處理兩個功能。
- QC110 所用 `TBLSYSMESPARAMETER`、`FC_POSIONLIST`、`FC_QCFORMCALLBACKITEMMAP`、`FC_THICKNESS` Oracle metadata DDL 及 PostgreSQL CREATE 參考已在 QC109 同一批次取得並交付，檔案位於 `database/reference/mestest_qc_factor_maintain_{source_ddl,create}.sql`；本次未重複連 Oracle 或查詢業務列，不需另一份相同 DDL。
- 公司端只新增 Vue DEV 頁與 API handoff；YMES PostgreSQL 是否已有相同結構由家用端比對 live schema/migrations 決定，僅對缺少項新增 forward migration。不得在 Oracle 執行 DDL、不得從 MES 複製業務資料。

### 更新 2026-11-17：QC201 計數品管項目

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端本機既有受保護連線設定直接唯讀連接 MESTEST，取得 18 個 QC201 主表/子表/引用物件的 DBMS_METADATA DDL、欄位、NULL/default、constraints、PK/index metadata。連線方式沿用本檔既有公司端 Oracle 設定；不透過 DBeaver 操作畫面，不讀 MES 業務列。
- 原始結構記錄：`database/reference/mestest_qc_item_attributes_source_ddl.sql`；四張直接維護子表的 PostgreSQL CREATE 參考：`database/reference/mestest_qc_item_attributes_create.sql`；主表 CREATE 已存在於 MTL 共用 reference SQL。只有 YMES schema 核對確認缺表/欄位後才新增 migration。
- IP、帳號、密碼、SID 與 protected config 檔案路徑不寫入文件/SQL/Git；沒有在 Oracle 執行 DDL。

### 更新 2026-11-17：QC112 品質原因產品指導書

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護設定直接唯讀取得 `MESTEST.TBLQCREASONPRDSOPFILE` 的 `DBMS_METADATA.GET_DDL`，並查詢欄位、PK、索引及外鍵字典。結構含四欄，PK `(REASONNO, PRODUCTNO)`；只有 PK unique index，無 FK、DataStamp 或其他索引。
- Oracle source DDL 與 PostgreSQL 空表 CREATE 參考分別為 `database/reference/mestest_qc_reason_prd_sop_file_source_ddl.sql`、`database/reference/mestest_qc_reason_prd_sop_file_create.sql`。家用端已核對 YMES live schema；`0020_qc112_reason_product_sop_file.sql` 只補缺少的 `tblqcreasonbasis` 與 `tblqcreasonprdsopfile`，並授予 `ymes_app` 必要 table privileges。
- 僅查詢 Oracle 資料字典，沒有讀取 MES 業務列、沒有在 Oracle 執行 DDL。連線值及檔案服務參數值均未輸出、保存或提交。YMES API 的 QC112 附件存於獨立 named volume，不沿用未存在的 MES file-service 設定。

### 更新 2026-11-17：QC202 計數管制內容

- MESTEST.TBLSPCATTLIMIT Oracle DDL 沿用 QC201 當次由 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接連線取得的來源字典結果；本次未透過 DBeaver UI 查詢。來源 reference：database/reference/mestest_qc_spc_att_limit_source_ddl.sql，欄位及索引資訊也見 mestest_qc_item_attributes_source_ddl.sql 的 TBLSPCATTLIMIT 區塊。
- QC202 不需要新增 Oracle 連線設定。既有連線方法、憑證保護原則和 driver 相容性見本文件前段；連線值只從本機受保護設定讀取，不輸出、不寫入 Markdown/Git。本次只引用既有結構查詢，沒有讀取 MES 業務列或在 Oracle 執行 DDL。
- YMES PostgreSQL 空表參考 database/reference/mestest_qc_spc_att_limit_create.sql 以 JSONB 承接舊 Oracle 動態因子欄位，屬 YMES 固定 schema 適配；家用端需先核對 live schema/migrations，不得把參考檔直接當 migration。

### 更新 2026-11-17：QC203 計數品管項目判別法則對應

- 公司端使用 Windows PowerShell 5.1、既有受保護的 MESTEST 連線設定與 Oracle.ManagedDataAccess，唯讀查詢 TBLSPCQCATTRULEMAPBASIS、TBLSPCQCATTRULEMAPDETAIL、TBLSPCQCATTRULEMAPPARAMETER 的 DBMS_METADATA DDL、ALL_TABLES 與獨立 index metadata；未查業務列，也未在 Oracle 執行 DDL。過程採純 metadata SELECT；一次 session 被 Oracle 中斷後以精簡查詢重試並成功。
- 原始 Oracle DDL reference：database/reference/mestest_qc_attribute_rule_map_source_ddl.sql；PostgreSQL CREATE reference：database/reference/mestest_qc_attribute_rule_map_create.sql。後者將來源動態因子欄適配為 JSONB，並提議 sequence 供 YMES serial 使用；必須先核對 live schema、migration 與共用 serial service，不可直接當 migration 執行。
- 連線設定只在本機受保護附件內讀取，未把 IP、帳號、密碼、SID、連線字串或附件路徑輸出、保存到專案或提交 Git。

### 更新 2026-11-17：QC204 刪除計數型品管項目量測記錄

- QC204 所用的 `TBLQCITEMFORATTRIBUTES`、`TBLSPCATTBASISLOG`、`TBLSPCATTDETAILLOG`、`TBLSPCATTEDITLOG`、`TBLSPCATTDETAILLOG_TAPE` DDL 已存在 `database/reference/mestest_qc_item_attributes_source_ddl.sql`，本次直接閱讀現有 reference，未重新連 Oracle，也未查業務資料。
- QC204 不新增 Oracle/YMES 資料表。家用端需先比較 PostgreSQL migration/schema；只有缺少來源日誌表時才按既有 Oracle reference 設計 YMES migration/Create SQL，保留已存在 schema 與資料。

### 更新 2026-11-17：QC205 計量品管項目 THEIL BU1

- 公司端沿用既有受保護本機連線，以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST，唯讀查詢 ALL_TABLES、DBMS_METADATA.GET_DDL 及索引字典。
- 取得 XX_TBLQCITEM_MEMO、XX_TBLSPC_TEMPDATA_VAR、TBLSPCVARDETAILLOG，以及 QC205 刪除/複製/引用檢查所需的 23 個候選物件；其中 TBLSPCQCHARTDETAIL、TBLSPCQCHARTDETAILLOG、TBLSPCQCHARTRULE、TBLSPCQCHARTBASIS 在 MESTEST 不存在。未讀業務資料、未在 Oracle 執行 DDL。
- Oracle source DDL：database/reference/mestest_qc205_theil_custom_source_ddl.sql、mestest_qc205_variable_dependencies_source_ddl.sql；Memo PostgreSQL Create 參考：mestest_qc205_theil_custom_create.sql。家用端先核對 YMES live schema/migrations，再決定必要 migration。
- 連線秘密、主機值、帳號、密碼、SID 與受保護附件路徑未輸出或寫入 Git。
### 更新 2026-11-17：QC209 計量品管項目管制法則對應

- QC209 `TBLQCITEMRULE` Oracle DDL/PK 沿用 QC205 前次以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀擷取結果：`database/reference/mestest_qc205_variable_dependencies_source_ddl.sql`。`TBLQCRULEBASIS` 沿用 QC108 直接查得來源 reference。本次未重複連線，也未查 MES 業務列或執行 Oracle DDL。
- QC209 新增 YMES schema-only Create 參考：`database/reference/mestest_qc209_variable_item_rule_map_create.sql`；需由家用端比對 live PostgreSQL schema/migrations 後再決定是否建立 migration。

### 更新 2026-11-17：QC211 二次檢驗抽樣計畫

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，經公司端既有受保護設定唯讀連接 MESTEST；以 DBMS_METADATA.GET_DDL 與 ALL_* 字典取得 TBLQCSAMPLINGFOR2NDINSP 欄位、constraint、index metadata。Oracle source DDL 為 database/reference/mestest_qc211_second_inspection_sampling_source_ddl.sql。
- 主表有五個 NOT NULL 欄位、QCITEMTYPE/ DATASTAMP 預設值；無 PK/FK constraint，唯一索引 U_TBLQCSAMPLINGFOR2NDINSP_01 的欄位順序為 QCITEMNO、QCITEMTYPE、OPNO、OLDSAMPLEPLAN。PostgreSQL schema-only Create 參考為 database/reference/mestest_qc211_second_inspection_sampling_create.sql。
- 只查結構 metadata，未讀業務列、未在 Oracle 執行 DDL。IP、帳號、密碼、SID 與受保護連線設定未寫入 Git。

### 更新 2026-11-17：QC212 計量品管項目群組

- 本次直接閱讀已保存的 Oracle source DDL reference，沒有再次連線 Oracle：`TBLQCITEMGROUPBASIS` 在 `mestest_mtl_qc_item_tables_source_ddl.sql`；`TBLQCITEMGROUPDETAIL` 與 `TBLQCCALCULATESCRIPT` 在 `mestest_qc205_variable_dependencies_source_ddl.sql`；`XX_TBLQCITEM_MEMO` 在 `mestest_qc205_theil_custom_source_ddl.sql`；共用 `TBLQCITEMPARAMETER` / `TBLOPQCITEM` 也各有既有 DDL reference。
- 新增 `database/reference/mestest_qc212_item_group_create.sql`，僅補 PostgreSQL YMES 的 `tblqcitemgroupdetail`、`tblqccalculatescript` schema-only CREATE 參考。群組主表與 THEIL Memo 已各有先前 CREATE 參考；家用端要先核對 live PostgreSQL 和 migration，再補缺表 migration。
- 本次未讀 Oracle 業務列、未在 Oracle 執行 DDL；未使用 DBeaver 螢幕查詢，連線秘密未輸出、未寫入專案。

### 更新 2026-11-17：QC210 刪除計量型品管項目量測記錄

- QC210 依賴的變數量測 Oracle DDL 沿用先前以 PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀取得的 reference：database/reference/mestest_qc205_variable_dependencies_source_ddl.sql、mestest_qc205_theil_custom_source_ddl.sql、mestest_qc_item_attributes_source_ddl.sql。本次重新核對已保存的 CREATE TABLE/index 定義，未再次連 Oracle，未讀業務資料。
- PostgreSQL 空表 CREATE 參考為 database/reference/mestest_qc210_variable_measurement_log_delete_create.sql；包含 9 張 SPC 日誌表的來源欄位/PK/索引。TBLQCSAMPLEPLANCHANGE 沿用 QC201 的 mestest_qc_item_attributes_create.sql。
- 公司端未連 YMES PostgreSQL。家用端須先比對 live schema 與已部署 migration，再建立缺少的 forward migration；不能把參考檔當成已套用 migration，也不能在 Oracle 執行 PostgreSQL DDL。
- Oracle IP、帳號、密碼、SID 與受保護連線附件路徑仍只存在本機受保護設定，不記錄於 Git。

### 更新 2026-11-17：QC216 計量品管項目群組_減項

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，經本機既有受保護設定直接唯讀查 MESTEST 的 PMI 群組主檔、明細、扣除基準及三張 SPC 表單 map。取得 DBMS_METADATA DDL、ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES；未讀 MES 業務列，未在 Oracle 執行 DDL。
- Oracle source DDL 位於 `database/reference/mestest_qc216_*_source_ddl.sql`；PostgreSQL 空表 CREATE 參考 `database/reference/mestest_qc216_variable_item_group_pmi_create.sql`。六表均只有 Oracle PK unique index，沒有 FK 或額外索引。`TBLQCGROUPDEDUCTIONBASIS_PMI` 的 Factor 欄位會由舊 Core 動態新增，YMES 參考改用 `factorvalues JSONB`，不是 Oracle 欄位的原樣複製。
- 查詢僅限資料字典/DDL。連線 IP、帳號、密碼、SID 和受保護設定位置未輸出或寫入 Git；公司端不連 YMES PostgreSQL。家用端必須先查 live schema/migrations，只為缺漏結構建立 forward migration。

### 更新 2026-11-17：QC213 計數品管項目群組

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機既有受保護連線唯讀連至 MESTEST，取得兩張 QC213 主/明細表及兩張 Core 硬刪依賴表的 DBMS_METADATA.GET_DDL、ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES metadata。WIP 檢查表的來源 DDL 已在既有 QC205 dependency reference。
- Oracle source DDL：`mestest_qc213_attribute_item_group_basis_source_ddl.sql`、`mestest_qc213_attribute_item_group_detail_source_ddl.sql`、`mestest_qc213_attribute_item_group_op_detail_source_ddl.sql`、`mestest_qc213_attribute_item_group_prd_item_source_ddl.sql`；WIP source 為 `mestest_qc205_variable_dependencies_source_ddl.sql`。PostgreSQL YMES 空表 CREATE 參考：`mestest_qc213_attribute_item_group_create.sql`，列出 QC213 主/明細表、OP Group/PRD 清理關聯、WIP 使用檢查表與來源索引。
- 主檔 PK 為 GROUPNO；明細 PK 為 (GROUPNO, QCITEMNO)。兩表僅有 PK unique index，沒有 FK 或額外 index。預設值欄位在 Oracle 可為 NULL，CREATE 參考保留這項語意。額外查得 TBLOPGQCITEMDETAIL PK=(OPNO,QCITEMNO)，TBLPRDQCITEM PK=(PRODUCTNO,PRODUCTVERSION,OPNO,QCITEMNO)，兩表無 FK/額外索引；TBLWIPTEMP_QCITEM 無 PK，只有 (LOTNO,QCITEMNO) 與 (LOTNO) 索引。
- Legacy Core 硬刪流程先確認 TBLWIPTEMP_QCITEM 沒有該 QC 群組的在線記錄，後清主表/明細以及 TBLQCITEMPARAMETER、TBLOPQCITEM、TBLOPGQCITEMDETAIL、TBLPRDQCITEM 對應資料。家用端須核對 YMES 實際關聯欄位並以 transaction 維持一致；共用 parameter/OP source DDL 沿用既有 QC reference。
- 只查結構 metadata，未查 MES 業務列、未在 Oracle 執行 DDL。IP、帳號、密碼、SID 與受保護連線設定未輸出或寫入 Git。家用端只查 YMES PostgreSQL live schema/migrations，再對缺表建立 migration。

### 更新 2026-11-17：QC218 計數品管項目產品原因對應設定

- 公司端使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，沿用本機受保護 MESTEST 唯讀連線，查詢兩張 mapping 表與三張共用 lookup 表的 DBMS_METADATA table/index DDL、欄位 nullable/default、PK/index/FK metadata；未查 MES 業務資料列，未在 Oracle 執行 DDL。
- Oracle source DDL：`mestest_qc218_tblqcitemprdreasonmap_source_ddl.sql`、`mestest_qc218_tblqcitemreasonmap_source_ddl.sql`、`mestest_qc218_tblqcitemforattributes_source_ddl.sql`、`mestest_qc218_tblqcreasonbasis_source_ddl.sql`、`mestest_qc218_tblprdproductbasis_source_ddl.sql`。PostgreSQL CREATE-only 參考只建立兩張 mapping 表：`mestest_qc218_item_product_reason_map_create.sql`。Mapping tables 都只有 PK unique index，沒有 FK 或其他索引。
- 僅查 Oracle metadata；連線 IP、帳號、密碼、SID 和受保護設定位置未輸出或寫入 Git。公司端未連 YMES PostgreSQL。家用端先核對 PostgreSQL live schema/migrations，只為缺少的 mapping 結構建立 forward migration；三張共用 lookup tables 不可重建。

### 更新 2026-11-17：QC214 計量品管項目匯入

- QC214 沿用先前以 PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀查得的 QC205/QC201 Oracle 結構 reference：`mestest_mtl_qc_item_tables_source_ddl.sql`、`mestest_qc205_variable_dependencies_source_ddl.sql`、`mestest_qc_item_attributes_source_ddl.sql`；QC210 PostgreSQL CREATE 參考為 `mestest_qc210_variable_measurement_log_delete_create.sql`。本次直接閱讀 WinForms Form、wsQC 與 clsQCBasis，沒有再次連 Oracle、沒有讀業務列、沒有執行 DDL。
- QC214 是匯入流程，不需要新 Oracle 表或獨立 PostgreSQL CREATE SQL。`TBLQCITEMFORVARIABLES` 空表 CREATE 參考在 `mestest_mtl_qc_item_tables_create.sql`；子表和引用表依 QC205/QC210/QC201 的現有 CREATE/reference 核對。
- Core 對 SPC Chart Basis 的引用拼字與現有 QC205 dependency DDL 清單的缺表拼字不一致。家用端依 YMES live schema、migration 及 API 實際 SQL 確認正式物件名；不要為了讓舊拼字通過而臆造一張新表。
- 本次沒有新查詢或資料連線。IP、帳號、密碼、SID 與受保護設定都未輸出或寫進 Git；公司端不連 YMES PostgreSQL。

### 更新 2026-11-17：QC215 計數品管項目匯入

- QC215 沿用先前已保存的 QC201/QC205/QC213 Oracle 結構參照：`mestest_mtl_qc_item_tables_source_ddl.sql`、`mestest_qc_item_attributes_source_ddl.sql`、`mestest_qc213_attribute_item_group_detail_source_ddl.sql` 及 QC205 dependency DDL；PostgreSQL CREATE 參考沿用對應 QC201/QC205/QC213 reference。本次直接閱讀 WinForms Form、wsQC 與 clsQCBasis，沒有再次連 Oracle、沒有讀業務列、沒有執行 Oracle DDL。
- QC215 是匯入既有 `TBLQCITEMFORATTRIBUTES` 計數品管資料的功能，沒有 QC215 專用資料表，不新增 CREATE SQL。範圍依賴 QC Item Parameter/Factor/Reason Map、抽樣計畫、作業站、群組及 SPC 既有資料表；不得重建共用表。家用端只比對 YMES PostgreSQL live schema/migrations，缺漏時建立 forward migration。
- 連線 IP、帳號、密碼、SID 與受保護設定都未輸出或寫進 Git；公司端不連 YMES PostgreSQL。

### 更新 2026-11-17：QC302 匯入管制圖內容

- 公司端以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，使用本機受保護的 MESTEST 唯讀設定，查詢 `TBLSPCQCCHARTBASIS`、`TBLSPCQCCHARTDETAIL`、`TBLSPCQCCHARTDETAILLOG`、`TBLSPCQCCHARTRULE` 的 DBMS_METADATA table/index DDL。沒有讀 MES 業務資料列，沒有在 Oracle 執行 DDL。
- Oracle source DDL `mestest_qc302_spc_qc_chart_source_ddl.sql` 與 PostgreSQL 空表 CREATE-only 參考 `mestest_qc302_spc_qc_chart_create.sql` 已保存於 `database/reference/`。QC302 匯入不會新增/更新 `TBLSPCQCCHARTSAMPLANPARAMETER`，因此未納入此功能的 CREATE handoff。
- Oracle 欄位中的 FactorNo 動態欄位在 YMES CREATE 參考採 `factorvalues JSONB`；家用端須核對 live schema/migrations 並檢查重複 QCItem/Factor 組合，才建立 forward migration。連線值未輸出或寫入 Git；公司端不連 YMES PostgreSQL。

### 更新 2026-11-17：QC301 管制圖內容

- QC301 共用 QC302 已查得的 `TBLSPCQCCHARTBASIS`、`TBLSPCQCCHARTDETAIL`、`TBLSPCQCCHARTDETAILLOG`、`TBLSPCQCCHARTRULE` Oracle DDL；本次另以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，使用本機受保護 MESTEST 唯讀設定，直接查 `TBLSPCQCCHARTSAMPLANPARAMETER` 的 DBMS_METADATA table/index DDL。
- 新增 Oracle DDL reference `mestest_qc301_chart_sampling_parameter_source_ddl.sql` 和 PostgreSQL 空表 CREATE-only 對照 `mestest_qc301_chart_sampling_parameter_create.sql`。參數表 PK=(FactorSerial,ParameterNo)，未查到 FK 或額外索引。
- 僅查 Oracle 結構 metadata，未讀業務資料列、未在 Oracle 執行 DDL。公司端未連 YMES PostgreSQL；家用端須先核對 live schema/migrations，缺少時才新增 forward migration。IP、帳號、密碼、SID 與受保護設定未輸出或寫入 Git。

### 更新 2026-11-18：QC303 品管項目規格

- QC303 沿用已保存的 Oracle DDL：`database/reference/mestest_qc205_variable_dependencies_source_ddl.sql` 中 `TBLQCSPECDETAIL` 與 `TBLQCSPECBASIS` 區塊。該 DDL 是先前由公司端 PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀取得，本次沒有改用 DBeaver 螢幕操作，也沒有重新讀業務列或執行 Oracle DDL。
- PostgreSQL 適配的 CREATE-only 對照 `database/reference/mestest_qc303_spec_basis_create.sql` 將因子欄收納為 JSONB。家用端查 live schema 後確認 QC303 Basis/Detail 缺少，套用 migration `database/migrations/0026_qc303_spec_basis.sql`；套用前備份 `/opt/ymes/backups/ymes_before_0026_qc303_20261118.dump` 通過 `pg_restore --list`。Migration 只建 QC303 結構與 `ymes_app` 權限；共用 QC Item/Factor/Parameter/Issue/Job/QCSN 資源未建立。
- 遠端 `ymes-web` 已更新 QC303 App.vue 路由並單獨重建，healthy；API readiness=200、未登入 QC303 API=401、Web QC303 route=200。app-browser 已登入核對正式選單、頁面、四種狀態切換及 Close。正式 QC Item 清單為空，業務 CRUD 暫無資料可端到端驗收。詳細 API 限制與下一步記於 `docs/modules/QC/品管項目規格.md`。
- 本次未輸出或寫入 Oracle IP、帳號、密碼、SID 或本機受保護連線設定。

### 更新 2026-11-17：QC304 物料規格設定

- QC304 的 Chart Basis/Detail/DetailLog Oracle DDL 沿用 QC302 既有 PowerShell 5.1 + Oracle.ManagedDataAccess 直連唯讀查詢 reference `mestest_qc302_spc_qc_chart_source_ddl.sql`；MTL/QC Item/Group DDL 沿用已保存 MTL、QC201、QC205、QC212 references。本次直接閱讀 WinForms Form、wsQC、clsQCBasis 原碼，未重新查 Oracle。
- QC304 沒有新專屬資料表，重用 QC302 已建立的 chart schema/migration 0024 與既有物料/QC Item 關聯表；未新增 CREATE SQL。家用端先查 YMES live schema/migrations，只有確認相依物件缺漏才新增 forward migration。
- 本次未查 MES 業務資料列，未在 Oracle 執行 DDL；未輸出或寫入 IP、帳號、密碼、SID 或本機受保護連線設定。

### 更新 2026-11-17：QC305 產品規格設定

- QC305 的 Chart Basis/Detail/DetailLog Oracle DDL 沿用 QC302 reference `mestest_qc302_spc_qc_chart_source_ddl.sql`；產品主檔 DDL 沿用 `mestest_qc218_tblprdproductbasis_source_ddl.sql`，PRD QC Item/Variable/Factor 依賴沿用 QC205 reference，QC Item Group CREATE 沿用 QC212 reference。本回合直接讀 `frmQCProductSpec.vb`、`clsQCBasis.cs` 與既有 DDL 檔，沒有重新連 Oracle 或讀取業務列。
- QC305 不新增表；重用 YMES Chart Basis/Detail/DetailLog、產品、PRDQCITEM、QC Item/Factor/Group schema。`TBLPRDTYPE` 是舊產品類別 lookup 依賴，但 repo 沒有獨立 Oracle DDL reference；家用端先核對 live schema/API，若確認 YMES 缺少對應物件，再由公司端透過 PowerShell + Oracle.ManagedDataAccess 取得原始 DDL。
- 產品 Basis 的動態 PRODUCT 因子在 YMES 使用 `factorvalues JSONB`；家用端需按 QC302 實際資料存取方式核對舊 physical `product` 欄的相容性。QC305 Core 以 ProductNo 而非 ProductVersion/OPNo 讀寫 chart basis，規格已記錄此舊行為。
- 本回合未在 Oracle 執行 DDL、未查 YMES PostgreSQL、未輸出或寫入 IP、帳號、密碼、SID 或受保護連線設定。

### 更新 2026-11-18：QC409 OCAP 異常單處置調整

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，讀取既有受保護 DatabaseConfigs.CS.Test.Mes.ConnectionString，直連 MESTEST 查 DBMS_METADATA.GET_DDL 及 index metadata。查詢只讀結構，不讀 WIP 業務列；未在 Oracle 執行 DDL/DML，連線值未輸出或寫入 Git。
- 專用表 DDL：mestest_qc409_wip_ocap_source_ddl.sql，涵蓋 TBLWIPERFOCAPDISPOSITION、TBLWIPERFOCAPSTATE、TBLWIPERFOCAPGROUPSTATE。
- 核心 ERF/WIP/通知依賴 DDL：mestest_qc409_wip_disposition_dependencies_source_ddl.sql，涵蓋 TBLWIPERFBASIS、TBLWIPERFBATCHLOT、TBLWIPERFDISPOSITION、TBLWIPERFHOLDREASONDISP、TBLWIPLOTSTATE、TBLWIPLOTLOG、TBLWIPGOODBINSTATE、TBLWIPERF_ATTACHFILE、TBLWIPERFOCAP_ATTACHFILE、TBLUSRUSERBASIS、TBLENTCUSTOMERCONTACTOR，以及來源索引。
- mestest_qc409_wip_ocap_create.sql 僅為三張 OCAP 專用表提供 YMES PostgreSQL schema-only Create 對照；其他表為共用 WIP/ENT/USR schema，家用端需查 live schema/migrations 再適配，勿重建或盲目套用 Oracle DDL。
### 更新 2026-11-18：OP103 作業站類別 TBLOPTYPE

- 以公司端既有受保護 Oracle 設定，透過 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直連唯讀取得 MESTEST.TBLOPTYPE 的 DBMS_METADATA.GET_DDL 與索引資訊；DDL 保存為 database/reference/mestest_op103_optype_source_ddl.sql。只讀 metadata，沒有讀 MES 業務資料列或執行 Oracle DDL；連線秘密沒有寫入 Git。
- 確認主鍵只有 OPTYPE；無 FK/額外 index。DATASTAMP nullable + DEFAULT 0；ISSUESTATE NOT NULL + DEFAULT 0。PostgreSQL CREATE-only 對照為 database/reference/mestest_op103_optype_create.sql，不等於 migration。
- WinForms 舊 Core 新增作業站類別前，會檢查 TBLOPBASIS.OPNO 是否已存在同名 OP；刪除會先清除 TBLOPPROPERTY 中對應 OPNo。家用端須先比 live schema 與 YMES OP Property API，再實作交易及 namespace 保護，詳見 docs/modules/OP/作業站類別資料.md。

### 更新 2026-11-18：OP101 作業站法則設定

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機受保護連線唯讀取得 `MESTEST.TBLOPCONTROLRULE` 的 `DBMS_METADATA.GET_DDL`，並查 `ALL_CONSTRAINTS`/`ALL_INDEXES`；確認僅有 RuleNo 主鍵唯一索引，無 FK 或其他索引。
- Oracle source DDL 與 PostgreSQL CREATE-only 參考：`database/reference/mestest_op101_control_rule_source_ddl.sql`、`mestest_op101_control_rule_create.sql`。未讀 MES 業務列，沒有在 Oracle 執行 DDL；憑證未輸出或保存到 Git。

### 更新 2026-11-18：OP102 企業邏輯設定

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護 DatabaseConfigs.CS.Test.Mes.ConnectionString 直連 MESTEST，唯讀取得 TBLOPBUSINESSRULEBASIS、TBLOPSCENARIOBASIS 的 DBMS_METADATA.GET_DDL，並查 ALL_INDEXES/ALL_CONSTRAINTS。
- 兩表各只有主鍵 unique index、沒有外鍵或額外索引。Oracle source DDL 與 PostgreSQL CREATE-only 對照分別保存於 OP102 reference 檔案；情境表僅為 DT 選項 lookup。
- 僅查結構 metadata，沒有查詢 MES 業務資料列、沒有在 Oracle 執行 DDL；連線值未輸出或放入 Git。

### 更新 2026-11-18：OP105 作業站群組資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機受保護的 MESTEST 設定直連唯讀取得 TBLOPGROUPBASIS、TBLOPGROUPDETAIL 的 DBMS_METADATA.GET_DDL，並查 ALL_TABLES、ALL_INDEXES、ALL_CONSTRAINTS。
- 兩表只有主鍵唯一索引，沒有 FK/額外 index。來源 DDL 與 PostgreSQL CREATE-only 對照分別保存於 database/reference/mestest_op105_group_basis_source_ddl.sql、mestest_op105_group_basis_create.sql；first-phase bootstrap 也已同步 Oracle DEFAULT 0。
- 只讀結構 metadata，未讀 MES 業務資料列、未在 Oracle 執行 DDL/DML；連線秘密未輸出或提交。家用端需先查 YMES live schema/migrations，已存在的表只補必要 defaults migration。

### 更新 2026-11-18：OPB03 客戶站點對應設定

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從受保護的 MESTEST 連線唯讀執行 DBMS_METADATA.GET_DDL，並查 ALL_CONSTRAINTS、ALL_INDEXES。
- 取得 TBL_BOPCUSTOPMAPBASIS、TBL_BOPCUSTOPMAPDETAIL DDL；兩表只有欄位 NOT NULL checks 與 PK，只有 PK unique index，沒有 FK/額外索引。
- Oracle DDL 與 PostgreSQL CREATE-only 參照分別保存於 database/reference/mestest_opb03_customer_op_mapping_source_ddl.sql、database/reference/mestest_opb03_customer_op_mapping_create.sql。
- 只讀結構 metadata，未查 MES 業務資料列、未執行 Oracle DDL/DML；連線秘密未輸出或寫入 Git。家用端先查 live schema/migrations，確定缺表才加 forward migration。

### 更新 2026-11-18：OPB02 ECN 作業站群組設定

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護的 `DatabaseConfigs.CS.Test.Mes` MESTEST 設定唯讀取得 `TBLOPECNGROUPBASIS`、`TBLOPECNGROUPDETAIL` 的 `DBMS_METADATA.GET_DDL`，並查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`。
- Basis PK 為 `OPGROUPNO`；Detail PK 為單欄 `OPNO`。兩張表僅有 PK unique index 與 NOT NULL check，沒有 FK 或其他獨立 index。Basis `ISSUESTATE` 必填但無 Oracle default；`DATASTAMP` nullable DEFAULT 0。
- Oracle source DDL 與 PostgreSQL CREATE-only 參照為 `database/reference/mestest_opb02_ecn_operation_group_source_ddl.sql`、`database/reference/mestest_opb02_ecn_operation_group_create.sql`。只查 metadata，未讀業務列、未執行 Oracle DDL/DML，連線秘密未輸出或提交；家用端先核對 live schema 再補 forward migration。

### 更新 2026-11-18：OPB01 作業站參數群組設定

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護的 `DatabaseConfigs.CS.Test.Mes` 設定唯讀取得 `TBLOPGROUPATTRIB`、共用查找表 `TBLSYSELEMENTBASIS` 的 `DBMS_METADATA.GET_DDL`，並查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`。
- `TBLOPGROUPATTRIB` PK 為 `(CUSTOMERNO, OPGROUPNO, ELEMENTNO)`；只有 PK unique index 與 NOT NULL checks，沒有 FK/額外 index。`BYSECONDCLASS`、`DATASTAMP` nullable DEFAULT 0。`TBLSYSELEMENTBASIS` 是 first-phase 已存在共用表，本功能不重建。
- Oracle source DDL 與 PostgreSQL CREATE-only 參考為 `database/reference/mestest_opb01_operation_group_attribute_source_ddl.sql`、`database/reference/mestest_opb01_operation_group_attribute_create.sql`。metadata-only；未讀業務列、未執行 Oracle DDL/DML，連線秘密未輸出或提交。家用端先核對 live schema 後，只對實際缺表新增 forward migration。

### 更新 2026-11-18：PRS PS101 生產區段資料

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機受保護連線直連 MESTEST 唯讀取得 `TBLPRSPRODUCTIONSEGMENT` 的 `DBMS_METADATA.GET_DDL`、`ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`，並取得 PK index DDL。未讀業務列、未在 Oracle 執行 DDL/DML、未輸出或提交連線秘密。
- Oracle source DDL：`database/reference/mestest_prs101_production_segment_source_ddl.sql`；PostgreSQL CREATE-only：`database/reference/mestest_prs101_production_segment_create.sql`。欄位 nullable/default 依 Oracle metadata；只有 `PSNO` 主鍵 unique index，沒有 FK 或其他 index。
- `TBLPRSPRODUCTIONSEGMENT` 由 PS101 擁有；PS104 只重用此表，不另建同義表。MES Oracle 連線設定仍只留在本機受保護設定，不寫入文件或 Git。

### 更新 2026-11-18：PRS PS102 製造層別設定

- 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護既有 `DatabaseConfigs.CS.Test.Mes` 連線設定直接唯讀查 MESTEST `TBL_FABPRSSTAGEBASIS` 的 `DBMS_METADATA.GET_DDL`、`ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`，另外取得兩個 index DDL。
- 表含 StageNo PK、Sequence UNIQUE；沒有 FK 或其他 index。`ISSUESTATE` nullable DEFAULT 0、`CREATEDATE` nullable DEFAULT SYSDATE、`DATASTAMP` nullable DEFAULT 0。
- Oracle source DDL：`database/reference/mestest_ps102_stage_basis_source_ddl.sql`；YMES PostgreSQL CREATE-only：`database/reference/mestest_ps102_stage_basis_create.sql`。未讀業務列、未執行 Oracle DDL/DML、未輸出或提交連線秘密。Oracle 設定只保留在本機受保護檔案。

### 更新 2026-11-18：PRD PD102 Parameter Setup Oracle 字典查詢

- 公司電腦使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，讀取本機受保護的既有 `DatabaseConfigs.CS.Test.Mes` Oracle profile，schema 為 MESTEST。Profile 內存 IP/帳號/密碼/SID；這些值不能放入 repo、SQL、Markdown 或 shell 輸出。
- 直接唯讀查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_CONS_COLUMNS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`、`ALL_TRIGGERS`，只讀 schema metadata，沒有查業務資料列，也沒有在 Oracle 執行 DDL/DML。
- 對 `TBLPRDOP`、`TBLPRDOPATTRIB`、`TBLPRDOPRULE`、`TBLPRDOPEQPRECIPE`、`TBLPRDOPRULEXML_CLOB`、`TBLPRDOPBUSINESSRULE`、`TBLPRDOPBUSINESSRULERELATION`、`TBLPRDOPAREA` 呼叫 `DBMS_METADATA.GET_DDL` 遇到 SocketException；字典查詢仍成功。故 `mestest_prd_parameter_setup_source_ddl.sql` 由 Oracle 字典還原邏輯欄位、NULL、PK 與索引，不含 tablespace/storage。
- PostgreSQL CREATE-only 對照是 `database/reference/mestest_prd_parameter_setup_create.sql`。先查 YMES live schema/migrations，只把實際缺少內容新增為 migration。來源 profile 留在本機受保護位置；此檔刻意不複製連線密碼或內網位址。


### 更新 2026-11-18：PRD PD102 Business Rule 表沿用查證

- Business Rule 使用的 `TBLPRDOPBUSINESSRULE`、`TBLPRDOPBUSINESSRULERELATION`、`TBLPRDOPRULEXML_CLOB` 已包含在上方 Parameter Setup 對 MESTEST 的唯讀 Oracle dictionary query；不重複連 Oracle，也不新增 SQL 檔或同義表。
- Oracle source DDL 與 PostgreSQL CREATE-only 參照仍為 `database/reference/mestest_prd_parameter_setup_source_ddl.sql`、`database/reference/mestest_prd_parameter_setup_create.sql`。欄位與 PK 取自受保護連線查出的 `ALL_TAB_COLUMNS`、constraints/index dictionary；`DBMS_METADATA.GET_DDL` 曾回 SocketException。未查業務列、未執行 Oracle DDL/DML，profile 內 IP/帳密/SID 未輸出或提交。
- 家用端實作前仍需比對 YMES PostgreSQL live schema/migrations，只補現況確實缺漏的 migration；CREATE-only 檔不可直接在環境執行。

### 更新 2026-11-18：PRD PD102 OPDescription Oracle 字典查詢

- 公司電腦以 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 讀取本機受保護的既有 Oracle profile，唯讀直連 MESTEST。直接取得 `DBMS_METADATA.GET_DDL('TABLE','TBLPRDOPDESCRIPTION','MESTEST')`，並查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_CONS_COLUMNS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`、`ALL_TRIGGERS`。
- 結構為 9 欄，PK `(PRODUCTNO,PRODUCTVERSION,OPNO)`；只有對應 unique PK index，沒有 FK、Trigger 或其他 index。Oracle source DDL 與 PostgreSQL CREATE-only 參照分別為 `database/reference/mestest_prd_op_description_source_ddl.sql`、`mestest_prd_op_description_create.sql`。
- 只查資料字典與 DDL，沒有讀業務資料列、沒有在 Oracle 執行 DDL/DML。連線 profile 的 IP/帳號/密碼/SID 未輸出或提交；家用端仍須先核對 YMES live schema/migrations，CREATE-only 參照不可直接部署。

### 更新 2026-11-18：PD102 RecipeGroup 指派 Oracle metadata

- 公司端以 Windows PowerShell 5.1、Oracle.ManagedDataAccess 與本機受保護 MESTEST profile 唯讀查 `TBLPRDRECIPE`、`TBLPRDRECIPEBASIS` 的 `DBMS_METADATA.GET_DDL`、欄位、約束、index、trigger dictionary。沒有讀 MES 業務列，沒有執行 Oracle DDL/DML。
- `TBLPRDRECIPE` 複合 PK `(PRODUCTNO,PRODUCTVERSION,RECIPEGROUP)`；`TBLPRDRECIPEBASIS` 複合 PK `(RECIPEGROUP,RECIPEVERSION)`。兩表只有 PK unique index，沒有 FK、trigger 或其他 index。DDL/CREATE-only 路徑見 `database/reference/mestest_prd_recipe_group_source_ddl.sql`、`mestest_prd_recipe_group_create.sql`。
- 連線 IP/帳號/密碼/SID 未輸出或提交。家用端先比對 YMES live schema/migrations；lookup basis 是其他 Recipe 主檔共用表，不要重複建立。

### 更新 2026-11-18：PD102 Product Accessory Oracle metadata

- 公司電腦以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機受保護 MESTEST profile 唯讀取得 `TBLPRDACCESSORY` 的 `DBMS_METADATA.GET_DDL` 與欄位、constraint、index、trigger dictionary。
- `TBLPRDACCESSORY` 六欄，複合 PK `(PRODUCTNO,PRODUCTVERSION,OPNO,ACCESSORYTYPE,ACCESSORYNO)`；`OPNO` default `'*'`；只有 PK unique index，無 FK、trigger 或其他 index。Oracle source DDL 與 PostgreSQL CREATE-only 參照見 `database/reference/mestest_prd_accessory_source_ddl.sql`、`mestest_prd_accessory_create.sql`。
- 只查資料字典/DDL，沒有讀業務資料、沒有執行 Oracle DDL/DML。連線 IP/帳號/密碼/SID 未輸出或提交。家用端需先比對 YMES live schema/migrations，確認缺表才建立 migration。

### 更新 2026-11-18：PD102 Product OP Area 沿用既有 Oracle metadata

- Resource 子功能重用先前已取得的 TBLPRDOPAREA、TBLOPAREA、TBLSMDAREABASIS 字典與 DDL；本次未重新連 Oracle、未查業務資料列、未執行 DDL/DML。
- TBLPRDOPAREA 的來源 DDL/PG CREATE 參照在 database/reference/mestest_prd_parameter_setup_source_ddl.sql、mestest_prd_parameter_setup_create.sql；TBLOPAREA 在 mestest_operation_and_system_source_ddl.sql、mestest_operation_and_system_create.sql；Area Basis 在 mestest_smd_area_basis_source_ddl.sql、mestest_smd_area_basis_create.sql。
- 本功能不新增 Oracle 表或 CREATE SQL。Oracle profile 的 IP、帳號、密碼、SID 仍只存本機受保護設定，不寫入規格或 Git。

### 更新 2026-11-18：PRD PD102 Product SubOP Oracle metadata

- 公司電腦使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，讀取本機受保護的既有 Oracle profile，唯讀直連 MESTEST；取得 `TBLPRDOPSUBOP` 的 `DBMS_METADATA.GET_DDL` 與欄位、constraints、indexes dictionary。
- 表 PK 為 `(PRODUCTNO, PRODUCTVERSION, OPNO, SUBOPSEQUENCE)`；6 個欄位 NOT NULL；只有 PK unique index，沒有 FK、trigger 或其他 index。Oracle source DDL 與 PostgreSQL CREATE-only 參照分別在 `database/reference/mestest_prd_subop_source_ddl.sql`、`mestest_prd_subop_create.sql`。
- 僅讀結構 metadata，未讀 MES 業務資料列、未在 Oracle 執行 DDL/DML；Oracle IP、帳號、密碼、SID 未輸出或提交。家用端必須先核對 YMES live schema/migrations，不能直接部署 CREATE-only 參照。

### 更新 2026-11-18：PRD PD102 Product Program Oracle metadata

- 公司電腦使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，讀取本機受保護既有 Oracle profile，唯讀直連 MESTEST；取得 `TBLPRDPROGRAMBASIS`、`TBLPRDPRODUCTPROGRAMS` 的 `DBMS_METADATA.GET_DDL` 與欄位、constraint、index、trigger dictionary。
- Program Basis PK 為 `PROGRAMNO`；Product assignment PK 為 `(PRODUCTNO, PRODUCTVERSION, PROGRAMNO)`。各表只有 PK unique index，沒有 FK、trigger 或其他 index。Oracle source DDL 與 PostgreSQL CREATE-only 參照分別為 `database/reference/mestest_prd_program_source_ddl.sql`、`mestest_prd_program_create.sql`。
- 僅讀結構 metadata，未查 MES 業務資料列、未在 Oracle 執行 DDL/DML；Oracle IP、帳號、密碼、SID 未輸出或提交。家用端先核對 live schema/migrations，尤其 Program Basis 已出現在 first-phase bootstrap，不可重複建立。

### 更新 2026-11-18：PRD PD102 Default APS Product Oracle metadata

- 公司端使用 Windows PowerShell 5.1 + `STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，由本機受保護設定的 `DatabaseConfigs.CS.Test.Mes.ConnectionString` 直連 MESTEST；`DBMS_METADATA.GET_DDL` 回 ORA-03135，改以 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_CONS_COLUMNS`、`ALL_INDEXES` 唯讀重建 `TBLPRDPRSOPAPSSETUP`、`TBLPRDPRSOPAPSSETUPDETAIL` 的邏輯 DDL。
- 兩表只有 PK unique index，無 FK、trigger、額外 index；完整欄位與 DDL 來源見 `database/reference/mestest_prd_default_aps_source_ddl.sql`，PostgreSQL CREATE-only 參照見 `mestest_prd_default_aps_create.sql`。流程端 `TBLPRSOPAPSBASE/DETAIL` 沿用 PS104 已查來源 DDL。
- 未查 MES 業務資料列，也未執行 Oracle DDL/DML。IP、帳號、密碼、SID 不寫入 Git；桌電若沒有本機受保護連線 profile，需透過安全方式重新提供，不可改用 DBeaver 螢幕抄 DDL。


## 家用端持續建置紀錄（2026-11-18）

- QC503 核對既有 migration0027 Driver 欄位、PK/default/nullable，無須另建表。正式 UI 的測試 Driver A/B 及 QC501 引用類別均已刪除，精確 SQL 計數為 0。
- PS102 live audit 確認缺表；備份 /opt/ymes/backups/ymes_before_0028_ps102_20261118.dump 通過 pg_restore --list 後，套用 migration0028，保留原 PK 與 Sequence 全表唯一、nullable/default，授予 ymes_app 表級 CRUD。未新增來源以外 FK/index 或搬移業務資料。正式 UI 測試 Stage A/B 已清空，grant 查核為 true。

### 更新 2026-11-18：PRD PD102 RunTime Oracle metadata

- 公司桌機以 Windows PowerShell 5.1 + ODP.NET 經本機 DPAPI profile 驗證 MESTEST 登入。唯讀核對 `TBLPRDRUNTIMESETUP` 及六張共用 lookup 表的欄位、約束及索引。`GET_DDL` 回 `ORA-03135`，RunTime DDL 依資料字典重建。
- `TBLPRDRUNTIMESETUP` 有 20 欄、10 個具名 `NOT NULL` 條件，無 PK、FK、unique、索引或 trigger。DDL、欄位來源及缺口見 [產品標準工時](modules/PRD/產品標準工時.md)。查詢限 metadata。

### 更新 2026-11-18：PRD PD102 QC Item Oracle metadata

- Windows PowerShell 5.1 + ODP.NET 唯讀查 `TBLPRDQCITEM`、OP／QC 共用目錄及 BindLog 字典。新查來源有 13 欄，包含舊參照未列的 `XX_FREQ NVARCHAR2(300)`。`GET_DDL` 回 `ORA-03135`，取字典重建邏輯 DDL。詳見 [產品品管項目](modules/PRD/產品品管項目設定.md)。

### 更新 2026-11-18：PRD PD102 Packing Set Oracle metadata

- Windows PowerShell 5.1 + ODP.NET 唯讀核對七張 Packing Set 設定表，Map 的 `GET_DDL` 回 `ORA-03135`。依字典重建六個 PK 及一個獨立唯一索引，未見 FK、額外索引或 trigger。詳見 [產品包裝設定](modules/PRD/產品包裝設定.md)。

### 更新 2026-11-18：PRD PD102 EQPCapItem Oracle metadata

- Windows PowerShell 5.1 + ODP.NET 唯讀查 `TBLPRDOPCAPITEM` 和 `TBLEMSEQPCAPBASIS`。主表 `GET_DDL` 回 `ORA-03135`，兩表結構依字典重建。各表只有 PK 唯一索引。詳見 [設備能力項目規格](modules/PRD/產品設備能力項目.md)。

### 更新 2026-11-18：PRD PD102 eSOP Oracle metadata

- Windows PowerShell 5.1 + ODP.NET 唯讀查 `TBLPRDESOPBASIS` 與 SubOP lookup。`GET_DDL` 回 `ORA-03135`，主表 10 欄、五欄 PK，僅有 PK 唯一索引。[eSOP 規格](modules/PRD/產品電子作業指導書.md)


### 家用端2026-11-19：QC101/QC102/QC401/QC402/PS101

- 比對來源reference及live缺表後，已套用forward migrations0029–0033，明確授予ymes_app CRUD（PS101另SYS序號SELECT）；來源唯一鍵/nullable/default保留，無新增FK或額外index。
- 備份 `/opt/ymes/backups/ymes_before_0029_0030_20261118.dump` 及 `ymes_before_0031_0033_20261118.dump` 已由pg_restore --list驗證；正式API/Web與精確測試鍵清空SQL核對完成。當時下一批QC103/QC107/QC108六表於2026-11-19 PPK SSH只讀audit全部缺少；後續已套用0034–0037，最新狀態以上方0034–0041 checkpoint為準。

### 更新 2026-11-18：PRD PD102 EquipmentSpec Oracle metadata

- Windows PowerShell 5.1 + ODP.NET 唯讀查 `TBLPRDEQUIPMENTSPEC` 與設備參數目錄。主表 `GET_DDL` 回 `ORA-03135`，依字典重建 10 欄、四欄 PK，四個數值欄均為 `NUMBER(12,6)`。[EquipmentSpec 規格](modules/PRD/產品設備參數規格.md)


### 更新 2026-11-19：WIP WP102 生產批開立_批次

- 公司端以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護 profile 讀取 DatabaseConfigs.CS.Test.Mes.ConnectionString，唯讀直連 MESTEST，取得 TBLWIPLOTPROPERTY_TEMP、TBLWIPLOTPROPERTY 的 DBMS_METADATA.GET_DDL，並查 ALL_CONSTRAINTS、ALL_INDEXES、ALL_TRIGGERS。未查業務列、未執行 Oracle DDL/DML，未輸出連線秘密。
- TBLWIPLOTPROPERTY_TEMP 以 (LOTNO, PROPERTYNO) 為 PK，只有 PK unique index，無 FK、trigger、其他 index。欄位為 LOTNO NVARCHAR2(50)、PROPERTYNO NVARCHAR2(20)、PROPERTYVALUE NVARCHAR2(255)、LOTSERIAL NVARCHAR2(55)；前兩欄 NOT NULL。
- TBLWIPLOTPROPERTY 亦以 (LOTNO, PROPERTYNO) 為 PK，無 FK/trigger/額外 index；其 Oracle DDL 已由 WP101 保存，WP102 不重複建立。
- Oracle source DDL：database/reference/mestest_wip_wp102_source_ddl.sql；PostgreSQL CREATE-only 僅含 TEMP：database/reference/mestest_wip_wp102_create.sql。家用端先核對 live schema/migrations，缺表才新增 migration。

### 更新 2026-11-19：WIP WP201 生產批執行

- 依 FunctionNo EXECUTE LOT 的 THEIL Form、標準 Service/Core、THEIL 分支追查執行／TriggerOP／TransferLot 依賴；Windows PowerShell 5.1 + ODP.NET 使用本機受保護 Oracle 設定唯讀取得 39 張 MESTEST 表 DDL 與 ALL_TAB_COLUMNS 欄位 metadata。欄位數逐表與 PostgreSQL CREATE-only 參考吻合。
- TBLWIPECNLOTBASIS、VIEW_TBLWIPPACK_LOT 在 MESTEST/PUBLIC 的 ALL_OBJECTS/ALL_SYNONYMS 均不存在；不生成猜測 DDL。完整來源與限制見 database/reference/mestest_wip_wp201_*.sql 及 docs/modules/WIP/生產批執行.md。
- 只查資料字典與 DDL，未讀業務列、未執行 Oracle DDL/DML、未輸出或提交連線秘密。未連 YMES PostgreSQL。

### 更新 2026-11-19：WIP WP202 生產批執行_元件

- WP202 的 Component JOIN 查詢使用 `TBLWIPLOTSTATE`、`TBLWIPCOMPONENTSTATE`、`TBLWIPLOTBASIS`；三表 Oracle DDL／欄位／索引與 PostgreSQL CREATE-only 已由 WP101 唯讀查證並保存於 `database/reference/mestest_wip_wp101_source_ddl.sql`、`mestest_wip_wp101_create.sql`。
- 本次對照 WinForms／Service／Core 後確認沒有 WP202 專屬表，故不重複直連或產出 CREATE SQL。未讀業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，連線秘密未輸出或提交。API/schema handoff 見 `docs/modules/WIP/生產批執行_元件.md` 與 `todolist_homepc.md`。

### 更新 2026-11-19：WIP WP204 生產批執行_設備

- 使用既有受保護 Oracle profile，以 Windows PowerShell 5.1 + STD/MES_S_DLL/Oracle.ManagedDataAccess.dll 直連 MESTEST，唯讀取得 TBLEQPFAVORITE、TBLWIPLOTGPEQUIPMENT、TBLPRDSTAGESTEPSET、TBLPRDSTAGESTEPSETDETAIL 的 DBMS_METADATA.GET_DDL 與該批表的索引 DDL。
- 僅查 metadata／DDL，未讀業務資料列、未執行 Oracle DDL/DML，未輸出連線字串或憑證。來源與 CREATE-only 參考為 database/reference/mestest_wip_wp204_source_ddl.sql、mestest_wip_wp204_create.sql；家用端須先核 PostgreSQL live schema／migrations。

### 更新 2026-11-20：WIP WP203 過帳設備設定

- 依 `frmEquipmentFavorite`/`frmEquipmentFavoriteDef`、`wsEQP.LoadEQPFavorite*`、`AddEQPFavorite`/`DelEQPFavorite` 與 `clsEQPBasis` 查證，本功能只讀寫 `TBLEQPFAVORITE`，設備候選沿用已查證 Equipment Type/Basis 表。沒有新 Oracle table，未另行連 Oracle 或重複產生 CREATE SQL。
- `TBLEQPFAVORITE` Oracle DDL、metadata 與 PostgreSQL CREATE-only 已由 WP204 於 2026-11-19 查得，保存在 `database/reference/mestest_wip_wp204_source_ddl.sql`、`mestest_wip_wp204_create.sql`。來源沒有 PK/index/FK/trigger；不得建立猜測唯一約束。公司端未連 YMES PostgreSQL，家用端需先核 live schema/migration。
- WinForms HostId 取自客戶端 ComputerName。Web API 必須以可信登入 session/伺服器端 workstation mapping 解析 HostId，不得信任瀏覽器 query/body；完整交易與 DTO 約束見 `docs/modules/WIP/過帳設備設定.md`。

### 更新 2026-11-19：WIP WP605 成品庫帳務維護

- 公司端以 Windows PowerShell 5.1 + `STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，使用本機受保護的 `DatabaseConfigs.CS.Test.Mes.ConnectionString` 直連 MESTEST，只讀取得 `TBLINVFGDINVENTORYCOMPONENT`、`TBLINVFGDINBASIS`、`TBLINVFGDINDETAIL`、`TBLINVFGDINCOMPONENT`、`TBLINVTRANSACTIONSTATE`、`TBLINVTRANSACTIONLOG` 的 DBMS_METADATA DDL、ALL_INDEXES、ALL_CONSTRAINTS、ALL_TRIGGERS。
- 六張表均只有各自 PK unique index；沒有 FK、額外 index 或 trigger。Oracle 查無 `TBLINVFGDINVENTORYBIN`；WinForms Bin 明細使用 `TBLWIPGOODBINSTATE` 加 `TBLSYSBIN.BINORDER` 動態建欄。
- Oracle source DDL 與 PostgreSQL CREATE-only 參考為 `database/reference/mestest_wip_wp605_source_ddl.sql`、`mestest_wip_wp605_create.sql`。僅查資料字典與 DDL，未查 MES 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，也未輸出或提交 Oracle 憑證。
- FGD In Source=30 的服務先建立 TransactionState 並把 Basis 設為 1，同步執行 ExeFGDIn；成功設為 2 並搬移至 TransactionLog，失敗設為 3。此流程依 WinForms／Service／Core 原始碼查證，不由 Oracle metadata 推測。完整來源與 API 限制見 [WP605 規格](modules/WIP/成品庫帳務維護.md)。

### 更新 2026-11-19：WIP WP603 在製品庫帳務維護

- 公司端以 Windows PowerShell 5.1 + `STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，從本機受保護 profile 直連 MESTEST，只讀取得 WP603 九張功能表的 DDL、索引、constraints 與 triggers；未查業務資料列、未執行 Oracle DDL/DML，也未連 YMES PostgreSQL。
- 九表為 `TBLINVWIPINVENTORY_COMPONENT`、`TBLINVWIP_COMPONENTSCRAP`、`TBLINVWIP_FAILBIN`、`TBLINVWIP_INCOMING`、`TBLWIPCONT_ERROR`、`TBLINVSCRINBASIS`、`TBLINVSCRINDETAIL`、`TBLINVSCRINCOMPONENT`、`TBLINVSCRINFAILBIN`。來源欄位、PK 及五個額外索引見 `database/reference/mestest_wip_wp603_source_ddl.sql`；空表 PostgreSQL CREATE-only 參考見 `database/reference/mestest_wip_wp603_create.sql`。
- 六張表只有 PK 索引；`TBLWIPCONT_ERROR` 無 PK、另有兩個非唯一索引；Component WIP Inventory 有獨立 unique index；Component Scrap 與 Fail Bin 各有 BaseLotNo 非唯一索引。九表無 FK／trigger。獨立索引 `PK_TBLWIPINV_COMPONENT` 的 GET_DDL 回 ORA-31603，以 ALL_INDEXES／ALL_IND_COLUMNS 重建欄位序。
- WP603 共用 Form、Designer、Service/Core 有讀取；THEIL 專用 Form 原始碼缺於目前 checkout，故客製差異未宣稱已核實。CREATE-only 不是 migration；家用端需先核對 live schema，沿用 WP101／WP201 共用 Lot/WIP 表。

### 更新 2026-11-19：WIP WP604 半成品庫帳務維護

- 公司端以 Windows PowerShell 5.1 + `STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，從本機受保護設定直連 MESTEST，只讀取得 `TBLINVSEMIINBASIS`、`TBLINVSEMIINDETAIL`、`TBLINVSEMIINCOMPONENT`、`TBLINVSEMIINVENTORYCOMPONENT` 的 DBMS_METADATA DDL 與 ALL_INDEXES／ALL_CONSTRAINTS／ALL_TRIGGERS metadata。
- 四表均只有各自 PK unique index，沒有 FK、額外 index 或 trigger。`TBLINVSEMIINVENTORYCOMPONENT` 未包含於既有 WP201 additional reference，本次補查；`TBLINVSEMIINVENTORY` 與 `TBLINVTRANSACTIONSTATE/LOG` 沿用既有 WP201／WP605 reference，不重複建立。
- Oracle source DDL、PostgreSQL CREATE-only 參考為 `database/reference/mestest_wip_wp604_source_ddl.sql`、`mestest_wip_wp604_create.sql`。CREATE-only 不是 migration；家用端須先核對 YMES live schema 與 migrations。
- 僅查 metadata／DDL，未讀 MES 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，未輸出或提交連線秘密。Basis Source `0=手動外購、1=From WIPInventory_SEMI` 與交易引擎 Source `20=SEMI In` 由 Core／Service 原始碼確認，不是從 DDL 推斷。

### 更新 2026-11-19：WIP WP601 包裝作業 Oracle metadata

- 公司端以 Windows PowerShell 5.1 + `STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，讀取本機受保護 `DatabaseConfigs.CS.Test.Mes.ConnectionString` 後唯讀直連 MESTEST，取得 WP601 19 張功能表的 DBMS_METADATA DDL 與 ALL_TAB_COLUMNS／ALL_CONSTRAINTS／ALL_INDEXES／ALL_TRIGGERS metadata。19 張 CREATE 欄位數均與 MESTEST dictionary 相符；未讀業務資料列、未執行 Oracle DDL/DML。
- `TBLWIPMOLINEPACKL` 通用前綴不存在於 MESTEST ALL_OBJECTS／ALL_SYNONYMS；實體為 L1–L6 與各層 Detail。`TBLWIPMOLINEPACKRELATION` 只有兩個非唯一索引、無 PK；`TBLINVPACKMERGELOG` 無 PK／索引。來源 DDL、CREATE-only 與 metadata 分別在 `database/reference/mestest_wip_wp601_source_ddl.sql`、`mestest_wip_wp601_create.sql`、`mestest_wip_wp601_metadata.txt` 及 supplemental metadata。
- CREATE-only 只供家用端比對 YMES live schema/migrations，不能整批執行；沿用已共用的 WIP／MO／Product／Packing Rule/Label Rule 表。Oracle IP、帳號、密碼及 SID 未輸出或提交；公司端未連 YMES PostgreSQL。

### 更新 2026-11-19：WIP WP629 在製品庫包裝作業來源表重用

- WP629 原始碼使用 `TBLWIPLOTSTATE`、WP601 已核對的包裝層級／Detail／Relation／PackState／PackLog，以及 `TBLINVWIPINVENTORY_SEMI`。本功能沒有新增專屬 Oracle 表，因此本輪沒有重複查 DDL，也沒有另產一份重複 CREATE-only。
- `TBLINVWIPINVENTORY_SEMI` 的 Oracle source DDL 與 CREATE-only 已由 WP201 來源依賴查證保存於 `database/reference/mestest_wip_wp201_dependency_source_ddl.sql` 及 `mestest_wip_wp201_create.sql`；包裝表保存於 WP601 reference。WP629 規格記載 Status=11、InventoryNo 與 `InlinePackingFlag=1` 行為。
- 本次只重用既有 Oracle metadata／DDL 與 WinForms、Service、Core 原始碼；未重查業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，未輸出或提交連線秘密。家用端仍須核對 live PostgreSQL schema/migrations，不得因 WP629 而建立重複資料表。

### 更新 2026-11-20：WIP WP301 設備上料

- 公司端使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 及本機受保護 Oracle profile 直連 MESTEST，唯讀取得四張原先未有 reference 的表 DDL 與 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_CONS_COLUMNS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`、`ALL_TRIGGERS` metadata：`TBLWIPEQPMATERIALSTATE`、`TBLWIPEQPMTLSTATE_COMP`、`TBL_BINKLESSMAPSTATE`、`TBL_BSUBSTRATEMAPSTATE`。
- 四表皆只有複合 PK unique index，沒有 FK、額外 index 或 trigger。欄位、Oracle source DDL 與 metadata 分別見 `database/reference/mestest_wip_wp301_source_ddl.sql`、`mestest_wip_wp301_metadata.txt`；家用端 PostgreSQL CREATE-only 見 `database/reference/mestest_wip_wp301_create.sql`。2026-11-29 修正直接相依清冊為 18 張（四張 WP301 專用表加 14 張共用表，包含 `TBLEQPEQUIPMENTBASIS`）；其中 `TBLINVWIPINVENTORY_RAWLOG` 在 YMES 不存在且 repo 無可信 MESTEST DDL／metadata，其餘結構沿用既有 references 或由 migration 0130 建立，詳本檔最新 WP301 段落。
- 僅查結構 metadata／DDL，未讀 MES 業務資料列、未在 Oracle 執行 DDL/DML、未連 YMES PostgreSQL，未輸出或提交連線秘密。CREATE-only 不代表 migration；家用端須先比較 YMES PostgreSQL live schema／migration history，再只為缺表新增 forward migration。

### 更新 2026-11-20：WIP WP302 載具現況管理

- 公司端使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護 Oracle profile 直連 MESTEST，只讀取得 `TBLWIPCARRIERSTATEDETAIL`、`TBLWIPCARRIERSTATEDETAILLOG`、`TBLINVSTOCKERSTATE` 的 DBMS_METADATA DDL、欄位／constraint／index／trigger metadata。未查業務資料列，未執行 Oracle DDL/DML，未連 YMES PostgreSQL。
- Detail 有 11 欄、7 個 NOT NULL constraint、1 個 ComponentNo 非唯一 index，沒有 PK/FK/Trigger；DetailLog 有 18 欄、9 個 NOT NULL constraint，沒有 PK/index/FK/Trigger；StockerState 有 8 欄、三欄複合 PK unique index，沒有 FK/Trigger。Oracle source DDL、metadata 與 PostgreSQL CREATE-only 見 `database/reference/mestest_wip_wp302_*`。既有 CarrierState／CarrierType／Lot/Component references 重用，不重複 CREATE。
- 受保護 profile／PowerShell 只在公司本機使用；Oracle IP、帳號、密碼、SID 未輸出或提交。CREATE-only 不是 migration；家用端需先查 YMES PostgreSQL live schema／migration history，僅為實際缺少的物件新增 forward migration。

### 更新 2026-11-20：WIP WP308 載具管理_元件

- WP308 依 frmCarrierManagement、CarrierIn/CarrierChange、wsEQP/wsWIP/wsINV 與 clsLot 使用載具、載具狀態／明細／歷程、Lot／Component、Stocker 現況；所有資料表均已有 Carrier Basis/Type、WP302 或 WP101 Oracle source DDL、metadata 與 CREATE-only reference。
- 本功能沒有新增 Oracle 專屬資料表，故沒有重複產生 source DDL 或 CREATE-only。公司端未重查業務資料列、未執行 Oracle DDL/DML，未連 YMES PostgreSQL。家用端先對照 live schema/migration history，僅為確實缺失表新增 migration；正式放入、卸載、更換都應是登入保護的 POST command，並在交易內重驗 Carrier/Lot/Component/Stocker 與容量。

### 更新 2026-11-20：WIP WP303 設備耗品現況

- 公司端以 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 及本機受保護 Oracle profile 直連 MESTEST，只讀取得 `TBLWIPEQPCONSUMESTATUS`、`TBLWIPEQPCONSUMELOG` 的 DBMS_METADATA DDL 與 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`／`ALL_CONS_COLUMNS`、`ALL_INDEXES`／`ALL_IND_COLUMNS`、`ALL_TRIGGERS` metadata。未查業務資料列，未執行 Oracle DDL/DML。
- Status 有 9 欄、5 個 NOT NULL 欄位約束及 EquipmentNo/ConsumeNo 複合 PK；Log 有 7 欄、3 個 NOT NULL 欄位約束及 EquipmentNo/ConsumeNo/ConsumeSeq 複合 PK。兩表均無 FK、額外索引或 trigger。Oracle source DDL、metadata、PostgreSQL CREATE-only 位於 `database/reference/mestest_wip_wp303_*`。
- `TBLEQPCONSUMEBASIS` 已由設備類別資料查證並收錄於既有 `database/reference/mestest_equipment_type_*`；`TBLEQPEQUIPMENTBASIS` 沿用設備主檔 reference，不重複產生 CREATE-only。
- 僅讀結構 metadata／DDL，未輸出或提交受保護 profile、連線字串或秘密，未連 YMES PostgreSQL。CREATE-only 不是 migration；家用端需先比對 live schema／migration history，只為實際缺少的表新增 forward migration。

### 更新 2026-11-20：WIP WP304 設備耗品歷程

- WP304 僅以設備、耗品及建立時間讀取 `TBLWIPEQPCONSUMELOG`；此表已由 WP303 直連 MESTEST Oracle dictionary 取得 DDL／metadata，source、metadata 與 PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wp303_*`。
- 本功能沒有新表，不重複 query Oracle metadata 或產生 CREATE-only；設備及耗品 lookup 沿用既有 WP303／設備主檔 references。本頁未查 Oracle 業務資料列、未執行 Oracle DDL/DML，亦未連 YMES PostgreSQL。
- WinForms 允許不帶條件查整張歷程；家用端 API 必須登入保護、參數化及分頁，限制單次回傳量，並核對使用者可查詢範圍。

### 更新 2026-11-20：WIP WP305 設備線上點檢

- 公司端使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護 Oracle profile 直連 MESTEST，只讀取得六張表的 DBMS_METADATA DDL、ALL_TAB_COLUMNS、ALL_CONSTRAINTS/ALL_CONS_COLUMNS、ALL_INDEXES/ALL_IND_COLUMNS 及 ALL_TRIGGERS：`TBLWIPEQPQCLISTLOG`、`TBLWIPEQPQCLISTDETAIL`、`TBLWIPEQPQCTASK`、`TBLEMSEQUIPMENTSTATELOG`、`TBLWIPCONT_EQUIPMENT`、`TBLWIPLOTLOGINSTATE`。
- 六表均無外鍵或 trigger。前三表各只有 PK index；設備狀態 Log 有兩個 non-unique index；`TBLWIPCONT_EQUIPMENT` 無 PK/unique index且有兩個 non-unique index；LotLoginState 有一個額外 non-unique index。詳細欄位、constraint、index 及原始查詢輸出見 `database/reference/mestest_wip_wp305_metadata.txt`、`mestest_wip_wp305_source_ddl.sql`、`mestest_wip_wp305_source_indexes.sql`。
- PostgreSQL 空表與索引參考為 `database/reference/mestest_wip_wp305_create.sql`，包括三張 WP305 Log/Task 表與三張目前 YMES reference 未涵蓋的設備失敗／下機副作用表。設備狀態 Basis 沿用既有 equipment-state reference，`TBLWIPTEMP_EQUIPMENT` 沿用 WP201 reference。
- 原始 DDL、metadata、index 查詢均只讀結構資料，未讀 MES 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，未輸出或提交受保護連線秘密。CREATE-only 不是 migration；家用端須先查 live schema／migration history，尤其不可為 `TBLWIPCONT_EQUIPMENT` 自行發明 PK。

### 更新 2026-11-20：WIP WP307 設備狀態監控_區域

- 公司端使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護 Oracle profile 直連 MESTEST，只讀取得 `TBLSMDAREARELATION`、`TBLWIPAREAOPERATORSTATE`、`TBLWIPAREAOPERATORLOG` 的 DBMS_METADATA DDL 與欄位、constraint、index、trigger metadata。未查業務資料列，未執行 Oracle DDL/DML。
- `TBLSMDAREARELATION` 已有共用的 Oracle source／PostgreSQL CREATE reference `mestest_equipment_group_smd_*`，WP307 不重複產生 table CREATE。新查兩張 WIP 表：OperatorState 以 UserNo 為 PK，OperatorLog 沒有 PK／index/FK/trigger；PostgreSQL CREATE-only 只新增兩張表，不杜撰 Log key。完整 source DDL、索引、metadata、CREATE-only 位於 `database/reference/mestest_wip_wp307_*`。
- Oracle profile 僅在公司本機讀取，IP、帳號、密碼、SID 及連線字串未輸出或提交。CREATE-only 不是 migration；家用端先核對 YMES live schema/migration history，只為確實缺少的資料表建立 migration。

### 更新 2026-11-27：家用端 WP307 唯讀 schema／API

- 0098 forward migration SHA-256 `D6E8AC2BEDF8AA6D1D13C5D08A326A50A19376F5252C17C762DCD79C28B3EECC` 建立四張缺少的 MESTEST source 空表：`TBLSMDAREASHIFT`、`TBLSMDAREAOPERATOR`、`TBLWIPAREAOPERATORSTATE`、`TBLWIPAREAOPERATORLOG`，並授 `ymes_app` SELECT；另補 `TBLUSRSHIFTBASIS` SELECT。套用前備份 `/opt/ymes/backups/ymes-before-wp307-0098-20261127.dump`，853,659 bytes、SHA-256 `53ed499165c0f555b1b73b53fa914c5f80e5fc088975c351c047eab2eb7eaba7`，`pg_restore --list` 有 2,354 entries。
- 0099 forward migration SHA-256 `EB187C5783F36095AD1F0BE58DFD5313A02FB3D8FC840EC4E978D64EA2BF9B2F` 加兩個 YMES 專用非唯一 query index，不新增 source PK／unique。套用前備份 `/opt/ymes/backups/ymes-before-wp307-0099-20261127.dump`，860,609 bytes、SHA-256 `89fb3d04677b24c8c6b0225fe69ff90a137997acbe1f1c9f334a5a991b76691a`，`pg_restore --list` 有 2,374 entries。
- Live catalog 回讀：四張新表分別為 AreaShift 11 欄／來源複合 PK、AreaOperator 9 欄／來源複合 PK、OperatorState 6 欄／UserNo PK、OperatorLog 9 欄／無 PK；新表資料列皆為 0，`ymes_app` 僅 SELECT，無 INSERT／UPDATE／DELETE。未建立人員或登入假資料。
- API source 提供登入保護唯讀 eligible、filter-options、current、history；查詢使用參數化 SQL、RepeatableRead／READ ONLY，current/history 有穩定排序與最多 100 筆分頁。Current 日期仍用來源嚴格界值；History 起含迄不含是暫定 API contract，待公司端核對原始 Core 比較式。`EXPLAIN` 僅在 READ ONLY session 執行，沒有 `ANALYZE` 或讀取業務資料列。
- 0098／0099 的 rollback SQL 僅供版本化變更紀錄，尚未執行。正式 Web/API 未部署；遠端 root filesystem 滿載且可用空間不足，不清除其他專案、映像、快取或備份。Login／Logout POST、WP307／IMESTECH server-side function gate 與 DML grants 均未建立。

### 更新 2026-11-27：家用端 WP306 設備點檢歷程 schema／API

- 2026-11-27 透過 PPK／SSH 以 PostgreSQL catalog 唯讀確認 `TBLWIPEQPQCLISTLOG`、`TBLWIPEQPQCLISTDETAIL` 在所有 schema 均缺少；正式 `YMES.TBLEQPEQUIPMENTBASIS` 存在且 `ymes_app` 有 SELECT。未查任何 MES 點檢業務列。
- 套用 migration 0100 前備份 `/opt/ymes/backups/ymes-before-wp306-0100-20261127.dump`，862,048 bytes、SHA-256 `f52979693f10b87b02e6ea5b88ab5ddf935b6286dafcc885fd7f45386f4c0b6c`，`pg_restore --list` 有 2,378 entries。
- `database/migrations/0100_wip_wp306_inspection_history.sql` 依 WP305 核實的 MESTEST references 建立 Header 19 欄／`QCListSerial` PK、Detail 20 欄／`(QCListSerial, QCItem)` PK；兩表 `ymes_app` 僅 SELECT，沒有 INSERT／UPDATE／DELETE，表列均 0。來源只有 PK；另建兩個 YMES-only 非唯一查詢索引支援 EquipmentNo／CreateDate 篩選，沒有新增 source key。rollback SQL 遇到任一表非空即拒絕刪除。
- 以 `ymes_app` 的 `EXPLAIN` 確認 EquipmentNo 查詢走 `ix_wp306_qc_log_equipment_serial`、日期範圍查詢走 `ix_wp306_qc_log_created_serial`、Detail 走來源複合 PK；沒有 `ANALYZE` 或業務列查詢。正式 API 未部署，故尚無正式站端對點檢列的正向瀏覽器驗收。
- API 查詢條件為精確 EquipmentNo 或完整 StartDate／EndDate 組合，日期端點含界並轉台北時間；每頁最多 100、Header 按 QCListSerial 穩定排序，Detail 一次回傳選取 Header 的完整 Detail。FunctionKey／廠區授權未完成，登入保護不等於細粒度授權；WP305 編輯寫入流程尚未就緒，無 DML grant。

### 更新 2026-11-27：WIP WP305 設備線上點檢依賴表與 API

- 透過 PPK／SSH 以 PostgreSQL catalog 核對 YMES live schema；`TBLWIPEQPQCTASK`、`TBLEQPQCLISTSETUP`、`TBLWIPTEMP_EQUIPMENT` 缺少，其餘 WP305/QC/Equipment source tables 已存在。沒有查 MES 業務資料列。
- 套用 migration 0105 前完整備份 `/opt/ymes/backups/ymes-before-wp305-0105-20261128.dump`，876,734 bytes、SHA-256 `2b3b3930d359bb56069c72e3e54878d6f82f451a6db7b2923f4554c1f8b34343`；`pg_restore --list` 驗證 2,417 entries。主機 root filesystem 當時約 1.6 GiB 可用空間。
- `0105_wip_wp305_online_qc_dependencies.sql` SHA-256 `F61129ECC94D68CC306D1B388F4DA860F230A055D51151FA2807805DEA0ED217`，依 MESTEST source DDL 建立三張空表與來源 PK；migration 已提交。catalog 核對欄位／PK 正確，三表均 0 rows；`ymes_app` 對三表及 QCL Basis/Detail 僅有 SELECT，沒有 INSERT／UPDATE／DELETE。沒有建立 WP305 下機副作用表或其 DML 權限。
- 對 Log Header／Detail／Task 以 catalog 核對生產欄位及型別，與 WP305 Oracle reference 相符。套用前 `ymes_app` 對 WP305 Log/Detail/Task/Setup/Temp Equipment 為 SELECT-only，沒有既有 DML grants。
- `0106_wip_wp305_online_qc_write.sql` SHA-256 `37219E6C4D13F94807A302233E423BECE3202F91418E58729A2C7FA6DA7DB054`；套用前完整備份 `/opt/ymes/backups/ymes-before-wp305-0106-20261127.dump`，882,788 bytes、SHA-256 `9b80e3d05f372a13f37dd187c95fe1341f25251629eb5daab41699702ee420d8`，`pg_restore --list` 成功。0106 已套用；catalog 回讀確認 Log／Detail 僅 INSERT、Task 僅 `status`／`qcserialno` 欄位 UPDATE，冪等表僅 SELECT／INSERT，沒有 UPDATE／DELETE；冪等 ledger 為空。
- 0107 套用前完整備份 `/opt/ymes/backups/ymes-before-wp305-0107-20261128.dump`，884,831 bytes、SHA-256 `4c1c36c9a870d5d130a5d0f728a16cc2a6ab5cc3e1a4388e38b3585ad9c9aaee`，`pg_restore --list` 驗證 2,441 entries。`0107_wip_wp305_candidate_indexes.sql` SHA-256 `0DA7B6A43021F636EA1D8AF43E986F25901D139ECC10F2CBEE7B2C62FA8105C5`；已套用並從 catalog 回讀 wait/recheck 兩個部分索引定義。`TBLWIPEQPQCTASK` 套用前估計 0 rows、總大小 16 KiB；沒有讀取或修改業務列。Rollback 僅刪除此兩個 YMES-only index。
- `.NET 9` API 的 Release build 成功（0 warning／0 error），已部署 `a2` 至 `/YMES/API/`。正式 image `ymes-api:current` 為 `sha256:0be7a2d2fc54b22eee470143f575e9b82629b8df261df4af56476fa7cefca6dd`；回復 tag `ymes-api:before-wp305-online-qc-20261127-a2` 保留 `sha256:a3b73066160c5cf0bfb73c6e9a2fb68d52a906a689dfec3a4aca182b292e6ef7`。Readiness 200、匿名 lookup 401。只更新 `ymes-api`；`ymes-web` 與 `ymes-master-web` image IDs 未變。部署後根分割區剩約 1.5 GiB、使用率 98%，沒有清除其他映像或容器。
- app-browser 以既有 Demo 登入驗證 equipment type／equipment 回 `[]`；候檢與補驗用不存在設備回 404，無效 mode、頁碼及 page size 回 400；缺少 Check-in Lot／LogGroup context 回 400。正式點檢頁呈唯讀預覽，Close 可返回主選單。由於正式來源表沒有可用設備／點檢任務，沒有建立正式假資料，也未用空白 payload 嘗試任何正式 POST。原生 `clsLot.SHR_COEquipment`／設備狀態與人員簽退交易仍待公司端 source，故 Check-in POST 與 NG+有效 `UnValidAction` 仍於寫入前拒絕。
- 完整 `clsLot.SHR_COEquipment` 原生來源、Equipment state change call chain 及 transaction boundary 仍由公司端補給；在取得前不實作 Check-in、NG 設備下機／狀態／人員簽退交易。

### 更新 2026-11-20：WIP WP103 列印流程卡

- WP103 查詢及報表讀取既有 WIP Lot Basis/State、Process Node/Relation、OP、Product、Customer、RunCard Log、`TBLPRDRUNCARDMAP`、User Defined Report 與 System Parameter。功能沒有新增專用 Oracle table；本輪沿用已存在的 schema/reference，不重複查 DDL，也未產生重複 CREATE-only。
- WinForms Source/Service/Core 證據記錄於 `docs/modules/WIP/列印流程卡.md`。家用端需先核對上述依賴在 YMES PostgreSQL live schema/API 中的實際可用性；只為實際缺少的表查來源 DDL並新增 forward migration，不能直接套用推測的 CREATE。
- 公司端僅閱讀程式碼並使用 DEV 假資料，未讀 MES 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，未執行 build/test/browser；未輸出或提交連線秘密。

### 更新 2026-11-20：WIP WP113 THEIL LOT SHEET PRINT

- 公司端已找到 THEIL 專用 WinForms／Service／Core。功能重用 Lot Basis/State/Property、MO／產品／流程／OP 屬性／BOM／材料／處置／使用者資料及 `XX_TBLLOTMARITX_THEIL_BU1`。Matrix 的 Oracle source DDL、metadata、PG CREATE-only 已在 `database/reference/mestest_wip_wp201_*`，其他共用結構沿用既有 references；沒有新專用表，不重複查 DDL或建立 CREATE-only。
- 家用端先核對 YMES PostgreSQL live schema/migration history，只有缺少已由 Oracle metadata 證實的共用物件才新增 forward migration。正式 API 與 ActiveReports/PDF renderer 尚未完成，依 `docs/modules/WIP/LOT_SHEET_PRINT.md` 及 `todolist_homepc.md` 實作。
- 公司端僅使用固定假資料，不查 Oracle 業務列、不執行 Oracle DDL/DML、不連 YMES PostgreSQL；未輸出或提交受保護連線資訊。

### 更新 2026-11-20：WIP WP104 使用者登入作業（上工）

- 公司端使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護的 MESTEST 設定，唯讀呼叫 `DBMS_METADATA.GET_DDL` 並查 ALL_TAB_COLUMNS、ALL_CONSTRAINTS/ALL_CONS_COLUMNS、ALL_INDEXES/ALL_IND_COLUMNS、ALL_TRIGGERS：`TBLWIPOPERATORSTATE`、`TBLWIPOPERATORLOG`。未查 MES 業務資料列，未執行 Oracle DDL/DML。
- OperatorState 7 欄，PK `(USERNO,MULTIOPERATORMODE,LOGINPLACENO)`；OperatorLog 15 欄，PK `(SID)`。只有 PK index，無外鍵、trigger 或其他 index。Source、metadata、index 與 PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wp104_*`。
- `TBLWIPLOTLOGINSTATE` 沿用 WP305 的 Oracle source DDL/metadata/CREATE；其餘 User/Shift/OP/Area/Equipment/System Parameter 等共用 references 重用。本功能未查得其他新專用資料表。
- Profile 的 IP、帳號、密碼、SID 與連線字串留在公司本機受保護設定，未輸出或提交。家用端先查 YMES PostgreSQL live schema/migration history；只為真正缺少的 OperatorState／OperatorLog 建 migration，CREATE-only 不可直接部署。

### 更新 2026-11-20：WIP WP105 使用者登出作業（下工）

- WP105 不涉及新的 Oracle table；其 `TBLWIPOPERATORSTATE`／`TBLWIPOPERATORLOG` 欄位、PK、索引及 CREATE-only 取自 WP104 references，`TBLWIPLOTLOGINSTATE` 取自 WP305 references。未為 WP105 重複查 DDL 或產生 CREATE-only。
- 本輪只核對 WinForms、Service、Core 原始碼與 DEV 假頁，沒有讀 Oracle 業務資料列、執行 Oracle DDL/DML 或連 YMES PostgreSQL。家用端先檢查 live schema/migration，再重用既有 migration/API schema；WP105 的逐筆下工需在交易內更新 OperatorLog、OperatorState 及必要 LotLoginState。

### 更新 2026-11-20：WIP Lot Operator Clockin 批次作業員上工

- 本功能沒有新資料表，不重複查 DDL或產生 CREATE-only。OperatorState／OperatorLog 沿用 WP104 的 Oracle source/metadata/CREATE-only；LotLoginState 沿用 WP305 references。LotState、OP、Area、Equipment、Equipment Group、Temporary Equipment、User/Shift、Group/Privilege、System Parameter 都是既有共用結構。
- 公司端只核對 WinForms、Service、Core 與上述已知 schema metadata，未查業務資料列、執行 Oracle DDL/DML 或連 YMES PostgreSQL。特別確認 WP104 OperatorState DDL 沒有 POSITIONNO；標準 Lot Operator Clockin Form 未傳工位，Core 走不含此欄的 insert。
- 家用端先比對 YMES live PostgreSQL schema/migrations，再重用共用 OperatorState、OperatorLog、LotLoginState 和既有 lookup。Form 未提供數值 FunctionKey；應由可靠 menu/function metadata 核實，不能把目前 fallback 推導值當成正式資料庫值。

### 更新 2026-11-20：WIP Lot Operator ClockOut 批次作業員下工

- 本功能沒有新表，OperatorState／OperatorLog 與 LotLoginState 沿用 WP104/WP305 Oracle references；查詢所需 LotState、OP、Area、Equipment、Group、Temporary Equipment 等沿用共用 references，未重複查 DDL。
- 公司端只核對 WinForms、Service、Core 原始碼與既有 schema references，未讀 Oracle 業務資料列、執行 Oracle DDL/DML 或連 YMES PostgreSQL。家用端先核對 live schema，再實作登入授權 query 與批次下工 API。

### 更新 2026-11-20：WIP 作業員登入登出（OP／Area）

- Core 寫入 `TBLUSROPERATORLOGINSTATE`、`TBLUSROPERATORLOGINLOG`。受保護 Oracle profile 直連 MESTEST 後，`ALL_TABLES`、`ALL_SYNONYMS` 對兩個名稱均未回傳列；DBMS_METADATA 無法取得不存在物件的 DDL。精確查詢結果是 `TABLE NOT FOUND`，不是尚未執行查詢。
- 查詢 script 與結果在 `fetch_usr_operator_login_ddl.ps1`、`lookup_usr_operator_login_owners.ps1` 及 `database/reference/mestest_usr_operator_login_*`。未查 Oracle business rows、未執行 DDL/DML；未產生 CREATE-only。需要正確有該表的 Oracle schema/環境提供 source DDL，或由家用端證實 YMES PostgreSQL 已有可重用對應結構，再決定 migration。
- IP、帳號、密碼、SID、連線字串未輸出或提交。公司端未連 YMES PostgreSQL，也未建立 Production API。

### 更新 2026-11-20：WIP 生產批作業員登入登出（OPERATOR LOGIN_LOT）

- 本功能沿用 `TBLWIPOPERATORSTATE`／`TBLWIPOPERATORLOG`（WP104）及 `TBLWIPLOTLOGINSTATE`（WP305）Oracle DDL/metadata/CREATE-only，不新增專用表或重複查 DDL。其他 Lot/OP/User 共用表沿用既有 references。
- 只核對 WinForms／Service／Core source 與已取得的結構 references；沒有讀 Oracle business rows、執行 Oracle DDL/DML、連 YMES PostgreSQL或建立 API/migration。

### 更新 2026-11-20：WIP WP205 生產批選用生產設備

- WP205 使用 Lot／Temp LotState、Temp Equipment、Equipment/EMS 狀態、Area Equipment Relation、Equipment Group 及產品 OP Capability 等既有共用表；Lot State 由 WP101／WP201 references 管理，Equipment 與 Temp Equipment references 由 WP204 管理。本功能沒有專用新表，不重複查 Oracle DDL，也不產生重複 PostgreSQL CREATE-only。
- 公司端只核對 WinForms `frmLotChoiceEqp`、`wsWIP.LoadAvailableEquipment_All/LoadTemp_Equipment/Exe_LotChoiceEQP`、`clsLot.ShowAvailableEquipment_All/Exe_LotChoiceEQP` 及 `clsOperatorState.SHR_CI_EMP`。未查業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL。
- 家用端先對照 PostgreSQL live schema／migration history，再把 LotStamp、設備可用性／容量與 Port 占用守門移入交易式 API。公司端 DEV localStorage 假指派不是正式資料；沒有更新或輸出連線秘密。

### 更新 2026-11-28：WIP WP206 計數不良原因收集

- 使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護 Oracle profile 直連 MESTEST，唯讀查 `TBLOPABNORMAL`、`TBLQCABNORMALBASIS`、`TBLQCABNORMALPOSITION`、`TBLWIPCONT_ABNORMAL` 的 DBMS_METADATA DDL 與 columns/constraints/indexes/triggers metadata；未讀 business rows、未執行 Oracle DDL/DML。
- `TBLOPABNORMAL`、`TBLQCABNORMALBASIS`、`TBLQCABNORMALPOSITION` 各有來源 PK；`TBLWIPCONT_ABNORMAL` 沒有 PK/FK/Trigger，只含 `LOTSERIAL` 非唯一 index。Source DDL/index/metadata、CREATE-only 在 `database/reference/mestest_wip_wp206_*`。`TBLOPABNORMAL` CREATE-only 已在 Operation/System reference，不另重複產生。
- 家用端於 2026-11-28 唯讀檢查正式 PostgreSQL catalog：`tblopbasis`、`tblwiplotstate` 存在且 `ymes_app` 有 SELECT；`tblopabnormal`、`tblqcabnormalbasis`、`tblqcabnormalposition`、`tblwipcont_abnormal` 均不存在。`ymes_app` 沒有 YMES schema CREATE 權限。
- Migration `0108_wip_wp206_ipqc.sql` 依 Oracle source DDL 建立四張缺表，另建 YMES 專用 `ym_wp206_request` 冪等紀錄表；不匯入 Oracle 業務資料。`TBLWIPCONT_ABNORMAL` 保持無 PK，僅有來源 `LOTSERIAL` 非唯一索引。`TBLQCABNORMALBASIS.PRIORITY` default 0 已補正 PostgreSQL CREATE-only。
- Migration SHA-256 `D13E181B4F293076BF7309A2348B2C57DE0D2C4847486C9C0BD2D3622C4EE04A`。套用前 custom-format backup `/opt/ymes/backups/ymes-before-wp206-0108-20261128.dump`（886,440 bytes、SHA-256 `193b4d93079f0446fa7839d570e0bbb4b03414af084e5352803dfe6ae8f0d82b`；`pg_restore --list` 2,445 entries）；同一交易套用後 catalog 回讀四張來源表與 `ym_wp206_request` 均為空表。
- `ymes_app` 對異常關聯／主檔／位置表只有 SELECT，對 `TBLWIPCONT_ABNORMAL` 只有 INSERT，對 YMES 冪等表只有 SELECT／INSERT；沒有變更既有 Lot／OP 權限。API a2 image `sha256:36d14ea0ef2d1a23e351ff6f260e543be640cc6ae5fc7117f8e1aed7b366a0e0` 已上正式站；回復 tag `ymes-api:before-wp206-ipqc-20261128-a2` 指向已知正常 WP305 image `sha256:0be7a2d2fc54b22eee470143f575e9b82629b8df261df4af56476fa7cefca6dd`。部署封裝與 assembly hash、容器範圍見 `DEPLOYMENT_PROFILES.md`。
- Browser Demo 驗證 readiness 200、匿名 API 401、OP lookup 空陣列、非法分頁 400、不存在 OP 的 abnormal lookup 404；正式 `/YMES/WIP/IPQC` 可載入及 Close 返回主選單。曾由瀏覽器發現 a1 abnormal lookup 在 read-only 交易使用 `FOR SHARE` 而回 503，已在 a2 修正為不鎖定唯讀 lookup，POST 仍鎖定需要的列。正式資料表全空，未送出 POST 或製造測試業務資料，因此沒有完成有資料的新增正向驗收。
- Oracle IP、帳號、密碼、SID 與連線字串留在公司本機受保護設定；沒有輸出或提交秘密。

### 更新 2026-11-20：WIP WP207 分批處理

- 使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護 MESTEST profile，唯讀取得 `TBLEMSDISPATCHSTATE`、`TBLWIPAUTOMERGE`、`TBLWIPCONT_EMPLOYEE`、`TBLWIPLOTOPECNRECORD`、`TBLWIPOSBASIS`、`TBLWIPOSDETAIL` 的 `DBMS_METADATA.GET_DDL` 與 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_TRIGGERS` metadata；沒有讀取業務資料列或執行 Oracle DDL/DML。
- 六張表都在 MESTEST，均無 FK/trigger。除 `TBLWIPCONT_EMPLOYEE` 外都有來源 PK；Employee 表無 PK/unique index，只有三個 non-unique index。原始 source/index DDL、metadata 及 PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wp207_*`；完整欄位與限制見 `docs/modules/WIP/分批處理.md`。
- 其餘 Lot、Product、Process、Temp、Inventory、Matrix 等共用結構沿用 WP101／WP201／主檔 reference，不重複建表。CREATE-only 不是 migration；家用端先核對 YMES PostgreSQL live schema/history，只為缺失表新增 forward migration，並實作標準拆批與 THEIL 客製更新的交易 API。
- 本輪未連 YMES PostgreSQL、未輸出或提交 IP／帳號／密碼／SID／連線字串。`fetch_wp207_ddl.ps1` 只有受保護 profile 的本機路徑與讀取程序，不含憑證值。

### 更新 2026-11-20：WIP WP208 分批處理_元件

- 對照標準 WinForms `frmBR_LC_Split_GEN`、`WP_LotSplit_ComponentSelect`、Service `Exe_Manual_LotSplit_Component` 與 Core `BR_Manual_LotSplit_Component`。Core 方法直接出現 27 張表；其中 26 張在 WP101／WP201／WP305／WP603／WP207 及主檔／Operation/System source refs，詳 `docs/modules/WIP/分批處理_元件.md`。
- `TBLSYSPARAMETER` 原先缺 SQL reference，本輪使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`、本機受保護 MESTEST profile 唯讀取得 `DBMS_METADATA.GET_DDL` 與 columns／constraints／indexes／triggers metadata。MESTEST 有 25 欄，PK `(PARAMETERNO)`，無 FK／trigger／非 PK index。source/index DDL、metadata、PG CREATE-only 在 `database/reference/mestest_wip_wp208_*`；未輸出或提交連線秘密。
- 元件專用的 `TBLINVWIPINVENTORY_COMPONENT` 在 `mestest_wip_wp603_*`，`TBLWIPCOMPONENTSTATE` 在 `mestest_wip_wp101_*`，ComponentProperty／Cont／Temp ComponentAttrib／Temp Equipment 在 `mestest_wip_wp201_*`，`TBLWIPCONT_EQUIPMENT` 在 `mestest_wip_wp305_*`；WP207 六張共用表已有 DDL／metadata／CREATE-only。這些不另複製 CREATE SQL。
- 未讀 Oracle 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL。家用端自行核對 live schema/history，僅為真正缺少的表建立 forward migration；不可把 source CREATE-only 當 migration 重播。

### 更新 2026-11-20：WIP WP209 分批處理_等級

- 對照標準 WinForms `frmBR_LB_Split_FT`、Bin Assign 對話框、Service `Exe_Manual_LotSplit_Bin` 與 Core `BR_Manual_LotSplit_Bin`。Core 直接引用 25 張表，23 張已有 WIP／主檔 reference。缺 reference 的兩張名稱是 `TBLWIPSPLITCONTENT_BIN` 與 `TBLWIPSORTERBINDATA`。
- 使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 及本機受保護 MESTEST profile 唯讀查 `DBMS_METADATA.GET_DDL` 和 `ALL_TAB_COLUMNS`／`ALL_CONSTRAINTS`／`ALL_INDEXES`／`ALL_TRIGGERS`。`TBLWIPSPLITCONTENT_BIN` 存在，22 欄，單欄 PK `TOLOTSERIAL`，無 FK／trigger／其他 index；source/index DDL、metadata、PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wp209_*`。CREATE-only 是結構參考，家用端先核對 live schema/history 再決定是否建 forward migration。
- `TBLWIPSORTERBINDATA` 在目前連線的 `ALL_TABLES`／`ALL_SYNONYMS`／`ALL_OBJECTS` 均不可見；Core 只在 `LED_PKG` 分支使用。未猜測此表 CREATE SQL；取得正確 schema／環境或 vendor DDL 前，LED 分支不可視為正式 API 已完成。未查 Oracle 業務列、未執行 DDL/DML、未連 YMES PostgreSQL，且未輸出／提交連線秘密。

### 更新 2026-11-20：WIP WP210 分批處理_載具

- 對照 `frmBR_CL_Split_GEN`、`frmCarrierSplit_Comp`、Service `Exe_Manual_LotSplit_Carrier` 及 Core `BR_Manual_LotSplit_Carrier`／`BR_Manual_LotSplit_Carrier_Component`。兩條 Core 字面直接引用共 17 張表；逐名核對 `database/reference/` 中的來源 CREATE TABLE 結構，17 張均已有 reference。Carrier Basis／Type lookup 亦屬既有共用結構；本功能沒有新缺失的直接表，所以不重複取得 Oracle DDL 或產生 CREATE SQL。完整表名及來源行為見 `docs/modules/WIP/分批處理_載具.md`。
- 公司端只讀 WinForms／Service／Core 和既有 source references；未連 YMES PostgreSQL、未讀 Oracle 業務資料列、未執行 Oracle DDL/DML。家用端仍須核對 PostgreSQL live schema／migration history，追查 Core helper 的其他間接表，並以真實載具容量、位置與元件現況建交易式 API；不可從已有 reference 推斷 live schema 必然完整。

### 更新 2026-11-20：WIP WP211 併批處理

- 對照 `frmBR_L_Merge_GEN`、Service `Exe_Manual_LotMerge` 與 Core `BR_Manual_LotMerge`。Core 字面直接引用八張表：`TBLEMSDISPATCHSTATE`、`TBLINVWIPINVENTORY_SEMI`、`TBLWIPAUTOMERGE`、`TBLWIPCONT_EMPLOYEE`、`TBLWIPLOTBASIS`、`TBLWIPLOTSTATE`、`TBLWIPOSBASIS`、`TBLWIPOSDETAIL`。逐名核對 `database/reference/` 均已有 Oracle source DDL 與 PostgreSQL CREATE-only reference；本功能不新增重複 CREATE SQL。詳 `docs/modules/WIP/併批處理.md`。
- 公司端未查 Oracle 業務資料、未執行 Oracle DDL/DML、未連 YMES PostgreSQL；家用端先核 live schema／migration history，再追 Core helper 的間接表、實作具交易性與冪等守門的正式 API。已有 CREATE-only reference 不能當作 live schema 已完成或可直接重播 migration。

## ET105程式碼同步紀錄（2026-11-20；main仍待整合）

code `ab0f8269e9778d88811947512e6753e51437703d`已正常推送`refs/heads/codex/homepc-et105-20261120`並直接讀回相同；SQL1／API154／Web224共379份來源綁定通過，receipt SHA `2ac94056c8c82c76eedf698e64fcaa242f388a66f74a0777db1522c9c3690bae`，未允許差異0。後續純文件狀態提交不改本release code或重建產物。

QA完成後已fetch公司端`095b3d267bc102687c32b25c9a3f593cf1ebfda9`，九個新WIP頁及CREATE交接另行整合／建置／驗收。本次224來源保持，mainSyncPending=true；公司端與家用端歷史均保留，沒有force push。完整checkpoint以Root後續實際套用收據為準。

### 更新 2026-11-20：WIP WP212 併批處理_元件

- 對照 `frmBR_LC_Merge_GEN`、Service `Exe_Manual_LotMerge_Component`、Core `BR_Manual_LotMerge_Component`。Core 直接引用十張表：`TBLEMSDISPATCHSTATE`、`TBLINVWIPINVENTORY_COMPONENT`、`TBLINVWIPINVENTORY_SEMI`、`TBLWIPAUTOMERGE`、`TBLWIPCARRIERSTATE`、`TBLWIPCARRIERSTATEDETAIL`、`TBLWIPCOMPONENTSTATE`、`TBLWIPCONT_EMPLOYEE`、`TBLWIPLOTBASIS`、`TBLWIPLOTSTATE`。逐名核對 `database/reference/`，每張已有 Oracle source DDL 和 PostgreSQL CREATE-only；不重複取 DDL 或產生 CREATE SQL。完整來源與載具檢查缺陷見 `docs/modules/WIP/併批處理_元件.md`。
- 公司端未查 Oracle 業務列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL。家用端須核 live schema/migration history，追 helper/User Define hook 間接表，並將所有來源 Lot／元件／載具／Inventory 放在同一交易守門；reference 不能當成已建表證據。

### 更新 2026-11-20：WIP WP213 併批處理_等級

- 對照 `frmBR_LB_Merge_FT`、Service `Exe_Manual_LotMerge_Bin`、Core `BR_Manual_LotMerge_Bin`。Core 字面直接引用八表：`TBLEMSDISPATCHSTATE`、`TBLINVWIPINVENTORY_SEMI`、`TBLSYSBIN`、`TBLWIPAUTOMERGE`、`TBLWIPCONT_EMPLOYEE`、`TBLWIPLOTBASIS`、`TBLWIPLOTSTATE`、`TBLWIPMERGECONTENT_BIN`。前七張沿用 WP101／WP201／WP207／PRD Bin refs；最後一張原缺 SQL reference。
- 使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護 MESTEST profile 唯讀 `DBMS_METADATA.GET_DDL` 及 `ALL_TAB_COLUMNS`／`ALL_CONSTRAINTS`／`ALL_INDEXES`／`ALL_TRIGGERS`。`TBLWIPMERGECONTENT_BIN` 有 22 欄、單欄 PK `FROMLOTSERIAL`，無 FK／trigger／其他 index。Oracle source/index DDL、metadata、PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wp213_*`；CREATE 欄位與 Oracle metadata 已核 22/22。未查業務列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL或輸出憑證。家用端先核 live schema/history 再決定 forward migration，不直接重播 CREATE-only。

### 更新 2026-11-20：WIP WP214 併批處理_載具

- 對照 WinForms `frmBR_CL_Merge_GEN`／`frmCarrierMerge_Comp`、Service `Exe_Manual_LotMerge_Carrier`、Core `BR_Manual_LotMerge_Carrier`。Core 字面直接引用 11 張表：`TBLEMSDISPATCHSTATE`、`TBLWIPAUTOMERGE`、`TBLWIPCARRIERSTATE`、`TBLWIPCARRIERSTATEDETAIL`、`TBLWIPCARRIERSTATEDETAILLOG`、`TBLWIPCOMPONENTSTATE`、`TBLWIPCONT_EMPLOYEE`、`TBLWIPLOTBASIS`、`TBLWIPLOTSTATE`、`TBLWIPOSBASIS`、`TBLWIPOSDETAIL`；逐名核對 `database/reference/` 均有 Oracle source DDL 及 PostgreSQL CREATE-only，分別沿用 WP101、WP302、WP207 與 Carrier Basis refs。`tblCarrierDetailComp` 是記憶體 DataTable，不是資料庫表。本功能沒有新缺失的直接表，故不重複取得 Oracle DDL 或建立 CREATE SQL。
- 公司端只讀原碼及現有來源 SQL，未讀 Oracle 業務資料列、未執行 DDL/DML、未連 YMES PostgreSQL、未輸出憑證。家用端仍須核 PostgreSQL live schema/history，追 Core helper 間接表，再依實際缺口建立 forward migration；既有 CREATE-only 不代表 live 表已建立。詳 `docs/modules/WIP/併批處理_載具.md`。

### 更新 2026-11-20：WIP WP215 元件分片處理

- 對照 `frmSplitComponent`、`wsWIP.InitRunSplitComponentNo`／`EXE_SplitComponent`、`clsWIP.InitRunSplitComponentNo`／`EXE_SplitComponent`。兩個 Core 方法字面直接引用 14 張實體表；12 張已有 Oracle source DDL／PostgreSQL CREATE-only，缺 `TBLWIPCOMPONENTBASIS` 與 `TBLWIPREVERSEHISTORY` reference。
- 使用 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 與本機受保護 MESTEST profile，唯讀查 `DBMS_METADATA.GET_DDL`、`ALL_TAB_COLUMNS`／`ALL_CONSTRAINTS`／`ALL_INDEXES`／`ALL_TRIGGERS`。兩表均位於 MESTEST：ComponentBasis 32 欄、PK `COMPONENTNO`；ReverseHistory 11 欄、PK `(LOTNO,REVERSEID)`，另有非唯一 `LOTSERIAL` index；兩表無 FK／trigger。source DDL、index DDL、metadata、PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wp215_*`。ComponentBasis 在 Core 是表存在才繼承的可選分支，家用端先核 live PG schema/history 再決定 forward migration；不要直接重播 CREATE-only。
- 未讀 Oracle 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，未輸出或提交連線秘密。完整來源與 API 守門見 `docs/modules/WIP/元件分片處理.md`。

### 更新 2026-11-20：WIP WP914 生產批緊急狀態／優先權調整

- 原生 `frmWIPLot_HotLotAndPriorityChange` 的 Set 呼叫 `wsWIP.EditLotBasis_Confirm`，Core `clsLot.EditLotBasis` 只直接 UPDATE `TBLWIPLOTBASIS.HotLot/Priority`，以 `BaseLotNo` 定位。表的 Oracle source DDL 和 PostgreSQL CREATE-only 已在 `database/reference/mestest_wip_wp101_*`。查詢／lookup 所需 LotState、`TBLOEROBASIS`、`TBLSMDAREABASIS`、`TBLOPBASIS`、`TBLPRDPRODUCTBASIS` 也已有 source／CREATE 參考。本功能沒有新直接表、無新 CREATE SQL；家用端先核 live PG schema/history，追 helper 間接表與權限／版本再做正式 API。
- 公司端只讀 WinForms／Service／Core 與已交付 SQL reference，未連 Oracle 查業務資料、未執行 Oracle DDL/DML、未連 YMES PostgreSQL。原生逐列更新可能部分成功，正式整批交易／回應見 `docs/modules/WIP/生產批緊急狀態與優先權調整.md`。

### 更新 2026-11-20：WIP WP501 立即異常設定

- Release EQP 來源補核（同日）：`clsLot.LoadWIPTemp_Equipment` 直接查 `TBLWIPTEMP_EQUIPMENT`、`TBLEMSEQUIPMENTSTATE`；前者的 Oracle source／PG CREATE-only 已在 `mestest_wip_wp201_dependency_source_ddl.sql`／`mestest_wip_wp201_create.sql`，後者在 `mestest_equipment_state_references_source_ddl.sql`／`mestest_equipment_state_references_create.sql`。下拉的 `TBLEQPSTATEBASIS` PG CREATE-only 在 `mestest_equipment_state_create.sql`。本次只靜態核對既有 DDL/CREATE，不需新增表、未重新查 Oracle 業務列、未連 PostgreSQL。Form 0 行警告仍提交的邏輯缺陷及交易守門見 WP501 規格。

- 公司端以 Windows PowerShell 5.1、`STD/MES_S_DLL/Oracle.ManagedDataAccess.dll` 和受保護 MESTEST profile，唯讀 `DBMS_METADATA.GET_DDL`、`ALL_TAB_COLUMNS`／`ALL_CONSTRAINTS`／`ALL_INDEXES`／`ALL_TRIGGERS`。新增查證 `TBLWIPERFCREATEDATA`（15 欄、PK RepairNo）、`TBLWIPERFHOLDREASON`（9 欄、複合 PK ERFNo+ComponentNo+HoldItemNo+AreaNo、LotSerial 非唯一 index）、`BKTBLWIPERFCREATEDATA`（15 欄、無 PK、LotNo 非唯一 index）。三表均無 trigger；Backup.HoldUser 長 50，原表長 10。Oracle source DDL／index DDL／metadata 在 `database/reference/mestest_wip_wp501_*`。
- `TBLWIPERFBASIS`、`TBLWIPERFHOLDREASONDISP`、`TBLWIPERF_ATTACHFILE` 的 Oracle source DDL 已在 `database/reference/mestest_qc409_wip_disposition_dependencies_source_ddl.sql`，本次補六表的 PostgreSQL CREATE-only 參考 `database/reference/mestest_wip_wp501_create.sql`。其他 Lot／QC／OCAP 共用表沿用既存 refs；正式 API 仍須追 Reverse/ReleaseLog/User Define hook 間接表。
- CREATE-only 僅供家用端比對 YMES PostgreSQL live schema/history；若已存在不得重建或覆蓋資料，缺項才做 forward migration。公司端未查 Oracle 業務列、未執行 DDL/DML、未連 PostgreSQL，連線秘密未寫入 repo。來源與交易細節見 `docs/modules/WIP/立即異常設定.md`。

### 更新 2026-11-20：WIP WP502 立即等待設定

- `frmImmediateWaitSet`／`wsWIP.Exe_Wait_Set`／`clsLot.SetLotStateToWait` 直接使用 LotBasis、LotState、LotLog、Temp_LotState、WaitBasis、USRUserBasis、ComponentState。WaitBasis Oracle source DDL 已在 `database/reference/mestest_wip_wp201_additional_source_ddl.sql`，PG CREATE-only 已在 `mestest_wip_wp201_create.sql`；其餘直接表由 WP101、WP201、QC409/首批 refs 涵蓋。沒有新直接表需 Oracle DDL 或 CREATE SQL。家用端仍先核 YMES live schema/history、資料及 helper/adapter 間接表，再做 API/必要 forward migration。
- 公司端只讀 WinForms/Service/Core 與既有 DDL，未查 Oracle 業務列、未寫 Oracle、未連 YMES PostgreSQL。原 Form 的批次包裝預檢以逗號串 LotNo，但 `CheckLotPackage` 將它當單一值；正式端要逐筆重查。完整規格見 `docs/modules/WIP/立即等待設定.md`。

### 更新 2026-11-20：WIP WP503 批次立即異常設定

- `frmImmediateHoldSet_Batch`／`frmBRERFCreate_Batch`／`wsWIP.Exe_ERF_Create_Batch`／`clsLot.UpdERF_Create_Batch` 的 `ERFBatchHoldGenType=0` 寫 `TBLWIPERFBATCHLOT`，`1` 改 `ERFType=2` 且不寫此表。BatchLot 的六欄 Oracle source DDL 已在 `database/reference/mestest_qc409_wip_disposition_dependencies_source_ddl.sql`；本批 `database/reference/mestest_wip_wp503_create.sql` 提供 PostgreSQL CREATE-only。其他 Lot/ERF/QC/設備查詢直接表沿用 WP101/WP201/WP305/WP501/QC refs，家用端須先核 live schema/history。
- 同一 Core 的 `ERFType=3` Future Hold 分支使用 `TBLWIPFUTUREHOLDLOG`／`TBLWIPFUTUREHOLDREASON`。公司端以既有受保護 Oracle profile、PowerShell 5.1/ODP.NET **唯讀**取得這兩表的 DDL、欄位及索引供後續 Future Hold 規格；WP503 傳入 `6` 或轉 `2`，不執行該分支，兩表不可錯列為 WP503 migration。未查業務列、未寫 Oracle、未連 YMES PostgreSQL，也未保存連線字串或密碼。完整規格見 `docs/modules/WIP/批次立即異常設定.md`。

### 更新 2026-11-20：WIP WP504 預先異常設定

- `frmFutureHoldSet`／`wsWIP.Exe_FutureHold_Set`／`clsLot.UpdFutureHold_Set` 的 Set 直接替換 `TBLWIPFUTUREHOLD`、`TBLWIPFUTUREHOLDREASON`；後續 `ERFType=3` 生效才使用 `TBLWIPFUTUREHOLDLOG`。主表 source/CREATE 已在 WP201；Reason/Log 由受保護 MESTEST 唯讀 `DBMS_METADATA`、ALL_TAB_COLUMNS/CONSTRAINTS/INDEXES/TRIGGERS 取得，原始檔 `database/reference/mestest_wip_wp504_source_ddl.sql`、`mestest_wip_wp504_source_indexes.sql`、`mestest_wip_wp504_metadata.txt`。PostgreSQL **CREATE-only** 在 `mestest_wip_wp504_create.sql`：Reason 八欄七鍵 PK；Log 十欄、無 PK、LotNo 非唯一 index。未查業務列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL；憑證仍只在受保護本機設定，不提交。家用端先核 live schema/history，缺項才 forward migration。
- 原 Form 多批包裝預檢傳逗號字串而 Service 當一個 LotNo，正式端須逐批重查。`UpdFutureHold_Set` 刪除鍵未含 FutureHoldSerial，會覆蓋同鍵其他 Serial；此語義與後續 ERFType3 Log 的 NOT NULL 欄位需在正式 API 交易設計確認。詳見 `docs/modules/WIP/預先異常設定.md`。

### 更新 2026-11-20：WIP WP505 預先等待設定

- `frmFutureWaitSet`／`wsWIP.Exe_FutureWait_Set`／`clsLot.UpdFutureWait_Set` 直接替換 `TBLWIPFUTUREWAIT`，Set 不立即更新 LotState 或 WaitBasis。主表七欄、PK `(LOTNO,OPNO,WAITTIME)`，Oracle source DDL 已在 `database/reference/mestest_wip_wp201_dependency_source_ddl.sql`，PostgreSQL CREATE-only 在 `mestest_wip_wp201_create.sql`；沒有新缺的直接表，不重複產生 CREATE SQL。公司端未查業務列、未寫 Oracle、未連 YMES PostgreSQL。家用端仍須核 live schema/history、後續生效與 WP507 Release 依賴；原 Form 多批包裝預檢有逗號單值缺陷，正式 API 逐批重查。詳見 `docs/modules/WIP/預先等待設定.md`。

### 更新 2026-11-20：WIP WP506 預先異常解除

- `frmFutureHoldRelease`／`wsWIP.DelFutureHold`／`clsLot.DelFutureHold` 只直接刪 `TBLWIPFUTUREHOLD`、`TBLWIPFUTUREHOLDREASON`。兩表 source DDL／CREATE-only 已在 WP201、WP504 refs；沒有新增直接表，不重複產生 CREATE SQL。公司端只讀既有 source/DDL，未查 Oracle 業務列、未寫 Oracle、未連 YMES PostgreSQL。家用端先核 live schema/history，再決定精確六鍵或舊式三鍵批量解除；來源只檢選取列 LockFlag，Core 三鍵可刪同鍵其他鎖定列。詳見 `docs/modules/WIP/預先異常解除.md`。

### 更新 2026-11-20：WIP WP507 預先等待解除

- `frmFutureWaitRelease`／`wsWIP.DelFutureWait`／`clsLot.DelFutureWait` 直接刪 `TBLWIPFUTUREWAIT`；七欄、PK `(LOTNO,OPNO,WAITTIME)` 的 Oracle source DDL 與 PostgreSQL CREATE-only 已在 WP201 refs。沒有新增直接表/CREATE SQL。公司端只讀來源碼與已交付 DDL，未查 Oracle 業務列、未寫 Oracle、未連 YMES PostgreSQL。正式 API 應限制查詢筆數並強制完整三鍵、0/1 WaitTime、參數化交易；家用端先核 live schema/history。詳見 `docs/modules/WIP/預先等待解除.md`。

### 更新 2026-11-20：WIP WP508 異常單資料

- `frmERFBasis` 的主查詢使用 ERFBasis/BatchLot 和 Lot/Product/OP/Material/Vendor/Customer 既有 source/CREATE refs，不重複建表；8D 分支直接讀 `TBLWIP8DBASIS_FACTORY`。公司端以受保護 MESTEST profile、PowerShell 5.1/Oracle.ManagedDataAccess **唯讀**取得新表 source DDL、index、metadata：`database/reference/mestest_wip_wp508_source_ddl.sql`、`mestest_wip_wp508_source_indexes.sql`、`mestest_wip_wp508_metadata.txt`。PG CREATE-only 在 `mestest_wip_wp508_create.sql`：43 欄、PK `QRSNO`、無 FK/trigger/額外 index。未查業務列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，憑證未提交。家用端先核 live schema/history，確有缺項才 forward migration；完整 WP801 8D 仍有其他表，見 `docs/modules/WIP/異常單資料.md`。

### 更新 2026-11-20：WIP WP508 ERF Info 補查

- `WP_ERFInformation` 的 Lot Disposition 直接表 `TBLWIPERFLOTDISPOSITION`，公司端由受保護 MESTEST profile 以 PowerShell 5.1/Oracle.ManagedDataAccess **唯讀**取得 `database/reference/mestest_wip_wp508info_source_ddl.sql`、`mestest_wip_wp508info_source_indexes.sql`、`mestest_wip_wp508info_metadata.txt`；16 欄，PK `(ERFNO, LOTDISPORDER)`，另有非唯一 `LOTSERIAL` 索引，無 trigger。PG CREATE-only `mestest_wip_wp508info_create.sql` 包含 LotDisposition 與 `TBLWIPERFOCAP_ATTACHFILE`。後者 Oracle source 已在 QC409 refs，11 欄，PK `(LOTNO,ERFNO,ATTACHNAME,OCAPNO)`，原先欠 PG CREATE。一般 ERF 附件 PG CREATE 在 WP501，NodeBasis 在 PRS104。未查業務列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，憑證/受保護附件路徑未提交。家用端先比對 live schema/history，僅對缺項做 forward migration。

### 更新 2026-11-20：WIP WP801 廠內 8D 矯正單

- 直接主表 `TBLWIP8DBASIS_FACTORY` 及 ERF 關聯表已有 WP508/QC409 source+CREATE。流水號 `8DNO_FACTORY` 讀 `TBLSYSSERIALRULEBASIS` 與 `TBLSYSSERIALRULEDETAIL`；公司端從受保護 MESTEST 以 PowerShell 5.1/Oracle.ManagedDataAccess **唯讀**取得 `database/reference/mestest_wip_wp801_serial_source_ddl.sql`、`mestest_wip_wp801_serial_source_indexes.sql`、`mestest_wip_wp801_serial_metadata.txt`。Basis 9 欄、Detail 13 欄，PK 各為 `(SERIALTYPE,SERIALTYPENO)` 與 `(SERIALTYPE,SERIALTYPENO,ITEMNO)`，無其他 index/trigger。`mestest_first_phase_create_tables.sql` 兩表欄位/PK 已有，但少 Oracle 五個 default；精確 PG CREATE-only 在 `mestest_wip_wp801_serial_create.sql`。家用端核 live schema/history，缺 default 時 forward ALTER，不直接因 `CREATE IF NOT EXISTS` 推定現有表已對齊。未查 Oracle 業務列、未執行 Oracle DDL/DML、未連 PostgreSQL，憑證/受保護附件路徑未提交。

### 更新 2026-11-20：WIP WP802 8D 矯正單維護作業

- `WP_8DMaintainDef`/`clsWIP` 直接使用 `TBLWIP8D_ACTION`、`ACTIONDETAIL`、`ATTACHFILE`、`DISPOSITION`、`PREVENTION`、`PREVENTIONTRACK`、`QA`、`QUESTION`、`RELEASE`、`RELEASELOG`、`ROOTCAUSE`、`TEAMMEMBER` 共 12 表。公司端用既有受保護 MESTEST profile，以 PowerShell 5.1/Oracle.ManagedDataAccess **唯讀**查得全部 12 表 DDL、欄位/constraints/index/trigger metadata，檔案 `database/reference/mestest_wip_wp802_source_ddl.sql`、`mestest_wip_wp802_source_indexes.sql`、`mestest_wip_wp802_metadata.txt`；PG CREATE-only 是 `mestest_wip_wp802_create.sql`。12 表皆無 trigger；TeamMember 有 `(QRSNO,MEMBERTYPE,MEMBERNO)` 唯一索引但無主鍵約束，原表 `PMFLAG DEFAULT 0`。家用端先核 live schema/history，僅缺表/欄/索引才 forward migration，不因 `CREATE IF NOT EXISTS` 假設既有 schema 已一致。未查業務列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，憑證未提交。

### 更新 2026-11-20：WIP WP803 8D 矯正單結案作業

- Release/ReleaseLog/TeamMember 直接表沿 WP802，Basis 沿 WP508。Def 的 D1 部門/人員選擇由 `clsWIP.Load8DTeamMember` 左連 `TBLUSRDEPARTMENTBASIS` 帶 DepartmentName；公司端以既有受保護 MESTEST profile、PowerShell 5.1/Oracle.ManagedDataAccess **唯讀**取得 `database/reference/mestest_wip_wp803_department_source_ddl.sql` 及 `mestest_wip_wp803_department_metadata.txt`。原表 14 欄、DepartmentNo PK/單一 unique index、無 trigger，四個 `DEFAULT 0` 為 IssueState、ControlDtConect、DtConectQty、DataStamp。`mestest_first_phase_create_tables.sql` 欄/PK 已有但少四 default；準確 PG CREATE-only 為 `mestest_wip_wp803_department_create.sql`。家用端已於 2026-11-27 先備份並核對 live，再以 0087 補齊四個 default；公司端未查業務列、未寫 Oracle、未連 YMES PostgreSQL，憑證未提交。

### 更新 2026-11-20：WIP WP510 等待單資料

- 公司端以受保護 MESTEST profile、Windows PowerShell 5.1 與 Oracle.ManagedDataAccess 唯讀取得 `TBLWIPWAITLOTDISPOSITION` 的 DBMS_METADATA table/index DDL 與 ALL_TAB_COLUMNS／CONSTRAINTS／INDEXES／TRIGGERS：13 欄、5 個 NOT NULL、無 PK/FK/unique/trigger，只有 WAITNO 非唯一索引。`database/reference/mestest_wip_wp510_disposition_source_ddl.sql`、`mestest_wip_wp510_disposition_source_indexes.sql`、`mestest_wip_wp510_disposition_metadata.txt` 與 PG CREATE-only `mestest_wip_wp510_disposition_create.sql` 已交付。主表 WaitBasis 沿 WP201，NodeBasis 沿 PRS104。未查業務列、未寫 Oracle、未連 YMES PostgreSQL；家用端核 live schema/history 後只補缺項。

### 更新 2026-11-20：WIP WP511 等待處置

- 使用同一受保護 Oracle profile，在 Windows PowerShell 5.1 載入 `D:\iMES\CSiMES\STD\MES_S_DLL\Oracle.ManagedDataAccess.dll`，只讀 `MESTEST.XX_TBLWAITPRIV` 的 DBMS_METADATA table/index DDL 與 ALL_TAB_COLUMNS／CONSTRAINTS／INDEXES／TRIGGERS；沒有查業務資料列。14 欄全部 NOT NULL，`GROUPNO` 主鍵、單一 unique index、無 FK/trigger。`database/reference/mestest_wip_wp511_priv_source_ddl.sql`、`_source_indexes.sql`、`_metadata.txt` 與 `_create.sql` 已交付；PG CREATE-only 只供家用端核 live schema/history 後建 forward migration。權限關聯的 `TBLUSRUSERGROUP` 沿既有設備工程群組 reference，Wait 主/明細沿 WP201/WP510；公司端未連 YMES PostgreSQL、未寫 Oracle，憑證未提交。

### 更新 2026-11-20：WIP WP509 未解除異常單

- 公司端以同一受保護 Oracle profile、Windows PowerShell 5.1 與 Oracle.ManagedDataAccess **唯讀**查 `MESTEST.XX_TBLQCHOLDPRIV` 的 DBMS_METADATA table/index DDL 和 ALL_TAB_COLUMNS／CONSTRAINTS／INDEXES／TRIGGERS；沒有查業務資料列。18 欄全部 NOT NULL、15 個處置旗標 `NUMBER(1,0) DEFAULT 0`、`GROUPNO` 主鍵及單一 unique index、無 FK/trigger。交付 `database/reference/mestest_wip_wp509_priv_source_ddl.sql`、`_source_indexes.sql`、`_metadata.txt`、`_create.sql`。PG CREATE-only 僅供家用端核 live schema/history 後寫 forward migration。其餘 ERF/Lot/USR 表沿 QC409/WP501/WP508 及既有設備群組 refs；公司端未連 YMES PostgreSQL、未寫 Oracle，憑證未提交。

### 更新 2026-11-20：WIP WP109 特殊生產需求維護

- 公司端使用同一受保護 Oracle profile，以 Windows PowerShell 5.1／Oracle.ManagedDataAccess **唯讀**查 `MESTEST.TBLWIPSWRBASIS`、`TBLWIPSWRDETAIL`、`TBLSYSSERIALNO` 的 DBMS_METADATA table/index DDL 和 ALL_TAB_COLUMNS／CONSTRAINTS／INDEXES／TRIGGERS，沒有查任何業務資料列或執行 DDL/DML。分別 15/2/2 欄；主鍵為 SWRNO、(SWRNO,LOTNO)、FUNCTIONNAME；各只有一個 unique PK index，均無 FK/trigger。三組 `database/reference/mestest_wip_wp109_{basis,detail,serial}_source_ddl.sql`、`_source_indexes.sql`、`_metadata.txt` 和 PG CREATE-only `mestest_wip_wp109_create.sql` 已交付。Serial 是共用表；家用端先核 live schema/history，再只對缺項寫 forward migration。公司端未連 YMES PostgreSQL，憑證未提交。

### 更新 2026-11-20：WIP WP112 工單撤派工

- 同一公司端受保護 MESTEST profile、PowerShell 5.1/Oracle.ManagedDataAccess **唯讀**查 `TBLWIPCONT_MATERIALLOT`（18 欄、無 PK、兩個非唯一 index）、`TBLSYSSERIALCREATEMAX`（6 欄、四鍵 PK）、`XX_TBLOEMO_OS_BU1`（10 欄、四鍵 PK）、`ZPPT0025A/B/C1`（10/8/10 欄、各複合 PK）的 DBMS_METADATA table/index DDL、ALL_TAB_COLUMNS／CONSTRAINTS／INDEXES／TRIGGERS；六表均無 trigger。交付 `database/reference/mestest_wip_wp112_<table>_source_ddl.sql`、`_source_indexes.sql`、`_metadata.txt` 與 PG CREATE-only `mestest_wip_wp112_create.sql`。Source DDL 的 `VARCHAR2(n CHAR)` 已按字元長度轉 PG，不能用 metadata DATA_LENGTH 位元組值。原交易寫 `THSAP.ZPPT0025A/B/C1@SAP_DBLINK`，MESTEST 本地表 DDL 不能證明外部實表一致；家用端先核外部契約與 PG live schema/history，再僅補真缺項。公司端未查業務列、未寫 Oracle、未連 YMES PostgreSQL，憑證未提交。

### 更新 2026-11-27：QC212 計量品管項目_群組正式 API

- 家用端以 `C:\Users\User\Desktop\DigitalOcean.ppk` / SSH 連線到 YMES 遠端 PostgreSQL；公司端未連 PostgreSQL。migration 0089 套用前建立完整備份 `/opt/ymes/backups/ymes-before-qc212-0089-20261127.dump`（789,509 bytes，SHA-256 `3dcc6bb2e9b90c107cca1d7b6ff3ca94e799e27e04a969dc76076d10f2ba4fb8`），`pg_restore --list` 驗證成功。
- 已先查 live schema：`tblqcitemgroupbasis`、`tblqcitemgroupdetail`、`tblqcitemparameter`、`tblopqcitem`、QC Item、一般抽樣計畫、MES Parameter 等原有表保留；唯缺少 QC212 腳本、Memo、WIP 刪除檢查及 Wafer 計畫 header 四表。migration `0089_qc212_variable_item_group.sql` 建立四張空表、Wafer/WIP 索引及必要 grants，沒有複製 Oracle 業務列。Rollback 只會撤銷新權限並移除仍為空的新表。
- Migration SHA-256 `6B3F72CA0B7990393A6803B6B4FE1C7595FC8E9161EC68636A3A221A2ACF8DB5`；rollback SHA-256 `3AD042287B986984F00274EE3F33E133FA67C591B7FDEBE455C273A660F05C32`。遠端資料庫四張新表皆為 0 rows；既有 QC212 群組主檔與明細亦為 0 rows。QC Variable Item、一般/Wafer Sampling Plan、MES Parameter、Operation lookup 當下也皆為 0 rows。
- `ymes_app` 對群組主檔、明細、計算腳本、Memo 具 CRUD；對 WIP guard、Wafer sampling plan 僅 SELECT。`SET ROLE ymes_app` 後可讀取所有新表，清單/明細/plan/WIP guard 查詢計畫均可解析。
- API 發佈包從本機 Release publish 上傳，SHA-256 相同；遠端 image `ymes-api:current` 為 `sha256:877bb4a8d45a66dd11cd997de6f4cc3d87f70578ab790efd9a0fa61b4e9b8614`。`ymes-api` 健康檢查 healthy，`/YMES/API/health/ready` 回 200。僅重建 API 容器，Web/其他容器 ID 保持不變。Rollback image `ymes-api:before-qc212-20261127-a1` 保留為 `sha256:d6d40bab48737f28d76c40a634ef61ec836caddf6d0a24d803134c014e73b4fc`。
- app-browser Demo 登入後可載入 `/YMES/QC/VariableItemGroup`，清單顯示查無資料；直接 GET `/YMES/API/api/qc/item-groups?functionNo=QCITEM_G` 回 `{ "items": [] }`。新增表單欄位檢核與未選資料之修改/複製/刪除/核准防護正常。正式端沒有業務資料，未執行任何資料寫入；需等核准 lookup 資料及安全測試資料可用後，補測完整 CRUD/簽核/子項往返。
- 發佈後 `/` 根檔案系統約剩 621 MB，使用率 99%；部署下一個 API 前盤點磁碟與 Docker 映像，保留 rollback image 及 DB backup，不要直接執行 prune。

### 更新 2026-11-27：QC213 計數品管項目群組正式 schema/API

- 家用端以 PPK/SSH 核對正式 PostgreSQL `ymes`／`YMES` schema。既有 `tblqcitemattgrouporderbasis` 欄位、型別、長度、nullable/default 與 Oracle source 一致；保留既有 Attribute/Variable QC Item、一般/PMI 群組、QC Parameter/OP 及 WIP guard，不重建、不覆寫、不搬入 MES 業務資料。僅缺 `tblqcitemattgorderdetail`、`tblopgqcitemdetail`、`tblprdqcitem`，由 migration `0090_qc213_attribute_item_group.sql` 建立三張空表。
- 套用前完整備份 `/opt/ymes/backups/ymes-before-qc213-0090-20261127.dump`，797,396 bytes，SHA-256 `6b11ec45708589bafce3a5a4cf1c1014cc8bd53bf6e7ed0a109582d11906cb00`；`pg_restore --list` 成功。Migration SHA-256 `5a4e4fd879d49a7656b7d952997d0f6cbb4adf5200f55bcef7045e4009ef3815`；rollback SHA-256 `b0b55da83da7b7d02e1ae47ce03382b40ad42ad10c3a2de8d218349108c6177b`。Rollback 先確認三張新表為空才移除，並保留原有群組/WIP/共用表。
- 權限限於 `ymes_app`：群組主檔/明細 CRUD、OP Group/PRD 關聯表只給 DELETE、原有 WIP 使用 guard 只讀；lookup 沿用既有權限。遷移後新表及當次核對的相關主檔/lookup 都是 0 rows。
- QC213 API 對外為 `/YMES/API/api/qc/attribute-item-groups` 及共用 Attribute/Operation lookups；要求登入，未依使用者決定接 FunctionKey/RBAC。Release API image `sha256:13cf84efdbee479a0b381acd6d5cdf01d4cceca10b39b786c6fa853429f20f16`；API readiness 200、未登入 QC213 endpoint 401。回復 image `ymes-api:before-qc213-a2-20261127` 保留，hash `sha256:0cfdb6f17a6377033b1b77e6d59a187568a486d1c629ce19e3fa57c85a1a21fe`。僅更新 API container，Web 與其他專案服務未重建。
- app-browser Demo 驗證正式頁、清單、GroupNo 查詢、四種狀態篩選與空白新增欄位檢核；正式表無資料，未建立假資料，因此新增/編輯/核准/刪除的有資料往返留待安全測試資料具備後再驗。
- 遠端根檔案系統此次部署後約剩 595 MB、使用率 99%；未 prune/刪除任何映像。部署下一個 API 前先盤點可用空間，保留 current/rollback images 與資料庫備份。

### 更新 2026-11-27：RT601／RT602 共用物料耗用表 schema

- 以 PPK／SSH 唯讀核對正式 PostgreSQL 14.24 的 `"YMES"` schema。`tblwipcont_material`、`tblwipcont_materiallot` 原先不存在；`tblwiplotlog_report`、`tblmtlmaterialbasis`、`tblprdproductbasis`、`tblopbasis` 已存在且當時均為 0 列。
- migration `0095_rt601_rt602_material_consumption.sql` 套用前完整備份 `/opt/ymes/backups/ymes-before-0095-rt601-rt602-20261127.dump`（820 KiB，SHA-256 `301fe76af10b1f5948d1a4ea21f8b686924bf5c4b51a934d59b90db0519d7236`）；`pg_restore --list` 成功。Migration SHA-256 `8FB27304B1A480548337FFA4294591593F76CEC20634834467FC76E1873E3261`；rollback SHA-256 `B61BBA3FFCE64A0D483811A251C50D88E7AB407EC7D5DC021EB83E446EFEE3F5`。
- 建立兩張空表，欄位分別為 10 欄及 18 欄，沒有 PK／FK／unique。MaterialLot 僅建立原生來源已交付的兩個非唯一 index：`(loggroupserial, materialno)`、`(lotserial)`。WP201 Material 原生資料只記錄有兩個非唯一 index，缺其 DDL 欄位定義；未推測建立。
- 遠端回讀確認欄位型別、長度、NULL／default、MaterialLot 索引及 row counts（兩表皆 0）。`ymes_app` 兩表 SELECT=true、INSERT／UPDATE／DELETE=false；未匯入或修改業務資料。
- 尚未實作／部署 RT601／RT602 API 或 Web。家用電腦無法讀到 `D:\iMES\...\clsLot.cs` 原始 Core SQL，exact join、ProductNo／EventTime 篩選及 fan-out identity 尚待公司端 handoff，詳 [公司端待辦](../todolist_officepc.md) 與兩份 RPT 規格。伺服器根檔案系統本次檢查約剩 405 MB、使用率 100%；部署下一個服務映像前須先重新盤點空間。

### 更新 2026-11-27：RT605／RT606 Split／Merge 與 Summary schema 核對

- 以 PPK／SSH 唯讀查正式 PostgreSQL catalog；`tblwipsplitcontent`、`tblwipmergecontent`、`tblwipsum_resource`、`tblwipsum_material`、`tblwipsum_materialstate` 在所有 schema 均不存在。RT606 使用的三張表為上述子集。
- repo 可找到的 WP209／WP213 refs 是 `TBLWIPSPLITCONTENT_BIN`／`TBLWIPMERGECONTENT_BIN`，不是 Core 直接依賴的主表；其餘三張 WIP summary 表也無可信來源 DDL／metadata。未讀業務列、未建立表或 migration、未調整權限。
- RT605／RT606 正式 API 尚待公司端補交可信主表 DDL／metadata，以及可核對的 Split／Merge recursion、closed-lot summary 合併規則。詳 [公司端待辦](../todolist_officepc.md) 與模組規格。

### 更新 2026-11-27：RT605／RT606 共用 Resource source table

- live catalog 確認 `"YMES".tblwipcont_resource` 原先缺少；此表有可信 WP403 Oracle DDL／PG CREATE reference，欄位 15 欄、主鍵 `(loggroupserial,resitem,eventtime,userno)`、四個非唯一 index 定義齊備。
- migration `0096_rt605_resource_consumption.sql` 套用前備份 `/opt/ymes/backups/ymes-before-0096-rt605-20261127.dump`（824 KiB，SHA-256 `a3803e2438495f1930a01e748550070264097251d7559726d03eeacd2f26e2f5`），`pg_restore --list` 成功。Migration SHA-256 `2D86D95DAF0571242D8C8E10C30BCE15EF8E1E2C043C3293CEFC68FEE7A5D5E9`；rollback SHA-256 `929E51F829806F906D36697F8F74F26CE94756E5D561ED6D0FD5E3FFF403F25F`。
- 遠端回讀確認欄位、nullable、PK、四個索引與權限；`ymes_app` SELECT=true，INSERT／UPDATE／DELETE=false。新表為 0 列，`SET ROLE ymes_app` 後可成功 SELECT 0 列。未匯入業務資料。
- 同次只讀 catalog 發現 RT608 的 `tblwipcont_resource_share` 在所有 schema 均不存在；它與 `tblwipcont_resource` 是不同來源表。RT608 Share DDL／metadata 待公司端交付，未猜建。

### 更新 2026-11-27：RT417 Release Log schema 核對

- PPK／SSH 只讀查詢正式 YMES PostgreSQL catalog，確認 `tblwipreleaselog`、`tblwipreleaselogcomponent`、`tblwipreleaselogbin`、`tblwipsplitcontent`、`tblwipmergecontent` 在所有 schema 均不存在。
- repo 沒有以上 ReleaseLog 主／明細表可信原生 Oracle DDL／metadata；Split／Merge 主表也仍缺來源 DDL。未讀正式業務列、未建立表或 migration、未調整權限。詳 [RT417 規格](modules/RPT/生產批下線後歷程總表_RT417.md) 與 [公司端待辦](../todolist_officepc.md)。

### 更新 2026-11-27：RT416 OEE source schema 核對

- PPK／SSH 只讀查正式 PostgreSQL catalog，確認 `tblrpteqpoeesummary` 與 `tblrpteqpoeelot` 在所有 schema 均不存在；未讀 OEE 業務資料列。
- repo 沒有兩表可信 Oracle DDL／metadata 或 PostgreSQL CREATE-only；亦未確認 MESAutoRun 是否在 YMES 執行及其同步頻率。未建表／migration；需公司端提供 schema 與 production summary 同步來源後再設計唯讀 API。詳 [RT416 規格](modules/RPT/整體設備效率OEE_RT416.md) 與 [公司端待辦](../todolist_officepc.md)。

### 更新 2026-11-28：WIP WP215 Component Source schema

- 家用端以 PPK／SSH 唯讀核對正式 PostgreSQL 14.24 的 `"YMES"` schema。WP215 14 張直接相依表中 12 張已存在；`tblwipcomponentbasis` 與 `tblwipcont_component` 在 YMES 及其他使用者 schema 均不存在。沒有讀 MES 業務列。
- Migration `0114_wip_wp215_component_sources.sql` 建立兩張空表：ComponentBasis 32 欄、PK `(componentno)`；Cont_Component 27 欄，無 PK。來源為 `database/reference/mestest_wip_wp215_create.sql` 與 `database/reference/mestest_wip_wp201_create.sql`。套用前備份 `/opt/ymes/backups/ymes-before-wp215-0114-20261128.dump`（925,950 bytes，SHA-256 `3eff16d838e8981473994e0650790f5e4c75c6ffd9c17e4f04f04a25f2bf585b`；`pg_restore --list` 成功、mode 600）。Migration／rollback SHA-256：`68c1cc15280d6d95471d51ab5da5eff517707b691825b377c03f37a8115ddb3f`／`176f6f5a4b60a9f1e69b07cad2d19eff9bb8b8a16e8cafb1a72abc20002fa887`。
- Forward 與 rollback 都以正式庫交易回滾方式 dry-run；migration 後 catalog 確認 59 欄型別、長度、NULL/default 及主鍵符合 CREATE-only，兩表各 0 列，`ymes_app` 對兩表 CRUD 權限皆 false、schema CREATE=false。Rollback 有空表守門且不使用 CASCADE。
- `TBLWIPCONT_COMPONENT` reference 註記有三個非唯一索引，但缺索引名稱／欄位與 DDL，因此未猜建；已交公司端補取索引 DDL。WP215 正式 API／app 權限仍待公司端交付 Core/helper 完整 call graph、SQL、間接表與交易副作用，再設計安全交易 API。詳 [WP215 規格](modules/WIP/元件分片處理.md) 與 [公司電腦待辦](../todolist_officepc.md)。

### 更新 2026-11-28：WIP WP914 API／最小權限列鎖／正式部署

- 以 PPK／SSH 唯讀核對正式 PostgreSQL 14.24 `"YMES"` schema：`tblwiplotbasis`、`tblwiplotstate`、`tblopbasis` 均存在；`ymes_app` 原有 SELECT 可供查詢。沒有讀 MES 業務資料列。WP914 不需要新增 MES source table。
- 套用 0115 前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp914-0115-20261128.dump`（930,822 bytes、SHA-256 `02f965df82fa023d5e3edac7cea47030af78b949aced3f0b79c8e3326f8e6264`；`pg_restore --list` 成功）。Migration 0115 SHA-256 `4D46C2CA1EAA40BE3F1F504B3C6A0484755C4DB849FFB8D839C83F37F752457B`、rollback `C18320F41DB260DE28B39A86A07D161DEDC548491E981B3F3EB4251372E96F51`。只建立空 YMES 冪等紀錄表、授予其 SELECT／INSERT，並授予 LotBasis 僅 HotLot／Priority 欄 UPDATE。
- 為不授予 ymes_app 對 `tblwiplotstate` 廣泛 UPDATE，0116 建立 bounded owner-postgres `SECURITY DEFINER` 鎖列函式；0116 SHA-256 `6A17C917B2871B69443B3FD0055F9180F1CDE373DA6789D44BA5555FD382A8EE`、rollback `4AF4F859790CB60A91A12CF27FEBDB45DB31A26654116155908E6BA167AC6717`。套用前備份 `/opt/ymes/backups/ymes-before-wp914-0116-20261128.dump`（932,784 bytes、SHA-256 `0f417e37afbe7b0f687dcfec21f7d1b8948f445ea00389038b764a725b1c5f65`；`pg_restore --list` 成功）。首次 sentinel 呼叫檢出函式輸出欄位與 PL/pgSQL record 欄名衝突；未部署 API 前以 0117 限定 record alias 修正。0117 SHA-256 `34FE16BA9DE0C698A0755EF2262BE6A9FFB2B9831EF3BCA3A03E4991A9F9249C`、rollback `534D1243E4C79DEFA62E69D7D580A9C41BBB7774DD79FD0FA262113EDC544EC5`。0117 前備份 `/opt/ymes/backups/ymes-before-wp914-0117-20261128.dump`（937,233 bytes、SHA-256 `22d700e37716daf2d098f30c2b8b5c1e138b1c12f4f56e46ca159c92a8da894d`；`pg_restore --list` 成功）。
- 正式 catalog 回讀：`ymes_app` schema CREATE=false；`tblwiplotstate` table UPDATE=false；`tblwiplotbasis` table UPDATE=false，唯 HotLot／Priority 欄 UPDATE=true；冪等表只有 SELECT／INSERT、沒有 UPDATE／DELETE；`PUBLIC` 無 lock function EXECUTE，app 有 EXECUTE。函式 owner postgres，search_path 固定於 `pg_catalog,"YMES"`，最多鎖 200 組 Lot 鍵。以 ymes_app 呼叫 sentinel 函式回 0 筆；並以不存在的 BaseLot sentinel 執行兩欄 UPDATE，回 0 rows 後 ROLLBACK；冪等表 0 筆。
- .NET 9 Release build 0 warnings／0 errors。發行 tar SHA-256 `566648362532D19F2DD300FD429925AE981D87EBFF902EAC6FBE5A8E874696FB`，`YMes.Api.dll` SHA-256 `A6ED176E15D19635C3992C8D6E9BA45498002FAB3C0B75D2C892E2B3CDDE4766`。候選 image 通過 readiness／匿名 401 後部署 `ymes-api:current` ID `sha256:14af6d35ab6a01e47607c3074ed88b1a7c3eef28a816b870a03fc6e30f4f241c`；rollback a2 指向 a1 image `sha256:6d36bac87b8fb00ab6884628478238df580b2c853426b4041f2eb2c9fcb93941`。readiness 200、容器 healthy、匿名 endpoint 401；Web／master Web image 未變。根目錄部署後約剩 1.4 GiB、98%；未刪除或 prune 其他 image／容器。
- app-browser Demo 登入後正式 Lot query sentinel 回 `[]`，RO／Product／Area／OP 四種 lookup sentinel 均回 `[]`，缺少篩選條件回 400。從三層選單進 WP914、Close 返回主選單；目前公司 Web 頁仍顯示服務尚未提供且操作控制 disabled，已交 office TODO 接線。沒有正式 Lot／Set request 可做正向 Set 驗收，未造正式測試 Lot。
- 完整回復：先回復 API image；然後套用 `0117_wip_wp914_row_lock_fix.rollback.sql`（移除鎖函式），`0116_wip_wp914_row_lock.rollback.sql`（可安全處理已移除函式），最後 `0115_wip_wp914_hotlot_priority.rollback.sql`（僅當 ledger 仍空時，移除 ledger 與兩欄 grant）。還原程式 image 不會還原資料庫。

#### WP914 API a3 修正（2026-11-28）

- API a3 已取代 a2，正式 image ID `sha256:e3d978837553ad3ddb6342fd79e19507a6e2d703ebb8d1545e92a60a1ae8a289`；回復 tag `ymes-api:before-wp914-hotlot-priority-20261128-a3` 保留 a2 `sha256:14af6d35ab6a01e47607c3074ed88b1a7c3eef28a816b870a03fc6e30f4f241c`。發行包／DLL SHA-256 分別為 `79AC5421B80E7340153B2FA5355E731F01D631D2D3CB5642C5943E94783FFD09`／`417E8462F6A0F11D97EEB56B7333D3BA1D983CA15A43BE82732D87BD06AA0C24`。
- 修正 LotNo／BaseLotNo／OPNo key 大小寫保留、重複鍵只按 `(LotNo, OPNo, Status)` 判斷，以及拒絕 NUL 字元；沒有資料庫 schema／權限變更。readiness 200、API 容器 healthy；app-browser 確認正式頁仍有 disabled guard，登入後 sentinel 查詢 `[]`、RO lookup `[]`、缺少條件 400。a2 已驗證其餘 lookup、三層入口及 Close；沒有建立正式 Lot 或成功 Set。

### 更新 2026-11-28：WIP WP501 ERF staging schema

- 以 PPK／SSH 核對 YMES PostgreSQL 14.24。WP501 六張直接 ERF 表中，Basis、HoldReason、HoldReasonDisp、AttachFile 已存在且欄位結構與可信 source reference 對齊；ymes_app 僅有 SELECT，沒有 DML。CreateData 與 Backup CreateData 在所有使用者 schema 均不存在。
- Migration 0118_wip_wp501_erf_staging.sql 只建立缺少的兩張空表，不執行整份 CREATE-only、不複製業務資料。CreateData 為 15 欄／RepairNo PK；Backup 為 15 欄／無 PK，保留來源 LotNo 非唯一 index。新表 owner postgres，ymes_app 與 PUBLIC 沒有 SELECT／INSERT／UPDATE／DELETE。
- 套用前完整備份 /opt/ymes/backups/ymes-before-wp501-0118-20261128.dump：937,259 bytes、SHA-256 874ec6c0a89a6f5cd85e5aebd1938aa6eac62164d3fae3b6b72e47d9f66e8530、mode 600，pg_restore --list 成功。Forward／rollback migration SHA-256：72D4053F280E1FFD21DE135778707C85ED4BF41AF342265906652A30B23C3C9B／AAC2BEE42F491875088A4B6204F02C7033301C7F224FBD6792DF9B34F89DAABA。套用後 catalog 回讀新表各 15 欄、主鍵／index 正確、各 0 列，未修改任何既有 ERF／Lot 資料。
- YMES.tblsysparameter 有 app SELECT，但找不到名稱含 ERFMultipleHold 的 ParamType／ParamNo 設定列。查詢狀態模式需等公司端交付準確 key／fallback；writer 另需核實 wsSYS.GetERFNo、udWIP.clsWIP.UpdERF_Create 與 iMESWIPReleaseLogHandler.dll 的正式契約。未授予寫入權限，也未開放正式 POST；交接詳 todolist_officepc.md。

### 更新 2026-11-28：WIP WP502 WaitBasis schema

- PPK／SSH 唯讀核對 PostgreSQL 14.24 `ymes`：`YMES.tblwipwaitbasis` 原先在全部使用者 schema 均不存在。依 Oracle source `database/reference/mestest_wip_wp201_additional_source_ddl.sql` 與 CREATE-only `database/reference/mestest_wip_wp201_create.sql` 新增 forward migration `database/migrations/0119_wip_wp502_wait_basis.sql`，只建空表，不匯入／查詢 MES 業務列。
- 套用前 custom-format 備份 `/opt/ymes/backups/ymes-before-wp502-0119-20261128.dump`：940,811 bytes，SHA-256 `6bd87fffc64f90bb7d9d0bd0f267a1e245a71474d2938089986d5b288ce7846c`，mode 600，`pg_restore --list` 成功。Forward／rollback migration SHA-256 `9AB1F1B8448CF11F1C2FE2CB865E3406180EEE5CC46740E55D67084D0E2F0657`／`0EA8DB2FE46FD355B4B13B7B6AE0070E8562E747B01C35368DB015F3FCB33C7C`。
- catalog 回讀確認 30 欄及 source 型別、長度、numeric 精度／scale、NULL/default，`WaitNo` PK 正確，0 rows，owner postgres。`ymes_app` 對新表 SELECT／INSERT／UPDATE／DELETE 全 false；沒有授權 writer 或 SELECT，也沒有修改既有資料。app-browser 已確認三層選單入口、正式頁安全停用和 Close 回首頁。
- Rollback `0119_wip_wp502_wait_basis.rollback.sql` 僅允許預期的空表／30 欄／WaitNo PK，無 CASCADE。遠端 migration 暫存檔已移除，完整備份保留。正式候選查詢與 Set API 仍待公司端來源契約，詳 `todolist_officepc.md`／`docs/modules/WIP/立即等待設定.md`。

### 更新 2026-11-28：WIP WP503 BatchLot schema audit

- PPK／SSH 唯讀核對 PostgreSQL 14.24 YMES.tblwiperfbatchlot 已由既有 migration 0070 建立；六欄、NULL/default、PK (erfno,lotno,opno) 符合可信 Oracle source mestest_qc409_wip_disposition_dependencies_source_ddl.sql 及 CREATE-only mestest_wip_wp503_create.sql。未執行 CREATE-only 或新 migration，未讀取業務列。
- 表 owner postgres；ymes_app SELECT=true、INSERT/UPDATE/DELETE=false，schema CREATE=false。沒有授予寫入權。
- ERFMultipleHold 在既有 YMES system parameter audit 未找到相符設定；ERFBatchHoldGenType、ERFEQPReleaseAlwaysFalse 的實際 key/default、設備歷史 SQL 與 ReleaseLog/adapter 部署契約交公司端補齊。詳 todolist_officepc.md 與 WP503 模組文件。

### 更新 2026-11-28：WIP WP504 Future Hold schema

- PPK／SSH 唯讀核對 PostgreSQL 14.24 資料庫 ymes：所有 user schema 都缺少 TBLWIPFUTUREHOLD、TBLWIPFUTUREHOLDREASON、TBLWIPFUTUREHOLDLOG。依 WP201/WP504 Oracle source DDL、metadata/index 與 PostgreSQL CREATE-only references，forward migration 0120 建立三張空 YMES 表；沒有讀取或修改 MES 業務列。
- FutureHold 13 欄、PK (lotno,moduleno,moduleversion,opno,holdtime,futureholdserial)；FutureHoldReason 8 欄、PK (holditemno,holdtime,lotno,moduleno,moduleversion,opno,futureholdserial)；FutureHoldLog 10 欄、無 PK/unique，只有 LotNo 非唯一 index。catalog 回讀型別、長度、精度/scale、NULL/default、鍵與 index 符合 CREATE-only。三表各 0 rows，owner postgres；ymes_app CRUD 全 false，未授權 table access。
- 套用前 custom-format 備份 /opt/ymes/backups/ymes-before-wp504-0120-20261128.dump：943,577 bytes，SHA-256 6e5fcfae9441f4902488cda7352c54e9a7862af0f74c436bd8c6d2b67376c0b5，mode 600，pg_restore --list 成功。Forward/rollback SHA-256 3BA23D2371177EAFBCAA7599DA12287807A7D7716DBD633C985B053E79402BCB／54E8B692C5A0A45F5175333F724035F7F68C1B17CC9C3ED2FC1F6908D09B56D7。Rollback 有空表/欄位數/主鍵/非唯一索引守門，無 CASCADE；遠端暫存 migration 已移除，備份保留。
- 正式 app-browser 確認 FutureHoldSet 的服務停用保護和 Close；正式 API/最小 app SELECT 與交易尚未交付。家用 TODO 見 WIP WP504，包裝 helper 原始呼叫契約已列在 office TODO 的 WP502 共用來源項目。

### 更新 2026-11-28：WIP WP505 FutureWait schema

- PPK／SSH 唯讀核對 PostgreSQL 14.24 ymes：所有 user schema 均沒有 tblwipfuturewait。依 mestest_wip_wp201_dependency_source_ddl.sql 與 mestest_wip_wp201_create.sql 的七欄來源/reference，migration 0121 只在 YMES 建立空表，沒有查詢或修改 MES 業務列。
- catalog 回讀七欄、型別/長度/numeric precision/scale/NULL、PK (lotno,opno,waittime) 均符合來源；Description 可空，Creator/CreateDate/LotSerial 可空。表 owner postgres、0 rows；ymes_app SELECT/INSERT/UPDATE/DELETE 全 false，schema CREATE=false。
- 套用前 custom-format 備份 /opt/ymes/backups/ymes-before-wp505-0121-20261128.dump：948,825 bytes、SHA-256 8abee3c20c9b277daed3e19d14d04c6257d7b62d672132e074eaabc9aa302b95、mode 600，pg_restore --list 成功。Forward/rollback SHA-256 96979C3C73F5B027BF85D2327A5B71B899B676C79B1D716452E983AE2FD8C982／541AF9334318EF3D3CF175B1D489A515E7708130D4E17358BFF325BCA04AF650。Rollback 僅允許符合來源的空表，無 CASCADE；遠端 migration 暫存檔已移除。
- app-browser 已核正式 FutureWaitSet 的保護狀態及 Close。正式 app SELECT、候選查詢、lookup 和 Set API 尚未交付；詳 WP505 模組文件與 todolist_homepc.md。

### 更新 2026-11-28：WIP WP510 等待單資料正式 schema／唯讀 API

- PPK／SSH 核對正式 PostgreSQL 14.24 `ymes` 的 YMES schema 與 migration history。`tblwipwaitbasis` 沿 WP201 已存在，`tblprsnnodebasis` 沿 PRS104 已存在，兩者各 0 列；`tblwipwaitlotdisposition` 原先不存在。Oracle MESTEST source 為 13 欄、5 個 NOT NULL、無 PK/FK/unique/trigger，僅 WAITNO 非唯一 index。
- Migration 0122 只建立 `YMES.tblwipwaitlotdisposition` 空表與 source index；0123 只授予 `ymes_app` 對 `tblwipwaitbasis` 和 `tblwipwaitlotdisposition` SELECT。Catalog 回讀欄位／型別／nullability／index／grants 正確：兩表各 0 列，app 無 INSERT／UPDATE／DELETE，schema CREATE=false；NodeBasis SELECT 為既有授權。沒有同步 MES 業務資料或建立假資料。
- 0122 前完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp510-0122-20261127.dump`：950,231 bytes，SHA-256 `03499c7fda6b797408aeeedd6ed6014d76e948dc438ffd2d8d24bfa6309ba60d`，mode 600，`pg_restore --list` 成功。0123 前備份 `/opt/ymes/backups/ymes-before-wp510-read-0123-20261127.dump`：951,956 bytes，SHA-256 `288f6bfbfddf9b2541630d11874645eca545dd1086b67af11b29dadbf9181664`，mode 600，`pg_restore --list` 成功。Forward／rollback SHA-256：0122 `0D2E88E7B3894073B632D26C5FCF3500CBF76EAFC485D430DE6BDFEA5C3F2D65`／`05D0F26740BE8E95E26F1731C403686F2F5D9DE5660FD6732550AFD1293D93FD`；0123 `2F72B185B5F3D7115CE1C4FE06BD4F9D237E12B5A903DF858395DA367FA5497F`／`32695EADCEC0D42C6CEA022138E066910AA0B7BB0712767A870633FF955AEAD0`。
- 登入保護 endpoints：`GET /YMES/API/api/wip/wait-basis/waits`、`GET /YMES/API/api/wip/wait-basis/lookups/{opNo|customerNo}`、`GET /YMES/API/api/wip/wait-basis/waits/{waitNo}/dispositions`。SQL 參數化、RepeatableRead／READ ONLY、timeout 2s lock／10s statement；至少一個有效主查詢條件，WaitSource 固定 0；日期採台灣本地 wall-clock 含界；lookup 和主／明細回應有界分頁。系統沒有 WP510 Function claim，API 只有登入保護；不授予寫入。
- Release image：API a1 `sha256:2fddd982909de247ea2203a2bcf7a081d1e5785020a778e3e91a1eb3763e4a65`，rollback 為 WP914 a3 `sha256:e3d978837553ad3ddb6342fd79e19507a6e2d703ebb8d1545e92a60a1ae8a289`；Web a2 `sha256:74aa89c1d172f6716e2b5f2571cc299c2f8bca0d0495889173709736c2e1fb47`，rollback a1 `sha256:8fc788684dd11e3433bef500bba7994b38313d66ef8e29143d2f66cc71391e4d`。API readiness 200／匿名 401、正式 Web 與靜態資產 HTTP 檢查均通過；正式 app-browser Demo session 驗空條件提示、文字／lookup／日期 sentinel 0 筆和 Close。無正式資料列，未驗正向結果或 Wait Info 明細，未建立正式資料。
- 回復順序：先切回 Web/API 各自的 rollback image；DB 若需回復，先執行 0123 rollback 撤權，再在 0122 的空表守門通過時執行 0122 rollback。程式回復不會還原資料庫。完整操作與 UI 限制見 [WP510 模組文件](modules/WIP/等待單資料.md)。

### 更新 2026-11-29：WP913 生產批屬性 migration 0128

- 使用家用電腦 PPK／SSH 連線至正式 `ymes` PostgreSQL 14.24，只查 catalog、欄位／PK 與 ACL，沒有讀取既有業務列。`YMES` schema、批主檔、批／元件屬性表、元件狀態、批屬性定義及 EventLog 均存在；`YMES.tblsyscomponentproperty` 在所有 schema 均缺少。`ymes_app` 原本只有 `tblwiplotbasis` SELECT 與 `tblsyseventlog` INSERT，批／元件屬性操作及所需 lookup 權限尚未授予。
- 套用前以 PostgreSQL 14 `pg_dump -Fc` 製作完整備份 `/opt/ymes/backups/ymes-before-wp913-0128-20261129.dump`，檔案 959,747 bytes，SHA-256 `ac9c228de82c36ece0a94d4e24f74ad20c777fbbf487e61dbb9df90b98273268`；`pg_restore --list` 成功列出 2,613 項。檔案為 `root:root`、權限 `0600`，未下載或複製出主機。
- Migration [0128](../database/migrations/0128_wp913_lot_property_adjust.sql) 由 PostgreSQL 14 superuser 於單一交易套用。只建立 15 欄、`propertyno` 主鍵、source comment 正確的空 `YMES.tblsyscomponentproperty`。套用後獨立 catalog 回讀確認欄位／default／PK 及 0 列；`ymes_app` 對批屬性、元件屬性有 CRUD，對元件狀態、批／元件定義有 SELECT，沒有 schema CREATE 或新定義表 DML；EventLog 保留 INSERT。沒有更動 Oracle 或既有業務列。
- Forward／rollback SQL SHA-256 分別為 `BE838188A9F8DABE6DF0F85F9AFD9B94BF5536B6B736D3D4112E5BE419D8224C`／`B87477EF55387C825A7E7530E1707ED8CB6AE8BE9218517EF0A993D3B86CE9AE`。
- 隔離 `ymes_wp913_d5f26e_qa` 僅使用合成 fixture。Forward migration、寫入流程與 rollback 均在隔離庫驗證；app-browser 完成 36/36 項（401／Demo、查詢、分頁、CRUD、舊值 CAS、null、邊界值、SQL injection 與 LotSerial null）。事件紀錄 17 筆皆以 `ymes` 操作者、含調整原因，`ComputerName` 保持 NULL；測後 rollback、刪除隔離 database／role，並停止 API／tunnel、清除測試頁與臨時檔。
- `.NET 9 Release` 建置 0 warnings／0 errors。正式 UI 尚未接線，交公司端後續完成 Production UI 正向驗收。

### 2026-11-29：WP913 生產批屬性 API-only release

- WP913 API-only release 已部署至正式 `ymes-api`，只更新 API service；正式 Web、master Web 與其他站台服務未重建。先前 API image 保留於主機以供程式回復。本共享紀錄省略主機位址、容器／映像識別碼、檔案雜湊與回復命令等內部運維細節。
- 正式 API health=healthy；`/YMES/API/health/ready` 回 200。未登入的定義查詢／Lot 查詢皆回 401。app-browser Demo session 查詢 `definitions?kind=lot&page=1&pageSize=1` 回空陣列；唯一虛構 sentinel LotNo `HOME-PC-NO-SUCH-WP913-LOT` 回 404「找不到指定生產批」。沒有執行新增／修改／刪除或寫入任何正式業務列；本次 API 部署沒有變更正式 schema／權限。
- 程式 image 回復與資料庫 migration 回復是分開處理。0128 rollback 只可依 migration 所列的空表守門及 rollback SQL執行；本次 API-only release 未執行資料庫 rollback。

### RT801 生產批作業站特性異動查詢 schema／ACL audit

- 家用端以 PPK／SSH 唯讀查 PostgreSQL catalog，確認 `YMES.tblwipcont_attribadjustlog`、`tblwiplotlog_report`、`tblwiplotbasis`、`tblopbasis`、`tblsyselementbasis` 均已存在，欄位與 MESTEST/WP912、WP201 source references 相符；`ymes_app` 對五表均有 SELECT。異動表為來源 8 欄、無 PK／UK/FK，保留單一 `loggroupserial` 非唯一索引。無需新增 table migration 或調整權限。
- `tblopbasis` 上既有 `ymes_app` DML 權限較本 API 需求寬；RT801 Repository 每次查詢仍明確使用 PostgreSQL READ ONLY transaction，未變更既有 ACL。報工表來源沒有 LotNo index；API 將 LotNo 設為必填等號條件、限制每頁與 statement timeout，並以正式負載監測是否需另外增加支援索引。
- 本次 schema／ACL audit 沒有讀取、建立或修改任何 MES 業務列。API SQL／排序、欄位映射、authorization limitation 與公司端接線契約見 [RT801 模組文件](modules/RPT/生產批作業站製程特性值調整記錄_RT801.md)。
- `.NET 9` Release build 成功，編譯 0 errors；NuGet vulnerability metadata 無法連線，留下 1 個 `NU1900` warning。RT801 API-only release 已部署，只更新 `ymes-api`；readiness=200、匿名 endpoint=401、容器 healthy，Web／master Web／其他服務未重建。正式 app-browser Demo session 驗證 Lot 必填／空白／長度、page/pageSize 上限、虛構 Lot 空結果與無所屬報工序號 404；沒有讀有效 Lot 業務列或寫入正式資料。無有效測試資料，409 歧義與 503 故障分支未在正式站觸發。

### 更新 2026-12-01：WP626–WP628 共用 ERP inventory metadata

- 以 Windows PowerShell 5.1＋ODP.NET 對 Oracle MESTEST 唯讀查 `ALL_TABLES`、`ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_TRIGGERS` 與 `DBMS_METADATA.GET_DDL`；查到 `TBLINVFGDINBIN`、`TBLWIPGOODBINSTATE`、`TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN`。未查任何業務資料列，未執行 Oracle DDL/DML。
- 來源 DDL 在 `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`，字典欄位／約束／索引／trigger metadata 在 `mestest_wip_wp626_wp627_wp628_metadata.txt`，PostgreSQL CREATE-only 翻譯在 `mestest_wip_wp626_wp627_wp628_create.sql`。
- 五表只有 PK unique index，未發現 FK 或 trigger。`TBLINVFGDINBIN` 與 SCR FailBin 表目前 DDL 顯示 BIN1–BIN8；實際 BinNo／BinOrder 應用邏輯仍依 `TBLSYSBIN` 與 WinForms/Core 核實。家用端先比對 live schema／migration，不要直接執行 CREATE-only。
- 本次連線使用者在對話提供的 MESTEST 資訊；沒有把憑證存入 repository、檔案或輸出。

### 更新 2026-12-01：WPP05–WPP07 共用 MAP／template metadata

- 使用 Windows PowerShell 5.1＋`Oracle.ManagedDataAccess` 對 Oracle MESTEST 唯讀查詢資料字典與 `DBMS_METADATA.GET_DDL`，取得 `TBL_PWIPGOLDENMAPFILESTATE`、`TBL_PWIPBUMPMAPFILESTATE`、`TBL_PWIPBUMPMAPMERGESTATE`、`TBL_PWIPBUMPMAPMERGELOG`、`TBL_PWIPBUMPMAPFILELOG`、`TBL_BSYSMAPTEMPLATEBASIS`、`TBL_BSYSMAPTEMPLATEDETAIL`、`TBL_BSYSMAPTEMPLATEDETAILB` 共 8 表／104 欄。未查業務資料列，未執行 Oracle DDL／DML。
- Oracle DDL、欄位／constraint／index／trigger metadata、PostgreSQL CREATE-only 分別在 `database/reference/mestest_wip_wpp07_bump_map_source_ddl.sql`、`mestest_wip_wpp07_bump_map_metadata.txt`、`mestest_wip_wpp07_bump_map_create.sql`。各表只有 PK unique index，未見 FK／trigger；原始 Oracle DDL 的 `MERGEMAPMODE`、`DATASTAMP` 含 `DEFAULT 0`，CREATE-only 已保留。
- MESTEST 的 `VARCHAR2` 使用 BYTE 長度語意；CREATE-only 的 PostgreSQL `varchar(n)` 為字元長度，家用端依 live schema 與目標 encoding 核實相容性。WPP05 `TBL_PWIPGOLDENMAPFILELOG` 的 DDL／metadata 已在 2026-12-01 補入 `database/reference/mestest_wip_wpp05_golden_map_log_*`；此前 2026-11-22 的 WPP06 PostgreSQL 缺表查詢是歷史快照，家用端實作前重查目前 catalog／migration。
- 查詢只使用本對話提供的連線資訊，未把憑證保存至 repo、檔案或輸出。桌機未連 YMES PostgreSQL、未實作 API/schema、未 SSH／部署。

### 更新 2026-12-01：WP213 lot-serial BYTE 長度語意

- 使用 Windows PowerShell 5.1＋ODP.NET 對 Oracle MESTEST 唯讀查 `ALL_TAB_COLUMNS` 與 `NLS_DATABASE_PARAMETERS`，只查 `TBLWIPMERGECONTENT_BIN` 的兩個欄位定義及資料庫字元集；`FROMLOTSERIAL`、`TOLOTSERIAL` 都回 `VARCHAR2`、DATA_LENGTH／CHAR_LENGTH 55、`CHAR_USED=B`，`NLS_CHARACTERSET=AL32UTF8`（`NLS_NCHAR_CHARACTERSET=AL16UTF16`）。沒有查業務資料列或執行 DDL／DML。
- metadata 記錄已更新於 `database/reference/mestest_wip_wp213_metadata.txt`。PostgreSQL CREATE-only `mestest_wip_wp213_create.sql` 加入 `octet_length(...) <= 55` 參考限制，使用前先確認 YMES PostgreSQL encoding；Oracle 對空字串視為 NULL 的差異由家用端 writer 正規化。公司端未連 YMES PostgreSQL、未建立正式 migration／API。

### 更新 2026-12-01：WPP05 Golden MAP File Log

- PowerShell 5.1＋ODP.NET 唯讀確認 MESTEST owner 下 `TBL_PWIPGOLDENMAPFILESTATE`、`TBL_PWIPGOLDENMAPFILELOG` 均存在；`ALL_SYNONYMS` 沒有同名 synonym 或指向這兩張表的 synonym。Log 有 8 欄、均 NOT NULL，PK `(PRODUCTNO, PRODUCTVERSION, UPLOADDATE)`，唯一 table index 是 PK index；沒有 FK／trigger／comments／column defaults。六個 `VARCHAR2` 都是 BYTE 語意，資料庫字元集為 AL32UTF8。
- Oracle Log source DDL／metadata 與 PostgreSQL CREATE-only reference 分別在 `database/reference/mestest_wip_wpp05_golden_map_log_source_ddl.sql`、`mestest_wip_wpp05_golden_map_log_metadata.txt`、`mestest_wip_wpp05_golden_map_log_create.sql`。CREATE-only byte checks 僅在核對目標 UTF-8 encoding 與 live schema 後供家用端評估；公司端未連 YMES PostgreSQL、未建立正式 migration／API，沒有查業務資料或執行 Oracle DDL／DML。


### 2026-12-03：QC218 產品原因對應表正式建立

- 2026-12-03，依預檢、新建備份、單次 forward 與獨立 postcheck 的執行回報，正式 `YMES.tblqcitemprdreasonmap` 已建立 7 欄與 PK `(qcitemno, productno, reasonno)`；單一交易內對 `ymes_app` 授表級 `DELETE` 與僅 `qcitemno` 欄級 `SELECT`。不重建既有表、沒有回填資料；沒有執行正式 QC215 DML，不能由此宣稱正式匯入驗收完成。
- 這兩項權限授予共用資料庫角色：表級 `DELETE` 可刪該表任意列，欄級 `SELECT` 可讀所有列的 `qcitemno`，不是 endpoint、function 或列級範圍隔離。正式 QC218 API、資料範圍授權及來源 BYTE／CHAR、charset、trigger inventory、部署版本與 Oracle DATE 秒精度差異仍待核。
- 實際送出的 SQL 原始 bytes 保存為 [0176 migration](../database/migrations/0176_qc218_product_reason_map.sql)，SHA-256 `e61da420dee37c85cadf1af14a466c25b2bb24794f953c5df38f806346b7d2fb`；檔首「not yet deployed」是原始送出前註解，正式結果以本紀錄為準，不修改歷史 bytes。對應 [rollback](../database/migrations/0176_qc218_product_reason_map.rollback.sql) SHA-256 `c8cd2bb8171dc89da251dee61d97ccaf9a1ec07781f411042bfa1b0ab8ac464a` 固定拒絕自動回滾；若需回復，須另審資料、依賴與流量，不能自動 DROP／REVOKE 或直接重跑。
- 本次套用前的新備份 `/opt/ymes/backups/ymes-before-qc218-product-reason-nW73i3lf.dump`，大小 1,138,603 bytes，SHA-256 `4209a9a990254beb5db531a64b8c231dc8daaf952ed2ae489d6b47113367752f`；僅備份 `YMES` schema，已完整解碼與 hash 驗證，**未做還原演練**，亦非 cluster/global roles 完整備份。套用與 postcheck 成功、前後四個 container ID／health 及 API image／DLL 不變。
- 正式候選的相同 SQL 僅替換三項目標身分後在 disposable PostgreSQL 14 做正反向驗證並清理；包含 role graph、ACL、alias、default ACL 交易回滾及 QC215 所需 `DELETE` + `SELECT(qcitemno)` 合成驗證。這不是正式資料、完整 runner 或備份還原測試。

- 正式 app-browser 使用既有登入進入「品質資料 → 品管設定 → 計數品管項目匯入」，頁面與按鈕可載入；未上傳檔案、未執行正式 QC215 DML，因此未驗正式匯入成功或資料變更。

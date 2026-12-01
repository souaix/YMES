# 入庫至 TipTopICD ERP（WP626）

相關 Oracle 五表及 PostgreSQL 0142 建表與驗證範圍，見 [WP ERP 庫存資料表](WP_ERP庫存資料表.md)；四張新表已在正式庫建立，未授予 app 權限。

## 來源與範圍

- FunctionNo：`FGDSTOCKIN_TTICD`；清冊原生 MenuItem 欄為「未掛入 MenuItem」，DEV fallback 不表示正式選單或 ACL 已開放。
- Form／Designer：`STD/MESWin/WIP/WP_Inventory_FGDStockIN_TTICD/frmInventory_FGDStockIN_TTICD.vb` 與 `.designer.vb`。
- ERP 呼叫：Form 以 `wsERP_TP`／`wsERP_TP_RPC.TIPTOPServiceGateWay.CreateStockInData` 直連 TipTopICD；GP 3.X 使用 RPC reference。ERP 建單不是 YMES 正式 API。
- MES Service：`STD/MESEAI/EAIws/wsMES.asmx.cs` 的 `LoadWIPInventory_SEMIbyMO_TP`、`ChkmesStockIn_Lot`、`updateINVBookingFlag`、`MOStockIn_TP`。
- Core：`STD/MESEAI/EAItc/clsWIP.cs` 的上述檢核／預約和 `STD/MESEAI/EAItc/clsINV.cs` 的 `MOStockIn_TP`、`MOStockIn_TP_Component`；另經 `clsLot`／WIP helpers 更新結批、產品作業與 release log。

## Form 操作與 ERP 請求

1. Load 以 `getMFGDocument_TTICD(ReferenceType="A")` 讀取 Sheet Type（`smyslip`），載入目的庫；MO 可多選，Reference Lot Enter 會查 Lot 再帶出 MO 待入庫庫存。畫面可在兩個 Grid 間 Select／UnSelect、Select All／Clear、掃描 MES LotNo／OrgLotNo，並編輯每列 `InInvNum`。
2. Confirm 必填 Sheet Type、MO、目的庫及至少一筆 Lot；逐列驗證 `0 < InInvNum <= Qty`。部分入庫時再查 WIP Component、Scrap Component 與 Good Bin；任一存在就拒絕部分入庫，因 UI 無法指定要入庫的 Component／Bin 子列。Locator 可留空。
3. ERP request 使用 `status=N`，主檔 `sfu_file` 帶 Sheet Type 至 `sfu01`、日期至 `sfu02`；明細 `sfv_file` 帶項次、ERPNo（空時回退 ProductNo）、ERP Warehouse、Locator、OrgLotNo 或 MES LotNo、MO 與數量。`OrgLotNoToERP=1` 選 OrgLotNo；包裝批 `PackingLevel` 非空時 ERP Qty 使用 `SysQty`，否則使用輸入的 `InInvNum`。`TPERPProcessCost != 1` 才附加 EMP／EQP 實際及標準工時欄位。
4. ERP response code 僅 `0` 視為成功，response `sfu01` 傳為 MES FGDInNo。Form 接著呼叫 `MOStockIn_TP`，並明確傳 `ERPName=TipTopICD`。MES 失敗會嘗試 `UndoCreateStockInData`（`status=Y`、`sfumodu=tiptopicd`）；Confirm `finally` 會對失敗操作呼叫 `updateINVBookingFlag`。

## Service／Core 行為與差異

- `LoadWIPInventory_SEMIbyMO_TP` 取得 MO、Lot、來源庫、Qty、產品／版本、ERPNo、OrgLotNo、PackingLevel、SysQty、BookingFlag 與工時；Form 顯示 Qty>0 且 BookingFlag=0 的候選列。
- `ChkmesStockIn_Lot` 在 ERP 建單前重查 MO／來源 Inventory／Lot／`BookingFlag=0`。只有 `AllIn=true` 的 Lot 設 BookingFlag=1 並檢查更新筆數；部分入庫沒有 reservation。失敗回復只處理已設為 1 的整批列。
- `MOStockIn_TP` 建立 `TBLINVFGDINBASIS`（State=2、Source=1、ERPNo、FromInventoryNo）及 `TBLINVFGDINDETAIL`；扣減 `TBLINVWIPINVENTORY_SEMI`，更新 `TBLWIPLOTSTATE.CurQty/SysQty`，新增或累加 `TBLINVFGDINVENTORY`。視剩餘數量執行 CloseLot、產品／作業變更及 Lot release log action 13。
- `MOStockIn_TP_Component` 將可入庫 Component 明細搬至 `TBLINVFGDINCOMPONENT`／`TBLINVFGDINVENTORYCOMPONENT`，並清除相應 WIP Component／State。
- ERP 成功與 MES 寫入跨兩個系統，無共同交易。Core 將多句 SQL 收集後呼叫 `ExecuteSQLNoneQuery_UPD`；可見 transaction 範例已註解，helper 實際原子性／rowcount 需家用端確認。ERP Undo 失敗時舊 Form 仍可能把 BookingFlag 釋回 0，形成 ERP 留單及重送風險。
- **Good Bin 缺口：**Form 會查 Good Bin 並禁止部分入庫，但 active `clsINV.MOStockIn_TP`／`MOStockIn_TP_Component` 沒有找到 Good Bin／`TBLINVFGDINBIN` 的入庫更新語句。完整入庫的 Bin 落點不可按其他 ERP 路徑推定。2026-12-01 已用 Windows PowerShell 5.1＋ODP.NET 唯讀取得 `TBLINVFGDINBIN` 與 `TBLWIPGOODBINSTATE` DDL／metadata；來源欄位為 `BIN1`–`BIN8`，Core 實際轉移規則仍需家用端核實。
- `btnGetStockInNo_Click` 把 `getReferenceNo()` 回傳值寫入單號欄；該函式實際只載入 Sheet Type 並回傳 `success`／`fail`。本次保留此來源行為並在規格記錄，ERP 單號實際取自成功 response 的 `sfu01`。

## Oracle DDL／CREATE-only 參照

- FGD 單頭／Lot／Component 與庫存 Component 沿用 `database/reference/mestest_wip_wp605_source_ddl.sql`、`mestest_wip_wp605_create.sql`；FGD inventory、WIP 半成品庫存、Lot／Component 參照既有 WP201 references。未新增直接資料表，故不另造 CREATE-only。
- 本次僅唯讀查 Oracle metadata，未查業務資料列、未執行 Oracle DDL／DML，也未連 YMES PostgreSQL。DDL／metadata 與 CREATE-only handoff：`database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`、`mestest_wip_wp626_wp627_wp628_metadata.txt`、`mestest_wip_wp626_wp627_wp628_create.sql`。家用端須先比對 live PostgreSQL schema／migration，不能直接套用 CREATE-only。

## Vue DEV 頁

- Route：`/YMES/WIP/FgdStockInTipTopIcd`，對應 `FGDSTOCKIN_TTICD`。使用獨立合成 MO、庫房、Lot、PackingLevel、BookingFlag、Component／Good Bin 資料。
- 支援 MO／參考 Lot 查詢、Lot／OrgLot 掃描、雙清單移動、全選／清除、數量編輯、部分入庫檢核、ERP Qty／工時參數呈現，以及 ERP fail、MES fail／Undo 成功與失敗的流程模擬。
- 只在 DEV 假資料下操作；不呼叫 TipTop SOAP、MES Service、資料庫或正式 API。

## 家用端 API／schema handoff

- Query API 應依 Function ACL 取得 MO 與可入庫 WIP Lot；server 重查來源庫、Qty、BookingFlag、Component／Good Bin、Pack／SysQty 與產品資料。寫入 command 不信任瀏覽器傳來的身份、數量或庫存狀態。
- 對外 ERP 單採持久化 intent／冪等 key；Create timeout／unknown outcome 先查 ERP，不能盲目重送。MES 本地單頭、detail、FGD inventory、WIP／Lot／Component／release log 需單一交易與 affected-row 條件；ERP Undo 結果需持久化並有人工對帳／恢復流程。
- 裁定整批 Good Bin 對 TipTopICD 的實際轉移規則；Oracle 欄位 DDL 已交付。核實包裝批 ERP `SysQty` 與 MES `InInvNum` 的單位差異。家用端先比對 live schema／migration，再負責正式 API 與整合驗收；公司端未實作或驗收正式 API/schema。

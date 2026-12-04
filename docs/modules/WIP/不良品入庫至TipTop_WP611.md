# SCRAPSTOCKIN_TP 不良品入庫至 TipTop ERP（WP611）

## 2026-12-04 MESTEST 指定範圍 metadata 補查

- 以下僅為 MESTEST 可見範圍中各連結標示的查詢項目；未讀業務列，未執行 DDL／DML，本批未取 table DDL。部署版一致性及未列出的結構、行為、交易和授權契約仍待核；歷史缺件敘述記錄當時狀態。
- `TBLQCREASONBASIS`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONBASIS_columns_metadata.json)。
- `TBLWIPLOTLOG_REPORT`：[索引](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLOTLOG_REPORT_indexes_metadata.json)。


## 來源與範圍

- 功能清冊 FunctionNo：`SCRAPSTOCKIN_TP`、FunctionKey：`WP611`；清冊分類為「未掛入 MenuItem」。Vue DEV fallback 有測試入口，不代表正式選單或授權已新增。
- WinForms：`STD/MESWin/WIP/WP_Inventory_ScrapStockIN_TP/frmInventory_ScrapStockIN_TP.vb` 與 `frmInventory_ScrapStockIN_TP.designer.vb`。
- TipTop ERP：Form 直接使用 `wsERP_TP.TIPTOPServiceGateWay.CreateStockInData`；GP 3.X 走 RPC proxy。MES EAI：`STD/MESEAI/EAIws/wsMES.asmx.cs`；Core：`STD/MESEAI/EAItc/clsWIP.cs`、`clsINV.cs` 與 `clsLot.CloseLot`。
- 此項是跨 ERP/MES 的入庫寫入功能。公司端只交付 Vue DEV 與 handoff，不接生產 API、不呼叫 ERP/EAI、不連 PostgreSQL。

## WinForms 畫面與流程

1. Form Load 以 `getReferenceNo()` 呼叫 TipTop `getMFGDocument_TP`，`ReferenceType="A"` 載入入庫單別；讀取失敗時停用工單、庫房、儲位及 Confirm。庫房與儲位透過 MES 主檔服務載入。
2. 支援多選 MO。候選工單由 `loadWIP_SEMI_MO_TP(blnScrap=True)` 取得。載入不良庫存時呼叫 `LoadWIPInventory_SEMIbyMO_TP`，清單分為 Source 0 Lot Scrap、Source 1 Component Scrap、Source 2 Fail Bin；只可挑 `Qty>0` 且 `BookingFlag=0` 的列。
3. ReferenceLotNo Enter 會把 LotNo 傳給 `wsWIP.LoadLotBasisJoinState`，取回 LotState 第一筆的 MONo，再載入該 MO 的全部可用不良列（不是只載該 Lot）。刷 LotNo 可選取或取消選取；雙 Grid 可用上下箭頭、全選及取消全選移動資料。Confirm 對整個 LotSerial 入庫，沒有部分數量欄位。
4. 目的 InventoryNo 必填；LocatorNo 可空。系統參數 `TPERPCANCHOOSEFGDINV=0` 時只列 InventoryType 3，否則列 3 與 6。傳 ERP 前以 Inventory Property `ERPInventoryNo` 對照 ERP 倉庫號。Locator 會作為 ERP 倉庫位置欄位。
5. Confirm 先檢查單別、MO、目的庫與已選列，呼叫 `ChkmesStockIn_Lot` 防止重複過帳並預約來源，再讀 `TPERPProcessCost`。TipTop 呼叫 `CreateStockInData`，`auto="N"`；detail 包含單別對應、物料／ERP No、目的倉庫、Locator、原始或 MES Lot、Qty、MONo。若 `TPERPProcessCost!="1"`，另傳 `RESEMP`、`STDEMP`、`STDEQP`、`RESEQP` 至 `ccj05`、`ccj07`、`ccj071`、`ccj051`。ERP 只有 code 0 被 Form 正規化為成功。
6. ERP 成功回傳 `sfu01` 單號後，Form 呼叫 MES `MOStockIn_Scrap_TP`。MES 成功才清畫面；MES 失敗時呼叫 TipTop `UndoCreateStockInData`。任一失敗會在 Finally 嘗試將來源 BookingFlag 釋放；若 ERP 取消本身失敗，仍可能留下 ERP/MES 不一致，須能查核及人工補償。
7. 原 Form 清除 MONo 後以空值呼叫 `funLoadSEMIInventory` 重新載入，可能顯示空清單；DEV 保留明確的交易結果與重置操作，不假裝實際刷新資料。

## Service／Core 與直接資料表

- `wsMES.LoadWIPInventory_SEMIbyMO_TP`、`loadWIP_SEMI_MO_TP` 轉呼叫 `clsWIP` 對應查詢；`ChkmesStockIn_Lot` 預約及 `updateINVBookingFlag` 釋放會跨 Source 0／1／2 不良來源表查 LotSerial。舊程式列傳 `AllIn=True`；正式 API 應鎖定精確來源鍵，避免相同 LotSerial 跨來源誤鎖或誤解鎖。
- `wsMES.MOStockIn_Scrap_TP` 解析入庫列並呼叫 `clsINV.MOStockIn_Scrap_TP`。Core 建立 `TBLINVSCRINBASIS`、`TBLINVSCRINDETAIL`；累加或新增 `TBLINVSCRINVENTORY`，依 Source 刪除 `TBLINVWIP_SCRAP`，或透過 Component／FailBin helper 搬移 `TBLINVWIP_COMPONENTSCRAP`、`TBLINVWIP_FAILBIN` 及目的明細；更新 `TBLWIPREVERSEHISTORY.CommitState`，必要時呼叫 `clsLot.CloseLot`。
- Core 附近註解寫 TipTop 不執行 CloseLot，但可執行程式碼在 `WIPInventory_Check` 為 true 時會呼叫 `CloseLot`；家用端需確認應採用的正式語義。Core 組合多筆 SQL 後呼叫 `ExecuteSQLNoneQuery_UPD`，明示的交易／Commit 範例已註解；helper 是否涵蓋全部寫入的原子交易尚未核實。
- 查詢也涉及 `TBLWIPLOTBASIS`、`TBLWIPLOTSTATE`、`TBLWIPLOTLOG_REPORT`、`TBLWIPCONT_RESOURCE`、`TBLWIPCONT_ERROR`、`TBLQCREASONBASIS`、產品主檔／屬性與 `TBLSYSBIN`。Fail Bin 欄位依 Bin 主檔定義，不可把 DEV 假 Bin 當固定 schema。

## Oracle DDL／metadata

- 2026-12-01 已以 Windows PowerShell 5.1＋ODP.NET 唯讀取得 `TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN` 的 DDL／欄位／PK／索引／trigger metadata。Bin 欄位為 `BIN1`–`BIN8`，使用哪個欄仍由 `TBLSYSBIN` 的設定與來源決定；共用 Oracle source DDL、metadata、PostgreSQL CREATE-only 分別見 `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`、`mestest_wip_wp626_wp627_wp628_metadata.txt`、`mestest_wip_wp626_wp627_wp628_create.sql`。只查結構，未查業務資料列或執行 DDL／DML。
- 上述三表也供 IV601、WP622、WP619 handoff 共用；2026-12-01 已一併補交，家用端先比對 live schema／migration。其他支援表沿用既有模組 references，不重複臆造 DDL。

## Vue DEV 頁

- 路由：`/YMES/WIP/ScrapStockInTipTop`；只有 `import.meta.env.DEV && developmentPreview` 使用合成資料及互動。正式環境不建立假資料、不呼叫 ERP、MES 或資料庫。
- 支援多 MO、ReferenceLotNo、Source 0／1／2 雙清單移動、全量 LotSerial、掃描選取／取消、原因／Component／Fail Bin 詳情、Inventory Type 參數、Locator 與 TPERPProcessCost 顯示。
- Confirm 可模擬 ERP 失敗、ERP/MES 成功、MES 失敗後 TipTop 取消成功或失敗；交易歷程顯示來源數、數量、ERP payload 摘要、ERP/MES 與補償結果。這些操作只改 Vue 記憶體。
- 功能清冊仍標示未掛入 MenuItem；DEV fallback 入口不代表原生正式選單有此功能。

## 家用端 API／schema handoff

- 三張 SCR inventory 目的表的 Oracle source DDL／metadata 及 PostgreSQL CREATE-only 已於 2026-12-01 唯讀補交，見 `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`、`mestest_wip_wp626_wp627_wp628_metadata.txt`、`mestest_wip_wp626_wp627_wp628_create.sql`。家用端先對照 PostgreSQL live schema／migration；動態 Bin 欄位仍須依 `TBLSYSBIN` 核實實際 mapping，不得照 Vue 假資料推測。
- 讀取 API 應回傳具權限的 MO、Source 0／1／2 不良列、Reason、Component、FailBin、Inventory/Locator 與 ERP 對照。寫入 command 由伺服器重查 MO／LotSerial／Source／Qty／BookingFlag／目的庫型別與 ERP mapping，不信任瀏覽器傳量。
- ERP Create、MES 入庫與取消是跨系統流程，採冪等 request ID、明確狀態機、ERP timeout unknown-outcome 對帳、來源精確預約、原子 MES 庫存／SCRIN／ReverseHistory 更新及可恢復補償紀錄。MES 失敗且 ERP Undo 失敗時不得只釋放鎖後丟失差異。
- 正式端需決定 CloseLot 的一致規則，並修正舊程式查詢／刷新及跨來源 booking 語義；以整個 LotSerial 為單位，不接受任意部分數量。
- 公司桌機未連 PostgreSQL、未建立 schema/migration、未實作或驗收正式 API，未部署。

# 不良品入庫至 TipTopICD ERP（WP627）

相關 Oracle 五表及 PostgreSQL 0142 建表與驗證範圍，見 [WP ERP 庫存資料表](WP_ERP庫存資料表.md)；四張新表已在正式庫建立，未授予 app 權限。

## 來源與範圍

- FunctionNo：`SCRAPSTOCKIN_TTICD`；清冊原生 MenuItem 欄為「未掛入 MenuItem」。DEV fallback 入口不代表正式選單或 ACL 已開放。
- Form／Designer：`STD/MESWin/WIP/WP_Inventory_ScrapStockIN_TTICD/frmInventory_ScrapStockIN_TTICD.vb` 與 `.designer.vb`。
- ERP：Form 直接透過 `wsERP_TP`／`wsERP_TP_RPC.TIPTOPServiceGateWay.CreateStockInData` 建 TipTopICD 單，GP 3.X 使用 RPC reference；MES EAI 為 `STD/MESEAI/EAIws/wsMES.asmx.cs`，Core 為 `STD/MESEAI/EAItc/clsWIP.cs`、`clsINV.cs`。
- 本功能與 WP611「TipTop ERP」共用 EAI/Core method，但有獨立 TTICD Form／FunctionKey；Form 將 `Source` 明確傳到 `MOStockIn_Scrap_TP`。

## Form 操作流程

1. Load 呼叫 `getMFGDocument_TTICD(ReferenceType="A")` 取得 Sheet Type；載入 Inventory 主檔。MO picker 使用 `loadWIP_SEMI_MO_TP(blnScrap=True)`，候選不良資料由 `LoadWIPInventory_SEMIbyMO_TP` 取得。
2. 支援多 MO、Reference Lot Enter、LotNo 刷碼、雙 Grid 上下移動與全選／清空。Reference Lot 查 `LoadLotBasisJoinState` 後取 LotState 第一筆 MONo，再載入該 MO 的全部可入庫不良列。候選僅顯示 Qty>0 且 BookingFlag=0。
3. Source 0 是 Lot Scrap，Source 1 是 Component Scrap，Source 2 是 Fail Bin。畫面以 LotSerial 為過帳單位，不提供部分數量欄；可展開檢視錯誤原因、Component Good/Scrap Qty 與 Bin Qty。
4. 目的 Inventory 必填；`TPERPCANCHOOSEFGDINV=0` 時只允許 InventoryType=3，否則允許 3 或 6。ERP 倉庫號由目的庫 `ERPInventoryNo` property 映射，Locator 可留空。
5. Confirm 先檢查 Sheet Type、MO、目的庫與已選列，再以 `ChkmesStockIn_Lot` 重查並預約來源。各列 `AllIn=True`、`blnScrap=True`，之後讀 `TPERPProcessCost` 並呼叫 TipTopICD `CreateStockInData(status=N)`。Detail 帶 ERPNo（空時 ProductNo）、ERP Warehouse、Locator、OrgLotNo 或 MES LotNo、Qty、MO；`TPERPProcessCost != 1` 才帶工時／機時欄。
6. ERP 僅 response code `0` 視為成功；回傳 `sfu01` 後呼叫 `MOStockIn_Scrap_TP`。MES 失敗會嘗試 `UndoCreateStockInData(status=Y, sfumodu=tiptopicd)`。Confirm finally 對失敗結果呼叫 `updateINVBookingFlag`。舊 Form 成功後清空 MO，再以空 MO 重新載入，可能顯示空清單。
7. `btnGetStockInNo_Click` 將 `getReferenceNo()` 的回傳字串寫入 SCRInNo；該函式其實是載入 Sheet Type 並回傳 `success/fail`。ERP 單號實際取自 Create response 的 `sfu01`；此按鈕行為保留記錄於 DEV／規格。

## Service／Core 行為

- `wsMES.MOStockIn_Scrap_TP` 解析 `SCRINNo`、MONo、目的 Inventory，以及 LotNo／Qty／Source／Unit／來源 Inventory／LotSerial／OPNo／BaseLotNo 等欄位，再呼叫 `clsINV.MOStockIn_Scrap_TP`。
- `ChkmesStockIn_Lot(blnScrap=True)` 依 LotSerial 尋找 Lot Scrap、Component Scrap、Fail Bin 來源；`AllIn=True` 時將來源 BookingFlag 設為 1。`updateINVBookingFlag` 以同一 LotSerial 將仍為 1 的來源列釋放。該 reservation 查核跨來源資料表，正式端需用 Source＋來源庫＋LotSerial 鎖定精確列，避免不同來源同鍵時誤鎖／誤釋。
- Core 建立 `TBLINVSCRINBASIS`（State=2、ERPNo、FromInventoryNo=`N/A`）及 `TBLINVSCRINDETAIL`（含 Source、FromInventoryNo、LossQty）。它累加／新增 `TBLINVSCRINVENTORY`，再按 Source：0 刪除 `TBLINVWIP_SCRAP`；1 由 `MOStockIn_Scrap_TP_Component` 搬移 `TBLINVWIP_COMPONENTSCRAP` 至 SCRIN Component／Inventory Component；2 由 `MOStockIn_Scrap_TP_FailBin` 依 `TBLSYSBIN` 動態欄位搬移 FailBin 到 SCRIN FailBin／Inventory FailBin。
- Core 更新 `TBLWIPREVERSEHISTORY.CommitState=1` 與描述，表示不良入庫後不可還原。程式註解稱 TipTop 不執行 CloseLot，但實際程式在 `WIPInventory_Check` 條件成立時仍可呼叫 `clsLot.CloseLot`；家用端須裁定正式語義。
- Core 收集多筆 SQL 後呼叫 `ExecuteSQLNoneQuery_UPD`；交易／Commit 範例已註解，helper 是否將單頭、明細、庫存、來源刪除、Component／Bin 與 reverse history 納入同一原子交易尚未證實。ERP Undo 失敗時舊 Form 仍釋放 BookingFlag，可能讓 ERP／MES 差異在重送時擴大。

## Oracle DDL／metadata handoff

- 已有 WP603 Oracle source DDL／PostgreSQL CREATE-only：`TBLINVWIP_COMPONENTSCRAP`、`TBLINVWIP_FAILBIN`、`TBLWIPCONT_ERROR`、`TBLINVSCRINBASIS`、`TBLINVSCRINDETAIL`、`TBLINVSCRINCOMPONENT`、`TBLINVSCRINFAILBIN` 等；`TBLINVWIP_SCRAP` 沿用 WP201 additional references，`TBLWIPREVERSEHISTORY` 沿用 WP215 references。
- 2026-12-01 已用 Windows PowerShell 5.1＋ODP.NET 唯讀取得三張目的表的 MESTEST DDL、欄位、PK／索引及 trigger metadata；Bin 欄位為 `BIN1`–`BIN8`，source table `TBLSYSBIN` 仍決定應用的 BinNo／BinOrder 語義。Oracle source DDL／metadata 與 PostgreSQL CREATE-only handoff 見 `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`、`mestest_wip_wp626_wp627_wp628_metadata.txt`、`mestest_wip_wp626_wp627_wp628_create.sql`。僅查結構，未讀業務資料列或執行 DDL／DML；未連 YMES PostgreSQL。
- 五張表在 Oracle metadata 中只有 primary-key unique index，沒有 foreign key 或 trigger。家用端先核對 live PostgreSQL schema／migration，沿用已有物件，不可把 CREATE-only 當 migration 直接執行。

## Vue DEV 頁

- Route：`/YMES/WIP/ScrapStockInTipTopIcd`，FunctionKey `SCRAPSTOCKIN_TTICD`。獨立合成 MO、LotSerial、Source、BookingFlag、錯誤原因、Component、Fail Bin、Inventory 與 ERP mapping。
- 支援多 MO／Reference Lot、Source 0/1/2 雙清單移動、掃碼選取／取消、全量 LotSerial、細項檢視、庫房類別／Locator、`TPERPProcessCost` 與 ERP／MES／Undo 成敗歷程模擬。
- 只在 DEV 假資料下操作，不呼叫 TipTop SOAP、MES EAI、資料庫或正式 API。

## 家用端 API／schema handoff

- 先對照 PostgreSQL live schema／migration 與 WP603／WP215 source DDL，以及本次補交的三張 SCR inventory Oracle source DDL／metadata／CREATE-only；只為 live 缺少的物件新增必要 migration。動態 Bin 欄位的應用映射依 `TBLSYSBIN` 核實，禁止從 Core SQL 或 Vue fixture 推造映射。
- Read API 依 Function ACL 提供可用 MO、Source 0/1/2 不良列、錯誤原因、Component、FailBin、Inventory／Locator 與 ERP mapping。寫入 command 在 server 重查 Source、Inventory、LotSerial、Qty、BookingFlag 與 destination，不接受 browser 提交的身份或庫存狀態。
- 建立持久化 operation ID 與 ERP Create／MES transaction／ERP Undo 狀態機；處理 timeout unknown outcome、MES exception、Undo 失敗及人工對帳。MES 多表更新使用交易、參數化 SQL 與精確 affected-row；reservation 依 Source＋InventoryNo＋LotSerial 鎖定。
- 裁定 TipTopICD `CloseLot` 條件與 Source 同鍵行為；不提供部分 LotSerial 數量。家用端負責 live schema、migration、正式 API 與整合驗收；公司端未連 PostgreSQL、未實作或驗收正式 API/schema。

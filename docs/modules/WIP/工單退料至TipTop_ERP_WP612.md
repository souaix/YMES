# 工單退料至 TipTop ERP（WP612）

## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLOEMOMATERIALTOERPLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOMATERIALTOERPLOG_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 來源與範圍

- 功能清冊 FunctionNo：`MOMATERIALRETURNERP_TP`、FunctionKey：`WP612`；清冊分類為「未掛入 MenuItem」。Vue fallback 入口只供 DEV 預覽，不代表正式選單或授權已開放。
- WinForms：`STD/MESWin/WIP/WP_MOMaterialReturnERP_TP/frmMOMaterialReturnERP_TP.vb` 與 `frmMOMaterialReturnERP_TP.designer.vb`。
- TipTop ERP：Form 直接呼叫 `wsERP_TP.TIPTOPServiceGateWay.CreateIssueReturnData`；GP 3.X 使用 RPC proxy。MES Service：`STD/MESEAI/EAIws/wsMES.asmx.cs` 的 `LoadMOMaterialState`、`MOIssueReturn`；Core：`STD/MESEAI/EAItc/clsOE.cs` 的 `loadMOMaterialState`、`MOIssueReturn`。
- 公司端只交付 Vue DEV 與 API／schema handoff；不呼叫 TipTop、MES EAI 或資料庫，不實作正式 API。

## WinForms 畫面與流程

1. Load 以 TipTop `getMFGDocument_TP(ReferenceType="4")` 讀退料單別並預設第一筆；失敗時停用 MO、庫房、儲位及 Confirm。MO picker 呼叫 `wsOE.LoadMOBasis`，送入 MOState `0|1|2|3|6`。原生未過濾 `UnReleaseLotQty>0`（相關 RowFilter 註解掉）。單選一筆 MO。
2. 以 `wsMES.LoadMOMaterialState` 載入該 MO 的工單用料，或在初始空 MO 時載空結果。兩個 Grid 名稱為 Material State／Material Selected；顯示 MaterialNo、MaterialLotNo、UnitNo、Qty、MaterialType、InputDate、OPNo。ERPNo、ERPUnitNo、ReturnQty、MaterialLevel 及替代料鍵不在 Grid 欄位中顯示。
3. 來源與已選 Grid 可雙擊移動；Select All 將全部可用列移入，Clear 全部移回。程式以 MaterialNo＋MaterialLotNo 移動列，若同料／同批有多個 SubstituteMaterialNo，會一起移動。Ref. Lot No、LotNo 掃描欄與 Select／UnSelect radio 在 Designer 中皆為隱藏控制項，非目前畫面操作。
4. InventoryNo 必填，來源主檔固定查 InventoryType 0（RAW）；LocatorNo 可空並依 InventoryNo 載入。Sheet Type、MO、Inventory 及至少一筆選取列為 Confirm 必要條件。
5. Confirm 先建立 TipTop `sfp_file` 主檔（單別欄位 `sfp01`、日期 `sfp02`，`auto="N"`），再以 `sfs_file` 明細呼叫 `CreateIssueReturnData`。Detail 欄位有項次、MONo、物料 ERPNo（空時回退 MaterialNo）、Qty、ERPUnitNo（空時回退 UnitNo）、InventoryNo、LocatorNo、MaterialLotNo（空字串／N/A 送空）、OPNo（空值或 LOTCREATE 送空白）。ERP 只有 code 0 會被轉為成功。
6. ERP 成功回傳 `sfp01` 退料單號後才呼叫 MES `MOIssueReturn`，送 MONo、MaterialReturnNo、InventoryNo、MaterialNo、MaterialLotNo、SubstituteMaterialNo、Qty、ReturnQty。Form 建 ERP 的 `sfp02` 使用字串格式 `yyy/MM/dd`（三個 y）；家用端要用 ERP 契約確認日期格式。
7. MES 失敗時舊 Form 沒有呼叫 TipTop Undo／取消服務。Confirm 不分 MES 成功或失敗，都清空退料單號、MO、Inventory、Locator，再以空 MO 重載狀態；MES 錯誤只顯示訊息。Confirm 的 Catch 區塊為空，對未被 MES response 包裝的例外也沒有額外恢復。
8. 單一 MO Material ReturnNo 按鈕與 RefLot／掃描欄皆為隱藏；Return No 為 ERP response 回填的唯讀欄位。

## Service／Core 與資料效果

- `wsOE.LoadMOBasis` 載入 MO 候選；`wsMES.LoadMOMaterialState` 回傳 Core 工單用料表。Core 查 `TBLOEMOMATERIALSTATE`，連結 `TBLOEMOMATERIALLIST`／`TBLOPBASIS` 取得 OP；連 `TBLMTLMATERIALBASIS` 取得 ERPNo，料件／產品屬性查 `TBLMTLMATERIALPROPERTY`、`TBLPRDPRODUCTPROPERTY`、`TBLPRDPRODUCTBASIS` 取得 ERPUnitNo。Core 對多 OP 的 OPNo 查詢只取第一筆，沒有排序保證。
- Core 對每個退料列重新查 `TBLOEMOMATERIALSTATE` 的 MONo＋MaterialNo＋MaterialLotNo＋SubstituteMaterialNo；新增 `TBLOEMOMATERIALTOERPLOG`（含原用量、退料量、MaterialLevel／Type、InputDate、LogDate、Substitute 欄、Status=0、TransactionID 與 MaterialReturnNo），再依 ReturnQty 等於目前 Qty 刪除用料狀態，較小則扣減 Qty；大於目前 Qty 或查不到來源時丟錯。多筆 SQL 以每句預期影響 1 row 呼叫 `ExecuteSQLNoneQuery_ChkRowCount`。
- Core 的明示 BeginTransaction／Commit／Rollback 程式碼已註解；`ExecuteSQLNoneQuery_ChkRowCount` 實作不在目前可讀 source checkout，故不可宣稱這批 log／state 更新具原子交易。需要家用端建立單一資料庫交易並做併發重查。
- `InventoryNo` 參數雖由 Form 傳至 EAI 與 Core，但此 `clsOE.MOIssueReturn` 方法中沒有使用；本路徑沒有寫入 RAW inventory／Locator，也沒有 BookingFlag。TipTop 已建單而 MES 失敗時，ERP/MES 會分歧且同一用料仍可重送。
- Form 將 Core 查詢回傳的 `ReturnQty` 設為 `Qty`；Grid 顯示 Qty、不顯示 ReturnQty，ERP request 使用 Qty，MES request 使用 ReturnQty。自訂 iMESUltraGrid wrapper source 不在可讀 checkout，無法證實 Qty 是否可編輯及兩邊數值是否可能分歧。DEV 不提供部分數量輸入，固定模擬全量退回；正式 API 必須明訂唯一權威數量並檢查兩端一致。

## Oracle DDL／metadata

- Repo 有 `TBLOEMOBASIS`、`TBLOEMOMATERIALLIST`、`TBLOEMOMATERIALSTATE` 的既有 source DDL／CREATE references（work order／MO material），其他共用 MTL、PRD、OP、Inventory／Locator references 按既有模組沿用。
- Core 寫入的 `TBLOEMOMATERIALTOERPLOG` 同版 Oracle DDL／metadata 未在 repository 找到；桌機沒有可用受保護 Oracle profile，因此本次未以 PowerShell 5.1／ODP.NET 查 MESTEST，未猜欄位或產生 CREATE-only。取得 profile 後唯讀查欄位、PK／index、constraint、trigger，再交家用端比對 live schema。
- 本項沒有其他可由目前程式碼確定的新直接表；ERP Side effect 留在 TipTop，不把它誤列成 PostgreSQL MES table。

## Vue DEV 頁

- 路由：`/YMES/WIP/MoMaterialReturnTipTop`；只有 `import.meta.env.DEV && developmentPreview` 使用合成工單／工單用料與互動。Production 不建立假資料、不呼叫 ERP、MES 或資料庫。
- 依 Form 預覽單別、單筆 MO、RAW Inventory／可空 Locator、Material State／Selected 雙 Grid、Select All／Clear、雙擊按 MaterialNo＋MaterialLotNo 分組移動、用料明細、全量 Qty、TipTop 回傳單號及歷程。
- 可模擬 ERP 建單失敗、ERP／MES 成功、ERP 成功後 MES 失敗。MES 失敗情境保留 MES 用料、清空 Form，並明示舊程式未 Undo TipTop、需人工對帳；DEV 歷程顯示 ERP／MES 結果與 log 狀態。整個互動只更改 Vue 記憶體。
- 原生功能仍未掛入 MenuItem；Fallback DEV 入口不是正式選單設定。

## 家用端 API／schema handoff

- 先對照可信 Oracle source／CREATE references 與 PostgreSQL live schema；`TBLOEMOMATERIALTOERPLOG` metadata 是阻擋正確 schema 的缺項。取得可信 DDL 前不得依假資料或 Core INSERT 片段猜欄位。
- 讀取 API 依登入者 FunctionKey 權限限制 MO state、MO 用料、ERPNo／ERPUnitNo、替代料與 RAW Inventory／Locator；伺服器按 MO＋MaterialNo＋MaterialLotNo＋SubstituteMaterialNo 重查可退數量、來源版本及映射。
- 建立具冪等 ID 與持久化狀態的 ERP→MES 流程。TipTop 建單前保存 intent；ERP code 0 後才進 MES；MES 更新 log／MaterialState 必須同一交易，並確保 ReturnQty 不超出最新 Qty、預期 affected rows 符合。MES 失敗或 timeout 時持久化 ERP 單號與補償待辦；提供可重試的 TipTop Undo／對帳，不能照舊版忽略錯誤再清畫面。
- 確認 ERP 單別／日期／ERPNo／ERPUnitNo／OPNo／Inventory／Locator 契約，處理舊 Form 日期格式、原料／產品 level 與替代料列、OPNo 無排序，以及 InventoryNo 傳入但 Core 未使用的落差。先明確決定是否真需庫房異動，不可只按 UI 欄位推定 Core 行為。
- 公司端未連 PostgreSQL、未建立 schema/migration、未實作或驗收正式 API，未部署。

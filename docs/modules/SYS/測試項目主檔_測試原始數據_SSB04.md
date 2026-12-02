# SYS SSB04「測試項目主檔_測試原始數據」

## 公司端交付範圍

- 選單 FunctionKey：`SSB04`，FunctionNo `B_TEST RECIPE BASIS_RAW DATA`，Form `frmTestRecipeBasis_RawData`。
- 公司端已核對 `D:\iMES\CSiMES\Industry_Base\MESWin_Industry_Base\SYS\SS_B_TestRecipeBasis_RawData\frmTestRecipeBasis_RawData.vb`、`frmTestRecipeBasisDef_RawData.vb`、`MESws_Industry_Base\wsSYS\wsSYS_Base.cs`、`MEStc_Industry_Base\tcSYS\clsSYSMesParameter_Industry_Base.cs`、`MEStc_B_Basis_UPD\clsB_Basis_UPD.cs`，並追到 AutoLoader 的 `frmRawDataSet.vb` consumer。
- Vue DEV 頁為 `web/src/components/TestRecipeBasisRawDataDevPreview.vue`，由 `web/src/App.vue` 的 `function:SYS:B_TEST RECIPE BASIS_RAW DATA` 開啟。所有列均為合成資料。
- 公司端沒有可用的受保護 Oracle profile；repo 搜尋未找到 SSB04 主表或動態 RawData／RawRecord 的可信 Oracle DDL、metadata、PostgreSQL CREATE-only。未猜 DDL、未連 PostgreSQL、未做正式 API/schema、未執行任何 DDL。

## 家用端 DEV 隔離驗證（2026-12-03）

Vue 元件 SHA-256 `9f7b44fafa9e33c00fc872daf25c237495e447a4b3deb28615eb86146b42508b` 的局部 vue-tsc 通過。隔離 app-browser 使用真 Vue 元件與合成資料，CSP 禁止連線並封鎖 fetch／XHR／WebSocket；未連正式 API、資料庫或簽核服務。實測多選禁單筆編輯，依序勾兩筆再取消第二筆後編輯對應第一筆；修改查詢草稿會清選取並停用結果操作，送出查詢後顯示相符項目。編輯時切換使用者會關閉並重置；新增 QA 項目 Apply 後鎖定鍵，再次 Apply 可保存且 DataStamp 增加為 1；刪除確認顯示目標，取消後資料仍在，對話框開啟時背景隔離。

追加實測 Copy QA_001 為 QA_002、Unfrozen 確認硬刪、QA_001 直接核准轉 Active 後刪除轉 Unused；MOISTURE 送入有 Detail 的 Job 轉 Pending 後 callback 核准轉 Active，CP_PROBE/BIN_CODE callback 退回 Unfrozen。新增視窗中切離 DEV 後視窗關閉，僅顯示非 DEV 提示。

本次未驗 Unused 硬刪、多筆中途失敗、無 Detail Job 分支、所有欄位邊界與錯誤分支；不要以本次測試認定正式 API 或 workflow 已完成。`YMES` 資料庫全 schema 唯讀 catalog 未發現主表同名 relation／type、RawData／RawRecord 前綴 relation 或 SSB02 對應表；這不涵蓋外部 TestData DB。可信來源 DDL／metadata 與 runtime 跨庫契約仍待補齊。

## WinForms 畫面與互動

- 啟動畫面預設 Unfrozen；依 IssueState 分為 Unfrozen `0`、Pending `1`、Active `2`、Unused `-1`。右鍵的變更簽核狀態選單明確隱藏。
- 查詢欄位為 `TestRecipeType`、`TestRecipeNo`。Grid 顯示分類、PSNo、Type、No、Name、DataType、Description、ConversionField、建立／修改者與時間；`TransferType`、`DefaultValue`、`IssueState`、`DataStamp` 在來源 Grid 隱藏。
- 提供 Add、Edit、Copy、多選 Delete、多選 Approve。Edit 僅允許 Unfrozen，並鎖定分類、PSNo、Type、No；Copy 預填原欄位及原 key，使用者需修改 key 才能新增。Add／Copy 初始狀態為 Unfrozen；Apply 可繼續編輯。
- 新增／複製要求 TestRecipeNo、TestRecipeType、Name、DataType、TransferType。Type 以英文字母開頭，只允許英數字與底線；Type 與 No 以底線連接後不可超過 30 字元。No 不可為 `N/A` 或中文；含特殊字元時需有 SSB02 Active 欄位轉換。DataType 為 String／Numeric／DateTime，DefaultValue 依型別驗證。來料分類為 1，PSNo 空白時寫 `N/A`；廠內分類為 2，PSNo 必填。相同 TestRecipeType 不可跨分類。
- Type lookup 由 Active 且相同分類的 SSB04 Type 提供。編輯以 Type／No 及預期 DataStamp 做樂觀併發檢查；更新後 DataStamp 遞增。
- Delete 逐筆呼叫 Service：Active `2` 改為 Unused `-1`；Unfrozen `0` 與 Unused `-1` 硬刪除；Pending 不由畫面送出，Service 對非法狀態會回錯。多選逐筆處理，遇錯停止，先成功的項目不回復。
- Approve 只處理 Unfrozen。Issue map「Test Recipe」找不到 Job 或 Job 沒有 Detail 時直接核准；有 Job Detail 時送入 Issue workflow／Pending。DEV 頁模擬直接 Active、Pending、callback 核准或退回，不呼叫 Issue Service。

## Service／Core 與 runtime 影響

- `wsSYS_Base`：`LoadTestRecipe_RawData`、`LoadTestRecipeTypeBasis_RawData`、`AddTestRecipe_RawData`、`EditTestRecipe_RawData`、`DelTestRecipe_RawData`、`ApproveTestRecipe_RawData`。
- `clsSYSMesParameter_Industry_Base`：`ShowSYSTESTRECIPEBASIS_RWADATA`、`TestRecipeTypeBasis_RawData`、`AddSYSTESTRECIPEBASIS_RWADATA`、`EditSYSTESTRECIPEBASIS_RWADATA`、`DelSYSTESTRECIPEBASIS_RWADATA`、`SetTestRecipeIssueState_RawData`。Update Core 的 Edit／IssueState 路徑使用預期 DataStamp。
- 主表名稱為 `TBLSYSTESTRECIPEBASIS_RAWDATA`；來源程式使用欄位 `TestRecipeClass`、`PSNo`、`TestRecipeType`、`TestRecipeNo`、`TestRecipeName`、`DataType`、`TransferType`、`Creator`、`CreateDate`、`IssueState`、`DefaultValue`、`Description`、`ConversionField`、`Reviser`、`ReviseDate`、`DataStamp`。這是程式欄位清單，不代表已核對實體欄位型別、長度、NULL、default、PK／index 或 trigger；API 與 schema 必須等 live catalog／同版 Oracle metadata 證據補齊。
- 分類 1 是來料測試；直接核准不配置廠內 raw runtime tables。分類 2 是廠內測試；直接核准會讀受保護 TestData 連線設定，取不到時 fallback 到 MES 連線，檢查 SSB02 的 `DocumentField → ConversionField`，並依 Type 動態檢查／建立 `TBLWIPRAWDATA_<TYPE>`、`TBLWIPRAWRECORD_<TYPE>` 及測項欄位。DataType 會影響 RawRecord 欄位型別。公司 DEV 只記錄此副作用，沒有執行建表或 alter。
- runtime table／column identifier 由 Type、No、ConversionField 組出；家用端正式實作必須 server-side allowlist、參數化資料值、catalog 驗證 identifier，並設計跨 MES／TestData DB 的失敗補償與重送行為。來源跨庫操作非單一交易。`ApproveTestRecipe_RawData` 的 workflow 分支建立的 Approve／Reject SQL 只更新主檔 IssueState，之後將狀態設為 Pending；看不到最終核准 SQL 呼叫 `SetTestRecipeIssueState_RawData` 的 runtime provisioning，家用端須確認 production callback 的其他執行點並補足一致性。
- Consumer `frmRawDataSet.vb` 透過 `LoadTestRecipe_RawData` 讀取可用欄位；RPT RTB01／RTB02／RTB03 也引用 `TBLWIPRAWDATA_<TYPE>` 或 `TBLWIPRAWRECORD_<TYPE>`。新增或撤銷已核准測項會影響 AutoLoader／報表動態欄位。

## 家用端 API／schema handoff

1. 先在 YMES live catalog 確認是否已有等價主表、目前 schema、所有 migration writers、FK、PK／unique、index、trigger、grant 與 runtime raw-data 分庫配置；Oracle 來源資料未交付前，不從程式欄位清單臆造 CREATE SQL。
2. 建議 API 提供依 IssueState／Type／No 篩選的查詢、Add、Unfrozen Edit（`expectedDataStamp`）、Copy-as-Add、Delete command（明確區分 Active 軟刪與 0／-1 硬刪）、Approve 及受保護的 Issue callback。所有操作核准權限、狀態轉換、每筆結果、audit、DataStamp 與 callback 冪等性由 server 驗證。
3. DTO 使用上述程式欄位 allowlist；DDL 未核對前不得把推測的 varchar 長度、主鍵、nullability、default 或 runtime table schema 放入 migration。補到同版 Oracle MESTEST metadata 後，提供 PostgreSQL CREATE-only 參考並先對照 live schema。
4. SSB02 ConversionField 必須從 Active mapping 取得；Type／No／ConversionField 不可直接作為未驗證 SQL identifier。對動態資料表採 catalog-aware、allowlist 的 server-side provisioning，並明確區分來料分類與廠內分類。

## 未完成來源證據

- 缺 `TBLSYSTESTRECIPEBASIS_RAWDATA`、`TBLWIPRAWDATA_<TYPE>`、`TBLWIPRAWRECORD_<TYPE>` 的原生 Oracle DDL／欄位 metadata／PK／完整索引／trigger／VARCHAR2 BYTE-CHAR 與字元集證據。
- 桌機沒有可用的受保護 Oracle MESTEST profile；筆電 attachment 不存在於此桌機的依據不可沿用。待桌機安全設定 profile 後，使用 PowerShell 5.1 + ODP.NET 唯讀補查；不讀業務列、不寫 Oracle。
- 本輪只做靜態檢閱及 `git diff --check`；依公司端邊界不執行 build、test、browser、PostgreSQL 或正式 API。

# PD_BATCHMODIFYAREA 產品作業區域批次修改

## 功能與入口

- 清冊 FunctionNo：`PD_BATCHMODIFYAREA`；Form：`frmBatchModifyArea`；DLL：`PD_BatchModifyArea_THEIL.dll`。舊選單名稱 `XX_PRDBatchModifyArea_THEIL`，歸在 PRD 產品設定。
- DEV 路由：`/YMES/PRD/BatchModifyArea`。Vue 頁面使用合成資料，不呼叫 API、Oracle 或 YMES PostgreSQL。
- 使用者輸入 OPNO 查詢該作業站對應的產品編號／版本，選擇或輸入 AREANO 後送出批次修改。

## 原始碼與相依

主要來源在 `D:\TP-iMes\DEV_SILVA\Customer\Production\MESWin\PRD\PD_BatchModifyArea_THEIL`：

- `frmBatchModifyArea.vb`／`frmBatchModifyArea.Designer.vb`：表單流程與控制項來源。
- `BatchModifyAreaApiClient.vb`：三個設定式 API endpoint 的呼叫及 JSON DTO。
- `GridHelper.vb`：唯讀 UltraGrid、選取列及 DataTable 共用處理。
- `ApiReturnTable.vb`：共用回應 helper；目前表單 API client 未直接引用。
- `README.md`／`.vbproj`：WinForms 專案與 `EP_COM_MesApiClient.dll` 相依設定；專案目標 .NET Framework 4.6.2、x86。

在 `D:\iMES`／`D:\TP-iMes\DEV_SILVA\Customer\Production` 追 endpoint 名稱，只找到這個 WinForms client／README 的設定名稱，沒有對應 API handler、SQL 或 Service/Core 業務實作。表單透過既有 `ATMesApiClient` 按 `API_NO` 發 POST 到設定式 URL；另呼叫 `wsSYS.GetParameter` 讀取 `SAP_WERKS`、`SAP_MANDT`、`MES_ENV`、`SAP_DBLINK` 供共用 client 使用。本次未送出 API request，也未讀系統參數值。

## Form／Designer 與 API client 行為

### 畫面

- OPNO 輸入強制大寫；Search 按鈕及 Enter 都會查詢，成功後焦點移至 AREANO。
- OPNO 文字變更會清空舊結果，必須重新查詢才能修改。
- AREANO 為可輸入 ComboBox；啟動時載入選項，輸入時以不分大小寫的包含比對提供自動完成。來源程式只檢查 AREANO 非空，沒有要求值一定來自下拉清單。
- 唯讀結果 Grid 只呈現 `PRODUCTNO`、`PRODUCTVERSION`；允許延伸列選取。按鈕修改前只檢查 Grid 有資料列，不把選取的產品／版本傳入 API。
- Modify 只檢查查詢結果非空與 AREANO 非空，沒有二次確認；送出後顯示成功訊息並重新查詢。

### 三個 API contract

README 說明 `XX_API_SETTING_MASTER_THEIL` 依 `FROMNAME=frmBatchModifyArea`、`ENVIRONMENT=API`、`ACTION=PROCESS` 設定 endpoint；沒有提供或確認其實際 URL／後端 SQL。

| API_NO | Request | Client 讀取的 Data |
| --- | --- | --- |
| `THEIL_PRD_BATCH_MODIFY_AREA_GET_AREA_LIST` | 空物件 | `areaNos: string[]` |
| `THEIL_PRD_BATCH_MODIFY_AREA_GET_AREA_OPNO_LIST` | `{ OpNo }` | `items: [{ productNo, productVersion }]` |
| `THEIL_PRD_BATCH_MODIFY_AREA_MODIFY_AREA` | `{ OpNo, AreaNo }` | 回傳資料不使用 |

修改請求沒有 PRODUCTNO／PRODUCTVERSION 或 Grid selected rows；因此 UI 實際提交的範圍鍵只有 OPNO。家用端需核實 handler 是否更新所有該 OPNO 的資料列、是否按環境／產品版本再收窄，以及修改筆數、交易與失敗回滾語意；不能由 Form payload 單獨推定 SQL。

## Vue DEV 模擬與簡化

- 對應 OPNO 輸入大寫、Enter/Search、文字變更清空結果、AREANO 輸入建議、唯讀雙欄 Grid／多選、忙碌狀態、空結果與錯誤提示。
- 假資料可用 OPNO 查出多筆產品／版本；按 Modify 後，本機將相同 OPNO 的合成列改成新 AREANO 並保留查詢結果。列選取只呈現 Grid 行為，不改變模擬的 OPNO 批次範圍。
- DEV 區域資料與修改只存在元件記憶體；離開頁面會重置，不使用 localStorage。

## Oracle DDL 與家用端 handoff

- 表單沒有 Oracle／Service/Core SQL；只看得到 API_NO 與 API request DTO。沒有可核實業務資料表名稱或 CREATE DDL。此功能不應由公司端臆測 Oracle 表或 PostgreSQL schema，也沒有需要新建資料表的證據。
- 公司端未連 API、Oracle 或 YMES PostgreSQL。此機沒有受保護 Oracle profile；本功能來源也沒有直接查 Oracle 的需求，因此本次不需以資料庫連線補猜 SQL。
- 家用端先定位三個 `API_NO` 的現有 handler／`XX_API_SETTING_MASTER_THEIL` 設定，再核對 area lookup、OPNO 查詢與真實更新範圍。若尚無 handler，依登入者權限實作唯讀查詢、參數化及 audit；修改需服務端驗證 AREANO、OPNO 對應範圍、併發／交易及回傳受影響筆數，避免把任意 OPNO 輸入直接串接 SQL。
- 正式 API 應明確回報修改筆數與部分失敗；成功後重新查詢。需要驗證一次更新只涵蓋預期資料、未選取列與跨版本資料處理方式，再完成正式端驗收。
- 未執行 build／test／browser；完成靜態檢閱與 `git diff --check`。

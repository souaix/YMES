# CUSRECEIVE 收料來源盤點

## 清冊資訊

- Inventory row: `CUSRECEIVE`／「收料」／原物料倉／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL.dll`；沒有 FunctionKey。

## 本機搜尋結果

- 以 PowerShell 遞迴檔名搜尋 `D:\TP-iMes` 與 `D:\iMES`，沒有找到名稱包含 `CUSReceive` 的原始碼、專案檔或 DLL；因此也沒有可核對的 Form／Designer、Service／Core 或部署 binary。
- 另以來源內容搜尋 `D:\TP-iMes\DEV_SILVA\STD\MESWin`、`MESws_STD`、`MESkc` 的 `.vb`／`.cs`／專案檔，沒有找到 `CUSRECEIVE`／`frmIV_CUSReceive_THEIL`。
- 因缺少直接來源，沒有以其他「收料」或原物料入庫 Form 推測畫面、欄位、狀態、表名、DDL 或 API，也沒有新增 Vue 假頁。

## 後續

- 如取得 `IV_CUSReceive_THEIL.dll` 或對應同版原始碼，需先確認它是否為獨立收料頁、由何種外部流程呼叫，以及實際 Service／Core 交易後再復刻。
- 清冊後續先接續有來源的 PM `XX_PMACC_WOBASISRELEASE`；Form 位於 `D:\TP-iMes\DEV_SILVA\STD\MESWin\PM\PM_WORelease`。公司端持續只做來源、DEV 與規格 handoff，不連 PostgreSQL、不做正式 API/schema。

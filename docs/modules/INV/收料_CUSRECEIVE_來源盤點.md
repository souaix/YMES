# CUSRECEIVE 收料來源盤點

## 清冊資訊

- Inventory row: `CUSRECEIVE`／「收料」／原物料倉／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL.dll`；沒有 FunctionKey。

## 本機搜尋結果

- 以 PowerShell 遞迴檔名搜尋 `D:\TP-iMes` 與 `D:\iMES`，沒有找到名稱包含 `CUSReceive` 的原始碼、專案檔或 DLL；因此也沒有可核對的 Form／Designer、Service／Core 或部署 binary。
- 另以來源內容搜尋 `D:\TP-iMes\DEV_SILVA\STD\MESWin`、`MESws_STD`、`MESkc` 的 `.vb`／`.cs`／專案檔，沒有找到 `CUSRECEIVE`／`frmIV_CUSReceive_THEIL`。
- 2026-12-03 再查 `D:\iMES`、`D:\TP-iMes`、`D:\backup`、`D:\software` 及目前使用者 `Documents`／`Downloads`：以 `CUSRECEIVE`、`frmIV_CUSReceive_THEIL`、`CUSReceive`、`CustomerReceipt` 等符號搜尋程式內容及多種檔名變體，均無命中；CSiMES／THEIL Git 歷史也沒有對應路徑紀錄。此輪仍無直接來源或部署 DLL。
- 因缺少直接來源，沒有以其他「收料」或原物料入庫 Form 推測畫面、欄位、狀態、表名、DDL 或 API，也沒有新增 Vue 假頁。

## 後續

- 如取得 `IV_CUSReceive_THEIL.dll` 或對應同版原始碼，需先確認它是否為獨立收料頁、由何種外部流程呼叫，以及實際 Service／Core 交易後再復刻。
- 原先排在 CUSRECEIVE 後面的 PM `XX_PMACC_WOBASISRELEASE` 已於 2026-12-03 完成公司端來源核對、DEV 與 handoff（PM099）；本項仍因沒有可核對來源而跳過，之後依最新清冊接續其他未完成項目。公司端只做來源、DEV 與規格 handoff，不連 PostgreSQL、不做正式 API/schema。

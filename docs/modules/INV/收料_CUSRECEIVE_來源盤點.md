# CUSRECEIVE 收料來源盤點

## 清冊資訊

- Inventory row: `CUSRECEIVE`／「收料」／原物料倉／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL.dll`；沒有 FunctionKey。

## 本機搜尋結果

- 以 PowerShell 遞迴檔名搜尋 `D:\TP-iMes` 與 `D:\iMES`，沒有找到名稱包含 `CUSReceive` 的原始碼、專案檔或 DLL；因此也沒有可核對的 Form／Designer、Service／Core 或部署 binary。
- 另以來源內容搜尋 `D:\TP-iMes\DEV_SILVA\STD\MESWin`、`MESws_STD`、`MESkc` 的 `.vb`／`.cs`／專案檔，沒有找到 `CUSRECEIVE`／`frmIV_CUSReceive_THEIL`。
- 2026-12-03 Git 路徑複查：在 CSiMES／THEIL 的所有本機 refs 以 `git log --all --full-history --name-only` 查詢 `CUSReceive`／`CUSRECEIVE`／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL` 等路徑，沒有精確命中。另在兩份目前 `Customer\Production` 樹以 `XX_TBLINVCUSRECEIVE`、`frm.*CUS.*Receive`、`CustomerReceive` 等符號做窄範圍原始碼搜尋，無結果。通用 `Receive`／`Receipt` 路徑歷史只有無關的外包收料流程及 receiver DLL。另一次針對 `frmIV_CUSReceive_THEIL` 的 `git log -S` 內容搜尋耗時過久而中止，不能據此宣稱所有可能以其他名稱命名的來源都不存在；目前仍未找到可核對的直接 Form／Service／Core 或部署 DLL。
- 因缺少直接來源，沒有以其他「收料」或原物料入庫 Form 推測畫面、欄位、狀態、表名、DDL 或 API，也沒有新增 Vue 假頁。

## 後續

- 如取得 `IV_CUSReceive_THEIL.dll` 或對應同版原始碼，需先確認它是否為獨立收料頁、由何種外部流程呼叫，以及實際 Service／Core 交易後再復刻。
- 本項因沒有可核對來源而暫不仿製；需取得該 Form／DLL 或找到其他命名的同版來源後才能補做。PM099 已完成，最新可做接續項為 PM `PM_ACCPLAN`，其 Form／Service／Core 來源已核對並完成 DEV／handoff。公司端只做來源、DEV 與規格 handoff，不連 PostgreSQL、不做正式 API/schema。

## 2026-12-03 全庫補充搜尋

- 再以 Form／DLL／功能名稱及 `Receive`／`Receipt` 等變體掃描 CSiMES、THEIL、DEV_SILVA 的來源路徑與程式內容，仍未找到清冊指定的 `frmIV_CUSReceive_THEIL`、`IV_CUSReceive_THEIL.dll` 或可確認同版的替代 Form／Service／Core。
- 搜到的 `Industry_Base/MESWin_Industry_Base/INV/IV_B_WaferReceiving` 對應另一筆清冊功能 IVB01「來料庫房管理」（`frmINVWaferReceiving`／`IV_B_WAFERRECEIVING.DLL`），它管理一般原料庫存、Vendor AutoLoader 匯入與庫存刪除，與 CUSRECEIVE 獨立。既有 [IVB01 規格](來料庫房管理_IVB01.md) 已記錄其來源；不可用它推測 CUSRECEIVE 的畫面或交易。
- 因此公司端目前沒有可安全仿製的 CUSRECEIVE 來源。待同版 Form／DLL／Service／Core 到位後再開發；在此之前不新增假頁或猜測 schema。

# PDCUSTOMERDEVICE 客戶 DEVICE：來源盤點

## 清冊識別

- FunctionNo：`PDCUSTOMERDEVICE`；功能名稱「客戶DEVICE」；FormName `frmCustomerDevice`；ExecutionFile `PD_CustomerDevice_THEIL_BU1.dll`。
- 清冊顯示此功能未掛入 `MenuItem`。
- 本文件記錄來源搜尋結果，不代表已完成畫面復刻。

## 已搜尋的位置

- `D:\TP-iMes\DEV_SILVA\Customer\Production\MESWin\PRD`：PRD 專案目錄清單與遞迴檔名／原始碼內容搜尋，未找到 `frmCustomerDevice`、`PD_CustomerDevice_THEIL_BU1.dll` 或同名專案。
- `D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PRD` 與 `...\Customer\Production\MESClient`：同樣未找到目標 Form／DLL；該部署目錄有其他 `PD_*` 程式，但沒有清冊所列 DLL。
- `D:\iMES`：遞迴檔名搜尋與 VB／C#／專案／文件內容搜尋沒有目標項目。搜尋到的 `ET_CustomerBasis`、`ET_CustomerContactor`、`ET_CustomerShipAddr` 是不同 ENT 客戶資料功能，不可代替 `frmCustomerDevice`。
- `D:\TP-iMes\iMES_THEIL_TP` Git refs／檔案歷史也沒有 `frmCustomerDevice`、`PDCUSTOMERDEVICE` 或 `PD_CustomerDevice` 的來源路徑。

## 缺少的證據與處理

- 目前可見兩份 MES source clone 均沒有這支 Form／Designer、對應 DLL、Service／Core 實作或可追的 table／API 名稱；因此無法確認畫面、欄位、操作、資料範圍或 Oracle DDL／metadata。
- 未使用 Oracle、YMES PostgreSQL 或其他資料連線；沒有受保護 Oracle profile 可供補查。不得依功能名稱猜測表格或建立假 CREATE SQL。
- 未製作 DEV 頁，避免在缺少來源時臆造 UI／互動。重新取得 `frmCustomerDevice`／Designer、部署 DLL/PDB 或可指向正確原始碼目錄的資訊後，應按 WinForms → Service → Core → metadata 流程補做。
- 本次來源盤點已完成並記入待辦；依功能目錄接續 `BR_L_COOS_GEN`，來源位於 `D:\TP-iMes\DEV_SILVA\STD\MESWin\BR\BR_L_COOS_GEN`。

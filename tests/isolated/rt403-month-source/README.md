# RT403 月報來源合成案例

從專案根目錄執行 `python tests/isolated/rt403-month-source/test.py`。測試用 Python 標準函式庫 SQLite 記憶體資料庫與完全合成的資料，把目前可見 Core 的兩組查詢轉成等價 ANSI joins／日期條件，核對來源推論；沒有連接 Oracle、MSSQL、YMES PostgreSQL 或讀取業務資料，也沒有執行原程式 SQL。

案例中同一產品有兩個 `CurVersion=1` 名稱。12/1 的來源淨量是 `10 - 2 - 3 + 2 + 1 = 8`，以兩個版本 join 後主報表是 16；12/2 有 InventoryNo NULL 的 4，Oracle 分支主報表加倍為 8，MSSQL 分支排除。主報表 Total 分別為 24 和 16；顯示哪個 ProductName 不可依此案例保證，因來源查詢未指定排序。明細不接產品表，相同 Lot／相同 InputDate 的 10、-2 形成一列 8，不同時間另成列；無產品主檔的 P-MISSING 在未限制產品的明細查詢可出現，卻不出現在主報表。

同時驗證 NULL Qty 的 SQL SUM、NULL StockInStatus 進 ELSE 分支、選月時 NULL InputDate 被排除、缺 Lot 時 WIPDate 為 NULL，以及合成正負時間差：Oracle 日期差小時數分別為 -0.50、0.75、2.25；MSSQL `DATEDIFF(hour)` 邊界數分別為 -1、1、2。此處時間比較是對來源公式的模擬，不能代替 Oracle／MSSQL 真實查詢、部署資料庫精度／時區或排序／權限驗證。全 NULL 主報表群組後續在 .NET DataTable 的處理不能僅由本 SQL 模擬斷定。

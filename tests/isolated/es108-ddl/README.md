# ES108 結構靜態檢查

執行 `python tests/isolated/es108-ddl/static_check.py`；只讀公司 Oracle metadata 與 fail-closed PostgreSQL 候選，核對 10 欄及 PK／索引。未連資料庫、未執行 SQL，不代表 PostgreSQL 語法或來源版本／權限已驗。候選交易先拋例外，禁止直接移除 sentinel 執行；詳 `docs/modules/EMS/ES108設備能力對應表結構候選.md`。

獨立複審 10 欄與四欄主鍵通過；未於 PostgreSQL 執行，強制失敗 sentinel 保留。

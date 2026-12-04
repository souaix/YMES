# IV205 兩表結構靜態檢查

執行 `python tests/isolated/iv205-ddl/static_check.py`；只讀取公司 Oracle metadata 與 fail-closed PostgreSQL 候選，對照 19 欄及兩組主鍵／索引。未連任何資料庫、未執行 SQL，不代表 PostgreSQL 語法或來源版本／權限已驗。候選交易先拋例外，禁止移除 sentinel 直接執行；其餘限制見 `docs/modules/INV/IV205預訂單資料表結構候選.md`。

獨立複審 19 欄、兩組主鍵通過；未在 PostgreSQL 執行，候選強制失敗 sentinel 保留。

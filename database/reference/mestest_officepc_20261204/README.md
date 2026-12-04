# MESTEST Oracle 結構參考（2026-12-04）

本目錄記錄以 Windows PowerShell 5.1 與 Oracle Managed Data Access 唯讀查詢的 Oracle 結構，未查業務資料，也未執行 DDL 或 DML。JSON 以 owner 和表名命名，包含字典查詢狀態、欄位、約束及其欄位、索引、trigger、資料庫 NLS 和 `DBMS_METADATA.GET_DDL` 結果；DDL 是來源證據，不是遷移腳本。

`status` 為 `OK` 才表示該項查詢成功；空陣列只表示該帳號可見範圍內沒有結果，不足以判定其他 owner 或環境中的物件不存在。`ORA-31603` 是未取得指定物件 DDL，可能與名稱、owner 或權限有關。`TBLOEMOSEMIOUT` 已有來源 table DDL，因此本次 `TABLE` DDL 標記 `SKIPPED`，只補查字典、索引與 trigger。外鍵目標欄位查詢是後續加入的欄位；較早檔案若沒有該欄位，應以 constraints 的實際結果為準，不可把欄位缺席視為查詢成功。

本次 MESTEST 表結構與實際部署版本是否一致仍需核實；不應依此逕自建立或修改 PostgreSQL schema。尚未取得的物件和其他功能契約仍以公司端待辦及各模組文件追蹤。

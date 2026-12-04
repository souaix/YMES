# MESTEST SPC、工單與晶圓結構補查（2026-12-04）

本目錄記錄依已核對的 Form／Service／Core 表名取得的 MESTEST Oracle 結構字典及原生 DDL。僅查結構與 `DBMS_METADATA`，未讀業務資料、未執行 DDL／DML；各表的查詢狀態、欄位、約束、索引及 trigger 可見結果見逐表 JSON。

本機程式來源與 MESTEST 快照不證明實際部署版或報表資料庫同源。家用端須先核對目標 catalog、既有 migration、權限和部署版本，不能直接將 Oracle DDL 當成 PostgreSQL migration；舊 Core 的動態結構變更也不是正式 schema 設計的依據。

# MESTEST 共用結構補查（2026-12-04）

本目錄記錄依現有 Core SQL 核實名稱的共用、庫存、製程與報表資料表之 MESTEST 字典及原生 DDL。僅查結構與 `DBMS_METADATA`，未讀業務列或執行 DDL／DML；逐表 JSON 保留欄位、約束、索引與 trigger 的查詢狀態。

本機來源及 MESTEST 快照不證明實際部署版本或資料庫連線同源；家用端須先核目標 catalog、既有 migration、權限和來源版本，不直接將 Oracle DDL 當作 PostgreSQL migration。

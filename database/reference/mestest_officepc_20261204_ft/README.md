# MESTEST FT 規則與限制日誌結構補查（2026-12-04）

本目錄記錄 FT 規則兩表與產品限制兩張日誌表的 Oracle 字典及原生 DDL。查核僅讀結構與 `DBMS_METADATA`，未讀業務列或執行 DDL／DML；各項查詢狀態、索引與 trigger 可見結果見逐表 JSON。

表名來自本機 FT Core DLL 的 SQL／method IL 與 UI、Service DLL 的對應呼叫證據；這不是已取得 Form／Service／Core 原始碼，也無法證明實際部署版本及其 FT 資料庫連線與 MESTEST 相同。家用端須先核對目標 catalog、migration、權限及部署來源，不能直接將 Oracle DDL 當成 PostgreSQL migration。

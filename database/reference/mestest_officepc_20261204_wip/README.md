# MESTEST 晶圓匯出與設備設置結構補查（2026-12-04）

本目錄記錄依已核對原始程式 SQL 取得的 MESTEST 結構字典及原生 DDL，涵蓋晶圓匯出、設備設置、簽核及 OQC 相關表。只查結構與 `DBMS_METADATA`，未讀業務列或執行 DDL／DML；各表查詢狀態、欄位、約束、索引及 trigger 可見結果見 JSON。

本機程式及 MESTEST 快照不證明實際部署版本或資料庫連線同源，`TBLPRDACCESSORYGROUP_SUB` 的 CP 消費證據也不足以證明 PDI03 部署同版。家用端須先核目標 catalog、既有 migration、權限及來源版本，不直接將 Oracle DDL 當作 PostgreSQL migration。

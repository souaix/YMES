# MESTEST 保養、ERP 與系統結構補查（2026-12-04）

本目錄記錄依本機 Core／Agent SQL 確認名稱的保養、ERP 回報、電子看板與系統參數表之 MESTEST 原生 DDL 和結構字典。只查字典及 `DBMS_METADATA`，未讀業務列或執行 DDL／DML；逐表 JSON 保留查詢狀態與可見範圍。

此快照不證明部署版本、報表／ERP Job 的實際連線與 MESTEST 一致。家用端須先核對目標 catalog、既有 migration、權限及來源版本，不直接將 Oracle DDL 當作 PostgreSQL migration。

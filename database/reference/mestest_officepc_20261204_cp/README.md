# MESTEST CP 來源結構補查（2026-12-04）

本目錄記錄對 `TBL_CPDEFAULTRULEBASIS`、`TBL_CPOPCONTROLRULE` 及 `TBLPRDACCESSORYRELEASE` 的唯讀 Oracle 字典與 `DBMS_METADATA.GET_DDL` 結果；未讀取業務資料、未執行 DDL／DML。欄位、約束、索引及 trigger 查詢狀態均保留於各表 JSON。

前兩表名稱可由 CP Form／Service／Core 直接確認；第三表在 CP 客製程式中有直接查詢，也可在 FT Core DLL 的 SQL 字串中看到。這些證據不等於確認 PDI01 的實際部署版或連線與本次 MESTEST 相同。DDL 僅供家用端比較既有 catalog、migration、權限及部署版，不是可直接執行的 PostgreSQL migration。

# MESTEST Oracle 結構補查（2026-12-04）

本目錄是公司端待辦的後續唯讀結構查核。未讀業務列、未執行 DDL／DML，也未連 PostgreSQL。既有 table DDL 沿用原參考檔；`TABLE` DDL 的 `SKIPPED` 表示本次刻意不重取，不表示該表不存在或取得新的 table DDL。兩個新確認名稱的完整快照另列於本目錄。

檔名帶 `columns`、`defaults`、`indexes`、`constraints` 或 `triggers` 的 JSON 是限定範圍的補查，只記錄該項字典結果；欄位缺席不代表已查詢或查無資料。`status: OK` 表示該項查詢成功，空結果只代表目前帳號可見範圍，不能證明其他 owner 或環境不存在。DDL 為原生來源證據，不是遷移腳本。

原始碼可能使用不同資料庫連線，MESTEST 結果不證明與實際部署或報表資料庫同版、同源；家用端需先核對目標 catalog、既有 migration 與權限，再處理仍待釐清的結構及業務契約。

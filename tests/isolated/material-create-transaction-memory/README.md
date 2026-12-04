# 物料新增交易內讀回合成測試

`dotnet run --project tests/isolated/material-create-transaction-memory/MaterialCreateMemory.csproj --no-restore` 以 source-link 編譯真正 `PostgresMasterDataRepository.Materials.cs`，使用記憶體 Npgsql 和 repository helper 替身；12 項驗主表／屬性／QC 寫入後、commit 前按正規化鍵精確讀回並映射，寫入／讀取／缺列／重複／映射失敗不得 commit，以及 commit 回應遺失向外傳遞、不再讀取。

替身不連資料庫，也不代表 PostgreSQL 的 SQL、COLLATE、trigger、實際 transaction 或 rollback 經過驗證；仍需隔離 PG。commit 例外可能實際提交，匯入一般會回 500 且不提供先前列結果，跨客戶端／重送無持久冪等。主表鍵轉大寫與既有子表的 request.Trim 鍵處理差異沒有修正；lower 鍵別名、版本與其他寫入不在範圍。測試中的 rollback 是替身記錄，不是真實資料庫保證。

## app-browser 合成操作（2026-12-04）

以本機 loopback 合成控制頁、固定 repository SHA-256 `425188e4bac4aa42fe87627bcd6797f6f2b46cf3231c6bbc3a35ee91ede8b56d`，source-link 真 repository 並使用記憶體 Npgsql／helper 替身。app-browser 實際點選全部九個情境：`success` 回傳 `QA-A`，依序記錄主表、屬性、QC、讀回、commit；`insert`、`properties`、`qc`、`select`、`missing`、`duplicate`、`map` 均在 commit 前失敗，替身記錄 rollback；`commit-unknown` 模擬提交回應遺失並標示結果不明。此為測試控制頁，並非產品 UI 或實際 HTTP API；替身記錄的 commit／rollback 不代表真實 PostgreSQL 執行，未連正式資料庫或 API。

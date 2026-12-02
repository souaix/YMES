# SS101 系統模組唯讀查詢隔離候選

僅含未接線的候選 handler、Npgsql 命令與合成測試；**不註冊正式 route、不啟動 HTTP listener、不建立或連線任何資料庫，也不讀取正式資料**。`IModuleSource` 沒有真實 DB 實作。假 ACL 固定只允許合成 actor `SYNTHETIC`；actor 由測試直接傳入，與實際登入 session 或正式 Function entitlement 無關。401／403 為 handler 模型結果，不是 HTTP middleware 驗證。

現有同版來源：`database/reference/mestest_operation_and_system_source_ddl.sql` 與 `mestest_operation_and_system_create.sql`。家用 PPK／SSH 唯讀 catalog 確認 `"YMES".tblsysmodule` 存在、7 欄及主鍵／default 與 CREATE-only 一致，`ymes_app` 有 table SELECT。這不代表正式 SS101 查詢權限已實作；正式 route 仍需 server session identity、核定的 Function entitlement／scope、例外與稽核設計。不可只複製測試假 ACL 到正式服務。

候選提議 GET 查詢語意：ModuleNo 大小寫敏感的 literal substring，可空；最多 10 個 UTF-16 code units；page 1–100000、pageSize 1–100；按 `moduleorder, moduleno COLLATE "C"` 穩定排序，回傳七欄與可空 audit／DataStamp，不提供 total。這是新契約，**未核實 Oracle Form 原搜尋語意**。SQL `position(@search in moduleno)` 不解讀 `%`／`_` 為 wildcard，搜尋與 limit／offset 使用 typed Npgsql parameters，命令 timeout 5 秒。深分頁與非索引 substring 仍可能掃描大量列；上線前需依資料量調整策略，並以 PostgreSQL 確認執行計畫和取消行為。不同請求間資料可變動，offset 頁面不提供跨請求快照保證。

本機檢查 PATH、常見安裝路徑及 postgres 行程，未找到可用的本機 PostgreSQL／Docker；WMI 記憶體查詢被拒，沒有啟動服務或連正式資料庫。測試用 in-memory source 與 ACL，僅斷言 handler 授權順序、模型結果／錯誤／取消、固定命令與參數物件；**未證明 PostgreSQL SQL 可執行、資料庫型別轉換、非 ASCII collation、真 HTTP 認證／授權、快照一致或實際效能**。部署前需可丟棄 PostgreSQL 測試，以及完整 API 的真實認證／授權、scope、分頁、序列化、取消／timeout 和相容性測試。

2026-12-03 補充：隔離專案 [ss101-module-read-http-pg](../ss101-module-read-http-pg/README.md) 已用一次性本機 PG14 與真 loopback HTTP 完成 24 項合成檢查，身份與 ACL 仍為 QA 替身；上段「未連 PostgreSQL」描述的是原先的純 handler 測試。候選現會在查 DB 前拒絕 NUL／不配對 surrogate，純合成測試共 27 項通過。DEV UI 搜尋不分大小寫，候選 SQL 大小寫敏感，正式契約尚待核對；本輪沒有新增正式路由或部署。

在 repository 根目錄，以已快取 Npgsql 9.0.3／.NET 9 離線執行：

```powershell
New-Item -ItemType Directory -Force tests/isolated/ss101-module-read/empty-feed | Out-Null
dotnet restore tests/isolated/ss101-module-read/Ss101ModuleRead.csproj --source tests/isolated/ss101-module-read/empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/ss101-module-read/Ss101ModuleRead.csproj
```

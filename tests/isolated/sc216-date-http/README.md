# SC216 日期邊界：隔離 MVC 合成測試

從 repository root 執行 `dotnet run --project tests/isolated/sc216-date-http/Sc216DateHttp.csproj -p:NuGetAudit=false`；需要 .NET 9 SDK 與 Npgsql 9.0.3 套件。測試 source-link 當前 checkout 真實 controller／repository，啟動 loopback Kestrel 並使用假認證及 `127.0.0.1:1` 合成 Npgsql 來源，不含正式 DB 位址或憑證，不啟動 PostgreSQL 或建立資料表。啟動前若偵測到 port 1 有任何 TCP listener 即拒絕執行；檢查與連線之間仍有 TOCTOU 時序窗口，無法保證其他程序不會在檢查後綁定該埠，此測試不適用於不受信任的本機環境。

2026-12-03 修正前執行帶 `-- --baseline` 的測試，真 MVC 的起訖同秒請求回 400，並未到達資料來源。修正後執行預設模式，7 項通過：同秒允許通過驗證並到達不可用測試來源、反序／缺端點拒絕、恰好 366 天允許／超過一秒拒絕、錯誤 BindType 拒絕，及透過反射檢查真實 SQL filter 包含兩端。測試 host 僅把 Npgsql 來源連線例外標記為合成 503，**不代表查詢成功、沒有驗證 PostgreSQL 實際查詢結果**。修正後不應再以 `--baseline` 宣稱重現舊版本。

另以本機合成 TCP listener 佔用 127.0.0.1:1，確認程式在建立 Kestrel 或連線前拒絕；測後停止該 listener 並確認 port 1 無監聽。這只驗證該次檢查，並不消除上述 TOCTOU 窗口。

前端日期檢查允許起訖相等；真實 SQL 以 `executedate >= @fromDate AND executedate <= @endDate` 篩選。沒有測試真 cookie、正式 Function／data ACL、真資料或 DB、部署、時間區域及索引效能。測試不改產品 `Program.cs`。

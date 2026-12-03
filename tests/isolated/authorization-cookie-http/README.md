# 隔離 cookie 與唯讀 gate HTTP 回歸

此專案 source-link 工作樹的真 `CarrierCategoryReadController.cs` 與 store 型別，在 loopback 動態埠啟動兩個臨時 Kestrel host；使用 ASP.NET Core cookie authentication middleware、QA 專用無密碼登入路由及記憶體 gate/store。這不是產品登入端點或產品設定；兩個固定合成身分只供本機測試。未註冊 `NpgsqlDataSource`、正式 gate、DB、正式路由或外部憑證；process 結束即關閉 host。

2026-12-03 執行 14 個斷言：未註冊 gate 的已登入請求 503；匿名、已簽 cookie 無 NameIdentifier 及被修改 cookie 均 401；qa-bob 403、qa-alice 的完整範圍 gate 200；query／header 偽造 actor 或 scope 不影響 cookie actor；Scoped 判定被 full-only 假 gate 拒絕且 store 未呼叫；gate 例外回傳消毒的 503；gate 內請求取消時，測試等待伺服器觀察到取消且 store 未呼叫。兩個 cookie container 獨立；各拒絕／錯誤情境以 fake store 呼叫次數證明沒有資料讀取。

Gate 的 `Scoped` 是 QA 決策輸入，刻意拒絕使用現有沒有 row-scope 參數的全量 store，**沒有**把受限範圍轉為 true，也沒有實作或測試實際 scoped row filter。本測試未驗正式 Function/data ACL、正式登入 endpoint／cookie 設定、DB/SQL、role 群組語意、撤權／停用現有 session、代理人、資料變更競態、部署或反向代理。真 controller 使用 `FindFirstValue`，本測試不證明多重 claim 時的唯一性；source-link 的磁碟雜湊不構成已編譯 DLL 位元組來源證明。

測試時磁碟 SHA-256：`Program.cs` `140579e1699ed6ef26c235cecc52f62b1492a6f787ca889bd8f4aab04ab1ad73`；`AuthorizationCookieHttp.csproj` `253f072359a238862729caf30ad22e2a351624c3a199401d12aa6d3fb86c246b`；source-linked controller `78ae5bac37b81fba2b12fb539bcbab6e151dcc36310bc1e9ad0620075d622fba`；store `045667f78396ee6ff8cde22770028989d4aa8f62bd068f72e4c47d4b2790c1e2`。修改源碼後需重新計算並測試。

```powershell
dotnet restore tests/isolated/authorization-cookie-http/AuthorizationCookieHttp.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/authorization-cookie-http/AuthorizationCookieHttp.csproj
```

Restore 使用先前緩存的 Npgsql 9.0.3；空 feed 路徑需存在，這不意味所有新電腦已預載套件。

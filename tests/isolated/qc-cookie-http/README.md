# QC101 / QC102 / QC107 / QC108 的合成 cookie HTTP 測試

Source-link 這四個真 MVC controller 與 DTO，資料層採用既有記憶體 sentinel；測試 host 僅監聽 localhost 的動態埠，認證為 ASP.NET Core cookie middleware 與測試專用簽發端點，沒有任何正式資料或密碼，也不開啟 PostgreSQL 連線。每個身分使用獨立 cookie container，並在每次請求提供偽造身分 header，驗證四種無有效 NameIdentifier 的 cookie／匿名不能讀寫 repository、合法身分可執行各個寫入 action 且使用 cookie 的 NameIdentifier。

此測試不是產品登入 endpoint 或 cookie 設定，亦未驗證正式資料庫、部署、反向代理、實際瀏覽器或正式權限，不能取代正式驗收。有效身分的儲存行為只寫入記憶體 sentinel。

```powershell
dotnet restore tests/isolated/qc-cookie-http/QcCookieHttp.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/qc-cookie-http/QcCookieHttp.csproj
```

離線 restore 需要先建立空 feed 目錄及在 NuGet 快取已有 Npgsql 9.0.3。

以瀏覽器操作隔離測試頁：

```powershell
dotnet run --no-restore --project tests/isolated/qc-cookie-http/QcCookieHttp.csproj -- --browser
```

開啟主控台列出的 `127.0.0.1` 網址；可選擇模組、身分和寫入動作逐項測試，或執行全部 75 項。這是測試頁而不是產品 Vue 頁面；測試 cookie、簽入及簽出端點僅存在此臨時 host。按 Ctrl+C 停止 host。測試使用每次執行的記憶體計數器，重啟即重置；不要多個瀏覽器或其他測試同時操作同一 host，以免干擾計數差異判斷。

可另外執行 `node tests/isolated/qc-cookie-http/smoke.cjs http://127.0.0.1:<實際埠號>/`，以最小 DOM 與測試 cookie jar 跑實際送出的頁面 script，預期 75 通過、0 失敗；這不取代真瀏覽器測試。

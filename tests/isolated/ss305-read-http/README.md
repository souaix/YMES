# SS305 唯讀候選：隔離 MVC／HTTP 測試

於 repository 根目錄執行：

```powershell
dotnet restore tests/isolated/ss305-read-http/Ss305ReadHttp.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/ss305-read-http/Ss305ReadHttp.csproj
```

使用本機 .NET 9 與 ASP.NET Core 共用 framework，不下載套件。測試 source-link 真候選 controller／handler，僅開 loopback Kestrel，以假認證、假完整範圍 permission 和合成 in-memory source 檢查 401／403／503、缺 source、多個身份／claim、拒絕或無效參數不解析 source、上下界、精確鍵／nullable 版本、錯誤／超額／不符來源、亂序／重複、只讀路由及取消。33 項測試通過；沒有連接資料庫、正式 API、SSH 或 production 身分。

候選 GET 只接受精確 PropertyNo、四個可選 IssueState 與有界頁數／頁大小；這比 DEV 的不分大小寫子字串查詢窄，尚未證明原生查詢語意，不能當成 UI 已接通或完整相容。候選來源需以 PropertyNo UTF-8 bytes 嚴格遞增排序；這是將來 adapter 的契約，尚未驗證 PostgreSQL collation、編碼及 Oracle 排序是否一致。真 Controller 可被 MVC 自動發現，未註冊 permission 時回 503；source 也未註冊，只有在 permission 通過且參數有效後才解析。permission 契約要求涵蓋整個結果範圍，而不是使用菜單可見性代替授權；正式實作與資料列範圍仍待核實。登入 cookie、正式 Function 權限、資料庫結構／權限／adapter、SQL、正式部署與 app-browser 不在此測試範圍內。

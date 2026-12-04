# 登入 HTTP／Cookie 合成測試

本測試 source-link 實際 `AuthEndpoints.cs`、`AuthAccount.cs`、`AuthRequests.cs` 與 `PasswordPolicy.cs`，以只監聽 loopback 的臨時 Kestrel、真 ASP.NET Identity PasswordHasher、真 Cookie middleware 和全記憶體測試替身執行。資料與身分均為合成；測試專案沒有資料庫驅動、資料庫連線設定或正式帳號，也不存取其他服務。使用 ephemeral Data Protection provider；host 在 finally 停止。

```powershell
dotnet restore tests/isolated/auth-login-http-memory/AuthLoginHttpMemory.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/auth-login-http-memory/AuthLoginHttpMemory.csproj
```

2026-12-05 於本工作樹執行 **21／21** 通過。覆蓋匿名 `/auth/me`、空帳號、錯密碼、查無帳號、停用、鎖定、4 字元密碼登入、帳號 trim／小寫化、成功／失敗稽核與狀態呼叫順序、登入 Cookie、`/auth/me`、登出後拒絕，以及合成稽核例外時不發 Cookie。只檢查記憶體替身的事件；停用／鎖定和失敗計數均由測試直接設定或觀察，並未模擬 PostgreSQL 的實際計數或鎖定交易。

增加 `-- --serve-qa` 參數可啟動僅供 app-browser 操作的同一套 loopback 合成端點；主控台會顯示臨時網址。測試站操作的登入帳號和記憶體狀態均為合成，結束後須停止程序；它沒有遠端資料存取。

app-browser 已操作合成站：未登入 `/auth/me` 401、錯誤密碼 401、合成 4 字元密碼登入 200、登入後 `/auth/me` 200、登出 204、再查 `/auth/me` 401。驗後已停止服務並確認測試 port 無 listener。這是合成帳號與記憶體替身，並非真資料庫登入。

這個測試不引用產品 `Program.cs` 或真正 `AuthRepository`／Npgsql；Cookie／限流選項由測試重新設定，非完整產品 middleware、Vite、瀏覽器或正式環境測試。沒有驗 PostgreSQL SQL、權限、資料、角色、真帳號狀態、網路中斷、稽核寫入原子性、Cookie 重啟／多實例或功能授權；不能據此宣稱本機 API 已連上遠端或正式登入已可用。

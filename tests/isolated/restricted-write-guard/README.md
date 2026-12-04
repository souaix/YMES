# 四個既有 API 寫入保護的隔離測試

```powershell
dotnet run --project tests/isolated/restricted-write-guard/RestrictedWriteGuard.csproj
```

測試使用真 ASP.NET Core Kestrel、路由和所連結的 `RestrictedWriteGuard`；controller 與資料為測試替身，沒有 Npgsql 或資料庫連線。檢查四個路徑根／子路徑、大小寫、GET／HEAD／POST／PUT／PATCH／DELETE／OPTIONS、PathBase、相近不同名稱、controller 別名以及部分單次或雙次編碼。合成 controller 的 GET／HEAD 回 200 不代表產品 action 都支援 HEAD；實際登入、部署與完整 URL 正規化仍待驗證。

獨立複審及重跑 180/180 通過。app-browser 合成站驗 WP303 GET 200／handler +1 與 POST 403／+0、WP913 子路徑 PUT 403／+0、帶 PathBase 的 WP914 DELETE 與 QC103 POST 403／+0、相近 WP304／QC extra POST 200／+1、controller alias POST 403／+0；無 DB。

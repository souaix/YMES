# 物料子資料：離線資料來源身分驗證

真 MVC 控制器與真 repository 使用 project reference；假認證及測試 host 僅在 loopback。datasource 固定 `127.0.0.1:15559`、假 username、沒有密碼；程式啟動時檢查此 port 無 listener，可降低但無法消除後續佔用的時序風險；不可改連正式資料庫。測試用 middleware 只把 `NpgsqlException` 轉為 503，方便確認資料來源確實無法連線，並非正式錯誤處理。

2026-12-03 合成 19 checks 通過：九項寫入各測缺失／空白 NameIdentifier 為 401；有效身分的 GET 引發 NpgsqlException 並在 QA middleware 顯示 503，確認資料來源不可用。此測試不連正式資料、不驗真登入、權限或資料列。另一個可用資料庫的合成測試及 app-browser 結果見 `tests/isolated/mtl-feature-actor-pg/README.md`；project reference 不獨立保證 DLL byte provenance。

```powershell
dotnet restore tests/isolated/mtl-feature-actor-offline/MtlFeatureActorOffline.csproj
dotnet build tests/isolated/mtl-feature-actor-offline/MtlFeatureActorOffline.csproj --no-restore -m:1
dotnet tests/isolated/mtl-feature-actor-offline/bin/Debug/net9.0/MtlFeatureActorOffline.dll
```

測試使用 HTTP port 53641，結束即停止。測試不會啟動或修改資料庫。

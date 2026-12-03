# QC108 寫入 actor 合成 HTTP 回歸

此測試以 source-link 編譯真實 `Qc108Controller`、ASP.NET Core MVC 路由與授權 filter；認證 handler 和 repository 是本測試的合成替身。Kestrel 僅監聽 loopback 隨機 port，記憶體 repository 不使用資料庫；注入的 NpgsqlDataSource 固定無效本機 port 1，不含憑證。測試 header 只存在本測試 host，不能作為正式身份機制。

2026-12-03 本機結果：修前四個有效 POST／PUT／DELETE／approve 請求，合成已認證 principal 僅有 `Name=QA-ALIAS` 時，均進入記憶體 repository 並以該 Name 作 actor。修後四個寫入各測匿名、缺 NameIdentifier、空白 NameIdentifier、僅 Name：共 16 項回 401 且 repository read／write 次數不變；各以 `NameIdentifier=QA-A`、`Name=QA-ALIAS` 測試共 4 項成功，actor 均為 QA-A。另驗 name-only GET 保留既有授權行為、匿名 GET 401，以及 missing ID 與 valid ID 對 malformed JSON 分別 401／400，共 24 項。修前是合成路由重現，不是正式資料已被更改的證據。

修前控制器快照 `Qc108Controller.baseline.cs.txt` 為原檔內容的 LF 副本（CRLF 工作樹原檔 SHA `e38e64726fffa3cedf4ed123a3ebcd1b38998d5b3464419b3a6adf840e075dbf`），scoped `.gitattributes` 固定快照 LF；只在 `Qc108Baseline=true` 時編譯。候選模式 source-link 現行 controller，執行前以原始 bytes SHA 白名單核對 baseline／候選，並拒絕編譯模式與執行參數不一致。候選 CRLF SHA `116dbb35b9d1a1e241468a6f0eb51070653c4041ac9bcf06145c6c2003be2c66`、同內容 LF SHA `aaecd51e4c3470411b6bea0524a37731b3ea95df6753e54de62be26653e0b7a8`。source 磁碟 hash 和編譯條件無法單獨證明已執行 DLL 的 bytes；每次切換模式須先 clean 再編譯。

從 repository root，使用本機已有套件的情況下可執行：

```powershell
dotnet restore tests/isolated/qc108-actor-http/Qc108ActorHttp.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet clean tests/isolated/qc108-actor-http/Qc108ActorHttp.csproj -p:Qc108Baseline=false --verbosity quiet
dotnet run --no-restore --project tests/isolated/qc108-actor-http/Qc108ActorHttp.csproj -p:Qc108Baseline=true -- --baseline
dotnet clean tests/isolated/qc108-actor-http/Qc108ActorHttp.csproj -p:Qc108Baseline=true --verbosity quiet
dotnet run --no-restore --project tests/isolated/qc108-actor-http/Qc108ActorHttp.csproj -p:Qc108Baseline=false
```

這些命令的空 feed 是家用機器本機路徑，其他環境須自行準備空 feed 及套件快取。未連 PostgreSQL 或真 cookie provider，未驗 Function／data ACL、repository／交易、正式資料、部署或其他 controller。GET 的 Name fallback 仍可能用於現有日誌；本次 filter 只阻擋四個寫入缺少有效 NameIdentifier，並不建立完整授權策略。

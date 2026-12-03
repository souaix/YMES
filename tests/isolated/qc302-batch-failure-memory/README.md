# QC302 管制圖逐列匯入失聯：真 MVC／合成執行器

在 repo 根目錄執行 `powershell -NoProfile -File tests/isolated/qc302-batch-failure-memory/run.ps1`，需 .NET 9 與本機 NuGet cache 中的 Npgsql／ExcelDataReader；還原指定本機 cache。

腳本先對本 checkout 的 QC302 repository、controller、models 及編譯依賴逐一核對磁碟 bytes SHA-256；不符即停止。然後僅在此測試目錄 `obj` 產生 repository 測試副本，以合成記憶體 executor 替換 QC302 的 `ImportOne`，保留真 `Import` 批次迴圈、catch、controller 與 models。真 ASP.NET MVC host 綁定 loopback 隨機 port，使用假認證與本機 HTTP；沒有修改產品程式。controller 必須注入 datasource，測試提供僅指向 loopback port 1 的無憑證 sentinel；替代 executor 不會開啟它，測試沒有連資料庫。host 結束後停止。替身移除 datasource 的使用，所以 build 有 CS9113 未使用參數警告。

2026-12-03 的 15 項檢查通過：三列成功均返回；第二列合成規則失敗時仍回各列並繼續；第二列在合成記憶體效果前／後分別丟出 `NpgsqlException` 時，皆回 HTTP 500、第一列累積結果未回、第三列未呼叫，第一列合成效果存在而第二列效果分別不存在／存在。記憶體效果不是 PostgreSQL commit、rollback 或實際故障時序。真 repository 每列使用獨立交易，但此測試不能判定真實失聯時哪列已提交，也不能據此自動重送。

假認證不是正式 cookie 或 Function/data ACL；未測真 DB、真 provider 失聯、HTTP 代理、瀏覽器或部署。來源 hash 是測試當時磁碟 bytes 的防誤測，不代表已部署 DLL 的來源；hash 與後續讀檔非原子，需要可信且不被並行修改的工作樹，不同 checkout／換行或來源變更會拒絕，需先獨立審核。測試沒有持久化對帳或冪等能力。

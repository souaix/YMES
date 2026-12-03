# QC214 批次回應中斷：真 MVC／合成執行器

在 repo 根目錄執行 `powershell -NoProfile -File tests/isolated/qc214-batch-failure-memory/run.ps1`。需要 .NET 9 與已存在本機 NuGet cache 的 Npgsql／ExcelDataReader；還原指定本機 cache，不使用遠端套件來源。

腳本先對同一 checkout 的 QC214 repository、controller、models 及編譯所需其他來源逐一核對原始 bytes SHA-256；不符即停止。之後在本測試目錄的 `obj` 產生 repository 測試副本，只用記憶體 executor 替換 `ProcessOne`，保留真實 `Process`、逐列 catch、controller 和 DTO；不修改產品程式。經每次 Rebuild 後啟動真 ASP.NET MVC loopback host 和合成認證，以 `HttpClient` 發送合成資料。供 controller 建構使用的 datasource 僅是指向 loopback port 1 的無憑證 sentinel；替換的 executor 不會開啟連線，測試不連接任何資料庫。單次 host 停止並釋放後結束。build 的 CS9113 是測試副本中 datasource 參數因替換而未使用。

2026-12-03 共 15 項檢查通過：三列成功全部回報；第二列合成業務規則錯誤仍回各列結果並繼續；第二列在合成記憶體效果之前／之後分別丟出 `NpgsqlException` 時，兩者均為 HTTP 500、第一列已累積的結果未回、第三列未呼叫；第一列合成效果已執行，第二列效果分別不存在／存在。此處的「效果」是記憶體列表，僅用來證明 controller／批次流程無法向 client 傳回先前結果，**不是 PostgreSQL commit、rollback 或實際連線時序**。真 repository 原本每列使用獨立交易，但此測試無法判定正式中斷時哪一列已提交，也不能據此自動重送。

假認證不是正式 cookie／Function/data ACL；未測真 DB、真 provider 故障、HTTP 代理、browser 或部署。來源 hash 是此工作樹當時的磁碟 byte guard，不證明正式執行 DLL 的來源；不同 checkout／換行或原始碼變更會拒絕，需重新獨立核查後更新。測試重建副本並執行該輸出，不含持久化對帳或冪等能力。

# QC303 序號原鍵：隔離 PostgreSQL 回歸

僅測合成資料。2026-12-03 使用專用 PostgreSQL 14、loopback `127.0.0.1:15588`、`qc303_key_qa`，由建立者核身分後清理。測試程式在任何 DDL 前核對固定 loopback、port、database、live system ID 與專用目錄，排除已知正式叢集 ID；一次性密碼僅由專用 passfile 讀入，不輸出。**不得指向正式資料庫**。本程式會建立 `YMES` 合成 schema、四張測試表、trigger 和 workflow 假表；須以全新專用資料庫按下列順序執行，不包含啟動或刪除叢集的腳本。測後由建立者核 live ID、目錄、port 與 listener 再清理。

需本機 .NET 9、已安裝的 Npgsql 9.0.3 與 PostgreSQL 14。隔離叢集路徑固定為 `D:\YMes\.tools\qc303-key-pgqa`，該目錄必須由管理者準備 `data`、`cluster-id.txt` 和 `pgpass`。密碼檔預期 `127.0.0.1:15588:*:postgres:<一次性密碼>`；資料庫固定 `qc303_key_qa`。不可把正式密碼放入測試。

在 repo 根目錄執行，還原時可用本機 NuGet cache，避免網路：

```powershell
dotnet restore tests/isolated/qc303-exact-key-pg/Qc303ExactKeyPg.csproj --source "$env:USERPROFILE\.nuget\packages" -p:NuGetAudit=false
dotnet build tests/isolated/qc303-exact-key-pg/Qc303ExactKeyPg.csproj --no-restore -t:Rebuild -p:Qc303Baseline=true
dotnet tests/isolated/qc303-exact-key-pg/bin/Debug/net9.0/Qc303ExactKeyPg.dll --baseline
dotnet build tests/isolated/qc303-exact-key-pg/Qc303ExactKeyPg.csproj --no-restore -t:Rebuild -p:Qc303Baseline=false
dotnet tests/isolated/qc303-exact-key-pg/bin/Debug/net9.0/Qc303ExactKeyPg.dll --candidate
```

不得省略重新建置：編譯旗標只允許所選來源，執行參數與編譯模式不符會在連線前拒絕。修前 source 快照 SHA-256 `18dfdecd92934729cf2ae06872c8c7f49978ec94af5b667fa0b40029c015a5de`，其 bytes 由局部 `.gitattributes` 保留；候選來源 LF SHA-256 `124988bbee559be8f2d9983032a3adc8ea15ed160c332485925856856a14c15f`，預期 CRLF `4850d7e922da415f42265c73d8ef6ff87ae35c75d74a0b4f9d0c0f0d8cee8b33` 依 LF bytes 轉換計算（未在 CRLF checkout 執行）。baseline 使用原始 Models 快照以相容其非 nullable 欄位；候選使用現行 Models。測試由預設輸出 DLL 位置反推該 checkout，檢查其中連結的 repository 磁碟來源 SHA；自行更動 build output 位置不受支援且應失敗。這不證明執行 DLL 的逐位元來源，須依上述模式各自 Rebuild。

2026-12-03 當時版本在全新合成環境測試：修前 2 項通過，重現請求 ` Q ` 被 Trim 而讀取 `Q` 的明細；當時的候選 20 項通過，涵蓋大小寫及空白原鍵與子列、錯誤或不存在鍵、精確更新及 post-commit DTO、原鍵刪除、stale stamp、沒有 workflow 的核准、有 workflow 的 503、trigger 刻意使子表插入失敗後父版本與舊子列均回滾。兩種當時建置均 0 warning／0 error；這些結果不代表之後修改的候選已執行相同資料庫測試。

2026-12-04 再加入 Create／Update 同交易讀回 DTO 與版本必填：新增的兩個故障案例使用合成 trigger 在寫入後使讀回失敗，預期整筆回滾；這些 PostgreSQL 新案例尚未執行，不能把先前通過的結果視為本次驗證。候選 build 成功後可用 `dotnet tests/isolated/qc303-exact-key-pg/bin/Debug/net9.0/Qc303ExactKeyPg.dll --offline-contract` 執行 7 項版本缺漏拒絕，這些只驗證 repository 在建立連線前拒絕，不連資料庫，且已通過。

外部 caller 如依賴大小寫容錯或自動修剪空白，現在需要傳精確原鍵；特殊字元使用 by-key 查詢參數路由，詳相鄰 `qc303-route-http`。非 C locale／Unicode、並發其他 writer 和正式環境尚未驗。儲存值 `DataStamp` 的 NULL／0 混同、QCItem 查詢大小寫歧義、授權及 workflow 服務不在本修正範圍；不代表解決 ABA、行級授權或正式發布。前述 source DDL 僅能證明鍵結構，不能證明原生序號大小寫契約。

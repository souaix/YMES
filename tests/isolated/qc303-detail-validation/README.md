# QC303 規格明細純函式測試

以 source-link 的真 Repository 和 Models，透過 reflection 執行 `ValidateDetails`；未註冊、建立或連線任何資料庫。規格來源為 `docs/modules/QC/品管項目規格.md`：ChartType -1／0／1／2 的首圖儲存 SPCID 0；ChartType 2 的畫面顯示 5，資料庫仍存 0。測試各 ChartType 與 SpecLineType 0／1／2／3、正序與逆序，檢查 SPCID 0 的上下限而非陣列第一列；並檢查重複／缺少 SPCID。

```powershell
dotnet restore tests/isolated/qc303-detail-validation/Qc303DetailValidation.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet build tests/isolated/qc303-detail-validation/Qc303DetailValidation.csproj --no-restore -t:Rebuild -p:Qc303Baseline=true
dotnet tests/isolated/qc303-detail-validation/bin/Debug/net9.0/Qc303DetailValidation.dll --baseline
dotnet build tests/isolated/qc303-detail-validation/Qc303DetailValidation.csproj --no-restore -t:Rebuild -p:Qc303Baseline=false
dotnet tests/isolated/qc303-detail-validation/bin/Debug/net9.0/Qc303DetailValidation.dll --candidate
```

第一個測試使用 `qc303-exact-key-pg` 中的修前 Repository／Models 快照，確認舊版能接受將無上下限的 SPCID 0 移到最後；第二個測試驗證目前候選 82 項。這不證明資料庫、交易、部署或實際來源資料狀況。每次切換模式均須如上重建。

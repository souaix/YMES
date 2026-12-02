# RT702 生產週期累計隔離候選

此資料夾僅依既有 [RT702 維護規格](../../../docs/modules/RPT/產品生產週期查詢_RT702.md) 形成純算術候選；本次未直接存取或執行公司端 WinForms／Core，未連資料庫、API、正式設定，也未部署。

呼叫端須先完成授權及查詢，提供**同一 ProductNo／ProductName／OP 群組**的完整、已篩選、非 NULL 且已經依核准 provider 契約轉換的 decimal elapsed seconds。候選先加總秒數再除以 3600，回傳未格式化小時數；**不是平均值**。它不解析 timestamp、不確認時間欄型別／時區，也不套 status、日期條件或權限。

空集合回傳 null，實際 0 秒回 0；這是候選的介面設計，不推定 Legacy SQL 全 NULL、無資料欄位或畫面預設值。負時長原樣運算、decimal 加總溢位拋錯，並不代表來源允許負時間。未做顯示位數捨入與格式化，但 decimal 除法對循環小數仍有有限精度，並非完全無損；正式畫面的兩位小數、捨入模式及序列化仍須確認。

接正式端前須核 Oracle DATE 相減、SQL Server `DATEDIFF(second)` 與 PostgreSQL timestamp 的秒數邊界與小數精度；SQL Server 的整秒邊界計數不必然等同精確 elapsed seconds。也須核 Start／End NULL、篩選時間含界、ReportMode、ProductNo 跨版本／名稱分組、OP 可見欄位／Function ACL、資料範圍、查詢成本與是否允許負時長；不把 DEV 假資料或本函式當正式契約。

離線執行：

```powershell
dotnet restore Rt702Cycle.csproj --source ./empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project Rt702Cycle.csproj
```

2026-12-02 在 .NET SDK 9.0.306 執行 11 項合成測試通過、exit 0；另一 agent 獨立靜態複審未見純運算阻擋，提醒 decimal 有限精度及上游日期／分組契約未確認。測試不代表正式查詢完成。

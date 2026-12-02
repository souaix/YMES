# RT703 良率公式隔離候選

本資料夾僅為家用端依既有 [RT703 維護規格](../../../docs/modules/RPT/產品良率查詢_ONLINE_YIELD_RT703.md) 整理的純計算候選，未連資料庫、API 或正式參數，未部署。規格轉述 Legacy `funRPTYield`；本次未取得或執行公司端 WinForms／Core。

呼叫端須先提供**完整、已授權、已篩選、已聚合、非 NULL 的** Good／Scrap／Defect 數量，不能把來源截斷、部分頁面或未授權列當完整結果。`Calculate` 以 decimal 回傳比例（1 = 100%），模式 0 是 `(Good−Defect)/(Good+Scrap)`，模式 1 是 `Good/(Good+Scrap)`；`Combine` 先加總各日數量，避免錯誤平均每日百分比。此程式不做四捨五入或百分比顯示。

零分母以 nullable `null` 表示，供上層明確處理；它不是對 Legacy UI 顯示的結論（來源矩陣與明細圖的零分母呈現不同）。空日資料拒絕，不默認為零。候選只接受模式 0／1；Legacy 規格描述其他值走 Good 模式，兩者不同，正式設定缺值／非法值及相容策略須另決定。Defect > Good／負數數量依算術原值計算，沒有猜測資料庫約束；decimal 溢位拋錯。

尚須另核：SQL `Status=1`、`GoodQty IS NOT NULL` 與 NULL 彙總、每日日期及時區、產品跨版本／名稱分組、OP 欄位與資料權限、來源條件／report mode、零分母顯示及 Legacy 格式化。這個候選不能代替上述行為或作為正式端點。

離線執行：

```powershell
dotnet restore Rt703Formula.csproj --source ./empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project Rt703Formula.csproj
```

2026-12-02 在本機 .NET SDK 9.0.306 執行，15 項合成測試通過、exit 0。另一 agent 獨立靜態複審此純運算未見阻擋；再次提醒模式非法值差異，以及 nullable Scrap／Defect 的資料庫 SUM／跨日轉換尚未驗證。測試不代表正式報表已完成。

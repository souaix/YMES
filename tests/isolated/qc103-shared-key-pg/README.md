# QC201 已存抽樣計劃原鍵：合成 PostgreSQL 測試

本測試連結實際 `QcSamplingPlanReference`、`Qc201Repository`、`Qc201Repository.Relations` 及必要模型／identity guard；只用獨立合成 PostgreSQL，不使用正式 API、認證、DB 或業務資料。測試前必須先自行建立專用 PG14 叢集／空 database、隨機密碼與 ID 檔；程式不建立或清理叢集。只有確認 `127.0.0.1:15586`、`qc103_shared_qa`、固定專用 data directory、live system identifier 與本機 ID 檔一致且不等於已知正式 ID 才建立合成 schema。**不可對正式或其他現有叢集執行。**

2026-12-03，前版同核心測試在全新 disposable PG14 實際執行兩次：舊版 helper 將既存原鍵 ` PLAN ` 指向另一筆 `PLAN`，真 QC201 `SaveParameters` 因而在「原鍵未核准、去空白另一筆已核准」的合成情境提交。候選僅給此 caller 加 `preservePlanNo:true`：同情境回 422 且子資料／DataStamp 未變；原鍵核准後取其正確參數並成功保存；大小寫雙父 409 且無變更；唯一父項保留 legacy 大小寫不同的子參數；已存父引用大小寫不符則拒絕且無變更。測試在第二輪才加入後兩個真 QC201 caller 斷言。以上不是正式資料曾出錯的證據。

獨立 app-browser 以本機 QA 簡頁、固定假 actor 及真 QC201 repository 操作專用合成 PG：原鍵未核准回 422、`before`／stamp 0 不變；原鍵已核准成功 `after`／stamp 1，狀態頁確認兩組結果。該頁不是正式 QC201 UI、真 MVC 認證或 Function/data ACL。測畢分別核 live cluster 身分／路徑後停止，55323／15586 無 listener，合成資料與一次性憑證已清理。

`Qc201Repository.Relations.baseline.cs.txt` 是已驗原始 bytes 的測試專用快照，僅在 `Qc201Baseline=true` 時編譯；候選模式連結工作樹現行檔。模式不匹配及磁碟 source SHA 不符均在連 DB 前拒絕。快照有 scoped `-text` 保持 bytes。**條件編譯與 guard 是在上述實測後加入，目前只做靜態複審與編譯檢查，尚未使用該新版 harness 重跑 PG**；磁碟 SHA 或條件符號不證明編譯 DLL 位元來源。不同 checkout 換行也可能使其他 source hash 不符而拒絕執行。

重現前先確認安全叢集身分並檢視程式中的固定路徑／目標。需各自使用全新空的專用叢集，避免測試 schema 已存在；每次執行後先核 live 身分與路徑再停止及清除。以下命令從 repo root 執行，兩種模式分別乾淨 build，切換時不得沿用上一模式 DLL：

```powershell
dotnet clean tests/isolated/qc103-shared-key-pg/Qc103SharedKeyPg.csproj
dotnet run --project tests/isolated/qc103-shared-key-pg/Qc103SharedKeyPg.csproj -p:Qc201Baseline=true -p:NuGetAudit=false
# 清理第一個專用叢集，建立另一個全新專用叢集並再次核對目標後：
dotnet clean tests/isolated/qc103-shared-key-pg/Qc103SharedKeyPg.csproj
dotnet run --project tests/isolated/qc103-shared-key-pg/Qc103SharedKeyPg.csproj -p:Qc201Baseline=false -p:NuGetAudit=false -- --candidate
```

## Caller 盤點與界線

| 呼叫位置 | 目前可見的鍵來源及處理 | 本次 |
| --- | --- | --- |
| QC103 `Parameters` | 請求身分先走 `Identity`，helper 使用 `preservePlanNo:true` | 保留既有行為 |
| QC201 `SaveParameters` | 已鎖定的資料庫 parent `PlanNo`；舊路徑交由 helper `.Trim()` | 此次限定改為保留原始父鍵 |
| QC201 `EnsureLookups`、Copy 與 SamplePlanChanges | 主檔／轉換輸入先經 `Code`；Copy 的 `DatabaseOrder` 又執行 lower/btrim，部分來源為既存資料 | 未改；來源識別與碰撞仍需逐路驗證 |
| QC212 `ValidatePlan` | 請求值經 `Code`；Wafer 另走不同表與正規化 | 未改、未驗 Wafer |
| QC214／QC215 import | `Get`／`Code` 已去空白，PlanNo 另大寫 | 未改；不能從本測試推論 import 安全 |
| QC301 `ValidatePlan` | 請求或既存 chart 的 PlanNo 進一步 `.Trim()`；查詢參數端點另透過 QC103 | 未改；既存原鍵風險仍需核對 |
| QC302 `ValidatePlanIfProvided` | 匯入 row 的 `Get` 已 `.Trim()` | 未改、未驗此 caller |

helper 的 parent `FOR SHARE`、legacy child 大小寫相容與目前防歧義不是對其他不配合 writer 的全域保證；父子跨交易並發、ABA、正式 Function/data scope、撤權與來源版本仍需獨立設計／驗證。本次未部署，也不更動現行 gateway 防護。

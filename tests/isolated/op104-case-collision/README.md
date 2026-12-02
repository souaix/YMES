# OP104 作業站原始鍵隔離回歸

只使用新建、可丟棄的 loopback PostgreSQL 14 合成叢集，程式固定 `127.0.0.1:15565/op104_case_qa`，寫入前核驗 live cluster ID、port、database、data directory 並拒絕已知正式 cluster ID；不接受外部連線字串、不使用正式憑證。測試用 project reference 執行工作樹真 `PostgresOperationRepository`，schema／角色／資料與 trigger 皆為合成，非正式資料。project reference／磁碟檔 hash 不獨立證明 DLL byte provenance。

2026-12-03 修正前以真 repository 與合成 PostgreSQL 確認：同一狀態／DataStamp 的 `QA-APP`、`qa-app`，單次 Approve 成功卻改兩列；`QA-RET`、`qa-ret` 單次停用也改兩列。這不能證明正式庫存在碰撞或曾經發生誤改。

候選本機 29 項通過：歧義讀取／核准／停用／實刪／更新拒絕且原列不變、同名新增拒絕、唯一大小寫與空白 legacy key 讀取／更新／停用、正常新增與實刪、padded 群組引用阻擋、stale stamp 拒絕。測試專用 trigger 模擬 0 rows affected 及交易內副作用，驗證失敗回滾；兩個核准均先等待另一交易的 parent SHARE lock，放行後只有一個成功；另一專用 trigger 暫停原鍵更新，非合作 synthetic writer 插入折疊別名後，候選只更動已選定的原始列，後續歧義讀取拒絕。

測試後由另一代理核 live ID／loopback／port／database／data directory 與祖先路徑非 reparse，停止並清理專用叢集、合成資料及一次性憑證；15565 已釋放。僅驗指定 synthetic schedule，不涵蓋所有跨 writer 引用競態、Unicode lower／來源 collation、真 HTTP／權限、正式資料或部署；來源的非零狀態編輯、CPass/SPC 與全部業務副作用不是本測試範圍。`DataStamp` 的 NULL 與 0 仍被 `COALESCE` 視為相同；退役是否受群組引用阻擋待公司核對。

需先獨立建立空白專屬測試叢集、指定 DB、`cluster-id.txt` 與一次性 `pgpass.txt`，再由 repository 根目錄執行：

```powershell
dotnet build tests/isolated/op104-case-collision/Op104CaseCollision.csproj -p:NuGetAudit=false -m:1
dotnet run --no-build --project tests/isolated/op104-case-collision/Op104CaseCollision.csproj
```

測試建立 schema，只能在新的空白專用資料庫執行；失敗可能留下合成物件。重跑須另建隔離叢集，結束後先驗證 live identity 和路徑再清理，切勿對其他庫做清理。正式 API 在獨立審查、部署及驗證前仍是舊版。

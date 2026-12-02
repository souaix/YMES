# WP303 序號檢查競態：本機隔離測試

只在新建、可丟棄的本機 PG14 執行；程式固定 `127.0.0.1:15552/wp303_race_qa`，連線後核對完整 data directory 和一次性 cluster ID，明確拒絕已知正式 cluster ID。不接受外部傳入 connection string。測試只建立合成 schema、資料和測試專用 trigger；不連正式資料庫，不註冊 API，不修改正式程式或正式 schema。

測試直接 source-link 本工作樹的 WP303 repository、DTO 與 version token；這不獨立證明執行 DLL 的 byte provenance。依來源 CREATE-only 建立 Status／Log 的複合鍵；設備、耗品表是只包含測試必要欄位的合成縮減模型。trigger 只是測試 barrier，並非產品設計：它在真實 `CreateAsync` 完成歷程序號查詢後、Status INSERT 前等待另一連線持有的 advisory lock。`pg_stat_activity` 觀察等待狀態，再安排第二個 synthetic writer；不依睡眠推定排序。

兩組均使用相同的合成 ConsumeNo／ConsumeSeq，兩個不同 EquipmentNo：

- 不配合同鎖的直接 history INSERT 在候選完成檢查後先提交，候選隨後提交；核對該序號的合成現況與歷程。
- 第二個 synthetic writer 有取得同一把 ConsumeNo lock，測試先證明鎖被候選持有，隨後候選先提交，writer 才能取得鎖與寫入。此 synthetic writer 僅示範加鎖但未重新執行業務檢查，不能代表任何現有正式 writer。

2026-12-03 以本機獨立 PG 14.25 實測 exit 0：兩個真 `CreateAsync` 均到達查詢後 barrier。不配合同鎖時另一交易先提交，候選後提交；配合同鎖時 `pg_try_advisory_xact_lock` 明確回 false，候選提交後另一交易才取得鎖並提交。兩組最後均為同一 ConsumeNo／ConsumeSeq 各有 1 筆現況和 1 筆不同 EquipmentNo 的歷程。第二組只證明單靠鎖而不重新檢查的合成 writer 並不自動保證跨表約束；不推定真實 writer 會這樣執行。

本次 on-disk `Program.cs` SHA-256 `4398221bc5711ff795f3c667d4bfab94c8a511a7bac93ab526981b883b31ad22`，source-link 的 repository SHA-256 `33202a2af02d1b2c0777b1ddf713e82c83c1d8dbdba2dd9d4e8dcbd7fbf9404e`，這些不是 DLL byte provenance。這個測試評估特定 `CreateAsync` 時序，不涵蓋 Reset、所有外部 writer、真實資料、登入、權限、完整業務契約或部署；有無允許現況與歷程使用同序號須由來源需求確認。建議在正式契約與所有寫入端核實前保留現有防護，不要直接新增來源未證實的 unique constraint。

測試後獨立核對 live system ID、loopback、port、database、data directory 及祖先非 reparse，停止專用叢集；15552 已釋放、專用資料及一次性憑證已清除。

在專屬叢集安全啟動、建立一次性帳密與 identity 檔後，由工作樹根目錄執行：

```powershell
dotnet build tests/isolated/wp303-sequence-race/Wp303SequenceRace.csproj -p:NuGetAudit=false
dotnet run --no-build --project tests/isolated/wp303-sequence-race/Wp303SequenceRace.csproj
```

測試在新的空白專用 DB 執行一次；重跑應新建獨立叢集，勿清除其他資料。結束後須先核對 live data directory、cluster ID、loopback、port 和目錄非 reparse，再停止並清除該專屬叢集及一次性憑證。

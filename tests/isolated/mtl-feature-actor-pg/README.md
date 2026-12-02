# 物料子資料寫入身分：隔離 PostgreSQL／HTTP 測試

本測試使用 project reference 建置工作樹的真 `MaterialFeaturesController` 與 `PostgresMasterDataRepository`，假認證、本機合成 PostgreSQL 14 及測試專用角色；不使用正式 DB 或憑證，不是完整 Vue、真登入、Function ACL 或正式部署驗證。工作樹可能含其他未完成變更，build 產物不可直接作為發行版本；project reference 和磁碟檔 hash 不獨立證明已編 DLL 的 byte provenance。

2026-12-03 修正前真 MVC 合成基線：已認證但缺 NameIdentifier 時空 import 回 200。修正後 41 checks 通過：九項寫入各以缺與空白 claim 測 401，逐次檢查測試 application 的 PostgreSQL activity 快照為零；空白 claim 的 GET 仍可讀；有效 `QA-ACTOR` 新增、修改供應商對應後，合成表的 creator/reviser 均為該 NameIdentifier。app-browser 同一隔離 host 驗空 import 缺身分 401、有身分 200。activity 為事後快照，不能單憑此宣稱完整連線遙測；未驗真 cookie、功能權限與其他控制器。

程式只接受 `127.0.0.1:15558`、`mtlfeature_actor_test2`、固定測試 data directory、一次性 cluster ID 和 passfile，並拒絕已知正式 cluster ID。它在確認目標後建立合成 schema、role、資料表與資料；測試角色僅授予測試所需權限，失敗可能留存合成資料。不可連正式叢集或使用正式憑證。測試前由操作者獨立建立空白且可丟棄的測試叢集及 DB，測試後先核對 live 身分及路徑再停止與清理；本 repo 不含自動啟停／刪除腳本。此處固定一次性資料目錄檔案路徑見程式；如環境不同，須明確審核並調整測試副本的 guard，不可指向正式環境。

```powershell
dotnet restore tests/isolated/mtl-feature-actor-pg/MtlFeatureActorPg.csproj
dotnet build tests/isolated/mtl-feature-actor-pg/MtlFeatureActorPg.csproj --no-restore -m:1
dotnet tests/isolated/mtl-feature-actor-pg/bin/Debug/net9.0/MtlFeatureActorPg.dll
```

測試成功後 `http://127.0.0.1:53640/` 保持開啟，Ctrl+C 停止。當次測試結束後已核對叢集 ID、loopback、port、data directory 及祖先無 reparse，停止並清理測試資料與一次性憑證；沒有改正式資料。`--baseline` 只適用修正前程式碼，不能用來驗證目前候選。

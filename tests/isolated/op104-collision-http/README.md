# OP104 作業站鍵值：隔離 MVC／HTTP 測試

2026-12-03 用 project reference 建置工作樹的真實 `MasterDataController`、`PostgresMasterDataRepository`、`PostgresOperationRepository`，使用假 `QA` 認證與全新本機合成 PostgreSQL。測試只接受 `127.0.0.1:15566/op104_http_qa`、固定 data directory，連線後核對 live ID／host／port／database／data directory 並拒絕已知正式 ID；不接受外部連線字串或正式憑證。測試在空白專用庫建立合成表及最小 SELECT／UPDATE 角色，不與正式資料連線。

真 MVC 自動 HTTP 測試通過：兩個大小寫不同的合成 OPNo 核准返回 409，DB 確認兩筆 state 0／stamp 5 未變；唯一合成 OPNo 核准返回 200，DB 確認單筆 state 2／stamp 6。額外的 browser 用列與自動測試列分開。

主控端 `http://127.0.0.1:53632/` 只綁 loopback；入口 middleware 僅開放首頁、合成結果狀態、四條固定合成核准路由，禁止其他 API。頁面可按「核對衝突與單筆核准」，預期 409／200 與三筆合成資料狀態。頁面使用假 principal，無正式登入或正式 ACL。操作一旦成功會改變隔離資料，重複按下的唯一列不再保持初始狀態；需要重測時應重建專用隔離庫。

app-browser 實際按鈕結果：大小寫衝突 409、唯一核准 200；`QA-BROWSER`／`qa-browser` 均 state 0、stamp 5，`QA-BROWSER-ONE` 為 state 2、stamp 6。這是合成 host 的操作記錄，不代表正式站已修復。

測試後 host 已停止；另一代理核對 live cluster ID、loopback／port／database／data directory 和路徑祖先非 reparse 後停止專用 PG，15566 已釋放，合成資料及一次性憑證已清理。

本測試不代表正式資料、真實 cookie、Function／資料範圍授權、完整 UI、刪除或所有併發路徑已驗證。測試 host 執行時會建立 schema、role 和合成資料，只能用新的空白專用庫；失敗可能留下資料，結束後需先核 live ID／data directory／port／DB 及目錄非 reparse，再停止與清理專用叢集和一次性憑證。project reference 與 on-disk hash 不獨立證明 DLL byte provenance；不可把此 build 當成正式發行。

```powershell
dotnet build tests/isolated/op104-collision-http/Op104CollisionHttp.csproj -p:NuGetAudit=false -m:1
dotnet run --no-build --project tests/isolated/op104-collision-http/Op104CollisionHttp.csproj
```

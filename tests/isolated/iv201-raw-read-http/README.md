# IV201 原料庫存唯讀 API 候選

執行：

```powershell
dotnet run --project tests/isolated/iv201-raw-read-http/Iv201RawReadHttp.csproj --no-restore
```

真 ASP.NET MVC／loopback、合成登入與記憶體 source 驗證登入、三個 GET、精確鍵、異常／重複參數、大小上限、分頁、無 source、結果範圍及排序、精確小數字串、nullable 日期、無寫入路由。SQL 常數形狀檢查僅核對原始文字，並未執行 SQL，也不證明 PostgreSQL 行為、唯讀交易或 driver 型別。

2026-12-04 共 38 項通過並經獨立複審重跑；完整 API build 成功。app-browser 真 MVC／記憶體 source 合成站驗三查詢 200，特殊庫房鍵 ` A/%a `、page 2／size 1、hasMore、精確小數 `99999999.99999999`，明細鍵 `x/%`、null 與時間保留；四個缺／重複鍵為 400／source 呼叫 +0，匿名三路 401／+0，缺 source、排序錯誤及 source 失敗為 503。

API 的數量欄位為十進位字串，避免 JavaScript number 丟失 NUMBER(16,8) 精度；頁面只回 pageSize 筆並以 hasMore 告知仍有資料。OFFSET 分頁不同請求不共用快照，併發變更時可能重複或遺漏列。明細日期要求 timestamp without time zone；必須先實際核對 PG 型別以免日期時間精度遺失。

source 尚未註冊；未建立 RAW／Locator 表、未接正式頁、未連資料庫、未部署。公司 MESTEST metadata 與目標部署版是否一致、表結構及權限尚待確認；SQL 的 JOIN、collation、server encoding、日期、精度與權限均需隔離 PostgreSQL 實測。六種 Confirm 及交易不屬於此候選。

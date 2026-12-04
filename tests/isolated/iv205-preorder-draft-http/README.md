# IV205 未確認預訂單唯讀 API 候選

```powershell
dotnet run --project tests/isolated/iv205-preorder-draft-http/Iv205PreOrderDraftHttp.csproj --no-restore
```

真 MVC／loopback、合成登入與記憶體 source 共 36 項：單頭及父單限定 State=0、精確原始單號、空／重複／未知條件、分頁、資料狀態與排序錯誤、nullable 欄位、數量精確小數及未註冊 source。SQL 檢查僅核原始文字形狀，未執行 PostgreSQL；完整 API build 通過。

2026-12-04 獨立複審重跑 36 項通過。app-browser 合成站驗主檔／明細 200、原鍵 ` A/%a `、State=0、nullable 欄位、Qty `99999999.99999999`、hasMore；五項缺失／重複／未知參數 400 且 source 呼叫 +0、匿名兩路 401／+0、缺 source 503／+0、非草稿狀態 503。

單號 optional 的查詢採 exact，明細必須指定單號。Qty 和 DataStamp 以精確十進位字串／null 回應；OFFSET 跨請求不保證一致快照。

source 未註冊，正式頁未接線、資料表未建立、未連 PG／部署；功能與資料範圍授權、目標來源版、SQL／時間型別／collation 與權限需要隔離驗證。此候選不含單據新增、修改、刪除、序號或預約庫存。

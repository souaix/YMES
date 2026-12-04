# IV210 預訂單記錄唯讀 API 候選

```powershell
dotnet run --project tests/isolated/iv210-preorder-log-http/Iv210PreOrderLogHttp.csproj --no-restore
```

真 MVC／loopback、合成登入與記憶體 source 共 52 項，涵蓋精確原始鍵、可指定 State 0–4、未選狀態不過濾、日期缺端預設、參數白名單、分頁、明細必填單號、錯誤來源及 Qty 精確字串。SQL 檢查僅核對原始文字，未執行 PostgreSQL。

2026-12-04 獨立複審重編重跑 52 項、完整 API build 通過。app-browser 合成站驗主檔／明細 200、精確鍵 ` A/%a `、Qty `99999999.99999999`、hasMore／null；未篩選狀態 5 回 200，六項缺失／重複／反向／未知條件回 400 且 source 呼叫 +0，`invFrom=2026-12-01` 迄日補為 `3000-01-01 23:59:59`，匿名兩路 401／+0。

INV Date 條件查 Source=4 的 transaction log TicketNo/CreateDate，而非單頭 ConfirmDate。單端日期缺失依來源補 2000-01-01 或 3000-01-01，迄日包含 23:59:59；若 PG 時間含 23:59:59 之後的小數秒，這與 Oracle DATE 秒精度的轉換需另核。OFFSET 分頁跨請求沒有一致快照。

source 未註冊、正式頁未接、資料表未建立、未連 DB 或部署；目標來源版、PG SQL／時間型別／collation／權限及功能與資料範圍授權仍待隔離驗證。此候選不提供預訂、過帳或任何寫入。

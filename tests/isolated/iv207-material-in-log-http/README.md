# IV207 進料單記錄唯讀 API 候選

執行：

```powershell
dotnet run --project tests/isolated/iv207-material-in-log-http/Iv207MaterialInLogHttp.csproj --no-restore
```

真 ASP.NET MVC／loopback、合成登入與記憶體 source 共 52 項通過，包含精確單號／庫房／供應商、指定 State 0–3、未指定狀態保留 source 其他狀態、日期缺端預設、錯誤範圍／重複參數、限量排序、明細必填單號、nullable 欄位與十進位精確字串。測試的 SQL 僅為靜態字串形狀檢查，沒有執行 PostgreSQL。

完整 API build 通過。app-browser 合成站驗單頭／明細 200、原鍵 ` A/%a `、null DataStamp、精確 Qty `99999999.99999999` 與 hasMore，未選狀態可回傳 State=4；五項缺失／重複／反向條件 400 且 source 呼叫 +0，`invFrom=2026-12-01` 補迄日 `3000-01-01 23:59:59`，匿名兩路 401／+0。

入庫日期使用 Source=0 的 TransactionLog TicketNo/CreateDate EXISTS，並非 ConfirmDate；日期單端缺失依來源補 2000-01-01 或 3000-01-01，迄日採含上界 23:59:59。Oracle DATE 為秒精度，PG timestamp 若含 23:59:59 之後的小數秒則本契約不包含，需依實際遷移及產品需求核對。日期範圍反向會回 400；OFFSET 分頁跨請求沒有一致快照。

source 未註冊；正式頁未接線、表尚未建立、未連 PostgreSQL、未部署。SQL／來源版本、時間型別與精度、collation、權限、交易日資料及 JOIN 的真實行為仍需隔離 PG 驗證；本項不包含單據寫入或過帳。

# IV202 待確認進料單唯讀候選

在 repository 根目錄執行：

```powershell
dotnet run --project tests/isolated/iv202-draft-read-http/Iv202DraftReadHttp.csproj --no-restore
```

真 ASP.NET MVC／loopback、合成登入與記憶體 source 測試單頭 State=0、明細必須指定單號並限定 State=0 主檔、精確特殊字元鍵、缺失／重複條件、分頁、錯誤 source、空欄位與精確小數字串。靜態檢查 SQL 字串形狀並未執行 PostgreSQL。

2026-12-04 共 35 項、獨立複審重跑與完整 API build 通過。app-browser 合成站驗證單頭／明細 200，原鍵 ` A/%a `、State=0、null DataStamp、精確 Qty `99999999.99999999`、LimitTime `123.45`、null／時間與 hasMore；四項缺失／重複條件 400 且 source 呼叫 +0、匿名兩路 401／+0、缺 source 503／+0、非草稿狀態 503。

單號篩選限定 exact，是此候選較窄的明確契約；頁面每次最多 100 筆，hasMore 表示還有更多列。Qty、LimitTime 及 nullable DataStamp 以十進位字串／null 回傳。OFFSET 分頁在不同請求之間沒有一致快照。

候選 source 尚未註冊，未建資料表、連 DB、接正式頁或部署。目標環境與 Oracle 來源版、PG DATE／timestamp、排序／權限、LEFT JOIN 與 SQL 實際行為需隔離 PG 驗證；此候選不含單據寫入、Incoming QC、印表或 IV201 入庫過帳。

# IV208 領料單記錄唯讀 API 隔離檢查

執行：`dotnet run --project tests/isolated/iv208-material-out-read-http/Iv208MaterialOutReadHttp.csproj --no-restore`。首次需用本機 NuGet 快取還原。

使用真 MVC、合成身分與記憶體 source，另對 PostgreSQL source 的 SQL 文字做靜態檢查；59 項涵蓋匿名、source 缺失、三路未知參數及錯拼 400、精確鍵及 UTF-8 位元組限制、狀態、日期和頁數邊界、錯誤 source 範圍／順序、nullable 時間、精確小數字串及子表鍵。未篩選狀態時保留 state=4；明確的 UI 條件僅允許 0–3。測試不連資料庫，不證明 SQL 能在 PostgreSQL 執行，亦不驗真 Cookie、功能／資料範圍權限、排序 collation 或正式業務資料。

controller、PostgreSQL source 皆為未正式接線的候選；source 未註冊，部署前仍須完成授權、相依表結構及隔離 PostgreSQL 驗證。未測跨請求資料變動下 OFFSET 分頁的快照一致性。

獨立複審及重新執行 59/59 通過。app-browser 合成站以 controller SHA `4e67677a26f43ace0720753a06394fc0176dda7fc505f6a2f26c3260a12645a9` 驗單頭、明細、元件及精確鍵、數量、null、hasMore、未篩選 state=4；8 項缺失／重複／反向日期／未知條件 400 且 source 呼叫數不增；單邊日期補 3000-01-01 23:59:59，匿名三路 401 且 source 呼叫數不增。這些均使用合成來源，沒有連 PostgreSQL。

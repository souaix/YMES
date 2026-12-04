# 本機 API 既有寫入保護

YMES 的 API 可能直接由本機程式或 Vite 存取，不能只依賴原先遠端 Nginx 的限制。`RestrictedWriteGuard` 放在 `UsePathBase`、`UseRouting` 之後及 CORS、認證和 controller 執行之前，保留原有四個路徑的暫時防護：

| 模組 | 路徑（不含 PathBase） | 目前限制 |
| --- | --- | --- |
| WP303 | `/api/wip/equipment-consume-status` | 僅 GET／HEAD 放行 |
| WP913 | `/api/wip/lot-property-adjust` | 僅 GET／HEAD 放行 |
| WP914 | `/api/wip/hotlot-priority` | 僅 GET／HEAD 放行 |
| QC103 | `/api/qc/sampling-plans` | 僅 GET／HEAD 放行 |

根路徑和子路徑的其他方法均回 HTTP 403，包括 OPTIONS；GET／HEAD 仍依原本路由及授權規則處理，HEAD 不一定有 action。使用 segment 邊界避免誤封 WP304 的 `equipment-consume-status-logs`，QC301 的 sampling-plans 查詢保留。額外檢查已選中的 controller 身分，避免該 controller 日後使用另一個路徑時繞過保護。

合成測試 `dotnet run --project tests/isolated/restricted-write-guard/RestrictedWriteGuard.csproj` 啟動 loopback Kestrel、synthetic controller 和記憶體計數器，不連 PostgreSQL。它檢查四條路徑、大小寫、根和子路徑、方法、可選 `/YMES/API` PathBase、相似名稱的路徑、controller 別名及部分編碼路徑；測試通過不表示所有正規化方式或其他功能都受到防護。

這是維持現行保護，不是四模組原鍵、並發或交易的完整修復，也不阻止直接寫入資料庫、其他 API 或其他服務。實際上線／使用本機 API 前仍須核實四項功能完整契約、部署版本、認證及資料庫授權；不可因 guard 存在而開放既有高風險操作。

app-browser 合成站實際操作 WP303 GET 200／handler +1、POST 403／+0，WP913 子路徑 PUT 403／+0，帶 PathBase 的 WP914 DELETE、QC103 POST 各 403／+0；相近但不同的 WP304 與 QC extra POST 各 200／+1，controller alias POST 403／+0。獨立複審與重跑 180/180 通過。此站使用真 guard、真 Kestrel／合成 controller，未連資料庫，不代表真業務 controller 或正式代理已驗。

# QC303 serial path 端對端綁定隔離檢查

執行 `dotnet run --project tests/isolated/qc303-route-http/Qc303RouteHttp.csproj -p:NuGetAudit=false`。不需要 Npgsql 套件或資料庫；固定啟動 loopback 動態 port Kestrel，使用真 QC303 Controller、真 ASP.NET 路由及 model binding、測試專用驗證與純記憶體 repository。不存在任何 DB 驅動或連線程式。HTTP client 對測試字元使用與前端 `encodeURIComponent` 等效的路徑編碼；此測試未執行 Vue、瀏覽器或正式反向代理。每次要求路由收到的 serial 與原始 serial 完全相同；任一不符合以 exit 1 結束。

2026-12-04 修正前測得 `A/B` 經 `%2F` 編碼到達五個 Controller 方法時均為 `A%2FB`，與真實的 `A%2FB` serial 碰撞；因此可能在原鍵恰好存在且狀態與版本符合時讀取或更動錯誤資料。此為可重現的合成 HTTP route 風險，不代表正式資料已經受影響。

候選新增獨立的 `/api/qc/spec-bases-by-key` 路由，detail 為 `/details`、核准與取消核准分別為 `/approve` 和 `/disapprove`，均以單一 `serial` query parameter 傳原鍵；PUT、DELETE 的 body 不變。原路由保留一般鍵；含 `%`、斜線或反斜線的舊路由請求 fail-closed，需改用新路由。`.`、`..` 作舊路徑會被 client 正規化並拒絕，亦須使用新路由。多個 `serial` 拒絕。真 MVC 隔離測試共 135 項通過，涵蓋五操作、大小寫、首尾空白、特殊字元、斜線／字面 `%2F` 衝突、`.`、`..`、重複 query 和舊 caller 相容；測試不證明 session／授權、事務、PostgreSQL、代理或現場資料狀況。

執行 `node tests/isolated/qc303-route-http/vue-test.cjs` 與 `node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/qc303-route-http/tsconfig.json`。前端 Vue 真 setup／記憶體 renderer／假 fetch 25 項通過，五操作各測 `A/B`、`A%2FB`、`.`、`..`、中文空白加號問號，檢查方法、路由及原始 query 值。此測試不含 DOM、瀏覽器、真登入或 API。

2026-12-04 增加 MVC 版本參數測試後共 183 項通過。Update、Delete、Disapprove 缺少或傳入 null 的 issueState／dataStamp 均在 repository 替身呼叫前 400；Approve 僅必須傳 dataStamp；明確 0 與不帶版本的 Create 可進替身。合成 PostgreSQL 錯誤時，503 回應明示結果未確認，不宣稱已回滾。測試不證明正式資料庫交易或相容所有外部 caller。

前端目前僅 `web/src/components/QcSpecBasisMaster.vue` 呼叫 QC303 路由，五條 detail/update/delete/approve/disapprove 已改 query 原鍵；repo 內未找到其他呼叫者，但無法排除外部 API caller。外部 caller 如傳特殊鍵，需遷移到新端點；此 harness 使用 URI 等效編碼，不能取代實際瀏覽器或外部 caller 測試。

2026-12-04 最新整合再驗重複版本：修前重複／大小寫別名 `dataStamp`、重複 `issueState` 的合成 PUT 回 200 並進入 repository；修後兩路由、四項寫入對重複、大小寫別名與 Unicode escape 別名均回 400、不進 repository，對單一 0／1／-1 及數字字串保留 MVC 綁定。包含既有測試共 263／263；Approve 不要求 issueState，但若同名出現多次亦拒絕。此為真 MVC 加記憶體 repository，非 PostgreSQL／正式 Cookie／代理測試。

最新整合版 app-browser 合成站驗 `A/B`、`A%2FB` 精確保留、重複 serial 400、重複 dataStamp 400 與合法版本修改 200；真 MVC 配記憶體 repository，不是 PostgreSQL、真登入或完整頁。

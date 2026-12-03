# QC214 計量匯入結果：Vue 合成測試

在 repo 根目錄執行：

```powershell
node tests/isolated/qc214-import-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/qc214-import-memory/tsconfig.json
```

需安裝 `web/node_modules` 的 Vue、TypeScript、compiler-sfc。測試在 Vue 記憶體 renderer 載入目前 checkout 的真實元件 setup，替換 DEV flag、確認框與 fetch，合成網址限制 `qc214.synthetic`；不連網路或資料庫，不使用真憑證。先核對原始元件 bytes SHA：CRLF `18a746ba51d6df61d9c1511f7f6ada00c8512cc68d87803e1f49c21084fbf87b`，同版 LF `8c3d44055cbdb5a544d764f01149130007c1148b94ebf246aa13a740a539e463`（後者由 bytes 換行轉換計算，未另在 LF checkout 實跑）。hash 不代表部署資產或編譯結果的來源證明。

2026-12-03 對修前元件 CRLF SHA `5eb62784f9beb359285c39c1b2f91074a890b0d4d903886d192ff38fcb5281e1` 執行 `node tests/isolated/qc214-import-memory/baseline.cjs`，兩項合成檢查重現：假 fetch 失聯後選中資料可再送，HTTP 200 缺少第二列結果時第二列錯標成功。該 baseline 腳本只能在具有相同來源 bytes 的隔離 checkout 重跑；不要為測試覆寫工作樹。另 [MVC 基線](../qc214-batch-failure-memory/README.md) 使用測試副本中的記憶體替身模擬單列效果前後例外，不能證明真 DB commit。

修後 54 項合成檢查涵蓋完整和不完整回應、失聯、unknown 禁重送、Check 不解除未知、選取與忙碌互斥、身分／環境切換、舊 401、範本下載互斥，以及計量專用欄位、SampleSize／ChartType 與請求路徑。另驗 DEV 分使用者及 API base 的 storage、切身分重新載入、空身分與損壞值。預先準備 URL 或取消確認未送出；一旦嘗試 Save，未能確認結果須人工對帳，該元件實例禁止重送；伺服器回報失敗與不明分開顯示，人工重新勾選會提醒先核對。

2026-12-04 追加卸載保護：元件卸載時遞增 context epoch，避免舊 Check／preview／範本回應在離頁後導向登入或啟動下載。修前 `811eae77…` 以新增的合成卸載 Check 401 案例重現 redirect 計數由 0 增為 1；修後 54 項全過，含 Check／preview／範本 401、範本回應後及讀取 body 時卸載不下載，以及元件仍在時正常下載。下載由測試替身記錄 anchor click，不代表真實瀏覽器下載已驗。

DEV 使用 `v2` 加編碼後登入者編號與 API base 組合的 key；原有共用 `v1` 保留，不讀取、搬移或刪除。既存 `v2` 無法解析或欄位結構錯誤時不覆蓋；即使先前載入後其他頁面寫入損壞值，或重新載入 CSV 後執行 Check／Save，寫入前仍拒絕且不更新成功狀態。讀取檢查與寫入不是跨分頁原子操作，不能防止兩者之間的競爭。按 key 分開只是此頁面的預覽資料防混，並非瀏覽器 storage 的安全存取控制，也不代表真 session／ACL 已驗證。

此測試不涵蓋真 DOM、browser、正式 session／Function ACL、HTTP 服務、DB 或真交易；假 fetch 中的效果旗標不是提交證據。未知狀態僅存在元件記憶體，重整、離頁及其他客戶端仍可能重送；服務端持久化 operation ID／冪等尚未實作，Check 或資料值相同亦不能證明哪次提交。

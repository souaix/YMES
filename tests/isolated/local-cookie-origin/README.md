# 家用本機登入 Cookie 與同源 API

`probe.cjs` 只在 `127.0.0.1`／`::1` 的 55389 監聽，提供無資料庫的假登入。app-browser 從 `127.0.0.1` 畫面呼叫 `localhost`，合成登入回 200 但 `/me` 回 401（Cookie 未傳送）；改同源呼叫時登入與 `/me` 均回 200。這是該瀏覽器及 SameSite=Lax 的合成觀察，不是正式帳號或資料庫測試。

`mock-auth.cjs` 只在 `127.0.0.1:55390` 提供合成登入及空選單。Vite 在 55391 使用本次真實 `App.vue`、`VITE_HOME_API_SAME_ORIGIN=true` 和指向假 API 的 Vite proxy；app-browser 選開發區，以合成 `QA` 帳密登入，主選單顯示合成使用者；重新整理後仍登入，登出返回入口。測試不連資料庫、沒有使用正式憑證。驗完 55389／55390／55391 均無 listener。

執行下列配置邏輯測試：

```powershell
node --experimental-strip-types tests/isolated/local-cookie-origin/config.test.mjs
```

12 項檢查涵蓋顯式啟用、非 DEV、非 loopback 頁面、自訂與空白 API、帶路徑、憑證或 query 的 URL。此修正只改啟用選項下、開發區預設本機 `http://localhost:5080`／`127.0.0.1:5080`；正式區、測試區及其他明確指定的開發 API 不改。`Start-HomePcQa.ps1` 啟動新的 Vite 行程時明確設 proxy 及選項；已佔用埠位的既有行程不會自動變更設定。

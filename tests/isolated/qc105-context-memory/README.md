# QC105 合成上下文與操作目標回歸

在 repo 根目錄執行：

```powershell
node tests/isolated/qc105-context-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/qc105-context-memory/tsconfig.json
```

使用 web 已安裝的 Vue、TypeScript 和 Vue SFC compiler、Node 22；按固定 SHA 載入真元件 script setup，以 Vue 記憶體 renderer、兩筆合成資料、記憶體 localStorage 及只接受 `http://qc105.synthetic` 的 fake fetch 測試，沒有網路、正式 API 或 DB。CRLF／LF 同內容各自固定 hash，修改 source 應先複審後更新。

修正前測試重現刪除／核准第一筆回應延遲，切換帳號、API base 或卸載後仍送第二筆；切 DEV 後第二筆寫入假 localStorage。另重現 QA-A Apply 成功但刷新只剩 QA-B 時，編輯快照被換成 QA-B。候選測試覆蓋上下文切換、待回應時鎖定、結果不明、明確成功但刷新失敗、無原列／大小寫差異／重複鍵／狀態差異／缺版本、成功後同一原鍵與新版本連續 Apply、初始查詢／併發 GET 和舊 401。

來源 `ReasonType` 可為 NULL：既有 null 的修改應保留 null，不靜默變為 0；缺少欄位或非法型別不開啟編輯，真正數字 0 有效。新增與複製須明確選擇有效類別；測試也覆蓋將 null 明確改選為 0。刷新後類別與剛送出不一致時保護原編輯快照。

限制重送只存在目前元件生命週期，人工確認不等於伺服器冪等；重新整理、重新開頁及其他裝置仍需正式 server 的持久化冪等／對帳。測試不驗真 DOM、完整 App、正式 API/DB、資料權限或 workflow。app-browser 須另用隔離合成 host 驗證。

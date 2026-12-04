# ML103 批次操作隔離測試

在 repository 根目錄執行：

```powershell
node tests/isolated/ml103-batch-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/ml103-batch-memory/tsconfig.json
```

測試固定真 Vue 元件 SHA、記憶體 renderer、合成身份與假 API，不連正式 API 或 DB。修前重現切使用者、API、DEV、卸載後仍送舊批次，舊 401 跳轉，以及屬性查詢與失聯重送風險；也重現供應商回覆反序覆蓋及缺版本被當 0。目前 29 項測正常雙筆、在途與失聯鎖定、先前成功數、明確鍵／狀態／版本、刷新失敗、供應商清單反序及面板鎖、子窗背景、options 切換、舊 save 回應、建立鍵正規化與篩選後清除隱藏選取。此檢查不涵蓋 Import 的部分提交／失聯、持久防重、真登入或正式資料庫；整站型檢超過 Node 預設 heap，僅元件局部型檢已通過。

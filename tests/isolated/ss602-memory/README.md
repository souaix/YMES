# SS602 合成程序與 Interface 回歸

```powershell
node tests/isolated/ss602-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/ss602-memory/tsconfig.json
```

以真 Vue script setup、記憶體 renderer 與元件自帶的合成資料檢查 Interface 新增／必要欄位／重複地址、Apply 轉編輯及 Confirm、主檔複製 Apply／Confirm、刪除確認與取消、只刪指定 Interface、不相容的監控類型。測試不注入 fetch、不連 API、Agent 或資料庫，不觸及真網址或檔案。

實測 LF 元件 SHA-256 `9c6d3a81b9d0d3556680cb4f7fcef63e88efc9f74e88354be154d566b5b42250`；候選 CRLF SHA `7bb29d22e2788e5ffcc3dd87d4a91698396b4658afcc79726aa1e6b684256d29` 由換行轉換計算，尚未在 CRLF checkout 實測。測試核對原始 bytes，不修改元件或產品資料。本測試不代表瀏覽器、完整 App 或正式 API、權限及資料庫驗證。

2026-12-04 另以 app-browser 操作相同元件的隔離合成站，驗 Interface 空值、新增修改與刪除、複製程序及刪除合成複本；詳模組文件。這不代表完整 App 或正式 API／資料庫驗收。

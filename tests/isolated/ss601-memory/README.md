# SS601 合成節點與關聯回歸

在 repository root 執行：

```powershell
node tests/isolated/ss601-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/ss601-memory/tsconfig.json
```

以真 Vue script setup、記憶體 renderer、測試用 confirm 與元件自帶合成資料，覆蓋搜尋後新增及 Apply／Confirm、修改目標 ServerName 後關聯投影、取消／確認只刪選定明細、未保存草稿的取消／確認關閉。所有資料只在記憶體，測試不提供 fetch、不連服務或資料庫。

來源實測 LF SHA-256 `82f05ff8c889bc4f130a92bc708519f9507a751f499423da26271d0e5b76fc02`；候選 CRLF SHA `3e1461c6ba7f1a758d15325610357725a6fc1f0b68849741a1164b223c9a3f0b` 由換行轉換計算，尚未在 CRLF checkout 實跑。原始 bytes 不符時測試拒絕執行。這不是 DOM／真瀏覽器、完整 App、正式 API／資料庫、權限或來源鍵驗證。

2026-12-04 另以 app-browser 操作相同元件的隔離合成站，驗搜尋後新增、主機名稱修改的關聯投影、刪除指定關聯及草稿確認；詳模組文件。這不代表完整 App 或正式 API／資料庫驗收。

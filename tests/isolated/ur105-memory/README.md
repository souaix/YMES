# UR105 隔離合成測試

於 repo 根目錄執行：

```powershell
node tests/isolated/ur105-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/ur105-memory/tsconfig.json
```

使用 web 已安裝的 Vue、TypeScript 和 Vue SFC compiler，無網路、API 或資料庫。以固定 SHA-256 核真元件，以 Vue 記憶體 renderer 執行 script setup 並以合成資料測模式切換、指定人員或群組、Find、待執行捲動及離開 DEV；Find 捲動使用 stub，未測真 DOM、完整 App 或正式資料。CRLF 與等價 LF 各有明確 hash，其他內容須先審核再更新。

修正前合成測試實際重現切換後保留舊結果、Find 不呼叫捲動；修正保留既有相同 UserNo 多列標亮，捲到其中第一個標亮列。原 WinForms 檔案不在家用電腦，重複 UserNo 的原生選取規則尚待來源確認，不聲稱此項與原版一致。隔離 app-browser 已驗證切換範圍清空、全部查詢、命中時捲動及無命中提示；DEV 行為不等於正式 API 驗收。

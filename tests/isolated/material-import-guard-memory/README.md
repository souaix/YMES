# 物料匯入待核對：隔離測試

在 repository 根目錄執行：

```powershell
node tests/isolated/material-import-guard-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/material-import-guard-memory/tsconfig.json
```

2026-12-04 測試實際 Vue 元件與 guard、假 fetch 和記憶體儲存：28 項及局部型檢通過，獨立複審重跑通過。測失聯／401／500、格式錯誤、逐列 false、原始物料編號精確配對、已回報成功仍保留待核對、儲存不可用、切帳號／環境／卸載、同分頁重開、舊預覽晚回及 DEV 匯入中斷。既有 ML103 測試更新父元件 pin 後 29 項通過。

app-browser 使用真元件與合成 API：延遲舊 CSV 不能覆蓋新選取，部分成功／失敗列都顯示待核對並禁重送，換環境不能解除、回原帳號環境核對後可解除；DEV 延遲中換身份不寫入、失聯後兩列待核對且匯入停用。

紀錄保存在同分頁 sessionStorage；跨分頁、其他裝置、清除儲存、原伺服器交易與跨重整的在途請求均不受此保證。重整後人工核對也無法證明舊伺服器請求已結束；這不是伺服器冪等或持久對帳機制。未使用正式資料庫或正式登入，候選尚未部署。

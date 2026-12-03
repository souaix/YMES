# IW105 DEV CSV 隔離測試

```powershell
node tests/isolated/iw105-csv-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/iw105-csv-memory/tsconfig.json
```

真 Vue script setup 在記憶體 renderer 運作，DEV fixture 改為含中文、逗號、雙引號及跨行字元的合成內容；攔截實際 Blob、ObjectURL 與 anchor click，解析輸出 bytes，驗證 BOM、欄位順序、選取資料與特殊字元 round-trip、檔名、已查詢條件變更／空結果／DEV 關閉時不產生下載。測試不寫下載檔、不連正式網路或資料庫。

實測 CRLF 元件 SHA-256 `59760c30c81dfc3be37509fccd7478befbbc0b02f5dbaf33c188f67bd4f8962e`；候選 LF SHA `577a24b867870cc82e173e6935bc898abcaa09233355f465f73f004ca69b8d34` 由換行轉換計算，尚未在 LF checkout 執行。測試核對原始 bytes；這不是 DOM／實際瀏覽器下載、完整 App、正式 Excel 格式、正式資料或授權驗收。

2026-12-04 app-browser 於隔離站篩選兩筆並點匯出，另查看元件建立的同一 Blob，確認 BOM、10 欄及兩筆內容；下載事件未取得，尚未讀回實際下載檔。測試站無正式 API／資料庫。

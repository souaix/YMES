# SC216 查詢結果隔離檢查

編譯真 Vue 元件的 script setup，以記憶體 renderer、可延遲的假 fetch 與 synthetic URL 驗證查詢條件與回應競態；無資料庫及正式網路。涵蓋結果後修改條件／日期反序、查詢失敗或回應格式錯誤、舊歷程與 QC Item 搜尋延遲回應、搜尋文字變更清除舊選擇、選擇狀態時自動啟用、環境切換、卸載與 DEV 同秒日期邊界。這不等同實際瀏覽器或正式 API 驗證。

2026-12-04 另用 app-browser 在獨立合成站操作前版 API 元件 `3e5d2131…` 驗條件、反序、503 與延遲回應；最新版 API 元件 `4d40ae4c47f43896a8c5012ebfa12c6bf826e3776b1cfc32284cf93c9ca4ba77` 驗反序清除及篩選操作，DEV 元件 `7e197e8cd014317255771159a9b4e72f8514fcef3764bf926ccf9e8f35141f7e` 驗零秒含界。詳細結果見模組文件，均未連正式 API 或資料庫。

```powershell
node tests/isolated/sc216-vue/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/sc216-vue/tsconfig.json
```

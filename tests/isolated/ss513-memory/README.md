# SS513 合成記憶體 renderer 測試

從 repository root 執行 `node tests/isolated/ss513-memory/test.cjs`。需 Node 22 與 `web` 既有已安裝依賴（Vue、Vue compiler-sfc、TypeScript）；不下載套件、不讀取正式資料或憑證。2026-12-03 本機 Node 22.19.0 執行 22 項通過。

測試先核對工作樹 wrapper `4b9f4f1376b18868450a4e18365d2554ba422872a24a0652f912e6784bd766f0` 與 DEV `0b01293f9538c46193ef462886aafdc4b312c10bb4a19813f622ca087b1ba4f9` 的 SHA-256，不同版本會停止。以 Vue compiler-sfc 和 TypeScript 編譯 DEV 真實 script setup，掛在 Vue 自訂記憶體 renderer；DEV 畫面 template 以空 render 取代，測試直接呼叫 setup handler。wrapper 則編譯真實 template，只在測試記憶體替換 Vite 的兩處 DEV 旗標為 true、將動態元件載入改為已編譯的 DEV 元件；替換前核對次數。沒有修改來源。模擬執行使用可控假 timer 與合成資料，受測 VM 只允許載入 Vue 模組，未提供 fetch 或 SQL／資料庫能力；這不是作業系統網路隔離測試。

版本守門接受以上 LF SHA，或完全相同行內容的 CRLF bytes：wrapper `d820808b0f995bdb3e11e3423dce230a3d3c40ae689fbf0050d604858ad76bd8`、DEV `9bae0b29764ddf256af0bd321cb811ada3ac1127bc4924824510fe2a3063102e`。測試對實際 bytes 算 SHA 並比對白名單，不靜默正規化；其他變更包括混合行尾均拒絕。候選仍未提交，既有 commit 的乾淨 checkout 不含這兩個版本。

2026-12-03 將候選原檔與測試放入獨立暫存 Git index，以 `core.autocrlf=false`／`true` 分別執行 `checkout-index`；兩個全新目錄的來源 SHA 分別符合 LF／CRLF 列值，均執行 22 項通過。測試藉 `NODE_PATH` 使用原 `web/node_modules`；這是隔離 index 模擬 checkout，不是 GitHub clone 或獨立依賴安裝。額外在 CRLF 測試副本追加註解後，SHA guard 於測試前拒絕；未修改實際候選元件。

覆蓋合成選取、編輯不覆蓋 id、複製產生新 id、未儲存表單拒絕放棄、整數驗證、刪除快照變更拒絕、編輯來源／執行目標變更拒絕套用、執行時拒絕切換、成功結果、取消清除未執行項舊結果、卸載／身分變更時 pending timer 清除，以及 wrapper 空身份／切 DEV 卸載。Request 變更情境是測試直接更新 ref 並呼叫目前 template 的 `resetResult` handler，**沒有模擬 DOM input 事件，也不驗證 template 實際接線**；上次結果為獨立快照。程式直接檢查 setup 狀態，沒有模擬畫面互動或實際 Modal／inert／鍵盤，不能代替瀏覽器驗收。wrapper 身分測試經實際 wrapper template 和記憶體 renderer，而非實際 App／登入。

此測試不驗正式 Service、外部請求、SQL、資料庫、Function ACL 或部署，也不證明瀏覽器 bundle 位元來源。側欄、Back／Forward、refresh 和其他外部導覽對草稿的保護仍另待處理；本測試不改元件或接線。

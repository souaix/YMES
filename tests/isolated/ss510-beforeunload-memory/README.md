# SS510 DEV 未儲存草稿 beforeunload 測試

在 repo 根目錄、以 `web` 的固定相依版本執行：

```powershell
node tests/isolated/ss510-beforeunload-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/ss510-beforeunload-memory/tsconfig.json
```

`SystemFunctionControlDevPreview.vue` SHA-256：`dc1c4067eac6e6d49467947f3c745f44365e980e8f6fc627403fd6c43fb2d93f`。15 項真 Vue script/setup、記憶體 renderer 與 fake window 合成檢查、獨立重跑與局部型檢通過。測試以替身 host 模擬 wrapper 的 DEV／身分條件，並非真 App、真瀏覽器或原生離頁對話框；身分／DEV 切換在 `nextTick` 後驗卸載。

涵蓋乾淨／文字與旗標 dirty、同步攔截事件、還原／儲存、切 Function 取消與確認、模擬切身分／DEV、空身分及卸載解除 listener。瀏覽器可能要求先有使用者互動，提示文字由瀏覽器決定；部分行動裝置關閉程式等情境不保證觸發。此為合成記憶體預覽，「儲存」僅保存至頁面記憶體，重整後仍會失去；本次只警告未儲存草稿，不提供持久化或恢復。

不涵蓋 Back／Forward、其他 App 程式導覽、真實登入／ACL、正式 API／資料庫、完整 App build 或部署。

app-browser 合成站使用真 DEV 元件及合成 `beforeunload` 事件，依序驗初始不攔截、修改攔截、還原不攔截、記憶體儲存後不攔截、修改後切 QA-B 不攔截、修改後卸載不攔截。測試站已停止；未驗瀏覽器原生提示或真 App wrapper。

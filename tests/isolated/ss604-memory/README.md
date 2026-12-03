# SS604 合成程式層回歸

在 repository root 執行 `node tests/isolated/ss604-memory/test.cjs`；需 Node 22 及 `web` 已安裝的 Vue、Vue compiler-sfc 和 TypeScript，不下載套件、不連資料庫或正式 API。2026-12-03 本機 Node 22.19.0 的真 Vue setup／記憶體 renderer 合成測試 12 項通過。

此測試解析當前 checkout 的 `SystemMonitorNodeLogDevPreview.vue`，先對原始 bytes 核 SHA-256：接受已測 CRLF `7598aad440927c27bc4987876683a195b0b7dcdee243d706dd30d73caa9c182a`，或同一內容的 LF `59d643fc470ee913103c069d8bad6042d816c65b79370142b633d3202bc9c805`；其他差異拒絕。測試不靜默正規化。以 compiler-sfc 編譯真實 script setup，僅在記憶體把 Vite `import.meta.env.DEV` 替為 true；使用空 render、Vue 記憶體 renderer 和合成身份。DEV 元件 template、實際 App 接線及產出 bundle 並未由此測試驗證。

另外以暫存目錄產生該元件的 LF 副本，核對 LF SHA 後也重跑 12 項通過；該測試借用既有 `web/node_modules`，不是乾淨 Git checkout 或獨立套件安裝。

檢查初始未查詢、全量 6 筆、條件改變清舊結果、IP 等值 3 筆、IP 加 HOLD 狀態 1 筆、空日期／不存在的日期／反序日期拒絕、同日起迄時間反序仍依日期接受、換身份清場、關 DEV 與空身份拒絕查詢。日期檢查僅核日曆日期及日期順序；時間格式仰賴畫面的 `datetime-local` 控制，不能宣稱可驗證任意程式注入值或所有正式日期語意。

2026-12-04 補強至 14 項：以相鄰三個合成事件日期，驗證同日 23:59:59 至 00:00:00 仍包含當日事件並排除前後日；跨三日查詢涵蓋起日與迄日的整日。日期取自合成 fixture，不使用真實日誌。

上述程式檢查未涵蓋 DOM、真登入、正式 Agent、資料庫或 Function／data ACL。2026-12-03 合成站的 app-browser 控制曾中斷；2026-12-04 已在同版元件的隔離站補驗查詢、IP／HOLD、反序日期、切身份與關 DEV，詳細範圍見模組文件。測試站已停止且連接埠無監聽；完整 App、正式 API 和部署驗收仍待處理。

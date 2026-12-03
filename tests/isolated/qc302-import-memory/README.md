# QC302 匯入未知結果：Vue 合成測試

在 repo root 執行 `node tests/isolated/qc302-import-memory/test.cjs`，以及 `node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/qc302-import-memory/tsconfig.json`；需要 web 已安裝 Vue、TypeScript、compiler-sfc。測試編譯目前 checkout 的真 Vue script setup，使用記憶體 renderer、假確認與假 fetch；假 URL 僅允許 `qc302.synthetic`，不連網路或資料庫。元件原始 bytes SHA 為 CRLF `541913122625465200835a500ee9e25145838958a75ca6f9f0aa0c79bc17ba87`；等內容 LF `f14c2f3b16c7cfdaa023f43e01a737c0520dd388ff25f445ef83096743aef97d` 由記憶體換行轉換計算，未在 LF checkout 實跑；source hash 不證明已部署 bundle。

2026-12-03 修前元件 CRLF SHA `6646acd9015ef0752f37cf9a37a41a72c6848f9a3a8fc3f351d1266bc48b3a4d` 的 `baseline.cjs` 實際重現兩項：假 fetch 在模擬效果後失聯時仍可再次 Save；HTTP 200 漏列時將該列顯示為失敗，而非結果不明。baseline 僅在該版 checkout 可重跑，不要覆寫工作樹。另 `tests/isolated/qc302-batch-failure-memory` 使用真 MVC／真 Import loop 和記憶體單列替身驗證 15 項控制流程；效果不是真 DB commit。

修後 25 項涵蓋完整回應、明確回報失敗、缺列／重複／錯項目／越界／缺 FactorSerial／矛盾狀態、失聯／401／503／壞 JSON／body 遺失、未送出／取消確認、busy 重入、送出與確認期間換身分、送出資料改變、QC302 專有欄位／路徑、DEV 樣本及舊 template 401。未取得可信逐列結果時整批顯示不明，該元件實例禁止重送；明確失敗也只描述伺服器回報，不能證明真 rollback。

本測試沒有 DOM、真 browser、正式 session／Function/data ACL、真 HTTP、PostgreSQL 或真交易。假 fetch 的效果只是記憶體旗標；無法判定真實 commit 狀態。未知鎖定只在元件記憶體，切換頁面、重整或其他 client 仍可重送；必須人工對帳，跨實例可靠去重需要服務端 operation ID／冪等契約。確認窗頁內 inert 不表示 App 側欄有 focus trap 或外部導航防護。

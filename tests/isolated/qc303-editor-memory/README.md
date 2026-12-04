# QC303 編輯前明細載入隔離測試

在 repo 根目錄執行 `node tests/isolated/qc303-editor-memory/test.cjs`，型檢執行 `node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/qc303-editor-memory/tsconfig.json`。需要 web 已安裝 Vue、TypeScript、compiler-sfc；真 Vue setup 以記憶體 renderer、假的 fetch 與合成資料執行，不連網或資料庫。

2026-12-04 測得 84／84 通過，Vue 原始 bytes SHA-256 `3bc0d190f22ba924ce325d7a868bc94f5801cf573547ef8da490446eeb066eac`；局部 vue-tsc 通過。此測試編譯當前工作樹元件，沒有在執行時自動鎖定 SHA。

測試先選取主檔但未載入明細的狀態，確認 EDIT／COPY 會以精確 query 原鍵載入原始明細，寫入 body 包含取得的明細；失敗、格式錯誤時不開啟不送出。覆蓋身份、環境、API、選取切換及切回、元件卸載、舊 401，以及 editor 開啟後上下文變更禁止儲存。另測明細載入期間 DEL、Approve、Disapprove、Copy2 被阻止，反方向操作進行時 EDIT 被阻止；ADD 正常開啟。

另測上下文切換清除舊清單與過期列表／選擇／picker 回應；多筆動作中切身分或卸載不再送下一筆。寫入失聯、5xx、成功回應 body 遺失或寫入在途時切換／卸載，結果標為待核對並阻止後續寫入；一般提示不會消除此警告，同一瀏覽器分頁 session 的記錄可在重開元件後顯示，明確按「已核對」才解除。4xx 已回應拒絕的合成案例不標為未知。測試僅用記憶體 sessionStorage 替身。

另測 ADD／EDIT／COPY 的寫入明確成功後清單刷新遇到失聯、503 或 401：關閉編輯框並提示已儲存、重新查詢且勿重送；不顯示結果未知或自動導頁。寫入本身失聯仍顯示待核對，不得稱已儲存。

ADD／EDIT 連續 Apply 核對伺服器回傳 serial／CAS；Copy2 成功後刷新失敗顯示完成數。寫入 busy 鎖定選擇，批次逐筆核對原選擇和回應 serial／state／stamp，錯誤或缺漏的 2xx 不認成功、停止後續並保留待核對；Copy2 核 `copiedCount`。送出前先寫入同分頁 session marker；重新載入可恢復待核對與已確認批次數。部分成功後遇 401 或刷新失敗，保留已確認數並阻止直接重送。模擬資料為記憶體替身，不能證明真 DB 寫入或跨分頁行為。

單筆寫入收到可核對的成功結果後仍保留「已確認成功」marker，直到重新載入並顯示成功訊息；刷新失敗需人工核對，該提示不稱寫入結果未知。另以假資料驗證單筆和 Copy2 成功後、刷新尚未完成時重新掛載能恢復確認提示。

本測試不是瀏覽器、真 HTTP、正式登入或資料庫驗證；不證明已送出的寫入可取消、跨分頁／其他客戶端隔離或 server 冪等。sessionStorage 可能不可用或隨分頁 session 消失，無法取代服務端持久對帳；未核對前不應重送。資料庫併發仍仰賴 API 的版本檢核與交易。

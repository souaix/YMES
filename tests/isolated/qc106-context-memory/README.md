# QC106 合成上下文與批次回歸

在 repo 根目錄執行：

```powershell
node tests/isolated/qc106-context-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/qc106-context-memory/tsconfig.json
```

測試使用已安裝的 Vue、TypeScript、SFC compiler 和 Node 22，依固定 SHA 編譯真 Vue script setup，使用 Vue 記憶體 renderer、兩筆合成資料、隔離記憶體 localStorage，以及只接受 `http://qc106.synthetic` 的 fake fetch；不連網、不連 DB、不接正式 API。CRLF／LF 同內容各自固定 hash，其他 source 變更應先複審後再更新。

修正前，批次第一筆回應延遲時，換帳號、API base 或卸載均可發第二筆，切 DEV 則第二筆落入假 localStorage；上述刪除／核准八項皆以合成測試重現。候選測試覆蓋切換停止、舊 401 不跳轉、待執行寫入不能解除限制、兩筆成功、第二筆失聯、明確成功後刷新失敗、單筆修改，以及初次讀取期間卸載。

獨立複審指出保存時可點背景關閉、切換清單並開新表單，且 Apply 後若原資料不在刷新清單，原實作會錯取第一列。延遲 PUT 的合成測試已重現，候選保護等待期間的操作，僅在刷新後以大小寫完全相符的原鍵找到唯一同狀態列及有效版本時更新快照；缺列、大小寫差異、重複列、狀態變更與缺版本均阻止重送。人工確認解除時清掉舊表單和清單，需重新查詢。

子類別 lookup 另以獨立延遲回應覆蓋關閉／重開、換表單、ReasonType 改變再改回、舊 401，以及正常選取；以表單和查詢序號與 ReasonType 核對回應歸屬，避免舊查詢更動新畫面或中斷新查詢。

初始化 ReasonType 未返回時限制查詢與寫入；清單和 ReasonType 請求各自使用序號，以合成延遲 GET 核對舊回應與舊 401 不覆蓋新資料、不錯誤解除 loading、不觸發登入導頁。

寫入結果不明或結果已確定但刷新失敗時，畫面限制再寫入並要求先確認；解除是人工確認，並不是 server 端冪等保證。限制僅在目前元件生命週期有效，重新整理、重新開啟頁面或其他裝置不受其保護；API 合約、可靠身分／資料權限、持久化冪等與正式資料回歸另待完成。記憶體 renderer 的結果不代表實際 DOM、完整 App、正式 API 或 DB 驗收。

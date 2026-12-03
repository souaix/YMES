# Customer DEVICE 合成記憶體回歸

在 repo 根目錄執行 `node tests/isolated/customer-device-memory/test.cjs`，需先安裝 `web/node_modules` 的 Vue、TypeScript、compiler-sfc。測試讀取真正元件的原始 bytes、只接受下列相同候選的 LF 或逐行 CRLF SHA-256，通過後編譯 Vue SFC 的 setup，使用記憶體 renderer、合成身份與 confirm 替身；此測試將 `import.meta.env.DEV` 替換為 true，以便測開發預覽。輸出為 24 項通過。

- LF `d6059cae63b480f051eeac6878ceca38b276f047d5edef9bcdff39121dc4779a`
- CRLF `a78cbda228fbddd442aa7ecdbaf4327f26e8ecfac80b6f06310bb7c032fe9153`（依 LF bytes 換行逐行計算，未聲稱已於乾淨 checkout 執行）

涵蓋多選及取消同步、搜尋清除隱藏選取、刪除搜尋結果或保存不符合搜尋的資料後不自選隱藏列、四欄含分隔符的複合鍵、主/BIN 來源變更拒絕、換人與關 DEV 清場、空身份拒絕、草稿放棄確認、刪除確認的目標及取消／重驗、合成新增、小數、科學記號與不可精確表示的數量與父資料變更。另以元件單檔執行 vue-tsc，無錯誤。

此為合成測試，無正式 API、session、權限或資料庫。記憶體 renderer 未驗證 template、實際 inert、鍵盤導覽或焦點循環；App 其他背景亦未由本元件設 inert。2026-12-04 另以 app-browser 操作固定版本的隔離合成站，驗證主／BIN 新增修改、草稿取消與指定選取刪除流程；詳細範圍見模組文件，完整 App 仍待驗證。此 SHA 是檔案 bytes 防誤測，並非編譯輸出的逐位元來源證明。

DEV 數量輸入接受前後空白與十進位數字（含前導零），不接受小數、負號及科學記號；此為合成畫面的保真規則，不代表正式資料欄位範圍。

# QC215 匯入結果不明：Vue 合成測試

在 repo 根目錄以 `node tests/isolated/qc215-import-memory/test.cjs` 執行，局部型檢使用 `node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/qc215-import-memory/tsconfig.json`；需已安裝 `web/node_modules` 的 Vue、TypeScript、compiler-sfc。測試以原始 bytes SHA-256 白名單核對該 checkout 的 `QcAttributeItemImport.vue` 後編譯其實際 setup，在 Vue 記憶體 renderer 中注入假 fetch、確認框與三筆合成列，所有網址限定 `http://qc215.synthetic/`，不使用真網路、session、API 或資料庫。原始碼 LF SHA `d817fcfb106e14494691aed66c58bea9e0f29f2d1c73b61321fe1be7c005c52d`，逐行 CRLF 的 SHA `98dda3e9c5a59baa1258c59dacd758d817c05ba62120edd72e10aaa2dcdb4651`（僅依 LF 換行計算，未在 CRLF checkout 實跑）。執行時不正規化來源；白名單不代表已編輸出的逐位元來源證明。

本機執行 55 項通過：完整逐列成功／伺服器回報失敗、失敗列不自動重選、確認重送警示、未設定 URL／取消確認均未送出、模擬已提交但回應遺失、HTTP 401／503、回應 body 遺失／壞 JSON、漏列／重複序號／錯 QCItemNo／矛盾狀態／越界、同一元件未知結果阻止 Save 與刪列、Check 不清 unknown、busy 重入與選取/刪列、確認期間換身份不送出、送出後換身份及過期 401、範本下載與 Save 互斥、送出後快照遭修改。另測卸載後 Check、preview 或範本請求回 401 不導頁、範本回應／body 在卸載後完成不觸發下載，以及未卸載時成功下載；原候選以相同假 Check 重現卸載後會導頁。局部 vue-tsc 通過。

測試以記憶體 renderer 執行真正 setup，未模擬實際 DOM checkbox、焦點、背景頁面或 browser；未驗證真 HTTP/DB、transaction commit、登入、Function/data ACL 或正式部署。假 fetch 的「已提交」只是在測試內設置旗標，不是資料庫證據。

UI 在預先準備 URL／序列化失敗或取消確認時視為未送出；一旦嘗試 Save，收到非 2xx／斷線／不可信逐列回應，所有已送列標為結果不明且同一元件實例禁止再 Save。完整回覆的成功列鎖住；伺服器回報失敗列取消勾選，不由 Select All／MultiSelect 自動選回，人工重新勾選後的確認框提醒先核對實際結果。伺服器既有錯誤文字聲稱回滾不構成此測試的證明；沒有自動重試。唯讀 Check 的失敗不會被當成寫入未知，也不會清掉既有未知狀態。

這只是目前開啟中的元件保護；導覽、刷新、關閉或重新載入會失去記憶體未知狀態，其他分頁、客戶端、代理或伺服器也可能重送。人工需依可信來源對帳；既有 Check 或查到同值不足以證明哪次寫入提交。跨重整與多客戶端的可靠狀態和去重需要服務端持久化 operation ID／冪等契約，尚未實作。未知期間切身份／API base 會清舊資料，但保留同一實例的禁止重送狀態；無全域側欄 inert 或未提交資料保護的聲稱。

DEV 假資料另使用 `ymes-dev-mock:qc-attribute-item-import:v2:` 加上 `encodeURIComponent(JSON.stringify([userNo.trim(), apiBaseUrl.trim()]))` 分區。使用者必須非空；切身份、API base 或 DEV 模式清除頁面目前資料；舊的共享 v1 key 不讀、不搬、不刪。假 storage 合成測試另覆蓋兩使用者與兩環境、空身分與關閉 DEV、原 v1 保留、空字串／null 元素／缺 data／型別錯誤／重複 ID 拒載不覆蓋、載入後其他頁改成損壞內容時 Check／Save、直接 CSV 匯入遇損壞來源及 setItem 失敗。寫入前比對原始字串，但跨頁 get/set 並非原子；這是同瀏覽器資料分區，不是登入授權或防止其他同 origin 程式讀取的保密機制。

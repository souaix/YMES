# SYS SS512「BASE64 密碼編解譯」模組規格與家用端交接

## 範圍與來源

- FunctionKey：`SS512`；FunctionNo（照目錄拼字）：`PASSWORD ECODE BASE64`；Form：`frmPasswordEncode_Base64`；Assembly：`SS_PasswordEncode_Base64.dll`。
- CSiMES Form／inline Designer：`D:\iMES\CSiMES\STD\MESWin\SYS\SS_PasswordEncode_Base64\frmPasswordEncode_Base64.vb`。專案 `SS_PasswordEncode_Base64.vbproj` 明確 Compile 此單檔 Form，Designer 程式碼也在同檔。
- THEIL Form：`D:\TP-iMes\iMES_THEIL_TP\STD\MESWin\SYS\SS_PasswordEncode_Base64\frmPasswordEncode_Base64.vb`。CSiMES 與 THEIL SHA-256 相同：`051351954F3C372C454B8BF54A737F3E44BD277AB66915DB0997A0A71E54706F`。
- Form 內雖留有舊 `XmlDoc`／`InXml`／`OutXml` 與註解掉的 `wsSYS` 宣告，但 Encode／Decode handler 都是本機 .NET 轉換。全域 Service／Core 搜尋未找到此 Function 呼叫的實作；本模組不需要 Service、Core、Oracle、資料表或 DDL。
- 同資料夾另有 `SS_PasswordEncode`／`frmPasswordEncode`，是不同工具；本次 FunctionKey 明確指向 `_Base64`，不要把舊工具邏輯混入 SS512。

## WinForms 行為

Form 有兩個上下排列的 GroupBox，不是分頁：

| 區塊 | 欄位 | 按鈕與規則 |
| --- | --- | --- |
| Encode | `OriginalText` → `EncodedText` | `OriginalText` 為空時提示必填；Encode 對 UTF-8 bytes 執行 `Convert.ToBase64String`。 |
| Decode | `EncodedText` → `DecodedText` | `EncodedText` 為空時提示必填；Decode 先 `Convert.FromBase64String`，再用 UTF-8 解碼。格式錯誤交由舊 ExceptionManager 顯示。 |

Load 時游標先到 OriginalText，套用語系與 `ExeGroupControlPriv` Function 權限。四個 TextBox 在 Enter／Click 時全選文字；Enter 送 Tab。Encode／Decode 不呼叫 Service，也不存取資料庫。WinForms 輸出欄仍是可編輯 TextBox；DEV 預覽保留雙向轉換並增加清除入口。

## Vue DEV 預覽

- 路徑：`/YMES/SYS/PasswordEncodeBase64`；元件：`SystemPasswordEncodeBase64.vue`、`SystemPasswordEncodeBase64DevPreview.vue`。
- 兩個區塊可獨立 Encode／Decode；UTF-8 文字、Base64 padding／字元格式錯誤、空輸入、Enter 移動焦點、文字全選、清除全部及返回均有本機互動。
- 轉換留在瀏覽器分頁；不呼叫 API、不使用 storage、不輸出文字到 log、不提供 server-side 編碼端點。返回時清空輸入／輸出。
- 頁面清楚提示 Base64 可逆、不是加密。不要把真實密碼當成「已加密」值提交或傳送；Base64 只改變文字表示法。

## 家用端交接

- 沒有 SS512 資料表、DDL、schema、migration 或正式 API 工作。家用端只需 pull 並確認規格與 FunctionKey `PASSWORD ECODE BASE64` 的正式選單／Function ACL 是否能授權此本機工具頁。
- 若將 DEV 預覽納入正式 UI，維持純 client-side UTF-8 Base64，不要把輸入送往 server、瀏覽器儲存、分析事件或錯誤日誌。生產憑證必須由 server-side secret manager／適當密碼學機制保護，不能依賴 Base64。
- 本模組沒有需要查詢的 Oracle metadata；未連 PostgreSQL，也未實作 API/schema。

## 未完成／限制

- 公司桌機只完成 Function UI／邏輯的 DEV 複刻與靜態來源檢閱；頁面仍使用 DEV preview gate，正式選單權限需家用端確認。
- 未執行 build、測試或瀏覽器驗證；未連 PostgreSQL、未建立資料庫物件、未 SSH／部署。

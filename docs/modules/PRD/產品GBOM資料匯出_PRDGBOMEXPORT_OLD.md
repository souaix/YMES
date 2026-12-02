# PRDGBOMEXPORT_OLD／PRDGBOMEXPORT 產品 GBOM 資料匯出

## 功能辨識與入口

- 選單清冊的 `PRDGBOMEXPORT_OLD`（「產品GBOM匯出_」）與 `PRDGBOMEXPORT`（「產品GBOM匯出」，目前未掛入 MenuItem）都指向 `frmGBOMEx`／`UR_GBOMEx.dll`。兩者是同一個舊式啟動器，不需複刻兩套畫面；Vue DEV 對應目前可見的 OLD 入口，路由為 `/YMES/PRD/GbomExport`。
- 這個獨立工具從 GBOM 輸入查主清單與明細並匯出資料；和 PD102 產品主檔的 GBOMExport 子功能不同。PD102 子功能依 ProductNo／ProductVersion 下載先前匯入的原始 Excel 備份，詳[產品 GBOM 匯入與匯出](產品GBOM匯入匯出.md)。

## 原始碼與部署二進位

- 在 `D:\iMES`、`D:\TP-iMes` 搜尋 `frmGBOMEx`、`WIPGBOMExport`、`CALLGrid`、`ExportGridsToExcel` 及 `.vb`／`.cs`／Designer 原始碼，未找到此啟動器或獨立匯出程式的來源檔。
- 可用部署檔：`UR_GBOMEx.dll`／`.pdb`、`WIPGBOMExport.exe`／`.pdb`。用 PowerShell 5.1 reflection 與 Windows SDK ILDasm 只讀 metadata／IL；沒有執行 Form、子程式、FTP、Oracle 查詢或資料匯出。
- 獨立程式的 PDB 不等於 Form／Designer 原始碼。IL 僅能確認部分控制項、方法和 SQL literal 欄位；完整查詢、欄位定義、例外流程仍需同版原始碼或可信規格補足。

## 啟動器與執行程式行為

### `frmGBOMEx` 啟動器

- `UR_GBOMEx.dll` 的 Form 只有 `frmGBOMEx`；反射到 Load／Shown 事件及基本 Form 初始化，沒有獨立 GBOM 查詢 Service/Core 呼叫。
- Load IL 會從外部 FTP 取得 `GBOMEx.zip` 至暫存路徑，解壓到應用程式目錄，檢查 `WIPGBOMExport.exe`；Shown 事件再以 Process 啟動該 EXE，並隱藏啟動器。
- 二進位 IL 含硬編碼 FTP 憑證及明文 FTP 傳輸。此次靜態檢閱時，一個 FTP 憑證 literal 意外出現在本地工具輸出；它沒有寫入 repository 或 handoff 文件，但應視為已曝光，請系統管理者儘速輪替並停用明文 FTP。Web 版不沿用此更新／下載器。

### `WIPGBOMExport.exe` 子程式

- reflection 顯示 `Form1` 包含多行輸入 TextBox、兩個 DataGridView、三個按鈕、進度 Label 及 `connStr` 欄位。Form／Designer 原始碼缺席。
- 按鈕 1 逐行取輸入值，呼叫 `CALLGrid` 查詢主 Grid，接著觸發選取列變更以載入明細 Grid。
- 主 Grid 的 SQL literal 可確認輸出包含 `MBOMNO`、`PROCESSNO`。明細 query literal／欄位讀取可確認 `GBOM`、`BOM_TH_PN`、`MATERIALNO`、`BOM_MATRNO`、`MBOMNO`、`PROCESSNO`、`C_NO`、`FT_NO` 等字串；這不是完整欄位清單，不能替代 Form 原始碼或 Oracle metadata。
- 按鈕 2 使用目前主／明細 Grid 呼叫 `ExportGridsToExcel`；按鈕 3 逐行查詢及匯出，並更新 Label 顯示進度。reflection 可見 ClosedXML 匯出呼叫。
- 子程式直接參照 `Oracle.ManagedDataAccess`、直接建 OracleConnection／OracleDataAdapter，沒有可核實的 `wsPRD` Service 或 `clsPRD` Core 呼叫；本次未連 Oracle，也未呼叫程式。其組件內含 Oracle 連線字串 literal；沒有輸出或重用該值。正式版應移除桌面程式直連與內嵌憑證。
- 查詢 SQL 以多段 literal／執行期值組合，已取得的 deployed IL 不能可靠還原完整物件名稱、JOIN、全部欄位及條件。桌機沒有受保護 Oracle profile，本次沒有查 MESTEST dictionary／DDL，也沒有猜資料表或 CREATE SQL。

## Vue DEV 行為與簡化

- 以多行 GBOM 查詢輸入、主清單及明細兩個 Grid、選取主列更新明細、目前資料匯出、批次匯出與進度提示，對應反射到的互動流程。
- DEV 只使用程式內合成資料；可輸入多筆 GBOM、依選取列看明細、下載目前／批次 CSV。瀏覽器單檔分段 CSV 取代原程式的 ClosedXML 多活頁簿 XLSX，方便在不加套件、不連資料庫的環境模擬匯出。
- 欄位標籤只呈現 IL 可確認的有限欄位／literal；表資料及其關聯是合成展示值，並非正式 schema。DEV 不使用 `localStorage`、不呼叫 Oracle／FTP／API，不修改產品或 BOM 資料。

## 家用端 DEV 防護（2026-12-03）

- 合成主列選取採 GBOM／MBOM／Process 三欄辨識；明細只顯示該合成主列，DEV 的「匯出選取列」CSV 只含該主列及對應明細，避免混入別筆。此關聯與 CSV 定義僅供合成預覽，不宣稱同正式 SQL 或 Excel 輸出。
- 變更輸入即清除先前查詢結果、選取與提示；多行 GBOM 不分大小寫去重。只有實際 DEV build、開發區及有效使用者才能使用預覽，切換身份或離開開發區清理畫面。單元件 vue-tsc、隔離 production build 與獨立靜態複審通過；此不等同整站完整 build 或正式資料驗收。

- 隔離 app-browser（5314、元件 SHA-256 `48d7a51e563604b0cc92ed820193b3df2aed7357706991273f0f4ec126001c4d`）使用合成資料驗證：查詢取得三筆主列，選 OP-020 後實際 CSV 的 HEADER 僅該列、DETAIL 僅 MAT-0102；修改輸入後清空主／明細與舊成功提示，選列匯出停用。批次輸入相同 GBOM 不同大小寫時只處理一組並輸出兩筆明細；切換 qa-b 清資料，關閉 DEV 僅顯示正式 API 尚未接入提示。此測試不連正式 API／DB，也未驗原生 Excel 格式、正式查詢與資料授權。

## 家用端 API／資料來源 handoff

- 原始執行程式是桌面直連 Oracle 的唯讀匯出工具；公司端尚未得到可信完整 SQL／來源 Form／Oracle DDL metadata，也沒有受保護 Oracle profile。此模組不需要新建資料表；不要由 partial IL literal 猜 PostgreSQL schema／CREATE SQL。
- 家用端若接正式版，先從同版原始碼或受控同版部署取得完整查詢與欄位定義，再核對 YMES live schema／既有資料 writers。建立具 FunctionKey 授權、固定 allowlist、參數化查詢、資料範圍 ACL、分頁與 audit 的唯讀 API；不接受原程式直接串接字串查詢。
- 建議 API 分開查 GBOM 主列與選取列明細，並提供單筆／批次匯出。需限制批次大小、每筆回報成功／無資料／錯誤，並確認 XLSX 工作表、檔名、欄位順序與 ClosedXML 格式後再驗收。
- FTP 憑證 literal 曾意外顯示在本地工具輸出，須視為已曝光並儘速輪替；Oracle 連線字串未輸出，也應在正式版移除內嵌憑證。不得移植至 Web 前端、Repository、API 範例或工作日誌。Web 端只呼叫受授權的 YMES API。
- 公司桌機未連 YMES PostgreSQL、未做正式 API/schema、migration、deployment；未執行 build／test／browser。已做靜態檢閱與 `git diff --check`。

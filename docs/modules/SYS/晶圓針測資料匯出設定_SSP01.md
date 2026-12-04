# SYS SSP01 晶圓針測資料匯出設定（P_WAFER EXPORT CONFIG）

## 2026-12-04 MESTEST 結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBL_PSYSMAPSYMBOLMAPPING](../../../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBL_PSYSMAPSYMBOLMAPPING_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集字典；兩張 WIP Cont 表各有 2 個可見 index，其餘本批各 1 個，均無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。


## 2026-12-04 MESTEST 結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBLSYSWAFEREXPORTBASIS](../../../database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLSYSWAFEREXPORTBASIS_metadata.json)、[TBLSYSWAFEREXPORTDETAIL](../../../database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLSYSWAFEREXPORTDETAIL_metadata.json)、[TBLSYSWAFEREXPORTHEADER](../../../database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLSYSWAFEREXPORTHEADER_metadata.json) 的原生 TABLE DDL 及欄位、約束、索引、trigger、來源字元集字典；有可見 index 者亦取得 INDEX DDL。`TBLWIPEQPSETUPACCESSORY` 可見 index 為零，其他本批表各有一個可見 index；本批無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。


更新：2026-12-02。FunctionKey：`function:SYS:P_WAFER EXPORT CONFIG`；FunctionKey code：`SSP01`；Form：`frmWaferExportConfig`；ExecutionFile：`SS_P_WAFEREXPORT.DLL`。

## 來源與核對範圍

- 主畫面與 inline Designer：`D:/iMES/CSiMES/IC_CP_PKG/MESWin_IC_CP_PKG/SYS/SS_P_WaferExport/frmWaferExportConfig.vb`。
- 主檔定義視窗：同目錄 `frmWaferExportBasisDef.vb`；格式、Header 定義視窗：`frmWaferExportDetailDef.vb`；自訂 Bin 字元設定視窗：`frmWaferExportBinDef.vb`。
- Service：`D:/iMES/CSiMES/IC_CP_PKG/wsIC_CP_PKG/wsSYS/wsSYS.cs` 的 Load/Add/Edit/Copy/Delete Basis、Load/Delete/Update/Copy Detail/Header 與 Load/Add MAP Symbol Mapping。
- Core：`D:/iMES/CSiMES/IC_CP_PKG/MEStc_IC_CP_PKG/tcSYS/clsSYSEng.cs`；Basis Edit 另走 `D:/iMES/CSiMES/IC_CP_PKG/MEStc_P_Basis_UPD/clsP_Basis_UPD.cs`。
- 執行期消費者另見 WIP WPP02 [晶圓針測資料匯出](../WIP/晶圓針測資料匯出.md)。SSP01 是設定維護；WPP02 負責依 Lot 與 Wafer MAP 產生匯出，不能把兩個功能混為一頁。

## WinForms 畫面與操作

- 主畫面以 `CustomerLotNo`、`ProductNo`、`FunctionFlag` 查詢 Basis，依 CustomerLotNo、ProductNo 排序。此 Form 載入時固定傳 `FunctionFlag=1`；共用 FunctionFlag 下拉選單已註解。WPP02 Runtime 有 Automatic=1、Manual=0 兩種模式，但 SSP01 此表單實際維護／查詢的是 Automatic 設定。
- 選取一筆 Basis 後載入其 Detail／Header。Basis Grid 顯示 customer lot、product、輸出／備份目錄、檔名樣式、壓縮與 FTP 等資料；DataStamp 用於編輯控制。
- Basis Add、Copy 的 FunctionFlag 固定為 1；Edit 鎖定 CustomerLotNo／ProductNo，只改目錄、檔名樣式、壓縮及 FTP。CustomerLotNo、ProductNo、TargetFolder、FilePatten 必填；CustomerLotNo／ProductNo 中的 `*` 只能整欄等於 `*`。BackupFolder 選填。儲存時目錄會補上尾端分隔符；`ftp://` 目錄不檢查實體存在，其他路徑由 WinForms 主機檢查資料夾存在。FTP 與 CompressAllFile 各為 Yes／No。
- Copy Basis 新增另一組 key，並複製原 Basis 的 Detail、Header、自訂 Bin mapping。Delete Basis 先確認，再逐筆呼叫 Service；Core 依序刪除 mapping、Detail、Header、Basis。多選呼叫是否以單一交易提交，需由家用端核實執行 helper。
- Detail 以 ItemNo 排序；Add 使用最大 ItemNo + 1。編輯時用 `UpdSYSWaferExportDetailAndHeader` 對相同 key 先刪除舊 Detail／Header 再重建。Copy 明細會給新 ItemNo，複製 Header 與可用的 Bin mapping。Detail 欄位包含 ExportFormat、TargetFolder、BackupFolder、FilePatten、MAPOutputFlat、SymbolChar、CategoryName、ShowFailBin、BinSymbolType。
- Header 可新增／更新／多選刪除／上移／下移；刪除後重新編號。欄位包含 HeaderItemNo、HeaderName、HeaderType、HeaderValue、HeaderWidth、HeaderAlligent、HeaderKind、HeaderKind_Field。依 HeaderType 驗證 HeaderValue；Product／MO／Lot Property 類 HeaderKind 會載入對應屬性清單並驗證 PropertyNo。
- BinSymbolType 有標準 Bin64（0）、Bin36（1）、Bin78（2）與自訂（9）；Designer 中 Bin36／Bin78 選項目前隱藏且 disabled。自訂模式透過 `frmWaferExportBinDef` 維護 `BinNo`、`MAPSymbolText`、`MAPSymbolAscii`；儲存時要求至少一列，且 mapping row count 必須等於 Bin 數。Core 更新 mapping 採相同 key 先刪後插。
- 刪 Detail 時 Core 連帶刪該 ItemNo 的 Header／Bin mapping，再將後續 Detail、Header、mapping ItemNo 全部減 1。Basis 與 Detail 的來源 SQL 使用字串串接；Basis Edit 另傳 DataStamp。

## 資料表與 metadata

- 來源直接使用 `tblSYSWaferExportBasis`、`tblSYSWaferExportDetail`、`tblSYSWaferExportHeader` 及 `tbl_PSYSMAPSymbolMapping`。Schema／列關聯以 `(CustomerLotNo, ProductNo, FunctionFlag, ItemNo)` 串 Detail、Header、mapping；Basis key 為 `(CustomerLotNo, ProductNo, FunctionFlag)`。程式載入回傳 DataSet schema，但那不是可信 Oracle 原生 DDL。
- 屬性型 Header 另載產品、工單、Lot Property；格式選項、MAP 輸出角度、Bin 模板／mapping 等另有共用 lookup／template 服務。相關 lookup 的所有來源表與同版 schema 尚需依部署版 Service／metadata 補核。
- repo 的 `database/reference/` 與 `database/migrations/` 搜尋不到上述四張表的可信原生 Oracle DDL／metadata。桌機目前沒有可用的受保護 Oracle MESTEST profile；本輪未以 Oracle 查詢、未讀業務列，也未依 SQL 欄位名推測型別、PK、FK、index、default 或 CREATE-only SQL。家用端取得部署同版 DDL 前不得建表或補 migration。

## Service／Core 風險與相容注意

- `LoadSYSWaferExportBasis` 以可選條件載入 Basis；WinForms 明確用 FunctionFlag=1 並在本機排序。WPP02 另依 CustomerLotNo／ProductNo wildcard 次序解析 Basis；家用 API 應保留並測試既有匹配 precedence，且回傳 resolved 的完整 key。
- `EditSYSWaferExportBasis` 經 `clsP_Basis_UPD` 傳入 DataStamp／Reviser／ReviseDate。正式 API 應以 expected DataStamp 做樂觀鎖定並回報衝突；核實 updater 對更新 0 筆／多筆的實際錯誤語意。
- `UpdSYSWaferExportDetailAndHeader` 先刪同一 key 的 Detail／Header 再插回 Detail 和全部 Header；自訂 mapping 使用另一個 delete-then-insert Service。若分開呼叫或 helper 不包同一交易，部分失敗會使格式資料不一致；家用端需採單一交易涵蓋 Detail、Header 與 Bin mapping。
- Delete Basis 會硬刪整組子資料，沒有在 Form 做匯出歷史／runtime 引用檢查。需先確認既有檔案產生記錄是否保留設定 key；新 API 若有歷史引用，應定義刪除限制或停用方式。
- Header kind field、ExportFormat、MAP template、FTP 路徑與 Bin mapping 都影響伺服器產檔。Service 的動態值／字串 SQL 不可直接帶入新 API；以固定 allowlist、參數化查詢、授權及服務端路徑／FTP 設定替換。
- 路徑存在性驗證是舊 WinForms 對用戶端檔案系統的檢查，瀏覽器不能安全或正確地照搬。新的產檔 API 必須使用伺服器受控目錄、避免任意 UNC／FTP URL 寫入，FTP credentials 不可從前端傳入。

## Vue DEV 假資料

- `web/src/components/WaferExportConfigDevPreview.vue` 掛於 `function:SYS:P_WAFER EXPORT CONFIG`。頁面提供 FunctionFlag=1 Basis 查詢、排序、Add／Edit／Copy／級聯 Delete；格式明細 CRUD／Copy／Delete 與 ItemNo 重排；Header 新增、移除、排序及 HeaderKind；自訂 Bin symbol mapping 編輯。
- 假資料含 CustomerLotNo／ProductNo wildcard、local／UNC／FTP 文字目錄、不同 ExportFormat 和 Bin 類型。DEV 只驗必填、wildcard 整欄規則、Header／自訂 mapping 必要欄位及 ASCII 範圍；只在記憶體模擬，不存 localStorage、不呼叫 Service、不檢查路徑、不產檔、不傳 FTP、不連 Oracle 或 PostgreSQL。
- 實際 ExportFormat、HeaderType ValueList、PropertyNo／HeaderKind lookup、MAP 模板與 Bin 模板由正式 Service 提供；DEV 用有限合成選項，不宣稱複製所有客戶格式。
- 公司端交付時未執行 build、test 或 browser；交付前做靜態檢閱及 `git diff --check`。

## 家用端 API／schema handoff

- 先 Pull 此規格，取得部署同版 `tblSYSWaferExportBasis`、`tblSYSWaferExportDetail`、`tblSYSWaferExportHeader`、`tbl_PSYSMAPSymbolMapping` 原生 Oracle DDL／dictionary：欄位型別、VARCHAR2 BYTE／CHAR、NULL／default、PK／UK／FK、index、trigger、字元集，含零筆物件證據。再唯讀核 YMES 全 schema、migration、writers、grants 及既有等價表；已存在就沿用，缺原始 DDL 時不要建立 CREATE-only migration。
- API 建議提供依完整 key 的 Basis 查詢／新增／DataStamp 編輯／刪除，及同一交易內的 Detail + Header + Bin mapping 新增／整筆替換／複製／刪除。Basis 刪除應回傳引用阻擋與結果；多筆操作回報逐筆狀態或採明確全批交易。
- 以參數化 SQL、FunctionFlag enum、使用者授權、DataStamp 衝突檢查及固定 ExportFormat／HeaderType／Property source allowlist 實作。對 output／backup path、FTP host／path 只使用 server protected config 與允許目錄；不接受 browser 任意絕對路徑或憑證。產檔 API 與 SSP01 設定 CRUD 分開，WPP02 runtime 經伺服器產生檔案及 manifest。
- 公司端本輪只完成 Vue DEV 與規格；未連 YMES PostgreSQL、未新增 schema／migration、未實作或驗收 API、未 SSH／部署。

## 家用 DEV 畫面保護（2026-12-03）

預覽僅在開發版及開發區顯示；切換帳號或離開開發區同步還原合成主明細、查詢、草稿及視窗。主檔複製先完整快照 Detail／Header／Bin 後再加入合成資料；明細複製與儲存改為複製純量欄位，避開 Vue reactive 物件無法 `structuredClone` 的問題。

編輯及刪除操作固定主檔／明細目標並重驗資料快照；確認視窗列出目標，modal 開啟時背景 inert。明細 Apply 後轉為同一筆編輯，以免連續 Apply 建立多筆。這些是 DEV 記憶體操作，不代表正式交易、唯一鍵或權限已完成。

單元件 `vue-tsc --noEmit` 通過；隔離 app-browser 操作及獨立複審尚待完成。正式 API、資料庫、檔案與 FTP 均未操作。

## 家用端 app-browser 隔離測試（2026-12-03）

以禁止 API 的合成 Vue host 操作元件 SHA-256 `31f0ef6bd21df536252fd52b35787c41cfaf08664eeca752a13796dffee17391`：編輯既有 Item 1 並新增 Header，Apply／Confirm 後列表顯示 4 筆；將主檔複製成 `QA-COPY / PROBE-12`，新主檔有兩筆明細，第一筆保留 4 個 Header，第二筆顯示 3 個自訂 Bin 對應。刪除確認顯示該複製目標及連帶範圍，取消後切換帳號重設為原 3 筆主檔；切離 DEV 顯示限制。僅驗以上記憶體操作，未驗正式 API、檔案、FTP 或資料庫；其他操作仍需補測。

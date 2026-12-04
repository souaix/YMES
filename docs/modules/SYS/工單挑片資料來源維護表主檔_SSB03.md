# SSB03 工單挑片資料來源維護表主檔

## 2026-12-04 MESTEST 既有表 metadata 補查

- 唯讀查詢 MESTEST 可見範圍，已補 [TBLSYSMOCHOOSEWAFERTABLE](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSYSMOCHOOSEWAFERTABLE_metadata.json) 的欄位與長度語意、constraints、索引、trigger 狀態及來源字元集；沿用既有 table DDL，本次 TABLE DDL 標記 SKIPPED。未讀業務列、未執行 DDL／DML；部署版本一致性與其他行為、授權及交易契約仍待核。下方歷史缺件敘述記錄當時狀態。


- FunctionNo：**B_MO CHOOSE WAFER TABLE**
- FunctionKey：**SSB03**
- Form：**frmMOChooseWaferTableBasis**
- 公司端狀態：完成 Vue DEV 假資料互動與家用端 handoff；未連 PostgreSQL、未實作正式 API。
- 本頁只維護「哪個 MO 功能在各 PS 使用哪些料號、供應商、測試摘要表，以及挑片規則」；不執行工單建立或挑片。

## 原始碼與呼叫關係

- Form 與主清單：D:\iMES\CSiMES\Industry_Base\MESWin_Industry_Base\SYS\SS_B_MOChooseWaferTableBasis\frmMOChooseWaferTableBasis.vb。
- 新增／編輯定義窗與控制項：同資料夾 frmMOChooseWaferTableBasisDef.vb（Form 的 inline Def／Designer）。
- Service：D:\iMES\CSiMES\Industry_Base\MESws_Industry_Base\wsSYS\wsSYS_Base.cs 的 LoadMOChooseWaferTable、AddMOChooseWaferTable、EditMOChooseWaferTable、DelMOChooseWaferTable、LoadMOChooseWaferMenuItem。
- Core：D:\iMES\CSiMES\Industry_Base\MEStc_Industry_Base\tcSYS\clsSYSEng_Industry_Base.cs 的查詢、新增、刪除及 FunctionNo 重複檢查；編輯委派 D:\iMES\CSiMES\Industry_Base\MEStc_B_Basis_UPD\clsB_Basis_UPD.cs。
- 下游：MEStc_Industry_Base\tcPRD\clsPRD_Industry_Base.cs 的 LoadSYSMOChooseWaferTable 依設定取回可供挑選的測試摘要欄位；MEStc_Industry_Base\tcOE\clsOE_Industry_Base.cs 的 ShowMOChooseWaferTable 供工單作業讀取。WinForms 挑片規則窗也會載入設定與摘要欄位。
- 桌機已在本機 D:\iMES 找到並直接核對上述來源。未使用截圖推定流程。

## WinForms 畫面與互動

### 主清單

- Form 載入時呼叫 LoadMOChooseWaferTable；搜尋欄位只有 FunctionNo。資料列以 FunctionNo 做為編輯、刪除與回到清單的識別值。
- 清單欄位包含 FunctionNo、AssingInventoryNo、AssingVendorNo、AssingTableName、PSNo、MustChooseWafer、MustSameCassette、UseDoubleUnit、MOClass、Description、Creator／CreateDate、Reviser／ReviseDate；DataStamp 隱藏。
- 支援新增、編輯、複製與多選刪除。複製沿用來源值，但以新 FunctionNo 建立資料。
- 刪除前確認後，主畫面逐筆呼叫 DelMOChooseWaferTable；Core 以 FunctionNo 直接硬刪，沒有檢查工單／挑片規則引用，也沒有整批交易保證。

### 欄位與定義窗

- 必填：FunctionNo、AssingInventoryNo、PSNo、AssingTableName、MustChooseWafer、MustSameCassette、UseDoubleUnit、MOClass。AssingVendorNo、Description 可空白。
- FunctionNo 選項由 LoadMOChooseWaferMenuItem 載入並按 MenuOrder 排序；編輯時不可變更，新增／複製可選。
- MOClass 依 FunctionNo 第 12 個字元開始取值。選取 FunctionNo 時更新 MOClass；B_MO BASIS PKG 會把 UseDoubleUnit 預設為 Y，其餘功能預設為 N。
- 庫存料號按鈕呼叫 wsSMD.LoadInventoryBasis，條件為 IssueState=2、InventoryType=0|2（原料／半成品），可多選並以逗號儲存。
- 供應商按鈕呼叫 wsMTL.LoadMaterialVendor，條件為 IssueState=2，可多選。
- PSNo 按鈕呼叫 wsPRS.LoadProductionSegment，條件為 IssueState=2，單選。
- 測試摘要表按鈕呼叫 Industry_Base.wsSYS.LoadTestSummaryTable，條件為 IssueState=2，可多選。來源特別註明不按目前 PSNo 過濾，因 COW 挑片可能要選 EPI 等其他區段的摘要表。
- Form 儲存時將上述識別欄位轉大寫。新增／複製設定 Creator／CreateDate；編輯鎖定 FunctionNo、傳 DataStamp，更新 Reviser／ReviseDate。
- 原始碼宣告 intMustChooseWafer 的註解寫「0:YES 1:NO」，但同一 Form 的讀取與儲存事件實際是 Yes=1、No=0。DEV 依事件處理的值模擬，正式 API 應依同版資料／ValueList 再確認此註解差異。

## Service、Core 與資料契約

- Oracle 邏輯 DDL 已在 repo：[mestest_prd_choose_wafer_source_ddl.sql](../../../database/reference/mestest_prd_choose_wafer_source_ddl.sql)。MESTEST.TBLSYSMOCHOOSEWAFERTABLE 共 15 欄，PK 為 FunctionNo：
  - FunctionNo VARCHAR2(50 BYTE) NOT NULL
  - AssingInventoryNo VARCHAR2(4000 BYTE) NOT NULL
  - AssingVendorNo VARCHAR2(4000 BYTE) NULL
  - AssingTableName VARCHAR2(4000 BYTE) NULL
  - PSNo VARCHAR2(50 BYTE) NOT NULL
  - MustChooseWafer NUMBER(1,0) NOT NULL
  - MOClass VARCHAR2(20 BYTE) NOT NULL
  - Description VARCHAR2(255 BYTE) NULL
  - Creator VARCHAR2(10 BYTE) NOT NULL；CreateDate DATE NOT NULL
  - MustSameCassette NUMBER(1,0)、UseDoubleUnit VARCHAR2(1 BYTE)、DataStamp NUMBER(11,0)、Reviser VARCHAR2(10 BYTE)、ReviseDate DATE 均可空。
- 對應 PostgreSQL CREATE-only 參考已存在於 [mestest_prd_choose_wafer_create.sql](../../../database/reference/mestest_prd_choose_wafer_create.sql)；不要新增重複 CREATE。桌機未檢查家用 YMES live schema，家用端需先比對既有物件、migration、grants、indexes 與 writers，再決定沿用或套用既有 CREATE-only。
- Add Service 先呼叫 ChkSYSMoChooseWafer（以大寫 FunctionNo 查重），再交 Core 寫入；UseDoubleUnit 由 Additional XML 傳入。Load 以 FunctionNo、料號、供應商、table、PS 等可選條件組查詢。Delete 以 FunctionNo 硬刪。
- Edit Service 經 clsB_Basis_UPD.EditMOChooseWaferTable 更新欄位、Reviser／ReviseDate、DataStamp；SQL 的條件含 FunctionNo + 預期 DataStamp，DataStamp 成功時加一，並使用 ExecuteSQLNoneQuery(..., 1, true)。家用端需驗證 helper 在零筆時確實回報 stale conflict；目前桌機沒有執行正式 API。
- Core 查詢／更新使用字串組 SQL。正式 API 必須使用參數化查詢；FunctionNo 唯一性以資料庫約束作最後防線，並對輸入長度、逗號清單與欄位值驗證。
- LoadSYSMOChooseWaferTable(GetColumns=true) 從 AssingTableName 拆出逗號分隔表名，再查其欄位 metadata，排除 FILENAME、COMPONENTNO、EQUIPMENTNO、PROGRAMNO、TESTDATE、IMPORTUSERNO、IMPORTDATE、DESCRIPTION。來源將 table name 拼入 SQL identifier／IN 清單；正式 API 不可接受任意客戶端 table／SQL，需以已確認的摘要表登錄清單與安全 identifier allowlist 限定。

## Vue DEV 完成範圍

- 已新增 web/src/components/MoChooseWaferTableBasisDevPreview.vue 並接入 App.vue 的 B_MO CHOOSE WAFER TABLE 路由。
- 使用明確標示的 DEV 合成資料，提供 FunctionNo 查詢、資料列選取、多選硬刪除確認、新增／編輯／複製、必填檢查、欄位大寫、MOClass 推導、UseDoubleUnit 預設、DataStamp 遞增模擬及 Creator／Reviser 資訊。
- 料號、供應商、PSNo、摘要表 lookup 是本機合成 fixtures；只模擬 WinForms 的條件與單／多選互動，不連 lookup Service、不讀業務資料、不建立工單、不執行挑片。
- DEV 刪除確認明示來源為硬刪且缺少引用檢查，提醒正式端需先查下游依賴。

## 家用端 API／schema handoff

- 先唯讀核對 YMES 內 tblsysmochoosewafertable 是否已存在及其欄位、PK、indexes、grants、觸發器與所有 writers；比對 Oracle DDL 與既有 CREATE-only 後再做決定。桌機沒有連 PostgreSQL，也沒有套 migration。
- 建議讀取 API 支援 FunctionNo、PSNo 等明確查詢條件；FunctionNo menu、Active Inventory（InventoryType 0／2）、Active Vendor、Active PS、Active Test Summary Table 提供分離的 lookup API。不可讓前端傳任意 table identifier 或 AdditionalXml。
- 新增／複製需驗證必填欄位、長度、FunctionNo 菜單授權及唯一性；MOClass 由受信任的 FunctionNo 規則產生或比對，不採信客戶端任意值。確認 MustChooseWafer 的 0／1 正式語意後再落 API。
- 編輯使用 FunctionNo + expected DataStamp 樂觀鎖定；零筆更新回傳版本衝突並稽核操作者。Update 包含 Reviser／ReviseDate，DataStamp 遞增。
- 刪除前確認 PRD 挑片規則、OE 工單建立／歷史資料、其他 consumers 和 FK；定義硬刪／停用與稽核策略。若保留多選逐筆行為，回傳每筆結果並明確標示部分成功；若改成單一交易，記錄相對 WinForms 的差異。
- 摘要表欄位 metadata 只從受控的 table allowlist 讀取，使用 schema/table 權限白名單；不得接受任意 identifier／raw SQL，也不可把不存在或未核的欄位寫成 Create SQL。

## 未完成／限制

- Oracle DDL 與 CREATE-only 參考已在 repo，因此欄位結構不是缺件；公司端交接時沒有受保護 Oracle profile，未額外 live 查 MESTEST 的 trigger／完整索引／部署版本差異，亦尚未核家用 YMES schema。
- 公司端交接時未執行 build／tests／browser；家用端後續結果見下方紀錄。

## 家用端 DEV 防護候選（2026-12-03）

- 本機 DEV 與開發區雙重 gate；切換 DEV 或登入者同步重置合成資料、查詢、選取、各視窗及表單。非 DEV 僅顯示尚未接入提示，不呼叫正式 API。
- 編輯／複製的 scalar 快照不再對 Vue Proxy 使用 structuredClone；保存前核對來源、可見選取及快照，新增／複製套用後轉編輯並更新快照。查詢條件變動清選取及暫停操作；刪除視窗列出目標並重驗整筆快照，彈窗與 lookup 分層鎖背景。
- 元件 SHA-256 `976fbfbb2cb169be9454d0f1ab7677a11d47092cdacadec70b41d57dc9034f26`，單元件 vue-tsc 與獨立靜態複審通過；隔離 app-browser 實測另行記錄。以上僅 DEV 合成資料，不表示來源正式資料、DB、API 或權限已完成。

## 家用端唯讀 catalog 與 API 候選（2026-12-03）

- PPK／SSH 執行 READ ONLY catalog 查詢，核對正式 database `ymes`、5432 與 PostgreSQL system identifier 後，所有 schema 的 relation 名稱含底線歸一均未發現 `tblsysmochoosewafertable`；因此未取得既有欄位、constraint 或 index。此查詢未讀業務列或修改遠端；來源 DDL 與 CREATE-only 已在 repo，不需重索。觸發器數 0 僅表示目標 relation 不存在，不能推斷原生來源沒有 trigger。
- 本機 `GET /api/system/mo-choose-wafer-tables` 提供 15 欄唯讀候選，FunctionNo 以 typed 參數作字面包含查詢，依 C collation 排序，500 筆上限超出回 413 且不回部分資料。資料庫連線在只讀交易中查詢；沒有寫入、動態 table identifier、摘要表欄位查詢或 lookup。Function gate 與 source 均沒有註冊，缺一時 503；正式 UI 未接線。現有 gate 僅 bool、source 沒有 row scope，如有資料範圍限制須設計 server-derived scope 與 SQL 並測試，不可只憑登入開放。
- 完整 API 本機 build 0 warning/error；`tests/isolated/ssb03-read-http` 以真 controller／合成身分／假 gate 與資料來源完成 17 項 loopback HTTP／handler／命令斷言。獨立 PostgreSQL 14 以合成表及真 `PostgresMoChooseWaferSource` 另通過 12 項，涵蓋 15 欄及 nullable、numeric 邊界、時間、C 排序、字面特殊字元、ASCII 大小寫、SQL 形字串、500／501 上限及撤 SELECT 後 503。C locale 下 é／É 不折疊，中文未測；測試 gate 非正式 ACL，來源磁碟 SHA `fcf22744175fa581aff49e0b9b4586bb1f36e331f7c1cfba85473e9f8c08dd84` 未綁定編譯 DLL；隔離 15553 叢集及合成資料、憑證已清理。未驗正式 cookie、Function/data ACL、正式 DB grant、正式資料或部署。
- app-browser 使用本機 5296 隔離 host，實際操作缺 gate、拒絕及允許三種情況，分別觀察 503、403、200；允許時顯示 `QA-WAFER` 合成資料。此 host 為真 controller 搭配假登入／gate／資料來源，未連正式資料庫或正式 API。
- PG 真 source 測試已整理為可從 repo 執行的 `tests/isolated/ssb03-read-pg`；在重新建立的本機隔離 PG14 另重跑 12 項通過，測試資料、叢集與一次性憑證經身分／路徑核實後清理。其 synthetic connection role option、假 gate、C locale 及 DLL 未 byte 綁定等限制同上。
- 來源 15 欄／FunctionNo 主鍵的 CREATE-only migration `0164_ssb03_mo_choose_wafer.sql` 已遠端建立空表並通過 postcheck；未授 `ymes_app` SELECT 或寫入權限。部署前 YMES schema dump `/opt/ymes/backups/ymes-before-ssb03-choose-wafer-0164-wayq7dSS.dump` SHA-256 `fce6b12bce13ec04ee74306cd8ca706c786e084f702f451d45613d15c3ad1c6f`，已完整解碼並核 hash，尚未還原演練；服務身分一致。不能重跑 0164，也不代表 API 或實際 Function gate 已開放。已交來源 DDL 標示 VARCHAR2 BYTE；原生 trigger／完整索引、來源字元集及與 PG 字元數限制的等價性仍待核。

## 家用端 app-browser 隔離測試（2026-12-03）

在禁止 API 的合成 Vue host 操作元件 SHA-256 `976fbfbb2cb169be9454d0f1ab7677a11d47092cdacadec70b41d57dc9034f26`：選取資料可開啟編輯、修改並套用；切換 QA 使用者後編輯視窗關閉並重置為原 3 筆。多選刪除確認列出兩個 FunctionNo，取消後資料仍在；變更搜尋草稿清除兩筆選取並停用操作。切離 DEV 顯示尚未接入正式 API；重啟 DEV 後複製視窗可開啟並保留來源欄位。僅驗上述合成操作，未驗完整新增／刪除或正式 API。

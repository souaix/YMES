# RTP02 晶圓視覺化報表

## 2026-12-04 Wafer Map 結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBL_CPWIPWAFERMAP](../../../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPWIPWAFERMAP_metadata.json)、[TBL_CPWIPWAFERPARAMETER](../../../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPWIPWAFERPARAMETER_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集字典；各表可見一個 index、無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。


## 2026-12-04 共用表結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBL_CPSYSBIN](../../../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPSYSBIN_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集字典；各表可見一個 index、無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核。舊缺件敘述反映當時狀態；不據快照猜建或直接執行正式 schema。


## 2026-12-04 來源秒數邊界補查

- 本機 `D:\iMES\CSiMES\IC_CP_PKG\MESWin_IC_CP_PKG\RPT\RT_P_RPTWaferMAP_VisualReport\frmRPTWaferVisualRrport.vb` inline Designer 的結束時間控制項顯示 `yyyy/MM/dd H:mm:ss`（第 281–283 行）；Form 初始化將迄日設為當日 `23:59:59`（第 1818 行），查詢時按當時 `dtpEndTestTime.Value` 格式化 `yyyy/MM/dd HH:mm:ss` 傳入 `endtesttime`（第 1242–1244 行）。沒有在這條送出路徑自動把選定分鐘的秒數補成 59。
- `IC_CP_PKG\wsIC_CP_PKG\wsWIP\wsWIP.cs` 的 `LoadCPWIPWaferBINSummaryRPT` 以 `Convert.ToDateTime` 解析該值（第 9564–9569 行）；`IC_CP_PKG\MEStc_IC_CP_PKG\tcWIP\clsLot.cs` 的同名方法以 `A.EndTestTime <= To_Date(..., 'YYYY/MM/DD HH24:MI:SS')` 比較傳入秒數，端點含界（第 16759–16761 行）。已交 [MESTEST 字典快照](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json)的 `ENDTESTTIME` 為 Oracle DATE，並不證明報表實際資料庫同源同版。
- Windows PowerShell 5.1／.NET Framework [16 項合成測試](../../../tests/isolated/rtp02-source-time/README.md)在 zh-TW、en-US 下模擬 Form 格式化、Service 解析及含界秒數比較：上限 `12:34:00` 包含同秒、排除 `12:34:01` 和 `12:34:59`；上限 `12:34:59` 包含同秒、不含下一分鐘。未執行 Form、控件、Service 或資料庫查詢。
- 僅修改 HH:mm 時 DateTimePicker 最終保留的秒位、實際部署 Form／Service／Core 與 Culture、報表資料庫的欄位型別與精度仍須核實；不可把分鐘顯示假定為自動補 `:00` 或 `:59`，亦不可將此合成測試視為正式 API 實測。

## 2026-12-04 MESTEST 既有表 metadata 補查

- 唯讀查詢 MESTEST 可見範圍，已補 [TBLOEMOPROPERTY](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOEMOPROPERTY_metadata.json) 的欄位與長度語意、constraints、索引、trigger 狀態及來源字元集；沿用既有 table DDL，本次 TABLE DDL 標記 SKIPPED。未讀業務列、未執行 DDL／DML；部署版本一致性與其他行為、授權及交易契約仍待核。下方歷史缺件敘述記錄當時狀態。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[TBL_CPWIPWAFERBINDEFINE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINDEFINE_metadata.json)、[TBL_CPWIPWAFERBINSUMMARY](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


狀態：公司端 Vue DEV 假資料與來源規格完成；家用端正式唯讀 API／schema 尚未核對。

## 來源與範圍

- FunctionKey：`RTP02`；FunctionNo：`P_WAFER VISUALIZATION REPORT`；選單：RPT／芯片測試報表；Form：`frmRPTWaferVisualReport`；DLL：`RT_P_RPTWaferMAP_VisualReport.dll`；IC/CP package。
- THEIL Form 的控制項／inline Designer 在 `D:\TP-iMes\iMES_THEIL_TP\IC_CP_PKG\MESWin_IC_CP_PKG\RPT\RT_P_RPTWaferMAP_VisualReport\frmRPTWaferVisualRrport.vb`；沒有獨立的主 Form Designer 檔。單片 bin 色彩視窗 `frmProgramBinColorSet.vb` 也在相同專案，含 inline Designer。
- Service：`IC_CP_PKG.wsWIP.LoadCPWIPWaferBINSummaryRPT`、`LoadWaferMapBySummary`、`LoadWaferMapBysummaryPlus`、`LoadWIPWaferParameter`；另呼叫 `wsPRD.LoadPRDCPProgramBinDefine`、`wsSYS.LoadParameter`、`wsOP.LoadProbeYOP`、`wsPRD.LoadProgramNo` 與 CustomerBasis lookup。
- Core：`MEStc_IC_CP_PKG\tcWIP\clsLot.cs` 的 summary、map、parameter 查詢；MO／Product／Program lookup 分別由對應 Core class 提供。Excel 輸出 helper 位於 `iMES_Service\iMESWaferMAPHandler\clsWaferExportHanlder.vb`。

## Form／查詢行為

- Form 開啟預設 Final Result；StartTestTime 起日為當月 1 日 00:00，EndTestTime 迄日為當日 23:59:59。CustomerNo、OPNo 由 lookup 選擇，OP 清單限制 `CP_PROBE=Y` 且 IssueState=2；其餘 MO、Lot、Component 由使用者輸入。OP 是單選。
- 欄位 checkbox 控制是否送出 CustomerNo、OPNo、MONo、LotNo、ComponentNo 與起迄日期。Form 驗證卻只看 Customer／MO／Lot 的輸入文字有無值，沒有檢查 checkbox；可能在無有效條件時送出空查詢。DEV 改為要求至少一個已啟用的 Customer／MO／Lot 欄位有值。
- Form 的 ComponentNo 送出條件誤用 `chkCustomerNo.Checked`；正確對應應為 `chkComponentNo.Checked`。DEV 依 Component checkbox 處理，正式端需修正。
- Final Result 不送 `CurVersion`，Core 以預設值限制 `CurVersion=1`；History 送 `CurVersion=2`，Core 對非預設值不加版本條件，代表查所有版本。
- CustomerNo 以 Customer 主檔關聯 MES Lot 篩選；OPNo 精確比對；MONo、ComponentNo 使用包含式比對；LotNo 透過 `tblWIPComponentState.LotNo` 找 `ComponentNo`；日期起點限制 `StartTestTime >=`，迄點限制 `EndTestTime <=`。Core 另接受 `FormEndTestTime`、`ToEndTestTime`，此 Form 未傳。
- 查詢主要資料由 `TBL_CPWIPWAFERBINSUMMARY A` 左連 `tblWIPLotBasis B`（`B.BaseLotNo = A.MESLotNo`），回傳產品、Program／Version、CustomerLot、MO、Lot、MES Lot、OP、Slot、測試數量／良率／時間、WaferSerialNo、設備欄位及 BIN00–BIN100。Core 另補 WaferID／測試次數；測試次數以同 Component／OP 的 Distinct LogGroupSerial 計算，為逐列補查。
- 結果依 MONo、OPNo、CustomerLotNo、MESLOTNO、WaferSlotNo、EndTestTime、UploadDate 排序。Grid 顯示 Component、Product、Program／Version、MO、OP、CustomerLot、Wafer Slot、EndTestTime、UploadDate；BIN 欄與部分數量欄在來源畫面隱藏。

## Wafer Map、色彩與匯出

- 點選結果列後按 View，Form 以 WaferSerialNo、MONo、SlotNo 組 DataPK 呼叫 `LoadWaferMapBysummaryPlus`，讀 `TBL_CPWIPWAFERMAP` 並合併 MO property／component、`TBL_CPWIPWAFERBINDEFINE`、WaferParameter、Contact Attribute／Equipment、ComponentBasis、Enterprise parameter、Program Bin 與 System Bin 等報表資料，再呼叫 `ExportBin_WaferVisualRrport_Single_New` 產生單片 XLSX，放入 `%TEMP%\ExcelView` 後開啟。
- `LoadWaferMapBysummaryPlus` 會額外組出 `WIPWaferMAP`、MO Property、MO Component、Wafer Bin Define、Contact Attribute／Equipment、ExtraInfo、ComponentBasis 等 DataSet；設備補充資料依 Equipment Class 3／5。
- 多片匯出只取已勾選列；最多 25 片；ProgramNo／ProgramVersion 必須相同；MO 與 CustomerLotNo 必須相同；SizeX／SizeY 必須一致。OP 相同及 Slot 唯一的檢查在來源中已註解，不能當成現行限制。
- Single Page 預設呼叫 `ExportBin_WaferVisualRrport_Multi_Collection` 合併同頁；Multi Page 呼叫 `ExportBin_WaferVisualRrport_Multi_Isolation` 分頁。正式檔為 XLSX。
- SetBinColor 只允許同 ProgramNo／ProgramVersion 的已選列，開啟 `frmProgramBinColorSet`，讀取 Program Bin 與 System Bin 定義並維護本機 `dtProBinColor`；重新查詢會清除此暫存。Form 啟動會以 `ObjectFileHandler` 載入 `PD_P_CPProgramDefine`、`PD_P_CPProgramDefineBin` 設定。這是本機設定／Excel 呈現，不是報表資料庫寫入。

## Vue DEV

- Route：`/YMES/RPT/WaferVisualizationReport`；fallback menu：RPT／芯片測試報表。
- 固定合成 Customer／OP／MO／Lot／Component／Wafer／BIN 資料，模擬 checkbox 條件、Final／History、日期篩選、排序、結果勾選、單片 Wafer Map、色彩設定、單頁／多頁選擇與匯出條件驗證。
- Wafer 點位是合成示意，彙總數量取固定假資料。CSV 模擬多片報表欄位，SVG 模擬單片圖；不呼叫 Service／API／資料庫、不讀取或寫入本機 bin 色彩檔。正式 XLSX 樣板與格式由來源 `clsWaferExportHanlder` 負責，DEV CSV／SVG 不是正式契約。

## 家用端 API／schema handoff

- 建議提供 Function ACL 保護、參數化且有日期跨度／回傳筆數上限的唯讀 `GET /api/rpt/wafer-visualization`；至少要求已啟用的 CustomerNo、MONo、LotNo 其中一項。OP 單值；回傳固定欄位與 `bins: { BINxx: count }` map，不依賴 SQL／動態欄名。保留 Final=`CurVersion=1`、History=全部版本的來源語意。
- Wafer Map 可併入受限結果或另提供以 WaferSerialNo + MONo + SlotNo 為複合條件的唯讀 endpoint；單用 WaferSerialNo 不能假定唯一。回傳 WIPWaferMAP 點位與匯出必需的 Bin／Parameter／MO／設備／Attribute 資料，先確認必要欄位及資料關聯，再裁減來源 DataSet。
- 多片匯出沿用 25 片、相同 Program／Version、同 MO／CustomerLot、相同 SizeX／SizeY 的防護。需由家用端核對來源 workbook layout／公式與 Bin Color local preference 如何在 Web 版承接；目前來源未提供下載樣板或 Web 色彩持久化契約。不要把單片查詢、本機 `ObjectFileHandler` 設定混為正式資料寫入。
- 查詢涉及來源明確使用的表／關聯：`TBL_CPWIPWAFERBINSUMMARY`、`tblWIPLotBasis`、`tblWIPComponentState`、`TBL_CPWIPWAFERMAP`、`TBL_CPWIPWAFERBINDEFINE`、`tbl_CPWIPWaferParameter`、`tbl_CPSYSBin`、`tblSYSParameter`、MO property／component、Contact Attribute／Equipment、`tblEQPEquipmentBasis`、ComponentBasis 與 Customer／OP／Program lookup。報表唯讀，不要求新增業務資料表。
- repo 內 `docs/modules/WIP/晶圓針測資料匯出.md` 有列出 Wafer MAP、Bin Summary、Bin Define 等共享查詢來源；尚無上述表的完整同版 Oracle DDL／metadata handoff。桌機無可用受保護 Oracle profile／attachment，本輪未連 MESTEST，沒有推測 CREATE-only SQL。家用端先以 YMES live catalog／既有 migrations 核對 schema；不存在可用 DDL 時，沿公司端取得部署同版 Oracle metadata 後再決定是否需 migration。
- Core SQL 以字串串接，正式端須改參數化；以複合 Wafer key 避免跨工單／Slot 錯配，限制歷史查詢跨度與分頁，保留穩定排序，並從登入者權限套用 Customer／Lot 範圍。

## 未驗證

- 公司端來源盤點時未連 MESTEST 或 YMES PostgreSQL；家用端唯讀 catalog 盤點見下方，尚未實作／驗收正式 API、schema 或 migration。
- 未執行 build／test/browser；完成靜態檢閱與 `git diff --check` 後提交。

## 2026-12-03 家用端 DEV 狀態修正

- 條件、啟用狀態或 Final／History 變更時同步清除結果、勾選、作用列與 Wafer Map，需重新查詢才能檢視或匯出；切換作用列清除先前地圖，避免以舊晶圓圖執行 SVG 匯出。查詢時清除本次 Bin 色彩暫存，與來源重新查詢的行為一致。
- 已啟用的時間必須有效，雙邊反序會提示且不保留舊結果；未啟用的時間不限制查詢。App 傳入登入者編號，DEV 預覽要求非空身分並隨身分更換重新建立；關閉 DEV 時顯示正式 API 未完成。
- 單元件 `vue-tsc --noEmit` 與指定檔案 `git diff --check` 通過；合成隔離站固定 wrapper SHA `609dad3eb9bdb859927e268b1dc17761bbda56a8d72ddb6074cf9cddcae5602d`、DEV SHA `618a2e947407023326f6540a8be77d895d88ca49485dc9c6a7c5d82b7055934a`，禁止頁面 API 連線。瀏覽器操作見下一條；未驗正式 DB、授權或 XLSX 契約。
- app-browser 於上述固定 SHA 的合成隔離站驗證：ACME 查詢兩筆、勾首列並單片檢視顯示 WF-AC-0811-01；切第二列清圖並停用 SVG，再檢視顯示 WF-AC-0811-02；切 History 清結果及勾選並停用匯出；日期反序顯示錯誤；重查後切 QA-B 清條件與結果，關 DEV 顯示正式 API 未完成。未實際下載匯出檔，未驗全部色彩與版面。
- 時間精度待核：目前 DEV 使用 `datetime-local` 的分鐘輸入，迄日換算為該分鐘的 `:00`；原生 Form 預設迄日為當日 `23:59:59`。現有合成 fixture 無秒，尚未驗證含秒記錄在邊界的結果；正式 API 的時間精度、迄點語意與預設值需對照來源契約及含秒測試，不能據此宣稱已修正或驗證一致。

## 2026-12-03 家用端唯讀 catalog 盤點

- 依家用端 PPK／SSH 對 YMES PostgreSQL catalog 的唯讀盤點，`TBL_CPWIPWAFERBINSUMMARY`、`TBL_CPWIPWAFERMAP`、`TBL_CPWIPWAFERBINDEFINE`、`tbl_CPWIPWaferParameter`、`tbl_CPSYSBin` 在全 schema 均未發現大小寫／去底線等價 relation 或 type；repo 無可信來源 DDL，缺件已列公司交接。
- Lot、ComponentState、System Parameter、MO／Component、設備及 OP 的既存候選表，app 有表級 SELECT。MOProperty 與 ComponentBasis 存在但 app 無表級 SELECT；欄級權限未核，不能據此推斷完全無法讀取。Program／Contact 相關的實際 join 尚未證實，不依候選名稱假定關聯或建立表。
- 本次僅核 catalog 與權限，未讀業務列、未修改遠端；表存在及 SELECT 權限不證明來源全欄一致、資料關聯正確或正式 API 可用。
- 本次核對 DB `ymes`／5432、system identifier `7483802566828922547` 與 data_directory。`YMES` 普通表中 app 有表級 SELECT 的候選為 `tblwiplotbasis`、`tblwipcomponentstate`、`tblsysparameter`、`tbleqpequipmentbasis`、`tbloemobasis`、`tbloemocomponent`、`tblwipcont_equipment`、`tblopbasis`、`tblopproperty`；無表級 SELECT 的兩張為 `tbloemoproperty`、`tblwipcomponentbasis`。OE／WIP contact 只是其他模組來源所提供的候選，未證實 RTP02 原生實際 join；欄位只核數量與 PK，未逐欄與 Oracle 比對或核 trigger。

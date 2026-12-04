# RTP01 WaferMap 報表查詢

## 2026-12-04 Wafer Map 結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBL_CPWIPWAFERMAP](../../../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPWIPWAFERMAP_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集字典；各表可見一個 index、無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。


## 2026-12-04 MESTEST 指定範圍 metadata 補查

- 以下僅為 MESTEST 可見範圍中各連結標示的查詢項目；未讀業務列，未執行 DDL／DML，本批未取 table DDL。部署版一致性及未列出的結構、行為、交易和授權契約仍待核；歷史缺件敘述記錄當時狀態。
- `TBLWIPCONT_COMPONENT`：[索引](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPCONT_COMPONENT_indexes_metadata.json)。


## 2026-12-04 MESTEST 既有表 metadata 補查

- 唯讀查詢 MESTEST 可見範圍，已補 [TBLOEMOPROPERTY](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOEMOPROPERTY_metadata.json) 的欄位與長度語意、constraints、索引、trigger 狀態及來源字元集；沿用既有 table DDL，本次 TABLE DDL 標記 SKIPPED。未讀業務列、未執行 DDL／DML；部署版本一致性與其他行為、授權及交易契約仍待核。下方歷史缺件敘述記錄當時狀態。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[TBL_CPWIPWAFERBINDEFINE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINDEFINE_metadata.json)、[TBL_CPWIPWAFERBINSUMMARY](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json)、[TBL_PWIPWAFERBIN_EXT](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_PWIPWAFERBIN_EXT_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


狀態：公司端 Vue DEV 假資料與來源規格完成；家用端已做下列唯讀 catalog 盤點，正式 API、完整 schema 相容性及授權尚未完成。

## 來源與範圍

- FunctionKey：`RTP01`；FunctionNo：`P_WAFERMAP REPORT`；選單：RPT／芯片測試報表；Form：`frmRPTWaferMAPReport`；DLL：`RT_P_RPTWaferMAP_Report.dll`；IC/CP package。
- THEIL 主 Form 與 inline Designer 在 `D:\TP-iMes\iMES_THEIL_TP\IC_CP_PKG\MESWin_IC_CP_PKG\RPT\RT_P_RPTWaferMAP_Report\frmRPTWaferMAPReport .vb`（實際檔名在 `.vb` 前含空格）。MAP Viewer 的 `frmMAPViewer.vb` 使用獨立 `frmMAPViewer.Designer.vb`；Viewer 顯示文字，不畫 Bin 色彩圓圖。
- Service：`IC_CP_PKG.wsWIP.LoadCPWIPWaferBINSummaryRPT`、`LoadCPWIPWaferBINSummaryRPT_Ext`、`LoadWaferMapBySummary`、`LoadWaferMapBysummaryPlus`、`LoadLotBasisJoinState`；另呼叫 Customer／OP lookup、`wsSYS.LoadParameter`、`wsSYS.funLoadFileExtension`、`wsSYS.GetTemplateFile`。
- Core：`MEStc_IC_CP_PKG\tcWIP\clsLot.cs` 的 Bin Summary、Wafer Map 與擴充 Bin 查詢。Excel 樣板填寫由 `iMES_Service\iMESWaferMAPHandler\clsWaferExportHanlder.vb` 負責。

## Form／查詢行為

- Form 載入預設 `Final Result`；日期起點為當月 1 日 00:00，迄點為當日 23:59:59。CustomerNo／OPNo 透過唯讀 lookup 欄位選擇，客戶只載 IssueState=2，OP lookup 限 IssueState=2、`PropertyNo=CP_PROBE`、`DefaultValue=Y`。
- 查詢欄位：CustomerNo、OPNo、LotNoCP、MONo、ComponentNo、FromTestEndTime、ToTestEndTime。checkbox 控制是否送條件；查詢按鈕只驗 Customer／MO／Lot 的文字有至少一項，沒有確認 checkbox。DEV 要求至少一個已啟用且非空的 Customer／MO／Lot，避免無條件查詢。
- CustomerNo 精確比對，OPNo 精確比對，MONo／ComponentNo 使用包含式條件。LotNoCP 先呼叫 `wsWIP.LoadLotBasisJoinState`；有回傳時將第一筆 MO 作為查詢參數（不是只填畫面），若沒有手動輸入 ComponentNo，Form 另建立 `TBLWIPCOMPONENTSTATE` 的 LotNo 完全相等 AdditionalXml 條件。但 `wsWIP.LoadCPWIPWaferBINSummaryRPT` 沒有解析或轉交 AdditionalXml，因此這個精確條件被丟棄；Core 實際只以 ComponentState 的 LotNo 包含式找 ComponentNo。Lot State 只取第一筆 MO，且來源沒有明確排序，多 MO 情境結果可能不完整。
- Form 送 `FromEndTestTime`／`ToEndTestTime`；Core 對 EndTestTime 套起迄端點。Final 不送 CurVersion，Core 預設只查 `CurVersion=1`；History 送 `CurVersion=2`，Core 對非預設版本不加版本條件，代表所有版本。
- Core 讀 `TBL_CPWIPWAFERBINSUMMARY A` 左連 `tblWIPLotBasis B`，回傳 Bin00–Bin100、Program／版本、MO、Lot、MES Lot、Component、Wafer／Slot、數量、Yield、測試時間及設備欄位。另逐列計算同 Component／OP 的 Distinct LogGroupSerial 次數。結果依 MONo、OPNo、CustomerLotNo、WaferSlotNo、EndTestTime 遞增，UploadDate 遞減排序。
- Grid 顯示選取、MESComponentNo、ProductNo、ProgramNo／Version、DeviceNo、MONo、CustomerLotNo、WaferSlotNo、MESLotNo、OPNo、Test／Pass／Fail Qty、Yield、Start／EndTestTime、UploadDate；BIN 欄隱藏。Designer 對 DeviceNo 設定了兩次可見位置，DEV 只顯示一欄，避免重複欄位。

## View MAP 與 Excel 匯出

- View MAP 使用目前 active row 的 ItemNo 找單列，再以 WaferSerialNo、MONo、SlotNo 組 DataPK 呼叫 `LoadWaferMapBySummary`。Core 對每個 key 查 `TBL_CPWIPWAFERMAP` 並 `UNION ALL`；Form 取唯一 `MAPTextContent`、呼叫 `DeCompressSingleFileToString` 後開 `frmMAPViewer`。Viewer 把文字放在 Consolas TextBox，滑鼠滾輪只縮放字級 4–18，不轉成點位圖。
- 勾選由 Grid `Select` 欄同步進 `dtFeature`；Select All／Unselect All 也更新此清單。Export 只驗所選列：MONo 相同、OPNo 相同、CustomerLotNo 相同、WaferSlotNo 不重複。來源沒有 25 片上限，也沒有 ProgramVersion 或 Wafer 尺寸相同檢查；不能沿用 RTP02 的限制。
- Export 先呼叫 `LoadWaferMapBysummaryPlus` 組合所選 Wafer Map、MO Property／Component、Bin Define 等資料與 WIPWaferSummary。再以 FunctionNo `P_BinSummary And WaferMAP` 呼叫 `wsSYS.funLoadFileExtension` 取得 xls／xlsx 副檔名，`wsSYS.GetTemplateFile` 取得 DB 樣板，最後呼叫 `ExportBinSMY_WaferMAP_EnableExt_xls/xlsx` 填入工作簿。
- Form 載入系統參數 `P_WaferMap_ExtTestInfo`；值為 Y 時在匯出前額外呼叫 `LoadCPWIPWaferBINSummaryRPT_Ext()`。這個呼叫沒有帶 WaferSerialNo／MO／Slot；Core 方法因此執行 `SELECT * FROM tbl_PWIPWaferBin_Ext WHERE WaferSerialNo IS NOT NULL`，即讀整張擴充表。這是來源的過度查詢風險，正式 API 應限制在本次所選 Wafer keys，勿複製全表掃描。

## Service／Core 注意事項

- Service 將 WinForms XML 參數解析後呼叫 `clsLot`，回傳 DataSet XML；Map／匯出使用 WaferSerialNo + MONo + SlotNo 三欄，而不是只靠 WaferSerialNo。
- Summary SQL 選取固定 Bin00–Bin100，查詢後每筆資料再額外查一次 Distinct LogGroupSerial，屬 N+1 查詢。Core 多處以字串串接組查詢，包含 Lot AdditionalXml、Map UNION 與擴充 Bin 查詢；正式端應改成參數化 SQL，並限制查詢範圍／分頁。
- Customer Lot 自動帶入 MO 的程式取 `LoadLotBasisJoinState` 第一筆；當一個 Lot 對多筆 MO 時，使用者明確輸入的 MO／Component 應優先，正式端需定義多筆關聯的確切行為。

## Vue DEV

- Route：`/YMES/RPT/WaferMapReport`；fallback menu：RPT／芯片測試報表。
- 固定合成 Customer／OP／MO／Lot／Component／Wafer／BIN 資料，模擬 checkbox 查詢、Final／History、日期、Grid 勾選與 active row、全選／全不選、單列 MAP 文字檢視與 4–18 字級滾輪縮放、多選匯出守門。
- `P_WaferMap_ExtTestInfo` 用 DEV checkbox 模擬是否在匯出包含 BIN101+；使用固定 ASCII MAPText 模擬解壓結果。匯出下載為 CSV，不是 Excel 範本，`xlsx`／`xls` 選項僅顯示將使用的來源格式；DEV 不呼叫 Service／API／資料庫、不讀取或寫入範本。

## 家用端 API／schema handoff

- 建議 Function ACL 保護的唯讀 `GET /api/rpt/wafer-map-report`，輸入 CustomerNo、OPNo、MONo、LotNo、ComponentNo、Final／History 及 EndTestTime 起迄；至少要求 CustomerNo／MONo／LotNo 其中一個。固定回傳 summary 欄位與 `bins` map，穩定排序與分頁；將 ComponentState 的 lot 關聯和第一筆 MO 問題定義成明確契約。
- 以選取 WaferSerialNo + MONo + SlotNo 取得 MAPTextContent 或已授權的 MAP payload；若 Web 要保留目前 text Viewer，須定義壓縮 payload 的傳輸／解壓責任，並限制內容長度。匯出 API 僅收允許的複合 key 清單，server 重查且套用單 MO／OP／CustomerLot、Slot 唯一條件；不要接受 browser SQL／AdditionalXml。
- 模板資料來源是 `wsSYS.GetTemplateFile`／`funLoadFileExtension`；確認家用端是否有相同樣板及授權路徑，再決定 API stream 或由 Web 重建 XLSX。DEV CSV／合成 MAP 不是正式輸出契約。
- 相關來源表包括 `TBL_CPWIPWAFERBINSUMMARY`、`tblWIPLotBasis`、`tblWIPComponentState`、`TBL_CPWIPWAFERMAP`、`TBL_CPWIPWAFERBINDEFINE`、`tbl_PWIPWaferBin_Ext`、System Parameter 與 Customer／OP lookup；匯出還依 MO／Component／Bin Define 與範本資料。此為唯讀報表，不要求新增業務表。
- repo 沒有上述所有表的完整同版 Oracle DDL／metadata。桌機受保護 Oracle attachment/profile 不存在，本輪未連 MESTEST，沒有推測 CREATE-only。家用端先唯讀核對 YMES live catalog／既有 migrations；Oracle DDL 補件到位後再做逐欄比對。不得把 Core `SELECT *` 當作建表欄位定義。

## 未驗證

- 公司交付當時未連 MESTEST 或 YMES PostgreSQL，亦未實作／驗收正式 API、schema 或 migration；後續家用端的 DEV 驗證與唯讀 catalog 結果見下。
- 公司交付當時未執行 build／test/browser；家用端後續 DEV 驗證按版本記錄如下，不代表正式驗收。

## 2026-12-03 家用端 DEV 狀態修正

- 查詢條件、啟用狀態或 Final／History 變更時同步清除結果、勾選、作用列與 MAP；切換作用列清除原 MAP，需重新 View。每次查詢先清舊結果，啟用時間空值／無效或起迄反序時提示且不保留可匯出的舊選取。
- App 傳登入者編號，DEV 需非空身分並隨身分變更重新建立；切離 DEV 僅顯示正式 API 未完成。維持 RTP01 原有同 MO／OP／CustomerLot 及 Slot 唯一匯出限制，擴充 Bin toggle 只控制合成匯出欄位。
- 局部 vue-tsc 通過；合成測試站固定 wrapper SHA `fd5dc5b8ce174552b8d550f950a42086ac756f0735687d831a816c52c4d4bf24`、DEV SHA `1f300ff67c46a17deb3b048d91515bfc36e52b128c5099e90e139813da486c84`，禁止頁面 API 連線。瀏覽器操作見下；未驗正式 DB、ACL 與 Excel 契約。
- 時間精度待核：DEV 的 datetime-local 迄值採所選分鐘的 :00，來源預設為當日 23:59:59；來源是否把任意分鐘迄點擴為整分鐘未證實，現有 fixture 無秒，正式契約與含秒邊界待驗。
- app-browser 於固定 SHA 合成站驗證：ACME 查兩筆、勾第一列 View MAP 顯示 WF-AC-0811-01；切第二列清舊文字，再 View 顯示 WF-AC-0811-02；History 清結果／勾選並停用 Export；啟用反序日期及清空起點各有錯誤提示；重查後切 QA-B 重置，關 DEV 顯示正式 API 未完成。未實際下載匯出檔。獨立靜態複審未見範圍內阻擋；Lot 推定第一筆 MO 僅合成近似，正式順序與關聯待核。

## 2026-12-03 家用唯讀 catalog 與來源缺口

- 家用端透過既有 PPK／SSH 管道對 PostgreSQL `ymes`／5432、system identifier `7483802566828922547` 做 READ ONLY catalog 查詢；不讀業務列、不修改資料庫或權限。`tbl_PWIPWaferBin_Ext` 在全 schema 大小寫／去底線等價的 `pg_class` 各類 relation 與 `pg_type` 中均未見。沿用先前 RTP02／RTP03 盤點，`TBL_CPWIPWAFERBINSUMMARY`、`TBL_CPWIPWAFERMAP`、`TBL_CPWIPWAFERBINDEFINE` 的等價 relation／type 均缺；repo reference／migrations 尚未找到這四表可信 DDL，不得猜建。
- 本輪新核 `YMES.tblwiplotstate` 為 postgres 擁有的普通表、app 有表級 SELECT、PK 為 `(lotno, opno, status)`；`YMES.tblentcustomerbasis` 也是 postgres 擁有的普通表、app 有表級 SELECT、PK 為 `(customerno)`。本輪對這兩表未查欄數、其他 index、trigger 或欄級 ACL，亦未逐欄核對來源。
- 沿用 RTP03 既有只讀結果：LotBasis、ComponentState、SYSParameter、CustomerBasis、OPBasis 與 OPProperty 已存在且 app 有表級 SELECT；該結果不等於已逐欄對照或驗證實際報表權限。具體既有 PK／index／非系統 trigger 範圍見 [RTP03 模組](晶圓缺陷報表_RTP03.md)。
- 探索性候選 `YMES.tblwipcont_component` 存在、owner postgres、app 無表級 SELECT、無 PK；本輪未核其欄級 ACL、其他 index 或 trigger，亦未證實 RTP01 實際 join 此表。先前 RTP02 盤點的 `tbloemoproperty` 與 `tblwipcomponentbasis` 存在但 app 無表級 SELECT、欄級 ACL 未核；MOProperty／ComponentBasis 是否為 RTP01 實際匯出 join 仍待來源確認。不可因候選表存在而推定來源或自行擴權。
- 公司補件沿用 [RTP02](晶圓視覺化報表_RTP02.md)／[RTP03](晶圓缺陷報表_RTP03.md) 對 Summary、Map、BinDefine、SystemBin、WaferParameter、Ext 的既有待辦，不重索已交文件。模板只確知 FunctionNo `P_BinSummary And WaferMAP` 經 `wsSYS.GetTemplateFile`／`funLoadFileExtension` 取得；實體儲存表、模板內容／副檔名與授權路徑尚未證實，不猜表。MAP 壓縮內容與長度、三欄 wafer key 唯一性與資料範圍、多 MO 順序、Ext 限所選 keys、含秒邊界及真 XLS／XLSX 版面均待核；正式 API 和 Excel 匯出未完成。

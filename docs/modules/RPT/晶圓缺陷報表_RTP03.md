# RTP03 晶圓缺陷報表

## 2026-12-04 共用表結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBL_CPSYSBIN](../../../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPSYSBIN_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集字典；各表可見一個 index、無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核。舊缺件敘述反映當時狀態；不據快照猜建或直接執行正式 schema。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[TBL_CPWIPWAFERBINDEFINE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINDEFINE_metadata.json)、[TBL_CPWIPWAFERBINSUMMARY](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json)、[TBL_PWIPWAFERBIN_EXT](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_PWIPWAFERBIN_EXT_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


## 家用端唯讀 catalog 與 DEV 修正候選（2026-12-03）

- 家用 PPK／SSH 對 PostgreSQL `ymes`／5432／system ID `7483802566828922547` 使用 `BEGIN READ ONLY` 及身分／data directory guard，只讀 catalog，未讀業務列或改遠端。十個名稱在全 schema 的 relation（r/p/v/m/f，忽略大小寫和底線）比對中，`tbl_CPWIPWAFERBINSUMMARY`、`tbl_CPSYSBin`、`tbl_PWIPWaferBin_Ext`、`tbl_CPWIPWaferBinDefine` 未見；本次未查 `pg_type`，不能推定 type 也不存在。
- `YMES` 的 LotBasis、ComponentState、SYSParameter、CustomerBasis、OPBasis、OPProperty 均為普通表、owner postgres、`ymes_app` 有表級 SELECT；各表 PK 分別為 BaseLotNo、(LotNo, ComponentNo)、ParameterNo、CustomerNo、OPNo、(OPNo, PropertyNo)。LotBasis 另有 MONo index，ComponentState 另有 S_GLotID／S_CassetteNo indexes，其他四表僅 PK index，六表無非系統 trigger。只核關鍵欄存在，尚未完成 Oracle 逐欄對照；SYSParameter 未見同名欄位不代表未有相應參數列，此次未讀業務資料。
- DEV 候選於查詢條件／Final-History 變更時清結果、選取與圖表；改選列時清舊圖，匯出前檢查圖表與選列一致。App 傳入目前身分，DEV 預覽僅在非空身分且開發區可用，身分變化重新建立預覽；lookup 開啟時背景 inert。wrapper／DEV 局部 `vue-tsc --noEmit` 通過，不等於 App 或完整 web 型檢。
- 以隔離 5324 app-browser 和合成資料驗 wrapper SHA `578fa6e579dd8d0d2ee0290967a1554893d88bf5d90ab07cb4a41b596be20f6e`、DEV SHA `17ca4bb3caee2e90e7375a9005519fb5b82716b9220464bd98be3d6bfd7b7a51`：ACME 查詢兩筆，第一列 View Chart 顯示 `WF-AC-0811-01`；改選第二列後舊圖消失、CSV 停用／SVG 消失，再 View Chart 顯示 `WF-AC-0811-02`；切 History 清結果並停匯出；重查後切 QA-B 清條件及結果，關 DEV 顯示正式 API 未完成。Customer lookup 曾開啟及選擇。未實際下載或核檔名／內容，亦未驗 OP lookup inert；測試不代表正式 API／資料授權驗收。host 已停止、5324 無 listener。

狀態：公司端 Vue DEV 假資料完成；正式唯讀 API 與家用端 schema 核對未完成。

## 來源與範圍

- FunctionKey：`RTP03`；FunctionNo：`P_WAFER DEFECT CHART`；Form：`frmRPTWaferDefectChart`；執行檔：`RT_P_RPTWaferDefectChart.dll`；IC/CP package。
- THEIL Form 與 inline Designer：`D:\TP-iMes\iMES_THEIL_TP\IC_CP_PKG\MESWin_IC_CP_PKG\RPT\RT_P_RPTWaferDefectChart\frmRPTWaferDefectChart.vb`。此 Form 的 `InitializeComponent` 與控制項配置在同一個 VB 檔，未找到獨立 Designer 檔。
- Service：`IC_CP_PKG.wsWIP.LoadProbingLog_Ext`、`LoadCPWIPWaferBinDefine`；客戶與 OP lookup 分別呼叫 `wsENT.LoadCustomerBasis`、`wsOP.LoadOPBasis`。
- Core：`IC_CP_PKG\MEStc_IC_CP_PKG\tcWIP\clsLot.cs` 的 `LoadProbingLog_Ext`、`LoadCPWIPWaferBinDefine`。WinForms 傳 XML，Service 解析後交給 Core，回傳 DataSet XML。

## Form 與互動

- Form 載入時將 EndTestTime 起日設為當月 1 日 00:00，迄日設為當日 23:59:59；`Final Result` 預設選取。查詢欄位為 CustomerNo、MONo、MESLotNo、OPNo 多選、ComponentNo、EndTestTime 起迄日。
- CustomerNo、MONo、MESLotNo 至少須勾選一項，已勾選欄位不可空白；已勾選 OPNo／ComponentNo 也不可空白。日期透過各自的 checkbox 啟用。
- 客戶查詢只列 IssueState=2 的 CustomerBasis。OP lookup 只列 IssueState=2 且 `tblOPProperty.PropertyNo=CP_PROBE`、`DefaultValue=Y` 的 OP，支援多選並以逗號傳入。
- `Final Result` 只送 `CurVersion=1`；`History` 不送 CurVersion，代表查所有版本，不等同 `CurVersion=0`。查詢後 grid 依 MONo、OPNo、CustomerLotNo、SlotNo、EndTestTime、CreateDate 遞增排序。
- 查詢回傳後，Form 另補 `UploadTime=CreateDate`、`P_LASERMARK=LASERMARK`、`P_JUDGERESULT=JudgeResult`、`P_WaferID=SlotNo`。Grid 顯示元件、雷射刻號、產品、工單、客戶批號、Wafer ID、Program／版本、MES Lot、OP、CurVersion、測試／良品／不良數與動態 BIN 欄。
- 選取結果列後按 `ViewChart`，以該列的 WaferSerialNo 載入 `BinResult=1` 的 Bin 定義，將 grid 對應 BIN 欄的數量寫成 `FailQty`，按 FailQty 遞減繪製長條與累積曲線。標題帶 CustomerLotNo、OPNo、EndTestTime。
- `Export` 以 NPOI 輸出顯示中的 grid 與圖表到 xls／xlsx；`SaveGraph` 輸出圖表 JPG／BMP／GIF。DEV 以 CSV（結果與已載入圖表摘要）及 SVG（圖表）替代，不寫資料、不呼叫 API。

## Service／Core 查證

- `LoadProbingLog_Ext` 接收 LotNo、OPNo、CustomerNo、ComponentNo、MONo、CurVersion、起迄時間及 Additional XML；Form 本頁未傳 Additional XML。
- Core 從 `tbl_CPWIPWAFERBINSUMMARY A` 左連 `tblWIPLotBasis B`。CustomerNo 透過 LotBasis 的 BaseLotNo 篩選；LotNo 透過 `tblWIPComponentState.LotNo` 找 ComponentNo；MONo、ComponentNo 使用包含式比對；OPNo 拆成逗號後使用 IN；EndTestTime 使用含端點的起迄範圍，只有日期的迄日補到 23:59:59。
- Core 讀 `tblSYSParameter.P_WAFERMAP_EXTTESTINFO`。值為 Y 時另查 `tbl_PWIPWaferBin_Ext`，依 MultiplicativeNumber 展開 BIN101+ 欄；否則使用 summary 內的 BIN 欄。另讀 `tbl_CPSYSBin`，移除跨查詢結果總和為 0 的 Bin 欄。
- `LoadCPWIPWaferBinDefine` 從 `tbl_CPWIPWaferBinDefine` 依 WaferSerialNo 與 BinResult 篩定義；Form 只要求 Fail（1），再由目前選取列的 BIN 數量填入 FailQty。
- Core 目前以字串串接 SQL。ComponentNo 條件使用 `strCondition += strCondition + ...`，在已有其他條件時會重複前置條件；家用端應改成參數化查詢並保留相同結果語意。

## Vue DEV

- 路由：`/YMES/RPT/WaferDefectChart`；fallback menu 分類為 RPT／芯片測試報表。
- DEV 以固定合成 Customer、MO、Lot、Component、OP、Wafer、BIN 記錄模擬條件驗證、客戶單選／OP 多選 lookup、Final／History、日期範圍、結果列選取、`View Chart`、Pareto／累積百分比圖、CSV 與 SVG 匯出。
- Chart 只在按 `View Chart` 後載入；CSV／SVG 僅供本機 DEV 預覽，不是正式 Excel 契約。未實作資料庫、API、PostgreSQL schema 或 migration。

## 家用端 API／schema handoff

- 建議提供登入授權保護的唯讀 `GET /api/rpt/wafer-defect-chart`，篩選條件含 CustomerNo、MONo、LotNo、OPNo 多值、ComponentNo、Final／History 及 EndTestTime 起迄；至少要求 CustomerNo、MONo、LotNo 其中一項。以穩定 JSON row 與 `binCounts` map 回傳動態 BIN 值，不接受 client 傳 SQL 或 Additional XML。
- 可將 Fail Bin 定義併入 query response，或提供唯讀 `GET /api/rpt/wafer-defect-chart/{waferSerialNo}/fail-bins`。正式實作須確認 WaferSerialNo 是否足夠唯一識別；舊 Form 的 bin definition 查詢只傳 WaferSerialNo，但 summary row 同時有 MONo、SlotNo。
- 重用來源既有表：`tbl_CPWIPWAFERBINSUMMARY`、`tblWIPLotBasis`、`tblWIPComponentState`、`tbl_CPSYSBin`、`tblSYSParameter`、條件式 `tbl_PWIPWaferBin_Ext`、`tbl_CPWIPWaferBinDefine`，以及 Customer／OP lookup。這是唯讀報表，不要求新增資料表；不得為了報表複製 Lot、Component、Customer 或 Bin 主檔。
- repo 未找到 `tbl_CPWIPWAFERBINSUMMARY`、`tbl_CPSYSBin`、`tbl_PWIPWaferBin_Ext`、`tbl_CPWIPWaferBinDefine` 的可信同版 Oracle DDL／metadata。WPP04 [晶圓針測紀錄查詢規格](../WIP/晶圓針測紀錄查詢.md) 已交代前三者的缺件。桌機指定 Oracle attachment `C:\Users\11019\.codex\attachments\14ce649b-edc6-4e1a-bfab-e971ae8a0cca\pasted-text.txt` 不存在，未查 MESTEST；不推測欄位型別、constraint、index 或 CREATE-only SQL。家用端先比對 live schema／既有 migrations；如確有缺表，先取得可信來源 DDL／metadata 再決定 migration。
- 正式 query 需參數化所有條件、限制日期跨度與回傳筆數、穩定排序／分頁，將使用者權限套用於 Customer／Lot 範圍；確認 `P_WAFERMAP_EXTTESTINFO` 開關、擴充 BIN 欄映射及 Bin 定義版本。不得把公司端合成資料或 SVG／CSV 輸出當正式資料契約。

## 尚未驗證

- 桌機無受保護 Oracle profile，本輪未連 MESTEST；沒有新增或推測 DDL。
- 未執行 build／test/browser；完成靜態檢閱與 diff check 後提交。家用端尚未實作 API/schema，也未用 PostgreSQL 驗證來源表。

# PM_ACC 保養計畫資料（PM_ACCPLAN）

## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[XX_TBLPMACCMAINTENANCEPLAN](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


家用端接續：當日既有 PPK／SSH 唯讀全 schema catalog 紀錄顯示 `XX_TBLPMACCMAINTENANCEPLAN` 當時不存在；repo 未找到可信原廠 DDL／migration，來源缺件已在 PM_ACCSOP／PM_ACCPLANSET 公司待辦。本次未重新查遠端或讀業務資料，建表前須重新核目前狀態。

DEV 候選針對活動計畫序號空白或重複拒絕載入／調整，避免選取一筆卻修改另一筆；[七項合成 setup 測試](../../../tests/isolated/pm-accplan-memory/README.md)、局部型檢及獨立靜態複審通過。2026-12-04 app-browser 於隔離合成站確認指定序號日期調整、重複序號時拒絕載入且畫面標示未覆蓋原值、切換另一測試身份載入其獨立資料。任一 SOP 的合成活動計畫序號有歧義時會拒絕整份 fixture；不推定正式資料庫主鍵，亦非跨頁原子鎖。完整 App、真登入／API／DB 未驗。

## 交付狀態

- 清冊列 `PM_ACCPLAN`，FunctionKey `PM403`（與設備故障原因對應重複）；此 Form 由 PM_ACC SOP 的「Plan Data」按鈕以 ObjectFileHandler 開啟，傳入所選 `PMEQPSOPNo`／`EquipmentType`，不是 PM403 設備故障原因映射。
- 公司端已完成 Plan Data Grid 與計畫日期調整的 DEV 假資料互動；整合在 [`PmAccSopDevPreview.vue`](../../../web/src/components/PmAccSopDevPreview.vue)，不另建立 MenuItem 或重複一個獨立路由。
- 此頁只查詢活動計畫；Plan Log 歷史不由此 Form 載入或顯示。調整只改 DEV fixture，沒有呼叫 Service／API。

## WinForms／Service／Core 來源

- Form／inline Designer：`D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_ACCMaintenancePlan_THEIL_BU1\frmACCMaintenancePlan.vb`。專案 `.vbproj` 只編入此 Form，Designer 直接寫在同一檔。
- Parent launcher：`Customer\Production\MESWin\PM\PM_ACCTypeSOPBasis_THEIL_BU1\frmEQPTypeSOPBasis.vb`。Plan Data 以 `ObjectFileHandler.Execute("PM_ACCMaintenancePlan", Parameters)` 開啟，參數為目前 `PMEQPSOPNo` 與 `EquipmentType`。
- THEIL Service：`Customer\Production\wsTHEIL\wsPM\wsPM.cs` 的 `LoadACCMaintenancePlan`。Plan Form 實際送 `pmeqpsopno`；Service 也解析 ACCNo、PMSerialNo、FrequencyNo、PMSOPNo、日期、SerialNo 與 AdditionalXml 等可選條件，再呼叫 Core。
- THEIL Core：`Customer\Production\MEStc_THEIL\tcPM\clsPMBasis.cs` 的 `LoadACCMaintenancePlan`。基底 SQL 為 `SELECT * FROM XX_TBLPMACCMAINTENANCEPLAN WHERE SERIALNO IS NOT NULL`，再依非預設參數加條件；Form 未傳 AdditionalXml。舊 SQL 以字串組合，沒有明確資料列上限或 SQL `ORDER BY`。

## Form 行為

- 開啟時以父視窗傳入的 `PMEQPSOPNo` 查詢，結果綁至單一 Grid。`DataView.Sort` 為 `PMACCSOPNo, ACCNo, PMSerialNo`。
- Core 回傳欄位包含 `PMACCSOPNo`、`ACCNo`、`PMSerialNo`、`FrequencyNo`、`PMSOPNo`、`PMEstDateTime`、`Creator`、`CreateDate`、`Reviser`、`ReviseDate`、`SerialNo`。
- 可見操作為 Adjust 與 Close。Adjust 需要作用列，將該列作為 `EditDataRow` 傳入 `ObjectFileHandler.Execute("PM_ACCMaintenancePlanAdjust", ..., pFormName:="frmACCMaintenancePlanAdjust")`；返回後重新查詢並以 `ACCNo`／`PMACCSOPNo`／`PMSerialNo` 回選原列。
- Add／Edit 按鈕在 Designer 設為 `Visible = False`，其處理流程被註解；刪除程式也整段註解且沒有可見按鈕。此頁不載入 Plan Log。
- Adjustment ObjectFile 實際載入哪個 DLL／Service 版本需按部署設定確認；相鄰的 PM_ACCPLANADJ 規格已記載同名調整 Form 的通用／THEIL 呼叫差異。DEV 只模擬日期更新，未推定正式 route 或交易結果。

## Vue DEV

- 從 PM_ACCSOP 選一筆 SOP，點 Plan Data；Grid 顯示活動計畫的來源欄位並按 SOP／ACC／PMSerialNo 排列。選取一筆可開日期調整對話框，確認後只更新目前使用者的隔離假資料及 Reviser／ReviseDate。
- 不在 Plan Data 視窗顯示 Plan Log，也不把 PM_ACCPLANSET 混進此視窗；Set 仍是 PM_ACCSOP 主視窗上的獨立功能。
- DEV 資料沿用 PM_ACCSOP 的 `ymes.dev.pm.acc-sop-basis.v1` 使用者隔離 fixture；舊 fixture 欄位缺值時由父 SOP 顯示 Frequency／SOP，未對既有 localStorage 作破壞性轉換。

## 資料物件與家用端 handoff

- 直接活動表：`XX_TBLPMACCMAINTENANCEPLAN`。
- Parent SOP、Plan Set 與 PM_ACC 計畫 Log 的相關表 DDL／metadata 已列在 PM_ACCSOP／PM_ACCPLANSET 待辦；本桌機受保護 Oracle profile 不存在，未查 MESTEST，也未猜欄型或產生 CREATE-only SQL。
- 家用端為活動計畫提供經授權、參數化、限量唯讀查詢；至少以已授權的 SOP key 限定範圍，回傳上述欄位並採穩定排序／分頁。不要接受瀏覽器送來的 AdditionalXml 或任意 SQL。
- 若從此頁調整日期，先核部署 ObjectFile 的實際 DLL／Service／Core 路由，再沿 PM_ACCPLANADJ 規格核交易、DataStamp／affected rows、日期範圍及取消／歷史行為；不得把 DEV 日期更新視為正式 API 契約。

## 後續

PM_ACCPLAN 的公司端 DEV 與 handoff 已完成。依清冊接續其他尚缺 DEV／規格的功能；公司端仍不連 PostgreSQL、不實作正式 API／schema／migration、不部署。

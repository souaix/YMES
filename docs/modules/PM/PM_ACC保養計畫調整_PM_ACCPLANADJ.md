# PM_ACC 保養計畫調整（PM_ACCPLANADJ）

## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLPMEQPMAINTENANCEPLAN](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPMAINTENANCEPLAN_metadata.json)、[TBLPMEQPMAINTENANCEPLANLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPMAINTENANCEPLANLOG_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[XX_TBLPMACCMAINTENANCEPLAN](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json)、[XX_TBLPMACCMAINTENANCEPLANLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLANLOG_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


## 範圍與來源

- 清冊：PM_ACCPLANADJ／Form frmACCMaintenancePlanAdjust／PM_ACCMaintenancePlanAdjust_THEIL_BU1.dll；FunctionKey 未設定。
- THEIL Form 與 inline Designer：D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_ACCMaintenancePlanAdjust_THEIL_BU1\frmACCMaintenancePlanAdjust.vb、frmACCMaintenancePlanAdjustDef.vb。
- Form 的實際 Service 呼叫為一般 wsPM.LoadEQPMaintenancePlan、wsPM.EditEQPMaintenancePlan、wsPM.MoveEQPMaintenancePlanToLog。對應標準 Service：D:\TP-iMes\iMES_THEIL_TP\STD\MESws_STD\wsSTD\wsPM\wsPM.cs；標準 Core：D:\TP-iMes\iMES_THEIL_TP\STD\MESkc\kcPM\clsPMBasis.cs。
- Customer THEIL 另有 ACC 專用 Service LoadACCMaintenancePlan、EditACCMaintenancePlan、MoveACCMaintenancePlanToLog，在 Customer\Production\wsTHEIL\wsPM\wsPM.cs 轉呼叫 Customer\Production\MEStc_THEIL\tcPM\clsPMBasis.cs。這些 API 使用 XX_tblPMACCMaintenancePlan／XX_tblPMACCMaintenancePlanLog，但本畫面原始碼沒有呼叫它們。

## 必須先釐清的服務路徑差異

選單功能名是 PM_ACCPLANADJ 且執行檔名稱含 THEIL；但 Form／Def 以未限定 THEIL 的 wsPM.*EQPMaintenancePlan* 名稱呼叫一般設備計畫功能。可讀的標準 Service 將呼叫轉給標準 Core，更新 tblPMEQPMaintenancePlan／tblPMEQPMaintenancePlanLog。另一方面，Customer THEIL 確實有 ACC 專用 API／Core，使用 XX_tblPMACC... 表。從目前原始碼無法證明正式環境的 InvokeSrv alias 或部署組態是否重新導向；因此本次 DEV 根據 Form 寫出的實際方法名模擬一般設備計畫資料路徑，並在 UI 標出差異。家用端在設計正式 API／schema 前，先核實執行期 wsPM 解析到的 assembly、正式 DLL／版本及本功能究竟要維護設備計畫還是配件計畫。

## WinForms 行為

1. Form 載入年度定義、ChamberManage 系統參數、設備清單及 IssueState=2 的保養頻率，再繪製動態月曆。ChamberManage 不等於 1 時，設備 Service 查詢固定加 ChamberFlag=0。
2. 年度輸入可為西元或民國年（少於四位數時加 1911），月份必須 1–12，設備不可空白。Show 透過一般 wsPM.LoadEQPMaintenancePlan(EquipmentNo) 載入該設備所有活動計畫，前端再依顯示月份分組；月曆以 PMSerialNo 排序，排程日以橘色顯示，日期按鈕呈現頻率名稱／Priority，tooltip 顯示 FrequencyNo。
3. 點擊日曆按鈕記錄日期；同秒再次點同一日視為雙擊。雙擊日期後取該日所有 plan，若沒有計畫或第一筆 FrequencyNo 找不到頻率資料就停止；否則開啟 frmACCMaintenancePlanAdjustDef，下拉列出該日各 FrequencyNo，並帶入設備、日期、SOP No、PM Serial No。
4. Adjust 以所選 FrequencyNo 從當日 dtSelPlan 找第一筆對應資料，取其 SerialNo，呼叫一般 wsPM.EditEQPMaintenancePlan 傳 SerialNo、新日期及 Reviser。標準 Core 更新 tblPMEQPMaintenancePlan.PMEstDateTime、Reviser、ReviseDate；沒有 row-count 條件。成功後重新載入該設備計畫。
5. Delete 實際代表取消計畫：呼叫一般 wsPM.MoveEQPMaintenancePlanToLog，傳 SerialNo、ExecuteState=0、登入者 Creator。來源有選取頻率下拉，但傳入 SerialNo 寫成 drPlan(0).SerialNo，因此會取消當日 DataRow 陣列第一筆，不一定是所選頻率；原視窗沒有再確認對話框。此處作為來源行為記錄及 DEV 缺陷示例。
6. 年度與設備的搜尋按鈕透過 frmCOMSearch 選 YearNo／EquipmentNo；年份範圍顯示來自 tblSYSYearDefinitionBasis。設備文字變更會先以 N/A 呼叫 plan 查詢，清空月曆內容，再等待重新 Show。

## Service／Core 行為

### Form 目前呼叫的一般設備計畫路徑

- 標準 LoadEQPMaintenancePlan 只載入 tblPMEQPMaintenancePlan 中 PMSerialNo IS NOT NULL 的列；可依 EquipmentNo、SOP、Frequency、日期、SerialNo 過濾。本畫面只傳 EquipmentNo。
- 標準 EditEQPMaintenancePlan 由 Service 解析 SerialNo、日期與 Reviser，呼叫標準 Core EditEQPMaintenancePlan 並記 EventLog。Core 以 SerialNo 更新 tblPMEQPMaintenancePlan；日期為日期精度，寫 Reviser／ReviseDate，未附額外條件或明確影響列數檢查。
- 標準 MoveEQPMaintenancePlanToLog 解析 SerialNo、ExecuteState、Creator，呼叫標準 Core 並記 EventLog。Core 依序組 Plan Log insert（原計畫及 audit 欄位、ExecuteState=0、LogCreator／LogCreateDate）、刪除活動列、刪除同 SerialNo 全部 Log，三條命令的預期影響列數都是 1。Repo 的 `STD/MESkc/shared file/modKC.vb` 只保留註解版 ExecuteSQLNoneQuery_ChkRowCount；該舊範例以 1..Count 順序在單一交易逐條執行、筆數不符時 rollback。若部署 helper 與舊範例相同，沒有舊 Log 時最後的 DELETE 會刪掉剛新增的 Log，取消成功但不留歷史；已有同 SerialNo Log 時，最後 DELETE 會影響至少 2 列、超過預期 1，批次 rollback。此 checkout 沒有可核對的 active helper 實作／生產 DLL，因此上述是依舊範例推演的風險，不是已證實的 runtime 結果；家用端須比對部署版本。

### 未被此 Form 呼叫的 THEIL ACC 專用路徑

- LoadACCMaintenancePlan 讀取 XX_TBLPMACCMAINTENANCEPLAN，條件欄位包括 ACCNo、PMACCSOPNo、PMSerialNo、FrequencyNo、PMSOPNo、PMEstDateTime、SerialNo。
- EditACCMaintenancePlan 在 XX_tblPMACCMaintenancePlan 按 SerialNo 更新 PMEstDateTime、Reviser、ReviseDate。
- MoveACCMaintenancePlanToLog 複製該 ACC 活動列至 XX_tblPMACCMaintenancePlanLog，寫 ExecuteState／LogCreator／LogCreateDate，再刪除同 SerialNo 活動列及既有 Log。其 Core 亦使用 row-count helper。
- 因 Form 不呼叫以上方法，不把它們當作已證實的 PM_ACCPLANADJ runtime 行為。兩套路徑及表名差異要先由部署設定／產品需求裁定。

## Vue DEV 預覽

- 路徑 /YMES/PM/AccMaintenancePlanAdjust，Fallback 選單明示 DEV 預覽。只用 localStorage 假資料，不呼叫標準或 THEIL Service、不連資料庫。
- 提供設備／年度／月份選擇、年度區間查找、月曆、排程頻率與 Priority、日計畫清單及雙擊日期編輯預估日期。取消流程顯示來源批次順序風險；假資料依註解版舊 helper 順序模擬無舊 Log 時不保留新 Log，有同序號 Log 時整批回滾。畫面開頭明示 Form／Service／Core 的標準與 THEIL ACC 路徑不一致，以及部署 helper 尚未核實。
- 家用 DEV 的取消會先確認目前選取的 SerialNo；來源 Form 仍會作用於當日第一筆而非所選頻率，這項來源缺陷保留於文件但不在 DEV 照搬。確認視窗及選取目標防護均是 DEV 修正，不是原 WinForms 行為；同序號 Log 的操作仍僅模擬可讀的舊 helper 範例。
- Fixture 模擬 Form 實際呼叫的一般設備 plan 欄位；未假稱這就是正式 PM_ACC runtime 的資料來源。頁面不提供新增排程、SOP 編輯、計畫產生或真實取消功能。

## 家用端 DEV 防護（2026-12-03）

- DEV build、開發區與非空使用者均須成立；假資料依使用者分區，切換身分／環境會清草稿及關閉視窗。日期調整與取消以所選 SerialNo、資料快照及完整 fixture 唯一性檢查保護；存檔失敗不關閉編輯窗。輸入條件變更後需重新 Show；重設假資料先確認。跨頁 localStorage 比對並非原子鎖，正式授權、API 與資料庫交易仍待核實。
- 元件候選 SHA `6ed4210a0fe71e3c4b3ae0b694d50679dbd7224dccfc3b4bc58b54f814de80d1` 單元件 vue-tsc 通過；5319 隔離 app-browser 使用合成資料，Show 顯示 4 筆，選 PM-260002 後取消確認明示該序號，返回保留選取，再確認僅取消 002、001 保留且剩 3 筆。改月份後舊月曆停用；開 001 調整時切 qa-b 關窗並清結果，DEV 關僅顯示預覽限制。這些測試未驗正式 API／DB 或來源 helper 的 runtime 行為。

- 其後獨立複審發現語法合法但含空值或錯誤欄位的 localStorage 可能載入失敗；新版 SHA `5eff7a9c7d733d976985127227584ce6b782935ee8bb2d59b14908314a023ec6` 逐列驗證合成 Plan／PlanLog，損壞內容顯示錯誤、保持原值且拒絕保存／重設。單元件 vue-tsc、獨立靜態複審通過；5319 app-browser 對專用 qa-corrupt 注入 `plans:[null]`，畫面未崩潰、顯示無法讀取，重設確認遭拒；切回 qa-a 能 Show 其 3 筆，重新切 qa-corrupt 仍顯示原始內容未覆蓋。這只驗證損壞資料及切換，前段取消等操作屬前版測試，不能視為新版全數重驗。

## 家用端 API／資料庫 handoff

正式 API 的實體範圍暫不能定案。先確認：

1. 生產執行時 InvokeSrv("wsPM.*") 對應的 Service assembly／部署版本，以及本功能的正式 Form 是否與桌面來源一致。
2. PM_ACCPLANADJ 是要調整 Equipment PM（tblPMEQPMaintenancePlan）還是 Accessory PM（XX_tblPMACCMaintenancePlan）。若產品目標為 Accessory PM，Form 目前呼叫的一般方法需先更正或在伺服器明確路由至 THEIL ACC API；不可依名稱推測。
3. 比對正式部署的 `ExecuteSQLNoneQuery_ChkRowCount` 與 Core 版本，確認 insert→delete active→delete all log 的實際交易結果、row-count、rollback、重試及事件記錄語意。依 repo 中僅存的註解舊 helper 範例推演，該順序會刪掉剛插入的 Log，或在既有同序號 Log 時因影響列數大於 1 而 rollback。裁定新 API 的正確取消／保留歷史契約；不要照搬可疑刪除順序。來源取消按鈕誤取當日第一筆 SerialNo，API 必須由伺服器驗證明確選取的 SerialNo，避免照搬此缺陷。

若確認一般設備路徑，可由家用端比對 tblPMEQPMaintenancePlan／tblPMEQPMaintenancePlanLog 的 live schema／migration，設計受登入授權的 Equipment Plan 查詢、日期調整及 ExecuteState=0 取消 API；若確認 ACC 路徑，應使用 ACCNo／PMACCSOPNo 與 XX_tblPMACCMaintenancePlan／XX_tblPMACCMaintenancePlanLog 規劃 DTO／API。兩種情境都應參數化、在交易內完成產品裁定後的歸檔＋刪除、重驗 SerialNo／目前資料並回報 row-count 衝突；不得照搬來源中會再次清除同序號 Log 的批次順序。

repo 未找到上述設備／配件計畫直接表可用的可信 Oracle DDL／metadata 或 CREATE-only reference；本輪無受保護桌機 Oracle profile，未連 MESTEST、未猜 CREATE。現有 PM 規格只記表名與程式查詢欄位，不能作為欄位型別／PK／索引依據。家用端先比對 live PostgreSQL schema／migration，再決定是否需要 migration。

## 範圍與待辦

- 公司端完成 Form／Service／Core 的雙路徑核對、差異交接、DEV 假資料月曆／調整互動及規格；未連 PostgreSQL、未做正式 API／schema／migration／部署。
- Oracle DDL／metadata 待具備桌機受保護唯讀 profile 後再查；現階段不猜表結構。
- 家用端先裁定 runtime Service 路徑與真正業務對象，再實作與驗收查詢、日期調整、取消／歷史搬移及交易語意。

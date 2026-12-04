# PM_ACCPLANSET「PM_ACC 保養計畫設定」復刻規格

## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLPMFREQUENCYBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMFREQUENCYBASIS_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[XX_TBLPMACCMAINTENANCEPLAN](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json)、[XX_TBLPMACCMAINTENANCEPLANLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLANLOG_metadata.json)、[XX_TBLPMACCTYPESOPBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCTYPESOPBASIS_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


## 交付狀態

- 公司端完成 Vue DEV 假資料互動及來源規格；路由為 /YMES/PM/AccMaintenancePlanSet。
- 來源直接核對 THEIL WinForms Form／inline Designer、THEIL Service／Core、標準 Service／Core 及參照工作日 Core。
- 公司端未連 PostgreSQL、未實作正式 API／schema／migration；本機受保護 Oracle profile 不存在，未連 MESTEST、未猜 DDL 或產生 CREATE SQL。
- 家用端正式接手前，需先確認 CheckPlanWithWorkTime 的實際 Service 路由、正式表結構及批次交易行為。

## 來源

- Form／inline Designer：D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_ACCMaintenancePlanSet_THEIL_BU1\frmACCMaintenancePlanSet_THEIL_BU1.vb
- THEIL Service：...\Customer\Production\wsTHEIL\wsPM\wsPM.cs，UpdACCMaintenancePlan、CheckPlanWithWorkTime
- THEIL Core：...\Customer\Production\MEStc_THEIL\tcPM\clsPMBasis.cs，UpdACCMaintenancePlan、GenACCMaintenancePlan
- 標準 Service／Core：...\STD\MESws_STD\wsSTD\wsPM\wsPM.cs、...\STD\MESkc\kcPM\clsPMBasis.cs
- 工作日檢查 Core：...\STD\MESkc\kcUSR\clsWorkTime.cs，CheckWorkTime
- 開啟本畫面的上游 SOP Form：...\Customer\Production\MESWin\PM\PM_ACCTypeSOPBasis_THEIL_BU1\frmEQPTypeSOPBasis.vb

Form 由 PM_ACC SOP 維護畫面以 PMEQPSOPNo、EquipmentType、FrequencyName、PMYearNo 開啟。表單大小為 616×645，Designer 內嵌於 Form 程式碼，沒有獨立 Designer 檔。

## 畫面與互動

- 顯示上游傳入的 SOP、配件類別與年度；參照工作日部門可選擇，Plan Launch Date 預設當日。
- 三個依配件編號排序、可多選的清單分別顯示「尚未展計畫」、「已有活動計畫」及「本次選取」。雙箭頭移動選取；輸入完整配件編號後按 Enter 可精確加入。對已有計畫的配件重新展開時需再次確認。
- 選參照工作日時執行 CheckPlanWithWorkTime；若回傳列，Form 顯示報表並詢問是否繼續。Save／Print 以 RichTextBox 內容輸出／列印。
- Confirm 要求至少選一配件，且 PM Year 必須與 Plan Launch Date 年度相同。已開立工單的配件（Plan Log ExecuteState IN (2,3,4)）會逐筆提示是否再展；較早日期也另行確認。確認後呼叫 THEIL.wsPM.UpdACCMaintenancePlan。
- Vue DEV 元件：web/src/components/PmAccPlanSetDevPreview.vue；獨立 localStorage key ymes.dev.pm.acc-plan-set.v1，不呼叫 API。含 SOP／年度／頻率選擇、三清單、多選、精確搜尋、重展提示、假行事曆預覽、工單與較早日期提示、報表下載／列印預覽、更新結果與重設。
- Vue 的 schedule、work time 均為本機簡化假資料。畫面明示 Service 路徑不確定及下述零日期清除風險。

## 家用端 DEV 防護與隔離測試（2026-12-03）

- DEV 預覽要求 DEV build、開發區與非空使用者，合成 fixture 依使用者分區；切換身份／環境清選取與確認窗。三清單的勾選受可見集合限制，移回只作用於明確勾選的配件；展開前確認 SOP、起日與具體配件，並核對條件及資料快照、重複 serial 與儲存結果。條件改變會失效先前假工作日確認；損壞或已在其他頁變更的 localStorage 不覆蓋。跨頁 get/set 非原子鎖，不能當成正式併發保證。
- 日期輸入必須為有效日期；空／無效日期不展開計畫，避免月頻率模擬無窮迴圈。DEV 月／年固定日不得早於有效起始日；正式排程、工作日 Service 路由及交易仍待來源核實。
- 5321 隔離 app-browser、元件 SHA `9d24c6c98f6dcd99bdee4d1bd61cc6979ece51889be2f209b4ad1a9380b7dabc`：篩選 1003 後隱藏的 1002 勾選清除；加入 1002／1003，僅移回 1002 後 1003 保留；1001 重展與最終確認窗列出 SOP、起日和 1001／1003，取消不提交；空日期不掛且 Confirm 停用；工作日警示確認後更改起日清除舊確認；確認窗中切 qa-b 關窗清選取，關 DEV 僅顯示停用提示。單元件 vue-tsc 與獨立靜態複審通過；未配置的月底頻率及跨日長時間掛頁未驗。另以 qa-b 選 1002，在已有 PMWO-260004 確認後繼續，最終確認明示 1002／1 個日期，提交顯示新增 1 筆且 1002 移至已有活動計畫 1 筆。這些都是合成資料，未連正式 Service／API／DB，也未證明正式排程或交易。

## Service／Core 行為

### UpdACCMaintenancePlan

THEIL Service 讀取 SOP、Creator、可選 WorkTimeObjNo、PlanLaunchDate 與 Equipment/AccNo 清單，檢查至少一個配件後呼叫 THEIL Core。WinForms Form 實際只送 SOP、PlanLaunchDate、配件清單及 Creator，沒有送 WorkTimeObjNo。

THEIL Core 讀取 XX_tblPMACCTypeSOPBasis 的年度、FrequencyNo、PMSOPNo，從 tblSYSYearDefinitionBasis 取年度區間，使用傳入 PlanLaunchDate 作起日，再依 tblPMFrequencyBasis 展開日期。頻率類型包括固定天數、每週固定星期、每月固定日期及每年固定月日；若起日早於或等於當日，起算日改為明日。

Core 以配件數乘排程數預留 SerialNo，逐配件先刪該 SOP／配件目前所有 XX_tblPMACCMaintenancePlan 活動列，再插入新列。沒有把被覆蓋列搬入 Plan Log 的邏輯；未選取配件不動。資料列包含 Core 使用的 SerialNo、PMSerialNo、ACCNo、PMACCSOPNo、FrequencyNo、PMSOPNo、PMEstDateTime、CreateDate 及可選 Creator。

**需家用端處理的來源風險：**日期數為 0 時，Core 仍排入舊活動列 DELETE，而沒有 INSERT，最後可能清空該配件計畫並回報成功。DEV 以明確確認模擬此結果；正式 API 應預先拒絕零日期或要求明確決策，並以正確交易及預期影響列數保護。

### CheckPlanWithWorkTime 路徑歧異

Form 呼叫未限定 THEIL 的 wsPM.CheckPlanWithWorkTime，部署時解析到哪個 Service 尚未確認。

- THEIL Service 產生標準 GenPMCheckPlan(PMEQPSOPNo) 日期，並且把 CheckWorkTime 過濾程式註解掉，回傳未篩選列。
- 標準 Service 亦用標準 GenPMCheckPlan，再呼叫 CheckWorkTime(1, WorkTimeObjNo, date, 1)；目前 Core 程式以回傳值不等於 0 刪除列，而 0 為非工作日，與附近註解意義有差異。
- 兩路均未看到傳 PlanLaunchDate 或已選 AccNo；THEIL 路徑也未使用 ACC 專用頻率展開。Upd 則是 THEIL ACC 專用路徑且不接收 WorkTimeObjNo。

因此不能由表單名稱推定工作日檢查使用 ACC 活動計畫，也不能保證畫面提醒和最後寫入日期一致。

## 資料來源與 DDL 缺口

已由程式確認使用／查詢的表或 lookup：

- XX_tblPMACCTypeSOPBasis
- XX_tblPMACCMaintenancePlan
- XX_tblPMACCMaintenancePlanLog
- tblPMFrequencyBasis
- tblSYSYearDefinitionBasis
- 配件 Basis／類別查詢與部門工作日曆來源

桌機上筆電 attachment 路徑不存在，沒有可用的受保護 Oracle MESTEST profile；未輸出或猜測資料型別、鍵、索引、trigger，也未提供 CREATE-only SQL。家用端需從可核實的 live schema／既有 migration 確認正式資料結構。

## 家用端 API／schema handoff

1. 確認生產 InvokeSrv("wsPM.*") 對 CheckPlanWithWorkTime 的實際 assembly、DLL 版本及 method 路由；另外確認 Form 的 UpdACCMaintenancePlan 是否確定落到同一 THEIL ACC 版本。
2. 取得上述主表、Log、SOP、頻率、年度、配件及工作日曆的可信欄位型別與 PK／UK／FK／index／trigger metadata，再比對 live PostgreSQL schema／migration。DDL 未核實前不要從欄位名猜 CREATE。
3. 規劃以登入身分取 Creator 的預覽／檢查／展計畫端點。展計畫需重查 SOP 年度／頻率／配件有效性及已開工單狀態；參數化輸入，限制配件數與展開列數。
4. 決定 work time check 要遵從已部署 WinForms 路徑或採用明確修正版契約；需明定週末、假日、缺行事曆資料、ACTUALTIME=0 及 WorkTimeObjNo 的判定，並確保檢查與實際展計畫用同一排程規則。
5. 把 SerialNo 預留、覆蓋指定配件活動計畫及插入新計畫包在原子交易；定義舊列歷史保留方式、row-count、重複提交／併發鎖定與失敗回滾。零日期預設拒絕，避免來源 Core 只刪不插。
6. 測試固定週期、星期對齊、月末日期、閏年、年度邊界、過去起日改從明日開始、已開工單確認、空排程、重展和並行更新。

## 後續

接續清冊的下一項為 PM_ACCSOP「PM_ACC SOP 設定」。桌機仍只完成來源核對、DEV 假資料、規格與家用端 handoff；Oracle 僅唯讀 metadata，不連 PostgreSQL、不實作正式 API。
# 2026-12-03 公司 SOP 導航整合防護

公司交付新增 `initialSopNo` 傳入：更新作用 SOP 不可保留前一 SOP 的配件與確認窗；不在本頁固定假資料中的 SOP 應明示無法開啟，不能靜默落到其他 SOP。DEV 元件 SHA-256 `f0d18fbc5374bc4a29b9fc06bb3261d32fb0bd6655f0850d4802c330fecef0a2` 已同步清除選取、視窗和產生快照；切使用者按有效傳入 SOP 初始化。局部 vue-tsc 通過。

本機 5321 隔離 app-browser 實測：VALVE 加入 1002，切傳入 SENSOR 後選取清空；傳未知 SOP 只顯示無法開啟，恢復 VALVE 無舊選取。開 1002 既有工單確認時切 SENSOR，確認窗關閉且選取清除。僅固定合成資料，不代表正式 API、資料庫、排程或跨頁存儲交易已驗證。先前 9d24c6c9 實測紀錄仍只適用當時版本。

後續 SHA-256 `26a96347db20c091dfcc4a6b6ed248597461074a2de4c8a84f1e51fdb333820f` 增加傳入 SOP 變更時清除舊成功提示（讀取錯誤提示保留），重設假資料時保留有效的傳入 SOP。局部 vue-tsc 通過。5321 隔離 app-browser 實測 VALVE 展開 ACC-V-1002 出現成功提示後，切傳入 SENSOR 會清提示；確認重設後仍顯示 `ACC-SOP-2026-SEN-02`。傳入由 A 改成空值時仍沿用目前 SOP，來源語意待核；這些結果僅為 DEV 合成資料，非正式 Service／DB。

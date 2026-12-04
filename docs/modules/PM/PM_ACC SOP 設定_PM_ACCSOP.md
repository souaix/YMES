# PM_ACCSOP「PM_ACC SOP 設定」復刻規格

## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLPMFREQUENCYBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMFREQUENCYBASIS_metadata.json)、[TBLPMSOPBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMSOPBASIS_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[XX_TBLPMACCMAINTENANCEPLAN](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json)、[XX_TBLPMACCMAINTENANCEPLANLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLANLOG_metadata.json)、[XX_TBLPMACCTYPESOPBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCTYPESOPBASIS_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


## 交付狀態

- 公司端完成 PM_ACC SOP 主檔清單、DEV 假資料 CRUD／複製／刪除互動及來源 handoff；路由為 /YMES/PM/AccSopBasis。
- 已核對 THEIL Form 與 Def、THEIL wsPM Service、THEIL clsPMBasis Core、lookup 載入流程及 PM_ACC 計畫／計畫設定下游。
- 來源 Edit Service 的 Core 更新呼叫被註解但仍回報 success；DEV 保留來源實際結果並顯示提示。桌機未連 MESTEST／PostgreSQL，未猜 DDL。

## 來源

- 主 Form／inline Designer：D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_ACCTypeSOPBasis_THEIL_BU1\frmEQPTypeSOPBasis.vb
- 新增／編輯／複製 Def／inline Designer：...\Customer\Production\MESWin\PM\PM_ACCTypeSOPBasis_THEIL_BU1\frmEQPTypeSOPBasisDef.vb
- THEIL Service：...\Customer\Production\wsTHEIL\wsPM\wsPM.cs，AddACCTypeSOPBasis、EditACCTypeSOPBasis、DelACCTypeSOPBasis、LoadACCTypeSOPBasis、ExeACCTypeSOPBatchCopy
- THEIL Core：...\Customer\Production\MEStc_THEIL\tcPM\clsPMBasis.cs，同名 Add／Edit／Delete／Load／BatchCopy methods
- 下游畫面：PM_ACCMaintenancePlan、PM_ACCMaintenancePlanSet、PM_ACCTypeSOPBatchCopy

Form 標題為 EQP Type SOP Basis，畫面大小 1008×591。Form 與 Def 的 Designer 都直接寫在 .vb，沒有獨立 Designer 檔。配件類別在欄位中仍命名 EquipmentType。

## 主清單與控制

- Grid 唯讀、不可直接編輯，依 PMEQPSOPNo 排序；查詢欄位限制為 PMEQPSOPNo。可多選刪除。
- 可見欄位：PMEQPSOPNo、PMYearNo、EquipmentType、FrequencyNo、PMSOPNo、FrequencyName、PMSOPName、AutoCreateWO、CreateAndReleaseWO、BeforehandDay、LockEquipment、EquipmentState、StateName、AutoEMail、Creator／CreateDate、Reviser／ReviseDate、Description。
- ToleranceQty 有資料欄位但 Grid 與 Def 控制項均隱藏；Form 不提交此欄。
- Add 開啟空白 Def；Edit 載入所選列；Copy 載入既有欄位後新增另一筆主檔，重新產生 PMEQPSOPNo 並使用目前登入者／時間。
- Delete 對所選各列先顯示一次確認，再逐筆呼叫 THEIL Delete service；任一筆失敗會停止後續列，之前成功的項目不會由 Form 回復，至少一筆成功時重載清單。
- Plan Data 以目前 PMEQPSOPNo 與 EquipmentType 開啟 PM_ACC 計畫畫面；Set 另外傳 PMEQPSOPNo、EquipmentType、FrequencyName、PMYearNo 開啟 PM_ACCPLANSET；BatchCopy 開啟獨立 PM_ACCSOPBATCH 畫面，沒有把目前列參數傳入該視窗。
- DEV 元件：`web/src/components/PmAccSopDevPreview.vue`，使用者隔離 localStorage key `ymes.dev.pm.acc-sop-basis.v1`。Plan Data 子視窗依 [PM_ACCPLAN 規格](PM_ACC保養計畫資料_PM_ACCPLAN.md)顯示活動計畫 Grid，選取列可模擬日期調整；此 Form 不載入或顯示 Plan Log。刪除 SOP 時產生的 Plan Log 假資料只供刪除歸檔行為使用。Set 會帶目前 SOP 跳到 PM_ACCPLANSET。

## Def 欄位、lookup 與驗證

- PM Year 從 Year Definition lookup；Accessory Type 從 IssueState=2 的 LoadAccessoryType；Frequency 從 wsPM.LoadFrequencyBasis；PM SOP 從 wsPM.LoadSOPBasis。Equipment State 使用設備狀態 lookup。
- PM Year、EquipmentType、FrequencyNo、PMSOPNo 都是唯讀欄位，透過 picker 選取；Edit 時 picker 按鈕停用，Copy／Add 可重新選擇。
- 其他欄位：HurryTime／OverDueTime（小時）、Description、AutoCreateWO、BeforehandDay、CreateAndReleaseWO、LockEquipment／EquipmentState、AutoEmail。Edit 可以改這些選項及時間／說明，但不允許更換四個 lookup 欄。
- AutoCreateWO=No 會停用並清空 BeforehandDay，同時保存 AutoCreateWO=0、BeforehandDay=0、CreateAndReleaseWO=0；Yes 時 BeforehandDay 若有輸入必須為大於 0 的整數，空白可送 0。
- LockEquipment=Yes 必須選 EquipmentState；切成 No 時清除狀態。啟用時 Form 會依 PMWoReleased／PM Work Order 控制設定預填一個設備狀態。
- 四個 lookup 欄位必填，不論是否開啟 AutoCreateWO。HurryTime／OverDueTime 由 Service 做數字檢查；WinForms 沒有限制正負值或小數範圍。
- Add Core 以 FrequencyNo、PMSOPNo 查標準名稱並產生 PMEQPSOPNo，寫入 XX_tblPMACCTypeSOPBasis。Service 的 ToleranceQty 初值為 0，Form 未提交隱藏欄，故新增預設存 0。

## 已確認的來源缺陷／風險

### Edit 回 success 但不更新

Form 呼叫 THEIL.wsPM.EditACCTypeSOPBasis 並提交 DataStamp、Reviser／ReviseDate 及 Def 欄位。THEIL Service 會解析這些欄位，也會記 EventLog；但實際呼叫 clsPMBasis.EditACCTypeSOPBasis 的整段程式目前被註解，隨後直接設定結果為 success。Form 收到 success 後關閉並重載，使用者看不到保存錯誤，資料仍維持舊值。Core 中雖存在 Edit method，不代表這條 Service 路徑會執行它。DEV 編輯後保持原假資料並提示此差異。

Service 仍解析 DataStamp，但被註解的舊呼叫沒有在活動路徑提供版本檢查證據。正式端不可將 UI 回傳 success 當成已更新；需確認部署版本並補原子更新、DataStamp／row-count 併發檢查及明確成功／失敗回應。

### 主清單搜尋條件未送出

Form 設定搜尋欄為 PMEQPSOPNo 並呼叫 CombineXMLQueryCondition，但建立 request 時傳入空參數字串而非已組好的搜尋條件。因此目前原始碼路徑的查詢會載入全清單；DEV 的本機搜尋依使用者預期在假資料上過濾，畫面提示此差異。

### Delete 歷史處理

THEIL Core 先把該 PMEQPSOPNo 的活動 XX_tblPMACCMaintenancePlan 列複製至 XX_tblPMACCMaintenancePlanLog，ExecuteState 固定設為 5，加入 LogCreator／LogCreateDate 及原有稽核欄位；再刪除活動計畫與 XX_tblPMACCTypeSOPBasis 主檔。呼叫 ExecuteSQLNoneQuery_ChkRowCount，但 repo 沒有可證明部署 runtime helper 的版本。家用端需核對實際交易／row-count 語意，確保三段操作失敗時不留半套歷史。

## 資料表與 DDL 缺口

程式直接確認的主要資料表：

- XX_tblPMACCTypeSOPBasis
- XX_tblPMACCMaintenancePlan
- XX_tblPMACCMaintenancePlanLog
- lookup：tblPMFrequencyBasis、tblPMSOPBasis、tblSYSYearDefinitionBasis、LoadAccessoryType 來源、tblEQPStateBasis 及設備狀態控制 lookup

repo 目前只有 PM_ACC 表名／欄位使用證據，沒有上述客製主檔及計畫／歷史表可信 Oracle DDL／dictionary metadata。公司桌機的受保護 Oracle attachment 不存在，沒有連 MESTEST；欄位型別、長度、鍵、索引、trigger 未推測，也未產生 CREATE-only SQL。

## 家用端 API／schema handoff

1. 以同部署版本確認 THEIL.wsPM.EditACCTypeSOPBasis 是否仍沒有 Core 呼叫；若仍為 no-op，先修正回應與實際更新行為，再接 Vue，避免將 success 當作成功保存。
2. 由 Oracle metadata、部署原始碼及既有 PostgreSQL migrations 核實三張 XX_tblPMACC 表的欄位型別、PK／UK／FK、索引、trigger 與歷史欄位；另外核 lookup live schema。沒有證據時不要猜 CREATE。
3. 為新增／編輯建立登入者鎖定 Creator／Reviser 的 API。更新只允許來源可編輯欄位；以 DataStamp 或等效版本欄位原子條件更新恰一筆，清楚回報 stale row／未更新。
4. Delete API 需在同一交易中，先以來源 ExecuteState=5 契約歸檔所有活動計畫到 Log，再刪活動列與 SOP 主檔；檢查預期 row-count、併發、重複請求及 rollback。先核 ExecuteSQLNoneQuery_ChkRowCount 的生產實作與失敗語意。
5. 搜尋採 PMEQPSOPNo 參數化查詢並補分頁；標準 lookup 需限制 IssueState=2，設備狀態需維持目前控制規則。
6. Copy 只複製 SOP 主檔設定、產生新 PMEQPSOPNo；Plan Data、Set、BatchCopy 是不同下游功能，不要在普通 Copy 中額外複製計畫。

## 後續

下一項依選單清冊為 PM_ACCSOPBATCH「PM_ACC SOP 批次複製」。公司端仍只做來源核對、DEV 假資料與 handoff，不連 PostgreSQL、不實作正式 API/schema；Oracle 僅在本機受保護 profile 存在時唯讀查 metadata。
## 家用 DEV 防護（2026-12-03）

`PmAccSopDevPreview.vue` SHA-256 `a748383c110e464e02c11e01e74faa8d23bd53abfb682a83ced2f4d4ace408c5`：帳號／DEV 切換同步清理草稿及視窗；搜尋只保留可見勾選，單筆操作依唯一可見選取；編輯／複製及刪除保留目標快照，對話框背景 inert。DEV localStorage 加入資料欄位及重複 SOP 編號檢查、已讀原值比對與保存失敗保護，來源 Edit no-op 仍明示。局部 vue-tsc 及 diff check 通過，並非全量前端建置；跨分頁 localStorage 讀取與寫入不是原子交易，正式 API、DDL 與權限未完成。

本機隔離站 5323 對 `a748383c…` 的 app-browser 測試：搜尋清隱藏選取；多選限制單筆操作，刪除確認列兩筆並取消；Edit no-op 保留原值，複製新列 Creator 為 qa-a；開確認窗後切 qa-b 關窗清選取。另對合成 `rows:[null]` 測試：新增停用、確認重設拒絕覆蓋，QA 比對原值 PASS。未測正式 Service／DB。

後續候選 SHA-256 `7144f66e513fff73a6d868971e332198b09ae2753b5ba4d1c886f19b8008a809` 補保存後先清篩選再選新列，避免隱藏勾選，並拒絕 DEV 流水號超過安全整數上限；局部 vue-tsc 通過。各版測試範圍分開記錄。

`7144f66e…` 於 5323 隔離 app-browser 實測：以 VLV 篩選、複製原列並改為 2028／FREQ-30D 後儲存，搜尋自動清空，五列可見，只有新列 `ACC-SOP-2028-VAL-0005` 勾選且 Creator 為 qa-a。這是合成假資料與 localStorage，未驗正式 DB、Service 或資料權限。

後續 SHA-256 `6b5d2b052827a6284d1996bf9481709ec6f1a41f2a283b0ac834c21958f43156` 修正入口 SOP 變更時關閉舊視窗、清除舊目標與搜尋；有效入口唯一選中對應假列，未知入口停用。局部 vue-tsc 通過。5323 app-browser 實測 VALVE 開 Plan Data 後切 SENSOR，舊窗關閉且唯一選 SENSOR；未知入口顯示無法開啟；VALVE 切空入口清選取，資料操作停用；VLV 篩選後切 SENSOR 會清搜尋並選 SENSOR。這些為合成預覽，非正式權限或資料庫驗證。

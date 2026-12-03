# XX_PMCARRIERBATCHMAINTENANCE_THEIL：PM_載具批次保養

## 來源範圍

- 選單 FunctionNo：`XX_PMCARRIERBATCHMAINTENANCE_THEIL`；Form `frmCarrierBatchMaintenance`，THEIL 專用外掛。
- Form：`D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_CarrierBatchMaintenance_THEIL_BU1\frmCarrierBatchMaintenance.vb`。
- Designer：同目錄 `frmCarrierBatchMaintenance.Designer.vb`；視窗初始 1164×681，最小 980×620。
- Project 為 VB.NET Framework 4.6.2／x86 class library。Form 不呼叫 `wsPM`，不在 `wsTHEIL`／`MEStc_THEIL` 使用標準維護 Service／Core；主清單與確認直接以 HTTP 呼叫 `api/CarrierApi`。
- 本機未找到 `CarrierApi` 的 Controller／Service／Repository／SQL／Core 實作：在 `D:\TP-iMes`、`D:\iMES`、`D:\YMES` 的可讀來源中搜尋 `GetGroupMaintenanceList`、`ConfirmGroupMaintenance` 與 `CarrierApi`，只找到 WinForms client。`D:\TP-iMes\DEV_SILVA` 有相同功能 Form 的另一份 client 版本，使用 `COM_MesApiClient` 並要求 `API_BASE_URL`，但同樣未找到 server endpoint。

## WinForms 畫面與互動

- 上方 Start Date、End Date、`BeGroupMainten = Y` 勾選、Refresh、Close；兩日期預設分別為今天往前 2 個月及 1 個月，日期格式 `yyyy/MM/dd`，Y 勾選預設開啟。
- 中央雙 Grid：左邊群組清單（45%）欄位 `GetGroupNo`、`GetAnsNo`、`CarrierCount`、`BeGroupMainten`、`MaintenanceTime`；右邊明細（55%）欄位 `CarrierNo`、`GetGroupNo`、`GetAnsNo`、`BeGroupMainten`、`MaintenanceTime`。群組 Grid `MultiSelect=True`、`FullRowSelect=True`。
- 底部顯示 Groups／Details 筆數與 `Confirm Maintenance`。
- Load 時建構 Grid 並立刻呼叫 `GetGroupMaintenanceList`。查詢送 startDate、endDate、beGroupMainten（勾選傳 `Y`，取消傳空字串）、Mandt、Werks；回應的 Groups／Details 綁定 Grid。多選群組時只顯示選取群組明細；沒有選列時顯示目前 CurrentRow 群組明細。
- Confirm 只接受至少一筆非空 `GetGroupNo`。請求 body 為 `GetGroupNos`、`GUserNo`、`Werks`、`Mandt`。成功時顯示 Message 和 RowsAffected，再依原查詢條件重新載入；失敗顯示警告；例外顯示錯誤。Busy 期間停用 Refresh／Confirm／Close／日期／勾選框並顯示 WaitCursor。
- `GUserNo` 優先取 MES `gUserNo`，取不到退回 `Environment.UserName`。`SAP_WERKS`／`SAP_MANDT` 由 `wsSYS.LoadParameter` 讀取；API URL 由 `wsSYS.GetParameter("API_BASE_URL")` 讀取。此分支在未取得參數時另有硬編碼 private fallback；`DEV_SILVA` 版本改用 `COM_MesApiClient`，缺 `API_BASE_URL` 會拒絕呼叫，並另帶 `MES_ENV`、`SAP_DBLINK` runtime settings。實際部署版本與設定不能由本機 fallback 推定。

## API 契約（只從 WinForms consumer 觀察）

- `GET api/CarrierApi/GetGroupMaintenanceList?startDate=yyyy-MM-dd&endDate=yyyy-MM-dd&beGroupMainten=...&mandt=...&werks=...`
- 預期 JSON 欄位：`Success`、`Message`、`RowsAffected`、`Groups[]`、`Details[]`。Group 項目欄位對應 `GetGroupNo`、`GetAnsNo`、`CarrierCount`、`BeGroupMainten`、nullable `MaintenanceTime`；Detail 項目另含 `CarrierNo`。
- `POST api/CarrierApi/ConfirmGroupMaintenance`，JSON body：`{ GetGroupNos: string[], GUserNo, Werks, Mandt }`。回應欄位：`Success`、`Message`、`RowsAffected`。
- Form 沒有送出日期、單台 CarrierNo 或預期 DataStamp；UI 也沒有日期起訖驗證。真正的篩選、資料分組、更新欄位、權限、交易、冪等、RowAffected 定義與 SAP／Oracle 邊界均需 endpoint 原始碼確認。
- 群組明細識別使用 `GetGroupNo`，缺值時退回 `GetAnsNo`；但 Confirm 建立的請求只接受非空 `GetGroupNo`。若 API 回傳只有 `GetAnsNo` 的群組，畫面可顯示其明細但該群組不能 Confirm。

## Vue DEV 交付與已知限制

- 新增 `/YMES/PM/CarrierBatchMaintenance`，由 PM fallback menu／FunctionNo route 開啟。
- 元件：[PmCarrierBatchMaintenanceDevPreview.vue](../../../web/src/components/PmCarrierBatchMaintenanceDevPreview.vue)，以登入者隔離的 localStorage 假資料；預設日期、Y 篩選、群組／載具雙清單、多選、明細連動、Confirm 後重新整理與重設均可操作。完全不發 HTTP、不讀系統參數。
- endpoint server source 缺失，因此 DEV 只作可見的假成功路徑：選取群組後假設 `BeGroupMainten=Y` 並更新 `MaintenanceTime` 為目前時間，再按目前查詢條件刷新。此寫入方式／RowsAffected 是 UI 演練假設，不代表真實 CarrierApi 的 side effect。
- 來源缺少後端，不足以查明 Oracle 或其他儲存服務的實際表。桌機也沒有受保護 Oracle profile；本次未查 MESTEST、未猜資料表／DDL／CREATE SQL。

## 家用端 API／資料來源 handoff

- 請先取得正式 `CarrierApi` server 專案與部署版本，核對兩支 endpoint 的 Controller、Service、Repository、SQL／外部 SAP 呼叫、授權、環境選擇、交易與錯誤契約。只靠 WinForms DTO 不能確認寫入表。
- 確認 backing store 與物件 owner 後，再由可信 Oracle metadata 或既有 PostgreSQL migration 核逐欄型別／長度與 BYTE／CHAR、NULL／default、PK／UK／FK、完整 index 鍵序及 trigger；不要由 `GetGroupNo` 等 DTO 欄位推測 CREATE。
- 若正式 API 由家用端 YMES 提供，將 CarrierApi 導入 server-side authenticated service；登入使用者及環境／廠別由 session／授權上下文決定，不信任瀏覽器任意傳入 `GUserNo`、`Mandt`、`Werks`。明定批次部分成功、重送冪等、每筆 RowsAffected 與寫入時間的來源。
- 公司端僅做 DEV 假資料與 handoff；未連 PostgreSQL、未實作／驗收正式 API／schema／migration、未 SSH／部署。

## 檢閱狀態

- 靜態核對 THEIL Form／Designer、`wsSYS` runtime parameter 呼叫及同功能 `DEV_SILVA` client 差異。後端 API source 缺失已記錄；沒有從相似 Carrier／Accessory menu 推斷其 SQL。
- 完成靜態檢閱與 `git diff --check`；未執行 build／test/browser。
## 家用端查證與 DEV 防護（2026-12-03）

家用端對 YMES 各 checkout 與 `D:\work\web-api-release` 可讀 `.cs`／`.vb`／`.sql` 搜尋，未發現 `CarrierApi` 兩個方法或 controller；此結論僅限已查工作區，不代表其他位置或部署環境不存在。正式 server 實作、資料來源與交易仍待提供，不推測資料表或 DDL。

DEV 元件 SHA-256 `e72973c8c09ea599214097771ecedec788bf97e666ee7415832500fe46b6125d` 增加身份／DEV 切換清場、變更查詢條件時清舊結果與選取、明列群組確認目標並快照重驗、背景 inert，以及本機假資料形狀／群組識別、損壞與跨頁原值檢查。無 GetGroupNo 時可依 GetAnsNo 顯示假明細，但不可確認該群組。局部 vue-tsc／diff check 通過，並非完整 build。localStorage 原值檢查與寫入非原子交易，正式 API、授權、RowsAffected 與實際寫入仍未驗證。

上述 SHA 在本機 5325 禁網合成 app-browser 實測：兩組確認窗列出 0101／0102 且可取消，再確認顯示假 RowsAffected 2 並重新查詢；模擬跨頁變更後重設拒絕覆蓋；qa-b 勾選後改起始日清資料與選取，Refresh 恢復查詢；開確認切 qa-a 關窗清選；qa-corrupt 重設拒絕且原值檢查 PASS；關 DEV 顯示停用。未連 CarrierApi、ERP／SAP 或正式 DB，其他條件、錯誤及真正後端契約均未驗。

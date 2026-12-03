# XX_PMACCBATCHMAINTENANCE_THEIL：PM_ACC 批次保養

## 來源範圍

- 選單 FunctionNo：`XX_PMACCBATCHMAINTENANCE_THEIL`；Form `frmACCBatchMaintenance`，THEIL 專用外掛。
- Form：`D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_ACCBatchMaintenance_THEIL_BU1\frmACCBatchMaintenance.vb`。
- Designer：同目錄 `frmACCBatchMaintenance.Designer.vb`；視窗 1164×681，最小 980×620；VB.NET Framework 4.6.2／x86 class library。
- Form 不呼叫 `wsPM`，也沒有對應的 PM_ACC Service／Core。它直接以 HTTP 呼叫 `api/AccessoryApi`；只經 `wsSYS` 讀取 `API_BASE_URL`、`SAP_WERKS`、`SAP_MANDT` runtime parameters。
- 在 `D:\TP-iMes`、`D:\iMES`、`D:\YMES` 可讀來源搜尋 `AccessoryApi`、`GetGroupMaintenanceList`、`ConfirmGroupMaintenance`，只找到 WinForms client，未找到 endpoint Controller／Service／Repository／SQL／Core。不能由 DTO 欄位推斷實際 backing table。

## WinForms 畫面與互動

- Load 時建立 Grid 並立即查詢；日期預設今天往前 2 個月至 1 個月，`BeGroupMainten = Y` 預設勾選。上方另有 Refresh、Close。
- 群組 Grid `MultiSelect=True`、`FullRowSelect=True`，欄位 `GetGroupNo`、`GetAnsNo`、`AccessoryCount`、`BeGroupMainten`、`MaintenanceTime`；明細 Grid 欄位 `AccessoryNo`、`GetGroupNo`、`GetAnsNo`、`BeGroupMainten`、`MaintenanceTime`。左右寬度為 45%／55%。底部顯示 Groups／Details 筆數與 Confirm Maintenance。
- 查詢送 StartDate、EndDate、勾選時的 `BeGroupMainten=Y`（取消勾選傳空字串）、Mandt、Werks。選取多組時明細合併顯示所選群組的配件；沒有選列時顯示 CurrentRow 明細。
- Confirm 只送至少一筆非空 GetGroupNo，body 為 `GetGroupNos`、`GUserNo`、`Werks`、`Mandt`；成功顯示 Message／RowsAffected 並重新查詢，失敗／例外分別顯示警告／錯誤。Busy 期間停用日期、篩選、Refresh、Confirm、Close。
- `GUserNo` 取 MES `gUserNo`，取不到退回 `Environment.UserName`。SAP_WERKS／SAP_MANDT 用 `wsSYS.LoadParameter`；URL 用 `wsSYS.GetParameter("API_BASE_URL")`。來源還有 private fallback URL；需核實實際部署版本與設定，不能以該 fallback 當成部署證據。

## API 契約（只從 WinForms consumer 觀察）

- `GET api/AccessoryApi/GetGroupMaintenanceList?startDate=yyyy-MM-dd&endDate=yyyy-MM-dd&beGroupMainten=...&mandt=...&werks=...`
- 回應 DTO 包含 Success、Message、RowsAffected、Groups、Details。Group 欄位為 GetGroupNo、GetAnsNo、AccessoryCount、BeGroupMainten、nullable MaintenanceTime；Detail 欄位為 AccessoryNo、GetGroupNo、GetAnsNo、BeGroupMainten、nullable MaintenanceTime。
- `POST api/AccessoryApi/ConfirmGroupMaintenance`，JSON body `{ GetGroupNos: string[], GUserNo, Werks, Mandt }`；回應含 Success、Message、RowsAffected。
- Detail 明細 Key 在 GetGroupNo 空白時退回 GetAnsNo；Confirm 卻只接受 GetGroupNo。後端查詢分組／日期定義、實際更新欄位、權限、交易／重試／冪等與 RowsAffected 語意都未能從 Form 得知。日期起訖由 DateTimePicker 保證有值，但 Form 沒有檢查 StartDate 不可晚於 EndDate。

## Vue DEV 交付與已知限制

- 新增 `/YMES/PM/AccBatchMaintenance`，由 PM fallback menu／FunctionNo route 開啟。
- 元件：[PmAccBatchMaintenanceDevPreview.vue](../../../web/src/components/PmAccBatchMaintenanceDevPreview.vue)，登入者隔離 localStorage 假資料，完成日期篩選、BeGroupMainten=Y 篩選、群組多選、配件明細、確認、刷新與重設。DEV 不發 HTTP、不讀系統參數。
- endpoint server source 缺失；DEV 只為互動演練假設 Confirm 將所選群組 `BeGroupMainten` 設為 Y、`MaintenanceTime` 更新為現在，並以群組數當 RowsAffected。這些 side effect 尚無伺服器來源證實。
- 本次不知道 API 後方的 Oracle／PostgreSQL／SAP 資料物件名稱；桌機無受保護 Oracle profile，沒有連 MESTEST，沒有猜 DDL／CREATE SQL。

## 家用端 API／資料來源 handoff

- 先取得正式 `AccessoryApi` server 專案與部署版本，核對 `GetGroupMaintenanceList`／`ConfirmGroupMaintenance` Controller、Service、Repository／SQL、backing store 或外部 SAP 呼叫、環境／廠別、授權、交易、錯誤與 RowsAffected 契約。WinForms consumer 不足以確認其寫入對象。
- 以登入 session 決定 GUserNo／Mandt／Werks；避免信任 browser body 任意指定身份或廠區。明定多組部分失敗、重送冪等、每筆結果與 MaintenanceTime 寫入規則。
- 確認實際物件 owner 與資料來源後，再用可信 Oracle dictionary／已存在的 PostgreSQL migration 核對型別、長度及 BYTE／CHAR、NULL／default、PK／UK／FK、index 次序、trigger，並提供 CREATE-only migration；目前不提出推測 schema。
- 公司端只做 DEV 假資料與規格 handoff；未連 PostgreSQL、未實作／驗收 API／schema／migration、未部署。

## 檢閱狀態

- 直接核對 THEIL Form／Designer／API consumer，並比對 Carrier 批次保養 Form；兩者共用 DTO／流程形狀，但分別呼叫 `CarrierApi` 與 `AccessoryApi`，不能據此假設 server 共用實作。
- 靜態檢閱與 `git diff --check`；未執行 build／test/browser。
## 家用端查證與 DEV 防護（2026-12-03）

家用端在 YMES 多個 checkout 與 `D:\work\web-api-release` 的可讀原始碼／文件搜尋，未找到上述兩支 AccessoryApi server 方法；搜尋範圍以已查工作區為限，不能據此斷言其他位置或部署環境不存在。後端來源、實際資料對象與交易規則仍待提供，不猜資料表或 DDL。

DEV 元件 SHA-256 `1938b9bbaaa492cc1381aaf4a0c2d501f5f5e0acbb260e8056b519b06d38ac22` 增加身份／DEV 切換清場、條件變更後清舊結果與選取、列示群組目標及快照重驗、確認窗背景 inert；本機假資料檢查欄位與群組識別，拒絕覆蓋損壞或已被其他頁更改的內容。無 GetGroupNo 的假群組可用 GetAnsNo 顯示明細，但不可確認。局部 vue-tsc 與 diff check 通過，並非完整 build。localStorage 原值比對與寫入非原子交易；正式 API、授權、RowsAffected 與寫入語意仍待驗證。

上述 SHA 於本機 5326 禁網合成 app-browser 實測：勾選兩組後確認窗列出 AG-DEV-0101／0102，可取消，再確認顯示假 RowsAffected 2；模擬跨頁後重設拒絕覆蓋；qa-b 選取後更改起始日會清結果與選取，Refresh 恢復；開確認時切 qa-a 關窗清選；qa-corrupt 重設拒絕且原值檢查 PASS；關 DEV 顯示停用。未連 AccessoryApi、SAP 或正式 DB，其他分支與真正後端契約仍未驗。

上述版本經獨立靜態複審，身份／DEV、條件失效、GetAnsNo fallback、確認目標與快照、inert 及 storage 失敗保護未見本輪阻擋；配件與載具使用不同的 DEV storage key。

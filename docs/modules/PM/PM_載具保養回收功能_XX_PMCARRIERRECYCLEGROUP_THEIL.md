# XX_PMCARRIERRECYCLEGROUP_THEIL：PM_載具保養回收功能

## 來源範圍

- 選單 FunctionNo：XX_PMCARRIERRECYCLEGROUP_THEIL；THEIL 外掛 Form 為 frmCarrierRecycleGroup。
- Form：D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_CarrierRecycleGroup_THEIL_BU1\frmCarrierRecycleGroup.vb。
- Designer：同目錄 frmCarrierRecycleGroup.Designer.vb。表單初始大小約 1164×681；內容有頂端掃碼列、雙 Grid、Confirm Group 與計數列。兩 Grid 區域約 60%／40%。
- Form 在載入時設定 Grid 並呼叫 CarrierApi，不經 wsPM Service/Core。可讀程式未包含 API server Controller、Service、Repository、SQL 或 Core 實作；在 D:\TP-iMes、D:\iMES、D:\YMES 內搜尋只找到用戶端呼叫。
- Form 使用 wsSYS.LoadParameter 取得 SAP_WERKS、SAP_MANDT，並使用 wsSYS.GetParameter 取得 API_BASE_URL；目前只做 DEV 預覽，不讀這些 MES 系統參數。

## WinForms 畫面與互動

- 頂端 CARRIERNO 欄支援輸入／掃碼；Enter 或 Add 會查本次載入的清單，忽略大小寫比對。若找不到顯示警告。
- 左側候選 Grid 欄位為 CarrierNo、GetAnsNo、GetGroupNo、CanSelectText；雙擊列會呼叫相同的選取流程。CanSelectText 將 CanSelect 顯示為 Y／N。
- 選取流程依 API 回傳的 CanSelect 判斷；來源警告文字稱只有 GetAnsNo 與 GetGroupNo 都空白的載具可選。選取清單以 CarrierNo 防止重複，右 Grid 欄位為 CarrierNo、Message，初始訊息為 Ready。
- Refresh 重新呼叫候選清單 API。載入完成後清空既有選取。底部顯示候選總筆數與已選筆數。
- Confirm Group 至少需要一筆已選 CarrierNo。POST 請求含 CarrierNos、GUserNo、Werks、Mandt；GUserNo 優先取 MES gUserNo，取不到退回 Environment.UserName。SAP_WERKS／SAP_MANDT 由 wsSYS.LoadParameter 讀取。
- API 回應 Success 為 false 時，將 Items 中同 CarrierNo 的 Message 放回已選 Grid，並顯示警告。Success 為 true 時顯示 Message、清空選取並重新載入清單。表單 Busy 時停用掃碼、Add、Refresh、Confirm、Close。

## API 契約（僅根據 WinForms consumer）

- GET api/CarrierApi/GetRecycleGroupCandidates，查詢參數 mandt、werks。Form 預期 Success、Message、RowsAffected、Data；Data 項目有 CarrierNo、GetAnsNo、GetGroupNo、CanSelect、Message。
- POST api/CarrierApi/CreateRecycleGroup，JSON body 為 CarrierNos（字串陣列）、GUserNo、Mandt、Werks。Form 預期 Success、Message、RowsAffected、GetGroupNo、Items；Item 有 CarrierNo、Success、Message、RowsAffected。
- 上述是 client DTO 與路徑，不足以證明後端實作。候選查詢、CanSelect 規則、GETGROUPNO 產生方式、實際寫入／外部服務、授權、部分成功、交易、重送冪等及 RowsAffected 定義均待正式 server source 核對。
- 未取得可確認 backing object 的來源，因此沒有推測表名，也未撰寫 PostgreSQL CREATE-only。

## Vue DEV 交付與限制

- 新增 /YMES/PM/CarrierRecycleGroup 與 PmCarrierRecycleGroupDevPreview.vue。DEV 以登入者隔離的 localStorage 假資料展示候選 Grid、掃碼／輸入、Enter／Add、雙擊加入、選取 Grid、重複防護、Refresh 清選取及 Confirm Group。
- DEV Confirm 以明確標示的模擬方式為選取載具賦予合成 GetGroupNo，讓它們在後續清單中不可再選；這只用來演練介面與狀態轉移，不代表 CarrierApi 真實副作用、群組編號格式或後端交易。
- DEV 不發 HTTP、不呼叫 MES Service、不載入 SAP 參數、不連 Oracle 或 PostgreSQL。API server source 與正式儲存物件尚未取得。
- 桌機沒有可用的受保護 Oracle MESTEST profile；未查 Oracle metadata，未猜 DDL／CREATE-only。

## 家用端 API／資料來源 handoff

- 取得正式 CarrierApi 專案與部署版本，核對 GetRecycleGroupCandidates／CreateRecycleGroup Controller、Service、Repository、SQL 或外部服務、資料來源及 CanSelect 規則。
- 以部署版本確認登入者及 Mandt／Werks 的可信來源、授權、批次逐筆結果、失敗時是否部分寫入、回應 Items／GetGroupNo／RowsAffected 定義與重送冪等。
- 確認資料物件與 owner 後，才依可信 Oracle dictionary 或 PostgreSQL migration 比對欄位型別／長度、BYTE／CHAR、NULL／default、鍵、索引與 trigger；不得由 DTO 欄位推測 CREATE。
- 公司桌機不連 YMES PostgreSQL，不做正式 API／schema／migration，不 SSH 或部署。

## 檢閱狀態

- 已靜態核對 THEIL Form／Designer、CarrierApi 用戶端與候選／確認流程。未找到 API server source；Service／Core、SQL、表名與 DDL 來源缺項已記錄。
- 已完成 git diff --check；未執行 build／test／browser。

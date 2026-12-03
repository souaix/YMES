# XX_PMACCRECYCLEGROUP_THEIL：PM_ACC 保養回收功能

## 來源範圍

- 選單 FunctionNo：XX_PMACCRECYCLEGROUP_THEIL；THEIL 外掛 Form 為 frmACCRecycleGroup。
- Form：D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_ACCRecycleGroup_THEIL_BU1\frmACCRecycleGroup.vb。
- Designer：同目錄 frmACCRecycleGroup.Designer.vb。表單初始大小約 1164×681；頂端掃碼列、左右雙 Grid、Confirm Group 與計數列；Grid 約 60%／40%。
- Form 載入時設定 Grid 並呼叫 AccessoryApi，不經 wsPM Service/Core。可讀來源 roots 內未找到 API server Controller、Service、Repository、SQL 或 Core 實作。
- THEIL Form 使用 HttpClient 直接呼叫 API；D:\TP-iMes\DEV_SILVA 的同 Form 版本使用 COM_MesApiClient wrapper，endpoint 名稱相同。兩版本的 runtime settings／transport 不同，部署端需核實實際版本。
- Form 透過 wsSYS.LoadParameter 讀 SAP_WERKS、SAP_MANDT，透過 wsSYS.GetParameter 讀 API_BASE_URL；目前 Vue DEV 不讀 MES 參數。

## WinForms 畫面與互動

- 頂端 ACCESSORYNO 輸入／掃碼欄接受 Enter 或 Add。Form 在已載入的候選集合中忽略大小寫找 AccessoryNo；不存在時顯示警告。
- 左 Grid 欄位為 AccessoryNo、GetAnsNo、GetGroupNo、CanSelectText；雙擊列會加入右側。來源選取流程依 API 的 CanSelect 判斷，拒絕時提示僅允許 GetAnsNo、GetGroupNo 皆空白的列。
- 右 Grid 欄位為 AccessoryNo、Message；初始 Message 為 Ready，使用 AccessoryNo 忽略大小寫防止重複。
- Refresh 重新向 API 取候選，成功後清空選取；底部顯示候選總筆數與已選筆數。
- Confirm Group 需要至少一個 AccessoryNo。POST body 含 AccessoryNos（字串陣列）、GUserNo、Werks、Mandt。GUserNo 優先取 MES gUserNo，取不到退回 Environment.UserName；SAP_WERKS／SAP_MANDT 由 wsSYS.LoadParameter 取得。
- Success=false 時以 Items 的 AccessoryNo 對應已選列更新 Message，並顯示警告；Success=true 時顯示回應 Message、清空選取並重新載入。Busy 期間停用掃碼、Add、Refresh、Confirm 與 Close。

## API 契約（僅根據 WinForms consumer）

- GET api/AccessoryApi/GetRecycleGroupCandidates，query 為 mandt、werks。Form 預期 Success、Message、RowsAffected、Data；Data 項目有 AccessoryNo、GetAnsNo、GetGroupNo、CanSelect、Message。
- POST api/AccessoryApi/CreateRecycleGroup，JSON body 為 AccessoryNos、GUserNo、Mandt、Werks。回應預期 Success、Message、RowsAffected、GetGroupNo、Items；Item 有 AccessoryNo、Success、Message、RowsAffected。
- DTO 無法證明後端候選條件、CanSelect 計算、GetGroupNo 生成、實際資料寫入或 SAP side effect。授權、部分成功、交易、重送冪等和 RowsAffected 定義也必須取得正式 endpoint source 才能確認。
- 未確認 backing object／owner，不推測表名，也不提供 PostgreSQL CREATE-only。

## Vue DEV 交付與限制

- 新增 /YMES/PM/AccRecycleGroup 與 PmAccRecycleGroupDevPreview.vue。以登入者隔離的 localStorage 假資料顯示候選與已選清單，支援掃碼／輸入、Enter、Add、雙擊加入、忽略大小寫、防重複、Refresh 清選取及 Confirm Group。
- DEV Confirm 會把被選配件標成帶有合成 GetGroupNo、不可再選，作為 UI 狀態轉移示範；這不是正式 AccessoryApi 的副作用、群組編號格式、原子性或資料表行為。
- DEV 不發 HTTP、不呼叫 MES Service、不載入 SAP 參數，不連 Oracle 或 PostgreSQL。
- 桌機沒有可用受保護的 Oracle MESTEST profile；未查 metadata，未猜 DDL／CREATE-only。

## 家用端 API／資料來源 handoff

- 取得正式 AccessoryApi server project 與部署版本，核對 GetRecycleGroupCandidates／CreateRecycleGroup Controller、Service、Repository、SQL／外部服務、資料來源與 CanSelect 規則。
- 以部署版本確認登入者及 Mandt／Werks 的可信來源、權限、批次逐筆狀態、失敗時部分寫入、GetGroupNo／Items／RowsAffected 意義、交易與重送冪等。
- 確認資料物件及 owner 後，再依可信 Oracle dictionary 或現有 PostgreSQL migration 核欄位型別與長度、BYTE／CHAR、NULL／default、PK／UK／FK、索引及 trigger；不得從 DTO 猜 CREATE。
- 公司桌機只負責 DEV 假資料與唯讀 metadata，不連 YMES PostgreSQL、不做正式 API／schema／migration／部署。

## 檢閱狀態

- 已靜態核對 THEIL Form／Designer、API client 與 DEV_SILVA 同功能 client 差異；本機沒有 endpoint server source，Service／Core、SQL、儲存物件與 DDL 缺項已記錄。
- 已完成 git diff --check；未執行 build／test／browser。
## 家用 DEV 防護（2026-12-03）

`PmAccRecycleGroupDevPreview.vue` SHA-256 `bb60d0b94d083984d56d90c2124935ce19f760a1006e6c5aeb8878fc128d61b3` 補身份／DEV 切換清掃碼、選取與確認窗；掃碼依忽略大小寫的唯一合成候選識別，損壞、重複或 CanSelect 為 true 但已帶 GetAnsNo／GetGroupNo 的矛盾假列拒載並保留原值。加入、開確認及提交前檢查可選狀態及兩欄去除首尾空白後為空；確認窗列實際目標、保存前重驗快照與 localStorage 原值，並防假群組號碰撞。保留重複掃碼的明確提示。局部 vue-tsc／diff check 通過，非全量 build。

上述是 DEV 保守保護，跨分頁 localStorage 讀取與寫入非原子，不能推定正式 AccessoryApi 的 CanSelect、空白、群組號、授權或交易規則；正式後端、資料物件與 schema 尚待來源。

上述 SHA 於本機 5328 禁網合成 app-browser 實測：小寫 0101 重掃提示重複且仍 1 筆，再加 0102；確認窗列兩筆，取消後再確認建立，兩筆假狀態變 N。模擬跨頁變更後選 0103 建立拒絕覆蓋；qa-b 開確認時切 qa-a 關窗清選；qa-corrupt 的 OLD-GROUP／OLD-ANS 矛盾假資料顯示讀取錯誤、Add 停用，Refresh 後原值比對 PASS；關 DEV 顯示停用。未連 AccessoryApi、SAP 或正式 DB，其他分支與正式契約未驗。

該 SHA 經獨立靜態複審，配件識別與防重複、矛盾資料拒載、確認快照、身份重置及 storage 保護未見本輪範圍內阻擋；不代表正式資料或權限已驗證。

# PM_ACCSOPBATCH：PM_ACC SOP 批次複製

## 範圍與來源

- 選單功能：`PM_ACCSOPBATCH`；Form `frmACCTypeSOPBatchCopy`，Customer Production THEIL 專用批次複製。
- Form 與 inline Designer：`D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MESWin\PM\PM_ACCTypeSOPBatchCopy_THEIL_BU1\frmACCTypeSOPBatchCopy.vb`；沒有獨立 Designer 檔。
- Service：`D:\TP-iMes\iMES_THEIL_TP\Customer\Production\wsTHEIL\wsPM\wsPM.cs`，`LoadACCTypeSOPBasis`、`ExeACCTypeSOPBatchCopy`。
- Core：`D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MEStc_THEIL\tcPM\clsPMBasis.cs`，`AddACCTypeSOPBasis`、`ExeACCTypeSOPBatchCopy`、`GenACCMaintenancePlan`。
- Form 視窗為 895×562；查詢欄位 PMYearNo、唯讀 EquipmentType picker、Query；主 Grid 顯示 Select、PMEQPSOPNo、PMYearNo、EquipmentType、FrequencyNo／Name、PMSOPNo／Name、自動開單／下線、提前天數、設備鎖定／狀態、Email、建立／修改人時間與 Description。Grid 其餘欄位隱藏且唯讀；有全選、全不選、Confirm、Close。
- 下方目標區以 Year Definition picker 指定 New PMYearNo，PlanLaunchDate 預設 `Now.Date`。Equipment Type picker 讀 `wsEQP.LoadEquipmentType`；年度 picker 讀 `wsSYS.LoadYearDefinitionBasis`。主查詢呼叫 `wsPM.LoadACCTypeSOPBasis`，只把有填的 PMYearNo／EquipmentType 當篩選。

## 來源流程與已知差異

1. Confirm 必須至少勾一筆 SOP、New PMYearNo 不可空白，且 PlanLaunchDate 年份必須等於 New PMYearNo。來源沒有檢查新舊年度必須不同，也沒有防止重複批次複製。
2. Form 用 `CombineXMLParameterMultiValue("eqpsop", "EQPSOP", ...)` 送出 `<eqpsop>` 節點；THEIL Service 卻只讀 `<accsop>`，再從其中取 `<PMEQPSOPNo>`。依目前 repo 這組 Form／Service 原始碼，節點名稱不一致，Service 可能建出空 DataTable、仍回報 success 而不做任何複製。部署版本與 `InvokeSrv` 組件需家用端確認；正式端應統一節點名稱並為空來源清單明確拒絕。
3. Service 解析 NewPMYearNo、PlanLaunchDate 和來源清單後呼叫 `clsPMBasis.ExeACCTypeSOPBatchCopy`。若 Core 累加 `ErrMsg`，Service 把錯誤文字放入回應，但仍設整體 `strResult = "success"` 並寫 EventLog；UI 顯示 ErrMsg，沒有錯誤文字才顯示 BatchCopy Successfully。
4. Core 對每個來源 PMEQPSOPNo 讀取舊 SOP 設定，呼叫 `AddACCTypeSOPBasis` 在目標年度建立新 SOP 編號；Frequency、SOP 與各自顯示名稱重新讀取，ToleranceQty、AutoCreateWO、LockEquipment、AutoEmail、EquipmentState、HurryTime、OverDueTime、BeforehandDay、CreateAndReleaseWO、Description 等設定沿用來源。建立者與建立時間改用本次使用者／時間。
5. Core 取目標年度 `tblSYSYearDefinitionBasis.EndDate`；排程起日採傳入 PlanLaunchDate，讀 `tblPMFrequencyBasis` 的 Period／FixedType／FixedTypeValue 後呼叫 `GenACCMaintenancePlan`。若起日早於或等於執行當日，起算改為明日；排程截至年度 EndDate 當日。支援定天數、每週固定星期或每七日、每月固定日期或每月間隔、每年固定月日。月／年固定日期分支對起始日及當日有各自判斷，正式 API 應以來源演算法與已核實部署版本為準。
6. 新 SOP 的設備不是依 EquipmentType 全類別取得，而是從舊 SOP 的 `XX_tblPMACCMaintenancePlan` 活動列取 distinct EquipmentNo。每台舊設備會配上新年度生成的全部日期；不複製舊日期、不複製 Plan Log，也不把已移入 Log 的設備納入。沒有舊活動計畫設備時仍會建立 SOP 主檔，但不新增計畫。
7. 每筆來源 SOP 都清空一份 SQL Collection，先把 SOP 新增 SQL 排入，再為新 SOP／設備準備刪除既有活動列與新計畫 Insert，最後各自呼叫 `ExecuteSQLNoneQuery_UPD`。每筆的 SQL 失敗會被 catch 後加到 ErrMsg 並繼續下一筆；helper 的交易、rollback、影響列數與部分提交行為需家用端依部署版確認。SerialNo 依本次日期 `yyMMdd-` 前綴，按設備數乘日期數預留序號。

## Vue DEV 交付

- 新增 `/YMES/PM/AccSopBatchCopy`，可從 PM_ACC SOP 的 BatchCopy 按鈕或選單打開。
- 元件：[PmAccSopBatchCopyDevPreview.vue](../../../web/src/components/PmAccSopBatchCopyDevPreview.vue)；與 PM_ACCSOP 共用每位登入者隔離的 `ymes.dev.pm.acc-sop-basis.v1:{user}` localStorage 假資料。
- 完成來源年度／配件類別篩選、可見列全選／取消、目標年度／起始日驗證、依來源活動設備與頻率計算的日期／列數預覽，以及 Confirm 後新增 SOP 與計畫假資料。資料可在 PM_ACCSOP 與批次頁互相查看，沒有呼叫正式 API。
- DEV 依 Form 的畫面意圖處理使用者勾選清單；由於 `<eqpsop>`／`<accsop>` 原始碼不一致，畫面上明確提示正式呼叫可能收不到選取列。頻率範例只涵蓋假資料內四種模式，不代替 Oracle 年度／頻率資料。

## 家用端 API／schema／CREATE-only handoff

- 本次公司端沒有受保護 Oracle MESTEST profile，沒有連 Oracle、沒有取得可信 DDL／metadata，也沒有猜欄位型別或 CREATE SQL。家用端需依既有 live PostgreSQL schema／migration 以及可用的可信 Oracle dictionary 結構核對下列來源表：
  - `XX_tblPMACCTypeSOPBasis`：讀來源並新增目標 SOP；查 PK／唯一鍵、編號產生方式、欄位 null/default、audit 欄與 DataStamp。
  - `XX_tblPMACCMaintenancePlan`：distinct 來源設備及目標計畫展開；核對 `SerialNo`、`PMSerialNo`、設備／SOP／頻率／PMSOP／估計日期／建立資訊，以及唯一鍵與索引。
  - `tblPMFrequencyBasis`、`tblSYSYearDefinitionBasis`、`tblPMSOPBasis` 與配件／設備 lookup：核對頻率演算法所需欄位、年度 EndDate、SOP 名稱及關聯鍵。
- 正式 API 建議接收已驗證的來源 SOP ID 清單、目標年度及日期；以登入者作 Creator，參數化查詢。先明確裁定同年複製與重複提交策略；逐筆回報成功／失敗，不可把非空 ErrMsg 仍回報為成功。`<eqpsop>`／`<accsop>` 需由部署呼叫契約統一，空來源清單應拒絕。
- 交易需確保每個新 SOP 主檔及其計畫要麼完整提交、要麼回滾；序號預留需支援併發。限制來源 SOP 數、設備數及生成列數，確認頻率缺失、無活動設備、零排程與中途失敗的回應方式。
- PostgreSQL CREATE-only migration／SQL 由家用端依已核實 schema 撰寫；本文件不提供推測 DDL。公司端未連 PostgreSQL、未實作／驗收正式 API/schema、未部署。

## 檢閱狀態

- 直接核對 Form／inline Designer、THEIL Service、THEIL Core 及 XML helper；未找到此客製模組的 Oracle DDL。桌機指定的受保護 attachment 不存在，未使用聊天中任何密碼作連線。
- 靜態檢閱與 `git diff --check`；未執行 build／test/browser。

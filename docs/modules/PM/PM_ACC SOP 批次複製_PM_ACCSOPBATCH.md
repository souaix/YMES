# PM_ACCSOPBATCH：PM_ACC SOP 批次複製

## 2026-12-04 XML 節點大小寫離線補查

- 本機 `D:\iMES\CSiMES\Customer\Production\MESWin\PM\PM_ACCTypeSOPBatchCopy_THEIL_BU1\frmACCTypeSOPBatchCopy.vb` 第 571、577 行分別以小寫 `pmeqpsopno` 建子節點、以 `eqpsop` 建外層；Form 專案 import `COM_Kit.clsKit`。本機可見的 `STD\MESWin\COM\COM_Kit\clsKit.vb` 第 94–104、143–149 行顯示：`CombineXMLValue` 保留子節點名稱大小寫、`CombineXMLParameterMultiValue` 將外層名稱轉小寫。
- 以本機 `STD\MESWin\COM\COM_Kit\obj\x86\Debug\COM_Kit.dll`（assembly 6.0.0.0，SHA-256 `80B73B066D1CE7E80B93DA76D5E0F05E4D547CC73B31D427AC08B48A17BBFFEC`）的三個純字串 formatter 加合成識別碼，可產生 `<eqpsop>...<value><pmeqpsopno>...</pmeqpsopno></value>...</eqpsop>`。專案所引用的 Customer Production `MESClient\COM_Kit.dll` 路徑本次不可用；不能將此 Debug DLL 當作已確認部署 DLL。
- 本機 `Customer\Production\wsTHEIL\wsPM\wsPM.cs` 第 3392–3412 行只找第一個 `accsop` 的直接 `value` 子節點，再用大小寫敏感的 `SelectNodes("PMEQPSOPNo")` 檢查每列。因而原外層 `eqpsop` 不會被選中；僅改成 `accsop` 而仍使用小寫子節點，會進入 `0000-200001` 缺節點分支。兩層名稱均需按正式契約一致處理，不能只修外層。
- [16 項離線合成檢查](../../../tests/isolated/pm_accsopbatch_xml/README.md)以 32 位元 Windows PowerShell 5.1 調用該 Debug formatter，並用 .NET XmlDocument 模擬來源節點選取；覆蓋原名稱、單改外層、兩層修正、空 value、空子節點、重複值及多個外層。Service 只檢查子節點是否存在，不能由 parser 接受空子節點推定 Core／整體操作可成功。未呼叫原 Form／Service／Core、EventLog 或 DB。
- 空選取下，可見 Core `ExeACCTypeSOPBatchCopy` 第 1601–1608、1723–1725 行在建立連線後才進入逐列複製迴圈，空表不進複製迴圈並走其成功返回路徑；但連線、Service 的 EventLog 等仍可能失敗，不能保證整個呼叫成功。實際 InvokeSrv 解析的 assembly／部署版、SQL helper 交易／rollback、部分成功與重送規則仍待核。

## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLPMFREQUENCYBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMFREQUENCYBASIS_metadata.json)、[TBLPMSOPBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMSOPBASIS_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[XX_TBLPMACCMAINTENANCEPLAN](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json)、[XX_TBLPMACCMAINTENANCEPLANLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLANLOG_metadata.json)、[XX_TBLPMACCTYPESOPBASIS](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCTYPESOPBASIS_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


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
## 家用唯讀 catalog 盤點（2026-12-03）

`XX_tblPMACCTypeSOPBasis`、`XX_tblPMACCMaintenancePlan`、`XX_tblPMACCMaintenancePlanLog` 在 YMES PostgreSQL 全 schema 精確及去底線等價 relation 均未找到，repo migrations／reference 無三表可信 DDL，無可核欄位、鍵、索引與 trigger。`tblPMFrequencyBasis`、`tblPMSOPBasis`、`tblEQPEquipmentType` 在非系統 schema 未找到；`tblSYSYearDefinitionBasis`、`tblEQPEquipmentBasis`、`tblEQPAccessoryBasis` 已存在，app 對設備主檔有 CRUD，對年度與配件主檔無表級 CRUD／欄級 SELECT、INSERT、UPDATE。三個現有表欄位目前均無 default，須逐欄比對可信來源。缺件已有公司待辦；未查業務列、不改權限、不憑猜測建表。
## 家用 DEV 防護與隔離實測（2026-12-03）

`PmAccSopBatchCopyDevPreview.vue` `5c03a3366e5aa9e71b8210be30148dae6dea1660fc3138962df83f252a9d6e4a` 增加 DEV／身分同步清場、可見選取、來源與條件快照確認、背景 inert；與 SOP 共用 localStorage 的資料形狀、重複 SOP 編號和流水號檢查，損壞內容及原值變更拒絕覆蓋。localStorage 跨分頁讀取與寫入仍非原子交易，不等同正式並發防護。

上述 SHA 於 5324 合成 app-browser：qa-a 篩選選列後切 qa-b 清篩選與選取；選 VLV，目標 2027／2027-01-01 時確認窗列 24 筆，可取消，再確認建立 1 SOP 與 24 筆假計畫；模擬跨頁變更後重設拒絕覆蓋；`rows:[null]` 的 qa-corrupt 重設拒絕且 QA 原值檢查 PASS；開確認後切 DEV 關窗並顯示 DEV 限制。這些只涵蓋該 SHA 的本機假資料，未驗正式 Service、DB 或 ACL。

後續 SHA-256 `30140d7c43d03036b077baeb04e1695c2e388e56faa10d59a9cea2f6ad10fdf5` 將合成日期範圍定為 `max(PlanLaunchDate, 明日)` 至假年度末 12/31 兩端含入；月／年固定日不得早於該起日。真實年度 EndDate 及部署版日期演算法尚待核實，不代表正式契約；局部 vue-tsc 通過，並非全量 build。

`30140d7c…` 本機 5324 隔離 app-browser 測試：qa-a seed 的 SENSOR 每週方案、2029-12-31 起預覽 1 台／1 日期（2029-12-31），確認窗列 1 筆後取消；VALVE 每月 15 日方案、2029-12-20 起預覽 0 日期，未顯示起日前日期。獨立靜態複審未見本輪範圍阻擋；仍須驗證正式 Service／DB、權限、真正年度 EndDate 與排程分支。

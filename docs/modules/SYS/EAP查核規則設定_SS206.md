# SYS SS206 EAP 查核規則設定（EAP_CHECKREQUEST）

## 家用端 PostgreSQL 唯讀盤點（2026-12-02）

家用端 PPK／SSH 在 `ymes`／5432／system identifier `7483802566828922547` 執行 `BEGIN READ ONLY` 查全 schema catalog；未讀業務列或修改遠端。`TBLEAPCHECKRULEBASIS`、`TBLEAPCHECKRULEEQUIPMENT`、`TBLEAPCHECKRULEDETAIL` 均無同名或去底線別名的 table／partition／view／materialized view／foreign table，因此無可核 owner／欄位／索引／app 權限。Repo 未找到三張表可信同版 source DDL；請公司提供部署版 Oracle DDL／dictionary、設備適用範圍及 API 明細鍵、交易／刪除與呼叫授權語意，不依 DML 推測建表。

更新：2026-12-02。公司端完成來源核對與 Vue DEV 假資料頁；未連 PostgreSQL、未實作正式 API／schema／migration、未部署。

## 功能識別

- FunctionKey：`SS206`；FunctionNo：`EAP_CHECKREQUEST`；Form：`frmeapcheckrequest`；DLL：`SS_EAPCheckRequest.dll`。
- Vue DEV：`function:SYS:EAP_CHECKREQUEST`，元件 `web/src/components/SystemEapCheckRequestDevPreview.vue`。
- Standard Core 使用 `tblEAPCheckRuleBasis`、`tblEAPCheckRuleEquipment`、`tblEAPCheckRuleDetail`。這證明舊程式所引用的表名，不代表 YMES PostgreSQL schema 已存在。
- 此頁是查核規則的設定維護，不會在 Vue 端執行 EAP API。

## 已核對來源

- 標準 WinForms 主畫面與 inline Designer：`D:\iMES\CSiMES\STD\MESWin\SYS\SS_EAPCheckRequest\frmeapcheckrequest.vb`。
- 新增／修改主檔：同目錄 `frmEAPCheckRequestDef.vb`（含 inline Designer）。
- API 明細 Form／Def：同目錄 `frmEAPCheckRuleDetail.vb`、`frmEAPCheckRuleDetailDef.vb`（均含 inline Designer）。
- 設備選擇 Form／inline Designer：同目錄 `frmSearchEquipmentNo.vb`。
- Standard Service：`D:\iMES\CSiMES\STD\MESws_STD\wsSTD\wsSYS\wsSYS.cs`，核對 `ShowEAPCheckRuleAll`、主檔 CRUD、設備 CRUD 與明細 CRUD wrappers。
- Standard Core：`D:\iMES\CSiMES\STD\MESkc\kcSYS\clsSYSFunction.cs` 的三表讀寫及整頁查詢；`D:\iMES\CSiMES\STD\MESkc\kcBasis_UPD\clsBasis_UPD.cs` 的主檔版本化修改與刪除關聯。
- Customer Production Service 有對應 `wsSYS` 服務檔；Customer 樹中未找到 `SS_EAPCheckRequest` WinForms 專案。本次規格以 Standard Form／Service／Core 為準。

## 畫面與操作

- 主畫面有查核規則、設備適用範圍、API 明細三個 Grid。搜尋欄位為 CheckRequestNo、EquipmentType、EquipmentNo；Issue 狀態控制不顯示。規則列顯示編號、說明與建立／修改者時間；選取主檔後在下方兩個 Grid 篩出關聯設備與明細。
- 主檔新增／複製欄位只有 CheckRequestNo、Description。編號必填、離開欄位轉大寫，Designer 的最大長度為 50；Description 可留空。編輯時編號鎖定。複製預填原欄位但必須以新編號新增。Apply 儲存後留在視窗，Confirm 儲存後關閉。
- 主檔刪除支援多選，逐筆送出；舊 Core 先以 CheckRequestNo + DataStamp 刪主檔，再刪該規則的設備與 API 明細，透過 row-count helper 檢查父列。父列不存在或版本過期會失敗。後續多筆遇錯停止，已成功列不回滾。
- 設備設定視窗查詢 `IssueState=2` 且 `ChamberFlag=0` 的 EquipmentBasis，可用 EquipmentType 篩選和 EquipmentNo 子字串條件，並提供 EquipmentType 快速挑選。表格含 SelectFlag、設備編號／名稱／類別／Class，以及產能等設備欄位；使用者勾選多筆後逐筆加入。
- 設備範圍以 `EquipmentNo='*'` 表示整個 EquipmentType；若 EquipmentType 也為 `*`，代表全設備。依舊 Form，選設備時已有具體 EquipmentNo 的設備會從候選中排除；沒有該類 `*` 記錄時會加一筆整類 `*` 候選；沒有全域 `*` 時可加全設備候選。主畫面設備 Grid 將 `*` 列排在前面。舊程式的具體設備排除集合來自已載入的全部 EAP equipment rows，不只是目前規則，正式 API 應明定／核實此跨規則唯一性語意。
- 設備新增／刪除都同時更新主檔 Reviser、ReviseDate、DataStamp；多選逐筆執行，DataStamp 每成功一筆遞增，遇錯停止並保留之前完成列。
- API 明細依序號升冪顯示 CheckAPISerial、CheckAPIName、CheckPhase、LotExecuteType、TimeOutLimit 及稽核欄位。CheckPhase：`0` 進站前、`1` 進站後且出站前；LotExecuteType：`Lot`、`Component`、`Bin`。
- 新增／複製明細要求 CheckAPISerial 整數 1–99、CheckAPIName 非空、TimeOutLimit 整數 1–99；新增預設 Phase=0、ExecuteType=Lot。組合鍵為 CheckRequestNo + CheckAPISerial + CheckPhase。編輯時 Serial 和 Phase 鎖定，更新其餘欄位。新增、修改、刪除均在同一個 Service 呼叫中更新父主檔 DataStamp 與稽核欄位；明細多選刪除依舊逐筆送出，遇錯停止，先前成功列不回滾。
- 未見此功能的 IssueState／簽核 UI。設備目錄與 API 設定只是選擇與維護，不在本 Form 執行實際 EAP 呼叫。

## Service／Core 與查詢語意

- `wsSYS.ShowEAPCheckRuleAll` 將 Form 的 Additional query 傳入 Core。Core 先查 equipment rules；若條件含 CheckRequestNo，按條件載入主檔與明細，否則從符合設備條件的 Equipment rows 找出 CheckRequestNo，再載入主檔與明細。無篩選時載入三表全量。
- 主檔新增 Core 將 DataStamp 設為 0。編輯由 `clsBasis_UPD.EditEAPCheckRuleBasis` 以 CheckRequestNo + DataStamp 更新並遞增 DataStamp；修改欄位含 Description、Reviser、ReviseDate。
- 設備與明細異動由 Service 組合父主檔版本更新和子表 insert/update/delete SQL，交給 `ExecuteSQL_ChkRowCount` 一次檢查預期列數。主檔刪除亦把父列及兩張子表的刪除指令放在同一 collection。舊 Helper 實際交易／失敗回滾細節未在本輪展開核實，家用端需查部署版本的 helper 實作。
- 設備查詢使用舊式 AdditionalXml 條件字串；正式 API 不得接受任意 SQL／where 字串，應將設備編號包含查詢、設備類別、狀態與 ChamberFlag 轉為固定欄位及參數化條件。

## Vue DEV 範圍與簡化

- 完成主檔搜尋／選取／新增／修改／複製／多選刪除；關聯設備搜尋、星號範圍、批次加入／刪除；API 明細新增／修改／複製／多選刪除；表單驗證、主檔 DataStamp 遞增、本機操作紀錄及確認提示。
- 設備資料、規則、API 名稱、操作者及時間都是合成 fixture，只存在前端記憶體。DEV 不呼叫 Service／資料庫、不執行 EAP API；設備欄位只呈現供挑選的子集，沒有複製舊 Infragistics 完整設備 Grid、語系與群組權限。
- 搜尋以本機文字包含方式模擬。設備字串條件、異動 row-count／並行衝突、跨規則設備唯一性及逐筆遇錯停止以畫面提示模擬；不代表正式交易結果。

## DDL／metadata 缺口

- Core DML 確認三張來源表名及使用欄位：`tblEAPCheckRuleBasis`（DataStamp、CheckRequestNo、Description、Creator／CreateDate、Reviser／ReviseDate）、`tblEAPCheckRuleEquipment`（CheckRequestNo、EquipmentNo、EquipmentType、EquipmentName、Creator／CreateDate）、`tblEAPCheckRuleDetail`（CheckRequestNo、CheckAPISerial、CheckAPIName、CheckPhase、LotExecuteType、TimeOutLimit、Creator／CreateDate、Reviser／ReviseDate）。DML 欄位不等於完整 DDL。
- `database/reference` 未找到三張表的原生 DDL 或 metadata。筆電 attachment 的舊路徑及目前使用者下同路徑都不存在；本輪未讀其他設定、不使用聊天中的連線密碼，也未連 MESTEST。沒有產生 CREATE-only SQL，避免由 DML 推測長度、型別、nullable、default、PK／index。

## 家用端 API／schema handoff

- Pull 最新 `main` 後唯讀盤點 YMES 所有 schema／migration／catalog，分別確認三張表存在、owner、欄位／型別／長度／NULL／default、PK／unique／index／外鍵及 `ymes_app` 權限。再以同版 MESTEST 原生 DDL／metadata 比對；證據未到前不要套用猜測型 CREATE 或 migration。
- 建議以核實後的 table/column allowlist 實作規則主檔、設備適用範圍、API 明細查詢與 CRUD；查詢條件用固定參數，不支援 client AdditionalXml、任意 SQL 或自由 where。設備目錄限 Active 且 ChamberFlag=0 的唯讀查詢。
- 每個設備／明細異動與父規則 DataStamp CAS、Reviser、server clock audit 需在一個資料庫交易完成。主檔刪除需先確認並原子刪除父、設備、明細；為批次選擇全有全無，或回傳每筆明確結果，避免舊 UI 的部分成功被誤認為整批成功。
- 規則明細以 CheckRequestNo + CheckAPISerial + CheckPhase 唯一；核實舊資料唯一限制及最大長度。API handler name 必須對應伺服器端核准的 EAP handler registry，不能依 client 欄位動態載入或執行任意類別／方法。`Lot`、`Component`、`Bin` 與兩種 CheckPhase 應由伺服器驗證。
- 不接受 client 指定 Creator／Reviser／時間／DataStamp；使用 session actor、server clock、DataStamp CAS。設備字串查詢參數化並加上授權範圍；刪除與更新留 audit。

## 交付範圍

- 公司端只完成 Vue DEV、來源規格與 API/schema handoff；未連 PostgreSQL、未實作／驗收正式 API、未建立 schema／migration，未 SSH／部署。
- 未 build、未新增或執行測試、未做瀏覽器人工驗收；僅做靜態檢閱與 `git diff --check`。

## 家用端 DEV 閘門候選（2026-12-02）

- App 傳入開發區旗標與登入識別，元件另要求 `import.meta.env.DEV`；非開發區顯示不可用。切離或切換使用者時同步重置合成資料、選取、草稿與視窗。
- 六元件局部 `vue-tsc --noEmit` 通過；本頁候選 SHA-256：`acc5b7c3ebe74fd8c08e681b94d0b4a2ff05aa6e98c6e484865f60df118f3ffe`。尚待獨立靜態複審與隔離 app-browser 操作驗證。
- 本次僅調整 DEV 閘門與重置，既有業務操作與權限未完整驗收；未連正式 API／資料庫，未部署。

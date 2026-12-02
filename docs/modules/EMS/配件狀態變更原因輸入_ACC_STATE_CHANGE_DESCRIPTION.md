# ACC STATE CHANGE DESCRIPTION 配件狀態變更原因輸入

## 來源與呼叫方式

- 選單清冊列出 `ACC STATE CHANGE DESCRIPTION`／`frmACCStateChangeDescription`／`ES_ACCStateChangeDescription.dll`，沒有 FunctionKey，也未掛入 `MenuItem`。它是配件狀態監控呼叫的模態子窗，不是獨立設定 CRUD。
- 公司端核對 `D:\TP-iMes\DEV_SILVA\STD\MESWin\EMS\ES_ACCStateChangeDescription\frmACCStateChangeDescription.vb`。Designer inline 寫在 Form；專案為 x86、.NET Framework 4.6.2。
- 呼叫端包括 `ES_AccessoryStateMonitor\frmAccessoryStateMonitor.vb` 與 `ES_AccessoryStateMonitorByEQP\frmAccessoryStateMonitorByEQP.vb`。兩者依配件狀態控制設定的 `CONTROLNO`：Apply／Return 走各自專用 Form，其他受控狀態動作開啟本窗，反射帶入 `AccessoryNo` 與目標 `AccessoryState`；子窗結束後呼叫端刷新狀態。無自訂控制介面的直接狀態變更路徑會由父 Form 直接呼叫 `wsEMS.ChangeAccessoryState`，不經本原因窗。

## Form 與 Service／Core

- Form 載入 `wsEQP.LoadAccessoryBasis`（`IssueState=2`、指定 AccessoryNo）及 `wsEMS.LoadAccessoryState`，取得配件分類與目前狀態；另讀 `ReasonType=8` 的 ReasonSubType 清單及 ReasonBasis。原因分類依 ReasonSubType 排序，主 Grid 依 ReasonNo 排序並顯示勾選、ReasonNo、ReasonName、ReasonLevel、Description；選分類只切換目前 Grid 篩選。
- 使用者可跨分類勾選多個原因。`Get Description` 將已選原因編為 `(序號)ReasonNo : ReasonName` 多行文字；RichTextBox 仍可自行修改。按 OK 必須同時有非空 Description 及至少一筆勾選原因。送出的欄位含 AccessoryNo、目標 AccessoryState、AccessoryCategory、AccessoryCurState、目前 UserNo、Description 與選取的 `(ReasonNo, ReasonName)` 列；描述尾端另附 `Accessory State Change by User:<UserNo>`。
- Service 位於 `D:\TP-iMes\DEV_SILVA\STD\MESws_STD\wsSTD\wsEQP\wsEQP.cs`、`...\wsEMS\wsEMS.cs`、`...\wsQC\wsQC.cs`；Core 分別使用 `kcEQP.clsAccBasis`、`kcEMS.clsEMSEquipment`／`clsAccState`、`kcQC.clsQCBasis`。
- `wsEMS.ChangeAccessoryState` 將選取原因轉成 DataTable 後呼叫 `clsAccState.ChangeACCState`。Core 先執行 `CheckACCPrivileged`：依 `tblSYSParameter` 的 `PRIVTYPE/ACCSTATEPRIV` 設定決定是否檢查使用者群組的 `tblUSRGroupPriv_Class`／`tblUSRUserGroup`、配件分類及目標狀態權限。若傳入的 `AccessoryCurState` 與資料庫現況不同會拒絕，避免以舊狀態覆寫。
- 狀態變更 SQL 將原 `tblEMSAccessoryState` 寫入 `tblEMSAccessoryStateLog`，產生新的 ACCSerialNo、更新目前狀態／StartTime／UserNo／Description，並把每個選取原因寫入 `tblEMSAccessoryReasons`，再交由 `ExecuteSQLNoneQuery_UPD` 執行。這個 helper 的 rollback／transaction 實作未在本輪核對，不能僅依單次呼叫推定交易保證。Core SQL 目前以字串組合；正式 API 應使用參數化命令。

## Vue DEV 預覽

- 路由 `/YMES/EMS/AccessoryStateReason`，元件 `web/src/components/EmsAccessoryStateReason.vue`。Fallback 選單入口明示「DEV 預覽；原生為監控子窗」，並提供合成配件及目標狀態作為呼叫端測試上下文。
- DEV 子窗提供原因分類切換、原因多選、`Get Description`、描述手動編輯與 OK 驗證；成功時只更新記憶體中的合成配件狀態，並顯示狀態歷程、所選原因和描述。所有狀態碼、分類、配件、原因列均為 DEV 合成資料；不讀真 lookup、不呼叫 EMS Service、不連資料庫或寫入 localStorage。
- 正式環境顯示未開放訊息並停止業務操作。DEV 入口不是原生 MenuItem，也不替代配件狀態監控中的正式子窗與權限。

## 家用端 DEV 防護與隔離測試（2026-12-03）

- 預覽自身要求 DEV build、開發區及非空登入使用者；切換使用者或環境時同步關閉原因視窗並清除合成狀態、選取與歷程。原因窗開啟時背景 inert，送出前比對配件、目標狀態、使用者及開窗時現況。此為合成 UI 保護，不代表正式狀態權限、資料庫交易或跨 writer 併發已完成。
- 5315 app-browser 以合成資料測試前版 SHA `6d197bc60d6412622fe1371a23ea84e6696a6f250931a1332e06b14f2c54dd4d`：未勾選原因顯示提示；跨分類選 `DEV-R8-001`／`DEV-R8-003` 後產生兩行描述，OK 記下 ACC-001、qa-a 及兩項原因並模擬狀態變更；切 qa-b 還原狀態及清歷程，視窗開啟時關閉 DEV 會關窗並顯示未開放。這些操作不連正式 API／資料庫。
- 後續依原生規格補原因分類代碼排序，新候選 SHA `a0eb3566f020b9023d213aa47b389b22a3bc31c2666ef742aeba1b8ac545128c` 的單元件 vue-tsc 通過；新版 5315 app-browser 驗證分類依序為 DEV-MAINT、DEV-OPS、DEV-QUALITY，預設 OPS 原因為 001／002；子窗開啟時切 DEV 關會關窗並僅顯示正式環境尚未開放。其餘操作仍為前版測試，不能視為新版全部重驗。

## DDL 與家用端 API handoff

- Repo 已有 `database/reference/mestest_accessory_basis_source_ddl.sql`（`TBLEQPACCESSORYBASIS`、`TBLEMSACCESSORYSTATE`、`TBLEMSACCESSORYSTATELOG` 等），`mestest_accessory_state_source_ddl.sql`（`TBLEQPACCSTATEBASIS`），`mestest_qc_reason_basis_source_ddl.sql` 及 `mestest_qc_reason_subtype_basis_source_ddl.sql`。本次沿用這些已保存的 Oracle source DDL，不重複輸出 CREATE。
- Core 另外寫入的 `TBLEMSACCESSORYREASONS` 在 `database/reference` 未找到可信 Oracle source DDL／CREATE-only reference；公司桌機本次沒有可用受保護 Oracle profile，未連 MESTEST，也未由 INSERT 欄位猜 DDL。家用端先唯讀比對 live schema，取得同版 DDL／metadata 後才決定是否建立 migration。
- 建議登入後讀取配件狀態變更上下文及 ReasonType=8 lookup，POST 時傳目標狀態、讀取時的 `AccessoryCurState`、手動 Description 與選取原因。伺服器重新載入 AccessoryCategory／現況、依系統參數套用目標狀態權限、比較目前狀態、驗證原因及描述，再以單一可回復交易完成舊狀態 Log、目前狀態更新及 `TBLEMSACCESSORYREASONS`。回應應帶新 ACCSerialNo／狀態，並為逾時重試定義冪等或重查行為。
- 公司端未連 YMES PostgreSQL、未實作正式 API／schema／migration／部署；正式權限、交易及 live schema 核對由家用端負責。

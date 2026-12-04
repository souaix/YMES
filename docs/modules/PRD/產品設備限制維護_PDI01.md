# PDI01 產品設備限制維護

## 2026-12-04 PDI01 歷程結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBLPRDACCESSORYRELEASELOG](../../../database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBLPRDACCESSORYRELEASELOG_metadata.json) 與 [TBLPRDEQUIPMENTRELEASELOG](../../../database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBLPRDEQUIPMENTRELEASELOG_metadata.json) 原生 TABLE DDL 與欄位、約束、索引、trigger、來源字元集字典。兩表均無可見 index、trigger 或 FK；未讀業務列或執行 DDL／DML。空結果只限此次字典可見範圍。
- 名稱有下方 FT Core method IL SQL 與 DLL 字串證據，並非已取得 PDI01 原始碼或確認 MESTEST 與部署資料庫同源。家用端應先核目標 catalog／migration／權限，交易、歷程資料語意與部署版本仍待確認。下方舊缺件敘述代表當時狀態。

## 2026-12-04 PDI01 二進位來源核對

- 本機 `Customer/Production/MESClient/PD_I_PRD_EquipmentRelease.dll` assembly 版本 `6.0.0.0`、SHA-256 `8C83AA4F7CB73DFA3003EB4B9658594BC6C91DF420E12B21171A7E6235ED7A87`，包含 `LoadAccessoryRelease`／`LoadEquipmentRelease` 字串。同目錄樹下 `MES_S_DLL/wsIC_FT_PKG.dll` 版本 `6.0.0.1`、SHA-256 `0AD10ECE2B427875479B5FC020F8A4E10971B8357CBD35875FA72F258371C03C` 包含同名方法字串，assembly reference 指向 `MEStc_IC_FT_PKG` 版本 `6.0.0.0`。
- 本機 `MES_S_DLL/MEStc_IC_FT_PKG.dll` 版本 `6.0.0.0`、SHA-256 `B3969C578912D912E24EE4E7B1E3FE756E9F632362B683B3AD883D1794BF97BC`；既有 Core method IL SQL 與本次 DLL 字串核對均指向 `TBLPRDACCESSORYRELEASELOG` 和 `TBLPRDEQUIPMENTRELEASELOG`。這是本機二進位及既有 IL 證據，不等於已取得 PDI01 Form／Service／Core 原始碼，也不證明實際執行時載入的檔案、部署版本或 PDI01 連線與 MESTEST 同源。

## 2026-12-04 配件限制結構補查

- [TBLPRDACCESSORYRELEASE](../../../database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBLPRDACCESSORYRELEASE_metadata.json) 在 `MESTEST` 指定 owner 的可見範圍取得原生 TABLE／INDEX DDL 與欄位、約束、索引、trigger、字元集字典；可見一個索引、零個 trigger／FK，未讀業務資料。
- `D:\iMES\CSiMES\IC_CP_PKG\MEStc_IC_CP_PKG\tcPRD\clsPRD.cs` 的查詢與 CP `wsPRD.LoadAccessoryRelease`／`frmEQPSetupBasisDef` 確認同名表是 CP 設備設定的消費來源；現有 FT Core DLL 亦含同名 SQL 字串。這不是已找到 PDI01 FT Form／Service／Core 原始碼，亦未證明 MESTEST 與 PDI01 實際部署連線及版本相同。
- 當時兩個歷程表仍待查核；目前 MESTEST 結構快照見上方「PDI01 歷程結構補查」，仍須核同版來源與實際部署 owner。家用端先核目標 catalog／migration／權限，勿因快照推定交易行為。

## 2026-12-04 MESTEST 第三批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLPRDEQUIPMENTRELEASE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPRDEQUIPMENTRELEASE_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


- 2026-12-03 家用端 PPK／SSH 對 PostgreSQL `ymes`（system ID `7483802566828922547`）只讀核查：全 schema 找不到 `tblPRDEquipmentRelease`、`tblPRDEquipmentReleaseLog`、`tblPRDAccessoryRelease`、`tblPRDAccessoryReleaseLog` 的同名或去底線等價 relation/type；repo 尚無四表可信 DDL，不能憑 IL 欄位建立。因 Release 表不存在，`ACCLevel` 實際型別／預設不能從家用端推定，須公司提供同版原生 DDL／metadata 及交易語意。未讀業務列、未修改遠端；正式 API／權限仍未完成。

## 功能與入口

- 功能代碼：`I_EQUIPMENT RELEASE`；FunctionKey=`PDI01`；清冊 Form=`frmPRDEquipmentRelease`；主表目錄指向 `tblPRDEquipmentRelease`。
- DEV 網頁入口：`/YMES/PRD/EquipmentRelease`，產品資料 → 封測行業設定。
- 模組維護產品／Device／OP 可用設備限制，也管理特定設備對應的配件類型、數量與配件編號；頁面另有目前設定與異動歷程。
- Vue DEV 只使用合成資料和 `localStorage`，不呼叫 MES Service／API、Oracle 或 YMES PostgreSQL。

## 原始碼與二進位來源

在 `D:\iMES`、`D:\TP-iMes` 搜尋 `frmPRDEquipmentRelease`、`EquipmentRelease` 與 `.vb`／`.cs` 檔名，沒有找到此客製 Form／Designer 原始碼。可讀的部署 UI DLL 有兩套：

- `D:\iMES\CSiMES\Customer\Production\MESClient\PD_I_PRD_EquipmentRelease.dll`（2026-12-04 此機重新確認的實際位置）
- 先前交接另記 `D:\TP-iMes\iMES_THEIL_TP\Customer\Production\MES_C_DLL\PD_I_PRD_EquipmentRelease.dll`，本次無法在此機確認該路徑。

另反射本機 `D:\iMES\CSiMES\Customer\Production\MES_S_DLL\wsIC_FT_PKG.dll` 與 `MEStc_IC_FT_PKG.dll`。使用 32 位元 Windows PowerShell 5.1 取得型別、控制項欄位、方法簽章及 Core IL SQL literal。這是 deployed binary evidence，不能當成完整原始碼或 PDB source；UI 某些方法本文因 `COM_Search` 相依組件未能在反射工作階段載入而未解析。沒有呼叫 DLL 方法，也未讀取資料庫業務列。

## Form／Service／Core 證據

### 主窗 `frmPRDEquipmentRelease`

- 目前設定頁：`TreeViewDetail`、`iugBasis`、`btnADD`、`btnEdit`、`btnWipCancel`、`btnAccRelease`。
- 可勾選查詢條件：EquipmentClass、CustomerNo、DeviceNo、OPNo、EquipmentType、EquipmentNo；各欄有對應選取／查找按鈕。
- 歷程頁有 `iugEquipmentReleaseLogDetail` 與 `iugAccessoryReleaseLogDetail`。主 Form 的 `LoadData` 反射簽章為 4 個 String、Int32、DateTime、2 個 String；完整查詢 payload／日期邊界仍須取得原始碼或同版 DataSet schema 才能精確確認。
- 定義窗 `frmPRDEquipmentRelease_Def` 有 EquipmentClass 選取、CustomerNo／DeviceNo／OPNo／EquipmentType 欄位、設備樹與 selectable／selected 雙 Grid、全選／全取消與 Apply／Confirm。

### 設備配件 Release 定義窗 `frmAccessoryReleaseDef`

- 欄位包含 CustomerNo、DeviceNo、EquipmentClass、OPNo、EquipmentType、EquipmentNo、AccessoryType、Qty、AccessoryNo、AccGroupNo、Creator／CreateDate，以及 `chkAssignAccessoryNo`。
- 有設備配件樹、未選／已選 Grid、查詢、全選／全取消、Add／Edit／View／Delete context-menu handler、Apply／Confirm。
- UI 透過 EQP lookup 載入 Equipment Type、Equipment No、Accessory Type、Accessory Basis、Customer、Device、OP、Accessory Group；此頁不直接連線。

### Service 與 Core 方法

`wsIC_FT_PKG.wsPRD` Service 反射到：

- 設備限制：`LoadEquipmentRelease`、`LoadEquipmentReleaseDetail`、`AddEquipmentRelease`、`EditEquipmentRelease`、`DelEquipmentRelease`。
- 配件限制：`LoadAccessoryReleaseGroupBy`、`LoadAccessoryRelease`、`EditAccessoryRelease`、`ApproveAccessoryRelease`、`DelAccessoryRelease`、`CopyAccessoryRelease`、`DelAccessoryReleaseOneRow`。

`MEStc_IC_FT_PKG.clsPRD` 對應的部分 Core 簽章：

- `AddEquipmentRelease(String, DataTable, String)`；`EditEquipmentRelease(String, String, String, DataTable, String)`；`DelEquipmentRelease(DataTable)`。
- `LoadAccessoryRelease(...)` 有 10 個參數；`AddAccessoryRelease(...)` 有 13 個參數；`EditAccessoryRelease(...)` 有 17 個參數。
- `SetAccessoryReleaseIssueState(String, String, Int32)`；`CopyAccessoryRelease(String, String, String, String, String, DateTime)`；`DelAccessoryReleaseOneRow(...)` 有 10 個參數。

## 從 Core IL 確認的資料流與注意事項

- 設備限制表 `tblPRDEquipmentRelease` 的 INSERT 字串含 `EquipmentClass, CustomerNo, DeviceNo, OPNo, EquipmentNo, Creator, EquipmentType, CreateDate`。新增同時寫 `tblPRDEquipmentReleaseLog`，log 有 Reviser、EquipmentType、State、ReviseDate；觀察到新增 log state literal `0`。
- `EditEquipmentRelease` 先依 CustomerNo／DeviceNo／OPNo 刪除群組資料，再查詢並重建；需確認呼叫端傳入 DataTable 是否是完整群組。Core helper 的 transaction／rollback 未由目前 IL 檢查確認。
- `DelEquipmentRelease(DataTable)` 逐筆查詢並刪除 `tblPRDEquipmentRelease`，寫 `tblPRDEquipmentReleaseLog`（觀察到 state literal `2`）；同時查同一 CustomerNo／DeviceNo／OPNo／EquipmentType／EquipmentNo 下的 `tblPRDAccessoryRelease`，寫 `tblPRDAccessoryReleaseLog`（state literal `2`）後刪除子配件 Release。交易原子性、部分失敗回滾仍待確認。
- `LoadAccessoryRelease` Core SQL 的條件欄包含 CustomerNo、DeviceNo、OPNo、EquipmentType、EquipmentNo、AccessoryType、AccessoryNo。
- `AddAccessoryRelease` 的 INSERT 包含 CustomerNo、DeviceNo、OPNo、EquipmentType、EquipmentNo、AccessoryType、Qty、AccessoryNo、Creator、IssueState 與 CreateDate。IL 可見 IssueState literal `2`，另有 `'*'` 等分支值；正式狀態／萬用值語意需同版來源確認。
- `EditAccessoryRelease` 會依 DB 類型查 Oracle `USER_TAB_COLUMNS` 或 PostgreSQL `INFORMATION_SCHEMA.Columns` 是否存在 `TBLPRDACCESSORYRELEASE.ACCLEVEL`；`DelAccessoryReleaseOneRow` 的查詢條件也有 ACCLevel 分支。ACCLevel 是否存在／預設值屬 schema 版本差異。
- `ApproveAccessoryRelease` Service 存在；Core `SetAccessoryReleaseIssueState(CustomerNo, DeviceNo, IssueState)` 的 SQL 只用 DeviceNo、CustomerNo 條件更新 IssueState，沒有看到 OP／EquipmentNo 限定。須確認此為預期的整 Device 核准範圍並接既有簽核 job，不能直接當作安全的單列更新 API。
- `CopyAccessoryRelease` Core 先刪目標 CustomerNo／DeviceNo 下既有配件 Release，再載入來源列並重建；未由現有 UI method list 確認觸發此操作的按鈕，也未驗 transaction。家用端需確認 legacy 使用者入口及目標覆寫政策。
- `DelAccessoryReleaseOneRow` 會用 CustomerNo、DeviceNo、OPNo、EquipmentType、EquipmentNo、AccessoryType、AccessoryNo 與可選 ACCLevel 精確定位，寫配件 log 後刪除。

已觀察到的資料表名為 `tblPRDEquipmentRelease`、`tblPRDEquipmentReleaseLog`、`tblPRDAccessoryRelease`、`tblPRDAccessoryReleaseLog`。這些僅是 IL 證據，並非可信完整 schema 定義。

## Vue DEV 行為與簡化處

- 以 checkbox 啟用／停用 EquipmentClass、CustomerNo、DeviceNo、OPNo、EquipmentType、EquipmentNo 條件；提供目前設定與歷程兩頁籤、設備限制樹／Grid、設備配件 Release 明細。
- 完成設備限制多選 Add／Edit、刪除／取消；刪除時本機同步模擬配件限制刪除與兩種歷程 log。
- DEV Edit 只重建目前選取的 EquipmentType 關聯並保留同 Customer／Device／OP 下其他類型；Core IL 顯示按 CustomerNo／DeviceNo／OPNo 刪除整組，正式端必須先確認 Form 傳入的 DataTable 是否完整涵蓋整組。
- 設備配件窗提供 Add／Edit／Delete、配件類型、Qty、可選配件編號、全部配件 `*`、GroupNo 與 ACCLevel 示意。只保存合成值。
- IssueState 顯示原始數字，不自行命名「待簽／已核准」狀態；未增加未由 PDI01 Form 控制項證實的核准按鈕。DEV audit state 值只用於本機歷程示意。
- CopyAccessoryRelease、正式 Issue workflow、資料權限、DataStamp、資料庫版本 ACCLevel 分支、Edit／Delete 交易語意仍未實作或驗收。

## Oracle DDL 與家用端 API／schema handoff

Repo 只有選單目錄引用主表名稱，沒有上述四表的可信 Oracle CREATE、完整 columns、PK／FK、unique、index、trigger 或 BYTE／CHAR metadata。公司桌機沒有受保護 Oracle profile；本次未連 MESTEST、未查字典、未讀業務資料，未產生猜測的 PostgreSQL CREATE-only SQL。

家用端先取得可信同版 Oracle metadata 並唯讀比對 YMES schema／migrations／writers，然後再決定 CREATE-only schema 變更。正式 API／交易至少要處理：

1. 登入與 PDI01 FunctionKey 權限；設備查詢條件 allowlist、參數化及分頁；lookup 回傳來源和使用者可見範圍。
2. 設備限制 Add／Edit 對 Customer／Device／OP 群組的完整替換及併發保護；確認主表和 log 同一交易，防止先刪後新增失敗造成資料遺失。
3. 設備限制 Delete 原子寫入設備 log、配件 log、刪除主列及配件子列；重查受影響筆數並避免重複取消／部分成功。
4. Accessory Release Add／Edit／DeleteOneRow 的 IssueState、ACCLevel optional column、`*`、Qty／GroupNo 契約與 DataStamp／唯一鍵；每筆異動和 log 在同一交易。
5. 核對 `ApproveAccessoryRelease` 的 FunctionKey／IssueOption／簽核 job，並確認 Core 以 CustomerNo／DeviceNo 更新的影響範圍；不得僅以可猜的單列 endpoint 取代流程。
6. 確認 Core CopyAccessoryRelease 的呼叫入口；若保留，需原子覆寫／回滾、明確來源與目標權限、預覽受影響既有資料及稽核。

公司端未連 YMES PostgreSQL、未建 schema／migration、未實作正式 API／部署。完成靜態檢閱與 `git diff --check`；未執行 build、test 或 browser。

## 家用端 DEV 操作安全與隔離驗證（2026-12-03）

- DEV 元件 `PrdEquipmentReleaseMaster.vue` 最終 SHA-256 `3b23e2d449ff055902fabeed3e4dc4d84e7becf1594cedce15c704e08ec8f430`；App 傳入目前使用者。僅本機開發 build、選開發區且使用者非空時提供合成畫面；切離或換使用者同步清除畫面、草稿與視窗。合成 localStorage 依使用者分開，未使用正式 API／資料庫。
- 單列操作以唯一可見勾選設備為作用對象；多選僅供批次刪除，確認內容列出具體設備。群組及配件編輯保留來源／父列快照並檢查，開窗時背景不可操作；若設備仍有配件，DEV 不允許藉編輯移除該設備。此保守規則與合成 key 並非正式交易或資料庫主鍵的證明。
- DEV 配件欄位 `accGroupNo` 可保存、重開；不同配件資料不允許合成 key 重複。storage 寫入失敗會還原畫面資料並顯示錯誤；讀取失敗或資料結構損壞不覆寫，保存前比對既有值。讀取及寫入間的比對並非跨分頁原子鎖，不能保證同時操作不互相覆蓋。
- 局部 `vue-tsc` 通過。禁 API、合成資料的 app-browser 驗證：原版重現 Ctrl 取消第二列後作用列仍為第二列，以及 Group No 保存後遺失；`8a0e8d66…` 驗證取消第二列後指回第一列、Group No 保存重開、切換身分清選取及關窗、storage 失敗提示；`546c48cc…` 驗證非 DEV 提示、多選禁用單筆操作、刪除確認列出兩個目標並取消、配件窗開啟時背景不在可操作樹、storage 失敗未保存；最終 `3b23e2d4…` 再驗非 DEV 提示、選取回第一列、Group No 保存重開與換身分關窗清選取。以上是各版本指定案例，非完整操作或跨分頁並發驗證。
- 正式表 schema、FunctionKey／資料範圍授權、交易原子性、簽核及 API 尚未完成或驗收；不可因 DEV 測試通過而視為可正式使用。

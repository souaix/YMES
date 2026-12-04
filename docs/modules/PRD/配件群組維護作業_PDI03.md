# PDI03 配件群組維護作業

## 2026-12-04 MESTEST 結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBLPRDACCESSORYGROUP_SUB](../../../database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLPRDACCESSORYGROUP_SUB_metadata.json) 的原生 TABLE DDL 及欄位、約束、索引、trigger、來源字元集字典；有可見 index 者亦取得 INDEX DDL。`TBLWIPEQPSETUPACCESSORY` 可見 index 為零，其他本批表各有一個可見 index；本批無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。
- 配件群組表名由 CP Setup Core 的 SQL 核對；PDI03 的實際部署版本仍需核實，不能把 CP 消費路徑當作已取得 PDI03 原始碼。


## 2026-12-04 MESTEST 既有表 metadata 補查

- 唯讀查詢 MESTEST 可見範圍，已補 [TBLEQPACCESSORYCATEGORY](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEQPACCESSORYCATEGORY_metadata.json) 的欄位與長度語意、constraints、索引、trigger 狀態及來源字元集；沿用既有 table DDL，本次 TABLE DDL 標記 SKIPPED。未讀業務列、未執行 DDL／DML；部署版本一致性與其他行為、授權及交易契約仍待核。下方歷史缺件敘述記錄當時狀態。


- 2026-12-03 家用端 PPK／SSH 對 PostgreSQL `ymes`（system ID `7483802566828922547`）只讀核查：全 schema 找不到 `tblPRDAccessoryGroup`、`tblPRDAccessoryGroup_Sub`、`tblPRDAccessoryRelease` 的同名或去底線等價 relation/type；repo 尚無三表可信 DDL，須公司補同版來源，不可依 IL 欄位推建。`"YMES".tbleqpaccessorycategory`、`tbleqpaccessorytype`、`tbleqpaccessorybasis` 均已存在、owner postgres、`ymes_app` 表 SELECT 均為 false；三者 Oracle source DDL／PG reference 已在 repo，前兩者分別有 0162／0158 migration，切勿重建或重索已交 DDL。正式讀取仍須先核實 Function／資料範圍權限；未讀業務列、未修改遠端。

## 功能與入口

- 功能代碼：`I_ACCGROUPMAINTAIN`；清冊模組：產品資料／封測行業設定；`FunctionKey=PDI03`；主物件目錄記錄 `issuetable=tblPRDAccessoryGroup`、`issueoption=1`。
- WinForms：`frmPRDACCGroupMaintain`，定義／編輯窗 `frmPRDACCGroupMaintainDef`、複製窗 `frmPRDACCGroupMaintainCopy`；另有替代配件窗與搜尋窗。
- DEV 網頁入口：`/YMES/PRD/AccessoryGroups`，從產品資料 → 封測行業設定進入。
- 此頁只使用本機合成資料與 `localStorage`，不呼叫 API、MES Service、Oracle 或 YMES PostgreSQL。

## 來源核對範圍

在 `D:\iMES` 與 `D:\TP-iMes` 搜尋完整路徑及忽略檔案名稱後，未找到 `frmPRDACCGroupMaintain` 專用 `.vb`／Designer 或 `.cs` 原始碼；部署 DLL 則可讀，並以 32 位元 Windows PowerShell 5.1 反射型別、控制項、方法簽章及 IL 字串。這是部署二進位檔的靜態檢查，不等同取得完整原始碼或完整反編譯專案。

已核對的部署檔：

- UI：`D:\iMES\CSiMES\Customer\Production\MES_C_DLL\PD_I_PRD_ACCGroupMaintain.dll`。可見主窗 `frmPRDACCGroupMaintain`、定義窗 `frmPRDACCGroupMaintainDef`、複製窗 `frmPRDACCGroupMaintainCopy`、替代配件窗及搜尋窗；主窗包含 `TreeViewACCGroup`、`iugACCGroup`、群組／配件類型／替代類型查詢欄位、Add／Edit／Delete／Copy／Approve／Substitute 動作。Designer 與原始方法本文未找到。
- Service：`D:\iMES\CSiMES\Customer\Production\MES_S_DLL\wsIC_FT_PKG.dll`，`wsIC_FT_PKG.wsPRD`。
- Core：`D:\iMES\CSiMES\Customer\Production\MES_S_DLL\MEStc_IC_FT_PKG.dll`，`MEStc_IC_FT_PKG.clsPRD`。
- `D:\TP-iMes\iMES_THEIL_TP\Customer\Production` 與 `STD` 也有同名 UI DLL；未找到對應 Form 原始碼。

Service 簽章反射結果：

| 方法 | Service 參數 | 用途（依名稱與 Form 呼叫） |
|---|---|---|
| `LoadACCGroupRelationACCType` | `String` | 依群組／配件類型等條件查關聯 |
| `LoadAccessoryGroup` | `String` | 查配件群組 |
| `LoadAccessoryTypeByGroup` | `String` | 依群組查配件類型 |
| `LoadAccessoryTypeByCategory` | `String` | 依分類查配件類型 |
| `LoadAccessoryRelease` | `String` | 查配件 Release 使用情形 |
| `EditAccessoryGroup` | `String` | 新增或重建群組關聯 |
| `DelAccessoryGroup` | `String` | 刪除群組關聯 |
| `ApproveAccessoryGroup` | `String` | 核准入口；完整簽核實作需再追共用流程 |
| `LoadPRDAccessoryGroup_Sub` | `String` | 查替代配件類型關聯 |
| `AddPRDAccessoryGroup_Sub_Multi` | `String` | 多筆新增替代配件類型 |
| `DelPRDAccessoryGroup_Sub` | `String` | 刪除替代配件類型關聯 |

## 已由 Form／Service／Core DLL 確認的行為

- 主窗 `LoadData` 傳入群組編號、配件類型、替代配件類型及配件分類；Form 另載入配件 Release、群組與配件分類／類型 lookup。
- 定義窗有未選／已選配件清單，支援全選／取消全選；`funBasicCheck` 檢查群組編號及至少一個配件編號。Form 的替代配件動作會阻止已明確指定 `AccessoryNo` 的群組。
- 複製窗提供來源群組與新群組編號。部署 Service 未見獨立 Copy 方法，因此複製後如何重用 Add／Edit 及完整欄位複製需以原始碼或實際部署流程再確認。
- Core IL 查得 `tblPRDAccessoryGroup` 查詢字串；`EditAccessoryGroup` 先依 `ACCGroupNo` 刪除，再插入欄位 `(AccGroupNo, AccessoryType, AccessoryNo, Creator, IssueState, CreateDate)`。`DelAccessoryGroup` 的 IL 可見依 `ACCGroupNo` 刪除。Core IL 不足以證明交易、rollback、併發保護及所有非字串欄位轉換。
- `LoadAccessoryTypeByGroup` 使用 `tblEQPAccessoryType` 與 `tblPRDAccessoryGroup`；`LoadAccessoryTypeByCategory` 使用 `tblEQPAccessoryCategory` 與 `tblEQPAccessoryType`。配件編號清單由 UI 呼叫 EQP `LoadAccessoryBasis`。
- Release 查詢使用 `tblPRDAccessoryRelease`。刪除前 Form 檢查群組是否被 Release 使用；有使用時顯示設備／客戶資訊並詢問是否仍繼續。正式 API 必須在伺服器端重查，不能只依前端警告。
- `tblPRDAccessoryGroup_Sub` IL 可見依群組、配件類型與替代配件類型查詢／刪除，以及多筆新增服務。新增時 Core 會先查既有關聯並使用 `DataFlag`；去重與交易語意需由完整 Core 原始碼再核。
- 清冊的 `issueoption=1`、Form 的核准按鈕與 `ApproveAccessoryGroup` Service 只足以確認存在核准入口；本次沒有找到其完整 Core／共用簽核實作，狀態碼、簽核 job、權限與核准交易仍待同版來源確認。
- `AccessoryCategory`、`Qty` 出現在 Form 欄位／Grid，但觀察到的主表 INSERT 字串沒有這兩欄；它們是否由 lookup 衍生、由其他欄位計算或由另一 writer 儲存，不能只依 IL 字串斷定。

## DEV 畫面與簡化處

- 完成群組樹、主關聯 Grid、群組／類型／替代類型／分類條件、DEV lookup、Add／Edit／Delete／Copy、核准狀態模擬及替代配件多選。
- `AccessoryNo='*'` 用於 DEV 的「全部配件」示意；需由同版 DTO／metadata 確認正式萬用值與匹配語意。
- 刪除警告用固定 DEV Release 使用例模擬；核准只改 localStorage 假資料，不呼叫簽核服務。複製只複製合成資料。
- DEV 狀態標籤的 `IssueState` 0／1 僅為畫面用示意，正式狀態碼與簽核流程待補來源。

## Oracle DDL 與家用端 API／schema handoff

Repo 搜尋只有功能選單 seed 提及 `tblPRDAccessoryGroup`；沒有 `tblPRDAccessoryGroup`、`tblPRDAccessoryGroup_Sub`、`tblPRDAccessoryRelease` 及 EQP lookup 表的可信 Oracle CREATE／完整欄位 metadata。公司桌機上的受保護 Oracle profile 不存在，本次未連 MESTEST、未讀業務資料；沒有依 SELECT／INSERT 字串推測 CREATE-only SQL。

家用端需先比對同版 Oracle DDL／metadata 與 YMES live schema、migrations、writers，再決定 CREATE-only 變更。建議正式功能分為：

1. 以登入者 FunctionKey 權限保護群組查詢及分頁；查詢條件採參數化的群組編號、配件類型、替代類型及分類。
2. 透過可信 EQP master lookup 回傳分類、類型及可選配件編號；核實 `*`、Qty 與分類欄位的來源／儲存方式。
3. Add／Edit 對群組關聯使用交易、併發檢查及完整輸入驗證；Core 觀察到先按群組刪除再插入，需先確認真正 transaction helper，避免部分刪除。
4. Delete 在 server 端重新檢查 Release 引用，回傳設備／客戶摘要；再由產品決定允許強制刪除、阻擋或改走停用。確認替代關聯是否要一起刪除，避免孤兒或重用群組編號時錯誤帶回舊資料。
5. Approve 需接既有 Issue workflow，檢查登入者權限、簽核狀態與競態；不能以本頁 DEV 的 0／1 狀態更新取代正式簽核。
6. 替代關聯 API 支援多筆新增／指定刪除，限制只適用於全配件群組，並在 server 端再驗證群組內容及重複項。

公司端未連 PostgreSQL、未建立 schema／migration、未實作正式 API 或部署。完成靜態檢閱與 `git diff --check`；未執行 build、test 或 browser。

## 家用端 DEV 安全修正與隔離測試（2026-12-03）

元件 SHA-256 `b487ecee6b03591ebf857a58e9eed522b6bf2dd6d81e1223007ecb3c6fbcdd59`，App 已傳入登入者識別。預覽限定在 DEV 建置及有登入者時顯示；切換身分或環境會關閉視窗並清除查詢及選取。明細修改與替代配件設定須明確選取一筆，查詢草稿變動清掉舊選取；群組操作以可見樹狀群組為對象。儲存先核對原 DEV 資料並成功寫入 localStorage，才更新畫面；編輯／複製及確認操作核對來源快照。複製畫面標示整個群組的關聯筆數，DEV 版不複製替代關聯；既有明細的數量、建立者和狀態不因未變更的編輯而重設。

DEV 保守規則：群組仍有替代配件時，禁止改成指定配件或直接刪除群組，須先移除替代關聯；此為避免示意資料不一致，原生刪除與交易規則仍待來源核實。localStorage 為同瀏覽器共用假資料，切換帳號清畫面狀態但不隔離資料；先檢查再寫入並非跨分頁原子交易。

單元件 vue-tsc、單元件 Vite production build 及獨立靜態複審通過；這不等於完整 App 的建置或正式功能驗證。隔離 app-browser 以真 Vue 元件、合成資料及封鎖 API 實測：選取 002 明細後 Ctrl 取消，修改停用；001 有替代關聯時刪除群組或改成指定配件均提示先移除；開窗切換 QA 身分會關窗；模擬 storage 寫入失敗顯示未保存；非 DEV 僅顯示 API 未接線；移除 001 的替代關聯後可複製整個群組並看到新群組。測試資料已重置；正式 API、權限、跨分頁競態及其他 CRUD 分支未在此測試。

# PDI03 配件群組維護作業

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

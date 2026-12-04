# SYS SS202「MES參數」公司端復刻規格與家用端 handoff

## 2026-12-04 指標／參數結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBLSYSMESPARAMETERSQLCMD](../../../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLSYSMESPARAMETERSQLCMD_metadata.json)、[TBLSYSMESPARAMETERSQLCMDMAP](../../../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLSYSMESPARAMETERSQLCMDMAP_metadata.json) 的原生 TABLE DDL、欄位、約束、索引、trigger 與來源字元集字典；`TBLEKBKPILOG` 可見 index 為零，其他本批表各 1 個並取得 INDEX DDL；均無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線、目標 catalog／migration／權限及業務契約仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。
- 任意 SQL 設定執行的身份、授權和管制契約仍待核；本次只查結構，未讀取或執行設定 SQL。


## 2026-12-03 隔離主表唯讀候選

- `tests/isolated/ss202-parameter-read` 提供未註冊的主表清單 handler、固定 16 欄參數化 SELECT 及唯讀 transaction；缺 actor／gate／source 時 fail closed。只把 TableName／FieldName／Condition／FunctionName 作資料，沒有執行 SQLCMD 或設定中的字串。四狀態、ParameterNo 字面搜尋、ParameterClass／ParameterNo 排序及有界分頁的細節仍需核正式 UI／來源契約；欄位可能含內部設定，正式可見範圍須先授權。
- 假 source／gate 27 項與 disposable PostgreSQL 14.25／Npgsql 真 SQL 合成資料 12 項通過，包含 NULL、數字／日期、字面搜尋、狀態、排序分頁及撤銷測試 SELECT；詳細範圍見兩套測試 README。隔離叢集 ID `7714862251705808504` 已核身分、路徑、DB／port 後停止，資料及一次性憑證已清，15576 無 listener。
- 未接正式路由、資料庫或正式授權；fake gate 不代表 SS202 Function 權限、列／欄可見範圍或真登入。SQLCMD／mapping 缺可信 DDL，CRUD、動態值預覽、簽核、HTTP、跨頁並發、非 C locale 及效能仍待完成；不可將本候選視為正式 API 或變更現有 QC 共用表與權限。

## 家用端 PostgreSQL 唯讀盤點（2026-12-02）

家用端 PPK／SSH 在 `ymes`／5432／system identifier `7483802566828922547` 執行 `BEGIN READ ONLY` 查全 schema catalog，未讀業務列或修改遠端。`"YMES".tblsysmesparameter` 已存在、owner postgres、16 欄；型別／nullable／default／PK `(parameterno)` 與 `database/reference/mestest_qc_factor_maintain_create.sql` 一致，僅 PK index、無 catalog FK／user trigger。`ymes_app` 有 table SELECT、無 table INSERT／UPDATE／DELETE，但有 `parameterno` **column UPDATE**，不能稱為完全無寫權限；該權限及既有 QC 依賴應保留，未在本次修改。

`TBLSYSMESPARAMETERSQLCMD` 與 `TBLSYSMESPARAMETERSQLCMDMAP` 全 schema 均無同名或去底線別名 relation，repo 未找到可信同版 DDL；需公司補部署版 Oracle DDL／dictionary、SQLCMD 排序／綁定與執行授權語意，不依 UI 欄位猜建表。MESParameter 已有 source DDL／CREATE-only，不重索或重建；實際正式執行 SQL 必須受控，不直接執行任意設定字串。

更新：2026-12-02
FunctionKey：`SS202` · FunctionNo：`MES PARAMETER` · Form：`frmMesParameter` · Assembly：`SS_MesParameter.dll` · Menu module：`SYS`

## 交付範圍

- 已完成 `function:SYS:MES PARAMETER` Vue DEV 假資料畫面：四狀態清單、ParameterNo 搜尋、Add／Edit／Copy、批次 Delete／停用、Approve 路徑示意、Table 值預覽，以及 SPC SQLCMD 維護／排序／對應／測試提示。
- 每個按鈕只改目前頁面的合成資料；沒有呼叫舊 Service、執行動態 SQL、讀取業務列或連 YMES PostgreSQL。SQLCMD「測試」只顯示本機假結果提示。
- 沿用 repo 既有 `TBLSYSMESPARAMETER` MESTEST DDL 與 PostgreSQL CREATE-only 參考；未新增重複 CREATE。SQLCMD 命令／對應表沒有可信 DDL，未猜欄位或建立 CREATE。桌機的受保護 Oracle profile attachment 不存在，這次未即時查詢 MESTEST。
- 沒有編譯、測試或開啟瀏覽器；交付前只做文件、程式碼靜態檢閱與 `git diff --check`。

## 核對來源

### WinForms

- `D:\iMES\CSiMES\STD\MESWin\SYS\SS_MesParameter\frmMesParameter.vb`：主清單、狀態切換、CRUD／核准／預覽、SPC DataSource 入口；Designer 控制項在同檔 `InitializeComponent`。
- 同目錄 `frmMesParameterDef.vb`：參數新增／修改／複製定義表單，`InitializeComponent` inline。
- 同目錄 `frmMesParameterSQLCMDMap.vb`：SQLCMD 命令清單與 Parameter 對應清單、測試、順序與儲存。
- 同目錄 `frmMesParameterSQLCMDMapDef.vb`：SQLCMDID／SQLFieldName／SQL Command 編輯表單，Designer inline。
- Form／Def 主流程位置：`frmMesParameter.vb:213–260,265–339,341–505,517–750,759–910`；`frmMesParameterDef.vb:89–478,489–674,812–1013`。SQLCMD 對應主流程在 `frmMesParameterSQLCMDMap.vb:350–1050`；命令 Def 在 `frmMesParameterSQLCMDMapDef.vb:54–404`。

### Service 與 Core

- `D:\iMES\CSiMES\STD\MESws_STD\wsSTD\wsSYS\wsSYS.cs`：`LoadMesParameter` (1087)、`LoadMesParameterRef` (1185)、`AddMesParameter` (1270)、`EditMesParameter` (1456)、`DelMesParameter` (1638)、`ApproveMesParameter` (1730)、`LoadMESParameterFunction` (1891)、`LoadMesParameterValue` (1954)；SQLCMD 命令與對應方法位於 15579–16146。
- `D:\iMES\CSiMES\STD\MESkc\kcSYS\clsSYSMesParameter.cs`：`Add/Edit/Del/LoadMesParameter` (101/265/425/468)、`LoadMesParameterRef` (727)、`LoadMesParameterValue` (872)、SQLCMD methods (1011–1688)。
- 舊 Core 直接以 SQL 字串組成查詢／DML。`LoadMesParameterRef` 依參數定義取 TableName、Condition、FieldName 再組查詢；SQLCMD 對應的 Test／Value 方法會把已維護的 SQLCMD 送往 Service 執行。

## 舊版畫面與規則

### 主清單

- 初始載入全量後預選 Unfrozen；搜尋欄只有 `ParameterNo`。Grid 依 `ParameterClass, ParameterNo` 排序；顯示 ParameterNo、ParameterName、ParameterClass、ParameterType、TableName、FieldName、Condition、FunctionName、Description、Creator／CreateDate、Reviser／ReviseDate；IssueState 與 DataStamp 為隱藏欄。
- `ParameterClass`: `0=MES`, `1=SPC`。`ParameterType`: `0=Table`, `1=Function`, `2=None`。IssueState: `0=Unfrozen`, `1=Pending`, `2=Active`, `-1=Unused`。
- Add 建立 Unfrozen；Edit 僅接受 Unfrozen 且 ParameterNo 鎖定；Copy 帶入欄位但新增一個 Unfrozen key。MES 不允許 None，SPC 可選 None。
- Delete 對狀態 0／-1 呼叫刪除；Active(2) 轉成 Unused(-1)；Pending(1) 不處理。舊畫面逐筆送 Service，家用端需明確定義部分成功及交易結果。
- Approve 只處理 Unfrozen。沒有 Issue Job／無明細時直接轉 Active(2)；有簽核明細時先建立簽核工作，再轉 Pending(1)；簽核完成轉 Active，退回轉回 Unfrozen。舊 Service 會記錄 EventLog，送簽核另寄第一關通知。
- View 對 Table 參數載入參考值；Function 型態在主畫面停用 View；None 沒有可檢視值。DataSource 入口只在 SPC 類列啟用。

### 定義表單

- ParameterNo 必填、去前後空白、不可含空白；舊程式要求字母開頭且字母／數字／底線組成。ParameterName 必填。
- Table 型態需 TableName 與 FieldName；ParameterNo 不可等於 FieldName。ShowName 啟用時必填逗號分隔欄位，不可等於 FieldName 或 `IssueState`。Function 型態需選 FunctionName。
- Edit request 帶 IssueState 與 DataStamp。Table／Function／None 會清除非該型態使用的欄位；Form 依型態和 ParameterClass 切換輸入區。
- `TBLSYSMESPARAMETER` 同版 DDL 的長度：ParameterNo 30、ParameterName 50、TableName／FieldName／Condition／FunctionName 50、Description 255、ShowName 50；DataStamp 數值預設 0。舊 Form 控制項如未設定 MaxLength，不能放寬資料庫欄位上限。

### SPC DataSource

- 可新增、修改、複製、刪除 SQLCMD；欄位為 SQLCMDID、SQLFieldName、SQLCMD；舊 Designer 將 SQLCMDID 限制 30 字、SQL Command 限制 500 字，兩個必填欄位及命令內容需非空。
- 左右清單將可用 SQLCMD 加入或移除該 Parameter 的有序對應；MoveUp／MoveDown 改順序；儲存送 `ParameterNo + SQLCMDID list`。
- 舊「測試」會呼叫 `LoadMesParameterValueBySQLCMD` 在 Service 執行 SQLCMD，可能讀取資料；DEV 僅提示本機合成值，完全不執行 SQL。

## DDL／metadata 證據

- `database/reference/mestest_qc_factor_maintain_source_ddl.sql` 有 `MESTEST.TBLSYSMESPARAMETER` 完整 CREATE、欄位長度、NOT NULL／DEFAULT、ParameterNo PK、唯一索引與 constraints 記錄。
- `database/reference/mestest_qc_factor_maintain_create.sql` 已有對應的 `YMES.tblsysmesparameter` CREATE-only 轉寫；本次不複製另一份 CREATE。該檔亦包含 QC 因子模組的其他表，不應因 SS202 引用而全部套用。
- Core 另寫 `TBLSYSMESPARAMETERSQLCMD` 與 `TBLSYSMESPARAMETERSQLCMDMAP`；repo 沒有查到它們的原生 DDL／metadata／CREATE-only。需要家用端先讀 live PostgreSQL catalog/migrations，並待有可用受保護 Oracle profile 後補查同版 MESTEST metadata。`SS202` 的主表之外，不推定資料來源表的型別、PK、FK、index、trigger 或長度。
- 本桌機已知的 protected attachment profile 路徑不存在；未用文件猜連線資訊、未連 Oracle／PostgreSQL。

## 家用端 API／schema handoff

1. Pull 此提交後，讀 PostgreSQL live schema、migration、owner、PK／index／constraint／trigger、`ymes_app` 權限，確認主表與兩張 SQLCMD 關聯表的實際部署版本。主表優先核對既有 CREATE-only reference；若已存在則不重建、不覆蓋或重置資料。
2. 對 SQLCMD／mapping 表取得同版原生 DDL 或可信 catalog metadata，再決定必要欄位與 CREATE-only／migration；桌機沒有依據定義這兩張表的 schema。
3. API 建議將主表清單、定義 CRUD、狀態核准、SQLCMD 目錄、Parameter-SQLCMD 有序對應分成清楚端點／命令。所有 actor、Creator／Reviser、簽核權限與 Issue Job 來源由已驗證 session／伺服器端取得；不接受 client 決定核准路徑或任意 IssueState。
4. DataStamp CAS／唯一 key、IssueState 狀態機、SQLCMD map replace/order、Delete／退役、Approve／簽核工作／稽核需明確交易邊界。舊版有逐筆／分段呼叫；正式 API 不應讓半套更新回報成功。
5. 參數化一般欄位；TableName／FieldName／Condition／FunctionName／SQLCMD 必須由伺服器端管理及白名單驗證。不可把 client 輸入直接拼進 SQL；不得提供會執行使用者可編輯任意 SQL 的 Test endpoint。若正式需求必須保留 SQLCMD，改為具名伺服器端查詢模板、最小唯讀資料庫權限、輸入參數 allowlist、結果欄位／列數上限、timeout 與 audit，並獨立做威脅檢視。
6. Dynamic value preview 只回傳參數定義允許的值欄位與授權範圍；不能將 Web Form 傳入的 `AdditionalXml` 當可執行 where clause。審查 `ShowName` 額外欄位與 SPC consumer 的實際用途及相容性。
7. 覆核舊 Service 的 `ApproveMesParameter` IssueManagement workflow transaction／mail side effect、`LoadMESParameterFunction` 目錄來源、SQLCMD 欄位映射及 active／pending delete 規則；以同版部署 source 為準。

## DEV 頁面

- Vue：`web/src/components/MesParameterDevPreview.vue`；路由鍵 `function:SYS:MES PARAMETER` 在 `web/src/App.vue`。
- Fixture 顯示四狀態，支援依來源規則模擬 CRUD／核准／刪除和多選；有序 SPC DataSource editor、ShowName 與 Table／Function／None 型態條件表單、參數值預覽與本機操作紀錄。
- 函式目錄、參數值、SQLCMD 目錄及 Issue Job 是明示的 DEV fixtures。所有更新隨頁面重載消失。

## 家用端 DEV 閘門候選（2026-12-02）

- App 傳入開發區旗標與登入識別，元件另要求 `import.meta.env.DEV`；非開發區顯示不可用。切離或切換使用者時同步重置合成資料、選取、草稿與視窗。
- 六元件局部 `vue-tsc --noEmit` 通過；本頁候選 SHA-256：`c30eaa96c195c1a1a62f9ea2abeb3feeec0602bdab1c6eb9cdc8a3ea9c2a9fcc`。尚待獨立靜態複審與隔離 app-browser 操作驗證。
- 本次僅調整 DEV 閘門與重置，既有業務操作與權限未完整驗收；未連正式 API／資料庫，未部署。

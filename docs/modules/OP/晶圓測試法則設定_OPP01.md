# 晶圓測試法則設定（P_OP RULE BASIS_CP）

## 2026-12-04 CP 來源與 MESTEST 補查

- 先前缺件的 [TBL_CPDEFAULTRULEBASIS](../../../database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBL_CPDEFAULTRULEBASIS_metadata.json) 與 [TBL_CPOPCONTROLRULE](../../../database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBL_CPOPCONTROLRULE_metadata.json) 均在 `MESTEST` 指定 owner 的可見範圍取得原生 TABLE／INDEX DDL 與欄位、約束、索引、trigger、字元集字典；兩表均可見一個索引、零個 trigger／FK。此為測試環境快照，與實際部署是否同版仍待核對。
- 直接來源為 `D:\iMES\CSiMES\IC_CP_PKG\MEStc_IC_CP_PKG\tcOP\clsOpBasis.cs` 的 `ShowCPDefaultRuleBasis` 查詢與 `LoadCPOPControlRule` 查詢／新增／刪除；同目錄套件的 `wsIC_CP_PKG\wsOP\wsOP.cs` 與 `frmOPControlRule_CP`／`frmOPControlRuleDef_CP` 對應呼叫。先前僅搜尋 `STD`／`Customer/Production` 的缺件記錄未涵蓋此根層套件。
- 公司端僅查結構、不讀業務列；家用端仍須先核對目標 catalog、既有 migration／權限及資料庫版本，不能直接執行 Oracle DDL 或推定交易／授權規則。

## 2026-12-04 MESTEST 第三批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBL_CPOPCONTROLRULECONDITION](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPOPCONTROLRULECONDITION_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 功能識別

| 項目 | 內容 |
| --- | --- |
| FunctionNo / FunctionKey | P_OP RULE BASIS_CP / OPP01 |
| 分類／Form／ExecutionFile | 行業包 / frmOPControlRule_CP / OP_P_CONTROLRULE.DLL |
| Vue DEV 頁 | web/src/components/CpOperationRuleMaster.vue，選單路徑 OP → 行業包，URL /YMES/OP/CPControlRules |
| 共用主表 | MESTEST.TBLOPCONTROLRULE；沿用 OP101 已取得的原生 DDL 和 CREATE-only reference |
| CP 擴充表 | TBL_CPOPCONTROLRULE、TBL_CPOPCONTROLRULECONDITION |
| 事件基礎 lookup | TBL_CPDEFAULTRULEBASIS |
| 公司端狀態 | WinForms／Service／Core 原始碼已核對；Vue DEV 假資料、規格與家用端 handoff 完成 |

## WinForms、Service、Core 證據

本次讀取 D:\iMES\CSiMES 中的同版來源：

- WinForms 主 Form 與 inline Designer：IC_CP_PKG\MESWin_IC_CP_PKG\OP\OP_P_ControlRule\frmOPControlRule_CP.vb
- 定義 Form 與 inline Designer：IC_CP_PKG\MESWin_IC_CP_PKG\OP\OP_P_ControlRule\frmOPControlRuleDef_CP.vb
- Service：IC_CP_PKG\wsIC_CP_PKG\wsOP\wsOP.cs
- Core：IC_CP_PKG\MEStc_IC_CP_PKG\tcOP\clsOpBasis.cs

### 主清單

- frmOPControlRule_CP_Load 建立 RuleType 的 Lot／Component value list，呼叫 IC_CP_PKG.wsOP.LoadCPOPControlRule 後在 client-side 以 RuleClass = 1 篩選 CP 規則。
- 清單欄位為 RuleNo、RuleName、RuleType、DefineType、RuleScript、RuleMode、RuleModeQty、Description、Creator、CreateDate、SendMail、HoldDispGroup；DefineType／RuleMode 標籤由共用 value-list provider 取得。
- 主 Form 載入全部 CP 規則，沒有獨立 RuleNo 搜尋欄；DEV 加上的 RuleNo 篩選是本機操作便利項，不宣稱為來源畫面行為。
- Add、Edit、Copy 開啟 frmOPControlRuleDef_CP，DefMode 分別是 0／1／2；Edit 的 RuleNo 唯讀。Delete 支援多選，逐筆呼叫 DelCPOPControlRule，遇到第一個錯誤就停止；先前成功的刪除不會由主 Form 還原。
- 定義 Form 的 Apply 儲存後保留視窗，Confirm 儲存後關閉。Edit 的 General Rule 會載入已存條件；Copy 會載入來源條件再以新 RuleNo 新增。

### 定義與驗證

- DefineType 0 為 General Rule，1 為 Rule Script。RuleNo、RuleName 必填；Rule Script 文字必填；SendMail=1 時 HoldDispGroup 必填。
- General Rule 由 LoadCPDefaultRuleBasis 取得事件基礎。funCreateNodes 將 DefRuleID = RefRuleID 當事件根節點，依 Rule ID 第二碼分 Lot／Component／Continuous／Accumulator 類別；其下列出 RefRuleID 指向根節點的條件。
- 根節點為單選，條件為可複選。funCheckData 要求至少選一個事件根節點；有資料值替換占位符的已選條件必須完成值輸入。
- funReplaceScriptText 使用根節點 RuleScript 作模板，以條件 RuleReplaceString 取代 DataValue；RULEMODEQTY 會帶入 RuleModeQty。RuleType 3／4 分別導出 Continuous／Accumulator mode。
- Rule Script 模式可選 Lot、Component、Continuous、Accumulator。Form 寫入的 RuleType／RuleMode 對應為 Lot (0,0)、Component (1,0)、Continuous (1,1)、Accumulator (1,2)；後兩種數量須大於 0。
- btnApply_Click 呼叫 Add／Update 後不關閉；btnConfirm_Click 在預設管理模式呼叫同一組 Add／Update 並關閉。共用定義 Form 另有 CP_OPNew／Edit、CP_PRDNew／Edit 分支，改呼叫作業站或產品規則指派 Service；本 OPP01 主清單不走那些 contextual 分支。

### Service／Core 資料流

| 動作 | Service | Core 證據 |
| --- | --- | --- |
| 載入事件基礎 | LoadCPDefaultRuleBasis | ShowCPDefaultRuleBasis 執行 select * from tbl_CPDefaultRuleBasis where DefRuleID is not null，支援 DefRuleID、RefRuleID、AlertDBType、RuleType 篩選 |
| 載入 CP 法則 | LoadCPOPControlRule | tbl_CPOPControlRule CP JOIN tblOPControlRule BS ON CP.RuleNo = BS.RuleNo，回傳 CP.RuleSource、CP.DefineType 與共用主表欄位；WinForms 再篩 RuleClass=1 |
| 載入條件 | LoadCPOPControlRuleCondition | 從 tbl_CPOPControlRuleCondition 讀取，可依 RuleNo 限定 |
| 新增 | AddOPControlRule_CP | 一次建立 tblOPControlRule、tbl_CPOPControlRule、condition rows；條件 payload 使用 DefRuleID、ItemNo、CondValue |
| 修改 | UpdOPControlRule_CP | 先把 DelCPOPControlRule 的刪除 SQL 加入同一 Collection，再把新增三類資料 SQL 加入 Collection，最後交給 ExecuteSQLNoneQuery_UPD 執行 |
| 刪除 | DelCPOPControlRule | 依序刪除 tblOPControlRule、tbl_CPOPControlRule、tbl_CPOPControlRuleCondition 的 RuleNo 資料 |

來源值得家用端核對的細節：

- AddOPControlRule_CP 在加入 CP 主表 RuleSource 欄位時使用 Description != defString 作條件，而非檢查 RuleSource 本身；Description 留白時可能不寫 RuleSource。
- UpdOPControlRule_CP 收到 CreateDate，但呼叫 AddOPControlRule_CP 時未傳 CreateDate，後者會套用預設的目前時間。需確認正式舊系統是否因此重設建立日期，API 更新不應自行複製這個疑似缺陷。
- 多表 SQL 透過同一個 ExecuteSQLNoneQuery_UPD 呼叫送出；本次未追通共用 helper 的 rollback／transaction 實作，也沒有 FK／trigger metadata，家用端需先確認其原子性。
- Service 在指定 RuleNo 時以 LIKE '值' 組字串；OPP01 主清單呼叫不帶 RuleNo，主 Form 載入後過濾 RuleClass。新 API 應使用參數化等值查詢，不能照搬字串拼接。

## DDL 與 Oracle metadata

- 共用 TBLOPCONTROLRULE 的 Oracle DDL、PK 與 PostgreSQL CREATE-only 參考沿用 OP101 的 database/reference/mestest_op101_control_rule_source_ddl.sql 和 database/reference/mestest_op101_control_rule_create.sql，不重建共用主表。
- TBL_CPOPCONTROLRULE、TBL_CPOPCONTROLRULECONDITION、TBL_CPDEFAULTRULEBASIS 的可信同版 Oracle DDL／完整 metadata 在 repo 未找到。桌機沒有可用的受保護 Oracle profile；未連 MESTEST、未讀業務列，未以 INSERT／SELECT 欄位推測 CREATE SQL。
- 取得設定後應只用 PowerShell 5.1 + Oracle.ManagedDataAccess 查 DBMS_METADATA、欄位型別／長度／nullable／default、PK／UK／FK、index、trigger；在此之前不新增這三張表的 PostgreSQL CREATE。

## Vue DEV 復刻

- 新增 /YMES/OP/CPControlRules 選單頁，與 PDP03「產品晶圓法則管制管理」分開。
- 提供 RuleNo 篩選、Add／Edit／Copy／多選 Delete、雙擊列編輯；清單呈現來源確認的 12 個欄位。
- 定義視窗提供 General Rule／Rule Script、事件根節點單選、條件複選及值編輯、Lot／Component／Continuous／Accumulator、SendMail／HoldDispGroup。
- localStorage key 為 ymes:dev:cp-operation-control-rule-master:v1。頁面中的 Default Rule Basis ID、事件、群組、規則與腳本文字全為明確標示的 DEV 合成樣本，不宣稱等同 MESTEST 內容或實際可執行 RuleScript。
- General Rule 的動態 DataSource／AlertDBType 查詢、SourceTextCol／SourceValueCol 顯示值轉換、特殊 HTML editor 及部署事件內容未復刻；DEV 僅用簡單文字欄編輯合成條件，待取得同版基礎資料與原始欄位 metadata 再補。
- 頁面不呼叫 API，不連 Oracle／PostgreSQL；正式模式顯示 DEV 限定說明。

## 家用端 API／schema handoff

家用端先核對 YMES 現有 shared rule schema／migration、寫入者、權限與 Oracle 同版 metadata，再決定新增的 CREATE-only migration；不要建立重複的 tblopcontrolrule。建議 API 契約：

| 方法 | 路徑 | 契約 |
| --- | --- | --- |
| GET | /api/cp-operation-control-rules?ruleNo= | 回傳 RuleClass=1 的 CP rule，join 共用 RuleNo，支援 RuleNo 等值查詢及穩定排序 |
| GET | /api/cp-operation-control-rules/{ruleNo}/conditions | 回傳 DefRuleID、ItemNo、CondValue；排序及唯一鍵待 DDL 核對 |
| GET | /api/cp-operation-control-rules/default-rule-basis | 支援 DefRuleID、RefRuleID、AlertDBType、RuleType；欄位以原生 metadata／Service DataSet schema 確認 |
| POST | /api/cp-operation-control-rules | 建立共用主表、CP extension、conditions；伺服器設定 RuleClass=1、Creator／CreateDate，維持 RuleNo 唯一 |
| PUT | /api/cp-operation-control-rules/{ruleNo} | 對三類資料以單一交易更新；採 expected DataStamp 或其他已核實的併發控制，不使用先刪後新增造成可見空窗 |
| DELETE | /api/cp-operation-control-rules/{ruleNo} | 核實引用與外鍵後，以單一交易刪除共用主表、CP extension、condition rows；回傳明確衝突／部分失敗結果 |

正式 DTO 請保留 RuleNo、RuleName、RuleScript、RuleClass、RuleType、DefineType、RuleMode、RuleModeQty、RuleSource、Description、SendMail、HoldDispGroup 及條件明細；Creator／CreateDate 由 server identity 管理。General Rule 的 RuleScript 由經核對的 Default Rule Basis 產生，只保存，不執行。另確認資料表 RuleSource 的 legacy 寫入條件、Update 是否保留 CreateDate、Delete／Update transaction rollback 及主清單多筆刪除的部分成功語意。


## 家用端 DEV 操作與 catalog 核對（2026-12-03）

家用端修正 DEV 可見選取與作用列一致、篩選後不保留隱藏選取、多選禁止單筆修改／複製；刪除使用列明對象的確認視窗並在保存前核對快照。切換 DEV 或使用者時同步關閉表單與確認並清選取；視窗開啟時背景不可操作。localStorage 寫入成功才更新畫面，避免寫入失敗顯示假成功；同步 check-then-set 並非跨分頁原子 CAS，不能保證同時寫入不覆蓋。

`CpOperationRuleMaster.vue` 最終 SHA-256 `2709c10cc14a8c4f27246d6a4572e8dc0ed33fc23b6dabea9fe404c88ec71efa`，局部 vue-tsc、獨立靜態複審及隔離真 Vue app-browser 指定情境通過：多選後取消第二列再修改第一列；切換使用者／DEV 關窗；Script Continuous 數量 1.5 拒絕、7 可保存；General Continuous 數量 abc／0 拒絕；模擬 storage 寫入失敗保留原清單；兩筆刪除確認目標、取消與確認；篩選清除後舊選取不復活。數值 1–99 整數為 DEV 合成規則與共用數值欄位界線，不宣稱完整原生商業規則；測試使用本機假資料及禁網 host，未驗正式 API／登入／Function ACL。

家用端以 PPK／SSH 唯讀核對指定 `ymes` PostgreSQL 叢集全部非系統 schema 的 `pg_class`／`pg_type`：`TBL_CPOPCONTROLRULE`、`TBL_CPOPCONTROLRULECONDITION`、`TBL_CPDEFAULTRULEBASIS` 的同名與去底線等價 relation/type 均未見；未讀業務列、未修改遠端、不涵蓋外部資料庫。三表可信來源 DDL 與 metadata 已列公司待辦，取得前不從程式推測建表。

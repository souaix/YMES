# SC101 SPC 量測數據收集（SPC ONLINE CONTROL）

## 2026-12-04 後續共用表結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBLWIPCONT_QCITEM](../../../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_QCITEM_metadata.json)、[TBLWIPCONT_SAMPLECOMPONENT](../../../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_SAMPLECOMPONENT_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger、來源字元集字典；`TBLWIPCONT_QCITEM` 有 2 個可見 index，其餘本批表各 1 個，均無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線、目標 catalog／migration／權限及業務契約仍待核；舊缺件敘述反映當時狀態。不據快照猜建或直接執行正式 schema。


## 2026-12-04 MESTEST 指定範圍 metadata 補查

- 以下僅為 MESTEST 可見範圍中各連結標示的查詢項目；未讀業務列，未執行 DDL／DML，本批未取 table DDL。部署版一致性及未列出的結構、行為、交易和授權契約仍待核；歷史缺件敘述記錄當時狀態。
- `TBLSPCATTBASISLOG`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCATTBASISLOG_columns_metadata.json)。
- `TBLSPCATTDETAILLOG`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCATTDETAILLOG_columns_metadata.json)。
- `TBLSPCVARDETAILLOG`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARDETAILLOG_columns_metadata.json)。
- `TBLSPCVARDETAILONLINE`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARDETAILONLINE_columns_metadata.json)。
- `TBLSPCVARFACTORLOG`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARFACTORLOG_columns_metadata.json)。
- `TBLSPCVARFACTORONLINE`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARFACTORONLINE_columns_metadata.json)。
- `TBLSPCVARLIMITCONTENT`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARLIMITCONTENT_columns_metadata.json)。
- `TBLSPCVARSTATISTICLOG`：[欄位長度／字元集](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARSTATISTICLOG_columns_metadata.json)。


## 2026-12-04 MESTEST 第三批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLSPCUSERFACTORVALUE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCUSERFACTORVALUE_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 選單與來源

- 選單識別：Module `SPC`、FunctionNo `SPC ONLIE CONTROL`（來源清冊原拼字）、FunctionKey `SC101`、Form `frmSPCOnlineControl`、ExecutionFile `SC_OnlineControl_THEIL_BU1.dll`，分類 `SPC CONTROL`。
- 主表單與內嵌 Designer：`D:\iMES\CSiMES\Customer\Production\MESWin\SPC\SC_OnlineControl_THEIL_BU1\frmSPCOnlineControl.vb`。另核對標準版 `STD\MESWin\SPC\SC_OnlineControl\frmSPCOnlineControl.vb`，此清冊項目執行 Customer `THEIL_BU1` 版。
- 收集子表單：計量 `Customer\Production\MESWin\SPC\SC_Var_MeasureData_THEIL_BU1\frmVar_MeasureData_THEIL_BU1.vb`；計數 `Customer\Production\MESWin\SPC\SC_Att_OnlineControlMeasureData_THEIL_BU1\frmAtt_OnlineControlMeasureData_THEIL_BU1.vb`；有元件的計量群組另走 `STD\MESWin\SPC\SC_Var_OnlineControlMeasureDataWaferGroup\frmVar_OnlineControlMeasureDataWaferGroup.vb`。
- Service：Customer `MESws_STD\wsSTD\wsSPC\wsSPC.cs` 的 `UpdVar_TestValue_LinkName`、`UpdAtt_TestValue`、`LoadFactorValue`、`GetSerialNo`；另依主表單使用 `wsOP`、`wsQC`、`wsWIP`、`wsPRD`、`wsSYS` 的作業站／品管項目／Lot／抽樣計畫／參數／要因 lookup。
- Core：`STD\MESkc\kcSPC\clsSPC.cs` 的 `UpdVar_TestValue`、`UpdAtt_TestValue`、`UpdVar_LotData`、`UpdAtt_LotData`、`InitSPCSerial`；Lot／ERP／儀器控制另涉及 `clsLot`、`tcSPC` 與 Customer 分支。

## WinForms 流程

- Form 可由 WIP、QCL、QC/IQC/IPQC/OQC/FQC 或 ERP 呼叫並帶入 `SenderName`、OP、Lot、QCItem、QCItemType、PopulationQty、LotStamp、QC Form 狀態等上下文；不同呼叫端會限制欄位或在完成後回寫／關閉。獨立入口需選有 SPC 權限的 OP，`funCheckUserSPCOPPriv` 由 `wsSPC.ChkUserSPCOPPriv` 檢核。
- 品管類型包括計數（0）、計量（1）、計量群組（2）、群組減項（4），並支援計數群組依序收集、重檢批、批號母體數及有 Component／Wafer 的抽樣。OP、QCItem 依 `IssueState=2` 與 OP 綁定查找；群組／減項需另外讀取成員／扣除資料。
- 收集要因來自 QCItem Factor 與參數設定，控制項依要因種類動態建立；可帶入 lot、產品／ERP、使用者之前輸入的要因及機連條件。批號有效性、LotStamp、群組共用抽樣計畫、依 Factor 切換的抽樣計畫與複檢次數會改變查詢／驗證結果。
- `btnConfirm1` 驗證 QCItem、Lot、要因、抽樣數與抽樣計畫，載入 QC／產品參數、Wafer 欄位及轉換抽樣歷程，準備收集資料。`btnConfirm` 依計數／計量、Component、群組與 QCItem 特別設定反射載入不同 DLL 表單，再把資料集與 Lot／QC Form 上下文傳入。
- 計量子表單包含逐筆量測輸入、限值／管制圖判定、公式與要因計算、RS232／檢測儀器讀取及匯入；計數子表單含 Sample/Good/Scrap/Defect 數、錯誤原因／Area、抽樣規則及部分 IQC 檔案／FTP 流程。計量儲存走 `UpdVar_TestValue_LinkName`（900,000ms timeout），計數走 `UpdAtt_TestValue`；Core 會產生 SPC Serial、因子／量測明細、統計／判定及歷程，後續可能更新 WIP QC Item／Sample Component、Lot 結果、ERF 與檢驗單／ERP。
- 群組可建立多筆關聯 SPC Serial；群組順序、Group Deduction、Union ERF、Plan Change、Wafer/Component、短期管制、儀器與客製 DLL 會改變結果。這些是連動交易，不可把「送出一筆量測」簡化成單一資料表 INSERT。

## Vue DEV 頁與簡化界線

- DEV fallback 路由 `/YMES/SPC/OnlineControl`，選單放在「品質資料 / SPC 管制」。正式環境目前只顯示未開放提示。
- DEV 頁可查找假 OP／QCItem，選計數／計量／計量群組／群組減項，編輯 Lot、母體數、複檢批與要因，選擇抽樣計畫並調整抽樣數；可進入計數缺點或計量值收集視窗，檢核必填值，模擬儀器／檔案填值，顯示規格結果及本頁收集歷程。網址可帶 `OPNo`、`LotNo`、`QCItemNo`、`QCItemType`、`SenderName` 假入口上下文。
- 假資料與 DEV Serial 僅存在頁面記憶體；不呼叫 Service/API，不讀寫 Oracle／PostgreSQL、Lot、QC Form、ERP、ERF 或使用者權限，不連線 RS232／設備，不執行量測公式、管制圖規則、AQL／抽樣引擎、Group Deduction 或外部 DLL。群組以兩個假計量項目示範分頁收集；特殊項目、Component/Wafer、FTP、機連、Union ERF、Lot Stamp／併發與正式資料回寫尚未模擬。
- DEV 的母體／抽樣數整數及抽樣數不得大於母體是頁面示範檢核；WinForms 依系統參數與品管／產品規則計算，不能把這項簡化當正式抽樣政策。

## 資料表與 Oracle metadata

- 已直接核對 Core 寫入／更新的計量表：`TBLSPCVARDETAILONLINE`、`TBLSPCVARDETAILLOG`、`TBLSPCVARSTATISTICLOG`、`TBLSPCVARFACTORONLINE`、`TBLSPCVARFACTORLOG`、`TBLSPCVARLIMITCONTENT`、`TBLSPCUSERFACTORVALUE`。計數核心至少寫 `TBLSPCATTDETAILLOG`、`TBLSPCATTBASISLOG` 與要因值表；`InitSPCSerial` 使用 `TBLSYSSERIALNO` 或 Oracle sequence。
- 批號／檢驗單整合可更新 `TBLWIPCONT_QCITEM`、`TBLWIPCONT_SAMPLECOMPONENT`、`TBLWIPERFCREATEDATA`，並依結果呼叫 Lot／ERF／ERP 路徑。所有讀寫表需由家用端沿實際呼叫分支逐表核對，不能只依 DEV fixture 視為完整依賴清單。
- 2026-11-23 調查當時尚未取得 SC101 量測 Online/Log/Statistic/Factor 的同版 MESTEST source DDL／metadata 與 PostgreSQL CREATE-only；現有 QC sampling、QC item、QC factor、rule／limit 的 references 只覆蓋設定表或其他功能，不足以推導 SC101 的執行表鍵、欄位長度、PK、索引與 FK。公司桌機受保護 Oracle profile 不存在，本次未查 Oracle，也未依 Core SQL 猜 CREATE SQL。`TBLSYSSERIALNO` 沿用共用系統序號資料表 references，若家用端需新建 Oracle sequence，須先確認實際部署規則及權限。
- Core 有 SQL 字串組合與多表 CollectionSQL；helper 實作及組合交易邊界沒有由本次可讀來源完整確認。另有 SPC Serial／Factor Serial 與 LotStamp 併發條件，家用端須對照實際 MESTEST metadata 及 service helper，不可直接照搬 SQL 字串或假定全流程原子。

## 家用端 API／schema handoff

- 先 Pull 最新 main，再對每個收集模式追 Service／Core 呼叫與資料表，取得有來源依據的 Oracle DDL／dictionary metadata；確認既有 YMES migration 與 live schema。未取得 DDL 前不新增 SC101 Online/Log/Statistic/Factor tables，也不以 C# SQL 欄名推測 PostgreSQL schema。
- 提供登入與 `SPC ONLIE CONTROL` FunctionNo 授權的 context／lookup API：OP 可見與 SPC 權限、有效 Lot/OP/產品、核准 QCItem 與 OP 關聯、FactorOnline、抽樣計畫／參數、目前管制界線、重檢批／群組成員及 component/wafers。所有可見範圍與 `LotStamp` 必須在伺服器重查。
- 計量與計數可用分型提交 command，但必須驗證抽樣參數、QCItem／Factor 白名單、Lot 與操作人、規格／rule／限值、必需 Component 或 defect reason；SPC Serial／Factor Serial 由交易內序號服務配置，不能信任瀏覽器送入。
- 定義同一 transaction 的完整邊界與結果契約：計量 Online+Log+Statistic+Factor+Limit snapshot；計數 Basis+Detail+Factor；以及條件式 WIP QC Item／Sample Component、Lot 狀態、ERF、ERP／檢驗單更新。若外部 ERP、設備或 Issue 流程不能同交易，須回傳逐階段結果及安全重試／補償，避免重送造成重複量測。
- 儀器讀值、特殊公式／客製 DLL、Wafer／Component、AQL、group deduction、sample-plan transition、Union ERF、進料 FTP／檔案及 ERP 需依可用的正式介面逐項交付。公司端僅完成 DEV 與來源規格，不連 YMES PostgreSQL、不實作或驗收正式 API/schema。

## 家用端 app-browser 驗收（2026-11-23）

- 本機開發區驗證授權作業站提示、四種 QC 類型、計數／計量／群組／減項視窗、兩個群組品管項目逐頁輸入、樣本數與讀值檢核、規格超限提示、缺點資料及記憶體歷程。計量與計數結果可提交到頁面內歷程；群組與減項分別記錄兩筆。
- 量測輸入與假 SPC Serial 僅存在 DEV 頁記憶體，沒有連設備、Service、資料庫、Lot、ERP 或 ERF。
- 2026-11-23 驗收時 SC101 僅 DEV 頁完成；當時待取得 9 張執行表的來源，後續狀態請見下節。DEV 頁驗收不取代正式流程驗收。

## 家用端 SC101 五表遷移準備（2026-12-02）

- 同日透過 SSH 對正式 `ymes` 唯讀查 catalog：`TBLSPCVARSTATISTICLOG`、`TBLSPCVARLIMITCONTENT`、`TBLSPCVARDETAILONLINE`、`TBLSPCVARFACTORONLINE`、`TBLSPCATTDETAILLOG` 均無同名 relation；`TBLSPCVARDETAILLOG`、`TBLSPCVARFACTORLOG`、`TBLSPCATTBASISLOG` 已存在，遷移不修改。`TBLSPCUSERFACTORVALUE` 尚無可信來源，不在本遷移內。
- 準備 `database/migrations/0146_sc101_spc_execution_tables.sql`：前四表比對 `mestest_qc205_variable_dependencies_source_ddl.sql` 與 `mestest_qc210_variable_measurement_log_delete_create.sql`，第五表依 `mestest_qc_item_attributes_source_ddl.sql`；原生欄位、數值精度、預設、NOT NULL、主鍵及來源索引納入。`TBLSPCATTDETAILLOG` 四個 RANK 的非空沿用來源 CHECK（欄位目錄仍呈 nullable），`FACTORONLINE` 雖來源顯示一般同名索引，PK 約束仍要求唯一，PG 主鍵以唯一索引實作。遷移不授應用帳號權限、不加入業務資料；資料庫及系統識別、跨 schema 同名物件、權限與表狀態不符即整筆失敗。固定 rollback 直接停止，須評估現存資料和依賴後另行審查處理。
- 隔離 PG14 臨時叢集通過：正式叢集識別防護拒絕錯誤目標、其他 schema 同名 relation 拒絕遷移、五表建立、rollback 拒絕直接執行、RANK 非空與多位元字元行為。隔離測試不表示正式 API 可用；正式部署結果見下節。
- 來源 DDL 未標明 VARCHAR2 的 BYTE/CHAR 語意，未取得 `CHAR_USED`／`CHAR_LENGTH` 與來源 DB 字元集，不臆測為 BYTE。PG `varchar(n)` 限制字元數，測試中 15 個中文字（45 bytes）可置入 `varchar(15)`；Oracle 端若為 BYTE 則行為不同。PostgreSQL 空字串不等於 NULL（本次測試證實），Oracle 則將空字串視為 NULL；未加入觸發器改變行為。正式寫入 API 必須處理上述差異，且補齊來源字元語意、檢查長主鍵的索引限制，再開放寫入。Oracle DATE 的秒精度與 PostgreSQL timestamp 也需於服務層對齊。
- 0146 審查版 SHA-256：forward `11827fdf7b68de7f5510c307662739d4d8af286f50ff111eff9d23f51fa663c4`；rollback `1eaafba4a4b6a8e2168667b8c8f25d39f74b5afd69aae85fde2b2ac9a4be72a1`。隔離測試另驗證既有預設授權會使遷移交易回滾，並確認未殘留測試表。測試後 SSH 唯讀確認 SC101 臨時叢集目錄與程序已清理。
- 隔離測試修改複本的叢集身分防護以指向測試叢集；另外以未修改的正式遷移確認防護會拒絕測試叢集。測試沒有執行正式商務 API、端到端收集、Oracle 字元語意比對或任何正式資料庫寫入。

## 家用端正式資料庫建表（2026-12-02）

- 正式 PostgreSQL 14.24 `ymes`／schema `YMES`：套用前確認 0145 八張 MAP 表已存在、0146 五張 SC 表不存在；根分割區可用約 1.9 GB。只執行 `0146_sc101_spc_execution_tables.sql`，交易成功提交，未修改既有表、API 或授予權限。
- 套用前完整 `ymes` custom-format 備份 `/opt/ymes/backups/ymes-before-sc101-0146-20261202-a1.dump`：1,077,533 bytes，root:root、mode 0600，SHA-256 `e4d745139c5aa664f2891a1d74ba9663912f6925c73d9209d0beea7294e484b0`。另一次獨立 SHA、`pg_restore --file=/dev/null` 完整讀取成功，且目錄含 0145 八表；0145 原備份仍保留。
- 套用後唯讀 catalog 自動比較五表共 110 欄的名稱、順序、型別、空值屬性與預設值，全部符合 migration；逐項回讀五個 PK、四個 RANK CHECK 及 13 個 valid／ready index。五表各 0 列、owner postgres，`ymes_app` 和 PUBLIC 均無資料表權限。
- `ymes-web` 和 `ymes-api` 容器狀態 healthy；`/YMES/`、`/YMES/API/health/ready` HTTP 200。這次未變更 API，也沒有在正式資料表插入測試資料；SC101 正式交易流程及來源 VARCHAR2 BYTE/CHAR 尚待後續確認。

## 家用端三張既有表結構核對（2026-12-02）

- 以 SSH／唯讀交易比對所有 schema 的正式 PostgreSQL catalog 與來源 Oracle DDL。`TBLSPCATTBASISLOG`、`TBLSPCVARDETAILLOG`、`TBLSPCVARFACTORLOG` 各僅在 `YMES` 存在一張，分別 32、27、57 欄；Oracle DDL 映射後的欄名、型別、NULL 與 default 逐欄相符，來源 PK 均相符。來源分別為 `mestest_qc_item_attributes_source_ddl.sql`、`mestest_qc205_theil_custom_source_ddl.sql`、`mestest_qc205_variable_dependencies_source_ddl.sql`。
- 已交來源索引在三表均可找到對應欄位；`TBLSPCATTBASISLOG` 額外既有 `qcitemno` 索引保留。三表 owner 為 postgres；`ymes_app` 有 SELECT、無 INSERT／UPDATE／DELETE／TRUNCATE／REFERENCES／TRIGGER。此次未查業務資料、未修改資料或結構。
- 來源 DDL 的 VARCHAR2 未標明 BYTE／CHAR，不能由 PostgreSQL `varchar(n)` 斷定長度語意相同；三表仍需公司端只讀補 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH` 和來源字元集，無須重交 DDL。Oracle 空字串與 PostgreSQL NULL 差異，以及正式寫入流程仍須另行核實。

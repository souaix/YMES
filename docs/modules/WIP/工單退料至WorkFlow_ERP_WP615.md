# 工單退料至 WorkFlow ERP（WP615）

## 2026-12-04 MESTEST 第二批結構查核

- 指定 owner `MESTEST`、本次帳號可見範圍，取得下列物件的 Oracle TABLE DDL 與字典快照：[TBLERPRETHROWTICKET](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLERPRETHROWTICKET_metadata.json)、[TBLOEMOMATERIALTOERPLOG](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOMATERIALTOERPLOG_metadata.json)。
- 本次唯讀結構，未讀業務列；尚未證實此環境與實際部署版一致。原文較早的缺件敘述反映當時狀態；其他未涵蓋物件、業務／交易／授權契約仍待核，不可據此推定正式 schema 或視整體待辦完成。


## 來源與範圍

- 功能清冊 FunctionNo：`MOMATERIALRETURNERP_WF`、FunctionKey：`WP615`，清冊分類為「未掛入 MenuItem」。主 Form 的 DEV fallback 入口不代表正式選單或授權已開放。
- 主 Form／Designer：`STD/MESWin/WIP/WP_MOMaterialReturnERP_WF/frmMOMaterialReturnERP_WF.vb`、`frmMOMaterialReturnERP_WF.Designer.vb`。同專案重拋子 Form／Designer：`frmMOMaterialReturnERP_ReThorwERP.vb`、`frmMOMaterialReturnERP_ReThorwERP.Designer.vb`。
- ERP：主 Form 與重拋 Form 呼叫 `wsERP_WF.WFMESService.XMLAdapter`。MES EAI：`STD/MESEAI/EAIws/wsMES.asmx.cs` 的 `MOIssueReturn_WF_UnConform`、`MOIssueReturn_WF_AddReThrowTicket`、`MOIssueReturn_Cancel_ForMOIssueReturn_WF`、`MOIssueReturn_WF_ConfirmState`。Core：`STD/MESEAI/EAItc/clsOE.cs` 的同名方法；候選／查詢 Service 分別經 `wsWIP.LoadMOBasis`、`wsMES.LoadMOMaterialState`、`wsINV.InitMESINNo`、`wsINV.LoadERPReThrowTicket`、`wsOE.LoadMOMaterialToERPLog`。
- 公司端只交付 Vue DEV 與 API／schema handoff；不呼叫 WorkFlow ERP、MES EAI 或資料庫，不實作正式 API。

## WinForms 主畫面與欄位

1. Load 呼叫 WorkFlow 單別查詢，`ReferenceType="4"`（工單退料）、`ReferenceCase="1"`，預設第一個 Sheet Type；查詢失敗停用工單、庫房、儲位與 Confirm。MO 可輸入完整值或前綴，查詢 `MOState=3|6`，選擇後顯示 FactoryNo／MOTypeNo；`UnReleaseLotQty>0` 篩選仍是註解。
2. 庫房候選固定 `InventoryType=0`（RAW）；Locator 按庫房載入。Confirm 要求 Sheet Type、MO、Inventory、Locator、至少一筆勾選用料。用料依 `OPOrder, OPNo, MaterialType, MaterialNo, MaterialLotNo` 排序。
3. 單一 Grid 顯示 Select、MaterialNo、MaterialLotNo、OPNo、Qty、可編輯 ReturnQty、ERPUnitNo、MaterialType、InputDate。ERPNo、Inventory、Locator、替代料鍵及其他 Core 欄位隱藏；OPNoCount>1 時 OPNo 欄呈按鈕樣式。ERPUnitNo 空值以 UnitNo 回填。
4. Confirm 只檢查 `ReturnQty > Qty`，未檢查 ReturnQty 為 0／負數。正式 API 應嚴格要求 `0 < ReturnQty <= 最新 Qty` 並拒絕非法 decimal、過期／重複 command。

## ERP XML 契約與端到端流程

1. 先以 `wsINV.InitMESINNo` 產生 MES TransactionID，傳入前綴 `WF_MR_`。`kcINV.clsInventory.InitMESINNo` 組成 `prefix + 年份兩碼 + 年週兩碼 + 五碼流水號`，查／更新或新增 `TBLSYSSERIALNO.FunctionName` 的計數器。
2. 再呼叫 `wsMES.MOIssueReturn_WF_UnConform`，以 TransactionID 將用料 log 寫成 Status=2（未確認 ERP 退料），並扣減或刪除 `TBLOEMOMATERIALSTATE`。只有該步成功才呼叫 WorkFlow ERP。
3. ERP Request 使用 `XMLAdapter`。主檔 `MOCTC` 設 `TC001=SheetType`、`TC003/TC014=yyyyMMdd`、`TC004=FactoryNo`、`TC008=56`、`TC009=N`、`TC010=0`、`TC011=N`、`TC017=N`、`TC018=0`、`TC028=本次 MES TransactionID`。明細 `MOCTE` 逐列含 `TE003` 四碼項次、`TE004` ERPNo（空時 MaterialNo）、`TE005` ReturnQty、`TE006` ERPUnitNo、`TE008` Inventory、`TE009` OPNo（LOTCREATE 傳 `****`）、`TE010` MaterialLotNo、`TE011/TE012` 以連字號拆分的 MO 前後段、`TE016=1`、`TE019=N`、`TE023=N`、`TE026=2`、`TE029=Locator`。
4. ERP 明確失敗：呼叫 MES cancel，退料量加回 Material State、log 改 Status=1、刪除同交易 Type=2 的重拋票。ERP 逾時（ERP result 空字串）：保留 MES 預扣結果，log 設 Status=3，保存單別、MES Ticket No、RequestXML 與建立者／時間至 `TBLERPReThrowTicket`，`MESTicketType=2`。
5. ERP 成功：以 ERP 回傳單號呼叫 `MOIssueReturn_WF_ConfirmState`，預期將 log 改 Status=0、填 `MaterialReturnNo` 並刪除重拋票。主 Form 在 ERP 超時／失敗分支不清掉原輸入欄位；最後仍會重載工單用料。ERP timeout 之後若再按主畫面 Confirm，可能另開新 MES TransactionID，須先以舊交易對帳，不能當成安全重試。
6. 主 Form 的「RethorwMTL」開啟子 Form。子 Form 以 `MESTicketType=2` 查票券，可再依 SheetType／MESTicketNo 篩選；選取票券時另載該 TransactionID 的 MaterialToERPLog。重拋使用資料庫保存的原 RequestXML，不在畫面編輯 XML。逾時保留票券；明確失敗呼叫 MES cancel；成功呼叫 ConfirmState。重拋 Form 沒有確認 ConfirmState 的失敗結果；主／子 Form 都沒有在此路徑保證 ERP 已成功但 MES 更新失敗時能自動修復。

## Service／Core 與資料效果

- `wsMES.LoadMOMaterialState` 呼叫 `clsOE.loadMOMaterialState`；Core 查 `TBLOEMOMATERIALSTATE`、`TBLOEMOMATERIALLIST`、`TBLOPBASIS`、MTL／PRD ERP 料號及單位屬性，回傳用料／OP／ERP 對照。MO state 候選走 `wsWIP.LoadMOBasis`。
- `wsMES.MOIssueReturn_WF_UnConform` 解析 MaterialList 後，依 MaterialNo＋MaterialLotNo＋SubstituteMaterialNo 摘要 ReturnQty，再呼叫 Core。來源的 `arOPNo.Contains` 判斷方向相反，可能造成 OPNo 摘要遺漏或重複；Core 此方法實際以複合料件鍵重查與寫入，OPNo 主要供錯誤文字，不應依賴摘要值驗證業務。
- Core 預扣時逐組重查目前 Material State，新增 `TBLOEMOMATERIALTOERPLOG`（Status=2、TransactionID、ReturnQty 與替代料／Level 欄），全量則刪除 State，部分退料則扣 Qty。Cancel 以該 TransactionID log 重建或加回 State、改 Status=1 並刪除重拋票。ConfirmState 將 log 改 Status=0、填 ERP 單號並刪票。AddReThrowTicket 將同交易 log 改 Status=3，並新增 Type=2／RequestXML 票券。
- `MOIssueReturn_WF_UnConform` 為 SQL 組字串並以 rowcount helper 執行多句更新；Cancel 有 expected rowcount 檢查，但取得待恢復資料的 SELECT 與後續寫入分開。AddReThrowTicket／ConfirmState 使用 `ExecuteSQLNoneQuery_UPD`，未核實 transaction 與 rowcount 語意；不可宣稱跨多表寫入、狀態更新與票券刪除具原子性。MES 預扣、ERP XMLAdapter 與後續 MES 確認天然分屬多階段，必須有持久化狀態機及對帳。
- 來源 SQL 拼接使用 MO／物料／替代料／交易編號與原始 ERPXML；正式 API 須參數化。`TBLERPReThrowTicket.RequestXML` 是含工單與料件資料的業務載荷，不應直接回傳給一般畫面或寫入一般日誌。

## Oracle DDL／metadata

- `TBLSYSSERIALNO` 有 repo 既有 MESTEST source DDL／CREATE-only references（WP109 shared serial），沿用，不新增重複表。
- 直接目標 `TBLOEMOMATERIALTOERPLOG` 及 `TBLERPReThrowTicket` 的同版 Oracle DDL／metadata 未在 repo 找到。桌機受保護 Oracle profile 不存在，故未能以 PowerShell 5.1／ODP.NET 唯讀查 MESTEST；欄位、PK、索引、LOB、trigger 及相關權限仍待安全提供 profile 後補查。未猜 CREATE-only；`TBLOEMOMATERIALSTATE` 等共用來源沿既有 references。

## Vue DEV 頁

- 路由 `/YMES/WIP/MoMaterialReturnWorkflow`，只有 DEV fallback，原生清冊仍標示未掛入 MenuItem。
- 使用合成工單、工單用料及 RAW 庫房／Locator；提供可編輯 ReturnQty、MES 預扣、ERP 成功／明確失敗／逾時、MES cancel 失敗、MES confirm 失敗、重拋列表／篩選／重送原始票券等記憶體情境。Log 以 Status 2／3／0／1 呈現。
- 只顯示假 XML 標記，不顯示或保存真實 RequestXML；Production 無 WorkFlow、MES API 或資料庫連線。

## 家用端 API／schema handoff

- 先比對 PostgreSQL live schema／migration 與可信 Oracle DDL；補足 `TBLOEMOMATERIALTOERPLOG`、`TBLERPReThrowTicket` metadata。RequestXML 應存於受控整合紀錄、限制讀取與重送授權，避免一般 list API 回傳。
- 建立具冪等 ID 的階段式命令：產生唯一 MES TransactionID、依 MO／料件複合鍵重查 Qty 並在單一 DB transaction 寫 Status=2 log＋扣料；呼叫 WorkFlow 後依成功／明確失敗／timeout 持久化狀態。成功須交易式寫 ERPNo／Status=0 並清票；失敗恢復原用料且記錄結果；逾時以原 RequestXML 受控重拋，不建立新交易或猜 ERP outcome。
- 重拋讀取預設只允許 Type=2，需分頁、Function ACL、操作稽核、expected Status 條件及冪等防重；MES cancel／confirm 失敗須提供待處理狀態、重試及對帳。驗證序號器併發、ERPNo mapping、MO 拆碼、OPNo 多筆與 `****` 特例，以及 ERP 成功／MES 確認失敗的 unknown outcome。
- 公司端未連 PostgreSQL、未建 schema／migration、未實作或驗收 API，未部署。

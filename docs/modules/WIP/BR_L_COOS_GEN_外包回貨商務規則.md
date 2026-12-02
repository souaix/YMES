# BR_L_COOS_GEN 外包回貨商務規則

## 來源與入口

- 清冊列為 `BR_L_COOS_GEN`／`frmBR_L_COOS_GEN`／`BR_L_COOS_GEN.dll`，沒有 FunctionKey，也未掛入 `MenuItem`。這是 Business Rule 呼叫的 Form，不是 WP211「併批處理」或一般 WP403「外包回貨」的原生選單入口。
- 公司端核對 `D:\TP-iMes\DEV_SILVA\STD\MESWin\BR\BR_L_COOS_GEN\frmBR_L_COOS_GEN.vb`；Designer 直接寫在 Form 內，專案為 .NET Framework 4.6.2。另核對共用零件子窗 `D:\TP-iMes\DEV_SILVA\STD\MESWin\WIP\WP_OSReturnComponent\frmWIPOSReturnComponent.vb`。
- Form 的 `DefMode=-999` 是 BR 模式，載入傳入 `LotNo` 的未回貨 OS Basis、OS Detail、批次狀態及零件狀態，預選目前 Lot。`DefMode=1` 是另一個手動回貨路徑，使用現有 EditDataRow 並呼叫 `ExeOSReturn`；本規格的 Vue 頁只呈現本清冊指定的 BR 模式，避免混成一般 WP403 清單。

## WinForms／Service／Core 流程

- BR Form 載入 OS Basis 與明細，取得 LotStamp，並依該 OSNo 載入 LotState／ComponentState。零件存在時開啟 `WP_OSReturnComponent` 子窗。主 Grid 欄位為 Choose、LotNo、GoodQty、ScrapQty、OtherQty、UnitPrice、RCVDate、InputQty、InputUnitNo、隱藏 Status、Description；已回貨 Status=10 的整列停用。OtherQty 唯讀，由 `InputQty - GoodQty - ScrapQty` 計算。
- Confirm 前至少要有一筆 Choose 且 Status=0 的明細，並重新查詢明細確認仍為待回貨；GoodQty、ScrapQty、OtherQty、UnitPrice 不可為負，數量必須守恆。任一選取列單價為 0 時另跳確認。金額顯示為所有已勾列 `InputQty × UnitPrice` 加總。
- 父 Form 以 `LoadOSBasisByLotDetail`、`LoadWIPOSDetail`、`LoadLotStateInOSDetail`、`LoadComponentStateInOSDetail` 讀取資料；Service 位於 `D:\TP-iMes\DEV_SILVA\STD\MESws_STD\wsSTD\wsWIP\wsWIP.cs`，再呼叫 `D:\TP-iMes\DEV_SILVA\STD\MESkc\kcWIP\clsLot.cs`。
- BR 模式呼叫 `wsWIP.Exe_CheckOut_OutSource` → `clsLot.BR_CheckOut_OutSource`，傳 OSNo、OPNo、LinkName=PASS、ShiftNo、所選明細及零件資料。WorkFlow、TIPTOPICD、E10ICD 依設定走各自 ERP adapter；WorkFlow 還需單別。ERP 成功後才呼叫 MES 回貨，並把 ERP 收貨單號寫入各明細的 ERPNo_RCV；ERP 失敗時不執行 MES 回貨。公司端 DEV 不呼叫任何 ERP。
- Core 直接處理 `tblWIPOSBasis`、`tblWIPOSDetail`、`tblWIPTemp_LotState`、`tblWIPLotState`、`tblWIPLotBasis`、`tblWIPComponentState`、`tblWIPOSDetail_Component`、`tblWIPCont_Resource`、`tblINVWIP_Scrap` 及批次 Log／reverse 關聯。回貨明細 Status 更新為 10；外包單部分回貨為 Status=10，全回貨為 Status=11，累加金額且完成時寫結案日期；良品／報廢／其他量、元件狀態、成本與報廢庫也一併處理。
- MES 回貨成功後，BR Form 另以 `wsWIP.TransferLot_Multi` 逐批轉站，傳入批次預設 LinkName=PASS。Service 只會對目前 LotState Status=4 的批繼續轉站；不存在或狀態不是 4 的批會略過。Form 對這個後續呼叫吞掉例外，故各批可能部分成功，回貨完成不代表所有批次均已轉站。
- `BR_CheckOut_OutSource` 將多段 SQL 收集後呼叫 `ExecuteSQLNoneQuery_UPD`；本次未取得該共用 helper 的實作來確認完整 rollback／transaction 範圍。正式端需依 live writer 與 helper 再定原子性，不從方法名稱推定交易保證。

## Vue DEV 頁

- 路由 `/YMES/WIP/BrOutsourceCheckout`，元件 `web/src/components/WipBrOutsourceCheckout.vue`。Fallback 選單只加上清楚標示「DEV 預覽；原生未掛選單」的入口，避免改寫清冊所載原生入口狀態。
- 合成資料示範目前 BR 批預選、同一 OS 的另一筆待回貨資料、已回貨唯讀列、零件子窗四種狀態，以及可操作 Good／Scrap／UnitPrice、數量守恆、零單價再次確認、ERP 成功／失敗前置分支、WorkFlow 單別及每批轉站成功／略過／錯誤結果。
- DEV 操作只修改記憶體中的假資料；ERP／MES 均不會呼叫。正式環境顯示未開放訊息並停用業務操作。一般手動 `DefMode=1`、真 ERP adapter、MES API、真正批次轉站及持久化不由此頁實作。

## 家用端 DEV 防護與隔離測試（2026-12-03）

- 元件要求 DEV build、開發區與非空身分；切換身分／環境重置合成外包單、批號、零件、ERP 模擬及視窗。回貨人員使用目前身分；已回貨批號不可開啟修改零件。零單價確認窗凍結合成選取、零件與 ERP 條件並使背景 inert；選取的零件數值與狀態須合法。此為 DEV 模擬資料保護，不代表正式權限、ERP 冪等、MES 寫入或交易已完成。
- 5318 隔離 app-browser、元件 SHA-256 `00d8a7d154c356f0d43e9253fa9b4cc6d25b7f33f13cb217a2581f5814816e17`：零單價確認取消不改狀態；WorkFlow 單別空白拒絕、ERP 模擬失敗未回貨；改成功後 LOT001 狀態 10、回貨人員 qa-a 並顯示合成轉站，已回貨零件按鈕停用。再次開零單價確認並切 qa-b 會關窗且重置；關 DEV 僅顯示未開放。未連正式 ERP／MES／資料庫；單元件 vue-tsc 及獨立靜態複審通過。

## Oracle metadata 與家用端 handoff

- 本機 `database/reference/mestest_wip_wp403_source_ddl.sql` 已有 `TBLWIPOSDETAIL_COMPONENT`、`TBLWIPCONT_RESOURCE` 的 source DDL 及索引，`mestest_wip_wp402_create.sql`／metadata 是既有外包單參考。這些 reference 可供共用表比對，不代表本次 BR 涉及的所有表均已核同版 DDL。
- 桌機目前沒有可用的受保護 Oracle profile，因此本次未連 MESTEST；沒有輸出連線資訊，也沒有依 Core SQL 猜其餘表的 PostgreSQL CREATE。家用端需先核對已存在的 WP401–WP403 schema／API，再確認 BR 所需明細、批次、元件、Log、reverse、resource、scrap 及轉站關聯表的 live schema 與 DDL 缺口。
- 建議正式 API 接收 OSNo、OPNo、操作者、shift、選取批次的 LotStamp／數量／單價／RCVDate、ERP reference 與 Component rows；伺服器重新查狀態與 LotStamp、重驗數量守恆及單位，禁止信任用戶端傳回的狀態。ERP 需具冪等鍵及可對帳結果；MES 回貨與成本／報廢／元件／log 寫入的交易範圍須明定。BR 後續轉站須獨立記錄逐批結果，不能因某一批錯誤回復已完成的其他批或假設全部成功。
- 本次公司端只做來源核對、DEV UI 及 handoff；不連 YMES PostgreSQL、不做正式 API／schema／migration／部署。

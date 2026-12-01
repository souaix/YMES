# 取消入庫至 TipTopICD ERP（WP628）

相關 Oracle 五表及 PostgreSQL 0142 建表與驗證範圍，見 [WP ERP 庫存資料表](WP_ERP庫存資料表.md)；四張新表已在正式庫建立，未授予 app 權限。

## 來源與範圍

- FunctionNo：`FGDSTOCKIN_TTICD_CANCEL`；清冊標示未掛入正式 `MenuItem`。`/YMES/WIP/FgdStockInTipTopIcdCancel` 是 DEV fallback，不代表正式選單或 ACL 已開放。
- WinForms：`STD/MESWin/WIP/WP_Inventory_FGDStockIN_TTICD_Cancel/frmInventory_FGDStockIN_TTICD_Cancel.vb` 與 Designer。
- MES Service：`STD/MESws_STD/wsSTD/wsINV/wsINV.cs` 的 `LoadFGDInNoUnionSCRInNo`、`LoadFGDInDetailUnionAllSCRInDetail`、`UpdINVInfo`、`ExeINVFGDINCancel`；MO 狀態另由 `wsOE.LoadMOBasis` 查詢。
- ERP：Form 呼叫 TipTop SOAP `TIPTOPServiceGateWay.UndoCreateStockInData`。
- Core：`STD/MESkc/kcINV/clsInventory.cs` 的相同查詢／狀態方法，以及 `ExeFGDInCancel`、`ExeSCRInCancel`。

## WinForms 與跨系統狀態流程

1. Form 以 `LoadFGDInNoUnionSCRInNo(State=2)` 載入清單，選取後呼叫 `LoadFGDInDetailUnionAllSCRInDetail` 取得 FGD／SCRIN 明細；Confirm 會再查單據及工單狀態。原始呼叫沒有傳 `IsERP=true`，也未以來源系統欄位篩選 TipTopICD 單據。Core 雖支援 `IsERP` 排除空 ERPNo，卻不能證明有 ERPNo 的單據屬 TipTopICD。
2. Confirm 需單據仍為 `State=2`、ERPNo 非空，且所有相關 MO 都不是 `MOState=99`；已結案工單禁止取消整張單。清單及明細會合併 FGD 與 SCRIN inventory，`INVType` 留給 MES Service 分派。
3. 取消前呼叫 `UpdINVInfo(OriginState=2, NewStatus=1)` 作為處理鎖。ERP 呼叫一律為 `UndoCreateStockInData`，request 設 `status=Y`、`sfu_file.sfu01=INVInNo`、`sfumodu=tiptopicd`；Form 以 code=`0` 判定成功。此 ERP request 沒有 FGD／SCR RequestType；良品／不良品差異由後續 MES `INVType` 處理。
4. ERP 失敗時用 `(OriginState=1, NewStatus=2)` 還原可取消狀態。ERP 成功後先設 `(1,-2)`，再呼叫 `ExeINVFGDINCancel(ERPName=TipTopICD)`；MES 成功則更新 `(-2,-1)` 並記錄 CancelUser／CancelDate。MES 失敗會留在 `State=-2`，而查詢只找 `State=2`，所以舊清單沒有恢復入口。
5. `UpdINVInfo` 每次以傳入的 `OriginState` 覆寫 `OrgState`；逐步狀態更新會改寫原值，不能把 `OrgState` 當穩定的起始狀態／審計紀錄。ERP SOAP 與 MES 多表回補不在同一本地交易內。

## MES Core 庫存回復

- Service 依 detail `INVType` 去重後分派 `ExeFGDInCancel` 或 `ExeSCRInCancel`。FGD 路徑檢查目的庫數量，再扣 FGD inventory、回增 WIP SEMI／Lot CurQty／SysQty、處理 Component／予約、回復 `TBLINVFGDINBIN` Good Bin 並寫 Lot release log action 14；只有 Source=1 才回補對應 WIP 來源庫。
- SCRIN 依來源 0／1／2 回補 Lot Scrap、Component Scrap 或 Fail Bin，扣減 SCR inventory，並寫 action 14 歷程。資料表及來源語義詳見 WP603、WP620、WP623、WP627 規格。
- Core 將多句 SQL 傳給既有 helper；公司端無法從可讀來源確認 helper 的交易與 affected-row 保證。即使單一本地交易成功，也無法和已完成的 ERP SOAP 取消形成分散式原子交易。

## 資料表與 Oracle metadata

- FGD／WIP／Lot／Component／SCRIN 來源表沿用 WP201、WP603、WP605、WP215、WP627 references；本項沒有新增可安全撰寫的 CREATE-only DDL。
- 2026-12-01 已用 Windows PowerShell 5.1＋ODP.NET 唯讀取得 `TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE` 及 WP627 共用三張 SCR inventory 表的 MESTEST DDL／metadata；來源 reference 見 `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql` 與 `mestest_wip_wp626_wp627_wp628_metadata.txt`，CREATE-only 見 `mestest_wip_wp626_wp627_wp628_create.sql`。只查結構，沒有讀業務列或執行 Oracle DDL／DML。
- 公司端未連 YMES PostgreSQL、未建立 schema／migration、未實作正式 API，也未呼叫 TipTop／MES Service。

## Vue DEV 與家用端 handoff

- DEV 頁模擬 State=2 搜尋、FGD／SCRIN 明細、ERPNo 空白、合成的 ERP source 提示、已結案 MO、ERP 取消失敗、MES 回復失敗及成功情境。來源 badge 是 fixture 合成值；WinForms 原查詢不回傳 ERP source。DEV 會阻擋非 TipTopICD 樣本，避免錯誤地把示例送往 TipTop。
- 正式 query／command 必須由 server 重查 Function ACL、單據版本、`State=2`、ERPNo、可信 ERP source、`INVType`、所有 MO 狀態及庫存回復前置條件；以單據鎖／冪等鍵避免重複操作。不得將只有 ERPNo 的其它來源單誤送 TipTopICD。
- 持久化 TipTop Undo intent／request／response 與 unknown outcome。逾時先查 ERP 狀態或建立對帳；只有確認 ERP 已取消才在單一 PostgreSQL transaction 回復 FGD／WIP／Component／Good Bin／Lot Qty／reservation／release log，最後完成 `State=-1`。
- ERP 已取消但 MES 失敗時保留可恢復的明確狀態、提供人工／自動對帳及安全重試；不可把 `State=-2` 永久排除，也不可重開 `State=2` 讓使用者再次取消。以獨立事件保存原始 `OrgState` 與每次狀態轉換。
- 家用端先比對 live PostgreSQL schema／migration 與上述可信 Oracle references，只為 live 缺少的物件建立 forward migration；再完成正式 API、ERP integration、恢復流程與整合驗收。公司端沒有連 PostgreSQL，也沒有實作正式 API／schema。

# 2026-11-20 公司桌機 Codex 接手點

## 最新接續狀態（2026-12-03）

SYS SS603「監控程序日誌查詢」已核對 CSiMES／THEIL Form、CSiMES Standard／Customer Production／THEIL Service、Standard／THEIL Query Core 與 CSiMES／THEIL Agent；完成 `/YMES/SYS/MonitorServiceLogQuery` Vue DEV 合成歷程查詢。`tblSYSMonitorLog` 同版 Oracle DDL／metadata 缺件，桌機受保護 Oracle profile 不存在，未查 MESTEST／猜 CREATE。Agent 只在狀態變化時寫歷程；舊 Core 無條件上限，家用端須新增唯讀授權、日期範圍與分頁。詳 [SS603 規格](modules/SYS/監控程序日誌查詢_SS603.md)、[公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md)。下一項 SYS SS604「監控節點日誌查詢」。

## 前一接續狀態（2026-12-03）

SYS SS602「監控程序設定」已完成 CSiMES／THEIL Form、Service、Query、Core 與 Agent 核對，Vue DEV 主檔及 File／InterFace／Error 明細。四張直接表缺可信同版 DDL／metadata，未連 MESTEST／未猜 CREATE；Agent 動態錯誤 SQL 風險已交家用端。詳 [SS602 規格](modules/SYS/監控程序設定_SS602.md)。SS603 已接續完成。

## 更前接續狀態（2026-12-03）

SYS SS601「監控節點設定」已完成 Form／Service／Query／Core 核對、Vue DEV 主檔與監控對象互動。直接表 DDL／metadata 缺件，桌機受保護 Oracle profile 不存在，未查 MESTEST／未猜 CREATE。詳 [SS601 規格](modules/SYS/監控節點設定_SS601.md)。SS602、SS603 已接續完成。

## 前一接續狀態（2026-12-03）

SYS SS511「數據封存」公司端已核對 CSiMES 編譯 Form／Designer／三個 Def Form、Standard／Customer Production `wsSYS` 同 SHA 與 Standard Core `clsSYSUserLog`，完成五分頁 Vue DEV 假資料及規格／家用端 handoff。Core 引用 `TBLSYSARCHIVEBASIS`、`TBLSYSARCHIVERELATION`、`TBLSYSARCHIVECONFIG`，但缺可信 DDL／metadata；桌機沒有受保護 Oracle profile，未查 MESTEST／猜 CREATE，未連 PostgreSQL／未做正式 API/schema。SS512、SS513 已接續完成；下一項 SYS SS601「監控節點設定」。接續工作詳 [公司端交接檔](CODEX_HANDOFF_OFFICEPC.md) 與 [SS511 規格](modules/SYS/數據封存_SS511.md)。公司端不連 YMES PostgreSQL、不做正式 API/schema／部署。

## 前次全清冊接續狀態（2026-12-03）

SYS SSB01／SSB04 與 ISU IU101–IU104、IU201–IU203 已完成公司端 Vue DEV、來源規格與家用端 handoff。IU202 的 JobLog／LogDetail 缺可信 Oracle DDL／metadata，未猜 DDL。詳 [IU202 規格](modules/ISU/簽核記錄查詢_IU202.md)、[公司端待辦](../todolist_officepc.md) 與 [家用端待辦](../todolist_homepc.md)。全清冊比對後下一個缺模組規格項目為 OP104「作業站基本資料」。公司端不連 YMES PostgreSQL、不做正式 API/schema／部署；完成一項即正常 commit/push，再接續下一個缺規格模組。

## 後續最新進度（2026-12-02）

2026-12-02 最新進度：SYS SSP02「晶圓針測等級基本資料」公司端已完成 WinForms／package Service／Core 核對、Vue DEV、規格及家用端 handoff。repo 缺 `TBL_CPSYSBIN` 可信 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。依清冊下一項 SYS SSP01「晶圓針測資料匯出設定」，詳 [SSP02 規格](modules/SYS/晶圓針測等級基本資料_SSP02.md)、[公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md)。

2026-12-02 最新進度：SYS SS503「簽核控制表單」公司端已完成來源核對、Vue DEV、規格與家用端 handoff。repo 缺 `TBLSYSISSUECONTROLFORM` 可信 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。依清冊下一項 SYS SSP02「晶圓針測等級基本資料」，詳 [SS503 規格](modules/SYS/簽核控制表單_SS503.md)、[公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md)。

2026-12-02 最新進度：SYS SS502「簽核狀態變更」公司端已完成 WinForms／Standard 與 Customer Production Service／Core 核對、Vue DEV、規格與家用端 handoff。repo 有 TBLOEMOBASIS、TBLOEROBASIS 來源 DDL／Create-only；部署端 IssueOption=1 的完整 IssueTable 清單未核，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜其他表；未連 PostgreSQL／未做正式 API。下一項 SYS SS503「簽核控制表單」，詳 [SS502 規格](modules/SYS/簽核狀態變更_SS502.md)、[公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md)。

2026-12-02 最新進度：SYS SS404「日誌總覽」公司端已完成來源核對、Vue DEV、規格及家用端 handoff。EventLog 沿用 WP109 DDL；repo 缺 TBLSYSERRORLOG、TBLMESAUTORUNLOG、TBLERPTRANSACTIONLOG DDL／metadata，桌機無受保護 Oracle profile，未 live 查／未猜 schema；未連 PostgreSQL／未做正式 API。下一項 SYS SS502「簽核狀態變更」，詳 [SS404 規格](modules/SYS/日誌總覽_SS404.md)、[公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md)。

2026-12-02 最新進度：SYS SS403「外部系統整合交易紀錄」公司端已完成來源核對、Vue DEV、規格及家用端 handoff。repo 缺 TBLERPTRANSACTIONLOG／TBLERPTRANSACTIONXMLLOG DDL／metadata／CREATE-only，桌機沒有受保護 Oracle profile，未 live 查、未猜 schema；未連 PostgreSQL／未做正式 API。下一項 SYS SS404「日誌總覽」，詳 [SS403 規格](modules/SYS/外部系統整合交易紀錄_SS403.md)、[公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md)。

公司端已完成 SYS SS402「錯誤記錄」來源核對、Vue DEV、規格與家用端 handoff；repo 缺 `TBLSYSERRORLOG` DDL／metadata／CREATE-only，未連 PostgreSQL／未猜 schema。最新接續點 SYS SS403「外部系統整合交易紀錄」，詳 [公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md) 及 [SS402 規格](modules/SYS/錯誤記錄_SS402.md)。

公司端已完成 RT706「描述語言報表查詢」、RT707「訂閱管理」、RT708「報表索引」、RT902「工單作業站資源檢視」、RT903「產品作業站資源檢視」、AT101「排程設定」、AT102「排程歷史紀錄查詢」、ATB01「B2B排程設定」及 ATB02「B2B排程歷史紀錄查詢」的 WinForms／Service／Core 核對、Vue DEV 假資料互動、規格與家用端 API handoff，見各自模組規格及兩端 TODO。RT706／RT902／RT903 共用設定／稽核表與 RT707 三張訂閱表、RT708 三張索引表、AT101 的 TBLMESAUTORUNJOB／TBLMESAUTORUNQUEUE、AT102 的 TBLMESAutoRunLog、ATB01 的 TBL_BB2BSCHEDULEJOB／TBL_BB2BSCHEDULEQUEUE、ATB02 的 TBL_BB2BTransactionLog／TBL_BB2BTransactionDataLog 同版 DDL／metadata 未找到；RT902／RT903 固定 ReportID 的實際 ReportBasis／ScriptCondition／ReportScript／業務表設定也未在 repo，且本機受保護 Oracle attachment 不存在；未連 MESTEST，也未猜 DDL。ATB02 靜態檢閱完成，接著依 FunctionKey 清冊盤點下一個未完成項目。以下 2026-11-24 以下的進度為當時交接史，當前狀態以本段及最新待辦為準。

2026-12-02 前項進度：SYS SS309「序號規則設定」已完成 THEIL WinForms／Service／Core 核對、Vue DEV、規格與家用端 handoff；沿用 WP801 Basis／Detail DDL，`TBLSYSSERIALCONFIG` 與 THEIL `XX_TBLSPCBULIST_THEIL` 原生 DDL 缺件，桌機沒有受保護 Oracle profile，未 live 查／未猜 DDL。未連 PostgreSQL／未做正式 API/schema，詳 [SS309 規格](modules/SYS/序號規則設定_SS309.md)、[家用端待辦](../todolist_homepc.md) 與 [公司端待辦](../todolist_officepc.md)。SS310 已接續完成。

2026-12-02 前項進度：SYS SS308「Bin基本資料」已完成 Vue DEV／規格／handoff；確認 Bin 刪除會檢查 19／20 張動態欄位表與 9 類固定引用，桌機缺受保護 Oracle profile，沿用 repo dictionary-derived DDL 並記錄 GET_DDL 失敗限制。未連 PostgreSQL／未做正式 API/schema，詳 [SS308 規格](modules/SYS/Bin基本資料_SS308.md)。SS309 已接續完成。

## 後續歷史進度（2026-11-24）

本檔下方的 WP401 起始指示是 2026-11-20 當時的歷史接手點。公司端後續已完成 SPC SC501 及 INV IV101、IV102、IV103、IV201、IV202、IV207、IV203、IV208、IV205、IV210；最新狀態和家用端具體工作請看 [公司端待辦](../todolist_officepc.md) 與 [家用端待辦](../todolist_homepc.md)。下一項依選單清冊列序為 IV206「開立退料單」。本輪 `main` 僅交付公司端 DEV／規格，不包含 PostgreSQL/API/schema 實作。

## 立即接手

這是公司筆電接回桌機任務後，完成 WP509、WP106、WP109、WP112 的最新狀態。使用者要**完整復刻 MES 全部第一層選單及其功能**：公司端以 WinForms／Service／Core 原碼為準，用 Vue 3 DEV 假資料完成畫面與可模擬的互動，缺表時唯讀查 Oracle MESTEST DDL/metadata，提供 PostgreSQL CREATE-only 與正式 API 規格給家用端。可先簡化真外部交易，但要在模組規格中明確記錄。每個段落正常 commit/push 到 `souaix/YMES` 的 `main`，不要 force push。先前誤發的 vendor DLL 問題已由使用者取消，**不要接該任務**。

桌機可依此順序直接開始：

1. 在桌機 YMES clone 執行 `git fetch origin main`、檢查 `git status`，乾淨時 `git pull --ff-only origin main`。本交接整理前，筆電本地與 GitHub `main` 已核對為 `ba2012194debba17f8b124ed3972d86ded3ab247`，工作樹乾淨；本交接文件自身另有後續提交，**以桌機 pull 後的最新 main 為準**。若桌機有未推工作，先比對，不要覆蓋。
2. 讀本檔、[原公司端交接](CODEX_HANDOFF_OFFICEPC.md)、[公司待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md)、[選單清冊](MES_MENU_FUNCTION_INVENTORY.md)及[規格索引](MODULE_REPLICATION_SPEC_INDEX.md)。原交接中較早的「下一功能」是歷史記錄，以本檔和最新待辦置頂段落為準。
3. 下一個尚無 Vue 路由的 WIP 選單功能是 **WP401 `OS CREATE`「外包單開立」**。原 Form 在筆電 `D:\iMES\CSiMES\STD\MESWin\WIP\WP_OS\frmWIPOS.vb`，另有 `frmWIPOSBasisDef.vb`；桌機先找自己的 MES source checkout，追 Form/Service/Core。清冊所列 WIP 其餘未有路由的主要功能為 WP402/403/404 外包處理、WP901–909 及 WP911–913/915/916 例外處理；逐一對照清冊、現有 `web/src/App.vue` 和模組規格，不重做已完成頁。
4. 對每項完成 Vue DEV、`docs/modules/...` 規格、`database/reference/...` 的原 Oracle DDL/metadata與需要的 PG CREATE-only、兩端 TODO，再核差異與 GitHub 遠端，正常推送。家用端新增正式 API/PG 提交可能同時到來；每次同步前重查 remote，不覆蓋它們。

## 筆電接回後完成並推送的四項

| 功能 | Git commit | 公司端交付與限制 |
|---|---|---|
| WP509 未解除異常單 | `673a3fb` | `/YMES/WIP/ErfUnreleased`、[規格](modules/WIP/未解除異常單.md)、Oracle `XX_TBLQCHOLDPRIV` 原 DDL/metadata 與 PG CREATE-only。DEV 分併批/OCAP 子窗是簡化；正式群組權限與 ERF/Lot 原子交易交家用端。 |
| WP106 使用者登入（上工）資訊 | `d96b80d` | `/YMES/WIP/OperatorOnline`、[規格](modules/WIP/使用者登入資訊.md)，共用 WP104/105 DEV State/Log，三種 place 查詢與 SignOut。無新直接表。 |
| WP109 特殊生產需求維護 | `8f4b96d` | `/YMES/WIP/SwrBasis`、[規格](modules/WIP/特殊生產需求維護.md)、`database/reference/mestest_wip_wp109_*`：SWR Basis/Detail/共用 Serial 三表原 DDL/metadata與 CREATE-only。DEV 附件只存檔名；正式 API 須處理 PENDING 作廢假成功、JOIN 重複核准、序號競爭與附件完整讀寫。 |
| WP112 工單撤派工 | `ba20121` | `/YMES/WIP/UndoDispatch`、[規格](modules/WIP/工單撤派工.md)、`database/reference/mestest_wip_wp112_*`：MaterialLot、SYSSerialCreateMax、MO OS、ZPPT0025A/B/C1 六表原 DDL/metadata與 CREATE-only。DEV 只示意逐批 Lot 狀態，沒有真 SAP/Log/Inventory；原 Core 實寫 `THSAP.*@SAP_DBLINK`，外部表契約未驗。正式端 provider 未具備時不得回交易成功。 |

WP510、WP511 以及更早的 WIP/OE/主檔進度在原交接、規格索引及 Git 歷史。以上四項均只做公司端 DEV/規格/DDL handoff，**沒有**宣稱正式 API、PostgreSQL migration 或部署完成。WP109/WP112 由筆電透過 PowerShell 5.1 + 受保護 Oracle profile 直連，只讀 `DBMS_METADATA.GET_DDL`、`ALL_TAB_COLUMNS`/`ALL_CONSTRAINTS`/`ALL_INDEXES`/`ALL_TRIGGERS`，沒查業務列或執行 Oracle DDL/DML。`git diff --cached --check` 通過；**未執行 build/test/browser**，桌機若未被使用者要求驗證，照既有公司端交接先以靜態核對為主。

## 環境與分工

- 公司筆電 YMES clone：`D:\YMes`，MES 原碼：`D:\iMES\CSiMES`；桌機先核本機 clone/source 路徑，不假設相同。`web/` 是 Vue 3，API 在 `src/YMes.Api/`（.NET 9），Web/API 分離。左側三層選單、右側功能頁，KD 黃色系；來源以 Form/Designer/Service/Core 為準，不只看截圖。
- 公司桌機與筆電工作**相同**：讀原始碼、MESTEST 唯讀 DDL/metadata、Vue DEV 假 UI/邏輯、MD 規格和 home TODO。家用端工作：YMES PostgreSQL live schema/migration、正式 API、外部 provider、build/測試、部署與驗收；公司端不要連家用 PostgreSQL、設 `ConnectionStrings__YMes` 或 SSH 部署。
- Oracle 驅動在 MES checkout 的 `STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`。筆電使用受保護 JSON 的 `DatabaseConfigs.CS.Test.Mes.ConnectionString`，實際筆電 attachment 路徑及桌機 DPAPI profile 資訊見[原交接的 Oracle 連線與安全](CODEX_HANDOFF_OFFICEPC.md)；原紀錄指出桌機已以自身 Windows 帳號的 DPAPI profile 驗證 MESTEST 字典查詢。**不要把 IP、帳號、密碼、SID 或 profile 原文輸出／提交**。若桌機受保護設定不可用，告訴使用者缺的是哪個設定；不以 DBeaver 畫面抄 DDL，也不猜表結構。
- 筆電臨時 `D:\iMES\CSiMES\ymestage\wp109`、`wp112` 中的查詢 helper/工作複本**未提交**；交付的 source DDL/metadata/CREATE-only 和規格都已在 YMES repo。桌機只需 pull 最新 main 即可接續；查新表可依原交接方式自寫唯讀 PowerShell。
- 家用端最新既有正式進度在 `todolist_homepc.md` 的 ET103 段，先前 PostgreSQL/API 的驗收不代表 WP509/WP106/WP109/WP112 已正式完成。CREATE-only 是結構參照，家用端先核 live schema/history，才決定是否做 forward migration。

## 給桌機 Codex 的接續指令

> 這台是公司桌機。請 pull `souaix/YMES` 最新 `main`，先讀 `docs/CODEX_HANDOFF_DESKTOP_20261120.md`、`docs/CODEX_HANDOFF_OFFICEPC.md`、`todolist_officepc.md`、`todolist_homepc.md`。接著做 WP401 `OS CREATE` 外包單開立：核對 MES WinForms／Service／Core，以 DEV 假資料完成 Vue 3 畫面與邏輯；缺直接表就用桌機受保護 Oracle MESTEST 設定做唯讀 DDL/metadata，交 PostgreSQL CREATE-only 和 API 規格給家用端。持續依清冊完成尚缺功能，分段正常推送 GitHub；公司端不接 PostgreSQL/API/部署。WP112 已在 `main`，不要重做；先前 vendor DLL 任務已取消。

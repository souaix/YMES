# Codex handoff：公司端接續資料

最新接續點（2026-12-03）：PM `PM_ACCPLAN` 活動計畫資料視窗已核對 THEIL Form／inline Designer、`wsTHEIL.wsPM.LoadACCMaintenancePlan` 與 `MEStc_THEIL.clsPMBasis.LoadACCMaintenancePlan`；在 PM_ACCSOP 的 Plan Data 子視窗補足來源欄位 Grid、選取列與 DEV 假日期調整。詳 [PM_ACCPLAN 規格與家用端 handoff](modules/PM/PM_ACC保養計畫資料_PM_ACCPLAN.md)。FunctionKey `PM403` 與設備故障原因映射重複，依 FormName 區分；不新增獨立 MenuItem／路由，且 Plan Log 不屬於此視窗。INV `CUSRECEIVE` 已做 CSiMES／THEIL all-ref 精確路徑與目前 source tree 窄範圍表名搜尋，仍無指定 Form／DLL 路徑；較慢的符號內容歷史搜尋中止，因此來源缺口保留並依清冊略過，詳 [來源盤點](modules/INV/收料_CUSRECEIVE_來源盤點.md)。525 個 FunctionKey 與模組規格的文字比對沒有發現新的可接續缺項；僅 PRD99 匯出別名與 no-Menu 測試工具未命中，詳選單清冊。WAFERBANK vendor DLL 依先前決定不處理。桌機 Oracle profile 不存在，未猜 schema；未連 PostgreSQL／未做正式 API/schema。

2026-12-03 全清冊 route／spec 盤點補記：解析 553 個 Function rows，將 FunctionNo／功能名稱／FormName／ExecutionFile／FunctionKey 比對 579 個模組 MD 與 808 個 Vue／TS／JS 檔。WPP05 `P_GOLDENMAP FILE MANAGEMENT` 已以 FunctionKey `WPP05` 對應 `/YMES/WIP/GoldenMapFileManage`，非缺頁；`IVB01` 來料庫房管理也不是 CUSRECEIVE。沒有找到其他缺 Vue route 且來源可用的業務畫面。公司端仍待 CUSRECEIVE 同版 Form／Service／Core；WAFERBANK 已取消，COM_MESAPI 未掛選單，SSC01／TESTEXE 是測試工具。整套 YMES 尚未完成，家用端正式 API／schema／migration／部署及公司端 DDL／metadata 補件仍依待辦處理。此盤點為字串比對，未重新逐項驗收來源或 runtime。

2026-12-03 CUSRECEIVE 全機搜尋補記：搜尋 C:／D: 可讀程式與使用者目錄、File History、隱藏／忽略來源、回收桶及 Documents 下額外的 CSiMES clone。額外 CSiMES clone 22 refs 中，`XX_TBLINVCUSRECEIVE` 只出現在 `MEStc_THEIL_Acer.clsProduct.LoadCustomerBIN`（PDCUSTOMERDEVICE BIN lookup）；回收桶完整 THEIL clone 的 60 refs 沒有直接 CUSRECEIVE Form／Service／Core。沒有以此 lookup 推測收料流程；詳細搜尋範圍見 [CUSRECEIVE 來源盤點](modules/INV/收料_CUSRECEIVE_來源盤點.md)。

WPI05 來源再盤點（2026-12-03）：完整搜尋 `D:\iMES`、`D:\TP-iMes`、`D:\backup` 與 CSiMES／THEIL Git 歷史後，仍只有 `WP_I_EQP_AccessoryBasis.dll`，未找到對應 Form／`IC_FT_PKG` Service／Core 原始碼。找到的 `STD/MESWin/EQP/EP_AccessoryBasis` 是 EP203 配件基本資料（`wsEQP`／`TBLEQPACCESSORYBASIS`），與 WPI05 WIP 領用單不同。WPI05 DEV／規格仍依 DLL IL；詳細證據見 [WPI05 模組規格](modules/WIP/配件領用單維護作業.md)。來源缺口已記錄，照清冊繼續其他未完成項目。

INV `CUSRECEIVE` 再盤點（2026-12-03）：對 `D:\iMES`、`D:\TP-iMes`、`D:\backup`、`D:\software`、Documents／Downloads 做多種檔名、Form／Function 符號與 Git 歷史搜尋，仍無 `frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL.dll` 或直接 Service／Core。沒有可核對來源，不猜畫面／schema；原接續 PM099 已完成，繼續盤點後續尚未完成項目。詳 [CUSRECEIVE 來源盤點](modules/INV/收料_CUSRECEIVE_來源盤點.md)。

前一接續點（2026-12-03）：SYS SS602「監控程序設定」已核對 CSiMES／THEIL 六個 Form、CSiMES Standard／Customer Production／THEIL wsSYS Service、Standard／THEIL Query／Core 同 SHA，並核對 CSiMES／THEIL Monitor Agent 同 SHA。完成 `/YMES/SYS/MonitorServiceBasis` Vue DEV 主檔、File／InterFace／Error 明細；新增 [SS602 規格與家用端 API/schema handoff](modules/SYS/監控程序設定_SS602.md)。四張直接表同版可信 Oracle DDL／metadata 缺件，桌機受保護 Oracle profile／attachment 不存在，未查 MESTEST／猜 CREATE。Agent 動態組合錯誤 SQL，家用端需伺服器識別字 allowlist 與參數化。SS603 已接續完成。

更前接續點（2026-12-03）：SYS SS601「監控節點設定」已比對 CSiMES／THEIL Form，CSiMES Standard／Customer Production／THEIL Service 與 Standard／THEIL Query／Core 同 SHA；完成 /YMES/SYS/MonitorNodeBasis DEV 主檔與監控對象互動，並新增 [SS601 規格與家用端 handoff](modules/SYS/監控節點設定_SS601.md)。直接表 tblSYSMonitorNodeBasis、tblSYSMonitorNodeDetail 及刪除相依表沒有可信 repo DDL，桌機受保護 Oracle profile／attachment 不存在，未查 MESTEST 或猜 CREATE。SS602、SS603 已接續完成。

前一接續點（2026-12-03）：SYS SS513「外部集成測試」已核對 CSiMES／THEIL 同 SHA Form／Service／Core，完成 `/YMES/SYS/IntegratedTesting` DEV 管理介面與批次／單筆模擬。原系統 batch 會執行設定 SQL、呼叫外部 Web Service、可選 Lot Reverse；本 DEV 僅更新記憶體假資料，沒有網路／SQL／MES 呼叫。`tblSYSIntegratedTesting`／ERP setting 的可信 Oracle DDL／metadata 缺件，桌機受保護 Oracle profile 不存在，未猜 CREATE；詳 [SS513 規格](modules/SYS/外部集成測試_SS513.md)。下一項 SYS SS601「監控節點設定」。

前一接續點（2026-12-03）：SYS SS511「數據封存」已核對 CSiMES 編譯 Form／Designer／Basis Def／Relation／Config Def、Standard／Customer Production `wsSYS` 同 SHA 與 Standard Core `clsSYSUserLog`；完成五分頁 Vue DEV 合成設定和危險操作模擬，詳 [SS511 規格](modules/SYS/數據封存_SS511.md)。Core 引用 `TBLSYSARCHIVEBASIS`、`TBLSYSARCHIVERELATION`、`TBLSYSARCHIVECONFIG` 三張 relation，但 repo 無可信 DDL／metadata，桌機受保護 Oracle attachment 不存在，未查 MESTEST／猜 CREATE；未連 PostgreSQL／未做正式 API/schema。Form Confirm／Apply 密碼編碼不一致，Core 使用可逆 Base64，家用端 handoff 已列安全改造。SS512、SS513 已接續完成。

前一接續點（SS510）：表單控制項設定已完成；詳下方交接紀錄。

前一接續點（2026-12-03）：SYS SS510「表單控制項設定」已核對專案編譯的 inline Form／Designer、CSiMES／THEIL 同雜湊 `wsSYS`／`clsSYSFunction`，完成合成 Function／Control 清單、UpdateDBFlag 與 Description 編輯及 DEV manifest 掃描／儲存；詳 [SS510 規格](modules/SYS/表單控制項設定_SS510.md)。Core 確認 `tblSYSFunctionControl` 是實際 relation，但無可信 Oracle DDL／metadata，桌機受保護 Oracle attachment 不存在，未連 MESTEST／猜 CREATE。記錄 Generate 會載入 DLL／建立 Form／寫登錄、UpdateDBFlag 控制群組權限，以及 Upd 既存列只改 Description、FunctionNo+ControlName 與 Module／Form predicate 不一致。未連 PostgreSQL／未做正式 API/schema；SS511 已接續完成，詳上方最新接續點。

前次接續點（2026-12-03）：XX_PMACCRECYCLEGROUP_THEIL「PM_ACC 保養回收功能」已核對 THEIL Form／Designer 與 AccessoryApi consumer；完成掃碼／輸入、雙擊選取、CanSelect 防護與 Confirm Group DEV，詳 [規格](modules/PM/PM_ACC保養回收功能_XX_PMACCRECYCLEGROUP_THEIL.md)。本機未找到 AccessoryApi server Controller／Service／SQL/Core，CanSelect 規則、群組 side effect 與資料物件未知，未猜 DDL。PM_JACK 與已完成 PM303 共用 frmPMWoFinish／PM_WOFinish_EQM_THEIL.dll；已將 PM_JACK 路由到既有 WorkOrderFinish 頁面，不另複刻相同 UI。公司端只做 DEV 假資料與唯讀 Oracle metadata，不連 PostgreSQL、不做正式 API/schema／migration／部署。

**PRD PDI03「配件群組維護作業」公司端交付完成**：`D:\iMES`／`D:\TP-iMes` 找不到專用 Form／Designer 原始碼，但可讀部署 UI、IC_FT Service、Core DLL；以 x86 PowerShell 5.1 反射型別／方法並靜態解析 IL，未冒稱取得完整原始碼。完成 DEV 假資料群組樹、關聯 Grid、查詢、Add／Edit／Copy／Delete、核准狀態模擬與替代配件；`tblPRDAccessoryGroup`／`_Sub`／Release 及 EQP lookup 表缺可信 Oracle DDL／metadata，桌機無受保護 profile，未猜 CREATE。未連 PostgreSQL／未做正式 API/schema／migration／部署；後續 PDI01 已完成。

**PRD PDI01「產品設備限制維護」公司端交付完成**：以部署 UI／IC_FT Service／Core DLL reflection 和 Core IL 確認設備限制主表／log、配件限制主表／log、設備刪除的子配件刪除與雙 log、IssueState／ACCLevel／Copy 路徑。完成 Vue DEV 設備設定、查詢、歷程與配件限制維護。專用 Form 原始碼未找到，UI 方法本文部分受 `COM_Search` 相依組件限制；四張表缺可信 Oracle DDL／metadata，未猜 CREATE。未連 PostgreSQL／未做正式 API/schema／migration／部署；後續 GBOM 匯出已完成。

**PRD GBOM 資料匯出公司端交付完成**：[規格](modules/PRD/產品GBOM資料匯出_PRDGBOMEXPORT_OLD.md)記錄舊／新選單代碼共用啟動器、啟動器 FTP 更新流程、子程式兩 Grid 查詢與 Excel 匯出，以及 Vue DEV CSV 簡化。獨立程式只見部署 EXE／PDB、未找到 `.cs` 原始碼；沒有可信完整 SQL／表名／Oracle DDL，未猜 schema。一個硬編碼 FTP credential 曾意外顯示於本地靜態檢閱輸出，未提交 repository；請安全輪替。Oracle 連線字串未輸出或使用。

**SYS SSB01「測試項目主檔」公司端交付完成**：在本機 `D:\iMES` 核對 Industry Base `frmTestRecipeBasis`／Def、`wsSYS_Base`、`clsSYSMesParameter_Industry_Base`、`clsB_Basis_UPD`，追 OE／INV／WIP consumers；完成四種 IssueState、查詢、Add／Edit／Copy、DataStamp、逐筆硬／軟刪、direct／Pending／workflow callback 的 Vue DEV。repo 有 `database/reference/mestest_oe_wafer_test_recipe_source_ddl.sql` 與 PostgreSQL CREATE-only 參考，但桌機沒有可用受保護 Oracle profile，未 live 查 trigger、完整 index、BYTE／CHAR 語意或部署差異；未連 PostgreSQL／未實作正式 API／未執行 DDL。規格交接 class 1／2 動態 Summary／Log table、class 3 Raw Data DB、SSB02 field-conversion dependency、identifier allowlist、workflow／partial failure 與 delete-consumer 檢查，詳 [SSB01 規格](modules/SYS/測試項目主檔_SSB01.md)。依清冊下一項 SSB04「測試項目主檔_測試原始數據」。

**SYS SSB03「工單挑片資料來源維護表主檔」公司端交付完成**：在本機 D:\iMES 核對 inline Form／Def、Industry Base wsSYS_Base、clsSYSEng_Industry_Base、clsB_Basis_UPD，並追到 PRD／OE 與挑片規則 consumer；完成 FunctionNo 查詢、lookup、Add／Edit／Copy、多選硬刪的 Vue DEV。MESTEST 邏輯 DDL 與 PostgreSQL CREATE-only 已存在於 database/reference/mestest_prd_choose_wafer_source_ddl.sql、mestest_prd_choose_wafer_create.sql；桌機沒有連 PostgreSQL，未套 migration，家用端需先核 live schema。沒有受保護 Oracle profile，未額外 live 查 trigger／索引或部署版本差異；未猜 DDL、未實作正式 API。詳 [SSB03 規格](modules/SYS/工單挑片資料來源維護表主檔_SSB03.md)。清冊下一項 SSB01「測試項目主檔」。

**SYS SSB02「Autoloader欄名轉換設定」公司端交付完成**：在本機 `D:\iMES` 核對 Industry Base inline `frmALFieldConvertBasis`／Def、`wsSYS_Base`、`clsSYSEng_Industry_Base`、`clsB_Basis_UPD` 與 AutoLoader consumers；完成四種 IssueState、DocumentField 搜尋、Add／Edit／Copy、簽核模擬及依狀態硬／軟刪 DEV。`TBLSYSFIELDCONVERTBASIS` 缺 Oracle DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。記錄 DataStamp、Issue workflow、AutoLoader consumer 未過濾 Active 的來源風險；未連 PostgreSQL／未做正式 API。詳 [SSB02 規格](modules/SYS/Autoloader欄名轉換設定_SSB02.md)。SSB03 已接續完成；下一項 SSB01「測試項目主檔」。

**SYS SSP03「晶圓疊圖參數設定」公司端交付完成**：已在桌機本機 `D:\iMES` 核對 `frmMergeMAPParameter`／`frmMAPTemplateDef`、IC_CP_PKG `wsSYS`、`clsSYSEng` 與 `clsP_Basis_UPD`；完成參數設定、MAP Template 查詢及 Text／Binary／AOI Add／Edit／Copy／Delete Vue DEV。`tblSYSParameter` 沿用 WP208 refs；Basis／Text／Binary MAP Template tables 沿用 WPP07 refs；`tbl_BSYSMAPTPLDetail_AOI` 缺同版 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。密碼欄只用遮罩假值，規格註明 Base64 可逆及 server-side secret handoff；未連 PostgreSQL／未做正式 API。詳 [SSP03 規格](modules/SYS/晶圓疊圖參數設定_SSP03.md)。SSB02、SSB03 已完成；下一項 SSB01「測試項目主檔」。

**SYS SSP01「晶圓針測資料匯出設定」公司端交付完成**：核對 inline `frmWaferExportConfig`／Basis／Detail／Bin Def、`wsSYS`、Core `clsSYSEng`／`clsP_Basis_UPD` 與 WPP02 runtime consumer；完成 automatic Basis／Detail／Header／自訂 Bin mapping DEV。四張來源表 DDL／metadata 缺件，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。記錄 FunctionFlag=1、DataStamp、子表先刪後插、ItemNo 重排與 server path／FTP handoff，詳 [SSP01 規格](modules/SYS/晶圓針測資料匯出設定_SSP01.md)。SSP03、SSB02、SSB03 已完成；目前下一項 SSB01「測試項目主檔」。

**SYS SSP02「晶圓針測等級基本資料」公司端交付完成**：核對 IC_CP_PKG inline Form／Def、package wsSYS Service、Load／Delete `clsSYSEng` 與 Add／Edit `clsP_Basis_UPD`，並追到 `clsLot` Wafer Summary consumer；完成 BinNo 查詢、BinOrder 排序、Add／Edit／Copy／多選 Delete DEV。`TBL_CPSYSBIN` 缺可信同版 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。記錄 DataStamp、IssueState guard 註解、刪除無引用檢查及歷史 summary 影響，詳 [SSP02 規格](modules/SYS/晶圓針測等級基本資料_SSP02.md)。SSP01、SSP03、SSB02、SSB03 已完成；目前下一項 SSB01「測試項目主檔」。

**SYS SS503「簽核控制表單」公司端交付完成**：核對 inline Form／Def、Standard／Customer Production wsSYS 三方法、Core `clsSYSIssueTool` 與 runtime `clsKit.ExeIssueControl`；完成規則清單、Form 控制項 EditFlag 編輯及整份替換／刪除 DEV。repo 缺 `TBLSYSISSUECONTROLFORM` 可信 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。記錄整份替換交易語意待核及 Load 篩選 `Control`／writer `ControlName` 疑點，詳 [SS503 規格](modules/SYS/簽核控制表單_SS503.md)。依清冊下一項 SYS SSP02「晶圓針測等級基本資料」。

**SYS SS502「簽核狀態變更」公司端交付完成**：核對 inline Form／Designer、Standard 與 Customer Production wsSYS、Core clsSYSIssueTool／clsBasis_UPD；完成功能選取、條件預覽、列勾選、四種目標狀態與本機合成資料變更 DEV。repo 有兩個服務特別處理表的來源 DDL／Create-only；部署端 IssueOption=1 完整 IssueTable 清單未核，桌機無受保護 Oracle profile，未 live 查／未猜其他表；未連 PostgreSQL／未做正式 API。詳 [SS502 規格](modules/SYS/簽核狀態變更_SS502.md)。下一項 SYS SS503「簽核控制表單」。

**SYS SS404「日誌總覽」公司端交付完成**：核對 overview/detail Form、Standard／Customer Production Service 與 Core；完成月份查詢、四張摘要圖、分類明細四分頁 DEV。EventLog 沿用 WP109 DDL；repo 缺 TBLSYSERRORLOG／TBLMESAUTORUNLOG／TBLERPTRANSACTIONLOG DDL／metadata，桌機無受保護 Oracle profile，未 live 查或猜 schema；未連 PostgreSQL／未做正式 API。記錄日期上限只在 UI、明細 5,000 筆無排序、結束日補零缺漏，詳 [SS404 規格](modules/SYS/日誌總覽_SS404.md)。下一項 SYS SS502「簽核狀態變更」。

**SYS SS403「外部系統整合交易紀錄」公司端交付完成**：核對 inline Form／Designer、Standard／Customer Production Service 與 Core；完成 DEV 查詢、TakeXML 四頁籤、SaveXML。repo 沒有 TBLERPTRANSACTIONLOG／TBLERPTRANSACTIONXMLLOG DDL／metadata／CREATE-only，桌機沒有受保護 Oracle profile，未 live 查 MESTEST、未猜 schema；未連 PostgreSQL／未做正式 API。記錄 XML 搜尋會全載 XML 後記憶體比對、無分頁及 SQL 字串拼接風險，詳 [SS403 規格](modules/SYS/外部系統整合交易紀錄_SS403.md)。下一項 SYS SS404「日誌總覽」。

更新：2026-12-02。用途：在公司端桌電／筆電 Codex 開啟 YMES repository 後直接接續，不必重做已完成調查。

## 目前接續點（2026-12-02）

**SYS SS402「錯誤記錄」公司端交付完成**：核對 `frmUserErrorLog` inline Designer、Standard／Customer Production `wsSYS.LoadErrorLog`／`DelErrorLog`、Core `clsSYSUserLog`；完成等值查詢、日期範圍、全選、刪除選取與 Delete All DEV。repo 沒有 `TBLSYSERRORLOG` DDL／metadata／CREATE-only；桌機沒有受保護 Oracle profile，未 live 查 MESTEST，也沒有猜 schema。記錄 ErrorCode／ErrorType 只有 writer 欄位證據、午夜 EndDate 延伸、單列刪除無唯一鍵、Core 字串 SQL／無分頁風險，詳 [SS402 規格](modules/SYS/錯誤記錄_SS402.md)。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS403「外部系統整合交易紀錄」。

**SYS SS401「事件記錄」公司端交付完成**：核對 `frmUserEventLog` inline Designer、Standard／Customer Production `wsSYS.LoadEventLog`／`DelEventLog`、Core `clsSYSUserLog`；完成條件查詢、全選、刪除選取與 Delete All DEV。沿用 WP109 `TBLSYSEVENTLOG` metadata／CREATE-only，migration 0064 已有共享 provider，沒有新表；桌機沒有受保護 Oracle profile，本輪未 live 查 MESTEST。規格記錄無 PK 證據、秒級刪除可能連帶多筆、KeyValue 前綴查詢與 Delete All 等號不一致、Core 字串 SQL／無分頁風險，詳 [SS401 規格](modules/SYS/事件記錄_SS401.md)。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS402「錯誤記錄」。

**SYS SS311「序號調整」公司端交付完成**：核對 Standard Form／Def、Standard／Customer Production `wsSYS`、Core；完成 `function:SYS:SERIAL MAX ADJUST` 四種序號類別查詢、部分字串搜尋、單筆最大值編輯及多選刪除 DEV。沿用 WP112 `TBLSYSSERIALCREATEMAX` DDL／metadata／CREATE-only，沒有新增資料表；桌機沒有受保護 Oracle profile，未 live 查 MESTEST。記錄 NUMBER(19,0) 與 Int32 溢位、NULL 舊值無法編輯、`new == old` 會通過、Core 字串 SQL／無 CAS／無 affected-row check，以及逐筆刪除非原子風險，詳 [SS311 規格](modules/SYS/序號調整_SS311.md)。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS401「事件記錄」。

**SYS SS310「分批序號規則」公司端交付完成**：核對 Standard `frmSerialSplitLot`／Designer、Standard 與 Customer Production `wsSYS`、Core `clsSYSEng.InitSplitLotNo`／`InitNewSerialRuleSplitLot`；完成 `function:SYS:SERIAL SPLITLOT` DEV 三種模式、明細編輯／排序／刪除與 Apply。沿用 SS309／WP801 `TBLSYSSERIALRULEBASIS`／`TBLSYSSERIALRULEDETAIL` DDL／CREATE-only，沒有 SS310 專屬表；桌機沒有受保護 Oracle profile，未 live 查 MESTEST。記錄 Enable=0/1/2 runtime 分支、Apply 先刪明細後逐筆插入風險及 Core 查無 Basis 時空列索引疑點，詳 [SS310 規格](modules/SYS/分批序號規則_SS310.md)。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS311「序號調整」。

**SYS SS309「序號規則設定」公司端交付完成**：核對 THEIL Form／Def、Standard 與 Customer Production `wsSYS`、`clsSYSEng`／`clsBasis_UPD`，及 THEIL QCSerial 廠別清單 `wsSPC`／`clsSPC`；完成 `function:SYS:SERIAL RULE CONFIG` DEV 規則主檔／明細編輯、取樣、四類進階模式及廠別清單維護。沿用 WP801 `TBLSYSSERIALRULEBASIS`／`TBLSYSSERIALRULEDETAIL` MESTEST DDL／CREATE-only；`TBLSYSSERIALCONFIG`、`XX_TBLSPCBULIST_THEIL` 缺可信原生 DDL，桌機沒有受保護 Oracle profile，未 live 查或猜 DDL。記錄 basis/detail 及 Advanced 的非原子多次呼叫、THEIL Core SQL 字串拼接和家用端 API／schema handoff，詳 [SS309 規格](modules/SYS/序號規則設定_SS309.md)。未連 PostgreSQL／未做正式 API/schema；SS310 已接續完成，下一項 SYS SS311「序號調整」。

**SYS SS308「Bin基本資料」公司端交付完成**：核對 `frmBinBasis`／Def inline Designer、Standard／Customer Production `wsSYS.LoadBin`／`AddBin_ReturnBinErrorLog`／`DelBin_ReturnBinErrorLog`、`clsSYSEng`／`clsBasis_UPD`；完成 `function:SYS:BIN BASIS` DEV BinNo 搜尋、BinOrder 排序、新增／複製／Apply／Confirm、多選逐筆刪除及數量／引用守門模擬。沿用 repo 既有 MESTEST `TBLSYSBIN` source DDL／CREATE-only reference；原 source DDL 是 dictionary 重建且曾遇 GET_DDL ORA-03135／ORA-12571，桌機受保護 Oracle profile 不存在，本輪未 live 查。詳 [SS308 規格](modules/SYS/Bin基本資料_SS308.md)，內含 19／20 張動態 Bin 欄位表與固定引用檢查。未連 PostgreSQL／未做正式 API/schema；SS309、SS310 已接續完成，下一項 SYS SS311「序號調整」。

**SYS SS307「工單類別設定」公司端交付完成**：核對 Standard／Customer Production `frmMOTypeBasis`／Def、`wsSYS.Load/Add/Edit/Del/ApproveMOType`、`clsSYSEng`／`clsBasis_UPD`；追到 Serial Rule `MTC` 對 `MOTypeCode` 的取碼行為。完成 `function:SYS:MOTYPE BASIS` DEV 四狀態、MOTypeNo 搜尋、CRUD／Copy、多選逐筆 Delete／Approve。沿用 2026-11-19 MESTEST `TBLSYSMOTYPEBASIS` 原生 DDL／WP201 CREATE-only；受保護 Oracle profile 不存在，本輪未 live 查 Oracle。記錄 Add Service 沒驗 0–99、Edit／Approve 狀態假 success、Issue callback 表名 `tblSYSMOType`／`tblSYSMOTypeBasis` 不一致及刪除引用風險，詳 [SS307 規格](modules/SYS/工單類別設定_SS307.md)。未連 PostgreSQL／未做正式 API/schema；此項已完成。

**SYS SS306「元件屬性設定」公司端交付完成**：核對 Standard／Customer Production `frmComponentPropertyBasis`／Def、`wsSYS`、`clsSYSEng`／`clsBasis_UPD` 與 `clsLot.UpdComponentProperty` 單筆／批次 runtime；完成 `function:SYS:COMPONENT PROPERTY BASIS` DEV 四狀態、PropertyNo 搜尋、CRUD／Copy、多選逐筆 Delete／Approve 與 System／Other Table。三張表的 MESTEST source DDL 與 CREATE-only 已沿用 WP201／WP101 refs；桌機受保護 Oracle profile 不存在，本輪未 live 查 Oracle。記錄 ValueList key 誤指 MO、Core `ShowComponentProperty` TableType 篩選 typo、Other Table 只支援 `tblWIPComponentState`、動態欄位安全及 `COMPONENT PROPERTY` Issue flow，詳 [SS306 規格](modules/SYS/元件屬性設定_SS306.md)。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS307「工單類別設定」。

**SYS SS305「生產批屬性設定」公司端交付完成**：核對 Standard／Customer Production `frmLotPropertyBasis`／Def、`wsSYS`、`clsSYSEng`／`clsBasis_UPD` 及 `clsLot.UpdLotProperty_LotCreate`／`UpdLotProperty_OtherTable`；完成 `function:SYS:LOT PROPERTY BASIS` DEV 四狀態、PropertyNo 搜尋、CRUD／Copy、多選逐筆 Delete／Approve、System／Other Table。Repo 已有 2026-11-19 唯讀取得的 MESTEST `TBLSYSLOTPROPERTYBASIS` 原生 DDL 與 WP201 CREATE-only；批屬性值表沿用 WP101 refs。桌機受保護 Oracle profile 不存在，本輪未 live 查 Oracle。記錄無 Controlled 欄、Grid ValueList key 誤用 MO、`ShowLotProperty` TableType 篩選 typo、`LOT PROPERTY` 簽核及動態欄位 handoff，詳 [SS305 規格](modules/SYS/生產批屬性設定_SS305.md)。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS306「元件屬性設定」。

**SYS SS304「工單屬性設定」公司端交付完成**：核對 inline Form／Def、Standard／Customer Production `wsSYS`、`clsSYSEng`／`clsBasis_UPD` 及 `SetMOBasisState`／工單下線 runtime；完成 `function:SYS:MO PROPERTY BASIS` DEV 四狀態、PropertyNo 搜尋、CRUD／Copy、多選 Delete／Approve、System／Other Table。值表 `TBLOEMOPROPERTY[_RECIVE]` 可沿用 repo 原生 DDL，但定義表 `TBLSYSMOPROPERTYBASIS` 僅有推測草稿；桌機受保護 Oracle attachment 不存在，未 live 查 MESTEST／未猜 CREATE。Core Load TableType 條件誤用 DataType、DateTime／空值與動態欄位交易風險等詳 [SS304 規格](modules/SYS/工單屬性設定_SS304.md)。未連 PostgreSQL／未做正式 API/schema；當時接續 SYS SS305。

以下為先前 checkpoint 歷史記錄；上方為目前接續點。

**SYS SS102「系統功能」公司端交付完成**：標準 Form／Def、Customer／Standard Service wrapper、Standard Core、選單隱藏搬移與排序流程已核對；Vue DEV、DDL 比對與家用端 handoff 見 [SS102 規格](modules/SYS/系統功能_SS102.md)。既有 Oracle source DDL／YMES CREATE-only ref 可用，但桌機無本輪 Oracle profile，未 live 查 MESTEST；未連 PostgreSQL／未做正式 API。當時下一項 SYS SS103「系統資料表」（現已完成），接續 SS104。

**SYS SS201「系統參數」公司端交付完成**：核對 inline frmSYSParameterBasis、Standard wsSYS parameter batch／SMTP／SMS test methods 與 clsSYSParameter；Vue DEV／家用端 handoff 見 [SS201 規格](modules/SYS/系統參數_SS201.md)。本機已知 Oracle attachment paths 不存在，tblSYSParameter 無可信 DDL／CREATE-only，未 live 查 MESTEST／未猜 CREATE。DEV 不讀機敏密碼、不連資料庫或送郵件／簡訊；未連 PostgreSQL／未做正式 API/schema。舊 batch 以 ParameterNo 刪除再插入，PasswordRule 另呼叫 Del 後再 Upd，交易／唯一鍵及 server-side 授權待家用端核實。下一項 SYS SS202「MES參數」。

**SYS SS105「系統物件對應表」公司端交付完成**：核對 inline `frmObjectFileForm`／Def、Standard `wsSYS` wrappers、`clsSYSFunction`／`clsBasis_UPD` 與 runtime `clsObjectFile.LoadObjectFile`；DEV／家用端 handoff 見 [SS105 規格](modules/SYS/系統物件對應表_SS105.md)。Core 使用 `tblSYSObjectFile`，repo 無可信 DDL／CREATE-only，桌機無可用 Oracle profile，未 live 查 MESTEST、未猜 CREATE。舊 runtime 會以此表 ObjectId 查 DLL／起始 Form；Web 端不得動態載入任意 DLL，需固定核准 route allowlist。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS202「MES參數」。

**SYS SS104「系統建模」公司端交付完成**：標準 `frmFlowBasis`／Def／Draw／節點 Def、`wsSYS`／`wsOP` Service 與 `clsSYSFunction`／`clsBasis_UPD` Core 已核對；Vue DEV、三張表 DDL 缺口與家用端 handoff 見 [SS104 規格](modules/SYS/系統建模_SS104.md)。Repo first-phase FlowBasis／NodeBasis 欄位只是推測，FlowNodeXML CLOB DDL 也缺；桌機無可用受保護 Oracle profile，未 live 查 MESTEST、未猜 CREATE。家用端先核 live schema 並取得同版 DDL，再處理三語 XML 複製、DataStamp 與圖形保存交易。未連 PostgreSQL／未做正式 API/schema；下一項 SYS SS105「系統物件對應表」。

**SYS SS103「系統資料表」公司端交付完成**：標準 `frmSystemTable`／Def／Map／MapSelect、Standard／Customer Service wrappers、Standard Core 已核對；Vue DEV 與家用端 handoff 見 [SS103 規格](modules/SYS/系統資料表_SS103.md)。Core 引用的 `TBLSYSTABLEMAP`、`TBLSYSTABLEDESC`、`TBLSYSFORMDESC` 在 repo 沒有可信 DDL／CREATE-only refs；桌機無受保護 Oracle profile，未 live 查 MESTEST，未猜 CREATE。家用端先核 live PostgreSQL catalog，再依同版原生 DDL 決定 schema／API。SS104 已完成，下一項 SS105「系統物件對應表」。

**SYS SS101「系統模組」公司端交付完成**：來源、模組排序交易風險與家用端 handoff 見 [SS101 規格](modules/SYS/系統模組_SS101.md)。Oracle source DDL 與 CREATE-only reference 已在 repo；`TBLSYSMODULE` 同時是主選單目錄，刪除引用與重排併發／交易待家用端核實。桌機未連 PostgreSQL／未做正式 API；後續接續 SYS SS102。

**UR301「使用者代理人設定」公司端交付完成**：Form／Service／Core 缺件、代理人截止檢查及家用端 schema/API handoff 見 [UR301 規格](modules/USR/使用者代理人設定_UR301.md)。標準 Core `objUSRSecurity.SetUserAgent` 未找到；雖有 `TBLUSRUSERGROUP` source DDL，尚不能確認為本功能寫入目標。桌機無受保護 Oracle profile；未連 PostgreSQL／未做正式 API；UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

**UR302「取消使用者代理人」公司端交付完成**：全數／單筆取消的來源流程、Service 空 Agent 的未明確語意及家用端核對項目見 [UR302 規格](modules/USR/取消使用者代理人_UR302.md)。標準 Core `objUSRSecurity.DelUserAgent`／`LoadUserAgentJoinUserSecurity` 未找到；`TBLUSRUSERGROUP` 寫入關係仍待核。桌機無受保護 Oracle profile；未連 PostgreSQL／未做正式 API；UR303 已完成，下一項 UR304「代理人查詢」。

**UR303「代理現況查詢」公司端交付完成**：來源、Find 規則、Core 缺件及期限／代理方向待確認事項見 [UR303 規格](modules/USR/代理現況查詢_UR303.md)。標準 Core `objUSRSecurity.LoadUserAgent` 未找到；`TBLUSRUSERGROUP` 僅為候選關聯。桌機無受保護 Oracle profile；未連 PostgreSQL／未做正式 API；下一項 UR304「代理人查詢」。

**UR203「工作日曆樣板」公司端交付完成**：來源、實際工時計算、簽核／刪除缺陷與家用端 API handoff 見 [UR203 規格](modules/USR/工作日曆樣板_UR203.md)。repo 沒有可信主表 DDL，桌機無受保護 Oracle profile；家用端需核 live schema 及日曆 TemplateNo 關聯。未連 PostgreSQL／未做正式 API；下一項 UR204「廠區工作日曆」。
**UR202「班別基本資料」已完成**：詳細來源、互動、DDL 缺口與家用端 API handoff 見 [UR202 規格](modules/USR/班別基本資料_UR202.md)。桌機沒有受保護 Oracle profile，未查 Oracle；家用端既有 catalog 已記錄 ShiftBasis 表存在、複合主鍵與 app SELECT，ShiftExceptionTime／Exception Basis 結構仍待家用端核。未連 PostgreSQL／未做正式 API／schema；UR203「工作日曆樣板」已接續完成。


**UR106「變更密碼」公司端交付完成**：核對標準／Customer `frmChangePassword` 與 `wsUSR.ChangePassword`，完成 `function:USR:CHANGE PASSWORD` Vue DEV 假資料；記錄舊密碼只在 WinForms 端對 `gPassword` 快取比較、Service 只收新密碼，基礎 `objUSRSecurity.EditUserSecurity` Core source 缺件，以及桌面端呼叫前更新 `gPassword` 的失敗狀態風險。[UR106 規格與家用端安全 handoff](modules/USR/變更密碼_UR106.md)。未送出或保存密碼；UR101 已記錄 live 密碼欄為 `varchar(255)`，不新增資料表。未連 PostgreSQL／未使用 Oracle／未做正式 API/schema／部署。UR202–UR204 已接續完成；UR301 已完成，UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

2026-12-02 補記：UR201「部門基本資料」Form／Service／Core、Vue DEV 與規格已完成；沿用既有 MESTEST 14 欄 DDL／metadata，修正 PostgreSQL CREATE-only target 為 YMES，無新增 schema／migration。家用端按 UR201 模組規格接正式 API／簽核交易；UR202–UR204 已接續完成；UR301 已完成，UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

最新狀態：IEW IW101–IW105、USR UR101–UR106／UR201–UR204／UR301–UR304 與 SYS SS101–SS105、SS201–SS206、SS301–SS308 已完成公司端 Vue DEV／來源規格／家用端 handoff。多個資料表的 DDL／metadata 缺件詳各模組文件；公司端未連 PostgreSQL／做正式 API／migration。下一個未完成 FunctionKey 為 SYS SS309「序號規則設定」。

- RT705 已核對 inline `frmRPT_On_ReasonTopTen`／Designer、`wsReportEngine.Query` 與 `clsOnlineFunction.funRPTReasonTopTen`；完成 `/YMES/RPT/OnlineReasonTopTen` DEV 七種條件、日期欄切換、合成 lookup、Scrap／Defect 前九加 Others 與 Pareto／直條／圓餅／數量＋比率圖。LotBasis／LotLog_Report／Cont_Error／QCReasonBasis DDL／CREATE-only 沿 WP101／WP201／WP603／QC218 refs；桌機無受保護 Oracle profile，未 live 查 MESTEST。RPT 共用設定 DDL／`ON_REASONTOPTEN` 設定列缺 repo evidence，已記錄 SQL 字串串接、零投入量除零及 ReasonName N+1 疑點；未連 PostgreSQL／做正式 API/schema／build／test／browser。詳 [RT705 規格](modules/RPT/十大不良原因查詢_ONLINE_REASON_TOP_TEN_RT705.md)與[家用待辦](../todolist_homepc.md)。

- RT408 已核對 `frmQCDailyOutput`／Pareto inline Form／Designer、`wsRPT.LoadQCDailyOutput`、`clsReport.LoadQCDailyOutput`；完成 `/YMES/RPT/QcDailyOutput` DEV OP 多選、三種顯示模式、CheckOut 區間、Total／ErrorDetail 與 Pareto。來源表 DDL／CREATE refs 沿用 WP201／WP207／WP603／QC409／OP102／Operation，無新增 DDL 缺件。Core 多 ErrorNo 與 ERF 一對多差異已寫入規格。詳 [RT408 規格](modules/RPT/品管產量日報查詢_RT408.md)。

- RT409 已核對 inline `frmQCWeeklyOutput`／Designer、`wsRPT.LoadQCWeeklyOutput`、`clsReport.LoadQCWeeklyOutput`；完成 `/YMES/RPT/QcWeeklyOutput` DEV 月份／IPQC OP 查詢、週統計、客戶產品彙總、不良原因累積百分比與 CSV 匯出。來源 refs 沿用 WP101／WP201／WP207／WP603／QC409／QC218／PRD Product／Operation，無新增 DDL 缺件；桌機無 Oracle profile 未 live 查 MESTEST。Core 月末週界、重複 Checkout、ReasonName fallback 等疑點已列規格；未連 PostgreSQL／做正式 API/schema。詳 [RT409 規格](modules/RPT/品管產量週報查詢_RT409.md)與[家用待辦](../todolist_homepc.md)。

- RT701 已核對 inline `frmRPT_On_Production`、`wsReportEngine.Query`、`udOnlineReport.clsOnlineFunction.funRPTProduction`、`kcRPT.clsRPTBasis` Report Basis／Principle／VisibleField；完成 `/YMES/RPT/OnlineProduction` DEV 合成 lookup、條件驗證與產品×OP 產能矩陣。Source DDL 沿用 WP101／WP201／PRD Product／Operation，無新增直接表 DDL 缺件；`ON_PRODUCTION` 實際 Report Basis／VisibleField 設定不在 repo，桌機無受保護 Oracle profile 未 live 查 MESTEST。未連 PostgreSQL／做正式 API/schema。詳 [RT701 規格](modules/RPT/產品產能查詢_RT701.md)與[家用待辦](../todolist_homepc.md)。

- RT702 已核對 inline `frmRPT_On_CycleTime`、`wsReportEngine.Query`、`udOnlineReport.clsOnlineFunction.funRPTCycleTime`、`kcRPT.clsRPTBasis` 設定流程；完成 `/YMES/RPT/OnlineCycleTime` DEV PS 必填、各來源 filter、Start／EndTime 切換及產品×OP 累加週期矩陣。`TBLWIPLOTBASIS`／`TBLWIPLOTLOG`／Product／OP DDL refs 已存在，無新增直接業務表 DDL 缺件；`ON_CYCLETIME` Report Basis／VisibleField 設定列不在 repo，桌機無受保護 Oracle profile 未 live 查 MESTEST。週期採 Status=1 的 Σ(EndTime−StartTime)，小時二位小數且非平均；Core ProductNo-only 跨版本合併疑點已記規格。未連 PostgreSQL／做正式 API/schema、未 build／test／browser。詳 [RT702 規格](modules/RPT/產品生產週期查詢_RT702.md)與[家用待辦](../todolist_homepc.md)。

- RT703 已核對 inline `frmRPT_On_Yield`、`wsReportEngine.Query`、`udOnlineReport.clsOnlineFunction.funRPTYield` 與 `YieldContainDefect` 參數；完成 `/YMES/RPT/OnlineYield` DEV 產品×作業站良率矩陣、0／1 合成設定與選格後每日趨勢圖。查詢固定 Status=1／GoodQty 非 NULL，同時回傳 summary／EndTime 日別 Good／Scrap／Defect；直接表沿用 WP101／QC409／PRD Product／Operation／System refs，`ON_YIELD` 報表權限／VisibleField 設定列不在 repo，桌機無受保護 Oracle profile 未 live 查。Core 尾端 OP 空白 RowFilter、ProductNo 跨 Version 摺併、zero denominator 差異已記規格；RT402 `PRODUCT YIELD` 是另一功能。未連 PostgreSQL／做正式 API/schema／build／test／browser。詳 [RT703 規格](modules/RPT/產品良率查詢_ONLINE_YIELD_RT703.md)與[家用待辦](../todolist_homepc.md)。
- RT704 已核對 `frmRPT_On_PRDOPLot` 主查詢／批況／批歷程 inline Form、`wsReportEngine.Query` 及 `funRPTPRDOPLot`／`funRPTOPLotState`／`funRPTLotLog`；完成 `/YMES/RPT/OnlineProductOperationLot` DEV Product×OP 列數矩陣、PS 等條件、合成 lookup、批況 modal、LotLog 與人員事件。核心狀態限制 `(0,1,2,3,4,31,5)`；批歷程只讀 LotLog Status=1。沿用 WP101／QC409／WP201／WP207／Product／Operation refs；`TBLWIPCONT_LOTRECORD` 與 `ON_PRDOPLOT` Report Basis／VisibleField 設定缺 repo evidence，桌機無受保護 Oracle profile 未 live 查。已記錄 ProductNo 跨版 OP count 覆寫缺陷、OP 批況不受選中產品列限制、31／5 狀態空白。未連 PostgreSQL／做正式 API/schema／build／test／browser。詳 [RT704 規格](modules/RPT/產品作業站總批數查詢_RT704.md)與[家用待辦](../todolist_homepc.md)。

- RT101「報表群組基本資料」、RT102「報表基本資料」、WPI05「配件領用單維護」、RT103「報表原則設定」、RT104「使用者定義報表」、RT301「工單現況資訊查詢」、RT302「生產現況查詢」、RT303「作業站生產現況查詢」、RT304「產品作業站現況查詢」、RT305「客戶產品作業站現況查詢」、RT306「產品作業站現況&良率報表」、RT308「包裝現況查詢」、RT309「包裝歷程查詢」、RT401「產品作業站良率查詢」、RT402「產品良率查詢」、RT403「產品入庫月報明細查詢」及 RT404「生產批歷程明細查詢」、RT405「生產批歷程及現況查詢」均已完成公司端 DEV／規格 handoff。WPI05 2026-12-02 已擴大搜尋 `D:\iMES`、`D:\TP-iMes\iMES_THEIL_TP`、`D:\TP-iMes\DEV_SILVA` 的 hidden／ignored 檔案：指定 Form／Service／Core DLL 存在，另有 IC_CP_PKG 的相似 C# source；指定 IC_FT_PKG／`frmEQPAccessoryBasis` 原始碼仍未找到，package 差異已記入規格。詳見各模組規格索引。
- RT103 的直接表 `tblRPTReportPrinciple`、`tblRPTVisibleField`、`tblRPTTableCondition`，以及 RT104 使用的 `tblRPTReport`，可信 Oracle DDL／metadata 均未在 repo refs 找到；桌機受保護 Oracle profile 目前不可用，未猜 CREATE。公司端仍不連 PostgreSQL、不做正式 API/schema、不部署。
- RT309 已核對 `frmRPT_MOPackingLog` inline Designer、`wsRPT.LoadMOPackingLevel`／`LoadMOPackingLogBy*`、`clsReport` Core；完成批號／指定層級的事件歷程樹。沿用 WP601 `TBLINVPACKLOG` source DDL／metadata，無新增 CREATE 需求。桌機沒有受保護 Oracle profile，未 live 查 MESTEST；未連 PostgreSQL／做正式 API/schema。WPI05 擴大來源搜尋已記錄；RT401／RT402／RT403／RT404／RT405 已完成，RT406 已完成，下一項 RT407「分併批歷程圖」。
- RT401 已核對 frmYieldReport／明細 Form、wsRPT.LoadYieldReport／LoadYieldReportDetail 與 clsReport Core；DEV、規格及家用端唯讀 API handoff 已完成。沿用 WP101／WP201／WP603 與 Customer／Product／OP／SystemParameter／PRS／QC Reason refs，無新增 CREATE。未用 Oracle profile live 查詢、未連 PostgreSQL／做正式 API/schema。RT402／RT403／RT404／RT405 已接續完成，RT406 已完成，下一項 RT407「分併批歷程圖」；詳各模組 handoff。
- RT402 已核對 `frmProductYield`、`wsRPT.LoadProductYield`／`LoadProductYieldDetail` 及 `clsReport` Core；DEV、規格與家用端 API／schema handoff 已完成。`TBLINVWIPINVENTORY_SEMILog` 可信 source DDL／metadata 未找到，桌機無受保護 Oracle profile，未猜 CREATE；缺項與 Home catalog 核對要求見 [RT402 規格](modules/RPT/產品良率查詢_RT402.md)。未連 PostgreSQL／做正式 API/schema。RT403／RT404／RT405 已接續完成，RT406 已完成，下一項 RT407「分併批歷程圖」；詳各模組 handoff。
- RT403 已核對 `frmProductOutput_Month`／`frmProductOutputDtl_Month`、兩個 `wsRPT` Service 與 `clsReport` Core；DEV 覆蓋月份日欄、StockInStatus 負數扣回及明細。必要 `TBLINVWIPINVENTORY_SEMILog` 仍缺可信 DDL／metadata，無受保護 Oracle profile，未猜 CREATE；未連 PostgreSQL／做正式 API/schema。RT404／RT405 已接續完成，RT406 已完成，下一項 RT407「分併批歷程圖」。
- RT404 已核對 `frmLotLog_Report` inline Form／Designer、`wsRPT.LoadLotLog_Report`／`clsReport.LoadLotLog_Report`，並追報工 `wsWIP.LoadCont_Data`、Split／Merge 與 SWRReadLog Service／Core；DEV 覆蓋查詢條件、ShowType／DType、合計及依事件類型分流的明細。`RPT_LotHistory` 是專案自訂 View，可信 DDL／metadata 未找到；WP209／WP213 refs 僅涵蓋 `_BIN` 子表。桌機無受保護 Oracle profile，未猜 CREATE；未連 PostgreSQL／做正式 API/schema。RT406 已完成，下一項 RT407「分併批歷程圖」。詳 [RT404 規格](modules/RPT/生產批歷程明細查詢_RT404.md)。

- RT405 已核對 `frmRPTLotHistory` inline Form／Designer、`wsRPT.LoadLotHistoryInfo`／`clsReport.LoadLotHistoryInfo`；完成 DEV 歷程＋現況 union、lookup、條件驗證、分組排序與人員／設備顯示。來源表沿用 WP101／WP201／QC409／WP305／WP207／Operation／Product refs；桌機無受保護 Oracle profile，未 live 重查 MESTEST；未連 PostgreSQL、未做正式 API/schema。詳 [RT405 規格](modules/RPT/生產批歷程及現況查詢_RT405.md)。RT406 已接續完成，下一項 RT407「分併批歷程圖」。
- RT406 已核對 `frmLotLog_Report_Factory` inline Form／Designer、`wsRPT.LoadLotLog_Report_Factory`／`clsReport.LoadLotLog_Report_Factory` 與 `wsWIP.LoadCont_Data`；完成跨廠區 Lot／Component 查詢、LOTCREATE MaterialLot 單層回溯、明細與 PackList DEV。主查詢／多數明細沿用 WP101／WP112／WP201／WP302／WP305／WP603／Operation refs；Accessory、LotRecord DDL／metadata 尚缺，桌機無受保護 Oracle profile 未 live 查 MESTEST、未猜 CREATE。未連 PostgreSQL／做正式 API/schema。詳 [RT406 規格](modules/RPT/生產批跨廠區歷程明細查詢_RT406.md)。下一項 RT407「分併批歷程圖」。
- RT308 已核對 inline Designer／`frmRPT_MOPackingState`、`wsRPT.LoadMOPackingLevel`／`LoadMOPackingStateBy*`、`clsReport` Core；完成兩種包裝樹查詢預覽。WP601 有 `TBLINVPACKSTATE`／`TBLINVPACKLOG` DDL／metadata；Packing Rule Map 的 GET_DDL ref 有 ORA-03135 並標示邏輯重建。本桌機無受保護 Oracle profile，未 live 查 MESTEST；無新增 CREATE 需求。
- RT306 已核對 `frmProductYieldAndWIPState`／Designer、`wsRPT.LoadProductYieldAndWipStateReport`／`LoadYieldReportDetail`、`clsReport` Core；完成 DEV 圖表、彙總與明細預覽，規格記錄良率參數、OP filter 不一致與總計 InputQty 重複加總缺陷。可沿用 WP101／WP201／WP603、Product／OP／Customer／PRS／QC reason refs；沒有新 CREATE 需求。本桌機無受保護 Oracle profile，未 live 查 MESTEST。
- RT305 已核對 `frmWIPStageDailyReport` inline Designer／Form、`wsRPT.LoadWipStageDailyReport`、`clsReport.LoadWipStageDailyReport`，完成 DEV／規格／家用端唯讀 API handoff。詳 [RT305 規格](modules/RPT/客戶產品作業站現況查詢_RT305.md)。
- RT303 查詢沿用 `mestest_wip_wp101_*`、`mestest_prd_product_basis_*`、`mestest_operation_and_system_*` refs，無新增業務表需求；報表設定表與 `TBLSYSPARAMETER` 的同版 metadata 尚未補查。詳 [RT303 規格](modules/RPT/作業站生產現況查詢_RT303.md)。
- RT304 查詢沿用 `mestest_wip_wp101_*`、`mestest_wip_wp201_dependency_*`、`mestest_oe_work_order_*`、`mestest_operation_and_system_*` refs；`TBLWIPCONT_EQUIPMENT` source DDL／metadata 未找到，且受保護 Oracle profile 不可用，本輪未 live query／猜 DDL。詳 [RT304 規格](modules/RPT/產品作業站現況查詢_RT304.md)。
- RT301 已核對 `D:\iMES\CSiMES` 下 Form／Designer／`wsRPT`／`clsReport`，完成 Vue DEV 與規格。直接查詢表的 Oracle DDL／CREATE-only refs 已在 repo；本桌機沒有受保護 Oracle attachment，故未重新連 MESTEST。家用端 handoff 與欄位／查詢限制見 [RT301 規格](modules/RPT/工單現況資訊查詢_RT301.md)。
- RT302 主查詢及元件表沿用 `mestest_oe_work_order_*`、`mestest_prd_product_basis_*`、`mestest_wip_wp101_*` refs；本桌機沒有受保護 Oracle attachment，未重新連 MESTEST。報表 Basis／Principle／VisibleField／TableCondition 同版 DDL／metadata 尚缺，已列公司端 Oracle 補件待辦；詳 [RT302 規格](modules/RPT/生產現況查詢_RT302.md)。
- RT101 的 `tblRPTReportGroupBasis` MESTEST DDL／metadata 尚未取得：筆電 attachment 與桌機受保護 Oracle profile 在本桌機皆不可用，未猜 DDL。`tblUSRUserGroup` 沿用既有可信 reference。公司端仍不連 PostgreSQL、不做正式 API/schema、不部署。

## WP 系列公司端完成盤點（2026-12-01）

- WP628「取消入庫至 TipTopICD ERP」已完成 Form／Designer／Service／Core 核對、Vue DEV、規格及家用端 API handoff，詳見 [WP628 規格](modules/WIP/取消入庫至TipTopICD_ERP_WP628.md)。
- 已依 `MES_MENU_FUNCTION_INVENTORY.md` 盤點所有 WP FunctionKey；清冊列出的 WP 功能均已有公司端 DEV／規格交付，且可信來源缺項已具體記錄，沒有下一個待復刻 WP 項目。未取得之 Oracle DDL／metadata 與正式 API/schema handoff 仍由後續可用的受保護 profile／家用端分別處理。
- WP626、WP627、WP628 已各自 commit/push；最近完成項目為 WP628。公司端不接 PostgreSQL、不做正式 API/schema、不部署。

## WPP05–WPP07 MAP 共用來源補件（2026-12-01）

- WPP07 實際 MAP engine 位於 `D:\iMES\CSiMES\IC_CP_PKG\MESWin_IC_CP_PKG\COM\COM_WaferMAPLib\clsMergeMAPHandler.vb`，Form 使用 `RenderTextWaferMAP`、`RotateWaferMAP`、`MergeTextWaferMAP_To_TSKMAP`。檔案服務 provider 為 `D:\iMES\CSiMES\STD\MESWin\COM\COM_FileAccessLib\FTP\clsFileProvider.vb`，Factory 建 FTP／SFTP handler；Form 的 `wsSYS.LoadParameter` 提供 CP File Service 設定，敏感值沒有抄錄或連線。
- 已以 PowerShell 5.1＋ODP.NET 唯讀取得 8 張共用 MAP/template 表 MESTEST DDL／metadata；共 104 欄，只有 PK unique index，未發現 FK／trigger。檔案為 `database/reference/mestest_wip_wpp07_bump_map_source_ddl.sql`、`mestest_wip_wpp07_bump_map_metadata.txt`、`mestest_wip_wpp07_bump_map_create.sql`。本次沒有查業務資料或執行 Oracle DDL／DML。
- WPP07 原六張表已齊；WPP06 四張表的 DDL 已齊；WPP05 Golden MAP State／Log 同版 MESTEST DDL／metadata 均已齊。家用端先核 live PostgreSQL schema／migration，負責正式 API、正式 MAP engine／CP File Service 執行、檔案及資料庫失敗復原；公司端不連 PostgreSQL、不驗收正式 API、不設定 File Service 憑證。
- `ExecuteSQLNoneQuery_UPD` 的實作在目前可讀 checkout 未找到，因此 Core 多 SQL 寫入的 transaction／row-count／rollback 邊界仍未知。WPP07 Form 的 `LoadBumpMapMergeState` 仍有 serial／wafer 條件拼接錯誤；修正與可恢復交易需求已列在模組規格及家用端待辦。

## WPP05 Golden MAP Log 原生結構／Service 補件（2026-12-01）

- MESTEST 唯讀確認 State／Log 都由 `MESTEST` 擁有且存在；未查到同名或指向它們的 synonym。`TBL_PWIPGOLDENMAPFILELOG` DDL／metadata／CREATE-only 在 `database/reference/mestest_wip_wpp05_golden_map_log_*`；8 欄全 NOT NULL、PK `(ProductNo, ProductVersion, UploadDate)`、只有 PK index，無 FK／trigger/default/comment。Oracle DB charset 為 AL32UTF8，CREATE-only 加 `octet_length` byte 上限參考。
- 已補 Form→Service→Core 的 State 替換、Log append／update、Scrap 與遠端 FTP/SFTP 檔案操作順序；`UpdGoldenMAPFileLog` 條件沒有帶 UploadDate，可能更新多筆歷程。檔案及各 DB 請求分開，Form 未檢查部分 Service function 回傳；交易 executor 的 rollback／row-count 仍無法由現有 checkout 證明。完整 source refs 及 .NET Framework 4.6.2 `IFileManager` 限制見 [WPP05 規格](modules/WIP/Golden_MAP檔案管理.md)。
- 實際 File Service host、username、password、port 與遠端 path 都是 `wsSYS.LoadParameter` 讀出的系統設定，本次沒有記錄值或連線；WinForms 使用 FTP／SFTP provider，未在 WPP05 API Service／Core 中找到可直接作為 .NET 9 API provider 的引用。家用端需自行核查或提供受保護 server-side provider 與失敗復原。

## WP213 併批 helper／BYTE 長度補件（2026-12-01）

- 已直接追 `frmBR_LB_Merge_FT` → `wsWIP.Exe_Manual_LotMerge_Bin` → `clsLot.BR_Manual_LotMerge_Bin` → `SHR_Merge_Inherit`／可選 `SHR_Merge_Inherit_LoginState`，相關 source 行號及直接／間接表副作用見 [WP213 規格](modules/WIP/併批處理_等級.md)。MESTEST 唯讀確認 `FROMLOTSERIAL`、`TOLOTSERIAL` 是 `VARCHAR2(55 BYTE)`；PG CREATE-only 已補 octet-length 參考檢查。
- BR Go 完成會先回覆成功、保存 Status=4／LinkName；Form 關閉後另呼叫 `clsWIPKit.BRTransferLot` → `wsWIP.TransferLot`。轉站失敗回 `-1` 並顯示錯誤，呼叫端捨棄 return；不能把併批與轉站當同一交易。`ExecuteSQLNoneQuery_UPD` 實作仍未在此 checkout，無法證明 Core 的 transaction／rollback。
- 完整來源 handoff 也同步在 [公司端待辦](../todolist_officepc.md)、[家用端待辦](../todolist_homepc.md) 及 `docs/DATABASE_CONNECTION.md`；公司端未連 PostgreSQL，未做正式 API／migration／部署。

## WP ERP inventory Oracle metadata 補件（2026-12-01）

- 已使用使用者在本次對話提供的 MESTEST 連線資訊，以 Windows PowerShell 5.1＋ODP.NET 唯讀查得 `TBLINVFGDINBIN`、`TBLWIPGOODBINSTATE`、`TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN` 的 DDL／欄位／約束／索引／trigger metadata。未查業務資料列，未執行 Oracle DDL／DML。
- Oracle source DDL：`database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`；dictionary metadata：`database/reference/mestest_wip_wp626_wp627_wp628_metadata.txt`；PostgreSQL CREATE-only handoff：`database/reference/mestest_wip_wp626_wp627_wp628_create.sql`。家用端先比對 PostgreSQL live schema／migrations，勿直接把 CREATE-only 當 migration。
- 受保護 attachment/profile 仍不是桌機上的必要檔案；本次資料只於連線程序使用，沒有把密碼寫入 repo、檔案或輸出。GoodBin 應用規則仍待家用端按 `TBLSYSBIN` 與 TipTopICD Core 行為核對。

## WP627 公司端交接（2026-12-01）

- [x] 已核對 TTICD 專用 `frmInventory_ScrapStockIN_TTICD`／Designer、TipTop Create／Undo、`wsMES`、`clsWIP`／`clsINV`；完成 `/YMES/WIP/ScrapStockInTipTopIcd` DEV 頁及[規格](modules/WIP/不良品入庫至TipTopICD_ERP_WP627.md)。Source 0／1／2 對應 Lot Scrap／Component Scrap／Fail Bin，MES list 有傳 Source。
- [x] 已記錄 LotSerial 全量過帳、跨來源 BookingFlag 檢查、ERP Undo 失敗仍釋放 reservation、TipTop CloseLot 註解與程式差異、單號按鈕誤寫 `success/fail` 等來源風險。
- [x] WP603／WP215 已提供主要 source DDL references；三張 SCR inventory 目的表的 MESTEST DDL／metadata 已在 2026-12-01 唯讀補查，詳見本文件「WP ERP inventory Oracle metadata 補件」與 CREATE-only reference。WP627 開發提交當時未連 Oracle／PostgreSQL；之後 metadata 只讀補件未查業務列，未做正式 API/schema、未 build／test／browser。
- [x] WP627 公司端交付完成；WP628 已接續完成並推送，詳見上方 WP 系列公司端完成盤點。

## WP626 公司端交接（2026-12-01）

- [x] 已核對 `frmInventory_FGDStockIN_TTICD` Form／Designer、TipTop `CreateStockInData`／Undo、EAI `wsMES` 與 `clsWIP`／`clsINV`，完成 `/YMES/WIP/FgdStockInTipTopIcd` DEV 頁及[規格](modules/WIP/入庫至TipTopICD_ERP_WP626.md)。Form 直接呼叫 TipTopICD，MES 成功後才寫入本地 FGD／WIP 資料。
- [x] 已記錄整批 reservation、部分入庫無 reservation、ERP Undo 失敗仍釋放 BookingFlag、Pack Lot 的 ERP SysQty／MES InInvNum 不同、Good Bin active Core 缺落點，以及 `btnGetStockInNo` 把 `getReferenceNo()` 的 `success/fail` 寫進單號欄等來源風險。
- [x] FGD 單頭／detail／component DDL 沿 WP605、inventory／WIP／Lot 沿 WP201 references；WP626 功能提交當時尚未取得 Good Bin DDL，已於 2026-12-01 唯讀補查 `TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE`。未連 PostgreSQL、未猜 DDL、未實作／驗收正式 API/schema，未 build／test／browser。
- [x] WP626、WP627、WP628 公司端交付完成；WP 系列 FunctionKey 盤點已完成，沒有下一個待復刻 WP 功能。

## WP624 公司端交接（2026-12-01）

- [x] 已核對 inline Form／Designer `frmPRDPrtHisAndRePrt`、補印子 Form `frmLabelRePrint`、`wsWIP` 與 `clsLot`；完成 `/YMES/WIP/PrdPrintHistoryReprint` DEV 假資料頁，支援原列印／補印歷程查詢、條件篩選、LabelContent 快照、mapping、補印及列印／log 失敗情境。清冊原生功能仍是未掛入 MenuItem，DEV fallback 不等於正式選單開放。
- [x] 規格記錄 CustomerNo Core 條件被註解、SELECT * 無排序／分頁／上限、`ComponentNo` 未進 mapping 查詢、列印 helper warning 仍寫 log、實體列印與歷程寫入非原子、從 RePrintProgress 來源列仍可能新增記錄等來源行為；詳見 [WP624 規格](modules/WIP/產品列印歷程查詢及補印_WP624.md)。
- [ ] `TBLWIPLABELPRINTLOG`、`TBLWIPLABELREPRINTLOG` 與 label mapping 相關 Oracle DDL／metadata 尚無可信來源；桌機受保護 Oracle profile 不存在，未以 PowerShell 5.1＋ODP.NET 查 MESTEST，未猜 CREATE-only。家用端核對 live schema／migration、Function ACL、列印結果持久化及冪等／對帳流程；公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] WP624–WP628 公司端交付完成；WP 系列 FunctionKey 盤點已完成，沒有下一個待復刻 WP 功能。

## WP625 公司端交接（2026-12-01）

- [x] 已核對 `frmMTLPrtHisAndRePrt` inline Form／Designer、`frmMTLLabelRePrint`、`wsMTL`／`wsWIP`／`wsPRD` 與 `clsMTL`／`clsLot`／`clsWIP`；完成 `/YMES/WIP/MtlPrintHistoryReprint` DEV 頁及[規格](modules/WIP/物料列印歷程查詢及補印_WP625.md)。物料 LabelSource=5；補印重新取得目前標籤值，不使用歷史內容快照。
- [x] DEV 明示 Form `PlanFinishDateFrom/To` 與 Service `PrintDate_Start/End` 參數名不符，日期沒有限制原查詢；MaterialLotNo Core SQL 少左引號，輸入批號模擬查詢失敗。列印只在 helper 回傳「列印完成!」時寫 log，且原 PrintLog 更新／RePrintLog 新增的 transaction 與 affected rows 未證實。
- [ ] `TBLMTLLABELPRINTLOG`、`TBLMTLLABELREPRINTLOG` 等歷程表 DDL／metadata 尚缺可信來源；桌機 protected Oracle profile 不存在，未以 PowerShell 5.1＋ODP.NET 查 MESTEST。既有 `TBLMTLLABELMAP`／`TBLPRDLABELBASIS` DDL refs 見 MTL 規格，不代表歷程表 DDL 已到位。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] WP625–WP628 公司端交付完成；WP 系列 FunctionKey 盤點已完成。

## WP303 Production 唯讀 UI 接線（2026-11-30）

- [x] Production 頁使用獨立 `WipEquipmentConsumeStatusReadOnly.vue`，接登入保護的現況清單、設備 lookup、耗品定義 GET；清單／lookup 依 response headers 翻頁，支援載入、空結果、錯誤和 Close。
- [x] DEV preview 繼續使用原 `WipEquipmentConsumeStatus.vue` 全部假資料互動。Production 不讀 localStorage／fixtures，ADD／EDIT／Copy／DEL／ConsumReset 全部 disabled；本次只有 GET，不送寫入請求。
- [ ] 正式現況／設備 lookup 目前回空集合，待核准來源資料同步及登入操作時機可用，再用 app-browser 驗證正向查詢。僅靜態檢閱／`git diff --check`，未 build／test／browser、未呼叫 API、未連 PostgreSQL。

## WP304 Production 唯讀 UI 接線（2026-11-30）

- [x] `/YMES/WIP/EquipmentConsumeStatusLog` Production 已接登入保護的歷程、設備、耗品 GET API；App 注入環境 API Base URL。DEV 假資料／localStorage 互動保留，Production 不讀 fixtures、不寫資料。
- [x] 歷程查詢採台北 `+08:00` 含界日期、設備／耗品精確條件及完整日期區間安全條件；每頁 50 筆、最多 100，讀取 page headers 並提供翻頁。設備 lookup 由 API 篩選 IssueState=2／非 Chamber；耗品 lookup 跨所有 Equipment Type。
- [x] 規格索引、模組文件及兩端 TODO 已更新。詳 [WP304 模組規格](modules/WIP/設備耗品歷程.md) 與 [公司端待辦](../todolist_officepc.md)。
- [ ] 正式來源資料目前沒有可供正向查詢的業務列；待同步資料與登入操作時機可用後，再以 app-browser 驗證查詢、lookup 與分頁。本輪僅靜態檢閱／`git diff --check`，未 build／test／browser；公司端未連 PostgreSQL、未改 API/schema。

## WP305 Production 唯讀 UI 接線（2026-11-30）

- [x] Production 頁以登入 Cookie／no-store GET 接 equipment-type、equipment、Wait／Re QC candidates、QC List；設備查找支援 API page headers，並顯示載入、空結果與 API 錯誤。
- [x] DEV 模式仍使用原 `WipEquipmentOnlineQc.vue` 全部假資料互動；Production 使用獨立 `WipEquipmentOnlineQcReadOnly.vue`，不讀 fixtures／localStorage。Confirm／POST disabled，不寫正式點檢或 Task 資料。
- [x] 已更新 WP305 模組規格、索引、選單清冊及兩端 TODO。Check-in／NG 下機與多人簽退仍依賴尚缺的 `clsLot.SHR_COEquipment` 呼叫來源／交易契約；不猜測或模擬。
- [ ] 正式 lookup／Task 資料目前為空；待資料同步與登入操作時機可用後再做 app-browser 正向查詢。本輪僅靜態檢閱／`git diff --check`，未 build／test／browser、未呼叫 API、未連 PostgreSQL。

## 全案優先順序更新（2026-11-28）

- [x] OE 工單管理的公司端 Vue DEV／來源規格共 13 項已完成；正式 API／schema 由家用端依原 handoff 接手。使用者最新指示：WIP「在製品管理」優先於其他尚未開始的模組。公司端先做可核對來源的 WIP WinForms／DEV／規格；家用端先做待辦中可執行的 WIP schema／API／migration／整合／驗收工作，再處理非 WIP 項目。WP803 正式 UI 接線、WIPINV_CS DEV／規格 handoff 已完成；2026-12-01 對照客製 source tree 後仍只找到 API client，server／Service／Core source 缺失及搜尋範圍已記於 WIPINV_CS 規格與待辦。WP804 已完成；WPI05 是目前唯一待 Form／Service／Core 原始來源的 WIP 選單功能，來源到位後應優先接續。WPI05 缺來源期間，記錄缺項並按既定清冊繼續可做工作；發現其他可做的 WIP 即插隊。RT501 與 RT410 正式頁已接家用端唯讀 API／lookups，runtime 驗收待資料與操作時機；RT410 legacy 主／子設備時間邊界差異已核源並記錄。RT416／RT417／RT502／RT503／RT504／RT608 均已完成。OEE summary Oracle DDL 因桌機受保護 profile 不存在尚未取得；公司端不連 PostgreSQL、不實作正式 API/schema。

## WP307 Production 唯讀 UI 交接（2026-11-30）

- [x] `AreaShowMaster.vue` Production 分流至 `WipAreaShowReadOnly.vue`；DEV preview 與 SD108 原互動不變。Production 使用登入 Cookie GET 載入已核准 Base Area、layout relation、State／History filter options 及按 Query 的 Current／History；100 筆翻頁讀 API headers，含 loading／空結果／錯誤狀態。
- [x] Production 只讀；Login／Logout 停用。WP307 操作入口沿用 WinForms `EnterpriseNo=IMESTECH` 顯示條件；家用端尚無可信 enterprise claim／FunctionKey ACL，因此不可視為 server-side 授權完成。
- [x] layout API 未提供 AddFlow 座標、尺寸、顏色，Production 以 relation table 呈現包含關係，並在頁面標示這項簡化。History Core 使用 `LoginTime/LogoutTime >= start`、`<= end`；API end exclusive，UI 對結束值加一秒以相容 Oracle DATE 秒精度。
- [ ] WP307 正式表尚無資料；待授權登入操作時機與既有來源資料同步後，用 app-browser 驗證 Production 正向查詢。公司端未連 PostgreSQL、未改 API/schema、未做部署；本次未 build／test／browser。

## 公司端目前交接：WP601 包裝作業 Production 唯讀 UI（2026-11-30）

- [x] `App.vue` 已注入環境 API Base URL。`PackingMOLine.vue` Production 模式以登入 Cookie／GET 接上精確 MONo 或 PackingNo 的清單與分頁、包裝 Detail、完整階層、雙向直接 Relation、工單 packing rule、產品／規則 accessory 與 LotState；顯示 loading、空結果、400／401／404／409／503，不載入 DEV localStorage。
- [x] Production 模式只顯示唯讀查詢。PackConfig Confirm、Pack／Close、Combine、Unboxing、Delete 與 Label Print 均未接 writer，控制沒有開放；公司端未連 PostgreSQL。
- [ ] App 尚無可信 ComputerName 登入／裝置欄位，因此 Pack Config／Label Printer 兩支需 ComputerName 的唯讀 GET 尚未呼叫；取得產品環境提供的可信欄位後再接，不能用 browser fingerprint 或 DEV fixture 代替。
- [ ] 本次只做靜態檢閱與 `git diff --check`，未執行 build／test／app-browser、未直連資料庫。正式端尚無可正向查詢的 WP601 業務資料，API/UI 往返待授權測試資料環境驗證。Writer atomicity／rollback 與標籤 COM wrapper 仍由家用端依規格處理。

## 公司端目前交接：WP301 設備上料唯讀 API UI 接線（2026-11-30）

- [x] `WipEquipmentMaterialLoading.vue` 已由 App 注入環境 API base，Production 設備／工單查找與設備上料現況／巢狀元件讀取登入保護 GET；API 分頁、空資料、401／400／404／409／503 顯示均已接線。
- [x] Production 現況只按 EquipmentNo 查詢，指定 MO 不縮小現況 Grid（NewType=1）；正式模式不讀 DEV localStorage。DEV 假資料互動保留。
- [x] Mount、Unmount、序號交換及 Enter 寫入仍停用；本次只靜態檢閱，沒有 build／test／browser、直接連 PostgreSQL、驗收 API 或部署。
- [x] 2026-12-01 公司端以受保護 Oracle profile、PowerShell 5.1 + ODP.NET 唯讀取得 WP301 `TBLINVWIPINVENTORY_RAWLOG` MESTEST 原始 DDL／metadata／PostgreSQL CREATE-only；見 `database/reference/mestest_wip_wp301_rawlog_*`。未查業務資料列、未執行 Oracle DDL/DML。
- [x] 2026-11-30 的桌機 attachment／profile 狀態檢查是當日快照，當時 profile 未設定；RawLog DDL 待辦已由 12/01 查詢完成。writer API 與操作流程仍交家用端，正式寫入按鈕維持停用。
- [x] 歷史待辦所記 PM099 THEIL 專案來源缺口已於 2026-12-03 解決：已找到 PM_ACC 開立與下線 Form；下線 Service／Core 已核對並交付，開立功能續由公司端核對。詳細記錄見[公司端待辦](../todolist_officepc.md)。

## 公司端目前交接：RPT RT310 包裝拆並箱歷程查詢（2026-11-30）

- [x] 核對 inline `frmRPT_MOPackingCombineDismantle`／Designer、`wsRPT.LoadMOPackingCombineDismantle` 與 `clsReport.LoadMOPackingCombineDismantle`；完成 `/YMES/RPT/MoPackingCombineDismantleReport` DEV 假資料 From／To PackNo 前綴、MONo 精確、EventAction、可選含界日期查詢及 16 欄 Grid。[RT310 規格與家用端 API handoff](modules/RPT/包裝拆並箱歷程查詢_RT310.md)
- [x] 舊 Core 直接 `SELECT * FROM tblINVPackMergeLog`，字串串接、無條件／分頁／row cap；Form 再按 CreateDate 升冪排序。Designer 日期預設值為七天前至今日，但 checkbox 初始未勾，無條件時可能全表讀取。記錄事件 checkbox 預設錯誤 caption、月份註解與七日程式碼不一致。
- [x] Table 的 MESTEST metadata／DDL／CREATE-only 沿用 WP601 references；無 PK／unique key／index。Action=0／1 的拆箱／併箱語意沿用 WP601 Core 寫入來源；PackType 其餘 labels 未臆造。本次未連 Oracle／PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [x] Production UI 已用 `selectedEnvironmentConfig.apiBaseUrl` 接登入 Cookie／GET，保留 DEV preview，正式查詢要求至少一項條件，處理 loading、空結果及 400／401／404／409／503；Action／PackType 顯示來源代碼。API 不分頁、上限 500 筆。
- [ ] 僅做靜態檢閱，未 build／test／app-browser；登入環境的 Production UI/API 往返驗收待後續操作。Action／PackType 正式 ValueList label 仍待核實。
- [ ] WIP 仍優先，WPI05 來源缺失時依清冊繼續其他可核對功能；公司端不連 YMES PostgreSQL、不做正式 API/schema。

## 公司端目前交接：RPT RT801 生產批作業站製程特性值調整記錄（2026-11-30）

- [x] 核對 `frmCont_Attrib_AdjustLogQuery`／Designer、`wsWIP.LoadLotLog_ReportJoinLotBasis`／`LoadCont_Attrib_AdjustLog`、`clsWIP` Core；完成 `/YMES/RPT/ContAttribAdjustLogQuery` DEV 假資料、LotNo 必填查詢、Status=1 報工歷程、選取報工列、Detail 與 Lot／Component 特性明細分頁。[RT801 規格與家用端 handoff](modules/RPT/生產批作業站製程特性值調整記錄_RT801.md)
- [x] 舊 Form 對報工列按 StartTime 升冪排序；Detail 以 LogGroupSerial 查詢，ElementBasis 補 AttribName，Description 改名 AdjustReason。批與元件明細分別按 AttribNo／ComponentNo、ReviseDate 排序。
- [x] 異動歷程 MESTEST metadata／CREATE-only 已由 WP912 放入 repo，沿用其 references；未新連 Oracle 或猜 DDL。DEV 沒呼叫 Service／資料庫，未連 PostgreSQL、未實作正式 API／schema、未 build／test／browser。
- [x] Production UI 已接登入 Cookie／GET 報工與明細 API，使用 `X-Page`、`X-Page-Size`、`X-Has-More` 分頁；只讀，無修改操作，Production 不載入 DEV fixture。
- [ ] 靜態檢閱已完成；尚未 build／test／app-browser。正式 UI 往返驗收待後續有登入操作時機；API 目前無個別 FunctionKey claim。
- [ ] WIP 仍是全案最高優先；WPI05 原始 Form／Service／Core 未找到，沒有其他可核對 WIP 功能時按清冊接續其他模組，有新 WIP 來源即插隊。

## 公司端目前交接：WP913 生產批屬性調整（2026-11-30）

- [x] Production 使用登入 Cookie／GET 讀批摘要、批屬性、元件清單及所選元件屬性；分頁依 API page headers，Production 不載入 DEV fixtures。
- [x] Production 僅提供唯讀查詢；DEV preview 保留假資料 CRUD。正式頁未呼叫 definitions 或 writer endpoints；未 build／test／app-browser。
- [ ] `tblsyscomponentproperty` 正式定義表仍空，`IssueState`／排序及資料同步待核對；正式 writer UI 保持未開放，Production API 往返驗收待登入操作時機。

## 公司端目前交接：WP306 設備點檢歷程 Production 唯讀 UI（2026-11-30）

- [x] `/YMES/WIP/EquipmentQcListLog` Production 模式已接登入保護 Header／Detail GET；DEV localStorage／合成範例保留在 DEV 預覽，Production 不會回退假資料。
- [x] Header 查詢支援精確 EquipmentNo 或日期條件；日期可各自勾選，若未填 EquipmentNo 則要求起迄日期都提供，送台北時區明確 offset。每頁 100 筆並讀取 `X-Page`／`X-Has-More`，選列載入該點檢單全部 Detail，依最大 InputDataCount 顯示 D01–D10。
- [x] Edit 維持停用；WP305 writer／可信細粒度授權未就緒。靜態檢閱與 `git diff --check` 通過；未跑 build／test／browser。正式表目前無列，正式登入往返待有操作時機與資料同步後驗收。

## 公司端目前交接：RPT RT906 指標樹歷史資料查詢（2026-11-28）

- [x] 核對 `frmKPITreeLog`／Designer、`wsRPT.LoadEKBKPILog`、`clsRPTBasis.ShowEKBKPILog` 與 TargetType ValueList 呼叫；完成 `/YMES/RPT/KpiTreeLog` DEV 假資料精確樹名／日期查詢與 12 欄歷程 Grid。[RT906 規格與家用端 handoff](modules/RPT/指標樹歷史資料查詢_RT906.md)
- [x] 記錄 Form 要求樹名或日期至少一項、Start < End；Core 使用樹名等號與 `CreateDate > Start`／`< End`，無分頁／排序／上限，API 缺條件時可全表查詢。`tblEKBKPILog` source DDL／metadata 不在 repo；桌機 protected Oracle profile 不存在，未查 Oracle／猜 CREATE。
- [x] DEV 不呼叫 `wsRPT.LoadEKBKPILog`／Oracle／PostgreSQL；Script 欄固定假資料僅顯示、不執行。公司端未實作正式 API／schema、未 build／test／browser。
- [ ] 家用端先核 live `tblEKBKPILog` schema／權限與資料同步，再做 FunctionKey 授權、必要條件、日期跨度與筆數上限、參數化、CreateDate 次排序及 paging 的唯讀 API。
- [ ] WIP 仍優先；WPI05 原始來源缺失且沒有新可核對 WIP 項目時，繼續下一個可做清冊功能。

## 公司端目前交接：RPT RT904 指標樹基本資料設定（2026-11-28）

- [x] 核對 `frmKPITreeBasis`／inline Designer、Basis Def、Draw、KPI／Description Def、Report lookup、`wsRPT` Service、`clsRPTBasis` 與 `clsBasis_UPD`；完成 `/YMES/RPT/KpiTreeBasis` DEV 主檔查詢／CRUD／Freeze／Copy、樹節點／KPI／容忍值／說明控制項互動。[RT904 規格與家用端 handoff](modules/RPT/指標樹基本資料設定_RT904.md)
- [x] 五張 EKB 直接表 `tblEKBBasis`、`tblEKBDetail`、`tblEKBKPIDetail`、`tblEKBLimiteDetail`、`tblEKBReportMarketIndex` 的可信 Oracle DDL／metadata 未在 repo；桌機受保護 Oracle profile 不存在，未猜欄位／CREATE。記錄 `GetXML_CLOB` 未由 Service 傳 Core、false 分支欄位錯置、Delete 逐筆部分成功及 Save 多表交易範圍未確認。
- [ ] 家用端先核 live schema／migration；取得可信 DDL 後才確認 keys／型別／default／indexes 並實作安全 API。不得直接把 DEV 假資料或本文建議當 schema。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] WIP 仍維持全案優先；WPI05 Form／Service／Core 尚缺且沒有其他待補 WIP 選單功能可核對時，依清冊繼續下一個可用來源功能；新出現 WIP 來源即插隊。

## 公司端目前交接：RPT RT905 指標樹查詢（2026-11-28）

- [x] 核對 `frmKPITreeQuery`／inline Designer、`frmShowTreeQuery`、`wsRPT` detail／tolerance／log Service、`clsRPTBasis` 及 `wsReportEngine.LoadScriptConditionData` 呼叫；完成 `/YMES/RPT/KpiTreeQuery` DEV 凍結樹清單、唯讀樹圖、假實績／容忍值顯示、KPI 詳情、CSV 匯出與本機假 log。[RT905 規格與家用端 handoff](modules/RPT/指標樹查詢_RT905.md)
- [x] 記錄舊程式只在 client side 篩 `FreezeState=0`；Core detail 查詢接受 KPIType 但未用，Tolerance Service 未解析 KPINo；EKB log 日期比較是 Start／End 嚴格排除，無排序／分頁／必要條件限制。`tblEKBBasis`、`tblEKBDetail`、`tblEKBKPIDetail`、`tblEKBLimiteDetail`、`tblEKBKPILog` 可信 Oracle DDL／metadata 未在 repo，桌機 protected profile 不存在。
- [x] DEV 使用固定假實績，未執行 ActualValueScript、未呼叫 Report Engine／RT_Script／`wsRPT.AddEKBKPILog`，未連 Oracle／PostgreSQL；CSV 取代原 XLSX 是明確預覽簡化。公司端未做正式 API/schema、未 build／test／browser。
- [ ] 家用端先核 live schema／權限及可信 DDL，再規劃 server-side FreezeState=0 篩選、受限 KPI detail／tolerance 查詢、有界分頁及安全的實績執行／log writer。不可接受 browser 傳來的任意 SQL 或身份／時間欄位。
- [ ] WIP 仍優先；WPI05 原始來源缺失期間，若無新可核對 WIP 項目，接續下一個可用清冊來源功能。

## 公司端目前交接：RPT RT607 預計完工查詢（2026-11-27）

- [x] 已核對 inline frmPlanFinishTime_byLot／Designer、wsWIP.LoadPlanFinishTime_byLot、clsLot.LoadPlanFinishTime_byLot／LoadRunCardData；完成 /YMES/RPT/PlanFinishTimeByLot DEV 假資料 Lot 查詢、Lot header、九欄 Run Card 與累計估時。[RT607 規格與家用端 API handoff](modules/RPT/預計完工查詢_RT607.md)
- [x] Run Card／LotProcess／Lot／PRS／Module／ProductProcess／OP／Runtime／Area 的 Oracle MESTEST source DDL refs 均已在 repo；未新查 Oracle。Legacy runtime setup lookup 沒帶 DDL 中必填的 AreaNo；缺工時設定列仍顯示但時間空白且不推進累計，後續估算可能低估。家用端待核 live schema 並決定正式行為。
- [ ] 公司端未連 YMES PostgreSQL、未實作／驗收正式 API/schema、未 build／test／browser；無缺少的本功能 DDL。

## 公司端目前交接：RPT RT612 膠類歷程資料查詢（2026-11-28）

- [x] 核對 frmGumLogQuery／Designer、wsSMD.LoadInventoryBasis、wsSYS.LoadParameter、wsINV.LoadWIPInventory_RawLog、clsInventory.LoadWIPInventory_RawLog；完成 /YMES/RPT/GumLogQuery DEV 假資料父列／TIME child 查詢。[RT612 規格與家用端 API handoff](modules/RPT/膠類歷程資料查詢_RT612.md)
- [x] 記錄 Query 可空條件造成全表查詢；Core SQL 字串串接、無排序／分頁；From／End 僅日期值且 EndDate inclusive 到午夜。RawLog MESTEST DDL／metadata 已於 2026-12-01 唯讀補查，詳 `database/reference/mestest_wip_wp301_rawlog_*`；家用端須比對 live schema／同步狀態後才設計 API。
- [x] DEV 完成庫房與受 GumMaterialType 假設定限制的 MaterialNo lookup、status／批號前綴／EventTime 條件、展開明細及 Close。Form 的回溫／回冰 helper 沒有 UI event 呼叫，DEV 不暴露寫入；未連 PostgreSQL／未做正式 API／schema／build／test／browser。
- [ ] WIP 在製品管理仍是全案優先；WPI05 缺原始 Form／Service／Core。家用端先核 RT612 live schema／同步及條件／paging 安全；公司端不連 PostgreSQL、不做正式 API/schema。

## 公司端目前交接：RPT RT611 取消報工單_E10ICD（2026-11-27）

- [x] 已核對 E10ICD 專用 frmERPWorkReport_Cancel_E10ICD／Designer、wsRPT Summary／Detail／Undo／ReRun、wsERP_E10ICD EAI Service 與 clsReport Core；完成 /YMES/RPT/ErpWorkReportCancelE10ICD DEV。[RT611 規格與家用端 handoff](modules/RPT/取消報工單_E10ICD_RT611.md)
- [x] E10ICD Form/Core 與 RT610 流程近似，但使用 TBLERPWORKRPT_DETAIL_E10ICD、funCreateWOWorkReportData_E10ICD 與獨立 ERP service。Core GROUP BY 後只讀一筆 ERPNo；ERP 失敗仍 MES Undo；缺 job 仍設 Summary ERPFlag=2。
- [x] 缺 TBLERPWORKRPT_SUMMARY／DETAIL_E10ICD、TBLWIPCONT_EMPLOYEE_MULTIUSER、TBLMESAutoRunJob／Queue source DDL／metadata；桌機受保護 Oracle attachment 不存在，未查 Oracle／猜 CREATE-only。沿用 WP305 Equipment、WP201 LotLog refs。
- [ ] WIP 在製品管理仍是全案優先；WPI05 缺原始 Form／Service／Core。公司端不連 PostgreSQL、不做正式 API／schema；家用端依 RT611 handoff 核 live schema 並處理 E10ICD／MES 補償、多 ERPNo 及 no-job 語意；未執行 build／test／browser。

## 公司端目前交接：RPT RT610 取消報工單_T100（2026-11-27）

- [x] 已核對 T100 專用 frmERPWorkReport_Cancel_T100／Designer、wsRPT Summary／Detail／Undo／ReRun、wsERP_T100.ERPWorkReport_Cancel_T100 EAI Service 及 clsReport Core；完成 /YMES/RPT/ErpWorkReportCancelT100 DEV Summary＋Detail 與本機狀態模擬。[RT610 規格與家用端 handoff](modules/RPT/取消報工單_T100_RT610.md)
- [x] 記錄取消逐 Detail row 呼叫 ERP，不去重 ERPNo；T100 失敗仍繼續 MES Undo。Core 分組後只讀第一個 ERPNo，僅清該號在 TBLWIPLOTLOG_REPORT 的 ERPNo；ReRun 找不到 EAI AutoRun Job 仍將 Summary ERPFlag 設 2，DataEndTime 未使用。
- [x] 缺 TBLERPWORKRPT_SUMMARY／DETAIL_EAI、TBLWIPCONT_EMPLOYEE_MULTIUSER、TBLMESAutoRunJob／Queue source DDL／metadata；桌機受保護 Oracle attachment 不存在，未查 Oracle／猜 CREATE-only。沿用 WP305 Equipment 與 WP201 LotLog refs。
- [ ] WIP 在製品管理仍是全案優先；WPI05 缺原始 Form／Service／Core。公司端不連 PostgreSQL、不做正式 API／schema；家用端依 RT610 handoff 核 live schema 並先設計 T100／MES 寫入補償與多 ERPNo 清理規則；未執行 build／test／browser。

## 公司端目前交接：RPT RT609 取消報工單_TipTop（2026-11-27）

- [x] 已核對 frmERPWorkReport_Cancel／Designer、wsRPT Summary／Equipment／Detail 及 Undo／ReRun Service、clsReport Core；完成 /YMES/RPT/ErpWorkReportCancel DEV 三層查詢與安全的本機假 ERP／MES 狀態模擬。[RT609 規格與家用端 handoff](modules/RPT/取消報工單_TipTop_RT609.md)
- [x] RT609 ERP Summary／Equipment／Detail、ResourceShare、Employee MultiUser、AutoRun Job／Queue 的可信 MESTEST source DDL／metadata 缺少；桌機受保護 Oracle attachment 不存在，未查 Oracle、未猜 CREATE-only。Resource／Equipment 參照沿 WP403／WP305。
- [ ] WIP 在製品管理仍是全案優先；WPI05 缺原始 Form／Service／Core，繼續等待來源。公司端不連 PostgreSQL、不做正式 API／schema；家用端依 RT609 handoff 核 live schema 後再評估唯讀 API與 ERP/MES writes，未執行 build／test／browser。

## 公司端目前交接：RPT RT606 生產批資源檢視（2026-11-27）

- [x] 已核對 `frmResourceQuery`、`wsWIP.LoadSumOfResource_Valid`／`LoadSumOfResource_Valid_ByOP`、`clsLot.SHR_CalculateResource_Valid`／`SHR_CalculateResource_Valid_OP`；完成 `/YMES/RPT/LotResourceQuery` DEV Lot／Lot＋OP 雙模式、Resource／Material 雙表與 RESClass 合計。[RT606 規格與家用端 API handoff](modules/RPT/生產批資源檢視_RT606.md)
- [x] DDL refs 沿用 WP101／WP201／WP112／WP403／OPBasis；`TBLWIPSPLITCONTENT`、`TBLWIPMERGECONTENT`、`TBLWIPSUM_MATERIALSTATE` 原生 DDL／metadata 缺少，未猜 CREATE；未新查 Oracle、未連 PostgreSQL、未做 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema、歷程與 closed-lot Resource 來源後再接唯讀 API。

## 前項公司端交付：RPT RT605 工單耗用資源檢視（2026-11-27）

- [x] 已核對 `frmResourceQuery_byMO`、`wsWIP.LoadSumOfResource_Valid_ByMO`、`clsLot.SHR_CalculateResource_Valid_MO`；完成 `/YMES/RPT/MoResourceQuery` DEV Customer／Product／RO／MO 條件與 9 欄分組 Grid。[RT605 規格與家用端 API handoff](modules/RPT/工單耗用資源檢視_RT605.md)
- [x] 部分 DDL refs 沿用 WP101／OE／WP201／WP112／WP403／Customer／Product／MTL。`TBLWIPSPLITCONTENT`、`TBLWIPMERGECONTENT`、`TBLWIPSUM_RESOURCE`、`TBLWIPSUM_MATERIAL`、`TBLWIPSUM_MATERIALSTATE` DDL 缺少，未猜 CREATE；未新查 Oracle、未連 PostgreSQL、未做 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／同步及資源遞迴口徑，取得缺少的可信 DDL 後再接正式查詢 API。

## 前項公司端交付：RPT RT602 物料用於生產批查詢（2026-11-27）

- [x] 已核對 `frmCont_Material_byMaterial`、`wsWIP.LoadCont_Material_JoinLog`、`clsLot.LoadCont_Material_JoinLog`；完成 `/YMES/RPT/MaterialUsageByMaterial` DEV Material／Product、lookup、獨立時間範圍與 11 欄 Grid。[RT602 規格與家用端 API handoff](modules/RPT/物料用於生產批查詢_RT602.md)
- [x] 記錄 ProductNo legacy 映射與 `%` 提示／Core 等號差異；所需 DDL refs 沿用 WP201／WP112／MTL／PRD／OP。未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核對 live schema／資料來源並實作登入保護、參數化、bounded paging 唯讀 API；確認 ProductNo 與萬用字元正式語意。

## 前項公司端交付：RPT RT601 生產批使用物料查詢（2026-11-27）

- [x] 已核對 `frmCont_Material_byLot`、`wsWIP.LoadCont_Material_JoinLog`、`clsLot.LoadCont_Material_JoinLog`；完成 `/YMES/RPT/ContMaterialByLot` DEV 16 欄唯讀查詢。[RT601 規格與家用端 API handoff](modules/RPT/生產批使用物料查詢_RT601.md)
- [ ] 家用端先核 YMES live schema／同步，再實作必填 LotNo、登入保護、參數化、bounded paging 的唯讀 API；需釐清 MaterialLot join fan-out。公司端未連 PostgreSQL、未 build／test／browser。

## 前項公司端交付：RPT RT504 生產批執行法則查詢（2026-11-27）

- [x] 已核對三份相同 `frmRT_RuleLogQuery`（Form／Designer 同檔）、`wsWIP.LoadWIPRuleCheckLog`／`clsLot.LoadWIPRuleCheckLog`，以及 Rule No lookup 的 `wsPRD.LoadPRDOPRule`／`clsProduct.LoadPRDOPRule`；完成 `/YMES/RPT/RuleLogQuery` DEV 查詢頁。[RT504 規格與家用端 handoff](modules/RPT/生產批執行法則查詢_RT504.md)
- [ ] `TBLWIPRULECHECKLOG` Oracle source DDL／metadata 未在 repo；桌機無受保護 Oracle profile，未查 Oracle／猜 CREATE-only。`TBLPRDOPRULE` lookup source DDL 已在 `database/reference/mestest_prd_parameter_setup_source_ddl.sql`；家用端先核 live schema 與資料同步。

## 前項公司端交付：RPT RT503 等待生產批查詢（2026-11-27）

- [x] 已核對三份相同 `frmLotState_Wait`（Form／Designer 同檔）、`wsWIP.LoadLotBasisJoinState` 與 `clsLot.LoadLotBasisJoinState`；完成 `/YMES/RPT/WaitLot` DEV 八條件查詢與四種可見 lookup。[RT503 規格及家用端 handoff](modules/RPT/等待生產批查詢_RT503.md)
- [ ] 家用端先核 YMES live schema、資料同步及 OP lookup 欄位，再評估登入授權保護與參數化、穩定排序、分頁限量的唯讀 API；固定 `Status=2`、不加 LotState 條件。`TBLOPBASIS` 原生 DDL／metadata 未在 repo；桌機無受保護 Oracle profile，未查 Oracle／猜 CREATE-only。

## 前項公司端交付：RPT RT502 異常生產批查詢（2026-11-27）

- [x] 已核對三份一致的 `frmLotState_Hold`、`wsWIP.LoadLotBasisJoinState` 與 `clsLot.LoadLotBasisJoinState`；完成 `/YMES/RPT/HoldLot` DEV 八條件查詢及四種可見 lookup。[RT502 規格與家用端 handoff](modules/RPT/異常生產批查詢_RT502.md)
- [ ] `TBLOPBASIS` 原生 DDL／metadata 未在 repo；桌機無受保護 Oracle profile，未查 Oracle／猜 CREATE-only。家用端先核 live schema／lookup，再處理登入授權與分頁唯讀 API。

## 公司端已完成交接：RPT RT608 生產批資源檢視(分攤)（2026-11-27）

- [x] 已核對 `frmRPTLotResource_Share`（CSiMES／THEIL／DEV_SILVA 相同）、`wsRPT.LoadCont_Resource_Share` 與 `clsReport.LoadCont_Resource_Share`；完成 `/YMES/RPT/LotResourceShare` DEV 假資料及八類查詢條件。[RT608 規格與家用端 handoff](modules/RPT/生產批資源檢視分攤_RT608.md)
- [ ] `TBLWIPCONT_RESOURCE_SHARE` Oracle DDL／metadata 不在 repo，桌機受保護 Oracle profile 不存在；未查 Oracle／猜 CREATE-only。家用端先核對 YMES PostgreSQL schema／同步來源，再接正式登入授權唯讀 API。

## 公司端目前交接：RPT RT417 生產批下線後歷程總表（2026-11-27）

- [x] 已核對 `frmRPTLotReleaseLog`（CSiMES／THEIL／DEV_SILVA 相同）、`wsRPT.LoadReleaseLog_Report`／`clsReport.LoadReleaseLog_Report`，以及 `wsWIP.LoadReleaseLog` Component／BIN 明細與 Split／Merge 查詢。
- [x] 完成 `/YMES/RPT/LotReleaseLog` Vue DEV 假資料、日期及批號／工單／產品／OP／User／UserActiveID 條件、Show ERF／Wait 分支和選列 Lot 明細。[RT417 規格與家用端 handoff](modules/RPT/生產批下線後歷程總表_RT417.md)
- [ ] `TBLWIPRELEASELOG` 及 Component／BIN、Split／Merge 表的 Oracle DDL／metadata 不在 repo；桌機找不到受保護 Oracle profile，未查 Oracle／猜 CREATE-only。收到安全 profile 後再唯讀查結構。
- [ ] 家用端先核對 live PostgreSQL schema 與正式同步來源，再決定登入保護、RT417 ACL、參數化／分頁 API；公司端不連 PostgreSQL、不做正式 API/schema、不部署。

## 公司端最新交付：RPT RT413 設備 MTTR 統計表_以月份匯總（2026-11-30 UI 接線）

- [x] 核對主／Chamber `frmEQP_MTTRSummary_byMonth`／Designer、`wsRPT.LoadEQPMTTRSummary_ByMonth`、`clsReport.LoadEQPMTTRSummary_byMonth` 與趨勢圖 Form；完成 `/YMES/RPT/EqpMttrSummaryByMonth` DEV 月報表、Chamber 子報表、多條件查詢及 MTTR／MTBF／Availability 趨勢圖。[RT413 規格](modules/RPT/設備MTTR統計表_以月份匯總_RT413.md)
- [x] 記錄 Core 逐月重算 RT412 單月統計、每台設備輸出三個指標列、動態 `yyyy/MM` 欄位；來源無月份上限。DDL refs 沿用 RT412；未新查 Oracle、未連 PostgreSQL、未做正式 API/schema。
- [x] 家用端已核 live schema／索引與月份跨度，月度唯讀 API 已部署；正式有效月份仍因故障狀態設定缺失回 503，狀態資料同步方式待確認。
- [x] 家用端 API 已部署後，公司端已接 Production 登入保護唯讀 GET、月份／範圍與設備篩選、月表及趨勢圖；DEV 預覽保留且不做正式模式假資料 fallback。正式有效月份目前回 503（復刻 DB 缺唯一 EQP Break Down／BreakDown 設定）；未執行 build／test／browser，正式 app-browser 往返待操作時機。
- [x] OE 工單管理優先覆核與跨畫面總覽完成：OE101–OE209、OEB01、OEP01 共 13 項皆有原始 Form、獨立規格、Vue route／page mode；共用 Service／Core 引用對得上可讀來源，未發現公司端缺頁。見 [OE 工單管理總覽](modules/OE/工單管理模組總覽.md)。正式 API／schema 仍由家用端負責。接續依清冊回到 RT414。

## 公司端最新交付：RPT RT414 設備狀態期間統計（2026-11-27）

- [x] RT414 清冊項 `frmEQPStateStatistics`／`RT_EQPStateStatistics.dll` 與 EMS ES409 共用 WinForms、Service／Core；新增獨立 RPT menu key、route `/YMES/RPT/EquipmentStateStatistics`，重用已完成 ES409 DEV 畫面。詳 [RT414 規格](modules/RPT/設備狀態期間統計_RT414.md) 及 [ES409 共用來源規格](modules/EMS/設備狀態期間統計查詢.md)。
- [x] Oracle DDL refs 沿用 ES409；未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。家用端可依兩個 FunctionKey／權限需求評估共用唯讀 API。RT415、RT416 已接續完成；目前排程依文件開頭 WIP 優先序。

## 公司端最新交付：RPT RT415 異常單柏拉圖分析（2026-11-27）

- [x] 核對查詢 Form／Designer、結果圖與魚骨 Form、`wsRPT.LoadERFParetoHoldReason` Service、`clsReport.LoadERFParetoHoldReason` Core；完成 `/YMES/RPT/ErfPareto` DEV 篩選、多選條件、Hold Qty Pareto／累積率、Top-N、原因明細與五要因魚骨摘要。[RT415 規格與 API handoff](modules/RPT/異常單柏拉圖分析_RT415.md)
- [x] 來源表 Oracle DDL／PG CREATE-only refs 沿用 QC409、WP501、WP503、WP305、WP101 與 QC HoldItem references；未新查 Oracle、未讀業務資料、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RT416 已完成，現接續 RT417。

## 前項公司端交付：RPT RT412 設備 MTTR 統計表（2026-11-26）

- [x] 核對 `frmEQP_MTTRSummary`／Designer、`wsRPT.LoadEQPMTTRSummary` Service、`clsReport.LoadEQPMTTRSummary`／`ShowEQPMTTRSummary` Core；完成 `/YMES/RPT/EqpMttrSummary` Vue DEV 日期／多選條件、Chamber 顯示、故障次數／MTTR／MTBF／Availability 表格及公式說明。[RT412 規格](modules/RPT/設備MTTR統計表_RT412.md)
- [x] 記錄 `TBLEQPSTATECONTROL` 故障狀態、狀態歷程區間截短、非故障時數統計及舊 Core 的父設備／Chamber 篩選限制。所需 MESTEST DDL refs 已在 repo；未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RT413 已接續完成。

## 前項公司端交付：RPT RT411 每日設備稼動長條圖（2026-11-26）

- [x] 核對 `frmEQPDailyUtilizationChart`／Designer、Chamber 子 Form、`wsRPT.LoadEQPRealTimeReport`／`LoadEQPRealTimeReport_Chamber` Service、`clsReport` Core；完成 `/YMES/RPT/EqpDailyUtilizationChart` Vue DEV Gantt、多條件 lookup、Utilization Rate、區段提示／明細、圖表控制與 ChamberManage 子設備切換。[RT411 規格](modules/RPT/每日設備稼動長條圖_RT411.md)
- [x] 狀態區間以 overlap 條件截到查詢區間；Rate 以 `UtilizationType=0` 狀態分鐘計算。Core SQL 字串串接、無分頁；Form 限查詢 24 小時。MESTEST DDL refs 已在 repo，本桌機未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RT412、RT413 已完成；OE 工單管理 13 項來源覆核完成，下一項為 RT414。

## 前項公司端交付：RPT RT410 設備稼動查詢（2026-11-26）

- [x] 核對 `frmEQPDailyReport`、RPT `LoadEQPDailyReport`／`LoadData_SonEQPData` Service／`clsReport` Core；完成 `/YMES/RPT/EqpDailyReport` DEV 假資料頁，並接上正式設備稼動 API／Area／Equipment／State lookup，保留狀態百分比、Moves、圓餅明細、ChamberManage 子設備展開。已記錄 legacy 主設備與 Chamber 狀態時間條件差異；runtime 操作與正向業務資料待驗收。[RT410 規格](modules/RPT/設備稼動查詢_RT410.md)
- [x] 已核實主設備狀態 SQL 的 EndTime 條件與 Chamber overlap 條件不同；正式 API 目前兩者都採半開區間重疊，口徑差異已記入 RT410 模組規格，是否維持或修正待家用端評估。Oracle DDL refs 已在 repo；本桌機沒有可用受保護 profile，未新查 Oracle。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 正式設備／狀態／WIP source rows 尚無正向樣本；待同步到位後驗收登入、lookup、報表列與狀態明細，並確認時間邊界預期。正式唯讀 API 已部署、公司端正式 UI 已接上；RT412、RT413 已完成，後續排程依本檔 WIP 優先順序及公司端待辦處理。

## 前項公司端交付：RPT RT501 生產批狀態查詢（2026-11-26）

- [x] 核對 `frmLotState`、WIP `LoadLotBasisJoinState` Service／Core；完成 `/YMES/RPT/ConfirmLot` DEV 八條件查詢、lookup、狀態與庫存條件、排序和屬性明細假視窗。[RT501 規格](modules/RPT/生產批狀態查詢_RT501.md)
- [x] 記錄 Status=6 狀態註解與 AdditionalXml 查詢集合不一致。所需 DDL refs 已在 repo；未使用桌機 Oracle profile、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／索引，設計受授權、參數化、固定狀態條件與分頁上限的唯讀查詢 API。

## 前項公司端交付：RPT RT604 物料用於元件查詢（2026-11-26）

- [x] 核對 `frmCont_CompMaterial_byMaterial`、物料／產品選取 Service、WIP `LoadCont_MaterialLotComp_JoinLog` Service/Core；完成 `/YMES/RPT/ContMaterialByMaterial` Vue DEV 雙模式查詢、選取窗及 MaterialLot No 篩選。[RT604 規格與 API/schema handoff](modules/RPT/物料用於元件查詢_RT604.md)
- [x] Material No／Product No 對應 MaterialLevel 0／1；Product No 仍填進舊 Core 的 MaterialNo 參數。RT603／RT604 共用三張 WIP 表；repo 無可信 DDL、桌機 Oracle profile 不存在，未查 Oracle／猜 CREATE。
- [ ] 家用端核對三張 WIP 表 DDL／metadata 與 live schema／索引，實作受授權、參數化、非空編號、層級驗證及有上限的唯讀 API。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RT501、RT410–RT413 已完成；OE 工單管理 13 項來源覆核完成，下一項為 RT414。

## 前項公司端交付：RPT RT603 元件使用物料查詢（2026-11-26）

- [x] 核對 `frmCont_CompMaterial_byComp`、`wsWIP.LoadCont_MaterialLotComp_JoinLog`、`tcWIP_IC.clsLot.LoadCont_MaterialLotComp_JoinLog`；完成 `/YMES/RPT/ContMaterialByComponent` Vue DEV 假資料畫面與查詢互動。[RT603 規格與 API/schema handoff](modules/RPT/元件使用物料查詢_RT603.md)
- [x] Core 以 Report Mode 查 `tblWIPLotBasis`、`tblWIPLotLog`、`tblWIPCont_MaterialLotComp`；ComponentNo 空白時不追加篩選。Repo 無三表可信 DDL／metadata，桌機 Oracle profile 不存在，未查 Oracle／猜 CREATE。
- [ ] 家用端核三表 MESTEST DDL／metadata 與 YMES live schema／索引；提供受授權、參數化、要求非空 ComponentNo、有筆數上限且穩定排序的唯讀報表 API。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RT501、RT410–RT413 已完成；OE 工單管理 13 項來源覆核完成，下一項為 RT414。

## 公司端最新交付：RPT RT204 產出看板時段主檔（2026-11-26）

- [x] 核對 frmBillBoardTimeStepBasis／Designer、frmBillBoardTimeStepBasisDef／Designer、RPT TimeStep CRUD／Approve Service 與 clsReport Core；完成 /YMES/RPT/TimeStepBasis Vue DEV 四狀態主檔、跨午夜時段、Add／Edit／Copy／Apply／Confirm、Approve、刪除／停用假流程。[RT204 規格與家用端 API/schema handoff](modules/RPT/產出看板時段主檔_RT204.md)
- [x] IssueState 0／1／2／-1、TimeStepNo 01–15、Description 編輯限制與 Core 時段重疊邏輯已核對；記錄舊 Core 重疊判斷可能漏掉完整包圍、Approve 不重查重疊。
- [x] Repo 無 tblRPTTimeStepBasis 可信 DDL；桌機 Oracle attachment/profile 不存在，未查 Oracle／猜 CREATE。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端取得可信 MESTEST DDL／metadata，確認日期型別與鍵索引後設計受授權參數化 CRUD API；核准流程需交易內重新檢查重疊。RT603、RT604 已完成，下一項依 RPT 清冊為 RT501。

## 前項公司端交付：RPT RT203 作業站現況看板_產品（2026-11-26）

- [x] 核對 `frmBillBoard_OPState_ProductNo`／Designer、共用 SetupType 3、RPT `LoadBillBoardOPStateConfig`／`LoadBillBoard_OPState_ProductNo` Service／`clsReport` Core 與 WIP `LoadLotBasisJoinState`；完成 `/YMES/RPT/OpStateProductNoBoard` DEV ProductNo 系列堆疊 Queue／Run／Hold／Wait、跨 OP 共用數量軸、設定／刷新、雙擊放大、右鍵 Lot Detail 與 Copy toast 模擬。[RT203 規格與家用端 API/schema handoff](modules/RPT/作業站現況看板_產品_RT203.md)
- [x] LotState／LotBasis／ProductBasis 的 MESTEST DDL refs 可用；共用看板 config／content DDL 缺。桌機受保護 Oracle attachment 不存在，未新查 Oracle／猜 CREATE。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端依 RT203 handoff 核對 live schema／索引，以受授權、參數化 API 支援 ProductNo 彙總及分頁 Lot Detail；確認 SetupType 3 user/device 設定範圍。RT603、RT604 已完成，下一項依 RPT 清冊為 RT501。

## 前項公司端交付：RPT RT202 作業站現況看板_產品類別（2026-11-26）

- [x] 核對 `frmBillBoard_OPState_PRDType`／Designer、共用 SetupType 2、RPT `LoadBillBoardOPStateConfig`／`LoadBillBoard_OPState_PRDType` Service／`clsReport` Core 與 WIP Lot Detail；完成 `/YMES/RPT/OpStateProductTypeBoard` DEV ProductType 系列堆疊 Queue／Run／Hold／Wait、跨 OP 共用數量軸、設定／刷新、雙擊放大、ProductNo 鑽取、Lot Detail 與 Copy 模擬。[RT202 規格與家用端 API/schema handoff](modules/RPT/作業站現況看板_產品類別_RT202.md)
- [x] `tblWIPLotState`／LotBasis／ProductBasis DDL references 可用；共用看板 config／content DDL 缺。桌機受保護 Oracle attachment 不存在，未新查 Oracle／猜 CREATE。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端沿 RT201 handoff 落實受授權、參數化的 ProductType 狀態彙總 API；核 live schema／索引與 SetupType 2 user/device 設定範圍。RT203 公司端 handoff 已完成，RT603、RT604 已完成，下一項依 RPT 清冊為 RT501。

## 前項公司端交付：RPT RT201 作業站現況看板（2026-11-26）

- [x] 核對 `frmBillBoard_OPState`／Designer、共用 SetupType 1 與 Child Form、RPT config／狀態／產品鑽取 Service／`clsReport` Core，以及 WIP `LoadLotBasisJoinState`／`clsLot`；完成 `/YMES/RPT/OpStateBoard` DEV Queue／Run／Hold／Wait 柱與圓餅、產品類別／編號鑽取、設定／刷新、雙擊放大及右鍵 Lot Detail。[RT201 規格與家用端 API/schema handoff](modules/RPT/作業站現況看板_RT201.md)
- [x] WIP Lot、OP、Product、Process、Customer 的 MESTEST DDL reference 可用；`tblRPTBillBoardOPStateConfig`／Content DDL 未找到。桌機可確認的 Oracle attachment 不存在，沒有另查 Oracle 或猜 CREATE。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 `/api/reports/op-state`、breakdown、lots 的 live schema／索引及受授權範圍；確認看板設定的 user/device scope，再實作正式 API／CREATE-only SQL。RT202、RT203 已完成，RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RT207 作業站時段產出_趨勢圖（2026-11-26）

- [x] 核對 TrendChart Form／Designer、共用 SetupType 5、RPT `LoadBillBoardOPStateConfig`／`UpdBillBoardOPStateConfig`／`LoadBillBoardOPOutputSummary`／`LoadBillBoardOPOutputLotDetail` Service 與 `clsReport` Core；完成 `/YMES/RPT/OpOutputTrendChart` DEV 假資料複合圖、四欄 OP 圖表、共用數量軸、Yield 折線、刷新設定、雙擊放大及右鍵 Lot Detail。[RT207 規格與家用端 API/schema handoff](modules/RPT/作業站時段產出趨勢圖_RT207.md)
- [x] 已開始時段顯示 Good／Scrap／Defect 群組柱及 Yield；未開始時段 Legacy Form 將空資料點轉成零值。DEV 右鍵 copy 以 toast 模擬、Lot Detail 用假資料；不觸碰系統剪貼簿或後端。LotLog MESTEST DDL reference 可用；time-step／設定表 DDL 未找到，未查 Oracle／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端沿 RT205 唯讀摘要 API 核時段、Yield、區間和 LotLog schema；確認 user/device 設定 scope 後設計 SetupType 5 設定 API。RT201–RT203 已完成，RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RT206 作業站時段產出_良率儀表板（2026-11-26）

- [x] 核對 `frmBillBoard_OPOutputSummary_Gauge`／Designer、`RT_BillBoard` 共用 Setup、`LoadBillBoardOPStateConfig(SetupType=4)` 與 RT205 共用的 `LoadBillBoardOPOutputSummary` Service／Core；完成 `/YMES/RPT/OpOutputYieldGauge` DEV 圓形 Gauge、OP／時段排序、OP／字級／更新設定與自動刷新。[RT206 規格與家用端 API/schema handoff](modules/RPT/作業站時段產出良率儀表板_RT206.md)
- [x] 顯示每個已開始時段 × OP 的 Yield、Good／Scrap／Defect／累計 Good。固定色帶為 0–60／60–80／80–100%；StdYield 雖載入但自訂門檻程式已註解。`YieldContainDefect != 0` 隱藏 DefectQty。
- [x] RT205 使用的 LotLog MESTEST DDL reference 存於 `database/reference/mestest_wip_wp201_dependency_source_ddl.sql`；RT206 `tblRPTBillBoardOPStateConfig`／Content 與 `tblRPTTimeStepBasis` DDL 缺。桌機 Oracle profile metadata 未驗證、未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] RT206 後已完成 RT207、RT201–RT203；RT603、RT604 已完成，下一項依 RPT 清冊為 RT501。

## 前項公司端交付：RPT RT205 作業站時段產出看板（2026-11-26）

- [x] 核對 `frmBillBoard_OPOutputSummary`／Setup／History Query Form／Designer、RPT `LoadBillBoardOPOutputConfig`／`UpdBillBoardOPOutputConfig`／`LoadBillBoardOPOutputSummary` Service 與 `clsReport` Core；完成 `/YMES/RPT/OpOutputSummary` DEV 假資料、定時刷新、設定與指定日期歷史查詢。[RT205 規格與家用端 API/schema handoff](modules/RPT/作業站時段產出看板_RT205.md)
- [x] 確認報表查 `tblWIPLotLog_Report` + `tblOPBasis`，時段取 `tblRPTTimeStepBasis`，依 `YieldContainDefect` 算 Yield、依 `StdYield` 標色；記錄 `tbl_NBWIPOPOutputSummary` 屬另一寫入路徑、Core 時段閉區間可能重複及設定 LEFT JOIN 收窄疑點。repo 有 2026-11-19 擷取的 LotLog MESTEST DDL；time-step／設定 DDL 與桌機 Oracle profile metadata 未驗證，未猜 CREATE；未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [ ] 家用端依 RT205 規格確認同版 MESTEST DDL／鍵索引、時段與時區、系統參數來源；核對舊 Core 時段邊界及 Yield 結果，再提供可信 PostgreSQL CREATE-only SQL 與唯讀報表 API。設定持久化的使用者／裝置範圍待定。
- [x] RT205 後接續完成 RT206 作業站時段產出_良率儀表板、RT207 趨勢圖、RT201–RT203 作業站現況看板；RT603、RT604 已完成，下一項依清冊為 RT501。

## 前項公司端交付：RPT RTB03 Wafer Map 電性測試圖表（2026-11-26）

- [x] 核對 Industry_Base inline Query／View、`COM_WaferMAPTestChartLib`、RPT／SYS Service 與 `clsRPT_Industry_Base`／`clsSYSMesParameter_Industry_Base` Core；完成 RPT「行業包」入口、DEV PS／TestRecipeType 多選、Equipment／Component／Lot／TestDate 條件、CheckFlag 多選、依 X/Y 繪多個 Recipe wafer maps、Max／Min／Mean／Sigma 選項與 SVG 報表下載。[RTB03 規格](modules/RPT/WaferMap電性測試圖表_RTB03.md)
- [x] 記錄動態 `TBLWIPRAWRECORD_<type>` 座標與 RecipeNo 欄、MES LotLog／OP join、統計計算方式及 Core 疑點：條件拼成 `A.And`／`B.And`、tuning 套錯 SQL 字串、EDC/MES 分庫註解與 active 跨表查詢不一致。桌機 Oracle profile／RawRecord 可信 DDL metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端確認 EDC RawRecord owner／欄型別、Recipe 動態欄規則、跨 EDC／MES join 實際連線與基數、索引及分頁限制，再依可信 DDL 建 schema／參數化唯讀 API。
- [x] RTB03 後接續完成 RT205 作業站時段產出看板；現在接 RT206。

## 前項公司端交付：RPT RTB01 Wafer 電性數據運行圖（2026-11-26）

- [x] 核對 inline Query／View、RPT／SYS Service／Core；完成 DEV EDC 查詢、CheckFlag 多選及量測序列線圖。[RTB01 規格](modules/RPT/Wafer電性數據運行圖_RTB01.md)
- [x] 記錄動態 BLOB、MES LotLog join、統計快照副作用及 Core SQL／dialect 疑點；DDL／Oracle metadata 缺失，未猜 CREATE、未連 PostgreSQL、未 build／test／browser。RTB03 已接續完成。

## 前項公司端交付：RPT RTB02 Wafer 電性數據常態分析圖（2026-11-26）

- [x] 核對 inline Query／analysis View、RPT／SYS Service／Core；完成 DEV PS／Recipe 查詢、選列直方圖、量測明細和排除重算。[RTB02 規格](modules/RPT/Wafer電性數據常態分析圖_RTB02.md)
- [x] 記錄 per-Recipe BLOB／MES LotLog／OP lookup、統計表寫入副作用及 BLOB row index 疑點；DDL 缺失、未猜 CREATE、未連 PostgreSQL、未 build／test／browser。RTB01 已接續完成。

## 前項公司端交付：RPT RTS01 電性測試資料查詢（2026-11-26）

- [x] 核對 Industry_Base inline `frmElectricalTestDataQuery`、RPT Service／Core；完成 DEV PS／Recipe 多選、條件、Now／History、分組與動態欄位階層 Grid。[RTS01 規格](modules/RPT/電性測試資料查詢_RTS01.md)
- [x] 記錄動態 summary tables DDL 缺失、日期上界判斷與 SQL 拼接風險；未猜 CREATE、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RTB02 已接續完成。

## 前項公司端交付：PM507 故障維修登錄查詢（2026-11-26）

- [x] 核對 inline `frmBreakDown_RepairQuery`、`wsPM.LoadBreakDown_RepairQuery`、`clsPMMaintanceLog.LoadBreakDown_RepairQuery` 及設備／ChamberManage 載入；完成 `function:PM:BREAKDOWN_REPAIRQUERY` Vue DEV Equipment 多選、三組日期時間、狀態條件與 13 欄唯讀 Grid。規格：[PM507 故障維修登錄查詢](modules/PM/故障維修登錄查詢_PM507.md)。
- [x] Core UNION `tblPMEqpBreakDownState` 未結案列與 RepairLog／BreakDownLog 結案列；未選狀態代表全部。記錄 Form 的 RepairStart To 誤傳 RepairEnd To。桌機 Oracle profile／可信 DDL metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／同版 MESTEST metadata、三表欄位／鍵／索引及一對多維修列，實作參數化唯讀分頁 API 與可信 CREATE-only SQL。
- [x] 公司端後續接續 RPT RTS01、RTB02、RTB01、RTB03，均已完成；繼續盤點下一個未復刻 FunctionKey。

## 前項公司端交付：PM506 設備保養效率查詢（2026-11-26）

- [x] 核對 inline `frmPMPerformance`、`wsPM.LoadPMPerformance`／`LoadSingleTableDistinceData`、`clsPMPlanLog.LoadPMPerformance`；完成 `function:PM:PM PERFORMANCE QUERY` Vue DEV 四組多選清單、兩組可選日期、All／PM／Required 類型及 12 欄唯讀效率 Grid。規格：[PM506 設備保養效率查詢](modules/PM/設備保養效率查詢_PM506.md)。
- [x] Core 合併已完工 PM Log + current/history detail 與 Required history，Act Done 依 Release／Finished 差換算小時。記錄 WO Finished end-date 分支誤讀 `EstPMDateEnd` 的舊程式疑點。公司桌機 Oracle profile／可信 DDL metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／同版 MESTEST metadata、三類資料分支欄位／鍵、WOTYPE 值、ChamberManage 規則及日期邊界；實作參數化唯讀分頁 API 與可信 CREATE-only SQL。
- [x] 當時依清冊接續的 PM507 已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM505 故障原因統計（2026-11-26）

- [x] 核對 `frmBreakDownQuery`／inline Designer、`wsPM.LoadSumOfEQPBreakDown`、Equipment Type／Basis lookup 與 `clsPMMaintanceLog`；完成 `function:PM:PMBRAEKDOWN QUERY` Vue DEV 雙清單、故障／修復時間條件、彙總 Grid、五種圖表與 Print。規格：[PM505 故障原因統計](modules/PM/故障原因統計_PM505.md)。
- [x] Core 結果按 BreakDownNo／BreakDownCause Count，內連故障主檔／明細／RepairLog；Repair Time 實際條件用 RepairLog.RepairEndTime。桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／同版 MESTEST metadata、四張統計來源表鍵與 RepairLog 關聯基數，提供參數化安全統計 API 及可信 CREATE-only SQL。
- [x] PM507 已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM504 保養工單歷史資料查詢（2026-11-26）

- [x] 核對 `frmPMWoHistory`／inline Designer、`wsPM.LoadPMWoBasis_His`／`LoadPMWoDetail_His`、`wsEQP.LoadEquipmentBasis`、`clsPMBasis`；完成 `function:PM:PMWO HISTORY` Vue DEV Equipment、兩組日期、All／PM／REQ 篩選、主 Grid 與點選載入明細。規格：[PM504 保養工單歷史資料查詢](modules/PM/保養工單歷史資料查詢_PM504.md)。
- [x] Core 以 Equipment／Estimated PM／Finished Date 條件查明細 `WONo` 子查詢限制主歷史表；第二次明細查詢只依 `WONo`，ChamberManage 在 UI 過濾。桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／同版 MESTEST metadata、兩張工單歷史表鍵、欄位型別及索引，提供參數化分頁主查詢與延遲明細 API、可信 CREATE-only SQL。
- [x] PM505–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM503 保養計劃歷史資料查詢（2026-11-26）

- [x] 核對 `frmEQPMaintenancePlanHistory`／inline Designer、`wsPM.LoadMaintenancePlanLog` 與四組 distinct lookup、`clsPMPlanLog`；完成 `function:PM:PM PLAN HISTORY` Vue DEV 四組雙清單、可選日期、五種狀態及 19 欄唯讀歷史 Grid。規格：[PM503 保養計劃歷史資料查詢](modules/PM/保養計劃歷史資料查詢_PM503.md)。
- [x] Core 查詢歷史表並內連頻率／SOP 主檔；畫面依 CreateDate 升冪排序。舊 Core 把條件直接串入 SQL，正式 API 應參數化並分頁。桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／同版 MESTEST metadata、鍵與欄位型別，提供 PM503 唯讀分頁 API 及可信 CREATE-only SQL；另核 PM501／PM502 共用端點。
- [x] PM504–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM502 保養日曆設定（2026-11-26）

- [x] 核對 inline `frmPMPlanCalendar`／Designer、`frmCustomAppointmentDialog`、`wsPM.LoadMaintenancePlan`／`LoadEQPPMPlanByEQPType`、`clsPMBasis`；完成 `function:PM:PM CALENDAR` Vue DEV 設備／類別／頻率篩選、Day／Week／Month、雙月導覽、事件唯讀明細及列印預覽。PM501 會傳入原始查詢結果。規格：[PM502 保養日曆設定](modules/PM/保養日曆設定_PM502.md)。
- [x] Calendar 只從保養計畫產生本機 all-day 事件，舊程式沒有計畫新增／修改 Service；查詢 SQL 字串拼接風險已交接。桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／同版 MESTEST metadata 與鍵，完成 PM501／PM502 共用分頁參數化唯讀查詢 API 及可信 CREATE-only SQL。
- [x] PM503–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM501 設備保養計畫查詢（2026-11-26）

- [x] 核對 inline Form／Designer、`wsPM.LoadMaintenancePlan`／distinct lookup、`clsPMBasis.LoadMaintenancePlan`；完成 `function:PM:PM MAINTENANCE QUERY` Vue DEV 三組篩選、日期範圍、排序及 PM502 日／週／月日曆資料交接。規格：[PM501 設備保養計畫查詢](modules/PM/設備保養計畫查詢_PM501.md)。
- [x] 查詢內連設備保養計畫、頻率與 SOP 表；舊 Core 把查詢值直接串入 SQL。Oracle profile 及可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端先核 live schema／metadata 並提供分頁、參數化唯讀 API 與可信 CREATE-only SQL。

## 前項公司端交付：PM405 設備修復登錄（2026-11-26）

- [x] 核對 THEIL Form／Def、客製 `UpdEQPRepairRegister`、標準待修查詢與歷史 Service／Core；完成 `function:PM:EQP REPAIR REGISTER` Vue DEV State=1 清單、原因明細、維修表單、有效 Repair Item 與假狀態連動。規格：[PM405 設備修復登錄](modules/PM/設備修復登錄_PM405.md)。
- [x] 儲存依序建立故障／修復歷史、更新 EMS、移除待修單、寄工程群組郵件；舊流程非原子。`RepairState=default(int)` 實為 0，與 -999 註解不一致；UserNo 過濾已註解。DEV 不呼叫 EMS／寄信。
- [x] 桌機 Oracle profile 與可信四張歷史表 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema 與 MESTEST metadata、外鍵、EMS／Chamber 交易邊界後，實作參數化、冪等與可重試 API／CREATE-only DDL。
- [x] PM501–PM507 保養查詢均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM404 設備故障登錄（2026-11-26）

- [x] 核對客製 `frmEQPBreakDownRegister_THEIL_BU1`／Def、THEIL Add／Edit／Confirm Service、標準 Load／Delete／Detail Service 與 Core；完成 Vue DEV State=0 清單、原因明細及 Add／Edit／Copy／Delete／Confirm 假互動。規格：[PM404 設備故障登錄](modules/PM/設備故障登錄_PM404.md)。
- [x] 記錄新登錄查重不限制 State、設備狀態 `ES102` 預設、NOCHANGED 不改 EMS、Confirm 改 State=1 並寄工程群組郵件。DEV 不連 EMS／寄信。Edit 的 DataStamp 未傳到 Core；父子資料、EMS 更新、登錄確認及郵件不是一個原子流程。
- [x] 桌機 Oracle profile 與可信父／子表 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端先核 live schema、同版 MESTEST metadata、序號產生器與 EMS／Chamber 關聯，再實作版本安全、交易式明細及可重試確認 API／CREATE-only DDL。
- [x] 當時下一項 PM405「設備修復登錄」已完成；公司端接續 PM501「設備保養計畫查詢」。

## 前項公司端交付：PM403 設備與故障原因對應（2026-11-26）

- [x] 核對 `frmEQPTypeBreakDownMap`／Def、`wsPM.Load/Add/Edit/DelEQPTypeBreakDownMap`、`clsPMBasis`／`clsBasis_UPD`；完成 `function:PM:EQPTYPE BREAKDOWN MAP` DEV 主從查詢、CRUD／Copy。規格：[PM403 設備與故障原因對應](modules/PM/設備與故障原因對應_PM403.md)。
- [x] 故障原因選擇器只載入 IssueState=2；PM404 會按設備類型載入映射供故障登錄勾選。`PM_ACCPLAN` 重複 FunctionKey 已以功能名稱／FormName 區分。
- [x] Edit 使用 DataStamp；舊 Delete 沒有版本條件且 Service 允許只帶單一鍵而批次刪除。桌機 Oracle attachment 與可信映射表 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [ ] 家用端核 PostgreSQL live schema／Oracle metadata、FK 與 PM404 引用後實作參數化、expected DataStamp API 及可信 CREATE-only DDL。
- [x] 當時下一項 PM404「設備故障登錄」現已完成；公司端接續 PM405「設備修復登錄」。

## 前項公司端交付：PM402 維修項目基本資料（2026-11-26）

- [x] 核對 `frmRepairBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveRepairBasis`、`clsPMBasis`／`clsBasis_UPD`；完成 `function:PM:REPAIR BASIS` DEV 四狀態 CRUD／Copy／核准、停用與硬刪。規格：[PM402 維修項目基本資料](modules/PM/維修項目基本資料_PM402.md)。
- [x] 核對客製 PM405 設備修復登錄以預設 IssueState=2 載入候選，顯示 RepairNo／RepairName；舊硬刪未傳 DataStamp、簽核結束 SQL 不更新版本或稽核欄。
- [x] 桌機受保護 Oracle profile／attachment 不存在，repo 無可信 `TBLPMRepairBasis` DDL／metadata，未猜 CREATE；未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema 與 PM405 登錄／明細 FK，再做參數化、版本安全的查詢／維護／簽核 API。
- [x] 當時下一項 PM403「設備與故障原因對應」已完成，並依功能名稱／FormName 與 PM_ACCPLAN 區分。

## 前項公司端交付：PM401 故障原因基本資料（2026-11-26）

- [x] 核對 `frmBreakDownBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveBreakDownBasis`、`clsPMBasis`／`clsBasis_UPD`；完成 `function:PM:BREAKDOWN BASIS` DEV 四狀態 CRUD／Copy／核准、停用與硬刪。規格：[PM401 故障原因基本資料](modules/PM/故障原因基本資料_PM401.md)。
- [x] PM403 設備與故障原因對應及 PM404 設備故障登錄會讀取此主檔；舊硬刪未傳 DataStamp，簽核完成／退回沒有更新版本或稽核欄。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可信 `TBLPMBreakDownBasis` DDL／metadata，未猜 CREATE。未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／Oracle metadata 與 PM403／PM404 引用限制，再實作參數化、併發安全、原子簽核／停用 API。
- [x] 當時下一項 PM402 已完成；公司端接續 PM403「設備與故障原因對應」。

## 前項公司端交付：PM303 保養工單完成與回報（2026-11-26）

- [x] 核對 `frmPMWoFinish`／Def、`wsPM.RepayForWoDetail`、`clsPMBasis.RepayForWoDetail` 與整單完工歷史搬移；完成 `/YMES/PM/WorkOrderFinish` DEV 查詢、主從明細、SOP Detail、逐項／整張回報。
- [x] 新增 [PM303 規格與家用端 API/schema handoff](modules/PM/保養工單完成與回報_PM303.md)，更新模組索引、選單進度與兩端 TODO。
- [x] DEV 共用 PM301／PM302 工單與 PlanLog 假資料；模擬 WOStatus=3、PlanLog ExecuteState 3→4、整單完成搬移本機歷史與 EQP 狀態。
- [x] 舊 Form 對早於 ReleaseDate 的完成時間只提示仍送出；家用端 API handoff 已要求伺服器拒絕。桌機受保護 Oracle profile 不存在，直接表 DDL／metadata 未取得，未猜 CREATE。
- [ ] 家用端核 live schema／Oracle metadata，交易式實作 PM303 回報、全單完成歷史搬移與可重試 EQP／Chamber 狀態。
- [x] 當時下一項 PM401、PM402、PM403 均已完成；現接續 PM404「設備故障登錄」。

## 前項公司端交付：PM302 保養工單下線（2026-11-26）

- [x] 核對 `frmPMWORelease`、`wsPM.ReleaseWoDetail`、`clsPMBasis.ReleaseWoDetail`；完成 `/YMES/PM/WorkOrderRelease` DEV 主從查詢、五種狀態篩選、SOP 檢視、Release／Release All。
- [x] 新增 [PM302 規格與家用端 API/schema handoff](modules/PM/保養工單下線_PM302.md)，更新索引、清冊進度及兩端 TODO。
- [x] DEV 共用 PM301 工單與 PlanLog 假資料；模擬 WOStatus=2、PM ExecuteState=3、PM 設備累計歸零與可選 EQP 狀態更新。
- [x] 桌機受保護 Oracle profile 不存在；repo 沒有直接表可核實 DDL／metadata，本次未連 MESTEST、未猜 CREATE。公司端未連 YMES PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／Oracle metadata，實作交易式冪等下線 API，並處理 EQP 狀態更新部分完成風險。
- [ ] 當時下一項 PM303「保養工單完成與回報」現已完成；公司端接續 PM401「故障原因基本資料」。

## 前項公司端交付：PM301 開立保養工單（2026-11-26）

- [x] 核對 `frmPMWoBasis`／Create／Detail／SOP Detail、`wsPM`、`clsPMBasis`／`clsBasis_UPD` 與 `clsIssue`；完成 `/YMES/PM/WorkOrderBasis` DEV 主從查詢、PM 計畫選取開單、計畫移入 PlanLog、狀態簽核／刪除、未凍結明細編修與 SOP／工具／備品檢視。
- [x] 新增 [PM301 規格與家用端 API/schema handoff](docs/modules/PM/開立保養工單_PM301.md)。已記錄可見 PM Work Order、隱藏 Required Work Order 分頁、IssueState／WOStatus、EWyyMM#### 編號及計畫消耗交易要求。
- [x] 桌機沒有受保護 Oracle profile，repo 無可核實 PM Work Order／Plan Log DDL；未查 Oracle、未猜 CREATE。DEV 使用 localStorage 假資料，未連 YMES PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema 與 Oracle metadata，交易式建立工單、明細、PlanLog 並消耗活動計畫；實作核准／下線及 DataStamp API。當時下一項 PM302，現已完成，後續公司端接 PM303。
- [x] PM301 與當時累積的公司端待同步工作已正常 commit/push，提交 `21cca14`。

## 前項公司端交付：PM204 設備定次定時保養設定（2026-11-26）

- [x] 核對 `frmFixedTimesSetUp`／Def／Def_EQP、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/FixedTimesSetup` DEV 類型設定、設備列及 SET 批次互動。
- [x] [PM204 規格與家用端 API/schema handoff](modules/PM/設備定次定時保養設定_PM204.md) 記錄 TypeCode 0／1、QtyType 0/1/2、DataStamp、整類刪除與 SET 重建。舊 Service 先刪後逐筆新增、非原子；關閉 AutoCreateWo 時 Core 可能留下舊 PMSOPNo。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可核實 `TBLPMFIXEDTIMESPMBASIS` DDL／索引；未連 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live PostgreSQL schema／migration 與 Oracle metadata；以交易實作類型預設、設備覆寫、QtyType、SET 清單、DataStamp 更新及整類刪除。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未 build／test／browser。當時下一項 PM301，現已完成；PM302／PM303 也已完成，當前接續 PM401。

## 前項公司端交付：PM203 設備定量保養設定（2026-11-26）

- [x] 核對 `frmFixedQuantitySetUp`／Def／Def_EQP、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/FixedQuantitySetup` DEV 類型設定、設備列與 SET 批次互動。
- [x] [PM203 規格與家用端 API/schema handoff](modules/PM/設備定量保養設定_PM203.md) 記錄 TypeCode 0／1、DataStamp、整類刪除及 SET 重建。舊 Service 先刪後逐筆新增、非原子；關閉 AutoCreateWo 時 Core 可能留下舊 PMSOPNo。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可核實 `TBLPMFIXEDQTYPMBASIS` DDL／索引；未連 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live PostgreSQL schema／migration 與 Oracle metadata；以交易實作類型預設、設備覆寫、SET 清單、DataStamp 更新及整類刪除。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未 build／test／browser。當時下一項為 PM204，現已完成。

## 前項公司端交付：PM202 保養計劃變更（2026-11-26）

- [x] 核對 `frmEQPMaintenancePlanAdjust`／Def、`wsPM.Load/Edit/MoveEQPMaintenancePlan`、`clsPMBasis`；完成 `/YMES/PM/MaintenancePlanAdjust` DEV 月曆查詢、改期、取消轉歷史互動。
- [x] [PM202 規格與家用端 API/schema handoff](modules/PM/保養計劃變更_PM202.md) 記錄計畫查詢、改期與取消流程。舊 Core 取消先新增 PlanLog，隨後又刪除相同 SerialNo 的 PlanLog；家用端應交易式保留取消歷史，不應複製此缺陷。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可核實的計畫／歷史 DDL；未連 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live PostgreSQL schema、Oracle metadata、計畫及 PlanLog 主鍵／索引／日期精度，再實作有界查詢、版本化改期及原子取消 API。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未 build／test／browser。當時下一項為 PM203，現已完成。

## 前項公司端交付：PM201 設備保養標準程序（2026-11-26）

- [x] 核對 `frmEQPTypeSOPBasis`／Def、`PM_EQPTypeSOPBatchCopy`、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/EquipmentTypeSopBasis` DEV 查詢、CRUD／Copy、參照 lookup、計畫轉歷史刪除與批次複製互動。
- [x] [PM201 規格與家用端 API/schema handoff](modules/PM/設備保養標準程序_PM201.md) 已記錄主檔欄位、歷史計畫刪除、批次生成來源及簡化處。PM201 沒有 IssueState／Approve；Plan Data／Plan Set 是獨立視窗，本次提供 DEV 唯讀樣例／摘要。
- [x] 桌機受保護 Oracle profile 不存在，repo 沒有可核實的 `tblPMEQPTypeSOPBasis` DDL；未連 Oracle、未猜 CREATE／輸出 credentials。DEV 批次排程依 localStorage 假頻率估算。
- [ ] 家用端先核 live PostgreSQL schema／Oracle metadata、年度與設備／頻率／SOP／State 參照、Plan／PlanLog 關係，再作交易式 CRUD、計畫轉歷史及排程批次 API。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未 build／test／browser。當時下一項依 FunctionKey 為 PM202「保養計劃變更」，現已完成。

## 前一項公司端交付：PM110 工具基本資料（2026-11-26）

- [x] 核對 `frmEQPToolBasis`／Def、`wsEQP`、`clsToolBasis`／`clsBasis_UPD`；完成 `/YMES/PM/ToolBasis` DEV 四狀態 CRUD／Copy／Approve／Delete，並接入選單。
- [x] 規格與家用端 API/schema handoff：[PM110](modules/PM/工具基本資料_PM110.md)。IssueNo `TOOL BASIS` 控制 Active／Pending；Core 硬刪未檢查 PM108 `ToolUsedDetail` 引用；ToolName XML Type 誤標 Integer、Service 實讀字串。
- [x] PM108 DEV 工具 lookup 改讀 PM110 localStorage key。Repo 已有 `tbleqptoolbasis` provisional CREATE 草稿，但註解標示欄位推測；公司桌機 Oracle profile 不存在，未查 Oracle／未修改 CREATE。
- [ ] 家用端核 live PostgreSQL schema／Oracle metadata、PK/FK／索引／DataStamp，處理 PM108 工具引用並建立正式 API／Issue workflow。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。
- [x] PM201 完成時下一項依 FunctionKey 為 PM202；目前最新進度與待辦見本檔開頭（PM203 已完成，下一項 PM204）。

## 前一項公司端交付：PM109 標準作業程序（2026-11-26）

- [x] 核對 `frmSOPBasis`／Def、SOP Detail／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/SopBasis` DEV 四狀態主檔與步驟明細 CRUD／Copy。
- [x] 規格與家用端 API/schema handoff：[PM109](modules/PM/標準作業程序_PM109.md)。SOP File Path 只存用戶端路徑字串；主檔 Copy 和 steps Copy 分開呼叫；`SOP BASIS` IssueNo 控制 Active／Pending。
- [x] 步驟 Add Service 序號先 floor 至一位小數再轉 int、Edit 保留一位小數；舊 Core 的自動重排已註解；DEV 依序號顯示。
- [x] 兩張業務表 DDL／metadata 未取得，公司桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 live PostgreSQL schema、PK/FK／序號精度與 DataStamp 條件；交易式處理主從 Copy／Delete、狀態保護、bounded 參數化 API 及正式 Issue workflow；決定 SOP 文件路徑／文件儲存策略。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。
- [x] PM110、PM201 已接續完成；此段為當時進度快照，PM202、PM203 已完成，現依清冊續做 PM204。

## 前一項公司端交付：PM108 預防保養項目資料（2026-11-26）

- [x] 核對 `frmMaintenanceItem`／Def、兩種明細 Form／Def、`wsPM`／`wsEQP`／`wsSYS`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/MaintenanceItem` DEV 主檔及 Tool／Substitution 子明細維護。
- [x] 規格與家用端 handoff：[PM108](modules/PM/預防保養項目資料_PM108.md)。主檔硬刪會移除兩種子表；Copy 子資料分開呼叫且 Service 空 catch 會吞錯；`MAINTENANCE ITEM` IssueNo 控制 Active／Pending。
- [x] 三張業務表 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE。
- [ ] 家用端核 live schema、複合鍵及 lookup 引用；在交易內實作主從 Copy／Delete、DataStamp／audit、父狀態與正式 Issue workflow。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。
- [x] PM109、PM110、PM201 均已接續完成；此段為當時進度快照，PM202、PM203 已完成，現依清冊續做 PM204。

## 前一項公司端交付：PM107 預防保養維護方式設定（2026-11-25）

- [x] 核對 `frmMaintenanceType`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/MaintenanceType` DEV 四狀態 CRUD／Copy／Delete／Approve 並接入 App。
- [x] 規格與家用端 handoff：[PM107](modules/PM/預防保養維護方式設定_PM107.md)。`MAINTENANCE TYPE` IssueNo 控制 Active／Pending；PM108 MaintenanceItem 會 Join MaintainNo，舊硬刪未檢查引用。
- [x] 業務 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE。
- [ ] 家用端核 live schema 與 MaintainNo 引用，交易式實作版本化修改／狀態轉換、參數化查詢及正式 Issue workflow。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。
- [x] PM108、PM109、PM110、PM201 均已接續完成；此段為當時進度快照，PM202、PM203 已完成，現依清冊續做 PM204。

## 前一項公司端交付：PM106 工作形式設定（2026-11-25）

- [x] 核對 `frmJobType`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/JobType` DEV 四狀態 CRUD／Copy／Delete／Approve 並接入 App。
- [x] 規格與家用端 handoff：[PM106](modules/PM/工作形式設定_PM106.md)。IssueNo `JOB TYPE` 控制直達 Active／Pending；批次逐筆可部分成功，workflow 結束 SQL 未更新 DataStamp／稽核欄位。
- [x] 選單快照僅確認 `tblPMJobTypeBasis` 表名；業務 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE。
- [ ] 家用端核 live PostgreSQL schema 與 PMJobNo 引用，交易式實作版本化修改／狀態轉換、參數化查詢及正式 Issue workflow。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。
- [ ] 下一項依 FunctionKey 為 PM108「預防保養項目資料」。

## 前一項公司端交付：PM105 備品群組資料（2026-11-25）

- [x] 核對 inline Designer `frmSubstitutionGroup`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/SubstitutionGroup` DEV 群組與成員維護，接入 App 選單／路由。
- [x] 規格與家用端 handoff：[PM105](modules/PM/備品群組資料_PM105.md)。修改群組類別會清空明細；同一備品不可屬於多個群組；多選儲存重用 ActiveRow 成員清單；Copy Service 會吞 Core 複製例外。
- [x] 選單 IssueTable 為 NULL；群組 Basis／Detail DDL／metadata 未找到，桌機受保護 Oracle profile 不存在，未猜 CREATE。
- [ ] 家用端核 PostgreSQL schema／migration，交易式處理群組唯一性、成員類別／狀態／跨群組驗證、DataStamp、Copy 與 Delete。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。
- [ ] 下一項依 FunctionKey 為 PM107「預防保養維護方式設定」。

## 前一項公司端交付：PM104 備品基本資料（2026-11-25）

- [x] 核對 inline Designer `frmSubstitutionBasis`／Def／VendorMapDef、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/SubstitutionBasis` DEV 主從頁與 App 選單／路由。
- [x] 規格及家用端 handoff：[PM104](modules/PM/備品基本資料_PM104.md)。硬刪包含 VendorMap、SubstitutionGroupDetail；Copy 分段呼叫且 Service 內層 catch 會吞掉映射複製例外。PM103／PM104 跨表代碼碰撞檢查已註解。
- [x] 導覽 seed 只確認 PM104 FunctionKey 與 Basis 表名；Basis／VendorMap／GroupDetail DDL／metadata 未取得，桌機 Oracle profile 不存在，未猜 CREATE。
- [ ] 家用端核 PostgreSQL live schema／引用，交易式處理 Copy／delete／共用 Property 唯一性，接入 DataStamp 與 Issue workflow。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。
- [ ] 下一項依 FunctionKey 為 PM105「備品群組資料」。

## 前一項公司端交付：PM103 備品類別資料（2026-11-25）

- [x] 核對 `frmSubstitutionType`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/SubstitutionType` DEV CRUD／複製／核准／刪除假互動並接入 App 選單／路由。
- [x] 新增 [PM103 規格及家用端 API/schema handoff](modules/PM/備品類別資料_PM103.md)，更新索引、清冊進度與兩端 TODO。Core 的 SubstitutionBasis 共用 Property 代碼衝突檢查已註解，需由正式 API／schema 加強驗證。
- [x] 選單 seed 僅確認 `TBLPMSUBSTITUTIONTYPE` 表名；桌機受保護 Oracle profile 不存在，實際業務 DDL／metadata 未取得，未猜 CREATE。
- [ ] 家用端先核 live schema 與類別引用，再實作授權、bounded paging、交易式 DataStamp／Issue workflow、引用保護與必要的 CREATE-only migration。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。

## 前一項公司端交付：PM102 備品供應商基本資料（2026-11-25）

- [x] DEV／來源規格見 [PM102](modules/PM/備品供應商基本資料_PM102.md)；Vendor／Contactor／VendorMap 的可信同版 DDL／metadata 未取得，未猜 CREATE。

## 公司端最新交付：PM102 備品供應商基本資料（2026-11-25）

- [x] 核對 `frmSubstitutionVendor`／Def／ContactorDef、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/SubstitutionVendor` DEV Vendor／Contactor CRUD、複製、簽核／刪除假互動與 Email 預覽，接入 App 選單／路由。
- [x] 新增 [PM102 規格及家用端 API/schema handoff](modules/PM/備品供應商基本資料_PM102.md)，更新索引、清冊進度與兩端 TODO。舊刪除會移除聯絡人／備品映射，整家複製是分段服務呼叫，API 需改為交易式處理。
- [x] 桌機受保護 Oracle profile 不存在；選單快照只確認 Vendor 主表名，Vendor／Contactor／Map 的實際 DDL／metadata 均未取得，未猜 CREATE。
- [ ] 家用端先核 live PostgreSQL schema／migration、複合鍵及映射引用，再依規格實作登入授權 API、bounded paging、DataStamp 與原子 copy/delete/workflow。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。

## 前一項公司端交付：PM101 頻率基本資料（2026-11-25）

- [x] 核對來源並完成 `/YMES/PM/FrequencyBasis` DEV；規格為 [PM101](modules/PM/頻率基本資料_PM101.md)。選單 snapshot 可確認表名 `TBLPMFREQUENCYBASIS`，但無業務表 DDL／metadata，未猜 CREATE。
- [x] 家用端 API／schema handoff、索引與 TODO 已更新；公司端未連 PostgreSQL，未做 build／test／browser。

## 公司端最新交付：PM101 頻率基本資料（2026-11-25）

- [x] 核對 `frmFrequencyBasis`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/FrequencyBasis` DEV 搜尋、狀態頁籤、FixedType 0–3、CRUD／複製／刪除／簽核假互動並接入 App 選單／路由。
- [x] 新增 [PM101 規格及家用端 API/schema handoff](modules/PM/頻率基本資料_PM101.md)，更新 Module Index、選單進度與兩端 TODO。
- [x] 選單 seed 能確認 `TBLPMFREQUENCYBASIS` 名稱，但桌機受保護 Oracle profile 不存在，實際業務表 DDL／metadata 未取得；沒有產生臆測 CREATE SQL。
- [ ] 家用端先核 live PostgreSQL schema／migration，再依模組規格實作正式授權 API、版本化寫入與 workflow；CREATE-only 僅能在缺表且 DDL 已確認後新增。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。

## 公司端最新交付：IV602 不良品入庫（2026-11-25）

- [x] 核對 frmINVSCRIn／frmINVSCRInDef inline Form／Designer、wsINV／wsSYS、clsInventory；IV602 草稿維護和 IV601 Source=40 確認／過帳入口分離。
- [x] 完成 /YMES/INV/ScrIn DEV：State=0 查詢、三種 TurnType 來源勾選、取號、單頭新增／修改、BookingFlag 模擬、State=-1 作廢與明細；新增 modules/INV/不良品入庫_IV602.md，接入 App 選單／路由及索引。
- [x] 四張 SCR In 單據表 DDL／metadata 沿 WP603 既有唯讀 MESTEST references；IV601 的三張 SCR Inventory 目標表 DDL 仍缺。記錄舊作廢的部分狀態風險、ComponentNo-only 編輯回選錯列風險。
- [ ] 家用端核 PostgreSQL live schema 後實作父單授權／bounded paging、完整來源複合鍵及原子預約；Source=40 worker／ExeSCRIn 過帳獨立處理。
- [ ] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署，未執行 build／test／browser。下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

## 前一項公司端交付：IV601 報廢倉庫房資料（2026-11-25）

- [x] 核對 inline frmINVSCRInventory／Designer、同頁 frmINVSCRInConfirm、wsSMD.LoadInventoryBasis、wsSYS.LoadBin、wsINV 查詢／刪除 methods 與 clsInventory。
- [x] 完成 /YMES/INV/ScrInventory DEV InventoryType=3 查詢、SCR Inventory Grid、Component 優先／FailBin fallback、BinOrder 動態欄、批次刪除確認與 SCR In Source=40 交易排程互動；新增 IV601 規格並接入 App 路由／選單。
- [x] 舊 Core 查詢無排序／分頁且 SQL 字串串接；刪除用 InventoryNo＋LotSerial 清 Component、FailBin、主列，沒有狀態／預約檢查。多列刪除由 Form 逐筆呼叫，可能部分完成。
- [x] SCR In Confirm 的 Service 只排 Source=40 交易並逐筆設定 Lot reverse lock；正式庫存異動由下游執行。三張 SCR Inventory Oracle DDL／metadata 缺失，桌機 profile 不可用，未猜 CREATE。
- [ ] 未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署，未執行 build／test／browser。IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

> **最新公司端接手（2026-11-26）**：PM301、PM302、PM303 已完成公司端 DEV 與家用端 handoff；PM301／PM302 已正常推上 GitHub，PM303 依本次工作正常提交／推送後接續 PM401「故障原因基本資料」。先看本檔、兩端 TODO、[模組規格索引](MODULE_REPLICATION_SPEC_INDEX.md)。PM303 直接表 DDL／metadata 未取得，桌機沒有受保護 Oracle profile，不猜 CREATE。公司端只做 Vue DEV 與來源／handoff，不連 YMES PostgreSQL、不做正式 API 或部署。

## 公司端最新交付：IV406 半成品出庫單記錄（2026-11-25）

- [x] 核對 `frmINVSEMIOutLog` inline Designer、`wsINV.LoadINVSEMIOutBasis/LoadINVSEMIOutDetailAndComponent`、`clsInventory` 及 IV403／IV401 邊界。
- [x] 完成 `/YMES/INV/SemiOutLog` DEV 唯讀查詢，含 SEMIOutNo／Inventory／State／CreateDate／INVDate、Basis／Detail／Component；詳 [IV406 規格](modules/INV/半成品出庫單記錄_IV406.md)。
- [x] 記錄 INVDate 透過 `TBLINVTransactionLog.Source=21` 的 CreateDate 篩 TicketNo，與 Basis.ConfirmDate 分開；舊 Core 沒排序／分頁且無條件可讀大量資料。
- [x] 出庫三表沿 IV403；沒有可用受保護 Oracle profile／可信同版 DDL，未新增臆測 schema。IV406 唯讀，不需新表。
- [x] IV405 `SEMI PRODUCT IN LOG` 已加入半成品庫選單並指向 IV503 共用 `/YMES/INV/ProductInLog` 頁；規格沿 [IV503](modules/INV/成品入庫單記錄_IV503.md)。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署，未執行 build／test／browser。IV103 已完成；IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

## 公司端最新交付：IV407 半成品進料單記錄（2026-11-25）

- [x] 核對 `frmINVSEMIInLog` inline Designer、`wsINV.LoadINVSEMIInBasis/LoadINVSEMIInDetailAndComponent` 與 `clsInventory`，確認固定 Source=0、狀態及兩組日期篩選。
- [x] 完成 `/YMES/INV/SemiInLog` DEV 唯讀查詢，包含 SEMIInNo／Inventory／State／CreateDate／InputDate、選列載入 Detail 與 Component；規格見 [IV407](modules/INV/半成品進料單記錄_IV407.md)。
- [x] 記錄 InputDate 在舊 UI 顯示為 ConfirmDate、-1 對應 Scrap、Detail relation 僅 `(SEMIInNo, LotNo)`；舊 Core 沒排序／分頁，無條件可讀大量資料。
- [x] 使用 IV404 已知三表；沒有可用受保護 Oracle profile 或可信同版 DDL，未新增臆測 schema。IV407 無新資料表需求。
- [x] 公司端未連 PostgreSQL、未建立 schema／migration、未實作正式 API、未部署，未執行 build／test／browser。下一項 IV406。

## 公司端最新交付：IV404 開立半成品進料單（2026-11-25）

- [x] 核對 `frmINVSEMIIn`／BasisDef／DetailDef inline Designer、`wsINV` 單頭與明細 Load／Add／Edit／Delete、`clsInventory`／`clsBasis_UPD`、IV401 確認入口。
- [x] 完成 `/YMES/INV/SemiIn` DEV 外購 Source=0／State=0 草稿、單頭／明細 CRUD、手動 Lot／Component、假 Unit Transfer、刪除確認；規格見 [IV404](modules/INV/開立半成品進料單_IV404.md)。
- [x] 記錄 SEMIInNo 手動輸入、InventoryType=2、CustomerLotNo→LotNo／BaseLotNo、目前 ProductVersion、Component GoodQty 換算及 VB `CInt(Qty)` 對 Component 筆數限制。確認／庫存入帳只由 IV401 `ExeSEMIIn` 執行。
- [x] `TBLINVSEMIInBasis/Detail/Component` 未找到可信同版 Oracle DDL／metadata；桌機受保護 profile 不可用，未猜 CREATE SQL。家用端須先核 live PostgreSQL schema，再決定 CREATE-only migration。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署，未執行 build／test／browser。IV407 已接續完成，下一項 IV406。

## 公司端最新交付：IV403 開立半成品出庫單（2026-11-25）

- [x] 核對 `frmINVSEMIOut`、BasisDef／DetailDef inline Designer、`wsINV` 單頭／明細 Load／Add／Edit／Del 與 `clsInventory`／`clsBasis_UPD`。
- [x] 完成 `/YMES/INV/SemiOut` DEV State=0 單頭查詢、單頭／明細 CRUD、來源 Lot／Locator 假 Lookup、Component 整批帶入顯示及 DEV 列印預覽。
- [x] 新增 [IV403 規格與家用端 API／schema handoff](modules/INV/開立半成品出庫單_IV403.md)，接入 App 選單／路由並更新 Module Index、MES menu progress 與兩端 TODO。
- [x] 記錄舊 Core SQL 字串串接、單頭／明細 State=0、明細 DataStamp、MO Material List／替代料、HaveLevel／HaveComponent 數量鎖定，以及 Component 以完整複合鍵整批預約。
- [x] 出庫單 Basis／Detail／Component 沒有找到可信同版 Oracle DDL／metadata；桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。共用 SEMI Inventory／Component 與 Lot State 需家用端核 WP201／WP604／WP101 live schema。
- [ ] 家用端先核 live PostgreSQL 是否已有出庫三表；若缺少再產 CREATE-only migration，原子處理 Inventory／Lot／Locator／Component booking、DataStamp 與 MO 驗證。出庫確認／扣庫存仍由獨立 IV401 確認流程負責。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch／比對 remote 並保留家用端變更，再正常提交／push所有待同步模組，包含 IV403；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。接著 IV404。

## 公司端最新交付：IV401 半成品庫庫房資料（2026-11-25）

- [x] 核對 `frmINVSEMIInventory` inline Form／Designer、Inventory Basis／SEMI Inventory／Component／GoodBin／Bin loaders 與 Core 查詢；InventoryType=2／IssueState=2，主列 LocQty>0。
- [x] 完成 `/YMES/INV/SemiInventory` DEV InventoryNo Lookup／Enter 查詢、庫存主表、選列 Component 優先／GoodBin fallback、按 BinOrder 動態 Bin 欄。
- [x] 新增 [IV401 規格與家用端 API／schema handoff](modules/INV/半成品庫庫房資料_IV401.md)，接入 App 選單／路由並更新 Module Index、MES menu progress 及兩端待辦。
- [x] IV402 的 `SEMI PRODUCT IN` FunctionKey 另接至共用 `/YMES/INV/SemiProductIn` DEV 入庫頁，引用 [IV502／IV402 規格](modules/INV/開立成品半成品入庫單_IV502.md)；Form 仍依來源預設 FGD radio，使用者可切 SEMI。
- [x] SEMI Inventory／Component／GoodBin 沿 WP201／WP604／QC409；`TBLSYSBIN` 沿 PD102 dictionary logical reference；`TBLINVINVENTORYBASIS` 同版 Oracle DDL／metadata 缺失，桌機 profile 不存在，未猜 CREATE。
- [x] 記錄舊 Core 字串串接、GoodBin fallback 只帶 LotNo、ProductName 僅 current／approved Product；SEMI In／Out 按鈕呼叫 IV404／IV403 確認 Form，非本頁寫入。
- [ ] 家用端核 live PostgreSQL／WP201／WP604 references，實作 Inventory ACL、bounded main query 與完整 Component key；確認 Basis／SYS Bin 表版本，IV403／IV404 API 由各自規格處理。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比對並保留家用端變更，再正常提交／push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306／IV307／IV401／IV402；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。接著掃描 INV 清冊尚未復刻功能。

## 公司端最新交付：IV307 在製貨架歷程查詢（2026-11-25）

- [x] 核對 `frmIV_StockerHistory` inline Form／Designer、`wsINV.LoadINVStockerHistory/LoadStockerNo`、`clsInventory` 查詢及 StockOn／StockOff 歷程語意。
- [x] 完成 `/YMES/INV/StockerHistory` DEV，含 Stocker／Lot／Carrier exact、可選 TimeInterval、當班 07:30 起始與新到舊歷程 Grid。
- [x] 新增 [IV307 規格與家用端 API/schema handoff](modules/INV/在製貨架歷程查詢_IV307.md)，接入 App 選單／路由並更新 Module Index、MES menu progress、兩端待辦。
- [x] DetailLog 沿 WP902 DDL／metadata、Lot State 沿 WP101；Stocker Basis DDL／metadata 缺同版可信來源，profile 不存在，未猜 CREATE。
- [x] 記錄空條件／日期範圍可查全表、Core 字串串接、沒有 paging、Lot Join 只用 LotNo、LogGroupSerial 過濾未實作；DEV 加上反向日期防呆。
- [ ] 家用端核 live PostgreSQL／WP902 references，實作 ACL 保護、參數化查詢、分頁／上限、穩定排序與 Lot Join 唯一鍵；不要支援任意 XML additional filter。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比對並保留家用端變更，再正常提交／push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306／IV307；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。接著掃描 INV 清冊其餘尚未復刻功能。

## 前項公司端交付：IV306 在製貨架查詢作業（2026-11-25）

- [x] 核對 inline Form／Designer、`wsINV.LoadINVstockerStateJoinQtyLimit`／`LoadINVStockerDetail`、`clsInventory` query；無自動查詢，四條件可選且可全部不帶，LotNo contains，其餘 exact。
- [x] 完成 `/YMES/INV/StockerState` DEV 結果 Grid、空／滿／選取格位圖與 Stocker In/Out 導 IV305；從 IV306 會傳 StockerNo 給 IV305 預選。
- [x] 新增 [IV306 規格及 API／schema handoff](modules/INV/在製貨架查詢作業_IV306.md)，更新 Module Index、公司接手檔、MES menu inventory 與兩端待辦。
- [x] Stocker State 沿用 WP302；Stocker Basis／Detail 缺可信同版 Oracle DDL／metadata，桌機 profile 不存在，未猜 CREATE SQL。
- [x] 已記錄舊 Core 無條件查詢可無上限全表、字串串接，Stocker／Area Lookup 由現況 distinct 而漏空貨架；正式 API 需參數化、權限範圍、穩定排序／分頁，格位圖以 Detail + State 組合。
- [ ] 家用端核 PostgreSQL live schema／WP302／IV103 references，實作 ACL 保護、bounded query／lookup／Detail API；IV305 操作需重查目前 Stocker 狀態。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比對並保留家用端變更，再正常提交／push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。IV307 已接續完成，詳上方 checkpoint。

## 接手方式

1. 在桌電開啟同一個 GitHub repository `souaix/YMES`，執行 `git pull origin main`。
2. 先讀本檔、`todolist_officepc.md`、`todolist_homepc.md`、`docs/MODULE_REPLICATION_SPEC_INDEX.md` 與 [MES 選單清冊](MES_MENU_FUNCTION_INVENTORY.md)，再直接核對尚未復刻功能的 WinForms／Service／Core 原始碼。
3. 本機 Codex 使用 YMES repo；MES WinForms 原始碼在公司筆電 `D:\iMES\CSiMES`，桌電可能是另一個路徑。若桌電有既有 MES checkout，先核對路徑；不可用 UI 截圖代替 Form/Designer/Service/Core 原始碼。原始碼缺少時記錄具體缺檔，先做不依賴它的工作。
4. 若在桌電打開同一個 Codex 對話，thread 對話與 Goal 脈絡仍在；若另開新對話，把本檔及 TODO 當成接手上下文，不要假設新 thread 自動有舊 Goal 狀態。

## Repository 與分工

- Repository：`D:\YMes`（桌電可用不同 clone 路徑）；remote `https://github.com/souaix/YMES.git`，branch `main`。
- Vue 3 UI：`web/`。
- .NET 9 API：`src/YMes.Api/`。
- 共用 DTO：`src/YMes.Contracts/`。
- `src/YMes.Web/` 是既有 ASP.NET MVC 專案，不是目前 Vue UI。
- 公司端以 DEV 假資料完成 Vue 畫面/互動並記錄規格；家用端負責 PostgreSQL schema、API、migration/Create SQL handoff。DEV localStorage 不送入正式 API。

### 桌機與筆電的職責

- 公司桌機和公司筆電屬於同一個「公司端」，工作範圍相同：讀 MES WinForms/Service/Core、只讀查 Oracle MESTEST DDL/metadata、以 DEV 假資料完成全部 Vue UI/互動邏輯、整理規格與 API/SQL handoff。
- 公司端不連 YMES PostgreSQL、不設定 `ConnectionStrings__YMes`、不建 PostgreSQL schema/migration、不實作或驗收家用端 API、不 SSH 或遠端部署。這些全部由家用電腦接手，依 `todolist_homepc.md` 執行。
- 公司桌機為 Vue DEV 安裝 Node.js 22.x（22.12+）與 npm，並安裝 `web/` 套件即可。桌機上的 .NET 9 SDK 和 API/PostgreSQL 連線不是公司端 UI 工作的前置條件；不要為了跑 API 在公司電腦設定 PostgreSQL 憑證。
- 公司端允許使用的是 MES 原生 Oracle MESTEST 受保護唯讀連線，僅用於查 DDL/資料字典；不在 Oracle 寫入資料。

## 目前檢查點與下一步

- **2026-11-25 INV IV305 接續點**：`frmStockManagement`／Designer、`wsINV.LoadStockerBasis/LoadINVStockerDetail/LoadStockerState/StockOn/StockOff`、`clsInventory` 已核對；完成 `/YMES/INV/StockerManager` DEV 格位圖、Lot／Carrier 上下架假操作與[規格](modules/INV/在製貨架上下架作業_IV305.md)。舊 Form 依 CapacityCtrl／QtyLimit 前端擋滿格，但 Core 無併發容量重驗；Core 限 Lot Status 1／11／12／99，StockOn Carrier Basis 須 IssueState=2、StockOff 未對稱檢查；現況＋Detail Log 之後才由 Service 寫 EventLog。StockerState／DetailLog／Lot／Carrier 沿 WP302／WP902／WP101／Carrier references，Stocker Basis／Detail 的可信 DDL／metadata 缺失；受保護 Oracle profile 不存在，未猜 CREATE。未連 PostgreSQL、未 build/test/browser。接著掃描其餘尚未復刻且可查證來源的 INV 功能。
- **2026-11-25 INV IV301 接續點**：inline `frmINVWIPInventory`／Designer、`wsINV.LoadWIPInventory_All`、`clsInventory.LoadWIPInventory_All`、Component／GoodBin 的 `wsWIP`／`clsLot` loaders 及 Inventory／SYS Bin Lookup 已核對；完成 `/YMES/INV/WipInventory` DEV RAW、SEMI Lot／Component／Bin 四分頁及選列明細，[規格](modules/INV/在製品庫房資料_IV301.md) 已記錄。半成品查詢有三分組條件、日期需起訖同傳；舊 Detail 的 GoodBin 只以 LotNo 查、Component 無 Locator 條件，且舊 SQL 字串串接。RAW／SEMI 等依賴沿用 WP201、WP101、QC409、MTL／PRD references；`TBLINVINVENTORYBASIS`／`TBLSYSBIN` 同版 DDL／metadata 未找到，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。公司端未連 PostgreSQL、未 build/test/browser。接著掃描其他尚未復刻且可查證來源的庫存功能。
- **2026-11-25 INV IV301 接續點**：inline `frmINVWIPInventory`／Designer、`wsINV.LoadWIPInventory_All`、`clsInventory.LoadWIPInventory_All`、Component／GoodBin 的 `wsWIP`／`clsLot` loaders 及 Inventory／SYS Bin Lookup 已核對；完成 `/YMES/INV/WipInventory` DEV RAW、SEMI Lot／Component／Bin 四分頁及選列明細，[規格](modules/INV/在製品庫庫房資料_IV301.md) 已記錄。半成品查詢有三分組條件、日期需起訖同傳；舊 Detail 的 GoodBin 只以 LotNo 查、Component 無 Locator 條件，且舊 SQL 字串串接。RAW／SEMI 等依賴沿用 WP201、WP101、QC409、MTL／PRD references；`TBLINVINVENTORYBASIS`／`TBLSYSBIN` 同版 DDL／metadata 未找到，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。公司端未連 PostgreSQL、未 build/test/browser。接著掃描其他尚未復刻且可查證來源的庫存功能。
- **2026-11-25 INV IVB01 接續點**：Industry Base `frmINVWaferReceiving`／`frmINVWaferReceivingImport` inline Form／Designer、`wsINV_Base.LoadINVRAWInventoryData/DelINVRAWInventoryDetail/SaveTestSumData`、`clsInventory_Industry_Base` 已核對；完成 `/YMES/INV/WaferReceiving` DEV 三層 Raw／Locator／Wafer Test Summary、五條件查詢、假匯入／刪除互動與[規格](modules/INV/來料庫房管理_IVB01.md)。舊匯入依 Vendor AutoLoader Script 解析 CSV／Excel，直接建立 State=2 MaterialIn，更新 Raw／Locator／Component／TestSummary／Log；刪除會扣 Raw 並產生 State=2 MaterialReturn。Core Join／Component 刪除漏 LocatorNo、Capacity 只比本次匯入數，正式端須按完整 Locator 鍵重驗，upload→preview→commit 原子寫入。Industry Base Component／MaterialIn／Return／Temp／動態 TestSummary DDL／metadata 未能核實；受保護 Oracle profile 不存在，未猜 CREATE SQL。WAFERBANK vendor DLL 未處理。公司端未連 PostgreSQL，未 build/test/browser。接著掃描其他尚未復刻且有來源的 INV 功能。
- **2026-11-25 INV IV209 歷史接續點**：inline `frmINVMaterialAdjustLog`／Designer、`wsINV.LoadINVMaterialAdjustBasis/Detail`、`clsInventory` 已核對；完成 `/YMES/INV/MaterialAdjustLog` DEV 唯讀查詢與[規格](modules/INV/庫存調整單記錄_IV209.md)。查詢支援單號／原料庫房／State／CreateDate／INV Date；後者以 `TBLINVTransactionLog.Source=3` TicketNo／CreateDate 篩選，不等於 Basis.ConfirmDate。選取 Basis 載入 Detail／Component。舊 Core 空父單號 Detail 可回整表、Component DataRelation 僅用 MaterialNo，家用端須父單號必填並依 PostgreSQL live 複合鍵建立關聯。調整 Basis／Detail／Component Oracle DDL／metadata 缺失，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL；TransactionLog 沿用 WP605 reference。未連 PostgreSQL、未 build/test/browser。接著依清冊掃描尚未復刻且來源可用的 INV 功能。

- **2026-11-25 INV IV204 歷史接續點**：`frmINVMaterialAdjust`／BasisDef／DetailDef inline Form／Designer、`wsINV`、`clsInventory` 與 IV201 的 `frmINVMaterialAdjustConfirm`／`ExeMaterialAdjust` 已核對；完成 `/YMES/INV/MaterialAdjust` DEV 主／明細 State=0 CRUD、數量調帳／儲位調撥、Raw Lot／Locator 假 Lookup 及家用端 handoff，詳[規格](modules/INV/開立庫存調整單_IV204.md)。IV204 僅維護草稿，真實過帳由 IV201 Source=3 負責。數量調帳更新 Raw CurQty／LocQty；Locator 調撥會重查未確認領料、目的容量，再以 OrgQty 移轉。舊容量檢核只看首筆且將容量轉整數，Component DataRelation／刪除不完整；正式 API 須核 live PostgreSQL schema、參數化並在原子交易中重驗狀態／庫存／容量及同步 Component。調整 Basis／Detail／Component、Raw Inventory／Raw Component、MaterialOut DDL／metadata 未能從 repo 或桌機受保護 Oracle profile 取得，未猜 CREATE SQL；LocatorBasis 沿用既有 reference。公司端未連 PostgreSQL，未執行 build/test/browser。IV209 已接續完成，詳上項。

- **2026-11-25 INV IV212 歷史接續點**：inline `frmINVRaw_Acclimation`、`wsINV.LoadWIPInventory_Raw/Edit_IVN_Raw_Split/SetInventoryRawFrozen`、`wsMTL`／`wsWIP_Material`、`clsInventory`／`clsMTLBasis`／`clsMaterialHandler` 已核對；完成 `/YMES/INV/RawAcclimation` DEV 與[規格](modules/INV/回溫回冰作業_IV212.md)。查詢使用 GumMaterialType、未過期且 Qty>0 的原料批；回溫檢查核准類別、FrozenDate+FROZENMIN；回冰檢查設備 QTY、REFROZENFLAG／次數限制。DEV 假設 `MATERIALMULTITIMECTRL=1`，資料只在本頁記憶體更新。Raw 沿用 WP201、TBLMTLTYPEACCLIMATION 沿用 MTL master、設備上料狀態沿用 WP301；當時 RawLog 原生 DDL／metadata 尚未取得，已於 2026-12-01 補查，見 `database/reference/mestest_wip_wp301_rawlog_*`。舊 Core 的 UPDATE 沒有 LocatorNo（Raw PK 含 LocatorNo），設定查詢也未明定物料專屬／`*` 優先序；家用端需先核 live schema，採完整鍵、狀態版本、參數化與 Raw＋RawLog 原子交易。公司端未連 PostgreSQL，未執行 build/test/browser。IV204 已接續完成；下一項依清冊 IV209「庫存調整單記錄」。

- **2026-11-24 INV IV503 歷史接續點**：`frmINVProductInLog` inline Form／Designer、`wsINV.LoadINVSEMIInAndFGDIn`／FGD／SEMI Detail+Component loaders 與 `clsInventory` 已核對；完成 `/YMES/INV/ProductInLog` 唯讀 DEV 與[規格](modules/INV/成品入庫單記錄_IV503.md)。查詢合併 FGD／SEMI Basis，支援單號、目的／來源庫房、State、CreateDate／InputDate 與選列 Lot／Component 子列；InputDate 在舊 Form 顯示為 ConfirmDate，VOID 的 SelectedIndex bug 由 DEV 使用實際 State=-1 修正。FGD／SEMI 表沿用 WP605／WP604，其他 Lookup 沿用 Inventory／Product／ComponentProperty refs，無新 DDL。家用端需核 live schema 與 FGD Detail／Component 複合鍵；舊 Core 空父單號會回全表，正式 API 必須父單號限定、參數化、穩定排序及分頁。未連 Oracle／PostgreSQL，未執行 build/test/browser。後續 IV212 已完成；目前下一項 IV204「開立庫存調整單」。
- **2026-11-24 INV IV503 接續點**：`frmINVProductInLog` inline Form／Designer、`wsINV.LoadINVSEMIInAndFGDIn`／FGD／SEMI Detail+Component loaders 與 `clsInventory` 已核對；完成 `/YMES/INV/ProductInLog` 唯讀 DEV 與[規格](modules/INV/成品入庫單記錄_IV503.md)。查詢合併 FGD／SEMI Basis，支援單號、目的／來源庫房、State、CreateDate／InputDate 與選列 Lot／Component 子列；InputDate 在舊 Form 顯示為 ConfirmDate，VOID 的 SelectedIndex bug 由 DEV 使用實際 State=-1 修正。FGD／SEMI 表沿用 WP605／WP604，其他 Lookup 沿用 Inventory／Product／ComponentProperty refs，無新 DDL。家用端需核 live schema 與 FGD Detail／Component 複合鍵；舊 Core 空父單號會回全表，正式 API 必須父單號限定、參數化、穩定排序及分頁。未連 Oracle／PostgreSQL，未執行 build/test/browser。IV212 已完成；目前下一項 IV204「開立庫存調整單」。

- **2026-11-24 INV IV502 接續點**：共用 `frmINVProductIn`／`frmINVProductInDef` 已完成 `/YMES/INV/ProductIn` DEV 與 [規格](modules/INV/開立成品半成品入庫單_IV502.md)。直接核對 FGD／SEMI Add／Edit／Delete／combined Load Service、`clsInventory`、`clsBasis_UPD`。DEV 支援 FGD 預設與 SEMI 切換、State=0／Source=1 草稿查詢、來源 WIP 半成品 Lot／Component 選取及假預約、完整最高層包裝子 Lot 檢核、DataStamp 編輯、作廢保留明細／解除預約和列印預覽。建立草稿不執行庫存過帳；IV501 Source=30 確認才過帳。
- FGD In 表沿用 WP605、SEMI In 表沿用 WP604；WIP Semi／Component、Lot、ReverseHistory、Package、Locator 使用 WP201／603／101／215／601／PRD112 refs，無需新增 Oracle DDL／CREATE-only。本家用端已以 0074 migration 建立經 live 確認缺少的 15 張來源表；完整備份、欄位／鍵／索引／權限回讀見 [資料庫連線紀錄](../DATABASE_CONNECTION.md)。本機已新增登入保護的 IV502 列表／父單號明細／來源 Lot Component lookup 唯讀 API 並通過 .NET 9 build，尚未部署或接正式頁面；建立／編輯／作廢仍待實作。草稿交易仍須重驗 Qty、BookingFlag、Component、包裝完整性、DataStamp；作廢是 State=-1、釋放預約並保留明細。公司端下一項依清冊為 IV503「成品入庫單記錄」。

- **2026-11-24 INV IV304 接續點**：`WIP RETURN CONFIRM` 已依 inline `frmINVWIPReturnConfirm`／Designer、`wsINV.AddINVTransactionState/ExeINVTransactionState`、`clsInventory.ExeMaterialWIPReturn_ForMaterialWIPMOReturn` 完成 `/YMES/INV/WipReturnConfirm` DEV 與[規格](modules/INV/退料單確認_WIP.md)。DEV 模擬 State=0 查詢、Detail／Component 展開與單筆 Source=10 確認。Core 依 FromPlaceType 2／3／5／6／7 扣 WIP／MO source、回補 Raw／Semi 與元件庫存；Form 使用的 Add Service 會吞掉內部 Exe 失敗，Core 忽略 ToLocatorNo，Type 7 多目標分流需逐鍵核實。桌機受保護 Oracle profile 不存在；退料單及 Raw Inventory／Locator／Component DDL／metadata 未取得，不猜 CREATE。沿用 repo WP201／603／604／605 與 OE references。未連 YMES PostgreSQL、未 build/test/browser；下一項依清冊為 IV310「包裝拆並箱作業」。
- **2026-11-24 INV IV303 歷史接續點**：`WIP MATERIAL RETURN LOG` 已依 inline `frmINVMaterialWIPReturnLog`／Designer、`wsINV.LoadINVMaterialWIPReturnBasis/Detail/Comp`、`clsInventory` 完成 `/YMES/INV/MaterialWipReturnLog` DEV 與[規格](modules/INV/退料單記錄_WIP.md)。含 MaterialReturnNo、InventoryNo、FromPlaceType、State、來源 WIP／MO、CreateDate／ReturnDate 篩選及選列明細／Component 子列；ReturnDate 由 Basis.ReturnDate 映射成畫面的 ConfirmDate。表 DDL／metadata 因桌機沒有受保護 Oracle profile 而未取得，不猜 CREATE。Core Detail 空單號可能回全表；Component 查詢以最後一筆明細 LocatorNo 過濾且關聯缺 MaterialReturnNo／LocatorNo，正式 API 必須父單號限定、完整關聯、穩定排序及分頁。當時下一項依清冊為 IV304「退料單確認(WIP)」。未連 YMES PostgreSQL、未 build/test/browser。
- **2026-11-24 INV IV302 歷史交接**：`WIP MATERIAL RETURN` 已依 `frmINVMaterialWIPReturn`／BasisDef／DetailDef、`wsINV`、`clsInventory`／`clsBasis_UPD` 完成 `/YMES/INV/MaterialWipReturn` DEV 與[規格](modules/INV/開立退料單_WIP.md)。含 State=0 單頭／明細維護、五種 FromPlaceType、WIP／MO 假來源、來源／退入 Locator、元件選取與 BookingFlag 假預約。單頭 Copy 不複製明細；Basis Edit 僅 Description。IV302 草稿不執行實際退料，確認在 IV304 Source=10。桌機受保護 Oracle profile 不存在，`TBLINVMATERIALWIPRETURNBASIS`／`TBLINVMATERIALWIPRETURNDETAIL`／`TBLINVMTLWIPRETURNCOMP` 與元件來源 DDL／metadata 未取得，不猜 CREATE。舊 Core 空 MaterialReturnNo Detail 查詢可回全表；Service 分別更新 Detail、Component 及 BookingFlag，正式 API 必須父單號限定並原子交易更新。未連 YMES PostgreSQL、未 build/test/browser。
- **2026-11-24 INV IV211 接續點**：`MATERIAL RETURN LOG` 已依 inline `frmINVMaterialReturnLog`、`wsINV.LoadINVMaterialReturnBasis/Detail`、`clsInventory` 完成 `/YMES/INV/MaterialReturnLog` DEV 與[規格](modules/INV/退料單記錄.md)。含 8 組勾選條件、State 0–3、Basis ReturnDate／CreateDate 日期、選列載入 Detail／Component 子列。ReturnDate 是 Basis.ReturnDate，Form 顯示為 ConfirmDate，不用 TransactionLog 替代。桌機受保護 Oracle profile 不存在，Return Basis／Detail／Component DDL／metadata 未取得，不猜 CREATE。舊 Core 空單號 Detail 回全表、Component relation 少 LocatorNo、Basis 無排序／分頁已交家用端。未連 YMES PostgreSQL、未 build/test/browser。
- **2026-11-24 INV IV206 接續點**：`MATERIAL RETURN` 已依 `frmINVMaterialReturn`／BasisDef／DetailDef、`wsINV`、`clsInventory`／`clsBasis_UPD` 完成 `/YMES/INV/MaterialReturn` DEV 與 [規格](modules/INV/開立退料單.md)。主／明細 State=0 CRUD、假 Vendor／Raw Lot lookup、元件 booking 本機模擬均已交接。桌機指定 Oracle profile 不存在，因此 Return Basis／Detail／Component、Raw Component／Locator 原生 DDL／metadata 未取得，不猜 CREATE。舊 Service 元件寫入分步、Core Edit 可能刪除整單元件、元件候選缺 InventoryNo 的來源差異已交家用端；正式 API 必須完整鍵、庫房範圍及原子交易。IV206 草稿不扣庫存，確認由 IV201 Source=3。公司端下一項依清冊為 IV211「退料單記錄」。未連 YMES PostgreSQL、未 build/test/browser。
- 公司端已接續 OE101、OE102、OE201 至 OE209、OEB01、OEP01 的 DEV 訂單與工單操作。各功能及 Oracle DDL／API 交接見模組索引。WP101、WP102、WP201、WP202、WP204、WP301、WP302、WP601、WP603、WP604、WP605、WP629 已完成公司端 DEV 與家用端 handoff；後續工作依 `todolist_officepc.md` 及 MES menu inventory 接續。
- **2026-11-20 WIP 接續檢查點：WP305–WP307 及 WP203／WP103／WP113／WP104／WP105／WP205–WP207 的公司端 DEV/spec/handoff 已同步至 `D:\YMes` 工作樹。** 同步前逐檔比對、於 `D:\iMES\CSiMES\ymestage\wp207_sync_backup_20261120` 備份七個有差異的既有檔案並核實 SHA256；新增檔與既有 WP305 未提交檔均已保留。WP307 的 State/History ShiftNo／UserNo lookup 與正式 API contract 已列於規格與 `todolist_homepc.md`。
- Oracle 僅以受保護 MESTEST profile 讀取 WP307、WP206–WP209、WP213、WP215 等結構字典，未查業務資料、未執行 DDL/DML。source DDL、metadata、CREATE-only 與兩端 TODO 均在工作樹。公司端仍未連 YMES PostgreSQL、未實作 Production API/migration，也未執行 build/test/browser；WP208–WP215 公司端 DEV／規格已完成，後續依 menu inventory 選下一項。
- **2026-11-20 同步檢查點**：公司端 WP207 以前的工作保留家用端 14 筆遠端提交，經 rebase 以 `b3f0f06` 正常推送 GitHub main。WP208 沿同一版本建立 staging；整合時須再次核對遠端與家用端新異動，逐檔備份／比較，不 force push。WP208 Core 直接引用 27 張表；其中 `TBLSYSPARAMETER` 原先缺 SQL reference，已由公司端 PowerShell 5.1／受保護 Oracle profile 唯讀取 DDL／metadata並補 CREATE-only，其餘 26 表沿用先前 refs。家用端須實作元件守恆的交易 API。
- **2026-11-20 WP208／WP209 接續**：WP208 已以 `dbebd0f` 正常推送 main。WP209 `LOT SPLIT_BIN` 已依 WinForms／Service／Core 完成 Vue DEV、規格與 Oracle 唯讀 DDL／CREATE-only 交接，路由 `/YMES/WIP/LotSplitBin`。`TBLWIPSPLITCONTENT_BIN` 已查得完整結構；`TBLWIPSORTERBINDATA` 在目前 MESTEST `ALL_TABLES`／`ALL_OBJECTS`／`ALL_SYNONYMS` 均不可見，只影響 Core 的 LED_PKG 分支，待正確 DDL，不猜表結構。家用端負責 live PostgreSQL 核對、交易 API 與正式驗收。公司端下個 menu 功能依 inventory 查 WP210；WP209 本輪未執行 build/test/browser。
- **2026-12-01 WP208 helper 追蹤接續**：公司端已沿 `D:\iMES\CSiMES` `main` `02df645b` 補 `SHR_Split_Inherit`、`udReverse`、`objUnit`、`objLotLog` 呼叫與主要／WIP Inventory 第二批 SQL 的 source trace，詳見 [WP208 規格](modules/WIP/分批處理_元件.md)。MESTEST 唯讀 object probe 確認四個 helper table 存在；受保護 profile 在後續 PowerShell 5.1 metadata 擷取無法解密，前三表 DDL／完整 metadata 及 `TBLWIPSMSTATELOG` 原始 DDL仍待補，未猜 CREATE。`objLotLog` 實作和 `ExecuteSQLNoneQuery_UPD` executor 未在 checkout；標準 WP208 不呼叫 `BRTransferLot`，Core 註明拆批後人工轉站。公司端不連 YMES PostgreSQL，家用端先核對資料庫結構與正式 transaction。
- **2026-11-20 WP210 接續**：WP210 `LOT SPLIT_CARRIER` 已依主 Form、元件 Slot picker、Service 與有／無元件兩條 Core 完成 Vue DEV 與 API 規格，路由 `/YMES/WIP/LotSplitCarrier`。兩條 Core 直接引用 17 表，逐名核對均已有 CREATE TABLE reference，沒有新缺表需 Oracle DDL／CREATE-only；家用端仍要核 live PostgreSQL、追 helper 間接表並完成載具／元件 Slot 一致交易。原 Change Product 按鈕未傳產品欄的來源差異見模組 MD。下個 menu 功能為 WP211「併批處理」。
- **2026-11-20 WP211 接續**：WP211 `LOT MERGE` 已依 `frmBR_L_Merge_GEN`、`Exe_Manual_LotMerge` 與 `BR_Manual_LotMerge` 完成 Vue DEV、`/YMES/WIP/LotMerge`、規格與家用端 API handoff。八張直接表均有既存 source DDL／CREATE-only；沒有新 SQL。來源中至少兩批的檢查已註解，MO 跨工單由 `AllowDiffMOMerge` 控制，OS、包裝、GoodBin 與 BR 後續轉站分支見模組 MD。下個 menu 功能為 WP212「併批處理_元件」。
- **2026-11-20 WP212 接續**：WP212 `LOT MERGE_COMP` 已依獨立 WinForms、Service、Core 完成 `/YMES/WIP/LotMergeComponent` Vue DEV、右側元件 Grid、至少兩批與載具守門，並交付規格及家用端 API handoff。十張直接表均有 source DDL／CREATE-only，無新 SQL。Form 的載具檢查迴圈實際只查 `txtLotNo`，正式 API 須逐來源批檢查，詳模組 MD。下個 menu 功能 WP213「併批處理_等級」。
- **2026-11-20 WP213 接續**：WP213 `LOT MERGE_BIN` 已依獨立 WinForms／Service／Core 完成 `/YMES/WIP/LotMergeBin` Vue DEV、SysBin 動態欄、GoodBin 參考批、全選、Go／Assign 與家用端規格。Core 八張直接表中七張沿用現有 refs，`TBLWIPMERGECONTENT_BIN` 以受保護 Oracle profile 唯讀取得 22 欄 source DDL／metadata，並提供 CREATE-only。家用端須核 live PG、實作 Bin/GoodBin 交易；下個 menu 功能 WP214「併批處理_載具」。
- **2026-11-20 WP214 接續**：WP214 `LOT MERGE_CARRIER` 已依 `frmBR_CL_Merge_GEN`／`frmCarrierMerge_Comp`、Service／Core 完成 `/YMES/WIP/LotMergeCarrier` Vue DEV，一般載具合併與有元件 Slot 移動都在頁內。11 張 Core 直接表均已有 source DDL／CREATE-only，無新 SQL；原 Form 外包 helper 錯傳 CarrierNo、Core 同 OS AND 條件疑點已交接。家用端核 live PG、實作載具／Slot／元件一致交易。下一個 menu 功能 WP215「元件分片處理」。本輪未執行 build/test/browser。
- **2026-11-20 WP215 接續**：WP215 `LOT COMP SPLIT` 已依 `frmSplitComponent`、`wsWIP.InitRunSplitComponentNo`／`EXE_SplitComponent`、`clsWIP` 核對並完成 `/YMES/WIP/ComponentSplit` Vue DEV、2–26 元件預覽、良／報廢量守恆、載具拒絕與家用端 API 規格。14 張 Core 直接表中 12 張沿用 refs；公司端用受保護 MESTEST 唯讀取得 `TBLWIPCOMPONENTBASIS`（32 欄）與 `TBLWIPREVERSEHISTORY`（11 欄）source DDL／metadata，提供 CREATE-only。家用端核 live PG 再做缺口 migration／原子編號與交易。原 CarrierNo 欄隱藏且 Core 新元件上載具已註解。未執行 build/test/browser。
- **2026-11-20 WP914 接續**：`LOT HOTLOT AND PRIPORITY CHANGE` 已核 WinForms Form／Designer、`wsWIP.EditLotBasis_Confirm`、`clsLot.EditLotBasis`，完成 `/YMES/WIP/HotLotPriority` Vue DEV 查詢／勾選／掃描／HotLot 與 Priority，規格與家用端 API handoff 見模組索引。只更新 `TBLWIPLOTBASIS`，所需源表均有 SQL reference；無新 Oracle 查詢或 CREATE SQL。原 Form 逐列按 BaseLotNo 更新可能部分成功，正式批次應以版本／交易和去重處理。下個待處理群組為 WP501／WP502 等「異常與等待」；WP501 Set 會開 `WP_BRERFCreate` 約 5,000 行共用表單，須一併核對。未執行 build/test/browser。
- **2026-11-20 WP501 接續**：已核 `frmImmediateHoldSet`、共用 `frmBRERFCreate`、`wsWIP.Exe_ERF_Create`、`clsLot.UpdERF_Create`，完成 `/YMES/WIP/ImmediateHoldSet` Vue DEV 查詢、Set、異常單分類／原因／元件 Area／Confirm 本機模擬。受保護 MESTEST 唯讀查得 `TBLWIPERFCREATEDATA`、`TBLWIPERFHOLDREASON`、`BKTBLWIPERFCREATEDATA` 的 source DDL／metadata；另三張 ERF Basis／ReasonDisp／AttachFile 沿用 QC409 source，六表 CREATE-only 在 `mestest_wip_wp501_create.sql`。家用端核 live PG 再做正式原子交易。附件/PDF/通知與設備實際占用交易仍是 DEV 簡化；設備共用/獨佔假分支已在後續補核，詳下方記錄。未執行 build/test/browser。
- **2026-11-20 WP502 接續**：已核 `frmImmediateWaitSet`、共用 `frmWaitDescription`、`wsWIP.Exe_Wait_Set`、`clsLot.SetLotStateToWait`，完成 `/YMES/WIP/ImmediateWaitSet` Vue DEV 七欄查詢、15 欄勾選 Grid、Select All／掃描、彈窗說明與逐批假 Wait。原 Form 將多批 LotNo 逗號連接後送給只接受單值的 `CheckLotPackage`，正式端須逐筆查；原迴圈中途失敗可部分完成。WaitBasis 等七張 Core 直接表沿用現有 refs，無新增 CREATE。下一項可核 WP503 批次立即異常設定。未執行 build/test/browser。
- **2026-11-20 WP503 接續**：已核 `frmImmediateHoldSet_Batch`、專屬 `frmBRERFCreate_Batch`、`wsWIP.Exe_ERF_Create_Batch`、`clsLot.UpdERF_Create_Batch`，完成 `/YMES/WIP/BatchImmediateHold` Vue DEV 十欄＋時間查詢、16 欄多選 Grid、批次異常彈窗和 `ERFBatchHoldGenType` 0/1 假交易。0 為單 ERF 多批、寫 BatchLot；1 為逐批 ERFType2、不寫 BatchLot且可能部分成功。BatchLot Oracle source 沿用 QC409，本批補單表 PG CREATE-only。Core 的 FutureHoldLog/Reason 僅 ERFType3 使用，已有公司端受保護 Oracle 唯讀結構供下一個 Future Hold 規格；不列 WP503 migration。詳見模組規格；未執行 build/test/browser。
- **2026-11-20 WP504 接續**：已核 `frmFutureHoldSet`、`wsWIP.Exe_FutureHold_Set`／`CheckLotPackage`、`clsLot.UpdFutureHold_Set`／`ChkFutureHold`，完成 `/YMES/WIP/FutureHoldSet` Vue DEV 六欄 Query、八欄 Lot Grid、Selected Lot/掃描、PS→OP 多選、Start/End、QC 原因與假 Set。原 Form 多批包裝檢查有逗號單值缺陷；Core 按 Lot×OP 替換 FutureHold/Reason，Set 不立即 Hold。WP503 階段唯讀查到的 Reason/Log DDL/metadata 已交付，PG CREATE-only 保留 Log 無 PK。規格與家用端 API/生命週期 handoff 見索引；未執行 build/test/browser。下一項依 inventory 可處理 WP505 預先等待設定、WP506 預先異常解除。
- **2026-11-20 WP505 接續**：已核 `frmFutureWaitSet`、`wsWIP.Exe_FutureWait_Set`／`CheckLotPackage`、`clsLot.UpdFutureWait_Set`／`ChkFutureWait`，完成 `/YMES/WIP/FutureWaitSet` Vue DEV 六欄 Query、六欄 Lot Grid、Selected Lot/掃描、PS→OP 多選、WaitTime Start/End、可空說明與假 Set。原 Form 多批包裝檢查同樣有逗號單值缺陷；Core 按 Lot×OP×WaitTime 交易替換 FutureWait，不立即 Wait。FutureWait source/CREATE 沿用 WP201，無新 SQL；下一項 WP506/507 Release。未執行 build/test/browser。
- **2026-11-20 WP506 接續**：已核 `frmFutureHoldRelease`、`wsWIP.DelFutureHold`、`clsLot.DelFutureHold`，完成 `/YMES/WIP/FutureHoldRelease` Vue DEV 四種勾選查詢、九欄 Grid、單列 Release/Close，並讀寫 WP504 共用假資料。來源只檢選取列 LockFlag，Core 以 Lot/OP/HoldTime 刪主表與原因，可能刪同鍵其他 Module/Serial/鎖定列；DEV 先檢整個實際刪除範圍。資料 DDL/CREATE 沿用 WP201/WP504，無新 SQL；正式 API 的精確或批量契約交家用端。下一項 WP507 預先等待解除。未執行 build/test/browser。
- **2026-11-20 WP507 接續**：已核 `frmFutureWaitRelease`、`wsWIP.DelFutureWait`、`clsLot.DelFutureWait`，完成 `/YMES/WIP/FutureWaitRelease` Vue DEV Lot/OP/WaitTime 勾選查詢、六欄 Grid、單筆假 Release，與 WP505 共用 localStorage。原 Form 的 Lot 查找、Find 均隱藏；Service 傳完整三鍵，Core 通用方法若缺鍵可擴大 DELETE，正式 API 必須強制三鍵。FutureWait source/PG CREATE 沿用 WP201，無新 SQL；下一項 WP508 ERF Basis。未執行 build/test/browser。
- **2026-11-20 WP508 接續**：已核 `frmERFBasis`／`wsWIP.LoadERFBasisJoinLotBasis`／`clsLot.LoadERFBasisJoinLotBasis`，完成 `/YMES/WIP/ErfBasis` 六條件＋日期、batch member 查詢、25 欄 Grid 與 8D 待接提示。追 `WP_ERFInformation` 後更正「只讀」描述：附件 Grid 有 View/Delete，會保護異常單產生檔；DEV 已補五頁欄位與假附件操作。受保護 MESTEST 唯讀取得 8D Basis 43 欄及 LotDisposition 16 欄/PK/索引 DDL/metadata，交 PG CREATE-only；OCAP 附件源 DDL 沿 QC409，CREATE 補在 WP508info。正式五頁真資料/附件 API 與 WP801 8D 工作流待家用端；公司端接著追 WP801 source。未執行 build/test/browser。
- **2026-11-20 WP801 接續**：已追 `frmWP8DBasisFactory`／Def、Service/Core/流水號；`/YMES/WIP/8DBasisFactory` Vue DEV 有四狀態/QRSNo、40 欄、ADD/EDIT/DEL/Copy/Approve/ERFINFO，與 WP508 無 QRSNo 的假 ERF 建立關聯。主表 DDL 沿 WP508，Oracle 唯讀補兩張 SerialRule source DDL/metadata；原 first_phase PG CREATE 漏五個 Oracle default，新交準確 CREATE-only。公司端未連 PG、未 build/test/browser。家用端負責真序號/ERF 原子交易、Issue Job、API/遷移；公司端下一項 WP802 8D 維護來源。
- **2026-12-01 WP801 查詢／權限來源補充**：桌機 `D:\iMES\CSiMES` main `02df645b` 已核 WinForms→Service→Core；Form 以 generic QRSNo SearchFieldName/Value 查詢，SQL helper 實作及 deployed build 對照缺失；Core 直接 QRSNo/QRSSummary 條件為包含，無 ORDER BY。`ExeGroupControlPriv` 走 wsSYS FunctionNo 映射與 wsUSR 使用者控制項設定，屬 WinForms UI gate；`Load8DBasisFactory` 查詢路徑未見 method-level Function ACL／row scope。正式 API 權限與資料範圍仍由家用端 server-side 定義，不讀 Oracle 業務設定列。詳 [WP801 規格](modules/WIP/廠內8D矯正單.md)及[公司待辦](../todolist_officepc.md)。
- **2026-11-20 WP802 接續**：已追 `frmWP8DMaintain`、`frmWP_8DMaintainDefine`、子 Form 入口與 `wsWIP`/`clsWIP`；`/YMES/WIP/8DMaintain` Vue DEV 有 38 欄已簽核/未結案清單、Basis 至 D9 十頁及 D1–D7 明細/Verify/Track、D8 假總結、附件檔名與 WP508 有 QRSNo 直達。公司端用受保護 MESTEST 唯讀取得 12 張 8D 子表 source/index/metadata，另交 PG CREATE-only；TeamMember 是 unique index、無 PK constraint。專屬 Form/FishBone/附件 BLOB 詳情的 DEV 簡化見 `docs/modules/WIP/8D矯正單維護作業.md`。家用端接真 API/PG，下一項公司端 WP803 結案作業；未連 PG、未 build/test/browser。
- **2026-11-20 WP803 接續**：已追 `frmWP8DClose`／Def、`wsWIP`/`clsWIP`；`/YMES/WIP/8DClose` Vue DEV 有四狀態、五條件、九欄、結案編輯、D1 lookup、多選 Approve 及 8DQuery 唯讀。Release/ReleaseLog/TeamMember/Basis 沿 WP802/WP508；另唯讀取得部門表 14 欄 Oracle DDL/metadata，PG CREATE-only 補原 bootstrap 四個 default。WinForms Pending 提前結案、工作流 SQL 改錯表與 ActiveRow 錯列詳見 `docs/modules/WIP/8D矯正單結案作業.md`；家用端須用原子交易/正確 Issue 表接正式 API。當時下一項 WP804 已完成；未連 PG、未 build/test/browser。
- **2026-11-20 WP804 接續**：已追 `frmWP8DQuery`、`wsWIP.Load8DBasisFactory`、`clsWIP.Load8DBasisFactory`；`/YMES/WIP/8DQuery` Vue DEV 十組條件、39 欄跨狀態查詢、ERFNo 外部參數與 WP802 唯讀十頁。來源只勾 WIPERF/Other 會漏 QRSClass 條件，已於 DEV 修正並在 `docs/modules/WIP/8D矯正單查詢.md` 記錄。主表 Oracle source/PG CREATE-only 沿 WP508，無新表；家用端接分頁真 API。未連 PG、未 build/test/browser。
- **2026-11-20 WP501 Release EQP 補核**：來源 Form → wsWIP → clsLot 確認 0 行警告無法阻擋提交，且把無設備與其他 Lot 共用混在一起。公司 DEV 已補 Vendor/Material、數字 EquipmentState 選單、共用／獨佔設備兩種假分支與原 v1 storage 增量升級。`TBLWIPTEMP_EQUIPMENT`、`TBLEMSEQUIPMENTSTATE`、`TBLEQPSTATEBASIS` 都有既有 reference，無新增直接表。詳 `docs/modules/WIP/立即異常設定.md` 和 home TODO；正式 API 必須在交易中驗證設備占用。接續 inventory 其他未完成 WIP 功能。未連 PG、未 build/test/browser。
- **WP203「過帳設備設定」（`EQP FAVORITE SETUP`）公司端 DEV 與 handoff 已完成。** 原始來源為 `STD/MESWin/WIP/WP_EquipmentFavorite/frmEquipmentFavorite.vb`、`frmEquipmentFavoriteDef.vb`、`STD/MESws_STD/wsSTD/wsEQP/wsEQP.cs`、`STD/MESkc/kcEQP/clsEQPBasis.cs`。重用 WP204 的 `TBLEQPFAVORITE` source DDL/CREATE-only；沒有新增 Oracle table。HostId 是 workstation-scoped，Production API 不得信任瀏覽器傳值。
- **WP103「列印流程卡（RUN CARD）」公司端 DEV 與 handoff 已完成**，規格為 `docs/modules/WIP/列印流程卡.md`，FunctionKey `WP103` 路徑 `/YMES/WIP/RunCard`。來源 Form/Service/Core 和 RunCardStyle 0/非 0、Lot 查詢、RunCard Log、Net Flow、Runcard template／Product RunCardMap 分支均已記錄。無新增專用表／DDL；DEV Preview 使用假 lot/流程，Print 不送出實體工作。Production API、PDF renderer、ProductMap/PD_Kit 移植與 PostgreSQL live schema 核對交家用端依 `todolist_homepc.md` 執行。
- **WP113「LOT SHEET PRINT」THEIL 專用頁已完成公司端 source trace、DEV 假資料頁與 API handoff**，規格 `docs/modules/WIP/LOT_SHEET_PRINT.md`，路徑 `/YMES/WIP/LotSheetPrint`。來源為 THEIL WinForms/Service/Core 與 ActiveReports；假資料包含 MO/建立日期篩選、Current/Original Process、Lot Sheet/Empty Version 預覽及不連印表機的 Print 模擬。重用既有 Lot Property 與 THEIL Matrix，無新增表／DDL。Production 查詢、報表 renderer 與 print count 原子更新交家用端依 `todolist_homepc.md` 執行。
- **WP104「使用者登入作業（上工）」公司端 DEV 與 source/API handoff 已完成**，規格 `docs/modules/WIP/使用者登入作業_上工.md`，路徑 `/YMES/WIP/OperatorClockIn`。已依 WinForms、wsUSR/wsOP/wsWIP_OperatorState、clsOperatorState 實作假員工、班別、OP mode、LoginPlace 與 auto-clockout 確認。Oracle 只讀新查 `TBLWIPOPERATORSTATE` 和 `TBLWIPOPERATORLOG`，DDL／metadata／CREATE-only 在 `database/reference/mestest_wip_wp104_*`；重用 WP305 的 LotLoginState。Production credential verification、交易及 live PG schema 核對交家用端依 `todolist_homepc.md` 執行。
- **WP105「使用者登出作業（下工）」公司端 DEV 與 source/API handoff 已完成**，規格 `docs/modules/WIP/使用者登出作業_下工.md`，路徑 `/YMES/WIP/OperatorClockOut`。依 WinForms/Service/Core 模擬員工驗證、現況篩選、預設全選與逐列下工；沿用 WP104 OperatorState／OperatorLog 和 WP305 LotLoginState。沒有新增 Oracle 表或 DDL；Production API 與 PostgreSQL live schema 核對交家用端。
- **WP107 Lot Operator Clockin 批次上工 DEV 與規格已完成**，見 `docs/modules/WIP/批次作業員上工.md`，路徑 `/YMES/WIP/LotOperatorClockIn`。依 menu metadata 核實 FunctionNo／FunctionKey 為 `LOT OPERATOR CLOCKIN`／`WP107`；頁面依 LotStatus/ClockStatus/PS/OP 查詢候選 Lot，預設全選，按 mode/location 去重後一次模擬批次上工，並與 WP104/WP105 共用假 OperatorState。沿用 WP104/WP305 Oracle references，無新 DDL。
- **WP108 Lot Operator ClockOut 批次下工 DEV 與規格已完成**，見 `docs/modules/WIP/批次作業員下工.md`，路徑 `/YMES/WIP/LotOperatorClockOut`。FunctionNo／FunctionKey 核實為 `LOT OPERATOR CLOCKOUT`／`WP108`；頁面依預設 ClockStatus=Clocked In 查詢、可選員工篩選、同步勾選同 UserNo+LoginPlace rows，按來源批次去重模擬下工；共用 WP104/WP105 假狀態／歷程，沿用 WP104/WP305 refs，無新 DDL。
- **作業員 OP／Area 登入登出 DEV 與規格已完成**，見 `docs/modules/WIP/作業員登入登出_OPArea.md`，路徑 `/YMES/WIP/OperatorLogin`。來源使用 `TBLUSROPERATORLOGINSTATE`、`TBLUSROPERATORLOGINLOG`，但公司端 MESTEST 所有可見 Owner/Synonym 查無這兩表；未製作推測 CREATE，家用端應先核 live PG schema，並取得正確 Oracle DDL 再決定 migration。
- **WP111 生產批人員登入登出（OPERATOR LOGIN_LOT）DEV 與規格已完成**，見 `docs/modules/WIP/生產批作業員登入登出.md`，路徑 `/YMES/WIP/OperatorLoginLot`。FunctionNo／FunctionKey 依 menu metadata 核實為 `OPERATOR LOGIN_LOT`／`WP111`。DEV 呈現 CallType=MenuItem，規格涵蓋 BR 呼叫端 1/2/3；共用 WP104 OperatorState/Log 與 WP305 LotLoginState，沒有新表／DDL。
- WP301 設備上料已核對 `frmEQPMaterialLoading`／`wsWIP_Material`／`clsMaterialHandler`，完成物料、元件、半成品模式的 DEV 假資料頁。四張專用表及 RawLog DDL／metadata／CREATE-only 在 `database/reference/mestest_wip_wp301_*`；2026-11-29 校正後共有 18 張直接相依（四張專用表、14 張共用表，含設備主檔）。RawLog source metadata 於 2026-12-01 補齊，家用端須核對 live schema／encoding；未連 YMES PostgreSQL、未實作 Production API／migration。
- WP302 載具現況管理已核對 `frmCarrierState`／`wsEQP`／`wsWIP`／`wsINV`／`clsCarrierBasis`，完成 Vue DEV 放入、取出、清空及隱藏狀態操作。三張新查證表 DDL／metadata／CREATE-only 在 `database/reference/mestest_wip_wp302_*`；Lot／Component／CarrierType 等沿用既有 references。未連 YMES PostgreSQL、未實作 Production API／migration。

- PD102 DEV 子視窗已分段完成 Property、Parameter、Business Rule、OPDescription、RecipeGroup、Accessory、Resource、SubOP、Program、Default、RunTime、QC Item。各功能的 WinForms 證據、DDL 及 API handoff 在 `docs/modules/PRD/` 與兩份 TODO。
- RunTime 已完成單列／表格編輯與套用。QC Item 已完成依 OP 指派與檢驗類型，QC Import／QC Chart 的 Excel 流程待接續。兩項 DDL 依 MESTEST 字典實查重建，Production API 由家用端接續。
- Packing Set、EQPCapItem、eSOP、EquipmentSpec、APS Integration 和 Bin 已完成 DEV 設定與 Oracle 交接。`GBOMImport`／`GBOMExport` 已完成 DEV 備份操作與客製表交接，工作簿解析和資料匯入待正式接入。

## Default 已核實事項

- WinForms 入口 `btnDefault_Click` → `frmProductLoadDefault` → `wsPRD.UpdPRDOP_BatchDefault` → `clsProduct.UpdPRDOP_BatchDefault`。
- `Product Process OP` 對應 `DefaultOP=2` 且預設選取；`All PS OP` 對應 `DefaultOP=1`。父畫面沒有產品流程時不開表單。
- 複製旗標：Parameter、BusinessRule、Description、OPResource、QCItem、SubOP、APS。產品 IssueState 非 0 時 Checkbox/Apply disabled，Radio 仍可選。APS 受 `ExecuteAPS` 顯示控制但 Designer 預設 checked；QCItem 初始狀態由 `PRDDefault_QCItemAutoChecked` 控制。
- Oracle APS product table 字典是由 Windows PowerShell 5.1 + ODP.NET 直連唯讀取得。`DBMS_METADATA.GET_DDL` 回 ORA-03135；ALL_TAB_COLUMNS/ALL_CONSTRAINTS/ALL_CONS_COLUMNS/ALL_INDEXES 可查。欄位/PK 以 `database/reference/mestest_prd_default_aps_source_ddl.sql` 為準。

## Oracle 連線與安全

- 查 DDL 固定使用 Windows PowerShell 5.1 + `STD/MES_S_DLL/Oracle.ManagedDataAccess.dll`，由本機受保護 profile 取得連線字串後直接讀 Oracle metadata；不用 DBeaver GUI 抄 DDL。
- 公司筆電本次實際讀取的受保護設定檔是 `C:\Users\11019\.codex\attachments\14ce649b-edc6-4e1a-bfab-e971ae8a0cca\pasted-text.txt`（JSON），Oracle 測試連線欄位為 `DatabaseConfigs.CS.Test.Mes.ConnectionString`，類型欄位為 `DatabaseConfigs.CS.Test.Mes.DbType`。這是筆電上的 Codex attachment 路徑，不保證桌電存在；桌電先檢查此檔是否可用，不能因路徑不同就從文件猜密碼。
- 該 JSON 還包含其他系統設定與機密。不可將檔案複製進 repo、提交 Git 或輸出內容；只在程式中讀取所需 Oracle key。若桌電不存在此受保護檔，請使用者安全地重新設定 Oracle profile。
- 公司桌機已使用目前 Windows 帳號的 DPAPI profile 驗證 MESTEST 登入及 RunTime 資料字典查詢。設定檔位於 Git repo 外，由桌機帳號本機解密。
- IP、帳號、密碼、SID 不得寫入 GitHub Markdown、SQL、source code 或 console output。桌電若沒有受保護 profile，透過安全方式請使用者重新設定；不可猜連線資料或從舊電腦文件搜尋明碼。
- 只讀 metadata，不查 MES 業務資料列、不執行 Oracle DDL/DML。PostgreSQL CREATE-only reference 不是 migration；家用端先查 YMES live schema 和 migration history。

## 使用者目標與工作規則

- 忠實復刻完整 MES 的三層 menu、WinForms 功能頁、欄位、按鈕及操作邏輯。困難處可先簡化，但要明確記錄限制，供使用者決策。
- 公司端：DEV 假資料下完成 UI/互動、模組規格、Oracle source DDL 與家用端 API/schema/Create SQL handoff。家用端：核對 PostgreSQL live schema、建立缺少的 migration/API。使用者已授權此 YMES 專案完成後分階段 commit/push GitHub。
- WinForms Form、Designer、Service/Core 是主要證據；圖片只用於版面核對。找不到原始碼/DDL時，告知具體缺少的路徑或表名，不要假裝已確認。
- 不寫入或輸出資料庫秘密。未收到使用者要求時，不執行 build/test/browser；可做靜態檢閱和 `git diff --check`。
- PD101 至 PD117、PD202、PD204、PD206、PD901、`PRD OVERSTAY` 與 `PRD OP RULE` 已完成本輪 DEV 互動與交接。各模組文件記錄正式簽核、匯入、資料權限和引擎相依。`PD_BATCHMODIFYAREA` 的客製原始碼待補。
- CP 行業設定 PDP01 至 PDP04、挑片規則 PDB01、封測產品 PDB02、產品文件 PDB04 與 PDB05 已完成本輪 DEV 與交接。PDI03、PDI01 已依部署 DLL metadata／IL 完成 DEV；兩者專用 Form／Designer 原始碼仍缺席。

## 2026-11-20 WIP WP308 接續檢查點

- WP308「載具管理_元件」已依 WinForms frmCarrierManagement／frmCarrierIn／frmCarrierChange、Service 與 Core 完成 Vue DEV 主頁與兩個子視窗；與 WP302 共用 DEV 假資料。規格為 docs/modules/WIP/載具管理_元件.md；WP303 設備耗品現況已接續完成，詳見下方檢查點。
- WP308 沒有新表；沿用 WP302、WP101、Carrier Basis/Type 的 Oracle reference。家用端需比對 PostgreSQL live schema，再實作 Carrier In/Out/Change 的登入保護 POST command、lookup 與原子交易。
- 這輪未連 YMES PostgreSQL、未部署 API、未執行 build/test/browser；詳見 todolist_officepc.md 與 todolist_homepc.md。

## 2026-11-20 WIP WP303 接續檢查點

- WP303「設備耗品現況」已依 `frmEQPConsumeStatus`、`frmEQPConsumeStatusDef`、`WP_EQPConsumeReset/frmEQPConsumeReset`、wsWIP/wsEQP 與 clsWIP/clsEQPBasis 完成 DEV 主頁及維護、設備 lookup、ConsumReset 視窗。規格：`docs/modules/WIP/設備耗品現況.md`；頁面 `/YMES/WIP/EquipmentConsumeStatus`。
- 兩張新表 `TBLWIPEQPCONSUMESTATUS`、`TBLWIPEQPCONSUMELOG` 的 Oracle source DDL／metadata／PostgreSQL CREATE-only 已建立於 `database/reference/mestest_wip_wp303_*`。設備耗品基準沿用既有設備類別 reference，設備主檔沿用既有 reference。
- WP304「設備耗品歷程」已接續完成，詳見下方檢查點。公司端仍只做 Vue DEV 假資料、WinForms／Service／Core 核對及 DDL metadata handoff；不做 YMES API／migration、不連 PostgreSQL、不執行 build/test/browser。

## 2026-11-20 WIP WP304 接續檢查點

- WP304 依 `frmEQPConsumeStatusLog`、`wsWIP.LoadEQPConsumeLog`、`wsEQP` lookup 與 `clsWIP.LoadEQPConsumeLog` 完成唯讀查詢頁；設備／耗品核取篩選、兩個 lookup、From/End Date、Query、七欄 Grid 與 Close 均已實作。頁面 `/YMES/WIP/EquipmentConsumeStatusLog`。
- 本功能只讀 WP303 已核對的 `TBLWIPEQPCONSUMELOG`，沒有新 Oracle DDL／CREATE-only；DEV 與 WP303 共用假 log storage。
- WP305「設備線上點檢」已接續完成，接手摘要見下節。公司端不連 YMES PostgreSQL、不實作 API/migration、不部署、不執行 build/test/browser。

## 2026-11-20 WIP WP305 接續檢查點

- WP305 依 `frmEQPCheckQCList`、`wsEQP/wsWIP`、`clsWIP`、`clsLot` 完成 Vue DEV `/YMES/WIP/EquipmentOnlineQC`。規格與 DEV 差異見 `docs/modules/WIP/設備線上點檢.md`。
- 直接唯讀 Oracle MESTEST 字典取得 6 表 DDL、indexes、欄位/constraint/trigger metadata：點檢 Log/Detail/Task、設備狀態 Log、設備上機歷程與 Lot 人員登入狀態。Source DDL/Index DDL/metadata/CREATE-only 在 `database/reference/mestest_wip_wp305_*`。`TBLWIPCONT_EQUIPMENT` 原始無 PK；不可自行補 key。
- Vue DEV 使用 localStorage `ymes.dev.wp305-equipment-online-qc.v1`，測項涵蓋 QCType 0–3、多筆 D01-D10、Wait QC、Re QC、未完成確認及結果存檔。NG + UnValidAction 的設備狀態/生產下機副作用尚未在 DEV 寫假 DB 狀態，已明列於規格。
- 正式 API 需保留 Header/Detail/Task 原子交易、server-side QC 結果計算、check-in 不允許部分存檔，以及失敗設備狀態變更時共用 WP201/WP204 下機 command；家用端先比對 live schema/migrations，只補缺少物件。
- WP306「設備點檢歷程」與 WP307 Production 唯讀 UI 均已完成公司端 API GET 接線；WP307 layout relation table 因 API 不含 AddFlow 幾何欄位屬明示簡化，Login／Logout 仍停用。下一項依 WIP 優先順序與清冊待辦繼續，WPI05 原始來源缺失時記錄缺項並接續其他可核對工作。公司端不連 YMES PostgreSQL、不改 API/migration、不部署。

- **2026-11-20 WP510 接續**：已依 `STD/MESWin/WIP/WP_WaitBasis` 與 `WP_WaitInformation`、wsWIP/clsLot 完成 `/YMES/WIP/WaitBasis` Vue DEV 六組勾選查詢、15 欄 Grid、七欄唯讀 Wait Info，並合併 WP502 已建立的本機 Wait。Oracle MESTEST 只讀查得 `TBLWIPWAITLOTDISPOSITION` 13 欄、無 PK/trigger、WAITNO 非唯一 index 的 DDL/metadata，PG CREATE-only 在 `database/reference/mestest_wip_wp510_disposition_*`；主表沿 WP201、NodeBasis 沿 PRS104。家用端接授權分頁 API；公司端下一項 WP509 或 WP511。未連 PG、未執行 build/test/browser。
- **2026-11-20 WP511 接續**：已核 THEIL BU1 等待處置主 Form、七個 Split/Merge 子窗入口、`wsWIP.LoadWaitBasisJoinLotState`、`THEIL.wsWIP_Wait.Exe_Wait_LotRelease`、`tcWIP.clsLot_Wait` 及群組權限 `LoadDispPriv`。Vue DEV `/YMES/WIP/WaitDisposition` 有六欄查詢、17 欄 Grid、10 個可見選項、批次/Partial/路由守門與簡化分併批對話框；WP510 會顯示其假解除結果。Oracle MESTEST 唯讀查得新表 `XX_TBLWAITPRIV` 14 欄／GROUPNO PK source DDL、metadata，PG CREATE-only 在 `database/reference/mestest_wip_wp511_priv_*`；其餘 Wait/USR/PRS 表沿現有 references。規格 `docs/modules/WIP/等待處置.md` 明列 DEV 簡化及真交易差異；家用端核 PG live schema、權限、分併批七種交易並做 API。公司端下一項 WP509；未連 PG、未執行 build/test/browser。
- **2026-11-20 WP509 接續**：已核 THEIL BU1 未解除異常單主/處置 Form、七個分併批子窗入口及 `wsWIP`/THEIL `wsWIP_ERF`/Core。Vue DEV `/YMES/WIP/ErfUnreleased` 提供六條件、23 欄、ERF Disp/Abort/Create/Info、狀態 0–3/11 分頁、14 種 Lot 處置及簡化 OCAP/分併批；詳 `docs/modules/WIP/未解除異常單.md`。公司端以 PowerShell 5.1 + 受保護 MESTEST profile 唯讀查得新權限表 `XX_TBLQCHOLDPRIV` 18 欄／GROUPNO PK 原 DDL/index/metadata，PG CREATE-only 在 `database/reference/mestest_wip_wp509_priv_*`；無業務資料讀寫，未連 PG、未執行 build/test/browser。家用端做正式 API、群組/OCAP/ERF/Lot 原子交易及七子窗；公司端接續下一未完成 WIP 功能。
- **2026-11-20 WP106 接續**：已核 `frmOperatorOnline`/Designer、`wsWIP_OperatorState`/`clsOperatorState`；Vue DEV `/YMES/WIP/OperatorOnline` 共用 WP104/105 假 State/Log，支援 OP/Area/Equipment 多選並集、七欄 Grid、逐列 SignOut/確認及外部唯讀入口。規格 `docs/modules/WIP/使用者登入資訊.md`、家用端 API 待辦已補；Oracle State/Log DDL/PG CREATE-only 沿 WP104，LotLoginState 沿 WP305，無新增表。公司端未連 YMES PostgreSQL、未 build/test/browser；下一項 WP109 SWR BASIS。
- **2026-11-20 WP109 接續**：已核 `frmWIPSWRBasis`／Def、`wsWIP`／`clsWIP`，Vue DEV `/YMES/WIP/SwrBasis` 覆蓋七勾選查詢、四狀態、14 欄 JOIN Grid、右側操作鍵、ADD/EDIT/Copy/Approve/Void/附件檔名示意。公司 PowerShell 5.1 + 受保護 MESTEST profile 唯讀取得 `TBLWIPSWRBASIS` 15 欄、`TBLWIPSWRDETAIL` 2 欄、共用 `TBLSYSSERIALNO` 2 欄 source DDL/index/metadata；PG CREATE-only 在 `database/reference/mestest_wip_wp109_create.sql`。無 FK/trigger；正式 API 要修正原 PENDING 作廢假成功、JOIN 重複核准、附件末 byte、SQL 拼接。家用端核 live PG、實作交易/附件/稽核並驗收；公司端未查業務列、未寫 Oracle、未連 PG、未 build/test/browser。詳 `docs/modules/WIP/特殊生產需求維護.md`。下一項依 WIP 清冊找未完成功能。
- **2026-11-20 WP112 接續**：已核 THEIL 撤派工 Form/Service/Core/SAP 拋轉來源；Vue DEV `/YMES/WIP/UndoDispatch` 兩模式、MO 查找、13 欄勾選 Grid、全選與逐批假 Confirm。公司端用受保護 MESTEST profile + PowerShell 5.1 **唯讀**取得六表 `TBLWIPCONT_MATERIALLOT`、`TBLSYSSERIALCREATEMAX`、`XX_TBLOEMO_OS_BU1`、`ZPPT0025A/B/C1` 原始 DDL/index/metadata 與 PG CREATE-only `database/reference/mestest_wip_wp112_create.sql`；外部 `THSAP.*@SAP_DBLINK` 真契約未核。家用端必須接 SAP/Log/Inventory provider，未具備時正式 POST 不可假成功；規格在 `docs/modules/WIP/工單撤派工.md`。公司端未查業務列、未寫 Oracle、未連 PG、未 build/test/browser；後續依 WIP 清冊選下一項。

## IV501 checkpoint

- 規格：[IV501 成品庫庫房資料](modules/INV/成品庫庫房資料_IV501.md)。DEV route `/YMES/INV/FgdInventory`；庫房查詢顯示 `LocQty>0`，選列先查 Component，無 Component 才依 `TBLSYSBIN.BinOrder` 顯示 Lot Bin；FGD In 使用 Source=30。
- 已直接核對 `frmINVFGDInventory`／`frmINVFGDInConfirm`、相關 Service 與 `clsInventory.ExeFGDIn`。重要風險：`AddINVTransactionState` 會吞內層 `ExeINVTransactionState` 例外，外層仍可能回 success，雖然 Basis 已標 State=3；正式 API 不可沿用。
- DDL／metadata 沿用 WP201／WP605、QC409 WIP Bin、PRD Bin refs；沒有新表或 CREATE SQL。桌機未重連 Oracle、未連 PostgreSQL、未 build/test/browser。
- IV502、IV503、IV212 均已完成；下一項 IV204「開立庫存調整單」。

## IV310 checkpoint

- 規格：[IV310 包裝拆並箱作業](modules/INV/包裝拆並箱作業.md)。DEV route 為 /YMES/INV/PackingCombineDismantle，拆箱 mode 0／1／2 與並箱掃描／容量檢核／假歷程已交付。
- WinForms Form／Designer、wsWIP／wsINV Service、clsLot／clsInventory Core 均有直接核對；Combine 寫入前 Core stale-state 驗證已註解，Service 先拆目標再併入為兩段 Core 寫入，Lot transfer 是非同步呼叫且吞錯。正式 API 需要重新核對交易與 CloseFlag，不可依賴 browser payload。
- 包裝 DDL／metadata 與 PG CREATE-only 沿用 WP601 的 19 張共用表 references，沒有 IV310 專屬新表；家用端核對 live schema 後實作原子拆並箱 API、冪等 operation ID 與授權 label job。公司端未連 PG、未 build/test/browser。

## WP 系列續接記錄（2026-12-01）

- WP602「包裝工單標籤補列印」已由公司桌機完成 Form／Designer、`wsWIP`／`clsLot` 原始碼核對、Vue DEV 假資料互動、模組規格及家用端 handoff；詳 `docs/modules/WIP/包裝工單標籤補印_WP602.md`。
- WP602 原生功能清冊標示「未掛入 MenuItem」。DEV 入口是從 WP601 頁面開啟，不更動原生選單身份。
- `TBLWIPLABELPRINTLOG_PKG`、`TBLWIPLABELREPRINTLOG_PKG` Oracle DDL／metadata 待桌機 Oracle protected profile 可用後唯讀核對；未猜 CREATE、未連 YMES PostgreSQL／做 API/schema、未使用實體標籤印表機。
- WP611「不良品入庫至 TipTop」已完成桌機 Form／Designer、TipTop Create／Undo、wsMES／clsWIP／clsINV 核對、DEV 假資料、規格與家用端 handoff。ReferenceLotNo 先查 LotState 取第一筆 MONo，之後載入該 MO 的全部不良列。原始碼的 CloseLot 註解與可執行條件衝突、SQL helper 原子性未證實、成功後空 MONo 刷新可能為空清單，已列入規格。三張共用報廢庫目的表缺可信 Oracle DDL／metadata；桌機沒有受保護 Oracle profile，未猜 CREATE-only。
- WP612「工單退料至 TipTop ERP」已完成公司端 Form／Designer、TipTop Create、`wsMES`／`clsOE`、Vue DEV、規格與家用端 handoff；`TBLOEMOMATERIALTOERPLOG` Oracle DDL／metadata 缺失，桌機受保護 profile 不存在，未猜 CREATE-only。舊 Form 在 ERP 成功、MES 失敗後不呼叫 ERP Undo，已列為家用端對帳／補償需求；原生功能未掛入 MenuItem。
- WP615「工單退料至 WorkFlow ERP」已完成主／重拋 Form 與 Designer、WorkFlow XMLAdapter、`wsMES`／`clsOE`、DEV 假資料及規格／家用端 handoff。`TBLOEMOMATERIALTOERPLOG`、`TBLERPReThrowTicket` DDL／metadata 缺失，桌機 protected profile 不存在；未猜 CREATE-only。狀態轉換、ERP 逾時票券與多句 Core SQL 原子性／rowcount 風險均有記錄；原生功能仍未掛入 MenuItem。
- WP617「工單退料至 T100 ERP」已完成 Form／Designer、T100 request、`wsMES`／`clsOE` 核對，DEV fallback、規格與兩端 handoff；詳見 `docs/modules/WIP/工單退料至T100_ERP_WP617.md`。`TBLOEMOMATERIALTOERPLOG` DDL／metadata 因桌機受保護 Oracle profile 不存在而待補，未猜 CREATE-only。
- WP618「不良品入庫至 T100 ERP」已完成公司端交付，詳見 [WP618 規格](modules/WIP/不良品入庫至T100_ERP_WP618.md) 與 [公司端待辦](../todolist_officepc.md)。Source 0／1／2、T100/MES 補償缺口、CloseLot 差異與 Oracle profile 缺失已記錄。
- WP624–WP628 已完成公司端交付；WP628 規格見 `docs/modules/WIP/取消入庫至TipTopICD_ERP_WP628.md`。WP FunctionKey 盤點沒有下一個待復刻 WP 功能；Oracle metadata 缺口與家用端正式 API/schema handoff 仍依各規格分工處理。

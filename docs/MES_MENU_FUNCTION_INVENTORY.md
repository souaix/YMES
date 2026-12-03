# MES Oracle 選單與功能目錄

最新接續點（2026-12-03）：PM `PM_ACCPLAN` 活動計畫資料視窗已核對 THEIL Form／inline Designer、`LoadACCMaintenancePlan` Service／Core，並補足 PM_ACCSOP「Plan Data」子視窗的欄位 Grid 與 DEV 日期調整；細節見 [規格](modules/PM/PM_ACC保養計畫資料_PM_ACCPLAN.md)。INV `CUSRECEIVE` 的 CSiMES／THEIL all-ref 精確路徑歷史未找到指定 Form／DLL 路徑；耗時的符號內容搜尋已中止，保留來源缺口、不猜 UI／schema。公司端只做 DEV 假資料與唯讀 Oracle metadata，不連 PostgreSQL、不做正式 API/schema／migration／部署。

2026-12-03 初步清冊文字交叉盤點：525 個有 FunctionKey 的列與模組規格中的 key／DEV 標記比對，沒有發現新的可直接接續候選。此為初步文字檢查，後續已用完整 FunctionNo／名稱／Form／DLL／FunctionKey 再做規格及 Vue 原始碼交叉核對，結果以下方補記為準。

2026-12-03 全功能清冊／規格／Vue 路由交叉盤點：以 PowerShell 解析 553 個 Function rows，將 FunctionNo、功能名稱、FormName、ExecutionFile、FunctionKey 比對 579 個模組 MD 與 808 個 Vue／TS／JS 檔案。`P_GOLDENMAP FILE MANAGEMENT` 是已完成的 WPP05，清冊 FunctionNo 與 FunctionKey 不同，實際頁面已由 `function:WIP:WPP05` 路由至 `/YMES/WIP/GoldenMapFileManage`；不需重做。未找到其他缺少 Vue route 的來源可用業務畫面。剩餘例外為：INV `CUSRECEIVE` 找不到直接 Form／Service／Core；`WAFERBANK` vendor DLL 依先前決定取消；`COM_MESAPI` 未掛 MenuItem；`TESTDLLWIPLBL0610`／`TESTEXEWIPLBL0610` 為測試工具。INV `IVB01`「來料庫房管理」是另一個 Industry Base 功能，不能替代 CUSRECEIVE。這是全清冊索引／規格／路由的字串交叉檢查，不等同重新逐項驗收 553 個來源或 runtime。公司端下一項需等 CUSRECEIVE 同版來源可核對；整套 YMES 尚未完成，家用端正式 API／schema／migration／部署仍依家用待辦。

2026-12-03 CUSRECEIVE 全機搜尋補記：除了 `D:\iMES`／`D:\TP-iMes`，另查可讀 C:／D: 程式與使用者目錄、File History、隱藏／忽略目錄、回收桶及額外 clone。Documents 下的 CSiMES clone 22 refs 裡，`XX_TBLINVCUSRECEIVE` 只在 `MEStc_THEIL_Acer.clsProduct.LoadCustomerBIN` 被 PDCUSTOMERDEVICE 用來查 BIN 選項；回收桶完整 THEIL clone 的 60 refs 也沒有 CUSRECEIVE Form／Service／Core。這仍是唯一找不到直接來源的清冊業務功能；精確搜尋紀錄與 IVB01 排除理由見 [來源盤點](modules/INV/收料_CUSRECEIVE_來源盤點.md)。

WPI05 來源複查（2026-12-03）：`D:\iMES`、`D:\TP-iMes`、`D:\backup` 及 CSiMES／THEIL Git 歷史未找到選單指定 `frmEQPAccessoryBasis`／`IC_FT_PKG` Service／Core 原始碼；查得的 `EP_AccessoryBasis` 是 EP203 通用配件主檔，使用 `wsEQP`／`TBLEQPACCESSORYBASIS`，不是 WPI05 WIP 領用單。WPI05 現有 DEV／規格依指定 DLL IL，來源差異及搜尋證據詳 [模組規格](modules/WIP/配件領用單維護作業.md)。

前一接續點（2026-12-03）：SYS SS602「監控程序設定」已完成 CSiMES／THEIL 六個 Form、三套 wsSYS Service、Standard／THEIL Query／Core 與 CSiMES／THEIL Agent 同 SHA 核對，並完成 /YMES/SYS/MonitorServiceBasis Vue DEV 主檔／檔案／介面／異常規則互動。詳 [SS602 規格與家用端 handoff](modules/SYS/監控程序設定_SS602.md)。四張直接表可信 Oracle DDL／metadata 缺件，桌機無受保護 Oracle profile，未連 MESTEST、未猜 CREATE；Agent 動態 SQL 識別字需由家用端 API 允許清單驗證。下一項 SYS SS603「監控程序日誌查詢」。

前一接續點（2026-12-03）：SYS SS601「監控節點設定」已完成 Form／Service／Query／Core 核對與 /YMES/SYS/MonitorNodeBasis Vue DEV 主檔／監控對象互動，詳 [SS601 規格與家用端 handoff](modules/SYS/監控節點設定_SS601.md)。兩張直接表及刪除相依資料表的可信 Oracle DDL／metadata 缺件，桌機無受保護 Oracle profile，未猜 CREATE。下一項 SYS SS602「監控程序設定」；公司端只做 DEV 假資料與唯讀 Oracle metadata，不連 PostgreSQL、不做正式 API/schema／migration／部署。

前一接續點（2026-12-03）：SYS SS513「外部集成測試」已核對 CSiMES／THEIL 同 SHA Form／Service／Core 並完成本機 DEV 假資料模擬與交接。批次來源會執行設定 SQL、呼叫外部服務及可選 Lot Reverse；DEV 完全不執行這些 side effect。`tblSYSIntegratedTesting`／ERP setting 同版 Oracle DDL／metadata 尚缺，未猜 CREATE；詳 [SS513 規格](modules/SYS/外部集成測試_SS513.md)。SS512、SS511 已完成，下一項 SYS SS601「監控節點設定」。公司端只做 DEV 假資料與唯讀 Oracle metadata，不連 PostgreSQL、不做正式 API/schema／migration／部署。

2026-12-03 盤點補記：USR UR301–UR304、SYS SS101–SS105、SS201–SS206、SS301–SS311、SS401–SS404、SS502–SS503、SSP01–SSP03、SSB01–SSB04、ISU IU101–IU104、IU201–IU203、IU202 已完成公司端 DEV／規格／handoff；SYS SS405–SS501 沒有清冊項目。AUT 的 AT101／AT102／ATB01／ATB02 也已有模組規格。OP104、OPI01、OPP01、PDI03、PDI01、GBOM 匯出、PD_BATCHMODIFYAREA、PDCUSTOMERDEVICE 已完成；PDCUSTOMERDEVICE 原始碼是在 CSiMES Git 歷史找到並完成 DEV／規格交接，詳模組索引。CUSRECEIVE 已做 all-ref 精確路徑歷史複查但仍未找到來源；一次較長的符號內容歷史搜尋中止，詳來源盤點。BR_L_COOS_GEN 與 ACC STATE CHANGE DESCRIPTION 已交付；PM099 配件保養工單下線、開立及結案已交付；PM_ACCPLAN、PM_ACCPLANADJ、PM_ACCPLANSET、PM_ACCSOP、PM_ACCSOPBATCH、`XX_PMCARRIERBATCHMAINTENANCE_THEIL`、`XX_PMACCBATCHMAINTENANCE_THEIL` 已完成，兩個保養回收功能已完成；PM_JACK 與 PM303 共用 frmPMWoFinish／PM_WOFinish_EQM_THEIL.dll；App 已配置 PM_JACK 別名路由至既有 PM303 頁面。

2026-12-03 復刻進度：ISU IU203「送簽者資料查詢」已核對 `frmCreatorIssue`／Detail、`wsISSUE.LoadIssueJobLog`／`LoadIssueByIssueMasterNo`、`clsIssue` 與 Done／Waiting 明細來源；完成固定登入者 Creator、IssueMasterNo／IssueNo／JobNo 精確條件、CreateDate／FinishDate 獨立區間、狀態清單與只讀歷程／待簽摘要 DEV。repo 缺 `TBLISUISSUEJOBLOG`／LogDetail／StateDetail Oracle DDL／metadata，桌機無受保護 Oracle profile，未猜 schema；未連 PostgreSQL／未做正式 API/schema。正式端需 session 固定 Creator、detail 再驗資料 ACL、參數化與分頁。詳 [IU203 規格](modules/ISU/送簽者資料查詢_IU203.md)，下一項 ISU IU202「簽核記錄查詢」。

前次復刻進度（2026-12-03）：ISU IU202「簽核記錄查詢」已核對 inline frmIssueLog、wsISSUE.LoadIssueJobLog／LoadIssueJobLogDetail、clsIssue；完成手動查詢、IssueMasterNo／IssueNo／JobNo／Creator 精確條件、獨立 CreateDate／FinishDate 區間、主清單／節點排序及唯讀明細 DEV。repo 缺 TBLISUISSUEJOBLOG／TBLISUISSUEJOBLOGDETAIL 可信 Oracle DDL／metadata，桌機無受保護 Oracle profile，未猜 schema；未連 PostgreSQL／未做正式 API/schema。Creator 可自行輸入，正式端需另定資料 ACL、參數化與分頁。詳 [IU202 規格](modules/ISU/簽核記錄查詢_IU202.md)。後續 OP104、OPI01、OPP01、PDI03、PDI01、GBOM 匯出、PD_BATCHMODIFYAREA、PDCUSTOMERDEVICE 均已完成；CUSRECEIVE all-ref 路徑複查仍缺直接來源；BR_L_COOS_GEN 與 ACC STATE CHANGE DESCRIPTION 已交付；後續功能進度以本清冊頂端接續點為準。

2026-12-03 復刻進度：ISU IU201「簽核狀態查詢」已核對 `frmIssueState`（inline Designer）、`wsISSUE.LoadIssueJobState`／Detail、`clsIssue` 與 EndIssueProcess；完成 IssueMasterNo／IssueNo／JobNo／Creator 完全相等篩選、單／雙邊 CreateDate、Priority 排序、選取主檔載入全部節點唯讀 DEV。repo 缺 `TBLISUISSUEJOBSTATE`／`TBLISUISSUEJOBSTATEDETAIL` Oracle DDL／metadata，桌機無受保護 Oracle profile，未猜 schema；未連 PostgreSQL／未做正式 API/schema。正式端須參數化、ACL、日期邊界、分頁，並區分現況與歷史查詢。詳 [IU201 規格](modules/ISU/簽核狀態查詢_IU201.md)，下一項 ISU IU203「送簽者資料查詢」。

2026-12-03 復刻進度：ISU IU104「簽核明細列表」已核對 `frmIssueStateDef`／簽核 detail、未來節點與附件視窗、`wsISSUE`／`clsIssue`；完成依登入者直接群組與最低 serial 的待辦、並行簽核、Approve／Reject、歷程／附件 metadata、AllowChange 未來節點 CRUD／空階 serial 壓縮 DEV。repo 缺來源狀態／歷程／SQL／附件表 Oracle DDL／metadata，桌機沒有受保護 Oracle profile，未猜 schema；未連 PostgreSQL／未做正式 API/schema。正式端須原子驗證登入者與 current assignment，處理動態核准 SQL、狀態／log／通知一致性及附件授權。詳 [IU104 規格](modules/ISU/簽核明細列表_IU104.md)，IU201 已接續完成，下一項 ISU IU203「送簽者資料查詢」。

2026-12-03 復刻進度：ISU IU102「簽核工作定義」已核對 `frmIssueJob`／Basis Def／Detail Def／AddFlow Draw、`wsISSUE`、`clsIssue`／`clsBasis_UPD`；完成工作主檔、節點 CRUD、流程對應刪除保護、同階並行節點與 DataStamp 全量 Apply Vue DEV。Basis／Detail 表 Oracle DDL／metadata 在 repo 缺件，桌機無受保護 Oracle profile，未猜 schema；未連 PostgreSQL／未做正式 API。記錄 Draw 對 NodeText／Description／audit 欄位的寫回差異、整份 replace row count 與 helper 交易核對、來源圖形缺完整 cycle／reachability 驗證；詳 [IU102 規格](modules/ISU/簽核工作定義_IU102.md)。IU103、IU104 已接續完成；下一項 ISU IU201「簽核狀態查詢」。

2026-12-03 復刻進度：ISU IU103「簽核流程對應」已核對 inline `frmIssueJobMap`／Basis Def／Detail Def、`wsISSUE`、`clsIssue`／`clsBasis_UPD` 與 `StartIssueProcess` consumer；完成 IssueNo Function、JobNo map、Add／Edit／Copy、多選 Delete、Map Detail Edit、逾時／Form 導向及 JobNo 變更重建明細 DEV。repo 缺 `TBLISUISSUEJOBMAP`／`TBLISUISSUEJOBMAPDETAIL` Oracle DDL／metadata，桌機無受保護 Oracle profile，未猜 schema；未連 PostgreSQL／未做正式 API。交接 DataStamp、node override 重置、來源無簽核引用刪除保護與 transaction 邊界待核；詳 [IU103 規格](modules/ISU/簽核流程對應_IU103.md)。IU104 已接續完成，下一項 ISU IU201「簽核狀態查詢」。

2026-12-03 復刻進度：ISU IU101「簽核群組資料」已核對 inline Form／Def、`wsISSUE`、`clsIssue`／`clsBasis_UPD` 與 Issue Job／Issue State consumer；完成主檔查詢、Add／Edit／Copy、DataStamp、多選逐筆 Delete／流程引用保護及 Group-User 雙清單成員維護 Vue DEV。repo 缺 `TBLISUISSUEGROUPBASIS` Oracle DDL／metadata，桌機無可用受保護 Oracle profile，未猜 DDL；共享 `TBLUSRUSERGROUP` 沿用 repo 既有 DDL／CREATE-only reference，未連 PostgreSQL／未做正式 API/schema。規格交接 Copy 與成員 Replace 的非原子風險、代理人列重建及 live catalog 核對。詳 [IU101 規格](modules/ISU/簽核群組資料_IU101.md)。IU102–IU104 已接續完成，下一項 ISU IU201「簽核狀態查詢」。

2026-12-03 復刻進度：SYS SSB01「測試項目主檔」已核對本機 `D:\iMES` Industry Base inline Form／Def、`wsSYS_Base`、`clsSYSMesParameter_Industry_Base`、`clsB_Basis_UPD` 與 OE／INV／WIP consumers；完成四種 IssueState、TestRecipeType／No 查詢、Add／Edit／Copy、DataStamp、刪除及 direct／Pending 核准 DEV。引用 repo 既有 `mestest_oe_wafer_test_recipe_source_ddl.sql` 與 `mestest_oe_wafer_test_recipe_create.sql`；桌機沒有可用受保護 Oracle profile，未 live 查 trigger／BYTE-CHAR／完整索引，未猜 DDL。記錄 SSB02 ConversionField 依賴、class-specific runtime summary table／dynamic column 與 EDC Raw Data DB 副作用；未連 PostgreSQL／未做正式 API/schema／未執行 DDL。詳 [SSB01 規格](modules/SYS/測試項目主檔_SSB01.md)。SSB04、IU101–IU104 已接續完成；下一項 ISU IU201「簽核狀態查詢」。

2026-12-02 復刻進度：SYS SSP03「晶圓疊圖參數設定」已核對本機 `D:\iMES` inline Form／Template Def、IC_CP_PKG `wsSYS`、`clsSYSEng`、`clsP_Basis_UPD`；完成疊圖／File Service 設定、MAP Template 查詢與 Text／Binary／AOI Add／Edit／Copy／Delete Vue DEV。`tblSYSParameter` 沿用 WP208 refs，Basis／Text／Binary 模板表沿用 WPP07 refs；AOI detail `tbl_BSYSMAPTPLDetail_AOI` 缺原生 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。記錄 DataStamp、Base64 密碼可逆、刪除引用風險及 server-side secret handoff；未連 PostgreSQL／未做正式 API/schema。詳 [SSP03 規格](modules/SYS/晶圓疊圖參數設定_SSP03.md)，SSB02 已接續完成，SSB03 已接續完成；下一項 SSB01「測試項目主檔」。

來源：2026-11-13 由公司電腦 PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀查詢 MESTEST.TBLSYSMODULE、TBLSYSMENUITEM、TBLSYSFUNCTION；第一層中文名稱取自 Customer/Production/MESClient/mesresource.zh-cht.resources。只包含系統選單中繼資料，不含 MES 業務資料。

2026-12-02 復刻進度：SYS SS502「簽核狀態變更」已核對 inline Form／Designer、Standard／Customer Production wsSYS 與 Core clsSYSIssueTool／clsBasis_UPD；完成功能、條件、影響列預覽、列選取、四種目標狀態和確認變更 DEV。repo 有 TBLOEMOBASIS／TBLOEROBASIS 來源 DDL 及 Create-only；桌機無受保護 Oracle profile，未 live 取得 IssueOption=1 的完整 IssueTable 清單，未推測其餘目標表；未連 PostgreSQL／未做正式 API。記錄來源動態 SQL、無分頁／上限、無 DataStamp 路徑缺少 row-count check、逐筆更新非原子及 MOState／ROState 重設規則。詳 [SS502 規格](modules/SYS/簽核狀態變更_SS502.md)，下一項 SYS SS503「簽核控制表單」。

2026-12-02 復刻進度：SYS SS503「簽核控制表單」已核對 inline `frmIssueForm`／Def、Standard／Customer Production `wsSYS` 三個方法及 Core `clsSYSIssueTool`，並追 `clsKit.ExeIssueControl` 執行期規則；完成 Module 篩選、規則清單、Form 控制項 EditFlag 編輯、Apply／Confirm 與整份 Form 刪除 DEV。repo 缺 `TBLSYSISSUECONTROLFORM` 可信 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。記錄 Core 儲存是按 ModuleNo + FormName 整份替換／刪除、交易原子性未核，以及 Load 可選篩選使用 `Control` 而 writer 使用 `ControlName` 的待核疑點。詳 [SS503 規格](modules/SYS/簽核控制表單_SS503.md)；依清冊下一項 SYS SSP02「晶圓針測等級基本資料」。

2026-12-02 復刻進度：SYS SSP02「晶圓針測等級基本資料」已核對 package inline Form／Def、`IC_CP_PKG.wsSYS` Service、`MEStc_IC_CP_PKG.clsSYSEng` 與 `MEStc_P_Basis_UPD.clsP_Basis_UPD`；完成 BinNo 查詢、BinOrder 排序、Add／Edit／Copy／多選逐筆 Delete DEV。`TBL_CPSYSBIN` 原生 DDL／metadata 在 repo 缺件，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。記錄 Edit 的 DataStamp optimistic condition、Form IssueState check 已註解、Delete 無引用守門與逐筆非原子；`clsLot` 依該表 BinNo 篩 wafer summary 欄位，家用端需核歷史保留／刪除影響。詳 [SSP02 規格](modules/SYS/晶圓針測等級基本資料_SSP02.md)；已接續完成 SSP01，下一項 SSP03「晶圓疊圖參數設定」。

2026-12-02 復刻進度：SYS SSP01「晶圓針測資料匯出設定」已核對 `frmWaferExportConfig`／Basis／Detail／Bin Def、`wsSYS`、`clsSYSEng`／`clsP_Basis_UPD`，並交叉檢視 WPP02 消費流程；完成 FunctionFlag=1 Basis、格式 Detail、Header 欄位排序、自訂 Bin mapping、copy／delete cascade DEV。四張來源表原生 DDL／metadata 在 repo 缺件，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE；未連 PostgreSQL／未做正式 API。記錄 Basis DataStamp、Detail／Header／mapping replace、刪除重排 ItemNo、wildcard precedence 及 server-side path／FTP 要求。詳 [SSP01 規格](modules/SYS/晶圓針測資料匯出設定_SSP01.md)；下一項 SYS SSP03「晶圓疊圖參數設定」。

2026-12-02 復刻進度：SYS SS404「日誌總覽」已核對 overview/detail inline Form／Designer、Standard／Customer Production ShowLogSummary／各來源 Service 與 Core clsSYSUserLog；完成一個月範圍 Query、事件／警告／錯誤與每日登入／Top10 圖表、圓餅開明細、來源四分頁 DEV。TBLSYSEVENTLOG 沿用 WP109 DDL；repo 缺 TBLSYSERRORLOG、TBLMESAUTORUNLOG、TBLERPTRANSACTIONLOG DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 schema；未連 PostgreSQL／未做正式 API。記錄明細 SQL 上限 5,000 無穩定排序、Service/Core 未 enforce 一個月上限及結束日補零缺漏風險。詳 [SS404 規格](modules/SYS/日誌總覽_SS404.md)，下一項 SYS SS502「簽核狀態變更」。

2026-12-02 復刻進度：SYS SS403「外部系統整合交易紀錄」已核對 inline Form／Designer、Standard／Customer Production wsSYS.LoadERPTransactionLog／LoadERPTransactionXmlLog 與 Core clsSYSUserLog；完成日期、KeyValue、Result、ExceptionFun、XML 搜尋、TakeXML 四頁籤與 SaveXML DEV。repo 找不到 TBLERPTRANSACTIONLOG／TBLERPTRANSACTIONXMLLOG DDL／metadata／CREATE-only，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 schema；未連 PostgreSQL／未做正式 API。記錄 Search XML 全載 XML 後記憶體比對、查詢無分頁、SQL 字串拼接與 LIKE wildcard 未 escape。詳 [SS403 規格](modules/SYS/外部系統整合交易紀錄_SS403.md)，下一項 SYS SS404「日誌總覽」。

2026-12-02 復刻進度：SYS SS402「錯誤記錄」已核對 inline Form／Designer、Standard／Customer Production `wsSYS.LoadErrorLog`／`DelErrorLog` 與 Core `clsSYSUserLog`；完成等值篩選、日期查詢、全選、刪除選取及 Delete All DEV。repo 未找到 `TBLSYSERRORLOG` DDL／metadata／CREATE-only，桌機無受保護 Oracle profile 未 live 查；未連 PostgreSQL／未猜 schema。記錄 ErrorCode／ErrorType 欄位只有 writer 片段、午夜 EndDate 可延伸整日、單列刪除無唯一鍵、Core 字串 SQL／無分頁。詳 [SS402 規格](modules/SYS/錯誤記錄_SS402.md)，下一項 SYS SS403「外部系統整合交易紀錄」。

2026-12-02 復刻進度：SYS SS309「序號規則設定」已完成 THEIL Form／Def、Standard／Customer Production `wsSYS`、Core、THEIL QCSerial BU 路徑核對與 Vue DEV；沿用 WP801 SerialRule Basis／Detail DDL／CREATE-only。`TBLSYSSERIALCONFIG` 及 `XX_TBLSPCBULIST_THEIL` 缺可信原生 DDL／metadata，桌機 Oracle profile 不存在，未 live 查、未猜 DDL；未連 PostgreSQL／未做正式 API/schema。詳 [SS309 規格](modules/SYS/序號規則設定_SS309.md)。SS310 已接續完成，下一項 SYS SS311「序號調整」。
2026-12-02 復刻進度：SYS SS311「序號調整」已核對 Standard Form／Def、Standard／Customer Production Service、Core，完成四類 SerialType 篩選、部分字串查詢、單筆 MaxSerialNo 編輯、多選逐筆刪除 DEV。沿用 WP112 的 `TBLSYSSERIALCREATEMAX` DDL／metadata，桌機沒有受保護 Oracle profile，未 live 查；未連 PostgreSQL／未做正式 API/schema。詳 [SS311 規格](modules/SYS/序號調整_SS311.md)，下一項 SYS SS401「事件記錄」。
2026-12-02 復刻進度：SYS SS401「事件記錄」已核對 inline Form／Designer、Standard／Customer Production `wsSYS.LoadEventLog`／`DelEventLog` 與 Core `clsSYSUserLog`；完成條件查詢、全選、刪除選取與 Delete All DEV。沿用 WP109 `TBLSYSEVENTLOG` metadata／CREATE-only，migration 0064 已有共享 provider，沒有新增表；本輪未連 MESTEST／PostgreSQL／未做正式 API。規格記錄無 PK 證據、秒級複合刪除可多刪、KeyValue 前綴查詢與 Delete All 等號不一致、Core 字串 SQL／無分頁。詳 [SS401 規格](modules/SYS/事件記錄_SS401.md)，下一項 SYS SS402「錯誤記錄」。
2026-12-02 復刻進度：SYS SS310「分批序號規則」已核對 Standard Form／Designer、Standard／Customer Production `wsSYS` Serial Rule Service 與 `clsSYSEng.InitSplitLotNo`／`InitNewSerialRuleSplitLot` runtime；完成 `function:SYS:SERIAL SPLITLOT` DEV 三種模式、SPLITLOTNO 明細、排序／刪除／Apply。沿用 SS309／WP801 Basis／Detail DDL，沒有 SS310 專屬表；桌機無受保護 Oracle profile 未 live 查，未連 PostgreSQL／未做正式 API/schema。詳 [SS310 規格](modules/SYS/分批序號規則_SS310.md)，下一項 SYS SS311「序號調整」。

2026-12-02 復刻進度：SYS SS203–SS206、SS301–SS306 已完成公司端 DEV／規格／家用端 handoff。最新 SS306 完成 `function:SYS:COMPONENT PROPERTY BASIS` 四狀態、CRUD／Copy／多選 Delete／Approve DEV；核對 Standard／Customer Production Form／Def／`wsSYS`／`clsSYSEng`／`clsBasis_UPD` 及 `clsLot.UpdComponentProperty` runtime。`TBLSYSCOMPONENTPROPERTY`、`TBLWIPCOMPONENTPROPERTY` 沿用 WP201 原生 DDL／CREATE-only；`TBLWIPCOMPONENTSTATE` 沿用 WP101。桌機受保護 Oracle profile 不存在，本輪未 live 查；未連 PostgreSQL／未做正式 API/schema。記錄 Grid ValueList key 誤指 MO、`ShowComponentProperty` TableType filter typo、Other Table 僅支援 ComponentState、`COMPONENT PROPERTY` 簽核及 dynamic identifier handoff。詳 [SS306 規格](modules/SYS/元件屬性設定_SS306.md)。下一項 SYS SS307「工單類別設定」。
2026-12-02 復刻進度：SYS SS203–SS206、SS301–SS307 已完成公司端 DEV／規格／家用端 handoff。最新 SS307 完成 `function:SYS:MOTYPE BASIS` 四狀態、MOTypeNo 搜尋、CRUD／Copy／多選 Delete／Approve DEV；核對 Standard／Customer Production Form／Def／`wsSYS`／`clsSYSEng`／`clsBasis_UPD` 及 Serial Rule `MTC` 取用 `MOTypeCode`。`TBLSYSMOTYPEBASIS` 沿用 2026-11-19 MESTEST 原生 DDL／WP201 CREATE-only；受保護 Oracle profile 不存在，本輪未 live 查；未連 PostgreSQL／未做正式 API/schema。記錄 Add Service 未驗 0–99、非 Unfrozen Edit／Approve 假 success、Issue callback 表名不一致及刪除引用風險。詳 [SS307 規格](modules/SYS/工單類別設定_SS307.md)。下一項 SYS SS308「Bin基本資料」。
2026-12-02 復刻進度：SYS SS203–SS206、SS301–SS308 已完成公司端 DEV／規格／家用端 handoff。最新 SS308 已完成 `function:SYS:BIN BASIS` BinNo 搜尋、BinOrder 排序、新增／複製／Apply／Confirm、多選逐筆刪除 DEV；核對 Form／Def、Standard／Customer Production Service／Core。沿用 repo MESTEST `TBLSYSBIN` source DDL／CREATE-only，但 source 是 dictionary 重建且 GET_DDL 曾遇 ORA-03135／ORA-12571；桌機 profile 不存在，未 live 查。記錄 19／20 個 dynamic Bin 欄位目標、9 類固定引用、逐表失敗非原子、Form 同樣顯示成功及 Service identifier 驗證缺口；未連 PostgreSQL／未做正式 API/schema。詳 [SS308 規格](modules/SYS/Bin基本資料_SS308.md)。SS309、SS310 已接續完成，下一項 SYS SS311「序號調整」。
2026-12-02 復刻進度：SYS SS203–SS206、SS301–SS307 已完成公司端 DEV／規格／家用端 handoff。最新 SS307 完成 `function:SYS:MOTYPE BASIS` 四狀態、MOTypeNo 搜尋、CRUD／Copy／多選 Delete／Approve DEV；核對 Standard／Customer Production Form／Def／`wsSYS`／`clsSYSEng`／`clsBasis_UPD` 及 Serial Rule `MTC` 取用 `MOTypeCode`。`TBLSYSMOTYPEBASIS` 沿用 2026-11-19 MESTEST 原生 DDL／WP201 CREATE-only；受保護 Oracle profile 不存在，本輪未 live 查；未連 PostgreSQL／未做正式 API/schema。記錄 Add Service 未驗 0–99、非 Unfrozen Edit／Approve 假 success、Issue callback 表名不一致及刪除引用風險。詳 [SS307 規格](modules/SYS/工單類別設定_SS307.md)。SS308 已接續完成，下一項 SYS SS309「序號規則設定」。

WinForms 的 MDI_Panel.funGenerateMainMenu 以 ModuleNo + Module 作為第一層翻譯鍵；TBLSYSMODULE 本身沒有 ModuleName 欄位。此目錄以正式繁中資源檔對應 ModuleNoModule，並依 TBLSYSMODULE.ModuleOrder 排序。

## 來源筆數

| 類型 | 筆數 |
| --- | ---: |
| 第一層 Module | 20 |
| MenuItem | 601（MenuType=1 分類 82，MenuType=0 功能項 519） |
| Function | 553 |
| MenuType=0 與 FunctionNo 完整關聯 | 518 / 519 |

## Vue 復刻追蹤

最新補記（2026-12-02）：RT703「產品良率查詢（ONLINE YIELD）」已核對 inline `frmRPT_On_Yield`、`wsReportEngine.Query`、`clsOnlineFunction.funRPTYield` 及 `YieldContainDefect` 系統參數；完成 `/YMES/RPT/OnlineYield` DEV Good／Scrap／Defect 良率矩陣、0／1 合成設定切換、選取百分比格後按日趨勢圖。固定 Status=1、GoodQty 非 NULL，summary 依 Good−Defect 或 Good 作分子、Good＋Scrap 作分母；日明細按 EndTime。直接表沿用 WP101／QC409／PRD Product／Operation／System DDL refs；`ON_YIELD` 實際 Report Basis／VisibleField 設定不在 repo，桌機無受保護 Oracle profile 未 live 查 MESTEST，未連 PostgreSQL／做正式 API/schema。RT402 `PRODUCT YIELD` 是不同 Function。詳 [RT703 規格](docs/modules/RPT/產品良率查詢_ONLINE_YIELD_RT703.md)。

最新補記（2026-12-02）：RT702「產品生產週期查詢」已核對 inline `frmRPT_On_CycleTime`、`wsReportEngine.Query`、`clsOnlineFunction.funRPTCycleTime`；完成 `/YMES/RPT/OnlineCycleTime` DEV PS／RO-Item／其他報工條件、Start／EndTime 日期模式與產品×OP 累計週期小時矩陣。以 Status=1、Σ(EndTime−StartTime) 換算小時並顯示二位小數，不是平均週期。直接表沿用 WP101／QC409／PRD Product／Operation refs；`ON_CYCLETIME` 報表設定列不在 repo，桌機無受保護 Oracle profile 未 live 查，未連 PostgreSQL／做正式 API/schema。詳 [RT702 規格](docs/modules/RPT/產品生產週期查詢_RT702.md)。

最新補記（2026-12-02）：RT701「產品產能查詢」已核對 inline `frmRPT_On_Production`、`wsReportEngine.Query`、`udOnlineReport.clsOnlineFunction.funRPTProduction` 及 `clsRPTBasis` VisibleField／Report Principle 呼叫；完成 `/YMES/RPT/OnlineProduction` DEV PS 必填、各來源條件與產品×作業站產能矩陣。直接表沿用 WP101／WP201／PRD Product／Operation refs；`ON_PRODUCTION` 的實際 Report Basis／VisibleField 設定不在 repo，桌機無 Oracle profile 未 live 查 MESTEST，未連 PostgreSQL／做正式 API/schema。詳 [RT701 規格](docs/modules/RPT/產品產能查詢_RT701.md)。

最新補記（2026-12-02）：RT409「品管產量週報查詢」已核對 inline `frmQCWeeklyOutput`／Designer、`wsRPT.LoadQCWeeklyOutput`、`clsReport.LoadQCWeeklyOutput`；完成 `/YMES/RPT/QcWeeklyOutput` DEV 月份／IPQC OP 查詢、週統計矩陣、客戶產品彙總、不良原因累積百分比與 CSV 匯出。直接表沿用 WP101／WP201／WP207／WP603／QC409／QC218／PRD Product／Operation DDL refs；桌機沒有受保護 Oracle profile，未 live 查 MESTEST。跨月週界、月末未滿週、重複 Checkout 及 ReasonName fallback 疑點見 [RT409 規格](docs/modules/RPT/品管產量週報查詢_RT409.md)；公司端未連 PostgreSQL／做正式 API/schema。

最新補記（2026-11-30）：WP303 Production UI 已接登入保護的設備耗品現況清單、設備與耗品定義唯讀 GET；API page headers 支援清單／lookup 翻頁，DEV CRUD／Reset 保留。Production 新增、修改、刪除及 Reset 均停用，不讀假資料、不呼叫 writer；正式清單與設備 lookup 目前為空，正向查詢待資料同步與登入時機。詳 [WP303 規格](docs/modules/WIP/設備耗品現況.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-30）：家用端核 RT310 正式 `YMES.tblinvpackmergelog`、migration 0137 的 SELECT-only ACL，唯讀 API 已正式 API-only 部署並通過隔離 13 項及正式 app-browser Demo sentinel／readiness 驗收。公司端 Production UI 已接入唯讀查詢、16 欄、loading／空結果／錯誤狀態；Production app-browser 往返驗收仍待操作時機。API 不分頁，單次上限 500 列，Action／PackType label 仍待正式 ValueList 核實，UI 目前顯示原始代碼。詳 [RT310 規格](docs/modules/RPT/包裝拆並箱歷程查詢_RT310.md)、[家用待辦](../todolist_homepc.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-30）：RT801 Production UI 已接登入保護的報工歷程與批／元件異動唯讀 API，使用 API page headers 翻頁；瀏覽器往返驗收待後續有登入操作時機。API 無個別 FunctionKey claim，Production UI 不提供寫入操作。詳 [RT801 規格](docs/modules/RPT/生產批作業站製程特性值調整記錄_RT801.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-30）：WP913 Production 頁已接登入保護的批／元件唯讀 GET 與 page-header 分頁；正式頁不呼叫 definitions 或 writer endpoints，DEV CRUD 保留。公司端已核定義 lookup 的 `IssueState=2`、`TableType=0`、無排序與本機子字串搜尋語意；正式定義表仍空且同步來源待補，Production lookup／writer 不臆造或使用 fixture。瀏覽器往返驗收待後續登入操作。詳 [WP913 規格](docs/modules/WIP/生產批屬性調整.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-30）：RT413 Production 頁已接登入保護的設備 MTTR 月報唯讀 GET，支援主設備／Chamber、月份及設備條件、月度指標表與趨勢圖；DEV 預覽保留且 Production 不回退假資料。有效月份目前因正式復刻 DB 缺唯一 EQP Break Down／BreakDown 故障狀態設定而回 503；待狀態資料到位及登入操作時機再驗收瀏覽器。詳 [RT413 規格](docs/modules/RPT/設備MTTR統計表_以月份匯總_RT413.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-30）：WP306 Production 頁已接登入保護的點檢 Header／Detail 唯讀 GET、設備／日期條件、100 筆分頁與 D01–D10 明細；DEV mock 保留，正式頁不使用 localStorage／假資料 fallback。WP305 writer 尚未就緒，正式 Edit 停用；正式資料目前為空，browser 往返待登入操作與資料同步。詳 [WP306 規格](docs/modules/WIP/設備點檢歷程.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-30）：WP305 Production UI 已接登入保護 equipment-type／equipment lookup、Wait／Re QC 候選與 QC List 四支唯讀 GET；設備查找依 API page headers 翻頁。DEV 假資料點檢操作保留；Production Confirm／POST disabled，不使用正式假資料。Check-in／NG 設備下機與多人簽退仍待可信原生 transaction source；正式正向查詢待資料同步及登入操作時機。詳 [WP305 規格](docs/modules/WIP/設備線上點檢.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-30）：WP307 Production UI 已接 Base Area／SMD layout 與 State／History 登入保護唯讀 GET、篩選 lookup 和 `X-Page`／`X-Has-More` 分頁；DEV preview 保留。SMD layout API 未回 AddFlow 幾何資料，正式頁明示以 relation table 簡化；Login／Logout 停用，API 尚無 Function ACL／enterprise claim。History UI 對結束時間加一秒，對齊 WinForms Core 的含界條件與 API 的不含界條件。正式正向查詢待資料同步與 browser 操作。詳 [WP307 規格](docs/modules/WIP/設備狀態監控_區域.md)與[公司待辦](../todolist_officepc.md)。

最新補記（2026-11-29）：RT310「包裝拆並箱歷程查詢」已核對 inline `frmRPT_MOPackingCombineDismantle`、`wsRPT.LoadMOPackingCombineDismantle`、`clsReport.LoadMOPackingCombineDismantle`；完成 `/YMES/RPT/MoPackingCombineDismantleReport` DEV 假資料 From／To PackNo 前綴、MONo、Action、可選含界日期查詢與 16 欄 Grid。`TBLINVPACKMERGELOG` DDL／metadata 沿用 WP601 references，無 PK／index；舊 Core 可無條件全表查詢且無分頁／row cap。未連資料庫、未新查 Oracle、未做正式 API/schema／build／test／browser。記錄日期「一個月前」註解與實際七天程式碼不符，Action／PackType ValueList 只局部核實。

最新補記（2026-11-28）：RT801「生產批作業站製程特性值調整記錄」已核對 `frmCont_Attrib_AdjustLogQuery`／Designer、`wsWIP.LoadLotLog_ReportJoinLotBasis`／`LoadCont_Attrib_AdjustLog`、`clsWIP` Core；完成 `/YMES/RPT/ContAttribAdjustLogQuery` DEV 假 LotNo 查詢、Status=1 報工歷程、StartTime 排序、選列 Detail 與 Lot／Component 特性分頁。異動歷程 DDL／metadata 沿用 WP912 的 MESTEST references；未連資料庫、未新查 Oracle、未猜 CREATE、未做 API/schema／build／test／browser。記錄 Core 無 LogGroupSerial 時會全表讀取、SQL 字串串接、明細 Service finally 遮蔽錯誤及 Oracle 空字串語意。

優先順序更新（2026-11-27）：OE「工單管理」的 13 個公司端 Vue DEV 畫面、來源覆核與規格已完成；正式 API／schema 依原 handoff 由家用端處理。使用者最新指示：WIP「在製品管理」優先於其他尚未開始的模組。WP803 正式 API UI 接線、WIPINV_CS DEV／規格 handoff 已完成，WP804 已完成；清冊與 Vue route 差異覆核範圍內，WPI05 是唯一待來源的 WIP 選單功能，取得其 Form／Service／Core 後先接續。RT501、RT410 正式 UI 已接 API／lookup，Runtime 驗收待資料與操作時機；RT416／RT417／RT502／RT503／RT504 已完成，RT608 亦已完成。WPI05 缺來源期間，按清冊繼續其他可取得來源功能，遇到可做的 WIP 項目先插隊。RT416 OEE summary Oracle DDL 待桌機受保護 profile 可用後唯讀交付；公司端不連 PostgreSQL、不做正式 API/schema。OE 跨畫面總覽見 `docs/modules/OE/工單管理模組總覽.md`。

最新補記（2026-11-27）：RT601「生產批使用物料查詢」已核對 inline `frmCont_Material_byLot`／`wsWIP.LoadCont_Material_JoinLog`／`clsLot.LoadCont_Material_JoinLog`，完成 `/YMES/RPT/ContMaterialByLot` DEV Lot No 查詢與 16 欄 Grid。記錄空 LotNo 會觸發 Core 未限制資料分支、MaterialLot join 鍵缺 LotSerial；WP201／WP112／MTL／PRD／OP DDL refs 沿用。未連 PostgreSQL、未新查 Oracle／新增 DDL、未做 API/schema、未 build／test／browser。詳 [RT601 規格與家用端 handoff](modules/RPT/生產批使用物料查詢_RT601.md)。

最新補記（2026-11-27）：RT602「物料用於生產批查詢」已核對 inline `frmCont_Material_byMaterial`／`wsWIP.LoadCont_Material_JoinLog`／`clsLot.LoadCont_Material_JoinLog`；完成 `/YMES/RPT/MaterialUsageByMaterial` DEV Material／Product radio、lookup、獨立 DeductTime 範圍與 11 欄 Grid。ProductNo 舊參數映射及 `%` 提示／Core 等號不一致已記錄，DEV 依 UI 意圖處理。WP201／WP112／MTL／PRD／OP DDL refs 沿用；未連 PostgreSQL、未新查 Oracle／新增 DDL、未做 API/schema、未 build／test／browser。詳 [RT602 規格與家用端 handoff](modules/RPT/物料用於生產批查詢_RT602.md)。

最新補記（2026-11-27）：RT605「工單耗用資源檢視」核對 `frmResourceQuery_byMO`／`wsWIP.LoadSumOfResource_Valid_ByMO`／`clsLot.SHR_CalculateResource_Valid_MO`；完成 `/YMES/RPT/MoResourceQuery` DEV Customer／Product／RO／MO 條件及 9 欄分組 Grid。記錄 Core 分併批遞迴、summary 合併與物料 InputQty 預設 0。WP101／OE／WP201／WP112／WP403／Customer／Product／MTL DDL refs 沿用；Split／Merge 主表及三張 WIP summary DDL 缺少，未新查 Oracle／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT605 規格與家用端 handoff](modules/RPT/工單耗用資源檢視_RT605.md)。

最新補記（2026-11-27）：RT606「生產批資源檢視」核對 `frmResourceQuery`／`LoadSumOfResource_Valid` 與 `_ByOP` Service／`SHR_CalculateResource_Valid` 與 `_OP` Core；完成 `/YMES/RPT/LotResourceQuery` DEV Lot／Lot＋OP、Resource／Material 雙表及資源合計。WP101／WP201／WP112／WP403／OPBasis DDL refs 沿用；Split／Merge 主表與 `TBLWIPSUM_MATERIALSTATE` DDL 缺少，未新查 Oracle／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT606 規格與家用端 handoff](modules/RPT/生產批資源檢視_RT606.md)。

最新補記（2026-11-27）：RT416 核對 `frmEQPOEESummary`／Designer、`wsRPT.LoadEQPOEESummary`、`clsReport.LoadEQPOEESummary` 及 MESAutoRun 日彙總產生邏輯；完成 `/YMES/RPT/EqpOeeSummary` DEV 日期及設備多選篩選、13 欄表格。`TBLRPTEQPOEESUMMARY`／`TBLRPTEQPOEELot` DDL 未在 repo，桌機無受保護 Oracle profile，未查 Oracle／猜 DDL；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT416 規格及 handoff](modules/RPT/整體設備效率OEE_RT416.md)。

最新補記（2026-11-27）：RT417 核對 `frmRPTLotReleaseLog`／`wsRPT.LoadReleaseLog_Report`／`clsReport.LoadReleaseLog_Report` 及 component／BIN、split／merge 明細路徑；完成 `/YMES/RPT/LotReleaseLog` DEV 假資料查詢與 Lot 明細示意。`TBLWIPRELEASELOG` 等表 DDL refs 不在 repo，桌機受保護 Oracle profile 不存在，未查 Oracle／猜 DDL；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT417 規格及 handoff](modules/RPT/生產批下線後歷程總表_RT417.md)。

最新補記（2026-11-27）：RT608 核對 `frmRPTLotResource_Share`／`wsRPT.LoadCont_Resource_Share`／`clsReport.LoadCont_Resource_Share`；完成 `/YMES/RPT/LotResourceShare` DEV 假資料查詢。`TBLWIPCONT_RESOURCE_SHARE` DDL refs 不在 repo、桌機受保護 Oracle profile 不存在，未查 Oracle／猜 DDL；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT608 規格及 handoff](modules/RPT/生產批資源檢視分攤_RT608.md)。

最新補記（2026-11-27）：RT502 核對 CSiMES／THEIL／DEV_SILVA 一致的 `frmLotState_Hold`、`wsWIP.LoadLotBasisJoinState`、`clsLot.LoadLotBasisJoinState`；完成 `/YMES/RPT/HoldLot` DEV 假資料。固定 `Status=3`、`ReportMode=True`，不限定 LotState。`TBLOPBASIS` source DDL 未找到且桌機無受保護 Oracle profile，未查 Oracle／猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT502 規格及 handoff](modules/RPT/異常生產批查詢_RT502.md)。

最新補記（2026-11-27）：RT503 核對 CSiMES／THEIL／DEV_SILVA 一致的 `frmLotState_Wait`、共用 `wsWIP.LoadLotBasisJoinState` Service／Core；完成 `/YMES/RPT/WaitLot` DEV 假資料。固定 `Status=2`（Wait）、`ReportMode=True`，不限定 LotState；Lot lookup 按鈕隱藏。`TBLOPBASIS` source DDL 未找到且桌機無受保護 Oracle profile，未查 Oracle／猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT503 規格及 handoff](modules/RPT/等待生產批查詢_RT503.md)。

最新補記（2026-11-27）：RT504 核對 CSiMES／THEIL／DEV_SILVA 一致的 `frmRT_RuleLogQuery`、`wsWIP.LoadWIPRuleCheckLog`／`clsLot.LoadWIPRuleCheckLog` 與 Rule No lookup Service／Core；完成 `/YMES/RPT/RuleLogQuery` DEV 查詢。五種條件為 Lot／Component／Rule／Rule Action／可選 Event Time 範圍，至少一項條件才查。`TBLWIPRULECHECKLOG` source DDL 未找到且桌機無受保護 Oracle profile，未查 Oracle／猜 CREATE；`TBLPRDOPRULE` DDL reference 可用。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT504 規格及 handoff](modules/RPT/生產批執行法則查詢_RT504.md)。

最新補記（2026-11-27）：WIPINV_CS 依 THEIL `frmWP_INV_THEIL_BU1`／Designer／`WEBAPI.vb` 完成 Vue DEV 搜尋、Normal／Lite-On 數量轉換、GOOD／BAD 明細示意及逐筆 Inbound／部分失敗互動；未找到 server endpoint 實作或直接 Oracle 表名，不猜 SQL／DDL、不連 Oracle 或 YMES PostgreSQL、不做正式 API/schema、不 build／test／browser。詳 [WIPINV_CS 規格與家用端 handoff](modules/WIP/WIPINV_CS入庫作業.md)。

最新補記（2026-11-26）：RPT RT204「產出看板時段主檔」已核對主／定義 Form／Designer、RPT TimeStep CRUD／Approve Service 與 clsReport Core；完成 `/YMES/RPT/TimeStepBasis` DEV 四狀態主檔及 Add／Edit／Copy、Apply／Confirm、Approve、刪除／停用模擬。記錄 Core 部分重疊條件可能漏檢、Approve 不重驗；Repo 無可信 tblRPTTimeStepBasis DDL，桌機受保護 Oracle profile 不存在，未查 Oracle／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT204 規格與家用端 API/schema handoff](modules/RPT/產出看板時段主檔_RT204.md)。下一項依清冊為 RT603。

最新補記（2026-11-26）：RPT RT203「作業站現況看板_產品」已核對 `frmBillBoard_OPState_ProductNo`／Designer、共用 SetupType 3、RPT ProductNo Service／Core 與 WIP Lot Detail；完成 `/YMES/RPT/OpStateProductNoBoard` DEV ProductNo 系列堆疊 Queue／Run／Hold／Wait、共用數量軸、設定／刷新、放大、右鍵 Lot Detail 與 Copy toast 模擬。LotState／LotBasis／ProductBasis 的 MESTEST DDL refs 可用；看板 config／content DDL 未找到，桌機受保護 Oracle attachment 不存在，未查 Oracle／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT203 規格與家用端 API/schema handoff](modules/RPT/作業站現況看板_產品_RT203.md)。下一項依清冊為 RT603。

截至 2026-11-26 的公司端完成功能清單仍保留作歷史基準；補記：清冊另有 `PM_ACCPLAN` 同用 FunctionKey `PM403`，但 Form 是 SOP 的 Plan Data 子視窗，已於 2026-12-03 完成獨立規格及 DEV 假互動（詳 [PM_ACCPLAN 規格](modules/PM/PM_ACC保養計畫資料_PM_ACCPLAN.md)）。它與 `EQPTYPE BREAKDOWN MAP` 的 PM403 設備故障原因映射是不同 Form／功能。此進度不改寫 Oracle 原始選單清冊。

最新補記（2026-11-26）：RPT RT202「作業站現況看板_產品類別」已核對 `frmBillBoard_OPState_PRDType`／Designer、共用 SetupType 2、RPT `LoadBillBoardOPStateConfig`／`LoadBillBoard_OPState_PRDType` Service／`clsReport` Core 與 WIP Lot Detail；完成 `/YMES/RPT/OpStateProductTypeBoard` DEV 多 ProductType 系列堆疊 Queue／Run／Hold／Wait、全看板共用數量軸、設定／刷新、放大、ProductNo 鑽取及 Lot Detail。LotState／LotBasis／ProductBasis MESTEST DDL refs 可用；看板 config／content DDL 未找到，桌機受保護 Oracle attachment 不存在，未查 Oracle／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT202 規格與家用端 API/schema handoff](modules/RPT/作業站現況看板_產品類別_RT202.md)。下一項依清冊為 RT603。

最新補記（2026-11-26）：RPT RT201「作業站現況看板」已核對 `frmBillBoard_OPState`／Designer、共用 SetupType 1／Child Form、RPT config／狀態／產品類別與產品編號 Service／`clsReport` Core，以及 WIP `LoadLotBasisJoinState`／`clsLot`；完成 `/YMES/RPT/OpStateBoard` DEV Queue／Run／Hold／Wait 柱／圓餅、產品類別／編號鑽取、設定／刷新、雙擊放大及右鍵 Lot Detail。Lot／OP／Product／Process／Customer 的 MESTEST DDL references 可用；看板 config／content DDL 未找到，桌機受保護 Oracle attachment 不存在，未查 Oracle／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT201 規格與 API/schema handoff](modules/RPT/作業站現況看板_RT201.md)。RT202、RT203 已完成，下一項依清冊為 RT603。

最新補記（2026-11-26）：PM507「故障維修登錄查詢」核對 inline `frmBreakDown_RepairQuery`、`wsPM.LoadBreakDown_RepairQuery`、`clsPMMaintanceLog.LoadBreakDown_RepairQuery`、設備／ChamberManage lookup；完成 `/YMES/PM/BreakdownRepairQuery` DEV 設備多選、三組日期時間、狀態條件與 13 欄唯讀 Grid。Core UNION 未結案狀態表與 RepairLog／BreakDownLog 結案列，未選狀態代表全部；舊 Form 的 RepairStart To 誤傳 RepairEnd To 已交接。桌機 Oracle profile／可信 DDL metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM507 規格](modules/PM/故障維修登錄查詢_PM507.md)。下一項依功能目錄盤點尚未復刻的 FunctionKey。

最新補記（2026-11-26）：RPT RTB01「Wafer電性數據運行圖」已核對 inline Query／View、RPT／SYS Service、`clsRPT_Industry_Base`／`clsSYSMesParameter_Industry_Base`；完成 `/YMES/RPT/WaferEDCRunningChart` DEV PS／Recipe 多選、設備／Component／Lot／日期條件、CheckFlag 多筆選取及量測序列圖。Core 讀 EDC `TBLWIPRAWDATA_<type>` 的動態 Recipe BLOB，並以 LogGroupSerial join MES `tblWIPLotLog_Report`；View 會在無符合快照時寫 `tblRPTEDCQCCalData`，DEV 不寫 DB。Repo 無 RawData 與統計表 DDL，桌機 Oracle profile 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。記錄動態 SQL 拼接、EDC dialect 判斷疑點與 BLOB metadata index 風險。詳 [RTB01 規格](modules/RPT/Wafer電性數據運行圖_RTB01.md)。RTB03 已完成。

前項補記（2026-11-26）：RPT RT205「作業站時段產出看板」核對主 Form／Designer、Setup、History Query、RPT Service／`clsReport` Core 與 `clsLot` 寫入路徑；完成 `/YMES/RPT/OpOutputSummary` DEV 自動更新、OP 多選與尺寸設定、日期歷史查詢及標準良率標紅。Core 從 `tblWIPLotLog_Report` 依 `tblRPTTimeStepBasis` 彙總 Good／Fail／Defect，`tbl_NBWIPOPOutputSummary` 是另一條寫入路徑、不是 RT205 查詢來源。規格記錄 `YieldContainDefect`、跨午夜歸屬日、閉區間重疊與設定查詢 join 疑點。repo 有 2026-11-19 擷取的 LotLog MESTEST DDL；時段／設定 DDL 未找到，桌機 Oracle profile metadata 未驗證。未猜 CREATE、未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。詳 [RT205 規格與 API/schema handoff](modules/RPT/作業站時段產出看板_RT205.md)。RT206 已完成。
最新補記（2026-11-26）：RPT RT207「作業站時段產出_趨勢圖」核對 TrendChart Form／Designer、共用 SetupType 5、`LoadBillBoardOPStateConfig`／`UpdBillBoardOPStateConfig`／`LoadBillBoardOPOutputSummary`／`LoadBillBoardOPOutputLotDetail` Service／Core；完成 `/YMES/RPT/OpOutputTrendChart` DEV 假資料群組數量柱、Yield 折線、共用數量軸、定時刷新、設定、雙擊放大與右鍵假 Lot Detail。未開始時段的 Legacy 空資料點由 Form 轉為零值。LotLog MESTEST DDL reference 可用，time-step／設定 DDL 未找到；未查 Oracle／猜 CREATE、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RT207 規格與 API/schema handoff](modules/RPT/作業站時段產出趨勢圖_RT207.md)。RT201、RT202 已完成，下一項 RT603。

最新補記（2026-11-26）：RPT RT206「作業站時段產出_良率儀表板」核對 `frmBillBoard_OPOutputSummary_Gauge`／Designer、共用 RT_BillBoard Setup、RPT `LoadBillBoardOPStateConfig(SetupType=4)`／共用摘要 Service／Core；完成 `/YMES/RPT/OpOutputYieldGauge` DEV Gauge 指針／數位值、OP／時段排序、設定與自動刷新。僅建立已開始的時間段 × OP 卡片，附 Good／Scrap／Defect／累計 Good；Yield 色帶固定 0–60／60–80／80–100，StdYield 已讀但自訂門檻程式註解。設置用 `tblRPTBillBoardOPStateConfig`／Content，DDL 未找到；LotLog 的 MESTEST DDL 已有 2026-11-19 reference，time-step／設定 DDL 與桌機受保護 Oracle profile metadata 未驗證。未猜 CREATE、未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。詳 [RT206 規格與 API/schema handoff](modules/RPT/作業站時段產出良率儀表板_RT206.md)。RT207 已完成。

最新補記（2026-11-26）：RPT RTB03「Wafer Map電性測試圖表」已核對 inline Query／View、`COM_WaferMAPTestChartLib`、RPT／SYS Service 與 `clsRPT_Industry_Base`／Recipe Core；完成 `/YMES/RPT/WaferMAPTestChart` DEV PS／TestRecipeType 多選、設備／Component／Lot／日期條件、CheckFlag 多選、逐片多 Recipe 圓形 Map、Max／Min／Mean／Sigma 與 SVG 匯出。Core 讀 EDC `TBLWIPRAWRECORD_<type>` 動態 RecipeNo 欄並 join MES LotLog／OP；原碼 `A.And`／`B.And`、tuning 套錯 SQL 字串及分庫 join 待核。RawRecord DDL／Oracle metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。詳 [RTB03 規格](modules/RPT/WaferMap電性測試圖表_RTB03.md)。RT205 已接續完成。

最新補記（2026-11-26）：RPT RTB02「Wafer電性數據常態分析圖」已核對 inline Query／analysis View、RPT／SYS Service、`clsRPT_Industry_Base`／`clsSYSMesParameter_Industry_Base`；完成 `/YMES/RPT/WaferEDCNormalityChart` DEV PS／Recipe 多選、Equipment／Component／Lot／日期條件、EDC 結果列、選列分析、直方圖、Frequency groups、排除量測點重算及統計欄位互動。Core 從 EDC `TBLWIPRAWDATA_<type>` 依動態 Recipe BLOB 欄位取資料，再 join MES `tblWIPLotLog_Report`／`tblOPBasis`；舊分析視窗會寫 `tblRPTEDCQCCalData`／`tblRPTNormalityChartData`，DEV 不寫 DB。Repo references 沒有 EDC RawData 與兩張統計表 DDL，桌機 Oracle profile 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。記錄 Core 動態 SQL 拼接與 `fuReverse_CoordinateOn` 疑似 row index 錯誤。詳 [RTB02 規格](modules/RPT/Wafer電性數據常態分析圖_RTB02.md)。RTB01 已完成。

最新補記（2026-11-26）：RPT RTS01「電性測試資料查詢」已核對 Industry_Base inline Form、`wsRPT.LoadTestRecipeType`／`LoadSummaryTable`／`GetPSNoByOPNo`、`clsRPT_Industry_Base`；完成 `/YMES/RPT/ElectricalTestData` DEV PS／Recipe 多選、可選 Lot／Component／日期、Now／History、兩種分組與動態測試欄階層查詢。Core 依核准 `TBLSYSTESTRECIPEBASIS` 的 SummaryTableName／ConversionField 讀 `TBLWIPTESTSUM_<type>` 與 History 對應表；標記 ToDate 上界僅在 FromDate 有值時套用及 SQL 字串拼接風險。既有 Recipe／OP DDL references 可供家用端核對；動態 summary 表可信 DDL／metadata 缺失，桌機未設受保護 Oracle profile，未猜 CREATE。未連 PostgreSQL、未 build／test／browser。詳 [RTS01 規格](modules/RPT/電性測試資料查詢_RTS01.md)。RTB02 已完成。

最新補記（2026-11-26）：PM506「設備保養效率查詢」核對 inline `frmPMPerformance`、`wsPM.LoadPMPerformance`／`LoadSingleTableDistinceData`、`clsPMPlanLog.LoadPMPerformance`；完成 `/YMES/PM/Performance` DEV 四組多選雙清單、Estimated PM／WO Finished 日期端點、All／PM／Required 類型及 12 欄效率 Grid。Core 合併完成 PM Log current／history detail 與 Required history，Act Done 為下線至完工小時數；舊 WO Finished end-date 判斷誤讀 `EstPMDateEnd` 已交接。桌機 Oracle profile／可信 DDL metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM506 規格](modules/PM/設備保養效率查詢_PM506.md)。PM507 已完成。

最新補記（2026-11-26）：PM505「故障原因統計」已核對 `frmBreakDownQuery`／Designer、`wsPM.LoadSumOfEQPBreakDown`、`wsEQP.LoadEquipmentType`／`LoadEquipmentBasis`、`clsPMMaintanceLog`；完成 `/YMES/PM/BreakdownQuery` Vue DEV 設備類型／設備雙清單、故障／修復時間篩選、原因次數 Grid、五種圖表與列印。Core 四表內連後依 BreakDownNo／Cause 計數；Repair Time 實際篩 `RepairEndTime`。桌機受保護 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM505 規格](modules/PM/故障原因統計_PM505.md)。PM506、PM507 已完成。

最新補記（2026-11-26）：PM504「保養工單歷史資料查詢」已核對 `frmPMWoHistory`／Designer、`wsPM.LoadPMWoBasis_His`／`LoadPMWoDetail_His`、`wsEQP.LoadEquipmentBasis`、`clsPMBasis`；完成 `/YMES/PM/WorkOrderHistory` Vue DEV 設備雙清單、Estimated PM／Finished Date、All／PM／REQ 類型、主 Grid 選取與明細 Grid。主查詢的設備／日期條件透過明細 `WONo` 子查詢套用，點選主工單再呼叫明細 Service；桌機受保護 Oracle profile 與可信歷史表 DDL／metadata 缺失，未猜 CREATE。未連 PostgreSQL、未 build／test／browser。詳 [PM504 規格](modules/PM/保養工單歷史資料查詢_PM504.md)。PM505–PM507 已完成。

最新補記（2026-11-26）：PM503「保養計劃歷史資料查詢」已核對 `frmEQPMaintenancePlanHistory`／Designer、`wsPM.LoadMaintenancePlanLog` 與四組 distinct lookup、`clsPMPlanLog`；完成 `/YMES/PM/MaintenancePlanHistory` Vue DEV 四組雙清單、日期範圍、五種執行狀態及 19 欄唯讀歷史 Grid。Core 查 `tblPMEQPMaintenancePlanLog` 並內連 Frequency／SOP 主檔，UI 依 CreateDate 升冪；舊 SQL 將條件字串拼接。桌機受保護 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM503 規格](modules/PM/保養計劃歷史資料查詢_PM503.md)。PM504–PM507 已完成。

最新補記（2026-11-26）：PM401「故障原因基本資料」已完成 `frmBreakDownBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveBreakDownBasis`、`clsPMBasis` 與 `clsBasis_UPD` 核對及 Vue DEV 四狀態 CRUD／Copy／核准／停用。PM403 設備與故障原因對應、PM404 設備故障登錄會載入此故障原因主檔。舊硬刪不帶 DataStamp，簽核結束 SQL 亦不更新版本／稽核；規格 handoff 要求核 references 並以參數化、原子 API 補足。桌機受保護 Oracle profile 不存在，repo 無可信 `TBLPMBreakDownBasis` DDL／metadata，未猜 CREATE SQL；未連 PostgreSQL、未 build／test／browser。詳 [PM401 規格](modules/PM/故障原因基本資料_PM401.md)。接續 PM402「維修項目基本資料」。

最新補記（2026-11-26）：PM402「維修項目基本資料」已完成 `frmRepairBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveRepairBasis`、`clsPMBasis` 與 `clsBasis_UPD` 核對及 Vue DEV 四狀態 CRUD／Copy／核准／停用。客製 PM405 設備修復登錄呼叫預設載入，只列 IssueState=2 的 RepairNo／RepairName。舊硬刪不帶 DataStamp，簽核結束 SQL 不更新版本／稽核；家用端需先核 PM405 引用及資料庫 FK。桌機受保護 Oracle profile 不存在，repo 無可信 `TBLPMRepairBasis` DDL／metadata，未猜 CREATE SQL；未連 PostgreSQL、未 build／test／browser。詳 [PM402 規格](modules/PM/維修項目基本資料_PM402.md)。當時接續 PM403；PM403–PM405 現均已完成，接續 PM501「設備保養計畫查詢」。

最新補記（2026-11-26）：PM403「設備與故障原因對應」已完成 `frmEQPTypeBreakDownMap`／Def、`wsPM.Load/Add/Edit/DelEQPTypeBreakDownMap`、`clsPMBasis`／`clsBasis_UPD` 核對及 Vue DEV 主從 CRUD／Copy。故障原因 lookup 的 Service 預設 IssueState=2；PM404 會按 EquipmentType 讀映射。Edit 有 DataStamp 版本檢查，舊 Delete 未傳版本且 Service 允許單欄條件擴大刪除。`PM_ACCPLAN` 同用 FunctionKey PM403，本 Vue 路由使用功能名稱區別。桌機 Oracle attachment 不存在，repo 無可信映射表 DDL／metadata，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM403 規格](modules/PM/設備與故障原因對應_PM403.md)。PM404、PM405 已完成；接續 PM501「設備保養計畫查詢」。

最新補記（2026-11-26）：PM404「設備故障登錄」已完成 THEIL 客製 Form／Def、Add／Edit／Confirm Service、客製 Core 與標準查詢／刪除／明細流程核對及 Vue DEV 畫面。清單只顯示 State=0；新增設備查重會掃全部 State；確認可更新 EMS／Chamber、改為 State=1 並寄工程群組郵件。舊 Edit DataStamp 未到 Core、父子寫入及確認非原子。桌機 Oracle profile 與可信父／子表 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM404 規格](modules/PM/設備故障登錄_PM404.md)。接續 PM405「設備修復登錄」。

最新補記（2026-11-26）：PM405「設備修復登錄」已完成 THEIL Form／Def、客製 `UpdEQPRepairRegister`、標準待修查詢／歷史 Service／Core 核對及 Vue DEV 畫面。待修清單只讀 State=1，維修項目取 PM402 IssueState=2；完成後依序寫故障／修復歷史、更新 EMS、刪除待修單及寄工程群組郵件，沒有整體交易。`RepairState=default(int)` 與 -999 註解不一致，未傳狀態時實際走 Idle。桌機 Oracle profile 與四張歷史表可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM405 規格](modules/PM/設備修復登錄_PM405.md)。

最新補記（2026-11-26）：PM501「設備保養計畫查詢」已完成 inline Form／Designer、`wsPM.LoadMaintenancePlan`／`LoadSingleTableDistinctData`、`clsPMBasis.LoadMaintenancePlan` 核對及 Vue DEV 三組篩選、日期範圍、排序、PM502 日／週／月日曆。Core 內連 `tblPMEQPMaintenancePlan`、`tblPMFrequencyBasis`、`tblPMSOPBasis`，舊查詢以字串拼接條件；正式 API 應參數化並分頁。桌機受保護 Oracle profile 與可信表 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM501 規格](modules/PM/設備保養計畫查詢_PM501.md)。

最新補記（2026-11-26）：PM502「保養日曆設定」已完成 Form／Designer 與唯讀 Appointment Dialog、`wsPM.LoadMaintenancePlan`／`LoadEQPPMPlanByEQPType`、`clsPMBasis` 核對及 Vue DEV 篩選、日／週／月行事曆、雙月導覽和列印預覽；PM501 會傳原始計畫結果進共用日曆。事件由預估保養日期產生 all-day appointment，無新增／修改計畫的 Service；舊 Core 查詢字串拼接條件。桌機受保護 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未 build／test／browser。詳 [PM502 規格](modules/PM/保養日曆設定_PM502.md)。PM503–PM507 已完成。

## 第一層與功能目錄

第一層排序以 ModuleOrder 為準。每個功能列附來源 FunctionNo、FunctionName、所屬分類、FormName、ExecutionFile、FunctionKey、ExecutionMode；分類和功能名稱均直接來自 MESTEST。

### ENT — 客戶資料（順序 1）

分類：客戶資料設定 [CUSTOMER CONFIG]、外包商資料設定 [SUBCONTRACTOR CONFIG]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| BROKER BASIS | 報關行基本資料 | 客戶資料設定 | frmBrokerBasis | ET_BrokerBasis.dll | ET103 | 0 |
| CUSTOMER BASIS | 客戶基本資料 | 客戶資料設定 | frmCustomerBasis | ET_CustomerBasis.dll | ET101 | 0 |
| CUSTOMER CONTACTOR | 客戶連絡人資料 | 客戶資料設定 | frmCustomerContactor | ET_CustomerContactor.dll | ET102 | 0 |
| CUSTOMER SHIP ADDRESS | 客戶出貨地址資料 | 客戶資料設定 | frmCustomerShipAddr | ET_CustomerShipAddr.dll | ET106 | 0 |
| ENTOSITEM | 外包項目設定 | 外包商資料設定 | frmENTOSItem | ET_OSItem.dll | ET202 | 0 |
| FORWARDER BASIS | 貨運行基本資料 | 客戶資料設定 | frmForwarderBasis | ET_ForwarderBasis.dll | ET104 | 0 |
| SUBCONTRACTOR BASIS | 外包商基本資料 | 外包商資料設定 | frmSubcontractor | ET_Subcontractor.dll | ET201 | 0 |
| TAKER BASIS | 取貨公司基本資料 | 客戶資料設定 | frmTakerBasis | ET_TakerBasis.dll | ET105 | 0 |

### EQP — 設備資料（順序 2）

分類：設備設定 [EQP CONFIG]、行業包 [INDUSTRY]、配件 [ACC CONFIG]、載具 [CARRIER]、參數 [RECIPE]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| EQP ACC STATE | 配件狀態設定 | 配件 | frmEQPACCStateBasis | EP_ACCStateBasis.dll | EP205 | 0 |
| CARRIER CATEGORY | 載具分類資料 | 載具 | frmCarrierCategory | EP_CarrierCategory.dll | EP301 | 0 |
| CARRIER TYPE | 載具類別資料 | 載具 | frmCarrierType | EP_CarrierType.dll | EP302 | 0 |
| EQP ENGINEER GROUP | 設備工程群組資料 | 設備設定 | frmEQPEngineerGroupBasis | EP_EngineerGroupBasis.dll | EP102 | 0 |
| EQP GROUP BASIS | 設備群組資料 | 設備設定 | frmEquipmentGroup | EP_EquipmentGroup.dll | EP105 | 0 |
| EQP QCLIST | 設備點檢表設定 | 設備設定 | frmEQPQCListBasis | EP_QCListBasis.dll | EP107 | 0 |
| EQP STATE | 設備狀態設定 | 設備設定 | frmEQPStateBasis | EP_EQPStateBasis.dll | EP106 | 0 |
| EQP TYPE | 設備類別資料 | 設備設定 | frmEquipmentType | EP_EquipmentType.dll | EP103 | 0 |
| EQP VENDOR | 設備供應商基本資料 | 設備設定 | frmEQPVendor | EP_EQPVendor.dll | EP101 | 0 |
| B_EQP AUTOLOADER SETUP | 設備AutoLoader格式檔設定 | 行業包 | frmEquipmentAutoLoaderSetup | EP_B_EQPAUTOLOADERSETUP.DLL | EPB01 | 0 |
| ACC BASIS | 配件基本資料 | 配件 | frmAccessoryBasis | EP_AccessoryBasis_BU1.dll | EP203 | 0 |
| ACC CATEGORY | 配件分類資料 | 配件 | frmAccessoryCategory | EP_AccessoryCategory.dll | EP201 | 0 |
| ACC CATEGORY STATE | 配件分類狀態定義設定 | 配件 | frmAccessoryCategoryStateBasis | EP_AccessoryCategoryStateBasis.dll | EP204 | 0 |
| ACC TYPE | 配件類別資料 | 配件 | frmAccessoryType | EP_AccessoryType.dll | EP202 | 0 |
| RECIPE BASIS | 設備參數資料 | 參數 | frmEQPRecipeBasis | EP_RecipeBasis.dll | EP401 | 0 |
| CARRIER BASIS | 載具基本資料 | 載具 | frmCarrierBasis | EP_CarrierBasis_BU1.dll | EP303 | 0 |
| EQP BASIS | 設備基本資料 | 設備設定 | frmEquipmentBasis | EP_EquipmentBasis_BU1.dll | EP104 | 0 |
| COM_MESAPI | COM_MESAPI | 未掛入 MenuItem | 123 | EP_COM_MesApiClient.dll |  | 0 |

### SMD — 區域資料（順序 3）

分類：廠區設定 [SMD CONFIG]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| AREA BASIS | 區域基本資料 | 廠區設定 | frmAreaBasis | SD_AreaBasis.dll | SD104 | 0 |
| AREA INV MAP | 區域庫房基本設定 | 廠區設定 | frmAreaInventory | SD_AreaInventory.dll | SD105 | 0 |
| COMPUTER AREA | 過帳電腦之區域 | 廠區設定 | frmComputerArea | SD_ComputerArea.dll | SD106 | 0 |
| FACTORY BASIS | 工廠基本資料 | 廠區設定 | frmFactoryBasis | SD_FactoryBasis.dll | SD101 | 0 |
| LOCATOR BASIS | 儲位基本資料 | 廠區設定 | frmINVLocatorBasis | SD_LocatorBasis.dll | SD103 | 0 |
| POSITION BASIS | 工位基本資料 | 廠區設定 | frmSMDPDLinePositionBasis | SD_PDLinePositionBasis.dll | SD109 | 0 |
| PRODUCTION CONFIG | 設備狀態監控_區域 | 廠區設定 | frmAreaShow | SD_AreaShow.dll | SD108 | 0 |
| SMD PDLINE BASIS | 生產線別基本資料 | 廠區設定 | frmPDLineBasis | SD_PDLineBasis.dll | SD107 | 0 |

### MTL — 物料資料（順序 4）

分類：物料設定 [MATERIAL CONFIG]、行業包 [INDUSTRY]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| B_MTL AUTOLOADER SETUP | 來料AutoLoader格式檔設定 | 行業包 | frmMaterialVendorAutoLoaderSetup | ML_B_MTLAUTOLOADERSETUP.DLL | MLB01 | 0 |
| MTL BASIS | 物料基本資料 | 物料設定 | frmMaterialBasis | ML_MaterialBasis.dll | ML103 | 0 |
| MTL GROUP | 物料群組資料 | 物料設定 | frmMaterialGroup | ML_MaterialGroup.dll | ML104 | 0 |
| MTL LABEL MAP BASIS | 物料標籤對應設定 | 物料設定 | frmMTLLabelBasis | ML_MTLLabelBasis.dll | ML107 | 0 |
| MTL QCITEM | 物料品管項目設定 | 物料設定 | frmMaterialQCItemSet | ML_MaterialQCItemSet.dll | ML106 | 0 |
| MTL TYPE | 物料類別資料 | 物料設定 | frmMaterialType | ML_MaterialType.dll | ML102 | 0 |
| MTL TYPE QCITEM | 物料類別品管項目設定 | 物料設定 | frmMaterialTypeQCItem | ML_MaterialTypeQCItem.dll | ML105 | 0 |
| MTL VENDOR | 物料供應商基本資料 | 物料設定 | frmMaterialVendor | ML_MaterialVendor.dll | ML101 | 0 |

### QC — 品質資料（順序 5）

分類：基本資料 [QC CONFIG]、品管設定 [QC DATA]、計量規格設定 [QC DATA_V]、異常設定 [HOLD CONFIG]、檢測儀器 [INSPECTION MACHINE]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| 8D REASON BASIS | 8D 原因基本資料 | 基本資料 | frmReasonBasis_8D | QC_ReasonBasis_8D.dll | QC111 | 0 |
| FINAL GROUP | 最後處理群組 | 異常設定 | frmFinalGroup | QC_FinalGroup.dll | QC407 | 0 |
| FIRST GROUP | 第一處理群組 | 異常設定 | frmFirstGroup | QC_FirstGroup.dll | QC406 | 0 |
| HOLD DESCRIPTION | 異常說明 | 異常設定 | frmHoldDescription | QC_HoldDescription.dll | QC404 | 0 |
| HOLD DISP GROUP | 異常處理群組 | 異常設定 | frmHoldDispGroupBasis_THEIL_BU1 | QC_HoldDispGroupBasis_THEIL_BU1.dll | QC405 | 0 |
| HOLDITEM BASIS | 異常原因基本資料 | 異常設定 | frmHoldItemBasis | QC_HoldItemBasis.dll | QC403 | 0 |
| IMPORT QC CHART DATA | 匯入管制圖內容 | 計量規格設定 | frmImport_QCChartBasis | QC_Import_QCChartBasis.dll | QC302 | 0 |
| IMPORT QCITEM ATTRIBUTES | 計數品管項目匯入 | 品管設定 | frmImport_QCItem_Attributes | QC_Import_QCItem_Attributes.dll | QC215 | 0 |
| IMPORT QCITEM VARIABLES | 計量品管項目匯入 | 品管設定 | frmImport_QCItem_Variables | QC_Import_QCItem_Variables.dll | QC214 | 0 |
| INSPMACHINE DRIVER | 檢測設備連線程式 | 檢測儀器 | frmInspDriver | QC_InspDriver.dll | QC503 | 0 |
| INSPMACHINE PARAMETER | 檢測儀器基本資料 | 檢測儀器 | frmInspMachineParameter | QC_InspMachineParameter.dll | QC502 | 0 |
| INSPMACHINE PARAMETER TYPE | 檢測儀器類別 | 檢測儀器 | frmInspMachineParameterType | QC_InspMachineParameterType.dll | QC501 | 0 |
| MCLASS BASIS | 主分類基本資料 | 異常設定 | frmMClassBasis | QC_MClassBasis.dll | QC401 | 0 |
| MTLQCITEM | 物料規格設定 | 計量規格設定 | frmQCMaterialSpec | QC_MaterialSpec.dll | QC304 | 0 |
| OCAP BASIS | OCAP基本資料 | 異常設定 | frmOCAPBasis_THEIL_BU1 | QC_OCAPBasis_THEIL_BU1.dll | QC408 | 0 |
| OCAP DISPOSITION ADJUST | OCAP異常單處置調整 | 異常設定 | frmOCAPDispositionAdjust | QC_OCAPDispositionAdjust.dll | QC409 | 0 |
| PRDQCITEM | 產品規格設定 | 計量規格設定 | frmQCProductSpec | QC_ProductSpec.dll | QC305 | 0 |
| QC CHART BASIS | 管制圖內容 | 計量規格設定 | frmQCChartBasis | QC_ChartBasis.dll | QC301 | 0 |
| QC INSPECTION | 設備品檢管理設定 | 品管設定 | frmQCInspection | QC_Inspection.dll | QC217 | 0 |
| QC REASON PRD SOP FILE | 品質原因產品指導書 | 基本資料 | frmReasonPrdSOPFile | QC_ReasonPrdSOPFile.dll | QC112 | 0 |
| QC RULE BASIS | 計量品管法則基本資料 | 基本資料 | frmQCRuleBasis | QC_VarRuleBasis.dll | QC108 | 0 |
| QC SPEC BASIS | 品管項目規格 | 計量規格設定 | frmQCSpecBasis | QC_SpecBasis.dll | QC303 | 0 |
| QCFACTORMAINTAIN | 要因資料維護 | 基本資料 | frmQCFactorMaintain | QC_FactorMaintain.dll | QC109 | 0 |
| QCITEM PRD REASON MAP | 計數品管項目產品原因對應設定 | 品管設定 | frmItemPRDReasonMap | QC_ItemPRDReasonMap.dll | QC218 | 0 |
| QCITEM RULE MAP | 計量品管項目管制法則對應 | 品管設定 | frmQCItemRule | QC_ItemRule.dll | QC209 | 0 |
| QCITEM_A | 計數品管項目 | 品管設定 | frmQCItemForAttributes | QC_ItemForAttributes.dll | QC201 | 0 |
| QCITEM_A RULE DATA | 計數判別法則基本資料 | 基本資料 | frmQCAttRuleBasis | QC_AttRuleBasis.dll | QC107 | 0 |
| QCITEM_A RULE MAP | 計數品管項目判別法則對應 | 品管設定 | frmQCAttRuleMap | QC_AttRuleMap.dll | QC203 | 0 |
| QCITEM_ADELETE | 刪除計數型品管項目量測記錄 | 品管設定 | frmQCItemDeleteForAttributes | QC_ItemDeleteForAttributes.dll | QC204 | 0 |
| QCITEM_G | 計量品管項目_群組 | 品管設定 | frmQCItemGroup_THEIL_BU1 | QC_ItemGroup_THEIL_BU1.dll | QC212 | 0 |
| QCITEM_G_A_ORDER | 計數品管項目_群組 | 品管設定 | frmQCItemAttOrderGroup | QC_ItemAttOrderGroup.dll | QC213 | 0 |
| QCITEM_G_PMI | 計量品管項目群組_減項 | 品管設定 | frmPMI_QCItemGroup | QC_PMI_QCItemGroup.dll | QC216 | 0 |
| QCITEM_V | 計量品管項目 | 品管設定 | frmQCItemForVariables_THEIL_BU1 | QC_ItemForVariables_THEIL_BU1.dll | QC205 | 0 |
| QCITEM_VDELETE | 刪除計量型品管項目量測記錄 | 品管設定 | frmQCItemDeleteForVariables | QC_ItemDeleteForVariables.dll | QC210 | 0 |
| REASON BASIS | 品質原因基本資料 | 基本資料 | frmReasonBasis | QC_ReasonBasis.dll | QC106 | 0 |
| REASON SUBTYPE BASIS | 品質原因子類別資料 | 基本資料 | frmReasonSubTypeBasis | QC_ReasonSubTypeBasis.dll | QC105 | 0 |
| SAMPLING 1916 | 抽樣計劃設定_1916 | 基本資料 | frmSampling1916 | QC_Sampling1916.dll | QC102 | 0 |
| SAMPLING PLAN | 抽樣計劃 | 基本資料 | frmSamplingPlan | QC_SamplingPlan.dll | QC103 | 0 |
| SAMPLING TABLE | 抽樣表格 | 基本資料 | frmSamplingTable | QC_SamplingTable.dll | QC101 | 0 |
| SAMPLINGFOR2NDINSP | 二次檢驗抽樣計畫 | 品管設定 | frmSamplingFor2ndInsp | QC_SamplingFor2ndInsp.dll | QC211 | 0 |
| SCLASS BASIS | 次分類基本資料 | 異常設定 | frmSClassBasis | QC_SClassBasis.dll | QC402 | 0 |
| SPC ATT LIMIT | 計數管制內容 | 品管設定 | frmSPCAttLimit | QC_SPCAttLimit.dll | QC202 | 0 |
| SPECIALBASISMAINTAIN | 特殊主檔維護 | 基本資料 | frmSpecialBasisMaintain | QC_SpecialBasisMaintain.dll | QC110 | 0 |
| WAFER SAMPLING PLAN | 抽樣計劃_元件 | 基本資料 | frmSamplingPlan_Wafer | QC_SamplingPlan_Wafer.dll | QC104 | 0 |

### OP — 作業站資料（順序 6）

分類：作業站設定 [OP CONFIG]、行業包 [INDUSTRY]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| B_CUSTOMER OP MAPPING | 客戶站點對應設定 | 行業包 | frmB_OPCustomerOPMapping | OP_B_CustomerOPMapping.dll | OPB03 | 0 |
| B_ECN OP GROUP BASIS | ECN 作業站群組設定 | 行業包 | frmOP_B_ECNOPGroupBasis | OP_B_ECNOPGroupBasis.dll | OPB02 | 0 |
| B_OP GROUP ATTRIB | 作業站參數群組設定 | 行業包 | frmOPGroupAttrib | OP_B_OPGROUPATTRIB.DLL | OPB01 | 0 |
| BR BASIS | 企業邏輯設定 | 作業站設定 | frmBusinessRuleBasis | OP_BusinessRuleBasis.dll | OP102 | 0 |
| I_OP RULE BASIS_FT | 集成電路測試法則設定 | 行業包 | frmOPControlRule_FT | OP_I_CONTROLRULE.dll | OPI01 | 0 |
| OP BASIS | 作業站基本資料 | 作業站設定 | frmOPBasis | OP_OPBasis.dll | OP104 | 0 |
| OP GROUP BASIS | 作業站群組資料 | 作業站設定 | frmOPGroupBasis | OP_GroupBasis.dll | OP105 | 0 |
| OP RULE BASIS | 作業站法則設定 | 作業站設定 | frmOPControlRule | OP_ControlRule.dll | OP101 | 0 |
| OP TYPE | 作業站類別資料 | 作業站設定 | frmOPType | OP_OPType.dll | OP103 | 0 |
| P_OP RULE BASIS_CP | 晶圓測試法則設定 | 行業包 | frmOPControlRule_CP | OP_P_CONTROLRULE.DLL | OPP01 | 0 |

### PRS — 流程資料（順序 7）

分類：流程設定 [PRS CONFIG]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| PRS BASIS | 流程基本資料 | 流程設定 | frmProcessBasis | PS_ProcessBasis.dll | PS104 | 0 |
| PRS TYPE | 流程類別資料 | 流程設定 | frmProcessType | PS_ProcessType.dll | PS103 | 0 |
| PS BASIS | 生產區段資料 | 流程設定 | frmProductionSegment | PS_ProductionSegment.dll | PS101 | 0 |
| STAGE BASIS | 製造層別設定 | 流程設定 | frmFABPRSStageBasis | PS_FABPRSStageBasis.dll | PS102 | 0 |

### PRD — 產品資料（順序 8）

分類：產品設定 [PRD CONFIG]、等級設定 [BIN CONFIG]、挑片規則 [WAFERRULES]、CP行業設定 [CP_SETUP]、封測行業設定 [PKG_SETUP]、產品文件管理 [PG_MGT]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| B_UPLOAD FILE BASIS | 檔案上傳基本資料 | 產品文件管理 | frmUploadFileBasis | PD_B_UploadFileBasis.dll | PDB04 | 0 |
| PRD PACKING RULE BASIS | 包裝規則設定 | 產品設定 | frmProductPackingRuleBasis | PD_ProductPackingRuleBasis.dll | PD112 | 0 |
| PRD PACKINGRULE MAP | 產品包裝規則對應設定 | 產品設定 | frmProductPackingRuleMap | PD_ProductPackingRuleMap.dll | PD113 | 0 |
| PRD QCRULE BASIS | 產品抽樣頻率規則 | 等級設定 | frmPRDQcRuleBasis | PD_QCRuleBasis.dll | PD206 | 0 |
| PRD RECIPE BASIS | 產品參數群組 | 產品設定 | frmPRDRecipe | PD_Recipe.dll | PD105 | 0 |
| PRD TYPE | 產品類別資料 | 產品設定 | frmProductTypeBasis | PD_ProductTypeBasis.dll | PD101 | 0 |
| PRODUCT LABEL MAP BASIS | 產品標籤對應設定 | 產品設定 | frmProductLabelBasis | PD_ProductLabelBasis.dll | PD108 | 0 |
| PRODUCT OP AMEND | 產品作業站修正 | 產品設定 | frmProductOPAmend | PD_ProductOPAmend.dll | PD110 | 0 |
| PRODUCT OP COPY | 產品作業站批次複製 | 產品設定 | frmProductOPCopy | PD_ProductOPCopy.dll | PD111 | 0 |
| PRODUCT OP DEFAULT | 產品作業站預設 | 產品設定 | frmProductOPDeafult | PD_ProductOPDeafult.dll | PD109 | 0 |
| PRODUCT RUN CARD MAP BASIS | 產品流程卡對應設定 | 產品設定 | frmProductRunCardBasis | PD_ProductRunCardBasis.dll | PD115 | 0 |
| PRODUCT SEARCH | 產品內容查詢 | 產品設定 | frmProductSearch | PD_ProductSearch.dll | PD104 | 0 |
| USER DEFINED RUNCARD | 自定義流程卡 | 產品設定 | frmUserDefinedRunCardData | PD_UserDefinedRunCard.dll | PD114 | 0 |
| PRD OVERSTAY | 產品作業站Overstay維護 | 產品設定 | frmOverstaySetup_THEIL_BU1 | PD_OverstaySetup_THEIL_BU1.dll |  | 0 |
| PRD WORKTIME | 產品作業站標工維護 | 產品設定 | frmRunTimeSetup_THEIL_BU1 | PD_RunTimeSetup_THEIL_BU1.dll | PD901 | 0 |
| EQC SAMPLE RULE | 電性(EQC)抽樣規則 | 等級設定 | frmEQCSampleRule | PD_EQCSampleRule.dll | PD204 | 0 |
| FT PROGRAM BASIS | FT測試程式 | 等級設定 | frmFTProgramBasis | PD_FTProgramBasis.dll | PD202 | 0 |
| LABEL DATA | 標籤設定 | 產品設定 | frmLabelData | PD_LabelData.dll | PD107 | 0 |
| LIMITED TIME CONTROL | 生產時間限制(站與站) | 產品設定 | frmPRDMaxTime | PD_MaxTime.dll | PD106 | 0 |
| P_CP PROGRAM DEFINE | 晶圓測試程式定義 | CP行業設定 | frmPRDCPProgram | PD_P_CPPROGRAMDEFINE.DLL | PDP02 | 0 |
| P_CP WAFER YIELD SHIP REPORT | 晶圓良率與出貨報告維護 | CP行業設定 | frmCPWaferYieldShipReport | PD_P_CPWAFERYIELDSHIPREPORT.DLL | PDP01 | 0 |
| P_PRD WAFERMAP MERGE RULE | 產品晶圓圖疊圖規則設置 | CP行業設定 | frmPRDMergeMAPRule | PD_P_WaferMAPMergeRule.dll | PDP04 | 0 |
| P_WAFER RULE MANAGER | 產品晶圓法則管制管理 | CP行業設定 | frmPRDWaferRuleManager | PD_P_PRDWaferRuleManager.dll | PDP03 | 0 |
| I_ACCGROUPMAINTAIN | 配件群組維護作業 | 封測行業設定 | frmPRDACCGroupMaintain | PD_I_PRD_ACCGroupMaintain.dll | PDI03 | 0 |
| I_EQUIPMENT RELEASE | 產品設備限制維護作業 | 封測行業設定 | frmPRDEquipmentRelease | PD_I_PRD_EQUIPMENTRELEASE.DLL | PDI01 | 0 |
| B_CHOOSE WAFER RULES | 挑片規則設定 | 挑片規則 | frmChooseWaferRules | PD_B_CHOOSEWAFERRULES.DLL | PDB01 | 0 |
| B_PRD BASIS_IC | 產品設定_封測 | 產品設定 | frmProductBasisPKG | PD_B_ProductBasis_IC_PKG.DLL | PDB02 | 0 |
| B_TEST PROGRAM FILE MANAGEMENT | 測試程式檔案管理 | 產品文件管理 | frmTestProgramFileManagement | PD_B_TestProgramFileManagement.dll | PDB05 | 0 |
| MODULE BASIS | 製程模組資料 | 產品設定 | frmModuleBasis | PD_ModuleBasis.dll | PD103 | 0 |
| PRD QCITEM SPEC IMPORT | 產品品管項目規格匯入 | 產品設定 | frmPRDQCSPECImport_THEIL_BU1 | PD_ProductQCSPECImport_THEIL_BU1.dll | PD116 | 0 |
| PRDGBOMEXPORT_OLD | 產品GBOM匯出_ | 產品設定 | frmGBOMEx | UR_GBOMEx.dll | PRD99 | 0 |
| PRD BASIS | 產品基本資料 | 產品設定 | frmProductBasis_THEIL_BU1 | PD_ProductBasis_THEIL_BU1.dll | PD102 | 0 |
| PRDGBOMEXPORT | 產品GBOM匯出 | 未掛入 MenuItem | frmGBOMEx | UR_GBOMEx.dll | PRD99 | 0 |
| PRD GBOM IMPORT | GBOM批次匯入 | 產品設定 | frmMultGBOMImport_THEIL_BU1 | PD_GBOMImport_THEIL_BU1.dll | PD117 | 0 |
| PD_BATCHMODIFYAREA | PD_BatchModifyArea | 產品設定 | frmBatchModifyArea | PD_BatchModifyArea_THEIL.dll |  | 0 |
| PRD OP RULE | 產品作業站法則維護 | 產品設定 | frmPRDOPRule_THEIL_BU1 | PD_PRDOPRule_THEIL_BU1.dll |  | 0 |
| PDCUSTOMERDEVICE | 客戶DEVICE | 未掛入 MenuItem | frmCustomerDevice | PD_CustomerDevice_THEIL_BU1.dll |  | 0 |

### OE — 工單管理（順序 9）

分類：訂單 [RO]、工單 [MO]、行業包 [INDUSTRY]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| B_MO CHOOSE WAFER | 工單挑片資料查詢 | 行業包 | frmMOChooseWafer | OE_B_MOCHOOSEWAFER.DLL | OEB01 | 0 |
| MO BASIS | 工單基本資料 | 工單 | frmMOBasis_THEIL_BU1 | OE_MOBasis_THEIL_BU1.dll | OE201 | 0 |
| MO CLOSE | 工單結案 | 工單 | frmMOClose | OE_MOClose.dll | OE208 | 0 |
| MO COMPDATA MAINTAIN | 工單元件資料維護作業 | 工單 | frmMOComponentMaintain | OE_MOComponentMaintain.dll | OE209 | 0 |
| MO DELETE | 工單刪除 | 工單 | frmMODelete | OE_MODelete.dll | OE202 | 0 |
| MO MATERIAL LIST | 工單用料清單 | 工單 | frmMOMaterialList | OE_MOMaterialList.dll | OE206 | 0 |
| MO MATERIAL STATUS | 工單存料現況 | 工單 | frmMOMaterialState | OE_MOMaterialState.dll | OE207 | 0 |
| MO QUERY | 工單查詢 | 工單 | frmMOQuery | OE_MOQuery.dll | OE203 | 0 |
| MO QUERY2 | 工單達交率(準時開工) | 工單 | frmMOQuery2 | OE_MOQuery2.dll | OE204 | 0 |
| MO QUERY3 | 工單達交率(準時完工) | 工單 | frmMOQuery3 | OE_MOQuery3.dll | OE205 | 0 |
| P_MO BASIS PKG | 工單開立_晶片測試 | 行業包 | frmMOBasis_IC_CP_PKG | OE_P_MOBasis.dll | OEP01 | 0 |
| RO BASIS | 訂單基本資料 | 訂單 | frmROBasis | OE_ROBasis.dll | OE101 | 0 |
| RO CLOSE | 訂單結案 | 訂單 | frmROClose | OE_ROClose.dll | OE102 | 0 |

### WIP — 在製品管理（順序 10）

分類：在製品 [WIP]、芯片測試生產管理 [WIP_IC_CP_PKG]、封測生產管理 [WIP_PKG]、生產報工 [LOTEXECUTE]、設備與載具 [EQP_CARRIER]、外包處理 [OUT SOURCE]、異常與等待 [HOLD AND WAIT]、包裝與庫房 [PACK AND INV]、8D 管理 [8D]、例外處理 [EXCEPTION]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| WIPINV_CS | 入庫作業 | 包裝與庫房 | frmWP_INV_THEIL_BU1 | WP_INV_THEIL_BU1.dll |  | 0 |
| BR_L_COOS_GEN | BR_L_COOS_GEN | 未掛入 MenuItem | frmBR_L_COOS_GEN | BR_L_COOS_GEN.dll |  | 0 |
| LOT OP CONT ATTRIB ADJUST | 生產批作業站製程特性值調整 | 例外處理 | frmCont_Attrib_Adjust | WP_Cont_Attrib_Adjust.dll | WP912 | 0 |
| LOT OP CONT MATERIAL ADJUST | 生產批作業站用料記錄調整 | 例外處理 | frmCont_Material_Adjust | WP_Cont_Material_Adjust.dll | WP911 | 0 |
| LOT OPERATOR CLOCKIN | 使用者批次上工作業 | 在製品 | frmLotOperatorClockIn | WP_LotOperatorClockIn.dll | WP107 | 0 |
| LOT OPERATOR CLOCKOUT | 使用者批次下工作業 | 在製品 | frmLotOperatorClockOut | WP_LotOperatorClockOut.dll | WP108 | 0 |
| LOT PROPERTY ADJUST | 生產批屬性調整 | 例外處理 | frmLotPropertyAdjust | WP_LotPropertyAdjust.dll | WP913 | 0 |
| LOT QTY ADJUST | 生產批數量調整 | 例外處理 | frmLotQtyAdjustSelect | WP_LotQtyAdjustSelect.dll | WP907 | 0 |
| LOT SPLIT | 分批處理 | 生產報工 | frmBR_L_Split_GEN_THEIL_BU1 | BR_L_Split_GEN_THEIL_BU1.dll | WP207 | 0 |
| LOT SPLIT_BIN | 分批處理_等級 | 生產報工 | frmBR_LB_Split_FT | BR_LB_Split_FT.dll | WP209 | 0 |
| LOT SPLIT_CARRIER | 分批處理_載具 | 生產報工 | frmBR_CL_Split_GEN | BR_CL_Split_GEN.dll | WP210 | 0 |
| LOT SPLIT_COMP | 分批處理_元件 | 生產報工 | frmBR_LC_Split_GEN | BR_LC_Split_GEN.dll | WP208 | 0 |
| MOMATERIALRETURNERP_T100 | 工單退料至T100 ERP | 未掛入 MenuItem | frmMOMaterialReturnERP_T100 | WP_MOMaterialReturnERP_T100.dll | WP617 | 0 |
| MOMATERIALRETURNERP_TP | 工單退料至TipTop ERP | 未掛入 MenuItem | frmMOMaterialReturnERP_TP | WP_MOMaterialReturnERP_TP.dll | WP612 | 0 |
| MOMATERIALRETURNERP_WF | 工單退料至WorkFlow ERP | 未掛入 MenuItem | frmMOMaterialReturnERP_WF | WP_MOMaterialReturnERP_WF.dll | WP615 | 0 |
| OPERATOR CLOCKIN | 使用者登入作業(上工) | 在製品 | frmOperatorClockIn | WP_OperatorClockIn.dll | WP104 | 0 |
| OPERATOR CLOCKOUT | 使用者登出作業(下工) | 在製品 | frmOperatorClockOut | WP_OperatorClockOut.dll | WP105 | 0 |
| OPERATOR LOGIN_LOT | 使用者多人加工登錄_生產批 | 在製品 | frmOperatorLogin_Lot | WP_OperatorLogIn_Lot.dll | WP111 | 0 |
| OPERATOR ONLINE | 使用者登入(上工)資訊 | 在製品 | frmOperatorOnline | WP_OperatorOnline.dll | WP106 | 0 |
| OS CONFIRM | 外包單確認 | 外包處理 | frmWIPOSConfirm | WP_OSConfirm.dll | WP402 | 0 |
| OS CREATE | 外包單開立 | 外包處理 | frmWIPOS | WP_OS.dll | WP401 | 0 |
| OS RETURN | 外包回貨 | 外包處理 | frmWIPOSUnReturn | WP_OSUnReturn.dll | WP403 | 0 |
| PACKING_MOLINE | 包裝作業 | 包裝與庫房 | frmBR_L_CO_Packing_MOLine | BR_L_CO_Packing_MOLine.dll | WP601 | 0 |
| PACKING_MOLINE LABEL PRINT | 包裝標籤補列印 | 未掛入 MenuItem | frmPacking_MOLine_LabelPrint | WP_Packing_MOLine_LabelPrint.dll | WP602 | 0 |
| PRODUCT VERSION CHANGE | 產品版本變更 | 例外處理 | frmProductVersionChange | WP_ProductVersionChange.dll | WP905 | 0 |
| REVERSE LOT | 回復處理 | 例外處理 | frmReverseHistory | WP_ReverseHistory_THEIL_BU1.dll | WP901 | 0 |
| RUN CARD | 列印流程卡 | 在製品 | frmBRRunCard_General | WP_BRRunCard_General.dll | WP103 | 0 |
| SCRAPSTOCKIN_E10ICD | 不良品入庫至E10ICD ERP | 未掛入 MenuItem | frmInventory_ScrapStockIN_E10ICD | WP_Inventory_ScrapStockIN_E10ICD.dll | WP622 | 0 |
| SCRAPSTOCKIN_T100 | 不良品入庫至T100 ERP | 未掛入 MenuItem | frmInventory_ScrapStockIN_T100 | WP_Inventory_ScrapStockIN_T100.dll | WP618 | 0 |
| SCRAPSTOCKIN_TP | 不良品入庫至Tip Top ERP | 未掛入 MenuItem | frmInventory_ScrapStockIN_TP | WP_Inventory_ScrapStockIN_TP.dll | WP611 | 0 |
| SEMI INV | 半成品庫帳務維護 | 包裝與庫房 | frmInventory_SEMI | WP_Inventory_SEMI.dll | WP604 | 0 |
| SWR BASIS | 特殊生產需求維護 | 在製品 | frmWIPSWRBasis | WP_SWRBasis.dll | WP109 | 0 |
| TRANSFER FACTORY | 換廠作業 | 例外處理 | frmTransferFactory | WP_TransferFactory.dll | WP909 | 0 |
| WAIT BASIS | 等待單資料 | 異常與等待 | frmWaitBasis | WP_WaitBasis.dll | WP510 | 0 |
| WIP ERF UNRELEASED | 未解除異常單 | 異常與等待 | frmERFUnReleased_THEIL_BU1 | WP_ERFUnReleased_THEIL_BU1.dll | WP509 | 0 |
| WIP INV | 在製品庫帳務維護 | 包裝與庫房 | frmInventory_WIP_THEIL_BU1 | WP_Inventory_WIP_THEIL_BU1.dll | WP603 | 0 |
| WIP WAIT DISPOSITION | 等待處置 | 異常與等待 | frmWaitDisposition_THEIL_BU1 | WP_WaitDisposition_THEIL_BU1.dll | WP511 | 0 |
| MTL PRINT HISTORY AND REPRINT | 物料列印歷程查詢及補印作業 | 未掛入 MenuItem | frmMTLPrtHisAndRePrt | WP_MTLPrtHisAndRePrt.dll | WP625 | 0 |
| PRD PRINT HISTORY AND REPRINT | 產品列印歷程查詢及補印作業 | 未掛入 MenuItem | frmPRDPrtHisAndRePrt | WP_PRDPrtHisAndRePrt.dll | WP624 | 0 |
| FGDSTOCKIN_TTICD | 入庫至TipTopICD ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_TTICD | WP_Inventory_FGDStockIN_TTICD.dll | WP626 | 0 |
| FGDSTOCKIN_TTICD_CANCEL | 取消入庫至TipTopICD ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_TTICD_Cancel | WP_Inventory_FGDStockIN_TTICD_Cancel.dll | WP628 | 0 |
| OS CONFIRM_ERP_CANCEL | 取消外包出貨 ERP | 外包處理 | frmWIPOSConfirm_ERP_Cancel | WP_OSConfirm_ERP_Cancel.dll | WP404 | 0 |
| SCRAPSTOCKIN_TTICD | 不良品入庫至TipTopICD ERP | 未掛入 MenuItem | frmInventory_ScrapStockIN_TTICD | WP_Inventory_ScrapStockIN_TTICD.dll | WP627 | 0 |
| CLOSE LOT FORCIBLY | 生產批強制結批作業 | 例外處理 | frmWIPCloseLotForcibly | WP_CloseLotForcibly.dll | WP916 | 0 |
| EQP MOUNT MATERIAL | 設備上料 | 設備與載具 | frmEQPMaterialLoading | WP_EQPMaterialLoading.dll | WP301 | 0 |
| PACKING_MOLINE_INV | 在製品庫包裝作業 | 包裝與庫房 | frmBR_L_CO_Packing_MOLine_INV | BR_L_CO_Packing_MOLine_INV.dll | WP629 | 0 |
| UNDO DISPATCH | 工單撤派工 | 在製品 | frmUndoDispatch_THEIL_BU1 | WP_UndoDispatch_THEIL_BU1.dll | WP112 | 0 |
| WORKORDER PRINT | 工令單列印 | 在製品 | frmWP_WorkorderPrint_THEIL_BU1 | WP_WorkorderPrint_THEIL_BU1.dll |  | 0 |
| Skip Inspection Setting | 免檢批設定 | 生產報工 | frmWP_SkipInspectionSetting_THEIL_BU1 | WP_SkipInspectionSetting_THEIL_BU1.dll |  | 0 |
| LOT SHEET PRINT | LOT SHEET 列印 | 在製品 | frmBRRunCard_General_THEIL_BU1 | WP_BRRunCard_General_THEIL_BU1.dll | WP113 | 0 |
| PRODUCTION STATE BY AREA | 設備狀態監控_區域 | 設備與載具 | frmAreaShowWIP | WP_AreaShow.dll | WP307 | 0 |
| P_BUMP MAP MERGE | Bump MAP疊圖作業 | 芯片測試生產管理 | frmMergeStandardMAP | WP_P_MergeStandardMAP.dll | WPP07 | 0 |
| 8D BASIS_FACTORY | 廠內 8D 矯正單 | 8D 管理 | frmWP8DBasisFactory | WP_8DBasis_Factory.dll | WP801 | 0 |
| 8D CLOSE | 8D 矯正單結案作業 | 8D 管理 | frmWP8DClose | WP_8DClose.dll | WP803 | 0 |
| 8D MAINTAIN | 8D 矯正單維護作業 | 8D 管理 | frmWP8DMaintain | WP_8DMaintain.dll | WP802 | 0 |
| 8D QUERY | 8D 矯正單查詢 | 8D 管理 | frmWP8DQuery | WP_8DQuery.dll | WP804 | 0 |
| CARRIER MANAGEMENT COMP | 載具管理_元件 | 設備與載具 | frmCarrierManagement | WP_CarrierManagement.dll | WP308 | 0 |
| CARRIER STATE | 載具現況管理 | 設備與載具 | frmCarrierState | WP_CarrierState.dll | WP302 | 0 |
| CHANGELOTPRODUCT | 生產批產品變更作業 | 例外處理 | frmChangeLotProduct | WP_ChangeLotProductOperation.dll | WP915 | 0 |
| CREATE LOT | 生產批開立 | 在製品 | frmLotBasis | WP_LotBasis.dll | WP101 | 0 |
| CREATE LOT_BATCH | 生產批開立_批次 | 在製品 | frmLotBasisDef_Batch_THEIL_BU1 | WP_LotBasisDef_Batch_THEIL_BU1.dll | WP102 | 0 |
| DELETE BATCH LOT | 批次刪除已下線生產批 | 例外處理 | frmDELBatchLot | WP_DelBatchLot.dll | WP903 | 0 |
| DELETE RELEASED LOT | 刪除已下線生產批 | 例外處理 | frmDELReleasedLot | WP_DelReleasedLot.dll | WP902 | 0 |
| ECN WIZARD | ECN 設定精靈 | 例外處理 | frmECNWizard | WP_ECNWizard.dll | WP906 | 0 |
| EQP CONSUME STATUS | 設備耗品現況 | 設備與載具 | frmEQPConsumeStatus | WP_EQPConsumeStatus.dll | WP303 | 0 |
| EQP CONSUME STATUS LOG | 設備耗品歷程 | 設備與載具 | frmEQPConsumeStatusLog | WP_EQPConsumeStatusLog.dll | WP304 | 0 |
| EQP FAVORITE SETUP | 過帳設備設定 | 生產報工 | frmEquipmentFavorite | WP_EquipmentFavorite.dll | WP203 | 0 |
| EQP QCLIST LOG | 設備點檢歷程 | 設備與載具 | frmEQPQCListLog | WP_EQPQCListLog.dll | WP306 | 0 |
| EQP QCLIST ONLINE CHECK | 設備線上點檢 | 設備與載具 | frmEQPCheckQCList | WP_EQPCheckQCList.dll | WP305 | 0 |
| ERF BASIS | 異常單資料 | 異常與等待 | frmERFBasis | WP_ERFBasis.dll | WP508 | 0 |
| EXECUTE LOT | 生產批執行 | 生產報工 | frmWIPLotSelect_THEIL_BU1 | WP_LotSelect_THEIL_BU1.dll | WP201 | 0 |
| EXECUTE LOT_COMP | 生產批執行_元件 | 生產報工 | frmWIPLotSelectbyComp | WP_LotSelectbyComp.dll | WP202 | 0 |
| EXECUTE LOT_EQP | 生產批執行_設備 | 生產報工 | frmEquipmentLotState | WP_EquipmentLotState.dll | WP204 | 0 |
| FGD INV | 成品庫帳務維護 | 包裝與庫房 | frmInventory_FGD | WP_Inventory_FGD.dll | WP605 | 0 |
| FGDSTOCKIN_E10ICD | 入庫至E10ICD ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_E10ICD | WP_Inventory_FGDStockIN_E10ICD.dll | WP621 | 0 |
| FGDSTOCKIN_E10ICD_CANCEL | 取消入庫 E10ICD ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_E10ICD_Cancel | WP_Inventory_FGDStockIN_E10ICD_Cancel.dll | WP623 | 0 |
| FGDSTOCKIN_T100 | 入庫至T100 ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_T100 | WP_Inventory_FGDStockIN_T100.dll | WP616 | 0 |
| FGDSTOCKIN_T100_CANCEL | 取消入庫 T100 ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_T100_Cancel | WP_Inventory_FGDStockIN_T100_Cancel.dll | WP620 | 0 |
| FGDSTOCKIN_TP | 入庫至TipTop ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_TP | WP_Inventory_FGDStockIN_TP.dll | WP609 | 0 |
| FGDSTOCKIN_TP_CANCEL | 取消入庫至TipTop ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_TP_Cancel | WP_Inventory_FGDStockIN_TP_Cancel.dll | WP610 | 0 |
| FGDSTOCKIN_WF | 入庫至WorkFlow ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_WF | WP_Inventory_FGDStockIN_WF.dll | WP614 | 0 |
| FGDSTOCKIN_WF_CANCEL | 取消入庫 WorkFlow ERP | 未掛入 MenuItem | frmInventory_FGDStockIN_WF_Cancel | WP_Inventory_FGDStockIN_WF_Cancel.dll | WP619 | 0 |
| FUTURE HOLD RELEASE | 預先異常解除 | 異常與等待 | frmFutureHoldRelease | WP_FutureHoldRelease.dll | WP506 | 0 |
| FUTURE HOLD SET | 預先異常設定 | 異常與等待 | frmFutureHoldSet | WP_FutureHoldSet.dll | WP504 | 0 |
| FUTURE WAIT RELEASE | 預先等待解除 | 異常與等待 | frmFutureWaitRelease | WP_FutureWaitRelease.dll | WP507 | 0 |
| FUTURE WAIT SET | 預先等待設定 | 異常與等待 | frmFutureWaitSet | WP_FutureWaitSet.dll | WP505 | 0 |
| IMMEDIATE HOLD SET | 立即異常設定 | 異常與等待 | frmImmediateHoldSet | WP_ImmediateHoldSet.dll | WP501 | 0 |
| IMMEDIATE HOLD SET_BATCH | 批次立即異常設定 | 異常與等待 | frmImmediateHoldSet_Batch | WP_ImmediateHoldSet_Batch.dll | WP503 | 0 |
| IMMEDIATE WAIT SET | 立即等待設定 | 異常與等待 | frmImmediateWaitSet | WP_ImmediateWaitSet.dll | WP502 | 0 |
| INV COUNT ADJUST | 盤點調帳 | 未掛入 MenuItem | frmInvCountStateAdjust | WP_InvCountStateAdjust.dll | WP608 | 0 |
| INV COUNT PRINT | 列印盤點清冊 | 未掛入 MenuItem | frmInvCountStatePrint | WP_InvCountStatePrint.dll | WP607 | 0 |
| INV COUNT STATE | 盤點關/開帳 | 未掛入 MenuItem | frmInvCountState | WP_InvCountState.dll | WP606 | 0 |
| IPQC | 計數不良原因收集 | 生產報工 | frmIPQC | WP_IPQC.dll | WP206 | 0 |
| LABEL PRINT | 標籤列印 | 例外處理 | frmLabelPrint | WP_LabelPrint.dll | WP908 | 0 |
| LOT CHOICE EQP | 生產批選用生產設備 | 生產報工 | frmLotChoiceEqp | WP_LotChoiceEqp.dll | WP205 | 0 |
| LOT COMP SPLIT | 元件分片處理 | 生產報工 | frmSplitComponent | WP_SplitComponent.dll | WP215 | 0 |
| LOT HOTLOT AND PRIPORITY CHANGE | 生產批緊急狀態/優先權調整 | 例外處理 | frmWIPLot_HotLotAndPriorityChange | WP_HotLotAndPriorityChange.dll | WP914 | 0 |
| LOT MERGE | 併批處理 | 生產報工 | frmBR_L_Merge_GEN | BR_L_Merge_GEN.dll | WP211 | 0 |
| BARTENDER | Bartender print | 包裝與庫房 | frmWP_BartenderPrint_THEIL_BU1 | WP_BartenderPrint_THEIL_BU1.dll |  | 0 |
| WIPUNINV | 取消入庫作業 | 包裝與庫房 | frmWP_UNINV_THEIL_BU1 | WP_UNINV_THEIL_BU1.dll |  | 0 |
| LOT MERGE_BIN | 併批處理_等級 | 生產報工 | frmBR_LB_Merge_FT | BR_LB_Merge_FT.dll | WP213 | 0 |
| LOT MERGE_CARRIER | 併批處理_載具 | 生產報工 | frmBR_CL_Merge_GEN | BR_CL_Merge_GEN.dll | WP214 | 0 |
| LOT MERGE_COMP | 併批處理_元件 | 生產報工 | frmBR_LC_Merge_GEN | BR_LC_Merge_GEN.dll | WP212 | 0 |
| LOT OP AREA CHANGE | 生產批作業區變更 | 例外處理 | frmLotOPAreaChange | WP_LotOPAreaChange.dll | WP904 | 0 |
| P_BUMPMAP FILE MANAGEMENT | Bump MAP 檔案管理 | 芯片測試生產管理 | frmBumpMAPFileManage | WP_P_BumpMAPFileManage.dll | WPP06 | 0 |
| P_CREATE LOT_CP | 生產批開立_晶片測試 | 芯片測試生產管理 | frmLotBasis_CP | WP_P_LOTBASIS.DLL | WPP01 | 0 |
| P_EQP SETUP BASIS | 設備設置單維護_晶片測試 | 芯片測試生產管理 | frmEQPSetupBasis_CP | WP_P_EQPSetupBasis.dll | WPP03 | 0 |
| P_GOLDENMAP FILE MANAGEMENT | Golden MAP檔案管理 | 芯片測試生產管理 | frmGoldenMAPFileManage | WP_P_GoldenMAPFileManage.dll | WPP05 | 0 |
| P_LOT COMP GEN | 生產批自主產生元件 | 芯片測試生產管理 | frmLotComponentGen | WP_P_LotComponentGen.dll | WPP08 | 0 |
| P_PROBING LOG | 晶圓針測紀錄查詢 | 芯片測試生產管理 | frmProbingLog | WP_P_ProbingLog.dll | WPP04 | 0 |
| P_WAFERMAP EXPORT | 晶圓針測資料匯出 | 芯片測試生產管理 | frmWIPWaferExport | WP_P_WAFEREXPORT.DLL | WPP02 | 0 |
| I_EQP ACCESSORY BASIS | 配件領用單維護作業 | 封測生產管理 | frmEQPAccessoryBasis | WP_I_EQP_AccessoryBasis.dll | WPI05 | 0 |

### EMS — 設備管理（順序 11）

分類：EMS設定 [EMS CONFIG]、設備_執行 [EQP EXECUTION]、配件_執行 [ACC EXECUTION]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| EQP STATE CHANGE | 改變設備狀態 | 設備_執行 | frmEquipmentStateChange_THEIL_BU1 | ES_EquipmentStateChange_THEIL_BU1.dll | ES204 | 0 |
| EQP STATE CONTROL SETTING | 設備狀態控制設定 | EMS設定 | frmEQPStateControlSet | ES_EQPStateControlSet.dll | ES102 | 0 |
| EQP STATE STATISTICS_EMS | 設備狀態期間統計查詢 | 配件_執行 | frmEQPStateStatistics | RT_EQPStateStatistics.dll | ES409 | 0 |
| EQUIPMENT REASON BASIS | 設備狀態變更原因資料 | EMS設定 | frmEquipmentReasonBasis | ES_EquipmentReasonBasis.dll | ES106 | 0 |
| EQUIPMENT STATE LOG | 設備狀態記錄查詢 | 配件_執行 | frmEquipmentStateLog | ES_EquipmentStateLog.dll | ES402 | 0 |
| RETURN EQP ACCESSORY | 配件下機 | 配件_執行 | frmReturnEQPAccessory | ES_ReturnEQPAccessory.dll | ES302 | 0 |
| SHOW EQP LOG | 設備歷史資料查詢 | 配件_執行 | frmEquipmentStateLogQuery | ES_EquipmentStateLogQuery.dll | ES404 | 0 |
| SHOW EQP LOG BY STATE | 設備歷史資料查詢_狀態 | 配件_執行 | frmEquipmentStateLogByState | ES_EquipmentStateLogByState.dll | ES403 | 0 |
| SHOW EQP STATUS BY AREA | 設備狀態監控_區域 | 設備_執行 | frmAreaShowEMS_THEIL_BU1 | ES_AreaShow_THEIL_BU1.dll | ES203 | 0 |
| SHOW EQP STATUS BY TYPE | 設備狀態監控_設備類別 | 設備_執行 | frmEquipmentStateQueryByType_THEIL_BU1 | ES_EquipmentStateQueryByType_THEIL_BU1.dll | ES202 | 0 |
| VIOLATIVE STATE SETTING | 設備狀態互斥設定 | EMS設定 | frmViolateStateChangeSetMatrix | ES_ViolateStateChangeSetMatrix.dll | ES104 | 0 |
| ACC MONITOR | 配件狀態監控 | 配件_執行 | frmAccessoryStateMonitor | ES_AccessoryStateMonitor.dll | ES304 | 0 |
| ACC MONITOR BY EQP | 配件狀態監控_設備 | 配件_執行 | frmAccessoryStateMonitorByEQP | ES_AccessoryStateMonitorByEQP.dll | ES305 | 0 |
| ACC STATE CONTROL SETTING | 配件狀態控制設定 | EMS設定 | frmEQPACCStateControlSet | ES_EQPACCStateControlSet.dll | ES103 | 0 |
| ACC STATE LOG QUERY | 配件歷史資料查詢 | 配件_執行 | frmAccessoryStateLog | ES_AccessoryStateLog.dll | ES406 | 0 |
| ACC STATE QUERY | 配件狀態查詢 | 配件_執行 | frmAccessoryState | ES_AccessoryState.dll | ES405 | 0 |
| ACC MONITOR_BU1 | 配件狀態監控_管理 | 配件_執行 | frmAccessoryStateMonitor | ES_AccessoryStateMonitor_THEIL_BU1.dll |  | 0 |
| ACC VIOLATIVE STATE SETTING | 配件狀態互斥設定 | EMS設定 | frmEQPACCStateControl | ES_EQPACCViolateStateConfig.dll | ES105 | 0 |
| ACCESSORY REPAIR | 配件壽命維護 | 配件_執行 | frmAccessoryRepair | ES_AccessoryRepair.dll | ES303 | 0 |
| APPLY EQP ACCESSORY | 配件上機 | 配件_執行 | frmApplyEQPAccessory | ES_ApplyEQPAccessory.dll | ES301 | 0 |
| EMS CONTROL | 設備控管設定 | EMS設定 | frmEquipmentControl | ES_EquipmentControl.dll | ES101 | 0 |
| EQP ACC STATE LOG QUERY | 設備配件歷史資料查詢 | 配件_執行 | frmEquipmentAccStateLog | ES_EquipmentAccStateLog.dll | ES408 | 0 |
| EQP ACC STATE QUERY | 設備配件現況查詢 | 配件_執行 | frmEquipmentAccState | ES_EquipmentAccState.dll | ES407 | 0 |
| EQP CAP BASIS | 設備能力項目設定 | EMS設定 | frmEQPCapBasis | ES_EQPCapBasis.dll | ES107 | 0 |
| EQP CAP MAPPING | 設備能力設定 | EMS設定 | frmEQPCapMapping | ES_EQPCapMapping.dll | ES108 | 0 |
| ACC STATE CHANGE DESCRIPTION | 配件狀態變更原因描述 | 未掛入 MenuItem | frmACCStateChangeDescription | ES_ACCStateChangeDescription.dll |  | 0 |


公司端復刻進度（2026-11-23）：WP916 後依清冊順序略過已完成 WP301、WP629、WP112、LOT SHEET PRINT（WP113）及 PRODUCTION STATE BY AREA；WORKORDER PRINT、無 FunctionKey 的 Skip Inspection Setting、P_BUMP MAP MERGE（WPP07）、FGDSTOCKIN_E10ICD（WP621）、SCRAPSTOCKIN_E10ICD（WP622）、FGDSTOCKIN_E10ICD_CANCEL（WP623）、FGDSTOCKIN_T100（WP616）及 FGDSTOCKIN_T100_CANCEL（WP620）、FGDSTOCKIN_TP（WP609）與 FGDSTOCKIN_TP_CANCEL（WP610）、FGDSTOCKIN_WF（WP614）及 FGDSTOCKIN_WF_CANCEL（WP619）、INV COUNT ADJUST（WP608）、INV COUNT PRINT（WP607）、INV COUNT STATE（WP606）、BARTENDER（Bartender print）、WIPUNINV（取消入庫作業）、WPP06（Bump MAP 檔案管理）均已完成 DEV、規格與家用端 handoff。WPP07 六張 CP MAP state/file/template 表、WP621／623／620／610 的 `TBLINVFGDINBIN`、WP614 的 `TBLINVWIP_SCRAP`／`TBLOEMOMATERIALINBASIS_ERP`／`TBLERPRETHROWTICKET`、WP622／WP619 的 `TBLINVSCRINVENTORY`／`TBLINVSCRINVENTORYCOMPONENT`／`TBLINVSCRINVENTORYFAILBIN`、WP608／WP607／WP606 共用的四張盤點 state/detail 表、BARTENDER `TBLINLABEL_TAG_FILE_MAP` 及 WPP06 `TBL_PWIPBumpMAPFileState`／`TBL_PWIPBumpMAPFileLog`／`TBL_BSYSMAPTemplateBasis`／`TBL_BSYSMAPTemplateDetail` 缺 Oracle DDL／metadata；桌機受保護 Oracle attachment/profile 不可用，未猜 CREATE-only。外部 BarTender 執行檔不在可讀 checkout；THEIL Form 含 SFTP 下載程式，但未執行；InLabel／LabelApi server handlers 不在可讀 checkout。ERP／MES 交易、補償、State=-2 恢復及舊流程 `OrgState` 覆寫差異均有記錄；WP620／WP610／WP619 查詢沒有 ERP source filter，家用端須補來源守門。FUTURE／IMMEDIATE HOLD／WAIT、IPQC、LABEL PRINT、LOT CHOICE EQP、LOT COMP SPLIT、LOT HOTLOT、LOT MERGE 與其 BIN／CARRIER／COMP 變體已完成。WIPUNINV 只有 API consumer，未找到 server controller／Service／Core 或 SAP 交易實作；來源沒有直接 Oracle 表名／SQL，家用端須核實 endpoint、授權、冪等及逾時對帳。WPP01「P_CREATE LOT_CP／生產批開立_晶片測試」與 WPP03「P_EQP SETUP BASIS／設備設置單維護_晶片測試」已完成；WPP05「P_GOLDENMAP FILE MANAGEMENT／Golden MAP檔案管理」已完成公司端 DEV／規格／handoff；WPP02「P_WAFERMAP EXPORT／晶圓針測資料匯出」及 WPP04「P_PROBING LOG／晶圓針測紀錄查詢」均已完成 DEV／規格／handoff；WPP08「P_LOT COMP GEN／生產批自主產生元件」已完成 DEV／規格／handoff；WPP01–WPP08 CP 功能均已完成公司端交付。原始 FunctionOrder 未保存在可讀清冊，桌機受保護 Oracle profile 不存在；WPP02、WPP04、WPP08 依 FunctionKey 數值接續，日後有安全 profile 再核實實際排序。

補件狀態（2026-12-01）：WPP07 原生 MAP engine／File Service provider 呼叫鏈已依來源補入規格；WPP05–WPP07 共用 8 張 MAP／template 表已有 MESTEST Oracle DDL／metadata 及 PostgreSQL CREATE-only，見 `database/reference/mestest_wip_wpp07_bump_map_*`。WPP05 的 `TBL_PWIPGOLDENMAPFILELOG` 尚待 DDL／metadata；家用端負責比對目前 live PostgreSQL schema 並實作正式 API／檔案服務。

### SPC — 品質管理（順序 12）

分類：SPC管制 [SPC CONTROL]、SPC分析 [SPC ANALYSIS]、SPC報表 [SPC REPORT]、SPC異常單 [SPC ERF]、SPC檢測設備 [SPC INSPECTION MACHINE]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| SPCDATAEDIT | 計量資料修改權限 | 未掛入 MenuItem |  |  |  | 0 |
| SPCDATAEDITATT | 計數資料修改權限 | 未掛入 MenuItem |  |  |  | 0 |
| ATT-CHART | 計數型管制圖 | SPC分析 | frmQueryAttChart | SC_QueryAttChart.dll | SC212 | 0 |
| CHART ALL CAPABILITY | 製程能力報表 | SPC報表 | frmQueryChartAllCapability | SC_QueryChartAllCapability.dll | SC301 | 0 |
| CHART ALL CAPABILITY BY FACTOR | 製程能力報表_以要因查詢 | SPC報表 | frmQueryChartAllCapabilityByFactor | SC_QueryChartAllCapabilityByFactor.dll | SC311 | 0 |
| CHART LINE EDIT LOG | 管制線修改紀錄 | SPC分析 | frmChartLineEditLog | SC_ChartLineEditLog.dll | SC215 | 0 |
| CHART SIGNBOARD | 管制圖看板 | SPC分析 | frmQueryChartSignBoard | SC_QueryChartSignBoard.dll | SC205 | 0 |
| CONTROL CHART ANALYSIS | 管制圖分析 | SPC分析 | frmQueryBarControlChart | SC_QueryBarControlChart.dll | SC206 | 0 |
| CONTROL CHART ANALYSIS BY FACTOR | 管制圖分析_以要因查詢 | SPC分析 | frmQueryBarControlChartByFactor | SC_QueryBarControlChartByFactor.dll | SC214 | 0 |
| DATA EDIT LOG | 資料修改記錄 | SPC分析 | frmQueryDataEditLog | SC_QueryDataEditLog.dll | SC203 | 0 |
| FQC FORM | 終檢檢驗單 | SPC管制 | frmFQCForm | SC_FQCForm.dll | SC104 | 0 |
| IMPORT VAR MEASURE | 匯入計量檢測數據 | SPC管制 | frmImport_VarMeasureData | SC_Import_VarMeasureData.dll | SC107 | 0 |
| INCOMING QC FORM | 進料檢驗單 | SPC管制 | frmIncomingQCForm | SC_IncomingQCForm.dll | SC103 | 0 |
| INSP MACHINE PARAMETER SETUP | 品管項目檢測儀器對應 | SPC檢測設備 | frmInspMachineParameterSetup | SC_InspMachineParameterSetup.dll | SC501 | 0 |
| IPQC FORM | PQC 檢驗單 | SPC管制 | frmIPQCForm | SC_IPQCForm.dll | SC105 | 0 |
| IQC FORM FOR COMPONENT | 進料檢驗_元件 | SPC管制 | frmIncomingQCFormComponent | SC_IncomingQCFormComponent.dll | SC108 | 0 |
| LINE CHART ANALYSIS | 彙整分析圖 | SPC分析 | frmQueryLineBarChart | SC_QueryLineBarChart.dll | SC207 | 0 |
| LRR / PPM CHART | 拒收率 / 百萬不良數管制圖 | SPC分析 | frmQueryLRRandPPMChart | SC_QueryLRRandPPMChart.dll | SC211 | 0 |
| MONTHLY CHART REPORT | 管制圖月報表 | SPC報表 | frmQueryMnthVarChartRPT | SC_QueryMnthVarChartRPT.dll | SC303 | 0 |
| MONTHLY CHART REPORT BY FACTOR | 管制圖月報表_以要因查詢 | SPC報表 | frmQueryMnthVarChartRPTByFactor | SC_QueryMnthVarChartRPTByFactor.dll | SC312 | 0 |
| MONTHLY CHART REPORT CODE | 管制圖月報表編碼 | SPC報表 | frmMonthRPTCodeBasis | SC_MonthRPTCodeBasis.dll | SC302 | 0 |
| OQC FORM | 出貨檢驗單 | SPC管制 | frmOQCForm | SC_OQCForm.dll | SC106 | 0 |
| PARETO DIAGRAM | 柏拉圖分析 | SPC分析 | frmQueryPareto | SC_QueryPareto.dll | SC210 | 0 |
| PCHART SIGNBOARD | 不良率管制圖看板 | SPC分析 | frmQueryPChartSignBoard | SC_QueryPChartSignBoard.dll | SC209 | 0 |
| QCITEM BINDING HIS LOG | 品管項目綁定紀錄表 | SPC分析 | frmQcItemBindingHisLog | SC_QcItemBindingHisLog.dll | SC216 | 0 |
| SCATTER DIAGRAM | 散佈圖分析 | SPC分析 | frmQueryScatterChart | SC_QueryScatterChart.dll | SC208 | 0 |
| SPC COA | 出貨報告 | SPC分析 | frmSPC_COA | SC_COA.dll | SC213 | 0 |
| SPC DATA | SPC 資料維護 | SPC分析 | frmQueryData_THEIL_BU1 | SC_QueryData_THEIL_BU1.dll | SC201 | 0 |
| SPC DATA BY LOTNO | Lot 檢測資料 | SPC分析 | frmQueryDataByLotNo_THEIL_BU1 | SC_QueryDataByLotNo_THEIL_BU1.dll | SC202 | 0 |
| SPC ERF QUERY | SPC 異常單查詢 | SPC異常單 | frmSPC_ERFBasis | SC_ERFBasis.dll | SC402 | 0 |
| SPC ERF UNRELEASED | 未解除異常單 | SPC異常單 | frmSPC_ERFUnReleased | SC_ERFUnReleased.dll | SC401 | 0 |
| SPC ONLIE CONTROL | SPC 量測數據收集 | SPC管制 | frmSPCOnlineControl | SC_OnlineControl_THEIL_BU1.dll | SC101 | 0 |
| SPC ONLIE CONTROL CONTINUE | SPC 量測數據收集_計量連續 | SPC管制 | frmSPCOnlineControl_test | SC_OnlineControl_Test.dll | SC102 | 0 |
| XLS SOURCE FILE CONTROL | Excel匯出樣板 | SPC分析 | frmXlsSourceFileControl | SC_XlsSourceFileControl.dll | SC204 | 0 |

公司端復刻進度（2026-11-24）：SC101–SC108、SC201–SC216、SC301–SC303、SC311–SC312、SC401–SC402 已完成 DEV、WinForms／Service／Core 規格與家用端 handoff。SC101／SC102 共用計量執行表、SC103 `TBLSPCINCOMINGQCFORM`、SC104 `TBLSPCFQCFORM` 缺同版 Oracle DDL／metadata；SC105 主表沿用 repo WP201 reference、Map DDL／metadata 缺失；SC106 OQC Map 沿用 QC216 Oracle／PG CREATE reference，但 Header `TBLSPCOQCFORM` DDL／metadata／CREATE-only 缺失；SC107 的 `TBLSPCImportData` 只見於 Form 未呼叫的 `LoadSPCImportData`，缺 source DDL／metadata／CREATE-only；SC108 三張元件檢驗表、SC201 三張 WIP SPC 關聯表及 SC202 `TBLSPCAttDetailLogComponent` 缺同版 DDL／metadata，缺表未猜建。SC203 Attribute edit-log 有 PG CREATE-only reference；SC204／SC213 使用的 `TBLSPCXLSFILE` 缺 DDL／metadata／CREATE-only；SC206／SC207 `TBLSPCLIMIT` fallback 缺 DDL／metadata／CREATE-only；SC205–SC210 沿用既有 QC302／QC205／QC210／Attribute／Reason／Limit references。SC209 `TBLSPCATTVIOLATIONCONTENT`、SC210 `TBLSPCATTDETAILLOGSECTION`、SC211 VISERA 專用 `TBLSYSCALENDAR`、SC212 `TBLSPCATTCHARTLIMIT`，以及 SC213 `TBLSPCATTDETAILLOGCOMPONENT` 缺 Oracle DDL／metadata／PG CREATE-only；SC214 共用 QC302／QC205／QC210 references，無新增表；群組 Service／Core 未套用 QCItemNo／日期篩選，Factor SQL 需參數化及 allowlist。SC215 沿用 QC302 Basis／DetailLog references，日期由舊 Form 在重建歷程後嚴格篩選；舊 Core Customer 欄位檢查與 DDL 不符，歷程比較未按 SPCID 配對，無新增表。SC216 沿用 MTL QC Item table references；Core 父子 DataRelation 缺 ProductNo／ProductVersion，SQL 無上限且條件字串串接。SC301 沿用 QC302／QC205／QC210 references，無新增表；SC302 使用 `TBLSPCMONTHRPTCODE`，repo 缺 Oracle DDL／metadata／PostgreSQL CREATE-only，Core 使用五個欄位但不足以推導完整 schema；Core RawData 固定 Excluded=0，LotState 篩選可能不一致，Factor SQL 字串拼接、無上限且 timeout 6,000,000ms。SC303 沿用 QC302／QC205／QC210 references，`TBLSPCMONTHRPTCODE` 的 DDL／metadata 缺失；Core 同樣固定 Excluded=0，Factor 條件字串拼接且查詢無上限，Service timeout 6,000,000ms。SC401 共享 QC409／WP101／PRD／OP／MTL／Customer references；新增 `TBLWIPERFDISPOSITION` PostgreSQL CREATE-only，依既有 Oracle source DDL。Material/Vendor filter 舊 Service 漏傳，Lot Disposition 與 WP509 THEIL 客製版不同。SC402 沿用 ERF／Lot／8D references，沒有新增 schema；桌機未連 YMES PostgreSQL；下一個未完成 SPC FunctionKey 為 SC501。

最新補記（2026-11-24）：SC501「品管項目檢測儀器對應」已完成公司端 DEV／來源規格交接。SC501 僅將操作站對應寫入 `%LocalAppData%\iMESTech\InspMachineSetup.xml`；Web DEV 使用 localStorage／XML 預覽，沒有 MES 對應表或 CRUD Service。SPC 清冊目前所有 FunctionKey 均已交付；依總清冊順序接續 INV。

公司端復刻進度（2026-11-24）：INV 的 IV101「庫房工程群組」、IV102「庫房基本資料」、IV103「在製貨架基本資料」、IV201「原物料倉庫房資料」、IV202「開立進料單」、IV207「進料單記錄」、IV203「開立領料單」、IV208「領料單記錄」、IV205「開立預訂單」、IV210「預訂單記錄」、IV206「開立退料單」、IV211「退料單記錄」、IV302「開立退料單(WIP)」、IV303「退料單記錄(WIP)」及 IV304「退料單確認(WIP)」已完成公司端 DEV、WinForms／Service／Core 規格與家用端 handoff。IV202／IV205／IV206／IV302 是 State=0 單頭／明細維護；IV207／IV208／IV210／IV211／IV303 是唯讀查詢；IV203 是 State=0 草稿 CRUD，真正出庫確認仍在 IV201 Source=1；IV205 草稿不改 AllocateQty，預訂確認仍在 IV201；IV206 草稿不扣庫存，退料確認在 IV201 Source=3；IV302 草稿不扣庫存，WIP 退料確認由 IV304 Source=10 完成。IV304 會改動來源／目標 Raw／Semi 庫存與元件，Type 7 多目標分流及舊 Add Service 吞錯問題見規格。`TBLINVENGINEERGROUPBASIS`、`TBLINVInventoryBasis`、`TBLINVInventoryProperty`、`TBLINVSTOCKERBASIS`、`TBLINVRAWINVENTORY`、`TBLINVRAWINVENTORYLOC`、`TBLINVMATERIALINBASIS`、`TBLINVMATERIALINDETAIL`、`TBLINVMATERIALOUTBASIS`、`TBLINVMATERIALOUTDETAIL`、`TBLINVMATERIALOUTCOMPONENT`、`TBLINVRAWINVENTORYCOMPONENT`、`TBLINVPREORDERBASIS`、`TBLINVPREORDERDETAIL`、`TBLINVMATERIALRETURNBASIS`、`TBLINVMATERIALRETURNDETAIL`、`TBLINVMATERIALRETURNCOMPONENT`、`TBLINVMATERIALWIPRETURNBASIS`、`TBLINVMATERIALWIPRETURNDETAIL`、`TBLINVMTLWIPRETURNCOMP`、`TBLINVWIP_RAW_COMPONENT`、`TBLINVWIPINVENTORY_COMPONENT`、`TBLOEMOMTLSTATE_COMPONENT`、`TBLSPCINCOMINGQCFORM` 缺本版本可核實 DDL／metadata；桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。IV206／IV302／IV303 元件查詢、關聯與多段 Service 寫入，以及 IV304 的確認交易風險見模組規格。家用端先核 live schema；明細 API 必須限定父單號，IV203／IV206／IV302 明細、元件與 BookingFlag 寫入需單一交易，IV304 Source=10 需原子過帳、狀態與交易記錄；IV310「包裝拆並箱作業」與 IV501「成品庫庫房資料」均已完成 DEV／規格交接，分別沿用 WP601 與 WP201／WP605／QC409／PRD Bin references，沒有新增資料表；IV502「開立成品/半成品入庫單」已完成；IV503、IV212、IV204 均已完成；目前下一項為 IV209「庫存調整單記錄」。

公司端已完成 IV501「成品庫庫房資料」：以 `frmINVFGDInventory`／`frmINVFGDInConfirm`、`wsINV`／`wsWIP`／`wsSYS`／`clsInventory` 為來源，Vue DEV 支援成品庫查詢、Component／動態 Bin 明細及 Source=30 FGD In 假過帳。IV310 與 IV501 均有模組 MD 與家用端 handoff；IV502、IV503、IV212、IV204 也已完成；目前下一項為 IV209「庫存調整單記錄」。

最新補記（2026-11-24）：IV502「開立成品／半成品入庫單」已完成公司端 DEV、WinForms／Service／Core 規格與家用端 API handoff。單據新增、編輯、作廢只維護 Source=1 草稿及來源 BookingFlag；FGD 完整包裝限制與 SEMI 禁選包裝均已復刻，實際過帳仍由 IV501 Source=30 處理。FGD／SEMI 入庫表沿用 WP605／WP604，其他來源表沿用 WP201／603／101／215／601／PRD112 refs，無新增 DDL。IV503、IV212、IV204 已完成；下一項 IV209。

最新補記（2026-11-24）：IV503「成品入庫單記錄」已完成公司端 Vue DEV、WinForms／Service／Core 規格與家用端 handoff。查詢合併 FGD／SEMI 入庫 Basis，支援單號、庫房、State、CreateDate／InputDate 條件及選列 Lot／Component 明細；InputDate 在舊 Form 顯示為 ConfirmDate。FGD／SEMI DDL 沿用 WP605／WP604，無新增 DDL。家用端需核 live PostgreSQL 複合關聯鍵、限制空父單號查詢全表的舊 Core 風險，並實作參數化、有上限及分頁的唯讀 API。IV212 已接續完成。

最新補記（2026-12-01）：IV212「回溫回冰作業(膠)」已完成公司端 Vue DEV、WinForms／Service／Core 規格與家用端 API/schema handoff。回溫／回冰批次模擬核准類別、FROZENMIN、設備上料 QTY、REFROZENFLAG／次數限制；Raw 庫存沿用 WP201、膠材設定沿用 MTL master、設備狀態沿用 WP301 refs。舊 Core 以庫房／料號／批號更新，但 Raw PK 還含 LocatorNo；RawLog MESTEST DDL／metadata 已由受保護 Oracle profile 唯讀取得（`database/reference/mestest_wip_wp301_rawlog_*`）。家用端仍需比對 live schema，API 交易要用完整鍵。下一項仍依清冊為 IV209「庫存調整單記錄」。

最新補記（2026-11-25）：IV204「開立庫存調整單」已完成公司端 Vue DEV、WinForms／Service／Core 規格與家用端 API/schema handoff。IV204 只建立／維護 State=0 草稿，數量調帳或儲位調撥的實際庫存過帳由 IV201 Source=3 執行。`TBLINVMATERIALADJUSTBASIS`／Detail／Component、Raw Inventory／Raw Component、MaterialOut 的可核實 DDL／metadata 未在 repo 找到，桌機受保護 Oracle profile 缺失，未猜 CREATE SQL；`TBLINVLOCATORBASIS` 沿用既有 references。舊 Core 容量檢核只比第一筆 OrgQty 與整數 Capacity，Component 關聯／清除不完整；家用端須核 live schema、參數化並以原子交易重驗庫存及目的容量。目前下一項 IV209「庫存調整單記錄」。

最新補記（2026-11-25）：IV209「庫存調整單記錄」已完成公司端 Vue DEV 唯讀查詢、WinForms／Service／Core 規格與家用端 API handoff。支援調整單、庫房、State、CreateDate，以及以 `TBLINVTransactionLog.Source=3` TicketNo／CreateDate 定義的 INV Date；Basis.ConfirmDate 不是該日期條件。舊 Core 空父單號可回傳所有 Detail／Component，Component DataRelation 只用 MaterialNo；DEV 已限制父單號並以完整明細 key 顯示 Component。Adjustment Basis／Detail／Component 的同版 Oracle DDL／metadata 缺失，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL；TransactionLog 沿用 WP605 references。家用端先核 live PostgreSQL key，再實作具日期跨度、參數化、穩定排序及分頁上限的唯讀列表／父單號限定 Detail API；公司端目前掃描下一個尚未復刻且可取得原始碼的 INV 功能。

最新補記（2026-11-25）：IVB01「來料庫房管理」已完成 Industry Base WinForms／Service／Core 核對及 Vue DEV 三層庫存／Lot／Wafer Test Summary、來料匯入／刪除假互動。舊 Vendor AutoLoader 匯入會建立已確認 MaterialIn 並更新 Raw／Locator／Component／TestSummary；刪除會扣庫存及建立 State=2 MaterialReturn。舊 Core Component Join 與刪除未限制 LocatorNo，容量檢查只比匯入數且多列 Service 可能部分成功。Industry Base Component／MaterialIn／Return／Temp／動態 TestSummary 同版 Oracle DDL／metadata 缺失，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL；Raw／Locator references 沿用 IV201。家用端須先核 live PostgreSQL schema，採受限 upload→preview→commit、動態 Recipe allowlist、完整複合鍵與原子庫存／退料交易。WAFERBANK vendor DLL 未處理；下一項掃描其他尚未復刻且來源可用 INV 功能。

最新補記（2026-11-25）：IV301「在製品庫庫房資料」已完成 WinForms／Service／Core 核對、Vue DEV RAW／SEMI Lot／Component／Bin 四分頁及選列明細。庫存／Lot／Component／GoodBin／Material／Product 沿 WP201／WP101／QC409／MTL／PRD DDL references；`TBLINVINVENTORYBASIS`／`TBLSYSBIN` 同版 DDL／metadata 未找到，桌機 Oracle profile 不存在，未猜 CREATE SQL。舊查詢以 SQL 字串串接，日期起訖需同傳，GoodBin detail 僅按 LotNo；正式 API 須參數化、限量並以庫房／完整鍵限定父子查詢。詳 [IV301 規格](modules/INV/在製品庫房資料_IV301.md)；公司端接續掃描其餘 INV 功能。

最新補記（2026-11-25）：IV403「開立半成品出庫單」已完成 `frmINVSEMIOut`／BasisDef／DetailDef、Service 與 Core 核對及 DEV State=0 單頭／明細維護。出庫單三表 DDL／metadata 未有可信同版來源，桌機受保護 Oracle profile 不存在；共用 SEMI Inventory／Component 與 Lot State 沿 WP201／WP604／WP101 refs。舊 SQL 字串串接；MO 需用料／替代料、Component booking／庫存驗證需由正式 API 原子處理。IV403 只建草稿，實際確認／扣庫存在 IV401 的 `frmINVSEMIOutConfirm`。詳 [IV403 規格](modules/INV/開立半成品出庫單_IV403.md)。

最新補記（2026-11-25）：IV401「半成品庫庫房資料」已完成 `frmINVSEMIInventory`／Service／Core 核對及 DEV InventoryNo 查詢、Component 優先與 GoodBin fallback。SEMI Inventory／Component／GoodBin 沿 WP201／WP604／QC409，`TBLSYSBIN` 沿 PD102 logical DDL；InventoryBasis DDL／metadata 缺可信同版來源，桌機受保護 profile 不存在。舊 SQL 字串串接，GoodBin 僅用 LotNo，入／出庫確認屬 IV404／IV403 下游 Function。正式 API 須參數化、Inventory ACL、分頁上限及完整 Component key。詳 [IV401 規格](modules/INV/半成品庫庫房資料_IV401.md)。

前項補記（2026-11-25）：IV307「在製貨架歷程查詢」已完成 `frmIV_StockerHistory`／Service／Core 核對及 DEV 日期／Lot／Carrier／貨架查詢。歷程 `TBLINVSTOCKERDETAILLOG` 沿 WP902、Lot State 沿 WP101；Stocker Basis DDL／metadata 未有可信同版 reference，桌機受保護 profile 不存在。舊查詢可不帶條件查全表、字串串接且沒有上限；`LogGroupSerial` SQL 條件已註解，Lot State Join 僅用 LotNo。正式 API 須 ACL、參數化、日期上限／分頁與穩定排序，核對 Lot Join key。詳 [IV307 規格](modules/INV/在製貨架歷程查詢_IV307.md)。

前項補記（2026-11-25）：IV306「在製貨架查詢作業」已完成 `frmINVStockerState`／Service／Core 核對及 DEV 查詢／格位圖／IV305 導頁。State 沿 WP302；Stocker Basis／Detail DDL／metadata 缺同版可信 reference，桌機受保護 profile 不存在。舊查詢無條件時無上限拉全表，Lookup 從現況 distinct 而漏空貨架；正式 API 須有權限範圍、參數化、分頁及 Basis Detail＋State 空格位整合。詳 [IV306 規格](modules/INV/在製貨架查詢作業_IV306.md)。

### INV — 庫存管理（順序 13）

分類：庫房設定 [INV CONFIG]、原物料倉 [RAW INV]、在製品庫 [WIP INV]、半成品庫 [SEMI INV]、成品庫 [FGD INV]、報廢倉 [SCR INV]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| CUSRECEIVE | 收料 | 原物料倉 | frmIV_CUSReceive_THEIL | IV_CUSReceive_THEIL.dll |  | 0 |
| B_RAW WAFER RECEIVING | 來料庫房管理 | 原物料倉 | frmINVWaferReceiving | IV_B_WAFERRECEIVING.DLL | IVB01 | 0 |
| MATERIAL IN | 開立進料單 | 原物料倉 | frmINVMaterialIn | IV_MaterialIn.dll | IV202 | 0 |
| MATERIAL IN LOG | 進料單記錄 | 原物料倉 | frmINVMaterialInLog | IV_MaterialInLog.dll | IV207 | 0 |
| MATERIAL OUT | 開立領料單 | 原物料倉 | frmINVMaterialOut | IV_MaterialOut.dll | IV203 | 0 |
| MATERIAL OUT LOG | 領料單記錄 | 原物料倉 | frmINVMaterialOutLog | IV_MaterialOutLog.dll | IV208 | 0 |
| MATERIAL PREORDER | 開立預訂單 | 原物料倉 | frmINVPreOrder | IV_PreOrder.dll | IV205 | 0 |
| MATERIAL PREORDER LOG | 預訂單記錄 | 原物料倉 | frmINVPreOrderLog | IV_PreOrderLog.dll | IV210 | 0 |
| MATERIAL RETURN | 開立退料單 | 原物料倉 | frmINVMaterialReturn | IV_MaterialReturn.dll | IV206 | 0 |
| MATERIAL RETURN LOG | 退料單記錄 | 原物料倉 | frmINVMaterialReturnLog | IV_MaterialReturnLog.dll | IV211 | 0 |
| RAW INVENTORY | 原物料倉庫房資料 | 原物料倉 | frmINVRawInventory | IV_RawInventory.dll | IV201 | 0 |
| SCR INVENTORY | 報廢倉庫房資料 | 報廢倉 | frmINVSCRInventory | IV_SCRInventory.dll | IV601 | 0 |
| SCR PRODUCT IN | 不良品入庫 | 報廢倉 | frmINVSCRIn | IV_SCRIn.dll | IV602 | 0 |
| SEMI IN | 開立半成品進料單 | 半成品庫 | frmINVSEMIIn | IV_SEMIIn.dll | IV404 | 0 |
| SEMI IN LOG | 半成品進料單記錄 | 半成品庫 | frmINVSEMIInLog | IV_SEMIInLog.dll | IV407 | 0 |
| SEMI INVENTORY | 半成品庫庫房資料 | 半成品庫 | frmINVSEMIInventory | IV_SEMIInventory.dll | IV401 | 0 |
| SEMI OUT | 開立半成品出庫單 | 半成品庫 | frmINVSEMIOut | IV_SEMIOut.dll | IV403 | 0 |
| SEMI OUT LOG | 半成品出庫單記錄 | 半成品庫 | frmINVSEMIOutLog | IV_SEMIOutLog.dll | IV406 | 0 |
| SEMI PRODUCT IN | 開立半成品入庫單 | 半成品庫 | frmINVProductIn | IV_ProductIn.dll | IV402 | 0 |
| SEMI PRODUCT IN LOG | 成品/半成品入庫單紀錄 | 半成品庫 | frmINVProductInLog | IV_ProductInLog.dll | IV405 | 0 |
| STOCKER BASIS | 在製貨架基本資料 | 庫房設定 | frmINVStockerBasis | IV_StockerBasis.dll | IV103 | 0 |
| STOCKER HISTORY | 在製貨架歷程查詢 | 在製品庫 | frmIV_StockerHistory | IV_StockerHistory.dll | IV307 | 0 |
| STOCKER MANAGER | 在製貨架上下架作業 | 在製品庫 | frmStockManagement | IV_StockerManager.dll | IV305 | 0 |
| STOCKER STATE | 在製貨架查詢作業 | 在製品庫 | frmINVStockerState | IV_StockerState.dll | IV306 | 0 |
| WIP INVENTORY | 在製品庫庫房資料 | 在製品庫 | frmINVWIPInventory | IV_WIPInventory.dll | IV301 | 0 |
| WIP MATERIAL RETURN | 開立退料單(WIP) | 在製品庫 | frmINVMaterialWIPReturn | IV_MaterialWIPMOReturn.dll | IV302 | 0 |
| WIP MATERIAL RETURN LOG | 退料單記錄(WIP) | 在製品庫 | frmINVMaterialWIPReturnLog | IV_MaterialWIPReturnLog.dll | IV303 | 0 |
| WIP RETURN CONFIRM | 退料單確認(WIP) | 在製品庫 | frmINVWIPReturnConfirm | IV_WIPReturnConfirm.dll | IV304 | 0 |
| WIPINV MO PACKING COMBINE DISMANTLE | 包裝拆並箱作業 | 在製品庫 | frmINVMOPackingCombineDismantle | IV_MOPackingCombineDismantle.dll | IV310 | 0 |
| FGD INVENTORY | 成品庫庫房資料 | 成品庫 | frmINVFGDInventory | IV_FGDInventory.dll | IV501 | 0 |
| FGD PRODUCT IN | 開立成品/半成品入庫單 | 成品庫 | frmINVProductIn | IV_ProductIn.dll | IV502 | 0 |
| FGD PRODUCT IN LOG | 成品入庫單記錄 | 成品庫 | frmINVProductInLog | IV_ProductInLog.dll | IV503 | 0 |
| INV BASIS FOR INV | 庫房基本資料 | 庫房設定 | frmInventoryBasis | IV_InventoryBasis.dll | IV102 | 0 |
| INV ENGINEER GROUP | 庫房工程群組 | 庫房設定 | frmINVEngineerGroupBasis | IV_EngineerGroupBasis.dll | IV101 | 0 |
| INV_RAW_ACCLIMATION | 回溫回冰作業(膠) | 原物料倉 | frmINVRaw_Acclimation | IV_Inventory_Raw_Acclimation.dll | IV212 | 0 |
| MATERIAL ADJUST | 開立庫存調整單 | 原物料倉 | frmINVMaterialAdjust | IV_MaterialAdjust.dll | IV204 | 0 |
| MATERIAL ADJUST LOG | 庫存調整單記錄 | 原物料倉 | frmINVMaterialAdjustLog | IV_MaterialAdjustLog.dll | IV209 | 0 |
| WAFERBANK | 晶圓庫存 | 原物料倉 | frmIV_WaferBank_THEIL | IV_WaferBank_THEIL.dll |  | 0 |

### PM — 維修保養管理（順序 14）

分類：PM設定 [PM CONFIG]、設備PM設定 [EQP PM CONFIG]、保養工單 [PM WO]、設備維修 [EQP MAINTENANCE]、查詢 [PM QUERY]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| XX_PMACC_WOBASISRELEASE | PM_ACC保養工單下線 | 保養工單 | frmPMWORelease | PM_WORelease_THEIL.dll | PM099 | 0 |
| XX_PMACC_WOBASIS | PM_ACC保養工單開立 | 保養工單 | frmPMACCWoBasis_THEIL | PM_ACCWOBasis_THEIL.dll | PM099 | 0 |
| BREAKDOWN_REPAIRQUERY | 故障維修登錄查詢 | 查詢 | frmBreakDown_RepairQuery | PM_BreakDown_RepairQuery.dll | PM507 | 0 |
| EQP BREAKDOWN REGISTER | 設備故障登錄 | 設備維修 | frmEQPBreakDownRegister_THEIL_BU1 | PM_EQPBreakDownRegister_THEIL_BU1.dll | PM404 | 0 |
| EQP FIXED QUANTITY SETUP | 設備定量保養設定 | 設備PM設定 | frmFixedQuantitySetUp | PM_FixedQuantitySetUp.dll | PM203 | 0 |
| EQP FIXED TIME SETUP | 設備定次定時保養設定 | 設備PM設定 | frmFixedTimesSetUp | PM_FixedTimesSetUp.dll | PM204 | 0 |
| EQP REPAIR REGISTER | 設備修復登錄 | 設備維修 | frmEQPRepairRegister_THEIL_BU1 | PM_EQPRepairRegister_THEIL_BU1.dll | PM405 | 0 |
| EQPTYPE BREAKDOWN MAP | 設備與故障原因對應 | 設備維修 | frmEQPTypeBreakDownMap | PM_EQPTypeBreakDownMap.dll | PM403 | 0 |
| EQPTYPE SOP BASIS | 設備保養標準程序 | 設備PM設定 | frmEQPTypeSOPBasis | PM_EQPTypeSOPBasis.dll | PM201 | 0 |
| XX_PMACC_WOFINISH | PM_ACC保養工單結案 | 保養工單 | frmXXPMWoFinish | PM_WOFinish_THEIL_BU1.dll |  | 0 |
| FREQUENCY BASIS | 頻率基本資料 | PM設定 | frmFrequencyBasis | PM_FrequencyBasis.dll | PM101 | 0 |
| JOB TYPE | 工作形式設定 | PM設定 | frmJobType | PM_JobType.dll | PM106 | 0 |
| PM CALENDAR | 保養日曆設定 | 查詢 | frmPMPlanCalendar | PM_PlanCalendar.dll | PM502 | 0 |
| PM ITEM | 預防保養項目資料 | PM設定 | frmMaintenanceItem | PM_MaintenanceItem.dll | PM108 | 0 |
| PM MAINTENANCE QUERY | 設備保養計畫查詢 | 查詢 | frmPMMaintenancePlanQuery | PM_MaintenancePlanQuery.dll | PM501 | 0 |
| PM PERFORMANCE QUERY | 設備保養效率查詢 | 查詢 | frmPMPerformance | PM_Performance.dll | PM506 | 0 |
| PM PLAN CHANGE | 保養計劃變更 | 設備PM設定 | frmEQPMaintenancePlanAdjust | PM_EQPMaintenancePlanAdjust.dll | PM202 | 0 |
| PM PLAN HISTORY | 保養計劃歷史資料查詢 | 查詢 | frmEQPMaintenancePlanHistory | PM_EQPMaintenancePlanHistory.dll | PM503 | 0 |
| PM TYPE | 預防保養維護方式設定 | PM設定 | frmMaintenanceType | PM_MaintenanceType.dll | PM107 | 0 |
| PMBRAEKDOWN QUERY | 故障原因統計 | 查詢 | frmBreakDownQuery | PM_BreakDownQuery.dll | PM505 | 0 |
| PMWO BASIS | 開立保養工單 | 保養工單 | frmPMWoBasis | PM_WOBasis.dll | PM301 | 0 |
| PMWO COMPLETE | 保養工單完成與回報 | 保養工單 | frmPMWoFinish | PM_WOFinish_EQM_THEIL.dll | PM303 | 0 |
| PMWO HISTORY | 保養工單歷史資料查詢 | 查詢 | frmPMWoHistory | PM_WOHistory.dll | PM504 | 0 |
| PMWO RELEASE | 保養工單下線 | 保養工單 | frmPMWORelease | PM_WORelease_EQM_THEIL.dll | PM302 | 0 |
| REPAIR BASIS | 維修項目基本資料 | 設備維修 | frmRepairBasis | PM_RepairBasis.dll | PM402 | 0 |
| SOP BASIS | 標準作業程序 | PM設定 | frmSOPBasis | PM_SOPBasis.dll | PM109 | 0 |
| SUBSTITUTION BASIS | 備品基本資料 | PM設定 | frmSubstitutionBasis | PM_SubstitutionBasis.dll | PM104 | 0 |
| SUBSTITUTION GROUP | 備品群組資料 | PM設定 | frmSubstitutionGroup | PM_SubstitutionGroup.dll | PM105 | 0 |
| SUBSTITUTION TYPE BASIS | 備品類別資料 | PM設定 | frmSubstitutionType | PM_SubstitutionType.dll | PM103 | 0 |
| SUBSTITUTION VENDOR | 備品供應商基本資料 | PM設定 | frmSubstitutionVendor | PM_SubstitutionVendor.dll | PM102 | 0 |
| TOOL BASIS | 工具基本資料 | PM設定 | frmEQPToolBasis | EP_ToolBasis.dll | PM110 | 0 |
| BREAKDOWN BASIS | 故障原因基本資料 | 設備維修 | frmBreakDownBasis | PM_BreakDownBasis.dll | PM401 | 0 |
| PM_ACCPLAN | PM_ACCPLAN | 保養工單 | frmACCMaintenancePlan | PM_ACCMaintenancePlan_THEIL_BU1.dll | PM403 | 0 |
| PM_ACCPLANADJ | PM_ACCPLANADJ | 保養工單 | frmACCMaintenancePlanAdjust | PM_ACCMaintenancePlanAdjust_THEIL_BU1.dll |  | 0 |
| PM_ACCPLANSET | PM_ACCPLANSET | 保養工單 | frmACCMaintenancePlanSet_THEIL_BU1 | PM_ACCMaintenancePlanSet_THEIL_BU1.dll |  | 0 |
| PM_ACCSOP | PM_ACCSOP | 保養工單 | frmEQPTypeSOPBasis | PM_ACCTypeSOPBasis_THEIL_BU1.dll |  | 0 |
| PM_ACCSOPBATCH | PM_ACCSOPBATCH | 保養工單 | frmACCTypeSOPBatchCopy | PM_ACCTypeSOPBatchCopy_THEIL_BU1.dll |  | 0 |
| XX_PMCARRIERBATCHMAINTENANCE_THEIL | PM_載具批次保養 | 保養工單 | frmCarrierBatchMaintenance | PM_CarrierBatchMaintenance_THEIL_BU1.dll |  | 0 |
| XX_PMACCBATCHMAINTENANCE_THEIL | PM_ACC批次保養 | 保養工單 | frmACCBatchMaintenance | PM_ACCBatchMaintenance_THEIL_BU1.dll |  | 0 |
| XX_PMCARRIERRECYCLEGROUP_THEIL | PM_載具保養回收功能 | 保養工單 | frmCarrierRecycleGroup | PM_CarrierRecycleGroup_THEIL_BU1.dll |  | 0 |
| XX_PMACCRECYCLEGROUP_THEIL | PM_ACC保養回收功能 | 保養工單 | frmACCRecycleGroup | PM_ACCRecycleGroup_THEIL_BU1.dll |  | 0 |
| PM_JACK | PM_JACK | 保養工單 | frmPMWoFinish | PM_WOFinish_EQM_THEIL.dll |  | 0 |

### RPT — 報表管理（順序 15）

分類：報表設定 [RPT CONFIG]、看板 [BILL BOARD]、現況 [CURRENT STATE]、在製品 [WIP]、生產批 [LOT]、資源 [RESOURCE]、報表引擎 [REPORT ENGINEER]、異動查詢 [ADJUST QUERY]、芯片測試報表 [CP_REPORT]、行業包 [INDUSTRY]、指標樹 [KPI Tree]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| B_ELECTRICAL TEST DATA QUERY | 電性測試資料查詢 | 行業包 | frmElectricalTestDataQuery | RT_B_ElectricalTestData.dll | RTS01 | 0 |
| B_WAFER EDC NORMALITY CHART | Wafer電性數據常態分析圖 | 行業包 | frmWaferEDCNormalityChartQuery | RT_B_WaferEDCNormalityChart.dll | RTB02 | 0 |
| B_WAFER EDC RUUNING CHART | Wafer電性數據運行圖 | 行業包 | frmWaferEDCRunChartQuery | RT_B_WaferEDCRunningChart.dll | RTB01 | 0 |
| B_WAFER MAP TEST CHART | Wafer Map電性測試圖表 | 行業包 | frmWaferMAPTestChart | RT_B_WaferMAPTestChart.dll | RTB03 | 0 |
| BILLBOARD OPOUTPUT SUMMARY | 作業站時段產出看板 | 看板 | frmBillBoard_OPOutputSummary | RT_BillBoard_OPOutputSummary.dll | RT205 | 0 |
| BILLBOARD OPOUTPUT SUMMARY GAUGE | 作業站時段產出_良率儀表板 | 看板 | frmBillBoard_OPOutputSummary_Gauge | RT_BillBoard_OPOutputSummary_Gauge.dll | RT206 | 0 |
| BILLBOARD OPOUTPUT SUMMARY TRENDCHART | 作業站時段產出_趨勢圖 | 看板 | frmBillBoard_OPOutputSummary_TrendChart | RT_BillBoard_OPOutputSummary_TrendChart.dll | RT207 | 0 |
| BILLBOARD OPSTATE | 作業站現況看板 | 看板 | frmBillBoard_OPState | RT_BillBoard_OPState.dll | RT201 | 0 |
| BILLBOARD OPSTATE_PRDTYPE | 作業站現況看板_產品類別 | 看板 | frmBillBoard_OPState_PRDType | RT_BillBoard_OPState_PRDType.dll | RT202 | 0 |
| BILLBOARD OPSTATE_PRODUCTNO | 作業站現況看板_產品 | 看板 | frmBillBoard_OPState_ProductNo | RT_BillBoard_OPState_ProductNo.dll | RT203 | 0 |
| BILLBOARD TIME_STEP BASIS | 產出看板時段主檔 | 看板 | frmBillBoardTimeStepBasis | RT_BillBoardTimeStepBasis.dll | RT204 | 0 |
| COMP MATERIAL BY COMPONENT | 元件使用物料查詢 | 資源 | frmCont_CompMaterial_byComp | RT_Cont_CompMaterial_byComp.dll | RT603 | 0 |
| COMP MATERIAL BY MATERIAL | 物料用於元件查詢 | 資源 | frmCont_CompMaterial_byMaterial | RT_Cont_CompMaterial_byMaterial.dll | RT604 | 0 |
| CONFIRM LOT | 生產批狀態查詢 | 生產批 | frmLotState | RT_LotState.dll | RT501 | 0 |
| EQP DAILY REPORT | 設備稼動查詢 | 在製品 | frmEQPDailyReport | RT_EQPDailyReport.dll | RT410 | 0 |
| EQP DAILY UTILIZATION CHART | 每日設備稼動長條圖 | 在製品 | frmEQPDailyUtilizationChart | RT_EQPDailyUtilizationChart.dll | RT411 | 0 |
| EQP MTTR SUMMARY | 設備MTTR統計表 | 在製品 | frmEQP_MTTRSummary | RT_EQP_MTTRSummary.dll | RT412 | 0 |
| EQP MTTR SUMMARY BYMONTH | 設備MTTR統計表_以月份匯總 | 在製品 | frmEQP_MTTRSummary_byMonth | RT_EQP_MTTRSummary_byMonth.dll | RT413 | 0 |
| EQP OEE SUMMARY | 整體設備效率(OEE) | 在製品 | frmEQPOEESummary | RT_EQPOEESummary.dll | RT416 | 0 |
| EQP STATE STATISTICS | 設備狀態期間統計 | 在製品 | frmEQPStateStatistics | RT_EQPStateStatistics.dll | RT414 | 0 |
| ERFPARETO | 異常單柏拉圖分析 | 在製品 | frmERFPareto_Query | RT_ERFPareto_Query.dll | RT415 | 0 |
| ERPWORKREPORT CANCEL | 取消報工單_TipTop | 資源 | frmERPWorkReport_Cancel | RT_ERPWorkReport_Cancel.dll | RT609 | 0 |
| ERPWORKREPORT CANCEL_E10ICD | 取消報工單_E10ICD | 資源 | frmERPWorkReport_Cancel_E10ICD | RT_ERPWorkReport_Cancel_E10ICD.dll | RT611 | 0 |
| ERPWORKREPORT CANCEL_T100 | 取消報工單_T100 | 資源 | frmERPWorkReport_Cancel_T100 | RT_ERPWorkReport_Cancel_T100.dll | RT610 | 0 |
| GUM LOG QUERY | 膠類歷程資料查詢 | 資源 | frmGumLogQuery | RT_GumLogQuery.dll | RT612 | 0 |
| HOLD LOT | 異常生產批查詢 | 生產批 | frmLotState_Hold | RT_LotState_Hold.dll | RT502 | 0 |
| KPI Tree Basis | 指標樹基本資料設定 | 指標樹 | frmKPITreeBasis | RT_KPITreeBasis.dll | RT904 | 0 |
| KPI TREE LOG | 指標樹歷史資料查詢 | 指標樹 | frmKPITreeLog | RT_KPITreeLog.dll | RT906 | 0 |
| KPI Tree Query | 指標樹查詢 | 指標樹 | frmKPITreeQuery | RT_KPITreeQuery.dll | RT905 | 0 |
| LOT HISTORY | 生產批歷程及現況查詢 | 在製品 | frmRPTLotHistory | RT_LotHistory.dll | RT405 | 0 |
| LOT HISTORY DETAIL | 生產批歷程明細查詢 | 在製品 | frmLotLog_Report | RT_LotLog_Report.dll | RT404 | 0 |
| LOT HISTORY_FACTORY | 生產批跨廠區歷程明細查詢 | 在製品 | frmLotLog_Report_Factory | RT_LotLog_Report_Factory.dll | RT406 | 0 |
| LOT OP CONT ATTRIB ADJUSTLOG | 生產批作業站製程特性值調整記錄 | 異動查詢 | frmCont_Attrib_AdjustLogQuery | RT_Cont_Attrib_AdjustLogQuery.dll | RT801 | 0 |
| LOT RELEASE LOG | 生產批下線後歷程總表 | 在製品 | frmRPTLotReleaseLog | RT_LotReleaseLog.dll | RT417 | 0 |
| LOT RESOURCE SHARE | 生產批資源檢視(分攤) | 資源 | frmRPTLotResource_Share | RT_LotResource_Share.dll | RT608 | 0 |
| MATERIAL QUERY BY LOT | 生產批使用物料查詢 | 資源 | frmCont_Material_byLot | RT_Cont_Material_byLot.dll | RT601 | 0 |
| MATERIAL QUERY BY MATERIAL | 物料用於生產批查詢 | 資源 | frmCont_Material_byMaterial | RT_Cont_Material_byMaterial.dll | RT602 | 0 |
| MO OPRESOURCE QUERY | 工單作業站資源檢視 | 未掛入 MenuItem | frmRPT_Script | RT_Script.dll | RT902 | 0 |
| MO PACKING COMBINE DISMANTLE REPORT | 包裝拆並箱歷程查詢 | 現況 | frmRPT_MOPackingCombineDismantle | RT_MOPackingCombineDismantle.dll | RT310 | 0 |
| MO PACKING STATUS LOG REPORT | 包裝歷程查詢 | 現況 | frmRPT_MOPackingLog | RT_MOPackingLog.dll | RT309 | 0 |
| MO PACKING STATUS STATE REPORT | 包裝現況查詢 | 現況 | frmRPT_MOPackingState | RT_MOPackingState.dll | RT308 | 0 |
| MO RESOURCE QUERY | 工單耗用資源檢視 | 資源 | frmResourceQuery_byMO | RT_ResourceQuery_byMO.dll | RT605 | 0 |
| MO STATE REPORT | 工單現況資訊查詢 | 現況 | frmMOStateReport | RT_MOStateReport.dll | RT301 | 0 |
| ONLINE CYCLETIME | 產品生產週期查詢 | 報表引擎 | frmRPT_On_CycleTime | RT_On_CycleTime.dll | RT702 | 0 |
| ONLINE LOT STATE | 生產現況查詢 | 現況 | frmRPT_On_LotState | RT_On_LotState.dll | RT302 | 0 |
| ONLINE OP LOTQTY | 作業站生產現況查詢 | 現況 | frmRPT_On_OPLotQty | RT_On_OPLotQty.dll | RT303 | 0 |
| ONLINE PRD OP LOT | 產品作業站總批數查詢 | 報表引擎 | frmRPT_On_PRDOPLot | RT_On_PRDOPLot.dll | RT704 | 0 |
| ONLINE PRODUCTION | 產品產能查詢 | 報表引擎 | frmRPT_On_Production | RT_On_Production.dll | RT701 | 0 |
| ONLINE REASON TOP TEN | 十大不良原因查詢 | 報表引擎 | frmRPT_On_ReasonTopTen | RT_On_ReasonTopTen.dll | RT705 | 0 |
| ONLINE YIELD | 產品良率查詢 | 報表引擎 | frmRPT_On_Yield | RT_On_Yield.dll | RT703 | 0 |
| P_WAFER DEFECT CHART | 晶圓缺陷報表 | 芯片測試報表 | frmRPTWaferDefectChart | RT_P_RPTWaferDefectChart.dll | RTP03 | 0 |
| P_WAFER VISUALIZATION REPORT | 晶圓視覺化報表 | 芯片測試報表 | frmRPTWaferVisualReport | RT_P_RPTWaferMAP_VisualReport.dll | RTP02 | 0 |
| P_WAFERMAP REPORT | WaferMap 報表查詢 | 芯片測試報表 | frmRPTWaferMAPReport | RT_P_RPTWaferMAP_Report.dll | RTP01 | 0 |
| PLAN FINISH TIME | 預計完工查詢 | 資源 | frmPlanFinishTime_byLot | RT_PlanFinishTime_byLot.dll | RT607 | 0 |
| PRD WIP STATE AND YIELD REPORT | 產品作業站現況&良率報表 | 現況 | frmProductYieldAndWIPState | RT_ProductYieldAndWIPState.dll | RT306 | 0 |
| PRODUCT OPRESOURCE QUERY | 產品作業站資源檢視 | 未掛入 MenuItem | frmRPT_Script | RT_Script.dll | RT903 | 0 |
| PRODUCT OUTPUT MONTH | 產品入庫月報明細查詢 | 在製品 | frmProductOutput_Month | RT_ProductOutput_Month.dll | RT403 | 0 |
| PRODUCT YIELD | 產品良率查詢 | 在製品 | frmProductYield | RT_ProductYield.dll | RT402 | 0 |
| QC DAILY OUTPUT | 品管產量日報查詢 | 在製品 | frmQCDailyOutput | RT_QCDailyOutput.dll | RT408 | 0 |
| QC WEEKLY OUTPUT | 品管產量週報查詢 | 在製品 | frmQCWeeklyOutput | RT_QCWeeklyOutput.dll | RT409 | 0 |
| REPORT BASIS | 報表基本資料 | 報表設定 | frmReportBasis | RT_ReportBasis.dll | RT102 | 0 |
| REPORT MAP | 報表索引 | 報表引擎 | frmReportMap | RT_ReportMap.dll | RT708 | 0 |
| REPORT PRINCIPLE | 報表原則設定 | 報表設定 | frmReportPrinciple | RT_ReportPrinciple.dll | RT103 | 0 |
| RESOURCE QUERY | 生產批資源檢視 | 資源 | frmResourceQuery | RT_ResourceQuery.dll | RT606 | 0 |
| RPT REPORT GROUP | 報表群組基本資料 | 報表設定 | frmReportGroupBasis | RT_ReportGroupBasis.dll | RT101 | 0 |
| RULE LOG QUERY | 生產批執行法則查詢 | 生產批 | frmRT_RuleLogQuery | RT_RuleLogQuery.dll | RT504 | 0 |
| SCRIPT REPORT | 描述語言報表查詢 | 報表引擎 | frmRPT_Script | RT_Script.dll | RT706 | 0 |
| SPLIT MERGE DRAW | 分併批歷程圖 | 在製品 | frmSplitMerge_Draw | RT_SplitMerge_Draw.dll | RT407 | 0 |
| SUBSCRIPTION MANAGEMENT | 訂閱管理 | 報表引擎 | frmSubscriptionManagement | RT_SubscriptionManagement.dll | RT707 | 0 |
| USER DEFINED REPORT | 使用者定義報表 | 報表設定 | frmUserDefinedReport | RT_UserDefinedReport.dll | RT104 | 0 |
| WAIT LOT | 等待生產批查詢 | 生產批 | frmLotState_Wait | RT_LotState_Wait.dll | RT503 | 0 |
| WIP STAGE DAILY | 客戶產品作業站現況查詢 | 現況 | frmWIPStageDailyReport | RT_WIPStageDailyReport.dll | RT305 | 0 |
| WIP STATE | 產品作業站現況查詢 | 現況 | frmWIPStateReport | RT_WIPStateReport.dll | RT304 | 0 |
| YIELD REPORT | 產品作業站良率查詢 | 在製品 | frmYieldReport | RT_YieldReport.dll | RT401 | 0 |

公司端復刻進度（2026-12-02）：RT706「描述語言報表查詢」、RT707「訂閱管理」、RT708「報表索引」、RT902「工單作業站資源檢視」、RT903「產品作業站資源檢視」、AT101「排程設定」、AT102「排程歷史紀錄查詢」、ATB01「B2B排程設定」及 ATB02「B2B排程歷史紀錄查詢」均已完成來源核對、Vue DEV 互動、規格及家用端 handoff。RT706／RT902／RT903 共用 RPT 設定／查詢紀錄、RT707 訂閱表、RT708 三張索引表同版 Oracle DDL／metadata 缺件；RT902／RT903 專屬 ReportBasis／ScriptCondition／ReportScript／直接表設定列，以及 AT101 的 TBLMESAUTORUNJOB／TBLMESAUTORUNQUEUE、AT102 的 TBLMESAutoRunLog、ATB01 的 TBL_BB2BSCHEDULEJOB／TBL_BB2BSCHEDULEQUEUE、ATB02 的 TBL_BB2BTransactionLog／TBL_BB2BTransactionDataLog DDL／metadata 也缺件；桌機受保護 profile 不可用，未猜 CREATE。RT904–RT906 已完成；接著依 FunctionKey 清冊盤點下一個未完成項目。

### IEW — 預警管理（順序 16）

分類：警示設定 [ALERTCONFIG]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| ALERT NOTICE LOG | 查詢警示通知記錄 | 警示設定 | frmAlertNoticeLog | IW_AlertNoticeLog.dll | IW105 | 0 |
| ALERTBASIS | 警示資料設定 | 警示設定 | frmAlertBasis | IW_AlertBasis.dll | IW102 | 0 |
| ALERTEVENTBASIS | 警示事件設定 | 警示設定 | frmAlertEventBasis | IW_AlertEventBasis.dll | IW101 | 0 |
| ALERTEVENTLOG | 查詢警示觸發記錄 | 警示設定 | frmAlertEventLog | IW_AlertEventLog.dll | IW103 | 0 |
| ALERTEXECUTIONLOG | 查詢警示執行記錄 | 警示設定 | frmAlertExecutionLog | IW_AlertExecutionLog.dll | IW104 | 0 |

2026-12-02 復刻進度：IW101「警示事件設定」、IW102「警示資料設定」、IW103「查詢警示觸發記錄」、IW104「查詢警示執行記錄」及 IW105「查詢警示通知記錄」公司端 DEV／規格／家用端 API handoff 已完成，規格分別見 [`警示事件設定_IW101.md`](modules/IEW/警示事件設定_IW101.md)、[`警示資料設定_IW102.md`](modules/IEW/警示資料設定_IW102.md)、[`查詢警示觸發記錄_IW103.md`](modules/IEW/查詢警示觸發記錄_IW103.md)、[`查詢警示執行記錄_IW104.md`](modules/IEW/查詢警示執行記錄_IW104.md) 與 [`查詢警示通知記錄_IW105.md`](modules/IEW/查詢警示通知記錄_IW105.md)。IEW 分類已完成；USR 全部 FunctionKey 已交付公司端 DEV／規格／handoff，下一項為 SYS SS101「系統模組」。

### USR — 使用者管理（順序 17）

分類：使用者 [USER CONFIG]、部門 [DEPARTMENT]、代理人 [AGENT]

2026-12-02 復刻進度：UR101「使用者基本資料」、UR102「群組基本資料」、UR103「除外工時項目基本資料」、UR104「群組權限設定」、UR105「顯示群組使用者」及 UR106「變更密碼」已完成公司端 DEV／規格／家用端 handoff，規格見 [`使用者基本資料_UR101.md`](modules/USR/使用者基本資料_UR101.md)、[`群組基本資料_UR102.md`](modules/USR/群組基本資料_UR102.md)、[`除外工時項目基本資料_UR103.md`](modules/USR/除外工時項目基本資料_UR103.md)、[`群組權限設定_UR104.md`](modules/USR/群組權限設定_UR104.md)、[`顯示群組使用者_UR105.md`](modules/USR/顯示群組使用者_UR105.md) 與 [`變更密碼_UR106.md`](modules/USR/變更密碼_UR106.md)。UR102 群組主檔／一般權限、UR103 除外項目主檔及 UR104 三張群組權限表的同版原生 DDL 缺件；UR103 基礎 `clsUSRSecurity`、UR105 `objUSRSecurity.LoadUserGroup` 與 UR106 `objUSRSecurity.EditUserSecurity` 缺可讀 Core source。UR105 使用已有 source DDL 的 `TBLUSRUSERGROUP`，家用端記錄 `ymes_app` 無 table-level SELECT；UR106 不新增資料表，沿用 UR101 已記錄的 live 密碼欄 `varchar(255)`，家用端需核實部署版密碼驗證與安全策略。桌機未 live 查 Oracle／未連 PostgreSQL。UR301–UR304 已完成公司端 DEV／規格／handoff；UR304 Core 尚缺，All 空條件與代理方向待家用端確認。USR 清冊已交付，下一項 SYS SS101「系統模組」。

2026-12-02 補記：UR201「部門基本資料」已完成 Form／Service／Core 核對、Vue DEV 假資料、規格與家用端 handoff；沿用已存在的 MESTEST 14 欄 DDL／metadata，修正 CREATE-only 目標為 YMES。沒有新增 schema／migration，桌機未連 PostgreSQL。UR202–UR204 已接續完成；UR301 已完成，UR302 已完成，UR303 已完成，本分類下一個未完成項目為 UR304「代理人查詢」，詳 docs/modules/USR/部門基本資料_UR201.md。

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| AGENT DELETE | 取消使用者代理人 | 代理人 | frmUserAgentDel | UR_UserAgentDel.dll | UR302 | 0 |
| AGENT SET | 使用者代理人設定 | 代理人 | frmUserAgentSet | UR_UserAgentSet.dll | UR301 | 0 |
| CHANGE PASSWORD | 變更密碼 | 使用者 | frmChangePassword | UR_ChangePassword.dll | UR106 | 0 |
| DEPARTMENT BASIS | 部門基本資料 | 部門 | frmDepartmentBasis | UR_DepartmentBasis.dll | UR201 | 0 |
| GROUP BASIS | 群組基本資料 | 使用者 | frmGroupBasis_THEIL_BU1 | UR_GroupBasis_THEIL_BU1.dll | UR102 | 0 |
| GROUP PRIVILEGE | 群組權限設定 | 使用者 | frmGroupPrivilege | UR_GroupPrivilege.dll | UR104 | 0 |
| SHIFT BASIS | 班別基本資料 | 部門 | frmShiftBasis | UR_ShiftBasis.dll | UR202 | 0 |
| SHOW CURRENT AGENT | 代理現況查詢 | 代理人 | frmUserAgentCur | UR_UserAgentCur.dll | UR303 | 0 |
| SHOW GROUP USER | 顯示群組使用者 | 使用者 | frmUserGroupShow | UR_UserGroupShow.dll | UR105 | 0 |
| SHOW USER AGENT | 代理人查詢 | 代理人 | frmUserAgentShow | UR_UserAgentShow.dll | UR304 | 0 |
| SITE WORK TIME | 廠區工作日曆 | 部門 | frmWorkTime | UR_WorkTime.dll | UR204 | 0 |
| USER BASIS | 使用者基本資料 | 使用者 | frmUserSecurity | UR_UserSecurity.dll | UR101 | 0 |
| USER EXCEPTIONITEM | 除外工時項目基本資料 | 使用者 | frmUSRExceptionItem | UR_ExceptionItem.dll | UR103 | 0 |
| WORKTIME TEMPLATE | 工作日曆樣板 | 部門 | frmWorkTimeTemp | UR_WorkTimeTemp.dll | UR203 | 0 |

2026-12-02 補記：UR202「班別基本資料」已核對 Form／Designer、標準與 Customer Service（方法區段一致）、clsUSRDepartment／clsBasis_UPD／clsWorkTime，完成班別 CRUD／簽核／停用及 ShiftExceptionTime DEV 互動。repo 的 first-phase ShiftBasis 欄位是推測；家用端 catalog 已記錄既有 ShiftBasis 複合 PK 與 SELECT，完整欄位 metadata、ShiftExceptionTime／Exception Basis DDL 待家用端核對。桌機沒有受保護 Oracle profile，未查 MESTEST；未連 PostgreSQL／未做正式 API／schema。詳 docs/modules/USR/班別基本資料_UR202.md；UR203、UR204 已完成；UR301 已完成，UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

2026-12-02 補記：UR203「工作日曆樣板」已核對 Form／Def、標準／Customer Service、clsWorkTime／clsBasis_UPD 與 UR204 TemplateNo 使用；完成 DEV CRUD／簽核／刪除與跨午夜工時計算。repo 沒有 tblUSRWorkTimeTemplate 原生 DDL，桌機無受保護 Oracle profile，未 live 查 MESTEST／猜 CREATE。家用端需核 live 主表與 WorkTime 關聯。詳 docs/modules/USR/工作日曆樣板_UR203.md；UR204 已接續完成；UR301 已完成，UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

2026-12-02 補記：UR204「廠區工作日曆」已核對 Form／Copy Form、標準／Customer 六個 WorkTime Service 方法與 clsWorkTime，完成 DEV 月曆／樣板逐日套用／整月確認。`tblUSRWorkTime` DDL 不在 repo／D:\iMES，桌機無受保護 Oracle profile，未 live 查 MESTEST／猜 CREATE。家用端需唯讀核 YMES schema、Site ACL、模板 FK 與 Confirm 年月範圍；詳 docs/modules/USR/廠區工作日曆_UR204.md；UR301 已完成，UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

2026-12-02 補記：UR301「使用者代理人設定」已完成 `frmUserAgentSet`、標準／Customer `LoadUserSecurity`／`SetUserAgent` Service 核對與 Vue DEV。`objUSRSecurity.SetUserAgent` Core 缺件；`TBLUSRUSERGROUP` 是候選關聯但寫入方向尚未證實，需家用端取得同版 Core 後再核 YMES catalog／權限；桌機無 Oracle profile，未連 PostgreSQL。詳 `docs/modules/USR/使用者代理人設定_UR301.md`；UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

2026-12-02 補記：UR302「取消使用者代理人」已核對 Form／inline Designer、標準／Customer `DelUserAgent` 與 `LoadUserAgentJoinUserSecurity`；兩個 Service 方法本文逐行相同。完成全數／單一代理 DEV 清單與確認互動。標準 Core 兩個實作缺件；省略 Agent 時的刪除條件及關聯表寫入目標待家用端同版來源／live catalog 核實。詳 `docs/modules/USR/取消使用者代理人_UR302.md`；UR303 已完成，下一項 UR304「代理人查詢」。

2026-12-02 補記：UR303「代理現況查詢」已核對 `frmUserAgentCur`／inline Designer 與標準／Customer `LoadUserAgent` Service（方法逐行相同），完成目前使用者唯讀 Grid、精確 Find 與 DEV 合成資料。標準 Core 缺件，代理方向／期限過濾未知；未用 Oracle／未連 PostgreSQL。詳 `docs/modules/USR/代理現況查詢_UR303.md`；下一項 UR304「代理人查詢」。

### SYS — 系統管理（順序 18）

分類：模組 [MODULES]、參數 [PARAMETER]、工程設定 [ENG SETUP]、行業包 [INDUSTRY]、系統紀錄 [SYSTEM LOG]、工具 [TOOLS]、系统监控管理 [MONITOR BASIS]

2026-12-02 復刻進度：SS102「系統功能」已完成公司端 DEV／規格／家用端 handoff。核對標準 `frmSystemFunction`／Def、Standard／Customer `wsSYS` wrapper、標準 `clsSYSFunction`／`clsBasis_UPD`；沿用 repo `TBLSYSFUNCTION` source DDL 與 CREATE-only ref，未 live 查 Oracle。功能 CRUD／FunctionOrder、DataStamp、選單啟用／停用及 URL／DLL 路由風險待家用端依模組規格確認；未連 PostgreSQL／未做正式 API。SS103–SS105 已接續完成，下一項 SYS SS202「MES參數」。

2026-12-02 復刻進度：SS103「系統資料表」已完成公司端 DEV／規格／家用端 handoff。核對標準 `frmSystemTable`／Def／Map／MapSelect、Standard／Customer `wsSYS` wrappers 與 Standard `clsSYSFunction`；新增三頁籤 TableMap／TableDesc／FormDesc 合成互動、靜態 Diff Compare fixture、附件文字預覽及 Word 匯出預覽。Core 引用 `TBLSYSTABLEMAP`、`TBLSYSTABLEDESC`、`TBLSYSFORMDESC`，但 repo 無可信 DDL／CREATE-only refs，桌機沒有受保護 Oracle profile，未 live 查 MESTEST；不猜 CREATE。家用端先核 live schema／取得同版 DDL，再設計 API／必要 CREATE-only；公司端未連 PostgreSQL／未做正式 API。詳 `docs/modules/SYS/系統資料表_SS103.md`。SS104–SS105 已完成，下一項 SYS SS202「MES參數」。
2026-12-02 復刻進度：SS104「系統建模」已完成公司端 DEV／規格／家用端 handoff。核對標準 Flow Basis／Def／Draw／node Def、SYS／OP Service 與 SYS／Basis Core；完成流程主檔、圖形預覽及節點／連線／AND 群組編輯。`TBLSYSFLOWBASIS`／`TBLSYSFLOWNODEBASIS` first-phase 欄位註解為推測，`TBLSYSFLOWNODEXML_CLOB` 缺可信 DDL；桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。家用端先核 live schema／同版原生 metadata、保存交易與三語 XML copy。未連 PostgreSQL／未做正式 API。詳 `docs/modules/SYS/系統建模_SS104.md`。SS105 已完成，下一項 SYS SS202「MES參數」。
2026-12-02 復刻進度：SS105「系統物件對應表」已完成公司端 DEV／來源規格／家用端 handoff。核對 inline Form／Def、Standard Service、`clsSYSFunction`／`clsBasis_UPD` 與 runtime `clsObjectFile.LoadObjectFile`；完成 ObjectId 搜尋、三語描述、Add／Edit／多選 Delete／audit。`tblSYSObjectFile` 缺可信同版 DDL；桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。此表的 FileName／FormName 供舊 runtime 解析 DLL／起始 Form，Web 必須固定 route allowlist，禁止任意 assembly 載入。未連 PostgreSQL／未做正式 API。詳 `docs/modules/SYS/系統物件對應表_SS105.md`。下一項 SYS SS202「MES參數」。
2026-12-02 復刻進度：SS201「系統參數」已完成公司端 DEV／來源規格／家用端 handoff。核對 frmSYSParameterBasis、Standard wsSYS parameter batch／test methods 與 clsSYSParameter；完成 System Info／Privilege／SMTP／SMS／Password Rule 五頁籤、Apply／Confirm／Default、測試提示及 DEV audit。tblSYSParameter 無可信 DDL／CREATE-only；本機已知 Oracle attachments 不存在，未 live 查 MESTEST／未猜 CREATE。記錄 batch delete/insert、PasswordRule 先刪後批次重建、ParameterNo 單欄刪除、權限與機敏設定 API handoff；DEV 不讀密碼、不送郵件／簡訊，未連 PostgreSQL／未做正式 API。詳 docs/modules/SYS/系統參數_SS201.md。下一項 SYS SS202「MES參數」。
2026-12-02 復刻進度：SS101「系統模組」已完成公司端 DEV／規格／家用端 handoff。核對標準 `frmSYSModuleBasis`／Def、wsSYS CRUD／LoadModule 及 `clsSYSFunction`／`clsBasis_UPD`；沿用 repo `TBLSYSMODULE` 原生 DDL。舊 Core 重新編排全表 ModuleOrder 的 transaction／併發與刪除模組引用仍待家用端確認；未重新查 Oracle、未連 PostgreSQL。後續接續 SS102「系統功能」。

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| TESTDLLWIPLBL0610 | 測試 | 未掛入 MenuItem | frmNewFun | UR_NewFun.dll | SSC01 | 0 |
| MES PARAMETER | MES參數 | 參數 | frmMesParameter | SS_MesParameter.dll | SS202 | 0 |
| MO PROPERTY BASIS | 工單屬性設定 | 工程設定 | frmMOPropertyBasis | SS_MOPropertyBasis.dll | SS304 | 0 |
| MOTYPE BASIS | 工單類別設定 | 工程設定 | frmMOTypeBasis | SS_MOTypeBasis.dll | SS307 | 0 |
| PASSWORD ECODE BASE64 | BASE64 密碼編解譯 | 工具 | frmPasswordEncode_Base64 | SS_PasswordEncode_Base64.dll | SS512 | 0 |
| PHASE BASIS | 階段設定 | 工程設定 | frmPhaseBasis | SS_PhaseBasis.dll | SS301 | 0 |
| RO PROPERTY BASIS | 訂單屬性設定 | 工程設定 | frmROPropertyBasis | SS_ROPropertyBasis.dll | SS303 | 0 |
| SERIAL MAX ADJUST | 序號調整 | 工程設定 | frmSerialMaxAdjust | SS_SerialMaxAdjust.dll | SS311 | 0 |
| SERIAL RULE CONFIG | 序號規則設定 | 工程設定 | frmSerialRuleConfig_THEIL_BU1 | SS_SerialRuleConfig_THEIL_BU1.dll | SS309 | 0 |
| SERIAL SPLITLOT | 分批序號規則 | 工程設定 | frmSerialSplitLot | SS_SerialSplitLot.dll | SS310 | 0 |
| SYS FLOW | 系統建模 | 模組 | frmFlowBasis | SS_FlowBasis.dll | SS104 | 0 |
| SYS FUNCTION | 系統功能 | 模組 | frmSystemFunction | SS_SystemFunction.dll | SS102 | 0 |
| SYS FUNCTION CONTROL | 表單控制項設定 | 工具 | frmSYSFunctionControl | SS_FunctionControl.dll | SS510 | 0 |
| SYS MODULE | 系統模組 | 模組 | frmSYSModuleBasis | SS_ModuleBasis.dll | SS101 | 0 |
| SYS OBJECT FILE FORM | 系統物件對應表 | 模組 | frmObjectFileForm | SS_ObjectFileForm.dll | SS105 | 0 |
| SYS PARAMETER | 系統參數 | 參數 | frmSYSParameterBasis | SS_ParameterBasis.dll | SS201 | 0 |
| SYSTEM TABLE | 系統資料表 | 模組 | frmSystemTable | SS_SystemTable.dll | SS103 | 0 |
| UNIT BASIS | 單位設定 | 參數 | frmUnitBasis | SS_UnitBasis.dll | SS204 | 0 |
| YEAR BASIS | 年度定義 | 參數 | frmYearBasis | SS_YearBasis.dll | SS205 | 0 |
| INTEGRATED TESTING | 外部集成測試 | 工具 | frmIntegratedTesting | SS_IntegratedTesting.dll | SS513 | 0 |
| LOG OVERVIEW | 日誌總覽 | 系統紀錄 | frmSystemLogOverview | SS_SystemLogOverview.dll | SS404 | 0 |
| EAP_CHECKREQUEST | EAP查核規則設定 | 參數 | frmeapcheckrequest | SS_EAPCheckRequest.dll | SS206 | 0 |
| MONITOR NODE BASIS | 監控節點設定 | 系统监控管理 | frmMonitorNodeBasis | SS_MonitorNodeBasis.dll | SS601 | 0 |
| MONITOR Node LOG QUERY | 監控節點日誌查詢 | 系统监控管理 | frmMonitorNodelogQuery | SS_MonitorNodelogQuery.dll | SS604 | 0 |
| MONITOR SERVICE BASIS | 監控程序設定 | 系统监控管理 | frmMonitorServiceBasis | SS_MonitorServiceBasis.dll | SS602 | 0 |
| MONITOR Service LOG QUERY | 監控程序日誌查詢 | 系统监控管理 | frmMonitorServicelogQuery | SS_MonitorServicelogQuery.dll | SS603 | 0 |
| BIN BASIS | Bin基本資料 | 工程設定 | frmBinBasis | SS_BinBasis.dll | SS308 | 0 |
| BULLETIN | 網頁佈告欄 | 工具 | frmBulletin | SS_Bulletin.dll | SS509 | 0 |
| COMPONENT PROPERTY BASIS | 元件屬性設定 | 工程設定 | frmComponentPropertyBasis | SS_ComponentPropertyBasis.dll | SS306 | 0 |
| CONNECTIONMONITOR | 連線狀況 | 工具 | frmConnectionMonitor | SS_ConnectionMonitor.dll | SS508 | 0 |
| DATA ARCHIVE | 數據封存 | 工具 | frmDataArchive | SS_DataArchive.dll | SS511 | 0 |
| ELEMENT BASIS | 特性設定 | 工程設定 | frmElementBasis | SS_ElementBasis.dll | SS302 | 0 |
| ERP SETTING | 外部系統整合設定 | 參數 | frmERPSetting | SS_ERPSetting.dll | SS203 | 0 |
| ERP TRANSACTION LOG | 外部系統整合交易紀錄 | 系統紀錄 | frmERPTransactionLog | SS_ERPTransactionLog.dll | SS403 | 0 |
| ERROR LOG | 錯誤記錄 | 系統紀錄 | frmUserErrorLog | SS_UserErrorLog.dll | SS402 | 0 |
| EVENT LOG | 事件記錄 | 系統紀錄 | frmUserEventLog | SS_UserEventLog.dll | SS401 | 0 |
| ISSUE CHANGE | 更改簽核狀態 | 工具 | frmIssueStateChange | SS_IssueStateChange.dll | SS502 | 0 |
| ISSUE FORM | 簽核控制表單 | 工具 | frmIssueForm | SS_IssueForm.dll | SS503 | 0 |
| P_CP BIN BASIS | 晶圓針測等級基本資料 | 行業包 | frmSYSCPBinBasis | SS_P_CPBINBASIS.DLL | SSP02 | 0 |
| P_WAFER EXPORT CONFIG | 晶圓針測資料匯出設定 | 行業包 | frmWaferExportConfig | SS_P_WAFEREXPORT.DLL | SSP01 | 0 |
| P_WAFERMAP MERGE PARAMETER | 晶圓疊圖參數設定 | 行業包 | frmMergeMAPParameter | SS_P_WaferMAPMergeParameter.dll | SSP03 | 0 |
| B_AL FIELD CONVERT SETUP | Autoloader欄名轉換設定 | 行業包 | frmALFieldConvertBasis | SS_B_FIELDCONVERTBASIS.DLL | SSB02 | 0 |
| B_MO CHOOSE WAFER TABLE | 工單挑片資料來源維護表主檔 | 行業包 | frmMOChooseWaferTableBasis | SS_B_MOCHOOSEWAFERTABLEBASIS.dll | SSB03 | 0 |
| B_TEST RECIPE BASIS | 測試項目主檔 | 行業包 | frmTestRecipeBasis | SS_B_TESTRECIPEBASIS.DLL | SSB01 | 0 |
| B_TEST RECIPE BASIS_RAW DATA | 測試項目主檔_測試原始數據 | 行業包 | frmTestRecipeBasis_RawData | SS_B_TESTRECIPEBASIS_RAWDATA.DLL | SSB04 | 0 |
| LOT PROPERTY BASIS | 生產批屬性設定 | 工程設定 | frmLotPropertyBasis | SS_LotPropertyBasis.dll | SS305 | 0 |
| TESTEXEWIPLBL0610 | 測試 | 未掛入 MenuItem |  | WIPLBL0610.EXE |  | 0 |

### ISU — 簽核管理（順序 19）

分類：簽核設定 [ISSUE CONFIG]、簽核資料查詢 [ISSUE QUERY]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| ISSUE GROUP | 簽核群組資料 | 簽核設定 | frmIssueGroup | IU_IssueGroup.dll | IU101 | 0 |
| ISSUE JOB | 簽核工作定義 | 簽核設定 | frmIssueJob | IU_IssueJob.dll | IU102 | 0 |
| ISSUE JOB MAP | 簽核流程對應 | 簽核設定 | frmIssueJobMap | IU_IssueJobMap.dll | IU103 | 0 |
| ISSUE LIST | 簽核明細列表 | 簽核設定 | frmIssueStateDef | IU_IssueStateDef.dll | IU104 | 0 |
| ISSUE STATE | 簽核狀態查詢 | 簽核資料查詢 | frmIssueState | IU_IssueState.dll | IU201 | 0 |
| SHOW APPLICANT | 送簽者資料查詢 | 簽核資料查詢 | frmCreatorIssue | IU_CreatorIssue.dll | IU203 | 0 |
| SHOW ISSUE LOG | 簽核記錄查詢 | 簽核資料查詢 | frmIssueLog | IU_IssueLog.dll | IU202 | 0 |

### AUT — 自動執行（順序 20）

分類：AUTO RUN設定 [AUTORUN CONFIG]、B2B平台設定 [B2B CONFIG]

| FunctionNo | 功能名稱 | 分類 | FormName | ExecutionFile | FunctionKey | ExecutionMode |
| --- | --- | --- | --- | --- | --- | ---: |
| B_B2B SCHEDULE | B2B排程設定 | B2B平台設定 | frmB2BScheduleSet | AT_B_B2BSCHEDULE.DLL | ATB01 | 0 |
| B_B2B SCHEDULE HISTORY | B2B排程歷史紀錄查詢 | B2B平台設定 | frmB2BScheduleHistory | AT_B_B2BSCHEDULE_HISTORY.DLL | ATB02 | 0 |
| HISTORY | 排程歷史紀錄查詢 | AUTO RUN設定 | frmHistory | AT_History.dll | AT102 | 0 |
| SCHEDULESET | 排程設定 | AUTO RUN設定 | frmScheduleSet | AT_ScheduleSet.dll | AT101 | 0 |

## 公司端復刻追蹤補記（2026-12-01）

- WP602「包裝工單標籤補列印」已完成公司端 WinForms／Service／Core 核對、Vue DEV 假資料互動、規格及 home handoff；清冊原生 MenuItem 欄位維持「未掛入 MenuItem」，DEV 僅從 WP601 頁面導覽。兩張列印歷程表缺 Oracle DDL／metadata，因桌機 protected profile 不存在而記錄為待補，不猜 CREATE。
- WP611「不良品入庫至 TipTop ERP」已完成公司端 Form／Designer、TipTop Create／Undo、wsMES／clsWIP／clsINV 核對、Vue DEV、規格及家用端 handoff。三張 SCR inventory 表的 MESTEST DDL／metadata 已於 2026-12-01 唯讀補查並提供 CREATE-only handoff；原生清冊仍標示未掛入 MenuItem。
- WP612「工單退料至 TipTop ERP」已完成公司端 Form／Designer、TipTop Create、`wsMES`／`clsOE` 核對、Vue DEV、規格及家用端 handoff；`TBLOEMOMATERIALTOERPLOG` DDL／metadata 因桌機 protected profile 不存在而待補，未猜 CREATE-only。原生清冊仍標示未掛入 MenuItem。
- WP615「工單退料至 WorkFlow ERP」已完成主／重拋 Form／Designer、WorkFlow XMLAdapter、`wsMES`／`clsOE` 核對、Vue DEV、規格及家用端 handoff；`TBLOEMOMATERIALTOERPLOG`、`TBLERPReThrowTicket` DDL／metadata 因桌機 protected profile 不存在而待補，未猜 CREATE-only。原生清冊仍標示未掛入 MenuItem。
- WP617「工單退料至 T100 ERP」已完成公司端 Form／Designer、T100／`wsMES`／`clsOE` 核對、DEV 預覽、規格及兩端 handoff；`TBLOEMOMATERIALTOERPLOG` Oracle metadata 因桌機無受保護 profile 待補，未猜 CREATE-only。
- WP624「產品列印歷程查詢及補印作業」已完成公司端 Form／inline Designer、補印子 Form、`wsWIP`／`clsLot` 核對、DEV 頁及規格；`TBLWIPLABELPRINTLOG`／`TBLWIPLABELREPRINTLOG`／mapping DDL metadata 因桌機 protected Oracle profile 不存在而待可信來源，未猜 CREATE-only。
- WP625「物料列印歷程查詢及補印作業」已完成公司端 Form／inline Designer、補印 Form、`wsMTL`／`wsWIP`／`wsPRD` Service、`clsMTL`／`clsLot`／`clsWIP` Core 核對及 DEV handoff。歷程表 DDL／metadata 缺可信來源；既有 `TBLMTLLABELMAP`／`TBLPRDLABELBASIS` DDL references 不代表歷程表結構已確認。
- WP626「入庫至 TipTopICD ERP」已完成公司端 Form／Designer、TipTop Create／Undo、`wsMES`／`clsWIP`／`clsINV` 核對、Vue DEV、規格與 home handoff；FGD／Good Bin DDL／metadata 已於 2026-12-01 唯讀補查並提供 CREATE-only。Good Bin active Core 落點仍待家用端核實。
- WP627「不良品入庫至 TipTopICD ERP」已完成公司端專用 Form／Designer、TipTop Create／Undo、`wsMES`／`clsWIP`／`clsINV` 核對、Vue DEV、規格與 home handoff。Source 0/1/2 均有傳入；三張目的 SCR inventory 表 DDL／metadata 已唯讀補查並提供 CREATE-only；`TBLSYSBIN` 的 Bin mapping 仍待核實。
- WP628「取消入庫至 TipTopICD ERP」已完成公司端 Form／Designer、Service／Core 核對、Vue DEV 與家用端 handoff。清單未篩 ERP source、`OrgState` 逐步被覆寫、ERP 成功而 MES 回復失敗後留在 `State=-2` 等風險已記錄；`TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE` MESTEST metadata 已唯讀補查並交付 CREATE-only reference。
- 2026-12-01 Oracle 補件：以 Windows PowerShell 5.1＋ODP.NET 唯讀取得 `TBLINVFGDINBIN`、`TBLWIPGOODBINSTATE`、三張 `TBLINVSCRINVENTORY*` 的 DDL／欄位／約束／索引／trigger metadata；未讀業務資料列、未執行 Oracle DDL／DML。source DDL／metadata／CREATE-only handoff 見 `database/reference/mestest_wip_wp626_wp627_wp628_{source_ddl.sql,metadata.txt,create.sql}`。家用端先核 live PostgreSQL schema／migration，GoodBin 邏輯及 TBLSYSBIN mapping 仍待核。
- WP FunctionKey 盤點完成：清冊所有 WP 項目均已完成公司端 DEV／規格 handoff，或已記明原始來源／可信 DDL 的具體缺口；目前沒有下一個待復刻 WP 功能。未補到的 Oracle metadata 與正式 API/schema 仍分別待受保護 profile／家用端處理。
- 2026-12-02 RPT／WIP 接續：RT101、RT102、WPI05 已完成公司端 DEV 假資料與規格 handoff；WPI05 依指定 DLL IL 核對主要事件。擴大搜尋 hidden／ignored tree 後，指定 FT DLL 存在、`IC_CP_PKG` 有相似 Service／Core source，但未找到 `frmEQPAccessoryBasis` 與指定 IC_FT_PKG 原始碼；package 差異及完整搜尋範圍記於 WPI05 規格。WIP 清冊已完成。
- 2026-12-02 RT103「報表原則設定」：已核對本機 `frmReportPrinciple`／Def、`wsRPT` Service、`clsRPTBasis` Core；完成 Catch／Online／Script 分型的 Vue DEV 互動、規格與家用端 API/schema handoff。三張直接資料表 Oracle DDL／metadata 未在可信 repo refs 找到，桌機受保護 profile 不可用，未猜 CREATE。詳 [RT103 規格](modules/RPT/報表原則設定_RT103.md)。
- 2026-12-02 RT104「使用者定義報表」：已核對 `frmUserDefinedReport`／Designer、`ReportDesigner`、`wsRPT` 與 `clsReport`；完成 DEV 假資料報表清單、版面編輯與合成資料預覽，記錄 ActiveReports XML／資料來源執行邊界及 Reset 固定 Runcard XML 行為。`tblRPTReport` Oracle DDL／metadata 缺可信 refs，桌機受保護 profile 不可用，未猜 CREATE。詳 [RT104 規格](modules/RPT/使用者定義報表_RT104.md)；RT301、RT302 已接續完成。
- 2026-12-02 RT301「工單現況資訊查詢」：已核對 `frmMOStateReport`／Designer、`wsRPT.LoadMOCompleteState*`、`clsReport.LoadMOCompleteState*`；完成 DEV 日期／篩選、工單摘要與未完工批明細互動，記錄 ProductVersion 未由 Form 傳入與舊 Core SQL 字串拼接。直接表已有 Oracle source DDL／CREATE-only repo refs，桌機無 protected Oracle attachment，未 live recheck；詳 [RT301 規格](modules/RPT/工單現況資訊查詢_RT301.md)。RT302、RT303 已接續完成。
- 2026-12-02 RT302「生產現況查詢」：已核對 inline `frmRPT_On_LotState`／Designer、`wsReportEngine.Query`、`clsRPTBasis`、`clsOnlineFunction.funRPTLotState`；完成 Vue DEV 篩選、RO 多選、父批／元件展開、Lot Log 與 Property 摘要。Core 依報表設定動態欄位，查詢 MO／Lot／Product 與 Component State，固定限定在製 Status；核心表 Oracle／PostgreSQL CREATE-only refs 已存在。報表 Basis／Principle／VisibleField／TableCondition 同版 Oracle DDL／metadata 未在 refs 找到，桌機 protected profile 不存在，未猜 CREATE；詳 [RT302 規格](modules/RPT/生產現況查詢_RT302.md)。RT303 已接續完成。
- 2026-12-02 RT303「作業站生產現況查詢」：已核對 inline `frmRPT_On_OPLotQty`／Designer、`wsReportEngine.Query`、`clsOnlineFunction.funRPTOPLotQty`；完成 Vue DEV 查詢、Lookup、RO／Item 配對驗證、WIP 日期及動態 OP 欄。Core 逐 Lot State 回傳目前 OP CurQty，限定 Status 0／1／2／3／4／31／5；既有 WP101、Product Basis、OP Basis source DDL refs 可沿用。報表設定表與 `TBLSYSPARAMETER` 同版 Oracle metadata 未補查，桌機無受保護 Oracle profile，未猜 DDL；詳 [RT303 規格](modules/RPT/作業站生產現況查詢_RT303.md)。RT304 已接續完成。
- 2026-12-02 RT304「產品作業站現況查詢」：已核對主 Form／Designer、Detail／Out Form、`wsRPT.LoadWipStateReport*`、`clsReport.LoadWipStateReport*`；完成 DEV 動態產品矩陣、四種指標、日期／狀態／HotLot／Lookup 互動及 WIP／Move 明細。Core WIP 含 LotState 11／12 SEMI 庫存數，Move 依區間 EndTime 與 log Success；CUMWIP 反向累加有 Integer 轉型，總計列 CUMWIP 為 0。沿用 WP101／WP201 dependency／OE／OP DDL；`TBLWIPCONT_EQUIPMENT` DDL／metadata 缺失，桌機無 Oracle profile，未猜 CREATE；詳 [RT304 規格](modules/RPT/產品作業站現況查詢_RT304.md)。RT305 已接續完成。
- 2026-12-02 RT305「客戶產品作業站現況查詢」：已核對 inline `frmWIPStageDailyReport`／Designer、`wsRPT.LoadWipStageDailyReport`、`clsReport.LoadWipStageDailyReport`；完成 DEV PS／客戶／產品／RO／MO／BaseLot／Status／HotLot 查詢、動態 OP 矩陣、Hold 子集合、客戶小計及總計。主表沿用 WP101、Product、OP、Customer、RO、PRS refs；EnterpriseNo 的 `TBLSYSPARAMETER` 沿用 WP208 source DDL／metadata，未重複 CREATE。未連 DB／做 API schema／build／test／browser；詳 [RT305 規格](modules/RPT/客戶產品作業站現況查詢_RT305.md)。RT306 已接續完成。
- 2026-12-02 RT306「產品作業站現況&良率報表」：已核對 Form／Designer、RPT Service 主查詢／明細及 Core；完成 DEV 查詢、產品×OP 彙總、小計、WIP／Input／Good／Yield 圖與唯讀合成明細。沿用 WP101／WP201／WP603、Product、OP、Customer、PRS、QC Reason source DDL refs；WP201 LotLog ref 含 I_FAILBINQTY，未新增 CREATE。記錄 YieldContainDefect、產出 OP filter 未套用、全體 OP InputQty 累加錯誤及 Form 明細 LotNo tag 問題；桌機無 Oracle profile，未 live metadata query。未連 PostgreSQL／做正式 API/schema／build／test／browser；詳 [RT306 規格](modules/RPT/產品作業站現況良率報表_RT306.md)。RT308 已接續完成。
- 2026-12-02 RT308「包裝現況查詢」：已核對 inline `frmRPT_MOPackingState`／Designer、`LoadMOPackingLevel`／兩個 `LoadMOPackingStateBy*` Service／Core；完成 DEV 批號模式、指定包裝層級模式、規則層級 lookup 與展開／收合樹。`TBLINVPACKSTATE`／`TBLINVPACKLOG` 沿 WP601 source DDL／metadata；Packing Rule Map artifact 註明 GET_DDL ORA-03135、依 dictionary 邏輯重建，未冒稱 live 驗證。批號 mode 用 CreateDate、包裝 mode 用 ReviseDate，包含端點；Cur_PackQty 為 distinct 直接子節點、Cur_PackLotQty 加總 PkgQty。桌機無 Oracle profile，未 live query；未連 PostgreSQL／做正式 API/schema／build／test／browser；詳 [RT308 規格](modules/RPT/包裝現況查詢_RT308.md)。RT309 已接續完成。
- 2026-12-02 RT309「包裝歷程查詢」：已核對 inline `frmRPT_MOPackingLog`／Designer、`LoadMOPackingLevel`／`LoadMOPackingLogByLotNo`／`LoadMOPackingLogByPackingNo` Service／Core；完成 DEV 事件樹預覽。沿用 WP601 `TBLINVPACKLOG` DDL／metadata；兩種 mode 均按 `CreateDate` 含端點篩選，事件節點按包裝號、EventAction、Creator、CreateDate 分組，Cur_PackQty 統計 distinct 子節點、Cur_PackLotQty 加總 PkgQty。桌機無 Oracle profile，未 live query；未連 PostgreSQL／做正式 API/schema／build／test／browser；詳 [RT309 規格](modules/RPT/包裝歷程查詢_RT309.md)。公司端下一步依使用者提醒，重新追查 WPI05 原始 Form／Service／Core。

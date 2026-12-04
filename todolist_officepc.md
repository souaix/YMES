# 公司端待辦

## 2026-12-04 最新架構：公司使用本機 Fake／合成 API

- [ ] 使用者已改為家用電腦本機分開執行 YMES Web／API，家用 API 經家用 SSH tunnel 連遠端 YMES PostgreSQL；遠端 YMES 三個運行中及 16 個歷史／QA 容器與 305 個專屬映像 tag 已移除，HTTPS `/YMES`、`/ymes` 為 404，PostgreSQL 及抽查的其他網站正常；391 張 YMES 表、附件／金鑰 volume、`.env` 和 DB 備份保留，`releases`／`checkpoints` 因含未辨識資料或設定保留。家用本機 Web 曾於 `18749` 啟動，但本機 API、tunnel 與真 DB 的連線尚未接通驗證。
- 2026-12-04 當次觀察：本機 Web 在 `18749` 執行、SSH tunnel 在 `127.0.0.1:15432` 與 `::1:15432` 監聽（PID 6028）；PostgreSQL SSLRequest 收到單位元組回應，僅確認協定端點可達，未送認證或讀寫資料。啟動完整本機 API 並連接可寫遠端 DB 遭自動審查拒絕，理由為真交易測試尚未完成、可能變更正式資料；API 未啟動，真實登入／交易未驗。port 和 PID 隨重啟可能改變。

- [ ] 公司電腦不能連家用 YMES PostgreSQL 或 SSH，不再假設遠端 YMES API 可用。請以本機 Web 搭配明確標示的 Development Fake API／頁面合成資料開發 UI、選單與按鈕，維持 `/YMES`／`/YMES/API` 契約；Fake 並非完整 API，未提供的功能如實標示。需要資料庫/API 的交接放入家用待辦。
- [ ] 公司端原生 MES Oracle 是來源資料庫，可在本機受保護設定可用時唯讀 DDL、metadata 與規則；不等同家用 PostgreSQL 復刻資料庫。GitHub 持續正常合併公司與家用提交，不覆蓋任何一端未完成工作。

## 2026-12-04 前端完整建置與 GitHub Actions 阻礙

- [ ] 家用端 RT706／RT707 候選 `codex/rt707-integration-20261204` 目前公開分支仍為 `80e2a40e73b30129c3c7500ec94ebf5b1f35b8b8`；SS510 候選為 `codex/ss510-unload-20261204` 的 `eec9faa750bb5bb121612a807a33c44e8a98c097`。兩者的完整 `npm run build` 均尚未通過驗證，原生離頁提示亦仍待測，勿合入 main。
- [ ] 經檢查 main 與上述兩個候選的 Git tree 均沒有 npm、pnpm 或 yarn lockfile；先前「依鎖定檔」的指示在目前版本不可執行，`npm ci` 也不能直接執行。`web/package.json` 有固定直接依賴版本，但傳遞依賴未鎖定；若先使用 `npm install --no-audit --no-fund` 後執行 `npm run build`，請記錄 Node/npm 版本、安裝解析結果及完整日誌，勿稱該結果可完整重現。若建立鎖檔，須先在隔離版本核對並交接後才能使用 `npm ci`。
- [ ] 家用端已在 `D:\YMes\.tools\home-rt707-integration-20261204` 備妥只含候選流程的本機提交 `d59dfd7333bc9599ba7ba5183d4ec7db5efb23d2`：GitHub 標準 Ubuntu runner、Node 22.19.0、唯讀 contents、不用 secrets／資料庫，執行原始完整 build。推送該流程遭 GitHub 拒絕，原因是現有 Personal Access Token 缺少 `workflow` 權限；提交未推送、Actions **未執行**、也沒有 CI 建置結果。未嘗試變更或繞過該權限。公司端若可用現有開發環境，請先按上述版本於隔離工作樹執行完整 build，保留現有 App／工作內容並回報實際命令與結果。

## 2026-12-04 SS510 DEV 草稿離頁候選建置與瀏覽器驗證

- [ ] 家用端已推送獨立候選分支 `codex/ss510-unload-20261204`，提交 `eec9faa750bb5bb121612a807a33c44e8a98c097`。請在公司端記憶體充足環境取得該候選，依上方無 lockfile 的交接安裝相依後執行完整 `npm run build`；回報實際命令、Node.js／npm 版本及結果。完整建置通過前勿合入 `main`，並保留公司端既有 App 和開發成果。
- [ ] 請在支援的實際瀏覽器與 App DEV 預覽操作確認：修改 SS510 草稿後重新整理或關閉分頁時是否顯示瀏覽器原生離頁提示；取消後草稿是否保留；乾淨、還原、頁面記憶體儲存以及切身分／停用 DEV 後是否不再提示。回報瀏覽器／版本及逐項結果。提示依瀏覽器互動與平台而異，DEV 記憶體儲存不會跨重新整理保留；不要用正式密碼或資料。
- [ ] 家用 app-browser 已以真 DEV 元件與合成事件驗證上述 dirty／clean／切身分／卸載狀態，尚未驗瀏覽器原生提示或真 App wrapper；不代表正式 API／ACL、資料庫或部署已完成。

## 2026-12-04 RT706／RT707 家用整合候選建置協助

- [ ] 家用端已將 RT706／RT707 整合候選推至獨立分支 `codex/rt707-integration-20261204`，最新提交為 `80e2a40e73b30129c3c7500ec94ebf5b1f35b8b8`，包含先前 RT707 候選 `e3f9b85ad851c0b37b336e6e7e29f147413a3e60` 及 RT706 報表路由查詢參數同步修正。兩項已做合成驗證，完整建置仍待執行。
- [ ] 請在公司端記憶體較充足的環境取得上述候選，依上方無 lockfile 的交接安裝相依套件，並執行完整 `npm run build`。
- [ ] 請回報實際執行的完整命令、Node.js／npm 版本及建置結果；若失敗，請保留錯誤訊息與執行環境資訊供家用端排查。
- [ ] 請保留公司端現有開發成果，不要覆蓋 `App`；未通過完整建置的候選不要提交至 `main`。

## 2026-12-04 PM_ACCSOPBATCH XML 大小寫來源補查

- [ ] 本機 Form 專案 import 的 `COM_Kit.clsKit` 可見 source 保留小寫子節點，wrapper 轉小寫；同機 x86 Debug `COM_Kit.dll` 的純 formatter 以合成資料產生 `<eqpsop><value><pmeqpsopno>...`。Service 只找 `accsop`，且對每筆找大小寫敏感的 `PMEQPSOPNo`；僅修正外層仍會走 `0000-200001`。16 項 [離線合成檢查](tests/isolated/pm_accsopbatch_xml/README.md)通過。
- [ ] 空表不進 Core 逐列迴圈，但先連線且後有 EventLog，不能保證整體成功。專案引用的 Customer Production MESClient `COM_Kit` 在本機缺失，測試使用 STD x86 Debug DLL 並固定 fingerprints；實際部署 DLL／InvokeSrv、連線、EventLog、交易／rollback／partial success 仍待核。未呼叫 Form、Service、Core 或 DB；詳 [PM_ACCSOPBATCH 規格](docs/modules/PM/PM_ACC%20SOP%20批次複製_PM_ACCSOPBATCH.md)。

## 2026-12-04 保養／報工／指標共用表補查

- [ ] 唯讀 MESTEST 結構字典取得以下 20 表原生 TABLE DDL、欄位、約束、索引、trigger 與來源字元集；`TBLEKBKPILOG` 無可見 index，其餘各 1 個並取得 INDEX DDL，均無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 備品／保養：[TBLPMSUBSTITUTIONVENDOR](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONVENDOR_metadata.json)、[TBLPMSUBSTITUTIONVENCONTACTOR](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONVENCONTACTOR_metadata.json)、[TBLPMSUBSTITUTIONTYPE](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONTYPE_metadata.json)、[TBLPMSUBSTITUTIONBASIS](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONBASIS_metadata.json)、[TBLPMJOBTYPEBASIS](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMJOBTYPEBASIS_metadata.json)、[TBLPMMAINTENANCETYPEBASIS](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMMAINTENANCETYPEBASIS_metadata.json)、[TBLPMMAINTENANCEITEMBASIS](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMMAINTENANCEITEMBASIS_metadata.json)、[TBLPMTOOLUSEDDETAIL](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMTOOLUSEDDETAIL_metadata.json)、[TBLPMSUBSTITUTIONUSEDDETAIL](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONUSEDDETAIL_metadata.json)、[TBLPMSOPDETAIL](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSOPDETAIL_metadata.json)。
- 報工：[TBLERPWORKRPT_DETAIL_EAI](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLERPWORKRPT_DETAIL_EAI_metadata.json)、[TBLERPWORKRPT_DETAIL_E10ICD](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLERPWORKRPT_DETAIL_E10ICD_metadata.json)。
- 指標樹：[TBLEKBBASIS](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBBASIS_metadata.json)、[TBLEKBDETAIL](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBDETAIL_metadata.json)、[TBLEKBKPIDETAIL](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBKPIDETAIL_metadata.json)、[TBLEKBLIMITEDETAIL](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBLIMITEDETAIL_metadata.json)、[TBLEKBREPORTMARKETINDEX](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBREPORTMARKETINDEX_metadata.json)、[TBLEKBKPILOG](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBKPILOG_metadata.json)。
- 系統參數 SQL 設定：[TBLSYSMESPARAMETERSQLCMD](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLSYSMESPARAMETERSQLCMD_metadata.json)、[TBLSYSMESPARAMETERSQLCMDMAP](database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLSYSMESPARAMETERSQLCMDMAP_metadata.json)。
- [ ] 程式 SQL 可證實名稱，MESTEST 快照不證明實際部署版本及資料庫連線同源；報工 ERP／Job 的實際連線、SS202 SQL 設定執行的身份與管制、功能授權及交易契約仍待核。家用端先核 catalog／migration／owner／權限，不直接執行 Oracle DDL或猜建。`TBLMESAUTORUNJOB` 已於前批交付，不重索。


## 2026-12-04 IW105 通知記錄參數綁定來源補查

- [ ] 本機 IEW Worker 第八 placeholder 為 `:p58`，實際參數名為 `p8`；同機 `data_access_service.dll` 6.0.0.0 受檢 helper IL 按序加入參數，Oracle factory／ODP 4.122.1.0 在未開啟連線時量得 `BindByName=False`。MSSQL 合成 SQL 逐參數替換後留下 `@p58`，但參數清單無 p58。17 項 [離線合成檢查](tests/isolated/iw105-bind-source/README.md)通過，依賴記錄的本機來源／DLL SHA；未連 DB，未執行 SQL、Worker 或通知。
- [ ] 實際部署版本、設定、參數模式及真實資料庫寫入／交易結果仍待核，不能宣稱 Oracle 一定成功或 MSSQL 一定失敗；詳 [IW105 規格](docs/modules/IEW/查詢警示通知記錄_IW105.md)。

## 2026-12-04 多模組共用表追加補查

- [ ] 唯讀 MESTEST 結構字典再取得 15 表的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集；`TBLWIPCONT_QCITEM` 有 2 個可見 index，其餘各 1 個，均無可見 trigger／FK。未讀業務資料、未執行 DDL／DML或連 PostgreSQL。
- SPC／品檢：[TBLWIPCONT_QCITEM](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_QCITEM_metadata.json)、[TBLWIPCONT_SAMPLECOMPONENT](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_SAMPLECOMPONENT_metadata.json)、[TBLWIPCONT_DEFECTCODE](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_DEFECTCODE_metadata.json)、[TBLSPCIQCFORMCOMPONENT](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIQCFORMCOMPONENT_metadata.json)、[TBLSPCIQCFORMCOMPQCITEMMAP](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIQCFORMCOMPQCITEMMAP_metadata.json)、[TBLSPCIQCCOMPONENT](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIQCCOMPONENT_metadata.json)、[TBLSPCIPQCFORMQCITEMMAP](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIPQCFORMQCITEMMAP_metadata.json)。
- 設備／系統：[TBLEMSVIOLATESTATUSCHANGE](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLEMSVIOLATESTATUSCHANGE_metadata.json)、[TBLEMSVIOLATESTATUSLOG](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLEMSVIOLATESTATUSLOG_metadata.json)、[TBLSYSFLOWNODEXML_CLOB](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSYSFLOWNODEXML_CLOB_metadata.json)。
- 報表／報工：[TBLRPTREPORTMAP_TARGET](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTREPORTMAP_TARGET_metadata.json)、[TBLRPTREPORTMAP_METHOD](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTREPORTMAP_METHOD_metadata.json)、[TBLERPWORKRPT_SUMMARY](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLERPWORKRPT_SUMMARY_metadata.json)、[TBLERPWORKRPT_EQPSUMMARY](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLERPWORKRPT_EQPSUMMARY_metadata.json)、[TBLERPWORKRPT_DETAIL](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLERPWORKRPT_DETAIL_metadata.json)。
- [ ] 本次新增表的程式名稱由 Core SQL 確認；MESTEST 快照不證明實際部署版本、報表或 ERP 連線同源。家用端先核 catalog／migration／owner／權限及交易授權；系統建模 CLOB 表涉及資料庫長型別支援條件分支，RT609–611 仍須核報工 ERP／Job 與連線。此前相同目錄第一批 24 表的交接保留於下方。


## 2026-12-04 多模組共用表結構補查

- [ ] 唯讀 MESTEST 結構字典取得以下 24 表的原生 TABLE DDL、欄位、約束、索引、trigger 與來源字元集；`TBLWIPCONT_ACCESSORY`／`TBLWIPCONT_EMPLOYEE_MULTIUSER` 各有 2 個可見 index，`TBLRPTCATCHTABLE`／`TBLRPTCATCHTABLERELATION` 可見 index 為零，其餘 20 表各 1 個；所有可見 index 均取得 DDL，無可見 trigger／FK。未讀業務資料、未執行 DDL／DML或連 PostgreSQL。
- 系統／配件：[TBL_PSYSMAPSYMBOLMAPPING](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBL_PSYSMAPSYMBOLMAPPING_metadata.json)、[TBLSYSMESSAGEQUEUEBASIS](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSYSMESSAGEQUEUEBASIS_metadata.json)、[TBLEMSACCVIOLATESTATUSLOG](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLEMSACCVIOLATESTATUSLOG_metadata.json)、[TBLWIPCONT_ACCESSORY](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_ACCESSORY_metadata.json)、[TBLWIPCONT_EMPLOYEE_MULTIUSER](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_EMPLOYEE_MULTIUSER_metadata.json)。
- 庫房／庫存調整：[TBLINVINVENTORYPROPERTY](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVINVENTORYPROPERTY_metadata.json)、[TBLINVMATERIALADJUSTBASIS](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVMATERIALADJUSTBASIS_metadata.json)、[TBLINVMATERIALADJUSTDETAIL](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVMATERIALADJUSTDETAIL_metadata.json)、[TBLINVMATERIALADJUSTCOMPONENT](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVMATERIALADJUSTCOMPONENT_metadata.json)、[TBLINVSTOCKERDETAIL](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVSTOCKERDETAIL_metadata.json)。
- 報表／訂閱：[TBLRPTSUBSCRIPTION](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTION_metadata.json)、[TBLRPTSUBSCRIPTIONCOND](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTIONCOND_metadata.json)、[TBLRPTSUBSCRIPTIONPERIOD](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTIONPERIOD_metadata.json)、[TBLRPTCATCHTABLE](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTCATCHTABLE_metadata.json)、[TBLRPTCATCHTABLERELATION](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTCATCHTABLERELATION_metadata.json)、[TBLRPTCATCHTABLEXML_CLOB](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTCATCHTABLEXML_CLOB_metadata.json)。
- 盤點／備品／疊圖：[TBLWIPINVCOUNTSTATE](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTSTATE_metadata.json)、[TBLWIPINVCOUNTDETAIL](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTDETAIL_metadata.json)、[TBLWIPINVCOUNTDETAIL_MTL](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTDETAIL_MTL_metadata.json)、[TBLWIPINVCOUNTDETAIL_PRD](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTDETAIL_PRD_metadata.json)、[TBLPMSUBSTITUTIONVENDORMAP](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLPMSUBSTITUTIONVENDORMAP_metadata.json)、[TBLPMSUBSTITUTIONGROUPBASIS](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLPMSUBSTITUTIONGROUPBASIS_metadata.json)、[TBLPMSUBSTITUTIONGROUPDETAIL](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLPMSUBSTITUTIONGROUPDETAIL_metadata.json)、[TBL_BSYSMAPTPLDETAIL_AOI](database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBL_BSYSMAPTPLDETAIL_AOI_metadata.json)。
- [ ] 上述表名由對應 Core SQL 證實，快照不證明實際部署版本或連線一致；家用端先核 catalog／migration／owner／權限及交易授權。RT406 實際使用 ReportMode 連線、RT609–611 涉外部 ERP／Job，不能以 MESTEST 快照推斷其來源相同；RT102 的 XML_CLOB 使用依資料庫長型別支援條件分支。


## 2026-12-04 SS307 MTC 字串來源補查

- [x] 核對本機 `clsSYSEng.InitMONo` 的 MTC 分支：`MOTypeNo` 查 `tblSYSMOTypeBasis.MOTypeCode`，`GetData=0／1／2` 分別左取／全碼／右取，`SerialCodeFlag=1` 才接入最終序號；`InitLotNo` 則由 MONo 經 `tblOEMOBasis` 取得類別碼。缺鍵、查無列與長度不足的來源錯誤，以及未驗證起點可能引發的 .NET 越界，詳 [SS307 規格](docs/modules/SYS/工單類別設定_SS307.md)。
- [x] Windows PowerShell 5.1／.NET Framework [12 項合成測試](tests/isolated/ss307-mtc-source/README.md)通過，覆蓋一基左右取碼、flag、空碼、長度不足、無效起點與 UTF-16 截取；未呼叫原 Core、建立序號或連 DB。
- [ ] 實際部署版本、規則設定合法值、其他 Init 分支、序號預留／並發、MO 引用刪除邊界、Issue callback／授權與交易仍待核；下方 SS307 原待辦保留，不以局部合成測試視為正式契約完成。

## 2026-12-04 晶圓匯出／設備設置共用表結構補查

- [ ] 唯讀 MESTEST 結構字典取得以下 13 表的原生 TABLE DDL、欄位、約束、索引、trigger 與來源字元集；12 表各一個可見 index 並取得 INDEX DDL，`TBLWIPEQPSETUPACCESSORY` 可見 index 為零，均無可見 trigger／FK。未讀業務資料、未執行 DDL／DML或連 PostgreSQL；實際部署版、執行連線、目標 catalog／migration／權限及業務契約仍待核。
- 晶圓匯出：[TBLSYSWAFEREXPORTBASIS](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLSYSWAFEREXPORTBASIS_metadata.json)、[TBLSYSWAFEREXPORTDETAIL](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLSYSWAFEREXPORTDETAIL_metadata.json)、[TBLSYSWAFEREXPORTHEADER](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLSYSWAFEREXPORTHEADER_metadata.json)。
- 設備設置：[TBLPRDACCESSORYGROUP_SUB](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLPRDACCESSORYGROUP_SUB_metadata.json)、[TBLWIPEQPSETUPDETAIL](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLWIPEQPSETUPDETAIL_metadata.json)、[TBLWIPEQPSETUPACCESSORY](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLWIPEQPSETUPACCESSORY_metadata.json)、[TBLWIPEQPSETUPACCESSORYSTATE](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLWIPEQPSETUPACCESSORYSTATE_metadata.json)、[TBLWIPEQPACCESSORYBASIS](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLWIPEQPACCESSORYBASIS_metadata.json)、[TBLWIPEQPACCESSORYDETAIL](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLWIPEQPACCESSORYDETAIL_metadata.json)、[TBLWIPEQUIPMENTLINKSTATE](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLWIPEQUIPMENTLINKSTATE_metadata.json)、[TBLWIPEQUIPMENTLINKLOG](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLWIPEQUIPMENTLINKLOG_metadata.json)。
- 其他：[TBLISUISSUEJOBBASIS](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLISUISSUEJOBBASIS_metadata.json)、[TBLSPCOQCFORM](database/reference/mestest_officepc_20261204_wip/oracle_MESTEST_TBLSPCOQCFORM_metadata.json)。
- [ ] 表名由 CP Wafer Export／Setup、IU102 或 SC106 的 Core SQL 確認；`TBLPRDACCESSORYGROUP_SUB` 出現在 CP Setup 的查詢路徑，其他同檔邏輯亦有 2022 移除註記，須核實實際部署分支。此證據不能冒稱取得 WPI05 或 PDI03 的專用原始碼，也不能證明其資料庫連線與 MESTEST 一致。

## 2026-12-04 SPC／共用資料表結構補查

- [ ] 唯讀 MESTEST 結構字典取得 12 表的原生 TABLE／INDEX DDL、欄位與約束、索引、trigger、來源字元集；各表可見一個 index、無可見 trigger／FK。未讀業務資料，未執行 DDL／DML，未連 PostgreSQL。其實際部署版、資料庫連線、目標 catalog／migration／權限及各業務契約仍待核。
- SPC／日曆：[TBLSPCATTCHARTLIMIT](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTCHARTLIMIT_metadata.json)、[TBLSPCATTDETAILLOGCOMPONENT](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTDETAILLOGCOMPONENT_metadata.json)、[TBLSPCATTDETAILLOGSECTION](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTDETAILLOGSECTION_metadata.json)、[TBLSPCATTVIOLATIONCONTENT](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTVIOLATIONCONTENT_metadata.json)、[TBLSPCLIMIT](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCLIMIT_metadata.json)、[TBLSYSCALENDAR](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSYSCALENDAR_metadata.json)、[TBLSPCMONTHRPTCODE](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCMONTHRPTCODE_metadata.json)。舊 SC212 動態改 Factor 欄位、SC211 VISERA calendar 連線與正式實作仍須另核；不照搬舊動態 DDL。
- 簽核／晶圓：[TBLISUISSUEJOBMAP](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLISUISSUEJOBMAP_metadata.json)、[TBLISUISSUEJOBMAPDETAIL](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLISUISSUEJOBMAPDETAIL_metadata.json)、[TBL_CPSYSBIN](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPSYSBIN_metadata.json)、[TBL_CPWIPWAFERMAP](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPWIPWAFERMAP_metadata.json)、[TBL_CPWIPWAFERPARAMETER](database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPWIPWAFERPARAMETER_metadata.json)。Wafer Map／Parameter 的表名經 RTP02 Form／Service／Core 核對，仍不能據此確定報表實際部署版或連線與 MESTEST 相同。
- [ ] SC213 共用 [TBLSPCXLSFILE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCXLSFILE_metadata.json) 已於前批取得原生 DDL／字典，不重索；`TBLSPCIMPORTDATA` 雖有 Core SQL，但 SC107 Form 的實際呼叫端尚未證實，仍待核來源再決定後續。

## 2026-12-04 RT403 主／明細來源合成補查

- [x] 核對目前可見 `clsReport.LoadProductOutput_Month`／`LoadProductOutputDtl_Month` 與 `wsRPT`：主表 Product 外連後在 WHERE 限 `CurVersion=1`，同產品多個目前版本可能放大日數量；SQL 按 ProductName 分組後，Core 以產品／PS／客戶合併，顯示名稱缺穩定順序。明細不連 Product，按包含完整 InputDate 的欄位分組；Oracle／MSSQL 對 InventoryNo 及 CycleTime 的處理不同。詳 [RT403 規格](docs/modules/RPT/產品入庫月報明細查詢_RT403.md)。
- [x] [SQLite 記憶體合成測試](tests/isolated/rt403-month-source/README.md)覆蓋雙版本、未匹配產品／Lot、同批同秒及不同時間、跨日、正負數量與 NULL；Oracle 及 MSSQL 是可見來源條件的翻譯模擬，未執行原 SQL 或連接 Oracle／MSSQL／PostgreSQL。
- [ ] 部署同版、報表來源與同步、時區、全 NULL 主群組進入 DataTable 後的實際行為、Function／資料範圍權限及明細穩定鍵仍待核；原 RT403 補件保留，不以合成測試宣稱正式契約完成。

## ES108 來源結構交付去重（2026-12-04）
- [x] `TBLEMSEQPCAPMAPPING` 的 MESTEST 原生 TABLE／INDEX DDL／metadata 已交，不需重複交同一快照；舊名稱 `tblesmseqpcapmapping` 是拼字錯誤。家用已按正確名稱準備[結構候選](docs/modules/EMS/ES108設備能力對應表結構候選.md)，尚未執行或部署。
- [ ] 仍需確認 MESTEST 與實際部署版／執行連線一致，以及功能授權、設備範圍、無 DataStamp 的整組替換／並發交易和原生行為；DDL 已交不代表功能完成。

## 2026-12-04 FT／PDI01 結構與二進位來源補查

- [ ] 唯讀 MESTEST 結構字典取得 [TBL_FTOPCONTROLRULE](database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBL_FTOPCONTROLRULE_metadata.json)、[TBL_FTDEFAULTRULEBASIS](database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBL_FTDEFAULTRULEBASIS_metadata.json)、[TBLPRDACCESSORYRELEASELOG](database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBLPRDACCESSORYRELEASELOG_metadata.json) 與 [TBLPRDEQUIPMENTRELEASELOG](database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBLPRDEQUIPMENTRELEASELOG_metadata.json) 原生 TABLE DDL 與逐項字典。FT 兩表各一可見 index 並取得 INDEX DDL，兩張 log 無可見 index；四表在本次可見範圍均無 trigger／FK。未讀業務列、未執行 DDL／DML、未連 PostgreSQL。
- [ ] 四表名稱可由本機 FT Core method IL SQL 與 DLL 字串核對；Service 的 assembly reference 指向本機 Core 所列版本，相關 DLL 版本及 SHA-256 見 [OPI01](docs/modules/OP/集成電路測試法則設定.md) 與 [PDI01](docs/modules/PRD/產品設備限制維護_PDI01.md)。這不是 FT Form／Service／Core 原始碼，也不證明實際部署版本、載入 DLL 或資料庫連線與 MESTEST 一致；仍須核對實際環境與交易／授權契約。家用端先核 catalog／migration／權限，不以快照逕行建表。

## 2026-12-04 RTP02 時間秒數來源補查

- [x] 核對本機 CP Form／inline Designer、Service 與 Core：結束時間控制項顯示秒，預設當日 `23:59:59`，查詢傳送控制項當時的完整秒值；Service 使用 `Convert.ToDateTime`，Core 以該秒作 `EndTestTime <=` 含界比較。已交 MESTEST summary 表的 `ENDTESTTIME` 為 Oracle DATE。詳 [RTP02 規格](docs/modules/RPT/晶圓視覺化報表_RTP02.md)。
- [x] Windows PowerShell 5.1／.NET Framework 的 [16 項合成秒邊界測試](tests/isolated/rtp02-source-time/README.md)通過；`12:34:00` 上限不包含同分鐘後續秒數，`12:34:59` 上限包含 `:59`。未連 DB 或執行原 Form／Service。
- [ ] 使用者只改 HH:mm 時 DateTimePicker 實際保留的秒數、部署 Form／Service／Core 與 Culture、報表資料庫是否同源及時間欄位精度仍待核；下方 RTP02 原項保留，不以 MESTEST 快照或合成測試宣稱部署已驗證。

## 2026-12-04 CP 與配件來源補查

- [x] 在 `IC_CP_PKG` 根層確認 OPP01 Form／Service／Core 直接使用 `TBL_CPDEFAULTRULEBASIS`、`TBL_CPOPCONTROLRULE`；原先只搜 `STD`／`Customer/Production` 的紀錄未涵蓋此套件。已唯讀取得兩表 [MESTEST 原生 DDL／字典](docs/ORACLE_METADATA_HANDOFF_20261204.md)。
- [x] `TBLPRDACCESSORYRELEASE` 已由 CP 設備設定 Form／Service／Core 消費路徑及 FT Core DLL SQL 字串確認名稱，取得 [MESTEST 原生 DDL／字典](database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBLPRDACCESSORYRELEASE_metadata.json)；三表各一個可見索引、無可見 trigger／FK，未讀業務資料或執行 DDL／DML。
- [ ] MESTEST 與實際部署是否同版、配件來源是否對應 PDI01 FT 實際連線／版本仍待核；尚未找到 PDI01 FT Form／Service／Core 原始碼。FT 法則兩表及配件／設備的候選 Log 仍需確定同版來源／owner；不能以二進位字串推論完整 schema 或部署位置。

## 2026-12-04 WP305 數值來源與合成測試

- [x] 核對目前可見 STD `frmEQPCheckQCList`、`clsEQPBasis.ShowEQPQCListDetail` 與 `wsWIP`／`clsWIP`：單值先轉 Decimal 並以 `0.####` 格式化後比較，多值逐 Dxx 原值轉 Decimal 比較；標準值等於判 OK、範圍端點含界且 `*` 無界。已查的歷程存檔路徑採傳入 `QCResult`，未見重新判定。詳 [WP305 規格](docs/modules/WIP/設備線上點檢.md)。
- [x] Windows PowerShell 5.1／.NET Framework [14 項合成測試](tests/isolated/wp305-source-decimal/README.md)通過：zh-TW 中超長 `1.00000000000000000000000000001` 轉 Decimal 為 1，單值對 Std／Max=1 均為 OK；`1.00004` 可在單值與多值比較有不同結果。科學記號通過 IsNumeric 仍可能在字串 Decimal 轉換報錯，文化亦影響分隔符解讀。未讀業務資料、未連 DB 或原生 UI。
- [ ] 上述只證明本機可見來源及合成 runtime；實際部署 Form／Service／Core、CLR／文化、Infragistics Grid 實際接受值、例外處理與精度捨入仍未核實，下方 WP305 數值比較來源契約保留，不得勾選完成。

## 2026-12-04 結構交付去重與後續核對

- [x] 已依 `248e4a9` 的 147 份 MESTEST metadata 建立 [逐表去重索引](docs/ORACLE_METADATA_HANDOFF_20261204.md)：142 表 TABLE DDL 已取得、4 表回 ORA-31603 且可見零筆、TBLOEMOSEMIOUT 沿用既有 TABLE DDL 並補查 metadata。各狀態與原始 JSON 均可由索引連入。
- [ ] 公司端後續查缺件前先查該索引：下方舊任務保留原文及未完成的來源／功能／交易／授權工作；其中若仍稱已取得的同一表 DDL 缺失，是當時紀錄，不需重交相同快照。請繼續確認與實際部署版一致、可見範圍外物件／權限與尚缺業務規則，並依索引處理 4 表 ORA-31603、既有 TABLE DDL 沿用及未收集欄位等具體狀態。不得將 DDL 已取得視為功能完成或正式 PostgreSQL 已建表。
## 2026-12-04 既有來源指定範圍補查

- [ ] 依各項原請求唯讀查 MESTEST 字典；以下各連結只表示所標示的欄位長度／字元集、default、索引、constraints 或 trigger 已查，不能推定未列項目或部署同版已核實。未讀業務資料，未執行 DDL／DML，亦未連 PostgreSQL。
- `BKTBLWIPGOODBINSTATE`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPGOODBINSTATE_columns_metadata.json)、[default](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPGOODBINSTATE_defaults_metadata.json)、[trigger](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPGOODBINSTATE_triggers_metadata.json)。
- `BKTBLWIPTEMP_SAMPLEBIN`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPTEMP_SAMPLEBIN_columns_metadata.json)、[default](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPTEMP_SAMPLEBIN_defaults_metadata.json)、[trigger](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_BKTBLWIPTEMP_SAMPLEBIN_triggers_metadata.json)。
- `TBLQCREASONBASIS`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONBASIS_columns_metadata.json)。
- `TBLQCREASONBASIS_8D`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONBASIS_8D_columns_metadata.json)、[constraints](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONBASIS_8D_constraints_metadata.json)、[索引](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONBASIS_8D_indexes_metadata.json)、[trigger](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONBASIS_8D_triggers_metadata.json)。
- `TBLQCREASONSUBTYPEBASIS`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONSUBTYPEBASIS_columns_metadata.json)。
- `TBLQCREASONSUBTYPE_8D`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONSUBTYPE_8D_columns_metadata.json)、[constraints](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONSUBTYPE_8D_constraints_metadata.json)、[索引](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONSUBTYPE_8D_indexes_metadata.json)、[trigger](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCREASONSUBTYPE_8D_triggers_metadata.json)。
- `TBLQCSAMPLINGFOR2NDINSP`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCSAMPLINGFOR2NDINSP_columns_metadata.json)、[trigger](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCSAMPLINGFOR2NDINSP_triggers_metadata.json)。
- `TBLSPCATTBASISLOG`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCATTBASISLOG_columns_metadata.json)。
- `TBLSPCATTDETAILLOG`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCATTDETAILLOG_columns_metadata.json)。
- `TBLSPCVARDETAILLOG`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARDETAILLOG_columns_metadata.json)。
- `TBLSPCVARDETAILONLINE`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARDETAILONLINE_columns_metadata.json)。
- `TBLSPCVARFACTORLOG`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARFACTORLOG_columns_metadata.json)。
- `TBLSPCVARFACTORONLINE`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARFACTORONLINE_columns_metadata.json)。
- `TBLSPCVARLIMITCONTENT`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARLIMITCONTENT_columns_metadata.json)。
- `TBLSPCVARSTATISTICLOG`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSPCVARSTATISTICLOG_columns_metadata.json)。
- `TBLWIPCONT_COMPONENT`：[索引](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPCONT_COMPONENT_indexes_metadata.json)。
- `TBLWIPCONT_MATERIAL`：[索引](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPCONT_MATERIAL_indexes_metadata.json)。
- `TBLWIPLABELPRINTLOG`：[欄位長度／字元集](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLABELPRINTLOG_columns_metadata.json)、[constraints](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLABELPRINTLOG_constraints_metadata.json)、[default](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLABELPRINTLOG_defaults_metadata.json)、[索引](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLABELPRINTLOG_indexes_metadata.json)、[trigger](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLABELPRINTLOG_triggers_metadata.json)。
- `TBLWIPLOTLOG_REPORT`：[索引](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPLOTLOG_REPORT_indexes_metadata.json)。
- [ ] 本批沒有擷取 Oracle table DDL；`TBLWIPLABELPRINTLOG` 及 `BKTBLWIPGOODBINSTATE`／`BKTBLWIPTEMP_SAMPLEBIN` 沿用既有 dictionary 與 PostgreSQL CREATE-only，不可當成取得原生 Oracle table DDL。其部署版本、備份啟用條件及其他業務、交易、授權契約仍待核。


## 2026-12-04 已交原生表 metadata 補查

- [ ] 公司筆電唯讀 MESTEST 字典補查下列 24 張既有表：欄位長度與 BYTE／CHAR、default、constraints、索引、trigger 狀態及來源字元集已記錄。沿用既有 table DDL，本次 TABLE DDL 均標記 SKIPPED。未讀業務列、未執行 DDL／DML、未連 PostgreSQL；部署版本一致性及業務／交易／授權契約仍待核。
- [TBLEMSACCESSORYSTATELOG](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEMSACCESSORYSTATELOG_metadata.json)、[TBLEMSEQPACCSTATE](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEMSEQPACCSTATE_metadata.json)、[TBLEQPACCESSORYCATEGORY](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEQPACCESSORYCATEGORY_metadata.json)、[TBLEQPACCSTATECONTROL](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEQPACCSTATECONTROL_metadata.json)、[TBLEQPCARRIERCATEGORY](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEQPCARRIERCATEGORY_metadata.json)、[TBLOEMOPROPERTY](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOEMOPROPERTY_metadata.json)。
- [TBLOEMOPROPERTY_RECIVE](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOEMOPROPERTY_RECIVE_metadata.json)、[TBLOEROBASIS](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOEROBASIS_metadata.json)、[TBLOEROPROPERTY](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOEROPROPERTY_metadata.json)、[TBLOPBUSINESSRULERELATION](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOPBUSINESSRULERELATION_metadata.json)、[TBLOPGROUPATTRIB](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLOPGROUPATTRIB_metadata.json)、[TBLPRDEQUIPMENTSPEC](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLPRDEQUIPMENTSPEC_metadata.json)。
- [TBLPRDLABELMAP](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLPRDLABELMAP_metadata.json)、[TBLQCFINALGROUP](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCFINALGROUP_metadata.json)、[TBLQCFIRSTGROUP](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCFIRSTGROUP_metadata.json)、[TBLQCHOLDDESCRIPTION](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCHOLDDESCRIPTION_metadata.json)、[TBLQCHOLDDISPGROUPBASIS](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLQCHOLDDISPGROUPBASIS_metadata.json)、[TBLSYSELEMENTBASIS](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSYSELEMENTBASIS_metadata.json)。
- [TBLSYSMOCHOOSEWAFERTABLE](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSYSMOCHOOSEWAFERTABLE_metadata.json)、[TBLSYSMOTYPEBASIS](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSYSMOTYPEBASIS_metadata.json)、[TBLSYSSERIALCREATEMAX](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSYSSERIALCREATEMAX_metadata.json)、[TBLSYSTESTRECIPEBASIS](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSYSTESTRECIPEBASIS_metadata.json)、[TBLWIPTEMP_SAMPLEBIN](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPTEMP_SAMPLEBIN_metadata.json)、[XX_TBLLOTMARITX_THEIL_BU1](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_XX_TBLLOTMARITX_THEIL_BU1_metadata.json)。
- `TBLOEMOPROPERTY_RECIVE` 可見一個已停用 trigger，定義已取得；其餘本批表在目前可見範圍 trigger 零筆。歷史待辦保留原時點的缺件敘述；本次不代表其他來源或部署版本已核實。


## 2026-12-04 Oracle 結構查核：待確認來源與剩餘缺口

- [ ] `TBL_CPOPCONTROLRULE`、`TBL_CPDEFAULTRULEBASIS` 已依上方 CP Form／Service／Core 確認並補查 MESTEST。`TBL_FTOPCONTROLRULE`、`TBL_FTDEFAULTRULEBASIS` 的精確名稱可見於本機 FT Core DLL SQL 字串，但同部署版原始碼、實際 owner 與來源仍待核；不能以名稱相近的表替代。
- [ ] `TBLPRDACCESSORYRELEASE` 已依上方 CP 消費來源及 FT DLL SQL 字串確認名稱並補查 MESTEST；候選 `TBLPRDACCESSORYRELEASELOG`、`TBLPRDEQUIPMENTRELEASELOG` 亦可見於本機 FT Core DLL SQL 字串，尚未證明 PDI01 同版及實際 owner。已取得主表不代表歷程表已取得或不存在。
- [ ] `TBLEMSEQPCAPMAPPING`：現行 ES108 Service／Core 的讀寫 SQL 一致使用此名稱，Core 查詢以 `CreateConnection(strConnectionString)` 建立連線；已取得 [MESTEST owner 的原生 TABLE／INDEX DDL 與 metadata](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEMSEQPCAPMAPPING_metadata.json)。ES108 舊 handoff 的 `tblesmseqpcapmapping` 為錯拼，不能據此認定另一張表。MESTEST 與實際部署版或執行連線一致性仍待核，家用端先核實 catalog／migration／權限再決定後續 schema。
- [ ] `TBLWIPCONT_LOTRECORD`：已確認 RT406 Form 以 `LotRecord=1`、`ReportMode=True` 呼叫 `wsWIP.LoadCont_Data`，再由 `clsLot.LoadCont_LotRecord` 按 `LogGroupSerial` 查此表並使用 `CreateConnection_Report`。已取得 [MESTEST owner 的原生 TABLE／INDEX DDL 與 metadata](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPCONT_LOTRECORD_metadata.json)，但此快照不證明 Report DB 與 MESTEST 相同、跨廠資料已同步或部署版本一致；仍須核對實際報表來源、同步、授權及家用 catalog。
- [ ] `TBLWIPLABELPRINTLOG`：沿用 [WP908 dictionary 快照](database/reference/mestest_wip_wp908_metadata.txt)及 [CREATE-only](database/reference/mestest_wip_wp908_create.sql)；本次已按上方指定範圍補查 MESTEST 的 default、trigger、constraint／index 與字元集。部署版一致性仍待核，未取得原生 Oracle table DDL，不以 PostgreSQL CREATE-only 充當原生 Oracle DDL。
- [ ] 本次自動候選清單只從既有待辦文字擷取名稱並作人工篩選，可能漏掉使用簡稱、其他命名或未明列的物件，也含已交付、共用及尚待核實的名稱；它不是完整缺件清單，亦不代表所有待辦已核畢。其餘項目持續按原始來源、既有交付、實際 owner 與部署版本逐一核對。

## 2026-12-04 公司筆電追加三表 Oracle 結構查核

- [ ] 在先前各批之外，指定 owner `MESTEST` 可見範圍已取得 [TBLSYSMOPROPERTYBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMOPROPERTYBASIS_metadata.json)、[TBLSYSPHASEBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSPHASEBASIS_metadata.json)、[TBLSYSROPROPERTYBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSROPROPERTYBASIS_metadata.json) 的 TABLE DDL 與字典快照。只讀結構、未讀業務列，部署版一致性及其他來源、業務／交易／授權契約仍待核。先前第三批 38 表及其他結果不變。


## 2026-12-04 公司筆電第三批 Oracle 結構查核

- [ ] 公司筆電以受保護設定唯讀 MESTEST 結構字典及 DBMS_METADATA；指定 owner `MESTEST` 的可見範圍中，第三批 38 表均取得原生 TABLE DDL 與字典快照，逐表如下。未讀業務列、未執行 DDL／DML、未連 PostgreSQL；部署版本一致性與各項業務、授權、交易契約仍待核。
- TBLWIP：[TBLWIPCONT_MATERIALLOTCOMP](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPCONT_MATERIALLOTCOMP_metadata.json)、[TBLWIPCONT_RESOURCE_SHARE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPCONT_RESOURCE_SHARE_metadata.json)、[TBLWIPEQPSETUPBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPEQPSETUPBASIS_metadata.json)、[TBLWIPLABELPRINTLOG_PKG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPLABELPRINTLOG_PKG_metadata.json)、[TBLWIPLABELREPRINTLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPLABELREPRINTLOG_metadata.json)、[TBLWIPLABELREPRINTLOG_PKG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPLABELREPRINTLOG_PKG_metadata.json)、[TBLWIPMERGECONTENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPMERGECONTENT_metadata.json)、[TBLWIPMERGECONTENT_COMPONENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPMERGECONTENT_COMPONENT_metadata.json)、[TBLWIPRELEASELOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPRELEASELOG_metadata.json)、[TBLWIPRULECHECKLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPRULECHECKLOG_metadata.json)、[TBLWIPSPLITCONTENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPSPLITCONTENT_metadata.json)、[TBLWIPSPLITCONTENT_COMPONENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPSPLITCONTENT_COMPONENT_metadata.json)、[TBLWIPSUM_MATERIALSTATE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPSUM_MATERIALSTATE_metadata.json)。
- TBLINV：[TBLINVRAWINVENTORYLOC](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVRAWINVENTORYLOC_metadata.json)、[TBLINVWIPINVENTORY_SEMILOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVWIPINVENTORY_SEMILOG_metadata.json)。
- TBLPRD：[TBLPRDEQUIPMENTRELEASE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPRDEQUIPMENTRELEASE_metadata.json)。
- TBLPM：[TBLPMEQPTYPESOPBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPTYPESOPBASIS_metadata.json)、[TBLPMEQUIPMENTSTATE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQUIPMENTSTATE_metadata.json)、[TBLPMWOBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWOBASIS_metadata.json)、[TBLPMWODETAIL_HIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWODETAIL_HIS_metadata.json)。
- TBLSYS：[TBLSYSVALUELIST](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSVALUELIST_metadata.json)。
- 其他：[TBLEMSACCVIOLATESTATUSCHANGE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLEMSACCVIOLATESTATUSCHANGE_metadata.json)、[TBLMESAUTORUNJOB](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMESAUTORUNJOB_metadata.json)、[TBLMESAUTORUNQUEUE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMESAUTORUNQUEUE_metadata.json)、[TBLOEMOMATERIALINBASIS_ERP](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOMATERIALINBASIS_ERP_metadata.json)、[TBLRPTBILLBOARDOPSTATECONFIG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTBILLBOARDOPSTATECONFIG_metadata.json)、[TBLRPTBILLBOARDOPSTATECONTENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTBILLBOARDOPSTATECONTENT_metadata.json)、[TBLRPTEQPOEELOT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTEQPOEELOT_metadata.json)、[TBLRPTEQPOEESUMMARY](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTEQPOEESUMMARY_metadata.json)、[TBLRPTREPORT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORT_metadata.json)、[TBLRPTREPORTGROUPBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTGROUPBASIS_metadata.json)、[TBLRPTTIMESTEPBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTTIMESTEPBASIS_metadata.json)、[TBLSPCUSERFACTORVALUE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCUSERFACTORVALUE_metadata.json)、[TBLSPCXLSFILE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCXLSFILE_metadata.json)、[TBLUSROPERATORLOGINEXCEP](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSROPERATORLOGINEXCEP_metadata.json)、[TBLUSRSHIFTEXCEPTIONTIME](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRSHIFTEXCEPTIONTIME_metadata.json)、[TBL_CPOPCONTROLRULECONDITION](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPOPCONTROLRULECONDITION_metadata.json)、[TBL_FTOPCONTROLRULECONDITION](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_FTOPCONTROLRULECONDITION_metadata.json)。
- TBLRPTREPORT 本次可見一個已啟用 trigger，已取得其 DDL；可見範圍外鍵零筆。
- [ ] 前兩批結果、4 表可見範圍零筆及 TBLOEMOSEMIOUT metadata 補查保留於下方；本批不改變其狀態。剩餘待辦及其他候選須按來源、既有 DDL、owner 與版本逐一判定，不能以候選清單直接視為缺件或全部完成。


## 2026-12-04 公司筆電第二批 Oracle 結構查核

- [ ] 公司筆電以受保護設定唯讀 MESTEST 結構字典及 DBMS_METADATA；指定 owner `MESTEST` 的可見範圍中，第二批 68 表均取得原生 TABLE DDL 與字典快照，逐表如下。未讀業務列、未執行 DDL／DML、未連 PostgreSQL；部署版本一致性與各項業務、授權、交易契約仍待核。
- TBLINV：[TBLINVMATERIALINBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALINBASIS_metadata.json)、[TBLINVMATERIALINDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALINDETAIL_metadata.json)、[TBLINVMATERIALOUTBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALOUTBASIS_metadata.json)、[TBLINVMATERIALOUTCOMPONENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALOUTCOMPONENT_metadata.json)、[TBLINVMATERIALOUTDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALOUTDETAIL_metadata.json)、[TBLINVMATERIALWIPRETURNBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALWIPRETURNBASIS_metadata.json)、[TBLINVMATERIALWIPRETURNDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALWIPRETURNDETAIL_metadata.json)、[TBLINVMTLWIPRETURNCOMP](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMTLWIPRETURNCOMP_metadata.json)、[TBLINVPREORDERBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVPREORDERBASIS_metadata.json)、[TBLINVPREORDERDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVPREORDERDETAIL_metadata.json)、[TBLINVRAWINVENTORY](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVRAWINVENTORY_metadata.json)、[TBLINVRAWINVENTORYCOMPONENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVRAWINVENTORYCOMPONENT_metadata.json)、[TBLINVTEMP_COMPONENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVTEMP_COMPONENT_metadata.json)、[TBLINVWIP_RAW_COMPONENT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVWIP_RAW_COMPONENT_metadata.json)。
- TBLPM：[TBLPMBREAKDOWNBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMBREAKDOWNBASIS_metadata.json)、[TBLPMEQPBREAKDOWNLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNLOG_metadata.json)、[TBLPMEQPBREAKDOWNLOGDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNLOGDETAIL_metadata.json)、[TBLPMEQPBREAKDOWNSTATE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNSTATE_metadata.json)、[TBLPMEQPBREAKDOWNSTATEDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNSTATEDETAIL_metadata.json)、[TBLPMEQPMAINTENANCEPLAN](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPMAINTENANCEPLAN_metadata.json)、[TBLPMEQPMAINTENANCEPLANLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPMAINTENANCEPLANLOG_metadata.json)、[TBLPMEQPREPAIRLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPREPAIRLOG_metadata.json)、[TBLPMEQPREPAIRLOGDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPREPAIRLOGDETAIL_metadata.json)、[TBLPMEQPTYPEBREAKDOWNMAP](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPTYPEBREAKDOWNMAP_metadata.json)、[TBLPMFREQUENCYBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMFREQUENCYBASIS_metadata.json)、[TBLPMREPAIRBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMREPAIRBASIS_metadata.json)、[TBLPMSOPBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMSOPBASIS_metadata.json)、[TBLPMWOBASIS_HIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWOBASIS_HIS_metadata.json)、[TBLPMWODETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWODETAIL_metadata.json)。
- TBLSYS：[TBLSYSARCHIVEBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSARCHIVEBASIS_metadata.json)、[TBLSYSARCHIVECONFIG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSARCHIVECONFIG_metadata.json)、[TBLSYSARCHIVERELATION](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSARCHIVERELATION_metadata.json)、[TBLSYSBULLETIN](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSBULLETIN_metadata.json)、[TBLSYSERRORLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSERRORLOG_metadata.json)、[TBLSYSFORMDESC](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSFORMDESC_metadata.json)、[TBLSYSINTEGRATEDTESTING](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSINTEGRATEDTESTING_metadata.json)、[TBLSYSISSUECONTROLFORM](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSISSUECONTROLFORM_metadata.json)、[TBLSYSMENUITEM_DISABLE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMENUITEM_DISABLE_metadata.json)、[TBLSYSOBJECTFILE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSOBJECTFILE_metadata.json)、[TBLSYSSERIALCONFIG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSSERIALCONFIG_metadata.json)、[TBLSYSTABLEDESC](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSTABLEDESC_metadata.json)、[TBLSYSTABLEMAP](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSTABLEMAP_metadata.json)。
- TBLISU：[TBLISUISSUEGROUPBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEGROUPBASIS_metadata.json)、[TBLISUISSUEJOBDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBDETAIL_metadata.json)、[TBLISUISSUEJOBLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBLOG_metadata.json)、[TBLISUISSUEJOBLOGDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBLOGDETAIL_metadata.json)、[TBLISUISSUEJOBSTATE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBSTATE_metadata.json)、[TBLISUISSUEJOBSTATEDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBSTATEDETAIL_metadata.json)。
- TBLRPT：[TBLRPTMESCHARTSETTING](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTMESCHARTSETTING_metadata.json)、[TBLRPTREPORTBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTBASIS_metadata.json)、[TBLRPTREPORTMAP](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTMAP_metadata.json)、[TBLRPTREPORTPRINCIPLE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTPRINCIPLE_metadata.json)、[TBLRPTREPORTQUERYLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTQUERYLOG_metadata.json)、[TBLRPTSCRIPTCONDITION](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTSCRIPTCONDITION_metadata.json)、[TBLRPTTABLECONDITION](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTTABLECONDITION_metadata.json)、[TBLRPTVISIBLEFIELD](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTVISIBLEFIELD_metadata.json)。
- 其他：[TBLEMSACCESSORYREPAIR](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLEMSACCESSORYREPAIR_metadata.json)、[TBLERPRETHROWTICKET](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLERPRETHROWTICKET_metadata.json)、[TBLERPTRANSACTIONLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLERPTRANSACTIONLOG_metadata.json)、[TBLERPTRANSACTIONXMLLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLERPTRANSACTIONXMLLOG_metadata.json)、[TBLIEWALERTEVENTLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTEVENTLOG_metadata.json)、[TBLMESAUTORUNLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMESAUTORUNLOG_metadata.json)、[TBLMTLLABELPRINTLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMTLLABELPRINTLOG_metadata.json)、[TBLMTLLABELREPRINTLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMTLLABELREPRINTLOG_metadata.json)、[TBLOEMOMATERIALTOERPLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOMATERIALTOERPLOG_metadata.json)、[TBLSPCFQCFORM](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCFQCFORM_metadata.json)、[TBLSPCINCOMINGQCFORM](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCINCOMINGQCFORM_metadata.json)、[XX_TBLSPCBULIST_THEIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLSPCBULIST_THEIL_metadata.json)。
- [ ] 先前第一批 33 表結果、4 表可見範圍零筆及 TBLOEMOSEMIOUT metadata 補查保留於下方；本批不改變其狀態。剩餘待辦及其他候選須按來源、既有 DDL、owner 與版本逐一判定，不能以候選清單直接視為缺件或全部完成。


## 2026-12-04 公司筆電 Oracle 結構查核進度

- [ ] 本次僅唯讀 MESTEST 結構字典與 DBMS_METADATA，未讀業務列、未執行 DDL／DML、未連 PostgreSQL。指定 owner `MESTEST` 可見範圍有 33 表取得 TABLE DDL 及字典，依下列連結逐表檢閱；部署版本一致性尚未證實。先前分項的缺件文字記錄當時狀態，以下結果只更新本批可見物件，不代表其餘條件完成。
- PM ACC：[XX_TBLPMACCMAINTENANCEPLAN](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json)、[XX_TBLPMACCMAINTENANCEPLANLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLANLOG_metadata.json)、[XX_TBLPMACCTYPESOPBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCTYPESOPBASIS_metadata.json)、[XX_TBLPMACCWOBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWOBASIS_metadata.json)、[XX_TBLPMACCWOBASIS_HIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWOBASIS_HIS_metadata.json)、[XX_TBLPMACCWODETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWODETAIL_metadata.json)、[XX_TBLPMACCWODETAIL_HIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWODETAIL_HIS_metadata.json)。
- SYS 監控：[TBLSYSMONITORBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORBASIS_metadata.json)、[TBLSYSMONITORERRORBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORERRORBASIS_metadata.json)、[TBLSYSMONITORFILE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORFILE_metadata.json)、[TBLSYSMONITORINTERFACE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORINTERFACE_metadata.json)、[TBLSYSMONITORLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORLOG_metadata.json)、[TBLSYSMONITORNODEBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODEBASIS_metadata.json)、[TBLSYSMONITORNODEDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODEDETAIL_metadata.json)、[TBLSYSMONITORNODELOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODELOG_metadata.json)。
- 其餘本批已取得：[TBLEMSACCESSORYREASONS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLEMSACCESSORYREASONS_metadata.json)、[TBLIEWALERTBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTBASIS_metadata.json)、[TBLIEWALERTCONDITION](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTCONDITION_metadata.json)、[TBLIEWALERTEVENTBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTEVENTBASIS_metadata.json)、[TBLIEWALERTRECIPIENTS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTRECIPIENTS_metadata.json)、[TBLIEWAUTORUNDETAIL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNDETAIL_metadata.json)、[TBLIEWAUTORUNLOG](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNLOG_metadata.json)、[TBLIEWAUTORUNSTATE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNSTATE_metadata.json)、[TBLIEWDEFAULTEVENTBASIS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWDEFAULTEVENTBASIS_metadata.json)、[TBLSYSFUNCTIONCONTROL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSFUNCTIONCONTROL_metadata.json)、[TBLUSRGROUPPRIV](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIV_metadata.json)、[TBLUSRGROUPPRIVCONTROL](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIVCONTROL_metadata.json)、[TBLUSRGROUPPRIV_CLASS](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIV_CLASS_metadata.json)、[TBLUSRWORKTIME](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRWORKTIME_metadata.json)、[TBLUSRWORKTIMETEMPLATE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRWORKTIMETEMPLATE_metadata.json)、[TBL_CPWIPWAFERBINDEFINE](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINDEFINE_metadata.json)、[TBL_CPWIPWAFERBINSUMMARY](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json)、[TBL_PWIPWAFERBIN_EXT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_PWIPWAFERBIN_EXT_metadata.json)。
- [ ] 指定 owner 的可見表／欄位均零筆，GET_DDL 回 ORA-31603：[XX_TBLINVCUSRECEIVE](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVCUSRECEIVE_metadata.json)、[XX_TBLINVWAFERBANK_INK](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVWAFERBANK_INK_metadata.json)、[XX_TBLPRDCUSDEVICE_BIN](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPRDCUSDEVICE_BIN_metadata.json)、[XX_TBLPRDCUSDEVICE_M](database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPRDCUSDEVICE_M_metadata.json)。不能認定物件在其他 owner 或環境不存在，也不能排除權限不足；仍需確認正確 owner／環境／權限或另取得同版 DDL。
- [ ] [TBLOEMOSEMIOUT](database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOSEMIOUT_metadata.json)：沿用既有原生 table DDL，本次僅補結構字典、index DDL 與來源字元集；可見 trigger 零筆，部署版是否相同仍待核。
- [ ] 自動擷取的 300 多個涉及結構名稱已分批審核，餘項仍需逐條核對來源及既有 DDL；其中可能包括已交付、共享或未證實來源的項目，不代表缺件數量。其餘物件、owner／權限、部署版、交易與行為缺件保持待辦。


## 2026-12-04 公司筆電優先：補查 MESTEST Oracle DDL／metadata

- [ ] 回公司筆電後，使用該機既有的受保護 Oracle profile 唯讀連線 MESTEST。已知筆電 profile 為 `C:\Users\11019\.codex\attachments\14ce649b-edc6-4e1a-bfab-e971ae8a0cca\pasted-text.txt`（JSON）；只讀 `DatabaseConfigs.CS.Test.Mes.ConnectionString` 與 `DatabaseConfigs.CS.Test.Mes.DbType`。使用 PowerShell 5.1 + `Oracle.ManagedDataAccess`，先確認 profile／連線，再查字典；不可把設定檔複製進 repo、提交或輸出連線字串／密碼。
- [ ] 彙整本待辦及各連結模組規格內尚未取得的 Oracle DDL／metadata 請求，按 owner／table 去重；先從已核對的 Form／Service／Core 確認物件名稱，不以相似功能或欄位猜表。既有可信 DDL／metadata 依文件註記沿用，不重複覆寫或索取。
- [ ] 對確認的物件唯讀取得 `DBMS_METADATA.GET_DDL`，以及欄位型別／DATA_LENGTH／CHAR_USED／CHAR_LENGTH／precision／scale／NULL／default、PK／UK／FK／check constraints、完整 indexes、trigger 定義與啟用狀態、owner；視需要記錄資料庫字元集與 NLS。僅查 Oracle 結構字典與 DDL，不讀業務資料、不執行 DDL／DML、不連 YMES PostgreSQL。
- [ ] 將取得的原生 Oracle DDL 與去敏 metadata 存入適當 `database/reference/` 檔案，不含連線設定；更新對應模組規格及本待辦，逐項標明已取得、物件不存在、權限不足或其他具體缺件。未成功查證的項目不可勾選完成，也不可推測 PostgreSQL CREATE-only。
- [ ] 完成後檢查 diff／敏感資料，再 commit 並同步到公司筆電可讀取的遠端。此桌機 clone 目前只有 GitHub `origin`，GitLab remote 尚未設定；若需推 GitLab，先確認實際 GitLab project URL／remote，勿猜目的地。

## WP305 數值比較來源契約
- [ ] 請依同部署版 `frmEQPCheckQCList` Form／Designer 與 Service／Core，確認點檢輸入與 Std／Min／Max 比較可接受的數字格式（含正負號、科學記號、區域文化）、最大有效位／小數位、超精度的拒絕或捨入方式及範圍端點語意。請給去識別化合成邊界案例，不需真實業務資料或憑證；已交畫面與 DDL 不需重交。
- [ ] 家用端以真 Calculate 的合成測試發現：輸入 `1.00000000000000000000000000001` 數學上大於 1，但在標準值為 1 或上限為 1 時均判 OK。請核原生系統是否接受此輸入、相應結果與捨入方式；不需提供真實點檢資料。

## PDCUSTOMERDEVICE 原生資料表補件
- [ ] 請提供與部署版一致的 `XX_tblPRDCusDevice_M`、`XX_tblPRDCusDevice_BIN`、`XX_TBLINVCUSRECEIVE`、`XX_TBLINVWAFERBANK_INK` Oracle DDL 與 dictionary metadata：欄位型別／BYTE 或 CHAR／字元集、nullable／default、PK／UK／FK／index、trigger 與 owner；若物件不存在請註明。家用端唯讀核 PostgreSQL 全 schema 均未找到四表；既有物料及客戶主檔不需重索或重建。不需業務資料或憑證。

## 2026-12-03 PRD PDCUSTOMERDEVICE 客戶 DEVICE 公司端交付

- [x] 從 `D:\iMES\CSiMES` Git 歷史 `31c529dcf2f232f084a160c51548e8a0a5cb417e` 找到 Form／Designer、`wsTHEIL_Acer.wsPRD` Service、`MEStc_THEIL_Acer.clsProduct` Core 與對應 DLL；先前只搜當前工作樹而記錄缺來源，現已更正。
- [x] 完成 `/YMES/PRD/CustomerDevice` Vue DEV 假資料雙 Grid、主檔 Add／Edit／Delete、BIN Add／Edit／Copy／Delete、Customer／Material／BIN／TH Product lookup；保留原清冊未掛 MenuItem，不呼叫正式服務。
- [x] 更新 [PDCUSTOMERDEVICE 規格與家用端 handoff](docs/modules/PRD/客戶DEVICE_PDCUSTOMERDEVICE.md)、索引、清冊、公司／家用 TODO。Core 有表名與欄位但桌機 Oracle profile 不存在，未猜欄型／CREATE SQL；家用端須核 live schema、參照資料與交易式 API。
- [x] 公司端未連 PostgreSQL、未實作正式 API/schema／migration／部署；完成靜態檢閱與 `git diff --check`，未執行 build／test／browser。其後已複查 INV `CUSRECEIVE` 的 all-ref 精確路徑歷史；現接續 PM `PM_ACCPLAN`。

## 2026-12-03 PM_ACCPLAN PM_ACC 保養計畫資料 DEV 交付

- [x] 核對 THEIL `frmACCMaintenancePlan`／inline Designer、PM_ACCSOP ObjectFile launcher、`wsTHEIL.wsPM.LoadACCMaintenancePlan` 及 `MEStc_THEIL.clsPMBasis.LoadACCMaintenancePlan`；確認 Form 只以 SOP No 查活動計畫，Grid 排序 PMACCSOPNo／ACCNo／PMSerialNo，Adjust 把作用列傳入另一個 ObjectFile。
- [x] 完成 PM_ACCSOP 的 Plan Data 子視窗 Grid、欄位、作用列選取及 DEV 假資料日期調整。Correction：來源此 Form 不載入 Plan Log，Add／Edit 隱藏、Delete 為註解；Set 是父 PM_ACCSOP 的獨立按鈕。
- [x] 新增 [PM_ACCPLAN 規格與家用端 handoff](docs/modules/PM/PM_ACC保養計畫資料_PM_ACCPLAN.md)，更新 PM_ACCSOP 規格、索引、選單清冊、公司交接與兩端 TODO。PM403 重複 FunctionKey 依 FunctionNo／FormName 區分。
- [ ] `XX_TBLPMACCMAINTENANCEPLAN` 同版 Oracle DDL／metadata 缺件；桌機受保護 Oracle profile 不存在，未查 MESTEST、未猜欄型／CREATE-only。沿用 PM_ACCSOP／PM_ACCPLANSET 已列出的 DDL 請求，不重複索取。
- [x] 公司端未連 PostgreSQL、未實作正式 API/schema／migration／部署；完成靜態檢閱及 `git diff --check`，未執行 build／test／browser。下一步依清冊盤點其他尚缺 DEV／規格。

## 2026-12-03 功能清冊文字交叉盤點

- [x] 以 PowerShell 對完整清冊 553 個 Function rows，按 FunctionNo／名稱／FormName／ExecutionFile／FunctionKey 交叉比對 579 個模組 MD 與 808 個 Vue／TS／JS 檔；這比前一輪只檢查 525 個 FunctionKey 列完整。WPP05 `P_GOLDENMAP FILE MANAGEMENT` 已有 DEV 元件及 `/YMES/WIP/GoldenMapFileManage` route（以 FunctionKey `WPP05` 對應），不重做。詳 [全功能清冊補記](docs/MES_MENU_FUNCTION_INVENTORY.md)。此為索引／規格／route 字串檢查，不代表逐一重新驗收 553 個來源或 runtime。
- [x] 確認未掛 MenuItem 的 `COM_MESAPI`、測試工具 `TESTDLLWIPLBL0610`／`TESTEXEWIPLBL0610` 不是缺少的業務畫面；`WAFERBANK` vendor DLL 依先前決定取消。`IVB01`「來料庫房管理」是另一個 Industry Base 功能，不替代 CUSRECEIVE。
- [x] 再搜尋 C:／D: 程式與使用者目錄、File History、隱藏／忽略來源及回收桶；額外檢查 Documents 下的 CSiMES clone（22 refs）與回收桶完整 THEIL clone（60 refs）。`XX_TBLINVCUSRECEIVE` 在額外 CSiMES clone 僅命中 `clsProduct.LoadCustomerBIN` 的 PDCUSTOMERDEVICE BIN lookup，沒有收料 Form／Service／Core；詳 [CUSRECEIVE 來源盤點](docs/modules/INV/收料_CUSRECEIVE_來源盤點.md)。
- [ ] 公司端目前仍有 INV `CUSRECEIVE` 來源缺口；需取得部署同版 `frmIV_CUSReceive_THEIL`／DLL，或能證明同版的其他命名 Form／Service／Core 才能復刻。不能把歷史 BIN 查詢當收料交易，也不以 IVB01 推測 UI／schema。整套 YMES 未完成，正式 API／schema／migration／部署仍由家用端待辦追蹤。

## OEP01 工單半成品關聯表來源補證
- [ ] `TBLOEMOSEMIOUT` 的 Oracle DDL 與 PostgreSQL CREATE-only 已交付，家用端查遠端 YMES 目前缺表；不需重交兩份 DDL。請補確認該 DDL 與實際部署版一致，及提供同版 trigger 定義／啟用狀態、完整其他 index／FK、VARCHAR2 BYTE／CHAR 與來源 charset／NLS metadata；若無項目請明確註明核對結果。不需業務資料或憑證。

## 2026-12-03 WPI05 原始碼再盤點

- [x] 擴大掃描 `D:\iMES`、`D:\TP-iMes`、`D:\backup` 的 hidden／ignored 檔案，並查詢 CSiMES／THEIL Git 歷史與 Form／Service／Core 方法符號；找到的 WPI05 目標仍只有 DLL，歷史內亦沒有相應原始碼。
- [x] 確認 `STD/MESWin/EQP/EP_AccessoryBasis/frmAccessoryBasis.vb` 是 EP203 配件基本資料（`wsEQP`／`TBLEQPACCESSORYBASIS`），不屬 WPI05 `IC_FT_PKG` WIP 領用流程；不可拿來補 WPI05 來源。詳 [WPI05 規格](docs/modules/WIP/配件領用單維護作業.md)。
- [x] WPI05 已有 DLL IL 對照、Vue DEV 與 handoff；缺少指定 Form／Service／Core 原始碼，先保留缺口並依清冊繼續其他未完成項目。

## 2026-12-03 INV CUSRECEIVE 原始碼再盤點

- [x] 擴大至 `D:\iMES`、`D:\TP-iMes`、`D:\backup`、`D:\software`、Documents／Downloads，搜尋 `CUSRECEIVE`／Form 名稱／Customer Receipt 等檔名與原始碼符號；CSiMES／THEIL all-ref 精確路徑歷史及目前兩份 `Customer\Production` 以 `XX_TBLINVCUSRECEIVE` 等符號的窄範圍內容搜尋都沒有結果。較慢的 `git log -S` 內容搜尋已中止，故不能斷言所有不同命名的來源皆不存在。
- [x] 不以相似收料／進料功能推測 DEV UI、資料表或 schema；原接續 PM099 已完成，繼續盤點清冊其他未完成功能。詳 [CUSRECEIVE 來源盤點](docs/modules/INV/收料_CUSRECEIVE_來源盤點.md)。

## 2026-12-03 SYS SS604 監控節點日誌查詢公司端交付
- [x] PowerShell 5.1 核對 CSiMES／THEIL inline Form／Designer 同 SHA、Standard／Customer Production 的 CSiMES／THEIL wsSYS Service 同 SHA、Standard clsBasis_Query 同 SHA、CSiMES／THEIL Agent 同 SHA；追出首次觀測／狀態異動後寫 `tblSYSMonitorNodeLog` 的欄位與狀態語意。
- [x] 完成 `/YMES/SYS/MonitorNodeLogQuery` DEV 假資料唯讀畫面：節點 IP／名稱／NodeStatus／日期篩選、狀態色彩、ExceptionInfo／SendMail／NoticeGroupNo；表現 Form 的日期只傳日及按查詢才顯示結果，沒有呼叫 Agent／Service／API／SQL。
- [x] 新增 [SS604 規格與家用端唯讀 API/schema handoff](docs/modules/SYS/監控節點日誌查詢_SS604.md)，更新 App fallback menu／route、規格索引、選單清冊、兩端 TODO 與桌機交接。
- [ ] `tblSYSMonitorNodeLog` 同版可信 Oracle DDL／metadata 缺件；本桌機受保護 Oracle profile／attachment 不存在，未連 MESTEST、未猜欄型或 CREATE-only。家用端先確認 Agent 歷程表與既有 schema／migration，勿盲目重建。
- [x] 公司端未連 PostgreSQL、未實作／驗收正式 API/schema／migration／部署；完成靜態檢閱與 `git diff --check`，未執行 build／test/browser。舊 Core `Select *`、字串拼接、無日期必填／排序／分頁；下一步依清冊盤點尚未完成的功能。

## 2026-12-03 SYS SS603 監控程序日誌查詢公司端交付
- [x] PowerShell 5.1 核對 CSiMES／THEIL inline Form／Designer 同 SHA、CSiMES Standard／Customer Production／THEIL wsSYS Service 同 SHA、Standard／THEIL Query Core 同 SHA、CSiMES／THEIL Agent 同 SHA；追出 `tblSYSMonitorLog` 新增、狀態變化條件及寫入欄位。
- [x] 完成 `/YMES/SYS/MonitorServiceLogQuery` DEV 假資料唯讀畫面：節點 IP／名稱／程序名稱／MonitorType／日期條件、狀態色彩、SendMail／NoticeGroupNo／ExceptionInfo、SerialNo 排序。保留 Form 日期只傳日、Core 含界整日的行為；沒有呼叫 Service、Agent、NLog、API 或 SQL。
- [x] 新增 [SS603 規格與家用端唯讀 API/schema handoff](docs/modules/SYS/監控程序日誌查詢_SS603.md)，更新 App fallback menu／route、規格索引、選單清冊、兩端 TODO 與桌機交接。
- [ ] `tblSYSMonitorLog` 同版可信 Oracle DDL／metadata 缺件；本桌機受保護 Oracle profile／attachment 不存在，未連 MESTEST、未猜欄型或 CREATE-only。確認此 Agent 寫入表與家用端現有 schema／migration，勿盲目重建。
- [x] 公司端未連 PostgreSQL、未實作／驗收正式 API/schema／migration／部署；完成靜態檢閱與 `git diff --check`，未執行 build／test/browser。舊 Core `Select *` 無條件上限，家用端唯讀 API handoff 要求必填日期範圍、授權與分頁。下一項 SYS SS604「監控節點日誌查詢」。

## 2026-12-03 SYS SS602 監控程序設定公司端交付
- [x] PowerShell 5.1 核對 CSiMES／THEIL 六個 Form／Designer 同 SHA、CSiMES Standard／Customer Production／THEIL wsSYS 同 SHA、Standard／THEIL Query／Core 同 SHA；追查四張設定表、CRUD／DataStamp、Agent 狀態／排程、檔案／HTTP／異常規則消費。
- [x] 完成 `/YMES/SYS/MonitorServiceBasis` DEV 假資料：主檔搜尋與 Add／Edit／Copy／Delete，File／InterFace／Error 明細 CRUD、身份欄位鎖定、DataStamp 示意、Agent 狀態唯讀及異常表欄位合成目錄。沒有呼叫 Service、SQL、HTTP、檔案系統或 Agent。
- [x] 新增 [SS602 規格與家用端 handoff](docs/modules/SYS/監控程序設定_SS602.md)，更新規格索引、選單清冊、兩端 TODO 與公司端交接。
- [ ] `tblSYSMonitorBasis`、`tblSYSMonitorFile`、`tblSYSMonitorInterFace`、`tblSYSMonitorErrorBasis` 缺同版可信 Oracle DDL／metadata；本桌機受保護 Oracle profile／attachment 不存在，未連 MESTEST、未猜欄型或 CREATE-only。家用端需合併核對 SS601 節點相關表。
- [x] 公司端未連 PostgreSQL、未實作正式 API/schema／migration／部署；靜態檢閱與 `git diff --check` 完成，未執行 build／test/browser。Agent 動態錯誤 SQL 風險已交接。SS603 已接續完成。

## 2026-12-03 SYS SS601 監控節點設定公司端交付
- [x] 家用端 PPK／SSH 唯讀核 `ymes`／5432／system ID `7483802566828922547`：全 schema（含非系統）的 `pg_class` relation 與 `pg_type` 中，六張監控表同名／去底線等價物件均缺；`YMES.tblusrgroupbasis` 已存在、10 欄、PK `(groupno)`，app 表級 CRUD 與 10 欄欄級 SELECT 均無。未讀業務列或改庫，不涵蓋其他資料庫。群組沿用既有參考，不重索 DDL 或重建；六張監控表缺件維持下列待辦。
- [x] 以 PowerShell 5.1 核對 CSiMES／THEIL inline Form／Designer／Basis Def／Detail Def 同 SHA；確認 CSiMES Standard／Customer Production／THEIL 的 wsSYS Service 與 Standard／THEIL clsBasis_Query／clsBasis_UPD 同 SHA。追出主檔 CRUD／Copy、明細 Add／Delete、DataStamp、重複鍵／輸入驗證及刪除相依表。
- [x] 完成 /YMES/SYS/MonitorNodeBasis DEV 假資料頁：主檔搜尋與 CRUD／Copy／多選 Delete，監控對象新增／刪除，通知群組選取、來源驗證、重複防護與 DataStamp 模擬。未呼叫 Service／SQL／Oracle／PostgreSQL。
- [x] 新增 SS601 規格，更新選單清冊、規格索引、公司端交接及家用端待辦。
- [ ] tblSYSMonitorNodeBasis、tblSYSMonitorNodeDetail 與 tblSYSMonitorBasis、tblSYSMonitorInterFace、tblSYSMonitorFile、tblSYSMonitorErrorBasis 缺同版可信 Oracle DDL／metadata；本桌機受保護 Oracle profile／attachment 不存在，未連 MESTEST、未猜欄型或 CREATE-only。
- [x] 公司端未連 PostgreSQL、未實作正式 API/schema／migration／部署；完成靜態檢閱與 git diff --check，未執行 build／test/browser。SS602 已接續完成。

## 2026-12-03 SYS SS508 連線狀況 DEV 交付
- [ ] 請提供與實際部署版對應的 `iMESUserManager.clsUSRLoginInfo` Core source／PDB 或可核證版本之實作證據：`ShowLoginInfo`／`LoadLoginInfo` 的資料來源、查詢欄位與 filter、登入／idle 時間更新；`ClearLoginInfo` 的目標唯一識別、filter、交易、失敗及部分成功／撤銷語意；`GetLicenseInfo` 可公開摘要欄位與來源。確認實際 backing object 後再提供其同版 Oracle DDL、欄位／鍵／索引／trigger metadata 與 server Function／資料範圍授權、審計契約；不需提供憑證、license 原文或業務／session 資料。`TBLLOGININFO.LOGINSOURCE` 僅 ValueList key，不能推定 backing table。
- [x] 核對三份同版 WinForms inline Form／Designer、Standard／THEIL `wsUSR.LoadLoginInfo`／`GetLicenseInfo`／`ClearLofinInfo` Service；反射確認 `iMESUserManager.dll` Core public method signatures。
- [x] 完成 `/YMES/SYS/ConnectionMonitor` DEV：license summary、在線 session 欄位、60 秒假自動刷新、單／多選、刪除確認、5 分鐘 idle 標紅；新增 [SS508 規格](docs/modules/SYS/連線狀況_SS508.md)，更新 App fallback menu／route、索引與交接。
- [ ] `iMESUserManager.dll` Core source／PDB 不在 checkout；`TBLLOGININFO.LOGINSOURCE` 是 Form ValueList key，不代表 Core 實際查詢表。沒有可核同版 Oracle DDL／metadata，桌機受保護 profile 不存在，未查 MESTEST、未猜 CREATE。家用端先找部署版 session provider／核 live schema，再定正式 API。
- [x] DEV Delete 只移除記憶體假資料；Production wrapper 不接 Service。未連 PostgreSQL、未實作正式 API/schema／migration／部署；完成靜態檢閱，未執行 build／test/browser。SS509、SS510、SS511、SS512、SS513 已接續完成；下一項依 FunctionKey 清冊 SYS SS601「監控節點設定」。

## 2026-12-03 RTP01 WaferMap 報表查詢 DEV 交付
- [x] 直接核對 THEIL inline Form／MAP Viewer Designer、`IC_CP_PKG.wsWIP`、`clsLot` 與 `clsWaferExportHanlder`；記錄 Final／History、EndTestTime、Lot 關聯、MAPText Viewer、Excel 匯出和擴充 Bin 呼叫的來源差異。
- [x] 完成 `/YMES/RPT/WaferMapReport` DEV：條件 checkbox、Final／History、結果表、MAP 文字與字級縮放、多選匯出守門及 CSV 假匯出；新增 [RTP01 規格](docs/modules/RPT/WaferMap報表查詢_RTP01.md)，更新 App、規格索引與交接。
- [ ] Wafer Summary／Map／Bin Define／Lot／Customer／OP／擴充 Bin 等同版 Oracle DDL／metadata 缺件；桌機受保護 Oracle profile 不存在，未查 MESTEST、未猜 CREATE。現行擴充 Bin Service 未帶 wafer keys，Core 會全表讀取；正式 API 必須限定本次選取複合 key。
- [x] 公司端未連 PostgreSQL、未做正式 API/schema／migration；完成靜態檢閱與 `git diff --check`，未執行 build／test/browser。接著依清冊盤點下一個尚未完成項目並持續開發。
- [ ] RTP02 晶圓視覺化請依同部署版 Form／Designer 與 Service 確認結束時間選擇的秒數和傳入值：預設是否為 23:59:59、使用者選定其他 HH:mm 時是否涵蓋整分鐘、Core `EndTestTime <=` 的實際精度；不需業務資料或憑證。

## 2026-12-03 RTP02 晶圓視覺化報表 DEV 交付
- [ ] 家用 YMES 唯讀 catalog 確認 `TBL_CPWIPWAFERMAP`、`TBL_CPWIPWaferParameter` 同名／去底線 relation 與 type 均缺，repo 尚無可信 DDL；請提供同版 Oracle 原生 DDL、逐欄 BYTE／CHAR、NULL/default、PK／UK／FK、完整 index 與 trigger metadata。Summary／Bin Definition／System Bin 沿用 RTP03 既有補件，不重複提供；另確認實際 Program lookup 和 Contact Attribute 的表／欄位及 join，勿提供業務資料或憑證。
- [x] 核對 inline Form／Designer、`wsWIP.LoadCPWIPWaferBINSummaryRPT`／`LoadWaferMapBysummaryPlus`、`clsLot`、Program Bin lookup 與 `clsWaferExportHanlder` 單片／多片匯出限制。
- [x] 完成 `/YMES/RPT/WaferVisualizationReport` DEV：checkbox 篩選、Final／History、日期、結果選取、Wafer Map、Bin 色彩、Single／Multi Page 假匯出；新增 [RTP02 規格](docs/modules/RPT/晶圓視覺化報表_RTP02.md)，更新 App、索引、handoff 與兩端 TODO。
- [ ] Wafer Summary／Map／Bin Define／Parameter／System Bin 等共享表同版 Oracle DDL／metadata 缺件；受保護 Oracle profile 不存在，未查 MESTEST、未猜 CREATE。家用端先核 YMES live schema／migration 與複合 Wafer key，再定義唯讀 API／匯出契約。
- [x] 公司端未連 PostgreSQL、未做正式 API/schema／migration；未執行 build／test/browser。RTP01 已接續完成；下一個未復刻 FunctionKey 依清冊為 SYS SS508「連線狀況」。

## 2026-12-03 RTP03 晶圓缺陷報表 DEV 交付
- [x] 核對 THEIL inline Form／Designer、`IC_CP_PKG.wsWIP.LoadProbingLog_Ext`／`LoadCPWIPWaferBinDefine`、Core `clsLot` 查詢、動態 BIN 與 Fail Bin Pareto 流程。
- [x] 完成 `/YMES/RPT/WaferDefectChart` DEV：查詢條件／必要欄位驗證、Customer／CP_PROBE OP lookup、Final／History、EndTestTime、結果 grid、單列 Fail Bin 圖表、CSV／SVG 假資料匯出；新增 [RTP03 規格](docs/modules/RPT/晶圓缺陷報表_RTP03.md)，更新 App、索引、交接與兩端 TODO。
- [ ] `tbl_CPWIPWAFERBINSUMMARY`、`tbl_CPSYSBin`、`tbl_PWIPWaferBin_Ext`、`tbl_CPWIPWaferBinDefine` 同版 Oracle DDL／metadata 缺件；本機受保護 Oracle attachment 不存在，未查 MESTEST、未猜 CREATE。家用端先比對 YMES live schema／migration，再確認正式唯讀 API 使用的表與 BIN 擴充邏輯。
- [x] 公司端未連 PostgreSQL、未做正式 API/schema／migration；未執行 build／test/browser。RTP03 與 RTP02 已完成公司端交接，目前下一項依清冊 RTP01。
- [ ] PM_載具保養回收請一併協助尋找同部署版 `CarrierApi.GetRecycleGroupCandidates`／`CreateRecycleGroup` server Controller、Service、SQL／外部呼叫及部署版本；確認資料來源與 owner 後提供相關原生 DDL／metadata、CanSelect、分組編號、交易與重送語意。CarrierApi 專案線索沿用載具批次保養既有請求；不需憑證或業務資料。

## 2026-12-03 XX_PMACCRECYCLEGROUP_THEIL PM_ACC 保養回收 DEV 交付
- [ ] 請協助尋找同部署版 `AccessoryApi.GetRecycleGroupCandidates`／`CreateRecycleGroup` server Controller、Service、SQL／外部呼叫與部署版本，確認資料來源後提供原生 DDL／metadata、CanSelect、分組編號、交易及重送語意；共用 AccessoryApi 專案線索沿用 PM_ACC 批次保養待辦，不需憑證或業務資料。
- [x] 核對 THEIL frmACCRecycleGroup／Designer：AccessoryNo、GetAnsNo、GetGroupNo、CanSelect、掃碼／Enter／Add、雙擊加入、重複防護、Refresh、Confirm Group 與 AccessoryApi DTO。
- [x] 完成 /YMES/PM/AccRecycleGroup DEV：候選／已選配件清單、掃碼／輸入、多選確認與登入者隔離 localStorage。新增 [PM_ACC 保養回收規格](docs/modules/PM/PM_ACC保養回收功能_XX_PMACCRECYCLEGROUP_THEIL.md)，更新 App 路由、索引、清冊、handoff 與兩端 TODO。
- [ ] 本機未找到 AccessoryApi endpoint server Controller／Service／Repository／SQL／Core。家用端取得部署版 server source，核對候選與 CanSelect、群組建立 side effect、授權、部分成功、交易、冪等及 DTO。
- [ ] 資料物件／owner 未知，桌機無受保護 Oracle profile；未查 MESTEST，未猜 DDL／CREATE-only。確認後端資料來源後再交可信 schema handoff。THEIL Form 使用 HttpClient；DEV_SILVA 同 Form 使用 COM_MesApiClient wrapper，部署版本待核。
- [x] 靜態檢閱與 git diff --check；未執行 build／test/browser，未連 PostgreSQL／未做正式 API/schema。PM_JACK 與 PM303 共用 frmPMWoFinish／PM_WOFinish_EQM_THEIL.dll；App 已將 PM_JACK 路由至既有 WorkOrderFinish 頁，不另複刻 UI。

## 2026-12-03 XX_PMCARRIERRECYCLEGROUP_THEIL PM_載具保養回收 DEV 交付
- [x] 核對 THEIL frmCarrierRecycleGroup／Designer：候選載具雙 Grid、掃碼／Enter／Add、雙擊加入、CanSelect 檢查、重複防護、Confirm Group 與 Refresh；確認 Form 直接呼叫 CarrierApi。
- [x] 完成 /YMES/PM/CarrierRecycleGroup DEV：候選／已選清單、輸入掃碼、雙擊加入、確認模擬群組、結果更新與登入者隔離 localStorage。新增 [PM_載具保養回收規格](docs/modules/PM/PM_載具保養回收功能_XX_PMCARRIERRECYCLEGROUP_THEIL.md)，更新索引、清冊、handoff 及兩端 TODO。
- [ ] 本機 D:\TP-iMes、D:\iMES、D:\YMES 未找到 CarrierApi endpoint server Controller／Service／Repository／SQL／Core。家用端取得部署版 server source，核對候選條件與 CanSelect、群組建立 side effect、權限、部分成功、交易、冪等與 DTO 回應。
- [ ] 後端資料物件及 owner 未知；桌機無受保護 Oracle profile，本次未查 MESTEST、未猜 DDL／CREATE-only。確認 server side effect 與儲存來源後再提供可信 schema handoff。
- [x] 靜態檢閱與 git diff --check；未執行 build／test/browser，未連 PostgreSQL／未做正式 API/schema。下一項依清冊 XX_PMACCRECYCLEGROUP_THEIL「PM_ACC 保養回收功能」。

## 2026-12-03 XX_PMACCBATCHMAINTENANCE_THEIL PM_ACC 批次保養 DEV 交付
- [ ] PM_ACC 批次保養請協助尋找同部署版 AccessoryApi server 專案／repo 或 DLL/PDB 與呼叫設定，提供 GetGroupMaintenanceList／ConfirmGroupMaintenance 的 Controller、Service、SQL／SAP 邊界及版本線索；確認 backing store 後補相關原生 DDL／metadata、更新範圍、交易、錯誤與重送語意。不需憑證或業務資料；找不到請記錄缺件。
- [x] 核對 THEIL `frmACCBatchMaintenance`／Designer 與 HTTP consumer；確認 dates、BeGroupMainten=Y、GetGroupNo／GetAnsNo、AccessoryCount／AccessoryNo、user／SAP parameters 與 API DTO。
- [x] 完成 `/YMES/PM/AccBatchMaintenance` DEV：日期／Y 篩選、群組／配件雙 Grid、多選、確認後 refresh 與 localStorage 假資料。新增 [PM_ACC 批次保養規格](docs/modules/PM/PM_ACC批次保養_XX_PMACCBATCHMAINTENANCE_THEIL.md)，更新索引、清冊、handoff 及兩端 TODO。
- [ ] Form 直接呼叫 `api/AccessoryApi/GetGroupMaintenanceList`／`ConfirmGroupMaintenance`；本機 `D:\TP-iMes`、`D:\iMES`、`D:\YMES` 未找到 server Controller／Service／Repository／SQL/Core。家用端取得部署版 server source，確認真正的 side effect、資料來源、交易、授權／SAP 邊界、部分成功／冪等及 RowsAffected；DEV 設 BeGroupMainten=Y 並改時間只是明示假設。
- [ ] 未知實際 backing table／外部資料來源，桌機無受保護 Oracle profile；沒有連 MESTEST，未猜 DDL／CREATE。確認 server 物件及 owner 後再查可信 metadata／migration。
- [x] 靜態檢閱與 `git diff --check`；未執行 build／test/browser，未連 PostgreSQL／未實作正式 API/schema。下一項依清冊 `XX_PMACCRECYCLEGROUP_THEIL`「PM_ACC 保養回收功能」。

## 2026-12-03 XX_PMCARRIERBATCHMAINTENANCE_THEIL PM_載具批次保養 DEV 交付
- [ ] 請公司端協助尋找同部署版 `CarrierApi` 的 server repo、專案路徑或 DLL/PDB 與呼叫設定，提供 `GetGroupMaintenanceList`／`ConfirmGroupMaintenance` 的 Controller、Service、SQL／外部 SAP 呼叫及版本線索；確認 backing store 後再提供相關原生 DDL／metadata、查詢條件、更新範圍、交易與重送語意。不要提供憑證或業務資料；若無法取得請記錄缺件。
- [x] 找到並核對 THEIL `frmCarrierBatchMaintenance`／Designer；確認日期、BeGroupMainten=Y、雙 Grid、多選、API request／response、使用者及 SAP runtime parameter。
- [x] 完成 `/YMES/PM/CarrierBatchMaintenance` DEV：日期篩選、Y 過濾、群組／載具明細、批次確認、結果 refresh 與 localStorage 假資料。新增 [PM_載具批次保養規格](docs/modules/PM/PM_載具批次保養_XX_PMCARRIERBATCHMAINTENANCE_THEIL.md)，更新清冊、索引、handoff 及兩端 TODO。
- [ ] Form 直接呼叫 `api/CarrierApi/GetGroupMaintenanceList`／`ConfirmGroupMaintenance`；在 `D:\TP-iMes`、`D:\iMES`、`D:\YMES` 未找到 endpoint server Controller／Service／SQL/Core。家用端取得正式 server repo／部署版本後確認資料來源、更新欄位、授權、SAP 邊界、交易／冪等與 RowsAffected；目前 DEV 的 Y／時間更新只是可見假設。
- [ ] 後端 source 未提供 backing table 名稱，桌機亦無受保護 Oracle profile；未查 MESTEST、未猜 DDL／CREATE。先確定 owner／system，再以可信 metadata／migration 核欄位、鍵、索引與 trigger。
- [x] 靜態檢閱與 `git diff --check`；未執行 build／test/browser，未連 PostgreSQL／未實作正式 API/schema。PM_ACC 批次保養已完成，接著依清冊 `XX_PMACCRECYCLEGROUP_THEIL`。

## 2026-12-03 PM_ACCSOPBATCH PM_ACC SOP 批次複製 DEV 交付
- [x] 核對 THEIL Form／inline Designer、`wsPM.LoadACCTypeSOPBasis`／`ExeACCTypeSOPBatchCopy`、`clsPMBasis.AddACCTypeSOPBasis`／`ExeACCTypeSOPBatchCopy`／`GenACCMaintenancePlan` 及 XML helper。
- [x] 完成 `/YMES/PM/AccSopBatchCopy`：年度／類別篩選、多選、目標年度與 PlanLaunchDate 驗證、排程預覽、DEV SOP／計畫列複製；由 PM_ACCSOP BatchCopy 按鈕或選單進入。新增 [PM_ACCSOPBATCH 規格](docs/modules/PM/PM_ACC%20SOP%20批次複製_PM_ACCSOPBATCH.md)，更新索引、清冊、handoff 與兩端 TODO。
- [ ] Form 封裝 `<eqpsop>`、Service 解析 `<accsop>`，來源清單可能被忽略且仍回報 success；家用端核部署版並統一 payload，空清單明確拒絕。Core 對每來源 SOP 分別執行 SQL，逐筆失敗累加 ErrMsg；家用端核交易／rollback／partial commit。
- [ ] 請以同部署版 Form／Service assembly 與設定確認實際 XML 節點及空清單回應、錯誤訊息與成功狀態，並核 `ExecuteSQLNoneQuery_UPD` 逐 SOP 的交易／部分失敗／rollback、重送、編號及零日期規則；確認月／年固定日期在 PlanLaunchDate 與當日的判斷。SOP、Plan、頻率與年度表的 Oracle DDL／metadata 沿用本檔 PM_ACCPLANSET、PM099、PM506、SS205 既有請求，不重複索取；不需業務資料或憑證。
- [ ] 桌機沒有受保護 Oracle profile，未取得客製 SOP／maintenance plan、年度／頻率表可信 Oracle DDL／metadata，未猜 CREATE、未連 MESTEST。家用端核 live PostgreSQL schema／既有 migration、欄位／鍵／索引／trigger，產出 CREATE-only migration。
- [x] 靜態檢閱與 `git diff --check`；未執行 build／test/browser，未連 PostgreSQL／未實作正式 API/schema。PM_載具批次保養、PM_ACC 批次保養均已交付，接著依清冊 `XX_PMACCRECYCLEGROUP_THEIL`。

## 2026-12-03 PM_ACCSOP PM_ACC SOP 設定 DEV 交付
- [x] 核對 THEIL 主 Form／inline Designer、Def、wsPM Add/Edit/Delete/Load／BatchCopy Service 與 clsPMBasis Core；確認 lookup 與 PM_ACC 計畫下游。
- [x] 完成 /YMES/PM/AccSopBasis 假資料 SOP 清單、Add／Copy、來源 Edit no-op 提示、multi-delete／Plan Log ExecuteState=5 歸檔、Plan Data／Set 入口與重設；新增 [PM_ACCSOP 規格](docs/modules/PM/PM_ACC%20SOP%20設定_PM_ACCSOP.md)並更新索引、清冊、handoff 及兩端 TODO。
- [ ] 來源 Edit Service 將 Core 更新呼叫註解但仍回報 success；搜尋條件亦未送入主查詢 request。桌機受保護 Oracle profile 不存在，客製 SOP／Plan／Plan Log DDL／metadata 未取得、未猜 CREATE。家用端先核部署版本並確認修正契約。
- [ ] 請以同部署版 Form／Service assembly 與設定核實 `EditACCTypeSOPBasis` 是否仍為 no-op 但回 success、搜尋條件是否確實未傳，以及修正後允許更新欄位、DataStamp／row-count 衝突與回應；另核 Add／Copy 的 `PMEQPSOPNo` 產生與重送語意。請核 `DelACCTypeSOPBasis` 實際呼叫的 `ExecuteSQLNoneQuery_ChkRowCount` 版本、活動 Plan 寫入 Log（ExecuteState=5）後刪 Plan／SOP 的交易、影響列數與失敗回復，及逐筆多選刪除中途失敗時已成功項目的處理；不需業務資料或憑證。`XX_tblPMACCTypeSOPBasis` DDL／metadata 沿用本檔 PM_ACCPLANSET、ACC Plan／Log 沿用 PM099 開立段，`TBLPMFrequencyBasis`／`TBLPMSOPBasis` 沿用 PM506、`TBLSYSYearDefinitionBasis` 沿用 SS205；repo 已有設備狀態／配件類別 source DDL，不重複索取。請核部署版 `LoadAccessoryType`、設備狀態控制 lookup 的實際來源及狀態預設規則，若另有未交對象再提供其同版結構。
- [x] 靜態檢閱與 git diff --check；未執行 build／test/browser，未連 PostgreSQL／未實作正式 API/schema。PM_ACCSOPBATCH、PM_載具批次保養、PM_ACC 批次保養均已交付，接著依清冊 `XX_PMACCRECYCLEGROUP_THEIL`。

## 2026-12-03 PM_ACCPLANSET PM_ACC 保養計畫設定 DEV 交付
- [x] 核對 THEIL Form／inline Designer、THEIL／標準 wsPM Service／Core 與 CheckWorkTime；完成 /YMES/PM/AccMaintenancePlanSet 三清單、多選配件、日期預覽、重展／工單／日期提示、假行事曆及報表互動。
- [x] 新增 [PM_ACCPLANSET 規格](docs/modules/PM/PM_ACC保養計畫設定_PM_ACCPLANSET.md)，更新索引、清冊、handoff 與兩端 TODO。記錄 CheckPlanWithWorkTime 路由歧異及零日期只刪不插風險。
- [ ] 桌機指定 Oracle attachment 不存在；未連 MESTEST、未猜 DDL／CREATE-only。家用端需核正式 Service 路由、表結構及交易契約。
- [ ] 請以同部署版 Oracle 唯讀提供 XX_tblPMACCTypeSOPBasis 原生 DDL／完整 dictionary metadata：owner／synonym、逐欄型別／長度與 BYTE／CHAR／來源 charset、NULL／default、PK／UK／FK、完整 index 鍵序、trigger 定義及狀態；不讀業務列、不執行 DDL／DML。ACC Plan／Log 沿用本檔 PM099 開立段、TBLPMFrequencyBasis 沿用 PM506、TBLSYSYearDefinitionBasis 沿用 SS205，已有 TBLEQPACCESSORYBASIS source DDL 不重交；請由部署版 CheckWorkTime 確認實際日曆表／對象，TBLUSRWorkTime／Template 缺件沿 UR204／UR203，不推定其為唯一來源。
- [ ] 請核部署版 InvokeSrv(wsPM.CheckPlanWithWorkTime) 實際解析的 Service assembly／方法及版本，與 THEIL.wsPM.UpdACCMaintenancePlan 是否同版及預期業務對象；確認預覽是否應依所選配件、PlanLaunchDate、WorkTimeObjNo／ACTUALTIME=0、週末／假日／缺日曆資料與標準路徑非零結果篩除意圖。另核實展開／重展 SerialNo 預留、依 SOP／配件先刪後插與零日期只刪不插、舊計畫歷史、已開工單確認、row-count／併發／重送與 rollback 交易；repo 邏輯不等於部署契約。不需業務資料或憑證。
- [x] 靜態檢閱及 git diff --check；未執行 build／test/browser，未連 PostgreSQL／未實作正式 API/schema。PM_ACCSOP 與 PM_ACCSOPBATCH 均已交付，接續 `XX_PMCARRIERBATCHMAINTENANCE_THEIL`。

## 2026-12-03 PM_ACCPLANADJ PM_ACC 保養計畫調整 DEV 交付
- [x] 直接核對 THEIL Form／Def、標準 wsPM.Load/Edit/MoveEQPMaintenancePlan 與標準 clsPMBasis，再比對 THEIL Load/Edit/MoveACCMaintenancePlan／XX_tblPMACC... Core；確認 Form 實際呼叫一般設備計畫方法，ACC 專用 API 未被呼叫。
- [x] 完成 /YMES/PM/AccMaintenancePlanAdjust Vue DEV：設備／年度／月份、年度區間假查找、月曆頻率／Priority、指定日期計畫明細及日期調整。取消 DEV 顯示來源 drPlan(0) 取值缺陷並加確認；依可讀舊 helper 順序模擬批次最後刪同序號全部 Log 的結果，明示部署 helper 未核實。
- [ ] 一般 Equipment Plan 與 THEIL ACC Plan 直接表的可信 Oracle DDL／metadata 均未在 repo 找到；本機沒有受保護 Oracle profile，未連 MESTEST／未猜 CREATE。家用端先核生產 wsPM alias、Form／DLL 版本及功能預期對象，再決定 API／schema。
- [ ] 請以同部署版本的設定、Form 與 Service assembly 證據，確認 InvokeSrv(wsPM.*) 實際載入的 DLL／版本、Load/Edit/MoveEQPMaintenancePlan 是否被重新導向至 THEIL ACC、正式業務對象為設備或配件；若沒有映射請明列。請核實實際啟用的 ExecuteSQLNoneQuery_ChkRowCount 實作及部署版本：insert Log → delete active → delete 同 SerialNo 全部 Log 是否依序執行、影響列數檢查、交易／rollback、已有 Log 時的結果及預期保留歷史；目前僅有註解舊 helper，不能當成 runtime 證據。另確認同日相同頻率多筆時的目標識別、來源 drPlan(0) 取消與產品期望選中 SerialNo 的差異、日期精度與編輯 row-count／併發語意。不需業務資料或輸出連線憑證。設備 Plan／Log DDL 沿用本檔 PM502／PM506、ACC Plan／Log DDL 沿用 PM099 開立段，Frequency 與 Year Definition 分別沿用 PM506／SS205，不重複索取。
- [x] 新增 PM_ACCPLANADJ 規格及取消風險 handoff，更新索引、清冊與兩端 TODO；靜態檢閱，未執行 build／test/browser 或連 PostgreSQL。後續 PM_ACCPLANSET 已交付，接續 PM_ACCSOP。

## 2026-12-03 PM099 PM_ACC 配件保養工單結案 DEV 交付
- [x] 核對 THEIL 主 Form／inline Designer、回報子窗、`THEIL.wsPM.RepayForACCWoDetail` 與 `clsPMBasis.RepayForWoDetail`；確認只回報 WOStatus=2，PM Order 另更新 Plan Log，REQ 不更新，所有明細完成才移入歷史。
- [x] 完成 `/YMES/PM/AccWorkOrderFinish` DEV 假資料 UI：主從查詢、單筆／整張回報、日期時間、選填說明、早於 ReleaseDate 確認提示、SOP 唯讀與 PM／REQ 分流；更新 [PM099 結案規格](docs/modules/PM/配件保養工單結案_PM099.md)、索引、清冊、handoff 及家用待辦。
- [ ] PM_ACC Basis／Detail／MaintenancePlanLog／History 表可信 Oracle DDL／metadata 缺件；本機無受保護 Oracle profile，未連 MESTEST、未猜 CREATE。家用端需核 live schema／migration，特別確認多筆更新與歷史搬移的交易邊界。
- [ ] 請補同部署版本 `XX_TBLPMACCWOBASIS_HIS`、`XX_tblPMACCWODetail_HIS` 的 Oracle 原生 DDL／dictionary metadata：逐欄型別、長度及 BYTE／CHAR、來源 charset、NULL／default、PK／UK／FK、完整 index 鍵序與 trigger 定義／狀態；確認現行主明細到歷史表的欄位映射、歸檔條件及多筆回報／Plan Log／歷史搬移的交易範圍、失敗回復與重複提交語意。只查結構與程式契約，不需業務資料；現行四張 PM_ACC 主明細／計畫表的 DDL 沿用本檔開立段既有要求，不重複索取。
- [x] 靜態檢閱與 `git diff --check`；未執行 build／test/browser，依公司端限制未連 PostgreSQL／未實作正式 API/schema。接著依選單清冊盤點下一項尚未復刻功能並持續開發。

## 2026-12-03 PM099 PM_ACC 配件保養工單開立 DEV 交付
- [x] 直接核對 THEIL 主 Form／inline Designer、建立與明細子窗、THEIL `wsPM` Service／`clsPMBasis` Core；另核對通用 `wsPM`／`clsPMBasis` 的核准、刪除、明細編輯 SQL，確認其仍寫標準 `tblPM...` 而 THEIL 查詢／新增寫 `XX_tblPMACC...`。此來源落差已明列，DEV 不呼叫正式服務。
- [x] 完成 `/YMES/PM/AccWorkOrderBasis` Vue DEV 假資料：PM 計畫轉工單、REQ 特殊需求、狀態分頁、主從清單、核准／刪除保護、Unfrozen 明細編輯／刪除、SOP 檢視；PM Order 與 REQ Order 依來源分流狀態與欄位。
- [ ] PM_ACC 主檔、明細、maintenance plan／log 及配件 SOP 來源的可信 Oracle DDL／metadata 未取得；本機指定受保護 attachment 不存在，未連 MESTEST，未猜 CREATE。家用端應先確認 View／Trigger／版本部署是否解決通用 mutation 與 PM_ACC 表名落差，再規劃正式 API。
- [ ] 請提供同部署版本 `XX_tblPMACCWoBasis`、`XX_tblPMACCWoDetail`、`xx_tblpmaccmaintenanceplan`、`xx_tblpmaccmaintenanceplanlog` 及實際使用的配件／標準 SOP Basis、Item、Tool、Substitution lookup 之完整 Oracle DDL／metadata：欄位型別、長度與 BYTE／CHAR、charset、NULL/default、PK／UK／FK、index 鍵序及 trigger 定義／狀態。請核實 THEIL 查詢／新增寫 `XX_tblPMACC...`，而通用 approve／delete／detail mutation 指向 `tblPMWoBasis`／`tblPMWoDetail` 的實際服務路由與 View／Trigger 映射、部署版本及交易範圍；若沒有映射請明確註明。僅查結構與來源，不需業務資料；既有 `TBLEQPACCESSORYBASIS` source DDL 已在 repo，無須重交。
- [x] 新增 [PM099 配件保養工單開立規格](docs/modules/PM/配件保養工單開立_PM099.md)，更新清冊、索引、handoff 與兩端 TODO；完成靜態檢閱及 `git diff --check`，未執行 build／test/browser。後續 `XX_PMACC_WOFINISH`（PM_ACC 配件保養工單結案）已接續完成。

## 2026-12-03 PM099 PM_ACC 配件保養工單下線 DEV 交付
- [x] 找回 THEIL 專屬來源並核對 Form／inline Designer、`THEIL.wsPM` Service 與 `clsPMBasis` Core；確認查詢僅列 IssueState=2 且有 WOStatus=1 明細，PM Order 下線更新 Plan Log，設備狀態及設備 PM 累計更新已停用。
- [x] 完成 `/YMES/PM/AccWorkOrderRelease` Vue DEV：多條件查詢、主從 Grid、五種狀態篩選、SOP 唯讀檢視、Release／Release All、PM Plan Log 假更新；與通用 PM302 分開，不連正式 API。
- [ ] PM_ACC 三張直接表及 SOP 來源的可信 Oracle DDL／metadata 未取得；筆電指定 attachment 在此桌機不存在，repo 也沒有 source DDL。未連 MESTEST、未猜欄位型別／CREATE SQL。詳 [PM099 配件工單下線規格](docs/modules/PM/配件保養工單下線_PM099.md)。
- [x] 更新清冊、索引、handoff 與兩端待辦；完成靜態檢閱與 `git diff --check`，未執行 build／test/browser。`XX_PMACC_WOBASIS` 後續已完成；目前接續 `XX_PMACC_WOFINISH`（PM_ACC 配件保養工單結案）。

## 2026-12-03 INV CUSRECEIVE 原始碼缺件盤點
- [x] 依清冊確認 `CUSRECEIVE`／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL.dll`。PowerShell 遞迴搜尋 `D:\TP-iMes`、`D:\iMES` 檔名皆無結果；標準 `MESWin`／`MESws_STD`／`MESkc` 內容搜尋也沒有 Form／Service／Core 命中。
- [x] 缺少直接來源，未以類似收料或進料功能推測畫面、表名、DDL 或 API，未做 Vue 假頁。詳 [來源盤點](docs/modules/INV/收料_CUSRECEIVE_來源盤點.md)。若取得 `IV_CUSReceive_THEIL.dll` 或同版原始碼再補做。
- [x] 依「缺來源記錄後繼續」略過本項，接續 PM `XX_PMACC_WOBASISRELEASE`；`frmPMWORelease` 原始碼已在 `D:\TP-iMes\DEV_SILVA\STD\MESWin\PM\PM_WORelease` 找到。

## 2026-12-03 EMS ACC STATE CHANGE DESCRIPTION 配件狀態原因輸入 DEV 交付
- [x] 核對 `ES_AccessoryStateMonitor` 與 `ES_AccessoryStateMonitorByEQP` 呼叫點、`frmACCStateChangeDescription` inline Designer、`wsEQP`／`wsEMS`／`wsQC`、`clsAccBasis`／`clsAccState`／`clsQCBasis`；確認 ReasonType=8、跨分類勾選、描述產生、OK 必填、狀態權限與 current-state compare。
- [x] 完成 `/YMES/EMS/AccessoryStateReason` DEV 預覽：配件／目標狀態上下文、原因分類、多原因勾選、Get Description、可編輯描述、OK 驗證及記憶體假歷程。清冊沒有原生 MenuItem，Fallback 項明示 DEV 子窗預覽；未呼叫服務或資料庫。
- [ ] `TBLEMSACCESSORYREASONS` 未找到可信 Oracle source DDL／CREATE-only reference；桌機無受保護 Oracle profile，本次未 live 查 MESTEST。其他主要表與 QC 原因 lookup 沿用既有 source DDL。家用端須核 live schema、Core 使用者／分類／狀態權限、AccessoryCurState 競態條件與狀態＋Log＋原因原子交易；共用 helper rollback 仍待確認。
- [ ] 請提供同部署版本 `TBLEMSACCESSORYREASONS` 的 Oracle 原生 DDL／dictionary metadata：逐欄型別／長度／BYTE 或 CHAR／來源 charset、NULL／default、PK／UK／FK、完整 index 鍵序及 trigger 定義／狀態；只讀結構、不需業務資料。權限判斷使用的 `TBLUSRGroupPriv_Class` 同版 DDL／metadata 已在本檔 UR104 共用缺件要求，請沿用該項並補確認 EMS 的配件分類／目標狀態權限 join、Privilege Type 及缺權限行為，不重複索取已有 DDL。`TBLEQPACCESSORYBASIS`、`TBLEMSACCESSORYSTATE`／Log、`TBLEQPACCSTATEBASIS`、QC Reason Basis／SubType 的 source DDL 已在 repo，無須重交。
- [x] 更新 [ACC 原因輸入規格](docs/modules/EMS/配件狀態變更原因輸入_ACC_STATE_CHANGE_DESCRIPTION.md)、選單清冊、索引、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，未執行 build／test/browser。
- [x] 清冊下一項 INV `CUSRECEIVE` 來源缺件已獨立記錄於 [來源盤點](docs/modules/INV/收料_CUSRECEIVE_來源盤點.md)，已略過未造 UI，接續 PM `XX_PMACC_WOBASISRELEASE`。

## 2026-12-03 WIP BR_L_COOS_GEN 外包回貨商務規則 DEV 交付
- [x] 直接核對 `frmBR_L_COOS_GEN` inline Designer、`WP_OSReturnComponent` 子窗、`wsWIP` 的載入／回貨／逐批轉站方法及 `clsLot` Core；區分 BR `DefMode=-999` 與手動 `DefMode=1`，沒有以 WP211 併批或 WP403 一般清單代替。
- [x] 完成 `/YMES/WIP/BrOutsourceCheckout` Vue DEV 頁：目前批號預選、待回貨與已回貨列、數量守恆、零件 Good／Scrap／狀態編輯、零單價確認、ERP 單別及失敗分支、MES 回貨後逐批轉站成功／略過／錯誤模擬。ERP/MES 均未呼叫；原生未掛選單，僅加明示 DEV 預覽入口。
- [ ] 家用端須核對 WP401–WP403 live schema／既有 API，補查其他 BR helper 表 DDL／metadata；確認 ERP 冪等與對帳、回貨及成本／報廢／元件／Log 的原子交易範圍，以及 `TransferLot_Multi` 逐批結果介面。公司桌機無受保護 Oracle profile，本次未連 MESTEST、未猜 CREATE；未連 PostgreSQL、未做正式 API/schema。
- [x] 更新 [BR_L_COOS_GEN 規格](docs/modules/WIP/BR_L_COOS_GEN_外包回貨商務規則.md)、清冊、索引、handoff 與兩端 TODO；靜態檢閱及 `git diff --check` 完成，未執行 build／test/browser。
- [x] EMS `ACC STATE CHANGE DESCRIPTION` 與 INV `CUSRECEIVE` 來源盤點均已完成；目前接續有來源的 PM `XX_PMACC_WOBASISRELEASE`。

## 2026-12-03 PRD PD_BATCHMODIFYAREA 產品作業區域批次修改 DEV 交付
- [x] 直接核對 `D:\TP-iMes\DEV_SILVA\Customer\Production\MESWin\PRD\PD_BatchModifyArea_THEIL` 的 Form／Designer、API client、Grid helper、README 與專案設定。Form 是 API consumer；只找到三個 API_NO 及 DTO，該來源樹沒有 handler、SQL、Service/Core 實作，不能由 UI payload 推定實際資料更新範圍。
- [x] 完成 `/YMES/PRD/BatchModifyArea` Vue DEV 假資料頁：OPNO 大寫查詢、Enter/Search、結果清空、AREANO 建議與自由輸入、唯讀產品／版本 Grid、多列選取及 OPNO 範圍假修改。
- [ ] 家用端需定位三個 API_NO 的實際設定／handler，確認修改涵蓋列、版本條件、授權、參數化、交易／rollback 及 affected-row 回報；來源未提供 table／SQL，桌機無受保護 Oracle profile，本次沒有猜資料表、DDL 或 schema。
- [x] 完成 [PD_BATCHMODIFYAREA 規格](docs/modules/PRD/產品作業區域批次修改_PD_BATCHMODIFYAREA.md)、清冊、索引、handoff 與兩端 TODO；公司端未連 API／Oracle／PostgreSQL，未實作正式 API/schema／migration／部署，未執行 build／test／browser；完成靜態檢閱與 `git diff --check`。
- [x] 先前 PDCUSTOMERDEVICE 的缺來源結果只覆蓋當前工作樹；2026-12-03 從 CSiMES Git 歷史找到完整 Form／Service／Core 並完成 DEV，詳本檔頂端及 [模組規格](docs/modules/PRD/客戶DEVICE_PDCUSTOMERDEVICE.md)。
- [x] WIP `BR_L_COOS_GEN` 與 EMS `ACC STATE CHANGE DESCRIPTION` 均已完成來源核對與 DEV handoff；原接續 PM `XX_PMACC_WOBASISRELEASE` 已完成。現複查 INV `CUSRECEIVE` 歷史來源。

## 2026-12-03 PRD GBOM 資料匯出 DEV 交付
- [x] 核對清冊 `PRDGBOMEXPORT_OLD`／`PRDGBOMEXPORT`：同指 `frmGBOMEx`／`UR_GBOMEx.dll`，舊入口可見、新入口未掛 MenuItem。啟動器與 `WIPGBOMExport.exe` 的 `.vb/.cs` 原始碼在 `D:\iMES`／`D:\TP-iMes` 未找到；以 PowerShell 5.1 reflection、ILDasm 只讀 DLL／EXE／PDB metadata／IL。
- [x] 確認啟動器會下載並解壓子程式、再 Process 啟動；獨立程式有多行輸入、兩個 Grid、逐行查詢、目前／批次 ClosedXML 匯出，直接使用 Oracle ODP.NET，沒有可核實 Service／Core。完成 `/YMES/PRD/GbomExport` DEV 頁，提供查詢、選列明細及目前／批次 CSV 假資料匯出。
- [ ] 完整 SQL／資料表名稱、所有欄位、查詢關聯與可信 Oracle DDL／metadata 未確認；桌機沒有受保護 Oracle profile，未連 MESTEST／讀業務列／猜 CREATE。需要原始碼或受控同版查詢後，家用端再設計唯讀參數化 API；此功能不新增 schema。
- [ ] 靜態檢閱發現部署 binary 含硬編碼 FTP／Oracle 連線憑證；其中一個 FTP literal 意外顯示於本地工具輸出，未提交 repo，應視為已曝光並儘速輪替。Oracle 連線字串未輸出或使用；正式版需移除明文 FTP／桌面直連。Web DEV 未使用任何憑證。
- [x] 更新 [GBOM 匯出規格](docs/modules/PRD/產品GBOM資料匯出_PRDGBOMEXPORT_OLD.md)、清冊、索引、handoff 與兩端 TODO；未連 PostgreSQL、未做正式 API/schema／migration／部署、未執行 build／test／browser；完成靜態檢閱與 `git diff --check`。
- [x] 原定下一項 `PD_BATCHMODIFYAREA` 已於本日完成公司端 DEV handoff；詳本檔上方規格與交接。

## 2026-12-03 PDI01 產品設備限制維護 DEV 交付
- [x] 在 `D:\iMES`／`D:\TP-iMes` 找到部署 `PD_I_PRD_EquipmentRelease.dll` 及 `wsIC_FT_PKG.dll`／`MEStc_IC_FT_PKG.dll`；以 x86 PowerShell 5.1 反射 Form／Designer 控制項、Service／Core 簽章及 Core IL。專用 `.vb/.cs` 原始碼未找到，UI 部分方法本文因缺 `COM_Search` assembly 未能完整解析。
- [x] 完成 PDI01 `/YMES/PRD/EquipmentRelease` DEV 畫面：checkbox 查詢、目前設定／歷程頁籤、設備限制群組多選 Add／Edit／刪除、設備配件 Release Add／Edit／Delete 及本機歷程；假資料只存 localStorage。
- [ ] `tblPRDEquipmentRelease`／Log、`tblPRDAccessoryRelease`／Log 均缺可信 Oracle DDL／完整 metadata。桌機沒有受保護 Oracle profile，未連 MESTEST、未讀業務列、未猜 CREATE；取得 profile 後只用 PowerShell 5.1 + ODP.NET 唯讀 dictionary。
- [x] 完成 [PDI01 規格](docs/modules/PRD/產品設備限制維護_PDI01.md)、選單清冊、索引、handoff 與兩端 TODO；未連 PostgreSQL、未做正式 API/schema／migration／部署，未執行 build／test／browser；靜態檢閱與 `git diff --check`。
- [x] 後續 `PRDGBOMEXPORT_OLD`／`PRDGBOMEXPORT` 已確認共用啟動器並完成 OLD 入口 DEV handoff；詳 GBOM 匯出規格。

## 2026-12-03 PDI03 配件群組維護作業 DEV 交付
- [x] 在 `D:\iMES`／`D:\TP-iMes` 確認專用 Form／Designer `.vb/.cs` 原始碼未找到；以 x86 PowerShell 5.1 反射 UI `PD_I_PRD_ACCGroupMaintain.dll`、Service `wsIC_FT_PKG.dll`、Core `MEStc_IC_FT_PKG.dll` 的型別、控制項、簽章及 IL SQL 字串，記錄證據範圍而不將 DLL 說成完整原始碼。
- [x] 完成產品資料／封測行業設定 PDI03 與 `/YMES/PRD/AccessoryGroups` DEV 畫面：群組樹、關聯 Grid、四條件查詢、Add／Edit／Copy／Delete、核准狀態模擬、替代配件多選；localStorage 僅存合成資料。
- [ ] `tblPRDAccessoryGroup`、`tblPRDAccessoryGroup_Sub`、`tblPRDAccessoryRelease`、EQP lookup 表缺可信 Oracle DDL／完整 metadata。桌機無受保護 Oracle profile，未連 MESTEST、未讀業務列、未猜 CREATE；取得 profile 後只用 PowerShell 5.1 + ODP.NET 唯讀 dictionary。
- [x] 完成 [PDI03 規格](docs/modules/PRD/配件群組維護作業_PDI03.md)、選單清冊、索引、handoff 與兩端 TODO；未連 PostgreSQL、未做正式 API/schema／migration／部署，未執行 build／test／browser；靜態檢閱與 `git diff --check`。
- [x] PDI01、GBOM 匯出、PD_BATCHMODIFYAREA 及 PDCUSTOMERDEVICE 均已完成公司端 handoff；WIP `BR_L_COOS_GEN` 完成情況記於其模組。

## 2026-12-03 OPP01 晶圓測試法則設定 DEV 交付
- [x] 直接核對 D:\iMES 的 frmOPControlRule_CP／Def inline Designer、IC_CP_PKG.wsOP、MEStc_IC_CP_PKG.clsOpBasis；確認 RuleClass=1 清單、DefineType、General Rule／Rule Script、條件樹、CRUD payload 與三表關係。
- [x] 新增 OP → 行業包 OPP01 選單及 /YMES/OP/CPControlRules Vue DEV 頁；完成 RuleNo 篩選、Add／Edit／Copy／多選 Delete、事件根節點與條件編輯、四種 Script profile、SendMail／HoldDispGroup；假資料只存 localStorage，腳本不執行。
- [ ] repo `database` 未發現 `TBL_CPOPCONTROLRULE`、`TBL_CPOPCONTROLRULECONDITION`、`TBL_CPDEFAULTRULEBASIS` 可信同版 Oracle 原生 DDL／完整 metadata；不要用名稱相近的 `TBL_CPOPRULE`／`TBL_CPOPRULECONDITION` 或應用程式 SQL 反推。取得可用同版 Oracle 設定後，請以 PowerShell 5.1 + ODP.NET 唯讀取得三表原生 DDL、完整欄位型別／長度／nullable／default、VARCHAR2 BYTE／CHAR 與來源字元集、PK／unique／FK、完整 index 鍵序及 trigger 定義／狀態，記錄各表查詢範圍與無項目結果；只讀結構、不讀業務列、不執行 DDL／DML。共用 `TBLOPCONTROLRULE` 的 OP101 來源 DDL 已有，不需重交。
- [x] 更新 OPP01 規格、索引、清冊、handoff 及兩端 TODO；共用 TBLOPCONTROLRULE 沿用 OP101 DDL。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser；已完成靜態檢閱與 git diff --check。
- [x] 依清冊略過已有規格的 PS／PRD 功能；PDI03、PDI01、GBOM 匯出、PD_BATCHMODIFYAREA 及 PDCUSTOMERDEVICE 已完成。

## 2026-12-03 OPI01 集成電路測試法則設定 DEV 交付
- [x] 核對目標 `OP_I_ControlRule.dll` 及部署 `wsIC_FT_PKG.dll`／`MEStc_IC_FT_PKG.dll` 的 WinForms 型別、Service/Core 方法簽章及 IL SQL 字串；專用 `.vb/.cs` 原始碼未在 `D:\iMES`／`D:\TP-iMes` 找到，未以 OP101 或 CP Form 冒充。
- [x] 確認共用 `TBLOPCONTROLRULE`、FT extension／condition／default-basis 查詢和新增／刪除資料流；新增 OPI01 選單及 DEV localStorage 畫面，支援 RuleNo 查詢、Add／Edit／Copy／多選 Delete、General Rule／Rule Script、Lot／Component 與 DEV 條件編輯。腳本不執行。
- [ ] repo `database` 未發現 `TBL_FTOPCONTROLRULE`、`TBL_FTOPCONTROLRULECONDITION`、`TBL_FTDEFAULTRULEBASIS` 可信來源 DDL／metadata。取得可用的同版 Oracle 設定後，請以 PowerShell 5.1 + ODP.NET 唯讀取得這三表原生 DDL、所有欄位型別／長度／nullable／default、VARCHAR2 BYTE／CHAR 及資料庫字元集、PK／unique／FK、完整 index 鍵序與 trigger 定義／狀態；記錄各表 metadata 查詢範圍及無項目結果。只讀結構，不讀業務列、不執行 DDL／DML；共用 `TBLOPCONTROLRULE` 已有 OP101 來源 DDL，不需重交。
- [x] 更新 [OPI01 規格](docs/modules/OP/集成電路測試法則設定.md)、索引、清冊、handoff 與兩端 TODO；公司端未連 PostgreSQL／未做正式 API/schema、migration、build、test 或 browser；已完成靜態檢閱與 `git diff --check`。後續 OPP01、PDI03、PDI01、GBOM 匯出及 PD_BATCHMODIFYAREA 均已完成。

## 2026-12-03 OP104 作業站主檔 DEV 補完
- [ ] 請對照同版 `frmOPBasis`／`clsOpBasis.DelOPBasis` 釐清 `TBLOPGROUPDETAIL` 已引用時，已核准 OP 改為不使用（IssueState 2 → -1）是否必須阻擋；OP104 規格「刪除前先檢查」與既有 OP105 測試「可停用並保留群組引用」的記述不同。另請確認來源 `DataStamp` 為 NULL 與 0 的更新／衝突語意，以及哪些作業站與群組寫入端會共用父列鎖；不需重交已有 DDL、不讀業務列。家用本次先保留原有停用與 NULL/0 行為，不能視為已證實來源契約。
- [x] 直接核對 `frmOPBasis`／`frmOPBasisDef` Form／inline Designer、`wsOP`、`clsOpBasis`；完成本機 localStorage 假資料查詢、狀態篩選、多選、CRUD、核准／刪除、OPType／PSNo DEV lookup 與非 0 IssueState 的受限修改。
- [x] DEV 核准／刪除及群組引用阻擋只模擬 UI 狀態，不呼叫 API；OP 主清單隱藏來源隱藏的 IssueState／ErrorQtyToSPC，補 OSOption、ERP 與 audit 欄位。
- [x] 更新 [OP104 規格](docs/modules/OP/作業站主檔.md)、索引、選單清冊、handoff 與兩端 TODO；使用既有 Oracle DDL／CREATE reference，未連 Oracle／PostgreSQL，未實作正式 API/schema，未 build／test／browser；`git diff --check` 靜態檢閱。
- [x] OPI01 已接續完成，最新進度見本檔頂部；下一項未完成規格為 OPP01「晶圓測試法則設定」。

## 2026-12-03 ISU IU202 簽核記錄查詢公司端交付
- [x] 在 `D:\iMES` 核對 inline `frmIssueLog`／Designer、`wsISSUE.LoadIssueJobLog`／`LoadIssueJobLogDetail`、`clsIssue` 同名 Core 查詢；Vue DEV 頁與 App route 已完成。
- [x] 完成手動 Query、IssueMasterNo／IssueNo／JobNo／Creator 精確條件、建立／結案日期獨立區間、IssueMasterNo 主清單排序、選取列載入 JobSerialNo 排序只讀節點明細。
- [ ] `tblIsuIssueJobLog`／`tblIsuIssueJobLogDetail` 缺可信 Oracle DDL／metadata；桌機無受保護 profile。取得設定後僅用 PowerShell 5.1 + ODP.NET 唯讀查同版 MESTEST DDL／columns／constraints／indexes／triggers，不讀業務列、不寫 Oracle、不猜 CREATE。
- [x] 更新 IU202 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱與 `git diff --check`，不跑 build／test／browser。後續 OP104 與 OPI01 已完成；目前接續 OPP01。

## 2026-12-03 ISU IU203 送簽者資料查詢公司端交付
- [x] 在 `D:\iMES` 核對 `frmCreatorIssue`／Detail、`wsISSUE.LoadIssueJobLog`／`LoadIssueByIssueMasterNo`、`clsIssue.LoadIssueJobLog`／Show Issue Log／State Detail；完成 Vue DEV 與 App route。
- [x] 完成 Creator 固定目前登入者、IssueMasterNo／IssueNo／JobNo 精確條件、CreateDate／FinishDate 分開範圍、狀態顯示、Done／Waiting 唯讀明細 DEV；首次載入自動查詢。
- [ ] repo 缺 `tblIsuIssueJobLog`／`tblIsuIssueJobLogDetail`／`tblIsuIssueJobStateDetail` 可信 Oracle DDL／metadata；桌機無受保護 Oracle profile。取得設定後僅用 PowerShell 5.1 + ODP.NET 唯讀查同版 MESTEST DDL／欄位／constraint／index／trigger，不讀業務列、不寫 Oracle、不猜 CREATE。
- [x] 更新 IU203 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不跑 build／test／browser。下一項依清冊 ISU IU202「簽核記錄查詢」，直接接續。

## 2026-12-03 ISU IU201 簽核狀態查詢公司端交付
- [x] 在 `D:\iMES` 核對 inline `frmIssueState`／Designer、`wsISSUE.LoadIssueJobState`／Detail、`clsIssue` 同名方法及 `EndIssueProcess`；完成 Vue DEV 與 App route。
- [x] 完成四個文字欄完全相等查詢、CreateDate 單／雙邊範圍、Priority 排序、選取主檔載入全部節點明細的唯讀 DEV；無查詢頁面修改功能。
- [ ] repo 缺 `tblIsuIssueJobState`／`tblIsuIssueJobStateDetail` 可信 Oracle DDL／metadata；桌機無受保護 Oracle profile。取得可用設定後，只以 PowerShell 5.1 + ODP.NET 唯讀查同版 MESTEST DDL／欄位／constraint／index／trigger，不讀業務列、不寫 Oracle、不猜 CREATE。
- [x] 更新 IU201 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不跑 build／test／browser。IU203 已接續完成，下一項 ISU IU202「簽核記錄查詢」。

## 2026-12-03 ISU IU104 簽核明細列表公司端交付
- [ ] 請依部署同版 `LoadIssueJobLogDetail` 的 Service／Core 精確 SQL 核實 `IssueMasterNo`、`JobSerialNo`、`UserNo`、`IssueGroupNo` 四個傳入值是否都作為歷程過濾條件，並提供參數與排序語意；只讀來源程式／metadata，不讀簽核業務列。家用 DEV 目前顯示同單合成歷程，尚未推定原生精確過濾。
- [x] 在 `D:\iMES` 核對 `frmIssueStateDef`、`frmIssueStateDetailDef`、`frmIssueStateDetailChange`／Def、`frmIssueAttach`、`wsISSUE`、`clsIssue`，完成 Vue DEV、App route。
- [x] 完成登入者直接 GroupType=1 群組／最低 JobSerialNo 待辦、同階並行、Approve／Reject、歷程與附件 metadata、AllowChange 後續節點 Add／Edit／Copy／Delete、serial 空階壓縮 DEV；不執行正式 SQL／Email／附件服務。
- [ ] repo 缺 `tblIsuIssueJobState`／Detail、JobLog／LogDetail、IssueContent、IssueJobSQLState／Log、IssueAttachment 的可信 Oracle DDL／metadata；桌機無受保護 Oracle profile。若設定可用，僅以 PowerShell 5.1 + ODP.NET 唯讀取同版 MESTEST 完整 DDL／欄位／約束／索引／trigger；不讀業務列、不寫 Oracle、不由程式欄位猜 CREATE。
- [x] 更新 IU104 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不跑 build／test／browser。IU201 已接續完成，下一項 ISU IU203「送簽者資料查詢」。

## 2026-12-03 ISU IU103 簽核流程對應公司端交付
- [x] 在 `D:\iMES` 核對 `frmIssueJobMap`／Basis Def／Detail Def、`wsISSUE`、`clsIssue`／`clsBasis_UPD` 與 `StartIssueProcess`；完成 Vue DEV 與 App route。
- [x] 完成 IssueNo Function lookup、JobNo 對應、Add／Edit／Copy、多選逐筆 Delete、簽核工作節點快照、換 JobNo 重建、節點逾時／Form 導向編輯與 DataStamp 模擬；記錄來源 Delete 未檢查簽核引用，換工作會清除節點覆寫。
- [x] `TBLISUISSUEJOBMAP`／`TBLISUISSUEJOBMAPDETAIL` 缺可信 Oracle DDL／metadata；桌機無可用受保護 Oracle profile，未猜 DDL。未連 PostgreSQL／未做正式 API/schema。
- [ ] 待取得部署同版 MESTEST 受保護唯讀 profile 後，以 PowerShell 5.1 + ODP.NET 查兩表完整 DDL、column metadata、PK／unique／FK、index key order、trigger、DataStamp／BYTE-CHAR；只查 metadata，不讀業務列、不寫 Oracle。
- [x] 更新 IU103 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不執行 build／test／browser。IU104 已接續完成，下一項 ISU IU201「簽核狀態查詢」。

## 2026-12-03 ISU IU102 簽核工作定義公司端交付
- [x] 在 `D:\iMES` 核對 `frmIssueJob`／Basis Def／Detail Def／AddFlow Draw、`wsISSUE`、`clsIssue`／`clsBasis_UPD`；完成 Vue DEV 與 App route。
- [x] 完成主檔查詢／Add／Edit／Copy／多選 Delete、節點 CRUD／欄位驗證、JobSerialNo 同階並行、流程預覽及 DataStamp 全量 Apply；記錄 Copy 不複製明細、Map 引用阻止刪除、Draw 寫回 NodeText／Description／audit 差異與來源圖形驗證缺口。
- [x] `TBLISUISSUEJOBBASIS`、`TBLISUISSUEJOBDETAIL` 缺可信 Oracle DDL／metadata；桌機無可用受保護 Oracle profile，未猜 DDL。未連 PostgreSQL／未做正式 API/schema；`ExecuteSQLNoneQuery_ChkRowCount` 的交易／rollback 邊界交家用端核對。
- [x] 更新 IU102 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不執行 build／test／browser。下一個未完成清冊項目為 ISU IU103「簽核流程對應」，直接接續。

## 2026-12-03 ISU IU101 簽核群組資料公司端交付
- [ ] 請以部署同版 Oracle 唯讀提供 `TBLISUISSUEGROUPBASIS`、`TBLISUISSUEJOBDETAIL`、`TBLISUISSUEJOBSTATEDETAIL` 的完整 DDL／欄位 metadata（型別、長度、nullable、default）、PK／unique／FK、索引鍵序、trigger 定義及狀態、VARCHAR2 BYTE／CHAR／來源字元集；無項目亦請記錄查詢範圍與結果。這三表在家用 YMES 全 schema 同名／底線等價 relation 目前缺少，repo reference／migration 尚未找到可信 CREATE；若 IU102 後續已提供同一來源，可直接引用，不必重取。只查 metadata，不讀業務列、不執行 Oracle DDL／DML。
- [x] 家用端已唯讀核 `YMES.tblusrusergroup`：6 欄、`(userno,groupno,grouptype,agentof)` PK、唯一 PK index，app 目前無 SELECT／DML；此為共享表，請沿用既有 DDL／reference，不要重新建立或覆蓋。
- [x] 在 `D:\iMES` 核對 `frmIssueGroup`／Def、`wsISSUE`、`clsIssue`／`clsBasis_UPD` 與 Issue Job／Issue State 消費者；完成 Vue DEV 與 App route。
- [x] 完成群組查詢、Add／Edit／Copy、DataStamp、多選逐筆刪除與流程使用阻擋、Group-User 雙清單／多選／雙擊／精確 UserNo 輸入 DEV；記錄 Copy 代理人列與整組刪除重建的非原子風險。
- [x] `TBLISUISSUEGROUPBASIS` 缺可信 Oracle DDL／metadata；桌機沒有可用受保護 Oracle profile，未猜 DDL。`TBLUSRUSERGROUP` 沿用 repo 既有共享表 DDL／CREATE-only reference，未連 PostgreSQL／未做正式 API/schema。
- [x] 更新 IU101 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不執行 build／test／browser。IU102 已接續完成，下一項 ISU IU103「簽核流程對應」。

## 2026-12-03 SYS SSB04 測試項目主檔_測試原始數據公司端交付
- [x] 在 `D:\iMES` 核對 `frmTestRecipeBasis_RawData`／Def、Industry Base `wsSYS_Base`、`clsSYSMesParameter_Industry_Base`、`clsB_Basis_UPD`，並追 `frmRawDataSet` consumer；完成 Vue DEV 與 App route。
- [x] 完成四種 IssueState、Type／No 查詢、Add／Edit／Copy、欄位驗證、DataStamp、逐筆軟／硬刪、direct／Pending／callback DEV；記錄廠內類別核准對動態 RawData／RawRecord 的副作用，不執行 runtime DDL。
- [x] 主表與動態 runtime table 的 Oracle DDL／metadata／CREATE-only 在 repo 缺件；桌機沒有可用受保護 Oracle profile，未 live 查、未猜 DDL。未連 PostgreSQL／未做正式 API/schema。
- [x] 更新 SSB04 規格、索引、清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不執行 build／test／browser。IU101、IU102 已接續完成，下一項 ISU IU103「簽核流程對應」。

## 2026-12-03 EP201 配件分類來源補查

- [ ] `MESTEST.TBLEQPACCESSORYCATEGORY` 已有 `mestest_accessory_type_dependencies_source_ddl.sql` 原生 GET_DDL，不需重取同一 CREATE。請以部署同版 Oracle 唯讀 metadata 補齊完整 trigger／額外索引清單與索引鍵序（含無項目及查詢範圍、有則附定義及狀態）、各 VARCHAR2 欄位 BYTE／CHAR、char length／data length 與來源字元集；只查 schema metadata，不讀業務列，不執行 Oracle DDL／DML。

## 2026-12-03 作業站 Business Rule 來源補查

- [ ] `MESTEST.TBLOPBUSINESSRULERELATION` 已有 `database/reference/mestest_operation_and_system_source_ddl.sql` 的 GET_DDL（5 欄／四欄 PK），不需重取同一 CREATE。請以部署同版 Oracle 唯讀字典補完整 trigger、constraint／unique／FK、索引及鍵序清單（含無項目與查詢範圍），並確認各 VARCHAR2 欄位 BYTE／CHAR、char length／data length 及來源資料庫字元集；只查 metadata，不讀業務列、不執行 Oracle DDL／DML。

## 2026-12-03 SYS SSB01 測試項目主檔公司端交付
- [ ] `MESTEST.TBLSYSTESTRECIPEBASIS` 已有 `mestest_oe_wafer_test_recipe_source_ddl.sql` 原生 DDL，不必重取 CREATE；請在可使用同部署版 Oracle metadata 時補該表完整 trigger、constraint／unique／FK、索引及鍵序（含無項目的查詢範圍），逐 VARCHAR2 欄位 BYTE／CHAR、char length／data length、來源字元集及部署版本對照。僅讀 metadata，不讀業務列或執行 DDL／DML。
- [ ] 協助釐清 SSB01 核准時 class 1／2 動態 summary／log 欄位與 class 3 Raw Data DB provisioning 的部署設定、失敗及重試／補償、callback 重送與刪除時 consumer 參照／保留規則；沿用既有來源程式交接，不提供憑證或業務資料。
- [x] 在 `D:\iMES` 核對 `frmTestRecipeBasis`／Def、Industry Base `wsSYS_Base`、`clsSYSMesParameter_Industry_Base`、`clsB_Basis_UPD`，並追 OE／INV／WIP consumers。
- [x] 完成四種 IssueState、TestRecipeType／TestRecipeNo 查詢、Add／Edit／Copy、欄位驗證、DataStamp 衝突、逐筆 Delete 與 direct／Pending／Issue callback 的 Vue DEV；不執行 runtime DDL。
- [x] 使用 repo 既有 MESTEST logical DDL 與 CREATE-only reference；桌機沒有可用受保護 Oracle profile，未 live 查 trigger／BYTE-CHAR／完整 index，未猜 DDL。未連 PostgreSQL／未做正式 API/schema。
- [x] 更新 SSB01 規格、索引、選單清冊、handoff 與兩端 TODO；靜態檢閱及 `git diff --check`，不執行 build／test／browser。SSB04、IU101、IU102 已接續完成，下一項 ISU IU103。

## 2026-12-03 SYS SSB03 工單挑片資料來源維護表主檔公司端交付
- [ ] 既有 `mestest_prd_choose_wafer_source_ddl.sql` 已提供 `TBLSYSMOCHOOSEWAFERTABLE` 15 欄與 PK，不需重取 CREATE。請以部署同版 Oracle 唯讀 metadata 補完整 trigger、constraint／FK／unique、索引及鍵序（包含零筆與查詢範圍）、來源字元集及部署版本；DDL 已標示 VARCHAR2 BYTE，請補各欄 byte/char length，確認 MustChooseWafer 0／1 實際語意及 stale update 回報，勿讀業務資料或執行 DDL／DML。
- [x] 家用端以 0164 建立遠端空表並通過 postcheck，未授 app 表權限；只讀 API 仍需實際 Function/data ACL 與正式接線，不得重跑 0164。
- [x] 在本機 D:\iMES 核對 inline frmMOChooseWaferTableBasis／Def、wsSYS_Base、clsSYSEng_Industry_Base、clsB_Basis_UPD，並追 PRD／OE 及挑片規則 consumer；完成 Vue DEV 假資料與 App route。
- [x] 規格記錄 FunctionNo、料號、供應商、PS、測試摘要表 lookup 篩選／單多選、Add／Edit／Copy、硬刪、DataStamp、runtime metadata 查詢及來源 0／1 註解差異。
- [x] 使用 repo 已有 mestest_prd_choose_wafer_source_ddl.sql 與 mestest_prd_choose_wafer_create.sql；桌機未連 PostgreSQL／未套 migration，家用需先核 live schema。沒有受保護 Oracle profile，未額外 live 查 trigger、完整索引、部署版本差異。
- [x] 更新模組規格、索引、選單清冊、handoff 與兩端 TODO；靜態檢閱及 git diff --check，不執行 build／test／browser。下一項 SSB01「測試項目主檔」。
## 2026-12-03 PD102 商業規則關聯來源補查

- [ ] 現有 `MESTEST.TBLPRDOPBUSINESSRULERELATION` 來源是 GET_DDL 中斷後依欄位／約束／索引字典重建，請以同版 Oracle metadata 唯讀補查完整 trigger 清單（含無項目結果與查詢範圍，有則附定義／啟用狀態），及每個 VARCHAR2 欄位 BYTE／CHAR、char length／data length 與來源資料庫字元集；不讀業務列，不執行 Oracle DDL／DML。核對六欄 PK 名稱 `PK_PRDOPBUSINESSRULERELATION` 與欄位順序，但不要臆造不同主鍵。

## 2026-12-03 PD102 產品作業站設備配方來源補查

- [ ] `MESTEST.TBLPRDOPEQPRECIPE` 現有來源檔為 GET_DDL 中斷後依欄位／約束／索引字典重建，請以同版 Oracle metadata 唯讀確認完整 trigger 清單（含無項目結果及查詢範圍，若有請附定義和啟用狀態），以及各 VARCHAR2 欄位 BYTE／CHAR、char length／data length 與來源字元集；不讀業務資料、不執行 Oracle DDL／DML。另核對來源非唯一索引 `(SERIALNO, EQUIPMENTNO, RECIPEGROUP)` 與無 PK／unique 的證據，不得因復刻方便推定唯一鍵。
- [ ] `TBLPRDOPRULE` 的同類 trigger、字元語意／字元集與完整 metadata 缺件已列 RT504 來源補查，沿用該待辦，不重複交付。

## 2026-12-03 SYS SSB02 Autoloader 欄名轉換設定公司端交付
- [x] 在本機 `D:\iMES` 核對 Industry Base inline `frmALFieldConvertBasis`／Def、`wsSYS_Base`、`clsSYSEng_Industry_Base`、`clsB_Basis_UPD` 及 AutoLoader consumer；完成四種 IssueState、DocumentField 搜尋、Add／Edit／Copy、簽核模擬與依狀態硬／軟刪 Vue DEV，接入 App route。
- [x] `TBLSYSFIELDCONVERTBASIS` 原生 Oracle DDL／metadata／PostgreSQL CREATE-only 在 repo 缺件；桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。未連 PostgreSQL／未做正式 API/schema。
- [x] 規格記錄欄位驗證、DataStamp、簽核分支、逐筆刪除及 AutoLoader consumer 沒有 IssueState filter 的來源風險；更新規格索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱、`git diff --check`；不執行 build／test／browser。SSB03 已接續完成；下一項 SSB01「測試項目主檔」。

## 2026-12-03 EP202 配件類別來源補查

- [ ] 請以同版 Oracle MESTEST 唯讀字典確認 `TBLEQPACCESSORYTYPE` 完整 trigger 清單（包含明確零筆結果；若有則含定義與啟用狀態），現有來源 GET_DDL 與索引資料未建立完整 trigger 證據。另補該表各 VARCHAR2 欄位的 BYTE／CHAR、char length／data length 和來源資料庫字元集；只查 metadata，不讀業務列或執行 Oracle DDL／DML。
- [x] 家用端已以 0158 在 YMES 建立該空表並完成 postverify，未授 app 權限；EP202 正式 API／options 未因建表完成，不得重跑 0158。

## 2026-12-02 SYS SSP03 晶圓疊圖參數設定公司端交付
- [x] 在本機 `D:\iMES` 核對 inline `frmMergeMAPParameter`／`frmMAPTemplateDef`、IC_CP_PKG Service `wsSYS`、Core `clsSYSEng`／`clsP_Basis_UPD`；完成參數頁及 MAP Template 查詢、Text／Binary／AOI Add／Edit／Copy／Delete DEV，並接入 App route。
- [x] `tblSYSParameter` 沿用 WP208 DDL/index refs；MAP Basis／Text／Binary tables 沿用 WPP07 refs；`tbl_BSYSMAPTPLDetail_AOI` 缺同版原生 DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。未連 PostgreSQL／未做正式 API/schema。
- [x] 規格記錄 DataStamp、刪除引用風險、Base64 密碼可逆及 server-side secret／API handoff；更新索引、清冊、公司交接及兩端 TODO。
- [x] 靜態檢閱、`git diff --check`，不執行 build／test／browser；完成後 commit/push。SSB02 已完成，SSB03 已接續完成；下一項 SSB01「測試項目主檔」。

## 2026-12-02 SYS SSP01 晶圓針測資料匯出設定公司端交付
- [x] 核對 `frmWaferExportConfig`／Basis／Detail／Bin Def、`wsSYS`、Core `clsSYSEng`／`clsP_Basis_UPD` 與 WPP02 consumer；完成 Automatic Basis、格式 Detail、Header 排序、自訂 Bin mapping 及級聯刪除 DEV。
- [x] `tblSYSWaferExportBasis`、`tblSYSWaferExportDetail`、`tblSYSWaferExportHeader`、`tbl_PSYSMAPSymbolMapping` 的可信 Oracle DDL／metadata 在 repo 缺件，桌機無受保護 Oracle profile；未 live 查／未猜 CREATE。未連 PostgreSQL／未做正式 API 或 migration。
- [x] 規格記錄 FunctionFlag=1、DataStamp、Detail／Header／mapping 先刪後插與 Detail 刪除重排 ItemNo、路徑及 FTP server-side handoff；更新規格索引、清冊、公司交接和兩端 TODO。
- [x] 靜態檢閱及 `git diff --check`；不執行 build／test／browser。SSP03、SSB02、SSB03 已完成；目前下一項 SSB01「測試項目主檔」。

## 2026-12-02 SYS SSP02 晶圓針測等級基本資料公司端交付
- [x] 核對 IC_CP_PKG inline Form／Def、`wsSYS` Add／Load／Edit／Delete、Load／Delete `clsSYSEng`、Add／Edit `clsP_Basis_UPD` 及 `clsLot` Wafer Summary consumer；完成 BinNo 查詢、BinOrder 排序、Add／Edit／Copy／多選逐筆 Delete DEV。
- [x] `TBL_CPSYSBIN` 原生 DDL／metadata 缺件；桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。未連 PostgreSQL／未做正式 API 或 migration。
- [x] 規格記錄 BinNo 格式檢查、DataStamp 預期值、IssueState 編輯限制已註解、SQL 字串拼接、批次刪除非原子與歷史 Wafer Summary 影響；更新索引、清冊、handoff 與兩端 TODO。補上 App 中 29 個既有 SYS DEV 頁的 menu route key，確保 active page branch 可命中。
- [x] 靜態檢閱、git diff --check、commit/push；不執行 build／test／browser。後續 SYS SSP01 已完成，接續 SSP03「晶圓疊圖參數設定」。

## 2026-12-02 SYS SS503 簽核控制表單公司端交付
- [x] 核對 inline `frmIssueForm`／Def、Standard／Customer Production wsSYS 三個方法、Core `clsSYSIssueTool` 及 runtime `clsKit.ExeIssueControl`；完成 Module 篩選、控制項規則清單、EditFlag 編輯、Apply／Confirm 與整份 Form 刪除 DEV。
- [x] repo 缺 `TBLSYSISSUECONTROLFORM` 可信 DDL／metadata；桌機無受保護 Oracle profile，未 live 查 MESTEST／未猜 CREATE。未連 PostgreSQL／未做正式 API 或 migration。
- [x] 規格記錄整份替換／刪除與交易語意、執行期 IssueState 規則、`Control`／`ControlName` 欄位疑點及家用端 API/schema handoff；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱、git diff --check、commit/push；不執行 build／test／browser。依清冊下一項 SYS SSP02「晶圓針測等級基本資料」。

## 2026-12-02 PD102 產品作業站來源補查

- [ ] `MESTEST.TBLPRDOP` 的現有 source 檔依 Oracle 欄位／約束／索引字典重建，因 GET_DDL 中斷，未見完整 trigger 清單證據；雖家用舊 handoff 有「無 Trigger」概述，請以同版 Oracle 字典唯讀核對所有 trigger（含明確零筆，若有則含定義／啟用狀態）並交付證據，不讀業務列、不執行 DDL/DML。
- [ ] 一併確認各 VARCHAR2 欄位 BYTE／CHAR、character/data length 及來源資料庫字元集，供家用端評估 PostgreSQL 欄長與 API 驗證；不可僅依 PG `varchar(n)` 推測 Oracle byte 限制。

## 2026-12-02 SYS SS502 簽核狀態變更公司端交付
- [x] 核對 inline Form／Designer、Standard／Customer Production wsSYS、Core clsSYSIssueTool／clsBasis_UPD；完成 Module／Function 選取、IssueTable 欄位、條件編輯與預覽、逐列／全選、Unfrozen／Pending／Active／Unused、確認變更 DEV。
- [x] 以兩個 repo 已有 DDL 的 IssueTable 為合成樣本；部署端完整 IssueOption=1 Function／IssueTable 清單未核，桌機沒有受保護 Oracle profile，未 live 查 MESTEST／未猜其他表。未連 PostgreSQL／未做正式 API 或 migration。
- [x] 規格記錄自由格式 SQL、TableName allowlist、SELECT * 無上限、逐列更新非原子、DataStamp row-count 差異及 MOState／ROState 特殊值；更新清冊、索引、handoff 與兩端 TODO。
- [x] 靜態檢閱、git diff --check、commit/push；不執行 build／test／browser。下一項 SYS SS503「簽核控制表單」。

## 2026-12-02 OPB01／PD102 資料字典補件

- [ ] 以同版 Oracle MESTEST 唯讀字典確認 `TBLOPGROUPATTRIB` 的完整 trigger 清單（含無 trigger 的明確結果與定義），並交付可重現的 metadata 證據；目前已交來源 DDL 未證實 trigger 狀態，不要依空缺猜測。`TBLPRDACCESSORY` 原生 trigger 查無的證據已在產品配件模組記錄，不必重取。
- [ ] 補 `TBLOPGROUPATTRIB` 與 `TBLPRDACCESSORY` 各 VARCHAR2 欄位的 BYTE／CHAR 語意、char length／data length 與資料庫字元集，只查 schema metadata，不讀業務列；供家用端核對 PostgreSQL 限制與 API 驗證。
- [x] 家用端已在 YMES 遠端以 0155 建兩張空結構，未授 app 權限，兩模組正式 API 尚未開放；不要重跑 0155 或在 Oracle 執行建表。

## 2026-12-02 SYS SS404 日誌總覽公司端交付
- [x] 核對 overview/detail inline Form／Designer、Standard／Customer Production ShowLogSummary／ShowLogSummaryDetail／ShowWebServiceLog／ShowAutoRunLog／ShowERPLog、Core clsSYSUserLog；完成 function:SYS:LOG OVERVIEW 月份查詢、Event／Warning／Error pie、每日趨勢、登入、Top10 錯誤來源，以及四分頁明細 DEV。
- [x] repo 只有 WP109 TBLSYSEVENTLOG DDL；TBLSYSERRORLOG、TBLMESAUTORUNLOG、TBLERPTRANSACTIONLOG DDL／metadata 缺件。桌機無受保護 Oracle profile，未 live 查 MESTEST；未連 PostgreSQL／未猜 schema／未做正式 API 或 migration。
- [x] 規格記錄一個月限制僅 UI、Core 字串 SQL、明細 5,000 筆無排序、主圖結束日補零可能漏一天及 Top10 欄位來源差異；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱、git diff --check、commit/push；不執行 build／test／browser。下一項 SYS SS502「簽核狀態變更」。

## 2026-12-02 SYS SS403 外部系統整合交易紀錄公司端交付
- [x] 核對 inline Form／Designer、Standard／Customer Production wsSYS.LoadERPTransactionLog／LoadERPTransactionXmlLog／AddERPTransactionLog、Core clsSYSUserLog；兩端 Service 相關區段一致。完成 function:SYS:ERP TRANSACTION LOG 日期／KeyValue／Result／ExceptionFun／Search XML 查詢、選列、TakeXML 四頁籤及 SaveXML DEV。
- [x] repo 未找到 TBLERPTRANSACTIONLOG／TBLERPTRANSACTIONXMLLOG DDL／metadata／CREATE-only；桌機沒有受保護 Oracle profile，未 live 查 MESTEST。未連 PostgreSQL／未猜 schema／未做正式 API 或 migration。
- [x] 規格記錄 Core 字串 SQL、KeyValue wildcard 未 escape、Search XML 全載後記憶體比對、無分頁及 ID join uniqueness 未確認；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱、git diff --check、commit/push；不執行 build／test／browser。下一項 SYS SS404「日誌總覽」。

## 2026-12-02 SYS SS402 錯誤記錄公司端交付
- [ ] 家用端 PPK 僅查 catalog：`tblsyserrorlog` 在全 schema 無同名／去底線別名 relation、repo 無可信 DDL。請提供部署同版 Oracle 原生 DDL／dictionary（完整欄位、型別、BYTE／CHAR／字元集、NULL／default、PK／UK／FK／index／trigger），並確認錯誤記錄的唯一識別／批量刪除語意、刪除授權及保留政策。不得以 EventLog DDL 或 writer 片段推建；詳 [SS402 盤點](docs/modules/SYS/錯誤記錄_SS402.md)。
- [x] 核對 inline Designer `frmUserErrorLog`、Standard／Customer Production `wsSYS.LoadErrorLog`／`DelErrorLog`、Core `clsSYSUserLog`；完成 `function:SYS:ERROR LOG` 等值查詢、日期範圍、全選、刪除選取及 Delete All DEV。
- [x] repo 未找到 `TBLSYSERRORLOG` DDL／metadata／CREATE-only；桌機沒有受保護 Oracle profile，未 live 查 MESTEST。不要沿用 SS401 event table schema；未連 PostgreSQL／未猜 schema／未做正式 API。
- [x] 規格記錄 ErrorCode／ErrorType 只由 Core writer 證實、午夜 EndDate 可延伸整日、逐列刪除鍵無唯一識別、Core SQL 字串拼接／無分頁風險；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱、`git diff --check`、commit/push；不執行 build／test／browser。下一項 SYS SS403「外部系統整合交易紀錄」。

## 2026-12-02 SYS SS401 事件記錄公司端交付
- [ ] 家用端已只讀核 `YMES.tblsyseventlog` 7 欄、唯一 `recorddate` 非唯一 index、無主鍵，app 僅 INSERT；已交 WP109 dictionary／PG CREATE-only，不重索 DDL、不重建或直接擴權。請確認部署同版事件保留政策、資料讀取 scope、刪除授權與秒級條件可能影響多筆時的允許／提示規則及使用中事件 writer 影響；詳 [SS401 盤點](docs/modules/SYS/事件記錄_SS401.md)。
- [x] 核對 inline Designer `frmUserEventLog`、Standard／Customer Production `wsSYS.LoadEventLog`／`DelEventLog`、Core `clsSYSUserLog`；完成 `function:SYS:EVENT LOG` 查詢、全選、刪除選取及 Delete All DEV。
- [x] 沿用 WP109 `TBLSYSEVENTLOG` metadata／CREATE-only 與 migration 0064 shared provider，無需新表；桌機沒有受保護 Oracle profile，本輪未 live 查 MESTEST。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 規格記錄資料表無 PK 證據、秒級刪除可連帶多筆、KeyValue 前綴 LIKE 與 Delete All 等號條件不一致、Core 字串 SQL／無分頁風險；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱、`git diff --check`、commit/push；不執行 build／test／browser。下一項 SYS SS402「錯誤記錄」。

## 2026-12-02 SYS SS311 序號調整公司端交付
- [ ] 家用端 PPK 唯讀盤點 `tblsysserialcreatemax` 全 schema 無同名／去底線別名 relation；WP112 已交六欄原生 DDL、PK／index、0 trigger metadata 和 PG CREATE-only，**不需重交 DDL**。請補部署同版的 VARCHAR2 BYTE／CHAR、來源字元集與版本對照，並核實計數範圍（NUMBER(19,0) 可能超 Int64）、允許相等的調整語意、調整／刪除與並行產號的鎖定、防倒退／防重及失敗補償契約。詳 [SS311 盤點](docs/modules/SYS/序號調整_SS311.md)。
- [x] 核對 Standard Form／Designer／Def、Standard／Customer Production `wsSYS`、`clsSYSEng`；完成 `function:SYS:SERIAL MAX ADJUST` 四種序號類別查詢、部分字串查詢、單筆調整與多選刪除 DEV。
- [x] 沿用 WP112 `TBLSYSSERIALCREATEMAX` source DDL／metadata／CREATE-only，不新增表；桌機沒有受保護 Oracle profile，未 live 查 MESTEST。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 規格記錄 NUMBER(19,0) 與 Int32 溢位、NULL 舊值編輯失敗、相等值會通過、Core 無 CAS／affected-row check、字串 SQL／LIKE wildcard 及逐筆刪除非原子風險；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱、`git diff --check`、commit/push；不執行 build／test／browser。下一項 SYS SS401「事件記錄」。

## 2026-12-02 SYS SS310 分批序號規則公司端交付
- [ ] 家用端已 PPK 只讀核實共用 `YMES.tblsysserialrulebasis`／`tblsysserialruledetail` 已存在，9／13 欄及 PG NULL／default／PK 外觀符合已交 WP801 source reference，app 分別有 SELECT／無 CRUD；不得重建或重索 DDL。`TBLSYSSERIALCONFIG` 在全 schema 未找到，Oracle DDL／mapping 沿 SS309 已有缺件，不重複索取；此影響 Enable=0。請補核 Enable 0／1／2 的選規則路徑、產品／PS 規則優先序、流水號並發／唯一性，以及 Basis+Detail 儲存失敗補償／交易語意；詳 [SS310 盤點](docs/modules/SYS/分批序號規則_SS310.md)。
- [x] 核對 Standard Form／Designer、Standard／Customer Production `wsSYS` Serial Rule calls、`clsSYSEng.InitSplitLotNo`／`InitNewSerialRuleSplitLot`；完成 `function:SYS:SERIAL SPLITLOT` DEV 三種模式、明細維護、排序、驗證與 Apply。
- [x] 沿用 SS309／WP801 已有 `TBLSYSSERIALRULEBASIS`／`TBLSYSSERIALRULEDETAIL` source DDL／CREATE-only，無 SS310 專屬表；桌機受保護 Oracle profile 不存在，未 live 查 MESTEST。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 規格記錄 Enable 0／1／2 的 Core runtime 差異、舊 Apply 先刪明細後逐筆新增的非原子風險、查無 Basis 時 Core 索引風險；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱與 `git diff --check` 後正常 commit/push；未 build／test／browser。下一項 SYS SS311「序號調整」。

## 2026-12-02 SYS SS309 序號規則設定公司端交付
- [ ] 家用端 PPK 只讀確認 `YMES.tblsysserialrulebasis`（9 欄）／`tblsysserialruledetail`（13 欄）已存在，PG 欄位、NULL、default、PK 外觀符合已交 WP801 CREATE-only；basis 的 app 有 SELECT、detail 無 CRUD，兩表均不得重建或逕自擴權。全 schema 未找到 `tblsysserialconfig`／`xx_tblspcbulist_theil` 同名或去底線別名 relation，repo 也缺可信來源；請提供這兩張的部署同版 Oracle DDL／dictionary（型別、BYTE／CHAR、NULL／default、PK／UK／FK／index／trigger、字元集），並核四類 SerialConfig 交易與失敗補償、THEIL BU／Code 的鍵／scope 及序號唯一性與並發語意。WP801 已交 Basis／Detail DDL 無須重交。詳 [SS309 盤點](docs/modules/SYS/序號規則設定_SS309.md)。
- [x] 核對 THEIL Form／Def、Standard／Customer Production `wsSYS`、`clsSYSEng`／`clsBasis_UPD`、THEIL 廠別清單 `wsSPC`／`clsSPC`；完成 `function:SYS:SERIAL RULE CONFIG` DEV 序號類型、規則／明細編輯、複製／刪除、取樣、四類進階模式及 QCSerial 廠別清單。
- [x] 沿用 WP801 既有 `TBLSYSSERIALRULEBASIS`／`TBLSYSSERIALRULEDETAIL` MESTEST DDL／CREATE-only；`TBLSYSSERIALCONFIG`、`XX_TBLSPCBULIST_THEIL` 無可信 source DDL，桌機受保護 Oracle profile 不存在，未 live 查、未猜建表。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 規格記錄主檔／明細多次呼叫非原子、四筆 SerialConfig 非原子、THEIL SQL 字串拼接與 DDL 缺件；更新索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱與 `git diff --check` 後正常 commit/push；未 build／test／browser。SS310 已接續完成，下一項 SYS SS311「序號調整」。

## 2026-12-02 SYS SS308 Bin基本資料公司端交付
- [ ] 家用端只讀盤點 `YMES.tblsysbin` 已存在、app 僅 SELECT；Core 標準 19 張 Bin 表僅 7 張存在，條件表 `tblwipinvinventory_corr`、`tblsystabledesc` 與九張引用檢查表均未找到同名／去底線別名 relation。詳 [SS308 盤點](docs/modules/SYS/Bin基本資料_SS308.md)。已交 `TBLSYSBIN`、`TBLPRDFTPROGRAMBIN`、`tblwiptemp_samplebin`、`tblprdeqcsamplerule`／`tblprdeqcsamplerulebin`、`tblprdftprogramswbin` source 參考不重索；請核對部署同版動態欄／數量及固定引用的實際用途、IC_FT 啟用條件、合法 BinNo／大小寫、加刪失敗補償與歷史保留。標準 12 張缺表中，以下 9 張 repo 無同名原生來源，請提供部署同版 DDL／dictionary：`bktblinvfgdinbin`、`bktblinvscrinfailbin`、`tblwipcont_bin`、`tblwipcont_rtbin`、`tblwipcont_samplebin`、`tblwiperfbindata`、`tblwipfailbinstate`、`tblwippackinglist_bin`、`tblwipreleaselogbin`。其他既定缺件為 `tblwipinvinventory_corr`、`tblsystabledesc`、`tblprdautosplitbin`、`tblprdpkgbinprofilebin`、`tblwipcont_sortermergelot`、`tblwipcorrelationdetail`、`tblwipeqpsorterbin`；請提供尚缺原生來源／用途。缺表不得視為無引用或直接照搬逐表 ALTER／DROP。
- [ ] 其餘 3 張標準缺表已交部分來源，**不重索已交項**：`bktblwipgoodbinstate`／`bktblwiptemp_samplebin` 已有 `mestest_wip_wp916_metadata.txt` 欄位、P/U/R constraint 與 index 欄位及 `mestest_wip_wp916_create.sql`；請僅補這兩表的 trigger、defaults、來源字元集／完整 BYTE 語意、備份啟用條件及部署同版對照。`tblwiptemp_samplebin` 已有 WP201 原生 CREATE 與 PG CREATE-only，來源只記 NONUNIQUE index 數為 1，請補**原表該 index 的名稱及欄位**與部署同版對照，不以 BK 索引推定。
- [x] 核對 inline Form／Def、Standard／Customer Production Bin Service（兩段一致）、`clsSYSEng`／`clsBasis_UPD`；完成 `function:SYS:BIN BASIS` DEV BinNo 查詢、BinOrder 排序、新增／複製／Apply／Confirm、多選逐筆刪除與刪除守門提示。
- [x] 引用 repo 既有 `TBLSYSBIN` MESTEST source DDL／CREATE-only；該 source 是 dictionary 重建，曾遇 GET_DDL ORA-03135／ORA-12571，桌機受保護 Oracle profile 不存在，本輪未 live 查。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 規格記錄 Bin 刪除的 19／20 張動態欄位更新、9 類固定引用檢查、逐筆非原子與 Service 缺 identifier 驗證；家用端先核部署 schema 再設計 API／schema。更新規格索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱與 `git diff --check` 後正常 commit/push；未 build／test／browser。SS309、SS310 已接續完成，下一項 SYS SS311「序號調整」。

## 2026-12-02 SYS SS307 工單類別設定公司端交付
- [ ] 家用端只讀盤點：`YMES.tblsysmotypebasis` 已存在，10 欄、app 無 CRUD，但來源的 `issuestate`／`datastamp` 兩個 `DEFAULT 0` 未設；`tbloemobasis` 已存在、app 有 SELECT，callback 目標 `tblsysmotype` 在全 schema 無同名／去底線別名 relation。已交 `TBLSYSMOTYPEBASIS` source DDL 不重索、不重建；請核部署同版 Issue Approve／Reject callback 真正目標、MTC 序號與工單引用的刪除邊界、MOTypeNo 範圍／MOTypeCode 唯一性、通知／交易失敗補償，以及原生 snapshot 的 BYTE／CHAR、字元集及部署版本相容性；勿猜建 callback 目標。詳 [SS307 盤點](docs/modules/SYS/工單類別設定_SS307.md)。
- [x] 核對 Standard／Customer Production `frmMOTypeBasis`／Def、`wsSYS.Load/Add/Edit/Del/ApproveMOType`、`clsSYSEng`／`clsBasis_UPD` 與 Serial Rule `MTC` 使用 MOTypeCode；完成 `function:SYS:MOTYPE BASIS` DEV 四狀態、搜尋、Add／Edit／Copy、多選逐筆 Delete／Approve。
- [x] 沿用 `mestest_wip_wp201_unresolved_source_ddl.sql` 的原生 `TBLSYSMOTYPEBASIS` DDL 與 `mestest_wip_wp201_create.sql` CREATE-only；受保護 Oracle profile 不存在，本輪未 live 查 Oracle。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 記錄 Add Service 未驗 MOTypeNo 0–99、Edit／Approve 非 Unfrozen 假 success、Issue callback 寫錯 `tblSYSMOType`、硬刪引用風險；詳 [SS307 規格](docs/modules/SYS/工單類別設定_SS307.md)。更新規格索引、功能清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱與 `git diff --check` 後正常 commit/push；未 build／test／browser。下一項 SYS SS308「Bin基本資料」。

## 2026-12-02 SYS SS306 元件屬性設定公司端交付
- [ ] 家用端已只讀核實 SS306 的 `tblsyscomponentproperty`、`tblwipcomponentproperty`、`tblwipcomponentstate` 均存在且 repo 已有來源 DDL，**不需重交 DDL**；現場欄位／default／索引及既有 app 權限詳 [SS306 盤點](docs/modules/SYS/元件屬性設定_SS306.md)。請確認部署同版來源與既有 snapshot 的對應、`COMPONENT PROPERTY` Issue Job／Detail、呼叫各 WIP 作業時屬性與狀態更新的交易／失敗補償、允許更新的 ComponentState 欄位 allowlist 與 Numeric Accumulate／實際授權語意；ValueList DDL／顯示列與翻譯沿既有缺件。來源 runtime 為呼叫端直接提供元件屬性集合，沒有證據可據此新建 `tblwipcomponentproperty_recive`。
- [x] 核對 Standard／Customer Production `frmComponentPropertyBasis`／Def、`wsSYS.Load/Add/Edit/Del/ApproveComponentProperty`、`clsSYSEng`／`clsBasis_UPD` 與 `clsLot.UpdComponentProperty` 單筆／批次 overload；完成 `function:SYS:COMPONENT PROPERTY BASIS` DEV 四狀態、搜尋、Add／Edit／Copy、多選逐筆 Delete／Approve、System／Other Table。
- [x] 沿用 repo 內 `TBLSYSCOMPONENTPROPERTY`、`TBLWIPCOMPONENTPROPERTY`、`TBLWIPCOMPONENTSTATE` 的原生 MESTEST DDL／CREATE-only refs；桌機受保護 Oracle profile 不存在，本輪未 live 查 Oracle。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 記錄主 Grid ValueList key 誤指 MO、Core `ShowComponentProperty` TableType typo、Other Table 僅支援 `tblWIPComponentState`、dynamic FieldName／SQL 拼接與 `COMPONENT PROPERTY` Issue flow；更新 [SS306 規格](docs/modules/SYS/元件屬性設定_SS306.md)、索引、清冊、handoff 與兩端 TODO。
- [x] 靜態檢閱與 `git diff --check` 後正常 commit/push；未 build／test／browser。下一項 SYS SS307「工單類別設定」。

## 2026-12-02 SYS SS305 生產批屬性設定公司端交付
- [x] 核對 Standard／Customer Production `frmLotPropertyBasis`／Def、`wsSYS.Load/Add/Edit/Del/ApproveLotProperty`、`clsSYSEng`／`clsBasis_UPD` 及 `clsLot.UpdLotProperty_LotCreate`／`UpdLotProperty_OtherTable`；完成 `function:SYS:LOT PROPERTY BASIS` DEV 四狀態、PropertyNo 搜尋、CRUD／Copy、多選逐筆 Delete／Approve、System／Other Table。
- [x] 沿用 `mestest_wip_wp201_unresolved_source_ddl.sql` 的原生 `TBLSYSLOTPROPERTYBASIS` DDL 與 `mestest_wip_wp201_create.sql` CREATE-only；Lot property 值表沿用 WP101 原生 DDL／CREATE-only。受保護 Oracle profile 不存在，未 live 查 MESTEST；未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 記錄 SS305 無 `Controlled` 欄、Grid ValueList key 誤指 MO、`ShowLotProperty` TableType 條件 typo、`LOT PROPERTY` 簽核狀態與 Other Table 動態 identifier 安全交接。
- [x] 更新規格索引、功能清冊、handoff 及兩端 TODO；完成靜態檢閱與 `git diff --check` 後正常 commit/push；未 build／test／browser。下一項 SYS SS306「元件屬性設定」。

## 2026-12-02 SYS SS304 工單屬性設定公司端交付
- [ ] 家用端已只讀核對：`YMES.tblsysmopropertybasis` 已存在但只有 first-phase 推測來源，請提供部署同版 MESTEST 原生 DDL／dictionary（逐欄 datatype、BYTE／CHAR、NULL／default、PK／UK／FK／index／trigger、DataStamp 初值）；請勿以已存在的 YMES 表反推來源。`TBLOEMOPROPERTY` 與 `TBLOEMOPROPERTY_RECIVE` 已有 source DDL，無須重交 DDL；請補兩表逐欄 BYTE／CHAR、資料庫字元集、index／trigger 原始 metadata 及同版證據。另沿 SS302 ValueList 既有缺件補 `TBLSYSVALUELIST` DDL／顯示列與翻譯；確認 MO Property Issue Job／Detail、下線狀態與值更新的交易／失敗補償、固定 `TBLOEMOBASIS` 欄位 allowlist、DateTime／Numeric 與授權語意。詳 [SS304 盤點](docs/modules/SYS/工單屬性設定_SS304.md)。
- [x] 核對 Standard `frmMOPropertyBasis`／inline Def、Standard／Customer Production `wsSYS`、`clsSYSEng`／`clsBasis_UPD` 及 OE `frmMOPropertyDef`／工單下線 runtime；完成 `function:SYS:MO PROPERTY BASIS` DEV 四狀態、搜尋、Add／Edit／Copy、多選逐筆 Delete／Approve、System／Other Table 表單。詳 [SS304 規格](docs/modules/SYS/工單屬性設定_SS304.md)。
- [x] 值表 `TBLOEMOPROPERTY`／`TBLOEMOPROPERTY_RECIVE` 沿用 repo 原生 DDL；`TBLSYSMOPROPERTYBASIS` 只有 first-phase 推測草稿。桌機受保護 Oracle profile 不存在，未 live 查 MESTEST、未猜 basis CREATE；未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 記錄 Core Load TableType filter 誤用 DataType、下線 MOState=3 套用 `TBLOEMOBASIS`、DateTime format／空值處理、dynamic identifier／交易風險及家用端 handoff。
- [x] 更新規格索引、選單清冊、handoff 及兩端 TODO；完成靜態檢閱與 `git diff --check` 後正常 commit/push；未 build／test／browser。下一項 SYS SS305「生產批屬性設定」。

## 2026-12-02 SYS SS303 訂單屬性設定公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：`"YMES".tblsysropropertybasis` 已存在、owner postgres、16 欄、`propertyno` PK／唯一 PK index；所有欄位無 default，DataStamp 可 NULL，app 無 table CRUD／column SELECT、INSERT、UPDATE。結構僅與 first-phase 推測檔外觀一致，不代表 Oracle parity；請提供部署版 `TBLSYSROPROPERTYBASIS` 原生 DDL／dictionary（長度語意、nullable/default、PK／unique／FK／index／trigger），尤其 DataStamp 初值；不可重建或回填既有表。`TBLOEROBASIS`／`TBLOEROPROPERTY` 在 PostgreSQL 全 schema 無同名／去底線 relation，但兩表已交 `database/reference/mestest_oe_receiving_order_source_ddl.sql` 與 CREATE-only，**不重索 DDL**；請補同版 BYTE／CHAR／dictionary 證據與 runtime 欄位 allowlist、建立／簽核交易和引用語意。`TBLSYSVALUELIST` 亦無同名 relation，來源及翻譯沿 SS302 公司待辦。未讀業務列或修改遠端。
- [x] 核對 Standard `frmROPropertyBasis`／inline Def、Standard／Customer Production `wsSYS`、`clsSYSEng`／`clsBasis_UPD`，追至 `clsOEBasis.UpdROProperty_ROCreate`；完成 `function:SYS:RO PROPERTY BASIS` DEV 四狀態、搜尋、Add／Edit／Copy、多選逐筆 Delete／Approve、System／Other Table 設定。
- [x] 更新 [SS303 規格](docs/modules/SYS/訂單屬性設定_SS303.md)：記錄 WinForms ValueList key 指錯 MO 表、Core TableType 篩選誤用 DataType、runtime 只明確支援 `tblOEROBasis`、動態欄位／簽核交易安全風險及家用端固定 API handoff。
- [x] `TBLSYSROPROPERTYBASIS` 在 repo 只有推測欄位草稿；桌機受保護 Oracle profile 不存在，未 live 查 MESTEST、未猜 CREATE。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、選單清冊、公司 handoff、兩端 TODO；靜態檢閱與 `git diff --check` 後正常 commit/push main；未 build／test／browser。下一項 SYS SS304「工單屬性設定」。

## 2026-12-02 SYS SS302 特性設定公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：`"YMES".tblsyselementbasis` 已存在 21 欄、owner postgres、elementno PK／僅 PK index，欄位型別映射及 nullable 與已交 Oracle source DDL 一致；app 有 table SELECT，無 table DML／column INSERT、UPDATE。來源九欄 `elementtype`／`transfertype`／`valuetype`／`elementsequence`／`issuestate`／`controlled`／`inputtype`／`allownull`／`datastamp` 均 `DEFAULT 0`，live 九欄均無 default；DataStamp 在 source Add 未顯式寫入，正式 CAS 設計需處理現況，請勿重建或回填。`TBLSYSVALUELIST` 全 schema 無同名／去底線 relation；`tblsysmesparameter` 已存在且 app 有 SELECT 與 `parameterno` column UPDATE。未讀業務列或修改遠端。ElementBasis 原生 DDL 已交不重索，請補 `CHAR_USED`／`CHAR_LENGTH`／來源字元集；另提供同版 ValueList DDL／dictionary、已核六類 key 的代碼／繁中資源對照或安全等價來源，以及引用、簽核／交易語意；不要求帳密或業務列。
- [x] 核對 `frmElementBasis`／`frmElementDef`、Standard／Customer Production `wsSYS` 方法段、`clsSYSEng` 與 `clsBasis_UPD`；完成 `function:SYS:ELEMENT BASIS` DEV 假資料四狀態、ElementNo 搜尋、Add／Edit／Copy、逐筆批次 Delete／Approve、ValidList／Min-Max／MES Parameter 互動。詳 [SS302 規格](docs/modules/SYS/特性設定_SS302.md)。
- [x] 沿用先前 PowerShell 5.1 + ODP.NET 唯讀取得的 `TBLSYSELEMENTBASIS` DDL／metadata，修正 first-phase CREATE-only reference 的 DEFAULT 與來源註記。ValueList provider/key 已確認；實際 `TBLSYSVALUELIST` 資料列／繁中資源未在 repo，交家用端確認。未使用聊天憑證或讀業務資料。
- [x] 更新規格索引、選單清冊、handoff 及兩端待辦；只做靜態檢閱與 `git diff --check`，未 build／test／browser。下一項 SYS SS303「訂單屬性設定」。

## 2026-12-02 SYS SS301 階段設定公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：`"YMES".tblsysphasebasis` 已存在 9 欄、`phaseno` PK／僅 PK index、owner postgres；`datastamp` 可 NULL 且無 default，app 無 table CRUD／column SELECT、INSERT、UPDATE。欄位型別／nullable／PK 僅與 first-phase 推測檔外觀一致，不代表原生同版；不可重建或憑猜測 SQL 補欄。`TBLSYSPHASE` 在 PostgreSQL 全 schema 無同名／去底線 relation（含 view），不能藉此推定 Oracle 無 synonym。請提供部署同版 PhaseBasis 原生 Oracle DDL／dictionary（型別／長度語意、nullable/default、PK／unique／FK／index／trigger）、`tblSYSPhase` 真實物件／同義詞及其簽核目標，並確認 Add 未寫 DataStamp 時初值、IssueState、PhaseNo 99 保留及簽核交易／補償規則。未讀業務列、未改遠端。
- [x] 核對 Standard frmPhaseBasis／Def、Standard／Customer Production Service 相同的 wsSYS 區段、clsSYSEng／clsBasis_UPD；完成 function:SYS:PHASE BASIS 四狀態、搜尋、CRUD／Copy、逐筆 Delete／Approve、Active 退役與簽核 DEV 假資料。詳 [SS301 規格](docs/modules/SYS/階段設定_SS301.md)。
- [x] tblSYSPhaseBasis first-phase CREATE 欄位均明示推測，桌機無受保護 Oracle profile，未 live 查 MESTEST；未猜可信 DDL、未連 PostgreSQL／未做正式 API/schema/migration/deploy。已記錄核准 SQL 使用 tblSYSPhase、CRUD 使用 tblSYSPhaseBasis 的待核差異，以及硬刪除未用 DataStamp。
- [x] 更新規格索引、選單清冊、handoff 及兩端待辦；完成靜態檢閱與 git diff --check 後 commit/push；未 build／test／browser。SS302 已接續完成，下一項 SYS SS303「訂單屬性設定」。

## 2026-12-02 SYS SS206 EAP 查核規則設定公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：EAPCheckRuleBasis／Equipment／Detail 全 schema 無同名／去底線 relation，repo 無可信同版 DDL；請提供部署版 Oracle DDL／dictionary（欄位型別、長度語意、nullable/default、PK／unique／FK／index／trigger），及設備適用範圍、API 明細鍵、替換／刪除交易與呼叫授權語意。未讀業務列或修改遠端。
- [x] 核對 Standard `frmeapcheckrequest`／主檔 Def、`frmEAPCheckRuleDetail`／Def、`frmSearchEquipmentNo`、Standard／Customer Production `wsSYS`、`clsSYSFunction` 與 `clsBasis_UPD`；完成 `function:SYS:EAP_CHECKREQUEST` 主檔 CRUD／Copy／批次刪除、設備適用範圍星號規則與 API 明細 DEV 假資料互動。詳 [SS206 規格](docs/modules/SYS/EAP查核規則設定_SS206.md)。
- [x] Core 使用 `tblEAPCheckRuleBasis`、`tblEAPCheckRuleEquipment`、`tblEAPCheckRuleDetail`，repo 無可信原生 DDL／metadata。桌機受保護 Oracle attachment 不存在，未 live 查 MESTEST；未依 DML 猜 CREATE／未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、選單清冊、handoff 及兩端待辦；完成靜態檢閱與 `git diff --check` 後 commit/push；未 build／test／browser。下一項 SYS SS301「階段設定」。

## 2026-12-02 SYS SS205 年度定義公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：YearDefinitionBasis 已存在、10 欄、yearno PK、僅 PK index，owner postgres，app 無 table CRUD／column SELECT、INSERT、UPDATE；各欄無 default，與 first-phase 推測檔外觀一致但來源未證實。請提供部署版 Oracle DDL／dictionary、年度範圍／重疊／跨年、歷史引用與簽核規則；不重建現表。未讀業務列或改遠端。
- [x] 核對 Standard WinForms `frmYearBasis`／Def／Designer、Standard／Customer `wsSYS`、`clsYearDefinitionBasis` 與 `clsBasis_UPD`；完成 `function:SYS:YEAR BASIS` 的四狀態、YearNo 搜尋、CRUD／Copy、批次 Delete／Active 退役、核准、日期範圍與本機 audit DEV 假資料。詳 [SS205 規格](docs/modules/SYS/年度定義_SS205.md)。
- [x] repo 的 `tblSYSYearDefinitionBasis` first-phase CREATE 草稿欄位均標為推測，無可採信 MESTEST 原生 DDL／metadata。桌機受保護 Oracle profile 不存在，未 live 查 MESTEST；未依 Core DML 猜 schema，未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、選單清冊、公司交接與兩端待辦；靜態檢閱與 `git diff --check` 後 commit/push；未 build／test／browser。下一項 SYS SS206「EAP查核規則設定」。

## 2026-12-02 SYS SS204 單位設定公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：UnitBasis 已存在、13 欄、unitno PK、僅 PK index、owner postgres，app 有 table SELECT、無 table DML／column INSERT、UPDATE；各欄無 default，與 first-phase 推測檔外觀一致但來源未證實。請提供部署版 Oracle DDL／dictionary、單位換算函式／精度、系統單位與狀態／歷史引用語意；不重建現表。未讀業務列或改遠端。
- [x] 核對標準／Customer `frmUnitBasis`／Def、Standard `wsSYS` 的 Load／Add／Edit／Delete／Approve／轉換名稱方法，以及 `clsSYSUnit`／`clsBasis_UPD`；完成 `function:SYS:UNIT BASIS` 的狀態篩選、UnitNo 搜尋、CRUD／Copy、批次刪除／退役、核准、轉換模式與本機 audit DEV 假資料。詳 [SS204 規格](docs/modules/SYS/單位設定_SS204.md)。
- [x] `tblSYSUnitBasis` 在 first-phase CREATE 草稿欄位均帶推測註記，沒有可採信 MESTEST 原生 DDL／metadata。桌機受保護 Oracle profile 不存在，未 live 查 MESTEST；未依 Core DML 猜欄位，未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、選單清冊、公司交接與兩端待辦；完成靜態檢閱與 `git diff --check` 後 commit/push；未 build／test／browser。SS205 已接續完成，下一項 SYS SS206「EAP查核規則設定」。

## 2026-12-02 SYS SS203 外部系統整合設定公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：ERPSetting／MessageQueueBasis 全 schema 無同名／去底線 relation；未讀 secret／設定值或改遠端。ERP 的 WP402 dictionary 欄位／鍵與重建 CREATE-only 已交，不重索清冊，但 metadata 未記完整 BYTE／CHAR 長度語意、default／trigger；請補同版 Oracle DDL 或上述缺失 dictionary 資訊。Queue 請補同版完整 DDL／metadata，並確認 ActiveERP 唯一性、設定生效交易與 secret 輪替規則。
- [x] 核對 `frmERPSetting`／Designer、Standard `wsSYS`、讀取 `clsSYSParameter`、寫入 `clsBasis_UPD`，及 Queue Form／`wsSYS`／`clsSYSEng`；完成 `function:SYS:ERP SETTING` DEV 合成 ERP API／MiddleWare、Active ERP、EAI registration、EQP／EDA EAP mode、Queue 新版 CRUD／Copy modal。密碼欄只唯寫，沒有真實設定值。詳 [SS203 規格](docs/modules/SYS/外部系統整合設定_SS203.md)。
- [x] `TBLSYSERPSETTING` 使用 repo WP402 MESTEST dictionary metadata 與重建型 CREATE-only ref（非原生 Oracle DDL）；`TBLSYSMESSAGEQUEUEBASIS` DDL／metadata 缺件。受保護 Oracle profile 不存在，未 live 查 MESTEST；未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、選單清冊、handoff 與家用待辦；靜態檢閱、`git diff --check` 後 commit/push；未 build／test／browser。SS204／SS205 已完成，下一項 SYS SS206「EAP查核規則設定」。

## 2026-12-02 SYS SS202 MES參數公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：MESParameter 已存在、16 欄／PK／default 與 QC 既有 CREATE-only 一致，app 有 table SELECT 及 `parameterno` column UPDATE、無 table DML；此共用表不重建或重索已有 DDL。MESParameterSQLCMD／SQLCMDMap 全 schema 無同名／去底線 relation，repo 無可信原生 DDL；請補部署版兩表 Oracle DDL／dictionary、排序／綁定／執行權限及交易語意。未讀業務列、未修改遠端。
- [x] 核對 `frmMesParameter`／Def、SPC `frmMesParameterSQLCMDMap`／Def、Standard `wsSYS` 與 `clsSYSMesParameter`；完成 `function:SYS:MES PARAMETER` DEV 四狀態、ParameterNo 搜尋、CRUD／Copy、Delete／Active 退役、核准／Pending 示意、Table 值預覽及 SPC SQLCMD 編輯／排序／對應／本機測試提示。詳 [SS202 規格](docs/modules/SYS/MES參數_SS202.md)。
- [x] 主表 `TBLSYSMESPARAMETER` 沿用 repo 已存 MESTEST 原始 DDL 與 PostgreSQL CREATE-only ref；`TBLSYSMESPARAMETERSQLCMD`／`TBLSYSMESPARAMETERSQLCMDMAP` 的 DDL／metadata 缺件。桌機受保護 Oracle attachment 不存在，未 live 查 MESTEST；DEV 未執行 SQL、未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、選單清冊、handoff 及兩端待辦；靜態檢閱與 `git diff --check` 後 commit/push；SS203–SS205 已接續完成，下一項 SYS SS206「EAP查核規則設定」。

## 2026-12-02 SYS SS201 系統參數公司端交付
- [ ] 家用 PPK／SSH 唯讀 catalog：SYSParameter 已存在 25 欄、parameterno 單欄 PK／僅 PK index，app 有 table SELECT、無 table DML／column INSERT、UPDATE；未讀參數值、secret 或 default 表達式，未改遠端。Repo 缺可信部署同版 Oracle DDL／dictionary；請提供完整 DDL／metadata、跨類別 ParameterNo 唯一性、PasswordRule 批次／刪除交易與設定消費者語意，不重建現表。
- [x] 核對 inline frmSYSParameterBasis、Standard wsSYS Load／Upd／DelPasswordRule／SMTP／SMS Test 與 clsSYSParameter；完成 function:SYS:SYS PARAMETER DEV 五頁籤、SystemInfo／Privilege／SMTP／SMS／PasswordRule、Apply／Confirm／Default、密碼遮蔽與本機測試提示。詳 [SS201 規格](docs/modules/SYS/系統參數_SS201.md)。
- [x] tblSYSParameter 無可信同版 Oracle DDL／CREATE-only；已知兩個本機 attachment 路徑不存在，未 live 查 MESTEST、不猜 CREATE。DEV 不讀真實密碼、不連 Service／資料庫、不寄信／發簡訊；未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、清冊、handoff 與兩端待辦；完成靜態檢閱與 git diff --check 後 commit/push；未 build／test／browser。下一項 SYS SS202「MES參數」。

## 2026-12-02 SYS SS105 系統物件對應表公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`TBLSYSOBJECTFILE` 全 schema 無同名／去底線 relation，repo 無可信同版 DDL；未讀業務列或修改遠端。請提供部署版 Oracle DDL／dictionary（欄位型別／長度語意、nullable/default、PK／unique／FK／index／trigger）與 ObjectId／FormName／ExecutionFile 實際引用、刪除及授權規則，不依 Core DML 猜表。
- [x] 核對 inline `frmObjectFileForm`／Def、Standard `wsSYS` `Load/Add/Edit/DelObjectFileForm`、`clsSYSFunction`／`clsBasis_UPD` 及 runtime `clsObjectFile.LoadObjectFile`；完成 `function:SYS:SYS OBJECT FILE FORM` DEV ObjectId 搜尋、欄位 Grid、三語描述、Add／Edit／多選 Delete 與 DataStamp／audit 示意。詳 [SS105 規格](docs/modules/SYS/系統物件對應表_SS105.md)。
- [x] Core 目標 `tblSYSObjectFile`；repo 無可信 Oracle DDL／CREATE-only reference，桌機無可用受保護 Oracle profile，本輪未 live 查 MESTEST、不猜 CREATE。舊 runtime 會用 ObjectId 對應 DLL／Form；Web 僅能映射固定 route allowlist。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、清冊、交接及兩端待辦；完成靜態檢閱與 `git diff --check` 後 commit/push；未 build／test／browser。下一項 SYS SS202「MES參數」。

## 2026-12-02 SYS SS104 系統建模公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：FlowBasis／FlowNodeBasis 已存在、9／10 欄、各只有 PK index，app 對前者無 table CRUD／column SELECT、INSERT、UPDATE，後者有 table SELECT；結構僅與 first-phase 推測檔外觀一致，勿視為原生同版。FlowNodeXML_CLOB 全 schema 無同名／去底線 relation；請提供三表部署同版 Oracle DDL／dictionary（包括鍵、長度語意、FK／index／trigger）、CLOB 語系格式和節點替換／交易／併發規則。未讀業務列或改遠端。
- [x] 核對標準 `frmFlowBasis`／Def／`frmFlowDraw`／節點 Def、`wsSYS`／`wsOP` Service、`clsSYSFunction`／`clsBasis_UPD` Core；完成 `function:SYS:SYS FLOW` Vue DEV 流程 CRUD／Copy／多選刪除、圖形預覽與 Function／BR／子流程／連線／AND 群組互動。詳 [SS104 規格](docs/modules/SYS/系統建模_SS104.md)。
- [x] `TBLSYSFLOWBASIS`、`TBLSYSFLOWNODEBASIS`、`TBLSYSFLOWNODEXML_CLOB` 沒有可信同版 DDL；repo first-phase 前兩表欄位註解明示推測。桌機無可用受保護 Oracle profile，本輪未 live 查 MESTEST、不採用猜測 CREATE。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、清冊、交接及兩端待辦；靜態檢閱與 `git diff --check` 後 commit/push；未 build／test／browser。下一項 SYS SS105「系統物件對應表」。

## 2026-12-02 SYS SS103 系統資料表公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`TBLSYSTABLEMAP`／`TBLSYSTABLEDESC`／`TBLSYSFORMDESC` 全 schema 無同名／去底線 relation，repo 無可信同版 DDL；未讀業務列或修改遠端。請提供部署同版三表 Oracle DDL／dictionary、附件欄位／物理格式、CRUD／附件／匯出授權、鍵與引用規則；勿依 Core DML 猜表。
- [x] 核對標準 `frmSystemTable`／Def／Map／MapSelect／export Form、Standard／Customer `wsSYS` wrappers、Standard `clsSYSFunction`；完成 `function:SYS:SYSTEM TABLE` Vue DEV 三頁籤、搜尋／篩選、CRUD／Copy／多選刪除、靜態 Diff Compare、附件文字預覽及 Word 匯出範圍預覽。詳 [SS103 規格](docs/modules/SYS/系統資料表_SS103.md)。
- [x] `TBLSYSTABLEMAP`、`TBLSYSTABLEDESC`、`TBLSYSFORMDESC` 在 repo 無可信原生 DDL／CREATE-only reference；桌機無受保護 Oracle profile，本輪未 live 查 MESTEST。未猜 CREATE；家用端先核 PostgreSQL catalog，同版 Oracle DDL／metadata 到位後才產 CREATE-only／migration。未連 PostgreSQL／未做正式 API/schema/deploy。
- [x] 更新規格索引、清冊、交接及兩端待辦；完成靜態檢閱與 `git diff --check` 後 commit/push；未 build／test／browser。下一項 SYS SS104「系統建模」。

## 2026-12-02 SYS SS102 系統功能公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`"YMES".tblsysfunction`／`tblsysmenuitem` 已存在、app 有 SELECT 而無 table DML／column INSERT、UPDATE，欄位／nullable／default／PK 與既有正常表 CREATE-only 一致；不重建或重索其已交 DDL。`TBLSYSMENUITEM_DISABLE` 全 schema 無同名／去底線 relation，repo 正常 MenuItem DDL 不含 Disable；請補部署同版 Disable Oracle DDL／dictionary、雙表搬移交易與重複存在時裁決。未讀業務列、未改遠端。Repo 導航 FunctionNo／MenuNo 關聯註明為待確認的暫定匹配，請提供部署版來源語意及排序、刪除與外部引用規則。
- [x] 核對標準 Form／Def、Standard／Customer Service wrapper、標準 Core；完成 `function:SYS:SYS FUNCTION` Vue DEV 查詢、CRUD／複製、多選刪除、ExecutionMode、FunctionOrder 與 MenuState 隱藏／啟用互動。規格與家用端 handoff 見 [SS102](docs/modules/SYS/系統功能_SS102.md)。
- [x] 沿用 repo 既有 Oracle source DDL／YMES CREATE-only reference；桌機沒有受保護 Oracle profile，本輪未 live 查 MESTEST；未連 PostgreSQL／未實作 API/schema/migration/deploy。選單搬移 transaction、跨模組排序、刪除關聯及 FunctionKey／URL server allowlist 待家用端確認。
- [x] 更新規格索引、清冊、交接及兩端待辦；靜態檢閱與 `git diff --check` 後 commit/push；未 build／test／browser。SS103 已完成，下一項 SYS SS104「系統建模」。

## 2026-12-02 SYS SS101 系統模組公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`"YMES".tblsysmodule` 已存在、7 欄與既有來源 CREATE-only 的型別／nullable／default／PK 一致，app 有 table SELECT，無 table DML／column INSERT、UPDATE；不重建或重索 DDL。Repo 靜態導航同時引用 Module／MenuItem／Function，Module 與 FunctionNo／MenuNo 的來源關聯、刪除引用／排序交易語意仍請公司核實。未讀業務列、未改遠端。
- [x] 核對標準 `frmSYSModuleBasis`／Def inline Designer、標準 wsSYS `Add/Edit/Del/LoadModule` Service，以及 `clsSYSFunction`／`clsBasis_UPD` Core；完成 `function:SYS:SYS MODULE` Vue DEV ModuleNo／ModuleOrder CRUD、複製、多選刪除、順序重排及稽核欄位示意。規格見 [SS101](docs/modules/SYS/系統模組_SS101.md)。
- [x] Oracle `TBLSYSMODULE` source DDL 與 YMES CREATE-only reference 已在 repo；本次未重新 live 查 MESTEST。表同時供主選單使用，ModuleNo 與 MenuItem／Function／資源鍵的刪除關聯待家用端核實；Core 重排交易／鎖定語意未證實。未連 PostgreSQL／未做正式 API/schema/migration/deploy。
- [x] 更新規格索引、清冊、交接與兩端待辦；靜態檢閱後 `git diff --check`、commit/push；未 build／test／browser。後續接續 SYS SS102「系統功能」。

## 2026-12-02 UR304 代理人查詢公司端交付
- [ ] 家用 PPK／SSH 唯讀確認 UserGroup／UserBasis 兩候選表均已存在；前者 app 無 table CRUD／column SELECT、INSERT、UPDATE，後者有 table SELECT，非系統 schema `%agent%` relation 無結果；未讀業務列或改遠端。已交兩表 DDL 不重索。請沿 UR303 提供部署版 `LoadUserAgent` Core／去識別 SQL，確認空 UserNo 的 All 範圍及跨使用者功能／資料授權、方向、期限與 GroupType 重複列，不得把候選 UserGroup 視為已證實來源。
- [x] 核對 `frmUserAgentShow` inline Form／Designer、標準與 Customer `LoadUserAgent` Service（方法本文相同），完成 `function:USR:SHOW USER AGENT` DEV 指定 UserNo／All 查詢、四欄 Grid 與 Find 定位；規格見 [UR304](docs/modules/USR/代理人查詢_UR304.md)。
- [x] Form All 模式省略 UserNo；Service 將空條件傳至 Core。標準 `objUSRSecurity.LoadUserAgent` Core 缺件，無法確認代理方向、有效日期、全量範圍或資料授權。`TBLUSRUSERGROUP` 只屬候選；桌機無受保護 Oracle profile，未 live 查 MESTEST／未連 PostgreSQL。
- [x] 更新規格索引、清冊、交接檔與兩端待辦；未做正式 API／schema／migration／部署，未 build／test／browser。完成靜態檢閱與 `git diff --check` 後 commit/push；USR 分類交付後接續 SYS「系統模組」（SS101）。

## 2026-12-02 UR303 代理現況查詢公司端交付
- [ ] 家用 PPK／SSH 唯讀確認 UserGroup 已存在 6 欄、來源複合 PK／僅 PK index、app 無 table CRUD／column SELECT、INSERT、UPDATE；UserBasis 已存在且 app 有 SELECT，未讀業務列、未改遠端。已有 UserGroup DDL 不重索；請提供部署同版 `objUSRSecurity.LoadUserAgent` Core／去識別 SQL，確認實際 relation、UserNo／Agent／AgentOf 方向、截止與空日期規則、GroupType 重複與授權範圍；此項供 UR301、UR303、UR304 共用。
- [x] 核對 `frmUserAgentCur` inline Form／Designer、標準與 Customer `LoadUserAgent` Service（本文逐行相同），完成 `function:USR:SHOW CURRENT AGENT` DEV 目前使用者、唯讀代理 Grid 與精確 Find；規格見 [UR303](docs/modules/USR/代理現況查詢_UR303.md)。
- [x] `objUSRSecurity.LoadUserAgent` 標準 Core 未找到；有效日期過濾、代理方向和回傳關聯未證實。Repo 有 `TBLUSRUSERGROUP` source DDL，但未證實為本功能查詢目標；桌機無受保護 Oracle profile，未 live 查 MESTEST／未連 PostgreSQL。
- [x] 更新規格索引、選單清冊、公司交接檔及兩端待辦。未實作正式 API／schema／migration／部署；未 build／test／browser。靜態檢閱與 `git diff --check` 後 commit/push；下一項 UR304「代理人查詢」。

## 2026-12-02 UR302 取消使用者代理人公司端交付
- [ ] 家用 PPK／SSH 唯讀核實 UserGroup 候選表存在且 app 無 table CRUD／column SELECT、INSERT、UPDATE；未讀業務列或改遠端，已交 DDL 不重索。請提供部署同版 `DelUserAgent`／`LoadUserAgentJoinUserSecurity` Core／去識別 SQL，核對實際刪除表與條件、空 Agent／日期、全數／單筆與跨 GroupType 範圍、無資料結果、交易／歷史保留及登入者授權。
- [x] 核對 `frmUserAgentDel` inline Form／Designer、標準與 Customer `DelUserAgent`／`LoadUserAgentJoinUserSecurity`（方法本文逐行相同），完成 `function:USR:AGENT DELETE` DEV 全數／單筆取消、代理 Grid、查詢選擇與確認對話框；規格見 [UR302](docs/modules/USR/取消使用者代理人_UR302.md)。
- [x] 標準 `objUSRSecurity.DelUserAgent`／`LoadUserAgentJoinUserSecurity` Core 缺件。全部取消時舊 Form 省略 Agent；Core 的空值刪除範圍與 `TBLUSRUSERGROUP` 關係未證實。桌機無受保護 Oracle profile，未 live 查 MESTEST／未連 PostgreSQL／未猜 CREATE SQL。
- [x] 更新規格索引、選單清冊、公司交接檔及兩端待辦。未實作正式 API／schema／migration／部署；未 build／test／browser。靜態檢閱與 `git diff --check` 後 commit/push；UR303 已完成，下一項 UR304「代理人查詢」。

## 2026-12-02 UR301 使用者代理人設定公司端交付
- [ ] 家用 PPK／SSH 唯讀核實 UserGroup 候選表存在，6 欄／來源複合 PK、僅 PK index，app 無 table CRUD／column SELECT、INSERT、UPDATE；UserBasis 已存在、app 有 table SELECT；未讀業務列或改遠端。UserGroup／UserBasis 既有 DDL 不重索。請提供部署同版 `SetUserAgent` Core／去識別 SQL，確認實際寫入 relation、Agent／AgentOf 方向、有效期限／建立時間、跨 GroupType、多筆與覆蓋／交易規則；`LoadUserAgent` 共用來源沿 UR303。
- [x] 核對 `frmUserAgentSet` inline Form／Designer、標準與 Customer `LoadUserSecurity`／`SetUserAgent` Service，完成 `function:USR:AGENT SET` Vue DEV 搜尋／手輸代理人、截止日期、來源檢查與成功回執；規格見 [UR301](docs/modules/USR/使用者代理人設定_UR301.md)。
- [x] 標準 `objUSRSecurity.SetUserAgent` Core 實作未找到；`TBLUSRUSERGROUP` 雖有既有 source DDL，但是否為 UR301 的寫入目標未證實。桌機無受保護 Oracle profile，未即時查 MESTEST／未猜 schema 或 CREATE SQL；家用端先取得部署同版 Core 並唯讀核實 live relation／權限，再設計正式 API。
- [x] 更新規格索引、選單清冊、公司交接檔及兩端待辦。未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。靜態檢閱與 `git diff --check` 後 commit/push；UR302 已完成，UR303 已完成，接續 UR304「代理人查詢」。

## 2026-12-02 UR204 廠區工作日曆公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`TBLUSRWorkTime` 與 `TBLUSRWorkTimeTemplate` 全 schema 均無同名／去底線 alias relation，repo 無兩表可信同版 Oracle DDL；未讀業務列、未改遠端。請補部署同版 WorkTime 的 Oracle DDL／dictionary（型別／長度語意、nullable/default、PK／unique／FK／index／trigger／稽核），Template DDL 沿 UR203；並確認 SiteNo 來源與授權、年月與對象鍵、Confirm、跨午夜／負分鐘及月份替換交易語意。Core Confirm 缺 WorkYear 的行為須明確處置。
- [x] 核對 `frmWorkTime`／inline Designer、`frmWorkTimeCopy`、標準與 Customer 的 `LoadWorkTime`／`AddWorkTime`／`DelWorkTime`／`UpdWorkTime`／Confirm／Cancel Service 方法（本文逐字相同），以及 `clsWorkTime`。完成 `function:USR:SITE WORK TIME` Vue DEV 與 [UR204 規格／家用端 handoff](docs/modules/USR/廠區工作日曆_UR204.md)。
- [x] DEV 涵蓋 SiteNo／ObjType 0、月曆切換、啟用樣板套用、逐日排班、月份完整性檢查、Confirm 月存、Reset 與未存離開提示；跨午夜工時保留舊 Form DateDiff 負值行為。
- [x] `tblUSRWorkTime` 的原生 DDL／metadata 不在 repo；`D:\iMES` 來源只見 DML，桌機無受保護 Oracle profile，未 live 查 MESTEST，沒有猜 CREATE SQL。家用端需核 live table、Confirm 年月範圍、Site ACL 與模板關聯。
- [x] 已更新規格索引、選單清冊、公司交接檔及兩端待辦。未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。靜態檢閱與 `git diff --check` 通過後 commit/push；UR301 已完成，UR302 已完成，UR303 已完成，下一項 UR304「代理人查詢」。

## 2026-12-02 UR203 工作日曆樣板公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`TBLUSRWorkTimeTemplate` 和相依 `TBLUSRWorkTime` 全 schema 無同名／去底線 alias relation，repo 無可信同版 DDL；請提供部署版 Template Oracle DDL／dictionary（欄位、型別／長度語意、nullable/default、PK／unique／FK／index／trigger），WorkTime DDL 沿 UR204。另確認樣板引用、硬刪與歷史保留、跨午夜／負分鐘及簽核狀態更新規則。未讀業務列、未修改遠端。
- [x] 核對 frmWorkTimeTemp／frmWorkTimeTempDef inline Designer、標準／Customer wsUSR Load／Add／Edit／Delete／ApproveWorkTimeTemplate、clsWorkTime 與 clsBasis_UPD；Customer／標準對應 Service 方法區段相同。完成 function:USR:WORKTIME TEMPLATE Vue DEV 與 [UR203 規格／家用端 handoff](docs/modules/USR/工作日曆樣板_UR203.md)。
- [x] DEV 涵蓋四狀態、TemplateNo 篩選／Find、CRUD／Copy、Apply／Confirm、多選刪除／停用、直接／Issue Management 簽核模擬、跨午夜分鐘計算及色彩選擇。
- [x] repo 沒有 tblUSRWorkTimeTemplate 原生 DDL／metadata 或可信 CREATE-only；目前只在 navigation seed／menu migration 出現 issuetable 名稱。桌機受保護 Oracle profile 不存在，未 live 查 MESTEST；沒有猜測欄位或新增 schema／migration。家用端需核 live table 與 WorkTime TemplateNo 關聯。
- [x] 已更新規格索引、功能清冊、公司交接檔與兩端待辦。未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。UR204「廠區工作日曆」已接續完成；UR301 已完成，UR302 已完成，UR303 已完成，下一項為 UR304「代理人查詢」。


## 2026-12-02 UR202 班別基本資料公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`"YMES".tblusrshiftbasis` 已存在 13 欄、owner postgres、複合 PK `(departmentno,shiftno)`、僅 PK index，全部欄位無 default，`ymes_app` 有 table SELECT、無 table／column INSERT／UPDATE 或 table DELETE。欄位與 first-phase 推測 SQL 外觀一致，非來源完整證據；請提供部署同版 ShiftBasis Oracle DDL／dictionary（含長度語意、nullable/default、PK／unique／FK／index／trigger），不可重建。`ShiftExceptionTime` 全 schema 無同名／去底線 relation，DDL 沿 UR103 不重索；確認班別硬刪與例外明細／歷史、替換交易與跨日語意。未讀業務列、未改遠端。
- [x] 核對標準／Customer frmShiftBasis、frmShiftDef、frmShiftExceptionTime，以及 wsUSR 班別主檔／簽核／異常時數方法、clsUSRDepartment、clsBasis_UPD、clsWorkTime；標準與 Customer 對應 Service 方法區段相同。完成 function:USR:SHIFT BASIS Vue DEV 假資料及 [UR202 規格／家用端 handoff](docs/modules/USR/班別基本資料_UR202.md)。
- [x] DEV 涵蓋四狀態、部門／班別篩選、11 個資料欄位、Add／Edit／Copy、Apply／Confirm、刪除／停用、直接／外部簽核模擬、Work Time 入口及班別異常時間完整替換；資料只存在元件記憶體。
- [x] repo first-phase ShiftBasis CREATE 欄位為推測，不當作原生 DDL。家用端先前只讀 catalog 已記錄 YMES.tblusrshiftbasis 存在、複合 PK 與 app SELECT；完整欄位 metadata、ShiftExceptionTime 與 Exception Basis 物件仍待家用端核實。桌機無受保護 Oracle profile，未 live 查 MESTEST；沒有新 CREATE／migration。
- [x] 已更新規格索引、選單清冊、公司交接檔及兩端待辦。未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。UR203、UR204 已接續完成；UR301 已完成，UR302 已完成，UR303 已完成，下一項為 UR304「代理人查詢」。


## 2026-12-02 UR201 部門基本資料公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`"YMES".tblusrdepartmentbasis` 存在 14 欄，型別／nullable／四個 default／PK 與既有 Department CREATE-only 一致、僅 PK index；`ymes_app` 有 table SELECT，無 table／column INSERT／UPDATE 或 table DELETE；未讀業務列、未修改遠端。Department 原生 DDL 已交不重索。ShiftBasis 存在但無指向 Department 的 catalog FK；請確認部門硬刪連動班別與其他程式層引用／歷史保留及權限範圍，勿由缺 FK 推斷安全可刪。
- [x] 核對 `frmDepartmentBasis`／`frmDepartmentDef` inline Form／Designer、標準與 Customer `wsUSR` Load/Add/Edit/Delete/Approve、`clsUSRDepartment` 與 `clsBasis_UPD`；完成 `function:USR:DEPARTMENT BASIS` Vue DEV 假資料互動及 [UR201 規格／家用端 handoff](docs/modules/USR/部門基本資料_UR201.md)。
- [x] DEV 涵蓋四狀態、DepartmentNo 搜尋、12 個可見欄位、Add／Edit／Copy、Apply／Confirm 差異、逐筆多選刪除／停用、兩種簽核路徑及 Work Time 入口提示；資料僅留在元件記憶體。
- [x] 沿用 2026-11-20 Oracle 唯讀 DDL／metadata refs；修正 `database/reference/mestest_wip_wp803_department_create.sql` 之 CREATE-only schema 為 `"YMES"`。家用端先前已記錄 live 表欄位／PK 相符、0087 defaults、0085 SELECT 權限；UR201 不需新 schema／migration。
- [x] 已更新選單清冊、規格索引、公司交接檔與兩端待辦。公司桌機本次未重新查 Oracle／未連 PostgreSQL／未實作正式 API／schema／migration／部署；未 build／test／browser。完成靜態檢閱及 `git diff --check` 後 commit/push；UR202「班別基本資料」已接續完成。

## 2026-12-02 UR106 變更密碼公司端交付
- [x] 核對標準／Customer `frmChangePassword` inline Form／Designer 與 `wsUSR.ChangePassword`；確認舊密碼只在桌面端對 `gPassword` 快取比較、Service 只收新密碼與 `ResetPassword=0`，並記錄 Core 實作缺件及呼叫前更新 `gPassword` 的失敗狀態風險。
- [x] 完成 `function:USR:CHANGE PASSWORD` Vue DEV 遮罩輸入、合成政策檢查、成功／取消清空；不保存、不輸出、不送出密碼，且明示未驗證舊密碼。
- [x] 更新 [UR106 規格與家用端安全 handoff](docs/modules/USR/變更密碼_UR106.md)、清冊與規格索引。UR101 已記錄 live `TBLUSRUSERBASIS.password` 為 `varchar(255)`；本功能不新增資料表或 CREATE-only SQL。
- [x] 未連 PostgreSQL／實作正式 API／schema／migration／部署；未使用 Oracle；未 build／test／browser。完成靜態檢閱與 `git diff --check` 後 commit/push；UR202「班別基本資料」已接續完成。

## 2026-12-02 UR105 顯示群組使用者公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`YMES.tblusrusergroup`、`tblusrgroupbasis`、`tblusruserbasis` 已存在，owner postgres，分別 6／10／21 欄且各只有 PK 索引；app 對前兩表無 table SELECT 或 column SELECT，UserBasis 有 table SELECT；未讀帳號／群組業務列、未改遠端。已存在的 UserGroup 不重索 DDL 或重建；GroupBasis 原生 DDL 沿 UR102。請補部署版 `objUSRSecurity.LoadUserGroup` 實作／去識別 SQL，核實 UserName join、三種查詢範圍及 AgentOf／日期語意，並確認可查 All／跨群組的 Function 與資料範圍授權；不得以另一 `clsUSRGroup.LoadUserGroup` 推代。
- [x] 核對 `frmUserGroupShow`／inline Designer、標準／Customer `wsUSR.LoadUserGroup` 與 `clsUSRGroup.LoadUserGroup`；確認 UserNo、GroupNo、All 三種唯讀查詢、七個 Grid 欄位、GroupType 0–6 對照、UserNo Find 定位及隱藏 Print。
- [x] 完成 `function:USR:SHOW GROUP USER` Vue DEV 假資料查詢、使用者／群組選擇、全體成員、GroupType 顯示與 UserNo 定位，不提供編輯功能。
- [x] 更新 [UR105 規格與家用端 API／schema handoff](docs/modules/USR/顯示群組使用者_UR105.md)、清冊與規格索引。`TBLUSRUSERGROUP` source DDL／CREATE-only 已存在；Form 委派的 `objUSRSecurity.LoadUserGroup` 缺可讀 Core source，家用端先前 metadata 顯示 `ymes_app` 無 table-level SELECT。
- [x] 未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。完成靜態檢閱與 `git diff --check` 後 commit/push；UR106「變更密碼」已接續完成。

## 2026-12-02 UR104 群組權限設定公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`TBLUSRGroupPriv`／`TBLUSRGroupPrivControl`／`TBLUSRGroupPriv_Class` 全 schema 均無同名或去底線別名 relation，repo 無這三表同版來源 DDL；請提供部署版 Oracle DDL／dictionary（欄位、長度語意、default、PK／unique／FK／index／trigger／稽核欄）。`tblusrgroupbasis` 已存在但 app 無 SELECT，原生 DDL 沿 UR102；Function／Module／OP／ProductionSegment 與候選 AccessoryState 已存在，app 有 SELECT，僅確認部分欄位未認定語意 parity。SS510 Core 已確認 `tblSYSFunctionControl` 為控制項設定實際 relation，但原生 DDL／metadata 仍缺；`TBLEQPACCESSORYCATEGORY` 同名／去底線 relation 均缺，Category 既有 source DDL 沿 EP201 不重索。請確認該頁模治具類別／狀態 lookup 的實際 Core SQL／relation、Group PrivType 11 `NotSelected` 與未傳／空集合語意、替換 transaction／授權及停用清理規則。未讀業務列、未改遠端。
- [x] 核對標準 `frmGroupPrivilege`／Def／`frmGroupControlPrivilegeDef`、`wsUSR.LoadGroupPrivDefine`／`UpdGroupPriv`／`LoadGroupControlPriv`、`clsUSRGroup.ShowGroupPriv`／`UpdGroupPriv`／`LoadGroupControlPriv`；確認 PrivType 0 系統功能、1 作業站、2 製程段、11 模治具狀態，及控制項 `UpdateDBFlag=1` 篩選。
- [x] 完成 `function:USR:GROUP PRIVILEGE` Vue DEV 合成群組、四類權限雙清單、搜尋、加入／移除、ControlPriv／控制項設定、Apply／Confirm／還原。
- [x] 更新 [UR104 規格與家用端 API／schema handoff](docs/modules/USR/群組權限設定_UR104.md)、清冊與規格索引。`TBLUSRGroupPriv`、`TBLUSRGroupPrivControl`、`TBLUSRGroupPriv_Class` 原生同版 DDL／metadata 缺件；桌機無受保護 Oracle profile，未 live 查 MESTEST；未猜 CREATE-only。家用端核 live PG、Oracle DDL、權限及完整替換 transaction。
- [x] 未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。完成靜態檢閱與 `git diff --check` 後 commit/push；UR105「顯示群組使用者」已接續完成。

## 2026-12-02 UR103 除外工時項目基本資料公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`TBLUSRShiftExceptionTime`／`TBLUSROperatorLoginExcep` 在 PostgreSQL 全 schema 無同名或去底線別名 relation，非系統 schema 名稱含 `excep` 的 relation 亦無；未讀業務列、未修改遠端。請提供部署 MES 同版 `clsUSRSecurity.Load/Add/Edit/DelExceptionBasis` 實作或資料字典，以確認主檔真實名稱與完整 Oracle DDL／metadata（含欄位型別／長度語意、nullable／default、PK／unique／FK、index／trigger）；另提供上述兩個下游表與其他已知引用的同版 DDL／metadata，以及硬刪、歷史名稱保留／失敗交易規則。不可由 UI 猜表名。
- [x] 核對 `frmUSRExceptionItem`／Def inline Designer、標準及 Customer `wsUSR` 的 Load/Add/Edit/Delete Service；追 `clsWorkTime` 對班別例外與操作員登入例外 `ExceptionItemNo` 的使用。
- [x] 完成 `function:USR:USER EXCEPTIONITEM` Vue DEV 合成清單、單字元數字代碼／50 字原因、CRUD／複製／多選刪除與 Confirm／Apply 互動；不加來源沒有的 IssueState／核准流程。
- [x] 更新 [UR103 規格與家用端 API／schema handoff](docs/modules/USR/除外工時項目基本資料_UR103.md)。基礎 `clsUSRSecurity` 實作與 ExceptionItem 主檔原生 DDL／metadata 不在可讀 source／repo references；直接表名不猜。刪除的下游使用與外鍵仍待家用端核對。
- [x] 桌機無受保護 Oracle profile，未 live 查 MESTEST；未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。完成靜態檢閱與 `git diff --check`；UR104 群組權限設定已接續完成。

## 2026-12-02 UR102 群組基本資料公司端交付
- [ ] 家用端 PPK／SSH 唯讀 catalog：`"YMES".tblusrgroupbasis` 已存在 10 欄，owner postgres，僅 GroupNo PK index；外觀與 first-phase 推測參考檔一致，但仍無法證實符合原生版。`TBLUSRGroupPriv` 全 schema 無同名／去底線別名 relation；UserGroup／`xxtblwaitpriv` 已存在，沿用既有 source DDL／CREATE-only，不重索或重建。上述三張已存在表 `ymes_app` 無表級 CRUD 或逐欄 SELECT／INSERT／UPDATE。未讀業務列或更動遠端。請提供部署 MES 同版 `TBLUSRGroupBasis` 的 Oracle DDL／dictionary（含型別／長度語意、nullable／default、PK／unique／FK、index／trigger）；GroupPriv 的同版 DDL 沿 UR104 已列項。另確認 GroupType／AgentOf／代理人、GroupLeader 加入與跨步驟交易語意。
- [x] 核對 THEIL BU1 `frmGroupBasis_THEIL_BU1`／Def／WaitPrivilege Form、標準 `wsUSR`／`clsUSRGroup`、THEIL `wsUSR`／`clsUSRGroup`；確認四態、GroupLeader level、DataStamp、GROUP BASIS IssueManagement 分支、刪除及成員／等待權限流程。
- [x] 完成 `function:USR:GROUP BASIS` Vue DEV 合成清單、四態搜尋、CRUD／複製、多選核准／刪除、成員雙清單及 THEIL 等待權限面板；一般群組權限明示為 UR104 示意。
- [x] 更新 [UR102 規格與家用端 API／schema handoff](docs/modules/USR/群組基本資料_UR102.md)。成員 `TBLUSRUSERGROUP` 與等待權限 `XX_TBLWAITPRIV` 沿用 repo 已核 source DDL／CREATE-only；`TBLUSRGroupBasis`、`TBLUSRGroupPriv` 同版原生 DDL／metadata 缺件，既有 first-phase GroupBasis 欄位標為推測，不當作 schema。
- [x] 桌機無受保護 Oracle profile，未 live 查 MESTEST；未連 PostgreSQL／實作正式 API／schema／migration／部署；未 build／test／browser。完成靜態檢閱與 `git diff --check`；當時下一項 UR103「除外工時項目基本資料」現已完成。

## 2026-12-02 UR101 使用者基本資料公司端交付
- [ ] 家用端 2026-12-02 PPK／SSH 唯讀 PostgreSQL catalog：UserBasis／UserGroup／Department／Shift／Customer 表均存在於 `"YMES"`，不重建。UserBasis live 有 21 欄及 `userno` PK，密碼欄 `varchar(255)` 為 YMES 雜湊使用需要；四個來源 defaults live 未設，群組表四欄 PK 含 `agentof`。未讀使用者／密碼或其他業務列、未修改遠端。
- [ ] Oracle UserBasis／UserGroup source DDL 已交，不重索；請補部署版 `iMESUserManager.clsUSRSecurity` 可核實 source／版本（無 source 可提供經去識別的函式／SQL 與交易契約），特別 `ChangeDate` 更新、群組代理／`AgentOf` 非空及直屬值、Create／Edit／Delete／ResetPassword 與 session 失效；另確認 USER BASIS Issue Job／Detail、權限與資料範圍、表 defaults 與來源版本。必要時只提供合成案例，不提供帳號、密碼、雜湊、憑證或真實個資。
- [x] 核對 `frmUserSecurity`／Def／Reset Password Forms、`wsUSR` Load/Add/Edit/Delete/Approve/ChangePassword；確認 IssueState 四態、UserLevel／UserType、欄位限制、核准與刪除分支。
- [x] 完成 UR101 Vue DEV 合成資料查詢、CRUD／複製、群組、核准分支與重設密碼互動；密碼輸入短暫驗證後清除，不保存至 fixture。
- [x] 更新 [UR101 規格／API handoff](docs/modules/USR/使用者基本資料_UR101.md) 與 CREATE-only DDL。repo 有 `TBLUSRUSERBASIS` 原生 DDL reference；桌機受保護 Oracle profile 不存在，未 live 查 MESTEST。Core `iMESUserManager.clsUSRSecurity` 基礎 source 未在可讀原始碼樹找到，已具體記錄。
- [x] 未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱與 `git diff --check`。當時下一項為 UR102「群組基本資料」，現已完成。

## 2026-12-02 IW105 查詢警示通知記錄公司端交付
- [ ] 家用端 2026-12-02 PPK／SSH 唯讀核 PostgreSQL 全 schema，`TBLIEWAUTORUNDETAIL`、`TBLIEWAUTORUNLOG`、`TBLIEWALERTRECIPIENTS`、`TBLIEWALERTEVENTBASIS` 小寫去底線均無相符 relation；owner／app SELECT／欄位／索引不適用，repo migrations／reference 無 AutoRun Detail／Log 名稱。未讀業務列、未修改遠端。Log 表 DDL 沿 IW104、收件者及事件表 DDL 沿 IW101 待辦，不重索。
- [ ] 請提供同源同版 Oracle `TBLIEWAUTORUNDETAIL` 原生 `DBMS_METADATA` DDL、owner／實際名稱／版本、逐欄型別／長度語意（`CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`）、precision／scale、nullable／default、時間型別／精度／時區及 LOB，並附 PK／unique／FK、完整 indexes／欄位與 trigger dictionary；沒有項目請附零筆結果。不需業務列、憑證或真實通知內容。
- [ ] 請以去識別合成案例確認 Detail／Log 正確 JOIN 與唯一鍵、IW105 Function／Creator／資料範圍及匯出授權、NoticeLevel／RecipientType ValueList、日期單邊條件／含界規則、Recipient／訊息遮罩與保留；釐清 Worker `:p58` 與 `p8` 參數 mismatch 的來源版本及實際執行語意，以及派送紀錄和送達回執的界線。
- [x] 核對 `frmAlertNoticeLog`／Designer、`wsIEW.LoadAlertNoticeLog`、`clsIEW.LoadAlertNoticeLog` 與 `IEWService` 通知明細寫入；完成 Vue DEV 篩選、收件者／訊息清單及 CSV 匯出。
- [x] repo 未找到 `TBLIEWAutoRunDetail`／`TBLIEWAutoRunLog` 同版 DDL／metadata；桌機受保護 Oracle profile 不存在，未查 Oracle／猜 CREATE-only。記錄舊 Service 忽略 Form Creator、Core JOIN 自我比較、Worker `:p58`／`p8` 參數 mismatch 待核，以及明細不代表送達回執。
- [x] 未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱與 `git diff --check`。詳 [IW105 規格與家用端 handoff](docs/modules/IEW/查詢警示通知記錄_IW105.md)。IEW FunctionKey 已完成，UR101 也已接續交付。

## 2026-12-02 IW104 查詢警示執行記錄公司端交付
- [ ] 家用端 2026-12-02 以 PPK／SSH 唯讀核對 PostgreSQL 全 schema，`TBLIEWAUTORUNLOG`、`TBLIEWAUTORUNSTATE` 與事件名稱 lookup `TBLIEWALERTEVENTBASIS` 小寫去底線均無相符 relation；owner／app SELECT／欄位／索引不適用；repo migrations／reference 無兩張 AutoRun 表名稱。未讀業務列或修改遠端。事件主檔 DDL 沿 IW101 待辦不重索。
- [ ] 請提供同源同版 Oracle `TBLIEWAUTORUNLOG`／`TBLIEWAUTORUNSTATE` 原生 `DBMS_METADATA` DDL、owner／名稱／版本、逐欄型別／長度語意（`CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`）、precision／scale、nullable／default、時間型別／精度／時區與 LOB，及 PK／unique／FK、完整索引欄位和 trigger dictionary；沒有項目請附零筆證據。不需業務列、憑證或真實警示內容。
- [ ] 請用去識別合成案例釐清 InformationID／AlertEventID／LogID 複合定位與唯一鍵、Log／State 關聯及清理／保留、IW104 Function 與資料範圍／匯出權限、暫停／繼續／手動或自動關閉的交易／並發／重送，以及手動秒與自動分鐘的 RunTime 差異和正式單位、ReturnMsg 敏感欄位遮罩及時間邊界。
- [x] 核對 `frmAlertExecutionLog`／Designer、`wsIEW.Load/EditAlertExecutionLog`、`clsIEW.Load/EditAlertExecutionLog`、`IEWService` 建立／更新／自動關閉流程；完成 Vue DEV 查詢、暫停／繼續／手動關閉、CSV 匯出。
- [x] `TBLIEWAutoRunLog`／`TBLIEWAutoRunState` 同版 DDL／metadata 不在 repo；桌機受保護 Oracle profile 不存在，未查 Oracle／猜 CREATE-only。記錄舊服務忽略 Form 傳送的 AlertCreator、狀態檢查只在 Form、Runtime 自動關閉分鐘／手動關閉秒差異。
- [x] 未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱與 `git diff --check`。詳 [IW104 規格與家用端 handoff](docs/modules/IEW/查詢警示執行記錄_IW104.md)。IW105 已接續完成，IEW 分類已完成；下一項依全域 FunctionKey 清冊盤點。

## 2026-12-02 IW103 查詢警示觸發記錄公司端交付
- [ ] 家用端 2026-12-02 以 PPK／SSH 唯讀盤點 PostgreSQL 全 schema：`TBLIEWALERTEVENTLOG` 及 lookup 所需 `TBLIEWALERTEVENTBASIS`、`TBLIEWALERTBASIS` 小寫去底線後均無相符 relation，owner／app SELECT／欄位／索引不適用；repo migrations/reference 未找到 log 表名稱。未讀業務列、未修改遠端；lookup 表 DDL 沿 IW101 缺件，不重複索取。
- [ ] 請提供同源同版 Oracle `TBLIEWALERTEVENTLOG` 原生 `DBMS_METADATA` DDL、owner／實際名稱／版本，逐欄型別、長度語意（`CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`）、precision／scale、nullable／default、時間型別／精度、LOB，及 PK／unique／FK、完整 indexes／欄位與 trigger dictionary；沒有項目請附零筆結果。不需業務列、憑證或真實警示內容。
- [ ] 請以合成案例釐清 IW103 Function／資料範圍及 Creator／管理者政策、AlertTime 時區與含界、穩定唯一鍵／同時間排序、資料保留和欄位遮罩、Field01–05 語意及含 `%`／`_` 條件；AlertType ValueList 沿 IW102 已有補件，另確認 Material 8 的正式篩選規則。
- [x] 核對 `frmAlertEventLog`／Designer、`wsIEW.LoadAlertEventLog`、`clsIEW.ShowAlertEventLog`、`IEWService.EventLog_DoWork`；完成 Vue DEV 唯讀篩選、Field01–05 條件、結果清單及使用者範圍模擬。
- [x] repo 未找到 `TBLIEWALERTEVENTLOG` 同版 DDL／metadata；此桌機的受保護 Oracle profile 不存在，未連 Oracle／猜 CREATE-only。規格記錄舊 Service 漏傳 `AdditionalXml`、AlertType 8 未映射、SQL 字串串接及無分頁。
- [x] 未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱與 `git diff --check`。詳 [IW103 規格與家用端 handoff](docs/modules/IEW/查詢警示觸發記錄_IW103.md)。IW104、IW105 已接續完成，IEW 分類已完成；下一項依全域 FunctionKey 清冊盤點。

## 2026-12-02 IW102 警示資料設定公司端交付
- [ ] 家用 IW101 的 2026-12-02 PPK／SSH 唯讀 catalog 已涵蓋 `TBLIEWALERTBASIS` 與引用表 `TBLIEWALERTEVENTBASIS`，全 schema 小寫去底線均無相符 relation；repo migrations／reference 無兩表名稱。此為同一輪快照，未讀業務列或修改遠端；兩表 DDL／dictionary 沿 IW101 待辦，不重複索取。
- [ ] 請補 IW102 專用 `ALERTTYPE` ValueList／標籤及 `AlertDBType` 設定，確認 `DataStamp` 型別／初值、Edit affected-row／衝突錯誤、`AlertNo` 唯一鍵及被 IW101 引用時刪除政策、IW102 功能／資料範圍授權與歷史資料庫範圍；以去識別合成案例說明，不需真實 SQL、業務列或憑證。
- [x] 核對 `frmAlertBasis`／Designer、`frmAlertBasisDef`、`frmTestScript`、`wsIEW`／`clsIEW` 及 `kcBasis_UPD.EditAlertBasis`；完成 Vue DEV 查詢、CRUD／複製、多選刪除、八種警示類型、Real-time／History 選擇、Script 文字檢核與合成假資料欄位預覽。
- [x] `TBLIEWALERTBASIS` 同版 DDL／metadata 不在 repo；桌機受保護 Oracle profile 不存在，未連 Oracle／猜 CREATE-only。舊 Form 會在 Test 與 Save 執行使用者 SQL；DEV 不執行 SQL 或連資料庫。
- [x] 未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱與 `git diff --check`。詳 [IW102 規格與家用端 handoff](docs/modules/IEW/警示資料設定_IW102.md)。IW103–IW105 已接續完成，IEW 分類已完成；下一項依全域 FunctionKey 清冊盤點。

## 2026-12-02 IW101 警示事件設定公司端交付
- [ ] 2026-12-02 家用端 PPK／SSH 唯讀查 PostgreSQL 全 schema：`TBLIEWALERTEVENTBASIS`、`TBLIEWDEFAULTEVENTBASIS`、`TBLIEWALERTCONDITION`、`TBLIEWALERTRECIPIENTS`、`TBLIEWALERTBASIS` 以小寫去底線比對均未找到 relation，owner／app SELECT／欄位／索引不適用；repo migrations／reference 無五表名稱。未讀業務列或修改遠端。
- [ ] 請提供五表同源同版 Oracle 原生 `DBMS_METADATA` DDL、owner／實際名稱／來源版本、逐欄型別與 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`、precision／scale、nullable／default、時間型別／精度與 LOB；另提供 PK／unique／FK、完整索引／欄位及 trigger dictionary，無項目請附零筆結果。不需提供業務列、憑證或真實通知內容。
- [ ] 請以去識別合成例提供通知方式／層級、收件者類型、狀態與排程 ValueList、父子關聯鍵與條件語意，並釐清 IW101 Function／資料範圍及 Creator／Level 0 契約、主檔與條件／收件者交易、批次刪除結果、模板／lookup 授權、通知與 worker 邊界；如有預設模板僅交去識別配置結構，勿提供任意 SQL、真實地址或敏感資料。
- [x] 核對 `frmAlertEventBasis`／Designer、標準／自訂編輯 Form／Designer、`wsIEW`／`clsIEW` 及 IEW worker 參照；完成選單掛載與 Vue DEV 假資料查詢、條件、排程、通知層級、收件者、CRUD、複製及權限模擬。
- [x] repo 未找到 `TBLIEWALERTEVENTBASIS`、`TBLIEWDEFAULTEVENTBASIS`、`TBLIEWALERTCONDITION`、`TBLIEWALERTRECIPIENTS`、`TBLIEWALERTBASIS` 的同版 DDL／metadata；此桌機的受保護 Oracle profile 不存在，未連 Oracle／猜 CREATE-only。模板 DataSource／SQL 不在 DEV 執行。
- [x] 未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱與 `git diff --check`。詳 [IW101 規格與家用端 handoff](docs/modules/IEW/警示事件設定_IW101.md)。IW102–IW105 已接續完成，IEW 分類已完成；下一項依全域 FunctionKey 清冊盤點。

## 公司端協助完整前端型別檢查（2026-12-02）
- [ ] 家用端本機可用 RAM 不足，RT706 候選 `codex/rt706-route-qa-20261202` commit `1944bb0b1038adf893228f0cb491e126092e9cb4` 及 RT707 候選 `codex/rt707-entry-qa-20261202` commit `24b6815c4bbc31a97f70ef34b69305789659b593` 的完整 App `vue-tsc` 尚未通過；請在資源充足的隔離 checkout 分別確認確切 commit，在 `web` 使用既有 node_modules 或公司端可用 npm 安裝相依套件後執行 `npx --no-install vue-tsc --noEmit`，回報完整輸出、exit code、Node／套件版本與 commit。不要連 Oracle／PostgreSQL 或覆蓋公司開發中的工作；兩候選有交叉影響，僅回報結果，不自行合併。

## 2026-12-02 ATB02 B2B排程歷史紀錄查詢公司端交付
- [ ] 2026-12-02 家用 PPK／SSH 唯讀查 PostgreSQL 全 schema，兩張 B2B TransactionLog／TransactionDataLog 按小寫去底線均未找到 relation；owner／app SELECT／欄位／索引不適用。repo migrations／reference 未找到兩表名稱；未讀業務列或更動遠端。
- [ ] 請提供同源同版 Oracle `TBL_BB2BTRANSACTIONLOG`、`TBL_BB2BTRANSACTIONDATALOG` 的原生 `DBMS_METADATA` DDL、owner／名稱／版本，逐欄型別、長度語意、precision／scale、nullable／default、時間型別／精度、LOB／字元編碼及 PK／unique／FK、完整索引／欄位和 trigger dictionary（沒有請附零筆結果）；不需業務列、憑證或真實 payload。
- [ ] 請提供去識別的 `EXECUTIONRESULT` ValueList 代碼／標籤，確認 TransactionID 唯一性及 DataLog 的對應鍵、RunTime 單位、EndTime NULL 與查詢日期邊界、KeyField1–3 條件語意、Function／客戶資料範圍權限，以及歷程與 Request／Response payload 的敏感性、遮罩、存取稽核和保留政策；必要時只用合成案例。
- [x] 在 Industry Base 核對 inline Form／Designer `frmB2BScheduleHistory.vb`、`wsAUT_Base.LoadB2BTransactionLog`／`ShowB2BTransactionXmlLog` 與 `clsAUT_Industry_Base`；完成 B2B 平台選單及 Vue DEV 假資料篩選、歷程 Grid、彈性 KeyField 與 Description 明細。
- [x] `TBL_BB2BTransactionLog`／`TBL_BB2BTransactionDataLog` 同版 Oracle DDL／metadata、ExecutionResult ValueList 缺可信來源；桌機無可用受保護 Oracle profile，未查 MESTEST／猜 CREATE-only。記錄 EndTime NULL 排除、SQL 字串串接、無分頁及隱藏／未呼叫 XML payload 功能。
- [x] 未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；靜態檢閱與 `git diff --check` 完成。詳 [ATB02 規格與家用端 handoff](docs/modules/AUT/B2B排程歷史紀錄查詢_ATB02.md)。ATB02 公司端交付完成，接著依 FunctionKey 清冊盤點下一個未完成項目。

## 2026-12-02 ATB01 B2B排程設定公司端交付
- [ ] 家用端於 2026-12-02 以 PPK／SSH 和唯讀交易盤點 PostgreSQL 全 schema，兩張 B2B Job／Queue 以小寫去底線比對均未找到 relation；owner、app SELECT、欄位與索引無從核對。repo migration／reference 亦未找到兩表 DDL，仍需下列 Oracle 來源；當次未讀業務列或修改遠端。
- [ ] 請提供同源同版 Oracle `TBL_BB2BSCHEDULEJOB`、`TBL_BB2BSCHEDULEQUEUE` 的原生 `DBMS_METADATA` DDL、owner／實際名稱與來源版本，以及逐欄型別、長度語意（`CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`）、precision／scale、nullable／default、時間型別／精度、PK／unique／FK、索引／欄位與 trigger dictionary；不存在的項目請附零筆結果。不需憑證、密碼或業務列。
- [ ] 請提供去識別的 `RunFrequent`、`RemoteAuthentication` 原生 ValueList 設定及值／標籤；釐清 `(CustomerNo, JobNo)` 唯一性、DataStamp、`B2BADMIN`／功能與資料範圍權限、Queue 狀態及原子防重、刪除與孤兒 queue 處理／保留、worker claim／重試／逾時和遠端憑證使用契約。需要案例時請提供合成資料，不提供真實 endpoint 或密碼。
- [x] 在 Industry Base 原始碼核對 frmB2BScheduleSet／Designer、frmB2BScheduleSetDef／Designer、Industry_Base.wsAUT 與 clsAUT_Industry_Base；完成 fallback B2B平台設定選單及 Vue DEV 客戶別排程 CRUD、排程／協定欄位、10 個參數、遮罩密碼與 Queue 模擬。
- [x] `TBL_BB2BSCHEDULEJOB`／`TBL_BB2BSCHEDULEQUEUE` 同版 Oracle DDL／metadata 不在 repo；桌機沒有可用受保護 Oracle profile，未查 MESTEST／猜 CREATE-only。未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；靜態檢閱與 `git diff --check` 完成。
- [x] 記錄 Core Delete 重複加入主檔 DELETE、刪除不清 Queue、RemotePassword 僅 Base64 編碼與 client 端 B2BADMIN 限制等風險；詳 [ATB01 規格與家用端 handoff](docs/modules/AUT/B2B排程設定_ATB01.md)。ATB01／ATB02 公司端交付完成。

## 2026-12-02 AT102 排程歷史紀錄查詢公司端交付
- [ ] 家用端先前於 2026-12-02 以 PPK／SSH 唯讀查詢 PostgreSQL 全 schema 的 `pg_class`，以去底線後的 `tblmesautorun%` 比對結果為 0 筆；當次未找到 `TBLMESAUTORUNLOG` 或去底線後相同的 relation，owner、app 權限、欄位及索引無從核對。此為當時快照，正式開發前需重查；未讀取業務資料、未修改遠端。
- [ ] 請提供同源同版 Oracle `TBLMESAUTORUNLOG` 的原生 `DBMS_METADATA` DDL、owner／實際名稱及來源版本，並補逐欄型別、長度語意（`CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`）、precision／scale、nullable／default、時間型別／時區／精度，以及 PK／unique／FK、完整索引與欄位、trigger 的 dictionary 結果（沒有也請明確提供零筆證據）；不需提供憑證或業務資料。
- [ ] 請確認 `Status` 代碼、`RunTime` 單位及負值、`EndTime` 為 NULL 的語意；提供查詢／明細／刪除可靠唯一鍵，確認既有 `(JobNo, Status, StartTime)` 是否可能重複；並釐清功能與資料範圍權限、保留與刪除政策、影響筆數、交易／稽核與並發規則，可用去識別的合成案例佐證。
- [x] 核對 frmHistory／Designer、唯讀 frmHistoryDef／Designer、wsAUT Load／DelMesAutoRunLog 與 clsAUT Core；完成 `/YMES/AUT/History` Vue DEV 假資料查詢、選列、多選刪除模擬及唯讀明細。規格記錄起訖包含條件、EndTime NULL 排除、RunTime 欄位顯示不一致及舊 Delete 定位條件。
- [x] `TBLMESAutoRunLog` 同版 Oracle DDL／metadata 不在 repo；桌機沒有受保護 Oracle profile，未查 MESTEST／猜 CREATE-only。未連 PostgreSQL、未實作正式 API/schema、未部署、未 build／test／browser；靜態檢閱與 `git diff --check` 完成。
- [x] AT102 公司端交付完成；下一項 ATB01「B2B排程設定」。

## 公司端來源補證：QC218 產品原因對應（2026-12-02）

- [ ] 家用端已以 PPK／SSH 唯讀確認 `TBLQCITEMPRDREASONMAP` 全 schema 無同名／去底線別名，另一張全域 `TBLQCITEMREASONMAP` 與三張 lookup 均存在且 app 有 SELECT；未讀業務列或修改遠端。產品對應表與全域表的 Oracle source DDL／PG CREATE-only 已交，請勿重交現有 DDL。
- [ ] 請唯讀補齊兩張 mapping 表同源同版 `ALL_TAB_COLUMNS`（特別是 `CHAR_USED`、`CHAR_LENGTH`、`DATA_LENGTH`）、資料庫 charset／collation、PK／unique／FK／index／trigger 原始 dictionary 及明確零筆結果。歷史交接稱只含 PK index、無 FK／其他 index，仍需原始結果證明；不提供業務列或憑證。

## 公司端來源補證：PD102／PD108／WP113 共用表（2026-12-02）

- [ ] `TBLPRDEQUIPMENTSPEC` 已有 MESTEST 字典重建 logical DDL（`database/reference/mestest_prd_equipment_spec_source_ddl.sql`，10 欄、BYTE、四欄 PK）及 CREATE-only，不重交既有 DDL。請補可追溯同版原始 `ALL_TAB_COLUMNS`（含 CHAR_USED／CHAR_LENGTH／DATA_LENGTH、nullable/default／precision）、constraints／indexes／index columns／trigger（包含明確零筆）與來源資料庫字元集；repo 還未定位完整原始 dictionary 結果。
- [ ] `TBLPRDLABELMAP` 已有 MESTEST 字典重建 logical DDL（`database/reference/mestest_prd_product_label_map_source_ddl.sql`，BYTE 與五欄 PK）及 CREATE-only，不重交既有 DDL。請補同版原始欄位／長度語意／default、constraints／indexes／trigger 原始 dictionary 與來源字元集；沿 WP624 共用，不再重複索取相同表。
- [ ] `XX_TBLLOTMARITX_THEIL_BU1` 已有 MESTEST 原生 DDL（`database/reference/mestest_wip_wp201_unresolved_source_ddl.sql`；LOTNO／OPNO／MATRIX_CODE，三欄 PK，MATRIX_CODE `VARCHAR2(3000 CHAR)`），不重交既有 DDL。請補同版欄位／鍵、index／trigger／FK 原始 dictionary、來源 charset／collation 與 Matrix Code 合成長度／字元集／唯一性預期；WP113／WP207 共用一次。家用端先在隔離 PG 評估超長複合 key 的 btree 限制，不能只依 source CREATE 宣稱長度相容。

以上三表在家用端 2026-12-02 的正式 PostgreSQL catalog 唯讀快照中均無同名或去底線別名；未讀業務列、不建表，建立前仍需重核 live catalog。上述均只需 metadata 或去識別合成案例，不提供憑證或業務列。


## 2026-12-02 AT101 排程設定公司端交付

- [ ] 家用端 PPK／SSH READ ONLY catalog：`TBLMESAUTORUNJOB`、AT101 Core 指稱的 `TBLMESAUTORUNQUEUE` 與前次待辦候選 `TBLMESAUTORUNJOBQUEUE` 在正式 PostgreSQL 全 schema 均無同名／去底線別名，`tblmesautorun*` 亦未見其他 relation；不存在表的 owner／ACL／索引不適用。`YMES.tblsysfunction`／`tblsysmodule` 存在、app 有 SELECT，但未讀實際 ActiveModule／Job 設定。未讀業務列或修改遠端。
- [ ] Job／Queue 同版 Oracle 原始 DDL、逐欄型別／長度語意／nullable／default、PK／unique／FK／index／trigger dictionary 與 charset 沿本檔 RT609–RT611 共用缺件交付一次；AT101 Core 指 `TBLMESAUTORUNQUEUE`，請確認 Oracle 真實 owner／物件名及是否與 `TBLMESAUTORUNJOBQUEUE` 為別名／不同版本，不猜建表。
- [ ] 請補可公開的 ActiveModule→允許 JobName／參數型別及範圍、`funChkPrivilegeForAutoRunSC` 功能與資料授權、Job／Queue 狀態轉移／防重複、worker identity／原子 claim／重試／超時恢復／失敗記錄及審計契約；使用去識別來源或合成案例，不提供憑證、真實排程參數或業務列。
- [x] 核對 AT101 的 frmScheduleSet／Designer、frmScheduleSetDef／Designer、wsAUT AutoRun Job／Queue methods、clsAUT CRUD／Queue Core；JobName 由 ActiveModule 對應 AutoRunLib DLL 反射取得。
- [x] 完成 /YMES/AUT/ScheduleSet fallback 選單與 Vue DEV 搜尋、Add／Edit／Copy／多選 Delete、啟停、頻率欄位、10 個參數及記憶體 Queue 狀態模擬。手動排程不呼叫 worker／API／DB，也不執行 library method；合成 job 與參數說明明確標 DEV。詳 [AT101 規格與家用端 handoff](docs/modules/AUT/排程設定_AT101.md)。
- [x] TBLMESAUTORUNJOB／TBLMESAUTORUNQUEUE 同版 Oracle DDL／metadata 缺件；桌機受保護 Oracle profile 不存在，未查 MESTEST／猜 CREATE。未連 PostgreSQL、未做正式 API/schema／部署、未 build／test／browser；已做靜態檢閱及 git diff --check。
- [x] AT101 公司端交付完成；下一項依 FunctionKey 清冊為 AT102「排程歷史紀錄查詢」。

## 2026-12-02 RT903 產品作業站資源檢視公司端交付

- [ ] 家用端已唯讀確認 RT706 共用七個報表設定／稽核表正式 PG 全 schema 均缺；其同版 DDL／metadata 沿 RT706／RT102 共用待辦，不重複索取。
- [ ] 請提供可交付的去識別 `PRODUCT OPRESOURCE QUERY` ReportBasis／ScriptCondition／ReportPrinciple／VisibleField／TableCondition、ReportMode／DataSource／Chart、原始 ReportScript 與 Function／資料 ACL；說明實際來源表、join／欄位、排序、lookup、可見範圍及合成邊界。若無法取得則標明缺口；勿提供業務列或憑證。
- [x] 核對 RT903 是選單清冊未掛 MenuItem 的 `PRODUCT OPRESOURCE QUERY` FunctionNo，`RT_Script.dll` 啟動共用 `frmRPT_Script`；確認固定 ReportId、ReportType 2、條件驗證、Query DataSet／Chart／QueryLog 共用行為，以及 `wsRPT`、`wsReportEngine`、`clsRPTBasis`、`clsReportServer` 路徑。
- [x] 完成 RT708 DEV 索引的固定 RT903 快捷；共用 Script Report 頁由 URL 固定帶 `PRODUCT OPRESOURCE QUERY`，載入明確標示的合成條件及結果，支援查詢篩選與 CSV。未把未知設定或合成欄位當作實際 RT903 契約。詳 [RT903 規格與家用端 handoff](docs/modules/RPT/產品作業站資源檢視_RT903.md)。
- [x] repo 沒有 RT903 ReportBasis／ScriptCondition／原始 ReportScript／資料來源設定列，故實際查詢條件、欄位、直接表及 DDL 均無法確認；桌機受保護 Oracle profile 不存在，未查 MESTEST／猜 DDL。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱與 `git diff --check`。
- [x] RT903 公司端交付完成；RT904–RT906 已有規格與 DEV，下一項 AT101「排程設定」已找到原始 Form／Designer，接續核對 Service／Core。

## 2026-12-02 RT902 工單作業站資源檢視公司端交付

- [ ] 家用端已唯讀確認 RT706 共用七個報表設定／稽核表正式 PG 全 schema 均缺；其同版 DDL／metadata 沿 RT706／RT102 共用待辦，不重複索取。
- [ ] 請提供可交付的去識別 `MO OPRESOURCE QUERY` ReportBasis／ScriptCondition／ReportPrinciple／VisibleField／TableCondition、ReportMode／DataSource／Chart、原始 ReportScript 與 Function／資料 ACL；說明實際來源表、join／欄位、排序、lookup、可見範圍及合成邊界。若無法取得則標明缺口；勿提供業務列或憑證。
- [x] 核對 RT902 是選單清冊未掛 MenuItem 的 `MO OPRESOURCE QUERY` FunctionNo，`RT_Script.dll` 啟動共用 `frmRPT_Script`；確認 `ReportId=FunctionNo`、ReportType 2、條件驗證、Query DataSet／Chart／QueryLog 共用行為，以及 `wsRPT`、`wsReportEngine`、`clsRPTBasis`、`clsReportServer` 路徑。
- [x] 完成 RT708 DEV 索引的固定 RT902 快捷；共用 Script Report 頁由 URL 固定帶 `MO OPRESOURCE QUERY`，載入清楚標示的合成條件及結果，支援查詢篩選與 CSV。未把未知設定或合成欄位當作實際 RT902 契約。詳 [RT902 規格與家用端 handoff](docs/modules/RPT/工單作業站資源檢視_RT902.md)。
- [x] repo 沒有 RT902 ReportBasis／ScriptCondition／原始 ReportScript／資料來源設定列，故實際查詢條件、欄位、直接表及 DDL 均無法確認；桌機受保護 Oracle profile 不存在，未查 MESTEST／猜 DDL。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱及 `git diff --check`。
- [x] RT902 已完成公司端交付；下一項依 FunctionKey 清冊為 RT903「產品作業站資源檢視」，同樣是共用 Script Report 固定 ReportID。

## 公司端來源補充：WP102 NVARCHAR2（2026-12-02）

- [ ] `TBLWIPLOTPROPERTY_TEMP` 的 DDL、四欄與 PK 已交付，勿重交 DDL；無額外索引／FK／trigger 為歷史交接說法，repo 尚未定位 WP102 專屬原始 dictionary 結果。請唯讀提供原始 constraints／indexes／index columns／triggers metadata（含明確零筆結果），以及同源同版 Oracle 版本、`NLS_NCHAR_CHARACTERSET`、四欄 `DATA_TYPE`／`CHAR_LENGTH`／`CHAR_USED`／`DATA_LENGTH` 與來源鍵值 collation／比較設定，核對 2026-11-19 抽取與現存版本的關係。
- [ ] 以去識別合成字元釐清 NVARCHAR2 欄位長度上限包含 BMP 與 supplementary（surrogate pair）的 assignment 邊界、空字串／NULL、PK 比較與大小寫；純 SELECT CAST 只能作參考，若需要欄位寫入行為應使用獨立獲准 QA，勿讀寫正式業務列。家用端候選以官方文件推導並在隔離 PG 測試，尚未正式套用。
## 2026-12-02 RT708 報表索引公司端交付

- [ ] 家用 PPK／SSH 唯讀確認三張 `TBLRPTREPORTMAP`／`_TARGET`／`_METHOD` 在正式 PostgreSQL 全 schema 無同名或去底線別名；公司請提供同版 MESTEST 原始 DDL、欄位型別／長度語意／nullable／default、PK／unique／FK／index／trigger dictionary 及來源版本。請提供去識別 Target／Method／Map 分類、排序、孤兒 FunctionNo、翻譯與功能權限合成案例；不提供憑證或業務列。
- [ ] `"YMES".tblsysfunction`／`tblsysmenuitem`／`tblusruserbasis` 存在且 app 有表 SELECT，`tblusrusergroup` 存在但 app 無表 SELECT；這些不是 RT708 專屬缺表，不重交 DDL。請補原生 `LoadUserPriv` 與 FunctionNo／資料可見範圍規則，家用再判定實際授權。
- [x] 核對 `frmReportMap`／Designer、`wsRPT.LoadReportMap*` 與 `clsRPTBasis.LoadReportMap*`；確認 Target／Method／Map 三份清單、`AnalysisOrder` 矩陣、主方法合併列與 `LoadUserPriv` FunctionNo 啟動路徑。
- [x] 完成 `/YMES/RPT/ReportMap` DEV 合成矩陣、搜尋及已登錄 YMES 頁面路由互動；資料明示為合成分類、不代替實際 Oracle 索引或 ACL。新增 fallback 報表引擎節點。詳 [RT708 規格與家用端 handoff](docs/modules/RPT/報表索引_RT708.md)。
- [x] `TBLRPTREPORTMAP`、`TBLRPTREPORTMAP_TARGET`、`TBLRPTREPORTMAP_METHOD` 同版 Oracle DDL／metadata 與實際分類列未在可信 refs 找到；桌機受保護 Oracle profile 不存在，未查 MESTEST／猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱及 `git diff --check`。
- [x] RT708 已完成；RT902 已接續交付，下一項依 FunctionKey 清冊為 RT903「產品作業站資源檢視」。

## 公司端來源補充：WP112（2026-12-02）

- [x] 已交付 MESTEST `XX_TBLOEMO_OS_BU1` 原始 DDL／metadata；家用端已正式套用 0148 建立對應空表並完成事後檢查，`ymes_app` 尚未取得此表權限，WP112 正式 API／SAP provider 仍未完成。
- [ ] 唯讀提供 `MESTEST.TBLSYSSERIALCREATEMAX` 各 `VARCHAR2` 欄位 `ALL_TAB_COLUMNS.CHAR_USED`、`CHAR_LENGTH`、`DATA_LENGTH`，確定 BYTE／CHAR 語意；不提供業務列。現有 DDL `VARCHAR2(50)` 與 metadata 未明確該語意，不應猜測建表。
- [ ] 依可取得的原生程式或授權 metadata 核對 `THSAP.ZPPT0025A/B/C1@SAP_DBLINK` 實際目標結構、介接與錯誤／交易語意；若無權限請列缺口，不讀取或提供業務列。MESTEST 本地 ZPPT DDL 不能代替外部契約。

## 2026-12-02 RT707 訂閱管理公司端交付

- [ ] 家用端已以 PPK／SSH 唯讀確認三張訂閱表及共用 ReportBasis／ScriptCondition 在正式 PostgreSQL 各 schema 無同名或去底線別名；未讀業務資料或修改遠端。三張訂閱表 Oracle DDL／完整 dictionary 沿下方 RT102 共用待辦交付一次；共用報表兩表沿 RT102／RT706，不重複索取。
- [ ] 請補 owner／跨使用者 ReportID 管理授權、訂閱 ID 產生、條件／期間更新交易、時區與六種頻率／月末／閏年、NextRunTime／LastRunTime、排程重送及 Email／輸出契約；以去識別程式或合成案例交接，不提供業務列或憑證。
- [x] 核對 `frmSubscriptionManagement`／Designer、`frmSubscriptionReport`／Designer、RT102／RT706 入口、`wsRPT` Add／Upd／Del／Load／RunTime Service 及 `clsRPTBasis` 三表資料路徑。
- [x] 完成 `/YMES/RPT/SubscriptionManagement` DEV 個人清單、RT102 ReportID 篩選、多筆刪除、編輯表單、六種排程、條件／相對日期期間；RT706 傳入報表及條件開新增表單。更新 [RT707 規格與家用端 handoff](docs/modules/RPT/訂閱管理_SUBSCRIPTION_MANAGEMENT_RT707.md)、索引、清冊、交接文件及兩端 TODO。
- [x] `TBLRPTSUBSCRIPTION`、`TBLRPTSUBSCRIPTIONCOND`、`TBLRPTSUBSCRIPTIONPERIOD` 的可信 Oracle DDL／metadata 不在 refs；本機歷史受保護 attachment 不存在，未連 MESTEST／猜 DDL。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱及 `git diff --check`。
- [x] RT708「報表索引」與 RT902「工單作業站資源檢視」已接續完成；目前下一項依 FunctionKey 清冊為 RT903「產品作業站資源檢視」。

## 2026-12-02 RT706 描述語言報表查詢（SCRIPT REPORT）公司端交付

- [ ] 家用端已唯讀確認七表 `TBLRPTREPORTBASIS`、`TBLRPTSCRIPTCONDITION`、`TBLRPTREPORTPRINCIPLE`、`TBLRPTVISIBLEFIELD`、`TBLRPTTABLECONDITION`、`TBLRPTMESCHARTSETTING`、`TBLRPTREPORTQUERYLOG` 在正式 PostgreSQL 所有 schema 均缺，owner／app SELECT／索引不適用，未讀業務列或修改正式庫。請從同版 MESTEST 唯讀提供各表原始 DDL、欄位型別／長度語意／nullable／default、PK／unique／FK／index／trigger 與來源 metadata；不提供業務列或憑證。
- [ ] 補可核准且去識別的 ReportId、ReportType／Level／DBType、欄位與條件／運算子、VisibleField、DataSource／Chart 設定、Function／row-level ACL、ReportMode／雙資料庫同步及 lookup／查詢稽核契約與合成邊界預期；不可將 DEV 合成設定當正式資料。
- [x] 核對 inline `frmRPT_Script`／Designer、`wsReportEngine.Query_ReturnDataSet`／`LoadScriptConditionData`、`clsReportServer.Query_Script` 與 `clsRPTBasis` 動態 ScriptCondition／ChartSetting。
- [x] 完成 `/YMES/RPT/ScriptReport` DEV 合成報表選擇、動態條件／必要欄位、型別驗證、lookup 單／多選、結果 Grid、圖表分頁、非 SQL 查詢資訊與 UTF-8 CSV 匯出。新增 [RT706 規格與家用端 handoff](docs/modules/RPT/描述語言報表查詢_SCRIPT_REPORT_RT706.md)，更新規格索引、清冊及兩端 TODO。
- [x] ReportBasis、ScriptCondition、ReportPrinciple、VisibleField、TableCondition、MESChartSetting、ReportQueryLog source DDL／metadata 未在 refs 找到；目前 Windows profile 的歷史受保護 Oracle attachment 不存在，未連 MESTEST／猜 DDL。家用端固定已審報表與 DataSource allowlist、參數化條件、唯讀查詢、row scope／上限，查詢稽核另走受控寫入；RT707 訂閱保持獨立。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱。
- [x] RT705「十大不良原因查詢」、RT707「訂閱管理」、RT708「報表索引」與 RT902「工單作業站資源檢視」均已完成；接續 RT903「產品作業站資源檢視」。

## 2026-12-02 RT705 十大不良原因查詢公司端交付
- [ ] 家用已確認四張直接業務表存在且 app 可 SELECT，來源 DDL 已交；報表設定表沿 RT101／RT102 共用待辦。請補 `ON_REASONTOPTEN` 的去識別化報表設定與 Function／資料 ACL、ReportMode 同步、同原因／同量排序、零分母、NULL 與 Top 9＋Others 邊界的合成預期；不需業務資料或憑證。
- [x] 核對 inline `frmRPT_On_ReasonTopTen`／Designer、RO／Item、MO、Product／Version、Customer、BaseLot、Lot、OP lookup、`wsReportEngine.Query` 報表設定 dispatch，以及 `clsOnlineFunction.funRPTReasonTopTen`。
- [x] 完成 `/YMES/RPT/OnlineReasonTopTen` Vue DEV：精確條件、Start／EndTime 日期模式與起訖 checkbox、合成 lookup、Scrap／Defect 分類、各自 Top 9＋可選 Others、原因表格與 Pareto／直條／圓餅／數量＋比率圖。新增 [RT705 規格與家用端 handoff](docs/modules/RPT/十大不良原因查詢_ONLINE_REASON_TOP_TEN_RT705.md)，更新索引、清冊及兩端待辦。
- [x] LotBasis／LotLog_Report／Cont_Error／QCReasonBasis source DDL 與 CREATE-only 沿 WP101／WP201／WP603／QC218 refs，無直接業務表 DDL 缺件。RPT 設定表 DDL／實際 `ON_REASONTOPTEN` 設定列缺 repo evidence；桌機無受保護 Oracle profile，未 live 查 MESTEST／猜設定。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱。
- [x] 下一項 RT706「描述語言報表查詢（SCRIPT REPORT）」已完成；RT707「訂閱管理」接續。

## 2026-12-02 RT704 產品作業站總批數查詢公司端交付
- [ ] 家用已唯讀確認七張直接表存在、LotRecord 缺表且 Employee 無 app SELECT；LotRecord 原生 DDL／metadata 沿 RT406 共用待辦，不重索其他已交來源。請補 `ON_PRDOPLOT` 去識別化 Report Basis／VisibleField／TableCondition、OP 欄與排序、Function／資料 ACL、ReportMode 同步與跨產品版本計數、明細範圍及重複／NULL 的合成預期。
- [x] 核對 inline `frmRPT_On_PRDOPLot`／批況／批歷程 Form，`wsReportEngine.Query` Report Basis／Principle／TableCondition／VisibleField 流程、`funRPTPRDOPLot`、`funRPTOPLotState`、`funRPTLotLog` 與各 lookup Service。
- [x] 完成 `/YMES/RPT/OnlineProductOperationLot` Vue DEV：PS 必填、OP／RO＋Item／MO／Product＋Version／Customer／BaseLot／Lot／WIP Date 篩選、產品×作業站總批數矩陣、選 OP 批況 modal、LotLog 與 Cont_Employee 合成事件；新增 [RT704 規格與家用端 handoff](docs/modules/RPT/產品作業站總批數查詢_RT704.md)，更新索引、清冊及兩端待辦。
- [x] LotBasis／LotState、LotLog、LotLog_Report、Cont_Employee、Product／OP 來源沿用 WP101／QC409／WP201／WP207／PRD／Operation refs。Core 所用 `TBLWIPCONT_LOTRECORD` DDL／metadata／CREATE-only 未在 refs 找到；桌機無受保護 Oracle profile，未 live 查 MESTEST／猜 CREATE。`ON_PRDOPLOT` Report Basis／VisibleField／ACL 實際設定仍缺；未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [x] RT705「十大不良原因查詢（ONLINE REASON TOP TEN）」與 RT706「SCRIPT REPORT」均已接續完成；下一項 RT707「SUBSCRIPTION MANAGEMENT」。

## 2026-12-02 RT703 產品良率查詢（ONLINE YIELD）公司端交付
- [ ] 家用已唯讀確認五張直接表存在且 app 有 SELECT；RPT 四表缺件沿 RT101／RT102，不重交既有 DDL。請補 `ON_YIELD` 去識別化報表設定、VisibleField 與 Function／資料 ACL、ReportMode 同步，以及 NULL、跨版本、重複、零分母與兩種 YieldContainDefect 的合成預期。
- [x] 核對 inline `frmRPT_On_Yield`／Designer、`wsReportEngine.Query`、`clsOnlineFunction.ExecuteFunction`／`funRPTYield`、`YieldContainDefect` Core／Form 參數載入、兩張結果表與 Detail 線圖。
- [x] 完成 `/YMES/RPT/OnlineYield` Vue DEV 條件、Good／Scrap／Defect 彙總、Product×OP Yield 矩陣、合成參數 0／1 切換及選格後的 EndTime 每日趨勢圖；新增 [RT703 規格與家用端 handoff](docs/modules/RPT/產品良率查詢_ONLINE_YIELD_RT703.md)，更新索引、清冊、交接與兩端待辦。
- [x] 查詢表沿用 WP101／QC409／PRD Product／Operation／System DDL refs；`ON_YIELD` Report Basis／VisibleField／Function 設定列缺 repo evidence，桌機無受保護 Oracle profile，未 live 查 MESTEST。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱。
- [ ] 下一項 RT704「產品作業站總批數查詢（ONLINE PRD OP LOT）」。

## 2026-12-02 RT702 產品生產週期查詢公司端交付
- [ ] 家用確認四張直接來源表均存在且 app 有 SELECT，source DDL 已交，不需重建或重交；RPT 設定表缺件沿 RT101／RT102。請補 `ON_CYCLETIME` 去識別化 Report Basis／TableCondition／VisibleField、OP 欄位順序、Function／資料範圍 ACL、ReportMode 同步與日期時區、NULL／跨版本／重複事件的累計週期合成預期。
- [x] 核對 inline `frmRPT_On_CycleTime`／Designer、`wsReportEngine.Query`、`clsOnlineFunction.ExecuteFunction`／`funRPTCycleTime` 與 `clsRPTBasis` 動態 VisibleField／Report Principle；還原 PS／OP／RO-Item／MO／Product／Customer／BaseLot／Lot 及 Start／EndTime 條件。
- [x] 完成 `/YMES/RPT/OnlineCycleTime` Vue DEV 合成 lookup、必填 PS、日期條件互動及產品×OP 累計週期矩陣；Status=1，Σ(EndTime−StartTime) 轉小時顯示二位小數，不以平均值替代。新增 [RT702 規格與家用端 handoff](docs/modules/RPT/產品生產週期查詢_RT702.md)，更新索引、清冊、交接及兩端待辦。
- [x] 直接查詢表沿用 WP101／QC409／PRD Product／Operation DDL refs，無新增直接表 DDL 缺件；`ON_CYCLETIME` Report Basis／VisibleField 設定列缺 repo evidence，桌機無受保護 Oracle profile，未 live 查 MESTEST。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱。
- [x] RT703「產品良率查詢（ONLINE YIELD）」已接續完成；與 RT402 `PRODUCT YIELD` 為不同 Function。下一項 RT704「ONLINE PRD OP LOT」。

## 2026-12-02 RT701 產品產能查詢公司端交付
- [ ] 家用端已確認四張業務來源表存在且 app 有 SELECT，現有 Oracle DDL 不需重交；缺的四張 RPT 設定表依 RT101／RT102 共用待辦。請提供 `ON_PRODUCTION` 的去識別化 Report Basis／Principle／VisibleField 設定與 OP 欄位排序、Function／資料範圍 ACL 和 ReportMode 同步契約；另確認 GoodQty／FailQty NULL、產品版本 join、日期及重複事件語意並附合成預期結果。
- [x] 核對 inline `frmRPT_On_Production`／Designer、`wsReportEngine.Query`、`clsOnlineFunction.ExecuteFunction`／`funRPTProduction` 及 `clsRPTBasis` 報表權限／欄位設定呼叫；還原 PS、OP、RO／Item、MO、Product、Customer、BaseLot、Lot、Start／EndTime 條件與日期含界。
- [x] 完成 `/YMES/RPT/OnlineProduction` Vue DEV 合成 lookup、必填 PS、查詢條件與產能矩陣；按來源以 Status=1、GoodQty＋FailQty、產品／作業站彙總。新增 [RT701 規格與家用端 handoff](docs/modules/RPT/產品產能查詢_RT701.md)，更新索引、清冊及兩端待辦。
- [x] 業務表沿用 WP101／WP201／PRD Product／Operation DDL refs，無新增直接表 DDL 缺件。`ON_PRODUCTION` Report Basis／Report Principle／VisibleField 實際設定列未在 repo；桌機無受保護 Oracle profile，未 live 查 MESTEST。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已靜態檢閱。
- [x] RT702「產品生產週期查詢」與 RT703「ONLINE YIELD」已接續完成；下一項 RT704「ONLINE PRD OP LOT」。

## 2026-12-02 RT409 品管產量週報查詢公司端交付
- [ ] 家用端已確認九張來源表均存在且 source DDL 已交，不需重交或建表。請補 RT409 ReportMode 同步及 Function／客戶產品資料範圍 ACL、週界／時區與月末週歸屬、同 LogGroupSerial 多 Checkout 的去重與同時間排序、SampleQty／ERF／Error 一對多及 NULL 的確切彙總語意；附去識別化合成案例與每週、客戶產品、Pareto 預期結果，不需業務資料或憑證。
- [x] 核對 inline `frmQCWeeklyOutput`／Designer、`wsRPT.LoadQCWeeklyOutput`、`clsReport.LoadQCWeeklyOutput`：月份範圍（最多三個月）、IPQC OPClass=1、週四 07:20 切週、CheckOut EventTime 去重、SampleQty、ERF RejLot、ErrorQty、Customer／ProductType 彙總及 Pareto。
- [x] 完成 `/YMES/RPT/QcWeeklyOutput` Vue DEV：起訖月份、作業站多選、月份差驗證、每週指標矩陣、客戶產品彙總、不良原因累積百分比及三區塊 CSV 匯出；新增 [RT409 規格與家用端 handoff](docs/modules/RPT/品管產量週報查詢_RT409.md)，更新索引及交接。
- [x] 直接表均沿用可信 repo refs（WP101／WP201／WP207／WP603／QC409／QC218／PRD Product／Operation），無新增 DDL 缺件。桌機無受保護 Oracle profile，未 live 查 MESTEST；未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [x] RT701「產品產能查詢」、RT702「產品生產週期查詢」及 RT703「ONLINE YIELD」均已接續完成；下一項 RT704「ONLINE PRD OP LOT」。

## 2026-12-02 RT408 品管產量日報查詢公司端交付
- [ ] 家用唯讀確認 YMES 缺 `TBLOPBUSINESSRULEBASIS`；OP102 Oracle source DDL／PostgreSQL CREATE-only 已有，無需重交。請補來源 Oracle 欄位 `CHAR_USED`／BYTE 或 CHAR 語意、defaults、constraint／index 和 trigger dictionary metadata，核對 CREATE-only；不需業務列或憑證。
- [ ] 請釐清 ReportMode 同步與可見範圍、RT408 Function／資料 ACL，Hold 模式 ERFSource=0 同一報工多 ERF 的列數／總量、Total 的人員與 ERF 非 distinct 是否應相容、同 LogGroupSerial 多 ErrorNo 及 NULL／重複的實際語意；附去識別化合成案例與各模式、明細、Pareto 預期。
- [x] 核對 `frmQCDailyOutput`／`frmQCDailyOutput_Pareto` inline Form／Designer、`wsRPT.LoadQCDailyOutput`、`clsReport.LoadQCDailyOutput`；確認 OPClass=1、ShowType 0／1／2、CheckOut 嚴格端點、Status／GoodUnitNo、員工 BRProdType、SampleQty、ERF／Error、Result 與 ErrorDetail relation。
- [x] 完成 `/YMES/RPT/QcDailyOutput` Vue DEV OP 多選、日期檢核、全部／WIP ERF 異常批／只顯示總計、分站總計／ErrorDetail 展開與 Pareto；新增 [RT408 規格與家用端 handoff](docs/modules/RPT/品管產量日報查詢_RT408.md)，更新索引及交接。
- [x] 直接查詢表皆已有可信 repo source DDL／CREATE refs（WP201／WP207／WP603／QC409／OP102／Operation）；無新增表 DDL 缺件。桌機無受保護 Oracle profile，未 live 查 MESTEST；未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；已完成靜態檢閱。
- [x] RT409「品管產量週報查詢」已完成；依清冊跳過已完成項目接續。

## 2026-12-02 RT407 分併批歷程圖公司端交付
- [ ] 家用已唯讀確認 YMES 缺 `TBLWIPSMSTATELOG`、`TBLWIPSPLITCONTENT`、`TBLWIPSPLITCONTENT_COMPONENT`、`TBLWIPMERGECONTENT`、`TBLWIPMERGECONTENT_COMPONENT`。Split 兩表沿 WP208、Merge 主表沿 RT417 共用待辦，勿重交；請補 Merge Component 同版 Oracle 原生 DDL、逐欄 nullable/default／BYTE 或 CHAR、PK／unique／FK、索引及 trigger metadata。SMStateLog 已有 18 欄 dictionary、文字欄 `CHAR_USED=B` 與 CREATE-only，只補原始 DDL、default、trigger 及完整鍵索引核證，不重索已確認的 BYTE 語意。
- [ ] 請核對 RT407 ReportMode 與明細一般連線資料同步／廠區範圍、功能及資料 ACL、事件識別及 Merge 分支、重複與 NULL 處理，提供去識別化合成案例及預期圖和明細；不需真實業務資料或憑證。
- [x] 核對 `frmSplitMerge_Draw` Form／inline Designer、`wsRPT.LoadSplitMerge_DrawByLotNo`／`LoadSplitMerge_DrawByMONo`／`LoadSMComponentAndBin_BySerial`、`clsReport` 查詢／遞迴／明細 Core；記錄 MO 根批向下與 Lot 關聯及後續展開、SMType、報表連線與一般明細連線差異。
- [x] 完成 `/YMES/RPT/SplitMergeDraw` Vue DEV 工單／批號查詢、查詢驗證、分併事件分組圖、可選節點／結果列與 Component／Bin 明細；新增 [RT407 規格與家用端 handoff](docs/modules/RPT/分併批歷程圖_RT407.md)，更新索引及雙端交接。
- [x] 沿用 `TBLWIPSMSTATE` WP601 DDL、`TBLWIPSPLITCONTENT_BIN` WP209、`TBLWIPMERGECONTENT_BIN` WP213、`TBLSYSBIN` PRD refs；`TBLWIPSMSTATELOG` 僅有 WP916 初步 metadata／CREATE-only，`TBLWIPSPLITCONTENT`、`TBLWIPSPLITCONTENT_COMPONENT`、`TBLWIPMERGECONTENT`、`TBLWIPMERGECONTENT_COMPONENT` 缺可信 DDL／完整 metadata。桌機無受保護 Oracle profile，未 live 查、未猜 CREATE。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未 build／test／browser；已完成靜態檢閱。家用端依 RT407 handoff 先核 live catalog，再處理唯讀 API。
- [x] RT408「品管產量日報查詢」已接續完成；下一項 RT409「品管產量週報查詢」。

## 2026-12-02 RT406 生產批跨廠區歷程明細查詢公司端交付
- [ ] 家用已唯讀確認正式 PG 缺 `TBLWIPCONT_LOTRECORD`，請先核 `LoadCont_Data` LotRecord 的實際 relation／連線；若來源確為該表，提供同版 Oracle DDL、逐欄型別／nullable／default／BYTE/CHAR、PK／index／trigger metadata。Accessory 的 DDL 已列 ES104 共用待辦，不重索；已交來源表不要重交。
- [ ] 已交主查詢、單層回溯與八類明細摘要，請補 `LOTCREATE` 的精確欄位／join、`LoadCont_Data` 各集合實際 relation 與 key／基數、NULL／重複處理及可唯一排序鍵；提供三個 `LoadPackingList_General`／`Component`／`Bin` 實際 relation／join、回傳欄位及優先序的去識別合成輸入／預期輸出。家用僅確認名稱含 packinglist 的主要 relation 未找到，不能以名稱推定缺表。
- [ ] 請釐清 `CreateConnection_Report`／`ReportMode=True` 的來源連線、刷新與跨廠資料同步方式，以及 RT406 FunctionKey／使用者可讀 FactoryNo 和明細／PackList 資料範圍 ACL；提供無敏感連線值的契約、時間／時區、同 StartTime 與多明細去重／分頁合成案例。不要提供真實業務資料或憑證。
- [x] 直接核對 `frmLotLog_Report_Factory` inline Form／Designer、`wsRPT.LoadLotLog_Report_Factory`／`clsReport.LoadLotLog_Report_Factory`，並追 `wsWIP.LoadCont_Data`、PackList 三種 Service；確認 Component 展開、跨廠區歷程、LOTCREATE MaterialLot 單層回溯及 Legacy 空條件 fallback。
- [x] 完成 Vue DEV 合成跨廠歷程、Lot／Component 切換、結果選列、八種報工明細、Split／Merge 未接線提示及 General／Component／Bin PackList 優先序；新增 [RT406 規格](docs/modules/RPT/生產批跨廠區歷程明細查詢_RT406.md)，更新索引、公司交接及家用端 API／schema handoff。
- [x] 主查詢及多數明細沿用 WP101／WP112／WP201／WP302／WP305／WP603／Operation refs；`TBLWIPCONT_ACCESSORY` 與 `TBLWIPCONT_LOTRECORD` source DDL／metadata 在 repo refs 未找到。桌機無受保護 Oracle profile，未 live 查 MESTEST 或猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [ ] 下一項 RT407「分併批歷程圖」；核對 Form／Service／Core 後依序接續。

## 2026-12-02 RT405 生產批歷程及現況查詢公司端交付
- [ ] 已交歷程／現況 UNION、日期及設備／人員補欄摘要，不需重交；請補 `LoadLotHistoryInfo` Oracle Product 外連與非 Oracle inner join 的精確條件、NULL／重複處理、設備多筆串接順序及員工相同 EventTime 時首／末取值與穩定 tie-break，附去識別化歷程／現況合成資料與預期列。
- [ ] 請釐清 `CreateConnection_Report` 的來源連線／刷新／同步範圍、RT405 FunctionKey 與使用者／廠區／客戶可讀資料 ACL、查詢日期／時區及 LIKE escape；來源表 DDL refs 已有不重交。家用 PostgreSQL 的員工表目前無 app SELECT，需待授權契約確定後再處理。
- [x] 核對 `frmRPTLotHistory` inline Form／Designer、`wsRPT.LoadLotHistoryInfo`／`clsReport.LoadLotHistoryInfo`；確認歷程／現況 UNION、查詢條件、日期、lookup 與 LogGroupSerial 補設備／人員規則。
- [x] 完成 Vue DEV 歷程＋現況合成查詢、Customer／Product／PS／OP lookup、條件驗證、Lot 分組／時間排序與人員／設備欄；新增 [RT405 規格](docs/modules/RPT/生產批歷程及現況查詢_RT405.md)，更新索引、交接及家用端唯讀 API/schema handoff。
- [x] 直接表沿用 WP101 Lot Basis、WP201 LotLog Report、QC409 LotState、Operation／Product、WP305 Equipment、WP207 Employee Oracle refs；桌機無受保護 Oracle profile，未 live 重查 MESTEST、未猜 DDL／CREATE。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [x] RT406 已完成；下一項 RT407「分併批歷程圖」。

## 2026-12-02 RT404 生產批歷程明細查詢公司端交付

- [x] 核對 `frmLotLog_Report` inline Form／Designer、`wsRPT.LoadLotLog_Report`／`clsReport.LoadLotLog_Report`，並追 `wsWIP.LoadCont_Data`、Split／Merge、SWRReadLog Service／Core；確認篩選、DType、ReportMode 與明細分流。
- [x] 完成 Vue DEV 合成歷程查詢、時間與欄位條件、Show ERF／Wait、事件選取、數量合計、OP 多分頁、Split／Merge 明細及 ERF／Wait／SWR 模擬；新增 [RT404 規格](docs/modules/RPT/生產批歷程明細查詢_RT404.md)，更新索引、交接及家用端唯讀 API/schema handoff。
- [x] `RPT_LotHistory` 是 Core 使用的專案自訂 View，repo 無可信 DDL／metadata；WP209／WP213 refs 是 `_BIN` 子表，不是 Core 使用的 Split／Merge 主表。桌機無受保護 Oracle profile，未 live 查 MESTEST 或猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [ ] 家用端已確認正式庫無 `RPT_LotHistory`；請唯讀提供同版 Oracle View 定義、欄位型別／nullable、來源物件與依賴及可穩定辨識事件的鍵。針對 `LoadCont_Data` 各明細旗標及 SWR Read／Basis Join，補實際 relation／來源連線、join key／型態／基數、欄位、同筆多明細處理與可唯一排序鍵；確認 RT404 FunctionKey、使用者／PS／客戶資料範圍與從主事件讀明細的 ACL，附去識別化合成歷程及各分頁預期結果。Accessory、Split、Merge 的 DDL 分別已列 ES104、WP208、RT417 共用待辦，不重複交付；不需真實業務資料或憑證。
- [x] RT405「生產批歷程及現況查詢」已完成公司端 DEV／規格／家用端 handoff；RT406 已完成，下一項 RT407。

## 2026-12-02 RT403 產品入庫月報明細查詢公司端交付

- [x] 直接核對 `frmProductOutput_Month`／`frmProductOutputDtl_Month` inline Designer、`wsRPT.LoadProductOutput_Month`／`LoadProductOutputDtl_Month`、`clsReport` 兩個 Core 查詢；確認 Oracle／MSSQL 分支、CurVersion=1、日分組、StockInStatus 負數扣回及明細條件。
- [x] 完成 Vue DEV 合成年月查詢、動態整月日欄、產品群組淨數量／合計、欄位加總、非零日批號明細及空 CustomerNo 原始漏傳情境提示；新增 [RT403 規格](docs/modules/RPT/產品入庫月報明細查詢_RT403.md)，更新索引、交接及家用端 API/schema handoff。
- [x] 沿用 `TBLOPBASIS`、`TBLWIPLOTBASIS`、`TBLPRDPRODUCTBASIS` refs。必要的 `TBLINVWIPINVENTORY_SEMILog` DDL／metadata 在 repo SQL／MD／TXT 全搜無命中；桌機無受保護 Oracle profile，未 live 查 MESTEST 或猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [ ] RT403 已交日分組、正負號與 Oracle／MSSQL 差異，無需重交；SEMILog DDL／metadata 集中 RT402 待辦。請從 `clsReport.LoadProductOutput_Month`／`LoadProductOutputDtl_Month` 補精確外連方向與 `CurVersion=1` 條件位置、同 ProductNo 多個當前版本是否重複加總、Qty／StockInStatus／InputDate 為 NULL 的行為，以及主／明細 group key、同 Lot 多筆／跨日、CycleTime 四捨五入與 NULL／負值處理。請確認 RT403 FunctionKey 與 PS／客戶資料範圍 ACL、日期／時區邊界及日誌明細唯一排序鍵，附去識別合成輸入與逐日、Total、明細預期輸出；不需實際業務資料或憑證。
- [x] RT404／RT405 已接續完成公司端 DEV／規格／家用端 handoff；RT406 已完成，下一項 RT407「分併批歷程圖」。

## 2026-12-02 RT402 產品良率查詢公司端交付

- [x] 直接核對 `frmProductYield` Form／inline Designer、`wsRPT.LoadProductYield`／`LoadProductYieldDetail`、`clsReport` 兩個 Core 查詢及 `wsPRD.LoadProduct` lookup；記錄產品多選、主／明細資料集合差異、Top 5 原因、YieldContainDefect、圖表與舊 Form Error 篩選條件缺陷。
- [x] 完成 Vue DEV 合成入庫資料、產品 lookup、動態產品數量／良率矩陣、Top 5、日明細、Yield／Output 圖表切換、重設及 CSV 匯出；新增 [RT402 規格](docs/modules/RPT/產品良率查詢_RT402.md)，更新索引、交接與家用端唯讀 API/schema handoff。
- [x] `TBLINVWIPINVENTORY_SEMILog` source DDL／metadata 在 repo refs／SQL／MD／TXT 全 repo 搜尋無命中；公司桌機沒有可用受保護 Oracle profile，未 live 查 MESTEST、未猜欄位或 CREATE。沿用其餘表的可信 refs；未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [ ] 家用端已唯讀確認 YMES 全 schema 沒有 `TBLINVWIPINVENTORY_SEMILog`；請取得同版 Oracle 原生 DBMS_METADATA DDL、逐欄型別／長度／nullable／default／CHAR_USED／CHAR_LENGTH（BYTE／CHAR）、PK／unique／FK、索引欄位順序及 trigger metadata，並提供可核對的 source artifact；不索取業務資料或憑證。既有 Log Report、Cont Error、QC Reason、Product 與 System Parameter 的來源已交，不必重交。
- [ ] RT402 已交主／明細日期界線、latest-per-lot／全部入庫差異、公式與 Top 5 摘要，不需重交；請從 `LoadProductYield`／`LoadProductYieldDetail` 補完整 join key／型態和重複記錄聚合、同 Lot 最大 InputDate 並列時的選列、跨產品同 Lot、StockInStatus／數量 NULL、Top 5 同數量排序及缺 Reason 名稱的實際行為，並確認 `YieldContainDefect` 缺值／非法值、零分母與 RT402 功能／資料範圍 ACL。請附去識別合成輸入、主表／排名／日明細預期輸出，不需真實業務資料或憑證。
- [x] RT403／RT404／RT405 已接續完成公司端 DEV／規格／家用端 handoff；RT406 已完成，下一項 RT407「分併批歷程圖」。

## 2026-12-02 RT401 產品作業站良率查詢公司端交付

- [x] 直接核對 frmYieldReport／frmYieldReportDetail、wsRPT.LoadYieldReport／LoadYieldReportDetail、clsReport 兩個 Core 查詢；記錄流程／客戶／產品／工單／批號篩選、動態 OP 矩陣、YieldContainDefect、fail-bin 及明細參數差異。
- [x] 完成 DEV 合成資料查詢、lookup、多產品／全產品矩陣、趨勢圖與批次明細；新增 RT401 規格，更新索引、交接與家用端唯讀 API handoff。功能清冊原有正確標題與 FunctionKey，未改動來源清冊列。
- [x] 沿用 WP101／WP201／WP603、Customer／Product／OP／SystemParameter／PRS／QC Reason DDL refs；桌機沒有受保護 Oracle profile，未 live 重查 MESTEST，無新增 CREATE-only SQL。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態檢閱。
- [ ] RT401 已交查詢條件、主／明細時間端點、公式及 DDL，不需重交。請從 `clsReport.LoadYieldReport`／`LoadYieldReportDetail` 補精確 SQL／group key、各數量和 fail-bin 為 NULL 的彙總、Product 版本 join、同 OPOrder 或缺 OP 時 CUMYield 的排序與初始化；補 Log／Cont Error／Reason 的完整 join key／型態、重複記錄處理和可區分明細的來源鍵。另核對 `YieldContainDefect` 缺值／非法值、MONo／LotNo LIKE 特殊字元／escape，以及 RT401 FunctionKey 與 PS／客戶資料範圍 ACL（共用群組授權沿 RT101，不需重交）。請附去識別化合成輸入與每站／產品、Total、CUMYield、明細和不良原因預期輸出，不需真實業務資料或憑證。
- [x] RT402／RT403／RT404／RT405 已接續完成公司端 DEV／規格／家用端 handoff；RT406 已完成，下一項 RT407「分併批歷程圖」。

## 2026-12-02 WPI05 完整來源樹搜尋覆核

- [x] 使用 `rg --files --hidden --no-ignore` 搜尋 `D:\iMES`、`D:\TP-iMes\iMES_THEIL_TP`、`D:\TP-iMes\DEV_SILVA`；找到 WPI05 指定 Form／Service／Core 編譯 DLL 的多個放置副本，Service／Core 副本 SHA-256 相同。
- [x] 在同一 CSiMES tree 找到 `IC_CP_PKG\wsIC_CP_PKG\wsWIP\wsWIP.cs` 與 `MEStc_IC_CP_PKG\tcWIP\clsLot.cs` 的同名查詢 methods，另有 `WP_P_EQPSetupBasis\frmEQPSetupBasisDef.vb` 呼叫 CP methods；它們屬於 CP package／設備設置流程，不能當成指定 `IC_FT_PKG`／`frmEQPAccessoryBasis` 的原始碼。
- [x] 精確 Form／Service／Core 原始碼檔名及 WIP 方法符號的完整搜尋未找到指定 source；維持原有 DLL IL＋DEV 規格，不把 CP 相似程式標成 WPI05 直接來源。搜尋路徑與 DLL 位置已更新至 [WPI05 規格](docs/modules/WIP/配件領用單維護作業.md)。
- [x] WIP 目前沒有其他缺少 DEV／規格的可核對清冊功能；WPI05 來源搜尋結論已提交；RT401 已完成。

## 2026-12-02 RT309 包裝歷程查詢公司端交付

- [x] 核對 `frmRPT_MOPackingLog` inline Designer／Form、`wsRPT.LoadMOPackingLevel`／兩個 `LoadMOPackingLogBy*`、`clsReport` Core；記錄兩種事件樹、欄位與日期條件。
- [x] 完成 DEV 合成工單／包裝層級、批號與包裝前綴、可選日期、歷程樹及展開／收合；新增 [RT309 規格](docs/modules/RPT/包裝歷程查詢_RT309.md)，更新索引、清冊、交接與家用端唯讀 API handoff。
- [x] 沿用 WP601 `TBLINVPACKLOG` source DDL／metadata；桌機沒有受保護 Oracle profile，未 live 重查，沒有新增 CREATE-only SQL。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態 diff 檢閱。
- [ ] RT309 已交摘要與 DDL，不需重交：請以 `clsReport.LoadMOPackingLogByLotNo`／`LoadMOPackingLogByPackingNo` 精確補樹節點的 parent key、同 PackingNo 在不同父路徑、重複 Lot／事件、缺層、相同事件屬性衝突時合併與 PkgQty／子節點計算；補 `PackPosition` 實際來源。請附去識別合成輸入及預期樹／數量，並確認登入者 FunctionKey 與工單／資料範圍 ACL 套用方式（共用群組授權沿 RT101，無需重交）；不需真實業務資料或憑證。
- [ ] 下一步按使用者提醒，重新搜尋 WPI05 配件領用單維護的 Form／Service／Core 原始來源；若仍無直接來源，記錄實際完整搜尋範圍後按清冊繼續。

## 2026-12-02 RT308 包裝現況查詢公司端交付

- [x] 直接核對 inline Designer／`frmRPT_MOPackingState`、`wsRPT.LoadMOPackingLevel`／`LoadMOPackingStateByLotNo`／`LoadMOPackingStateByPackingNo`、`clsReport` Core；確認兩種查詢的層級建構、distinct 子項計數、PkgQty 加總與日期欄位差異。
- [x] 完成 DEV 合成工單與規則層級 lookup、批號／包裝號模式、可選前綴／日期、分層展開樹；新增 [RT308 規格](docs/modules/RPT/包裝現況查詢_RT308.md)，更新索引、清冊、交接及家用端唯讀 API handoff。
- [x] Lot State／Pack State、Pack Log、Work Order、Packing Rule Basis 有既有 MESTEST source DDL／metadata refs；Packing Rule Map source artifact 明列 DBMS_METADATA ORA-03135、依 dictionary 邏輯重建。桌機無可用受保護 Oracle profile，未 live 重查；未猜新 DDL。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態 diff 檢閱。
- [ ] RT308 已交摘要與 DDL，不需重交：請以 `clsReport.LoadMOPackingLevel`／`LoadMOPackingStateByLotNo`／`LoadMOPackingStateByPackingNo` 補 MO ProductVersion 為 NULL、找不到或指定未核准版本與 wildcard 的實際處理，及 ReviseDate NULL、缺層、同包裝號不同父路徑、重複直接子項時的 parent key、合併／計數／PkgQty 規則。請提供去識別合成輸入及兩種模式預期樹／數量，確認 RT308 FunctionKey 與工單／資料範圍 ACL（共用群組授權沿 RT101，不需重交）。
- [x] RT309「包裝歷程查詢」已接續完成公司端 DEV／規格／家用 handoff；下一步按使用者提醒重新追查 WPI05 原始來源。

## 2026-12-02 RT306 產品作業站現況＆良率報表公司端交付

- [x] 直接核對 `frmProductYieldAndWIPState`／Designer、`wsRPT.LoadProductYieldAndWipStateReport`／`LoadYieldReportDetail` 與 `clsReport` 兩個 Core 查詢；記錄查詢欄位、狀態集合、嚴格日期界線、YieldContainDefect、I_FAILBINQTY、明細參數錯誤與全體 OP InputQty 重複累加缺陷。
- [x] 完成 DEV 合成資料查詢、lookup、產品／作業站結果表、WIP／產出／Yield 圖與批次明細預覽；新增 [RT306 規格](docs/modules/RPT/產品作業站現況良率報表_RT306.md)，更新索引、清冊、交接與家用端 API handoff。
- [x] Lot／State、Lot Log、Cont Error、Product、OP、Customer、PRS、QC Reason 有可信 MESTEST source DDL refs；Lot Log ref 已含 I_FAILBINQTY。桌機無受保護 Oracle profile，未 live 重查；無新增 CREATE-only SQL。未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser；完成靜態 diff 檢閱。
- [ ] RT306 已交查詢條件、日期端點、公式與 DDL，不需重交：請從 `clsReport.LoadProductYieldAndWipStateReport`／`LoadYieldReportDetail` 精確補各聚合 group key、Product CurVersion join 與多版本／重複記錄處理、Log／Error／Reason 完整 join key／型態及重複處理；各數量／I_FAILBINQTY 為 NULL、分母為零與混合狀態時的表達式及結果。補 Status=31 定義、`YieldContainDefect` 缺值／非法值行為、MO pattern 特殊字元語意，以及可區分重複明細的來源鍵；確認 RT306 FunctionKey／PS／客戶等資料範圍 ACL（共用群組授權沿 RT101，不需重交）。請附去識別合成輸入及明細、分組、小計／總計、良率預期輸出，不需實際業務資料或憑證。
- [x] RT308「包裝現況查詢」已接續完成公司端 DEV／規格／家用 handoff；RT309 亦已完成。

## 2026-12-02 RT305 客戶產品作業站現況查詢公司端交付

- [x] 直接核對 `frmWIPStageDailyReport` inline Designer／Form、`wsRPT.LoadWipStageDailyReport`、`clsReport.LoadWipStageDailyReport`；確認 PS／Customer／Product／RO／MO／BaseLot／Status／HotLot 條件、核准 OP 動態欄、WIP／Hold、小計／總計及沒有明細事件。
- [x] 完成 DEV 合成資料查詢、可搜尋 lookup、彙總矩陣、客戶小計／總計；新增 [RT305 規格](docs/modules/RPT/客戶產品作業站現況查詢_RT305.md)，更新索引、清冊、交接及家用端唯讀 API handoff。
- [x] Lot／State、Product、OP、Production Segment、Customer、RO 有既有 Oracle source DDL／CREATE-only refs；`TBLSYSPARAMETER` 沿用 WP208 source DDL／metadata，不重複產生 CREATE。本桌機無受保護 Oracle profile，未 live 重查。公司端未連 PostgreSQL、未做正式 API/schema、未部署、未 build／test／browser。
- [ ] `TBLOEROBASIS` Oracle source DDL／PG CREATE-only 已在 `mestest_oe_receiving_order_*`，不需重交；OE101 已記錄曾核無額外索引／FK。家用庫查無該表，請只補此表逐欄 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`、來源資料庫字元集，來源版本，以及完整有效 constraint／index／trigger 字典明細（含有無項目與查詢範圍）。`BKTBLOEROBASIS` 是不同表，不能代推；不需業務資料或憑證。
- [ ] RT305 已交 Form／Service／Core 摘要，無需重交：請明確核對舊 `LoadWipStageDailyReport` 的 ProductNo-only join 是否另有限 IssueState／CurVersion、聚合與 ProductName 分組是否會因多版本增加或拆分 WIP/Hold；另補彙總是否以已核准 OP 清單限制資料、LotState.PSNo 與 OPBasis.PSNo 不同或 OP 不存在時如何處理，以及 UNIDISPLAY 對查詢及使用者資料範圍的具體規則。使用去識別化合成例即可；Function／群組權限沿 RT101 共用待辦，不重交。
- [x] RT306「產品作業站現況&良率報表」已接續完成公司端 DEV／規格／家用 handoff；RT308、RT309 亦已完成。

## 2026-12-02 RT304 產品作業站現況查詢公司端交付

- [x] 核對主 Form／inline Designer、Detail／Out Form、`wsRPT.LoadWipStateReport*`、`clsReport.LoadWipStateReport*`；完成篩選、預設日期、Status／HotLot、動態 Product 指標欄、總計／累計及明細行為查核。
- [x] 完成 Vue DEV 假資料動態矩陣、WIP／CUMWIP／Move／Hold、查詢篩選、多選 Lookup 與 WIP／Move drilldown；更新 [RT304 規格](docs/modules/RPT/產品作業站現況查詢_RT304.md)、索引、清冊、交接與家用端 handoff。
- [x] 共用表沿用 WP101／WP201 dependency／OE／OP MESTEST source DDL refs；家用端後續確認明細 Out 的 `TBLWIPCONT_EQUIPMENT` Oracle DDL／metadata／索引及 PG CREATE-only 已在 WP305 references，正式表也存在，不需重交或重建。桌機本輪未連 Oracle。
- [ ] 已交 Form／Service／Core 摘要，無需重交整套；請從 `clsReport.LoadWipStateReport`／`Detail`／`Out` 精確補 WIP LotState+LotBasis+SEMI 的 JOIN 條件、各 group key 與同 Lot 多狀態／多庫位是否重複計數；補 Move Log_Report 與 Lot Basis／設備表的 JOIN key、INNER／LEFT、多筆對應和重複處理，以及 `GoodQty`／`FailQty` 為 NULL 時的表達式、彙總與顯示行為。另標明 CUMWIP integer 轉換與捨入方法、總計列規則及 UNIDISPLAY 條件適用查詢。請引用現有方法或提供去識別化合成案例，不需私有業務資料或憑證。
- [x] 公司端未連 PostgreSQL、未實作／驗收正式 API/schema、未部署；未執行 build／test／browser；完成靜態 diff 檢閱。
- [x] RT305「客戶產品作業站現況查詢」已完成公司端 DEV／規格／家用 handoff；下一項 RT306。

## 2026-12-02 RT303 作業站生產現況查詢公司端交付

- [ ] 請依 RT303 同版原生 Form／Service／Core 核對 RO No 與 Item No 的精確或前綴比對、空白處理及成對條件行為，並確認 Product Version 單填時如何處理，提供去識別合成例；家用 DEV 現採 RO 去空白後精確比對，尚未視為正式 API 契約。

- [x] 核對 `frmRPT_On_OPLotQty` inline Form／Designer、`wsReportEngine.Query`、`clsRPTBasis` 動態設定讀取及 `clsOnlineFunction.funRPTOPLotQty`；完成 PS 預設／必填、查詢條件、日期、Lookup、工序動態欄及狀態／數量行為查核。
- [x] 完成 Vue DEV 合成資料頁、查詢與動態 OP 欄、RO+Item 驗證、Lookup、清除條件；更新 [RT303 規格](docs/modules/RPT/作業站生產現況查詢_RT303.md)、索引、清冊、交接及家用端唯讀 API handoff。
- [x] 核心 Lot／State、Product、OP 可沿用 repo 既有 MESTEST source DDL／CREATE-only refs；報表設定表及 `TBLSYSPARAMETER` 同版 Oracle metadata 未在 repo refs 找到。本桌機無可用受保護 Oracle profile，未 live query／猜 DDL；家用端不需為 RT303 新建業務表。
- [x] 公司端未連 PostgreSQL、未實作／驗收正式 API/schema、未部署；未執行 build／test／browser；完成靜態 diff 檢閱。
- [x] RT304「產品作業站現況查詢」已完成公司端 handoff；下一項 RT305。

## 2026-12-02 RT302 生產現況查詢公司端交付

- [x] 核對 `frmRPT_On_LotState` inline Form／Designer、歷程視窗、`wsReportEngine.Query`、`clsRPTBasis` 與 `clsOnlineFunction.funRPTLotState`；確認 Report Basis／Report Principle／VisibleField 控制動態欄位，Core 條件與 Component relation 已寫入規格。
- [x] 完成 DEV 合成資料頁：可見篩選、獨立 From／To 日期、RO 多選、批次／元件展開、Lot Log 對話框與屬性摘要；更新 [RT302 規格](docs/modules/RPT/生產現況查詢_RT302.md)、索引、清冊、交接及家用端待辦。
- [x] 核心表沿用 repo 已有 Oracle MESTEST DDL／PostgreSQL CREATE-only refs：OE MO、PRD Product、WIP WP101 Lot／Component State、Operation/System lookup；未重複產生 CREATE。報表 Basis／Principle／VisibleField／TableCondition 同版 Oracle DDL／metadata 缺可信 refs，本桌機受保護 Oracle attachment 不存在，未連 MESTEST、未猜 DDL。
- [ ] RT302 已交畫面／Service／Core 基本流程，不重複交整份來源：請針對 `funRPTLotState` 條件解析，補明 `CustomerNo`、`CustomerLotNo`、`ProductNo`、`ProductVersion`、`PlanFinishDate` 等在 MO／Lot Basis 同名時究竟選哪一表、schema 檢查優先順序，以及各畫面條件對應欄位；補 RO 單一值、多值（含逗號）、前綴／等號／IN 分支與字面 `%`、`_` 處理。可引用具體方法與行為，不需業務資料。
- [ ] 補 RT302 `ON_LOTSTATE` 從登入者／群組取得 Report Basis、Report Principle、VisibleField、TableCondition 的選擇、合併／優先順序及無設定時允許或拒絕規則，並釐清 Function 授權如何套在查詢與 Lot Log／Property；共用 `ExeGroupControlPriv` 權限來源沿 RT101 待辦一次提供，報表四表 DDL 沿 RT101–RT103 既有待辦，不重複交付。不要提供私有報表內容、實際使用者或憑證。
- [x] 公司端未連 PostgreSQL、未實作／驗收正式 API/schema、未部署；未執行 build／test／browser；靜態 diff 檢閱及 commit/push 狀態以本次提交結果為準。
- [x] RT303、RT304 均已完成公司端 handoff，詳上方交付段落；下一項 RT305。

## 2026-12-02 RT301 工單現況資訊查詢公司端交付

- [x] 已找到並核對本機 `frmMOStateReport`／Designer、`wsRPT.LoadMOCompleteState*`、`kcRPT.clsReport.LoadMOCompleteState*`；完成摘要／未完工批明細、日期、Lookup、篩選與排序行為查核。
- [x] 完成 Vue DEV 假資料查詢頁、摘要選列連動明細、規格及家用端唯讀 API handoff：[RT301 規格](docs/modules/RPT/工單現況資訊查詢_RT301.md)。記錄 Form 選產品版次但未傳 `ProductVersion` 的落差與 Core SQL 字串拼接。
- [x] 直接查詢表既有 Oracle MESTEST DDL 與 PostgreSQL CREATE-only refs：OE Work Order、PRD Product Basis、WIP WP101 Lot Basis／Lot State、Operation/System OP Basis。本輪桌機沒有受保護 Oracle attachment，未重新連 Oracle；家用端先核 live schema，不新增 RT301 專用表。
- [x] 更新規格索引、選單清冊、兩端待辦及桌機 handoff；公司端未連 PostgreSQL、未實作／驗收正式 API/schema、未部署，未 build／test／browser。
- [x] 後續已接續完成 RT302「生產現況查詢」，詳見上方 RT302 公司端交付段落。

## 2026-12-02 RT103 報表原則設定公司端交付

- [x] 已找到並核對本機 `frmReportPrinciple`／Def、`wsRPT` Service、`clsRPTBasis` Core；完成 RT103 DEV 假資料清單及 Catch／Online／Script 欄位與條件互動、規格、家用端 API/schema handoff。
- [x] 已記錄來源查詢權限為 `tblUSRUserGroup.GroupType=4`；原則直接表為 `tblRPTReportPrinciple`、`tblRPTVisibleField`、`tblRPTTableCondition`。可信 Oracle DDL／metadata 未在 repo refs 找到，桌機受保護 profile 不可用，未猜 CREATE。
- [x] 公司端未連 PostgreSQL、未實作／驗收正式 API/schema，未部署；未 build／test／browser。已提交及同步 GitHub main（同步狀態以最新遠端為準）。
- [x] 後續 RT104 已完成公司端 DEV／規格 handoff。
- [x] RT301「工單現況資訊查詢」後續已接續 RT302，詳見上方 RT302 交付。

## 2026-12-02 RT104 使用者定義報表公司端交付

- [x] 核對 `frmUserDefinedReport`／inline Designer、`frmUserDefinedReportDesign`／Designer、`ReportDesigner`、`wsRPT`、`clsReport`；完成 RT104 DEV 假資料名稱清單、版面編輯、合成預覽及家用端 API/schema handoff。
- [x] 記錄內嵌 Runcard、ReportContext XML、資料來源元件、`RPT.Run()`／RDF export、Reset 寫入固定 Runcard layout、`tblRPTReport` 及 Service/Core 拼字／SQL 風險；DEV 不解析或執行 XML。
- [x] `tblRPTReport` Oracle DDL／metadata 可信來源缺失；桌機受保護 profile 不可用，未猜 CREATE。公司端未連 PostgreSQL、未實作正式 API/schema、未部署；未 build／test／browser。
- [ ] RT104 家用端已查正式 PostgreSQL 無 `TBLRPTREPORT` 同名表，請於受保護 Oracle profile 可用時唯讀補此一表同版 `CREATE TABLE`／完整 metadata，含 CLOB、SID 產生方式、ReportName 唯一性、實際 `ModuleName`／`ModueName` 欄名、型別／長度、NULL／default、VARCHAR2 BYTE／CHAR、PK／unique／FK／index／trigger；不需業務資料或憑證。其他模組若共用此表，沿同一份來源交付一次，不重複索取。
- [x] RT301、RT302、RT303、RT304 均已完成公司端 DEV／規格 handoff；RT305 為下一項，詳見上方接續點。

## 2026-12-02 SC101 字元長度語意補件（家用端）

- [ ] 請公司端唯讀原生 Oracle metadata，補 `TBLSPCVARSTATISTICLOG`、`TBLSPCVARLIMITCONTENT`、`TBLSPCVARDETAILONLINE`、`TBLSPCVARFACTORONLINE`、`TBLSPCATTDETAILLOG` 的 VARCHAR2 欄位 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`，以及資料庫字元集；並核對 `SPCSERIAL` 最大長度與索引的使用方式。已提供的 DDL 不必重交，不需業務資料或憑證。家用端的空表先不開放應用程式存取，待語意及 writer 契約核實。
- [ ] 同一輪請補三張家用端既有表 `TBLSPCVARDETAILLOG`、`TBLSPCVARFACTORLOG`、`TBLSPCATTBASISLOG` 的 VARCHAR2 欄位 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`；沿用上項資料庫字元集。這三表 DDL 已交付、家用端已核對一般結構，**不需重交 DDL**，只需原生字元長度語意 metadata，不需業務資料或憑證。

## 2026-12-02 家用盤點：待公司端補 Oracle 結構

請先核對同版 `database/reference` 與下方各模組既有待辦；同一張表只交付一次，已交付的結構不重複索取。以下是家用端依最新 Git 與 PostgreSQL catalog 整理的待補／待核項目；有些是已存在復刻表但仍需原生來源核對，勿直接重建。請從原生 Oracle **唯讀**提供實際 owner／表名、`CREATE TABLE`／constraint／index DDL、欄位型別／長度／precision／scale／NULL／default、VARCHAR2 的 BYTE／CHAR、PK／unique／FK／index／trigger metadata；可核實時另提供 PostgreSQL CREATE-only。若找不到，記錄查詢範圍與結果，不依名稱猜結構；不提供業務資料、使用者資料或憑證。公司端不需連家用 PostgreSQL、SSH 或部署。

- [ ] **RT101 報表群組**：`TBLRPTREPORTGROUPBASIS`；`TBLUSRUSERGROUP` 已有來源，不重複交付。
- [ ] **RT904／RT905／RT906 指標樹**：`TBLEKBBASIS`、`TBLEKBDETAIL`、`TBLEKBKPIDETAIL`、`TBLEKBLIMITEDETAIL`、`TBLEKBREPORTMARKETINDEX`、`TBLEKBKPILOG`。請以 Oracle 實際實體名核實拼法。
- [ ] **RT417 放行／拆併批歷程**：`TBLWIPRELEASELOG`、`TBLWIPRELEASELOGCOMPONENT`、`TBLWIPRELEASELOGBIN`、`TBLWIPMERGECONTENT`；`TBLWIPSPLITCONTENT` 由下方 WP208 專節一次補交。已提供的 `_BIN` 子表不代表主表已提供。
- [ ] **RT609–RT611 報工／自動任務**：`TBLERPWORKRPT_SUMMARY`、`TBLERPWORKRPT_EQPSUMMARY`、`TBLERPWORKRPT_DETAIL`、`TBLERPWORKRPT_DETAIL_EAI`、`TBLERPWORKRPT_DETAIL_E10ICD`、`TBLWIPCONT_EMPLOYEE_MULTIUSER`、`TBLMESAUTORUNJOB`；Queue 請由部署版 Core／Oracle 先確認真正實體名稱，再提供結構，不預設 `TBLMESAUTORUNQUEUE` 或 `TBLMESAUTORUNJOBQUEUE`。`TBLWIPCONT_RESOURCE_SHARE` 沿既有 RT608 待辦交付一次。
- [ ] **RT205 產出看板、RTB01／RTB02 圖表**：`TBLRPTBILLBOARDOPOUTPUTCONFIG`、`TBLRPTBILLBOARDOPOUTPUTCONTENT`、`TBLRPTEDCQCCALDATA`、`TBLRPTNORMALITYCHARTDATA`。`TBLWIPRAWDATA_<type>` 為動態命名，請提供實際命名規則、允許類型及其結構／建表機制，不當作固定表名猜建；時段共用表沿既有 RT204 待辦。
- [ ] **PM102–PM109**：`TBLPMSUBSTITUTIONVENDOR`、`TBLPMSUBSTITUTIONVENCONTACTOR`、`TBLPMSUBSTITUTIONVENDORMAP`、`TBLPMSUBSTITUTIONTYPE`、`TBLPMSUBSTITUTIONBASIS`、`TBLPMSUBSTITUTIONGROUPBASIS`、`TBLPMSUBSTITUTIONGROUPDETAIL`、`TBLPMJOBTYPEBASIS`、`TBLPMMAINTENANCETYPEBASIS`、`TBLPMMAINTENANCEITEMBASIS`、`TBLPMTOOLUSEDDETAIL`、`TBLPMSUBSTITUTIONUSEDDETAIL`、`TBLPMSOPDETAIL`。`TBLPMSOPBASIS`／`TBLPMFREQUENCYBASIS` 已在 PM506 待辦，共用表一次提供即可。
- [ ] **PM203／PM204**：`TBLPMFIXEDQTYPMBASIS`、`TBLPMFIXEDTIMESPMBASIS`。其他 PM 工單／歷史／維修表仍依下方 PM 分模組待辦補齊，不因本項取代原有清單。
- [ ] **WPP02／WPP04 晶圓資料**：`TBLSYSWAFEREXPORTBASIS`、`TBLSYSWAFEREXPORTDETAIL`、`TBLSYSWAFEREXPORTHEADER`、`TBL_CPWIPWAFERMAP`、`TBL_CPWIPWAFERBINSUMMARY`、`TBL_CPWIPWAFERBINDEFINE`、`TBL_CPSYSBIN`、`TBL_PWIPWAFERBIN_EXT`。請依原生規格核實 Oracle 實際實體名稱，與下方既有交接去重，只補尚缺的同版來源。
- [ ] **WPP03 設備設置單**：`TBLWIPEQPSETUPBASIS`、`TBLWIPEQPSETUPDETAIL`、`TBLWIPEQPSETUPACCESSORY`、`TBLWIPEQPSETUPACCESSORYSTATE`、`TBLWIPEQPACCESSORYBASIS`、`TBLWIPEQPACCESSORYDETAIL`、`TBLWIPEQUIPMENTLINKSTATE`、`TBLWIPEQUIPMENTLINKLOG`、`TBLPRDACCESSORYGROUP_SUB`。`TBLEMSACCVIOLATESTATUSCHANGE` 沿下方 ES 共用待辦一次提供；`TBLWIPTEMP_EQUIPMENT`、`TBLEMSACCESSORYSTATE` 已存在家用庫，勿按舊快照重建。
- [ ] **WP208 拆批**：`TBLWIPSPLITCONTENT`、`TBLWIPSPLITCONTENT_COMPONENT`、`TBLWIPSUM_MATERIALSTATE` 依下方 WP208 專節提供；`TBLWIPSMSTATELOG` 已有 dictionary metadata／CREATE-only，只補缺少的原生 DDL、default、trigger 與完整鍵索引；文字欄 BYTE 語意已確認，勿重複交已確認內容。
- [ ] **IV209／IV210**：`TBLINVMATERIALADJUSTBASIS`、`TBLINVMATERIALADJUSTDETAIL`、`TBLINVMATERIALADJUSTCOMPONENT`。其他退料／原料庫存相關表維持下方 IV 待辦，重複表一次交付。
- [ ] **SC101**：補 `TBLSPCUSERFACTORVALUE` 原生 DDL／metadata。`TBLSPCVARSTATISTICLOG`、`TBLSPCVARLIMITCONTENT`、`TBLSPCVARDETAILONLINE`、`TBLSPCVARFACTORONLINE`、`TBLSPCATTDETAILLOG` Oracle DDL 已交，家用端已建立空表並待核字元長度語意；`TBLSPCVARDETAILLOG`、`TBLSPCVARFACTORLOG`、`TBLSPCATTBASISLOG` 已存在且來源 DDL 已交，不重取 DDL、不重建；僅按上方補字元長度語意 metadata。SC／ES 其他缺件沿下方原生結構補件及分模組待辦。
- [ ] **ES 設備能力 mapping**：請由原生 Core 與 Oracle 核對 `TBLEMSEQPCAPMAPPING` 的實際實體名稱及 DDL；舊待辦曾有不同拼法，不要假定名字。
- [ ] **僅補來源核對，非要求重建**：`TBLINVENGINEERGROUPBASIS` 家用表已存在，但 first-phase 欄位註記為推測，請補原生 Oracle DDL／metadata 比對。`TBLWIPCONT_MATERIAL`、`TBLWIPLOTLOG_REPORT`、`TBLWIPCONT_COMPONENT` 依既有待辦補完整索引定義，不重複索取已有 DDL。

WPP06／WPP07 的八張 MAP 共用表 Oracle DDL／CREATE-only 已交付；家用端已在正式 YMES 建立，詳見 MAP 模組文件，不請公司重交。WP301 RawLog、WPP05 Golden MAP Log、WP619／621／622／623／626–628 共用表也已交來源並由家用端依 migration 處理。其餘既有未完成補件仍保留於下方各節，請與本清單去重。
## 2026-12-02 WPI05 配件領用單維護公司端交接

- [x] 在 `D:\iMES\CSiMES` 找到 WPI05 WinForms／Service／Core 編譯 DLL，IL 已核對 Form 事件、Service 呼叫、初始／結案／取消狀態與主要表格；直接 VB／C# 原始碼仍缺，已在 [模組規格](docs/modules/WIP/配件領用單維護作業.md) 分開標示反編譯證據及缺口。
- [x] 完成 Vue DEV 假資料查詢、領用單／明細新增編輯、結案及取消模擬；資料只存 localStorage，更新公司／家用 TODO、索引與交接。
- [x] `git diff --check` 通過；未 build／test／browser，未連 Oracle／PostgreSQL。
- [ ] `TBLWIPEQPACCESSORYBASIS`、`TBLWIPEQPACCESSORYDETAIL`、`TBLWIPEQPSETUPBASIS` Oracle DDL／metadata 待受保護 profile 可用後唯讀補查；未猜 CREATE SQL。配件狀態表沿用 repo 既有可信 DDL。
- [ ] 對 WPI05 使用且已有 DDL 的 `TBLEMSACCESSORYSTATELOG`、`TBLEQPACCSTATECONTROL`、`TBLEMSEQPACCSTATE`，只讀補 VARCHAR2 欄位 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH` 與資料庫字元集；另核對完整 PK／unique／FK／check、所有 index 欄位／unique／有效狀態與 trigger metadata。既有 `mestest_accessory_basis_source_ddl.sql` 已有 CREATE 與所列索引，**不需重交 DDL**；若某項沒有，請回報查詢範圍及結果。
- [ ] 原生 Core DLL 提到 `TBLEMSACCVIOLATESTATUSCONTROL`，家用庫無同名物件，repo 尚未找到可信 DDL。請以原生 Oracle／Core 核實實際 owner、名稱及是否為同義詞／其他表；若存在，再唯讀提供 CREATE TABLE、欄位型別／BYTE-CHAR／nullable／default、constraints／indexes／triggers metadata，不要依名稱猜建或交業務列。WIP 三張主表 DDL 已列上一項及 WPP03 共用清單，不重複提交。
- [ ] 已有 `TBLEQPACCESSORYBASIS` DDL，請勿重交。請沿原生 `frmAccessoryBasis`／`wsEQP`／Core 核對新增、複製、匯入及狀態／版本更新路徑，提供 `ISSUESTATE`、`CURVERSION`、`DATASTAMP`、`ACCESSORYSTATE` 的實際賦值、欄位省略與明確 NULL 情形及相關交易方法；若僅能取得 DLL，請標出可證實與無法確認處。不需業務資料或憑證。
- [x] WPI05 公司端交付後已接續完成 RT103、RT104、RT301、RT302、RT303、RT304；目前接續點已更新為 RT305。公司端不連 PostgreSQL、不實作正式 API/schema、不部署。

## 2026-12-02 RT102 報表基本資料公司端交接

- [x] 核對 `frmReportBasis`／Def Form／Designer、`wsRPT`、`clsRPTBasis`／`clsBasis_UPD`；完成 DEV 假資料查詢、複製、刪除及 Catch／Script／Chart 設定互動，訂閱管理保留 RT707 邊界。
- [x] 更新 [RT102 規格與家用端 handoff](docs/modules/RPT/報表基本資料_RT102.md)、索引、清冊、交接檔及家用端待辦。
- [x] 靜態檢閱 `git diff --check` 通過；未 build／test／browser，未連 Oracle／PostgreSQL。
- [ ] **RT102 Oracle 結構補件：**家用端核對 PostgreSQL 所有非系統 schema 與 repo 參照，目前下列 13 張均缺可信來源，正式庫也未找到同名 relation。請在公司端 Oracle MESTEST 受保護 profile 可用後，唯讀核實實際 owner／實體名稱，提供 `CREATE TABLE`、欄位與型別／長度／precision／scale／NULL／default、VARCHAR2 的 BYTE／CHAR、LOB、PK／unique／FK／index／trigger metadata 及來源版本；無法找到者記錄查詢範圍與結果，不要猜建表，也不提供業務資料或憑證。重複模組共用表只需交付一次：
  - 報表主檔及設定：`TBLRPTREPORTBASIS`、`TBLRPTSCRIPTCONDITION`、`TBLRPTCATCHTABLE`、`TBLRPTCATCHTABLERELATION`、`TBLRPTCATCHTABLEXML_CLOB`、`TBLRPTMESCHARTSETTING`。
  - 刪除相依／共用表：`TBLRPTSUBSCRIPTIONCOND`、`TBLRPTSUBSCRIPTIONPERIOD`、`TBLRPTSUBSCRIPTION`、`TBLRPTREPORTLAYOUT`、`TBLRPTTABLECONDITION`、`TBLRPTVISIBLEFIELD`、`TBLRPTREPORTPRINCIPLE`；RT707／RT103 共用時沿同一份來源交付，不重複索取。`TBLRPTREPORTGROUPBASIS` 已列 RT101 待辦，維持原項目。
- [x] 後續已完成 WPI05 與 RT103；RT103 來源、DEV 與 DDL 缺項詳新交接紀錄。公司端不連 PostgreSQL、不實作正式 API/schema、不部署。

## 2026-12-02 RT101 報表群組基本資料公司端交接

- [x] 核對 `frmReportGroupBasis`／Def Form／Designer、`wsRPT` Add／Edit／Delete／Load／Group Detail、`wsUSR.LoadUserSecurity(IssueState=2)`、`clsRPTBasis` 與 `clsBasis_UPD`；完成 Vue DEV 假資料主檔 CRUD／複製／多選刪除／使用者直接成員勾選與確認。
- [x] 更新 [RT101 規格與家用端 handoff](docs/modules/RPT/報表群組基本資料_RT101.md)、模組索引、清冊及家用端待辦。`tblUSRUserGroup` 重用既有可信 DDL；假資料僅存 localStorage。
- [x] 靜態檢閱 `git diff --check` 通過；未 build／test／browser。
- [ ] `tblRPTReportGroupBasis` Oracle MESTEST DDL／欄位 metadata 待桌機受保護 profile 可用後唯讀補查。此桌機沒有筆電 attachment 或 Oracle profile；未連 Oracle、未猜 CREATE SQL。
- [ ] 請針對尚未交付的 `ExeGroupControlPriv` 實作及其伺服器端對應，查明 RT101 查閱／新增／修改／刪除／成員更新各自的權限來源表、欄位、判斷條件、群組／角色繼承與登入使用者對應，並提供相關方法及 metadata；不重複交已核對的 Form／wsRPT／Core 群組 CRUD 及 `TBLUSRUSERGROUP` 來源。
- [ ] 請補 `AddUserAgentToGroup` 與相關移除／失效／代理同步方法的實際程式、涉及表及判斷條件：直接成員與代理列關係、代理生效期間、重複與跨群組保護，以及新增／刪除群組成員的交易邊界和失敗回滾行為；若 helper 不可取得，標明具體缺少的方法。無需提供業務資料或憑證。
- [x] WPI05 DLL 已找到並完成公司端 DEV／規格 handoff；RT103、RT104、RT301、RT302、RT303、RT304 也已完成。下一項依 RPT FunctionKey 順序接續 RT305「客戶產品作業站現況查詢」。公司端不連 PostgreSQL、不實作正式 API/schema、不部署。

## 公司端原生程式來源補件（家用端核對 2026-12-01）

- [x] WIPINV_CS 入庫作業 server source 搜尋：已在 `D:\TP-iMes\iMES_THEIL_TP\Customer\Production` 搜尋 `.cs`／`.vb`／`.aspx`／`.asmx`／`.cshtml`，在 `D:\iMES\CSiMES` 與 YMES `src/`、`web/` 搜尋相同 endpoint。只找到 `WP_INV_THEIL\WEBAPI.vb` client 的 endpoint strings，未找到 GetLotList／GetGoodDetail／GetBadDetail／Inbound controller、Service／Core、SQL 或 SAP transaction。`API_BASE_URL` 由 runtime `wsSYS` parameter 取得，source fallback localhost 不是部署證據；repo 沒有 server runtime host。詳見 [WIPINV_CS 規格](docs/modules/WIP/WIPINV_CS入庫作業.md)。目前沒有 MES table 證據，因此不查 Oracle DDL、不猜 CREATE SQL；待家用端取得實際 server repo／版本後續查。
- [x] WP213 併批處理_等級：已補 `BR_Manual_LotMerge_Bin`→`SHR_Merge_Inherit`／`SHR_Merge_Inherit_LoginState` 的呼叫與間接讀寫表、Form→Service→Core→`BRTransferLot` 分開呼叫和錯誤回傳路徑；來源、行號及服務端 Bin guard 缺口見 [WP213 規格](docs/modules/WIP/併批處理_等級.md)。2026-12-01 MESTEST `ALL_TAB_COLUMNS` 已確認 `FROMLOTSERIAL`／`TOLOTSERIAL` 均為 `VARCHAR2(55 BYTE)`，PostgreSQL CREATE-only 增 BYTE 長度參考檢查。`ExecuteSQLNoneQuery_UPD` 實作不在目前 checkout，無法確認交易／row-count／rollback；部署版來源與 transaction 仍需家用端按可恢復交易設計。
- [x] WPP07 Bump MAP 疊圖：已找到實際 `COM_WaferMAPLib.clsMergeMAPHandler` 與 `COM_FileAccessLib` FTP／SFTP provider，並追 Form 的參數、下載／解析／旋轉／binary merge／上傳確認及 Service/Core 狀態歷程更新呼叫鏈；來源路徑與例外邊界記於模組規格。`ExecuteSQLNoneQuery_UPD` 實作未在此 checkout 找到，DB transaction／row-count／rollback 仍未知；不因此阻擋交付，家用端依可恢復交易設計。公司端未連 CP File Service。

## 公司端 Oracle 原生結構補件清單（家用端核對 2026-12-01）

以下項目在歷史交接已記載缺可信來源，但尚缺可逐項執行的補件待辦。請先核對現有 reference 與來源版本，僅補缺少的同版 Oracle CREATE DDL、欄位型別／長度／NULL／default 與 PK／unique／index／FK／trigger metadata；可核實時提供 PostgreSQL CREATE-only。找不到時記錄搜尋範圍與結果，不推測結構；只交結構，不提交業務資料或憑證。公司端唯讀原生 Oracle，不連家用 PostgreSQL 或部署。

- [ ] IV206／IV211：`TBLINVMATERIALRETURNBASIS`、`TBLINVMATERIALRETURNDETAIL`、`TBLINVMATERIALRETURNCOMPONENT`。
- [ ] SC302／SC303：`TBLSPCMONTHRPTCODE`。
- [ ] SC201：`TBLWIPCONT_QCITEM`、`TBLWIPCONT_SAMPLECOMPONENT`、`TBLWIPCONT_DEFECTCODE`。
- [ ] SC108：`TBLSPCIQCFORMCOMPONENT`、`TBLSPCIQCFORMCOMPQCITEMMAP`、`TBLSPCIQCCOMPONENT`。
- [ ] SC105／SC106：`TBLSPCIPQCFORMQCITEMMAP`、`TBLSPCOQCFORM`；已有來源的 header／map 不重複交付。
- [ ] ES104／ES105、ES301／ES302：`TBLEMSVIOLATESTATUSCHANGE`、`TBLEMSVIOLATESTATUSLOG`、`TBLEMSACCVIOLATESTATUSCHANGE`、`TBLEMSACCVIOLATESTATUSLOG`、`TBLWIPCONT_ACCESSORY`；共用表以同版資料一次交付。
- [ ] WP614：`TBLOEMOMATERIALINBASIS_ERP`、`TBLERPRETHROWTICKET`。`TBLINVWIP_SCRAP` 已有 `database/reference/mestest_wip_wp201_additional_source_ddl.sql` 的 Oracle CREATE，先核對版本及 metadata，不重複索取已交付 DDL。
- [x] WP619／WP621／WP622／WP623 及 WP626–WP628 共用 metadata：`TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN`、`TBLINVFGDINBIN`、`TBLWIPGOODBINSTATE` 已於 2026-12-01 透過 PowerShell 5.1＋ODP.NET 唯讀取得 DDL／欄位／PK／索引／trigger metadata；CREATE-only 已備妥供家用端先核 live schema。
- [x] WPP05：`TBL_PWIPGOLDENMAPFILELOG` 的 MESTEST DDL／metadata／PostgreSQL CREATE-only 已補；State reference 已存在，不重複查。詳見 WPP05 規格與 `database/reference/mestest_wip_wpp05_golden_map_log_*`。
- [x] WPP06／WPP07 MAP 共用表：`TBL_PWIPGOLDENMAPFILESTATE`、`TBL_PWIPBUMPMAPFILESTATE`、`TBL_PWIPBUMPMAPMERGESTATE`、`TBL_PWIPBUMPMAPMERGELOG`、`TBL_PWIPBUMPMAPFILELOG`、`TBL_BSYSMAPTEMPLATEBASIS`、`TBL_BSYSMAPTEMPLATEDETAIL`、`TBL_BSYSMAPTEMPLATEDETAILB` 已於 2026-12-01 透過 PowerShell 5.1＋ODP.NET 唯讀取得 DDL／欄位／PK／索引／trigger metadata；8 表 PostgreSQL CREATE-only 已備妥，家用端先核 live schema。沒有查業務資料或執行 Oracle DDL／DML。

## 公司端 WP801 唯讀查詢及權限來源補件（2026-12-01）

- [x] 已沿桌機 `D:\iMES\CSiMES` Git `main` `02df645b` 追 `frmWP8DBasisFactory` → `wsWIP.Load8DBasisFactory` → `clsWIP.Load8DBasisFactory`。Core 基本條件 `QRSNo IS NOT NULL`；直接 QRSNo 參數與 QRSSummary 為 `%value%` 包含、QRSClass 為 IN、指定狀態／多數具名條件等號、日期端點含界，SQL 無排序；Form Grid 設 QRSNo 升冪。WinForms 實際送 generic `SearchFieldName/Value`，轉換 helper 實作未在 checkout，不能宣稱 Form 輸入的精確 operator／大小寫；版本及來源行號詳 [WP801 規格](docs/modules/WIP/廠內8D矯正單.md)。
- [x] 已追 `ExeGroupControlPriv`：空 `PrivFunNo` 時依 FormName 經 `wsSYS.LoadSystemFunction` 對應 `8D BASIS_FACTORY`，再用 `wsUSR.ChkUserFunctionControlPriv`、`wsSYS.LoadSYSFunctionControl`、`wsUSR.LoadUserFormUsableControl` 套用 WinForms 控制項權限。此為 UI gate；目前 `Load8DBasisFactory` Service／Core 沒看到明確 Function ACL 或 User／Department row-scope，ProjectDepartment／ProjectManager 僅為可選查詢值，不是強制資料範圍。
- [ ] 尚缺 generic query helper 實作、桌機 checkout 與部署產物的版本對照，以及服務端 host authentication／實際使用者控制權限設定與資料範圍政策。這些不能從目前原始碼 checkout 或 schema 推斷；不得讀取／提交業務資料列或憑證。公司端維持原生 Oracle 唯讀，不連家用 PostgreSQL 或 SSH。

## 公司端 WP208 共用拆批 helper 原生 DDL 補件（2026-11-30；2026-12-01 更新）

家用端以 PPK／SSH 唯讀確認復刻 PostgreSQL 中，WP208 的 27 張 Core 直接表均存在；`SHR_Split_Inherit` 本輪清單的 `TBLWIPSPLITCONTENT`、`TBLWIPSPLITCONTENT_COMPONENT`、`TBLWIPSUM_MATERIALSTATE`、`TBLWIPSMSTATELOG` 尚缺。此前 RT605／RT606 交接已列 SplitContent 主表及 Sum_MaterialState；本項追加 Component 子表並彙整 WP208 需要的證據。

- [ ] MESTEST 只讀 object probe 已確認四表均存在於 `MESTEST`：`TBLWIPSPLITCONTENT`、`TBLWIPSPLITCONTENT_COMPONENT`、`TBLWIPSUM_MATERIALSTATE`、`TBLWIPSMSTATELOG`。仍須使用可解密的本機受保護 profile，以 PowerShell 5.1／ODP.NET 取得前三表 `DBMS_METADATA.GET_DDL` 與欄位 default、BYTE／CHAR、constraints、indexes、triggers metadata，再提供 PostgreSQL CREATE-only。此輪後續 metadata 擷取因 DPAPI profile 無法解密而未完成；未查業務列、未執行 Oracle DDL／DML、未猜結構。
- [ ] `TBLWIPSMSTATELOG` 已有 `mestest_wip_wp916_metadata.txt` 與 dictionary 重建的 `mestest_wip_wp916_create.sql`（18 欄、目前 metadata 未列 PK，`LOTNO` 有非唯一 index）；仍須補原始 Oracle DDL、defaults、trigger 與完整鍵索引核證；文字欄 BYTE 語意已確認。不可重複提交未核對結構。
- [x] 公司端已沿來源 checkout `D:\iMES\CSiMES` `main` `02df645b` 追完 `SHR_Split_Inherit`、反向紀錄、單位換算、release-log 呼叫及提交批次；細節、分支及來源位置見 [WP208 規格](docs/modules/WIP/分批處理_元件.md)。`objReverse`／`objUnit` 源碼可讀；`objLotLog` 類別實作與 `ExecuteSQLNoneQuery_UPD` transaction executor 未在 checkout 找到。標準 WP208 不呼叫 `BRTransferLot`，Split 後須手動轉站。

## 公司端 WP301 設備上料 RawLog 原生 DDL 補件（2026-12-01，已完成）

2026-11-29 家用端完成 migration 0130 時，18 張直接相依中 `TBLINVWIPINVENTORY_RAWLOG` 是唯一尚缺可信 DDL 的表。2026-12-01 公司端已從 MESTEST 唯讀取得原生 DDL／metadata 並提供 CREATE-only reference；Raw Inventory Log 會影響設備上料／下料與庫存副作用，家用端仍需先核對 PostgreSQL live schema／encoding，再決定 migration 和 writer API。

- [x] 2026-12-01 使用本機受保護 Oracle profile、PowerShell 5.1 + ODP.NET 唯讀取得 `DBMS_METADATA.GET_DDL` 與 columns／constraints／indexes／triggers metadata；20 欄、複合 PK `(INVENTORYNO,MATERIALNO,MATERIALLOTNO,EVENTTIME)`、無 FK／trigger／default，8 個 VARCHAR2 均為 BYTE 語意。未讀業務資料列、未執行 Oracle DDL/DML。
- [x] 原始 DDL／完整 metadata／PostgreSQL CREATE-only 已放在 `database/reference/mestest_wip_wp301_rawlog_source_ddl.sql`、`mestest_wip_wp301_rawlog_metadata.txt`、`mestest_wip_wp301_rawlog_create.sql`；更新 [WP301](docs/modules/WIP/設備上料.md)、[IV212](docs/modules/INV/回溫回冰作業_IV212.md)、[RT612](docs/modules/RPT/膠類歷程資料查詢_RT612.md) 規格及家用端待辦。公司端未連 PostgreSQL、未 SSH、未在 Oracle 執行 DDL/DML。
- [x] 2026-11-30 attachment/profile 不存在的檢查是當日狀態快照；未從聊天或其他文件重建連線資料。之後使用重新設定的本機受保護 profile 完成唯讀查詢，沒有複製或提交含其他機密的 profile 檔。

## 公司端 WP301 唯讀 API 畫面接線（2026-11-30，已完成）

家用端已部署 WP301 登入保護唯讀 API a1。Web 頁面仍 fail-closed；以下 UI 工作可先使用 GET API，不需要 RawLog。RawLog DDL／metadata 已於 2026-12-01 交付；上料／下料／移序按鈕仍須維持停用，直到家用端完成 live schema 比對及正式 writer API。

- [x] 設備查找接到登入保護 GET，顯示 API 已篩選的 IssueState=2 且非 VIRTUAL 設備；支援輸入、查找、分頁及錯誤狀態。
- [x] 工單查找接到登入保護 GET，顯示 API 已篩選的 MOState 0／1／2／3／6 工單；支援輸入、查找、分頁及錯誤狀態。
- [x] 選設備後接設備現況及巢狀 Components GET；依 `hasMore` 翻頁，不按所選 MO 過濾現況以維持 NewType=1 語意。
- [x] 空集合與 API 400／401／404／409／503 留在正式畫面明確呈現；Production 不回退 DEV 假資料或 localStorage。
- [x] Production 可查詢並選設備／工單；Mount、Unmount、序號交換及批量輸入維持 disabled。更新 [WP301 規格](docs/modules/WIP/設備上料.md)與家用端待辦。
- [x] 靜態檢閱 `git diff --check` 通過；未執行 build／test／browser，也未直接連 PostgreSQL或驗收家用端 API。


## 公司端 WP601 原生包裝交易契約補件（2026-11-29）

家用端已依 MESTEST DDL 在正式 YMES 套用 migration 0129，建立缺少的 18 張 WP601 空來源表；既有 Relation 保留原結構與 SELECT-only 權限。正式網頁仍顯示 API 尚未接入，包裝操作維持停用。API／DML 權限及部署由家用端負責；公司端只需從 MES 原生來源補齊以下程式契約並提交 GitHub，不連家用 PostgreSQL、不 SSH、不修改正式資料庫。

- [x] 提交完整可用的 `wsWIP` PackConfig／packing rule／L1–L6／Detail／Relation／label printer Service/Core 方法，以及 `clsLot.ExePacking*` 原文、SQL、where/join、參數、序號 helper 與分支。摘錄及行號索引見 [WP601 原生交易契約補件](docs/modules/WIP/包裝作業_WP601原生交易契約補件.md)。
- [x] 分析掃 Lot/package、分批、CloseFlag 1/2、Delete、Combine/Unboxing 可見的跨表 SQL 與 helper 呼叫、錯誤碼、LotStamp 檢查及狀態副作用；標出 SQL executor 缺來源，未宣稱已知 transaction/rollback/partial commit。
- [x] 保存 `INVMOPackingCombineDismantle` 完整 Form／inline Designer 與 `ObjectFileHandler` 呼叫；核實 Combine=1、Unboxing=0、DismantleType 0/1/2、Service 先拆再 Combine、BR/Transfer side effects 及後續非同步 `TransferLot_Multi`。CodeSoft/BarTender 呼叫及 PrintID 回報也已摘錄；外掛文件見 [WP601 補件](docs/modules/WIP/包裝作業_WP601原生交易契約補件.md)。
- [x] 補列 WP629 的 Status=11、InventoryNo、Close/Combine/Delete/Unboxing 共用 Core 差異；LotNo→InventoryNo SQL 無排序且只讀第一列，多 Locator 選擇未定義。WP629 Form／Service 摘錄與來源限制已寫入 [WP629 規格](docs/modules/WIP/在製品庫包裝作業.md)。
- [x] 程式摘錄與來源檔名/行號、WP601/WP629 規格及家用端待辦已更新；credential-pattern scan 無匹配，未包含業務列或印表機私有值。
- [ ] 若要逐項證明 Legacy transaction、row-count 失敗與 rollback，仍缺真正 `ExecuteSQLNoneQuery_UPD/ChkRowCount` executor/helper 實作；桌機 checkout 的 `shared file/modKC.vb` 只有註解版。家用端若在新 API 明確實作原子交易，可依需求不再追 Legacy helper。
- [ ] `iMESLabelManager` wrapper 仍未在 `D:\iMES\CSiMES` checkout 找到；CodeSoft/BarTender spooler acknowledgement/retry 未核。標籤列印需用受控代理或保持 unsupported。

## 公司端 WP601 唯讀 API 畫面接線（2026-11-30）

家用端已在正式 ymes-api 部署登入保護的 WP601 唯讀 GET API；反向代理前綴為 `/YMES/API`。公司桌機已接上可由可信條件查詢的 Production 唯讀 UI；不載入 DEV localStorage、不呼叫任何寫入或列印端點。Pack Config／Label Printer 因 App 尚無可信 ComputerName 欄位而保持未接線。

- [x] Production 包裝清單已接 `GET /YMES/API/api/wip/packing-moline/packages`，以 `level` 加精確 MONo 或 PackingNo 查詢，每頁 50 筆；選列後讀 Detail、完整 L1–L6→LOT hierarchy 與分別以 `fromPackingNo`／`toPackingNo` 查得的雙向直接 Relation。後端要求至少一個精確 MONo／PackingNo，因此空條件時前端提示並不送請求。
- [x] 選取包裝後依伺服器回傳 MONo 讀工單 packing-rule，並讀產品及規則 accessories；選 Lot 查詢 `GET /YMES/API/api/wip/packing-moline/lots/{lotNo}/state`，顯示 OP、數量／單位、Status、BRNo、LotStamp。所有請求為登入 Cookie `GET`，使用 `no-store`，支援 loading、空結果與 400／401／404／409／503，不回退 DEV 資料。
- [ ] Pack Config／Label Printer endpoints 已部署，但尚未呼叫：`GET /YMES/API/api/wip/packing-moline/config?computerName={ComputerName}&pdLineNo={optional}&moNo={optional}` 及 `GET /YMES/API/api/wip/packing-moline/label-printers?computerName={ComputerName}&labelType={optional}` 都要求 `computerName`。App 目前沒有可信 ComputerName 登入／裝置欄位；須先由產品環境提供可信值，再接端點。不可用瀏覽器指紋、localStorage 或 DEV fixture 假造。
- [x] Production 隱藏 DEV 包裝工作區，只提供上述唯讀查詢；設定 Confirm、Pack／Close、Combine、Unboxing、Delete、列印及其他寫入流程均未開放，沒有呼叫 writer API 或 localStorage。
- [ ] 本次只做靜態檢閱與 `git diff --check`；未跑 build／test、未用 app-browser 驗證 Production UI／API 往返。接手者可在獲准的登入環境驗證正向／空結果和錯誤狀態；正式環境不可建立假包裝列。

## 公司端 WP913 生產批屬性調整 UI 接線（2026-11-30）

家用端已完成正式 PostgreSQL migration 0128，並已將 API-only release 部署至正式 `ymes-api`。正式反向代理前綴為 `/YMES/API`，API 與 Web 分開運作於同一 server。正式 app-browser 已確認匿名請求回 401、登入後批定義 lookup 回空清單、不存在批號回 404。保留原本 `/YMES/WIP/LotPropertyAdjust` DEV prototype 與 localStorage fixture，正式模式不得顯示假資料或假成功。Release／回復資訊見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。

- [x] Production 模式接上批資料、批屬性、元件清單及元件屬性的登入保護 GET；使用 `X-Page`、`X-Page-Size`、`X-Has-More` 翻頁，呈現 loading、空結果及 400／401／404／409／503。Production 不載入 DEV fixtures。
- [x] Production 僅提供唯讀查詢；不呼叫定義 lookup、POST／PUT／DELETE writer API。DEV preview 繼續提供假資料 CRUD，Production 不建立或修改資料。
- [ ] 正式模式的新增、修改、刪除分別呼叫 `POST`／`PUT`／`DELETE /YMES/API/api/wip/lot-property-adjust/properties`。PUT／DELETE 要送目前讀到的 `expectedValue`（包含 null）及必填 `reason`；顯示 409 舊值衝突並重新載入，不重送過期值。屬性值需符合 255 UTF-8 bytes 上限。
- [ ] 正式 writer UI 尚未接線；`tblsyscomponentproperty` 目前為空，未完成原生 `IssueState`／排序核對與正式定義資料同步前，不可用 DEV fixture fallback。
- [x] 依原生 `frmLotPropertyAdjustValue`、`wsSYS.LoadLotProperty`／`LoadComponentProperty`、`clsSYSEng` 與 `frmCOMSearch` 核實定義 lookup：Form 送 `TableType=0`；Service 未收到時預設 `IssueState=2`；Core 條件為 `PropertyNo IS NOT NULL AND IssueState=2 AND TableType=0`，無 ORDER BY；畫面搜尋是不分大小寫地在 PropertyNo／PropertyName 可見欄位做本機子字串搜尋。來源位置與行號已記入 [WP913 模組文件](docs/modules/WIP/生產批屬性調整.md)。未讀取定義／業務資料。
- [ ] `tblsyscomponentproperty` 正式表仍空；如何將核准的 MESTEST 定義同步至正式環境，尚無可信來源或交付流程。不可用 DEV fixtures 補值；Production definition lookup／writer UI 保持未接。
- [x] `git diff --check` 靜態檢閱通過；未執行 build／test／app-browser。Production UI/API 往返驗收仍待登入操作時機，不在正式庫造假資料。

## 2026-11-30 RT310 包裝拆並箱歷程查詢公司端交接

- [x] 依 `frmRPT_MOPackingCombineDismantle`／inline Designer、`wsRPT.LoadMOPackingCombineDismantle`、`clsReport.LoadMOPackingCombineDismantle` 完成 `/YMES/RPT/MoPackingCombineDismantleReport` DEV 假資料篩選與 16 欄 Grid。
- [x] 模擬 From／To PackNo 前綴、MONo 精確、EventAction、可選含界 Process Date、查詢結果 CreateDate 升冪與 Close；記錄空條件會使舊 Core 讀全表、SQL 字串拼接、缺分頁／row cap／穩定 tie-breaker。
- [x] 更新 [RT310 規格與家用端 handoff](docs/modules/RPT/包裝拆並箱歷程查詢_RT310.md)、[索引](docs/MODULE_REPLICATION_SPEC_INDEX.md)、[清冊](docs/MES_MENU_FUNCTION_INVENTORY.md)、[桌電交接](docs/CODEX_HANDOFF_OFFICEPC.md) 與[家用端待辦](todolist_homepc.md)。沿用 WP601 的 `TBLINVPACKMERGELOG` MESTEST DDL／metadata，未新查 Oracle 或猜 CREATE。
- [x] 家用端已核正式 `YMES.tblinvpackmergelog` 欄位／型別／ACL，並以 migration 0137 只授 `ymes_app` SELECT；無 PK／UK／index，所以 API 不做分頁，單次最多 500 列，超限回 409。
- [x] 家用端已完成並部署登入保護 `GET /YMES/API/api/reports/packing-combine-dismantle-logs?fromPackNo=&toPackNo=&moNo=&eventAction=&startDate=&endDate=`；使用字面前綴、MONo／Action 精確比對、雙端含界且最多 31 日日期範圍，無條件回 400。正式 readiness=200、匿名 endpoint=401、Demo session sentinel 回空集合；13 項隔離 QA 通過。原始 API contract、部署 image／回復點和驗收見 [RT310 規格](docs/modules/RPT/包裝拆並箱歷程查詢_RT310.md)及 [部署設定檔](DEPLOYMENT_PROFILES.md)。
- [x] Production 模式把 `/YMES/RPT/MoPackingCombineDismantleReport` 接到 `GET /YMES/API/api/reports/packing-combine-dismantle-logs`；From／To PackNo 使用字面前綴、MONo 精確比對、Action 代碼精確值、日期兩端含界，保留 16 欄結果與 ProcessDate 升冪。DEV fixture 僅在明確 DEV preview 顯示，正式頁不 fallback。
- [x] UI 提供 loading、空結果、400／401／409／503 狀態；409 提示縮小條件。API 無 paging 且最多回傳 500 筆，不展示部分結果。Action／PackType 顯示原始代碼，未自創 ValueList label。
- [x] 靜態檢閱 `git diff --check` 通過；未執行 build／test／app-browser，Production 往返驗收仍待後續在登入環境操作。
- [ ] 從正式 ValueList／語系資源核實 EventAction、FromPackType、ToPackType 的顯示文字後再加 label。
- [ ] 家用端 API 目前使用一般登入 cookie；本專案尚無 RT310 FunctionKey claim，Production 頁勿宣稱已完成個別 FunctionKey 授權。
- [ ] WIP 仍最高優先；目前 WPI05 缺 Form／Service／Core，沒有其他可核對 WIP 功能時，接續清冊下一個缺頁；公司端不連家用 PostgreSQL、不做 SSH／部署。RT310 Production app-browser 驗收待有登入操作時機時完成，不建立正式測試資料。

## 2026-11-28 RT801 生產批作業站製程特性值調整記錄公司端交接

- [x] 依 `frmCont_Attrib_AdjustLogQuery`／Designer、`wsWIP.LoadLotLog_ReportJoinLotBasis`／`LoadCont_Attrib_AdjustLog`、`clsWIP` 對應 Core 完成 `/YMES/RPT/ContAttribAdjustLogQuery` DEV 假資料查詢、報工列選取、Detail 與 Lot／Component 分頁。
- [x] 更新 [RT801 規格與家用端 handoff](docs/modules/RPT/生產批作業站製程特性值調整記錄_RT801.md)、[索引](docs/MODULE_REPLICATION_SPEC_INDEX.md)、[選單追蹤](docs/MES_MENU_FUNCTION_INVENTORY.md) 與[桌電交接](docs/CODEX_HANDOFF_OFFICEPC.md)。異動歷程表 metadata／CREATE-only 已沿用 WP912 的 MESTEST reference；本次未連 Oracle、未重複產 DDL。
- [x] 記錄 LotNo 必填且等號查詢，報工歷程固定 `Status=1`／`StartTime` 升冪；明細以 LogGroupSerial 查詢、按 ComponentNo 分組並各自排序。DEV 僅操作 fixture，未呼叫 Service／資料庫／正式 API。
- [x] 家用端已核正式五張來源表與 `ymes_app` SELECT，完成登入保護的 RT801 唯讀 API 並正式 API-only 部署；readiness 200、匿名 401，app-browser 完成輸入防呆與 sentinel empty／404 查詢。LotNo 精確查詢、Status=1、LogGroupSerial 所屬檢查、批／元件明細、空 ComponentNo 正規化、分頁及錯誤狀態均由 API 控制。API contract 見 [RT801 模組文件](docs/modules/RPT/生產批作業站製程特性值調整記錄_RT801.md)。
- [x] Production 頁接上登入 Cookie／GET 報工與批／元件明細 API；LotNo trim／大寫，使用 `X-Page`、`X-Page-Size`、`X-Has-More` 翻頁；選取報工列後才載入明細，kind 切換重新查詢。顯示 loading、空結果及 400／401／404／409／503；Production 不回退 DEV fixture，也沒有寫入操作。
- [x] 靜態檢閱 `git diff --check` 通過；未執行 build／test／app-browser。Production 往返 UI 驗收仍待可用登入操作時機。
- [ ] Production UI 接線後用 app-browser 驗證列表、Detail、分頁與錯誤狀態。正式資料沒有可安全用於正向查詢的授權 Lot 時，只驗空查詢、401、sentinel 404，不建立測試業務列。
- API 目前依專案既定方向只要求登入；尚無 per-user FunctionKey claim／授權層，不能宣稱個人 RT801 ACL 已完成。WIP 仍最高優先；WPI05 來源缺失且沒有其他可核對 WIP 功能時，繼續清冊下一項。

## 2026-11-28 RT906 指標樹歷史資料查詢公司端交接

- [x] 依 `frmKPITreeLog`／Designer、`wsRPT.LoadEKBKPILog`、`clsRPTBasis.ShowEKBKPILog` 及 TargetType ValueList 完成 `/YMES/RPT/KpiTreeLog` DEV 假資料查詢和 12 欄 Grid；精確樹名稱／時間條件與空結果、防呆可模擬。
- [x] 更新 [RT906 規格與家用端 handoff](docs/modules/RPT/指標樹歷史資料查詢_RT906.md)、[規格索引](docs/MODULE_REPLICATION_SPEC_INDEX.md) 與 [公司端交接](docs/CODEX_HANDOFF_OFFICEPC.md)。`tblEKBKPILog` Oracle source DDL／metadata 未找到；桌機受保護 profile 不存在，未查 Oracle／猜 CREATE。
- [x] 記錄 Core 等號樹名及嚴格 `CreateDate > Start`／`< End`；無條件可全表查詢、無分頁／排序／上限。DEV 僅用 fixture，未連資料庫或呼叫 Service。
- [ ] 家用端先核 live schema／權限，再做登入／FunctionKey 保護、必要條件、日期跨度／row cap、參數化、穩定排序與分頁的唯讀 API。公司端未實作正式 API／schema、未 build／test／browser。
- [ ] WIP 維持全案優先；WPI05 仍缺來源期間，若無其他可核對 WIP 項目則繼續下一個可做選單功能。

## 2026-11-28 RT905 指標樹查詢公司端交接

- [x] 依 `frmKPITreeQuery`／inline Designer、`frmShowTreeQuery`、`wsRPT` query／tolerance／log、`clsRPTBasis` 和 Report Engine 呼叫完成 `/YMES/RPT/KpiTreeQuery` DEV 假資料查詢、FreezeState=0 清單、唯讀樹圖、容忍值著色、KPI detail、CSV 匯出及本頁 log 模擬。
- [x] 更新 [RT905 規格與家用端 handoff](docs/modules/RPT/指標樹查詢_RT905.md)、[索引](docs/MODULE_REPLICATION_SPEC_INDEX.md) 與 [桌電交接](docs/CODEX_HANDOFF_OFFICEPC.md)。ActualValueScript 未執行，DEV log 未呼叫 `wsRPT.AddEKBKPILog`；CSV 是 XLSX 的預覽簡化。五張直接表的 Oracle source DDL／metadata 未在 repo，桌機 protected Oracle profile 不存在。
- [x] 記錄 Core detail 查詢 KPIType 參數未套用、Tolerance Service 未解析 KPINo；FreezeState 在舊 Form client-side 篩選；KPI log 查詢日期使用 `>`／`<` 且無排序／分頁／必要查詢條件限制。
- [ ] 家用端先核 live schema／權限；依可信 DDL 實作限 FreezeState=0 的必要條件查詢、穩定排序／paging，以及不可由 browser 任選任意 SQL 的 Report Engine／log API。RT905 未新增任何 schema／正式 API。
- [ ] WIP 維持優先；WPI05 是目前缺少原始 Form／Service／Core 的唯一 WIP 選單項，若期間仍沒有可核對 WIP 來源，接續下一個可做選單功能。

## 2026-11-28 RT904 指標樹基本資料設定公司端交接

- [x] 依 `frmKPITreeBasis`／Designer、Basis Def／Draw、KPI／Description Def、Report lookup、`wsRPT`、`clsRPTBasis`、`clsBasis_UPD` 完成 `/YMES/RPT/KpiTreeBasis` DEV 假資料與互動；主檔查詢、Add／Edit／Copy／Delete、Freeze／Unfreeze、樹節點與 KPI／容忍值／說明控制項皆只在本頁記憶體模擬。
- [x] 更新 [RT904 規格與家用端 handoff](docs/modules/RPT/指標樹基本資料設定_RT904.md)、[規格索引](docs/MODULE_REPLICATION_SPEC_INDEX.md) 與 [桌電交接](docs/CODEX_HANDOFF_OFFICEPC.md)。直接使用的五張 EKB 表 source DDL／metadata 未在 repo；桌機 protected Oracle profile 不存在，未連 Oracle／猜 CREATE-only。
- [x] 記錄來源風險：`GetXML_CLOB` 參數未由 Service 傳到 Core、false branch select 欄位不符、逐筆 Delete 可能部分成功、多表 detail Save 的交易範圍未確認。DEV Add 的 FreezeState=1 僅方便操作，不代表正式 DB default；Copy 會保留來源狀態。
- [ ] 家用端先核 live schema／migration 及正式 DDL，再依 RT904 模組文件決定 keys／欄位／交易並實作參數化、DataStamp CAS、原子 Save／Copy／Delete API。未確認 ActualValueScript 執行環境與授權前不得提供任意 SQL 執行 API。
- [ ] 公司端未連 YMES PostgreSQL、未實作正式 API／schema、未 build／test／browser；WIP 仍優先，WPI05 是目前缺 Form／Service／Core 的唯一 WIP 選單功能。無可核對的 WIP 來源期間，接續下一個可用功能。

## HOME WP304 設備耗品歷程唯讀 API handoff（2026-11-28）

- [x] 家用端依可信 MESTEST source 建立 0101／0102 空表及 0103 YMES-only 設備查找索引；三表均 0 列，沒有匯入業務資料。0104 已正式授予 Status CRUD 及 Log SELECT／INSERT；Log UPDATE／DELETE 與 Basis DML 未授予。
- [x] 家用端提供登入保護唯讀 API：`GET /api/wip/equipment-consume-status-logs`、`/lookups/equipment`、`/lookups/consumables`。歷程至少要 EquipmentNo、ConsumeNo 其一或完整 StartTime+EndTime；Start／End 含界、固定排序，預設每頁 50、上限 100。回 JSON array 與 `X-Page`／`X-Page-Size`／`X-Has-More`。Lookup 分頁每頁最多 100。詳細欄位、錯誤與日期規格見 [WP304 模組 MD](docs/modules/WIP/設備耗品歷程.md)。
- [x] 2026-11-30 `/YMES/WIP/EquipmentConsumeStatusLog` Production mode 已接歷程及兩支 lookup GET；保留 DEV localStorage mock，正式模式不讀 localStorage／fixture。設備 lookup 由 API 限 IssueState=2 且排除 Chamber；耗品 lookup 列出全部 Equipment Type，不隨已選設備縮小。
- [x] 支援 page/pageSize 與 `X-Page`／`X-Page-Size`／`X-Has-More` headers 翻頁；呈現 loading、空結果、條件驗證、400／401／503 與 Close。API Base URL 由 App 注入；正式請求採登入 Cookie、GET 與 no-store。
- [x] 家用端已部署 WP304 API；Production app-browser 日期範圍查詢回 `[]`。正式 Log／Consume Basis 無資料，沒有造正式測試列。
- [x] 公司端 Production UI 已接 API 並保留 DEV mock；[WP304 規格](docs/modules/WIP/設備耗品歷程.md) 已記錄接線內容。
- [ ] 正式來源資料同步到位且登入操作時機可用後，再用 app-browser 做歷程與 lookup 正向查詢。本次未 build／test／browser，未連 PostgreSQL。

## 公司端 WP305 設備線上點檢 Production 唯讀 UI 接線（2026-11-30）

家用端 WP305 a2 已部署登入保護 GET／獨立點檢 POST。公司端只接唯讀 GET，沒有實作或驗收家用端 API；不連 YMES PostgreSQL。API 的 Check-in 與 NG+`UnValidAction` 目前明確拒絕寫入，原因是 `clsLot.SHR_COEquipment` 完整來源與交易邊界仍缺。

- [x] Production 使用獨立 `WipEquipmentOnlineQcReadOnly.vue`，接 EquipmentType／Equipment lookup、Wait／Re QC candidates、QC List GET；設備 lookup 支援 page/pageSize 與 response headers。
- [x] DEV 完整點檢假資料頁 `WipEquipmentOnlineQc.vue` 保留；Production 不讀 localStorage／fixture，Confirm 與 POST 維持 disabled，不新增點檢 Log 或更新 Task。
- [x] 顯示 loading、空結果、查詢條件、400／401／404／409／413／503 及 Close；更新 [WP305 規格](docs/modules/WIP/設備線上點檢.md)、索引、清冊及家用端 TODO。
- [ ] 正式設備／候檢資料目前為空，待同步與登入操作時機可用後再 app-browser 正向查詢。本次只做靜態檢閱／`git diff --check`，未 build／test／browser、未呼叫 API。
- [ ] Production 獨立點檢 POST／部分存檔 UI 未接；由家用端 API handoff 繼續決定何時由哪一端整合，不在公司端呼叫正式寫入 API。
- [ ] 家用端已在隔離合成資料重現 POST 與設備停用、點檢設定／規格更新、設備上機交錯的競態；parent row-lock 原型僅在其他 writer 配合父鍵鎖時有效，未配合的上機新增仍可穿越。請只查公司端原生 MES source／已交 excerpt，不連 YMES PostgreSQL、不執行 Oracle 寫入：盤點 `TBLEQPEQUIPMENTBASIS`、`TBLEQPQCLISTBASIS`／`DETAIL`／`SETUP`、`TBLWIPTEMP_EQUIPMENT`、`TBLWIPEQPQCTASK` 的新增／修改／刪除入口，包括 WinForms→Service→Core、排程／同步器及可見 stored procedure／trigger；列具體程式路徑、方法、各表操作、設備／QCList／Task 原鍵、缺列新增的鎖定方式、鎖與交易取得順序、提交／回滾邊界。若無法取得來源，明列未查範圍，不要推定不存在 writer。
- [ ] 請特別追設備上機／下機、點檢設定與明細維護、Task 建立／狀態變更是否會跨設備／多點檢表操作，以及相同設備或 QCList 編號大小寫、前後空白、NULL／空字串的比較規則；確認 `clsLot.SHR_COEquipment` 及相關 helper 的完整副作用與原子交易。請提供去識別化合成競態案例與預期結果；現有 WP305 畫面、DDL、單次存檔摘要不需重交，不需真實業務資料或憑證。
- [ ] 家用端可見 writer 在 `src/YMes.Api/MasterData/Data/PostgresEquipmentRepository.cs` 的設備／Chamber Create、Update、Approve、DeleteOrRetire／DeleteChamber，及 `src/YMes.Api/Wip/Wp305EquipmentOnlineQcRepository.cs` 的 Task／Log／Detail 寫入；QC217、PD206 對設備的讀鎖亦須納入未來鎖序。其他外部 writer 與共同鎖序尚未確認；只在 WP305 加鎖或單靠 advisory lock 不構成已完成保護。公司端不需修改或部署家用 API。

## HOME WP303 設備耗品現況 API handoff（2026-11-28）

- [x] 家用端已完成 0101／0102 空表與 0104 正式最小權限授權；Status／Log／Basis 仍各 0 列。參見 [WP303 模組 MD](docs/modules/WIP/設備耗品現況.md)。
- [x] 家用端已完成登入保護列表／lookup／Add／Edit／atomic bulk-delete／Reset API；隔離 PostgreSQL + app-browser HTTP 流程驗收 12 組通過。正式 API 已部署，Production app-browser 清單與設備 lookup 均回 `[]`；沒有寫入測試列。
- [x] 公司端已接 Production 唯讀 UI：`GET /api/wip/equipment-consume-status` 清單、`/lookups/equipment` 設備及 `/lookups/consumables?equipmentNo=...` 耗品定義；清單帶 `X-Page`／`X-Page-Size`／`X-Has-More`／`X-Total-Count`，lookup 支援 page headers。
- [x] DEV localStorage fixture 與既有操作流程保留。Production 使用獨立 `WipEquipmentConsumeStatusReadOnly.vue`，只呼叫 GET、不讀假資料；新增、編輯、複製、刪除及 ConsumReset disabled。正式 API 沒有功能細粒度 claim；不得臆造 FunctionKey 權限。
- [ ] Production CRUD／ConsumReset writer UI 尚未接。POST 新增、PUT `/item`、POST `/delete`、POST `/reset` 由家用端負責 Production writer 整合；編輯／刪除／重置須符合 CAS，Reset 不送 AccQty／AccPeriod。公司端不呼叫正式寫入 API。

## HOME WP306 設備點檢歷程唯讀 API handoff（2026-11-27）

- [x] 家用端已套用 migration 0100，建立 WP305/MESTEST source 的空表 `TBLWIPEQPQCLISTLOG`／`TBLWIPEQPQCLISTDETAIL`；`ymes_app` 只有 SELECT，兩表 0 列。兩個 YMES-only 查詢索引不是 Oracle source index。無需公司端建立 DDL／連 PostgreSQL。
- [x] 家用端 API：登入保護 `GET /api/wip/equipment-qc-list-logs` 支援精確 `equipmentNo` 或完整 `startDate`+`endDate`；日期 Start／End 含界。每頁預設／上限 100，Header 依 `QCListSerial` 升冪，回傳 JSON array 及 `X-Page`／`X-Page-Size`／`X-Has-More`。Detail 為 `GET /api/wip/equipment-qc-list-logs/{qcListSerial}/details`，先確認 Header 再回該單全部 Detail，依 `QCOrder`／`QCItem` 排序。欄位與錯誤 contract 見 [WP306 模組規格](docs/modules/WIP/設備點檢歷程.md)。
- [x] WP306 API 已隨 `wp303-wp304-api-20261128-a1` image 部署；Demo session 完整日期範圍查詢回 `[]`，正式表無資料，未建立假點檢列。
- [x] Production `/YMES/WIP/EquipmentQcListLog` 已接登入保護 Header／Detail GET；DEV localStorage mock 保留，正式頁不 fallback 到範例或 localStorage 資料。精確 EquipmentNo 與 Start／End 可各自勾選；未輸入設備時要求完整起迄日期，時間以台北時區含界傳送。
- [x] 已接 100 筆分頁及 `X-Page`／`X-Has-More`、保留輸入條件；Header 欄位依 WinForms 顯示，選 Header 後讀該 Serial 全部 Detail，D01–D10 依最大 InputDataCount 顯示。空結果、載入、400／401／404／503 和 Close 已接線。
- [x] WP305 正式寫入 API／細粒度授權尚未就緒；Production `Edit` 保持停用，未呼叫 DEV provider 或假資料。正式表無正向資料，不建立測試列。
- [ ] 靜態檢閱與 `git diff --check` 通過；未執行 build／test／app-browser。待獲准登入操作及資料同步後，再驗收 Production 篩選、翻頁、單頭／明細、錯誤、空結果與 Close。
- [ ] FunctionKey／廠區細粒度權限尚未有可信 server claim；目前家用 API 只有一般登入保護。不要把登入保護描述為已完成細粒度授權。

## HOME WP307 區域作業人員唯讀 API handoff（2026-11-27）

- [x] 家用端已在 migration 0098 建立 `TBLSMDAREASHIFT`、`TBLSMDAREAOPERATOR`、`TBLWIPAREAOPERATORSTATE`、`TBLWIPAREAOPERATORLOG` 四張來源空表；`TBLUSRSHIFTBASIS` 補 SELECT。0099 新增兩個明確標為 YMES-only 的非唯一查詢索引，不增來源 PK／unique。四表皆 0 列、`ymes_app` 無 DML 權限。詳 [WP307 模組紀錄](docs/modules/WIP/設備狀態監控_區域.md) 與 `docs/DATABASE_CONNECTION.md`。
- [x] 家用端 API 已提供登入保護唯讀 `eligible`、`filter-options`、`current`、`history`。Current/History 回傳原始陣列，分頁透過 `page`／`pageSize`（預設 1／100、上限 100）及 `X-Page`／`X-Page-Size`／`X-Has-More` response headers。查詢範圍固定 route Area/Department，勿從 browser 提供任意 area ownership。
- [x] WP307 filter-options API 已隨 API-only image 部署；對合成不存在 AreaNo 的唯讀查詢回 404「找不到已核准的區域」，未讀取人員資料。
- [x] `AreaShowMaster.vue` Production 分流至獨立唯讀 view；Base Area／layout 使用登入 Cookie GET，DEV localStorage 預覽保留。State／History 讀 `filter-options` 與 Current／History；eligible 未呼叫（僅供停用中的登入流程），並依 IMESTECH 顯示條件限制入口。
- [x] State／History Query、Shift／User 選項、空結果／錯誤／載入、API `page`／`pageSize` 與 `X-Page`／`X-Has-More` 前後頁已接線。WinForms Core History 結束條件為含界；UI 以秒精度加一秒轉成 API 的結束不含界篩選。詳 [WP307 規格](docs/modules/WIP/設備狀態監控_區域.md)。
- [x] SMD layout API 沒有 AddFlow 座標／尺寸／顏色欄位，Production 以唯讀 relation table 顯示包含關係；畫布空間布局是明確簡化，未推算位置。只做靜態檢閱與 `git diff --check`，未 build／test／app-browser。
- [ ] 待有效正式 Area／Shift／User 資料同步及登入時機，以 app-browser 驗證 Base Area、layout、空結果、State／History 篩選、分頁和錯誤。不可造正式測試資料。
- [ ] 家用端目前沒有 WP307 Function ACL／IMESTECH enterprise server claim，也未開 Login/Logout POST；維持正式 Login／Logout disabled，不寫 DEV 狀態到 API。待家用端提供可信 gate／command 後才接新增操作。
- [x] WP307 唯讀 API 已隨 `wp303-wp304-api-20261128-a1` image 部署；Demo session 對合成不存在 AreaNo 的 filter-options 回 404「找不到已核准的區域」，未查詢人員資料。

## 2026-11-30 RT413 設備 MTTR 月報 Production UI 接線

- [x] 正式模式的 `/YMES/RPT/EqpMttrSummaryByMonth` 已接登入保護的 `GET /api/reports/equipment-mttr-summary/monthly`；DEV 假資料預覽保留，正式模式不 fallback 到合成資料。
- [x] `startMonth`／`endMonth` 使用 `yyyy-MM`；主設備送 `scope=main` 與 Area／Equipment Type／Equipment No 篩選，Chamber 送 `scope=chamber`、父設備／Chamber 設備條件。表格呈現 `months[]` 的故障次數、MTTR／MTBF／Availability；Availability ratio 乘 100 顯示百分比，空值以破折號呈現並讓趨勢線中斷。
- [x] 已加入載入、空結果、400／401／404／409／413／503 錯誤狀態，不傳 `AdditionalXml`。正式有效月份查詢目前回 503：復刻 DB 缺唯一 EQP Break Down／BreakDown 設定；不可用猜測狀態碼或測試資料繞過。
- [ ] Production app-browser 往返驗收待有登入操作時機；本次未執行 build／test／browser。正式故障狀態／歷程資料不足，不建立或修改正式資料。

## 2026-11-27 RT601／RT602 家用端 API handoff

- [ ] 請補交 `clsLot.LoadCont_Material_JoinLog` 的原始方法／SQL 片段及所呼叫 helper，特別是 Lot／Material／Product 三種查詢的完整 JOIN 條件與 JOIN 類型、物料／產品／OP lookup 缺列時的行為、RT602 EventTime 欄位來源、ProductNo 模式的實際來源欄位，以及 MaterialLot join 重複時的原生列身份。家用端目前只有摘要規格，正式 PostgreSQL 的來源表皆為空，無法作正向比對。
- [ ] 請唯讀交付 WP201 `TBLWIPCONT_MATERIAL` 的兩個非唯一 index 完整 DDL／欄位順序；現有 source DDL 只有 index count，沒有 index definition。不要連家用端 PostgreSQL 或修改正式 Oracle。
- [ ] 若可提供，附上不含機敏值的原生查詢結果欄位順序／空資料行為；ProductNo 等號／`%` 的正式篩選口徑需以 Legacy Core 為準。完成後放入對應 `database/reference`／模組 Markdown，讓家用端接續唯讀 API。

## 2026-11-27 RT607 預計完工查詢

- [x] 直接核對 inline Form／Designer frmPlanFinishTime_byLot、wsWIP.LoadPlanFinishTime_byLot、clsLot.LoadPlanFinishTime_byLot 與 LoadRunCardData；完成 /YMES/RPT/PlanFinishTimeByLot DEV Lot 查詢、Lot header、九欄 Run Card、工時比例與累計估算、未知 Lot 錯誤及排序。詳 [RT607 規格與家用端 API handoff](docs/modules/RPT/預計完工查詢_RT607.md)。
- [x] WIP Lot／LotProcess、PRS Node／Process、OP Basis、PRD Module／ProductProcess／OP Description／RunTimeSetup／OPArea、WIP LotOPArea 的可信 MESTEST source DDL 均已在 repo references；本次未新查 Oracle，未新增 CREATE-only SQL。
- [x] 記錄 Core runtime setup lookup 未帶 AreaNo（source DDL 中為必填欄位），且找不到工時設定會保留空值、跳過累計時間，後續 ETA 可能低估；家用端需用正式資料決定處理語意。
- [ ] 請補充 `clsLot.LoadRunCardData` 及其實際呼叫的 route helper 來源位置與關鍵程式規則：PASS 節點展開、分岔如何處理、Node／OP group 對應、Process／Module 順序與 OPReference 的取得方式。只提供已在規格中的概述仍不足以安全重建正式 Run Card；家用端不可猜。
- [x] 家用端已建立七張缺少的正式 PostgreSQL 空表並授予唯讀；正式 14 張依賴表皆無同步資料。家用端依來源與資料就緒後續作 RT607 API；公司端未連 PostgreSQL、未做正式 API/schema。

## 2026-11-27 使用者優先順序：WIP 在製品管理

- [x] 已將 WIP 排在其他尚未開始模組之前，並完成清冊／Vue route 差異盤點。WP803 正式 API UI 接線已完成。
- [x] 家用端已在最新 main worktree 以 app-browser 驗收 WP803 DEV 假資料的查詢、D1 lookup、編輯、防呆、直接／送簽模擬與 WP802 唯讀返回；不寫正式 PostgreSQL。
- [x] 家用端已於 2026-11-28 部署 WP803 正式 Web 並以 Demo/app-browser 驗收主選單路徑、空條件／不存在 QRSNo 查詢、日期防呆與返回主選單。正式 8D 表無可用列，故選列後 WP802 明細與編輯無法正向驗收；Approve 仍停用並等待 Issue Job／callback 來源。公司端只需在本機需要時重跑 DEV 驗收，不連 PostgreSQL、不做 SSH／部署。
- [x] WIPINV_CS「入庫作業」已核對 THEIL Form／Designer／WinForms API client，完成 DEV 假資料畫面與逐筆入庫互動、規格及家用端 handoff；未找到 server Service/Core，未猜資料表 DDL。
- [x] 依使用者最新指示，WIP 在製品管理優先於其他尚未開始的模組。清冊與 Vue route 差異覆核後，除 WPI05 外，其餘 WIP 選單功能已有對應；WP804 已完成。
- [x] WIP 在製品管理維持全案最高優先序。WPI05 已依 WinForms／Service／Core DLL IL 完成公司端 DEV／規格 handoff；直接原始碼及可信 Oracle DDL 缺口已記錄。WIP 清冊的公司端 DEV／規格工作目前已完成；家用端待辦中可執行的 WIP schema／API／migration／整合／驗收工作仍由家用端處理。

## 2026-11-27 WP106 使用者登入（上工）資訊來源補件

- [ ] 請提供 `wsWIP_OperatorState.cs::ExecuteClockOut`、`clsOperatorState.ExecuteClockOut` 與 `funSHR_CO_EMP_ClockOut` 的原始程式／SQL 片段：SID 產生方式，`WorkTime`／`RealWorkTime`／`StdWorkTime`／`ExceptionTime`／`Qty`／`EventTime` 計算與寫入，逐筆 transaction／例外處理與回傳值，以及多人加工時 `TBLWIPLOTLOGINSTATE` 的更新條件和反向紀錄副作用。
- [ ] 請提供 `wsOP.LoadOPBasis`、`wsSMD.LoadAreaBasis`、`wsEQP.LoadEquipmentBasis` 的來源程式／SQL 片段，包含實際回傳欄位、有效狀態篩選、權限條件與多選語意。供家用端核實後實作唯讀 lookup 及逐筆 SignOut；不需公司端連 YMES PostgreSQL、執行 DDL／DML 或部署。

## 2026-11-28 RT612 膠類歷程資料查詢

- [x] 核對 frmGumLogQuery／Designer、wsSMD.LoadInventoryBasis／wsSYS.LoadParameter／wsINV.LoadWIPInventory_RawLog 與 clsInventory.LoadWIPInventory_RawLog；完成 /YMES/RPT/GumLogQuery DEV 庫房／材料假 lookup、查詢條件、分組 parent＋TIME child 展開。詳 [RT612 規格與家用端 API handoff](docs/modules/RPT/膠類歷程資料查詢_RT612.md)。
- [x] 來源差異與風險已記錄：Query 可不設條件、Core SQL 串接且無排序／分頁；From／End 只傳日期，結束值為午夜。RawLog MESTEST source DDL／metadata 已於 2026-12-01 唯讀補查；回溫／回冰 private helpers 沒有 UI event 呼叫，不屬於本查詢操作。
- [ ] 請從可讀的原生 `ValueListProvider`／資源／設定來源查核 `GumTypeStatus` 的實際代碼、顯示文字與空值行為，並查核 `GumMaterialType` 參數來源、解析規則及其如何限制 Material lookup；記錄來源檔與行號，勿以 DEV 假資料或猜測補值。若來源不可見，記錄缺失範圍，不需提供業務資料或憑證。
- [ ] 請核對 RT612（`GUM LOG QUERY`）的原生功能／群組權限及庫房、材料等資料可見範圍：追蹤 Form 呼叫的權限檢查、FunctionNo／FunctionKey 與 group／user 關聯、拒絕時行為；提供可見程式／設定的路徑、行號與判斷契約。若只能確認選單權限、找不到 server 或資料範圍權限，請明確註明，不要提供使用者或群組資料。
- [ ] 請追查原生 `TBLINVWIPINVENTORY_RAWLOG` 的寫入來源及與 RT612 查詢的資料流：涉及的 Service／Core writer、觸發事件、何時寫入、成功／失敗或交易邊界可見處，以及是否存在同步／匯入程序；記錄可見路徑與行號，無法證實的環節明確標示。這項只需來源契約，不索取歷程列、連線資訊或憑證；已交付的 RawLog DDL／metadata 不需重交。
- [ ] 家用端核 YMES live schema／同步與正向資料；讀 API 加 RT612 ACL、至少一項查詢條件、參數化、日期跨度與 row/page 上限、parent 穩定排序及 child EventTime 降冪排序。公司端不連 PostgreSQL、不做正式 API/schema、未 build／test／browser。

## 2026-11-27 RT611 取消報工單_E10ICD

- [x] 核對 E10ICD 專用 Form／Designer、wsRPT Summary／Detail／Undo／ReRun、wsERP_E10ICD.ERPWorkReport_Cancel_E10ICD 與 clsReport Core；完成 /YMES/RPT/ErpWorkReportCancelE10ICD DEV Summary／Detail。詳 [RT611 規格與家用端 API handoff](docs/modules/RPT/取消報工單_E10ICD_RT611.md)。
- [x] 來源行為近似 RT610：ERPFlag=1 才取消，逐 Detail row 呼叫 E10ICD；ERP 失敗仍做 MES Undo。Core 只清第一個分組 ERPNo 的 LotLog；ReRun 找不到 E10ICD AutoRun Job 仍設 Summary ERPFlag=2。DEV 共用 RT610 EAI 假資料元件，不呼叫外部服務／資料庫。
- [x] 缺 TBLERPWORKRPT_SUMMARY、TBLERPWORKRPT_DETAIL_E10ICD、TBLWIPCONT_EMPLOYEE_MULTIUSER、TBLMESAutoRunJob／Queue MESTEST source DDL／metadata；桌機受保護 Oracle attachment 不存在，未查 Oracle／猜 CREATE。沿用 WP305 Equipment、WP201 LotLog refs。
- [ ] 家用端先核 YMES PostgreSQL live schema／同步與授權，再規劃有條件限制、參數化、穩定排序、bounded paging 的唯讀 Summary／Detail API。寫入流程需逐 ERPNo 冪等、部分失敗補償、多 ERPNo LotLog 清理及 job 不存在的狀態語意；公司端不做正式 API/schema。

## 2026-11-27 RT610 取消報工單_T100

- [x] 核對 T100 專用 Form／Designer、wsRPT.LoadERPWorkRPT_Summary_T100／LoadERPWorkRPT_Detail_EAIJoinERPDocumentLog／Undo／ReRun、wsERP_T100.ERPWorkReport_Cancel_T100 與 clsReport Core；完成 /YMES/RPT/ErpWorkReportCancelT100 DEV Summary／EAI Detail、條件驗證與本機 T100／MES 狀態模擬。詳 [RT610 規格與家用端 API handoff](docs/modules/RPT/取消報工單_T100_RT610.md)。
- [x] 來源行為：取消僅 ERPFlag=1，對 Detail 每列呼叫 ERP；ERP 失敗仍跑 MES Undo。Core 只清第一個分組 ERPNo 的 LotLog，ReRun 無 EAI AutoRun Job 仍把 Summary ERPFlag 設為 2，DataEndTime 未使用。DEV 不呼叫 T100、API 或資料庫。
- [x] 缺 TBLERPWORKRPT_SUMMARY、TBLERPWORKRPT_DETAIL_EAI、TBLWIPCONT_EMPLOYEE_MULTIUSER、TBLMESAutoRunJob／Queue MESTEST source DDL／metadata；桌機受保護 Oracle attachment 不存在，未查 Oracle／猜 CREATE。沿用 WP305 Equipment、WP201 LotLog reference。
- [ ] 家用端先核 YMES PostgreSQL live schema／同步與授權，再設計有查詢條件限制、參數化、穩定排序與 bounded paging 的 Summary／Detail 唯讀 API。寫入流程先處理逐 ERPNo 冪等、部分失敗補償、多 ERPNo LotLog 清除與 no-job 狀態；公司端不做正式 API/schema。

## 2026-11-27 RT609 取消報工單_TipTop

- [x] 直接核對 inline Form／Designer frmERPWorkReport_Cancel、wsRPT 的 Summary／Equipment Summary／Detail、ExeUndoERPWorkReport／ExeReRunERPWorkReport Service 及 clsReport Core；完成 /YMES/RPT/ErpWorkReportCancel DEV 三層查詢、條件驗證、選列及本機 ERP 撤銷／重拋狀態模擬。詳 [RT609 規格與家用端 API handoff](docs/modules/RPT/取消報工單_TipTop_RT609.md)。
- [x] 記錄取消只允許 ERPFlag=1，逐 ERPNo 撤銷若失敗仍續行 MES undo；ReSum ReTurn 僅允許 -1，查不到 AutoRun Job 仍更新 Summary／EQPSummary ERPFlag=2。DEV 不呼叫 TipTop、MES Service、Oracle、YMES PostgreSQL。
- [x] TBLERPWORKRPT_SUMMARY／EQPSUMMARY／DETAIL、TBLWIPCONT_RESOURCE_SHARE、TBLWIPCONT_EMPLOYEE_MULTIUSER、TBLMESAutoRunJob／Queue 的 MESTEST source DDL／metadata 未在 repo；桌機受保護 Oracle attachment 不存在，未連 Oracle／猜 CREATE-only。可沿用 WIP Resource（WP403）與 Equipment（WP305）reference。
- [ ] 家用端先核 YMES PostgreSQL live schema／同步及授權，再設計登入保護、參數化、有查詢條件限制、日期跨度／筆數上限與穩定排序的唯讀 Summary／Equipment／Detail API。取消／重拋需要 ERP/MES 狀態協調、冪等撤銷、補償及人工對帳；公司端不做正式 API/schema。

## 2026-11-27 RT602 物料用於生產批查詢

- [x] 核對 `frmCont_Material_byMaterial`（Designer 內嵌）、`wsWIP.LoadCont_Material_JoinLog` 與 `clsLot.LoadCont_Material_JoinLog`；DEV 完成 Material／Product radio、獨立 DeductTime 日期界線、lookup、萬用字元查詢與 11 欄 Grid。詳 [RT602 規格與家用端 API handoff](docs/modules/RPT/物料用於生產批查詢_RT602.md)。
- [x] 記錄來源偏差：Product No 模式把 ProductNo 送為 MaterialNo、Core 仍等號比對 `TBLWIPCONT_MATERIAL.MaterialNo`；UI `%` 提示也未由 Core 實作。DEV 以畫面預期 ProductNo 欄位篩選並標示來源差異，家用端 API 不複製舊映射。
- [x] 原生表與 lookup DDL refs 已在 repo（WP201／WP112／MTL／PRD／OP）；未新查 Oracle／猜 CREATE。公司端未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [x] 家用端已以 PPK／SSH 核對 live schema，並以 migration 0095 建立兩張來源空表及授予唯讀；未讀業務資料。正式表目前 0 列。
- [ ] API 仍待公司端交付原始 `clsLot.LoadCont_Material_JoinLog`／helper、ProductNo 欄位映射、時間條件來源及 WP201 Material 索引欄位定義；收到後才實作參數化、登入保護、bounded paging API 並用正式來源核對。

## 2026-11-27 RT605 工單耗用資源檢視

- [x] 核對 `frmResourceQuery_byMO`、`wsWIP.LoadSumOfResource_Valid_ByMO`、`clsLot.SHR_CalculateResource_Valid_MO`／遞迴資源計算；完成 `/YMES/RPT/MoResourceQuery` DEV Customer／Product／RO／MO 條件、lookup、四類資源分組 Grid。詳 [RT605 規格與家用端 API handoff](docs/modules/RPT/工單耗用資源檢視_RT605.md)。
- [x] 記錄主 Core 以 `Status<>99` 選批、等號 AND 篩選並展開 Split／Merge；物料列 `InputQty` 由 DataTable 預設為 0。已存在 WP101／OE／WP201／WP112／WP403／Customer／Product／MTL DDL refs；WP209／WP213 僅是 BIN 表，不能代替主表。
- [x] 缺 `TBLWIPSPLITCONTENT`、`TBLWIPMERGECONTENT`、`TBLWIPSUM_RESOURCE`、`TBLWIPSUM_MATERIAL`、`TBLWIPSUM_MATERIALSTATE` 原生 DDL／metadata；受保護 Oracle profile attachment 不存在，未查 Oracle、未猜 CREATE。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端於 2026-11-27 以 PPK／SSH 確認上述五張表在正式 PostgreSQL 所有 schema 均不存在；未讀業務列、未建表。請依下一項交付可信 MESTEST source DDL／metadata。
- [x] 家用端另依 repo WP403 source DDL 以 migration 0096 建立缺少的共用 `TBLWIPCONT_RESOURCE` 空表、PK／四個 index，`ymes_app` 僅 SELECT；正式表 0 列。
- [ ] API 仍受五張缺表及正式同步列阻擋；取得可信 DDL／資料同步與遞迴來源後，再實作登入授權、參數化、至少一條條件、bounded paging／計算上限的唯讀 API。

## 2026-11-27 RT606 生產批資源檢視

- [x] 核對 `frmResourceQuery`／Designer、`wsWIP.LoadSumOfResource_Valid`／`LoadSumOfResource_Valid_ByOP`、`clsLot.SHR_CalculateResource_Valid`／`SHR_CalculateResource_Valid_OP`；完成 `/YMES/RPT/LotResourceQuery` DEV Lot／Lot＋OP 兩模式、Resource／Material 雙 Grid、資源類別合計與排序。詳 [RT606 規格與家用端 API handoff](docs/modules/RPT/生產批資源檢視_RT606.md)。
- [x] DDL refs 沿用 WP101／WP201／WP112／WP403／OPBasis。Core 直接使用之 `TBLWIPSPLITCONTENT`、`TBLWIPMERGECONTENT`、`TBLWIPSUM_MATERIALSTATE` 原生 DDL／metadata 缺少；WP209／WP213 只有 BIN 子表。桌機沒有受保護 Oracle profile，未新查 Oracle／猜 CREATE。
- [x] 家用端於 2026-11-27 以 PPK／SSH 確認上述三張表在正式 PostgreSQL 所有 schema 均不存在；未讀業務列、未建表。請依下一項交付可信 MESTEST source DDL／metadata。
- [x] 家用端已依 repo WP403 source DDL 以 migration 0096 建立共用 `TBLWIPCONT_RESOURCE` 空表、PK／四個 index，`ymes_app` 僅 SELECT；正式表 0 列。
- [ ] closed-lot Resource／拆併批歷程所需的來源與同步列仍缺；取得可信來源後再實作登入授權、參數化、必填 LotNo、bounded paging／計算上限 API。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。

## 2026-11-27 RT601 生產批使用物料查詢

- [x] 直接核對 `frmCont_Material_byLot`（Designer 內嵌）、`wsWIP.LoadCont_Material_JoinLog` 與 `clsLot.LoadCont_Material_JoinLog`；Form 只輸入 Lot No，ReportMode=True，Core 匯出 16 欄並經報表連線查詢。LotNo 空白會進未限制 Lot 的大查詢；Core 條件字串串接；MaterialLot join 未含 LotSerial，可能展開重複列。
- [x] 完成 `/YMES/RPT/ContMaterialByLot` DEV 假資料頁、16 欄唯讀 Grid、Lot No Query／大寫轉換／排序／Close。留空 LotNo 時由 UI 阻止，Form 原生 Lot picker 隱藏；DEV 僅固定假資料記憶體查詢。詳 [RT601 規格與家用端 API handoff](docs/modules/RPT/生產批使用物料查詢_RT601.md)。
- [x] 直接表與 lookup DDL refs 已在 repo（WP201／WP112／MTL master／PRD product／OP）；沒有缺少的直接表結構，未新查 Oracle、未猜 CREATE-only。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端已以 PPK／SSH 核對 YMES live schema，並以 migration 0095 建立兩張來源空表及授予唯讀；未讀業務資料。正式表目前 0 列。
- [ ] API 仍待公司端交付 `clsLot.LoadCont_Material_JoinLog` 原始 SQL／helper、完整 join 及 MaterialLot 重複列的原生 row identity；另請交付 WP201 Material 索引欄位定義。收到後再完成參數化、登入保護、精確 Lot 查詢、穩定排序與 bounded paging API。

## 2026-11-27 RT504 生產批執行法則查詢

- [x] 核對 CSiMES／THEIL／DEV_SILVA 三份相同 `frmRT_RuleLogQuery`（Form／Designer 同檔）；查詢使用 `wsWIP.LoadWIPRuleCheckLog`／`clsLot.LoadWIPRuleCheckLog`，Rule No lookup 使用 `wsPRD.LoadPRDOPRule`／`clsProduct.LoadPRDOPRule`。
- [x] 完成 `/YMES/RPT/RuleLogQuery` DEV 假資料：Lot No、Component No、Rule No、Rule Action、可選 Event Time 區間、至少一條條件驗證、Rule No lookup、八欄唯讀 Grid 與來源排序。
- [ ] 家用端已確認正式 PostgreSQL 全 schema 無 `TBLWIPRULECHECKLOG`／`TBLPRDOPRULE`。請唯讀提供主表同版 Oracle 原生 DDL、逐欄型別／長度／nullable／default／CHAR_USED／CHAR_LENGTH、PK／unique／FK、完整 index 欄位順序與 trigger 字典及來源版本。Rule lookup 的 `database/reference/mestest_prd_parameter_setup_source_ddl.sql` 已含字典重建 9 欄與 PK，毋須重交該檔；請補其逐欄 BYTE／CHAR 長度、來源字元集／版本及完整 constraint／index／trigger 字典（含有無項目與查詢範圍），GET_DDL 原生結果如可取得一併核對。不需實際業務資料或憑證。
- [ ] 家用端先核 live PostgreSQL schema／資料同步；若可支持，實作登入及 RPT `RULE LOG QUERY` 授權保護的唯讀 `GET /api/reports/wip-rule-check-logs`，條件需參數化、穩定排序、分頁及筆數上限。至少要求一項條件，包含／前綴搜尋依 Form/Core 語意；不要接受前端 SQL／AdditionalXml。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。

## 2026-11-27 RT503 等待生產批查詢

- [x] 核對 CSiMES／THEIL／DEV_SILVA 三份相同 `frmLotState_Wait`（Form／Designer 同檔）、`wsWIP.LoadLotBasisJoinState` 與 `clsLot.LoadLotBasisJoinState`。RT503 固定查 `A.Status=2`（Wait）、`ReportMode=True`，不限定 `LotState`；無最少條件檢查。
- [x] 完成 `/YMES/RPT/WaitLot` DEV 假資料：RO／MO／Product／Customer／Lot／OP／OrgLot／PS 八種勾選條件、Customer／Product／PS／OP lookup、自動勾選、狀態固定 Wait、LIKE／LotNo 多值模擬、排序與九欄 Grid。詳 [RT503 規格與家用端 handoff](docs/modules/RPT/等待生產批查詢_RT503.md)。
- [ ] `TBLOPBASIS` Oracle source DDL／metadata 未找到；桌機受保護 Oracle profile 不存在，未查 Oracle、未猜 CREATE-only。主表與其他 lookup DDL references 沿用 RT502。
- [ ] 家用端先核 live PostgreSQL schema／同步及 OP lookup，再評估登入／RPT `WAIT LOT` 授權保護、參數化、穩定排序、分頁限量的唯讀 `GET /api/reports/wait-lots`；服務端固定 Status=2，不能套入其他 LotState 條件。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。

## 2026-11-27 RT502 異常生產批查詢

- [x] 核對 CSiMES／THEIL／DEV_SILVA 完全一致的 `frmLotState_Hold`（Form／Designer 同檔）、`wsWIP.LoadLotBasisJoinState` 與 `clsLot.LoadLotBasisJoinState`。RT502 固定查 `A.Status=3`、`ReportMode=True`，不限定 `LotState`；沒有最少條件檢查。
- [x] 完成 `/YMES/RPT/HoldLot` DEV 假資料：RO／MO／Product／Customer／Lot／OP／OrgLot／PS 八種勾選條件、Customer／Product／PS／OP lookup、自動勾選、狀態固定 Hold、LIKE／LotNo 多值模擬、排序與九欄 Grid。詳 [RT502 規格與家用端 handoff](docs/modules/RPT/異常生產批查詢_RT502.md)。
- [ ] `TBLOPBASIS` Oracle source DDL／metadata 未找到；`mestest_first_phase_create_tables.sql` 是推測欄位，不能作為 source DDL。桌機受保護 Oracle profile 不存在，未查 Oracle、未猜 CREATE-only。主表 DDL references 沿用 WP101。
- [ ] 家用端先核對 live PostgreSQL schema／資料同步及 OP lookup 來源，再評估登入／RPT `HOLD LOT` 授權保護、參數化、穩定排序、分頁限量的唯讀 `GET /api/reports/hold-lots`；服務端固定 Status=3，不能套入 RT501 LotState 條件。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。

## 2026-11-27 RT416 整體設備效率 (OEE)

- [x] 核對 `frmEQPOEESummary`／Designer、`wsRPT.LoadEQPOEESummary`、`clsReport.LoadEQPOEESummary`，另追 MESAutoRun `funOEESummary`／`fuOEEAvailRate`／`fuOEEPerforRate` 的日彙總來源及指標公式。
- [x] 完成 `/YMES/RPT/EqpOeeSummary` DEV 假資料：日期驗證、Area／EquipmentType／EquipmentNo 多選、條件查詢及 13 欄 OEE grid；不在查詢頁重算指標。詳 [RT416 規格與家用端 handoff](docs/modules/RPT/整體設備效率OEE_RT416.md)。
- [ ] `TBLRPTEQPOEESUMMARY`、`TBLRPTEQPOEELot` 原生 Oracle DDL／metadata 未在 repo；桌機找不到受保護 Oracle profile/attachment，未查 Oracle、未猜 CREATE-only。profile 可用後只讀查結構，不查業務資料。
- [ ] 家用端先確認 summary rows 的正式同步／產生來源，再按規格設計登入保護唯讀 API；公司端未連 PostgreSQL、未做 API/schema、未 build／test／browser。
- [x] 家用端於 2026-11-27 以 PPK／SSH 確認 `tblrpteqpoeesummary`、`tblrpteqpoeelot` 在正式 PostgreSQL 所有 schema 均不存在；未讀業務列、未建表。請依上方待辦交付可信 DDL／metadata 和 AutoRun 部署／資料同步來源。

## 2026-11-27 RT608 生產批資源檢視(分攤)

- [x] 核對 CSiMES／THEIL／DEV_SILVA 相同的 `frmRPTLotResource_Share`、`wsRPT.LoadCont_Resource_Share`、`clsReport.LoadCont_Resource_Share`；確認只讀 `TBLWIPCONT_RESOURCE_SHARE` 並省略 CLOB 欄位。
- [x] 完成 `/YMES/RPT/LotResourceShare` DEV 假資料查詢、YearMonth／OP／MO／Lot／ResClass／ResItem／ProductionTime／SummaryTime 條件及 12 欄 Grid。詳 [RT608 規格與家用端 handoff](docs/modules/RPT/生產批資源檢視分攤_RT608.md)。
- [ ] `TBLWIPCONT_RESOURCE_SHARE` 原生 Oracle DDL／metadata 不在 repo；桌機無受保護 Oracle profile，未連 Oracle、未猜 CREATE-only。profile 可用後只讀查結構。
- [x] 家用端已以 PPK／SSH 確認 `tblwipcont_resource_share` 在正式 PostgreSQL 所有 schema 均不存在；`tblwipcont_resource` 是不同來源表，不能代替。未讀業務列／未猜建表。
- [ ] 家用端先核實 live PostgreSQL schema／同步來源，再實作登入及 RT608 ACL 保護的參數化分頁唯讀 API；公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。

## 2026-11-27 RT417 生產批下線後歷程總表

- [x] 核對 CSiMES／THEIL／DEV_SILVA 完全相同的 `frmRPTLotReleaseLog`、`wsRPT.LoadReleaseLog_Report`、`clsReport.LoadReleaseLog_Report`；另追 `wsWIP.LoadReleaseLog` 的 Lot Component／BIN 明細與 Split／Merge 查詢。
- [x] 完成 `/YMES/RPT/LotReleaseLog` DEV 假資料查詢、日期／Lot／MO／Product／OP／User／UserActiveID 條件、Show ERF／Wait 分支、歷程表及 Lot Component／BIN 明細示意。詳 [RT417 規格與家用端 handoff](docs/modules/RPT/生產批下線後歷程總表_RT417.md)。
- [ ] `TBLWIPRELEASELOG` 及 Component／BIN、Split／Merge 相關表的 Oracle DDL／metadata 不在 repo；桌機無受保護 Oracle profile，未連 Oracle、未猜 CREATE-only。profile 可用後只讀查結構。
- [ ] 家用端先核對 live PostgreSQL 的主表／明細表與現有同步來源，再實作登入及 RT417 ACL 保護的參數化、分頁唯讀 API；legacy ShowType 分支及非 Oracle EquipmentNo 篩選差異見規格。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端於 2026-11-27 以 PPK／SSH 唯讀確認 ReleaseLog、Component、BIN、SplitContent、MergeContent 五張表在正式 PostgreSQL 所有 schema 均不存在；未讀業務列／未猜建表。請依上方待辦交付可信 Oracle DDL／metadata。

## 2026-11-27 OE 工單管理優先覆核

- [x] 公司端 OE「工單管理」：OE101–OE209、OEB01、OEP01 共 13 項的來源、Vue DEV 入口、單項規格及跨畫面 [模組總覽](docs/modules/OE/工單管理模組總覽.md) 已完成。
- [x] 正式 API／schema 仍由家用端依原 handoff 處理；使用者最新優先順序已改為 WIP 在製品管理。
- [x] RT414 已接續完成，獨立入口重用 ES409 畫面；詳 [RT414 規格](docs/modules/RPT/設備狀態期間統計_RT414.md)。
- [x] RT415 已完成 DEV 與來源／API 規格交接，RT416 亦已完成公司端 DEV／規格交接；後續先依本檔 WIP 優先順序處理 WPI05 來源缺口，再接續其他可取得來源的功能。PM301–PM303「保養工單」為不同功能群，來源結構待交付事項仍列於下節及 PM 規格。

## 家用端追加交接：PM301–PM303 工單流程缺少來源結構（2026-11-27）

- [ ] 請在原生 MES Oracle 以唯讀方式提供 `TBLPMWOBASIS`、`TBLPMEQPTYPESOPBASIS`、`TBLPMEQUIPMENTSTATE` 的 `DBMS_METADATA.GET_DDL` 與完整結構 metadata：owner／synonym、欄位 type/precision/scale、nullable/default、PK／FK／unique／indexes、trigger。另說明工單主從、工單明細至設備類型 SOP 關聯、設備狀態變更的實際鍵與限制；不要依名稱推測。
- [ ] 只交結構，不匯出 MES 業務資料、不在 Oracle 執行 DDL／DML。家用端已唯讀核對 YMES PostgreSQL 缺少這三表，repo 亦無可信 source DDL／CREATE-only SQL。
- [x] 其餘缺表 `TBLPMEQPMAINTENANCEPLAN`、`TBLPMEQPMAINTENANCEPLANLOG`、`TBLPMWOBASIS_HIS`、`TBLPMWODETAIL`、`TBLPMWODETAIL_HIS` 已列在 PM502／PM506 DDL 交付項目，共用表不需重複匯出；請一併提供其與 `TBLPMWOBASIS`／`TBLPMWODETAIL` 的正式關聯鍵及歷史搬移要求。

家用端查核與各流程依賴詳見 [PM301](docs/modules/PM/開立保養工單_PM301.md)、[PM302](docs/modules/PM/保養工單下線_PM302.md)、[PM303](docs/modules/PM/保養工單完成與回報_PM303.md)。

## 歷史追蹤：PM099 PM_ACC 保養工單來源缺口（2026-11-30，2026-12-03 已找到）

- [x] 清冊有兩項共用 FunctionKey `PM099` 的 THEIL 功能：`XX_PMACC_WOBASISRELEASE`（`frmPMWORelease`／`PM_WORelease_THEIL.dll`）與 `XX_PMACC_WOBASIS`（`frmPMACCWoBasis_THEIL`／`PM_ACCWOBasis_THEIL.dll`）。
- [x] 2026-12-03 在 `D:\TP-iMes\iMES_THEIL_TP\Customer\Production` 找到兩個 THEIL Form；下線功能的 `THEIL.wsPM` Service 與 `clsPMBasis` Core 已核對並完成 DEV handoff。標準 PM302 不等同 PM099 客製版。
- [ ] 接續核對 `PM_ACCWOBasis_THEIL` 的 Form／Designer、Service、Core，完成 `XX_PMACC_WOBASIS` 開立流程；缺失 DDL／metadata 另依受保護 Oracle profile 只讀查核。

## WIP 在製品管理優先接續：WP803 正式 API UI 對接（2026-11-27）

- [x] 家用端已部署登入保護 `/YMES/API/api/wip/8d-close` 清單、`/{qrsNo}` 明細、`/{qrsNo}/team-members?departmentNo=...` D1 部門/人員查找及 `PUT /{qrsNo}` 結案欄位更新；修改會驗 expected snapshot、IssueState、主單未結案及人員屬於該 QRS 的 D1 團隊。詳 [WP803 模組規格](docs/modules/WIP/8D矯正單結案作業.md)。
- [x] `/YMES/WIP/8DClose` 正式模式已接家用端 API；DEV localStorage 假資料流程保留。正式頁支援清單條件／日期／分頁、明細、D1 部門及人員 lookup、expected+value 編輯提交與 loading/error/empty/conflict 狀態，不讀假資料或回假成功。詳 [WP803 規格](docs/modules/WIP/8D矯正單結案作業.md)。
- [x] `Approve` 在正式模式停用並提示簽核來源尚未就緒；API 暫回 503 且不改資料。待交付原生 `8D CLOSE` Issue Job Map、Approve/Reject callback、通知與 ReleaseLog/Basis D9 的交易來源後，再由家用端完成簽核 API。
- [x] 家用端已以本機 app-browser 完成 DEV 清單、查詢條件、日期錯誤、D1 部門/人員、編輯、必填防呆、Close／重進／8DQuery 返回驗收，並更新 WP803 模組 MD；測試資料只在 localStorage。
- [ ] 公司端若需本機一致性確認可重跑上述 DEV 流程。正式資料目前四張 8D 表皆空，先不灌生產測試列；公司端不連 PostgreSQL、不做 SSH/部署。

## 公司端接手：RT201–RT203 作業站看板 API 對接與設定來源（2026-11-27）

- [ ] 正式 DEV 頁接線到家用端唯讀 API：/YMES/API/api/reports/op-state?opNos=...、/api/reports/op-state-breakdown?opNos=...&groupBy=productType|productNo&productType=...、/api/reports/op-state-lots?opNos=...&statuses=0,1,2,3&productType=...&productNo=...&page=...&pageSize=...。保留 DEV 假資料，確認 Production 載入、錯誤、空結果、分頁及 RT201→ProductType→ProductNo／Lot Detail 操作。
- [ ] 透過公司端原生 Oracle 唯讀 metadata 取得 TBLRPTBillBoardOPStateConfig／TBLRPTBillBoardOPStateContent 原始 DDL、欄位型別／長度／precision／nullable／default、PK／unique／FK／indexes；說明 HostName／PCNo、SetupType 1／2／3 的關聯與儲存範圍，確認是否含 user id。只交結構與必要範例鍵，不匯出其他使用者設定或業務資料，不在 Oracle 建表。
- [ ] API 目前依登入驗證，要求 OPNo 存在並限制查詢值／回傳列數；YMES 尚無已核實 per-user OP 權限或共用設定表結構。待 DDL／scope 交付後再共同定義正式設定與單一 OP 存取規則，不用 PCNo 冒充使用者授權。

## 公司端資料交付：RPT RT204 時段主檔原生 DDL（2026-11-27）

- [ ] 以公司端原生 Oracle 唯讀方式交付 TBLRPTTimeStepBasis 完整 CREATE／columns、型別與長度／precision、nullable／default、PK／unique／FK／indexes；確認 FromTime／ToTime 是 DATE 或其他型別，以及值內是否包含日期。只交結構 metadata，不修改 Oracle。家用端 SSH 已核實正式 YMES PostgreSQL 及其他 schema 均無此表，repo 也沒有可信 DDL；收到來源後家用端才會建復刻空表並做 API。

## 公司端接手：RPT RT410 設備稼動查詢正式 UI（2026-11-27）

- [x] 家用端已部署登入保護 `GET /YMES/API/api/reports/equipment-daily-utilization`。必填 `startTime`／`endTime`（台灣本地、不含時區），可帶 `areaNos`、`equipmentNos`（逗號分隔）及 `chamberManage=true|false`；上限 31 天、100 個條件、2,000 設備。Response 含狀態目錄、父設備、巢狀 Chamber、state percentages、Moves／`LotQtyEqp`、Loss／NoData。詳 [RT410 模組 MD](docs/modules/RPT/設備稼動查詢_RT410.md)。
- [x] 正式 `EqpDailyReport` 已接登入保護端點及 area／equipment／state lookups；保留 DEV 假資料模式。正式模式含日期及 ChamberManage query、loading／error／empty／API 超量錯誤、動態狀態欄、圓餅／Moves／LotQty_EQP 與 Chamber 子設備展開。公司端未 build／test／browser。
- [x] 已讀原始 Core `LoadEQPDailyReport` 與 `LoadData_SonEQPData`：主設備歷程用 `EndTime <= queryEnd AND EndTime > queryStart`，Chamber 用 `StartTime <= queryEnd AND EndTime > queryStart`。正式 API 主／子目前均採 `starttime < queryEnd AND endtime > queryStart` 半開區間；結果口徑不同，疑為 legacy 邊界規則／缺陷，未能僅憑來源判定意圖。已記入 [RT410 規格](docs/modules/RPT/設備稼動查詢_RT410.md)，公司端不改正式 API。
- [ ] 正式資料目前沒有 active main equipment，新增 WIP source tables 也沒有同步列；待資料同步後驗收登入、lookup、查詢及正向列，並與家用端確認 legacy 時間邊界口徑。不可在正式庫造設備／狀態／WIP 測試列。

## 公司端資料交付：RPT RT603／RT604 缺少共用表 DDL（2026-11-27）

- [x] 家用端已核實 repo／正式 YMES catalog：`TBLWIPLotBasis` 有 WP101 Oracle／PostgreSQL refs 且 live YMES 已有；`TBLWIPLotLog` 有 QC409 Oracle source DDL／PostgreSQL CREATE-only，家用端已依 0081 建立空表並只授 `ymes_app` SELECT。未複製或新增 MES 業務列。
- [ ] 僅缺 `MESTEST.TBLWIPCONT_MATERIALLOTCOMP`：請公司端以唯讀 Oracle 擷取 `DBMS_METADATA.GET_DDL`、`ALL_TAB_COLUMNS`（type／precision／scale／nullable／default）、`ALL_CONSTRAINTS`／`ALL_CONS_COLUMNS`（PK／unique／FK）、`ALL_INDEXES`／`ALL_IND_COLUMNS`，並核對 owner、synonym／trigger（若有）。保存 raw source DDL、metadata、indexes 與 PostgreSQL CREATE-only 至 `database/reference/`；不要匯出業務資料列。
- [ ] 提交完成後通知家用端；家用端再比對 live catalog、備份後建立缺少的空表／最小 SELECT 權限，接續 RT603／RT604 唯讀 API。

## 公司端接手：RPT RT501 正式介面連接（2026-11-27）

- [x] 家用端已部署登入保護 `GET /YMES/API/api/reports/confirm-lots`；條件為 `roNo`、`moNo`、`productNo`、`productVersion`、`customerNo`、`lotNo`、`opNo`、`orgLotNo`、`psNo`、`page`、`pageSize`。空條件回 400、`pageSize` 最大 100、分頁回 `hasMore`；固定 LotState 1 與狀態／庫存限制。詳 [RT501 模組 MD](docs/modules/RPT/生產批狀態查詢_RT501.md)。
- [x] `ConfirmLot.vue` 正式模式已接 `/api/reports/confirm-lots`，傳入環境 API base，保留原 DEV 合成資料頁；正式查詢支援錯誤／空結果、至少一項條件及 `hasMore` 分頁，不補入假資料。
- [x] Customer／Product／PS／OP lookup 已接既有授權 API：`GET /api/ent/customer-basis?keyword=...`、`GET /api/products?keyword=...&issueState=2`、`GET /api/production-segments?psNo=...`、`GET /api/operations?keyword=...&issueState=2`。已依回傳 DTO 映射欄位、自動勾選；搜尋至少 3 字元、拒絕 lookup 萬用字元，最多顯示 200 筆。
- [ ] Runtime 驗收尚待執行：入口、登入、查詢、lookup、分頁、防呆、選列與 Close；LotProperty／CompProperty 正式 API 不在 RT501 回傳契約內，正式視窗只說明尚未接入的資料範圍。公司端不連 PostgreSQL、不部署正式站。

## 公司端最新交付：RPT RT412 設備 MTTR 統計表（2026-11-26）

- [x] 核對 `frmEQP_MTTRSummary`／Designer、RPT `LoadEQPMTTRSummary` Service／Core；完成 `/YMES/RPT/EqpMttrSummary` DEV 日期、Area／Type／Equipment 多選、Chamber 顯示、故障次數／MTTR／MTBF／Availability 計算及說明窗。[RT412 規格與家用端 API handoff](docs/modules/RPT/設備MTTR統計表_RT412.md)
- [x] 記錄區間截短、故障狀態由 `TBLEQPSTATECONTROL` 設定、Chamber／父設備篩選限制、SQL 字串串接及隱藏的月結儲存 handler。所需 MESTEST DDL refs 已在 repo；未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端已依 DDL refs 核對並套用缺少的 YMES state tables、完成唯讀 API 與正式部署；正式 query 的範圍防呆已驗證。DDL、API、部署與 app-browser 結果見 [RT412 模組紀錄](docs/modules/RPT/設備MTTR統計表_RT412.md)。
- [ ] 請唯讀核對原生 MES `TBLEQPSTATECONTROL` 的 `ControlType='EQP Break Down'`、`ControlNo='BreakDown'` 唯一設定，回覆準確 `EquipmentState`／`StateName`；確認設備狀態歷程同步到復刻庫的來源／程序，提供一筆已可查的設備狀態歷程驗證條件。只回報指定設定及驗證必要資訊，不匯出其他設定或設備紀錄。
- [x] RT412 完成後依清冊接續 RT413「設備 MTTR 統計表_以月份匯總」。

## 公司端最新交付：RPT RT413 設備 MTTR 統計表_以月份匯總（2026-11-27）

- [x] 核對主／Chamber Form／Designer、RPT Service／Core 與趨勢圖；完成 DEV 月報、三項指標折線圖及 [RT413 規格 handoff](docs/modules/RPT/設備MTTR統計表_以月份匯總_RT413.md)。
- [x] RT413 正式月度 API／schema 由家用端依 handoff 接續；公司端未連 PostgreSQL、未做 API/schema、未 build／test／browser。
- [x] OE 工單管理優先覆核完成：OE101–OE209、OEB01、OEP01 共 13 項皆有原始 Form、獨立規格、Vue route／page mode；Service／Core 引用對應到來源，未發現公司端缺頁。正式 API／schema 由家用端負責；下一項回到 RT414。

## 前項公司端交付：RPT RT411 每日設備稼動長條圖（2026-11-26）

- [x] 核對主／子設備 Form、RPT Service／Core；完成 `/YMES/RPT/EqpDailyUtilizationChart` DEV Gantt 狀態時間軸、Area／Type／Equipment 多選、稼動率、區段明細及 ChamberManage 子設備查詢。[RT411 規格與家用端 API handoff](docs/modules/RPT/每日設備稼動長條圖_RT411.md)
- [x] 記錄狀態區間 overlap／clip 條件及 `UtilizationType=0` 稼動率口徑；所需 DDL refs 已在 repo。未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RT412、RT413、OE 工單管理來源覆核均已完成，下一項為 RT414。

## 前項公司端交付：RPT RT410 設備稼動查詢（2026-11-26）

- [x] 核對 `frmEQPDailyReport`、`wsRPT.LoadEQPDailyReport`／`LoadData_SonEQPData`、`clsReport` Core；完成 `/YMES/RPT/EqpDailyReport` Vue DEV 日期範圍、Area／多設備 lookup、狀態百分比／Moves、點列圓餅明細及 ChamberManage 子設備展開。[RT410 規格與家用端 API handoff](docs/modules/RPT/設備稼動查詢_RT410.md)
- [x] 記錄主設備狀態查詢以 `EndTime <= queryEnd` 過濾、子設備用時間區間 overlap 條件的差異；state percentages 及 Moves SQL 邊界待家用端核對。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端已比對 DDL refs 與 YMES live schema／索引，完成登入保護、參數化、期間與筆數受限的唯讀 API（0079／0080）；主／子設備時間邊界差異已保留並記錄，原生 Core 語意仍由公司端 RT410 待辦核實。API 規格見 [RT410 模組 MD](docs/modules/RPT/設備稼動查詢_RT410.md)。

## 前項公司端交付：RPT RT501 生產批狀態查詢（2026-11-26）

- [x] 核對 `frmLotState`、WIP `LoadLotBasisJoinState` Service／Core；完成 `/YMES/RPT/ConfirmLot` DEV 八條件查詢、lookup、Status／庫存限制、排序和屬性明細假視窗。[RT501 規格與家用端 API handoff](docs/modules/RPT/生產批狀態查詢_RT501.md)
- [x] Status=6 在狀態註解中出現、但 AdditionalXml 僅允許 0–5、11、12；已記錄。所需 DDL refs 在 repo，未用桌機 Oracle profile，未連 PostgreSQL／做正式 API/schema／build／test／browser。
- [ ] 家用端比對 WIP／inventory DDL refs 與 live schema／索引，實作授權、參數化、固定狀態條件及有上限分頁的唯讀查詢 API。

## 前項公司端交付：RPT RT604 物料用於元件查詢（2026-11-26）

- [x] 核對 `frmCont_CompMaterial_byMaterial`、物料／產品選取 Service、`wsWIP.LoadCont_MaterialLotComp_JoinLog` 及 `tcWIP_IC.clsLot`；完成 `/YMES/RPT/ContMaterialByMaterial` DEV 雙模式、兩種選取窗、MaterialLot No 篩選及依 MO／BaseLot／OP／Component 排序。[RT604 規格與家用端 API/schema handoff](docs/modules/RPT/物料用於元件查詢_RT604.md)
- [x] 記錄 Product No 仍以 MaterialNo 參數加 MaterialLevel=1 傳給 Core；RT603／RT604 共用三張 WIP 表。可信 MESTEST DDL／metadata 未找到，桌機 Oracle profile 不存在，未查 Oracle／猜 CREATE。
- [x] 家用端已核實 WP101／QC409 的 Basis／LotLog refs 與 YMES live catalog，依 0081 建立空 `tblwiplotlog` 並限制 app SELECT。RT604 API 尚待公司端交付缺少的 `TBLWIPCont_MaterialLotComp` 原生 DDL／metadata，見本檔頂端資料交付項。

## 前項公司端交付：RPT RT603 元件使用物料查詢（2026-11-26）

- [x] 核對 `frmCont_CompMaterial_byComp`、`wsWIP.LoadCont_MaterialLotComp_JoinLog`、`tcWIP_IC.clsLot.LoadCont_MaterialLotComp_JoinLog`；完成 `/YMES/RPT/ContMaterialByComponent` DEV 假資料查詢、欄位 Grid、大小寫、OP No 排序及空條件行為說明。[RT603 規格與家用端 API/schema handoff](docs/modules/RPT/元件使用物料查詢_RT603.md)
- [x] 確認查詢以 Report Mode 讀取 `tblWIPLotBasis`／`tblWIPLotLog`／`tblWIPCont_MaterialLotComp`，依 BaseLotNo、LotSerial 連結。三表可信 MESTEST DDL／metadata 未找到；桌機受保護 Oracle profile 不存在，未查 Oracle／猜 CREATE。
- [x] 家用端已核實 WP101／QC409 的 Basis／LotLog refs 與 YMES live catalog，依 0081 建立空 `tblwiplotlog` 並限制 app SELECT。RT603 API 尚待公司端交付缺少的 `TBLWIPCont_MaterialLotComp` 原生 DDL／metadata，見本檔頂端資料交付項。

## 公司端最新交付：RPT RT204 產出看板時段主檔（2026-11-26）

- [x] 核對主 Form／Designer、定義 Form／Designer、RPT TimeStep CRUD／Approve Service 與 clsReport Core；完成 Vue DEV 四狀態篩選、Grid、Add／Edit／Copy、Apply／Confirm、Approve、刪除／停用與跨午夜重疊互動。[RT204 規格與家用端 API/schema handoff](docs/modules/RPT/產出看板時段主檔_RT204.md)
- [x] 記錄舊 Core 只比對狀態 0／2，重疊條件可能漏掉完整包含，核准不重驗；Repo 無可信 tblRPTTimeStepBasis DDL，桌機 Oracle profile 不存在，未猜 CREATE。
- [ ] 家用端核對 MESTEST DDL／metadata、YMES live schema／索引及日期型別；設計參數化 CRUD 與交易式重疊核准 API。公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。RT603、RT604 已完成，下一項依 RPT 清冊為 RT501。

## 前項公司端交付：RPT RT203 作業站現況看板_產品（2026-11-26）

- [x] 公司端核對 `frmBillBoard_OPState_ProductNo`／Designer、SetupType 3、RPT config／ProductNo Service／Core 與 WIP Lot Detail；完成 Vue DEV ProductNo 堆疊狀態圖、共用數量軸、設定、刷新、雙擊放大、右鍵 Lot Detail 與 Copy toast。[RT203 規格與家用端 API/schema handoff](docs/modules/RPT/作業站現況看板_產品_RT203.md)
- [x] LotState／LotBasis／ProductBasis DDL refs 可用；共用看板 config／content DDL 缺。桌機 Oracle attachment 不存在，未新查 Oracle／猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端已核 live schema／索引並部署登入保護、參數化的 ProductNo 狀態彙總及分頁 Lot Detail API；正式 app-browser 範圍防呆已驗證，正向資料待來源同步。SetupType 3 設定 DDL／scope 仍列於本檔頂端 RT201–RT203 共用交接。

## 前項公司端交付：RPT RT202 作業站現況看板_產品類別（2026-11-26）

- [x] 公司端核對 `frmBillBoard_OPState_PRDType`／Designer、共用 SetupType 2、RPT config／產品類別 Service／Core 與 WIP Lot Detail Service／Core；完成 Vue DEV 多 ProductType 系列堆疊 Queue／Run／Hold／Wait、跨 OP 共用數量軸、設定、刷新、雙擊放大、ProductNo 鑽取與右鍵 Lot Detail。[RT202 規格與家用端 API/schema handoff](docs/modules/RPT/作業站現況看板_產品類別_RT202.md)
- [x] WIP LotState／LotBasis／ProductBasis DDL refs 可用；共用看板 config／content DDL 缺。桌機 Oracle attachment 不存在，未新查 Oracle／猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端已核 live schema／索引並部署登入保護、參數化的 ProductType 狀態彙總 API；正式 app-browser 範圍防呆已驗證，正向資料待來源同步。SetupType 2 設定 DDL／scope 仍列於本檔頂端 RT201–RT203 共用交接。

## 前項公司端交付：RPT RT201 作業站現況看板（2026-11-26）

- [x] 公司端核對 `frmBillBoard_OPState`／Designer、共用 SetupType 1／Child Form、RPT config／狀態／產品鑽取 Service／Core 與 WIP Lot Detail Service／Core；完成 Vue DEV Queue／Run／Hold／Wait 柱／圓餅、產品類別／編號鑽取、設定、刷新、雙擊放大及 Lot Detail。[RT201 規格與家用端 API/schema handoff](docs/modules/RPT/作業站現況看板_RT201.md)
- [x] WIP Lot、OP、Product、Process、Customer DDL references 可用；看板 config／content DDL 缺。桌機 Oracle attachment 不存在，未查 Oracle／猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端已核對 `/api/reports/op-state`、`op-state-breakdown`、`op-state-lots` 的 live schema／索引、登入授權與分頁，並完成唯讀 API、正式部署及 app-browser 範圍防呆驗證。正式 OP basis 目前 0 筆，正向資料待來源同步；設定 API 暫不建立，待本檔頂端要求的可信 Config／Content DDL 與 scope。

## 前項公司端交付：RPT RT207 作業站時段產出_趨勢圖（2026-11-26）

- [x] 公司端核對 TrendChart Form／Designer、共用 SetupType 5、RPT config／summary／LotDetail Service／Core；完成 `function:RPT:BILLBOARD OPOUTPUT SUMMARY TRENDCHART` Vue DEV 複合趨勢圖、設定、刷新、雙擊放大和右鍵 Lot Detail。[RT207 規格與 API/schema handoff](docs/modules/RPT/作業站時段產出趨勢圖_RT207.md)
- [x] 呈現 Good／Scrap／Defect 柱、Yield 折線、共用數量軸及未開始時段零值；LotLog MESTEST DDL reference 已有，time-step／設定 DDL 未找到。DEV 全是假資料，右鍵 copy 僅模擬提示；未查 Oracle／猜 CREATE、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端沿 RT205 核實摘要 API、Yield／時段邊界與 Lot Detail schema／索引；決定安全 user/device 設定 scope，再實作 SetupType 5 設定 API／可信 CREATE-only SQL。RT201–RT203 已完成，RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RT206 作業站時段產出_良率儀表板（2026-11-26）

- [x] 核對 `frmBillBoard_OPOutputSummary_Gauge`／Designer、共用 `frmBillBoard_OPStateSetup`、`LoadBillBoardOPStateConfig(SetupType=4)` 和共用摘要 Service／Core；完成 `function:RPT:BILLBOARD OPOUTPUT SUMMARY GAUGE` Vue DEV Gauge、已開始時段 × OP 卡片、依 OP／時段排序、設定及自動刷新。[RT206 規格與 API/schema handoff](docs/modules/RPT/作業站時段產出良率儀表板_RT206.md)
- [x] 同步 Good／Scrap／Defect／累計 Good 與 `YieldContainDefect`；Gauge 固定色帶 0–60／60–80／80–100%，StdYield 雖載入但原碼自訂門檻註解掉。LotLog MESTEST DDL reference 已有，RT206 config／時段 DDL 缺；未猜 CREATE、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] RT206 後已完成 RT207、RT201–RT203；RT603、RT604 已完成，下一項依 RPT 清冊為 RT501。

## 前項公司端交付：RPT RT205 作業站時段產出看板（2026-11-26）

- [x] 核對主看板、Setup、History Query Form／Designer，`wsRPT.LoadBillBoardOPOutputConfig`／`UpdBillBoardOPOutputConfig`／`LoadBillBoardOPOutputSummary` 與 `clsReport` Core；完成 `function:RPT:BILLBOARD OPOUTPUT SUMMARY` Vue DEV 自動更新、設定、歷史查詢及 StdYield 標紅。[RT205 規格與 API/schema handoff](docs/modules/RPT/作業站時段產出看板_RT205.md)
- [x] 說明時段表 `tblRPTTimeStepBasis`、LotLog `tblWIPLotLog_Report`、Good／Fail／Defect 與 `YieldContainDefect`；標記舊 Core 時段閉區間重疊與設定 LEFT JOIN 疑點。repo 有 2026-11-19 擷取的 LotLog MESTEST DDL；時段／設定 DDL 與桌機 Oracle profile metadata 未驗證，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [ ] 家用端 2026-11-27 已只讀檢查 live YMES：`tblWIPLotLog_Report`、`tblOPBasis`、`tblSysParameter` 存在且 `ymes_app` 有 SELECT；`tblOPAttrib` 依公司已交付的來源 DDL 建立為空表，只有 SELECT 權限。請公司端補交 `TBLWIPLotLog_Report` 的完整原生索引定義（欄位順序／方向），讓家用端判斷是否需為 OP／EndTime 查詢加索引；RT204 時段表 DDL 仍見本檔頂端交接項。
- [x] RT205 後依清冊接續完成 RT206、RT207、RT201–RT203；RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RTB03 Wafer Map 電性測試圖表（2026-11-26）

- [x] 核對 inline `frmWaferMAPTestChart`／View、`COM_WaferMAPTestChartLib`、RPT／SYS Service／Core；完成 Vue DEV 查詢、多選 Wafer、RecipeType 下多 Recipe 圓形 Map、Max／Min／Mean／Sigma 任意組合與 SVG 報表匯出。[RTB03 規格](docs/modules/RPT/WaferMap電性測試圖表_RTB03.md)
- [x] 記錄 `TBLWIPRAWRECORD_<type>` 座標／動態 Recipe 欄、MES LotLog／OP join、母體 Sigma 計算；標示 `A.And`／`B.And`、SQL tuning 字串與 EDC/MES 分庫查詢疑點。Oracle profile／可信 RawRecord DDL 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] RTB03 後依清冊接續完成 RT205；下一項為 RT206。

## 前項公司端交付：RPT RTB01 Wafer 電性數據運行圖（2026-11-26）

- [x] 核對 RTB01 inline Query／View、RPT／SYS Service／Core；完成 DEV EDC 查詢、CheckFlag 多選及量測序列圖。[RTB01 規格](docs/modules/RPT/Wafer電性數據運行圖_RTB01.md)
- [x] 記錄動態 BLOB、LotLog join、統計快照副作用與 SQL／dialect 疑點；DDL／Oracle metadata 缺失，未猜 CREATE、未連 PostgreSQL、未 build／test／browser。RTB03 已完成。

## 前項公司端交付：RPT RTB02 Wafer 電性數據常態分析圖（2026-11-26）

- [x] 核對 inline Query／analysis View、RPT／SYS Service／Core；完成 DEV PS／Recipe 查詢、選列直方圖、量測明細及排除重算。[RTB02 規格](docs/modules/RPT/Wafer電性數據常態分析圖_RTB02.md)
- [x] 記錄 per-Recipe BLOB、MES LotLog／OP lookup、統計表寫入副作用與解析疑點；DDL 缺失、未猜 CREATE、未連 PostgreSQL、未 build／test／browser。RTB01 已接續完成。

## 前項公司端交付：PM507 故障維修登錄查詢（2026-11-26）

- [x] 核對 inline `frmBreakDown_RepairQuery`、`wsPM.LoadBreakDown_RepairQuery`、`clsPMMaintanceLog.LoadBreakDown_RepairQuery` 及設備／ChamberManage 載入；完成 `function:PM:BREAKDOWN_REPAIRQUERY` Vue DEV Equipment 多選、三組日期時間、狀態條件與 13 欄唯讀 Grid。[PM507 規格與 API/schema handoff](docs/modules/PM/故障維修登錄查詢_PM507.md)
- [x] Core UNION `tblPMEqpBreakDownState` 未結案列與 RepairLog／BreakDownLog 結案列；未勾狀態代表全部。標記 Form 的 RepairStart To 誤傳 RepairEnd To。桌機 Oracle profile／可信 DDL metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] PM507 後依功能目錄接續 RPT RTS01、RTB02、RTB01、RTB03，均已完成；繼續盤點清冊下一個未復刻 FunctionKey。
- [ ] 家用端已唯讀確認正式 PostgreSQL YMES 缺少 `TBLPMEQPBREAKDOWNSTATE`、`TBLPMEQPREPAIRLOG`、`TBLPMEQPBREAKDOWNLOG`，repo 也無可信 references。請公司端由原生 Oracle 唯讀匯出三表完整 `DBMS_METADATA.GET_DDL`、欄位 type/precision/scale/null/default、PK/FK/unique/indexes 及 owner/synonym/trigger metadata；確認 RepairLog 對 Breakdown 一對多鍵。只交 schema，不匯出業務資料，也不在 Oracle 建表。交付後家用端再建立正式空表與 PM507 API。

## 前項公司端交付：PM506 設備保養效率查詢（2026-11-26）

- [x] 核對 inline `frmPMPerformance`、`wsPM.LoadPMPerformance`／`LoadSingleTableDistinceData`、`clsPMPlanLog.LoadPMPerformance`；完成 `function:PM:PM PERFORMANCE QUERY` Vue DEV 四組多選雙清單、兩組可選日期、All／PM／Required 類型與 12 欄唯讀效率 Grid。[PM506 規格與 API/schema handoff](docs/modules/PM/設備保養效率查詢_PM506.md)
- [x] Core 合併完工 PM Log 的 current／history detail 與 Required history，Act Done 依下線至完工時間換算小時。標記 WO Finished end-date 分支誤讀 `EstPMDateEnd` 的舊程式疑點。桌機 Oracle profile／可信 DDL metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 當時依清冊接續的 PM507 已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。
- [ ] 家用端唯讀確認 YMES 只有 `tbleqpequipmentbasis`，PM506 查詢所需六表缺少：`TBLPMEQPMAINTENANCEPLANLOG`、`TBLPMSOPBASIS`、`TBLPMWODETAIL`、`TBLPMWODETAIL_HIS`、`TBLPMWOBASIS_HIS`、`TBLPMFREQUENCYBASIS`；repo 無可信 source DDL。請公司端以原生 Oracle 唯讀提供完整 DDL、欄位 type/precision/scale/null/default、PK/FK/unique/indexes、owner/synonym/trigger metadata，及主檔/工單/歷史 detail 的連接鍵與唯一性；只交結構，不匯出業務資料，不在 Oracle 建表。收到後家用端才能建空表與 PM506 API。

## 前項公司端交付：PM505 故障原因統計（2026-11-26）

- [x] 核對 inline `frmBreakDownQuery`、`wsPM.LoadSumOfEQPBreakDown`、`wsEQP.LoadEquipmentType`／`LoadEquipmentBasis`、`clsPMMaintanceLog`；完成 `function:PM:PMBRAEKDOWN QUERY` Vue DEV 查詢條件、摘要 Grid、五種圖表與列印。[PM505 規格與 API/schema handoff](docs/modules/PM/故障原因統計_PM505.md)
- [x] 記錄舊查詢四表內連、Repair Time 篩選實際使用 `RepairEndTime`、設備類型只載 lookup、SQL 字串拼接及重複 RepairLog 可能放大 Count。桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] PM507 已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。
- [ ] 家用端唯讀確認 YMES 缺少 `TBLPMEQPBREAKDOWNLOG`、`TBLPMEQPBREAKDOWNLOGDETAIL`、`TBLPMEQPREPAIRLOG`、`TBLPMBREAKDOWNBASIS`，repo 無可信 source DDL。請公司端由原生 Oracle 唯讀交付四表完整 DDL、欄位 type/precision/scale/null/default、PK/FK/unique/indexes、owner/synonym/trigger metadata；說明 BreakdownSerialNo／BreakDownNo 關聯、RepairLog 一對多與原因主檔狀態。只交結構不匯出業務資料、不在 Oracle 建表；完成後家用端建立空表與參數化統計 API。

## 前項公司端交付：PM504 保養工單歷史資料查詢（2026-11-26）

- [x] 核對 inline `frmPMWoHistory`、`wsPM.LoadPMWoBasis_His`／`LoadPMWoDetail_His`、`wsEQP.LoadEquipmentBasis`、`clsPMBasis`；完成 `function:PM:PMWO HISTORY` Vue DEV 設備雙清單、兩組日期條件、WO Type 與主從 Grid。[PM504 規格與 API/schema handoff](docs/modules/PM/保養工單歷史資料查詢_PM504.md)
- [x] 記錄設備／日期條件經明細子查詢篩主工單、明細依選取的 WONo 延遲載入，以及舊 SQL 字串拼接。桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] PM505–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。
- [ ] 家用端唯讀確認正式 YMES 缺少 `TBLPMWOBASIS_HIS` 與 `TBLPMWODETAIL_HIS`，repo 無可信 source DDL。請公司端由原生 Oracle 唯讀交付兩表完整 DDL、欄位 type/precision/scale/null/default、PK/FK/unique/indexes 及必要 owner/synonym metadata；確認 WONo／WOItemNo 關聯、WOTYPE 值與歷史保留規則。只交結構，不匯出工單資料、不在 Oracle 建表；來源到位後家用端建空表及主從唯讀 API。

## 前項公司端交付：PM503 保養計劃歷史資料查詢（2026-11-26）

- [x] 核對 inline `frmEQPMaintenancePlanHistory`、`wsPM.LoadMaintenancePlanLog`／四組 distinct lookup、`clsPMPlanLog`；完成 `function:PM:PM PLAN HISTORY` Vue DEV 雙清單、日期、執行狀態及唯讀歷史 Grid。[PM503 規格與 API/schema handoff](docs/modules/PM/保養計劃歷史資料查詢_PM503.md)
- [x] 記錄歷史表 inner join Frequency／SOP、CreateDate 升冪排序及舊 Core SQL 字串拼接；桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE。未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] PM504–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。
- [x] 家用端確認 PM503 所需 `TBLPMEQPMAINTENANCEPLANLOG`、`TBLPMFREQUENCYBASIS`、`TBLPMSOPBASIS` 均缺少；三表原生 Oracle DDL／metadata 已合併在上方 PM506 公司端交付項目，避免重複索取。

## 前項公司端交付：PM502 保養日曆設定（2026-11-26）

- [x] 核對 inline `frmPMPlanCalendar`／Designer、自訂 Appointment Dialog、`wsPM.LoadMaintenancePlan`／`LoadEQPPMPlanByEQPType`、`clsPMBasis`；完成 `function:PM:PM CALENDAR` Vue DEV 設備／類別／頻率查詢、Day／Week／Month、雙月導覽、唯讀事件與列印預覽，新增 [PM502 規格與家用端 handoff](docs/modules/PM/保養日曆設定_PM502.md)。
- [x] PM501 日曆按鈕已接同一元件並傳入原始計畫結果。事件不寫回保養計畫；Core 查詢條件使用字串拼接。桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端已唯讀確認 `tbleqpequipmentbasis` 存在，`tblpmeqpmaintenanceplan`、`tblpmfrequencybasis`、`tblpmsopbasis` 缺少；未讀業務資料、未猜建表。
- [ ] 請公司端原生 Oracle 唯讀交付 `TBLPMEQPMAINTENANCEPLAN` 完整 DDL／欄位 metadata／PK-FK-indexes。`TBLPMFREQUENCYBASIS` 與 `TBLPMSOPBASIS` 的 DDL 已列於上方 PM506 交付項目；三表資料不可匯出，Oracle 不建表。家用端收到來源後建空表並完成 PM501／PM502 共用 API。
- [x] PM503–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM501 設備保養計畫查詢（2026-11-26）

- [x] 核對 `frmPMMaintenancePlanQuery`、`wsPM.LoadMaintenancePlan`／distinct lookup、`clsPMBasis.LoadMaintenancePlan`；完成 DEV 三組條件、日期範圍、排序與日曆資料交接。[PM501 規格](docs/modules/PM/設備保養計畫查詢_PM501.md)
- [x] 記錄計畫／頻率／SOP 關聯與字串拼接查詢風險；桌機 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE。

## 前項公司端交付：PM405 設備修復登錄（2026-11-26）

- [x] 核對 THEIL `frmEQPRepairRegister_THEIL_BU1`／Def、`THEIL.wsPM.UpdEQPRepairRegister`，以及標準待修查詢、故障／維修歷史與明細 Service／Core。
- [x] 完成 `function:PM:EQP REPAIR REGISTER` Vue DEV State=1 清單、故障原因明細、Repair Register 表單、有效 Repair Item 選取、時間驗證、狀態／Chamber 假互動；新增 [PM405 規格與家用端 handoff](docs/modules/PM/設備修復登錄_PM405.md)。
- [x] 記錄四張歷史表寫入、EMS 狀態更新、移除待修單及寄信為非原子流程；`RepairState=default(int)` 實為 0，與 -999 註解不一致。UserNo SQL 篩選已註解；EquipmentNo 顯示選擇不會改變序號寫入目標。
- [x] 桌機 Oracle profile 與四張歷史表可信 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] 家用端 2026-11-27 唯讀核對 YMES catalog，PM405 流程六表均不存在、repo 無可信 CREATE DDL；未讀業務資料、未猜建表。
- [ ] 請公司端原生 Oracle 唯讀補交 PM405 獨有的 `TBLPMEQPREPAIRLOGDETAIL` 完整 DDL／欄位 metadata／PK-FK-indexes；`REPAIRBASIS` 已列於上方 PM401–PM403 主檔 DDL 集中項目，`BREAKDOWNSTATE`、`BREAKDOWNLOG`／Detail、`REPAIRLOG` 的共用 source DDL 由 PM507／PM505 集中交付。只交結構，不匯出業務資料、不在 Oracle 建表。家用端取得全套可信結構後再定 EMS／Chamber 交易邊界與 API。
- [x] PM501–PM507 保養查詢均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM404 設備故障登錄（2026-11-26）

- [x] 核對 THEIL 客製 `frmEQPBreakDownRegister_THEIL_BU1`／Def、`wsTHEIL.wsPM` Add／Edit／Confirm、標準 Load／Delete／Detail Service，以及客製／標準 Core。
- [x] 完成 `function:PM:EQP BREAKDOWN REGISTER` Vue DEV 查詢、未確認 State=0 清單、原因明細、Add／Edit／Copy／多選 Delete／Confirm、設備狀態連動假互動；更新 [PM404 規格與家用端 handoff](docs/modules/PM/設備故障登錄_PM404.md)。
- [x] 記錄任一狀態的設備登錄會阻擋同設備再新增、Edit 傳入 DataStamp 但客製 Core 未檢查、父子寫入及確認 EMS／登錄／郵件有部分完成風險。
- [x] 桌機受保護 Oracle profile 與父／子表可信 DDL／metadata 均缺失，未猜 CREATE；未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [x] 家用端 2026-11-27 唯讀確認 `tblpmeqpbreakdownstate` 與 `tblpmeqpbreakdownstatedetail` 均缺少，repo 無可信 DDL；未讀業務資料、未猜建表。
- [ ] 請公司端原生 Oracle 唯讀交付 PM404 獨有的 `TBLPMEQPBREAKDOWNSTATEDETAIL` 完整 DDL／欄位 metadata／PK-FK-indexes；父表 `TBLPMEQPBREAKDOWNSTATE` 由 PM507／PM405 共用來源待辦集中交付。只交結構，不匯出故障資料、不在 Oracle 建表；家用端取得後再核序號、`-9999`／DataStamp、EMS／Chamber，實作原子明細與可重試 API。
- [x] 當時下一項 PM405「設備修復登錄」現已完成；公司端接續 PM501「設備保養計畫查詢」。

## 前項公司端交付：PM403 設備與故障原因對應（2026-11-26）

- [x] 核對 `frmEQPTypeBreakDownMap`／Def、`wsPM.Load/Add/Edit/DelEQPTypeBreakDownMap`、`clsPMBasis`／`clsBasis_UPD`；完成 `function:PM:EQPTYPE BREAKDOWN MAP` Vue DEV 主從查詢、Add／Edit／Delete／Copy。
- [x] 新增 [PM403 規格與家用端 API/schema handoff](docs/modules/PM/設備與故障原因對應_PM403.md)，更新模組索引、選單進度、handoff 與兩端待辦。
- [x] 故障原因選擇器依 `LoadBreakDownBasis` 的 Service 預設 IssueState=2 限定已生效資料；核對 PM404 以設備類型讀取對應供故障登錄勾選。
- [x] 記錄 Edit 使用 DataStamp 版本比對／遞增；舊 Delete 逐筆硬刪但未傳 DataStamp，Service 僅防止兩個條件同時空白，家用端需強制完整組合鍵及引用保護。
- [x] 桌機受保護 Oracle attachment 不存在，repo 無可信 `tblPMEQPTypeBreakDownMap` DDL／metadata；未查 Oracle／未猜 CREATE。公司端未連 PostgreSQL、未實作 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／Oracle metadata、複合鍵／FK 與 PM404 引用後，再實作參數化、版本安全的維護 API 及經核實的 CREATE-only DDL。
- [x] 當時下一項為 PM404「設備故障登錄」；PM404、PM405 現均已完成，公司端接續 PM501「設備保養計畫查詢」。
- [ ] 家用端 2026-11-27 唯讀核對 YMES 已確認 PM401／PM402／PM403 直接表均缺少，repo 無可信 source DDL。請公司端由原生 Oracle 唯讀交付 `TBLPMBREAKDOWNBASIS`、`TBLPMREPAIRBASIS`、`TBLPMEQPTYPEBREAKDOWNMAP` 完整 DDL、欄位 type/precision/scale/null/default、PK/FK/unique/indexes、owner/synonym/trigger metadata；確認 PM403 到 PM401、PM404 對應，以及 PM402 到 PM405 的引用鍵／硬刪限制。只交結構，不匯出業務列、不在 Oracle 建表；完成後家用端建空表與正式 API。

## 前項公司端交付：PM402 維修項目基本資料（2026-11-26）

- [x] 核對 `frmRepairBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveRepairBasis`、`clsPMBasis` 與 `clsBasis_UPD`；完成 `function:PM:REPAIR BASIS` Vue DEV 四狀態查詢、CRUD／Copy、Approve、硬刪／停用。
- [x] 新增 [PM402 規格與家用端 API/schema handoff](docs/modules/PM/維修項目基本資料_PM402.md)，更新模組索引、選單進度、handoff 與兩端待辦。
- [x] 核對客製 PM405 設備修復登錄只載入 IssueState=2，顯示 RepairNo／RepairName；舊硬刪未帶 DataStamp、簽核完成／退回 SQL 不更新版本／稽核。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可信 `TBLPMRepairBasis` DDL／metadata；未查 Oracle／未猜 CREATE。公司端未連 PostgreSQL、未實作 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema／Oracle metadata 及 PM405 登錄／明細引用，再實作參數化、併發安全的維護／簽核 API與經核實的 CREATE-only DDL。
- [x] 當時下一項 PM403「設備與故障原因對應」已完成；另有 PM_ACCPLAN 同 FunctionKey，已按功能名稱／FormName 區分。

## 前項公司端交付：PM401 故障原因基本資料（2026-11-26）

- [x] 核對 `frmBreakDownBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveBreakDownBasis`、`clsPMBasis` 與 `clsBasis_UPD`；完成 `function:PM:BREAKDOWN BASIS` Vue DEV 查詢、四狀態、CRUD／Copy、Approve、硬刪／停用。
- [x] 新增 [PM401 規格與家用端 API/schema handoff](docs/modules/PM/故障原因基本資料_PM401.md)，更新模組索引、選單進度、handoff 與兩端待辦。
- [x] 記錄 PM403／PM404 會讀取故障原因主檔；舊硬刪未傳 DataStamp、簽核完成／退回 SQL 未更新版本及稽核欄。DEV 假資料 key 為 `ymes.dev.pm.breakdown-basis.v1`。
- [x] 桌機指定受保護 Oracle profile 不存在，repo 無可信 `TBLPMBreakDownBasis` DDL／metadata；未查 Oracle／未猜 CREATE。公司端未連 PostgreSQL、未實作 API/schema、未 build／test／browser。
- [ ] 家用端核 live schema、Oracle metadata 與 PM403／PM404 引用規則，再實作參數化、併發安全的查詢／維護／簽核 API 及經核實的 CREATE-only DDL。
- [x] 當時下一項 PM402、PM403 均已完成；PM404、PM405 亦已完成，公司端現接續 PM501「設備保養計畫查詢」。

## 前項公司端交付：PM303 保養工單完成與回報（2026-11-26）

## 公司端最新交付：PM303 保養工單完成與回報（2026-11-26）

- [x] 核對 `frmPMWoFinish`／Def、`wsPM.RepayForWoDetail`、`clsPMBasis.RepayForWoDetail` 與工單全數完成搬移歷史流程；完成 `/YMES/PM/WorkOrderFinish` DEV 查詢、主從明細、SOP Detail、逐項／整張回報。
- [x] 新增 [PM303 規格與家用端 API/schema handoff](docs/modules/PM/保養工單完成與回報_PM303.md)，更新模組索引、選單進度、handoff 與兩端 TODO。
- [x] DEV 共用 PM301／PM302 工單與 PlanLog 假資料；模擬 WOStatus=3、ExecuteState 3→4、整單完工後搬移本機歷史與 EQP 狀態。
- [x] 記錄 WinForms 對早於 ReleaseDate 的完成時間只提示仍送出；家用端 API handoff 要求拒絕。桌機無受保護 Oracle profile、直接表 DDL／metadata 未取得，未猜 CREATE。
- [x] 家用端已於 2026-11-27 以 PPK／SSH 唯讀確認 PM303 所需工單、History、PlanLog、設備狀態表皆缺少；詳 [家用端查核與待辦](todolist_homepc.md)。
- [ ] 公司端 DDL 交付後，家用端建立空表並交易式實作明細／PlanLog 回報、全單歷史歸檔與可重試 EQP 狀態更新。
- [x] 當時下一項 PM401 已完成；公司端接續 PM402「維修項目基本資料」。

## 前項公司端交付：PM302 保養工單下線（2026-11-26）

- [x] 核對 `frmPMWORelease`、`wsPM.ReleaseWoDetail`、`clsPMBasis.ReleaseWoDetail`；完成 `/YMES/PM/WorkOrderRelease` DEV 多條件查詢、主從 Grid、狀態篩選、SOP 檢視、Release／Release All。
- [x] 新增 [PM302 規格與家用端 API/schema handoff](docs/modules/PM/保養工單下線_PM302.md)，更新規格索引、選單清冊、handoff 與兩端待辦。
- [x] DEV 共用 PM301 工單／PlanLog 假資料，下線會更新明細狀態、PM PlanLog ExecuteState、設備 PM 累計及假設備狀態。
- [x] 桌機無受保護 Oracle profile，repo 無可核實直接表 DDL／metadata；未連 MESTEST、未猜 CREATE。未連 YMES PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [x] 家用端已於 2026-11-27 以 PPK／SSH 唯讀確認 PM302 所需工單、PlanLog、設備狀態及設備類型 SOP 對應表皆缺少；詳 [家用端查核與待辦](todolist_homepc.md)。
- [ ] 公司端 DDL 交付後，家用端建立空表並實作交易式冪等下線 API、PlanLog 與設備累計更新，定義 EQP／Chamber 狀態一致性。
- [ ] 當時下一項 PM303「保養工單完成與回報」現已完成；公司端接續 PM401「故障原因基本資料」。

## 前項公司端交付：PM301 開立保養工單（2026-11-26）

- [x] 核對 `frmPMWoBasis`／Create／Detail／SOP Detail、`wsPM`、`clsPMBasis`／`clsBasis_UPD` 與 `clsIssue`；完成 `/YMES/PM/WorkOrderBasis` DEV 主從查詢、PM 計畫選取開單、計畫移入 PlanLog、狀態簽核／刪除、未凍結明細編修與 SOP／工具／備品檢視。
- [x] 新增 [PM301 規格與家用端 API/schema handoff](docs/modules/PM/開立保養工單_PM301.md)。已記錄可見 PM Work Order、隱藏 Required Work Order 分頁、IssueState／WOStatus、EWyyMM#### 編號及計畫消耗交易要求。
- [x] 桌機沒有受保護 Oracle profile，repo 無可核實 PM Work Order／Plan Log DDL；未查 Oracle、未猜 CREATE。DEV 使用 localStorage 假資料，未連 YMES PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [x] 家用端已於 2026-11-27 以 PPK／SSH 唯讀確認 PM301 所需工單、History、計畫、PlanLog 與設備類型 SOP 對應表皆缺少；詳 [家用端查核與待辦](todolist_homepc.md)。
- [ ] 公司端 DDL 交付後，家用端建立空表並交易式建立工單、明細、PlanLog 並消耗活動計畫；實作核准／下線及 DataStamp API。
- [x] PM301 與當時累積的公司端待同步工作已正常 commit/push，提交 `21cca14`。

## 公司端補交：IV302／IV303／IV304 原生 Oracle DDL 與 metadata

- [ ] 在公司端受保護的 MESTEST Oracle profile 可用時，只讀匯出 `TBLINVMATERIALWIPRETURNBASIS`、`TBLINVMATERIALWIPRETURNDETAIL`、`TBLINVMTLWIPRETURNCOMP` 的 Oracle `CREATE TABLE`、欄位 metadata、PK／FK／unique constraint、index、default 與 trigger；三個功能共用這組退料單表。不得查業務資料列或執行 Oracle DDL／DML。
- [ ] IV304 額外核對並補 repo 尚缺的 `TBLINVRAWINVENTORYCOMPONENT`、`TBLINVTEMP_COMPONENT`、`TBLINVWIP_RAW_COMPONENT` 原生 `CREATE TABLE` 與欄位／PK／FK／unique／index／default／trigger metadata；`TBLINVRAWINVENTORY`／`TBLINVRAWINVENTORYLOC` 已列於下方 IV201 補件項目，請同一輪回覆結果，避免重複查詢。家用端已依可信 repo references 將 WP201／WP604／OE 支援表建成空表，這些表不需重複匯出；Core 其餘元件來源先逐名核對 references，只有確實沒有可信 source DDL／metadata 的表才補交。
- [ ] 將來源 SQL、metadata 與 MESTEST owner／查詢日期寫入 `database/reference/` 及相關 INV 模組文件；CREATE-only PostgreSQL 參照須依 Oracle 真實鍵、型別、nullable/default 與 index 產生。若 profile 仍不可用，逐表註明未取得，不得依舊 Core SQL 猜結構。


## 公司端最新交付：PM204 設備定次定時保養設定（2026-11-26）

- [x] 核對 `frmFixedTimesSetUp`／Def／Def_EQP、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/FixedTimesSetup` DEV 類型 CRUD／Copy／Delete、設備列編輯及 SET 清單重建。
- [x] 新增 [PM204 模組規格與家用端 API/schema handoff](docs/modules/PM/設備定次定時保養設定_PM204.md)，更新規格索引、選單清冊、handoff 與兩端待辦。
- [x] 記錄 TypeCode=1 類型預設／TypeCode=0 設備覆寫、QtyType 次數／小時／分鐘、DataStamp；舊 SET Service 先刪後逐筆重建非原子，停用 AutoCreateWo 可能未清 PMSOPNo。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可核實 `TBLPMFIXEDTIMESPMBASIS` DDL／索引；未查 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live schema／Oracle metadata；交易式實作 SET、參照驗證、併發保護及設定刪除。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM110、PM201–PM204 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。當時下一項 PM301，現已完成；PM302／PM303 也已完成，當前接續 PM401。

## 前項公司端交付：PM203 設備定量保養設定（2026-11-26）

- [x] 核對 `frmFixedQuantitySetUp`／Def／Def_EQP、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；完成 `/YMES/PM/FixedQuantitySetup` DEV 類型 CRUD／Copy／Delete、設備列編輯及 SET 清單重建。
- [x] 新增 [PM203 模組規格與家用端 API/schema handoff](docs/modules/PM/設備定量保養設定_PM203.md)，更新規格索引、選單清冊、handoff 與兩端待辦。
- [x] 記錄 TypeCode=1 類型預設／TypeCode=0 設備覆寫、DataStamp；舊 SET Service 先刪後逐筆重建非原子，停用 AutoCreateWo 可能未清 PMSOPNo。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可核實 `TBLPMFIXEDQTYPMBASIS` DDL／索引；未查 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live schema／Oracle metadata；交易式實作 SET、參照驗證、併發保護及設定刪除。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對、保留家用端變更，再正常 commit/push PM101–PM110、PM201–PM203 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。當時下一項為 PM204，現已完成。

## 前項公司端交付：PM202 保養計劃變更（2026-11-26）

- [x] 核對 `frmEQPMaintenancePlanAdjust`／Def、`wsPM.Load/Edit/MoveEQPMaintenancePlan`、`clsPMBasis`；完成 `/YMES/PM/MaintenancePlanAdjust` DEV 月曆查詢、改期及取消轉歷史互動。
- [x] 新增 [PM202 模組規格與家用端 API/schema handoff](docs/modules/PM/保養計劃變更_PM202.md)，更新規格索引、選單清冊、handoff 與兩端待辦。
- [x] 發現舊 Core 取消流程新增 PlanLog 後會刪除相同歷史列；DEV 保留預期取消歷史，家用端須修正交易流程。
- [x] 桌機受保護 Oracle profile 不存在，repo 無可核實計畫／歷史 DDL；未查 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live schema／Oracle metadata、主鍵／索引／日期精度；實作有界查詢、併發保護改期、交易式取消並保留 `ExecuteState=0` 歷史。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對、保留家用端變更，再正常 commit/push PM101–PM110、PM201–PM203 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。當時下一項為 PM203，現已完成。

## 前項公司端交付：PM201 設備保養標準程序（2026-11-26）

- [x] 核對 `frmEQPTypeSOPBasis`／Def、`PM_EQPTypeSOPBatchCopy`、`wsPM.Load/Add/Edit/DelEQPTypeSOPBasis`／`ExeEQPTypeSOPBatchCopy`、`clsPMBasis`／`clsBasis_UPD`。
- [x] 完成 `/YMES/PM/EquipmentTypeSopBasis` DEV 查詢、CRUD／Copy、年度／設備類型／頻率／SOP／設備狀態查找、計畫刪除轉歷史與年度批次複製互動；接入「設備 PM 設定」選單。
- [x] 新增 [PM201 模組規格與家用端 API/schema handoff](docs/modules/PM/設備保養標準程序_PM201.md)，更新規格索引、清冊進度、handoff 和兩端 TODO。
- [x] PM201 沒有 IssueState／Approve；Plan Data／Plan Set 是獨立外部視窗，本次為唯讀樣例／摘要；批次排程用 DEV 參照近似。
- [x] Oracle profile 在目前桌機已知路徑不存在，Repo 沒有可核實的 `tblPMEQPTypeSOPBasis` DDL；未連 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live PostgreSQL schema、Oracle metadata、年度／參照／計畫表 PK/FK／索引及 timestamp／serial 精度；交易式建立／修改／刪除（含計畫轉歷史）、批次生成 API，明確處理部分成功與重跑。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對、保留家用端變更，再正常 commit/push PM101–PM110、PM201 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。當時下一項為 PM202，現已完成。

## 前項公司端交付：PM110 工具基本資料（2026-11-26）

- [x] 核對 `frmEQPToolBasis`／Def、`wsEQP.Load/Add/Edit/Del/ApproveToolBasis`、`clsToolBasis`／`clsBasis_UPD`。
- [x] 完成 `/YMES/PM/ToolBasis` DEV 四狀態 CRUD／Copy／核准／刪除，接入 PM 選單路由；PM108 Tool Used lookup 改讀此頁假資料 key。
- [x] 新增 [PM110 模組規格與家用端 API/schema handoff](docs/modules/PM/工具基本資料_PM110.md)，更新規格索引、選單進度、handoff 和兩端 TODO。
- [x] 記錄 `TOOL BASIS` IssueNo 直接 Active／Pending；硬刪舊 Core 未檢查 PM108 Tool Used 引用；ToolName 參數 XML Type 誤標 Integer 但 Service 讀字串。
- [x] repo 有 `tbleqptoolbasis` CREATE 草稿，欄位註解明標推測，未視為 Oracle metadata；桌機 Oracle profile 不存在，未查 Oracle／未新增 CREATE SQL。
- [ ] 家用端核 live PostgreSQL schema／Oracle source metadata、PK/FK／索引／DataStamp，處理 PM108 Tool Used 引用；建立參數化 bounded API 與正式 Issue workflow。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端變更，再正常 commit/push PM101–PM110、PM201 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。此段為當時進度快照；PM202、PM203 已完成，現依清冊續做 PM204。

## 前項公司端交付：PM109 標準作業程序（2026-11-26）

- [x] 核對 `frmSOPBasis`／Def、SOP Detail／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`。
- [x] 完成 `/YMES/PM/SopBasis` DEV 主檔四狀態 CRUD／Copy／核准／刪除、PM108 保養項目步驟 lookup 與步驟 CRUD／Copy；接入 App 選單／路由。
- [x] 新增 [PM109 模組規格與家用端 API/schema handoff](docs/modules/PM/標準作業程序_PM109.md)，更新規格索引、選單進度、handoff 及兩端 TODO。
- [x] 記錄 SOP File Path 只存客戶端路徑字串；Copy 主檔與 Copy 步驟為分開 Service 呼叫；IssueNo `SOP BASIS` 控制 Active／Pending。步驟 Add Service 把序號轉整數，Edit 保留一位小數；Core 重排呼叫已註解。
- [x] `tblPMSOPBasis`／`tblPMSOPDetail` 業務 DDL／metadata 未取得；公司桌機 Oracle profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 live schema、主從 FK／唯一鍵／精度與 DataStamp 條件，交易式實作 SOP＋steps Copy／Delete、參數化 bounded API 及正式 Issue workflow；確認 SOP 檔案要沿用路徑文字或另訂受控儲存。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端變更，再正常 commit/push PM101–PM109 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。此段為當時進度快照；PM202、PM203 已完成，現依清冊續做 PM204。

## 前項公司端交付：PM108 預防保養項目資料（2026-11-26）

- [x] 核對 `frmMaintenanceItem`／Def、Tool Used／Substitution Used inline Form／Def、`wsPM`／`wsEQP`／`wsSYS`、`clsPMBasis`／`clsBasis_UPD`。
- [x] 完成 `/YMES/PM/MaintenanceItem` DEV 主從畫面：主檔四狀態 CRUD／Copy／核准／刪除，下方 Tool Used 與 Substitution Used 明細各自 CRUD／Copy；接入 App 選單／路由。
- [x] 新增 [PM108 模組規格與家用端 handoff](docs/modules/PM/預防保養項目資料_PM108.md)，更新規格索引、選單進度、handoff 與兩端 TODO。
- [x] 記錄主檔硬刪在 Core 同批刪兩種明細；複製主檔後分別複製兩種子表，Service 空 catch 可吞明細複製錯誤；父列任何狀態都能開明細維護。
- [x] IssueNo 為 `MAINTENANCE ITEM`；MaintainNo／PMJobNo 與替代備品 lookup 沒有 Active-only 篩選；Workflow 最後 SQL 未更新 DataStamp／audit。
- [x] 三張業務表 DDL／metadata 未在 repo 找到；桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 live PostgreSQL schema／migration、三表複合鍵與 MaintainNo／PMJobNo／備品引用；交易式實作 bounded API、原子主從 Copy／Delete、父狀態保護與正式 Issue workflow。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端變更，再正常 commit/push PM101–PM109 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。PM109 已接續完成，下一項 PM110「工具基本資料」。

## 前項公司端交付：PM107 預防保養維護方式設定（2026-11-25）

- [x] 核對 `frmMaintenanceType`／`frmMaintenanceTypeDef`、`wsPM.Load/Add/Edit/Del/ApproveMaintenanceTypeBasis`、`clsPMBasis` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/PM/MaintenanceType` DEV 四狀態、MaintainNo 搜尋、主檔 CRUD／Copy／刪除／核准，接入 App 選單與路由。
- [x] 新增 [PM107 模組規格與家用端 handoff](docs/modules/PM/預防保養維護方式設定_PM107.md)，更新索引、選單進度、handoff 與兩端 TODO。
- [x] 記錄 IssueNo `MAINTENANCE TYPE`、direct Active／Pending 流程，以及 PM108 `tblPMMaintenanceItemBasis` 使用 MaintainNo Join 的引用；批次逐筆可能部分成功，workflow 最終 SQL 未更新 DataStamp／audit。
- [x] 業務 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 live schema、MaintainNo 引用與 FK／硬刪政策；交易內實作參數化查詢、DataStamp／audit 一致更新與正式 Issue workflow。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端變更，再正常 commit/push PM101–PM107 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。PM108、PM109 已接續完成，下一項 PM110「工具基本資料」。

## 前項公司端交付：PM106 工作形式設定（2026-11-25）

- [x] 核對 `frmJobType`／`frmJobTypeDef`、`wsPM.Load/Add/Edit/Del/ApproveJobTypeBasis`、`clsPMBasis` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/PM/JobType` DEV 四狀態、PMJobNo 搜尋、主檔 CRUD／Copy／刪除／核准，接入 App 選單與路由。
- [x] 新增 [PM106 模組規格與家用端 handoff](docs/modules/PM/工作形式設定_PM106.md)，更新索引、選單進度、handoff 與兩端 TODO。
- [x] 確認 `JOB TYPE` IssueNo；沒有 mapping/detail 時直達 Active，有流程時 Pending；批次逐筆可部分成功，workflow 最後狀態 SQL 未更新 DataStamp／audit。
- [x] 導覽快照僅確認 `tblPMJobTypeBasis` 名稱；業務 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 live PostgreSQL schema、PMJobNo 引用與硬刪策略；在交易內實作參數化 bounded query、DataStamp／audit 一致更新及正式 Issue workflow。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端變更，再正常 commit/push PM101–PM106 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。下一項依 FunctionKey 為 PM108「預防保養項目資料」。

## 前項公司端交付：PM105 備品群組資料（2026-11-25）

- [x] 核對 inline Designer `frmSubstitutionGroup`／`frmSubstitutionGroupBasisDef`、`wsPM` GroupBasis／GroupDetail methods、`clsPMBasis` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/PM/SubstitutionGroup` DEV：GroupNo 查詢、主檔 CRUD／Copy／Delete、同類別 Active 備品左右移動及群組成員儲存；接入 App 選單／路由。
- [x] 新增 [PM105 模組規格與家用端 handoff](docs/modules/PM/備品群組資料_PM105.md)，更新 Module Index、選單進度與兩端 TODO。
- [x] 記錄群組類別變更會刪光成員、Core 阻擋一個備品加入不同群組；多群組儲存逐筆套用 ActiveRow 的名單、Core 未驗類別，Copy 另一次呼叫且 Service 會吞掉複製例外。
- [x] 選單 snapshot 的 IssueTable 為 NULL；兩張業務表 DDL／metadata 未在 repo 找到，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 PostgreSQL schema／migration、群組及成員的 unique／FK；API 交易內驗 Active、類別相符、跨群組唯一、DataStamp 與 Copy／Delete 全有全無。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端修改，再正常 commit/push PM101–PM105 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。下一項依 FunctionKey 為 PM107「預防保養維護方式設定」。

## 前一項公司端交付：PM104 備品基本資料（2026-11-25）

- [x] 核對 inline Designer `frmSubstitutionBasis`／`frmSubstitutionBasisDef`／`frmSubstitutionVendorMapDef`、`wsPM` Basis／VendorMap methods、`clsPMBasis` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/PM/SubstitutionBasis` DEV 主從畫面：四狀態、SubstitutionNo 查詢、主檔 CRUD／複製／簽核／刪除、VendorMap 子表 CRUD；接入 App 選單與路由。
- [x] 新增 [PM104 模組規格與家用端 handoff](docs/modules/PM/備品基本資料_PM104.md)，更新規格索引、選單進度與兩端 TODO。
- [x] 記錄硬刪 Basis 會刪 VendorMap 與 SubstitutionGroupDetail；複製分成 Basis Add、VendorMap Copy 兩個 Service 呼叫，且 Copy Service 會吞掉 Core 複製例外；PM103／PM104 共用 Property 代碼檢查均已註解。
- [x] 導覽 seed 可確認 PM104 FunctionKey 與 `tblPMSubstitutionBasis` 名稱；桌機受保護 Oracle profile 不存在，三張業務表 DDL／metadata 未取得，未猜 CREATE SQL。
- [ ] 家用端核 PostgreSQL live schema／migration 與 Basis、VendorMap、GroupDetail 外部引用；交易式處理 Copy、明確確認硬刪政策及共用 Property 代碼唯一性。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端修改，再正常 commit/push PM101–PM104 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。下一項依 FunctionKey 為 PM105「備品群組資料」。

## 前一項公司端交付：PM103 備品類別資料（2026-11-25）

- [x] 核對 `frmSubstitutionType`／Def、`wsPM.Load/Add/Edit/Del/ApproveSubstitutionType`、`clsPMBasis` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/PM/SubstitutionType` DEV：SubstitutionType 搜尋、四狀態頁籤、trim／uppercase、新增／修改／複製／刪除／核准假互動；接入 App 選單／路由。
- [x] 新增 [PM103 模組規格與 API/schema handoff](docs/modules/PM/備品類別資料_PM103.md)，更新 Module Index 與清冊進度。
- [x] 記錄 Core 中與 `tblPMSubstitutionBasis.SubstitutionNo` 共用 Property 識別的重複檢查目前已註解；硬刪只刪 type master，批次操作逐筆呼叫可能部分成功。
- [x] 選單 seed 僅能確認 `TBLPMSUBSTITUTIONTYPE` 表名；桌機受保護 Oracle profile 不存在，實際 DDL／metadata 未取得，未猜 CREATE SQL。
- [ ] 家用端核 PostgreSQL live schema／migration 與 SubstitutionBasis／SubstitutionGroup／MaintenanceItem 引用；交易式驗證共用代碼空間，參數化查詢與 DataStamp 寫入。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端修改，再正常 commit/push PM101–PM103 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。下一項依 FunctionKey 為 PM104「備品基本資料」。

## 公司端最新交付：PM102 備品供應商基本資料（2026-11-25）

- [x] 核對 `frmSubstitutionVendor`／Def／ContactorDef、`wsPM` Vendor／Contactor methods、`clsPMBasis` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/PM/SubstitutionVendor` DEV：Vendor 狀態查詢、主檔 CRUD／複製／簽核／刪除、Contactor 複合鍵子表 CRUD／複製及 Email 預覽；接入 App 選單／路由。
- [x] 新增 [PM102 模組規格與 API/schema handoff](docs/modules/PM/備品供應商基本資料_PM102.md)，更新 Module Index 與清冊進度。
- [x] 記錄主表、聯絡人表、備品對應表的連帶刪除；完整 Vendor copy 分開新增主檔／複製聯絡人兩次呼叫；批次子列失敗可部分完成；Mail handler 使用共用舊列變數。
- [x] 選單 seed 僅能確認 `tblPMSubstitutionVendor` 主表名；主表／聯絡人／備品對應可信 DDL／metadata 未取得，受保護 Oracle profile 不存在，未猜 CREATE。
- [ ] 家用端先核三表 PostgreSQL live schema／migration；按確認的 FK／引用設計交易式 copy/delete，核實 VendorMap 是否允許由 Vendor hard delete 自動移除。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端修改，再正常 commit/push PM101／PM102 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。下一項依 FunctionKey 為 PM103「備品類別資料」。

## 公司端最新交付：PM101 頻率基本資料（2026-11-25）

- [x] 核對 `frmFrequencyBasis`／`frmFrequencyBasisDef`、`wsPM.Load/Add/Edit/Del/ApproveFrequencyBasis`、`clsPMBasis` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/PM/FrequencyBasis` DEV：FrequencyNo 搜尋、四種 IssueState 篩選、固定週期輸入、新增／修改／複製／刪除／核准假互動；接入 App 選單與路由。
- [x] 新增 [PM101 模組規格與 API/schema handoff](docs/modules/PM/頻率基本資料_PM101.md)，更新 Module Index 與清冊進度。
- [x] 記錄 FixedType 0–3 編碼、FrequencyNo+DataStamp 更新、Issue Management 決定直接 Active 或 Pending；舊查詢以字串組 SQL 且無穩定排序／分頁。
- [x] 選單 seed 僅能確認 `TBLPMFREQUENCYBASIS` 表名；桌機受保護 Oracle profile 不存在，實際 DDL／metadata 未取得，未猜 CREATE SQL。
- [ ] 家用端先核 PostgreSQL live schema／migrations；再按確認過的欄位實作參數化分頁查詢、版本化修改／簽核／刪除命令及正式簽核流程；目前證據不足以提供 CREATE-only。
- [ ] Git sync pending：`.git` 目前唯讀；恢復後先 fetch 比對並保留家用端修改，再正常 commit/push PM101 與所有未推內容，不可 force push。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。下一步掃描 PM 清冊中尚未復刻且有可讀來源的功能。

## 公司端最新交付：IV602 不良品入庫（2026-11-25）

- [x] 核對 frmINVSCRIn／frmINVSCRInDef inline Form／Designer、wsINV／wsSYS 與 clsInventory；確認 IV602 草稿維護和 IV601 Source=40 確認／過帳入口分離。
- [x] 完成 /YMES/INV/ScrIn DEV：State=0 草稿查詢、三種 TurnType 來源列、取號、單頭新增／修改、BookingFlag 模擬、State=-1 作廢及 Detail 檢視；接入 App 選單／路由。
- [x] 新增 [IV602 模組規格與家用端 handoff](docs/modules/INV/不良品入庫_IV602.md)，更新 Module Index 與 INV 清冊進度。
- [x] 四張 SCR In 單據表 Oracle MESTEST DDL／metadata 與 CREATE-only 已沿用 2026-11-19 唯讀取得的 WP603 參考；IV601 SCR Inventory 目標表 DDL 仍缺，桌機 profile 不可用，未猜 CREATE。
- [x] 記錄 InputDate 顯示為 ConfirmDate、Source=TurnType、Component 按 LotSerial 彙總、作廢保留 Basis／detail 並解除來源 BookingFlag；舊 ComponentNo-only 編輯回選有錯列風險。
- [ ] 家用端先核 PostgreSQL live schema，再實作父單授權／bounded paging；新增／修改／作廢需交易內重驗預約並原子寫入，修正 Component 完整鍵，IV601 Source=40／ExeSCRIn 獨立處理。
- [ ] Git sync pending：恢復 .git 寫入／auto-review 後 fetch 比對、保留家用端變更，再正常 commit/push IV602 與全部待推項目；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署，未執行 build／test／browser。下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

## 前一項公司端交付：IV601 報廢倉庫房資料（2026-11-25）

- [x] 核對 inline frmINVSCRInventory／Designer、同頁 frmINVSCRInConfirm、wsSMD.LoadInventoryBasis、wsSYS.LoadBin、wsINV.LoadSCRInventory／LoadSCRInventoryComponent／LoadSCRInventoryFailBin／DelSCRInventory 與 clsInventory。
- [x] 完成 /YMES/INV/ScrInventory DEV：InventoryType=3 查詢、SCR Inventory Grid、Component 優先／FailBin fallback、BinOrder 動態欄、批次刪除確認及 SCR In Source=40 假交易排程；新增 IV601 規格與家用端 handoff，接入 App 選單／路由及 Module Index。
- [x] 記錄刪除鍵 (InventoryNo, LotSerial)、Core 依序刪除 Component／FailBin／主列，沒有狀態／預約檢查；舊查詢無排序／分頁且 SQL 字串串接，多列逐筆呼叫可能部分成功。
- [x] TBLINVSCRINVENTORY／Component／FailBin 缺可信同版 Oracle DDL／metadata；受保護桌機 profile 不可用，未連 Oracle、未猜 CREATE。SCR In Confirm 只排 Source=40 任務並逐筆設 reverse lock，不直接入帳。
- [ ] 家用端核 live PostgreSQL schema；主列要求授權 InventoryNo、bounded paging，子列要求完整父鍵，刪除在交易內重查並原子清除，Source=40 排程需冪等且由下游執行入庫。
- [ ] Git sync pending：恢復 .git 寫入／auto-review 後 fetch 比對、保留家用端變更，再正常 commit/push IV601 與全部待推項目；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署，未執行 build／test／browser。IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

> **Git 同步待處理（2026-11-25）**：IV503、IV212、IV204、IV209、IVB01、IV301、IV305、IV306、IV307、IV401、IV402、IV403、IV404、IV405、IV406、IV407、IV601 與 IV602 尚未 commit/push。D:\YMES\.git 由 managed filesystem 設為唯讀，git add 回報 Permission denied；先前 git fetch origin 的 auto-review 服務回覆 503，尚未取得 remote 狀態。權限／reviewer 恢復後，先 fetch 比對 remote、保留家用端變更，再正常 commit/push；不可 force push。

## 公司端最新交付：IV406 半成品出庫單記錄（2026-11-25）

- [x] 核對 inline `frmINVSEMIOutLog`、`wsINV.LoadINVSEMIOutBasis/LoadINVSEMIOutDetailAndComponent`、`clsInventory` 及 IV403／IV401 分工。
- [x] 完成 `/YMES/INV/SemiOutLog` 唯讀 DEV 與 [IV406 規格](docs/modules/INV/半成品出庫單記錄_IV406.md)：單號／庫房／State／CreateDate／INVDate、Basis／Detail／Component 展開。
- [x] INVDate 依 `TBLINVTransactionLog.Source=21` 的 CreateDate 篩單號，不以 ConfirmDate 代替；舊 Core 無排序／分頁，無條件可讀大量資料。
- [x] 三張出庫表沿 IV403；沒有可信同版 DDL／metadata、桌機 profile 不可用，未猜 CREATE；唯讀 IV406 不需新表。
- [x] IV405 選單／路由已接至 IV503 共用入庫記錄頁，詳 [IV503 共用規格](docs/modules/INV/成品入庫單記錄_IV503.md)。
- [ ] 家用端沿 IV403／WP605 核 live PostgreSQL schema；加入 Source=21 TicketNo 交易日期篩選、父單授權、參數化 bounded paging，避免 Log join 造成重複單頭。
- [ ] Git sync pending：恢復 `.git` 寫入／auto-review 後 fetch、比對 remote、保留家用端變更，再正常 commit/push IV406／IV405 與所有未同步模組；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未做正式 API、未部署、未執行 build／test／browser。IV103 已完成；IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

## 公司端最新交付：IV407 半成品進料單記錄（2026-11-25）

- [x] 核對 inline `frmINVSEMIInLog`、`wsINV.LoadINVSEMIInBasis/LoadINVSEMIInDetailAndComponent`、`clsInventory`；固定 Source=0 外購記錄查詢。
- [x] 完成 `/YMES/INV/SemiInLog` 唯讀 DEV，含 SEMIInNo／Inventory／State／CreateDate／InputDate 查詢、Basis、Detail 與 Component；新增 [IV407 規格與 API handoff](docs/modules/INV/半成品進料單記錄_IV407.md) 並接入 App 選單／路由。
- [x] 記錄 InputDate 顯示名 ConfirmDate、State -1=Scrap、Detail Component relation 僅 `(SEMIInNo, LotNo)`、Core 沒排序／分頁且空條件可大量回傳。
- [x] 沿用 IV404 三表；沒有可信同版 Oracle DDL／metadata，桌機 profile 不可用，未猜 CREATE。IV407 是唯讀查詢，不新增表。
- [ ] 家用端沿 IV404 live schema 做授權父單查詢、Source=0 條件、Inventory ACL、穩定排序／bounded paging；明確處理 InputDate→ConfirmDate、日期時區／結束日與 Component join key。
- [ ] Git sync pending：恢復 `.git` 寫入／auto-review 後 fetch 比對 remote、保留家用端變更，再正常 commit/push IV407 與所有未同步模組；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build／test／browser。IV406 已完成，IV405 共用頁路由已補；IV103 已完成；IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

## 公司端最新交付：IV404 開立半成品進料單（2026-11-25）

- [x] 核對 `frmINVSEMIIn`／BasisDef／DetailDef inline Designer、`wsINV` 單頭與明細 Load／Add／Edit／Delete、`clsInventory`／`clsBasis_UPD` 及 IV401 確認入口。
- [x] 完成 `/YMES/INV/SemiIn` DEV Source=0／State=0 外購草稿查詢、單頭／明細 CRUD、半成品庫房／Product／Locator／Unit 假 Lookup、Component 手動輸入及刪除確認。
- [x] 新增 [IV404 規格與家用端 API／schema handoff](docs/modules/INV/開立半成品進料單_IV404.md)，接入 App FunctionKey／路由並更新 Module Index 與選單進度。
- [x] 記錄 CustomerLotNo→LotNo／BaseLotNo、Product 目前版、Component 單位換算 GoodQty、VB `CInt(Qty)` 筆數規則。正式入庫由 IV401 `ExeSEMIIn` 執行，IV404 不過帳。
- [x] 三張 SEMI In Basis／Detail／Component 表沒有可信同版 Oracle DDL／metadata；桌機受保護 profile 不可用，未猜 CREATE SQL。家用端須先核 PostgreSQL live schema 再決定 CREATE-only migration。
- [ ] 家用端以父單號限制 Detail／Component 查詢，參數化並 bounded query；交易中驗證 State=0／Source=0、Product／Inventory／Locator／Unit Transfer，使用 DataStamp 原子編輯／刪除，確認流程與 IV401 庫存入帳一致。
- [ ] Git sync pending：恢復 `.git` 寫入／auto-review 後 fetch 比對 remote，保留家用端變更，再正常 commit/push IV404 及所有未同步模組；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未做正式 API、未部署、未執行 build／test／browser。IV407、IV406 已接續完成；IV103 已完成；IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

## 公司端最新交付：IV403 開立半成品出庫單（2026-11-25）

- [x] 核對 `frmINVSEMIOut`、BasisDef／DetailDef inline Designer、`wsINV.Load/Add/Edit/DelINVSEMIOutBasis/Detail`、`clsInventory` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/INV/SemiOut` DEV State=0 草稿查詢、單頭／明細 CRUD、來源 Lot／Locator 假 Lookup、Component 整批帶入、刪除確認及假報表列印預覽。
- [x] 新增 [IV403 規格與家用端 handoff](docs/modules/INV/開立半成品出庫單_IV403.md)，接入 App 選單／路由並更新 Module Index、MES menu progress 與兩端 TODO。
- [x] 記錄 State=0／DataStamp、MO Material List／替代料驗證、HaveLevel／HaveComponent Qty 鎖定、Component 預約使用完整 Inventory／Lot／Locator／Component key。IV403 只維護草稿，過帳由 IV401 確認 Form 負責。
- [x] 出庫單 Basis／Detail／Component 沒有可信同版 Oracle DDL／metadata；桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。SEMI Inventory／Component 與 Lot State 參考沿 WP201／WP604／WP101，家用端需核 live keys。
- [ ] 家用端先核 live PostgreSQL 是否已有出庫三表；缺少才做 CREATE-only migration；以單一交易驗證可用量、MO／替代料、狀態版本及 Component reservation，並與獨立確認流程一致。
- [ ] Git sync pending：`.git` 寫入／auto-review 恢復後 fetch、比對 remote、保留家用端變更並正常 commit/push IV403 與前列未同步模組；不可 force push。
- [x] 公司端未連 PostgreSQL、未建立 schema／migration、未做正式 API、未部署、未執行 build/test/browser。下一項 IV404。

## 公司端最新交付：IV401 半成品庫庫房資料（2026-11-25）

- [x] 核對 `frmINVSEMIInventory` inline Form／Designer、`wsSMD.LoadInventoryBasis`、`wsINV.LoadSEMIInventory/LoadSEMIInventoryComponent`、`wsWIP.LoadGoodBinState`、`wsSYS.LoadBin` 及 Core；Basis Type=2／IssueState=2，主列 LocQty>0。
- [x] 完成 `/YMES/INV/SemiInventory` DEV InventoryNo Lookup／Enter 查詢、主庫存 Grid、選列 Component 優先與 GoodBin fallback、BinOrder 動態 Bin 欄。
- [x] IV402 `SEMI PRODUCT IN` FunctionKey 已接入共用 IV502 入庫草稿 UI alias `/YMES/INV/SemiProductIn`；共用 [IV502 規格](docs/modules/INV/開立成品半成品入庫單_IV502.md)，Form 預設 FGD、可切換 SEMI。
- [x] 新增 [IV401 規格與家用端 handoff](docs/modules/INV/半成品庫庫房資料_IV401.md)，接入 App 選單／路由並更新 Module Index、MES menu progress 及兩端 TODO。
- [x] SEMI Inventory／Component／GoodBin 沿 WP201／WP604／QC409，SYS Bin 沿 PD102 dictionary logical reference；InventoryBasis DDL／metadata 缺同版可信來源，桌機 profile 不存在，未猜 CREATE。
- [x] 舊 Core SQL 字串串接、GoodBin 只用 LotNo、ProductName 限 current／approved；IV401 的 In／Out 只是開 IV404／IV403 Dialog，不直接寫庫存。
- [ ] 家用端核 PostgreSQL live schema／migrations，實作登入／Function ACL、bounded Inventory query、完整 Component 複合鍵與授權 GoodBin Detail；分別讀 IV403／IV404 API handoff。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch／比對遠端並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306／IV307／IV401／IV402。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。接著掃描 INV 清冊尚未復刻功能。

## 公司端最新交付：IV307 在製貨架歷程查詢（2026-11-25）

- [x] 核對 `frmIV_StockerHistory` inline Form／Designer、`wsINV.LoadINVStockerHistory/LoadStockerNo` 與 `clsInventory`。
- [x] 完成 `/YMES/INV/StockerHistory` DEV Stocker／Lot／Carrier 精確條件、可選時間範圍、當班 07:30 預設與新到舊 13 欄歷程 Grid。
- [x] 新增 [IV307 規格與家用端 handoff](docs/modules/INV/在製貨架歷程查詢_IV307.md)，接入 App 選單／路由並更新 Module Index、MES menu progress 與兩端待辦。
- [x] DetailLog 沿 WP902，Lot State 沿 WP101；Stocker Basis 缺同版 Oracle DDL／metadata，桌機 profile 不存在，未猜 CREATE。
- [x] 舊查詢可無條件無上限、Core SQL 字串串接、無穩定 SQL 排序；LogGroupSerial filter 已註解、Lot Join 只用 LotNo。家用端規格要求限量／排序／參數化並核 Join 唯一鍵。
- [ ] 家用端核 live PostgreSQL schema／migrations，實作 ACL 保護的可選查詢條件、日期範圍限制、分頁／cursor 與穩定排序，不接受任意 XML additional 條件。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch／比對遠端並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306／IV307。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。下一步掃描 INV 清冊其他尚未復刻項目。

## 前項公司端交付：IV306 在製貨架查詢作業（2026-11-25）

- [x] 核對 `frmINVStockerState` inline Form／Designer、`wsINV.LoadINVstockerStateJoinQtyLimit/LoadINVStockerDetail` 與 `clsInventory` Core；四條件 optional，LotNo contains，其他 exact，可無條件查全部。
- [x] 完成 `/YMES/INV/StockerState` DEV 查詢、現況列選取、空／滿／選取格位圖及 IV305 Stocker In/Out 導頁；StockerNo 作為 IV305 初始貨架。
- [x] 新增 [IV306 規格與家用端 API handoff](docs/modules/INV/在製貨架查詢作業_IV306.md)，接入 App 選單／路由並更新 Module Index、handoff、MES menu progress 與兩端待辦。
- [x] Stocker State DDL 沿用 WP302；Stocker Basis／Detail 缺同版 Oracle DDL／metadata，桌機受保護 profile 不存在，未連 Oracle、未猜 CREATE。
- [x] 記錄 Core 字串串接、無條件無上限查全部、Lookup 只從現況 distinct 而遺漏空貨架；家用 API handoff 要參數化、權限範圍、穩定排序／分頁、Basis Detail + State 合併空格位。
- [ ] 家用端核 PostgreSQL live schema／migration，實作 ACL 保護之 bounded query、Basis／Area lookup 與 Stocker Detail API；IV305 命令重新驗證 Stocker／Locator／Current State。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch／比對遠端並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306；不可 force push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。下一項依清冊為 IV307「在製貨架歷程查詢」。

## 公司端最新交付：IV305 在製貨架上下架作業（2026-11-25）

- [x] 直接核對 `frmStockManagement`／Designer、`wsINV.LoadStockerBasis/LoadINVStockerDetail/LoadStockerState/StockOn/StockOff` 及 `clsInventory` Lot／Carrier 核驗與寫入。
- [x] 完成 `/YMES/INV/StockerManager` DEV 格位圖、Stocker／Locator 選取、Lot／Carrier StockOn／StockOff 假互動、容量及狀態提示、現況／操作回饋 Grid。
- [x] 新增 [IV305 規格及家用端 transaction handoff](docs/modules/INV/在製貨架上下架作業_IV305.md)，接入 App fallback 選單與路由，更新 Module Index、公司接手檔、MES menu progress 與兩端待辦。
- [x] 記錄舊 Core 未重查 QtyLimit、StockOff Carrier 未查 IssueState、Log ContentQty 是格位筆數而非 Lot Qty、Service EventLog 與現況／Detail Log 分離。
- [x] Stocker State 沿 WP302、Detail Log 沿 WP902、Lot／Carrier 沿 WP101／Carrier refs；Stocker Basis／Detail 同版 Oracle DDL／metadata 缺失，桌機受保護 profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 live PostgreSQL schema／migration，實作交易內鎖定格位、重驗容量／Lot／Carrier／現況複合鍵，原子寫 State＋DetailLog，並用 outbox／重送保護 Service EventLog。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比較並保留家用端變更，再正常提交／push IV503／IV212／IV204／IV209／IVB01／IV301／IV305；不可 force push。
- [x] 公司端未連 PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。接著掃描其他尚未復刻且來源可用的 INV 功能。

## 公司端最新交付：IV301 在製品庫庫房資料（2026-11-25）

- [x] 直接核對 `frmINVWIPInventory` inline Form／Designer、`wsINV.LoadWIPInventory_All`／`clsInventory.LoadWIPInventory_All`、`wsWIP.LoadInventory_Component/LoadGoodBinState`／`clsLot`，以及 Inventory Basis／SYS Bin Lookup。
- [x] 完成 `/YMES/INV/WipInventory` DEV 假資料查詢：必選庫房、LotNo 前綴與日期勾選條件、RAW／SEMI Lot／SEMI Component／SEMI Bin 四分頁、Component／GoodBin 選列明細。
- [x] 新增 [IV301 規格與家用端 API/schema handoff](docs/modules/INV/在製品庫房資料_IV301.md)，加入 Vue fallback 選單與路由，並更新規格索引、handoff 及兩端待辦；MES 選單清冊沿用 MESTEST 既有 IV301 原始列。
- [x] 記錄舊 Core 三種 SEMI 分組篩選、`InputDate` 起訖同傳才生效、Detail 查詢 Lot 範圍不足及 SQL 字串串接風險；正式 API 須參數化、限量、穩定排序且依庫房／完整鍵限定 Detail。
- [x] RAW／SEMI 沿 WP201、Lot／Component 沿 WP101、GoodBin 沿 QC409、Material／Product 沿 MTL／PRD references；InventoryBasis／SYSBin 同版 Oracle DDL／metadata 未找到，受保護 Oracle profile 不存在，未連 MESTEST 或猜 CREATE SQL。
- [ ] 家用端核 live PostgreSQL schema／migration；實作 IssueState=2／InventoryType=6 Lookup、限量四類庫存查詢及庫房限定 Component／GoodBin Detail API；先確認 lot 是否可能跨 InventoryNo。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比較並保留家用端變更，再正常提交／push IV503／IV212／IV204／IV209／IVB01／IV301；不可 force push。
- [x] 公司端未連 PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。接著掃描其他尚未復刻且來源可用的 INV 功能。

## 公司端最新交付：IVB01 來料庫房管理（2026-11-25）

- [x] 直接核對 Industry Base `frmINVWaferReceiving`／Import Form inline Designer、`wsINV_Base.LoadINVRAWInventoryData/DelINVRAWInventoryDetail/SaveTestSumData`、`clsInventory_Industry_Base` 三層原料／批號／晶圓測試摘要查詢、匯入及刪除。
- [x] 完成 `/YMES/INV/WaferReceiving` DEV 假資料：五條件勾選 Query、Inventory／Material Lookup、三層 Grid、動態測試欄位假資料、Vendor AutoLoader 匯入預覽／必填驗證／假入庫、Booking 守門及自動退料單結果。
- [x] 新增 [IVB01 規格與家用端 handoff](docs/modules/INV/來料庫房管理_IVB01.md)，接入 Vue fallback 選單／路由，更新 Module Index、MES menu inventory、handoff 與兩端待辦。已取消的 WAFERBANK vendor DLL 未處理。
- [x] 記錄舊匯入會建立 State=2 MaterialIn 並改 Raw／Locator／Component／TestSummary；刪除會扣庫存並建立 State=2 MaterialReturn。舊 Join／刪除未含 LocatorNo、容量只比較本次匯入數，正式端必須核 live schema 與完整鍵。
- [x] Industry Base Component／MaterialIn／Return／Temp／動態 TestSummary 同版 Oracle DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未連 MESTEST 或猜 CREATE SQL；Raw／Locator／Inventory 沿用 IV201 references。
- [ ] 家用端核 live PostgreSQL schema／migrations、Recipe 動態欄位 allowlist、原料複合鍵與 MaterialIn／Return 交易資料；匯入採預覽後單一原子交易，刪除採完整 Locator key 並建立正式退料／交易事件。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比對並保留家用端工作，再正常提交 IV503／IV212／IV204／IV209／IVB01 並 push；不可 force push。
- [x] 公司端未連 PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。接續掃描其他尚未復刻且來源可用的 INV 功能。

## 公司端最新交付：IV209 庫存調整單記錄（2026-11-25）

- [x] 直接核對 `frmINVMaterialAdjustLog` inline Form／Designer、`wsINV.LoadINVMaterialAdjustBasis/Detail`、`clsInventory` 的 Basis／Detail／Component 與 Source=3 交易日期查詢。
- [x] 完成 `/YMES/INV/MaterialAdjustLog` DEV 唯讀查詢：調整單／Inventory Lookup、State 0–3、CreateDate／INV Date 區間、選列明細與 Component 子列；Query 後才顯示假資料。
- [x] 新增 [IV209 規格及家用端 API handoff](docs/modules/INV/庫存調整單記錄_IV209.md)，接入 Vue fallback 選單／路由，更新 Module Index、MES menu inventory、handoff 與兩端待辦。
- [x] 記錄 Basis.ConfirmDate 與 `TBLINVTransactionLog` Source=3 的 INV Date 是不同查詢語意；舊 Core 空父單號 Detail 會回全表，Component DataRelation 僅用 MaterialNo。
- [x] `TBLINVMATERIALADJUSTBASIS`／Detail／Component 同版 DDL／metadata 未取得；桌機受保護 Oracle profile 不存在，未連 MESTEST、未猜 CREATE SQL。Source=3 TransactionLog 沿用 WP605 reference。
- [ ] 家用端核 live PostgreSQL schema／migration、Basis／Detail／Component 複合鍵；實作登入及 Function ACL 保護的限量列表與父單號限定 Detail API，參數化日期／狀態條件並穩定排序分頁。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比對並保留家用端工作，再正常提交 IV503／IV212／IV204／IV209 並 push；不可 force push。
- [x] 公司端未連 PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。接著從清冊掃描尚未復刻且來源可用的 INV 功能。

## 公司端最新交付：IV204 開立庫存調整單（2026-11-25）

- [x] 直接核對 `frmINVMaterialAdjust`、BasisDef／DetailDef inline Form／Designer、`wsINV`、`clsInventory`，並追到 IV201 的 `frmINVMaterialAdjustConfirm`／`ExeMaterialAdjust` 過帳邊界。
- [x] 完成 `/YMES/INV/MaterialAdjust` DEV 假資料：State=0 主／明細 CRUD、Copy、數量調帳與儲位調撥、庫存批／目的儲位 Lookup、DiffQty 計算、Component 子列；DEV 僅寫 localStorage，不過帳。
- [x] 新增 [IV204 規格與家用端 API/schema handoff](docs/modules/INV/開立庫存調整單_IV204.md)，接入 App 選單／路由，更新 Module Index、MES menu inventory、handoff 與兩端待辦。
- [x] IV204 是草稿維護；實際庫存更新在 IV201 Source=3。記錄 Core 的容量檢核只取第一筆並以整數比較、MaterialOut 守門範圍過寬、Component DataRelation／刪除不完整等風險。
- [x] `TBLINVMATERIALADJUSTBASIS`／Detail／Component、Raw Inventory／Raw Component、MaterialOut 缺本 repo 可核實同版 DDL／metadata；桌機受保護 Oracle profile 不存在，沒有猜 CREATE SQL。LocatorBasis 沿用既有 references。
- [ ] 家用端核 live PostgreSQL／migrations 後，實作登入與 Function ACL 保護之 State=0 草稿 API；明細強制父單號與完整鍵、server 重讀並計算 OrgQty／DiffQty，以單一交易處理 Component snapshot、Raw 數量／儲位與 Source=3 過帳。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main 比較本地與遠端，再提交 IV503＋IV212＋IV204 並正常 push；不要覆蓋家用端提交。
- [x] 公司端未連 PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。下一項依清冊為 IV209「庫存調整單記錄」。

## 公司端最新交付：IV212 回溫回冰作業(膠)（2026-11-25）

- [x] 直接核對 `frmINVRaw_Acclimation` inline Form／Designer、`wsINV.LoadWIPInventory_Raw/Edit_IVN_Raw_Split/SetInventoryRawFrozen`、`wsMTL`／`wsWIP_Material`、`clsInventory`／`clsMTLBasis`／`clsMaterialHandler`。
- [x] 完成 `/YMES/INV/RawAcclimation` DEV 查詢、膠材 Lookup、批次勾選與 Warm Up／Cool Down 假狀態互動；規則包含類別核准、FROZENMIN、設備上料 QTY、REFROZENFLAG／回冰上限。資料只在頁面記憶體更新。
- [x] 新增 [IV212 規格與家用端 API/schema handoff](docs/modules/INV/回溫回冰作業_IV212.md)，接入 App 選單與路由，更新 Module Index、MES menu inventory、handoff 與兩端待辦。
- [x] 原料批沿用 WP201 DDL、膠材設定沿用 MTL master、設備上料狀態沿用 WP301 refs。`TBLINVWIPINVENTORY_RAWLOG` 的可信 DDL／metadata 已於 2026-12-01 由 MESTEST 唯讀取得，reference 位於 `database/reference/mestest_wip_wp301_rawlog_*`。
- [x] 記錄舊更新只帶 InventoryNo／MaterialNo／MaterialLotNo，但 Raw PK 還含 LocatorNo；Config 專屬／通用規則無排序，正式 API 必須用完整鍵、狀態版本並定義專屬優先。
- [ ] 家用端核 live PostgreSQL／encoding 與 migrations，對照已交付 RawLog DDL／metadata；實作授權 query、逐列狀態驗證、完整 PK、operation ID、原子 Raw＋RawLog 更新及逐列結果。
- [ ] Git sync pending：恢復 `.git` 寫入及 auto-review 後，fetch origin/main 比較本地與遠端，再提交 IV503＋IV212 並正常 push；不要覆蓋家用端提交。
- [x] 公司端未連 PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。IV204 已接續完成，目前下一項依清冊為 IV209「庫存調整單記錄」。

## 公司端前項交付：IV503 成品入庫單記錄（2026-11-24）

- [x] 直接核對 `frmINVProductInLog` inline Form／Designer、`wsINV.LoadINVSEMIInAndFGDIn`／FGD／SEMI DetailAndComponent、`wsSMD.LoadInventoryBasis` 及 `clsInventory` 查詢／DataRelation。
- [x] 完成 `/YMES/INV/ProductInLog` DEV 唯讀查詢：精確 ProductInNo、Inventory／FromInventory、State（含 VOID=-1）、CreateDate／InputDate、All／FGD／SEMI 篩選、Basis、Lot Detail 與 Component 子列；FGD 顯示 ToERP／ERPNo／取消欄位。
- [x] 新增 [IV503 規格與家用端 API handoff](docs/modules/INV/成品入庫單記錄_IV503.md)，接入 Vue 選單與路由，更新 Module Index、MES menu inventory、handoff 與兩端待辦。
- [x] 沿用 WP604／WP605 的 SEMI／FGD In DDL 與既有 Inventory／Product／Component Property references，無新表或 CREATE SQL；本輪未連 Oracle 或 PostgreSQL。
- [x] 記錄舊 Form `SelectedIndex` 將 VOID=-1 錯送為 State=4、舊 Detail service 空單號可查全表、Component DataRelation 缺 LocatorNo；正式 API 必須用實際狀態值、父單號限定、分頁並核複合鍵。
- [ ] 家用端核 live PostgreSQL schema／migration，實作登入及 Function ACL 保護的唯讀列表／Detail API；使用參數化條件、父單號必填、分頁上限、State=-1、日期上限與有效複合關聯鍵。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。IV212 已交付，目前下一項依清冊為 IV204「開立庫存調整單」。

## 公司端前項交付：IV502 開立成品／半成品入庫單（2026-11-24）

- [x] 直接核對 `frmINVProductIn`／`frmINVProductInDef` inline Form／Designer、`wsINV` FGD／SEMI Add／Edit／Delete／combined Load、`clsInventory` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/INV/ProductIn` DEV 草稿 CRUD：預設 FGD、切換 SEMI、Source=1／State=0 查詢、來源 WIP Semi Lot／Component、BookingFlag 假預約、FGD 完整包裝與 SEMI 禁選包裝規則、DataStamp 假衝突、作廢保留明細、列印預覽。
- [x] 新增 [IV502 規格與家用端 API／schema handoff](docs/modules/INV/開立成品半成品入庫單_IV502.md)，接入 Vue 選單及路由，更新 Module Index、MES menu inventory、handoff 與兩端待辦。
- [x] FGD In Basis／Detail／Component 沿用 WP605，SEMI In 對應表沿用 WP604；來源 WIP Semi／Component、Lot、ReverseHistory、Package、Locator 沿用 WP201／603／101／215／601／PRD112 refs；本輪沒有新 DDL 或 Oracle 查詢。
- [ ] 家用端 pull 後核 live PostgreSQL schema／migration，實作具 Function ACL 的限量列表、強制父單號 Detail／Component、草稿新增／編輯／作廢 API；以交易重驗來源 Qty、BookingFlag、Component、包裝完整性及 DataStamp，作廢時解除預約但保留明細。
- [ ] IV502 建立草稿不扣來源數量、不增加目的庫存；真正確認仍由 IV501 Source=30 原子過帳處理。需依規格處理反向歷程／BookingFlag 與作廢資料保留。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。後續 IV503／IV212 均已交付，目前接續 IV204「開立庫存調整單」。

### IV502 家用 API 寫入所需補充來源證據

- [ ] 只讀回覆 FGD／SEMI 入庫號碼各自使用的 `SerialType`、`SerialTypeNo`／`FunctionName`、自動／手動取號規則，以及 Core 呼叫的 serial helper。Repo 有 serial-rule／serial-create references，但 YMES live 缺少 serial rule detail／serial create max 表，家用端先不要猜規則或產生正式單號。
- [ ] 從 IV502 Form／Service／Core 說明 LotNo 對應 `TBLWIPMOLINEPACKRELATION` PackingNo 的 join 鍵與完整包裝驗證方式，並列出 Add 草稿時 ReverseHistory、Lot location／release history 的精確 helper、表名、欄位與時序。已有可信 source DDL 的表不重複匯出；若有 repo 缺少的新表，附 Oracle CREATE 與字典 metadata。
- [ ] 若 iMESWIPReleaseLogHandler 或 user-defined hook 會在 IV502 Add 改變正式資料，請列出必要輸入與失敗回應，並確認是否可與 Basis／Detail／Component／BookingFlag 放在同一資料庫交易；不得只因 DLL 呼叫存在就宣稱已完成副作用。

## 公司端前項交付：IV501 成品庫庫房資料（2026-11-24）

- [x] 直接核對 `frmINVFGDInventory`／`frmINVFGDInConfirm` inline Form／Designer、`wsSMD.LoadInventoryBasis`、`wsINV` 查詢／確認 Service、`wsWIP.LoadGoodBinState`／`wsSYS.LoadBin`、`clsInventory` FGD In Core。
- [x] 完成 `/YMES/INV/FgdInventory` DEV：InventoryType=1 庫房 lookup、`LocQty>0` 主表、Component 優先及 Bin 動態欄 fallback、FGD In Source=30 待確認／明細／假過帳／歷程。
- [x] 新增 [IV501 規格與家用端 handoff](docs/modules/INV/成品庫庫房資料_IV501.md)，接入 Vue 路由及 DEV 預覽，更新索引、選單清冊與兩端待辦。
- [x] 沿用 WP201／WP605、QC409 WIP Bin、PRD Bin references；本輪沒有新的 Oracle 查詢需求或新 DDL。已記錄 `AddINVTransactionState` 內層 Exe 失敗被空 catch 吞掉、外層可能仍回 success 的風險。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未實作正式 API/schema、未部署、未執行 build/test/browser。後續 IV502／IV503／IV212 均已交付，目前接續 IV204「開立庫存調整單」。

- [ ] 補充只讀來源說明：`TBLWIPGOODBINSTATE.BIN1`–`BIN8` 如何依 `TBLSYSBIN.BINNO/BINORDER` 對應顯示欄位，是否有固定 slot 順序或其他 mapping/helper；列出實際 Form／Service／Core 證據，供家用端接 IV501 動態 Bin 標籤時使用。不得用假資料推測對應。

## 公司端前項交付：IV310 包裝拆並箱作業（2026-11-24）

- [x] 直接核對 inline Form／Designer frmINVMOPackingCombineDismantle、wsINV.LoadMOPackingData、wsWIP.LoadMOLinePackRelation/ExePackingDismantle/ExePackingCombine、clsInventory.LoadMOPackingData、clsLot.ExePackingDismantle/ExePackingCombine。
- [x] 完成 /YMES/INV/PackingCombineDismantle DEV 拆箱／並箱雙分頁：單層拆、零散勾選、拆至 Lot；目標／來源掃描、MO／層級／位置／容量驗證、localStorage 假包裝池與歷程、確認對話框、Reset DEV、標籤工作預覽。
- [x] 新增 [IV310 規格與家用端 API/schema handoff](docs/modules/INV/包裝拆並箱作業.md)，接入 App 路由與 DEV 預覽；更新規格索引、選單清冊及兩端待辦。包裝表沿用已驗證 WP601 Oracle DDL／metadata／PG CREATE-only references，沒有新表或新 SQL。
- [x] 記錄 Combine Core 的 stale-state 驗證已註解、Service 先拆目標後再併入為兩段寫入、Form Lot transfer 非同步且吞錯、Pack Close 按鈕與 Core CloseFlag 更新責任有差異；正式 API 需重查版本並以可恢復交易處理。
- [x] 公司端未連 YMES PostgreSQL、未設定 ConnectionStrings__YMes、未實作正式 API/schema、未部署、未執行 build/test/browser。IV503／IV212 已完成，目前接續 IV204「開立庫存調整單」。

## 公司端前項交付：IV304 退料單確認(WIP)（2026-11-24）

- [x] 直接核對 inline `frmINVWIPReturnConfirm`／Designer、`wsINV.AddINVTransactionState/ExeINVTransactionState`、`LoadINVMaterialWIPReturnBasis/Detail/Comp`、`clsInventory.ExeMaterialWIPReturn_ForMaterialWIPMOReturn` 及舊直接入口差異。
- [x] 完成 `/YMES/INV/WipReturnConfirm` DEV：State=0 查詢、條件篩選、單選 Basis、Detail／Component 子列、確認對話框、localStorage 假過帳列（來源／目標庫房、Locator、數量／元件）、Reset DEV。
- [x] 記錄 2／3／5／6／7 來源扣量與目標 Raw／Semi 庫存過帳。舊 AddINVTransactionState 會吞內部 Exe 失敗；Core 讀 Basis State 但未重驗、未使用 DataStamp，忽略 ToLocatorNo；Type 7 多目標索引與合計數量需家用端逐鍵重做。
- [x] 新增 [IV304 規格](docs/modules/INV/退料單確認_WIP.md)，接入 Vue DEV 路由，更新 Module Index、MES menu inventory 與兩端待辦。受保護 Oracle profile 不存在；退料／Raw inventory 核心表 DDL／metadata 未取得，沒有猜 CREATE SQL。
- [x] 家用端已以 PPK SSH 完成 WIP Return／RAW／Semi／MO schema catalog 盤點，並依可信 WP201／603／604／OE references 以 0076 建立六張缺少的空支援表；沒有從 Core SQL 猜欄位或重建 live 共用表。剩餘缺表／來源 DDL 見本節與上方公司端補件清單。
- [ ] 提供既有登入保護的單筆 confirm command；伺服器重驗 State=0、DataStamp、來源可用量、MO ReleaseState、元件預約與退入庫房，使用伺服器生成交易 ID／冪等鍵，在單一 transaction 原子更新來源、Raw／Semi 目標庫存、Locator、元件、交易 State／Log 與 Basis State／ReturnDate。角色／FunctionKey 細部權限沿用全站統一規劃，不另造 IV304 專用規則。
- [ ] 修正／明確裁決舊 Core 忽略 ToLocatorNo、Type 7 多目標分流及 Add Service 失敗被吞的行為；需提供可追蹤錯誤，確認不可只更新狀態或重複過帳。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。下一項依清冊列序為 IV310「包裝拆並箱作業」。

## 公司端前項交付：IV303 退料單記錄(WIP)（2026-11-24）

- [x] 直接核對 `frmINVMaterialWIPReturnLog` inline Form／Designer、`wsINV.LoadINVMaterialWIPReturnBasis/Detail/Comp`、`clsInventory` Basis／Detail／Component Core。
- [x] 完成 `/YMES/INV/MaterialWipReturnLog` DEV 唯讀頁：單號、目標庫房、FromPlaceType、State、來源 WIP Inventory／MO、CreateDate／ReturnDate 篩選；選取 Basis 後載入 Detail 與 Component 子列。
- [x] 記錄不自動查詢、日期預設近 14 天但未勾選、State 0–3、ReturnDate 被改名顯示 ConfirmDate，Detail Grid 隱藏 ToLocatorNo 與稽核欄位；庫房 lookup 只找 InventoryType=0，WIP source lookup 為 InventoryType=6。
- [x] 發現 Core 無排序／分頁／列數上限、空 MaterialReturnNo Detail 可能回全表；Component Core 迴圈把 LocatorNo 留成最後一筆 Detail 的值再查元件，且 Relation2 僅用 MaterialNo＋MaterialLotNo，可能漏元件或錯配 locator。正式 API 必須修正父子關聯。
- [x] 新增 [IV303 規格](docs/modules/INV/退料單記錄_WIP.md)，接入 Vue DEV 選單／路由，更新 Module Index、MES menu inventory、兩端待辦與公司端交接檔。桌機受保護 Oracle profile 不存在，WIP Return Basis／Detail／Component DDL／metadata 缺失，未猜 CREATE SQL。
- [ ] 家用端核對 `TBLINVMATERIALWIPRETURNBASIS`／`TBLINVMATERIALWIPRETURNDETAIL`／`TBLINVMTLWIPRETURNCOMP` live PostgreSQL schema／migration。提供登入及 `WIP MATERIAL RETURN LOG` ACL 保護的唯讀 Basis 查詢，參數化條件、穩定排序、日期跨度上限、分頁與最大列數。
- [ ] Detail API 強制有效 MaterialReturnNo 父單號，不得空值回全表；修正 Component 查詢最後 Locator 過濾和 Relation2 缺 Ticket／Locator 鍵的問題。ReturnDate 直接映射 Basis.ReturnDate，date-only End 包含當日末端；確認 ValueList 對 FromPlaceType=7 的標籤。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。IV303 交付後的下一項為 IV304「退料單確認(WIP)」。

## 公司端前項交付：IV302 開立退料單(WIP)（2026-11-24）

- [x] 直接核對 `frmINVMaterialWIPReturn` inline Form／Designer、BasisDef／DetailDef、`wsINV` Basis／Detail／Component Service、`clsInventory`／`clsBasis_UPD`。
- [x] 完成 `/YMES/INV/MaterialWipReturn` DEV 假資料：State=0 Basis／Detail 雙 Grid、查詢、ADD／EDIT／多選 DEL／COPY、五種 FromPlaceType、WIP／MO 來源、來源與退入 Locator、元件展開／選取及 BookingFlag 本機模擬。
- [x] 記錄單頭 Copy 不複製明細、Basis Edit 僅 Description／DataStamp、類型 2／3／5／7 的元件數量守門、類型 3／7 已釋出元件禁止退回，以及 Type 7 必須有元件。IV302 草稿不扣庫存；確認由 IV304 Source=10 負責。
- [x] 新增 [IV302 規格](docs/modules/INV/開立退料單_WIP.md)，接入 Vue DEV 選單／路由，更新 Module Index、MES menu inventory、兩端待辦及公司端交接檔。桌機受保護 Oracle profile 不存在，WIP Return Basis／Detail／Component 與來源元件 DDL／metadata 缺失，未猜 CREATE SQL。
- [ ] 家用端 pull 後比對 `TBLINVMATERIALWIPRETURNBASIS`／`TBLINVMATERIALWIPRETURNDETAIL`／`TBLINVMTLWIPRETURNCOMP`、Raw／Semi／MO Component 的 live schema／migration；沒有可信 DDL 前不建推測 schema。
- [ ] 提供 IV302 ACL 保護且父單號限定的 Basis／Detail API、來源批號／Locator／Component lookup；明細空單號不得回全表，列表穩定排序並分頁。以單一交易重驗 State=0、DataStamp、來源可用 Qty、BookingFlag、MO ReleaseState，原子更新 Detail／元件連結／BookingFlag。
- [ ] 核對 IV304 Source=10 正式退料確認與庫存／元件更新、冪等和交易邊界；IV302 草稿 API 不代替確認。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。下一項依清冊列序為 IV303「退料單記錄(WIP)」。

## 公司端前項交付：IV211 退料單記錄（2026-11-24）

- [x] 直接核對 `frmINVMaterialReturnLog` inline Form／Designer、`wsINV.LoadINVMaterialReturnBasis/Detail` 與 `clsInventory` 對應 Core。
- [x] 完成 `/YMES/INV/MaterialReturnLog` DEV 唯讀頁：8 組勾選條件、庫房／Vendor 假 lookup、State 0–3、CreateDate／ReturnDate 起迄、Query、結果選列載入單號明細及 Component 展開。
- [x] 記錄 Form 開啟不自動查詢、日期值預設近 14 天但核取條件未勾、主 Grid 顯示欄、Core 沒有排序／分頁／上限及 ReturnDate→ConfirmDate 映射。退料日來自 Basis.ReturnDate，不是 TransactionLog CreateDate。
- [x] 發現 Detail Core 的空 MaterialReturnNo 會回傳全表、Component relation 僅以 MaterialNo＋MaterialLotNo 關聯，且只有 `ActiveModule='BASE'` 才載入元件；規格要求正式 API 強制有效單號並限量回應。
- [x] 新增 [IV211 規格](docs/modules/INV/退料單記錄.md)，接入 Vue DEV 選單／路由，更新 Module Index、MES menu inventory、兩端待辦與公司端交接檔。桌機受保護 Oracle profile 不存在；Basis／Detail／Component DDL／metadata 缺失，未猜 CREATE SQL。
- [ ] 家用端 pull 後核 live PostgreSQL schema／migration；提供登入及 IV211 ACL 保護的有上限分頁唯讀 API，參數化 Basis filters，日期迄日含當日末端時間。ReturnDate 直接取 Basis.ReturnDate，不用 TransactionLog 代替。
- [ ] Detail API 必須要求有效 MaterialReturnNo，空單號不得回全表；回傳 Form 可見欄並確認產品是否要提供 BASE Component 子列。核實真實 component key 後再定關聯，勿照搬舊 relation 只用 MaterialNo＋LotNo。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。下一項依清冊列序為 IV302「開立退料單(WIP)」。

## 公司端最新交付：IV206 開立退料單（2026-11-24）

- [x] 直接核對 `frmINVMaterialReturn`／BasisDef／DetailDef inline Form／Designer、`wsINV` Basis／Detail／Component Service、`clsInventory`／`clsBasis_UPD` 對應 Core。
- [x] 完成 `/YMES/INV/MaterialReturn` DEV 假資料：單號查詢、State=0 雙 Grid、Basis／Detail ADD／EDIT／多選 DEL／COPY、Vendor／Inventory／Raw Lot／Locator lookup、元件選取及 BookingFlag 本機模擬。
- [x] 記錄 Basis Edit 僅 Description、Copy 不複製 Detail、`MATERIALRETURNNO` serial、Detail Qty>0／元件數量守門、元件候選只允許未預約等來源規則。IV206 草稿不扣庫存；正式退料確認在 IV201 Source=3。
- [x] 明列 Service 分開寫 Detail／Component／BookingFlag 的部分成功風險、Core 元件 Edit 以 MaterialReturnNo 刪整單資料及 Raw Component lookup 漏 InventoryNo 的範圍問題；正式 API handoff 要用完整明細鍵、補庫房範圍並以交易原子更新。
- [x] 新增 [IV206 規格](docs/modules/INV/開立退料單.md)，接入 Vue DEV 選單／路由，更新 Module Index、MES menu inventory、兩端待辦與公司端交接檔。桌機受保護 Oracle profile 不存在；Return Basis／Detail／Component、Raw Component／Locator DDL／metadata 缺失，未猜 CREATE SQL。
- [ ] 家用端 pull 後核對 PostgreSQL live schema／migration；在可信來源結構到位前不猜 Return 表欄位／PK／index。提供 IV206 ACL 保護的單頭／明細／元件 API，空單號不回傳全表，父單 State、DataStamp、元件 BookingFlag 與單一交易需在伺服器重驗。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。下一項依清冊列序為 IV211「退料單記錄」。

## 公司端最新交付：IV210 預訂單記錄（2026-11-24）

- [x] 核對 `frmINVPreOrderLog` inline Form／Designer、`wsINV.LoadINVPreOrderBasis/Detail` 與 `clsInventory` 對應 Core。
- [x] 完成 `/YMES/INV/PreOrderLog` DEV 唯讀查詢：PreOrderNo／InventoryNo／State／CreateDate／Source=4 INV Date、查找視窗、查詢結果選列載入明細。
- [x] 記錄 Basis／Detail 顯示欄、State 0–4、日期界限按日含迄日、INV Date 依 TransactionLog `Source=4` TicketNo／CreateDate 而非 ConfirmDate，以及 Core 無穩定排序／分頁。
- [x] 記錄舊 Form 無 Basis 結果／群組列時會用空 PreOrderNo 載入 Detail，Core 空單號可能回傳全表；DEV 安全清空，正式 API 必須要求有效 PreOrderNo。
- [x] 新增 [IV210 規格](docs/modules/INV/預訂單記錄.md)，接入 DEV fallback 選單與路由，更新 Module Index、MES menu inventory、兩端待辦與交接 checkpoint。Basis／Detail DDL／metadata 缺失；TransactionLog 沿用 WP605 reference，未猜 CREATE SQL。
- [ ] 家用端核 live schema 並提供 IV210 ACL 保護唯讀 API；參數化查詢、Source=4 日期篩選、穩定排序／分頁及單號限定 Detail endpoint。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。下一項依清冊列序為 IV206「開立退料單」。

## 前項交付：IV205 開立預訂單（2026-11-24）

- [x] 核對 `frmINVPreOrder`／BasisDef／DetailDef inline Form／Designer、`wsINV` 與 `clsInventory`、`clsBasis_UPD`。
- [x] 完成 `/YMES/INV/PreOrder` DEV State=0 主／明細 CRUD、PreOrderNo 搜尋、PREORDERNO 假取號、原物料庫房及 CurQty>0 原料 lookup、DataStamp 本機更新；單頭 COPY 不複製明細。
- [x] 記錄主／明細欄位、State=0 寫入界線、Description-only basis edit、物料 UnitNo lookup、Qty>0、DataStamp／Reviser／ReviseDate、單頭刪除 cascade 及 IV201 預訂確認邊界。草稿建立不扣庫存或改 `AllocateQty`。
- [x] 新增 [IV205 規格](docs/modules/INV/開立預訂單.md)，接入 DEV fallback 選單與路由，更新 Module Index、MES menu inventory、兩端待辦與交接 checkpoint。PreOrder Basis／Detail DDL／metadata 缺失；TransactionLog 沿用 WP605 reference，未猜 CREATE SQL。
- [ ] 請公司端以受保護 MESTEST Oracle profile 唯讀補交 `TBLINVPREORDERBASIS`／`TBLINVPREORDERDETAIL` 與 IV203／IV208 共用的 `TBLINVMATERIALOUTBASIS`／`TBLINVMATERIALOUTDETAIL`／`TBLINVMATERIALOUTCOMPONENT`、`TBLINVRAWINVENTORY`／`TBLINVRAWINVENTORYLOC` 原生 DDL 和欄位／PK／index／FK／default／trigger metadata，並提供對應 PostgreSQL CREATE-only reference。家用端 live audit 已確認多張表缺失；沒有可信結構前無法安全建立正式 API／migration。只查 schema metadata，不讀業務列、不執行 Oracle DDL/DML。
- [ ] 家用端先核 live schema，實作 IV205 ACL 保護的 State=0 主／明細 API、伺服器 serial reservation、DataStamp CAS、父單狀態守門及單頭／明細交易。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。IV210 已交付，目前下一項依清冊為 IV206「開立退料單」。

## 前項交付：IV208 領料單記錄（2026-11-24）

- [x] 核對 `frmINVMaterialOutLog.vb` inline Form／Designer、`wsINV.LoadINVMaterialOutBasis/Detail` 與 `clsInventory` 對應 Core。
- [x] 完成 `/YMES/INV/MaterialOutLog` DEV 唯讀查詢：MaterialOutNo／InventoryNo／PreOrderNo／State、建立日與 Source=1 出庫交易日範圍、主檔查找、主檔選列載入明細與元件子列。
- [x] 規格記錄 Main／Detail／Component 顯示欄位、日期條件、State 0–3、Core 無排序／分頁，以及 MaterialOut Date 依 TransactionLog `Source=1` TicketNo／CreateDate 而非 Basis ConfirmDate。
- [x] 記錄舊 Form 在查無主檔時以空單號呼叫 Detail；Core 空單號不加限制可能讀回全表。DEV 不載全表，正式 Detail API 必須要求有效 MaterialOutNo。
- [x] 新增 [IV208 規格](docs/modules/INV/領料單記錄.md)，接入 DEV fallback 選單與路由，更新 Module Index、MES menu inventory、兩端待辦及交接 checkpoint。MaterialOut Basis／Detail／Component DDL／metadata 缺失；TransactionLog 沿用 WP605 reference，未猜 CREATE SQL。
- [ ] 家用端先核對 live schema；提供 IV208 ACL 保護的參數化、穩定排序／分頁唯讀查詢，Source=1 出庫日期條件和必填 MaterialOutNo 明細 API。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。IV205、IV210 已交付，目前下一項依清冊為 IV206。

## 前項交付：IV203 開立領料單（2026-11-24）

- [x] 核對 `frmINVMaterialOut`／BasisDef／DetailDef inline Form／Designer、`wsINV` Basis／Detail／Component Service 與 `clsInventory` 對應 Core。
- [x] 完成 `/YMES/INV/MaterialOut` DEV 假資料：State=0 單頭／明細 ADD／EDIT／多選 DEL／COPY、MaterialOutNo 查詢、核准預訂單、庫房批號、五種領料去向、MO 物料對應、元件勾選和 `arMaterialOut` 預覽。
- [x] 記錄 `MATERIALOUTNO` serial rule、header copy 不複製明細、DataStamp、Detail Qty>0／目標驗證、Component 數量與明細 Qty 相等及 `BookingFlag` 假預約。
- [x] 明確區分 IV203 草稿 CRUD 與 IV201 Source=1 確認扣帳；建立明細不檢查當下可領量，正式確認才跑 `ChkMaterialOutQty` 與單位／預訂量校驗。
- [x] 新增 [IV203 規格](docs/modules/INV/開立領料單.md)，更新 Module Index、MES menu inventory、兩端待辦及交接 checkpoint。MaterialOut Basis／Detail／Component、RAW Component、PreOrder Basis／Detail Oracle DDL／metadata 缺失；共用 Transaction State／Log 沿用 WP605 refs，未猜 CREATE SQL。
- [ ] 家用端先核 live schema／migration，再實作 IV203 ACL 保護的草稿與明細 API、伺服器 serial、DataStamp、預訂與 component booking 交易；缺可信 DDL 前不猜 CREATE。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。IV208、IV205、IV210 均已交付，目前下一項依清冊為 IV206。

## 前項交付：IV207 進料單記錄（2026-11-24）

- [x] 直接核對 `frmINVMaterialInLog.vb` inline Form／Designer、`wsINV.LoadINVMaterialInBasis`／`LoadINVMaterialInDetail` 與 `clsInventory` 對應 Core。
- [x] 完成 `/YMES/INV/MaterialInLog` 唯讀 DEV 頁：單號／庫房／Vendor／State／建立日／入庫交易日條件、查找對話框、按 Query 顯示主檔、選取主檔載入明細。
- [x] 記錄主 Grid 和 Detail Grid 顯示欄、State 0–3、INV Date 依 `TBLINVTRANSACTIONLOG.Source=0` 的 TicketNo/CreateDate 篩選、date-only 迄日延伸至日終，以及無分頁／排序的 Core 行為。
- [x] 發現並記錄舊 Form 查無主檔／群組列時 `LoadDetail("")` 可能使 Core 回傳全表明細；正式 API 與 DEV 均限制單號。
- [x] 新增 [IV207 規格](docs/modules/INV/進料單記錄.md)，更新 Module Index、MES menu inventory、兩端待辦與交接 checkpoint。`TBLINVMATERIALINBASIS`／`TBLINVMATERIALINDETAIL` Oracle DDL／metadata 缺失；`TBLINVTRANSACTIONLOG` 沿用 WP605 source DDL／CREATE-only。
- [ ] 家用端先比對 live schema；主／明細沒有可信 DDL 前不猜 CREATE。實作唯讀主檔篩選 API 和必填 MaterialInNo 的明細 API，加入 IV207 ACL、參數化日期／State 條件、穩定排序與分頁上限。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。IV208、IV205、IV210 均已交付，目前下一項依清冊為 IV206。

## 前項交付：IV202 開立進料單（2026-11-24）

- [x] 核對 `frmINVMaterialIn`／BasisDef／DetailDef inline Designer、`wsINV` Load/Add/Edit/Del 與 `clsInventory` Basis／Detail Core。
- [x] 完成 `/YMES/INV/MaterialIn` DEV 雙 Grid：單頭與明細 ADD／EDIT／COPY／DEL、單號篩選、State=0 假資料、供應商物料／Locator 假選項、QC 假連動、列印預覽與驗證。
- [x] 記錄主畫面只載入 State=0、單號與明細排序、Description-only header edit、單頭 Copy 不複製明細、`MATERIALINNO` 取號、CheckLotNo／ExpireDateFlag／日期／Locator Capacity、`MaterialInGenerateQCForm` 及待檢 QC 狀態守門。
- [x] 新增 [IV202 規格](docs/modules/INV/開立進料單.md)，更新 Module Index、MES menu inventory、兩端待辦與交接 checkpoint。
- [ ] 家用端先比 live schema/migrations：`TBLINVMATERIALINBASIS`、`TBLINVMATERIALINDETAIL`、`TBLSPCINCOMINGQCFORM` 缺同版 Oracle DDL／metadata；Oracle profile 不存在，未猜 CREATE SQL。QC Item Map 沿用 QC216 reference。確認 Core Basis delete SQL 的 QC 清理次序，正式 API 應在交易中先保存關聯再按依賴刪除。
- [x] 公司端未連 YMES PostgreSQL、未設定 `ConnectionStrings__YMes`、未建 schema/migration、未實作正式 API、未部署、未執行 build/test/browser。後續依選單清冊接續 IV207，已於上方交付。

## 前項交付：IV201 原物料倉庫房資料（2026-11-24）

## IV201 原物料倉庫房資料（2026-11-24）

- [x] 直接核對 `frmINVRawInventory` inline Designer、六個確認視窗、`wsINV.LoadRawInventory`／`LoadRawInventoryLoc`／`AddINVTransactionState`／`ExeINVTransactionState` 與 `clsInventory` 查詢／交易方法。
- [x] 完成 `/YMES/INV/RawInventory` DEV：有效原料庫房選擇、庫存主 Grid、選列連動 Locator/Lot Grid、數量摘要、Refresh／Close、Material In/Out/Adjust、PreOrder、Material Return、WIP Return 單據確認入口與 localStorage 假交易。
- [x] 記錄六個 Source code 0/1/3/4/2/10、`CurQty > 0` 主查詢、Locator 顯示欄及 `PreOrder` 只增加 `AllocateQty`；Material Return 扣庫存，WIP Return 回補原料庫；多明細、單位換算、投入點／WIP 副作用及產業包分支明確列為 DEV 簡化。
- [x] 新增 [IV201 規格](docs/modules/INV/原物料倉庫房資料.md)，更新 Module Index、MES menu inventory 和家用端 handoff。
- [ ] 家用端回報：YMES PostgreSQL `YMES` schema 缺 `tblinvrawinventory`、`tblinvrawinventoryloc`、`tblinvtransactionstate`、`tblinvtransactionlog`；已存在 `tblmtlmaterialbasis`（110 欄）、`tblinvinventorybasis`（14 欄）、`tblinvlocatorbasis`（12 欄）。請用公司端受保護 MESTEST profile 唯讀匯出 `TBLINVRAWINVENTORY`、`TBLINVRAWINVENTORYLOC` 的 Oracle DDL 與欄位／PK／index／FK／trigger/default metadata，並逐一整理六種 IV201 Confirm Core 的直接相依表；對 repo 缺少可信來源的表補 source DDL、metadata 與 PostgreSQL CREATE-only。禁止查業務列、執行 Oracle DDL/DML 或猜測欄位。共用 Transaction State／Log 已有 WP605 refs，不需重複查 Oracle。
- [x] 公司端未連 YMES PostgreSQL、未實作／驗收正式 API/schema、未設定 `ConnectionStrings__YMes`、未部署、未執行 build/test/browser。IV207、IV203、IV208、IV205、IV210 均已交付，目前下一項為 IV206。

## 公司端最新交付：SC501 品管項目檢測儀器對應（2026-11-24）

- [x] 核對 `frmInspMachineParameterSetup`／`frmInspMachineParameterTest`、inline Designer、`wsQC.LoadQCItemForVariables`／`LoadInspMachineParameter`／`LoadQCItemGroupDetail` 與 `clsQCBasis`／`clsInspMachine`。
- [x] 完成 `/YMES/SPC/InspMachineParameterSetup` DEV、SPC 檢測設備選單：本機設定 Grid 分組、QC Item／Group／儀器 picker、多列新增、Edit／Copy／多選刪除、RS232 參數帶入、Channel 守門、Enable 排他、UnitConversion、XML Import／Export、Load／Confirm／Close 與模擬測試。
- [x] 確認 SC501 的 Confirm 寫 `%LocalAppData%\iMESTech\InspMachineSetup.xml`，沒有儀器對應表或 Add/Edit/Delete Service；不可將本機設定誤當 QC502 儀器主檔 CRUD。瀏覽器 DEV 用 localStorage／XML 模擬，無真實 COM Port。
- [x] Lookup 來源是計量 QC Item (`CollectType=1`, 預設 `IssueState=2`)、儀器主檔 (預設 `IssueState=2`) 與 ShowOrder 排序的 QC Item Group Detail；沿用 repo QC205／QC501 references，未新增表／CREATE SQL，也未連 Oracle 或 YMES PostgreSQL。
- [x] 新增 [SC501 規格](docs/modules/SPC/品管項目檢測儀器對應.md)，更新 Module Index、Inventory 與家用端 handoff。SC 清冊目前無其他未完成 FunctionKey；依全清冊下一模組移至 INV 盤點。

### 家用端 handoff

- [ ] Pull 後閱讀 SC501 規格；正式頁沿用受登入／Function ACL 保護的 QC205 Variable QC Item、QC502 儀器主檔與 QC Item Group Detail 唯讀 lookup，保留其狀態／排序語意。
- [ ] 決定 Web 頁是否維持瀏覽器下載／匯入的操作站設定檔。舊功能只寫本機 XML；如需跨使用者同步，先另定設備／工作站範圍、版本及本機設備代理方案，再設計 server schema/API；不可直接寫入 QC502 儀器主檔。
- [ ] 真實 Serial Port I/O 不在一般瀏覽器 DEV 範圍；若產品需 Web 實際讀值，另設受控本機 agent／設備服務及錯誤／重送契約。

## 公司端最新交付：SC402 SPC 異常單查詢（2026-11-24）

- [x] 核對標準 `frmSPC_ERFBasis` inline Designer、`wsWIP.LoadERFBasisJoinLotBasis`／`kcWIP.clsLot.LoadERFBasisJoinLotBasis`、SPC lookup 與 8D `Load8DBasisFactory` 呼叫。
- [x] 完成 `/YMES/SPC/ErfBasis` DEV、SPC 選單及 SC402 路由；6 個條件至少一項、ERFSource 1/2、原始 22 欄 Grid、ERF Info、8D 新增／維護入口及作廢 8D 守門。
- [x] 記錄 SC402 與 SC401 的差異：SC402 不限制 Status、無日期條件，需至少一個有效篩選；8D QRSNo 使用 WP801／WP802，LotNo 批次成員 contains 查詢；Core SQL 無分頁／上限且字串串接。
- [x] 查詢表與 8D 已沿用 QC409、WP101、PRD、OP、MTL、Customer、WP801／WP802 references，無新增表或 CREATE SQL；公司端未連 Oracle 業務資料或 YMES PostgreSQL。
- [ ] 家用端比對 live schema／migration；建立 `SPC ERF QUERY` ACL 保護的限量分頁 API，固定 ERFSource 1/2，要求六條件至少一項、參數化精確代碼／Lot contains 與批次成員語意；ERF Info 沿用 WP508 API，8D 寫入重用 WP801／WP802 原子關聯。
- [x] 新增 [SC402 規格](docs/modules/SPC/SPC異常單查詢.md)，更新 Module Index、Inventory 和家用端 handoff。下一個未完成 SPC FunctionKey 為 SC501；公司端不連 PostgreSQL、不實作正式 API/schema。

## 公司端最新交付：SC401 未解除異常單（SPC）（2026-11-24）

- [x] 核對標準 `frmSPC_ERFUnReleased`／inline Designer、`frmSPC_ERFDisposition`、`wsWIP.LoadERFBasisJoinLotBasis`／處置服務及 `kcWIP.clsLot`／`kcSPC` lookup。
- [x] 完成 `/YMES/SPC/ErfUnreleased` DEV，SPC 選單、獨立 localStorage、SPC／收料 ERFSource 1/2、九組查詢、原生 Grid 欄位、附件入口、ERF Disp／Info；批次處置假資料與 WP509 分開。
- [x] 記錄 SC401 與 WP509 的不同：標準 Lot Disposition 只有 Back／Go／Go Scrap Inventory；ERF Abort 按鈕隱藏且 handler 的 Service 呼叫註解；Form 送 Material/Vendor，但 Service 漏解析。DEV 依畫面意圖模擬 Material/Vendor 篩選。
- [x] 查詢表沿用 QC409、WP101、PRD、OP、MTL、Customer references，無新增主查詢表。為共用 `TBLWIPERFDISPOSITION` 增加 PostgreSQL CREATE-only 參考；其 Oracle source DDL 已存在。桌機未查 Oracle 業務資料或連 YMES PostgreSQL。
- [ ] 家用端比對 live schema／migration；缺表時才參照 `database/reference/mestest_wip_erf_disposition_create.sql` 建 forward migration。實作 SC401 Function ACL、限量分頁、ERFSource 1/2 查詢、Material/Vendor 參數化篩選、OCAP/group guard、附件及單一交易 ERF/Lot disposition API，沿用 WP508／WP509 handoff。
- [x] 新增 [SC401 規格](docs/modules/SPC/未解除異常單.md)，更新 Module Index、Inventory 與家用端 handoff；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作正式 API/schema。

## 公司端最新交付：SC312 管制圖月報表_以要因查詢（2026-11-24）

- [x] 核對 `frmQueryMnthVarChartRPTByFactor`／inline Designer、`frmRPTChartMnth`、`wsSPC.LoadSPCChartMonthReportByFactor` 與 `clsSPC` 同名 Core。
- [x] 完成 `/YMES/SPC/MonthChartReportByFactor` DEV：全部 Variable 的 Factor lookup、多值選取／自由輸入、日期、Key_Node、Get Last Month、Clear／Query、月報結果 Grid。
- [x] 記錄 QC Item、Report Code、QCDataType 與 Combine/Main 群組隱藏；一般查詢不傳 QCItemNo／QCDataType；記錄三期區間、SPCID=0 limit、Run3 空列剔除及 R1/R2 警示。
- [x] 沿用 QC302／QC205／QC210 references，無新增表；Factor SQL identifier/value 字串拼接、查詢無上限且 Service timeout 6,000,000ms。桌機 Oracle profile 不存在，本輪未連 Oracle／YMES PostgreSQL。
- [ ] 家用端核對 live schema／migrations，建立登入及 SC312 權限保護的 Factor 查詢 API；Factor allowlist、參數化條件、限制日期／Factor／RawData／計算時間，明確決定全體 IssueState=2 控制圖的授權範圍。
- [ ] 保留或記錄舊三期、GetLastMonth、`Excluded=0` 與 R1/R2 警示語意；隱藏 Report Code／Combine 流程若要重開，先與 SC302 核對 schema/API 與 SampleSize。
- [x] 新增 [SC312 規格](docs/modules/SPC/管制圖月報表_以要因查詢.md)，更新 Module Index、Inventory 與家用端 handoff；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端最新交付：SC311 製程能力報表_以要因查詢（2026-11-24）

- [x] 核對 `frmQueryChartAllCapabilityByFactor`／inline Designer、ALL／YMW result forms、`wsSPC.LoadChartCapabilityDataByFactor`／`LoadChartYMWCapabilityData` 與 `kcSPC` 同名 Core。
- [x] 完成 `/YMES/SPC/ChartAllCapabilityByFactor` DEV：隱藏 QC Item picker 的全部 Variable 要因清單、MES Parameter／自由輸入、ALL／週／月／年、日期、Lot State／Result、CalRule、八項能力指標、Clear／Query、動態結果 Grid 與選列 Chart。
- [x] 記錄至少一個 FactorValue 才可查詢；舊 YMW caller 未傳 `blnByFactor`，Factor rows 也未填 QCItemNo，可能影響服務查詢及結果 Factor 顯示。
- [x] 沿用 QC302／QC205／QC210 references，無新增業務表；ALL／YMW RawData 均以 `Excluded=0` 起始，Factor identifier/value 字串拼接且無上限，Service timeout 6,000,000ms。桌機 Oracle profile 不存在，本輪未連 Oracle／YMES PostgreSQL。
- [ ] 家用端核對 live schema／migrations；設計不需 QCItemNo 的 SC311 查詢 API、伺服器端 Factor allowlist、參數化條件、日期／Factor／列數／計算時間限制，並統一摘要與 RawData 的 LotState／Result 篩選。
- [x] 新增 [SC311 規格](docs/modules/SPC/製程能力報表以要因查詢.md)，更新 Module Index、Inventory 及家用端 handoff；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端最新交付：SC303 管制圖月報表（2026-11-23）

- [x] 核對 `frmQueryMnthVarChartRPT`／`frmRPTChartMnth` inline Designer、`wsSPC.LoadSPCChartMonthReport/ChkSampleSizeforMonthReport`、`clsSPC` 同名 Core 及 QC／SYS／SC302 lookup。
- [x] 完成 `/YMES/SPC/MonthChartReport` DEV：Report Code 與 QC Item picker、Combine／Main、From／End、Key Node、Factor 多值、Get Last Month、三期月報 Grid；新增 [SC303 規格](docs/modules/SPC/管制圖月報表.md)，更新 Index、Inventory 和家用端 handoff。
- [x] 記錄 Code picker 只帶入 QC Item／Main／Factor；一般 Service 不收 ReportNo。Combine 先檢 SampleSize，Main QC Item 決定 Chart Basis／SampleSize，Core 再彙整多 QCI 的 RawData；Get Last Month 預設 true，關閉後只算本期。
- [x] 直接表沿用 QC302 Chart Basis／Detail Log、QC205 Variable Factor／Factor Log、QC210 Variable Detail Log references；無新增表。SC302 `TBLSPCMONTHRPTCODE` 缺 DDL／metadata 已另列 handoff；桌機 Oracle profile 不可用，本輪未連 Oracle／YMES PostgreSQL。
- [x] 標記 Core 的 Excluded=0、SPCID=0 limit lookup、Run3 無資料時剔除、dynamic Factor SQL／無列數限制／6,000,000ms timeout，以及 R1/R2 欄位未填等行為。
- [ ] 家用端 pull 後核對 live migrations，與 SC302 合併確認 Code API；正式查詢須登入／SC303 權限、參數化條件、Factor metadata allowlist、限制日期／資料列／計算時間，明確保留或記錄舊統計差異。
- [x] SC303 公司端 DEV／來源規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC302 管制圖月報表編碼（2026-11-23）

- [x] 核對 `frmMonthRPTCodeBasis`／`frmMonthRPTCodeBasisDef` inline Designer、`wsSPC.LoadMonthRPTCode/AddMonthRPTCode/DelMonthRPTCodeBasis`、`clsSPC` 同名 Core，以及 QC Item／Factor／MES Parameter lookups。
- [x] 完成 `/YMES/SPC/MonthRPTCodeBasis` DEV：ReportNo 清單、ADD／EDIT／Copy／多選整組刪除、QC Item 多選與 Main、Factor 值設定及明細；新增 [SC302 規格](docs/modules/SPC/管制圖月報表編碼.md)，更新 Module Index、Function Inventory 與家用端 handoff。
- [x] 記錄 Core 以 ReportNo 建 QC Item／Factor DataRelation；Factor 子表沒有 QCItemNo；新增為 QC Item × Factor 列寫入，空 Factor 寫 `NA`；編輯 Service 未實作，舊 Form 刪除再新增且非原子。
- [x] `TBLSPCMONTHRPTCODE` 在 repo references 找不到 Oracle DDL／metadata／PG CREATE-only；桌機受保護 Oracle profile 不可用，本次未連 Oracle／YMES PostgreSQL，沒有猜 schema。
- [ ] 家用端 pull 後核對 live schema／migrations；依可信 Oracle metadata 補缺 schema，參數化並以交易實作 aggregate 新增／替換／刪除，驗證 SC303 消費的多 QC Item、Main 與 Factor mapping。
- [x] SC302 公司端 DEV／來源規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC301 製程能力報表（2026-11-23）

- [x] 核對主 Form／inline Designer、ALL 詳細報表、YMW 報表與 Chart、`wsSPC` 兩個 Service／Core methods、QC Item／Factor／MES Parameter lookup。
- [x] 完成 `/YMES/SPC/ChartAllCapability` DEV：多選 Issue Variable QC Item、動態 Factor 條件、週／月／年／ALL、Lot State／Result、CalRule、CP／CPK／PP／PPK／CA／Mean／EstSd／Sd、動態週期 Grid 及選列趨勢視窗；新增 [SC301 規格](docs/modules/SPC/製程能力報表.md)，更新 Index、Inventory 與兩端 TODO。
- [x] 記錄 ALL 與週／月／年查詢分支、預設 MONTH／兩個月日期值、批次／結果／因子篩選、period boundary 和點選 Chart 流程。DEV 指標使用固定假資料，不冒充 SPC 統計重算。
- [x] QC Item／Factor、QC302 Chart Basis／Detail、Variable Factor／Detail log 使用 repo 既有 DDL／CREATE-only references，SC301 無新增表。桌機 Oracle profile 不存在，未直連 Oracle／YMES PostgreSQL、未猜 DDL。
- [x] 舊 Core RawData 查詢固定 `Excluded=0`，與 Lot State 的 Excluded／Isolated 選項可能不一致；動態 Factor SQL 字串拼接且無上限，Service timeout 6,000,000ms，已列入 handoff。
- [ ] 家用端核對 live schema／migration、Factor metadata 及完整統計公式；所有值參數化並限制 QC Item／Factor／日期／週期／輸出列數，FactorNo 使用授權 allowlist。
- [ ] 家用端統一 Lot State／Result 對計數與指標的定義，核對 CalRule≥25、週界和部分月份／年度區間；若修正 `Excluded=0` 差異，記錄相對舊程式的行為差異。下一個未完成 SPC FunctionKey 為 SC501。

## 公司端最新交付：SC216 品管項目綁定紀錄表（2026-11-23）

- [x] 核對 `frmQcItemBindingHisLog`／Designer、`wsSPC.LoadQCItemLogData`、`kcSPC.LoadQCItemLogData` 與 `clsQCBasis.UpdQCItemBindLog`／`AddQCItemBindLog` 寫入流程。
- [x] 完成 `/YMES/SPC/QcItemBindingHisLog` DEV：五種 QC Item Type 與 Issue lookup、可選 Type／ExecuteStatus、預設最近 7 天 inclusive 日期、Product／OP／Material Type／MaterialNo 四個父子歷程頁籤；新增 [SC216 規格](docs/modules/SPC/品管項目綁定紀錄表.md)，更新 Index、Inventory 與兩端 TODO。
- [x] 寫入來源以 ExecuteStatus 0／1／2 區分新增綁定／更新綁定／解除綁定；查詢以 DataRelation 回傳父子表，明細由 Form 排序。Core relation keys 未包含 ProductNo／ProductVersion，需避免多產品時重複掛接。
- [x] `TBLQCITEMBINDLOG` Oracle source DDL／metadata 與 PostgreSQL CREATE-only 已在 MTL QC Item table references；無新增表。桌機受保護 Oracle profile 不存在，本次使用 repo reference，未直連 Oracle／YMES PostgreSQL、未猜 DDL。
- [ ] 家用端核對 live schema／migration，將日期、Type、Status、QC Item 參數化並限制日期跨度與父子結果數；父子資料使用包含 Product／Version 的明確綁定鍵和一致性 snapshot，穩定排序分頁。
- [ ] 家用端核對部署版 ValueList 的 QCItemType／ExecuteStatus／Inline 翻譯對照；修正舊 DataRelation 遺漏 ProductNo／ProductVersion 的行為需記錄差異。下一個未完成 SPC FunctionKey 為 SC501。

## 公司端最新交付：SC215 管制線修改紀錄（2026-11-23）

- [x] 核對 `frmChartLineEditLog`、inline Designer、`wsSPC.ShowControlChartLineData`、`kcSPC.ShowControlChartLineData` 與 `Load_Check_StartTime`。確認 WinForms 實際只開放 Variable；Attribute radio 隱藏。
- [x] 完成 `/YMES/SPC/ChartLineEditLog` DEV：QC Item／Product／Customer／Material／Vendor 假 lookup、未勾選的預設日期、Query、由 snapshot 重建新增／規格修改／管制線修改唯讀 Grid。新增 [SC215 規格](docs/modules/SPC/管制線修改紀錄.md)，更新 Index、Inventory 與兩端 TODO。
- [x] 記錄來源差異：Form 不傳日期給 Service；日期在歷程重建後用嚴格 `>`／`<` 過濾。Core 查詢無上限且串接 SQL；`CustomerNo` 欄位檢查與 QC302 `CUSTOMER` DDL 不符。舊 `Old_ROW` 未按 SPCID 比較，並可能在多圖別歷程誤比。
- [x] Basis／DetailLog Oracle source DDL 與 PostgreSQL CREATE-only 已有 QC302 references，無新增表。桌機受保護 Oracle profile 不存在，未直連 Oracle／YMES PostgreSQL、未猜 DDL。
- [ ] 家用端核對 YMES live schema／migrations；參數化所有條件、限日期跨度／FactorSerial／結果數並穩定排序分頁。先重建完整 timeline 再套日期，否則區間首筆可能被誤標新增。核對 Customer 欄位是否應對應 `CUSTOMER`。
- [ ] 家用端決定是否修正 SPCID 比較與排序，若按 FactorSerial＋SPCID＋StartTime 配對，記錄相對舊 `Old_ROW` 的行為差異；Factor 值採授權 metadata allowlist 和固定 JSON 欄位，不以動態識別字組 SQL。下一個未完成 SPC FunctionKey 為 SC501。

## 公司端最新交付：SC214 管制圖分析_以要因查詢（2026-11-23）

- [x] 直接核對 `frmQueryBarControlChartByFactor`、`wsSPC.LoadControlChartDataByFactor`、`kcSPC.LoadControlChartDataByFactor` 與共用 `SC_AnsLineBarChart`：Factor 多選、KeyNode、FactorSerial summary、資料／圖表／Histogram drilldown。
- [x] 完成 `/YMES/SPC/ControlChartAnalysisByFactor` DEV：MES Parameter 類型／lookup 假條件、Factor AND／同因子多值 OR、群組摘要、選取群組明細圖表／Raw Data／Histogram，以及 Refresh／Save／Print 假互動；更新 [SC214 規格](docs/modules/SPC/管制圖分析以要因查詢.md)、Index、Inventory、兩端 TODO。
- [x] 查詢行為差異已記錄：Service 未傳 QCItemNo，Core summary 不套用日期；Short-run tab 在 Form Designer 隱藏。Factor 欄位識別字和值被舊 Core 拼入 SQL，不沿用。
- [x] 群組／量測所需 Chart Basis、Variable FactorLog DDL 與 CREATE-only 已有 QC302／QC205 references；無新增資料表。桌機受保護 Oracle profile 不存在，本輪未連 Oracle／YMES PostgreSQL，未猜 DDL。
- [ ] 家用端先核對 live schema／migrations；API 決定是否限定 QCItemNo、是否修正日期 summary 的無效條件，並記錄行為差異。Factor identifier 只接受授權 metadata allowlist；Factor 值全部參數化，設日期／條件數／回傳筆數上限與穩定分頁。
- [ ] Drilldown 重用 SC206 chart analysis contract，限制 SC214 ACL、所選 FactorSerial／QCItemNo、日期或 LatestLots，回傳受限量測、limit／rule 與點選明細。下一個未完成 SPC FunctionKey 為 SC501。

## 公司端最新交付：SC213 出貨報告（SPC COA）（2026-11-23）

- [x] 依 `frmSPC_COA`、標準／THEIL `wsSPC.LoadLotSPCMeasureData` 與 `kcSPC.LoadLotMeasureData` 核對 Variable／Attribute 查詢、COA 最新資料、Factor 欄位、模板匯出和來源缺陷；完成 `/YMES/SPC/CoaReport` DEV 與 [SC213 規格](docs/modules/SPC/出貨報告.md)。
- [x] DEV 提供 QC Item／計量群組選擇、可選日期及 Lot／MO／Product／OP 條件、兩類結果、Factor 顯示選擇、COA token 預覽、模板選擇與本機輸出模擬。OPNo 依舊程式實際行為不套用，頁面明示。
- [x] 計量／計數 SPC 表沿用 repo references；`TBLSPCATTDETAILLOGCOMPONENT` 與 `TBLSPCXLSFILE` 缺可信 DDL／metadata／PG CREATE-only。公司端 Oracle profile 不存在，未連 Oracle／PostgreSQL、未猜 schema。
- [ ] 家用端核對 SPC 主／明細表、`TBLSPCATTDETAILLOGCOMPONENT`、`TBLSPCXLSFILE` 與 live schema／migrations。沒有可信 metadata 前不要推測建表；使用 COA 模板 bytes 時需完整串流、檔案大小／型別限制與權限控制。
- [ ] 家用端決定 OPNo 是否在正式 API 實際篩選；舊 Service/Core 雖接收畫面 XML，未解析或傳遞 OPNo。維持相容時須明示無效果，若修正需記為行為差異。查詢先取跨全期每組 QCItemNo＋LotNo 最新資料再套日期；API 加日期跨度、QC Item／Lot 數及結果列上限，Factor 識別字使用 metadata allowlist，值一律參數化。
- [ ] COA API 限縮 Attribute error/component/tape 明細至已查詢 SPCSerial；模板／匯出避免伺服器端 Excel COM。公司端未實作正式 API/schema；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端最新交付：SC212 計數型管制圖（2026-11-23）

- [x] 直接核對 `frmQueryAttChart`／`frmAnsAttChart`／`frmAnsAttChartSetLimit`、標準 `wsSPC`、`kcSPC` 及 QC Item／Factor lookup；確認可選日期、Normal／Excluded 的 0／1／全選語意、Error detail、Lot 狀態更新與 chart limit 讀寫。
- [x] 完成 `/YMES/SPC/AttributeChart` DEV：假 QC Item／Factor、四種 P／np／C／U 圖、篩選、選點與原因明細、界線編輯／重算、Lot 狀態模擬；新增 [SC212 規格](docs/modules/SPC/計數型管制圖.md)，更新 index、inventory 和家用端 handoff。
- [x] `TBLSPCATTBASISLOG`／`TBLSPCATTDETAILLOG`、`TBLQCREASONBASIS`、`TBLSPCATTLIMIT` 沿用 repo references。`TBLSPCATTCHARTLIMIT` 缺 Oracle DDL／metadata／PG CREATE-only；舊 Core 會在查詢中動態 `ALTER TABLE`，不可移植。公司桌機受保護 Oracle profile 不存在，未連 Oracle、未猜 DDL，也未連 YMES PostgreSQL。
- [ ] 家用端核對 Attribute／Reason／Limit live schema 與 `TBLSPCATTCHARTLIMIT` 是否存在；沒有可信 metadata 前不要建猜測 schema，也不要複製動態 Factor 欄位 DDL。以固定 schema 保存 Factor 條件與管制界線。
- [ ] 家用端提供登入及 SC212 Function ACL 保護的 Attribute QC Item／Factor lookup、限量圖表資料與選取 SPCSerial 的原因明細 API。FactorNo 使用 metadata allowlist，所有 Factor values 參數化；限制日期、批次、因素及明細數。
- [x] SC212 公司端 DEV／來源規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC211 拒收率／百萬不良數管制圖（2026-11-23）

- [x] 核對 `frmQueryLRRandPPMChart`／`frmAnsLRRandPPMChart`／`frmSetLimitLine`、Customer 與標準 `wsSPC.LoadSPCLRRandPPMAttLogData`、標準 `kcSPC.LoadSPCLRRandPPMAttLogData`；確認週／月／年期間、VISERA calendar 分支、狀態篩選、Result=0 才接受及 LRR／雙系列 PPM 公式。
- [x] 完成 `/YMES/SPC/LrrPpmChart` DEV：QC Item／Factor 假資料選取、日期與期間條件、LRR／PPM、彙總圖表／明細、手動目標線與超標提示、Save／Export／Print 無副作用提示。新增 [SC211 規格](docs/modules/SPC/拒收率百萬不良數管制圖.md)，更新 Index、Function Inventory 與家用端 handoff。
- [x] `TBLSPCATTBASISLOG` 沿用 Attribute Oracle source DDL／PostgreSQL CREATE-only；VISERA 專用 `TBLSYSCALENDAR` 的 DDL／metadata／CREATE-only 在 repo 找不到。公司桌機受保護 Oracle profile 不存在，本輪未連 Oracle、未猜建 calendar，也未連 YMES PostgreSQL。
- [ ] 家用端核對 live `TBLSPCATTBASISLOG`／既有 migrations 與 `TBLSYSCALENDAR`。只有取得可信 metadata 才建立日曆 CREATE-only；正式 API 限制日期跨度／回傳期間，FactorNo 由授權 QC Item metadata allowlist 控制，所有值參數化。
- [x] SC211 公司端 DEV／來源規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC210 柏拉圖分析（2026-11-23）

- [x] 核對 `frmQueryPareto`／`frmAnsPareto` 與 Detail／Rank／Section／Fishbone／Last4Week forms、Customer／標準 `wsSPC.LoadSPCAttLogData`、`kcSPC.LoadSPCAttLogData`／`LoadSPCAttDetailLogSection`。查詢載入 QC Item／日期／Factor 後，狀態、重測、ReasonType 與統計在結果視窗處理。
- [x] 完成 `/YMES/SPC/ParetoDiagram` DEV：多 QC Item、Factor 聯集、多值條件、日期、狀態／重測／Scrap／Defect、五種排序指標、Top N 柏拉圖與 Reason detail／Fishbone／Rank／Section／Pie／Last 4 Weeks 模擬；Export／Save／Print 僅提示。新增 [SC210 規格](docs/modules/SPC/柏拉圖分析.md)，更新 Index、Function Inventory 與家用端 handoff。
- [x] `TBLSPCATTBASISLOG`／`TBLSPCATTDETAILLOG`、`TBLQCREASONBASIS` 沿用既有 references。Section Detail 使用的 `TBLSPCATTDETAILLOGSECTION` 缺 Oracle DDL／metadata／PG CREATE-only；受保護 Oracle profile 不存在，本輪未連 Oracle、未猜 CREATE，也未連 YMES PostgreSQL。
- [ ] 家用端 pull 後核對 `TBLSPCATTDETAILLOGSECTION` live schema／既有 migration；無可信 DDL 前不猜建表。正式 query 限制日期跨度、批次與 detail 筆數；FactorNo metadata allowlist、值參數化；核對 Product PCS 的 `wsPRD.LoadProductProperty` lookup。
- [x] SC210 公司端 DEV／來源規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC209 不良率管制圖看板（2026-11-23）

- [x] 核對 `frmQueryPChartSignBoard`／`frmPChartSignBoard`、Customer `wsQC`／`wsSPC` 與標準 `kcSPC`：Attribute QC Item、Factor lookup、多值條件、6 分鐘預設刷新、最近 `LimitLotNum`、Scrap／Sample Chart、limit fallback、ErrorType 0 明細及 Violation／Rule。
- [x] 完成 `/YMES/SPC/PChartSignboard` Vue DEV 頁；點選圖表批次同步明細，Refresh／Save Graph 以本機假資料模擬；更新 [SC209 規格](docs/modules/SPC/不良率管制圖看板.md)、Index、Function Inventory 與家用端 handoff。
- [x] Attribute basis/detail、reason basis、`TBLSPCATTLIMIT` 沿用現有 references。`TBLSPCATTVIOLATIONCONTENT` 缺 Oracle DDL／metadata／PG CREATE-only；公司桌機受保護 Oracle profile 不存在，本輪未連 Oracle、未猜 DDL，未連 YMES PostgreSQL。
- [ ] 家用端 pull 後核對 `TBLSPCATTVIOLATIONCONTENT` live schema／migration；無可信 DDL 前不要猜建表。正式 query 限制批次、Error detail／Violation 筆數，FactorNo 用 QC metadata allowlist，所有值參數化。
- [x] SC209 公司端 DEV／來源規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC208 散佈圖分析（2026-11-23）

- [x] 核對 `frmQueryScatterChart`／inline Designer、`frmAnsScatterChart`、`ScatterChartLayer`、Customer `wsSPC.LoadScatterChartData` 與標準 `kcSPC.LoadScatterChartData`。
- [x] 完成 `/YMES/SPC/ScatterDiagram` DEV：兩個不同 QC Item、共同 FactorNo、可選日期、Lot Report State／Result、LotNo + SerialNo 配對、散佈圖、關聯統計明細；Save Graph／Export 為無副作用提示。
- [x] 新增 [SC208 規格](docs/modules/SPC/散佈圖分析.md)，更新 Module index、Function Inventory 與家用端 handoff。Factor lookup 及相關統計為假資料／近似算法，已記錄未實作的 Product Factor 相依篩選與檔案輸出。
- [x] 計量／Factor log 沿用 QC205 source DDL 與 QC210 CREATE-only reference，沒有新增表。桌機受保護 Oracle profile 不存在，本次未連 Oracle；未連 YMES PostgreSQL、未執行 build／test／browser。
- [ ] 家用端比對 `TBLSPCVARFACTORLOG`／`TBLSPCVARDETAILLOG` live schema／migrations；確認 LotNo + SerialNo 重複配對規則、LotState／Result 及 ScatterChartLayer 舊統計公式。正式查詢限制日期／筆數；Factor 欄位採 metadata allowlist、值參數化。
- [x] SC208 公司端 DEV／規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC207 彙整分析圖（2026-11-23）

- [x] 直接核對 `frmQueryLineBarChart`／inline Designer、共用 `frmAnsLineBarChart`、Customer `wsSPC`、標準 `kcQC`／`kcSPC`；確認 QC Item／動態要因、多值查找、日期、短程轉換公差，以及資料／Line Chart／Histogram／FactorAnalysis／MaxMinMean 流程。
- [x] 完成 `/YMES/SPC/LineChartAnalysis` DEV：QC Item picker、ParameterType 0／1 多選及 2 自由輸入要因、日期條件、Short-Run relative／absolute 選項、三種查詢按鈕與五種分析檢視。
- [x] 新增 [SC207 規格](docs/modules/SPC/彙整分析圖.md)，更新 Module index、Function Inventory 與家用端 API/schema handoff；圖表與統計僅為簡化假資料。
- [x] 沿用 QC302／QC205／QC210 references，未新增業務表。`TBLSPCLIMIT` fallback 缺同版 Oracle DDL／metadata／CREATE-only；桌機受保護 Oracle profile 不存在，沒有連 Oracle 或猜 SQL；未連 YMES PostgreSQL，未執行 build／test／browser。
- [ ] 家用端比對 PostgreSQL live schema／migration，核實 `TBLSPCLIMIT` fallback；正式 API 限制日期跨度及資料量，參數化值、動態 Factor 欄位採 metadata allowlist，重用 Core limit／Rule／Violation／Statistic 規則。
- [x] SC207 公司端 DEV／規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC206 管制圖分析（2026-11-23）

- [x] 核對 `frmQueryBarControlChart`／inline Designer、`frmAnsLineBarChart`、Customer `wsQC`／`wsSPC`、標準 `kcQC`／`kcSPC`；記錄 QC Item／FactorSerial／Factor、一般與短程圖、日期／最近批數、ChartType、ERF／Hold／Rule、Histogram、Save／Print 流程。
- [x] 完成 `/YMES/SPC/ControlChartAnalysis` DEV：QC Item picker、一般／短程群組、KeyNode／期間／最近批數條件、X-R／X-S／X-Rm 假圖、資料點明細、Histogram、ERF／Hold 標示及刷新／儲存／列印模擬。
- [x] 新增 [SC206 規格](docs/modules/SPC/管制圖分析.md)，更新 Module index、Function Inventory 及家用端 API/schema handoff；圖表、統計與限值皆為展示用簡化假資料，不是 Core 正式結果。
- [x] 沿用 QC302 Chart Basis／Detail／Rule 與 QC205／QC210 variable references；`TBLSPCLIMIT` fallback 缺同版 DDL／metadata／CREATE-only。桌機受保護 Oracle profile 不存在，沒有連線或猜 SQL；未新增業務資料表，未連 YMES PostgreSQL，未執行 build／test／browser。
- [ ] 家用端比對 live schema／migrations，核實 SC206 分析呼叫所需資料與 `TBLSPCLIMIT` fallback；正式 API 限制資料筆數／日期範圍，參數化值並以 QC Item Factor metadata allowlist 控制動態欄位。Save Graph 另核授權與檔案上限。
- [x] SC206 公司端 DEV／規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC205 管制圖看板（2026-11-23）

- [x] 直接核對 `frmQueryChartSignBoard`／inline Designer、`frmVar_ChartSignBoard`、Customer `wsQC`／`wsSPC`、標準 `kcQC`／`kcSPC`；確認 QC Item 篩選、在線 FactorSerial 群組、X-R／X-S／X-Rm、違規點、刷新及 Save Graph 呼叫。
- [x] 完成 `/YMES/SPC/ChartSignboard` DEV：QC Item／Data Type 選擇、群組清單、在線要因、假管制圖／能力指標／違規點明細、計時與手動刷新、儲圖提示。
- [x] 新增 [SC205 規格](docs/modules/SPC/管制圖看板.md)，更新 Module index、Function Inventory 及家用端 handoff；使用 repo 既有 QC302／QC205 DDL references，沒有新增表或猜測 DDL。未連 Oracle／PostgreSQL，未執行 build／test／browser。
- [x] DEV 僅使用本機假資料；圖表界線、Cp／Cpk 和違規標示是簡化示意。定時刷新不重新查詢資料，Save Graph 不產生／傳送檔案。
- [ ] 家用端比對 QC／SYS lookup、Chart Basis／Detail Log、Variable Factor／Detail Online／Violation 等 live schema／migrations；正式算法需採來源 Core 規則。新增限量、參數化、Function 權限 API；Save Graph 限制格式／bytes／檔名或依需求不開放。
- [x] SC205 公司端 DEV／規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC204 Excel 匯出樣板（2026-11-23）

- [x] 依 `frmXlsSourceFileControl`、Customer `wsSPC`／標準 `kcSPC` 核對 Control Chart／AutoRPT／COA 類別、樣板 CRUD、BLOB 上下載與 auto-seed。
- [x] 完成 `/YMES/SPC/XlsSourceFileControl` DEV：四種 type、樣板清單、Add／Edit／Copy／多選 Delete／Confirm／Cancel／Download 假互動；檔案只記檔名／大小，不讀取或上傳 bytes。
- [x] 新增 [SC204 規格](docs/modules/SPC/Excel匯出樣板.md)、更新 Module index、Function Inventory 與家用端 handoff；未連 YMES PostgreSQL，未執行 build／test／browser。
- [x] 已確認 Control Chart／COA／AutoRPT 樣板 binary 檔名和本機來源檔存在；只引用 DEV fixtures，沒有複製到 YMES repo。
- [ ] `TBLSPCXLSFILE` 缺同版 Oracle source DDL／metadata／PG CREATE-only；桌機受保護 Oracle profile 不存在，未查 Oracle或猜 BLOB／欄位／key／index。取得唯讀 metadata 後補 source reference 與 CREATE-only handoff。
- [ ] 家用端先比對 YMES live schema／migration；正式 API 需 FunctionNo 授權、檔案大小／副檔名／內容驗證、參數化 metadata、BLOB 上下傳、版本衝突處理與明確 batch delete 語意。修正 legacy 長度少一 byte、空 body 假成功；確認 Core Oracle／MSSQL-only 需換 PostgreSQL data access。
- [x] SC204 公司端 DEV／規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC203 資料修改記錄（2026-11-23）

- [x] 依 `frmQueryDataEditLog`、`wsSPC.LoadSPCDataHistory`、`kcSPC.LoadSPCDataHistory` 核對計量／計數修改歷程、QC Item／日期／Editor 條件與唯讀 Grid；確認 SC201 使用的 AddSPC*DataEditLog 寫入欄位。
- [x] 完成 `/YMES/SPC/DataEditLog` DEV：Attribute／Variable 切換、Issue／Stop QC Item、Editor、可選日期、修改前後值明細；資料全在頁面記憶體。
- [x] 新增 [SC203 規格](docs/modules/SPC/資料修改記錄.md)、更新 Module index、Function Inventory 與家用端 handoff；未連 YMES PostgreSQL，未執行 build／test／browser。
- [x] Variable `TBLSPCVAREDITLOG` 沿用 QC205 Oracle reference 與 QC210 CREATE-only；Attribute `TBLSPCATTEDITLOG` 沿用既有 Oracle DDL，新增 `database/reference/mestest_qc_attribute_data_edit_log_create.sql` CREATE-only handoff，未套用。
- [ ] 家用端比對 YMES live schema／migrations；正式查詢需 FunctionNo 授權、QC Type allowlist、參數化日期／Editor／QC Item、分頁與筆數上限。VISERA IQC／IPQC／OQC 舊缺陷碼特殊分支需另核企業設定及 WIP Cont metadata。
- [x] SC203 公司端 DEV／規格交接完成；SC204 已依序交接，下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC202 Lot 檢測資料（2026-11-23）

- [x] 依 THEIL_BU1 `frmQueryDataByLotNo_THEIL_BU1`、`THEIL.wsSPC.LoadLotSPCMeasureData`、`MEStc_THEIL.clsSPC.LoadLotMeasureData` 核對查詢條件、兩類 SPC 結果、要因及元件缺陷明細。
- [x] 完成 `/YMES/SPC/DataByLotNo` DEV：Lot／QC Item 模式、計量／計數切換、日期／QC Item 群組／Factor 條件、Lot 分組結果與唯讀明細；資料全在頁面記憶體。
- [x] 新增 [SC202 規格](docs/modules/SPC/Lot檢測資料.md)、更新 Module index、Function Inventory 與家用端 handoff；未連 YMES PostgreSQL，未執行 build／test／browser。
- [x] 計量／計數 SPC 表沿用 repo QC205／QC210／attribute references。`TBLSPCAttDetailLogComponent` 缺同版 Oracle source DDL／metadata／PG CREATE-only；桌機受保護 Oracle profile 不存在，未查 Oracle、未猜 schema。
- [ ] 家用端比對 YMES live schema／migrations，核實元件缺陷明細來源；正式查詢需登入／FunctionNo 授權、限量／分頁、參數化條件與動態 Factor 欄名 allowlist。
- [x] SC202 公司端 DEV／規格交接完成；SC203、SC204 已依序交接，下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC201 SPC 資料維護（2026-11-23）

- [x] 依 `frmQueryData_THEIL_BU1`、`frmAnsAttRawData_THEIL_BU1`、`frmAnsVarRawData`、`wsSPC`、`clsSPC` 核對計數／計量／群組查詢、明細、授權、修改、刪除、歷程及補開 ERF。
- [x] 完成 `/YMES/SPC/DataMaintenance` DEV：動態 QC Item／要因與 Lot／日期查詢、Basis／Raw Data／統計／歷程、編修／取消、計數量守門、計量統計重算、刪除警告及權限模擬、補開假 ERF；資料全在頁面記憶體。
- [x] 新增 [SC201 規格](docs/modules/SPC/SPC資料維護.md)、Module index、Function Inventory 進度與家用端 handoff；未連 YMES PostgreSQL，未執行 build／test／browser。
- [x] 計數與計量 SPC DDL 沿用 repo attribute／QC205／QC210 references。`TBLWIPCONT_QCITEM`、`TBLWIPCONT_SAMPLECOMPONENT`、`TBLWIPCONT_DEFECTCODE` 缺同版 Oracle source DDL／metadata／CREATE-only；桌機受保護 Oracle profile 不存在，未查 Oracle、未猜 schema。
- [ ] 家用端比對 live schema／migration，核對 SPC／WIP／ERF／edit log 關聯完整性與刪除交易；正式 API 必須分別檢查 `SPCDATAEDITATT`、`SPCDATAEDIT`、計量刪除群組權限，並限制查詢、參數化更新及新增 concurrency guard。
- [ ] 家用端重驗計數 GoodQty = SampleQty - ScrapQty、計量統計重算但不重判 Result、FactorSerial 最新批次警告、ERF/WIP 子資料連帶刪除順序；補開 ERF 透過 `WP_BRERFCreate` 正式契約。
- [x] SC201 公司端 DEV／規格交接完成；SC202–SC214 已依序交接，下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC108 進料檢驗_元件（2026-11-23）

- [x] 依 `frmIncomingQCFormComponent`／Def／QC Item Map、`wsSPC`、`clsSPC`、`clsBasis_UPD` 核對七狀態、單據 CRUD／Copy、QC Item Map、元件明細、狀態轉換、ERP callback、複判及 `WP_BRERFCreate` 分支。
- [x] 完成 `/YMES/SPC/IncomingQCFormComponent` DEV：Header CRUD／Confirm、元件 CSV／XLSX／貼上與 Qty 守門、Map、SPC 假結果、Receive／Reject／Concession callback 成敗及 Revise；不呼叫資料庫、SPC、ERP／sQMS、ERF。
- [x] 新增 [SC108 規格](docs/modules/SPC/進料檢驗_元件.md)、Module index、Function Inventory 進度及家用端 handoff；未連 PostgreSQL，未執行 build／test／browser。
- [x] `TBLSPCIQCFORMCOMPONENT`、`TBLSPCIQCFORMCOMPQCITEMMAP`、`TBLSPCIQCCOMPONENT` 缺同版 Oracle source DDL／metadata／PG CREATE-only；桌機受保護 profile 不存在，未查 Oracle、未猜 schema。另記錄刪 Header 未見清理元件明細及 Core Map result collection 重複執行風險。
- [ ] 家用端先核對 YMES live schema／migration 並取得可靠三表結構，再決定必要 CREATE／forward migration；實作 Header、Map、元件清單 replace、Confirm、SPC 結果及狀態 API，處理 DataStamp CAS、component orphan、重複 SQL、callback idempotency／部分成功補償與 `WP_BRERFCreate`。
- [x] SC108 公司端交接完成；SC201–SC214 已依序完成，下一個未完成 SPC FunctionKey 為 SC501。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端交接：SC107 匯入計量檢測數據（2026-11-23）

- [x] 核對 `frmImport_VarMeasureData`／inline Designer、`frmFileTypeSelect`／Designer、`wsSPC.AutoBRSPCContorl_Var`／`LoadSPCImportData`、`clsMDS.funAutoBRSPCContorl_Var` 與 `clsSPC.UpdVar_TestValue`／待檢清單／限值／違規路徑。
- [x] 完成 `/YMES/SPC/VariableMeasurementImport` DEV：一般／元件欄位範本、XLSX／CSV 載入、開發範例、逐列勾選、Check／Save、失敗訊息及已儲存鎖定狀態。DEV 僅在頁面記憶體，不呼叫服務／資料庫。
- [x] 新增 [SC107 規格](docs/modules/SPC/匯入計量檢測數據.md)、Module index、Function Inventory 進度及家用端 handoff；未連 PostgreSQL，未執行 build／test／browser。
- [x] `LoadSPCImportData` Core 直接查 `TBLSPCImportData`，但 SC107 主 Form 搜尋未見呼叫；repo 缺該表 Oracle source DDL／metadata／PG CREATE-only。共用計量寫入表需依 SC101 handoff 與 QC205 references 對照，桌機受保護 Oracle profile 不存在，本次未查 Oracle、未猜 schema。
- [ ] 家用端確認 `LoadSPCImportData` 的真實呼叫端，再決定 `TBLSPCImportData` 是否需正式 API/schema；若需要，先取得 MESTEST DDL／metadata 並比對 live schema。
- [ ] 正式端逐表核實 `funAutoBRSPCContorl_Var` 的 SPC Online／Log／Statistic／Factor／Limit／Violation／SPC Lot QC List 寫入與交易 helper；檢查多列部分失敗、serial 併發、Check 結果不可被信任、SPC 待檢以及條件式 Lot／ERF／通知副作用與補償，提供參數化預覽／檢查／儲存和逐列結果。
- [x] SC107 公司端 DEV／規格完成；SC108「進料檢驗_元件」已接續交付。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC106 出貨檢驗單（2026-11-23）

- [x] 核對 `frmOQCForm`／inline Designer、`frmOQCFormDef`／inline Designer、QC Item Map Form、`wsSPC`、`clsSPC`、`clsBasis_UPD` 及產品／OP／WIP lookup。
- [x] 完成 `/YMES/SPC/OutgoingQCForm` DEV：五狀態、單據 CRUD／Copy／Confirm、Map、SPC 假結果、ERP callback 成敗模擬、ERP 來源待檢退回未確認。
- [x] 新增 [SC106 規格](docs/modules/SPC/出貨檢驗單.md)、Module index 及家用端 API／schema handoff；未連 PostgreSQL，未執行 build／test／browser。
- [x] `TBLSPCOQCFORMQCITEMMAP` Oracle source DDL／PG CREATE reuse QC216 reference；`TBLSPCOQCFORM` Header DDL／metadata／PG CREATE-only 缺失。桌機受保護 Oracle attachment/profile 不存在，本次未查 Oracle、未猜 Header schema。
- [ ] 家用端比對 Header live schema／migration，取得可靠 MESTEST Header DDL／metadata 後才補 CREATE-only；核對 OQC Map 是否與共用 reference 同版。
- [ ] 正式 API 驗證 OQC Form／ERP source ownership、參數化限量查詢、DataStamp CAS、Header＋Map 交易及 QC Map 全量取代；核對 `UpdOQCFormQCItemMapResult` 重複執行 collection 的實際副作用。
- [ ] TIPTOP／T100 ERP callback 保存 idempotency、request／response、錯誤／重試／對帳，外部成功後才更新 OQC Status；確認 WFGP skip 行為與 ERP owner 契約，定義 callback timeout／本機 CAS 衝突補償。OP `SPCInspAbnormalHoldLot` 的 `WP_BRERFCreate` 保持獨立交易並處理部分成功。
- [x] SC106 公司端 DEV／規格完成；清冊下一項 SC107「匯入計量檢測數據」，已完成並交接。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC105 PQC 檢驗單（2026-11-23）

- [x] 核對 `frmIPQCForm`／inline Designer、`frmIPQCFormDef`／inline Designer、QC Item Map Form、`wsSPC`／`wsPRD`／`wsWIP`／`wsSYS`、`clsSPC` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/SPC/InProcessQCForm` DEV 頁：6 狀態、Product／Module／Lot fixture、CRUD／Copy／Confirm、QC Item Map、SPC 假結果、SFT 六類 Qty 守恆、允收／拒收／特採及 WIP Hold／Wait 提示。
- [x] 新增 [SC105 規格](docs/modules/SPC/PQC檢驗單.md)、Module index 與家用端 handoff；未連 PostgreSQL，未執行 build／test／browser。
- [x] `TBLSPCIPQCFORM` Oracle DDL／PG CREATE 沿用 repo WP201 reference；`TBLSPCIPQCFORMQCITEMMAP` 缺同版 Oracle DDL／metadata／PG CREATE-only。桌機受保護 attachment/profile 不存在，本次未查 Oracle、未猜 Map schema。
- [ ] 家用端 Pull 後比對 WP201 reference 的主表與 live schema／migration；取得 Map table 可靠 Oracle metadata 後才補 CREATE-only。正式 API 重驗 Product／Module／Lot／OP／QC Item／ModuleType、DataStamp 與 `IPQCFORMNO` 序號。
- [ ] 正式 API 設計 SFT Qty 守恆及 callback idempotency／重試／對帳；驗證拒收 + `S_OffLineHold` 時 WIP／ERF 的 Hold／Wait 寫入順序、部分成功與補償。公司端 DEV 不呼叫外部服務。
- [x] SC105 公司端 DEV／規格完成；清冊下一項 SC106「出貨檢驗單」。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC104 終檢檢驗單（2026-11-23）

- [x] 核對 `frmFQCForm`／inline Designer、`frmFQCFormDef`／inline Designer、`frmFQCFormQCItemMap`、`wsSPC`／`wsPRD`／`wsWIP`／`wsSYS`、`clsSPC` 與 `clsBasis_UPD`。
- [x] 完成 `/YMES/SPC/FinalQCForm` DEV 頁：5 個狀態、單據 CRUD／Copy／Confirm、待檢頁未開始單據刪除、Lot／產品／工序 fixture、QC Item Map、SPC 假結果、允收／拒收及狀態稽核欄位。
- [x] 新增 [SC104 規格](docs/modules/SPC/終檢檢驗單.md)、Module index 與家用端 handoff；未連 PostgreSQL，未執行 build／test／browser。
- [x] QC Item Map 沿用 QC216 source DDL／PG CREATE reference；`TBLSPCFQCFORM` 缺同版 Oracle DDL／metadata 與 PG CREATE-only。桌機受保護 attachment/profile 不存在，本次未連 Oracle、未猜主表 schema。
- [ ] 公司端請從 MES 唯讀 Oracle 字典補交 `TBLSPCFQCFORM` 原生 `CREATE TABLE`、欄位 metadata（型別／長度／NULL／DEFAULT）、PK／unique、index、FK、trigger DDL，以及依相同欄位產生的 PostgreSQL CREATE-only SQL。QC Item Map 請沿用 QC216 reference，不需重交；只交結構，不提供終檢單、Lot、產品、客戶或員工等業務資料列。
- [ ] 家用端 Pull 後核對 FQC 主單／Map live schema、migrations、DataStamp compare-and-set 及 `FQCFORMNO` 序號規則；取得可靠主表 DDL 後再補必要 schema。正式 API 驗證產品／工序／版本／Lot／QC Item eligibility，處理主單／Map／量測結果交易與狀態。
- [ ] 家用端整合 Workflow／TIPTOP／WFGP／T100 `funQC_Update` callback，驗證 ERP source／seq／產品與允收或拒收全數 Qty，設計 idempotency、逾時對帳及補償；公司端 DEV 不呼叫外部服務。
- [x] SC104 公司端 DEV／規格完成；清冊下一項 SC105「PQC 檢驗單」。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC103 進料檢驗單（2026-11-23）

- [x] 核對主 Form／inline Designer、`frmIncomingQCFormDef`／inline Designer、QC Item Map Form、`wsSPC`／`wsMTL`／`wsSYS`／`wsOP`、`clsSPC` 及 `clsBasis_UPD`。
- [x] 完成 `/YMES/SPC/IncomingQCForm` DEV 頁：7 狀態頁籤、搜尋與日期、單據 Add/Edit/Copy/Delete/Confirm、物料／供應商 fixture、QC Item map 維護、逐項 SPC 假收集、Receive/Reject/Concession 數量檢核與 Revise。
- [x] 新增 [SC103 規格](docs/modules/SPC/進料檢驗單.md)、Module index 與家用端 handoff；未連 PostgreSQL、未執行 build／test／browser。
- [x] `TBLSPCINCOMINGQCFORMQCITEMMAP` 沿用 QC216 Oracle source DDL／PG CREATE reference；`TBLSPCINCOMINGQCFORM` 缺同版 Oracle DDL／metadata 與 PG CREATE-only。桌機受保護 attachment/profile 不存在，本次未連 Oracle、未猜主表 schema。
- [ ] 公司端請從 MES 唯讀 Oracle 字典補交 `TBLSPCINCOMINGQCFORM` 原生 `CREATE TABLE`、欄位 metadata（型別／長度／NULL／DEFAULT）、PK／unique、index、FK、trigger DDL，以及依相同欄位產生的 PostgreSQL CREATE-only SQL。Map 表請沿用 QC216 已有 reference，不必重交；只交結構，不提供檢驗單、物料、供應商或員工等業務資料列。
- [ ] 家用端 Pull 後核對主單／Map live schema、migrations、DataStamp compare-and-set 及序號規則；取得可靠主表 DDL 後再補必要 schema。正式 API 需參數化、限量查詢，重驗使用者、物料／供應商、ERP-owned、表單狀態、QCItem eligibility 與 Qty，定義主單／Map／量測結果的交易邊界。
- [ ] ERP／sQMS callback、ERP QC Form／WIP／ERF、超時重試／冪等鍵與部分成功補償由家用端整合驗收；公司端 DEV 不呼叫外部服務。
- [x] SC103 公司端 DEV／規格完成；清冊下一項 SC104「終檢檢驗單」。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC102 SPC 量測數據收集_計量連續（2026-11-23）

- [x] 核對標準 `frmSPCOnlineControl_test`／內嵌 Designer、動態連續計量 `frmVar_MeasureContinuous`／Designer、`wsSPC.UpdVar_TestValue/UpdVar_LotData`、`LoadVarQCItemChartData`／`ExecuteQCChartRuleCheck` 與 `clsSPC`。
- [x] 完成 `/YMES/SPC/OnlineControlContinue` DEV 頁：OP／QCItem／Lot／要因／抽樣參數、逐點量測、假設備填值、貼上值匯入、規格提示、Save、Edit／ConfirmEdit／Reverse 與記憶體歷程；正式環境維持未開放提示。
- [x] 新增 [SC102 規格](docs/modules/SPC/SPC量測數據收集_計量連續.md)、Module index 與家用端 handoff；SC102 計量表重用 SC101 Core 執行路徑。
- [x] SC101／SC102 共用計量 Online/Log/Statistic/Factor/Limit 執行表缺同版 Oracle source DDL／metadata 與 PG CREATE-only；受保護 attachment 檔不存在，本次只檢查存在性，未讀取設定、未連 Oracle、未猜 CREATE SQL。
- [ ] 家用端 Pull 後逐表核對 SC102 新增與 `UpdVar_LotData` 修改所用 live schema／migration，取得可靠 DDL 後再補必要 schema；正式 API 重驗登入／SPC 權限、OP/QCItem/Lot/LotStamp、Factor、計畫／參數、限值／規則，交易保存量測及修改 audit，釐清 WIP／QC Form／Lot／ERF／ERP 外部階段與補償。
- [ ] RS232／儀器 driver、量測公式、管制圖／rule、客製 DLL、Component/Wafer 及實際檔案格式需家用端依正式服務契約整合與驗收；公司端只交付 DEV handoff。
- [x] SC102 公司端 DEV／規格完成；清冊下一項 SC103「進料檢驗單」。公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：SC101 SPC 量測數據收集（2026-11-23）

- [x] 核對 Customer `SC_OnlineControl_THEIL_BU1` 主 Form／Designer、計量／計數／Wafer Group 收集 DLL、`wsSPC`／`wsOP`／`wsQC`／`wsWIP`／`wsPRD`／`wsSYS` 與 `clsSPC`。
- [x] 完成 `/YMES/SPC/OnlineControl` DEV 頁：OP／QCItem 查找、4 種 QC 類型、Lot／母體／複檢批、Factor、抽樣計畫與參數、計數缺點／計量讀值、假匯入與記憶體歷程；正式環境維持未開放提示。
- [x] 新增 [SC101 規格](docs/modules/SPC/SPC量測數據收集.md)、Module index 與家用端 handoff。完成前靜態檢閱；未連 PostgreSQL、未執行 build／test／browser。
- [x] 計量 Online/Log/Statistic/Factor 及計數 Basis/Detail 執行表缺同版 Oracle source DDL／metadata 與 PostgreSQL CREATE-only；桌機受保護 Oracle profile 不存在。本次未查 Oracle、不猜 CREATE SQL。
- [ ] 公司端唯讀補 `TBLSPCUSERFACTORVALUE` 的原生 Oracle `CREATE TABLE`、欄位／BYTE-CHAR／default／PK／unique／index／FK／trigger metadata 與可核實的 PostgreSQL CREATE-only；僅交結構，不交量測、Lot、員工等業務資料。其餘原列八表的 Oracle DDL 已提供，不必重交；其中五表家用尚缺，由家用端依既有來源核對及建立，三表已存在，詳頂端 2026-12-02 清單。
- [ ] 家用端逐一核對 SC101 量測寫入分支所用表及 YMES live schema/migrations；可靠 DDL 到手前不建 SC101 執行表。登入授權後由 server 重驗 OP/QCItem/Factor/LotStamp、抽樣／管制規則與 Component，交易配置 SPC Serial 並保存計數／計量主從紀錄、統計／Factor snapshot；釐清 WIP／ERF／ERP 各階段及群組部分成功契約。
- [x] SC101 公司端 DEV／規格完成，依選單清冊接續尚未交付功能；公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端最新交付：ES301 配件上機（2026-11-23）

- [x] 核對 `frmApplyEQPAccessory`／內嵌 Designer、`wsEMS.LoadAvailAccStatebyEquipmentType/LoadEQPACCState/UpdEQPACC/ReturnEQPACC`、`wsEQP` 設備 lookup 與 `clsEMSEquipment`／`clsAccState`。
- [x] 完成 `/YMES/EMS/ApplyEquipmentAccessory` DEV 頁：設備／類別 lookup、掃描配件 Find、預設 Available Only、多選批次 Confirm、既有設備關聯的逐件先下機／略過、互斥阻擋、壽命提醒及本頁操作記錄；新增 [ES301 規格](docs/modules/EMS/配件上機作業.md)、索引與家用端 handoff。
- [x] 掛載與配件狀態／歷程表重用 repo Oracle DDL／PostgreSQL CREATE-only；`TBLEMSACCVIOLATESTATUSCHANGE`、`TBLWIPCONT_ACCESSORY` 缺同版 DDL／metadata 與 CREATE-only，桌機受保護 Oracle profile 不存在，本次未查 Oracle、未猜欄位或建 SQL。未連 PostgreSQL、未執行 build／test／browser。
- [ ] 家用端 Pull 後核對既有 references 與 live schema；補查缺少的 Oracle source DDL／metadata，可靠來源到手後再建立必要 CREATE-only。正式 API 需重驗使用者／設備／配件相容性、IssueState、APPLY 控制值、互斥及 expected state，參數化交易寫掛載／狀態／歷程，並明確定義先下機再上機的部分成功／補償。
- [x] ES301 公司端 DEV／來源規格完成；依清冊接續下一個尚缺功能。

## 公司端最新交付：ES108 設備能力設定（2026-11-23）

- [x] 核對 `frmEQPCapMapping`／Def 與內嵌 Designer、`wsEMS.LoadEMSEQPCapMapping/LoadEMSEQPCapMapping_EQP/UpdEMSEQPCapMapping/SetEMSEQPCapMapping_OpenStatus/DelEMSEQPCapMapping`、`clsEMSEquipment`；記錄查詢雙 Grid、整組替換、逐條件開／關及逐台整組刪除。
- [x] 完成 `/YMES/EMS/EquipmentCapabilityMapping` DEV 假資料頁：Equipment Type／No／CapItem 查詢、Add／Edit／Copy、複合條件檢查、開／關、多設備刪除；新增 [ES108 規格](docs/modules/EMS/設備能力設定.md)、索引及家用端 handoff。
- [x] `TBLEMSEQPCAPMAPPING` 的 Oracle source DDL／metadata 與 PostgreSQL CREATE-only 不在 repo；桌機受保護 Oracle profile 檔不存在，本次未查 Oracle，未猜欄位／鍵／DDL。沿用 ES107 已知能力項目主檔參照；未連 PostgreSQL，未執行 build／test／browser。
- [ ] 家用端 Pull 後比對 mapping table live schema／migration。若缺表或無法核實欄位／鍵，先取得允許的 Oracle metadata，再補 CREATE-only；正式 API 以交易原子整組替換、expected-set／status 保護、參數化查詢，並定義多設備刪除與多列狀態更新的批次結果語意。
- [x] ES108 公司端 DEV／來源規格完成；依清冊接續下一個尚缺功能。

## 公司端最新交付：ES107 設備能力項目設定（2026-11-23）

- [x] 核對 `frmEQPCapBasis`／`frmEQPCapBasisDef` 與內嵌 Designer、`wsEMS.Load/Add/Edit/Del/ApproveEMSEQPCapBasis`、`clsEMSEquipment`、`clsBasis_UPD`；記錄四狀態、CapItem 搜尋、CRUD／Copy、逐筆刪除及 `EMS_EQP_CAPBASIS` 核准分支。
- [x] 完成 `/YMES/EMS/EquipmentCapabilityBasis` DEV 假資料頁：四種狀態、搜尋、六欄 Grid、Add/Edit/Copy/Apply/Confirm、多選刪除與直接核准／送簽假操作；新增 [ES107 規格](docs/modules/EMS/設備能力項目設定.md)、索引及家用端 handoff。
- [x] 重用 PD102 已保存的 `TBLEMSEQPCAPBASIS` Oracle dictionary DDL 與 PostgreSQL CREATE-only reference；前次 GET_DDL 回 ORA-03135，未猜 schema，未重新連 Oracle或查業務資料。本次未連 PostgreSQL、未跑 build/test/browser。
- [ ] 家用端比對 live schema／migration，實作授權、參數化及限量分頁 CRUD、DataStamp 衝突處理、引用檢查與依 server `EMS_EQP_CAPBASIS` 設定執行核准流程。
- [x] ES107 公司端 DEV／來源規格完成；清冊下一項 ES108「設備能力設定」。

### ES107 簽核流程交接補件（供家用端接 API）

- [ ] 請提供 `ApproveEMSEQPCapBasis` 對應 `EMS_EQP_CAPBASIS` 的完整來源判斷：實際讀取的設定／Job／Detail／issue process／通知資料表或 view 名稱、join/key 條件、無 Job、無 Detail、有簽核群組三種分支，以及每個分支更新 `IssueState`／`DataStamp` 的順序。
- [ ] 若 YMES PostgreSQL 尚無上述簽核資料表，請交付每張必要表的 Oracle 原生 `CREATE TABLE`／constraint／index DDL 與對應 PostgreSQL CREATE-only DDL；並列出本功能要讀寫的欄位。請勿提供正式簽核紀錄、員工資料、通知收件人或其他業務資料列。
- [ ] 說明第一簽核群組通知如何由 server 呼叫、其失敗時來源系統如何處理；附呼叫介面／程式路徑即可，不需真實通知內容或收件名單。
- [ ] 如果來源系統的共用簽核 API 已集中處理以上邏輯，請交付可用的 API／service 名稱、必要參數及成功／失敗結果語意，不要只交 UI mock。
- [ ] 家用端目前 `POST /api/ems/equipment-capability-bases/approve` 在資料不完整時固定回 409，不會改主檔；收到並核對以上交接後再實作與驗收。

## 公司端最新交付：ES407 設備配件現況查詢（2026-11-23）

- [x] 核對標準 `frmEquipmentAccState`／內嵌 Designer、`wsEMS.LoadEquipmentAccState`、`clsAccState.LoadEquipmentAccState` 及配件監控帶入 AccessoryNo 的開窗流程。
- [x] 完成 `/YMES/EMS/EquipmentAccStateQuery` DEV 查詢頁：設備／配件類別與編號、使用者、Start Time 起訖、假 lookup picker、AND 條件查詢及現況 Grid；新增 [ES407 規格](docs/modules/EMS/設備配件現況查詢.md)、索引與家用端 handoff。
- [x] DEV 只用虛構掛載資料；未呼叫 API／Service、未連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。Legacy AccessoryType 會覆蓋先前 XML 條件，DEV 改用預期 AND 語意。
- [x] 重用 `TBLEMSEQPACCSTATE` 既有 Oracle DDL／metadata 與 PostgreSQL CREATE-only references，無新增 DDL；Grid 保留來源可見 `AccApplySerialNo` 並隱藏 `AccessoryVersion`。
- [ ] 家用端比對 live schema，實作 FunctionNo `EQP ACC STATE QUERY` 權限保護、參數化唯讀查詢、穩定分頁及最大筆數／期間守門；User lookup 不回 Password／ResetPassword。
- [x] ES407 公司端完成；依清冊接續下一功能。

## 公司端最新交付：ES408 設備配件歷史資料查詢（2026-11-23）

- [x] 核對標準 `frmEquipmentAccStateLog`／內嵌 Designer、`wsEMS.LoadEquipmentAccStateLog`、`clsAccState.LoadEquipmentAccStateLog` 與配件監控帶入 AccessoryNo 的開窗流程。
- [x] 完成 `/YMES/EMS/EquipmentAccStateLogQuery` DEV 查詢頁：設備類別／編號、配件類別／編號、使用者與 Start／End 四個獨立時間界限、假 lookup picker、精確篩選和 7 欄歷程 Grid；新增 [ES408 規格](docs/modules/EMS/設備配件歷史資料查詢.md)、索引與家用端 handoff。
- [x] DEV 只用虛構歷程，未呼叫 API／Service、未連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。DEV 以 AND 組合篩選；Legacy Form 在 Accessory Type 條件會覆蓋之前的設備／使用者條件，此差異已記錄。
- [x] `TBLEMSEQPACCSTATELOG` 及 lookup tables 沿用既有 Oracle DDL／metadata 與 CREATE-only references，無新增 DDL；空結果以正常空狀態處理，沒有實際 Oracle 連線。
- [ ] 家用端核對 live schema 後，實作 FunctionNo `EQP ACC STATE LOG QUERY` 權限保護、參數化唯讀 API、時間範圍／列數限制、穩定分頁；User lookup 僅提供安全欄位，空結果回傳空陣列。
- [x] ES408 公司端完成；依選單清冊接續下一項。

## 公司端最新交付：ES101 設備控管設定（2026-11-23）

- [x] 核對標準 `frmEquipmentControl`／內嵌 Designer、`wsEMS.LoadEquipmentStateDefine/UpdEquipmentState` 與 `clsEQPBasis`／`clsEQPStateControl`／`clsEMSEquipment` Core。
- [x] 完成 `/YMES/EMS/EquipmentControl` DEV 頁：設備類別篩選、未管制／已管制設備多選、左右搬移、父設備自動帶 Chamber、Apply 假套用、Confirm 假套用並關閉、Close 丟棄未套用差異；新增 [ES101 規格](docs/modules/EMS/設備控管設定.md)、索引與家用端 handoff。
- [x] DEV 設備、類別、狀態及 Chamber 皆為虛構，只有頁面記憶體變更；未呼叫 Service／API、未連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 沿用既有 refs，無新增 DDL；`TBLEQPEQUIPMENTBASIS`、`TBLEQPSTATECONTROL`、`TBLEMSEQUIPMENTSTATE`、`TBLEMSEQUIPMENTSTATELOG` 有 Oracle DDL／CREATE-only。`TBLEQPEQUIPMENTTYPE` 目前只有 PostgreSQL CREATE-only，缺 Oracle source DDL／metadata，詳下方待公司端補件項目。
- [ ] 家用端核對既有表 live schema，實作登入與 `EMS CONTROL` 權限保護的原子批次 API；伺服器端重驗核准父設備並展開 Chamber、查 Idle state、expected-state 衝突檢查，整批更新 current/log 並回滾失敗。
- [ ] 公司端補交 `TBLEQPEQUIPMENTTYPE` 的 Oracle source DDL、欄位／NULL／DEFAULT／PK／index／trigger 唯讀 metadata 及對應 PostgreSQL CREATE-only；目前 repository 只有 `database/reference/mestest_equipment_type_create.sql` CREATE-only，缺 Oracle source DDL，家用端 live audit 也確認該表不存在。只查 MESTEST metadata，不查業務資料、不連家用 PostgreSQL。
- [x] ES101 公司端完成；依選單清冊接續下一個尚缺的 WinForms 功能。

## 公司端最新交付：ES303 配件壽命維護（2026-11-23）

- [x] 核對本機 STD `frmAccessoryRepair`／Designer、`wsEMS.LoadAccessoryStateJoinLife/UpdEMSAccesssoryRepair`、`wsEQP.LoadAccessoryBasis/LoadACCStateControlJoinStateBasis`、`wsSYS.GetAccessoryRepairNo` 與 `clsAccState`／`clsSYSEng`。
- [x] 完成 `/YMES/EMS/AccessoryRepair` DEV 頁：配件多選／掃描、多版本現況、累積量及週期起算時間編輯、單號假預留、調帳確認、Return Zero、維修次數／備用量／總使用量及報廢規則假套用；新增 [ES303 規格](docs/modules/EMS/配件壽命維護.md)、索引與家用端 handoff。
- [x] 所有配件、版本、數量、狀態與單號均為虛構值，僅修改頁面記憶體；未呼叫 Service／API、未連 Oracle／YMES PostgreSQL、未寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 沿用現有配件主檔／狀態／生命設定／狀態互斥 DDL references；`TBLEMSACCESSORYREPAIR` 缺 Oracle source DDL／metadata 及 PG CREATE-only。桌機受保護 Oracle profile 不可用，未連線或猜 schema；序號規則須家用端確認。
- [ ] 家用端比對 repair table live schema／migration 與 Serial Rule；取得核准 metadata 後補 CREATE-only。正式 API 須以單一交易寫維修明細、更新數量並視情況更新報廢狀態／歷程，使用 expected 原值做衝突檢查。
- [x] ES303 已完成；後續尚缺功能依選單清冊與本機來源持續接續。
- [ ] 公司端以受保護 MESTEST Oracle profile 唯讀取得 `TBLEMSACCESSORYREPAIR` 的 DBMS_METADATA table/index DDL、欄位／NULL／DEFAULT／PK／index／trigger metadata，並提供對應 PostgreSQL CREATE-only；另核實 `GetAccessoryRepairNo` 使用的 Serial Rule／設定證據。不可查業務資料、不可連家用 PostgreSQL，也不自行猜欄位或取號規則。

## 公司端最新交付：ES105 配件狀態互斥設定（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 相同的 `frmEQPACCStateControl` Form／Designer、`wsEQP.LoadAccessoryCategory/LoadEQPACCStateBasis`、`wsEMS.LoadViolateStateAndShowNowName/UpdACCViolatStateChangeData` 及 `clsAccBasis`／`clsEMSEquipment` Core。
- [x] 完成 `/YMES/EMS/AccessoryStateViolativeSetting` DEV 頁：配件類別選擇、配件狀態色矩陣、雙擊切換禁止 pair、Confirm 假套用及 Close；新增 [ES105 規格](docs/modules/EMS/配件狀態互斥設定.md)、索引與家用端 handoff。
- [x] DEV 狀態／類別／互斥組合全為虛構；Confirm 僅更新本頁記憶體，不連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 重用作用中矩陣的 `TBLEQPACCSTATEBASIS` 已有 Oracle source DDL 與 CREATE-only，無新增 DDL。repo 雖有 `TBLEQPACCSTATECONTROL` DDL，但 Form 目前流程不使用該舊 helper。`TBLEMSACCVIOLATESTATUSCHANGE`／`TBLEMSACCVIOLATESTATUSLOG` 缺 Oracle source DDL／metadata 及 CREATE-only；桌機受保護 Oracle profile 不可用，未連線或猜 schema。
- [ ] 家用端比對兩張互斥設定／歷程表 live schema／migration，取得核准 DDL 後補 CREATE-only；登入授權、參數化，於單一交易原子替換完整矩陣與歷程，並由 server 查狀態名稱。Legacy 逐狀態 Delete+Add 沒有涵蓋全矩陣的交易，失敗可能部分更新。
- [x] ES105 完成；後續 ES303 已於同日完成並交接。

## 公司端最新交付：ACC MONITOR_BU1 配件狀態監控_管理（2026-11-23）

- [x] 核對 DEV_SILVA Customer `frmAccessoryStateMonitor`、共用 `wsEQP`／`wsEMS.ChangeAccessoryState` Service 與 `clsAccState.ChangeACCState` Core；Customer／STD Service source hash 一致。標準 Form 是已完成的 ES304；此客戶版 Form 僅在 DEV_SILVA Customer 找到。
- [x] 完成 `/YMES/EMS/AccessoryStateMonitorBu1` DEV 頁：類別／類型假選擇器、STATES／LOG、列勾選、0–5 多選狀態模擬、逐筆成功／略過／失敗摘要及 Refresh LOG；新增 [規格](docs/modules/EMS/配件狀態監控管理.md)、索引與家用端 handoff。
- [x] 所有 DEV 配件、狀態、顏色、歷程皆為虛構並限本頁記憶體；未呼叫 API／Service、未連 Oracle／YMES PostgreSQL、未寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 重用配件現況／歷程／基礎／狀態既有 Oracle DDL 與 CREATE-only，無新增 DDL。客戶版直接呼叫的 `GETACC_STATE`、`GET_ACCLOG`、`GETACCSTATE_FIELD` 及 `AccessoryApi.ChangeAccessoryState` REST server source 未在本機來源樹找到；未猜 SQL、response 欄位或授權行為。
- [ ] 家用端依規格核對相關表 live schema／migration，取得缺少 REST server 契約；新 API 需登入授權、伺服器端推導 user／SAP 範圍、限制目前版本、參數化及分頁，狀態更新重驗 expected state 並原子記錄 log／current／新序號。多選結果要明確支援部分成功。
- [x] `ACC MONITOR_BU1`、ES105 已完成；ES303「配件壽命維護」已完成；後續依清冊接續。

## 公司端最新交付：ES405 配件狀態查詢（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 相同的 `frmAccessoryState`，THEIL `wsEMS.LoadAccessoryState`／`LoadAccessoryReasons`、`wsEQP` 選擇器及 `clsEMSEquipment`／`clsAccState` Core。
- [x] 完成 `/YMES/EMS/AccessoryStateQuery` DEV 頁：配件類型／編號條件、假選擇器、Query、12 欄配件現況、壽命剩餘量及 ACCSERIALNO 理由子列；新增 [ES405 規格](docs/modules/EMS/配件狀態查詢.md)、索引與家用端 handoff。
- [x] 配件、版本、使用者、數量、狀態及原因均為虛構，只存在本頁記憶體；不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 重用 `TBLEMSACCESSORYSTATE`、`TBLEQPACCSTATEBASIS`、`TBLEQPACCESSORYLIFE` 既有 Oracle DDL／PostgreSQL CREATE-only。`TBLEMSACCESSORYREASONS` 缺 Oracle source DDL／metadata 與 CREATE-only；桌機受保護 Oracle profile 不可用，本次記錄缺項且未猜 schema。
- [ ] 家用端比對三張已知表 live schema／migration；取得核准 Oracle 唯讀 metadata 後補 `TBLEMSACCESSORYREASONS` CREATE-only。正式 API 需授權、參數化及穩定分頁；逐列載入理由，並決定各 AccessoryVersion 的顯示語意／欄位及 StateName 是否為現況名稱。
- [x] ES405、`ACC MONITOR_BU1`、ES105 均已完成；ES303「配件壽命維護」已完成；後續依清冊接續。

## 公司端最新交付：ES406 配件歷史資料查詢（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 三份一致的 `frmAccessoryStateLog`，THEIL `wsEMS.LoadAccessoryStateLog`／`LoadAccessoryReasons`、`wsEQP`／`wsUSR` 查詢選擇器及 `clsAccState` Core。
- [x] 完成 `/YMES/EMS/AccessoryStateLogQuery` DEV 頁：配件類型／編號／使用者／起始時間篩選、假選擇器、Query、配件歷程主 Grid、選取列載入原因明細；新增 [ES406 規格](docs/modules/EMS/配件歷史資料查詢.md)、索引及家用端 handoff。
- [x] 歷程、使用者、配件與原因均為虛構，只存在本頁記憶體；不呼叫正式 API／Service、不連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 重用 `TBLEMSACCESSORYSTATELOG`、`TBLEQPACCSTATEBASIS` 既有 Oracle DDL／PostgreSQL CREATE-only。`TBLEMSACCESSORYREASONS` 缺 Oracle source DDL／metadata 與 CREATE-only；桌機受保護 Oracle profile 不可用，本次記錄缺項且未猜 schema。
- [ ] 家用端先比對兩張已知表 live schema／migration，唯讀取得 `TBLEMSACCESSORYREASONS` DDL／PK／index 後補 CREATE-only；正式查詢需登入授權、參數化、穩定分頁、避免無範圍全表掃描，User lookup 僅回傳安全的 UserNo／名稱。
- [x] ES405、`ACC MONITOR_BU1` 與 ES105 均已完成；ES303「配件壽命維護」已完成；後續依清冊接續。

## 公司端最新交付：ES103 配件狀態控制設定（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 一致的 `frmEQPACCStateControlSet` Form／內嵌 Designer，THEIL `wsEQP.LoadEQPACCStateBasis`／`LoadACCStateControl`／`UpdACCStateControl`，以及 `clsAccBasis`、`clsEQPStateControl`、`clsAccState` Core。
- [x] 完成 `/YMES/EMS/AccessoryStateControlSet` DEV 畫面：7 個配件控制狀態、模擬 `IC_FT_PKG` 時出現 `I_SetupClose`、狀態選擇視窗、Apply 假套用、Confirm 假儲存並關閉、Close 丟棄未套用變更；新增 [ES103 規格](docs/modules/EMS/配件狀態控制設定.md)、索引及家用端 handoff。
- [x] 所有 DEV 狀態資料均為虛構且只存在頁面記憶體；不呼叫正式 API／Service、不連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 沿用 `TBLEQPACCSTATECONTROL`／`TBLEQPACCSTATEBASIS` 既有 Oracle DDL 與 PostgreSQL CREATE-only references，無新增 DDL。受保護 Oracle profile 不可用，但本項直接表 DDL 已在 repo，無需補猜或另查。
- [ ] 家用端比對 live schema／migration；批次設定交易需同步處理舊設定狀態的配件歷程、現況及新序號。Form 每次送全組，Legacy Core 對未變更控制值也會重寫舊狀態配件、寫 log 並換發序號；逐列再 Delete+Insert 控制設定，沒有涵蓋整批的交易，失敗可能部分生效。正式端只處理實際變更 ControlNo，參數化並回滾完整交易、核實 `IC_FT_PKG` 資格及回傳影響筆數。
- [x] 清冊下一未完成項目為 ES405「配件狀態查詢」。

## 公司端最新交付：ES305 配件狀態監控_設備（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 三份相同的 `frmAccessoryStateMonitorByEQP`／內嵌 Designer，及 `wsEQP` 設備 lookup、`wsEMS.LoadAccessoryStatebyEquipment`／`ChangeAccessoryState`、`clsAccState.LoadAccessoryNoByEquipment`／`ChangeACCState` 與 `clsEMSEquipment` 配件狀態 Core。
- [x] 完成 `/YMES/EMS/AccessoryStateMonitorByEquipment` DEV 頁：設備類別／編號篩選、每頁 20 筆掛載配件、狀態色卡片、分類互斥停用、記憶體狀態變更、右鍵／雙擊假視窗；新增 [ES305 規格](docs/modules/EMS/配件狀態監控設備.md)、索引及家用端 handoff。
- [x] 假設備／掛載／配件／狀態資料皆為虛構，變更只留本頁記憶體；不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 沿用配件掛載／現況／狀態／控制與設備基礎 references。`TBLEQPEQUIPMENTTYPE` 缺同版 Oracle source DDL，`TBLEMSACCVIOLATESTATUSCHANGE` 缺 Oracle source／CREATE-only；桌機受保護 Oracle profile 不可用，已記錄未猜 schema。
- [ ] 家用端比對缺 DDL 表與 live schema／migration；監控 GET 要要求設備類別或編號、授權並分頁。Core 查詢按 AccessoryNo join 多版本表，正式 API 必須使用目前掛載的 AccessoryNo+Version；狀態更新另需在交易內重驗分類權限、互斥與 expected state。
- [x] ES103 已完成；清冊下一未完成項目為 ES405「配件狀態查詢」。

## 公司端最新交付：ES304 配件狀態監控（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 相同的 `frmAccessoryStateMonitor`／內嵌 Designer，並追 `wsEQP`／`wsEMS` lookup、`LoadAccessoryStatebyCategory`／`ChangeAccessoryState` 與 `clsEMSEquipment`／`clsAccState` Core。
- [x] 完成 `/YMES/EMS/AccessoryStateMonitor` DEV 頁：分類／類型篩選、每頁 20 筆、狀態色配件卡、互斥停用、記憶體狀態變更、右鍵及雙擊假視窗；新增 [ES304 規格](docs/modules/EMS/配件狀態監控.md)、索引及家用端 handoff。
- [x] 配件、狀態、色碼及互斥 pair 均為虛構資料，沒有呼叫 API／Service、連 Oracle／YMES PostgreSQL 或寫入正式資料；未執行 build、test、browser 或 WinForms runtime。
- [x] 重用現有配件類型／基礎／狀態／現況／歷程 source DDL 及 CREATE-only references；`TBLEMSACCVIOLATESTATUSCHANGE`、`TBLEMSACCESSORYREASONS` 缺同版 Oracle source DDL／CREATE-only，桌機受保護 Oracle profile 不可用，已記錄且未猜 schema。
- [ ] 家用端先比對缺 DDL 表與 live schema／migration，再接授權、參數化、分頁監控 API；一般狀態轉換須原子寫狀態歷程／現況並重驗互斥、類別狀態權限、版本與序號。Apply／Return 應走 ES301／ES302 專用流程。
- [x] ES304／ES305 均完成；其後 ES103 已完成，清冊下一未完成項目為 ES405「配件狀態查詢」。

## 公司端最新交付：ES104 設備狀態互斥設定（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 三份相同的 `frmViolateStateChangeSetMatrix`／內嵌 Designer、`wsEQP.LoadEQPStateBasis`、`wsEMS.LoadViolateStateChange`／`UpdViolatStateChangeData` 與 `clsEQPBasis`／`clsEMSEquipment` Core。
- [x] 完成 `/YMES/EMS/ViolateStateChangeSetMatrix` DEV 頁：狀態色矩陣、雙擊切換 forbidden pair、dirty 格數、Confirm 假儲存及 Close；新增 [ES104 規格](docs/modules/EMS/設備狀態互斥設定.md)、索引及家用端 handoff。
- [x] DEV 只操作虛構狀態與記憶體 pair；不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫正式資料。Form 有 `Activation.Disabled`／`AllowUpdate=False` 與雙擊 handler 衝突，DEV 依 handler 預期互動；未執行 build、test、browser 或 WinForms runtime。
- [x] `TBLEMSVIOLATESTATUSCHANGE`、`TBLEMSVIOLATESTATUSLOG` 在 repo 缺 Oracle source DDL／PostgreSQL CREATE-only；桌機受保護 profile 不可用，已記錄缺項，沒有猜建表。
- [ ] 家用端取得並唯讀核對上述兩張直接寫入表的 DDL、主鍵／索引和 log 欄位；再做登入授權、參數化互斥矩陣 API，以交易原子替換各來源狀態的完整 forbidden pair 並寫 history。
- [x] ES304、ES305、ES103 均已完成；目前接續 ES406「配件歷史資料查詢」。

## 公司端最新交付：ES202 設備狀態監控_設備類別（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 三份相同選擇器 Form／內嵌 Designer，並追共用 `frmEquipmentStateMonitor_THEIL_BU1`、`wsEQP.LoadEquipmentType/LoadEquipmentBasis/LoadEQPStateBasis`、`wsEMS.LoadEquipmentState/EditEquipmentState` 與 `clsEQPBasis`／`clsEMSEquipment` Core。
- [x] 完成 `/YMES/EMS/EquipmentStateByType` DEV 頁：核准類別選擇、Confirm 開啟共用監控預覽、每頁 10 台、狀態色／翻頁／Refresh、DEV Chamber、狀態按鈕和右鍵假視窗。新增 [ES202 規格](docs/modules/EMS/設備狀態監控設備類別.md)、索引及家用端 handoff；設備圖片、版本／權限／PM 工單／互斥／批號／腔體交易規則列為簡化。
- [x] 狀態變更僅在本頁虛構資料記憶體生效；不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫正式資料。未執行 build、test 或 browser。
- [x] 沿用設備類別、設備基礎、狀態與互斥 references，沒有新增 CREATE SQL。`TBLEQPEQUIPMENTTYPE` repo 只有 PostgreSQL CREATE-only，缺原始 Oracle source DDL；桌機受保護 profile 不可用，已記錄未查 metadata。
- [ ] 家用端比對 `TBLEQPEQUIPMENTTYPE`、`TBLEQPEQUIPMENTBASIS`、`TBLEMSEQUIPMENTSTATE`、`TBLEQPSTATEBASIS` live schema／migrations，設計授權類別及監控查詢；狀態寫入沿用 ES204 的版本／互斥／PM／Lot／Chamber 規則與交易。
- [x] 清冊下一未完成項目 ES104「設備狀態互斥設定」已完成；目前接續 ES304。

## 公司端最新交付：ES203 設備狀態監控_區域（2026-11-23）

- [x] 核對 CSiMES／THEIL／DEV_SILVA 三份相同的主 Form 與 Designer；追 `wsSMD.LoadBaseArea`／`LoadAreaRelationDefine`、`wsEMS.LoadEquipmentStateBySMD` 及 `clsSMDBasis`／`clsEMSEquipment` Core。
- [x] 完成 `/YMES/EMS/EquipmentStateByArea` DEV 頁：Area Color／Equipment State Color、Base Area 選擇、五種節點、縮放、Grid、Refresh、節點選取／右鍵／雙擊預覽。新增 [ES203 規格](docs/modules/EMS/設備狀態監控區域.md)、索引及家用端 handoff；AddFlow 碰撞群選、Grid 詳細設定、底圖 BLOB 與外部視窗明列為簡化。
- [x] DEV 僅使用固定虛構節點、設備狀態與 IMESTECH 右鍵假企業別，不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫正式資料；未執行 build、test 或 browser。
- [x] 沿用 SMD Area、設備狀態與 equipment-group references，無新增 DDL。`TBLEQPGROUPDETAIL` repo 只有 CREATE-only，缺同版 Oracle source DDL；本機受保護 profile 不可用，已記錄缺項。
- [ ] 家用端先唯讀比對 `TBLSMDAREABASIS`、`TBLSMDAREARELATION`、`TBLEMSEQUIPMENTSTATE`、`TBLEQPSTATEBASIS`、`TBLEQPGROUPDETAIL` live schema／migrations，再實作登入授權、參數化 BaseArea／設備範圍、群組展開、現況狀態色與刷新 API；直接 area layout 可共用 SMD SD108 handoff。
- [x] 清冊下一列 ES202「設備狀態監控_設備類別」與 ES104「設備狀態互斥設定」均已完成；未完成清冊下一項為 ES304。

## 公司端最新交付：ES403 設備歷史資料查詢_狀態（2026-11-23）

- [x] 核對 THEIL `frmEquipmentStateLogByState`／資料表與趨勢圖子 Form、`wsEMS.LoadEquipmentStateLogByState`、`clsEMSEquipment.LoadEquipmentStateLogByState`；確認 EquipmentState 必選、可選設備／人員條件、Designer 可見的 StartTime 範圍，以及依 StartTime 日彙總。EndTime 控制項隱藏，雖有 Service/Core 分支但不可從表單操作。
- [x] 完成 `/YMES/EMS/EquipmentStateLogByState` DEV 頁：假 lookup、狀態必選、可見 StartTime 含端點日期條件、每日結果表與數值標籤趨勢長條圖。新增 [ES403 規格](docs/modules/EMS/設備歷史資料查詢狀態.md)、索引及家用端 API/schema handoff；圖表單頁切換，舊隱藏圖表按鈕未呈現。
- [x] 直接表 `TBLEMSEQUIPMENTSTATELOG` 與 state basis 沿用 WP305／equipment-state references，沒有新增 DDL／CREATE-only；本次未連 Oracle、YMES PostgreSQL，未讀業務資料；未執行 build、test 或 browser。
- [ ] 家用端比對 `TBLEMSEQUIPMENTSTATELOG`／`TBLEQPSTATEBASIS` live schema／migrations，實作登入與設備範圍授權、參數化唯讀 API、日期／結果限制及一致的小時計算與捨入規則。
- [x] ES203「設備狀態監控_區域」、ES202「設備狀態監控_設備類別」及 ES104「設備狀態互斥設定」均已完成公司端交付；清冊下一未完成項目為 ES304。

## 公司端最新交付：ES404 設備歷史資料查詢（2026-11-23）

- [x] 依 THEIL `frmEquipmentStateLogQuery`／Top Ten Grid 與 Pie／Bar／Label Bar 子 Form、`wsEMS.LoadEquipmentStateLogTopTen`、`clsEMSEquipment.LoadEquipmentStateLogTopTen` 核對查詢欄位、兩種時間模式、狀態時數聚合與 Others。
- [x] 完成 `/YMES/EMS/EquipmentStateLogQuery` DEV 頁：Equipment Type／No／User／State 篩選與假 lookup、Start／End 日期模式、獨立 From／To checkbox、Top Ten 表格、Pie、Bar、Bar(Label)；新增 [ES404 規格](docs/modules/EMS/設備歷史資料查詢.md)、索引與家用端 handoff。
- [x] DEV 僅使用虛構狀態歷程、Equipment／User／State 資料及頁面內計算，不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫資料；未執行 build、test 或 browser。圖表於單頁切換，簡化 WinForms 分開開窗。
- [x] 直接表沿用 WP305 狀態歷程與 equipment-state basis references；無新增 DDL／CREATE-only。桌機受保護 Oracle profile 不可用，本次沒有連 MESTEST 或查業務資料。
- [ ] 家用端比對兩張直接表 live schema／migrations，實作登入授權、參數化、設備可見範圍、日期跨度／全歷史掃描限制及單一小時計算／捨入契約；Oracle／非 Oracle Core 時數精度不同。
- [x] ES403「設備歷史資料查詢_狀態」、ES203「設備狀態監控_區域」、ES202「設備狀態監控_設備類別」與 ES104「設備狀態互斥設定」均已完成公司端交付；目前清冊下一未完成項目為 ES304。

## 公司端最新交付：ES302 配件下機（2026-11-23）

- [x] 核對 THEIL、DEV_SILVA、CSiMES 三份 `frmReturnEQPAccessory.vb`（SHA-256 相同）、`wsEMS.LoadDistinctEQPACCStateACCType`／`LoadEQPACCState`／`ReturnEQPACC`、`clsEMSEquipment.UpdEQPACCState_Return`，以及 `clsAccState` 權限／壽命提示／流水號 helper。
- [x] 完成 `/YMES/EMS/ReturnEquipmentAccessory` DEV 假資料頁：配件類別與已掛載配件 lookup、版本／設備／Lot 摘要、互斥阻擋、壽命警示、Confirm 後模擬移除掛載與頁面內下機紀錄；新增 [ES302 規格](docs/modules/EMS/配件下機作業.md)、索引及家用端 handoff。
- [x] DEV 僅變更虛構資料的頁面記憶體，不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫入正式資料；未執行 build、test 或 browser。
- [x] 沿用配件狀態／設備掛載及 WP201 references；`TBLWIPCONT_ACCESSORY`、`TBLEMSACCVIOLATESTATUSCHANGE` 找不到同版 Oracle source DDL／PG CREATE-only，受保護 Oracle profile 不可用，沒有推測建表或連 Oracle。
- [ ] 家用端比對上述兩張缺少參考的 live schema／migration，並確認配件狀態、掛載、WIP 使用時間及狀態互斥的版本與主鍵；依規格實作授權、參數化及原子下機 API。
- [x] ES302 後接續 ES404、ES403、ES203、ES202、ES104 均已完成；目前清冊下一未完成項目 ES304。

## 公司端最新交付：ES402 設備狀態記錄查詢（2026-11-23）

- [x] 依 THEIL `frmEquipmentStateLog`（Designer 內嵌）／Gantt 子窗、`wsEMS.LoadEquipmentStateLog`、Core `clsEMSEquipment.LoadEquipmentStateLogJoinStateBasis` 核對日期與設備／狀態／使用者條件、Lot／OP 隱藏欄、狀態色及查詢排序。
- [x] 完成 `/YMES/EMS/EquipmentStateLog` DEV 假資料頁：勾選式 lookup、四個可選日期邊界、查詢結果表、設備狀態 Gantt；支援 `strEquipmentNo` query string 深連結。新增 [ES402 規格](docs/modules/EMS/設備狀態記錄查詢.md)、索引與家用端 handoff。
- [x] DEV 僅用虛構資料與頁面記憶體，不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫入；未執行 build、test 或 browser。
- [x] Oracle 結構引用沿用 WP305／設備狀態 basis references；為既有 Oracle source `TBLWIPLOTLOG` 新增 PG CREATE-only 參考，未執行 migration。受保護 Oracle profile 不可用，本次未連 Oracle、未查業務資料或 YMES PostgreSQL。
- [ ] 家用端先比對四張來源表 live schema／migrations，尤其 `TBLWIPCONT_EQUIPMENT` 無 PK；以登入者 ES402 權限做唯讀 API，參數化所有 filters、限制日期跨度與結果數、採完整 EquipmentNo＋StartTime＋EndTime 關聯並分頁。Oracle／非 Oracle legacy join 有 EndTime 條件差異；不要照搬 Core 字串 SQL。
- [x] ES402 完成後接續 ES302、ES404、ES403、ES203、ES202、ES104；目前均已完成公司端 DEV／規格，清冊下一未完成項目為 ES304。

## 清冊交接：WPI05 原始來源缺失，跳過後接續 EMS 清冊（2026-11-23）

- [x] 查驗 `D:\iMES\CSiMES`、`D:\TP-iMes\iMES_THEIL_TP`、`D:\TP-iMes\DEV_SILVA`，未找到 WPI05 `frmEQPAccessoryBasis`／其專案或直接 Service/Core；EP203 配件主檔、ES 配件上機與 CP Setup 配件查詢不是同一功能。詳見[來源狀態](docs/modules/WIP/配件領用單維護作業.md)。
- [ ] 取得缺少的 WPI05 Form／Designer、Service、Core 後，再按來源復刻；公司端 Oracle 僅在受保護 profile 可用時唯讀查 metadata，不猜欄位／DDL。
- [x] 跳過無法由現有來源核實的 WPI05；ES402、ES302、ES404、ES403、ES203、ES202、ES104 均已完成公司端 DEV／規格，現在接續清冊下一未完成項目 ES304。

## 公司端最新交付：WPP08 P_LOT COMP GEN／生產批自主產生元件（2026-11-23）

- [x] 依 THEIL `frmLotComponentGen`／`frmNewComponent` 與 Designer、CP `wsWIP.LoadComponentBasis`／`LoadComponentState`／`UpdComponent`、共用 `wsWIP`／`wsSYS`／`wsPRD` 及 Core `clsLot.UpdComponent` 核對查詢、重複阻擋、流程資格、序號、Unit transfer、Wafer ID、GoodQty 總量及三表新增契約。
- [x] 完成 fallback `/YMES/WIP/LotComponentGen` DEV 頁：MOState 3／6、LotState=0、Lot 查詢／排序、Component State、ComponentBasis 重複阻擋、HaveComponent／Enterprise gate、兩種假序號模式、Unit conversion、Wafer ID range、逐列 GoodQty 與 SumQty 守恆；新增 [WPP08 規格](docs/modules/WIP/生產批自主產生元件.md)、索引及家用端 handoff。
- [x] DEV 只操作固定虛構 fixtures 與頁面記憶體；不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫檔或預約正式序號。未執行 build、test 或 browser。
- [ ] 三張新增表已有先前 Oracle／CREATE-only references：`TBLOEMOCOMPONENT`（OE201）、`TBLWIPCOMPONENTBASIS`（WP215）、`TBLWIPCOMPONENTSTATE`（WP101）；本機受保護 Oracle profile 不可用，本次沒有查 MESTEST 新 metadata。家用端先比對 live schema／migration，不重建共用表。
- [ ] 正式 API 需重新檢查 MO／Lot／流程、既有 Component State／Basis、單位換算、逐筆 Wafer ID／GoodQty、總量守恆、序號唯一性與登入者授權；三表新增需原子交易、冪等與併發守門。Source Core SQL 為字串串接，ComponentNo auto source 呼叫 `ReserveSerialNo=false`，需設計安全正式序號預約。
- [ ] WPP02、WPP04、WPP08 均已完成公司端 DEV／規格／handoff。原始 FunctionOrder 未保存在可讀清冊；安全 Oracle profile 可用時再核實精確排序。

## 公司端最新交付：WPP04 P_PROBING LOG／晶圓針測紀錄查詢（2026-11-23）

- [x] 依 THEIL `frmProbingLog`（Designer 內嵌）、`IC_CP_PKG.wsWIP.LoadProbingLog_Ext`、`clsLot.LoadProbingLog_Ext` 核對 Customer／Lot／MO 至少一項、OP 多選、Component、EndTestTime、Final／History、動態 BIN 欄與 WIP 子視窗自動查詢。
- [x] 完成 fallback `/YMES/WIP/ProbingLog` DEV 唯讀查詢頁：篩選勾選／Customer lookup／OP 多選、CurVersion 1 Final／all History、EndTestTime、動態 BIN 與 BIN101+、Core Component filter 缺陷註記；新增 [WPP04 規格](docs/modules/WIP/晶圓針測紀錄查詢.md)、索引及家用端 handoff。
- [x] DEV 只呈現固定假資料與本機記憶體查詢紀錄，不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫資料或匯出檔。未執行 build、test 或 browser。
- [ ] `tbl_CPWIPWAFERBINSUMMARY`／`tbl_CPSYSBin`／`tbl_PWIPWaferBin_Ext` 同版 Oracle DDL／metadata 缺項；桌機受保護 Oracle profile 不存在，未查 MESTEST／未猜 CREATE-only。家用端先比對 YMES live schema／migration。
- [ ] 正式 API 需限制登入者 Customer／Lot／MO 可見範圍、參數化條件、修正 ComponentNo 重複字串 bug；保留 Final=CurVersion 1、History 不限版、OP 多選、EndTestTime 日期上限、SYS parameter 決定 BIN extension。
- [ ] WPP02、WPP04、WPP08 均已交付；原始 FunctionOrder 未保存在可讀清冊，桌機受保護 profile 不存在；後續可用安全 profile 時再核實精確順序。

## 公司端最新交付：WPP02 P_WAFERMAP EXPORT／晶圓針測資料匯出（2026-11-23）

- [x] 依 THEIL `frmWIPWaferExport`（Designer 內嵌）、`IC_CP_PKG.wsWIP`／`wsSYS`、`clsLot`／`clsSYSEng`、`clsWaferExportHanlder` 核對 Lot／MAP／Bin 查詢、Basis wildcard 選擇、FunctionFlag 0／1、Wafer 多選、Detail／Header、檔名 token、MAP／文字／Excel／ZIP 輸出與 FTP 路徑分支。
- [x] 完成 fallback `/YMES/WIP/WaferMapExport` DEV 假頁：Lot 查詢、設定匹配、Manual／Automatic、Wafer 選取、格式明細、Set Folder、重複 SlotNo+OPNo／缺 Bin Define 情境與輸出 manifest；新增 [WPP02 規格](docs/modules/WIP/晶圓針測資料匯出.md)、索引並更新家用端 handoff。
- [x] DEV 只操作虛構 fixtures 與本機操作紀錄；不建立本機檔案／Excel／ZIP、不呼叫 legacy Service／API／FTP／File Service、不連 Oracle／YMES PostgreSQL。未執行 build、test 或 browser。
- [ ] `tblSYSWaferExportBasis`／`tblSYSWaferExportDetail`／`tblSYSWaferExportHeader` 與 CP `TBL_CPWIPWAFERMAP`／Bin Summary／Bin Define 同版 Oracle DDL／metadata 缺項。桌機受保護 Oracle profile 不存在，未猜欄位或 CREATE-only；家用端先核 live schema／migration 再定 schema/API。
- [ ] 家用端核實 Lot 權限、設定 wildcard precedence、FunctionFlag、Ship MAP／Combo MAP OP、Bin mapping／Header、輸出格式 allowlist 與 server-side 檔案生成；FTP credential、遠端目錄由受保護 server 設定管理，不接受 browser 任意路徑。
- [ ] WPP02、WPP04、WPP08 均已交付。原始 FunctionOrder 未保存在可讀清冊，桌機 Oracle profile 不可用；有安全 profile 時再核實實際排序。

## 家用端補件：WPP05 Golden MAP 原生資料與 File Service 契約（2026-11-23）

- [x] 以 Oracle MESTEST 唯讀確認 State／Log 都存在於 MESTEST owner；`ALL_SYNONYMS` 未見同名 synonym 或指向兩表的 synonym。沒有查業務資料列。
- [x] 對 State／Log 提供同一 MESTEST 來源的 Oracle DDL／欄位、BYTE／CHAR、nullable/default/comment、PK／FK／index／trigger metadata；Log PK 為 `(ProductNo, ProductVersion, UploadDate)`。Log 的 `UpdGoldenMAPFileLog` 更新條件未帶 UploadDate，可能命中多列；DDL／metadata／CREATE-only 位於 `database/reference/mestest_wip_wpp05_golden_map_log_*` 與既有 WPP07 State reference。
- [x] 已追 `wsWIP.LoadGoldenMAPFileState`／`LoadGoldenMAPFileLog`／State delete+insert／Log append／update／Scrap SQL、Form 遠端檔案步驟及各 API 回傳路徑；Form 不檢查部分 service return，File 與 DB 步驟分離。`ExecuteSQLNoneQuery_UPD` 未在 checkout，rollback／row-count atomicity 無法確認，已留給家用端依可恢復交易設計。
- [x] 已記錄 `wsSYS.LoadParameter` 的七個 CP 參數名稱、型別轉換、port 預設值及缺值檢查；未抄實際參數值或憑證。
- [x] 已找到 WinForms `COM_FileAccessLib` FTP/SFTP `IFileManager` provider 的 upload／download／exists／delete／move/copy 介面及 Boolean／exception 回報；library 目標 .NET Framework 4.6.2，WPP05 Service／Core 未找到該 provider 的引用，沒有可證明的 API 部署或 normalized timeout contract。家用端須確認相依性或另建 server-side provider，憑證及路徑由 protected server config 管理。
- [x] DeviceNo XML 值被下一行 ProductNo 覆蓋的 Form 缺陷及家用端 API 的 DeviceNo→ProductNo 需求已記錄於 WPP05 規格。

## 公司端最新交付：WPP05 P_GOLDENMAP FILE MANAGEMENT／Golden MAP檔案管理（2026-11-23）

- [x] 依 THEIL 主／Update 子 Form、IC_CP_PKG.wsWIP、clsLot 核對 DeviceNo 參數被 ProductNo 覆蓋的來源缺陷、Product／UploadTime 現況與歷程查詢、Org File Update／Assign Product Info、逐檔上傳、backup／Scrap／下載及其檔案服務參數。
- [x] 完成 DEV fallback /YMES/WIP/GoldenMapFileManage：假資料 State／History、多選、產品 fixture 選擇、DeviceNo／ProductNo checkbox 預期查詢、檔名／副檔名驗證、更新替換／歷程、Scrap、下載模擬；新增 Golden_MAP檔案管理.md 並更新索引。
- [x] 僅操作固定 DEV fixtures 與 localStorage；不讀／寫本機檔案、不呼叫 legacy Service、Oracle／YMES PostgreSQL、FTP 或正式 File Service。未執行 build、test 或 browser。
- [x] WPP05 專屬 `TBL_PWIPGoldenMAPFileState`／`TBL_PWIPGoldenMAPFileLog` 同版 Oracle DDL／metadata 已齊；Log PostgreSQL CREATE-only 已新增。共享 `TBLPRDPRODUCTBASIS` 參考沿既有 references。
- [ ] 家用端先核對兩張 Golden MAP 表的 PostgreSQL live schema／migration，再設計登入保護、參數化的 State／History／Product lookup 與逐檔 upload／scrap／download API。File Service 路徑／憑證由 server 受保護設定管理，逐檔補冪等、部分成功回報及 file／DB 對帳。
- [ ] CP 清冊 WPP02、WPP04、WPP08 已交付，原始 FunctionOrder 尚待有安全 Oracle profile 後核實。

## 公司端最新交付：WPP03 P_EQP SETUP BASIS／設備設置單維護_晶片測試（2026-11-22）

- [x] 依 THEIL CP 主 Form（內嵌 Designer）、ADD／EDIT／CLOSE Def Form、VIEW Form、`IC_CP_PKG.wsWIP` 與 `clsLot` 核對狀態 0／1／2／99、`SFN` 序號、PROBER／TESTER、Accessory Release、配件實物確認、設備使用守門及 Link State／Log 更新。
- [x] 完成 fallback `/YMES/WIP/EqpSetupBasisCp` DEV 頁：SetupNo／設備／RunCard／OP／日期／狀態查詢，九欄 Grid，ADD／EDIT／VIEW／CLOSE、配件數量與 Site 驗證、設備使用中阻擋及前一單歸檔模擬；新增 [WPP03 規格](docs/modules/WIP/設備設置單維護_晶片測試.md)、索引及家用端 handoff。
- [x] DEV 僅本機 `localStorage` fixtures；不呼叫 MES Service／API，不連 Oracle／YMES PostgreSQL，不寫序號、Setup、設備關聯或 EMS 配件狀態。未執行 build、test 或 browser。
- [x] 家用端修正合併後 build 揭露的重複 `status` 宣告，完整 Vite build 通過；Chrome 畫面擷取逾時，尚未完成操作驗收，未部署。
- [ ] WPP03 專屬 Setup、Accessory、Equipment Link 表及 `TBLPRDACCESSORYGROUP_SUB`／`TBLEMSACCVIOLATESTATUSCHANGE` lookup source DDL／metadata 缺項；serial、WIPTemp equipment、EMS accessory state/control 沿用 WP109／WP201／accessory references。桌機受保護 Oracle profile 不存在，未猜 CREATE-only SQL。家用端先比對 live schema／migration 與同版 Oracle metadata，再設計正式 API／schema。
- [ ] 家用端正式 CLOSE API 須原子處理設備 Lot 使用守門、原關聯結束／歸檔、新關聯歷程、Setup Status=2／CloseDate／CloseUser 與 EMS accessory state；ADD／EDIT 須同步保護 serial、Status=0 及外部配件發料競爭。
- [x] WPP05、WPP02、WPP04、WPP08 已接續完成，原始 FunctionOrder 尚待安全 profile 核實。

## 公司端交付：WPP01 P_CREATE LOT_CP／生產批開立_晶片測試（2026-11-22）

- [x] 直接核對 CP 主／定義 Form（含 Designer）、`IC_CP_PKG.wsWIP`／共用查詢與 `MEStc_IC_CP_PKG.clsLot`；補充 `IC_FT_PKG` Delete／非強制挑片 FT 子窗分支、序號、元件、ECN、Property、Carrier 與自動下線條件。
- [x] 完成獨立 Vue DEV 頁 `/YMES/WIP/LotBasisCreateCp`：MO／Lot 查詢、19 欄清單、Add／Edit／Copy／多選 Delete／Release、ECN／流程唯讀／元件／Property／Carrier 互動及部分失敗情境；新增 [WPP01 規格](docs/modules/WIP/生產批開立_晶片測試.md)並更新索引與家用端 handoff。
- [x] DEV 僅 localStorage 假資料；不連 Oracle／YMES PostgreSQL、不呼叫 Service／API、不執行序號、扣料、StartLot、CloseLot、載具或自動報工；未執行 build、test 或 browser。
- [ ] 未有本機受保護 Oracle profile，本次未查 WPP01 相關 metadata、未讀業務資料、未猜 CREATE-only。沿用 WP101／WP207／WP215／WP302／OE references；`TBLWIPLOTBASIS` 舊 WP101 DDL 與 8ff lookup 有已知 38／39 欄、DESCRIPTION 長度及 `XX_MARKING` 差異，家用端須先核目標 schema。
- [x] 家用端只讀核對 YMES catalog：上述 WP101／WP207／WP215／WP302／OE 共用 Lot／Component／ECN／Carrier／MO 表目前都不存在，`TBLSYSSERIALNO` 存在；沒有讀業務資料或執行 DDL/DML。
- [ ] 家用端先唯讀比對 live schema／migration，再規劃 CP MO／Lot／ECN／Component／Carrier／Property 查詢與新增、編輯、逐批刪除／下線 API；鎖定 MO 未下線量與元件預約，明確逐筆交易及部分成功結果。
- [x] 後續依清冊已完成 WPP03「P_EQP SETUP BASIS／設備設置單維護_晶片測試」；現在接續 WPP05。

## 公司端最新交付：WPP06 Bump MAP 檔案管理（2026-11-22）

- [x] 核 THEIL 主 Form／內嵌 Designer、Update File 子 Form、`wsWIP`、`wsSYS`、`clsLot`、`clsSYSEng` 及 `clsMergeMAPHandler`；記錄目前／歷程查詢、MAPType=1 template、encoding／header／尺寸檢查、逐檔上傳備份、Scrap、下載與事件紀錄流程。
- [x] 完成 DEV 假資料頁：Lot／UploadTime 查詢、State／History 多選、假 template／`.txt` file chooser、解析提示、逐檔 upload／Scrap、備份續號、下載目的地與部分失敗情境；新增 [WPP06 規格](docs/modules/WIP/Bump_MAP檔案管理.md)、索引及家用端 handoff。
- [x] fallback `/YMES/WIP/BumpMapFileManage` 僅 Vue 記憶體 fixtures；不連 Oracle／YMES PostgreSQL／legacy Service／FTP(S)、不讀寫任何本機檔案。未執行 build、test 或 browser。
- [ ] 直接表為 `TBL_PWIPBumpMAPFileState`／`TBL_PWIPBumpMAPFileLog`；template 依賴 `TBL_BSYSMAPTEMPLATEBASIS`／`TBL_BSYSMAPTEMPLATEDETAIL`。本機受保護 Oracle attachment/profile 不可用，未查 DDL／metadata，未猜 CREATE-only。家用端比對 live schema 並設計參數化 API、server-side file root、冪等與跨檔案／DB reconciliation。
- [x] 家用端已以只讀 catalog 核實以上四表均不存在；repo 沒有相應 DDL／正式 File Service API。未讀業務資料或執行 DDL/DML，需先取得同版 Oracle metadata 與 File Service 介面。
- [x] 後續清冊項目 WPP01「P_CREATE LOT_CP／生產批開立_晶片測試」已完成；現在接續 WPP03。

## 公司端最新交付：WIPUNINV 取消入庫作業（2026-11-22）

- [x] 依 THEIL `frmWP_UNINV_THEIL_BU1.vb`／Designer、`WEBAPI.vb` 核對自動 Search、12 欄單選 Grid、欄位改名、Outbound request、`GRSNO` 預設 `0001` 與成功後重查。
- [x] 完成純 DEV 假資料頁及 Search／Outbound 成功、失敗、逾時對帳互動；新增 [WIPUNINV 規格](docs/modules/WIP/WIPUNINV取消入庫.md)、索引及家用端 handoff。Outbound 依來源直接送出，未加 WinForms 沒有的確認視窗。
- [x] fallback `/YMES/WIP/UnInventory` 僅本地 fixture；不呼叫 SAP／Web API／MES Service／資料庫／ERP。未連 Oracle／YMES PostgreSQL，未執行 build、test 或 browser。
- [ ] 可讀 THEIL／DEV_SILVA checkout 只有 Form／API consumer，未找到 GetPendingList／Outbound controller、Service、Core、SAP 查詢與交易；API 未提供直接 Oracle 表名或 SQL，沒有可查的 Oracle DDL／metadata 對象。家用端確認部署 endpoint、授權、冪等與逾時結果對帳。
- [x] 後續清冊項目 WPP06「P_BUMPMAP FILE MANAGEMENT／Bump MAP 檔案管理」已完成；最新接續項目見本檔最上方。

## 公司端最新交付：BARTENDER Bartender print（2026-11-22）

- [x] 依 THEIL `frmWP_BartenderPrint_THEIL_BU1.vb`（主 Form／Designer 內嵌）、`frmWP_BartenderPrint_Form.vb`／Designer、`ApiClient`／`ApiExecResult` 核對 Lot、標籤選項、動態列印資料、預覽／送印、TAG_FILE_MAP 設定及工具頁流程。
- [x] 完成 DEV 假資料標籤查詢、規則選擇、逐筆／全選、動態 Grid、對照設定編輯與驗證、假標籤分頁預覽、列印確認及本頁狀態紀錄；新增 [BARTENDER 規格](docs/modules/WIP/Bartender列印.md)、索引與家用端 handoff。
- [x] DEV fallback `/YMES/WIP/BartenderPrint`。不呼叫 SqlExecApi／InLabel／LabelApi、資料庫、SFTP、BarTender、檔案系統或印表機；不下載、解壓、安裝或執行 vendor 二進位檔。未執行 build、test 或 browser。
- [ ] 可讀 THEIL checkout 只有 API consumer；未找到 InLabel／LabelApi server handler 或 `GETLPC`／`GETXXQCLABEL` SQL／Core 實作。`TBLINLABEL_TAG_FILE_MAP` Oracle DDL／metadata 缺項，桌機沒有受保護 Oracle profile，未連 Oracle／YMES PostgreSQL，也未猜 CREATE-only。家用端先核 live schema／API 身分與權限，再決定正式列印 provider。
- [x] 家用端確認 repo `src/` 沒有 InLabel／LabelApi server handler，YMES live catalog 沒有 `TBLINLABEL_TAG_FILE_MAP`；未查業務資料或執行 DDL/DML。
- [x] 後續清冊項目 WIPUNINV「取消入庫作業」已完成；最新接續項目見本檔最上方。

## 公司端最新交付：INV COUNT STATE 盤點關／開帳（WP606，2026-11-22）

- [x] 依本機 `D:\iMES\CSiMES\STD\MESWin\WIP\WP_InvCountState\frmInvCountState.vb`（Designer 內嵌）、`wsWIP.LoadInvCountState`／`ExeInvCountClose`／`ExeInvCountOpen`／`ChkInvCountAdjust`、`clsINVCount`／`clsSYSParameter` 核對 State=0／1、六種 Close Option 快照與批次過站鎖。
- [x] 完成 Vue DEV 假資料關帳／開帳、六類快照選擇、未 Confirm 調帳阻擋、失敗復原情境；新增 [WP606 規格](docs/modules/WIP/盤點關開帳.md)、索引與家用端 handoff。記錄 AllowExecuteLot 參數與 State 寫入先後造成的失敗恢復風險，以及伺服器未檢查至少一項 Close Option 的缺口。
- [x] 路由 `/YMES/WIP/InvCountState` 僅 DEV fallback，不呼叫資料庫或 MES Service。沿用 WP608 四張盤點 state/detail 表，Oracle DDL／metadata 缺項且桌機無受保護 Oracle profile，未猜 CREATE-only。未執行 build、test 或 browser。
- [x] 下一個尚未復刻功能 BARTENDER「Bartender print」已完成；接續項目見本檔最上方及功能清冊。

## 公司端最新交付：INV COUNT PRINT 列印盤點清冊（WP607，2026-11-22）

- [x] 依本機 `D:\iMES\CSiMES\STD\MESWin\WIP\WP_InvCountStatePrint\frmInvCountStatePrint.vb`（Designer 內嵌）、`wsWIP.LoadInvCountStateWithDetail`、`clsINVCount` 及 General／MTL／PRD ActiveReports，核對 State=0 六類查詢、欄位／排序、BarCode 預設值與六種報表選擇。
- [x] 完成 Vue DEV 假資料查詢、WIP／SEMIWIP／FGD／SEMI／RAW／MTLWIP Grid、條碼／無條碼報表切換及列印預覽；新增 [WP607 規格](docs/modules/WIP/盤點清冊列印.md)、索引及家用端 handoff。
- [x] 路由 `/YMES/WIP/InvCountStatePrint` 僅供 DEV fallback，不呼叫 ActiveReports、資料庫或印表機。未增加資料表；WP608 四張盤點 state/detail 的 Oracle DDL／metadata 仍缺、桌機無受保護 Oracle profile。沒有執行 build、test 或 browser。
- [x] 後續 WP606「盤點關／開帳」已完成；之後跳過已完成清冊項目，接續下一個未復刻功能。

## 公司端最新交付：INV COUNT ADJUST 盤點調帳（WP608，2026-11-22）

- [x] 依 `frmInvCountStateAdjust`、三個數量調整 Dialog、`wsWIP.LoadInvCountStateWithDetail`／`ExeInvCountAdjust`／`ExeInvCountConfirm`、`clsINVCount` 完成六種 WIP／SEMIWIP／FGD／SEMI／RAW／MTLWIP 流程核對。
- [x] 完成 Vue DEV 假資料查詢、New CurQty／AdjustQty 暫存、逐筆 Confirm、部分完成失敗模擬及 General／MTL／PRD 報表預覽；新增 [WP608 規格](docs/modules/WIP/盤點調帳.md)、索引與家用端 handoff。修正 MTL request 欄位名稱缺陷的 DEV 行為，記錄舊 Form 的兩處 MaterialLotNo typo。
- [x] WIP 路由 `/YMES/WIP/InvCountStateAdjust` 僅在 DEV fallback 顯示，不呼叫 Service／Oracle／PostgreSQL／印表機。四張盤點 state/detail 表無 Oracle DDL／metadata reference；無受保護 Oracle profile，未猜 CREATE-only。沒有執行 build、test 或 browser。
- [x] WP606「盤點關／開帳」與 WP607「列印盤點清冊」均已完成；接續項目見本檔最新交付及功能清冊。
- [x] 家用端已以只讀 catalog 核實 YMES PostgreSQL 缺少四張盤點 state/detail 表；未查業務資料列，也未執行 DDL/DML。
- [ ] 待桌機取得受保護 Oracle profile 後唯讀取四表 `DBMS_METADATA` table/index DDL 與 columns／constraints／indexes／triggers metadata，並補 `clsINVCount` 中 RAW／MTLWIP 目標表的精確 SQL 映射；來源未確認前不可猜 CREATE-only。

## 公司端最新交付：FGDSTOCKIN_WF_CANCEL 取消入庫 WorkFlow ERP（WP619，2026-11-22）

- [x] 核對取消 Form／Designer、`wsINV`／`kcINV.clsInventory`、EAI `wsMES`／`clsINV`；確認查詢 State=2／ERPNo 非空，送 WorkFlow `ReferenceCase=4` Undo，MES Core 回復 FGD／SCRIN 庫存與狀態 1→-2→3→-1。
- [x] 完成 Vue DEV 假資料候選清單、FGD／SCRIN 明細、WorkFlow Undo success／fail／timeout 與 MES 回復 success／fail；列表保留混合 ERP 來源並阻擋非 WorkFlow。記錄舊查詢無 source filter、timeout 被當明確失敗回 State=2、MES failure 停 State=-2、`UpdINVInfo` 無狀態條件。
- [x] 新增 [WP619 規格](docs/modules/WIP/取消入庫WorkFlow_ERP.md)、規格索引、清冊進度及家用端 handoff。沿用 WP201／WP603／WP605；`TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN` metadata 缺項沿 WP622。桌機沒有可用受保護 Oracle profile，未連 Oracle、未猜 CREATE-only；未連 YMES PostgreSQL。
- [x] 原 Function 未掛正式 MenuItem；DEV fallback `/YMES/WIP/FgdStockInWorkFlowCancel`，不呼叫 ERP、MES Service 或資料庫。未執行 build、test 或 browser。
- [x] 後續 WP608「盤點調帳」已完成，下一項依清冊為 WP607「列印盤點清冊」；進度見本檔最上方及功能清冊。

## 公司端最新交付：FGDSTOCKIN_WF 入庫至 WorkFlow ERP（WP614，2026-11-22）

- [x] 依主 Form／Designer、`frmFGDStockIN_ReThorwERP` 重拋 Form／Designer、EAI `wsMES`、`clsWIP`／`clsINV` 核對 ALLOWINV2ERP 0／1／2、MO／多 Lot、多 MO、Good／Scrap／Loss、ERP XMLAdapter、MES rollback、timeout ticket 及 retry flow。
- [x] 完成 Vue DEV 假資料雙 Grid、MO 3／6 查詢、保留跨 MO 勾選、FGD／Locator、成品／Scrap 列、ERP／MES success／fail／timeout 與重拋成功／失敗／再逾時情境。Loss-only 會提示來源缺口並阻擋，模式 2 顯示 SheetType 舊程式解析缺陷。
- [x] 新增 [WP614 規格](docs/modules/WIP/入庫至WorkFlow_ERP.md)、索引、清冊進度及家用端 handoff。沿用 WP201／WP603／WP605／OE／PRD refs；`TBLINVWIP_SCRAP`、`TBLOEMOMATERIALINBASIS_ERP`、`TBLERPRETHROWTICKET` metadata 缺項。此桌機無可用受保護 Oracle profile，未連 Oracle、未猜 CREATE-only；未連 YMES PostgreSQL。
- [x] 原 Function 未掛正式 MenuItem；DEV fallback 為 `/YMES/WIP/FgdStockInWorkFlow`，不呼叫 WorkFlow SOAP、MES EAI Service 或資料庫。未執行 build、test 或 browser。
- [x] 後續 FGDSTOCKIN_WF_CANCEL（WP619）已完成；後續狀態見最上方最新交付。

## 公司端最新交付：FGDSTOCKIN_TP_CANCEL 取消入庫至 TipTop ERP（WP610，2026-11-22）

- [x] 依 Cancel Form／Designer、`wsINV`、TipTop `UndoCreateStockInData`、`clsInventory` 核對 State=2／ERPNo 守門、工單 MOState=99 檢查、FGD／SCRIN MES 庫存回復、Good Bin、Component、Lot Qty 與狀態轉移。
- [x] 完成 Vue DEV 假資料取消頁及 FGD／SCRIN、MO 已結案、ERPNo 空白、TipTop／T100／E10ICD 來源、ERP 失敗、MES 失敗及成功情境。原 Form 查詢未篩 ERP source，DEV 保留異來源列並阻擋跨 ERP 取消。
- [x] 新增 [WP610 規格](docs/modules/WIP/取消入庫至TipTop_ERP.md)、規格索引、清冊進度及家用端冪等／source guard／State=-2 handoff。沿用 WP201／WP603／WP605／WP215 references；`TBLINVFGDINBIN` Oracle DDL／metadata 缺項沿 WP621／WP623。桌機無可用受保護 Oracle profile，未連 Oracle、未猜 CREATE-only；未連 YMES PostgreSQL。
- [x] 原 Form 未掛正式 MenuItem；DEV fallback 為 `/YMES/WIP/FgdStockInTpCancel`，不呼叫 TipTop SOAP、MES Service 或資料庫。
- [x] 後續 FGDSTOCKIN_WF（WP614）已完成；依清冊接續 FGDSTOCKIN_WF_CANCEL（WP619）。

## 公司端最新交付：FGDSTOCKIN_TP 入庫至 TipTop ERP（WP609，2026-11-21）

- [x] 依 Form／Designer、TipTop `CreateStockInData`、EAI `wsMES`、`clsWIP`／`clsINV` 核對 Sheet Type、MO／Ref Lot、來源／目的庫、可部分入庫與 Core 更新。確認來源程式只對整批 Lot 設 BookingFlag；部分 Lot 並無 reservation。
- [x] 完成 Vue DEV 假資料雙 Grid、MO／Ref Lot、掃描 Select／UnSelect、InInvNum 驗證、Component／Good Bin 部分入庫守門、ERP code／MES／ERP Undo 成敗情境。TipTop pack Lot ERP qty=SysQty，MES qty=InInvNum。
- [x] 新增 [WP609 規格](docs/modules/WIP/入庫至TipTop_ERP.md)、索引、清冊進度與家用端交接。Good Bin active `MOStockIn_TP` Core 未找到更新語句，列為來源待確認；ERP Undo 失敗後仍可能釋放 BookingFlag。
- [x] 沿用 WP605／WP201 已有 Oracle DDL／CREATE refs，沒有新增缺表；未做重複 CREATE-only，未連 Oracle 或 YMES PostgreSQL。
- [x] 後續 FGDSTOCKIN_TP_CANCEL（WP610）及 FGDSTOCKIN_WF（WP614）已完成；後續狀態見最上方最新交付。

## 公司端最新交付：FGDSTOCKIN_T100_CANCEL 取消入庫 T100 ERP（WP620，2026-11-21）

- [x] 依 Form／Designer、`wsINV`、`wsERP_T100`、`clsInventory` 核對取消查詢、ERP 呼叫、Core 庫存回復及狀態轉移。查詢只篩 State=2，未篩 ERP source；Confirm 有 State／ERPNo 守門但仍可能將非 T100 單送往 T100，已在規格及 DEV 明確呈現並阻擋跨 ERP 模擬取消。
- [x] 新增 [WP620 規格](docs/modules/WIP/取消入庫T100_ERP.md)、索引、清冊進度及家用端 source guard／冪等／unknown outcome handoff。沿用 WP201／WP603／WP605／WP215 references；`TBLINVFGDINBIN` metadata 缺項沿 WP621／WP623，桌機無可用受保護 Oracle profile，未連 Oracle 或 YMES PostgreSQL、未猜 CREATE-only。
- [x] DEV 頁模擬 FGD／SCRIN RequestType 0／1、ERP code=0 成功、ERP 失敗還原 State=2、MES 失敗保留 State=-2 及成功取消；Function 未掛正式 MenuItem，fallback 路由為 `/YMES/WIP/FgdStockInT100Cancel`。
- [x] 後續 FGDSTOCKIN_TP（WP609）與 FGDSTOCKIN_TP_CANCEL（WP610）已完成；後續狀態見最上方最新交付。

## 公司端交付：FGDSTOCKIN_T100 入庫至 T100 ERP（WP616，2026-11-21）

- [x] 依 Form／Designer、`wsERP_T100`、`wsMES`、`clsWIP`／`clsINV` 核對 DocType=1、InventoryType 1／6、MO 多選、Lot Select／UnSelect、Reservation、ERP `RequestType=0` 與 T100／MES 流程。
- [x] 完成 Vue DEV 假資料雙 Grid、掃描選／取消、全選／清除、完整 Lot Qty、ERP W warning 續行、ERP fail、MES fail 後 ERP cancel success／fail 情境。
- [x] 重用 WP201／WP605 已有 Oracle DDL／CREATE references；沒有新增缺表。此桌機無可用受保護 Oracle profile，未連 Oracle、未做 CREATE-only，也未連 YMES PostgreSQL。
- [x] 新增 [WP616 規格](docs/modules/WIP/入庫至T100_ERP.md)、索引與家用端 ERP／schema handoff。記錄現行路徑未序列化區域變數 `auto=N`，以及 ERP 取消失敗仍釋放 BookingFlag 的補償風險；Function 原生未掛 MenuItem，DEV fallback 有標示。
- [x] 後續 FGDSTOCKIN_T100_CANCEL（WP620）、FGDSTOCKIN_TP（WP609）及 FGDSTOCKIN_TP_CANCEL（WP610）已完成；後續狀態見最上方最新交付。

## 公司端最新交付：FGDSTOCKIN_E10ICD_CANCEL 取消入庫 E10ICD ERP（WP623，2026-11-21）

- [x] 依取消 Form／inline Designer、`wsINV`、`wsERP_E10ICD`、`clsInventory` 核對 State=2+ERPNo 守門、良品／不良品 ERP RequestType、ERP code=0、MES 整單庫存回復及狀態流程。
- [x] 完成 Vue DEV 假資料互動頁：查詢可取消單據、良品／不良品明細、Component／動態 Bin，ERP 取消失敗還原、ERP 成功後 MES 回復成功／失敗情境。
- [x] 記錄舊流程 `OrgState` 會被 `(2,1) → (1,-2) → (-2,-1)` 覆寫；ERP 已取消但 MES 失敗時留在 State=-2，正式端須提供恢復／對帳。
- [x] 重用 WP201／WP603／WP605／WP215 references；`TBLINVFGDINBIN` metadata 沿 WP621 缺項。無可用桌機受保護 Oracle profile，未連 Oracle、未猜 CREATE-only，也未連 YMES PostgreSQL。
- [x] 新增 [WP623 規格](docs/modules/WIP/取消入庫E10ICD_ERP.md)、索引與家用端取消冪等／補償 handoff。Function 原生未掛 MenuItem；DEV fallback 有標示。
- [x] FGDSTOCKIN_T100 WP616 已於本輪完成；後續狀態以公司端待辦最上方交付記錄為準。

## 公司端最新交付：SCRAPSTOCKIN_E10ICD 不良品入庫至 E10ICD ERP（WP622，2026-11-21）

- [x] 依 Scrap Stock In Form／inline Designer、`wsERP_E10ICD`、`wsMES`、`clsERP`、`clsWIP`、`clsINV` 核對 Source 0 Lot Scrap、1 Component Scrap、2 Fail Bin、原因明細、LotSerial 全量入庫、ERP→MES 及失敗取消／BookingFlag 回復。
- [x] 完成 Vue DEV 假資料互動頁：Source 類別篩選、LotSerial 勾選、BoxNo／DateCode、Error／Component／動態 Bin 明細，及 ERP/MES 成功、ERP W 非成功、ERP 失敗、MES 失敗補償情境。
- [x] 重用 WP201／WP603／WP215、QC／PRD／OE／OP／SMD references；缺 `TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN` DDL／metadata 已記錄。無可用桌機 Oracle profile，未連 Oracle、未猜 CREATE-only，也未連 YMES PostgreSQL。
- [x] 新增 [WP622 規格](docs/modules/WIP/不良品入庫至E10ICD_ERP.md)、索引與家用端 schema／API handoff。Function 原生未掛 MenuItem；DEV fallback 有標示。
- [x] FGDSTOCKIN_E10ICD_CANCEL WP623 已於本輪完成；後續狀態以公司端待辦最上方交付記錄為準。

## 公司端最新交付：FGDSTOCKIN_E10ICD 入庫至 E10ICD ERP（WP621，2026-11-21）

- [x] 依 `frmInventory_FGDStockIN_E10ICD`／Designer、`wsERP_E10ICD`、`wsMES`、`clsERP`、`clsWIP`、`clsINV` 核對 MO/Lot 查詢、ERP 建單、MES 入庫、W 警告續行、ERP 補償取消與 BookingFlag 回復。
- [x] 完成 Vue DEV 假資料頁：MO／成品庫／儲位、批次勾選、InInvNum、條件式 BoxNo／DateCode、Bin／Component 明細及 ERP/MES 成功、W 警告、ERP 失敗、MES 失敗補償情境。
- [x] 重用 WP605／WP201／WP603 與 MO、Lot、產品、OP、Locator 的既有 Oracle／CREATE references；無可用桌機 Oracle profile，缺 `TBLINVFGDINBIN` DDL／metadata 已記錄，沒有猜 CREATE-only，未連 YMES PostgreSQL。
- [x] 新增 [WP621 規格](docs/modules/WIP/入庫至E10ICD_ERP.md)、規格索引及家用端 schema／API handoff。Function 原生未掛 MenuItem；DEV fallback 入口有標示。
- [x] SCRAPSTOCKIN_E10ICD WP622 已於本輪完成；後續狀態以本檔最上方交付記錄為準。

## 公司端最新交付：P_BUMP MAP MERGE Bump MAP 疊圖作業（2026-11-21）

- [x] 依 IC/CP Form、MAP Viewer、`wsWIP`／`wsPRD`／`wsSYS`、`clsLot`／`clsProduct`／`clsSYSEng` 核對 Lot、Component／Wafer、Golden／Bump MAP 狀態、IssueState=2 規則、Template Detail、Merge、UndoFrozen 及檔案流程；完成 Vue DEV 假資料互動頁。
- [x] 重用 `mestest_prd_cp_merge_map_*`、WP101 ComponentState、WP215 ComponentBasis 的既有 references；本項未連 Oracle、未查業務資料、未新增猜測 CREATE-only，也未連 YMES PostgreSQL。
- [x] 新增 [WPP07 規格](docs/modules/WIP/Bump_MAP疊圖作業.md)、索引與家用端 handoff；2026-12-01 再補實際 MAP engine／FTP-SFTP provider 呼叫鏈及 8 張共用 MAP/template 表 Oracle DDL／metadata／CREATE-only。仍記錄 Core 查詢參數串錯、transaction helper 未取得與 DEV 不處理真實 binary／檔案服務。
- [x] FGDSTOCKIN_E10ICD WP621 已於本輪完成；後續狀態以本檔最上方交付記錄為準。

## 前一項公司端交付：Skip Inspection Setting 免檢批設定（2026-11-21）

- [x] 依 THEIL 主 Form、新增／狀態視窗、`wsWIP`、`clsLot` 與 WP201 執行流程核對查詢、Lot×OP 新增、狀態往返及免檢原因提示；完成 DEV 假資料互動頁。
- [x] 重用 `XX_TBLSPCWAIVE` 的既有 Oracle source DDL／metadata 及 PostgreSQL CREATE-only reference；沒有查業務資料或新增 DDL，也未連 YMES PostgreSQL。
- [x] 新增 [免檢批設定規格](docs/modules/WIP/免檢批設定.md)及 WP201 查詢 handoff；FunctionKey 空白。

## 前一項公司端交付：WORKORDER PRINT 工令單列印（2026-11-21）

- [x] 依 THEIL Form／inline Designer、`wsWIP.LoadWorkorder`／`LoadMOTypeDesc`／`LoadLotDetail`、`clsLot` 與 ActiveReport 核對 MO／日期篩選、批次選取、同 MO 守門、報表欄位及數量彙總；完成 Vue DEV 假資料查詢與工令單預覽。
- [x] 重用 WP101、OE、PRD、OP／系統的既有 Oracle source DDL／metadata references；沒有查 Oracle 業務列或增加 CREATE-only，也未連 YMES PostgreSQL。
- [x] 新增 [WORKORDER PRINT 規格](docs/modules/WIP/工令單列印.md)及家用端唯讀 API handoff；記錄來源差異與 FunctionKey 缺漏。

## OFFICE最新：ES102／ES409／ES106 DEV交付已正常合併；接續來源原型工作（2026-11-21）

三個新EMS功能的WinForms來源整理、DEV原型與模組.md已整合至Home分支；Home正式Web284目前只呈現未開放guard，沒有宣稱正式API或資料庫已完成。office8e1的原生表單來源與原有三層選單仍由公司端繼續核對。

- [x] ES102設備狀態控制設定、ES409設備狀態期間統計查詢、ES106設備狀態變更原因資料DEV原型及各自維護.md已在正常merge 6cadf433…；正式站驗收範圍見 docs/qa/20261121-office8e1-web284.md。
- [x] 已依新的選單游標改從 WP916 後續接做；WP301、WP629、WP112 的公司端 DEV／來源交接已完成並略過；WP112 正式 provider、交易及資料庫狀態另見本檔最新交接。
- [ ] 補齊ES204原生來源細節：CHAR_USED／CHAR_LENGTH、互斥key、InitEQPSerialNo、Reverse／結算／簽退及Adapter行為。
- [ ] 補Lot39精確DDL與舊CREATE38差異的原生來源證據；不要以Home PostgreSQL推測Oracle結構。
- [ ] 公司電腦維持DEV UI／按鈕邏輯與原生來源核對角色；不連Home PostgreSQL、不做SSH部署。

## 下方保留完整先前進度作歷史資料；本節為目前狀態。
## 先前進度原文（保留歷史）

## 目前狀態：ET202操作驗收完成，Git／checkpoint同步中（2026-11-21）

正式API176／497、Web276修正版4f、DB0063。Present API127 HTTP／600檢查及獨立44zero；新app-browser90raw／83成功、7測試觀察false原件及實際復驗；首輪Web76a的真focus／Escape缺陷在新Web實操作確認修復。五個項目全GUI建刪、三父API清理，最後獨立39範圍全0。正常auth／原生三層選單／兩尺寸／四個舊頁read smoke通過。詳[本輪QA](docs/qa/20261121-et202-os-items.md)與[ET202維護](docs/modules/ENT/外包項目設定.md)。下方早期pending與Web76a描述保留作歷史，本段優先。

- [x] HOME完成ET202原生11欄建立、最小權限、API與正式UI及限定app-browser逐操作驗收；API／GUI／非GUI fixture與精確清理分列。
- [x] HOME完成Auth A2正常還原／Demo／重載／原生menu與ET202焦點修正；未宣稱故障注入或舊偶發延遲唯一根因。
- [ ] HOME完成正常fetch／merge、461來源綁定、feature／main同步及新checkpoint，保留Office同時開發成果；完成後再讀兩台TODO接下一項。
- [ ] HOME接續WP109空Lot writer：原子取號、附件、Edit／Copy／Approve／Void；8份source候選已備妥，尚未整合／真PG／API／GUI驗收或部署。新權限需新native verifier／精確catalog allowlist，不沿用舊Serial app ACL0收據。
- [ ] Office補最新Lot39與舊CREATE38的精確差異及原生來源；Oracle唯讀／UI契約由Office負責，HOME不猜建Lot表。其他已提供CREATE與原生規則不重複列缺件。
- [ ] HOME後續補未自然重現的unknown-write／Auth故障UI、legacy duplicate raw alias與大量列縱捲；有明確工具限制才列待辦，繼續可做工作，不等人員登入。

## 先前接手紀錄（保留原文）

## HOME最新執行中回報：ET202（2026-11-21）

HOME已完成API176／497653缺表相容測試及獨立26zero，完整備份後真建立0063 tblentositem原生11欄與CRUD4 grant，原結構保持；正接present API／Web276與app-browser。尚未本版Git／metadata結案，不把舊checkpoint33／schema0062當新live schema。詳[ET202 QA](docs/qa/20261121-et202-os-items.md)。Office繼續原生Oracle唯讀來源／UI；ET202 API／PG／SSH／發行由HOME自行完成，無須重做。最新LotBasis39欄精確DDL／metadata與原生流程來源補證仍請依下列待辦接續。

## 公司端最新交付：ES106 設備狀態變更原因資料（2026-11-21）

- [x] 依 `frmEquipmentReasonBasis`／`frmEquipmentReasonBasisDef`、`wsQC` 與 `clsQCBasis` 核對狀態篩選、EQP ReasonType=6、子類別查找、新增／編輯／複製／刪除／核准；完成 DEV 假資料互動頁。
- [x] 沿用既有 `TBLQCREASONBASIS`、`TBLQCREASONSUBTYPEBASIS` Oracle DDL/metadata 及 CREATE-only 參考；本項未查 Oracle 業務列，未連 YMES PostgreSQL，沒有新建表。
- [x] 新增 [ES106 規格](docs/modules/EMS/設備狀態變更原因資料.md)、索引和家用端狀態／簽核 API handoff；記錄 wsQC 傳 DataStamp／修訂欄但本機 Core method 未宣告／更新的來源差異。
- [x] 接續清冊完成 ES402 前先回到 WP916 後未完成清冊項目；最新順序見本檔最上方。

## 公司端最新交付：ES409 設備狀態期間統計查詢（2026-11-21）

- [x] 核對標準 Form/Designer、`wsRPT.LoadEQPRealTimeReport`／`LoadEQPRealTimeReport_Chamber` 與 `clsReport`；完成 DEV 假資料篩選、區間裁切、分鐘向上取整、結果表格和 Chamber 母子設備投影。
- [x] 重用設備狀態歷程／目前狀態、狀態 basis、設備 basis、區域映射的既有唯讀 Oracle DDL/metadata 參考；未查 Oracle 使用者資料，未連 YMES PostgreSQL，沒有新增 CREATE-only。
- [x] 新增 [ES409 規格](docs/modules/EMS/設備狀態期間統計查詢.md)、索引和登入保護／參數化唯讀 API handoff。
- [x] 接續清冊並完成 ES106「設備狀態變更原因資料」；下一個未完成項目 ES402「設備狀態記錄查詢」。

## 公司端最新交付：ES102 設備狀態控制設定（2026-11-21）

- [x] 依 `frmEQPStateControlSet.vb`（Form/Designer 同檔）、`wsEQP.LoadStateControlType`／`UpdStateControlType` 及 `clsEQPStateControl` 核對三分頁、七控制鍵、狀態 lookup、Apply／Confirm 與原批次 Delete+Add 寫入方式；完成 Vue DEV 假資料頁及 EMS設定選單路由。
- [x] 沿用 2026-11-16 已唯讀核實的 `TBLEQPSTATECONTROL` Oracle DDL、複合 PK `(CONTROLTYPE, CONTROLNO)` 及 PostgreSQL CREATE-only；ES102 沒有新增查詢或匯出 Oracle 結構，也未連 YMES PostgreSQL。
- [x] 新增 [ES102 規格](docs/modules/EMS/設備狀態控制設定.md)、索引及家用端原子批次更新 handoff。來源原批次逐列 Delete+Add 未證明交易，正式 API 應完整回滾。
- [x] 續接清冊並完成 ES409、ES106；下一個未完成項目 ES402「設備狀態記錄查詢」。

## 公司端交付：ES204 改變設備狀態（2026-11-21）

- [x] 依 THEIL Form（控制項配置內嵌主 VB）、STD wsEMS／clsEMSEquipment 核對設備查詢、互斥、原因、PM 工單守門、生產批 CheckInConfirm、狀態歷程與設備／批／人員副作用；完成 Vue DEV 假資料頁及路由。
- [x] PowerShell 5.1 + ODP.NET 唯讀取得 `TBLEMSEQUIPMENTREASONS` 欄位與 constraint/index/trigger metadata；`GET_DDL` 回 `ORA-03135`，沒有 Oracle 原始 DDL，CREATE-only 按字典重建且不猜 PK/FK。資料見 `database/reference/mestest_es204_equipment_reasons_metadata.txt`。
- [x] 規格與家用端原子 API／序號並發 handoff 已寫入 [ES204 規格](docs/modules/EMS/改變設備狀態.md)；公司端未連 YMES PostgreSQL、未做正式 API/schema。
- [x] 續接 ES102 後已完成 ES409、ES106；目前下一項為 ES402「設備狀態記錄查詢」。

## HOME本輪已結案並同步main（2026-11-21）

本輪已完成結案與main同步。current-checkpoint SHA `33bd353dd129962d2e2cf196aa5b628cdc4b176be1495e58972621f69dd78f58`，另一連線獨立raw下載／64個保護欄位／歷史與服務核對通過，回條SHA `49925286533ee240e7a1b8a5f58513059c69b8646dd185aec8cfb4a51edb1a3d`。原7d0完整raw備份、API與DB所有段落、WP109讀取版結案及history前綴保持。發行對應code X `7c5ba15af622fe4776fecfb9bddc96cabd250ee5`、status Y `23559909602900349e5bf6018a0e9027bf9d64c2`，均真452來源綁定／正常推送／直接ref核回；main已到Y，`mainSyncConfirmed=true/mainSyncPending=false`。本次後補文件提交不改此發行對應。八個WIP provider、global MES QA與偶發登入載入根因仍待辦。


## HOME新整合驗證回報（2026-11-21）

8ff九提交已正常合併HOME6e9，八個原型原bytes保留DEV，正式wrapper隔離已上Web274／03e，八個原生／deep reload／Close已驗。API502／PG0062未改。詳細[本輪QA](docs/qa/20261121-office8ff-integration.md)；交易provider仍由HOME依真來源接續，不把入口防護標成完成。

請繼續下方最新LotBasis39欄與舊DDL38欄精確來源補證及各原生流程來源任務；公司端不負責PostgreSQL、SSH或遠端發行。快速重載偶發登入／menu延遲由HOME追查，無須Office代辦部署。


## HOME新查證：WP109 LotBasis來源版本差（2026-11-21）

已收到8ff的取號、Lot／Device／MONo、參數與稽核補證；HOME三張SWR表0062及引用相容已上線，不重索這三張DDL。下一個精確來源需求是：

- [ ] 補同一來源版本MESTEST.TBLWIPLOTBASIS完整DBMS_METADATA.GET_DDL、COLUMN_ID順序的型別／長度／NULL／DATA_DEFAULT、constraint與index欄序、trigger清單。8ff lookup metadata為39欄：DESCRIPTION400且有XX_MARKING1024；舊WP101 sourceDDL為38欄、DESCRIPTION255且沒有XX_MARKING。標示來源環境／擷取時間並解釋版本差，不查業務列、不執行DDL。
- [ ] 若可核，補原應用伺服器DateTime.Now實際時區與ExecuteSQLNoneQuery_AttachFile本體。HOME會自行定義新服務的業務時區、每日上限與明確原子交易，不把未知原helper當已證實rollback。

HOME正正常整合八個新WIP頁，保留原DEV、正式隔離未交付provider；完整建置／正式驗收後才同步main。Office維持Oracle原生唯讀／UI，不需連HOME PostgreSQL、SSH或部署。

本輪讀取版已完成metadata結案及獨立下載核對。新current-checkpoint SHA `7d0bc62f032e2e24f243fe5b016fa629ec781ed603202d5a082770db4492a4b3`，獨立回條SHA `5da236c29ef699108996d31a5946155b67345d47e07e9f762cbfc114098d607e`；完整保留原496 raw備份、50項既有保護資料與歷史前綴。發行對應code X `50cf3a6dfb3cd6b310c35c4e98310b59c30eab0d`、status Y `f0d26dfb1d414786b483faabae545de1d075ce0f` 均通過436來源綁定、正常feature推送與直接ref讀回。此後純文件補記不改本次X／Y發行對應。main仍含Office新8ff工作，`mainSyncPending=true`；下一輪正常整合與新頁驗收，不以force覆寫。下方496／未封存／收尾待辦等段落保留為前一時點；本段是目前狀態。SWR writer與global MES QA未因此完成。

已驗證程式提交 X `50cf3a6dfb3cd6b310c35c4e98310b59c30eab0d` 完成436份來源綁定（SQL6／API172／Web258，回條SHA `2c04f82d3ba5de2e6c2f1f57c14921643160efdbbd8b100e6e59ccd315ed0759`），已正常推送 `codex/homepc-wp109-read-20261120` 並直接讀回GitHub ref一致，未force。驗收後fetch發現Office main已到 `8ff405290a7f55bfd1e2261f8d85dec97f363409`，新增9提交／8個WIP DEV入口與WP109來源；這些尚未混入本輪正式c828。接著正常合併並驗新入口，保留兩端成果；本輪status／metadata收尾與main整合分開記錄。

## HOME最新回饋：WP109正式讀取版驗收及清理完成（Git／metadata收尾中）

HOME實際API172 `502f88704b928ffcfd0b5dedf6e3c469707e301ac7d04e961be59ce19ca8c614`、DB0062與修正後Web258 `c8284e0ed4482a35ebdebc6de53c5ce5ad063ce517d62fa03604c5a40f677871` 已上線；A4活化log SHA `4533e0f636cf461f055c59e5c8d76f26898543f8dab91e15507c4ed1d7aae71e`。獨立公開／runtime七項通過，11968 bytes／SHA `c577f57474c15c6357f14a767ea6851b9a515b08105ce58e65c18c5b2897f55b`，原生結構、完整來源／私有模式及前後實際版本已核。

Root已完成並封存本輪正式A4操作驗證：46筆原始事件、45筆有效GUI，原false #8是測試期望誤用Lot插入順序，#9／16已按原生C排序復驗；原紀錄保留。最終proof SHA `0982190be36e9feec7db9485a9bdc590666132b18ff76e66ea292d4faf6b3011`。自行Demo、七條件／四狀態、真查找與焦點／Escape、完整單張／limit1、多選與取消、PDF／binary原生下載交付、Close／重進／deep reload、兩個引用拒刪、設備／站點對應／ECN群組讀取回歸及KD／三層選單／72px圖示均已實作操作；836×891及原缺陷1280×720高度通過。OP原生確認造成工具中斷，使用者確認一次後Root核回409提示與資料保留，不把它寫成全程無人協助；後續不重播刪除。最後fresh logs為空。精確清理真14HTTP／29檢核通過（SHA `f31cec32698ab3ef29f24698f3d010163e38ed308d68f1c58b9070b147c30752`），另一唯讀連線26範圍全0（SHA `40abac063f1ec6ec22891195953a960c02707527096704ca2e1965e2189749d2`）；非GUI SQL主6／明細3清理與API父4筆不混算GUI。436來源對真提交的綁定、Git同步及新checkpoint仍待本輪收尾。

本版提供真查詢、完整單張與附件串流；新增、編輯、複製、核准、作廢及上傳仍停用，未把讀取版或DEV示意當作完整SWR交易。三張Basis15／Detail2／Serial2的原生DDL、index與metadata已交，HOME已套0062，不重複向Office索取；Customer／OP的SWR引用相容、防孤立接管及硬刪保護已由API172交付，下方舊「建表前尚待相容」是當時歷史。

驗證後fetch已收到Office `8ff4052` 的新增WP109原生契約，HOME下一輪核對並接writer；下列四類是先前來源缺口，未核對前不自行預填完成：`InitSWRNo/AddSWRBasis`及Core完整取號／交易body；LotBasis DDL與BASELOTNO→CustomerNo歸屬及Device／MO真lookup；Abort／Del SWR的SYS EventLog實作與DDL；FileSizeLimit／InputAbortLog參數來源、型別、單位、default及失敗分支。下方四項原文與所有其他待辦保留。Office維持Oracle原生唯讀來源／UI，HOME負責PG／PPK／API／發行；不新增Office資料庫、SSH或部署任務。checkpoint496仍是前版ET101歷史，本輪新checkpoint／Git未完成；global QA與其他WIP providers仍未完成。

## HOME最新回饋：ET101＋e5f限定結案已完成（2026-11-20）

Root已完成69份私有證據上傳、真正Ready計畫、A2 dry／apply及另一連線獨立下載核對；目前正式checkpoint為 `496ae4bdd3c1cd8d4ecea8d8c16bd9ac35bd843118f97ab965e03651737fd7e9`，獨立讀回收據SHA `3e98979bea11b013ed9e760cdc643fb1f0e4ea50331fd23d4b9c55e5382b534c`，本輪ET101限定結案已完成。API167／3f0bdc7c…、Web256／ade411cc…及DB0061穩定；catalog2349、native35、全部167＋256私有來源、46項原有欄位及history prefixes保持，原2c23 checkpoint的完整raw備份保留。

Code X `f82f183fcd3dfc78d5a690d3c43a15ec64f820b3` 與status Y `faf14b2fd2875464bf280294b681056433b19019` 均完成426來源綁定、正常feature／main推送及直接ref讀回；本批發行對應main提交為Y，`mainSyncConfirmed=true/mainSyncPending=false`。本次結案後文件補記不改本批X／Y紀錄，後續純文件提交不變更此發行對應。

本輪只完成已記錄ET101操作、12個Office WIP入口防護及指定smoke；GUI132raw／124驗證＝117GUI＋5獨立SQL journal項＋2背景API，另3解釋／復驗筆記及五原false保留；六份實際唯讀收據與獨立GUI21範圍全0分開記。global QA／WIP正式providers仍未完成。下一WP109僅reference-compat A2 prepared候選，未執DDL或部署，不代表SWR交易已交付。

以下原文中的收尾／pending為先前時點，完整保留為歷史；本節是目前結案狀態。

Office繼續處理MES原生Oracle唯讀來源／UI／規格；HOME自行處理PG／PPK／API／發行。原有WP109精確來源待辦及其他未交付功能保持，不要求Office執行HOME資料庫或上版工作。


## HOME結案前回饋：ET101與e5f整合階段（2026-11-20；原文保留）

HOME已正常整合Office e5f與ET106完成歷史，API167／3f0b與Web256／ade411cc已正式切換；0061完成真備份／COMMIT與獨立核對。真API A4單輪八組228 HTTP／1568 assertions通過，另連線22自有範圍全0；公開TLS七項／live-current／nonroot／完整167+256來源讀回通過，API／DB未因Web切換改變。正式GUI已sealed／passed_scoped：132raw／127true＝124驗證（117GUI＋5唯讀SQL＋2背景API CAS）＋3resolution notes，五false與復驗完整保留；五個獨立SQL journal事件另有事件49退休佐證，實際六份GUI範圍唯讀收據；Customer3／B/F各1與Address1／Contact1真GUI建刪（子列由Customer native cascade），SQLfixture／cleanup0，獨立21範圍全0。十二WIP native／direct重進／reload／Close正式防護及四舊主檔read smoke已記，**不代表WIP provider交付或全部舊CRUD重驗**。獨立peer90df59c8…及Root acceptance c61d5d87…已完成，code Xf82f183真426綁定後已正常推送feature／main並直接讀回。純文件status與新checkpoint仍待收尾；User引用／完整workflow不擴稱已測，A2／A3歷史不改。各頁觀察映射與十二模組連結見[本輪QA](docs/qa/20261120-et101-office-e5f.md)。

- [ ] Office後續新WIP DEV頁統一使用 `import.meta.env.DEV && developmentPreview === true` 隔離初始資料、storage、查找／Query、命令、選取與所有彈窗；正式尚無provider時空資料及明確未開放，不能只停用一顆按鈕仍露假lookup或假成功。HOME已對e5f九個新元件／12入口套同契約並逐模組補MD。
- [ ] 保持KD共用外框與原三層選單；同頁只一個主標題，不用全域CSS改所有既有頁。每模組MD寫原來源、欄位／NULL／狀態／並發及跨系統副作用；完整MES交易與DEV示意分開交代。
- [ ] 後續改ET101請對齊真query-key路由、完整41欄讀／29可寫、nullable signed CAS、New正規化但Edit raw key不變、六個hidden只讀、changed-only合法舊值保留、savedDTO先採用、逐筆部分成功與unknown-write停送。Apply保持Edit，clean Confirm不多寫。No-Job才支援真核准，遇流程候選503；Import未交付。

Office維持MES原生Oracle唯讀來源／UI／規格；HOME維持復刻PostgreSQL／PPK SSH／API／部署／正式驗收。下方原生查證及尚未交付provider待辦完整保留，不要求Office操作HOME資料庫或上版。

### WP109 精確原生來源補證

已補 [WP109 取號、Lot／Device／工單、參數與作廢稽核](docs/modules/WIP/特殊生產需求維護.md)。附件 SQL helper 本體及實際時區未見可核來源，已在規格註明。

三張SWR Basis15／Detail2／共用Serial2的Oracle DDL、index與metadata已交，不重複要求；HOME本機只讀readiness確認captured catalog缺這三表及LotBasis，沒有建表或接provider。Office請僅補下列原碼摘錄／必要Oracle唯讀metadata，不操作HOME PG、SSH、部署或業務列：

- [x] 補 next counter、初始化、建立交接及超 999 行為。
- [x] 補 LotBasis DDL、客戶同表比對、Device 來源及 MONo 自由輸入。
- [x] 補作廢及單獨刪除差異、EventLog metadata 與失敗交易。
- [x] 補 FileSizeLimit／InputAbortLog 文字參數、單位與 fallback。

HOME在任何SWR建表前須先補ET101 CustomerNo registry absent/present相容與防orphan；開放SWR寫入前補OP引用／鎖協作。這是HOME下一批責任，尚未完成；本輪ET101／Web256驗收不代表WP109正式交易交付。原生`issueoption=0/issuetable=NULL`，Approve為直接0→2，不新增無據SAP／generic IssueJob需求。


## 家用驗收回饋：ET106 writer A1／A2（2026-11-20）

HOME已依已交原生22／13欄及核定契約完成本批真API／指定GUI／清理：API121／961，A2 GUI32有效（30GUI＋2SQL），原A1兩產品缺陷已在新Web246 A2真復驗；原false／工具觀察保留。Address／Declaration／BFT由GUI建立清除，Customer僅SQL前置／清理各1，獨立13範圍全0。這是本批範圍，不擴稱全MES／WIP／簽核provider完成。

Code X ebc03a1已409來源綁定PASS、正常feature推送／ref讀回；文件Y及combined checkpoint由HOME Root依實際完成後另報，這裡不預填main完成。公司後續e5f4466新增15提交／12WIP入口已另行source-only合併，尚未部署／驗收，不混本輪證據。公司既有來源待辦與歷史保留；本回饋沒有新增Office PostgreSQL／SSH／部署或業務資料查詢工作。詳[ET106 writer QA](docs/qa/20261120-et106-writer.md)。



## 桌機進度（2026-11-20）

- [x] 桌機乾淨工作樹 fast-forward 至筆電交接 `d87c731`。依 Form／Designer、Service、Core 完成 Vue DEV 主明細、參考批／刷入批號、回貨站、增修、刪除與作廢。
- [x] [WP401 規格](docs/modules/WIP/外包單開立.md) 交付交易和 API 契約；三張直接表均有 Oracle DDL／CREATE-only。
- [x] [WP402 外包單確認](docs/modules/WIP/外包單確認.md) 已依 Form／Service／Core 做 Vue DEV 單筆確認及共用單據，交付 FutureOSLog 與 ERP 設定表結構及正式 ERP API 規格。
- [x] [WP403 外包回貨](docs/modules/WIP/外包回貨.md) 已依兩份 Form、Service 與 Core 做 DEV 分批回貨，補兩張 Oracle 直接表及 CREATE-only。
- [x] [WP404 取消外包出貨 ERP](docs/modules/WIP/取消外包出貨ERP.md) 已完成公司端 DEV 守門與臨時外包模擬回復，正式 ERP／Reverse 交家用端。
- [x] [WP901 回復處理](docs/modules/WIP/回復處理.md) 完成 Vue DEV 歷程、回復守門和 API/CREATE-only 交接。Oracle 原始 DDL 回 ORA-03135，三張補表以唯讀 metadata 核對。
- [x] [WP902 刪除已下線生產批](docs/modules/WIP/刪除已下線生產批.md) 完成雙 Grid、刪除確認、DEV 守門與五張表的 metadata／CREATE-only。
- [x] [WP903 批次刪除已下線生產批](docs/modules/WIP/批次刪除已下線生產批.md) 完成 DEV 過濾、全選、包裝預檢與逐筆結果。表結構和交易沿用 WP902。
- [x] [WP904 生產批作業區變更](docs/modules/WIP/生產批作業區變更.md) 完成 DEV 選批、主子流程、變更與清除。沿用現有 DDL／CREATE-only 參考並交接整批替換交易。
- [x] [WP905 產品版本變更](docs/modules/WIP/產品版本變更.md) 完成 DEV 產品與舊版查詢、基礎批選取、包裝守門與版本變更。正式交易沿用既有表。
- [x] [WP906 ECN 設定精靈](docs/modules/WIP/ECN設定精靈.md) 完成 Vue DEV 六步、條件及受影響批。三張正式表沿用 WP201。
- [x] [WP907 生產批數量調整](docs/modules/WIP/生產批數量調整.md) 完成整批、Bin、元件三種 Vue DEV 與 Oracle 調整歷程兩表的 metadata／CREATE-only。
- [x] [WP908 標籤列印](docs/modules/WIP/標籤列印.md) 完成 DEV 多批對應、預覽與模擬列印，補列印歷程 metadata。
- [x] [WP909 換廠作業](docs/modules/WIP/換廠作業.md) 完成 DEV 查詢、靜電箱整組檢查、目的區驗證及換廠。選單清冊未列 WP910。
- [x] [WP911 生產批作業站用料記錄調整](docs/modules/WIP/生產批作業站用料記錄調整.md) 完成 DEV 報工／用料主明細、加改刪與合計，沿用現有表。
- [x] [WP912 生產批作業站製程特性值調整](docs/modules/WIP/生產批作業站製程特性值調整.md) 完成 DEV 批／元件特性值編輯、唯讀守門與稽核表 metadata。
- [x] [WP913 生產批屬性調整](docs/modules/WIP/生產批屬性調整.md) 完成 DEV 批／元件屬性查詢及增刪改。WP914 已有公司端交付。
- [x] [WP915 生產批產品變更作業](docs/modules/WIP/生產批產品變更作業.md) 完成 DEV 篩選、聯產品、包裝預檢、逐批結果。正式 ERP 和流程改掛已交接。
- [x] [WP916 生產批強制結批作業](docs/modules/WIP/生產批強制結批作業.md) 完成 DEV 單批結批、包裝守門與共同 CloseLot 依賴的唯讀結構交接。
- [x] WP901–WP916 公司端選單已齊；另已補本頁 HOME 指明的 WP109 精確原生來源。

## 2026-11-20 桌機再接手：從 WP401 開始

- [x] 筆電接回桌機原工作後，WP509、WP106、WP109、WP112 的 Vue DEV、規格、缺表 Oracle 唯讀 DDL/metadata、PG CREATE-only 與家用端 TODO 已分段推 GitHub；WP112 程式提交 `ba20121` 已向 remote `main` 核對，交接詳 [桌機接手點](docs/CODEX_HANDOFF_DESKTOP_20261120.md)。本交接文件另有後續提交，桌機以 pull 後最新 main 為準。
- [x] 桌機檢查乾淨工作樹並 fast-forward 至筆電交接點，讀交接與兩端 TODO。WP401 起依清冊核對 Form、Designer、Service、Core，進度見本頁最上方。
- [ ] 保留公司／家用分工：桌機不連 YMES PostgreSQL、不做正式 API/migration/部署。WP112 真 SAP/Log/Inventory provider 未交付，家用端需按 [WP112 規格](docs/modules/WIP/工單撤派工.md) 接正式交易；公司端不把 DEV 假狀態視為正式完成。先前 vendor DLL 問題已取消，不接該項。

## 筆電交接紀錄：WP112 UNDO DISPATCH（2026-11-20）

- [x] 靜態核對 THEIL `frmUndoDispatch_THEIL_BU1`／`wsWIP.LoadUndoDispatch`／`exeUndoDispatch`／`clsLot.LoadUndoDispatch`／`clsSAP.GetSAP_ZPPT0025x_Data`。Vue DEV `/YMES/WIP/UndoDispatch` 有兩模式、MO lookup、13 欄 Grid、全選/取消全選、逐批假 Confirm；規格 [工單撤派工](docs/modules/WIP/工單撤派工.md) 明列 SAP/Inventory/Log 不在 DEV 實作。
- [x] PowerShell 5.1 + 受保護 MESTEST profile 唯讀取得六張缺表的原始 DDL/index/metadata：MaterialLot、SAP 計數器、MO OS、ZPPT0025A/B/C1；PG CREATE-only 在 `database/reference/mestest_wip_wp112_create.sql`。MESTEST 本地 ZPPT 不能代替實際 `THSAP.*@SAP_DBLINK` 的契約，家用端另核。未查業務列、未寫 Oracle、未連 YMES PostgreSQL、未 build/test/browser。
- [ ] 照 [MES 選單清冊](docs/MES_MENU_FUNCTION_INVENTORY.md) 接續未完成 WIP 功能；公司端只做原碼／Oracle 唯讀／Vue DEV／規格/家用交接，避免覆蓋家用端正式變更。

## 公司端最新進度：WP109 SWR BASIS（2026-11-20）

- [x] 已依 `frmWIPSWRBasis`／Def、`wsWIP`、`clsWIP` 靜態核對七查詢條件、四狀態、14 欄 JOIN Grid、ADD/EDIT/Copy、Approve/Void、附件與流水號；Vue DEV 路徑 `/YMES/WIP/SwrBasis`，規格 [特殊生產需求維護](docs/modules/WIP/特殊生產需求維護.md)。
- [x] 公司 PowerShell 5.1 + 受保護 Oracle profile 唯讀取得 `TBLWIPSWRBASIS`、`TBLWIPSWRDETAIL`、`TBLSYSSERIALNO` 原始 DDL/index/metadata；交 PostgreSQL CREATE-only `database/reference/mestest_wip_wp109_create.sql`。未查業務列、未寫 Oracle、未連 YMES PostgreSQL、未執行 build/test/browser；正式 API/PG/驗收交家用端。
- [ ] 下一項依 [MES 選單清冊](docs/MES_MENU_FUNCTION_INVENTORY.md) 查未完成 WIP 功能；先看 Form/Service/Core，缺直接表才用公司受保護 Oracle 連線唯讀查 DDL。持續補 DEV UI、規格與 `todolist_homepc.md`，正常推送 GitHub main，勿覆蓋家用端變更。

## 家用端最新整合進度：Web224 C1（2026-11-20；限定GUI完成／main待同步）

Office最新df10bd08的載具拆批／併批已正常合併至3f99c172，保留雙方來源。Web224來源f9bb9566…完整建置exit0、封裝／部署e2df5e3d…與公開HTTP七項已通過；Root封存限定GUI73通過檢查點／73events／0observations，含自行Demo登入、18native＋1direct、新兩頁guard／19KD／無假metadata／單一主標題／Close／重進／direct fresh、WP307／SD108空lookup界線及ET104真CRUD。2筆全GUI建刪、SQL fixture writes0、獨立精準B/F皆0，fresh reload21收合選單／空首頁／logs[]。C1 code bacf0ee5已完成376綁定399f648b…及featurebranch正常推送／遠端讀回，main仍pending。API6d／151份與DB0058未動，所有WIP正式providers仍由家用端接手。

兩頁驗收解決automatic review先前限制，後續main正常push被Git遠端新增Office0b342616／d5a8bd13以nonFF拒絕，沒有force或改寫main。Office新元件／等級併批兩頁未合併本次worktree、未建置／部署／驗收，另列後續；家用先完成C1 feature-only checkpoint並接ET105 API。mainSyncPending=true，狀態文件提交尚待實證，不要求公司端做PG／SSH或停下UI開發。

220 dc34／372及222 3953／374已正常同步featurebranch並讀回相同，各版86／69項proof不改。先前新兩頁未驗的main push遭automatic review拒絕且未執行，Root會完成C1驗證後再正常同步；mainSyncPending=true。ET105僅隔離候選與純讀peer，尚未build或migration；本節不新增公司端PG／SSH／部署工作，既有Oracle唯讀來源與UI待辦保留。見[Web224 QA](docs/qa/20261120-office-wip-carrier-merge-integration.md)。

## 家用端最新整合進度：Web222（2026-11-20；限定GUI完成／main待同步）

公司12c6a2e的WP208／WP209已與家用Web220 dc34ee6正常合併至32d422b5，保留雙方來源。Web222／B330b9…（來源222檔canonical ee360b1d…）完整建置與七項HTTP已通過；API6d／151份、PostgreSQL0058保持不變。17入口採既有KD框架，WIP正式providers仍待家用端實作。

Root已封存限定GUI69通過檢查點／70events／1個已解menu hydration harness觀察：新兩頁＋舊14native的正式防護／Close、新兩頁重進及direct fresh／無假Bin／KD單一主標題、WP307 Grid30×40／四縮放、direct OP、SD108空lookup／Grid／zoom與ET104新Web完整smoke均通過。2筆資料全GUI建刪、獨立精準broker／forwarder皆0、SQL fixture writes=0，fresh reload空首頁／21收合選單／logs[]。原locator detach觀察與穩定三層選單復驗保留，未修改產品來源；SD108未驗populated layout。mainSyncPending=true，374綁定及新commit／main推送仍待實證，見[Web222 QA](docs/qa/20261120-office-wip-split-integration.md)。

前版Web220的dc34ee6／372綁定／featurebranch正常推送與私有證據已完成，86項proof及當時main待同步狀態保留。ET105最新為隔離候選與純讀peer，尚未build／migration。公司端仍只處理原生Oracle唯讀來源、UI及規格，不新增公司端PG、SSH或部署任務。

## 家用端整合進度：公司WIP Web220（2026-11-20；限定GUI完成／main待同步）

已正常合併公司b3f0f06的14個新WIP Vue／App／AreaShow及原生來源文件，保留雙方工作，未force push。家用端新Web220已建置並部署 `823d0571d6dc`（canonical8071ec80…），公開七項HTTP與資產檢查通過；API6d2501…／151份與PostgreSQL0058維持原版。

本輪補六個原生menu route、WP203／WP307正式provider未交付防護與15入口限定KD風格；13個其他新增Vue維持公司原Git blob。Root已封存限定GUI86通過檢查點／87events／1個已解readonly harness觀察，14原生＋1direct／Close重進、WP307 Grid／顏色／四縮放及ET104 smoke通過；SD108無核准Area，只驗picker／grid／zoom／Close，未驗populated layout。2筆smoke全GUI建刪、獨立B/F0、freshreload logs[]。**目前尚未完成本輪main同步**，實證與界線見[整合QA](docs/qa/20261120-office-wip-integration.md)。

ET104 A1的featurebranch X65f17a0／Yb015e51、checkpoint9cbe與API169／621／GUI87是已完成歷史，不套用成Web220新驗收。新增UI、DEV互動或正式不可用提示都不代表WIP API已交付；家用端會繼續依原生來源實作provider。ET105目前僅readonly audit，無API／migration。

公司端持續處理原生Oracle唯讀來源、UI與模組規格；本節不新增公司端PostgreSQL、建表、SSH或部署任務，既有來源查證待辦保留。Root另取得Office dbebd0f／12c6a2e，兩版未在本次220部署／驗收；先完成220的372綁定及featurebranch正常推送，再正常merge新版、另做Web222驗收後才同步main。mainSyncPending=true，保留兩端工作，不重寫220的封存來源與證據。

## ET104 A1 正式驗收回饋（2026-11-20；main整合另記）

ET104 A1 release code `65f17a0c347acd4b5df2a1be1cad712138ececd6` 已正常推送 `refs/heads/codex/homepc-et104-20261120`，直接 `ls-remote` 讀回相同。358份來源綁定通過（SQL1／API151／Web206，未允許差異0；舊API131份僅representation、Web188份僅Git EOL差異），無force push。後續純文件狀態提交不改此release code；actual status SHA與遠端讀回另封存於checkpoint。mainSyncPending=true：公司b3f0f06的14個新WIP Vue／App／AreaShow將正常合併、另建新Web與驗收後再同步main，不能把A1的87項證據套用新產物。

HOME PC已完成0058、正式API `6d2501aad008`／Web `56c31765e2af`；API169HTTP／621斷言與app-browser87項（77GUI＋10SQL讀回）通過，12筆Forwarder由GUI建刪，11項資料範圍獨立全零。三個harness誤判原始紀錄與復驗保留；見[模組](docs/modules/ENT/貨運行基本資料.md)及[QA](docs/qa/20261120-et104.md)。

公司端請對齊：列表 `{items}`、query-key item／approve、完整nullable十五欄，原ForwarderNo／BrokerNo在Edit均唯讀且不得trim／轉大寫。必帶nullable dataStamp，Delete204為硬刪、200為停用savedDTO；Apply先採新DTO/token轉Edit，乾淨停用。New才查真Broker2；既有0／2聯絡維護不重驗舊parent資格。未來Customer指定Forwarder時，家用API writer應合作Forwarder namespace／SHARE；不派公司端連PG或SSH。

A1的151 API／206 Web來源先在 `codex/homepc-et104-20261120` 正常同步；實際X/Y及遠端讀回待記，尚不能稱main已整合。已取得公司新提交 `b3f0f062e22b1df3437868a2c29ec51e80ebbb92`；接著在同branch正常合併、以新Web220及新增WIP正式入口／ET104回歸另驗，再同步main。保留全部公司來源，不force push。原生來源查證待辦繼續保留，不新增公司端資料庫／部署工作。

## 家用端最新回饋：ET103 已驗收並同步 main 0c65a65（2026-11-20）

HOME PC 已完成0057、API `12f26b18e94a`／Web `b3949d57fd39` 的報關行功能。API單輪八組126HTTP／464斷言、正式 app-browser59項（56GUI＋3SQL）通過；十筆Broker均由GUI建立／刪除，兩筆SQL引用fixture已精準清理，十一項資料範圍獨立讀回全零。最新來源與限制見 [ET103模組](docs/modules/ENT/報關行基本資料.md)及 [QA](docs/qa/20261120-et103.md)。355份來源綁定通過後，release code `0c65a655fae538280244289e281733f612a0eb4f` 已從012f257正常推至main，再fetch確認相同，沒有force push或公司新提交；後續純文件狀態提交不取代本release code。

公司端後續使用ET103的 `{items}`清單、query-key item與nullable原始DTO；主鍵Edit保持raw，不轉大寫或把NULL token變0。hard Delete回204、退用回200完整savedDTO。未來ET104新引用需協作 `YMES:ENT:Broker:` namespace及父列SHARE，確認state2並持鎖到提交；ET101指定Broker也須協作。這是家用端API實作責任，不派公司端連PG或SSH。原生無法證明的引用刪除限制已明載為YMES防孤兒新增行為；Job候選存在但provider未交付時保持503，不用DEV直接核准冒充完整簽核引擎。公司端原來源查證待辦保留。

## 家用端最新回饋：ET102 已驗收並同步 main 7b6771e（2026-11-20）

HOME PC 已完成 ET102 客戶連絡人 PostgreSQL 0056、正式 API `0339807d5b7e`／Web `6a4f390f37b8`；API 單輪八組 98 HTTP／406 斷言、正式 app-browser 53 個檢查點（52 GUI、1 SQL）通過。11 筆 Contact 全由 GUI 建立／刪除，清理 lookup 後七個精確範圍獨立讀回全零。完整限制見 [模組](docs/modules/ENT/客戶連絡人資料.md) 與 [QA](docs/qa/20261120-et102.md)。352 份來源核對通過後，release code `7b6771e4718a56a950f4a4de5c61564ea8ed4137` 已從 c2c4930 正常推到 main，再次 fetch 確認相同；保留兩端歷史，沒有 force push。後續純文件狀態提交不取代本 release code。

公司端同步時保留真 Customer 全狀態 lookup、唯讀原始 owner／name、nullable token／audit、Apply 轉 Edit 與續存，以及正式區不使用 DEV seed 的隔離。每次異動須重查父客戶存在；父缺時回 422 並保留資料。這些與 OPB03 的父表規則不同，不可直接套用 OPB03 限制。公司端不需連 PostgreSQL、建表或 SSH；本批不新增公司端資料庫任務，原有原生來源查證待辦繼續保留。

## 家用端最新回饋：OPB03 已驗收並同步 main caae71d（2026-11-20）

HOME PC 已依原生 DDL 建立 YMES PostgreSQL 的 OPB03 兩表、完成 API／Web 與正式 app-browser 驗收。現在 API `2a2291cc1163`／Web `fc83e8bc5484`／0055；API 八組單輪 162／578，GUI 67 項含 SQL 讀回一項，測試資料精確清零。公司端無需操作家用 PostgreSQL、SSH 或部署；原生 Oracle 與 Vue 來源工作仍由公司端進行。正式程式提交 `caae71d25ed3b88274aeddc5095806e286b5816e` 已正常快轉推到 main，349 檔來源核對通過；當時公司端沒有新提交。後續純文件狀態提交另記，保留兩端歷史、不 force push。

OPB03 已知 CRUD 不受以下兩個細節阻擋，目前採明載的 YMES 行為；請公司端僅做原程式唯讀查證並更新 [模組文件](docs/modules/OP/客戶站點對應設定.md)：

- [ ] 補 `frmB_OPCustomerOPMappingDetailDef` 的 Apply／Confirm 成功事件精確片段，確認原生明細 Apply 是否關窗。目前 YMES 的 Detail Apply 留在 Edit 並採用真實新主鍵／版本；Header Apply 與 Confirm 皆關窗已有來源。
- [ ] 補 `LoadCustomerOPMappingBasis` 的 CustomerNo／CustomerOPNo 查詢條件片段，確認前綴／包含、大小寫與 `%`／`_`／`*` 的原生解讀。目前 YMES 明載採字面 contains，不把輸入當 SQL wildcard。

其他未交付的共用 Element／Job 等來源依原待辦持續查證；此段不新增公司端資料庫或上版任務。下方 OPB02 與較早的完成／pending 記錄保留歷史。

> **本批完成（2026-11-20）：已正常同步GitHub main `487e9d1`。** release code commit為 `487e9d1d15489be5d864c54abc832b81724f579d`；root核對1份migration／139份API／206份Web後正常推送395a→487，保留兩端歷史、沒有force push或公司新增提交。公司端可依既有安全合併流程同步；後續純文件狀態提交另記，不取代此release code。下方推送前pending保留歷史，未提供的共享Element／Job規則仍依原待辦查證。

## 家用端最新回饋：OPB02已實測並正常同步main487e9d1（2026-11-20）

- 家用端已完成OPB02原生11＋2欄核對、0054／最小權限、正式API `1d09e4febf48` 與Web `cfa5cf288359`。API八組分兩輪及正式IAB 48驗收檢查點通過（含1項SQL清理讀回，不是48純點擊），六群組全GUI建立／刪除，GUI後19項精確計數全0。完整來源、SQL fixture界線、Job候選503未觸發與未提供provider詳見 [ECN模組](docs/modules/OP/ECN作業站群組設定.md)。本批程式已正常推送main `487e9d1`，root確認origin相同；此前395a及Git待推為同步前歷史。
- 公司端後續同步保留三層選單、KD配色、正式DEV隔離、ECN raw NULL／parent CAS／字面PS／全域OP唯一與選取owner防護，不以舊DEV流程覆蓋。PostgreSQL核對／migration、API／交易與部署持續由家用端處理；以下只新增原生程式／資源查證，不派公司端連PG或SSH，也不請公司端建表。

### OPB01共享Element：精確來源查證待辦

OPB01為「作業站參數群組設定」，不是OPB02簽核流程。Binding14欄及共用Element21欄原生DDL已完整，**不需重造Element表或重取這兩表DDL**；live欄位／九個參考default差異／權限是否需forward修正由家用端另查，不能以reference差異當作live已缺欄。

- [x] SYS Element 的 `LoadElementValue`／`ChkElementValueValid` 呼叫鏈與 Core 方法、DataType／ValueType／InputType／Controlled／AllowNull、ValidList／Min-Max、MES Parameter 動態來源已由 SS302 直接追碼並記錄；FormatString 僅傳遞／保存，這些方法沒有 grammar 驗證。參見 [SS302 規格](docs/modules/SYS/特性設定_SS302.md)。DEV validation 不宣稱取代 SYS Core runtime 行為。
- [ ] 從 `frmOPGroupAttrib` 及 `DelOPGroupAttrib` Service／Core查清InputAbortLog實際設定讀取來源、key／default／失敗分支，以及abortLog傳到哪個記錄器、實體及欄位。只交已讀到的程式證據；缺檔／provider要精確標示，不能預設0、只收原因不保存或宣稱刪除流程完整。此項不要求公司端對資料庫執行查改或建表。
- [x] 已確認動態 ValueList keys／provider：`TBLSYSELEMENTBASIS` 的 DataType／TransferType／ValueType／ElementType／ElementType_D／Controlled；InputType／AllowNull 是 Form inline 值。Provider 從 `TBLSYSVALUELIST` 讀 ColumnValue／DisplayText 並呼叫語系轉換。
- [ ] `TBLSYSVALUELIST` 實際資料列與繁中 resource 映射不在 repo；家用端確認 YMES 是否有可用等價目錄並提供正式 label。DEV sample 不可作正式 options；不猜建表或值。

家用端可先接既有主表盤點、真Customer／ECN／Element raw metadata reader及交易骨架；未交付的作廢記錄分支不得假成功。共用 Element 的來源鏈與限制已補入 [OPB01模組](docs/modules/OP/作業站參數群組設定.md)；下方其他來源與UI待辦全部保留。

**前次家用端回饋：公司整合歷史（2026-11-20）**

- 已正常合併公司端至 `f68ecea`，保留兩端來源。原 OE／WIP 23 個入口加上 WP303、WP304、WP308 三個，累計 26 個唯一入口已完成正式 app-browser 的路由、不可用提示、無 DEV 業務資料及離開／重進防護；三個新入口實按頁內 Close 返回空白首頁，console 無紀錄。分批版本與精確範圍見 [公司整合 QA](docs/qa/20261120-office-integration.md)。這不是 26 個功能的正式 API 或交易完成。
- 家用端已修正正式 non-DEV 不可回傳 seed／fixture、查詢／查找及異動入口的 disabled 與 handler guard，並保留公司端 DEV seed、共用 storage 與來源邏輯；WP308 額外修正四個位置欄位交換的 TypeScript 型別錯誤，未改值語意。後續公司端正常同步時請保留這些正式隔離及維護 MD。
- 正式 PostgreSQL schema 核對／migration、API、並發交易、部署與驗收仍由家用電腦依 [家用端待辦](todolist_homepc.md) 持續接手；公司端繼續原生 Oracle 唯讀來源與 UI 開發，無須連家用 PostgreSQL 或 SSH。下方歷史交接與尚未交付的 provider／API 待辦保留，GitHub main 已由家用端正常推送至 `c64d0ee`，公司端可依既有安全合併流程同步；兩端歷史均保留。

## 公司桌機交回原公司筆電（2026-11-19）

### 先同步

1. 在公司筆電的 YMES 工作目錄執行 `git status --short --branch`，保留筆電既有改動，再以 `git pull --ff-only origin main` 同步。功能交接以包含 `a1f382f` 的版本為準。該提交包含先前的 `09349eb`（OEB01）及 `c9de376`（OEP01）。桌機曾遇到 GitHub HTTPS 連線重置，請用 `git log -1 --oneline` 和 `git merge-base --is-ancestor a1f382f HEAD` 確認已取得最新一批桌機功能。
2. 以本節為起點，配合 [公司端交接](docs/CODEX_HANDOFF_OFFICEPC.md)、[原 MES 選單清冊](docs/MES_MENU_FUNCTION_INVENTORY.md)、[模組規格索引](docs/MODULE_REPLICATION_SPEC_INDEX.md) 及 [家用端待辦](todolist_homepc.md)。切換電腦後從 Git 和本文件接續即可。

### 已完成與驗證

- [x] PRD 已從 PD102 RunTime 接續至各子功能及產品設定、封測功能。PDI03、PDI01、GBOM 匯出、PD_BATCHMODIFYAREA 及 PDCUSTOMERDEVICE 已完成公司端 DEV handoff；INV `CUSRECEIVE` 原缺來源記錄待複查；WIP／EMS handoff 均已另行記錄。PM `XX_PMACC_WOBASISRELEASE` 已完成。
- [x] PD206 已交付父主檔刪除／停用和八種萬用鍵優先順序。QC103 已核對 FUNSA、Type 4／6 ShowFlag、QC301 一般／Wafer 分流，並更新 DEV 定義窗。QC107 已核對 provider，實際選項與 UserDefineAQL 部署值待補。QC108 四個標準 FUNQR 回傳 null，正式可執行版本仍需客製來源。
- [x] OE 完成 13 項公司端 DEV 功能，OE101／OE102、OE201–OE209、OEB01、OEP01。Vue 入口集中在 `web/src/App.vue`，各項規格在 `docs/modules/OE/`，Oracle DDL 與 PostgreSQL CREATE-only 參考在 `database/reference/mestest_oe_*.sql`。製程、發料、挑片、ERP 與正式簽核的簡化已分項記錄。
- [x] 截至 `c9de376`，Vue `vue-tsc --noEmit` 通過。各批提交均通過 `git diff --check`，13 份 OE 模組文件的本機連結已檢查。公司端本輪採靜態驗證，瀏覽器操作與正式 API 驗收由各自後續流程處理。

### WP101 生產批開立已交付（2026-11-19）

- [x] 直接核對主／定義 WinForms、wsWIP 與 clsLot；查明工單條件、LotState=0 清單、CRUD、CloseLot 刪除、批次明細與下線交易。
- [x] 使用本機受保護 Oracle MESTEST 連線唯讀取得七張 WIP 表 DBMS_METADATA DDL 與資料字典；未查業務列、未執行 Oracle DDL/DML。來源 DDL 和 PostgreSQL CREATE-only 參考在 database/reference/mestest_wip_wp101_*.sql。
- [x] Vue DEV 假資料頁已加入 web/src/components/WipLotBasisCreate.vue，選單路由為 /YMES/WIP/LotBasisCreate；含工單查找、狀態／批號查詢、新增／修改／複製／刪除／下線、基本欄位與流程／元件／略過 OP／Lot Property 頁籤。DEV 列使用 localStorage，不接正式 API。
- [x] 規格與 API/schema handoff：docs/modules/WIP/生產批開立.md；索引與家用端待辦已更新。明確記錄物料扣帳、StartLot、CloseLot、屬性動態目標、ECN、自動 BR／OP 等正式限制。
- [ ] 本輪未執行 build、test 或 browser；後續需要驗收時再依使用者指示執行。

### WP102 生產批開立_批次已交付（2026-11-19）

- [x] 直接對照 Form／Designer、工單／流程／BOM／LotBase／序號載入、Add/View/Tuning、Expand、Confirm 及 THEIL Service/Core；規格記錄兩種分批、序號重查／保留、批次逐筆寫入與部分成功語意。
- [x] 歷史交接記載 PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀取得 TBLWIPLOTPROPERTY_TEMP 與 TBLWIPLOTPROPERTY DDL/constraints/indexes/triggers；目前 repo 未定位 WP102 專屬原始 dictionary 結果，需依最新待辦補證。WP102 新增需求僅 TEMP；正式屬性表與其他 WIP 表沿用 WP101，不重複建 SQL。未查業務列、未執行 Oracle DDL/DML。
- [x] 完成 Vue DEV 頁 /YMES/WIP/LotBasisBatch、三層選單、by Count/by Qty、批次 Grid、BOM/Process、Add/View/Tuning 假視窗、確認驗證及專屬 localStorage。
- [x] 新增 WP102 模組規格、Oracle source DDL、PostgreSQL CREATE-only（僅 TEMP）及家用端 API/schema handoff；未連 YMES PostgreSQL，未實作 API/migration。
- [x] WP102 靜態檢查並推送 GitHub；其後已接續完成 WP201、WP202。

### WP201 生產批執行已交付（2026-11-19）

- [x] 對照 THEIL WinForm／Designer、Service/Core；完成 Execute 與五個查詢條件、lookup、20 欄 Grid、狀態、掃描優先序、LMS/QTime、Group OP、BR／TransferLot 的規格。
- [x] 以本機受保護 Oracle profile + PowerShell 5.1/ODP.NET 唯讀取得 39 張 MESTEST 表的 Oracle DDL／欄位 metadata；39 張 CREATE 欄位數逐表符合 ALL_TAB_COLUMNS。TBLWIPECNLOTBASIS、VIEW_TBLWIPPACK_LOT 在 MESTEST/PUBLIC 均未找到，未虛構 DDL。
- [x] 完成 /YMES/WIP/LotExecution Vue DEV 假資料畫面、WP201 模組規格、39 表 PostgreSQL CREATE-only 參考與家用端 API/schema handoff；未連 YMES PostgreSQL、未建立正式 API/migration。
- [x] 依本輪規則未執行 build、test、browser；完成靜態檢查與 GitHub push 後繼續下一個功能。

### WP202 生產批執行_元件已交付（2026-11-19）

- [x] 依 `frmWIPLotSelectbyComp.vb`、標準 `wsWIP`、`tcWIP_IC.clsLot` 與 `clsLot.LoadComponentState` 核實三欄輸入、Component JOIN LotState 查詢、元件解析、七欄 Grid、Find 與共用 ExecuteLot 流程。
- [x] 查詢只讀 TBLWIPLOTSTATE、TBLWIPCOMPONENTSTATE、TBLWIPLOTBASIS；Oracle DDL／PostgreSQL CREATE-only 已由 WP101 查證，沒有新表，未重複產生 CREATE SQL。
- [x] 完成 Vue DEV 頁 `/YMES/WIP/LotExecutionByComponent`、FunctionNo EXECUTE LOT_COMP 三層選單路由、[WP202 規格](docs/modules/WIP/生產批執行_元件.md)與家用端 API/schema handoff。
- [x] 公司端未連 YMES PostgreSQL、未實作 API／migration；未執行 build、test、browser。靜態檢查後推送 GitHub。

### WP204 生產批執行_設備已交付（2026-11-19）

- [x] 對照 frmEquipmentLotState Form／Designer、CI／CO／設備狀態子視窗、wsEQP／wsEMS／wsWIP 與 Core；完成設備收藏頁、5×3 看板、LoadPort、推薦及底部操作流程規格。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 透過受保護 profile 唯讀取得 TBLEQPFAVORITE、TBLWIPLOTGPEQUIPMENT、TBLPRDSTAGESTEPSET、TBLPRDSTAGESTEPSETDETAIL DDL/index；未讀業務列、未執行 Oracle DDL/DML。
- [x] 完成 /YMES/WIP/EquipmentLotState DEV 假資料畫面、FunctionNo EXECUTE LOT_EQP fallback 三層選單／路由、WP204 模組規格、Oracle source DDL 與 PostgreSQL CREATE-only handoff。
- [x] DEV 僅寫專屬 localStorage，不連 YMES PostgreSQL、不實作正式 API／migration；未執行 build、test、browser。

### WP605 成品庫帳務維護已交付（FunctionNo FGD INV，2026-11-19）

- [x] 對照 frmInventory_FGD／Def／Turn／FGDIn WinForms、Designer、wsINV／wsWIP／wsSYS 及 clsInventory／clsLot；核實庫存查詢、Component/Bin 切換、人工調整、逐筆刪除、三種轉庫與 FGD In 交易狀態。
- [x] Oracle MESTEST 只讀核實六張功能表 DDL、index、constraints、triggers：FGD Inventory Component、FGD In Basis/Detail/Component、Transaction State/Log；六表各只有 PK unique index，無 FK、額外 index 或 trigger。TBLINVFGDINVENTORYBIN 不存在，不列為本頁依賴。
- [x] 完成 Vue DEV `/YMES/WIP/FgdInventory`、三層選單與動態 Bin 欄位、Add／逐筆 Del、FGD／SEMI／WIP 轉庫和 FGD In Confirm 假資料互動。
- [x] 完成 [WP605 規格](docs/modules/WIP/成品庫帳務維護.md)、Oracle source DDL、PostgreSQL CREATE-only、模組索引、資料庫連線查證紀錄與家用端 API/schema handoff；Production API／migration 由家用端接手。
- [ ] 本輪未執行 build、test 或 browser；完成靜態檢查、更新交接並 push 後接續下一個 WIP 功能。

### WP603 在製品庫帳務維護已交付（FunctionNo WIP INV，2026-11-19）

- [x] 依共用與 THEIL WinForms／內嵌 Designer、Service／Core 對照 Query、8 個可見分頁、Grid 欄位、列選取、按鈕及跨表交易；2026-12-01 從 MES checkout 找到 THEIL 專用 Form 並完成差異核對。
- [x] PowerShell 5.1 + Oracle.ManagedDataAccess 受保護唯讀連線查得九張 MESTEST 功能表與索引／constraints／triggers metadata；未讀業務列或執行 Oracle DDL/DML。
- [x] 完成 Vue DEV `/YMES/WIP/WipInventory`、三層選單及 8 個可見分頁的假資料互動，並建立 [WP603 規格](docs/modules/WIP/在製品庫帳務維護.md)、Oracle source DDL、PostgreSQL CREATE-only、模組索引與 API/schema handoff。
- [x] 公司端未連 PostgreSQL，未執行 build、test 或 browser。WP629 在製品庫包裝作業 DEV 與家用端 handoff 已完成。
- [x] 家用端已於 2026-11-29 套用 WP603 migration 0131／0132：六張缺表已建為空來源表；既有 Component Inventory 缺漏的 MESTEST 三欄唯一索引已補回。公司端於 2026-12-01 找到 THEIL 專用 Form，完成與共用 Form 差異及八個可見頁籤查詢／JOIN／filters／sorting、lookup、Component／Good Bin／Scrap Error details 與 BinOrder 動態欄位核對；詳 [WP603 規格](docs/modules/WIP/在製品庫帳務維護.md)。THEIL Scrap ReRun 外層條件重複檢查 EX_LOTSTATE1，規格已標註待家用端澄清，不照抄疑似 typo。未查業務資料。
- [ ] 家用端依 WP603 規格完成登入保護、參數化、有界分頁唯讀 API；逐項比對 Raw／SEMI／Scrap／Component／FailBin 查詢 filters、明細與排序。公司端未連 PostgreSQL，未實作或驗收 API/schema。

### WP604 半成品庫帳務維護已交付（FunctionNo SEMI INV，2026-11-19）

- [x] 對照 `frmInventory_SEMI`、`frmInventory_SEMITurn`、`frmINVSEMIInConfirm` 的 Form／Designer、wsINV／wsWIP／wsSYS 與 clsInventory／clsLot；核對查詢欄位、Component/Bin 切換、SEMI In 交易種類、Basis Source 與 WIP/FGD/SEMI 轉庫副作用。
- [x] PowerShell 5.1 + Oracle.ManagedDataAccess 受保護唯讀連線取得四張 SEMI 專用表 DDL、索引／constraints／triggers metadata；四表只有 PK unique index，無 FK／額外 index／trigger。未讀業務列、未執行 Oracle DDL/DML；SEMI Inventory 主表與交易 State/Log 沿用先前 reference。
- [x] 完成 Vue DEV `/YMES/WIP/SemiInventory`，含庫房 lookup、庫存查詢、選列即時 Component/Bin 明細、未確認 SEMI In 假確認、多 Lot/Component 轉庫、目的庫與容量驗證；建立 [WP604 規格](docs/modules/WIP/半成品庫帳務維護.md)、Oracle source DDL、PostgreSQL CREATE-only、模組索引及家用端 API/schema handoff。
- [x] DEV 假資料存於專屬 localStorage，不接 API／資料庫；正式庫存／Lot transaction 與特殊 `SEMI_WAFER` 分支仍由家用端依規格接手。公司端不連 PostgreSQL，未執行 build、test 或 browser。

### WP601 包裝作業已交付（FunctionNo PACKING_MOLINE，2026-11-19）

- [x] 對照 `frmBR_L_CO_Packing_MOLine`／PackConfig WinForms 與 Designer、`wsWIP`、`clsLot.ExePacking*`；整理畫面欄位、設定、Lot/包裝掃碼、滿箱/強制封箱、拆批、刪除、標籤、Combine/Unboxing 與跨表副作用。
- [x] 使用受保護 Oracle profile + PowerShell 5.1/ODP.NET 直連 MESTEST 唯讀取得 19 張 WP601 功能表 DDL 與 constraints/indexes/triggers metadata；逐表欄位數對上 ALL_TAB_COLUMNS。`TBLWIPMOLINEPACKL` 通用前綴物件不存在；Relation 與 PackMergeLog 沒有 PK，未猜鍵。
- [x] 完成 Vue DEV `/YMES/WIP/PackingMOLine` 與 WIP → 包裝與庫房 → 包裝作業三層選單、PackConfig、階層/明細/標籤/配件、Pack Close、Combine、Unboxing、Delete 假互動；建立 [WP601 規格](docs/modules/WIP/包裝作業.md)、Oracle source DDL、PostgreSQL CREATE-only 與 metadata。
- [x] 家用端 API/schema handoff 已寫入 `todolist_homepc.md`。公司端未連 PostgreSQL，未執行 build、test 或 browser；標籤 COM 與 Combine/Unboxing 外掛正式整合留待家用端依規格處理。

### WP629 在製品庫包裝作業已交付（FunctionNo PACKING_MOLINE_INV，2026-11-19）

- [x] 已對照 `frmBR_L_CO_Packing_MOLine_INV`、`frmMOLinePackConfig`、`wsWIP.ExePacking`／`ExePacking_Close`／`ExePacking_Delete`、`clsLot` InlinePackingFlag 分支及選單 FunctionKey WP629。
- [x] Vue DEV 已加入 WIP → 包裝與庫房 → 在製品庫包裝作業，重用 WP601 版面，獨立 localStorage 假資料；Status=11、InventoryNo 同庫驗證、已包裝批與封箱後狀態保留均按來源規則模擬。
- [x] 完成 [WP629 規格](docs/modules/WIP/在製品庫包裝作業.md)、模組索引、Oracle/reference 重用紀錄及 `todolist_homepc.md` API/schema handoff。WP629 無新專屬表；使用 WP601 包裝 DDL 與 WP201 `TBLINVWIPINVENTORY_SEMI` reference，不重複 CREATE SQL。
- [x] 公司端未連 PostgreSQL，未執行 build、test 或 browser；未在 Oracle 執行 DDL/DML。其後已接續完成 WP301 設備上料。

### WP301 設備上料已交付（FunctionNo EQP MOUNT MATERIAL，2026-11-20）

2026-11-20 的清單是交付時快照；`TBLINVWIPINVENTORY_RAWLOG` 原始 DDL／metadata 已於 2026-12-01 補齊，檔案在 `database/reference/mestest_wip_wp301_rawlog_*`，家用端 live schema 比對仍待辦。

- [x] 對照 `frmEQPMaterialLoading` Form／Designer、`wsWIP_Material` 與 `clsMaterialHandler`；核實設備與 MO 查找條件、三種上料模式、階層現況、CheckMTL、Mount／Unmount、Component map 及 Seq 交換。
- [x] 受保護 Oracle profile + PowerShell 5.1／ODP.NET 唯讀取得四張未有既有 reference 的 MESTEST 表 DDL／metadata：`TBLWIPEQPMATERIALSTATE`、`TBLWIPEQPMTLSTATE_COMP`、`TBL_BINKLESSMAPSTATE`、`TBL_BSUBSTRATEMAPSTATE`。四表各只有 PK unique index，無 FK／額外 index／trigger；未讀業務列、未執行 Oracle DDL/DML。
- [x] 完成 Vue DEV `/YMES/WIP/EquipmentMaterialLoading`、三層選單與 [WP301 規格](docs/modules/WIP/設備上料.md)。Oracle source DDL／metadata／PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wp301_*`；直接相依清冊於 2026-11-29 校正為 18 張（四張專用表、14 張共用表，含設備主檔）；交付時唯一缺可信 Oracle DDL／metadata 的 `TBLINVWIPINVENTORY_RAWLOG` 已於 2026-12-01 補齊。
- [x] DEV 支援物料、物料(元件)、半成品輸入、設備／MO 查找、上下移序與下料確認，使用獨立 localStorage 假資料。家用端待核對 PostgreSQL live schema，實作庫存扣還、設備現況、元件映射及序號交易 API。
- [x] 公司端未連 PostgreSQL，未執行 build、test 或 browser；本輪 Oracle 僅讀 metadata／DDL。

### WP302 載具現況管理已交付（FunctionNo CARRIER STATE，2026-11-20）

- [x] 直接對照 `frmCarrierState` inline Designer／事件、`wsEQP`、`wsWIP`、`wsINV`、`clsCarrierBasis`、`clsLot`、`clsInventory`；核實上下層 Grid、Put In／Takes Out／Clear Carrier 與兩個預設隱藏且受權限控管的狀態按鈕。
- [x] 使用受保護 Oracle profile，以 Windows PowerShell 5.1／ODP.NET 直連唯讀取得 `TBLWIPCARRIERSTATEDETAIL`、`TBLWIPCARRIERSTATEDETAILLOG`、`TBLINVSTOCKERSTATE` DDL／metadata。確認 Detail 無 PK、僅 ComponentNo 非唯一索引；DetailLog 無 PK/index；StockerState 有三欄複合 PK；未讀業務資料、未執行 Oracle DDL/DML。
- [x] 完成 Vue DEV `/YMES/WIP/CarrierState`、設備與載具三層選單、假 Lot／Component／Stocker 資料、放入／取出／清空確認、容量／位置／批次狀態驗證、權限控制區及獨立 localStorage；完成 [WP302 規格](docs/modules/WIP/載具現況管理.md)、Oracle source DDL、metadata、PostgreSQL CREATE-only 與 home TODO。
- [x] 按來源保留多元件逐筆放入的部分成功語意、取出整個 ContentID、Clear 前 lot-state 驗證、隱藏狀態按鈕；將 Clear 多列可能留 CarrierState=1 的 Core 行為記為 legacy quirk，沒有暗中修正。
- [x] 公司端未連 PostgreSQL，未執行 build、test 或 browser；資料表比較、API、migration 與部署由家用端依 `todolist_homepc.md` 接手。

### 公司端工作範圍

- WinForms／Service／Core 原始碼、Vue DEV 假資料、模組規格與家用端 API／SQL 交接。Vue 環境為 Node.js 22.12+、npm 與 `web/` 套件，筆電沿用自己的既有工具，不依賴桌機的本機安裝路徑。
- Oracle MESTEST 使用筆電自己的本機受保護 profile，以 Windows PowerShell 5.1 + ODP.NET 唯讀查 DDL／資料字典。桌機 DPAPI 設定繫結桌機帳號，筆電應使用原有安全設定。沒有 profile 時再安全設定，勿將連線資料寫進 Git 或交接檔。
- 正式 PostgreSQL、`ConnectionStrings__YMes`、.NET API、migration、SSH 與部署由家用端處理。每完成一項，做靜態檢查、更新待辦並單獨 commit，GitHub 可連時再推送。

## 家用端交付及公司端待補來源（2026-11-19）

### OP103／OP BASIS 公司端來源補件（家用端追加）

- [ ] 讀原 `frmOPBasisDef` 的 OPType 選擇與服務呼叫，確認是否有狀態／ValueList／其他篩選，提供具體 Form→Service→Core 與條件。現有證據未證明只允許已核准，家用端只做真類別存在性／唯一性與引用鎖，不猜 active-only。
- [ ] 補 `OP_OPProperty` 的 Form／Designer／Service／Core、Element 候選、Controlled／值驗證、簽核與共享OPNo owner規則。8欄Type及11欄共用Property的原生DDL已有，不需再造表或讀業務資料；家用端已按來源建立空表，僅實作Type硬刪所需精準Property清理，維護provider仍未交付。
- [ ] UI 後續接線保留真正 nullable Type 與 DataStamp，不將 NULL 版本改為0；保留伺服器回傳的 canonical key／新版本、頁內確認及逐筆部分成功。公司端繼續使用 API／DEV 假資料，不需要 PostgreSQL 或 SSH。

### QC201／QC202 公司端來源補交（2026-11-19，家用端追加）

此節只列仍缺少的原生程式／系統 metadata 證據。QC201／QC202 API 已部署與實測範圍見各模組 MD，不代表 GUI 或尚缺 provider 已驗收完成。公司端唯讀追查 WinForms → Service → Core、必要的 Oracle 結構及系統選項 metadata，補到既有模組 MD 並附檔案、方法、行號／來源版本；不讀取或匯出 MES 業務列，不在 Oracle 執行 DDL/DML，也不連 YMES PostgreSQL、使用 PPK/SSH 或部署。家用端繼續負責 API、migration、權限與驗收，不把這些工作轉交公司端。

QC201 主表／四張直接子表、QC202 `TBLSPCATTLIMIT`、QC103/QC107/QC108 及 `TBLSYSMESPARAMETER` 16 欄的真實 DDL／參照均已在 repo；不必重查或重交 CREATE SQL。以下 provider 缺口不等同缺表，也不能用空表、DEV 假選項或另一個表單的規則代替。

- [ ] **QC201 刪除與停用的真實 WIP 檢查：** 從 `wsQC`／`clsQCBasis.DelQCItemForAttributes` 追完整引用檢查呼叫鏈，交付實際 WIP table/view、查詢 SQL／參數、join 與 QCItemNo 對應欄位、`QCType`／`QCItemType` 的計數範圍，以及目前／歷史／已失效記錄的判斷。確認此檢查在 0/-1 實刪及 2→-1 停用各分支的執行順序，並列原生其餘物料／作業站／產品／群組／SPC 引用檢查與清理順序。不要虛構 `tblwipqcitem`，也不要把查無已知表解讀成「沒有引用」。僅當實際追到 repo 尚無結構的真物件，才唯讀補該物件的 DDL／欄位／約束；已有 DDL 不重交。交付至 `docs/modules/QC/計數品管項目.md`。
- [ ] **QC201 已核准主檔的 IssueControl 欄位：** 補 `frmQCItemForAttributesDef`、共用 `ExeIssueControl`／服務端 Edit 路徑的完整控制來源，列出 state2 每個可改／唯讀欄位、判斷用 FunctionNo／IssueNo／控制設定鍵及缺設定時的行為，確認 Service/Core 是否重驗。另核實 Parameter／Factor／Reason／SamplePlanChange 手動維護各狀態的允許規則；不要把 QC215 匯入的 ParameterClass=1 條件當成手動 Factor 規則。家用端目前採明載的 state0 保守寫入及已證實 state2 Op 規則；取得來源後由家用端調整。交付至 QC201 既有模組 MD。
- [ ] **QC201 CopyParameters=false 的初始化分支：** 追 Copy Form → Service/Core 在不勾複製 Parameter、且目標 Sampling Plan 有參數時，究竟建立 Plan 預設值、保留空集合、要求選來源或採其他分支；交付實際方法、參數來源及交易順序。並核實項目／Plan 參數不一致時的選擇、取消、缺值與 NULL 行為，說明四個 copy checkbox 各自如何影響初始化。不要因未勾選就假設成功建立空參數設定。交付至 QC201 既有模組 MD。
- [ ] **QC201／QC202 共用 MES Parameter Reference 契約：** 沿 `wsSYS.LoadMesParameterRef`／`LoadMESParameterRef` → `clsSYSMesParameter` 核實 `ParameterType` 完整 enum（已知 0=Table、2=自由文字；補 1／其他／未知值的真實處理），以及 TableName／FieldName／Condition／FunctionName／ShowName 的實際語意、參數、回傳欄位與顯示值、大小寫／NULL／空值／`*` 規則。提供原生允許的 table/column/function 清單及查找篩選，說明核准狀態與 ParameterClass 條件在哪個 caller 生效，讓家用端依可信 allowlist 實作；不要要求 API 任意執行 metadata SQL 或 FunctionName。`TBLSYSMESPARAMETER`／三張 FC 表結構已有，無需重交 DDL 或把 provider 實作推給公司端；補到 `docs/modules/QC/要因資料維護.md`、`特殊主檔維護.md`，QC201／QC202 MD 引用同一份契約。
- [ ] **QC201 ReasonType 真正 ValueList：** 核實 `frmQCItemReason` 的 ValueList 呼叫鍵／owner、語系、排序、代碼／標籤與缺值行為，以系統 metadata 交付；若與 QC105/QC106/QC107 共用，明確列出同一來源及各 caller 的篩選，避免重做字典或借用其他表單的硬編碼選項。本檔既有 QC107 Action／ReasonType 待辦仍保留其自身範圍。`TBLQCITEMREASONMAP` 只存 ReasonNo，ReasonType 是原因主檔／篩選資料；缺字典不應阻止真實已核准 ReasonNo 對應。交付至 QC201 MD，並由相關模組引用。
- [ ] **QC201 SpecialForm 目錄：** 補主定義窗 FormName／ExecutionFile 的真實選擇器、目錄 provider／介面篩選、欄位對應、有效性驗證與缺項時的原生行為，確認既有值保留和新增／變更的差別；不以掃描任意檔案或 DEV 文字清單替代正式來源。交付至 QC201 MD。
- [ ] **QC201 Simulation 原生計算來源：** 補 `QC_SamplingParameterSimulation` 對 `PlanOrQCItem=1` 的方法簽章與完整 Core／外部 DLL 來源、版本與相依，核實 QCType、ComponentCollect 一般／Wafer 分支、Plan／QC Item 參數的優先順序及輸出／錯誤契約。沿用本檔既有 QC103 Simulation 待辦提供共用算法的合成輸入、來源可核對的期望輸出及邊界案例，不另做重複算法清單；QC201 只補其 caller 差異。若只有 binary 或來源不存在，明確標示，不用近似公式或 DEV 假結果冒充。交付至 QC201／QC103 既有模組 MD。

## 家用端最新交付及公司端接續（2026-11-19，QC103／QC107／QC108）

- [x] QC103/QC107/QC108 正式獨立主檔已部署並完成模組 MD 所列 app-browser 操作；請保留 nullable 版本、原子 aggregate、來源狀態規則和共用確認窗。完整共用簽核／算法／下列來源依賴仍未完成。
- [x] QC301 使用 QC108 真實核准目錄；QC301/QC302 預設法則及引用鎖已有正式 API/DB 回歸。QC401/QC402 真實 XLSX 選檔預覽與部分成功已驗證，YMES 標準空白範本已可下載；不再以缺少舊範本 binary 阻擋一般匯入。
- [x] QC107 已核對 ValueList provider、語系、排序、Oracle 主鍵與 UserDefineAQL 的缺值行為。見 [QC107 來源查證](docs/modules/QC/計數判別法則基本資料.md#公司端-valuelist-與開關來源查證2026-11-19)。
- [x] QC108 核對標準 FUNQR 原始碼與公司端 DLL 靜態識別字。四個方法在標準 Core 均回傳 null，客製可執行版本仍待交付。見 [QC108 來源查證](docs/modules/QC/計量品管法則基本資料.md#公司端-funqr-來源查證2026-11-19)。
- [x] QC103 已核實 FUNSA 名單、Type 4/6 ShowFlag、Type 6 Core 與母體上限旗標、QC301 一般／Wafer 分表條件。見 [QC103 來源查證](docs/modules/QC/抽樣計劃.md#公司端-formcore-與函式目錄查證2026-11-19)。
- [x] QC103 DEV 定義窗已套用核實的預設旗標及 FUNSA 名單，保留舊 DEV 參數值，`vue-tsc --noEmit` 通過。
- [ ] 若須與原 MES 範本完全相容，再提供 MCLASS/SCLASS 原始 binary 與 SYS template metadata；目前 YMES 標準 .xlsx 範本是已記錄的產品決策，非原 MES 匯出檔。
- [ ] 持續按照本檔完成 Oracle 來源／UI handoff。家用電腦負責 YMES PostgreSQL、API、SSH 部署與正式瀏覽器驗收；公司電腦不需取得 PostgreSQL 或 SSH 連線。

- [x] QC101/QC102/QC401/QC402/PS101正式API及主要頁面操作已部署驗證，模組MD已補實作、版本與限制；公司端pull保留nullable版本條件與共用確認窗。QC101/QC102 Apply保持連續區間新增；QC401/QC402/PS101 Apply轉Edit，依各自來源／YMES明確決策保持一致。
- [ ] 公司端補交 MCLASS BASIS／SCLASS BASIS 原始Excel範本binary和SYS template metadata，勿以DEV CSV代替。家用端正式匯入API已通，瀏覽器選檔驗收仍列家用端待辦。
- [ ] QC107 尚待授權來源提供 Action／ReasonType 實際字典值與對應標籤，以及 UserDefineAQL 部署值；現行 API 在來源空缺時回 503。
- [ ] QC103 尚待 SYS ValueList／ElementValue 實際可用選項，以及各型別正式 Simulation 回歸的樣本與期望結果。
- [ ] 公司端確認QC101 legacy AdditionalXml helper數值/識別字查詢規則，以便比較目前已明確記錄的YMES literal contains搜尋契約。

## 家用端交付：QC503／PS102（2026-11-18）

- [x] 家用端已部署並完成正式 app-browser 驗收；QC503 共用 Driver API 與 PS102 製造層別 API 可供 UI 呼叫。模組文件已補實作、migration、按鈕、版本與驗證紀錄。
- [x] 核准／刪除共用站內確認窗；新增/複製 Apply 成功轉修改模式並使用 server DataStamp，避免重複新增。這是明確記錄的 YMES 互動改善。
- [ ] 公司端 pull 後保留以上 API/互動契約，繼續依本檔未完成 UI/Oracle DDL 交接；資料庫、API 與正式驗收仍由家用端負責。

## 2026-11-18 家用端整合補正：PRD Vue 型別

- [x] 修正 `ProductBasisMaster` 與 Parameter/Business Rule 子元件的結構型別；BOM lookup 使用共用 key/label/row；OPDescription 正規化 OPName/audit；Parameter draft 保存明確保留識別鍵並排除 recipeDetails；Property 在有效值驗證前初始化 draft。沒有新增 broad any cast，亦未新增正式 API/schema。
- [x] 本輪 `npx.cmd vue-tsc --noEmit` 與完整 `npm.cmd run build` 均通過；維護細節已補至 PRD 對應五份模組文件。
- [x] 本機 DEV app-browser PRD 冒煙檢查通過：產品主檔、Property 清單/新增視窗、Parameter 樹、Business Rule 圖、OPDescription 稽核欄位可載入；BOM 右鍵 Add→Product→lookup→選取 `DEV-PRD-1002` 及 Cancel/Close 正常。所有相關視窗可關閉，未出現 TypeError/ReferenceError/Unhandled 紀錄。
- [ ] 本輪不是完整 CRUD/正式 API 驗收；公司端 pull 後沿用既有正式唯讀/DEV 假資料邊界，後續正式 API/schema 與完整 CRUD 仍依模組文件 handoff 接續。

## 2026-11-18 公司端進度：PS102 製造層別設定

- [x] 閱讀 `frmFABPRSStageBasis`/Def Form 與 Designer、`wsPRS.Load/Add/Edit/Delete/ApproveFABPRSStageBasis`、`kcBasis_Query`、`kcPRS.clsProcess`、`kcBasis_UPD`；整理欄位、四狀態、Sequence 唯一、Apply/Confirm、刪除與 IssueManagement 流程。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護 Oracle 設定唯讀直連 MESTEST，查 `TBL_FABPRSSTAGEBASIS` 的 DBMS_METADATA DDL、欄位/default、constraints/indexes 和獨立 PK/Sequence index DDL。兩個唯一索引由 StageNo PK 與 Sequence unique constraint 建立；沒有 FK/額外 index。未讀業務列、未在 Oracle 執行 DDL/DML、未輸出連線秘密。
- [x] 完成 `StageBasisMaster.vue`、PS102 規格、Oracle source DDL、PostgreSQL CREATE-only 參考、PRS 三層選單路由與家用端 schema/API handoff。DEV 假資料限 `ymes.dev.ps102-stage-basis.v1`。
- [ ] 尚未連 YMES PostgreSQL，未實作 API/migration；未執行 build、test 或 browser 驗收。完成本次 PS102 commit/push 後，依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 接續下一個尚未完成 FunctionNo。

## 2026-11-18 公司端進度：PS101 生產區段資料

- [x] 直接閱讀 `frmProductionSegment`/Def Form 與 Designer、`wsPRS.Load/Add/Edit/Del/ApproveProductionSegment`、`clsProcess`、`clsBasis_UPD.SetProductionSegmentIssueState`、`wsSYS.LoadSerialRuleBasis`/Core；核對列表、四狀態、Copy/Apply/Confirm、刪除/簽核、Lot serial lookup 與隱藏欄位。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護連線直連 MESTEST，唯讀取得 `TBLPRSPRODUCTIONSEGMENT` 的 `DBMS_METADATA.GET_DDL`、欄位/default、constraint/index metadata，並另外取得 PK index DDL；未讀業務列、未在 Oracle 執行 DDL/DML、未輸出連線秘密。僅 PK unique index，無 FK/其他 index。
- [x] 完成 `ProductionSegmentMaster.vue`、PS101 規格、Oracle source DDL、PostgreSQL CREATE-only 參考、PRS 三層選單路由及家用端 API/schema handoff。PS104 改為重用 PS101 的 `tblprsproductionsegment`，避免重複建立。
- [x] DEV 假資料在專用 localStorage；有四狀態、假資料直接核准/送簽兩種分流、定義窗及 LOTNO 選擇視窗。無 MES/ YMES 寫入。
- [ ] 尚未連 YMES PostgreSQL，未實作 Production API/migration；未執行 build、test 或 browser 驗收。PS102 公司端 DEV 頁與 DDL/API handoff 已在本輪完成；接續依 inventory 排定下一個未完成 FunctionNo。

## 2026-11-18 公司端進度：PS103 流程類別資料

- [x] 直接閱讀 `frmProcessType`/Def、Designer、`wsPRS.Load/Add/Edit/Del/ApproveProcessType`、`clsProcess`、`clsBasis_UPD`，以及共用 `PS_ProcessProperty` 子功能；確認列表欄位、四狀態、Apply/Confirm、ProcessNo 衝突、子資料刪除、簽核 IssueNo 和 DataStamp。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護 Oracle 設定唯讀取得 `MESTEST.TBLPRSTYPE` DBMS_METADATA DDL、欄位/default、constraint/index；未讀業務資料、未執行 Oracle DDL/DML、未輸出連線秘密。來源僅有 PK unique index。
- [x] 新增 `ProcessTypeMaster.vue`、PS103 規格、Oracle source DDL、PostgreSQL CREATE-only 參考、三層選單路由與家用端 schema/API handoff；Property 共用 API 和 PS104 ProcessType lookup 相依已註明。
- [ ] 尚未連 YMES PostgreSQL，未實作 Production API/migration；依規則未執行 build、test 或 browser 驗收。推送完成後依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 接續下一個未遷移功能。

## 2026-11-18 公司端進度：PS104 流程基本資料

- [x] 直接閱讀主/Def/Draw/Exclude OP WinForms、Property 子功能、Data Import Form、wsPRS 和 clsProcess，整理欄位、狀態、核准、版本、複製、刪除、流程圖及匯入行為。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護連線直連 MESTEST，只讀查九張表的 DBMS_METADATA DDL、欄位、constraints/indexes；未查業務列、未在 Oracle 執行 DDL/DML、未輸出連線秘密。
- [x] 新增 Oracle source DDL、PostgreSQL CREATE-only 參照、PS104 規格和家用端 handoff。九張表只有 PK unique index，沒有 FK/額外索引。first-phase 三表 default 差異及新增表責任已依 PS103/PS101/PS104 分拆寫入交接。
- [x] 新增 Vue DEV 流程基本資料頁：狀態查詢、欄位 Grid、Add/Edit/Copy/Approve/Delete/Property/Version/Exclude OP、簡化節點/連線編輯及 Import 視窗。假資料存在獨立 localStorage。
- [ ] 流程圖 XML serializer、群組/分支拖曳編輯與舊版格式相容待確認；Excel checker 外部 DLL 未找到原始碼，DEV 只保留選檔視窗，不宣稱匯入完成。
- [ ] 未連 YMES PostgreSQL、未實作 API/migration；未執行 build/test/browser。
- [ ] 家用端完成 API/schema 並 push 後，公司端 pull、對接 Production API。PS103 與 PS101 的公司端 DEV 頁及交接已完成；PS102 公司端 DEV 頁與 DDL/API handoff 已於本輪完成；接續依 inventory 排定下一個未完成 FunctionNo。

## 2026-11-18 公司端進度：OPB02 ECN 作業站群組設定

- [x] 直接閱讀 `frmOP_B_ECNOPGroupBasis`/Def、Designer、`wsOP.Load/Add/Edit/Del/ApproveOPECNGroupBasis`、`clsOpBasis` 與 DataStamp update；確認主/明細雙 Grid、狀態篩選、Copy 僅複製主檔、OP lookup 限制、逐筆多選與簽核 Job 分流。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直連受保護 MESTEST 連線唯讀取得 `TBLOPECNGROUPBASIS`、`TBLOPECNGROUPDETAIL` 的 `DBMS_METADATA.GET_DDL`，並查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`。主鍵分別是 `OPGROUPNO` 與單欄 `OPNO`；只有 PK unique index，沒有 FK/額外索引；未讀業務列、未執行 Oracle DDL/DML、未輸出連線秘密。
- [x] 新增 Oracle source DDL、PostgreSQL CREATE-only 參照、`docs/modules/OP/ECN作業站群組設定.md`；更新規格索引、資料庫連線紀錄及家用端 API/schema handoff。
- [x] 完成作業站資料 → 行業包 → ECN 作業站群組設定 Vue DEV 頁 `/YMES/OP/ECNOperationGroups`：四狀態篩選、主/明細 Grid、CRUD/Copy/核准/刪除、PS/OP 選擇、稽核欄、DataStamp 欄位及 KD 黃色輸入欄；假資料僅 DEV localStorage。
- [ ] 家用端尚未比對 YMES live schema、實作 Production API/migration；公司端未連 YMES PostgreSQL，未執行 build、test、browser。
- [ ] 接續依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 的下一個尚未完成 FunctionNo，不要重做已交接功能。

## 2026-11-18 公司端進度：OPB03 客戶站點對應設定

- [x] 直接閱讀 frmB_OPCustomerOPMapping、主檔/明細 Def Forms 與 Designer、wsOP、clsOpBasis、clsB_Basis_UPD；確認雙 Grid、lookup 狀態、Add/Edit/Copy/刪除、DataStamp、Audit 與批次刪除行為。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直連唯讀取得 TBL_BOPCUSTOPMAPBASIS、TBL_BOPCUSTOPMAPDETAIL DDL，並查 ALL_CONSTRAINTS/ALL_INDEXES；兩表只有 PK、沒有 FK/額外索引。未讀 MES 業務資料、未執行 Oracle DDL、未輸出連線秘密。
- [x] 新增 Oracle source DDL、PostgreSQL CREATE-only 參照與 docs/modules/OP/客戶站點對應設定.md，更新規格索引、Oracle 查詢紀錄與家用端 API/schema handoff。
- [x] 完成「作業站資料 → 行業包 → 客戶站點對應設定」Vue DEV 頁 /YMES/OP/CustomerOPMapping：上下雙 Grid、查詢、多選刪除、主檔 ADD/EDIT/DEL/Copy、明細 ADD/EDIT/DEL、Customer/PS/OP lookup、Audit 顯示與 KD 黃色欄位；假資料限 DEV localStorage。
- [ ] Oracle CustomerOPSeq NUMBER(3,0) 與舊 NumericUpDown 最大 999999 不一致，已於規格和家用端 handoff 標明；Production API 依 live schema 驗證，沒有擴欄或截斷。
- [ ] 未連 YMES PostgreSQL、未實作 Production API/migration，未執行 build、test、browser。OPB03 已交家用端 API/schema；公司端接續功能依 docs/MES_MENU_FUNCTION_INVENTORY.md，下一項 OPB02 ECN 作業站群組設定。
# 公司電腦續作清單

## 2026-11-18 公司端進度：OPB01 作業站參數群組設定

- [x] 直接閱讀 `frmOPGroupAttrib`/Designer、`frmOPGroupAttribDef`/Designer、`wsOP.Load/JoinElement/Save/DelOPGroupAttrib`、`clsOpBasis`、`clsB_Basis_UPD.SaveOPGroupAttrib` 與 `wsSYS.ChkElementValueValid`；確認三欄精確查詢、整組多列編輯、DataFlag、Copy、InputType、Sequence、BYSECONDCLASS 對應與 DataStamp。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護 MESTEST 連線唯讀取得 `TBLOPGROUPATTRIB`、`TBLSYSELEMENTBASIS` 的 `DBMS_METADATA.GET_DDL`、ALL_TAB_COLUMNS/CONSTRAINTS/INDEXES/IND_COLUMNS；OP 主表僅複合 PK，無 FK/額外索引。未讀業務列、未執行 Oracle DDL/DML、未輸出連線秘密。
- [x] 新增 OPB01 Oracle source DDL、PG CREATE-only 參考、功能規格及本段家用端 API/schema handoff。`TBLSYSELEMENTBASIS` 是既有共用表，本功能不重建。
- [x] 完成「作業站資料 → 行業包 → 作業站參數群組設定」Vue DEV 頁 `/YMES/OP/OperationGroupAttributes`：三條勾選精確查詢、Grid 多選刪除、Add/Edit/Copy，整組 Element 批次編輯、多選新增、InputType 下拉/Key In、AllowNull、Sequence、BYEQUIPMENT_TYPE、Apply/Confirm/Close、客戶/ECN 群組/Element lookup；localStorage 假資料限 DEV。
- [ ] 家用端依 `todolist_homepc.md` 核對 YMES live schema、接登入/權限及 lookup，實作 batch transaction、DataStamp CAS、InputAbortLog 和 SYS Element value validation API；完成後公司端 pull 對接。
- [ ] 未連 YMES PostgreSQL，未實作 Production API/migration，未執行 build、test、browser 或 CRUD 驗收。
- [ ] OPB01 完成此 UI/spec handoff 後，繼續從 `docs/MES_MENU_FUNCTION_INVENTORY.md` 選下一個未完成 Function；整套 MES 遷移尚未完成。

## 2026-11-18 公司端進度：QC408 OCAP基本資料

- [x] 直接閱讀 QC408 主/Def/流程繪製/節點 Form 與 Designer、`wsQC`、`clsQCBasis`，整理畫面、CRUD、核准、刪除、Copy、DataStamp、NodeType、群組 lookup、XML/節點/連線儲存規則。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從本機受保護連線唯讀取得 `TBLQCOCAPBASIS`、`TBLQCOCAPNODEBASIS`、`TBLQCOCAPNODERELATION` 原始 DDL；確認 PK、欄位空值/預設值，只有 PK index、未見 FK 或額外 index。未讀 MES 業務資料、未執行 Oracle DDL、未輸出連線秘密。
- [x] 新增 Oracle source DDL、PostgreSQL CREATE-only 對照，並新增 `docs/modules/QC/OCAP基本資料.md`、索引、資料庫連線紀錄與家用端 API/schema handoff。
- [x] 完成 QC → 異常設定 → OCAP基本資料 Vue DEV 頁：四狀態清單、查詢、多選 CRUD/Copy/Approve/Delete、稽核列、流程預覽與簡化節點/連線繪製器，KD 黃色輸入欄；路徑 `/YMES/QC/OCAPBasis`。
- [ ] 流程編輯器是 AddFlow web 簡化版；舊 `iMESXMLFlow.dll` serializer 只有 binary，未完成 XML 格式相容與 nested group/Stage validation。Production API 前需由家用端決定相容策略。
- [ ] 未連 YMES PostgreSQL，未實作 API/migration，未執行 build、測試或瀏覽器驗收。家用端完成 API/schema 並 push 後，公司端 pull 再整合驗收。

## 2026-11-18 公司端進度：QC501 檢測儀器類別

- [x] Pull `origin/main`（Already up to date），直接閱讀 QC501 WinForms 主/Def Forms、Designer、`clsInspMachine` Load/Add/Edit/Delete/Driver 來源與共用 `ExeIssueControl`；不是依截圖臆測。
- [x] 以 PowerShell 5.1 + Oracle.ManagedDataAccess 從本機受保護連線唯讀取得 QC501–QC503 共用六表 Oracle DDL/PK index，產生 Oracle source DDL 與 PostgreSQL 空表 CREATE 參考；無業務列、未執行 Oracle DDL、無連線秘密輸出。
- [x] 建立 `/YMES/QC/InspectionMachineParameterType` Vue DEV 假資料頁、品質資料→檢測儀器→檢測儀器類別路由/選單、查詢狀態、WinForms 欄位與按鈕、RS232/UserDefine 編輯、Driver picker、複製、多選刪除/送簽、Audit 區及假資料操作。
- [x] 新增 `docs/modules/QC/檢測儀器類別.md`，更新模組索引、資料庫連線紀錄與 `todolist_homepc.md` schema/API handoff。
- [x] 家用端已部署共用六表 0027 migration 與 QC501 API；app-browser 已驗證新增/套用/修改、複製/Driver lookup、核准取消/確定、引用刪除 409、狀態 1 唯讀、-1/2 成功刪除、四狀態/Close、錯誤文字與 Demo 登入；fixture 已清空。公司端待家用端 GitHub 同步後 pull，以 server DTO/nullable DataStamp 對接；共用 Issue/Job、Issue Control 仍待整合。QC503 UI 已於公司端 `b572f3b` 提交，下一步為家用端 API handoff。

## 2026-11-18 公司端進度：QC502 檢測儀器基本資料

- [x] 直接閱讀 `frmInspMachineParameter`/Def、Designer、`wsQC`、`clsInspMachine` 的 Load/Add/Edit/Delete/Approve，追蹤類別 checkbox/lookup、類別參數複製、Driver lookup、RS232 必填與 IssueManagement Job 分流；非依截圖推測。
- [x] 確認 QC502 直接主表為 QC501 已取得 DDL 的 `TBLQCINSPMACHINEPARAMETER`；QC501 類別與 Driver 是 lookup。`TBLQCINSPMACHINEBASIS` 不在此 Form/Core 的 CRUD 寫入路徑；Property 按鈕 Designer 預設隱藏。本次無需重查 Oracle 或另建 CREATE SQL。
- [x] 新增 `/YMES/QC/InspectionMachine` Vue DEV 頁與品質資料→檢測儀器→檢測儀器基本資料路由；包含 IssueState/識別碼查詢、主 Grid、Add/Edit/Copy/Approve/Delete、類別帶入/本機 RS232/UserDefine Driver 表單、lookup modal、audit 與獨立假資料。
- [x] 新增 `docs/modules/QC/檢測儀器基本資料.md`，更新 module index、資料庫紀錄與家用端共用 API/schema handoff。
- [x] 家用端已部署 QC502 API，app-browser 已驗證新增/套用/修改、RS232→UserDefine 類別更換、複製/Driver lookup、核准、取消/確定刪除、nullable DataStamp 衝突與重查保存、四狀態/Close、錯誤文字及 Demo 登入；fixture 已清空。類別參數由 API 鎖定重讀，Apply 使用 server DTO。公司端待家用端 GitHub 同步後 pull 並確認 DTO/API 對接；QC503「檢測設備連線程式」UI 已於 `b572f3b` 提交，家用端接續 API。

## 2026-11-18 公司端進度：QC503 檢測設備連線程式

- [x] 直接閱讀 `frmInspDriver`/Def、Designer、`wsQC.Load/Add/Edit/Del/ApproveInspDriver`、`clsInspMachine`、`clsBasis_UPD` 與 `udDriverFunction.clsDriverFunction`；確認 Driver CRUD 的狀態/DataStamp、Issue Job 簽核、核准/刪除行為及三個可選函式名稱。
- [x] 新增 `/YMES/QC/InspectionDrivers` Vue DEV 頁及品質資料→檢測儀器→檢測設備連線程式路由。完成四狀態/DriverNo 查詢、Grid、Add/Edit/Copy/Delete/Approve、FunctionName 下拉、Description、Audit、多選與 localStorage 假資料。
- [x] 新增 `docs/modules/QC/檢測設備連線程式.md`、索引與資料庫紀錄，並更新 `todolist_homepc.md` API/schema handoff。主表 `TBLQCINSPDRIVER` 的 Oracle DDL/PG CREATE 已含在 QC501 共用六表 reference，本功能不需再查 Oracle或另建 SQL。
- [ ] 公司端未連 YMES PostgreSQL、未實作 API/migration，未執行 build、測試或瀏覽器驗收；家用端完成 API/schema 後再 pull 整合。接續功能依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 選下一個尚未完成項目。

> 目的：記錄家用電腦完成資料庫/API交接後，公司電腦接著要做的 WinForms UI、互動邏輯與規格文件。公司電腦先讀本檔；家用電腦先讀 `todolist_homepc.md`。

> **公司電腦工作邊界：** MES 原生 Oracle MESTEST 僅供本端唯讀查詢 DDL、資料字典與舊系統規則；不得在原生 Oracle 建 YMES 表或寫入業務資料。本端只開發 UI、按鈕互動與呼叫 `/YMES/API`；不連 YMES PostgreSQL、不使用家用端 PPK/SSH、不執行 migration、不遠端部署。資料庫或 API 需求寫入規格並交給家用電腦。

## 交接基準

- 專案：`D:\YMes`，GitHub `souaix/YMES`；來源 WinForms：`D:\iMES\CSiMES`。
- 公司電腦以 MESTEST 假資料完成 Vue UI 與前端互動；家用電腦負責 YMES PostgreSQL、migration、API 與部署。
- 開工前先 pull 最新 `main`，確認家用電腦已 push API/schema 變更，再對照本檔與 `todolist_homepc.md`。不要覆蓋另一台電腦尚未同步的修改。
- Oracle 來源 DDL 用 PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀查詢；使用本機受保護連線設定，不必請使用者重貼，也不得把連線值寫進文件、SQL 或 Git。
- 目前只查詢過 Oracle 結構與系統選單中繼資料，沒有匯出 MES 業務資料。不要把 DEV 假資料當成正式資料。

## 最新公司端工作：QC305 產品規格設定（2026-11-17）

- [x] 直接對照 `frmQCProductSpec` Designer/事件、`wsPRD.LoadProductType`、`wsQC.LoadProductBasisJoinPRDQC`、`LoadPRDQCItemJoinForVariables`、`LoadPRDQCItemJoinQCChart`、`UpdPRDQCChartData` 與 `clsQCBasis.cs`；記錄 ProductType/ProductNo 查詢、`QC_Count=1`、SPEC 載入、GroupNo、FactorSpec=PRODUCT、SPCID、MEMO、批次套用及舊 ProductNo-only 行為。
- [x] 新增 `/YMES/QC/ProductSpec` Vue DEV 頁及 `PRDQCITEM/QC305` 選單/路由；支援假資料查詢、SPEC 編輯、群組關聯識別、Chart filter、CS±Tolerance、剪貼簿貼上、規格驗證及批次假資料套用。
- [x] 建立 `docs/modules/QC/產品規格設定.md`，更新規格索引、資料庫連線/DDL provenance、家用端 API handoff。此功能沿用 QC302 Chart Basis/Detail/DetailLog 與既有產品/QC Item 表，沒有專屬 CREATE SQL；TBLPRDTYPE DDL 尚未保存，僅當家用端確認 YMES lookup 依賴缺漏才需由本機 Oracle 直連查詢。
- [ ] 本回合未執行 build、test 或瀏覽器驗收。家用端完成 API/schema 後 pull，對照有/無既有 Basis、產品群組綁定、批次部分略過及 ProductVersion/OPNo 歧義。
- [ ] 完成後依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 繼續下一個尚未遷移的 WinForms 功能；維持 office fake UI/spec 與 home API/schema handoff 分工。

## 最新公司端工作：QC304 物料規格設定（2026-11-17）

- [x] 直接閱讀 `frmQCMaterialSpec` Designer/事件、wsQC、clsQCBasis；記錄 MaterialType/MaterialNo 查詢、Active 物料清單、SelectAll/UnSelectAll、SPEC 載入、QCItem FactorSpec 條件、ChartType/SPCID、CS/Tolerance、Paste、MEMO、完整數值/界限驗證與多物料套用。
- [x] 確認此功能維護 QC302 的 Chart Basis/Detail/DetailLog 及既有 Material/QC Item/Group tables，沒有 QC304 專屬新表。Oracle/PG DDL 沿用 QC302、MTL、QC201/QC205/QC212 references，未重查 Oracle 業務資料，也沒有新增 CREATE SQL。
- [x] 新增 `/YMES/QC/MaterialSpec` Vue DEV 頁與 QC304 三層選單/路由；完成查詢/選取假資料、點 SPEC 載入、圖表 filter、X-Rm mapping、CS±Tolerance、剪貼簿/文字框貼上、數值與界限驗證、MEMO、批次假資料保存。
- [x] 建立 QC304 功能規格、更新規格索引與 Oracle DDL 查詢 provenance，並加入家用端 API/schema handoff。
- [ ] 公司端未執行 build、test 或瀏覽器驗收。家用端完成 schema/API 後，pull 並對照不同 Material/QCItem 的 Chart Basis/Detail/DetailLog 與 group item 跳過結果。
- [ ] 接續依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 直接對照下一項尚未遷移的 WinForms Form/Service/Core。

## 前一項公司端工作：QC303 品管項目規格（2026-11-17）

- [x] 直接對照 `frmQCSpecBasis`、`frmQCSpecBasisDef`、`frmQCSpecCopy`、wsQC 與 clsQCBasis；記錄 QC Item、FactorSpec、四狀態、Detail SPCID、規格界限、Above helper、MEMO、簽核、刪除與跨 QC Item 複製行為。
- [x] 沿用先前已保存的 Oracle 直連唯讀 DDL `mestest_qc205_variable_dependencies_source_ddl.sql` 中 `TBLQCSPECBASIS`/`TBLQCSPECDETAIL`；本次沒有讀業務資料列，也沒有在 Oracle 執行 DDL。
- [x] 新增 `/YMES/QC/SpecBasis` Vue DEV 頁、品質資料→計量規格設定→品管項目規格選單/路由、QC303 規格文件與 PostgreSQL CREATE-only JSONB 對照。
- [x] 更新規格索引、Oracle DDL provenance 記錄、家用端 schema/API/Issue Job handoff。
- [ ] 公司端尚未執行 build、test 或瀏覽器驗收；禁止因此宣稱 Production API 已完成。家用端完成 schema/API 並 push 後，公司端 pull 對接、依 API 核對 QC Item/Factor lookup 及簽核狀態。
- [ ] 接續依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 直接看下一項尚未遷移 WinForms Form/Service/Core；不以截圖替代原始碼調查。

## 前一項公司端工作：QC301 管制圖內容（2026-11-17）

- [x] 直接閱讀 `frmQCChartBasis`、`frmQCChartBasisDef`、`frmQCChartCopy`、Rule Define、wsQC 與 clsQCBasis；整理 QC Item、狀態篩選、動態 Factor 欄、Detail/Rule、簽核、刪除、跨 QC Item 複製與 sampling parameter 流程。
- [x] 以 PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護連線唯讀取得 `TBLSPCQCCHARTSAMPLANPARAMETER` DDL/index。Chart Basis/Detail/DetailLog/Rule DDL 沿用 QC302 reference；沒有讀業務資料列或在 Oracle 執行 DDL。
- [x] 建立 `/YMES/QC/ChartBasis` Vue DEV 頁，對齊三層選單、QC Item/Chart Grid、四種狀態、Detail/Rule tabs、Define/Cross Copy/Rule modal、表單驗證、假資料 CRUD/簽核/刪除與稽核。
- [x] 新增 `docs/modules/QC/管制圖內容.md`、Oracle/PG sampling parameter reference，更新資料庫查詢紀錄、規格索引與家用 handoff。
- [ ] 家用端依 `todolist_homepc.md` 先查 PostgreSQL live schema/migrations，再完成 QC301 API/schema/Issue Job；Production API 完成後公司端 pull 對接與後續 UI 調整。
- [ ] 公司端本段未執行 build、test 或瀏覽器驗收；接續沿 `docs/MES_MENU_FUNCTION_INVENTORY.md` 直接查看下一項 WinForms Form/Service/Core。

## 目前停留點（2026-11-17）

### QC302 匯入管制圖內容（公司端 2026-11-17）

- [x] 閱讀 `frmImport_QCChartBasis` Form/Designer、`wsQC.ImportQCChartBasis`、`clsQCBasis.ImportQCChartBasis`、Get/Add/Edit ChartBasis 與 Upd Chart Rule；整理格式化選項、第一工作表/第 2 列跳過、全列 Save、SPCID 0–4 圖表界限、每列 Execute、FactorSerial、重複圖表更新與明細歷程。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 和本機受保護設定唯讀查四張實際寫入的 SPC QC Chart Oracle table/index DDL；沒有讀業務列或在 Oracle 執行 DDL。建立 `mestest_qc302_spc_qc_chart_source_ddl.sql` 及 PostgreSQL schema-only CREATE 參考 `mestest_qc302_spc_qc_chart_create.sql`；Factor 動態欄位以 JSONB handoff。
- [x] 新增 `/YMES/QC/ChartDataImport` Vue DEV 頁、品質資料→計量規格設定三層選單、格式化欄位、動態 Grid 編輯/刪列、假資料逐列 Save/結果回報。
- [x] 新增 `docs/modules/QC/匯入管制圖內容.md`，記錄程式來源、欄位與 Core 驗證/更新行為、API 契約及 Oracle/PG DDL；更新規格索引、DB 查詢紀錄與家用 TODO。並將 QC214 先前的 Oracle Chart table 拼字疑義修正為已確認名稱，仍要求家用端核對 YMES live schema。
- [x] 家用端已部署 QC302 migration `0024_qc302_chart_data_import.sql` 與登入保護 API：Preview `.xls/.xlsx`、全列 Import、JSONB 因子、逐列交易/結果、圖表 basis/五種 detail/history/rule 寫入；API health=200。角色/FunctionKey ACL 依使用者決定暫緩。
- [ ] 公司端待家用端提交/推送後 pull 最新 `main`，再用正式頁面確認 API Preview/Import 回應與資料欄位映射。匯入目前會因 YMES 尚缺共用 `TBLQCITEMRULE`、`TBLQCRULEBASIS` 而拒絕新圖，傳入 PlanNo 且缺 `TBLQCSAMPLINGPLAN` 亦拒絕；不可把缺表視為成功。
- [ ] 正式範本 binary/storage 尚未移轉，`GET /template` 暫回 503；待取得 MES `QCChart_Template.xls/.xlsx` 與模板儲存規則後再驗收下載。app-browser 本回合導回登入頁，需在登入狀態下完成 QC302 操作驗收。
- [ ] API 部署後公司端可接續依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 直接讀取下一個未遷移功能的 WinForms Form/Service/Core。

### 前一項：QC215 計數品管項目匯入（公司端 2026-11-17）

- [x] 直接閱讀 `frmImport_QCItem_Attributes` Form/Designer、`wsQC.ImportQCItem_Attributes`、`clsQCBasis.ImportQCItem_Attributes` 與 `DelQCItemForAttributes`；整理 1008×591 Grid/按鈕、Excel 欄位解析、第 2 列跳過、勾選列 Check/Save、逐列錯誤、計數 QC Item 子資料重建、抽樣計畫/Rule/Factor/OP/Reason 驗證與外部引用規則。
- [x] 確認 QC215 沒有專用資料表，不新增 CREATE SQL。沿用已保存 QC201/QC205/QC213 Oracle DDL 與 PostgreSQL CREATE 參考；本次未重連 Oracle、未讀業務列、未執行 Oracle DDL。
- [x] 新增 `/YMES/QC/AttributeItemImport` Vue 3 DEV 頁與 QC215 三層選單；保留 WinForms File/Check Data/Save/Template DownLoad/Select All/UnSelect All/MultiSelect/Close、勾選列處理、逐列結果樣式與假資料操作。API 漏回列級結果時前端顯示失敗。
- [x] 新增 `docs/modules/QC/計數品管項目匯入.md`，記錄來源程式、欄位、驗證、覆寫副作用、API 契約與資料表參照；更新規格索引、資料庫查詢紀錄及 `todolist_homepc.md`。
- [x] 家用端完成登入保護 Preview／Check／逐列 Import／Template API，依來源核對 YMES schema，僅以 migration 0092 建立原本缺少的覆寫保護表 `TBLSPCATTBASISLOG`；API 已部署並完成 Release build 與正式 app-browser 的無效列檢核。專案目前要求登入、不做 FunctionKey/RBAC；詳細契約及限制見 `docs/modules/QC/計數品管項目匯入.md`。
- [x] 本地 Release build 與正式瀏覽器操作已完成；正式有效列 Save／覆寫因沒有可安全使用的核准 lookup fixture，未在正式庫造資料。
- [ ] 公司端由 MES 範本儲存區唯讀匯出 FunctionNo=`IMPORT QCITEM ATTRIBUTES` 的原始 `AttributesQCItem_Template.xls` 或 `.xlsx`（檔名 `AttributesQCItem_Template`），保留原工作表、欄名和第 2 列範例／說明，不要製作替代範本。將原檔交付家用端納入 YMES API 範本儲存及部署設定；家用端收到後驗證 `/api/qc/attribute-item-import/template` 下載。
- [x] 公司端本段既有來源程式與 DDL handoff 已完成；無需重查 Oracle、無新增 CREATE SQL。接續依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 公司端清冊繼續下一個未遷移功能。

### 前一項：QC214 計量品管項目匯入（公司端 2026-11-17）

- [x] 直接閱讀 `frmImport_QCItem_Variables` Form/Designer、`wsQC.ImportQCItem_Variables`、`clsQCBasis.ImportQCItem_Variables` 與 `DelQCItemForVariables`；整理 1008×591 Grid/按鈕、Excel 欄位解析、第 2 列跳過、勾選列 Check/Save、逐列錯誤、QC205 子資料重建、抽樣計畫/Factor/OP 驗證和外部引用阻擋。
- [x] 確認 QC214 無專用資料表，不新增 CREATE SQL。沿用已查好的 QC205 主檔與 QC205/QC210/QC201 dependency Oracle DDL/PG CREATE 參考；本次未重連 Oracle、未讀業務列、未執行 Oracle DDL。
- [x] 新增 `/YMES/QC/VariableItemImport` Vue 3 DEV 畫面和 QC214 三層選單；重現 File/Check Data/Save/Template DownLoad/Select All/UnSelect All/MultiSelect/Close、唯讀欄位、勾選匯入、逐列粉紅失敗/灰色成功。DEV sample 儲存在獨立 localStorage，成功操作僅改假資料。
- [x] 新增 `docs/modules/QC/計量品管項目匯入.md`，記錄來源程式、解析欄位、驗證條件、覆寫副作用、API 契約和引用表；更新功能索引、DB 查詢紀錄及 `todolist_homepc.md`。
- [x] 家用端已完成 QC214 登入保護 API、逐列交易/結果、伺服器 audit、參數化 SQL，並禁止 Factor 動態 DDL；依目前專案決策尚未啟用 FunctionKey/RBAC。
- [ ] 從 MES 官方 template storage 匯出 FunctionNo=`IMPORT QCITEM VARIABLES` 的 `VariablesQCItem_Template.xls/.xlsx`，交付家用端放入既有 YMES template storage。正式 API `/template` 在收到原始範本前安全回 503，不以自製範本代替 MES 檔案。
- [ ] Production `/YMES/QC/VariableItemImport` 空表目前仍寫「開發預覽中的資料均為假資料」；改成正式環境適用的通用提示，保留 File 匯入按鈕與 DEV 假資料行為。
- [x] 家用端已以正式 app-browser Demo session 開啟頁面並確認範本 API 回 503（官方範本尚未移轉）；QC214 API／schema 已部署。正式 lookup 無可用核准資料，無正向 Import 測試資料，沒有建立正式測試列。
- [ ] 本段未執行測試套件；接續依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 和未完成頁面直接讀 WinForms Form/Service/Core，再完成 UI/spec/API handoff。

### QC218 計數品管項目產品原因對應設定（公司端 2026-11-17）

- [x] 閱讀 `frmItemPRDReasonMap`、`frmItemPRDReasonDef`、Import Form/Designer、`QCItemRPDReasonSOPFileImporter`、`wsQC`、`clsQCBasis`；記錄 QCItemNo 核准查詢、ProductNo 主從群組、ReasonType/Level 雙清單、整組替換、全域 `*`、範本與分列部分成功匯入。
- [x] PowerShell 5.1 + Oracle.ManagedDataAccess 使用本機受保護唯讀連線取得兩張 mapping 表與三張共用 lookup 表 DBMS_METADATA DDL；兩張 mapping 只有 PK unique index、沒有 FK/其他 index，未查業務資料列、未在 Oracle 執行 DDL。
- [x] 新增 Oracle source DDL 五份與只建立兩張 mapping 空結構的 PostgreSQL CREATE-only 參考 `database/reference/mestest_qc218_item_product_reason_map_create.sql`；三張共用 QC Item/Reason/Product 表不可重建。
- [x] 新增 `web/src/components/QcItemProductReasonMap.vue`、FunctionNo=`QCITEM PRD REASON MAP` / QC218 fallback 三層選單與 `/YMES/QC/ItemProductReasonMap`。DEV localStorage 提供假 QC Item/Reason/Product、ProductNo 分組、產品篩選、`*` 全域、ReasonMap 左右移動/整組儲存及 CSV 部分成功匯入。
- [x] 新增 `docs/modules/QC/計數品管項目產品原因對應設定.md`、規格索引及家用端 API/schema handoff。規格記錄 legacy 全域 `*` 編輯驗證疑點、Importer 重複查詢錯誤處理及略過最後 Excel row 的瑕疵，並要求 API 修正。
- [ ] 未執行 build/test/瀏覽器驗收。DEV 預覽只接受 CSV；Production 需由 API 支援 WinForms `.xlsx/.xls` 第一工作表，家用端 schema/API 待依 `todolist_homepc.md` 實作。
- [ ] 此功能完成；公司端接續依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 選下一個未遷移 Function，直接讀 Form/Designer、Service/Core 與表結構，再建立 UI/spec/API handoff。

### QC217 設備品檢管理設定（公司端 2026-11-17）

- [x] 直接對照 `frmQCInspection`/Designer、`frmQCInspectionDef`/Designer、`wsQC` 和 `clsQCBasis`，整理兩個 Grid、查詢條件、Add/Edit/Delete/Copy/Approve、九種檢查週期、範圍選取、四類 QCItem、Mail Group、Issue Job 和 DataStamp 行為。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess，經本機受保護連線唯讀取得 `TBLQCINSPECTIONBASIS`、`TBLQCINSPECTIONDETAIL` Oracle table/index DDL；確認兩張表只有 PK unique index、無 FK/其他索引，未查業務列或執行 Oracle DDL。
- [x] 新增 `/YMES/QC/Inspection` Vue DEV 頁、QC 三層選單及獨立 localStorage 假資料；保留 EQP「設備點檢表設定」獨立路由。新增 QC217 規格、Oracle DDL、PG CREATE-only 參考及家用端 API/SQL handoff。
- [x] 記錄舊程式 Delete 會依 OP/設備/檢查類型清除共用明細；Issue Job callback SQL 將 InspWeek 誤寫 InspType，家用端 API 必須用完整正確複合鍵修正。
- [ ] 家用端 QC217 commit `2730c7f` 與公司端 `43079d6` 已 merge 為 `0b0f434` 並 push；Production `/YMES/QC/Inspection` 選單路由、Options/空清單查詢及新增表單已由家用端驗證。公司端請 pull `main`，尚待 build/CRUD 驗收；待共用資料來源補齊後驗證寫入流程。QC218 UI/spec/DDL handoff 已於上節完成；公司端接續按 `docs/MES_MENU_FUNCTION_INVENTORY.md` 選擇下一個尚未遷移功能。

### QC216 計量品管項目群組_減項（公司端 2026-11-17）

- [x] 直接閱讀 `frmPMI_QCItemGroup`、Define/Include/Deduction Define Forms、wsQC、clsQCBasis，整理三區 WinForms 版面、四狀態、主檔 CRUD、減項明細排序、扣除基準、Parameter/Op、簽核與硬刪引用清理。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護設定唯讀查六張 MESTEST 表的 DBMS_METADATA、ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_INDEXES；群組主/明細/扣除基準及三張 SPC map 均只有來源 PK、無 FK/額外索引。未讀業務列、未執行 Oracle DDL、未輸出憑證。
- [x] 新增六張 Oracle source DDL、PMI 主/明細/扣除基準及三張 hard-delete 關聯表的 PostgreSQL schema-only CREATE 參考。Oracle 動態 Factor 欄位以 `factorvalues JSONB` 作為 YMES 建議，保留 `*` wildcard；家用端需白名單化已啟用 FactorOnline key。
- [x] 新增 `/YMES/QC/PmiItemGroup` Vue 3 DEV 頁與 QC 三層選單/路由，含主檔 CRUD/Copy/Delete/Approve、Detail 項目/排序/DeductionItem、扣除基準 CRUD/Copy、參數及作業站入口；使用獨立 localStorage 假資料。
- [x] 新增 QC216 功能規格、索引列、Oracle metadata 查詢紀錄及家用端 schema/API TODO。
- [x] 對照共用 `QC_ItemOp` Form/Service/Core，補上可選/已選雙清單、InLine/OffLine 批次加入、移除及 FAI/IPQC/PQC 驗證；非 ParameterType=2 的動態因子欄位改為來源選項清單。
- [ ] 尚未執行 build、test 或瀏覽器驗收；Production API/schema 由家用端依 `todolist_homepc.md` 接手，完成後公司端 pull 並對接。
- [ ] 公司端繼續按 `docs/MES_MENU_FUNCTION_INVENTORY.md` 逐項讀 WinForms Form/Service/Core，完成 UI 和規格後再交 API/CREATE SQL，不以圖片替代程式碼調查。

### QC211 二次檢驗抽樣計畫（公司端 2026-11-17）

- [ ] 家用端 2026-12-02 唯讀核對 PostgreSQL 全 schema，`TBLQCSAMPLINGFOR2NDINSP` 無同名或去底線別名 relation；repo migration 無表名命中。未讀業務列、未修改遠端。
- [ ] 此表 Oracle table/index DDL、10 欄、5 個 NOT NULL、defaults、無 PK/FK 與四欄唯一索引已交，不重交 DDL；請補逐文字欄 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`、資料庫字元集與來源版本，以及完整 trigger dictionary（若無請附零筆及查詢範圍），供家用端核對 BYTE／CHAR 映射後規劃 migration；不需業務列或憑證。

- [x] 直接對照 frmSamplingFor2ndInsp / Define 的 WinForms、Designer、wsQC、clsQCBasis；記錄主 Grid、查找條件、Add/Edit/Delete/Copy、一般/Wafer plan lookup 與必填規則。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護設定唯讀查 MESTEST.TBLQCSAMPLINGFOR2NDINSP 的欄位、constraints 與 indexes；取得五個 NOT NULL、唯一索引鍵序，確認沒有 PK/FK；未讀業務列、未執行 Oracle DDL、未輸出憑證。
- [x] 建立 /YMES/QC/SecondInspectionSampling Vue 3 DEV 頁、QC 三層選單/route、功能規格、Oracle source DDL、PostgreSQL Create SQL 參考與家用 API/schema handoff。
- [x] DEV 頁支援篩選、選取、多筆刪除、Add/Edit/Copy、operation/QC item/plan picker、Apply/Confirm、唯一鍵檢查及獨立 localStorage 假資料；色系使用 KD 黃橘色。
- [x] 更新模組索引、DB metadata 查詢紀錄與兩台電腦 TODO。來源的 Edit Service/Core DataStamp/稽核參數不一致，已列為家用端 API 決策項。
- [ ] 未執行 build、測試或瀏覽器驗收；家用端需先核對 live schema/migrations 並完成 QC211 API，之後公司端 pull 驗收。
- [x] 下一個功能 QC212 計量品管項目群組已完成公司端 UI/spec handoff；接續依 MES_MENU_FUNCTION_INVENTORY.md 處理 QC213 計數品管項目群組。

### QC201 計數品管項目（公司端 2026-11-17）

- [x] 直接閱讀 `frmQCItemForAttributes`、`frmQCItemForAttributesDef`、`frmQCItemReason` 及共用 `QC_ItemParameter`、`QC_ItemFactor`、`QC_ItemOp`、`QC_SamplePlanChange`、`QC_SamplingParameterSimulation` WinForms 原始碼，核對主畫面、雙清單、狀態/簽核/刪除限制、欄位與按鈕事件；資料表行為依 wsQC/clsQCBasis 追查。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，經本機受保護連線直連 MESTEST 唯讀查主表、四張直接子表及刪除流程關聯物件的 DDL、欄位 nullable/default、PK/index/constraint；沒有讀 MES 業務列、沒有在 Oracle 執行 DDL，連線秘密未輸出。
- [x] 建立 Oracle source DDL `database/reference/mestest_qc_item_attributes_source_ddl.sql` 與四張直接維護子表的 PostgreSQL CREATE 參考 `mestest_qc_item_attributes_create.sql`；主表 CREATE 沿用 MTL 共用 SQL，其他刪除關聯表不整批重建。
- [x] 新增 `/YMES/QC/AttributeQcItem` Vue DEV 頁、QC 品質資料三層選單與 `QCITEM_A` 路由；主 Grid、四狀態、Add/Edit/Copy/Apply/Confirm、刪除/核准、Parameter/Factor/Reason/SamplePlanChange 及 Simulation 畫面可用 localStorage 假資料互動，欄位採 KD 淡黃色系。
- [x] 續讀共用 `QC_ItemOp` Form/Service 行為並補 Vue 左右雙清單、InLine/OffLine、ExecuteOrder、FAI/IPQC/PQC；僅已簽核可修改，LotIsValid=0 禁止新增 InLine，InLine 確認前檢查至少一種檢驗時機。
- [x] 新增 QC201 規格、規格索引列、Oracle 查詢紀錄及家用端 schema/API handoff；已將 SPK/ZKT/KYT 顯示差異與正式 ValueList 來源列入 API options 契約。
- [ ] Plan/Rule/MClass 查找鈕仍是簡化選取器；Production API 選項由家用端提供。未執行 build、測試或瀏覽器驗收。
- [ ] 未執行 build、測試或瀏覽器驗收。Production schema/API、權限、Issue Job、引用檢查由家用端依 `todolist_homepc.md` 接手；完成後公司端 pull 並對接驗收。
- [ ] 家用端接手後發現的原生 provider／分支證據缺口，集中依本檔頂部「QC201／QC202 公司端來源補交」處理；已有主表／子表 DDL 不重交，不將家用端 API／部署事項列為公司端來源工作。
- [ ] QC201 UI 完成後，依功能目錄選下一個尚未完成 Function；不可把功能佔位頁計為完成。

### QC112 品質原因產品指導書（公司端 2026-11-17）

- [x] 對照 `frmReasonPrdSOPFile`、`frmReasonPrdSOPFileMaintain`、`frmReasonPrdSOPFileImport` 及 Designer；記錄已核准原因載入、選列即載入關聯、產品查找條件、左右移動、檔案上傳/移除、範本下載及逐列匯入進度。
- [x] 以 PowerShell 5.1 + Oracle.ManagedDataAccess 透過受保護連線唯讀取得 `TBLQCREASONPRDSOPFILE` DDL/欄位/PK/index/FK 字典；僅 PK `(REASONNO,PRODUCTNO)`，無 FK/DataStamp/額外索引；未讀業務列或在 Oracle 執行 DDL。
- [x] 建立 `/YMES/QC/ReasonProductSOPFile` Vue DEV 頁與 QC 三層選單/路由，支援原因/關聯雙 Grid、Maintain、Import、localStorage 假資料及 API 呼叫契約；新增 QC112 規格、Oracle source DDL、PG CREATE 參考及本段 handoff。
- [x] 舊 `DataImporter.QCItemRPDReasonSOPFileImporter` 實作不在來源樹，已把 checker 及共用檔案刪除語義列為家用端查證項。Web 匯入改為選取工作簿與附件，再按 FileName 配對，不允許用戶端路徑被 API 當伺服器路徑讀取。
- [ ] 家用端已建立 QC112 PostgreSQL schema/API 並部署；請 pull 最新 main，以已登入正式環境開啟 `/YMES/QC/ReasonProductSOPFile`，核對原因/產品清單、附件新增/移除、XLS/XLSX/CSV 匯入、範本下載及錯誤顯示。Production API 使用登入保護；目前不含 FunctionKey 專屬 ACL（專案角色權限暫不處理）。
- [ ] 舊 `QCItemRPDReasonSOPFileImporter` 不在來源樹；若從 MES 原生程式確認到目前 API 未涵蓋的 checker/business 規則，請提供具體規則給家用端補齊。API 不會把工作簿 FilePath 當伺服器路徑使用。
- [ ] 下一個功能依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 排序，對照 WinForms Form/Designer/Service/Core 後繼續。

### QC110 特殊主檔維護（公司端 2026-11-17）

- [x] 對照 `frmSpecialBasisMaintain`/Designer、`wsSYS.LoadMesParameter/LoadMesParameterRef/LoadTablesConstraints`、`wsQC.UpdFactorMaintain` 與共用 Core；確認 ParameterClass=0、選列自動載入、動態 Grid、80px 按鈕欄、欄位名稱驗證、大小寫、必填黃色格、Import/Paste、整表 Save 與放棄變更提示。
- [x] 新增 `/YMES/QC/SpecialBasisMaintain` Vue DEV 頁、QC 基本資料三層選單、QC110 規格與獨立 `special-basis-maintain` API handoff。DEV 假資料與 QC109 隔離；正式資料仍由 API metadata 驅動。
- [x] QC110 與 QC109 共用既有 `TBLSYSMESPARAMETER`/`FC_%` 結構，沿用已查 Oracle source DDL 與 PostgreSQL CREATE 參考；本次不需新 DDL，也未查詢 MES 業務列。
- [ ] 未執行 build/test/瀏覽器驗收。家用端需比對 YMES live schema 並實作 FunctionKey QC110 的 class=0 參數清單、資料載入、欄位驗證、Excel preview 與交易式整表保存；完成後公司端 pull 並驗收 Production API。
- [ ] 下一步依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 核對尚未完整遷移的下一個 Function，直接對照 WinForms Form/Service/Core 再繼續。

### QC109 要因資料維護（公司端 2026-11-17）

- [x] 對照 `frmQCFactorMaintain`、`wsSYS.LoadMesParameter/LoadMesParameterRef/LoadTablesConstraints`、`wsQC.UpdFactorMaintain`、`clsSYSMesParameter`、`clsQCBasis.UpdFactorMaintain_ArrayBinding`，確認參數篩選、動態 Grid、nullable 欄位底色、新增/編輯/刪除暫存、整表 Save、CSV/XLS Import、Clipboard Paste、離開提示與狀態列。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess、本機受保護連線唯讀取得 `TBLSYSMESPARAMETER` 與本次 `TableName LIKE 'FC_%'` 的三張來源表 `FC_POSIONLIST`、`FC_QCFORMCALLBACKITEMMAP`、`FC_THICKNESS` 的 DBMS_METADATA table/index DDL、ALL_INDEXES、ALL_CONSTRAINTS；未讀業務列，未在 Oracle 執行 DDL。
- [x] 建立 Oracle source DDL、PostgreSQL CREATE 參考、`/YMES/QC/FactorMaintain` Vue DEV 頁、QC 基本資料選單/路由、QC109 規格及家用端 API/schema handoff。DEV 僅使用三張表的 DEMO schema/假資料，正式環境由 API metadata 驅動。
- [ ] QC201／QC202 所需 MES Parameter Reference 的缺少契約集中於本檔頂部來源補交；補到本模組／QC110 既有 MD 供共用，不另建第二份 enum 或 provider 規格。
- [ ] 尚未執行 build/test/瀏覽器驗收；家用端先核對 YMES `TBLSYSMESPARAMETER`/`FC_*` 表，再依 QC109 handoff 建立必要 migration 與 FunctionKey QC109 的安全動態資料 API。QC110 已完成公司端 UI/規格，待家用端完成 API/schema 後再對接。

### QC108 計量品管法則基本資料（公司端 2026-11-17）

- [x] 依 `frmQCRuleBasis`/Def、wsQC、`clsQCBasis`、`clsBasis_UPD` 對照主 Grid、四狀態、RuleType、七種 RuleOption、RuleNo/RuleSerial、DataStamp、刪除/核准與 Issue Job。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護設定唯讀取得 `MESTEST.TBLQCRULEBASIS` table/index DDL 與 ALL_CONSTRAINTS；RuleSerial 為唯一 PK，僅 PK unique index，無 FK/額外索引；未讀業務列、未在 Oracle 執行 DDL。
- [x] 建立 Oracle source DDL、PostgreSQL CREATE 參考、`/YMES/QC/VariableRuleBasis` Vue DEV 頁、選單/路由、QC108 規格及家用端 API/schema handoff。RuleOption UI/Oracle 代碼映射、舊 Other=9、FunctionName 目錄來源均已記錄。
- [ ] 尚未執行 build/test/瀏覽器驗收；家用端核對 YMES schema/migration 並實作 API/ValueList/FunctionName options 與 Issue Job。QC110 公司端頁面與規格已完成。

### QC107 計數判別法則基本資料（公司端 2026-11-17）

- [x] 依 `frmQCAttRuleBasis`/Def、wsQC、`clsQCBasis`、`clsBasis_UPD` 對照主/明細雙 Grid、RuleNo LIKE、四狀態、ComponentCollect、Action/ReasonType/ReasonLevel、三種 RuleType、複製、刪除及 Issue Job 簽核行為。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護連線唯讀查 `TBLQCATTRULEBASIS`、`TBLQCATTRULEDETAIL`、共用查找 `TBLQCAQL` 的 table/index DDL 及 ALL_CONSTRAINTS；已確認複合 PK、沒有外鍵/其他索引、沒有 DataStamp；未讀業務列或在 Oracle 執行 DDL。
- [x] 建立 Oracle source DDL、PG CREATE 參考、`/YMES/QC/AttributeRuleBasis` Vue 主從 DEV 頁、選單/路由、QC107 規格及家用端 API/schema handoff。自訂 AQL 依 `SysInfo/UserDefineAQL`，選項來自 TBLQCAQL。
- [ ] 尚未執行 build/test/瀏覽器驗收；家用端核對 YMES 共用 TBLQCAQL/既有 QC104–QC106 API 與 schema，依待辦開發；QC108 已完成，公司端下一項接續 QC110「特殊主檔維護」。

### QC106 品質原因基本資料（公司端 2026-11-17）

- [x] 依 WinForms `frmReasonBasis`/Def、wsQC、`clsQCBasis`、`clsBasis_UPD` 對照清單、CRUD、複製、ReasonType ValueList、QC105 子類別查找、Issue Control、Issue Job 簽核與 DataStamp 規則。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess，經本機受保護連線唯讀取得 `MESTEST.TBLQCREASONBASIS` table/index DDL 與 ALL_CONSTRAINTS；ReasonNo 為 PK，僅 PK unique index，無 FK/額外索引；未讀業務列、未在 Oracle 執行 DDL。
- [x] 建立 Oracle source DDL、PostgreSQL CREATE 參考、`/YMES/QC/ReasonBasis` Vue DEV 頁、QC 基本資料選單/路由、QC106 規格及家用端 API/schema handoff。ReasonType 正式選項須由 MES ValueList API 提供；子類別查找只顯示同類別且 IssueState=2。
- [ ] 家用端唯讀核對：YMES 主表已存在但 QC105 子類別與 `TBLSYSVALUELIST` 均無同名 relation。QC105 的原生表／索引 DDL、PK／constraints 與 PG CREATE 已交，**不重交這些檔案**；請只補 QC105 與 QC106 各文字欄位的 `CHAR_USED`／`CHAR_LENGTH`、資料庫字元集及對應 BYTE/CHAR 語意，若已有逐欄 artifact 請指出路徑。
- [ ] 請補 `TBLSYSVALUELIST` 同版原生 DDL／逐欄 metadata、PK／索引／trigger，以及 `TBLQCREASONBASIS.REASONTYPE` 和 `TBLQCREASONSUBTYPEBASIS.REASONTYPE` 的正式 ValueList provider／值／語系／排序／缺值規則。QC201 已有共用 ReasonType provider 待辦；若共用請引用同一交付，只補 QC105／106 的鍵與差異，不重複製作。不要使用 DEV 假標籤或其他表的 ReasonType 作代替。
- [ ] 已交 Issue Control／Job 流程摘要不需重交；請補 QC106 可編輯欄位控制設定來源、`REASON BASIS` 有／無 Job 時的原生交易與通知／失敗處理、刪除／退用對 QC112／QC201 等引用的來源規則，以及 FunctionKey QC106／資料範圍授權契約；附去識別化合成案例。公司端只查原生來源，不需連 YMES PostgreSQL、提供業務資料或憑證。
- [ ] 尚未執行 build/test/瀏覽器驗收；家用端依待辦核對 YMES live schema 並實作 API。QC107 已完成；公司端下一項接續 QC110「特殊主檔維護」。
### QC105 品質原因子類別資料（公司端 2026-11-17）

- [x] 依 WinForms `frmReasonSubTypeBasis`/Def、wsQC、`clsQCBasis`、`clsBasis_UPD` 對照查詢、欄位、ValueList、CRUD、Copy、Issue Control、刪除及 Issue Job 簽核規則。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護設定唯讀查 `MESTEST.TBLQCREASONSUBTYPEBASIS` table/index DDL 與 ALL_CONSTRAINTS；ReasonSubType 為 PK，只有 PK unique index，沒有 FK/額外索引；未讀業務資料、未在 Oracle 執行 DDL。
- [x] 建立 Oracle source DDL 與 PostgreSQL CREATE 參考；完成 `/YMES/QC/ReasonSubTypeBasis` Vue DEV 頁、QC 基本資料選單/路由、QC105 規格、DB 查詢來源及家用端 API/schema handoff。ReasonType 的 DEV 選項有標示 DEMO，正式環境需由 ValueList API 供應。
- [ ] 未執行 build/test/瀏覽器驗收；家用端比對 live schema 並完成 API；QC106、QC107 已完成；公司端接續 QC110「特殊主檔維護」。

### QC104 Wafer 抽樣計劃（公司端 2026-11-17）

- [x] 對照 `frmSamplingPlan_Wafer`/Def、wsQC、`clsQCBasis`/`clsBasis_UPD`：四狀態、PlanNo 查詢、六種可見 SampleType、區間/區域明細、CRUD/Copy/Approve/View、DataStamp、Issue Job 與首錯停止流程。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 透過本機受保護設定唯讀查 `TBLQCSAMPLINGPLAN_WAFER`、`TBLQCSAMPLINGRANGE`、`TBLQCSAMPLINGAREA_WAFER` table/index DDL、ALL_CONSTRAINTS；主檔 PK PlanNo、Area PK (PlanNo,Area)、Range 無 PK/index、沒有 FK；未讀業務列，未在 Oracle 執行 DDL。
- [x] 建立 Oracle source DDL、PostgreSQL CREATE 參考、`/YMES/QC/SamplingPlanWafer` Vue DEV 頁、QC → 基本資料選單/路由及 QC104 規格/家用端 API/schema handoff。AQL DEV options 為假資料；正式 API 對照 `wsSYS.LoadMesParameterRef`。
- [ ] 未執行 build/test/瀏覽器驗收；家用端先核對 `TBLQCSAMPLINGRANGE` 與 QC103 共用表的既有 schema/API，再依待辦實作 QC104；QC105–QC107 已完成；公司端下一項為 QC110「特殊主檔維護」。


### QC103 抽樣計劃（公司端 2026-11-17）

- [x] 對照 `frmSamplingPlan`/`frmSamplingPlanDef`、wsQC、`clsQCBasis`/`clsBasis_UPD`：四狀態與 PlanNo 查詢、PlanType 動態參數、ADD/EDIT/DEL/Copy/Approve、DataStamp、Issue Job、Simulation 入口及多筆首錯停止規則。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經既有受保護連線唯讀取得 `MESTEST.TBLQCSAMPLINGPLAN`、`TBLQCSAMPLINGPARAMETER` table/index DDL 與 ALL_CONSTRAINTS；兩表各有 PK index，沒有 FK/額外索引。未讀業務列、未在 Oracle 執行 DDL、未輸出憑證。
- [x] 建立兩表 Oracle source DDL 與 PostgreSQL CREATE 參考；新增 `/YMES/QC/SamplingPlan` DEV 頁、QC → 基本資料選單/路由、QC103 規格、家用 API/schema handoff。
- [x] DEV UI 有主檔/參數編輯、狀態篩選、查詢、複製、簽核、刪除、套用及 Simulation 操作；本地 Simulation 只示範 Fixed Sample Size，其餘由正式 API 使用 Core 規則計算。
- [ ] 未執行 build/test/瀏覽器驗收；QC104、QC105 已完成，QC106、QC107 已完成；公司端接續 QC110「特殊主檔維護」。


### QC102 抽樣計劃設定_1916（公司端 2026-11-17）

- [x] 對照 `frmSampling1916`/`frmSampling1916Def`、wsQC、`clsQCBasis` 與 `clsBasis_UPD`：全表載入、Attributes/Variables 前端切換、欄位顯示、複合鍵、驗證、ADD/EDIT/DEL/Copy/Apply 與多筆刪除首錯停止行為。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 使用既有受保護連線，直連唯讀取得 `MESTEST.TBLQCSAMPLING1916` table/index DDL 與 ALL_CONSTRAINTS；確認四個 NOT NULL、唯一 index `(SamplingType,MinNum,MaxNum,SLevel)`，沒有 P constraint、FK 或其他 index。未讀業務列、未執行 Oracle DDL、未輸出憑證。
- [x] 建立來源 DDL 與 PostgreSQL 空表 CREATE 參考；新增 `/YMES/QC/Sampling1916` DEV 頁、QC → 基本資料選單/路由、QC102 規格及家用 API/schema handoff。
- [x] 更新規格索引、資料庫查詢來源紀錄及兩台電腦待辦。DEV 假資料限開發預覽 localStorage。
- [ ] 未執行 build/test/瀏覽器驗收；QC103–QC105 已完成，QC106、QC107 已完成；公司端接續 QC110「特殊主檔維護」。


### QC101 抽樣表格（公司端 2026-11-17）

- [x] 對照 frmSamplingTable、frmSamplingTableDef、frmSamplingTableCopy、wsQC 與 clsQCBasis/clsBasis_UPD，整理查詢、複合鍵、範圍驗證、Apply、單列 Copy、整表 Copy 的部分成功行為。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 透過受保護設定唯讀查得 MESTEST.TBLQCSAMPLINGTABLE table/index DDL 及 ALL_CONSTRAINTS；確認複合 PK (SAMPLINGTABLE, MINNUM, MAXNUM)、唯一 PK index、四個 NOT NULL、無 FK/其他索引。未讀業務資料，未在 Oracle 執行 DDL，未輸出憑證。
- [x] 新增 PostgreSQL 空表 CREATE 參考、/YMES/QC/SamplingTable Vue DEV 畫面、QC → 基本資料 → 抽樣表格 fallback 選單與 API/schema handoff 規格。
- [x] 更新 QC 規格索引、資料庫來源紀錄與兩台電腦待辦；未執行 build/test/瀏覽器驗收。
- [x] QC102–QC107 已完成；公司端接續 QC110「特殊主檔維護」，依 MES_MENU_FUNCTION_INVENTORY.md 檢查 WinForms Form/Service、資料表及邏輯。
### QC111 8D 原因基本資料（公司端 2026-11-17）

- [ ] 家用端以 PPK／SSH 唯讀 catalog 確認 `TBLQCREASONBASIS_8D`、`TBLQCREASONSUBTYPE_8D` 及 `TBLSYSVALUELIST` 在正式 PostgreSQL 全 schema 無同名／去底線別名；非 8D `tblqcreasonbasis` 存在且 app 有 SELECT，但不能代替 8D 表。未讀業務列或修改遠端。
- [ ] 兩張 8D 表 Oracle DDL 與 PG CREATE-only 已交，請勿重交；請補同源同版四則資訊：逐欄 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`、charset／鍵值 collation、constraint／index／trigger 原始 dictionary（含明確零筆）及來源版本。歷史交接記載只有 PK index、無 FK，仍需原始結果可追溯。
- [ ] `TBLSYSVALUELIST` 結構沿 QC105／QC106 共用待辦，不重複索取；請補 QC111 專用 `TBLQCREASONBASIS_8D.REASONTYPE` 的 provider／語系／排序／缺值及功能／資料 ACL 契約，必要時用去識別合成案例，不提供憑證或業務列。

- [x] 從 8D 原因基本資料 WinForms Form、兩個 Def Form、wsQC 與 clsQCBasis 整理雙 Grid、欄位、查詢、狀態、CRUD、複製、刪除、核准與 Issue/Job 流程。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 的既有受保護連線，直接唯讀查 MESTEST.TBLQCREASONBASIS_8D、TBLQCREASONSUBTYPE_8D 的 DBMS_METADATA DDL、欄位 NULL/default、PK、unique index 與 FK；確認僅 PK index、沒有 FK。未讀 MES 業務列、未在 Oracle 執行 DDL、未輸出憑證。
- [x] 建立 Oracle source DDL 與 PostgreSQL 空表 CREATE 參考，檔案位於 database/reference/mestest_qc_8d_reason_source_ddl.sql、mestest_qc_8d_reason_create.sql。
- [x] 新增 Vue 雙 Grid DEV 頁 web/src/components/Qc8DReasonBasisMaster.vue，建立 QC → 基本資料 → 8D 原因基本資料 fallback 選單及 /YMES/QC/8DReasonBasis；包含四狀態、查詢、主/明細 CRUD/Copy/Approve、KD 黃色輸入欄及 localStorage 假資料。
- [x] 新增 docs/modules/QC/8D原因基本資料.md，記錄 Oracle 欄位、WinForms/Form/Service/Core 邏輯、Issue Job 簽核、刪除孤兒明細行為及 API/schema handoff；更新規格索引、資料庫連線紀錄及兩台電腦 TODO。
- [ ] 未執行 build/test/瀏覽器驗收。ReasonType 代碼與繁中資源已直接查證；DEV approval 只模擬無簽核 Job 的直接核准分支，Production 必須實作 Issue/Job。
- [x] 原先排定的下一項為 QC406；確認目錄後完成 QC406，再按功能目錄接續完成 QC407「最後處理群組（FINAL GROUP）」。

### QC406 第一處理群組（公司端 2026-11-17）

- [ ] 家用端確認正式 PG 缺 `TBLQCFIRSTGROUP`；既有 Oracle DDL 不需重交。請補 MESTEST 此表逐欄 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH` 與資料庫 character set、完整 constraint/index（含欄位順序、唯一性）及 trigger 清單／無 trigger 證據，供家用端建立符合來源的空表。已記錄只有 PK index、無 FK 的摘要仍保留，請補可核對 metadata 而非重新索取 DDL。
- [ ] `FIRST GROUP` 無 Job/detail 直啟用、有流程建 Issue 的摘要已有；請補可移植的 Issue/Job 實作或必要 source excerpt、批次交易／callback／附件通知失敗補償，以及 QC406 功能與資料範圍授權依據。
- [x] 修正 QC 選單功能識別：FunctionNo `FIRST GROUP` / FunctionKey `QC406`；`FINAL GROUP` 才是 QC407。
- [x] 對照 `frmFirstGroup`、`frmFirstGroupDef`、`wsQC`、`clsHoldBasis`、`clsBasis_UPD`，整理狀態篩選、複合鍵、查找來源、多 OP 批次新增/複製、`OPNo='*'`、刪除、DataStamp 與 `FIRST GROUP` Issue Job 簽核。
- [x] 用 PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀查得 `TBLQCFIRSTGROUP` DDL、欄位 nullable/default、複合 PK、unique index 與 FK；並查核三張已存在查找表的 key/必要欄位。未讀業務資料，未執行 Oracle DDL，未輸出憑證。
- [x] 建立來源 DDL、PostgreSQL 空表 CREATE、Vue DEV 畫面 `/YMES/QC/FirstGroup`、規格文件及家用端 API/schema handoff；更新 DB 連線紀錄與索引。
- [ ] 未執行 build/test/瀏覽器驗收；DEV 核准僅模擬無簽核流程直接轉 Active。
- [x] 下一個功能 QC407「最後處理群組（FINAL GROUP）」已於本次完成，詳見下節。

### QC407 最後處理群組（公司端 2026-11-17）

- [ ] 家用端確認正式 PG 缺 `TBLQCFINALGROUP`；已有 Oracle DDL，請勿重交。請補逐欄 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`、資料庫 character set、完整 constraint/index（欄位順序、唯一性）及 trigger 清單／無 trigger 證據；既有僅 PK index／無 FK 摘要保留。
- [ ] `Final GROUP` 的無 Job/detail 與有流程摘要已有；請補可移植 Issue/Job 實作或必要 source excerpt、批次交易／callback／附件通知失敗補償與 QC407 功能／資料範圍授權依據。
- [x] 對照 `frmFinalGroup`、`frmFinalGroupDef`、`wsQC.LoadFinalGroup*`/`*FinalGroup`、`clsQCBasis` 與 `clsBasis_UPD`；記錄四狀態篩選、複合鍵、查找、多 OP 新增/複製、`OPNo='*'`、刪除、DataStamp、Issue Job 與附件/通知流程。
- [x] 使用既有受保護連線，PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀取得 `TBLQCFINALGROUP` DDL、欄位/null/default、PK/index/FK；確認無 FK、只有複合 PK unique index。未讀業務列、未在 Oracle 執行 DDL、未輸出憑證。
- [x] 建立 Oracle source DDL、PostgreSQL 空表 CREATE、Vue DEV 頁 `/YMES/QC/FinalGroup`、QC → 異常設定 → 最後處理群組路由、規格文件及家用 API/schema handoff；共用 QC406 lookup table 定義。
- [x] 保留核准 Job Map key 的原始字串 `Final GROUP`，與 FunctionNo `FINAL GROUP` 明確區分。
- [ ] 未執行 build/test/瀏覽器驗收；DEV 核准僅模擬沒有 Job/Detail 時直接轉 Active。
- [x] 下一個功能 QC404「異常說明（HOLD DESCRIPTION）」已於本次完成，詳見下節。

### QC404 異常說明（公司端 2026-11-17）

- [ ] 已有 `TBLQCHOLDDESCRIPTION` Oracle table/index DDL、10 欄、PK、非唯一 MClassNo index 及無 FK，不重交；請僅補逐欄 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`、Oracle charset／來源版本及完整 trigger 字典（含有無項目與查詢範圍）。另請補 state 2 的 `ExeIssueControl` 欄位 EditFlag 決定、QC404 Function 權限，以及 `HOLD DESCRIPTION` Job／Detail 查找、Issue 建立、核准／退回、附件／通知的實際服務與交易合約；請用去識別合成案例，不需業務資料或憑證。
- [x] 對照 `frmHoldDescription`、`frmHoldDescriptionDef`、`wsQC`、`clsHoldBasis` 與 `clsBasis_UPD`；整理單 Grid、四狀態、MClassNo 查詢、GUID 主鍵、唯讀欄位、複製/套用、刪除、DataStamp 與 `HOLD DESCRIPTION` Issue Job/附件通知規則。
- [x] 用既有受保護連線，PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀查得 `TBLQCHOLDDESCRIPTION` table/index DDL、欄位/null/default、PK/index/FK。確認 PK 為 HoldDescriptionID、MClassNo 有非唯一索引、沒有 FK；未讀業務列、未執行 Oracle DDL、未輸出憑證。
- [x] 建立 Oracle source DDL、PostgreSQL 空表 CREATE、Vue DEV 頁 `/YMES/QC/HoldDescription`、QC → 異常設定 → 異常說明三層選單、功能規格及家用端 schema/API handoff。
- [ ] 未執行 build/test/瀏覽器驗收；DEV 核准只模擬無 Job/Detail 時直接轉 Active。
- [x] QC405「異常處理群組（HOLD DISP GROUP）」已完成，詳見下節。

### QC405 異常處理群組（公司端 2026-11-17）

- [ ] 家用端確認正式 PG 缺 `TBLQCHOLDDISPGROUPBASIS`；已有 QC406 lookup Oracle DDL，請勿重交。請補此表逐欄 `CHAR_USED`／`CHAR_LENGTH`／`DATA_LENGTH`、資料庫 character set、完整 constraint/index（欄位順序、唯一性）及 trigger 清單／無 trigger 證據，供 QC405／406／407 共用。
- [ ] `HOLD DISP GROUP` 簽核流程與 GroupType 5/6／AgentOf 摘要已有；請補可移植 Issue/Job 與代理人同步實作或必要 source excerpt、批次交易／callback／通知失敗補償及 QC405 功能／資料範圍授權依據。
- [x] 對照 `frmHoldDispGroupBasis_THEIL_BU1`（來源 Form 位於 QC_HoldDispGroupBasis 專案）、`frmHoldDispGroupBasisDef`、`wsQC`、`clsHoldBasis`、`clsBasis_UPD`；完成上方群組 Grid 與下方三 Grid 人員分配版面、四狀態/GroupNo 查詢、CRUD/Copy/Delete/Approve、主處理/CC 切換、代理成員同步及 DataStamp/Issue Job 規格。
- [x] 直接沿用已由 PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀查得的兩張 Oracle DDL：`TBLQCHOLDDISPGROUPBASIS` 在 QC406 lookup source DDL，`TBLUSRUSERGROUP` 在設備工程群組成員 source DDL；其 PostgreSQL 空表 CREATE 參考已存在。沒有新表或新 CREATE SQL 要交付。
- [x] 新增 Vue DEV 頁 `web/src/components/QcHoldDispGroupMaster.vue`，建立 QC → 異常設定 → 異常處理群組與 `/YMES/QC/HoldDispGroup`；加入四狀態、群組 CRUD/Copy、組員多選移動、Type 5 主處理/Type 6 CC、套用式儲存及 localStorage DEV 假資料。
- [x] 新增 `docs/modules/QC/異常處理群組.md`，記錄 Form/Service/Core、兩張表與 DDL 參照、精確 `HOLD DISP GROUP` Issue key 及 Production API/schema handoff；同步索引、DB 查詢紀錄與家用端 TODO。
- [ ] 未執行 build、test 或瀏覽器驗收。DEV 核准只演示 0→2；Production 必須依 Issue/Job 處理。家用端比對 live schema/migrations 後實作 API；不可在 MES Oracle 執行 CREATE。
- [x] QC403「異常原因基本資料（HOLDITEM BASIS）」已完成公司端 DEV UI、WinForms 規格與 Oracle/PG CREATE 參照，詳見下節。

### QC403 異常原因基本資料（公司端 2026-11-17）

- [x] 對照主清單/Def/匯入 Form、HoldItemDataImporter、wsQC、clsHoldBasis；完成四狀態與三欄查詢、欄位/lookup、CRUD/Copy/Delete/Approve、DataStamp、HoldSystem、OCAP/通知群組及 Excel 匯入規則。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 既有受保護唯讀連線，查得 MESTEST.TBLQCHOLDITEMBASIS DBMS_METADATA DDL、欄位 NULL/default、PK/index/FK。只有 HoldItemNo PK unique index，沒有其他 index/FK；未讀業務列，未在 Oracle 執行 DDL，未輸出憑證。
- [x] 新增 Oracle source DDL 與 PostgreSQL 空表 CREATE：`database/reference/mestest_qc_hold_item_basis_source_ddl.sql`、`mestest_qc_hold_item_basis_create.sql`。
- [x] 新增 Vue DEV 頁 `web/src/components/QcHoldItemBasisMaster.vue`，路由 `/YMES/QC/HoldItemBasis`；含查詢、四狀態 Grid、CRUD/複製、欄位 picker、核准/刪除及 CSV 假資料匯入。
- [x] 新增 `docs/modules/QC/異常原因基本資料.md`，更新規格索引、DB 連線查詢紀錄及 home/office TODO；正式 API、Issue Job 與 `.xls/.xlsx` 匯入由家用端接手。
- [ ] 未執行 build、test 或瀏覽器驗收。DEV 核准僅模擬無 Job/Detail 的 0→2；已簽核/不使用欄位權限仍需家用端對接 IssueControl 規則。
- [x] QC401「主分類基本資料」已完成公司端 DEV UI 與 WinForms/Service/Core 規格，詳見下節。
- [x] QC402「次分類基本資料」已完成公司端 DEV UI、WinForms/Service/Core/Importer 規格與 Oracle DDL/PostgreSQL CREATE 交接，詳見本檔 QC402 區段。
- [ ] 下一項依功能目錄與未遷移頁面，接續尚未完成的 MES Function。

### QC401 主分類基本資料（公司端 2026-11-17）

- [x] 讀取 frmMClassBasis、frmMClassBasisDef、wsQC 與 clsHoldBasis；確認四狀態、MClassNo 查詢、Grid 欄位、Def 表單、Copy/Apply、批次 Delete/Approve、DataStamp 和 MCLASS BASIS Issue Job 規則。
- [x] TBLQCMCLASSBASIS Oracle source DDL 與 PostgreSQL CREATE SQL 已由先前 PowerShell 5.1 + Oracle.ManagedDataAccess 直連查得並與 QC406 共用，不新增重複 DDL/CREATE 檔；MClassNo 為 PK，僅 PK unique index，無 FK/額外索引。
- [x] 新增 Vue DEV 頁 web/src/components/QcMClassBasisMaster.vue；加入三層 fallback menu、FunctionNo MCLASS BASIS / FunctionKey QC401 和 /YMES/QC/MClassBasis 路由。表格標頭與欄位使用 KD 黃色系；同步修正 QC403 藍色 Grid 表頭。DEV localStorage 假資料含四種狀態。
- [x] 新增 docs/modules/QC/主分類基本資料.md，更新公司/家用 TODO、兩份功能索引及 Oracle 連線紀錄；家用端僅需核對 live schema，缺表才建立 migration。
- [x] 找到並對照獨立 frmMClassDataImport 與 DataImporter.MClassDataImport。確認 NPOI 第一工作表、首列跳過、前兩欄、distinct pair、MClassNo 大小寫不敏感去重、每編號獨立部分成功及結果 Grid；更新 QC401 規格與 Home API 契約。正式範本二進位檔未在來源樹找到，Production 需沿用系統 template storage。
- [ ] 未執行 build、test、瀏覽器驗收或 YMES PostgreSQL 查詢。家用端 API、schema 比對與正式 Issue Job 仍待完成。

### EQP B_EQP AUTOLOADER SETUP 設備 AutoLoader 格式檔設定（2026-11-17）

- [x] 已確認舊 WinForms source tree 有完整原始碼：`Industry_Base/MESWin_Industry_Base/EQP/EP_B_EQPAutoLoaderSetup/`，並對照主畫面/編輯器/Default、相關子表單、`wsEQP`、`clsEQP` 及 `wsSYS` AutoLoader 檢查。先前 TODO 寫「找不到 Form」是錯誤，本次已修正認知。
- [x] 使用既有 Oracle 受保護設定，PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀取得 4 張表的 source DDL、欄位、NULL/default、PK/index/FK；未讀 MES 業務資料，也未在 Oracle 執行 DDL。
- [x] 加入 Vue DEV 頁 `web/src/components/EquipmentAutoLoaderSetupMaster.vue`，涵蓋三層選單、查詢/選取、完整可見欄位、格式腳本、CRUD/Copy/Default、5 個設定頁籤及 KD 黃色欄位。
- [x] 加入功能規格、Oracle source DDL、PostgreSQL 空表 CREATE 參考、規格索引與家用端 API/schema handoff。詳細差異與簡化項目見 `docs/modules/EQP/設備AutoLoader格式檔設定.md`。
- [ ] 未執行 build/test/瀏覽器驗收。家用端先完成 schema/API/migration 並部署後，公司端 pull 最新 main，逐欄對接 Production，再補完整 TestFile parser、公式/ValueList 與設備查找 UI。

### 2026-11-17 MTL ML101 物料供應商基本資料

- [ ] 請提供 `LoadMaterialVendorMapWithVendorName` 的原生完整查詢／比對依據，確認 VendorNo 大小寫敏感性、大小寫不同鍵是否可並存，以及對應供應商不存在時是否保留空名稱。家用端已將錯誤設備供應商 join 改為物料供應商表；目前沿用 `lower(vendorno)`，合成 `DUP`／`dup` 會使單一對應展開兩筆，正式語意未確認。

- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 透過本機受保護連線唯讀查得 `TBLMTLMATERIALVENDOR`、`TBLMTLMATERIALVENDORCONTACTOR` 完整欄位、NULL/default、主鍵、索引及 FK；沒有讀取 MES 業務資料或在 Oracle 執行 DDL。
- [x] 對照 `frmMaterialVendor`、主檔/連絡人 Def、`wsMTL`、`clsMTLBasis`，完成四狀態查詢、雙 Grid、CRUD/複製/多筆刪除/核准、連絡人 Mail、Issue/Job、audit 與 DataStamp 規格；新增 Oracle source DDL、PostgreSQL 空表 CREATE SQL 及獨立規格文件。
- [x] 新增 `web/src/components/MaterialVendorMaster.vue`，依 WinForms 雙 Grid 與 KD 黃色欄位完成 DEV localStorage 互動；新增 MTL fallback 三層選單與 `MTL VENDOR` 路由 `/YMES/MTL/MaterialVendors`。
- [x] 已將 API、schema、migration handoff 寫入 `todolist_homepc.md`；提醒家用端修正 material vendor map 名稱查詢誤 join EQP vendor 的問題。
- [ ] 未執行 build、test 或瀏覽器驗收；Production API/schema 待家用端完成後再對接與驗收。

### 2026-11-17 MTL ML102 物料類別資料

- [x] 對照 `frmMaterialType`、`frmMaterialTypeDef`、`frmMaterialGumType`、`frmMaterialProperty`、`wsMTL`、`clsMTLBasis`；整理畫面、狀態、CRUD、Copy GumHour、Property/MTL PROPERTY、固晶膠核准檢查與 GumHour 數值驗證。
- [x] 確認 Oracle DDL/PG CREATE SQL 已存在於 `mestest_mtl_master_*`，包含 MaterialType、Property、TypeQCItem、TypeAcclimation；此功能沒有新增 table/CREATE SQL。
- [x] 新增 `web/src/components/MaterialTypeMaster.vue`，建立 `/YMES/MTL/MaterialTypes`、`MTL TYPE` 動態/fallback 路由；包含狀態查詢、主 Grid、Add/Edit/Copy/Delete/Approve、Property 與 GumHour 視窗，Copy 會一併複製類別時效，核准後 GumHour 唯讀，DEV 假參數不代表正式系統參數值。
- [x] 更新 ML102 規格、索引及家用端 schema/API/Issue handoff。
- [x] 重新確認 origin/main 與公司端基線相同；已把 Copy 的單交易 API 契約與 GumHour POST/PUT 區分補進家用端待辦。
- [ ] 未執行 build、test 或瀏覽器驗收；Production API/schema 待家用端完成後再對接與驗收。

### 2026-11-17 MTL ML105 物料類別品管項目設定

- [x] 對照 `frmMaterialTypeQCItem`、`wsMTL`、`wsQC`、`clsMTLBasis`；確認前綴查詢、三種 QC 候選清單、雙向多選、類別範本儲存及同步至所有關聯物料/IQC 項目。
- [x] 確認 `TBLMTLTYPEQCITEM`、`TBLMTLQCITEM` 的 Oracle DDL/PG CREATE 已在 MTL reference 和 0013 migration；無新增 CREATE SQL。
- [x] 新增 ML105 Vue DEV 頁與三層 MTL 路由，並建立 Production API/transaction handoff 規格。
- [ ] 未執行 build、test 或瀏覽器驗收；等待家用端完成 API 後再接 Production endpoint。

- Oracle MESTEST 直接查詢已可用，資料字典可見 1,287 張表。查詢方式及憑證規則見 `docs/DATABASE_CONNECTION.md`。
- 2026-11-16 已用 PowerShell 5.1 + Oracle.ManagedDataAccess 查得 `TBLUSRUSERGROUP` 原始 DDL、6 欄 NULL/default、PK 與索引資訊；來源 DDL、空表 PostgreSQL CREATE SQL、設備工程群組規格及家用端待辦均已更新。
- 2026-11-16 已查得 `TBLSMDAREARELATION`、`TBLSMDSMTAREAEQPMAP` 原始 DDL、欄位/PK/索引/FK；SMD 空表 CREATE SQL 與設備群組規格已補齊。
- 設備群組 Vue 已依 WinForms 對齊：編號失焦轉大寫；查詢/狀態切換時清除不可見列選取，DEV 核准的 Issue flow 簡化已記錄。
- 2026-11-16 已從 WinForms/Service 確認配件類別選項表為 TBLEQPACCESSORYTYPE，Oracle 9 欄 DDL/PK 索引已直連核實；來源與空表 PostgreSQL CREATE SQL 已交付家用端。
- WinForms 正式選單目錄已查得 20 個 Module、601 筆 MenuItem、553 筆 Function；繁中第一層名稱取自 `D:\iMES\CSiMES\Customer\Production\MESClient\mesresource.zh-cht.resources`。完整 ModuleOrder、分類、FunctionNo、FormName、ExecutionFile 見 `docs/MES_MENU_FUNCTION_INVENTORY.md`。
- 公司電腦開工前已 pull GitHub `origin/main` 最新版本；家用端已部署 20 個模組的三層選單、物料子功能 API、設備供應商 API 與設備狀態 API。每次接續仍先 pull，並對照新 endpoint/options 的 Vue 呼叫契約與來源 WinForms。
- 作業站主表、群組明細及 Service 明確使用的 16 張子表，連同 3 張系統目錄表，共 21 張來源 DDL/空表 CREATE SQL 已交付；物料 8 張來源 DDL/空表 CREATE SQL 也已交付。檔案索引見 `docs/DATABASE_CONNECTION.md`、`docs/modules/OP/作業站主檔.md`、`docs/modules/MTL/物料主檔.md`。
- `TBLOPBASIS` 等 21 張作業站/系統表已確認每表一個 PK unique index，沒有額外獨立索引；本次查的 29 張 OP/系統/MTL 表沒有 Oracle FK constraint。PK/NOT NULL 保留在 CREATE SQL。
- `tblmtlmaterialbasis` 的 YMES bootstrap 已補齊 7 個來源 DEFAULT；多出的 7 個 YMES 欄位仍保留，等家用電腦比對實際 schema，不要自行刪除。
- 物料主檔及其子功能已有 DEV localStorage 互動雛形；物料匯入已補 CSV/`.xlsx` 預覽、9 欄解析、物料編號/名稱分組、結果列、開發範本下載及逐組假資料進度/取消；正式範本下載、`.xls` 預覽與群組 API 規則待家用端。詳細規格見 `docs/modules/MTL/物料資料匯入.md`。作業站子功能也有簡化 DEV 視窗。設備設定已有七個功能頁雛形。設備狀態的兩張刪除引用表 DDL、空表 PostgreSQL CREATE SQL、正式 ValueList 和繁中翻譯已於 2026-11-16 交付家用端；家用端仍需 migration 和 API 刪除檢查部署。其他頁面仍待逐項 WinForms 對照。
- 本次未執行 build 或測試；未完成整套 MES 遷移，也未把尚未完成功能標為正式上線。

## 2026-11-16 SMD SD104 區域基本資料公司端交接

- [x] Pull `origin/main` 最新版本，確認 `82de6f4` 為當前基準。
- [x] 從 `frmAreaBasis`、`frmAreaBasisDef`、`frmAreaLayout`、`frmNodeDef`、`wsSMD`、`clsSMDBasis` 邏輯完成 SD104 主 Grid/表單/狀態/核准/刪除規則整理；AddFlow 版面在 Vue 先做可操作簡化，差異已列規格。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 從既有受保護連線直查 `TBLSMDAREABASIS`、`TBLSMDAREAINVENTORY`、`TBLSMDAREAMAP` DDL、欄位、PK、索引與 FK；建立 source DDL 和 PG 空表 CREATE SQL。關聯配置兩表使用設備群組來源 DDL/CREATE SQL。
- [x] 建立 SMD fallback 三層目錄（8 個 WinForms Function）；SD104 接上 DEV Vue 頁，其他 7 個仍由 FunctionPending 說明。
- [x] 新增 `docs/modules/SMD/區域基本資料.md`，並更新規格索引、資料庫連線紀錄及家用端待辦。
- [x] 修正 SD104 DEV 預設列，使未簽核子區可選已簽核 Base Area；套用新增後轉入 Edit 狀態；核准頁採用 API 回傳實際 IssueState；配置保存不限制 IssueState，符合 WinForms 對應程式。
- [x] 家用端 2026-11-27 已部署 SD104 主檔 list/options/create/update/delete API；正式頁清單與新增表單可開啟，資料清單／factory、department、Base Area 選項目前皆空，沒有建立正式測試列。Approve 因 provider mapping 未確認回安全 503；layout options/save 因原生來源規則未交付回 503。細節見 `docs/modules/SMD/區域基本資料.md`。
- [ ] 公司端 pull 後於 DEV mock 逐欄驗收主檔 Add/Edit/Copy/Delete/Approve 與錯誤流程；依 WinForms source 補齊 `AREA BASIS` Issue/Job provider mapping、Department 選項範圍，以及 `LoadAreaRelationDefine`／`funSaveAreaData` 對 relation/map/inventory/SMT map/background image 的完整輸入輸出與推導規則，供家用端完成 layout／簽核 API。Production 不造測試列。

## 2026-11-16 SMD SD105 區域庫房基本設定公司端交接

- [x] 對照 `frmAreaInventory`、`frmAreaInventoryDef`、wsSMD 與 clsSMDBasis；記錄 Base Area 選擇、兩種 AreaRelation picker、Default 唯一規則、CRUD/Apply/Copy/Delete 與來源參數不一致處。
- [x] Oracle `TBLSMDAREAINVENTORY` DDL/欄位/PK/index 已由 SD104 PowerShell 5.1 + ODP.NET 直連查得，且已附 `mestest_smd_area_basis_source_ddl.sql`、`mestest_smd_area_basis_create.sql`；本功能沿用既有表，沒有重複查詢或另造 SQL。
- [x] 新增 Vue DEV 頁 `/YMES/SMD/AreaInventories`、Area/Inventory 查找彈窗、Default/重複驗證、Apply、稽核、localStorage 假資料及 `AREA INV MAP` 路由。
- [x] 新增 `docs/modules/SMD/區域庫房基本設定.md`，更新 SMD 功能索引、資料庫查詢紀錄與家用端 API/schema handoff。
- [ ] Pull 家用端 SD105 API 完成版本，在公司端 DEV 假資料頁核對欄位、錯誤及 CRUD 流程；Production API 已上線，但目前 Base Area 選項 API 回傳空清單，需等有效 Area／AreaRelation 資料同步後再做正式正向 CRUD 驗收。公司端不可用正式資料造測試列。
- [x] SD106「過帳電腦之區域」已完成 WinForms Form/Service/Core 對照、Oracle DDL 直查、DEV Vue 頁及 API/CREATE SQL handoff；進度見下方 SD106 區塊。
- [x] SD101「工廠基本資料」已完成，WinForms/Service/Core 對照、Vue DEV 頁與家用端 API/schema handoff 見下方區塊。Oracle DDL 沿用 2026-11-16 EP303 已直連查詢的結果，沒有重查。

## 家用電腦完成後，公司端先做

- [x] 2026-11-16 Pull 家用電腦最新提交 `944b793`，閱讀更新後的 DTO/endpoint/migration 與 `todolist_homepc.md`；設備狀態 Production endpoint 使用 `GET/options/POST/PUT/DELETE`，Vue 呼叫路徑已對上。
- [ ] 用公司端 Development 假資料頁逐頁核對 API 欄位名稱、狀態值、DataStamp、錯誤訊息與選項，不讓 Production 回退 localStorage。
- [ ] 以目前已查到的 20 個模組與資源檔標題整合三層側欄：Module → Menu Group → Function；維持 ModuleOrder、MenuOrder、FunctionOrder。未遷移功能要明確顯示尚未遷移，不能導向空白頁。
- [ ] 按 `docs/MES_MENU_FUNCTION_INVENTORY.md` 逐筆核對 FunctionNo、FormName、ExecutionFile 與 `D:\iMES\CSiMES\STD\MESWin` Form/Designer/Service；一個 Function 建一份或更新一份獨立規格，不以截圖代替程式碼/DDL。
- [ ] 先完成核心五模組既有頁面與子功能的 WinForms 對照：EQP 設備設定七項、OP 作業站子功能、MTL 屬性/QC Item/供應商/GumHour/匯入、PRS/PRD 擴充頁面。每個頁面復刻查詢欄位、資料欄位、按鈕、表單、狀態規則與互動。
- [x] MTL 匯入 DEV 畫面改依 WinForms 呈現：`.xlsx`/CSV 預覽、9 欄欄序、按物料編號/名稱分組、逐組結果、開發範本、進度與取消。規格見 `docs/modules/MTL/物料資料匯入.md`。
- [ ] MTL 匯入仍需家用端提供正式範本下載、`.xls` 預覽、ErpUnitNo 及與 WinForms 一致的群組寫入/結果契約；之後再做 Production UI 對接。
- [x] 設備點檢表設定 FunctionNo/FunctionKey 已核實為 `EQP QCLIST`/`EP107`；透過 PowerShell 5.1 唯讀查 MESTEST ValueList 並核對繁中資源，QCType 合法值為 0「開始生產時點檢」、2「手動點檢」。已修正 DEV 選項及新增預設值；Production options API 交由家用端依規格提供。
- [x] 設備工程群組、設備類別、設備群組 FunctionNo/FunctionKey 已由目錄 inventory 核實：`EQP ENGINEER GROUP`/`EP102`、`EQP TYPE`/`EP103`、`EQP GROUP BASIS`/`EP105`。
- [x] 設備類別匯入 DEV UI 改依 WinForms：第一工作表固定 8 欄、略過標題列、依 EquipmentType/EquipmentClass 顯示結果、產生 .xlsx 開發範本、逐類別進度與取消。假資料不模擬每類別多列或舊 Checker，明確提示且不寫入；.xls/正式 Checker 交家用 API。規格與 API handoff 已更新設備類別文件。
- [ ] 按 ModuleOrder 繼續其餘 15 個模組、476 個 Function。每頁先查 WinForms Form/Designer/Service；需新表時由公司端 PowerShell 查原始 DDL，再提供家用端 CREATE SQL/API 規格。不要猜欄位或流程。
- [ ] DEV 互動使用清楚標示的本機假資料；正式 API 未提供時停用或顯示未接通，不能回報假成功。
- [ ] 每完成一個功能，更新對應 `docs/modules/<ModuleNo>/...md`、`docs/MODULE_REPLICATION_SPEC_INDEX.md`、`todolist_homepc.md`/本檔與 Function 遷移狀態。
- [ ] 如遇 WinForms 隱藏的複雜功能，先做可操作的簡化版並記錄未復刻規則，繼續下一頁；把需要使用者決策的精確差異集中列出。
- [ ] 全部功能完成後核對三層選單、FunctionNo 路由、UI/API 契約、規格文件與資料庫交接；完成後 push GitHub。

## Oracle 來源交付給家用電腦



- [x] **設備工程群組成員表已交付（2026-11-16）**：以 PowerShell 5.1 + ODP.NET 唯讀查詢 `MESTEST.TBLUSRUSERGROUP` DDL、欄位 NULL/default、PK、索引/FK 字典。來源 Oracle DDL、PostgreSQL 空表 CREATE SQL 與規格已更新；家用端需核對 YMES schema，缺表才新增 migration 並實作 GroupType=2 成員 API。
- [x] **設備群組 SMD 映射表已交付（2026-11-16）**：以 PowerShell 5.1 + ODP.NET 唯讀查詢 `TBLSMDAREARELATION`、`TBLSMDSMTAREAEQPMAP` DDL 與欄位/PK/索引/FK。家用端比對 YMES schema，實作新增/移除設備明細時的舊 SMD 同步語意。

- [x] **設備狀態設定來源資料已交付（2026-11-16）**：以 PowerShell 5.1 唯讀查 MESTEST 的 `TBLEQPSTATECONTROL` / `TBLEMSEQUIPMENTSTATE` 物件、欄位、PK/唯一索引、NOT NULL/default 與 DDL；查 `TBLSYSVALUELIST` 的兩組選項，並核對 `mesresource.zh-cht.resources` 繁中翻譯。來源 DDL、PG 空表 CREATE SQL 與規格已更新；家用端仍待比對引用表 schema、migration/SELECT 權限及 DELETE 完整驗收，CRUD/options API 已部署。

- [x] 設備類別配件目錄已交付（2026-11-16）：已核實 MESTEST.TBLEQPACCESSORYTYPE 原始 Oracle DDL、9 欄 nullable/default、PK 唯一索引與無 FK，並建立 PostgreSQL 空表 CREATE SQL。家用端仍需比對 YMES 目標表與完成 API options。

## 2026-11-16 SMD SD106 過帳電腦之區域公司端進度

- [x] 開始前從 GitHub `main` 執行 `git pull --ff-only origin main`，確認沒有新提交。
- [x] 對照 `frmComputerArea`、`frmComputerAreaDef`、wsSMD 與 clsSMDBasis，記錄主 Grid/定義 Form、查詢欄位、按鈕、工廠與區域選擇、複合鍵、Copy 與批次 Delete 行為；指出 Copy 舊 Core 只按 ComputerNo 找來源，以及 ws/Core DataStamp 簽章不一致。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從受保護連線直查 `TBLSMDCOMPUTERAREABASIS`、`TBLSMDCOMPUTERAREADETAIL` DDL、欄位 NULL/default、PK/index/FK；只查結構，未讀業務資料，未在 Oracle 執行 DDL，憑證未輸出。
- [x] 新增 Oracle logical source DDL 與 PostgreSQL 空表 CREATE SQL；校正 first-phase reference 中 ComputerArea DataStamp DEFAULT 及 SD104 AreaBasis DataStamp DEFAULT，移除 ComputerArea 欄位推測註解。
- [x] 新增 Vue DEV 頁 `web/src/components/ComputerAreaMaster.vue`、`/YMES/SMD/ComputerAreas` 路徑及 FunctionNo=`COMPUTER AREA`；實作查詢、多選、Add/Edit/Copy/Delete、approved Factory/Area 選擇、稽核與 Apply/Confirm。
- [x] 新增 `docs/modules/SMD/過帳電腦之區域.md`，更新 SMD 規格索引、Oracle 連線查詢紀錄與家用端 schema/API handoff。
- [ ] 未執行 build、test 或瀏覽器驗收；Production API/migration 待家用端完成。
- [x] SD101「工廠基本資料」已接上 Vue DEV 路由；既有 Oracle DDL/PG CREATE SQL 已確認可沿用，完成規格及 API/schema handoff。
- [x] SD103「儲位基本資料」公司端 UI、WinForms 規格與 Oracle/PG CREATE SQL 已完成；詳本文下方 2026-11-16 SD103 進度。

## 2026-11-16 SMD SD101 工廠基本資料公司端進度

- [x] 對照 `frmFactoryBasis`、`frmFactoryBasisDef`、wsSMD 與 `clsSMDBasis`/`clsBasis_UPD`；記錄四種 IssueState、FactoryNo 搜尋、IC_FT_PKG FactoryName 顯示、欄位/按鈕、Copy、批次 Delete/Approve、DataStamp 與 Issue/Job 規則。
- [x] Oracle `TBLSMDFACTORYBASIS` 原始 DDL、欄位 NULL/default、PK/index/FK 已於 2026-11-16 EP303 查詢直連取得；沿用 `mestest_carrier_basis_dependencies_*` 和 first-phase CREATE SQL，未重複查詢/新增 SQL。
- [x] 新增 Vue DEV 頁 `web/src/components/FactoryBasisMaster.vue`，接上 `/YMES/SMD/Factories` 與 FunctionNo=`FACTORY BASIS`；包含查詢/狀態篩選、選列/多選、Add/Edit/Copy/Delete/Approve、KD 黃色定義表單、稽核及 Apply/Confirm。
- [x] 新增 `docs/modules/SMD/工廠基本資料.md`，更新功能索引、Oracle 查詢記錄與家用端 API/schema/簽核 handoff。
- [x] 家用端已比對 YMES live schema，套用 migration 0083（僅授權既有表），完成登入保護 CRUD/options API 並部署 .NET 9 image `ymes-api:sd101-factory-basis-20261127-a1`；readiness=200、匿名 options=401、容器 healthy。正式 app-browser 確認 `/YMES/SMD/Factories` 正常且 API 清單為空；正式庫沒有新增測試資料。
- [ ] 公司端 pull 後確認 Production 頁面使用 `/YMES/API/api/smd/factory-basis` 與 `/options`，以 DEV mock 驗收新增／修改／複製／刪除按鈕互動及 API 錯誤狀態；Production 目前沒有工廠資料，不可用正式資料造測試列。
- [ ] 由公司端提供 `funLoadSysActiveModule("IC_FT_PKG")` 實際設定 lookup，以及 `FACTORY BASIS` Issue/Job provider、映射與必要表 DDL、核准／退回／通知規則；目前 Production approve API 安全回 503、不改資料，來源確認後由家用端完成。

## 結束規則

- 不要把「已建立 Vue 元件」視為「已完整復刻」；需對照舊 Form 的欄位、按鈕、流程與 Service 規則。
- 不要刪除來源 DDL 尚未核實的 YMES 欄位或資料表。對既有表先比對，缺表才建，差異用 forward migration。
- 連線密碼、Token、SSH 私鑰不可放入 `todolist_*.md`、SQL、程式碼或 Git。

## 2026-11-16 EP202 配件類別資料進度與下一項

- [x] GitHub 最新 main 已 pull；新增 web/src/components/AccessoryTypeMaster.vue，接上「設備資料 → 配件 → 配件類別資料」與 /YMES/Equipment/AccessoryTypes。
- [x] 依 WinForms 建立狀態篩選、AccessoryType 查詢、清單、Add/Edit/Copy、批次 Delete/Approve、屬性管理、壽命管理、匯入預覽及 KD 黃色系表單。
- [x] 建立 docs/modules/EQP/配件/配件類別資料.md；查詢 MESTEST 四表 DDL 並附原始 Oracle DDL / PostgreSQL 空表 CREATE SQL，家用 API 工作已寫入 todolist_homepc.md。
- [ ] 待家用 API 合併後，pull 並對接 EP202 Production endpoints；補 PropertyNo 系統選項選擇器、壽命公式編輯器及 Excel .xlsx/.xls 前端互動。
- [ ] 家用端 2026-11-16 執行最新 Web build 時，`AccessoryTypeMaster.vue` 第 52、59 行各有 TS1109 語法錯誤（copy 模式 description ternary 缺少 true 分支的空字串值）。修正並重新執行 `npm run build`，再做頁面瀏覽器驗收；家用端未直接修改 UI。
- [x] 已完成 EP201 配件分類與 EP204 可用狀態的 WinForms/Service 對照、Vue Development 畫面、規格及 Oracle DDL/PG CREATE SQL 交接；詳細完成狀態見本文下方 2026-11-16 更新。
- [ ] 本次未執行 build 或測試；完成後需在後續驗證階段處理，不代表 Production 功能已完成。

## 2026-11-16 EP201 配件分類與 EP204 可用狀態完成公司端交接

- [x] GitHub main 已確認為最新；本次保留先前未提交的 Oracle DDL 並繼續公司端工作。
- [x] 新增 web/src/components/AccessoryCategoryMaster.vue，接入設備資料 → 配件 → 配件分類資料與 /YMES/Equipment/AccessoryCategories；提供狀態/分類查詢、CRUD/複製、核准、狀態依來源刪除/停用、CSV 匯入預覽。
- [x] 新增 web/src/components/AccessoryCategoryStateMaster.vue，接入 EP204 獨立功能路徑，也可由 EP201 以 Vue 彈窗傳入分類；包括狀態選項、初始旗標、作用名稱/介面驗證、CRUD/複製、核准與刪除/停用。
- [x] App.vue 三層選單 fallback、動態 API menu merge、FunctionNo route 與 Vue component 分派已加入 ACC CATEGORY / ACC CATEGORY STATE。
- [x] 依 WinForms Form/Designer、wsEQP、clsAccBasis/clsBasis_UPD 追出按鈕、欄位、狀態、簽核與 DataStamp 規則；規格分別為 docs/modules/EQP/配件/配件分類資料.md、配件分類狀態定義設定.md。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀取得 TBLEQPACCCATEGORYSTATEBASIS 與 TBLEQPACCSTATEBASIS DDL/欄位/PK/index；建立兩份 PostgreSQL 空表 CREATE SQL，修正 first_phase_create_tables.sql 中曾標成推測的 lookup 欄位 default。
- [x] todolist_homepc.md 與 docs/DATABASE_CONNECTION.md 已列出三表比對/migration、API/options、簽核、InitialFlag 交易/唯一性及欄位契約。
- [ ] 家用 API 完成後，公司電腦 pull 並逐欄對接/核對；EP201 Excel .xls/.xlsx 與舊 DataChecker 在 Vue Development 先簡化為 CSV，須依正式 API 再補前端體驗。
- [x] ACC BASIS / EP203「配件基本資料」已完成公司端復刻與 Oracle DDL 交接；詳見本文 EP203 進度及獨立規格。
- [ ] 未執行 build 或測試；整套 MES 其餘 Function 尚未完成，繼續依 ModuleOrder 往下逐項復刻。

## EP203 配件基本資料公司端進度（2026-11-16）

- [x] 已 pull GitHub main（f569a3f，當時與 origin/main 同步）。
- [x] 透過 PowerShell 5.1 + ODP.NET 使用本機受保護 Oracle 設定，唯讀取得 TBLEQPACCESSORYBASIS 與五張關聯/狀態表 DDL；並查得八個 Oracle index DDL，未讀 MES 業務資料。
- [x] 已將六表 Oracle 原始 DDL、PG 空表 CREATE SQL 及 schema 比對/API 工作交給家用端：database/reference/mestest_accessory_basis_source_ddl.sql、mestest_accessory_basis_create.sql、todolist_homepc.md。
- [x] 已依 WinForms frmAccessoryBasis/Def、EP_ACCProperty、AccessoryDataImport 追出狀態、清單顯示欄位、資料表、核准/刪除、複製、屬性及匯入規則；規格為 docs/modules/EQP/配件/配件基本資料.md。
- [x] Vue EP203 已加入設備資料 → 配件第三層選單、/YMES/Equipment/AccessoryBasis 頁面及 localStorage DEV 假資料互動；包括全 Grid 欄位、狀態篩選、多選按鈕、表單、屬性視窗、CSV 預覽與 Production Excel API 契約。
- [ ] 家用端比對六張 YMES 表並實作 Production API 後，公司端 pull 並對接正式 API。DEV 核准/簽核與 CSV 匯入僅作 UI 預覽，Excel 正式解析由 API 完成。
- [x] EP205「配件狀態設定」已完成 WinForms Form/Def/Service 對照、Vue Development 頁與 API/schema handoff；詳見 docs/modules/EQP/配件/配件狀態設定.md。
- [ ] 不執行 build/test，除非使用者提出驗證要求；不要將 Oracle 連線密碼寫進文件或 Git。

## 2026-11-16 EP205 配件狀態設定公司端進度

- [x] 依 frmEQPACCStateBasis、frmEQPACCStateBasisDef、wsEQP、clsAccBasis 核對主 Grid、ADD/EDIT/DEL/Copy/Close、Apply/Confirm、數值/StateType/色彩/稽核/DataStamp 規則。
- [x] 核對 Oracle TBLEQPACCSTATEBASIS DDL、欄位/PK/index；沿用既有來源 DDL 與 PostgreSQL 空表 SQL，不重複建立表。
- [x] 新增 web/src/components/AccessoryStateBasisMaster.vue，接上「設備資料 → 配件 → 配件狀態設定」和 /YMES/Equipment/AccessoryStates；Development localStorage 假資料提供新增、修改、複製、刪除、多選及 Apply/Confirm。
- [x] 建立 docs/modules/EQP/配件/配件狀態設定.md，更新規格索引與家用端 schema/API TODO。
- [ ] 家用端核對 YMES schema 並完成 Production API 後，公司端 pull 對接實際 API。
- [ ] 下一項繼續按設備 FunctionNo 追 WinForms Form/Service；需新增資料表時由 PowerShell + ODP.NET 唯讀查 Oracle DDL。
- [ ] 未執行 build 或測試；不代表 Production API 已完成。


## EP101 設備供應商基本資料補正（公司端 2026-11-16）

- [x] 重新核對 frmEQPVendor、frmEQPVendorDef、frmEQPVendorContactorDef：補上新增/複製供應商「...」帶入編號按鈕，以及供應商與聯絡人表單的「確定、關閉、套用」流程。
- [x] Development 假資料改由應用程式環境選擇控制；切到 Development 才讀寫 localStorage，切換環境或 API 位址時重新載入。正式/測試環境使用 API。
- [x] 儲存後更新表單 DataStamp 與稽核欄位；更新 EP101 規格、規格索引及本檔。
- [ ] 下一項按設備功能清單繼續對照 WinForms Form/Designer/Service；只有發現未有規格的資料表時才查 Oracle DDL 並交付家用端。
- [ ] 本次未執行 build 或測試；未變更 API 與資料庫 schema。


## EP102 設備工程群組資料補正（公司端 2026-11-16）

- [x] 直接核對 frmEQPEngineerGroupBasis/Def 與 Designer：主按鈕順序 Add/Edit/Delete/Copy/Close；Find/Print 隱藏；Def 支援 Confirm/Close/Apply；編號失焦轉大寫。
- [x] Vue 表單加入套用並保留表單、儲存後更新 DataStamp/稽核欄位；主按鈕依 WinForms 排序。
- [x] Development 假資料依應用程式選取環境啟用；切換環境/API 位址時重新載入；Test/Production 呼叫 API。
- [x] 更新 EP102 規格、索引與本檔。正式 API及 TBLUSRUSERGROUP schema 工作仍留給家用端既有 TODO。
- [ ] 下一項繼續依設備設定清單對照 WinForms Form/Designer/Service；需要新資料表才查 Oracle DDL 並交付家用端。
- [ ] 未執行 build 或測試；沒有更動 API/schema。


## EP103 設備類別資料公司端 UI 規格完成（2026-11-16）

- [x] 直接對照 frmEquipmentType/Def、ConsumeBasis/Def、EQPProperty/Def、圖片選擇器及工程群組查詢事件；完成主表單、耗材表單、屬性表單的確定/關閉/套用與套用異動狀態。
- [x] EngineerGroupNo、PictureName 改為唯讀欄位與 WinForms「...」選擇視窗；設備圖片上傳與圖片庫選擇保留。
- [x] Development 假資料只在 Development preview 啟用；EP103 頁使用共用 api/equipment/engineer-groups 契約，其他環境走 API。
- [x] 更新 docs/modules/EQP/設備設定/設備類別資料.md、規格索引及家用端 API 待辦；沒有新增資料表或 SQL。
- [ ] 家用電腦比對五張設備類別表與配件目錄表 schema，完成 API/圖片/匯入/簽核流程後，拉回最新版本做 Production 契約核對。
- [x] EP105「設備群組資料」WinForms Form/Designer/Service 已核對並完成公司端 UI 規格補正；EP106 後續進度見本文 EP106 區塊。
- [ ] 本次未執行 build 或測試；未更動 API、資料庫或部署。


## EP105 設備群組資料公司端 UI 補正（2026-11-16）

- [x] 直接對照 frmEquipmentGroup/Def、Designer、clsEQPBasis 與 wsEQP；保留主從清單、隱藏 Copy 按鈕、未核准群組才能編輯/加入/移除、設備只能加入一次及 Chamber 排除規則。
- [x] 群組 Def 補上 WinForms 確定/關閉/套用、異動後才啟用 Apply、建立/修改稽核欄位、編號失焦轉大寫及儲存後更新 DataStamp/清單。
- [x] Development 假資料改由所選 Development preview 控制；環境/API 位址切換會重新載入。Production 走 API。
- [x] 更新 docs/modules/EQP/設備設定/設備群組資料.md、規格索引與 todolist_homepc.md。主從與 SMD 表 Oracle DDL/CREATE SQL 已先前查得，本次無新表/無需再查 DDL。
- [ ] 家用端按 todolist_homepc.md EP105 區塊比對 schema、完成 CRUD/Approve/SMD API，部署後公司端再對接並驗證。
- [x] EP106 設備狀態設定 UI/互動已完成本輪 WinForms 對照；詳見下方 2026-11-16 進度。
- [ ] 本次未執行 build 或測試；未更動 API、資料庫或部署。


## EP106 設備狀態設定公司端補正（2026-11-16）

- [x] 開工前 pull GitHub `main`，確認與 `origin/main` 同步於 `894d5a4`；來源 WinForms 位於 `D:\iMES\CSiMES\STD\MESWin\EQP\EP_EQPStateBasis`。
- [x] 按 Designer 還原表單尺寸與單欄欄位排列，校正主功能按鈕順序及 Def 表單 Confirm/Close/Apply 順序；Set Color、Add/Copy Apply 保留欄位與編號焦點行為已補齊。
- [x] Development 假資料僅在 App 環境選為 Development 且執行 DEV build 時啟用；切換環境/API 位址會重載。Test/Production 使用 API。
- [x] Delete 會把目前列合併到多選項目，逐筆檢查引用與刪除；部分成功後重載並保留錯誤，符合舊表單逐筆處理行為。
- [x] 更新 EP106 規格、索引及家用端 EP106 待辦；本次未新增表/DDL，既有兩張引用表 Oracle DDL/PG CREATE SQL 已交付。
- [ ] 家用端比對兩張引用表 schema/migration、授予最小 SELECT 權限，移除 DELETE fail-closed 503；部署後驗證 409/204 引用檢查。
- [x] EP107「設備點檢表設定」已於後續進度完成 WinForms Form/Designer/Service 對照與 Vue 補正。
- [ ] 未執行 build 或測試；不代表 Production 刪除驗收已完成。


## EP107 設備點檢表設定公司端 UI 補正（2026-11-16）

- [x] 開工前 pull GitHub `main`；最新已推送基準為 `1ab42be`，`git pull --ff-only origin main` 確認已同步。來源 WinForms 為 `D:\iMES\CSiMES\STD\MESWin\EQP\EP_QCListBasis`。
- [x] 對照主 Form、Def、Designer 與 Service：主從 Grid、作用列+多選刪除、複製、明細多選刪除/重排、主檔/明細驗證及 Confirm/Close/Apply 流程已補齊。
- [x] Def 表單加入建立/修改稽核 GroupBox，按鈕順序 Confirm/Close/Apply；明細操作按鈕移至清單右側並依 WinForms 排序。新增/複製 Apply 保持原模式。
- [x] Development 假資料只有 DEV build 且選取 Development preview 時啟用；Production/Test 走 API。修正明細刪除重複宣告，環境/API 切換關閉編輯器並取消舊明細請求。
- [x] 更新 `docs/modules/EQP/設備設定/設備點檢表設定.md`、規格索引及家用端 EP107 API TODO；既有兩表 PostgreSQL CREATE SQL 已存在，本輪沒有新增資料表或 DDL。
- [ ] 家用端逐欄比對兩張 YMES 表、實作主從原子 CRUD/options API；完成後公司端 pull 對接並核對 DataStamp/稽核欄位。
- [x] EP301「載具分類資料」公司端 UI、規格、DDL 與 API handoff 已推送；Production schema/API 仍由家用端待辦追蹤。
- [ ] 未執行 build 或測試；不代表 Production API 已完成。


## EP301 載具分類資料公司端進度（2026-11-16）

- [x] EP107 推送後重新 pull，確認 GitHub `main` 已同步於 `f6cb3d9`；來源位於 `D:\iMES\CSiMES\STD\MESWin\EQP\EP_CarrierCategory`。
- [x] 直接讀取 WinForms 主/Def Form、Designer、`wsEQP`、`clsCarrierBasis`；記錄狀態查詢、按鈕、批次作用列、核准工作流、Delete 0/-1 實刪/2 停用/1 拒絕、DataStamp、Audit 與表單尺寸。
- [x] 以 Windows PowerShell 5.1 + ODP.NET 及本機受保護設定唯讀取得 MESTEST.TBLEQPCARRIERCATEGORY DDL、欄位、constraint 與 index；建立 Oracle source DDL 和 PostgreSQL 空表 CREATE SQL。8 欄，PK 唯一索引，無其他 index/FK。
- [x] 新增 Vue DEV 頁、Development-only 假資料、三層載具分類選單與 EP301 route。Production API 呼叫契約及 Issue/Job 簽核複雜度已記錄，DEV 核准明確簡化為直接 0→2。
- [x] 建立 `docs/modules/EQP/載具/載具分類資料.md`，更新 `docs/DATABASE_CONNECTION.md`、規格索引及 `todolist_homepc.md` API/schema 交接。
- [ ] 家用端確認 YMES schema/migration、實作 Production CRUD/簽核 API；公司端 pull 後對接並核對部分成功、DataStamp 與狀態轉換。
- [x] 已開始 `CARRIER TYPE` / EP302「載具類別資料」；進度見下方 EP302 區塊。
- [ ] 未執行 build 或測試；Production API 未建置。

## 2026-11-16 ENT ET101 客戶基本資料公司端交接

- [x] 開始前 pull GitHub `origin/main`；當時最新提交為 `c6c7895`，工作樹乾淨。
- [x] 追查 `frmCustomerBasis`、`frmCustomerBasisDef`、Designer、ET_ETDataImport、`clsCustomerBasis` 與 `wsENT`，記錄清單欄位、表單欄位/鎖定規則、批次刪除/核准、Customer BASIS 簽核與 Excel 匯入流程。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從本機受保護連線唯讀查詢 `TBLENTCUSTOMERBASIS`、`TBLENTCUSTOMERCONTACTOR`、`TBLENTCUSTOMERSHIPADDR` 的 DDL、NULL/default、PK、索引/FK；沒有查客戶業務資料或執行 Oracle DDL。
- [x] 新增 Vue DEV 頁 `web/src/components/CustomerBasisMaster.vue`、FunctionNo `CUSTOMER BASIS` 路由 `/YMES/Customer/Basis` 及 fallback 三層選單；Production 經 API，Development 使用標明的 localStorage 假資料。
- [x] 新增 `docs/modules/ENT/客戶基本資料.md`、Oracle source logical DDL、PostgreSQL 空表 CREATE SQL、規格索引、DB 連線查詢紀錄及家用端 migration/API/簽核/匯入待辦。
- [ ] 未執行 build/test 或瀏覽器人工驗收；待後續依要求驗證。
- [ ] 依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 繼續下一個未遷移 Function；EQP AutoLoader 原始碼已確認並完成 DEV 頁，避免再標成 binary-only。

## EP302 載具類別資料公司端進度（2026-11-16）

- [x] 從 `D:\iMES\CSiMES\STD\MESWin\EQP\EP_CarrierType` 讀取 Form/Def/Designer；讀取 `wsEQP.Load/Add/Edit/Delete/ApproveCarrierType` 與 `clsCarrierBasis` CRUD/query 實作。
- [x] 使用 PowerShell 5.1 + ODP.NET、本機受保護設定，只讀查詢 MESTEST.TBLEQPCARRIERTYPE 的 DBMS_METADATA DDL 與欄位/constraint/index 字典。13 欄，PK 唯一索引，無外鍵或額外索引。
- [x] 建立 Oracle source DDL 和 PostgreSQL 空表 CREATE SQL；UI 規格記錄 UseLayer 0/1、已核准 CarrierCategory 查找、NUMBER(3,0) 數值限制、狀態和 Issue/Job 核准流程。
- [x] 新增 Vue DEV 頁、carrier type route 與主選單 FunctionNo 映射；DEV 核准明確簡化 0→2，分類查找只列已核准類別。
- [ ] 家用端確認 YMES schema/migration、實作 CRUD/分類選項/正式核准 API；公司端 pull 後對接與核對。
- [ ] 下一個公司端功能依既有全部模組待辦順序續做；先以 WinForms Form/Designer/Service 判斷功能完整範圍，結構缺漏時用 PowerShell 5.1 直連 Oracle 查詢。
- [ ] 未執行 build 或測試；Production API 未建置。

## EP303 載具基本資料公司端進度（2026-11-16）

- [x] 先 pull GitHub main，確認最新基準 a1fa7cd；工作樹初始乾淨。
- [x] 依序核對 frmCarrierBasis/Def、frmBasisTemplat、wsEQP、clsCarrierBasis；完成清單欄位、唯讀/選擇器、狀態篩選、Add/Edit/Copy/Delete/Approve、DataStamp、WIP 同步及簽核規則規格。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從受保護設定唯讀查詢 TBLEQPCARRIERBASIS、TBLWIPCarrierState、TBLSMDFactoryBasis 的 DDL/欄位/約束/索引；未查詢業務資料，未在 Oracle 執行 DDL。
- [x] 建立主表與依賴表 Oracle source DDL、PostgreSQL 空表 CREATE SQL；更正 first-phase SQL 的 DEFAULT，移除這三表未證實欄位的猜測註解。
- [x] 新增 Vue DEV 畫面與 /YMES/Equipment/CarrierBasis 路由，三層選單 FunctionNo 為 CARRIER BASIS；加入三個選項視窗、KD 黃色欄位、Apply/Audit 與批次處理。
- [x] 建立 docs/modules/EQP/載具/載具基本資料.md，更新規格索引、資料庫連線記錄及家用端 API/DDL 待辦。

## EP401 設備參數資料公司端進度（2026-11-16）

- [x] 開始前 pull GitHub 最新 main；遠端已是 `4628cea`，無家用電腦新提交。
- [x] 追查 `frmEQPRecipeBasis`、Basis/Detail Define、wsEQP 與 clsEQPBasis/kcBasis_UPD，核對雙 UltraGrid、欄位/按鈕、狀態限制、簽核、刪除與 Copy/Version 明細實際複製欄位。
- [x] Oracle DDL 直接查詢 MESTEST；明確以 Windows PowerShell 5.1 啟動 Oracle.ManagedDataAccess。查詢 `TBLEQPRECIPEBASIS`、`TBLEQPRECIPEDETAIL` 的 DDL、NOT NULL/default、PK、索引/FK，並查明 Type=-1/0/1 對應 NONE/TYPEVALUE/RANGE。沒有查 MES 業務資料或在 Oracle 執行 DDL。
- [x] Vue DEV 頁 `web/src/components/EquipmentRecipeBasisMaster.vue`：雙清單、狀態篩選/RecipeGroup 查詢、主檔 Add/Edit/Copy/Delete/Approve/Version、明細 Add/Edit/Delete、ElementType=9 本地選擇器、KD 黃色表單與本機假資料；Production 顯示 API 尚未建置，不使用假資料寫入。
- [x] 新增 Oracle source DDL、PostgreSQL 空表 CREATE SQL，並校正 first-phase Recipe Basis/Detail 的欄位 DEFAULT/NOT NULL/額外索引。
- [x] 建立 `docs/modules/EQP/設備設定/設備參數資料.md`，更新規格索引、`docs/DATABASE_CONNECTION.md` 與 `todolist_homepc.md`。
- [ ] 尚未執行 build/test 或瀏覽器人工驗收；Production schema/API/簽核仍由家用電腦依交接清單完成。
- [ ] 尚未以瀏覽器人工驗收；未執行 build 或測試。家用端 API/schema 完成後，pull 最新版並對接正式端點。
- [ ] 後續繼續依 docs/MES_MENU_FUNCTION_INVENTORY.md 逐功能復刻；每個功能先讀 WinForms Form/Designer/Service，必要時以 PowerShell 5.1 直連 Oracle 查 DDL，完成後同步規格與兩台電腦待辦。

## ENT ET102 客戶連絡人資料公司端進度（2026-11-16）

- [x] 開始前從 GitHub `main` pull；遠端已是 `f5dce82`，工作樹乾淨。
- [x] 核對 `frmCustomerContactor`、`frmCustomerContactorDef`、`wsENT.Load/Add/Edit/DelCustomerContactor`、`kcENT.clsCustomerBasis`：客戶查找、欄位、排序、多選刪除、Copy、Apply/Confirm、主鍵唯讀等規則已寫入功能規格。
- [x] 沿用 ET101 直連 Oracle 已取得的 `TBLENTCUSTOMERCONTACTOR` DDL；沒有重複查詢、沒有增加第二份 Create SQL，也沒有讀取 MES 客戶業務資料。
- [x] 新增 Vue DEV 畫面 `web/src/components/CustomerContactorMaster.vue`，路徑 `/YMES/Customer/Contactors`、FunctionNo `CUSTOMER CONTACTOR`，Development localStorage 假資料含客戶選擇、CRUD/Copy/多筆刪除及稽核欄位。
- [x] 新增 `docs/modules/ENT/客戶連絡人資料.md`，更新規格索引、`docs/DATABASE_CONNECTION.md` 及本家用端 API 待辦；沿用 ET101 的既有 `database/reference/mestest_customer_basis_create.sql`。
- [ ] 未執行 build、測試或瀏覽器驗收；Production API 尚待家用端建立。
- [ ] 下一段依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 往後核對未遷移的 ENT/EQP 功能與其 WinForms 程式；缺少 DDL 時直接以 PowerShell 5.1 + ODP.NET 查詢 Oracle 結構。

## ENT ET106 客戶出貨地址資料公司端進度（2026-11-16）

- [x] 依序核對 `frmCustomerShipAddr`、`frmCustomerShipAddrDef`、`frmCustomerShipDeclarationDef`、ENT WebService/Core，確認主畫面雙 Grid、只選已核准客戶、按客戶載入全部報關列、出貨地址表單與報關子功能規則。
- [x] 出貨地址表 `TBLENTCUSTOMERSHIPADDR` 沿用 ET101 已直連取得的 DDL；缺少的 `TBLENTCUSTOMERSHIPDECLARATION` 已使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 透過本機受保護連線直接唯讀查得。
- [x] 報關表原始 DDL 有 13 欄及 8 個 NOT NULL constraint；資料字典沒有 PK、unique/一般索引或 FK。已將 Oracle logical DDL 與不加 PK 的 PostgreSQL 空表 CREATE SQL 追加到客戶 DDL 檔案。
- [x] 新增 Vue DEV 雙 Grid 頁 `web/src/components/CustomerShipAddressMaster.vue`、路徑 `/YMES/Customer/ShipAddresses`、FunctionNo `CUSTOMER SHIP ADDRESS`；含已核准客戶選擇、地址/報關 CRUD、報關預設值、Taker/Forwarder/Broker DEV 選擇器、稽核欄位與 KD 黃色表單。
- [x] 建立 `docs/modules/ENT/客戶出貨地址資料.md`，更新規格索引、DB 連線記錄及家用端 migration/API 待辦。
- [ ] 未執行 build、測試或瀏覽器驗收；Production API 尚待家用端完成。
- [x] 下一功能已依選單開始 ET103 報關行基本資料；最新狀態見下方 ET103 區塊。

## ENT ET103 報關行基本資料公司端進度（2026-11-16）

- [x] 開始 ET103 前已完成 ET106 並推送 `49fbd9c`；其後讀取 `frmBrokerBasis`、`frmBrokerBasisDef`、`wsENT`、`kcBasis_Query`、`kcBasis_UPD`、`kcENT.clsCustomerBasis`。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從先前提供的受保護連線直接唯讀查詢 `MESTEST.TBLENTBROKERBASIS` DDL、欄位 NULL/default、PK、索引/FK；未查業務資料、未執行 Oracle DDL，憑證未輸出/存檔。
- [x] 查得 13 欄、BrokerNo 單欄 PK/唯一索引，無 FK/其他索引。補 Oracle source DDL 與 `ymes.tblentbrokerbasis` PostgreSQL CREATE SQL，並校正 first-phase reference 中此表遺漏的三個 DEFAULT。
- [x] 新增 `web/src/components/BrokerBasisMaster.vue`、`/YMES/Customer/Brokers` 路徑與 `BROKER BASIS` 對應；DEV 假資料支援狀態篩選、搜尋、CRUD、停用/刪除、Apply/Confirm、稽核及直接核准預覽。
- [x] 新增 `docs/modules/ENT/報關行基本資料.md`，記錄 WinForms 版面、欄位限制、狀態刪除規則、`BROKER BASIS` 簽核流程及 YMES API 契約；更新規格索引、DB 連線記錄及家用端待辦。
- [ ] 家用端比對 YMES schema/migrations，依 DDL 只新增缺少的表；實作 Production CRUD、DataStamp、IssueState 軟刪除/硬刪除與既有簽核服務 API。
- [ ] 本次未執行 build、測試或瀏覽器驗收；Production API 尚待家用端完成。
- [x] 後續已依 ENT FunctionOrder 開始 ET104「貨運行基本資料」；詳細進度與待辦見下方 ET104 區塊。

## ENT ET104 貨運行基本資料公司端進度（2026-11-16）

- [x] 開始前從 GitHub `main` 執行 `git pull --ff-only origin main`，遠端已是 `8d87cd8`；前一段 ET104 DDL 草稿保留。
- [x] 核對 `frmForwarderBasis`、`frmForwarderBasisDef` inline Designer、`wsENT.Load/Add/Edit/Del/ApproveForwarderBasis` 與 `kcBasis_Query`、`kcBasis_UPD`：狀態篩選、多選操作、欄位/唯讀、Broker 選擇、Apply/Confirm、狀態2舊服務缺陷都記入功能規格。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從既有受保護連線唯讀取得 `MESTEST.TBLENTFORWARDERBASIS` DDL、欄位 nullable/default、PK/index/FK；只查結構，未查業務列、未在 Oracle 執行 DDL，憑證未輸出。
- [x] Oracle 原始 logical DDL 與 PostgreSQL `ymes.tblentforwarderbasis` 空表 CREATE SQL 已加入客戶主檔 reference；同步校正 first-phase reference 的 DEFAULT 與欄位註解。
- [x] 新增 Vue DEV 頁 `web/src/components/ForwarderBasisMaster.vue`、`/YMES/Customer/Forwarders` 路徑、`FORWARDER BASIS` 對應；含狀態篩選、動態選列、多選、CRUD、停用/刪除、核准預覽、稽核及只顯示已簽核報關行的選擇器。
- [x] 新增 `docs/modules/ENT/貨運行基本資料.md`，更新功能索引、DB 連線記錄、ET103 報關行 lookup query 規格與家用端 ET104 schema/API/簽核 TODO。
- [ ] 家用端比對 YMES schema/migrations；只新增缺漏表或欄位，實作 ET104 Production CRUD、BrokerNo=已簽核報關行驗證、DataStamp、狀態刪除及 `FORWARDER BASIS` 簽核 API。
- [x] ET103 radio/checkbox KD 黃色 accent 與簽核完成後 audit/DataStamp 規格修正已包含於 ET104 提交 `39b2973`。
- [ ] 未執行 build、測試或瀏覽器驗收；Production API 尚待家用端完成。
- [x] ET104 與 ET103 收尾修正已提交並推送 GitHub：`39b2973 feat: add forwarder basis UI`。
- [x] 後續已依 ENT FunctionOrder 開始 ET105「取貨公司基本資料」；最新進度見下方 ET105 區塊。

## ENT ET105 取貨公司基本資料公司端進度（2026-11-16）

- [x] 依 WinForms `frmTakerBasis`、`frmTakerBasisDef` inline Designer、`wsENT.Load/Add/Edit/Del/ApproveTakerBasisIssuestate` 與 `kcENT.clsCustomerBasis` 核對狀態、欄位、按鈕、稽核與來源版本不一致處。
- [x] Oracle DDL 原先不在 repo。以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護連線只讀取得 `MESTEST.TBLENTTAKERBASIS` 的 DBMS_METADATA DDL/欄位 NULL-default/constraints/indexes；只查結構，不讀業務列、不執行 Oracle DDL，連線值未輸出。
- [x] Oracle source logical DDL、PostgreSQL 空表 CREATE SQL 已追加 customer reference；first-phase SQL 預設值與猜測性欄位註解已修正。
- [x] 新增 Vue DEV 頁 `web/src/components/TakerBasisMaster.vue`、路徑 `/YMES/Customer/Takers` 與 `TAKER BASIS` 路由；含狀態篩選、即時選列、多選 CRUD、停用/刪除、核准預覽、KD 黃色欄位與稽核。
- [x] 新增 `docs/modules/ENT/取貨公司基本資料.md`，更新功能索引、DB 連線記錄與家用端 API/schema TODO。
- [ ] 家用端先比對 YMES schema/migrations；缺少才新增 Taker table migration。實作 GET/POST/PUT/DELETE/approve、DataStamp compare-and-swap、稽核與 `TAKER BASIS` 共用簽核服務。
- [ ] 未執行 build、測試或瀏覽器驗收；Production API 待家用端完成。
- [x] 下一項 ET201 已開始；完成狀態見下方 ET201 區塊。

## ENT ET201 外包商基本資料公司端進度（2026-11-16）

- [x] 本次先 pull `origin/main`，確認 GitHub 最新版已同步且工作樹乾淨。
- [x] 對照 `frmSubcontractor`、`frmSubcontractorDef`、`frmSubcontractorContDef`、wsENT 與 clsCustomerBasis；記錄雙 Grid、按鈕、欄位、主從刪除、複製、套用與 Issue/Job 簽核流程。
- [x] Oracle 兩張表結構已由既有 PowerShell 5.1 + ODP.NET 唯讀查詢取得；新增 source DDL 與 PostgreSQL 空表 CREATE SQL。未讀取業務資料，也未對 MES Oracle 寫入。
- [x] 新增 `web/src/components/SubcontractorBasisMaster.vue`，Development 使用獨立 localStorage 假資料，實作上下雙 Grid、狀態/編號查詢、多選、主檔/連絡人新增修改複製刪除、核准、Mail、KD 黃色欄位與稽核區。
- [x] 加入 `/YMES/Customer/Subcontractors` 路由及 FunctionNo `SUBCONTRACTOR BASIS`；建立外包商規格並更新模組索引、Oracle 連線紀錄及家用端待辦。
- [ ] 尚未執行 build、測試或瀏覽器驗收；Production API/migration/Issue service 仍待家用端完成。
- [x] 後續依 ENT Function inventory 開始 ET202 `ENTOSITEM` 外包項目設定；以下為完成紀錄。

## ENT ET202 外包項目設定公司端進度（2026-11-16）

- [x] 開始前執行 `git pull --ff-only origin main`；GitHub `main` 已是最新版。
- [x] 對照 `frmENTOSItem`、`frmENTOSItemDef`、wsENT、`clsCustomerBasis`，記錄查詢列、Grid 欄位/寬度、Add/Edit/Delete/Copy/Close、表單欄位驗證、Apply/Confirm 與外包流程選取條件。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護連線唯讀查到 `MESTEST.TBLENTOSITEM` DDL、欄位 nullable/default、constraints、PK/index；未讀業務資料、未在 Oracle 執行 DDL、憑證未輸出。
- [x] 新增 Oracle source DDL、PostgreSQL 空表 CREATE SQL、ET202 模組規格與規格索引/連線查詢紀錄。
- [x] 新增 Vue DEV 頁 `web/src/components/ENTOSItemMaster.vue`，路徑 `/YMES/Customer/OSItems`、FunctionNo `ENTOSITEM`；含單 Grid、列選取、多選刪除、Add/Edit/Copy、KD 黃色欄位、Audit、Apply/Confirm、外包流程 lookup 與 localStorage 假資料。
- [ ] 家用端比較實際 YMES schema/migrations；缺表時依 `database/reference/mestest_entositem_create.sql` 建 migration，不得以 IF NOT EXISTS 代替欄位差異檢查。
- [ ] 家用端實作 ENTOSITEM GET/POST/PUT/DELETE、DataStamp CAS、伺服器 audit、ProcessClass=3 + IssueState=2 流程驗證及權限檢查；遵守 API/DB 分離，Vue Production 不可使用假資料。
- [ ] 公司端尚未執行 build、測試或瀏覽器驗收；Production API 尚待家用端完成。
- [ ] ENT 八個 Function 已有 ET101/102/103/104/105/106/201/202 規格與 DEV 頁；下一步依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 繼續盤點下一個尚未完整復刻的 MES 功能，先核對 Form/Service/Core，再查 Oracle DDL。

## 2026-11-16 SMD SD103 儲位基本資料公司端進度

- [x] 從 GitHub main 快轉檢查最新版；本地與 origin/main 均為 3ab417d，沒有新提交。
- [x] 直接讀 WinForms 主畫面、定義窗、wsINV、clsInventory 與更新版 clsBasis_UPD；記錄四狀態篩選、欄位/按鈕、InventoryNo 選取、複合鍵、Copy、批次 Delete/Approve、IssueNo 與 DataStamp 版本差異。
- [x] 用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過本機受保護連線唯讀查 MESTEST.TBLINVLOCATORBASIS DBMS_METADATA 與資料字典；確認複合 PK、沒有 FK/額外索引。新增原始 Oracle DDL 和 PostgreSQL 空表 CREATE SQL，校正 first-phase bootstrap 預設值並刪除未核實欄位註解。
- [x] 新增 Vue DEV 頁 web/src/components/LocatorBasisMaster.vue，路由 /YMES/SMD/Locators、FunctionNo=LOCATOR BASIS；依 WinForms 具備查詢、狀態切換、選列、多選、Add/Edit/Copy/Delete/Approve、已核准庫存挑選器、KD 黃色欄位、稽核及 Apply/Confirm。
- [x] 新增 docs/modules/SMD/儲位基本資料.md；更新資料庫連線查詢紀錄、功能索引、家用端 API/schema handoff。
- [x] 家用端已核對正式 YMES schema，套用 0084（僅授權既有儲位表）、完成登入保護的清單/options/CRUD API，.NET 9 Release build 並部署 SD103 API；readiness=200、匿名 options=401、容器 healthy。正式清單與核准庫存 options 皆為空，未寫入正式測試列；approve 因缺來源 provider/mapping 安全回 503。詳 `docs/modules/SMD/儲位基本資料.md`。
- [ ] 公司端 pull 後檢查 Production `/YMES/SMD/Locators` 呼叫與錯誤處理，並在 DEV mock 完成 Add/Edit/Copy/Delete/Approve 按鈕操作。請補交 `LOCATOR BASIS` Issue/Job provider、mapping、必要 DDL、核准／退回與通知規則，供家用端完成簽核 API；正式有效 Inventory 資料同步後再做正向 CRUD 驗收。
- [x] SD107「生產線別基本資料」已依 Form/Service/Core 完成 DEV 頁、規格、Oracle DDL/PG CREATE 與家用端 API/schema handoff。下一個尚未完成的 SMD FunctionKey 為 SD108「設備狀態監控_區域」。
## 2026-11-16 SMD SD107 生產線別基本資料公司端進度

- [x] 直接對照 frmPDLineBasis / frmPDLineBasisDef、wsSMD、clsSMDBasis 與 clsBasis_UPD；整理欄位、按鈕、ValueList、四種 IssueState、Apply、批次操作、Delete 與 Issue/Job 核准邏輯。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 經本機受保護連線唯讀查得 TBLSMDPDLINEBASIS 完整 DDL、欄位 null/default、constraints、PK/index；未讀業務資料，未執行 Oracle DDL。
- [x] 新增 web/src/components/ProductionLineBasisMaster.vue，路由 /YMES/SMD/ProductionLines，FunctionNo=SMD PDLINE BASIS；Development 使用 localStorage 假資料，Production 只呼叫 API。
- [x] 新增 docs/modules/SMD/生產線別基本資料.md、Oracle source DDL 與 PostgreSQL 空表 CREATE SQL；修正 first-phase bootstrap 的來源 defaults 並移除猜測欄位註解。
- [x] 更新 SMD 規格索引、Oracle 連線查詢紀錄及 todolist_homepc.md API/schema handoff。
- [ ] 家用端 2026-11-17 app-browser 驗收：主 menu 可登入；SMD → 廠區設定 → 生產線別基本資料仍開到「尚未遷移」占位畫面。Production Web 尚未佈署公司端的 Vue 主檔頁。
- [ ] 修復 `web/src/components/AccessoryTypeMaster.vue` 第 52、59 行的 TypeScript 語法錯誤（`row.description||:` 缺少 `||` 後的運算元），再執行 Web build；目前 `npm.cmd run build` 因 TS1109 失敗，阻擋 Vue 主檔部署。
- [ ] `ProductionLineBasisMaster.vue` 已在 main；待 Web build 通過後通知家用端以 SSH 只更新 `ymes-web`，再驗收 Production 頁與 API 串接。家用端 API 健康檢查 200；登入後 GET `/api/smd/pd-line-basis` 回 `[]`；正式 `/options` 回 503，等 ValueList handoff；Approve 也等 Issue/Job handoff。
- [ ] 後續 SMD 頁面：SD108 設備狀態監控_區域、SD109 工位基本資料；依序讀 WinForms Form/Designer/Service/Core，再查缺少的 Oracle DDL。
- [ ] 請以 Oracle ValueListProvider 同一來源查 `TBLSYSVALUELIST` 中 `TABLENAME='TBLSMDPDLINEBASIS'`、`FIELDNAME='PDLINESTATUS'` 的正式值、排序與顯示文字，並交付繁中資源翻譯；不要以 Vue DEV 標籤或舊註解代替。
- [ ] 供家用端實作 Production Approve：核實 Issue/Job/IssueDetail/IssueJobMap 等簽核資料表的 Oracle DDL、資料欄位與 Service 建立流程；目前 YMES 尚無 Issue/Job 表，不能用 DEV 的直接 0→2 模擬代替。

## SMD SD108、SD109 公司端交接（2026-11-17）

- [x] 開始前 pull GitHub main，遠端新版本為 09dfd65；包含家用端 SD106 過帳電腦區域 migration/API 及 SD104/SD105 schema handoff，已一併納入。
- [x] 依 WinForms frmAreaShow、frmAreaShift、frmAreaShiftDef、frmSMDPDLinePositionBasis、frmSMDPDLinePositionBasisDef 與 clsSMDBasis 核對畫面、事件、班別登入狀態檢查及複合鍵。
- [x] SD108 區域圖、縮放/網格、右鍵狀態/歷史、雙擊班別維護與班別人員增刪已做 Vue Development Preview；SD109 搜尋、複合鍵 CRUD/Copy、多選刪除、作業區與 eSOP 選擇、Apply/Confirm 已做 Vue Development Preview。
- [x] Oracle DDL 由本機受保護連線以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀取得；新增兩組 source DDL 與 PostgreSQL 空表 CREATE，並修正 first-phase SQL 中 SD109 defaults/猜測性欄位註解。
- [x] 完成 SMD SD108/SD109 規格、功能索引、DB 查詢紀錄與家用端 API/schema handoff。補明 nullable DataStamp 用 `dataStampIsNull=true` 做精確 NULL CAS，並修正 SD109 刪除請求漏傳版本值。
- [ ] 尚未執行 build、測試或瀏覽器驗收；Production API/schema 需家用端按 todolist_homepc.md 完成。
- [ ] 下一步依 MES_MENU_FUNCTION_INVENTORY 的 ModuleOrder/FunctionOrder 繼續找下一個尚未完整復刻的 Function（接續 MTL），先核對 WinForms Form/Designer/Service/Core，再查 Oracle DDL。


## 2026-11-17 MTL ML106 物料品管項目設定公司端交接

- [x] Pull GitHub main，確認遠端包含 ML102、ML105 最新公司端提交；之後開始 ML106。
- [x] 依 frmMaterialQCItemSet.vb/Designer、wsMTL.LoadMTLQCItem/UpdMTLQCItem、clsMTLBasis、clsQCBasis 核對 Form/Service/Core：前綴查詢與全 IssueState、三種啟用 QC catalog、雙清單多選/雙擊、按 Confirm 才保存、IQC 虛擬站及 QC bind log 副作用。
- [x] 以 Windows PowerShell 5.1 + ODP.NET 既有保護連線，直接唯讀查 MESTEST 三個 QC catalog 與 TBLQCITEMBINDLOG DDL；新增 source DDL 與 PostgreSQL 空表 CREATE SQL。現有 TBLMTLQCITEM、TBLOPQCITEM 沿用已交付 reference SQL。
- [x] 新增 Vue DEV 頁 /YMES/MTL/MaterialQCItems，FunctionNo=MTL QCITEM；保持舊 GET /qc-items 類別範本契約，ML106 改走獨立 GET /qc-item-library；避免載入失敗以空集合覆寫。
- [x] 新增 ML106 規格、索引列、家用端 schema/API handoff。
- [ ] 沒有執行 build、test 或瀏覽器驗收。Production API/schema 尚待家用端，完成後公司端 pull 並逐項對接。
- [ ] 下一步按 MES_MENU_FUNCTION_INVENTORY.md MTL FunctionOrder 繼續下一個未完整遷移功能；不得把簡化 DEV 佔位頁算成完成。


## 2026-11-17 MTL ML103 物料基本資料公司端進度

- [x] Pull GitHub main，確認目前最新為 0e50278。
- [x] 依 frmMaterialBasis / frmMaterialBasisDef、WinForms Designer、wsMTL、clsMTLBasis 核對狀態篩選、MaterialNo 查詢、ValueList 欄位、供應商子 Grid、Add/Edit/Copy、多選 Delete/Approve、Property/QC/Import/GumHour 功能。
- [x] Vue 主 Grid 加入多選核取方塊；核准與刪除逐筆呼叫現有單筆 API，DEV 假資料執行相同狀態轉換及關聯假資料清理。已簽核 Delete 設為不使用，未簽核/不使用 Delete 實體移除。
- [x] Vue 已接上 options API 的 CountWay/CheckLotNo 選項與 GumHour 顯示參數契約；Production API 目前回傳空 CountWay/CheckLotNo，且尚未回傳 MATERIALMULTITIMECTRL/GumMaterialType。另發現現有 Approve API 尚未執行條件式 GumHour 檢查，詳見 todolist_homepc.md。
- [x] 更新 docs/modules/MTL/物料主檔.md 與規格索引；沿用已查 8 張物料表 Oracle DDL/PG CREATE，ML103 無新增資料表。
- [ ] 未執行 build、test 或瀏覽器驗收。Production options API 待家用端補齊來源 ValueList/參數後 pull 回公司端再對照。
- [x] ML104 物料群組資料及後續 FunctionOrder 中的 ML107「物料標籤對應設定」均已完成公司端 DEV 頁與規格；Production API/schema 交家用端。ML107 規格見本檔較後方區塊。

## 2026-11-17 MTL ML104 物料群組資料公司端進度

- [x] 對照 `frmMaterialGroup`、Designer、`frmMaterialGroupBasisDef`、`wsMTL`、`clsMTLBasis`：GroupNo 查詢、無 IssueState、主 Grid 欄位/排序、Add/Edit/Copy/Delete、DataStamp、Apply/Confirm 及下方雙清單替換式成員編輯已記錄。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 透過本機受保護連線唯讀取得 `TBLMTLMATERIALGROUPBASIS` DBMS_METADATA DDL、欄位 Nullable/default、constraints、PK/index；確認兩個欄位以 CHECK constraint 強制 NOT NULL、DataStamp DEFAULT 0 nullable。未讀業務資料、未執行 Oracle DDL，連線秘密未輸出。
- [x] 新增 `database/reference/mestest_mtl_material_group_source_ddl.sql` 及 PostgreSQL 空表參考 `mestest_mtl_material_group_create.sql`；校正 first-phase 物料群組主檔 DEFAULT/NULL 與欄位註解，明細沿用已查來源 SQL。
- [x] 新增 `web/src/components/MaterialGroupMaster.vue`、三層選單 `MTL GROUP` 與 `/YMES/MTL/MaterialGroups` 路徑；DEV 假資料頁包含主 Grid、多選刪除、編輯/複製/套用、稽核欄、類別 lookup、同類已核准物料雙清單與整組儲存。
- [x] 新增 `docs/modules/MTL/物料群組資料.md`，記錄 Form/Service/Core、Oracle DDL、API 交易與 Vue 規則；更新索引、Oracle 連線查詢紀錄及家用端 API/schema handoff。
- [ ] 未執行 build、測試或瀏覽器驗收；Production API/schema 仍待家用端完成。
- [x] ML107「物料標籤對應設定」已完成公司端 WinForms/Service/Core 對照、Oracle DDL 直查、Vue DEV 頁、功能規格及家用端 API/schema handoff，詳見本檔 ML107 區塊。

## 2026-11-17 MTL ML107 物料標籤對應設定公司端進度

- [x] 開始前 pull GitHub main，確認 YMES 已是 `71fef1e`，工作樹乾淨。
- [x] 對照 `frmMTLLabelBasis`、Designer、`frmMTLLabelBasisDef`、`wsMTL`、`wsPRD`、`clsMTLBasis`、`clsBasis_UPD`、`clsProduct`：主畫面 Filter/Like 條件、初始不查詢、Grid 欄位、四個資料操作按鈕、Add/Edit/Copy/Delete、LabelSource=5、MaterialNo=`*`、DataStamp/Audit、Apply/Confirm 與 lookup 限制。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機既有受保護連線直接唯讀呼叫 DBMS_METADATA 並查 ALL_TAB_COLUMNS/ALL_CONSTRAINTS/ALL_INDEXES/ALL_IND_COLUMNS；取得 `TBLMTLLABELMAP` 與 label lookup `TBLPRDLABELBASIS` DDL。只查結構，未讀 MES 業務資料、未執行 Oracle DDL；連線值未輸出。
- [x] 新增兩張表 Oracle source DDL、PostgreSQL 空表 CREATE SQL、`docs/modules/MTL/物料標籤對應設定.md`，並更新功能規格索引、Oracle 連線查詢紀錄及家用端 API/schema handoff。
- [x] 新增 `web/src/components/MaterialLabelMapMaster.vue`，加入 FunctionNo `MTL LABEL MAP BASIS` 三層選單及 `/YMES/MTL/MaterialLabelMaps` route；DEV 頁包含初始空 Grid、三組查詢/lookup、多選刪除、Add/Edit/Copy、LabelSource/物料 lookup、稽核資訊及 KD 黃色輸入樣式。
- [ ] 未執行 build、測試或瀏覽器驗收；Production schema/API 待家用端依 `todolist_homepc.md` 比對及完成。
- [ ] 下一步依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 確認其餘未完成 FunctionNo，再讀 WinForms Form/Designer/Service/Core，查明缺少的 Oracle DDL 並續做 DEV UI。

## 2026-11-17 MTL MLB01 來料 AutoLoader 格式檔設定公司端進度

- [x] Pull GitHub main，從 `99c9fef` 開始；家用端先前已推送的 MTL ML107 內容已同步。
- [x] 直接對照 `frmMaterialVendorAutoLoaderSetup`、`frmMaterialVendorAutoLoaderSetupDef`、相關 Dynamic Parameter/Test File 表單、`wsMTL_Base`、`clsMTLBasis_Industry_Base`；記錄初始不查詢、精確 Folder/Vendor 條件、Grid 可見欄、Add/Edit/Delete/Copy/Query/Close、格式生成、基本檢查、Apply/Confirm、CLOB 與 DataStamp 原始碼差異。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護設定直連 MESTEST 唯讀取得 `TBLMTLVENDORALSCRIPT` DBMS_METADATA DDL 與欄位/NULL/default/PK/index；無業務列查詢、無 Oracle 寫入，連線值未輸出。
- [x] 新增 Oracle source DDL、PostgreSQL 空表參考、MLB01 功能規格、Vue DEV 頁與三層 `物料資料 → 行業包 → 來料AutoLoader格式檔設定` 選單，路徑 `/YMES/MTL/MaterialVendorAutoLoaderSetup`。
- [x] Vue DEV 頁具有初始空 Grid、精確查詢、右側 WinForms 操作按鈕、多選逐筆刪除、唯讀 FormatScript 預覽、Add/Edit/Copy 定義窗、KD 淡黃輸入欄位、格式生成/檢查、CSV/TXT 預覽、動態測試參數、供應商/允許目錄/測試配方選擇器與 localStorage 假資料；Production 呼叫 API，不用假資料。
- [x] 更新 `todolist_homepc.md` 的 schema/API/parser handoff、`docs/DATABASE_CONNECTION.md` 及功能規格索引。
- [ ] DEV 測試檢查、build 與瀏覽器驗收未執行；使用者未要求測試。
- [ ] 家用端完成 YMES live schema 比對、migration/API 後，公司端 pull 並核對 Production 契約。
- [x] 2026-11-17 已完成 EQP `B_EQP AUTOLOADER SETUP` WinForms Form/Service/Core/DDL 對照、Vue DEV 頁及家用端 API/schema handoff；後續項目改從功能目錄中下一個尚未完成的 Function 選取。

## 2026-11-17 QC402 次分類基本資料公司端進度

- [x] 開工前 pull `origin/main`，確認 `0d16dac` 最新且工作樹乾淨。
- [x] 對照 `frmSClassBasis`/`frmSClassBasisDef`、`wsQC`、`clsHoldBasis`：主 Grid、MClassNo 已簽核 lookup、CRUD/Copy/Apply、四種狀態、DataStamp、`SCLASS BASIS` Issue Job 簽核及 `QC_SClassDataImport`/`SClassDataImporter` 規則。
- [x] Windows PowerShell 7 不相容舊版 ODP.NET 初始化；改用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，透過公司端既有受保護設定直連唯讀查 `MESTEST.TBLQCSCLASSBASIS` table DDL 及 `PK_TBLQCSCLASSBASIS` unique index DDL。只讀結構，沒有查業務列/執行 Oracle DDL，連線值未輸出。
- [x] 已建立 Oracle source DDL 與 PostgreSQL 空表 CREATE SQL；只保留 SClassNo PK，來源沒有 FK。MClassNo approved rule 由 QC402 API 查核，沒有在 SQL 中加 FK。
- [x] 已加入 Vue `/YMES/QC/SClassBasis` DEV 假資料頁、三層 QC 選單、`QC402` route、MClass 已簽核 lookup、主 Grid/表單、四狀態、多選刪除/核准及 SClassImport 預覽/逐組結果/取消 UI。
- [x] 已新增 `docs/modules/QC/次分類基本資料.md`，並更新規格索引、Oracle 查詢紀錄與 `todolist_homepc.md` API/schema handoff。
- [ ] 未執行 build、測試或瀏覽器驗收；Production API/schema 依家用端交接完成後再 pull 核對。沒有新增 API implementation。
- [ ] 下一段依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 接續 QC 尚未完成 Function；每頁先讀 WinForms Form/Designer/Service/Core，再查缺少的 Oracle DDL 與實際 CREATE SQL/API handoff。


## QC202 計數管制內容（公司端 2026-11-17）

- [x] 已 pull 最新 main；公司端完成 QC202 Vue DEV 頁、三層選單與 WinForms / Service / Core 規格。
- [x] Oracle TBLSPCATTLIMIT 沿用 QC201 透過 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀查 MESTEST 取得的 DBMS_METADATA/欄位/索引結果；新增 QC202 單表 source DDL reference，未讀業務資料、未在 Oracle 執行 DDL，未將連線秘密寫入 Git。
- [x] 建立 PostgreSQL JSONB 動態因子空表 CREATE reference；明確標示這是 YMES schema 適配，供家用端比對，不是可直接執行的 migration。
- [ ] 非自由文字 Factor 的正式 Reference 契約，統一依本檔頂部「QC201／QC202 公司端來源補交」補到 QC109／QC110 共用來源文件；不重交已存在的 QC202 CREATE SQL。QC202 API、JSONB／nullable CAS、部署與 app-browser 驗收仍屬家用端工作，本條不代表已完成正式驗收。
- [x] 後續接續 QC203 計數品管項目判別法則對應：已先讀 Form/Service/Core，並以 PowerShell 5.1 + Oracle.ManagedDataAccess 從 MESTEST 唯讀取得三張專用表 DDL；完成 Vue DEV 畫面與 API/CREATE SQL handoff。

## 2026-11-17 QC203 計數品管項目判別法則對應公司端進度

- [x] 直接閱讀 QC_AttRuleMap 的四個 WinForms Form/Designer 程式、wsQC、clsQCBasis；追查狀態查詢、FactorOnline、RuleNo/ComponentCollect、RetestLot、Plan/Rule 選擇、抽樣參數、CRUD、Issue Job 與歷史刪除副作用。
- [x] 使用本機既有受保護連線設定，以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接連至 MESTEST，唯讀取得 TBLSPCQCATTRULEMAPBASIS、TBLSPCQCATTRULEMAPDETAIL、TBLSPCQCATTRULEMAPPARAMETER 的 DDL 與獨立索引；無業務列查詢、無 Oracle DDL 執行、連線秘密未輸出。
- [x] 新增 Oracle source DDL 與 PostgreSQL JSONB 因子值 CREATE 參考；標註三張 Oracle 表沒有 FK、serial sequence 是 YMES 建議，家用端需先比較 live schema 與共用 ID service。
- [x] 新增 /YMES/QC/AttributeRuleMap Vue DEV 頁與品質資料三層選單；完成已核准 QC Item 查找、四狀態、動態因子欄、主/Detail/Parameter 清單、Add/Edit/Copy/Delete/Approve、RetestLot/Plan/Rule/Parameter 編輯及獨立假資料。
- [x] 新增 QC203 功能規格並更新規格索引、Oracle 查詢紀錄、本待辦與家用端 API/schema handoff。舊 Core 刪除未刪 Parameter 的 orphan 行為和 YMES 完整交易清理差異已記錄。
- [ ] 尚未執行 build、測試或瀏覽器驗收；Production API/schema 待家用端完成後，公司端 pull 最新 main 再對接驗收。
- [x] 已於 2026-11-17 pull 最新 main，完成 QC204「刪除計數型品管項目量測記錄」Vue DEV 畫面、WinForms/Core 規格與 API handoff，使用既有 QC201 Oracle DDL reference，未新增表。
- [x] QC205「計量品管項目」已完成公司端 Vue DEV 頁與 API/schema 規格交接；進度與家用端待辦見本檔末段及 `todolist_homepc.md`。

## 2026-11-17 QC204 刪除計數型品管項目量測記錄公司端進度

- [x] 閱讀 frmQCItemDeleteForAttributes Form/Designer、wsQC Load/Delete methods、clsQCBasis Load/Delete Core；確認狀態範圍、Log 旗標、四種日誌刪除表、Tape Form 特例及歷史成功訊息被包裝成失敗的行為。
- [x] 沿用 `database/reference/mestest_qc_item_attributes_source_ddl.sql` 已有 QC Item master/BasisLog/DetailLog/EditLog/Tape DetailLog Oracle DDL；確認本功能不新增表，因此不另造 CREATE SQL，也未再次連 Oracle。
- [x] 新增 `/YMES/QC/AttributeMeasurementDelete` Vue DEV 頁、QC204 品質資料三層選單路由、操作確認、多選逐筆刪除與假資料回饋。
- [x] 新增 QC204 功能規格、模組索引、資料庫紀錄，以及家用端 log schema/API handoff。
- [ ] 尚未執行 build、測試或瀏覽器驗收；等待家用端 API/schema 完成後回公司端 pull 驗收。
- [x] QC209 的 WinForms Form/Designer/Service/Core 已核對，UI 與 API/schema handoff 已完成；詳本檔末段。
## QC205 計量品管項目公司端進度（2026-11-17）

- [x] 已 pull 最新 `origin/main`（本次 Already up to date），基於目前 THEIL BU1 WinForms 客製版直接讀主表、Define、Memo Forms、Designer、wsQC/Core 與共用 Parameter/Factor/OP/Simulation/SamplePlanChange 實作；非僅依截圖。
- [x] 已新增 `/YMES/QC/VariableQcItem` Vue 3 DEV 頁，含主 Grid、四 IssueState、CRUD/Copy/Delete/Approve、欄位驗證、Factor/Parameter/OP/Simulation/SamplePlanChange/Memo 視窗、假資料；複製會比對 QCItem/目標 Plan 參數並提供 WinForms 來源選擇器。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 透過本機受保護設定直連 MESTEST，只讀取得 Memo/變數量測/引用檢查所需 Oracle DDL；不讀業務列、不執行 Oracle DDL、不輸出或提交連線秘密。四個 Oracle 舊刪除目標在 MESTEST 不存在，已記錄。
- [x] 已新增 Oracle source DDL、Memo PostgreSQL Create 參考、`docs/modules/QC/計量品管項目.md`、索引及 DB 連線查詢紀錄，並在 `todolist_homepc.md` 寫明 API/schema handoff。
- [ ] 尚未執行 build、測試或瀏覽器驗收；家用端完成 PostgreSQL schema/API 後，公司端 pull 最新 main 並做 Production API 對接驗收。
- [x] QC209「計量品管項目管制法則對應」公司端 Vue DEV 頁、規格與 Create/API handoff 已完成，見本檔末段。

## QC209 計量品管項目管制法則對應公司端進度（2026-11-17）

- [x] 已直接閱讀 `STD/MESWin/QC/QC_ItemRule/frmQCItemRule.vb`、`frmQCItemRuleDef.vb`、wsQC 與 `clsQCBasis`：確認 QC Item lookup 預設已核准、SPCID 依 ChartType、候選規則只載已核准、四個 Action 分類、SPK 停用 Wait、Confirm/Apply 完整替換整組映射。
- [x] Oracle `TBLQCITEMRULE` DDL/PK 沿用 QC205 之前由 PowerShell 5.1 + Oracle.ManagedDataAccess 直接查得的 `mestest_qc205_variable_dependencies_source_ddl.sql`；`TBLQCRULEBASIS` 沿用 QC108 source DDL。已找到，不需重新查 Oracle，也未使用 DBeaver UI。
- [x] 建立 `/YMES/QC/VariableItemRuleMap` Vue 3 DEV 頁、QC209 route/三層 fallback menu、獨立 mock 資料、QC Item 查詢、四分類多選移動、ChartType/SPCID 與 Apply/Confirm。
- [x] 新增 `mestest_qc209_variable_item_rule_map_create.sql`、QC209 功能規格、模組索引、Oracle 查詢紀錄與 `todolist_homepc.md` API/schema handoff。
- [ ] Production API/schema 待家用端完成；本頁未執行 build、測試或瀏覽器驗收。家用端完成後公司端 pull 最新 main，以 QC209 Production API 驗收。
- [x] QC210「刪除計量型品管項目量測記錄」公司端 Vue DEV 頁、WinForms 規格、Oracle DDL 來源引用與 PostgreSQL Create/API handoff 已完成，詳本檔末段。
- [ ] QC 頁面 Production API/schema 待家用端完成。公司端未執行 build、測試或瀏覽器驗收；家用端完成後 pull 最新 main 驗收，再按 MES_MENU_FUNCTION_INVENTORY.md 繼續尚未遷移功能。

## QC210 刪除計量型品管項目量測記錄公司端進度（2026-11-17）

- [x] 已直接讀取 QC_ItemDeleteForVariables Form/Designer、wsQC Load/Delete Service、clsQCBasis Load/Delete Core；確認 IssueState -1、0 清單、Visible Grid columns、Log=Log 分支和逐筆多選操作。
- [x] 已核對保存的 MESTEST Oracle DDL：計量量測 log 來源沿用 QC205/201 的直接唯讀 DDL reference；本次未重連 Oracle，也未查看業務列或使用 DBeaver。
- [x] 已新增 /YMES/QC/VariableMeasurementDelete Vue 3 DEV 頁，含 QC210 三層選單、-1/0 清單合併、WinForms 欄位與 ValueList、點列/多選、確認刪除、逐筆結果及獨立 DEV mock。表頭與選取色使用黃橘色系。
- [x] 已新增 QC210 功能規格及 PostgreSQL Create SQL 參考，並更新 MODULE_REPLICATION_SPEC_INDEX.md、docs/DATABASE_CONNECTION.md 與 todolist_homepc.md。
- [ ] 家用端尚未完成 QC205/209/210 Production API/schema；公司端未做 build、測試或瀏覽器驗收。

## QC212 計量品管項目群組公司端交接（2026-11-17）

- [x] pull `origin/main`（Already up to date），依 Customer/Production THEIL BU1 原始碼閱讀群組主 Form、Define Form、Memo Form/Designer、共用 Include/Parameter/OP/Calculate Script 子視窗，以及 `wsQC`、`clsQCBasis`；依據不是截圖。
- [x] 完成 `/YMES/QC/VariableItemGroup` Vue 3 DEV 畫面與三層選單，包含四狀態/GroupNo 查詢、上下主/明細 Grid、Add/Edit/Delete/Copy/Approve、雙清單 Add QC/順序、Remove QC、Parameter、Op、Calculate Script、Memo；使用獨立 localStorage 假資料及 KD 黃橘配色。
- [x] 主/明細/核准/刪除/Copy/Memo 的實際限制與 legacy 差異已寫入 `docs/modules/QC/計量品管項目_群組.md`。已整理 API handoff，並記錄 QCITEM_G Issue Job、WIP 刪除檢查、DataStamp 與 Memo Type=1。
- [x] Oracle DDL 沿用既有 PowerShell 5.1 + Oracle.ManagedDataAccess 唯讀 metadata 擷取：主表、明細、計算腳本、Memo 及共用表都已有 Oracle source reference；本次未再次連 Oracle、未讀業務資料、未在 Oracle 執行 DDL。
- [x] 新增 `database/reference/mestest_qc212_item_group_create.sql`，供家用端核對並補缺的 `tblqcitemgroupdetail`、`tblqccalculatescript` PostgreSQL 建表參考；主表與 Memo 既有 Create reference 已在規格中引用。
- [x] 更新 `todolist_homepc.md` 最新 QC212 schema/API handoff、`docs/DATABASE_CONNECTION.md`、`docs/MODULE_REPLICATION_SPEC_INDEX.md`。
- [ ] 公司端未連 YMES PostgreSQL，未執行 build、測試或瀏覽器驗收；家用端完成 migration/API 後公司端 pull 再驗收。下一項依目錄為 QC213 計數品管項目群組。

## QC212 家用端 API／正式部署交接（2026-11-27）

- [x] 家用端已建立模組規格 `docs/modules/QC/計量品管項目_群組.md`、資料庫 migration 0089、登入保護 API，並部署至 `/YMES/API`；Web/API 分離架構維持原設定。
- [x] 家用端 app-browser 已 Demo 登入，確認 QC212 路由、群組清單 API、查詢、空白新增必填檢核及未選資料的操作防護。正式群組與所有 lookup 資料均為 0 筆，沒有新增正式測試資料，尚未完成有資料時的寫入往返驗證。
- [ ] 公司端同步 `origin/main` 後確認原生 MES `TBLQCITEMPARAMETER`／Parameter 表單 `SpecType` 0/1/2 的對應語意；提供來源 Form／Service/Core 的程式碼位置或實際讀寫欄位，不需要連 PostgreSQL 或 SSH。
- [ ] 確認 WinSPC Form、QC Class 的原生 lookup 來源與篩選條件；家用端目前是依既有群組／變數 QC Item 欄位推導選項，正式參照表尚未證實。
- [ ] 依來源證據修正 QC212 Vue/API 規格；確認後由家用端負責 PostgreSQL/API/正式部署，公司端維持 Vue/UI 與原生 MES 行為查證。
- [ ] 公司端仍不可連 YMES PostgreSQL 或 SSH；所有 DB/schema/API 部署由家用端處理。

## QC213 計數品管項目群組公司端交接（2026-11-17）

- [x] 依 STD WinForms frmQCItemAttOrderGroup/Define、共用 QC_ItemGroupInclude（IsAttributes=True）、QC_ItemOp（QCType=3）、wsQC 與 clsQCBasis 核對欄位、按鈕、狀態、刪除/簽核規則；沒有用截圖代替原始碼。
- [x] 新增 /YMES/QC/AttributeItemGroup Vue 3 DEV 頁並掛到品質資料 > 品管設定 > 計數品管項目_群組。包含四狀態及 GroupNo 查詢、上下 Grid、Add/Edit/Delete/Copy/Approve、雙清單 Add QC、移除/排序及共用 OP 對應欄位；使用獨立 localStorage 假資料與 KD 黃橘色系。
- [x] 依 PowerShell 5.1 + Oracle.ManagedDataAccess 透過本機受保護連線唯讀取得 QC213 主/明細及硬刪 OP/PRD 依賴 DDL/欄位/PK/index；WIP 檢查表沿用既有來源 DDL。沒有查詢 MES 業務列、沒有在 Oracle 執行 DDL，連線資料未輸出。
- [x] 新增 Oracle source DDL reference、含 WIP/OP/PRD 關聯表的 PostgreSQL schema-only CREATE 參考、QC213 功能規格、DATABASE_CONNECTION.md 與 MODULE_REPLICATION_SPEC_INDEX.md 更新。
- [x] 更新 todolist_homepc.md：先完成既有 QC212 API/schema，再依 QC213 handoff 比對所有主/明細/硬刪依賴及 YMES live schema，僅補缺 migration，實作 QC213 API/Issue Job/共用 QCType=3 operation。
- [x] 家用端已完成 QC213 migration 0090、登入保護 API 與正式部署；Demo app-browser 已驗證清單、GroupNo 查詢、四狀態篩選和空白新增必填檢核。正式資料為空，未灌入測試業務資料。
- [ ] 公司端 pull 到此版本後，確認 `/YMES/QC/AttributeItemGroup` 正式模式呼叫家用端 API，Development 模式仍可用 localStorage 假資料完成群組、明細排序及 QCType=3 作業站互動；發現契約差異時更新此模組 MD。公司端不可連 YMES PostgreSQL 或 SSH。

## 2026-11-18 QC409 OCAP異常單處置調整公司端進度

- [x] 已直接閱讀 STD/MESWin/QC/QC_OCAPDispositionAdjust/frmOCAPDispositionAdjust.vb、Designer、frmOCAPProcessDraw.vb、wsQC.LoadERFJoinOCAPDisposition、wsWIP.Exe_ERF_Disposition 與 clsLot.UpdOCAPAndERF_Disposition/OCAP helper。已記錄兩種動作、查詢條件、單筆作用列、同 ERF 多 Hold Item 的最終結案差異、LotStamp、WIP/OCAP side effects。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 使用既有受保護 MESTEST 設定，唯讀取得三張 OCAP 專用表 DDL 與 11 張共用 ERF/WIP/通知相依表 DDL/索引；未讀業務資料、未在 Oracle 執行 DDL，未輸出或提交連線秘密。
- [x] 已建立 /YMES/QC/OCAPDispositionAdjust Vue DEV 頁、QC409 menu/route/元件掛載、功能規格、Oracle DDL reference、三張專用表 PG CREATE-only handoff，更新 module index、DATABASE_CONNECTION.md 及家用端 API/schema TODO。
- [ ] Production API/schema 尚未實作；公司端未連 YMES PostgreSQL，未執行 build、測試或瀏覽器驗收。家用端完成 QC409 API/schema 後 pull，對照真 API/錯誤與交易行為整合驗收。
- [ ] 接續依 docs/MES_MENU_FUNCTION_INVENTORY.md 遷移下一個尚未完成的 Function；各功能先追 WinForms Form/Service/Core，再查缺的 Oracle DDL，完成 DEV UI/規格/API handoff 並 push。

## 2026-11-18 公司端進度：OP103 作業站類別資料

- [x] 直接對照 frmOPType/Designer、frmOPTypeDef/Designer、wsOP.Load/Add/Edit/Delete/ApproveOPType 與 clsOpBasis；記錄四狀態查詢、Grid 隱藏狀態/DataStamp、定義窗欄位、OP namespace 衝突、Property cascade、IssueNo 與狀態轉移。
- [x] 使用 PowerShell 5.1 + Oracle.ManagedDataAccess 直連受保護連線唯讀取得 MESTEST.TBLOPTYPE 原始 DDL/index；沒有讀業務資料、沒有在 Oracle 執行 DDL、未輸出連線秘密。完成 Oracle source DDL 和 PostgreSQL CREATE-only 參考。
- [x] 新增 /YMES/MasterData/OperationTypes Vue DEV mock UI 與 OP → 作業站設定 → 作業站類別資料路由、四狀態/查詢/清單/新增/修改/複製/刪除/核准/Property，KD 黃色欄位與 WinForms 版型。
- [x] 新增 OP103 規格、模組索引、資料庫連線 provenance、家用端 live schema/API handoff，並在 OP Basis 規格互連。
- [ ] Production API/schema 由家用端按 todolist_homepc.md 實作；未連 YMES PostgreSQL，未執行 build、test 或 browser 驗收。公司端持續依 docs/MES_MENU_FUNCTION_INVENTORY.md 下一個未遷移 WinForms 功能直接閱讀程式碼。

## OP101 作業站法則設定（公司端 2026-11-18）

- [x] 直接閱讀 `frmOPControlRule`/Def、`wsOP.Load/Add/Edit/DeleteOPControlRule`、`clsOpBasis` 與 `clsBasis_UPD.EditOPControlRule`；確認查詢 RuleNo、只顯示 RuleClass=0、無 IssueState/Approve、實體刪除及 DataStamp CAS。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直連受保護設定，只讀取得 `MESTEST.TBLOPCONTROLRULE` Oracle DDL、constraint/index metadata；僅 RuleNo PK unique index，無 FK/額外 index。存 Oracle source DDL 與 PostgreSQL CREATE-only 對照。
- [x] 新增 `/YMES/OP/ControlRules` Vue DEV 頁和 OP 三層選單。清單欄位、Add/Edit/Copy/Delete、定義欄位、Send Mail 群組 lookup、DataStamp/audit、legacy Apply payload 差異均已整理。
- [x] 新增 `docs/modules/OP/作業站法則設定.md`、模組索引、Oracle 連線查詢紀錄，以及本段家用端 API/schema handoff。
- [ ] 本段依工作規則未執行 build、test 或瀏覽器驗收；推送後下一項接續 OP102「企業邏輯設定」，先從 WinForms Form/Service/Core 原始碼開始。

## OP102 企業邏輯設定（公司端 2026-11-18）

- [x] 直接閱讀 frmBusinessRuleBasis/Def、wsOP、clsOpBasis、clsBasis_UPD；記錄三種 RuleMethod、plugin/interface/scenario options、四狀態 CRUD/簽核/刪除、DataStamp 與 Apply/Confirm。
- [x] Windows PowerShell 5.1 + Oracle.ManagedDataAccess 受保護連線唯讀取得 MESTEST.TBLOPBUSINESSRULEBASIS 與 TBLOPSCENARIOBASIS DDL/index/constraint metadata；各表只有 PK index、無 FK/額外索引；未讀業務列、未執行 Oracle DDL。
- [x] 建立 /YMES/OP/BusinessRules Vue DEV 假資料頁與 OP 設定三層選單、路由、狀態/查詢/多選/CRUD/核准、欄位條件、稽核展示。
- [x] 建立 OP102 詳細規格、兩張 Oracle source DDL 與 PostgreSQL CREATE-only 參考、索引與資料庫連線 provenance、家用端 API/schema handoff；補上作業站主檔規格交互連結。
- [ ] 按工作規則未執行 build、test 或 browser 驗收；Production API/schema 待家用端依 todolist_homepc.md 完成。家用端 push 後公司端 pull 對接。
- [ ] 接續依 docs/MES_MENU_FUNCTION_INVENTORY.md，直接閱讀下一項尚未遷移 WinForms Form/Service/Core，查缺漏 Oracle DDL，完成 UI/spec/handoff 並 push。

## 2026-11-18 公司端進度：OP105 作業站群組資料

- [x] 直接讀取 frmOPGroupBasis / frmOPGroupBasisDef / frmOPGroupDetailDef、wsOP、clsOpBasis、clsBasis_UPD；整理主檔/明細欄位、雙 Grid、ADD/EDIT/DEL/Copy/Check、DataStamp、已核准作業站與區段 lookup。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀取得 MESTEST.TBLOPGROUPBASIS、TBLOPGROUPDETAIL DDL 與 ALL_TABLES/ALL_INDEXES/ALL_CONSTRAINTS；兩表僅 PK unique index，無 FK/額外 index。未查業務列、未在 Oracle 執行 DDL/DML。
- [x] 新增 /YMES/OP/Groups Vue DEV 假資料雙 Grid/表單/lookup/檢核並接上作業站資料→作業站設定→作業站群組資料選單。
- [x] 新增 OP105 規格、Oracle source DDL、PG CREATE-only SQL、校正 first-phase 新庫 DEFAULT 0，更新 module index、資料庫 provenance 與 todolist_homepc.md。
- [ ] 補 `frmOPGroupBasisDef` → `LoadPSDefine` 的真實生產區段狀態篩選／缺值規則；家用端對新建／變更 PS 採已核准 state2 的明載 YMES 保守規則並持有引用鎖，未變既有 raw／失效 PS 保留，`*` 沿用來源全區段語意。本條只要程式／系統 metadata 證據，不需重交已有 DDL、連 PostgreSQL 或 SSH，也不阻斷家用端現有 writer。
- [ ] 尚未連 YMES PostgreSQL、未實作 API/schema；未執行 build、test 或 browser 驗收。已列明 API 路徑與 live schema/defaults 核對項目給家用端。
- [ ] 推送 OP105 後依 docs/MES_MENU_FUNCTION_INVENTORY.md 接續下一個尚未完成 WinForms 功能；家用端 API/schema push 後 pull 並整合。

# 2026-11-18 辦公室端續作：產品主檔 PD102

公司端依 frmProductBasis_THEIL_BU1 建立產品專用 Vue DEV 頁並接入 product-master 路由；整理主表單、IssueState、Add/Edit/Copy/Version/Approve/Delete、Process/BOM/EQPConstraint、WinForms 服務邏輯與七張 Oracle 主/關聯表 DDL/字典。規格為 docs/modules/PRD/產品主檔.md，Oracle/PG 參照為 database/reference/mestest_prd_product_basis_*。Oracle ProductProperty 的 DBMS_METADATA 發生 ORA-03135，欄位/約束依字典重建並已標註。家用端 API/schema 未完成。

下一個公司端工作：
1. PD_ProductProcess、frmProductBOM_THEIL_BU1 的流程與 BOM DEV 子表單已完成；產品屬性 DEV 子表單也已完成，分別見 `產品主檔子表單.md`、`產品主檔產品屬性.md`。
2. Business Rule、OPDescription、RecipeGroup、Accessory DEV 已完成並有家用端 API/schema handoff；接續 Resource、SubOP、Program、Default、RunTime、QC Item、Packing Set、EQPCapItem、eSOP、EquipmentSpec、APS、Bin、GBOM Import/Export、Product Import。每項直接閱讀 WinForms Form/Designer/Core/Service，記錄欄位、狀態規則、資料表和服務；DDL 缺漏時用受保護 PowerShell Oracle 連線查字典，不可猜。
3. Product API/關聯 schema 由家用端接手後，回來核對 API contract 與 UI，避免公司端重複改 API。
4. 依 MES 全功能目錄繼續下一個待遷 Function；每一段維護規格索引/TODO，假資料限定 DEV。

頁面底部 Set ... 與 Expand All 帶入選取流程列上下文；BOM Set 開啟該產品 BOM 遷移入口。WinForms Designer 設 Visible=False 的 QTY Conversion 與 DisApprove 沒顯示。window.print() 只是產品包裝 BOM 報表的 DEV 簡化。正式模式目前能載現有產品/流程/BOM，其餘欄位與子功能仍待家用端補 API 契約。

## PRD PD102 產品流程／BOM 子表單續作（2026-11-18）

- [x] 直接對照 `STD/MESWin/PRD/PD_ProductProcess/frmProductProcess.vb`：544×462 視窗、MOType/PS/Process 查找、Current/Specified、Default 唯一、暫存 Add/Del、Apply/Confirm/Close 與 Net Flow 檢查。
- [x] 直接對照客製 `Customer/Production/MESWin/PRD/PD_ProductBasis_THEIL_BU1/frmProductBOM_THEIL_BU1.vb`：719×516 Tree/Node Define、右鍵節點權限、產品/材料版本、投入點、數量、損耗率、Specified、LOTCREATE、材料群組/替代料與遞迴樹。
- [x] 新增 `ProductProcessEditor.vue`、`ProductBomEditor.vue` 並接入 `ProductBasisMaster.vue`。DEV 假資料的流程與 BOM 可新增/刪除/修改/檢視並保存至產品專用 localStorage；正式 API 模式唯讀。LOOKUP 只用 DEV 假資料，不能當正式選項。
- [x] 新增 `docs/modules/PRD/產品主檔子表單.md`，更新家用端 API/schema 待辦。
- [ ] 產品主檔其他側邊子功能仍待閱讀各自 WinForms Form/Core/Service 後實作；不可用本次子表單完成狀態代表 PD102 所有側功能已完成。
- [ ] 未執行 build/test/browser 驗收。完成同步 YMES 後 commit/push，再依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 排定下一個未完成 FunctionNo。

## PRD PD102 產品屬性子表單續作（2026-11-18）

- [x] 直接閱讀 `frmProductProperty`/Designer、`frmProductPropertyDef`/Designer、`wsPRD` 及 `clsProduct`：四狀態、清單欄位與隱藏 DataStamp、ADD/EDIT/DEL/Copy/Approve、PropertyType=5 已核准 SYS Element 查找、MES Parameter 值選取、Apply/Confirm/Close、`PRD PROPERTY` 簽核 Job 分流。
- [x] 新增 `ProductPropertyMaster.vue`：684×486 清單、496×276 定義窗、MES/KD 黃色輸入、狀態篩選、多選/逐筆刪除、ACTIVE 標 UNUSED、Apply/Confirm、Property 與 Parameter DEV lookup、DEV localStorage。
- [x] 正式 API 模式唯讀；DEV 假核准採未配置簽核 Job 的直接 ACTIVE 情境。Controlled 僅為 SYS Element Basis 資訊，產品表不存 Controlled。
- [x] 新增 `docs/modules/PRD/產品主檔產品屬性.md`，更新 PRD 主規格/索引、`todolist_homepc.md` API/schema handoff。
- [ ] 未執行 build/test/browser；按工作規則僅做靜態檢閱。現有 TBLPRDPRODUCTPROPERTY Oracle DDL 由字典重建且已存在，家用端先查 YMES schema/migration，再決定 API mapping/migration。
- [x] PD102 `Parameter` 已依 WinForms Form/Designer、wsPRD、clsProduct 完成 DEV 子視窗及 Oracle 字典/SQL handoff，詳見本檔新增段落。

## PRD PD102 產品 Parameter Setup（公司端 2026-11-18）

- [x] 直接閱讀 `PD_ParameterSetup/frmParameterSetup.vb`、Designer、`wsPRD`、`clsProduct`。依實際右鍵旗標復刻 Product Process OP/All PS OP、PS/OP/Attrib/Rule/Equipment/Recipe 階層，Condition OP，右側 OP/Attrib/Rule/Equipment/Condition OP tabs；QCItem Tab 在 WinForms Load 時移除。
- [x] 新增 `web/src/components/ProductParameterSetup.vue` 並接到 PD102 Parameter；DEV 支援 OP 多選、Condition OP、Lot/Component Attrib、一般 Rule、設備多選、RecipeGroup 及唯讀 Recipe Detail；DEV localStorage；正式 API 模式唯讀。
- [x] 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 對 MESTEST 直接查 `ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_CONS_COLUMNS`、`ALL_INDEXES`、`ALL_IND_COLUMNS`、`ALL_TRIGGERS`。8 張表結構 metadata 已取得；沒有 FK/Trigger。`DBMS_METADATA.GET_DDL` 回 SocketException，故 Oracle source DDL 依 Oracle 字典欄位/約束/索引邏輯重建，不含實體 tablespace/storage。
- [x] 新增 Oracle source DDL 與 PostgreSQL CREATE-only reference、`docs/modules/PRD/產品參數設定.md`，更新 PRD 主規格、索引、家用端 handoff 及 DB query provenance。
- [ ] 未執行 build/test/browser；未連 YMES PostgreSQL，未部署 SQL，正式 API 模式仍唯讀。
- [x] PD102 Business Rule 已依真實入口 `btnBusinessRule_Click`、`frmProductOPBusinessRule`/Draw、wsPRD/Core/Service 完成 WinForms 規格、DEV UI 與 homepc API/schema handoff；注意真正入口不是名稱相近的 `frmPRDOPRule_THEIL_BU1`。
- [x] PD102 OPDescription DEV/Oracle DDL 已由 commit `dde7973` checkpoint，完成靜態 code review；此段未執行 build/test/browser，Production API/schema 由家用端依 handoff 完成。


## PRD PD102 Business Rule DEV UI（2026-11-18）

- [x] 核對真實入口 `btnBusinessRule_Click`、`frmProductOPBusinessRule`/Draw、WinForms Designer、`wsPRD`、`clsProduct`、Service graph validation；排除名稱相近但不同的 `PD_PRDOPRule_THEIL_BU1`。
- [x] 完成產品 OP 清單/圖形預覽及 Default/Close 版面、Add/Edit/多選 Del、圖形節點/連線/Phase 編輯、NetFlow readonly 的 DEV UI，接至 ProductBasisMaster 並只寫專用 localStorage。
- [x] 新增 `docs/modules/PRD/產品商業規則.md`；重用 Parameter 階段已查到的三張 Oracle 表與既有 DDL/PG CREATE 參照，沒有重複 Oracle query、沒有新增表或 CREATE SQL。
- [ ] Production API、OP/Phase/Business Rule/Template lookup、Lassalle XML serializer 尚待家用端完成；Default、樣板及 catalog 現在仍為 DEV 假資料。
- [x] OPDescription DEV UI/DDL/規格 checkpoint 已提交為 `dde7973`；靜態檢閱已完成，未執行 build/test/browser。Production API/schema handoff 見本檔末尾。

## PRD PD102 OPDescription 公司端檢查點（2026-11-18）

- [x] 依 PD102 真實 `btnDescription_Click` 入口，閱讀 `frmProductOPDescription`/Def/Designer、`wsPRD.Load/Add/Edit/DelPRDOPDescription`、`clsProduct`/`clsBasis_UPD`，確認 Add/Apply/Confirm/多選 Delete、PS lookup、IssueState、DataStamp 與產品 Default/Copy 的邊界。
- [x] 以 Windows PowerShell 5.1 + 受保護 Oracle 設定直連 MESTEST，唯讀取得 `TBLPRDOPDESCRIPTION` DBMS_METADATA DDL、欄位、PK/index、FK/trigger metadata；無業務資料列，未執行 Oracle DDL/DML。
- [x] 直接讀取 WinForms、wsPRD、Core，並以 PowerShell 5.1 + Oracle.ManagedDataAccess 取得 `TBLPRDOPDESCRIPTION` DDL/字典；只讀 metadata，未讀業務列或執行 Oracle DDL/DML。
- [x] 已在公司端工作區建立 `ProductOpDescriptionSetup.vue` 並接至 PD102；DEV 支援清單、流程/OP 假查找、Add/Edit/多選 Delete、audit/DataStamp 與狀態唯讀，只寫 localStorage。Oracle source DDL、PostgreSQL CREATE-only 與規格文件已建立。
- [x] 已靜態複核元件、WinForms 操作流程與資料欄位；修正輸入欄位字型宣告。未執行 build/test/browser，未連 YMES PostgreSQL；Production API/schema/lookup 尚待家用端。
- [x] OPDescription 已完成靜態複核並建立 homepc handoff；RecipeGroup WinForms/Service/Core/Oracle metadata、DEV UI 與 handoff 已於本次段落完成。

## PRD PD102 RecipeGroup 指派公司端檢查點（2026-11-18）

- [x] 依 `btnRecipeGroup_Click` 追至 `PD_ProductRecipe`、`frmProductRecipe`/Def、`wsPRD.Load/Add/Edit/DelPRDRecipe`、`clsProduct`；確認 ProductNo/Version 關聯、hidden Edit/Find、Apply/Confirm/Delete、IssueState 未被子視窗使用及刪除省略 RecipeGroup 會刪整個產品版本的邊界。
- [x] Windows PowerShell 5.1 + 受保護 Oracle profile 直連 MESTEST，只讀取得 `TBLPRDRECIPE`、`TBLPRDRECIPEBASIS` DDL/字典；無業務資料列，未執行 Oracle DDL/DML。
- [x] 新增 `ProductRecipeGroupSetup.vue` 並接到 PD102，DEV 依產品版本保存關聯 localStorage，含多選刪除、已核准目前版查找、Add/Apply/Confirm/Close；Production API 未接線時唯讀。
- [x] 新增 `docs/modules/PRD/產品RecipeGroup.md`、Oracle source DDL、PostgreSQL CREATE-only 參照，更新主檔規格、DB connection provenance、兩個規格索引及 homepc API/schema handoff。
- [ ] 未執行 build/test/browser，未連 YMES PostgreSQL，未部署 SQL。RecipeGroup DEV/DDL handoff 已完成；Accessory checkpoint 接續如下。

## PRD PD102 Accessory 公司端檢查點（2026-11-18）

- [x] 閱讀 THEIL BU1 PD102 `btnAccessory_Click`、`frmPRDAccessory_THEIL_BU1` Form/Designer、`frmPRDAccessoryDef_THEIL_BU1`，核對主/明細雙 Grid、ADD/EDIT/DEL、產品流程 OP 查找、配件類別與配件編號查找、All `*` / Specified、Apply/Confirm 和多選逐筆 Delete。
- [x] 追出 WinForms client 呼叫 `Load/Upd/DelPRDAccessory`、`LoadAccessoryType/Basis`、`LoadProductProcess(PSPrivilege=True)`、`LoadNodeBasis(NodeType=0)`、`LoadOPBasis` 及 `PD_ExpandProcess`。wsPRD/clsProduct server/Core 實作未包含於目前 client source，規格明列待家用端核對的替換/空清單/交易行為。
- [x] Windows PowerShell 5.1 + 受保護 Oracle profile 唯讀直連 MESTEST，取得 `TBLPRDACCESSORY` DDL、欄位/constraint/index/trigger 字典；未讀業務資料、未執行 Oracle DDL/DML、未輸出連線秘密。
- [x] 新增 `ProductAccessorySetup.vue` 接至 PD102；DEV 假資料含兩個作業站、兩種配件類別、指定配件與 `*` 全部模式；只寫產品關聯 localStorage，Production API 未接線時唯讀。
- [x] 新增 `docs/modules/PRD/產品配件設定.md`、Oracle source DDL、PostgreSQL CREATE-only，更新主檔規格、DB metadata provenance、兩個索引與 homepc API/schema handoff。
- [ ] 未執行 build/test/browser，未連 YMES PostgreSQL，未部署 SQL。下一個 PD102 側邊功能為 `Resource`。

## PRD PD102 Resource 公司端檢查點（2026-11-18）

- [x] 直接對照 PD102 btnOPArea_Click (Handles btnResource.Click)、frmProductOPArea/Def Form 與 Designer；記錄兩視窗尺寸、PSPrivilege 查找、OP/Area 雙 Grid、Add/Edit/多選 Delete、Confirm 僅能一個 Default Area、全量更新呼叫及錯誤停止行為。
- [x] 重用既有 TBLPRDOPAREA、TBLOPAREA、TBLSMDAREABASIS Oracle DDL / PostgreSQL CREATE 參照；未重查 Oracle、未新增重複 CREATE SQL。
- [x] 完成 ProductResourceSetup.vue，接至 PD102 Resource；DEV 有產品流程/OP/Area 假查找、Area 左右多選移動、雙擊移動、Enter 精確搜尋、Default Area 驗證及 OP 多選刪除；假資料存 ymes.dev.prd-product-basis-relations.v1 的 opAreas。
- [x] 新增 docs/modules/PRD/產品作業區域設定.md，更新 PRD 主規格、規格索引、DB metadata provenance 及家用端 handoff。
- [ ] wsPRD/wsOP Core/Service 的 transaction、空 multivalue、Delete 與 Copy/Version 邊界待家用端查核；Production API 尚未接線。
- [ ] 未執行 build/test/browser，未連 YMES PostgreSQL或部署 SQL。接續 PD102 SubOP，再依側邊功能順序遷移。

## PRD PD102 SubOP 公司端檢查點（2026-11-18）

- [x] 讀取 PD102 `btnSubOP_Click`、`frmPRDSubOP` Form/Designer、`wsPRD`、`clsProduct` 與 `clsBasis_UPD`；核對視窗尺寸、IssueState 行為、OP PS lookup、ADD/INSERT/EDIT/多選 DEL、DataStamp、局部成功及排序。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess，從本機受保護 MESTEST profile 唯讀取得 `TBLPRDOPSUBOP` DDL 與欄位/constraint/index metadata；未讀業務資料列、未執行 Oracle DDL/DML、未輸出連線秘密。
- [x] 新增 `ProductSubOpSetup.vue` 並接至 PD102；DEV 假資料支援 OP lookup、新增/插入/修改/多選刪除與序號重排，寫入產品關聯 localStorage；正式模式唯讀。
- [x] 建立 `docs/modules/PRD/產品子作業設定.md`、Oracle source DDL、PostgreSQL CREATE-only 參照，並更新產品主規格、模組索引及 DB metadata provenance。
- [ ] 家用端仍須核對 live schema/migration 並實作 Production API/schema；詳見 `todolist_homepc.md` 的 SubOP handoff。
- [ ] 未執行 build、test 或 browser 驗收，未連 YMES PostgreSQL，未部署 CREATE SQL。下一個 PD102 側邊功能依 WinForms 順序為 Program。

## PRD PD102 Program 公司端檢查點（2026-11-18）

- [x] 閱讀 PD102 `btnProgram_Click`、`frmProductProgram` Form/Designer、`wsPRD.LoadProductProgramsDefine/UpdProductProgram` 及 `tcPRD_IC.clsProgram`；確認 checkbox Grid、產品 IssueState=0 才能 Confirm、全量替換、空選取清除指派。
- [x] 使用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 從受保護 MESTEST profile 唯讀取得 `TBLPRDPROGRAMBASIS`、`TBLPRDPRODUCTPROGRAMS` DDL/字典；無業務列、未執行 Oracle DDL/DML、連線秘密未輸出。
- [x] 新增 `ProductProgramSetup.vue` 並接至 PD102；DEV 可勾選程式並保存至關聯 localStorage，非未核准狀態保留可勾選但 Confirm disabled 的舊行為；Production 模式唯讀。
- [x] 建立 Program Oracle source DDL、PostgreSQL CREATE-only 參照、功能規格及 Home handoff，更新主檔規格、模組索引、資料庫 metadata provenance。
- [ ] 家用端須核對 `tblprdprogrambasis` first-phase bootstrap/live schema，僅在關聯表缺漏時新增 migration/API；詳見 `todolist_homepc.md`。
- [ ] 未執行 build、test 或 browser 驗收，未連 YMES PostgreSQL，未部署 SQL。Default 檢查點接續見下節；完成交接後依 PD102 側功能順序做 RunTime。

## PRD PD102 Default 公司端交接檢查點（2026-11-18）

- [x] 依 PD102 `btnDefault_Click`、`frmProductLoadDefault`/Designer、`wsPRD.UpdPRDOP_BatchDefault`、`clsProduct.UpdPRDOP_BatchDefault` 整理入口、兩種 OP 範圍、七類資料複製、IssueState、確認與錯誤關閉行為。
- [x] 新增 `ProductDefaultSetup.vue` 接至 PD102 Default，DEV 假樣板只寫 localStorage；正式 API 未接線時唯讀。
- [x] 以 Windows PowerShell 5.1 + ODP.NET 直連 MESTEST 查 APS 產品表資料字典：DBMS_METADATA.GET_DDL 回 ORA-03135，改查 ALL_TAB_COLUMNS/CONSTRAINTS/CONS_COLUMNS/INDEXES 重建邏輯 DDL；沒有讀業務資料列或執行 DDL/DML。
- [x] 新增 `docs/modules/PRD/產品預設設定.md`、APS Oracle source DDL、PostgreSQL CREATE-only 參照，更新產品主規格、規格索引、DB metadata provenance 及家用端 API handoff。
- [ ] 未執行 build/test/browser，未連 YMES PostgreSQL，未部署 SQL。桌電 pull 此檢查點後先看 `git status` 和最新 commit，靜態檢閱 Default 變更，再做 PD102 `RunTime`。Vue UI 在 `web/`、API 在 `src/YMes.Api/`、共用 DTO 在 `src/YMes.Contracts/`。
- [ ] 遇到 DBMS_METADATA ORA-03135 時，使用 Windows PowerShell 5.1 + ODP.NET 查 ALL_* dictionary；不要用 DBeaver GUI 抄 DDL。連線秘密不進 Git；桌電若沒有受保護 profile，要向使用者安全索取，不要猜連線資訊。

## 公司桌機與筆電共同分工

- 公司桌機和公司筆電都是公司端：用 DEV 假資料完成全部 Vue UI/互動邏輯，核對 WinForms 原始碼，唯讀查 Oracle MESTEST metadata，並提交模組規格及家用端 API/SQL handoff。
- 公司端不連 YMES PostgreSQL、不設定 `ConnectionStrings__YMes`、不建立 PostgreSQL schema/migration、不實作或驗收家用端 API，也不 SSH/部署。這些工作只由家用電腦依 `todolist_homepc.md` 接手。
- 桌機只需為 Vue DEV 配置 Node.js 22.x（22.12+）與 npm 並安裝 `web/` dependencies；.NET 9 SDK/API/PostgreSQL 連線不屬於公司端前置設定。
- Oracle MESTEST 只可使用本機受保護設定唯讀查詢 DDL/metadata；如果桌機沒有該設定，安全重新設定後再查，不在 Git 或聊天輸出帳密。

## PRD PD102 RunTime 公司端檢查點（2026-11-18）

- [x] 核對 PD102 `btnRunTime_Click`、`frmProductRunTime` 和 `frmProductRunTimeDef`（含 Designer）、`wsPRD` 及 `clsProduct`。確認預設／已保存合併、六個欄位、無設備時的 `N/A` 列及全量儲存。
- [x] 以桌機受保護 Oracle profile 經 Windows PowerShell 5.1 + ODP.NET 驗證 MESTEST 登入，唯讀核對 `TBLPRDRUNTIMESETUP` 及六張 lookup 表的資料字典。`GET_DDL` 回 `ORA-03135`，已依字典重建 RunTime DDL。查詢限 metadata。
- [x] 完成產品主檔 RunTime 的 DEV 表格與單列編輯、Apply、Confirm、未儲存關閉提示，使用產品版次 localStorage。補齊模組規格、Oracle DDL／PostgreSQL CREATE-only 參照及家用端 API／schema handoff。
- [ ] 家用端接續正式 API、schema 及瀏覽器驗收。

## PRD PD102 QC Item 公司端檢查點（2026-11-18）

- [x] 依 `btnQCItem_Click`、`frmProductQCItem`／Designer、`wsOP`、`wsPRD`、`clsOpBasis`、`clsProduct` 與 `clsQCBasis`，完成四類 DEV 品管項目、InLine／OffLine、多選移除、檢驗旗標、Apply／Confirm 及 localStorage。
- [x] 以 Windows PowerShell 5.1 + ODP.NET 唯讀核對 MESTEST 相關資料字典。以 13 欄版本重建 `TBLPRDQCITEM` 邏輯 DDL，包含舊參照缺少的 `XX_FREQ`。
- [ ] QC Import／QC Chart 目前提供選檔視窗，完整 Excel 解析、檢查、選取及儲存待接續。正式 API、schema 和瀏覽器驗收由家用端執行。

## PRD PD102 Packing Set 公司端檢查點（2026-11-18）

- [x] 核對 `btnPackingSet_Click`、`PackOperationMode`、傳統及多階 Form／Designer、`wsPRD`／`wsWIP`、`clsProduct`／`clsBasis_UPD`。完成 DEV 三階數量與配件、Copy、多階規則對應和使用中阻擋示例。
- [x] 以 Windows PowerShell 5.1 + ODP.NET 唯讀核對七張 Oracle 表，收錄邏輯 DDL／CREATE-only 及家用端交接。序號主檔來源為獨立唯一索引。
- [x] 完成傳統 Packing Set 的 Serial Rule、Label Rule、Multi View 與 DEV 欄位預覽。序號／標籤主明細寫入 DEV localStorage；正式標籤引擎及瀏覽器驗收待接續。

## PRD PD102 EQPCapItem 公司端檢查點（2026-11-18）

- [x] 核對 `btnEQPCapItem_Click`、`frmPRDOPCapItem`、Def／Designer、`wsPRD`／`wsEMS`／`wsOP` 及 Core。完成 DEV 清單、選擇 OP／CapItem、Add／Edit／Copy／Delete、Apply／Confirm 與 IssueState 限制。
- [x] 使用 PowerShell 5.1 + ODP.NET 唯讀查 `TBLPRDOPCAPITEM` 與 `TBLEMSEQPCAPBASIS`。依字典建立 Oracle／PostgreSQL CREATE-only 參照，已補家用端交接。
- [ ] 瀏覽器與正式 API 待家用端驗收。

## PRD PD102 eSOP 公司端檢查點（2026-11-18）

- [x] 核對主／Def Form、Designer、`wsPRD`、Core 與 eSOP EAI 呼叫。完成 DEV Position／Sub OP、文件選擇、Add／Edit／Copy、Delete 及 Apply／Confirm。
- [x] 以 PowerShell 5.1 + ODP.NET 唯讀核對 `TBLPRDESOPBASIS`，依資料字典重建 DDL 參照並交接家用端。
- [ ] 正式 eSOP、文件存取、API 與瀏覽器驗收待接續。

## PRD PD102 EquipmentSpec 公司端檢查點（2026-11-18）

- [x] 核對 EquipmentSpec 入口、Form／Designer、Service、Core，完成 DEV 流程／設備查找、規格明細、四欄順序／精度檢查和 Confirm。
- [x] 以 PowerShell 5.1 + ODP.NET 唯讀核對 `TBLPRDEQUIPMENTSPEC`，補 Oracle DDL、CREATE-only 和家用端 API/schema handoff。
- [ ] 正式流程展開、設備權限、API 與瀏覽器驗收待接續。

## PRD PD102 APS Integration 公司端檢查點（2026-11-18）

- [x] 核對 APS 主窗／EQPTIME 的 Form／Designer、Service、Core。完成 DEV Node、主／設備明細、Update／Delete、明細重建與數值驗證。
- [x] 以 PowerShell 5.1 + ODP.NET 唯讀核對四張 APS 表欄數與鍵，沿用 Default／PS104 的 DDL 參照並補 API 交接。
- [ ] 正式流程、群組展開、API 與瀏覽器驗收待接續。

## PRD PD102 Bin 公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、Service 和 Core。完成 DEV Bin 勾選、Good/Fail、說明、OS Bin、版本狀態和本機儲存。
- [x] 以 PowerShell 5.1 + ODP.NET 唯讀查兩張表，補 Oracle 邏輯 DDL 及 PostgreSQL CREATE-only 交接。`GET_DDL` 失敗碼已記錄。

## PRD PD102 GBOM 公司端檢查點（2026-11-19）

- [x] 核對 GBOM WinForms／Designer、Service、Core，完成 DEV 依版次匯入檔案備份、檔名與標頭檢查、原檔下載。
- [x] 用 PowerShell 5.1 + ODP.NET 確認兩張客製表及一個 INVALID view，補 Oracle 邏輯 DDL、CREATE-only 及 API 交接。
- [ ] 完整工作簿解析、複合資料異動與正式備份下載待接續。DEV XLSX 已檢查識別列與 `版次REV`。

## PRD PD102 產品 Import 公司端檢查點（2026-11-19）

- [x] 核對 `PD_ProductDataImport_PRS`、Designer、Service／Core，完成 DEV XLSX 兩組預覽、主檔逐列驗證與新增。
- [x] Oracle 唯讀核對產品主檔、類別、流程與節點鍵，補類別 DDL／CREATE-only 及匯入 API 交接。
- [ ] 舊式 XLS、流程／子表寫入與範本服務待接續。

## PRD PD102 Expand All 公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、一般與網狀 Service／Core。以 DEV 流程、區段和作業假資料完成唯讀結果表格。
- [x] Oracle 唯讀核對共用表，沿用產品、區段、流程與作業主檔的 CREATE-only 參考。
- [ ] 正式流程解析與背景作業 lookup 待接續。

## PRD PD101 產品類別資料公司端檢查點（2026-11-19）

- [x] 核對主畫面、定義 Form／Designer、Service／Core；完成 DEV 查詢、ADD／EDIT／Copy、刪除／停用／核准及三個子視窗。
- [x] 唯讀核對 Oracle 主表和共用子表，整理 API/DDL 交接並將 PD102 DEV 類別查找接到已核准類別。
- [ ] 正式完整副本與資料權限待接續。

## PRD PD103 製程模組資料公司端檢查點（2026-11-19）

- [x] 完成 DEV 主檔、版次、查詢、流程、共用子頁及 XLSX 主檔匯入；核對主 Form／Designer／Service／Core。
- [x] Oracle 唯讀確認 `TBLPRDMODULEBASIS`，補來源邏輯 DDL、CREATE-only 比對與家用端 API 交接。
- [ ] 正式權限、簽核、完整匯入與共用資料解析待接續。

## PRD PD104 產品內容查詢公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、Service／Core，完成 DEV 三類查找、條件交集及唯讀結果。重用 PD102 假資料。
- [x] Oracle 唯讀確認四張既有表，沿用 PD102 DDL，記錄家用端即時 API 與分頁交接。
- [ ] 正式查詢、資料權限和完整主檔報表欄位待接入。

## PRD PD105 產品參數群組公司端檢查點（2026-11-19）

- [x] 完成群組版次、明細、複製、狀態與核准目錄，供 PD102／PD103 DEV 指派使用。
- [x] Oracle 唯讀核對群組與明細，補明細 Oracle DDL 和 CREATE-only。
- [ ] 正式簽核、完整權限與候選查詢待接續。

## PRD PD106 生產時間限制公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、Service／Core；完成 DEV Max/Min、參照、起迄站與 BR 檢查、Hold 原因、CRUD 與狀態操作。
- [x] Oracle 唯讀確認主檔、歷程與 Hold 原因結構；補來源邏輯 DDL、CREATE-only 與 API 交接。
- [ ] 正式流程展開、簽核、歷程、設備檢核待接續。

## PRD PD107 標籤設定公司端檢查點（2026-11-19）

- [x] 完成 DEV 主檔與明細 CRUD、Copy、順序和欄位值 Test／Preview。核對 Form、Designer、Service 與 Core。
- [x] Oracle 唯讀核對主／明細，補明細邏輯 DDL、CREATE-only 及 API 交接。
- [ ] 正式標籤引擎、腳本產值、印表機和格式檔待接續。

## PRD PD108 產品標籤對應設定公司端檢查點（2026-11-19）

- [x] 核對主窗、編輯與批次窗、Service／Core，完成 DEV 對應 CRUD、Copy、來源查找及過帳批次預設。
- [x] Oracle 唯讀確認對應表；補來源 DDL、CREATE-only 及家用端 API 交接。
- [ ] 正式跨頁 PrintLabel 參數與權限待接續。

## PRD PD109 產品作業站預設公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、Service／Core。完成 DEV 前綴查詢、作業範圍、批次 Default／Amend、逐筆進度與取消。
- [x] Oracle 唯讀核對共用表，沿用既有 DDL 參考。
- [ ] 正式候選、權限、批次 API、動態作業預設及 APS 待接續。

## PRD PD110 產品作業站修正公司端檢查點（2026-11-19）

- [x] 核對獨立 Form／Designer 與 PD109 共用 Service／Core。完成 DEV 路徑、固定六項 Amend、進度／取消與 handoff。
- [ ] 正式動態預設、權限與 API 待接續。

## PRD PD111 產品作業站批次複製公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、Service／Core，完成 DEV 來源／目標版次、可選複製項目、目標參數序號、進度與取消。
- [x] 沿用 PD109 Oracle 字典及共用表 CREATE-only，整理家用端複製 API 交接。
- [ ] 正式權限、ECN 開關、APS 與 API 待接入。

## PRD PD112 包裝規則設定公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、Service／Core，完成 DEV 包裝版次、1–6 層定義、序號／標籤／配件及 PD102 候選串接。
- [x] Oracle 唯讀核對七張規則表，補來源邏輯 DDL、CREATE-only 與 API 交接。
- [ ] 正式用量檢查、站點規則及標籤引擎待接續。

## PRD PD113 產品包裝規則對應公司端檢查點（2026-11-19）

- [x] 核對 Form／Designer、Service／Core，完成獨立 DEV 路徑與 PD102 對應資料、PD112 候選共用。
- [x] Oracle 唯讀核對對應主鍵與 WIP／包裝狀態依賴，沿用既有對應 DDL。
- [ ] 正式使用中卡控與 API 待家用端接續。

## PRD PD114 自定義流程卡公司端檢查點（2026-11-19）

- [x] 核對 WinForms／Designer、PRD Service／Core 和 MESTEST 字典。
- [x] 完成主檔、欄位明細、複製、刪除和 DEV 批號欄位預覽，整理 [規格與交接](docs/modules/PRD/自定義流程卡.md)。
- [ ] 正式 WIP 產值及報表引擎待家用端接續。

## PRD PD115 產品流程卡對應公司端檢查點（2026-11-19）

- [x] 核對 WinForms／Designer、PRD Service／Core、MESTEST 欄位和主鍵。
- [x] 完成 CRUD、複製、核准產品與主流程卡候選，整理 [規格與交接](docs/modules/PRD/產品流程卡對應設定.md)。
- [ ] 正式候選及 API 待家用端接續。

## PRD PD116 產品品管項目規格匯入公司端檢查點（2026-11-19）

- [x] 核對 WinForms／Designer、客製 Service／Core、MESTEST 指派與 SPC 表。
- [x] 完成 DEV 51 欄 XLSX 範本、預覽驗證、New Plan／Override 本機套用，整理 [規格與交接](docs/modules/PRD/產品品管項目規格匯入.md)。
- [ ] 正式業務檢查與匯入待家用端接續。

## PRD PD117 GBOM 批次匯入公司端檢查點（2026-11-19）

- [x] 核對 WinForms／Designer、客製 Service／Core、MESTEST 流程、BOM 與客製表。
- [x] 完成 DEV 多檔選取、逐檔預檢、流程連線預覽及本機套用，整理 [規格與交接](docs/modules/PRD/GBOM批次匯入.md)。
- [ ] 正式節點與 BOM 轉換、原檔管理待家用端接續。

## PRD PD202 FT 測試程式公司端檢查點（2026-11-19）

- [x] 核對 WinForms／Designer、PRD Service／Core 和 MESTEST 程式／Bin 字典。
- [x] 完成 DEV 主檔、版次、核准、Bin 文字檔預覽／匯入及程式檔名選擇，整理 [規格與交接](docs/modules/PRD/FT測試程式.md)。
- [ ] 正式簽核、Bin 目錄、檔案及 API 待家用端接續。

## PRD PD204 電性抽樣規則公司端檢查點（2026-11-19）

- [x] 核對 WinForms／Designer、PRD Service／Core 以及 MESTEST 主檔和 Bin 表。
- [x] 完成兩種抽樣方式、Bin 選取和調序、狀態及 CRUD，整理 [規格與交接](docs/modules/PRD/電性抽樣規則.md)。
- [ ] 正式抽樣執行、核准流程及選單待家用端接續。

## PRD PD206 產品抽樣頻率規則公司端檢查點（2026-11-19）

- [x] 核對 WinForms／Designer、PRD Service／Core、WIP 呼叫端與 MESTEST。
- [x] 完成範圍鍵、三種頻率、班別、CRUD／複製及 [規格與交接](docs/modules/PRD/產品抽樣頻率規則.md)。
- [ ] 正式候選、抽樣執行與 API 待家用端接續。

## PRD PD901 產品作業站標工維護公司端檢查點（2026-11-19）

- [x] 核對客製 WinForms／Designer、PRD Service／Core、MESTEST 標工主表、歷史與科技類別 view 字典。
- [x] 完成 DEV 查詢、XLSX 預覽／本機套用、轉 SAP 預覽和 [規格與交接](docs/modules/PRD/產品作業站標工維護.md)。
- [ ] 正式工時、版次對應、SAP 與 API 待家用端接續。

## PRD OVERSTAY 產品作業站 Overstay 公司端檢查點（2026-11-19）

- [x] 核對客製 WinForms／Designer、Service／Core、MESTEST 主表與歷史表。
- [x] 完成 DEV 查詢、逐列 XLSX 預檢、本機套用與批次刪除，整理 [規格與交接](docs/modules/PRD/產品作業站Overstay維護.md)。
- [ ] 正式範圍鍵、歷史交易及 Overstay 執行待家用端接續。

## PRD 產品設定後續項目

- [x] `PD_BATCHMODIFYAREA` 已完成 Form／Designer／API client 來源核對、Vue DEV 與 [規格 handoff](docs/modules/PRD/產品作業區域批次修改_PD_BATCHMODIFYAREA.md)；來源樹沒有 API handler／SQL／Service-Core 業務實作，已列家用端待核。
- [x] `PRD OP RULE` 已完成原始碼與字典核對、DEV 法則新增、一般法則批量替換、刪除、XLSX 預檢及 [規格與交接](docs/modules/PRD/產品作業站法則維護.md)。
- [ ] `PRD OP RULE` 的正式 CP／FT 條件、腳本編輯器與匯入轉換待接續。
- [x] GBOM 匯出來源結果記錄於 [GBOM 規格](docs/modules/PRD/產品GBOM資料匯出_PRDGBOMEXPORT_OLD.md)；`PDCUSTOMERDEVICE` WinForms／Service／Core 與 DEV 完成情形記於 [專項規格](docs/modules/PRD/客戶DEVICE_PDCUSTOMERDEVICE.md)。PD102 產品主檔 GBOM 原始 Excel 備份下載是另一項既有功能。
- [x] PDP01 晶圓良率與出貨報告維護已完成原始碼、四表 metadata、DEV 出貨規則及 [規格與交接](docs/modules/PRD/晶圓良率與出貨報告維護.md)。
- [ ] 正式報告產出、候選及檢查待接續。
- [x] PDP02 已完成 DEV 程式版次、核准、CP Bin 設定／XLSX 匯入及 [規格與交接](docs/modules/PRD/晶圓測試程式定義.md)。
- [ ] 正式 CP Bin、簽核及檔案管理待家用端接續。
- [x] PDP03 已完成 DEV 查詢、摘要與明細、XLSX 預檢及 [規格與交接](docs/modules/PRD/產品晶圓法則管制管理.md)。
- [ ] 正式晶圓腳本與合併資料匯入待家用端接續。
- [x] PDP04 完成原始碼／MESTEST 核對、DEV 疊圖主檔、條件、核准、批次複製及 [規格與交接](docs/modules/PRD/產品晶圓圖疊圖規則設置.md)。
- [ ] 正式疊圖與圖譜候選待家用端接續。
- [x] PDB01 已完成 DEV 主檔、倉庫／供應商、條件與核准，以及 [規格與交接](docs/modules/PRD/挑片規則設定.md)。
- [ ] 正式條件執行與候選待家用端接續。
- [x] PDB02 完成共用封測主檔入口、DEV 工程變更與清線查詢，以及 [規格與六表交接](docs/modules/PRD/產品設定封測.md)。
- [ ] PDB02 封測專用 BOM、EquipmentRelease、產線清線執行與正式 ECN 明細待接續。
- [x] PDB04 已完成 DEV 設定、欄位檢查、核准與 [規格及 Oracle 交接](docs/modules/PRD/檔案上傳基本資料.md)。
- [ ] 正式檔案服務及憑證管理待家用端接續。
- [x] PDB05 完成 DEV 程式查詢、檔案登錄、更新歷程與本頁下載，以及 [規格與雙表交接](docs/modules/PRD/測試程式檔案管理.md)。
- [x] PDI01 產品設備限制維護已反射部署 UI／Service／Core DLL，完成 DEV 與 [規格 handoff](docs/modules/PRD/產品設備限制維護_PDI01.md)。專用 Form 原始碼及四張表可信 DDL／metadata 缺項；設備刪除會寫兩種 log 並刪子配件，IssueState／ACCLevel／Copy 語意需家用端核實。
- [x] PDI03 配件群組維護已依部署 UI／Service／Core DLL metadata 與 IL 完成 DEV；Form／Designer 原始碼和可信 DDL 缺項見 [PDI03 規格](docs/modules/PRD/配件群組維護作業_PDI03.md)。`Customer\Production\MES_C_DLL` 現可讀，已核對相關 DLL，不再沿用先前 1392 無法清點的記錄。
- [x] PDI01 Service／Core 簽章包含設備限制 Add／Edit／Delete 與配件查詢／增刪／核准／Copy；Core 的 `ACCLEVEL` column check 同時包含 Oracle `USER_TAB_COLUMNS` 與 PostgreSQL `INFORMATION_SCHEMA.Columns` 分支。詳 PDI01 規格；其後 PRD GBOM Export 已完成 handoff。

## PD206 父主檔生命週期來源查證（家用端 2026-11-19 追加）

- [x] 完成產品、設備及站點的 Form → Service → Core 查證，記錄硬刪／停用／取消核准條件、Oracle 約束與觸發器資料字典、WIP 八種範圍比對順序。可讀來源未見 PD206 guard、cascade 或最後版特例。並發與暫無合格父項時的政策仍由 YMES 決定。見 [PD206 維護文件](docs/modules/PRD/產品抽樣頻率規則.md#父主檔生命週期來源查證)。

## OE101 訂單基本資料

- [x] 以 Form／Designer、wsOE、Core 完成 DEV 訂單、屬性與明細操作，並核對 MESTEST 主檔、明細及兩張屬性表的 DDL。
- [x] [OE101 規格](docs/modules/OE/訂單基本資料.md) 含 API／schema handoff 及 CREATE-only 參考。正式字典、屬性映射、Issue Control／Job 及廠別差異列為後續。

## OE102 訂單結案

- [x] 核對 `frmROClose` Form／Designer、`wsOE.SetROBasisState` 與 `clsOEBasis`。DEV 支援多選、確認及原訂單轉結案，已結案列保留於清單。
- [x] [OE102 規格](docs/modules/OE/訂單結案.md) 記錄結案條件、逐筆失敗規則、家用端 API 交接及共用 OE101 DDL。

## OE201 工單基本資料

- [x] 追查 THEIL Form／Designer、標準與客製 Service、Core；DEV 支援主檔與流程、元件、屬性、用料預覽、核准及發放。
- [x] [OE201 規格](docs/modules/OE/工單基本資料.md) 含五張 MESTEST 表的 DDL、索引及家用端 API／schema 交接。跨模組寫入、正式簽核、挑片與 ERP 相依列為後續。

## OE202 工單刪除

- [x] 核對 `frmMODelete` Form／Designer、`wsOE.DelMOBasis` 與 Core。DEV 支援多條件查詢、多選、停用／硬刪與出錯停止。
- [x] [OE202 規格](docs/modules/OE/工單刪除.md) 記錄 ERP、廠別、批號與發料限制。DDL 共用已查證的 OE201 主檔，跨模組回復由家用端接續。

## OE203 工單查詢

- [x] 依 `frmMOQuery` Form／Designer、`wsOE.LoadMOBasis` 及 Core 完成 DEV 多條件查詢、屬性唯讀及六種工單狀態篩選。
- [x] [OE203 規格](docs/modules/OE/工單查詢.md) 記錄來源參數、欄位、手動查找差異與正式 API 交接。DDL 共用 OE201。

## OE204 工單達交率（準時開工）

- [x] 依 `frmMOQuery2` 及原 Core 完成 DEV 起迄日、產品類別、開工差異與實際比率規則。
- [x] [OE204 規格](docs/modules/OE/工單達交率_準時開工.md) 核實缺日期分母、產品版本關聯及家用端查詢交接。DDL 共用 OE201。

## OE205 工單達交率（準時完工）

- [x] 依 `frmMOQuery3` 及原 Core 完成 DEV 計畫完工日期、產品類別、完工達交率與平均生產天數。
- [x] [OE205 規格](docs/modules/OE/工單達交率_準時完工.md) 記錄 NULL、比率及生產天數分母，DDL 共用 OE201。

## OE206 工單用料清單

- [x] 核對 Form／Designer、替代料、發料入口及 Service／Core。DEV 支援兩種用料層級、增修、批次刪除、替代料與模擬發料。
- [x] [OE206 規格](docs/modules/OE/工單用料清單.md) 交付兩張表的 Oracle DDL、CREATE-only 與庫房 API handoff。

## OE207 工單存料現況

- [x] 依 Form／Designer、Service 與 Core 交付 DEV 存料與元件雙表。上層與 OE206 模擬發料共用資料。
- [x] [OE207 規格](docs/modules/OE/工單存料現況.md) 補元件表 Oracle DDL、CREATE-only 與唯讀 API 交接。

## OE208 工單結案

- [x] 依 Form／Designer、Service 與 Core 交付 DEV 選取、確認、WIP／ERP 阻擋及結案。
- [x] [OE208 規格](docs/modules/OE/工單結案.md) 記錄結案 CAS 和在製品、半成品、報廢等守門。DDL 共用 OE201。

## OE209 工單元件資料維護

- [x] 依 Form／Designer、Service、Core 交付 DEV 工單資格查詢、元件編號、草稿增刪與確認。
- [x] [OE209 規格](docs/modules/OE/工單元件資料維護作業.md) 記錄發放狀態及序號規則，補 Oracle 異動紀錄 DDL、CREATE-only 與 API handoff。

## OEB01 工單挑片資料查詢

- [x] 依 Industry Base Form／Service／Core 交付 DEV 工單主查詢、挑片明細及動態測項示例。
- [x] [OEB01 規格](docs/modules/OE/工單挑片資料查詢.md) 補政策來源、測試 Recipe Oracle DDL 與正式唯讀 API handoff。

## OEP01 工單開立_晶片測試

- [x] 依 IC_CP_PKG Form／Designer、Industry Base Service、Core 交付 DEV 晶片測試工單及流程、模擬挑片、元件驗證與發放。
- [x] [OEP01 規格](docs/modules/OE/工單開立_晶片測試.md) 交付半成品批次關聯表 Oracle DDL、CREATE-only 及 PSS API handoff。
- [x] WP101、WP102、WP201、WP202 已完成；接續功能為 WP204，進度記錄於上方。

## WP308 載具管理_元件已完成公司端 DEV（FunctionKey WP308，2026-11-20）

- [x] 依 frmCarrierManagement、frmCarrierIn、frmCarrierChange 及 Service/Core 完成 CarrierState / Detail 雙 Grid、查詢、Carrier In / Out / Change Carrier 子視窗、Carrier lookup、掃 Lot、容量／狀態驗證、位置 Up/Down 與確認互動。
- [x] Vue DEV 路徑 /YMES/WIP/CarrierManagement，掛入 WIP → 設備與載具 → 載具管理_元件；和 WP302 共用 localStorage 假資料。
- [x] 完成 docs/modules/WIP/載具管理_元件.md、模組索引、資料庫連線紀錄與兩端 TODO。WP308 沒有新資料表，沿用 WP302、WP101、Carrier Basis/Type 已查證 DDL；不重複產生 CREATE SQL。
- [x] 本輪未連 PostgreSQL，未執行 Oracle DDL/DML、build、test 或 browser。未改動 YMES API。
- [x] WP303 設備耗品現況已接續完成，詳見下一節；WP304 設備耗品歷程亦已接續完成，詳見下方。

## WP303 設備耗品現況已完成公司端 DEV（FunctionKey WP303，2026-11-20）

- [x] 依 frmEQPConsumeStatus／Define、WP_EQPConsumeReset 外掛、wsWIP/wsEQP、clsWIP/clsEQPBasis 完成主 Grid、Add/Edit/Copy/Delete、Equipment/ConsumeBasis lookup 與 ConsumReset 模擬。
- [x] Vue DEV `/YMES/WIP/EquipmentConsumeStatus`，掛入 WIP → 設備與載具 → 設備耗品現況；假資料只寫 localStorage `ymes.dev.wp303-consume-status.v1`。
- [x] PowerShell 5.1 + 受保護 Oracle profile 直連取得 Status/Log 兩張表 DDL 與 metadata；新增 source DDL、metadata、PostgreSQL CREATE-only、模組規格、索引、DB 記錄與家用端 API handoff。
- [x] ConsumeBasis 與 EquipmentBasis 沿用已存在 reference；未重複輸出 Create SQL。標明 Reset 的 ToleranceQty fallback／達上限清零行為，以及 WinForms 多筆逐列刪除的部分成功可能。
- [x] 本輪未查業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL，未部署／修改 API，未執行 build/test/browser。
- [x] WP304 設備耗品歷程已接續完成，詳見下一節；接續 WP305 設備線上點檢。

## WP304 設備耗品歷程已完成公司端 DEV（FunctionKey WP304，2026-11-20）

- [x] 依 frmEQPConsumeStatusLog／Designer、wsWIP.LoadEQPConsumeLog、wsEQP 設備與耗品 lookup、clsWIP 查詢邏輯完成 Vue DEV 唯讀頁。
- [x] Vue 路徑 `/YMES/WIP/EquipmentConsumeStatusLog`，掛入 WIP → 設備與載具 → 設備耗品歷程；設備／耗品核取篩選、From/End Date、lookup、Query、Grid 七欄與 Close 已復刻，初始不自動查詢。
- [x] 與 WP303 共用假 log localStorage。沿用 `TBLWIPEQPCONSUMELOG` 已完成 Oracle DDL、metadata 與 CREATE-only；本功能沒有新表，不重複查 DDL／產 SQL。
- [x] 規格、索引、DB 記錄、handoff/TODO 已更新；指出來源可無篩選全表查詢，正式 API 需登入保護、參數化、分頁及權限範圍。
- [x] 未查 Oracle 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL、未修改 API、未執行 build/test/browser。
- [x] WP305「設備線上點檢」已核對 WinForms／Service/Core、六張 Oracle source DDL、索引/欄位 metadata，完成 Vue DEV、Create-only 與家用 API handoff；詳下節。

## WP305 設備線上點檢已完成公司端 DEV（FunctionKey WP305，2026-11-20）

### 家用端 WP305 API 接手項目（2026-11-27）

- [ ] 提供原生 MES 的 `clsLot.SHR_COEquipment` 完整方法、所有直接呼叫的設備狀態更新 method/source，以及交易呼叫邊界；說明點檢 NG + `UnValidAction` 且設備是 CheckInConfirm 時，Lot 結算、Temp/Cont Equipment、多人 `TBLWIPLOTLOGINSTATE` 簽退的確切順序與 rollback 行為。家用端在來源到齊前會拒絕 Check-in POST 與該類 NG 寫入。
- [ ] 家用端 WP305 API 已部署至 `/YMES/API/`：Vue Production 頁接登入保護 API：EquipmentType/Equipment lookup、Wait/Re QC 候選、QC List、獨立點檢 POST；保留部分存檔確認、錯誤狀態和重新載入任務。不得以 DEV localStorage 假紀錄當正式結果。
- [ ] 接線後用 app-browser 驗收一般獨立點檢全流程；Check-in POST 應顯示 API 明確拒絕，直到家用端完成原生一致交易。不得以正式資料庫假列驗證寫入。

- [x] 依 `frmEQPCheckQCList`、`wsEQP/wsWIP`、`clsWIP`、`clsLot` 核對設備/點檢表載入、QCType 判定、部分存檔、候檢/補驗、Task status 及 NG 設備狀態/下機副作用。
- [x] Vue DEV 路徑 `/YMES/WIP/EquipmentOnlineQC`，掛入 WIP → 設備與載具 → 設備線上點檢；涵蓋設備 lookup、Wait QC、Re QC、四種 QCType、D01-D10、Confirm/Close 與稽核欄位。假資料存 `ymes.dev.wp305-equipment-online-qc.v1`。
- [x] PowerShell 5.1 + 受保護 Oracle profile 直連 MESTEST，查出 Log、Detail、Task 及三張狀態/下機副作用表的 DBMS_METADATA DDL、欄位/約束/索引/trigger metadata；新增 source/index DDL、metadata 與 PostgreSQL CREATE-only。
- [x] 完成 `docs/modules/WIP/設備線上點檢.md`、模組索引、連線查詢紀錄、handoff 及 home/office TODO。WP305 fake NG 不直接改設備/WIP 狀態；正式端須接 WP201/WP204 下機交易。
- [x] 未讀 Oracle 業務資料列、未執行 Oracle DDL/DML、未連 YMES PostgreSQL、未實作 API/migration/deploy，未執行 build/test/browser。
- [x] WP306「設備點檢歷程」已依 WinForms／Service／Core 完成 DEV 查詢與規格，沿用 WP305 Log/Detail；不新增 Oracle 表。
- [x] WP307「設備狀態監控_區域」已依 WP_AreaShow、LoginLogout、OperatorState、OperatorLog 及 wsSMD/clsWIP 完成 DEV 登入登出與狀態／歷史篩選；State/History 的 ShiftNo、UserNo `...` lookup 對應 `LoadShiftBasis(IssueState=2)`、`LoadUserSecurity(IssueState=2)`，選取時會自動啟用篩選；沿用 SD108 畫布並保留兩種 Function 的操作差異。
- [x] WP307 使用受保護 Oracle profile 只讀查 TBLSMDAREARELATION、TBLWIPAREAOPERATORSTATE、TBLWIPAREAOPERATORLOG DDL/metadata。TBLSMDAREARELATION 沿用已存在的 source/Create reference；新增兩張 WIP 表的 source DDL、metadata 與 PostgreSQL CREATE-only，未查 business rows、未連 YMES PostgreSQL、未執行 DDL/DML、build/test/browser。
- [x] WP305–WP307 及後續至 WP207 的 staged bundle 已逐檔核對並同步至 `D:\YMes` 工作樹；七個原有差異檔先備份並核實 SHA256，六個完全相同檔略過，未重置既有 WP305 修改。備份在 `D:\iMES\CSiMES\ymestage\wp207_sync_backup_20261120`。
- [x] WP305–WP307、WP203／WP103／WP113／WP104／WP105／WP205–WP207 已保留家用端新增歷史，rebase 後以 `b3f0f06` 正常推送 GitHub main（2026-11-20）；未執行 build/test/browser。
- [x] WP203「過帳設備設定（EQP FAVORITE SETUP）」已核對 `frmEquipmentFavorite`/`frmEquipmentFavoriteDef`、`wsEQP`、`clsEQPBasis`。DEV 頁有 Host 收藏頁 CRUD/複製、設備類別篩選、設備雙 Grid、15 台上限、重名取代及部分刪除呈現；規格與家用端 API handoff 已完成。`TBLEQPFAVORITE` DDL/CREATE-only 沿用 WP204，不重複查表或產 SQL。
- [x] WP103「列印流程卡（RUN CARD）」依 `frmBRRunCard_General`、`wsWIP`、`clsLot`、`wsPRD`、`clsProduct`、`wsRPT`、`wsSYS` 完成 source trace、DEV 假資料頁與 API/報表 handoff。Preview 多 Lot，包含 Current Process/Current PS/All、Include Log；RunCardStyle 0 預覽及只列印作用列；非 0 的 Product Map 精確／`*` fallback 已交由家用端移植 renderer。WP103 無新專用表；未新增 DDL。
- [x] Vue DEV `/YMES/WIP/RunCard` 在 Form_Load 不自動查詢；查詢條件、lookups、Status 0/1/4、LotState 過濾／排序、印表機假選擇、報表預覽、ShippingNO inert button 均記錄於 `docs/modules/WIP/列印流程卡.md`。只使用假 lot/報表資料；未執行 build/test/browser，未連 YMES PostgreSQL。
- [x] WP113「LOT SHEET PRINT」獨立於 WP103；已依 `Customer/Production/MESWin/WIP/WP_BRRunCard_General_THEIL_BU1`、`Customer/Production/wsTHEIL/wsWIP/wsWIP_Runcard.cs`、`Customer/Production/MEStc_THEIL/tcWIP/clsRuncard.cs` 完成 source trace、DEV 假資料畫面與 handoff。來源差異、查詢/流程/報表/列印規則見 `docs/modules/WIP/LOT_SHEET_PRINT.md`。重用既有 `TBLWIPLOTPROPERTY` 與 `XX_TBLLOTMARITX_THEIL_BU1`，不新增 DDL；未執行 build/test/browser，未連 YMES PostgreSQL。
- [x] WP104「使用者登入作業（上工）」依 `STD/MESWin/WIP/WP_OperatorClockIn`、`wsUSR`、`wsOP`、`wsWIP_OperatorState`、`clsOperatorState` 完成 source trace、DEV 假資料畫面與 API handoff。Oracle MESTEST 只讀查得新表 `TBLWIPOPERATORSTATE`、`TBLWIPOPERATORLOG` 的 DDL、欄位、PK/index、trigger metadata；無 FK/trigger/非 PK index。source/metadata/CREATE-only 見 `database/reference/mestest_wip_wp104_*`。LotLoginState 重用 WP305 reference；未連 PG、未執行 build/test/browser。
- [x] WP105「使用者登出作業（下工）」依 `STD/MESWin/WIP/WP_OperatorClockOut`、`wsUSR`、`wsWIP_OperatorState`、`clsOperatorState` 完成 source trace、DEV 假資料批次選取/逐筆登出及 API handoff。重用 WP104 OperatorState／OperatorLog 與 WP305 LotLoginState；無新 Oracle table/DDL。未連 PG、未執行 build/test/browser。
- [x] 核對 `WP_OperatorOnline` 是 BR 報工多處呼叫的共用查詢／登出對話框，並非獨立選單頁；暫不複製成獨立路由，後續按其宿主報工功能整合。
- [x] `WP_LotOperatorClockIn` 已核對 WinForms／Service／Core，完成 Lot status／clock status／PS／OP 查詢、Grid 預設全選、員工密碼/班別與按 mode/place 彙整的 Vue DEV 假頁和規格。重用 WP104/WP305 table references，沒有新 DDL。
- [x] `WP_LotOperatorClockOut` 已核對 WinForms／Service／Core，完成固定已上工查詢、可選員工篩選、UserNo+LoginPlace 同步勾選、批次去重及假下工頁。重用 WP104/WP305 references，沒有新 DDL。
- [x] WP107／`WP_LotOperatorClockIn` 正式識別依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 原生 menu/function metadata 核實為 FunctionNo `LOT OPERATOR CLOCKIN`、FunctionKey `WP107`；已回填規格與索引。
- [x] WP108／`WP_LotOperatorClockOut` 正式識別依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 原生 menu/function metadata 核實為 FunctionNo `LOT OPERATOR CLOCKOUT`、FunctionKey `WP108`；已回填規格與索引。
- [x] `WP_OperatorLogin` OP／Area 人員登入登出已依 Form、`wsUSR`、`wsOP/wsSMD`、`clsWorkTime` 完成 Vue DEV、路由與規格；WorkDay 班別預設、±1日、LoginSerial、Server time/WorkingHour 均已記錄。MESTEST 直連只讀查 `TBLUSROPERATORLOGINSTATE`、`TBLUSROPERATORLOGINLOG`，跨所有可見 Owner/Synonym 仍找不到；保留 NOT FOUND 證據，不推測 DDL/CREATE。
- [x] `WP_OperatorLogin_Lot` 已依 Form、Service、Core 完成 CallType=MenuItem 的 Lot mode 5 DEV 頁；規格記錄 CallType 1/2/3 BR 呼叫差異、時間區間、Queue/Running 與 LotLoginState/OperatorState 副作用。重用 WP104/WP305 tables，無新 DDL。
- [ ] `WP_OperatorLogin` 正式 API/schema 前，需要正確 Oracle MESTEST/來源環境的 `TBLUSROPERATORLOGINSTATE` 和 `TBLUSROPERATORLOGINLOG` DDL；目前受保護連線在所有可見 Owner/Synonym 查不到，Create SQL 不可臆造。
- [x] WP111／`WP_OperatorLogin_Lot` 正式識別依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 原生 menu/function metadata 核實為 FunctionNo `OPERATOR LOGIN_LOT`、FunctionKey `WP111`；已回填規格與索引。OP／Area `WP_OperatorLogin`（非 Lot 模式）識別仍待可靠來源確認。
- [ ] WP107 請從原生 Form／班別服務核實 WorkDay 計算、跨午夜（19:30／00:00／07:30）及班別起訖邊界；家用 DEV 暫依 WP104 規則使 02:00 歸前一工作日，請以去識別化合成時點提供預期結果，不需資料庫業務列或憑證。
- [ ] WP107／WP108：請比對既有兩份模組規格與已交付 WP104／WP305 結構，補充目前部署版本 `wsWIP_OperatorState.LoadOperatorStatejoinLotInfo` 至 `clsOperatorState.LoadOperatorStatejoinLotInfo` 的實際查詢程式／SQL 和呼叫參數；需涵蓋 MultiOperatorMode 0／1／2、PartialMode 與 OP／Area／Equipment／Group／TempEquipment 的 join、狀態過濾、NULL、重複列及排序語意，並指出人員／Lot 可視範圍如何決定。已有資料請標明路徑與版本，只補缺項，不重交既有 DDL 或提供業務資料、憑證。
- [ ] WP111：請比對既有模組規格及已交付結構，補充目前部署版本 `LoadOperatorStateJoinLotLoginState` 的實際查詢程式／SQL 和呼叫參數；需涵蓋 OperatorState 與 LotLoginState 的 join 鍵、現況與歷程合併、無對應資料、NULL／重複列、狀態過濾與排序，以及 Lot／人員可視範圍的來源。已有資料請標明路徑與版本，只補缺項，不重交既有 DDL 或提供業務資料、憑證。
- [x] 核對 `WP_OperatorOnline` 是 BR 報工共用 popup，沿其實際呼叫端整理為宿主流程需求，不另建錯誤的單獨選單頁。
- [x] WP205「生產批選用生產設備」依 WinForms／Service／Core 完成 Vue DEV 假頁、WIP 三層選單路由及規格；Lot status=1／OPStatus=1、設備 AllowExecute、容量與 LoadPort 選擇、多設備限制、LotStamp 交易守門均已記錄。重用 WP101／WP201／WP204 共用表，無新 Oracle DDL／CREATE SQL；未連 YMES PostgreSQL、未實作 API、未執行 build/test/browser。
- [x] WP206「計數不良原因收集」依 frmIPQC／frmABPosition、wsOP／wsWIP、clsOpBasis／clsLot 完成 Vue DEV、路由與規格；四張 Oracle DDL／metadata 已直連唯讀取得。`TBLWIPCONT_ABNORMAL` 無 PK，保留原唯一性；新增三張 CREATE-only，TBLOPABNORMAL 重用既有 Operation/System SQL。未查業務資料、未連 PostgreSQL、未實作 API、未執行 build/test/browser。
- [ ] WP206 家用端已部署登入保護 API：`GET /YMES/API/api/wip/ipqc/lookups/operations`、`GET /YMES/API/api/wip/ipqc/lookups/operations/{opNo}/abnormalities`、`POST /YMES/API/api/wip/ipqc/abnormal-records`。將 `web/src/components/WipIpqc.vue` Production mode 接線，保留 DEV localStorage preview 只在 DEV 使用；處理載入／空結果／400／404／503／冪等 POST 結果，不得顯示 mock 假成功。正式資料目前空，無法新增假列；先做 API 空狀態與錯誤流程接線，待可信測試資料可用再正向新增驗收。
- [x] WP206 已核對 `frmIPQC.vb`（txtLotNo Enter／Confirm）、`wsWIP.LoadLotState`／`UpdIPQC` 與 `clsLot.LoadLotState`／`UpdIPQC`：Form 無條件載入的 LotState 結果沒有用於驗證；送出路徑直接插入 `TBLWIPCONT_ABNORMAL`，沒有 Lot Status allowlist。家用 API 指定 LotNo + OPNo 存在條件符合來源，不需補狀態集合；來源位置已寫入模組規格。公司端只接唯讀 API，不呼叫此模組的寫入型 POST。
- [x] WP207「分批處理」已對照 THEIL WinForms、標準 wsWIP／clsLot 及 THEIL 後續更新，完成 WIP → 生產報工選單、Vue DEV Count／Qty 草稿／四組數量驗證、路由／產品選擇與規格。MESTEST 唯讀取得六張缺少 reference 的表 DDL／metadata，新增 PostgreSQL CREATE-only；`TBLWIPCONT_EMPLOYEE` 無 PK/unique index。標準拆批成功後客製更新另行提交的部分成功風險已交接。未查業務列、未連 PostgreSQL、未實作正式 API、未執行 build/test/browser。
- [x] WP208「分批處理_元件」（FunctionNo `LOT SPLIT_COMP`）已依獨立 WinForms／元件選取視窗／Service／Core 完成 WIP → 生產報工路由及 Vue DEV 左右雙 Grid、Count／Qty、母批 Yes／No、元件分配／Select All、ReturnType／路由／產品與確認守門。Core 直接引用 27 表，26 表已有 refs；`TBLSYSPARAMETER` 缺 SQL reference，已用 PowerShell 5.1／Oracle profile 唯讀查 DDL／metadata並補 CREATE-only。規格與家用端 handoff 已補。
- [x] WP208 直接表差異已核清：`BR_Manual_LotSplit_Component` Core literal 共 27 張，逐表讀寫用途與來源行號已補進規格；另查 `SHR_Split_Inherit`、標準 `udWIP` helper。`TBLWIPCONT_COMPONENT` 不在標準 WP208 Core 或這兩個可讀 helper 中，沒有證據支持把它列為直接依賴；外部通用 helper 的間接 SQL 由家用端 API handoff 核實，不因直接清單而建表。
- [x] WP209「分批處理_等級」（FunctionNo `LOT SPLIT_BIN`）已依獨立 WinForms／Bin Assign 對話框／Service／Core 完成 WIP → 生產報工路由、Vue DEV SplitLot／SplitBin 雙 Grid、Count／Qty、母批 Yes／No、Bin 分配、路由／產品／靜電箱入口與確認守門。Core 直接引用 25 表，23 表已有 refs；`TBLWIPSPLITCONTENT_BIN` 已用 Oracle profile 唯讀查 DDL／metadata並補 CREATE-only；規格與家用端 API handoff 已補。未執行 build/test/browser。
- [ ] 取得 `TBLWIPSORTERBINDATA` 的正確 Oracle schema／環境或 vendor DDL。目前 MESTEST 的 `ALL_TABLES`／`ALL_SYNONYMS`／`ALL_OBJECTS` 均查無此物件；LED_PKG 分支不可臆造 CREATE SQL 或視為可正式上線。
- [ ] 家用端 WP209／WP210 後續 API 需要可追溯 Core/helper 來源。請在對應模組 MD 補 `BR_Manual_LotSplit_Bin`、兩個 `BR_Manual_LotSplit_Carrier*` 及 `SHR_Split_GetReference`、`UpdLotAttrib`、`BRTransferLot` 的 helper 呼叫鏈、所有間接讀寫表及 SQL 欄位／條件、事務邊界／部分成功行為；若無法貼 source code，提供可定位的來源行號與逐方法 trace。特別標明 LED sorter DDL 缺口和電箱／載具綁定分支。這項只需提交文件，不連家用 PostgreSQL／SSH、不讀業務資料。
- [x] WP210「分批處理_載具」（`LOT SPLIT_CARRIER`）已依主／元件 Slot WinForms、Service 與兩條 Core 分支完成 WIP → 生產報工路由、Vue DEV 無元件 Count／Qty／載具指派、有元件固定 Count=2／Slot 移動／容量檢查，以及規格／家用端 API handoff。兩 Core 直接引用 17 表，逐名核對均已有 CREATE TABLE reference，本功能無新 SQL DDL；Change Product 不傳 ProductNo／Version 的原生差異已記錄。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP211「併批處理」（`LOT MERGE`）已直接核對 WinForms／Service／Core，完成 WIP → 生產報工 Vue DEV 頁、三層選單路由、Reference／Merge Grid、MO 篩選、Go／Assign、委外同單與包裝／節點提示。八張 Core 直接表均有 source DDL／CREATE-only reference，無新缺表；API 交易與原生條件已寫入規格和家用端 handoff。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP212「併批處理_元件」（`LOT MERGE_COMP`）已核原 Form／Service／Core，完成 WIP → 生產報工路由、Vue DEV 雙 Grid（候選 Lot／點選列元件）、MO 多選、Go／Assign、至少兩批、載具拒絕及 NodeID 提示。Core 直接引用十張表均已有 source DDL／CREATE-only，沒有新 SQL。載具檢查迴圈誤用 `txtLotNo` 的來源缺陷與跨庫房元件／BR 後續轉站已寫規格及家用端 handoff；未連 PostgreSQL、未執行 build/test/browser。
- [x] WP213「併批處理_等級」（`LOT MERGE_BIN`）已核原 Form／Service／Core，完成動態 SysBin 欄的候選 Grid、GoodBin 參考批、全選、Go／Assign、靜電箱入口與 NodeID 提示的 Vue DEV 頁、選單路由和規格。Core 八張直接表中七張已有 refs；`TBLWIPMERGECONTENT_BIN` 以受保護 Oracle MESTEST 唯讀取得 22 欄 DDL／metadata／index DDL，已補 PostgreSQL CREATE-only 並核 22/22 欄。未連 PG、未執行 build/test/browser。
- [x] WP213 後續字元邊界：2026-12-01 以 PowerShell 5.1＋ODP.NET 唯讀核對 `FROMLOTSERIAL`／`TOLOTSERIAL` 為 `VARCHAR2(55 BYTE)`，MESTEST `NLS_CHARACTERSET=AL32UTF8`（NCHAR 為 `AL16UTF16`）；metadata 與目標 UTF-8 下 `octet_length` 參考限制已寫入 WP213 handoff。未查業務資料、未執行 DDL／DML；家用端仍須確認 live PostgreSQL encoding/schema，並處理空字串差異。
- [ ] WP302 載具唯讀查詢：請提供實際部署版 `wsEQP.LoadCarrierState`／`LoadCarrierStateDetail` 至 Core 的完整 SQL／JOIN、隱含狀態條件、排序與資料範圍權限，以及 `CarrierState` ValueList 值與顯示文字的來源。家用已依現有畫面與 source table 欄位做登入保護的有界查詢；需來源後核對與原版差異。勿提供憑證或業務資料。
- [ ] WP308 載具管理_元件：請提供 `frmCarrierManagement` 依 `CarrierLayer`／`CarrierCapacity` 補空位置的完整程式迴圈，以及 `StartPosition` 是否參與、NULL／非正／大容量、重複或超出容量位置的原生處理；另提供 `LoadCarrierType` 完整 SQL／篩選、CarrierNo 前綴遇 `%`／`_`／反斜線時的原生語意，及查詢的功能與資料可見範圍。家用目前僅顯示實際明細及來源容量，不推測空位置、不做寫入；勿提供業務資料或憑證。
- [x] WP214「併批處理_載具」（`LOT MERGE_CARRIER`）已核主 Form／有元件 Slot Form／Service／Core，完成參考載具、候選批、MO 多選、Go／Assign、目標空載具、Slot 逐顆／全選／退回、元件數與容量守門的 Vue DEV 頁和規格。Core 直接引用 11 表，均已有 Oracle source DDL／PostgreSQL CREATE-only reference，無新缺表，不重複建 CREATE SQL。原 Form OS 檢查把 CarrierNo 當 LotNo、Core 同 OS 條件為雙重 AND 的疑點已交家用端修正。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP215「元件分片處理」（`LOT COMP SPLIT`）已直接核 `frmSplitComponent`、`wsWIP`、`clsWIP`，完成 Vue DEV 上下雙 Grid、Select／SplitWafer、2–26 新元件、Good／Scrap 總量守恆、載具拒絕與規格／家用端 API handoff。Core 14 張直接表中 12 張在 YMES 已有結構；`TBLWIPCOMPONENTBASIS`（32 欄）及 `TBLWIPCONT_COMPONENT`（27 欄）source refs 已交家用端建置空表。CarrierNo 原 Grid 隱藏、新元件上載具 Core SQL 已註解；公司端不連 YMES PostgreSQL。
- [ ] 補交 `TBLWIPCONT_COMPONENT` 三個非唯一索引的名稱、欄位順序及完整 `DBMS_METADATA.GET_DDL`／`ALL_INDEXES` metadata，更新 source index／metadata 檔；目前 repo 只有 table DDL 與 `NONUNIQUE=3` 計數，家用端先未猜建索引。
- [ ] 重新追蹤 `wsWIP.EXE_SplitComponent` 到 `clsWIP.EXE_SplitComponent` 的完整 Core/helper call graph：列出所有直接／間接表、實際 SQL、LotStamp／TestSummary／客製欄位／序號 helper、交易 commit/rollback 邊界、外部或非交易副作用、錯誤與重試語意。家用端未取得此來源前不開放正式 POST 或授權 `ymes_app` 寫入；請只交付來源程式路徑及結構／SQL，不連 Home PostgreSQL 或部署。
- [ ] 接續 `docs/MES_MENU_FUNCTION_INVENTORY.md` 尚未完成的 WIP 功能；先核原 Form／Service／Core，再做 Vue DEV 與規格。仍需處理先前 `TBLWIPSORTERBINDATA` 的正確來源 DDL（MESTEST 不可見）及原有來源核對待辦。
- [x] WP914「生產批緊急狀態／優先權調整」（`LOT HOTLOT AND PRIPORITY CHANGE`）已核 Form／Designer、Service／Core，完成六欄查詢、四種 lookup、18 欄可勾選 Grid、全選／取消、掃 Lot 勾選、HotLot／Priority Set 的 Vue DEV 頁與規格／家用端 API handoff。核心直接 UPDATE 已有 WP101 source DDL／CREATE-only 的 `TBLWIPLOTBASIS`，無新 SQL。原 Form 逐筆以 BaseLotNo 更新可部分成功、`funLoadOPBasis` 誤刪 Area 快取的差異已記錄；未連 Oracle 業務資料或 PostgreSQL，未執行 build/test/browser。
- [ ] 將 `web/src/components/WipHotLotPriority.vue` 接上家用端已部署 API：`GET /api/wip/hotlot-priority/lots`、`GET /api/wip/hotlot-priority/lookups/{roNo|productNo|areaNo|opNo}`、`POST /api/wip/hotlot-priority/set`；Production 不可讀寫 `ymes-dev-mock:wip-hotlot-priority:state:v1`。保持目前正式頁 disabled guard，直到 UI／API 路由與錯誤狀態完成驗收。
- [ ] 對齊 lookup 行為：目前家用端四種 lookup 從符合 `LotState=1`、Status 0–5 的候選 Lot 派生值；原 WinForms 呼叫 RO／Area／OP／Product 主檔服務。若原功能應列出不在候選批中的主檔值，請依來源程式補明確篩選／排序規則交家用端調整 API。
- [ ] 用 DEV mock 驗 UI 六欄查詢、lookup、分頁、全選／取消、Lot 掃描勾選、HotLot／Priority 驗證、Set 成功／409 衝突／冪等重送、Close 與三層選單重進；不要在正式庫建立 Lot 測試資料。家用端已完成正式空資料與防護驗收。
- [x] WP501「立即異常設定」已核 `frmImmediateHoldSet`／共用 `frmBRERFCreate`、Service/Core，完成六欄查詢、14 欄 Grid、Set／異常單主次分類、HoldItem／HoldReason、元件／Area 與 Confirm 的 Vue DEV 假交易。MESTEST 唯讀取得三張新源表 DDL／metadata，沿用 QC409 三表 source DDL，六表 PG CREATE-only 與 API handoff 已備；附件僅檔名、PDF／通知／設備多 Lot 守門與完整 Core 副作用待家用端。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP502「立即等待設定」已核主 Form／Wait Description 彈窗／Service／Core，完成七欄查詢、15 欄勾選 Grid、Select All/UnSelect All/掃描、逐批假 Wait 與 BatchWaitNo 的 Vue DEV、規格及家用端 API handoff。2026-12-01 補交 WaitNo 隨機產生器、候選查詢欄位映射、Partial Running 規則、CheckLotPackage 多值拆分與逐筆非批次呼叫證據；七張 Core 直接表沿用 source/CREATE refs，未新增 SQL。Base ReleaseLog DLL 實作與單筆 executor／plugin 交易仍待來源證明。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP503「批次立即異常設定」已核主 Form、專屬 Batch ERF 彈窗、Service／Core，完成十欄＋CheckInTime 查詢、16 欄多選 Grid、Hold Set、0 一單多批／1 一單一批的 Vue DEV、規格及家用端 API handoff。`TBLWIPERFBATCHLOT` 源 DDL 沿用 QC409，新增 PG CREATE-only；Future Hold 兩表屬 ERFType3，不列 WP503 migration。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP504「預先異常設定」已核 WinForms／Service／Core，完成六欄 Query、八欄 Lot Grid、Selected Lot/掃描、PS→多 OP、HoldTime Start/End、分類/原因的 Vue DEV 和規格。來源 `TBLWIPFUTUREHOLDREASON` 八欄 PK、`TBLWIPFUTUREHOLDLOG` 十欄無 PK 已以受保護 Oracle profile 唯讀取得，source/metadata/index/PG CREATE-only 與家用端交接已備。Set 僅替換主/原因資料；原 Form 的 CheckLotPackage 逗號清單由 Core 拆分，但預檢仍在 ERF 寫入交易外。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP505「預先等待設定」已核 WinForms／Service／Core，完成六欄 Query、六欄 Lot Grid、Selected Lot/掃描、PS→多 OP、WaitTime Start/End、可空說明的 Vue DEV 與規格。`TBLWIPFUTUREWAIT` 七欄/三鍵 PK 的 Oracle source 與 PG CREATE-only 沿用 WP201，無新缺表；CheckLotPackage 逗號清單由 Core 拆分，交易外預檢競態已交家用端。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP506「預先異常解除」已核 Form／Service／Core，完成四種勾選過濾、九欄單列 Grid、Release/Close、WP504 共享 DEV 假資料的 Vue 與規格。來源只檢選取列 LockFlag，Core 三鍵刪主表/原因可波及同鍵其他 Module/Serial/鎖定列；DEV 檢整個刪除範圍，正式 API 交家用端先決策。主/原因表 Oracle source／PG CREATE-only 沿用 WP201/WP504，無新表。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP507「預先等待解除」已核 Form／Service／Core，完成 Lot/OP/WaitTime 勾選查詢、六欄單列 Grid、Release/Close、WP505 共享 DEV 假資料的 Vue 與規格。來源三鍵剛好是 FutureWait PK；Core 通用缺鍵 DELETE 風險已交家用端。Oracle source/PG CREATE-only 沿用 WP201，無新表；未連 PostgreSQL、未執行 build/test/browser。
- [x] 已補交 WP507 原生來源：Form 傳完整三鍵；Service 在 Core DELETE 後另以獨立 transaction 寫 `tblSysEventLog`（ServiceName/UserID/KeyField/KeyValue/Description/RecordDate/ComputerName），Description 不含 WaitTime。共用 Core 無 row-count、允許省鍵，且 `Del_TAB_ECNLot` 確有 LotNo-only caller。`ChkFutureWait` 是獨立未鎖定查詢，WP505 Set 與 Release 沒有可見共用鎖/CAS；`iMESCore.ExecuteSQLNoneQuery_UPD` 實作不在桌機 checkout，集合交易 rollback 語意未能證實。OP lookup 的 `wsOP.LoadOPBasis` 預設 `IssueState=2`，Core 只回傳 OPNo 非空且已核准列，沒有排序。完整 trace 見 [WP507 來源補件](docs/modules/WIP/預先等待解除.md#wp507-原生事件與併發來源補件2026-12-01)。
- [x] WP508「異常單資料」（ERF BASIS）已核主 Form／Service／Core，完成六條件＋雙日期、批次成員 Lot 查詢、25 欄 Grid。追 `WP_ERFInformation` 確認附件 Grid 可刪非產生檔，已把五頁欄位、ERF/OCAP 假附件 View/Delete、確認與檔名保護補入 Vue DEV；非真 BLOB/正式 API。已唯讀查 `TBLWIP8DBASIS_FACTORY` 及補 `TBLWIPERFLOTDISPOSITION` 16 欄/PK/LOTSERIAL 索引，後者與 OCAP 附件表交 PG CREATE-only。完整真資料、附件 API 及 WP801 8D 建立維護待家用端。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP801「廠內 8D 矯正單」已核主/Def Form、Service、Core、流水號；新增 DEV 四狀態/QRSNo 查詢、40 欄 Grid、ADD/EDIT/DEL/Copy/Approve/ERFINFO、ERF→8D 假連結。Oracle 唯讀補 SerialRuleBasis/Detail source DDL/metadata，交準確 PG CREATE-only；現有 first_phase CREATE 少五個 default。Issue Job 模式僅 DEV 控制，正式 server 決定。未連 PG、未 build/test/browser。
- [x] WP802「8D 矯正單維護作業」已核主 Form、十頁明細、D1–D8 對話窗入口及 Service/Core；Vue DEV 接 38 欄 Active 未結案查詢、十頁、子表假 CRUD/Verify/Track、D8 總結/假自動結案、階段附件與 WP508 直達。公司端受保護 Oracle MESTEST 唯讀取得 12 張 8D 子表 source DDL/metadata/index，交 PG CREATE-only；TeamMember 只有 unique index 無 PK constraint。專屬對話窗與魚骨圖細節及真 BLOB 已在規格明列簡化，家用端補正式 API/PG。未連 PostgreSQL、未 build/test/browser。
- [x] WP803「8D 矯正單結案作業」已核主/Def Form、Service/Core；Vue DEV 接四狀態/五條件/九欄、8DClose 編輯、D1 選擇、Approve 直接/送簽、8DQuery 唯讀。Release/ReleaseLog/TeamMember/Basis source 沿 WP802/WP508；部門 lookup `TBLUSRDEPARTMENTBASIS` 由 MESTEST 唯讀取得 14 欄 DDL/metadata，交 PG CREATE-only，原 first_phase 缺四個 default。來源 Pending 立即結案、簽核 SQL 改錯表、ActiveRow 錯列及非原子寫入已記規格；正式 API 交家用端。未連 PG、未執行 build/test/browser。
- [x] WP804「8D 矯正單查詢」已核 `frmWP8DQuery`、`wsWIP.Load8DBasisFactory`、`clsWIP.Load8DBasisFactory`；Vue DEV 接十組條件、39 欄全狀態 Grid、ERFNo 外部參數與 WP802 十頁唯讀。QRSClass 單勾 WIPERF/Other 來源漏送條件、CloseState 全勾放大查詢已記規格並於 DEV 修正。主表 source DDL/PG CREATE-only 沿 WP508，無新直接表。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP501 共用異常單 Release EQP 分支已追 `frmBRERFCreate` → `wsWIP.LoadWIPTemp_Equipment` → `clsLot.LoadWIPTemp_Equipment`/`UpdERF_Create`：Form 對 0 行錯稱「其他 Lot」且警告後仍提交。DEV 補 Vendor/Material 唯讀欄、設備狀態主檔數字選項、共用設備拒絕／獨佔成功及 v1 假資料增量升級；交家用端交易內設備占用守門。直接表 DDL/CREATE 已在 WP201／設備狀態 refs，無新 SQL。未連 PostgreSQL、未執行 build/test/browser。
- [ ] 補 `ERFMultipleHold` 在 `TBLSYSPARAMETER` 的實際 `ParameterType`／`ParameterNo`、允許值及缺值 fallback；家用端 live YMES 目前找不到任何 ParamType/ParamNo 含此名稱的列，需依公司原始呼叫確認，不能自行猜欄位或預設。
- [ ] 補 `wsSYS.GetERFNo` 的呼叫參數、來源設定／序號更新 SQL、唯一性／並發及 rollback 語意；並提供正式部署中的 `udWIP.clsWIP.UpdERF_Create` hook 實作與 `iMESWIPReleaseLogHandler.dll` 版本／匯出入口／資料表及副作用清單。家用端已建立缺少的兩張 WP501 staging 空表，但在這些交易契約核實前不開 writer grant、不開成功 POST。

- [x] WP510「等待單資料」已核 `frmWaitBasis`／`frmWaitInformation`、wsWIP/clsLot，完成六組勾選條件、15 欄主 Grid、七欄 Wait Info、WP502 假 Wait 唯讀合併的 Vue DEV 頁與規格。受保護 MESTEST 唯讀取得 `TBLWIPWAITLOTDISPOSITION` 13 欄 source/index DDL、metadata；無 PK/trigger、WAITNO 非唯一 index，交 PG CREATE-only。主表沿 WP201、NodeBasis 沿 PRS104。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP511「等待處置」已核 THEIL BU1 主窗／七個分併批子窗入口、Service/Core、權限表；完成 `/YMES/WIP/WaitDisposition` Vue DEV 六欄查詢、17 欄 Grid、十個可見處置、Partial/同流程/同 PS 守門、簡化分併批子窗，WP510 可讀假解除結果。MESTEST 唯讀取得 `XX_TBLWAITPRIV` 14 欄／GROUPNO PK source/index DDL 與 metadata，交 PG CREATE-only/API 規格。七個子窗的 Bin/Component/Carrier 交易仍須家用端依來源實作。未連 PG、未執行 build/test/browser。
- [x] 2026-12-01 完成 WP511 原生來源 handoff：核對主 Form／七個子 Form、標準查詢 Service/Core、THEIL release／privilege Service/Core。補齊 INNER JOIN／條件、CalWaitTime、多站去重、LotStamp 與逐 Lot 呼叫、Partial NetFlow/ReworkLotNo、七個 Split/Merge service-core 對照與輸入資料表、WaitPrivilege 的實際 GroupNo 查法和空權限 UI 行為。詳 [等待處置規格](docs/modules/WIP/等待處置.md)。來源程式未在命令交易處重查 WaitPrivilege；共用 ExecuteSQLNoneQuery_UPD helper source 不在目前 CSiMES tree，無法由本地 Wait Core 單獨證明交易隔離。未連 PostgreSQL、未執行 build/test/browser。
- [x] WP509「未解除異常單」已核 THEIL BU1 主/處置 Form、七個分併批子窗入口及 Service/Core；Vue DEV 六條件、23 欄 Grid、ERF Disp/Abort/Create/Info、狀態 0–3 與 11 分頁、14 個 Lot 選項、群組/OCAP/Partial 守門及簡化子窗。MESTEST 唯讀取得 `XX_TBLQCHOLDPRIV` 18 欄／GROUPNO PK source/index DDL 與 metadata，交 PG CREATE-only/API 規格。七個子窗、OCAP 全流程、ERF/Lot 原子交易與 WP508 同步由家用端補；公司端未連 PG、未執行 build/test/browser。
- [ ] 接續核對 `docs/MES_MENU_FUNCTION_INVENTORY.md` 下一個未完成 WIP FunctionNo；從 Form/Designer/Service/Core 查，再做 DEV 及規格。公司端仍只讀 Oracle DDL/metadata，不接正式 PostgreSQL/API。
- [x] WP106「使用者登入（上工）資訊」已核 `frmOperatorOnline`／Designer、`wsWIP_OperatorState`/`clsOperatorState`，完成三種地點多選並集查詢、七欄 Grid、逐筆 SignOut 與唯讀外部入口的 Vue DEV；與 WP104/105 共用假 State/Log。直接表的 Oracle source/PG CREATE-only 沿 WP104/WP305，無新 DDL。正式 API/PG 交家用端；未連 PostgreSQL、未執行 build/test/browser。
- [ ] 下一個可接 WP109「特殊生產需求維護」：先核 `STD/MESWin/WIP/WP_SWRBasis/frmWIPSWRBasis.vb` 與 `frmWIPSWRBasisDef.vb`、Service/Core、SWR 直接表；若無 source DDL 以公司 Oracle profile/PowerShell 5.1 唯讀查。公司端只做 DEV UI/邏輯及規格，不連 YMES PostgreSQL/API。


本版限定GUI的獨立證據peer `c21d7e7e220a09f64d320cc9eff0309e9be8df0a21088cceece0eecbbcc08d52` 無阻擋；Root接受回條 `69b38e831ac1a469bea728665bee2e97c05414a48b13527ab0fcc4f587cfc172`，保留90raw／83通過／7原false及復驗，非全系統驗收。程式提交 X `aa3be9528880d03f74370b22ac979dff4227570d` 已通過461來源綁定 `032ea499e39664af8558b6d148ed25fe74face9b462a9f7af7e8a77f5d88b555`，正常推送功能分支並直接讀回同ref（`30e5dd7e1b5832e3f3c4fbb08cb5956bcab15a26730af6fc164cc35890dca2cb`）。接續本份純文件status提交與main正常快轉；原checkpoint33保持至新metadata真結案，不預填已完成。


### 遠端驗證檔封存待授權（2026-11-21）

- [ ] HOME：71份版本驗證檔整包上傳在程序建立前遭自動核准審查拒絕；原因是缺這批內部程式／部署／驗證資料與指定私有目的地的明確外傳授權。未連線、未上傳、未改checkpoint；已另送精確授權問題，不等待使用者而繼續其他開發。
- [ ] 原CP33及Ready=false計畫保持，9224／f2c1工具均未遠端執行。若後續網站或API版本已前進，禁止直接執行綁舊497／4f runtime的73e結案器；須以新live版本與既有ET202歷史實證重新審查整合結案，不倒退服務或改寫舊證據。


## IV101 庫房工程群組已完成公司端 DEV／規格交接（2026-11-24）

- [x] 依 `frmINVEngineerGroupBasis`／Def、`wsINV`、`clsInventory`、`clsBasis_UPD` 完成群組 CRUD／Copy、GroupType=3 直接成員雙清單、整組 Confirm 與 DataStamp 假互動；Vue 路徑 `/YMES/INV/EngineerGroups`，資料只存瀏覽器 localStorage。
- [x] 更新 `docs/modules/INV/庫房工程群組.md`、模組索引、選單清冊及家用端 handoff。共用 `TBLUSRUSERGROUP` 沿用已查證 DDL；`TBLINVENGINEERGROUPBASIS` 缺 Oracle source DDL/metadata，現有 first-phase CREATE 是未核實推測，未複製為正式 CREATE-only。
- [x] 本桌機受保護 Oracle profile 不存在；未連 YMES PostgreSQL、未執行 Oracle DDL/DML、未修改正式 API/schema，未執行 build/test/browser。
- [ ] 家用端先查 live schema／取得可信來源 DDL，再依模組規格完成主檔、Copy、Delete、成員替換與代理人同步 API，確保交易及 DataStamp CAS；勿直接沿用未驗證 CREATE。
- [x] IV102、IV103、IV201、IV202、IV207、IV203、IV208、IV205、IV210、IV206、IV211、IV302、IV303、IV304 均已完成公司端交接；目前下一個清冊項目為 IV310「包裝拆並箱作業」。

## IV102 庫房基本資料已完成公司端 DEV／規格交接（2026-11-24）

- [x] 依 `frmInventoryBasis`／Def、Property／Locator 子畫面、`wsSMD`／`wsINV`、`clsINVBasis`／`clsBasis_UPD` 完成主檔查詢、四狀態、Add/Edit/Copy/Delete/Approve、Property 子畫面及重用 Locator DEV。路徑 `/YMES/INV/InventoryBasis`；假資料使用 localStorage，Locator 固定於所選 InventoryNo。
- [x] 更新 `docs/modules/INV/庫房基本資料.md`、模組索引、選單清冊及家用端 handoff。Locator 沿用已查證 `TBLINVLOCATORBASIS` DDL；`TBLINVINVENTORYBASIS` 和 `TBLINVInventoryProperty` 缺 Oracle source DDL/metadata，repo 的 first-phase 主檔 CREATE 欄位未核實，不另產正式 CREATE-only。
- [x] 本桌機受保護 Oracle profile 不存在；未連 YMES PostgreSQL、未執行 Oracle DDL/DML，未實作正式 API/schema，未執行 build/test/browser。
- [ ] 家用端先核 live Inventory Basis／Property schema，再按模組規格接 IssueManagement、DataStamp、狀態 0/-1 實體刪除／狀態 2 軟刪與同交易 Property／Locator cascade。不可照抄推測 CREATE。
- [x] IV103「在製貨架基本資料」及後續 IV201、IV202、IV207、IV203、IV208、IV205、IV210 已完成；目前下一個清冊項目為 IV206「開立退料單」。

## IV103 在製貨架基本資料已完成公司端 DEV／規格交接（2026-11-24）

- [x] 依 `frmINVStockerBasis`／Def／LocatorNoEdit、`wsINV`／`wsSMD`、`clsInventory`／`clsBasis_UPD` 完成四狀態、StockerNo 查詢、主檔 CRUD／Copy／Approve、V/H 動態 Locator 格位及逐格 LocatorNo 編輯、下方明細 DEV。路徑 `/YMES/INV/StockerBasis`，localStorage 假資料。
- [x] 更新 `docs/modules/INV/在製貨架基本資料.md`、規格索引、選單清冊與家用端 handoff。確認 `TBLINVSTOCKERBASIS` first-phase CREATE 為推測；`TBLINVSTOCKERDETAIL` 沒有已核實 Oracle DDL／metadata；未新增 CREATE-only。
- [x] 本桌機受保護 Oracle profile 不存在；未連 YMES PostgreSQL、未執行 Oracle DDL/DML、未實作正式 API/schema、未執行 build/test/browser。
- [ ] 家用端先核 live `tblinvstockerbasis`／`tblinvstockerdetail` schema；正式 API 需 DataStamp CAS，並交易保護主檔及明細整組替換／刪除。簽核須確認舊 Service 目前直接 Active 的規則是否仍適用。
- [x] IV201「原物料倉庫房資料」與後續 IV202「開立進料單」、IV207「進料單記錄」、IV203「開立領料單」、IV208「領料單記錄」、IV205「開立預訂單」、IV210「預訂單記錄」、IV206「開立退料單」、IV211「退料單記錄」、IV302「開立退料單(WIP)」、IV303「退料單記錄(WIP)」、IV304「退料單確認(WIP)」均已交付；目前下一個清冊項目為 IV310「包裝拆並箱作業」。

## WIP WP502 立即等待設定：家用端待確認原生來源契約（2026-11-28）

家用端已按 repo 的可信 Oracle DDL／PostgreSQL CREATE-only 建立缺少的空 `YMES.tblwipwaitbasis`（migration 0119），沒有讀取／修改 Oracle 或 YMES 業務資料。正式 API 尚未實作。請公司端只讀原生 Oracle/Core/Service 來源並提交以下資訊，不連家用端 PostgreSQL、不執行正式 DDL/DML：

- [x] 已核 `funInitWaitNo()`：無參數、無設定表／sequence／鎖或重試；以時間字串加亂數插入產 WaitNo。細節見 [WP502 來源補件](docs/modules/WIP/立即等待設定.md#wp502-原生來源補件-2026-12-01)。
- [x] 已交付 `LoadLotBasisJoinState` Form／Service／Core 參數、欄位來源與過濾順序；PartialMode=1、PartialType 0/1 可選 Running，Form 排除 Complete WAIT/HOLD 與 LotState=0。
- [ ] 請補 WP502 本身 `LoadLotBasisJoinState` 逐項可重現查詢契約：核實 A→B 的 BaseLotNo、A→C 的 OPNo、A→D 的 ProcessNo＋ProcessVersion、B→E 的 ProductNo＋ProductVersion、B→F 的 CustomerNo，以及連接類型；逐列列出 Area／PS／OP／Customer／Product／Lot／MO 的 Form 傳值、對應 SQL 欄位、精確／LIKE／多值語意、大小寫／空字串處理與 ProductVersion 的實際傳值。RT503 共用 Core 已記部分鍵與條件，但不能推定 WP502 Form 傳入相同參數。
- [ ] 請補 WP502 六個選擇器 Area／PS／OP／Customer／Product／MO 的 Form helper、Service／Core 及實際資料表、預設過濾（含 IssueState／版本等）、文字搜尋、顯示與回填欄位、登入者可見範圍；請標示哪些沒有行層限制。DEV 從假 Lot 取 distinct 僅為展示，不能作為正式 lookup 契約。
- [x] 已交付 `CheckLotPackage` 呼叫鏈：Service 單元素 List 會由 Core 拆逗號清單，查 `TBLINVPackState` 所有非空 LotNo，沒有狀態條件；Form 僅在逐筆 Set 前做一次預檢，不是 Set 交易內重查。
- [x] 已交付 Set 呼叫順序、WaitBasis／LotState／LotLog／Reverse／Component ReleaseLog 輸入與逐 Lot 呼叫造成的跨批部分完成可能性；本機 ReleaseLog DLL 副本版本 6.0.0.0、SHA-256 已記規格。此路徑沒有 `udWIP.clsWIP` adapter，實際呼叫的是 `iMESPlugIn.Adapter.AdapterCom.AddNoneQueryStatement`。
- [ ] 尚缺可驗證的 base `iMESWIPReleaseLogHandler.clsLotReleaseLogHandle.funCreateSQL` 實作／目前服務主機載入版本、特定 `SetLotStateToWait` plugin Adapter 實作，以及 `ExecuteSQLNoneQuery_ChkRowCount` executor 交易實作；本機 `_C` handler 只有 `NotImplementedException` stub，不能據此推測表或 rollback。`TBLWIPWAITBASIS` source DDL 註記 Triggers=0，Core 未呼叫 sequence；其他資料表 trigger 依既有 source metadata，不宣稱全無。

## WIP WP503 批次立即異常設定：家用端待確認原生來源契約（2026-11-28）

家用端已核實 TBLWIPERFBATCHLOT live schema 與可信 source/CREATE-only 一致，無需建表；正式 API 仍未實作。請公司端唯讀追原生設定與 Service/Core 呼叫，不連家用端 PostgreSQL、不執行 Oracle DDL/DML：

- [ ] 提供 ERFBatchHoldGenType 在系統參數的實際 ParamType／ParamNo／值來源、允許值 0/1、預設/fallback 與缺值行為；確認值 0/1 對應批 ERF 行為。
- [ ] 提供 ERFMultipleHold 的精確設定鍵、允許值與 fallback。家用 live TBLSYSPARAMETER 沒有相符列，候選查詢不可自行猜多狀態規則。
- [ ] 提供 ERFEQPReleaseAlwaysFalse 的真實設定來源、資料型態／允許值、預設與缺值行為；並列出 Release EQP 開放的狀態與設備占用條件原生呼叫。
- [ ] 提供 LoadLotBasisJoinState PartialMode/PartialType/Status/LotStamp/CurQty 映射，以及 TBLWIPTEMP_EQUIPMENT、TBLWIPLOTLOG_REPORT、TBLWIPCONT_EQUIPMENT 的完整設備目前/歷史 SQL、時間端點條件及 OR 合併鍵。交付完整 Service/Core 來源或可重現的唯讀查詢，不只提供 UI 欄位名稱。
- [ ] 提供 Exe_ERF_Create_Batch → UpdERF_Create_Batch 完整 writer 呼叫鏈；指出批次 mode 0/1、ERFBatchLot 寫入時機、ERFNo 產生來源、transaction 與逐批失敗 rollback 語意。連同部署中的 ReleaseLog handler／adapter 版本、入口、資料表與外部副作用，說明附件/PDF/通知是否在 DB transaction 外及如何補償。


## 2026-11-29 家用端 RT413 部署與 EKB 稽核交接

### RT413 設備 MTTR 月報

- 家用端 API-only 版本已部署至正式 ymes-api；readiness 回 ready、Docker health 為 healthy，部署前映像保留供回復。詳見 RT413 模組文件。
- 正式頁 /YMES/RPT/EqpMttrSummaryByMonth 仍顯示尚未開放；公司端接上 GET /YMES/API/api/reports/equipment-mttr-summary/monthly，保留 DEV 假資料預覽，正式模式不可 fallback 到 fixtures。
- 有效月份查詢回 503，因正式復刻資料庫缺唯一 EQP Break Down / BreakDown 狀態設定；錯誤月份回 400。請先以可信 Oracle source 確認狀態設定與同步方式，並提供可正向查詢的同步條件；不要在正式復刻庫造測試資料或猜代碼。

### RT904／RT905 指標樹資料表

- 家用端已唯讀檢查 PostgreSQL 全部 schema：RT904 五張表與 RT905 的 tblEKBKPILog 均不存在；catalog 稽核結果記於兩份模組文件。未查業務列、未建表或改權限。
- 公司端仍需依各模組交接提供可信 Oracle source DDL／metadata；取得後家用端再按來源建立復刻空表，不以 DEV fixture 推測欄位。

### WP208 指定 Lot／Component 查詢來源補件（家用端 2026-12-01）

- [x] 已依本機 `D:\iMES\CSiMES` `main` `02df645b` 交付 `LoadLotBasisJoinState` Form／Service／Core SQL、JOIN 鍵、狀態／部分批／貨架條件、前綴查詢與無排序／分頁事實；Form 對 Status 4 的後續拒絕另列於 [WP208 規格](docs/modules/WIP/分批處理_元件.md#指定批查詢與宿主範圍2026-12-01)。
- [x] 已交付 ComponentState 與 InventoryNo Component 子查詢，以及 CarrierState／CarrierStateDetail 兩個拆批前阻擋查詢的參數、Core 表與時點；原生沒有 Locator 篩選。
- [x] 權限證據界線已記錄：Form 有控制項級 `ExeGroupControlPriv`；這段 Service/Core 查詢未見登入者 Lot／Area／Factory 行範圍，InventoryNo 來自宿主但未證實跨宿主授權契約。家用端不得由此推定通用 API 可安全開放，需由 YMES 身分／授權政策界定可讀範圍。未提供任何憑證或業務資料。

## 公司端 2026-12-01 WP602 包裝工單標籤補印

- [x] 已核對 `frmPacking_MOLine_LabelPrint`／Designer、`wsWIP`、`clsLot`：依工單或包裝號查詢 L1–L6、只允許已封箱列印；預設 `PrintContent` 沿用既有 LabelContent 並更新原 Log／新增補印 Log；`RePrintContent` 依現況重新產生內容並新增列印 Log／LabelPrintID。核心來源及 DEV 完成狀態見 [WP602 規格](docs/modules/WIP/包裝工單標籤補印_WP602.md)。
- [x] Vue DEV 假資料頁由 WP601 DEV 頁 WP602 按鈕開啟，模擬層級／標籤／印表機選取、未封箱阻擋、無舊快照補印阻擋及列印稽核；沒有原生 MenuItem，不新增到功能清冊選單。未呼叫實體列印、資料庫或 MES API。
- [ ] 桌機 Oracle 受保護 attachment/profile 不存在，未能以 PowerShell 5.1／ODP.NET 唯讀查 `TBLWIPLABELPRINTLOG_PKG`、`TBLWIPLABELREPRINTLOG_PKG` DDL／metadata；取得 profile 後補查 PK、欄位型別、LOB、索引及 LabelPrintID 關聯，提供可信 CREATE-only handoff。公司端未連 PostgreSQL、未做 API/schema。
- [x] WP602 已交付；接續完成 WP611「不良品入庫至 TipTop」，核對 WinForms／Designer、TipTop Create／Undo、MES EAI／Core，完成 Vue DEV 及規格／兩端 handoff。細節見 [WP611 規格](docs/modules/WIP/不良品入庫至TipTop_WP611.md)。

## 公司端 2026-12-01 WP611 不良品入庫至 TipTop

- [x] DEV fallback 新增 SCRAPSTOCKIN_TP 路由；模擬多 MO、ReferenceLotNo→LotState→MO、Source 0／1／2、整列 LotSerial、Inventory Type／Locator、TPERPProcessCost 與 ERP→MES／ERP Undo 結果。未呼叫 TipTop、MES EAI 或資料庫；清冊原生 MenuItem 身份仍維持「未掛入」。
- [x] 直接核對 frmInventory_ScrapStockIN_TP／Designer、TipTop CreateStockInData／UndoCreateStockInData、wsMES、clsWIP、clsINV。記錄 Source 跨表 BookingFlag、Core CloseLot 註解／可執行程式差異、交易 helper 原子性未確認及成功後空 MONo 刷新疑點。
- [x] WP611 開發交付時尚未取得三張 SCR inventory 表的 Oracle DDL；已於 2026-12-01 以 PowerShell 5.1／ODP.NET 唯讀補查。source DDL、metadata、CREATE-only 分別見 `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`、`database/reference/mestest_wip_wp626_wp627_wp628_metadata.txt`、`database/reference/mestest_wip_wp626_wp627_wp628_create.sql`。未讀業務列或執行 Oracle DDL／DML；公司端未連 PostgreSQL、未做正式 API/schema、未部署、未跑 build/test/browser。
- [x] WP611 已交付；下一項 WP612「工單退料至 TipTop ERP」已完成，細節見下方 WP612 交接。接續 WP615、WP617、WP618、WP624–WP628。

## 公司端 2026-12-01 WP612 工單退料至 TipTop ERP

- [x] 直接核對 `frmMOMaterialReturnERP_TP`／Designer、TipTop `CreateIssueReturnData`、`wsMES.LoadMOMaterialState/MOIssueReturn`、`clsOE.loadMOMaterialState/MOIssueReturn`；完成 DEV fallback 路由與工單用料雙 Grid、分組移動、全量退料、ERP/MES 成敗歷程。未呼叫 TipTop、MES EAI 或資料庫；清冊原生 MenuItem 身份仍為未掛入。
- [x] 規格記錄 ERP→MES 次序、Material State/log 寫入、ERP 欄位映射、隱藏欄位／不可見輸入及 Form 刷新行為；詳見 [WP612 規格](docs/modules/WIP/工單退料至TipTop_ERP_WP612.md)。
- [ ] `TBLOEMOMATERIALTOERPLOG` 缺可信 Oracle DDL／metadata；桌機 protected Oracle profile 不存在，未能以 PowerShell 5.1／ODP.NET 唯讀查詢，未猜 CREATE-only。正式端需補可信 schema、MES 交易原子性、單一退料數量及 ERP 成功／MES 失敗的取消或對帳補償設計。
- [x] WP612 公司端交付完成；下一項依清冊為 WP615「工單退料至 WorkFlow ERP」，已完成，細節見下方 WP615 交接。接續 WP617、WP618、WP624–WP628。

## 公司端 2026-12-01 WP615 工單退料至 WorkFlow ERP

- [x] 直接核對主 `frmMOMaterialReturnERP_WF`／Designer、重拋子 Form／Designer、WorkFlow `XMLAdapter`、`wsMES`、`wsINV`／`wsOE`、`clsOE`／`clsInventory`。完成 DEV fallback 雙模式頁，模擬可編輯 ReturnQty、MES Status=2 預扣、ERP 成功／失敗／逾時、MES 還原／確認異常、Status=3 原 XML 重拋票。未呼叫 ERP、MES EAI 或資料庫；原生清冊仍為未掛入 MenuItem。
- [x] 規格詳記 MOState 3|6、RAW／Locator、MOCTC／MOCTE WorkFlow 欄位、WF_MR_ 序號、Status 2／3／0／1、Type=2 重拋流程與 OPNo 摘要來源疑點；見 [WP615 規格](docs/modules/WIP/工單退料至WorkFlow_ERP_WP615.md)。
- [ ] `TBLOEMOMATERIALTOERPLOG`、`TBLERPReThrowTicket` 缺可信 Oracle DDL／metadata；桌機 protected Oracle profile 不存在，未能以 PowerShell 5.1／ODP.NET 唯讀查 MESTEST，未猜 CREATE-only。家用端需比 live schema，設計交易式狀態機／冪等、原 XML 的嚴格存取、timeout unknown outcome 與失敗補償。
- [x] WP615 公司端交付完成；下一項依清冊為 WP617「工單退料至 T100 ERP」，完成一項即正常 commit/push，再接續 WP618、WP624–WP628。

## 公司端 2026-12-01 WP617 工單退料至 T100 ERP

- [x] 直接核對 `frmMOMaterialReturnERP_T100`／Designer、T100 `IssueReturnDataCreate` request、`wsMES.LoadMOMaterialState/MOIssueReturn`、`clsOE.loadMOMaterialState/MOIssueReturn`。完成 DEV fallback 頁，提供 MO／單別／RAW／Locator、雙 Grid 分組移動、全量 Qty、T100 request 欄位預覽及 ERP／MES 成敗歷程；未呼叫 ERP、MES EAI 或資料庫，清冊原生 MenuItem 身份仍未掛入。
- [x] 規格記錄單別 `asft323`、`sfda_t`／`sfdc_t` 欄位映射、Core ReturnQty／State／log 寫入、無 ERP Undo 與失敗清畫面；詳見 [WP617 規格](docs/modules/WIP/工單退料至T100_ERP_WP617.md)。
- [ ] `TBLOEMOMATERIALTOERPLOG` 缺可信 Oracle DDL／metadata；桌機受保護 Oracle profile 不存在，未能以 PowerShell 5.1／ODP.NET 唯讀查 MESTEST，未猜 CREATE-only。家用端需核 live schema、MES 原子交易／affected rows、冪等，以及 T100 成功後 MES 失敗的取消／對帳流程。
- [x] WP617 公司端交付完成；WP618「不良品入庫至 T100 ERP」接續完成；下一項依清冊為 WP624，之後 WP625–WP628；完成一項即正常 commit/push 並接續。

## 公司端 2026-12-01 WP618 不良品入庫至 T100 ERP

- [x] 直接核對 `frmInventory_ScrapStockIN_T100`／Designer、T100 `ERP_Stock_IN`／`ERP_Stock_IN_Cancel`、C# `wsMES.LoadWIPInventory_SEMIbyMO_TP/ChkmesStockIn_Lot/updateINVBookingFlag/MOStockIn_Scrap_TP`、`clsWIP`／`clsINV`。Vue DEV 已完成多 MO、Reference Lot、掃描、雙 Grid、InventoryType=3／ERPInventoryNo、Locator、OrgLotNoToERP、T100／MES payload 和 ERP/MES 成敗／取消／timeout 對帳情境；涵蓋 Source 0／1／2 Lot Scrap／Component Scrap／FailBin。未呼叫外部 ERP／MES 或資料庫。
- [x] 規格列出直接寫表／查詢來源、BookingFlag finally 解鎖、MES list 缺 Source 而 Core 反查、CloseLot 註解與執行程式不一致、MES exception path 不取消 T100、helper transaction／affected rows 未證實。詳見 [WP618 規格](docs/modules/WIP/不良品入庫至T100_ERP_WP618.md)。
- [ ] 桌機與舊筆電 Oracle attachment 路徑均不存在；沒有 PowerShell 5.1＋ODP.NET 受保護 profile，未唯讀查 MESTEST metadata／DDL，未猜 CREATE-only。家用端需先取得可信 DDL 再核 live schema；公司端未連 PostgreSQL、未建 schema／migration、未實作 API。
- [x] WP618 公司端交付完成；下一項依清冊為 WP624「產品列印歷程查詢及補印」，之後 WP625–WP628；完成一項即正常 commit/push 並接續。

## 公司端 2026-12-01 WP624 產品列印歷程查詢及補印作業

- [x] 核對 `frmPRDPrtHisAndRePrt` inline Form／Designer、`frmLabelRePrint`、`wsWIP.LoadPrdPrintHistoryLog/LoadPrdRePrintHistoryLog/LoadLabelDataByLot/AddLabelRePrintLogByProduct`、`clsLot` 對應方法及 LabelContent snapshot；完成 DEV 頁原列印／補印查詢、條件、欄位、mapping、補印視窗及四種結果情境。未使用外部列印程式、MES Service 或資料庫。
- [x] 規格記錄 CustomerNo 條件被 Core 註解、無排序／分頁／筆數上限、ComponentNo 未進 mapping SQL、警告字串仍記 log、列印與 log 非原子、RePrintProgress 選列仍可能新增歷程等行為；詳見 [WP624 規格](docs/modules/WIP/產品列印歷程查詢及補印_WP624.md)。
- [ ] `TBLWIPLABELPRINTLOG`、`TBLWIPLABELREPRINTLOG` 及其他尚未交付的 mapping 缺可信 Oracle DDL／metadata；`TBLPRDLABELMAP` 已有 MESTEST 邏輯 DDL／CREATE-only，原始 dictionary 證據不足之項目沿本檔 PD108 共用待辦，不重交既有 DDL。桌機受保護 profile 不存在，本次未查 MESTEST、未猜 CREATE-only。公司端未連 PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [x] WP624 公司端交付完成；下一項依清冊 WP625「物料列印歷程查詢及補印」，再接 WP626、WP627、WP628；每項完成即正常 commit/push，持續至 WP 系列完成。

## 公司端 2026-12-01 WP625 物料列印歷程查詢及補印作業

- [x] 核對主 Form／inline Designer `frmMTLPrtHisAndRePrt`、補印 `frmMTLLabelRePrint`、`wsMTL`／`wsWIP`／`wsPRD` 及 `clsMTL`／`clsLot`／`clsWIP`。完成 DEV 兩種歷程、Material 條件、18 欄 Grid、補印 Form／目前 LabelValue 與成功／列印失敗／log 失敗互動；未呼叫外部印表程式、Service 或資料庫。
- [x] 規格記錄日期 request key 不匹配造成原查詢未套日期、MaterialLotNo SQL 缺左引號、補印從原 PrintLog 重載而 RePrintProgress ID 可能找不到、只接受「列印完成!」才寫 log、RePrintLog 新增前更新原 PrintLog 及 helper transaction 未證實；詳見 [WP625 規格](docs/modules/WIP/物料列印歷程查詢及補印_WP625.md)。
- [ ] `TBLMTLLABELPRINTLOG`／`TBLMTLLABELREPRINTLOG` DDL／metadata 缺可信來源；桌機 protected Oracle profile 不存在，未以 PowerShell 5.1＋ODP.NET 查 MESTEST／猜 CREATE-only。既有 `TBLMTLLABELMAP`／`TBLPRDLABELBASIS` DDL refs 見 MTL 規格。公司端未連 PostgreSQL、未做 API/schema、未 build／test／browser。
- [x] WP625 公司端交付完成；WP626「入庫至 TipTopICD ERP」亦已完成；下一項 WP627「不良品入庫至 TipTopICD ERP」，後續 WP628；依序完成並正常 commit/push。

## 公司端 2026-12-01 WP626 入庫至 TipTopICD ERP

- [x] 已核對 `frmInventory_FGDStockIN_TTICD`／Designer、TipTop `CreateStockInData`／Undo、`wsMES`、`clsWIP`／`clsINV`；完成 `/YMES/WIP/FgdStockInTipTopIcd` DEV 頁與[規格](docs/modules/WIP/入庫至TipTopICD_ERP_WP626.md)。
- [x] 記錄單別取得與 `btnGetStockInNo` 回傳值誤寫、MO／Lot 選擇、部分入庫限制、整批 BookingFlag、MES Core 寫入與 ERP 補償；Good Bin active Core 路徑缺落點，包裝批 ERP `SysQty` 與 MES `InInvNum` 差異需家用端核實。
- [x] 單頭／detail／component DDL 沿 WP605，inventory／WIP／Lot DDL 沿 WP201；WP626 開發交付時 Good Bin DDL 尚缺，已於 2026-12-01 唯讀補查 `TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE`。未讀業務列或執行 Oracle DDL／DML；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] WP626 公司端交付完成；WP627「不良品入庫至 TipTopICD ERP」亦已完成；下一項 WP628「取消入庫至 TipTopICD ERP」，每項完成後正常 commit/push。

## 公司端 2026-12-01 WP627 不良品入庫至 TipTopICD ERP

- [x] 已核對 TTICD 專用 Form／Designer、TipTop Create／Undo、`wsMES`、`clsWIP`／`clsINV`；完成 `/YMES/WIP/ScrapStockInTipTopIcd` DEV 頁與[規格](docs/modules/WIP/不良品入庫至TipTopICD_ERP_WP627.md)。
- [x] Source 0／1／2、LotSerial 全量、Reason／Component／FailBin、庫房類別、BookingFlag、MES ScrIn writes、TipTop 補償均已記錄；舊 Form 把 `getReferenceNo()` 回傳的 `success/fail` 寫入單號欄。
- [x] WP201／WP603／WP215 DDL refs 已有；WP627 開發交付時三張 SCR inventory 目的表 DDL 尚缺，已於 2026-12-01 唯讀補查並提供 source DDL／metadata／CREATE-only references。未讀業務列或執行 Oracle DDL／DML；未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] WP627 公司端交付完成；WP628 已接續完成並推送，WP FunctionKey 盤點沒有待復刻項目。

## 公司端 2026-12-01 WP628 取消入庫至 TipTopICD ERP

- [x] 核對 `frmInventory_FGDStockIN_TTICD_Cancel` Form／Designer、`wsINV` 查詢／狀態 Service、`clsInventory` 的 FGD／SCRIN cancel Core；完成 `/YMES/WIP/FgdStockInTipTopIcdCancel` DEV 頁與 [WP628 規格](docs/modules/WIP/取消入庫至TipTopICD_ERP_WP628.md)。良品／不良品共用 TipTop `UndoCreateStockInData`，再由 MES `INVType` 分流。
- [x] 記錄查詢未傳 `IsERP=true`、ERPNo 不足以證明 TipTopICD 來源、MOState=99 阻擋、`UpdINVInfo` 覆寫 `OrgState`、MES 回復失敗停在 `State=-2` 且沒有舊清單恢復入口等問題。DEV 的 source badge 是合成提示，正式來源須由可信資料判定。
- [x] WP628 開發交付時 `TBLINVFGDINBIN` DDL／metadata 尚缺，已於 2026-12-01 以 PowerShell 5.1／ODP.NET 唯讀補查 `TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE`，並交付 source DDL／metadata／CREATE-only。未讀業務列或執行 Oracle DDL／DML；公司端未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] WP FunctionKey 清冊已盤點；WP 系列公司端 DEV／規格及家用端交接均已完成，無下一個待復刻 WP 項目。正式 API/schema、資料庫交易及跨系統恢復由家用端 handoff 負責。

## 公司端 2026-12-01 WP ERP inventory Oracle metadata 補件

- [x] 連線資料沿用本次對話中使用者提供的 MESTEST 資訊；直接以 Windows PowerShell 5.1＋`D:\iMES\CSiMES\STD\MES_S_DLL\Oracle.ManagedDataAccess.dll` 唯讀連線。profile／attachment 未複製進 repo，沒有把密碼寫入檔案或輸出。
- [x] 只查 Oracle `ALL_TABLES`、`ALL_TAB_COLUMNS`、`ALL_CONSTRAINTS`、`ALL_INDEXES`、`ALL_TRIGGERS` 及 `DBMS_METADATA.GET_DDL`；確認 `MESTEST` 中 `TBLINVFGDINBIN`、`TBLWIPGOODBINSTATE`、`TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN` 存在並取得 DDL。未查業務列，未執行 Oracle DDL／DML或連 PostgreSQL。
- [x] Oracle source DDL、metadata、PostgreSQL CREATE-only handoff 分別在 `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`、`mestest_wip_wp626_wp627_wp628_metadata.txt`、`mestest_wip_wp626_wp627_wp628_create.sql`。五表均只有 PK index，未見 FK／trigger。
- [x] 已更新 WP611、WP618、WP619、WP621、WP622、WP623、WP626、WP627、WP628 模組規格與家用端待辦；ERP DDL 結構缺口解除，正式端仍須先核 live PostgreSQL schema／migration，GoodBin 的 `TBLSYSBIN` mapping 及 TipTopICD active 入庫行為仍待家用端核對。

## 2026-12-02 SYS SS403 家用盤點補件

- [ ] 家用端已以 PPK 只讀確認 `ymes` 全 schema 未見 `TBLERPTRANSACTIONLOG`、`TBLERPTRANSACTIONXMLLOG` 及其底線／大小寫別名 relation，repo reference／migration 也未見兩表 DDL；未讀交易或 XML 業務資料。請提供原生部署同版兩表 Oracle CREATE 與 dictionary（欄位型別、長度、BYTE／CHAR、nullable、default、PK／UK／FK、index、trigger），以及兩表 ID 唯一性和關聯、現存寫入者、XML 讀取角色、資料保留與大小限制。勿以 writer 欄位或合成資料推定結構；詳 [SS403 模組](docs/modules/SYS/外部系統整合交易紀錄_SS403.md)。

## 2026-12-02 SYS SS404 家用盤點補件

- [ ] 家用 PPK 唯讀 catalog 確認僅 `YMES.tblsyseventlog` 存在，`ymes_app` 無 SELECT；`TBLSYSERRORLOG`、`TBLMESAUTORUNLOG`、`TBLERPTRANSACTIONLOG` 的全 schema 同名／底線別名均未見。三張缺表的同版 Oracle DDL／完整 dictionary 已分別列入 SS402、AT102、SS403 待辦，請沿既有項目提供，不重索 EventLog。另請確認 SS404 各來源 Status／Result／ErrorType 分類與日期邊界、跨來源查詢角色和資料保留政策，詳 [SS404 模組](docs/modules/SYS/日誌總覽_SS404.md)。未讀取日誌、未更動遠端。

## 2026-12-02 EP301 載具分類來源 metadata 待補

- [ ] `TBLEQPCARRIERCATEGORY` 已有原生 Oracle DDL／PK 與已交 CREATE-only，不需重交。請以同版 Oracle 唯讀 dictionary 補 trigger 清單及定義（若無請提供零筆證據），各 VARCHAR2 欄位 CHAR_USED／CHAR_LENGTH／DATA_LENGTH 和來源字元集，確認與部署版相同；僅結構 metadata，不提供業務資料。家用端 0156 空表候選尚待審／隔離測試，詳 [EP301 模組](docs/modules/EQP/載具/載具分類資料.md)。

## 2026-12-02 SYS SS503 原生來源補件

- [ ] 家用端 PPK 只讀 catalog 已確認 `TBLSYSISSUECONTROLFORM` 在 YMES 全 schema 無同名／去底線別名 relation，repo 亦無可信 DDL；未讀取業務列。請提供部署同版 Oracle 原生 DDL 與 dictionary：完整欄位型別、長度及 BYTE／CHAR／字元集、nullable／default、PK／UK／FK、完整索引及 trigger（無者提供零筆證據）。請確認實際欄名是 `Control`、`ControlName` 或兩者，以及新增／整份替換／刪除跨多次服務呼叫的交易原子性、部分失敗處理和授權規則。資料未齊前不得猜建 schema。

## 2026-12-03 EP301 Function／資料範圍授權補件

- [ ] 家用端確認現有登入 cookie／`[Authorize]` 只證明登入，`/api/navigation/menu-tree` 的 repository 並未依登入者套群組權限，不能以 menu 顯示、Function seed 或 PostgreSQL 表 SELECT 充當 EP301 授權。2026-12-03 PPK 僅查 `ymes` catalog：`tblusrusergroup`、`tblusrgroupbasis` 已存在但 `ymes_app` 無 SELECT；`TBLUSRGroupPriv`／`TBLUSRGroupPrivControl`／`TBLUSRGroupPriv_Class` 全 schema 無同名或去底線別名 relation；未讀使用者、群組或其他業務列。
- [ ] 請提供部署同版 `LoadUserPriv`／`ChkUserSecurity` 等實際 Function 授權路徑的 Core／Service 或去識別 SQL，核對使用者→群組的 GroupType、AgentOf／代理有效日期、群組簽核狀態、`PrivType=0`／`PrivNo` 與 `TBLSYSFUNCTION.PrivOption` 的套用、無權限／多群組／管理員例外；確認 EP301（FunctionNo `CARRIER CATEGORY`）清單查詢是否需特定 Function 權限、可見範圍與 CRUD／簽核各自的權限及去識別合成測例。三張 GroupPriv 原生 DDL／dictionary 缺件已列 UR104，請沿原待辦提供，不重索 UserGroup 或已存在表 DDL；勿提供憑證及真實帳號或業務列。

## 2026-12-03 SYS SS509 網頁佈告欄公司端交付

- [ ] 家用端只讀確認 `ymes` 全 schema 無 `tblSYSBulletin` 大小寫／去底線等價 relation 或 type，repo database 只有 navigation seed 引用、未見可信原生 DDL；未讀業務列、不改庫。請提供同部署版 Oracle 原生 DDL 與完整 dictionary：欄位型別／長度／BYTE-CHAR、NULL／default、PK／UK／FK、全部 index／trigger、DataStamp 定義與 CreateDate 精度；同時確認 edit／硬刪／停用的 CAS、Pending 刪除、批次部分成功、簽核 placeholder `111` 替換、交易與失敗補償、公告有效期邊界及 server Function／data 權限契約。勿提供憑證或業務列，勿將 Caption＋CreateDate 推定為主鍵。

- [x] 核對 CSiMES／THEIL 同雜湊的 frmBulletin、frmBulletinDef inline Designer、wsSYS Service、clsSYSBulletin 與 clsBasis_UPD Core；完成 /YMES/SYS/Bulletin DEV 假資料清單、四狀態篩選、標題查詢、新增／未凍結編輯／刪除停用／簽核模擬。
- [x] 規格與來源風險寫入 docs/modules/SYS/網頁佈告欄_SS509.md；更新 MODULE_REPLICATION_SPEC_INDEX、MES_MENU_FUNCTION_INVENTORY、公司 handoff 與家用端 API/schema 待辦。
- [ ] 桌機受保護 Oracle attachment 不存在；未連 MESTEST或猜 CREATE。若日後 profile 安全可用，再唯讀補 tblSYSBulletin 原生 DDL／dictionary，不讀業務列。
- [ ] 下一個尚未復刻 FunctionKey 為 SS510 表單控制項設定；依清冊持續核對來源並完成 DEV 與交接。
- 公司端未連 PostgreSQL、未建立 schema／migration、未實作正式 API、未 SSH／部署；本次未執行 build、測試或瀏覽器驗證。

## 2026-12-03 SYS SS510 表單控制項設定公司端交付

- [ ] 家用端 2026-12-03 唯讀查正式 `ymes`／5432、system ID `7483802566828922547`：全 schema（含非系統 schema）`pg_class` 各類 relation 與 `pg_type` 中，`tblSYSFunctionControl` 同名／去底線等價名稱均無；無欄位／PK／owner／app 權限可核，未讀業務列或改庫，不涵蓋外部資料庫。請提供部署同版 Oracle 表 DDL／dictionary（欄位型別、長度 BYTE／CHAR、NULL／DEFAULT、PK／UK／FK、索引、trigger、字元集與唯一性），以及 `Upd`／`Edit` 的自然鍵歧義、`CollectionSQL` 批次交易／部分失敗與並發版本契約；不得由 DML 欄位清單推測建表。

- [x] 以專案 Compile 確認主來源 frmSYSFunctionControl.vb（inline Designer）；比較 CSiMES／THEIL 主 Form、wsSYS Service、clsSYSFunction Core，雜湊一致。dated 0523 copy 不在 project Compile，且來源雜湊不同。
- [x] 追查 LoadModule／LoadSystemFunction、SYSMenuItemSource 與 MainMenu.xml 路徑、Function 搜尋、DLL/Form control scan、Upd／Edit／Load Service/Core；確認 UpdateDBFlag=1 由 clsKit.ExeGroupControlPriv 套用群組 ControlName 授權。
- [x] 完成 /YMES/SYS/SystemFunctionControl DEV 合成 Module／Function、控制項清單、manifest scan 模擬、flag／description 修改、Save／Discard；更新 SS510 規格、SS510→SS511 接續索引與 handoff；修正 UR104 對 tblSYSFunctionControl relation 尚未確認的舊註記。
- [ ] Core 明確使用 tblSYSFunctionControl，但 repo 無可信 Oracle DDL／metadata，桌機受保護 Oracle attachment 不存在；未連 MESTEST或猜 CREATE。若 profile 安全可用，再唯讀補完整字典與限制。
- [ ] 家用端應先核 live schema，再做 SS510 server ACL、control manifest、參數化 batch API、群組權限 consumer 與稽核；公司端沒有連 PostgreSQL、實作正式 API／schema、migration 或部署。
- [ ] 本次完成靜態檢閱及 git diff --check；未執行 build／test/browser。下一項 SYS SS513「外部集成測試」。

## 2026-12-03 SYS SS511 數據封存公司端交付

- [x] 家用端 2026-12-03 PPK／SSH 唯讀核 `ymes`／5432、system ID `7483802566828922547`：全 schema（含非系統 schema）`pg_class` 各類 relation 與 `pg_type` 中，三張 `TBLSYSARCHIVEBASIS`／`TBLSYSARCHIVERELATION`／`TBLSYSARCHIVECONFIG` 的同名／去底線等價名稱均無；無欄位／PK／owner／`ymes_app` 權限可核。未讀業務列、未修改資料庫，不涵蓋其他資料庫；原生 DDL／metadata 與交易契約仍依下方待辦提供。

- [x] 核對 `D:\iMES\CSiMES\STD\MESWin\SYS\SS_DataArchive` 編譯 Form／Designer／Basis Def／Relation／Config Def、Standard／Customer Production `wsSYS` 與 Standard Core `clsSYSUserLog`；完成 `/YMES/SYS/DataArchive` 五分頁 Vue DEV 假資料及互動。
- [x] 規格、來源行為、Service/Core table/API、危險操作、密碼編碼差異及家用端 handoff 已寫入 [SS511 模組](docs/modules/SYS/數據封存_SS511.md)，並更新 Function／spec catalog 與本交接檔。
- [ ] `TBLSYSARCHIVEBASIS`、`TBLSYSARCHIVERELATION`、`TBLSYSARCHIVECONFIG` 沒有 repo 原生 DDL／metadata；公司桌機受保護 Oracle attachment 不存在，未連 MESTEST／未猜 CREATE。取得 profile 後只讀補 Oracle dictionary，僅交付可信 DDL／CREATE-only。
- [ ] 家用端先唯讀核 YMES catalog／migrations／權限，再依同版 Oracle DDL 決定是否需要 schema；設計不回傳目的端密碼的設定 API、可信 identifier allowlist、跨 DB 封存 job、逐日取消／重試／部分失敗及受控 schema compare。不得照搬舊 Core SQL 字串組合或可逆 Base64 密碼儲存。
- [ ] SS511 的封存、刪除、DB schema correct 在 DEV 都是合成演示；未連 PostgreSQL、未做正式 API/schema／migration、未執行 DDL、未 SSH／部署。靜態 review 與 `git diff --check` 後，下一項依清冊 SS513「外部集成測試」。

## 2026-12-03 SYS SS512 BASE64 密碼編解譯公司端交付

- [x] 核對 CSiMES／THEIL 同 SHA 的單檔 `frmPasswordEncode_Base64`／inline Designer；Encoder／Decoder 都是 UTF-8 Base64 本機程式，沒有 active Service／Core／資料庫呼叫。
- [x] 完成 `/YMES/SYS/PasswordEncodeBase64` DEV 雙向轉換、空值／格式錯誤處理、文字全選、Enter 焦點移動、清除輸入及返回時清空；明示 Base64 可逆且不會傳輸或保存輸入。
- [x] 新增 [SS512 規格](docs/modules/SYS/BASE64密碼編解譯_SS512.md)，更新選單／規格索引與兩端 handoff。沒有 DDL／schema／migration／正式 API 工作。
- [ ] 未執行 build／test/browser。靜態檢閱後依清冊下一項 SYS SS513「外部集成測試」。

## 2026-12-03 SYS SS513 外部集成測試公司端交付
- [x] 以 PowerShell 5.1 直接比對 CSiMES／THEIL `frmIntegratedTesting`、API List、Def、UserControl、`modTestFunction`、`wsSYS`、`clsSYSIntegrated`、`COM_ERP.clsERP`：對應 Standard source 同 SHA。追出 Receiver／Initiator、設定 CRUD、批次 initial SQL → 外部 Web Service → 可選 Lot Reverse → recovery SQL；Initial／Recovery 會拆分號逐句執行，屬高風險 side effect。
- [x] 完成 `/YMES/SYS/IntegratedTesting` DEV：外部系統卡片、接收／發起兩方向、API CRUD／Copy、測試結果、批次順序／取消、progress、summary、response-time 圖及 ExecuteUndo 訊息；所有內容是頁面記憶體假資料，不呼叫外部 URL、SOAP、wsSYS／wsWIP、COM_ERP、SQL 或 DB。更新 [SS513 規格](docs/modules/SYS/外部集成測試_SS513.md)、選單清冊、規格索引與兩端交接。
- [ ] `tblSYSIntegratedTesting`、ERP setting 同版可信 Oracle DDL／metadata 缺件，桌機受保護 Oracle profile 不存在；未查 MESTEST、未猜 CREATE。家用端須核部署 schema、自然鍵／欄型／nullable／index／trigger，並以參數化、server-side allowlist 重做管理端點；不可讓 browser 提交可執行 SQL／任意 URL／SOAP 請求。
- [x] 公司端未連 PostgreSQL、未實作正式 API/schema／migration／部署；靜態檢閱與 `git diff --check`，未執行 build／test/browser。下一項 SYS SS601「監控節點設定」。

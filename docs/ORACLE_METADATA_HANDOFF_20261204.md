# MESTEST Oracle 結構交付去重索引（2026-12-04）

## 保養／報工／指標共用表補查（2026-12-04）

- [MESTEST 保養／報工／指標結構目錄](../database/reference/mestest_officepc_20261204_pm/README.md)包含以下 20 表，取得 TABLE DDL 與字典；`TBLEKBKPILOG` 無可見 index，其餘各 1 個並取得 INDEX DDL，均無可見 trigger／FK。20 表另計，不含於原始 142 表；實際部署版、ERP／Job 連線及 SQL 設定執行授權仍須核。
- 備品／保養：[TBLPMSUBSTITUTIONVENDOR](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONVENDOR_metadata.json)、[TBLPMSUBSTITUTIONVENCONTACTOR](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONVENCONTACTOR_metadata.json)、[TBLPMSUBSTITUTIONTYPE](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONTYPE_metadata.json)、[TBLPMSUBSTITUTIONBASIS](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONBASIS_metadata.json)、[TBLPMJOBTYPEBASIS](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMJOBTYPEBASIS_metadata.json)、[TBLPMMAINTENANCETYPEBASIS](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMMAINTENANCETYPEBASIS_metadata.json)、[TBLPMMAINTENANCEITEMBASIS](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMMAINTENANCEITEMBASIS_metadata.json)、[TBLPMTOOLUSEDDETAIL](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMTOOLUSEDDETAIL_metadata.json)、[TBLPMSUBSTITUTIONUSEDDETAIL](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSUBSTITUTIONUSEDDETAIL_metadata.json)、[TBLPMSOPDETAIL](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLPMSOPDETAIL_metadata.json)。
- 報工：[TBLERPWORKRPT_DETAIL_EAI](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLERPWORKRPT_DETAIL_EAI_metadata.json)、[TBLERPWORKRPT_DETAIL_E10ICD](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLERPWORKRPT_DETAIL_E10ICD_metadata.json)。
- 指標樹：[TBLEKBBASIS](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBBASIS_metadata.json)、[TBLEKBDETAIL](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBDETAIL_metadata.json)、[TBLEKBKPIDETAIL](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBKPIDETAIL_metadata.json)、[TBLEKBLIMITEDETAIL](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBLIMITEDETAIL_metadata.json)、[TBLEKBREPORTMARKETINDEX](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBREPORTMARKETINDEX_metadata.json)、[TBLEKBKPILOG](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLEKBKPILOG_metadata.json)。
- 系統參數 SQL 設定：[TBLSYSMESPARAMETERSQLCMD](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLSYSMESPARAMETERSQLCMD_metadata.json)、[TBLSYSMESPARAMETERSQLCMDMAP](../database/reference/mestest_officepc_20261204_pm/oracle_MESTEST_TBLSYSMESPARAMETERSQLCMDMAP_metadata.json)。


## 多模組共用表追加補查（2026-12-04）

- 下列 15 表另取得 MESTEST 原生 TABLE／INDEX DDL 與字典；`TBLWIPCONT_QCITEM` 有 2 個可見 index，其餘各 1 個，均無可見 trigger／FK。此批與下方第一批 24 表共用目錄，均未納入原始 142 表；MESTEST 快照不證明部署版、報表／ERP 連線及條件分支一致。
- SPC／品檢：[TBLWIPCONT_QCITEM](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_QCITEM_metadata.json)、[TBLWIPCONT_SAMPLECOMPONENT](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_SAMPLECOMPONENT_metadata.json)、[TBLWIPCONT_DEFECTCODE](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_DEFECTCODE_metadata.json)、[TBLSPCIQCFORMCOMPONENT](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIQCFORMCOMPONENT_metadata.json)、[TBLSPCIQCFORMCOMPQCITEMMAP](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIQCFORMCOMPQCITEMMAP_metadata.json)、[TBLSPCIQCCOMPONENT](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIQCCOMPONENT_metadata.json)、[TBLSPCIPQCFORMQCITEMMAP](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSPCIPQCFORMQCITEMMAP_metadata.json)。
- 設備／系統：[TBLEMSVIOLATESTATUSCHANGE](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLEMSVIOLATESTATUSCHANGE_metadata.json)、[TBLEMSVIOLATESTATUSLOG](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLEMSVIOLATESTATUSLOG_metadata.json)、[TBLSYSFLOWNODEXML_CLOB](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSYSFLOWNODEXML_CLOB_metadata.json)。
- 報表／報工：[TBLRPTREPORTMAP_TARGET](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTREPORTMAP_TARGET_metadata.json)、[TBLRPTREPORTMAP_METHOD](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTREPORTMAP_METHOD_metadata.json)、[TBLERPWORKRPT_SUMMARY](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLERPWORKRPT_SUMMARY_metadata.json)、[TBLERPWORKRPT_EQPSUMMARY](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLERPWORKRPT_EQPSUMMARY_metadata.json)、[TBLERPWORKRPT_DETAIL](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLERPWORKRPT_DETAIL_metadata.json)。


## 多模組共用表第一批補查（2026-12-04）

- [MESTEST 多模組結構目錄](../database/reference/mestest_officepc_20261204_misc/README.md)取得以下 24 表 TABLE DDL 及字典；`TBLWIPCONT_ACCESSORY`／`TBLWIPCONT_EMPLOYEE_MULTIUSER` 各 2 個可見 index，`TBLRPTCATCHTABLE`／`TBLRPTCATCHTABLERELATION` 無可見 index，其餘各 1 個；可見 index DDL 全取得，無可見 trigger／FK。快照不證明實際部署版、Report DB／ERP 連線同源，來源差異與業務契約仍須核實。這 24 表另計，不含於原始 142 表。
- 系統／配件：[TBL_PSYSMAPSYMBOLMAPPING](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBL_PSYSMAPSYMBOLMAPPING_metadata.json)、[TBLSYSMESSAGEQUEUEBASIS](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLSYSMESSAGEQUEUEBASIS_metadata.json)、[TBLEMSACCVIOLATESTATUSLOG](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLEMSACCVIOLATESTATUSLOG_metadata.json)、[TBLWIPCONT_ACCESSORY](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_ACCESSORY_metadata.json)、[TBLWIPCONT_EMPLOYEE_MULTIUSER](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPCONT_EMPLOYEE_MULTIUSER_metadata.json)。
- 庫房／庫存調整：[TBLINVINVENTORYPROPERTY](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVINVENTORYPROPERTY_metadata.json)、[TBLINVMATERIALADJUSTBASIS](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVMATERIALADJUSTBASIS_metadata.json)、[TBLINVMATERIALADJUSTDETAIL](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVMATERIALADJUSTDETAIL_metadata.json)、[TBLINVMATERIALADJUSTCOMPONENT](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVMATERIALADJUSTCOMPONENT_metadata.json)、[TBLINVSTOCKERDETAIL](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLINVSTOCKERDETAIL_metadata.json)。
- 報表／訂閱：[TBLRPTSUBSCRIPTION](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTION_metadata.json)、[TBLRPTSUBSCRIPTIONCOND](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTIONCOND_metadata.json)、[TBLRPTSUBSCRIPTIONPERIOD](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTSUBSCRIPTIONPERIOD_metadata.json)、[TBLRPTCATCHTABLE](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTCATCHTABLE_metadata.json)、[TBLRPTCATCHTABLERELATION](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTCATCHTABLERELATION_metadata.json)、[TBLRPTCATCHTABLEXML_CLOB](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLRPTCATCHTABLEXML_CLOB_metadata.json)。
- 盤點／備品／疊圖：[TBLWIPINVCOUNTSTATE](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTSTATE_metadata.json)、[TBLWIPINVCOUNTDETAIL](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTDETAIL_metadata.json)、[TBLWIPINVCOUNTDETAIL_MTL](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTDETAIL_MTL_metadata.json)、[TBLWIPINVCOUNTDETAIL_PRD](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLWIPINVCOUNTDETAIL_PRD_metadata.json)、[TBLPMSUBSTITUTIONVENDORMAP](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLPMSUBSTITUTIONVENDORMAP_metadata.json)、[TBLPMSUBSTITUTIONGROUPBASIS](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLPMSUBSTITUTIONGROUPBASIS_metadata.json)、[TBLPMSUBSTITUTIONGROUPDETAIL](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBLPMSUBSTITUTIONGROUPDETAIL_metadata.json)、[TBL_BSYSMAPTPLDETAIL_AOI](../database/reference/mestest_officepc_20261204_misc/oracle_MESTEST_TBL_BSYSMAPTPLDETAIL_AOI_metadata.json)。


## 後續補件與新查核

- MESTEST 補查的晶圓匯出／WPP03／簽核／OQC 13 表見 [結構參考目錄](../database/reference/mestest_officepc_20261204_wip/README.md)：TABLE DDL 與字典均已取得，12 表各一個可見 index 並取得 INDEX DDL，`TBLWIPEQPSETUPACCESSORY` 可見 index 零筆，均無可見 trigger／FK。逐表名稱與連結見公司端待辦；13 表另計，不含於下方原始 142 表。表名有 CP Setup、Wafer Export、IU102 或 SC106 的 Core SQL 證據；WPI05／PDI03 專用原始碼及部署版本仍須確認，不將 CP 消費路徑等同其部署版。

- [TBL_CPWIPWAFERMAP](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPWIPWAFERMAP_metadata.json) 與 [TBL_CPWIPWAFERPARAMETER](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPWIPWAFERPARAMETER_metadata.json) 亦取得 MESTEST 原生 TABLE／INDEX DDL 及字典，各 1 可見 index、無可見 trigger／FK；來源名稱已依 RTP02 Form／Service／Core 核對，實際部署版本與連線仍待核。兩表另計，不含於下方原始 142 表。
- 新補查 MESTEST 下列十表的原生 TABLE／INDEX DDL 與欄位、約束、索引、trigger、來源字元集字典；每表各一個可見 index、無可見 trigger／FK：[TBLSPCATTCHARTLIMIT](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTCHARTLIMIT_metadata.json)、[TBLSPCATTDETAILLOGCOMPONENT](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTDETAILLOGCOMPONENT_metadata.json)、[TBLSPCATTDETAILLOGSECTION](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTDETAILLOGSECTION_metadata.json)、[TBLSPCATTVIOLATIONCONTENT](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCATTVIOLATIONCONTENT_metadata.json)、[TBLSPCLIMIT](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCLIMIT_metadata.json)、[TBLSYSCALENDAR](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSYSCALENDAR_metadata.json)、[TBL_CPSYSBIN](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPSYSBIN_metadata.json)、[TBLISUISSUEJOBMAP](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLISUISSUEJOBMAP_metadata.json)、[TBLISUISSUEJOBMAPDETAIL](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLISUISSUEJOBMAPDETAIL_metadata.json)、[TBLSPCMONTHRPTCODE](../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBLSPCMONTHRPTCODE_metadata.json)。十表另計，不含於下方原始 142 表；來源部署版與使用連線仍須確認，不重取同一快照。SC213 共用 `TBLSPCXLSFILE` 已由原始 142 表交付，不重索。

- 新補查 [TBL_FTOPCONTROLRULE](../database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBL_FTOPCONTROLRULE_metadata.json)、[TBL_FTDEFAULTRULEBASIS](../database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBL_FTDEFAULTRULEBASIS_metadata.json)、[TBLPRDACCESSORYRELEASELOG](../database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBLPRDACCESSORYRELEASELOG_metadata.json)、[TBLPRDEQUIPMENTRELEASELOG](../database/reference/mestest_officepc_20261204_ft/oracle_MESTEST_TBLPRDEQUIPMENTRELEASELOG_metadata.json) 的 MESTEST TABLE DDL 與字典。FT 兩表各一個可見 index 且取得 INDEX DDL，兩個 PRD log 表可見 index 零筆；四表可見 trigger／FK 零筆。名稱與本機 FT DLL 證據見 [OPI01](modules/OP/集成電路測試法則設定.md) 和 [PDI01](modules/PRD/產品設備限制維護_PDI01.md)；部署版本與實際連線是否同源仍待核。這四表另計，未納入下方原始 142 表數量。
- GitHub `9e7daaa2` 已交付 [後續補件目錄](../database/reference/mestest_officepc_20261204_supplement/README.md)：其中 [TBLEMSEQPCAPMAPPING](../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEMSEQPCAPMAPPING_metadata.json) 與 [TBLWIPCONT_LOTRECORD](../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPCONT_LOTRECORD_metadata.json) 的 TABLE DDL 已取得；另有 24 表既有 DDL 的補充字典及 19 表的 34 份限定範圍快照。後者的空缺欄位不表示已查，RT406 使用的 Report DB 與 MESTEST 是否同源仍待核。
- 新補查 [TBL_CPDEFAULTRULEBASIS](../database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBL_CPDEFAULTRULEBASIS_metadata.json)、[TBL_CPOPCONTROLRULE](../database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBL_CPOPCONTROLRULE_metadata.json)、[TBLPRDACCESSORYRELEASE](../database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBLPRDACCESSORYRELEASE_metadata.json) 的 MESTEST TABLE／INDEX DDL 與字典。前兩表由 CP Form／Service／Core 直接證實；配件表由 CP 消費路徑及 FT Core DLL SQL 字串證實名稱，PDI01 部署同版仍待確認。這三表另計，未納入下方原始 142 表數量。

依 GitHub `248e4a9` 交付的 147 個 metadata JSON 核對。此索引的「已取得」限指定 owner `MESTEST`、當時帳號可見範圍及本次查詢；不代表實際部署版一致、正式 PostgreSQL 已建表，亦不代表交易、權限或功能已完成。原始資料與判讀限制見 [交付說明](../database/reference/mestest_officepc_20261204/README.md)。

公司端請先依此索引查表：下列 142 表的 TABLE DDL 已取得，歷史待辦若仍寫同表 DDL 缺失，只需處理尚未完成的版本、metadata 差異及功能／交易／權限查核，不重複提供同一快照。舊任務及未核實的其他名稱全部保留。

## TABLE DDL 已取得：142 表

下表數字僅為可見範圍內的 index／trigger 筆數；逐欄型別、BYTE／CHAR、NULL、default、PK、完整約束／索引／trigger 查詢狀態和原始 DDL 請開啟各連結。這批成功表的 index DDL 均與當時可見 index 數量相符；沒有可見 index 不等於其他 owner／部署版沒有。

| 來源表（MESTEST） | 可見 index | 可見 trigger |
| --- | ---: | ---: |
| [TBL_CPOPCONTROLRULECONDITION](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPOPCONTROLRULECONDITION_metadata.json) | 1 | 0 |
| [TBL_CPWIPWAFERBINDEFINE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINDEFINE_metadata.json) | 1 | 0 |
| [TBL_CPWIPWAFERBINSUMMARY](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json) | 1 | 0 |
| [TBL_FTOPCONTROLRULECONDITION](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_FTOPCONTROLRULECONDITION_metadata.json) | 1 | 0 |
| [TBL_PWIPWAFERBIN_EXT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_PWIPWAFERBIN_EXT_metadata.json) | 1 | 0 |
| [TBLEMSACCESSORYREASONS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLEMSACCESSORYREASONS_metadata.json) | 1 | 0 |
| [TBLEMSACCESSORYREPAIR](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLEMSACCESSORYREPAIR_metadata.json) | 1 | 0 |
| [TBLEMSACCVIOLATESTATUSCHANGE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLEMSACCVIOLATESTATUSCHANGE_metadata.json) | 1 | 0 |
| [TBLERPRETHROWTICKET](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLERPRETHROWTICKET_metadata.json) | 1 | 0 |
| [TBLERPTRANSACTIONLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLERPTRANSACTIONLOG_metadata.json) | 2 | 0 |
| [TBLERPTRANSACTIONXMLLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLERPTRANSACTIONXMLLOG_metadata.json) | 1 | 0 |
| [TBLIEWALERTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTBASIS_metadata.json) | 1 | 0 |
| [TBLIEWALERTCONDITION](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTCONDITION_metadata.json) | 1 | 0 |
| [TBLIEWALERTEVENTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTEVENTBASIS_metadata.json) | 1 | 0 |
| [TBLIEWALERTEVENTLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTEVENTLOG_metadata.json) | 0 | 0 |
| [TBLIEWALERTRECIPIENTS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTRECIPIENTS_metadata.json) | 1 | 0 |
| [TBLIEWAUTORUNDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNDETAIL_metadata.json) | 0 | 0 |
| [TBLIEWAUTORUNLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNLOG_metadata.json) | 0 | 0 |
| [TBLIEWAUTORUNSTATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNSTATE_metadata.json) | 1 | 0 |
| [TBLIEWDEFAULTEVENTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWDEFAULTEVENTBASIS_metadata.json) | 1 | 0 |
| [TBLINVMATERIALINBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALINBASIS_metadata.json) | 1 | 0 |
| [TBLINVMATERIALINDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALINDETAIL_metadata.json) | 1 | 0 |
| [TBLINVMATERIALOUTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALOUTBASIS_metadata.json) | 1 | 0 |
| [TBLINVMATERIALOUTCOMPONENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALOUTCOMPONENT_metadata.json) | 1 | 0 |
| [TBLINVMATERIALOUTDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALOUTDETAIL_metadata.json) | 1 | 0 |
| [TBLINVMATERIALWIPRETURNBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALWIPRETURNBASIS_metadata.json) | 1 | 0 |
| [TBLINVMATERIALWIPRETURNDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMATERIALWIPRETURNDETAIL_metadata.json) | 1 | 0 |
| [TBLINVMTLWIPRETURNCOMP](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVMTLWIPRETURNCOMP_metadata.json) | 1 | 0 |
| [TBLINVPREORDERBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVPREORDERBASIS_metadata.json) | 1 | 0 |
| [TBLINVPREORDERDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVPREORDERDETAIL_metadata.json) | 1 | 0 |
| [TBLINVRAWINVENTORY](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVRAWINVENTORY_metadata.json) | 1 | 0 |
| [TBLINVRAWINVENTORYCOMPONENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVRAWINVENTORYCOMPONENT_metadata.json) | 1 | 0 |
| [TBLINVRAWINVENTORYLOC](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVRAWINVENTORYLOC_metadata.json) | 1 | 0 |
| [TBLINVTEMP_COMPONENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVTEMP_COMPONENT_metadata.json) | 1 | 0 |
| [TBLINVWIP_RAW_COMPONENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVWIP_RAW_COMPONENT_metadata.json) | 1 | 0 |
| [TBLINVWIPINVENTORY_SEMILOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLINVWIPINVENTORY_SEMILOG_metadata.json) | 1 | 0 |
| [TBLISUISSUEGROUPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEGROUPBASIS_metadata.json) | 1 | 0 |
| [TBLISUISSUEJOBDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBDETAIL_metadata.json) | 1 | 0 |
| [TBLISUISSUEJOBLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBLOG_metadata.json) | 1 | 0 |
| [TBLISUISSUEJOBLOGDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBLOGDETAIL_metadata.json) | 1 | 0 |
| [TBLISUISSUEJOBSTATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBSTATE_metadata.json) | 1 | 0 |
| [TBLISUISSUEJOBSTATEDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLISUISSUEJOBSTATEDETAIL_metadata.json) | 1 | 0 |
| [TBLMESAUTORUNJOB](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMESAUTORUNJOB_metadata.json) | 1 | 0 |
| [TBLMESAUTORUNLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMESAUTORUNLOG_metadata.json) | 1 | 0 |
| [TBLMESAUTORUNQUEUE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMESAUTORUNQUEUE_metadata.json) | 1 | 0 |
| [TBLMTLLABELPRINTLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMTLLABELPRINTLOG_metadata.json) | 1 | 0 |
| [TBLMTLLABELREPRINTLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLMTLLABELREPRINTLOG_metadata.json) | 1 | 0 |
| [TBLOEMOMATERIALINBASIS_ERP](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOMATERIALINBASIS_ERP_metadata.json) | 2 | 0 |
| [TBLOEMOMATERIALTOERPLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOMATERIALTOERPLOG_metadata.json) | 0 | 0 |
| [TBLPMBREAKDOWNBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMBREAKDOWNBASIS_metadata.json) | 1 | 0 |
| [TBLPMEQPBREAKDOWNLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNLOG_metadata.json) | 0 | 0 |
| [TBLPMEQPBREAKDOWNLOGDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNLOGDETAIL_metadata.json) | 0 | 0 |
| [TBLPMEQPBREAKDOWNSTATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNSTATE_metadata.json) | 1 | 0 |
| [TBLPMEQPBREAKDOWNSTATEDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPBREAKDOWNSTATEDETAIL_metadata.json) | 1 | 0 |
| [TBLPMEQPMAINTENANCEPLAN](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPMAINTENANCEPLAN_metadata.json) | 1 | 0 |
| [TBLPMEQPMAINTENANCEPLANLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPMAINTENANCEPLANLOG_metadata.json) | 1 | 0 |
| [TBLPMEQPREPAIRLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPREPAIRLOG_metadata.json) | 0 | 0 |
| [TBLPMEQPREPAIRLOGDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPREPAIRLOGDETAIL_metadata.json) | 0 | 0 |
| [TBLPMEQPTYPEBREAKDOWNMAP](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPTYPEBREAKDOWNMAP_metadata.json) | 1 | 0 |
| [TBLPMEQPTYPESOPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQPTYPESOPBASIS_metadata.json) | 1 | 0 |
| [TBLPMEQUIPMENTSTATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMEQUIPMENTSTATE_metadata.json) | 1 | 0 |
| [TBLPMFREQUENCYBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMFREQUENCYBASIS_metadata.json) | 1 | 0 |
| [TBLPMREPAIRBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMREPAIRBASIS_metadata.json) | 1 | 0 |
| [TBLPMSOPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMSOPBASIS_metadata.json) | 1 | 0 |
| [TBLPMWOBASIS_HIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWOBASIS_HIS_metadata.json) | 1 | 0 |
| [TBLPMWOBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWOBASIS_metadata.json) | 1 | 0 |
| [TBLPMWODETAIL_HIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWODETAIL_HIS_metadata.json) | 1 | 0 |
| [TBLPMWODETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPMWODETAIL_metadata.json) | 1 | 0 |
| [TBLPRDEQUIPMENTRELEASE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLPRDEQUIPMENTRELEASE_metadata.json) | 1 | 0 |
| [TBLRPTBILLBOARDOPSTATECONFIG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTBILLBOARDOPSTATECONFIG_metadata.json) | 0 | 0 |
| [TBLRPTBILLBOARDOPSTATECONTENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTBILLBOARDOPSTATECONTENT_metadata.json) | 0 | 0 |
| [TBLRPTEQPOEELOT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTEQPOEELOT_metadata.json) | 1 | 0 |
| [TBLRPTEQPOEESUMMARY](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTEQPOEESUMMARY_metadata.json) | 1 | 0 |
| [TBLRPTMESCHARTSETTING](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTMESCHARTSETTING_metadata.json) | 1 | 0 |
| [TBLRPTREPORT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORT_metadata.json) | 1 | 1 |
| [TBLRPTREPORTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTBASIS_metadata.json) | 1 | 0 |
| [TBLRPTREPORTGROUPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTGROUPBASIS_metadata.json) | 1 | 0 |
| [TBLRPTREPORTMAP](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTMAP_metadata.json) | 1 | 0 |
| [TBLRPTREPORTPRINCIPLE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTPRINCIPLE_metadata.json) | 1 | 0 |
| [TBLRPTREPORTQUERYLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTREPORTQUERYLOG_metadata.json) | 1 | 0 |
| [TBLRPTSCRIPTCONDITION](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTSCRIPTCONDITION_metadata.json) | 1 | 0 |
| [TBLRPTTABLECONDITION](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTTABLECONDITION_metadata.json) | 1 | 0 |
| [TBLRPTTIMESTEPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTTIMESTEPBASIS_metadata.json) | 1 | 0 |
| [TBLRPTVISIBLEFIELD](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLRPTVISIBLEFIELD_metadata.json) | 1 | 0 |
| [TBLSPCFQCFORM](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCFQCFORM_metadata.json) | 1 | 0 |
| [TBLSPCINCOMINGQCFORM](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCINCOMINGQCFORM_metadata.json) | 1 | 0 |
| [TBLSPCUSERFACTORVALUE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCUSERFACTORVALUE_metadata.json) | 1 | 0 |
| [TBLSPCXLSFILE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSPCXLSFILE_metadata.json) | 1 | 0 |
| [TBLSYSARCHIVEBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSARCHIVEBASIS_metadata.json) | 1 | 0 |
| [TBLSYSARCHIVECONFIG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSARCHIVECONFIG_metadata.json) | 1 | 0 |
| [TBLSYSARCHIVERELATION](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSARCHIVERELATION_metadata.json) | 1 | 0 |
| [TBLSYSBULLETIN](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSBULLETIN_metadata.json) | 1 | 0 |
| [TBLSYSERRORLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSERRORLOG_metadata.json) | 1 | 0 |
| [TBLSYSFORMDESC](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSFORMDESC_metadata.json) | 1 | 0 |
| [TBLSYSFUNCTIONCONTROL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSFUNCTIONCONTROL_metadata.json) | 1 | 0 |
| [TBLSYSINTEGRATEDTESTING](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSINTEGRATEDTESTING_metadata.json) | 1 | 0 |
| [TBLSYSISSUECONTROLFORM](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSISSUECONTROLFORM_metadata.json) | 1 | 0 |
| [TBLSYSMENUITEM_DISABLE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMENUITEM_DISABLE_metadata.json) | 1 | 0 |
| [TBLSYSMONITORBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORBASIS_metadata.json) | 1 | 0 |
| [TBLSYSMONITORERRORBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORERRORBASIS_metadata.json) | 1 | 0 |
| [TBLSYSMONITORFILE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORFILE_metadata.json) | 1 | 0 |
| [TBLSYSMONITORINTERFACE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORINTERFACE_metadata.json) | 1 | 0 |
| [TBLSYSMONITORLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORLOG_metadata.json) | 1 | 0 |
| [TBLSYSMONITORNODEBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODEBASIS_metadata.json) | 1 | 0 |
| [TBLSYSMONITORNODEDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODEDETAIL_metadata.json) | 1 | 0 |
| [TBLSYSMONITORNODELOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODELOG_metadata.json) | 1 | 0 |
| [TBLSYSMOPROPERTYBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMOPROPERTYBASIS_metadata.json) | 1 | 0 |
| [TBLSYSOBJECTFILE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSOBJECTFILE_metadata.json) | 1 | 0 |
| [TBLSYSPHASEBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSPHASEBASIS_metadata.json) | 1 | 0 |
| [TBLSYSROPROPERTYBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSROPROPERTYBASIS_metadata.json) | 1 | 0 |
| [TBLSYSSERIALCONFIG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSSERIALCONFIG_metadata.json) | 1 | 0 |
| [TBLSYSTABLEDESC](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSTABLEDESC_metadata.json) | 1 | 0 |
| [TBLSYSTABLEMAP](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSTABLEMAP_metadata.json) | 1 | 0 |
| [TBLSYSVALUELIST](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSVALUELIST_metadata.json) | 1 | 0 |
| [TBLUSRGROUPPRIV_CLASS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIV_CLASS_metadata.json) | 1 | 0 |
| [TBLUSRGROUPPRIV](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIV_metadata.json) | 1 | 0 |
| [TBLUSRGROUPPRIVCONTROL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIVCONTROL_metadata.json) | 1 | 0 |
| [TBLUSROPERATORLOGINEXCEP](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSROPERATORLOGINEXCEP_metadata.json) | 1 | 0 |
| [TBLUSRSHIFTEXCEPTIONTIME](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRSHIFTEXCEPTIONTIME_metadata.json) | 1 | 0 |
| [TBLUSRWORKTIME](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRWORKTIME_metadata.json) | 1 | 0 |
| [TBLUSRWORKTIMETEMPLATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRWORKTIMETEMPLATE_metadata.json) | 1 | 0 |
| [TBLWIPCONT_MATERIALLOTCOMP](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPCONT_MATERIALLOTCOMP_metadata.json) | 1 | 0 |
| [TBLWIPCONT_RESOURCE_SHARE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPCONT_RESOURCE_SHARE_metadata.json) | 1 | 0 |
| [TBLWIPEQPSETUPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPEQPSETUPBASIS_metadata.json) | 1 | 0 |
| [TBLWIPLABELPRINTLOG_PKG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPLABELPRINTLOG_PKG_metadata.json) | 1 | 0 |
| [TBLWIPLABELREPRINTLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPLABELREPRINTLOG_metadata.json) | 1 | 0 |
| [TBLWIPLABELREPRINTLOG_PKG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPLABELREPRINTLOG_PKG_metadata.json) | 1 | 0 |
| [TBLWIPMERGECONTENT_COMPONENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPMERGECONTENT_COMPONENT_metadata.json) | 1 | 0 |
| [TBLWIPMERGECONTENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPMERGECONTENT_metadata.json) | 2 | 0 |
| [TBLWIPRELEASELOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPRELEASELOG_metadata.json) | 1 | 0 |
| [TBLWIPRULECHECKLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPRULECHECKLOG_metadata.json) | 1 | 0 |
| [TBLWIPSPLITCONTENT_COMPONENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPSPLITCONTENT_COMPONENT_metadata.json) | 1 | 0 |
| [TBLWIPSPLITCONTENT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPSPLITCONTENT_metadata.json) | 2 | 0 |
| [TBLWIPSUM_MATERIALSTATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLWIPSUM_MATERIALSTATE_metadata.json) | 1 | 0 |
| [XX_TBLPMACCMAINTENANCEPLAN](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json) | 0 | 0 |
| [XX_TBLPMACCMAINTENANCEPLANLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLANLOG_metadata.json) | 0 | 0 |
| [XX_TBLPMACCTYPESOPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCTYPESOPBASIS_metadata.json) | 0 | 0 |
| [XX_TBLPMACCWOBASIS_HIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWOBASIS_HIS_metadata.json) | 0 | 0 |
| [XX_TBLPMACCWOBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWOBASIS_metadata.json) | 0 | 0 |
| [XX_TBLPMACCWODETAIL_HIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWODETAIL_HIS_metadata.json) | 0 | 0 |
| [XX_TBLPMACCWODETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWODETAIL_metadata.json) | 0 | 0 |
| [XX_TBLSPCBULIST_THEIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLSPCBULIST_THEIL_metadata.json) | 0 | 0 |

本批 142 表的 NLS 查詢均回報 `AL32UTF8`／`BYTE`；個別字元欄實際語意仍以 JSON 的 `CHAR_USED` 為準。`TBLRPTREPORT` 當時可見一個啟用 trigger，已取得 trigger DDL；其他表結果請核對各 JSON。

## 尚需查核或不是本次 TABLE DDL

- 以下四表的 `TABLE` DDL 回 `ORA-31603`，指定 owner 的可見清單為零；這表示未取得，不可斷言不存在。請先確認同部署版實際 owner／物件名稱與查詢權限，再取得原生結構，不要重索已成功的其他表。
  - [XX_TBLINVCUSRECEIVE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVCUSRECEIVE_metadata.json)
  - [XX_TBLINVWAFERBANK_INK](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVWAFERBANK_INK_metadata.json)
  - [XX_TBLPRDCUSDEVICE_BIN](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPRDCUSDEVICE_BIN_metadata.json)
  - [XX_TBLPRDCUSDEVICE_M](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPRDCUSDEVICE_M_metadata.json)
- [TBLOEMOSEMIOUT metadata](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLOEMOSEMIOUT_metadata.json) 的 TABLE DDL 標記 SKIPPED；沿用既有 [Oracle TABLE DDL](../database/reference/mestest_oe_mo_semi_out_source_ddl.sql)，本次另有字典及可見 index DDL。是否同部署版、部署版 trigger／index 與字元長度語意仍需核對。
- 此 147 份 JSON 中有 38 份沒有 `foreign_key_references` 欄位，其中 33 份屬 TABLE DDL 已取得的表（見下）；當時 constraints 查詢未見外鍵，缺少此後加欄位並不能當成額外查詢成功。部署版存在 FK 時需補核引用目標欄位；若沒有 FK，也請保留原始可見範圍與版本判斷。

### 已取得 TABLE DDL、但未收集 foreign_key_references 欄位

以下表無須重交已取得 TABLE DDL；僅在核到 FK 或需補充部署版時追查參照欄位。
- [TBL_CPWIPWAFERBINDEFINE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINDEFINE_metadata.json)
- [TBL_CPWIPWAFERBINSUMMARY](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json)
- [TBL_PWIPWAFERBIN_EXT](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_PWIPWAFERBIN_EXT_metadata.json)
- [TBLEMSACCESSORYREASONS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLEMSACCESSORYREASONS_metadata.json)
- [TBLIEWALERTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTBASIS_metadata.json)
- [TBLIEWALERTCONDITION](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTCONDITION_metadata.json)
- [TBLIEWALERTEVENTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTEVENTBASIS_metadata.json)
- [TBLIEWALERTRECIPIENTS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWALERTRECIPIENTS_metadata.json)
- [TBLIEWAUTORUNDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNDETAIL_metadata.json)
- [TBLIEWAUTORUNLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNLOG_metadata.json)
- [TBLIEWAUTORUNSTATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWAUTORUNSTATE_metadata.json)
- [TBLIEWDEFAULTEVENTBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLIEWDEFAULTEVENTBASIS_metadata.json)
- [TBLSYSFUNCTIONCONTROL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSFUNCTIONCONTROL_metadata.json)
- [TBLSYSMONITORBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORBASIS_metadata.json)
- [TBLSYSMONITORERRORBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORERRORBASIS_metadata.json)
- [TBLSYSMONITORFILE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORFILE_metadata.json)
- [TBLSYSMONITORINTERFACE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORINTERFACE_metadata.json)
- [TBLSYSMONITORLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORLOG_metadata.json)
- [TBLSYSMONITORNODEBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODEBASIS_metadata.json)
- [TBLSYSMONITORNODEDETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODEDETAIL_metadata.json)
- [TBLSYSMONITORNODELOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITORNODELOG_metadata.json)
- [TBLUSRGROUPPRIV_CLASS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIV_CLASS_metadata.json)
- [TBLUSRGROUPPRIV](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIV_metadata.json)
- [TBLUSRGROUPPRIVCONTROL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRGROUPPRIVCONTROL_metadata.json)
- [TBLUSRWORKTIME](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRWORKTIME_metadata.json)
- [TBLUSRWORKTIMETEMPLATE](../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLUSRWORKTIMETEMPLATE_metadata.json)
- [XX_TBLPMACCMAINTENANCEPLAN](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLAN_metadata.json)
- [XX_TBLPMACCMAINTENANCEPLANLOG](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCMAINTENANCEPLANLOG_metadata.json)
- [XX_TBLPMACCTYPESOPBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCTYPESOPBASIS_metadata.json)
- [XX_TBLPMACCWOBASIS_HIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWOBASIS_HIS_metadata.json)
- [XX_TBLPMACCWOBASIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWOBASIS_metadata.json)
- [XX_TBLPMACCWODETAIL_HIS](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWODETAIL_HIS_metadata.json)
- [XX_TBLPMACCWODETAIL](../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPMACCWODETAIL_metadata.json)

## 保留的其他待辦

- FT 規則與 PRD 兩個 log 的本機 FT Core method IL SQL、DLL 字串及 MESTEST 結構快照見上方；實際部署版原始碼、執行連線、部署 owner／版本及交易與授權仍須核對，不以近似名稱替代。CP／配件三表和 ES108／RT406 的 MESTEST 快照見上方；實際部署版本、連線及跨廠同步仍待核。
- `TBLWIPLABELPRINTLOG` 沿用既有 dictionary 快照及 PostgreSQL CREATE-only；default、trigger、constraints／indexes、字元集已按指定範圍補查，部署版一致性仍待核，尚未取得原生 Oracle table DDL。
- 其餘功能要求的 Form／Service／Core、單位換算、交易、權限、授權與其他未列物件均保留在公司端原待辦；本清單不宣稱 147 筆涵蓋所有需求，也不輸出憑證或業務資料。

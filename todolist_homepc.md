# 家裡電腦接手清單

## 家用真登入與資料庫核對（2026-12-05）
- [ ] 本次唯讀 metadata 檢索辨識到 YMES 的 `ymes` 資料庫與 `ymes_app` 角色，未找到可明確辨識的 YMES 隔離測試資料庫或角色；不代表其他用途的資料庫或角色不存在。真登入除讀取帳號外必須寫入 audit，成功時更新登入狀態，失敗時也可能寫入狀態，因此現行邏輯不能只靠唯讀連線完成。真 AuthEndpoints＋合成記憶體 repository／真 Cookie 的 loopback 測試 21／21 與 app-browser 合成登入／登出通過，沒有連真 DB。完整本機 API 連接可寫遠端 DB 的啟動遭自動審查拒絕，理由為真交易驗證未完成且可能變更正式資料；API 未啟動，真帳號與端到端仍待驗。詳 [登入設計](docs/AUTHENTICATION.md)。

## 家用開發區 Cookie 同源修正（2026-12-05）
- [x] app-browser 合成站重現 127.0.0.1 頁面跨站呼叫 localhost 的 SameSite=Lax Cookie：login 200、me 401；同源 login／me 均 200。家用啟動新 Vite 時顯式啟用同源代理，僅改預設 loopback 開發 API，正式／測試區與其他開發 API 保留；12 項配置檢查及局部型別檢查通過。真 Vue 加合成 API 瀏覽器驗開發區假登入、重整保持與登出；尚未驗真資料庫或正式 Cookie，已有 Vite 行程不會自動取得新設定。詳 [測試](tests/isolated/local-cookie-origin/README.md)。

## 2026-12-04 最新架構：家用本機 Web／API、遠端 PostgreSQL

- [ ] 依使用者新指示，家用電腦本機分開啟動 Web 與 API；Web 透過本機 API 代理，路徑契約維持 `/YMES` 與 `/YMES/API`。實際啟動設定、連接埠、環境切換、登入與各功能操作需逐一驗證；不再部署 YMES Web／API 至遠端。
- 2026-12-04 當次觀察：本機 Web 在 `18749` 執行、SSH tunnel 在 `127.0.0.1:15432` 與 `::1:15432` 監聽（PID 6028）；PostgreSQL SSLRequest 收到單位元組回應，僅確認協定端點可達，未送認證或讀寫資料。啟動完整本機 API 並連接可寫遠端 DB 遭自動審查拒絕，理由為真交易測試尚未完成、可能變更正式資料；API 未啟動，真實登入／交易未驗。port 和 PID 隨重啟可能改變。

- [ ] 家用端驗證已啟動的 SSH tunnel，讓本機 API 連至遠端 YMES PostgreSQL 復刻資料庫；遠端 DB 和 MES 原生 Oracle 是不同來源。不得把 PPK、密碼或連線字串寫入 repo；實際服務、隧道及真 DB 連線尚未驗證完成，Fake／合成測試不能代替真連線證據。
- [x] 已移除遠端 YMES 三個運行中與 16 個歷史／QA 容器，以及 305 個專屬映像 tag；HTTPS `/YMES` 與 `/ymes` 均回 404，PostgreSQL 與抽查其他網站正常。
- [x] YMES PostgreSQL／391 張表、三個 volume（包含附件／金鑰資料）、`.env`、資料庫備份與 `checkpoints` 保留，抽查其他網站正常；`releases` 的 342 個設定檔及 11 個不明／原始碼封存保留。
- [x] 已刪除 `releases` 的 916 個核對過 `dist`／`publish` 編譯資產與另外 35 個已確認 YMES 建置封存（約 65.9 MiB）；`releases` 由約 1008 MiB 降至約 298 MiB。其餘不明／原始碼封存及設定保留。
- [ ] 本機完整 API 連接可寫遠端 DB 遭自動審查拒絕，理由為真交易測試未完成且可能變更正式資料；API 未啟動，真實登入與交易待驗。
- [ ] 公司端不能連家用 YMES PostgreSQL 或 SSH，應以本機 DEV 假資料／Fake API 或合成 API 開發畫面並明示範圍；不能假設可用共用遠端 YMES API。兩台持續正常 fetch／merge／push，保留公司端進度。

## 本機 API 保留四項既有寫入防護（2026-12-04）
- [ ] 獨立複審及真 Kestrel／合成 MVC 重跑 180/180；app-browser 合成站驗 WP303 GET 200/+1 與 POST 403/+0、WP913 子路徑 PUT 403/+0、帶 PathBase 的 WP914 DELETE 和 QC103 POST 403/+0，近似 WP304／QC extra POST 200/+1、controller alias POST 403/+0。非真 controller/DB/正式登入驗證。
- [ ] 保留 WP303、WP913、WP914、QC103 原遠端反向代理的唯讀限制，API 自身對相同根／子路徑及對應 controller 的非 GET／HEAD 回 403，包含 OPTIONS；使用 path segment 不誤封 WP304 logs，QC301 GET 保留。真 Kestrel／合成 controller 180/180、API build 0 warnings/errors；未連遠端 DB、未驗實際登入／正式資料、反向代理正規化及其他方法入口，不能解決資料庫直接寫入、其他 API 的鍵與併發風險，詳 [本機 API 保護](docs/LOCAL_API_WRITE_GUARD.md)。

## 物料子資料使用者身份候選（2026-12-04）
- [ ] 屬性增／刪／核准、QC、供應商增／改／刪、膠類及匯入共九個寫入比照物料主檔，要求唯一已認證身分及唯一非空 NameIdentifier；真 MVC／合成身分／記憶體 spy 修前 49 過27失敗、修後 76/76，完整 API build 通過，GET 保持可用。app-browser 合成站驗 anonymous 九寫與 GET 401、name-only／duplicate／multi 九寫 401/+0 且 GET 200、valid／unauth-first 九寫成功/+1 且 actor QA-USER、GET 200；獨立複審並重跑 76/76 通過。未驗正式 Cookie、功能／資料範圍授權、PG 或部署，不代表正式站曾有異常身分；匯入部分提交／失聯對帳仍待完成。詳 [物料主檔](docs/modules/MTL/物料主檔.md)。


## 物料新增交易內讀回候選（2026-12-04）
- [ ] 本機候選將物料新增 DTO 讀回移至主表與子表寫入之後、commit 之前的同一交易，使用正規化精確鍵；source-linked 真 repository／記憶體 Npgsql 替身 12 項及完整 API build 通過；app-browser 合成站逐一操作 success、insert、properties、qc、select、missing、duplicate、map 與 commit-unknown，僅驗替身事件及回應。未驗真 PG SQL／COLLATE／trigger、完整交易或中斷後對帳，尚未部署；commit 回應遺失仍可能已提交且匯入回 500 無先前列結果，沒有持久冪等／跨客戶端防重；主表大寫與既有子表 request.Trim 鍵處理差異及其他寫入風險未修。詳 [物料主檔](docs/modules/MTL/物料主檔.md)。

## WP305 單值四位比較候選（2026-12-04）
- [ ] 公司可見來源單值先四位格式化再比較，多值直接比較；家用候選只調整数值單值的比較值，保留多值、原輸入文字與現有 invariant 解析。修前合成測試 13 過／5 失敗，修後真 Calculate 18／18、Windows Framework 來源操作模擬 14／14。複審另重現 partial＋NG 可掩蓋未接通的 UnValidAction，候選改為任一 NG 均守門，真 Calculate／寫入前 guard 修前 7 過／3 失敗、修後 10／10；獨立複審及 app-browser 合成站驗單值／多值、中點與 partial/NG action 守門，既有 RequestId 回放不追溯修改。候選會使部分 NG 變 OK，可能影響整體結果及 UnValidAction；部署版 Form／Grid、文化、D01／InputValue 保存、完整 POST／交易及正式資料未驗，尚未部署。詳 [WP305 模組](docs/modules/WIP/設備線上點檢.md)。

## 2026-12-04 PM_ACCSOPBATCH XML 大小寫交接

- [ ] 公司端核對本機純 formatter 產生 `<eqpsop><value><pmeqpsopno>...`，而 Service 查找 `accsop` 且逐筆查找大小寫敏感 `PMEQPSOPNo`；僅修外層仍會走 `0000-200001`。16 項 [離線合成檢查](tests/isolated/pm_accsopbatch_xml/README.md)通過，未呼叫 Form、Service、Core 或 DB。
- [ ] 空表僅確認不進 Core 逐列迴圈，不能假定整體成功；部署 `COM_Kit` DLL／InvokeSrv、連線、EventLog、交易、rollback 與部分成功仍待核。專案引用的 Customer Production DLL 本機缺失，測試使用 STD x86 Debug DLL，詳 [PM_ACCSOPBATCH 規格](docs/modules/PM/PM_ACC%20SOP%20批次複製_PM_ACCSOPBATCH.md)。

## 2026-12-04 保養／報工／指標結構交接

- [ ] 公司端補查 [保養、報工、指標及 SQL 設定共用 20 表結構目錄](database/reference/mestest_officepc_20261204_pm/README.md)，逐表見 [去重索引](docs/ORACLE_METADATA_HANDOFF_20261204.md)及公司端待辦；均取得 MESTEST TABLE DDL 與字典，`TBLEKBKPILOG` 無可見 index、其餘各 1 個並取得 INDEX DDL，均無可見 trigger／FK。
- [ ] 家用端先核目標 catalog、migration、owner、權限及實際部署版本；RT610／611 ERP／Job 連線及 SS202 SQL 設定的執行授權／管制仍待核，不能直接執行 Oracle DDL、猜建或直接執行設定 SQL。


## 2026-12-04 IW105 通知記錄參數綁定交接

- [ ] 公司端已核本機 Worker 第八 placeholder `:p58` 與參數 `p8` 的差異；本機受檢 helper 按序加參數，ODP 未連線實測 `BindByName=False`，MSSQL 合成替換留下 `@p58` 但清單無此參數。17 項 [離線合成檢查](tests/isolated/iw105-bind-source/README.md)通過，未連 DB 或執行 Worker／通知；詳 [IW105 規格](docs/modules/IEW/查詢警示通知記錄_IW105.md)。
- [ ] 實際部署版本、設定、參數模式及資料庫寫入／交易結果仍待核，不能推論 Oracle 必定成功或 MSSQL 必定失敗；家用端正式實作前依來源版本核實並隔離驗證。

## 2026-12-04 多模組共用表追加交接

- [ ] 公司端另補 [多模組共用表 15 表 MESTEST 結構](database/reference/mestest_officepc_20261204_misc/README.md)，含 SPC／品檢、設備狀態、系統建模及報表／報工；逐表見 [去重索引](docs/ORACLE_METADATA_HANDOFF_20261204.md)及公司端待辦。15 表均取得 TABLE／INDEX DDL 與字典；`TBLWIPCONT_QCITEM` 有 2 個可見 index、其餘各 1 個，均無可見 trigger／FK。此 15 表與下方第一批 24 表共用目錄。
- [ ] 依各功能先核目標 catalog、migration、owner、權限、交易及實際來源版本；報工 ERP／Job 的實際連線與 CLOB 條件分支仍待核，不能直接執行 Oracle DDL或憑測試快照推定部署結構。


## 2026-12-04 多模組共用表結構交接

- [ ] 公司端取得 [多模組共用表第一批 24 表 MESTEST 結構目錄](database/reference/mestest_officepc_20261204_misc/README.md)，涵蓋系統整合、配件、庫存調整、報表、盤點及備品；逐表見 [去重索引](docs/ORACLE_METADATA_HANDOFF_20261204.md)及公司端待辦。均取得 TABLE DDL 及字典；依可見 index 取得 INDEX DDL，其中 2 表無可見 index、2 表各 2 個，其餘各 1 個；均無可見 trigger／FK。
- [ ] 此為測試環境快照，實際部署版、ReportMode／ERP 連線與來源分支仍待核。先核 catalog、migration、owner、權限及交易契約，不直接執行 Oracle DDL或猜建表。


## SS307 MTC 字串來源補查（2026-12-04）

- [ ] 公司端核對目前 `InitMONo` MTC 分支：由類別讀 MOTypeCode，GetData=0／1／2 為左取／全碼／右取，一基起點、長度不足及 SerialCodeFlag 行為見 [SS307 規格](docs/modules/SYS/工單類別設定_SS307.md)與 [12 項合成測試](tests/isolated/ss307-mtc-source/README.md)；`InitLotNo` 另由 MONo 查類別。無效起點可能使 .NET Substring 越界，UTF-16 code unit 截取也可能分開 surrogate pair。這些不是原系統執行或部署版驗證；規則合法值、其他取號分支、序號預留／並發、MO 引用、callback 和授權仍待核，不得據此開放正式寫入或宣稱交易契約完成。

## 2026-12-04 晶圓匯出／設備設置結構交接

- [ ] 公司端補查 [晶圓匯出／設備設置共用 13 表結構目錄](database/reference/mestest_officepc_20261204_wip/README.md)，包含 Wafer Export、WPP03 設備設置／配件、簽核工作與出貨檢驗單；均取得 MESTEST 原生 TABLE DDL 與字典，逐表見公司端待辦。`TBLWIPEQPSETUPACCESSORY` 在本次可見範圍無 index；其餘 12 表均有 1 index 並取得 INDEX DDL，均無可見 trigger／FK。
- [ ] 家用端先核目標 catalog、migration、owner、權限與實際部署版本，再決定後續 schema／API；不得直接執行 Oracle DDL 或由測試環境猜建。WPI05／PDI03 的專用原始碼及連線仍待核實，CP Setup 的同名表消費路徑不能代替部署證據。

## ES108 設備能力對應只讀 API 候選（2026-12-04）
- [ ] 新增登入保護設備清單與指定設備完整明細的參數化有界候選：Type／No／CapItem 只篩左側，右側只依原設備鍵讀全組；保持原始空白／大小寫與四欄複合鍵。真 MVC／合成 source 和 SQL 文字靜態共 38 項、獨立複審及完整 API build 通過；app-browser 合成站驗左篩與右側跨頁全組、原鍵、錯誤條件與匿名拒絕。表未建立、source 未註冊、正式頁未接、未連 PG 或部署；功能／資料範圍授權及 PG 結構、SQL、時間／collation／權限待驗，OFFSET 跨請求無一致快照。整組覆寫、開關及刪除仍待設計，詳 [ES108 模組](docs/modules/EMS/設備能力設定.md)。

## 2026-12-04 SPC／共用資料表結構交接

- [ ] 公司端補查 [SPC／共用資料表 12 表結構目錄](database/reference/mestest_officepc_20261204_spc/README.md)，包含 SPC、VISERA calendar、簽核對應、CP System Bin、Wafer Map／Parameter；各取得 MESTEST 原生 TABLE／INDEX DDL 與字典，逐表見 [去重索引](docs/ORACLE_METADATA_HANDOFF_20261204.md)。這是測試環境快照，實際部署版／資料庫連線尚待核；家用端先比對 catalog、migration、owner、應用權限及各模組交易／授權契約，不直接執行 Oracle DDL或猜建表。SC213 的 `TBLSPCXLSFILE` 已由前批提供，不重索。

## RT403 主／明細聚合來源補查（2026-12-04）

- [ ] 公司端補核目前可見的月報 SQL 與 Core：Product 外連後 WHERE 限 `CurVersion=1`，多個目前版本可放大主報表；主結果先按 ProductName 分組，再由 Core 按產品／PS／客戶合併，顯示名稱未有穩定順序。明細不連 Product，按完整 InputDate 等欄位分組；Oracle／MSSQL 的 InventoryNo 條件與 CycleTime 口徑不同。詳 [RT403 規格](docs/modules/RPT/產品入庫月報明細查詢_RT403.md)和 [去識別合成案例](tests/isolated/rt403-month-source/README.md)。此為記憶體 SQLite 對來源條件的翻譯，不是原 SQL／部署資料庫實測；同版、報表同步／時區、全 NULL DataTable 行為、授權與穩定明細鍵仍待核，勿直接認定正式 API 契約。

## ES108 設備能力對應表結構候選（2026-12-04）
- [ ] 公司已交正確 `TBLEMSEQPCAPMAPPING` 原生 DDL／metadata，舊 `tblesmseqpcapmapping` 為錯拼，不需重索；家用以 PPK／SSH 唯讀查目標非系統 schema 同名及去底線等價主要 relation／type 均無正確或錯拼物件，依賴設備及能力主檔存在、app 有表級 SELECT。已備[結構候選與來源對照](docs/modules/EMS/ES108設備能力對應表結構候選.md)，10 欄、BYTE、NUMBER、DATE、NULL/default、四欄 PK／來源索引靜態比對及獨立複審通過。候選保留 sentinel、未在 PG 執行或部署；來源同版、隔離 PG、目標防漂移、備份回復與功能／設備範圍授權待核；整組替換無 DataStamp，尚需 expected-set／鎖及交易設計。

## 2026-12-04 FT／PDI01 結構交接

- [ ] 公司端取得 [FT／PDI01 四表 MESTEST 結構快照](database/reference/mestest_officepc_20261204_ft/README.md)：FT 規則及預設法則兩表與 PRD 配件／設備限制歷程兩表均有原生 TABLE DDL、欄位及約束／索引／trigger 字典。來源為本機 DLL／Core IL 表名證據與 MESTEST 唯讀快照，尚未證實實際 FT 部署版本或資料庫連線同源；先查目標 catalog、既有 migration 與權限，再核交易、授權及部署版本，不直接執行 Oracle DDL。

## RTP02 秒數邊界來源補查（2026-12-04）

- [ ] 公司端核對可見來源：Form 預設迄日 `23:59:59`，送出 DateTimePicker 當時的秒值；Service 以 `Convert.ToDateTime` 解析，Core 以該秒含界比較。MESTEST 字典的 `ENDTESTTIME` 為 Oracle DATE；[16 項合成測試](tests/isolated/rtp02-source-time/README.md)展示 `12:34:00` 不包含同分鐘後續秒數。詳 [RTP02 規格](docs/modules/RPT/晶圓視覺化報表_RTP02.md)。實際部署版本、Culture、報表資料庫及控件只改分鐘時的秒位未驗證；家用端正式 API 與 DEV 時間邊界需依實際契約另行核驗，不能推定自動補 `:00` 或 `:59`。

## IV210 預訂單記錄只讀 API 候選（2026-12-04）
- [ ] 已建立登入保護、精確預訂單／庫房鍵、狀態與兩組日期篩選的有界只讀候選；入庫日期依 Source=4 交易 log，明細必須提供原單號，Qty 保留精確字串。真 MVC／合成 source 與 SQL 文字靜態共 52 項、獨立複審及完整 API build 通過；app-browser 合成站驗主／明細、特殊鍵、精確數量、未篩選狀態、日期缺端與異常條件。表未建立、source 未註冊、正式頁未接、未連 PG 或部署；功能／資料範圍授權與 PG 結構、SQL、時間／collation／權限需另驗，OFFSET 跨請求無一致快照，詳 [IV210 模組](docs/modules/INV/預訂單記錄.md)。

## IV205 預訂單兩表結構候選（2026-12-04）
- [ ] 依公司 MESTEST metadata 建立[兩表結構候選及來源對照](docs/modules/INV/IV205預訂單資料表結構候選.md)，19 欄、BYTE、NUMBER、DATE、NULL/default、兩組 PK／來源索引順序靜態比對及獨立複審通過。家用先前 SSH 唯讀紀錄顯示 `YMES` schema 兩張同名表不存在，查詢時間未明且其他 schema／等價名稱及 type 待查；候選以 sentinel 強制失敗，未執行／部署。來源與部署版一致性、隔離 PG、目標防漂移、備份回復、權限、取號與預約交易仍待核。

## CP 法則與配件限制來源補查（2026-12-04）

- [ ] 公司端補查 [TBL_CPDEFAULTRULEBASIS](database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBL_CPDEFAULTRULEBASIS_metadata.json)、[TBL_CPOPCONTROLRULE](database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBL_CPOPCONTROLRULE_metadata.json) 與 [TBLPRDACCESSORYRELEASE](database/reference/mestest_officepc_20261204_cp/oracle_MESTEST_TBLPRDACCESSORYRELEASE_metadata.json) 的 MESTEST 原生 DDL／字典。前兩表有 CP Form／Service／Core 來源；配件表由 CP 消費路徑及 FT DLL 字串核實名稱，PDI01 實際部署版及連線仍待確認。家用端先核 catalog／migration／權限與同版性，勿直接執行 Oracle DDL；FT 規則與候選 Log 仍待核。

## WP305 數值比較來源補查（2026-12-04）

- [ ] 公司端核到目前可見 WinForms 單值先轉 Decimal、格式化最多四位小數後比較，多值逐 Dxx 轉 Decimal 原值比較；範圍端點含界，`*` 為無界。Windows PowerShell 5.1 的 [14 項合成測試](tests/isolated/wp305-source-decimal/README.md)顯示超長小數轉 Decimal 可能捨入、單／多值結果可能不同，並有文化與科學記號轉換差異；詳 [WP305 規格](docs/modules/WIP/設備線上點檢.md)。這不是部署版 Grid 實測，實際版本、文化、輸入與例外處理仍須公司端核實；家用端不要據此逕改正式比較契約或開放寫入。

## IV205 未確認預訂單只讀 API 候選（2026-12-04）
- [ ] 已建立登入保護、State=0 的預訂單主檔與指定原單號明細查詢候選，精確鍵、有界分頁、Qty／DataStamp 精確字串或 null；真 MVC／合成 source 及 SQL 文字靜態共 36 項、獨立複審與完整 API build 通過；app-browser 合成站驗主／明細、特殊鍵、精確數量、null、分頁、匿名及異常條件。表未建立、source 未註冊、正式頁未接、未連 PG 或部署；功能／資料範圍授權與 PG 結構、SQL、時間／collation／權限需另驗，跨請求 OFFSET 無一致快照。新增／修改／刪除、序號和預約庫存仍待完成，詳 [IV205 模組](docs/modules/INV/開立預訂單.md)。

## IV208 領料單三表結構候選（2026-12-04）
- [ ] 依公司 MESTEST metadata 建立[三表結構候選及來源對照](docs/modules/INV/IV208領料單資料表結構候選.md)，40 欄、BYTE、NUMBER、DATE、NULL/default、三組 PK／來源索引順序靜態比對及獨立複審通過。2026-12-04 SSH 唯讀查 `YMES` schema 三張同名表尚不存在，未讀業務列；其他 schema／等價名稱與 type 待查。候選以 sentinel 強制失敗，未執行／部署；來源與部署版一致性、隔離 PG、目標防漂移、備份回復、權限及領料交易仍待核，詳來源對照。

## IV208 領料單記錄唯讀 API 候選（2026-12-04）
- [ ] 已建立有界單頭、明細與元件只讀候選，精確鍵、日期以交易紀錄 Source=1 篩選並保留秒精度、數量精確字串／nullable；真 MVC／記憶體 source 與靜態 SQL 59 項、獨立複審及重編通過。app-browser 合成站驗三路 200、精確特殊鍵、小數／null／hasMore、未選 state=4、日期缺一端預設；8 項缺失／重複／反向日期／未知條件均 400 且 source 不呼叫，匿名三路 401 且 source 不呼叫。三張 MaterialOut 表在目標 catalog 尚不存在，source 未註冊、未連 PG、未接頁或部署；來源與部署版一致性、建表、資料範圍及功能授權、日期與 SQL／排序均待核並須隔離驗證；OFFSET 跨請求無快照保證。詳 [IV208 模組](docs/modules/INV/領料單記錄.md)。

## IV207 進料單記錄只讀 API 候選（2026-12-04）
- [ ] 已建立登入保護的單頭／指定單號明細查詢候選，精確鍵、可選 State、建立日期與 Source=0 交易 log 入庫日期皆有界且參數化；未指定 State 不篩選，日期單端缺失補 2000／3000 年。真 MVC／假身份／記憶體 source 與 SQL 靜態共 52 項、完整 API build 通過；app-browser 合成站驗原鍵、非預設狀態、精確數值、日期缺端、異常參數與匿名。source 未註冊、未連 PG、未接正式頁或部署；真實 SQL、時間精度、來源版本與權限仍待隔離驗證，OFFSET 跨請求無一致快照。詳 [IV207 模組](docs/modules/INV/進料單記錄.md)。

## IV202 待確認進料單只讀 API 候選（2026-12-04）
- [ ] 已建立單頭 State=0 查詢與指定精確單號明細的有界唯讀候選；明細連結未確認單頭並 LEFT JOIN 已核准物料名稱，Qty／LimitTime／DataStamp 保留精確字串或 null。真 MVC／假身份／記憶體 source 與 SQL 靜態共 35 項、獨立複審及完整 API build 通過；app-browser 合成站驗單頭／明細、特殊鍵、小數／null、缺失／重複與匿名及狀態錯誤。source 未註冊、未連 PG、未接正式頁或部署；六表候選未建立，SQL／時間／collation／權限需隔離驗證，OFFSET 跨請求無快照保證，單據寫入、QC、入庫過帳及報表仍待完成。詳 [IV202 模組](docs/modules/INV/開立進料單.md)。

## IV201 原料庫存只讀 API 候選（2026-12-04）
- [ ] 已建立三個登入保護、有界且參數化的庫房 lookup、庫存及 Locator／Lot 查詢候選；原始鍵不正規化、小數採精確字串，回傳前驗證範圍及排序。真 MVC／假身份／記憶體 source、SQL 文字靜態檢查共 38 項、獨立複審及完整 API build 通過；app-browser 合成站驗三查詢、特殊鍵、分頁／精確數值、null／時間、匿名、參數與 source 異常。source 未註冊、正式頁未接、未連 PG、未部署；六表候選尚未建立，SQL／日期／權限／collation 須先隔離驗證，OFFSET 分頁跨請求無快照保證，Confirm 交易另待實作。詳 [IV201 模組](docs/modules/INV/原物料倉庫房資料.md)。

## IV201／IV202 原料及進料六表結構候選（2026-12-04）
- [ ] 公司 MESTEST metadata 已提供 RAW、Locator、Raw Component、Material In 主檔／明細及 Incoming QC Header 六表的 Oracle DDL／字典快照；PPK／SSH 唯讀查 `ymes`／5432、system ID `7483802566828922547` 時，非系統 schema 均無同名／去底線等價 relation 或 type。建立 [六表結構候選](database/migrations/candidates/iv201_202_raw_material_in.sql) 與 [來源對照](docs/modules/INV/IV201-202原料與進料資料表結構候選.md)，81 欄、BYTE 長度、NUMBER 精度、小數位、DATE、NULL/default 與六組 PK 靜態比對及獨立複查通過；候選交易內含強制失敗 sentinel，未在 PostgreSQL 執行或部署。來源是否與部署版一致、字串／日期語意、隔離 PG、目標防漂移、權限／備份／回復及 Incoming QC Item Map、單據和庫存交易／冪等等依賴仍待核。現有 Transaction State／Log 已存在且 app 僅 SELECT，不重建代替授權。

## 家用工作樹交接（2026-12-04）
- 目前最新整合工作樹為 `D:\YMes\.tools\home-merge-20261204-sync6`，分支 `codex/home-sync6-20261204`。舊工作樹 `D:\YMes\.tools\rt310-20261130`、`D:\YMes\.tools\home-merge-20261204`、`D:\YMes\.tools\home-merge-20261204-sync`、`D:\YMes\.tools\home-merge-20261204-sync2`、`D:\YMes\.tools\home-merge-20261204-sync3`、`D:\YMes\.tools\home-merge-20261204-sync4` 與 `D:\YMes\.tools\home-merge-20261204-sync5` 的 WIP 均須完整保留，不可 reset、clean 或整批 git add；物料候選已由 sync5 獨立提交 `6ef5714` 併入，sync4 原未提交檔仍保留，勿重複提交。已同步的物料匯入、IV210、ES108 與 WP305 候選勿重複提交。
- 開始及完成工作後確認 GitHub 最新版本及兩個工作樹狀態，依實際變更逐項核對並使用一般 merge 整合，保留公司與家用雙方工作，不以覆蓋或強制推送取代合併。

## SS601–604 監控八表結構候選（2026-12-04）
- [ ] 公司端 `MESTEST` Oracle metadata 已交八表 TABLE／INDEX DDL 與字典快照；家用以 PPK／SSH 唯讀確認 `ymes`／5432、system ID `7483802566828922547` 的非系統 schema 無八表同名或去底線等價 relation／type，未讀業務資料。已建立 [八表結構候選](database/migrations/candidates/ss601_604_monitor_tables.sql) 與 [來源對照](docs/modules/SYS/SS601-604監控資料表結構候選.md)：92 欄、BYTE 長度、NUMBER、DATE、NULL/default、八組 PK 靜態比對及獨立複審通過；候選交易內含強制失敗 sentinel，尚未在 PostgreSQL 執行、未部署、未授權。來源與部署版是否一致、Oracle 空字串／CLOB／日期範圍與比較語意、隔離 PG 驗證、正式權限／預設 ACL、target／drift guard、備份／回復仍待完成，勿移除 sentinel 直接建表。既有群組表存在，但 `ymes_app` 無表 CRUD／欄 SELECT，不能重建代替授權。

## 物料匯入同分頁待核對候選（2026-12-04）
- [ ] 已完成本機候選：送出前記錄逐列原始編號與帳號／環境，部分失敗、失聯或回應異常均保守鎖定，回原帳號環境逐筆核對後解除；預覽遲到與 DEV 迴圈跨 context 已防護。真 Vue／假 API 28 項、局部型檢及獨立複審通過；app-browser 合成站驗舊 CSV、部分成功、切環境與解除、DEV 切身份及失聯鎖定。原 ML103 29 項回歸通過。僅同分頁 sessionStorage，無伺服器冪等／跨分頁保證，重整後在途請求是否結束無法確認；正式 API／DB 與真登入未驗，候選未部署，服務端交易及持久對帳仍待完成。詳 [物料資料匯入](docs/modules/MTL/物料資料匯入.md)。

## 物料主檔核准版本候選（2026-12-04）
- [ ] 物料核准 POST 使用專用 body 要求單一明確 `dataStamp`，修前真 MVC／記憶體 spy 重現缺失及重複放行，修後含既有物料操作及身份回歸 71 項與獨立複審通過；明確 0／1／-1、數字字串維持既有綁定。app-browser 隔離合成站驗缺失／null／無效／重複／跳脫重複 400 且寫入 +0，明確 0／1 均 200 且 +1、actor 為 QA-USER。未連正式 DB、未部署；其他核准、NULL/0、大小寫原鍵多列及外部直接呼叫 controller 的簽章相容性不在本輪。詳 [物料主檔](docs/modules/MTL/物料主檔.md)。
## 2026-12-04 公司端 Oracle 結構交接

- [ ] 後續補件見 [MESTEST 結構補充目錄](database/reference/mestest_officepc_20261204_supplement/)：24 張既有原生表補字典、2 張新增表 DDL／metadata，以及 34 份依缺件限定範圍的欄位／default／constraint／index／trigger 快照。兩張新 DDL 是 [TBLEMSEQPCAPMAPPING](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLEMSEQPCAPMAPPING_metadata.json) 與 [TBLWIPCONT_LOTRECORD](database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLWIPCONT_LOTRECORD_metadata.json)；範圍型快照只涵蓋檔案明列項目，不能推定其他項已查。舊 `tblesmseqpcapmapping` 為拼字錯誤。RT406 LotRecord 使用 ReportMode 連線；MESTEST 快照不證明該報表來源相同、跨廠資料已同步或部署版本一致，仍須逐項核實。
- [ ] 先取得包含 `248e4a9b` 的最新同步版本。公司端已唯讀 MESTEST 字典取得 142 張表的原生 Oracle DDL／metadata，另補一張既有 DDL 表的 metadata；逐表結果、狀態與使用限制見 [MESTEST 結構參考](database/reference/mestest_officepc_20261204/README.md)，相關模組文件亦有個別連結。此為測試環境來源快照，與實際部署版本是否一致仍待核實。
- [ ] 家用端先依各模組需要唯讀核對目標 PostgreSQL catalog、既有 migration、owner、應用程式權限及已存在物件，再決定是否需要 schema 差異或後續 migration；不得依來源 SQL 欄位或未核實版本猜建表，也不直接執行 Oracle DDL。
- [ ] `XX_TBLPRDCUSDEVICE_M`、`XX_TBLPRDCUSDEVICE_BIN`、`XX_TBLINVCUSRECEIVE`、`XX_TBLINVWAFERBANK_INK` 在本次 MESTEST 帳號的可見範圍內未找到，GET_DDL 回 ORA-31603；仍須確認實際環境、owner／權限或取得同版來源，不能斷言其他環境不存在。其餘來源、交易與授權缺口仍按公司端待辦及模組文件追蹤。

## ML103 物料批次環境切換候選（2026-12-04）
- [ ] 修前真 Vue／假 API 重現切帳號／API／DEV／卸載後舊批次續送、舊 401 跳轉、屬性查詢續核准、失聯可重送及供應商清單反序污染；候選加入 context、不明結果鎖、選取與版本檢查、子窗背景鎖與選項清場，建立前正規化物料編號並避免篩選後隱藏選取，29 項合成測試及元件局部型檢、獨立複審重跑通過。`944eb6b4` app-browser 隔離站驗證小寫直接 Enter 送大寫、篩選外清選取；刪除首筆延遲切 API 僅舊環境第一筆寫入並提示核對；供應商舊回覆不覆蓋新物料；第二筆屬性 401 僅第一筆成功並保留提示及鎖定。鎖僅元件生命週期，重整／離頁／跨客戶端無持久防重；`MaterialFeatureDialog` 匯入逐列部分提交、失聯或切環境卸載後對帳不在此輪，仍須修。正式 API／DB、登入與交易對帳未驗、尚未部署。完整 web 型檢因 Node 預設 heap 耗盡未完成；另以 4 GiB 重試，因資源占用高而主動中止，未取得完整建置結果。詳 [物料主檔](docs/modules/MTL/物料主檔.md)。

## 物料主檔刪除參數候選（2026-12-04）
- [ ] 物料主檔 DELETE 明確要求單一 `issueState` 與 `dataStamp`；修前真 MVC／記憶體 spy 重現缺失或重複參數進 repository，修後 72 項及獨立複審通過、作業站 38 項回歸通過。app-browser 合成站驗兩參數各自缺失／空值／空白／無效／重複回 400 且 spy +0，明確 0／1 回 204 且 spy +1、actor 為 `QA-USER`；現有畫面明確傳兩參數。未連正式 DB、未部署；NULL／0、大小寫鍵別名、子表交易及其他入口仍待處理，詳 [物料主檔](docs/modules/MTL/物料主檔.md)。


## OP104 刪除參數候選（2026-12-04）
- [ ] 作業站 DELETE 明確要求單一 `issueState` 與 `dataStamp`；修前真 MVC／記憶體 spy 重現缺失或重複參數進 repository，修後 38 項及獨立複審通過、物料主檔 57 項回歸通過。app-browser 合成站驗兩參數各自缺失／空值／空白／無效／重複回 400 且 spy +0，明確 0／1 回 204 且 spy +1、actor 為 `QA-USER`；現有畫面明確傳兩參數。未連正式 DB、未部署；NULL／0、其他寫入的版本欄位及直接入口仍待核對，詳 [作業站主檔](docs/modules/OP/作業站主檔.md)。


## ES107 修改版本候選（2026-12-04）
- [ ] ES107 能力項目 PUT 的 JSON `dataStamp` 須明確出現一次；真 MVC／合成身分／記憶體 spy 修前重現缺漏或重複會進 repository，新版以專用 body DTO 保留原公開 repository record，23 項、獨立複審及完整 API build 通過。app-browser 合成站驗缺失／null／無效／重複／跳脫重複五項 400 且 spy +0、明確 0／1 兩項 200 且 spy +1，Create 缺版本 200 且 spy +1。未連正式 DB、未部署；外部 .NET 直接呼叫 controller 的簽章相容性未驗，DB NULL／0、提交後回讀、原鍵及併發不屬本修正；詳 [隔離測試](tests/isolated/es107-update-version-http/README.md)。


## 物料主檔修改版本候選（2026-12-04）
- [ ] PUT 要求 JSON body 單一明確 `dataStamp`；修前真 MVC／記憶體 spy 重現漏值、重複及別名放行，修後含身份／GET 回歸 57 項通過，獨立複審重跑亦通過，明確 0／1／-1 與數字字串保持既有綁定。app-browser 隔離合成站確認 PUT 缺／null／無效／重複／跳脫重複回 400 且寫入 +0，明確 0／1 回 200 且 +1，POST 缺版本回 201；匯入新增路徑未改但未實測。未連正式 DB、未部署；其他寫入、NULL/0 及大小寫原鍵多列風險仍待處理。詳 [物料主檔](docs/modules/MTL/物料主檔.md)。


## 設備供應商刪除版本候選（2026-12-04）
- [ ] 主檔與聯絡人 PUT 的 JSON body 版本守門候選：修前真 MVC 重現缺漏與重複放行，修後連同 DELETE／核准／GET 回歸 76 項通過，獨立複審重跑亦通過，數字字串、明確 0／1／-1、POST 缺版本維持既有綁定行為。app-browser 隔離合成驗證兩 PUT 缺失／null／無效／重複／跳脫重複版本 400 且寫入 +0，明確 0／1 回 200 且 spy 呼叫一次，兩 POST 缺版本回 200 且 spy 呼叫一次。未部署、未連正式 DB；NULL/0 及大小寫多筆鍵風險未修。
- [ ] 核准 POST 候選要求單一明確 `dataStamp`；修前漏值及重複值被錯誤放行，修後真 MVC／記憶體 spy 共 44 項通過（含刪除和 GET 回歸），獨立複審重跑亦通過，前端會送目前列版本。app-browser 隔離合成驗證缺失／空白／無效／重複版本回 400 且寫入 +0，明確 0／1 回 204 且呼叫 spy 一次。未連正式 DB、未部署。兩個 PUT body DTO 版本漏值預設 0、`COALESCE(NULL,0)` 及大小寫鍵多筆風險仍待處理。
- [ ] 本機候選要求主檔 DELETE 明確單一 `issueState`／`dataStamp`，聯絡人 DELETE 明確單一 `dataStamp`；真 MVC／合成身分／記憶體 spy 修前重現缺失／重複放行，修後 34 項通過，獨立複審重跑 34 項亦通過，顯式 0/1/-1 只證明傳入 spy。app-browser 隔離驗證兩 DELETE 的版本及主檔狀態缺失／空白／無效／重複均 400 且不呼叫寫入，明確 0／1 回 204 且呼叫 spy 一次，兩 GET 回 200。未連正式 DB、未部署；NULL/0 `COALESCE` 和不分大小寫鍵多筆風險未修。詳 [設備供應商](docs/modules/EQP/設備設定/設備供應商基本資料.md)。


## SMD 刪除及區域修改版本候選（2026-12-04）
- [ ] 五條 SMD DELETE 需明確單一 `dataStamp`，其中儲位／工廠／區域／生產線別還需明確單一 `issueState`；SD104 區域 PUT 需明確單一 `dataStamp`。修前真 MVC／記憶體替身重現省略及重複參數放行；候選 103 項及獨立窄審通過。app-browser 合成站驗五 DELETE／區域 PUT 的版本及四 DELETE 的狀態缺失／空白／無效／重複回 400 且 spy +0，明確 0／1 送達 spy；不代表真 repository 均允許。未改 DB NULL/0 `COALESCE`、其他端點或登入規則；未連正式 DB、候選未部署。詳 [測試說明](tests/isolated/smd-expected-query-http/README.md)。


## 物料子資料刪除版本候選（2026-12-04）
- [ ] 屬性及供應商 DELETE 修前真 MVC／記憶體替身重現省略版本當 0 與重複參數只採一值；本機候選要求單一可解析 `dataStamp`，缺失／空白／非法／重複回 400 不進 repository，明確 0／1／-1 原樣傳入；24 項合成檢查含身份與 GET 及獨立窄審通過。app-browser 合成站驗兩端點 omission／empty／invalid／duplicate 400 且呼叫 +0，明確 0／27 回 204 且呼叫 +1；未連正式 DB、候選未部署。此僅修缺版本，供應商大小寫鍵多列、NULL/0 `COALESCE` 與其他 DTO 版本預設仍待處理；詳 [物料主檔](docs/modules/MTL/物料主檔.md)。


## 舊流程主檔 API 稽核身分候選（2026-12-04）
- [ ] `/api/processes` 七項寫入要求唯一已認證身分的唯一非空 NameIdentifier，不回退顯示名稱／固定帳號；真 MVC／合成身分／記憶體 repository 修前重現、修後 73 項及獨立窄審通過，產品 114／物料 42／作業站 23 項回歸通過。app-browser 合成站驗 Name-only／重複 UserNo 各七寫 401 且呼叫 +0、GET 200、合法及未認證身分排前各七寫成功且 actor 為 `QA-USER`。真 cookie 僅靜態比對，正式 DB／流程圖未驗、候選未部署。此非 `/api/process-basis` 新契約，詳 [流程基本資料](docs/modules/PRS/流程基本資料.md)。


## 產品寫入稽核身分候選（2026-12-04）
- [ ] 產品主檔、版本、產品流程及 BOM 共 11 個寫入 action 不再對缺 UserNo 回退顯示名稱／固定帳號，要求唯一已認證身分的唯一非空 NameIdentifier；真 MVC／合成身分／記憶體 repository 114 項及獨立窄審通過，既有物料 42 項／作業站 23 項回歸通過。app-browser 合成站驗 Name-only／重複 UserNo 各 11 寫回 401 且呼叫 +0、GET 200、合法及未認證身分排前各 11 寫成功並傳入 `QA-USER`。真登入 cookie 僅靜態比對，正式 DB 未驗、候選尚未部署；獨立 PRD 子模組不在範圍。詳 [產品主檔](docs/modules/PRD/產品主檔.md)。


## 物料匯入提交後查詢風險（2026-12-04）
- [ ] app-browser loopback 合成站驗首列模擬提交後規則錯誤回 200 且首列標失敗、spy 模擬已提交三列；第二列模擬異常回 500、spy 模擬已提交兩列；正常三列回 200。這不是實際 PostgreSQL 交易；測後已停止站點並確認 5060／55371 不再監聽。
- [ ] 既有 `CreateMaterial` 先 commit 再 `GetMaterial`；真 MVC／合成 repository 七項檢查模擬首列提交後規則例外，被標失敗且後列繼續；模擬第二列提交後非規則例外則回 500、遺失先前結果。這不證明真 PG commit 或正式事故。另靜態發現主檔 INSERT 物料鍵 Trim＋大寫、子屬性／QC INSERT 只 Trim，實際資料與影響未核；須評估精確鍵、交易內讀回、DTO／trigger／隔離差異及結果不明，完成隔離 PG 驗證與持久防重／對帳後再部署。未改正式資料或停止匯入，詳 [物料主檔](docs/modules/MTL/物料主檔.md)。


## SMD 五項修改參數候選（2026-12-04）
- [ ] 儲位、工廠、生產線別 PUT 須明確單一 `issueState`／`dataStamp`，區域庫房及過帳電腦區域 PUT 須明確單一 `dataStamp`；修前真 MVC／spy 重現缺失與重複參數進入 repository，修後 85 項及獨立複審通過，既有 DELETE／區域 PUT 103 項回歸通過。app-browser 合成站驗五路版本與三路狀態缺失／空白／無效／重複回 400 且 spy +0，明確 0／1 傳至 spy；不代表真 repository 均接受。未連正式 DB 或部署，DB NULL／0、原鍵及併發不屬本修正；詳 [隔離測試](tests/isolated/smd-update-expected-http/README.md)。


## QC 匯入共用契約（2026-12-04）
- [ ] 未接線 decoder 對二進位 row 嚴格解碼、重新編碼逐 byte 核對並重算記憶體 batch hash；30 項合成測試及獨立窄審通過。三個真 repository 的 Normalizer 另以單筆合成 DTO／測試專用 adapter 比較，12 項及獨立窄審通過；app-browser 隔離頁驗 null／空字串／`1.0`／大整數／布林 roundtrip 與截斷／尾隨 bytes／非法 tag／欄位亂序拒絕。僅內部自洽，未驗可信持久 manifest；型別物件可自建，沒有正式執行 adapter，測試非所有欄位或 DB／交易證據，不能據此恢復匯入。詳 [QC 共用匯入契約](docs/modules/QC/共用匯入契約.md)。
- [ ] ROW-C14N-1 未接線候選以有界 UTF-8 JSON 保留列序、原始數字 token、null／空字串／缺欄與 Unicode，拒絕重複／Trim case 欄名別名；34 項合成測試及獨立窄審通過，app-browser 隔離頁七項驗排序／Unicode escape Match、missing／null／empty 和 `1`／`1.0` Conflict、重複／別名拒絕。僅測純函式，無持久防重或正式接線；decoder 僅驗內部自洽，尚無可信 manifest 綁定及正式執行 adapter，不能宣稱實際交易必定消耗雜湊內容。HTTP 緩衝前限制、持久 manifest／receipt、資料庫交易與 UI 接線仍待完成。詳 [QC 共用匯入契約](docs/modules/QC/共用匯入契約.md)。
- [ ] QC214／QC215／QC302 正式代理防護尚未套用。本機候選僅限三條 import；遠端非特權隔離 Nginx＋合成 upstream 驗一般及部分編碼路徑、既有防護、OPTIONS／headers，另以隔離 Nginx＋ASP.NET 8 與本機直接 ASP.NET 9 各驗指定六個雙重編碼路徑，測試範圍及非完整正式 pipeline 限制見 候選紀錄（僅家用本機）。上線前仍須解決可辨識新 worker 的非寫入驗證、正確 Host／SNI、非合作外部設定 writer 的並發修改與其他編碼邊界；本機部署腳本目前設有無條件 hard stop，僅供審查，未執行。代理亦無法保護直接 API、其他 writer 或在途請求。
- [ ] 新的有界快照候選依模組檢查 1000／1000／500 列及 2／2／5 MiB 列 bytes 總和，超限前不複製該列且停止列舉；50 項純函式測試與既有 V1 hash 向量通過，獨立複審並重跑 50 項通過。app-browser 隔離頁驗三模組列數及 bytes 剛好上限成功、超一列／一 byte 拒絕。列 bytes 不等於完整 HTTP body，未來仍須在解析前另行限制 body 並定義序列化；未接正式端點或 DB。
- [ ] 本機純函式候選固定 V1 完整有序 raw-row bytes hash、同 UUID 模組／actor／內容衝突、不可變快照與 unknown 後停止；29 項 source-link 測試及獨立窄審通過。app-browser 隔離頁已驗同 batch Match、不同 actor／module／內容 Conflict、不同 batch DifferentRequest、Unknown 後禁止下一列；僅測純函式，不具持久冪等。尚未接 API、正式登入或資料庫，不能防重或解禁匯入。待定 raw bytes 序列化／UTF-8 正規化與數量大小上限、環境及身分 scope、持久 manifest／逐列交易 receipt／併發鎖、崩潰對帳與舊 UI 接線；須以隔離 PostgreSQL 和實際客戶端瀏覽器驗證後再評估部署。詳 [QC 共用匯入契約](docs/modules/QC/共用匯入契約.md)。


## QC217 設備品檢資料安全待辦（2026-12-04）
- [ ] 隔離 HTTP 測試重現定期品檢時間鍵 `N/A` 經舊路由編碼後，修改、刪除及核准無法正確處理；家用候選正在修正，尚未驗收或部署。
- [ ] 靜態檢查發現大小寫／前後空白不同的 OP 或設備原鍵可能被正規化而命中另一筆；不同週期共用明細的並行更新也需同組交易鎖與共享版本核對。尚未確認正式資料存在同名或已受影響；需以獨立 PostgreSQL 合成資料驗證原鍵、空組競態、固定鎖序及回滾後再部署。
- [ ] 原 MES 硬刪任一排程會清除同組共用明細，為已知來源行為；維持現有提示及來源語意，不自行改成保留。

## QC303 品管規格資料安全待辦（2026-12-04）
- [ ] 家用端隔離測試重現舊序號路徑 `A/B` 與字面 `A%2FB` 可能混淆；又盤點出跨身份批次回應、明細驗證及同名 QCItem 的風險。尚未證實正式資料受影響。本機候選尚在修正及驗證，尚未合併或部署；請勿把舊路由特殊鍵用於寫入。
- [ ] 隔離真 MVC、合成瀏覽器與早期版本 PostgreSQL 已測部分情境；最終版須補獨立 PostgreSQL 交易回滾、QCItem 大小寫別名、共用因子與併發鎖順序，以及正式代理／登入驗證。新 API 與 Web 上線時必須先 API 後 Web；未驗完不部署。

## QC302 匯入中斷候選
- [ ] 匯入暫停候選尚未部署：import 在 repository 前回 503 並提示確認先前結果，preview 與既有 template 503 保留；真 MVC／合成身分／記憶體 spy 12 項及獨立複審通過。app-browser 隔離合成站已驗 preview 200、兩次 import 503 且寫入次數不變、template 原 503、匿名 import 401。部署後暫不能匯入寫入；尚待正式驗證，且不涵蓋在途請求與其他寫入路徑。解除前完成持久化冪等、逐列狀態／對帳及隔離 PostgreSQL 交易驗證，詳 [QC302 模組](docs/modules/QC/匯入管制圖內容.md)。
- [ ] 合成 MVC 迴圈重現失聯時先前列結果遺失，UI 候選補回應核對與本頁不明結果防重送；15 項控制流／25 項 Vue 合成測試、局部型檢、獨立複審及 app-browser 指定合成操作通過。待完整 App／正式驗收與 server 持久化冪等；詳 [QC302 模組](docs/modules/QC/匯入管制圖內容.md)。
## WP304 查詢狀態候選
- [ ] 修正身分／環境／API base 切換後舊查詢與 picker 回應可能殘留，並在條件變化時清舊結果；15 項合成 Vue 檢查、局部型檢、獨立複審及 app-browser 指定合成操作通過，待完整 App 和正式驗收，未部署。詳 [WP304 模組](docs/modules/WIP/設備耗品歷程.md)。
## QC214 匯入中斷與缺列回應
- [ ] 匯入暫停候選尚未部署：import 在登入驗證後、repository 前固定回 503 並提示確認先前結果；部署後正式匯入暫時無法寫入。真 MVC／記憶體替身 9 項通過；app-browser 合成站驗 preview/check 200、兩次 import 503 且寫入次數 +0、template 原有 503、匿名 import 401。未驗正式 API／資料庫；上版需處理已在途與其他寫入路徑，解禁前完成 server 持久化冪等、逐列狀態及隔離 PostgreSQL 交易驗證。詳 [QC214 模組](docs/modules/QC/計量品管項目匯入.md)。
- [ ] 目前 repository 將 `PostgresException` 視為該列已回復並繼續，但 commit／rollback 失敗時不能僅憑例外推定結果；先設計保守 fail-closed 行為，不能把不明結果當可重試失敗。舊客戶端僅認成功／失敗兩態，需版本化或 opt-in 四態回應，分別表示已確認成功、已確認拒絕、結果不明與未執行；遇不明停止後續，並驗證逐列識別、舊客戶端相容、畫面防重送與隔離交易邊界。程序中斷或回應遺失仍需 server 持久化冪等與對帳；目前尚未實作或驗正式 DB。
- [ ] 真 MVC／合成逐列替身重現失聯後 500 丟失先前結果，UI 候選補結果不明、重送及 DEV 帳號資料分隔，另修離頁後舊回應導頁／下載；54 項合成 Vue 檢查、局部型檢與獨立複審通過，新版 app-browser 驗成功與缺列。待完整 App／正式驗收，跨重整仍需 server 冪等；詳 [QC214 模組](docs/modules/QC/計量品管項目匯入.md)。
## QC215 匯入中斷與部分成功
- [ ] 匯入暫停候選尚未部署：真 MVC／記憶體 spy 9 項測試確認 import 在 repository 前回 503、連續重送不進寫入，check／preview／template 原行為不變；部署後正式匯入暫時不能寫入。31 項 source-link 合成測試重現原逐列迴圈對 PostgresException 宣稱回復並繼續，不代表真 PostgreSQL 交易驗證。app-browser 隔離站已驗 preview／check 200、兩次 import 503 且寫入 +0、template 原 503、匿名 import 401；不代表已部署或正式 DB 驗證。上版須處理已在途請求、先前不明結果與其他寫入路徑，解禁前須完成 server 持久化冪等、可辨識逐列結果與隔離 PostgreSQL 交易驗證。詳 [QC215 模組](docs/modules/QC/計數品管項目匯入.md)。
- [ ] 真 MVC／合成逐列執行器已重現第二列連線例外使 HTTP 500 丟失第一列結果，15 項控制流檢查及獨立複審通過；不代表真 DB commit 已觀察。畫面候選加結果不明、重送及 DEV 帳號資料分隔，另修離頁後舊回應導頁／下載；55 項合成 setup 測試、型檢、獨立複審及新版 app-browser 指定合成操作通過，後續仍需完整 App／正式驗收及 server 持久化冪等，詳 [QC215 模組](docs/modules/QC/計數品管項目匯入.md)。

## SC216 日期邊界候選
- [ ] 修正 API 錯誤拒絕同秒起訖及畫面舊結果殘留、隱藏篩選與 DEV 零秒含界；七項真 MVC、20 項 Vue 合成測試和 app-browser 指定合成操作通過，尚待 PostgreSQL 含界查詢、完整 App／正式驗收，未部署。詳 [模組](docs/modules/SPC/品管項目綁定紀錄表.md)。

## WP305 數值精度待核
- [ ] 真 Calculate 合成測試已重現超長小數捨入使大於 1 的輸入在等值／上限為 1 時判 OK；未查正式資料或確認原生是否允許該精度。待公司補格式、文化、精度與捨入契約後決定修正，不猜規則；詳 [WP305 模組](docs/modules/WIP/設備線上點檢.md)。

## HOME handoff：PM_ACCPLAN 保養計畫資料視窗（2026-12-03）
- [ ] DEV 候選對空白／重複活動序號拒絕讀取及調整，避免誤改；七項合成 setup、局部型檢、獨立複審及 app-browser 指定合成操作通過，完整 App、正式 API／DB 未驗。詳 [PM_ACCPLAN 模組](docs/modules/PM/PM_ACC保養計畫資料_PM_ACCPLAN.md)。
- [x] 沿用家用端當日 PPK／SSH 唯讀全 schema catalog 紀錄，`XX_TBLPMACCMAINTENANCEPLAN` 當時不存在；repo 未找到可信原廠 DDL／migration，缺件已列 PM_ACCSOP／PM_ACCPLANSET 公司待辦，不重索。此次未重新查遠端或讀業務資料，執行建表前須再核當前狀態。
- [x] 公司端依 THEIL Form／Service／Core 完成 PM_ACCSOP「Plan Data」活動計畫 Grid 與隔離 DEV 日期調整，詳 [PM_ACCPLAN 規格](docs/modules/PM/PM_ACC保養計畫資料_PM_ACCPLAN.md)。此 Form 不讀 Plan Log；`PM_ACCPLAN` 與設備故障原因映射共用 FunctionKey `PM403`，但 FunctionNo／Form 不同。
- [ ] 以家用端唯讀 catalog／migrations 核對 `XX_TBLPMACCMAINTENANCEPLAN` live schema、既有 owner／權限與索引；可信同版 Oracle DDL／metadata 依 PM_ACCSOP／PM_ACCPLANSET 公司端待辦，不重複索取或猜建表。
- [ ] 提供登入者授權、參數化、限量／分頁 GET，以 `PMEQPSOPNo` 限定目前 SOP 可見的活動計畫；回傳規格所列欄位，穩定排序 `PMACCSOPNo, ACCNo, PMSerialNo`。不接受瀏覽器 `AdditionalXml`／任意 SQL，也不在此 query 混讀 Plan Log。
- [ ] 此頁 Adjust 透過 ObjectFileHandler 開啟 `PM_ACCMaintenancePlanAdjust`；依部署設定核實實際 DLL／Service 路由後沿 PM_ACCPLANADJ 既有待辦確認正式日期調整 API／transaction、DataStamp／affected rows 與取消／歷史語意。公司端 DEV 更新只作用於假資料，未實作或驗收正式 API/schema。

## HOME handoff：PRD PDCUSTOMERDEVICE 客戶 DEVICE（2026-12-03）
- [ ] 家用端 DEV 候選修正身份／環境、複合鍵、篩選／多選、主子資料目標與數量精度；局部型檢、獨立複審、24 項合成 Vue setup 及 app-browser 指定合成操作通過，包括主檔與 BIN 新增修改和草稿取消；尚待完整 App、正式 API／資料庫驗證。詳 [模組](docs/modules/PRD/客戶DEVICE_PDCUSTOMERDEVICE.md)。
- [x] 家用端 PPK／SSH 唯讀核 `ymes`／5432／system ID `7483802566828922547`：兩張 CusDevice 主明細與 `XX_TBLINVCUSRECEIVE`、`XX_TBLINVWAFERBANK_INK` 均無同名／去底線等價 relation 或 type，缺件已列公司端。物料主檔／屬性與客戶主檔已存在且 app 有表級 CRUD，無須重建；本次僅核 metadata，未讀業務列或改庫。
- [x] 公司端從 `D:\iMES\CSiMES` Git 歷史找到清冊對應 WinForms／Service／Core，完成 [規格](docs/modules/PRD/客戶DEVICE_PDCUSTOMERDEVICE.md) 與 `/YMES/PRD/CustomerDevice` Vue DEV 假資料頁。Core 表為 `XX_tblPRDCusDevice_M`、`XX_tblPRDCusDevice_BIN`；Form／Service／Core 原始碼 commit 為 `31c529dcf2f232f084a160c51548e8a0a5cb417e`。
- [ ] 以家用端唯讀 catalog／migration 核對上述兩張主／明細表及 lookup 參照表 live schema，包含欄型、長度、nullable/default、key、index、owner 與權限；桌機 Oracle profile 不存在，未猜型別或 CREATE SQL。
- [ ] 依規格實作授權與參數化 API、分頁、主／BIN CRUD 及主檔刪除時同交易刪除明細。確認 DataSerial server-side 唯一性、併發／affected rows，並接好客戶主檔、SAP 客戶料號、收料 BINNUM 與 GroupDevice 物料查詢；公司端未連 PostgreSQL、未實作或驗收正式 API。

## QC101 寫入身分候選
- [ ] 四個寫入 action 增加非空 NameIdentifier 驗證，真 MVC／合成身分與記憶體 repository 的 22 項測試通過；四模組另完成 app-browser 隔離 Cookie host 75 項驗證，待完整 App／正式驗收，未部署。修前 Name-only 異常身分在合成測試可進替身，不代表正式登入已發生；詳 [QC101 模組](docs/modules/QC/抽樣表格.md)。
## QC102 寫入身分候選
- [ ] 三個寫入 action 增加非空 NameIdentifier 驗證，真 MVC／合成身分與記憶體 repository 的 17 項測試通過；四模組另完成 app-browser 隔離 Cookie host 75 項驗證，待完整 App／正式驗收，未部署。修前 Name-only 異常身分在合成測試可進替身，不代表正式登入已發生；詳 [QC102 模組](docs/modules/QC/抽樣計劃設定_1916.md)。
## QC107 寫入身分候選
- [ ] 四個寫入 action 增加非空 NameIdentifier 驗證，真 MVC／合成身分與記憶體 repository 的 32 項測試通過；四模組另完成 app-browser 隔離 Cookie host 75 項驗證，待完整 App／正式驗收，未部署。詳 [QC107 模組](docs/modules/QC/計數判別法則基本資料.md)。
## QC108 寫入身分候選
- [ ] 四個寫入 action 增加非空 NameIdentifier 驗證，真 MVC／合成身分與記憶體 repository 的 24 項測試通過並經獨立複審；四模組另完成 app-browser 隔離 Cookie host 75 項驗證，待完整 App／正式驗收，未部署。詳 [QC108 模組](docs/modules/QC/計量品管法則基本資料.md)。

## HOME handoff：SYS SS604 監控節點日誌查詢（2026-12-03）
- [x] 2026-12-04 app-browser 隔離站已補查詢、IP／HOLD、反序日期、切身份及關 DEV 指定操作；範圍見 [SS604 模組](docs/modules/SYS/監控節點日誌查詢_SS604.md)。完整 App／正式 API 尚待驗。
- [x] PPK／SSH 唯讀核 `ymes`／5432／system ID `7483802566828922547` 全 schema catalog：`tblSYSMonitorNodeLog` 與 `tblSYSMonitorLog` 同名或去底線等價 relation／type 均不存在，故無欄位、owner、鍵及 app SELECT 可核；未讀業務列或改庫，原廠 DDL 缺件已列公司端。
- [ ] DEV 候選已完成局部型檢、14 項合成 setup 測試、靜態複審及 app-browser 指定合成操作（含同日反序時間與跨日含界）；仍待完整 App 與正式驗收，詳 [SS604 模組](docs/modules/SYS/監控節點日誌查詢_SS604.md)。
- [x] 公司端完成 [SS604 Form／Service／Core／Agent 規格](docs/modules/SYS/監控節點日誌查詢_SS604.md) 與 `/YMES/SYS/MonitorNodeLogQuery` Vue DEV 合成唯讀查詢；未連 YMES PostgreSQL、未做正式 API/schema。
- [ ] 以家用端唯讀 catalog／migration 核對 Agent 寫入的 `tblSYSMonitorNodeLog` 是否已存在、欄位、型別、nullable/default、PK／index、owner 與 app 權限；公司桌機缺同版 Oracle DDL／受保護 profile，沒有猜 CREATE-only。先核實部署 Agent 是否已使用既有表，避免重複建表。
- [ ] 建立受授權唯讀 API，以參數化條件支援 NodeIPAddress、NodeName、NodeStatus 與 MonitorTime 起迄；限制使用者可查節點、日期跨度和分頁筆數，提供穩定排序。禁止瀏覽器傳送 AdditionalXml／任意 SQL，也不提供一般使用者寫入／刪除日誌端點。
- [ ] 核對 NodeStatus／SendMail 正式 ValueList label、Agent 首次觀測及狀態變化紀錄語意、`MonitorTime Desc` 最新狀態查詢索引／查詢計畫。Agent 每次監控會讀該節點歷程而未限制只取一筆，需評估效能。

## HOME handoff：SYS SS603 監控程序日誌查詢（2026-12-03）
- [x] 2026-12-04 app-browser 隔離站已補查詢、IP、反序日期與切換身份／空身份指定操作；範圍見 [SS603 模組](docs/modules/SYS/監控程序日誌查詢_SS603.md)。完整 App／正式 API 尚待驗。
- [x] 家用端已唯讀核 catalog，`tblSYSMonitorLog` 及 SS604 的 `tblSYSMonitorNodeLog` 在該資料庫全 schema 無同名／去底線等價 relation／type；未讀業務列或改庫，來源 DDL 缺件已列公司端。
- [ ] DEV 候選已完成局部型檢、16 項合成 setup 測試、靜態複審及 app-browser 指定合成操作（含同日反序時間與跨日含界）；仍待完整 App 與正式驗收，詳 [SS603 模組](docs/modules/SYS/監控程序日誌查詢_SS603.md)。
- [x] 公司端完成 [SS603 Form／Service／Core／Agent 規格](docs/modules/SYS/監控程序日誌查詢_SS603.md) 與 `/YMES/SYS/MonitorServiceLogQuery` Vue DEV 合成唯讀查詢；未連 YMES PostgreSQL、未做正式 API/schema。
- [ ] 以家用端唯讀 catalog／既有 migration 確認 Agent 寫入的 `tblSYSMonitorLog` 是否已存在、欄型、nullable/default、PK／UK／index／partition，及 `SerialNo`／MonitorTime 索引；公司桌機無同版 DDL／受保護 Oracle profile，未猜 CREATE-only。Agent 寫狀態變更歷程，避免建出重複來源表。
- [ ] 建立受授權唯讀 API，以參數化條件支援 NodeIPAddress、NodeName、MonitorServiceName、MonitorServiceType、MonitorType、SerialNo 及 MonitorTime；沿用含界日期語意並驗證起迄。必須限制最大日期區間、分頁筆數及使用者可查節點，不能照搬舊 Core 無條件 `Select *`／無分頁行為。
- [ ] 確認 ServiceStatus、MonitorType、SendMail 的正式 ValueList labels、`ServiceStatus=4` 意義、Agent 同一狀態重複記錄／初始狀態語意，以及 NLog 文字檔是否另有受控診斷需求。SS603 API 只查 Agent 歷程表，不混入 NLog 檔案，不提供一般使用者寫入／刪除日誌端點。

## HOME handoff：SYS SS602 監控程序設定（2026-12-03）
- [x] 家用端修正 SS602 DEV 身分／環境隔離、單多選與篩選、主子目標快照及 Apply 後重複新增；單元件 vue-tsc、18 項合成測試、獨立靜態複審與 app-browser 合成操作（含 Interface、複製及實際刪除）詳 [SS602 模組](docs/modules/SYS/監控程序設定_SS602.md)。這不是正式 API／資料庫驗證。
- [x] 家用端以 PPK／SSH 唯讀查 `ymes`／5432／system ID `7483802566828922547` 的全 schema catalog：四張直接表及 SS601 兩張節點表均無同名或去底線等價 relation／type，故無該六表欄位或 app 權限可核；未讀業務列或改庫。可信同版 DDL 缺件已列公司端待辦。
- [x] 公司端完成 [SS602 Form／Service／Core／Agent 規格](docs/modules/SYS/監控程序設定_SS602.md) 與 `/YMES/SYS/MonitorServiceBasis` Vue DEV 假資料頁；未連 YMES PostgreSQL、未做正式 API/schema。
- [ ] 先以同版 Oracle DDL／metadata 或家用端受保護唯讀 catalog 核對 `tblSYSMonitorBasis`、`tblSYSMonitorFile`、`tblSYSMonitorInterFace`、`tblSYSMonitorErrorBasis`，並合併 SS601 的 `tblSYSMonitorNodeBasis`／`tblSYSMonitorNodeDetail`。確認欄位型別、null/default、PK／UK／index／FK、DataStamp 與 Agent 寫入狀態欄位，再按既有 YMES schema／migration 設計 CREATE／migration；桌機無受保護 Oracle profile，未猜 DDL。
- [ ] 建立受授權、參數化的服務程序與三類明細查詢／CRUD API。保留複合父鍵、子識別鍵、DataStamp 並行控制及稽核；父程序刪除與三類明細應於單一 transaction 清理。不要接受任意 `AdditionalXml` where 條件。
- [ ] `ServiceStatus`、`LastMonitorTime`、`ExceptionInfo` 是 Agent 回報欄位，不開放一般設定 API 寫入；定義 Agent 與使用者 CRUD 共用 DataStamp／稽核欄位的併行契約。
- [ ] Error 規則的 `MonitorTableName`／`Error*Column` 為動態 SQL 識別字。建立伺服器端資料表／欄位 allowlist 與授權，將 `ErrorDescription` 參數化；禁止直接採信瀏覽器傳來的 raw identifier、SQL、schema metadata 或 AdditionalXml。評估並修補 Agent 現存動態 SQL 風險。
- [ ] 確認部署 Agent 的 RequestMethod／RequestHeaders ValueList 全集；目前核對到 Agent 僅處理 POST=0，Headers 0=SOAP／1=JSON。確認 ServiceStatus=4 的正式語意及完整狀態 ValueList。HTTP 目標與檔案路徑須由 server-side Agent 依受控網段／路徑政策執行，瀏覽器不探測資源。
- [x] 2026-12-03 CUA `service_info` 多次逾時：root 執行 `mcp__cua_repl.js_reset` 後以 `cua.getState()` 恢復；僅重置 JS session bindings，未關閉瀏覽器分頁或原生程式。程序存在／MCP ready 不代表呼叫健康，根因未確定；只讀排查範圍及後續安全步驟見 [瀏覽器控制排查](docs/qa/browser-control-troubleshooting.md)。

## HOME handoff：SYS SS601 監控節點設定（2026-12-03）
- [x] 家用端 PPK／SSH 唯讀核 `ymes`／5432／system ID `7483802566828922547`：全 schema（含非系統）`pg_class` 各類 relation 及 `pg_type` 中，六張監控相關表同名／去底線等價物件均缺。`YMES.tblusrgroupbasis` 已有 10 欄、PK `(groupno)`，app 表級 CRUD 及 10 欄欄級 SELECT 全 false；未讀業務列或改庫，不涵蓋其他資料庫。既有群組 CREATE 參考及限制見 [SS601 模組](docs/modules/SYS/監控節點設定_SS601.md)，不重建該表。
- [x] 公司端已核對 [SS601 Form／Service／Core 規格](docs/modules/SYS/監控節點設定_SS601.md)，完成 /YMES/SYS/MonitorNodeBasis Vue DEV 假資料主檔與監控對象操作；沒有連 PostgreSQL、沒有正式 API/schema。
- [x] 家用 DEV 單元件 `82f05ff8` 修正非 DEV／空身份 gate 與身分清場、可見單／多選、Apply 後轉編輯、主／關聯目標快照與重驗、頁內 inert／草稿及來源鍵歧義；局部 vue-tsc、13 項合成測試、獨立靜態審及 app-browser 指定操作通過，包含搜尋後新增、目標 ServerName 更新、明細刪除與關閉草稿。詳模組；完整 App 未驗，側欄未被頁內 inert 保護，正式鍵／ACL／DB 未驗。
- [ ] 取得六張監控表同版 MESTEST DDL／metadata 後核對欄型、nullable/default、PK／unique/index/FK 及 DataStamp；既有 `tblUSRGroupBasis` 參考沿用，不重索或重建。桌機沒有六表同版 Oracle DDL 或受保護 profile，因此未猜 CREATE-only SQL。
- [ ] 確認主檔自然鍵與 Core unique rules：NodeIPAddress + Port、NodeName + ServerName；節點關係的來源／目標鍵、是否允許一對多，以及刪除目標節點時 legacy inner join 隱藏的 orphan relation 要保留相容或清理。
- [ ] 正式 API 需授權並參數化：節點條件查詢、Add／Edit／Delete；關係 Add／Delete；禁止自我監控與重複關係；主檔 DataStamp 採樂觀並行檢查。主檔刪除依核准的相容策略在 transaction 清理四張其他相依表及來源明細。
- [ ] 通知群組以服務端既有群組來源依 IssueState=2 篩選並驗證；不能接受瀏覽器傳入任意 SQL／AdditionalXml 或未驗證 NoticeGroupNo。

## HOME handoff：SYS SS508 連線狀況（2026-12-03）
- [x] 家用端 DEV 合成預覽已修確認目標快照／刷新競態、背景 inert 與身份／環境切換重置；局部型檢、隔離 app-browser 合成 callback 與操作範圍見 [SS508 模組](docs/modules/SYS/連線狀況_SS508.md)。正式 session provider、Function/data ACL、API 與刪除驗證仍未完成，沒有操作正式 session 或 DB。
- [x] 公司端完成 [SS508 規格](docs/modules/SYS/連線狀況_SS508.md)與 `/YMES/SYS/ConnectionMonitor` DEV：在線 session／license 假資料、刷新、idle 標示及僅作用於本頁的假 Delete。
- [ ] 先找到同部署版 `iMESUserManager` Core source／PDB，核對 `ShowLoginInfo`／`LoadLoginInfo`／`ClearLoginInfo` 的資料來源、filter、session 清除與回傳語意，以及 license 欄位。桌機只有 `iMESUserManager.dll`；Form 使用 `TBLLOGININFO.LOGINSOURCE` 查 ValueList，但未證明它是 session backing table。
- [ ] 確認家用 YMES 使用的 session provider 與 live catalog；在有來源證明後再設計讀取／清除 API，不要猜建 `TBLLOGININFO` 或複製 session table。API 僅允許 SS508 server ACL 的操作員清除有效 opaque session key，逐筆回報 partial failure，Audit 不記完整 token。DEV 不建立正式 DB schema/API。

## HOME handoff：RTP01 WaferMap 報表查詢（2026-12-03）
- [x] 家用端已完成只讀 catalog：WaferBinSummary／WaferMap／WaferBinDefine 與 Bin_Ext 的同名／去底線 relation/type 均缺，Oracle DDL 缺件沿用 RTP02／RTP03 公司待辦；LotBasis、ComponentState、LotState、CustomerBasis、OP 與 SYSParameter 已存在且 app 有表 SELECT。候選 contact component、MOProperty、ComponentBasis 的 app 表 SELECT 未有且實際 join 未證，模板儲存來源未知；未查業務列、未改權限，勿依猜測建表。
- [x] 家用端修正 DEV 查詢／選列／身分切換後舊結果及 MAP 殘留、日期驗證；局部型檢、靜態複審與 app-browser 合成操作詳 [模組](docs/modules/RPT/WaferMap報表查詢_RTP01.md)，未驗下載檔或正式 API。
- [x] 公司端已核對 [RTP01 規格](docs/modules/RPT/WaferMap報表查詢_RTP01.md)並完成 `/YMES/RPT/WaferMapReport` Vue DEV。正式唯讀 API handoff 包含 Customer／OP／MO／Lot／Component／EndTestTime、Final=`CurVersion=1`／History=所有版本、summary 分頁、複合 wafer key MAP payload，以及同 MO／OP／CustomerLotNo 與 slot 唯一的匯出檢查。
- [ ] 家用端先核對 `TBL_CPWIPWAFERBINSUMMARY`、`TBL_CPWIPWAFERMAP`、`TBL_CPWIPWAFERBINDEFINE`、`tblWIPLotBasis`、`tblWIPComponentState`、`tbl_PWIPWaferBin_Ext` 與 Customer／OP／System Parameter live schema／既有 migration。桌機未取得同版 Oracle DDL／metadata，未推測 CREATE-only；唯讀報表不新增業務表。
- [ ] API 不接受 browser SQL／AdditionalXml；Lot 關聯需定義多 MO 行為。現行 Form 呼叫擴充 Bin Service 未傳 selected keys，而 Core 讀取整張 `tbl_PWIPWaferBin_Ext`，正式端改為依 `WaferSerialNo + MONo + SlotNo` 限定查詢；summary 的 N+1 LogGroupSerial count 可改為集合查詢。
- [ ] 確認 `P_BinSummary And WaferMAP` 的正式 XLS／XLSX 樣板與授權路徑、MAPTextContent 傳輸／解壓責任；公司端 DEV CSV 與 ASCII MAP 只是假資料，不是正式格式。公司端未連 PostgreSQL、未實作正式 API/schema／migration。

## HOME handoff：RTP02 晶圓視覺化報表（2026-12-03）
- [x] 家用端 PPK／SSH 唯讀核 catalog：WaferBinSummary、WaferMap、WaferBinDefine、WaferParameter、CPSYSBin 五者全 schema 同名／去底線 relation/type 均缺，repo 無可信 DDL；缺件已列公司端。Lot／ComponentState／System Parameter、MO／Component、設備及 OP 等既存候選 app 有表級 SELECT；MOProperty 與 ComponentBasis 存在但 app 無表級 SELECT，欄級權限未核。Program／Contact 實際 join 未證實，不依候選名建表；未讀業務列或修改遠端。
- [x] 家用端修正 DEV 查詢／選列／身分變更後的舊結果與舊圖，並加入日期驗證；局部型檢、靜態複審與 app-browser 合成操作已記 [模組](docs/modules/RPT/晶圓視覺化報表_RTP02.md)。未實際驗證下載檔或正式 API。
- [ ] 核對正式迄日時分秒契約：DEV 的 datetime-local 迄值以選取分鐘的 :00 計算，來源預設為 23:59:59；來源是否將任意分鐘擴為整分鐘尚未證實，現有 fixture 無秒，需同版證據及含秒測試。
- [x] 公司端依 inline Form／Designer、`wsWIP.LoadCPWIPWaferBINSummaryRPT`／`LoadWaferMapBysummaryPlus`、`clsLot` 與 `clsWaferExportHanlder` 完成 [RTP02 規格](docs/modules/RPT/晶圓視覺化報表_RTP02.md)及 `/YMES/RPT/WaferVisualizationReport` DEV；覆蓋 Final／History、單片 Wafer Map、同程式／工單／客戶批號／尺寸匯出限制。
- [ ] 家用端先核對 `TBL_CPWIPWAFERBINSUMMARY`、`TBL_CPWIPWAFERMAP`、`TBL_CPWIPWAFERBINDEFINE`、`tbl_CPWIPWaferParameter`、System Bin／Parameter 與 MO／Lot／Contact 關聯的 live schema／既有 migration；公司端未取得同版 Oracle DDL／metadata，沒有提供猜測 CREATE-only。唯讀報表不應為此複製主檔表。
- [ ] 實作 ACL 保護、參數化、限制日期跨度／分頁的唯讀 summary API，Final=`CurVersion=1`、History=全部版本；Map 使用 WaferSerialNo + MONo + SlotNo 複合 key。維持 25 片、多片同 Program／Version、同 MO／CustomerLot、同 SizeX／SizeY 的匯出守門。
- [ ] 確認正式 XLSX workbook layout／單片與 Single Page／Multi Page 輸出契約、Bin 色彩偏好存放位置；公司端 DEV CSV／SVG 只是假資料替代，不是正式格式。公司端未連 PostgreSQL、未實作 API/schema／migration。

## HOME handoff：RTP03 晶圓缺陷報表（2026-12-03）
- [x] 家用端修正 DEV 條件／選列／帳號切換後可能沿用舊圖或匯出的問題，局部型檢、靜態複審與 app-browser 合成操作已記 [模組](docs/modules/RPT/晶圓缺陷報表_RTP03.md)；未實際驗證下載檔與正式 API。
- [x] 家用端已唯讀盤點遠端 catalog：`tbl_CPWIPWAFERBINSUMMARY`、`tbl_CPSYSBin`、`tbl_PWIPWaferBin_Ext`、`tbl_CPWIPWaferBinDefine` 均缺且 repo 無可信 DDL，已列公司補件；LotBasis、ComponentState、SYSParameter、CustomerBasis、OPBasis、OPProperty 已存在且 app 有 SELECT，未讀業務列、不改權限。僅核關鍵欄位、鍵及索引，未完成所有欄位與 Oracle 逐一比對，勿重建現有表。
- [x] 公司端完成 [RTP03 Form／Service／Core 規格](docs/modules/RPT/晶圓缺陷報表_RTP03.md)與 `/YMES/RPT/WaferDefectChart` DEV；已核對針測篩選、Final／History、EndTestTime、動態 BIN 擴充及 Fail Bin 定義。DEV 使用合成資料，未呼叫正式 API。
- [ ] 先唯讀比對 YMES live catalog／existing migrations：`tbl_CPWIPWAFERBINSUMMARY`、`tblWIPLotBasis`、`tblWIPComponentState`、`tbl_CPSYSBin`、`tblSYSParameter`、`tbl_PWIPWaferBin_Ext`、`tbl_CPWIPWaferBinDefine` 與 Customer／OP lookup。公司桌機無受保護 Oracle profile；四張 bin 表的同版 Oracle DDL／metadata 未在 repo 找到，勿依 Core `SELECT *` 推測欄位或 CREATE SQL。查明既有 relation 後再決定需否新增 schema；本唯讀報表不預期新增業務表。
- [ ] 依來源建立登入授權保護的唯讀查詢 API：Customer／MO／Lot 三者至少一項、OP 多選、Component、Final（CurVersion=1）／History（不限制版本）、EndTestTime 日期範圍；參數化查詢、限制跨度／筆數、分頁與穩定排序。回傳動態 `binCounts`，依 `P_WAFERMAP_EXTTESTINFO` 確認 BIN101+ 映射。
- [ ] 確認 Bin Definition 唯一鍵與版本範圍。THEIL Form 依 WaferSerialNo 取 `BinResult=1`，但 summary row 也有 MONo／SlotNo；需檢查同 WaferSerialNo 是否可能命中多筆。核對 Core ComponentNo 條件重複拼接問題並以參數化條件修正。
- [ ] 公司端未提供 CREATE-only DDL，也未連 PostgreSQL。部署端建立 API／migration 前依可信 Oracle DDL／metadata 與目前 YMES schema 核對，避免重複建立共用 Lot、Component、Customer 或 Bin 主檔。

## 家用端登入與查詢授權驗證
- [x] 新增真 ASP.NET cookie middleware 與 EP301 controller 的 loopback 合成測試，14 項涵蓋兩身分、偽造 actor／scope、缺 gate／拒絕／例外／取消時 source 不讀及 full-only 限制；獨立複審通過，詳 [測試說明](tests/isolated/authorization-cookie-http/README.md)。現有登入未建立可驗證的 Function／資料範圍 provider，尚未接正式授權或資料庫；不能把合成 gate 視為已完成。

## HOME handoff：XX_PMACCRECYCLEGROUP_THEIL PM_ACC 保養回收（2026-12-03）
- [x] 家用端修正 DEV 身分切換、掃碼去重、確認快照及矛盾／跨頁資料保護；局部型檢、獨立複審與 app-browser 合成測試已完成，詳 [配件回收模組](docs/modules/PM/PM_ACC保養回收功能_XX_PMACCRECYCLEGROUP_THEIL.md)。正式 API 與資料交易仍待同版來源。
- [x] 公司端完成 [PM_ACC 保養回收規格](docs/modules/PM/PM_ACC保養回收功能_XX_PMACCRECYCLEGROUP_THEIL.md)與 /YMES/PM/AccRecycleGroup DEV；核對 THEIL Form／Designer 與 AccessoryApi consumer 的候選欄位、掃碼／雙擊選取及 POST DTO。
- [ ] 取得部署版 AccessoryApi server project，核對 GetRecycleGroupCandidates／CreateRecycleGroup Controller、Service、Repository／SQL 或外部服務；確認 CanSelect、GetGroupNo 生成、資料來源／owner、授權、逐筆結果、交易／部分成功／冪等及 RowsAffected。
- [ ] 確認實際資料物件後，再以可信 Oracle dictionary 或 PostgreSQL migrations 核對正式 schema；Form DTO 未透露表名，桌機無受保護 Oracle profile，未查 MESTEST 或猜 CREATE。DEV 合成 GetGroupNo／選取後不可再選只代表狀態模擬。
- [ ] THEIL Form 直接使用 HttpClient；DEV_SILVA 同 Form 使用 COM_MesApiClient wrapper。請以部署版本確認實際 HTTP client／runtime settings。

## HOME handoff：XX_PMCARRIERRECYCLEGROUP_THEIL PM_載具保養回收（2026-12-03）
- [x] 家用端修正 DEV 掃碼選取、身分切換、確認快照與資料一致性保護；局部型檢、獨立靜態複審及 app-browser 合成測試結果與版本見 [模組紀錄](docs/modules/PM/PM_載具保養回收功能_XX_PMCARRIERRECYCLEGROUP_THEIL.md)。正式 CarrierApi／資料交易仍待同版來源。
- [x] 公司端完成 [PM_載具保養回收規格](docs/modules/PM/PM_載具保養回收功能_XX_PMCARRIERRECYCLEGROUP_THEIL.md)與 /YMES/PM/CarrierRecycleGroup DEV；核對 THEIL Form／Designer 與 CarrierApi consumer 的候選、掃碼／雙擊選取及 POST DTO。
- [ ] 取得部署版 CarrierApi server project，核對 GetRecycleGroupCandidates／CreateRecycleGroup Controller、Service、Repository／SQL 或外部服務，確認 CanSelect 條件、GetGroupNo 生成、實際 side effect、資料來源／owner、權限、交易／部分成功／冪等及 RowsAffected。
- [ ] 來源確認實際資料物件後，再比對可信 Oracle dictionary／PostgreSQL migrations 並補家用端正式 schema／API handoff；Form DTO 未透露表名。公司端沒有受保護 Oracle profile，未查 MESTEST，未猜 CREATE。DEV 合成 GetGroupNo 與選取後不可再選只是狀態模擬。

## HOME handoff：XX_PMACCBATCHMAINTENANCE_THEIL PM_ACC 批次保養（2026-12-03）
- [x] 家用端修正 DEV 身分／環境切換、查詢變更後選取、確認快照與損壞／跨頁資料保護；局部型檢、獨立複審及 app-browser 合成測試已完成。家用端未找到同版 AccessoryApi server；搜尋範圍與測試詳見 [模組紀錄](docs/modules/PM/PM_ACC批次保養_XX_PMACCBATCHMAINTENANCE_THEIL.md)，正式 API／交易仍待來源。
- [x] 公司端完成 [PM_ACC 批次保養規格](docs/modules/PM/PM_ACC批次保養_XX_PMACCBATCHMAINTENANCE_THEIL.md)與 `/YMES/PM/AccBatchMaintenance` DEV；核對 THEIL Form／Designer 與 `AccessoryApi` consumer DTO／wsSYS parameters。
- [ ] 取得正式 `AccessoryApi` server repo／部署版本，核對 `GetGroupMaintenanceList`／`ConfirmGroupMaintenance` Controller、Service、Repository／SQL、backing store 或 SAP 外部呼叫、授權、交易、錯誤、部分成功／冪等、RowsAffected。`D:\TP-iMes`、`D:\iMES`、YMES `src/` 目前只見 Form client。
- [ ] 確認真實 side effect／DB object 後再核可信 Oracle dictionary 或 PostgreSQL migration；目前沒有 table 名，桌機無受保護 Oracle profile，未猜 CREATE。DEV 假設寫 `BeGroupMainten=Y` 和 `MaintenanceTime`，需由 server source 修正為準確行為。

## HOME handoff：XX_PMCARRIERBATCHMAINTENANCE_THEIL PM_載具批次保養（2026-12-03）
- [x] 家用端修正 DEV 跨身分／環境切換、篩選變更後的舊選取、目標確認及損壞／跨頁資料保護，並完成局部型檢、獨立複審與 app-browser 合成測試；結果與家用來源搜尋範圍見 [載具模組](docs/modules/PM/PM_載具批次保養_XX_PMCARRIERBATCHMAINTENANCE_THEIL.md)。正式 CarrierApi 尚缺來源及接線。
- [x] 公司端完成 [PM_載具批次保養規格](docs/modules/PM/PM_載具批次保養_XX_PMCARRIERBATCHMAINTENANCE_THEIL.md)與 `/YMES/PM/CarrierBatchMaintenance` DEV；核對 THEIL Form／Designer、consumer API DTO 及 wsSYS runtime parameters。
- [ ] 取得正式 `CarrierApi` server 專案／部署版本，核對 `GetGroupMaintenanceList`／`ConfirmGroupMaintenance` Controller、Service、Repository／SQL、backing store 或 SAP 外部呼叫、權限、交易、部分成功／冪等與 RowsAffected。`D:\TP-iMes`、`D:\iMES`、YMES `src/` 目前只見 Form consumer，沒有 server endpoint source。
- [ ] 確認實際 backing store 後再查可信 Oracle dictionary／PostgreSQL migration；目前 Form DTO 沒有 DB object 名，桌機沒有受保護 Oracle profile，未猜任何 CREATE SQL。DEV 假設 Confirm 寫 BeGroupMainten=Y 與 MaintenanceTime，需以 server source 改正。

## HOME handoff：PM_ACCSOPBATCH PM_ACC SOP 批次複製（2026-12-03）
- [x] 家用端修正 DEV 批次複製的跨帳號狀態、資料快照、損壞內容與鍵衝突防護，並修正合成日期預覽邊界；局部型檢、獨立複審與各版本 app-browser 合成操作紀錄見 [模組文件](docs/modules/PM/PM_ACC%20SOP%20批次複製_PM_ACCSOPBATCH.md)。未接正式 API，正式排程與交易仍待核。
- [x] lookup 的遠端 YMES 唯讀 catalog：`tblPMFrequencyBasis`、`tblPMSOPBasis`、`tblEQPEquipmentType` 在非系統 schema 均未找到；`tblSYSYearDefinitionBasis`、`tblEQPEquipmentBasis`、`tblEQPAccessoryBasis` 已存在，app 對設備主檔有 CRUD，對年度與配件主檔無表級 CRUD／欄級 SELECT、INSERT、UPDATE。三個現有表欄位目前均無 default，仍須與來源逐欄比對；未查業務列或改權限。缺的來源 DDL 已列公司 PM506／SS205 與設備類別待辦，不能用年度推測草稿或設備類別未附原生 DDL 的 PG 參考檔直接建表。
- [x] 家用端對 `XX_tblPMACCTypeSOPBasis`、`XX_tblPMACCMaintenancePlan`、`XX_tblPMACCMaintenancePlanLog` 已核 repo migrations/reference 與遠端 YMES PostgreSQL 唯讀 catalog；全 schema 精確及去底線同名表均不存在，repo 無三表可信 DDL，未查業務列或修改資料庫。原生 DDL／metadata 已列公司端既有待辦，取得前不猜 CREATE。
- [x] 公司端完成 [PM_ACCSOPBATCH 規格](docs/modules/PM/PM_ACC%20SOP%20批次複製_PM_ACCSOPBATCH.md)與 `/YMES/PM/AccSopBatchCopy` DEV；核對 THEIL Form／inline Designer、wsPM Service、clsPMBasis Core 與 XML helper。
- [ ] 先比對部署版 Form／Service：Form 送 `<eqpsop>`、Service 讀 `<accsop>`，照 repo 程式會把來源 SOP 清單讀成空表並仍回報 success。統一 XML／API DTO，拒絕空清單；成功與失敗逐 SOP 回報。
- [ ] 依可信 Oracle dictionary／既有 migration 核對 `XX_tblPMACCTypeSOPBasis`、`XX_tblPMACCMaintenancePlan`、`tblPMFrequencyBasis`、`tblSYSYearDefinitionBasis`、`tblPMSOPBasis` 及設備 lookup；確認完整欄位／byte-char、PK／UK／FK、index 順序、trigger 與頻率排程語意，再建立 CREATE-only migration。
- [ ] 正式 API 以來源 SOP ID 清單、目標年度與 PlanLaunchDate 計算；確認同年複製、重複提交、無活動設備／零日期、序號併發與逐 SOP 失敗策略。SOP 與計畫新增需交易化，家用端核部署 helper 的 rollback／partial commit。

## HOME handoff：PM_ACCSOP PM_ACC SOP 設定（2026-12-03）
- [x] 家用端已修正 DEV 入口切換時舊視窗與舊選取可能殘留的問題；局部型檢、獨立靜態複審與 app-browser 合成資料驗證結果及 SHA 見 [模組紀錄](docs/modules/PM/PM_ACC%20SOP%20設定_PM_ACCSOP.md)。尚未接正式 API。
- [x] 公司端完成 [PM_ACCSOP 規格](docs/modules/PM/PM_ACC%20SOP%20設定_PM_ACCSOP.md)與 /YMES/PM/AccSopBasis DEV；直接核對 THEIL Form／Def、wsPM Service／clsPMBasis Core、lookup 及計畫下游。
- [ ] 先確認部署版 THEIL.wsPM.EditACCTypeSOPBasis 是否仍將 clsPMBasis.EditACCTypeSOPBasis 呼叫註解；目前 repo Service 解析 DataStamp 後沒有執行更新，仍記 EventLog 並回傳 success。不得把此 success 當成資料已更新；確認部署版本並決定正式修正與回應契約。
- [ ] 取得 XX_tblPMACCTypeSOPBasis、XX_tblPMACCMaintenancePlan、XX_tblPMACCMaintenancePlanLog 可信 Oracle metadata，及核對既有 PostgreSQL migration／lookup live schema。桌機無受保護 Oracle profile，未連 MESTEST、未猜 CREATE。
- [ ] 正式新增／編輯以登入者取 Creator／Reviser；Editable fields 採參數化更新及 DataStamp／row-count 防併發。主清單搜尋限定 PMEQPSOPNo 並補分頁；WinForms 目前計算搜尋條件卻未傳 request。
- [ ] Delete 需原子執行 Plan Log 歸檔（ExecuteState=5、LogCreator／LogCreateDate）、刪活動計畫、刪 SOP 主檔；核實部署 ExecuteSQLNoneQuery_ChkRowCount 的 transaction、預期影響列數、rollback 與重複提交。
- [x] 普通 Copy 僅複製 SOP 設定並產生新 PMEQPSOPNo；Plan Data、PM_ACCPLANSET 與 PM_ACCSOPBATCH 為個別下游流程，PM_ACCSOPBATCH DEV 已接續完成。

## HOME handoff：PM_ACCPLANSET 保養計畫設定（2026-12-03）
- [x] 家用 DEV `9d24c6c9` 已補身分／環境、可見選取、目標與資料快照、日期及 storage 防護；局部型檢、獨立複審與禁網 app-browser 合成情境通過，包含隱藏勾選清除、指定配件移回、最終確認、空日期、工作日確認失效、切換身分及已有工單確認後展開。未配置的月底頻率及跨日長時間掛頁未驗；詳 [模組紀錄](docs/modules/PM/PM_ACC保養計畫設定_PM_ACCPLANSET.md)。正式 Service route、ACL、排程與交易仍待核。
- [x] 公司端完成 [PM_ACCPLANSET 規格](docs/modules/PM/PM_ACC保養計畫設定_PM_ACCPLANSET.md)及 /YMES/PM/AccMaintenancePlanSet DEV；核對 THEIL Form／inline Designer、THEIL／標準 Service／Core 與工作日 Core。
- [ ] 確認生產 InvokeSrv("wsPM.*") 對 CheckPlanWithWorkTime 的 Service assembly／DLL 路由及版本；THEIL 版本不執行 CheckWorkTime 篩選，標準版本用標準 GenPMCheckPlan 後才篩，兩者均未接 PlanLaunchDate／選取 ACC。確認正式契約再實作預覽／檢查 API。
- [ ] 從可信 Oracle metadata／既有 migration 核對 XX_tblPMACCTypeSOPBasis、XX_tblPMACCMaintenancePlan、XX_tblPMACCMaintenancePlanLog、tblPMFrequencyBasis、tblSYSYearDefinitionBasis、配件及工作日曆來源的 live schema、鍵、索引與 trigger。桌機無受保護 profile、未猜 CREATE。
- [ ] THEIL Core 對所選配件先刪同 SOP 活動列再插新列；零日期時仍會只刪不插。正式端預設拒絕空排程，並以原子交易涵蓋 SerialNo 預留與替換，明定舊列歷史、row-count、重複提交、併發與回滾。
- [ ] 驗證工作日判定（含 ACTUALTIME=0、週末、缺 calendar）、月末／閏年／年度邊界，以及預覽與實際生成使用同一契約；限制配件／產生列數並採參數化查詢。
- [x] 公司端未連 PostgreSQL、未實作正式 API／schema／migration／部署。PM_ACCSOP、PM_ACCSOPBATCH、PM_載具批次保養、PM_ACC 批次保養已接續完成；兩個保養回收功能已完成；PM_JACK 與 PM303 共用 frmPMWoFinish；公司端已將 PM_JACK 路由至既有 WorkOrderFinish 頁，不另複刻 UI。

## HOME handoff：PM_ACCPLANADJ 保養計畫調整（2026-12-03）
- [x] 家用 DEV 已補身分／環境切換、選中 SerialNo 的取消確認、快照及 storage 防護；單元件 vue-tsc、獨立複審與指定禁網 app-browser 合成情境通過。前版 `6ed4210a` 驗取消目標及切換，最新版 `5eff7a9c` 驗損壞 storage 拒絕覆蓋與身分切換，未將前版操作宣稱為新版全數重驗；詳 [模組紀錄](docs/modules/PM/PM_ACC保養計畫調整_PM_ACCPLANADJ.md)。正式 Service 路由、ACL／API、helper 及資料庫交易仍待核。
- [x] 公司端完成 [PM_ACCPLANADJ 規格](docs/modules/PM/PM_ACC保養計畫調整_PM_ACCPLANADJ.md)及 /YMES/PM/AccMaintenancePlanAdjust DEV 月曆／日期調整／取消互動；核對 THEIL Form／Def、標準 wsPM／Core 與 THEIL ACC Service／Core。
- [ ] 先確認生產 InvokeSrv("wsPM.*") 解析的 Service assembly／DLL 版本，以及正式 PM_ACCPLANADJ 的目標究竟是 Equipment PM 還是 Accessory PM。桌面 Form 呼叫 Load/Edit/MoveEQPMaintenancePlan（標準方法），而 THEIL ACC 專用 Load/Edit/MoveACCMaintenancePlan 目前未見 Form 呼叫；不要只按選單名稱決定資料表。
- [ ] 若確認設備路徑，核對 tblPMEQPMaintenancePlan／tblPMEQPMaintenancePlanLog live schema／migration；若確認配件路徑，核對 XX_tblPMACCMaintenancePlan／XX_tblPMACCMaintenancePlanLog。repo 無可信 Oracle DDL／metadata／CREATE-only，型別及鍵未猜。
- [ ] 正式日期調整需按使用者明確選取的 SerialNo 重新驗證並記 audit。取消前先比對部署 Core/helper：repo Core 排列為 insert Log、delete active、delete 同 SerialNo 全部 Log，且 repo 僅有註解版舊 helper 範例顯示順序交易。若部署 helper 同樣順序執行，新增 Log 會被最後一條命令刪掉；若已有同 SerialNo Log，預期影響列數 1 可能令整批 rollback。裁定正確保留歷史契約後，再設計參數化原子取消、row-count／冪等／併發保護。Form 的 Delete 固定傳當日第一筆 drPlan(0).SerialNo，API 不可照搬。
- [x] 公司端未連 PostgreSQL、未做正式 API／schema／migration／部署；Oracle profile 與可信 DDL 缺件已記錄。

## HOME handoff：PM099 PM_ACC 配件保養工單結案（2026-12-03）
- [x] DEV 結案元件 `cbf9060c` 隔離 app-browser 補驗 PM 單項完成後保留未完成明細及工單、只更新對應 Plan Log；REQ 整單進合成歷史且不更新 PM Plan Log。空白說明保留原值此次未確認，正式登入／ACL／API 與交易仍待驗；詳 [結案模組](docs/modules/PM/配件保養工單結案_PM099.md)。
- [x] 家用端唯讀 catalog 確認客製 PM_ACC 歷史主檔／明細等價表缺失，相關 DDL／metadata 已列公司待辦；DEV 已補身分、回報目標、storage 與重複鍵保護，局部型檢、獨立複審及指定禁網 app-browser 情境通過。版別及其他未驗分支見 [結案模組](docs/modules/PM/配件保養工單結案_PM099.md)；正式 API／授權／交易仍待完成。
- [x] 公司端完成 [PM_ACC 配件保養工單結案規格](docs/modules/PM/配件保養工單結案_PM099.md)及 `/YMES/PM/AccWorkOrderFinish` Vue DEV；已核對 THEIL Form／回報子窗／Service／Core。
- [ ] 先比對 `XX_tblPMACCWoBasis`、`XX_tblPMACCWoDetail`、`XX_tblPMACCMaintenancePlanLog` 及 `_HIS` 表 live schema／migration／部署版本；公司端沒有可信 Oracle DDL／metadata，也未產生猜測 CREATE SQL。
- [ ] 正式 API 以登入身分作 Executor，重新驗證 IssueState=2、指定 WOType／WONo 與每筆 WOStatus=2；PM Order 需以 SerialNo 更新恰一筆 Plan Log 為 ExecuteState=4，REQ 不更新。將明細回報、Plan Log 與達成條件的歷史搬移置於同一交易，確保 row-count、重複請求與失敗回滾一致；來源目前是分開呼叫，需先核 Core helper 交易行為。
- [ ] 保留 WinForms 特殊行為：FinishedDate 早於 ReleaseDate 只提示仍可送出；整張回報共用時間／ExecuteDesc；Plan Log 條件只用 SerialNo。正式端補交易鎖定／唯一性及併發錯誤處理。
- [x] 公司端未連 PostgreSQL、未實作正式 API/schema、未做 migration／部署；PM_ACC DDL 缺件已記錄。

## HOME handoff：PM099 PM_ACC 配件保養工單開立（2026-12-03）
- [x] 家用端已唯讀盤點 PM_ACC 現行主檔、明細、計畫、Plan Log 及 SOP 候選等價名稱；缺失與來源限制見 [開立模組](docs/modules/PM/配件保養工單開立_PM099.md)。DEV 的身分、目標選取、核准、storage 與重複鍵防護已完成局部型檢、獨立複審及分版本禁網 app-browser 指定情境；正式 API／權限／交易仍待完成。
- [x] 公司端完成 [PM_ACC 配件保養工單開立規格](docs/modules/PM/配件保養工單開立_PM099.md)及 `/YMES/PM/AccWorkOrderBasis` Vue DEV；已核對 THEIL Form／子窗／Service／Core 與通用 PM Service／Core。
- [ ] 優先核對部署版本是否有 View、Trigger 或客製路由讓 THEIL `XX_tblPMACC...` 資料可由通用 `wsPM.ApprovePMWoBasis`、`DelPMWoBasis`、`EditPMWoDetail`、`DelPMWoDetail` 更新。靜態標準 Core SQL 指向 `tblPMWoBasis`／`tblPMWoDetail`；不要將其直接接成 PM_ACC API。
- [ ] 比對 `XX_tblPMACCWoBasis`、`XX_tblPMACCWoDetail`、`xx_tblpmaccmaintenanceplan`、`xx_tblpmaccmaintenanceplanlog` 及配件 SOP lookup 的 live schema／既有 migration 與 Oracle metadata。來源只證實程式使用欄位，未提供型別、PK／FK、索引 DDL；不要由欄位清單猜 CREATE。
- [ ] 正式新增 API 需在交易內區分 PM（主檔狀態 2、明細 1、plan log ExecuteState=2、移除來源計畫）與 REQ（主檔狀態 0、明細 0、不寫 plan log）；確認 row count、併發計畫重複開單、核准工作流程、刪除後計畫復原／log 規則及操作記錄。
- [x] 公司端未連 PostgreSQL、未實作正式 API/schema、未做 migration／部署；Oracle MESTEST 仍待公司桌機安全配置唯讀 profile 後查 metadata。公司端接續清冊 `XX_PMACC_WOFINISH` 配件保養工單結案。

## HOME handoff：PM099 PM_ACC 配件保養工單下線（2026-12-03）
- [x] 家用端已唯讀盤點 PM_ACC 及 SOP 候選等價名稱；缺失與來源限制見 [下線模組](docs/modules/PM/配件保養工單下線_PM099.md)。DEV 的焦點與勾選合併、Release All、身分、storage 及重複鍵防護已完成局部型檢、獨立複審與分版本禁網 app-browser 指定情境；REQ 與正式 API／權限／交易仍待驗。
- [x] 公司端完成 [PM_ACC 配件保養工單下線規格](docs/modules/PM/配件保養工單下線_PM099.md)及 `/YMES/PM/AccWorkOrderRelease` Vue DEV；已直接核對 THEIL Form／Designer、`THEIL.wsPM` Service、`clsPMBasis` Core。
- [ ] 家用端核對 `XX_tblPMACCWoBasis`、`XX_tblPMACCWoDetail`、`xx_tblpmaccmaintenanceplanlog` live schema／現有 migration，並確認 SOP Basis／Item／Tool／Substitution 表與既有 API。來源只證實表名與查詢／更新欄位，沒有型別、長度、PK／index DDL；不要直接由欄位清單猜 CREATE SQL。
- [ ] 正式 API 需固定 IssueState=2 且有 WOStatus=1 明細、查詢支援工單／Creator／類型／建立日期；Release transaction 重新驗證狀態，更新 detail 為 2，PM Order 同步 plan log ExecuteState=3，REQ Order 不更新；回報 row-count／併發衝突及 EventLog。
- [x] 公司端沒有使用 PostgreSQL、沒有實作正式 API/schema、沒有可用受保護 Oracle profile；未連 MESTEST、未猜 CREATE SQL。`XX_PMACC_WOBASIS` 開立已接續完成；目前公司端再處理 `XX_PMACC_WOFINISH` 結案。家用端仍只負責 PostgreSQL/API/schema/migration/部署。

## HOME handoff：CUSRECEIVE 原始碼缺件、接續 PM（2026-12-03）
- [x] 公司端已盤點清冊 `CUSRECEIVE`／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL.dll`，在 `D:\TP-iMes` 與 `D:\iMES` 全樹均未找到；沒有可核對 Service／Core，未以其他收料功能猜 UI／DDL。詳 [來源盤點](docs/modules/INV/收料_CUSRECEIVE_來源盤點.md)。取得同版來源後再補做。
- [x] 當時依清冊接續 PM `XX_PMACC_WOBASISRELEASE`；後續已找到 THEIL 專屬來源並完成交接，詳上方 PM099 handoff。家用端仍只處理 PostgreSQL/API/schema 工作。

## HOME handoff：ACC STATE CHANGE DESCRIPTION 公司端 DEV 完成（2026-12-03）
- [x] 家用端唯讀盤點原因表、權限候選與共用表／app 權限；缺件已列公司待辦。DEV 身分／環境及原因選取保護完成局部型檢與分版本禁網 app-browser 指定情境，範圍見 [EMS 模組](docs/modules/EMS/配件狀態變更原因輸入_ACC_STATE_CHANGE_DESCRIPTION.md)；正式權限、資料及交易仍未完成。
- [x] 公司端完成 [配件狀態變更原因輸入](docs/modules/EMS/配件狀態變更原因輸入_ACC_STATE_CHANGE_DESCRIPTION.md)，直接核對配件狀態監控呼叫端、WinForms、Service、Core，並完成只用 DEV 假資料的原因子窗預覽。
- [ ] 家用端核對 `TBLEMSACCESSORYREASONS` live schema／DDL，確認登入者目標狀態權限、配件分類及 expected-current-state compare；狀態目前列、舊狀態 Log、原因明細需單一可回復交易，並確認 timeout 後的 idempotency／requery。共用 Core helper 交易實作尚未確認。
- [x] 公司端沿用 repo 既有 TBLEQPACCESSORYBASIS／TBLEMSACCESSORYSTATE／LOG、TBLEQPACCSTATEBASIS、QC Reason Basis／SubType Oracle source DDL；缺失的 `TBLEMSACCESSORYREASONS` 未猜 CREATE。桌機無受保護 Oracle profile，本次未連 MESTEST；未連 PostgreSQL、未實作正式 API/schema。
- [x] INV `CUSRECEIVE` 來源缺件已獨立記錄；公司端接續有來源的 PM `XX_PMACC_WOBASISRELEASE`。

## HOME handoff：BR_L_COOS_GEN 公司端 DEV 完成（2026-12-03）
- [x] 家用端已補 DEV 身分／環境切換清場、已回貨零件禁編、零價確認快照與數量驗證；`00d8a7d` 局部型檢、獨立靜態複審及禁網 app-browser 指定合成情境通過，詳 [BR 模組](docs/modules/WIP/BR_L_COOS_GEN_外包回貨商務規則.md)。僅驗假 ERP／MES；正式權限、LotStamp、ERP 冪等／對帳、回貨交易及逐批轉站仍待完成。
- [x] 公司端已核對 BR 外包回貨 Form、`WP_OSReturnComponent` 子窗、`wsWIP`／`clsLot`，完成純 DEV 頁與規格：[BR_L_COOS_GEN](docs/modules/WIP/BR_L_COOS_GEN_外包回貨商務規則.md)。ERP／MES／PostgreSQL 均未呼叫。
- [ ] 先核既有 WP401–WP403 live schema／API，再檢視 BR 另外涉及的批次、元件、Log、reverse、resource、scrap 與轉站表；不由 Core SQL 猜 CREATE。正式回貨須重查 LotStamp／狀態、驗證數量守恆，並明定 ERP 冪等／對帳、MES 回貨交易及逐批轉站結果。
- [ ] 桌機本次沒有受保護 Oracle profile，未取得其餘表的 MESTEST DDL；待公司端安全配置 profile 後，只讀查 metadata 並補 handoff。家用端繼續負責 PostgreSQL/API/schema/migration/部署與正式驗收。
- [x] EMS `ACC STATE CHANGE DESCRIPTION` 已完成公司端 DEV handoff；INV `CUSRECEIVE` 缺件亦已記錄，公司端接續 PM `XX_PMACC_WOBASISRELEASE`。

## HOME PRD PDCUSTOMERDEVICE 歷史缺件通知已解決（2026-12-03）
- [x] 原先缺件結論僅因未查 CSiMES Git 歷史；已找到 `frmCustomerDevice`／Designer、`wsTHEIL_Acer.wsPRD` Service、`MEStc_THEIL_Acer.clsProduct` Core，並完成 DEV／規格。詳頂端最新 handoff。
- [x] 原先接續的 `BR_L_COOS_GEN` 已完成 handoff；家用端只負責 PostgreSQL/API/schema 工作。

## HOME PRD PD_BATCHMODIFYAREA 產品作業區域批次修改 handoff（2026-12-03）
- [x] DEV 的 OPNO／身分／環境變更清場與確認目標快照已補強；元件 `9def7738` 通過局部型檢、獨立複審及禁網 app-browser 指定合成操作，包含三列結果、取消／確認、修改條件及切使用者／DEV；詳 [模組紀錄](docs/modules/PRD/產品作業區域批次修改_PD_BATCHMODIFYAREA.md)。DEV 確認窗及三筆模擬結果不證明正式 API 實際更新範圍，handler、授權與跨版本規則仍待核。
- [x] 公司端完成 [PD_BATCHMODIFYAREA 規格](docs/modules/PRD/產品作業區域批次修改_PD_BATCHMODIFYAREA.md)及 `/YMES/PRD/BatchModifyArea` Vue DEV 假資料頁；核對 Form／Designer、`BatchModifyAreaApiClient.vb`、Grid helper 與 README。
- [ ] WinForms client 只呼叫三個設定式 API：`THEIL_PRD_BATCH_MODIFY_AREA_GET_AREA_LIST`（`areaNos`）、`THEIL_PRD_BATCH_MODIFY_AREA_GET_AREA_OPNO_LIST`（`OpNo` → `productNo/productVersion`）、`THEIL_PRD_BATCH_MODIFY_AREA_MODIFY_AREA`（`OpNo`,`AreaNo`）。本機來源樹僅有 client／README，未找到 endpoint handler、SQL、Service/Core 業務實作；需在實際設定／後端 repo 核對 endpoint URL 與版本。
- [ ] Update request 不含 PRODUCTNO／PRODUCTVERSION／selected rows；請確認實際更新的 row scope、跨版本規則及目標表，再決定是否需要 schema。不得由此 handoff 臆造表名或 CREATE SQL。
- [ ] 家用端實作或接續既有 API 時，加入登入者／FunctionKey 授權、參數化 OPNO／AREANO、AREANO 有效性檢查、交易與 rollback、affected-row／部分失敗回報及成功後重查；確認空結果、重複列及併發行為。
- [ ] 公司端沒有透過此功能連 Oracle/API/PostgreSQL，也沒有受保護 Oracle profile；正式 schema／API／migration／部署與驗收仍由家用端負責。

## HOME PRD GBOM 資料匯出 handoff（2026-12-03）
- [x] 家用端 DEV 已補選取／明細範圍、查詢條件失效及身分／環境 gate，局部型檢、單元件 production build、獨立複審與指定禁網 app-browser 情境通過，見 [GBOM 模組](docs/modules/PRD/產品GBOM資料匯出_PRDGBOMEXPORT_OLD.md)；合成 CSV 不代表原生 Excel 或正式查詢／授權。
- [x] 公司端完成 [GBOM 匯出規格](docs/modules/PRD/產品GBOM資料匯出_PRDGBOMEXPORT_OLD.md)與 `/YMES/PRD/GbomExport` DEV 假資料頁。`PRDGBOMEXPORT_OLD`／`PRDGBOMEXPORT` 共用 `frmGBOMEx`／`UR_GBOMEx.dll`；舊選單啟動器呼叫 `WIPGBOMExport.exe`。
- [ ] 啟動器及子程式 `.vb/.cs` 原始碼未找到；目前只有部署 DLL／EXE／PDB metadata／IL。獨立程式直接使用 Oracle ODP.NET、無可核實 Service／Core；完整 SQL、物件名稱、全部欄位及可信 DDL／metadata 未確認。取得同版完整查詢前不要猜表、CREATE-only schema 或 API 欄位契約；此功能本身不需新增資料表。
- [ ] 由同版原始碼／受控版本完整還原主／明細查詢與 ClosedXML Excel 輸出格式；完成授權、固定 allowlist、參數化 read-only API，保留單筆／批次結果、分頁／批次上限及每筆狀態。不要把舊桌面程式中的 DB 連線字串帶入 Web/API。
- [ ] 舊啟動器及子程式含硬編碼 FTP／Oracle 連線憑證；一個 FTP literal 曾意外出現在公司端本地工具輸出，沒有提交 repo，應視為已曝光並儘速輪替。Oracle 連線字串未輸出或使用。正式版移除明文 FTP／桌面直連；Oracle profile／DDL 未提供，公司端未連資料庫。
- [x] 公司端未連 YMES PostgreSQL、未做正式 API/schema／migration／部署。PD_BATCHMODIFYAREA、PDCUSTOMERDEVICE、BR_L_COOS_GEN 與 ACC handoff 已完成；CUSRECEIVE 舊缺件結論待 CSiMES 歷史複查。PM `XX_PMACC_WOBASISRELEASE` 已完成。

## HOME PDI01 產品設備限制維護 handoff（2026-12-03）
- [x] DEV 設備選取、配件父列與身分／環境清場、儲存錯誤及合成 Accessory Group No 保存已補強；局部型檢、獨立複審和指定隔離 app-browser 情境通過，測試版別及限制見 PDI01 模組。正式 API／來源 schema 尚未驗證，未部署。
- [x] 2026-12-03 家用端 PPK／SSH 對 PostgreSQL `ymes`（system ID `7483802566828922547`）只讀核查：全 schema 找不到 `tblPRDEquipmentRelease`、`tblPRDEquipmentReleaseLog`、`tblPRDAccessoryRelease`、`tblPRDAccessoryReleaseLog` 的同名或去底線等價 relation/type；repo 尚無四表可信 DDL，不能憑 IL 欄位建立。因 Release 表不存在，`ACCLevel` 實際型別／預設不能從家用端推定，須公司提供同版原生 DDL／metadata 及交易語意。未讀業務列、未修改遠端；正式 API／權限仍未完成。
- [x] 公司端完成 [PDI01 規格](docs/modules/PRD/產品設備限制維護_PDI01.md)及 Vue DEV 假資料頁；反射部署 UI／Service／Core DLL 與 Core IL。Form `.vb/.cs` 原始碼未找到，UI 部分方法本文受 `COM_Search` 相依組件限制，缺漏已列明。
- [ ] 先取得同版 Oracle 原生 DDL／完整 metadata：`tblPRDEquipmentRelease`、`tblPRDEquipmentReleaseLog`、`tblPRDAccessoryRelease`、`tblPRDAccessoryReleaseLog`。桌機無受保護 Oracle profile，未猜 CREATE。
- [ ] 唯讀核對 YMES live schema／migrations／writers／constraints／indexes／triggers；確認設備限制鍵、ACCLevel optional column、IssueState 值、`*`、Qty／AccGroupNo 及 log State 對照。
- [ ] 實作登入與 PDI01 FunctionKey 授權的查詢／lookup、群組 Add／Edit／Delete 與兩種 log 原子交易；Edit 的 customer/device/OP 範圍刪除後須完整重建 DataTable，Delete 需同步記錄及刪配件子列。
- [ ] 核實配件 Release 單列刪除鍵、ACCLevel 版本分支、IssueState、Approve workflow；`SetAccessoryReleaseIssueState` 僅按 CustomerNo／DeviceNo 更新的影響範圍須確認。另查 `CopyAccessoryRelease` 的呼叫入口、目標覆寫、交易回復政策。
- [ ] 公司端未連 PostgreSQL、未做正式 API/schema；正式 schema／API／migration／部署／驗收由家用端負責。其後 GBOM 匯出 DEV handoff 已完成，詳本檔上方。

## HOME PDI03 配件群組維護作業 handoff（2026-12-03）
- [x] DEV 元件已補登入身分／環境切換清場、明確選取、storage 寫入失敗防護、群組快照及替代關聯一致性；局部型檢、單元件 production build、獨立複審與指定隔離 app-browser 情境通過，詳細版別及未驗範圍見 PDI03 模組。僅合成資料，未部署正式功能。
- [x] 2026-12-03 家用端 PPK／SSH 對 PostgreSQL `ymes`（system ID `7483802566828922547`）只讀核查：全 schema 找不到 `tblPRDAccessoryGroup`、`tblPRDAccessoryGroup_Sub`、`tblPRDAccessoryRelease` 的同名或去底線等價 relation/type；repo 尚無三表可信 DDL，須公司補同版來源，不可依 IL 欄位推建。`"YMES".tbleqpaccessorycategory`、`tbleqpaccessorytype`、`tbleqpaccessorybasis` 均已存在、owner postgres、`ymes_app` 表 SELECT 均為 false；三者 Oracle source DDL／PG reference 已在 repo，前兩者分別有 0162／0158 migration，切勿重建或重索已交 DDL。正式讀取仍須先核實 Function／資料範圍權限；未讀業務列、未修改遠端。
- [x] 公司端完成 [PDI03 規格](docs/modules/PRD/配件群組維護作業_PDI03.md)及 Vue DEV 假資料頁；以 32 位元 PowerShell 5.1 反射部署 UI／Service／Core DLL 與 IL SQL 字串。原始 Form／Designer `.vb/.cs` 未找到，規格已區分 binary evidence 與缺失來源。
- [ ] 先取得可信同版 Oracle DDL／metadata：`tblPRDAccessoryGroup`、`tblPRDAccessoryGroup_Sub`、`tblPRDAccessoryRelease` 與 EQP 分類／類型／配件 lookup。公司桌機沒有受保護 Oracle profile；不得由 INSERT／SELECT 欄位推測 PostgreSQL CREATE。
- [ ] 唯讀核對 YMES live schema、migrations、writers、PK／unique／FK／indexes／triggers；確認群組識別鍵、`AccessoryNo='*'`、Qty／Category 欄位、替代配件去重及既有 Release 參照。
- [ ] 設計 FunctionKey 授權 API：群組查詢與 lookup、交易式 Add／Edit、Copy、server-side Release 引用守門 Delete、多筆替代類型增刪；確認 Edit 先刪後加的 rollback／併發語意、Delete 對替代列的孤兒處理，以及 `ApproveAccessoryGroup` 共用簽核交易與狀態碼。
- [ ] PDI03 正式 schema／API／migration／部署與驗收由家用端負責；公司端未連 PostgreSQL。PDI01、GBOM 匯出、PD_BATCHMODIFYAREA、PDCUSTOMERDEVICE、BR 外包回貨與 ACC 原因輸入 handoff 已記錄；公司端會在本次交接後續查 CUSRECEIVE Git 歷史。

## HOME 完整前端建置待驗（2026-12-03）
- [ ] 本次 `npm.cmd run build` 的完整 `vue-tsc --noEmit` 在預設約 2 GB heap 與 `NODE_OPTIONS=--max-old-space-size=4096` 的 4 GB heap 均發生 V8 heap OOM；4 GB 嘗試執行約 436 秒後失敗。局部元件型檢已通過，獨立 `npm.cmd exec vite build` 成功，但兩者都不等於完整 `npm.cmd run build` 通過。
- [ ] 目前 `web/` 沒有提交 npm lockfile，完整相依版本尚未鎖定；後續需固定來源版本、Node／完整相依環境，在具足夠記憶體的環境重新執行原有全量 `vue-tsc --noEmit && vite build`，記錄退出碼與來源／產物版本。不得以局部型檢或單獨 Vite 成功取代全量型別驗證。

## HOME OPP01 晶圓測試法則設定 handoff（2026-12-03）
- [x] 家用 PPK／SSH 唯讀指定 ymes 全非系統 schema 的 relation/type：`TBL_CPOPCONTROLRULE`、`TBL_CPOPCONTROLRULECONDITION`、`TBL_CPDEFAULTRULEBASIS` 同名及去底線等價物均未見；未讀業務列或修改遠端，不涵蓋外部 DB。缺可信 DDL 已列公司待辦。
- [x] OPP01 DEV 選取、身分／環境切換、刪除確認、storage 失敗與合成數量驗證候選 `2709c10c` 通過局部型檢、獨立複審及指定 app-browser 假資料情境；非跨分頁原子 CAS、非正式 API／登入／ACL。詳 [OPP01 模組](docs/modules/OP/晶圓測試法則設定_OPP01.md)。
- [x] 公司端完成 [OPP01 規格](docs/modules/OP/晶圓測試法則設定_OPP01.md)與 Vue DEV 假資料頁；直接核對 CP WinForms／Service／Core 原始碼。共用 TBLOPCONTROLRULE 沿用 OP101 DDL，CP extension／condition／default-basis 缺可信 Oracle DDL；公司端未連 PostgreSQL、未做正式 API/schema。
- [ ] 先取得可信同版 TBL_CPOPCONTROLRULE、TBL_CPOPCONTROLRULECONDITION、TBL_CPDEFAULTRULEBASIS Oracle DDL／metadata。家用端唯讀核對 YMES schema、migrations、writers、constraints／indexes／triggers；不要依 Core INSERT 欄位推 CREATE，也不要重建共用 tblopcontrolrule。
- [ ] 設計登入及 OPP01 FunctionKey 權限保護的 RuleClass=1 查詢、Default Rule Basis lookup、conditions、Add／Update／Delete API。Create／Update／Delete 對共用主表、CP extension、條件明細要有單一可回復交易及明確 concurrency；RuleNo 參數化等值查詢。
- [ ] 核實來源疑點：AddOPControlRule_CP 寫 RuleSource 的條件錯用 Description；UpdOPControlRule_CP 雖收到 CreateDate，呼叫 Add 時未傳入；多筆刪除在第一個錯誤即停止且保留先前成功列。確認共用 helper rollback／transaction 後決定正式行為。
- [ ] General Rule DTO 以可信 Default Rule Basis metadata／DataSet schema 定欄位與替換規則，腳本只保存、不執行；由家用端負責 PostgreSQL live schema、migration、正式 API、部署及驗收。

## HOME OPI01 集成電路測試法則設定 handoff（2026-12-03）
- [x] 0171 已建立 `"YMES".tblopcontrolrule` 共用空表（15 欄、RuleNo PK、5 個 default），postcheck 通過、未授 app 表權限、四服務 ID／狀態不變；前置備份已完整解碼及核 SHA、尚未還原演練。精確備份與限制見 [OP101 模組](docs/modules/OP/作業站法則設定.md)。不要重跑 0171；正式 API／權限仍未完成。
- [ ] 0171 原手動 rollback 未明確拒絕 PK index／rowtype／array 的間接入向依賴；已準備補 guard 的本機候選（SHA-256 `1645047d21ff74dcf1ba5179fd069032609d93eb490a289324a31ce5895e388b`），已獨立靜態複審及本機 PG14 合成正反測；含 TOAST 的空表回滾成功，額外依賴及非空拒絕，隔離叢集已清理，不代表正式回滾。人工回滾前仍須核對備份、實際消費者與依賴；不得對正式表執行候選測試。
- [x] 建表前唯讀盤點：OPI01 三張 FT 專用表同名／底線等價 relation 和 type 在該資料庫各 schema 均未見；來源 DDL／metadata 仍待公司提供，未讀業務列，不以其他 FT 作業站指派表代替。
- [x] OPI01 DEV 選取、刪除確認與 DEV／使用者切換清場已修；最終 `77098d39` 局部型檢、獨立複審及指定 app-browser 合成情境通過。localStorage 檢查不是跨分頁原子 CAS；正式 API、登入／ACL 尚未驗。詳 [OPI01 模組](docs/modules/OP/集成電路測試法則設定.md)。
- [x] 公司端完成 [OPI01 規格](docs/modules/OP/集成電路測試法則設定.md)及 Vue DEV 假資料頁。WinForms／Service／Core 專用原始碼缺席；已分析部署 DLL metadata／IL，確認共用 `TBLOPCONTROLRULE` 與 FT rule/condition/default-basis 表關係。公司端未連 PostgreSQL、未做正式 API/schema。
- [ ] 先取得並核對同版 `TBL_FTOPCONTROLRULE`、`TBL_FTOPCONTROLRULECONDITION`、`TBL_FTDEFAULTRULEBASIS` Oracle 原生 DDL／columns／nullable/default／PK／UK／FK／index／trigger；資料字典缺件前不要由 Service 欄位或 `TBL_FTOPRULE` 反推 CREATE。現有 `TBLOPCONTROLRULE` DDL／CREATE 沿用 OP101，不重交。
- [ ] 唯讀盤點 YMES 全 schema、migrations、writers 與 grants；確認 FT extension 與 shared rule 的 keys、condition item 排序、DefaultRuleBasis response 欄位，再建立必要 CREATE-only migration。
- [ ] 實作登入及 OPI01 FunctionKey 權限保護的 RuleNo 清單、Default Rule Basis lookup、conditions 明細、Add／Update／Delete API；共用主表、FT extension 與 conditions 需符合可恢復交易語意。確認 DefineType／RuleSource 與 General Rule／Rule Script 的 legacy payload／腳本轉換後再定 DTO；腳本只保存不執行。
- [ ] 更新家用端驗收紀錄；Production schema/API 實作由家用端負責，公司端只在 DEV 假資料模式驗收。

## HOME OP104 作業站主檔公司端更新（2026-12-03）
- [x] OP104 真 controller 的新增／修改／核准／刪除要求非空 NameIdentifier，缺失／空白 401 且不呼叫 repository；GET 與其他模組未加相同 guard。真 MVC／假認證／sentinel 合成 23 項通過，主代理另重跑全部通過；4196 browser 驗 missing／blank／name POST 401 且 repo 增量 0、valid 201 actor QA-USER、missing GET 200。wip_next 靜態複審無本次阻擋；未連 DB、未驗真 cookie／Function ACL／正式 audit 或部署，詳模組。
- [x] 家用端已修 OP104 環境切換、查詢結果、選取與重查失敗防護；最終 `55b7d1f` 通過局部型檢、獨立複審與指定 app-browser 合成情境，未部署。測試版別與範圍見 [OP104 模組](docs/modules/OP/作業站主檔.md)。
- [x] App 傳 userNo 與記憶體登入世代；OP104 使用者／登入世代或環境切換清場，舊表單 history 不得跨 context 恢復。正式新增／修改回應不確定時禁止直接重送，重查失敗持續鎖定、成功後仍提醒核對原站與條件。真元件／假 API 的指定 app-browser 情境、局部型檢及獨立複審通過，版別及範圍見 OP104 模組；未驗真 cookie／ACL、其他分頁直接改 cookie 或伺服器冪等，未部署。
- [x] 公司端已完成 OP104 主清單 Vue DEV 本機假資料與互動補強：查詢、狀態篩選、多選核准／刪除、Add／Edit／Copy、OPType／PSNo DEV lookup，以及非 0 IssueState 僅允許工時／批量／等待時間修改；沒有連 PostgreSQL 或實作正式 API。
- [ ] 家用端正式 API／schema 按 [OP104 規格](docs/modules/OP/作業站主檔.md)與既有 OP105 待辦比對；保留 `TBLOPGROUPDETAIL` 引用刪除阻擋、IssueState 差異、DataStamp、CPass／SPC 核准檢查與交易語意。既有 Oracle source DDL／CREATE reference 不重交。
- [x] 公司端 OPI01、OPP01、PDI03、PDI01、GBOM 匯出、PD_BATCHMODIFYAREA 與 PDCUSTOMERDEVICE 規格／DEV handoff 已完成。CUSRECEIVE 歷史來源待複查；BR 外包回貨與 ACC 原因輸入 handoff 已記錄。家用端仍依本 TODO 負責 PostgreSQL、schema、正式 API、migration 與部署；PM `XX_PMACC_WOBASISRELEASE` 已完成。

## HOME ISU IU202 簽核記錄查詢 handoff（2026-12-03）

- [x] 家用 PPK／SSH 唯讀指定 ymes 全 schema：IssueJobLog／LogDetail 同名及去底線等價 relation／type 均未見；repo 無可信來源 DDL，公司待辦已有補件。未讀業務列、不涵蓋外部 DB。
- [x] DEV 的條件變更與明細失效、雙日期驗證、並行明細 key、身份／環境 reset 已修；局部型檢、獨立靜態複審與隔離合成資料 app-browser 指定情境通過，詳模組。正式 API、資料 ACL 與原生時間精度仍待驗。

- [ ] Pull 最新 main，閱讀 [IU202 規格](docs/modules/ISU/簽核記錄查詢_IU202.md)。公司端已核對 `frmIssueLog`／Service／Core 並完成唯讀 Vue DEV；未連 PostgreSQL、未做正式 API/schema 或執行 DDL。
- [ ] 唯讀盤點 YMES 全 schema／views／migrations／writers／owner-grant／PK／unique／FK／index／trigger 與 `tblisuissuejoblog`／`tblisuissuejoblogdetail` 同名或底線等價 relation。公司端缺可信 Oracle DDL／metadata，不能從程式欄位反推完整 CREATE；取得可信來源後再決定是否新增 CREATE-only migration。
- [ ] 設計唯讀主查詢 API：IssueMasterNo／IssueNo／JobNo／Creator 精確條件，CreateDate／FinishDate 分開區間，參數化、穩定排序、分頁／上限與日期跨度限制。先決定 Creator 查詢的登入角色／資料範圍 ACL；Form 可輸入 Creator 不等於所有帳號都可看全域記錄。
- [ ] 設計 JobLogDetail 明細 API，先驗證主記錄位於呼叫者授權範圍，再回傳 JobSerialNo／UserNo／Description／CheckInDate／IssueGroupNo／IssueState 並排序；防止 IssueMasterNo IDOR。確認 NULL FinishDate 及狀態 -1／0／1 顯示語意。
- [ ] 未取得可信同版 `TBLISUISSUEJOBLOG`／`TBLISUISSUEJOBLOGDETAIL` DDL／metadata 並比對 live catalog 前，不建立 IU202 migration；公司端補件列於公司待辦。公司端 PDI01 已 handoff，接續 PRD GBOM Export 檢查。

## HOME ISU IU203 送簽者資料查詢 handoff（2026-12-03）
- [ ] DEV 查詢條件快照／身份隔離／日期驗證、Detail 快照與並行 Waiting key 已修；局部型檢、獨立複審與指定合成 app-browser 操作的版本範圍見 [IU203 模組](docs/modules/ISU/送簽者資料查詢_IU203.md)。日期邊界與新版完整回歸、正式 Creator／Detail ACL 及 DB/API 仍待驗。
- [ ] PPK／SSH 唯讀 ymes 全 schema：IssueJobLog／LogDetail／JobStateDetail 同名及去底線 relation／type 均未見，repo 缺可信 DDL；未讀業務列或查外部 DB，正式 Detail 的 Creator 驗證及資料 ACL 仍待設計。詳 [IU203 模組](docs/modules/ISU/送簽者資料查詢_IU203.md)。
- [ ] Pull 最新 main，閱讀 [IU203 規格](docs/modules/ISU/送簽者資料查詢_IU203.md)。公司端已核對 `frmCreatorIssue`／Detail／Service／Core 並完成 Vue DEV；未連 PostgreSQL、未做正式 API/schema、未執行 DDL。
- [ ] 唯讀核對 YMES 全 schema／views／migrations／writers／owner-grant／PK／unique／FK／index／trigger 與 `tblisuissuejoblog`／`tblisuissuejoblogdetail`／`tblisuissuejobstatedetail` 等價 relation；公司端 repo 未找到可信 Oracle DDL／metadata，不可由 C# SELECT 欄位反推完整 CREATE。
- [ ] 唯讀 API 以登入 session 固定 Creator，IssueMasterNo／IssueNo／JobNo 完全相等；CreateDate／FinishDate 各自支援無日期、單邊與雙邊 inclusive 區間，保留單邊 2000／3000 邊界與迄日 23:59:59。使用參數化查詢、分頁／上限與資料 ACL。
- [ ] Detail 依授權主檔讀 Done JobLogDetail 和 Waiting JobStateDetail；以 IssueMasterNo 查詢前必須驗 Creator 屬於 session user，正式端須防止 IDOR；處理 FinishDate NULL、IssueState -1／0／1。
- [ ] 同版 Oracle DDL／metadata 取得並比對 live schema 前不建 migration；公司端下一項依清冊 ISU IU202「簽核記錄查詢」。

## HOME ISU IU201 簽核狀態查詢 handoff（2026-12-03）

- [x] PPK／SSH 唯讀確認 ymes 全 schema 未見 IssueJobState／StateDetail 同名及去底線等價 relation／type；repo 缺可信來源 DDL，已列公司待辦，不可猜建表；未讀業務列，不涵蓋外部 DB。詳 [IU201 模組](docs/modules/ISU/簽核狀態查詢_IU201.md)。
- [x] DEV 查詢條件變更提示與清選取、日期驗證及身分／環境重置已修；局部型檢、獨立靜態複審與隔離合成資料 app-browser 指定情境通過，實測範圍詳模組；正式 API／真實資料仍待驗。

- [ ] Pull 最新 main，閱讀 [IU201 規格](docs/modules/ISU/簽核狀態查詢_IU201.md)。公司端已核對 `frmIssueState`／Service／Core 並完成 Vue DEV；未連 PostgreSQL、未做正式 API/schema、未執行 DDL。
- [ ] 唯讀核對 YMES 全 schema／views／migrations／writers／owner-grant／PK／unique／FK／index／trigger 與 `tblisuissuejobstate`／`tblisuissuejobstatedetail` 同名或底線等價 relation。公司端沒有可信 Oracle DDL／metadata，不可由程式 SQL 反推完整 CREATE；確認缺表且取得可信來源後才擬 CREATE-only migration。
- [ ] 做唯讀 API 查詢與 DTO：IssueMasterNo／IssueNo／JobNo／Creator 完全相等，CreateDate 可無日期、單邊或雙邊；保留來源單邊 2000／3000 邊界、EndCreateDate 當日 23:59:59、Priority 升冪及全節點明細 JobSerialNo 排序。參數化、依登入身分授權，增加分頁／上限，不可暴露未授權欄位。
- [ ] 明確 IU201 是 `IssueJobState` 現況資料；不可混成已結束歷史或 IU202／IU203。公司端已接續完成 IU203，下一項依清冊 ISU IU202「簽核記錄查詢」。

## HOME ISU IU104 簽核明細列表 handoff（2026-12-03）
- [ ] DEV 已修身份／環境重置、巢狀視窗及簽核／節點目標快照、刪除確認並補 FormName／WebURL；局部型檢及合成 app-browser 已驗節點編輯保留、刪除取消／確認、同階逐筆核准及切身分／DEV，詳 [IU104 模組](docs/modules/ISU/簽核明細列表_IU104.md)。新增／複製、Reject、多筆刪除／空階壓縮與衝突等分支仍待驗，正式 API／workflow 未完成。
- [ ] PPK／SSH 唯讀 ymes 全 schema 未發現 IssueJobState／StateDetail、IssueJobLog／LogDetail、IssueContent、IssueJobSQLState／SQLLog、IssueAttachment 同名或去底線 relation／type；共用 UserGroup 存在但 app 無 CRUD。未讀業務列、未查外部 DB，可信 DDL／metadata 待公司補；詳 [IU104 模組](docs/modules/ISU/簽核明細列表_IU104.md)。
- [ ] DEV 簽核內容 history 預覽目前顯示合成 issue 的整份歷程；`LoadIssueJobLogDetail` 的 IssueMasterNo／JobSerialNo／UserNo／IssueGroupNo 是否全部用作 SQL 過濾，待公司核實，勿猜來源語意。
- [ ] Pull 最新 main，閱讀 [IU104 規格](docs/modules/ISU/簽核明細列表_IU104.md)。公司端已核對 `D:\iMES` 的 Form／Service／Core 並完成 Vue DEV；未連 PostgreSQL、未做正式 API/schema、未執行 Oracle／PostgreSQL DDL。
- [ ] 唯讀核對 YMES 全 schema／migration／views／writers／owner-grant／PK／unique／FK／index／trigger 與等價 relation：`tblIsuIssueJobState`／Detail、JobLog／LogDetail、IssueContent、IssueJobSQLState／Log、IssueAttachment，以及共用 `tblUSRUserGroup`。公司端 repo 未找到可信來源 DDL／metadata，不得依 C# DML 猜 CREATE SQL。
- [ ] 設計登入者待辦、簽核明細／歷程／附件、Approve／Reject、AllowChange 後續節點 CRUD API。用登入 session 作身分來源，server 原子驗證最小 JobSerialNo、當前未簽節點、直接群組成員與 AllowChange；處理平行節點、重複送出／併發與明確 conflict 回應。
- [ ] 核對狀態寫入、log、設定的 ApproveSQL／RejectSQL 業務副作用、刪除 current detail、推進 serial、Email／outbox 的交易、重試、冪等及補償；動態 SQL 僅由可信設定／allowlist 執行。附件由受控授權 API／短效 URL 提供，禁止暴露伺服器路徑。
- [ ] 取得同部署版 Oracle DDL／metadata 前不建 migration、不產生推測 CREATE；公司端下一項持續為 ISU IU203「送簽者資料查詢」。

## HOME ISU IU103 簽核流程對應 handoff（2026-12-03）
- [ ] PPK／SSH 唯讀 ymes 全 schema 未發現 Map／MapDetail／Job Basis／Detail 同名或底線等價 relation／type；YMES.tblsysfunction 存在且 app 有 SELECT。未讀業務列，未涵蓋外部 DB；同版 Oracle DDL／metadata 與 writers／引用仍缺，詳 [IU103 模組](docs/modules/ISU/簽核流程對應_IU103.md)。
- [ ] DEV 預覽已修選取、Apply、NULL 保留、Job 變更確認、快照與身份／環境 reset；局部型檢及指定 app-browser 測試的版本與範圍見 IU103 模組。刪除實際執行／多筆遇錯、切 DEV、Copy、明細時間邊界及正式 API／workflow 仍待驗。
- [ ] Pull 最新 main，閱讀 [IU103 規格](docs/modules/ISU/簽核流程對應_IU103.md)。公司端完成 Form／Def／Detail Def、Service／Core／StartIssueProcess source review 與 Vue DEV；公司端未連 PostgreSQL、未做正式 API/schema、未執行 DDL。
- [ ] 唯讀核對 YMES 所有 schema、migrations、writers、PK／unique／FK／index／trigger／grant 與同名／底線等價 `tblisuissuejobmap`／`tblisuissuejobmapdetail`；另核 `tblisuissuejobbasis`／`tblisuissuejobdetail`、`tblsysfunction` 關係。公司端缺兩張 Map 表可信 Oracle DDL／metadata，禁止從 C# SELECT／INSERT 猜 CREATE SQL。
- [ ] 設計 IssueNo 查詢、Function／Job／Form lookup、Map Add／expected DataStamp Edit／Delete、多筆結果、Map Detail 查詢／expected DataStamp Edit；參數化 SQL、server-side 權限與欄位驗證。
- [ ] JobNo 變更會刪除並重建 Map Detail，需在單一 transaction 執行並明確告知節點覆寫重置。檢查執行中／歷史簽核對 Map 的引用；來源刪除沒有使用檢查，正式端需採安全引用策略及原子刪除。
- [ ] 查清 `ExecuteSQLNoneQuery_ChkRowCount` 交易／rollback 邊界；expected DataStamp stale conflict、空字串不能清除欄位、FormName 實際客製 DLL lookup、LimitTime／HurryTime 小時語意均納入正式契約。
- [ ] 同部署版 Oracle DDL／metadata 未提供前不建立 migration；先查 YMES live catalog，若後續取得來源再比對 schema 並只擬 CREATE-only migration。

## HOME ISU IU102 簽核工作定義 handoff（2026-12-03）
- [ ] DEV 元件已修選取、Apply、節點刪除確認、未儲存草稿與身份／環境隔離，局部型檢及指定隔離 app-browser 結果見 [IU102 模組](docs/modules/ISU/簽核工作定義_IU102.md)；節點確認刪除、主檔多筆／拒刪、新版已補測節點 Add 連續 Apply 與 1.6 正規化顯示 2；節點 Copy 連續 Apply、切 DEV、空流程與衝突等分支仍需操作驗證。正式 API／workflow 尚未完成。
- [ ] PPK／SSH 唯讀 ymes 全 schema：工作 Basis／Detail／JobMap／JobMapDetail 無同名或去底線 relation／type，相關 Issue 主檔／明細與 `tblisuissue*` 前綴表／view 亦未見；`YMES.tblsysfunction` app 有 SELECT。未讀業務列、未查外部 DB。來源 DDL、writers、引用與正式 ACL 仍待核，詳 [IU102 模組](docs/modules/ISU/簽核工作定義_IU102.md)。
- [ ] Pull 最新 main，閱讀 [IU102 規格](docs/modules/ISU/簽核工作定義_IU102.md)。公司端完成 Form／Basis Def／Detail Def／Draw、Service／Core source review 與 Vue DEV；未連 PostgreSQL、未做正式 API/schema、未執行 DDL。
- [ ] 唯讀檢查 YMES 所有 schema、migrations、writers、PK／unique／FK／index／trigger／grant 及同名／等價表。repo 缺 `TBLISUISSUEJOBBASIS`、`TBLISUISSUEJOBDETAIL` Oracle DDL／metadata；不得由 C# INSERT 欄位推測 CREATE SQL。
- [ ] 核對 `tblIsuIssueJobMap`、Map Detail、現況／歷史 Issue 使用引用與所有 Delete writers；以交易或鎖定處理 `ChkIssueJobUsed` 與刪除競態，確認刪主檔及節點明細一致 rollback。
- [ ] 檢查 `ExecuteSQLNoneQuery_ChkRowCount` 的交易／rollback 實作；全量流程 Replace 需在單一交易中用 expected DataStamp 更新 Basis、替換 Detail、驗每筆 row count，stale 或任一 Insert 錯誤都回滾。明確定義空集合清除、NodeText、Description、audit 欄位及圖形循環／可達性規則。
- [ ] 規劃主檔 CRUD、明細 CRUD、Group／Function／`IU_WF*.dll` Form 選項、全量 Replace API；所有欄位參數化並做 DTO allowlist、權限與 expected DataStamp conflict。正式 API/schema 由家用端負責。
- [x] 公司端已接續清冊下一項 ISU IU103「簽核流程對應」。

## HOME ISU IU101 簽核群組資料 handoff（2026-12-03）
- [ ] IU101 DEV 元件已修選取、草稿、確認目標及身份隔離，並以 5173 合成 host 測拒刪、新增／複製、成員加入及 Enter 移除、成功刪除；新版與舊版操作分別記錄於模組。多筆部分成功、其餘成員／錯誤與背景鍵盤邊界仍待補測，正式 API 尚未接通。
- [x] PPK／SSH 唯讀 catalog：正式 YMES 全 schema 未找到 `tblisuissuegroupbasis`、`tblisuissuejobdetail`、`tblisuissuejobstatedetail` 的同名／底線等價 relation；三表可信來源 DDL／metadata 已列公司待辦。共享 `YMES.tblusrusergroup` 存在，6 欄／四欄 PK、postgres owner、app 無 SELECT／DML；`tblusruserbasis` 存在且 app 有 SELECT。未讀業務列或更動正式 schema／權限；writers、授權、來源契約仍待核。
- [ ] Pull 最新 main，閱讀 [IU101 規格](docs/modules/ISU/簽核群組資料_IU101.md)。公司端完成 WinForms／Service／Core／簽核 consumer source review 與 Vue DEV；公司端未連 PostgreSQL、未做正式 API/schema、未執行 DDL。
- [ ] 先核 YMES live catalog、migrations、所有 Issue／UserGroup writers、同名／等價主表、PK／unique、index、trigger、grant 與 FK。repo 缺 `TBLISUISSUEGROUPBASIS` 可信 Oracle DDL／metadata；不得從 C# 欄位推測完整 CREATE SQL。
- [ ] `TBLUSRUSERGROUP` 為既有共享表；先查 live owner／欄位／複合 PK／grant／所有用途與 migration 歷史，不要為 IU101 重建或覆蓋。現有 Oracle source DDL／CREATE-only reference 見 `database/reference/mestest_equipment_engineer_group_member_source_ddl.sql`、`mestest_equipment_engineer_group_member_create.sql`。
- [ ] 設計群組查詢／新增／DataStamp 編輯／複製／刪除及成員 Replace API；以 transaction／鎖定或等價機制處理群組引用檢查競態、Copy 與成員替換的 partial failure，明確定義代理人列、使用者狀態、權限與清空欄位語意。正式 API/schema 由家用端負責。
- [x] 公司端已完成 IU102，依清冊接續 ISU IU103「簽核流程對應」。

## HOME SYS SSB04 測試項目主檔_測試原始數據 handoff（2026-12-03）
- [ ] 已修 DEV 選取目標、查詢草稿、Apply、對話框及身份／環境切換，局部型檢與指定 app-browser 合成測試結果見 [SSB04 規格](docs/modules/SYS/測試項目主檔_測試原始數據_SSB04.md)；已補測 Copy、Unfrozen 硬刪、Active 刪除轉 Unused、直接核准、workflow callback 核准／退回與切 DEV；Unused 硬刪、多筆中途失敗、無 Detail Job、欄位邊界與錯誤分支仍待測。
- [ ] YMES DB 全 schema catalog 未見主表同名 relation／type、RawData／RawRecord 前綴 relation 或 SSB02 轉換表；外部 TestData DB 未核。來源 DDL／metadata 與正式 API、簽核跨庫流程仍待補。
- [ ] Pull 最新 main，閱讀 [SSB04 規格](docs/modules/SYS/測試項目主檔_測試原始數據_SSB04.md)。公司端完成 WinForms／Service／Core／AutoLoader source review 及 Vue DEV；公司端未連 PostgreSQL、未做正式 API/schema、未執行 runtime DDL。
- [ ] 先核 YMES live catalog、migration、writers、PK／unique、index、trigger、grant、分庫與同名／等價表。公司端沒有可信 Oracle DDL／metadata／CREATE-only，未提供任何推測性 CREATE SQL。
- [ ] 若確認主表缺少且取得可信同版 Oracle DDL／metadata，再擬 CREATE-only migration；核對型別／長度／nullability／default／複合鍵、DataStamp、IssueState 0／1／2／-1、trigger、BYTE／CHAR 與字元集。未核證前不建 schema。
- [ ] 規劃 Type／No 查詢、Add、Unfrozen Edit + expected DataStamp、Copy-as-Add、Active 軟刪、Unfrozen／Unused 硬刪、Approve／受保護 callback；server 驗證狀態、權限、每筆結果與冪等性。
- [ ] Class 2 核對受控 TestData DB 與 fallback MES DB 的 runtime `TBLWIPRAWDATA_<TYPE>`／`TBLWIPRAWRECORD_<TYPE>` provisioning、SSB02 Active ConversionField、identifier allowlist、跨 DB partial failure 與 Issue workflow 最終核准行為；Class 1 不套用廠內 runtime table 副作用。不得從 WinForms 動態 SQL 臆造固定 schema。
- [x] 公司端已完成 IU101、IU102，依清冊接續 ISU IU103「簽核流程對應」；本項家用端正式 schema/API handoff 不阻擋其他公司端 Vue DEV 模組。

## HOME SYS SSB01 測試項目主檔 handoff（2026-12-03）
- [ ] DEV 最終版已驗 Copy／Apply、Unfrozen 硬刪、Active 軟刪、直接核准、Pending／callback 核准及切 DEV；workflow Pending 保留原摘要名稱，詳見 [SSB01 模組](docs/modules/SYS/測試項目主檔_SSB01.md)。多筆遇錯、Unused 硬刪、Job 無明細、callback 退回及欄位錯誤邊界仍待驗；正式 API／runtime workflow 未完成。
- [ ] SSB01 唯讀候選已完成真 source 的隔離 PG14 合成資料 16 項測試，涵蓋 17 欄、四態、字面搜尋、上限及撤 SELECT；見 [SSB01 模組](docs/modules/SYS/測試項目主檔_SSB01.md)。C locale 及 fake gate 測試不代表正式授權、中文 collation 或 HTTP／API 已接通；正式資料範圍與 gate 仍待確認。
- [x] 0163 已在遠端 YMES 建立空的 `tblsystestrecipebasis`（17 欄、複合 PK）；postverify 通過且 app 未授表權，四服務身分一致。部署前備份的完整解碼／SHA 與隔離測試見 SSB01 模組；尚未進行還原演練。正式 API、runtime schema／workflow、來源 trigger／額外 index／BYTE／CHAR 與來源版本仍待處理，勿重跑 migration。
- [ ] 家用端已完成 DEV 候選修正、局部型檢和指定隔離 app-browser 操作；測試與版本分界見 [SSB01 規格](docs/modules/SYS/測試項目主檔_SSB01.md)。最終版仍需逐一補測其餘編輯／複製、刪除實際分支、各核准路徑／callback、欄位邊界與錯誤情境；目前均為合成資料，不代表正式 API 或 workflow 已完成。
- [ ] Pull 最新 main，閱讀 [SSB01 規格](docs/modules/SYS/測試項目主檔_SSB01.md)。公司端已核對 `D:\iMES` Industry Base Form／Def、`wsSYS_Base`、`clsSYSMesParameter_Industry_Base`、`clsB_Basis_UPD` 與 OE／INV／WIP consumers，並完成 Vue DEV；公司端未連 PostgreSQL／未做正式 API/schema／未執行 runtime DDL。
- [ ] 唯讀核對 YMES 所有 schema、migration、constraint、index、grant、trigger、writers 及同名／等價表。Oracle 參考為 `database/reference/mestest_oe_wafer_test_recipe_source_ddl.sql`；CREATE-only 為 `database/reference/mestest_oe_wafer_test_recipe_create.sql`。桌機沒有可用受保護 Oracle profile，未 live 核 trigger、BYTE／CHAR、完整 index 或部署版本。
- [x] 0163 已核對 17 欄、複合 PK、nullability、ConversionField N/A、DataStamp defaults 與時間／數值；隔離 PostgreSQL 測得 IssueState -1 可保存。來源 trigger 等完整相容性仍待公司端提供證據。
- [ ] API 僅用 DTO 欄位 allowlist／參數化 SQL；Update 用 `(TestRecipeType, TestRecipeNo, expected DataStamp)`；server-side 驗狀態、權限、audit。Add／Edit／Copy 與逐筆 Delete／Approve／Issue callback 明確定義衝突與每筆結果。Pending Delete 在舊 Service 無拒絕分支，API 必須明確拒絕。
- [ ] 控管 class 1／2 `TBLWIPTESTSUM_<TYPE>` + Log，class 3 Raw Data DB `TBLWIPEQPEDC_<TYPE>` 建表／欄位副作用；限制 recipe type／conversion column identifiers、查 catalog 後以受控 schema provisioning 執行。接 SSB02 Active ConversionField lookup 與 Issue workflow，處理跨 DB partial failure、callback 重送及可補償性。
- [ ] Delete 前檢查 OE／INV／WIP／SSB04 與歷史摘要資料 consumer；確認 DataStamp stale-update 回報、保留／軟刪政策及 runtime 欄位不能隨主檔刪除。
- [x] 公司端已完成 SSB01 DEV／規格交接；SSB04、IU101、IU102 已接續完成，現在接續清冊 ISU IU103「簽核流程對應」。

## HOME SYS SSB03 工單挑片資料來源維護表主檔 handoff（2026-12-03）
- [x] 0164 已建立遠端 `YMES.tblsysmochoosewafertable` 空表，15 欄、FunctionNo PK、無 default，postcheck 通過且服務一致；app 未授 SELECT／寫入權限。執行前 YMES schema dump 已完整解碼及核 SHA，尚未還原演練，備份與測試見模組。不得重跑 0164。
- [x] 主檔只讀 GET 本機已完成、全量 build、隔離 HTTP／PG 與 app-browser 假 gate 實測；正式 gate/source 尚未註冊、UI 未接，不能視為正式開放。
- [ ] 實作可信 server-side Function 與資料範圍 ACL、最小 SELECT grant 及正式前後端接線；若需逐列 scope，現有 bool gate／source 不足，必須擴充 scope 過濾並測試。確認查詢 Unicode／排序與 500 筆上限的 UI 契約。
- [ ] Pull 最新 main，閱讀 [SSB03 規格](docs/modules/SYS/工單挑片資料來源維護表主檔_SSB03.md)。公司端已在本機 D:\iMES 核對 Form／Def、Industry Base wsSYS_Base、clsSYSEng_Industry_Base、clsB_Basis_UPD，並追 PRD／OE／挑片規則 consumers；已完成 Vue DEV，未連 PostgreSQL／未做正式 API/schema。
- [x] 建表前已唯讀確認全 schema 無同名／底線等價 relation，並依 repo 的 Oracle 來源 DDL 與 CREATE-only 建立；後續仍須核實外部 writers 與原生索引／trigger 差異。
- [ ] 驗證 15 欄、PK(FunctionNo)、nullable／長度、DataStamp default、index／trigger 與資料庫版本；確認 MustChooseWafer 的 0／1 正式語意及 ExecuteSQLNoneQuery(..., 1, true) 零筆更新是否回報 stale conflict。桌機沒有受保護 Oracle profile，未額外查 trigger／完整索引／部署版差異。
- [ ] API 使用參數化查詢；FunctionNo 選項、Active inventory（InventoryType 0／2）、Active vendor／PS／test-summary lookup 使用明確端點。TestSummary lookup 維持來源的不依 PSNo 篩選語意。不可接收任意 AdditionalXml、SQL、table identifier；動態摘要欄位僅由核准 allowlist 讀取。
- [ ] Edit 使用 FunctionNo + expected DataStamp；Add／Copy 驗必填及 FunctionNo 唯一性、MOClass 衍生規則、長度與權限。刪除前核對 PRD 挑片規則、OE 工單／歷史資料和其他 consumers，決定硬刪或停用及交易／逐筆結果／稽核。
- [x] 公司端已完成 SSB03 DEV／規格交接；公司端清冊接續 SSB01「測試項目主檔」。

## HOME SYS SSB02 Autoloader 欄名轉換設定 handoff（2026-12-03）
- [ ] Pull 最新 main，閱讀 [SSB02 規格](docs/modules/SYS/Autoloader欄名轉換設定_SSB02.md)。公司端已找到 Industry Base 原始 Form／Def、Service／Core、AutoLoader consumers 並完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] 唯讀核 YMES 全 schema、migration、權限、writers 及同名／等價表；`TBLSYSFIELDCONVERTBASIS` 的 Oracle DDL／metadata 與 CREATE-only 在 repo 缺件。桌機無 Oracle profile、未猜 CREATE；在同版 DDL 與 live catalog 齊備前不建表。
- [ ] 核實 DocumentField 真實 key、大小寫／唯一性、欄位長度／字元語意、IssueState／DataStamp default、索引與 trigger；核實 AutoLoader 對 Unfrozen／Pending／Active／Unused 的消費契約。
- [ ] API 查詢參數化及 server-side 狀態篩選；Edit 使用 expected DataStamp 並只允許 Unfrozen；Add／Copy／Edit 使用欄位 allowlist。Approve 對接已設定的 Issue job；Active 軟刪為 Unused、Unfrozen／Unused 硬刪，Pending 拒絕；定義多選交易／逐筆回報與稽核。
- [ ] AutoLoader 來源 consumer 查詢沒有 `IssueState=2` 條件；須先確認正式匯入與簽核相容性，再決定由 runtime 限制只使用 Active。不可讓使用者任意傳入 SQL／AdditionalXml。
- [x] 公司端已交付 DEV 與 handoff；SSB03 已接續完成，下一項為 SSB01「測試項目主檔」。

## HOME SYS SSP03 晶圓疊圖參數設定 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SSP03 規格](docs/modules/SYS/晶圓疊圖參數設定_SSP03.md)。公司端已核對本機 inline Form／Template Def、Service／Core，完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] 唯讀核 YMES 所有 schema、migration、權限及 writers；`tblSYSParameter` 沿用 WP208、MAP Basis／Text／Binary tables 沿用 WPP07 references，已有物件沿用，不重複建立。
- [ ] 取得部署同版 `tbl_BSYSMAPTPLDetail_AOI` Oracle DDL／dictionary metadata（欄位 BYTE／CHAR、NULL/default、PK／UK／FK、indexes、triggers）；目前 repo 缺件，桌機無 Oracle profile，未猜 CREATE。只在原生 DDL 齊備且 live schema 確認缺表後評估 CREATE-only migration。
- [ ] Settings API 只允許 SSP03 的 ParameterNo、參數化 SQL、expected DataStamp 與單一交易；密碼欄 write-only，不讀回、不回傳 Base64／明文，使用受保護 server secret storage，log 不含值。
- [ ] Template API 明確限定 MAPType 及對應 Basis／Text／Binary／AOI 明細，Add／Edit／Copy／Delete 主從同交易；刪除前核對 WPP06／WPP07 runtime references，未知 AOI 欄位不得猜。File Service、路徑、下載／上傳／MAP 產檔留在受控 server runtime。
- [x] 公司端已交付 DEV 與 handoff；接續公司端清冊 SSB02「Autoloader欄名轉換設定」。

## HOME SYS SSP01 晶圓針測資料匯出設定 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SSP01 規格](docs/modules/SYS/晶圓針測資料匯出設定_SSP01.md)。公司端已核對 inline Form／Basis／Detail／Bin Def、Service／Core 與 WPP02 consumer，並完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] 取得部署同版 `tblSYSWaferExportBasis`、`tblSYSWaferExportDetail`、`tblSYSWaferExportHeader`、`tbl_PSYSMAPSymbolMapping` Oracle 原生 DDL／dictionary metadata，含 BYTE／CHAR、NULL／default、PK／UK／FK、index、trigger 及字元集。桌機無受保護 Oracle profile、repo 無可信 DDL；不得從 Core SQL 或 DataSet schema 推測 CREATE。
- [ ] 唯讀檢查 YMES 全 schema、migration、indexes、grants、writers 及等價表；既有表沿用。確認 Basis／Detail／Header／Bin mapping 的正式 PK、外鍵、delete cascade、交易原子性及 WPP02 消費 wildcard precedence。
- [ ] API 以參數化查詢與授權實作 Basis CRUD、DataStamp optimistic concurrency、Detail／Header／Bin mapping 原子更新、複製／重排及逐筆或全批刪除結果。先確認匯出歷史引用，再決定硬刪除／停用。
- [ ] ExportFormat／HeaderType／Property lookup 使用固定 allowlist；檔案路徑、FTP host／path 與憑證留在 server protected config。匯出產檔 API 與 SSP01 設定 CRUD 分開，透過 WPP02 runtime 產出檔案與 manifest。
- [x] 公司端已交付 DEV 與 handoff；SSP03、SSB02、SSB03 均已完成，後續公司端接續清冊 SSB01「測試項目主檔」。

## HOME SYS SSP02 晶圓針測等級基本資料 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SSP02 規格](docs/modules/SYS/晶圓針測等級基本資料_SSP02.md)。公司端已核對 IC_CP_PKG Form／Def、Service／Core、`clsLot` Summary consumer，並完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] 取得部署同版 `TBL_CPSYSBIN` Oracle 原生 DDL／dictionary：欄位型別及 VARCHAR2 BYTE／CHAR、nullable／default、PK／UK／FK、indexes、triggers、字元集。桌機無受保護 Oracle profile、repo 無可信 DDL，未提供 CREATE-only，不得按欄位名猜建。
- [ ] 唯讀核 YMES 全 schema 等價表、migration、indexes、grants、writers 和 `TBL_CPWIPWAFERBINSUMMARY`／歷史讀取引用；確認 BinNo key／欄位長度與刪除對舊摘要顯示的影響、是否應硬刪或停用。現行 Core Delete 無引用守門，不照搬前先決定保留契約。
- [ ] 新 API 使用參數化 SQL；以 BinNo + expected DataStamp 更新 BinOrder，核 helper 的 expected row count／stale 衝突語意；新增／查詢驗證 BinNo 格式及欄長。多選刪除需定義逐筆結果／原子交易和稽核。
- [x] 公司端已交付 DEV 與 handoff；SSP01 已接續完成，詳 [SSP01 規格](docs/modules/SYS/晶圓針測資料匯出設定_SSP01.md)。

## HOME SYS SS503 簽核控制表單 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SS503 規格](docs/modules/SYS/簽核控制表單_SS503.md)。公司端已核 inline Form／Def、Standard／Customer Production Service、Core 與 `ExeIssueControl` runtime，並完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] 先取得部署同版 `TBLSYSISSUECONTROLFORM` Oracle DDL／dictionary metadata，核欄位型別／BYTE-CHAR、NULL／default、PK／UK／FK、indexes、triggers，並核 `Control` vs `ControlName` 真實欄位名及多呼叫儲存是否具交易原子性。桌機無受保護 Oracle profile、repo 無可信 DDL；不得按程式欄位猜 CREATE。
- [ ] 唯讀核 YMES 全 schema 同名／等價表、migration、indexes、grants 及現有 writers。確認已存在則沿用，不重建、不逕自擴權；若缺表，等原生 Oracle DDL 證據齊備後才評估 CREATE-only migration。
- [ ] API 建議以授權 ModuleNo + FormName 讀取整份規則；PUT 在單一交易中整份替換控制項設定，DELETE 明確刪除該 Form 全部規則。加入版本衝突、操作者稽核與服務端 Module／Form／Control allowlist，不接受任意 DLL／EXE 路徑、不動態載入程式集；確認缺 metadata 時拒絕未知 Control。
- [x] 公司端已交付 DEV 與規格；SSP02 已接續完成，詳 [SSP02 規格](docs/modules/SYS/晶圓針測等級基本資料_SSP02.md)。

## HOME SYS SS502 簽核狀態變更 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SS502 規格](docs/modules/SYS/簽核狀態變更_SS502.md)。公司端已核 inline WinForms／兩端 wsSYS／Core 並完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] 取得部署端 IssueOption=1 FunctionNo／IssueTable／ModuleNo 清單與角色 grants；桌機缺受保護 Oracle profile，repo 僅能證實 TBLOEMOBASIS、TBLOEROBASIS 特別處理與兩表 DDL。逐表比對來源 DDL、database/reference Create-only、YMES live catalog／migrations／indexes／grants／writers，不重複建立既有表；其餘 IssueTable 缺同版來源 DDL 時不得猜。
- [ ] 設計只接受有權限 FunctionNo 的 API，伺服器端解析 IssueTable，不接受任意 table name 或 raw SQL condition；欄位清單從 verified allowlist 取得。以 filter AST 和參數化查詢預覽，設 page／row limit、穩定排序與 totalCount。
- [ ] 寫入 API 驗證 IssueState -1／0／1／2、expected state／DataStamp、操作者權限與每列唯一鍵；決定整批原子交易或逐列結果、並處理 stale conflict／idempotency。另核實來源 ExecuteSQLNoneQuery(..., 1, true) helper 的 row-count 語意。依來源規則核實 TBLOEMOBASIS 的 MOState=0、TBLOEROBASIS 的 ROState=0；保存必要 audit，不照搬 raw condition logging。
- [ ] 依既有 live schema 決定是否需要 CREATE-only；管理工具本身不需新表。不得只憑示例欄位新增 generic issue table。
- [x] 公司端已交付 DEV、來源規格及 API/schema handoff；SS503 已接續完成，詳 [SS503 規格](docs/modules/SYS/簽核控制表單_SS503.md)。

## HOME SYS SS404 日誌總覽 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SS404 規格](docs/modules/SYS/日誌總覽_SS404.md)。公司端已核 overview/detail inline WinForms、Standard／Customer Production Service、Core 並完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] EventLog 沿用 WP109 DDL／migration 0064 shared provider，唯讀核部署 schema／columns／indexes／grants，不重複建表。先取得同版 Oracle TBLSYSERRORLOG、TBLMESAUTORUNLOG、TBLERPTRANSACTIONLOG DDL／dictionary columns、constraints、indexes、triggers、defaults，再唯讀核 YMES 全 schema relation／migration／app grants／現有 writers。repo 缺三表來源 schema 證據；不得從 Core SQL 或 Grid 欄位猜 DDL。
- [ ] 核對各來源實際日期欄位及類別：ErrorLog RecordDate/ErrorType、AutoRun StartTime/ErrorType/Status/LogClass、ERP CreateDate/ErrorType/Result/LogClass、EventLog RecordDate；確認 query 1個月限制、現有資料量、成功值與 ErrorType 語意。
- [ ] 建立唯讀參數化摘要及明細 API，保留 Event／Warning／Error 跨三來源統計、登入 KeyField 語意、每日百分比及 Top10 對應維度；有限日期區間 server-side 強制、明細穩定排序／分頁／totalCount，回傳 payload 不超上限。
- [ ] 依已核實 DDL 決定 CREATE-only migration，記錄 DDL hash、欄位映射、索引／grants 與 postverify；沒有來源 DDL 的表先不建。未提供三表 Create SQL 是因 source schema 缺件，未猜型別或 constraint。
- [x] 公司端已交付 DEV、來源規格及 API/schema handoff；下一個公司端待辦 SYS SS502「簽核狀態變更」。

## HOME SYS SS403 外部系統整合交易紀錄 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SS403 規格](docs/modules/SYS/外部系統整合交易紀錄_SS403.md)。公司端已核 inline Form、Standard／Customer Production Service、Core 並完成 Vue DEV；未連 PostgreSQL／未做正式 API/schema。
- [ ] 先取得同版 Oracle TBLERPTRANSACTIONLOG 與 TBLERPTRANSACTIONXMLLOG DDL／dictionary columns、constraints、indexes、triggers、defaults，再唯讀核 YMES live catalog／migration／所有 schema relation／app grants。repo 沒有兩表 schema 證據；不能從 writer 欄位列表猜型別或直接產生 CREATE SQL。
- [ ] 核對兩表 ID 唯一性及關係、現存寫入者、保留政策與 XML 資料量；若 live catalog 已有表／provider，沿用並補缺 migration，不重複建表。
- [ ] 建立唯讀且參數化 API：日期有限範圍、KeyValue contains（escape %／_）、Result／ExceptionFun 等值、SearchXml 比對四個 XML 欄位；摘要列表依 SendTime 升冪並穩定分頁，詳細 XML 依 ID 載入且限制 payload。決定 SearchXml 大小寫語意及授權角色。
- [ ] 按 verified DDL 決定 CREATE-only migration；明確記錄來源 DDL hash、PostgreSQL 型別／長度映射、PK／index／FK／grant 與 postverify。桌機未提供 CREATE SQL 是因來源 DDL／metadata 缺件，未猜 schema。
- [x] 公司端已交付 Vue DEV、來源規格及 API/schema handoff；下一個公司端待辦 SYS SS404「日誌總覽」。

## HOME SYS SS402 錯誤記錄 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS402 規格](docs/modules/SYS/錯誤記錄_SS402.md)。公司端已核 inline WinForms、兩端 `wsSYS`、Core 並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 先取得同版 Oracle `TBLSYSERRORLOG` CREATE／dictionary columns、constraints、indexes、triggers、defaults，再唯讀核 YMES live catalog／migration／grants。repo 沒有該表 metadata／DDL／CREATE-only；不得拿 `TBLSYSEVENTLOG` DDL 代替或從 writer 片段猜完整 schema。
- [ ] GET API 參數化 UserID／ServiceName／KeyField／KeyValue 等值條件，要求有限日期範圍並分頁。核 ErrorCode／ErrorType 實際型別與 NULL/default；由 writer 可見 1/2 語意但不代表完整 schema。
- [ ] 預設唯讀。若保留刪除，先確認唯一鍵／時間戳秒精度與午夜 EndDate 日範圍風險；批次限制 admin／日期／筆數，使用原子交易、affected-row 與獨立 audit。
- [x] 公司端已交付 DEV、來源規格及 API/schema handoff；下一個公司端待辦 SYS SS403「外部系統整合交易紀錄」。

## HOME SYS SS401 事件記錄 handoff（2026-12-02）
- [x] tests-only SS401 真 MVC／Npgsql 以同一 READ ONLY／REPEATABLE READ 快照先限筆數及文字 bytes，再讀事件；31 項合成 PG 測試、獨立靜態複審及 app-browser 200／403／413 均通過，專屬叢集與憑證已清理。假 gate／身分不代表正式 ACL；資料庫計長仍有成本，未接正式 API/DB、未授 SELECT，詳 [SS401 模組](docs/modules/SYS/事件記錄_SS401.md)。

- [ ] Pull 最新 `main`，閱讀 [SS401 規格](docs/modules/SYS/事件記錄_SS401.md)。公司端已核 inline WinForms、兩端 `wsSYS`、Core 並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀核 YMES live catalog、migration 0064、`ymes_app` grants、欄位／索引／constraint／trigger 與其他 `tblsyseventlog` 寫入者；WP109 metadata／CREATE-only 已在 repo，表已納共享 EventLog provider，不要重複建表。
- [ ] 查詢 API 參數化並保留 KeyValue 前綴 LIKE 語意、escape wildcard，設定明確時間範圍與分頁；修正舊 Form 查詢加 `%`、Core Delete 卻用等號的 Delete All 差異。
- [ ] 現有表無 PK 證據，單筆 Delete 以 UserID／ServiceName／秒級 RecordDate 可能刪多筆；預設採唯讀。若保留刪除，限制管理權限、先設保留政策及穩定唯一鍵方案，批次需日期範圍、交易、affected-row 與獨立 audit。
- [x] 公司端已交付 DEV、來源規格及 API/schema handoff；下一個公司端待辦 SYS SS402「錯誤記錄」。

## HOME SYS SS311 序號調整 handoff（2026-12-02）
- [ ] 唯讀 GET 候選已完成真 controller／PG source：合成 HTTP 22 項、隔離 PG14 14 項、app-browser 503／403／200 及 19 位字串驗證；完整 API build 與獨立靜態複審通過，細節見 [SS311 模組](docs/modules/SYS/序號調整_SS311.md)。正式 gate/source 未註冊、app 無表權；真實 Function／資料範圍、帳號撤權與正式 UI 仍待處理。
- [ ] 候選查詢以字面 substring 和 C 排序、最多 100 筆／頁，與原生 LIKE wildcard 的差異及跨頁一致性需確認；PATCH／DELETE／產號及初始化、CAS、並發防重均尚未實作。
- [x] `0153_ss311_serial_create_max.sql` 已正式建立 `"YMES".tblsysserialcreatemax` 六欄、四欄 PK、`maxserialno numeric(19,0)`，app 無權、計數未初始化，postverify 通過、四容器 ID／健康不變。備份 `/opt/ymes/backups/ymes-before-ss311-0153-NrjuLwsn.dump` SHA-256 `43cb946fdceb1dea6860fee35ca547981f585a8b7fffc9f43ceed00aedfd9d65` 已完整讀取／hash 驗證，尚未還原演練。空表不代表有效計數狀態，產號／調整 API 未開，仍須核來源現有最大值與初始化、並發、防重／防倒退及授權契約。
- [ ] Pull 最新 `main`，閱讀 [SS311 規格](docs/modules/SYS/序號調整_SS311.md)。公司端已核 Standard Form／Def、兩端 `wsSYS`、Core 並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀核 YMES live catalog／migration／grants 及 `tblsysserialcreatemax` 的型別、NULL、PK／index／trigger／DataStamp；WP112 已有 Oracle source DDL／metadata／CREATE-only reference，先確認部署現況，不重複建表。
- [ ] 保留 19 位整數，不沿用舊 Int32 Service；定義 nullable MaxSerialNo 初始化語意。四欄複合鍵 PATCH 需以 expected value／DataStamp 做 CAS、拒絕倒退並檢查 affected-row；與流水號產生器核對併發鎖定，避免重號。查詢／更新／刪除參數化並 escape LIKE wildcard，SerialType 僅允許 MONO／LOTNO／ERFNO／COMPONENTNO。
- [ ] 多選刪除決定整批交易與 audit 行為，勿照搬舊 UI 逐筆呼叫造成部分成功。正式 API 實作及驗收僅家用端處理。
- [x] 公司端已交付 DEV、來源規格及 API/schema handoff；下一個公司端待辦 SYS SS401「事件記錄」。

## HOME SYS SS310 分批序號規則 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS310 規格](docs/modules/SYS/分批序號規則_SS310.md) 及 [SS309 規格](docs/modules/SYS/序號規則設定_SS309.md)。公司端已核 Standard Form／Designer、`wsSYS` 與 Core runtime，並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] SS310 沿用 `tblsysserialrulebasis`／`tblsysserialruledetail`，不要新增表或重跑 WP801 schema；唯讀核 live catalog、WP801 migration、constraints／indexes／DataStamp／app grants。
- [ ] 正式 API 必須保留 `SPLITLOTNO`／`DEFAULT` 與 Enable 0／1／2 語意：0 Follow LOTNO，1 SPLITLOTNO 明細加母批號前綴，2 呼叫新規則生成路徑。Apply 以交易一次替換 Basis + ordered Details，DataStamp CAS；Form 舊流程會先刪明細再分筆插入，失敗可留下部分資料，勿照搬。
- [ ] 檢查 Core `InitSplitLotNo` Basis 空列存取風險、Enable 0 對 `TBLSYSSERIALCONFIG`／LOTNO Detail 的依賴，以及 lot／partial／OP 查詢、FunctionName allowlist；`TBLSYSSERIALCONFIG` DDL 缺件沿 SS309 handoff 核對。驗證流水號必填與來源欄位／ItemNo 順序，勿把 Enable 壓成 boolean。
- [x] 公司端已交付 DEV、來源規格及 API/schema handoff；公司端下一項 SYS SS311「序號調整」。

## HOME SYS SS309 序號規則設定 handoff（2026-12-02）
- [x] 已新增獨立於 PS101 的序號規則主明細唯讀 MVC/Npgsql 切片，真 MVC／隔離 PostgreSQL 26 項合成測試、API build 與獨立複審通過；未部署、未接正式 gate/source 或 UI。正式明細表 app SELECT、Function／資料範圍 ACL 與查詢契約仍待核，詳 [SS309 模組](docs/modules/SYS/序號規則設定_SS309.md)。
- [x] 未接線 SS309 主明細查詢候選已完成 27 項 fake 測試、同一 READ ONLY／REPEATABLE READ 真 adapter 的 16 項 disposable PG14 合成測試及獨立靜態複審，隔離叢集已清；其中 NaN 只測 Basis DataStamp，200／201 fake cap 使用重複鍵，不能證明真實資料可達。詳 [SS309 模組](docs/modules/SYS/序號規則設定_SS309.md)。正式 route、登入／Function／資料範圍 ACL、Detail 最小權限、source 版本、跨請求分頁與寫入交易仍待完成。
- [ ] Pull 最新 `main`，閱讀 [SS309 規格](docs/modules/SYS/序號規則設定_SS309.md)。公司端已核 THEIL Form／Def、兩端 `wsSYS`、Core、THEIL QCSerial BU Service／Core，並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀核 YMES catalog／migration／grants：保留既有 `tblsysserialrulebasis`／`tblsysserialruledetail` 與 WP801 CREATE-only，不重複建表；確認欄位型別／長度／NULL／defaults／PK／index／trigger／DataStamp 及 app grants。`TBLSYSSERIALCONFIG` 與 THEIL `XX_TBLSPCBULIST_THEIL` 沒有可信 source DDL／metadata，先核部署版 Oracle 同版證據及 YMES relation，不可從 Core SQL／DEV fixture 猜 schema。
- [ ] 若 schema 已符合來源，正式 API 一次交易保存 Basis + ordered Detail，Edit 以 DataStamp CAS 後原子替換明細；Delete 主檔與明細同交易。重驗序號來源種類、年度／月份／流水號唯一限制、啟用必含流水號、FunctionName server allowlist、DataStamp 及 number(2) 範圍；不接 AdditionalXml／任意 SQL 條件。
- [ ] SerialConfig 僅允許 MONO／LOTNO／ERFNO／COMPONENTNO 各自 mode，以單一交易更新四筆；THEIL BU API 參數化，核實 BU key／Code update／delete 行為後再設衝突語意。不得新增未確認的 Config／BU table migration。
- [x] 公司端已交付 DEV、來源規格及 API/schema handoff；SS310 已接續完成，公司端下一項 SYS SS311「序號調整」。

## HOME SYS SS308 Bin基本資料 handoff（2026-12-02）
- [x] 已新增 Bin 清單真 MVC/Npgsql 唯讀切片，真 MVC／隔離 PostgreSQL 22 項合成測試、API build 與獨立複審通過；未部署、未註冊正式 gate/source 或接 UI。MVC 自動發現新路由且缺依賴時回 503，正式功能／資料範圍權限與原生查詢契約仍待核，詳 [SS308 模組](docs/modules/SYS/Bin基本資料_SS308.md)。
- [x] 隔離唯讀候選通過 27 項 fake 測試及實際 PostgreSQL adapter 的 16 項 disposable PG14 合成測試，涵蓋 NULL、排序、字面搜尋、分頁與撤除測試角色 SELECT；NaN 僅測 DataStamp。測試叢集與一次性憑證已清理，詳見 [SS308 模組](docs/modules/SYS/Bin基本資料_SS308.md)。其他數值欄位 NaN、執行中取消、其他 collation、跨頁並行與效能未驗；fake gate 不代表正式登入、Function／資料範圍 ACL，正式 route／HTTP、原生查詢語意及新增刪除交易仍待完成。
- [x] `0152_ss308_temp_sample_bin.sql` 已正式建立 `"YMES".tblwiptemp_samplebin`，13 欄／8 個 default、0 constraint／index、app 無權限，postverify 通過、四容器 ID／健康不變。備份 `/opt/ymes/backups/ymes-before-ss308-0152-VBxs3hLP.dump` SHA-256 `22bdd3bbeedb13e0d4106834a3de8fc96c196d557337ed221fd4fe2d270ad201` 已完整讀取與 hash 驗證，尚未還原演練。來源 nonunique index 名稱／欄位待公司補充；正式 API 未開，Bin 數量／引用／交易與來源字元語意仍須補核。
- [ ] Pull 最新 `main`，閱讀 [SS308 規格](docs/modules/SYS/Bin基本資料_SS308.md)。公司端已核 inline Form／Def、Standard／Customer Production Service、Core 並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀檢查 YMES catalog／migrations／grants 與 `tblsysbin`、Bin quantity 儲存表及規格列出的引用表。repo 的 `mestest_prd_bin_source_ddl.sql`／CREATE-only reference 是既有 MESTEST dictionary 重建，曾遇 GET_DDL ORA-03135／ORA-12571；桌機本輪未 live 查，先核部署版欄位型別／長度／NULL／default、PK／FK／index／trigger，既有 relation 不重建。
- [ ] API 固定為 BinNo 查詢／清單、POST BinNo＋BinOrder、DELETE 逐筆結果；沒有來源 Edit。Server 驗證安全 BinNo identifier（首字母、最多 10 ASCII 字元／允許字符、拒絕 N/A）、BinOrder 0–999、PK 重複 409；actor／時間由 session／server clock 取得，不接任意 AdditionalXml／表名／欄名。
- [ ] 刪除前核對所有 legacy Bin 數量欄位與 9 類固定引用（詳規格）；若有正數或引用回 409 並指出阻擋來源。舊 Core 先刪 TBLSYSBIN 再逐表 DROP，部分失敗會留下孤立動態欄並仍回 success；不要照搬，先核 YMES 現有 Bin 數量模型，以既有模型實作一致性與 transaction，任何 migration／rollback 依 live schema 和完整 DDL 編寫。
- [x] 公司端已交付 DEV、來源規格與 API/schema handoff；SS309、SS310 已接續完成，公司端下一項 SYS SS311「序號調整」。

## HOME SYS SS307 工單類別設定 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS307 規格](docs/modules/SYS/工單類別設定_SS307.md)。公司端已核 Form／Service／Core／Serial Rule 使用並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀比對 YMES catalog／migration／`ymes_app` grants 與 `tblsysmotypebasis`、`tblemobasis` 欄位、型別／長度／NULL／default、PK／unique／FK／index／trigger／引用；`TBLSYSMOTYPEBASIS` source DDL／CREATE-only 已在 WP201 references，既有表不重建。
- [ ] 正式 API 固定驗證 MOTypeNo 0–99、MOTypeName 20、MOTypeCode 10（大寫）、Description 255；MOTypeNo PK 衝突 409、DataStamp CAS、session actor/server time。刪除前查工單引用，Active 退役，Pending 拒絕。
- [ ] 修正並驗證 Issue Detail callback 對 `tblSYSMOType`／`tblSYSMOTypeBasis` 的表名不一致；Approve／Reject 均須更新正確 basis 狀態，檢查狀態錯誤要回衝突而非假 success。保留 MOTypeCode 的 `MTC` Serial Rule 相容性。
- [x] 公司端已交付 DEV、來源規格與 API/schema handoff；公司端下一項 SYS SS308「Bin基本資料」。

## HOME SYS SS306 元件屬性設定 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS306 規格](docs/modules/SYS/元件屬性設定_SS306.md)。公司端已核 Form／Service／Core／runtime 並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀比對 YMES catalog／migration／`ymes_app` 權限與 `tblsyscomponentproperty`、`tblwipcomponentproperty`、`tblwipcomponentstate` 三張表的 owner、欄位型別／長度／NULL／default、PK／unique／FK／index／trigger 及 grants。可信來源 DDL／CREATE-only refs 分別在 WP201／WP101 files；既有 relation 不重建。
- [ ] 建立固定 DTO/API：PropertyNo case-insensitive uniqueness、IssueState／DataStamp CAS／409、server actor/time、Delete 狀態分流、`COMPONENT PROPERTY` Issue Job／Detail 核准流程；不要複製 Service 非 Unfrozen Edit 的假 success 或 Core 查詢 typo。
- [ ] 元件值接收使用 LotNo + ComponentNo + 屬性集合；核對 Override／Numeric Accumulate 及 `tblWIPComponentState` 更新是否需同交易。表／欄 identifier 只採伺服器固定 allowlist，檢查 affected rows、冪等及更新衝突；禁止任意 SQL／AdditionalXml／client actor。
- [x] 公司端已交付 DEV、來源規格與 API/schema handoff；公司端下一項 SYS SS307「工單類別設定」。

## HOME SYS SS305 生產批屬性設定 handoff（2026-12-02）
- [ ] 未註冊 `PostgresLotPropertyReadSource.cs`（僅家用本機，尚未同步 GitHub） 候選 SHA `5d1f7800ae17ce187e686de82ff9c61dedd60fe693485862622e8438ef29122a` 已完成 20 項離線 Npgsql 查詢建構／合成欄位映射；未啟或連 PG、未註冊或部署。需在獲准的隔離 PostgreSQL fixture 實測 SQL、UTF8/C collation、nullable／特殊 numeric、精確鍵與分頁、READ ONLY、權限、timeout／取消；真實 Function／資料範圍 gate 與查詢契約仍未完成。詳 [SS305 模組](docs/modules/SYS/生產批屬性設定_SS305.md)。
- [x] 2026-12-04 以 PPK／SSH 唯讀 catalog 核 `ymes`／PostgreSQL 14.24／system identifier `7483802566828922547`：`"YMES".tblsyslotpropertybasis` 為唯一同名非系統表、owner postgres、15 欄、PK(propertyno)；`ymes_app` schema USAGE／表 SELECT 與 15 欄 SELECT 當次均有。15 欄無 default，來源 `transfertype`／`issuestate`／`updatetype`／`datastamp` DEFAULT 0 未在現表設定；未讀業務列或修改結構／權限。其他 index／trigger 尚待核。表級 SELECT 不等於 SS305 的功能及資料範圍授權；詳 [SS305 模組](docs/modules/SYS/生產批屬性設定_SS305.md)。
- [ ] SS305 唯讀候選已完成真 MVC／假 permission 與合成 source 的 33 項測試；app-browser 隔離頁驗允許 200、匿名 401、缺 gate 503、拒絕 403 且不建 source、精確 QA-A 與超過分頁上限 400。permission／source 未註冊，正式 DB adapter、真實 Function／資料範圍授權、正式 UI 與部署未完成。候選精確 PropertyNo 查詢比 DEV 不分大小寫子字串窄，來源查詢與排序契約待核，詳 [SS305 模組](docs/modules/SYS/生產批屬性設定_SS305.md)。
- [x] `0151_ss305_lot_property_receive.sql` 已正式建立 `"YMES".tblwiplotproperty_recive` 三欄與主鍵，postverify 通過、app 無 SELECT、既有表未改且四容器 ID／健康不變。備份 `/opt/ymes/backups/ymes-before-ss305-0151-3fipYQNO.dump` SHA-256 `e7438e71b24ca8bc7833cec3aaffd5a284378dbeb22626fd0dc991725be08c12` 已完整讀取及驗證 hash，尚未還原演練；正式 API 尚未開通。既存定義表四個 default 差異須先核來源，不改既有值表的 app DML 權限。
- [ ] Pull 最新 `main`，閱讀 [SS305 規格](docs/modules/SYS/生產批屬性設定_SS305.md)。公司端已核 Form／Service／Core／runtime 並完成 Vue DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀盤點 YMES 全 schema／migration／catalog／`ymes_app` 權限，確認 `tblsyslotpropertybasis` 是否已存在、owner、欄位型別／長度／NULL／default、PK／unique／FK／index／trigger、DataStamp 初值；使用 repo 的 WP201 source-confirmed DDL／CREATE-only 比對，勿重建或用 first-phase 推測欄位覆蓋。
- [ ] 同樣核對 `tblwiplotproperty` 與 `tblwiplotproperty_recive`，沿用 `database/reference/mestest_wip_wp101_{source_ddl,create}.sql`，勿重建既有表；確認來源 snapshot 與部署版本一致。
- [ ] 正式 API 固定 DTO、PropertyNo 大小寫無關唯一、IssueState／DataStamp CAS 與 409；session actor／server time；Delete 需引用檢查。Approve 在 server 端查 `LOT PROPERTY` Issue Job／Detail，無 Detail 才直接 Active；Pending／Active／Unused 轉移按規格處理。
- [ ] `Other Table` 僅允許 server-side 核准的表欄組合；禁止任意識別字／SQL，核實 `tblWIPLotProperty_Recive` 消耗、寫入交易及 Numeric 累加語意。來源中的 List／Approve 舊缺陷不可照搬。
- [x] 公司端已交付 Vue DEV、來源規格與 API/schema handoff；未連 PostgreSQL／未做正式 API。公司端接續 SYS SS306「元件屬性設定」。

## HOME SYS SS304 工單屬性設定 handoff（2026-12-02）
- [x] `0150_ss304_mo_property_values.sql` 已正式建立 `"YMES".tbloemoproperty`（4 欄）及 `"YMES".tbloemoproperty_recive`（8 欄），事後檢查通過、app 無 SELECT、四容器 ID／健康不變。備份 `/opt/ymes/backups/ymes-before-ss304-0150-ydsIWGpK.dump` SHA-256 `152c4549b50a5c27c16c5d34952200340f87c7022546cc38f9521aa597fe1098` 已完整讀取及 hash 驗證，尚未還原演練；正式 API 未完成或開通，來源 BYTE／CHAR、字元集及完整 index／trigger 等證據仍待核實。rollback 禁止自動刪表。
- [ ] Pull 最新 `main`，閱讀 [SS304 規格](docs/modules/SYS/工單屬性設定_SS304.md)。公司已完成來源核對與 DEV；未連 PostgreSQL／未實作正式 API/schema。
- [ ] 唯讀核 YMES 全 schema／migration／catalog／`ymes_app` 權限，確認 `tblsysmopropertybasis` 存在狀態、owner、欄位型別／長度／NULL／default、PK／unique／FK／index／trigger、DataStamp 初值；first-phase 草稿全為推測，不要用來建表或補欄。
- [ ] 取得部署同版 MESTEST `TBLSYSMOPROPERTYBASIS` 原生 DDL／dictionary metadata 與正式 `TBLSYSVALUELIST` rows／翻譯。桌機受保護 Oracle attachment 不存在、未 live 查 MESTEST。已知 `TBLOEMOPROPERTY`／`TBLOEMOPROPERTY_RECIVE` 值表原生 DDL 在 `database/reference/mestest_oe_work_order_source_ddl.sql`，仍須與 live schema 比對，不重建既有表。
- [ ] 核 `MO Property` Issue Job／Detail；服務端使用固定 DTO、參數化 SQL、session actor／server time、PropertyNo case-insensitive 唯一檢查、DataStamp CAS／409、Active 退役、Pending 拒絕、硬刪前查引用。不要接受任意 TableName／FieldName／AdditionalXml／client actor／SQL。
- [ ] 核工單下線 MOState=3 的 `tblOEMOProperty_Recive` → `tblOEMOBasis` 寫入同交易；固定 allowlist 欄位，Numeric 累加、DateTime format／空值及權限需按來源相容且避免 SQL 字串注入。
- [x] 公司端已交付 Vue DEV 與來源/API/schema handoff；未連 PostgreSQL／未做正式 API。公司端現接續 SYS SS306「元件屬性設定」。

## HOME SYS SS303 訂單屬性設定 handoff（2026-12-02）
- [x] 0149 forward SHA-256 `57bd644317db792982cf299a5f6d5c940723c13cff49017a8e7c9a5cb3794919` 已在本機隔離 PostgreSQL 14.25 完成六項驗證；測試叢集、資料與臨時憑證已清除，15531 無 listener，詳 SS303 模組。
- [x] 0149 已正式建立 `"YMES".tbloerobasis`（12 欄）及 `"YMES".tbloeroproperty`（4 欄），事後 catalog 檢查通過、app 無 SELECT、四容器 ID／健康不變；備份 `/opt/ymes/backups/ymes-before-ss303-0149-jtwuzHpt.dump` SHA-256 `665622b7aef07c408174f02032d14fe48143ca9c8679dbcf6b731b1fc12d200c` 已完整讀取／hash 驗證，尚未還原演練。正式 API 未開通；兩表完整 BYTE／CHAR、來源字元集、部署版本及 trigger／index 等仍待核實，回滾禁止自動刪表。
- [ ] Pull 最新 `main`，閱讀 [SS303 規格](docs/modules/SYS/訂單屬性設定_SS303.md)。公司端已核對 Form／Service／Core／訂單建立 runtime 並交 DEV；公司未連 PostgreSQL、未實作正式 API/schema。
- [ ] 唯讀盤點所有 PostgreSQL schema／migration／catalog 及 `ymes_app` 權限：確認 `tblsysropropertybasis` 是否已存在、owner、欄位型別／長度／NULL／default、PK／unique／FK／index／trigger、DataStamp 初值；不得用 first-phase 推測草稿重建或補欄。
- [ ] 取得部署同版 MESTEST `TBLSYSROPROPERTYBASIS` 原生 DDL／dictionary metadata 與正式 `TBLSYSVALUELIST` 顯示列／翻譯；目前 repo 沒可信 snapshot，桌機的受保護 Oracle profile 不存在，未 live 查 Oracle。也請確認 `TBLOEROPROPERTY`、`TBLOEROBASIS` metadata 與 runtime 實際欄位 allowlist。
- [ ] 正式 API 固定 PropertyNo／IssueState／DTO 欄位；session actor／server time、參數化 SQL、大小寫無關唯一檢查、DataStamp CAS／409、Active 退役、Pending 拒絕、硬刪除前引用檢查。不得把 Dynamic TableName／FieldName、AdditionalXml、client actor／SQL 傳至任意查詢或寫入。
- [ ] 核實 `RO Property` Issue Job／Detail、StartIssueProcess → Pending → 通知的交易／補償；確認訂單建立時刪舊 `tblOEROProperty`、寫值與更新 `tblOEROBasis` 能否與訂單交易原子化。只讓伺服器固定支援 `TBLOEROBASIS` allowlist 欄位；驗證 Numeric Accumulate，勿照搬舊 SQL 字串串接。
- [x] 公司端已完成 Vue DEV／來源規格與 API/schema handoff；未連 PostgreSQL／未實作或驗收正式 API。公司端接續 SYS SS304「工單屬性設定」。

## HOME SYS SS302 特性設定 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SS302 規格](docs/modules/SYS/特性設定_SS302.md) 與 `database/reference/mestest_first_phase_create_tables.sql` 的 source-confirmed `tblsyselementbasis`。唯讀盤點 YMES 各 schema／migration／catalog 與 app 權限，逐欄比對型別、長度語意、NULL/default、PK／index；不要重建既有表。Oracle Source DDL 在 `database/reference/mestest_opb01_operation_group_attribute_source_ddl.sql`，`VARCHAR2` BYTE／CHAR 語意仍須比對。
- [ ] 找正式 options／ValueList 來源：MES `ValueListProvider` 從 `TBLSYSVALUELIST` 讀 ColumnValue／DisplayText 並翻譯，但 repo 無同版 ValueList DDL、資料列及完整繁中資源。確認 YMES 等價來源；未補證前 API 不回 DEV label，也不猜建 `TBLSYSVALUELIST`。
- [ ] 實作 FunctionKey `SYS:ELEMENT BASIS` API：List／search／state、options、Create／Update／Delete／Approve。Use session actor／server time、參數化 SQL、白名單 DTO、ElementNo case-insensitive duplicate check、ValueType/DataType ValidList 驗證、Update／state CAS；回報 409 衝突。不可接受 arbitrary SQL、AdditionalXml、client Actor 或 client approval SQL。
- [ ] Reference Parameter 只由服務端核准的 MES ParameterClass=0 來源處理。舊 Core ParameterType=0 會依 metadata 組 TableName／FieldName／Condition 查詢，Type=1 執行 FunctionName，Type=2 回空表；需固定 allowlist 或沿用已安全封裝的系統服務，不讓 Web body 指定 SQL／函式。
- [ ] 核實正式 Issue Job／Detail `ELEMENT BASIS`，接入既有 Issue 流程；無安全簽核接法時 fail closed。刪除先盤點 YMES 真實引用，避免舊 WinForms 未啟用的 `ChkElementUsedState` 缺陷；Pending 不可刪，Active 改 Unused；hard delete 需 row-version 條件與同交易引用檢查。
- [ ] 公司端只交 Vue DEV／來源規格與 Create-only reference，未連 YMES PostgreSQL、未實作正式 API/schema／migration、未驗收 Production。

## HOME SYS SS301 階段設定 handoff（2026-12-02）
- [x] DEV 修正搜尋隱藏選取、單選／多選目標、確認快照及新增後 Apply 轉修改；隔離 app-browser 驗搜尋清選、多選確認 1／2、代碼 8 Apply 後 Confirm 同筆更新及 DEV gate。局部 vue-tsc／獨立靜態複審通過；正式 API／DB 未驗收。
- [x] PPK／SSH 唯讀盤點：`"YMES".tblsysphasebasis` 已存在 9 欄、PK(phaseno)，DataStamp 可 NULL 且無 default；app 無 CRUD／column SELECT、INSERT、UPDATE。`tblsysphase` 全 schema 未找到，既有主檔僅與推測 ref 外觀一致。未讀業務列或改遠端；原生 DDL、簽核目標與交易證據已列公司待辦。
- [ ] Pull 最新 main，閱讀 [SS301 規格](docs/modules/SYS/階段設定_SS301.md)。唯讀盤點 YMES 各 schema／migration／catalog，確認 tblsysphasebasis 是否存在、owner、欄位型別／長度／NULL／default、PK／unique／index 與 ymes_app 權限。
- [ ] 取得部署同版 MESTEST TBLSYSPHASEBASIS 原生 DDL／dictionary metadata。repo database/reference/mestest_first_phase_create_tables.sql 欄位註解均標示推測，不能當 DDL；桌機 profile 不存在且未 live 查 Oracle。核實 PhaseNo 範圍／99 保留、PhaseName／Description 長度、IssueState 與 DataStamp default。
- [ ] 核對 Service 簽核 SQL 的 tblSYSPhase 是否為 tblSYSPhaseBasis 的 view／synonym、歷史表或程式錯誤，再決定正式 Approve／Reject 寫入；確認 Issue Job／Detail、簽核 SQL 執行位置、StartIssueProcess → Pending CAS → email 的交易／補償語意。
- [ ] 正式 API 使用 session actor／server time、參數化 SQL、PhaseNo 0–98 驗證、PhaseNo + DataStamp CAS；硬刪除需版本條件及引用檢查。定義多筆操作是逐筆回報或整批交易，勿接受 client 任意簽核 SQL／actor／AdditionalXml。
- [x] 公司端已完成 DEV／來源規格及 handoff；未連 PostgreSQL／未實作或驗收正式 API/schema。公司端接續 SYS SS303「訂單屬性設定」。

## HOME SYS SS206 EAP 查核規則設定 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS206 規格](docs/modules/SYS/EAP查核規則設定_SS206.md)。唯讀盤點所有 PostgreSQL schema／migration／catalog，確認 `tbleapcheckrulebasis`、`tbleapcheckruleequipment`、`tbleapcheckruledetail` 的存在、owner、欄位／型別／長度／NULL／default、PK／unique／index／外鍵與 `ymes_app` 權限。
- [ ] 取得同版 MESTEST 三張 EAP rule 表的原生 DDL／dictionary metadata。桌機受保護 Oracle attachment 不存在、未 live 查 MESTEST；欄位名只由 Core DML 確認，尚未確認型別、長度、NULL、default、鍵與 index。取得可信 metadata 前不要建立 CREATE／migration。
- [ ] 設計固定查詢／CRUD API：主檔、設備適用範圍、API 明細；查詢使用明確參數與核准欄位，不接受 AdditionalXml／任意 SQL。設備目錄限 Active 且 ChamberFlag=0。查明 `*` 的全設備／整類規則及具體設備跨規則唯一性。
- [ ] 每次子表異動須與父規則 DataStamp CAS、Reviser 和 server clock audit 同一交易；主檔刪除要處理關聯設備與明細。明確定義批次是原子操作或逐筆結果，防止舊版遇錯停止造成部分成功未回報。
- [ ] 查核 CheckRequestNo + CheckAPISerial + CheckPhase 的 live 唯一限制、欄位最大長度及 Lot／Component／Bin 與兩種 phase 的有效值；API handler 僅由 server-side allowlist 解析，不可動態執行 client 指定 method。未建立正式 API/schema/migration。
- [x] 公司端已完成 Vue DEV／來源規格與 API/schema handoff；未連 PostgreSQL／未實作或驗收正式 API。公司端接續 SYS SS301「階段設定」。

## HOME SYS SS205 年度定義 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS205 規格](docs/modules/SYS/年度定義_SS205.md)。唯讀盤點 YMES 所有 schema／migration／catalog，確認 `tblsysyeardefinitionbasis` 的存在狀態、owner、欄位／型別／NULL／default／PK／index、migration 與 `ymes_app` 權限；不要直接採用 first-phase CREATE 草稿，該草稿將所有欄位標成推測。
- [ ] 取得同版 MESTEST `TBLSYSYEARDEFINITIONBASIS` 原生 DDL 或 dictionary metadata，核對 YearNo 型別／key、起訖日型別／精度、Description、IssueState、DataStamp 與稽核欄位。桌機無受保護 Oracle profile，未 live 查 MESTEST；缺可信證據時不要新增 CREATE／migration。
- [ ] 正式 API 以 session actor／server clock 設 Creator、Reviser 與時間；參數化 SQL、欄位 allowlist、YearNo + DataStamp CAS。明定 YearNo 與期間年份是否相符、年度區間是否可重疊、日期只存日期的時區政策及逐筆 Delete／Approve 遇錯停止／部分成功行為。
- [ ] IssueNo 為 `YEAR BASIS`；核實 live Issue Job／Detail 設定、簽核交易、Approve／Reject 狀態及通知。API 不接受 client actor、任意 SQL／Additional XML 或舊式附件路徑；附件如需支援需 server-side 存取控制與內容檢查。
- [x] 公司端已完成 Vue DEV／WinForms／Service／Core 規格與 handoff；未連 PostgreSQL／未實作正式 API/schema。公司端下一項 SYS SS206「EAP查核規則設定」。

## HOME SYS SS204 單位設定 handoff（2026-12-02）
- [x] DEV 修正搜尋隱藏選取、操作目標快照與多筆確認、Apply 後轉修改；隔離 app-browser 驗搜尋清選、批次確認、複製後 Apply／Confirm 更新同筆。新增鍵失焦轉小寫與公司來源交接相符，正式 collation 待核；單元件 vue-tsc／獨立靜態複審通過，未驗正式 API／DB。
- [ ] Pull 最新 `main`，閱讀 [SS204 規格](docs/modules/SYS/單位設定_SS204.md)。唯讀盤點 YMES 所有 schema／migration／catalog，確認 `tblsysunitbasis` 的存在狀態、owner、欄位／型別／NULL／default／PK／index、migration 與 `ymes_app` 權限；不要直接採用 first-phase CREATE 草稿，該草稿將欄位標成推測。
- [ ] 取得同版 MESTEST `TBLSYSUNITBASIS` 原生 DDL 或 dictionary metadata，核對 UnitNo 唯一鍵、UnitType／SystemUnit 關係、TransferRate／TransferFunction、IssueState 與 DataStamp 欄位。桌機無受保護 Oracle profile，未 live 查 MESTEST；缺可信證據時不要新增 CREATE／migration。
- [ ] 正式 API 以 session actor／server clock 設 Creator、Reviser 與時間；參數化 SQL、欄位 allowlist、UnitNo + DataStamp CAS。逐筆 delete／approve 舊版遇錯停止，需明確回傳部分成功或決定原子批次；舊直接刪除 Core 沒有 DataStamp，補上併發保護並記錄差異。
- [ ] 轉換函式名稱限 server registry allowlist，不讓 client 傳任意函式／assembly／反射指令；任何轉換執行均由伺服器端授權，API 不開通用方法執行。核實 `UNIT BASIS` Issue Job／簽核通知與狀態交易一致性。
- [x] 公司端已完成 Vue DEV／WinForms／Service／Core 規格與 handoff；未連 PostgreSQL／未實作正式 API/schema。SS205 已接續完成，下一項 SYS SS206「EAP查核規則設定」。

## HOME SYS SS203 外部系統整合設定 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS203 規格](docs/modules/SYS/外部系統整合設定_SS203.md)。唯讀盤點 YMES 所有 schema／migration，確認 `tblsyserpsetting` 現況、owner、欄位／型別／NULL／PK／index、`ymes_app` 權限與現有 WP402 CREATE-only ref 的差異；不可讀 ERP_PWD／QUEUEPASSWORD 值或覆蓋既有資料。
- [ ] `TBLSYSERPSETTING` MESTEST metadata 位於 `database/reference/mestest_wip_wp402_metadata.txt`；同目錄 CREATE-only 依 columns／keys 重建，非 native Oracle DDL，先比對 live schema 再決定是否可用。`TBLSYSMESSAGEQUEUEBASIS` DDL／metadata 缺件，未取得同版受保護 Oracle DDL／dictionary evidence 前不得猜 schema／PK／長度或建立 migration。
- [ ] 設計管理權限限定的 ERP settings API；GET 只回一般欄位及 configured boolean，永不回傳 ERP／Queue 密碼或 secret reference。Write-only secret 使用核准的 secret store／加密，redact event／audit／log／error／telemetry；request 未帶新 secret 代表沿用。Actor／Creator／Reviser 取 server session，參數化 SQL、欄位 allowlist、TLS 與 endpoint／egress allowlist，避免 SSRF。
- [ ] Edit 使用 ERP_NAME + DataStamp CAS 並回傳明確衝突；ActiveERP 單選變更與設定更新需單一交易，保證至多一筆 active。Queue CRUD 需先核 table schema／舊版篩選模式，再決定 API／transaction；測試外部連線不可直接暴露任意 URL。
- [x] 公司端已完成 DEV／WinForms／Service／Core 規格與 handoff，未連 PostgreSQL／未實作正式 API/schema。SS204／SS205 已接續完成，下一項為 SYS SS206「EAP查核規則設定」。

## HOME SYS SS202 MES參數 handoff（2026-12-02）
- [x] 未接線的 SS202 主表唯讀候選已完成 27 項 fake gate／source 與 12 項一次性 PG14／Npgsql 合成測試、獨立靜態複審並清理隔離叢集；固定 16 欄，設定字串僅作資料不執行。詳 [SS202 模組](docs/modules/SYS/MES參數_SS202.md)。真登入／Function／列欄範圍 ACL、正式 route、SQLCMD／mapping、寫入與交易未完成；搜尋 collation、分頁並發及效能仍待核。
- [ ] Pull 最新 `main`，閱讀 [SS202 規格](docs/modules/SYS/MES參數_SS202.md) 與既有 QC 因子維護 DDL refs。唯讀盤點所有 PostgreSQL schema／migration，確認 `tblsysmesparameter` 及 `tblsysmesparametersqlcmd`／`tblsysmesparametersqlcmdmap` 的實際存在狀態、版本、欄位、PK／index／constraint／trigger、owner 與 `ymes_app` 權限；不重建或重置已存在資料。
- [ ] 主表 Oracle DDL 與 CREATE-only ref 已在 repo 的 `mestest_qc_factor_maintain_source_ddl.sql`／`mestest_qc_factor_maintain_create.sql`；先與部署 schema 比對。SQLCMD／mapping 表缺可信原生 DDL／metadata，取得同版受保護 Oracle dictionary／DDL 或 catalog 證據前，不依 Core SQL 猜 schema、PK 或 CREATE。
- [ ] API 將參數 CRUD、狀態／簽核、SQLCMD 目錄及有序 mapping 的授權與交易邊界分清；actor／Creator／Reviser、Issue Job／核准狀態由 server session／簽核服務決定，DataStamp CAS，批次更新不可半套成功。核實舊版 Delete／Active 退役／Pending 跳過與多筆部分成功規則。
- [ ] 舊 Core 直接把 TableName／FieldName／Condition／FunctionName／SQLCMD 拼入 SQL。正式 API 不可接受 client-supplied where／任意 SQL 或保留可執行任意 SQL 的 Test endpoint；改用 server-managed 查詢模板及物件／欄位 allowlist、參數化輸入、最小唯讀權限、結果欄位／列數上限、timeout、授權與 audit。確認 SPC ShowName 與各 consumer 合約。
- [x] 公司端完成 WinForms／Service／Core 規格及 Vue DEV mock，DEV 不呼叫 Service／SQL；未連 PostgreSQL／未做正式 API/schema/migration/deploy。SS203–SS205 已接續完成；公司端下一項 SYS SS206「EAP查核規則設定」。

## HOME SYS SS201 系統參數 handoff（2026-12-02）
- [x] SS201–SS206 增加 DEV gate 與切換身份重置，六元件局部 vue-tsc／獨立靜態複審通過；隔離 app-browser 逐頁驗切離 DEV 隱藏假資料，SMTP／ERP 合成密碼輸入在換帳號後清空。完整 CRUD／所有密碼欄及正式 API／DB 尚未驗收。
- [x] SS201–SS206 PPK／SSH 唯讀 catalog：SYSParameter、MESParameter、Unit、Year 已存在；前三表 app 有 SELECT，Year 無表級 CRUD／欄級 SELECT，MESParameter 另有 parameterno 欄級 UPDATE。ERPSetting、Queue、SQLCMD／Map 與 EAP 規則三表未找到；ERP 既有 ref 是 metadata 重建而非完整原生 DDL。未讀 secret／業務列或改遠端；缺件已列公司待辦，各表細節見模組。
- [ ] Pull 最新 main，閱讀 [SS201 規格](docs/modules/SYS/系統參數_SS201.md)。唯讀盤點 YMES 所有 schema／migration／catalog，確認 tblsysparameter 是否存在、用途、欄位型別／NULL／default、ParameterNo 唯一性、PK／index、owner、ymes_app 權限與實際設定 consumer。
- [ ] repo 無可信同版 Oracle DDL／metadata，桌機 attachment 設定不存在且未查 MESTEST；若 live YMES 缺表，先取得部署同版 Oracle DDL／dictionary metadata，不可依 Core DML 推完整 schema 或直接執行 CREATE-only。
- [ ] 為 System Parameter 管理 API 加 server-side entitlement、ParameterNo／欄位 allowlist、session actor、參數化 SQL、批次原子交易和明確衝突回應。核實舊 Core 以 ParameterNo 單欄 Delete／Insert 的唯一鍵與跨 ParameterType 行為；PasswordRule 的 DelPasswordRule + UpdParameter 必須合併為同一個交易並保留 Default。
- [ ] SMTP／SMS secret 僅 write-only，讀取端只回 configured，不輸出／記錄 secret；不可沿用 PasswordEncoding 作保護。測試寄送端點限制收件人、速率及 provider host，並核權限。確認權限類參數是否等同登入授權、快取更新／撤銷時間與 AllowExecuteLot／AllowLotProductChange 下游讀取點。
- [x] 公司端已完成 DEV／WinForms／Service／Core 規格與 handoff；未連 PostgreSQL／未做正式 API/schema。公司端下一項接續 SYS SS202「MES參數」。

## HOME SYS SS105 系統物件對應表 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS105 規格](docs/modules/SYS/系統物件對應表_SS105.md)。唯讀核對 YMES 所有 schema／migration／`tblsysobjectfile` 欄位、型別、NULL/default、PK／unique／index、owner、app 權限與 runtime 消費端；repo 無可信同版 Oracle DDL，桌機未 live 查 MESTEST。
- [ ] 若 live schema 缺表，先取得部署同版 Oracle DDL／dictionary metadata，再決定 CREATE-only reference／migration；不可依 Core DML 猜長度或約束。核實 DataStamp 更新列數／衝突，空白三語描述能否清除，以及 ObjectId 是否被其他模組引用；刪除須回報引用衝突。
- [ ] Web API 對 FileName／FormName 使用固定已核准 ObjectId → route／handler allowlist；不得反射載入 DLL、執行 server 任意檔案或讓 browser 下載 assembly。以參數化 CRUD、管理權限、server-side actor／audit 和 DataStamp CAS 更新；只將舊檔名映射保留作相容性 metadata。
- [ ] 公司端已完成 SS105 DEV／來源規格／handoff，未連 PostgreSQL／未做正式 API/schema；下一項公司端接續 SYS SS202「MES參數」。

## HOME SYS SS104 系統建模 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS104 規格](docs/modules/SYS/系統建模_SS104.md)。唯讀盤點 PostgreSQL 所有 schema、migration、`tblsysflowbasis`／`tblsysflownodebasis`／`tblsysflownodexml_clob` 的欄位／型別／NULL／default、PK／unique／FK／index、owner 與 `ymes_app` 權限。
- [ ] repo `mestest_first_phase_create_tables.sql` 的 FlowBasis／NodeBasis 註解為推測，不得直接建表或寫 migration；FlowNodeXML CLOB DDL 亦缺。先取得部署同版 Oracle DDL／dictionary metadata，再決定是否新增 CREATE-only reference／migration；未有證據前不可猜長度、LOB 型別、key。
- [ ] 取得同版 `ExecuteSQLNoneQuery_ArrayBinding` 實作或交易證據；確認 `UpdSYSFlowNode` 的 FlowNo + DataStamp CAS 是否能檢查更新筆數，NodeBasis／三語 XML 全部替換是否原子 rollback。正式 API 需單一交易、參數化 SQL、固定欄位 allowlist、session actor／audit。
- [ ] 核對 `CopySYSFlow` 是否只複製 default `NodeXmlString` 而遺失 EN／CHS、NodeID／GroupNo／連線如何重映射；核實 FlowNo 格式、FlowOrder 範圍、DataStamp 衝突及刪除引用規則。子流程需在伺服器檢查循環引用；不得執行瀏覽器傳入的 XML／DLL。
- [ ] 定義多筆刪除原子性或逐筆結果、刪除時子流程參照檢查及權限；流程保存零節點／空 XML 等狀態需比對舊 Core。公司端只完成 DEV，未連 PostgreSQL／未做正式 API/schema。

## HOME SYS SS103 系統資料表 handoff（2026-12-02）
- [ ] Pull 最新 `main`，閱讀 [SS103 規格](docs/modules/SYS/系統資料表_SS103.md)。唯讀盤點 PostgreSQL 所有 schema／migrations，確認 `tblsystablemap`、`tblsystabledesc`、`tblsysformdesc` 是否已存在及用途；核欄位型別、NULL/default、PK／unique／FK／index／trigger、owner 與 app 權限，勿覆蓋既有物件。
- [ ] Repo 沒有可信同版 MESTEST DDL／metadata，桌機無受保護 Oracle profile，未 live 查 MESTEST。若 live YMES 缺表，取得同源同版 Oracle DDL／dictionary metadata，核對 `DataType`、三語描述、FormDesc key、附件 RTF ZIP BLOB 欄位與長度後，才產 PostgreSQL CREATE-only reference／必要 migration；不可依 Core DML 猜欄位或直接套 CREATE。
- [ ] 設計 Function ACL 保護的 TableMap／TableDesc／FormDesc CRUD 與唯讀 schema metadata API。沿用核實後的複合 key、參數化 SQL、DataStamp／ETag CAS、server-side actor/audit；metadata 只開核准 YMES schema／object allowlist，穩定分頁及 row cap，不提供任意 SQL 或 Oracle DBA catalog。
- [ ] 多筆刪除需明定全批交易或逐筆結果；核實 table/form descriptions 與 mapping 的 referential integrity。Diff Compare 用受核准 Form/control manifest，不載入／執行 browser assembly。附件設大小／內容／解壓限制並確認舊格式相容；Word export 在 server 端產生，不使用 Office COM。
- [x] 公司端已完成 DEV／WinForms／Service／Core 規格與 handoff，未連 PostgreSQL／實作或驗收正式 API/schema；下一項公司端接續 SYS SS104「系統建模」。

## HOME SYS SS102 系統功能 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [SS102 規格](docs/modules/SYS/系統功能_SS102.md)。唯讀核對 YMES `tblsysfunction`、`tblsysmenuitem`、`tblsysmenuitem_disable` schema／migration／PK／owner／`ymes_app` 權限與部署中的導航讀取路徑；Oracle source DDL／CREATE-only ref 已在 repo，桌機未 live 查 Oracle，勿重複建表。
- [ ] 取得部署同版 Service／Core，確認 MenuState 同時出現在啟用／停用表時的裁決、`UpdMenu_Disable` batch transaction、FunctionNo／DataStamp 衝突、改 ModuleNo 後兩模組排序、刪除與 MenuItem／權限／收藏的關聯，以及多選部分失敗規則。
- [ ] 正式 API 需檢查 SS102 管理授權，actor／Creator／Reviser 取自 session，參數化 SQL，FunctionNo 唯一鍵與 DataStamp CAS；排序、選單搬移及多筆刪除須明確交易。限制 IssueTable 至 server metadata allowlist。
- [ ] FunctionKey 對照到伺服器固定 route allowlist；ExecutionFile／FormName 不可在瀏覽器執行 DLL／EXE，WebURL 需 host／scheme allowlist；另核 PrivOption／IssueOption 是否需要服務端授權／簽核檢查。
- [x] 公司端已完成 DEV／來源規格／handoff，未連 PostgreSQL／做正式 API/schema/migration。SS104／SS105 已完成，下一項公司端接續 SYS SS202「MES參數」。

## HOME SYS SS101 系統模組 handoff（2026-12-02）
- [x] 已建立 `tests/isolated/ss101-module-read` 唯讀查詢候選，最初 24 項合成 handler／Npgsql command 檢查與獨立靜態複審通過；固定 SQL／參數、假 ACL fail-closed、排序分頁及 timeout 已測。最初測試未連 PostgreSQL 或 HTTP，後續補驗範圍見下一項；尚未接正式 route／授權。
- [x] 2026-12-03 補隔離 PG14 合成資料／SELECT-only test role／READ ONLY transaction 與 loopback 真 HTTP 24 項；純 handler 新增 NUL／未配對 surrogate 拒絕後 27 項通過，測試服務與叢集／憑證已清理。此為假身份／假 ACL，未接正式路由，詳 [SS101 模組](docs/modules/SYS/系統模組_SS101.md)。
- [ ] DEV 不分大小寫與候選 SQL 大小寫敏感搜尋不同，須核對原生契約並與 UI 統一。正式 route 在 server session／Function entitlement／資料範圍及錯誤處理核實前保持未註冊；還需真權限、效能／取消、跨頁一致性與 UI 驗收。
- [x] SS101–105 加入開發環境與身份切換保護，五元件局部 vue-tsc／獨立靜態複審通過；隔離 app-browser 逐頁驗切離 DEV 隱藏假資料，SS101 新增與 SS104 流程圖視窗切離後關閉。拖曳中切離、完整 CRUD 與正式 API／DB 尚未驗收。
- [x] SS101–105 PPK／SSH 唯讀 catalog：Module／Function／MenuItem 存在，欄位與來源 CREATE-only 對齊，app 有 SELECT 無 DML；MenuItem_Disable 缺表且 repo 無其可信 DDL。FlowBasis／NodeBasis 已存在但僅與推測檔相符，XML CLOB、SS103 三表與 SS105 ObjectFile 均未找到；詳各模組。未讀業務列或改遠端，缺件已列公司待辦。
- [ ] Pull 最新 main，閱讀 [SS101 規格](docs/modules/SYS/系統模組_SS101.md) 與現有 navigation schema／API。唯讀核對 YMES `tblsysmodule` 的欄位、PK、migration、owner、`ymes_app` 權限及部署中的主選單讀取路徑；Oracle source DDL／CREATE-only refs 已在 repo，勿重複建立表。
- [ ] 確認 `ModuleNo` 對 `tblsysmenuitem`／`tblsysfunction`、使用者權限與 `{ModuleNo}Module` 資源翻譯的 live FK／引用／刪除規則；不得照搬舊 Form 直接刪除模組造成孤兒選單或功能。
- [ ] 若實作 CRUD，登入端檢查 SS101 entitlement，ModuleNo 大寫且最多 10 字、ModuleOrder 正整數；SQL 參數化，DataStamp CAS，Creator/Reviser 取自 server identity。ModuleOrder 全表重排需使用單一交易／鎖，明定重複順序、併發、超出筆數及多筆 Delete 原子性。
- [ ] 公司端 SS101–SS103 已完成 DEV／來源規格；未連 PostgreSQL／做正式 API/schema/migration。公司端 SS103 已完成，下一項接續 SS104「系統建模」。

## HOME UR304 代理人查詢 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [UR304 規格](docs/modules/USR/代理人查詢_UR304.md) 與 UR301–UR303。取得部署同版 `objUSRSecurity.LoadUserAgent` source／版本或可信去識別 SQL，確認 `UserNo` 是委任人還是代理人、`Agent`／`AgentOf` 方向、日期過濾、結果關聯／排序、GroupType 重複列及空條件 All 的真實查詢範圍。
- [ ] 唯讀核對 YMES 實際 relation、欄位／型別／NULL、PK／索引、owner、migration 與 `ymes_app` 權限；`TBLUSRUSERGROUP` 目前只有候選關聯證據，勿以它直接推定 schema／授權。不要讀非必要業務列。
- [ ] 正式 API 從已驗證 session 取得 actor，執行 UR304 entitlement 與資料範圍檢查；不可因 client 提供任意 UserNo 或空條件就列舉所有代理設定。若核准 All，須有穩定排序、分頁／上限、查詢跨度及稽核；SQL 參數化，僅回傳授權範圍內 UserNo／Agent／AgentDate／AgentCreateDate。
- [x] Find 僅是 UI 精確定位，不需要獨立搜尋 API；Print 在舊 Form 隱藏，不需新增匯出。公司端後續已完成 SYS SS101／SS102／SS103，下一項為 SS104「系統建模」。

## HOME UR303 代理現況查詢 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [UR303 規格](docs/modules/USR/代理現況查詢_UR303.md) 與 UR301／UR302。取得部署同版 `objUSRSecurity.LoadUserAgent` source／版本或可核實 SQL；確認 UserNo 是委任人或代理人、`Agent`／`AgentOf` 方向、Core 是否只回傳有效期限內資料、空日期的預設、排序與多 GroupType 重複列。
- [ ] 唯讀核對 YMES 實際查詢 relation、欄位／型別／NULL、PK／索引、owner、migration history、`ymes_app` 權限及 UserSecurity join；`TBLUSRUSERGROUP` 只有既有 MESTEST DDL／YMES catalog 記錄，目前仍是候選表，不能據此假定查詢來源或授權 app。
- [ ] 正式 API 僅回傳授權範圍內的目前 UserNo、Agent、AgentDate、AgentCreateDate；主體取自 session、參數化、固定日期政策、排序與分頁上限。Print 舊版隱藏，無需新增匯出；公司端只完成 Vue DEV，未連 PG／實作 API。
- [x] UR304「代理人查詢」已完成公司端 DEV／規格／handoff；詳 [UR304 規格](docs/modules/USR/代理人查詢_UR304.md)。公司端後續已完成 SYS SS101／SS102／SS103，下一項為 SS104「系統建模」。

## HOME UR302 取消使用者代理人 handoff（2026-12-02）
- [ ] Pull 最新 main，閱讀 [UR302 規格](docs/modules/USR/取消使用者代理人_UR302.md) 與 UR301。取得部署同版 `objUSRSecurity.DelUserAgent`／`LoadUserAgentJoinUserSecurity` Core source、版本或可核實 SQL trace；確認空 Agent／預設日期的刪除條件、全數與單筆的範圍、跨 GroupType 多列、重複關係及沒有符合資料時的回應。標準與 Customer Service 相同，但不等於 Core 語意已知。
- [ ] 唯讀核對 live YMES relation、owner、migration history、索引及 `ymes_app` 權限，確認代理欄位和 UR301 建立代理的實際關係；`TBLUSRUSERGROUP` 只能列為候選目標，未有 Core 證據前不推定、不授權任意 DML、不新增 CREATE／migration。
- [ ] 正式 API 明確分開「刪除本人單一代理」與「清除本人全部代理」，subject 從已驗證 session 取得，使用參數化 SQL／交易並記錄刪除筆數、actor 和稽核。家用端負責正式 API／schema／整合驗收；公司端只交付 Vue DEV。
- [ ] 公司端 UR303 已完成，下一項為 UR304「代理人查詢」。

## HOME UR301 使用者代理人設定 handoff（2026-12-02）
- [x] 修正 DEV 代理設定跨午夜沿用前一天日期：隔離 app-browser 假時鐘驗跨日後拒絕昨日、保留同日較早時間可送，以及換帳號重設當日 23:59:59；未改系統時間或連 API，局部 vue-tsc／獨立靜態複審通過。
- [x] UR301–UR304 DEV gate 與切換登入者重設：四元件 vue-tsc／獨立靜態複審通過，隔離 app-browser 逐頁驗切離 DEV 隱藏假資料；UR301 選擇視窗開啟時切使用者會關閉。正式代理 API、完整頁面操作與資料庫尚未驗收。
- [x] UR301–UR304 共同 PPK／SSH 唯讀 catalog：候選 UserGroup 存在，6 欄及來源複合 PK／PK index 與 CREATE-only 一致，但 app 無 table CRUD／column SELECT、INSERT、UPDATE；UserBasis 存在且 app 有 SELECT。非系統 schema 無名稱含 agent 的 relation；實際代理表、方向、期限及授權仍需來源確認，已列公司待辦。未讀業務列或改遠端。
- [ ] Pull 最新 main，閱讀 [UR301 規格](docs/modules/USR/使用者代理人設定_UR301.md)。取得與部署版一致的 `objUSRSecurity.SetUserAgent`／`LoadUserAgent` Core source、版本或可核實 SQL trace；確認 Service 傳入 UserNo、Agent、AgentDate 後實際新增／替換哪些關聯列，及每個 GroupType、AgentOf 方向與有效期限語意。IC variant 不可代替標準 Core。
- [ ] 唯讀核對 YMES `tblusrusergroup` 及相關 relation、migration history、owner、欄位／型別／NULL／default／PK／unique／index／trigger 和 `ymes_app` 權限。此表有 MESTEST source DDL 與既有 YMES catalog 記錄，但與 UR301 的實際寫入關係尚未證實；`ymes_app` 目前無 table-level SELECT，勿直接授予任意 membership DML。
- [ ] 正式 API 以登入 session 定義目前使用者，不信任 request body 的 subject；驗證目標 Agent 有效、不得自我代理、期限與授權範圍，參數化並交易式更新已核實的關聯，回傳清楚結果與稽核。只在有可信原生 DDL 且 live schema 證實缺物件後才新增 migration；公司端僅完成 Vue DEV，未連 PG／實作 API。
- [ ] 公司端 UR302 已完成，UR303 已完成，下一項為 UR304「代理人查詢」；該功能會另行交付 Form／Service／Core 行為與 handoff。

## HOME UR106 變更密碼安全 handoff（2026-12-02）
- [x] 已修登入／改密碼候選的 NFC 與長度順序，保留既有 hash 驗證與舊短密碼；真端點隔離合成測試及獨立靜態複審通過。實際 App 隔離 app-browser 驗四字元、NFC 128 可送假 POST，超過 4096 與確認不符不送。未部署，正式 HTTP／DB 驗收仍待處理。
- [x] UR102–UR106 預覽加開發環境閘門，五元件單獨 vue-tsc／獨立靜態複審通過；UR106 隔離 app-browser 驗合成 `1234` 可通過示範、確認欄精確比對及切帳號／DEV 清空。UR103–UR105 的個別瀏覽器操作和其他選取問題仍待處理，正式 API／密碼流程未驗收。
- [ ] 修復並隔離驗證 repo 登入／改密碼的正規化與長度不一致：`ChangePasswordAsync` 對 NFC 後密碼驗 4–128 Unicode code points；`LoginAsync` 卻在 NFC 前拒絕原始字串超過 256 UTF-16 units 或 128 code points。例 `a\u030a\u0301` 重複 128 次，NFC 後 128 code points，可通過改密碼長度但相同原始輸入登入被拒。需採一致規則並測正規化等價、原始長度邊界與現有密碼相容，先用合成資料及隔離環境，不直接修改正式登入或帳號。`ymes`／`1234` 在目前 repo 的改密碼 policy 不被長度、封鎖清單或帳號字串規則拒絕；登入另需正確 hash 與有效帳號狀態。使用者已要求不強制額外複雜度。
- [ ] 依 [UR106 規格](docs/modules/USR/變更密碼_UR106.md) 取得部署版 `objUSRSecurity.EditUserSecurity`／登入驗證／PasswordRule source 與版本，核實 `DateFeq`、`WrongNum`、歷史密碼、`ResetPassword`、密碼儲存、交易及 session 失效語意；公司端可讀 Core 缺基礎實作。
- [ ] 唯讀核對 live `"YMES".tblusruserbasis.password` 欄型別、現存 migration 與登入寫入／驗證路徑；UR101 家用端 metadata 記錄 `varchar(255)`。不要從舊 Oracle 50 字元限制縮短欄位、讀出密碼／hash，或直接新增／執行 CREATE-only SQL。
- [ ] 設計登入者限定的密碼變更 API（建議 `POST /api/me/password`，目標 UserNo 取自已驗證 session）；伺服器驗證舊密碼與帳號狀態、確認已核准的雜湊／遷移政策。核對來源 PasswordRule，但 YMES 採使用者確認的密碼政策，不強制額外複雜度；不得信任舊 WinForms `gPassword` 或 client-side 驗證／`PasswordEncoding`。
- [ ] 確認明文密碼只在必要的 request／驗證期間短暫處理，不寫入 log／event／telemetry；加上 rate limit、安全錯誤、稽核、成功後適當 session／refresh token 失效與前端清除。確認 ChangePassword 是否清除首次登入旗標，提供只含合成帳號的驗收案例。
- [ ] 本公司端只完成 Vue DEV 假資料示意，未連 PostgreSQL／實作或驗收正式 API/schema；UR202–UR204 已交付，公司端 UR301 已完成，UR302 已完成，UR303 已完成，下一項為 UR304「代理人查詢」。

## HOME UR105 顯示群組使用者 handoff（2026-12-02）
- [x] 2026-12-04：DEV 查詢模式切換清除舊結果，Find 捲至第一個符合列；隔離合成測試 9 項、vue-tsc 與 app-browser 操作通過。原生重複使用者選取規則及正式 API／資料庫仍待確認。
- [x] 與 UR104 一併 PPK／SSH 唯讀盤點：GroupBasis／UserGroup 已存在但 app 無 SELECT，UserBasis 存在且 app 有 SELECT；未讀業務列或變更遠端。缺少的來源查詢／授權規則已列公司待辦，詳模組。
- [ ] 唯讀核對已存在的 YMES.tblusrusergroup、migration 0124、owner／權限和實際讀取路徑；UR101 家用端 metadata 記錄 `ymes_app` 無 table-level SELECT。不要重建成員表；決定使用安全 view／固定 API 查詢或既有 data-access service 的最小讀取授權。
- [ ] 取得部署版 `objUSRSecurity.LoadUserGroup` 原生 source／版本或去識別 SQL，確認 `UserName` join、空條件的 All 範圍、UserNo／GroupNo 優先順序、`AgentOf`／日期語意及角色／組織資料範圍。勿將另一個 `clsUSRGroup.LoadUserGroup` 當成 Form 實際呼叫的 Core。
- [ ] 實作唯讀 API，明確區分單一 UserNo、單一 GroupNo、受限 All 三種模式；參數化、GroupType 0–6 allowlist、穩定排序、分頁／上限、server-side Function／資料範圍授權與 audit。確認 UserName lookup 與代理欄位僅回傳授權所需資料。
- [ ] 家用端需核對 all-members 查詢不可由空條件意外觸發全表讀取；Grid 僅顯示 UserNo、UserName、GroupNo、GroupType、AgentOf、AgentDate、AgentCreateDate。公司端只完成 DEV 假資料，未連 PostgreSQL／實作或驗收 API；UR106、UR202–UR204 已交付，UR301 已完成，UR302 已完成，UR303 已完成，下一項為 UR304「代理人查詢」。

## HOME UR104 群組權限設定 handoff（2026-12-02）
- [x] DEV 修正搜尋隱藏勾選及控制項對話框目標／背景；隔離 app-browser 驗功能與作業站搜尋隱藏選取、WAIT DISPOSITION 控制項修改並套用，以及 DEV gate。單元件 vue-tsc／獨立靜態複審通過；其餘類別的 browser 操作及正式 API／DB 未驗收。
- [x] PPK／SSH 唯讀盤點：三張 GroupPriv 相關表在 PostgreSQL 全 schema 未找到；Function／Module／OP／ProductionSegment 與候選 AccessoryState 存在且 app 有 SELECT，候選 FunctionControl／AccessoryCategory 同名缺。未讀業務列、未改遠端；缺 DDL 與實際 lookup 名稱已列公司待辦，詳模組。
- [ ] 依 [UR104 規格](docs/modules/USR/群組權限設定_UR104.md) 唯讀盤點 PostgreSQL 全 schema／migration history、owner／權限，以及 `TBLUSRGroupPriv`、`TBLUSRGroupPrivControl`、`TBLUSRGroupPriv_Class`、UR102 群組主檔和 Function／OP／PS／Accessory lookup 的實際 relation、欄位、PK／unique／FK／index、defaults 與使用狀態。公司端只有 Core SQL 欄位引用，沒有完整 schema 證據。
- [ ] 取得部署 MES 同版以上三張權限表的 Oracle `DBMS_METADATA.GET_DDL`／dictionary metadata；現桌機無可用受保護 Oracle profile，未 live 查 MESTEST。核對型別、長度、nullable、default、key、index、trigger、audit 欄位後再決定 migration；不從程式 INSERT 欄位推成完整 CREATE。
- [ ] 正式 API server-side 驗證群組管理權限；查詢受管制功能、有效 Module、OP IssueState=2、ProductionSegment、Accessory 類別／狀態、現有 PrivType 0／1／2／11 權限及 UpdateDBFlag=1 控制項。使用參數化查詢、固定欄位 allowlist、分頁／筆數上限及 audit。
- [ ] 更新 API 要明確區分「未提交此 PrivType」與「傳入空清單以清除」；同一 transaction 更新系統／OP／PS 權限、控制項及模治具類別狀態。核定 PrivType 11 的 `NotSelected` sentinel、群組停用／刪除與功能停用時的授權保留規則；不可接受任意 AdditionalXml／欄位名。
- [ ] 本公司端僅以 DEV 假資料完成互動，未連 PostgreSQL、未實作／驗收正式 API/schema；UR106、UR202–UR204 已交付，UR301 已完成，UR302 已完成，UR303 已完成，下一項為 UR304「代理人查詢」。

## HOME UR103 除外工時項目基本資料 handoff（2026-12-02）
- [x] DEV 修正勾選與單筆操作目標、多選限制、刪除快照及新增後連續 Apply；隔離 app-browser 驗選代碼 2 編輯、選 1／2 停用修改與複製、刪除確認列目標、代碼 3 連續 Apply 與 DEV gate。單元件 vue-tsc／獨立靜態複審通過；正式 API／資料庫未驗收。
- [x] PPK／SSH 唯讀盤點：`TBLUSRShiftExceptionTime`、`TBLUSROperatorLoginExcep` 兩 child 在 PostgreSQL 全 schema 無同名或去底線 relation；主表名稱仍未知，不能斷定主表不存在。未讀業務列或變更遠端；原生 DDL 及歷史刪除規則已列公司待辦。
- [ ] 依 [UR103 規格](docs/modules/USR/除外工時項目基本資料_UR103.md) 唯讀盤點 PostgreSQL 全 schema／migration history，查找除外工時主檔與 `TBLUSRShiftExceptionTime`、`TBLUSROperatorLoginExcep` 的實際 relation、欄位／PK／FK／index／owner／權限；repo 沒有此主檔 CREATE-only，不能推測表名或欄位建 migration。
- [ ] 取得部署 MES 同版 `clsUSRSecurity.Load/Add/Edit/DelExceptionBasis` 原生程式或 Oracle `DBMS_METADATA.GET_DDL`／dictionary metadata。公司端可讀樹缺基礎 Core、桌機無受保護 Oracle profile；不要因 IC variant 或 WorkTime child references 猜出主檔名。
- [ ] 取得主檔原生 DDL 後核實單字元 numeric `ExceptionItemNo` 實際型別／PK／唯一約束、`ExcepReason` 長度、稽核欄位、default、FK／trigger；同時只讀核對 Shift／Operator exception child references 是否允許硬刪、歷史名稱是否需保留。
- [ ] 實作 `/api/user-exception-items` 查詢／新增／修改／刪除。新增／修改由 server 建立 Creator／Reviser／時間；key 唯一且 Edit 不改 key，Reason 最長 50。查詢參數化／分頁；不接受 `AdditionalXml`。硬刪除依舊 Service，但先保護 child references／audit；多選回傳逐筆結果或採明確原子策略。
- [ ] 只在 live PostgreSQL 確認缺 schema 並有原生 DDL 後新增 migration。完成權限、重複 key、原因長度、修改稽核、child reference 及逐筆刪除錯誤測試；公司端只完成 DEV 假資料，未連 PG／實作正式 API。UR202–UR204 已交付，公司端 UR301 已完成，UR302 已完成，UR303 已完成，下一項為 UR304「代理人查詢」。

## HOME UR102 群組基本資料 handoff（2026-12-02）
- [x] 修正 DEV 群組隱藏選取、成員移動、確認視窗目標與背景；隔離 app-browser 驗核准後不選隱藏群組、搜尋隱藏成員不被移入、可見成員移入和切離 DEV 隱藏資料。局部 vue-tsc 與獨立靜態複審通過，正式 API／DB 尚未驗收。
- [x] PPK／SSH 唯讀盤點：`"YMES".tblusrgroupbasis` 已存在 10 欄、PK(groupno)，`TBLUSRUSERGROUP`／`XX_TBLWAITPRIV` 亦存在；`TBLUSRGROUPPRIV` 在全 schema 未找到。app 對三張現有表無 CRUD 或欄級 SELECT／INSERT／UPDATE；未讀業務列、未改遠端。來源 DDL／權限契約待補，詳模組及公司待辦。
- [ ] 唯讀核對 YMES live PostgreSQL 全 schema、既有 migration／DDL history、owner／權限及 `TBLUSRGroupBasis`、`TBLUSRGroupPriv`、`TBLUSRUSERGROUP`、`XX_TBLWAITPRIV` 欄位／型別／defaults／PK／indexes；不要將 `mestest_first_phase_create_tables.sql` 中標為「推測」的 GroupBasis 欄位視為正式 schema。
- [ ] 取得與部署 MES 同版的 Oracle `TBLUSRGroupBasis`、`TBLUSRGroupPriv` 原生 DDL／metadata 後，對照 [UR102 規格](docs/modules/USR/群組基本資料_UR102.md)；現桌機未能使用受保護 Oracle profile，兩表結構缺直接證據。`TBLUSRUSERGROUP` 與 `XX_TBLWAITPRIV` source DDL／CREATE-only 已有 repo references，不要重建或假設 live migration 狀態。
- [ ] 依 UR102 handoff 實作群組清單／CRUD／複製／核准／刪除 API。編輯／核准／刪除由 server 重讀 IssueState／DataStamp；`GROUP BASIS` IssueManagement 缺 Job／Detail 直核、有流程啟動 Pending、核准 2／退回 0；Active 刪除轉 Unused，0／-1 清除關聯後刪除，Pending 拒絕。
- [ ] 實作全量成員替換 API：GroupLeader 必須自動加入，含來源要求的代理人／`GroupType`／`AgentOf` 規則；以交易確保先清除再新增不會留下半套。User lookup／授權限 UserLevel 0／3 排除、GroupLeader 僅 UserLevel 0／1。
- [ ] 一般群組權限維護沿 UR104；THEIL 等待權限只允許 `XX_TBLWAITPRIV` 的 11 個欄位，固定 server allowlist、參數化、transaction、audit。核對現有 service 動態欄位 SQL；不得讓用戶提供任意 FunctionNo／欄位名。
- [ ] 僅在 live catalog 證實缺表／欄位且取得原生 DDL 後新增 forward migration；完成權限、簽核／通知、DataStamp 衝突、多筆部分失敗與成員代理案例驗收。公司端僅完成 DEV 假資料，未連 PG／實作 API；公司端下一項為 UR104。

## HOME UR101 使用者基本資料 handoff（2026-12-02）
- [x] 已建立隔離登入狀態／Cookie 合成候選 `tests/isolated/ur101-auth-state`，18 項斷言通過並經獨立靜態複審；涵蓋原生狀態候選及停用、重啟用、登出後複製 Cookie 的限制。未接正式登入或資料庫；現有帳號遷移、正式 API 整合、可撤銷 session 及部署仍待完成。
- [x] UR101 DEV 加入開發環境閘門、可見資料選取與確認視窗目標保護；隔離 app-browser 驗篩選刪除後不選隱藏帳號、群組、直接核准、編輯中切離 DEV 及重設。單元件 vue-tsc 與獨立靜態複審通過；正式 API／完整表單／密碼流程與部署尚未驗收。
- [ ] Defaults：正式 UserBasis 的 `issuestate`／`usertype`／`changedate`／`resetpassword` 均 NOT NULL 但無 default；目前登入 repository 無 UserBasis INSERT，變更密碼明確寫入 changedate／resetpassword、rehash 明確寫 changedate，不依賴這四個 defaults。後續建立使用者必須顯式給值，是否補來源 defaults 應先評估既有應用相容、備份及安全 migration，不能直接套用 CREATE-only 或縮短 password 欄。
- [ ] 登入狀態契約衝突：`AuthRepository.FindByUserNoAsync` 目前把 `tblusruserbasis.issuestate=1` 視為可登入，`AuthEndpoints` 依 `IsActive` 放行；UR101 原生 Form／Service 交接則為 0=Unfrozen、1=Pending、2=Active、-1=Unused。同一張表的這兩種解讀不一致，可能放行 Pending、拒絕 Active。此為目前 repo 程式靜態證據，不能未核實便宣稱正式 image 內 SQL 已同版；未讀任何帳號或密碼列。
- [ ] 登入查詢 `issuestate=1` 可追至 baseline `ccf3bcf`；0004 移除獨立 `is_active` 欄並改用主檔，未記狀態值遷移；原生 0／1／2／-1 規格已由 UR101 提供。正式 `ymes-api` 當次 image 為 `sha256:803e9dd7349f50dbde9b1e82afb8acbf4ad18ce36cf13851da44efbc91334fb9`（RT310，running），該運行中 DLL SHA-256 為 `cc813300e2d4a5799d44ee953bce7b4f6b764bbd9c8efd2e7b0fe9c33cf59f80`，同 hash 的本機發行 DLL 經唯讀 IL 解碼，`<FindByUserNoAsync>d__2.MoveNext` 載入包含 `u.issuestate = 1` 的 SQL，`<LoginAsync>d__3.MoveNext` 含 `FindByUserNoAsync` 與 `get_IsActive` 呼叫；此為靜態呼叫證據，未動態驗證正式登入或讀帳號資料。
- [ ] 先確認正式 image 原始行為與現有 YMES 1 狀態帳號的安全分類及回復方案；在隔離合成資料驗證四態登入、密碼驗證、重設與遷移，保留既有 Demo 登入可用性。禁止直接把 1／2 都視為 Active 或未確認即修改正式帳號狀態；既有正式 API 發行自動審查限制不得繞過。既有 cookie 為 8 小時滑動有效，`/auth/me` 僅讀 claims、未見 cookie 狀態重驗；停用／降權後既有 session 失效亦需設計與獨立測試。
- [x] PPK／SSH 唯讀盤點：UserBasis、UserGroup、Department、Shift、Customer 均存在於 `"YMES"`；主檔 21 欄與 source 欄位名／NULL／PK 一致，password 現為 varchar(255)，未設來源列出的四項 default。UserGroup 的 agentof 實際 NOT NULL；完整欄位與 app 權限見模組文件。未讀帳號／密碼資料、未修改遠端；原生 Core／簽核規則缺項已列公司待辦。
- [ ] 唯讀比對 live PostgreSQL catalog／migrations 與 [UR101 規格](docs/modules/USR/使用者基本資料_UR101.md)、`database/reference/mestest_ur101_user_basis_create.sql` 及 repo Oracle DDL；確認 `TBLUSRUSERBASIS` defaults／欄位／PK／時間型別、TBLUSRUSERGROUP NULL／PK 語意及 Department／Shift／Customer lookup。桌機沒有 protected Oracle profile，未 live 查 MESTEST。
- [ ] 核實 UR101 部署版 `iMESUserManager.clsUSRSecurity` Core、`Changedate` 更新與 transaction 行為，以及 USER BASIS IssueManagement 設定／附件／群組流程；依 direct／Pending 分支建立正式審批與原子狀態轉換。
- [ ] 設計並實作授權、參數化、分頁查詢及 CRUD／Copy／Delete／Approval／group APIs。服務端強制 Function／Administrator／UserLevel／UserType／欄位狀態與資料範圍；Active 刪除轉 Unused，Unfrozen／Unused 移除前原子清理群組，Pending 拒絕。
- [ ] 密碼 API 永不回傳 Password；用伺服器端強雜湊、rate limit、稽核及登入遷移／重設策略，不能沿用 legacy reversible encoding。確認動態 PasswordRule 與首次登入旗標；設定併發寫入保護，不假設來源有 DataStamp。
- [ ] 只有 live schema 比對證實缺表或欄位後才新增 migration；CREATE-only handoff 不是 migration，桌機未連 PostgreSQL／未執行 SQL。完成後更新家用待辦並提交。

## HOME IW105 查詢警示通知記錄 handoff（2026-12-02）
- [x] 2026-12-04 以 12 項合成 Vue 測試核 CSV 內容與特殊字元；app-browser 隔離站另核兩筆匯出 Blob、BOM 與欄位，下載檔未讀回。詳 [IW105 模組](docs/modules/IEW/查詢警示通知記錄_IW105.md)。
- [ ] 以 app-browser 取得合成 CSV 實際下載檔並讀回核對；本次下載事件未取得，Blob 檢查不可視為下載檔驗證。
- [x] IW105 DEV 修正獨立日期勾選、無效查詢及條件變更後匯出舊結果、DEV 關閉重設；隔離 app-browser 驗 6 筆查詢、事件篩選 2 筆、條件變更停用匯出、已勾日期缺值、單勾結束時間及雙邊反序、DEV 重設。單元件 vue-tsc 與獨立靜態複審通過。僅合成資料，正式 API／資料庫與部署未驗收。
- [x] PPK／SSH 唯讀盤點 PostgreSQL 全 schema：`TBLIEWAUTORUNDETAIL`、`TBLIEWAUTORUNLOG`、`TBLIEWALERTRECIPIENTS` 及事件主檔均未找到；repo migration／reference 無 AutoRun Detail／Log DDL。未讀業務列或變更遠端；缺件、join／日期／權限及 Worker 參數疑點已列公司待辦。
- [ ] 唯讀盤點 PostgreSQL catalog／migration／API；取得 `TBLIEWAutoRunDetail`、`TBLIEWAutoRunLog` 同版 Oracle DDL／metadata 前不猜 schema，依 [IW105 規格](docs/modules/IEW/查詢警示通知記錄_IW105.md)核對欄位、鍵、索引與保留政策。
- [ ] 修正／驗證 Core AlertNoticeLog JOIN：舊 SQL 寫 `b.AlertEventID=b.AlertEventID`，確認正確 AlertEventID／InformationID key，避免跨事件錯連／重複。查詢改參數化 allowlist，加入服務端 Function／Creator 範圍、穩定排序／分頁／timeout，不接受任意 AdditionalXml。
- [ ] 在來源部署／provider 確認 Worker SQL placeholder `:p58` 與綁定 `p8` 是否造成插入失敗；以去識別結果確認通知明細的實際生成時點和交易。不得用通知明細推論通道送達成功。
- [ ] 確認 NoticeLevel／RecipientType ValueList、收件者及 NoticeInformation 欄位遮罩／匯出授權、稽核與保留。公司端只完成 DEV 合成資料預覽，IEW FunctionKey 已完成，USR UR101–UR103 已接續交付；公司端目前續做 UR104。

## HOME IW104 查詢警示執行記錄 handoff（2026-12-02）
- [x] IW104 DEV 修正日期驗證、舊查詢狀態、確認視窗及操作目標與 DEV 預覽重設；isolated app-browser 驗未勾日期查詢、日期空值／反序、條件變更停止操作與匯出、同 InformationID 不同記錄的繼續／暫停／手動關閉、確認窗背景隔離及開發預覽重設。單元件 vue-tsc 與獨立靜態複審通過；僅合成資料，正式 API、Worker 與部署未驗收。
- [x] PPK／SSH 唯讀盤點 PostgreSQL 全 schema：`TBLIEWAUTORUNLOG`、`TBLIEWAUTORUNSTATE` 與事件 lookup 表均未找到；repo migration／reference 無兩張 AutoRun 表 DDL。未讀業務列或修改遠端；缺件及狀態交易／時間單位等規則已寫入公司待辦。
- [ ] 唯讀盤點 PostgreSQL catalog／migration／API，取得 `TBLIEWAutoRunLog`、`TBLIEWAutoRunState` 同版 Oracle 原生 DDL／metadata 前，不猜 schema／migration；依 [IW104 規格](docs/modules/IEW/查詢警示執行記錄_IW104.md)核對欄位、鍵、FK、索引及保留政策。
- [ ] 查詢 API 參數化、allowlist、分頁／日期跨度／timeout；修正舊版 Form 附加 AlertCreator 但 Service/Core 忽略造成的非管理者資料範圍缺口，由登入態強制權限。
- [ ] 狀態 API 在服務端原子驗證 0→1 暫停、1→0 繼續、0／1→2 手動關閉及角色權限；手動關閉交易清除現況列，處理 worker 自動關閉競態、重複操作及審計。
- [ ] 釐清 RunTime 單位：舊 Worker 自動關閉寫分鐘，Form 手動關閉寫秒，而 Grid 標 RUNTIME_SEC；正式 API／schema 統一單位及精度。ReturnMsg 遮罩、匯出與保留期限也需定義。
- [ ] 公司端 DEV 僅模擬查詢／狀態變更／CSV，沒有呼叫 PostgreSQL、Worker、正式 API 或部署；IW105 已接續完成，IEW 分類已完成；下一項依全域清冊盤點。

## HOME IW103 查詢警示觸發記錄 handoff（2026-12-02）
- [x] IW103 DEV 修正管理者視角切換後殘留的查詢與建立者、無效條件殘留結果、條件變更提示與開發預覽切換重設。隔離 app-browser 驗一般使用者 5 筆、管理者 DEV-2044 3 筆、切回清空、條件提示、欄位未配對、日期反序與預覽關閉再開啟；單元件 vue-tsc 與獨立靜態複審通過。僅合成資料，未連正式 API／資料庫或部署。
- [ ] 日期清空時 DEV 目前視為無界；原生 WinForms 日期欄預設有值，正式是否必填與最大期間待來源確認，不能將此行為視為正式契約。
- [x] PPK／SSH 唯讀盤點 PostgreSQL 全 schema：`TBLIEWALERTEVENTLOG` 及相關 `TBLIEWALERTEVENTBASIS`／`TBLIEWALERTBASIS` 均未找到，repo migration／reference 亦無 EventLog DDL；未讀業務列或修改遠端。原生 DDL、查詢與權限規則已列入公司待辦。
- [ ] 家用端先只讀檢視 PostgreSQL catalog／migrations 與 API，不複製公司端猜測 DDL；`TBLIEWALERTEVENTLOG` 同版 Oracle DDL／metadata 尚缺，依 [IW103 規格](docs/modules/IEW/查詢警示觸發記錄_IW103.md)取得可信來源後再決定 schema／migration。
- [ ] 建唯讀查詢 API：明確 allowlist 篩選、參數化 LIKE、AlertEventID／LogID／Field filters、exact event name／creator、含邊界時間；登入者非管理者資料範圍由服務端強制，不能信任 client Creator。
- [ ] 加分頁／最大查詢期間／statement timeout／穩定排序；取得 DDL 後再評估索引。完整支援 AlertType 1–8，確認日期時區、欄位遮罩、稽核與保留政策；不接受任意 SQL 或 AdditionalXml。
- [ ] 公司端 DEV 使用固定合成記錄，未連 PostgreSQL、未建 schema／migration 或實作正式 API；IW104、IW105 已接續完成，IEW 分類已完成；下一項依全域清冊盤點。

## HOME IW102 警示資料設定 handoff（2026-12-02）
- [x] IW102 DEV 修正非開發區假資料露出、新增／複製後連續 Apply 與隱藏選取、視窗背景及刪除目標；隔離 app-browser 驗操作與單元件 production build gate，typecheck／獨立複審通過。正式服務／ACL／SQL 模板尚未完成。
- [x] IW101 同次 PPK／SSH 唯讀盤點已核 PostgreSQL 全 schema，`TBLIEWALERTBASIS` 與事件引用表皆未找到；repo migrations／reference 無對應 DDL，未讀業務列或修改遠端，詳 IW102 模組。
- [ ] 取得同版 Oracle DDL／metadata 後才核對欄位、index／constraint／trigger 與 app ACL；不從 Core 動態 INSERT／UPDATE 猜 schema。
- [ ] 取得去識別同版 MESTEST `TBLIEWALERTBASIS` 原生 DDL／dictionary metadata：owner、欄位型別／長度語意／nullable/default、PK／unique／FK／完整 index／trigger、DataStamp 初值／型別，及 `ALERTTYPE` ValueList。公司桌機沒有可用受保護 Oracle profile，未 live 查。
- [ ] 依 [IW102 規格](docs/modules/IEW/警示資料設定_IW102.md)設計固定 AlertType／AlertDBType enum、AlertNo 正規化與唯一性、服務端授權／稽核、DataStamp compare-and-increment／affected-row 衝突結果。檢查被刪 `AlertNo` 的事件引用和正式 FK／retention 政策後再定義刪除交易。
- [ ] 不接受／執行一般 Web client 提交的任意 `AlertScript` SQL。以固定 server-side query/template ID、AlertType 對應 relation／必要欄位 allowlist、唯讀 DB identity、參數化／timeout／row limit 重作；若保留管理員自訂查詢，另設 allowlist、read-only 限制、審查、權限及稽核。
- [ ] 公司端只完成 Vue DEV／來源規格，沒有執行 Script、連 PostgreSQL、建 schema／migration 或實作正式 API；IW103–IW105 已接續完成，IEW 分類已完成；下一項依全域清冊盤點。

## HOME IW101 警示事件設定 handoff（2026-12-02）
- [x] IW101 DEV 修正非開發區露出假資料、隱藏選取、視窗背景與目標／身分保護、數字週期保存；隔離 app-browser 驗開發區 gate、週期 5／0、複製後篩選及本人／他人逐筆刪除，單元件 typecheck 與獨立複審通過。正式 API／ACL／通知服務尚未完成。
- [ ] 排程日期／月份空值及 0 的正式規則仍待原生來源確認，不能把本次 DEV 數字範圍測試視為完整日期驗收。
- [x] PPK／SSH 唯讀盤點 PostgreSQL 全 schema 及 repo migration／reference：IW101 五張直接表均未找到；owner／app ACL／欄位／索引不適用，未讀業務列或修改遠端，詳模組文件。
- [ ] 取得同版 Oracle DDL／metadata 後才核對映射及權限，不依 Core 動態 INSERT／SELECT 猜 schema 或 CREATE-only。
- [ ] 取得去識別同版 MESTEST `TBLIEWALERTEVENTBASIS`、`TBLIEWDEFAULTEVENTBASIS`、`TBLIEWALERTCONDITION`、`TBLIEWALERTRECIPIENTS`、`TBLIEWALERTBASIS` 原生 DDL／dictionary metadata，含 owner、欄位型別／長度／nullable／default、PK／unique／FK、indexes、triggers、權限與通知／等級／排程 ValueList；缺項附零筆結果。公司桌機未持有可用受保護 Oracle profile。
- [ ] 根據 [IW101 規格](docs/modules/IEW/警示事件設定_IW101.md)映射 schema、key／transaction 和正式 UI 權限。服務端推導登入者，強制 IW101 entitlement 及 Creator ownership／Level 0 規則；CRUD 交易寫主檔、條件、收件者，定義多選刪除全有全無／部分成功與審計。
- [ ] 固定 server-side 預設事件／警示資料模板 allowlist；不接受 client 任意 `AdditionalXml`、SQL、DataSource、`QueryScript`／`InsertName`。收件者 lookup 限制群組／使用者範圍；通知整合與排程 worker 分開設計，保護收件對象與通知內容。
- [ ] 公司端僅完成 DEV／來源規格，未連 PostgreSQL、未建 schema／migration、未實作正式 API；IW102–IW105 亦已完成，IEW 分類已完成；下一項依全域清冊盤點。

## HOME ATB02 B2B排程歷史紀錄查詢 handoff（2026-12-02）
- [x] ATB02 DEV 修正無效日期殘留、條件變更的舊結果提示及假列同 TransactionID 的明細錯位；app-browser 驗查詢排序、NULL EndTime 排除、同編號明細、無效日期、假資料條件 OR／AND、重複條件與客戶篩選。單元件型別檢查及獨立複審通過；正式欄位語意與 API 待來源核實。
- [x] ATB02 隔離 app-browser 補驗：FromDate 晚於 EndDate 時 Query 回 0 筆且無日期警告；還原後可查回 5 筆假資料。此為 DEV 實測，正式查詢策略與原生 flex 實際欄位仍待公司確認。
- [x] PPK／SSH 唯讀盤點 PostgreSQL 全 schema 及 repo migration／reference：`TBL_BB2BTransactionLog`、`TBL_BB2BTransactionDataLog` 均未找到；當次 owner、app ACL、欄位及索引不適用，未讀業務列或修改遠端。詳模組文件。
- [ ] 取得同版去識別 MESTEST 原生 DDL／metadata 後核對欄位、可靠唯一鍵、indexes／FK／triggers／retention；來源未到前不建立表或猜 CREATE-only。
- [ ] 取得 `TBL_BB2BTRANSACTIONLOG.EXECUTIONRESULT` ValueList 設定與代碼標籤；確認時間欄位型別／精度、RunTime 單位、EndTime NULL 語意及 Query 權限範圍。
- [ ] 依 [ATB02 規格](docs/modules/AUT/B2B排程歷史紀錄查詢_ATB02.md)設計登入授權、固定欄位投影、參數化 CustomerNo／JobNo／Result／FromDate／EndDate 與固定 KeyField1–3 條件；固定欄位 allowlist，不接受任意 Additional XML／SQL，增加日期跨度／timeout／分頁／穩定排序。
- [ ] 評估 `tbl_BB2BTransactionDataLog` payload 敏感性與權限。舊 Form 的 XML 詳細 Service 呼叫已註解，GetXML／SaveXML 按鈕隱藏；若產品需 payload API，另做授權、稽核、遮罩及 retention，列表不回傳 Request／Response。
- [ ] 公司桌機未連 PostgreSQL、未實作正式 API／schema；公司端下一項依 FunctionKey 清冊盤點未完成項目。

## HOME ATB01 B2B排程設定 handoff（2026-12-02）
- [x] ATB01 DEV 修正隱藏選取誤刪、操作目標與編輯／刪除窗背景防護；app-browser 隔離驗選取、主鍵鎖、編輯、複製密碼、啟停、Queue 及刪除確認，單元件型別檢查與獨立複審通過。詳模組文件；正式 API／worker 仍待來源。
- [x] 以 PPK／SSH 唯讀盤點 PostgreSQL 全 schema 及 repo migration／reference：`TBL_BB2BSCHEDULEJOB`、`TBL_BB2BSCHEDULEQUEUE` 均未找到；當次不存在，欄位、索引、owner 與 app ACL 不適用。未讀業務列或修改遠端，詳 ATB01 模組。
- [ ] 取得同版去識別 MESTEST 原生 DDL／ValueList metadata 後核對欄位、keys／FK／indexes／triggers／DataStamp 與所需 app 權限；勿由 Core 動態 INSERT 猜完整 schema。
- [ ] 核實 Function ACL、`B2BADMIN` 使用者群組／刪除限制及 legacy DataStamp 行為。正式 Job／Queue API 參數化並以 server identity 授權；定義 `(CustomerNo, JobNo)` 唯一性、transaction、affected rows、Queue 原子防重複、worker 狀態機及孤兒 queue 清理／retention。
- [ ] Legacy `DelMesAutoRunJob` 將相同主檔 DELETE 加入 SQL collection 兩次，且不清 `tbl_BB2BScheduleQueue`；不可照搬，先定義交易／FK／queue cleanup。舊 Core 以字串串接 SQL。
- [ ] RemotePassword 由 Form Base64 後送 Service，Base64 不是加密；Queue 也會複製該欄位。正式 API 不回傳密碼、使用 server-side secret vault，錯誤／稽核 log 遮罩。固定 B2B library／protocol／endpoint allowlist，遠端網址防 SSRF，worker 套 egress policy；不可接受 client 任意 IP／URL／DLL method。
- [ ] 按 [ATB01 規格](docs/modules/AUT/B2B排程設定_ATB01.md)補 MESTEST DDL／ValueList 與 PostgreSQL catalog 後再決定映射；公司端未連 PostgreSQL／未建立 schema／未實作正式 API。公司端已交付 ATB02。

## HOME AT102 排程歷史紀錄查詢 handoff（2026-12-02）
- [x] AT102 DEV 修正初始查詢、選取與刪除對象；隔離 app-browser 驗證單筆、全選、取消、同時間不同狀態僅刪選取列及空日期清除，單元件 vue-tsc 通過。缺件已列公司待辦；詳模組文件。
- [x] AT102 隔離 app-browser 補驗起訖反序：選取假列後使起始晚於結束，查詢顯示錯誤並清除結果、選取與明細操作；還原日期後查回 4 筆。確認視窗由隔離 host 模擬，正式 API、資料庫與部署尚未驗收。
- [x] PPK／SSH 精確唯讀盤點 PostgreSQL 全 schema `TBLMESAutoRunLog` 去底線名稱，所有 relation 種類均無相符；repo migrations／reference 未找到對應定義。owner／app ACL／欄位／索引不適用；未讀業務列、未改遠端，詳模組。Oracle 同版 DDL／metadata 仍待公司補件。
- [ ] 取得去識別同版 MESTEST `TBLMESAutoRunLog` dictionary：欄位型別／長度／nullable／default、PK／unique／FK、索引、trigger 與明確零筆結果，並確認 Status 值、RunTime 單位／負值、EndTime NULL、資料保留與刪除政策。
- [ ] 若正式來源和 schema 足以實作，按 [AT102 規格](docs/modules/AUT/排程歷史紀錄查詢_AT102.md)設計登入授權、固定欄位 allowlist、參數化 JobNo／ServerName 精確查詢及 StartTime >=／EndTime <=。加查詢範圍／timeout／列數上限和穩定排序；detail 使用可信唯一鍵。
- [ ] 評估 AT102 舊 Form 的多筆 Delete：Core 逐筆以 JobNo／Status／StartTime 刪除、不含 EndTime；正式端須確認 row key、每筆 affected count、retention、審計與交易，未確認保留政策前不要提供無限制刪除 API。公司端未連 PostgreSQL／未實作正式 API/schema。
- [ ] 公司端已交付 ATB01；下一項 ATB02「B2B排程歷史紀錄查詢」。

## HOME RT708／RT902／RT903 來源盤點（2026-12-02）

- [x] PPK 唯讀 catalog：RT708 三張 ReportMap、Target、Method 表及 RT902／903 共用 RT706 七張報表設定／稽核表全 schema 無同名或去底線別名；SYSFunction、SYSMenuItem、USRUserBasis 存在且 app 有 SELECT，USRUserGroup 存在但 app 無 SELECT。未讀業務列或變更遠端，詳各模組。
- [ ] RT708 DDL、Function ACL 及 RT902／903 實際 Script、設定及資料範圍沿公司端待辦補件，勿用 DEV 假資料推定正式資料表或授權。
- [ ] RT706／RT902／RT903 共用路徑切換 query 的畫面重建修正在候選分支 `codex/rt706-route-qa-20261202`；實際 App 隔離 app-browser 已驗選單切換、RT902／RT903 直接相鄰 query、歷史前進／後退、TargetID／TargetChartID 與結果清空。候選快照 Vite production build 通過，但完整 vue-tsc 因 Node 預設約 2 GB heap OOM 中止；目前可用記憶體不足以安全調高，待資源充足時複驗完整型別檢查後再合併部署。

## HOME AT101 排程設定 handoff（2026-12-02）

- [x] AT101 DEV 元件已修正選取與操作目標錯位、搜尋隱藏選取及編輯中背景篩選；app-browser 以隔離合成資料確認勾選、啟停、編輯、刪除、多選、鍵盤搜尋及 DEV 切換，單元件型別檢查通過。詳模組文件；正式 API／worker 仍待來源契約。

- [x] PPK／SSH 唯讀 catalog：Job、Core 指稱 Queue、候選 JobQueue 及 `tblmesautorun*` 在全 schema 均無 relation；`YMES.tblsysfunction`／`tblsysmodule` 存在、owner postgres、app SELECT，PK 分別為 functionno／moduleno。未讀業務列或修改遠端；原生 DDL／metadata 沿 RT609–RT611 公司待辦，Queue 實際名稱與 worker／權限契約仍待確認。
- [ ] 按 [AT101 規格與 handoff](docs/modules/AUT/排程設定_AT101.md) 唯讀盤點 PostgreSQL 全部 schema、migration、owner 與 ymes_app 權限；不要讀業務列或用 DEV fixtures 推 schema。
- [ ] 取得去識別 MESTEST TBLMESAUTORUNJOB、TBLMESAUTORUNQUEUE 的 source DDL／metadata，核對 primary／unique keys、DataStamp、RunFrequent、參數／說明欄位、Queue 狀態與時間欄位、索引及交易行為，再映射至已存在的 PostgreSQL schema。可信 DDL／metadata 未到前不建立表、不提供猜測 CREATE-only SQL。
- [ ] 確認 legacy UserPriv／FunctionKey 授權，在服務端固定 JobName allowlist、型別化參數與 schedule validation；設計受權限保護的 Job CRUD／enable／queue API、原子防重複 queue 與審計。不可接受 client 任意 DLL method、SQL、worker server 或 Queue status。
- [ ] 把 AutoRun worker 的身份、原子 claim／鎖定、錯誤重試、逾時恢復、結果 log、參數來源與 Job allowlist 定為獨立後續工作；AT101 DEV 手動 Run 只模擬 Queue，沒有執行 Job。公司端已交付 AT102／ATB01／ATB02。

## HOME RT903 產品作業站資源檢視 handoff（2026-12-02）
- [ ] 按 [RT903 規格與 handoff](docs/modules/RPT/產品作業站資源檢視_RT903.md) 唯讀核 PostgreSQL 全部 schema、migration、owner 與 `ymes_app` 權限；RT706 共用 ReportBasis／ScriptCondition／ReportPrinciple／VisibleField／TableCondition／ChartSetting／QueryLog 設定表 DDL 缺件沿既有待辦一次處理，不讀業務列或猜表。
- [ ] 提供去識別 MESTEST ReportBasis（固定 `ReportId=PRODUCT OPRESOURCE QUERY`）、ScriptCondition、ReportPrinciple、VisibleField、TableCondition、ReportMode／DataSource／Chart 設定及原始 ReportScript。查明實際產品作業站資源來源、join、欄位、排序、lookup、列級範圍及運算結果後，再映射 PostgreSQL 並補可信 CREATE-only refs；目前 repo 只有 FunctionNo seed，沒有 RT903 報表設定列。
- [ ] 查詢 API 固定 ReportId／已核准資料來源，登入者由 server identity 推導並檢查 RT903 entitlement／資料範圍；只收核准後的產品／版本／OP／資源條件，參數化唯讀查詢，限制列數／timeout，依授權欄位回傳。不得收 client ReportScript／DataSource／SQL／任意欄位／InsertName／ReportMode。
- [ ] 公司端只交付 DEV／來源規格與 handoff，未連 YMES PostgreSQL、未建 migration／schema、未實作正式 API。公司端下一項為 AT101「排程設定」。

## HOME RT902 工單作業站資源檢視 handoff（2026-12-02）

- [ ] 按 [RT902 規格與 handoff](docs/modules/RPT/工單作業站資源檢視_RT902.md) 先唯讀核 PostgreSQL 所有 schema、migration、owner 與 `ymes_app` 權限；RT706 共用 ReportBasis／ScriptCondition／ReportPrinciple／VisibleField／TableCondition／ChartSetting／QueryLog 設定表 DDL 缺件沿既有待辦一次處理，不讀業務列或猜表。
- [ ] 提供去識別 MESTEST ReportBasis（固定 `ReportId=MO OPRESOURCE QUERY`）、ScriptCondition、ReportPrinciple、VisibleField、TableCondition、ReportMode／DataSource／Chart 設定及原始 ReportScript。從 ReportScript 查明實際業務來源表、join、欄位、排序、lookup、列級範圍及運算結果後，再映射 PostgreSQL 並補可信 CREATE-only refs；目前 repo 只有 FunctionNo seed，沒有 RT902 報表設定列。
- [ ] 查詢 API 固定 ReportId／已核准資料來源，登入者服務端檢查 RT902 entitlement／資料範圍；只收核准後的工單／產品／OP／資源條件，參數化唯讀查詢，限制列數／timeout，依授權欄位回傳。不得收 client ReportScript／DataSource／SQL／任意欄位／InsertName／ReportMode。
- [ ] 若要稽核，user、ReportId、時間及條件摘要由 server 產生並走受控寫入；不要照搬 Core SQL 字串拼接。公司端沒有連 PostgreSQL、未實作 API/schema。

## HOME RT708 報表索引 handoff（2026-12-02）

- [ ] 唯讀核對 PostgreSQL 全 schema 的 `tblrptreportmap`、`tblrptreportmap_target`、`tblrptreportmap_method`、`tblsysfunction` 及既有導航／權限結構、migration、owner 與 `ymes_app` 權限；不要讀不必要的業務列。公司 repo 無可信同版 Oracle DDL／metadata，桌機無受保護 Oracle profile，未猜表結構或 CREATE。
- [ ] 按 [RT708 規格與 handoff](docs/modules/RPT/報表索引_RT708.md) 確認正式 Target／Method／Map 欄位、排序、孤兒 FunctionNo 及登入者授權契約；可信 DDL 未到前不建表。
- [ ] 正式 API 由登入 identity 套用 Function ACL，只回傳已授權的 Target／Method／FunctionNo。瀏覽器不可指定 UserNo、ExecutionFile、FormName、webURL 或 SQL；點擊後 server 再驗 FunctionNo entitlement，僅映射到固定 YMES Web route，絕不執行 DB 中的 DLL／外部檔案／任意 URL。
- [ ] 若要支援 Map 編輯，先另行取得 Form／Service／Core 寫入證據與正式 DDL，再定義受權限保護的交易式維護 API；RT708 現有 Form 只有查詢／Close。公司端未連 PostgreSQL、未實作正式 API/schema。

## HOME WP112 0148 正式建表（2026-12-02）

- [x] 依 MESTEST 原生 DDL／metadata 正式套用 0148，建立空表 `"YMES".xx_tbloemo_os_bu1`，套用後 catalog／ACL 檢查通過；未授權 `ymes_app`，四容器狀態不變。不要重跑；詳 [WP112 模組](docs/modules/WIP/工單撤派工.md)。
- [x] 套用前備份 `/opt/ymes/backups/ymes-before-wp112-0148-kot8RalY.dump` 已完整讀取驗證，尚未還原演練；備份 hash、檔案權限與時間見模組文件。
- [ ] 依 API 實際需要處理應用帳號權限，等待公司補 `TBLSYSSERIALCREATEMAX` 字元長度語意及外部 THSAP 契約，完成 provider／交易並驗證；不能把建表視為正式功能完成。

## HOME RT707 訂閱管理 API／schema handoff（2026-12-02）

- [ ] 家用候選分支 `codex/rt707-entry-qa-20261202`（`24b6815`）含 RT707 隱藏選取、數值／日期驗證與單次入口防護。最終候選實際 App 隔離 app-browser 已驗 Demo、RT706 帶報表與條件進 RT707、假訂閱建立、缺失／舊／過期／未來／格式錯誤入口、合法空條件與重放；六元件 vue-tsc 通過。完整 App vue-tsc 尚未完成、最終版完整 build 未重跑，仍須完整檢查後才合併部署。詳候選分支 RT707 模組紀錄。
- [x] RT707 DEV 候選已修正相對日期空天數／月年結束時間空值與切換使用者失效草稿；隔離 app-browser 與元件型別檢查通過，已保存於候選分支。此為假資料保護，正式身份與資料授權仍待實作。
- [x] PPK／SSH 唯讀確認三張訂閱表與共用 ReportBasis／ScriptCondition 全 schema 無同名或去底線別名 relation；owner／app SELECT／欄位／索引不適用。共用 `"YMES".tblusruserbasis` 存在、app 有 SELECT，userno／emailaddress 欄亦可讀；未讀業務列或修改正式庫。詳 [RT707 模組](docs/modules/RPT/訂閱管理_SUBSCRIPTION_MANAGEMENT_RT707.md)。
- [ ] 三張訂閱表結構沿公司端 RT102 共用 DDL 待辦、ReportBasis／ScriptCondition 沿 RT102／RT706，不重複索取。待來源及 owner/排程契約確認後才規劃 migration／API，不以合成樣本猜表。

- [ ] 待可信來源交付後核對來源同步、必要權限與 migration；2026-12-02 已完成 PostgreSQL catalog 唯讀盤點，三張訂閱表缺少，owner 與表權限不適用。公司端 Form／Core 可確認 `TBLRPTSUBSCRIPTION`、`TBLRPTSUBSCRIPTIONCOND`、`TBLRPTSUBSCRIPTIONPERIOD` 欄位名，但 repo refs 沒有可信同版 Oracle CREATE DDL／metadata；RT102 家用端 catalog 紀錄列為未建表。補取可信 DDL 前不要推定欄位型別、長度、PK／FK 或 index，也不要直接建立表。
- [ ] 按 [RT707 規格與 API handoff](docs/modules/RPT/訂閱管理_SUBSCRIPTION_MANAGEMENT_RT707.md) 設計登入者 owner scope、ReportID 管理授權、訂閱 CRUD、條件／期間子列原子更新及排程 runtime 更新 API。RT102 `DefMode=0` 的跨使用者篩選需釐清授權；不可信任 request UserNo、SubscriptionID owner 或 client NextRunTime。
- [ ] 已核實 DDL 與正式權限後，補 CREATE-only/migration 與 owner-aware API；參數化 SQL，交易涵蓋主表及兩張子表更新／刪除。不要沿用 Core 字串 SQL。背景排程／寄信／XLSX 產檔分離一般 CRUD 權限。

## HOME RT706 描述語言報表查詢（SCRIPT REPORT）API／schema handoff（2026-12-02）

- [x] DEV 預覽修正良率圖加總、查詢條件摘要、指定圖表頁籤與數值條件；隔離 app-browser 已驗七筆和三筆篩選、加權良率、查詢摘要快照、TargetChartID、數值下限、In 等價數字及錯誤輸入。僅合成資料、未部署；計算方式不能視為正式報表契約，詳 RT706 模組。
- [x] 以 PPK／SSH 唯讀核對正式 PostgreSQL 七表：`TBLRPTREPORTBASIS`、`TBLRPTSCRIPTCONDITION`、`TBLRPTREPORTPRINCIPLE`、`TBLRPTVISIBLEFIELD`、`TBLRPTTABLECONDITION`、`TBLRPTMESCHARTSETTING`、`TBLRPTREPORTQUERYLOG` 在所有 schema 無同名 relation；owner／`ymes_app` SELECT／索引均不適用。未讀業務列或變更遠端，詳 [RT706 模組](docs/modules/RPT/描述語言報表查詢_SCRIPT_REPORT_RT706.md)。
- [ ] 七表同版 Oracle DDL／完整 metadata 與去識別報表設定契約已列公司端待辦；取得後核對再規劃 migration、最小權限與 API。不得猜表或將 DEV 合成結果當正式資料。

- [ ] 待公司交來源後核對 source sync 與所需權限；已完成現有 PostgreSQL catalog 唯讀盤點（七表均缺）。公司 repo 尚無 `TBLRPTREPORTBASIS`、`TBLRPTSCRIPTCONDITION`、`TBLRPTREPORTPRINCIPLE`、`TBLRPTVISIBLEFIELD`、`TBLRPTTABLECONDITION`、`TBLRPTMESCHARTSETTING`、`TBLRPTREPORTQUERYLOG` 可核實同版 Oracle DDL／metadata。桌機未連 MESTEST，先按 live schema／現有 migration 核對；不能以合成報表或本文件猜 CREATE SQL。
- [ ] 從已核准的去識別 ReportId 清單逐個覆核 ReportType／ReportLevel／ReportDBType、ReportScript 使用的表欄位、row-level scope、Function／資料 ACL、VisibleField／ShowOrder、TableCondition、ScriptCondition 的 CondField／DataType／Operand／Necessary／InsertName 與 DataSource、ChartSetting。確認跨資料庫 ReportMode 與設定同步；RT707 訂閱表與排程獨立處理。
- [ ] 正式查詢只開登入者有權限的固定 ReportId／欄位／運算子 allowlist；Request 僅收型別化條件值，不收 ReportScript、DataSource SQL、FunctionName、InsertName、欄名、VisibleField、任意 SQL 或 AdditionalXml。DataSource lookup 以 ReportId＋ItemNo server allowlist 解析。使用固定 query/repository、參數化查詢、唯讀資料角色、row scope、日期跨度／timeout／最大列數限制，避免沿用舊 Core 字串拼 SQL。
- [ ] 查詢 audit log 使用獨立受控寫入路徑；需能記錄登入者、ReportId、查詢起訖、條件摘要、結果數及錯誤，不接受 client 提供 Creator／時間或任意 AdditionalXml。確認查詢主體與稽核寫入原子性／失敗回報；舊 `Query_Script` 主查詢可用 Report DB，但仍用一般 connection 對 `TBLRPTREPORTQUERYLOG` 寫入。
- [ ] 提供登入保護的報表 catalog／條件／query／chart API；動態結果欄以結構化 columns＋rows 回傳。RT706 公司端只提供合成 UI，不是正式報表名單或業務查詢契約；Excel `.xlsx` 與圖表匯出、RT707 訂閱均由正式端獨立實作。詳 [RT706 規格與交接](docs/modules/RPT/描述語言報表查詢_SCRIPT_REPORT_RT706.md)。

## HOME RT705 十大不良原因查詢（ONLINE REASON TOP TEN）唯讀 API／schema handoff（2026-12-02）

- [x] 完成 RT705 Top 9＋Others 獨立計算候選、10 項合成測試與靜態複審；尚未接資料庫或 API，來源 join／分類／NULL、權限、排序及除零語意仍須確認，詳 RT705 模組與 `tests/isolated/rt705-top-reasons/README.md`。

- [x] RT705 四張直接業務表在 YMES 均存在且 app 有 SELECT，Oracle／PG refs 已交；四張 RPT 設定表缺，沿 RT101／RT102 待辦，不重建直接表。未讀業務列或變更資料庫，索引與 nullable 詳 [RT705 模組](docs/modules/RPT/十大不良原因查詢_ONLINE_REASON_TOP_TEN_RT705.md)。
- [x] DEV 隔離 app-browser 驗 Scrap／Defect、四種圖形、查詢快照及 RO／Item、Product／Version 配對；修正舊結果日期／類別標示跟著新輸入改變及單邊條件被忽略。YMES DEV 的成對驗證與原 Form 不同，詳模組；單元件 vue-tsc 通過，未部署或驗正式 API。
- [ ] 核實 `ON_REASONTOPTEN` 的 Report Basis／Report Principle／TableCondition／VisibleField／Function ACL／ReportMode 與資料範圍；相關設定表 DDL／實際設定列尚無 repo evidence，沿 RT101／RT102 共用追蹤。不要讓請求任意指定 ReportId、FunctionName、欄名、SQL、XML、Condition 或 VisibleField。
- [ ] 實作登入保護、唯讀、參數化 `POST /api/reports/online-reason-top-ten/query`。固定 allowlist：`reasonType` 0／1、`dateField` start／end、From／To、RO＋Item、MO、Product＋Version、Customer、BaseLot、Lot、OP。分母依同條件加總 LotLog_Report.InputQty 並排除 LOTCREATE；錯誤分子以 LogGroupSerial 關聯 Cont_Error，依 ErrorNo＋ReasonType 加總，不自行加 Legacy 未有的 Status 限制。
- [ ] 每一類各自排序取前 9，尾項合併成可選 Others 第 10 列；回傳同一投入總數作每列分母、ReasonName 及比率。用 join 一次讀 ReasonName、穩定 tie-breaker、`CASE`／`NULLIF` 防除零；以匿名案例確認與 Legacy 除零／N+1／無 tie-breaker 的相容差異。公司端未連 PostgreSQL、未實作或驗收正式 API/schema。

## HOME RT704 產品作業站總批數查詢（ONLINE PRD OP LOT）唯讀 API／schema handoff（2026-12-02）

- [x] DEV 隔離 app-browser 驗必填、PS-SIC 23 筆／2 產品、OP110 批況及批歷程／員工事件；重現取消 PS 篩選會跨 PS 後，改為 PS 固定套用並複驗 OP 篩選及文字提示。此 YMES DEV 行為與原視窗可取消 PS 篩選不同；單元件 vue-tsc 通過，未部署或驗正式 API。

- [x] RT704 以 SSH 唯讀盤點八張直接表：七張存在，`TBLWIPCONT_LOTRECORD` 缺表且尚缺可信來源，沿 RT406 公司待辦；既有 `TBLWIPCONT_EMPLOYEE` 無 app SELECT，其餘六表有 SELECT。未讀業務資料或變更資料庫；索引與限制詳 [RT704 模組](docs/modules/RPT/產品作業站總批數查詢_RT704.md)。ReportMode 同步與 ACL 仍待核。
- [ ] 核實 `ONLINE PRD OP LOT` ReportType／ReportLevel／ReportDBType／FunctionName／ReportMode、Report Principle／資料 ACL、TableCondition 與 VisibleField／ShowOrder／OP allowlist。RPT 設定表 DDL／metadata 沿 RT101／RT102 共用待辦；公司端 repo 無 `ON_PRDOPLOT` 設定列。
- [ ] 實作登入保護、唯讀、參數化矩陣查詢 API；固定欄位條件 PS、OP、RO＋Item、MO、Product＋Version、Customer、BaseLot、Lot、WIPDate 起訖，核准 VisibleField 決定 OP columns。不要接受任意 ReportId／FunctionName／欄名／SQL／XML／Condition；PS server-side 必填並做資料範圍授權、日期跨度及總列數限制。
- [ ] 提供有界作業站批況與批歷程 endpoints：選 OP 加原條件回 LotState status 0／1／2／3／4／31／5（Legacy 不用選中的 ProductNo 限縮）；依有效 LotNo 讀 `TBLWIPLOTLOG.Status=1`，以 LotSerial 取 Employee 事件、LotSerial＋EventTime 取 LotRecord。批次等待時間查 `TBLWIPLOTLOG_REPORT`。保護每層的使用者／PS 範圍並參數化。
- [ ] 釐清 Core ProductNo-only 合併跨 ProductVersion 時同一 OP count 被覆寫的缺陷，決定正式版本維度／彙總策略；確認 status 31／5 顯示空白是否維持相容、Report VisibleField 缺省行為及查詢索引。以去識別合成案例驗 status、日期含界、RO／Item pair、lookup 範圍、OP 欄 ACL 與兩層 drilldown。公司端未連 PostgreSQL、未實作或驗收正式 API/schema。

## HOME RT703 產品良率查詢（ONLINE YIELD）唯讀 API handoff（2026-12-02）

- [x] RT703 純 decimal 公式候選及 15 項合成測試保存在 `tests/isolated/rt703-yield`；跨日先加總、零分母及模式行為詳模組文件，未連正式 API／DB。
- [ ] 核實 Legacy 未知模式與 nullable SUM／零分母呈現後，才決定是否將此隔離候選整合至正式查詢。

- [x] RT703 五張直接表均存在 YMES、owner postgres、app 有 SELECT，現有 DDL 已交；未讀業務列或設定值、未改正式庫，索引與 nullable 限制見 [RT703 模組](docs/modules/RPT/產品良率查詢_ONLINE_YIELD_RT703.md)。ReportMode 同步及 ACL 尚待核。
- [x] DEV 隔離 app-browser 驗必填 PS、兩種 YieldContainDefect 合成公式、每日明細、取消 PS 及 RO／Item 配對；單元件 vue-tsc 通過，正式 API 未完成。
- [ ] 核實 `ONLINE YIELD` Function ACL、ReportType／ReportLevel／ReportDBType／FunctionName、ReportMode、TableCondition、VisibleField／OP 欄與資料範圍；公司端沒有 `ON_YIELD` 設定列，RPT 設定表 DDL／metadata 沿 RT101／RT102 缺件追蹤。
- [ ] `YieldContainDefect` 由 server 端 trusted `TBLSYSPARAMETER` 設定讀取並記錄有效模式，request 不可覆寫。明確處理 source 的 `Status=1 AND GoodQty IS NOT NULL`、Good／Scrap／Defect 日與總量及 `(Good−Defect)/(Good+Scrap)`（mode 0）／`Good/(Good+Scrap)`（mode 1）。
- [ ] 實作登入保護、唯讀、參數化 `POST /api/reports/online-yield/query`，固定 PS 必填，其餘 OP、RO＋Item、MO、Product＋Version、Customer、BaseLot、Lot、StartTime／EndTime 與 From／To 條件。回傳授權 `operationColumns[]`、`rows[]` 及 `dailyDetails[]` 給選格後的趨勢圖；絕不接受任意 ReportId／FunctionName／VisibleField／SQL／XML／Condition。
- [ ] 設日期跨度、結果／日明細數與 timeout 上限。去識別合成資料驗 Good NULL／Status 排除、兩種參數、日期分組、跨日彙總、零分母、Defect 大於 Good、產品跨版本、OP 欄 ACL 與選取後趨勢。公司端未連 PostgreSQL、未實作或驗收正式 API。

## HOME RT702 產品生產週期查詢唯讀 API handoff（2026-12-02）

- [x] RT702 已在 `tests/isolated/rt702-cycle` 保存純累計候選，11 項合成測試與獨立靜態複審通過；未接 API／DB，時間精度與 NULL／分組／授權等限制見模組文件。

- [x] RT702 四張直接表均在 YMES、owner postgres 且 app 有 SELECT，Oracle source DDL 與 LotLog PG 參考均存在；索引及 nullable 限制詳 [RT702 模組](docs/modules/RPT/產品生產週期查詢_RT702.md)。RPT 四張設定表缺件沿 RT101／RT102 追蹤；未讀業務列或變更正式庫。
- [x] DEV 隔離 app-browser 驗 PS 必填及取消、PS-SIC＋OP110 篩選、RO／Item 配對、Start／End 切換；僅合成資料與單元件 vue-tsc，不代表正式 API 驗收。
- [ ] 核實 `ONLINE CYCLETIME` Function ACL、ReportType／ReportLevel／ReportDBType／FunctionName、ReportMode 實際來源、TableCondition 及可見 OP 欄位。公司端未取得 `ON_CYCLETIME` Report Basis／VisibleField 設定；RPT 設定表 DDL／metadata 沿 RT101／RT102 缺件追蹤，不猜權限或 OP allowlist。
- [ ] 實作登入保護、參數化唯讀 `POST /api/reports/online-cycle-time/query`。Request／Response 與 source parity 見 [RT702 規格](docs/modules/RPT/產品生產週期查詢_RT702.md)：必填 `psNo`，可選 OP、RO＋Item、MO、Product＋Version、Customer、BaseLot、Lot、StartTime／EndTime range；不接收泛用 ReportId／XML／ReportScript／SQL／任意欄名。
- [ ] 篩選 `Status=1`，按 ProductNo／ProductName／OPNo 累計 `EndTime - StartTime`；依實際資料庫日期型別換算小時，使用兩位小數顯示，明確採累計值而非平均。伺服器以授權 VisibleField 決定 OP columns；設定日期跨度、回傳列數及 timeout 上限。
- [ ] 用去識別合成案例涵蓋條件組合、RO／Item 數字檢核、Start／End 含界、Status 排除、同產品同 OP 多筆時間加總、小數位、空結果、ProductNo 跨版本合併與 VisibleField 權限。公司端未連 PostgreSQL、未實作或驗收正式 API。

## HOME RT701 產品產能查詢唯讀 API handoff（2026-12-02）

- [x] 已補獨立 RT701 彙總候選及 11 項合成測試，涵蓋數量與 NULL 邊界；未接 API 或資料庫，正式上游篩選、PS 欄位、ACL／ReportMode 與原生相容性仍待確認。詳 RT701 模組與 `tests/isolated/rt701-aggregation/README.md`。

- [x] 唯讀核對 RT701 四張直接表與 SysParameter 在 YMES 均存在且 app 可 SELECT，Oracle DDL 已有；RPT 四張設定表仍缺，沿 RT101／RT102 公司待辦追蹤。未讀業務列、未改正式庫，ReportMode 同步與 ACL 待核；詳 [RT701 模組](docs/modules/RPT/產品產能查詢_RT701.md)。
- [x] DEV 隔離 app-browser 重現並修正 PS 必填但可取消套用導致跨 PS 查詢；複驗 PS 空值、PS-SIC 與 OP110 篩選。單元件 vue-tsc 通過，僅假資料，尚未部署或驗正式 API。
- [ ] 核對 `ONLINE PRODUCTION` Function ACL、報表資料來源／ReportMode 與可見資料範圍。公司端查不到 repo 內的 `ON_PRODUCTION` ReportType／ReportLevel／ReportDBType／FunctionName／Report Principle／VisibleField 資料列；取得可信設定依據前，不猜 OP 欄位或報表權限。RPT 設定表 DDL／metadata 沿 RT101／RT102 缺件追蹤，不由通用 Query Engine 猜表。
- [ ] 實作登入保護、參數化唯讀 `POST /api/reports/online-production/query`。Request／Response、篩選欄位和 source parity 見 [RT701 規格](docs/modules/RPT/產品產能查詢_RT701.md)；`psNo` 必填、RO＋ItemNo 配對、MONo 前綴、Product＋Version、Customer、BaseLot、Lot、OP 及 StartTime／EndTime 含界範圍。API 固定 allowlist，不接收 ReportId／ReportScript／Condition SQL／VisibleField 任意值。
- [ ] 查詢 `Status=1`，以 `SUM(GoodQty+FailQty)` 依 ProductNo／ProductName／OPNo 彙總；Operation 欄位與排序只由伺服器授權設定決定。設定最大日期跨度、總筆數與 timeout，Response 使用 `operationColumns[]`＋`productionByOperation[]` 結構化陣列。
- [ ] 用去識別合成案例覆蓋必填 PS、RO／Item 檢核、MONo 前綴、ProductVersion、Start／End 日期模式、含界、Status 過濾、跨批／跨站加總與 VisibleField 權限。公司端未連 PostgreSQL、未實作或驗收正式 API。

## HOME RT409 品管產量週報查詢唯讀 API handoff（2026-12-02）

- [x] 唯讀盤點九張 RT409 來源表均存在 YMES、owner postgres；七張有 `ymes_app` SELECT，Employee／Attrib 無 SELECT，未讀業務列、未改正式庫。現有 Oracle source DDL 已齊，不重建；欄位／索引／ACL 詳 [RT409 模組](docs/modules/RPT/品管產量週報查詢_RT409.md)。ReportMode 同步與資料授權仍待核。
- [x] DEV 隔離 app-browser 驗跨月、三個月上限、QC100 單站單月及 Pareto；修正查詢失敗後匯出檔名錯用輸入月份，複驗檔名沿用上次成功條件並在新查詢後更新。僅假資料／攔截檔名，尚未部署或驗正式 API。
- [ ] 核實 `QC WEEKLY OUTPUT` Function ACL 與報表可讀資料範圍，實作登入保護、參數化唯讀 `POST /api/reports/qc-weekly-output/query`。驗證 `YYYY-MM`、起訖順序、最多三個連續月份；OPNo 必須存在於 OPClass=1，空陣列代表全部授權 IPQC OP；不接收 AdditionalXml／SQL 片段。
- [ ] 回傳穩定週陣列 `weeks[]`、六項 `weeklyMetrics[]`（Input Lot、Rej. Lot、LRR、Insp. Qty、Rej. Qty、PPM）、CustomerNo＋ProductType 的 `customerProductSummaries[]`、ErrorNo／ReasonName／ErrorQty／累積比例的 `errorPareto[]` 及實際 `queryRange`；不要產生動態週欄名 JSON。
- [ ] 以 distinct LogGroupSerial 定義 Input Lot；同一 LogGroupSerial 多個 Checkout Employee 的規則需固定且穩定排序；SampleQty 讀 Cont_Attrib，Rej. Lot 由 ERF，Rej. Qty 按 ErrorNo 彙總；Customer／ProductType／ReasonName 對照方式見 [RT409 規格](docs/modules/RPT/品管產量週報查詢_RT409.md)。用批次查詢避免 Core N+1。
- [ ] 以去識別合成案例核對跨月週四、月末未滿週、重複 Checkout、缺 SampleQty／ReasonName、ERF 一對多、彙總、零分母及空結果；設定月份／列數／timeout 上限。桌機無 Oracle profile，未 live 查 MESTEST；公司端不連 PostgreSQL、不做 API/schema。

## HOME 2026-12-02 RT407／WP112 與品質組別接續

- [x] QC406／QC407 Production UI 候選已實作狀態切換向 API 重查、過期回應排除、搜尋條件失效、寫入中互斥及寫入成功但重查失敗的明確處理。隔離 app-browser 驗兩頁快速切換、失敗清空、延遲 Apply 時欄位／picker／關窗／查詢均鎖定及完成後恢復；兩 Vue 單元件型別檢查及獨立複審通過。只屬本機候選，正式 UI／API 尚未部署，完整 API 與 ACL 仍依下方待辦。
- [x] WP103 DEV app-browser 驗 4 筆查詢、雙批預覽切換、流程範圍與 Include Log；原生 Print Style 0 僅作用列，模擬畫面已補明確提示並複驗。詳 [流程卡模組](docs/modules/WIP/列印流程卡.md)；未連正式資料、印表機或實體列印，尚未部署。

- [x] RT407 唯讀盤點正式 PostgreSQL catalog：五張來源表已存在、五張缺少，現有三張無 app SELECT；未讀業務資料或變更正式庫。隔離 app-browser 查工單／批號、Component／Bin、空條件與不存在；修復切換查詢模式時舊結果圖隨輸入模式錯誤變化，雙向切換已複驗，單元件型別檢查通過。詳 [RT407 模組](docs/modules/RPT/分併批歷程圖_RT407.md)。DEV 修復尚未部署；API／來源資料與 ACL 未完成。
- [ ] RT407 缺表及來源契約已集中列於公司端 RT407／WP208／RT417／WP916 待辦；取得可信 DDL 與權限契約後再建表與實作 API，不猜表。
- [x] WP112 DEV 確認操作的 Vue Proxy 快照失敗已修復；隔離 app-browser 驗兩筆撤派、單筆取消及 reload 後狀態，單元件 vue-tsc 通過。詳細範圍見 [WP112 模組](docs/modules/WIP/工單撤派工.md)；只使用本機假資料，未部署或完成正式 SAP／MES 交易。

## HOME RT408 品管產量日報查詢唯讀 API handoff（2026-12-02）

- [x] DEV 隔離 app-browser 驗全部批號、異常批、作業站篩選、明細、Pareto 與總計；修正預設起始時間秒數遺失並複驗 `00:00:01`，另驗恰等起訖排除、各放寬一秒納入及起訖相同拒查。合成資料測試，未部署或驗正式 API，詳 RT408 模組。
- [x] 唯讀盤點 RT408 七張表：六張存在，`TBLOPBUSINESSRULEBASIS` 缺表但已有 OP102 來源 DDL／CREATE-only；兩張存在表 `ymes_app` 無 SELECT。索引、欄位及限制詳 [RT408 模組](docs/modules/RPT/品管產量日報查詢_RT408.md)，ReportMode 同步與缺表 BYTE／CHAR、trigger metadata 待公司確認；沒有讀取業務列或變更正式庫。
- [ ] 核實 `QC DAILY OUTPUT` Function ACL 與 ReportMode 資料範圍；實作登入保護、參數化、有界唯讀查詢，ShowType 只允許 all／hold／total，必填 CheckOut 起訖且 `startAt < endAt`，沿用嚴格 `EndTime > startAt AND EndTime < endAt`。OP filter 僅接受有效 `OPClass=1` 清單。
- [ ] 回傳 per-OP 明細與 Total，保持 InputQty NULL 時用 GoodQty+FailQty、SampleQty、ERF 判定及 ErrorQty group；ErrorNo 使用結構化陣列，修正 Core 對同一 LogGroupSerial 多 ErrorNo 的字串轉 Decimal 疑點。ShowType hold 的 ERFSource=0 一對多須定義去重／ERF 數量語意；Total 的 Operator 與 ERF 數不是 distinct，裁定是否相容或改善。
- [ ] Pareto 以 OP／ErrorNo 彙總、ErrorQty 降冪及穩定 tie-break，保留舊 Chart 每站最多 16 項並明確回傳 truncation；對日期跨度、總列數、timeout 加上限，批次讀取 Employee／Attrib／ERF／Error，避免逐列 N+1 查詢。只讀，不新增寫入 endpoint。
- [ ] 家用端負責 YMES PostgreSQL、API／授權、整合驗收；公司端僅交付 DEV 與來源規格，未連 PostgreSQL。

## HOME RT407 分併批歷程圖唯讀 API／schema handoff（2026-12-02）

- [x] 唯讀盤點 RT407 十張直接表的 YMES catalog／owner／ACL 並核對現有來源及 migration；五張存在、五張缺少，詳 [RT407 模組](docs/modules/RPT/分併批歷程圖_RT407.md)。ReportMode／明細資料同步契約仍待確認；主表與 Component 子表不能從 Service SQL 推造。
- [ ] 核實 `SPLIT MERGE DRAW` Function ACL 與 ReportMode／一般明細連線可讀資料範圍。依規格實作登入保護、唯讀、參數化 `POST /api/reports/split-merge/query`，mode 只能是 MO 或 Lot 且 value 僅一個非空；MO 查根批並向下遞迴，Lot 回溯相關事件並展開後續歷程。禁止 AdditionalXml 或任意 SQL。
- [ ] 對遞迴深度、總列數、timeout、輸入 Lot／Serial 清單長度加上限；穩定排序並去重現況／歷程事件。明細 API 只接受 server-side event reference，回傳 Component From／To 或依 Bin metadata 動態組織的 Bin 欄；不信任 client 傳入 LotSerial／欄名。
- [ ] 逐表核對實際欄位、複合關聯 key、nullable／precision、current／log 同筆去重方式與來源索引；只對確認缺失且有可信 Oracle DDL 的表建立 migration。`TBLWIPSMSTATELOG` CREATE-only 先補源 DDL／defaults／trigger／完整鍵索引 metadata（文字欄 BYTE 已確認）；四張 split／merge 主表與 Component 表等公司端可取得可信 artifact 後再評估。
- [ ] Core 的 Lot 查詢 Merge 初始擴展有 SQL 組合被覆寫的疑點，需以去識別合成事件集合驗證 Legacy 預期；決定保留相容或修正，並驗證多根批、重複 current/log、同時間多子批／多來源、cycle／超限及沒有 Component 但有 Bin 明細。
- [ ] 家用端負責 YMES PostgreSQL、migration、正式唯讀 API、整合／驗收；公司端只交付 Vue DEV 與來源規格，不連 PostgreSQL。

## HOME 2026-12-02 主檔資料列複製修復 Web-only 發行

- [x] 12 個已隔離驗證的 Production 主檔元件已疊至 WP305 Web 基底並正式發行；整包假 API 的指定修改操作通過，正式 HTTPS 資產、現有 gateway 防護、主選單與 WP305 讀取防護已回歸。實際發行 image、rollback tag、來源限制與清理證據見 [部署設定](DEPLOYMENT_PROFILES.md)。本節更新各模組歷史記錄中的「Web 尚未部署」狀態，未宣稱正式資料操作已驗收。
- [ ] 正式 app-browser 確認 QC404／QC406／QC407 可開頁但 API 尚未建立；QC106 品質原因查詢回 404。繼續核對已發布 API 版本／schema 與缺少的 endpoint，完成各模組的授權、API 與正式正向驗收；不能把 Web-only 發行當作 API 已完成。未對正式資料執行寫入。

## HOME RT406 生產批跨廠區歷程明細查詢唯讀 API／schema handoff（2026-12-02）

- [x] 正式 PG14 全 schema 只讀 catalog 已核：11 張已識別主查詢／明細來源存在；Attrib、ComponentAttrib、CarrierDetailLog 沒有 app 表級或任一欄 SELECT，其他八表有表級 SELECT。Accessory／LotRecord 全 schema 無主要 relation；名稱含 packinglist 的主要 relation 未找到，尚不能推定三個 loader 的實際來源。ComponentNo／LotNo／StartTime 查詢未見對應前導索引。未讀業務列或改 ACL，詳 [RT406 模組](docs/modules/RPT/生產批跨廠區歷程明細查詢_RT406.md)。
- [ ] 同源 ReportMode／跨廠同步與廠區 ACL、LOTCREATE 精確判定、LotRecord／PackList loader 物件、join 和 NULL／重複／穩定排序等補件列公司 RT406；Accessory 來源沿 ES104 共用待辦，不重索。等來源明確再考慮 migration、權限或 API；目前不猜表。
- [ ] 待公司確認 LotRecord 和三種 Packing List loader 的實際來源後，再核對其 relation、欄位、索引、同步狀態與 app SELECT ACL；已識別表的 catalog 結果見上，不可猜 schema。
- [ ] 核 FunctionKey `LOT HISTORY_FACTORY` 登入權限、使用者可讀 FactoryNo 與 ReportMode 資料範圍。跨廠區只可回傳登入身分有權看到的資料；不可讓 caller 自行指定 FactoryNo 取代伺服器 ACL。確認 component expansion 與共用報表資料來源可用性。
- [ ] 若 catalog／同步資料支持，實作登入保護、有界 `POST /api/reports/lot-history-factory/query`：LotNo／ComponentNo 必須恰好一個非空、參數化精確比對、限制 Component 展開 Lot 數／結果列數、timeout；Component 無命中回空集合，不重現舊 Core 對空條件／無命中的 `LogGroupSerial IS NULL AND Status=1` 無界 fallback。
- [ ] 保留 Status=1、以 Component State 展開 Lot、只對目標批 `LOTCREATE` LogGroupSerial 查 MaterialLot，MaterialLotNo 僅作一層上游 Lot 查詢、主／上游歷程 `UNION` distinct 及 StartTime 排序。主表回傳 FactoryNo、LotNo、OPNo、PSNo、數量、StartTime／EndTime、BaseLotNo 與內部 LogGroupSerial；跨廠結果須符合既定資料範圍 ACL。
- [ ] Detail API 僅允許非空且已授權的 LogGroupSerial，回傳 Attrib、Equipment、Accessory、Material、Error、ComponentAttrib、LotRecord、CarrierLog 八集合；Split／Merge loader 在舊 Form active Detail 流程未呼叫，不要誤以為 RT406 已有拆併明細。PackList 依 General→Component→Bin 使用既有唯讀查詢來源，回第一個命中或空結果；確認各來源權限與 FactoryNo 範圍。
- [ ] RT406 無新增寫入需求；先盤點並沿用正式共用表，不要重複建 migration／CREATE-only。家用端負責 YMES PostgreSQL catalog、正式 API／schema 與驗收；公司端只交 DEV／來源規格，沒有連 PostgreSQL。

## HOME RT405 生產批歷程及現況查詢唯讀 API／schema handoff（2026-12-02）

- [x] 正式 PG14 全 schema 只讀 catalog：七張共用表均在 YMES、owner postgres；除 `tblwipcont_employee` 無 app 表級或任何欄位 SELECT 外其餘六表可 SELECT。Log Report、Equipment、Employee 無 PK；Log Report 未見 LotNo／StartTime 前導索引。未讀業務列或修改權限，詳 [RT405 模組](docs/modules/RPT/生產批歷程及現況查詢_RT405.md)。
- [ ] ReportMode 來源／刷新、Function／資料 ACL、Oracle Product 外連差異、設備排序與員工同 EventTime tie-break 的來源證據及合成例列公司 RT405；本機存在 lookup 路由不等同正式 API／授權可用。現況不套日期，須評估查詢成本與明確上限。
- [ ] 七張共用表的 catalog／app SELECT 結果見上；仍需核實 ReportMode 資料同步狀態及授權，不能僅依表存在推定報表可直接使用。
- [ ] 核對 FunctionKey `LOT HISTORY` 權限及 ReportMode 資料來源；對照 Oracle／非 Oracle 歷程 Product join 差異與現況狀態來源。確認 Lookup Service 的 Customer、Product／Version、PS、OP API 可用性與授權。
- [ ] 若正式 schema／同步資料可支持，實作登入保護、有界 `POST /api/reports/lot-history/query`，固定欄位 allowlist／參數化 LIKE；RO／MO／Org Lot／Lot 任一非空或完整日期起迄才可查。日期只套 `TBLWIPLOTLOG_REPORT.StartTime`；現況固定 `OPStatus=0 AND Status NOT IN (11,12,99)` 且不套日期，需設定 timeout、最大範圍、列數上限與超限回應。
- [ ] 回傳歷程／現況合併資料，保留 `UNION` 去重、Customer／Version／OP／PS 等值條件、RO／MO／Product／OrgLot／Lot LIKE pattern、日期端點包含、LotNo／StartTime 穩定順序；逐列補 Equipment／Employee 可改成批次查，但 Check In 取最早 EventTime、EndTime 非空時 Check Out 取最後 EventTime。
- [ ] 本頁無明細 API、不新增 CREATE／migration。家用端負責 YMES PostgreSQL catalog、正式 API／schema 與驗收；公司端只交 DEV／來源規格。

## HOME RT404 生產批歷程明細查詢唯讀 API／schema handoff（2026-12-02）

- [x] 正式 PostgreSQL 全 schema 唯讀核對：`RPT_LotHistory`、`TBLWIPCONT_ACCESSORY`、`TBLWIPSPLITCONTENT`、`TBLWIPMERGECONTENT` 均無同名 relation；九張已識別常用明細表存在、owner postgres，其中 Attrib／Component／ComponentAttrib／Employee 的 `ymes_app` 無表級或欄位 SELECT，其餘五表有表級 SELECT。九表均無 PK constraint；未讀業務列或更動正式庫。詳 [RT404 規格](docs/modules/RPT/生產批歷程明細查詢_RT404.md)。
- [ ] 待公司補 View 定義／欄位／依賴與明細來源、join、ACL、唯一排序及合成案例；Accessory、Split、Merge DDL 分別沿 ES104、WP208、RT417 共用待辦，不重複索取。WP209／WP213 refs 僅是 `_BIN` 子表，不可替代拆併主表；不得由 `A.*` 推測欄位或建立 View／table。
- [ ] 核對 RT404 FunctionNo `LOT HISTORY DETAIL` 的登入／功能授權與使用者資料範圍，釐清 LotRecord、CarrierLog、Chamber、MultiUser、SWRReadLog／SWR join 實際來源及 ACL；現有名稱相似表不等於已確認的來源。
- [ ] 在欄位 allowlist 與來源確認後建登入保護、有界 `POST /api/reports/lot-history-detail/query`；至少要求一組 StartTime／EndTime 閉區間或非空 LotNo／MONo，設定最大時間窗、timeout、列數上限及穩定排序。支援 ShowType、核實的精確／多值／前綴條件；Equipment／Accessory 限 DType=9，絕不接受 SQL／AdditionalXml。
- [ ] OP 明細以被授權 query 結果中的 LogGroupSerial 為鍵，伺服器端重驗資料範圍後回傳固定分類；Split 固定 FromLotSerial、Merge 固定 ToLotSerial。未確認來源表與 ACL 前不啟用 detail API，不接受任意 key／欄名／relation。
- [ ] ERF／Wait 既有 object contract 與 SWRReadLog／Status=2 SWR join contract 另行確認；保留 `ChamberManage`／`EnableSWR_CICO` 開關語意。公司端已完成 DEV／WinForms handoff；公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## HOME RT403 產品入庫月報明細查詢唯讀 API／schema handoff（2026-12-02）

- [x] 依 [RT403 規格](docs/modules/RPT/產品入庫月報明細查詢_RT403.md)唯讀核正式 PostgreSQL 全 schema：`TBLINVWIPINVENTORY_SEMILog` 無同名 relation，無法核欄位／鍵／索引／owner／ACL；OP、Lot Basis、Product 三張共用表存在且 app 有 SELECT。未讀業務列或更動正式庫。
- [ ] SEMILog 的 Oracle DDL／metadata 集中於公司端 RT402 待辦；未取得前不猜建表／migration。RT403 來源聚合／NULL／多版本、明細合成案例與 ACL 已列公司 RT403 補件；Product PK 不保證單一 CurVersion，須先核查實際口徑。
- [ ] 建登入保護、參數化、有界 `POST /api/reports/product-output-month/query`，收 year／month，限制 month 1–12；依 InputDate 月份、PSNo／CustomerNo／ProductNo／ProductName 分組逐日回傳淨 Qty 與 Total。套用 `CurVersion=1`；StockInStatus=1 時 Qty 為負數，其它狀態為正數。
- [ ] 建 `POST /api/reports/product-output-month/detail`，收 YearMonthDay、ProductNo、PSNo 與明確 CustomerNo 篩選旗標／nullable value；回傳 OrgLotNo、LotNo、InputQty、淨 Qty、WIPDate、InputDate、CycleTimeHours、Priority、MONo，依 OrgLotNo／LotNo 穩定排序。PSNo 空值語意為 IS NULL；CustomerNo 要區分「不篩選」與「只查 NULL」，不複製舊 Form 空客戶漏傳。
- [ ] 明確決策 Oracle branch 不篩 `InventoryNo IS NOT NULL`、MSSQL branch 會篩的相容口徑；舊 Core 以字串拼接條件，正式 API 使用固定參數查詢／Decimal，設定 timeout、最大列數及明確日期條件，不接受 AdditionalXml／動態 SQL。
- [ ] 公司端已完成 DEV／WinForms／Service／Core handoff；公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## HOME RT402 產品良率查詢唯讀 API／schema handoff（2026-12-02）

- [x] 依 [RT402 規格](docs/modules/RPT/產品良率查詢_RT402.md)唯讀核正式 catalog：`TBLINVWIPINVENTORY_SEMILog` 在全 schema 的主要 relation 類型中不存在；其餘五張共用表存在且 app 有 SELECT。未讀業務列、正式參數值或修改資料庫，不重建共用表。
- [ ] 公司端待補 `TBLINVWIPINVENTORY_SEMILog` 同版 Oracle 原生 DDL、逐欄／鍵／索引／trigger 與 BYTE/CHAR metadata，及主／明細 join、重複、同時間並列和 Top 5 精確邊界合成案例；未取得可信來源前不猜表或建 migration。細節見 [公司端 RT402 待辦](todolist_officepc.md)。
- [ ] 建登入保護、參數化、有界 `POST /api/reports/product-yield/query`，`from`／`to` 必填且嚴格 from < to，`productNos[]` 可選；保留主表每 Lot 僅取區間內最大 InputDate，之後套 `StockInStatus <> 1`。回傳 Total 與各產品的 Output、Input、Yield、Top 5 ErrorNo／名稱及數量／損失百分比。
- [ ] 建 `POST /api/reports/product-yield/detail`；同日期界線，支援單一 ProductNo 或 Total／可選產品清單。明細必須依來源取區間內全部半成品庫存日誌，不使用主查詢 latest-per-lot 過濾；每日回傳 Output、Input、Yield 與 Top 5 reason Qty。
- [ ] 伺服器端核取 `YieldContainDefect`：0 時投入量加 FailQty + DefectQty，1 時加 FailQty；定義缺值／非法值及零分母，使用 Decimal。前五大排名依區間內候選 semilog lots、FailQty > 0 的 `LogGroupSerial` 關聯 ErrorQty 遞減取五；留意 top-five ranking 與主表 latest-row totals 的資料集合差異。設定最大日期窗、timeout、穩定排序及列數上限，不接收 client SQL／欄名／AdditionalXml。
- [ ] 確認舊 Form 把 `SerialNo <> 100 Or SerialNo <> 0` 用於 Error 清單，條件恆真；新 API 僅接受實際前五原因，避免複製此 defect。公司端已完成 DEV／WinForms handoff；公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## HOME RT401 產品作業站良率查詢唯讀 API handoff（2026-12-02）

- [x] 依 [RT401 規格](docs/modules/RPT/產品作業站良率查詢_RT401.md)唯讀核對正式 PostgreSQL 全 schema／既有 migration／owner／app SELECT ACL：九張相關表均存在、owner postgres、app 有 SELECT；`i_failbinqty numeric(12,4)` 與 SystemParameter key/value 均存在。未讀業務資料或正式設定值，未更動正式庫或重建共用表。
- [ ] Log Report／Cont Error 無 PK，明細唯一排序及時間條件效能待確認；原生聚合、join、設定缺值與權限契約已列公司補件，尚未註冊 API 或部署。
- [ ] 建登入保護的 POST /api/reports/product-operation-yield/query，要求 PSNo 與起訖時間，驗證順序及最大跨度；CustomerNo／ProductNo 用陣列，工單／批號採明確字面 pattern 契約。參數化查詢、穩定排序、timeout 及列數上限。
- [ ] 依 OPBasis PSNo／IssueState=2 與 LotLog_Report Status=1 重建 Move／Fail／Defect、Yield／CUMYield 動態矩陣；伺服器端取得 YieldContainDefect 與 fail-bin 欄位能力，回傳正規化 DTO，不接受 client 傳 SQL／AdditionalXml。
- [ ] 建登入保護的 POST /api/reports/product-operation-yield/detail，以 OPOrder／OPNo 為必要條件，提供產品／客戶／工單／Lot／時間篩選、ErrorNo／ReasonName 及有界分頁；修正舊 Form 將 LotNo 寫入 status tag 的契約錯誤，明確決定主查詢與 detail 日期端點、零分母與 fail-bin 口徑。
- [ ] 公司端已完成 DEV／WinForms／Service／Core 規格 handoff；家用端負責 live PostgreSQL schema、正式 API／migration／整合／驗收。公司端未連 PostgreSQL 或實作正式 API/schema。

## HOME RT309 包裝歷程查詢唯讀 API handoff（2026-12-02）

- [x] 依 [RT309 規格](docs/modules/RPT/包裝歷程查詢_RT309.md)唯讀核對 YMES 正式 schema／migration／owner／app SELECT ACL 與 `TBLINVPACKLOG` 欄位：37 欄與 0129 對應、PK serialno、owner postgres；app 無表或欄位 SELECT，尚未授權。未讀業務列或變更正式庫，不重建共用表。
- [ ] 現有索引僅 serialno PK，MO／時間查詢成本及 RPT／資料範圍授權待釐清；樹合併、PackPosition、重複 lot／包裝與跨父節點語意已列公司端補件，正式 API 尚未啟用。
- [ ] 實作登入保護、參數化且有界的 `POST /api/reports/mo-packing-log/query`。要求非空 MONo；支援 `mode=lot|packing`、LotNo literal prefix，或 `packingLevel=1..6` 加 PackingNo literal prefix。
- [ ] 日期必須成對提供、驗證起訖順序與合理最大跨度；兩種模式都按 Pack Log `CreateDate` 含端點篩選。PackingLevel 必須映射到固定欄位 allowlist，不可拼接任意欄名／動態 SQL。
- [ ] 依舊 Core 語意重建事件樹；按 PackingNo／EventAction／Creator／CreateDate 合併事件節點，計算 distinct 直接子包裝／Lot 數及 `PkgQty` 合計。提供穩定排序、timeout、來源列數與輸出列數上限；對超限明確回應。
- [ ] API 回傳 PackingNo、MONo、PackingLevel／Name、Cur_PackQty、Cur_PackLotQty、PackType、PackPosition、EventAction、Executor、ProcessDate 與 parent／children。公司端已交 DEV／WinForms handoff，不連 PostgreSQL、不實作或驗收正式 API/schema。

## HOME RT308 包裝現況查詢唯讀 API handoff（2026-12-02）

- [x] 依 [RT308 規格](docs/modules/RPT/包裝現況查詢_RT308.md)唯讀核對正式 PostgreSQL schema／migration／owner／app ACL：Pack State、OE MO、Packing Rule Map／Basis 與 Lot State 均存在且 owner postgres；app 對 Pack State 無 SELECT，其他四表有 SELECT。未讀業務列或變更正式庫，不重建共用表。
- [ ] Pack State 僅 LotNo PK、無 MO 前導索引；必須補授權策略與來源樹合成案例，並驗代表資料效能後再開正式查詢。
- [ ] 實作登入保護、參數化、有界 `POST /api/reports/mo-packing-state/query`；支援必填 MO、`mode=lot|packing`、LotNo 或 PackingNo prefix、可選日期。批號 mode 篩 CreateDate；包裝 mode 篩 ReviseDate，均包含端點；PackingLevel 需在 1–6 且不得超過已核准 MO 規則 LevelMax。
- [ ] 伺服器依 MO ProductNo／ProductVersion 與已核准包裝規則組固定樹 DTO，計算唯一直接子包裝數與 PkgQty 合計；設定最大日期跨度、穩定排序、最大列數、timeout。不可接受任意動態 SQL／AdditionalXml。
- [ ] 正式 Packing Rule Map 9 欄與 0134／dictionary 重建 ref 一致、PK 為 (ProductNo, ProductVersion)；MESTEST GET_DDL 曾 ORA-03135，不可視為取得完整原生 DDL。MO ProductVersion NULL、指定版本狀態及 wildcard 分支的處理仍待核；RT308 無新業務表／CREATE-only SQL 或寫入 endpoint 需求。
- [ ] 公司端已交付 WinForms／Service／Core 核對、DEV 假資料及 handoff；公司端不連 PostgreSQL、不實作／驗收正式 API/schema、不部署。

## HOME RT306 產品作業站現況＆良率報表唯讀 API handoff（2026-12-02）

- [x] 依 [RT306 規格](docs/modules/RPT/產品作業站現況良率報表_RT306.md)唯讀核對正式 PostgreSQL 全 schema／migration／owner／app ACL：十張共同表均存在且 app 有 SELECT，Log Report 含 `i_failbinqty numeric(12,4)`、系統參數表含 key/value；未讀業務列或更動正式庫，不重建共用表。
- [ ] Log Report／Cont Error 無主鍵，來源明細唯一排序與查詢效能仍待核；正式系統參數值未讀，來源算法／NULL、join 與 ACL 細節已列公司端補件。
- [ ] 實作登入保護、參數化、有界 `/api/reports/product-operation-yield-state/query` 與 `/details`；查詢需 PS、from/to，支援 Customer 多值、Product、MO pattern、OP 多值；明細支援 OP、Lot、日期、客戶／產品／工單及分頁。日期最大跨度、穩定排序、timeout 與最大頁數由家用端設定。
- [ ] 已核正式 `I_FAILBINQTY` 欄位存在，RT206 已交 `wsSYS.LoadParameter(ParameterNo=YieldContainDefect)` key；尚待核正式值、缺值／非法值與 Status=31 語意。API 需明確回傳良率分子口徑與 fail-bin 是否納入，不接受 AdditionalXml／SQL 欄名。
- [ ] 決定是否修正 Legacy 全產品站別 InputQty 重複加總、OP filter 只作用於 WIP、Form 明細 LotNo 傳成 Status tag 等問題，記錄相容策略；本項無新業務表／CREATE-only SQL 需求。
- [ ] 公司端已交付 Form／Service／Core 核對、DEV 假資料與 handoff；公司端不連 PostgreSQL、不實作／驗收正式 API/schema、不部署。

## HOME RT305 客戶產品作業站現況查詢唯讀 API handoff（2026-12-02）

- [x] 依 [RT305 規格](docs/modules/RPT/客戶產品作業站現況查詢_RT305.md)唯讀核對正式 PostgreSQL 全 schema、owner／ACL 與既有 refs：七張核心／查找表存在且 app 有 SELECT；當時 `TBLOEROBASIS` 無同名 relation，後來已由 SS303 的 0149 建立。當次未讀業務資料或更動正式庫。
- [ ] RO 主檔已有 Oracle source DDL／PG CREATE-only，且 0149 已正式建表、當時 app 無 SELECT；不得重建。仍需補逐欄 BYTE/CHAR、字元集及完整 trigger／constraint／index 字典並核對正式查詢權限；勿以 `BKTBLOEROBASIS` 代推或重索已有 DDL。
- [ ] 實作登入保護、參數化、有界 `POST /api/reports/wip-stage-daily/query`；支援必填 PS、Customer 多選、Product 單選、RO 多選、BaseLot／MO LIKE、Status 0–4 與可選 HotLot。客戶或產品至少一個；Status 至少一項。回傳已核准 OP metadata、WIP／Hold、客戶小計及總計；不新增寫入 endpoint。
- [ ] Product join 舊 Core 僅以 ProductNo 關聯、沒有 ProductVersion 條件；產品彙總／版本相容策略與已核准 PS/OP 的實際套用口徑尚待核實，不可假定無倍增。若保留 `EnterpriseNo=UNIDISPLAY`，沿 WP208 已有 `TBLSYSPARAMETER` 參考核正式設定與 LotState=1 限制；不可接受任意 AdditionalXml／SQL。
- [ ] RT305 沒有新業務表／schema DDL 需求；公司端已交付 DEV／來源核對，正式 PostgreSQL schema、API、整合／部署／驗收由家用端負責。

## HOME RT304 產品作業站現況查詢唯讀 API handoff（2026-12-02）

- [x] 依 [RT304 規格](docs/modules/RPT/產品作業站現況查詢_RT304.md)唯讀核對正式 PostgreSQL 全 schema／欄位／鍵／索引／ACL 與 migration；相關九表均已存在且 app 有 SELECT，未讀業務資料或更動正式庫。
- [ ] 實作登入保護、參數化、有界的 `/api/reports/wip-state/query`、`/details`、`/moves`；分開處理即時 WIP 與有界日期窗 Move，支援 Customer／Product／RO／BaseLot LIKE／MO／PS、Status、HotLot。OP／Product 動態欄使用 allowlist 與正規化 response，不接受任意欄名／SQL。
- [ ] `TBLWIPCONT_EQUIPMENT` 正式表已存在，WP305 已有 Oracle DDL／metadata／索引及 PG CREATE-only，不需重索或建表；Move 與 Equipment 的實際 join／多列語意待核。`TBLSYSPARAMETER` 已存在，EnterpriseNo=UNIDISPLAY 規則與正式配置來源仍須確認。
- [ ] 決策是否相容 Core CUMWIP Integer 轉型、總計列 CUMWIP=0、SEMI Inventory Qty 與 Status=11／12 明細不回列行為；限制日期窗、分頁／最大列數、timeout。RT304 沒有寫入或新業務表需求；公司端已交付 DEV／來源 handoff，正式 API／schema／migration／部署／驗收由家用端負責。

## HOME RT303 作業站生產現況查詢唯讀 API handoff（2026-12-02）

- [x] DEV 隔離 app-browser 重現取消 PS 後跨製程段；修正 PS 固定套用、RO／Item 雙向配對、舊結果提示與產品版本殘留後，複驗預設、另一 PS、單填／成對查詢、清除及產品 lookup。僅合成資料、未部署或驗正式 API；與原生差異見 RT303 模組，RO 精確／前綴語意列公司待辦。

- [x] 已依 [RT303 規格](docs/modules/RPT/作業站生產現況查詢_RT303.md)唯讀核對正式 PostgreSQL 全 schema、欄位、PK、索引及 ACL：四張核心表均存在且 app 有 SELECT；四張報表設定表缺失，不重建共用表，未讀業務資料或改正式庫。
- [x] 固定最小欄位的未註冊 RT303 repository 最終 SHA `37345c723483d07673d8ce49e9dbf7524ccf38398c2f2ca70696eeb8018bdaec` 已在本機隔離 Windows PG14.25／ICU 大小寫碰撞合成資料通過 36／36，包含 join、字面前綴／`_`、日期、分頁、狀態、注入及完整 Lot State 鍵；另完成獨立靜態複審，QA 已清理，不能視為正式 API 已啟用。
- [ ] 待核報表設定／FunctionKey 與資料範圍 ACL、來源 LIKE wildcard 與單日 To 端點語意；單邊日期可能無界，尚須驗代表性資料效能、Linux 時區／locale 與跨頁一致性。
- [ ] 實作登入保護、參數化、有界的 `POST /api/reports/op-lot-quantities/query`；支援 PS、OP、RO+Item、MO、Product+Version、Customer、BaseLot、Lot、可選 WIP Date From／To。使用 Report Basis／VisibleField 授權工序欄，不接受 client 自訂欄名／SQL Condition；考量寬條件、最大筆數、timeout、穩定排序及分頁。
- [ ] Core 的 `TBLRPTREPORTBASIS`、`TBLRPTVISIBLEFIELD`、`TBLRPTTABLECONDITION`（可能含 `TBLRPTREPORTPRINCIPLE`）Oracle 同版 DDL／metadata 尚缺，已在 RT101–RT103 公司待辦集中追蹤；不可依畫面或 SQL 猜建。若 API 省略 Legacy 無用的 `TBLSYSPARAMETER` EnterpriseNo 查詢，無需將它作為新 API 依賴。
- [ ] 沿用 Core Status 0／1／2／3／4／31／5 與 CurQty 小數；回傳逐 Lot／OP 狀態資料並依授權可見 OP 欄呈現。RT303 無新增業務表或寫入需求；公司端已交付 DEV／來源核對，正式 API/schema／migration／部署／驗收由家用端負責。

## HOME RT302 生產現況查詢唯讀 API handoff（2026-12-02）

- [x] 已依 [RT302 規格](docs/modules/RPT/生產現況查詢_RT302.md)唯讀核對正式 PostgreSQL 全 schema、來源、相關欄位／主鍵／索引與 ACL：六張核心表均存在、`ymes_app` 具 SELECT；四張報表設定表無同名 relation，未讀業務資料或更動正式庫。
- [ ] RT302 所需四張報表設定表 live 缺少、可信同版 Oracle DDL／metadata 尚缺；公司端已有 RT101–RT103 共用待補項，待來源交付，不以 RT302 畫面或 SQL 欄名猜建。條件同名欄位優先序、RO 單／多值比較與報表原則權限契約另列公司 RT302 待辦。
- [ ] 實作登入保護、有界、參數化的唯讀查詢；支援 RO 多值與 MO／ProductNo+ProductVersion／Customer／OP／CustomerLot／ModuleStage／PS、兩組可選日期 From／To。對無條件查詢設結果限制／範圍與 query timeout；穩定排序 MONo／BaseLotNo／LotNo。
- [ ] 回傳 parent Lot 與按 LotNo 一次批次載入的 Component；保留 Core 狀態集合 0／1／2／3／4／31／5，回傳狀態代碼、數量／單位與站點欄位。依登入者伺服器端計算可見 ReportGroup／VisibleField，不接受 client 的 FunctionName、欄位名稱、任意 TableCondition SQL 或裸 ReportId。
- [ ] LotNo 歷程 `ON_LOTLOG` 及 `RT_Property` 詳情沿既有受控查詢／物件授權；不得把公司端 DEV 的合成事件／Property 摘要當正式資料契約。RT302 無新增或修改 API，不新增專用資料表。
- [ ] 公司端已交付 WinForms／Service／Core 行為、DEV 假資料與 handoff；公司端不連 YMES PostgreSQL、不實作或驗收正式 API/schema、不部署。家用端自行完成 live schema、API／權限、部署與驗收。

## HOME RT301 工單現況資訊查詢唯讀 API handoff（2026-12-02）

- [x] RT301 五張來源表已唯讀盤點正式 PostgreSQL 的 schema／必要欄位／PK／owner／ACL 與既有 migration；均已存在且 `ymes_app` 有 SELECT，未讀業務列或修改正式庫。詳 [RT301 規格](docs/modules/RPT/工單現況資訊查詢_RT301.md)。
- [x] RT301 未註冊唯讀 repository 候選已編譯、獨立靜態複審，本機隔離 Windows PostgreSQL 14.25 合成資料實測 22／22（含注入、日期、分頁、狀態、零分母與摘要／明細可見範圍）；未接正式資料或部署。先前自動審查拒絕遠端 bundle 上傳的歷史保留於 [RT301 模組](docs/modules/RPT/工單現況資訊查詢_RT301.md)，本次以經驗證的本機 PG 完成不同測試，沒有重試傳送。
- [ ] RT301 正式來源為 Linux PG14.24，與 Windows QA 的平台、locale、時區、索引和資料量可能不同；FunctionKey／資料 ACL、查詢效能／資源界線、時間口徑及跨頁快照一致性仍待確認，候選未註冊、尚不能宣稱正式功能啟用。
- [ ] 實作登入保護的有界唯讀工單摘要及批次明細查詢；參數化日期、RO／MO／ProductNo／CustomerNo 篩選與 OP lookup join，回傳完工數／率、queue minutes、狀態代碼；Master 可能含結案 MO，Detail 排除 Lot Status 11／99 及 MOState 99。避免照搬舊 SQL 字串串接，處理 MOQTY=0、日期範圍、穩定排序與筆數上限。
- [ ] 產品版次需明確決策：WinForms 選產品時顯示版次，但兩個查詢呼叫均未傳 `ProductVersion`；如要修正需與 UI/API 契約一致。RT301 不新增專用資料表，不做寫入 API。
- [ ] 公司端已完成 DEV 假資料、來源核對與 handoff；家用端自行處理 PostgreSQL／API／migration／部署／整合驗收。依本檔既有規則，不要求公司端連家用資料庫。

## HOME reactive Proxy 複製檢查（2026-12-02）
- [x] QC111 修正子類別／原因明細 reactive Proxy 複製及儲存後重查失敗、寫入結果未確認時直接重送問題；隔離 app-browser 在 DEV 驗子類別複製及連續套用、明細修改／複製，在記憶體假 API 驗子類別與明細 PUT、POST 成功後 GET 失敗、已提交後斷線、409 衝突與重查。單元件 vue-tsc 和獨立複審通過。此為 UI 防護，正式 API 的冪等性及資料庫驗收仍待處理，詳 QC111 模組。

- [x] QC205（計量品管項目）Parameter／Factor／OP／SamplePlanChange DEV 保存的 Proxy 複製錯誤，以及 SamplePlanChange 多列輸入失焦已修；隔離 app-browser 驗資料保存與多列選刪。Production 分流三條 PUT 曾錯組 `[object Object]`，現改用實際模式名稱，四條路徑已以假 API 實測通過；正式 API／資料庫尚未驗收。

- [x] QC216 DEV Op 保存已在 app-browser 重現並修復 reactive Proxy 複製失敗與成功後舊錯誤殘留；隔離 localStorage 複驗既有設定、離線／線上新增、檢驗時機驗證及重開／重整保存。單元件 vue-tsc 與獨立複審通過，詳 QC216 模組；正式 API 尚未驗收。

- [x] DEV IV103 `InvStockerBasisDevPreview.vue` 已重現並修復 reactive 儲位複製錯誤；隔離 app-browser 已驗 EDIT 12／12、修改保存、複製及刪除。Copy 更改 StockerNo 後會重建預設 LocatorNo，原成功提示與實際行為不符，已修正提示；詳 [IV103 模組文件](docs/modules/INV/在製貨架基本資料.md)。此為假資料驗證，非正式資料庫／API 驗收。
- [x] SD103 `LocatorBasisMaster.vue` 已在隔離 app-browser／本機記憶體假 API 的 Production 分流重現修改表單 `DataCloneError`，修復開表單與保存後的 reactive baseline。已驗修改、Apply、髒資料關閉警告取消、Confirm 保存及新增；尚未部署正式網站，詳 [SD103 模組](docs/modules/SMD/儲位基本資料.md)。
- [x] SD107 `ProductionLineBasisMaster.vue` 已在隔離 app-browser／本機記憶體假 API 的 Production 分流重現修改表單 `DataCloneError`，修復開啟與 Apply 後的 reactive baseline。已驗修改、Apply、未儲存關閉警告取消、Confirm 保存及新增；尚未部署正式網站，詳 [SD107 模組](docs/modules/SMD/生產線別基本資料.md)。
- [x] QC403 `QcHoldItemBasisMaster.vue` 已在隔離 app-browser／本機記憶體假 API 的 Production 分流重現修改表單 `DataCloneError`，修復修改／複製開窗及修改 Apply 後的 reactive row 快照；已驗修改、Apply 後再修改／Confirm、複製及主／次分類 lookup 新增。尚未部署正式網站，詳 [QC403 模組](docs/modules/QC/異常原因基本資料.md)。
- [x] `EquipmentAutoLoaderSetupMaster.vue` 已在隔離 app-browser／本機記憶體假 API 的 Production 分流重現修改表單 `DataCloneError`，修復主列、picker 與巢狀 scalar 子列快照；已驗修改、巢狀配方保存／重開、新增選設備、複製與預設套用，單元件 vue-tsc 通過。未部署正式網站；詳 [設備 AutoLoader 模組](docs/modules/EQP/設備AutoLoader格式檔設定.md)。
- [x] DEV SD104 `AreaBasisMaster.vue` 在隔離 app-browser 重現保存配置時 reactive `layoutNodes` 複製失敗；已改逐筆拷貝，驗證加入節點、保存／關閉／重開，單元件 vue-tsc 通過。Production 分支未變，尚未部署；詳 [SD104 模組](docs/modules/SMD/區域基本資料.md)。
- [x] DEV SD108 `AreaShowMaster.vue` 在隔離 app-browser 重現班別人員保存的 reactive `operatorRows` 複製失敗；已修保存及複製班別無 source operator key 的 fallback，並對兩 localStorage key 增加寫入失敗補償。已驗人員加入／保存／重開、無人員班別複製與 helper 的第二次寫入失敗補償；Production 分支未變、尚未部署，詳 [SD108 模組](docs/modules/SMD/設備狀態監控_區域.md)。
- [ ] SD104／SD108 本批變更的 4 GB 全量 `vue-tsc` 兩次因系統資源壓力中止，未完成；待機器資源允許時單獨補驗。SD104、SD108 單元件型別檢查均已通過。
- [ ] 靜態掃描發現以下候選把 Vue reactive 資料直接交給 `structuredClone`；尚未逐項以 app-browser 驗證，不能宣稱正式功能已發生故障。需先確認各頁 DEV／Production 分流與實際可達路徑，在隔離資料重現後修復並回歸。
- [x] DEV SC212 已在隔離 app-browser 重現並修復保存界線後重選 QC Item 的 reactive Proxy `DataCloneError`，以及數字欄位輸入後 `.trim()` 失敗；回歸驗證 0.08 Save、切換項目後仍為 0.08、暫用 0.09 Apply 不覆寫保存值。單元件 vue-tsc 與實際函式隔離檢查通過，5185 已停止並回查；僅假資料，非正式 API／資料庫驗收。詳 [SC212 模組](docs/modules/SPC/計數型管制圖.md)。

## HOME RT104 使用者定義報表 API／schema handoff（2026-12-02）

- [x] 以 PPK／SSH READ ONLY 盤點正式 PostgreSQL 所有 schema、repo migration／reference：未找到 `tblrptreport` 同名 relation，也無可信 Oracle DDL；因表不存在，無從核 owner／欄位／資料／ACL，未讀正式業務資料或更動正式庫。詳 [RT104 模組文件](docs/modules/RPT/使用者定義報表_RT104.md)。
- [x] 修復 DEV 預覽版型巢狀 Vue Proxy 的 `structuredClone` 失敗；app-browser 在隔離 localStorage 驗證設計器開啟／修改標題／保存、新增複製、重開複製版面、刪除與重設。僅限 DEV 假資料，正式 API／資料庫與 ActiveReports 執行仍未完成。
- [ ] 公司端已交付原生 `frmUserDefinedReport`／ActiveReports Designer／`wsRPT`／`clsReport` 行為、DEV UI 與 handoff，詳見 [RT104 規格](docs/modules/RPT/使用者定義報表_RT104.md)。原則上限縮單筆 ReportName／SID 存取；伺服器端驗證功能授權及使用者可見範圍，legacy Service 沒有依登入者過濾。
- [ ] Repo 缺 `TBLRPTREPORT` 同版可信 Oracle DDL／metadata，桌機受保護 Oracle profile 不可用，未猜 CREATE。若 live PostgreSQL 缺表，先取得 CLOB／大型文字欄位、鍵／索引／trigger 等 Oracle metadata，再提供 CREATE-only 與 migration。
- [ ] API 使用參數化 CRUD、名稱唯一性／並發檢查及明確 ReportContext 長度；處理 `Runcard` 內嵌 resource fallback、禁止刪除／Reset 邊界。確認 `SID` 生成、`ModuleName` 與 Core Add 的 `ModueName` 疑似拼字錯誤，不以假設修 schema。
- [ ] ActiveReports XML 可包含 Script／DataSource／連線元件；不得把 client XML 直接執行、Run 或轉 RDF。版型儲存與實際報表執行需分開授權，RT104 handoff 不含執行 API。Legacy Reset 會以固定流程卡 XML 覆寫非 Runcard 報表；家用端決定是否提供相容功能。
- [ ] 公司端沒有建立 PostgreSQL schema／migration，沒有實作或驗收正式 API；以上 live schema、API、migration、部署及驗收由家用端處理。

## HOME RT103 報表原則設定 API／schema handoff（2026-12-02）

- [x] 已唯讀盤點所有 PostgreSQL schema／migration：`tblrptreportprinciple`、`tblrptvisiblefield`、`tblrpttablecondition` 均缺；`tblusrusergroup` 存在但 `ymes_app` 無表權限。報表群組／主檔及 Catch 資料表也未找到同名 relation。詳見 [RT103 模組](docs/modules/RPT/報表原則設定_RT103.md)；不以 Core SQL 或 DEV fixture 猜建結構。
- [x] 修正 DEV Preview 對 Vue reactive Proxy 呼叫 `structuredClone` 的 DataCloneError；隔離 app-browser 重現後，驗證既有資料載入、欄位／條件保存重開、複製、刪除、新增與假資料重設；單元件 vue-tsc 通過。測試服務停止並確認 5184 無 listener；未涉及正式 API／資料庫。
- [ ] 公司端已交付 WinForms／Service／Core 行為、DEV UI 與 API contract，詳見 [RT103 規格](docs/modules/RPT/報表原則設定_RT103.md)。來源查詢依 `tblUSRUserGroup.GroupType=4` 與目前登入者 UserNo 限定 ReportGroupNo；`tblUSRusergroup` 沿既有 trusted DDL，不重複建表。
- [ ] 三張 RT103 原則直接表的可信 Oracle MESTEST DDL／metadata 尚缺；公司桌機受保護 Oracle profile 不可用，未猜 CREATE。若家用 live schema 缺表，先等同版來源 DDL／metadata，再準備 CREATE-only 與 migration；如無法取得，記錄缺項，不建空猜表。
- [ ] 建議端點：登入保護的 GET list/detail/options、POST、PUT、DELETE；options 限 ReportLevel=2 並提供由報表定義得出的 Catch table／field metadata。伺服器從登入身份查可見群組，不信任 client 傳入 UserNo。
- [ ] POST／PUT 檢查群組、報表定義、類型及欄位／TableName／ShowOrder／Condition 關聯；Creator、Reviser、時間及 DataStamp 由伺服器維護。PUT 使用 DataStamp 樂觀鎖並發衝突回 409。
- [ ] 刪除 VisibleField、TableCondition、ReportPrinciple 需參數化並放在單一交易；定義批次刪除的原子／部分失敗語意。Legacy Condition 是文字片段，不可直接當任意 SQL 執行；報表執行留給受控引擎與獨立授權邊界，RT103 不執行報表。
- [ ] 公司端未提供 Oracle DDL 時，不要求公司端連 PostgreSQL；正式 API／schema、migration、部署及驗收由家用端負責。

## HOME RT612 膠類歷程唯讀候選（2026-12-02）

- [x] 唯讀核對正式 RawLog 20 欄／PK 與 `ymes_app` 權限；來源表已存在，但應用帳號沒有 SELECT，未讀正式業務列或變更授權。
- [x] 完成本機未註冊的唯讀 repository，實作完整五欄父子鍵、字面前綴與精確條件、半開日期、穩定分頁與明細筆數限制。獨立 PG14 測試及獨立複驗各 14/14 通過，QA 叢集與遠端測試程式已清除；.NET 9 編譯通過。相對 Legacy 的關聯差異、條件與風險見 [RT612 模組文件](docs/modules/RPT/膠類歷程資料查詢_RT612.md)。
- [ ] 候選尚未註冊、沒有對外 endpoint、沒有正式資料庫 SELECT grant、未部署或 app-browser 驗收；先確認 RT612 FunctionKey 與資料範圍 ACL、來源同步及可信 GumTypeStatus／GumMaterialType lookup，再設計 controller 與最小唯讀授權。
- [x] 候選先以共用條件 probe 10,001 筆，超過 10,000 筆即拒絕、未超量才物化分組；同交易 Repeatable Read／READ ONLY。Windows PG14.25 合成資料實際 repository 測試 17／17 通過，含 10,000 接受、10,001 拒絕與條件一致；兩位獨立審查者完成靜態複審，詳 [RT612 模組](docs/modules/RPT/膠類歷程資料查詢_RT612.md)。此為同一輪測試與兩次靜態複審，沒有宣稱重跑或並發實測。
- [ ] 10,000 筆只限制進入物化／分組的符合列，probe 仍可掃描大量不符列；5 秒 timeout 不能保證 CPU／IO／暫存資源硬上限。正式公開前以具代表性 Linux 資料量驗證查詢計畫、索引與負載，並決策必要條件／資源限制和跨頁快照；功能／資料 ACL、來源同步與可信 lookup 仍未完成。不可將隔離 repository 測試當成正式功能完成。

## HOME 已有來源、待建立的資料表（2026-12-02）

- [x] **WPP06／WPP07／WPP05 共用 MAP：**本次以 PPK／SSH 唯讀查正式 `ymes` PostgreSQL catalog，以下八張表在非系統 schema 均不存在：`TBL_PWIPGOLDENMAPFILESTATE`、`TBL_PWIPBUMPMAPFILESTATE`、`TBL_PWIPBUMPMAPMERGESTATE`、`TBL_PWIPBUMPMAPMERGELOG`、`TBL_PWIPBUMPMAPFILELOG`、`TBL_BSYSMAPTEMPLATEBASIS`、`TBL_BSYSMAPTEMPLATEDETAIL`、`TBL_BSYSMAPTEMPLATEDETAILB`。公司端已交付 Oracle 原生 DDL [`mestest_wip_wpp07_bump_map_source_ddl.sql`](database/reference/mestest_wip_wpp07_bump_map_source_ddl.sql)、[metadata](database/reference/mestest_wip_wpp07_bump_map_metadata.txt) 與 [PostgreSQL CREATE-only](database/reference/mestest_wip_wpp07_bump_map_create.sql)；由家用端核對並建立缺表，不重複向公司索取已交付 DDL。 2026-12-02 已以 0145 在正式 YMES 建立八張空表，回讀 104 欄、60 個 BYTE CHECK、8 個 PK 及 0 列，`ymes_app` 無表權限；套用前 YMES-only 備份可完整讀取，尚未還原演練；備份和 SHA 見 [MAP 模組](docs/modules/WIP/Bump_MAP疊圖作業.md)。
- [x] **SC101 共用品管執行表：**同次唯讀 catalog 核對，`TBLSPCVARSTATISTICLOG`、`TBLSPCVARLIMITCONTENT`、`TBLSPCVARDETAILONLINE`、`TBLSPCVARFACTORONLINE`、`TBLSPCATTDETAILLOG` 五表均不存在。前四表 Oracle 原生 DDL 位於 [`mestest_qc205_variable_dependencies_source_ddl.sql`](database/reference/mestest_qc205_variable_dependencies_source_ddl.sql)，PostgreSQL 參照位於 [`mestest_qc210_variable_measurement_log_delete_create.sql`](database/reference/mestest_qc210_variable_measurement_log_delete_create.sql)；最後一表 Oracle 原生 DDL 位於 [`mestest_qc_item_attributes_source_ddl.sql`](database/reference/mestest_qc_item_attributes_source_ddl.sql)，家用端已整理 0146 migration 並於 2026-12-02 在正式 YMES 建立五張空表；回讀 110 欄、5 個主鍵、13 個索引及 0 列，`ymes_app` 無表權限。套用前已獨立備份並完整讀取驗證；Oracle BYTE／CHAR 語意和 writer 契約仍待核，公司端需補 metadata，詳見 [SC101 模組](docs/modules/SPC/SPC量測數據收集.md)。
- [ ] 建表前重新唯讀確認目標資料庫／schema、各表與同名物件、migration、既有欄位／索引及權限；逐表比對 Oracle 來源版本、型別／長度語意、NULL／default、PK／unique／FK／index／trigger 與 PostgreSQL CREATE-only，保留既有物件。參照檔不是可直接套用的 migration；備份後準備安全的 forward migration，先在隔離環境測試結構、權限與既有物件保留，再依實際功能需求處理授權並驗證。不得覆蓋現有資料或直接執行整份參照檔。
- [x] `TBLSPCVARDETAILLOG`、`TBLSPCVARFACTORLOG`、`TBLSPCATTBASISLOG` 已存在，家用端已唯讀逐欄核對現有 Oracle DDL 與正式 PostgreSQL 的欄位名稱、型別映射、NULL、default、PK 和來源索引；既有額外索引保留，未重建或改寫表，詳見 [SC101 模組](docs/modules/SPC/SPC量測數據收集.md)。
- [ ] 三張既有表與五張新表的 Oracle VARCHAR2 BYTE／CHAR 語意仍待公司端補 metadata；`TBLSPCUSERFACTORVALUE` 尚缺可信來源，另依公司端待辦補件。
- [ ] `TBLSPCVARDETAILLOG`、`TBLSPCVARFACTORLOG`、`TBLSPCATTBASISLOG` 已存在，且 repo 已有來源 DDL；僅核對結構，不重建或重新向公司索取。`TBLSPCUSERFACTORVALUE` 尚缺可信來源，另依公司端待辦補件。
## HOME WPI05 配件領用單維護 handoff（2026-12-02）

- [x] `TBLEMSACCESSORYSTATELOG` 已以 0165 在遠端建立空表並通過 postcheck，四服務身分一致、未授 app 表權限；執行前 schema dump 已完整解碼並核 SHA，尚未還原演練。來源對照、獨立靜態審及隔離 PG 測試見 [配件歷史資料查詢模組](docs/modules/EMS/配件歷史資料查詢.md)，不可重跑 0165。Oracle 字元語意及完整 trigger/index 等待公司補證。
- [x] 修正 WPI05 DEV Preview 缺少 `close` emit 宣告導致 `vue-tsc` TS2551 與返回無法觸發；實際 wrapper／子元件隔離 app-browser 按「返回」確認事件傳遞，完整 `vue-tsc`（4 GB）exit 0。測試服務已停止並確認 5183 無 listener；詳見 [WPI05 模組](docs/modules/WIP/配件領用單維護作業.md)。

- [x] 已唯讀盤點正式 PostgreSQL 所有 schema 的 `tblwipeqpaccessorybasis`、`tblwipeqpaccessorydetail`、`tblwipeqpsetupbasis` 與直接相關配件狀態表及現存 migration；WIP 三張主交易表均缺、無可信 Oracle DDL，不得從 IL／UI 欄位建正式 schema；逐表及權限見 [WPI05 模組](docs/modules/WIP/配件領用單維護作業.md)。
- [x] `TBLEQPACCSTATECONTROL` 已以 0166 在遠端建立空表，3 欄、複合 PK，postcheck 通過且四服務一致；未授 app 表權限。部署前 schema dump 已完整解碼並核 SHA，未還原演練，詳 [配件狀態控制設定模組](docs/modules/EMS/配件狀態控制設定.md)；不得重跑 0166。
- [x] `TBLEMSEQPACCSTATE` 已以 0167 在遠端建立空表與來源 EquipmentNo 非唯一索引，postcheck 通過且四服務一致；未授 app 表權限。部署前 YMES schema dump 已完整解碼並核 SHA，未還原演練；詳 [配件狀態監控設備模組](docs/modules/EMS/配件狀態監控設備.md)，不得重跑 0167。
- [ ] `TBLEMSACCESSORYSTATELOG`、`TBLEQPACCSTATECONTROL`、`TBLEMSEQPACCSTATE` 已由 0165／0166／0167 建立；來源 BYTE／CHAR 與完整 constraint／index／trigger 字典仍待公司補證，不重交既有 DDL。`TBLEMSACCVIOLATESTATUSCONTROL` 的原生物件／DDL 仍待核，已列公司待辦。
- [ ] 已存在的 `TBLEQPACCESSORYBASIS` 在 source DDL 中 `ISSUESTATE`、`CURVERSION`、`DATASTAMP`、`ACCESSORYSTATE` 有 default 0，正式 PostgreSQL 均無 default；先評估共用 writer／其他模組後再決定是否另做遷移，不重建既有表。
- [ ] 公司端已交付 WPI05 DLL IL 核對、Vue DEV 假資料頁與規格：[WPI05 模組文件](docs/modules/WIP/配件領用單維護作業.md)。2026-12-03 再搜尋 `D:\iMES`、`D:\TP-iMes`、`D:\backup`、目標方法符號及 CSiMES／THEIL Git 歷史後，仍未找到 WPI05 指定 Form／`IC_FT_PKG` Service／Core 原始碼。找到的 `EP_AccessoryBasis` 是 EP203 通用配件主檔（`wsEQP`／`TBLEQPACCESSORYBASIS`），不是 WPI05 領用單。若家用端有另一份經核准的 exact source，提供 package／路徑後再逐行補核。
- [ ] 結案與取消需以資料庫交易涵蓋配件目前狀態／歷程、WIP 領用單及設備設置單；核配件互斥控制、重送與並發條件。直接狀態寫入需由 server 驗證 FunctionNo 權限。
- [ ] 不要以通用 `TBLEQPACCESSORYBASIS` 配件主檔代替 WIP 領用單；無可信 DDL 時不新增 migration／表。

## HOME RT102 報表基本資料 API／schema handoff（2026-12-02）

- [x] 已以 PPK／SSH 唯讀盤點正式 PostgreSQL 所有非系統 schema：RT102 主檔、Catch／Script／Chart 及刪除相依的訂閱／版面／欄位／原則共 13 張關聯表均無同名 relation；repo 的 migration／reference 未找到其可信 Oracle DDL。沒有讀取業務資料、修改正式庫或權限，逐表清單見 [RT102 模組](docs/modules/RPT/報表基本資料_RT102.md)。
- [x] 修復 DEV Preview 對 Vue reactive Proxy 深拷貝造成的 `DataCloneError`；隔離 app-browser 以本機 localStorage 驗證 Script 原有條件、加入／保存／重開，Chart、Catch 與 Relation 保存／重開，主檔新增／修改／複製／刪除及重設假資料。驗收範圍及正式功能界線見 [RT102 模組](docs/modules/RPT/報表基本資料_RT102.md)。
- [ ] 13 張表所需 Oracle DDL／metadata 已具體列入 [公司端 RT102 待辦](todolist_officepc.md)；收到可信來源後才對照實際名稱／結構、規劃必要 migration 與授權，不從 UI 欄位猜建表。
- [ ] 公司端已交付 `frmReportBasis`／Def、`wsRPT`／Core contract、DEV 假資料 UI 及欄位／操作規格：[RT102 模組文件](docs/modules/RPT/報表基本資料_RT102.md)。正式建立缺表前需取得可信 DDL；WIP05 DLL／Service／Core DLL 已找到，家用端此輪不代替公司端復刻其 UI。
- [ ] 確認 RT102 API 權限、DataStamp／併發、參數化查詢及多表刪除交易；報表 Catch／Script 執行需由既有受控引擎處理，限縮可執行來源、授權及資源。
- [ ] RT707 訂閱管理是獨立功能，不要因 RT102 報表 CRUD 隱式建立訂閱。公司端不連 PostgreSQL、不實作或驗收正式 API／schema。

## HOME RT101 報表群組基本資料 API／schema handoff（2026-12-02）

- [x] 已唯讀盤點正式 PostgreSQL 所有 schema 的 `tblrptreportgroupbasis` 與 `tblusrusergroup`、欄位、鍵、權限及現存 migration：前者不存在；後者位於 `"YMES"`，六欄與來源及 0124 一致，`ymes_app` 無表權限。詳見 [RT101 模組文件](docs/modules/RPT/報表群組基本資料_RT101.md)。
- [ ] 公司端已交付 `frmReportGroupBasis`／`wsRPT`／Core contract、RT101 DEV 假資料 UI 及規格：[RT101 模組文件](docs/modules/RPT/報表群組基本資料_RT101.md)。`tblUSRUserGroup` 有既有 MESTEST DDL／CREATE-only references；`tblRPTReportGroupBasis` 原始 Oracle DDL／metadata 尚缺，待來源到位再建立缺表 migration。
- [ ] 正式實作前確認伺服器端 RT101 權限來源；`ExeGroupControlPriv` 是舊畫面權限線索，單純登入不可直接開啟主檔或 GroupType=4 成員寫入。未有權限 contract 時寫入端點 fail closed。
- [ ] 寫入需 DataStamp 樂觀鎖；群組主檔與直接成員／代理關聯更新需一致、參數化且原子化。Legacy 先刪後逐筆新增可能部分成功；直接勾選只對應 `AgentOf='NA'`。
- [ ] 完成唯讀 API／schema 及授權驗證後，再由家用端依既有流程整合與驗收。公司端不連 PostgreSQL、不做正式 API/schema。

## 2026-12-01 WP ERP inventory Oracle metadata 補件

- [x] 公司端以 PowerShell 5.1＋ODP.NET 唯讀取得 `MESTEST.TBLINVFGDINBIN`、`TBLWIPGOODBINSTATE`、`TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN` DDL／欄位／約束／索引／trigger metadata；沒有讀業務資料列或執行 Oracle DDL／DML。
- [x] References：Oracle source DDL `database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql`、metadata `database/reference/mestest_wip_wp626_wp627_wp628_metadata.txt`、PostgreSQL CREATE-only `database/reference/mestest_wip_wp626_wp627_wp628_create.sql`。適用 WP611／618／619／621／622／623／626／627／628；取代較早 TODO 中對這五張表的「Oracle DDL 尚缺」描述。
- [x] 家用端已以 SSH 唯讀確認 `tblwipgoodbinstate` 在 `YMES` 且結構符合交接，另四表尚缺；已準備 0142 forward，只建四空表、不授 app 權限、不修改既有表。獨立 PG14／PG17 測過建立、資料與權限防護及既有表保留；正式 rollback 固定禁止自動執行，回退時須就當時狀態另行審查。測試叢集已清理，範圍、雜湊與限制見 [WP ERP 庫存資料表](docs/modules/WIP/WP_ERP庫存資料表.md)。
- [x] 0142 已於正式 YMES 套用；套用前重新核對 DB／cluster、物件、磁碟及保留備份，套用後四張表均為 0 列、PK 符合來源、沒有授予 app 權限，原 `tblwipgoodbinstate` OID 與列數不變。備份、hash、清理與回讀證據見 [WP ERP 庫存資料表](docs/modules/WIP/WP_ERP庫存資料表.md)；正式 rollback 固定禁止自動執行。
- [x] 核對五表 PostgreSQL 欄位與現有 application 查詢契約：49 欄與來源 PG reference 一致；現行 IV501 查詢使用既有 GoodBin 表，其餘四表無現行 API 查詢或應用權限，詳見 [WP ERP 庫存資料表](docs/modules/WIP/WP_ERP庫存資料表.md)。
- [ ] IV501 真 Vue 的庫存／單據明細 A→B 過期回應、切頁／API base、庫房 lookup 換頁清舊結果已修；局部型檢、獨立靜態複審及 fake API app-browser 測試通過，詳 [IV501 模組](docs/modules/INV/成品庫庫房資料_IV501.md)。僅本機候選，精確鍵與 UI 尚未發行；正式 Function／資料範圍 ACL、原生空白鍵契約及部署驗收仍待處理。
- [ ] Oracle metadata 不含 `CHAR_USED`／`CHAR_LENGTH`，BYTE 語意仍須核對；正式 ERP writer、權限及交易仍未開放。IV501 完整庫存鍵 Trim 風險已完成僅拒絕改寫鍵的唯讀候選，隔離 API／PG 15 項與 app-browser 一般／空白鍵查詢驗證通過；仍待原生精確鍵契約、獨立審查後發行，不代表正式站已修復，詳見 [IV501 模組](docs/modules/INV/成品庫庫房資料_IV501.md)。
- [ ] 另外核實 GoodBin `BIN1`–`BIN8` 與 `TBLSYSBIN.BinNo/BinOrder` 的映射、超過八欄／缺列行為，以及 WP626 TipTopICD active Core 對完整 GoodBin Lot 的轉移副作用；Oracle DDL 已取得，但交易邏輯仍待核實。

## HOME WP305 原始鍵唯讀防護候選（2026-12-01）

- [x] **目前狀態**：使用者清空 avface 後騰出空間，已部署僅含 WP305 變更的 Web-only 候選；正式 app-browser Demo、三層選單、原始鍵防護、設備查找、無效設備查詢、唯讀／Close 及 WP303 空查詢與選單收合回歸通過。API 未部署，四項寫入護欄未改；正式正向業務資料未測。映像、rollback 與來源限制見 [部署設定](DEPLOYMENT_PROFILES.md) 與 [WP305 模組](docs/modules/WIP/設備線上點檢.md)。以下部署前的空間和未部署敘述為歷史紀錄，不代表目前狀態。
- [x] 使用者同意清理舊日誌後，執行 `journalctl --vacuum-size=512M`，刪除三個最舊封存日誌，釋放 280 MiB；journal 由 768.1 降至 488.1 MiB，根分割區可用空間由約 670 增至 1008 MiB，仍顯示 99%。journald active，YMES Web／API 與 yakuyama-web healthy、ymes-master-web 運作中。沒有更改 journald 設定、資料庫或容器；部署前仍須重新確認空間。
- [ ] **Web-only 發行前提**：2026-12-01 唯讀 SSH 核對正式 Web image／container 仍與部署紀錄相符，但 `/opt/ymes` 所在分割區僅剩 706,900 KiB，使用率 99%；不得直接上傳／建映像／切換，先只讀評估所需空間與可安全保留的回復空間，不清理其他服務資料。正式環境可用空間具時間性，下一次操作前須重查。
- [ ] 正式 Web 發行時記錄的 634 份來源 hash 與目前 main 比對，有 5 個既有檔不同：`App.vue`、`QcSamplingPlanMaster.vue`、`WipEquipmentConsumeStatusReadOnly.vue`、`WipEquipmentOnlineQcReadOnly.vue`、`WipFutureWaitRelease.vue`；另新增 `WipCarrierStateReadOnly.vue` 與 `WipCarrierManagementReadOnly.vue`。App 已接上尚未正式部署的 WP302／WP308 API 與 WP507 候選，因此不可把 main 整包當成只改 WP305 發行。
- [ ] 本機已在 `D:\YMes\.tools\wp305-web-candidate\source\web` 依發行後記錄之 manifest 重建 634/634 個來源檔並核對 SHA，僅覆蓋現行 WP305 元件；`D:\YMes\.tools\wp305-web-candidate\receipt.json` 記錄基底各別 Git 版本、manifest 與覆蓋雜湊。原發行 manifest 是建置後記錄，無建置前來源 hash，且舊 dependency／lock 未由 manifest 綁定，不能宣稱已完整證明舊產物與來源的建置關係。隔離候選 `vue-tsc`／Vite build 成功（1,332 modules，既有大 bundle 提醒），輸出在同目錄 `dist`；建置後再次確認其餘 633 檔及 WP305 覆蓋檔 hash 正確。最終 JS `index-DoyMrnp9.js` SHA-256 `cd990f07bf14ecea9499e750bc8c034b02dcd3ba2e829f1a669b1402dced3207`；CSS 與正式發行版僅 WP305 Vue scope ID 不同。Build 結果由工作階段 stdout 回報，沒有持久 log 檔。
- [x] 上述獨立 1,332 modules 產物以 loopback 只讀假 API、5 秒延遲及 app-browser 驗證：小寫／U+0085 設備原值保留且拒絕；空白任務／表及 U+0085 任務拒絕；正常 QA-ITEM 可載入、Confirm 停用；候選載入中 Close 後重查，以及明細載入中 Close、重進與重查均正常。假 API 日誌只有正常設備與表單鍵的請求；服務已停止、5177 無 listener，保留本機候選及測試 log。沒有連正式 DB。
- [ ] 獨立產物尚未上傳／部署；需釐清 provenance 限制並先處理遠端可用空間及回復容量，再重新核對正式版本與資產、評估安全發行。
- [x] 隔離假資料 app-browser 重現舊版選 `qa-eqp` 卻以 `QA-EQP` 查到另一設備候選。本機首版 UI 候選拒絕會被 API 改寫的設備原始鍵與有前後空白的任務／點檢表鍵，並於 production build＋假 API 驗證阻擋、正常查詢及 Confirm 停用；未連正式 DB、沒有測正式資料寫入。
- [x] 本機候選加入非同步查詢 epoch 失效與 loading 清除，最終 `vue-tsc`／Vite build 通過；重新啟動 app-browser 後以本機只讀假 API 完成小寫／U+0085 原鍵拒絕、空白候選拒絕、正常明細、延遲回應與 Close 回歸。假資料服務與專用 fixture 已清理，詳 [WP305 模組](docs/modules/WIP/設備線上點檢.md)；本機候選尚未部署。
- [ ] 目前唯讀頁候選為避免 JS／.NET Unicode 大小寫差異，暫時不查詢非 ASCII 設備編號（包含中文），正式 API 精確鍵修復並驗收後應移除限制；需另依既有發布流程處理候選 Web 發行。
- [ ] WP305 API 原始碼仍會正規化設備、任務及點檢表鍵；先用隔離資料核實 API 原始鍵及交易競態，修復並完成驗證、安全部署後才重新評估 Production 寫入。UI 的唯讀阻擋不保護直接呼叫 API，不能視為 API 已修復；無證據表示正式資料已發生誤查／誤寫。詳 [WP305 模組](docs/modules/WIP/設備線上點檢.md)。
- [x] WP305 本機未註冊 GET 原始鍵候選完成 PG14 ICU case-fold 合成資料 19 項測試，並於 app-browser 的隔離 GET-only QA host 驗設備大小寫、表／任務空白、正確明細及不匹配錯誤；5195／15506 已停止，合成 PG、密碼及 log 已清除。僅隔離 QA，未驗正式 UI／API、未部署；POST 與交易競態仍待處理，細節見 [WP305 模組](docs/modules/WIP/設備線上點檢.md)。
- [ ] WP305 現行 POST 在隔離雙連線重現設備／手動設定／上機 context／QC 規格改變的競態；`.tools` SHARE 表鎖實驗雖阻擋測試交錯，亦重現反向鎖序 deadlock、全表 DML 等待，SELECT-only 角色無權取鎖。尚須確認所有 writer 的共同鎖序與原始鍵、權限及吞吐後獨立審查，不得擴權或部署該實驗；測試 PG 已停並清理，詳 [WP305 模組](docs/modules/WIP/設備線上點檢.md)。

## HOME QC103 正式寫入暫時保護（2026-12-01）

- [x] 本機隔離 C# 證實 `Parameters(" PLAN ")` 先前可能取得另一筆 `PLAN`；局部候選現保留原始 PlanNo，以 ordinal 檢查實際父鍵並用 Repeatable Read 載入參數。隔離 PostgreSQL 與實際 controller 的 7 項 HTTP 檢查通過，含前後空白／大小寫／Unicode、歧義 409、單父異大小寫 legacy 子列；兩連線 snapshot 測試僅驗讀取一致性。app-browser 實際 Vue＋隔離 API/PG 驗 Spaced／Plain／Legacy 明細 2／1／3、寫入停用與 Close，並直接驗 `/parameters` 空白／無空白回 2／1。完整 API Release build 成功 0 warning／0 error，該 build 含其他未完成候選，不能作為發行產物；測試服務、tunnel、資料庫容器及網路已清理回查，詳 [QC103 模組](docs/modules/QC/抽樣計劃.md)。
- [ ] 此次只修正 QC103 參數讀取入口；QC201／212／214／215／301／302 仍可能在呼叫共用 helper 前正規化鍵，且同鍵重建 ABA、跨模組明細並發及其他 writer 一致性未解。局部候選尚未部署，正式 QC103 的對外寫入防護維持，伺服器本機直連仍不受 gateway 防護。
- [x] 查明正式 API 以大小寫不敏感的 PlanNo 條件替換明細，隔離資料重現整組刪除；正式主檔與參數表查核當下均空，不能推論歷史。正式 Nginx 暫時只放行 QC103 GET／HEAD，其他方法包含 POST Simulation、OPTIONS 均擋下；既有 WP303／WP913／WP914 保護保留。正式 UI 目前仍可能開啟新增，提交由 gateway 阻擋；伺服器本機直連 API 或資料庫不受此保護。備份、SHA、讀取回歸及撤除方式見 [部署設定](DEPLOYMENT_PROFILES.md)。
- [x] 本機部分候選採主檔原始鍵定位，大小寫不同的父項獨立處理；單一父項的 legacy 異大小寫子列仍可讀，歧義及孤兒異動拒絕。候選 controller 新增／修改／刪除／核准回 503，候選正式模式 UI 停用寫入；候選尚未部署。隔離 repository／controller 合成資料共 26 項通過。完整 Web production build 成功；app-browser 使用 production dist 與隔離假 API 驗證查詢 3 筆、case／CASE 明細分別為 2／1、AMBIG 歸屬不明提示、停用寫入及 Close。正式 app-browser 僅驗三層選單、空查詢、指定不存在編號及 Close，未寫正式資料。詳 [QC103 模組](docs/modules/QC/抽樣計劃.md)。
- [ ] 完成同鍵同值刪後重建 ABA、明細並發與其他 writer／`QcSamplingPlanReference.ReadGeneral`（QC201／301／302）的共同一致性，兼容已核實 legacy，並完成隔離並發及跨模組回歸。經允許安全部署、確認正式 API 修正版與瀏覽器驗證後才能單獨撤除 QC103 防護，保留其他規則；既有正式 API 發行自動審查限制不得繞過。

## HOME WP914 正式寫入暫時保護（2026-12-01）

- [x] 本機對未提交 WP914 WIP 的 token／payload hash 私有 helper 執行 36 項純記憶體合成檢查，未連 DB／SSH；範圍限 token 驗證、欄位與 hash、時間／xmin 輸入，未驗正式 API、資料庫交易、權限或冪等。測試僅保留本機且依賴未提交 WIP，乾淨 HEAD 無對應 helper、不能單獨編譯或提交；不代表修復完成或已部署，不改變下方正式寫入防護。
- [x] 核對已部署 DLL：Set 會 Trim LotNo／BaseLotNo／OPNo，特定不同原始鍵及相同快照條件下可能誤改；正式相關表／receipt 當前均空，不等於已排除歷史影響。Nginx 暫時封鎖該路由非 GET／HEAD，保留 WP303／WP913，隔離 77 項路由／方法測試通過；正式僅驗 GET／HEAD／OPTIONS，未送寫入。正式 app-browser 由三層選單進 WP914，Query／Set／查找停用、Close 正常。細節、備份及 SHA 見 [部署設定](DEPLOYMENT_PROFILES.md) 和 [WP914 模組](docs/modules/WIP/生產批緊急狀態與優先權調整.md)。
- [ ] 修正並隔離驗證完整原始鍵、狀態、並發與冪等重送；安全部署並確認正式 API 為修正版後才撤除 WP914 限制，保留 WP303／WP913。直接接觸伺服器本機 API 的呼叫者不受 gateway 限制；既有正式 API 發行自動審查限制不得繞過。

## HOME WP303 正式資料影響核對（2026-12-01）

- [x] 正式庫唯讀核對現況表、耗品歷程均 0 筆；現況帶前後空白的設備／耗品鍵及可能 Trim 相撞的快照組合均 0。保留的 Nginx 紀錄以解碼及正規化路徑查核，未找到 WP303 非讀取方法，涵蓋時間及限制見 [WP303 模組](docs/modules/WIP/設備耗品現況.md)。這不能排除直接訪問 loopback API 或資料庫、未保留紀錄等歷史；正式寫入暫時封鎖保持至修正版 API 安全上線及驗證。

## HOME WP913 正式 API 暫時保護（2026-12-01）

- [x] 已確認正式發行 DLL 對生產批／元件／屬性鍵做 Trim+ToUpper，隔離測試也重現大小寫與空白誤改及同值重建 ABA；外部暫以 Nginx 阻擋 WP913 非 GET／HEAD，保留 WP303 規則。隔離方法測試、正式唯讀瀏覽器回歸、備份 SHA、其他站與容器狀態及撤除條件見 [部署設定](DEPLOYMENT_PROFILES.md)。沒有送正式寫入。
- [ ] 完成精確鍵與版本／ABA 修復及隔離驗證，安全部署並證實正式 API 已更新後，才單獨撤除 WP913 gateway 限制，不可連帶撤掉 WP303 或 WP914；可直接接觸伺服器本機 API 的呼叫者不受 gateway 限制。
- [ ] 本機 v3 精確鍵／短效版本候選尚未結案：隔離測試已確認 27 項及最大 emoji 鍵；雙連線 barrier 仍能重現交易中父列刪後重建的競態，不能視為完整解決。專用測試庫／角色和 5244／5245／15448 服務已清理回查；詳見 [WP913 模組](docs/modules/WIP/生產批屬性調整.md)。正式 gateway 繼續保留，待父資料競態與安全設計完成後再做 UI、建置及發行驗證。
- [ ] 父鎖候選進行中被自動安全審查標記可能涉及資安風險而中止；未提供精確被拒動作，不得繞過審查或將完整候選視為已驗證／部署。

## HOME WP303 正式 API 暫時保護（2026-12-01）

- [x] 正式 API 發行 DLL 已確認含 expected identity 的 `Trim()` 問題，外部暫以 Nginx 阻擋 WP303 非 GET／HEAD 請求；隔離方法測試、正式 GET／HEAD／OPTIONS、app-browser 空查詢與停用防護、其他站與容器回歸、原設定備份及 exit 1 情況見 [部署設定](DEPLOYMENT_PROFILES.md)。未送正式寫入。
- [x] 已完成精確身分及短效版本的 API／UI 候選；隔離驗證空白鍵、同值重建 ABA、批刪與並發、舊 API 防護，以及 app-browser 操作、衝突、清單失敗與提交後中斷。專用 QA DB／角色／服務均清理並回查；範圍見 [WP303 模組](docs/modules/WIP/設備耗品現況.md)。
- [ ] 安全部署並確認正式 API 確為修正版後，才撤除 gateway 限制；受既有正式 API 發行自動審查限制，不得繞過。直接接觸伺服器本機 API 的呼叫者不受 gateway 限制；正式舊版問題不可稱已修復。候選 token 為每行程 purpose，重啟／跨實例須重查，多實例尚需可靠部署設計。

## HOME WP507 預先等待解除候選（2026-12-01）

- [x] Production UI 候選修復 OP 查找在搜尋、關窗／重開、切換使用者或環境時的過期回應；隔離 app-browser 驗 A→B、錯誤清除、關窗重開及舊 401／切使用者，單元件 vue-tsc 與獨立靜態複審通過。僅 fake API，尚未正式部署；詳 [WP507 模組](docs/modules/WIP/預先等待解除.md)。

- [x] 完成三鍵／短效版本／UUID 重送、受限函式與 YMES 事件、隔離 migration／23 項 HTTP／角色 ACL 檢查；完整 API Release build 通過。PostgreSQL 共用角色及事件的信任邊界、rollback 需停 provider 的限制、精確範圍與公司端來源缺口見 [WP507 模組文件](docs/modules/WIP/預先等待解除.md)。沒有正式資料或授權變更。
- [x] source／production build 的 app-browser 驗證成功與回應中斷重送；確認每筆各一事件與 receipt；13 項 provider drift 測試通過，專屬 QA DB／role／services／key 已清除並回查。
- [ ] 公司補交 OP 查找契約後，本機候選已補 `IssueState=2` 與 OPNo 非空；隔離 PG14／實際 API 已驗證核准與未核准、文字搜尋和分頁，production Vue 經 app-browser 驗證查找、選取、Query、超量提示及 Close，QA 環境已清理。正式 API 尚未部署，仍待未來安全正式發行。
- [ ] 取得公司原生事件／WP505 併發來源，核對後完成後續部署與驗收。0141、API／UI 尚未正式部署，既有自動審查限制不可繞過。

## HOME WP308 載具管理_元件唯讀（2026-12-01）

- [x] 補載具類型精確／編號字面前綴清單、已套用條件回顯及指定載具真實明細與原始容量 GET；正式唯讀 UI 停用異動、不虛構空位置。隔離 10,010 載具／21 項 HTTP 及 0140 SELECT migration forward／rollback guard 已通過。詳 [WP308 模組文件](docs/modules/WIP/載具管理_元件.md)。
- [x] app-browser 已驗 source 與最終 production build 的篩選、真實／重複位置與提示、容量、禁寫、Close，並回歸 WP302；QA DB／role／services 已清除並回查。
- [ ] WP308 原生補位及查詢細節待公司端提供。API、Web 與 0140 尚未部署或套用正式庫，先處理既有 API 發行自動審查限制。

## HOME WP302 載具現況唯讀 API（2026-12-01）

- [x] 核對正式復刻庫的 CarrierState／Detail schema 與現有 SELECT 權限，完成登入保護的有界清單與指定載具明細 GET、唯讀 UI 和隔離 HTTP 測試；保留完全重複明細、Unicode／空白／slash 載具號，超量回 413。沒有新增表、權限、正式資料或寫入功能；詳 [WP302 模組文件](docs/modules/WIP/載具現況管理.md)。
- [x] app-browser 已驗隔離 source 與修正後 production build 的查詢、重複列、翻頁、超量錯誤／筆數提示、寫入停用與 Close；專屬 QA DB／角色及服務均已清除並回查。
- [ ] 向公司端取得原查詢 SQL／ValueList／可見範圍並核對。API／Web 尚未正式部署，需先處理已記錄的 API 發行自動審查限制。

## HOME WP801 流水號預設值（2026-12-01）

- [x] 已比對公司 MESTEST DDL 與正式 `YMES` 既有兩張 SerialRule 表，補上來源五個 default；隔離環境已驗 default、明確 NULL、既有列及 rollback 防護，並清除 QA DB。正式套用前備份、migration 雜湊與回讀見 [WP801 模組文件](docs/modules/WIP/廠內8D矯正單.md)；未新增業務列或權限。
- [ ] 8D 流水號實際配置／併發與關聯、簽核交易及正式 API／畫面仍待後續實作；不能把 default 補齊視為業務功能完成。

## HOME WP213 等級併批資料表（2026-12-01）

- [x] 核對公司端 Oracle 來源與正式復刻庫，完成 `0138` 建表／回復腳本及隔離 PostgreSQL 測試；備份後在正式 YMES 建立空的 `tblwipmergecontent_bin`，確認 22 欄、主鍵、0 筆資料，未授予應用程式權限。詳細驗證與備份紀錄見 [WP213 模組文件](docs/modules/WIP/併批處理_等級.md)。
- [x] 公司端以 Oracle MESTEST `ALL_TAB_COLUMNS` 唯讀確認 `FROMLOTSERIAL`／`TOLOTSERIAL` 都是 `VARCHAR2(55 BYTE)`，並補齊 `BR_Manual_LotMerge_Bin`、`SHR_Merge_Inherit`、可選登入狀態繼承及 BR `TransferLot` 的來源呼叫鏈／副作用；詳見 WP213 規格與 `mestest_wip_wp213_metadata.txt`。CREATE-only 加入 BYTE 長度檢查參考。
- [x] 0147 已於 2026-12-02 套用正式 YMES：兩欄新增 validated 55 BYTE CHECK，原表 OID／22 欄／主鍵／default／0 列及 `ymes_app` 權限不變；套用前 YMES-only 備份已完整讀取驗證。隔離 PG14 及 PowerShell 5.1 複驗 55／56／57 BYTE、既有資料與失敗回滾通過，備份與限制見 [WP213 模組](docs/modules/WIP/併批處理_等級.md)。Oracle 空字串與 writer 契約仍待處理。
- [ ] 併批寫入仍未開放。live schema／encoding 已複核，BYTE constraint 已由 0147 套用；後續 writer 仍須正規化 Oracle 空字串視為 NULL 的差異。Core executor 的 atomicity 未能從目前公司 checkout 證明，正式 API 自行提供鎖、原子交易、row-count 與冪等保護。

## HOME 整合 Web 與 API 候選（2026-12-01）

- [x] 整合 Web-only 已部署並由正式 app-browser 驗證本批選單與 WP303／WP304／WP305／WP306／WP307／WP601 指定操作；詳細映像、資產、回復與驗證範圍見 [部署設定檔](DEPLOYMENT_PROFILES.md)。下方較早記錄中「正式 Web 發行待完成」是當時狀態，不代表本批仍未部署。
- [x] API publish 候選的 303 份來源雜湊已記錄並在發行準備時重核無差異；獨立 QA 測 WP913 批／元件有效屬性查找、分頁與類型防呆；WP109 新增／修改、PDF 上傳與下載逐 byte 核對、清除附件及刪單；RT310 合成正向資料及條件防呆。主工作亦以 app-browser 驗證 WP913 兩種 lookup。候選容器只接隔離 QA DB，UID 1654、8 份發布檔雜湊、readiness 與匿名 401 均核對；專用 QA 容器、DB、兩角色與本機服務已清除。此驗收不宣稱本次完成 WP913 寫入回歸或所有 API 模組全測。
- [ ] **正式 API 尚未部署**：自動審查拒絕讓候選繼承正式 API 的連線環境與憑證，理由為候選將取得可寫正式資料庫的連線；明確要求不得繞過。需先解決此審查限制後再處理正式切換，不要以其他方式讓候選取得正式憑證。保留現行 API 及回復能力、先重核可用空間與實際 image，依授權且獲審查允許的方式執行健康驗證、只切 `ymes-api`、完成正式 app-browser 後再同步 GitHub。候選 artifact 與目前正式狀態見 [部署設定檔](DEPLOYMENT_PROFILES.md)。


## HOME RT413 隔離正向驗證（2026-12-01）

- [x] 使用獨立 QA PostgreSQL fixture 及由現行 RT413 Controller／Repository 原始碼編譯的 loopback host，完成 13 項 HTTP 驗證：跨月故障計算、Chamber 父設備區域、篩選、空月份及輸入驗證；公式數值與隔離範圍見 [RT413 模組文件](docs/modules/RPT/設備MTTR統計表_以月份匯總_RT413.md)。未修改正式資料。
- [x] 隔離 app-browser Demo 驗證主設備／Chamber 正向報表數字、空月份、Availability 趨勢、清除及 Close；已停止專用 Web／API／tunnel，核對隔離 cluster 後清除專用 DB／角色並回查均為 0。正式狀態設定及歷程來源仍待公司端。

## HOME WP208 Core／helper schema 複核（2026-11-30；2026-12-01 更新）

- [x] PPK／SSH 以唯讀交易及 DB／port／data directory／system ID 守衛複核：27 張 Core 直接表均在 `YMES`；文件所列其他七張 helper 表中四張缺少。指定 Lot／Component 初步查詢所需的 Lot、元件、載具、Inventory_Component、SystemParameter 均有 `ymes_app` SELECT；未讀業務列或變更資料庫。明細見 [WP208 模組文件](docs/modules/WIP/分批處理_元件.md)。
- [ ] MESTEST object probe 已確認四表都存在，但公司端受保護 DPAPI profile 無法完成欄位／DDL 擷取：`TBLWIPSPLITCONTENT`、`TBLWIPSPLITCONTENT_COMPONENT`、`TBLWIPSUM_MATERIALSTATE` 的可信 DDL／完整 metadata 待補；`TBLWIPSMSTATELOG` 沿用 WP916 18 欄 dictionary／CREATE-only，仍待原始 DDL、default、trigger、BYTE 語意。收到後只為 live schema 真正缺表準備 forward migration，參照 [公司端待辦](todolist_officepc.md)。
- [x] 公司端已追 `SHR_Split_Inherit` 的讀寫／分支、`udReverse` 與單位轉換來源、`objLotLog` 呼叫點及主要／WIP Inventory 第二批 SQL；[WP208 規格](docs/modules/WIP/分批處理_元件.md) 記錄 source line。`objLotLog` 實作與 `ExecuteSQLNoneQuery_UPD` transaction executor 尚不可見，故原子／rollback 邊界未證實；`BRTransferLot` 不在標準 WP208 呼叫鏈，Core 註明人工轉站。API 實作仍須核 deployment branch、權限與 transaction。

## HOME 最新整合進度（2026-11-30）

- [x] 正常合併公司端 `32ccd04`，保留 WP913 原生規則及本機驗收紀錄。合併後前端 `vue-tsc`／Vite build 通過，1,332 modules。
- [x] WP913 definitions 依來源只取 IssueState=2、TableType=0，搜尋採不分大小寫的字面子字串；.NET Release build 0 warning／error，隔離 HTTP 與 app-browser 驗批／元件、狀態、分頁、%／_，QA DB／角色／服務已清除。尚未部署。
- [ ] WP303／WP305 已修正查找條件與分頁、WP305 手動切換設備時清除舊類別；隔離 app-browser 驗 65 筆查找、翻頁、不同設備類別及 Wait QC，專用 QA DB／角色／服務已清理並核回。正式 Web 發行及部署後回歸待完成。
- [ ] WP109 2026-12-02 重試隔離 app-browser Query／選列／下載，頁面提示交由瀏覽器且曾出現附件分頁；假服務 592-byte PDF 的回應 hash 已核，但下載事件未取得落地檔案，實際下載內容仍待核對。服務已停，未連正式 DB。先前四張隔離測試單及客戶／作業站 fixture 均已清除。

## HOME 2026-11-30 公司端 UI 整合驗收中

- [x] 正常合併 GitHub main `4ab768f` 至家用分支；包含 WP304／WP306／WP307／WP601 修正的前端 `vue-tsc` 與 Vite production build 通過（1,326 modules，現有大 bundle 提示）。WP304 Query／Enter 事件頁碼修正，本機 app-browser 連正式唯讀 API 驗證查詢空結果、兩種查找、條件防呆與 Close。
- [ ] WP306 Query／Enter 事件頁碼已修正，本機 app-browser 連正式唯讀 API 驗按鈕、Enter、條件防呆與 Close；WP307 人員現況／歷程表格 camelCase 欄位已修正，前端完整建置通過；隔離 app-browser 已驗現況與歷程有資料欄位，專用 QA DB／角色／服務均清除並核回。
- [ ] WP601 已修正 hierarchy 只顯示前 500 節點、Relation 過度去重及使用未套用條件翻頁；前端完整建置通過；本機 app-browser 已驗空條件、空結果、修改條件提示及 Close，隔離 app-browser 已驗 550 Lot、5 筆關係含重複與分頁，專用 QA DB／角色已清理。
- [ ] 九項新接線 UI 尚需逐一 build／app-browser 驗收及正式部署；RT310 已於本機連正式唯讀 API 驗空條件、查無資料、清除及 Close；RT801 已驗必填、查無資料、停用明細與 Close；WP301 已驗設備必填、查無設備、設備／工單查找及寫入停用，RT413 已驗故障狀態未設定、反向月份、清除與 Close；WP913 已驗批號必填、不存在提示及 Close；有資料列待驗。驗收完成再同步 GitHub，勿 force push。

## HOME WP109 隔離寫入驗收現況（2026-11-30）

- [x] 在隔離 PostgreSQL `ymes_wp109_qa` 與本機 API／Web，以 app-browser Demo 驗證客戶、作業站、設備查找及新增、修改、複製、核准、作廢；兩筆測試 SWR 主檔已確認清除。詳細環境、修正及狀態變化見 [WP109 模組文件](docs/modules/WIP/特殊生產需求維護.md)。
- [x] 調整隔離 QA 的 repository 註冊與 OP 查詢路由，修正重複路由；檢查連線帳號實際寫入與父資料行鎖權限。API Release build 0 warning／0 error。
- [ ] 隔離 app-browser 已驗證附件上傳與移除，測試單 `SWR261130003` 作廢後畫面顯示 1/1 成功；下載另開分頁，等待原頁事件與 downloadMedia 均未返回，尚待核對下載檔案內容；`SWR261130004` 已作廢，隔離資料庫四張測試單與 Customer／OP fixture 均清除並回查為 0。需另建立測試資料再驗收下載。先前 API 附件驗收不能代替瀏覽器驗收。
- [ ] 完成驗收後更新文件，安全同步 GitHub 並檢查最新家用交接。此段為目前進度；下方較早時點的 QA 連線及 writer 待辦屬歷史紀錄。

## HOME WIP WP301 設備上料 schema 0130／唯讀 API a1（2026-11-30）

- [x] Production UI 候選修復查詢中修改設備或設備／工單 lookup 關鍵字時的過期回應，選新設備先使舊查詢失效。隔離 app-browser 驗 A→B、兩 lookup 條件變更與 30 秒延遲的工單未選／選 QA-B 交錯；單元件 vue-tsc／獨立靜態複審通過。穩定版 DEV 查 01、改 02 後重查的回歸已通過；候選未部署，詳 [WP301 模組](docs/modules/WIP/設備上料.md)。

- [x] 從最新 `main` 讀 WP301 模組規格、四張專用表 MESTEST source DDL／metadata，以及 MO Material List、OP Area 的現有 CREATE references；補查 `TBLEQPEQUIPMENTBASIS` 並修正直接相依清冊為 18 張。
- [x] 以 PPK／SSH 只讀比對 18 張直接相依於所有 schema（2026-11-29 snapshot）；11 張已存在，六張缺少但有可信來源，當時 `TBLINVWIPINVENTORY_RAWLOG` 缺少且沒有可信 DDL，沒有跨 schema 同名衝突。`ymes_app` 既有相依表僅 `TBLSMDSMTAREAEQPMAP` 缺 SELECT。
- [x] 交易內演練 0130 forward→rollback→forward 並整體 rollback；套用前保存完整 custom-format 備份 `/opt/ymes/backups/ymes-before-wp301-0130-20261129.dump`：993,021 bytes、SHA-256 `4480e7a20b0ed6280317ce8a3c6a839dfc5c76e78bb160f307965bc677dbc90f`、2,693 entries、root:root／0600。
- [x] 正式套用 `0130_wip_wp301_mount_schema.sql` 建立四張 WP301 專用表、MO Material List、OP Area；六張與已存在 SMD Equipment-Area map 僅授 `ymes_app` SELECT，沒有 DML。六張新表分別為 20／13／18／19／70／4 欄、來源 PK 正確且全空。migration／rollback SHA 與完整回讀見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 公司端已於 2026-12-01 交付可信 `TBLINVWIPINVENTORY_RAWLOG` Oracle DDL／metadata／CREATE-only，見 `database/reference/mestest_wip_wp301_rawlog_*`。
- [x] 家用端以 SSH 唯讀確認正式 YMES 為 UTF8、RawLog 無同名 relation，已準備 0143 空表 forward／固定 fail-closed rollback；獨立 PG14 QA 驗 8 欄中文 BYTE 邊界、PK、ACL、同名物件／預設權限、CHECK 漂移與安全保護，測試叢集已清理；詳 [WP301 模組](docs/modules/WIP/設備上料.md)。
- [x] 0143 已於正式 YMES 套用；事前重新核對 DB／cluster、無同名物件，保存並讀回備份，核 forward／rollback SHA；事後確認 RawLog 20 欄／7 NOT NULL／8 BYTE CHECK／4 欄 PK、0 列及 app 無權限，既有 Raw OID／36 欄不變。備份、驗證與失敗前的保護見 [WP301 模組](docs/modules/WIP/設備上料.md)；正式 rollback 固定禁止自動執行。
- [ ] 日後 WP301 writer 須處理 Oracle 空字串為 NULL、DATE 秒精度、NUMBER 不接受 PG NaN，並涵蓋 RawLog side-effect、原子交易與並發；現階段不授予 app 權限、不開 writer。
- [x] 完成並部署登入保護的唯讀 API：設備查找、工單查找、設備目前上料狀態及巢狀元件明細。正式來源表與 ymes_app SELECT 權限已存在，本次沒有新增 migration／ACL，也沒有寫入正式資料。
- [ ] POST mount／unmount／sequence-change commands 尚未開放；RawLog source DDL／metadata 已交付，live schema 比對及空表 0143 已完成，正式 writer 仍須完成 RawLog side-effect、交易及併發處理。
- [x] .NET 9 Release API-only a1 已部署；正式 readiness=200、匿名 endpoint=401、容器 healthy。舊 API image 已保留 rollback tag，Web／master Web／Yakuyama 容器未變。
- [x] app-browser Demo 驗收正式設備／工單 sentinel 空集合、未知設備 404、pageSize 超限 400；WP301 頁仍 fail-closed、寫入操作 disabled、Close 返回主選單、console 無錯誤。隔離 QA clone 正向資料及分頁／元件巢狀查詢通過並已刪除。
- [x] app-browser 正式站驗收：`/YMES/WIP/EquipmentMaterialLoading` 顯示服務未提供；查詢、選擇、上料、下料與移序控制停用，無瀏覽器 console error；按「關閉」返回主選單。
- [x] 2026-11-30 公司端已將 WP301 Production UI 接到已部署的設備／工單查找與設備現況 GET；設備現況保留 NewType=1、不因指定 MO 縮小，元件及查詢分頁依 API 回應顯示。正式 UI 不回退 DEV 資料；writer controls 仍停用。公司端僅靜態檢閱，沒有連 PostgreSQL、驗收 API 或執行 build／test／browser。


## HOME WIP WP601 包裝作業 schema 0129（2026-11-29）

- [x] 從 GitHub 最新 `main` `39a5d60` 接手，閱讀 WP601 模組規格、Oracle source DDL、PostgreSQL CREATE-only／metadata 與舊資料庫紀錄。
- [x] 以桌面 PPK／SSH 唯讀盤點正式 PostgreSQL 14.24 所有 schema；MESTEST WP601 的 19 張功能表有 18 張缺少，只有 `tblwipmolinepackrelation` 已存在。既有表的五欄、nullable、型別、兩個非唯一索引、無 PK 與 `ymes_app` SELECT-only 均與來源相符。
- [x] Migration `0129_wip_wp601_packaging_schema.sql` 依可信 PostgreSQL CREATE-only reference 建立其餘 18 張空來源表；正式 catalog 回讀 19 張／202 欄／17 個來源 PK。沒有建立通用 `TBLWIPMOLINEPACKL`、沒有重建 Relation、沒有讀取或寫入業務列，也沒有授予新表 SELECT／DML 權限。Rollback 在資料列非空時會拒絕刪表。
- [x] 在同一個 PostgreSQL 交易內演練 rollback→forward 後整體 rollback；catalog 回讀確認正式結構保留。正式 app-browser 開啟 WP601 頁，確認 API 未接入提示、寫入按鈕停用，Close 返回主選單。
- [x] 套用後保存目前狀態檢查點 `/opt/ymes/backups/ymes-after-wp601-0129-20261129.dump`：993,021 bytes，SHA-256 `4424eacac25482624896873eec591d7269c2da2605ea0f6644eb1179c4796cba`，2,678 entries，root:root／0600。0129 當時沒有專屬變更前備份；較早的 WP913 前置備份不是完整回復點。詳 [資料庫紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 公司端已提交 `wsWIP`／`clsLot` 查詢、Pack/Close/Delete/Combine/Unboxing、serial、label 與 WP629 Inventory mode 可用原始摘錄和行號；SQL、表欄位、狀態分支、helper 呼叫與已知的 PackLog/PackState/Relation 副作用整理於 [WP601 原生交易契約補件](docs/modules/WIP/包裝作業_WP601原生交易契約補件.md)。可先設計參數化唯讀 API/DTO。
- [x] 家用端完成登入保護唯讀 API：L1–L6 精確包裝清單、明細及 Relation，以及產品／工單包裝規則查詢。Migration 0133 只授 12 張主／明細表 SELECT；0134 依 PD113／OE201 source DDL 建立缺少的 rule map／MO basis，兩表只授 SELECT。隔離 QA clone 驗證、Production app-browser 404／400／401／readiness=200 與正式資料庫回讀見 [WP601 模組文件](docs/modules/WIP/包裝作業.md)及 [資料庫紀錄](docs/DATABASE_CONNECTION.md)；API-only release 已部署，正式新來源表仍為空。
- [x] 家用端新增並正式部署登入保護 `GET /api/wip/packing-moline/packages/{level}/{packingNo}/hierarchy`，由 L1–L6 Detail 遞迴回傳包裝箱與 LOT／PackQty，單次上限 2,000 節點；Repeatable Read／READ ONLY，過量或不一致回 409。隔離 QA app-browser Demo 登入驗證 L3→L2→L1→LOT 共 5 節點／2 LOT、查無箱號 404；匿名 HTTP 回 401。修正查無根箱時先釋放 reader 再 Commit，避免 `NpgsqlOperationInProgressException`。正式 API image `sha256:24da1c1112479f8ec06e817111f6a095ed2d466d99363997e52e41f967bc574f`，ready=200、匿名 endpoint=401、container healthy。正式 app-browser Demo 驗證主選單三層入口與 WP601 頁載入；頁面明示 Production API 尚未接線，列公司端待辦。隔離 QA 資料庫已刪除，正式資料未更動；發行資訊見 `DEPLOYMENT_PROFILES.md`。
- [x] 家用端完成登入保護 PackConfig／ComputerName LabelPrinter 唯讀 API：Migration 0135 對兩來源表只授 `ymes_app` SELECT；隔離 QA rollback→forward、欄位／ACL 回讀、app-browser Demo 正向與錯誤篩選驗證均完成。API-only release 已部署；正式資料未加入測試列。備份、hash、端點及 image 回復點見 [WP601 模組文件](docs/modules/WIP/包裝作業.md)、[資料庫紀錄](docs/DATABASE_CONNECTION.md)及[部署設定](DEPLOYMENT_PROFILES.md)。
- [x] 完成 LotState、產品配件與包裝規則配件登入保護唯讀 API；migration 0136 依 PD102／PD112 建立兩張 9 欄空來源表並只授 SELECT。QA 合成資料驗證正向／空集合、未知 Lot 404、超長輸入 400、LotState 多筆歧義 409；正式 app-browser Demo 驗證 readiness 200、配件空集合、Lot 404、輸入 400，正式業務資料未新增。API-only release、備份／hash／ACL 與回復點見 [WP601 模組文件](docs/modules/WIP/包裝作業.md)、[資料庫紀錄](docs/DATABASE_CONNECTION.md)、[部署設定](DEPLOYMENT_PROFILES.md)。公司端 UI 接線見 [公司待辦](todolist_officepc.md)。寫入仍不得推測 Legacy atomicity：`ExecuteSQLNoneQuery_UPD/ChkRowCount` 真正 executor/helper 不在公司 checkout，rollback/partial commit 語意未知；新 transaction command 必須明確覆蓋同步 side effects，並只授必要表 DML。
- [x] 2026-11-30 公司桌機已將 Production WP601 UI 接上登入保護的包裝清單／Detail／Hierarchy／雙向 Relation、工單規則、產品／規則配件及 LotState GET；精確 MONo 或 PackingNo 條件、分頁、錯誤狀態與無 DEV fallback 均已處理。桌機只做靜態檢閱，未 build／test／browser 或直接連 PostgreSQL。Pack Config／Label Printer 仍待前端取得可信 ComputerName；Production writer／列印仍不開放，詳 [公司端待辦](todolist_officepc.md)。
- [x] 公司端已找到並提交 `INVMOPackingCombineDismantle` 完整 Form／inline Designer；DismantleType 0/1/2、Combine 的拆箱→BR/Transfer→Combine 先後及成功後非同步 `TransferLot_Multi` 已核實。正式 API 可依此映射 UI，但應以家用端原子交易涵蓋同步 side effects，不把舊 ObjectFileHandler Boolean 或 async Transfer 當交易成功。
- [ ] 真正 `ExecuteSQLNoneQuery_UPD/ChkRowCount` executor/helper 與 `iMESLabelManager` COM wrapper 尚未取得；每個 Core helper 的 transaction/rollback 和印表機 acknowledgement/retry 仍未知。正式 API writer 需以新交易明確保證原子性；標籤 job/代理須受控，直到 wrapper/範本契約核定前不回報列印成功。
- [x] WP629 Source delta 已記錄：Status=11、InventoryNo 取第一筆且無排序、最高層 Combine 不改成 Status 4、Unboxing 呼叫 `UpdReRun_Semi`；多 Locator 結果未定義。家用端 API 必須另行處理/拒絕歧義，不可直接套用 WP601 狀態轉換。

## HOME WIP WP603 在製品庫帳務 schema 0131／0132（2026-11-29）

- [x] 從最新 `main` `2fc56f2` 讀 WP603 規格、Oracle source DDL 與 PostgreSQL CREATE-only，並以 PPK／SSH 唯讀盤點九張 WP603 表及共享 WIP dependencies。
- [x] 六張來源表在所有 schema 均缺少；三張既有表結構核對完成。發現 migration 0074 漏了 `tblinvwipinventory_component` 的來源三欄唯一索引；套用前確認原表 0 列、重複鍵組 0。
- [x] 交易內演練 0131／0132 forward→rollback；套用前完整備份 `/opt/ymes/backups/ymes-before-wp603-0131-0132-20261129.dump`：1,009,458 bytes、SHA-256 `d754daad8c9b306b72241101033a6617948bd0655219b96ad434591f393a7b5d`、2,724 entries、root:root／0600。
- [x] 正式套用 0131 建立六張來源空表及兩個 `TBLWIPCONT_ERROR` 非唯一索引；0132 補回既有 Component Inventory 來源唯一索引。六張新增表維持空白，`ymes_app` 僅授 SELECT、沒有 DML。完整 hash／回讀見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] app-browser 正式站回歸：八個頁籤可見，Production guard 保留，查詢及異動 controls disabled、沒有 DEV 假資料、console 無錯誤。本次沒有 API／Web 部署。
- [x] 公司端已於 2026-12-01 找到並比對 `frmInventory_WIP_THEIL_BU1`；八個可見頁籤的標準 Service／Core 查詢、SQL joins／filters、lookup、日期／Lot 篩選、排序、Component／Good Bin／Scrap Error 明細及 BinOrder 欄位來源已寫入 [WP603 規格](docs/modules/WIP/在製品庫帳務維護.md)。另記錄 THEIL Scrap／SEMI_Lot ReRun 的 status gate；Scrap EX_LOTSTATE null 判斷有重複檢查欄位的疑似 typo，正式規則先釐清再實作。
- [ ] 完成以參數化、有界分頁的登入保護唯讀 API：InventoryType=6 lookup、八個可見分頁、Component／Good Bin／Scrap Error 明細；只有依據可信 SQL 與 schema 完成後才接 Production UI/API，先不開任何寫入權限。
- [ ] 依來源逐項完成 Raw／Scrap／Component Scrap／Fail Bin／SEMI Lot、Component、Bin 的 Add/Edit/Delete、Scrap／ReRun／Merge／Split／Turn Inv 與 Scr In 副作用。每個 command 需交易／鎖／冪等與明確結果；THEIL 外掛、標籤列印及隱藏頁籤依 module spec 保持封閉，直到取得正式契約。

## 家用端進度：WP913 生產批屬性調整 API／資料庫（2026-11-29）

- [x] 完成登入保護 API：批摘要、批屬性、批元件、元件屬性、`TableType=0` 定義 lookup、新增／CAS 修改／CAS 刪除與 EventLog。詳 [WP913 模組文件](docs/modules/WIP/生產批屬性調整.md)。
- [x] `.NET 9 Release` 建置 0 warning／0 error；隔離 app-browser 36/36 通過。測試涵蓋 401／Demo、大小寫正規化、查詢／分頁、批及元件 CRUD、舊值衝突、null 值、原因／長度驗證、LotSerial null 與注入字串。QA database／role、API／SSH tunnel／測試頁已清除。
- [x] 正式 `ymes` 套用 migration 0128，依公司 MESTEST source 建立空的 `YMES.tblsyscomponentproperty`，回讀欄位／PK／權限；不匯入定義資料或測試業務列。備份與 hash、DDL／ACL 紀錄見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] WP913 API-only release 已更新正式 `ymes-api`；健康狀態 healthy、`/YMES/API/health/ready`=200，匿名 WP913 endpoint=401。正式 app-browser Demo session 的批屬性定義 lookup 回 `[]`，不存在的 LotNo 回預期 404；未寫入正式業務列。只更新 API，其他 Web／master Web／yakuyama 服務未變。部署與驗證摘要見 [部署紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 公司端已核原生 lookup：Form 送 `TableType=0`；Service 預設 `IssueState=2`；Core 條件為 `PropertyNo IS NOT NULL AND IssueState=2 AND TableType=0`，沒有 ORDER BY。Legacy 選擇器以本機不分大小寫子字串比對 PropertyNo／PropertyName；程式來源行號見 [WP913 規格](docs/modules/WIP/生產批屬性調整.md)。
- [ ] `tblsyscomponentproperty` 定義表仍空；正式定義資料的來源與核准同步流程待補。不可由 DEV fixture 填值；definition lookup／writer UI 仍由後續整合工作處理。
- [ ] 公司端完成 Production UI 接線與正式 app-browser 操作驗收；沒有可安全使用的授權資料前保留唯讀狀態，不在正式庫造假資料。詳 [公司端待辦](todolist_officepc.md)。

## HOME GitHub sync（2026-11-29）

- [x] 重開 Codex 後 `git fetch origin` 成功，確認遠端 `main` 從 `bd0ee8b` 前進至 `bfa09ea`，保留家用端新增的 20 個提交。RT310 本機提交 `79be153` rebase 後成為 `5ffffc8`，普通 push 至 GitHub `main`；本機與遠端同步至 `5ffffc8`，未 force push。

## HOME RT310 包裝拆並箱歷程查詢 API（2026-11-30）

- [x] 家用端以桌面 PPK／SSH 核對正式 PostgreSQL 14 的 `YMES.tblinvpackmergelog` 欄位、型別、NOT NULL、來源 comment、constraints/indexes 及 `ymes_app` 原有 ACL；未讀正式業務資料列。來源表 16 欄、無 PK／UK／index。變更前完整備份 `/opt/ymes/backups/ymes-before-rt310-0137-20261130.dump`：1,041,760 bytes、SHA-256 `9e0ce21188262c45acd15edfc9bda91f7179fb025cbf28f69a13fc638b10af8a`、`pg_restore --list` 2,802 entries、root:root／0600。
- [x] 正式套用 migration `0137_rt310_pack_merge_log_read.sql`，只授予 `ymes_app` SELECT；INSERT／UPDATE／DELETE／TRUNCATE 維持 false。變更前先在正式 DB 交易內 forward→rollback→整體 ROLLBACK 演練；rollback 只撤回這次 SELECT，不刪表／資料。Migration 與回復 SQL 見 `database/migrations/0137_rt310_pack_merge_log_read.sql` 及 `.rollback.sql`。
- [x] 完成登入保護唯讀 GET：`/YMES/API/api/reports/packing-combine-dismantle-logs`。使用參數化條件、字面前綴比對、至少一項查詢條件、雙端含界且最多 31 日日期窗、500 列硬上限（超限 409、不回部分清單）、Repeatable Read／READ ONLY 與 5 秒 statement timeout；無 PK 不提供分頁，Action／PackType 回傳原始數值。Session 只有登入保護，尚無 RT310 FunctionKey claim。
- [x] .NET 9 Release build 成功（NU1900 為 NuGet vulnerability feed 無法連線）。隔離合成 DB app-browser Demo 驗證登入前 401、Demo 登入成功、13 項查詢／防呆通過，含重複列保留、日期界限、500 列上限、POST 405。
- [x] API-only 發行正式 `ymes-api`，image `sha256:803e9dd7349f50dbde9b1e82afb8acbf4ad18ce36cf13851da44efbc91334fb9`，container healthy；回復 tag 保留前版 image `sha256:1f11bc09290a55a21b668d76d7a172802467c0fca870553723b9af4b79551ebb`。正式 app-browser Demo 驗證 RT310 sentinel 回 `[]`、readiness=`ready`，匿名 API=401；Web 與其他專案容器未變。13 項隔離 QA 通過且測試資源已清除；發行證據見 [部署設定檔](DEPLOYMENT_PROFILES.md)與[資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。本次沒有寫入正式業務資料。
- [ ] 公司端將 `/YMES/RPT/MoPackingCombineDismantleReport` Production UI 接到 GET；呈現 16 欄、載入／空結果與 400／401／409／503，不回退 DEV fixture。依 [公司待辦](todolist_officepc.md) 完成後再驗正式頁面。
- [x] 功能來源與 JSON/API contract 已記入 [RT310 模組文件](docs/modules/RPT/包裝拆並箱歷程查詢_RT310.md)；Action／PackType 標籤尚待公司端取得正式 ValueList，不能臆造 enum 名稱。

## HOME RT801 生產批作業站製程特性值調整記錄 API（API 完成）

- [x] 依 MESTEST/WP912、WP201 source references 核對正式五張資料表欄位與 `ymes_app` SELECT；既有表和讀取權限已足夠，這次不重建表、不新增權限、不讀寫業務資料。紀錄見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 完成登入保護的唯讀 API：`GET /YMES/API/api/reports/cont-attrib-adjust-logs?lotNo=...&page=1&pageSize=50` 查指定 Lot 的 `Status=1` 報工歷程；`GET /YMES/API/api/reports/cont-attrib-adjust-logs/details?lotNo=...&logGroupSerial=...&kind=lot|component&page=1&pageSize=50` 查批／元件異動。採參數化、RepeatableRead／READ ONLY、5 秒 statement timeout、每頁上限 100、穩定排序、`ComponentNo=''` 正規化及父報工歸屬檢查；輸入錯誤 400、匿名 401、非所屬序號 404、重複 Lot 歸屬 409、資料服務錯誤 503。
- [x] API 只要求登入。現有登入票證沒有 per-user FunctionKey／RT801 entitlement，依目前專案決定先不擴建角色權限；不宣稱已完成個人 RT801 ACL。共用授權層到位時再納入。
- [x] .NET 9 Release build 成功，0 errors；NuGet vulnerability metadata feed 連線失敗產生 1 個 `NU1900` warning，未影響編譯。正式 API-only release 已部署，只更新 `ymes-api`；readiness=200、容器 healthy，Web／master Web／其他服務未重建。沒有 schema／權限變更。
- [x] app-browser 正式 Demo session 驗證 Lot 必填／空白／超長、page/pageSize 上限皆回 400；虛構不存在 Lot 回 `[]`；批／元件明細的不存在報工序號回 404；匿名 API 以 PPK／SSH 另驗 401。未讀取有效 Lot 業務資料，未寫正式資料。
- [ ] 公司端將 `/YMES/RPT/ContAttribAdjustLogQuery` 接上 Production API；DEV fixture 不得 fallback 到正式模式。UI 接線後再以 app-browser 驗收報工列表、Detail、Lot／Component 分頁、分頁邊界及錯誤狀態；沒有授權業務資料時不得在正式庫造列。
- [x] 來源、欄位與舊程式錯誤見 [RT801 模組規格](docs/modules/RPT/生產批作業站製程特性值調整記錄_RT801.md)。

## 公司端 RT607 預計完工查詢 handoff（2026-11-27）

- [x] 核對正式 PostgreSQL 並套用 `0094_rt607_route_dependencies.sql`，建立缺少的七張 MESTEST 來源空表；執行前備份、欄位／PK／索引／讀寫權限回讀與雜湊記錄見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。未匯入業務資料。
- [ ] 目前 14 張路由／估時計算依賴表在正式復刻庫皆為 0 列，無正向 Lot 可查；不灌假資料。另需公司端提供 `clsLot.LoadRunCardData` 與實際 route helper 的節點展開、OP group、Process／Module 排序與分岔規則。只靠 DDL 不足以還原 Run Card，收到來源和同步資料前不猜寫正式 API。
- [ ] 收到可信 route source 與同步列後，實作登入／RT607 FunctionKey ACL 保護的唯讀 GET `/api/reports/plan-finish-time?lotNo=...`；LotNo 必填、參數化、穩定排序，逐列呈現缺少或多筆 AreaNo runtime setup 的估算狀態。不可接受前端 SQL／AdditionalXml。
- [ ] 預估需說明只累加 Queue+Run 分鐘、起點為請求時間且每站固定以 CurQty 換算；不含班別、假日、設備容量與等待排程。

## 使用者優先順序：先處理 WIP 在製品管理（2026-11-27）

- 家用端接續時，先從本清單及其他 WIP handoff 挑選可執行的 WIP schema／API／migration／UI 整合／驗收工作，排在非 WIP 模組之前。某項若受缺少可信來源或外部條件阻擋，記明缺項後先找下一個可執行的 WIP 項；沒有可執行的 WIP 項時才回到一般清冊。
- 公司端對應規則：可核對來源的 WIP WinForms／DEV／規格優先；WPI05「配件領用單維護作業」目前缺 Form／Service／Core，來源到位後優先處理，不臆造畫面或 schema。詳 [公司端待辦](todolist_officepc.md) 與 [公司端交接](docs/CODEX_HANDOFF_OFFICEPC.md)。

## HOME RT906 指標樹歷史資料查詢 handoff（2026-11-28）

- [ ] Pull 最新 `main` 後先核正式 catalog／migrations／`ymes_app` 權限與資料同步來源；公司端未取得 `tblEKBKPILog` Oracle source DDL／metadata，缺可信結構時不得從 DEV 假資料建表。
- [ ] 實作登入／RT906 FunctionKey 授權的唯讀 API：樹名精確條件或 Start／End 完整日期範圍，必填至少一類；參數化查詢、最大日期跨度、固定排序（含 CreateDate tie-break）、paging 與 total/page metadata。正式結果不可回傳全表。
- [ ] 若需和 legacy 一致，樹名採等號，日期 `CreateDate > Start`／`< End` 嚴格排除兩端；不同範圍語意須明示並同步 UI。確認 `ActualValueScript` 欄是否應回傳給有權限使用者，API 永不執行此欄位。
- [ ] 未經 `TBLEKBKPIDETAIL.TARGETTYPE` ValueList 或正式 API lookup 核對，不可把 DEV 的 Number／Percentage labels 當正式 ValueList。模組 source 與缺項見 [RT906 規格](docs/modules/RPT/指標樹歷史資料查詢_RT906.md)。

## HOME RT905 指標樹查詢 handoff（2026-11-28）

- [ ] 先核正式 catalog／migration 與最小權限：basis、EKB detail、KPI detail、容忍值、`tblEKBKPILog`。公司端未取得可信 Oracle DDL／metadata；缺表時不得照 DEV fixtures 建表或猜 columns／keys。
- [ ] 清單 API 由 server 限制 `FreezeState=0`，KPITreeNo／Name 參數化模糊查詢；至少一個條件或嚴格 row cap，穩定排序與 paging。樹圖 detail 只接受指定 KPITreeNo，分別載入 node XML、KPI detail、容忍值。
- [ ] 實績計算只可從已核實的 server-side Report Engine／受限公式服務取得單筆 numeric result；不要接受 browser 傳入 ActualValueScript、SQL、datasource 或 connection。核清 KPIType／Description node join 與 Script 失敗／無資料語意。
- [ ] Log query 至少要求樹名或完整有效日期區間，分頁、固定排序、限制日期跨度與結果數；如需和 legacy 一致，Start／End 都是嚴格不含界。log writer 使用 server identity／DB 時間，單一交易寫入整次 KPI 結果，回報逐筆狀態；先核對 `ymes_app` 權限，不照抄無界 `AddEKBKPILog` writer。
- [ ] 家用端 API／schema 未由公司端完成；詳細源碼行為、日期條件與未知事項見 [RT905 規格](docs/modules/RPT/指標樹查詢_RT905.md)。

## HOME RT904 指標樹基本資料設定 handoff（2026-11-28）

- [x] DEV 已補身分／環境及操作目標防護，合成測試、局部型檢與獨立複審分版紀錄見 [RT904 模組](docs/modules/RPT/指標樹基本資料設定_RT904.md)：前版驗多選、確認及實際滑鼠拖曳；最新 `7dbfed56` 驗合成 pointercancel／不同 pointer 與切 DEV 清場，並非真觸控或新版全操作驗證。正式 route／ACL、資料來源及多表交易仍待完成。
- [ ] 先比對正式 YMES PostgreSQL catalog／既有 migrations 中 `tblEKBBasis`、`tblEKBDetail`、`tblEKBKPIDetail`、`tblEKBLimiteDetail`、`tblEKBReportMarketIndex`；公司端未取得可信 Oracle source DDL／metadata，不能照 DEV 假資料或猜測欄位建表。缺表時先記錄 live 缺項及所需可信 DDL，再決定是否可做安全唯讀 API。
- [ ] 若 live schema 已足夠，先為家用端 API 設計登入／授權保護、必要查詢條件／結果上限、參數化與穩定排序；確認是否有可沿用的 FunctionKey ACL。狀態轉換以 DataStamp CAS 檢查 0↔1 允許轉移。
- [ ] Copy、Delete、樹圖 detail Save 必須以單一交易處理 basis、node、KPI、Report Market Index、tolerance 全部明細；拒絕重現舊 Form 多筆 Delete 部分成功及未確認的多表非原子 Save。Save 要更新 XML／DataStamp 並回傳明確衝突／驗證錯誤。
- [ ] 先核實主檔 FreezeState default、Copy 是否保留 FreezeState、KPI TargetType／LimiteOperator 的真實 ValueList 與 Report／Chart／ReportMarket lookup 來源。ActualValueScript 的 sandbox、授權與輸出規則未核實前不得讓 API 執行任意 SQL；DEV 目前只顯示與做本地預覽。
- [ ] 公司端規格與 DEV 見 [RT904 模組文件](docs/modules/RPT/指標樹基本資料設定_RT904.md)；公司端未連 PostgreSQL，正式 API／schema 尚未由公司端實作。

## HOME WIP WP303 設備耗品現況 writer API（2026-11-28）

- [x] 完成登入保護的清單／設備與耗品 lookup、新增、CAS 編輯、原子多選刪除及 ConsumReset API；Reset 以單一交易、列鎖和 expected-value CAS 更新 Status／Log，並以 advisory lock 保護 ConsumeNo 範圍的歷程序號唯一檢查。DTO、路由及來源差異見 [WP303 模組文件](docs/modules/WIP/設備耗品現況.md)。
- [x] `.NET 9` API build 通過；在隔離 PostgreSQL QA database 套用 0101／0102／0104，以合成 fixture 經 app-browser 呼叫實際 API，完成新增競態、驗證、CAS、Reset／Log、交易 rollback、序號重複、上限歸零、分頁與 atomic delete 驗收；12 組驗收全通過。隔離 DB／role 已刪除，未觸及正式 `ymes`。
- [x] 0104 已在正式庫套用；套用前備份 checksum、migration hash 及 ACL 回讀詳見 `docs/DATABASE_CONNECTION.md`。正式表維持 0 列。
- [x] API-only release `wp303-wp304-api-20261128-a1` 已部署，只更新 `ymes-api`；readiness=200、未登入 401、Demo session app-browser 現況與設備 lookup 均回空陣列。其他 Web／master Web／yakuyama 容器未動；正式 writer 操作不造測試列。
- [x] 主機根磁碟曾 100%：僅輪替／縮減舊 archived journal 釋放 1.1 GiB，並設 journald `SystemMaxUse=1G`／`SystemKeepFree=2G`；部署後約 1.6 GiB 可用，沒有刪其他專案 images／容器或 rollback releases。
- [x] 公司端依 [WP303 handoff](todolist_officepc.md) 已接 Production 現況清單、設備與耗品定義唯讀 GET；DEV mock 保留，Production writer controls disabled、不載入假資料或呼叫 POST／PUT／DELETE。設備 lookup 無 IssueState=2 候選，尚不能做正向耗品 lookup／writer 驗收。
- [ ] Production CRUD／ConsumReset writer UI 由家用端依本 API contract 接續；需保留 DEV mock 並顯示 DTO／409 CAS 衝突／載入與錯誤狀態。未建立正式測試列，不宣稱 writer 已由 Production UI 驗收。

## HOME WIP WP304 設備耗品歷程 API／schema（2026-11-28）

- [x] 以 PPK／SSH 比對 live catalog 與可信 MES source，建立缺少的 WP303 Status／Log 及耗品基準空表。0101 前備份 `/opt/ymes/backups/ymes-before-wp303-0101-20261128.dump`，867,821 bytes、SHA-256 `a25ebbc4ac621f68298741b365154ef6e9715cd55c872575cd608dd5a1d21c05`、2,392 entries；0102 前備份 `/opt/ymes/backups/ymes-before-wp304-0102-20261128.dump`，873,311 bytes、SHA-256 `fab2daf8aa4421672ae4bcc0f792dc08c04a213f7f79f8ab297871d9b5d722d1`、2,407 entries。
- [x] 0103 新增設備查找 YMES-only 部分索引；前備份 `/opt/ymes/backups/ymes-before-wp304-0103-20261128.dump`，875,695 bytes、SHA-256 `4fac6faf99222076f1a0775599637bde1c4d2aa65c77885748628f966886dd0f`、2,414 entries。0101–0103 migration／rollback SHA-256 與 live 回讀紀錄見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 三張新表皆 0 列；欄位與 PK 對齊 MES source。`ymes_app` 僅 SELECT Log、Consumable Basis、既有 Equipment Basis；Status 不授權，Log／Basis 不授 DML。以 READ ONLY `EXPLAIN` 確認 equipment、consumable、精確設備與日期查詢索引可用，未讀現有設備業務列。
- [x] 完成登入保護唯讀 API：`GET /api/wip/equipment-consume-status-logs`、`/lookups/equipment`、`/lookups/consumables`。條件防護、台北日期含界、RepeatableRead／READ ONLY、固定排序、每頁上限與 header 規格記於 [WP304 模組 MD](docs/modules/WIP/設備耗品歷程.md)。
- [x] `.NET 9` API build 0 error（NU1900 為 NuGet 弱點資料源無法連線）。本機 DEV app-browser 驗設備／耗品查找、精確條件、日期範圍、無條件／反向日期提示、空結果及 Close；使用 localStorage 假資料，未呼叫新 API／正式資料庫。
- [x] WP304 API 已隨 `wp303-wp304-api-20261128-a1` 部署於 `ymes-api`；readiness 200。正式頁仍 disabled、Log／Consume Basis 空白，沒有製作正式假列。
- [x] 公司端已接三支 GET 與 Production UI（2026-11-30，GitHub 4ab768f）；家用端合併後修正 Query／Enter 把事件當成頁碼的問題。本機 app-browser 連正式唯讀 API 已驗 Query、兩個 Enter、空條件／反向日期、兩種查找及 Close；完整建置與正式部署後回歸仍待完成。正式資料同步前不以假列驗證正式服務。

## HOME WIP WP307 區域作業人員唯讀 API 與 schema（2026-11-27）

- [x] 以 PPK／SSH 只讀核對 live catalog：`TBLWIPAREAOPERATORSTATE`、`TBLWIPAREAOPERATORLOG`、`TBLSMDAREASHIFT`、`TBLSMDAREAOPERATOR` 原先在所有 schema 均缺少；`TBLUSRSHIFTBASIS` 存在但 `ymes_app` 沒有 SELECT。已用可信 MESTEST references 建立 0098 空來源表並只授 SELECT；0098 前備份 `/opt/ymes/backups/ymes-before-wp307-0098-20261127.dump`，853,659 bytes、SHA-256 `53ed499165c0f555b1b73b53fa914c5f80e5fc088975c351c047eab2eb7eaba7`，`pg_restore --list` 2,354 entries。四新表目前均 0 列；`ymes_app` 沒有 INSERT／UPDATE／DELETE。
- [x] 0098 套用後 `tblwipareaoperatorstate` 六欄／UserNo PK、`tblwipareaoperatorlog` 九欄／無 PK 或索引、AreaShift 十一欄／來源複合 PK、AreaOperator 九欄／來源複合 PK 均核對。`TBLUSRSHIFTBASIS` 僅補 SELECT。
- [x] 0099 新增兩個 YMES 專用非唯一讀取索引，分別支援 Current area/login-time 與 History area/logout-time 查詢；明確不宣稱是 Oracle source index、不新增唯一鍵。0099 前備份 `/opt/ymes/backups/ymes-before-wp307-0099-20261127.dump`，860,609 bytes、SHA-256 `89fb3d04677b24c8c6b0225fe69ff90a137997acbe1f1c9f334a5a991b76691a`，`pg_restore --list` 2,374 entries。
- [x] 完成登入保護、參數化唯讀 `GET /api/wip/areas/{areaNo}/operators/eligible`、`filter-options`、`current`、`history`。使用 RepeatableRead／READ ONLY；跨午夜班別以台北時間比對；current 延續來源嚴格 `>`／`<`，history API 使用起始含界、結束不含界；current/history 最多每頁 100 筆，回傳原始陣列並帶 `X-Page`、`X-Page-Size`、`X-Has-More`。完整 contract 見 [WP307 模組紀錄](docs/modules/WIP/設備狀態監控_區域.md)。
- [x] `.NET 9` API build 0 error；唯一 warning 為 NuGet vulnerability feed 離線 `NU1900`。以 `ymes_app` READ ONLY 執行必要 SQL `PREPARE`／`EXPLAIN`；兩張新增 WIP 表仍 0 列，未執行 `ANALYZE`、未讀既有業務資料、未新增或修改人員紀錄。
- [x] WP307 的 filter-options API 已隨 API-only image 部署；Demo session 對合成不存在 AreaNo 的唯讀查詢回 404「找不到已核准的區域」，證明 route 可達且未讀取人員資料。
- [x] 2026-11-30 公司端已接 Production 唯讀 UI：Base Area／layout、filter-options、Current／History、lookup、錯誤／空資料與 page headers；DEV preview 保留。因 SMD layout GET 未回 AddFlow 座標／色彩，正式頁以 relation table 顯示；Login／Logout 保持停用。詳 [公司端 WP307 handoff](todolist_officepc.md) 與 [WP307 規格](docs/modules/WIP/設備狀態監控_區域.md)。
- [x] 公司端核對 `clsWIP.LoadAreaOperatorLog` Login／Logout 時間起始 `>=`、結束 `<=`；目前 API 仍結束不含界，Production UI 已對 History 結束條件加一秒（Oracle DATE 秒精度）以相容。家用端若變更 API contract，需同步調整 UI 及本規格。
- [x] 遠端根磁碟空間已處理：只縮減 archived journal，並設定 journald 上限；沒有刪除其他專案容器、images 或回滾檔案。
- [ ] Auth 沒有可供此功能使用的 IMESTECH enterprise claim／WP307 Function ACL，新增的查詢 API 僅有登入保護；POST Login/Logout 尚未實作或授予 DML 權限。先完成可信功能／企業別 gate 與寫入交易驗證，再開放或部署 WP307 操作。
- [ ] 正式同步有效 Area／Shift／User 資料後，由公司端以 app-browser 驗證正向查詢；不要在正式復刻庫建立人員或登入測試列。

## HOME WIP WP306 設備點檢歷程唯讀 API 與 schema（2026-11-27）

- [x] PPK／SSH 唯讀核對 `TBLWIPEQPQCLISTLOG`、`TBLWIPEQPQCLISTDETAIL` 在所有 schema 都缺少；依可信 WP305/MESTEST source 建立 0100 兩張空表，保留來源欄位與 PK，另加兩個 YMES-only 非唯一查詢索引。套用前備份 `/opt/ymes/backups/ymes-before-wp306-0100-20261127.dump`，862,048 bytes、SHA-256 `f52979693f10b87b02e6ea5b88ab5ddf935b6286dafcc885fd7f45386f4c0b6c`，`pg_restore --list` 2,378 entries。
- [x] live catalog 回讀 19 欄 Header／QCListSerial PK、20 欄 Detail／QCListSerial+QCItem PK；兩表 0 列，`ymes_app` 僅 SELECT，沒有 INSERT／UPDATE／DELETE。以 READ ONLY `EXPLAIN` 確認 EquipmentNo／日期支援索引及 Detail 複合 PK 路徑。
- [x] 完成登入保護唯讀 `GET /api/wip/equipment-qc-list-logs` 與 `GET /api/wip/equipment-qc-list-logs/{qcListSerial}/details`；以參數化查詢、RepeatableRead／READ ONLY、固定台北時間含界日期、條件防護、最多每頁 100、Header Serial 升冪排序及分頁 headers。規格與 migration／權限細節見 [WP306 模組紀錄](docs/modules/WIP/設備點檢歷程.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] `.NET 9` API build 0 error；NU1900 來自 NuGet vulnerability feed 無法連線。2026-11-28 本機隔離 DEV app-browser 驗設備選擇、EquipmentNo／日期篩選、反向日期防呆、NG Header 明細與 Close；使用 WP305 共用 localStorage 範例，未呼叫 WP306 API 或改正式資料。
- [x] WP306 API 已隨 `wp303-wp304-api-20261128-a1` image 部署；Demo session 以完整日期區間查詢正式 API 回 `[]`。正式 Header／Detail 表沒有點檢資料，因此沒有建立假資料做正向操作驗收。
- [ ] 公司端依 [WP306 UI handoff](todolist_officepc.md) 接 Header／Detail API、分頁與錯誤狀態，保留 DEV mock；WP305 正式寫入尚未就緒，Production Edit 維持停用。

## HOME最新 WP109 DEV 表單修正與 app-browser 驗收（2026-11-28）

- [x] 修正 `WipSwrBasisDevPreview.vue`：新增／修改／核准／作廢備份改為明確複製 Vue reactive 資料，避免 `structuredClone` Proxy 例外讓確認流程無聲停止。只改 DEV localStorage 假資料流程，正式 API／資料庫未變。
- [x] 本機 fake-auth／fake-provider API 與 Vite 獨立 origin 完成 app-browser 驗收：三層 WIP 入口、預設查詢、CustomerNo filter／lookup、必填與 Lot 客戶歸屬防呆、新增／修改／複製／核准／作廢原因／ACTIVE→UNUSED→刪除／UNFROZEN 刪除均通過。兩筆驗收資料已清除，正式 PostgreSQL／Oracle／正式站沒有寫入。
- [x] 2026-11-28 正式站 app-browser 重新核對後，WP109 writer 已由目前 Web／API 提供：`writer-options` 回 10 MiB、`promptForAbortReason=false`、`Asia/Taipei`；新增視窗取得預覽號 `SWR261128001`，空白 Confirm 被必填驗證攔下；正式 Query 回 0 列。這次沒有送出 writer POST，正式 SWR 表仍保持空白。舊「API／UI 尚未部署」記錄不再代表目前狀態。
- [x] 2026-11-30 完整 Web `npm run build` 以 4 GiB Node heap 成功：`vue-tsc` 通過、Vite 轉換 1,310 modules、27.97 秒完成；既有 main bundle 約 5.12 MB 的 chunk-size 提醒留待後續優化。`.NET 9` API Release build 0 warning／0 error。完整結果與瀏覽器／QA 環境紀錄見 [WP109 模組文件](docs/modules/WIP/特殊生產需求維護.md)。
- [ ] 完整 writer HTTP／UI 正向流程仍待在隔離且可丟棄的 QA PostgreSQL fixture 驗證新增、附件、編輯、複製、核准、作廢與清理；正式資料不可造列。本輪再次核對 QA run／system／port／data-directory，確認 writer ACL 正確且 SWR／流水號／EventLog 起始為 0；QA Customer／OP 暫存 fixture 已精確清除。家用 main `.env` 的 `ymes_app` 憑證無法登入 QA clone，本機 API readiness 為 503。自動審查拒絕新建 cluster-wide login role 並授予 `ymes_app`（role/membership 可能擴及 QA database 以外）；沒有改權限。需取得只限 QA 的可用連線方式後，再跑 DB-backed app-browser 全流程。先前 API186 隔離 HTTP 26 項及 DEV fake UI 流程已分別通過，不能取代此項。

## HOME RT413 設備 MTTR 月報唯讀 API（2026-11-28）

- [x] 依既有 RT412 已核實的設備主檔、區域關聯及狀態來源實作登入保護月報 API；無新 migration／DDL，主設備及 Chamber 分範圍，月份限制 60 個月並限制條件數／設備數，按台北月界與 RT412 同公式分組。完整 request／response 與失敗行為記於 [RT413 模組規格](docs/modules/RPT/設備MTTR統計表_以月份匯總_RT413.md)。
- [x] `.NET 9` API build 成功，0 error；NuGet 弱點服務因 `api.nuget.org` 無法連線產生 NU1900 warning。
- [x] 正式復刻 DB 以 `ymes_app` 在 `READ ONLY` 交易中對候選設備與月分組 SQL 執行 `EXPLAIN` 通過；只核對欄位／權限／計畫，沒有 `ANALYZE`、業務列讀取或資料寫入。本機 app-browser 以 DEV 合成資料驗證主設備／Chamber、Area 與父設備篩選、月份錯誤提示、Grid、Trend Chart；正式 API 尚未部署，這不是正式 API 正向數據驗收。
- [ ] 隔離資料庫的正向 API 值驗證仍待建立安全、可丟棄的 PostgreSQL fixture；正式 `YMES` 缺唯一故障狀態設定及同步歷程，不灌正式資料。
- [ ] 公司端在 DEV 保留假資料預覽、正式模式接此 API，完成主設備／Chamber 查詢及 normalized response 表格與趨勢映射；部署後補正式端點驗證。遠端根 filesystem 仍 100%，沒有刪除其他專案或回滾檔案來騰空間。

## 公司端 RT612 膠類歷程資料查詢 handoff（2026-11-28）

- [x] 已接回 GitHub `main` `32ea6e5` 的公司端 handoff：DEV parent／TIME child 查詢完成；正式 PostgreSQL 表／DDL 尚未到位。詳 [RT612 規格](docs/modules/RPT/膠類歷程資料查詢_RT612.md)。
- [x] 公司端已於 2026-12-01 交付 `TBLINVWIPINVENTORY_RAWLOG` MESTEST source DDL／metadata／CREATE-only，含複合 PK、日期及狀態型別、VARCHAR2 BYTE 限制；詳 `database/reference/mestest_wip_wp301_rawlog_*`。
- [ ] 家用端核 RawLog live schema／encoding、來源同步與 migration history，再決定 CREATE-only 是否需要轉為 forward migration；不可直接將 reference 當正式 migration 執行。
- [ ] 正式 RT612 查詢要登入保護，至少一項有效條件、參數化、日期跨度與筆數限制、穩定 parent 排序及 EventTime 降冪 child 排序；核實 GumTypeStatus、GumMaterialType 與日期 To 語意後再接 API。

## 公司端 RT611 取消報工單_E10ICD handoff（2026-11-27）

- [x] 以 PPK／SSH 唯讀核對正式 PostgreSQL：RT611 五張目標表在所有 schema 均不存在，沒有可核欄位／鍵／索引或同步資料；未猜表或建表。詳 [RT611 規格](docs/modules/RPT/取消報工單_E10ICD_RT611.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 若 live schema 支持，設計登入／RT611 ACL 保護、參數化、有條件限制、日期跨度／筆數上限、穩定排序的唯讀 Summary API；Detail 以 WorkReportID 檢查父子關係，不接受 SQL／AdditionalXml。
- [ ] 寫入設計須處理逐 ERPNo 冪等、E10ICD ERP 失敗仍進 MES Undo 的部分成功補償、Core 只清一個分組 ERPNo 的回復規則，以及 E10ICD AutoRun Job 不存在時仍標 ERPFlag=2 的 legacy 差異。

## 公司端 RT610 取消報工單_T100 handoff（2026-11-27）

- [x] 以 PPK／SSH 唯讀核對正式 PostgreSQL：RT610 五張目標表在所有 schema 均不存在，沒有可核欄位／鍵／索引或同步資料；未猜表或建表。詳 [RT610 規格](docs/modules/RPT/取消報工單_T100_RT610.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 若可支持，提供登入／RT610 ACL 保護、參數化、有條件限制、日期跨度及筆數上限、穩定排序的唯讀 Summary API；Detail 以 WorkReportID 檢查父子授權關係。不可接受前端 SQL／AdditionalXml。
- [ ] 正式取消需設計 T100 ERPNo 冪等與部分成功補償。Legacy Form 即使 T100 取消失敗仍做 MES Undo；Core 只讀第一個分組 ERPNo 並清該號 LotLog，需確認多 ERPNo 的完整回復語意。重拋需確認 EAI AutoRun Job／Queue；legacy 找不到 Job 仍標 Summary ERPFlag=2，不能照搬此狀態行為。

## 公司端 RT609 取消報工單_TipTop handoff（2026-11-27）

- [x] 以 PPK／SSH 唯讀核對正式 PostgreSQL：RT609 七張目標表在所有 schema 均不存在，沒有可核欄位／鍵／索引或同步資料；未猜表或建表。詳 [RT609 規格](docs/modules/RPT/取消報工單_TipTop_RT609.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 若可支持，先提供登入保護、參數化、至少 MO 或 DataStartTime 範圍、穩定排序與 bounded paging 的唯讀 Summary API；Equipment／Detail 子查詢必須按 WorkReportID／EquipmentNo 授權檢查父子關係。不得接受前端 SQL／AdditionalXml。
- [ ] 寫入功能須另行設計每 ERPNo 冪等撤銷、MES 資源旗標回復、ERP 失敗補償與對帳流程；若 TipTop 回錯，不能照舊 Form 繼續把 MES Flag 設為 -1。重拋需確認 AutoRun Job／Queue 欄位、時間參數語意與 no-job 狀態，避免 legacy Core 在未入佇列時仍標示 Flag=2。

## 公司端 RT601 生產批使用物料查詢 handoff（2026-11-27）

- [x] 以 PPK／SSH 核對 YMES live schema：`tblwipcont_material`、`tblwipcont_materiallot` 原先不存在；LotLog、物料／產品／OP lookup 已有但皆 0 列。套用 0095 建立兩張空表並授予 `ymes_app` SELECT，詳 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] API 尚待公司端交付 `clsLot.LoadCont_Material_JoinLog` 原始 SQL／完整 join 和 WP201 `TBLWIPCONT_MATERIAL` 兩個非唯一索引的欄位定義；正式來源表無資料，沒有正向列可供比對。未收到前不猜查詢 join／row identity、不灌正式假資料。
- [ ] 若 live schema 可支持，實作登入保護唯讀 `GET /api/reports/lot-materials?lotNo=...&page=1&pageSize=100`。LotNo 必填、精確比對、拒絕空白／萬用字元；參數化並設每頁上限／穩定排序。Core 目前以 `(LogGroupSerial, MaterialNo)` 連 MaterialLot，未使用 LotSerial，該來源表無 PK／unique，需先確認 join fan-out 與 API row identity；不要在 UI 任意去重。
- [ ] 目前沒有可核實的正式 RT601 正向資料／API 驗收證據；公司端只完成 DEV 假資料與規格，不接 PostgreSQL。

## 公司端 RT602 物料用於生產批查詢 handoff（2026-11-27）

- [x] 以 PPK／SSH 核對 YMES live schema：直接耗用／批次來源兩表原先不存在，Report Log 及 lookup 已有但皆 0 列。套用 0095 建立兩張空表並授予 `ymes_app` SELECT，詳 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] API 尚待公司端交付 `clsLot.LoadCont_Material_JoinLog` 原始 SQL／Product mode 的欄位對應與時間條件來源，以及 WP201 Material index 欄位定義；正式來源表無資料，沒有正向列可供比對。
- [ ] 設計登入保護唯讀 `GET /api/reports/material-usage`，mode／keyword 必填，MaterialNo 與 ProductNo 分別正確過濾其來源欄位；可選 DeductTime From／To 獨立以 EventTime 含界值；參數化、穩定排序、bounded paging。legacy ProductNo 將值傳入 MaterialNo 的映射不應複製。確認 `%` 萬用字元的正式口徑和正向資料後再驗收。
- [ ] 公司端完成 DEV 假資料與來源規格，未做正式 API／schema、未連 PostgreSQL、未 build／test／browser。

## 公司端 RT605 工單耗用資源檢視 handoff（2026-11-27）

- [x] PPK／SSH 只讀 catalog 確認 `tblwipsplitcontent`、`tblwipmergecontent`、`tblwipsum_resource`、`tblwipsum_material`、`tblwipsum_materialstate` 在所有 schema 均不存在；repo 僅有 BIN 子表 DDL，未讀業務列、未猜表或建表。詳 [RT605 規格](docs/modules/RPT/工單耗用資源檢視_RT605.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 共用 `TBLWIPCONT_RESOURCE` 原先也缺少；依 WP403 source DDL 以 migration 0096 建立空表、PK 與四個來源索引，`ymes_app` 僅 SELECT。正式表目前 0 列。
- [ ] 以登入與 RT605 權限保護唯讀 API；Customer/Product/RO/MO 至少一條有效條件、參數化等號 AND、穩定排序、bounded paging，另加最大 Lot／資源列數及遞迴計算範圍。確認分併批與已結批 summary 合併口徑後再驗收。
- [ ] 公司端已完成 DEV 假資料與來源 handoff，未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。

## 公司端 RT606 生產批資源檢視 handoff（2026-11-27）

- [x] PPK／SSH 只讀 catalog 確認 `tblwipsplitcontent`、`tblwipmergecontent`、`tblwipsum_materialstate` 在所有 schema 均不存在；repo 僅有 BIN 子表 DDL，未讀業務列、未猜表或建表。詳 [RT606 規格](docs/modules/RPT/生產批資源檢視_RT606.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 共用 `TBLWIPCONT_RESOURCE` 已依可信 WP403 source DDL 由 migration 0096 建立空表、PK 與四個來源索引，`ymes_app` 僅 SELECT；正式表目前 0 列。
- [ ] 設計登入與 RT606 權限保護唯讀 API，LotNo 必填且精確比對；參數化、穩定排序、bounded paging，回傳 Resource／Material rows、Lot／Lot＋OP 模式與 RESClass 合計。核對 split／merge 歷程、已結批 Resource 持久化來源與查詢上限後再驗收。
- [ ] 公司端已完成 DEV 假資料與來源 handoff，未新查 Oracle、未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。

## 公司端最新 WIP 交接（2026-11-27）

- [ ] WIPINV_CS「入庫作業」公司端已完成 `/YMES/WIP/InvInbound` DEV 假資料與規格。2026-12-01 公司端在 `D:\TP-iMes\iMES_THEIL_TP\Customer\Production`、`D:\iMES\CSiMES`、YMES `src/`／`web/` 搜尋，只有 Form／Designer／`WEBAPI.vb` consumer；未找到 `api/WipInventory/GetLotList`、`GetGoodDetail`、`GetBadDetail`、`Inbound` 的 server controller、Service/Core、SQL 或 SAP transaction。`API_BASE_URL` 是 runtime system parameter，source fallback 不代表部署 host；需取得實際 server repo／版本後核對授權、SAP runtime config、交易、重試／冪等、逾時及部分成功對帳，再設計 YMES API；不得直接把舊 endpoint 或 SAP 設定暴露到瀏覽器。
- [ ] Client 沒有指出直接 Oracle table，且尚無 server/Core 證據證明所用 MES 表；現階段不查 DDL、不建立 guessed schema／CREATE-only SQL。若取得 server source 證實 MES 表名，再請公司端唯讀交付 MESTEST DDL／metadata。
- [x] WP803 公司端正式 UI 已接家用端 8D Close API，DEV 假資料模式與流程已驗收；家用端於 2026-11-28 部署正式 Web，並以 Demo/app-browser 驗證選單路徑、空清單、QRSNo 篩選、日期防呆及返回主選單。Approve 保持停用，詳 [公司端待辦](todolist_officepc.md) 與 [WP803 規格](docs/modules/WIP/8D矯正單結案作業.md)。

## 公司端 RT504 生產批執行法則查詢 handoff（2026-11-27）

- [ ] 公司端已完成 `/YMES/RPT/RuleLogQuery` DEV 假資料及 Form／Service／Core 規格。Legacy 讀 `TBLWIPRULECHECKLOG`，條件為 LotNo／ComponentNo 前綴、RuleNo 等值、RuleAction 包含、可選 EventTime 起迄；至少需一項條件。
- [x] RT504 已唯讀核正式 PostgreSQL 全 schema：主表 `TBLWIPRULECHECKLOG` 與 lookup `TBLPRDOPRULE` 均無同名 relation，未讀業務列或修改正式庫。詳 [RT504 規格](docs/modules/RPT/生產批執行法則查詢_RT504.md)。
- [ ] 主表需可信同版 Oracle DDL／metadata；lookup 已有 `mestest_prd_parameter_setup_source_ddl.sql` 字典重建及 PG 參照，尚需核逐欄 BYTE／CHAR、來源版本與完整 constraint／index／trigger 字典，不重索現有重建檔。勿以 `XX_TBLPRDOPRULELOG_THEIL` 代替主表或猜建 migration。
- [ ] 若 live schema 可支持，實作登入及 RPT FunctionNo `RULE LOG QUERY` 授權保護的唯讀 `GET /api/reports/wip-rule-check-logs`，採參數化、穩定排序、分頁和筆數上限；至少要求一項查詢條件，拒絕前端 SQL／AdditionalXml。

## 公司端 RT503 等待生產批查詢 handoff（2026-11-27）

- [ ] 公司端已完成 `/YMES/RPT/WaitLot` DEV 假資料及 Form／Service／Core 規格。Legacy 固定查 `TBLWIPLOTSTATE.Status=2`（Wait）、ReportMode=True，不固定 `TBLWIPLOTBASIS.LotState`；八個條件為 RO／MO／Product+Version／Customer／Lot／OP／OrgLot／PS。
- [x] 已唯讀核對 RT503 六張共用表的正式 YMES schema、欄位／PK／索引與 app SELECT；`TBLOPBASIS` 已有 `mestest_operation_and_system_*` 原生 DDL／PG 參照，舊缺來源記錄已過時。未讀正式業務列或更動正式庫，詳 [RT503 規格](docs/modules/RPT/等待生產批查詢_RT503.md)。
- [x] 未註冊的固定 Status=2 repository 更新 SHA `0f030fda66e3aa4dbb756484a7269d10aeb3fa9143aed8d415f3795d3799822c`，文字關聯、篩選、排序使用 C 精確比對；本機隔離 Windows PG14.25／不分大小寫 ICU 合成資料通過 31／31（exit 0，含舊 25 項與原始鍵／版本碰撞），QA 叢集已清理，並完成獨立靜態複審。不代表正式 Linux 資料量、效能、來源 escape 或 ACL 驗證，未註冊 controller／DI、未部署。
- [ ] PS／Customer 原生欄位 alias 尚未確認，候選遇到這兩條件直接拒絕；ReportMode 報表資料來源／同步、LIKE escape、FunctionKey／資料 ACL、Linux 實際查詢成本與跨頁一致性仍須核實，不能視為可正式啟用。
- [ ] 若 live schema 可支持，實作登入及 RPT FunctionNo `WAIT LOT` 授權保護的唯讀 `GET /api/reports/wait-lots`。固定 Status=2、不加 LotState 條件；LIKE／ProductVersion／LotNo 多值語意採參數化、穩定排序、分頁與筆數上限。不要接受前端 SQL／AdditionalXml 或照搬空條件全量查詢。

## 公司端 RT502 異常生產批查詢 handoff（2026-11-27）

- [ ] 公司端已完成 `/YMES/RPT/HoldLot` DEV 假資料及 Form／Service／Core 規格。Legacy 固定查 `TBLWIPLOTSTATE.Status=3`、ReportMode=True，不固定 `TBLWIPLOTBASIS.LotState`；支援 RO／MO／Product+Version／Customer／Lot／OP／OrgLot／PS 條件。
- [x] 已唯讀核對 RT502 六張來源表正式 PostgreSQL 全 schema、鍵與 app ACL：表均存在且 app 有 SELECT，未讀業務列或更動正式庫；OP 已有 `mestest_operation_and_system_source_ddl.sql`，舊缺來源敘述已過時。詳 [RT502 規格](docs/modules/RPT/異常生產批查詢_RT502.md)。
- [x] 固定 Status=3 的未註冊候選 SHA `22dae8afeda606bc9dd17e47e8747912ed3bc7ce3e52aa19b3c028f705b7f670` 經本機 PG14.25／ICU 大小寫碰撞合成資料測試 29／29、獨立靜態複審，QA 已清理；ProductVersion 陣列大小寫與所有欄位組合尚未逐一實測，不等同正式 API 驗收。
- [ ] PS／Customer alias 未確認時候選 fail-closed；ReportMode 同步、來源 LIKE escape、Function／資料 ACL、代表資料效能及跨頁快照仍待核，尚未註冊或部署。
- [ ] 若 live schema 可支持，實作登入及 RPT FunctionNo `HOLD LOT` 授權保護的唯讀 `GET /api/reports/hold-lots`。固定 Status=3、不加 RT501 的 LotState=1／AdditionalXml 庫存條件；保留 LIKE、ProductVersion／LotNo 列表與精確條件語意，採參數化、穩定排序、分頁及筆數上限。不要接受前端 SQL／AdditionalXml，也不要照搬空條件全量查詢。

## 公司端 RT608 生產批資源分攤 handoff（2026-11-27）

- [ ] 公司端已完成 `/YMES/RPT/LotResourceShare` DEV 假資料及 Form／Service／Core 規格。Core 查 `TBLWIPCONT_RESOURCE_SHARE`，選取 LotNo、MONo、OPNo、ResClass、ResItem、ResValue、StdValue、InputQty、OutputQty、UserNo、EventTime、CreateDate、ItemNo 等欄位，刻意不取 CLOB；時間篩選可單獨指定起或迄。
- [x] 以 PPK／SSH 唯讀核對 YMES PostgreSQL：`tblwipcont_resource_share` 在所有 schema 均不存在；未讀業務列。`tblwipcont_resource` 是不同資料來源表，不可替代 Share；Share 原生 DDL／metadata 仍需公司端交付。詳 [RT608 規格](docs/modules/RPT/生產批資源檢視分攤_RT608.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 若表及資料同步已存在，提供登入／RT608 ACL 保護的參數化分頁唯讀 `GET /api/reports/lot-resource-share`，日期範圍與回傳筆數需設上限。詳 [RT608 規格](docs/modules/RPT/生產批資源檢視分攤_RT608.md)。

## 公司端 RT417 生產批下線後歷程總表 handoff（2026-11-27）

- [ ] 公司端已完成 `/YMES/RPT/LotReleaseLog` DEV 假資料與來源規格。Form 使用 `wsRPT.LoadReleaseLog_Report` 查 `TBLWIPRELEASELOG` 加 OP／Product／Lot／Node lookup；選列明細使用 `wsWIP.LoadReleaseLog` 讀 `TBLWIPRELEASELOGCOMPONENT`／`TBLWIPRELEASELOGBIN`，並呼叫 Split／Merge Content 查詢。公司端未取得可信 DDL，未猜 schema。
- [x] PPK／SSH 只讀 catalog 確認 `tblwipreleaselog`、`tblwipreleaselogcomponent`、`tblwipreleaselogbin`、`tblwipsplitcontent`、`tblwipmergecontent` 在所有 schema 均不存在；未讀業務列、未建表。原生 DDL／metadata 仍待公司端交付，詳 [RT417 規格](docs/modules/RPT/生產批下線後歷程總表_RT417.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 若 live schema/source 可支持，提供登入／RT417 ACL 保護的唯讀分頁 `GET /api/reports/lot-release-log`；支援 ProcessDate、LotNo、MONo、ProductNo、OPNo、UserNo、UserActiveID 與 ERF／Wait 條件，參數化查詢並設日期跨度、條件數及 pageSize 上限。`ShowType` legacy 程式與註解語意不一致、非 Oracle EquipmentNo 條件未實作，詳 [RT417 規格](docs/modules/RPT/生產批下線後歷程總表_RT417.md)。
- [ ] 選列 Component／BIN 細節 API 只回傳授權批次的唯讀資料；Split／Merge 是否另提供 UI/API 前，先核對其來源互動（舊 Form 的結果 Grid 綁定被註解）。

## 公司端 RT416 OEE handoff（2026-11-27）

- [x] PPK／SSH 只讀 catalog 確認 `tblrpteqpoeesummary` 與 `tblrpteqpoeelot` 在正式 PostgreSQL 所有 schema 均不存在；未讀業務列、未猜建表。summary 原生 DDL／同步產生來源仍待公司端提供。
- [ ] 待公司端以受保護 Oracle profile 唯讀交付 `TBLRPTEQPOEESUMMARY`（及確認 scope 後的 `TBLRPTEQPOEELot`）DDL／metadata。桌機目前找不到 Oracle attachment/profile，repo 無可信 source DDL；收到結構前不新增 CREATE-only schema。
- [ ] 主表資料來源確認後，設計登入／RT416 ACL 保護的唯讀 `GET /api/reports/equipment-oee-summary`，支援 startDate/endDate、areaNos、equipmentTypes、equipmentNos，回 13 個 grid 欄位；需 parameterized SQL、日期跨度及設備數上限。指標由既有 OEE summary 供應，不在 API 臨時計算。詳 [RT416 規格](docs/modules/RPT/整體設備效率OEE_RT416.md)。

## 公司端交接優先順序（2026-11-27）

- [x] RT413「設備 MTTR 統計表_以月份匯總」已完成公司端 DEV／規格交接，家用端 API/schema 工作由本清單另行追蹤。
- [x] 公司桌機已完成 OE 工單管理 13 項的 Form／Service／Core 覆核、DEV 與規格；正式 API／schema 由家用端依原 handoff 處理。RT414 已新增獨立 RPT 入口並重用 ES409 DEV 畫面；RT415 完成 DEV 假資料 Pareto／魚骨分析及 API handoff。詳 [RT414](docs/modules/RPT/設備狀態期間統計_RT414.md)、[RT415](docs/modules/RPT/異常單柏拉圖分析_RT415.md)。

## 家用端 PM301–PM303 工單流程 schema 查核（2026-11-27）

- [x] 以 PPK／SSH 唯讀檢查正式 `ymes` database catalog；`tblpmeqpmaintenanceplan`、`tblpmeqpmaintenanceplanlog`、`tblpmeqptypesopbasis`、`tblpmequipmentstate`、`tblpmwobasis`、`tblpmwobasis_his`、`tblpmwodetail`、`tblpmwodetail_his` 均不存在。未讀或修改 MES 業務資料列。
- [x] 檢查 repo `database/reference`，未找到這八張 PM 表可信的 Oracle source DDL／PostgreSQL CREATE-only 結構；不猜欄位或建表。
- [ ] 公司端由原生 Oracle 唯讀交付缺少的三張新表 `TBLPMWOBASIS`、`TBLPMEQPTYPESOPBASIS`、`TBLPMEQUIPMENTSTATE` 完整 DDL／metadata。其餘五表 `TBLPMEQPMAINTENANCEPLAN`、`TBLPMEQPMAINTENANCEPLANLOG`、`TBLPMWOBASIS_HIS`、`TBLPMWODETAIL`、`TBLPMWODETAIL_HIS` 已分列在公司端 PM502／PM506 交接項目，請勿重複整理。詳 [公司端待辦](todolist_officepc.md)。
- [ ] 收到可信來源後逐表比對 PostgreSQL，再建立僅含結構的 migration／最小權限，實作 PM301 開單、PM302 下線、PM303 完工 API；逐一 build、正式／DEV 驗證並記錄在各模組 MD。

查核細節見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md) 與 [PM301](docs/modules/PM/開立保養工單_PM301.md)、[PM302](docs/modules/PM/保養工單下線_PM302.md)、[PM303](docs/modules/PM/保養工單完成與回報_PM303.md)。

## 家用端 WIP WP803 8D 結案 schema／API（2026-11-27）

- [x] WP803 Production UI 候選在隔離 app-browser 重現雙擊 QA-A／QA-B 後 B 明細顯示 A 團隊；已防讀取／保存重入與改選，核對兩階段 QRS 及上下文，加入 lookup／query／save 過期回應守衛與保存中鎖定。假 API 驗雙擊、保存、409＋重查失敗及團隊讀取中切身份，單元件 vue-tsc／獨立靜態複審通過；未部署或寫正式資料。詳 [WP803 模組](docs/modules/WIP/8D矯正單結案作業.md)。
- [x] 隔離 fake API 補驗 WP803 保存已送出後切身份及 lookup 關閉後延遲回應：舊回應未污染新畫面；不代表已送出的正式寫入會被撤銷。未部署或操作正式資料。
- [ ] WP803 其餘正式功能與簽核 API 按下方來源待辦處理，尚未宣稱全部操作已驗收。

- [x] 依可信 Oracle source DDL 比對正式 PostgreSQL catalog；`tblusrdepartmentbasis` 欄位／型別／NULL／PK 一致，套用 0087 補上來源 `DEFAULT 0`，執行前完整備份，未讀寫既有部門資料列。
- [x] 套用 0088 建立四張來源空表 `tblwip8dbasis_factory`、`tblwip8d_release`、`tblwip8d_releaselog`、`tblwip8d_teammember`，授予最小 SELECT 及 Release 六欄 UPDATE；執行前完整備份、checksum 與回讀詳見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。四表都是 0 筆，未灌正式測試資料。
- [x] 完成登入保護的清單／明細／D1 團隊 lookup／結案編輯 API。編輯要求 expected snapshot、IssueState=0、主單未結案、Serializable/CAS，並驗證部門與人員編號/姓名都屬該 QRS 的 D1 團隊。
- [x] .NET 9 Release build 成功，API-only 部署 `ymes-api:wp803-close-20261127-a2`（`sha256:d6d40bab48737f28d76c40a634ef61ec836caddf6d0a24d803134c014e73b4fc`）；ready 200、匿名 401。app-browser Demo 驗證空清單及不存在資料明細/團隊查找 404；正式表無資料，未能驗證有效資料的結案編輯操作。
- [ ] 批次核准 endpoint 先安全回 503、不改資料；等公司端交付 `8D CLOSE` Issue Job Map、簽核 callback、通知與 ReleaseLog/Basis D9 正確寫入來源，再完成原子簽核 API。
- [x] 公司端 `/YMES/WIP/8DClose` 正式模式程式已接以上 API，DEV 假資料模式保留；本機 app-browser 已驗收 DEV 查詢、D1 lookup、編輯、防呆、DEV 直接／送簽流程及 WP802 唯讀返回。2026-11-28 正式 Web 已部署並由 Demo/app-browser 驗證主選單路徑、空清單、QRSNo 篩選與日期防呆；空資料下 `8DQuery (Q)` 及 Approve 均停用。正式表無可用列，無法做選取後明細與編輯正向驗收；不得在未核實簽核來源前啟用正式 Approve。詳 [todolist_officepc.md](todolist_officepc.md) 與 [WP803 規格](docs/modules/WIP/8D矯正單結案作業.md)。
- [ ] 正式同步有效 8D 主單／Release／D1 TeamMember 後，用既有 QRSNo 在 app-browser 補驗清單、明細、部門/人員、結案欄位更新及 stale snapshot 409；目前正式四表皆空，不在正式庫造測試列。

詳見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。

## 家用端 WIP WP804 8D 查詢唯讀 API（2026-11-28）

- [x] 新增登入保護 `GET /api/wip/8d-query`，參數化讀取既有 `tblwip8dbasis_factory`；提供 QRSClass、QRSNo／QRSSummary、FactoryNo、ProjectDepartment、ProjectManager、CreateDate／PlanCloseDate／CloseDate、CloseState、ERFNo 條件及固定排序／分頁。至少需一個有效條件，日期範圍最多 366 天，pageSize 最多 100；使用 RepeatableRead 唯讀交易，未新增 schema／migration。
- [x] `/YMES/WIP/8DQuery` 正式模式已接清單 API；DEV localStorage 假資料功能保留。家用端本機 app-browser 已驗空條件、WIPERF 篩選、Closed 狀態、QRSNo 篩選、日期驗證、WP802 DEV 唯讀開啟及返回。
- [x] 正式站已部署並由 Demo 驗證：API ready 200、WP804／WP802 匿名請求 401；UI 空條件與不完整日期範圍有防呆；明確不存在 QRSNo 查詢回 0 筆；Close 返回主選單。正式表沒有資料列，未建立／修改測試資料。
- [x] WP802 唯讀明細 API 已完成並接入 WP804 選列入口；沒有主單時 API 回 404，附件只回 metadata、不回 BLOB。正式表目前沒有主單，因此尚無法正向開啟真實十頁明細。
- [ ] 正式同步有效 8D 主單後，補驗選列、8DQuery 開啟十頁唯讀明細及返回；不在正式庫建立測試列。

詳見 [WP804 模組規格](docs/modules/WIP/8D矯正單查詢.md) 與 [WP802 規格](docs/modules/WIP/8D矯正單維護作業.md)。

## 家用端 SD104 區域基本資料 API（2026-11-27）

- [x] PPK／SSH 唯讀核對正式 `YMES` catalog 的 Area Basis、Area Inventory、Area Map、Area Relation、SMT Area Equipment Map 與 Department Basis；五張 SMD 區域相關表均存在，未讀／寫正式業務列。
- [x] 套用 migration 0085，只授予 `ymes_app` 對既有 `tblsmdareabasis` CRUD 與 `tblusrdepartmentbasis` SELECT；套用前完整備份、checksum、權限回讀及五種 SQL EXPLAIN 見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。EXPLAIN 未執行 DML。
- [x] 完成登入保護的區域清單、factory/department/base-area options、新增、修改、刪除 API；欄位、有效型別組合、稽核、DataStamp、狀態及 relation delete guard 已實作。照使用者決定僅要求登入，暫不檢查角色／SMD 功能權限。
- [x] .NET 9 Release build 成功並部署 `ymes-api:sd104-area-basis-20261127-a1`（image `sha256:b0d0704331d51a5b68c3910301d2c4ccb8c788466215747a39d1f92f74e5b81e`）；API healthy/readiness 200，匿名 options=401；web 與其他專案容器未更新。
- [x] 正式 app-browser Demo session 驗證 `/YMES/SMD/Areas` 清單可載入（0 筆）、新增表單可開啟；重載 options API 回 `factories=[]`、`baseAreas=[]`、`departments=[]`。未寫入正式業務列。
- [x] `AREA BASIS` approve 尚無核實 Issue/Job provider，API 安全回 503；layout options/save 缺 `LoadAreaRelationDefine`／`funSaveAreaData` 原生來源，也安全回 503 且不修改資料。
- [ ] 公司端 pull 後在 DEV 假資料驗收主檔 Add/Edit/Copy/Delete/Approve 欄位與錯誤流程；提供完整 `AREA BASIS` Issue/Job provider mapping、部門選項來源及 `LoadAreaRelationDefine`／`funSaveAreaData` 對四張衍生表的保存規則。取得來源後，家用端完成簽核與 layout API，再安排正式正向 CRUD 驗收。

詳細規格、API 行為與正式端點驗證見 [SD104 模組紀錄](docs/modules/SMD/區域基本資料.md)。

## 家用端 RT205 作業站時段產出看板前置（2026-11-27）

- [x] PPK／SSH 只讀核對正式 YMES catalog：`tblWIPLotLog_Report`、`tblOPBasis`、`tblSysParameter` 存在且 `ymes_app` 有 SELECT；`tblRPTTimeStepBasis`、`tblOPAttrib` 不存在。未讀生產批次資料列。
- [x] 依可信 `mestest_operation_and_system_source_ddl.sql`／`mestest_operation_and_system_create.sql` 建立 0086，補上空的 `tblOPAttrib` 及 `ymes_app` SELECT；沒有匯入任何屬性資料。Rollback 會先確認表為空才允許 DROP。
- [x] 核對 `tblWIPLotLog_Report` 欄位可供 Good/Fail/Defect 與 EndTime 查詢；現有索引只有 RT410 `(loggroupserial,endtime)`，沒有確認到 OP／EndTime 查詢合適索引。
- [ ] 等公司端交付 RT204 `tblRPTTimeStepBasis` Oracle DDL／完整欄位與鍵索引／FromTime、ToTime 型別及日期成分，再建正確空表並設最小讀權限；取得看板設定 DDL/scope 之前不做持久化設定表。正式摘要 API 尚未實作，不能以假班別或客戶傳入時間範圍代替來源。

詳見 [RT205 規格](docs/modules/RPT/作業站時段產出看板_RT205.md) 與 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。

## 家用端 SD103 儲位基本資料 API（2026-11-27）

- [x] PPK／SSH 唯讀核對正式 `YMES.tblinvlocatorbasis` 與可信來源 DDL；欄位、型別、長度、NULL/default、複合 PK 一致，0017 已補來源預設值，不重建表或改正式資料。
- [x] 套用 migration 0084，只授予 `ymes_app` 儲位表 SELECT／INSERT／UPDATE／DELETE；既有 `tblinvinventorybasis` SELECT 權限沿用。執行前完整備份、SHA-256、migration checksum 及 `SET ROLE ymes_app` 權限／SQL EXPLAIN 記錄見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。EXPLAIN 未執行任何 DML。
- [x] 完成登入保護的限量清單、已核准庫存選項、新增、修改、刪除 API；複合鍵 CAS、稽核、容量精度驗證、來源狀態規則及隱藏 ERPNo 保留均已實作。現階段依使用者決定只要求登入，不檢查角色／SMD 功能權限。
- [x] 核准 API 會驗證目標狀態／DataStamp，但因正式 YMES 無已核實的 `INV LOCATOR` Issue/Job provider 映射，安全回 503 且不改資料；公司端需交付來源 provider／關聯 DDL／核准退回規則後再完成。
- [x] .NET 9 Release build 成功；image `ymes-api:sd103-locator-basis-20261127-a1`（`sha256:f8c8752f06eaa7e3cd0c4e3831b02da4caf84f9860988f8cb248256cdef514c1`）已部署，容器 healthy、readiness 200、匿名 options 401。只更新 YMES API service。
- [x] 正式 app-browser 登入後確認 `/YMES/SMD/Locators` 正常；清單 `[]`、已核准庫存 `[]`、新增表單和選擇器可開啟；未提交新增或修改正式資料。正式資料列及已核准 Inventory 皆無，寫入正向 CRUD 留待同步真實資料／核可 fixture 後驗收。
- [ ] 公司端提供 `LOCATOR BASIS` Issue/Job provider、映射、所需 DDL 及核准／退回通知規則；並 pull 後在 DEV mock 驗收 Add/Edit/Copy/Delete/Approve UI，確認 Production 端點與錯誤處理。詳 [公司端待辦](todolist_officepc.md)。

模組規則、端點與正式驗證詳見 [SD103 模組紀錄](docs/modules/SMD/儲位基本資料.md)。

## 家用端 SD101 工廠基本資料 API（2026-11-27）

- [x] 本機修復 `FactoryBasisMaster.vue` 對 reactive 表單複製 baseline 的 DataCloneError：四個字串欄位以物件複製保留獨立 baseline。隔離 app-browser 以 `developmentPreview=false` 走正式 API 分流、由記憶體假 API 攔截請求，驗證修改稽核資料、連續兩次 Apply 按鈕重設、複製 QA-COPY、新增 QA-NEW；目標 vue-tsc 通過。測試服務已停止，5186 無 listener；候選尚未部署，詳 [SD101 模組](docs/modules/SMD/工廠基本資料.md)。

- [x] 開始前 fetch GitHub `main` 並閱讀本待辦；依可信來源 DDL 唯讀核對正式 `YMES.tblsmdfactorybasis`，欄位、型別、長度、nullable/default 與 PK 一致，沒有重建表或改業務資料。
- [x] 套用 migration 0083，只授予 `ymes_app` 對既有工廠表 SELECT／INSERT／UPDATE／DELETE。執行前完整備份、SHA-256、migration checksum 及角色權限回讀見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 完成登入保護清單／options／新增／修改／刪除 API，含輸入驗證、伺服器稽核、IssueState 規則與 DataStamp CAS；目前不做角色或 SMD 功能權限檢查。簽核 endpoint 在來源 Issue/Job provider 未核實前回 503 且不改資料。
- [x] .NET 9 Release build 成功並部署 `ymes-api:sd101-factory-basis-20261127-a1`；正式容器 healthy、readiness 200、匿名 options 401。只更新 YMES API service。
- [x] 正式 app-browser 登入後驗證 `/YMES/SMD/Factories` 可載入、工廠清單 `[]`、`factoryNameEnabled=false`；未在正式庫新增測試資料。正式 CRUD 有效資料操作待正式資料同步／核可測試資料後再驗。
- [ ] 公司端交付 `funLoadSysActiveModule("IC_FT_PKG")` 的實際設定來源，以及 `FACTORY BASIS` Issue/Job provider、關聯映射、必要 DDL 與核准／退回通知規則；取得後完成設定接線及簽核 API。詳 [公司端待辦](todolist_officepc.md)。

模組流程、端點及待補來源詳見 [SD101 模組紀錄](docs/modules/SMD/工廠基本資料.md)。

## 家用端 SD105 區域庫房 API（2026-11-27）

- [x] PPK/SSH 核實 `YMES.tblsmdareainventory` 已依來源 DDL 建立且欄位、PK、nullable/default 一致；不重建表、不改任何業務列。
- [x] Migration 0082 僅授予 `ymes_app` 此表 SELECT/INSERT/UPDATE/DELETE；備份與 SHA-256 記錄於 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] SD105 登入保護 CRUD、區域配置選項、同 Base Area/Area 的唯一預設庫房與 DataStamp CAS 已完成；.NET 9 Release build 成功並部署 image `ymes-api:sd105-area-inventory-20261127-a1`。API healthy，readiness 200、匿名 401。
- [x] 正式 app-browser 驗證 `/YMES/SMD/AreaInventories` 頁面、options API 空回應與不存在 Base Area 的 layout 404；正式 `baseAreas`、`factories` 都是空清單，故新增/修改/複製/刪除無資料可做正向操作，未灌正式測試列。
- [ ] 正式有效 Base Area／AreaRelation 同步後，再請公司端從 UI 完成 SD105 CRUD 正向驗收；目前由公司端待辦追蹤資料同步及接線檢查。

模組行為、端點、欄位、來源差異及部署驗證詳見 [SD105 模組紀錄](docs/modules/SMD/區域庫房基本設定.md)。

## 家用端 RT201–RT203 作業站看板唯讀 API（2026-11-27）

- [x] PPK／SSH 以 ymes_app 唯讀核對 LotState／LotBasis／OP／Product live 欄位、SELECT 權限及現有索引；四組 SQL PREPARE／EXPLAIN 通過，未讀取 WIP 業務列，未新增 schema／索引。
- [x] 實作登入保護、參數化唯讀 /api/reports/op-state、op-state-breakdown、op-state-lots；要求明確 OP 清單並驗證存在，最多 100 OP、2,000 彙總群組、每頁 100 筆與 10,000 頁，Status 僅 0–3。Release build 成功，NU1900 僅為 NuGet 弱點來源連線警告。
- [x] .NET 9 Release 已發布為 `ymes-api:rt201-board-20261127-a1`（image `sha256:4eadbe4950b9710d2a046b6cace87ef686db2c31bf33e2094e553322851bb`）；正式 API healthy、readiness 200、匿名端點 401。已用 app-browser 登入驗證三個端點及非法 groupBy／Status／pageSize 防呆，均回預期 400。
- [ ] 正式正向資料列驗證待來源同步：live `YMES.tblopbasis` 目前 0 筆，無可用 OP，故無法在正式庫得到有效看板結果；不灌測試列。空結果及有效 OP 查詢待同步後補驗。
- [ ] 公司端以唯讀方式交付看板 Config／Content 原生 Oracle DDL、完整 columns／nullability／defaults、PK／unique／FK／indexes、HostName／PCNo／SetupType 及實際保存 scope；取得後再設計 user/device 設定 API。詳公司端待辦。
- [ ] 公司端將 RT201／RT202／RT203 DEV 畫面接到已部署 API；目前不改正式 UI，SetupType 1／2／3 設定仍待可信來源結構與 scope。
- [x] 登入驗證與有效 OP 清單限制已實作；目前系統沒有可信 per-user OP 權限來源，不能宣稱存在角色或單一 OP 權限隔離。

API 程式、部署及 browser 驗證詳見 [RT201 模組紀錄](docs/modules/RPT/作業站現況看板_RT201.md)。正式設定 CRUD 依賴公司端提供可信 Config／Content DDL 與儲存範圍；RT201–RT203 DEV UI 接線由公司端待辦追蹤。

## 家用端 RT410 設備稼動查詢 API（2026-11-27）

- [x] PPK/SSH 比對正式 schema 與來源 WP201／WP305 PostgreSQL CREATE-only refs；建立 0079 兩張空來源表、索引，授 `ymes_app` Area Relation／新表 SELECT；另套 0080 設備／LogGroupSerial 支援索引。兩次完整備份、SQL SHA、catalog／權限見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。未匯入或修改 MES 業務列。
- [x] 完成登入保護唯讀 `GET /api/reports/equipment-daily-utilization`；參數化日期、Area、Equipment、Chamber 條件；31 天／100 項條件／2,000 設備上限與穩定排序，回傳 state percentages、Moves、Loss、巢狀 Chamber。公司端已核對 WinForms/Core：legacy 主設備以 `EndTime <= queryEnd AND EndTime > queryStart` 篩選、Chamber 以 `StartTime <= queryEnd AND EndTime > queryStart` 篩選；API 目前兩者皆以半開區間重疊判斷，語意差異記入模組規格，是否刻意修正待家用端評估。
- [x] 複查修正 Moves SQL 多餘 SELECT；.NET 9 Release build 成功，正式 PostgreSQL 以 `ymes_app` 唯讀 `EXPLAIN` 驗證 Moves／狀態查詢欄位與計畫。部署 image a2；readiness 200、匿名 401、Demo app-browser 無命中 Chamber 查詢 200、超 31 天 400。a1 保留回復標籤，僅替換 YMES API。詳 [RT410 模組紀錄](docs/modules/RPT/設備稼動查詢_RT410.md)。
- [x] 公司端已接通正式 RT410 Vue 畫面及 Area／Equipment／State lookup API，保留 DEV 假資料；完整接線與待驗收項見 [公司端待辦](todolist_officepc.md)。
- [ ] 正式設備主檔目前沒有 active main equipment，兩張新 WIP 表沒有同步業務列；等資料來源同步後做設備／狀態／Moves 正向驗證，不在正式庫灌測試列。正向資料驗證前先決定 API 與 legacy Core 時間邊界差異的預期口徑。
- [x] RT410 API 以一般 fast-forward 推至 GitHub `main`，commit `efe5829`；同步紀錄 commit `1399151`，推送後 fetch 確認 `origin/main=1399151`，當時無公司端更新，接續核查 RT604／RT603 家用端 DDL 與 API 待辦。

## 家用端 RT603／RT604 共用 WIP 表（2026-11-27）

- [x] 可信來源已核實：WP101 提供 `TBLWIPLotBasis` Oracle DDL／PG CREATE-only；QC409 dependency 提供 `TBLWIPLotLog` Oracle DDL，repo 有 `mestest_wip_lot_log_create.sql`。正式 YMES 僅有 38 欄 `tblwiplotbasis`（`ymes_app` SELECT）；`tblwiplotlog` 與 `tblwipcont_materiallotcomp` 原本不存在。
- [x] 依可信 LotLog CREATE-only 套用 0081，建立空 21 欄 `tblwiplotlog`、來源 PK／兩個來源索引；`ymes_app` 僅 SELECT。完整備份、migration checksum、catalog／權限回讀見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。沒有新增／複製 MES 業務列。
- [ ] `TBLWIPCont_MaterialLotComp` 缺可信原生 DDL／metadata，正式 YMES 亦無此表。公司端須唯讀交付 Oracle DDL、欄位型別／精度／nullable/default、PK／unique／FK、index；詳 [公司端待辦](todolist_officepc.md)。取得後才建立來源空表與實作 RT603／RT604 API。
- [ ] 完成來源表同步並取得可用資料後，再做 RT603／RT604 正式 API 正向資料驗證。

## 家用端 RT501 生產批狀態查詢 API（2026-11-27）

- [ ] ProductVersion `A|a` 漏列的最小本機候選改用 ordinal 精確去重，LotNo 既有規則保留；真 MVC／source-link 參數解析＋記憶體替身修前重現、修後九項及獨立複審通過。app-browser 隔離假查詢驗 `A|a` 回兩版、`A|A|a` 去重後保留兩版；未連真 PostgreSQL、未正式部署。此修正不涵蓋 Lot／Customer 原鍵正規化及跨表 collation 風險，詳 [RT501 模組](docs/modules/RPT/生產批狀態查詢_RT501.md)。

- [ ] RT501 原始鍵碰撞已用隔離合成 PG 重現；本機新增未註冊精確鍵候選並完成 25 項測試、獨立靜態複審，以及 app-browser 隔離 GET-only 頁的版本 A/a、Lot／Customer 大小寫、RO 搜尋與格式防呆。測後 5196／15509 已停，合成資料、密碼及 log 已清理；現有正式 repository／API 未變。多值空白及分隔符相容、未覆蓋 join 碰撞、PG14 nondeterministic ILIKE `0A000`、原生契約、ACL／效能與正式驗收仍待處理；詳 [RT501 模組](docs/modules/RPT/生產批狀態查詢_RT501.md)。
- [ ] RT501 實際 Live Vue 的 Lot 大寫改鍵已在隔離假 API 重現；精確鍵 UI 候選已保存為 repo 獨立未接線檔，app-browser 與單元件型別檢查通過。假 API 回顯確認 ` ro% ` 實際送出 `RO%`；需與精確鍵 API 一起做真正 UI＋API／PG 整合驗證、處理相容性與安全發行，不可只上 UI。5198 已停止，詳 [RT501 模組](docs/modules/RPT/生產批狀態查詢_RT501.md)。
- [x] 依來源 PostgreSQL CREATE-only／Oracle DDL 與正式 catalog 核對；備份後套用 0078，只建立缺少的三張空狀態來源表、來源索引及 BaseLotNo 查詢索引，`ymes_app` 僅 SELECT。備份、SQL SHA 與 catalog 結果見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 完成登入保護、參數化唯讀 `GET /api/reports/confirm-lots`，固定 LotState 1 與 Status 0–5／11／12 數量條件；多值、pattern、分頁上限、空條件防呆及穩定排序已實作，正式 SQL `EXPLAIN` 通過。
- [x] .NET 9 Release 發布成功；正式 API image `ymes-api:rt501-20261127-a2` 已部署，readiness 200、未登入 401，舊 API image 保留 rollback 標籤。正式 app-browser 驗證成功／防呆回應；本機 DEV app-browser 完成 RT501 查詢、lookup、篩選、列選取、屬性視窗及 Close 操作。詳 [RT501 模組紀錄](docs/modules/RPT/生產批狀態查詢_RT501.md)。
- [x] 公司端已把正式 RT501 UI 接上登入保護報表及 Customer／Product／PS／OP lookup API，DEV 合成資料模式保留；分頁、條件及錯誤／空結果處理已寫入 `ConfirmLotLive.vue`。Runtime 驗收仍待公司端；正式庫目前無可用正向生產批列，不灌測試資料。
- [x] RT501 已以 fast-forward 推送 GitHub `main`，commit `ed645c9`；推送後 re-fetch 確認 `origin/main=ed645c95`，再依最新待辦接續 RT410。

## 家用端 RT412 設備 MTTR 統計表（2026-11-27）

- [x] 以正式 schema／來源 DDL 對照後，建立並套用 0077：只新建缺少的設備狀態控制、現況、歷程空表及來源索引，保留既有設備／區域主檔；`ymes_app` 僅 SELECT。備份與 SQL SHA 見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 完成登入保護唯讀 API `/api/reports/equipment-mttr-summary`；完成參數化篩選、台灣整日區間、366 日／條件值／2,000 台上限、Chamber 與來源 MTTR／MTBF／Availability 公式；SQL 於正式資料庫 `EXPLAIN` 通過。
- [x] .NET 9 Release build 與本機 DEV app-browser 操作驗收完成；DEV 使用合成資料，不能代替正式資料列驗收。
- [x] 以獨立 API image `ymes-api:rt412-20261127-a1` 部署並保留舊 `ymes-api` rollback container；readiness 200、候選未登入 401、正式登入查詢在缺少唯一故障設定時回預期 503，日期倒置與 367 日範圍均回 400。其他 Web／master Web／Nginx／專案容器未更動。
- [ ] `tbleqpstatecontrol` 尚無唯一故障控制值，狀態歷程亦未提供；請公司端唯讀提供原生 MES `ControlType='EQP Break Down'`、`ControlNo='BreakDown'` 的準確 `EquipmentState`／`StateName`，並確認可用狀態歷程已進入復刻庫後再驗證正式正向 MTTR 結果。不在正式資料庫灌假資料。
- [x] RT412 程式與維護文件以 fast-forward 推送 GitHub `main`，重新 fetch 確認 `origin/main=3102ea7`；依最新清單接續家用可做的 RT501。
- [ ] RT413 公司端規格與 DEV 頁已完成交接；OE 工單管理來源覆核已完成，公司端下一項為 RT414。

## 家用端最新整合與驗收（2026-11-26）

- [x] 合併公司端最新 `origin/main` `adf6831`，保留兩端歷史與待辦；RT411 DEV 頁面的 TypeScript 型別衝突已修正，避免字串片段 ID 繼承數字狀態 ID。
- [x] 完整 Web `vue-tsc`／Vite build 通過（1231 modules）；只有既有大型 bundle 提醒。
- [x] 本機開發區 Demo app-browser 驗證 RT411：選單入口、24 小時主設備查詢、Area 多選及篩選、狀態明細、超過 24 小時提示、Chamber 開關、子設備查詢及返回主設備均可操作。使用 DEV 合成資料，未呼叫正式 API 或修改資料。
- [x] 建立一般 merge commit `fc49b7a` 並正常快轉推送 GitHub；推送後重新 fetch，確認 `origin/main` 為 `fc49b7a` 並重讀本檔，接續 RT412 API。未使用 force push。

## 家用端 IV503 唯讀 API（2026-11-26）

- [x] 以可信 WP604／WP605 PostgreSQL CREATE-only refs 與已套用 migration `0074_inv_product_in_draft_schema.sql` 對照 FGD／SEMI Basis、Detail、Component 欄位及完整單號鍵；未新增 schema 或查改正式業務資料列。
- [x] 新增登入保護 `GET /YMES/API/api/inventory/product-in/logs` 與父單號限定的 `/logs/{productInType}/{productInNo}/details`。涵蓋 FGD／SEMI、VOID=-1、來源欄、ERP／取消欄、產品目前名稱、CreateDate／InputDate 含結束日範圍、穩定排序與分頁；空條件查詢拒絕，日期組合最多 366 天，Detail/Component 有列數上限。
- [x] DEV app-browser 以 Demo 驗證 IV503 查詢結果、FGD／SEMI 篩選、VOID、Clear、Lot 與 Component 顯示；另外核對 PM203／PM204 新增視窗及 PM105 備品群組路由，均正常。這是本機假資料 UI 驗收，尚非正式 API 資料列驗收。
- [x] .NET 9 API Release 與 Web `vue-tsc`／Vite build 成功；NuGet 弱點來源無法連線，出現 NU1900 警告，Web 有既有大 chunk 警告。app-browser 重驗單號、CreateDate／InputDate 含結束日、FGD／SEMI、VOID、明細／Component、Clear；瀏覽器錯誤／警告為空。
- [x] Production 部署獨立 API image `ymes-api:iv503-log-20261126-a1`；正式站 `/YMES/API` readiness 為 200，IV503 無登入回 401。只替換 `ymes-api`，舊容器保留為 `ymes-api-before-iv503-log-20261126-a1`，Web／master Web／其他專案與資料列未更動。
- [x] 正式 app-browser Demo 登入後，對 2026-11-25 及完整 366 日 CreateDate 範圍查詢均回 HTTP 200、合法 JSON、`totalCount=0`。正式庫沒有入庫單，Detail 正向資料列無法驗證；未建立測試資料。舊登入票證初次回 401，重新按 Demo 後查詢成功。
- [x] API／Web build 與 DEV 操作驗收見上項；瀏覽器 IV503 API 查詢沒有頁面／API 錯誤。
- [x] 已用一般 merge 整合家用 IV503、公司端先前交付與 `origin/main` `0e659e8`、`adf6831`；本次 Web build、RT411 DEV app-browser 操作驗收與 GitHub 正常快轉同步完成，細節見頂端最新驗收段。

## 家用端 IV304 支援表 schema（2026-11-26）

- [x] 以 PPK SSH 唯讀核對遠端 YMES schema catalog；確認六張已有可信 PostgreSQL CREATE-only references 的 WIP／MO 支援表在正式復刻庫不存在，且 schema 外無同名物件。沒有用查詢讀取或修改既有業務資料列；migration 前的完整備份含當時資料庫快照。
- [x] 依 WP201／WP604／OE references 新增並原子套用 migration `0076_inv_wip_return_support_schema.sql`，只建空表 `tblinvwipinventory_raw`、`tblinvsemiinventory`、`tblinvsemiinventorycomponent`、`tbloemomaterialstate`、`tbloemomtlstate_component`、`tbloemocomponent`；只授 `ymes_app` SELECT。備份、SQL SHA、欄位／PK／權限回讀見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 正式 app-browser Demo 登入並直達 `/YMES/INV/WipReturnConfirm`；route 正常載入明確的正式未開放 placeholder，無頁面錯誤。IV304 API／帳務沒有因此交付。
- [ ] 待公司端提供 IV304 Basis／Detail／Component、RAW Inventory／Locator／Component、`TBLINVWIP_RAW_COMPONENT`、`TBLINVTEMP_COMPONENT` 可核實原生 DDL／metadata；`tblinvlocatorbasis` 缺 `ymes_app` SELECT，Transaction State／Log 目前只有 SELECT，寫入權限等 transaction contract 確定後再最小授權。完成後繼續 IV304 查詢及單筆原子 confirm API，處理 State／DataStamp、來源可用量、MO ReleaseState、Locator、元件、交易流水、冪等與失敗可追蹤。


## 公司端最新交付：RPT RT412 設備 MTTR 統計表（2026-11-26）

- [x] 公司端已核對 `frmEQP_MTTRSummary`／Designer、`wsRPT.LoadEQPMTTRSummary` 與 `clsReport`，完成 DEV 查詢、Chamber 顯示、公式說明及 [RT412 規格 handoff](docs/modules/RPT/設備MTTR統計表_RT412.md)。
- [x] 家用端已依來源 DDL 對照 live schema／索引並完成唯讀 API；正式資料庫缺少唯一故障狀態設定，正向業務資料驗證待真實來源資料到位。詳見上方 RT412 進度與模組 MD。公司端不連 PostgreSQL。
- [x] RT412 後依 RPT 清冊下一項 RT413「設備 MTTR 統計表_以月份匯總」。

## 前項公司端交付：RPT RT411 每日設備稼動長條圖（2026-11-26）

- [x] 公司端已完成主／子設備 Form、Service、Core 核對、DEV Gantt 頁面及 [RT411 規格 handoff](docs/modules/RPT/每日設備稼動長條圖_RT411.md)。既有 DDL refs 已在 repo，未連 PostgreSQL、未做正式 API/schema、未 build／test／browser。
- [x] RT411 後續 RT412 已完成，下一項依清冊為 RT413。

## 前項公司端交付：RPT RT410 設備稼動查詢（2026-11-26）

- [x] 公司端已完成 Form／Service／Core 核對、DEV 假資料頁面及 [RT410 規格 handoff](docs/modules/RPT/設備稼動查詢_RT410.md)。
- [x] 已比對 MESTEST DDL refs 與 YMES live schema／索引並完成登入保護、參數化、查詢期間與回傳量受限的唯讀 API；主設備／子設備時間條件差異已記錄於模組文件，原生 Core 確認仍由公司端 RT410 待辦追蹤。勿在公司端連 PostgreSQL 或做正式 API/schema。
- [x] RT412 已接續完成；下一項依 RPT 清冊為 RT413「設備 MTTR 統計表_以月份匯總」。

## 前項公司端交付：RPT RT501 生產批狀態查詢（2026-11-26）

- [x] 公司端已完成 Form／Service／Core 核對、DEV 假資料頁面及 [RT501 規格 handoff](docs/modules/RPT/生產批狀態查詢_RT501.md)。Status=6 的註解與查詢條件差異已記錄。
- [x] 家用端已比對 WIP／inventory DDL refs 與 YMES live schema／索引，套用 0078 並部署受授權、參數化、有上限的唯讀 API；正式 UI 接線留給公司端待辦。

## 前項公司端交付：RPT RT604 物料用於元件查詢（2026-11-26）

- [x] 公司端核對 Form／Designer、物料與產品選取 Service、WIP 查詢 Service／Core；完成 DEV Material／Product No 雙模式、MaterialLot No 篩選、選取窗與 Grid 排序。[RT604 handoff](docs/modules/RPT/物料用於元件查詢_RT604.md)
- [x] 家用端已核實 WP101／QC409 的 Basis／LotLog refs 與 live catalog，套用 0081 建立空 `tblwiplotlog` 並限制 SELECT 權限；RT604 API 仍等缺少的 `TBLWIPCont_MaterialLotComp` 原生 DDL／metadata，細節見上方 RT603／RT604 最新進度及公司端待辦。Product No 在舊 Service 仍用 MaterialNo 欄位傳遞；不可猜 CREATE SQL。
- [x] RT501、RT410、RT411 已完成，下一項依 RPT 清冊為 RT412「設備 MTTR 統計表」。

## 前項公司端交付：RPT RT603 元件使用物料查詢（2026-11-26）

- [x] 公司端核對 Form／Service／Core，完成 DEV 假資料 Component No 查詢與 RT603 規格。[RT603 handoff](docs/modules/RPT/元件使用物料查詢_RT603.md)
- [x] 家用端已核實 WP101／QC409 的 Basis／LotLog refs 與 live catalog，套用 0081 建立空 `tblwiplotlog` 並限制 SELECT 權限；RT603 API 仍等缺少的 `TBLWIPCont_MaterialLotComp` 原生 DDL／metadata，細節見上方 RT603／RT604 最新進度及公司端待辦。來源 SQL 字串串接且空白 ComponentNo 會移除條件；不要照搬此行為或猜 CREATE SQL。
- [x] RT604 已接續完成；下一項依 RPT 清冊為 RT501「生產批狀態查詢」。

## 公司端最新交付：RPT RT204 產出看板時段主檔（2026-11-26）

- [x] 公司端核對 RT204 主／定義 Form、Service／Core；完成 DEV 四狀態時段主檔與 Add／Edit／Copy／Apply／Confirm、Approve、刪除／停用流程。[RT204 handoff](docs/modules/RPT/產出看板時段主檔_RT204.md)
- [x] 家用端已用 PPK／SSH 唯讀查正式 PostgreSQL catalog；YMES 與其他 schema 均沒有 tblRPTTimeStepBasis，repo 亦無可信 DDL，未猜建表。詳 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 公司端交付 tblRPTTimeStepBasis 原生 Oracle CREATE／完整欄位與鍵索引、FromTime／ToTime 型別及日期成分；取得後再建來源 migration，實作受授權參數化 CRUD 與交易式重疊核准 API。詳公司端待辦。
- [x] RPT 清冊下一項 RT501「生產批狀態查詢」。

## 前項公司端交付：RPT RT203 作業站現況看板_產品（2026-11-26）


- [x] 公司端核對 RT203 ProductNo Form／Designer、SetupType 3、RPT ProductNo Service／Core 與 WIP Lot Detail；完成 DEV ProductNo 系列堆疊、Queue／Run／Hold／Wait、共用數量軸、設定／刷新、放大、Lot Detail 與 Copy 模擬。[RT203 handoff](docs/modules/RPT/作業站現況看板_產品_RT203.md)
- [x] 家用端以本機開發區 Demo 從三層報表選單開啟 RT203；app-browser 驗證設定空選清單／更新週期防呆、套用 OP 設定、立即更新、雙擊放大、Lot Detail 排序及 Copy 提示。均為 DEV 假資料，不呼叫正式 API。
- [x] 合併後 Web `vue-tsc`／Vite build 通過；修正 RT207 圖表 `ChartSeries.key` literal type，只有既有大型 bundle 提醒。
- [x] 家用端已核對 YMES live schema／索引並完成登入保護、參數化 ProductNo 彙總與分頁 Lot Detail API，已部署及 app-browser 驗證範圍防呆；SetupType 3 設定仍待可信 DDL／scope，正式正向資料待來源同步。詳本檔頂端 RT201–RT203 進度。
- [x] RPT 清冊下一項 RT501「生產批狀態查詢」。

## 前項公司端交付：RPT RT202 作業站現況看板_產品類別（2026-11-26）

- [x] 公司端核對 RT202 ProductType Form／Designer、共用 SetupType 2、RPT `LoadBillBoard_OPState_PRDType` Service／Core 與 WIP Lot detail；完成 DEV 多 ProductType 系列堆疊 Queue／Run／Hold／Wait、共用數量軸、設定／刷新、放大、ProductNo 鑽取及 Lot Detail。[RT202 handoff](docs/modules/RPT/作業站現況看板_產品類別_RT202.md)
- [x] 家用端已核對 LotState／LotBasis／ProductBasis refs 與 YMES live schema、關聯及索引；共用看板 Config／Content DDL 未取得，沒有猜建表。
- [x] 家用端已部署登入保護、參數化 ProductType breakdown API，並以正式 app-browser 驗證範圍防呆；SetupType 2 設定仍待可信 DDL／scope，正式正向資料待同步。詳本檔頂端 RT201–RT203 進度。
- [x] RT203 公司端規格與 DEV handoff 已交付；RPT 清冊下一項 RT501「生產批狀態查詢」。

## 前項公司端交付：RPT RT201 作業站現況看板（2026-11-26）

- [x] 公司端核對 RT201 Form／Designer、共用看板 Setup／Child Form、RPT config／狀態／產品鑽取 Service／Core 與 WIP Lot detail；完成 DEV 狀態柱／圓餅、產品類別／編號鑽取、設定／刷新、放大及 Lot Detail。[RT201 handoff](docs/modules/RPT/作業站現況看板_RT201.md)
- [x] 家用端已核對 WIP LotState／LotBasis、OP、Product、Process、Customer DDL refs 與 YMES live schema／索引；共用看板 Config／Content DDL 未取得，沒有猜建表。
- [x] 家用端已完成登入保護唯讀 API、OP／status 驗證、分頁與筆數上限；正式部署及 app-browser 範圍防呆驗證完成。設定 scope 仍待可信 DDL／規則，正式正向資料待同步。詳本檔頂端 RT201–RT203 進度。
- [x] RT202、RT203 已完成，RPT 清冊RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RT207 作業站時段產出_趨勢圖（2026-11-26）

- [x] 公司端核對 TrendChart Form／Designer、共用 SetupType 5、config／summary／LotDetail Service／Core；完成 DEV 數量群組柱＋Yield 折線、共用數量軸、自動刷新、OP／字級設定、雙擊放大及右鍵 Lot Detail 假資料。[RT207 handoff](docs/modules/RPT/作業站時段產出趨勢圖_RT207.md)
- [ ] 家用端沿 RT205 摘要 API 複核動態時段、BelongDate、Yield 分子與 LotLog 時間範圍；確認同版 `tblWIPLotLog_Report` PostgreSQL schema／索引。repo 有 MESTEST LotLog DDL reference；`tblRPTTimeStepBasis`、`tblRPTBillBoardOPStateConfig`／Content DDL 與完整鍵索引未找到。
- [ ] 家用端沿 RT205 唯讀 `/api/reports/op-output-summary` 回傳 OP 時段數值／Yield，補受授權的 `/api/reports/op-output-lot-detail`，限制日期與筆數；確認設定 user/device scope 後提供 SetupType 5 設定 API 與可信 CREATE-only SQL。公司端未連 PostgreSQL、未實作正式 API/schema。
- [x] RT201–RT203 已完成，RPT 清冊RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RT206 作業站時段產出_良率儀表板（2026-11-26）

- [x] 公司端核對 Gauge Form／Designer、共用 SetupType 4 設定、RPT Service／Core；完成 DEV 圓形 Gauge、OP／時段排序、已開始時段 × OP 卡片及假資料刷新。[RT206 handoff](docs/modules/RPT/作業站時段產出良率儀表板_RT206.md)
- [ ] 家用端沿 RT205 查詢 API 確認 LotLog 的 Status／時間界線、time-step 真實班別／時區及 Yield 參數；提供 `tblRPTBillBoardOPStateConfig`／Content 與 `tblRPTTimeStepBasis` 同版可信 DDL／鍵索引，決定設定 user/device scope。
- [ ] 家用端共用 RT205 的參數化唯讀 `/api/reports/op-output-summary`；將 `nowTimeStep` × OP 展開 Gauge。固定 60／80 色階；批次取得 StdYield，但目前舊版不按它改色。
- [x] RT206 後已接續完成 RT207、RT201–RT203；RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RT205 作業站時段產出看板（2026-11-26）

- [x] 公司端核對 RT205 主看板／Setup／History Query、RPT Service／`clsReport` Core；完成 DEV 假時段看板、自動更新、OP／尺寸設定與指定日期歷史查詢。[RT205 handoff](docs/modules/RPT/作業站時段產出看板_RT205.md)
- [x] 2026-11-27 家用端只讀核對正式 catalog：LotLog、OP Basis、SysParameter 存在且 `ymes_app` 可讀；Step Basis 缺表、OPAttrib 已依可信 DDL 用 0086 建立空表。未讀業務列；LotLog 目前只見 RT410 `(loggroupserial,endtime)` 索引，相關來源及核對詳 [RT205 規格](docs/modules/RPT/作業站時段產出看板_RT205.md)。
- [ ] 待公司端交付 Step Basis 原生 DDL／鍵索引、LotLog 完整索引定義後，核 MESTEST 同版資料型別／時區／時段與時間邊界；查核 Core 重疊及零分母行為後，再定稿左閉右開切片並實作登入保護唯讀 `/api/reports/op-output-summary`。設定 API 另需可信設定 DDL 與 user／device scope，不信任未授權 PCNo。
- [ ] 家用端決定是否保存 per-user／device 看板設定；公司端 DEV 設定目前只存頁面記憶體。
- [x] RT205 後依清冊接續完成 RT206、RT207、RT201–RT203；RT603、RT604 已完成，下一項 RT501。

## 前項公司端交付：RPT RTB03 Wafer Map 電性測試圖表（2026-11-26）

- [x] 公司端核對 RTB03 inline Query／View、`COM_WaferMAPTestChartLib`、RPT／SYS Service、Industry_Base RPT／SYS Core，完成 Wafer Map DEV 查詢、多筆結果選取、多 Recipe 圓形 Map、四種統計值及 SVG 匯出。[RTB03 handoff](docs/modules/RPT/WaferMap電性測試圖表_RTB03.md)
- [ ] 核實 `TBLWIPRAWRECORD_<type>` 的 EDC owner／schema、座標／序號／動態 Recipe 數值欄型別與索引，確認 RawRecord 到 MES `TBLWIPLOTLOG_REPORT`／`TBLOPBASIS` 的跨庫查詢連線、join 基數及 Legacy Core 拼接問題。DDL 未驗證前不建立猜測性 CREATE。
- [ ] 若 YMES 可讀 EDC，實作以 Recipe basis metadata allowlist 產生動態欄、值參數化、限量分頁的唯讀 Record API 與批次 Map points API；核實 record 複合鍵、日期／點數限制與跨 EDC／MES 查詢方案。
- [x] RTB03 後依清冊接續完成 RT205；下一項為 RT206。

## 前項公司端交付：RPT RTB01 Wafer 電性數據運行圖

- [x] 公司端完成 RTB01 DEV EDC 查詢、CheckFlag 多選及序列圖；RawData／統計快照 DDL、Oracle metadata 與 EDC datasource handoff 見 [RTB01 規格](docs/modules/RPT/Wafer電性數據運行圖_RTB01.md)。RTB03 已接續完成。

## 前項公司端交付：RPT RTB02 Wafer 電性數據常態分析圖

- [x] 公司端完成 RTB02 Vue DEV 直方圖、統計摘要、量測明細與排除重算。[RTB02 handoff](docs/modules/RPT/Wafer電性數據常態分析圖_RTB02.md)
- [ ] RTB02 同樣需要核實 EDC RawData 及 `tblRPTEDCQCCalData`、`tblRPTNormalityChartData` schema；另確認圖表的統計資料是否需保存。

## 前項公司端交付：RPT RTS01 電性測試資料查詢

- [x] 公司端已核對 Industry_Base Form／Service／Core，完成 Vue DEV 與規格。[RTS01 handoff](docs/modules/RPT/電性測試資料查詢_RTS01.md)
- [ ] RTS01 動態 `TBLWIPTESTSUM_<type>`／History 欄位仍待核實 schema 與 metadata，沿用核准 Recipe metadata allowlist 原則設計 API。

## 前項公司端交付：PM507 故障維修登錄查詢（2026-11-26）

- [x] 公司端核對 `frmBreakDown_RepairQuery`、`wsPM.LoadBreakDown_RepairQuery`、`clsPMMaintanceLog.LoadBreakDown_RepairQuery`；完成設備多選、三組日期時間、狀態篩選和 13 欄 DEV 假資料結果。[PM507 規格與 API handoff](docs/modules/PM/故障維修登錄查詢_PM507.md)
- [x] Core UNION `tblPMEqpBreakDownState` 與 RepairLog／BreakDownLog 查詢分支，未選狀態代表全部；舊 Form 的 RepairStart To 誤傳 RepairEnd To，DEV 依欄位實作。
- [x] 家用端 2026-11-27 以 SSH 唯讀檢查正式 PostgreSQL YMES catalog，三表 `tblpmeqpbreakdownstate`、`tblpmeqprepairlog`、`tblpmeqpbreakdownlog` 均不存在，repo 也沒有可信 Oracle source DDL／metadata 或 PostgreSQL CREATE-only；未建立猜測性 schema。
- [ ] 公司端由 Oracle 唯讀交付三表完整 DDL／metadata、鍵與索引及 RepairLog 對 Breakdown 的一對多鍵；詳 [公司端待辦](todolist_officepc.md)。收到來源後再建立正式空表並提供可信 CREATE-only SQL。
- [ ] 家用端實作參數化唯讀分頁 `GET /api/pm/breakdown-repair-query`，保留空 `states[]` 查全部狀態與同一故障多筆維修列。
- [x] PM507 後依功能目錄接續 RPT RTS01、RTB02、RTB01、RTB03，均已完成；繼續盤點清冊下一個未復刻 FunctionKey。

## 前項公司端交付：PM506 設備保養效率查詢（2026-11-26）

- [x] 公司端核對 `frmPMPerformance`、`wsPM.LoadPMPerformance`／`LoadSingleTableDistinceData`、`clsPMPlanLog.LoadPMPerformance`；完成四組條件雙清單、兩組可選日期、工單類型及 12 欄 DEV 假資料效率結果。[PM506 規格與 API handoff](docs/modules/PM/設備保養效率查詢_PM506.md)
- [x] Core 合併已完工 PM Log current／history detail 與 WOType=1 Required history；Act Done 為 Release 至 Finished 小時數。舊 Core 的 WO Finished end-date 判斷誤讀 Estimated PM end，規格要求確認正式日期邊界。
- [x] 家用端 2026-11-27 以 SSH 唯讀核對正式 YMES catalog：`tbleqpequipmentbasis` 存在；`tblpmwodetail_his`、`tblpmfrequencybasis`、`tblpmwodetail`、`tblpmeqpmaintenanceplanlog`、`tblpmsopbasis`、`tblpmwobasis_his` 缺少，repo 無可信 CREATE DDL／metadata。未讀業務資料，未猜建表。
- [ ] 公司端唯讀交付上述六張 PM506 來源表的原生 Oracle DDL、欄位型別／nullable/default、PK/FK/索引及必要 owner/synonym metadata；收到後再比 live schema、建立空表並提供可信 CREATE-only SQL。詳 [公司端待辦](todolist_officepc.md)。
- [ ] 家用端實作參數化唯讀分頁 `GET /api/pm/performance` 與 `GET /api/pm/performance/filters`；不要採用舊 Core 對清單值的 SQL 字串拼接。
- [x] 當時依清冊接續的 PM507 已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM505 故障原因統計（2026-11-26）

- [x] 公司端核對 `frmBreakDownQuery`／Designer、`wsPM.LoadSumOfEQPBreakDown`、Equipment lookup 與 `clsPMMaintanceLog`，完成原因次數 Grid、圖表及 DEV 假資料頁。[PM505 規格與 API handoff](docs/modules/PM/故障原因統計_PM505.md)
- [x] Core 四表內連後依 BreakDownNo／Cause 計數；舊 Repair Time filter 實際比較 `RepairEndTime`。公司桌機受保護 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；公司端未連 PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認正式 YMES 缺少 `tblpmeqpbreakdownlog`、`tblpmeqpbreakdownlogdetail`、`tblpmeqprepairlog`、`tblpmbreakdownbasis`；repo 無可信 source DDL／metadata，未讀業務資料、未猜建表。
- [ ] 公司端由原生 Oracle 唯讀提供四表 DDL／欄位 metadata／PK-FK-indexes，確認 BreakdownSerialNo／BreakDownNo 關聯、RepairLog 一對多與原因狀態；詳 [公司端待辦](todolist_officepc.md)。來源到位後家用端才建空表及 API。
- [ ] 家用端實作參數化唯讀統計 API，確認 RepairLog 關聯不放大 Count，並提供可信 CREATE-only DDL。
- [x] PM507 已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM504 保養工單歷史資料查詢（2026-11-26）

- [x] 公司端核對 `frmPMWoHistory`／Designer、`wsPM.LoadPMWoBasis_His`／`LoadPMWoDetail_His`、`wsEQP.LoadEquipmentBasis`、`clsPMBasis`；完成設備／日期／類型篩選、主工單及點選後明細的 Vue DEV 假資料頁。[PM504 規格與 API handoff](docs/modules/PM/保養工單歷史資料查詢_PM504.md)
- [x] Core 由 `tblPMWOBasis_His`／`tblPMWODetail_His` 查詢；設備與兩組日期透過明細 WONo 子查詢限制主檔。公司桌機受保護 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；公司端未連 PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀核對正式 YMES，`tblpmwobasis_his` 與 `tblpmwodetail_his` 缺少；repo 無可信 source DDL／metadata，未讀業務資料、未猜建表。
- [ ] 公司端原生 Oracle 唯讀交付兩表完整 DDL／metadata／PK-FK-indexes，確認 WONo／WOItemNo、WOTYPE 與歷史保留；詳 [公司端待辦](todolist_officepc.md)。收到來源後家用端建空表、完成參數化分頁主查詢、延遲明細 API，核 Chamber 規則並提供 CREATE-only。
- [x] PM505–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM503 保養計劃歷史資料查詢（2026-11-26）

- [x] 公司端核對 `frmEQPMaintenancePlanHistory`／Designer、`wsPM.LoadMaintenancePlanLog` 與 distinct lookup、`clsPMPlanLog`；完成四組清單、Estimated PM Date、Execute State、唯讀歷史 Grid 的 Vue DEV 假資料頁。[PM503 規格與 API handoff](docs/modules/PM/保養計劃歷史資料查詢_PM503.md)
- [x] 來源查詢 `tblPMEQPMaintenancePlanLog` 並內連 Frequency／SOP 主檔，依 `CreateDate` 升冪。舊 Core 字串拼接 SQL；桌機受保護 Oracle profile 與可信 DDL／metadata 缺失，未猜 CREATE；公司端未連 PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認正式 YMES 缺少 `tblpmeqpmaintenanceplanlog`、`tblpmfrequencybasis`、`tblpmsopbasis`；repo 無可信 source DDL／metadata。三表已併入 [PM506 公司端 DDL 交付](todolist_officepc.md)，未讀業務資料或猜建表。
- [ ] 收到來源後家用端比對欄位、歷史表鍵／FK／索引／保留規則及狀態值，建可信空表，完成參數化分頁 `GET /api/pm/maintenance-plan-logs`；另核 PM501／PM502 共用查詢端點。
- [x] PM504–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM502 保養日曆設定（2026-11-26）

- [x] 公司端核對 `frmPMPlanCalendar`／`frmCustomAppointmentDialog`、`wsPM.LoadMaintenancePlan`／`LoadEQPPMPlanByEQPType`、`clsPMBasis`，完成 Vue DEV 類型／頻率／設備篩選、日／週／月行事曆、PM501 資料交接、唯讀事件及列印預覽。[PM502 規格與 handoff](docs/modules/PM/保養日曆設定_PM502.md)
- [x] 舊事件由 `PMEstDateTime` 建立 all-day appointment，Calendar 本身不寫計畫。桌機 Oracle profile 與可信業務表 DDL／metadata 缺失，未猜 CREATE；未連 PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認 `tbleqpequipmentbasis` 存在、`tblpmeqpmaintenanceplan`、`tblpmfrequencybasis`、`tblpmsopbasis` 缺少；repo 缺 PM 三表 trusted DDL。未讀業務資料、未猜建表。
- [ ] 公司端唯讀交付 `TBLPMEQPMAINTENANCEPLAN` 原生 DDL／欄位與鍵索引；Frequency／SOP DDL 與 PM506 共用公司交付項目。收到後家用端核 FK／欄位型別及 Chamber scope，建立可信空表並實作 PM501／PM502 共用限量參數化唯讀 API。
- [x] PM503–PM507 均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM501 設備保養計畫查詢（2026-11-26）

- [x] 公司端核對 `frmPMMaintenancePlanQuery`／`wsPM.LoadMaintenancePlan`／`clsPMBasis.LoadMaintenancePlan`，完成 DEV 三組篩選、日期條件、排序及 PM502 日曆資料交接。[PM501 規格](docs/modules/PM/設備保養計畫查詢_PM501.md)
- [x] 計畫／頻率／SOP 表 DDL／metadata 未核實，桌機受保護 Oracle profile 缺失，未猜 CREATE。
- [x] 家用端 2026-11-27 唯讀核對 YMES：設備主檔存在，PM Plan／Frequency／SOP 三表缺少，repo 無可信 source DDL；PM Plan DDL 已列於 PM502 公司待辦，Frequency／SOP 與 PM506 共用。未讀業務資料、未猜建表。
- [ ] 收到來源後的共用 PM501／PM502 空表與唯讀 API，追蹤於上方 PM502 家用待辦。

## 前項公司端交付：PM405 設備修復登錄（2026-11-26）

- [x] 公司端核對 THEIL Form／Def、客製 `UpdEQPRepairRegister`、標準待修查詢及故障／修復歷史寫入，完成 `function:PM:EQP REPAIR REGISTER` DEV 清單與登錄表單。
- [x] 新增 [PM405 規格與 API/schema handoff](docs/modules/PM/設備修復登錄_PM405.md)：記錄待修 State=1、PM402 active repair lookup、四張歷史表可見欄位及 EMS／通知流程。
- [x] 公司桌機受保護 Oracle profile 與四張歷史表可信 DDL／metadata 不存在，未猜型別／鍵或 CREATE；公司端未連 PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認 `tblpmeqpbreakdownstate`、`tblpmeqpbreakdownlog`、`tblpmeqpbreakdownlogdetail`、`tblpmeqprepairlog`、`tblpmeqprepairlogdetail`、`tblpmrepairbasis` 六表均缺少，repo 無可信 source DDL／metadata；未讀業務資料、未猜建表。
- [ ] 公司端原生 Oracle 唯讀交付六表完整 DDL／欄位 metadata／PK-FK-索引與關聯鍵；共用 Breakdown/RepairLog 表由 PM505／PM507 待辦集中索取，PM405 獨有 RepairLogDetail 詳 [公司端待辦](todolist_officepc.md)，RepairBasis DDL 與 PM402 共用。取得後家用端核 EMS／Chamber 邊界及交易方案，再建立可信空表與具冪等保護的正式 command API。
- [x] PM501–PM507 保養查詢均已完成；接著從功能目錄盤點下一項未復刻 FunctionKey。

## 前項公司端交付：PM404 設備故障登錄（2026-11-26）

- [x] 公司端核對 THEIL 客製 `frmEQPBreakDownRegister_THEIL_BU1`／Def、`wsTHEIL.wsPM` Add／Edit／Confirm、標準查詢／刪除／明細 Service 與 Core，完成 Vue DEV State=0 查詢、原因明細、Add／Edit／Copy／Delete／Confirm 假互動。
- [x] 新增 [PM404 規格與 API／schema handoff](docs/modules/PM/設備故障登錄_PM404.md)：記錄父表 `tblPMEQPBreakDownState`、子表 `tblPMEQPBreakDownStateDetail` 可見欄位、EquipmentNo 查重、DataStamp 未落實、父子非原子寫入、EMS／Chamber 更新及工程群組郵件流程。
- [x] 公司桌機受保護 Oracle profile 與可信 DDL／metadata 不存在，未猜欄位型別、PK／FK 或 CREATE；公司端未連 PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認 `tblpmeqpbreakdownstate`、`tblpmeqpbreakdownstatedetail` 均缺少，repo 無可信 source DDL／metadata；未讀業務資料、未猜建表。
- [ ] 公司端交付 StateDetail 原生 Oracle DDL／metadata；BreakdownState DDL 與 PM405／PM507 共用公司待辦。來源到位後家用端核序號產生器、`-9999`／DataStamp、設備狀態／Chamber 關聯，再提供可信空表與交易式、可重試 API。
- [x] 公司端接續 PM405「設備修復登錄」現已完成交接；下一項依清冊是 PM501「設備保養計畫查詢」。

## 前項公司端交付：PM403 設備與故障原因對應（2026-11-26）

- [x] 公司端核對 `frmEQPTypeBreakDownMap`／Def、`wsPM.Load/Add/Edit/DelEQPTypeBreakDownMap`、`clsPMBasis`／`clsBasis_UPD`，完成 `function:PM:EQPTYPE BREAKDOWN MAP` DEV 主從頁及新增／修改／刪除／複製。
- [x] 新增 [PM403 規格與家用端 API/schema handoff](docs/modules/PM/設備與故障原因對應_PM403.md)：記錄 `tblPMEQPTypeBreakDownMap` 可見欄位、複合鍵候選、DataStamp 更新、舊 Delete 未版本保護及 PM404 消費點。
- [x] 故障原因 picker 依舊 Service 預設 `IssueState=2`；PM404 依設備類型載入映射供使用者勾選。
- [x] 公司桌機受保護 Oracle attachment 不存在，repo 無可信映射表 DDL／metadata；未猜型別、約束或 CREATE。公司端未連 YMES PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認 `tblpmeqptypebreakdownmap` 與 joined `tblpmbreakdownbasis` 均缺少，repo 無可信 source DDL／metadata；未讀業務資料、未猜建表。
- [ ] 公司端原生 Oracle 唯讀提供映射表／原因主檔完整 DDL、metadata、鍵與 PM404 引用規則；已集中列於 [公司端 PM 主檔 DDL 待辦](todolist_officepc.md)。收到後家用端建空表並實作參數化、expected DataStamp API。
- [x] 當時公司端接續 PM404「設備故障登錄」；PM404、PM405 均已完成並交接，下一項依清冊是 PM501「設備保養計畫查詢」。

## 前項公司端交付：PM402 維修項目基本資料（2026-11-26）

- [x] 公司端核對 `frmRepairBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveRepairBasis`、`clsPMBasis`／`clsBasis_UPD`，完成 `function:PM:REPAIR BASIS` DEV 四狀態 CRUD／Copy／核准／停用。
- [x] 新增 [PM402 規格與家用端 API/schema handoff](docs/modules/PM/維修項目基本資料_PM402.md)，記錄 `tblPMRepairBasis`、RepairName 必填、DataStamp、IssueNo `REPAIR BASIS`。
- [x] 核對客製 PM405 設備修復登錄以 IssueState=2 載入 RepairNo／RepairName 候選；硬刪未傳 DataStamp、簽核完成／退回不更新版本／稽核。
- [x] 桌機受保護 Oracle profile 及 repo 可信業務表 DDL／metadata 均不存在，未猜型別／鍵或 CREATE；未連 YMES PostgreSQL、未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認 `tblpmrepairbasis` 缺少，repo 無可信 source DDL／metadata；未讀業務資料、未猜建表。
- [ ] 公司端原生 Oracle 唯讀交付 `TBLPMREPAIRBASIS` 欄位／PK-FK-indexes 及 PM405 引用；已集中列於 [公司端 PM 主檔 DDL 待辦](todolist_officepc.md)。收到後家用端建空表並實作參數化、DataStamp 併發安全與簽核 API。
- [x] 當時下一項 PM403「設備與故障原因對應」已完成；`PM_ACCPLAN` 同 FunctionKey 的功能已按 FunctionName／FormName 區別。

## 前項公司端交付：PM401 故障原因基本資料（2026-11-26）

- [x] 公司端核對 `frmBreakDownBasis`／Def、`wsPM.Load/Add/Edit/Del/ApproveBreakDownBasis`、`clsPMBasis`／`clsBasis_UPD`，完成 `function:PM:BREAKDOWN BASIS` DEV 四狀態 CRUD／Copy／核准／停用。
- [x] 新增 [PM401 規格與家用端 API/schema handoff](docs/modules/PM/故障原因基本資料_PM401.md)，已記錄 `tblPMBreakDownBasis` 欄位名、DataStamp、IssueNo `BREAKDOWN BASIS` 與 PM403／PM404 消費點。
- [x] 桌機受保護 Oracle profile 及 repo 可信直接表 DDL／metadata 均不存在，未猜欄位型別／鍵或 CREATE SQL；公司端未連 YMES PostgreSQL，未實作正式 API/schema。
- [x] 家用端 2026-11-27 以 SSH 唯讀確認 `tblpmbreakdownbasis` 缺少，repo 無可信 source DDL／metadata；未讀業務資料、未猜建表。
- [ ] 公司端原生 Oracle 唯讀交付 `TBLPMBREAKDOWNBASIS` 欄位／PK-FK-indexes 及 PM403／PM404 引用規則；已集中列於 [公司端 PM 主檔 DDL 待辦](todolist_officepc.md)。收到後家用端建空表，再實作參數化、DataStamp 併發安全及原子核准／停用 API。
- [x] 當時下一項 PM402、PM403 均已完成；PM404、PM405 亦已完成，公司端現接續 PM501「設備保養計畫查詢」。

## 前項公司端交付：PM303 保養工單完成與回報（2026-11-26）

## 公司端最新交付：PM303 保養工單完成與回報（2026-11-26）

- [x] 公司端核對 `frmPMWoFinish`／Def、`wsPM.RepayForWoDetail`、`clsPMBasis.RepayForWoDetail` 及完工後搬移歷史；完成 `/YMES/PM/WorkOrderFinish` DEV 逐項／整張回報與 SOP Detail。
- [x] 新增 [PM303 規格與家用端 API/schema handoff](docs/modules/PM/保養工單完成與回報_PM303.md)，記錄 WOStatus、PM PlanLog ExecuteState=4、整單完成歷史搬移、EQP／Chamber 狀態及舊日期檢查缺陷。
- [x] 桌機受保護 Oracle profile 不存在，PM303 直接表 DDL／metadata 未取得，未猜 CREATE；DEV 使用 localStorage，未連 YMES PostgreSQL、未實作正式 API/schema。
- [x] 家用端已於 2026-11-27 以 PPK／SSH 唯讀核對 PM303 live schema；工單、History、PlanLog、設備狀態表皆缺少，repo 無可信來源 DDL。詳本檔 PM301–PM303 查核段。
- [ ] 等公司端交付原生 DDL／metadata 後建立空表，再交易式更新明細與 PlanLog、原子歸檔已完成 History，並處理 EQP／Chamber 更新失敗。
- [x] 當時下一項 PM401 已完成；公司端接續 PM402「維修項目基本資料」。

## 前項公司端交付：PM302 保養工單下線（2026-11-26）

- [x] 核對 `frmPMWORelease`、`wsPM.ReleaseWoDetail`、`clsPMBasis.ReleaseWoDetail`；公司端完成 `/YMES/PM/WorkOrderRelease` DEV 查詢、主從 Grid、狀態篩選、SOP 檢視、Release／Release All。
- [x] 新增 [PM302 規格與家用端 API/schema handoff](docs/modules/PM/保養工單下線_PM302.md)。已記錄 PM Log／設備 PM 累計副作用、EQP 狀態更新分段及資料表待核項目。
- [x] 桌機受保護 Oracle profile 不存在，直接表 DDL／metadata 未取得，未猜 CREATE。DEV 使用 localStorage 假資料；公司端未連 YMES PostgreSQL、未實作正式 API/schema。
- [x] 家用端已於 2026-11-27 以 PPK／SSH 唯讀核對 PM302 live schema；工單、PlanLog、設備狀態及設備類型 SOP 對應表皆缺少，repo 無可信來源 DDL。
- [ ] 等公司端交付原生 DDL／metadata 後建立空表，再實作交易式冪等下線 API、PlanLog 與設備累計更新，定義 EQP／Chamber 狀態一致性。
- [ ] 當時下一項 PM303「保養工單完成與回報」現已完成；公司端接續 PM401「故障原因基本資料」。

## 前項公司端交付：PM301 開立保養工單（2026-11-26）


- [x] 核對 `frmPMWoBasis`／Create／Detail／SOP Detail、`wsPM`、`clsPMBasis`／`clsBasis_UPD` 與 `clsIssue`；完成 `/YMES/PM/WorkOrderBasis` DEV 主從查詢、PM 計畫選取開單、計畫移入 PlanLog、狀態簽核／刪除、未凍結明細編修與 SOP／工具／備品檢視。
- [x] 新增 [PM301 規格與家用端 API/schema handoff](docs/modules/PM/開立保養工單_PM301.md)。已記錄可見 PM Work Order、隱藏 Required Work Order 分頁、IssueState／WOStatus、EWyyMM#### 編號及計畫消耗交易要求。
- [x] 桌機沒有受保護 Oracle profile，repo 無可核實 PM Work Order／Plan Log DDL；未查 Oracle、未猜 CREATE。DEV 使用 localStorage 假資料，未連 YMES PostgreSQL、未實作正式 API/schema、未 build／test／browser。
- [x] 家用端已於 2026-11-27 以 PPK／SSH 唯讀核對 PM301 live schema；工單、History、計畫、PlanLog、設備類型 SOP 對應表皆缺少，repo 無可信來源 DDL。
- [ ] 等公司端交付原生 DDL／metadata 後建立空表，再交易式建立工單、明細、PlanLog 並消耗活動計畫；實作核准／下線及 DataStamp API。
- [x] PM301 與當時累積的公司端待同步工作已正常 commit/push，提交 `21cca14`。

## 前項公司端交接：PM204 設備定次定時保養設定（2026-11-26）

- [x] 公司桌機完成 PM204 `/YMES/PM/FixedTimesSetup` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/設備定次定時保養設定_PM204.md)：類型預設 CRUD／Copy／Delete、設備列修改、QtyType 次數／小時／分鐘及 SET 清單套用。
- [x] 已核對 `frmFixedTimesSetUp`／Def／Def_EQP、`wsPM`、`clsPMBasis`／`clsBasis_UPD`。TypeCode=1 是類型設定、TypeCode=0 是設備列；舊 SET 先刪子列再逐筆新增，未使用共同交易。
- [x] 桌機 Oracle profile 不存在，repo 無可核實 `TBLPMFIXEDTIMESPMBASIS` DDL／索引；未查 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live schema／migration 與 Oracle metadata；交易式實作設備類型預設、設備覆寫、QtyType、SET 重新套用、DataStamp 與參照驗證。關閉 AutoCreateWo 時明確清除舊 PMSOPNo。
- [ ] 桌機已 fast-forward 至 GitHub `origin/main` `02a4b1a`；公司端本機交付仍待靜態檢閱、正常 commit/push，需保留家用端修改且勿 force push。
- [x] PM301「開立保養工單」已完成；其後 PM302／PM303 已完成，當前下一項為 PM401（PM 設備維修；OE 分類的工單管理 OE201–OE209 已有規格）。

## 前項公司端交接：PM203 設備定量保養設定（2026-11-26）

- [x] 公司桌機完成 PM203 `/YMES/PM/FixedQuantitySetup` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/設備定量保養設定_PM203.md)：類型預設 CRUD／Copy／Delete、設備個別值修改及 SET 清單套用。
- [x] 已核對 `frmFixedQuantitySetUp`／Def／Def_EQP、`wsPM`、`clsPMBasis`／`clsBasis_UPD`。TypeCode=1 是類型設定、TypeCode=0 是設備列；舊 SET 先刪全部子列再逐筆新增，未使用共同交易。
- [x] 桌機 Oracle profile 不存在，repo 無可核實 `TBLPMFIXEDQTYPMBASIS` DDL／索引；未查 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live schema／migration 與 Oracle metadata；交易式實作設備類型預設、設備覆寫、SET 重新套用、DataStamp 與參照驗證。關閉 AutoCreateWo 時明確清除舊 PMSOPNo。
- [ ] 桌機已 fast-forward 至 GitHub `origin/main` `02a4b1a`；公司端本機交付仍待靜態檢閱、正常 commit/push，需保留家用端修改且勿 force push。
- [x] 當時下一項公司端 handoff 曾為 PM204，現已完成。

## 前項公司端交接：PM202 保養計劃變更（2026-11-26）

- [x] 公司桌機完成 PM202 `/YMES/PM/MaintenancePlanAdjust` DEV 月曆、查詢、改期及取消轉歷史互動；[模組規格/API-schema handoff](docs/modules/PM/保養計劃變更_PM202.md) 已記錄來源、表名與 API 建議。
- [x] 已核對 WinForms Form／Def／Designer、`wsPM`、`clsPMBasis`。舊 `MoveEQPMaintenancePlanToLog` 新增 PlanLog 後又刪除同 SerialNo 歷史列；正式取消必須用交易保留 `ExecuteState=0` 歷史並刪活動計畫。
- [x] 桌機 Oracle profile 不存在，repo 無可核實 Plan／PlanLog DDL；未查 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live PostgreSQL schema／migration、Oracle metadata、計畫及歷史 PK／索引／日期精度；建立設備＋日期有界查詢、併發保護改期、原子取消 API。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM203 與所有未推項目；勿 force push。
- [ ] PM202 完成後下一項曾為 PM203，現已完成。

## 前項公司端交接：PM201 設備保養標準程序（2026-11-26）

- [x] 公司桌機完成 PM201 `/YMES/PM/EquipmentTypeSopBasis` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/設備保養標準程序_PM201.md)：主檔查詢、CRUD／Copy、參照選擇、計畫轉歷史刪除、年度批次複製。
- [x] 已核對 WinForms Form／Def、`PM_EQPTypeSOPBatchCopy`、`wsPM`、`clsPMBasis`／`clsBasis_UPD`。PM201 沒有 IssueState／Approve；Plan Data／Plan Set 獨立畫面目前僅有 DEV 唯讀摘要，批次排程為近似模擬。
- [x] 桌機 Oracle profile 不存在、repo 無可核實 `tblPMEQPTypeSOPBasis` DDL；未連 Oracle、未猜 CREATE／輸出 credentials。
- [ ] 家用端核 live PostgreSQL schema／migration、Oracle metadata、年度／參照／計畫表關係；交易式實作版本化 CRUD、刪除轉歷史、頻率排程批次複製及逐筆結果。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM203 與所有未推項目；勿 force push。
- [ ] PM201 完成後下一項曾為 PM202，現已完成。

## 前項公司端交接：PM110 工具基本資料（2026-11-26）

- [x] 公司桌機完成 PM110 `/YMES/PM/ToolBasis` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/工具基本資料_PM110.md)：Tool Basis 四狀態 CRUD／Copy／Approve／Delete；PM108 Tool Used 下拉選單已讀取此頁假資料。
- [x] 已核對 `frmEQPToolBasis`／Def、`wsEQP`、`clsToolBasis`／`clsBasis_UPD`；IssueNo `TOOL BASIS` 控制 Active／Pending；硬刪未檢查 PM108 Tool Used 引用。
- [x] repo 有 `tbleqptoolbasis` provisional CREATE 草稿且欄位註解標示推測；桌機 Oracle profile 不存在，本輪未查 Oracle／未新增 CREATE SQL。
- [ ] 家用端核 live schema／migration、Oracle metadata、DataStamp／Issue/FK，處理 PM108 Tool Used 引用，建立參數化 bounded API 及正式 Issue workflow。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM110、PM201 與其餘待推項目；勿 force push。
- [x] PM201 完成時的下一項為 PM202；此段為當時快照，現 PM202、PM203 已完成、公司端續做 PM204。

## 前項公司端交接：PM109 標準作業程序（2026-11-26）

- [x] 公司桌機完成 PM109 `/YMES/PM/SopBasis` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/標準作業程序_PM109.md)：主檔四狀態 CRUD／Copy／核准／刪除、PM108 MaintenanceItem lookup、SOP 步驟明細 CRUD／Copy。
- [x] 已核對 `frmSOPBasis`／Def、SOP Detail／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；`SOP BASIS` IssueNo 控制 Active／Pending。SOP File Path 只儲存客戶端路徑字串；新增步驟序號 Service 轉整數，修改保留一位小數。
- [x] `tblPMSOPBasis`／`tblPMSOPDetail` 業務 DDL／metadata 未取得，公司桌機 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端核 live PostgreSQL schema／migration、主從 FK／複合鍵／序號精度、PM108 引用及硬刪／DataStamp；交易式處理主檔＋步驟 Copy／Delete，建立 bounded 參數化 API 與正式 Issue workflow；確認文件路徑或受控文件儲存策略。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM109 與其餘待推項目；勿 force push。
- [x] PM110 與 PM201 均已接續完成；此段為當時快照，現 PM202、PM203 已完成、公司端續做 PM204。

## 前項公司端交接：PM108 預防保養項目資料（2026-11-26）

- [x] 公司桌機完成 PM108 `/YMES/PM/MaintenanceItem` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/預防保養項目資料_PM108.md)：主檔四狀態 CRUD／Copy／核准／刪除及 Tool Used、Substitution Used 兩種明細 CRUD／Copy。
- [x] 已核對 `frmMaintenanceItem`／Def、兩種明細 Form／Def、`wsPM`／`wsEQP`／`wsSYS`、`clsPMBasis`／`clsBasis_UPD`；IssueNo `MAINTENANCE ITEM` 決定 direct Active／Pending。
- [x] 主檔硬刪 Core 同批移除 Tool／Substitution 明細；主檔複製的兩個子複製錯誤會被 Service 空 catch 吞掉。主檔任何狀態都能開明細編修視窗。
- [x] 三張表 DDL／metadata 未取得，公司桌機 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端核 live schema／migration、複合鍵與外部引用；交易內處理主子 Copy／Delete、父狀態、DataStamp／audit 與 Issue workflow。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM109 與其餘待推項目；勿 force push。
- [x] PM109「標準作業程序」已接續完成；目前下一項公司端 handoff 為 PM110「工具基本資料」。

## 前項公司端交接：PM107 預防保養維護方式設定（2026-11-25）

- [x] 公司桌機完成 PM107 `/YMES/PM/MaintenanceType` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/預防保養維護方式設定_PM107.md)：四狀態、MaintainNo 搜尋、保養方式 CRUD／複製／刪除／核准。
- [x] 已核對 `frmMaintenanceType`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；`MAINTENANCE TYPE` IssueNo 控制 direct Active／Pending；PM108 MaintenanceItem 會 Join 本表 MaintainNo。
- [x] 硬刪舊 Core 未查 PM108 等引用；業務 DDL／metadata 未取得，公司桌機 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端核 live schema／migration、MaintainNo 引用與硬刪政策；以參數化 bounded query、DataStamp＋audit 一致更新及正式 Issue workflow 實作 API。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM107 與其餘待推項目；勿 force push。
- [x] PM109「標準作業程序」已接續完成；下一項公司端 handoff 為 PM110「工具基本資料」。

## 前項公司端交接：PM106 工作形式設定（2026-11-25）

- [x] 公司桌機完成 PM106 `/YMES/PM/JobType` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/工作形式設定_PM106.md)：四狀態、PMJobNo 搜尋、工作形式 CRUD／複製／刪除／核准。
- [x] 已核對 `frmJobType`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；IssueNo `JOB TYPE` 無 mapping/detail 時直接 Active，有流程時進 Pending；表單多選逐筆操作遇錯停止，前面成功列不回滾。
- [x] `tblPMJobTypeBasis` 僅由導覽快照確認表名，業務 DDL／metadata 未取得；公司桌機 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端核 live schema／migration、PMJobNo 引用與硬刪策略；以參數化 bounded query、DataStamp＋audit 一致更新及 Issue workflow 實作正式 API。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對、保留家用端修改，再正常 commit/push PM101–PM106 與其餘待推項目；勿 force push。
- [ ] 下一項公司端 handoff：PM108「預防保養項目資料」。

## 前項公司端交接：PM105 備品群組資料（2026-11-25）

- [x] 公司桌機完成 PM105 `/YMES/PM/SubstitutionGroup` DEV 群組主檔／成員維護與 [模組規格/API-schema handoff](docs/modules/PM/備品群組資料_PM105.md)：GroupNo 搜尋、CRUD／Copy／Delete、同類別且 Active 的備品左右移動、完整成員清單儲存。
- [x] 已核對 `frmSubstitutionGroup`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；修改類別會清空成員；Core 檢查備品不可重複跨群組，但多群組確認重用 ActiveRow 成員清單且 Core 不檢查目標類別。
- [x] 舊 Copy 分開 Add group basis／Copy detail，Service 內層 catch 會吞掉 Core 複製例外；成員表 Edit 以刪除舊資料再全部重建方式更新。
- [x] 選單 snapshot 的 IssueTable 為 NULL；`tblPMSubstitutionGroupBasis`／`tblPMSubstitutionGroupDetail` 可信 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端核 live schema／migration、成員唯一性和 FK；交易內驗證備品 Active、類別一致、全域唯一，並確保 Edit Type／Copy／Detail Save／Delete 原子性。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對並保留家用端修改，再正常 commit/push PM101–PM105 與其餘待推項目；勿 force push。
- [ ] 下一項公司端 handoff：PM107「預防保養維護方式設定」。

## 前一項公司端交接：PM104 備品基本資料（2026-11-25）

- [x] 公司桌機完成 PM104 `/YMES/PM/SubstitutionBasis` DEV 主從頁與 [模組規格/API-schema handoff](docs/modules/PM/備品基本資料_PM104.md)：備品主檔四狀態、搜尋、CRUD／複製／核准／刪除，以及 VendorMap 複合鍵子表 CRUD。
- [x] 已核對 `frmSubstitutionBasis`／Def／VendorMapDef、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；硬刪會移除 VendorMap 與 SubstitutionGroupDetail；主檔複製及供應商映射複製分開呼叫，Copy Service 的內層 catch 可能吞掉映射複製錯誤。
- [x] PM103 與 PM104 的跨表 SubstitutionType／SubstitutionNo 共用 Property 唯一性檢查在 Core 都已註解；正式 schema/API 需在資料庫或交易內確保唯一。
- [x] 選單 snapshot 僅確認 FunctionKey PM104 與 `tblPMSubstitutionBasis` 導覽表名；Basis／VendorMap／GroupDetail 可信 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端核 PostgreSQL live schema／migration、VendorMap 複合鍵與 SubstitutionGroupDetail／其他引用；以單一交易處理 copy，核准／Active→Unused 使用 DataStamp，hard delete 明確檢查關聯並保留 audit。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對並保留家用端修改，再正常 commit/push PM101–PM104 與其餘待推項目；勿 force push。
- [ ] 下一項公司端 handoff：PM105「備品群組資料」。

## 前一項公司端交接：PM103 備品類別資料（2026-11-25）

- [x] 公司桌機完成 PM103 `/YMES/PM/SubstitutionType` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/備品類別資料_PM103.md)：SubstitutionType 查詢、四狀態頁籤、trim／uppercase、新增／修改／複製／刪除／核准假互動。
- [x] 已核對 `frmSubstitutionType`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；Issue Management 控制直接 Active 或 Pending，DataStamp 控制版本更新。
- [x] Core 原本檢查 SubstitutionType 不可與 `tblPMSubstitutionBasis.SubstitutionNo` 重複的程式已註解；選單 seed 只有主表名，實際 DDL／metadata 未取得，未猜 CREATE-only。
- [ ] 家用端核 live PostgreSQL schema、SubstitutionBasis／SubstitutionGroup／MaintenanceItem 等引用及跨表共用 Property key，交易式避免識別衝突並保護引用。
- [ ] 實作授權與 bounded paging 查詢、參數化 CRUD、IssueState workflow 狀態機及 DataStamp optimistic concurrency；批次操作需交易式回報。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對並保留家用端修改，再正常 commit/push PM101–PM103 與其餘待推項目；勿 force push。
- [ ] 下一項公司端 handoff：PM104「備品基本資料」。

## 最新公司端交接：PM102 備品供應商基本資料（2026-11-25）

- [x] 公司桌機完成 PM102 `/YMES/PM/SubstitutionVendor` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/備品供應商基本資料_PM102.md)：Vendor 四狀態主檔、Contactor `(VendorNo, ContactorName)` 複合鍵 CRUD／複製與 Email 預覽。
- [x] 已核對 `frmSubstitutionVendor`／Def／ContactorDef、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；Issue Management 會決定直達 Active 或 Pending。
- [x] 舊 Vendor hard delete 連刪 Contactors 與 `tblPMSubstitutionVendorMap`，Vendor copy 分為主檔 Add + contactor copy 兩呼叫；公司端規格交代原子交易及參照檢查。
- [x] 選單 seed 僅能確認 Vendor 主表名；三張業務表的可信同版 DDL／metadata 未取得，桌機受保護 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端先核三張 PostgreSQL live schema／migration，確定欄位、複合鍵、FK 及 VendorMap 刪除政策；再實作授權、bounded paging、版本更新、workflow 與交易式 copy/delete API。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對並保留家用端修改，再正常 commit/push PM101／PM102 與其餘待推項目；勿 force push。
- [ ] 下一項公司端 handoff：PM103「備品類別資料」。

## 最新公司端交接：PM101 頻率基本資料（2026-11-25）

- [x] 公司桌機完成 PM101 `/YMES/PM/FrequencyBasis` DEV 與 [模組規格/API-schema handoff](docs/modules/PM/頻率基本資料_PM101.md)：頻率代碼搜尋、四種狀態頁籤、FixedType 0–3、CRUD／複製／刪除／核准本機模擬。
- [x] 已核對 `frmFrequencyBasis`／Def、`wsPM`、`clsPMBasis`／`clsBasis_UPD`；版本更新依 FrequencyNo + DataStamp；簽核設定會決定 Pending 或直接 Active。
- [x] 選單 catalog seed 只有 `IssueTable='tblPMFrequencyBasis'` 導覽 metadata，無業務表欄位 DDL；公司桌機的受保護 Oracle profile 不存在，未猜 CREATE-only。
- [ ] 家用端核 PostgreSQL live schema／migration 是否已存在此表；缺表時只依已核實 DDL／欄位證據新增 CREATE-only migration，確認前不按程式使用欄位臆建 schema。
- [ ] 實作登入授權且 bounded paging 的查詢 API；新增／修改 DTO 驗證 FixedType 與 FixedTypeValue／Period 組合；修改與狀態命令以 FrequencyNo + DataStamp 做交易式 optimistic concurrency。
- [ ] 核實 Issue Management／現有 workflow 能力後，實作直接 Active 或送 Pending 的正式核准流程；刪除時 0／-1 硬刪、2 轉 -1、1 拒絕並檢查引用。
- [ ] 桌機 `.git` 唯讀恢復後 fetch 比對並保留家用端修改，再正常 commit/push PM101 與其餘待推項目；勿 force push。
- [ ] 下一步公司端掃描 PM 清冊尚未復刻且有可讀來源的功能。

## 最新公司端交接：IV602 不良品入庫（2026-11-25）

- [x] 公司桌機完成 IV602 /YMES/INV/ScrIn DEV 與 [IV602 規格](docs/modules/INV/不良品入庫_IV602.md)：State=0 草稿、Scrap／Component／FailBin 三種來源勾選、BookingFlag 模擬、State=-1 作廢與分種類明細。
- [x] 已核對 frmINVSCRIn／Def、wsINV／wsSYS、clsInventory；IV602 是草稿維護，IV601 才排 Source=40 交易並由下游 ExeSCRIn 過帳。舊作廢分批更新可能留下預約不一致，Component 編輯回選有完整鍵缺陷。
- [x] 四張 SCR In 單據表 DDL／metadata 沿 WP603 既有唯讀 MESTEST references；不得直接重建 live objects。IV601 三張 SCR Inventory 目標表的可信來源 DDL 仍待核。
- [ ] 家用端核 PostgreSQL live schema／migrations 後實作 API；按 SCRInNo 限制單頭明細，做 InventoryType 與來源預約檢查，新增／修改／作廢原子處理。Component 使用 (InventoryNo, LotSerial, ComponentNo) 完整鍵。
- [ ] IV601 Source=40 command 與 ExeSCRIn worker 過帳另做冪等、狀態／鎖定／失敗補償；不可把草稿或排程回應當庫存已入帳。
- [ ] 桌機 .git 寫入／auto-review 恢復後 fetch、比對並保留家用端變更，再正常 commit/push IV602 與所有待推內容；勿 force push。
- [ ] 下一步公司端掃描 INV 清冊其餘尚未復刻且有可讀來源的功能。

## 前一項公司端交接：IV601 報廢倉庫房資料（2026-11-25）

- [x] 公司端完成 IV601 /YMES/INV/ScrInventory DEV 與 [IV601 規格](docs/modules/INV/報廢倉庫房資料_IV601.md)：InventoryType=3 查詢、SCR Inventory Grid、Component／FailBin 子表、動態 Bin 欄、批次刪除與 SCR In 交易排程互動。
- [x] 已核對 frmINVSCRInventory／frmINVSCRInConfirm、wsSMD／wsSYS／wsINV、clsInventory。刪除鍵是 InventoryNo＋LotSerial；舊 Core 無狀態／預約檢查、無排序／分頁且 SQL 字串串接。
- [x] SCR In Confirm 只新增 Source=40 交易狀態並逐筆鎖 reverse state；不直接更新庫存。三張 SCR Inventory 表缺可信同版 Oracle DDL／metadata，未猜 CREATE SQL。
- [ ] 家用端核 live PostgreSQL keys；實作 Inventory ACL／bounded paging、父鍵限定 Component／FailBin、引用檢查與交易式刪除，SCR In 用冪等佇列命令並由下游執行過帳。
- [ ] 桌機 .git 寫入／auto-review 恢復後 fetch、比對並保留家用端變更，再正常 commit/push IV601 與其他待推項目；勿 force push。
- [ ] IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

> **注意：最新公司端 IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306／IV307／IV401／IV402／IV403／IV404／IV405／IV406／IV407／IV601／IV602 尚未推到 GitHub（2026-11-25）**。桌機工作樹有完整 DEV／規格／handoff；git add 因 .git 唯讀而失敗，git fetch origin 也被 auto-review 503 阻擋。家用端目前 pull 不到這些檔案。待桌機 Git 寫入與核准服務恢復後，先 fetch／比對並保留家用端變更，再正常 push；勿 force push。

## 最新公司端交接：IV406 半成品出庫單記錄（2026-11-25）

- [x] 公司端完成 IV406 `/YMES/INV/SemiOutLog` 唯讀 DEV 與 [IV406 規格](docs/modules/INV/半成品出庫單記錄_IV406.md)：單號／庫房／State／CreateDate／INVDate 查詢及 Basis／Detail／Component 展開。
- [x] 已核對 `frmINVSEMIOutLog`／Designer、`wsINV`／`clsInventory`。INVDate 依 `TBLINVTransactionLog.Source=21` 的 CreateDate 篩 TicketNo，與 ConfirmDate 是不同欄位語意。
- [x] IV406 沿 IV403 出庫 Basis／Detail／Component，沒有新表；桌機沒有受保護 Oracle profile，未取得 DDL／metadata，未猜 CREATE。舊 Core 無排序／分頁且未設條件可查大量資料。
- [x] IV405 `SEMI PRODUCT IN LOG` 選單已指向 IV503 共用 FGD／SEMI 入庫記錄頁，詳 [IV503 規格](docs/modules/INV/成品入庫單記錄_IV503.md)。
- [ ] 家用端核 live PostgreSQL，讓 INV Date 查詢以 Source=21 transaction Log/TicketNo 做參數化 EXISTS 篩選；實作 bounded paging、父單授權及 Component live key。
- [ ] 桌機 `.git` 寫入／auto-review 恢復後 fetch、比對並保留家用端變更，再正常 commit/push IV405／IV406 與其餘待推項目；勿 force push。
- [x] IV103「在製貨架基本資料」已完成；WAFERBANK vendor DLL 依先前決定跳過。IV601 已接續完成，IV602 已完成；下一步掃描 INV 清冊尚未復刻且有可讀來源的功能。

## 最新公司端交接：IV407 半成品進料單記錄（2026-11-25）

- [x] 公司端完成 IV407 `/YMES/INV/SemiInLog` 唯讀 DEV 與 [IV407 規格](docs/modules/INV/半成品進料單記錄_IV407.md)：外購 Source=0、SEMIInNo／庫房／狀態／建立與確認日期查詢、Basis／Detail／Component 展開。
- [x] 已核對 `frmINVSEMIInLog`／Designer、`wsINV`／`clsInventory`。InputDate 在舊 UI 顯示為 ConfirmDate；State=-1 顯示 Scrap；舊 Component relation 只用 `(SEMIInNo, LotNo)`。
- [x] 唯讀查詢沿 IV404 Basis／Detail／Component 表，不新增 schema。舊 Core 無排序／分頁，無條件可能讀取大量資料；正式 API 必須有授權、穩定排序及筆數上限。
- [ ] 家用端核 live PostgreSQL keys、日期型別與 IV404 schema；實作 Source=0 的分頁查詢及父單號 Detail／Component API，使用企業時區定義含結束日的日期範圍。
- [ ] 桌機 `.git` 寫入／auto-review 恢復後 fetch、比對並保留家用端變更，再正常 commit/push IV407 與其他待推項目；勿 force push。
- [x] IV406 公司端 DEV／規格已完成，詳上方交接；IV405 已接入 IV503 共用頁。

## 最新公司端交接：IV404 開立半成品進料單（2026-11-25）

- [x] 公司端完成 IV404 `/YMES/INV/SemiIn` DEV 外購 Source=0／State=0 草稿及 [IV404 規格](docs/modules/INV/開立半成品進料單_IV404.md)：單頭／明細 CRUD、Component 手動輸入、假 Unit Transfer、刪除確認。
- [x] 已核對 WinForms Form／BasisDef／DetailDef、`wsINV`、`clsInventory`／`clsBasis_UPD`。CustomerLotNo 寫為 LotNo／BaseLotNo；外購讀 Product 目前版；Component GoodQty 按 Unit Transfer，VB `CInt(Qty)` 必須等於 Component 列數。
- [x] IV404 只維護未確認草稿，正式確認、State／InputDate／庫存入帳由 IV401 `ExeSEMIIn` 負責；家用端需保持確認 API 為獨立交易流程。
- [x] `TBLINVSEMIInBasis/Detail/Component` 未取得同版 Oracle DDL／metadata，桌機受保護 Oracle profile 不可用；未猜 CREATE SQL。先核 live PostgreSQL schema，缺表才新增 CREATE-only migration。
- [ ] 家用端實作有 Function／Inventory ACL、bounded／參數化父單查詢與原子 CRUD，核 live PK/FK／nullable／DataStamp；確認 Product／Locator／Unit Transfer 的 schema 與 IV401 過帳一致性。
- [ ] 桌機 `.git` 寫入／auto-review 恢復後 fetch、比對並保留家用端變更，再正常 commit/push IV404 與其餘待推項目；勿 force push。
- [x] IV407 公司端 DEV／規格已完成，詳上方交接。正式查詢 API／live schema 核對待家用端。

## 最新公司端交接：IV403 開立半成品出庫單（2026-11-25）

- [x] 公司端完成 IV403 `/YMES/INV/SemiOut` DEV State=0 半成品出庫草稿、單頭／明細 CRUD、來源 Lot／Locator 假 Lookup、Component 整批帶入顯示及本機列印預覽；詳 [IV403 規格](docs/modules/INV/開立半成品出庫單_IV403.md)。
- [x] 來源已核對 `frmINVSEMIOut`／BasisDef／DetailDef、`wsINV` 與 `clsInventory`／`clsBasis_UPD`。草稿單號固定 State=0；Edit 檢查 DataStamp；MO 需 Material List／替代料；HaveLevel／HaveComponent Lot 鎖定數量，Component booking 使用完整 Inventory／Lot／Locator／Component key。
- [x] IV403 只建立待確認草稿；確認出庫與庫存扣帳是 IV401 開啟的 `frmINVSEMIOutConfirm` 獨立流程，正式 API 不可在草稿儲存時過帳。
- [x] Basis／Detail／Component 三表未取得可信同版 Oracle DDL／metadata，桌機受保護 profile 不存在；未猜 Create SQL。共用 SEMI Inventory／Component、Lot State 依 WP201／WP604／WP101 參考，仍需核 live PostgreSQL schema／key。
- [ ] 家用端先比對現有 live PostgreSQL table／migration，缺表再新增 CREATE-only；實作 Inventory ACL、bounded／參數化 query、State=0／DataStamp 檢查，以及含庫存預約與 MO 替代料驗證的原子 Detail API。
- [ ] 桌機恢復 Git 寫入／auto-review 後 fetch、保留家用端變更並正常 commit/push IV403 及其他未同步項目；勿 force push。
- [x] IV404 公司端 DEV／規格已完成，詳上方 handoff；其正式 API／schema 工作仍待收到可同步的規格及程式異動。

## 最新公司端交接：IV401 半成品庫庫房資料（2026-11-25）

- [x] 公司端完成 IV401 `/YMES/INV/SemiInventory` DEV 查詢、Component 優先／GoodBin fallback 明細；詳 [IV401 規格](docs/modules/INV/半成品庫庫房資料_IV401.md)。
- [x] IV402 `SEMI PRODUCT IN` 已指向 IV502 共用產品入庫 DEV 表單，詳 [IV502／IV402 規格](docs/modules/INV/開立成品半成品入庫單_IV502.md)；共用 Form 啟動仍預設 FGD，使用者可切換 SEMI。
- [x] 只查 IssueState=2／InventoryType=2 InventoryNo，Main `LocQty>0`；選列 Component 使用 InventoryNo／LotNo／LocatorNo，空 Component 才以 LotNo 讀 GoodBin。
- [x] 主表／Component／GoodBin DDL refs 沿 WP201／WP604／QC409；`TBLINVINVENTORYBASIS` 同版 Oracle DDL／metadata 缺失，未猜 CREATE。SEMI In／Out 是下游 IV404／IV403。
- [ ] 實作有 Function ACL、分頁上限及參數化查詢 API；核 live PostgreSQL schema／keys，確保 Component 使用完整複合鍵及 GoodBin Lot 授權範圍。
- [ ] 桌機 Git 寫入／auto-review 恢復後 fetch／比對並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306／IV307／IV401／IV402。
- [x] 公司端未連 PostgreSQL、未做 schema／migration、未實作正式 API 或部署。接著掃描 INV 清冊尚未復刻功能。

## 最新公司端交接：IV307 在製貨架歷程查詢（2026-11-25）

- [x] 公司端完成 IV307 `/YMES/INV/StockerHistory` DEV 查詢、WinForms／Service／Core 規格；詳 [IV307 規格](docs/modules/INV/在製貨架歷程查詢_IV307.md)。
- [x] 查詢條件為 Stocker／Lot／Carrier exact、可選 CreateDate 起訖；不勾 TimeInterval 會查全部。結果依 CreateDate 新到舊顯示 13 欄。
- [x] DetailLog 沿 WP902，Lot State 沿 WP101；Stocker Basis 同版 DDL／metadata 缺失，桌機 profile 不存在。未猜 CREATE SQL。
- [ ] 實作 ACL 保護、參數化、日期跨度限制、cursor/page 上限及 tie-breaker；核 live LotState key 防止 Join 重複，拒絕任意 XML `additional` 條件。
- [ ] 桌機 Git 寫入／auto-review 恢復後 fetch／比對並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306／IV307。
- [x] 公司端未連 PostgreSQL、未建 schema／migration、未實作 API 或部署。接續掃描 INV 清冊其他尚未復刻項目。

## 前項公司端交接：IV306 在製貨架查詢作業（2026-11-25）

- [x] 公司端完成 IV306 `/YMES/INV/StockerState` DEV 查詢、格位圖與 IV305 導頁；詳 [IV306 規格](docs/modules/INV/在製貨架查詢作業_IV306.md)。
- [x] 舊查詢可不帶條件查全部；LotNo contains、StockerNo／AreaNo／CarrierNo exact。Stocker／Area Lookup 只從現況結果 distinct，會漏空貨架。
- [x] Stocker State 沿 WP302；Stocker Basis／Detail 同版 Oracle DDL／metadata 缺失，桌機 profile 不存在，未猜 CREATE SQL。家用端需核 live PostgreSQL schema／migration，不能採 IV103 推測 CREATE。
- [ ] 實作登入／Function ACL 保護、參數化及分頁上限的列表 API；穩定排序並讓 State 與 Stocker Detail 格位定義合併，保留空格位。IV305 導頁的 StockerNo 只作 UI 初值，API 仍要重讀。
- [ ] 桌機 Git 寫入及 auto-review 恢復後，先 fetch／比對、保留家用端修改，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301／IV305／IV306。
- [x] 公司端沒有連 PostgreSQL、做 schema/migration、實作正式 API 或部署。IV307 已接續完成，詳上方最新交接。

## 最新公司端交接：IV305 在製貨架上下架作業（2026-11-25）

- [x] 公司端完成 IV305 `/YMES/INV/StockerManager` DEV Lot／Carrier 格位操作與 WinForms／Service／Core 核對；詳 [IV305 規格](docs/modules/INV/在製貨架上下架作業_IV305.md)。
- [x] 舊 StockOn／StockOff 會維護 `TBLINVSTOCKERSTATE` 與 `TBLINVSTOCKERDETAILLOG`；Stocker State 沿 WP302、DetailLog 沿 WP902、Lot／Carrier references 沿 WP101／Carrier。
- [x] 已記錄 Core 缺 QtyLimit 交易內重驗、Carrier 下架未查 Basis IssueState、Core Log 數量是格位內容筆數；正式端需要完整交易與事件可靠投遞。
- [x] `TBLINVSTOCKERBASIS`／`TBLINVSTOCKERDETAIL` 無可信同版 Oracle DDL／metadata，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 live PostgreSQL schema／migrations，確認格位 capacity／keys；API 在交易內重驗庫房／Lot／Carrier 狀態並原子寫現況與 Detail Log，Service EventLog 以 outbox／重送模式處理。
- [ ] 桌機恢復 Git 寫入及 auto-review 後，先 fetch／比較並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301／IV305。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。接著掃描其他尚未復刻且來源可用的 INV 功能。

## 最新公司端交接：IV301 在製品庫庫房資料（2026-11-25）

- [x] 公司端完成 IV301 `/YMES/INV/WipInventory` DEV 假資料四分頁、WinForms／Service／Core 核對及家用端 handoff；詳 [IV301 規格](docs/modules/INV/在製品庫庫房資料_IV301.md)。
- [x] 舊查詢必選 InventoryType=6／IssueState=2 庫房，提供 LotNo 前綴及可選 InputDate 範圍；四個 SEMI 分組按 Lot、Component State、GoodBin State 區隔。Component／GoodBin 點選載入明細。
- [x] 已記錄舊 SQL 字串串接、日期兩端同傳、GoodBin 僅用 LotNo 查及 Component 無 Locator 篩選；正式 API 要參數化、bounded paging、以 InventoryNo 與完整 live schema 鍵限定父子資料。
- [x] RAW／SEMI、Lot／Component、GoodBin、Material／Product 沿 WP201／WP101／QC409／MTL／PRD refs；InventoryBasis／SYSBin 同版 Oracle DDL／metadata 缺失，桌機受保護 profile 不存在，未猜 CREATE SQL。
- [ ] 家用端核 PostgreSQL live schema／migrations，確認 Inventory／Locator／Lot／Component／GoodBin 關聯及同一 Lot 跨庫房可能性；建立登入／Function ACL 保護的查詢 API。
- [ ] 桌機恢復 Git 寫入及 auto-review 後，先 fetch／比較並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01／IV301。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。公司端接著掃描其他尚未復刻且來源可用的 INV 功能。

## 最新公司端交接：IVB01 來料庫房管理（2026-11-25）

- [x] 公司端已完成 IVB01 `/YMES/INV/WaferReceiving` DEV 三層庫存／Lot／Wafer Test Summary、匯入／刪除假互動及 Industry Base WinForms／Service／Core 規格；詳 [IVB01 規格](docs/modules/INV/來料庫房管理_IVB01.md)。
- [x] 舊 Import 會依 Vendor AutoLoader mapping 讀 CSV／Excel，建立 State=2 MaterialIn、Raw／Locator／Component、TestSummary／Log；舊 Delete 會扣 Raw 數量並建立 State=2 MaterialReturn。
- [x] 已記錄 Core Component Join／Delete 未含 LocatorNo、Locator Capacity 只比較匯入數、SQL 字串串接與多列刪除可能部分成功；正式 API handoff 要依 live PostgreSQL 複合鍵與原子交易修正。
- [x] Industry Base Component、MaterialIn／Return、Temp_Component／動態 TestSummary DDL／metadata 缺失，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL；Raw／Locator 沿用 IV201 references。
- [ ] 家用端核 live PostgreSQL schema／migrations、動態 TestRecipe allowlist、MaterialIn／Return 關聯與交易紀錄；設計 upload→preview→commit 匯入與完整 Locator key 的自動退料命令。
- [ ] 桌機恢復 Git 寫入及 auto-review 後，先 fetch／比較並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209／IVB01。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。接續掃描其他尚未復刻且來源可用的 INV 功能。

## 最新公司端交接：IV209 庫存調整單記錄（2026-11-25）

- [x] 公司端已完成 IV209 `/YMES/INV/MaterialAdjustLog` DEV 唯讀查詢、WinForms／Service／Core 規格與家用端 API handoff；詳見 [IV209 規格](docs/modules/INV/庫存調整單記錄_IV209.md)。
- [x] 已核對單號／庫房／State、CreateDate 與 Source=3 INV transaction date 篩選、選列 Detail／Component；查詢與明細使用虛構假資料，不連正式 API。
- [x] 已記錄舊 Core 空父單號明細會讀全表、Component relation 僅以 MaterialNo 關聯，以及 Basis.ConfirmDate 不等於 Source=3 INV Date。
- [x] 調整 Basis／Detail／Component 同版 DDL／metadata 缺失，桌機受保護 Oracle profile 不存在，未連 Oracle 或推測 CREATE SQL；TransactionLog 沿用 WP605 reference。
- [ ] 家用端核 live PostgreSQL schema／migrations 與複合鍵，新增 ACL 保護、參數化／分頁列表 API，Detail 必須要求有效 MaterialAdjustNo 並用完整鍵載入元件。
- [ ] 桌機恢復 Git 寫入及 auto-review 後，先 fetch／比較並保留家用端變更，再正常 commit/push IV503／IV212／IV204／IV209。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。接續項目由清冊中尚未復刻且來源可用的 INV 功能決定。

## 最新公司端交接：IV204 開立庫存調整單（2026-11-25）

- [x] 公司端已完成 IV204 `/YMES/INV/MaterialAdjust` DEV 假資料、WinForms／Service／Core 規格與家用端 API/schema handoff；詳見 [IV204 規格](docs/modules/INV/開立庫存調整單_IV204.md) 及 [公司端交接檔](docs/CODEX_HANDOFF_OFFICEPC.md)。
- [x] DEV 提供 State=0 主／明細維護、數量調帳／儲位調撥、批次／Locator 假 Lookup、DiffQty、Copy 及 Component 子列。本頁僅 localStorage 假資料，不執行正式過帳。
- [x] 已核對 IV204 是草稿建立／維護；真正調整由 IV201 Source=3 確認。舊 Core 目的容量比較僅首筆 OrgQty vs 整數 Capacity；MaterialOut 守門範圍過廣、Component 關聯及刪除不完整，正式端須重驗與原子交易。
- [x] 調整 Basis／Detail／Component、Raw Inventory／Raw Component、MaterialOut 同版 DDL／metadata 本 repo 缺失，桌機受保護 Oracle profile 不存在，未猜 CREATE SQL；LocatorBasis 沿用既有 references。
- [ ] 家用端 pull 後核 live PostgreSQL schema／migrations，確認完整鍵、FK／精度及索引；實作父單號限定、參數化、bounded paging 的草稿 API，server 端重讀庫存並計算 OrgQty／DiffQty，以版本保護 Basis／Detail。
- [ ] IV201 Source=3 正式過帳須在單一交易重驗庫存、未確認領料、容量與單據狀態，更新 Raw CurQty／LocQty、儲位及 Component／Transaction Log；以 idempotency key 避免重送過帳。
- [ ] 桌機恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比較遠端並保留家用端工作，再正常接收 IV503／IV212／IV204 commit/push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。公司端下一項依清冊為 IV209「庫存調整單記錄」。

## 最新公司端交接：IV212 回溫回冰作業(膠)（2026-11-25）

- [x] 公司端已完成 IV212 `/YMES/INV/RawAcclimation` DEV 查詢、批次 Warm Up／Cool Down 假互動與 WinForms／Service／Core 規格；詳見 [IV212 規格](docs/modules/INV/回溫回冰作業_IV212.md) 及 [公司端交接檔](docs/CODEX_HANDOFF_OFFICEPC.md)。
- [x] 已核對 GumMaterialType／MATERIALMULTITIMECTRL、核准物料類別、FROZENMIN、設備上料 QTY、REFROZENFLAG／回冰上限及 Raw／RawLog 更新行為；DEV 操作只更新頁面記憶體。
- [x] Raw／Gum 設定／Equipment State 沿用 WP201／MTL master／WP301 references；`TBLINVWIPINVENTORY_RAWLOG` Oracle DDL／metadata 已於 2026-12-01 由 MESTEST 唯讀取得，見 `database/reference/mestest_wip_wp301_rawlog_*`。
- [ ] 家用端 pull 後核 PostgreSQL live schema／encoding／migration 與 RawLog 欄位、PK／index；以登入及 Function ACL 保護 query／操作，採完整 `(InventoryNo, MaterialNo, MaterialLotNo, LocatorNo)`、參數化查詢、狀態版本及 operation ID，在單一交易寫 Raw／RawLog 並回傳逐列結果。
- [ ] 定義 MaterialNo 專屬 TBLMTLTYPEACCLIMATION 設定優先於 `'*'` 通用設定；操作前在 server 重讀物料核准、凍結時數、設備剩餘 QTY 與回冰限制。API 不可沿用舊 Core 缺 LocatorNo、無版本檢查的更新。
- [ ] 桌機恢復 `.git` 寫入及 auto-review 後，fetch origin/main、比較 remote 並保留家用端工作，再接收 IV503／IV212 正常 commit/push。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。IV204 已接續完成，目前公司端下一項依清冊為 IV209「庫存調整單記錄」。

## 前一項公司端交接：IV503 成品入庫單記錄（2026-11-24）

- [x] 公司端已完成 IV503 `/YMES/INV/ProductInLog` 唯讀 DEV、WinForms／Service／Core 規格與 handoff；詳見 [IV503 規格](docs/modules/INV/成品入庫單記錄_IV503.md) 及 [公司端交接檔](docs/CODEX_HANDOFF_OFFICEPC.md)。
- [x] 查詢同時涵蓋 FGD／SEMI Basis，提供單號、目的／來源庫房、State、CreateDate、InputDate 條件及選列 Lot／Component 明細；Form 類型 Radio 僅本機篩選結果，沒有 Source 條件或寫入功能。
- [x] FGD／SEMI Basis／Detail／Component DDL 沿用 WP605／WP604，Inventory／Product／ComponentProperty 沿用既有 refs；未新增 DDL，桌機未連 Oracle 或 PostgreSQL。
- [ ] 家用端 pull 後核對 references、PostgreSQL live schema／migrations 與 FGD Detail／Component 複合關聯鍵。實作登入及 Function ACL 保護的參數化唯讀列表／明細 API，提供穩定排序、日期跨度限制、分頁與最大列數；Detail 必須要求有效 ProductInType 與父單號。
- [ ] API 應將 InputDate 清楚呈現為來源欄位（Web 標籤可稱 ConfirmDate），保留 FGD ERP／取消欄位及 SEMI null；VOID 使用 State=-1。舊 Core 空單號可回全表，正式 API 不得重現。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。IV212 已交付；目前下一項依清冊為 IV204「開立庫存調整單」。

## 家用端 IV501 唯讀 API（2026-11-26）

- [x] 再次 fetch GitHub `origin/main`；截至 `29c0f98` 沒有新公司端提交，家用分支與 `origin/main` 一致。
- [x] 依已核對的 IV501／0074 結構新增登入保護、只讀 API：成品庫房 lookup、`LocQty>0` 成品庫存分頁與完整主鍵 Component／Good Bin 明細、`State=0 && ToERP<>1` FGD In 待確認分頁及單號限定 Detail／Component。頁面參數化、排序、分頁與列數上限均在伺服器端執行；沒有寫入庫存或單據。
- [x] 本機 .NET 9 build、Web build 成功（NuGet 弱點來源不可達有 NU1900 警告；Web 有既有 bundle-size 警告）；正式 API／UI 已接線並部署為 `iv501-read-20261126-a1`。首次正式頁檢查發現 `ymes_app` 對既有 `tblinvinventorybasis` 缺 SELECT，已完整備份後以 0075 migration 只補 SELECT，未改 schema 或資料列；備份與 checksum 見 [DATABASE_CONNECTION.md](docs/DATABASE_CONNECTION.md)。
- [x] app-browser Demo 登入正式站並檢查 IV501 兩個分頁與查詢操作：入庫待確認 0 筆、唯讀提示正常；庫房 lookup 無可選資料，未選庫房時 Query 正確提示必選，無 API 服務錯誤。因正式環境沒有可選庫房／待確認單據，無法驗證庫存列、Component 或 Bin 明細。
- [x] 核對現行登入與 API 授權規範：controller 使用共用 cookie `[Authorize]`；認證文件明載目前沒有角色／FunctionKey 對照來源，且先前已將角色權限排除在此階段範圍外，因此不臆造 IV501 特殊 ACL。未來有統一角色／功能授權來源時再擴充。
- [ ] Good Bin API 暫回傳原始 `bin1`–`bin8` 數值欄及 `TBLSYSBIN` 定義；待公司端確認 `BinNo` 到 Good Bin 欄位的舊系統對應後，再接動態標籤。
- [ ] IV501 Source=30 原子過帳仍獨立待完成；實作前需完成過帳交易／冪等／Lot／Component／Locator capacity 邊界及回復策略，不可用無業務資料的正式環境試寫。

## 家用端同步與 IV502 驗證（2026-11-25）

- [x] Fetch 並正常快轉整合 GitHub `origin/main` 至 `7de147c`；包含公司端 IV206／IV210／IV211／IV302–304／IV310／IV501／IV502 交接。家用端完成結構／瀏覽器修正（`03805fd`）、IV502 列表／父單明細 API（`eb1e491`）及來源 Lot／Component lookup（`4d6423b`）後，以一般 fast-forward 推到 `main`；push 後 fetch 確認 `origin/main` 相同，沒有覆蓋兩端提交或 force push。
- [x] 本機 `npm run build` 成功；DEV app-browser 使用 Demo 登入，確認庫存管理三層選單、IV502 FGD／SEMI 切換、草稿查詢、新增／編輯／作廢、列印預覽及 FGD 完整包裝守門。曾發現 Add 在改 BookingFlag 後才重算選取清單，造成單據無明細；修正為先快照選取 Lot，再更新預約。半成品新增重驗為 1 Lot，編輯、作廢、查詢與列印均通過，FGD 未選齊包裝會拒絕、選完整包裝後建立 2 Lot；已 Reset DEV 回初始假資料。這些只驗證瀏覽器本機 DEV，不是正式 API／帳務驗收。
- [x] 以 PPK SSH 唯讀查 YMES PostgreSQL `YMES` schema catalog；未查業務列、未變更資料。已存在 `tblinvinventorybasis`、`tblinvlocatorbasis`、`tblinvtransactionlog`、`tblinvtransactionstate`、`tblwiplotbasis`、`tblwiplotstate`。IV501／IV502 相關 live 缺表包括 `tblinvfgdinbasis`、`tblinvfgdindetail`、`tblinvfgdincomponent`、`tblinvsemiinbasis`、`tblinvsemiindetail`、`tblinvsemiincomponent`、`tblinvwipinventory_semi`、`tblinvwipinventory_component`、`tblprdpackingrulebasis`、`tblsysbin`、`tblinvfgdinventory`、`tblinvfgdinventorycomponent`、`tblwipgoodbinstate`、`tblwipmolinepackrelation`、`tblwipreversehistory`。`tblinvfgdinventorybin` 在 live 與 Oracle MESTEST 均未找到，不得臆造或建立。
- [x] 已將 live 確認缺少且有可信來源的 15 張 IV501／IV502 共用表整理為 forward migration `0074_inv_product_in_draft_schema.sql`／空表安全 rollback；依 WP604／605、WP201／603、WP601／PRD112、WP215 與 QC409 source refs 保留原生欄位、鍵、預設值與索引。另補 `TBLWIPGOODBINSTATE` PostgreSQL CREATE-only；不建立 Oracle MESTEST 未找到的 `TBLINVFGDINVENTORYBIN`。
- [x] 重新核對 15 張目標表與 3 個 index 名稱均缺少／無衝突後完成同機完整備份與 `pg_restore --list`；已套用 0074 並經 PostgreSQL 獨立讀回核對欄位數、PK、索引及 `ymes_app` 權限。資料庫業務列沒有讀取或匯入，migration 建立的表均為空；備份與 checksum 詳 [DATABASE_CONNECTION.md](docs/DATABASE_CONNECTION.md)。
- [x] 新增登入保護的 IV502 分頁列表與父單號明細唯讀 API：預設 FGD／State=0／Source=1，每頁上限 200；Detail 必填父單號並限制 2,000 筆、Component 限制 5,000 筆。本機 .NET 9 build 成功，尚未部署或接正式 UI。
- [x] 新增登入保護的 IV502 來源 Lot／Component lookup：核對來源庫房 InventoryType=6／IssueState=2、Lot Qty>0 與 BookingFlag，回傳 LotStamp、LotState、PackingLevel 及 Component 可選狀態；編輯只放行本單既有預約。最多 1,000 Lot／5,000 Component，跨 Locator Component 歧義時拒絕。本機 .NET 9 build 成功，尚未部署或接正式 UI。
- [ ] 實作 IV502 草稿 Create／Edit／Void API；單一交易重驗 Qty、BookingFlag、Lot／Component 狀態、完整包裝、DataStamp，維護來源預約與 ReverseHistory。先補齊公司端待辦列出的 serial rule／包裝關聯／歷程來源證據，再完成 API 前端接線與遠端驗收。
- [ ] IV501 Source=30 正式過帳 API、IV502 草稿 API 與 IV304 退料確認仍未完成；公司端缺少的 IV302–304 原生 DDL 已列入 `todolist_officepc.md` 明確補件清單。正式部署／DB 寫入驗收未完成。


## 最新公司端交接：IV502 開立成品／半成品入庫單（2026-11-24）

- [x] 公司端已完成 IV502 `/YMES/INV/ProductIn` DEV 草稿 CRUD、WinForms／Service／Core 規格與 handoff；詳見 [IV502 規格](docs/modules/INV/開立成品半成品入庫單_IV502.md) 及 [公司端交接檔](docs/CODEX_HANDOFF_OFFICEPC.md)。
- [x] 已核對 FGD／SEMI Basis、Detail、Component 與來源 WIP Semi／Component 的新增、編輯、作廢及 BookingFlag；FGD 包裝須完整選取最高層所有子 Lot，SEMI 不接受有 PackingNo 的 Lot。
- [x] FGD／SEMI 入庫表沿用 WP605／WP604，來源／Lot／Package／ReverseHistory／Locator 使用 WP201／603／101／215／601／PRD112 refs；家用端已核 live PostgreSQL 並以 0074 建立 15 張缺少的空表，備份與結構／權限回讀記錄見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。`TBLINVFGDINVENTORYBIN` 不存在於 MESTEST，未建立。
- [ ] 實作登入保護的限量列表、父單號限定 Detail／Component、草稿新增／編輯／作廢 API，依 FunctionKey／權限策略檢查登入功能授權；目前資料表雖就緒，正式 API 尚未接線。
- [ ] 建單／編輯交易內重讀來源 Lot 與 Component、檢查 Qty>0／BookingFlag=0／庫房類型／完整包裝、以 DataStamp 原子更新 Basis／明細／預約／reverse history；作廢只設 State=-1 並解除預約，保留 Basis／Detail／Component。
- [ ] IV502 只建立草稿，不扣來源數量或增加目的庫存；實際確認由 IV501 Source=30 執行。詳細交易與表清單見 IV502 模組規格。
- [x] 公司端未連 PostgreSQL、未新增 schema／migration、未實作正式 API、未部署、未執行 build/test/browser。公司端下一項依清冊為 IV503「成品入庫單記錄」。

## 家用端同步狀態（2026-11-24）

- [x] 正常 merge GitHub 公司端交付 `12bb440`（IV203）、`c48f855`（IV208）、`0160bfb`（IV205），並將家用整合版 `9884fab` 快轉推至 `main`、讀回一致；保留本機 WP508 排版修正與 migration `0073`，未覆蓋任何一端工作、未 force push。
- [x] YMES PostgreSQL migration `0071` 已建立 QC501 群組明細 lookup 表並只授予 `ymes_app` SELECT；備份與結構核對紀錄在 SC501 模組文件。
- [x] SC501 正式 lookup API／頁面已建置並部署為 `sc501-setup-20261124-a2`；API readiness、未登入 401、頁面 200 與正式資料空結果已核對。app-browser 曾完成主要表單互動，但原生確認視窗後輸入控制失效；正式頁可讀、後續 Add／選單點擊均無動作，console 無錯誤，需待控制恢復再補驗刪除確認。
- [x] SC402 查詢 API 已由 `sc402-query-20261124-b3` 提供；SC402 正式 ERF Info 五頁及附件唯讀下載接上 WP508 共用 API，版本 `wip-erf-info-20261124-a1` 已部署。正式唯讀查詢 0 筆；因來源沒有業務列，ERF Info 明細與實際附件下載尚無法做正向驗證。Function ACL 仍依安排暫緩，端點要求登入。
- [x] SC401 正式頁已接入共用 ERF Info 五頁與附件唯讀下載；Web-only release `sc401-info-20261124-a3` 已部署。API 保持 `wip-erf-info-20261124-a1`；readiness 200、正式頁 200、未登入 API 401，`ymes-master-web` 容器未更動。正式表無業務列；IAB 控制仍無回應。
- [ ] IAB checkbox／選單按鈕仍無動作、console 無 error/warning；以 Chrome 原生視窗已能操作 WP508 查詢。正式表無業務列，SC401 選列、Info 與附件下載仍缺可做正向驗證的資料。
- [x] WP508 正式主查詢 API／provider 的 `a5` 接線版及 Web-only `a6` 響應式修正版已部署；app-browser 在 1237px 且側選單展開時確認兩欄完整、Query 按鈕可見且 document 無水平溢位，Chrome 原生頁面以不存在單號完成查詢並得到 0 筆。細節見 [WP508 規格](docs/modules/WIP/異常單資料.md)。
- [ ] SC401 ERF 處置、Lot Release、Back 與附件刪除；WP508 附件刪除及 SC402／WP508／WP801／WP802 8D API 尚未完成。
- [ ] IV201：共用 Transaction State／Log 已由 WP605 已核實 DDL 以 migration `0073` 建立，`ymes_app` 目前只有 SELECT；RAW／Locator 仍等待公司端補可信原生 DDL 與六種 Confirm Core 的依賴表清單，再做 schema/API。不能由 DEV 假資料推建。

## 前一項公司端交接：IV501 成品庫庫房資料（2026-11-24）

- [x] 公司端已完成 IV501 `/YMES/INV/FgdInventory` DEV、WinForms／Service／Core 規格與 handoff；詳見 [IV501 規格](docs/modules/INV/成品庫庫房資料_IV501.md) 及 [公司端交接檔](docs/CODEX_HANDOFF_OFFICEPC.md)。
- [x] IV501 查詢沿用 WP201／WP605 庫存與 FGD In DDL、QC409 WIP Bin、PRD Bin references；無新 schema/Create SQL。公司端沒有新 Oracle 查詢或 YMES PostgreSQL 連線。
- [ ] 家用端核對 FGD Inventory／FGD In／Transaction State／Log／WIP Good Bin／SYS Bin live PostgreSQL schema 與 migration history；沿用共用資料表，不重複建表。
- [x] 已實作共用登入保護的庫房、庫存、Component／Bin、FGD In Basis／Detail 唯讀查詢；父單號必填、LocQty>0、State=0、ToERP<>1。現行認證沒有角色／FunctionKey 對照，因此不在 API 虛構功能 ACL；Bin 欄位仍待公司端提供正確映射後再依 system-bin 顯示。
- [ ] 實作 Source=30 FGD In 原子、冪等 confirm API：伺服器重驗 Basis／來源／目的／Locator／Capacity／Lot／Component，交易內更新庫存、Source=1 來源 WIP／SEMI、BookingFlag、Lot／Component history、Basis State 與 Transaction State→Log；回傳真實過帳結果，修正舊 Add Service 內層 Exe 失敗被吞但外層回 success 的風險。
- [x] 公司端沒有連 PostgreSQL、未做 API/schema/migration、未部署、未執行 build/test/browser。後續已完成 IV502，目前接續 IV503「成品入庫單記錄」。

## 公司端前項交接：IV304 退料單確認(WIP)（2026-11-24）

公司端已依 inline `frmINVWIPReturnConfirm`／Designer、`wsINV.AddINVTransactionState/ExeINVTransactionState`、`clsInventory.ExeMaterialWIPReturn_ForMaterialWIPMOReturn` 完成 [IV304 DEV 頁與規格](docs/modules/INV/退料單確認_WIP.md)，功能鍵 `IV304`／`WIP RETURN CONFIRM`，路由 `/YMES/INV/WipReturnConfirm`。DEV 有 State=0 查詢、來源／日期條件、Basis 選列載入 Detail／Component、確認對話框與 localStorage 假過帳；Source=10 完成後單據離開待確認清單。舊 Core 忽略 `ToLocatorNo`、Type 7 多目標分流疑點及 Add Service 吞錯已記錄；DEV 沒有修改正式庫存或呼叫正式 API。

- [x] 家用端以 PPK SSH 完成 live catalog 核對，並依 WP201／WP604／OE refs 用 migration `0076` 建立六張缺少的空支援表；詳細來源、欄位數、PK、SELECT-only 權限及備份見 [DATABASE_CONNECTION.md](docs/DATABASE_CONNECTION.md)。
- [ ] 待公司端補 WIP Return Basis／Detail／Component、RAW Inventory／Locator／Component、`TBLINVWIP_RAW_COMPONENT`、Temp Component 的可信來源結構後，建立必要 migration；不得由 Core SQL 字串推測欄位型別、PK、FK、index、default 或 trigger。
- [ ] 實作登入保護的單筆確認 API：重驗 State=0、DataStamp、來源可用量、MO ReleaseState、元件預約及目標庫房；伺服器產生交易 ID／冪等鍵，以單一交易更新來源、Raw／Semi 目標庫存、Locator、元件、Transaction State／Log 與 Basis State／ReturnDate。角色／FunctionKey 細部授權沿用全站統一規劃，現階段不另造 IV304 專用角色規則。
- [ ] 修正或明確裁決舊 Core 忽略 `ToLocatorNo`、Type 7 多目標過帳，以及 `AddINVTransactionState` 內部 Exe 失敗仍回成功的行為；確認結果需回傳可追蹤錯誤，避免重複過帳。
- [x] 沿用 repo WP201／603／604／605 與 OE DDL references，不重建 live 已存在的 WIP Semi／Component／Transaction 表；有可信 refs 的六張來源／目標支援表已由 0076 建立。
- [x] 公司端未連 YMES PostgreSQL、未建 migration／schema、未實作正式 API／部署，亦未執行 build/test/browser。公司端下一項依清冊為 IV310「包裝拆並箱作業」。

## 公司端前項交接：IV303 退料單記錄(WIP)（2026-11-24）

公司端已依 `frmINVMaterialWIPReturnLog` inline Form／Designer、`wsINV.LoadINVMaterialWIPReturnBasis/Detail/Comp` 與 `clsInventory` 完成 [IV303 DEV 頁與規格](docs/modules/INV/退料單記錄_WIP.md)，功能鍵 `IV303`／`WIP MATERIAL RETURN LOG`，路由 `/YMES/INV/MaterialWipReturnLog`。DEV 有 MaterialReturnNo、InventoryNo、FromPlaceType、State、來源 WIP Inventory／MO、CreateDate／ReturnDate 篩選；選列載入單頭明細與 Component 子列。ReturnDate 來自 Basis.ReturnDate，Form 改名為 ConfirmDate 顯示。頁面唯讀、不呼叫正式 API。

- [ ] Pull 最新 `main` 後核對 `TBLINVMATERIALWIPRETURNBASIS`／`TBLINVMATERIALWIPRETURNDETAIL`／`TBLINVMTLWIPRETURNCOMP` live PostgreSQL schema／migrations。公司桌機受保護 Oracle profile 不存在，沒有可信同版 DDL／metadata；不得由 Core `SELECT *` 推測欄位、PK、FK 或 index。
- [ ] 提供登入及 `WIP MATERIAL RETURN LOG` Function ACL 保護的有上限分頁 Basis 查詢 API；參數化 MaterialReturnNo contains、InventoryNo、FromPlaceType、State、WIP source Inventory／MO、CreateDate／ReturnDate 範圍。使用穩定排序、日期跨度上限及 max rows；date-only End 包含當日末端。
- [ ] Detail API 必須要求有效 MaterialReturnNo，避免舊 Core 空單號回全表。元件回應需用單號＋MaterialNo＋MaterialLotNo＋LocatorNo 核實完整鍵；不要複製 Core 將 LocatorNo 覆寫成最後 Detail Locator、只用 MaterialNo＋LotNo 建 Relation2 的問題。
- [ ] 核對 FromPlaceType=7（MO Material + Semi）在正式 ValueList 的代碼／標籤；舊 Form 有一份硬編碼清單僅列 2／3／5／6，但執行時 Grid／Combo 使用 ValueListProvider。
- [x] 公司端未連 YMES PostgreSQL、未建 migration／schema、未實作正式 API／部署，亦未執行 build/test/browser。IV303 交付後的下一項為 IV304「退料單確認(WIP)」。

## 公司端前項交接：IV302 開立退料單(WIP)（2026-11-24）

公司端已依 `frmINVMaterialWIPReturn`／BasisDef／DetailDef、`wsINV`、`clsInventory`／`clsBasis_UPD` 完成 [IV302 DEV 頁與規格](docs/modules/INV/開立退料單_WIP.md)，功能鍵 `IV302`／`WIP MATERIAL RETURN`，路由 `/YMES/INV/MaterialWipReturn`。DEV 模擬 State=0 單頭／明細 CRUD、FromPlaceType 2／3／5／6／7、WIP／MO 假來源、批號／Locator、元件數量守門與 BookingFlag 假預約。Copy 單頭不複製明細、Edit 單頭僅修改 Description；草稿不扣庫存，確認流程屬 IV304 Source=10。

- [ ] Pull 最新 `main` 後核對 `TBLINVMATERIALWIPRETURNBASIS`／`TBLINVMATERIALWIPRETURNDETAIL`／`TBLINVMTLWIPRETURNCOMP` 及 Raw／Semi／MO 元件來源 tables 的 live PostgreSQL schema／migrations。桌機受保護 Oracle profile 不存在，無同版 DDL／metadata；不得由舊 Core `SELECT *` 或 SQL 字串猜 migration 欄位、PK、FK、index、default、trigger。
- [ ] 依可信 live schema 提供登入與 `WIP MATERIAL RETURN` Function ACL 保護的有上限分頁 Basis 查詢及新增、Description-only 修改、State=0 cascade delete API；使用 `MATERIALRETURNNO` serial source，Basis Edit 使用 DataStamp concurrency token。
- [ ] Detail endpoint 必須以有效 `MaterialReturnNo` 限定父單；不得讓舊 Core 空單號查全表。新增／修改／刪除需校驗 State=0、來源庫房／工單、InventoryNo、Lot／Locator、可用 Qty、BookingFlag、MO component ReleaseState；Detail／Component link／來源 BookingFlag 更新需同一 DB transaction。
- [ ] 建立 FromPlaceType 2／3／5／6／7 對應的登入保護 Source Lot、Inventory／Locator、Component lookups。UI 的數量／元件守門可作為 UX 提示，伺服器需重驗並避免重複預約。
- [ ] 另依 `IV304` source 10 確認來源核對正式 WIP 退料確認、庫存增減、元件狀態變更及冪等交易；不可把 IV302 草稿寫入當成已確認退料。
- [x] 公司端未連 YMES PostgreSQL、未建 migration／schema、未實作正式 API／部署，亦未執行 build/test/browser。公司端下一項依清冊為 IV303「退料單記錄(WIP)」。

## 公司端前項交接：IV211 退料單記錄（2026-11-24）

公司端已依 `frmINVMaterialReturnLog` inline Form／Designer、`wsINV.LoadINVMaterialReturnBasis/Detail` 與 `clsInventory` 完成 [IV211 DEV 頁與規格](docs/modules/INV/退料單記錄.md)，功能鍵 `IV211`／`MATERIAL RETURN LOG`，路由 `/YMES/INV/MaterialReturnLog`。DEV 有 8 組勾選條件、State 0–3、單號／庫房／Vendor 假 lookup、CreateDate／ReturnDate 日期條件、Basis 選列載入該單 Detail 及 Component 展開。ReturnDate 來自 Basis.ReturnDate，Form 將其顯示為 ConfirmDate；不是 TransactionLog CreateDate。

- [ ] Pull 最新 `main` 後核對 `TBLINVMATERIALRETURNBASIS`／`TBLINVMATERIALRETURNDETAIL`／`TBLINVMATERIALRETURNCOMPONENT` live schema／migrations。公司桌機受保護 Oracle profile 不存在，同版 DDL／metadata／CREATE-only 缺失；不得依 SELECT * 推測資料表欄位。
- [ ] 實作登入與 `MATERIAL RETURN LOG` Function ACL 保護的唯讀 Basis 查詢；參數化 MaterialReturnNo／InventoryNo／VendorNo／State、CreateDate 與 ReturnDate 條件，要求穩定排序、日期跨度上限、分頁及最大列數。ReturnDate 直接映射 Basis.ReturnDate，date-only End 包含當日末端，不用 TransactionLog CreateDate 代替。
- [ ] Detail API 必須要求一個有效 MaterialReturnNo；舊 Core 空單號會查全表，缺單號不得呼叫舊行為。回傳 Form 可見 MaterialNo／MaterialLotNo／LocatorNo／UnitNo／Qty；確認正式產品是否啟用 BASE Component 子列。若提供元件，要以可信完整鍵包含 Locator 關聯，不能照搬只以 MaterialNo＋MaterialLotNo 建 Relation。
- [x] 公司端未連 YMES PostgreSQL、未建 migration／schema、未實作正式 API／部署，亦未執行 build/test/browser。公司端下一項依清冊為 IV302「開立退料單(WIP)」。

## 公司端最新交接：IV206 開立退料單（2026-11-24）

公司端已依 `frmINVMaterialReturn`／BasisDef／DetailDef、`wsINV`、`clsInventory`／`clsBasis_UPD` 完成 [IV206 DEV 頁與規格](docs/modules/INV/開立退料單.md)，功能鍵 `IV206`／`MATERIAL RETURN`，路由 `/YMES/INV/MaterialReturn`。DEV 用 localStorage 假資料模擬 State=0 單頭／明細 CRUD、Vendor／Inventory／Raw Lot lookup、元件預約／釋放；草稿不扣庫存，實際退料確認在 IV201 Source=3。

- [ ] Pull 最新 `main` 後核對 `TBLINVMATERIALRETURNBASIS`／`TBLINVMATERIALRETURNDETAIL`／`TBLINVMATERIALRETURNCOMPONENT`／`TBLINVRAWINVENTORYCOMPONENT`／`TBLINVRAWINVENTORYLOC` live schema／migrations。公司桌機受保護 Oracle profile 不存在，同版 DDL／metadata／CREATE-only 缺失；無可信結構前不猜欄位或 migration。MTL Vendor／Material lookup 沿用 repo 已有 references。
- [ ] 實作登入及 `MATERIAL RETURN` Function ACL 保護的 IV206 Basis／Detail CRUD API：State=0 限制、伺服器 `MATERIALRETURNNO` serial、Basis Edit 僅 Description／DataStamp CAS、Copy 不複製 Detail；Detail endpoints 必須帶有效 MaterialReturnNo，空單號不准回傳全表。
- [ ] 每次明細寫入重讀父單並確認 State=0；使用 InventoryNo＋MaterialNo＋MaterialLotNo＋LocatorNo 的可信完整識別鍵，確認真實 PK／unique 後再定 API key。Qty>0；含元件時在同一 InventoryNo／Lot 內鎖定未預約元件，Qty 與元件數一致，Detail／Return Component／Raw Component BookingFlag 必須在單一資料庫交易內新增、更新及刪除。不能沿用舊 Core 以 MaterialReturnNo 刪除全單元件的編輯範圍，也須避免 Service 分步造成部分成功。
- [ ] IV206 不更新 Locator／Raw Inventory 數量。IV201 Source=3 確認需重驗單據狀態、庫存與元件預約，加入冪等及原子扣帳；不可把草稿 API 視作正式退料。
- [x] 公司端未連 YMES PostgreSQL、未新增 migration／schema、未實作或驗收正式 API、未部署；未執行 build/test/browser。公司端下一項依清冊為 IV211「退料單記錄」。

## 公司端最新交接：IV210 預訂單記錄（2026-11-24）

公司端已依 `frmINVPreOrderLog` inline Form／Designer、`wsINV.LoadINVPreOrderBasis/Detail` 與 `clsInventory` 完成 [IV210 DEV 頁與規格](docs/modules/INV/預訂單記錄.md)，功能鍵 `IV210`／`MATERIAL PREORDER LOG`，路由 `/YMES/INV/PreOrderLog`。頁面以固定假資料模擬 State 0–4 唯讀主檔篩選、Source=4 INV Date、單號／庫房 lookup 及主檔選取後載入明細；不呼叫正式 API。

- [ ] Pull 最新 `main` 並核對 `TBLINVPREORDERBASIS`／`TBLINVPREORDERDETAIL`／`TBLINVTRANSACTIONLOG` live schema／migrations。PreOrder Basis／Detail 缺可信同版 Oracle DDL／metadata；桌機受保護 Oracle profile 不存在，不猜 CREATE-only。共用 TransactionLog 沿用 WP605 references。
- [ ] 實作登入及 IV210 Function ACL 保護的唯讀 Basis 查詢 API；參數化 PreOrderNo、InventoryNo、State、CreateDate 與 Source=4 TransactionLog CreateDate 日期範圍，提供穩定排序、分頁及最大筆數。
- [ ] Detail API 必須帶有效 PreOrderNo，空單號不得回傳全表；無主檔／無明細回空陣列。INV Date 關聯 `TicketNo`／`Source=4`，不可拿 Basis ConfirmDate 代替。
- [x] 公司端未連 PostgreSQL、未建立 schema/migration、未實作正式 API 或部署；公司端下一項依清冊列序為 IV206「開立退料單」。

## 前項交接：IV205 開立預訂單（2026-11-24）

公司端已依 `frmINVPreOrder`／BasisDef／DetailDef、`wsINV`、`clsInventory` 與 `clsBasis_UPD` 完成 [IV205 DEV 頁與規格](docs/modules/INV/開立預訂單.md)，功能鍵 `IV205`／`MATERIAL PREORDER`，路由 `/YMES/INV/PreOrder`。頁面使用 localStorage 假資料模擬 State=0 主／明細 CRUD、PREORDERNO DEV 取號、Raw Inventory 物料 lookup 與 DataStamp 本機更新；預訂確認及 AllocateQty 更新仍由 IV201 處理。

- [x] 以 PPK SSH 唯讀核對遠端 `ymes`／`YMES` schema：`tblinvpreorderbasis`／`tblinvpreorderdetail` 不存在；repo 也缺可信同版 Oracle DDL／metadata／CREATE-only。暫不猜 schema，正式 API／migration 等 Office PC 提供原生來源結構。
- [ ] 實作 IV205 ACL 保護 API：State=0 Basis 查詢／新增／修改／刪除與 Detail 查詢／維護；伺服器建立 State=0、限制 InventoryType=0，PREORDERNO serial 由伺服器產生及保留。
- [ ] Basis Edit 僅修改 Description 並 DataStamp CAS；Delete 與子明細同一交易。每次 Detail Add／Edit／Delete 都要重讀父單並確認 State=0；新增物料應在該 InventoryNo 且符合 `CurQty > 0`，UnitNo 由伺服器資料帶入，Qty>0。
- [ ] Detail 查詢路由必須含 PreOrderNo，空單號不准回傳全表。Draft 不更新庫存／AllocateQty；正式預訂確認由 IV201 負責，重驗庫存後於交易更新預訂狀態與 AllocateQty／Transaction State／Log。
- [x] IV203／IV208／IV205 合併後 `npm run build` 的 Vue 型別檢查與 Vite production build 通過（1,016 modules；主 JS chunk 約 4.97 MB 並有 chunk-size warning）。
- [ ] app-browser 尚未逐項操作 IV205 查詢、主／明細新增修改複製刪除；待瀏覽器控制恢復後補驗。
- [x] 公司端未連 PostgreSQL、未建立 schema/migration、未實作正式 API 或部署；IV210 已交付，目前下一項依清冊列序為 IV206「開立退料單」。

## 前項交接：IV208 領料單記錄（2026-11-24）

公司端已依 `frmINVMaterialOutLog.vb` inline Form／Designer、`wsINV` 與 `clsInventory` 完成 [IV208 DEV 頁與規格](docs/modules/INV/領料單記錄.md)，功能鍵 `IV208`／`MATERIAL OUT LOG`，路由 `/YMES/INV/MaterialOutLog`。頁面用固定假資料模擬唯讀主檔查詢、建立日／Source=1 出庫交易日篩選、選取主檔載入明細和元件子列；不呼叫正式 API。

- [x] Pull 最新 `main` 並核對 MaterialOut Basis／Detail／Component 的 live schema／migrations：PPK 唯讀 audit 確認三張表不存在；公司桌機尚無可信同版 Oracle DDL／metadata，缺少結構前不猜 CREATE-only。
- [ ] 實作登入與 IV208 Function ACL 保護的唯讀 Basis 查詢；參數化 MaterialOutNo／InventoryNo／PreOrderNo／State 條件、CreateDate 與 `TBLINVTRANSACTIONLOG.Source=1` TicketNo／CreateDate 出庫日期、穩定排序、分頁和最大筆數。出庫日期不可用 Basis ConfirmDate 代替。
- [ ] Detail API 路由必須帶有效 MaterialOutNo；無單號不准回傳全表，無主檔／明細回空陣列。Component 查詢限同一 MaterialOutNo 並按 MaterialNo／MaterialLotNo 關聯；遵守 WinForms 欄位投影。
- [x] 共用 `TBLINVTRANSACTIONLOG` source DDL／CREATE-only 沿用 WP605 reference；家用端先核 live schema，不從 Core `SELECT *` 推 MaterialOut 表結構。
- [x] 合併 IV203／IV208 後，`npm run build` 的 Vue 型別檢查與 Vite production build 通過（1,013 modules；主 JS chunk 約 4.97 MB 並有 chunk-size warning）。
- [x] IV208 真元件副本在禁 fetch／XHR 的合成隔離頁完成 app-browser：Query 4 單、切換主單及明細／元件，修改條件清結果、單號查詢、建立日反序拒絕、出庫日期篩選，以及身份／DEV 切換清場；單元件型檢通過。版本與精確操作見 [IV208 模組](docs/modules/INV/領料單記錄.md)；未連正式 API／DB，其他日期邊界、查找選項、全部條件組合與正式權限仍待驗，正式查詢 API 和 ACL 仍待完成。
- [x] 公司端未連 PostgreSQL、未建立 schema/migration、未實作正式 API 或部署；IV205、IV210 已完成，目前下一項依清冊為 IV206。

## 前項交接：IV203 開立領料單（2026-11-24）

公司端已依 `frmINVMaterialOut`／BasisDef／DetailDef、`wsINV` 與 `clsInventory` 完成 [IV203 DEV 頁與規格](docs/modules/INV/開立領料單.md)，功能鍵 `IV203`／`MATERIAL OUT`，路由 `/YMES/INV/MaterialOut`。頁面以 localStorage 假資料模擬 State=0 單頭／明細維護、核准預訂、五種 PutInPlace、MO 物料對應、元件預約和報表預覽；沒有正式 API，也沒有庫存扣帳。

- [x] 已同步 `main` 並以 PPK SSH 唯讀核對遠端 `ymes`／`YMES` schema：MaterialOut Basis／Detail／Component、RAW Component、PreOrder Basis／Detail、RAW Inventory／Locator 均不存在；`tblinvinventorybasis`、`tblinvlocatorbasis`、`tblmtlmaterialbasis` 存在。公司桌機未提供可信同版 Oracle DDL／metadata，因此不能猜 CREATE-only。
- [x] 共用 Transaction State／Log 已由 migration `0073` 依 WP605 source DDL 建立，結構已獨立讀回；`ymes_app` 目前僅 SELECT。IV203 建立草稿不扣庫存；正式出庫只能由 IV201 Source=1 的交易確認處理。
- [x] 修正 DEV 頁 close event 的 TypeScript 錯誤；`npm run build` 的型別檢查與 Vite production build 通過（1,010 modules，主 JS chunk 約 4.96 MB 並有 Vite chunk-size warning）。
- [ ] app-browser 驗收尚未完成：本機登入頁載入，但 Demo 登入按鈕／鍵盤觸發無反應；Chrome 接手時平台因無法確認當前網址而停止。待瀏覽器控制恢復後，逐項驗證 IV203 新增、修改、複製、刪除、查詢及明細互動。
- [ ] 先重讀 State=0 單頭再執行 IV203 ACL 保護的主檔／明細 CRUD。單號使用伺服器 serial service；header edit 限 PreOrderNo／Description 並 DataStamp CAS；PreOrder 必須是同庫房 State=2。
- [ ] 詳細 lookup／mutation 重驗 Raw Inventory Lot／Locator／Vendor／Unit、EQP／OP／WIP／MO target、MO Material List／Substitute。明細 Qty>0；Raw component lot 需把 Component、BookingFlag 與 Detail 同一交易寫入，防止重複預約。Core 字串 SQL／AdditionalXml 不可移植。
- [ ] IV201 Source=1 確認才重驗原料可用量、AllocateQty／預訂單、單位換算與元件，交易更新 State、Transaction State／Log、RAW 庫存／Locator及 WIP／MO side effect，支援冪等與恢復；不可把 IV203 建單回應當成已出庫。
- [ ] 家用端負責 schema／migration、正式 API、build／測試、部署及驗收；公司端未連 PostgreSQL、未設 `ConnectionStrings__YMes`、未實作正式 API。
- [x] 公司端已完成 IV208「領料單記錄」、IV205「開立預訂單」與 IV210「預訂單記錄」，下一項依清冊為 IV206「開立退料單」。

## 前項交接：IV207 進料單記錄（2026-11-24）

公司端已依 `frmINVMaterialInLog.vb` inline Form／Designer、`wsINV` 及 `clsInventory` 完成 [IV207 DEV 頁與規格](docs/modules/INV/進料單記錄.md)，功能鍵 `IV207`／`MATERIAL IN LOG`，路由 `/YMES/INV/MaterialInLog`。頁面以固定 DEV fixtures 模擬主檔唯讀查詢、篩選條件、lookup 與選單據載入明細；沒有正式 API。

- [x] 已同步 `main` 並以 PPK SSH 核對遠端 `ymes` 的 `YMES` schema：進料 Basis／Detail、Incoming QC Header／QC Item Map 不存在；`tblinvlocatorbasis`、`tblmtlmaterialbasis` 存在。兩張進料單主／明細表仍缺可信同版 Oracle DDL／metadata，不能猜 CREATE 或開始依賴其欄位的正式 API。
- [x] WP605 reference 有 `TBLINVTRANSACTIONSTATE/LOG` Oracle source DDL 與 PostgreSQL CREATE-only；已用 migration `0073_inv_transaction_state_log.sql` 建立空表，獨立唯讀回讀五欄、型別、PK 均正確，`ymes_app` 只有 SELECT。Source=0／TicketNo／CreateDate 可供 IV207 查詢；INV Date 不能誤用 Basis `ConfirmDate`。
- [ ] 提供登入及 IV207 Function ACL 保護的只讀主檔查詢，支援精確單號、庫房、Vendor、State、CreateDate、Source=0 transaction date 條件；使用參數化查詢、明確排序、分頁和最大筆數。
- [ ] 明細 API 必須要求有效 `MaterialInNo`，無主檔時回傳空陣列。舊 Form 查無主檔／群組列呼叫空單號，舊 Core 會略過單號條件而回傳全表明細；不得複製此風險。
- [ ] 重用已確認的 InventoryType=0 庫房與 Vendor lookup。主檔及明細為唯讀；不需要寫入 API 或新 schema，除非 live schema audit 證實缺表／缺欄位。
- [x] 公司端未連 YMES PostgreSQL、未新增 schema/migration、未實作正式 API 或部署；IV208、IV205、IV210 均已交接，目前下一項為 IV206。

## 前項交接：IV202 開立進料單（2026-11-24）

公司端已依 `frmINVMaterialIn`／BasisDef／DetailDef、`wsINV`、`clsInventory` 完成 [IV202 DEV 頁與規格](docs/modules/INV/開立進料單.md)，功能鍵 `IV202`／`MATERIAL IN`，路由 `/YMES/INV/MaterialIn`。頁面以 localStorage 假資料模擬 State=0 單頭／明細維護、Incoming QC 連動和列印預覽；沒有正式進料／入庫 API。

- [x] 已同步 `main` 並比對 PostgreSQL live schema／migrations：`TBLINVMATERIALINBASIS`、`TBLINVMATERIALINDETAIL`、`TBLSPCINCOMINGQCFORM` 與 Incoming QC Item Map 均不存在；`tblmtlmaterialbasis`、`tblinvlocatorbasis` 存在。此桌機 Oracle profile 不存在，沒有同版進料主／明細／QC Header DDL／metadata，不能由 Core INSERT 欄位推定完整型別、NULL/default、PK/FK/index。
- [x] 核對 Incoming QC Item Map 的 QC216 Oracle source DDL 與 PostgreSQL CREATE-only reference；live Map 不存在。QC Header DDL／metadata及 API 仍缺，待取得同版來源資料後決定 schema/API 順序。
- [ ] 實作登入／`MATERIAL IN` Function ACL 保護的 State=0 單頭、明細及庫房／Vendor／物料／Locator lookup；伺服器端套用 `MATERIALINNO` serial rule、DataStamp CAS、CheckLotNo、ExpireDateFlag、Qty、日期順序與 Locator Capacity。
- [ ] 單頭／明細寫入與 Incoming QC Header／Item Map 維護須同一 transaction，重讀並守住單頭 State、QC Status、關聯明細與版本。核對 Core `DelINVMaterialInBasis` QC 子查詢與刪除 SQL 排序，正式 API 應在交易開始先存 QCFormNo，再依賴順序刪 QC Map/Header、Detail、Basis；避免孤兒 QC 或部分成功。
- [ ] IV202 僅建立未確認進料資料；不得在此直接更新 `TBLINVRAWINVENTORY`。庫存入帳由 IV201 Source=0 確認 command 處理，需在家用端實作並驗證 transaction state/log、單位換算、冪等與併發。
- [ ] 正式報表需接授權的 `arMaterialIn` 相容輸出；DEV 預覽不代表正式列印。家用端負責 schema/migration、API、部署及驗收。
- [x] 公司端未連 YMES PostgreSQL、未新增 schema/migration、未實作正式 API／報表、未部署；IV207、IV203、IV208、IV205、IV210 已完成公司端 handoff，下一項為 IV206。

## 公司端交接：IV201 原物料倉庫房資料（2026-11-24）

公司端已依 `frmINVRawInventory`／六個單據 Confirm Form、`wsINV`、`clsInventory` 完成 [IV201 DEV 頁與規格](docs/modules/INV/原物料倉庫房資料.md)，路由 `/YMES/INV/RawInventory`。頁面查原料庫房庫存、選列載入 Locator/Lot，並以 localStorage 假資料模擬六種 Confirm；正式單據與庫存 API 未實作。其後公司端已交付 IV202、IV207、IV203、IV208、IV205、IV210，下一項為 IV206。

- [x] 2026-11-24 PPK SSH 唯讀查 YMES `ymes`／quoted `YMES` schema：RAW／Locator 主表缺；MTL Material Basis (110 欄)、Inventory Basis (14 欄)、Locator Basis (12 欄) 存在。WP605 來源表已由 migration `0073` 建立 Transaction State／Log，`ymes_app` 僅 SELECT。沒有通用 migration ledger；RAW／Locator 尚無 migration。
- [ ] 公司端提供 `TBLINVRAWINVENTORY`、`TBLINVRAWINVENTORYLOC` Oracle `DBMS_METADATA.GET_DDL` 及欄位／PK／index／FK／trigger/default metadata；同時逐一列出六種 Confirm 的直接 Core 依賴表，對照已存在 source DDL，僅補充 repo 缺少的原生結構與 PostgreSQL CREATE-only。未收到可信 DDL 前不猜 schema。
- [x] 使用 WP605 已查證 `TBLINVTRANSACTIONSTATE/LOG` DDL 建立獨立 migration `0073`；欄位／PK 與 app SELECT 權限已讀回。`TicketNo varchar(20)` 與六種 IV201 單據編號相容性仍待來源流程逐項核對，再接交易 API。
- [ ] 提供登入保護的有效 RAW 庫房 lookup、有限筆數庫存查詢、依 InventoryNo+MaterialNo 查 Locator/Lot 明細；固定舊畫面的 `InventoryType=0`、`IssueState=2`、`CurQty>0` 語意，使用參數化 SQL／明確排序，不接受任意 AdditionalXml。Function ACL 依使用者目前指示暫緩。
- [ ] 六種 Confirm 使用伺服器端交易命令，固定 Source 0/1/3/4/2/10，重新讀取 State=0 單據、重驗庫房／單位／數量／Locator／Lot／預訂；以交易、鎖定／版本和冪等鍵同步單據狀態、transaction state/log、庫存主檔／儲位及投入點／WIP 副作用，錯誤時回滾或回報可恢復失敗。
- [ ] 區分交易方向：Material In／WIP Return 增加庫存；Material Out／Material Return 扣減庫存；Material Adjust 依 AdjustType 調整數量或儲位；PreOrder 只增加 AllocateQty，Material Out 依來源規則消耗預訂。
- [ ] 完整追各交易 Core 分支：多明細、單位換算、領料元件與 OE/WIP 投入、預訂消耗、AdjustType 儲位限制、WIP Return Place 與產業包表；DEV 單筆假資料只是示例。
- [x] 公司端未連 YMES PostgreSQL、未建立 schema/migration、未實作正式 API；IV207、IV203、IV208、IV205、IV210 已交付，目前下一項依選單清冊列序為 IV206「開立退料單」。
## 公司端交接：SC501 品管項目檢測儀器對應（2026-11-24）

公司端已核對 `frmInspMachineParameterSetup`／`frmInspMachineParameterTest`、Service／Core，完成 [SC501 DEV 頁](docs/modules/SPC/品管項目檢測儀器對應.md) 與 `/YMES/SPC/InspMachineParameterSetup` 路由。此功能在 `%LocalAppData%\iMESTech\InspMachineSetup.xml` 維護操作站的 QC Item／檢測儀器／RS232 對應；MES 只提供 QC Item、儀器主檔及群組明細 lookup，沒有對應表寫入 Service。DEV 用假資料、瀏覽器 localStorage 與 XML 匯入／匯出模擬，不連真實 COM Port。

- [x] 比對 QC205 Variable QC Item、QC502 檢測儀器主檔及 QC Item Group Detail 的 YMES live schema／migration；只對確認缺少的群組明細建立 `0071`，沿用 repo references。
- [x] 正式頁重用登入保護的唯讀 lookup，保留 Variable `CollectType=1`／`IssueState=2`、儀器 `IssueState=2`、群組明細 ShowOrder 排序；角色／Function ACL 依目前產品安排暫緩，不增加 CRUD API。
- [x] 正式 Web 設定保存範圍採每個瀏覽器 localStorage；與舊 client LocalAppData 的差異及跨人員共享限制已記錄在 SC501 規格，不把 mapping 存入 QC502 儀器主檔。
- [ ] 真實設備 I/O 尚未實作；若後續要從瀏覽器連實體 Serial Port，再另定義本機設備代理與權限、併發、超時、斷線及量測解析契約。現有頁面僅模擬接收值。
- [x] 公司端未連 YMES PostgreSQL、未實作正式 API/schema、未操作 Oracle；SPC 清冊目前所有 FunctionKey 均已交付，下一模組依總清冊順序為 INV，先盤點未復刻項目。

## 公司端交接：SC402 SPC 異常單查詢（2026-11-24）

公司端已依標準 `SC_ERFBasis` Form／inline Designer、WIP Service/Core、SPC lookup 與 WP801／WP802 8D 路徑完成 [SC402 DEV 頁](docs/modules/SPC/SPC異常單查詢.md)，路由 `/YMES/SPC/ErfBasis`。SC402 固定查 `ERFSource=1|2`，不限制 Status，要求 Lot／Customer／OP／MClass／Cur Group／ERF No 六項至少一個有效條件；Lot No 可命中批次成員。SC401 是另一張未解除清單，兩者不可共用狀態範圍。

- [x] 已核對 `TBLWIPERFBASIS`、BatchLot、Lot／Product／OP／Material／Vendor／Customer 等 live schema 與 migration；SC402 沿用 QC409、WP101、PRD、OP、MTL、Customer、WP801／WP802 references，沒有新增查詢主表。
- [x] SC402 登入保護、參數化及有限分頁查詢 API 已部署；固定 Source 1/2、不加 Status／日期條件、六個條件至少一項、Lot contains／BatchLot 成員語意及穩定排序。Function ACL 依安排暫緩；正式 API 不接受無條件查詢。
- [x] 以 YMES ProductVersion 鍵回傳 Grid、每頁上限 100、CalHoldTime 與欄位映射已實作；因 live 業務表無資料，逐列比對與跨頁資料仍待有核准資料後補驗。API 使用參數化 SQL，不移植 Core 字串 SQL。
- [x] ERF Info／附件讀取已重用 WP508 shared API，並接入 SC402 正式頁；附件僅限唯讀下載。8D 新建／維護的 WP801／WP802 API、QRS 交易關聯及作廢 QRS 守門仍待實作。
- [ ] app-browser 輸入控制無回應；Chrome fallback 已以不存在的 ERF No 完成唯讀查詢，結果 0 筆且 Info／8D、分頁按鈕維持停用。沒有業務資料可驗證選列、ERF Info 與附件下載。
- [x] 公司端只交付 DEV／來源規格，未連 Oracle 業務資料／YMES PostgreSQL、未建立 schema／migration、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC401 未解除異常單（SPC）（2026-11-24）

公司端已依標準 `SC_ERFUnReleased` Form／處置子畫面、WIP Service/Core 與 SPC lookup 完成 [SC401 DEV 頁](docs/modules/SPC/未解除異常單.md)，路由 `/YMES/SPC/ErfUnreleased`。查詢限定 `ERFSource=1|2`、`Status=0|1|2|3|11`；這是標準 SPC 畫面，Lot Disposition 僅 Back／Go／Go Scrap Inventory，不能沿用 WP509 THEIL 客製版 14 種選項。Form 傳 MaterialNo／VendorNo，但舊 Service 漏解析，DEV 按畫面意圖套用並已記錄差異。

- [x] 查詢與 WP508 ERF Info 所需 schema 已核對；migration `0072_wip_erf_information_read.sql` 已建立 YMES 缺少的共用 ERF Info／附件空表並授予 SELECT-only。SC401 disposition 寫入依賴與執行交易前仍須逐項核欄位及權限，不能把 CREATE-only 當成 live 已部署。
- [x] SC401 登入保護、有限分頁的唯讀查詢 API 已部署；固定 ERFSource 1/2 與五種狀態，九個條件參數化，Material/Vendor 已支援，BatchLot 命中成員回傳主 ERF。Function ACL 依安排暫緩。
- [ ] 接上已部署的 WP508 ERF Info／附件讀取 API 至 SC401 正式選列畫面；Info 可唯讀，附件下載沿用共用端點，刪除維持未開放。
- [ ] ERF Disp／Lot Release 每次命令由伺服器重驗 CurGroup、OCAP 節點、ERFSource／Status、LotStamp、CreateERF 與目前 Lot 狀態；以交易及 expected state 寫 ERF／Lot／Hold Reason／附件，明確分開外部通知錯誤。Lot Release 對 SC401 限 Go 0、Scrap Inventory 7、Back 11。
- [x] 公司端只交付 DEV／來源規格／CREATE-only，未連 YMES PostgreSQL、未建立 migration、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC312 管制圖月報表_以要因查詢（2026-11-24）

公司端依 `frmQueryMnthVarChartRPTByFactor`／`frmRPTChartMnth`、`wsSPC.LoadSPCChartMonthReportByFactor`、`kcSPC` 同名 Core 與 QC Factor／MES Parameter lookup 完成 [SC312 DEV 頁](docs/modules/SPC/管制圖月報表_以要因查詢.md)，路由 `/YMES/SPC/MonthChartReportByFactor`。目前可見流程不選 QC Item，依全體有效 Variable 控制圖的 Factor 條件、Key_Node 與日期回傳月報 Grid。

- [ ] Pull 後比對 YMES live schema／migrations 與 QC302／QC205／QC210 references；SC312 無新增表，勿重複建表。
- [ ] 建立登入及 SC312 權限保護的 Factor options／月報 API；服務端核驗使用者可查的 QC Item 範圍，因舊 Core 未限制 QCItemNo，不能照搬全體控制圖查詢造成越權。
- [ ] FactorNo 只接受有效 metadata allowlist，FactorValue、日期、Key_Node 參數化；限制日期跨度、Factor 數／值數、RawData 列數與執行時間，不照搬 6,000,000ms timeout／全量 DataSet。
- [ ] 保留或明確修訂兩個前月＋選取期間、GetLastMonth、SPCID=0 spec line、`Excluded=0` 和 `Run3` 空列移除；核對 R2 比較 CPK1→CPK3 >20% 與 R1 比較 CPK2→CPK3 >25% 的 `@`／`!` 警示。
- [ ] 隱藏的 Report Code／Combine Main 流程非目前可見功能；如要開放，與 SC302 一併核對 `TBLSPCMONTHRPTCODE` schema／API、SampleSize 檢查與原子交易。
- [x] 公司端只交付 DEV／來源規格，未連 Oracle／YMES PostgreSQL、未建立 schema／migration、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC311 製程能力報表_以要因查詢（2026-11-24）

公司端依 `frmQueryChartAllCapabilityByFactor`、ALL／YMW result forms、`wsSPC.LoadChartCapabilityDataByFactor`／`LoadChartYMWCapabilityData`、`kcSPC` 同名 Core 與 QC／MES Parameter lookup 完成 [SC311 DEV 頁](docs/modules/SPC/製程能力報表以要因查詢.md)，路由 `/YMES/SPC/ChartAllCapabilityByFactor`。此功能不選 QC Item，從所有 Variable QC Item 的 Factor 中帶條件，支援 ALL／週／月／年、Lot State／Result、CalRule、能力指標、週期結果及選列圖表。

- [ ] Pull 後比對 YMES live schema／migrations 與 QC302／QC205／QC210 references；SC311 無新增表，避免重複建表。
- [ ] 建立登入及 SC311 權限保護的 Factor options／能力報表查詢 API；服務端自行找有效 Variable QC Item Factor，核實 `blnByFactor` 舊 caller 疑點，不信任 client QCItemNo／FactorNo。
- [ ] FactorNo 必須經核准 metadata allowlist 映射至固定欄位／JSON key，FactorValue 以參數化 array 條件處理；限制日期跨度、Factor 數、週期數、樣本列數、計算時間及輸出列數。
- [ ] 統一摘要 LotCount 與能力統計 RawData 的日期／Factor／LotState／LotResult；ALL 摘要依狀態／結果但 ALL RawData 未套狀態／結果，YMW RawData 固定 `Excluded=0` 後再套選取條件（全選時實際仍只取 0）。需決定正式指標語意並記錄相對舊程式差異。
- [ ] 核實舊 YMW 結果 Form 的 `blnByFactor=False` 預設及 Factor row 缺 QCItemNo 對查詢／Factor 顯示的影響；重作固定 SampleSize／SpecLineType 能力計算並驗證 CalRule ≥25 門檻。
- [x] 公司端只交付 DEV／來源規格，未連 Oracle／YMES PostgreSQL、未建立 schema／migration、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC303 管制圖月報表（2026-11-23）

公司端依 `frmQueryMnthVarChartRPT`／`frmRPTChartMnth`、`wsSPC.LoadSPCChartMonthReport/ChkSampleSizeforMonthReport`、`clsSPC` 與 QC／SYS lookup 完成 [SC303 DEV 頁](docs/modules/SPC/管制圖月報表.md)，路由 `/YMES/SPC/MonthChartReport`。支援 SC302 Report Code 帶入、Variable QC Item 多選、Combine／Main、期間、Key Node、Factor、多期結果 Grid。

- [ ] Pull 後比對 QC302／QC205／QC210 既有 references 的 YMES live schema／migrations，不重複建表；同時核對 SC302 `TBLSPCMONTHRPTCODE` live schema，該表 Oracle DDL／metadata／CREATE-only 未取得前不猜 migration。
- [ ] 建立登入及 SC303 權限保護的月報查詢與 Combine SampleSize check API；Code lookup 重用 SC302 授權與 DTO。API 從資料庫重新讀取 Code／QC Item／Main／Factor 定義，驗證 Main 在選取集合、SampleSize 相容與 ChartControl／IssueState。
- [ ] 將 FactorNo metadata 對應到固定查詢 schema／允許的 JSON path；所有 FactorValue、QC Item、日期與 KeyNode 參數化。對日期、項數、RawData rows、計算時間設上限，勿照搬舊 6,000,000ms timeout／全量 DataSet。
- [ ] 舊 Core 僅讀 `Excluded=0`，規格線從 Chart Detail `SPCID=0` 的歷史重建；統一 RawData／limit snapshot。記錄兩個前月＋目前區間、GetLastMonth、Run3 空結果剔除、合併 QCI 的結果欄語意及 VISERA PPK-as-CPK 行為；R1/R2 雖有欄位但舊程式未填。
- [x] 公司端只交付 DEV／來源規格，未連 YMES PostgreSQL、未實作正式 API/schema；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC302 管制圖月報表編碼（2026-11-23）

公司端依 `frmMonthRPTCodeBasis`／`frmMonthRPTCodeBasisDef`、`wsSPC`／`clsSPC` 與 QC Item／Factor／MES Parameter lookups 完成 [SC302 DEV 頁](docs/modules/SPC/管制圖月報表編碼.md)，路由 `/YMES/SPC/MonthRPTCodeBasis`。DEV 支援 ReportNo ADD／EDIT／Copy／多選刪除、QC Item 多選／Main、Factor 假資料編輯及父子明細。

- [ ] Pull 後先核對 `TBLSPCMONTHRPTCODE` 的 YMES live schema／migrations；公司桌機 repo 找不到 Oracle DDL／metadata／PG CREATE-only，受保護 Oracle profile 不可用，未連 Oracle／YMES PostgreSQL，未猜 schema。請有安全 Oracle profile 時唯讀補查原生 DDL、欄位、PK／unique、index、FK、NULL／DEFAULT，再按來源建立缺漏 migration；不得依 Core 使用欄位猜完整表結構。
- [ ] 建立登入及 SC302 權限保護的 ReportNo 清單、QC Item／Factor options、ADD、aggregate PUT、整組 DELETE API。QC Item 選項需符合 ChartControl=1、IssueState 2／-1；Factor 必須由選定 QC Item 的 MES Parameter metadata 白名單提供。所有條件和值參數化，不接受 client SQL identifier／Additional 欄位。
- [ ] 新增／修改／刪除以一個資料庫交易維護 ReportNo 的全部 QC Item × Factor rows；驗證唯一 ReportNo、QC Item 狀態、Factor 對應與 Main 必須屬於選取 QC Item。確認空 Factor 的 `NA` sentinel 及 Main／Factor mapping 的實際 DDL 契約；增加 audit/concurrency 保護（依來源欄位）。
- [ ] 與 SC303 對齊同一 ReportNo 的多 QC Item、Main、Factor lookup／查詢格式及授權；舊 Form 編輯為先整組刪除再新增，正式 API 避免失敗時留下空組。
- [x] 公司端只交付 DEV／來源規格，未提供未經證實的 CREATE-only、migration 或正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC301 製程能力報表（2026-11-23）

公司端依 `frmQueryChartAllCapability`、ALL／YMW report forms、`wsSPC.LoadChartCapabilityData`／`LoadChartYMWCapabilityData`、`kcSPC` 同名 Core methods 與 QC Item／Factor／MES Parameter lookup 完成 [SC301 DEV 頁](docs/modules/SPC/製程能力報表.md)，路由 `/YMES/SPC/ChartAllCapability`。支援多選 Issue Variable、Factor、週／月／年／ALL、Lot State／Result、CalRule、能力指標、週期結果及選列趨勢圖。

- [ ] Pull 後核對 `TBLQCITEMFORVARIABLES`、`TBLQCITEMFACTOR`、QC302 Chart Basis／Detail、Variable Factor／Detail log 的 live schema／migration；先沿用 repo QC302／QC205／QC210 references，不新增重複表。桌機沒有受保護 Oracle profile，本輪未直連 Oracle／YMES PostgreSQL。
- [ ] 正式 API 按登入者 SC301 權限，輸入 QCItemNo 清單、ReportType、日期、Factor 條件、LotState／LotResult、CalRule 與指標清單；全部值參數化，FactorNo 僅能來自該 QC Item 核准 metadata allowlist。限制 QC Item／Factor 數、日期跨度、週期欄數及結果列數，移除舊 6,000,000ms timeout。
- [ ] 確認舊 Core `RawData` 固定 `Excluded=0` 與使用者 Lot State 條件不一致時的正式行為；正式統計需讓 LotCount 與量測值共用 LotState／LotResult 條件與一致 snapshot。核對 CalRule≥25、日期端點、週界、月／年部分區間及能力指標公式，記錄與舊系統差異。
- [ ] 以 QCItemNo＋FactorSerial／穩定 factor key 回傳 US／LS、LotCount、線上 Factor 值與各週期指標；Chart 趨勢重用已授權查詢結果，不依 client 傳入欄名組 SQL。
- [x] 公司端只交付 DEV／來源規格，未新增 schema／migration 或正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC216 品管項目綁定紀錄表（2026-11-23）

公司端依 `frmQcItemBindingHisLog`、`wsSPC.LoadQCItemLogData`、`kcSPC.LoadQCItemLogData` 及 `clsQCBasis` 歷程寫入 helper 完成 [SC216 DEV 頁](docs/modules/SPC/品管項目綁定紀錄表.md)，路由 `/YMES/SPC/QcItemBindingHisLog`。支援五種 QC Item Type、Issue Item lookup、Type／ExecuteStatus／日期條件，並按 BindType 顯示 Product、OP、Material Type、MaterialNo 父子歷程。

- [ ] Pull 後核對 `TBLQCITEMBINDLOG` live schema／已部署 migration；沿用 `database/reference/mestest_mtl_qc_item_tables_source_ddl.sql` 與 `database/reference/mestest_mtl_qc_item_tables_create.sql`，不新增重複表。桌機沒有受保護 Oracle profile，本輪未直連 Oracle／YMES PostgreSQL。
- [ ] 正式 API 按登入者 SC216 權限提供唯讀查詢，From／To 保留 inclusive 語意；所有日期、QC Item Type／No、ExecuteStatus 條件參數化，限制日期跨度、父列／子列數與分頁，並對父子結果使用同一一致性 snapshot。
- [ ] ValueListProvider 的 QCItemType／ExecuteStatus／InLine 選項依部署版確認。舊 Core Relation key 缺 ProductNo／ProductVersion，正式 API 應用完整 binding identity 組父子資料，修正重複掛接需記錄行為差異。
- [x] 公司端只交付 DEV／來源規格，未新增 schema／migration 或實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC215 管制線修改紀錄（2026-11-23）

公司端依 `frmChartLineEditLog`、`wsSPC.ShowControlChartLineData`、`kcSPC.ShowControlChartLineData` 與 `Load_Check_StartTime` 完成 [SC215 DEV 頁](docs/modules/SPC/管制線修改紀錄.md)，路由 `/YMES/SPC/ChartLineEditLog`。頁面以 DEV snapshot 模擬 Variable QC Item／Product／Customer／Material／Vendor 條件、可選日期，以及新增、規格修改、管制線修改結果。

- [x] 以 SSH 透過既有 `ymes-api` 連線做 read-only live schema／權限核對：Basis 有 `CUSTOMER`、`MTLVENDOR`、`FACTORVALUES`；DetailLog 欄位與 migration 0024 一致；Product 使用 `PRODUCTVERSION`；`ymes_app` 對圖表 Basis／DetailLog、Variable QC Item、QC Item Factor、Product、Customer、Material、Vendor 均有 SELECT。未讀業務列、未改資料庫或 schema。
- [x] 唯讀 API `GET /api/spc/chart-line-edit-log` 先載入每條管制圖完整 DetailLog，再重建新增／規格／管制線變更；其後才套用嚴格 `RecordDate > FromDate`、`RecordDate < EndDate`，未把日期推到資料庫前置過濾。
- [x] Customer 條件依 source DDL 使用 `TBLSPCQCCHARTBASIS.CUSTOMER`。QCItem／Product／Customer／Material／Vendor 皆參數化；Factor 欄名不進 SQL，回傳前由 `TBLQCITEMFACTOR.FACTORONLINE='Y'` 白名單篩選 `factorvalues` JSONB。
- [x] 變更比較依 FactorSerial＋SPCID＋StartTime，穩定排序並記錄為較舊畫面跨 SPCID 比較問題的修正。完整 timeline 上限 30,000 筆、管制圖 250 組、日期區間 366 天、結果 20,000 筆、頁面最多 100 筆；超限回錯誤，不會截斷歷程或破壞前一筆比較。
- [x] 2026-11-23 已部署 SC215 API／Web 至正式站，並以 app-browser Demo 登入後從「品質管理 → SPC分析 → 管制線修改紀錄」開啟：無條件與無效 QC Item 查詢皆正常顯示 0 筆；起日晚於迄日顯示明確錯誤；超過 366 天顯示限制訊息；關閉及由三層選單重開正常；瀏覽器 console 無錯誤。API 與頁面均正常回應。
- [ ] YMES PostgreSQL 的 `TBLSPCQCCHARTBASIS` 目前 0 筆，因此無法用正式資料驗證有列結果、日期嚴格端點排除及分頁；有可用的正式／測試資料或公司端核准的 fixture 後補驗。此次未建立測試資料。
- [x] 驗收後已更新部署與本模組紀錄；接續正常同步 GitHub，確認最新公司端交接，再處理下一項。
- [x] 公司端原交接只包含 DEV／來源規格，正式 API 由家用端依 source DDL／live schema 實作；公司端更新後，SC216 與 SC301–SC303 已交付，下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC214 管制圖分析_以要因查詢（2026-11-23）

公司端依 `frmQueryBarControlChartByFactor`、標準 `wsSPC.LoadControlChartDataByFactor`／`kcSPC.LoadControlChartDataByFactor` 和共用 SC206 chart analysis 流程完成 [SC214 DEV 頁](docs/modules/SPC/管制圖分析以要因查詢.md)，路由 `/YMES/SPC/ControlChartAnalysisByFactor`。含 Factor 多選、KeyNode、FactorSerial 群組結果、Query Data／Chart／Histogram 假互動。

- [ ] Pull 後比對 QC Chart Basis、Variable FactorLog 與已部署 migrations；沿用 QC302／QC205／QC210 references，SC214 沒有新增業務表。桌機本輪沒有受保護 Oracle profile，未連 Oracle／YMES PostgreSQL。
- [ ] 正式 summary API 決定是否保持舊行為：舊 Service 未傳 QCItemNo，故 Core 查詢不限 QCI；舊 Core 也未以日期篩 summary。若新增 QCI／日期條件，記錄差異並更新 UI contract。
- [ ] Factor 欄位名稱由授權 QC Item metadata allowlist 控制，Factor 多值轉成 query array，值全部參數化；不同 Factor AND、同因子多值 OR。限制 lookup、條件數、日期跨度與結果列數，穩定排序／分頁。
- [ ] Drilldown 重用 SC206 的通用圖表分析 API；以 SC214 ACL、所選 FactorSerial／QCItemNo 限制資料，支援 Query Data／Chart／Histogram、日期／LatestLots、ShowAllData 與 ERF。避免把 SC214 舊 Core 的動態欄位 SQL 複製到 API。
- [x] 公司端只交付 DEV／來源規格，未建 schema 或實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC213 出貨報告（SPC COA）（2026-11-23）

公司端依 `frmSPC_COA`、標準／THEIL `wsSPC.LoadLotSPCMeasureData` 與 `kcSPC.LoadLotMeasureData` 完成 [SC213 DEV 頁](docs/modules/SPC/出貨報告.md)，路由 `/YMES/SPC/CoaReport`。含 Variable／Attribute QC Item 與計量群組選擇、可選日期、Lot／MO／Product／OP 條件、每組最新結果、Factor 欄位顯示、COA template token 預覽與本機假輸出。

- [ ] Pull 後核對 Variable／Attribute SPC 主表與明細、Product lookup 及 migrations；`TBLSPCATTDETAILLOGCOMPONENT`、`TBLSPCXLSFILE` 缺可信 Oracle DDL／metadata／PostgreSQL CREATE-only，無可靠 metadata 前不要推測 schema。桌機本輪沒有 Oracle profile，未連 Oracle 或 YMES PostgreSQL。
- [ ] 正式 COA query 需限日期跨度、QC Item／Lot 數、結果列數及 Attribute error/component/tape 明細筆數；Factor 欄識別字由 metadata allowlist 控制，其他條件參數化。舊語意是先跨全期取每組 QCItemNo＋LotNo 最新資料，再對該筆套日期篩選。
- [ ] OPNo 雖從 Form 傳入 XML，但標準與 THEIL Service 未解析，Core 也無 OPNo 參數；決定正式 API 是修正並套用 OPNo，或相容地明示不生效。不要把畫面送參數當成舊系統確實有篩選。
- [ ] `TBLSPCXLSFILE` 模板 API／輸出須有 SC213 ACL、XlsType allowlist、完整 bytes、檔案大小／格式／檔名限制；不依賴伺服器端 Excel COM，也不要未確認契約就將本機 COA 模板 seed 到正式 DB。
- [x] 公司端僅交付 DEV／來源規格，未連 YMES PostgreSQL、未新增正式 API/schema；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC212 計數型管制圖（2026-11-23）

公司端依 `frmQueryAttChart`／`frmAnsAttChart`／`frmAnsAttChartSetLimit`、標準 `wsSPC`、`kcSPC` 完成 [SC212 DEV 頁](docs/modules/SPC/計數型管制圖.md)，路由 `/YMES/SPC/AttributeChart`。DEV 假資料包含 Attribute QC Item／Factor、可選日期、Normal／Excluded、P Scrap／np Scrap／C Defect／U Defect、選點原因、界線與 Lot 狀態本機互動。

- [ ] Pull 後比對 `TBLSPCATTBASISLOG`／`TBLSPCATTDETAILLOG`／`TBLQCREASONBASIS`／`TBLSPCATTLIMIT` live schema 與既有 migration。`TBLSPCATTCHARTLIMIT` 在 repo 缺 Oracle DDL／metadata／PG CREATE-only；Core 會依 FactorNo 動態 `ALTER TABLE`，不可以照搬或猜建，先查 live schema／可信 MESTEST metadata。
- [ ] 提供登入與 SC212 Function ACL 保護的 Attribute QC Item (`ChartControl=1`)／Factor metadata lookup、限量查詢批次列／圖表界線 API，以及限定查詢結果 SPCSerial 的 Error detail API。ParameterType 0／1 依授權 lookup，2 為文字條件。
- [ ] P 圖值 `ScrapQty/SampleQty`、np 圖值 `ScrapQty`、C 圖值 `DefectQty`、U 圖值 `DefectQty/SampleQty`。Normal (`Excluded=0`) 批次計算基準；P/U 依各批 SampleQty 產生變動界線，np/C 使用 count limit；Excluded 點仍顯示但不納入基準。`US/LS` 是 OOS 規格線，與 `UCL/LCL` 控制界線分開。
- [ ] 查詢條件 `Excluded=0/1/all`、日期可選、單一 QC Item 及 Factor values 全部參數化；FactorNo 欄名限該 QC Item metadata allowlist。設定日期跨度、批次／Factor／原因明細筆數上限。原因 `ErrorQty>0`，`ErrorType=0` 為 Scrap，其餘為 Defect。
- [ ] Lot 狀態更新核實登入者與 SPCSerial；管制界線須採固定 schema（Factor JSONB 或正規化子表），禁止依輸入 FactorNo 執行 DDL。對照舊 `UpdAttLotState`／`UpdSPCAttChartLimit` 的更新語意及交易。
- [x] 公司端只交付 DEV／來源規格，未連 YMES PostgreSQL、未建 migration／schema、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC211 拒收率／百萬不良數管制圖（2026-11-23）

公司端依 `frmQueryLRRandPPMChart`／`frmAnsLRRandPPMChart`／`frmSetLimitLine`、Customer／標準 Service 與標準 Core 完成 [SC211 DEV 頁](docs/modules/SPC/拒收率百萬不良數管制圖.md)，fallback `/YMES/SPC/LrrPpmChart`。以假資料模擬週／月／年彙總、Lot Report State、Factor、LRR、Scrap／Defect PPM、期間摘要與手動目標線。

- [ ] Pull 後核對 `TBLSPCATTBASISLOG` live schema／既有 migration 並沿用 Attribute references；此模組沒有新增業務表。若支援 VISERA 企業週曆，先核對 `TBLSYSCALENDAR` live schema；repo 缺 Oracle DDL／metadata／PostgreSQL CREATE-only，沒有可信 metadata 前不要猜建。
- [ ] 提供登入與 SC211 Function ACL 保護的單一 Attribute QC Item／Factor lookup，以及限量唯讀 LRR／PPM 彙總 API。核對 `Result=0` 才是 Accept，其餘 Result 均計拒收；Excluded 0／1／全選語意、週／月／年區間，回傳 TotalSampleQty／TotalScrapQty／TotalDefectQty／TotalLotQty／TotalRejectLotQty。
- [ ] LRR 以 `TotalRejectLotQty / TotalLotQty` 回傳 0–1 比率；Scrap／Defect PPM 各自以對應數量除 `TotalSampleQty × 1,000,000`。驗證日期跨度、零分母與最大期間筆數。所有 QC Item／日期／狀態／Factor values 參數化；FactorNo 欄位識別字限於授權 QC Item 的 metadata allowlist。手動 limit 為 client 視圖設定，初版不需持久化。
- [x] 公司端未連 YMES PostgreSQL，未新增 migration／schema／正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC210 柏拉圖分析（2026-11-23）

公司端依 `frmQueryPareto`／`frmAnsPareto` 及 Detail／Rank／Section／Fishbone／Last4Week forms、Customer／標準 `wsSPC.LoadSPCAttLogData` 和 `kcSPC` 完成 [SC210 DEV 頁](docs/modules/SPC/柏拉圖分析.md)，fallback `/YMES/SPC/ParetoDiagram`。查詢可選一個或多個 Attribute QC Item、日期和 Factor 聯集；結果在本機假資料上做狀態／重測／ReasonType 篩選、ErrorNo 聚合、五種排序與延伸視圖。

- [ ] Pull 後比對 `TBLSPCATTBASISLOG`／`TBLSPCATTDETAILLOG`／`TBLQCREASONBASIS` live schema／migrations；Section Detail 額外讀 `TBLSPCATTDETAILLOGSECTION`，repo 缺該表 Oracle DDL／metadata／PG CREATE-only，先核 live schema，無可信 DDL 前不要猜建表。
- [ ] 提供登入與 SC210 Function 權限保護的 QC Item／Factor metadata lookup 與限量 Attribute Pareto query；FactorNo 由相關 QC Item metadata allowlist 控制，QC Item／Factor values／日期全部參數化。限制日期跨度、QC Item 數、批次與 Error detail 筆數，說清 `ErrorLotNum` 舊語意是 reason log row 次數而非 distinct Lot 數。
- [ ] Section Detail API 需同時限定日期、Factor、Reason、Excluded 與 DefectType；核對 `wsPRD.LoadProductProperty` 對 PCS 所需版數／片數欄位。公司端 Export／Save／Print 僅模擬，沒有產生檔案。
- [x] 公司端未連 YMES PostgreSQL、未新增 migration／schema／正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC209 不良率管制圖看板（2026-11-23）

公司端依主／子 Form、Customer `wsQC`／`wsSPC`、標準 `kcSPC` 完成 [SC209 DEV 頁](docs/modules/SPC/不良率管制圖看板.md)，fallback `/YMES/SPC/PChartSignboard`。來源以 Attribute QC Item、Factor 條件、最近 `LimitLotNum` 批次繪製 ScrapQty／SampleQty；查詢還載入 `TBLSPCATTLIMIT`、ErrorType 0 明細與 violation／rule。DEV 的資料、Factor、limit、違規與明細皆為本機假資料。

- [ ] Pull 後核對 Attribute basis/detail、`TBLQCREASONBASIS`、`TBLQCRULEBASIS`、`TBLSPCATTLIMIT` 與 `TBLSPCATTVIOLATIONCONTENT` 的 live schema／既有 migrations；缺少 violation content DDL／metadata 時不要猜建表，先取得 MESTEST 唯讀 metadata。
- [ ] 提供登入與 SC209 Function 權限保護的 Attribute QC Item／Factor lookup、限量 P Chart read API。回傳依 `LimitLotNum` 限制的 logs、ErrorType 0 detail、匹配 limits、violations、rules；detail／violation 限定於回傳 SPCSerial，避免來源目前無上限的全歷史查詢。
- [ ] FactorNo 僅接受該 QC Item metadata allowlist 內識別字；QC Item、Factor values 等一律 SQL parameters。多值以 array parameters 傳送；刷新依 client interval 並做請求節流。公司端沒有連 PostgreSQL、沒有新增 migration/schema 或正式 API。
- [x] 公司端 DEV／規格交接完成；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC208 散佈圖分析（2026-11-23）

公司端依 `frmQueryScatterChart`／`frmAnsScatterChart`／`ScatterChartLayer`、Customer `wsSPC.LoadScatterChartData` 與標準 `kcSPC.LoadScatterChartData` 完成 [SC208 DEV 頁](docs/modules/SPC/散佈圖分析.md)，fallback `/YMES/SPC/ScatterDiagram`。DEV 以兩個 QC Item 的共同 FactorNo 篩選資料，按 LotNo + SerialNo 配對，展示 Scatter Chart、correlation、slope、intercept、mean、variance 及資料列；全部為本機假資料與近似公式。

- [ ] Pull 後比對 `TBLSPCVARFACTORLOG`／`TBLSPCVARDETAILLOG` live schema／migrations；沿用 QC205 source DDL、QC210 CREATE-only references，不重建已存在表。公司端受保護 Oracle profile 不存在，本輪未連 Oracle。
- [ ] 提供登入與 SC208 Function 權限保護的 QC Item／共同 Factor metadata lookup 及限量唯讀 query。FactorNo 僅可由兩個 QC Item 的 Factor metadata 交集 allowlist 產生；FactorValue、日期、LotState、LotResult 與 QC Item 一律參數化。
- [ ] 核對 Legacy Core 先分別讀取兩組 Item，再以 LotNo + SerialNo 配對、重複鍵只取第一筆的實際效果；確認正式 LotState／Result、排序、一致性及 ScatterChartLayer 的整數四捨五入統計與零變異處理。設日期跨度／配對筆數上限及穩定排序。
- [ ] Save Graph／Export 若正式開放，另訂格式、檔案大小、授權與覆寫語意；公司 DEV 僅模擬，不產生本機檔案。
- [x] 公司端只交付 DEV／來源規格與 handoff，未連 YMES PostgreSQL、未建 migration／schema、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC207 彙整分析圖（2026-11-23）

公司端依 `frmQueryLineBarChart`／共用 `frmAnsLineBarChart`、`wsSPC.LoadVarQCItemChartDataLog`、`kcQC`／`kcSPC` 完成 [SC207 DEV 頁](docs/modules/SPC/彙整分析圖.md)，fallback `/YMES/SPC/LineChartAnalysis`。DEV 模擬 QC Item、ParameterType 要因多選／自由輸入、日期、Short-Run relative／absolute、QCItem Test Data／Line Chart／Histogram／FactorAnalysis／MaxMinMean；資料、圖表、limits、Cp／Cpk 均為本機假資料。

- [ ] Pull 後比對 YMES PostgreSQL live schema／migrations；沿用 QC302／QC205／QC210 references，不重建 SPC 執行表。核實 `TBLSPCLIMIT` fallback 是否已有 live schema／migration；repo 缺同版 Oracle DDL／metadata／CREATE-only，可靠 DDL 前不推測 CREATE。
- [ ] 提供登入與 SC207 Function 權限保護的 QC Item／Factor lookup、日期／Factor 限量分析 API；Factor 欄位依 QC Item metadata allowlist，值參數化。重用正式 Core 的 FactorSerial／LatestLots、Chart Basis／interval limits、QC Rule、Violation、Spec fallback 與 Statistic 語意。
- [ ] 若正式端提供 Save Graph，另定格式、bytes 上限、檔名／覆寫與授權；Print Graph 保持 client-side。
- [x] 公司端只交付 DEV／來源規格與 handoff，未連 Oracle／YMES PostgreSQL、未建立 migration／schema、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC206 管制圖分析（2026-11-23）

公司端依 `frmQueryBarControlChart`／`frmAnsLineBarChart`、`wsQC`／`wsSPC`、`kcQC`／`kcSPC` 完成 [SC206 DEV 頁](docs/modules/SPC/管制圖分析.md)，fallback `/YMES/SPC/ControlChartAnalysis`。DEV 模擬 QC Item／FactorSerial 群組、一般／短程圖、X-R／X-S／X-Rm、資料點／Histogram、ERF／Hold 標示與 Refresh／Save／Print；全部資料、圖表和統計為頁面記憶體假資料。

- [ ] Pull 後比對 QC／SYS lookup、QC302 Chart Basis／Detail／Rule、QC205／QC210 計量 Factor／Statistic／Detail／Limit／Violation 表及 YMES PostgreSQL live schema／migrations；沿用現有 references，不重建既有表。
- [ ] 核實 `TBLSPCLIMIT` fallback 的 live schema／欄位／是否已由 migration 建立。repo 缺同版 Oracle source DDL／metadata 與 PostgreSQL CREATE-only；家用端取得可靠資料前不新增推測 CREATE／migration。
- [ ] 提供登入與 SC206 Function 權限保護的 QC Item／Factor lookup、FactorSerial 群組及分析資料限量 API。日期／最近批數／KeyNode／chart mode 驗證並參數化；動態 Factor 欄名由 QC Item Factor metadata allowlist 決定，設日期跨度／筆數上限與穩定排序。
- [ ] 正式分析應重用或移植 Core ChartType、sample size、limit、QC Rule、ERF／Hold 與 violation 語意；DEV Cp／Cpk、界線、違規點、Histogram 僅為展示簡化值。若提供 Save Graph，另訂 Function 授權、格式／bytes 上限、檔名與覆寫規則。
- [x] 公司端僅交付 DEV／規格與 handoff，未連 Oracle／YMES PostgreSQL、未建立 migration／schema、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC205 管制圖看板（2026-11-23）

公司端依 `frmQueryChartSignBoard`／`frmVar_ChartSignBoard`、`wsQC`／`wsSPC`、`kcQC`／`kcSPC` 完成 [SC205 DEV 頁](docs/modules/SPC/管制圖看板.md)，fallback `/YMES/SPC/ChartSignboard`。DEV 模擬 QC Item／FactorSerial 群組查詢、X-R／X-S／X-Rm 圖表、能力指標、違規點明細、刷新與 Save Graph 提示；所有資料為固定假資料。

- [ ] Pull 後比對 QC／SYS lookup、`TBLSPCQCCHARTBASIS`／`TBLSPCQCCHARTDETAILLOG`、`TBLSPCVARFACTORLOG`／`TBLSPCVARFACTORONLINE`／`TBLSPCVARDETAILONLINE`／`TBLSPCVARVIOLATIONCONTENT`／`TBLQCRULEBASIS` 等 live schema 與 migrations；SC205 使用既有 QC302／QC205 Oracle／PG references，不新建重複 schema。
- [ ] 提供登入及 SC205 Function 權限保護的 QC Item、Factor、FactorSerial summary、chart data 限量 API；查詢條件參數化，IssueState／ChartControl／DataType allowlist，Factor metadata 控制動態欄名，限制資料筆數／圖表時間窗。
- [ ] 正式圖表重用／移植相同 Core ChartType、sample size、SPC 限值、統計、QC Rule 與 violation 算法；DEV 假 Cp／Cpk、界線及違規點不得作為正式結果。若保留 Save Graph，需授權、格式／bytes 上限、伺服端安全檔名及覆寫語意；無需求可不開放。
- [x] 公司端僅交付 DEV／規格，未連 YMES PostgreSQL、未建立 migration／schema、未實作正式 API；下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC204 Excel 匯出樣板（2026-11-23）

公司端依 `frmXlsSourceFileControl`／Customer `wsSPC`／標準 `kcSPC` 完成 [SC204 DEV 頁](docs/modules/SPC/Excel匯出樣板.md)，fallback `/YMES/SPC/XlsSourceFileControl`。DEV 模擬四種 XlsType、樣板 metadata、Add／Edit／Copy／多選 Delete／Download；不讀取或傳送本機檔案 bytes。

- [ ] Pull 後比對 YMES PostgreSQL live schema／migrations。`TBLSPCXLSFILE` 缺同版 Oracle source DDL／metadata／PG CREATE-only；取得可靠 Oracle metadata 前，不依 Core SQL 推測欄位、Blob、PK／unique、index 或 constraint。桌機受保護 Oracle profile 不存在。
- [ ] 若需建表，先以唯讀 Oracle `DBMS_METADATA`／資料字典取得 DDL、欄位 nullability／長度、PK／unique／index，再對照 live schema，補 CREATE-only reference 及單一 forward migration。確認 BLOB mapping、現有檔案大小／類型與授權。
- [ ] 重寫 Core 僅支援 Oracle／MSSQL 的 BLOB access 為 PostgreSQL API；使用登入與 SC204 Function 權限、XlsType allowlist 0–3、參數化 CRUD、上傳 bytes 上限／副檔名與內容驗證、檔名路徑安全、分頁／expected version。批次刪除定義全成交易或逐筆結果並記錄 SYS EventLog。
- [ ] 修正 legacy Form `FileStream.Read(...Length - 1)` 可能少一 byte；Core Add 對 null BLOB 不寫入但 Service 仍回成功，需改為明確錯誤。檢查 Copy 後 XlsNo 唯一性／Creator/CreateDate、Add seed 重複與 auto-seed 行為。AutoRPT selector 在舊 Designer 隱藏、ReportDefine handler 未實作；內建 Excel templates 是否部署另行決策。
- [x] 公司端僅交付 DEV／規格，未連 YMES PostgreSQL、未建立 migration／schema、未實作正式 API。SC204 後下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC203 資料修改記錄（2026-11-23）

公司端依 `frmQueryDataEditLog`／`wsSPC.LoadSPCDataHistory`／`kcSPC.LoadSPCDataHistory` 完成 [SC203 DEV 頁](docs/modules/SPC/資料修改記錄.md)，fallback `/YMES/SPC/DataEditLog`。DEV 模擬計量／計數歷程、QC Item／Editor／日期篩選與唯讀修改明細，不呼叫 Service、Oracle、YMES API 或資料庫。

- [ ] Pull 後比對 YMES PostgreSQL live schema／migrations。Variable `TBLSPCVAREDITLOG` 沿用 QC205／QC210 references；Attribute `TBLSPCATTEDITLOG` 來源 DDL 在 `mestest_qc_item_attributes_source_ddl.sql`，新增 CREATE-only handoff `mestest_qc_attribute_data_edit_log_create.sql`，不重建已存在資料表。
- [ ] 正式 API 使用登入及 SC203 Function 授權、QC Type allowlist、參數化 QC Item／Editor／日期條件、穩定排序、分頁／筆數上限。Editor lookup 應按 Attribute／Variable 對應表取 distinct UserID。
- [ ] 驗證兩種 edit-log 表的 nullable 欄位及 SC201 的 LogGroupSerial／刪除舊新值寫入約定；一般 API 保持唯讀。VISERA 的 IQC／IPQC／OQC 特例另查 `tblWIPCont_DefectcodeOld`／`TBLSPCATTBASISLOG` 的 live schema、metadata 與 Function 權限，不得假設等同 edit-log。
- [x] 公司端僅交付 DEV／規格／CREATE-only reference，未連 YMES PostgreSQL、未套用 migration／schema、未實作或驗收正式 API。SC204 已完成，下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC202 Lot 檢測資料（2026-11-23）

公司端依 THEIL_BU1 Form／`THEIL.wsSPC.LoadLotSPCMeasureData`／`MEStc_THEIL.clsSPC.LoadLotMeasureData` 完成 [SC202 DEV 頁](docs/modules/SPC/Lot檢測資料.md)，fallback `/YMES/SPC/DataByLotNo`。DEV 模擬 Lot／QC Item 查詢、計量與計數資料、Factor 條件、Lot 彙整與唯讀明細；不呼叫 Service、Oracle、YMES API 或資料庫。

- [ ] Pull 後比對 YMES PostgreSQL live schema／migrations。計量沿用 QC205／QC210 refs，計數沿用 QC item attribute refs；先核 existing schema 欄位，不重建既有 SPC 表。
- [ ] `TBLSPCAttDetailLogComponent` 缺同版 Oracle source DDL／metadata／CREATE-only。取得可靠來源前不得依 Core 查詢欄位推測建立此表；確認 live schema 是否已有可重用的元件缺陷資料。
- [ ] 正式 API 使用登入及 SC202 Function 授權、有限條件／分頁或結果上限。Lot／日期／計量／計數／QC Item／Collect Factor 條件應分開驗證與參數化；動態 Factor 欄名須從已核准 QC Item Factor metadata 白名單取得。
- [ ] 保留唯讀語意；核對計量明細／統計、計數 Basis／Detail／Component ReasonType 關聯、ShowName 與較大量 Lot 查詢效能。無 SC202 寫入 API。
- [x] 公司端僅交付 DEV／規格，未連 YMES PostgreSQL、未建 migration／schema、未實作或驗收正式 API。SC203、SC204 已完成，下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC201 SPC 資料維護（2026-11-23）

公司端依 `frmQueryData_THEIL_BU1`、`frmAnsAttRawData_THEIL_BU1`、`frmAnsVarRawData`、`wsSPC`、`clsSPC` 完成 [SC201 DEV 頁](docs/modules/SPC/SPC資料維護.md)，fallback `/YMES/SPC/DataMaintenance`。DEV 模擬計數／計量／群組查詢，Basis／缺陷／計量統計與 Raw Data／Data Log、編修與刪除權限、修改說明、管制圖刪除警告及 Hold 補開 ERF；不呼叫 Service、Oracle、YMES API 或資料庫。

- [ ] Pull 後比對 YMES PostgreSQL live schema／migrations。計數結構沿用 `mestest_qc_item_attributes_*`，計量沿用 `mestest_qc205_*`／`mestest_qc210_*` references；先核 reference 與 live schema 版次、欄位差異，不建立重複 migration。
- [ ] `TBLWIPCONT_QCITEM`、`TBLWIPCONT_SAMPLECOMPONENT`、`TBLWIPCONT_DEFECTCODE` 缺同版 source DDL／metadata；取得可靠 Oracle metadata 前不建立猜測 CREATE。逐一確認其他 `TBLSPCATT*`／`TBLSPCVAR*`、WIP／ERF 依賴的 live 欄位、PK、索引和既有 FK。
- [ ] 正式 API 需有限筆查詢、QC Item kind／IssueState、Lot／日期／Collect Factor 篩選與 Data Log；編修依登入者分別授權 `SPCDATAEDITATT`／`SPCDATAEDIT`，計量刪除另核 `THEIL.wsSPC.LoadUserDeleteGroup` 對應群組權限。採參數化查詢與伺服器端 concurrency token。
- [ ] 計數與計量更新／刪除需定義交易：SPC Basis／Detail／Factor／Statistic／Limit／Violation、WIP sample／QC item／defect 及 edit log；刪除若含 ERF，核對 ERF 子表刪除順序、WIP 回復行為與最後管制圖批次 `FactorSerial` 守門。計數 GoodQty = SampleQty - ScrapQty；計量更新重算統計但不重判 Result。
- [ ] Hold 無 ERF 時正式補開路徑需依 `WP_BRERFCreate` 契約（`ERFSource=1`、SPCSerial、RepairERF），不得由 SC201 API 直接建立 ERF；定義跨服務部分成功與重試／對帳。
- [x] 公司端僅交付 DEV／規格，未連 YMES PostgreSQL、未實作正式 API/schema。SC202–SC214 已完成，下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC108 進料檢驗_元件（2026-11-23）

公司端依 `frmIncomingQCFormComponent`／Def／QC Item Map、`wsSPC`、`clsSPC`、`clsBasis_UPD` 完成 [SC108 DEV 頁](docs/modules/SPC/進料檢驗_元件.md)，fallback `/YMES/SPC/IncomingQCFormComponent`。DEV 含七種狀態、Header CRUD／Confirm、元件序號清單匯入／貼上、Map、SPC 假結果、Receive／Reject／Concession callback 模擬及 Revise；不呼叫 MES／SPC／ERP／ERF 服務或資料庫。

- [ ] 先核對 YMES PostgreSQL live schema／migrations。`TBLSPCIQCFORMCOMPONENT`、`TBLSPCIQCFORMCOMPQCITEMMAP`、`TBLSPCIQCCOMPONENT` 缺同版 Oracle source DDL／metadata／PG CREATE-only；公司桌機無受保護 Oracle profile，未猜欄位／鍵／索引。取得可靠結構後才決定必要 CREATE／migration。
- [ ] 實作受登入與 SC108 Function 授權的限量 Header 查詢與 CRUD／Copy／serial reservation；核物料、供應商、ERP source ownership。Map／元件清單以參數化 SQL 操作；元件明細以單一交易整組取代，檢查重複 ComponentNo 與 count = Header Qty。Confirm 使用 DataStamp CAS，並同時核查 Header、Map、元件明細交易邊界。
- [ ] 修正／處理來源 Core 刪 Header 時未見刪 `TBLSPCIQCCOMPONENT` 明細的 orphan 風險。核查 `UpdIQCFormComponentQCItemMapResult` 重複執行 Map SQL collection 的實際 helper 效果；SPC 結果更新、最後項目完成與 Header Status 2／FinishTime 應原子化。
- [ ] 逐一核實 ERP incoming／OS 及 TIPTOP、WFGP、T100、TIPTOPICD、E10ICD callback；保存 idempotency、request／response、重試／對帳與外部成功後本機 CAS 失敗補償。定義 Receive／Reject／Concession／Revise 與 `SPCInspAbnormalHoldLot` → `WP_BRERFCreate` 的交易／部分成功處理。
- [x] 公司端僅交付 DEV／規格，未連 YMES PostgreSQL、未實作正式 API/schema、未執行 build／test／browser。SC109 不在清冊；SC201–SC214 已完成，下一個未完成 SPC FunctionKey 為 SC501。

## 公司端交接：SC107 匯入計量檢測數據（2026-11-23）

公司端依 `frmImport_VarMeasureData`／inline Designer、`frmFileTypeSelect`、`wsSPC.AutoBRSPCContorl_Var`／`LoadSPCImportData`、`clsMDS.funAutoBRSPCContorl_Var`、`clsSPC.UpdVar_TestValue`／SPC Lot QC List 完成 [SC107 DEV 頁](docs/modules/SPC/匯入計量檢測數據.md)，fallback `/YMES/SPC/VariableMeasurementImport`。DEV 模擬一般／元件欄位模式、XLSX／CSV、逐列選取、Check／Save、Core 常見檢查結果及成功鎖定；不呼叫 SPC Core、ERP、ERF、mail 或資料庫。

- [ ] Service `LoadSPCImportData`／Core `SELECT * FROM TBLSPCImportData WHERE LotNo IS NOT NULL` 在 SC107 主 Form 未見呼叫。確認其他 WinForms／整合呼叫端；只有確認正式功能需求後才決定新增 API/schema。此表 repo 缺 Oracle source DDL／metadata 與 PG CREATE-only，先取得可靠 DDL，再比對 live schema／migration。
- [ ] SC107 Save 經 `clsMDS.funAutoBRSPCContorl_Var`，再經 `clsSPC.UpdVar_TestValue`、`UpdSpcLotQCList`、`AddSPCVarLimitContent`、`AddSPCViolationContent`，也可能建立 ERF／寄信。將實際版次需寫入的 Online／Log／Statistic／Factor／Limit／Violation／待檢表與 SC101 handoff、現有 QC205 references、live schema逐一對照，不把 references 當完整交易清單；公司桌機無受保護 Oracle profile，本次未查詢或新增猜測 SQL。
- [ ] 提供登入／FunctionNo 授權的 XLS／XLSX 預覽、逐列 Check、Save API。server 重新驗證 Lot／QC Item／Factor／Chart、列選取與量測格式；以交易保存結果並回傳逐列狀態，核實 serial 配置與重試冪等、同批部分失敗、WIP／ERF／通知部分成功補償。瀏覽器的 Check 結果不能當儲存授權。
- [x] SC107 公司端 handoff 完成；SC108「進料檢驗_元件」已接續交付。

## 公司端交接：SC106 出貨檢驗單（2026-11-23）

公司端依 `frmOQCForm`／`frmOQCFormDef`／QC Item Map、`wsSPC`／`wsPRD`／`wsWIP`／`wsSYS`／`funQC_Update`、`clsSPC`／`clsBasis_UPD` 完成 [SC106 DEV 頁](docs/modules/SPC/出貨檢驗單.md)，fallback `/YMES/SPC/OutgoingQCForm`。DEV 模擬五狀態、Header CRUD／Copy／Confirm、QC Item Map、SPC 假結果、ERP callback 成功／失敗，以及 ERP 來源單待檢退回未確認；不呼叫 SPC／ERP／ERF API 或資料庫。

- [ ] `TBLSPCOQCFORMQCITEMMAP` 沿用 repo QC216 Oracle DDL／PG CREATE reference；Header `TBLSPCOQCFORM` 缺同版 Oracle source DDL／metadata 與 PG CREATE-only。桌機受保護 profile 不存在，未猜 Header 欄位、PK 或索引；家用端須先比對 live schema／migration，並取得允許的可靠字典資料再建立 CREATE-only。
- [ ] 正式 API 核對 OQC header 欄位、ERPSourceNo／Seq、CallBackType、InspDocLink 及 DataStamp；限制查詢、參數化 CRUD／Map、confirm／待檢刪除或 ERP 退回、SPC 結果／自動完成交易。特別查核來源 `UpdOQCFormQCItemMapResult` 對 Map collection 的重複執行。
- [ ] TIPTOP／T100 ERP callback 狀態 mapping、idempotency／retry／對帳及外部成功後才寫本地 Status；確認 WinForms WFGP skip 分支。驗證 OP `SPCInspAbnormalHoldLot` 觸發 `WP_BRERFCreate` 的交易與部分成功補償。
- [x] SC106 公司端 handoff 完成；清冊下一項 SC107「匯入計量檢測數據」已完成，公司端最新交接為 SC107。

## 公司端交接：SC105 PQC 檢驗單（2026-11-23）

公司端依 `frmIPQCForm`／`frmIPQCFormDef`／QC Item Map、`wsSPC`／`wsPRD`／`wsWIP`／`wsSYS`、`clsSPC`／`clsBasis_UPD` 完成 [SC105 DEV 頁](docs/modules/SPC/PQC檢驗單.md)，fallback `/YMES/SPC/InProcessQCForm`。DEV 模擬六個狀態、Product／Module／Lot 帶入、單據 CRUD／Copy／Confirm、QC Item Map、SPC 假結果、SFT 數量守恆、允收／拒收／特採及 WIP Hold／Wait 提示；不呼叫 MES／SFT／WIP API 或資料庫。

- [ ] `TBLSPCIPQCFORM` Oracle source DDL 與 PG CREATE-only 已有 repo WP201 reference，先比對功能欄位用途與 YMES live schema／migration，不重複建表。`TBLSPCIPQCFORMQCITEMMAP` 缺同版 Oracle DDL／metadata 與 PG CREATE-only；profile 不存在前不要猜 Map 欄位／鍵／索引或建立 SQL。
- [ ] 正式 API 重驗 ModuleType/Product／Module／Lot 狀態／OP／ProductVersion／QC Item eligibility、`IPQCFORMNO` 序號及 DataStamp CAS；以參數化限量查詢實作主單／Map CRUD、Confirm／待檢未開始刪除、逐項 SPC 結果及最後一項完成交易。
- [ ] SFT callback 檢查 `Good + Defect + Return + Rework + Unknown - Surplus = Qty`，保存 idempotency key／request／response／狀態與重試對帳。拒收 + `S_OffLineHold=1` 時核實 QCItemType／Result、Lot Status／OPStatus 對 WIP／ERF Hold／Wait 的副作用、順序、部分成功與補償；callback／WIP 成功前不得提前更新本地 Status。
- [x] SC105 公司端 handoff 已完成；清冊下一項 SC106「出貨檢驗單」。

## 公司端交接：SC104 終檢檢驗單（2026-11-23）

公司端依 `frmFQCForm`／`frmFQCFormDef`／`frmFQCFormQCItemMap`、`wsSPC`／`wsPRD`／`wsWIP`／`wsSYS`、`clsSPC`／`clsBasis_UPD` 完成 [SC104 DEV 頁](docs/modules/SPC/終檢檢驗單.md)，fallback `/YMES/SPC/FinalQCForm`。DEV 模擬五個主單狀態、單據 CRUD／Copy／Confirm、待檢頁未開始單據刪除、產品／工序／批號帶 QC Item、Map 維護、SPC 假結果、允收／拒收及狀態稽核；不呼叫 MES／ERP API 或資料庫。

- [ ] `TBLSPCFQCFORM` 缺同版 Oracle source DDL／metadata 及 PG CREATE-only。QC Item Map `TBLSPCFQCFORMQCITEMMAP` 有 QC216 Oracle source DDL 與 PG CREATE reference；先核對 live schema／migration 再沿用，不重複建立。取得可靠主表 DDL 前不要依 Core SQL 推測主表欄位、PK、索引或 FK。
- [ ] 正式實作 FQC 主單／Map／產品／工序／Lot 查詢與 CRUD／transition API：驗證登入及 FunctionNo 權限、Lot 與產品版本狀態、QC Item eligibility、序號配置、DataStamp CAS；SQL 參數化並限制查詢筆數，主單與初始 Map、刪除、Confirm／待檢未開始刪除、逐項量測結果及最後項目完成需定義交易邊界。
- [ ] 整合 Workflow／TIPTOP／WFGP／T100 `funQC_Update`，確認 ERP source／seq、FQC 類型、產品與允收／拒收全數 Qty payload；保存 callback idempotency key／request／response／狀態，驗證重試、逾時對帳及補償。外部 callback 成功後才轉 MES Status 3／4。公司端 DEV 不呼叫 callback，也不連 PostgreSQL、不實作或驗收正式 API/schema。
- [x] 家用端 app-browser 驗收 SC104：選單三層路由、五個狀態、查詢、Add 必填與單號、Lot 帶入產品／工序／版本／客戶／數量及 QC Item、Edit／Copy／Delete、Confirm、退回限制、SPC 各項結果、允收／拒收與修改稽核欄位。只用 DEV 記憶體假資料，未呼叫 API／設備／ERP／資料庫；細節見模組文件。
- [x] 重開機後正式站可載入並截圖；本機開發區 Demo 登入與 SC103／SC104 頁面操作正常。`vue-tsc --noEmit` 通過；Vite 7.3.7 build 通過（905 modules），僅保留既有約 4.87 MB 主 bundle 大於 500 KB 的警告。
- [x] 同步 `b99034c` 公司端 SC104 handoff，以一般 merge `a94fa5c` 整合；SC103 `TBLSPCINCOMINGQCFORM` 與 SC104 `TBLSPCFQCFORM` 主表 DDL／metadata 仍缺，已分別要求公司端補交於 `todolist_officepc.md`。未猜 schema 或建立錯誤 SQL。
- [x] SC104 公司端 handoff 已完成；清冊下一項 SC105「PQC 檢驗單」。

## 公司端交接：SC103 進料檢驗單（2026-11-23）

公司端依 `frmIncomingQCForm`／`frmIncomingQCFormDef`／QC Item Map、`wsSPC`／`wsMTL`／`wsSYS`／`wsOP`、`clsSPC`／`clsBasis_UPD` 完成 [SC103 DEV 頁](docs/modules/SPC/進料檢驗單.md)，fallback `/YMES/SPC/IncomingQCForm`。DEV 模擬 7 個主單狀態、CRUD、物料帶 QC Item、Map 維護、SPC 假完成、收貨／驗退／特採及複判；不呼叫 MES／ERP API 或資料庫。

- [ ] `TBLSPCINCOMINGQCFORM` 缺同版 Oracle source DDL／metadata 及 PG CREATE-only。QC Item Map `TBLSPCINCOMINGQCFORMQCITEMMAP` 有 QC216 的 Oracle source DDL 與 PG CREATE reference，先核對既有 live schema／migration 再沿用，不重複建表。主表 DDL 到手前不要依 Core SQL 推測欄位、PK、索引或 FK。
- [ ] 正式實作 SC103 主單／Map lookup 與 CRUD／transition API：登入 FunctionNo 授權、物料／供應商／ERP-owned 與 QCItem eligibility、序號配置、DataStamp CAS、Qty 與狀態重驗、參數化限量查詢；定義 Add/Edit/Delete/Confirm、Map 更新、SPC結果與收貨／驗退／特採的 transaction 邊界。
- [ ] 整合 `CallBackType` 支援的 Workflow／TIPTOP／WFGP／T100／E10ICD／sQMS，設計 idempotency key、callback audit、逾時對帳與補償；核實 ERP／WIP／ERF 及 QC Form 結果回寫順序。公司端 DEV 未呼叫外部 callback，也不連 PostgreSQL、不實作或驗收正式 API/schema。
- [x] 家用端 app-browser 驗收 SC103：搜尋與日期篩選、Add 必填／單號、物料帶入 QC Item、供應商與 Map 加／移除、Add／Edit／Copy／Delete、Confirm、SPC 多項完成與退回守門、Receive 數量合計檢查、Reject／Concession／Revise。僅 DEV 記憶體假資料，沒有呼叫 API 或寫入資料庫；操作細節見模組文件。
- [x] SC103 公司端 handoff 已完成；清冊下一項 SC104「終檢檢驗單」。

## 公司端交接：SC102 SPC 量測數據收集_計量連續（2026-11-23）

公司端依 `frmSPCOnlineControl_test`、動態載入 `frmVar_MeasureContinuous`、`wsSPC.UpdVar_TestValue/UpdVar_LotData` 與 `clsSPC` 完成 [SC102 DEV 頁](docs/modules/SPC/SPC量測數據收集_計量連續.md)，fallback `/YMES/SPC/OnlineControlContinue`。DEV 模擬連續逐點輸入、假設備填值、貼上數值匯入、規格提示、Save、Edit／ConfirmEdit／Reverse 與歷程；不呼叫 API、設備、ERP 或資料庫。

- [ ] SC102 沿用 SC101 計量執行表：`TBLSPCVARDETAILONLINE/LOG`、`TBLSPCVARSTATISTICLOG`、`TBLSPCVARFACTORONLINE/LOG`、`TBLSPCVARLIMITCONTENT`、`TBLSPCUSERFACTORVALUE`；修改另有 edit log。缺同版 Oracle source DDL／metadata 與 PG CREATE-only，先取得可靠字典資料並核對 YMES live schema/migrations，再建必要 schema；不要照 Core SQL 猜欄位、鍵、索引或 FK。
- [ ] 正式提交需分辨 `UpdVar_TestValue` 新增與 `UpdVar_LotData` 修改，server 重驗使用者／FunctionNo／OP／QCItem／LotStamp／Factor／抽樣與規格規則；交易處理 SPC Serial、量測／Factor／統計／Limit snapshot、修改 audit，核實 WIP／QC Form／Lot／ERF／ERP 外部階段的部分成功契約及安全重試。
- [ ] RS232／設備驅動、本機 InspMachineSetup、公式、Chart Rule、客製 DLL、Component/Wafer 與實際 CSV/TXT/XLS 匯入格式未由公司端 DEV 模擬；依正式介面逐項整合驗收。SC102 DEV 不連 PostgreSQL、不實作或驗收正式 API/schema。
- [x] 家用端修正收集條件或 OP 權限改變後仍可用舊參數存檔的問題；app-browser 驗證權限錯誤停用 Save、Lot／抽樣計畫變更要求重新確認、貼上數值與超出規格提示、儲存歷程、ConfirmEdit 與 Reverse。所有資料僅存在本頁記憶體；細節見模組文件。
- [x] SC102 公司端 handoff 已完成；清冊下一項 SC103「進料檢驗單」。

## 公司端交接：SC101 SPC 量測數據收集（2026-11-23）

公司端已依 Customer THEIL_BU1 `frmSPCOnlineControl` 主 Form、計量／計數收集 DLL、`wsSPC`／`wsOP`／`wsQC` 及 `clsSPC` 完成 [SC101 DEV 頁](docs/modules/SPC/SPC量測數據收集.md)，fallback `/YMES/SPC/OnlineControl`。DEV 假模擬 OP／QCItem、計數／計量／群組收集；不呼叫 API、設備、ERP 或資料庫。

- [x] 家用端 app-browser 開發區驗收計數、計量、計量群組、群組減項、品管項目查找與無 SPC 權限作業站阻擋；確認樣本輸入／超限提醒／群組逐項必填及頁面內歷程可用。僅為 DEV 記憶體假資料，不寫資料庫。

- [ ] SC101 的 `TBLSPCVARDETAILONLINE/LOG`、`TBLSPCVARSTATISTICLOG`、`TBLSPCVARFACTORONLINE/LOG`、`TBLSPCVARLIMITCONTENT`、`TBLSPCATTDETAILLOG`、`TBLSPCATTBASISLOG`、`TBLSPCUSERFACTORVALUE` 缺同版 Oracle source DDL／metadata 及 PG CREATE-only。先取得可靠字典資料並核對 YMES live schema/migrations，再建必要 schema；不要照 Core SQL 猜欄位、PK、索引或 FK。
- [ ] 實作登入及 FunctionNo `SPC ONLIE CONTROL` 授權的 context／lookup：OP 可見及 SPC 權限、有效 Lot／產品、核准 QCItem 與 OP 關聯、Factor、抽樣計畫與參數、群組成員、限制／管制界線、重檢批及 Component／Wafer 資料；LotStamp 與權限在 server 重查。
- [ ] 計量、計數及群組提交分型處理；交易內配置 SPC Serial／Factor Serial，重驗抽樣／Factor／QCItem／Lot／規格，保存量測 Online+Log+Statistic 或計數 Basis+Detail+Factor。核實實際 WIP QC Item／Sample Component、Lot Result、ERF、QC Form／ERP 呼叫順序並明確定義原子邊界、部分結果與安全補償／重試。
- [ ] RS232／設備驅動、量測公式、AQL／SPC rule、special customer DLL、Group Deduction、Wafer／Component、樣本轉換、Union ERF、進料 FTP／附件及 ERP 介面需取得正式契約後逐項整合；公司端 DEV 不是這些流程的正式驗收。
- [x] SC101 公司端 DEV／規格 handoff 完成；公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

### 家用端同步與驗收紀錄（2026-11-23）

- [x] 同步發現公司端新增 ES108、ES301 及 SC101 DEV 提交；先保留家用端 ES107 API commit，再以一般 merge 整合公司端 `6d56a41`、`fe884d7`、`bd5bb41`，未 force push 或覆蓋公司提交。
- [x] app-browser 重開機後可開正式站、Demo 登入、操作並截圖；本機 DEV 頁重新登入後驗收 SC101 計數、計量、群組及減項收集；ES108 查詢／維護／複製／刪除流程；ES301 上機、互斥與既有掛載處理。詳細結果記在各模組 `.md`。
- [x] ES301 選取設備後清除先前必填錯誤的問題已修正，並由 app-browser 確認。
- [x] `.NET 9 Release build` 0 warning／0 error；Vue 型別檢查通過；Vite 7.3.7 build 896 modules 通過。保留既有 4.87 MB 主 bundle 超過 500 KB 的提示。
- [ ] 提交並同步以上驗收／文件修訂至 GitHub 後，再讀一次最新 `main` 與兩端待辦；SC101 9 張執行表 DDL／metadata 已列入公司端待辦，收到前不猜 schema。

## 公司端交接：ES301 配件上機（2026-11-23）

公司端依 `frmApplyEQPAccessory`、`wsEMS`／`wsEQP` 及 `clsEMSEquipment`／`clsAccState` 完成 [ES301 DEV 頁](docs/modules/EMS/配件上機作業.md)，fallback `/YMES/EMS/ApplyEquipmentAccessory`。DEV 模擬相容設備查找、Available Only、多選批次上機、既有掛載先下機提示、互斥阻擋與壽命提醒。

- [ ] Pull 最新 main 後核對 `tblemsaccviolatestatuschange`、`tblwipcont_accessory` live schema／migration；repo 缺同版 Oracle source DDL／metadata 與 CREATE-only，桌機受保護 Oracle profile 不存在。不要依 Core SQL 猜欄位／PK／index；取得可靠 DDL 後再補必要 migration。
- [ ] 正式 lookup／POST API 需登入授權，伺服器重驗設備類別與非 Chamber 設備、配件相容性／IssueState=2／Version、APPLY 控制、目前狀態／互斥、使用者狀態權限與既有掛載；所有 SQL 參數化並限量分頁。
- [ ] 以單一交易或明確部分成功契約更新 `TBLEMSEQPACCSTATE`／掛載歷程與 `TBLEMSACCESSORYSTATE`／狀態歷程，ACCSerialNo 需併發安全。若要移轉其他設備的既有配件，需處理其在製使用記錄 EndTime、下機／上機兩階段一致性及可補償結果；修正 legacy 下機傳目標設備而非現況設備、失敗後仍繼續 Apply 的缺陷。
- [x] ES301 公司端 DEV／規格已交接；公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端交接：ES108 設備能力設定（2026-11-23）

公司端依 `frmEQPCapMapping`／Def、`wsEMS` 與 `clsEMSEquipment` 完成 [ES108 DEV 頁](docs/modules/EMS/設備能力設定.md)，fallback `/YMES/EMS/EquipmentCapabilityMapping`。DEV 模擬查詢、能力條件編輯／複製的整組替換、逐條件開／關及多設備整組刪除。

- [ ] Pull 最新 main 後核對 `tblesmseqpcapmapping` live schema／migration／權限與引用。repo 沒有 Oracle DDL／metadata 或 CREATE-only，桌機受保護 profile 檔不存在；不要依 Core SQL 猜實體欄位、型別或 PK。需要時取得可靠 metadata 後再補 DDL。
- [ ] 正式查詢需登入及 `EQP CAP MAPPING` 授權、參數化 Equipment Type／Equipment No／CapItem filter、設備範圍驗證、穩定排序和限量分頁；CapItem 篩選左側設備集合後，右側需回傳選取設備完整 mapping。
- [ ] Add／Edit／Copy 以單一 transaction 整組替換；加入 expected-set／版本並發保護、能力項目／設備重驗、合法 Operand 與數值驗證、複合條件重複檢查。確認實體 schema 後再定 byte／字元長度，Audit Creator／時間由 server 設定。
- [ ] 開／關以完整條件鍵更新並校驗 expected status／row version。多列更新及多設備刪除要定義原子批次或逐列結果；刪除會清掉該設備全部能力條件，不能誤報部分成功。
- [x] ES108 公司端 DEV／規格已交接；公司端不連 PostgreSQL、不實作或驗收正式 API/schema。

## 公司端交接：ES107 設備能力項目設定（2026-11-23）

公司端依 `frmEQPCapBasis`／Def、`wsEMS` 與 `clsEMSEquipment`／`clsBasis_UPD` 完成 [ES107 DEV 頁](docs/modules/EMS/設備能力項目設定.md)，fallback `/YMES/EMS/EquipmentCapabilityBasis`。DEV 以頁面記憶體假資料模擬四種 IssueState、CapItem 搜尋、CRUD／Copy／Apply、依狀態刪除與核准分支。

- [x] Pull 最新 main 並核對 `tblemseqpcapbasis`／`tblprdopcapitem` live schema；以 migration `0067_ems_equipment_capability_basis.sql` 依來源 DDL 建立缺表、授予最小必要權限並核對空表及欄位。沒有重複建表或讀取業務資料。
- [x] 完成登入保護 API、參數化限量分頁查詢與 CRUD；CapItem upper／50 UTF-8 bytes、Description／255 UTF-8 bytes、IssueState 0；修改只准 0、固定鍵及 DataStamp CAS；Server 負責 actor／時間／狀態。FunctionNo 細項 ACL 待共用權限功能接入。
- [x] Delete 狀態規則：0／-1 實體刪除、2 停用為 -1、1 拒絕；引用 `tblprdopcapitem` 時拒絕實體刪除；多選採 Serializable 原子交易。
- [ ] Approve API 已有安全 409 guard，但尚未改資料；等待公司端提供 `EMS_EQP_CAPBASIS` Job／Detail／issue process 設定與資料表映射後，才接直接核准／送簽／通知流程。詳 `todolist_officepc.md`。
- [x] app-browser 實際驗證搜尋、狀態計數、新增／修改／複製、重複鍵、UTF-8 上限、已核准轉停用及停用／未凍結實體刪除；測試列已清乾淨，四個狀態計數為 0。Approve guard 409 已驗證不改資料。
- [ ] 全數驗證完成後，正常同步 GitHub、檢查公司端新提交與後續待辦；不可 force push，保留兩個未追蹤 Web 封存檔。
- [x] ES107 公司端 DEV／來源規格已交接；清冊下一項 ES108「設備能力設定」。公司端不連 PostgreSQL或實作正式 API。

## 公司端交接：ES407 設備配件現況查詢（2026-11-23）

公司端依標準 `frmEquipmentAccState`／內嵌 Designer、`wsEMS.LoadEquipmentAccState`、`clsAccState.LoadEquipmentAccState` 完成 [ES407 DEV 頁](docs/modules/EMS/設備配件現況查詢.md)，fallback `/YMES/EMS/EquipmentAccStateQuery`。DEV 模擬設備／配件／使用者精確條件、StartTime 範圍、lookup、現況 Grid 與從監控頁帶入 AccessoryNo 的查詢情境。

- [ ] Pull 後比對 `TBLEMSEQPACCSTATE` 及 lookup tables live schema／migrations；公司端沿用 repo Oracle DDL／metadata 與 CREATE-only，無新增表。
- [ ] 實作登入與 FunctionNo `EQP ACC STATE QUERY` 授權的參數化唯讀 API；包含穩定排序／分頁、時間及最大筆數限制、空結果正常回傳與 User lookup 安全欄位。不要照搬 Legacy AccessoryType 條件覆蓋問題；Version 欄隱藏、DTO 可限於可見欄位。
- [x] ES407 公司端 DEV／來源規格已交接；後續依清冊接續。

## 公司端交接：ES408 設備配件歷史資料查詢（2026-11-23）

公司端依標準 `frmEquipmentAccStateLog`／內嵌 Designer、`wsEMS.LoadEquipmentAccStateLog`、`clsAccState.LoadEquipmentAccStateLog` 完成 [ES408 DEV 頁](docs/modules/EMS/設備配件歷史資料查詢.md)，fallback `/YMES/EMS/EquipmentAccStateLogQuery`。DEV 有設備／配件／使用者精確篩選、Start／End 時間界限、lookup 選擇器及 7 欄歷程查詢。

- [x] 使用家用機 PPK SSH 唯讀核對遠端 `YMES` schema；`TBLEMSEQPACCSTATELOG` 全庫不存在。依既有 Oracle source DDL／PG CREATE-only 新增並執行 migration `0066_ems_equipment_accessory_state_log.sql`，建立空表、Start／End 時間索引及 `ymes_app` SELECT，未查業務資料或灌入資料。
- [x] 完成登入後唯讀 API `GET /api/ems/equipment-accessory-state-logs`：參數化五個文字與四個時間界限條件、穩定排序與 offset 分頁、每頁最多 100 筆、要求時間界限、完整區間最多 366 天；沒有暴露序號 filter 或 user 密碼欄位。依先前決策目前採登入保護，FunctionNo 細項 ACL 隨共用權限功能後續接入。
- [x] 正式查詢頁串接 API；DEV 預覽仍使用固定假資料。正式頁保留七個 Legacy 顯示欄位、空結果狀態及分頁；文字條件改為直接輸入，避免用未建立的 lookup API。
- [x] app-browser Demo session 實際操作 ES408：時間界限必填提示、含特殊字元的設備條件加一天範圍查詢成功回空結果；新歷程表目前無資料、console 無 error／warning。API 未登入回 401，網站／API readiness 200。
- [ ] 全部版本驗證完成後，正常同步並推送 GitHub；禁止 force push，保留兩個未追蹤的 Web 封存檔。
- [x] ES408 公司端 DEV／來源規格已交接；後續依清冊接續。

## 公司端新交付：ES107 設備能力項目設定與 ES407 設備配件現況查詢（2026-11-23）

- [x] 再次同步時拉到公司端 `fab9907`（ES407）與 `aef0079`（ES107）；以一般 merge 整合。`App.vue` 同時保留 ES408 API base URL 和 ES407／ES107 路由；沒有 force push。
- [x] 合併版 `npm run build` 通過：Vue 型別檢查、Vite build 884 modules。保留既有約 4.87 MB 主 bundle 大於 500 KB 提示。
- [x] app-browser Demo 開發區驗證 ES407 picker、精確查詢、多條件 AND 組合、無結果與含端點 StartTime 範圍；ES107 驗證狀態分頁、搜尋、新增必填／套用、修改、複製、刪除、直接核准／送簽及已核准轉停用。DEV 假資料離頁即重置；兩頁均未呼叫 API 或寫資料庫。
- [x] ES107 live schema／migration、登入保護 CRUD API、正式頁串接與 app-browser 實際驗收完成；流程核准依交接文件保留安全 guard。
- [ ] 下一個家用端事項：對照 `TBLEMSEQPACCSTATE` live schema／migration，實作 ES407 登入保護的參數化唯讀 API、穩定分頁及列數限制，並更新 [ES407 規格](docs/modules/EMS/設備配件現況查詢.md)。

## 公司端交接：ES101 設備控管設定（2026-11-23）

公司端依標準 `frmEquipmentControl`／內嵌 Designer、`wsEMS.LoadEquipmentStateDefine/UpdEquipmentState` 及 `clsEQPBasis`／`clsEQPStateControl`／`clsEMSEquipment` 完成 [ES101 DEV 頁](docs/modules/EMS/設備控管設定.md)，fallback `/YMES/EMS/EquipmentControl`。DEV 模擬設備類別篩選、未管制／已管制設備多選搬移、父設備及 Chamber、Apply／Confirm 假套用。

- [x] 使用家用機 PPK SSH 唯讀核對 live schema：僅 `TBLEQPEQUIPMENTBASIS` 存在且 `ymes_app` 有 CRUD；`TBLEQPEQUIPMENTTYPE`、`TBLEQPSTATECONTROL`、`TBLEMSEQUIPMENTSTATE`、`TBLEMSEQUIPMENTSTATELOG` 不存在。沒有讀取業務資料或執行 DDL/DML。
- [ ] 實作要求登入與 `EMS CONTROL` 權限的批次 API：只接受 IssueState=2 父設備，由伺服器展開 Chamber；從 `TBLEQPSTATECONTROL` 查唯一 Idle 狀態；刪除時保存原狀態歷程、新增時取新 EQPSerialNo，整批 current/log 變更用單一 transaction、expected-state 檢查及明確回滾／衝突回應。Legacy `UpdEquipmentState` 逐筆呼叫 Core，無整批 transaction；其查無 Idle 設定分支以 `DBNull` 判斷 DataRow，行為需明確修正。
- [x] ES101 公司端 DEV／來源規格已交接；後續依清冊接續。

### ES101 家用端 live schema 核對（2026-11-23）

- [x] 使用家用機 PPK SSH 唯讀檢查 PostgreSQL catalog：設備基礎表存在且 `ymes_app` 有 CRUD；設備類別、狀態控制、設備現況與設備狀態歷程表不存在。未讀取業務資料，未執行 DDL/DML。
- [ ] 公司端需補 `TBLEQPEQUIPMENTTYPE` Oracle source DDL／metadata／CREATE-only（詳 `todolist_officepc.md`）；收到後再將其與其他來源完整的缺表合併為單一 forward migration，繼續 API。
- [x] 本機 app-browser Demo DEV 實際驗證 ES101 類別篩選、父設備自動帶 Chamber、Apply、Close 捨棄、重進重置及 Confirm 關閉；前端 build 873 modules 通過，僅既有主 bundle 4.86 MB 提示。所有互動均為頁面虛構資料，正式 route 未開放。

## 公司端交接：ES303 配件壽命維護（2026-11-23）

公司端依本機 STD `frmAccessoryRepair`／Designer、`wsEMS`／`wsEQP`／`wsSYS` 及 `clsAccState`／`clsSYSEng` 完成 [ES303 DEV 頁](docs/modules/EMS/配件壽命維護.md)，fallback `/YMES/EMS/AccessoryRepair`。DEV 有配件多選與多版本、調帳／歸零及維修數量與 Scrap 狀態假套用。

- [ ] 比對 `TBLEMSACCESSORYREPAIR` live schema／migration；repo 缺 Oracle source DDL／metadata 與 CREATE-only。桌機受保護 Oracle profile 不可用，未猜欄位／PK／index；取得核准 metadata 後補 CREATE-only。確認 `GetAccessoryRepairNo` 對應的 Serial Rule 設定。
- [ ] 正式 API 需以單一交易寫維修明細、更新 AccRepairQty／AccumulateQty／AccTotalUsedQty／AccSpareQty／TimeCycleStart，必要時依 ES103 Scrap 與 ES105 互斥更新狀態／歷程；用 expected 原始數值檢查衝突。Legacy `CollectionSQL` helper 的交易／回滾實作無法從本機來源確認。
- [x] ES303 完成；後續尚缺功能依選單清冊與可用來源繼續。

### ES303 家用端同步／驗證紀錄（2026-11-23）

- [x] 正常快轉同步公司端提交 `9708e5b`；本機與 GitHub `main` 同版後檢查 DEV 頁、規格及兩端待辦，未發現其提交包含資料庫 DDL。
- [x] .NET 9 Release build 通過（0 warning／0 error）；Vue 型別檢查與 Vite build 通過（870 modules）。Vite 僅提示既有主 bundle 約 4.86 MB 超過 500 KB 建議值。
- [x] 重開機後 app-browser 正常：正式站可載入並截圖；本機 18749／18750／18751 Web 與 5080 API health 均回 200。Demo 開發區實際驗證 ES303 的 DEV 單號預留、雙版本載入、調帳確認及 Return Zero；所有資料皆為頁面假資料，未寫入 DB。正式頁仍顯示尚未遷移。
- [ ] ES303 正式 API／migration 待公司端提供 `TBLEMSACCESSORYREPAIR` Oracle source DDL、欄位／PK／index metadata／CREATE-only 與 Serial Rule 證據；拿到前不猜結構、不寫正式資料。後續以單一交易寫維修紀錄、現況及必要狀態歷程並做 expected-value 衝突檢查。

## 公司端交接：ES105 配件狀態互斥設定（2026-11-23）

公司端依三份相同的 `frmEQPACCStateControl`、THEIL `wsEQP.LoadEQPACCStateBasis`／`wsEMS.LoadViolateStateAndShowNowName`／`UpdACCViolatStateChangeData` 及 `clsAccBasis`／`clsEMSEquipment` 完成 [ES105 DEV 頁](docs/modules/EMS/配件狀態互斥設定.md)，fallback `/YMES/EMS/AccessoryStateViolativeSetting`。DEV 模擬配件類別狀態互斥矩陣、雙擊標記與 Confirm 假套用。

- [ ] 比對 `TBLEMSACCVIOLATESTATUSCHANGE`／`TBLEMSACCVIOLATESTATUSLOG` live schema／migrations；repo 缺兩張表 Oracle source DDL／metadata 與 CREATE-only。公司桌機受保護 Oracle profile 不可用，未猜欄位／PK／index；取得核准 metadata 後補 CREATE-only。
- [ ] Legacy Confirm 對各目前狀態分開呼叫 updater；Service 每次先 Delete 該類別／來源狀態，再逐筆 Add forbidden targets 並記錄 log，沒有包住整個矩陣或刪改序列的單一交易。正式 API 需以單一交易原子替換完整矩陣、原子寫歷程、server 解析狀態名稱並回傳版本／衝突。
- [x] ES105 完成；後續 ES303 已於同日完成並交接。

## 家用端同步與瀏覽器檢查（2026-11-23）

- [x] `git fetch origin` 讀到公司端最新 `main`：`faf5592`。已以一般 merge 整合 WPP04、WPP08、ES405、BU1 配件狀態監控與多個 EMS DEV 頁；沒有覆蓋公司端提交。
- [x] 檢查最新公司清單與整個 `origin/main`：WPP02 的 `tblSYSWaferExportBasis/Detail/Header`、`TBL_CPWIPWAFERMAP`、Bin Summary、Bin Define 同版 Oracle DDL／metadata 仍缺；WPP05 的 `TBL_PWIPGoldenMAPFileState/Log` 同版 DDL／metadata 與 File Service 契約也仍缺。未發現新增 Oracle DDL 或 PostgreSQL CREATE-only migration。WPP04 的 `TBL_CPWIPWAFERBINSUMMARY`、`tblCPSYSBin`、`tblPWIPWaferBin_Ext` 同版 DDL／metadata 亦列為缺項。
- [x] 重開機後 app-browser 截圖通道已可用：開啟正式站、Demo 登入狀態、三層選單展開與 WPP02 導覽皆可操作並成功截圖。正式 WPP02 頁目前顯示「尚未遷移」，未以 DEV 假資料冒充正式功能；沒有寫入業務資料。
- [x] 修正登入成功／首次改密碼後的 menu 載入競速：等待 menu tree 完成，載入中鎖住主框架並顯示簡短狀態；新增 `docs/modules/Shared/登入與主選單.md`。
- [x] 最終合併後前端 `vue-tsc` 與 Vite production build 通過（864 modules）；僅既有約 4.86 MB 主 JS chunk 提示超過 Vite 500 KB 預設值。
- [x] 已將整合版以一般快轉推送至 GitHub `main`（`62ca630`）；該 checkpoint 後公司端繼續完成 ES405、ACC MONITOR_BU1 及 ES105，ES303「配件壽命維護」已完成；後續依清冊接續。

## 2026-11-23 最新同步與 ES405 API

- [x] 讀到公司端新提交 `26995bc`（ES105「配件狀態互斥設定」DEV 頁）。此提交依一般 Git 同步整合；保留公司端既有歷程與兩份 Web 封存檔，不覆蓋工作樹中的未提交檔案。
- [x] 重開機後 app-browser 已恢復：正式站可開啟、Demo 登入 session 正常、三層選單可展開、WPP02 尚未遷移提示可見；瀏覽器操作與截圖皆可用。
- [x] ES405 live schema 唯讀核對完成；依 CREATE-only migration 建立缺少的兩張空白表，修補 `ymes_app` 對現有狀態基礎表的 SELECT，未修改業務資料。新增登入保護、參數化分頁 API 及正式查詢頁串接；本機 app-browser 能載入並重查，空表回傳正常空結果，console 無 error/warn。
- [ ] `TBLEMSACCESSORYREASONS` Oracle source DDL／metadata 仍缺，原因明細 API／資料表待公司端交付後續接；ES405 目前完成現況查詢，未部署正式站。
- [x] 整合 ES105 並以 app-browser 驗證 Demo 登入、三層選單路由、類別選取、互斥格切換、Confirm fixture 更新及頁面操作。瀏覽器無 console error/warn；測試發現 Confirm 儲存後仍可重複送出，已改為只有再次修改矩陣才啟用。

## 公司端交接：ACC MONITOR_BU1 配件狀態監控_管理（2026-11-23）

公司端依 DEV_SILVA Customer 專用 `frmAccessoryStateMonitor`、THEIL `wsEQP`／`wsEMS.ChangeAccessoryState`、`clsAccState.ChangeACCState` 完成 [DEV 頁](docs/modules/EMS/配件狀態監控管理.md)，fallback `/YMES/EMS/AccessoryStateMonitorBu1`。此為獨立客戶版，標準 ES304 是另一個已完成功能。DEV 假類別／類型、現況、STATES／LOG、0–5 多選狀態更新及歷程只存在頁面記憶體。

- [ ] 比對 `tblemsaccessorystate`、`tblemsaccessorystatelog`、`tbleqpaccessorybasis`、`tbleqpaccstatebasis` live schema／migration；repo 已有 Oracle source DDL 與 CREATE-only。取得客戶版 REST server/API 原始契約：`GETACC_STATE`、`GET_ACCLOG`、`GETACCSTATE_FIELD`、`AccessoryApi.ChangeAccessoryState`；公司端本機來源樹未找到 Controller，未猜 SQL／回傳欄位／授權。
- [ ] 正式 API 不接受 client 自報 `GUserNo`／SAP `MANDT`／`WERKS` 作為授權；從登入身分與 server-side 權限推導管理範圍。查詢需目前版本、參數化、穩定排序／分頁；狀態變更需重驗 expected state、類別權限及目標狀態，再原子寫 log／current／新序號。
- [ ] Legacy Form 對選取列逐筆 POST，可能部分成功；正式 API／UI 應按單筆回傳結果或明確定義整批交易與 rollback 語意。`wsEMS.ChangeAccessoryState` 呼叫 `clsAccState.ChangeACCState`；Core 檢查權限與 expected state，但客戶版 REST endpoint 到此 Service 的對接未能由缺少的 REST server source 核實。
- [x] `ACC MONITOR_BU1`、ES105 已完成；ES303「配件壽命維護」已完成；後續依清冊接續。

## 公司端交接：ES405 配件狀態查詢（2026-11-23）

公司端完成 [ES405 DEV 頁](docs/modules/EMS/配件狀態查詢.md)，fallback `/YMES/EMS/AccessoryStateQuery`。依三份一致的 `frmAccessoryState`、THEIL `wsEMS.LoadAccessoryState`／`LoadAccessoryReasons`、`wsEQP` 選擇器與 `clsEMSEquipment`／`clsAccState` 完成配件類型／編號查詢、12 欄現況 Grid、壽命剩餘量及 ACCSERIALNO 理由子列；DEV 假資料只存在頁面記憶體。

- [ ] 比對 `tblemsaccessorystate`、`tbleqpaccstatebasis`、`tbleqpaccessorylife` live schema／migrations；repo 有 Oracle source DDL 與 CREATE-only。`tblemsaccessoryreasons` 缺 Oracle source DDL／metadata 及 CREATE-only；取得核准唯讀 metadata 後再補，禁止猜欄位。
- [ ] 實作授權且參數化的配件現況分頁 GET 與單列 reasons GET，避免無條件全表查詢及一次載入全部 ACCSerialNo。Core 會列出各 AccessoryVersion 且 UI 隱藏版本，正式端需明確定義版本顯示規則；StateName 取目前狀態基礎，不是歷史快照。
- [x] ES405、`ACC MONITOR_BU1`、ES105 均已交接；ES303「配件壽命維護」已完成；後續依清冊接續。

## 公司端交接：ES406 配件歷史資料查詢（2026-11-23）

公司端完成 [ES406 DEV 頁](docs/modules/EMS/配件歷史資料查詢.md)，fallback `/YMES/EMS/AccessoryStateLogQuery`。依三份一致的 `frmAccessoryStateLog`、THEIL `wsEMS.LoadAccessoryStateLog`／`LoadAccessoryReasons` 與 `clsAccState` 完成四條件查詢、10 欄配件狀態歷程及選取列的理由明細；DEV 全部為虛構資料。

- [ ] 先比對 `tblemsaccessorystatelog`、`tbleqpaccstatebasis` live schema／migrations；repo 已有來源 DDL 與 CREATE-only。取得核准 Oracle 唯讀 metadata 補 `tblemsaccessoryreasons` 的 DDL／PK／index，再新增相符 CREATE-only；公司桌機 profile 不可用，沒有猜表結構。
- [ ] 實作授權 GET `/api/ems/accessory-state-logs` 與 `/api/ems/accessory-state-logs/{logId}/reasons`，支援配件類型、配件編號、使用者、起始時間範圍、穩定排序與分頁；空條件應限制時間範圍／筆數。需核對 `StateName` 使用當前基礎名稱或歷史快照語意。
- [ ] Core 歷程 SQL 直接串接輸入、沒有分頁；reason 查詢來自尚未核對 DDL 的 `tblemsaccessoryreasons`。Legacy Form 取得完整 `LoadUserSecurity` 後才於客戶端移除密碼欄，正式 user picker 必須改成最小欄位 API，禁止傳送 Password／ResetPassword。
- [x] ES405、`ACC MONITOR_BU1` 與 ES105 均已交接；ES303「配件壽命維護」已完成；後續依清冊接續。

## 公司端交接：ES103 配件狀態控制設定（2026-11-23）

公司端完成 [ES103 DEV 頁](docs/modules/EMS/配件狀態控制設定.md)，fallback `/YMES/EMS/AccessoryStateControlSet`。依 CSiMES／THEIL／DEV_SILVA Form、THEIL `wsEQP` 與 `clsAccBasis`／`clsEQPStateControl`／`clsAccState` 核對 7 個固定 EMS 控制項，以及 `IC_FT_PKG` 啟用時的 `I_SetupClose`；DEV 狀態選擇、Apply、Confirm 都是本頁假資料互動。

- [ ] 先比對 `tbleqpaccstatecontrol`、`tbleqpaccstatebasis`、`tblemsaccessorystate`、`tblemsaccessorystatelog` live schema／migrations；repo 已有 Oracle source DDL 與 PostgreSQL CREATE-only，不要重複建表。
- [ ] 設計登入及 EMS 設定權限保護的批次 GET／PUT，只允許 `ControlType=EMS` 與 `Initial`、`Apply`、`Return`、`GetFromINV`、`Repair`、`ReturnToINV`、`Scrap`、經伺服器核准 `IC_FT_PKG` 後的 `I_SetupClose`；狀態名稱要由 `tbleqpaccstatebasis` 查得，不能信任 client 傳入名稱。
- [ ] Form 每次都送全組設定，Legacy `UpdACCStateControl` 對每列都先取得舊設定狀態，再將該狀態下所有配件寫入 `tblemsaccessorystatelog`、更新 `tblemsaccessorystate` 並產生新 `accserialno`，再 Delete+Insert 控制設定；即使新舊控制值相同，也會重寫配件現況、寫 log 並換序號。逐列執行沒有涵蓋整批與所有副作用的交易，失敗可能部分生效。正式 API 只處理實際變更 ControlNo，以參數化 SQL 在單一交易鎖定設定／現況、計算影響筆數、原子更新歷程／現況／序號與控制表，失敗完整回滾，並回傳變更摘要。
- [x] ES103 後 ES406 已完成；清冊下一未完成項目為 ES405「配件狀態查詢」。

## 公司端交接：ES305 配件狀態監控_設備（2026-11-23）

公司端依 CSiMES／THEIL／DEV_SILVA 三份相同的 `frmAccessoryStateMonitorByEQP`／內嵌 Designer，THEIL `wsEQP`／`wsEMS` Service 及 `clsEQPBasis`／`clsAccState`／`clsEMSEquipment` Core 完成 [ES305 DEV 頁](docs/modules/EMS/配件狀態監控設備.md)，fallback `/YMES/EMS/AccessoryStateMonitorByEquipment`。DEV 模擬設備類別／編號查找、已掛載配件卡、每頁 20 筆、狀態色、分類互斥停用、右鍵歷程／現況、雙擊設備配件現況；狀態只更新本頁記憶體，不改掛載假資料。

- [ ] `TBLEQPEQUIPMENTTYPE` 缺 Oracle source DDL；`TBLEMSACCVIOLATESTATUSCHANGE` 缺 Oracle source DDL／CREATE-only。桌機受保護 Oracle profile 不可用；先核對 live schema／migration，取得核准 DDL 後補，禁止猜欄位。
- [ ] `clsAccState.LoadAccessoryNoByEquipment` 以 AccessoryNo 連 `TBLEMSACCESSORYSTATE`／`TBLEQPACCESSORYBASIS`，未限制 AccessoryVersion 或 CurVersion=1。正式監控 GET 需限制使用者設備範圍，要求 EquipmentType 或 EquipmentNo，並以掛載關聯的 AccessoryNo+Version 取唯一目前版、穩定分頁（最多 20 筆）。
- [ ] 通用狀態更新須重新查 category、使用者狀態權限及互斥，檢查 expected state／version 後原子寫狀態 log/current 與安全 ACCSerialNo；Apply／Return 呼叫 ES301／ES302 專用交易。
- [x] ES305、ES103、ES406 均已交接；清冊下一未完成項目為 ES405「配件狀態查詢」。

## 公司端交接：ES304 配件狀態監控（2026-11-23）

公司端依 CSiMES／THEIL／DEV_SILVA 相同的 `frmAccessoryStateMonitor`／內嵌 Designer，及 THEIL `wsEQP`／`wsEMS` Service、`clsEMSEquipment`／`clsAccState` Core 完成 [ES304 DEV 頁](docs/modules/EMS/配件狀態監控.md)，fallback `/YMES/EMS/AccessoryStateMonitor`。DEV 模擬分類／類型查找、每頁 20 筆、卡片現況色、互斥停用、狀態更新、右鍵歷程／現況及雙擊設備配件現況；假資料與狀態變更僅存在頁面記憶體。

- [ ] Repo 已有配件類型／基礎／狀態／現況／歷程 Oracle source DDL 與 CREATE-only；`TBLEMSACCVIOLATESTATUSCHANGE` 及可選 `TBLEMSACCESSORYREASONS` 缺同版 Oracle source DDL／CREATE-only。桌機受保護 Oracle profile 不可用；先核對家用端 live schema／migration，拿到核准 DDL 再補，禁止猜欄位。
- [ ] 提供分類與類型 lookup、授權且穩定排序的配件狀態監控分頁 GET（每頁最多 20）；一般狀態轉換使用交易鎖定 CurVersion=1 現況，重查 expected state／版本、登入者分類狀態權限及互斥 pair，原子新增 `TBLEMSACCESSORYSTATELOG` 並更新 `TBLEMSACCESSORYSTATE`，以安全序號服務配置 ACCSerialNo。若接收理由，先核實原因表 DDL。
- [ ] Apply／Return 分別呼叫 ES301／ES302 專用交易，不用一般狀態轉換 API 代替掛載／下機；其他控制表配置的外部介面需明確支援範圍。Core SQL 字串串接與任意 `AdditionalXml` 不得沿用。
- [x] ES304／ES305／ES103／ES406 均已完成；清冊下一未完成項目為 ES405「配件狀態查詢」。

## 公司端交接：ES104 設備狀態互斥設定（2026-11-23）

公司端依 CSiMES／THEIL／DEV_SILVA 三份相同的 `frmViolateStateChangeSetMatrix`／內嵌 Designer、`wsEQP.LoadEQPStateBasis`、`wsEMS.LoadViolateStateChange`／`UpdViolatStateChangeData` 與 `clsEQPBasis`／`clsEMSEquipment` 完成 [ES104 DEV 頁](docs/modules/EMS/設備狀態互斥設定.md)，fallback `/YMES/EMS/ViolateStateChangeSetMatrix`。DEV 模擬雙軸狀態矩陣、禁止 pair 雙擊編輯、Confirm 記憶體假儲存。WinForms Grid 內部格 Activation.Disabled／全域 AllowUpdate=False 與雙擊事件有衝突，DEV 依 handler 預期互動；家用端可在 WinForms runtime 確認。

- [ ] `TBLEMSVIOLATESTATUSCHANGE` 及 `TBLEMSVIOLATESTATUSLOG` 缺 repo Oracle source DDL 與 PG CREATE-only。公司桌機受保護 Oracle profile 不可用，未查 metadata；先取得來源 DDL 後比對 live schema／migrations，不猜建表。
- [ ] 實作登入／EMS 設定權限保護的狀態基準與 forbidden pair API；參數化所有 state key。更新時以一筆 transaction 替換單一來源狀態的完整目標集合，並原子新增變更 history／稽核。Legacy Service 先 delete 再逐筆 Add、逐來源 state 呼叫且沒有完整矩陣交易，失敗可能部分生效；正式 API 不沿用此行為。
- [x] ES304／ES305／ES103／ES406 完成；清冊下一未完成項目為 ES405「配件狀態查詢」。

## 公司端交接：ES202 設備狀態監控_設備類別（2026-11-23）

公司端依 CSiMES／THEIL／DEV_SILVA 三份相同的 `frmEquipmentStateQueryByType_THEIL_BU1`、內嵌 Designer、共用 `frmEquipmentStateMonitor_THEIL_BU1`，及 THEIL `wsEQP.LoadEquipmentType/LoadEquipmentBasis/LoadEQPStateBasis`、`wsEMS.LoadEquipmentState/EditEquipmentState` 與 `clsEQPBasis`／`clsEMSEquipment` 完成 [ES202 DEV 頁](docs/modules/EMS/設備狀態監控設備類別.md)，fallback `/YMES/EMS/EquipmentStateByType`。DEV 模擬核准設備類別選擇、每頁 10 台的狀態卡片、狀態色、Refresh、Chamber、狀態變更及右鍵預覽；狀態變更只改本頁假資料，沒有模擬設備圖片、版本／權限／PM 工單／互斥／批號與腔體交易守門。

- [ ] 先比對 `TBLEQPEQUIPMENTTYPE`、`TBLEQPEQUIPMENTBASIS`、`TBLEMSEQUIPMENTSTATE`、`TBLEQPSTATEBASIS`、`TBLEQPSTATECONTROL` live schema／migrations。`TBLEQPEQUIPMENTTYPE` 僅有 repo PostgreSQL CREATE-only，缺原始 Oracle source DDL；設備基礎、現況、狀態及互斥已有 references。不要把 CREATE-only 當 migration。
- [ ] 實作登入授權的 `GET /api/eqp/equipment-types?issueState=2&sort=equipmentType` 與 `GET /api/ems/equipment-state-monitor?equipmentType=&page=1&pageSize=10&includeChambers=`；以服務端可見範圍限制設備，回傳核准類別、設備現況／狀態色及父子設備關聯，排序及分頁穩定。設備圖片請用授權資料 URL。
- [ ] 狀態寫入沿用 ES204／`wsEMS.EditEquipmentState` 交易 handoff：伺服器重驗版本、操作者與設備授權、狀態互斥、PM 工單、理由、Lot／生產批及 Chamber 同步，原子更新設備現況與歷程；右鍵的 Equipment State Log／Production Data／Lot Info 導向正式模組。公司桌機受保護 Oracle profile 不可用，這次沒有用 ODP.NET 查 TBLEQPEQUIPMENTTYPE 原始 DDL／metadata。
- [x] ES202 完成後接續 ES104；清冊下一未完成項目為 ES304「配件狀態監控」。

## 公司端交接：ES203 設備狀態監控_區域（2026-11-23）

公司端依 CSiMES／THEIL／DEV_SILVA 三份相同的 `frmAreaShowEMS_THEIL_BU1`、Customer Production `wsSMD.LoadBaseArea`／`LoadAreaRelationDefine`、`wsEMS.LoadEquipmentStateBySMD` 與 `clsSMDBasis`／`clsEMSEquipment` 完成 [ES203 DEV 頁](docs/modules/EMS/設備狀態監控區域.md)，fallback `/YMES/EMS/EquipmentStateByArea`。DEV 模擬 Base Area 關聯圖、Area Color／Equipment State Color、五種形狀、縮放／Grid／Refresh、設備／區域雙擊 drilldown、Enterprise 右鍵選單；SVG 取代 AddFlow，外部 Form 以虛構預覽對話框簡化。

- [ ] 先唯讀比對 `TBLSMDAREABASIS`、`TBLSMDAREARELATION`、`TBLEMSEQUIPMENTSTATE`、`TBLEQPSTATEBASIS`、`TBLEQPGROUPDETAIL` live schema／migrations。前四表沿用既有 Oracle source／PG CREATE references；`TBLEQPGROUPDETAIL` 目前 repo 只有 CREATE-only、缺同版 Oracle source DDL。設備現況群組展開需驗證 group detail 連結；不得把 Service/Core 字串串接 SQL 搬進 API。
- [ ] 實作登入授權的唯讀 Base Area layout、Equipment State Basis 與現況色 API；參數化條件、驗證使用者可見 BaseArea／Equipment，設備群組展開及狀態色使用同一 DTO。Area 配置 layout 可共用 SMD SD108 API；`BackgroundImage` 依 SD104 layout API 的安全資料 URL 提供。
- [ ] `LoadAreaRelationDefine` 還會預載 Inventory／Equipment／EquipmentGroup lookup，但此監控 Form 只消費關聯與底圖；正式 API 可只回傳畫面使用的欄位。ES203、ES202、ES104 已完成；清冊下一未完成項目為 ES304。

## 公司端交接：ES403 設備歷史資料查詢_狀態（2026-11-23）

公司端依 THEIL `frmEquipmentStateLogByState`、`frmEquipmentStateLogByStateData`、`frmEquipmentStateLogTrendChartLabel`、`wsEMS.LoadEquipmentStateLogByState`、`clsEMSEquipment.LoadEquipmentStateLogByState` 完成 [ES403 DEV 頁](docs/modules/EMS/設備歷史資料查詢狀態.md)，fallback `/YMES/EMS/EquipmentStateLogByState`。DEV 模擬必選設備狀態、設備類別／設備編號／人員查找、Designer 可見的 Status Start Time 含端點條件、按 StartTime 日曆日彙總時數、結果表與帶標籤長條圖；表／圖於同頁切換，隱藏的舊圖表按鈕不呈現。Service/Core 的 EndTime 篩選分支未由一般 Form 顯示。

- [ ] 唯讀比對 `TBLEMSEQUIPMENTSTATELOG`／`TBLEQPSTATEBASIS` live schema 與現有 migrations；來源 references 沿用 WP305／equipment-state，不新增 CREATE-only。直接查詢表只有 `TBLEMSEQUIPMENTSTATELOG`。
- [ ] 實作登入與可見設備範圍保護的唯讀 API，必填 EquipmentState、參數化設備／人員／時間條件、驗證起訖並限制日期跨度及結果數。Oracle 與非 Oracle legacy 小時計算精度不同，正式端需選定一致計算／捨入契約；勿照搬 Core 字串 SQL。
- [ ] ES404 handoff 仍需家用端比對 live schema、實作授權／參數化／日期範圍與時數統計 API，詳上方 ES404 區段。
- [x] 公司端已完成清冊下一列 ES203、ES202、ES104；目前下一未完成項目為 ES304「配件狀態監控」。

## 公司端交接：ES404 設備歷史資料查詢（2026-11-23）

公司端依 THEIL `frmEquipmentStateLogQuery`、Top Ten Grid／Pie／Bar／Label Bar 子 Form、`wsEMS.LoadEquipmentStateLogTopTen`、`clsEMSEquipment.LoadEquipmentStateLogTopTen` 完成 [ES404 DEV 頁](docs/modules/EMS/設備歷史資料查詢.md)，fallback `/YMES/EMS/EquipmentStateLogQuery`。DEV 使用固定假歷程，模擬類別／設備／人員／狀態查找、Start／End 時間模式與包含式範圍、狀態時數排序、前九名及 Others、表／圖顯示；圖表改在同頁切換。

- [ ] 唯讀比對 `TBLEMSEQUIPMENTSTATELOG`、`TBLEQPSTATEBASIS` 的 live schema／現有 migrations；Oracle source／PG CREATE-only 已沿 WP305 與 equipment-state references，無新直接表。不要將 CREATE-only 當 migration。
- [ ] 實作登入授權的唯讀狀態時數統計 API：參數化篩選、設備可見範圍、日期起訖與跨度上限、無條件查詢上限／分頁策略；選定唯一的小時計算及捨入規則。舊 Oracle 是日差×24，非 Oracle 是分鐘差後除 60，結果精度可能不同。
- [ ] DEV Query／三種圖表都呼叫本頁同一組固定 fixtures；原 WinForms 每次開表／圖都獨立呼叫 Service，正式端可共用聚合 DTO。Chart UI 簡化為同頁切換，欄位條件與 Top 9+Others 保留。
- [x] ES403「設備歷史資料查詢_狀態」、ES203「設備狀態監控_區域」、ES202「設備狀態監控_設備類別」及 ES104「設備狀態互斥設定」均已完成公司端 DEV／規格交接；下一未完成項目 ES304。

## 公司端交接：ES302 配件下機（2026-11-23）

公司端依 THEIL／DEV_SILVA／CSiMES 一致的 `frmReturnEQPAccessory`、`wsEMS.ReturnEQPACC`／兩個查找方法、`clsEMSEquipment.UpdEQPACCState_Return` 及 `clsAccState` helpers 完成 [ES302 DEV 頁](docs/modules/EMS/配件下機作業.md)，fallback `/YMES/EMS/ReturnEquipmentAccessory`。DEV 用虛構掛載列模擬類別與配件 lookup、在製 Lot 關聯、狀態互斥阻擋、壽命警示、下機結果與頁面內歷程；不呼叫 API／Service，不寫正式資料。

- [ ] 唯讀比對 `TBLEMSACCESSORYSTATE`／log、`TBLEMSEQPACCSTATE`／log、`TBLEQPACCSTATECONTROL`、`TBLEQPACCESSORYBASIS`、`TBLWIPCONT_ACCESSORY`、`TBLWIPTEMP_EQUIPMENT`、`TBLEMSACCVIOLATESTATUSCHANGE` 的 live schema／現有 migrations；配件主檔／狀態／掛載 refs 與 WP201 `TBLWIPTEMP_EQUIPMENT` 已在 repo，`TBLWIPCONT_ACCESSORY`、`TBLEMSACCVIOLATESTATUSCHANGE` 缺同版 source DDL／CREATE-only，勿盲建。詳見規格及現有 `database/reference/`。
- [ ] 實作登入者權限保護 `POST /api/ems/equipment-accessories/{accessoryNo}/return`；以伺服器目前掛載資料反查版本／設備／配件類別，不採信 client context；交易內重檢互斥、Return state control、ACC state privilege 與版本/現況併發，原子維護 WIP 使用 EndTime、掛載／掛載歷程、配件狀態／歷程，並安全取流水號。
- [ ] Legacy 監控只傳 `AccessoryNo`，Form 仍用預設版本 `01` 並未設定設備類別／設備編號；需避免因此漏回壓 `TBLWIPCONT_ACCESSORY.EndTime` 或對錯版本下機。`ChkAccessoryLifeAlert` 在權限檢查前可能獨立寫入 `TimeCycleStart`；正式端需調整檢查順序及原子性。勿照搬 Core 字串 SQL。
- [x] ES302 後接續 ES404、ES403、ES203、ES202、ES104 均已完成；目前清冊下一未完成項目 ES304。

## 公司端交接：ES402 設備狀態記錄查詢（2026-11-23）

公司端依 THEIL `frmEquipmentStateLog`／`frmEQPStateLog_GanttChart`、`wsEMS.LoadEquipmentStateLog`、Core `LoadEquipmentStateLogJoinStateBasis` 完成 [ES402 DEV 頁](docs/modules/EMS/設備狀態記錄查詢.md)，fallback `/YMES/EMS/EquipmentStateLog`。DEV 只使用虛構 fixture，模擬 EquipmentType／EquipmentNo／UserNo／EquipmentState 及 Start／End 時間各自的包含式範圍、結果排序、隱藏 LotNo／OPNo 欄與 StateColor Gantt；`strEquipmentNo` 可由 query string 帶入並自動查詢。

- [ ] Pull 最新 `main` 後先唯讀比對 `TBLEMSEQUIPMENTSTATELOG`、`TBLEQPSTATEBASIS`、`TBLWIPCONT_EQUIPMENT`、`TBLWIPLOTLOG` 的 live schema／現有 migrations；來源 Oracle DDL 與 references 詳見規格及 `database/reference/mestest_wip_lot_log_create.sql`。CREATE-only 不是 migration，不可盲目套用；來源未宣告 `TBLWIPCONT_EQUIPMENT` 主鍵。
- [ ] 實作登入與 ES402 權限保護、參數化及分頁的唯讀設備狀態歷程 API；驗證兩組起訖範圍及使用者可查設備，設日期跨度／筆數上限。設備使用關聯應同時比對 EquipmentNo／StartTime／EndTime；Oracle Core 以三欄關聯，非 Oracle 分支漏 EndTime，另需避免 Core SQL 字串串接。
- [ ] `TBLWIPLOTLOG` Oracle source DDL 先前已有但無 PG CREATE-only；公司端依既有 source 補出 `database/reference/mestest_wip_lot_log_create.sql`，家用端確認 live schema 與 migration history 後才決定是否需要 migration。
- [x] ES402 後接續 ES302；ES302、ES404 已完成公司端 DEV／規格。WPI05「配件領用單維護」在桌機、THEIL、DEV_SILVA 來源樹未找到 Form／Service／Core，詳 [來源狀態](docs/modules/WIP/配件領用單維護作業.md)；如家用端有核准原始來源再補做。

## 公司端來源缺口：WPI05 配件領用單維護作業（2026-11-23）

公司端檢查 `D:\iMES\CSiMES`、`D:\TP-iMes\iMES_THEIL_TP`、`D:\TP-iMes\DEV_SILVA`（含 hidden／ignored 檔案）後，確認指定的 `WP_I_EQP_AccessoryBasis.dll`、`wsIC_FT_PKG.dll`、`MEStc_IC_FT_PKG.dll` 存在，但未找到 `frmEQPAccessoryBasis`／Def VB source 或指定 FT Service/Core source。CP Setup Form 與 `IC_CP_PKG` Service／Core source 可交叉比對，不可代替 WPI05 直接來源。詳見[來源狀態](docs/modules/WIP/配件領用單維護作業.md)。

- [ ] 如家用端或其他核准來源樹有 WPI05 Form／Service／Core，先補齊來源再定義 API/schema；不可只據 menu title 或通用 `TBLEQPACCESSORYBASIS` 推測領用流程。
- [ ] 在來源缺口未解前，不新增 WPI05 正式 API／schema；ES402、ES302、ES404、ES403、ES203、ES202、ES104 已完成公司端 handoff，公司端接續清冊下一未完成項目 ES304。

## 公司端交接：WPP08 生產批自主產生元件（2026-11-23）

公司端依 THEIL `frmLotComponentGen`／`frmNewComponent`、CP `wsWIP.UpdComponent`、`clsLot.UpdComponent` 和相關查詢 Service 完成 [WPP08 DEV 頁](docs/modules/WIP/生產批自主產生元件.md)，fallback `/YMES/WIP/LotComponentGen`。DEV 模擬 MOState 3／6、LotState=0、批次查詢、Component State/Basis 重複阻擋、HaveComponent／Enterprise gate、SerialConfig auto/manual、Wafer ID 範圍、Unit conversion、GoodQty 編輯及 SumQty 總量守恆；Confirm 只更新虛構 Component State 記憶體，不呼叫服務或預約正式序號。

- [x] WPP08 三張共用表 `TBLOEMOCOMPONENT`、`TBLWIPCOMPONENTBASIS`、`TBLWIPCOMPONENTSTATE` 在 YMES 均已存在，86 欄 PG 型別／長度精度／nullable／default 與既有 CREATE-only 一致、三主鍵與 Oracle DDL 一致；ComponentBasis 尚無 app SELECT。未讀業務列或變更正式庫，Oracle BYTE／CHAR 與 writer 契約仍待核。詳 [WPP08 模組](docs/modules/WIP/生產批自主產生元件.md)。
- [ ] 建立授權保護的 MO／Lot／流程／Component Basis／State／Unit／conversion 查詢與 component-generation command。server 端重新檢查 MO／Lot State、流程 HaveComponent／Enterprise、既有 Component State/Basis、每筆 WaferID／GoodQty、Unit conversion、SumQty、ComponentNo 唯一性。
- [ ] 將 `TBLOEMOCOMPONENT`、`TBLWIPCOMPONENTBASIS`、`TBLWIPCOMPONENTSTATE` 三表寫入納入一筆可恢復交易；使用安全序號預約、idempotency 與併發守門，記錄操作者及結果。Source Core SQL 字串串接，auto serial 呼叫 `ReserveSerialNo=false`，不可照搬為 browser 指定號碼。
- [ ] WPP02／WPP04／WPP08 公司端 DEV／規格／handoff 均已完成。FunctionOrder 原始值未保存在可讀清冊，日後安全 Oracle profile 可用時再核實精確排序。

## 公司端交接：WPP04 晶圓針測紀錄查詢（2026-11-23）

公司端依 THEIL `frmProbingLog`、`IC_CP_PKG.wsWIP.LoadProbingLog_Ext` 與 `clsLot.LoadProbingLog_Ext` 完成 [WPP04 DEV 頁](docs/modules/WIP/晶圓針測紀錄查詢.md)，fallback `/YMES/WIP/ProbingLog`。DEV 用固定虛構紀錄模擬 Customer／Lot／MO 至少一項、OP 多選、Component、EndTestTime、Final Result（CurVersion=1）／History（所有版次）、彙總欄及 BIN／BIN101+ 動態欄；只讀，不寫檔、不呼叫 API／Service。

- [ ] `tbl_CPWIPWAFERBINSUMMARY`、`tbl_CPSYSBin`、條件式 `tbl_PWIPWaferBin_Ext` 同版 Oracle DDL／metadata 缺項；桌機 profile 不存在，未猜 CREATE-only。先對 YMES live schema／migration 做唯讀比對，沿用 Lot／Component／Customer／SYS 共用資料表。
- [ ] 正式查詢須以登入者授權限制 Customer／Lot／MO 範圍，使用參數化查詢與結果上限。修正來源 Core ComponentNo filter 重複累加先前 `strCondition` 的缺陷；確認 From/To 邊界、OP 多值、Final／History CurVersion、extension BIN 展開與零值欄移除。
- [ ] WPP02、WPP04、WPP08 已交付；原始 FunctionOrder 未保存在可讀清冊；桌機安全 Oracle profile 可用時再核實精確排序。

## 公司端交接：WPP02 晶圓針測資料匯出（2026-11-23）

公司端依 THEIL `frmWIPWaferExport`、`IC_CP_PKG.wsWIP`／`wsSYS`、`clsLot`／`clsSYSEng` 與 Wafer MAP export handler 完成 [WPP02 DEV 頁](docs/modules/WIP/晶圓針測資料匯出.md)，fallback `/YMES/WIP/WaferMapExport`。DEV 使用固定 Lot／Wafer／設定 fixtures 模擬非空 Lot 查詢、MAP／Bin Summary、Basis wildcard 選擇、Manual／Automatic、Wafer 多選、格式明細、檔名 manifest、重複 SlotNo+OPNo 與缺 Bin Define；不寫本機檔案或呼叫 FTP／File Service／legacy API。

- [ ] `tblSYSWaferExportBasis`／`tblSYSWaferExportDetail`／`tblSYSWaferExportHeader` 及 CP Wafer MAP／Bin Summary／Bin Define 同版 Oracle DDL／metadata 缺項；桌機受保護 profile 不存在，未猜 CREATE-only。先對 YMES live schema／migrations 做唯讀比對，再決定是否新增 forward migration；不重建 Lot／MO／Product／Inventory／WIP 共用表。
- [ ] 正式 API 依登入身分限制 Lot，參數化載入配置、Current MAP、Combo MAP OP／ShipMap、Bin 定義／彙總、MO／Product 屬性、Equipment／Attribute；保留 exact／wildcard precedence 與 FunctionFlag 0／1 語意。
- [ ] 匯出格式需 server allowlist 與內容相容策略，server-side 限制檔案目的地；FTP 設定不得來自 browser。明確處理 MAP／文字／Excel、Header mapping、Bin symbol、檔名 token、ZIP、同名檔與逐輸出錯誤，提供可下載結果清單及對帳紀錄。
- [ ] WPP02、WPP04、WPP08 均已交付。原始 FunctionOrder 未保存在可讀清冊，桌機受保護 Oracle profile 不存在；有安全 profile 時再核實實際排序。

## 公司端交接：WPP05 Golden MAP 檔案管理（2026-11-23）

公司端依 THEIL 主／Update 子 Form、IC_CP_PKG.wsWIP、clsLot 完成 [WPP05 DEV 頁](docs/modules/WIP/Golden_MAP檔案管理.md)，fallback /YMES/WIP/GoldenMapFileManage。WinForms 請求組字串會以 ProductNo 覆蓋 DeviceNo；DEV 依勾選條件呈現預期 DeviceNo／ProductNo／UploadTime 查詢、State／History、多檔 Org File Update、指定產品單檔 Assign Product Info、檔名驗證、備份、Scrap 及下載；不讀寫本機檔案，不呼叫 API／Service／File Service，不連 Oracle／YMES PostgreSQL。

- [x] WPP05 `TBL_PWIPGOLDENMAPFILESTATE`／`TBL_PWIPGOLDENMAPFILELOG` 同版 Oracle MESTEST DDL／metadata 均已交付；Log CREATE-only 在 `database/reference/mestest_wip_wpp05_golden_map_log_create.sql`。家用端依目前部署版本重查 live schema／migration，確認 PostgreSQL encoding 後再評估 byte-length 限制。
- [x] 家用端以 SSH 唯讀確認正式 YMES 為 UTF8，Log 與 State 在非系統 schema 均不存在；已準備只建 Log 空表的 0144 forward／固定 fail-closed rollback。獨立 PG14 QA 驗六欄中文 BYTE 上限、PK、app 權限、同名物件／default grant、同名錯誤 CHECK 與欄位 grant，專用叢集已清理；詳 [WPP05 模組](docs/modules/WIP/Golden_MAP檔案管理.md)。
- [x] 0144 已於正式 YMES 建立 Log 空表；事前核對 DB／cluster、無同名物件、空間並建立驗證備份，核 forward／rollback SHA；事後回讀 8 欄全 NOT NULL、三欄 PK、6 BYTE CHECK、0 列及 app 無權限，State 未更動。備份與回讀見 [WPP05 模組](docs/modules/WIP/Golden_MAP檔案管理.md)；正式 rollback 固定禁止自動執行。
- [ ] State、File Service、精確歷程更新、同秒 PK 及 Oracle 空字串／DATE 秒精度／PG numeric NaN、跨系統失敗復原與交易仍待處理，未授 app 權限、不開 writer。
- [ ] 家用端比對 Golden MAP State／History live schema／migration 與 encoding，再設計登入保護與參數化查詢、產品 lookup、逐檔更新／作廢／下載 API；File Service 路徑由 server 設定解析，定義部分成功、冪等與檔案／資料列 reconciliation。Log row identity 要包含 UploadDate（或新增 id），避免舊更新 SQL 多列命中；追加時也要處理同產品／版本同秒寫入的 composite PK 衝突。
- [ ] CP 清冊 WPP02、WPP04、WPP08 已交付，原始 FunctionOrder 待有安全 Oracle profile 後核實。

## 公司端交接：WPP03 設備設置單維護_晶片測試（2026-11-22）

公司端依 THEIL CP 主／ADD／EDIT／CLOSE Form、VIEW Form、`IC_CP_PKG.wsWIP` 與 `clsLot` 完成 [WPP03 DEV 頁](docs/modules/WIP/設備設置單維護_晶片測試.md)，fallback `/YMES/WIP/EqpSetupBasisCp`。DEV 以獨立 localStorage fixtures 模擬設備設置單查詢、SFN 單號、PROBER／TESTER、Accessory Release、配件數量與 Site 實物確認，以及 ADD／EDIT／VIEW／CLOSE 和設備使用中守門；不呼叫 API／Service、不連 Oracle／YMES PostgreSQL、不寫設備關聯、serial 或 EMS 配件狀態。

- [x] 以 PPK SSH 隧道只讀核對 WPP03 物件：專屬 Setup／Accessory／Equipment Link 表、EMS accessory state/control、`TBLWIPTEMP_EQUIPMENT` 與 `TBLPRDACCESSORYGROUP_SUB`／`TBLEMSACCVIOLATESTATUSCHANGE` 均不存在；共用 `TBLEQPEQUIPMENTBASIS`、`TBLEQPACCESSORYBASIS`、`TBLEQPACCSTATEBASIS`、`TBLSYSSERIALNO` 存在。未查業務資料、未執行 DDL/DML。
- [ ] 公司端取得可用受保護 Oracle profile 後，提供 WPP03 專屬表與缺少 lookup／EMS 表的同版 source DDL／columns／PK／index／default／constraint metadata；家用端收到精確來源後才做 migration/API，不從 WinForms INSERT 推測結構。
- [x] 合併後前端建置發現 `WipEqpSetupBasisCpDevPreview.vue` 重複宣告 `status`；移除未使用宣告後，`vue-tsc` 與完整 Vite build 通過（813 modules）。
- [ ] Chrome GUI 操作尚未驗收：視窗可列出，但本輪兩次擷取均 `window capture timed out`；未登入／操作或部署，工具恢復後補查。
- [ ] 正式 ADD／EDIT/CLOSE API 需以登入者身分、參數化條件、狀態比較／鎖與冪等保護 Setup serial、主／附屬設備、Accessory Apply、現場 Site 確認；結單須將設備使用守門、舊／新設備 Link State／Log、Setup 狀態及 EMS 配件狀態納入一筆可恢復交易或 saga。
- [x] 公司端 WPP05、WPP02、WPP04、WPP08 已接續完成，原始 FunctionOrder 尚待安全 profile 核實。

## 公司端交接：WPP01 生產批開立_晶片測試（2026-11-22）

公司端依 CP `frmLotBasis_CP`／`frmLotBasisDef_CP`／FT 子窗、`IC_CP_PKG.wsWIP`、共用 `wsWIP`、CP／共用 `clsLot` 完成 [WPP01 DEV 頁](docs/modules/WIP/生產批開立_晶片測試.md)，fallback `/YMES/WIP/LotBasisCreateCp`。DEV 以獨立 localStorage fixtures 模擬 CP MO 查詢、Lot Basis、ECN、MO 流程唯讀、元件／屬性／載具、Add／Edit／Copy／逐批 Delete／Release；不呼叫 API／Service，不連 Oracle／YMES PostgreSQL，不執行序號、扣料、StartLot、CloseLot、載具交易或自動報工。

- [x] 以 PPK SSH 隧道只讀核對 YMES live schema：WP101 的 Lot Basis／State／Process／Property／ComponentState、WP215 ComponentBasis、WP207 OP ECN、WP302 Carrier Detail 與 OE MO Basis／Component 共 12 張表都不存在；`TBLSYSSERIALNO` 存在。未讀業務資料、未執行 DDL/DML。
- [ ] 注意 `TBLWIPLOTBASIS` 參考版本未一致：舊 WP101 source DDL 38 欄、DESCRIPTION 255，8ff lookup 為 39 欄、DESCRIPTION 400 並含 `XX_MARKING`。公司桌機未能使用受保護 Oracle profile，本次未補取同版 Oracle DDL；以 YMES 目標版本決定 schema。
- [ ] 建立登入保護的 CP MO／Lot／ECN／Component／Carrier／Lot Property lookups 與 Add/Edit/Delete/Release API。新增同步 Lot Basis、LotState、Process、ComponentState／Basis、MO Component BookingFlag、Property receive/value、OP ECN 及可選 Carrier In；使用 server-side serial、metadata allowlist 與登入者 audit。
- [ ] 每批次各自鎖定／重查 MO UnReleaseLotQty、LotState、元件預約與 ECN 後交易；Delete 保留 CloseLot event 200 語意；Release 包含物料扣帳、StartLot、MO 數量與 Component 狀態，提交後自動 BR／報工需可追蹤。舊 WinForms 多選逐筆處理，首筆錯誤停止但保留之前成功列，正式 API 必須回傳逐列結果。
- [x] 公司端後續已完成 WPP03「P_EQP SETUP BASIS／設備設置單維護_晶片測試」；現在接續 WPP05。

## 公司端交接：WPP06 Bump MAP 檔案管理（2026-11-22）
- [x] 已新增 State／History 各自 gate 的真 MVC/Npgsql 唯讀切片，31 項合成 MVC／隔離 PG 測試、API build 和獨立複審通過；未部署或接正式授權／UI。0145 當時 app 無表權限，本次未重查；檔案操作、正式資料範圍與查詢契約仍待確認，詳 [模組紀錄](docs/modules/WIP/Bump_MAP檔案管理.md)。
- [x] 建立 `tests/isolated/wpp06-bumpmap-read` 未接線唯讀查詢候選，固定 State／History 五欄、參數化字面 prefix、時間及分頁上限；46 項 fake handler／command 合成檢查及本機一次性 PG14／Npgsql 真 SQL 13 項通過，完成獨立靜態複審並清理隔離叢集。未驗真 HTTP、登入／Function／資料範圍 ACL、正式 route／資料或 File Service；不同 collation、時間精度、跨頁併發及效能仍待核，詳 [WPP06 模組](docs/modules/WIP/Bump_MAP檔案管理.md)。

公司端核對 THEIL `frmBumpMAPFileManage`／Update File 子 Form、`wsWIP`／`wsSYS`、`clsLot`／`clsSYSEng` 及 `clsMergeMAPHandler`，完成 [WPP06 DEV 頁](docs/modules/WIP/Bump_MAP檔案管理.md)，fallback `/YMES/WIP/BumpMapFileManage`。DEV 僅操作記憶體中的假 state/history、template 和 `.txt` fixture；不碰本機檔案、不呼叫 FTP(S)、legacy Service、Oracle、正式 API 或 PostgreSQL。Core 涉及 `TBL_PWIPBumpMAPFileState`、`TBL_PWIPBumpMAPFileLog`、`TBL_BSYSMAPTEMPLATEBASIS`、`TBL_BSYSMAPTEMPLATEDETAIL`；桌機受保護 Oracle attachment/profile 不可用，未取得 source DDL／metadata，未產生猜測 SQL。

- [x] 家用端只讀核對 YMES catalog：`TBL_PWIPBumpMAPFileState`、`TBL_PWIPBumpMAPFileLog`、`TBL_BSYSMAPTEMPLATEBASIS`、`TBL_BSYSMAPTEMPLATEDETAIL` 均不存在；repo 未找到此模組的資料表 DDL 或正式 File Service API。未讀業務資料、未執行 DDL/DML。
- [x] 公司端已提供 WPP06 四張表的 Oracle source DDL／metadata 與 PostgreSQL CREATE-only，見 `database/reference/mestest_wip_wpp07_bump_map_*`；先前 2026-11-22 catalog 結果只是當時快照，請重查 live schema／migration 後處理缺表。
- [ ] 建立登入保護的 State／History 查詢、template lookup、逐檔 upload／archive／Scrap／download API。File root 與 FTP credential 只由 server 受保護設定解析，不接受 browser 傳任意 server path 或 credential；Lot／日期條件參數化，空 Lot prefix 不可退化成無界查詢。
- [ ] 保持 MAP encoding、template detail parser、header／X/Y row-size 驗證相容；明確規範多檔部分成功、State／Log 和 file provider 一致性、冪等／重送與逾時 reconciliation，並提供人工修復紀錄。
- [x] 後續清冊 WPP01「P_CREATE LOT_CP／生產批開立_晶片測試」已由公司端交付；公司端現在接續 WPP03。

## 公司端交接：WIPUNINV 取消入庫作業（2026-11-22）

公司端依 THEIL `frmWP_UNINV_THEIL_BU1.vb`／Designer 與 `WEBAPI.vb` 完成 [WIPUNINV DEV 頁](docs/modules/WIP/WIPUNINV取消入庫.md)，fallback `/YMES/WIP/UnInventory`。DEV 僅用虛構 pending rows 模擬 Search、單列選取、Outbound request、空 `LOTNO`／`IDBSNO` 守門、空 `GRSNO` 預設 `0001`、Success／Error／Timeout 與 Search 對帳；不呼叫 SAP、API、資料庫或 ERP。來源只有 client，未找到 controller／Service／Core／SAP transaction，也沒有 Oracle source table 或 SQL 可供查 DDL／metadata。

- [ ] 核對實際 `WipUnInventory/GetPendingList`、`Outbound` server endpoints、授權和 SAP runtime 參數解析；pending 查詢依登入者權限限制工廠／清單，不信任 browser 自帶 `WERKS`／`MANDT`／DB link。
- [ ] Outbound 實作 idempotency／防重、SAP 結果與 MES 記錄一致性及 timeout reconciliation；以服務端重查確認 pending 狀態。DEV 的未知結果停送並要求 Search 對帳只是 UI safeguard，未驗證任何正式交易。
- [x] 後續清冊項目 WPP06「P_BUMPMAP FILE MANAGEMENT／Bump MAP 檔案管理」已交付；下一項 WPP01 由公司端接續。

## 公司端交接：BARTENDER Bartender print（2026-11-22）

公司端依 THEIL `frmWP_BartenderPrint_THEIL_BU1.vb`（Designer 內嵌）、預覽 Form／Designer 與 `ApiClient` 完成 [BARTENDER DEV 頁](docs/modules/WIP/Bartender列印.md)，fallback `/YMES/WIP/BartenderPrint`。DEV 使用虛構 LOT／標籤規則，模擬 `GETLPC`、`GETXXQCLABEL`／LabelApi rows、標籤選擇、列印資料選取、假標籤預覽、列印確認與 `TBLINLABEL_TAG_FILE_MAP` 編輯；不呼叫任何 endpoint、資料庫、SFTP、外部執行檔或印表機。

- [x] Home repo 靜態查核未找到 `GETLPC`／`GETXXQCLABEL`、InLabel／LabelApi server handler；遠端 YMES catalog 也未找到 `TBLINLABEL_TAG_FILE_MAP`。來源只查程式／目錄 metadata，未讀業務資料或執行 DDL/DML。
- [ ] 等公司端提供實際 server handler／endpoint 契約、標籤來源 SQL/Core 和 `TBLINLABEL_TAG_FILE_MAP` 同版 Oracle DDL／metadata；再決定可重用正式列印 provider，不從 API consumer 猜資料來源或 schema。
- [ ] 正式 Web 以登入者可見的 LOT／標籤規則為界，API server 驗證可用範本與 output；確認範本來源、列印授權、部署 BarTender provider、preview／print job、idempotency、timeout reconciliation 與 audit。Browser 不可任選 server path／printer，不可直接執行 BarTender 或其他 vendor binary。
- [x] 後續清冊項目 WIPUNINV「取消入庫作業」已交付；下一項 WPP06 handoff 待公司端接續。

## 公司端交接：INV COUNT STATE 盤點關／開帳（WP606，2026-11-22）

公司端依本機 `D:\iMES\CSiMES\STD\MESWin\WIP\WP_InvCountState\frmInvCountState.vb`（Designer 內嵌）、`wsWIP`、`clsINVCount`／`clsSYSParameter` 完成關帳／開帳 DEV 假資料頁及[WP606 規格](docs/modules/WIP/盤點關開帳.md)。Fallback 路由 `/YMES/WIP/InvCountState`。DEV 模擬 State=0 關帳、六類 detail snapshot、State=1 開帳、跨 detail AdjustState=1 守門、`AllowExecuteLot` 及兩處失敗情境，不呼叫正式 Service／資料庫。

- [ ] 先核對 YMES PostgreSQL live schema／migration history 及共享 `AllowExecuteLot` 系統參數，再比對 WP608 的四張盤點 state/detail 表；桌機沒有受保護 Oracle profile，缺 Oracle DDL／metadata，未猜 CREATE-only。
- [ ] 正式 API 從登入身分取操作者；以跨請求鎖或 CAS 保護唯一 State=0 cycle 與 `yyMMddNNN` 序號。關帳至少要求一種 Close Option，將 `AllowExecuteLot=0`、State 主檔與六類快照原子化；開帳先守住所有 detail 無 AdjustState=1，再原子更新 State=1／OpenUserNo／OpenDate 與 `AllowExecuteLot=1`，並提供失敗後可恢復的 audit／reconciliation。

## 公司端交接：INV COUNT PRINT 列印盤點清冊（WP607，2026-11-22）

公司端依本機 `D:\iMES\CSiMES\STD\MESWin\WIP\WP_InvCountStatePrint\frmInvCountStatePrint.vb`（Designer 內嵌）、`wsWIP.LoadInvCountStateWithDetail`、`clsINVCount` 及 General／MTL／PRD ActiveReports 完成盤點清冊 DEV 假資料頁及[WP607 規格](docs/modules/WIP/盤點清冊列印.md)。Fallback 路由 `/YMES/WIP/InvCountStatePrint`；原 Function 未掛正式 `MenuItem`。DEV 模擬六種 DataType 的 State=0 全部已關帳明細查詢、Grid 排序、Barcode／NoBarcode report class 選擇及預覽，不產生 PDF／條碼、不呼叫正式 Service／資料庫／印表機。

- [x] 與 WP608 共用讀取資料；家用端以 PPK SSH 隧道做過只讀 catalog audit，已確認四張盤點 state/detail 表都不存在，且沒有找到可辨識的 migration-history table。未查業務資料、未執行 DDL/DML。
- [ ] 等公司端提供四表原生 Oracle DDL／metadata；資料表結構取得後，與 WP608 共用正式盤點讀取 API。
- [ ] 正式 Web 報表須選定可部署方案並確認掃碼規格、版面／分頁／頁首頁尾；重用登入保護的盤點 query。不可假設公司端 ActiveReports runtime 或桌機 DLL 能部署到正式 API/Web。

## 家用端驗收服務固定啟動流程（2026-11-22）

- [x] 本機 Vite `127.0.0.1:18749` 與 API `127.0.0.1:5080` 都仍在監聽，但 SSH DB 隧道 `127.0.0.1:15432` 曾中斷，造成 API readiness 與 Vite API proxy 回 503。2026-11-22 再次由 SSH 核對遠端 `ymes-api`／`ymes-web` 均 running／healthy，正式 `/YMES/` 與 `/YMES/API/health/ready` 都回 HTTP 200。
- [x] 啟動 `plink` PPK 隧道到家用 PostgreSQL clone 後，API `/health/ready` 與 Vite `/YMES/API/health/ready` 立即恢復 200。沒有資料庫寫入或正式站異動。
- [x] 建立並實際驗證 [`scripts/Start-HomePcQa.ps1`](scripts/Start-HomePcQa.ps1)：停止本輪自有測試隧道後，API 先回 503；執行腳本自動重開隧道，API、Web 與代理均回 200。腳本重用健康服務、只在埠空閒時啟動，遇未知程序占埠會停止並報明，不會殺掉該程序；API 連線使用經認證 SSH 隧道與 `SslMode=Disable`。PPK 保持在桌面，連線密碼只由腳本記憶體讀取、不輸出。
- [ ] Chrome/app-browser GUI 驗收仍待補；Chrome 視窗已重新定位，但兩次畫面擷取都回 `window capture timed out`，沒有進行登入或頁面操作。這是 GUI 擷取失敗；本機與正式站健康檢查均正常，瀏覽器工具恢復後再逐項驗收。

## 公司端交接：INV COUNT ADJUST 盤點調帳（WP608，2026-11-22）

公司端依 `frmInvCountStateAdjust`、`frmInvCountAdjust`／`_MTL`／`_PRD`、`wsWIP`、`clsINVCount` 完成六種 DataType 的 DEV 假資料畫面及[WP608 規格](docs/modules/WIP/盤點調帳.md)。Fallback 路由 `/YMES/WIP/InvCountStateAdjust`；原 Function 未掛正式 `MenuItem`。DEV 模擬 State=0 查詢、NewCurQty／AdjustQty 暫存、AdjustState 1→2 Confirm、逐筆更新部分失敗及報表預覽，不呼叫正式 Service、資料庫或印表機。

- [x] 以 PPK SSH 隧道對遠端 `ymes`／YMES 做只讀 catalog audit；四張盤點表均不存在，未找到可辨識的 migration-history table。Repository migrations 有到 `0064_wp109_writer_provider.sql`，但檔案存在不能證明已套用。未查業務資料、未執行 DDL/DML。
- [ ] 待公司端提供四張盤點表的原生 Oracle DDL／metadata 與 `clsINVCount` 對 RAW／MTLWIP 目標表的 Core SQL 映射；來源未確認前不猜 schema、不建立 migration。取得來源後才核 PK/index/constraint 並實作正式 API。
- [ ] 依實際 Core SQL 映射 WIP、SEMIWIP、FGD、SEMI、RAW、MTLWIP 目標表與單位換算服務。實作登入／ACL 保護 Query／調帳／Confirm／報表 API；明確限定 CountSerial+DataType、鎖定並重讀 State=0／AdjustState=1、庫存量與版本，以同一本地交易更新庫存、detail state 及 audit，任何失敗整批 rollback。
- [ ] 修正舊 MTL request 將 `MaterialLotNo` 傳成 `LocatorNo` 及初始化比較錯欄位；Confirm 需防同一 DataType 多個 CountSerial 混批。正式單位換算不可沿用 DEV 的 2:1 fixture。

## 公司端交接：FGDSTOCKIN_WF_CANCEL 取消入庫 WorkFlow ERP（WP619，2026-11-22）

公司端依取消 Form／Designer、`wsINV`／`kcINV.clsInventory`、EAI `wsMES`／`clsINV` 完成 DEV 假資料取消頁及[WP619 規格](docs/modules/WIP/取消入庫WorkFlow_ERP.md)。Fallback 路由 `/YMES/WIP/FgdStockInWorkFlowCancel`；原 Function 未掛正式 `MenuItem`。DEV 模擬 State=2／ERPNo、混合 FGD／SCRIN、WorkFlow Undo 成功／明確失敗／timeout、MES 回復成功／失敗及 1→-2→3→-1；其他 ERP 來源會顯示但被阻擋。不呼叫 ERP、MES Service 或資料庫。

- [ ] 正式 API 重新確認 ACL、ERP source、ERPNo、FGD／SCRIN 同號明細及 State=2，使用 CAS／冪等 intent；`LoadFGDInNoUnionSCRInNo` 舊查詢只有 `ERPNo IS NOT NULL`，把其他 ERP 單據也列入 WorkFlow 取消清單。
- [ ] WorkFlow `ReferenceCase=4` Undo timeout／例外不可當明確失敗後直接復原 State=2；先查 ERP 或排 reconciliation。MES 回復失敗需保留 State=-2 並提供可恢復交易及 audit；舊 Core 多表更新未包有效 transaction，Form `UpdINVInfo` 亦不比對 OriginState。
- [ ] 先對照 PostgreSQL live schema／migrations。`TBLINVSCRINVENTORY`、`TBLINVSCRINVENTORYCOMPONENT`、`TBLINVSCRINVENTORYFAILBIN` Oracle source DDL／metadata 已於 2026-12-01 唯讀補查，引用 `database/reference/mestest_wip_wp626_wp627_wp628_*`。家用端核 live schema，再負責正式 API、migration、部署與驗收；公司端未連 PostgreSQL或部署。

## 公司端交接：FGDSTOCKIN_WF 入庫至 WorkFlow ERP（WP614，2026-11-22）

公司端依主 Form／Designer、`frmFGDStockIN_ReThorwERP` 重拋 Form／Designer、EAI `wsMES`、`clsWIP`／`clsINV` 完成 DEV 假資料入庫與重拋頁及[WP614 規格](docs/modules/WIP/入庫至WorkFlow_ERP.md)。Fallback 路由為 `/YMES/WIP/FgdStockInWorkFlow`；原 Function 未掛正式 `MenuItem`。DEV 模擬 ALLOWINV2ERP 0／1／2、多 MO Lot、MES-first、ERP success／fail rollback／timeout State=1 retry ticket、重拋 success／fail／timeout；不呼叫 WorkFlow SOAP、MES EAI Service 或資料庫。

- [ ] Formal provider 應從伺服器配置讀 `ALLOWINV2ERP`、`ShowLossData_FGDStockIN_WF`、ERP SheetType、`WFERPUseMESUserNo`、`OrgLotNoToERP`，不可接受 browser 自選值。模式 2 需修正舊 Form SheetType 只在模式 1 去名稱的缺陷。
- [ ] MO／Lot 完整重查、鎖定、單位／ERP 品號／Factory／Inventory／Locator、工單累計 Good+Scrap 限制、ERP 淨發料及 booking flag 必須伺服器驗證；批次量檢查需 aggregate 全部勾選列，不沿用舊 Core 每列重用相同既有量的漏算。
- [ ] MES 庫存交易完成前建立 ERP intent／冪等 key；明確 ERP fail 可安全補償 MES，timeout／unknown outcome 保留可恢復 State，不盲目 replay。`TBLERPRETHROWTICKET` 原始 RequestXML 需改受 ACL 保護的 reconciliation workflow／audit，不提供任意 XML 重放；ERP/MES 結果、MES 失敗後 WorkFlow Undo helper 順序需家用端實測核對。
- [ ] 先比對 live schema／migrations。`TBLINVWIP_SCRAP`、`TBLOEMOMATERIALINBASIS_ERP`、`TBLERPRETHROWTICKET` Oracle source DDL／metadata 缺項，需桌機有受保護 Oracle profile 後唯讀補查；公司端本次沒有 Oracle／PostgreSQL/API/schema／部署操作。家用端負責 migration、正式 API、部署及驗收。

## 公司端交接：FGDSTOCKIN_TP_CANCEL 取消入庫至 TipTop ERP（WP610，2026-11-22）

公司端依 TipTop Cancel Form／Designer、`wsINV`、TipTop SOAP `UndoCreateStockInData`、`clsInventory` 完成 DEV 假資料取消流程及[WP610 規格](docs/modules/WIP/取消入庫至TipTop_ERP.md)。Fallback 路由為 `/YMES/WIP/FgdStockInTpCancel`；原 Function 未掛正式 `MenuItem`。DEV 模擬 State=2／ERPNo、MOState=99、FGD／SCRIN、ERP 來源、ERP 失敗回復 State=2、MES 失敗保留 State=-2 及成功取消；原查詢未限制 ERP source，DEV 阻擋非 TipTop 來源。不呼叫 TipTop、MES Service 或資料庫。

- [ ] 正式取消命令需重新查 State=2、ERPNo、ERP source、INVType、每筆 MOState、ACL 與庫存前置條件；依 ERP source 路由或拒絕，不可把其他 ERP 入庫單送往 TipTop。
- [ ] 持久化 `UndoCreateStockInData` intent／response；ERP timeout／unknown outcome 先查 TipTop 或排對帳。ERP 確認成功後，在單一本地交易回復 FGD／WIP／Component／Good Bin／Lot Qty／reservation／release log 並寫最終狀態。
- [ ] ERP 已取消但 MES 回復失敗時保留可恢復狀態與人工／自動對帳；補建 State=-2 恢復流程與冪等 key。比較舊 `UpdINVInfo` 對 `OrgState` 的逐步覆寫與既有 schema。
- [ ] `TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE` Oracle DDL／metadata 已於 2026-12-01 唯讀補查，見 `database/reference/mestest_wip_wp626_wp627_wp628_*`。家用端比對 live schema／migration 後實作；公司端未連 PostgreSQL，未做 API/schema 或部署。

## 公司端交接：FGDSTOCKIN_TP 入庫至 TipTop ERP（WP609，2026-11-21）

公司端依 TipTop Stock In Form／Designer、TipTop SOAP `CreateStockInData`、EAI `wsMES`、`clsWIP`／`clsINV` 完成 DEV 假資料流程及[WP609 規格](docs/modules/WIP/入庫至TipTop_ERP.md)。Fallback 路由為 `/YMES/WIP/FgdStockInTp`；原 Function 未掛正式 `MenuItem`。DEV 有 MO／Ref Lot、來源 WIP／目的 FGD／Locator、雙 Grid、InInvNum 部分入庫、ERP 建單／MES 入庫／ERP Undo 情境；不呼叫 TipTop、MES EAI 或資料庫。

- [ ] 將 CreateStockInData 前驗證、Lot row version／鎖、權限、來源／目的庫、Component／Good Bin 與冪等鍵放在伺服器；舊程式部分入庫沒有 BookingFlag reservation。
- [ ] 持久化 ERP Create intent、response 及 Undo 結果。ERP 建單成功、MES 失敗時若 Undo 失敗，不能只釋放 BookingFlag 並允許同 Lot 重送；timeout／unknown outcome 先查 ERP 或排對帳。
- [ ] 核實 Good Bin 在 TipTop 整批入庫的來源規則：Form 對部分入庫有 Good Bin 守門，但目前 active `MOStockIn_TP`／`MOStockIn_TP_Component` 沒找到 Bin 更新；確認是否另有 helper，再決定 Bin 轉移及取消回復。
- [ ] 比較包裝批 ERP Qty=`SysQty` 與 MES Qty=`InInvNum` 的單位換算；以本地交易原子更新 FGD Basis／Detail／Inventory、WIP SEMI、Lot Qty、Component、CloseLot／ProductOperation 與 release log。
- [ ] 沿用 WP605／WP201 references 後仍須比對 PostgreSQL live schema／migration；本功能無新 Oracle table DDL，桌機沒有連 PostgreSQL、未實作或驗收正式 API／schema。

## 公司端交接：FGDSTOCKIN_T100_CANCEL 取消入庫 T100 ERP（WP620，2026-11-21）

公司端依 T100 Cancel Form／Designer、`wsINV`、`wsERP_T100`、`clsInventory` 完成 FGD／SCRIN 整張入庫取消的 DEV 假資料流程及[WP620 規格](docs/modules/WIP/取消入庫T100_ERP.md)。Fallback 路由為 `/YMES/WIP/FgdStockInT100Cancel`；原 Function 未掛正式 `MenuItem`。DEV 模擬 RequestType 0／1、ERP 失敗還原 State=2、ERP 成功但 MES 回復失敗保留 State=-2；原查詢缺 ERP source 篩選，DEV 阻擋非 T100 來源以展示正式端必要的防護。不連 T100／MES Service 或資料庫。

- [ ] 實作時重新查核 ERP source、State=2、ERPNo、單據版本／明細與 ACL；避免把 E10ICD 等其他 ERP 單送往 T100。採單據鎖及 idempotency key。
- [ ] T100 FGD 使用 RequestType=0，SCRIN 使用 RequestType=1；僅 code=0 後回復 MES。timeout／unknown outcome 先查 ERP 或進對帳佇列，不盲目重送。
- [ ] 將 ERP 結果及 MES 庫存／Lot／Component／動態 Bin／BookingFlag 回復協調成可恢復流程。ERP 成功、MES 失敗時保留待恢復狀態；比對 live schema 後在本地交易完成回復與最終狀態。
- [ ] `TBLINVFGDINBIN` Oracle metadata 已唯讀補查並有 CREATE-only handoff；家用端先比對 live schema／migration，GoodBin rollback 依 `TBLSYSBIN` mapping 驗證。

## 公司端交接：FGDSTOCKIN_T100 入庫至 T100 ERP（WP616，2026-11-21）

公司端依 T100 Stock In Form／Designer、`wsERP_T100`、`wsMES`、`clsWIP`／`clsINV` 完成良品整列入庫的 DEV 假資料流程及[WP616 規格](docs/modules/WIP/入庫至T100_ERP.md)。Fallback 路由為 `/YMES/WIP/FgdStockInT100`；原 Function 未掛正式 `MenuItem`。DEV 模擬 T100 Sheet Type、MO／來源 WIP Lot、Select／UnSelect、ERP code W 警告續行、ERP fail 與 MES fail 後 ERP 取消；不連 T100／MES Service 或資料庫。

- [ ] 比對 PostgreSQL live schema／migration 與 WP201／WP605 references；本項使用的 Oracle source DDL／CREATE 已在 repository，桌機未連 Oracle，沒有新增 CREATE-only。
- [ ] 核實 T100 實際 ERP Web Service `stockin.data.create` 在現行 `ERP_Stock_IN` 呼叫未傳 `auto` 時的確認／過帳預設；Form 區域變數 `auto=N` 沒有被 serialise。
- [ ] 以 idempotency key／來源 Lot row version 預約所有 WIP rows，重查工單、來源庫、Qty、BookingFlag、目的庫與權限；ERP W 按既有合同保留警告並允許 MES。
- [ ] ERP timeout／unknown outcome 先查 ERP 單；MES 失敗後 ERP cancel 必須持久化其成功／失敗，取消失敗不能只釋放 BookingFlag 後允許重送。確認 MES Basis／Detail／FGD Inventory／WIP SEMI／Component／Lot Qty／CloseLot／ProductOperation／Log 在本地交易內原子更新。
- [ ] 核對 T100 多 MO 及 `OrgLotNoToERP` 設定；正式 ACL／MenuItem 待確認。公司端未連 PostgreSQL、未實作或驗收正式 API／schema、未 SSH 部署。

## 公司端交接：FGDSTOCKIN_E10ICD_CANCEL 取消入庫 E10ICD ERP（WP623，2026-11-21）

公司端依取消 Form／inline Designer、`wsINV`、`wsERP_E10ICD`、`clsInventory` 完成良品 FGD 與不良品 SCRIN 整張取消的 DEV 假資料流程及[WP623 規格](docs/modules/WIP/取消入庫E10ICD_ERP.md)。Fallback 路由為 `/YMES/WIP/FgdStockInE10IcdCancel`；原 Function 未掛正式 `MenuItem`。DEV 模擬 State=2 且 ERPNo 非空守門、ERP RequestType 0／1、ERP 失敗還原、ERP code=0 後 MES 回復與 State=-2 失敗待恢復；不呼叫 ERP／MES 或資料庫。

- [ ] 比對 PostgreSQL live schema／migration 及 WP201／WP603／WP605／WP215 refs；`TBLINVFGDINBIN` Oracle metadata 已補查。再依 `TBLSYSBIN` 確認 FGD 動態 Bin 回復欄位映射，不從 CREATE-only 推測應用邏輯。
- [ ] 設計帶 idempotency key／期望版本的單據級取消命令，重查權限、State=2、ERPNo、單據種類與明細並鎖單；ERP 良品 RequestType=0、不良品=1，僅 code=0 才執行 MES 回復。
- [ ] ERP timeout／unknown outcome 必須先對帳，不能盲重送或重新開放；ERP 成功而 MES 失敗時保留可恢復狀態，補償良品／不良品庫存、Component／動態 Bin、線邊來源庫、BookingFlag、Lot Qty／Log 與最終 State。
- [ ] 修正舊 `UpdINVInfo` 每步覆寫 `OrgState` 的問題；家用端保存原始狀態與取消操作歷程。公司端未連 PostgreSQL、未實作正式 API／schema、未 SSH 部署。

## 家用正式站部署：API/Web（2026-11-21）

- [x] 先同步公司端最新 `main`（`262613e`），再以合併後來源建置；Web 預建 Dockerfile 補上 Nginx 非 root 可讀權限。
- [x] 部署後公司端又提交 `bc61853`（WP621 E10ICD 入庫 UI／規格）；已以正常 Git merge 保留。該頁未包含在本次正式映像，完成下方 WP621 API/schema work 及驗收前不部署。
- [x] 正式站 API 與 Web 分開切換。API image `80a35f682865…`、Web image `d262d8d1f97f…`；保留回復標籤 `rollback-before-09bd776-a2`。未執行資料庫 DDL，未碰其他專案容器。
- [x] 正式 API readiness、Web/API 路由均為 HTTP 200；公開 JS/CSS 與建置雜湊、大小及 MIME 相符；正式環境 API base 是 `/YMES/API`，小寫 `/ymes/` 回 404。正式資料庫既有 0063/0064 結構已唯讀核實。
- [ ] GUI 操作驗收未完成：Chrome 已載入正式登入頁，輔助樹顯示正式區、測試區、開發區及 Demo 登入；畫面擷取回報 `window capture timed out`，按 Demo 回報 `coordinate input geometry is unavailable`，所以沒有完成 Demo 登入或主選單操作。瀏覽器工具恢復後先補登入、Menu、WIP 頁操作，再標記 GUI 完成。

## 公司端交接：SCRAPSTOCKIN_E10ICD 不良品入庫至 E10ICD ERP（WP622，2026-11-21）

公司端依 Scrap Stock In Form／inline Designer、`wsERP_E10ICD`、`wsMES`、`clsERP`／`clsWIP`／`clsINV` 完成 Source 0 Lot Scrap、Source 1 Component Scrap、Source 2 Fail Bin 的 DEV 假資料流程及[WP622 規格](docs/modules/WIP/不良品入庫至E10ICD_ERP.md)。本機 fallback DEV 路由為 `/YMES/WIP/ScrapStockInE10Icd`；原 Function `SCRAPSTOCKIN_E10ICD` 未掛正式 `MenuItem`。DEV 模擬 ERP→MES、ERP W 非成功及 MES 失敗 ERP 取消，不連 E10ICD、MES Service 或資料庫。

- [ ] 比對 YMES PostgreSQL live schema、migration 與 YMES 擴充欄；重用 WP201／WP603／WP215、QC／PRD／OE／OP references。
- [ ] 三張 SCR inventory 目的表的 MESTEST Oracle DDL／metadata 已唯讀補查；家用端先核 live PostgreSQL schema／migration，確認欄位／PK 對應，必要時才新增 forward migration。`BIN1`–`BIN8` 實際用途按 `TBLSYSBIN` mapping 判斷。
- [ ] 確認 `ExecuteSQLNoneQuery_UPD` 的原子性；正式交易需同步 SCRIN Basis／Detail、目的 Scrap Inventory、Component／FailBin 搬移、來源刪除、ReverseHistory、BookingFlag 與 Lot 結批。
- [ ] 實作授權保護的 MO／LotSerial／Error／Component／FailBin／Inventory／Locator／ERP Doc Type 查詢與 idempotent Create／Cancel 命令。服務端重查 Source、Qty、狀態、MO ERP eligibility、BookingFlag、庫別型別、BoxNo／DateCode 及動態 Bin；來源可依 Source 0／1／2 不同，保留明確來源鍵及 row version。
- [ ] 以來源列預約鎖防止重複入庫。舊 Core 會跨 Source 0／1／2 用 LotSerial 查核並對多種表設 BookingFlag，且前端傳 `AllIn=True`；測清楚來源副作用後再設計相容或修正。ERP 必須 code=0 才進 MES；MES 失敗須可追蹤 ERP 取消是否成功與 timeout unknown outcome。
- [ ] 確認 `SCRAPSTOCKIN_E10ICD` 正式 ACL／選單是否開放；fallback DEV 可見不代表正式授權。

## 公司端交接：FGDSTOCKIN_E10ICD 入庫至 E10ICD ERP（WP621，2026-11-21）

公司端依 `frmInventory_FGDStockIN_E10ICD`／Designer、E10ICD ERP Service、`wsMES`、`clsERP`／`clsWIP`／`clsINV` 完成 DEV 假資料流程與[WP621 規格](docs/modules/WIP/入庫至E10ICD_ERP.md)。本機 fallback DEV 頁為 `/YMES/WIP/FgdStockInE10Icd`；原 Function `FGDSTOCKIN_E10ICD` 未掛正式 `MenuItem`。DEV 只模擬 ERP 建單→MES 入庫、ERP W 警告續行及失敗補償，不連 E10ICD、MES Service 或資料庫。

- [ ] 比對 YMES PostgreSQL live schema、migration 與現有擴充欄，重用 WP605 的 `TBLINVFGDINBASIS`／Detail／Component、WP201 的 FGD/WIP Semi Inventory、WP603 Component 及既有 Lot／MO／Product／OP／Locator references。
- [ ] `TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE` Oracle DDL／metadata 與 CREATE-only 已唯讀交付；家用端先核 live schema／migration，再完成必要 schema/API。`BIN1`–`BIN8` 對應規則另按 `TBLSYSBIN` 核實。
- [ ] 確認 `ExecuteSQLNoneQuery_UPD` 的原子性；`clsINV.MOStockIn_E10` 的 transaction 範例已註解。正式命令須同時維持 ERP 建單、MES 入庫單、FGD／WIP Qty、LotState CurQty／SysQty、Component／Bin、結批、操作／下線歷程及包裝清除的一致性。
- [ ] 提供授權保護 MO／Lot／Inventory／Locator／ERP 單別查詢與具 idempotency／預約鎖的建立命令。伺服器重查 Qty、Lot status、BookingFlag、MO ERP/state／廠區、庫房類別、BoxNo／DateCode、包裝成員及 Bin／Component，不信任瀏覽器數量或狀態；保留 ERP `W` 可續行，MES 失敗時可靠取消 ERP 單，處理取消失敗與 timeout unknown outcome。
- [ ] 確認 `FGDSTOCKIN_E10ICD` 的正式 ACL／選單是否開放；未確認前不要將 fallback DEV 可見視為正式授權。

## 公司端交接：P_BUMP MAP MERGE Bump MAP 疊圖作業（WPP07，2026-11-21）

公司端依 IC/CP `frmMergeStandardMAP`／MAP Viewer、`wsWIP`／`wsPRD`／`wsSYS` 及 `clsLot`／`clsProduct`／`clsSYSEng` 完成 DEV 假資料互動與[WPP07 規格](docs/modules/WIP/Bump_MAP疊圖作業.md)。Form 涵蓋 Lot/Component/Wafer、Golden/Bump MAP、核准規則與模板、Merge、UndoFrozen、UFMAP 檢視。DEV 不處理真實 MAP binary／FTP、不呼叫 API。

- [ ] Pull 最新 `main` 並比對 live schema；既有 `TBL_BPRDMERGEMAPRULE`／Detail／Sub、`TBLWIPCOMPONENTSTATE`、`TBLWIPCOMPONENTBASIS` 依現有 references 核實與保留 YMES 擴充欄位。
- [x] 公司端已交付 8 張共用 MAP/template 表 MESTEST DDL／metadata 與 CREATE-only，包含 WPP07 六張主要表及 WPP06 共用 File Log／Template Basis；見 `database/reference/mestest_wip_wpp07_bump_map_*`。家用端需先重查 live schema／migration，保留 YMES 擴充欄位，勿盲目執行 reference。
- [x] 公司端已核實 `COM_WaferMAPLib.clsMergeMAPHandler` 與 `COM_FileAccessLib` FTP／SFTP provider 呼叫鏈，來源及方法見 WPP07 規格；實際部署契約、檔案服務設定與 endpoint 仍須家用端設計／驗證，桌機未連 File Service。
- [ ] 核實並提供授權保護的 Lot/component/file/rule/template 查詢及 Merge／UndoFrozen commands。Merge 需涵蓋檔案下載、WaferLot／ID／方向／座標驗證、輸出 checksum／上傳確認、原子 current/log/component 更新與可恢復失敗；不可把公司端 DEV 假流程當正式疊圖 API。
- [ ] `clsLot.LoadBumpMapMergeState` 有 BumpMergeSerial／WaferId 條件拼接錯誤且使用字串 SQL；新 API 用參數化條件及穩定排序。Service 的 EventLog 在 Core 狀態寫入後另呼叫；確認 `ExecuteSQLNoneQuery_UPD` 交易行為並避免假設跨檔案服務與 DB 原子。

## 公司端交接：Skip Inspection Setting 免檢批設定（2026-11-21）

公司端依 THEIL 主 Form、新增／狀態視窗、`wsWIP`、`clsLot` 與 WP201 執行流程完成 DEV 假資料頁及[免檢批設定規格](docs/modules/WIP/免檢批設定.md)。清冊 FunctionKey 空白。直接表 `XX_TBLSPCWAIVE` 的 Oracle DDL 與 CREATE-only 已存在於 repository reference；本項沒有新增 schema，也沒有查 Oracle 業務資料或連 YMES PostgreSQL。

- [ ] Pull 最新 `main` 後比對 `ymes.xx_tblspcwaive` live schema；表已存在且欄位／`(lotno, opno)` 複合 PK 相符時不新增 migration，保留 YMES 擴充欄位。
- [ ] 確認實際 Function ACL 對應。實作授權保護的篩選、Lot／OP 候選、Lot×OP 批次建立、單列狀態變更及 WP201 Status=0 免檢原因查詢；所有查詢／寫入參數化，服務端重驗候選 Lot、OP 與輸入長度。
- [ ] 建立交易需回報複合 PK 衝突並保持整批原子；狀態更新帶預期舊狀態，建立／狀態原因、authenticated actor、時間和事件記錄採一致交易或可靠 outbox。UI 的 `9=全部` 僅為查詢選項，不是可存狀態。
- [ ] WP201 在當前 LotNo+OPNo 查到 Status=0 時顯示免檢原因，依規格維持執行流程語義；先核實正式 UI 契約再整合，不把免檢主檔查詢與報工命令混為一個未驗證的寫入。

## 公司端交接：WORKORDER PRINT 工令單列印（2026-11-21）

公司端依 THEIL `frmWP_WorkorderPrint_THEIL_BU1`／ActiveReport、`wsWIP.LoadWorkorder`／`LoadMOTypeDesc`／`LoadLotDetail`、`clsLot` 完成 DEV 假資料查詢及工令單預覽；規格見 [工令單列印](docs/modules/WIP/工令單列印.md)。Function inventory 的 FunctionKey 為空白。資料來源皆沿用既有 Oracle references，本次沒有新增表或資料庫 DDL；公司端未連 YMES PostgreSQL。

- [ ] Pull 最新 `main` 並先比對 YMES live schema；重用既有 `TBLWIPLOTSTATE`、`TBLWIPLOTBASIS`、`TBLOEMOBASIS`、產品／OP／MO Type、Lot Property 結構，不新增專屬 migration。
- [ ] 先確認 `WORKORDER PRINT` 的正式 Function ACL 對應。提供授權保護的唯讀 MO／建立日期批號查詢與報表預覽 API；服務端重查 MO 與所選批號，拒絕跨 MO，參數化 LotNo 清單／日期／MO，回傳來源欄位及 SAP_PCSQTY、SAP_ARGQTY、SAP_PRDQTY 合計。
- [ ] 核實來源 Core「只抓已下線」註解與 SQL 未限制 `STATUS` 的落差；日期查詢時 Form 可能漏傳 MOTypeNo、報表 `PrePN` 欄未填的行為。若改正需保留來源相容規則並明確記錄，不要把猜測欄位當正式資料。
- [ ] 報表輸出可由正式端的報表元件或列印版頁面產生；此功能只讀，不需資料寫入 API 或資料表 migration。

## HOME最新：WP109 API186與0064套用驗證完成並同步GitHub；GUI／部署待完成（2026-11-21）

API185 暖連線鎖修正後的 API186 離線 build／publish 為 0 warning、0 error；隔離 PostgreSQL 14 HTTP 驗證 26 項通過。API185 原先 multipart 上傳 503，已確認是 MVC 表單 value provider 預讀 request body，API186 停用 Create／Edit 的三種預設 form value provider 後，73,729-byte 附件上傳、下載、替換、保留與清除都通過。結果 SHA-256 `6c5de6392d2727f784ba2baa56ca5b368d09c6748101b9516eeede5947fea3cd`；`YMes.Api.dll` SHA-256 `bcc8529c84ed657cb100c45854ad6b01f8c212ab758565315a0f13d92cce6b85`。

- [x] API186 隔離 HTTP：登入／session、讀取與版本、建立／刪除、附件上傳／替換／保留／清除、舊零長度 BLOB、過期版本衝突、核准、作廢與 EventLog 共 26 項通過。
- [x] QA 合成資料已在 run `c75d52550387b135b57d5cadf993c6cb` 的獨立 PG14 clone 內，以 run ID、system identifier、資料目錄和精確資料條件守衛後清除；另一唯讀連線確認十個相關表及三個 SWR 測試編號皆為 0。清理後驗證 SQL SHA-256 `AB311705F08011EF05D77DA61B7B38E478982303985304B71FFF94C087D4368D`。API186 QA 容器已停止；隔離 PostgreSQL clone 保留。
- [x] Provider migration `0064_wp109_writer_provider.sql` 已先在隔離 QA clone 回滾測試，再在家用 PostgreSQL clone 的 `ymes` main instance（PG14／port 5432／system ID `7483802566828922547`）備份後套用並提交；這是鼎華 MES Oracle 原生資料庫的 PostgreSQL 復刻，不是公司 Oracle。0062 SWR native19、full16 allowlist／32 欄／12 defaults／最小 ACL 與獨立唯讀 post verifier 全通過。家用 clone full backup 645,040 bytes，SHA-256 `9747846d56708a00a684545a00a5f9933a388f973a926a5a3839ed5df21880e7`，保留於遠端 `/var/tmp/ymes-main-before-0064-a1.dump`；restore-list 1,834 TOC 項目，SHA-256 `46e6cb7bc3e3235a50ea623a509784619fac6096fd44ca886a6b7818099a3c88`。備份、restore-list、catalog snapshot 及執行 SQL 均已設遠端權限 600。fresh pre-provider full16 canonical SHA-256 `67ccdae32b8607fc626e373cbbc0e641659d1d4e87f3ee84225163860b567b86`；migration 結果 SHA-256 `dbf448887e89772dfed8db62dc80a862e4f5fa70a32f214c337969b10ffb42ea`；post verifier SHA-256 `ce8b034b0e592edc4a22b0eadaff4fcda220af9b99706e23a0382d338fe3d9ea`；post full16 SHA-256 `929ecf57a82c9d51528d9d643f4f9ec57cbe1cb9d449e125a9e4496620801d1e`。兩張新表 7／25 欄，沒有業務資料寫入。
- [x] 程式與 migration 以 feature branch `codex/homepc-wp109-writer-20261121`（`9eab9ebe7420450e6ca08ba919d95a52081ba85a`）正常合併至 GitHub `main`（merge commit `662c5cf27fdc10b8110a3fcde4d872df063373f1`）；handoff 修訂亦以正常 fast-forward 提交，沒有 force push。
- [ ] app-browser GUI 操作驗證：使用者畫面確認先前的 `ERR_CONNECTION_REFUSED` 是本機服務未啟動，不是瀏覽器故障。原 `/api186-http-harness.html` 不在 repo 且回 404；已啟動 Vite `127.0.0.1:18749`，`/YMES/` 與 `src/main.ts` 回 200，並啟動 Development API `127.0.0.1:5080`（local demo auth／fake provider，不連資料庫）；Demo login 與 session API 回 200。已將 app-browser 開啟目標改為 `/YMES/`。Computer-use 截圖通道仍逾時，尚待逐項視覺操作驗收。
- [x] 家用 PostgreSQL clone 的 main `ymes` 已完成 0064；公司 Oracle 原生 MES 未連線、未改動。
- [ ] 正式 API／Web 尚未部署 API186 與對應 writer 頁面；本次只啟動本機 Development fake provider，沒有連接 PostgreSQL／Oracle 或變更正式站。完成 app-browser 視覺操作驗收後再部署，並重新讀 Office／Home 待辦接手。

## 前一輪待辦紀錄（保留歷史）

## HOME最新：Office8e1正式站驗收與GitHub同步完成，接續WP109真QA（2026-11-21）

正式Web284（d670221e…）已切換並完成app-browser；API176（49765314…）與DB0063維持不變。Office ES102／ES409／ES106與Home提交以6cadf4335384a205418812dd82664dd52b7ee04a正常雙親merge，驗收文件與三份EMS模組文件在1c7e88f74577cf5b827ca880eacfb104dd6d8333；GitHub main 已讀回此版本，沒有 force。469來源綁定通過（receipt SHA-256 `f68c5238a2d691715dd31bec93abbd3a4ee9da5400caa3c408cdca8ab25673df`）。WP109 API185 暖連線修正已獨立隔離驗證，仍是本機候選，未合入 main／未部署。

正式頁面的ES102／ES409／ES106仍是「正式環境尚未開放」提示和Close，不表示三個正式API已完成。42個GUI觀察、141個條件通過；7個初次false保留並由後續事件復驗，最後warn/error為空、無業務資料寫入。完整紀錄：`docs/qa/20261121-office8e1-web284.md`；本機proof SHA-256 `754ad31fadfde4295362cabe5f5fc1a382ca54a8a80d8ea7f1cf7582adff752b`。

- [x] Office8e1正常合併、Web284完整建置與正式切換、獨立讀回及app-browser三層選單／ET202查詢與查找／WP109唯讀Query／自適應與空白首頁驗收完成。
- [x] 三份EMS模組.md補上正式端範圍；驗收QA已同步GitHub main，Office端近期沒有更新於92317e6之後的新提交。
- [ ] WP109 writer：API185離線 build／publish 0 warning／0 error；隔離PG14/Npgsql的冷／暖Prepare、EventLog同交易rollback、Detail S/D鎖共6項通過。獨立Post catalog canonical SHA `65725bfca5faa4f7d5815a7358013b79f0f0d09d120acacd4ebe90a7f2018e1b` 與基準一致，EventLog/SystemParameter各0列。完整API HTTP查詢／建立／編輯／複製／核准／作廢／附件、衝突與回滾仍待QA；正式UI頁目前維持寫入停用，尚未以API185驗收或部署。
- [ ] WP109 provider migration：原始 `IF (...) <> CASE ... END` 語法錯誤只在隔離QA副本以括號修正並通過；修正正式候選 SQL、重審source hash，再做fresh live schema、完整備份／restore-list、精確migration與獨立post。未對正式DB執行migration或grant。
- [ ] 71份舊驗證封存上傳被自動核准審查拒絕，指定內部部署／驗證資料與目的地的外傳授權不足；沒有上傳或繞道，保留既有CP33狀態，不重試同一傳輸。
- [ ] Office補ES204 CHAR_USED／CHAR_LENGTH、互斥key、InitEQPSerialNo、Reverse／結算／簽退與Adapter完整來源；另保留Lot39精確DDL與helper補證。HOME無原Oracle連線，不把此來源查核交給PG猜測。

- [x] Office8e1正常合併、Web284完整建置與正式切換、獨立讀回及app-browser三層選單／ET202查詢與查找／WP109唯讀Query／自適應與空白首頁驗收完成。
- [x] 三份EMS模組.md補上正式端範圍；驗收QA已寫入GitHub，main與家用feature均已同步。
- [ ] WP109 writer：完成隔離PG14 QA冷／暖實際Prepare guard、EventLog同交易、Detail S/D鎖與附件／端到端操作。API184離線build已通過，WP109 UI/API仍在本機隔離工作分支，尚未合入正式分支；目前尚未建立QA cluster、未驗證warm guard、未部署或寫入正式資料。warm guard若失敗須修產品實作並重build，不可加權限或略過鎖來造通過。
- [ ] WP109 provider 0064：核對Web284／API版本的fresh前置、備份／restore list、精確migration與獨立post；目前僅有提案，未上傳、未執行；資料庫migration與grant尚未執行。
- [ ] 71份舊驗證封存上傳被自動核准審查拒絕，指定內部部署／驗證資料與目的地的外傳授權不足；沒有上傳或繞道，先跳過並保留CP33歷史狀態。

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

## HOME目前進行中：ET202（2026-11-21）

API176／497653已上線，缺表完整測試40 HTTP／128檢查及獨立26zero通過；0063已完整備份、同交易建表／CRUD4 grant／native11／allow16及獨立post核對。現行schema catalog `2add5224b4e8b090191a8ef1b634ad99a58d7655a20004851507413bd3281c59`，Web276／76a已切換且獨立11項讀回通過，current-checkpoint33仍記錄前版0062／API502，尚未本版結案。首輪GUI有32成功／2真焦點缺陷／1恢復；三父已清、39範圍全0，正修picker查詢後焦點及Escape。詳[ET202 QA](docs/qa/20261121-et202-os-items.md)及[模組維護](docs/modules/ENT/外包項目設定.md)。下方原「0063未建」等描述為先前時點。

- [x] API176相容部署、Process退用／硬刪原生流程真測；完整備份後建立tblentositem原生11欄及最小CRUD4權限，既有結構／服務保持。
- [x] ET202 present API127 HTTP／600檢查、四次明列stamp-only fixture與八子／三父API清理，獨立44zero；Web276／public8真切換及獨立11項讀回。
- [ ] 修正首輪GUI picker查詢後focusBody／Escape無效（真事件33／34保留），新Web加上已獨立source審查的Auth A2載入順序保護；新scope完整app-browser，精確清理後補MD、正常fetch／merge／push，再看Office新接手事項。
- [ ] HOME修正登入還原／選單非同步狀態：source audit c98665a9…已確認auth/me尚待回應時Login／Demo會提前可按，以及loadMenuTree缺session／environment世代隔離、舊response可能覆寫新menu。先加明確還原中／失敗可重試與過期回應保護，下一版完整build／app-browser重載復驗；尚未證實為先前偶發事件唯一根因。工具做不到的個別操作列具體TODO後繼續，不等待使用者。
- [ ] 下一WP109 writer空Lot分支、原子取號／附件／核准／作廢；非空Lot依原生來源與真provider接續。Lot39／舊38差異由Office補證，HOME可先做空Lot與API／DB。

使用者離線期間已授權自行操作Demo與確認；只將工具確實無法完成之事項列待辦，不以無人登入停止。

## 公司端交接：ES106 設備狀態變更原因資料（2026-11-21）

公司端依 `frmEquipmentReasonBasis`／Def、`wsQC.Load/Add/Edit/Del/ApproveReasonBasis` 與 `clsQCBasis` 完成 DEV 假資料頁及 [ES106 規格](docs/modules/EMS/設備狀態變更原因資料.md)。功能涵蓋 ReasonType=6、四種 IssueState、子類別選擇、複製、Apply／Confirm、依狀態刪除與直接核准／送簽模擬。Oracle 原因主檔與子類別 DDL/metadata 已在 repository；未查 Oracle 業務列、未連 PostgreSQL。

- [ ] Pull 最新 `main` 後比對 `TBLQCREASONBASIS`／`TBLQCREASONSUBTYPEBASIS` live schema；僅缺表或欄位時規劃 forward migration，保留 YMES 擴充欄位。
- [ ] 核對本機 legacy wsQC 傳入 `DataStamp`／`Reviser`／`ReviseDate` named arguments，而 `clsQCBasis.cs` 宣告未包含這些參數且更新狀態 SQL 未寫稽核欄位的來源差異。正式 PUT／狀態 API 應在交易內以舊 DataStamp 條件更新並遞增，寫入修訂人／時間。
- [ ] 完成登入與 ES106 權限保護的原因／Active EQP subtype 查詢、ReasonType 固定為 6 的新增與未凍結編輯；ReasonNo/name/description/subtype 長度分別遵守 20/100/255/50，ReasonLevel 僅 0–9。查詢及更新全部參數化。
- [ ] 實作狀態 API：未凍結／停用資料刪除前檢查參照；已核准資料轉 Unused；簽核中拒絕刪除。核准需依 IssueJobMap 直接 Active 或建立 Pending Issue Master、approve/reject 狀態 SQL、事件／通知，確保 DB 狀態原子及通知可靠；記錄操作者與前後值。

## 公司端交接：ES409 設備狀態期間統計查詢（2026-11-21）

公司端已依標準 Form、`wsRPT.LoadEQPRealTimeReport`／`LoadEQPRealTimeReport_Chamber` 與 Core `clsReport` 完成 ES409 DEV 假資料查詢頁和 [來源規格](docs/modules/EMS/設備狀態期間統計查詢.md)。DEV 模擬狀態／設備多選、區間裁切、分鐘向上取整，以及由 Chamber 子設備投影母設備欄位；不連家用 PostgreSQL、不呼叫正式 API。所需來源結構都已有 repository Oracle DDL/metadata 參考，沒有查 Oracle 使用者資料，沒有新增表。

- [ ] Pull 最新 `main` 後比對 YMES live schema；依 ES409 規格提供登入及 FunctionKey 權限保護的唯讀查詢 API，參數化日期區間、設備／狀態清單與 Chamber 模式，限制最大查詢區間及設備範圍。
- [ ] 查詢時合併 `TBLEMSEQUIPMENTSTATELOG` 與 `TBLEMSEQUIPMENTSTATE`，依起訖 overlap 篩選並裁切邊界；套用狀態名稱、區域映射及 Core `CEIL` 分鐘規則，穩定依區域／設備類型／設備／開始時間排序。
- [ ] Chamber 模式核對 `TBLSMDAREARELATION` 與 `TBLEQPEQUIPMENTBASIS` 的母子關係及 `ChamberFlag`；保留母設備和 ChamberNo 顯示欄位。此功能只讀現有資料，無需專屬 migration 或寫入 API；不可照抄 Core 的 SQL 字串拼接。

## 公司端交接：ES102 設備狀態控制設定（2026-11-21）

公司端已依標準 Form／Designer、`wsEQP.LoadStateControlType`／`UpdStateControlType`、`clsEQPStateControl` 完成三分頁、七個固定 ControlType／ControlNo、DEV 狀態選擇及 Apply／Confirm 模擬；沒有連 YMES PostgreSQL 或做正式 API。詳細 [ES102 規格](docs/modules/EMS/設備狀態控制設定.md)。既有 `database/reference/mestest_equipment_state_references_source_ddl.sql` 與 `mestest_equipment_state_references_create.sql` 已包含 `TBLEQPSTATECONTROL`，本項沒有新增 Oracle DDL。

- [ ] Pull 最新 `main` 後先比對 PostgreSQL live schema/migration；已存在表不重建，只在確認缺項後新增 forward migration。`TBLEQPSTATECONTROL` key 是 `(CONTROLTYPE, CONTROLNO)`，沒有來源 FK 或 unique EquipmentState 約束。
- [ ] 實作登入與 ES102 權限保護的 GET：回傳全部七個設定及狀態 lookup；只接受三種固定 ControlType、七個固定 ControlNo，狀態需存在於 `TBLEQPSTATEBASIS` 且名稱與主檔一致。
- [ ] 實作批次 PUT：只收已修改群組的完整控制項清單，交易內比對目前值／鎖定後使用參數化 upsert；任一控制項失敗整個群組回滾。不要複製 WinForms Service 的逐列 Delete+Add 部分寫入，也不要把翻譯後分頁標題當 key。
- [ ] 記錄 actor、request id 及各控制鍵前後值；核對 `STATENAME` Oracle BYTE／CHAR 長度語意。來源 Form `ContinueToProduction` 名稱檢查有引用錯欄位，正式驗證須檢查該列本身。

## 公司端交接：ES204 改變設備狀態（2026-11-21）

公司端已依 THEIL Form／STD wsEMS／clsEMSEquipment 完成 DEV 假資料畫面與 [原始碼規格](docs/modules/EMS/改變設備狀態.md)，未連家用 PostgreSQL，也未實作正式 API。原因歷程 `TBLEMSEQUIPMENTREASONS` 的 Oracle 原始 `GET_DDL` 回 `ORA-03135`；可用唯讀字典 metadata 與 CREATE-only 參考位於 `database/reference/mestest_es204_equipment_reasons_metadata.txt`、`database/reference/mestest_es204_equipment_reasons_create.sql`。

- [ ] 比對 PostgreSQL live schema/migration，僅在缺表時依 CREATE-only 設計 forward migration；核對表欄位及 Oracle BYTE/CHAR 長度語意。
- [ ] 依 ES204 規格完成登入保護的設備／狀態／互斥／原因／保養工單／Lot lookup 與狀態變更 API。交易中重讀並鎖定設備目前序號，防止並發 serial／狀態覆寫；整合設備歷程、原因、Lot／設備關聯、用料結算及操作員簽退，失敗完整回滾。
- [ ] 驗證 CheckInConfirm、ChangePRODEQPStateMode、PMWoReleased、`pModule != KMI` 的來源規則與 production side effects；不要直接套 Oracle 重建 DDL或把 DEV 狀態當正式資料。

## Office 8ff整合結案及main同步完成（2026-11-21）

本輪已完成結案與main同步。current-checkpoint SHA `33bd353dd129962d2e2cf196aa5b628cdc4b176be1495e58972621f69dd78f58`，另一連線獨立raw下載／64個保護欄位／歷史與服務核對通過，回條SHA `49925286533ee240e7a1b8a5f58513059c69b8646dd185aec8cfb4a51edb1a3d`。原7d0完整raw備份、API與DB所有段落、WP109讀取版結案及history前綴保持。發行對應code X `7c5ba15af622fe4776fecfb9bddc96cabd250ee5`、status Y `23559909602900349e5bf6018a0e9027bf9d64c2`，均真452來源綁定／正常推送／直接ref核回；main已到Y，`mainSyncConfirmed=true/mainSyncPending=false`。本次後補文件提交不改此發行對應。八個WIP provider、global MES QA與偶發登入載入根因仍待辦。



正式Web274／03e已切換，API172／502與DB0062保持。完整typecheck／Vite建置通過，獨立公開七項與完整來源／runtime／catalog核對通過（回條71f57c04…）。Root自行Demo完成八個原生入口及deep reload／Close，並核KD、三層折疊／72px圖示、透明auto scrollbar、WP109 Query與客戶查找回歸。proof437b05ca…為48raw／45成功，三筆false及復驗保留；沒有業務寫入。詳[本輪QA](docs/qa/20261121-office8ff-integration.md)。八個provider仍待真API，不能把DEV隔離當交易完成。

- [x] 完成本輪正常feature／main同步與metadata，原Office九提交保留；結案後再次fetch確認main仍為Y，無新Office提交。接續ET202實作，不等待人員登入。
- [ ] HOME追查快速goto／reload時偶發回登入頁及原生menu載入超過15秒：本輪自行Demo／fresh reload已恢復，最後console空；根因未明，不冒稱已修。取前端與API／代理時間對照後修復，再以app-browser重載復驗；不等待使用者操作。
- [ ] ET202：採用已獨立準備的176後端A2／原生11欄，freshmetadata後決定migration與權限，完成真API／PG／UI與獨立清理。Process只允0／−1硬刪的窄修需一併真驗。
- [ ] WP109 writer先做原生允許空Lot分支；非空Lot缺真provider明確503。Office待補最新Lot39與舊DDL38差異，HOME不猜表。EventLog／Parameter已有來源，先核fresh現況再施作。

使用者睡眠期間已授權自行操作／Demo；工具確實無法完成的步驟記具體TODO並繼續，不以等登入中止開發。以下保留前時點完整歷史。


## 正在接手：Office 8ff整合（2026-11-21）

已正常合併HOME6e9與Office8ff九提交，保留八個新WIP原型與WP109來源補證；唯一模組文件衝突完整保留雙方。Web274候選已採用原型lazy DEV隔離及App六組新增，原257來源／WP109讀取功能保持。完整建置、部署、本輪app-browser與main同步仍待完成，詳[本輪QA](docs/qa/20261121-office8ff-integration.md)。現行正式仍API502／Webc828／DB0062／checkpoint7d0。

- [ ] 完成八入口及深連結／reload／Close、KD／選單、自行Demo與WP109讀取回歸，驗證後正常同步main，再檢查新交接。
- [ ] ET202外包項目來源完整，先補Process硬刪引用與協作鎖，完成真API／PG／UI；候選正獨立準備，尚未採用／建表／部署。
- [ ] WP109 writer可先完成原生允許的空Lot分支、原子取號／附件／核准／作廢；非空Lot缺真provider明確503。先核EventLog7／Parameter25現況與原生SQL，不猜Lot39與舊DDL38的差異。Office只補精確來源，HOME自行完成API／DB。

使用者已授權自行Demo與所有開發、驗收及正常發行；工具確實無法操作時寫具體待辦並繼續其他工作，不等使用者登入。

本輪讀取版已完成metadata結案及獨立下載核對。新current-checkpoint SHA `7d0bc62f032e2e24f243fe5b016fa629ec781ed603202d5a082770db4492a4b3`，獨立回條SHA `5da236c29ef699108996d31a5946155b67345d47e07e9f762cbfc114098d607e`；完整保留原496 raw備份、50項既有保護資料與歷史前綴。發行對應code X `50cf3a6dfb3cd6b310c35c4e98310b59c30eab0d`、status Y `f0d26dfb1d414786b483faabae545de1d075ce0f` 均通過436來源綁定、正常feature推送與直接ref讀回。此後純文件補記不改本次X／Y發行對應。main仍含Office新8ff工作，`mainSyncPending=true`；下一輪正常整合與新頁驗收，不以force覆寫。下方496／未封存／收尾待辦等段落保留為前一時點；本段是目前狀態。SWR writer與global MES QA未因此完成。

已驗證程式提交 X `50cf3a6dfb3cd6b310c35c4e98310b59c30eab0d` 完成436份來源綁定（SQL6／API172／Web258，回條SHA `2c04f82d3ba5de2e6c2f1f57c14921643160efdbbd8b100e6e59ccd315ed0759`），已正常推送 `codex/homepc-wp109-read-20261120` 並直接讀回GitHub ref一致，未force。驗收後fetch發現Office main已到 `8ff405290a7f55bfd1e2261f8d85dec97f363409`，新增9提交／8個WIP DEV入口與WP109來源；這些尚未混入本輪正式c828。接著正常合併並驗新入口，保留兩端成果；本輪status／metadata收尾與main整合分開記錄。

## WP109 正式讀取版驗收及清理完成（2026-11-21；Git／metadata收尾中）

HOME負責PostgreSQL復刻／API／PPK SSH／發行；Office負責MES原生Oracle唯讀來源、UI及原始流程契約。新工作在 `codex/homepc-wp109-read-20261120`，基於已同步main `101b86e`；未推送新版本。

- [x] 核對三張原生DDL／metadata與原先缺席狀態；完成0062三表19欄、原生驗證及精確catalog差異檢查，原SQL已保存migration／verification供維護。
- [x] 採用SWR引用相容A2與查詢／單張／附件串流API A2，完成離線API172建置，零警告／零錯誤。保留原167／168來源與收據；新172來源canonical `454fdebb005e9906fa21e307917a98c57c591d92c1a0c8e6dd936aecdd151ceb`。
- [x] 遠端私有封包核對及candidate-only build後，實際API映像 `502f88704b928ffcfd0b5dedf6e3c469707e301ac7d04e961be59ce19ca8c614` 已切換，nonroot／完整來源172與runtime11／ready通過；API切換當時WebADE／歷史checkpoint496保持，現行Web版本見下方A4部署紀錄。
- [x] 採用正式讀取UI A2，保留公司DEV元件原bytes；修正ASCII空白判定及OP查找原始陣列保留，獨立source/mock peer通過。本機完整Web258建置通過，原EPERM失敗及成功retry紀錄保留；此項是A2準備時點，下方A4已完成正式GUI。
- [x] API172先切換並驗證absent分支、既有Customer／OP增刪與no-Job流程：A3真39HTTP／51檢核，獨立五範圍全0。新完整備份後單交易套0062，另連線驗證native19／全catalog差異及最小權限，真回條SHA `1959a9d1792e4b3f21c1167f8abc7509e16b9764c59a237d65a2a730c8e68522`、catalog62d9；另11次present空表API通過。
- [x] 最終A4 Web258 `c8284e0ed4482a35ebdebc6de53c5ce5ad063ce517d62fa03604c5a40f677871` 已真正切換；source canonical `8eb5c2611459ff9992ba77dfd4ea591f74332751a1de7316a4732fd2738ba76e`，完整建置回條21bf5894…，活化log SHA `4533e0f636cf461f055c59e5c8d76f26898543f8dab91e15507c4ed1d7aae71e`。API502／DB0062不變。
- [x] 獨立公開／runtime七項讀回通過，11968 bytes／SHA `c577f57474c15c6357f14a767ea6851b9a515b08105ce58e65c18c5b2897f55b`；live/current／nonroot、172＋258來源、runtime11／公開6檔及native19／35／61／full16 catalog62d9前後保持。
- [x] Root已完成並封存本輪正式A4操作驗證：46筆原始事件、45筆有效GUI，原false #8是測試期望誤用Lot插入順序，#9／16已按原生C排序復驗；原紀錄保留。最終proof SHA `0982190be36e9feec7db9485a9bdc590666132b18ff76e66ea292d4faf6b3011`。自行Demo、七條件／四狀態、真查找與焦點／Escape、完整單張／limit1、多選與取消、PDF／binary原生下載交付、Close／重進／deep reload、兩個引用拒刪、設備／站點對應／ECN群組讀取回歸及KD／三層選單／72px圖示均已實作操作；836×891及原缺陷1280×720高度通過。OP原生確認造成工具中斷，使用者確認一次後Root核回409提示與資料保留，不把它寫成全程無人協助；後續不重播刪除。最後fresh logs為空。精確清理真14HTTP／29檢核通過（SHA `f31cec32698ab3ef29f24698f3d010163e38ed308d68f1c58b9070b147c30752`），另一唯讀連線26範圍全0（SHA `40abac063f1ec6ec22891195953a960c02707527096704ca2e1965e2189749d2`）；非GUI SQL主6／明細3清理與API父4筆不混算GUI。436來源對真提交的綁定、Git同步及新checkpoint仍待本輪收尾。
- [ ] 補本輪QA／模組MD與兩台TODO，驗收完成後才fetch最新Office、正常merge及同步GitHub，保留雙方工作並檢查新接手事項。
- [ ] Add/Edit/Copy/Approve/Void/upload不在本次讀取版冒充完成；待公司端補原生取號、Lot／EventLog／系統參數契約後接真正writer。SWR表建立後禁止回不相容API167或DROP表繞過引用。

- [ ] 讀取版收尾後整合Office最新 `8ff4052`（9提交／8個新WIP DEV入口及WP109原生契約）；保留雙方變更，正式入口須檢查DEV隔離、完整build／app-browser後再部署。WP109新增取號／lookup／audit來源先核，不繼續把已提供的DDL列為Office缺件。
- [ ] 後續維護：作業站原生window.confirm在app-browser有工具互卡風險，可沿Customer既有自訂確認框統一；本輪已由使用者確認一次並真核拒刪，這項是改善工具相容性，不是將本輪引用守門寫成未通過。若工具確實無法操作，按使用者2026-11-21授權記待辦並繼續其他工作，不等待人員登入。

前版ET101已完成的限定驗收、提交與checkpoint歷史如下，維持原紀錄。

## 最新完成：ET101＋Office e5f限定結案與main同步（2026-11-20）

Root已完成69份私有證據上傳、真正Ready計畫、A2 dry／apply及另一連線獨立下載核對；目前正式checkpoint為 `496ae4bdd3c1cd8d4ecea8d8c16bd9ac35bd843118f97ab965e03651737fd7e9`，獨立讀回收據SHA `3e98979bea11b013ed9e760cdc643fb1f0e4ea50331fd23d4b9c55e5382b534c`，本輪ET101限定結案已完成。API167／3f0bdc7c…、Web256／ade411cc…及DB0061穩定；catalog2349、native35、全部167＋256私有來源、46項原有欄位及history prefixes保持，原2c23 checkpoint的完整raw備份保留。

Code X `f82f183fcd3dfc78d5a690d3c43a15ec64f820b3` 與status Y `faf14b2fd2875464bf280294b681056433b19019` 均完成426來源綁定、正常feature／main推送及直接ref讀回；本批發行對應main提交為Y，`mainSyncConfirmed=true/mainSyncPending=false`。本次結案後文件補記不改本批X／Y紀錄，後續純文件提交不變更此發行對應。

本輪只完成已記錄ET101操作、12個Office WIP入口防護及指定smoke；GUI132raw／124驗證＝117GUI＋5獨立SQL journal項＋2背景API，另3解釋／復驗筆記及五原false保留；六份實際唯讀收據與獨立GUI21範圍全0分開記。global QA／WIP正式providers仍未完成。下一WP109僅reference-compat A2 prepared候選，未執DDL或部署，不代表SWR交易已交付。

以下原文中的收尾／pending為先前時點，完整保留為歷史；本節是目前結案狀態。


## 結案前接手紀錄：ET101＋Office e5f發行中（2026-11-20；原文保留）

- [x] ET106 writer完成正式API121／961、A1＋修正A2指定GUI與清理、codeXebc／statusY24ee409來源綁定及正常feature推送／直接ref讀回。完整checkpoint已真更新並獨立下載：`2c23af30ac36103f5393bc0ab23012845ad00c4258889ca24b3e206ef932513f`；F1／schema60／compat／E1／D1／ET105與舊GUI歷史保留，main待本輪Office整合。
- [x] 正常合併Office e5f的15提交／12新WIP入口，保留雙方source／TODO。九新元件正式DEV資料／查找／storage／命令隔離、KD／單標題與ET101真owner API／UI已Root採用；兩個獨立source peers通過，未以pure測試冒GUI。
- [x] 167 API／256 Web完整離線build／publish／封包通過；其餘160 API／243 Web沿已發原bytes。API3f0b與Web256 `ade411cc93a7a13c363bcb5b9c5b67169b93e5471d161bdb43432e99846ca323`均已真切換，獨立d1b29b02…核正常TLS七項／live-current／nonroot／167+256完整來源；API／DB／CP未因Web切換改變。
- [x] 0061 fullbackup／restore-list後真COMMIT，僅Customer2原生DEFAULT0與本表IUD，獨立READ ONLY／整體catalog／舊native35保持；沒有改業務資料或重建表。
- [x] 真0061＋候選來源核對後完成API-only切換3f0b／相容976 rollback備援；A1實產漏61守衛在執行前被Root發現並改新A2，原件保留。
- [x] A4真API全新UUID八組228 HTTP／1568 assertions通過（f01774be…），unknown=false／pending空；獨立READ ONLY d3db117e…核22範圍全0。User引用與完整workflow未交付／未測界線見QA；A2 HTTP0、A3 unknown及精準恢復原件保留，不回填成PASS，不停用任何FK。
- [x] Root已sealed正式Web256限定GUI（6f2499b5…）：132raw／127true＝124驗證（117GUI＋5唯讀SQL＋2背景API CAS）＋3resolution notes，五原false及復驗保留。Customer3／B/F各1全GUI建刪，Address1／Contact1全GUI新增再native cascade各1；GUI SQLfixture／cleanup0，獨立b990e2e4…核21範圍全0。十二WIP逐頁native／direct重進／reload／Close防護、四舊主檔read smoke與fresh Home已記，providers仍pending，未重跑全部舊CRUD／AreaMap／directOperatorLogin。
- [x] 獨立GUI peer90df59c8…／119項一致性及Root acceptance c61d5d87…完成；五筆獨立SQL journal事件＋事件49退休佐證，共六份唯讀收據。code X `f82f183fcd3dfc78d5a690d3c43a15ec64f820b3`真426綁定b4599bb9…，正常推送feature／main並直接讀回。公司main e5f正常快轉，未force；原package pending／失敗與舊checkpoint歷史保持。
- [ ] 本輪模組／QA／兩台TODO隨純文件status提交，綁定相同426來源並正常同步；再完成combined metadata。WIP／ERP／SAP／Issue／import未交付能力仍依各MD接手，不以入口隔離當交易完成。

HOME負責PG復刻／API／PPK SSH／發行；Office維持MES原生Oracle唯讀來源與UI。詳[ET101](docs/modules/ENT/客戶基本資料.md)。下方舊pending皆保留為當時歷史。


## 最新進度：ET106 writer A2指定驗收與清理通過（2026-11-20）

Root已完成API161／976單輪121 HTTP／961 assertions、獨立API13全0；Web246 A2／eb1已正式部署，GUI36 raw／32有效＝30GUI＋2SQL、四工具觀察已復驗，兩A1產品缺陷在A2真復驗。GUI地址／報關／BFT全GUI建刪，只有Customer SQL前置／清理各1；獨立13範圍全0，native35及完整catalog保持。A1 proof／缺陷、A2 proof／工具觀察及失敗log全部保留，不把API或pure測試當GUI。

Code X `ebc03a106ebd5d47a1a47bf6dcc172fc3bdb8ef1` 已409來源綁定PASS、正常feature推送與直接ref讀回同值。Post-GUI Office main已到e5f4466（d96後15提交／12新入口）；獨立361199be…合併目前source-only，未建置／防護／部署／GUI，不混本批246證據。

- [ ] Root完成文件Y／409綁定與feature同步、combined checkpoint及後續main整合；目前不預填Y／main／metadata完成。
- [ ] 下一ET101客戶owner writer：來源／backend A3及UI候選已本機準備，尚未正式整合、migration／API回歸／GUI／部署；UI原生驗證窄修及no-Job核准邊界依Root最新決策另存候選，先完成本批ET106。
- [ ] 未交付WIP／Issue／import等provider繼續依各模組來源接手，入口防護通過不等於真交易完成。

完整範圍見[ET106 writer QA](docs/qa/20261120-et106-writer.md)；下方所有既有歷史標題／待辦保留。



## 桌機交付 WP401–WP404、WP901–WP906（2026-11-20）

- [ ] 讀 [WP401 規格](docs/modules/WIP/外包單開立.md)，比對既有 OS Basis、OS Detail、Future OS references 與 live schema。完成正式 WP401 權限、參考批 lookup、取號及跨表原子增修／刪除／作廢。
- [ ] 讀 [WP402 規格](docs/modules/WIP/外包單確認.md)，比對 FutureOSLog 和 ERP settings 結構，實作出貨確認、Lot/流程/Reverse 原子更新及可復原的 ERP 請購與回寫。
- [ ] 讀 [WP403 規格](docs/modules/WIP/外包回貨.md)，比對回貨元件及成本資源 DDL，完成批/元件量、庫房、ERP 回貨與原子交易。
- [ ] 讀 [WP404 規格](docs/modules/WIP/取消外包出貨ERP.md)，使用既有 ReverseHistory、外包與 ERP references，實作跨 ERP 和 MES 可對帳的取消出貨。
- [ ] 讀 [WP901 規格](docs/modules/WIP/回復處理.md)，比對三張補表與既有 LotState／ReverseHistory，實作權限、LotStamp／CreateDate、防重及 SAP 對帳。
- [ ] 讀 [WP902 規格](docs/modules/WIP/刪除已下線生產批.md)，比對五張補表，交付統一包裝守門、先回復後刪除、工單、物料／庫位及載具交易。
- [ ] 讀 [WP903 規格](docs/modules/WIP/批次刪除已下線生產批.md)，重用 WP902 單筆交易並提供批次預檢、逐筆版本重查和部分成功回應。
- [ ] 讀 [WP904 規格](docs/modules/WIP/生產批作業區變更.md)，比對現有 batch override／流程／區域 schema，做有身分複核與版本保護的整批變更，排隊時按 Core 規則更新現況區及廠別。
- [ ] 讀 [WP905 規格](docs/modules/WIP/產品版本變更.md)，將目前版本、基礎批、包裝守門與回復歷程提交做成可稽核交易。
- [ ] 讀 [WP906 規格](docs/modules/WIP/ECN設定精靈.md)，完成 Setup 特性／批次預覽及 ECN 三表交易，驗證有效期、條件與 IssueState。
- [ ] 讀 [WP907 規格](docs/modules/WIP/生產批數量調整.md)，核對 AdjustLog／AdjustDetail schema，完成三種數量調整和庫存、原因、稽核與回復交易。
- [ ] 讀 [WP908 規格](docs/modules/WIP/標籤列印.md)，比對列印歷程 CLOB、受控樣板、印表機整合與列印回執。
- [ ] 讀 [WP909 規格](docs/modules/WIP/換廠作業.md)，實作目的區對應、批與靜電箱版本鎖定和同一交易。
- [ ] 讀 [WP911 規格](docs/modules/WIP/生產批作業站用料記錄調整.md)，實作用料與料批聚合交易、舊量／日期並發檢查和逐筆刪除回應。
- [ ] 讀 [WP912 規格](docs/modules/WIP/生產批作業站製程特性值調整.md)，核對特性值、並發版本與調整稽核資料，實作兩種原子交易。
- [ ] 讀 [WP913 規格](docs/modules/WIP/生產批屬性調整.md)，比對既有屬性表，完成批／元件 CRUD、舊值鎖定與理由稽核。
- [ ] 讀 [WP915 規格](docs/modules/WIP/生產批產品變更作業.md)，依來源模式、產品流程／ECN、庫存與回復規則完成正式逐批交易。
- [ ] 讀 [WP916 規格](docs/modules/WIP/生產批強制結批作業.md)，依 Service／Core 完成排隊批 EndOP、301、工單／物料／載具／儲位及回復版本同一交易。
- [ ] 讀 [WP109 原生來源補證](docs/modules/WIP/特殊生產需求維護.md)，接 next counter 原子配置、Lot 所有權、Device、參數與作廢稽核。底層附件 helper rollback 及伺服器時區仍待確認。

## 筆電交付：WP112 工單撤派工（2026-11-20）

公司端完成 `/YMES/WIP/UndoDispatch` Vue DEV 示意與 [WP112 原始碼規格](docs/modules/WIP/工單撤派工.md)；未連 YMES PostgreSQL 或 SAP、未執行正式 API/部署。這個功能有外部 SAP DB link 與 Lot/Inventory 副作用，**不能只做狀態 UPDATE 就標示完成**。

- [ ] Pull 最新 `main`，先核 YMES PostgreSQL live schema/history/權限。六張 MESTEST 直接表 `TBLWIPCONT_MATERIALLOT`、`TBLSYSSERIALCREATEMAX`、`XX_TBLOEMO_OS_BU1`、`ZPPT0025A/B/C1` 的原始 DDL/index/metadata 在 `database/reference/mestest_wip_wp112_*`，PG CREATE-only 在 `mestest_wip_wp112_create.sql`。MaterialLot 無 PK、只有兩個非唯一 index；`VARCHAR2(n CHAR)` 按 source DDL 字數，勿用 DATA_LENGTH 位元組數。已存在表不重建，缺項才 forward migration；本地 MESTEST ZPPT 不等於外部 THSAP 契約。
- [ ] 查詢 API：授權 MOState 3/6 的 MO lookup；DataType1 只取 LotState.Status3，DataType2 只取 Status99+Ex_LotState1 Y 且拒已關結 MO。LotBasis/MO/Product/OP/ERF 的 JOIN 可能重複 Lot，前後端以 LotNo 去重；參數化查詢、分頁與可見範圍。重用 WP101/WP201/WP501/Area/SYS/主檔已有表，不重複 CREATE。
- [ ] Confirm API：ProgramType3/4 逐 Lot 重查鎖定狀態、MO 關結與 `SysInfo/LastEndTime`；讀 `SAP_UPLOAD='Y'` Report、MO SAP_WERKS、OS VORNR、物料批 SAP_CHARG。按 Core 產生 `THSAP.ZPPT0025A/B/C1`、TransactionLog/EventLog，ProgramType4 分配 `SAP_RMZHL` 新計數器，3 沿用舊值；接著 3→LotState99/ExY，4→LotState12/ExNULL 並依 AreaInventory 插入 INVWIP_Scrap。若零 Report 列，須明定是否允許，不能無聲宣稱 SAP 完成。
- [ ] 外部 THSAP schema／DB link／重試補償與交易 Log provider 須驗證。若 provider 未具備，正式 POST 明確回未支援，不能只寫 PG 並回成功。逐批結果含已成功/失敗/未處理、跨系統識別、冪等鍵和並發防重；家用端完成 API/PG/正式 UI/建置/驗收/部署。

## 最新公司端交付：WP109 特殊生產需求維護（2026-11-20）

公司端新增 `/YMES/WIP/SwrBasis` Vue DEV 假資料頁；原碼核對及限制見 [WP109 規格](docs/modules/WIP/特殊生產需求維護.md)。公司端沒有連 YMES PostgreSQL、部署或建立正式 API。

- [ ] Pull 最新 `main`，先查 PostgreSQL live schema/migration history/資料/權限。Oracle MESTEST **唯讀原始 DDL**：`database/reference/mestest_wip_wp109_{basis,detail,serial}_source_ddl.sql`、`_source_indexes.sql`、`_metadata.txt`；PostgreSQL 三表空表 CREATE-only：`database/reference/mestest_wip_wp109_create.sql`。主表 15 欄/SWRNO PK，明細 2 欄/(SWRNO,LOTNO) PK，共用流水號 2 欄/FUNCTIONNAME PK；均無 FK/trigger。已存在表只核差異，確實缺項才做 forward migration；不可直接認定 CREATE-only 已套用，也不要重建共用流水號表。
- [ ] 實作登入/`WP109` ACL、分頁/上限 `LoadSWRBasis` 等效 GET（七個勾選條件，LotNo/OPNo 逗號多值改成驗證後陣列，狀態 0/1/2/99）、SWR 明細、Customer/OP/Device/MO/Lot 安全 lookup。JOIN 導致同單多列，讀取/批次命令以 SWRNo 去重；不接受原 Core SQL 字串。
- [ ] Add/Copy 在交易與 row lock 下配置 `SWRyyMMdd###`，一起寫流水號、主表及 Lot 明細；Edit 鎖主表、限制 status0，替換 Lot 明細並更新所有欄/附件。每個 BaseLotNo 重查屬於 CustomerNo；Start/End 同填且 End>Start，依 Oracle 原長度驗證。Client 預覽號不得當唯一性保證；每日 999 後的策略需明確。
- [ ] Approve 只准 0→2、重驗時間；Void 對 2→99、0/99→刪主明細，狀態 1 回明確衝突（原 Service 誤回 success）；依 `InputAbortLog` 要求原因並寫 SYS EventLog。逐筆批次要回每張成功/失敗/未處理，保留原本中途停止語義但防 JOIN 重複；狀態、ACL、actor、版本全部在 server 端重驗。
- [ ] 附件 API 從 `ATTACHFILE BLOB` 完整上傳/下載，檢查大小與檔名、不要露 `ATTACHFILEPATH` 舊客戶端路徑。WinForms `fs.Read(...Length-1)` 少讀一 byte，正式版須修正；`HaveAttachFile` 目前用路徑算 Y/N，要兼容 BLOB/路徑不一致舊列。正式 UI 接 API，DEV localStorage 只供 preview；API/PG/build/browser/部署和驗收由家用端完成。

## 最新：F1 Web241四8D正式隔離與限定驗收完成（2026-11-20；status／metadata待Root）

HOME仍負責PG復刻／API／PPK／部署，Office負責原生Oracle唯讀source與UI。Root已完成schema0060 metadata SHA `7f4c5ae33a72c9dd3b9599840523d5e89f600ca61998990b408c399ddf350e47`，schema statusY521／394來源綁定與正常feature同步已完成；下方舊pending均為歷史快照。兩表已present，禁止再absent-only或回不相容8db。

- [x] F1實Web241 `bd641471…`／來源canonical `4bbbf534…` 已完整build／package與正式部署，API155 compat466／DB0060不變。新WP801–804與ERF正式guard、四原生deep reload、Close／重進／KD/sidebar及限定既有主檔smoke已真app-browser驗收。
- [x] 本批50 raw／46有效＝43GUI＋3nonGUI（初始SQL／最終SQL／runtime），4工具false保留並復驗；Taker `GF1T-1120A` 全GUI建刪、獨立3scope0、SQLfixture/cleanup0，正常TLS7項／runtimePASS。沒有重新宣稱舊28頁全數驗收，正式8D/WIP provider仍pending。
- [x] CodeX `70722f89330555de98bc2d01030c58206eea5236` 真398＝SQL2＋API155＋Web241 binding PASS（`576076bc…`），正常推送feature並直接讀回同值。
- [ ] Root提交本輪純文件statusY、再驗398／正常feature推送與直接讀回；最後按真sealed GUI＋readback原子收尾F1 metadata。當前7f4c保前一Web5ff歷史，不借runtimebd64改原proof。
- [ ] 繼續ET106真正地址／報關writer；API161／Web242隔離候選仍prepared未發行。QA後Office main新增至d96b80d共5提交另輪整合，不能直接塞入已freeze F1或冒稱main同步。

本輪實證與限制：[F1 QA](docs/qa/20261120-office-wip-8d-f1.md)。原生CREATE、公司交接、既有API／Web／schema／GUI全部歷史原文保留。


## 最新：ET106 原生兩表0060與present相容已驗（2026-11-20；writer／Git收尾待辦）

HOME PC維持PostgreSQL復刻／API／PPK SSH／發行；Office只讀原生Oracle與開發UI。Root已在資料庫 `ymes`／`"YMES"` 真COMMIT0060，Address22＋Declaration13、source PK1／index1／defaults5／row-array types4與本表CRUD，父catalog／ACL／roles／schema保持；API155 actual466、Web237 actual5ff不變。下面舊0059／absent／prepared描述是當時歷史，不是現在DB狀態。

- [x] 依既有CREATE核號0060，完整backup635278B／restore-list1807，Root A3 whole transaction與獨立native35／fullcatalog after比對PASS。原A2真PG14 CASE語法FAIL與private證據保留，先獨立確認全catalog回原before，再新備份／新交易修補成功，不盲重跑。
- [x] 表存在之真相容單輪run `34CA74C7333D4B248CA239A1C8F4451F`：55HTTP／299assert PASS，三個主檔全API建刪，明載SQL地址fixture3／cleanup3；真normalized refs、state0／-1硬刪409／2退休與B僅地址ref檢核完成，獨立16scope全0。
- [x] 建表後app-browser新15raw／15有效＝14GUI＋1SQL、0obs；三主檔真read與Taker `G60T-1120A` NewApply／EditApply／clean Confirm／GUI硬刪／四態0／fresh Home21／末次logs[]。GUI建1刪1、SQLfixture／cleanup0，Root獨立三scope全0。
- [x] code X `800564271c7d92fba7472c28783a6bd4b8d03d49` 已真394＝SQL59/60兩份＋API155＋Web237 binding PASS，receipt SHA `16039d4ad8ac02390a04c726bf21d639eda9b456b0359b15ddd701481fc80a7c`；正常推送 `refs/heads/codex/homepc-et106-schema-20261120` 並直接讀回同值，無force。main仍待公司UI整合。
- [ ] 純文件status Y提交、394 binding與正常feature推送／直接讀回；未填尚未取得的Y。
- [ ] 原子完成schema60 checkpoint metadata；目前CP `7a9191309d3bdb86fb8f496711e24ed87cc70e0f9175ec5b7791b835db4dc324`仍是先前compat59紀錄，DB已60。保留舊rawbackup與完整API／Web／GUI歷史，不就地篡改舊證據。
- [ ] 接ET106真正地址／報關writer：raw可重鍵地址、父／lookup資格、nullable signed CAS／UTC audit、無PK Declaration完整13欄multiset版本／七欄整組實際影響列數；部署後另API／app-browser全操作驗收，不造PK／假provider。已存在兩表，不重跑0060，也不回不相容8db／absent-only suite。
- [ ] F1 Web241四8D整合已由Root本機完整typecheck／Vite與封裝，尚未部署／GUI驗收；其後另依實際版本做source binding／正常Git整合。WIP交易provider未因頁面guard而交付。

實際收據、A2FAIL與A3復原界線、API／GUI自有scope分別見[ET106 schema60 QA](docs/qa/20261120-et106-schema60.md)及[模組](docs/modules/ENT/客戶出貨地址資料.md)。


## ET106前置相容已正式驗證（2026-11-20；最新實況）

Root已正式啟用API155 `466ff88469c70ce08cfd13b6210f986796aa848b8f24d62ee3470da939402487`，canonical `7e795d7013a804b6f8ab848f4d0a5454ec613744ca2c68b6010e6a2273368202`；Web維持E1 Web237 `5ff068fc556b6449485dc40ea5b399ff2f773609c59ee19ee529aab1fbd9faae`。本批只改三個既有主檔的未來出貨地址引用相容性，schema仍0059、ET106兩表／types仍absent，地址／報關writer未交，a2 schema wrapper只是prepared，沒有新增migration／seed或WIP provider。

新466單輪API run `1C17A2F07E944C96AEB072DC13BE25F6`：45HTTP／248assertions PASS，B/F/T三筆全API建刪，獨立九範圍0（receipt `96b8830f…`）。正式app-browser封存43raw／40有效＝39GUI＋1SQL，原3／7／38三個harness false保留並由4／8／39復驗，未修改產品source。三主檔真NewApply／EditApply／Approve／Retire／HardDelete、Forwarder真Broker lookup與引用硬刪409後正確次序刪除、各四態query0均完成；GUI三自有鍵全GUI建刪、SQL fixture／cleanup0、獨立九範圍0（receipt `8535eb0b…`）。fresh穩定Home21、收合72px/icons、展開與該fresh logs[]通過。正常TLS七項、runtime／currenttag／nonroot必要讀檔／ready200與metadata-only缺表讀回PASS（receipt `44a757c1…`）。這不是重用ET105184／1853或E1原proof。

E1完整checkpoint `11bcf89f001a050bd170231bea851e8428eb596d6c2fd863080716f0b193123e`已完成並保留當時API8db／Web5ff歷史；現在live/current API是466，新compat metadata收尾仍pending，不能把舊checkpoint內容改稱已記466。393份來源（SQL1／API155／Web237）綁定已實際PASS，receipt SHA `7bf25a2e1f0b973baeb0bd3f100eba4c97d92e9ee55db65b32c9ef10342a4bab`；code X `817794f07d14e64a4ad1022a5c289aeac00fa9f2` 已正常推送 `refs/heads/codex/homepc-et106-compat-live-20261120` 並直接讀回同值。文件狀態提交與compat metadata收尾仍待完成，main仍待整合公司新提交。Office最新7df39ce的WP803／804另輪接手；WP801／802僅獨立guard來源freeze、未fullbuild／commit／部署，不能混入本批155/237證據。以下E1／D1／ET105及原生source完整保留為當時歷史。

完整實證與限制見 [ET106相容QA](docs/qa/20261120-et106-compat.md)。HOME維持PostgreSQL復刻／PPK SSH／API與DB發行；Office維持MES原生Oracle唯讀來源與UI，不派Office連PG／SSH。

下一步（HOME）：

- [x] 精確整合API155四份C#、啟用466，完成新缺表API與三主檔app-browser實測／精準清理。
- [x] code X393來源綁定、正常feature推送及直接讀回已完成。
- [ ] 文件狀態提交與compat metadata收尾；main仍待公司8D新頁整合及驗證，不覆公司提交。
- [ ] 以真source CREATE／freshmetadata／備份及已review allowlist，在相容API之後另版建立ET106兩表；本批未套用。
- [ ] 接完整ET106地址／報關API：保留raw NULL／audit／source鍵，Declaration無PK與重複列用核實multiset並發契約，不造ID／unique/FK／假provider；完成後再做獨立API／GUI驗收。
- [ ] Office WP801／802／803／804另輪正常整合、build與guard驗證，正式序號／Issue／8D交易provider仍待HOME按source落實。


## E1 四個 WIP 入口已部署與限定驗收（2026-11-20；最新實況）

Root 已實際部署 Web `5ff068fc556b6449485dc40ea5b399ff2f773609c59ee19ee529aab1fbd9faae`，237份來源 canonical `25bd965ebc6e71dc41468b9a11102d53a4444a82aadc48ac12985dfdd76dde8a`，API154 `8db4b84024af86a82cac448f38492bfba0122a24b3e0a3369fa90b649af9d04e`／PostgreSQL `ymes` schema `YMES` migration `0059` 保持；本輪只改 Web，不套 WIP CREATE-only、不加權限或完成交易 provider。D1 metadata 已實際套用與獨立下載，checkpoint SHA `8918a1748840b791ac63a618222fc60b7f71465864bf8980a4fdb0439faf4037`，保留原 API154 snapshot／regression／ET105105及所有歷史；下方舊 pending 文字都是當時快照。

四個原生入口 WP505／506／507／508 的正式隔離、空 metadata、KD／單標題、重進／fresh直接路由／Close，以及28項既有頁含區域圖與 direct OperatorLogin 回歸已實測。封存89raw／85有效＝84GUI＋1SQL／四observations：67是真HTTP520傳輸結果不明，雖原passed=true仍有expectedOperationPassed=false，不算New成功；72訊息文案／74空白比對／84reload登入初始化是三個工具觀察。原事件保留，68關閉重查後69新建／70修改／71clean確定／73核准／75篩選／76停用／77篩選／78取消／79硬刪／80–83四狀態空／89獨立SQL零均完成；520根因及第一次提交時點仍未確定。這是帶有已復驗傳輸限制的限定驗收，不是所有流程無異常。

獨立最終正常TLS七項與runtime讀回全通過，正確E1 release receipt SHA `2dc935b8b97fcdaca5ac5e46834c0545f71f475d9a8c2b9e50d2b04b85074c0e`；`GE1T-1120A` exact／logical／actor+兩marker三範圍均0，cleanup receipt SHA `e2047126fd390fa270490df5ac931feb91ebd09873a1631212b005176f6a773a`，全由GUI建刪，SQL fixture0／cleanup0。fresh Home21預設折疊／scrollbar alpha.4、收合寬72／21icons／展開及最後fresh scope logs[]完成。詳見 [E1 QA](docs/qa/20261120-office-wip-next4-e1.md)。

本機已正常合併 D1／a074與Office `f43fac5a0a600a1674e05664ad8156f2107d12b9`，HEAD `47c8e549c9f2b8b75635fd1d5406b2c2b67afcea`，SQL1＋API154＋Web237＝392來源綁定PASS，receipt SHA `4c478e6005a4a9af4a6aa74b3fe798af3e45fb296d8a0ed2136c583617c7b49e`。code 47c8e549c9f2b8b75635fd1d5406b2c2b67afcea 已正常推送 refs/heads/codex/homepc-office-wip-next4-20261120 並直接讀回同值；文件狀態提交與E1 metadata收尾待完成。QA後正常fetch發現Office 6870eaf 的WP801／802兩個8D頁，另輪接手，mainSyncPending=true，未覆蓋公司工作。ET106相容API155另僅候選建置，沒有放進本輪已部署API154實況。HOME維持PG復刻／PPK SSH／API／資料庫／發行；Office維持MES原生Oracle唯讀與UI，原生來源／CREATE-only／所有歷史全文保留。


## D1 九個 WIP 入口正式已驗（2026-11-20；最新權威狀態）

Root 已完成 Web233 正式部署 `423552b638fe578066905ef72d98b58c50e0645519dc7cfc64ae2ce95a715e75`，source canonical `6a8b5567ca0d633c93c7a0d4d2f92f9d4ceb8bf0e57e9d0e74ded1f013e29590`；API154 `8db4b84024af86a82cac448f38492bfba0122a24b3e0a3369fa90b649af9d04e` 與 PostgreSQL `ymes`／schema `YMES`／migration `0059` 保持。HOME 負責 PostgreSQL 復刻、PPK SSH、API／資料庫與發行；Office 維持原生 MES Oracle 唯讀來源及 UI，沒有 PG／SSH 工作轉派。

ET105 完整 checkpoint 已由 Root 實際套用並下載獨立讀回，SHA `e13f7023a76aca28a2cb7ab2c1d7c94f58c5f5de4f336a47f90d1a511ec1bfc4`；下方「最後套用待 Root」是先期文件合併快照，保留為歷史，不是目前狀態。D1 正式 GUI 封存 93 raw／91 有效 PASS＝90 GUI＋1 SQL，兩工具 observation 75→76、81→82 保留原 false 且復驗完成。九個新入口及重進／Close、兩個 fresh 深路由、既有 19 項含區域圖與 direct OperatorLogin、ET105 真 GUI 建核准停用硬刪回歸完成；末次 fresh Home 21 項預設折疊、收合 icon／提示、透明度 0.4 scrollbar 與該 reload 範圍 logs[] 通過。不是整套 MES 或 WIP 交易 provider 已交付。

獨立正常 TLS 七項與 runtime live/current image、UID1654／101、必要檔案及 ready200 均通過。GUI 唯一 Taker `GD1T-1120A` 全由 GUI 建立／刪除；SQL fixture0、SQL cleanup0，獨立 exact／logical／actor+marker 三範圍各0。詳見 [D1 QA](docs/qa/20261120-office-wip-next9.md)。

code `eff89213ccfbebadb024374487ec4e3410b2456c` 已正常推送 `refs/heads/codex/homepc-office-wip-next9-20261120` 並直接讀回同值；SQL1＋API154＋Web233＝388 份來源綁定 PASS，receipt SHA `e8b6c225b31fd882261c61de14118a76415038e17dedd838a18c14bf558fef2b`。文件 status 提交／D1 metadata 收尾待 Root 實際執行，不預填 commit。main 仍待整合：QA 後 origin 有 `f43fac5…` 的 WP505／506／507／508 四個新 UI handoff，尚未納入本版 merge、build、部署或 GUI；本版不宣稱 main 同步。保留以下原生來源、CREATE-only、歷史紀錄及未完成事項；本輪未套任何九頁 CREATE 或新增資料庫權限。


## 本輪九個 WIP 入口整合中（2026-11-20；尚未建置／部署／驗收）

本節是這次文件合併時的最新狀態：家用基底為已正常同步 feature 的 ET105 code `ab0f8269e9778d88811947512e6753e51437703d`／status `a921b44e9b46aba20f6a8f66f4bd8944d79a18fb`；API `8db4b840…`、Web `0c2852e1…`、DB `0059` 已有前述實證，ET105 完整 checkpoint metadata 的最後套用仍待 Root 親自執行與讀回，不能從本次文件解衝突推斷已完成。

公司端 `095b3d267bc102687c32b25c9a3f593cf1ebfda9` 的九個新 UI、模組規格、來源 DDL／CREATE-only 與家用 handoff 在本工作區整合中；尚未完成這九頁的家用建置、正式部署與 app-browser 驗收，也未因本輪合併套用任何九頁 CREATE／migration 或完成 WIP 交易 provider。既有 reference 不代表 PostgreSQL live 表已建，家用端須先核實 live schema／history 再決定必要差異。

本機維持 HOME PC：PostgreSQL 復刻庫、PPK／SSH、API／資料庫與發行由家用端負責。公司端只讀原生 MES Oracle 來源並復刻 UI；以下公司 handoff 內的「本機」Oracle profile 指公司電腦，不是家用 PostgreSQL。兩側原有內容與歷史均保留，後續狀態以實際 Root 收據為準。

## 最新接手：ET105取貨公司基本資料（DB/API/本次A2GUI已驗並同步feature，main待整合）

本機為HOME PC（PostgreSQL復刻／API／PPK SSH／發行）；公司端維持Oracle唯讀來源與UI。以下待辦只列家用工作，不轉派公司端PG／SSH／部署，也不覆寫任何既有歷史heading。

- [x] 依原生13欄完成ET105 query-key API、nullable／signed CAS、state0 Edit、直接無Job核准／停用／硬刪、server UTC actor及同Taker namespace鎖序；Vue正式13DTO、Apply採真DTO、多選partial／dirty／焦點／DEV隔離與CloseHome程式已整合。這是實作紀錄，不是正式驗收結論。
- [x] Root0059實際套用／backup634856B＋restore1806＋c3200aaf…／native13三defaults本表CRUD與額外獨立readback；receipt a5de922d…、Root額外readback1116a7e5…已補維護／QA文件。沒有建表、回填NULL或擴parent/schema/role權限。
- [x] API154 source56f2568b…、SDK9正式build/publish0warnings/errors、actual8db4b840…ready/nonroot通過；Web A2 actual0c2852e1…／source224fcbb3577…、HTTPS資產與public755/644 gate通過；host source/backup700/600保持。
- [x] fresh API C3BFA7DF16CB48579DCDB00DB44598C0八組單輪184HTTP1853assert全PASS，兩exact scopes＋Holder0；Root獨立counts810536b5…再次全0。原055CE…43/355 FAIL原樣保留，日期helper窄修71262765…；recovery3874…只API retire/delete精準清理原inventory1，沒有重跑或洗掉原FAIL。
- [x] Root已封存A2 app-browser本次scope：109raw／105有效pass＝102GUI＋3非GUI，四工具obs2/43/82/95全resolved且原false保留；A1 opaque真產品finding封存，A2 event5修復。真GUI NewApply/連存/clean Confirm、dirty/Tab/selection/duplicate/literal/approve/retire/harddelete/partial1/2完成，不把API-onlyNULL/signed/max等分支偽稱GUI實測。
- [x] 7GUIcreated/harddeleted7，SQLfixture1只F stale stamp/revision、SQLcleanup0；Root final SQL7exact/logical/actor counts皆0，proof event74／rawlogc4db5ae4…。freshHome21收合106、icons107／展開108／末次logs[]109完成；105不是全純click。18nativeWIP＋1direct正式guard/Close及兩ENT read smoke通過，不代表WIP交易provider或populatedmap完成。
- [x] GUI後Root再做正常TLS public7/7（root/deep/JS/CSS/ready200及兩小寫404）與runtime8db/0c285／UID1654/101／nonroot files／ready200純讀核對；不加到API或GUI通過數。
- [x] 模組／QA、共用風格及資料庫維護文件已整合；GUI驗收6734a15e…／cleanup37525ba0…／獨立peer03862512…已核對。
- [x] code `ab0f8269e9778d88811947512e6753e51437703d`已正常推送`refs/heads/codex/homepc-et105-20261120`並直接讀回相同；SQL1／API154／Web224共379份來源綁定通過，receipt SHA `2ac94056c8c82c76eedf698e64fcaa242f388a66f74a0777db1522c9c3690bae`，未允許差異0。後續純文件狀態提交不改本release code或重建產物。
- [ ] 純文件狀態提交及完整checkpoint最後核對；mainSyncPending=true，接續正常整合公司九頁後驗收。

### 下一項：ET106客戶出貨地址資料，先來源與schema稽核

- [x] ET106只讀來源預盤已備`.tools/et106-source-audit.md`及metadata-only`.tools/et106-liveaudit-before.sql`，獨立readonlypeer通過、未DBrun。核正FunctionNo=`CUSTOMER SHIP ADDRESS`／FunctionKeyET106、雙grid、來源Apply/Confirm/rekey。repo有公司WinForms/Service/Core查證規格但未找到完整原方法檔，不冒稱已逐行讀CoreSQL。
- [x] CREATE早已完整交付，不再重問公司同DDL；已逐欄靜態對照Addr22/NN4/default3（createdate無default）與Declaration13/NN8/default2/noPK/index/FK。
- [ ] Root凍結報關自然七欄重複組的snapshot/CAS/affectedRows、地址raw rekey與parent/new/unchanged legacy資格等現代政策，不任選first row／造PK／ctid永久ID；metadata未知保留pending。
- [ ] HOME透過已授權方式只讀核PG現存表／型別／欄位／grants與migration history；只有來源證實且真缺的表／預設／權限才提出forward migration，不能重建共用表或把Oracle CREATE直接套為現況。
- [ ] 核真Customer／Taker／Forwarder／Broker lookup的來源資格與共用引用協作，特別啟用ET105目前尚未交付的ShipAddr真Taker引用registry／SELECT與writer鎖序；先形成可信API契約，且先準備允許ShipAddr optional-absent的Broker/Forwarder/Taker相容registry/API，再引入表及writer，避免新引用使既有三master全部503；未知provider不造假。需要公司來源證據時再列精準類別／方法／DDL欄位缺件，不把家用實作工作塞入officeTODO。

### 後續公司新UI整合（不混本次ET105或ET106）

- [ ] QA後fetch看到公司origin/main d5a8bd1→095b3d2，WP212/213/214/215/914/501/502/503/504共9新WIP UI＋CREATE交接尚未merge／未部署。保本輪ET105固定224，不混入canonical；下一integration scope正常merge／freeze/fullbuild／正式guard與影響GUI驗收後再同步main，禁止force push。

同步後接續公司九頁整合：已fetch至`095b3d2`，新增WP212／213／214／215／914／501／502／503／504及其CREATE交接。這些尚未合併、建置、部署或驗收，不混入本輪Web224／379來源。先保留正常feature同步，再逐頁整合與驗收後同步main；不使用force push。ET106來源／metadata稽核準備沿下方待辦繼續。

## 最新接手：公司WIP載具拆批／併批Web224 C1（2026-11-20；限定GUI完成／main待同步）

- [x] 保留已驗Web220 dc34／372及Web222 3953／374的正常featurebranch推送／遠端讀回；各版proof86／69保持原樣，222小型本機紀錄71fa671a…的私有上傳尚待實證。
- [x] 正常合併Office最新df10bd08至3f99c172，凍結Web224 canonical f9bb9566…；新WP210／WP211只補正式隔離與既有KD框架，Bin只保留Office rawRecords alias，正式providers未交付。
- [x] C1完整建置exit0、封裝／部署Web e2df5e3d…與公開HTTP七項通過，224來源f9bb9566…保持；Root已Demo登入操作新兩頁guard／19入口KD／無假metadata／單一主標題／Close／重進／direct fresh、舊16native／direct OP、WP30730×40／四zoom與SD108空lookup。
- [x] 封存限定GUI73通過檢查點／73events／0observations：18native＋1direct、新兩頁重進／direct fresh、19KD／無假metadata／單一主標題、WP307／SD108空lookup界線與ET104真CRUD均通過；2筆全GUI建刪、SQL fixture writes0、獨立精準B/F皆0，fresh reload21收合選單／空首頁／logs[]。proof f2fa8af9…／receipt87802ec4…／cleanup3a5c9a4a…保持原檔。
- [x] C1 code `bacf0ee58288d1a4f1bec41a5a6bde00053d02bf` 完成376綁定（receipt399f648b…）並正常推送 `refs/heads/codex/homepc-office-wip-integration-20261120`，遠端讀回相同；73項proof保持不動，peer bba6f0d6…通過。
- [ ] 完成C1 feature-only checkpoint與本次狀態文件提交／綁定／分支同步；mainSyncPending=true。兩頁驗收後automatic review已允許normal main push，Git遠端因Office d5a8bd13拒絕nonFF，未force、未改main。
- [ ] Office 0b342616／d5a8bd13新增元件／等級併批兩頁另列待接手，尚未合併本輪worktree／建置／部署／驗收；C1先維持已驗224與feature同步，接續ET105 API工作，不將未驗新頁混入376來源。
- [ ] API6d／151份及DB0058保持，不重建API或套新schema；WIP providers持續由HOME接手。ET105僅隔離候選與純讀peer，尚未build／migration／正式部署。

本機仍為HOME（PostgreSQL clone／API／SSH），公司端為Oracle唯讀來源與UI；[Web224 QA](docs/qa/20261120-office-wip-carrier-merge-integration.md)記本版證據，mainSyncPending=true。下方220／222最新段為當次歷史，不將其proof改配224。

## 最新接手：公司WIP拆批Web222（2026-11-20；限定GUI完成／main待同步）

本機為HOME PC，負責PostgreSQL復刻、API、SSH與發行；公司端維持Oracle唯讀來源與UI。Office12c6a2e已與Web220 release dc34ee6正常合併至32d422b5，兩端工作保留。

- [x] Web220 dc34ee6已完成372來源綁定（收據9c186dc0…）、正常featurebranch推送／遠端讀回及私有7份證據；保留86項proof與當時mainSyncPending=true，不改配222。
- [x] 新Web222來源canonical ee360b1d…完整型別／Vite建置exit0並部署B330b9…，七項HTTP通過；API6d／151份及資料庫0058維持原版。
- [x] Root已封存Web222限定GUI69通過檢查點／70events／1個已解menu hydration harness觀察：WP208／209＋舊14native防護／Close、新兩頁重進／直接fresh／無假Bin／KD單一主標題、WP307 Grid30×40／四zoom、direct OP及SD108空lookup／Grid／zoom、ET104新Web完整smoke均實測；SD108未驗populated layout。
- [x] 2筆smoke全GUI建立並硬刪，獨立精準broker／forwarder皆0、SQL fixture writes=0；fresh reload空首頁／21個收合選單／logs[]。proof346d017b…、receipt fbb84410…及清理d8075801…封存，原harness觀察與穩定三層復驗保留，無產品改碼。
- [ ] 執行374份來源綁定並正常同步main；目前mainSyncPending=true，不預填新commit或push結果。
- [ ] WIP正式provider與原生交易持續由家用端接手；入口防護或DEV原型不算API交付。ET105僅隔離候選與純讀peer，尚未build／migration／正式部署。

本版證據與界線見[Web222 QA](docs/qa/20261120-office-wip-split-integration.md)；舊版歷史及既有待辦保留。

## 最新接手：公司WIP整合Web220（2026-11-20；限定GUI完成／main待同步）

本機是HOME PC，負責PostgreSQL復刻、API、PPK SSH與發行；公司端維護Oracle唯讀來源及UI。公司b3f0f06已與家用A1正常合併至基底7e71e38，兩端原始工作保留。

- [x] 整合公司14個新增WIP Vue；其中13個維持公司原Git blob，收藏頁與WP307新增正式未提供防護，補六個原生route並限定15個新入口套KD共用風格。
- [x] Web220完整型別／Vite建置exit0，已實際部署Web `823d0571d6dc`／canonical8071ec80…；七項HTTP與資產MIME／bytes／SHA／nonroot檢查通過。
- [x] API仍6d2501…／151份、PostgreSQL仍0058；本輪不重建API、不套新表或權限。A1完整checkpoint9cbe、featurebranch X65f17a0／Yb015e51與原API169／621、GUI87證據保留。
- [x] Root封存限定GUI86通過檢查點／87原始events／1個readonly harness誤判保留並真復驗；14原生＋1direct、Close／重進、WP307 Grid／顏色／四縮放及ET104新Web smoke通過。SD108無核准Area，只驗picker／grid／zoom／Close、不宣稱populated layout；2筆smoke全GUI建刪，獨立B/F皆0、freshreload logs[]，見本輪QA與proof81245a0a…。
- [ ] 核對372份來源（SQL1＋API151＋Web220），先正常同步本版featurebranch；actual commit／binding／push尚待實證，不假填main同步。
- [ ] Root另fetch到Office dbebd0f／最新12c6a2e；兩版未在本次220部署／驗收。接續正常merge新版、另做Web222及新驗收後才同步main，保持mainSyncPending=true及220來源／proof不動。
- [ ] WIP正式providers／HostId與人員交易等仍由家用端依來源逐項接手，不把DEV UI或不可用防護當成API完成；ET105僅唯讀audit done，API／migration未實作。

維護紀錄：[整合QA](docs/qa/20261120-office-wip-integration.md)。既有所有模組待辦及A1完成歷史繼續保留。

## ET104 A1 正式驗收（2026-11-20；分支已同步65f17a0）

本機是 HOME PC：PostgreSQL復刻庫／API／PPK SSH／部署；公司端是原生Oracle唯讀來源／UI。正式 API `6d2501aad008`、Web `56c31765e2af`、0058；路由 `/YMES/` 與 `/YMES/API/` 維持分離。

- [x] 既有Forwarder十五欄／PK1／index1核對後，只補三來源DEFAULT及CRUD。完整備份634316 bytes／1805 restore entries、交易差異白名單與獨立metadata通過，保留0057欄權限及父檔，無重建／回填。
- [x] API151／Web206固定來源完整建置與正式部署；API單輪八組169HTTP／621斷言，11自有範圍及Holder全0，獨立11項再讀0。
- [x] 自行按Demo登入正式app-browser，87項（77GUI＋10SQL讀回）通過；90原始events與3項已解harness誤判保留，沒有因此修改產品。12筆Forwarder全由GUI建刪，SQL未新增／刪除Forwarder；最後11scope全0／三個原始資料陣列空，重載錯誤紀錄空。
- [x] 補齊模組維護、QA、資料庫與部署紀錄；既有兩鍵raw／nullable／signed CAS、Edit0與2真更新、Apply乾淨停用、New才驗Broker2、舊parent缺失／退休、引用guard與workflow界線已記錄。
- [x] ET104 A1 release code `65f17a0c347acd4b5df2a1be1cad712138ececd6` 已正常推送 `refs/heads/codex/homepc-et104-20261120`，直接 `ls-remote` 讀回相同。358份來源綁定通過（SQL1／API151／Web206，未允許差異0；舊API131份僅representation、Web188份僅Git EOL差異），無force push。後續純文件狀態提交不改此release code；actual status SHA與遠端讀回另封存於checkpoint。mainSyncPending=true：公司b3f0f06的14個新WIP Vue／App／AreaShow將正常合併、另建新Web與驗收後再同步main，不能把A1的87項證據套用新產物。
- [ ] GUI完成後fetch已有公司提交 `b3f0f062e22b1df3437868a2c29ec51e80ebbb92`；A1紀錄完成後正常merge，保留公司14個新WIP Vue與App／AreaShow修改，另建Web220／驗正式入口及ET104回歸，再正常同步main。不能拿A1的206份來源／87項證據冒充新版本。
- [ ] 同步與整合後再fetch檢查下一交接；接續ET105等來源完整項目。完整Job／通知provider及其他WIP流程保持各自待辦。

維護與驗證：[貨運行模組](docs/modules/ENT/貨運行基本資料.md)、[ET104 QA](docs/qa/20261120-et104.md)。下方ET103等為歷史。

## 最新接手：ET103 報關行已驗收並同步 main 0c65a65（2026-11-20）

本機為 HOME PC，處理 PostgreSQL 復刻庫、API、PPK SSH、部署與驗收；公司端維持原生 Oracle 唯讀來源與 UI。最新 API `12f26b18e94a`／Web `b3949d57fd39`，migration **0057**；下方 ET102 及更早內容保留歷史。

- [x] 既有 Broker 13 欄與 PK/index 核對後，只補三個原生 defaults、Broker CRUD 及 Forwarder `SELECT(brokerno)`；完整備份／restore-list、交易內變更白名單及獨立讀回通過，沒有重建表或回填舊資料。前置工具失敗與修正證據保留於 QA。
- [x] 固定 API148／Web206 來源完成 .NET9 Release 與完整 Vue 型別／Vite 建置、正式部署、nonroot 與正常 HTTPS 資產核對。回復 API 保留 ET102 `0339807d5b7e` 的145份來源與既有防護，保留表與資料。
- [x] API 單輪八組126 HTTP／464斷言通過；11個精確資料範圍及holder全零，獨立再讀11項亦0，metadata不變、登出204。
- [x] 正式 app-browser 自行 Demo 登入專用分頁，59個檢查點（56GUI＋3SQL）通過；新增／重複／反覆套用、必填／原生長度／字面特殊鍵、dirty／雙向Tab、選取、批次核准及刪除部分成功、四態、raw／NULL／signed版本、引用防護、空白首頁／21收合圖示／重進與深路由重載皆有實證。最終59項無失敗觀察，不代表前置工具沒有失敗。
- [x] 十筆 Broker 全由 GUI 建立與刪除。SQL 僅設定自有衝突／舊資料條件及兩筆有標記的引用；引用精準清理後由 GUI 刪 R，最終三個自有資料陣列皆空、11範圍獨立全0。重載後 console 無紀錄，限該次範圍。
- [x] 正常TLS公開HTTP再核對：深路由200、小寫兩路徑404、API ready200、未登入Broker API401。明確QA請求識別通過，不修改邊緣服務規則。
- [x] SQL1／API148／Web206共355份來源綁定通過，未允許差異零；release code `0c65a655fae538280244289e281733f612a0eb4f` 已正常推送main。fetch確認origin相同，從012f257快轉保留兩端歷史，沒有force push或公司新增提交。後續純文件狀態提交不改此release code或重建產物。
- [ ] 同步後再 fetch 檢查新交接，接續 ET104 貨運行等來源完整的家用端工作。完整 Job/通知 provider 與其他模組不因本批驗收而改為完成。

維護契約、原生與 YMES 新增防孤兒行為、已測與未測分支，見 [ET103 模組](docs/modules/ENT/報關行基本資料.md)及 [ET103 QA](docs/qa/20261120-et103.md)。

## 最新接手：ET102 客戶連絡人已驗收並同步 main 7b6771e（2026-11-20）

本機為 HOME PC，負責 PostgreSQL 復刻資料庫、API、PPK SSH、部署與正式驗收；公司端負責原生 Oracle 唯讀來源與 UI。最新正式 API `0339807d5b7e`／Web `6a4f390f37b8`，migration **0056**；下方 OPB03 及更早狀態保留歷史。

- [x] 已備份並驗證 restore-list，僅新增來源核對的 Contact 13 欄／複合 PK／預設值與本表 CRUD 權限；沒有 seed、FK、額外 index 或父表權限擴張。
- [x] 145 API／206 Web 固定來源完整建置、正式部署、nonroot 與公開資產驗證通過；保留前一版 OPB03 API 作相容回復，不移除已建的 Contact 表與資料。
- [x] API 單輪八組 98 HTTP／406 斷言通過，七個精確範圍及 holder 全零、metadata 不變、登出 204。
- [x] 正式 app-browser 自行 Demo 登入，53 個檢查點通過（52 GUI、1 SQL）。涵蓋查找／全客戶狀態、新增／修改／複製、連續套用／確定、必填／重複、dirty／雙向 Tab、50 字元與字面特殊鍵、多選／部分刪除 1/2、stale、舊 raw 鍵及 NULL、關閉空首頁、21 個收合圖示、重進與深路由重載。兩次驗證器觀測錯誤與後續成功重驗完整保留，沒有改寫原始事件。
- [x] 11 筆 Contact 全由 GUI 建立及刪除；獨立 SQL 確認 Contact 為空後才清理六筆 lookup，七個範圍獨立讀回全零。最終重載 console 無紀錄，僅適用該次採集範圍。
- [x] 145 API／206 Web／1 SQL 共 352 份來源綁定通過，未允許差異零；已正常推送 release code `7b6771e4718a56a950f4a4de5c61564ea8ed4137`。再次 fetch 確認 origin/main 相同，從 c2c4930 正常快轉保留全部歷史，沒有 force push 或公司端新提交。後續純文件狀態提交不改本 release code 或重建產物。
- [ ] 同步後再 fetch 檢查下一項來源完整的家用端交接，持續接手；未提供的交易 provider 與其他模組保持待辦。

完整契約、限制與驗證證據見 [ET102 模組](docs/modules/ENT/客戶連絡人資料.md) 與 [ET102 QA](docs/qa/20261120-et102.md)。本批沒有交付 ET101 父客戶 writer 或角色引擎。

## 最新接手：OPB03 客戶站點對應已驗收並同步 main caae71d（2026-11-20）

本機是 **HOME PC**，操作 YMES PostgreSQL 復刻資料庫、API、PPK SSH 與部署；公司端的 Oracle 是 MES 原生來源，用來提供唯讀結構、原型邏輯及 UI。以下 OPB02 與更早的版本狀態保留為歷史，現在正式版本以本段為準。

目前 API `2a2291cc1163`／Web `fc83e8bc5484`，migration 已到 **0055**。OPB03 主、明細 CRUD、複製、真實查找及版本衝突處理已完成；API 八組單輪 162 HTTP／578 斷言通過，正式 app-browser 67 個檢查點（66 GUI、1 SQL 讀回）通過，23 個 GUI 測試範圍全零。完整操作、原始取證修復及未提供的原生細節見 [OPB03 QA](docs/qa/20261120-opb03.md) 與 [模組維護文件](docs/modules/OP/客戶站點對應設定.md)。

- [x] 全庫 custom 備份與 restore-list 驗證後套用 0055；兩表 23 欄、兩個複合 PK、兩個 index、NULL/default/ACL 核對通過；沒有重建既有主檔或新增 FK。
- [x] API 主來源 142 檔及保留 OPB02／OPB03 引用防護的相容回復來源 139 檔，均完成隔離 .NET 9 Release 建置與遠端 nonroot gate；正常 HTTPS 與 API 保護通過。
- [x] Web 最終 a2 僅修正順序欄位名稱；206 檔固定來源、完整型別／Vite 建置、公開目錄 755／檔案 644、資產 MIME／大小／SHA、nonroot 與正式 app-browser 操作通過。A1 暖身 14 項未灌入最終 67 項。
- [x] 真 GUI 驗證 Header Apply／Confirm 關窗、Detail Apply 轉 Edit／新 OP 主鍵與父子版本續存、選取／篩選、批次部分成功、NULL／stale／舊 raw PS／旗標 9／字面星號、主從刪除、空白首頁、21 個收合圖示、選單重進／深路由重載。最後重載與重載前採集的 console 紀錄均空；範圍詳見 QA。
- [x] 所有主檔由 GUI Add／Copy 並由 GUI 刪除，獨立 SQL 已證主、明細為空，再精確清理 12 筆 lookup，23 個範圍獨立讀回全零。原始 86 筆取證事件完整保留，修復容器版本標記後逐筆比對最終 67 項，並另保留四次觀測修正。
- [x] 正式程式提交 `caae71d25ed3b88274aeddc5095806e286b5816e` 已正常推到 main；fetch 確認當時公司端沒有新增提交，以 29b3c04→caae71d 快轉保留完整歷史，沒有 force push。1 SQL／142 API／206 Web 共 349 份來源綁定通過，未允許差異零（文字換行／BOM 表示差異依既定規則核對）；後續純文件狀態提交另記，不取代此 release code 或重建產物。
- [ ] 同步後檢查公司端新交接。下一個來源完整的候選為 ET102 客戶連絡人資料；目前只有 ignored 隔離候選，未整合、未建置、未判定 live schema，不能列為已完成。

OPB03 只完成本模組已提供的操作，不把其他 MES 交易 provider 或角色引擎列為完成；公司端僅需補兩項原生事件／查詢來源，見其專用待辦。

> **本批完成（2026-11-20）：已正常同步GitHub main `487e9d1`。** release code commit固定為 `487e9d1d15489be5d864c54abc832b81724f579d`；root核對1份migration／139份API／206份Web與已驗收來源一致後，正常推送395a→487，沒有force push或公司端新增提交。後續純文件狀態提交另記，不改本release code、不重建產物；歷史pending與其他未完成provider／模組待辦保留。

## 最新接手：OPB02 API／正式GUI已驗並同步main487e9d1（2026-11-20）

目前正式API **`1d09e4febf48`**／Web **`cfa5cf288359`**；資料庫migration已到 **0054**。OPB02 API八組分兩輪、正式IAB主從操作與精確清理均已取得通過證據，本批程式已正常同步main `487e9d1`。以下原「家用端最新進度」保留0053整合版發行當時的歷史快照，最新狀態以本段及模組文件為準；完整Job／通知等未提供能力仍不列為完成。

- [x] root完成全DB custom備份與restore-list驗證，0054原子套用並獨立核對13欄／兩PK／兩index／trigger0／欄與ACL差異0、Detail全表OPNo PK及app-role讀取probe；沒有seed。正式記錄見 `.tools/opb02-migration-applied-20261120.json`、[ECN模組](docs/modules/OP/ECN作業站群組設定.md) 與 [資料庫紀錄](docs/DATABASE_CONNECTION.md)。
- [x] root完成OPB02 API a2獨立建置／實際nonroot讀取與啟動gate，正式API為 `1d09e4febf482433d398a986a3d9458eca693324763a45cbcd468e0d791e2755`；相容回復映像保留ECN引用防護。API程式在兩輪回歸間未改。
- [x] 八組API聯集通過：首run `2FCE461D77A744BCBA78AD38E611EBF7` 的G1–6通過，G7傳輸中止，保留原FAIL紀錄並清理15個精確scope／holder全0；fresh run `4A1AE89BFC594FE58866353B07ED4665` 只補G7–8通過（31 HTTP／95斷言），同樣精確資料／holder0、metadata保持、logout204。兩份紀錄合計179 HTTP／556斷言，含首輪G7中止前檢查，不能當作單次八組全通或去重案例數。詳見 [ECN模組](docs/modules/OP/ECN作業站群組設定.md)。
- [x] root API-only checkpoint dryvalidate／apply完成，再部署Web a2 `cfa5cf288359f1f3bbfdd5dfc9f2dbb5457f4ef0e6537d0fc38c698edb902fd7`；nonroot、公開0755／0644與正常HTTPS資產MIME／大小／SHA全通。Web-only checkpoint亦dry／apply完成，206來源安裝於 `/opt/ymes/checkpoints/web-opb02-20261120-a2`；API1d09及migration0054原值、舊Web a3／Git395歷史保留。
- [x] root正式IAB驗收48個檢查點全部通過，其中1項是SQL cleanup讀回，不稱48次純GUI點擊。六個Group A／B／C／N／P／S全由GUI Add／Copy並GUI刪除；NULL／order／日期／raw空白PS、Copy必填、stale及批次1/2、0→2→-1→hard、SQL state1後真明細Add／Delete、SQL字面`*`後真lookup／CRUD、Tab／dirty及Close／重進／深路由reload皆有實證。SQL設定與真GUI核准分開；最後logs空陣列只限該reload。
- [x] GUI cleanup前獨立92／91已證Group與兩方向Detail全0、只剩9個lookup；精確90清理後獨立91的19項scope全0。模組MD已補全部實證與未提供／未測界線；Job候選存在503仍未實際觸發，不造假provider。
- [x] root已正常提交／推送本批程式至main `487e9d1`，origin確認相同，保留兩端歷史、沒有force push或公司新碼；同步前395a／pending記錄保留為歷史。後續純文件狀態提交另記，不取代release code。OPB01共享Element來源查證只派公司端程式／資源閱讀，見 [公司端待辦](todolist_officepc.md)；原家用schema／API與其餘模組待辦全部保留。

## 家用端最新進度（2026-11-20，正式 GUI 驗收完成，已正常同步 main）

此段為目前狀態；下方保留交接當時的待辦原文，歷史未勾選項不表示本段已完成內容又變回缺表。家用端管理 YMES PostgreSQL／API／PPK SSH；公司端持續提供原生 Oracle 的唯讀結構、來源邏輯與 UI。

目前運行 API `16a825af0bea`／Web `722bc259cc81`，migration 已到 0053。本輪 PD101／PD206／OP103／OP105／PS103／QC201／QC202／QC301／QC302 的已開放主要操作已用正式 app-browser 實際驗證；自行 Demo 登入、預設正式區、空白首頁、三層選單與收合圖示亦已重驗。修正四頁彈窗焦點、選單圖示裁切與公開資產權限；各模組 MD 保留未實作 provider 和未測分支，不把 API 回歸或 SQL fixture 當成 GUI 通過。所有專用測試資料已精確清理。公司端至 `4e0bae1` 的二十筆 OE／WIP 提交已正常合併並完成原 23 個入口防護；接續至 `f68ecea` 的 WP308／WP303／WP304 三筆亦已正常合併、建置、部署並以正式 app-browser 補驗 3/3，累計 26 個唯一路由的不可用提示、無 DEV 資料及離開／重進防護通過，詳見 [公司整合 QA](docs/qa/20261120-office-integration.md)。這 26/26 不是 API 或生產交易完成；原有 API／schema 待辦仍由家用端持續實作，GitHub main 已正常推送至 `c64d0ee`；兩端提交歷史均保留，沒有 force push。下一批 OPB02 草稿與 0054 尚未發行，須獨立保存，不混入本批。

- [x] 已正常合併公司端至 `3192964`，保留新 OE 頁、DDL 與 QC／PD206 來源。PD206 文件衝突同時保留雙方內容；沒有 force push 或捨棄任一端開發。家用端本批仍在正式 GUI 驗收，尚未以完成版本推到 main。
- [x] 0042–0050 已逐份備份、驗證 pg_restore --list 後套用並獨立讀回。0046／0047／0048 僅補既存引用表 SELECT；0049／0050建立來源核對的OP Type／共用Property空表，無FK或多餘index，詳見 docs/DATABASE_CONNECTION.md。沒有搬移Oracle業務資料。
- [x] PS103、PRD Program／Recipe 指派與產品 nullable CAS 已部署。PS103 原58項 API及實際GUI流程已通；PRD完整10群組與SAP專項已通。新版產品多選、取消／確定、部分成功1/2與stale409、重載後2/2、核准必要條件／成功／停用／實刪已由正式 app-browser 驗證；產品與目錄10項SQL計數皆0，見各模組MD。
- [x] PD101 正式 API 九組功能分兩輪共184項HTTP斷言通過；nullable CAS／UTC及NULL audit／引用鎖／雙向同名競爭／模組碰撞均驗證。兩輪15表與鎖holder精確殘留0。完整子設定Copy／IssueJob仍依模組規格，不冒稱全部原Core已完成。
- [x] PD206 最後完整一輪104項檢查加登出共105項通過，包含產品多版本與最後版、設備及作業站真刪除後保留抽樣規則、資格失效時拒絕保存、literal `*`、UTC／NULL audit、CAS與鎖等待。四表自有資料精確殘留0；不等同WIP抽樣執行引擎。
- [x] 捕捉PD206回歸中的OP刪除500，補齊六張真引用表SELECT（0048）；另部署通用主檔Npgsql錯誤503回應。當時API `269434c2aaf0`／Web `29139f507e77` 的四主檔登入讀取／匿名保護／小寫404共11項冒煙通過；PS103新UTC日期另5項HTTP與DB epoch/時間窗通過，自有Type/Process0。
- [x] 一般抽樣來源／ShowFlag子集18項HTTP通過；QC301／302的chart、Plan引用鎖、Create/Update/Approve與Import、反向Copy及alias十組分三輪共88項預期HTTP斷言通過。新因子目錄歧義／重複輸入／NULL stamp與Rule舊snapshot四組分兩輪共39項取得成功證據；每輪11表及本機／DB holder0。細節及各輪helper錯誤保留於QC301／302 MD，不冒稱單次全通或GUI通過。
- [x] QC一般source與因子防護已合入目前發行來源，OP103隔離API／Razor建置0警告／0錯誤、Web vue-tsc／Vite通過。21:19已啟動API `260dfd2ff2bb`／Web `760d6055e519`（`index-DI-geD67.js`），ready200；僅更新YMES容器，未清除其他專案或orphan。
- [x] OP103正式API十組回歸通過：run54BC802、112次HTTP、234項斷言，包含四態、nullable CAS、精準Property清理、namespace競爭及Type引用鎖雙方向。最後Type／OP／Property／自有PS／holder皆0。兩表Source19欄／PK／NULL/default/grants已核對；GUI與完整Property provider仍待，不猜路由或回空成功。
- [x] QC301／QC302 已完成本輪實際 Rule 保存／重複／清空、Add／Copy／Apply、核准／取消核准／停用／硬刪、一般 Plan、Copy2、NULL stamp Rule／stale，以及真 Excel 逐列匯入。原 `CODUI301N-1119-*` 與新測試範圍一併清理，含九個 GUI 產生識別碼的十三項提交後計數全零；詳見兩模組 MD。
- [x] PD101／PD206／OP103／PS103 的主要 CRUD、套用、查找、狀態與日期顯示已補實際 GUI；四頁的取消／套用焦點與正反 Tab 修補已發布重驗。使用 app-browser 自行按 Demo，無須再次等待使用者登入。缺少來源的 Copy／Property／WIP／Simulation 等分支保持明確未開放，不回假成功。
- [x] 驗證後正常 fetch，最新公司端為 `4e0bae1`（本機基底 `3192964` 之後二十筆 OE／WIP 提交）。接續正常 merge，保留兩端來源；合併完成前不以舊版覆蓋公司端。
- [x] 公司整合正式入口防護 23/23：OE 11 個、WIP 12 個。前 22 個於 Web `5959083456ce` 實測，a2 僅修改 SemiInventory.vue 並以 Web `61166de65bf6` 補驗 WP604。18 個有頁內 Close 的入口實按關閉，5 個基本 WIP 正式 fallback 由框架首頁離開，所有入口均重進通過；WP601／WP629 模式往返及無 currentLot 時 OPNo／Unit 不套 DEV 預設值亦已確認。這是未提供服務時的正確防護，不勾選下方正式 API／交易待辦。
- [x] 接續正常合併公司端 `f68ecea` 三筆 WP308／WP303／WP304。修正三頁正式 seed 洩漏、補 empty／disabled／handler guard／DEV-only modal，保留 DEV 原資料與流程；WP308 型別交換窄修後建置通過。Web `722bc259cc81` 的正式 app-browser 三頁均 0 DEV 業務列、不可用提示正確、查找／交易 disabled、頁內 Close→空首頁→同路由重進通過，console 無紀錄；原 23 加 3 共 26 個唯一入口。僅完成入口防護，未將新三頁正式 API／交易待辦勾為完成。
- [x] 已驗收來源與維護 MD 以 `84108ab`、`c64d0ee` 正常合併並推送 main；Web 206 檔與已部署快照逐檔核對一致。OPB02 未驗草稿另存，未混入本批，沒有 force push。後續公司端新提交仍須正常合併及重驗。

## 家用端接續：QC201／QC202（2026-11-19）

- [x] QC共用參數目錄0051、Reason參照鎖權限0052已備份並驗證pg_restore清單後套用；原生／PG參照／migration及live16欄比對無差異，PK/index/grants已獨立回讀。真實catalog保持空表，不seed假資料，見 `docs/modules/QC/因子參數目錄相依.md`。
- [x] 保存既有本機草稿後重新稽核：QC201／QC202原有NULL→0、子資料無版本及Factor metadata fallback不算正式可用；已接手修正。QC202 Vue已對齊單一saved DTO、Apply轉Edit、raw nullable stamp、JSON身分與部分刪除結果，Web型別／Vite建置成功；尚未部署或GUI驗收。
- [ ] 完成QC201狀態／nullable CAS、共用identifier／參照鎖、子資源snapshot版本、Copy預覽選擇、真實lookup與Vue對接。未交付的WIP刪除檢查、IssueJob、Simulation、ValueList／Table／Function provider不以空資料或成功替代；來源不足交公司端補證據。
- [x] QC201／QC202固定API快照13檔SHA一致，.NET9 Release 0警告／0錯誤，遠端API `95a153cef1d7` 已啟動ready200。QC202十組一次通過103項HTTP／444斷言、6表／holder0；QC201前六組175HTTP／544斷言、12scope／holder0，Op第7組另49HTTP／227斷言、14scope／holder0，合計七組分兩輪224HTTP／771斷言。每輪schema metadata保持、登出204。不是GUI驗收；Web仍 `760d6055e519`，新畫面尚未部署。
- [x] 兩頁最終Web a4固定快照vue-tsc／Vite exit0；只含QC201／QC202覆檔、不含OP105草稿。已部署Web `1c9b82c00343`（`index-M6-uxH7Y.js`／`index-GktQBV6c.css`），封裝907350 bytes；遠端8項HTTP確認入口／兩頁SPA／JS3331109與CSS875532 bytes及SHA／小寫404／API ready200全過。API當時為已驗證95a153cef1d7，沒有更動其他專案。
- [x] QC201／QC202 的本輪已開放主要功能已在 2026-11-20 用正式 app-browser 補驗，包含四種明細、參數來源 Copy、實際核准／Op、NULL／stale、管制內容 CRUD／規則／失效 Options。十六個精確資料範圍與 holder 全零；未提供及未 GUI 測的分支列於模組 MD。
- [x] OP105：兩表20欄比對及0053備份／套用／readback完成，僅補5defaults與owner CRUD；API隔離.NET9 Release 0警告／0錯誤、16a825af0bea已啟動ready200。正式8組145HTTP／501斷言一次通過，5owner表／group ref及其他7引用表精準鍵／holder0，metadata保持、登出204。包含真OP引用鎖與padded舊member防實刪。最終Web a2已修7項peer邊界、build exit0，23:14部署1f2dff75f080（DY_b-9Fr.js／BCM0CnE5.css），9項靜態HTTP及完整資產SHA通過；GUI仍待。
- [x] 可重建來源／發行界線已補 `DEPLOYMENT_PROFILES.md`：遠端 `/opt/ymes/checkpoints/fb22a87` 與本機checkpoint保留已部署來源；共用 `/opt/ymes/source` 尚有舊碼，不可直接預設重建退回舊版。

## 新交接公司端作業員 OP／Area 登入登出（2026-11-20）

- [ ] 閱讀 [OP／Area 登入登出規格](docs/modules/WIP/作業員登入登出_OPArea.md) 與 `docs/DATABASE_CONNECTION.md` 對應查詢結果。先核 YMES PostgreSQL live schema/migration 是否已含 Operator Login State/Log。
- [ ] 公司端使用受保護 Oracle profile 對 MESTEST `ALL_TABLES`、`ALL_SYNONYMS` 查 `TBLUSROPERATORLOGINSTATE`、`TBLUSROPERATORLOGINLOG` 均查無；source DDL/Create-only 不存在。若 PG 也缺少，先取得有該兩表的正確 Oracle 環境 DDL/metadata，再建立 CREATE SQL/migration，禁止用舊 Core INSERT/UPDATE 欄位推測表結構。
- [ ] DDL 確認後實作登入授權 User/Shift/current-state API、POST login、POST logout。Server 重查 target employee/shift/OP/Area、WorkDay ±1 與 LoginSerial 狀態，產生 serial/time，登入 State+Log 原子新增；登出按 LoginSerial 鎖定、計算 WorkingHour、原子刪 State/更新 Log。
- [ ] 保留現場員工刷入模式，同時限制授權操作者/terminal 可代登入的範圍。Audit actor、LoginDate、LogoutDate、WorkingHour 必須由 server 產生；不可信任 browser 送入的 EmployeeName、ShiftNo、serial、時間或 audit identity。完成後補 CREATE SQL、migration/API 規格及驗收紀錄。

## 新交接公司端 OPERATOR LOGIN_LOT 生產批作業員登入登出（2026-11-20）

- [ ] 閱讀 [生產批作業員登入登出規格](docs/modules/WIP/生產批作業員登入登出.md)、WP104/WP105 與 WP305 references；此頁公司端完成 CallType=MenuItem DEV，BR 呼叫端差異亦已記錄。
- [ ] 核對 YMES PostgreSQL live schema/migrations，重用 `TBLWIPOPERATORSTATE`、`TBLWIPOPERATORLOG`、`TBLWIPLOTLOGINSTATE` 對應資料；無新 Oracle table，不要新增重複 CREATE/migration。
- [ ] 實作登入保護的 Lot mode=5 資料查詢、簽入／簽出 commands。僅允許 Lot Status 0/1；server 重查 OP MultiOperatorMode=5、使用者有效性／OP 權限及 PreOPEndTime/WIPDate、既有區間與暫存狀態；不接受 browser 指定 LoginPlace、Mode、Creator 或 server time。
- [ ] 交易中同步 OperatorState/OperatorLog/LotLoginState 及 `funSHR_CI_EMP_ClockIn`／`funSHR_CO_EMP_ClockOut` 等價副作用。保留 Queue 或 MultiOperator 關閉時刪除 mode 5 現況的特殊下工分支，以及 BR CallType=1/2/3 的預登、批次暫存與權限行為。
- [ ] Company DEV 僅使用假資料，沒有 PostgreSQL/API，也未執行 build/test/browser；公司端已依原生 menu metadata 核實 FunctionNo `OPERATOR LOGIN_LOT`、FunctionKey `WP111`，交易與 API 仍待完成。

## 新交接公司端 Lot Operator ClockOut 批次作業員下工（2026-11-20）

- [ ] 閱讀 [批次下工規格](docs/modules/WIP/批次作業員下工.md)、WP104/WP105 與 Lot Operator Clockin 規格。本功能公司端完成 DEV 假資料，不含正式 API。
- [ ] 核對 YMES PostgreSQL live schema/migrations；重用 OperatorState/OperatorLog 與 LotLoginState，不新增重複表。候選列查詢需沿用已存在 Lot/OP/Area/Equipment/Group/TempEquipment schema 與 APIs。
- [ ] 實作登入授權 `GET /api/wip/lot-operator-clock-outs/lots`，固定 ClockStatus=1（LoginPlaceNo 非空），LotStatus 預設 Running=1，可接受有權範圍內 UserNo/PSNo/OPNo filter；安全分頁與穩定排序。
- [ ] `POST /api/wip/lot-operator-clock-outs` 僅接選取 LotNo/key。Server 重查登入現況、OP mode/place、group/privilege；operator user 由資料列限定，審計操作者由登入 session 取得，LogoutDate 用 server time。交易內新增 OperatorLog、刪 OperatorState、同步 LotLoginState checkout side effect，加入鎖／冪等／競爭錯誤處理。
- [ ] WinForms 將 CheckFlag 同步套用到同 UserNo+LoginPlaceNo 的所有列，批次組資料再呼叫一次 Service；檢查 mode/place 衝突或來源去重造成的差異。沒有新 Oracle table/DDL；公司端未連 PG、未執行 build/test/browser。
- [x] 公司端已依原生 menu metadata 核實 FunctionNo `LOT OPERATOR CLOCKOUT`、FunctionKey `WP108`；不代表正式 API 或交易已完成。

## 新交接公司端 Lot Operator Clockin 批次作業員上工（2026-11-20）

- [x] DEV 隔離 app-browser 驗 5 批預設全選、未認證禁止上工及 5 批／4 地點假上工；固定 12/02 02:00 重現夜班 WorkDay 錯誤，對齊 WP104 DEV 後複驗為 12/01，單元件 vue-tsc／邊界合成檢查通過。僅 DEV 假資料、尚未部署，原生 WP107 班別邊界請公司核實；詳 [WP107 模組](docs/modules/WIP/批次作業員上工.md)。

- [ ] 閱讀 [批次上工規格](docs/modules/WIP/批次作業員上工.md)、WP104/WP105 規格與本檔 WP104 交接。公司端完成的是 Vue DEV 假資料頁，不含正式 API。
- [ ] 先核對 YMES PostgreSQL live schema/migrations，重用 OperatorState/OperatorLog、LotLoginState、LotState、OP、Area/Equipment、Temporary Equipment 與 User/Shift/Privilege；本功能沒有新專用表，不新增重複 migration。
- [ ] 實作登入授權、分頁 `GET /api/wip/lot-operator-clock-ins/lots`。必須按 WinForms/Core 邏輯展開 `MultiOperatorMode`／`PartialMode` 與設備、Area、Group、TempEquipment mapping；LotStatus 預設 Running=1、ClockStatus 預設 All=0、1/2 分別判斷 LoginPlaceNo 非空/空。保留 PSNo/OPNo/LotNo 排序並限制查詢範圍。
- [ ] 重用 WP104 員工 challenge，實作 `POST /api/wip/lot-operator-clock-ins`。request 只帶 challenge、WorkDay、選取 LotNo；server 重查所選 LotState/OP mode/place，彙整不同 location 後做 OP privilege、Shift、UserLevel、系統參數與現況檢核。
- [ ] 以一個冪等 command/交易處理 `CLOCKIN_AUTOCLOCKOUT`、OperatorLog/OperatorState、LotLoginState 與 `funSHR_CI_EMP_ClockIn` 同等副作用；AP Server 時間由 server 產生。不可由 Vue 傳任意 OPNo、LoginPlace、MultiOperatorMode、LoginDate、UserLevel、ShiftNo 或 user identity。
- [x] 公司端已依原生 menu metadata 核實 FunctionNo `LOT OPERATOR CLOCKIN`、FunctionKey `WP107`；現有路由已對應 FunctionNo。公司端沒有執行 build/test/browser，也未連 YMES PostgreSQL；正式 API／交易與 Function ACL 仍未完成。

## 新交接公司端 WP105 使用者登出作業（下工）（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP105 規格](docs/modules/WIP/使用者登出作業_下工.md)、WP104 規格、`docs/DATABASE_CONNECTION.md` WP104/WP105 記錄及 Oracle references。
- [ ] WP105 沒有新專用表。先查 YMES PostgreSQL live schema/migration history，重用 OperatorState／OperatorLog 與 LotLoginState；不可重複 CREATE。User/Shift/OP/Area/Equipment/System Parameter 沿用現有共用 schema/API。
- [ ] 重用 WP104 員工密碼驗證 challenge。登入授權讀取只限 challenge 員工的 OperatorState；不可開放全廠現況。LogoutDate 由 server 產生，不接受 browser 時間。
- [ ] 實作逐列 `POST /api/wip/operator-clock-outs/close`：request 只帶 challenge 與伺服器查得現況的 `(multiOperatorMode, loginPlaceNo)` key；server 重新查並鎖定目前狀態，原子新增 OperatorLog、刪除 OperatorState、同步 LotLoginState side effects。Vue 依來源逐列呼叫；失敗停止，回報先前成功及未處理列，保留來源部分成功語意。
- [ ] 加冪等／並行防重、權限與稽核；處理狀態已被其他操作關閉、同使用者相同 place/mode PK 等錯誤。檢查 API 不接受任意 UserNo、時間或工作分鐘。
- [ ] 公司端僅完成 DEV 假資料頁，未連 YMES PostgreSQL、未建立 migration/API，未執行 build/test/browser；家用端完成 schema/API 後更新驗收紀錄。

## 新交接公司端 WP103 列印流程卡（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP103 規格](docs/modules/WIP/列印流程卡.md)、本段與 `docs/DATABASE_CONNECTION.md` 的 WP103 記錄。
- [ ] 先核對 YMES PostgreSQL live schema／migration history 與既有 WIP Lot Basis/State、Process Node/Relation、OP、Product、Customer、RunCard Log、`tblprdRuncardMap`、User Defined Report、System Parameter 及現有 lookup API。WP103 沒有新專用表；不得重建或重複建立 CREATE-only 已涵蓋的共用表，確實缺表才補 migration。
- [ ] 實作登入授權 `GET /api/wip/run-cards/lots`，固定預設 Status 0/1/4，服務端排除 `LotState=0`，保留 HotLot DESC、Priority、LotNo 排序；查詢欄位與參數化／分頁規則依 spec。lookup 重用 Area、Production Segment、OP、MO API。
- [ ] 實作 `POST /api/wip/run-cards/preview`：重驗所選 Lot 的登入者可見範圍，`processScope` 對應 Core `IsAllProcess=2/1/0`，Include Log 控制歷程載入；保留一般流程與 Net Flow 的報表步驟來源、使用者定義 `Runcard` 範本與多 Lot 合併預覽。
- [ ] RunCardStyle 由 server `wsSYS.LoadParameter` 同等設定解析，不接受 browser 自選。Style 0 產生 ActiveReports 相容 PDF；Style 非 0 先載入 `tblprdRuncardMap`，ProductNo 精確配對失敗才 fallback `*`，找不到設定需明確錯誤。確認/移植 `PD_Kit.clsPRDKit.funRunCardExecute` 與 Excel/custom map renderer；未完成時不可回傳假成功。
- [ ] 列印文件回傳 PDF，由使用者在瀏覽器選擇本機印表機；不要讓瀏覽器傳入 server printer/path。相容 WinForms：Style 0 的 Print 僅作用列，Preview 可多選；Style 非 0 的 Print 逐筆處理選取 Lot。定義 PDF 產生錯誤、缺 Template/Map、空流程及大量 Lot 的回應。
- [ ] Production API 完成後更新 schema/API、整合與部署證據。公司端 WP103 Vue 頁只用 DEV 固定假資料，未連 PostgreSQL、未實作 API/migration、未執行 build/test/browser。

## 新交接公司端 WP113 THEIL LOT SHEET PRINT（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP113 規格](docs/modules/WIP/LOT_SHEET_PRINT.md)、本段與 `docs/DATABASE_CONNECTION.md` 的 WP113 記錄。此功能與 WP103 是獨立 WinForms Form／Service／Core／ActiveReports。
- [ ] 先核對 YMES PostgreSQL live schema/migration 與 WP101/WP201 已有 Lot Basis/State/Property、MO、產品、流程、OP 屬性、BOM、材料、Wait/ERF disposition、使用者資料，以及 THEIL Matrix `XX_TBLLOTMARITX_THEIL_BU1`。公司端已有 Oracle source DDL／PG CREATE reference；無新專用表，不要重複 CREATE。真正缺 schema 時才查 live Oracle metadata 和做 forward migration。
- [ ] 實作登入保護 `GET /api/wip/lot-sheet/lots`：至少需要 MO No 或 WO 建立日期區間，Start < End；伺服器依 Core 的 `LotState<>0`、HotLot DESC／Priority／LotNo 排序並分頁，不要加 WP103 的 Status 0/1/4 限制。
- [ ] 實作 `POST /api/wip/lot-sheet/preview`：server 讀 RunCardStyle，重新授權與讀取 Lot；維持 Current/Original Process、重工步驟、Net Flow、MOState 99 RunCard Log、Style 0 同 MO 限制及 THEIL Matrix／產品屬性／BOM／處置／人員等報表資料，回傳 ActiveReports 相容 PDF。
- [ ] 移植 THEIL Style 非 0 RunCardMap 精確配對及 `*` fallback；不可套 WP103 或讓 client 選 report style。無可用 renderer 時要明確回錯，不回空白成功 PDF。
- [ ] 實作 Print 產檔及 `WIP_PRINT_COUNT` 更新：重用 `TBLWIPLOTPROPERTY`，依規格使用 command/idempotency key 與 transaction，處理瀏覽器無法確認實體印出的差異。不可再造 print count table。
- [ ] 實作 `POST /api/wip/lot-sheet/empty-version`：ProductNo/Version，讀產品流程、OP Attribute、BOM、人員資料並使用 THEIL Empty Version 報表；不改 Lot、不增 Print Count。
- [ ] 公司 DEV `/YMES/WIP/LotSheetPrint` 目前是假 Lot／假報表、localStorage 假次數，未連 API/PG，未執行 build/test/browser；家用端完成 API/schema 後更新驗收與部署紀錄。

## 新交接公司端 WP104 使用者登入作業（上工）（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP104 規格](docs/modules/WIP/使用者登入作業_上工.md)、`docs/DATABASE_CONNECTION.md` 的 WP104 段與三個 Oracle reference 檔。公司端只做 Vue DEV fake UI，沒有正式 API。
- [ ] 對照 YMES PostgreSQL live schema／migration history。Oracle source metadata 已證實 OperatorState PK `(userno,multioperatormode,loginplaceno)`、OperatorLog PK `(sid)`；CREATE-only `database/reference/mestest_wip_wp104_create.sql` 只在 live schema 缺表時改為 forward migration。LotLoginState 重用 WP305 表／reference，不重建；Employee/User/Shift/OP/OPArea/Equipment/System Parameter 沿用共用 schema/API。
- [ ] 做登入保護 `POST /api/wip/operator-clock-ins/verify`，以 server 驗證 EmployeeNo/password，節流並遮蔽 request body log；不可將員工密碼存 browser 或寫一般 log。回傳短效 challenge 綁定員工與目前 session。`WIPChkPassword=0` 仍需 server 檢查員工/班別狀態。
- [ ] Context/lookup API 回伺服器時間、`WIPChkPassword`、`CLOCKIN_AUTOCLOCKOUT`、Shift、有效 OP、Area/Equipment；從 Server 主檔查 mode 與使用者 OP privilege，不信任 Vue 傳入的 UserLevel/ShiftNo/登入身份。
- [ ] `POST /api/wip/operator-clock-ins` 用 challenge、OPNo、LoginPlaceNo、WorkDay 及明確 auto-clockout confirmation。Server 重新驗證 user/shift、班別時間、UserLevel!=3、OPPRIV、LoginPlace、工作日與伺服器時間不可未來；多工 mode 0/1/2 規則見 spec，mode 5 回導 WP111，不當一般上工。
- [ ] 一個交易內依 `CLOCKIN_AUTOCLOCKOUT` 決策，必要時結束舊 `TBLWIPOPERATORSTATE` 並新增 `TBLWIPOPERATORLOG`，新增本次 State；多人加工功能啟用時同步生成 `TBLWIPLOTLOGINSTATE`，執行 reverse/update side effects。定義鎖、冪等鍵、PK 衝突、工作日自動下工與 rollback。
- [ ] 公司 DEV `/YMES/WIP/OperatorClockIn` 有固定假員工、密碼、班別、OP／Area／Equipment lookup 與 localStorage 假上工/下工紀錄；未呼叫 API/PG、未執行 build/test/browser。家用端整合後更新 API/schema/驗收/部署紀錄。

## 新交接公司端 WP302 載具現況管理（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP302 規格](docs/modules/WIP/載具現況管理.md)、本段及三張 Oracle source DDL／metadata、CREATE-only reference。
- [ ] 先核對 YMES PostgreSQL live schema／migration history。WP302 新查證表為 `tblwipcarrierstatedetail`、`tblwipcarrierstatedetaillog`、`tblinvstockerstate`；對 live schema 確實缺少的表才新增 forward migration。不要因 CREATE-only reference 對既有 schema 重跑 CREATE。
- [ ] `tblwipcarrierstatedetail` 在 Oracle 沒有 PK，僅有 ComponentNo 非唯一 index；`tblwipcarrierstatedetaillog` 沒有 PK／索引。CREATE-only 不可自行補唯一鍵、FK 或額外欄位。`tblinvstockerstate` 的 PK 是 `(StockerNo, LocatorNo, ContentNo)`。`tblwipcarrierstate`、CarrierType、LotBasis/State、ComponentState 沿用既有 reference/schema。
- [ ] 實作登入授權 GET `/api/wip/carrier-state` 及 `/api/wip/carrier-state/{carrierNo}/details`；回傳欄位依 WinForms：CarrierNo、CarrierCategory、CarrierType、CarrierState、Description；Detail 可見 CarrierPosition、ContentID、BCIP、ComponentNo。完整資料排序需穩定，不能假設 Detail 有主鍵。
- [ ] 實作登入授權 POST `/api/wip/carrier-state/{carrierNo}/put-in`，body 只接 LotNo、起始 Position。Server 自查載具/type 與 `CarrierLayer*CarrierCapacity`、lot `LotState=1` 且 Status 0–5、Stocker 占用、ComponentState、全球既有 ContentID/ComponentNo、CarrierPosition 容量／重複。Components 由 server 查出；無 Component 時使用 `N/A`。UserNo/BCIP 取登入者。
- [ ] WinForms 對多 Component 按位置逐筆 Check→Add，後一筆失敗時先前新增不回滾；若維持相容，API 回傳 `insertedCount` 與停止原因。每次單列檢查加寫入需以交易／鎖原子執行：鎖住 CarrierState 與對應 lot state，再查重複與 position，避免不同使用者同時占用相同位置或同一元件掛到多個載具。
- [ ] 實作 POST `/api/wip/carrier-state/{carrierNo}/take-out`（指定 ContentID，依來源刪掉同 CarrierNo + ContentID 的全部元件列）及 `/clear`（清全部內容）。刪前驗證每個 Lot 都仍符合原 WinForms lot-state 條件；同交易寫 `tblwipcarrierstatedetaillog`、刪 Detail、清除 lot CarrierNo。每個 command 要有冪等性、錯誤碼及並行鎖。
- [ ] 保留來源權限：WinForms `Carrier Change`、`Lot Change` 按鈕預設隱藏且受 `ExeGroupControlPriv` 控制。為完成同等功能，新增受獨立權限保護的 PUT `/api/wip/carrier-state/{carrierNo}/state`（`carrierState` 僅 0/1）與 PUT `/api/wip/carrier-state/{carrierNo}/details/flag`（`contentId`、`componentNo`、`flag` 僅 0/1）；後端記錄登入者稽核，不信任 browser user number。
- [ ] 記錄來源相容性問題：Core 在刪除前查舊 Detail 數量，只有舊數量 <=1 才把 CarrierState 設為 0；Clear 多列後可能留在狀態 1。DEV 已重現。API 若修正為依刪除後內容更新狀態，列為明確行為修正並保留回歸案例。
- [ ] Log DDL 雖有 PutInTime/TakeOutTime，`AddCarrierStateDetailLog` 此流程未寫這兩欄，metadata 沒有 trigger；未經其他來源證據不要自行填入。公司端未連 PostgreSQL、不做 migration；由家用端完成 API/schema/deployment。

## 新交接公司端 WP601 包裝作業家用端接手（2026-11-19）

- [x] Pull 最新 `main` `39a5d60`，閱讀 [WP601 規格](docs/modules/WIP/包裝作業.md)、`database/reference/mestest_wip_wp601_source_ddl.sql`、`mestest_wip_wp601_create.sql`、metadata 與 `docs/DATABASE_CONNECTION.md` 的 WP601 查證紀錄。
- [x] 先核對 YMES PostgreSQL live schema、migrations 與 19 張 Oracle 功能表。`0129_wip_wp601_packaging_schema.sql` 只建立實際缺少的 18 張；既有 Relation 原樣保留。不可建立不存在的通用 `TBLWIPMOLINEPACKL`。
- [x] Catalog 回讀核對欄位／型別／nullable／default／PK；新表沒有 `ymes_app` SELECT／DML，沒有新增 FK／trigger／猜測索引。Rollback 只在全部新表為空時才可刪除。
- [ ] 共用 `TBLWIPLOTSTATE`、MO／Product／Packing Rule／Label Rule／Lot Component 與 `TBLINVWIPINVENTORY_SEMI` 等沿用既有 YMES schema/API；不要重複建表。`TBLWIPMOLINEPACKRELATION` Oracle 沒有 PK、只有兩個非唯一索引；`TBLINVPACKMERGELOG` 沒有 PK／index。保留 Oracle key/nullable/precision，不能自行猜 PK/FK。
- [x] L1–L6 包裝清單、每箱 Detail 與 Relation 登入保護唯讀 API 已在隔離 QA clone 與正式 app-browser 驗證；0133／0134、產品／工單 packing rule 讀取 API 已部署正式 API，細節與 SHA 見 [WP601 模組文件](docs/modules/WIP/包裝作業.md)及 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 建立登入者授權唯讀 API：ComputerName 的 PackConfig、LabelPrinter、產品／包裝規則配件與精確 LotState；已部署 production API。L1–L6 清單／Detail／Relation／hierarchy、產品／工單 packing rule 亦已部署；參數化查詢、結果上限與錯誤回應見 [WP601 模組文件](docs/modules/WIP/包裝作業.md)。
- [ ] POST command 實作 Pack Lot、Pack closed package、Pack Close、Delete、Combine、Unboxing；伺服器重驗 MO/PDLine/ProductVersion、LotStamp/狀態/OP/BR、重複關係、Status=11 庫存分流、Component、可用數量、上下層 CloseFlag 與各層容量。保留 `CloseFlag=1` 自動封箱／`2` 強制封箱、Lot split、L1–L6 主/明細、Relation、PackState/Log、WIP Lot State、FGD In 關聯及 merge/dismantle log side effects。
- [ ] 所有相關表更新必須在明確交易與適當鎖定/CAS 下原子提交；定義重送 idempotency、防止重複掃碼扣量與並發超容量。不能用 CRUD 或只寫包裝明細取代 `clsLot.ExePacking*` domain 行為。失敗需明確回滾或留下可重試交易狀態。
- [ ] `ObjectFileHandler("INVMOPackingCombineDismantle")`、CodeSoft／BarTender 本機 COM 與標籤範本是外部相依；設計授權的 server-side label job／列印代理與補印契約。WP602 公司端 DEV 已完成，但正式列印／補印 API 與實體列印代理尚未完成；不可由 browser 任選 server path/printer。
- [x] WP601 唯讀第一階段 Migration 0129／0133–0136、正式 PostgreSQL 套用、API-only releases、隔離 QA 與正式 app-browser 驗證已完成；正式頁面仍 fail closed，交易 command 與列印仍待開發。公司端 Vue DEV 假資料與 Oracle 唯讀，Production UI 接線列於公司待辦。

## 新交接公司端 WP301 設備上料（2026-11-20）

- [x] Pull 最新 `main` `39a5d60`，閱讀 [WP301 規格](docs/modules/WIP/設備上料.md)、WP301 DDL／metadata 與 shared OE／Operation CREATE references。
- [x] 核對 18 張直接相依於 YMES live schema／migrations（2026-11-29 snapshot）；0130 只建立缺少的六張可信來源表，當時 `TBLINVWIPINVENTORY_RAWLOG` 因缺可信 DDL 暫不建立；公司端已於 2026-12-01 交付 DDL／metadata，後續 live schema 比對仍待辦。
- [x] 回讀六張新表欄位數／來源 PK／空表狀態與 `ymes_app` ACL；僅授 SELECT，沒有 DML。
- [x] 建登入授權 GET 查詢：已核准且非 VIRTUAL 設備、狀態 0/1/2/3/6 工單、設備上料階層與元件明細。保持 WinForms NewType=1 語意：指定 MO 時現況 Grid 仍載入該設備全部已上料；指定 MO 影響 mount 投料點與 BOM 主物料。正式 a1 已部署，契約與驗收見 [WP301 模組文件](docs/modules/WIP/設備上料.md)與 [部署設定](DEPLOYMENT_PROFILES.md)。
- [ ] 建 POST `mount`、`unmount`、`sequence-change` commands；不得以 GET 修改。Server 重查設備 IssueState/Class、MO state/BOM、物料／產品有效狀態、CheckLotNo、庫存可用量、投料點、MaterialLevel、半成品批號、元件／基板／晶圓映射、效期／解凍／上料順序。不可信任 client 傳入 CheckLotNo、PutInPlaceType、MaterialLevel、庫存量或 Seq 結果。
- [ ] `mount` 交易需協調投料點扣帳、`tblwipeqpmaterialstate` 新增／累加、`tblwipeqpmtlstate_comp` 與 map states、OpenDate／ExpireDate／AcclimationDate，以及必要 Inventory Raw Log。`unmount` 需按全部物料或單一 Component 語意還原庫存、維護現況／map states、處理 ResetOpenDate 與 Raw Log。`sequence-change` 以設備現況完整鍵原子交換兩列 Seq。
- [ ] 唯一鍵請依 Oracle source：設備現況 `(EquipmentNo, MaterialNo, InputMaterialNo, MaterialLotNo, MONo)`；元件現況 `(MONo, EquipmentNo, MaterialNo, InputMaterialNo, MaterialLotNo, ComponentNo)`；兩個 map table 依規格中各自的完整複合 PK。定義重複請求、跨表交易、鎖／CAS 與明確錯誤碼。
- [ ] Core 有些庫存／半成品查詢僅依 LotNo 並讀第一列；同 Lot 跨 Inventory/Locator 有多列時，API 必須依 InventoryNo／LocatorNo／MO 完整限定或回傳歧義，不可依 DB row order 任選。
- [ ] Vue DEV 使用 `ymes.dev.wp301-eqp-material-loading.v1` localStorage 假資料，沒有接正式 API。公司端不連 PostgreSQL、不做 migration；家用端完成正式 API、schema 比對與部署驗收。

## 新交接公司端 WP629 在製品庫包裝作業（2026-11-19）

- [ ] Pull 最新 `main`，閱讀 [WP629 規格](docs/modules/WIP/在製品庫包裝作業.md)、WP601 包裝規格及 `docs/DATABASE_CONNECTION.md` WP629/WP201/WP601 Oracle reference 記錄。
- [ ] WP629 沒有專屬新表：先核對 YMES PostgreSQL live schema/migrations，重用 WP601 的 L1–L6 包裝表、Detail、Relation、`tblinvpackstate`／`tblinvpacklog`，以及既有 `tblinvwipinventory_semi`、`tblwiplotstate`、MO/Product/Packing Rule/Label Rule。若 live schema 缺少共用物件，只依已核實 Oracle DDL 建缺少的 forward migration；不建立另一套 WP629 表，不重建既有表。
- [ ] 在共用 packing domain service 加入由授權 FunctionKey/command 決定的 inventory-inline 執行模式。不要信任瀏覽器提交 InlinePackingFlag、Status 或 InventoryNo；伺服器重查 Lot `Status=11`，並由 `tblinvwipinventory_semi` 取得 WIP InventoryNo。
- [ ] Pack Lot／package command 需重驗 MO、Product/Version、packing rule/層級、Lot/包裝現況、Component、PackQty、CloseFlag、關係和重複掃碼。展開包裝內的 Lot，確保全部仍是 Status=11、同 InventoryNo，並與目前未封箱內容一致；維持 WP601 的容量、下層先封、配件、分批與 package serial 規則。
- [ ] `TBLINVWIPINVENTORY_SEMI` PK 含 LocatorNo，同一 Lot 可有多個庫位列；舊 Core 只依 LotNo 查、無 `ORDER BY`，WinForms 使用 Rows(0)，無法證明其選庫位為確定規則。API 應偵測多筆有效庫位並明確回報歧義／要求明確庫位規則，不可悄悄依 PostgreSQL row order 任選。
- [ ] 保留 WinForms 掃 Lot／PackingNo 時的 FGD In 關聯檢查；已建立 FGD In 的來源 Lot／包裝禁止重複包裝與拆併。
- [ ] `TBLINVWIPINVENTORY_SEMI` PK 含 LocatorNo，同一 Lot 可有多個庫位列；舊 Core 只依 LotNo 查、無 `ORDER BY`，WinForms 使用 Rows(0)，無法證明其選庫位為確定規則。API 應偵測多筆有效庫位並明確回報歧義／要求明確庫位規則，不可悄悄依 PostgreSQL row order 任選。
- [ ] 依來源把 InventoryNo 作包裝現況 OPNo、NodeID=`N/A`、PkgType=`1`；以交易維護共用包裝 Detail/Relation、PackState/Log。WP629 Pack Close 即使到最高層也不得將 Status=11 改成 Status=4；不要額外改動或扣減 WIP Inventory，除非另有經核實的來源副作用。
- [x] 公司端已提交 `INVMOPackingCombineDismantle` Form/inline Designer、Service/Core mapping。Combine 先拆目標箱並處理同步 BR/Transfer，再做 Combine；成功後另有非同步 TransferLot_Multi。Unboxing 有整層、零散、拆至 Lot 三種模式；不得以 CRUD 回成功。
- [ ] 正式 WP629 Delete/Combine/Unboxing API 應在新交易內維持 Core 的 CloseFlag、Detail、Relation、PackState/Log side effects，並處理來源先後順序可能造成的部分成功；標籤資料與列印須沿用正式 label job/授權代理，不呼叫 server WinForms COM。
- [ ] 對每一跨表 command 定義 transaction、鎖／CAS、冪等鍵及可辨識業務錯誤；先比對現有 WP601 API/migration 是否已提供共用服務，再擴充，不要重複建 endpoint 或 schema。部署與 PostgreSQL 驗收留在家用端；公司端 WP629 畫面只有獨立 DEV localStorage 假資料。



## WIP WP603 舊 handoff 歸檔（2026-11-29）

- [x] 原始 WP603 home handoff 已由本檔上方「HOME WIP WP603 在製品庫帳務 schema 0131／0132」取代；目前唯一有效的查詢 API／commands 待辦與公司端來源交付要求集中在該段，避免重複維護舊狀態。

## 新交接公司端 WP604 半成品庫帳務維護（2026-11-19）

- [ ] Pull 最新 `main`，閱讀 [WP604 規格](docs/modules/WIP/半成品庫帳務維護.md)、`database/reference/mestest_wip_wp604_source_ddl.sql`、`mestest_wip_wp604_create.sql` 及 WP604 資料庫查證紀錄。
- [ ] 逐表核對 YMES PostgreSQL live schema、migrations、欄位型別、nullable/default、PK、索引與現有資料；CREATE-only 僅供比對，缺表才新增 forward migration。Oracle 查到的功能表為 `tblinvsemiinbasis`、`tblinvsemiindetail`、`tblinvsemiincomponent`、`tblinvsemiinventorycomponent`；`tblinvsemiinventory` 和 `tblinvtransactionstate/log` 沿用 WP201／WP605，不重複建表。
- [ ] 實作登入保護的 InventoryType=2 lookup、SEMI Inventory 查詢、Component 優先／Good Bin fallback 明細 API；保留 LocQty>0、排序及 TBLSYSBIN.BINORDER 動態欄位規則。
- [ ] SEMI In 單據僅查 State=0，Confirm 需以服務端固定交易種類 Source=20 執行。注意 `TBLINVSEMIINBASIS.Source` 是另一欄：0=手動外購、1=From WIPInventory_SEMI；Source=1 需同交易扣來源庫存。重用 `TBLINVTRANSACTIONSTATE/LOG`，處理 Basis 0→1→2/3、防重、並發鎖、庫存/Component/Lot State、容量與 release log。
- [ ] Turn API 需檢查來源數量與狀態、目的庫別/核准 Locator、容量及並發；WIP/FGD/SEMI 三向搬動的 Inventory、Component、Lot/Component State、reverse state 與 release log 同交易保存。檢查 `SEMI_WAFER`、`TBLWIPCOMPRULEMAP_*`、`TBLINVTemp_Component` 及外部 release-log handler 相依，缺乏來源時標示不可用，不略過副作用。
- [ ] 公司端 Vue 頁 `/YMES/WIP/SemiInventory` 目前僅用 localStorage DEV 假資料，沒有 Production API/migration；家用端完成後更新規格與共用交易契約。公司電腦不連 YMES PostgreSQL。

## 新交接公司端 WP605 成品庫帳務維護（2026-11-19）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/WIP/成品庫帳務維護.md`、`database/reference/mestest_wip_wp605_source_ddl.sql`、`mestest_wip_wp605_create.sql` 及公司端 Oracle 查證紀錄。
- [x] 已核對共用 `tblinvtransactionstate`／`tblinvtransactionlog` 原本缺表，依 WP605 Oracle DDL 以 migration `0073` 建立空表；`ymes_app` 僅 SELECT。FGD 專用四表仍需逐表比對 YMES live schema／migration；不得直接執行 CREATE-only 覆蓋既有表。
- [ ] 共用表沿用 WP201／WP101、SMD、PRD、OE references；重用 `tblinvfgdinventory`、`tblinvlocatorbasis`、WIP Lot／Component、`tblwipgoodbinstate`、`tblsysbin`、`tblinvwipinventory_component`、`tblinvwipinventory_semi` 與 `tbloemobasis`，禁止重複建表。Oracle 未找到 `TBLINVFGDINVENTORYBIN`，UI Bin 來源是 `TBLWIPGOODBINSTATE` 的動態 Bin 欄位。
- [ ] 實作登入保護 WIP FGD Inventory API：庫別／儲位 lookup、庫存查詢、component/bin 明細、Add upsert、逐筆 Del、容量／並發檢查及 FGD→FGD／SEMI／WIP 轉庫。服務端重查 IssueState、Lot 狀態、容量和庫存；依 spec 保留各 Core 路徑的庫存／Lot／Component／release log side effects，釐清外部 `iMESWIPReleaseLogHandler.dll` 契約。
- [ ] FGD In Source=30 必須一次涵蓋 TransactionID 產生、TransactionState、Basis 0→1→2/3、ExeFGDIn 過帳、State→Log 搬移及防重送；Source=1 還需扣來源 SEMI/WIP inventory。不可僅新增 queue row 或只改 Basis 狀態。共用 Log 原生只有 PK unique index、無 FK／trigger／額外 index；`ymes_app` 寫入權限未授，待交易 API 契約核定後處理。
- [ ] DEV localStorage 並不實際過帳庫存；Production API／schema 完成後依模組規格更新索引、handoff、測試／部署紀錄，公司端再 pull 核對 WinForms 契約。公司端不連 PostgreSQL。

## 前置家用端交接（歷史待辦）

## 新交接公司端 WP102 生產批開立_批次（2026-11-19）

- [x] 2026-12-02 PPK／SSH 唯讀 catalog：`TBLWIPLOTPROPERTY_TEMP` 全 schema 無同名或去底線別名，Oracle DDL 已交付四欄與 PK；無額外 index／FK／trigger 是歷史交接說法，WP102 專屬原始 dictionary 結果尚未定位。家用僅準備單表候選與隔離 PG 測試；未套用正式資料庫、未授權 app，詳 [WP102 模組](docs/modules/WIP/生產批開立_批次.md)。
- [ ] 公司端待 WP102 同源同版 Oracle 版本、NLS_NCHAR_CHARACTERSET、四欄長度 metadata、鍵值 collation、constraint／index／trigger 原始 dictionary，以及 supplementary 字元欄位 assignment 邊界確認；候選 postcheck 未比較 CHECK expression 或確認空表，需另行補強或明示局限；驗證空字串／比較與 staging writer 清理契約後，才進一步審查候選。舊 PG 參考 schema 為小寫 `ymes`，不能直接執行；正式目標為大寫 `"YMES"`。

- [ ] Pull 最新 main，讀 docs/modules/WIP/生產批開立_批次.md、database/reference/mestest_wip_wp102_source_ddl.sql 與 mestest_wip_wp102_create.sql。
- [ ] 比對 YMES PostgreSQL live schema/migrations：WP102 新增需求只有 ymes.tblwiplotproperty_temp；tblwiplotproperty 已列於 WP101 schema/reference。工單、WIP LotBasis/State/Process 與 BOM/Process/Serial lookup 都是共用表，禁止重建或覆蓋。
- [ ] 若 TEMP table 不存在，先驗證備份再新增 forward migration；欄位為 LOTNO varchar(50) NOT NULL、PROPERTYNO varchar(20) NOT NULL、PROPERTYVALUE varchar(255) NULL、LOTSERIAL varchar(55) NULL，PK (LOTNO, PROPERTYNO)；無 FK/額外索引僅有歷史交接敘述，待原始 dictionary 補證。Create-only SQL 僅是空表參考。
- [ ] 接登入保護 WP102 批次 API：重查 MOState=3、UnReleaseLotQty、Product LotBase、MO Process、BOM 及 SYS serial mode；不可信任 UI 顯示欄位，也不能使用 DEV 批號。自動序號由 server 驗證並原子保留，沿用 WP101 LotBasis/State/Process/Property domain logic，不重複實作 CRUD。
- [ ] 一次批次請求逐筆回報結果；每筆交易需鎖定／條件扣減 MO 餘量，執行建批、StartLot、LotCreate material deduction、狀態 0→1、Property/SAP data。保留舊 Core 前批已提交、後批失敗可能部分成功的語意；不可錯誤宣稱全回滾。
- [ ] 處理 Service 的 TEMP staging 生命週期：若使用 tblwiplotproperty_temp，依 LOTNO/PROPERTYNO 隔離並於失敗時清理；亦可採 transaction 內 staging，但要保留逐批結果。檢查 WIP_BIGQTY/WIP_SORTQTY、WIP_CIMLOTNO/WIP_INSP_NO/WIP_M_LOTNO property 對應及 SAP_PCSQTY/SAP_ARGQTY/SAP_PRDQTY 欄位。
- [ ] API 完成後更新 WP102 規格、TODO、forward migration、交易回歸及部署紀錄；公司端 pull 後再接 Vue contract。公司端不連 PostgreSQL；Oracle CREATE-only 不可直接執行到 YMES。

## 新交接公司端 WP101 生產批開立（2026-11-19）

- [ ] 先 pull 最新 main，再讀 docs/modules/WIP/生產批開立.md 與 database/reference/mestest_wip_wp101_source_ddl.sql / mestest_wip_wp101_create.sql。
- [ ] 對 YMES live schema、migration 與現有資料逐一比對七張來源表；表已存在就沿用，不重建、不覆蓋資料。只在確認缺物件且完成備份後新增 forward migration。工單／產品／流程／元件／Lot Property metadata 都是共用資料，禁止重複建表。
- [ ] 實作工單候選與批次查詢、Add/Edit/Copy/Delete/Release API。新增／修改須交易性保存 lot basis、流程、起始站、元件、略過 OP、Property 與 MO component booking。
- [ ] Delete 必須做 CloseLot 等價 WIP 狀態與關聯清理，不可直接刪主表。Release 需交易內鎖定並重查 MO 未下線量、LotState、元件 ReleaseState，再處理扣料、StartLot、lot state/WIPDate、MO 扣量與 property transfer。
- [ ] 動態 Lot Property 寫入須使用 metadata table/field 白名單；未下線量歸零時委外庫存、ECN 及自動 BR/OP/TransferLot 的後續語意依規格補齊。批次 API 每列獨立結果、第一筆失敗後先前成功不可謊稱回滾。
- [ ] 防止並發超量開批：以 DB row lock 或條件式扣量／影響筆數 CAS 保護，不能只做無鎖讀取後比較。補 API／schema 變更、交易回歸與部署紀錄。
- [ ] CREATE-only SQL 僅作型別／約束參考，不可整份直接執行取代 live schema；不得把 Oracle 連線秘密寫入 repo。

## 公司端新交接（2026-11-19，OE／QC／PRD）

- [ ] [OE101／OE102](docs/MODULE_REPLICATION_SPEC_INDEX.md#工單管理--訂單) 訂單主檔、明細、屬性與結案。已提供四張表的 Oracle DDL 及 CREATE-only 參考。先核對 live schema，再實作正式 API、資料驗證及狀態互斥。
- [ ] [OE201–OE205](docs/MODULE_REPLICATION_SPEC_INDEX.md#工單管理--工單) 工單基本資料、刪除、查詢及兩種達交率。先核對五張工單表和後續用料、ERP、挑片、簽核等相依表的現況。保留兩個報表對缺日期分母與 LeadTime 的各自規則。
- [ ] [OE206](docs/modules/OE/工單用料清單.md) 工單用料與存料 DDL 已交付。正式 API 須跟工單刪除、發放、庫房扣料及 OE207 存料現況共用鎖與狀態。
- [ ] [OE207](docs/modules/OE/工單存料現況.md) 衍生存料查詢及元件唯讀查詢。元件表 Oracle DDL 和 CREATE-only 已備妥。
- [ ] [OE208](docs/modules/OE/工單結案.md) 工單結案共用 OE201 DDL。正式 API 需以 WIP／庫房與 ERP 資料檢查結案，保留舊狀態與版本條件。
- [ ] [OE209](docs/modules/OE/工單元件資料維護作業.md) 工單元件維護共用 OE201 元件 DDL，新增異動紀錄表參考。正式 API 須處理序號、同秒異動、單位轉換及同交易保存稽核。
- [ ] [OEB01](docs/modules/OE/工單挑片資料查詢.md) 正式唯讀挑片資料與安全的動態測項欄位。已提供測試 Recipe 表及既有挑片配置 DDL 連結。
- [x] [OEP01](docs/modules/OE/工單開立_晶片測試.md) 半成品關聯表 Oracle DDL 與 PostgreSQL CREATE-only 已交付；家用端唯讀核遠端 `ymes` 全 schema 無同名／去底線等價表。建立前需核對來源版本、trigger、其他 index／FK 與字元語意；公司端缺件已列待辦，不重索已交 DDL。
- [ ] OEP01 半成品關聯表依可信來源確認後建立並驗證；正式 PKG 交易需覆蓋挑片、元件分派、發料及版本驗證。
- [x] 工單共用 DEV 預覽修正帳號／環境變更後舊草稿與確認續作；46 項合成測試、局部型檢、獨立複審及 app-browser 指定流程見 [OEP01 模組](docs/modules/OE/工單開立_晶片測試.md)。已保存合成 localStorage 仍跨測試帳號共用，不是正式身分隔離。
- [ ] [QC103](docs/modules/QC/抽樣計劃.md#公司端-formcore-與函式目錄查證2026-11-19) 已有 FUNSA、Type 4／6 旗標及 QC301 一般／Wafer 選表來源。QC107 實際字典值與部署開關仍待交付，QC108 標準 FUNQR 方法名單均對應空實作。
- [ ] [PD206](docs/modules/PRD/產品抽樣頻率規則.md#父主檔生命週期來源查證) 已補產品、設備與站點刪除／停用及 WIP 萬用鍵順序。父資料暫不存在及競態處理仍須由 YMES 明定。

## 家用端本輪交付與接續（2026-11-19，QC103／QC107／QC108）

- [x] QC103 抽樣計劃、QC107 計數判別法則、QC108 計量法則的獨立主檔 API/Web 已部署；正式 app-browser 實測範圍、來源依賴限制與清理證據見各模組 MD。缺少真實算法、ValueList 或共用簽核的分支仍明確回應不可用，沒有使用 DEV 資料替代。
- [x] migration 0034–0037、0041 已核對來源並套用，包含 QC301/QC302 的真實預設法則依賴；0038–0040 已完成 PRD schema 基礎，PRD API/Web 尚待下一批部署與驗收。三份備份已用 pg_restore --list 驗證，見 docs/DATABASE_CONNECTION.md。
- [x] 修正既有八個 repository 的資料庫物件存在檢查，使用 pg_catalog 區分缺表與權限不足，避免未取得權限時被當成缺表而略過必要驗證。相關 API 讀取回歸通過，維護規範見 docs/DATABASE_OBJECT_VISIBILITY.md。
- [x] QC301/QC302 的預設法則、引用鎖、逐列交易與故障回滾已實測；QC302 壞 XLSX／空資料列錯誤處理、乾淨錯誤訊息與站內匯入確認窗已驗證。QC301 改用真實核准法則目錄，抽樣選項不可用時只限制相關編輯功能。
- [x] QC401/QC402 真實瀏覽器選檔、預覽、重複列與部分成功已通過。新增 YMES 標準無業務資料 XLSX 範本（非舊 MES binary）；範本 API 200，格式以 ExcelDataReader 與獨立讀取器驗證。
- [x] QC401/QC402 取消後結果不確定狀態已修正並通過正式瀏覽器重驗；兩者均提示可能部分保存並重新查詢，不誤報成功或整批回滾。實測自建資料已精確清理。
- [ ] 下一批接續已準備的 PRD Program／Recipe Group 與產品 nullable CAS、PS103 schema/API；之後修復 QC301 全部寫入契約的 nullable state/stamp 及 Rule 開窗 snapshot。尚未驗收的工作不標成完成。
- [ ] 保留既有 QC201/QC202 本機草稿，待共用依賴補齊後完成正式驗收。先同步經驗證版本、正常合併公司端新提交，再繼續所有可執行家用端待辦，不 force push。

## 家用端交付與下一批（2026-11-19）

- [x] QC101、QC102、QC401、QC402、PS101 API/Web 已部署；各頁 CRUD、適用的核准/停用/多選及版本操作已由正式 app-browser 驗證，精確測試鍵SQL計數皆0。完整範圍與限制見各模組MD。
- [x] forward migrations 0029–0033 已套用，來源欄位／PK／nullable/default及ymes_app grants已核對；備份 `ymes_before_0029_0030_20261118.dump`、`ymes_before_0031_0033_20261118.dump` 已驗證可讀。
- [ ] QC401/QC402 瀏覽器選檔工具停滯；真實 multipart預覽/匯入API及頁面重查已驗證，但完整選檔端到端、取消與匯入故障注入仍待處理。官方範本及共用Issue/Job待公司來源／共用服務，不冒充已完成。
- [ ] 完成本輪同步後接 QC103、QC107、QC108：程式已準備並經交叉檢查，六張來源表live audit均缺少，下一輪備份後新增forward migration及正式驗收。QC301/QC302新增跨模組鎖定也須回歸驗證。
- [ ] 單一模組完成不是停止點；同步公司端更新後繼續其餘可獨立主檔與共用依賴。

## 家用端持續開發進度（2026-11-18）

- [x] QC503 Driver 與 PS102 製造層別 API/Web 已部署，正式 app-browser 操作驗證完成；測試資料 SQL 計數為 0，API/Web healthy、readiness=200。
- [x] 本輪 Web 以本機 vue-tsc/Vite 驗證後產物建立 runtime image，解決遠端 Node heap OOM；作法見 `DEPLOYMENT_PROFILES.md`。
- [x] QC401/QC102/PS101/QC101/QC402 本輪主要功能已部署驗證；詳細限制與下一批見2026-11-19交付段落。


## 家用端接手摘要（2026-11-18）

- [x] QC501/QC502 已部署並完成本輪正式 app-browser 操作驗收，測試資料清空；細節見本檔 QC501/QC502 完成紀錄與各模組文件。
- [x] 已整合公司端 `28bc913` 及其前 23 筆新增提交，保留全部 DDL、規格與 UI；處理雙方文件衝突，補正 PRD/PRS 的 TypeScript/初始化/換版格式錯誤。完整 .NET Release 與 Web Vite build 成功。
- [x] 合併新增頁在本機 Development 完成相關修正的基本操作檢查；PRD/PRS 正式 API 與完整 CRUD 驗收仍依下方交接，未標成正式可用。正式站本輪發行範圍為 QC501/QC502。
- [x] GitHub main 已同步整合提交 `340db5f`，包含公司端 `7125143`，未使用 force push。下一個家用端功能先接 QC503「檢測設備連線程式」；沿用 migration 0027 的 Driver 表及 QC501/QC502 共用查找。

## 已完成家用端：PS102 製造層別設定（2026-11-18）

- [x] Live schema 核對確認缺表，驗證備份 `/opt/ymes/backups/ymes_before_0028_ps102_20261118.dump` 後套用 migration `0028_ps102_fab_prs_stage_basis.sql`；來源 PK、Sequence 全表唯一、nullable/default 及 `ymes_app` CRUD grants 均保留。
- [x] 已部署登入保護清單/CRUD/核准、Sequence 1–9999/全表唯一、nullable DataStamp CAS、server audit、0/-1 實刪與 2→-1 停用；有 Issue/Job 表但共用流程未接入時回 503，不改資料。
- [x] 正式 app-browser 驗證新增/套用後修改、相同 Sequence 編輯、複製防重、四狀態/查詢、多選核准取消/確定、多選停用/刪除與 Close；測試 A/B 已清空。規格及維護紀錄見 `docs/modules/PRS/製造層別設定.md`。
- [ ] 共用簽核服務日後建立時接入完整 IssueManagement；正式 API 的功能角色 ACL 依使用者目前暫緩決策維持登入保護。

## 已完成家用端：PS101 生產區段資料（2026-11-19）

- [x] migration0030、API/共用LOTNO查找、版本及正式頁面主要操作已部署驗證；細節及未測範圍見 `docs/modules/PRS/生產區段資料.md`。
- [ ] 共用完整簽核與後續相關PS模組仍繼續接手。

## 最新公司端交接：PS103 流程類別資料（2026-11-18）

- [ ] Pull 最新 GitHub `main`，讀 `docs/modules/PRS/流程類別資料.md`、`docs/DATABASE_CONNECTION.md` 的 PS103 段落，以及 `database/reference/mestest_prs103_process_type_source_ddl.sql` / `mestest_prs103_process_type_create.sql`。
- [ ] 查 YMES PostgreSQL live schema/migrations 的 `YMES.tblprstype`。PS103 是此表的 owner；先核對欄位、PK、nullable/default 和現存資料。缺表才新增 forward migration；若已存在，保留資料，只補 live schema 確認缺少的 default，禁止重建。
- [ ] Oracle 結構：`processtype varchar(20) NOT NULL` PK；`description varchar(255) NULL`；creator/reviser varchar(10) nullable；create/revise date nullable；`issuestate numeric(1,0) DEFAULT 0 NOT NULL`；`datastamp numeric(11,0) DEFAULT 0 NULL`。來源僅 PK unique index，無 FK/額外 index。PostgreSQL CREATE 檔是參考，不是直接部署 migration。
- [ ] 實作登入保護 FunctionNo=`PRS TYPE`、FunctionKey=`PS103` API：GET `/api/process-types?issueState=&processType=`、POST、PUT `/{processType}`、DELETE `/{processType}`、POST `/{processType}/approve`。Vue DEV 頁 `/YMES/PRS/ProcessType` 已固定此契約。
- [ ] Add/Copy 共用新增流程：ProcessType 必填、正規化大寫、最多 20；Description 最多 255；server 設 Creator/CreateDate。除 PK unique 外，新增時還要以不分大小寫檢查 `TBLPRSProcessBasis.ProcessNo` 衝突，來源 clsProcess 明確禁止兩種識別碼相同。
- [ ] Edit 僅允許 IssueState=0、ProcessType PK 不可改，只更新 Description、Reviser/ReviseDate，DataStamp null-safe CAS 並遞增，競爭回 409。IssueState 0/-1 刪除時同一 transaction 先清 `tblprsprocessproperty` 中 `processno=ProcessType` 的列再刪 `tblprstype`；狀態 2 CAS 改 -1，狀態 1 禁止。多選 UI 是逐筆處理，回報每筆成功/失敗。
- [ ] Approve 只允許狀態 0，重用共用 IssueManagement IssueNo=`PRS TYPE`。無 Job/Detail 直升 2；有簽核設定先轉 1、發第一關通知，callback 核准 2/退回 0；API 不得略過簽核流程。
- [ ] Property 按鈕重用 shared `TBLPRSProcessProperty` API。legacy 以 ProcessNo=ProcessType 開啟且 ProcessVersion 未指定，列表查詢省略版本以載入該 ProcessNo 的所有版本；Property 編輯畫面空白 ProcessVersion 對應資料庫鍵值 -1，新增、修改、刪除均須以 -1 傳送而 UI 顯示空白；default value 需重用 Element 驗證，新增檢查 ProcessNo/version，核准 IssueNo=`PRS PROPERTY`。勿將屬性列複製到新 ProcessType。協調 PS104，避免複製兩套 property controller。
- [ ] PS104 `GET /api/process-basis/lookups/process-types?issueState=2` 應查同一張 `tblprstype`，重用 PS103 schema/lookup，不另建 lookup 表。完成 schema/API 後更新規格和 TODO、commit/push `main`；公司端再 pull 對接。公司端 PS103 使用 DEV localStorage，未連 YMES PostgreSQL，也未執行 build/test/browser。

## 最新公司端交接：PS104 流程基本資料（2026-11-18）

- [ ] Pull GitHub `main`，先讀 `docs/modules/PRS/流程基本資料.md`、`docs/DATABASE_CONNECTION.md` 的 PS104 段落，以及 `database/reference/mestest_prs104_process_basis_source_ddl.sql` / `mestest_prs104_process_basis_create.sql`。
- [ ] 比對 YMES PostgreSQL live schema、migration 和欄位 defaults。Create SQL 是對照，不可直接整份執行、不可重建既有表。First-phase 有 `tblprsprocessbasis`、`tblprsnodebasis`、`tblprsopapsdetail` 三表；確認 live objects 後，只為缺失建立 migration。
- [ ] Oracle DDL 中三個 `VARCHAR2(n CHAR)` 長度與 PostgreSQL varchar(n) 相同；`ALL_TAB_COLUMNS.DATA_LENGTH` 是 bytes，不是來源字元數，不要用 byte 數誤改欄寬。
- [ ] Source defaults 與 first-phase Create 目前可見差異：ProcessBasis 的 IssueState/TuningProcess/CurVersion/PartialType/DataStamp = 0；NodeBasis 的 NodeType=0、NodeVersion='N/A'；OPAPSDetail 的 ApsFixEqpTime/ApsVarEqpTime/BatchOP=0、BatchMaxQty=999999。先查 live `pg_attrdef`，只對 live 缺少的 default 加 forward `ALTER COLUMN SET DEFAULT`；保留 nullable/原資料。
- [ ] 首次新增 PS104 專屬的四張缺表：`tblprsnoderelation`、`tblprsnodexml_clob`、`tblprsprocessproperty`、`tblprsopapsbase`。`tblprstype` 由 PS103 建立、`tblprsproductionsegment` 由 PS101 建立；PS104 重用兩張共用表及其 API/lookup，不另建重複表。欄位、PK、NULL/default 依 Oracle DDL/CREATE 參照，Oracle source 僅 PK unique index，無 FK/額外 index。不要自行新增索引/FK。
- [ ] 完成登入保護 PS104 API，路徑、DTO 和 DEV Vue 實際呼叫見功能規格：process basis list/Add/Edit/Delete/Approve/Copy/Version、Property CRUD/Issue、Exclude OP、已核准 PS/ProcessType lookup 及 Excel import。
- [ ] IssueState 語意：0 未核准、1 簽核中、2 已核准、-1 不使用。Edit/Draw 只允許 0；Version 只允許 Active/current；刪除 0/-1 實體清理子表，2 用 DataStamp CAS 標成 -1，1 禁止。多表 delete/copy 使用單一 transaction。Creator/Reviser/時間由 API principal/server 設定；DataStamp null-safe CAS，衝突回 409。
- [ ] 核准不能由 API 直接改狀態：核對非空流程圖、Exclude OP；無 Issue Job/Detail 才可 direct Active，有設定則走共用 IssueManagement IssueNo=`PRS BASIS`，維持 Pending、簽核 callback、第一關通知與 CurVersion 前版切換。
- [ ] Flow Form 依節點/連線表和 `NodeXmlString`/CLOB snapshot。舊 XML 由外部 iMESXMLFlow.dll 序列化；未證明相容前不要把 Vue JSON 寫入 XML 欄位，也不可對外宣稱 Web 流程圖可和舊 WinForms 互通。決定 serializer 方案後才開放 Production graph write。
- [ ] 流程匯入舊程式只讀 xls/xlsx 第一個工作表、逐 ProcessNo/Version 呼叫外部 `DataImporter.DataImport.ProcessDataChecker`；程式碼不在來源樹。檢查部署是否可取得該 DLL/規則，否則以 API 實作核准作業站、同一區段、類別、重複主鍵、逐筆結果及取消/背景作業，不可回傳假成功。
- [ ] 完成 schema/API 後更新規格與 TODO、commit/push `main`，公司端再 pull 對接。公司端 PS104 Vue DEV 使用 localStorage，未連 YMES PostgreSQL；未執行 build/test/browser。

## 最新公司端交接：OPB01 作業站參數群組設定（2026-11-18）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/OP/作業站參數群組設定.md`、`docs/DATABASE_CONNECTION.md` OPB01 段落，以及 Oracle source DDL / PostgreSQL CREATE-only 對照。
- [x] 核對 YMES live schema 後以 `0155_pd102_opb01_master_tables.sql` 建立 `YMES.tblopgroupattrib`：14 欄／三欄 PK，`ymes_app` 未授權；原生 DDL 與 PG CREATE-only 分別為 `database/reference/mestest_opb01_operation_group_attribute_source_ddl.sql`、`mestest_opb01_operation_group_attribute_create.sql`。備份與 postverify 詳 [OPB01 模組](docs/modules/OP/作業站參數群組設定.md)；不得重跑 0155。
- [ ] `TBLOPGROUPATTRIB` 原生 trigger 狀態及兩表 VARCHAR2 BYTE／CHAR 語意待公司端核實；OPB01 正式 API／權限尚未開放。
- [ ] `TBLSYSELEMENTBASIS` 已由 first-phase schema 提供，不要建立重複 Element 表；重用客戶基本資料與 OPB02 ECN 群組 lookup。
- [ ] 實作登入保護的 OPB01 API，FunctionNo=`B_OP GROUP ATTRIB`、FunctionKey=`OPB01`。Vue `OperationGroupAttribMaster.vue` 已固定 `GET /api/operation-group-attributes`、`GET .../editor`、`POST .../batch-save`、`DELETE ...`、三種 lookup、Element values/validation 及 `GET /api/system/parameters/InputAbortLog` 路徑；DTO 見模組規格。
- [ ] 主表複合 PK `(CUSTOMERNO, OPGROUPNO, ELEMENTNO)`；來源 NOT NULL、欄長、nullable/default 照 Oracle DDL。`BYSECONDCLASS`、`DATASTAMP` nullable DEFAULT 0。Oracle 只有 PK unique index，無 FK/其他 index；不要自行加 FK/index。
- [ ] 查找僅用已核准客戶、`TBLOPECNGROUPBASIS.ISSUESTATE=2` ECN 群組、`TBLSYSELEMENTBASIS.ISSUESTATE=2 AND ELEMENTTYPE=5` 產品 Element。CustomerNo=`*` 表共用。Select List values 重用 `wsSYS.LoadElementValue`；Key In 驗證重用 `wsSYS.ChkElementValueValid`/SYS Core，不能只檢查前端清單。
- [ ] Batch Save 使用單一 transaction，依新增/修改/刪除旗標處理所有列；任一筆失敗整批 rollback。修改用 DataStamp null-safe CAS，舊值 NULL 以 `IS NULL` 比對，成功遞增；未命中回 HTTP 409。Audit 僅由 API principal/server 設定。
- [ ] 複製改變 CustomerNo 或 OPGroupNo 時，對目的複合鍵新增存活明細，原群組不變；目的 PK 已存在則沿用舊 Copy Core 的略過語義。DataFlag=2 的刪除列不可複製。
- [ ] 多選主 Grid 刪除依舊 WinForms 逐筆呼叫；每筆處理 optional `InputAbortLog`，不得把 UI request 當成批次原子交易。Element editor 的多列 Apply/Confirm 則必須是原子 batch transaction。
- [ ] 檢查 YMES 權限、既有客戶/ECN/System Element API，並更新 API/schema 規格與 TODOLIST。完成後 commit/push `main`，公司端再 pull 對接 Production API。DEV localStorage 假資料不可寫正式資料庫。

## 最新公司端交接：OPB02 ECN 作業站群組設定（2026-11-18）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/OP/ECN作業站群組設定.md`、`docs/DATABASE_CONNECTION.md` OPB02 段落，以及 Oracle source DDL / PostgreSQL CREATE 對照。
- [ ] 比對 YMES PostgreSQL live schema/migrations：`YMES.tblopecngroupbasis`、`YMES.tblopecngroupdetail`。Oracle source DDL 在 `database/reference/mestest_opb02_ecn_operation_group_source_ddl.sql`；CREATE-only 參考在 `database/reference/mestest_opb02_ecn_operation_group_create.sql`。只補缺表的 forward migration；既有表只做必要 alter migration，不重建、不覆蓋資料。
- [ ] 實作 FunctionNo=`B_ECN OP GROUP BASIS`、FunctionKey=`OPB02` 的登入/API 權限及規格所列 endpoints。Vue 固定使用 `/api/ecn-operation-groups`、`/{opGroupNo}/operations`、`/lookups/production-segments`、`/lookups/operations`、POST/PUT/DELETE、`/{opGroupNo}/approve`。
- [ ] 主表 `OPGROUPNO VARCHAR2(20)` PK；GroupName 50、PSNo 50、Description 255；OPGroupOrder NUMBER(6,0) nullable；IssueState NUMBER(1,0) NOT NULL 且 Oracle 無 default；DataStamp NUMBER(11,0) nullable DEFAULT 0。保留來源 NULL/default，DataStamp 用 null-safe CAS，衝突回 409；audit 僅由 API principal/server 設定。
- [ ] Detail PK 是 `OPNO` 單欄全表唯一（不是 `(OPGROUPNO, OPNO)`），OPGroupNo/OPNo 都必填 20 字元。新增只能選 `TBLOPBASIS.IssueState=2`、`PSNo` 與所屬群組完全相等，且目前未出現在任何 `TBLOPECNGROUPDETAIL` 的 OP；這是全域排除。不要把 `PSNo='*'` 當萬用值。
- [ ] 主檔修改僅狀態 0；刪除時 DB 狀態 0/-1 在單一 transaction 先刪 detail 再刪 basis，狀態 2 採 DataStamp CAS 改 -1 並保留 details，狀態 1 禁止。不可相信 request body 的 IssueState 作為授權依據。來源沒有 FK 或 PK 以外的 index，不要自行新增。
- [ ] 核准使用 IssueNo=`OP ECN GROUP BASIS`：重用共用 IssueManagement。無 Job 或 Job 無 Detail 時直接 0→2；否則建立 Job/Detail、設定 1，核准 SQL 更新 2、退回 SQL 還原 0，通知第一關。不要在 Vue/API 繞過既有簽核服務或遺漏通知。
- [ ] 明細新增/刪除為逐筆操作、沒有明細 Edit；明細可在任何群組狀態操作（WinForms 沒有狀態限制）。明細新增需重驗群組、OP 核准狀態、PS 相同及全表 OPNo 唯一，刪除實體資料。
- [ ] API/schema 完成後更新模組規格與 TODO、提交並 push `main`，供公司端 pull。DEV localStorage 假資料不得寫入正式資料庫。

## 最新公司端交接：OPB03 客戶站點對應設定（2026-11-18）

- [ ] Pull 最新 main；閱讀 docs/modules/OP/客戶站點對應設定.md、OP101–OP105 規格，以及 database/reference/mestest_opb03_customer_op_mapping_source_ddl.sql 和 mestest_opb03_customer_op_mapping_create.sql。
- [ ] 先核對 YMES PostgreSQL live schema/migrations 的 tbl_bopcustopmapbasis、tbl_bopcustopmapdetail。Oracle DDL 已由公司端 PowerShell 5.1 + Oracle.ManagedDataAccess 直連查證；source 只有兩表 PK、無 FK/額外索引。CREATE-only 檔不是直接部署指令；僅缺表才新增 forward migration，既有表先比欄位與資料。
- [ ] 實作登入保護 FunctionNo=B_CUSTOMER OP MAPPING API。Vue CustomerOPMappingMaster.vue 頁面 /YMES/OP/CustomerOPMapping 已固定主/明細 CRUD 路徑及 lookup 路徑，細節見規格。
- [ ] lookup 重用既有 Customer Basis、Production Segment、OP Basis API/資料；客戶與區段、作業站都只提供 IssueState=2。作業站需依主檔 PSNo 過濾，不新增相同主檔 lookup tables。
- [ ] Basis PK (CustomerNo, CustomerOPNo)；Detail PK (CustomerNo, CustomerOPNo, OPNo)。必填及字數依 Oracle source DDL；TransactionFlag 僅 0/1。來源 CustomerOPSeq NUMBER(3,0)，但 WinForms NumericUpDown 範圍 0–999999；UI 保留原範圍，API 回清楚 DB 欄寬驗證錯誤，除非查 live schema/現存資料後另有遷移決定。
- [ ] Edit 主檔 PK 不可變；已有明細時 PSNo 不可改。明細可修改 OPNo，路由用舊 OPNo 對應、body 帶新 OPNo，需驗複合 PK 唯一。
- [ ] DataStamp nullable + DEFAULT 0；Basis/Detail edit 都要 null-safe CAS，衝突回 409；Creator/CreateDate/Reviser/ReviseDate 只由 API principal/server 產生，忽略 request audit 欄位。
- [ ] 主檔刪除在單一 DB transaction 先刪全部 Detail 再刪 Basis；Oracle 無 FK，不要假定 DB cascade。Detail delete 為實體刪除。
- [ ] Production API/schema 完成後更新規格與交接、提交並 push main，供公司端 pull 整合。公司端尚未接 YMES PostgreSQL；未執行 build/test/browser。
## 最新公司端交接：OP105 作業站群組資料（2026-11-18）

- [ ] Pull 最新 main；閱讀 docs/modules/OP/作業站群組資料.md、docs/DATABASE_CONNECTION.md 的 OP105 段落、OP101–OP104 規格，以及 database/reference/mestest_op105_group_basis_source_ddl.sql 與 mestest_op105_group_basis_create.sql。
- [ ] 先核對 YMES live schema/migrations 的 tblopgroupbasis、tblopgroupdetail。Oracle 原始欄位、PK/NULL/default 已直接查證。database/reference/mestest_first_phase_create_tables.sql 已校正新庫預設值；CREATE TABLE IF NOT EXISTS 不會更新既有表。若 live schema 缺 DEFAULT 0，依現有 migration 慣例只補必要 forward migration，不重建表、不覆蓋資料。
- [ ] 實作 FunctionNo=OP GROUP BASIS 登入/API 權限。Vue OperationGroupMaster.vue Production 路徑：GET /api/operation-groups?opGroupNo=&psNo=、GET /{opGroupNo}/members、POST/PUT/DELETE 群組、POST/PUT/DELETE 群組成員；路徑與 DTO 見功能規格。
- [ ] 實作 GET /api/operation-groups/lookups/production-segments，重用既有 PS lookup；另實作/映射 GET /api/operation-groups/lookups/operations?psNo=&issueState=2，只回 IssueState=2 的已核准 OP。PSNo='*' 時不限制區段。不要建重複作業站或生產區段表。
- [ ] 主檔驗證：OPGroupNo 必填、大寫、最多 20；OPGroupName 必填、最多 50；PSNo 必填、最多 50；OPGroupOrder 0–999999 整數；Description 最多 255。編輯以 DataStamp CAS，衝突回 409；Oracle DataStamp nullable + DEFAULT 0，舊值為 NULL 時須用 null-safe CAS 條件，不能把 NULL 靜默當成 0。Creator/CreateDate/Reviser/ReviseDate 由 API principal/server 寫入。
- [ ] 成員驗證：複合 PK (OPGroupNo, OPNo)；OPRoleFlag 僅 0/1/2；WeightRate 必填且 0–100、最多兩位小數；新成員必須是此群組區段中的已核准 OP；修改只能變更角色/權重並採 DataStamp CAS；DataStamp nullable + DEFAULT 0，舊值為 NULL 時須用 null-safe CAS。audit 不信任 body。
- [ ] 主檔刪除必須在單一 DB transaction 內先刪 TBLOPGROUPDETAIL 再刪 TBLOPGROUPBASIS。成員刪除為實體刪除。不得加 Oracle 未定義的 FK/index；依 YMES 的 schema extension 習慣處理參照完整性。
- [ ] Check 是 WinForms 清單端即時檢核，不需 API 寫入：同一群組 Entry 最多 1、Exit 最多 1、WeightRate 合計 100；不要求 Entry/Exit 各至少一筆。不要讓合計規則阻止使用者逐筆編輯中間狀態的明細。
- [ ] OP Basis 刪除會以 TBLOPGROUPDETAIL 引用阻擋；確認 OP104 API 保持此保護。
- [ ] 完成 API/schema 後更新規格、migration/API handoff，提交並 push GitHub main。公司端尚未連 YMES PostgreSQL，未執行 build/test/browser 驗收；API/schema 完成後通知公司端 pull 整合。

## 最新公司端交接：OP103 作業站類別資料（2026-11-18）

- [ ] Pull 最新 main；閱讀 docs/modules/OP/作業站類別資料.md、docs/DATABASE_CONNECTION.md OP103 段落與 WinForms frmOPType/Def、wsOP、clsOpBasis 規則摘要。
- [ ] 先查 YMES PostgreSQL live schema/migrations 的 YMES.tbloptype、tblopbasis 與 Property 表。原生 MES Oracle DDL 在 database/reference/mestest_op103_optype_source_ddl.sql；空表 CREATE 對照在 database/reference/mestest_op103_optype_create.sql。CREATE 只是參考；只對實際缺表建立 forward migration，保留既有 YMES 資料/擴充欄，不重建 tblopbasis、Property 或 Issue/Job 共用表。
- [ ] API：登入保護 GET /api/operation-types?issueState=-1&opType=、POST、PUT /{opType}、DELETE /{opType}、POST /{opType}/approve。Vue OperationTypeMaster.vue 已固定以上路徑/body；如需改路由，前後端與此 spec 一起更新。
- [ ] 新增驗證 Oracle 欄位長度（OPType 20、Description 255）、Trim/大寫 OPType、PK 唯一；另檢查 TBLOPBASIS.OPNO 大小寫不敏感衝突，因舊 Core 把 OPType/OPNo 視為同一 Property namespace。
- [ ] 修改只允許 IssueState=0，僅更新 Description；DATASTAMP 在 Oracle 可 NULL、預設 0，確認現有 YMES 型別/live NULL 語義後採 CAS 並回 409；Creator/日期、Reviser/日期與狀態不信任前端，由 API 管理。
- [ ] Delete 0/-1 硬刪、2 改 -1、1 禁止。舊 clsOpBasis.DelOPType 先刪 TBLOPPROPERTY 中相同 OPNo 屬性再刪類別；確認 YMES 的共享屬性資料讀寫策略、OPType/OPBasis 碰撞與實際 FK/引用，使用單一 transaction，不要在 schema reference 臆造 FK。
- [ ] Approve 只允許 0，IssueNo=OP TYPE；共用 Issue Job/Detail 不存在才 direct Active(2)，有流程則 Pending(1)、通過 2、退回 0，第一關通知由共用簽核服務處理。不要在 API/前端自行猜狀態或重建 Issue 表。
- [ ] Property WinForms 呼叫 OP_OPProperty 並以 OPType 當 OPNo。先核對 OP BASIS 共用 Property API/表，不要為 OP103 重複建 Property table。完成 API/schema 後提交並 push；公司端 DEV mock 不會寫入正式 DB。
- [ ] OP103 本回合僅新增 Oracle source DDL、PG CREATE-only 參考、Vue DEV UI、規格及 handoff；未連 YMES PG、未實作 API/migration，未執行 build/test/browser 驗收。
## 最新公司端 handoff：QC409 OCAP異常單處置調整（2026-11-18）

- [ ] Pull 最新 main，閱讀 docs/modules/QC/OCAP異常單處置調整.md、QC408 OCAP流程規格與本檔下方 QC408 handoff、docs/DATABASE_CONNECTION.md QC409 段落。
- [ ] Schema 核對：三張專用表 DDL 在 database/reference/mestest_qc409_wip_ocap_source_ddl.sql，PG CREATE-only 參考在 database/reference/mestest_qc409_wip_ocap_create.sql。先比對 YMES live schema/migrations；只補缺的 forward migration。不要重建或覆蓋共用 WIP 表。
- [ ] 11 張 WIP/ERF/通知依賴的 MESTEST source DDL/index 在 database/reference/mestest_qc409_wip_disposition_dependencies_source_ddl.sql。逐張比對 YMES 現有 WIP/ENT/USR schema 和 API；表已存在時重用既有 mapping，不另建同義表。若有必要 mapping 缺表，先由來源 DDL 設計適配 migration，保留舊 schema/資料。
- [ ] 完成 /api/qc/ocap-dispositions 查詢及 route-options、POST .../{erfNo}/{holdItemNo}/adjust；授權 FunctionNo=OCAP DISPOSITION ADJUST / FunctionKey=QC409。
- [ ] 這不是只寫三張 OCAP history/state 表的 CRUD。依規格復刻 wsWIP.Exe_ERF_Disposition → clsLot.UpdOCAPAndERF_Disposition：ERF history/status、Lot Hold/LotStamp、WIP LotLog/GoodBin、OCAP current/group state、DispOrder、批次 ERF 分支、使用者定義 hook 及通知。
- [ ] Finish 必須在 transaction 中重新計算同 ERF 的剩餘 Hold Item：最後一項採 DispType=2/Final；仍有其他項目則 DispType=0 但本筆 OCAPStatus=11。避免同時操作導致錯誤結案；系統 ERF 必須驗證新鮮 LotStamp，衝突回 409。
- [ ] Change Group 只接受 server 從 OCAP graph/version/relation 驗證的可達節點；不可接受任意 GroupNo/NodeId/LinkName。附件和 mail 使用 YMES 現有 extension/outbox；確認不重複呼叫舊 side effect。
- [ ] 完成後更新 migration/API 規格與 TODO，push GitHub main。公司端 pull 後以 Vue DEV UI 整合驗收；公司端尚未做 build、測試或瀏覽器驗收。

## 最新公司端 handoff：QC408 OCAP基本資料（2026-11-18）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/QC/OCAP基本資料.md`、`docs/DATABASE_CONNECTION.md` QC408 段落，以及 Oracle source DDL / PostgreSQL CREATE 對照。
- [ ] 比對 YMES live schema 與 migrations：`tblqcocapbasis`、`tblqcocapnodebasis`、`tblqcocapnoderelation`。只為缺表補 forward migration，維持來源 PK、NULL/default 和 `OCAPLINKNAME` PK 隱含 NOT NULL；不新增 Oracle 未定義的 FK/index、不重建既有資料。
- [ ] 原始 Oracle DDL 在 `database/reference/mestest_qc408_ocap_source_ddl.sql`；PG 空表 CREATE 參考在 `database/reference/mestest_qc408_ocap_create.sql`。公司端已用 PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀取 DDL；不要在 Oracle 執行 CREATE。
- [ ] 先確認 `OCAPXMLSTRING` 相容策略：WinForms 呼叫二進位 `iMESXMLFlow.dll` 的 `FlowToXML/XMLToFlow`，目前舊源碼庫沒有 serializer source。決定反編譯/相容轉換，或明確採 YMES 自有格式；不可把 Vue nodes/links JSON 直接寫成舊 AddFlow XML 並宣稱可相容 MES。
- [ ] 實作登入/`OCAP BASIS`/QC408 權限保護 API：GET 清單及已簽核 HoldDispGroup lookup、POST 新增、PUT 說明、POST copy、PUT flow、POST approve、DELETE。細節以功能規格的 API 表為準，SQL 參數化，audit 和時間由 server 管理。
- [ ] Flow 儲存/複製需同交易更新主 CLOB、NodeBasis、NodeRelation；保持 NodeID 和 relation 端點一致。實作 DataStamp CAS；舊 DataStamp NULL 要定義明確處理。流程狀態及刪除：未簽核 0 與停用 -1 硬刪三表；已核准 2 軟停用為 -1 並清 CurVersion；簽核中 1 禁刪；核准 0→2 並同 OCAPNo 只留一個 CurVersion=1。
- [ ] 補 `FunctionNo=OCAP BASIS`、`FunctionKey=QC408` 授權；驗證 OCAP No/Version 組合唯一、版本長度 5、No 長度 50、Description 長度 255、節點和 relation 主鍵、GroupNo 已簽核、DataStamp 衝突回 409。
- [ ] 完成 API/schema 後推到 GitHub，通知公司端 pull。不要將 DEV localStorage 假資料灌入資料庫。

## 已完成家用端：QC503 檢測設備連線程式（2026-11-18）

- [x] 核對已由 migration 0027 建立的 Driver 表，未重建資料表。登入保護 API 已部署；共用無狀態查找保留全狀態，functions 僅回來源三個允許名稱。
- [x] CRUD/核准採精確 nullable DataStamp CAS、明確版本必要欄位、server audit、狀態 0 編輯、2→-1 停用、0/-1 硬刪與引用保護；共用流程限制見模組文件。
- [x] 正式 app-browser 已驗證新增/套用/修改/複製、查找相容、核准取消/確定、已核准唯讀、停用再硬刪、引用刪除 409、NULL 版本寫入/舊版本衝突、四狀態查詢與 Close。測試 Driver/類別均清空。
- [x] 邏輯/API/部署與驗證詳見 `docs/modules/QC/檢測設備連線程式.md`。Legacy 三個函式目前無有效解析實作，此功能管理設定名稱，不宣稱可驅動實體儀器。

## 家用端進度：QC501/QC502 檢測儀器（2026-11-18）

- [x] QC501–QC503 六張共用表 live schema audit 確認缺表；先備份並驗證 `/opt/ymes/backups/ymes_before_0027_qc501_20261118.dump`，再套用 migration `0027_qc501_qc502_inspection_machines.sql`，授予 `ymes_app` 表級 CRUD。
- [x] 實作並部署 QC501/QC502 登入保護 API、參數化 SQL、DataStamp/IssueState CAS、audit、欄位檢查、類別/Driver lookup、刪除引用檢查；Release build 0 warning/0 error，API readiness=200，未登入 API=401。
- [x] Production app-browser 已驗證 QC501 新增/套用/修改、複製 UserDefine/Driver lookup、核准取消不改資料後確定轉 2，以及被儀器引用的類別刪除回 409 且保留資料。
- [x] QC502 新增/套用/修改、類別 A RS232→類別 B UserDefine 更換、無類別複製/Driver lookup、核准轉 2 與刪除儀器 B 均經 app-browser 驗證；舊 DataStamp 在 DB 改成 NULL 後保存回 409，重查 NULL 後保存成功。
- [x] 精確 nullable DataStamp CAS、交易內鎖定權威類別/Driver、Apply 使用 server DTO 與新增轉修改模式已實作。.NET 9 Release build 0 warning/0 error；頁內確認框已取代 `window.confirm`。最終部署後 app-browser 確認 ProblemDetails 顯示清楚中文 detail，不顯示 JSON。
- [x] 本輪與先前測試儀器/類別均已清理；暫存 Driver 以交易清理，遠端精確 fixture 計數為 0。
- [x] 收尾驗證通過：QC501 狀態 1 編輯欄位/保存停用、-1 與 2 類別刪除成功；QC502 狀態 0 刪除先取消保留再確定刪除，狀態 2 刪除成功。兩頁四狀態篩選、Close 回空白首頁及登出/Demo 登入均通過；API/Web healthy、readiness=200。
- [x] 本次家用端變更已隨 `340db5f` 同步 GitHub main，保留公司端 `7125143` 與 QC503 UI 提交 `b572f3b`；已讀新版待辦，下一步為 QC503 家用端 API。

## 最新公司端交接：QC501 檢測儀器類別（2026-11-18；家用端已接手）

- [x] 家用端已完成 live schema audit、備份、0027 migration 與 QC501 API；細節見 `docs/modules/QC/檢測儀器類別.md`。主鍵 InspMachineType 單欄，IssueState/DataStamp nullable，ChNo 長度 3。
- [x] app-browser 已驗證新增/套用/修改、複製/Driver lookup、核准取消/確定、引用刪除防護、狀態 1 唯讀、-1/2 成功刪除、四狀態/Close 與最終錯誤文字。共用 Issue/Job 表不存在時核准轉 ACTIVE，若表出現則 API fail closed；Issue Control 尚未接入。
- [ ] 公司端 pull 家用端同步後，確認 Vue DTO/API contract 與正式 route；不要把 DEV mock 資料送至正式 DB。
- [ ] 公司端已提交 QC503 UI（`b572f3b`）；家用端 merge 後讀規格並接手 API，沿用 0027 六表與 CREATE/source DDL。

## 前次公司端交接：QC502 檢測儀器基本資料（2026-11-18）

- [x] 家用端已建立 QC502 GET/POST/PUT/DELETE/approve API，沿用 0027 六表 migration 與 QC501 class/Driver lookup；規則見 `docs/modules/QC/檢測儀器基本資料.md`。
- [x] app-browser 已驗證新增/套用/修改、跨通訊型別類別帶入、複製/Driver lookup、核准、取消/確定刪除、nullable DataStamp 409 與重查後保存、四狀態/Close、最終錯誤文字及 Demo 登入；本輪 fixture 已清空。
- [ ] 公司端 pull 家用端同步並確認正式 API/DTO；QC503 UI 已提交，下一項由家用端接手 API，沿用 QC501 已查 DDL。

## 最新公司端 handoff：QC305 產品規格設定（2026-11-17）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/QC/產品規格設定.md`、`docs/DATABASE_CONNECTION.md`。FunctionNo=`PRDQCITEM`、FunctionKey=`QC305`；Vue DEV 頁 `/YMES/QC/ProductSpec` 位於品質資料 → 計量規格設定 → 產品規格設定。
- [ ] 核對 YMES PostgreSQL live schema/migrations 與 QC302 API。Chart Basis/Detail/DetailLog 使用 migration 0024；產品 Basis Oracle DDL 參照 `mestest_qc218_tblprdproductbasis_source_ddl.sql`，PRDQCITEM/Variable/Factor 參照 QC205，Group 參照 QC212。QC305 沒有專屬資料表，不要新增重複 CREATE；`TBLPRDTYPE` 先查 live schema，只有確認 YMES lookup 依賴缺漏才請公司端取得 Oracle DDL。
- [ ] 建立登入保護 QC305 API：`GET /api/qc/product-spec/product-types`、`GET /api/qc/product-spec/products?productType&productNoPrefix`、`GET /{productNo}/qc-items`、`GET /{productNo}/chart-details`、`POST /api/qc/product-spec/batch-update`。依既有授權方式檢查 PRDQCITEM/QC305；若已存在等效 API，沿用並更新 Vue/spec。
- [ ] 查詢忠實採舊 `LoadProductBasisJoinPRDQC`：產品 `IssueState=2`，ProductType 精確、ProductNo 前綴，舊 `QC_Count=1`；產品 QC Item/Chart API 需讀 `TBLPRDQCITEM`、`TBLQCITEMFORVARIABLES`、`TBLQCITEMFACTOR` 及 Group 主/明細。只有恰好一個 FactorSpec 且 FactorNo=`PRODUCT` 的變數 QC Item 建 Detail；保留 GroupNo。ChartType/SPCID、X-Rm SPCID 0/5 映射、規格必填/排序和 MEMO 規則見功能規格。
- [ ] `batch-update` 接受 `{productNos,details:[{qcItemNo,groupNo,spcId,us,cs,ls,ucl,cl,lcl}],memo}`，逐產品/QCItem transaction 重查 ACTIVE 與直接/Group 綁定、FactorSpec 和 SampleSize。Basis 依 `(QCItemNo,Product)` 定位；新建才產生 serial，SampleSize 取 QC Item、Product 因子寫 `factorvalues JSONB`（並按 QC302 核對 physical `product` 欄相容性）、IssueState=0；既有 Basis 沿用 serial/state。交易式替換 Detail、追加 DetailLog 界限快照；MEMO 進 audit/log。回傳逐項 updated/skipped/failed 結果，失敗需 rollback。
- [ ] 舊 Core 的產品綁定和 chart 查詢只用 ProductNo，沒有 ProductVersion/OPNo 條件；API 應在規格中保留此相容行為及版本/多 OP 歧義，不要自行切換 key。對同一產品/QCItem 去重，避免不同 GroupNo 對同一 Basis 重複覆寫。
- [ ] 公司端本次未執行 build、測試或瀏覽器驗收；QC305 沒有新增表，沒有額外 CREATE SQL。本 handoff 之外，QC303、QC304 API/schema 工作仍依各自段落追蹤。

## 已完成家用端 handoff：QC303 品管項目規格（2026-11-18）

- [x] YMES live schema 原先缺 Basis/Detail；新增並套用 `0026_qc303_spec_basis.sql`。套用前備份 `/opt/ymes/backups/ymes_before_0026_qc303_20261118.dump` 已通過 `pg_restore --list`；只建 QC303 兩表及 `ymes_app` CRUD 權限，不重建共用 QC Item/Factor/Parameter/Issue/Job/QCSN。
- [x] 完成登入保護 API（QC Item/Factor、List/Detail/Options、CRUD、Approve/Disapprove、Copy2）、FactorSpec 白名單、JSONB/參數化 SQL、交易、重複檢查、DataStamp 與服務端 audit。依使用者指示暫不做角色／FunctionKey ACL。
- [x] .NET 9 Release build 0 warnings/0 errors；正式 API/Web 已部署。正式 menu 路由更新後只重建 `ymes-web`；容器 healthy，API readiness=200、未登入 QC303 API=401、Web route=200。App-browser 驗證三層選單、正式頁、四個狀態篩選與 Close。
- [ ] Live 計量 QC Item 清單為空，新增/修改/刪除/Copy/簽核/Detail 等依賴業務列的流程尚無對象可做端到端驗收。`tblsysmesparameter`、Issue/Job、共用 QCSN 序號服務亦不存在；現階段 serial 使用服務端 35 字元 GUID fallback。待共用資料、參數與簽核資源可用後補驗；詳見 `docs/modules/QC/品管項目規格.md`。

## 下一個公司端 handoff：QC304 物料規格設定（2026-11-17）

- [ ] 讀 `docs/modules/QC/物料規格設定.md`。FunctionNo=`MTLQCITEM`、FunctionKey=`QC304`；Vue DEV 頁 `/YMES/QC/MaterialSpec` 位於品質資料 → 計量規格設定 → 物料規格設定。
- [ ] QC304 沒有專屬新表；先核對 YMES live schema/migrations。Chart Basis/Detail/DetailLog 已在 QC302 migration 0024；物料/QC Item/QC Group 使用既有 tables。Oracle/PG CREATE 參照沿用 `mestest_qc302_spc_qc_chart_source_ddl.sql`、`mestest_qc302_spc_qc_chart_create.sql`、MTL references、`mestest_qc_item_attributes_create.sql`、`mestest_qc212_item_group_create.sql`。不新增重複 schema；若 live schema 真的缺 group detail 或其他依賴，先以其既有 reference 做必要 forward migration。
- [ ] 重用現有 `GET /api/materials/lookups/options` 供 MaterialType lookup。新增/沿用登入保護 QC304 API：`GET /api/qc/material-spec/materials?materialType&materialNoPrefix`、`GET /{materialNo}/qc-items`、`GET /{materialNo}/chart-details`、`POST /api/qc/material-spec/batch-update`；要求 QC304 FunctionKey，路由有變更時同步 Vue/spec。
- [ ] 查詢限 Material IssueState=2，MaterialNo prefix；維持原 `QC_Count=1` 結果條件。物料的計量 QC Item 可由 direct binding/group 展開，但 Detail 只由 FactorSpec 恰為一個且 FactorNo=MATERIAL 的 QC Item 產生；QCItem ChartType=-1 不產 Detail。舊 Save 還會重查 direct `TBLMTLQCITEM`，未 direct 綁定的 group child 會被略過，API 必須明確回報每筆 Material/QCItem 的更新/略過結果。
- [ ] SPCID：ChartType=0→0/1/2，=1→0/1/3，=2→1/4/5；X Chart SPCID=5 在既有 Chart Basis/Detail 存為 0，讀回時轉回 5。CheckBox 僅篩 Grid 顯示，Save 仍送全部明細。US/CS/LS/UCL/CL/LCL 驗數值與 US≥UCL≥CL≥LCL≥LS；SPCID0 按 SpecLineType 驗 US/LS 必填。CS/Tolerance Edit 算 CS±Tolerance；貼上只處理明確使用者資料。
- [ ] `batch-update` 對每個 Material/QCItem transaction 中重查物料、直接綁定、FactorSpec 與現有 Chart Basis。Basis 不存在時以 Chart serial service 新增，SampleSize 取 QC Item、IssueState=0、Material 因子寫入 `factorvalues JSONB`（依現有 schema 同步 physical material 欄若需要）；存在時沿用 serial/IssueState，不重建 Basis。刪除該 serial 的舊 Detail、寫入完整新 Detail 並追加 DetailLog 界限快照。MEMO 必填；舊 Core 對既有 Basis 未保存 Memo/Revision，YMES 應將原因記入操作 audit，不要自動改其 IssueState。
- [ ] 回傳 `{updatedCount,skippedCount,failedCount,results:[{materialNo,qcItemNo,status,message}]}` 給 Vue；逐項顯示直接綁定缺失的略過原因。真正資料庫失敗須在 transaction rollback，不能留下部分 Detail/DetailLog 並回報整批成功。
- [ ] 保持跨多物料結果可見：來源一個更新 helper 接收整個 Material 清單與 Detail 集合；transaction 失敗不可假報整批成功。QC304 沒有新 Oracle DDL 或 CREATE SQL；公司端沿用先前唯讀取得的 reference，本回合未讀業務列、未執行 Oracle DDL，連線資訊未寫入 Git。

## 最新公司端 handoff：QC301 管制圖內容（2026-11-17）

- [ ] 2026-12-03 靜態檢查：QC301 Approve 將既有 chart 的 `PlanNo` 交 `ValidatePlan`，後者先 Trim 再交共用抽樣計畫 lookup；若資料庫同時含空白有別的原鍵，存在驗證到不同計畫的風險。此情境尚未重現、未修復，既有回歸不代表已涵蓋。需釐清原鍵與歧義、缺父、nullable CAS、回滾及並行鎖序；本次隔離測試準備被自動安全審查中止，未提供更具體的動作原因，未重試或繞過。詳 [QC301 模組](docs/modules/QC/管制圖內容.md)。

- [x] `git fetch origin` 後 `main` 與 `origin/main` 同為 `d763983`；已讀 `docs/modules/QC/管制圖內容.md`、`docs/DATABASE_CONNECTION.md` 與本節。FunctionNo=`QC CHART BASIS`、FunctionKey=`QC301`；Vue DEV 頁 `/YMES/QC/ChartBasis` 位於品質資料 → 計量規格設定 → 管制圖內容。
- [x] 以家用端 PPK/SSH 查 YMES PostgreSQL live schema/migrations：QC Chart Basis/Detail/DetailLog/Rule 四表已由 0024 建立；QC301 Sampling Parameter 表缺少，已建立 forward migration `0025_qc301_chart_sampling_parameter.sql` 並套用。套用前完整備份 `/opt/ymes/backups/ymes_before_0025_qc301_20261117.dump` 通過 `pg_restore --list`，`ymes_app` 具 SELECT/INSERT/UPDATE/DELETE。QC Item/Factor live table 已存在；`TBLQCITEMRULE`、`TBLQCRULEBASIS`、`TBLQCSAMPLINGPLAN`、`TBLQCSAMPLINGPARAMETER`、量測日誌及 Issue/Job 共用表尚未建立，不在本 migration 重建。
- [x] 實作登入保護的 QC301 API 路由與 DTO：`GET /api/qc/chart-bases/qc-items`、清單/Detail/Rule 查詢、basis 新增修改刪除、Approve/Disapprove、Rule replacement、Copy2 及 Sampling Plan lookups。Dynamic FactorNo 使用 FactorOnline 白名單與 JSONB；共用表未建立時回 503，不略過預設規則、抽樣參數或量測紀錄檢查。API 全域要求登入；FunctionKey/角色 ACL 依使用者先前指示暫緩。Rule 編輯回傳新 DataStamp 並更新前端快取。
- [x] DTO/transaction/CAS、FactorOnline 白名單、JSONB duplicate、數值/SpecLineType/SampleSize/ChartType 驗證及伺服器稽核欄位已實作。新增需要 `TBLQCITEMRULE` 與已核准 Rule 表；PlanNo 功能需要抽樣計畫主/參數表。相依表尚未建立時寫入端點會回 503，未寫半套資料。
- [ ] Issue/Job 共用流程尚未有 YMES table/API reference。現況只有確認 Issue/Job table 均不存在時才允許直接 ACTIVE 並記 DetailLog；若部署後出現任一 Issue/Job table，Approve/Disapprove 會 503 停止，須先接上共用簽核服務。尚未建立 durable QC 操作 audit table，現階段 API 記錄至服務 log。
- [x] Delete 狀態規則、DataStamp、同交易刪 chart 子表已實作；硬刪需 `TBLSPCVARDETAILLOG` 查量測使用。該共用表目前缺少，硬刪會 503 停止，不會把「表不存在」當成「沒有使用資料」。
- [x] CopyType 3/0/2、FactorSpec/ChartType 一致性、UNFROZEN 副本及 Basis/Detail/Rule/Parameter 複製已實作。Rule replacement 限 FactorSerial/SPCID、核准 RuleNo、Action 0–3，並更新 Reviser/DataStamp。
- [x] 2026-11-17 .NET 9 Release build 0 warning/0 error；遠端 `ymes-api`、`ymes-web` Docker build 成功並已部署，兩容器 healthy，`/YMES/API/health/ready`=200、QC301 Web route=200、未登入 QC301 API=401。app-browser 已登入檢視 `/YMES/QC/ChartBasis`，頁面載入正常，UNFROZEN/PENDING/ACTIVE/UNUSED 篩選可切換；live QC Item 清單為空，新增/修改/核准等按鈕無可用資料，CRUD 操作無法端到端驗證。API/前端已提交於 `3fd0a03`，merge 公司端 QC303 提交 `e6c5a29` 後以 `eb9a73a` 推送 GitHub `main`；QC303 為下一個家用端 handoff。

## 最新公司端 handoff：QC302 匯入管制圖內容（2026-11-17）

- [x] 以家用端 PPK/SSH 核對 YMES schema；QC302 四張圖表表原先都不存在，QC Item Variables/Factor 已存在。Rule、Sampling Plan 共用資料表也尚未複製，沒有在 QC302 migration 中重建共用表。
- [x] 新增並套用 `database/migrations/0024_qc302_chart_data_import.sql`；套用前建立並以 `pg_restore --list` 驗證 `/opt/ymes/backups/ymes_before_0024_qc302_20261117.dump`。核對四張表共 68 欄及 `ymes_app` CRUD 權限；migration 只建結構，未新增業務資料。
- [x] 完成登入保護 API：`POST /api/qc/chart-data-import/preview`（`.xls/.xlsx` 第一工作表、第 1 列標頭、第 2 列跳過、第 3 列起、空白列終止）、`POST /import`（全列匯入、無 Check）及 `GET /template`。因角色/功能權限依使用者決定暫緩，API 目前要求登入，不做 FunctionKey ACL。
- [x] Preview 回 `{columns,rows}`；Import 回列級 `rowNo/qcItemNo/succeeded/execute/factorSerial`，每列獨立交易。已實作核准 QC Item/線上 Factor 白名單、JSONB、SpecLineType/TUS/TLS、數值/排序/Y 軸、RuleNo/Action 核准檢查、重複組合、basis、五種 detail、detail history、rule 複製/替換；Creator/CreateDate/FactorSerial 由伺服器管理，所有資料欄參數化。
- [ ] 可匯入 QC302 的基本規則仍受 YMES 尚缺共用 `TBLQCITEMRULE`、`TBLQCRULEBASIS` 阻擋；新管制圖必須複製預設規則，API 會對該列回 503，不會略過。若輸入 PlanNo，因 `TBLQCSAMPLINGPLAN` 尚未複製也會回 503。待相關共用 QC schema 任務另行建立後再驗證匯入。
- [ ] `GET /template` 目前以 503 明確回報尚未移轉 `FunctionNo=IMPORT QC CHART DATA` 的正式範本；未用 DEV 假檔冒充。待取得／移轉 MES 範本儲存區與 `QCChart_Template.xls/.xlsx` 後接上下載。
- [x] 本機 `dotnet build src/YMes.Api/YMes.Api.csproj --no-restore` 成功（0 warning/0 error）；遠端 Docker API image build 成功，`ymes-api` healthy、`/YMES/API/health/ready`=200；未登入呼叫 QC302 端點回 401。app-browser 的認證狀態已失效並被導回登入頁，本回合未操作登入畫面。
- [x] 已 `git fetch origin`；`origin/main` 最新為 `0b0f434`，已包含於家用端，沒有更新 commit。將只提交本 QC302 API/schema/docs 與 QC302 待辦段落，然後以一般 fast-forward push 同步 `main`，不 force push。Oracle source DDL 由公司端唯讀取得，沒有讀業務列或執行 Oracle DDL，連線 IP/帳密/SID 未輸出。

## 前一項公司端 handoff：QC215 計數品管項目匯入（2026-11-17）

- [x] 公司端已完成 WinForms／Service／Core 來源核對、Vue DEV 頁、規格與 Oracle DDL references；家用端依來源完成 YMES schema 核對、登入保護 Preview／Check／逐列 Import API 與 migration 0092，沒有要求或執行 FunctionKey/RBAC。
- [x] Check 與 Import 每列重驗規則及引用，逐列獨立交易回報；Creator/CreateDate 由伺服器產生。Factor 只用核准 Parameter 白名單，覆寫會守住 SPC/WIP/Material/OP/Product/一般與 PMI Group 等引用，不執行動態 DDL。
- [x] .NET 9 Release API 已部署；正式 app-browser 頁面、無效 Excel Preview／Check、欄位錯誤、單列勾選及全選／取消全選已驗證。無效列的 Save 確認視窗在提交前取消，沒有寫入正式業務資料。
- [ ] 尚缺原生 MES `AttributesQCItem_Template.xls/.xlsx`。官方 Template endpoint 暫回 503；取得原始範本及安全有效 lookup fixture 後，再驗下載與正向 Save／覆寫。公司端交付要求詳 `todolist_officepc.md` QC215 區段。

## 前一項公司端 handoff：QC214 計量品管項目匯入（2026-11-17）

- [ ] Pull 最新 `main`，先讀 `docs/modules/QC/計量品管項目匯入.md`、`docs/DATABASE_CONNECTION.md` 與本節。FunctionNo=`IMPORT QCITEM VARIABLES`、FunctionKey=`QC214`；Vue DEV 頁 `/YMES/QC/VariableItemImport` 已掛在品質資料 → 品管設定。
- [ ] QC214 是匯入既有計量品管資料的功能，沒有專屬新資料表、沒有 QC214 專用 CREATE SQL。先查 YMES PostgreSQL live schema/migrations；主表沿用 `database/reference/mestest_mtl_qc_item_tables_source_ddl.sql` / `mestest_mtl_qc_item_tables_create.sql`，依賴表參考 `mestest_qc205_variable_dependencies_source_ddl.sql`、`mestest_qc210_variable_measurement_log_delete_create.sql`、`mestest_qc_item_attributes_create.sql` 及 QC205/QC201 的共用 CREATE SQL。只為實際缺少結構新增 forward migration，不複製重建 QC205 共用表。
- [ ] 實作登入保護並要求 FunctionKey QC214 的 API：`POST /api/qc/variable-item-import/preview`（multipart `.xls/.xlsx` 第一工作表；相容 WinForms 第 1 列欄名、第 2 列範例跳過、第 3 列起資料）、`POST /check`（OnlyCheck、不寫入）、`POST /import`（Save）及 `GET /template`。Production Vue 現在依此契約呼叫；如採既有 controller 路徑，需同步修改 Vue/spec。
- [ ] `/preview` 回 `{rows:[{recognizedColumns...}]}`；Check/Import 每列回 `{rows:[{rowNo,qcItemNo,succeeded,result,execute}]}`。前端只送所勾選且未鎖定資料列；結果需能依 `rowNo` 對回。以每列獨立交易、逐列回報，允許部分成功；不要只看 legacy Service 的整體 success。
- [ ] 依 QC214 規格實作驗證：QCItemNo/Name、LotIsVaild、PlanNo、SampleSize、SpecLineType、ComponentCollect、CalType、ChartType/X-Rm 關係、Min/Max、LimitLotNum、MClass、Roundoff_Num、已核准 Class 1 Factor 集合及 FactorOnline/FactorSpec 子集合、核准 OP/Inline/Offline 與 FAI/IPQC/PQC。舊 Core 的 ComponentCollect/LotIsVaild 限制已註解；不要自行阻擋。
- [ ] Save 覆寫既有 QCItem 前交易內重查：無 Spec/Chart/量測資料、無 WIP 使用，無 Material/MaterialType/OP/Product/一般 Group/PMI Group 綁定。舊 Core 會清除主檔與多張子表再重建；列出的清除範圍要用 YMES 正規化關聯表和參數化 SQL 重現。Factor 欄不准由客戶端輸入觸發 `ALTER TABLE`；只有白名單核准 Factor 可套用，動態量測資料沿用 YMES 結構化儲存設計。確認 transaction 可回滾所有主/子資料寫入。
- [ ] Creator/CreateDate 雖是舊匯入欄位，API 必須忽略檔案提供的稽核資料，改用登入身份與伺服器時間。限制工作簿大小/列數/欄數，不執行公式、不採信用戶端檔案路徑；範本沿用 FunctionNo=`IMPORT QCITEM VARIABLES` 的既有 template storage。
- [ ] Oracle DDL references 已由公司端 PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀取得，本次沿用 QC205/QC210/QC201 結構參照，不需要再問公司端索取 IP/帳密/SID，也沒有新增 Oracle 查詢或業務列讀取。後續 QC302 直接查得 MESTEST chart 主表為 `TBLSPCQCCHARTBASIS`；比對 YMES live schema 時依正式 PostgreSQL/API 物件名稱處理，不可因 Oracle 有表就推定 YMES 已建立。
- [ ] 家用端完成 schema 比對、API、權限與 template 後 commit/push；公司端 pull 對接。公司端本段未執行 build、測試或瀏覽器驗收。

## 前一項公司端 handoff：QC218 計數品管項目產品原因對應設定（2026-11-17）
- [x] QC218 本地 Vue 加入多目前版本拒絕、產品操作重驗、非同步身分／預覽與開窗目標保護；最終 be976 固定版局部型檢、獨立複審與合成 app-browser 操作見 [QC218 模組](docs/modules/QC/計數品管項目產品原因對應設定.md)。不同 SHA 的延遲 401／手輸重複等測試分開記錄；未接正式 API/DB，server 仍須於授權交易中重驗目標與唯一性。
- [x] 已完成品管項目、原因、產品三個受 gate 保護的真 MVC/Npgsql lookup 切片，54 項合成 HTTP 與新版 29 項隔離 PG 測試、API build 和獨立複審通過；正式 gate/source 未接線、mapping API 尚缺，前端已拒絕多目前版本歧義，正式 server 交易重驗仍待完成，詳 [QC218 模組](docs/modules/QC/計數品管項目產品原因對應設定.md)。
- [x] 0176 已於遠端 YMES 建立 `tblqcitemprdreasonmap`，後檢及獨立 catalog／ACL 核對通過；為保持 QC215 匯入相容授予 app 表級 DELETE 與 qcitemno 欄級 SELECT。備份及共享角色權限影響見 [QC218 模組](docs/modules/QC/計數品管項目產品原因對應設定.md)；未做正式 QC215 匯入 DML，QC218 API 尚待完成。
- [x] 家用端建立 [review-only 建表／QC215 相依測試](tests/isolated/qc218-create-review/README.md)：正式部署 DLL 的 QC215 確有可選表刪除分支；本機真 MVC／隔離 PG 證實空表無權或僅 DELETE 時匯入失敗並回滾，測試角色加 DELETE 與欄級 SELECT(qcitemno) 後成功。該 review-only 候選 SQL 無條件拒絕執行；後續正式建表與授權結果見上一項。

- [x] 以 PPK／SSH 唯讀核對 QC218：產品 mapping 在全 schema 缺同名／別名；全域 mapping 六欄及 PK `(qcitemno,reasonno)` 所核型別長度／NULL／default 與來源 DDL 對應，app 有 SELECT；三張 lookup 存在且 app 可讀。未讀業務列或改遠端；BYTE／CHAR 及完整 dictionary 待公司補證，詳 QC218 模組。

- [ ] Pull 最新 `main`，先讀 `docs/modules/QC/計數品管項目產品原因對應設定.md`、`docs/DATABASE_CONNECTION.md` 與本節。FunctionNo=`QCITEM PRD REASON MAP`、FunctionKey=`QC218`；Vue DEV 頁 `/YMES/QC/ItemProductReasonMap` 已完成並掛到品質資料 → 品管設定。
- [ ] 用 YMES PostgreSQL 管理連線查 live schema / migrations。Oracle 原始 DDL：`database/reference/mestest_qc218_tblqcitemprdreasonmap_source_ddl.sql`、`mestest_qc218_tblqcitemreasonmap_source_ddl.sql`；兩張 mapping 表的空結構參考：`database/reference/mestest_qc218_item_product_reason_map_create.sql`。只比對/建立缺少的 mapping 結構；`TBLQCITEMFORATTRIBUTES`、`TBLQCREASONBASIS`、`TBLPRDPRODUCTBASIS` 是共用表，另外三份 Oracle DDL 只供欄位核對，禁止重建或覆寫。
- [ ] 建立登入保護並要求 QC218 FunctionKey 的 API：`GET /api/qc/item-product-reasons/qc-items?issueState=2&qcItemNo=`、`GET /api/qc/item-product-reasons?qcItemNo=&allData=true`、`GET /{qcItemNo}/products`（distinct 已對應 ProductNo）、`GET /reasons?issueState=2`、`GET /products?issueState=2&currentVersion=1&search=`、`GET /{qcItemNo}/{productNo}/reasons`、`PUT /{qcItemNo}/{productNo}`、`POST /import/preview`、`POST /import`、`GET /template`；細節依 QC218 規格，路徑若需配合既有 API 慣例請同步更新文件和 Vue。
- [ ] Main QC Item 只讀已核准計數項目，QCItemNo `%keyword%` 模糊查詢；全量映射需 Join `TBLQCREASONBASIS` 回 ReasonName/Type/Level，再按 ProductNo 分組。ProductNo 查詢空白=全部、`*`=只看共用、其他值=模糊篩選；產品 `...` 查該 QC Item 已有映射的 distinct ProductNo。
- [ ] ReasonType 0=Scrap、1=Defect；候選原因只取 IssueState=2，並依 ReasonType/ReasonLevel 篩選。Product 必須 IssueState=2 且 CurVersion=1，只有字面值 `*` 免查產品並代表全域映射。來源 WinForms 編輯器似乎把 `*` 當產品代碼驗證而可能無法儲存；API/UI 必須修正此 defect，將 `*` 寫 `TBLQCITEMREASONMAP`，其他產品寫 `TBLQCITEMPRDREASONMAP`。
- [ ] `PUT` 以 `{ reasonNos: string[] }` 原子整組取代目標 QCItemNo/ProductNo；空陣列清空。先重驗核准 QC Item/Reason/產品目前版本及授權；不得跨產品寫入。對原有關聯保留 Creator/CreateDate，新增關聯以登入身份/伺服器時間建立，Reviser/ReviseDate 由 API 產生。全程參數化並正確處理 unique key race。
- [ ] Import `.xlsx/.xls` 只讀第一工作表，欄位順序 QCItemNo、ProductNo、ReasonNo，需驗證每列必填；必須包含最後一列（舊程式有 off-by-one bug，勿照抄）。Preview 後逐列獨立驗證/交易/回報結果，允許部分成功與取消。拒絕重複三欄鍵、已存在映射、未核准 QC Item/Reason、非核准目前版本產品；`*` 不查產品。不要接受上傳檔或前端的 Creator。
- [ ] 範本沿用 FunctionNo=`QCITEM PRD REASON MAP` 的既有 template storage。新增 migration/API/權限/範本後 commit/push；公司端 pull 再接 Production API。公司端尚未執行 build、測試或瀏覽器驗收。

## 最新公司端 handoff：QC217 設備品檢管理設定（2026-11-17）

- [x] Pull 並 merge 公司端最新 `main` 至 `0b0f434`，讀完 `docs/modules/QC/設備品檢管理設定.md`、`docs/DATABASE_CONNECTION.md` 與本節；FunctionNo=`QC INSPECTION`、FunctionKey=`QC217`。公司端 Vue 頁已掛 `/YMES/QC/Inspection`，EQP `/YMES/Equipment/Inspection` 維持獨立。
- [x] 以家用端 PPK/SSH 查 YMES live schema：兩張 QC217 表原先都不存在；設備、作業站、設備狀態、計數/計量項目與計量群組主檔已存在。原始 DDL 與 CREATE 參考已比對，沒有覆蓋既有表。
- [x] 新增及套用 `database/migrations/0023_qc217_equipment_inspection.sql`。套用前的 `/opt/ymes/backups/ymes_before_0023_qc217_20261117.dump` 已通過 `pg_restore --list`；套用後核對兩張表欄位、複合 PK 與 `ymes_app` CRUD grants。
- [x] 建立登入保護 API：`GET /api/qc/inspections`、`GET /options`、`GET /{opNo}/{equipmentNo}/{inspType}/details`、POST、PUT、DELETE 及 `/approval`。主檔/共用明細原子交易、查找重驗、參數化 SQL、DataStamp CAS 及 audit 已實作；API 使用目前產品決策的登入保護，FunctionKey ACL 尚未建立。
- [x] API 已部署至 Production `/YMES/API`，容器 healthy，`/health/ready` 回 200；Web 已重新建置並部署至 `/YMES`。app-browser 經正式三層選單可開啟 QC217，Options 載入、空清單查詢和新增表單開關正常。現場 options 缺 MES ValueList、通知群組及 QCItemType=3 群組目錄，API 以 `missingReferences` 回報、不使用假資料；目前資料庫也沒有 QC217 主檔/可用 QC Item 資料。
- [x] Options 回傳已核准 OP、設備與設備類型、設備狀態及目前三種已存在 QCItemType 的可選項目/ LotIsValid；`missingReferences` 列出尚未複製的 ValueList、通知群組與 QCItemType=3 主檔。OP `*` 表示全部作業站。Server 重新驗證已存在的設備/OP/狀態及 QC Item，禁止未核准或 LotIsValid=0 的項目；所有 SQL 參數化。
- [x] Add/Edit/Delete/Approval API 已實作並部署：主檔/明細原子交易、狀態限制、共用明細鍵、DataStamp CAS、登入身份與伺服器稽核；API 以正確完整複合鍵更新，不沿用舊 callback 的 InspWeek 條件錯誤。未在正式資料庫新增測試業務資料；寫入路徑尚未透過瀏覽器實際送出。
- [x] Delete 規則依來源實作：狀態 0/-1 硬刪、2 改 -1、1 拒絕；硬刪依 legacy 共用鍵清除明細，UI 操作需留意同 OP/設備/檢查類型其他排程共用的細項。
- [x] 核准 API 已依 live YMES 結構處理：沒有 Issue Job/Detail 表時沿用 legacy 直接 0→2；若簽核結構存在但共用簽核尚未接入，回 503 且不改狀態。
- [x] QC217 API/migration、路由與必要 Vue build 修正已於 `2730c7f` commit，與公司端 `43079d6` merge 成 `0b0f434` 並 push `main`；公司端可 pull 後以 Production API 對接。公司端 UI 實際 CRUD 瀏覽器驗收待資料來源補齊。

## 最新公司端 handoff：QC216 計量品管項目群組_減項（2026-11-17）

- [ ] 先讀 `docs/modules/QC/計量品管項目群組_減項.md`、`docs/DATABASE_CONNECTION.md` 與本節；FunctionNo=`QCITEM_G_PMI`、FunctionKey=`QC216`。公司端 Vue 頁已掛在 `/YMES/QC/PmiItemGroup`，Production API 尚未建立。
- [ ] 用家用端 PostgreSQL 管理連線比對 YMES live schema、migration 與現有 QC API。 Oracle source DDL 在 `database/reference/mestest_qc216_*_source_ddl.sql`，空結構 CREATE 參考在 `database/reference/mestest_qc216_variable_item_group_pmi_create.sql`。只對實際缺漏新增 forward migration；三張 SPC map、TBLWIPTEMP_QCITEM 與共享 QC/OP/MTL/PRD 表先確認已存在及欄位/索引，不可重建或覆寫。
- [ ] 新增 `QC216` 登入授權 API：`GET/POST /api/qc/pmi-item-groups`、`GET/PUT/DELETE /{groupNo}`、`POST /{groupNo}/approval`、`GET/PUT /{groupNo}/details`、`GET/POST /{groupNo}/deductions`、`PUT/DELETE /{groupNo}/deductions/{serial}`、`GET /options/factors`。DTO 和資料限制依 QC216 規格；Audit 由伺服器登入身份產生。
- [ ] 編輯需重現共用 `ExeIssueControl`：IssueState=0 欄位可編輯；1 唯讀；2/-1 依 `wsSYS.LoadIssueControlForm` 針對 `frmPMI_QCItemGroupDef` 的設定逐欄授權，缺少設定時全唯讀。Vue 讀 `GET /{groupNo}/edit-policy`，PUT 端仍在伺服器重驗欄位。
- [ ] 群組新增後 IssueState=0。Add/Edit 檢查 GroupNo 與 Attribute/Variable QC Item、一般 QC 群組及 PMI 群組互斥（來源大小寫無關）；Define UI 的 ComponentCollect、FormName、WebURL、Error/NoticeReportName、QCClass、CursorMode 等隱藏欄位在修改時必須保留。PlanNo 只可選同 ComponentCollect 且 IssueState=2 的計畫。
- [ ] 明細完整替換必須交易處理：只接受已核准計量 QC Item、ComponentCollect 相同、QCItemNo 不重複；保存 ShowOrder、DeductionItem，至少保留一筆非減項。核准前每個目標群組均須至少有一筆 detail。簽核 Issue Job=`QCITEM_G_PMI`；無 Job 直接到 2，有 Job 先到 1，核准 2、退回 0。
- [ ] 刪除依舊系統規則：IssueState=0/-1 硬刪、2 改 -1、1 拒絕；先查 TBLWIPTEMP_QCITEM 在線引用，再同 transaction 清 PMI 主/明細及 Core 實際清理的共用 QC Item Parameter、OP/MTL/PRD/SPC 關聯；只有任何一般/PMI 群組都不再引用時才清孤兒 Calculate Script。WinForms Core 沒有刪 `TBLQCGROUPDEDUCTIONBASIS_PMI`；為維持相容，API 預設保留這些 orphan rows，規格記為 legacy 缺陷。核對各關聯表實際 QCType 與鍵後實作，逐筆回報批次結果。
- [ ] `TBLQCGROUPDEDUCTIONBASIS_PMI` 的 Oracle 動態要因欄位在 PostgreSQL 用 `factorvalues JSONB`；只允許 API 依啟用的 FactorOnline 白名單收鍵，不可把用戶輸入串成 SQL 欄位。保留 `*` 萬用條件，factor value 依 Oracle VARCHAR2(61) 限制；NormalTimes/DeductionTimes 1–99、CurPass 0–999、CurStatus 0/1/2、重複因子組合檢查與 DataStamp CAS 均由 API 執行。序號沿用 YMES serial 服務。
- [ ] 共用子功能 Parameter 使用 QCItemType=4，PlanNo 有值時傳遞已核准 PlanType；Op 使用 QCType=4，GET 已核准作業站候選清單及該群組目前的關聯/FAI-IPQC-PQC 設定，PUT 以 transaction 完整替換。只允許已核准群組修改；LotIsValid=0 禁止 InLine；每筆 InLine 至少要有一種 FAI/IPQC/PQC。共享 API 仍需要求 QC216 授權。
- [ ] migration、API、選項及 API 文件完成後 commit/push；公司端再 pull 並對接。公司端沒有連 YMES PostgreSQL，也沒有執行 build、test 或瀏覽器驗收。

## QC213 計數品管項目群組（家用端完成 2026-11-27）

- [x] 閱讀 QC213 Form/Service/Core、公司端 handoff、來源 DDL、QC212 API 與 YMES PostgreSQL schema。FunctionNo=`QCITEM_G_A_ORDER`、FunctionKey=`QC213`；登入驗證已接通。依目前專案決定，角色/FunctionKey API 授權未啟用。
- [x] 正式 schema 中 `tblqcitemattgrouporderbasis` 欄位與原生來源一致，且已有 WIP、Attribute/Variable QC Item、一般/PMI 群組、Parameter、OP 等共用表；只為缺少的 Attribute detail、OP group detail、product QC relation 建立 migration `0090_qc213_attribute_item_group.sql`。沒有重建共用表或複製 MES 業務資料。
- [x] API 已完成主檔 list/create/edit/copy/delete/approve、明細完整替換與排序、QCType=3 operation lookup/write。驗證 group/item/一般群組/PMI 群組撞號、issue state、DataStamp、已核准 Attribute Item/OP；所有寫入採參數化交易。硬刪檢查 WIP QCType=3 使用狀態，再清理 QCType=3 關聯。
- [x] YMES 沒有 Issue/Job 表；依來源「找不到簽核 Job 時直接核准」設定為 IssueState=2。若未來出現任一標準 Issue/Job 表，API 會以 503 阻止未接簽核的核准操作。
- [x] 套用 migration 前建立完整備份 `/opt/ymes/backups/ymes-before-qc213-0090-20261127.dump`，`pg_restore --list` 驗證成功。`ymes_app` 有主/明細 CRUD、OP Group/PRD 只給 DELETE；WIP guard 維持 SELECT。
- [x] .NET 9 Release build/publish 成功；僅有 NuGet vulnerability feed 無法連線的 NU1900 警告，沒有執行自動化測試。部署 `ymes-api:current` 並保留 `ymes-api:before-qc213-a2-20261127`；API ready=200、匿名 QC213 endpoint=401，Web/master Web 未更新。
- [x] app-browser Demo 登入並重載正式 `/YMES/QC/AttributeItemGroup`：清單、GroupNo 查詢、四種狀態篩選、空白新增必填檢核正常；無資料時修改/刪除/複製/核准/Op/Add QC 停用。正式群組、明細、Attribute Item、OP、WIP 和 PMI 群組均 0 筆，未新增測試業務資料。
- [ ] 待 YMES 有已核准 Attribute Item/OP 和安全測試群組後，補做新增/修改/複製/明細排序/作業站/核准/停用/硬刪資料往返驗收；目前不可用正式假資料替代。
- [x] 更新模組文件、Migration/DATABASE_CONNECTION 記錄、Module index 與本待辦；完成後 fast-forward push GitHub，push 後重新 fetch 並檢查新家用待辦。

## QC212 計量品管項目_群組（家用端 2026-11-27）

- [x] 閱讀 Oracle source DDL、公司端交接與既有 API/資料庫結構；以家用端 SSH 核對 YMES PostgreSQL。既有主檔、明細、共用 Parameter/OP 與 lookup 表均保留，沒有複製 MES 業務資料。
- [x] 套用 `database/migrations/0089_qc212_variable_item_group.sql`，建立缺少的空白腳本、Memo、WIP guard、Wafer plan 四表並授予最小權限。套用前備份為 `/opt/ymes/backups/ymes-before-qc212-0089-20261127.dump`；詳見 `docs/DATABASE_CONNECTION.md`。
- [x] 完成登入保護的 QC212 群組 CRUD、明細/排序/Copy、核准/刪除、Parameter、OP、計算腳本、Memo 與 lookups API；建立 QC301 Wafer 計畫查詢支援。SQL 使用參數化、狀態與 DataStamp 檢查、交易更新。
- [x] Release build/publish 成功；只部署 `ymes-api`，健康檢查正常，保留 `ymes-api:before-qc212-20261127-a1` 回復映像。Web 與其他服務沒有重建。
- [x] app-browser Demo 登入後檢查正式 QC212 頁、清單 API、查詢、空白新增必填驗證及未選資料的修改/複製/刪除/核准防護；正式主檔與依賴 lookup 目前均 0 筆，未寫入正式業務資料。驗收細節見 `docs/modules/QC/計量品管項目_群組.md`。
- [x] Memo 硬刪採 YMES 交易一致性清理；Copy 只複製明細，不複製計算腳本。live YMES 無 Issue/Job 表，未凍結且有明細的群組直接核准為 2；此行為及限制已記錄。
- [ ] 公司端 pull 後確認原生 `SpecType`、WinSPC Form、QC Class lookup 語意，並視來源證據更新 UI/API 文件。
- [ ] 有核准的群組與 lookup 資料後，在正式站以安全測試資料驗證新增/修改/刪除/核准/明細/Parameter/OP/Script/Memo 往返；目前正式資料為空，未建立測試列。
- [ ] 專案開始使用角色/FunctionKey 授權時，將 `QC212` 接入共用 API 權限檢查。現階段依使用者決策只做登入保護。

## 家用端 QC214 目前接手

- [x] 讀完 QC214 模組規格及 QC205/QC210/QC201 依賴；正式 YMES schema 只讀比對完成，沒有 QC214 專屬新表，所需主檔、子表、Plan、Factor、OP、WIP、Material、Product、Group、Spec、Chart、量測引用表皆已存在。
- [x] `ymes_app` 權限查核完成：計量主檔原先只有 SELECT；Product Item 與 QC Item Operation Group Detail 缺 SELECT；PMI group basis 已有 SELECT。新增 migration 0091 僅補主檔 INSERT/DELETE 與兩個引用查詢 SELECT，不授予多餘寫權限；主檔 `UPDATE(qcitemno)` 欄位權限原已存在，供 `FOR UPDATE` 使用。
- [x] 新增登入保護 `/api/qc/variable-item-import` Preview／Check／逐列 Import／官方範本端點。支援 `.xls/.xlsx` 5 MiB、1000 列、128 欄限制；每列獨立交易與回報、忽略客戶端 Creator/CreateDate/Grid 狀態、只用核准 Factor metadata、覆寫先檢查引用，沒有動態 DDL；.NET 9 Release build 成功。
- [x] 建立完整資料庫備份後套用 migration 0091，記錄備份及 SQL checksum，回讀最小權限。
- [x] API-only candidate 部署 QC214，保留 `ymes-api:before-qc214-variable-item-import-20261127-a1` rollback；主機空間約 595 MB（99%），未全域 prune 或刪除 image/cache，只更新 `ymes-api`。
- [x] 用正式 app-browser Demo 登入確認 QC214 頁、合成檔 Preview／Check 與錯誤回應；範本 API 回預期 503。正式無足夠核准 Plan／Class1 Parameter／OP／QC Item，未寫入測試資料；正向 Import／覆寫留待來源資料可安全驗收時處理。舊 tab 27 焦點逾時，重新開新 tab 28 恢復頁面與登入。
- [x] 更新模組、索引、資料庫與瀏覽器恢復紀錄；commit `5268fc8` fast-forward 到 GitHub `main`，push 後 fetch 確認沒有公司端新提交。
- [x] 官方 `VariablesQCItem_Template.xls/.xlsx` 尚未移轉，已列入公司端待辦；收到原始檔前 `/template` 安全回 503，不產生自製範本。

## 家用端完成：QC215 計數品管項目匯入 API（2026-11-27）

- [x] 讀取 QC215/QC201/QC205/QC213 規格、公司 handoff、資料庫維護紀錄及現有逐列匯入 API。依來源 DDL 唯讀比對 YMES schema，僅新增缺少的覆寫保護量測表 `tblspcattbasislog`；migration 0092 的完整備份、checksum 與最小 SELECT 權限已記錄於 `docs/DATABASE_CONNECTION.md`。
- [x] 完成登入保護 Preview／Check／逐列 Import／Template API；每列獨立交易重驗引用，Factor 白名單、群組守門及稽核由伺服器處理，沒有動態 DDL。API-only 部署 `.NET 9` image `sha256:cdf93472be184b0c78e1891c85904453696b833dc780a6d837b0694de44e79bc`；readiness 200、只更新 `ymes-api`，保留 QC214 rollback image。
- [x] 正式 app-browser Demo 確認 QC215 頁、合成 Excel Preview／Check 錯誤與全選／取消全選。無效列未寫入；Save 確認視窗在提交前取消。正式資料沒有安全 fixture，未造正式 QC Item。
- [ ] 原生 `AttributesQCItem_Template.xls/.xlsx` 尚未由公司端提供；正式 `/template` 明確回 503，不以自製範本替代。待原始範本移轉後驗證下載，再取得安全有效 fixture 補驗正向 Save／覆寫。詳細要求列在 `todolist_officepc.md` 的 QC215 handoff。
- [x] 更新 QC215 模組 MD、功能索引、DB 記錄及公司交接；同步 GitHub 時一併整合當時最新 main 的 RT413／RT414／RT415／OE 變更，正常快轉、不 force，之後檢查下一個家用端項目並接續。

## 前一公司端 handoff：QC211 二次檢驗抽樣計畫（2026-11-17）

- [x] 2026-12-02 以 PPK／SSH 唯讀核查 PostgreSQL 全 schema，`TBLQCSAMPLINGFOR2NDINSP` 未找到；repo 已有 Oracle table／獨立四欄 unique index DDL，未見逐欄 BYTE／CHAR、charset 或完整 trigger dictionary。詳 QC211 模組。
- [ ] QC211 文字長度語意／charset 及 trigger 證據已列公司待辦；補齊前不據未標語意的 VARCHAR2 猜正式結構。

- [ ] 讀取 docs/modules/QC/二次檢驗抽樣計畫.md、docs/DATABASE_CONNECTION.md 與 QC211 公司端紀錄；FunctionNo 為 SAMPLINGFOR2NDINSP，FunctionKey 為 QC211。
- [ ] 比對 YMES live PostgreSQL schema 與 migrations。主表來源為 TBLQCSAMPLINGFOR2NDINSP；Oracle source DDL 與 PostgreSQL schema-only Create 參考分別在 database/reference/mestest_qc211_second_inspection_sampling_source_ddl.sql、mestest_qc211_second_inspection_sampling_create.sql。Oracle 沒有 PK constraint，只有唯一索引 U_TBLQCSAMPLINGFOR2NDINSP_01，鍵序為 QCITEMNO、QCITEMTYPE、OPNO、OLDSAMPLEPLAN；沒有 FK。只為確認缺少的結構新增 forward migration，不覆寫 YMES 資料。
- [ ] 實作登入保護且使用 QC211 FunctionKey 的 list、Add、Edit、Delete API。Update/Delete 的資源鍵為 (qcItemType, qcItemNo, opNo, oldSamplePlan)；新增時檢查唯一鍵及 OP/QC Item/抽樣計畫關聯。Update 只允許變更 NewSamplePlan，使用交易與 DataStamp concurrency，並正確更新 Reviser/ReviseDate。
- [ ] 提供作業站、IssueState=2 的計量型 QC Item（依 OP 過濾並回傳 ComponentCollect）、一般抽樣計畫、Wafer 抽樣計畫 lookup；沿用 YMES 既有 OP/QC/Plan 資源，不建立重複 lookup table。
- [ ] 核對舊來源不一致：wsQC Edit 呼叫帶 DataStamp/Reviser/ReviseDate，但 clsQCBasis Edit 簽章只接受五個業務欄位且只更新 NewSamplePlan。API 需採明確的 YMES 稽核/並行更新規則並回填規格。
- [ ] 完成 schema/API 文件與 migration 後 commit/push；公司端再 pull 並對接驗收。公司端未連 YMES PostgreSQL，也未執行 build、測試或瀏覽器驗收。

> 目的：家裡電腦負責 YMES 的資料庫、migration、API 與遠端部署；公司電腦負責 Vue UI。兩邊共用 GitHub `souaix/YMES`，開工前先 pull，完成後提交並 push。

> **本次接手身分：家用電腦。** MES 原生來源是公司端唯讀查詢的 Oracle MESTEST；本端要復刻的是 YMES PostgreSQL，透過桌面 PPK/SSH 核對、建表、migration、開發 API 與部署。`database/reference/*_create.sql` 是由原生 MES DDL 轉換的 PostgreSQL 建表結構，只能用於 YMES 復刻資料庫，不在 Oracle 執行，也不含 MES 業務資料。公司電腦只做 UI 並呼叫 `/YMES/API`，不能連 YMES PostgreSQL、SSH 或上版。不要因 API 應用帳號權限不足而把工作角色改成交由公司電腦；由家用端 SSH 使用資料庫管理權限完成。

## 家用電腦現在接手

### QC201 計數品管項目（公司端 2026-11-17 交接）

- [ ] 2026-12-03 `SaveParameters` 已存 `PlanNo` 的精確鍵窄修已於真 QC201 repository／disposable PG 的合成資料驗證，含未核准原鍵 422 且資料／stamp 不變、核准原鍵成功、大小寫歧義與 legacy 子列；55323 假身分 QA 頁另由 app-browser 驗兩組結果。獨立靜態複審通過，候選尚未部署；其他 QC201 路徑及 QC212／214／215／301／302 的正規化、跨 writer 併發與 ACL 尚未解，詳 [QC201 模組](docs/modules/QC/計數品管項目.md)及 `tests/isolated/qc103-shared-key-pg/README.md`。
- [ ] 2026-12-03 本機補十個寫入 action 的 NameIdentifier fail-closed；真 MVC／合成認證與記憶體 repository 54 項檢查通過，讀取和只讀 CopyPreview／Simulation 既有處理保留。app-browser 合成測試中缺身分／只有名稱新增均 401 且替身無寫入，合法 QA-A 新增 200 且 actor 正確，只有名稱查詢 200。此版尚未部署，未驗真 cookie、正式 ACL／資料庫或 workflow；完整限制與先前正式 GUI／部署結果分列於 [QC201 模組](docs/modules/QC/計數品管項目.md)。

- [x] 閱讀 `docs/modules/QC/計數品管項目.md`、公司端 QC201 區段及 `docs/DATABASE_CONNECTION.md`；確認 Vue route/menu 使用 FunctionNo `QCITEM_A`、API 權限使用 FunctionKey `QC201`。本專案目前沒有 user-function ACL 對照，依使用者「角色/權限先不管」決策，端點沿用登入保護。
- [x] 比對 YMES live PostgreSQL schema 與 migrations：主表 `tblqcitemforattributes` 已存在且有 YMES 擴充欄位；四張直接子表 `tblqcitemparameter`、`tblqcitemfactor`、`tblqcitemreasonmap`、`tblqcsampleplanchange` 原本缺少。2026-11-17 建立並套用 `0021_qc201_attribute_qc_item.sql`，套用前備份已驗證；只建四張子表並補本 API 所需 CRUD 權限，未 drop/recreate 或複製 Oracle 業務資料。
- [x] 已逐項閱讀 `mestest_qc_item_attributes_source_ddl.sql`；其餘刪除依賴表不批次建立，對既有 YMES 關聯只用固定表名做引用檢查，直接子表清理放在交易內。
- [ ] 實作 FunctionKey QC201 保護的 API，契約詳見規格：主清單 GET、主檔 POST/PUT/DELETE、Copy POST、Approve POST；options、已核准 Reason lookup、ReasonType ValueList、Parameter/Factor/Reason/Operations/SamplePlanChange GET/PUT、Operation choices GET 及 Simulation POST。DTO 欄位大小寫/日期/nullable 請和 Vue `QcAttributeQcItemMaster.vue` 對齊。
- [ ] API 必須重做 WinForms/Core 驗證：Add/Edit/Copy 的欄位限制、Issue Control、DataStamp concurrency、複製關聯交易、Approve 僅未簽核且至少有 Factor/Reason、Delete 的 0/-1 實刪/2→-1/1 拒絕及 WIP/MTL/MTL Type/OP/PRD/QC Group/SPC 引用檢查。刪除與子表清理必須交易化，按多選逐筆處理時保留前端首錯停止的結果語義。
- [ ] Options 從 YMES 真實抽樣計劃、計數判別法則、主分類與介面目錄取得；`showQcClass` 對 ZKT/KYT 開啟，`showLotValid`/`showComponentCollect` 依 SPK 模式設定。ReasonType 由 MES ValueList 的實際有效值及顯示字串提供，不能照搬 DEV 假資料。
- [x] `QC_ItemOp` API 已接上 Vue 路徑：GET assigned/choices、PUT full replacement；保留 OP/Inline/ExecuteOrder/檢驗時機/Reviser/ReviseDate，只允許 IssueState=2、LotIsValid=0 不可加 InLine、每筆 InLine 必須至少勾一個 FAI/IPQC/PQC。沿用 YMES 已有的 `tblopbasis`、`tblopqcitem`，不另建重複表。
- [ ] 2026-11-17 家用端本機已新增 QC201 Controller、主檔 CRUD/Copy/Approve、Parameter/Factor/Reason/Operation/SamplePlanChange GET/PUT；`dotnet build src/YMes.Api/YMes.Api.csproj -c Release --no-restore` 成功（0 warning/0 error）。尚未部署或 push。正式 options 仍缺 `tblqcsamplingplan`（QC103）、`tblqcattrulebasis`（QC107）、`tblqcmclassbasis`（QC401）資料來源；`TBLSYSVALUELIST` 在 YMES 不存在，ReasonType endpoint 先回 503；介面目錄未核實；Simulation 尚無可核實算法，先回 503，不回 DEV 假計算。
- [ ] 補齊 QC103/QC107/QC401 正式 lookup 資料/API、MES ValueList 對應來源與 Simulation 原生算法；補完後做 QC201 端到端驗證再部署。
- [ ] 完成後更新 migration/API 文件及本待辦，提交並 push；公司端 pull 後對照 QC201 Production 頁面及回應契約。

### QC112 品質原因產品指導書（公司端 2026-11-17 交接）
- [x] 家用端唯讀確認產品 `curversion` 是 numeric(1,0)，修正 QC112 原先使用 boolean 比較及讀取導致產品查詢失敗的程式；真 repository／隔離 PostgreSQL 14 項、API build 與靜態複審通過，詳 [模組](docs/modules/QC/品質原因產品指導書.md)。尚未部署或驗正式 API。

- [x] 2026-11-17 家用端 live audit：QC112 的 `tblsysfunction.functionkey` 與品質資料選單項目已存在；`tblprdproductbasis` 已存在，但來源 `tblqcreasonbasis` 與關聯 `tblqcreasonprdsopfile` 缺表。目錄中的五個 `FILESERVICE*`/`REASONPRDSOPFILEPATH` 參數均不存在於 YMES `tblsyselementbasis`；API 沒有 file-service code，容器只有 Data Protection volume，主機也未掛載 NFS/CIFS。使用者功能授權表未在目前 YMES schema 內盤點到。
- [x] 閱讀 QC112 規格、公司端 handoff 與資料庫連線紀錄；核對 `/YMES/QC/ReasonProductSOPFile` route、選單及 API 契約。遠端已存在 QC112 Function/Menu 項目，不需另建。
- [x] 檢查 YMES 使用者功能授權資料表；目前 schema 沒有 user-function 對照。本專案依使用者決策「角色/權限先不管」，使用既有登入保護，不新增角色模型，也不宣稱有 QC112 專屬 ACL。
- [x] 套用 `0020_qc112_reason_product_sop_file.sql`：僅建立缺少的 `tblqcreasonbasis`、`tblqcreasonprdsopfile`，沒有匯入 Oracle 業務資料、FK 或額外索引；`ymes_app` 僅獲原因 SELECT 與關聯表 SELECT/INSERT/DELETE。套用前已建立並驗證遠端備份 `ymes_before_0020_qc112_20261117.dump`。
- [x] 完成登入保護的 QC112 API：原因僅回 IssueState=2；產品僅回 IssueState=2/CurVersion=1，ProductNo 包含式搜尋、`*` 查全部；新增驗證原因/產品狀態與複合鍵；移除時檢查共用檔案引用並以 pending move 在 DB rollback 時補償。
- [x] 新增 YMES API 專用 Docker named volume `ymes-qc112-files`，容器掛載 `/data/qc112`；資料庫只存 `QC112/yyyy/MM/{guid}.{ext}` 邏輯路徑。上限 1 GiB、單檔 25 MiB，允許 JPG/JPEG/JPE/JFIF/PNG/BMP/PDF，並驗證內容簽章。未找到既有檔案服務或 NFS/CIFS，這是 YMES 新增的 API server-side 儲存方式。
- [x] 匯入支援第一張 XLS/XLSX/CSV 工作表、最多 1000 筆；產生四欄 XLSX 範本。`FilePath` 僅作顯示文字，API 不讀取該路徑；附件由使用者另外選取後依 FileName 上傳。
- [ ] 公司來源樹缺少舊 `QCItemRPDReasonSOPFileImporter`，因此無法確認其中未記錄的額外 business checker 條件；已實作可核實的核准狀態、產品版本、重複鍵及共用檔案刪除保護。若客戶驗收發現額外舊規則，再由公司端提供具體規則補齊。
- [x] `5a0109b` 已 push 到共用 `main` 並部署 YMES API；遠端 `/health/ready` 回 ready、未登入 QC112 endpoint 回 401，專用 volume `ymes-qc112-files` 已建立。只重建 `ymes-api`，`ymes-web` 與其他容器未重啟。
- [ ] 公司端 pull 最新 main 後驗收 Production route 與匯入/附件操作；舊 checker 額外規則仍待公司端提供具體依據。

### QC110 特殊主檔維護（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/QC/特殊主檔維護.md`、公司端 QC110 區段與 `docs/DATABASE_CONNECTION.md`，pull 後核對 Vue 頁面、選單及 API 契約。
- [ ] 核對 YMES 的 `TBLSYSMODULE`、`TBLSYSMENUITEM`、`TBLSYSFUNCTION` 及使用者功能授權是否已有 `SPECIALBASISMAINTAIN`（QC110）與「品質資料 → 基本資料」階層；僅補缺少的 YMES menu/function mapping，讓正式 API 菜單能顯示此功能。
- [ ] QC110 沿用 QC109 已交付的 `database/reference/mestest_qc_factor_maintain_source_ddl.sql` 與 `database/reference/mestest_qc_factor_maintain_create.sql`；先比對 YMES live schema/migrations 的 `tblsysmesparameter` 與 `fc_*` 表，只對實際缺少的 schema 增加 forward migration。不要重複建表、清除既有資料、匯入 Oracle 業務列或在 Oracle 執行 CREATE。
- [ ] 實作 FunctionKey `QC110` 保護的獨立 `GET /api/qc/special-basis-maintain/parameters`，只回傳 `IssueState=2`、`ParameterType=0`、`ParameterClass=0` 且 `TableName LIKE 'FC_%'` 的參數目錄；勿與 QC109 的 ParameterClass=1 混用。以 ParameterNo 查回伺服器設定，不接受 request 任意指定 table/column/condition。
- [ ] 實作 `GET /api/qc/special-basis-maintain/parameters/{parameterNo}/data`，依已授權 ParameterNo 查 YMES metadata，回傳動態欄位（name/type/length/nullable）與 Condition 範圍的資料列；TableName、FieldName、Condition 都須由服務端參數目錄解析並用 schema/table/column allowlist 驗證。
- [ ] 實作 `PUT /api/qc/special-basis-maintain/parameters/{parameterNo}/data`：伺服器端驗證 `^[A-Za-z][A-Za-z0-9_]*$` 欄名、metadata 欄位集合、型別、長度與 NOT NULL；單一 transaction 內刪除舊 Condition 範圍並插入完整 rows，空 rows 表示清除此範圍，失敗 rollback。沒有 DataStamp；避免併發整表覆寫。
- [ ] 實作 `POST /api/qc/special-basis-maintain/parameters/{parameterNo}/import-preview` 解析 WinForms 接受的 Excel 檔並只回 preview rows，不寫資料庫；CSV/Paste 由 Vue 先編輯 Grid，最後才按 Save。
- [ ] 舊 Condition 不可直接當任意 SQL 執行。若不能安全轉成固定 predicate，建立經審查的 server-side 對照並記錄 YMES 環境差異。所有 endpoint（含清單、資料、preview、更新）都需套登入與 QC110 功能授權。
- [ ] 完成 YMES schema/API/migration 文件後 push GitHub 並通知公司端 pull，以驗收 Production API。

### QC109 要因資料維護（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/QC/要因資料維護.md`、公司端 QC109 區段、`docs/DATABASE_CONNECTION.md`，並先 pull 取得 Vue DEV 頁與 API 規格。
- [ ] 對照 Oracle source DDL `database/reference/mestest_qc_factor_maintain_source_ddl.sql` 與 PostgreSQL CREATE 參考 `database/reference/mestest_qc_factor_maintain_create.sql`，核對 YMES live schema/migrations 的 `tblsysmesparameter`、`fc_posionlist`、`fc_qcformcallbackitemmap`、`fc_thickness`。只對缺少的表/欄位新增 forward migration，保留 YMES 擴充與資料，不 drop/recreate、不匯入 MES 業務列、不在 Oracle 執行 CREATE。
- [ ] 來源 NOT NULL/default：`tblsysmesparameter`: ParameterNo varchar(30) PK、ParameterName varchar(50)、IssueState numeric(1,0) DEFAULT 0、ParameterType numeric(1,0) DEFAULT 0、ParameterClass numeric(1,0)；TableName/FieldName varchar(50)、Condition varchar(50)、Description varchar(255)、FunctionName varchar(50)、ShowName varchar(50) DEFAULT 'N/A'、DataStamp numeric(11,0) DEFAULT 0、Creator/Reviser varchar(10)、CreateDate/ReviseDate timestamp。`fc_posionlist.posion_no varchar(50)` PK；`fc_qcformcallbackitemmap.fieldname varchar(30)` PK、QCItemNo varchar(50) NOT NULL、Description varchar(500) NULL；`fc_thickness.spec varchar(50)` PK。來源僅 PK unique index，沒有 FK/額外 index。資料庫欄位 NULL/default 依來源保留。
- [ ] 實作 FunctionKey `QC109` 保護的 `GET /api/qc/factor-maintain/parameters`，只列出已核准、ParameterType=0、ParameterClass=1、TableName LIKE `FC_%` 的 Table 參數，回傳 ParameterNo/Name/TableName；以 ParameterNo 伺服器端查回設定，不採用 request 直接指定 TableName/FieldName/Condition。
- [ ] 實作 `GET /api/qc/factor-maintain/parameters/{parameterNo}/data`：服務端驗證參數及允許的 YMES schema/table，依欄位 metadata 回傳 columns(name/type/length/nullable) 與資料 rows；套用目錄設定 Condition 並依 FieldName 排序。限制 table/column identifier 到 metadata allowlist，不可將使用者字串當 SQL identifier 或任意 where clause。
- [ ] 實作 `PUT /api/qc/factor-maintain/parameters/{parameterNo}/data`：接收整份 Grid rows；驗欄位集合、型別、長度與 NOT NULL，在單一 transaction 內刪除 Condition 範圍資料，再 parameterize insert 所有 rows；插入失敗 rollback；空 rows 表示清空該 Condition 範圍。確保不刪除條件以外的記錄。沒有 DataStamp；完整替換需避免併發覆寫，至少以資料庫 transaction/適當鎖處理。
- [ ] 實作 `POST /api/qc/factor-maintain/parameters/{parameterNo}/import-preview` 解析 WinForms `.xls` 範本（第一列欄名），只回 preview rows，不寫 DB；CSV 可由 Vue 本地解析。功能頁的 Import/Paste 都只修改前端 Grid，最後仍須按 Save。
- [ ] FunctionKey/登入權限套用於目錄、讀取、preview 與更新 endpoints。完成後更新 API/schema/migration 文件、本待辦並 push GitHub，通知公司端 pull。若舊 Condition 字串無法安全轉換，設計可稽核的伺服器端固定 predicate 對照並記錄環境差異；不得任意執行目錄中的 SQL。

### QC104 Wafer 抽樣計劃（公司端 2026-11-17 交接）

- [x] 修正保存後篩選不到新 PlanNo 時錯誤切換到其他資料、重查失敗與結果不明可能直接重送，以及舊 context 401 跳轉；隔離 app-browser 以假 API 驗 QA-PLAN 篩選後複製 QA-NEW 僅 POST、隱藏後關窗不送錯誤 PUT、既有計畫 PUT 後 GET 失敗、提交後斷線、409 與重查。單元件 vue-tsc 與獨立複審通過；舊 context 401 尚未 browser 動態注入，正式 API／DB 與 server 冪等尚未驗收。

- [x] 本機修復 `QcSamplingPlanWaferMaster.vue` 開啟修改／複製及 Apply 後對 reactive row 的 DataCloneError，以純量 row 快照保留獨立來源。隔離 app-browser 以 Production API 分流、記憶體假 API 驗證 QA-PLAN 修改與 12／13 連續兩次 Apply、複製 QA-COPY、新增 QA-NEW；單元件 vue-tsc 通過，5189 已停止回查。候選未部署，未連正式 API／資料庫，詳 [QC104 模組](docs/modules/QC/Wafer抽樣計劃.md)。

- [ ] 閱讀 `docs/modules/QC/Wafer抽樣計劃.md`、本檔 QC104 區段、公司端 QC104 區段與 `docs/DATABASE_CONNECTION.md`。
- [ ] 對照 Oracle source DDL `database/reference/mestest_qc_sampling_plan_wafer_source_ddl.sql`、PostgreSQL CREATE 參考 `database/reference/mestest_qc_sampling_plan_wafer_create.sql`，核對 YMES live schema/migrations。特別先查 `tblqcsamplingrange`：WinForms QC103/QC104 都以相同 PlanNo 表名讀寫，Oracle 沒有 FK/PK/index；核對 QC103 已建表/程式/API及其他既有使用，決定兼容的共用儲存策略，再新增必要 forward migration。不可 drop/recreate、清空既有資料或在 MES Oracle 執行 CREATE。
- [ ] 保留 `tblqcsamplingplan_wafer` nullable/default：PlanNo varchar(25) NOT NULL PK；SampleType numeric(1,0) NOT NULL；SampleRate numeric(3,0)、EveryNum/SamplePieceNum numeric(4,0)、SamplePointNum numeric(6,0) NOT NULL DEFAULT 0；Creator/Reviser varchar(10)、CreateDate/ReviseDate timestamp nullable；IssueState numeric(1,0) NOT NULL DEFAULT 0；FunctionName varchar(50)、AQLType varchar(25)、AQL varchar(10)、QCLevel varchar(6)、RejectQty numeric(4,0) nullable；DataStamp numeric(11,0) nullable DEFAULT 0。`tblqcsamplingarea_wafer` 以 (PlanNo,Area) PK，AreaType numeric(18,0) NOT NULL DEFAULT 0、AreaNo varchar(50) nullable DEFAULT '0'。來源三表都無 FK；range 表本身無 PK/index。
- [ ] 實作 FunctionKey `QC104` 保護的 GET/POST/PUT/DELETE `/api/qc/sampling-plans/wafer`，明細 GET `/{planNo}/details`、選項 GET `/aql-options`。List 回傳 audit/DataStamp；主檔、Range、Area aggregate 寫入同一 transaction。AQLType/QCLevel/AQL 選項依 `wsSYS.LoadMesParameterRef` 的 AQLType/QCLevel/AQLData 參數和 105E/GB2828 前綴篩選。
- [ ] 實作狀態規則：編輯限 0；0/-1 刪除主檔與明細，2 用 nullable DataStamp CAS 轉 -1，1 拒絕。Approve IssueNo `WAFER SAMPLING PLAN`：無 Job/Detail 時 0→2，有簽核流程時建立 Issue、轉 1、通知首簽核群組，核准 2/退回 0；狀態與 Reviser/ReviseDate/DataStamp 一併維護。
- [ ] 參數化 SQL；依規格更新 API/schema 文件與本待辦，完成後 push GitHub 並通知公司端 pull。UI 的 DEV AQL 選項是假資料；不得將 MES 業務資料匯入 YMES。


### QC105 品質原因子類別資料（公司端 2026-11-17 交接）

- [ ] 家用端 QC105 畫面候選 SHA `24c22f8c260b0ddeb39d937ced2994f717b1f16d5cff1ce1b581724fd9f124d8`：上下文與操作目標、初始化／併發查詢及 nullable ReasonType 保護已完成 40/40 真 Vue 合成測試和局部型檢；隔離假 API app-browser 已驗初始化延遲鎖查詢、QA-NULL 修改送 null、批次首筆後切身份停止並鎖定。尚未部署；正式 API／權限／nullable CAS／rowVersion、DB 與重整後防重仍待驗收，詳 [QC105 模組](docs/modules/QC/品質原因子類別資料.md)。
- [x] 2026-12-03：遠端 migration 0172 已建立 `"YMES".tblqcreasonsubtypebasis` 空表（10 欄、`reasonsubtype` 主鍵、`issuestate`／nullable `datastamp` 兩個 default 0），postcheck 通過、未授 `ymes_app` 表權限，四服務身分與狀態不變。備份 `/opt/ymes/backups/ymes-before-qc105-reason-subtype-0172-TT7tMS45.dump` SHA-256 `34f3af7a109313f811250df19c5de0954372d1036c6f8a9c3122f43b875355eb`；已完整解碼與核 hash，尚未還原演練。正式 API、Function／資料範圍授權與 ValueList 等依賴未完成，不可因建表視為可用；來源 BYTE/CHAR、charset、trigger 與同版仍待確認。

- [x] 本機修復 `QcReasonSubTypeMaster.vue` 修改／複製及 Apply 後對 reactive row 的 DataCloneError；建立欄位快照並獨立複製 `editableFields`。隔離 app-browser 以 Production API 分流、記憶體假 API 驗證 QA-SUB 修改與連續兩次 Apply、複製 QA-COPY、新增 QA-NEW；單元件 vue-tsc 通過，5188 已停止回查。候選未部署，未連正式 API／資料庫，詳 [QC105 模組](docs/modules/QC/品質原因子類別資料.md)。

- [ ] 閱讀 `docs/modules/QC/品質原因子類別資料.md`、公司端 QC105 區段與 `docs/DATABASE_CONNECTION.md`。
- [ ] 對照 `database/reference/mestest_qc_reason_subtype_basis_source_ddl.sql` 和 `database/reference/mestest_qc_reason_subtype_basis_create.sql`，核對 YMES live schema/migrations；保留 nullable/default。只有確認缺表或結構差異後建立 forward migration，不得 drop/recreate 或清除既有資料。
- [ ] 欄位依來源保留：`reasontype numeric(1,0) NULL`、`reasonsubtype varchar(50) NOT NULL PK`、`reasonsubtypename varchar(100) NULL`、`description varchar(255) NULL`、`creator/reviser varchar(10) NULL`、`createdate/revisedate timestamp NULL`、`issuestate numeric(1,0) NOT NULL DEFAULT 0`、`datastamp numeric(11,0) NULL DEFAULT 0`。只需 PK unique index；來源沒有 FK 或額外索引。WinForms 雖要求 ReasonSubTypeName 必填，Oracle 欄位本身允許 NULL。
- [ ] 實作 FunctionKey `QC105` 保護的 `GET /api/qc/reason-subtypes?searchFieldName=ReasonSubType&searchFieldValue=`，回傳所有狀態、ReasonType 顯示文字、audit/DataStamp 與依 Issue Control 設定計算的 `editableFields`；搜尋欄只接受 ReasonSubType。
- [ ] 實作 `GET /api/qc/reason-subtypes/reason-types`，依 MES ValueList 等價設定回傳 `{ value, label }`。來源 VB 註解中的代碼不完整且不同年代內容互相矛盾，不可當成正式選項；如 YMES 尚無此 lookup，先記錄設定來源與缺口再決定相容方式。
- [ ] 實作 POST/PUT/DELETE/approve：新增驗必填/長度/ValueList/主鍵唯一並建立狀態 0 audit；修改主鍵唯讀，狀態 1 拒絕，狀態 2/-1 僅允許 Issue Control 的 EditFlag 欄位；DataStamp nullable CAS，衝突回 409。刪除 0/-1 實體刪除、2→-1、1 拒絕。Approve Issue Job Map `ReasonSubType BASIS`，支援直接 0→2 或 Issue 流程 0→1→2/退回 0。
- [ ] 多筆刪除／核准逐筆執行、第一筆錯誤停止，保留已成功項目；使用參數化 SQL、登入者 audit、交易與權限檢查。更新 API/schema 文件及 migration 索引並 push GitHub；不得連 MES Oracle 或匯入 MES 業務資料。


### QC106 品質原因基本資料（公司端 2026-11-17 交接）

- [ ] 家用端 QC106 畫面候選 SHA `a477b20b2daaeb41caf0dfc2e4c4e6fc54cc1bbcea3b84947566e91f389a1cf9`：批次上下文切換、儲存目標、初始化／查詢與子類別舊回應保護已完成 39/39 真 Vue 合成測試及局部型檢；app-browser 在隔離假 API 驗初始化鎖、批次切身份、Apply 後原列消失及舊 lookup 401。尚未部署；正式 API／權限、UI rowVersion、DB 與完整整合驗收仍待處理，重整後防重須 server 持久化冪等／對帳。詳 [QC106 模組](docs/modules/QC/品質原因基本資料.md)。
- [ ] QC106 子類別選取需對齊契約：目前 Vue 要求 options 每列有相符的數字 `reasonType`，模組原建議 GET 只明載 `ReasonSubType`／`ReasonSubTypeName`；隔離假 API 有回此欄，不代表正式 API 相容。正式接線前核實來源，明定 UI／API 回傳並驗證可選取與跨類別拒絕，不改已驗 SHA 假稱完成。
- [x] QC106 實際 repo 候選另經 app-browser 的本機 loopback 測試頁及合成 PG 驗證：limited 僅見 VISIBLE、full 見 VISIBLE/HIDDEN、denied 403；limited 修改 VISIBLE 200、舊版本 409、修改隱藏 HIDDEN 404。policy 為測試替身，非正式 UI/API 或實際權限驗收；QA 叢集已核對 identity、停止並清除，5200/15510 無 listener。詳 [QC106 模組](docs/modules/QC/品質原因基本資料.md)。
- [x] 已將經獨立複審的 API 候選保存至 `src/YMes.Api/Quality/Qc106CandidateRepository.cs`，SHA-256 `97be6fe5491e60d197b6e2a05656c8f769ae406a6a57777a07a`；無 DI／controller 接線、無測試用假 policy，尚未部署。整個 API Release build 通過（0 警告、0 錯誤），專用隔離 PostgreSQL 合成資料測試 30/30，測試 SHA-256 `cf0a364fe992bb3f667170747470b5cb6ae7068b056941f866ea7cc595200b53`；叢集和測試資料已清理。真實資料範圍與跨 writer 協定、ValueList、簽核、刪除引用、UI rowVersion 與效能仍待實作驗證，不能視為正式 CRUD 完成；細節見 [QC106 模組](docs/modules/QC/品質原因基本資料.md)。
- [x] 2026-12-02 家用端唯讀 catalog：`YMES.tblqcreasonbasis` 12 欄、PK(reasonno)、僅 PK index；`ymes_app` 有 SELECT，無表級 INSERT／UPDATE／DELETE，`reasonno` 欄級 UPDATE=true。全 schema 未見 QC105 子類別表及 SYSVALUELIST；未改正式庫。QC105 原生 DDL／PG CREATE 已交，不重索。
- [ ] QC105／106 文字欄的 BYTE/CHAR 逐欄 metadata、SYSVALUELIST 同版 DDL／QC105/106 ReasonType provider、IssueControl／Job、刪除引用與 FunctionKey／資料 ACL 差異已列 [公司端 QC106 待辦](todolist_officepc.md)；完整實作前不可拿 DEV ValueList 或假簽核替代。
- [x] 本機修復 `QcReasonBasisMaster.vue` 修改／複製及 Apply 後對 reactive row 的 DataCloneError；複製欄位快照並獨立複製 `editableFields`。隔離 app-browser 以 Production API 分流、記憶體假 API 驗證 QA-RSN 修改與連續兩次 Apply、複製 QA-COPY、新增 QA-NEW；單元件 vue-tsc 通過，5187 已停止回查。候選尚未部署，未連正式 API／資料庫，詳 [QC106 模組](docs/modules/QC/品質原因基本資料.md)。

- [ ] 閱讀 `docs/modules/QC/品質原因基本資料.md`、公司端 QC106 區段及 `docs/DATABASE_CONNECTION.md`；先完成 QC104/QC105 前置交接，尤其 QC105 子類別 options API。
- [ ] 對照 Oracle source DDL `database/reference/mestest_qc_reason_basis_source_ddl.sql` 與 PostgreSQL CREATE 參考 `database/reference/mestest_qc_reason_basis_create.sql`，核對 YMES live schema/migrations；只有確認缺表/欄位時建立 forward migration，保留既有 YMES 擴充與資料，不可 drop/recreate，也不可在 MES Oracle 執行 CREATE。
- [ ] 保留來源欄位：ReasonNo varchar(20) NOT NULL PK；ReasonName varchar(100) NOT NULL；ReasonType/ReasonLevel numeric(1,0) NOT NULL；Description varchar(255) NULL；Creator/Reviser varchar(10) NULL；CreateDate/ReviseDate timestamp NULL；IssueState numeric(1,0) NOT NULL DEFAULT 0；ReasonSubType varchar(50) NULL；DataStamp numeric(11,0) NULL DEFAULT 0。只有 PK unique index；Oracle 沒有 FK/額外索引。
- [ ] 實作登入及 FunctionKey QC106 授權的 `GET /api/qc/reason-basis?searchFieldName=ReasonNo&searchFieldValue=`，回傳四種 IssueState、DataStamp 及依 Issue Control 算出的 `editableFields`。只允許 ReasonNo LIKE 搜尋，支援 `%`/`_` 萬用字元，狀態由 UI 篩選。
- [ ] ReasonType options 由 MES `GetValueList(TBLQCREASONBASIS, REASONTYPE)` 等價服務提供；不可把 WinForms 舊註解中的數字/文字當正式清單。子類別 options 僅回傳 QC105 `IssueState=2` 且 ReasonType 相符的項目；`GET /api/qc/reason-basis/subtype-options?reasonType=` 需先授權並驗證參數。Oracle 沒 FK，新增/更新由 API 驗證引用。
- [ ] 實作 `POST /api/qc/reason-basis`、`PUT /api/qc/reason-basis/{reasonNo}`：必填、長度、ReasonLevel 0–9、逗號禁用與 ReasonNo 大寫、ValueList/子類別狀態及類別檢查、Issue Control 欄位白名單。登入者與伺服器時間負責 audit；ReasonNo 修改唯讀。
- [ ] DataStamp nullable DEFAULT 0；PUT/DELETE/approve compare-and-swap 必須區分 NULL 與 0，成功更新版本，衝突回 409。狀態 0 全欄位可編輯、1 唯讀、2/-1 僅允許 Issue Control EditFlag 欄位；缺少控制設定時唯讀。
- [ ] 實作 DELETE：狀態 0/-1 實體刪除，狀態 2 CAS 後更新為 -1 並記錄 Reviser/ReviseDate/DataStamp，狀態 1 拒絕。多選 UI 逐筆呼叫，第一筆失敗停止並回報先前成功筆數。
- [ ] 實作 `POST /api/qc/reason-basis/{reasonNo}/approve`：依 Issue Job Map `REASON BASIS` 無 Job/Detail 時直接 0→2；有 Detail 建 Issue、0→1、通知首簽核群組；後續核准 2、退回 0。回傳真實狀態及 DataStamp，不能假設一律直接 Active。
- [ ] 全部 SQL 參數化；API/schema/migration 變更後更新規格及本清單並 push GitHub，通知公司端 pull。公司端 DEV 頁 ReasonType 標 DEMO，Production 不使用 localStorage 假資料。

### QC107 計數判別法則基本資料（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/QC/計數判別法則基本資料.md`、公司端 QC107 區段與 `docs/DATABASE_CONNECTION.md`；依序完成 QC104–QC106 既有交接，然後核對 QC107 API/schema。
- [ ] 對照 Oracle DDL `database/reference/mestest_qc_att_rule_basis_source_ddl.sql` 與 PG CREATE 參考 `database/reference/mestest_qc_att_rule_basis_create.sql`，檢查 YMES live schema/migrations。主檔 `tblqcattrulebasis` PK RuleNo；明細 `tblqcattruledetail` 複合 PK (RuleNo,Action,ReasonType,ReasonLevel)；兩表均無 FK、無 DataStamp。只建立必要 forward migration，不 drop/recreate、不清除資料。
- [ ] 對照共用 AQL DDL `database/reference/mestest_qc_aql_source_ddl.sql`、PG CREATE 參考 `database/reference/mestest_qc_aql_create.sql`，檢查是否已經有 YMES `tblqcaql`。若已存在直接重用；只有確定缺少才新增 migration，保留現有共用表資料/擴充欄位。來源 PK (AQLType,MinNum,MaxNum,SLevel,AQL)，無 FK/額外索引。
- [ ] `tblqcattrulebasis` 欄位：RuleNo varchar(20) NOT NULL PK；ComponentCollect numeric(1,0) NOT NULL DEFAULT 0；Creator/Reviser varchar(10) NULL；CreateDate/ReviseDate timestamp NULL；IssueState numeric(1,0) DEFAULT 0 NULL。`tblqcattruledetail`：RuleNo varchar(20)、Action numeric(1,0) NOT NULL、ReasonType numeric(1,0) NOT NULL DEFAULT 0、ReasonLevel numeric(1,0) NOT NULL DEFAULT -1、RejectNum numeric(14,4)、RuleType numeric(1,0) DEFAULT 0、Rate varchar(10)、ChangeAQL varchar(30)、Creator/Reviser varchar(10)、日期 timestamp；按來源保留 nullable/default。
- [ ] 實作 FunctionKey QC107 登入權限保護的 `GET /api/qc/attribute-rule-bases?searchFieldName=RuleNo&searchFieldValue=` 與 `GET /{ruleNo}/details`，回主檔/明細及 Issue Control `editableFields`。RuleNo LIKE 支援 `%`/`_`；前端按四狀態過濾。主/明細讀取須授權同一 FunctionKey。
- [ ] 建立 Action/ReasonType ValueList options API；Action 等價於 `TBLQCATTRULEDETAIL.ACTION`，ReasonType 等價於 `GetValueList(TBLQCATTRULEBASIS,REASONTYPE)`。舊程式註解只列部分值，不可作正式選項。自訂 AQL 選項先讀 SysInfo/UserDefineAQL，啟用時由 `tblqcaql` 回 distinct AQL、AQLType 非空；關閉時 API 回 enabled=false，不查選項資料列。
- [ ] 實作 aggregate `POST/PUT /api/qc/attribute-rule-bases`：主檔與整組明細單一交易保存。驗證 RuleNo 大寫/長度/唯一、ComponentCollect 0/1、Action/ReasonType 合法、ReasonLevel -1..9、組合 PK 唯一；Number RejectNum 必填且 >=1 整數、上限 9,999,999,999（符合 NUMBER(14,4)）、Rate 必填正數且 <=10 字元、AQL 型態檢查 UserDefineAQL。非啟用模式的空 Rate/ChangeAQL 對 Oracle 等價 NULL；RejectNum 在非 Number 模式依舊 API 的空字串轉換為 0。
- [ ] 舊 WinForms Edit 會刪除再重建主/明細，沒有 DataStamp；API 使用 transaction 原子化，保留舊狀態及 Creator/CreateDate。Def 雖設定 Reviser/ReviseDate，SOAP 未傳入，舊 Core 更新後沒有寫回修訂 audit；YMES 若補 audit 必須記錄為新 API 差異。
- [ ] 實作 DELETE：狀態 0/-1/2 實體刪除明細與主檔，同交易；狀態 1 拒絕。Approve 僅 state0 且每個 RuleNo 至少一筆明細；依 Issue Job Map `QCITEM_A RULE DATA` 無流程時 0→2，有簽核則 0→1、通知首簽群組，核准2/退回0；回傳實際狀態。
- [ ] 多選刪除/核准依 WinForms 逐筆執行，首錯停止並保留已完成筆數；全部 SQL 參數化。比對 YMES schema、遷移及 API 後更新文件並 push，通知公司端 pull。不得連 MES Oracle 或匯入業務列。

### QC108 計量品管法則基本資料（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/QC/計量品管法則基本資料.md`、公司端 QC108 區段與 `docs/DATABASE_CONNECTION.md`；完成既有 QC104–QC107 API/schema 交接後再核對 QC108。
- [ ] 對照 Oracle source DDL `database/reference/mestest_qc_variable_rule_basis_source_ddl.sql` 與 PostgreSQL CREATE 參考 `database/reference/mestest_qc_variable_rule_basis_create.sql`，檢查 YMES live schema/migrations。只在確認缺表/欄位時新增 forward migration；保留 YMES 擴充與資料，不 drop/recreate，不在 Oracle 執行 CREATE。
- [ ] 欄位 nullable/default 依來源保留：RuleSerial varchar(30) NOT NULL PK；RuleNo varchar(30) NOT NULL；RuleName varchar(50) NOT NULL；FunctionName varchar(50) NULL；RuleType/IssueState numeric(1,0) NULL DEFAULT 0；Creator/Reviser varchar(10) NULL；CreateDate/ReviseDate timestamp NULL；Description varchar(255) NULL；RuleOption numeric(1,0) NULL；TestOutof/TestCount numeric(2,0) NULL；CompareValue1/2/Relation varchar(10) NULL；WEType numeric(1,0) NULL DEFAULT 0；DataStamp numeric(11,0) NULL DEFAULT 0。唯一索引僅 PK(RuleSerial)，沒有 FK/額外索引；RuleNo 無 DB 唯一限制。
- [ ] 實作 FunctionKey QC108 保護的 `GET /api/qc/rule-bases`，回傳四狀態資料、audit、DataStamp、editableFields；UI 篩選 IssueState、`RuleType<>2`、`WEType=0` 並依 RuleSerial/RuleNo 排序。新增 rule-options options API，從現存 ValueList 供應原始儲存值/標籤；依規格的 UI/Oracle RuleOption mapping。另實作 functions options API，等價於舊 `LoadQRFunctionName` 對 `udQCRule` 私有 FUNQR* 函式目錄，不載入 DLL 反射給 Web。
- [ ] 實作 POST/PUT/DELETE/approve：新增 RuleSerial=RuleNo、state0、audit；RuleNo 大小寫不敏感重複檢查在 API transaction 內執行。更新以 DataStamp nullable CAS，維護 Reviser/ReviseDate/DataStamp；`editableFields` 缺失時唯讀。Delete 0/-1 實體刪除、2→-1、1 拒絕；Approve state0，依 Issue Job Map `QC RULE BASIS` bypass 0→2 或建立 Issue 後 0→1，核准2/退回0，使用共用 Issue/通知流程。
- [ ] 依 WinForms sparse update：只更新有傳入的欄位；System Rule 欄位與 User Define FunctionName 的切換不應無意清除其他既有欄位。驗證 RuleName、RuleNo 長度/必填、RuleType、FunctionName、七種 RuleOption、TestOutof/TestCount 1–99、TestOutof≥TestCount、Value Range 上下限、SpecLimit relation 等。RuleOption=9 舊資料顯示 Other；API 保留既有 9，新建 Other 用 5。多選操作逐筆、第一個錯誤停止並回報已完成筆數；全部 SQL 參數化。
- [ ] 更新 API/schema/migration 文件及本清單後 push GitHub 並通知公司端 pull。不得連 MES Oracle 或匯入 MES 業務資料。

### QC103 抽樣計劃（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/QC/抽樣計劃.md`、本檔 QC103 區段、公司端 QC103 區段及 `docs/DATABASE_CONNECTION.md`。
- [ ] 比對 YMES PostgreSQL live schema/migrations。Oracle source DDL：`database/reference/mestest_qc_sampling_plan_source_ddl.sql`；PostgreSQL 空表 CREATE 參考：`database/reference/mestest_qc_sampling_plan_create.sql`。只在確認缺漏時新增 forward migration，保留 YMES 擴充欄位；不可在 MES Oracle 執行 CREATE。
- [ ] 保留 `tblqcsamplingplan` 欄位與 nullable/default：PlanNo varchar(25) NOT NULL PK；PlanName varchar(50) NOT NULL；PlanType numeric(1,0) NOT NULL；FunctionName varchar(50)、Description varchar(255)、Creator/Reviser varchar(10)、CreateDate/ReviseDate timestamp nullable；IssueState numeric(1,0) NOT NULL DEFAULT 0；SQtyCanBBiggerThenPQty numeric(1,0) NOT NULL DEFAULT 0；DataStamp numeric(11,0) nullable DEFAULT 0。`tblqcsamplingparameter` 欄位 PlanNo varchar(25)、ParameterNo varchar(20) NOT NULL 複合 PK，ParameterValue varchar(255) nullable。來源沒有 FK/額外索引。
- [ ] 實作 FunctionKey `QC103` 保護的 GET/POST/PUT/DELETE `/api/qc/sampling-plans`；主檔和參數 Aggregate 寫入需單一交易，Edit/核准/狀態刪除使用 nullable DataStamp CAS。狀態 0/-1 實體刪除兩表、2 改 -1、1 拒絕。
- [ ] 實作 `/plan-types`、`/function-options`、`/{planNo}/parameters`、`/parameter-options/{parameterNo}`：PlanType 取自現有 ValueList；FunctionName 依 `udSamplingFunction` 名稱篩選 `FUNSA*`；ParameterValue 選項依 `wsSYS.LoadElementValue` 對應邏輯；ShowFlag 依 PlanType 推導，不需新增資料庫欄位。
- [ ] 實作核准 `POST /{planNo}/approve`：先驗證參數，再依 Issue Job Map `SAMPLING PLAN` 無 Job 時 0→2；有 Job/Detail 時建立 Issue、狀態 1、通知第一簽核群組，核准轉 2、退回回 0。所有狀態轉換維護 Reviser/ReviseDate/DataStamp。
- [ ] 實作 `POST /{planNo}/simulate`：依 0–7 PlanType 呼叫 WinForms 原 Core 的 `ShowParameter_*` 對應規則；不能沿用 DEV 固定抽樣近似值作正式計算。
- [ ] 使用參數化 SQL；完成後更新 API/schema 文件與本待辦並 push GitHub，通知公司端 pull。來源無 MES 業務資料，Oracle 只查 DDL。


### QC102 家用端交付（2026-11-19）

- [x] schema/API與正式頁面主要操作已完成，驗證範圍見 `docs/modules/QC/抽樣計劃設定_1916.md` 最新紀錄。
- [ ] 該文件明列的共用來源／引擎／範本／未測情境繼續追蹤；角色ACL依使用者決策暫緩。

### QC101 家用端交付（2026-11-19）

- [x] schema/API與正式頁面主要操作已完成，驗證範圍見 `docs/modules/QC/抽樣表格.md` 最新紀錄。
- [ ] 該文件明列的共用來源／引擎／範本／未測情境繼續追蹤；角色ACL依使用者決策暫緩。

### QC402 家用端交付（2026-11-19）

- [x] schema/API與正式頁面主要操作已完成，驗證範圍見 `docs/modules/QC/次分類基本資料.md` 最新紀錄。
- [ ] 該文件明列的共用來源／引擎／範本／未測情境繼續追蹤；角色ACL依使用者決策暫緩。

### QC401 家用端交付（2026-11-19）

- [x] schema/API與正式頁面主要操作已完成，驗證範圍見 `docs/modules/QC/主分類基本資料.md` 最新紀錄。
- [ ] 該文件明列的共用來源／引擎／範本／未測情境繼續追蹤；角色ACL依使用者決策暫緩。

### QC403 異常原因基本資料（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/QC/異常原因基本資料.md`、`todolist_officepc.md` QC403 區段及 `docs/DATABASE_CONNECTION.md` 的 QC403 查詢紀錄。
- [ ] Oracle source DDL：`database/reference/mestest_qc_hold_item_basis_source_ddl.sql`；PostgreSQL 空表 CREATE：`database/reference/mestest_qc_hold_item_basis_create.sql`。先比對 YMES live schema/migrations；只有 `tblqcholditembasis` 缺少才新增 forward migration，保留 YMES 擴充欄位。不可在 MES Oracle 執行 CREATE。
- [ ] 主表 PK `holditemno`；僅 PK unique index，無 FK/額外索引。保留來源 nullable/default：`createerf` numeric(1,0) DEFAULT 1 NULL、`datastamp` numeric(11,0) DEFAULT 0 NULL；`holdsystem` numeric(1,0) DEFAULT 0 NOT NULL；IssueState numeric(1,0) DEFAULT 0 NOT NULL。Oracle DATE 對應 timestamp without time zone。
- [ ] 實作 `GET /api/qc/hold-item-basis?searchFieldName=&searchFieldValue=`，回傳查詢條件內所有 IssueState 與 audit/DataStamp；搜尋欄 whitelist 僅 HoldItemNo/MClassNo/SClassNo；FunctionKey `QC403`。
- [ ] 實作 `GET /api/qc/hold-item-basis/lookups`：已簽核 MClass、依 MClass 過濾的已簽核 SClass、已簽核 HoldDispGroup、IssueState=2 且 CURVERSION=1 的 OCAP、HoldSystem 0/1/2（MES/EAP_Exception/EDA_Exception）。優先重用已有 QC lookup service，禁止新增重複 lookup 表。
- [ ] 實作 POST 建立與 PUT 修改。伺服器設定 Creator/CreateDate、IssueState=0、Reviser/ReviseDate/DataStamp；HoldItemNo PK。修改只允許 HoldItemName、CreateERF、HoldSystem、HoldDispGroup、OCAPNo/Version、Description；HoldItemNo/MClassNo/SClassNo 唯讀；待簽核禁止修改，Active/Unused 按舊 IssueControl 設定的欄位權限限制。以 HoldItemNo + IssueState + nullable DataStamp CAS。
- [ ] 實作 DELETE：IssueState 0/-1 實體刪除；2 以 DataStamp CAS 改為 -1；1 拒絕。核准只允許 0，FunctionNo/Issue Job Map key 為 `HOLDITEM BASIS`；沒有 Job/Detail 時直接轉 2，有簽核流程時建立 Issue、轉 1、通知第一群組，保留共用退回/核准流程。
- [ ] 實作 `POST /api/qc/hold-item-basis/import` 支援 `.xls/.xlsx` 第一工作表，欄序為 HOLDITEMNO、MCLASSNO、SCLASSNO、HOLDITEMNAME、CREATEERF、HoldSystem、OCAPNo、HOLDDISPGROUP、DESCRIPTION；逐列檢查分類已簽核、群組存在、OCAP 已簽核、主鍵不重複。每列獨立 transaction，回傳成功/失敗與 message；維持舊系統部分成功行為。DEV 頁目前只解析 CSV。
- [ ] 所有 endpoints 要登入並檢查 QC403 功能權限；參數化 SQL、DTO 驗證、檔案大小/格式限制，不讀/寫 MES Oracle。更新 API 文件、migration 索引及本 TODO。

### QC405 異常處理群組（公司端 2026-11-17 交接）

- [x] 已新增 QC405 群組清單真 MVC/Npgsql 唯讀切片並完成隔離 PostgreSQL 及真 MVC 19 項測試與靜態複審；尚未部署或接上正式 gate/source。MVC 自動發現路由後，既有 OP101 lookup 在缺依賴時由 404 變 503；正式 ACL、資料列範圍、app SELECT、其他端點及完整頁面驗收仍待完成，詳見 [QC405 模組](docs/modules/QC/異常處理群組.md)。
- [x] 0175 已在正式 `YMES` 建立空的 `tblqcholddispgroupbasis`（10 欄及 GroupNo PK）、postcheck 通過且未授 app 表權限；備份與來源限制見 [QC405 模組](docs/modules/QC/異常處理群組.md)。不可重跑 0175；正式 API、資料範圍授權、成員及簽核仍未完成。
- [x] QC405 群組清單已有未註冊的 [隔離唯讀候選](tests/isolated/qc405-group-read/README.md)：合成 gate／source 測試 21 項與一次性 PostgreSQL 14／Npgsql 合成 SQL 11 項通過，並完成獨立靜態複審；測試及清理範圍見 [PG 測試](tests/isolated/qc405-group-read-pg/README.md)。尚無正式 route、真登入／Function／資料範圍 ACL、使用者／成員端點或寫入；搜尋 collation、500 筆上限與 HTTP 413 契約仍須核實，不能將此候選視為正式 API 完成。
- [x] 2026-12-02 建表前正式 PG14 `ymes` 全 schema 唯讀 catalog：當時共用 `tblqcholddispgroupbasis` 不存在，後續已依上方 0175 建立；`tblqcmclassbasis`／`tblopbasis` 已存在且 app 有 SELECT，既有權限未更動，未讀業務列。已知 Oracle DDL／PG CREATE-only 保留，缺逐欄 BYTE/CHAR、來源 charset 與完整 index/constraint/trigger metadata 已列公司 QC405。
- [x] 本機修復 `QcHoldDispGroupMaster.vue` 開啟修改／複製及 Apply 後對 reactive row 的 DataCloneError，使用純量 row 快照。隔離 app-browser 以 Production API 分流、記憶體假 API 驗證 QA-GRP 修改與連續兩次 Apply、複製 QA-COPY、新增 QA-NEW；單元件 vue-tsc 通過，5190 已停止回查。候選未部署，未連正式 API／資料庫，詳 [QC405 模組](docs/modules/QC/異常處理群組.md)。

- [ ] 閱讀 `docs/modules/QC/異常處理群組.md`；公司端已完成 `/YMES/QC/HoldDispGroup` Vue DEV 頁，包含群組主檔及主處理/CC 使用者三 Grid。
- [ ] 比對 YMES PostgreSQL live schema、constraints、indexes 與來源 metadata；`TBLQCHOLDDISPGROUPBASIS` 已由 0175 建立，`TBLUSRUSERGROUP` 為既有共享表，不得重建。已交 source DDL／PG 參考沿用；仍需核來源語意、app 權限與功能授權。
- [ ] 實作 `GET /api/qc/hold-disposition-groups?searchFieldName=GroupNo&searchFieldValue=`：回傳四狀態群組及 audit/DataStamp，搜尋只允許 GroupNo。FunctionKey 權限為 QC405。
- [ ] 實作 `GET /api/qc/hold-disposition-groups/options/users?issueState=2`，等價 WinForms `wsUSR.LoadUserSecurity(IssueState=2)`，只回已核准使用者的 DepartmentNo/UserNo/UserName。若 YMES 已有安全的使用者查找 API，優先重用。
- [ ] 實作 `GET /api/qc/hold-disposition-groups/{groupNo}/members`，回 `{primary: string[], cc: string[]}`。直接 UI 成員對應 `TBLUSRUSERGROUP.GroupType=5/6 AND AgentOf='NA'`；顯示可沿用已核准使用者資料，缺失/停用的既存關聯仍需可見並可移除。
- [ ] 實作 POST `/api/qc/hold-disposition-groups` body `{groupNo, groupName, description}`：GroupNo 必填/長度20/大寫、GroupName 必填/長度50、Description 長度255；伺服器寫 Creator/CreateDate、IssueState=0、DataStamp 初值。
- [ ] 實作 PUT `/api/qc/hold-disposition-groups/{groupNo}?dataStamp=`，僅更新 GroupName/Description，只接受 IssueState 0/2；由伺服器更新 Reviser/ReviseDate/DataStamp，以 GroupNo + nullable DataStamp CAS。
- [ ] 實作 POST `/api/qc/hold-disposition-groups/copy`，body `{sourceGroupNo, groupNo, groupName, description}`；transaction 同時新增主檔並複製舊 Core `ShowHoldDispGroupDetail(CCGroup=true)` 回傳的 5/6 類成員。舊 `Show...` 不限 AgentOf，但 `AddHoldDispGroupDetail` 將複製關聯寫成 AgentOf='NA'；保持這個相容行為，或在 API 規格清楚標註產品決策後的修正。
- [ ] 實作 DELETE：IssueState 0/-1 實體刪除主檔與該 GroupNo 的 5/6 類成員；IssueState 2 改 -1 並保留成員；IssueState 1 拒絕。用主檔 DataStamp CAS 並在 transaction 中處理。
- [ ] 實作 PUT `/api/qc/hold-disposition-groups/{groupNo}/members?dataStamp=`，body `{primaryUserNos, ccUserNos}`。單一 transaction 先以 GroupNo + DataStamp CAS 更新主檔 Reviser/ReviseDate/DataStamp，再刪除該群組所有 GroupType 5/6 關聯，重建選取的直接成員 (AgentOf='NA')；兩個清單不得重複同一 UserNo，空陣列表示清除。每個 GroupType 5 成員需沿用 USR `AddUserAgentToGroup(UserNo, GroupNo, 5)` 代理人同步副作用。
- [ ] 實作 `POST /api/qc/hold-disposition-groups/{groupNo}/approve?issueState=0&dataStamp=`：Issue Job Map 精確 key `HOLD DISP GROUP`；沒有 Job/Detail 直接轉 2，有流程建立 Issue、狀態轉 1、通知第一簽核群組，核准轉 2、退回轉 0。
- [ ] 所有端點驗證登入、QC405 功能權限、SQL 參數化及版本衝突；先比對 live schema，不重建已存在表。部署 API/schema 後更新 handoff、push 並通知公司端 pull。公司端未執行 build/test/瀏覽器驗收。

### QC404 異常說明（公司端 2026-11-17 交接）

- [x] 正式 catalog 唯讀核對：`TBLQCHOLDDESCRIPTION` 在全 schema 無同名 relation；`TBLQCMCLASSBASIS` 已存在且 app 有 SELECT，未讀業務列或修改正式庫。
- [ ] 已有 QC404 Oracle DDL、10 欄、PK／MClassNo index 與無 FK；BYTE／CHAR、來源 charset／版本及完整 trigger 字典待公司補，勿重索已交 DDL。Issue Control state 2 欄位政策與 `HOLD DESCRIPTION` Issue／附件／通知及功能 ACL 契約仍待補；取得前不建正式表、不啟用核准。
- [x] 未註冊隔離 repository 修正版 SHA `cb2d7c2a5ef35e9b8b0e862e7defd1434ce8795a569f90565f7385d73b6c11e3` 於 Windows PG14／ICU 合成資料測試 28／28，包含父分類鎖、並發版本、nullable DataStamp、同 ID 重建、清單上限及無效 Unicode；已獨立靜態複審，QA 已清理。xmin 僅短期資料列版本，跨 vacuum／wraparound、UI 契約、Issue、ACL 與部署仍待處理；未註冊／部署，正式 API 尚不可用。
- [x] app-browser 已在獨立 loopback QA 測試頁及本機合成 PG 操作該 repository，驗新增、修改、舊版本衝突、重新選列刪除與未核准主分類拒絕；host／專用 PG／data／log／密碼已清理，5188／15509 無 listener。此為 QA 頁，不是正式 Vue／API 驗收。
- [x] 本機修復 Vue Proxy 列複製：修改／複製及 Apply 後以純量欄位快照取代 `structuredClone`。隔離假 API 的 Production 分流 app-browser 驗證修改兩次 Apply／確定、複製與新增；目標 vue-tsc exit 0。實證、hash 與未部署範圍見 [QC404 模組](docs/modules/QC/異常說明.md)，不代表正式 API 已完成。
- [ ] 閱讀 `docs/modules/QC/異常說明.md`、`docs/DATABASE_CONNECTION.md`；公司端已對照 `frmHoldDescription`、`frmHoldDescriptionDef`、`wsQC`、`clsHoldBasis`、`clsBasis_UPD`，完成 QC → 異常設定 → 異常說明 Vue DEV 頁與 `/YMES/QC/HoldDescription` 路由。
- [ ] 先比對 YMES PostgreSQL live schema、constraints、indexes 與 migrations；來源 CREATE 參考 `database/reference/mestest_qc_hold_description_create.sql`，只在缺少時做 forward migration，保留 YMES 擴充欄位。
- [ ] Oracle 原始 DDL：`database/reference/mestest_qc_hold_description_source_ddl.sql`。`tblqcholddescription` PK 為 `holddescriptionid`；`mclassno` 有非唯一索引、無 FK；`holddescription varchar(4000) NOT NULL`、`issuestate NOT NULL DEFAULT 0`、`datastamp nullable DEFAULT 0`。不對 `(mclassno, holddescription)` 加唯一限制。
- [ ] 實作 `GET /api/qc/hold-descriptions?searchFieldName=MClassNo&searchFieldValue=`，回全部狀態及 audit/DataStamp；搜尋欄白名單只允許 MClassNo，保持 WinForms query condition 語意。
- [ ] 實作主分類 options endpoint，只回 `TBLQCMCLASSBASIS.IssueState=2`；沿用 QC406 lookup table/API 時仍要驗證 QC404 FunctionKey。
- [ ] 實作 POST `/api/qc/hold-descriptions` body `{mClassNo, holdDescription, description}`；檢查主分類核准、必填與長度，伺服器建立 GUID HoldDescriptionID、Creator/CreateDate、IssueState=0、DataStamp 初值，回傳完整新列。
- [ ] 實作 PUT `/api/qc/hold-descriptions/{holdDescriptionId}?dataStamp=`，僅允許修改 Description；MClassNo/HoldDescription 在 WinForms 修改視窗唯讀。狀態 0/2 可更新，伺服器寫 Reviser/ReviseDate 並遞增 DataStamp，nullable DataStamp 以 `IS NULL` CAS。
- [ ] 實作 DELETE：0/-1 實體刪除，2 軟停用為 -1，1 拒絕；所有寫入/刪除用 ID + DataStamp CAS。多選 UI 逐筆呼叫，首筆失敗停止並回報部分成功。
- [ ] 實作核准端點，Issue Job Map key 為 `HOLD DESCRIPTION`；沒有 Job/Detail 時直接轉 2，有流程時建立 Issue、轉 1、處理附件/通知第一簽核群組，核准轉 2、退回 0。
- [ ] 所有 API 驗證登入與 FunctionKey `QC404`、SQL 參數化。先核對 YMES live table/index，勿盲目執行 CREATE；部署 API/schema 後更新 handoff 並通知公司端 pull。公司端未執行 build/test/瀏覽器驗收。

### QC407 最後處理群組（公司端 2026-11-17 交接）

- [x] QC406／407 查找 DTO 未註冊 handler 候選保存於 `tests/isolated/qc406-qc407-options`，27 個假資料檢查通過；真實 HTTP／401、request-scoped ACL、SQL／timeout 及 UI 的 Promise.all 仍待處理，未接正式 API。

- [x] 本機獨立 QA host 直接引用候選 repository，app-browser 驗 First 4 列、Final 1 列與核准 lookup；狀態選單的 0／1／2／-1 與 99 空結果僅由測試頁客戶端過濾，不代表 repository 或 API 已實作狀態篩選。host／PG 已清理，詳 [QC407 模組](docs/modules/QC/最後處理群組.md)。
- [x] QC406／407 共用未註冊唯讀候選已在隔離 PG14 合成資料測 12/12，並由另一代理靜態複審；候選與測試 SHA、首次 host 依賴失敗及清理證據見 [QC407 模組](docs/modules/QC/最後處理群組.md)。未實作搜尋／寫入或 Function／資料 ACL；其聚合三個 options 的介面與 UI 三支 endpoint 須對齊，授權後限量／分頁、來源缺表與效能仍待完成，不能接線。
- [x] 2026-12-02 建表前正式 PG14 `ymes` 全 schema 唯讀 catalog：當時 `tblqcfinalgroup` 與共用 `tblqcholddispgroupbasis` 不存在；後者已由 0175 建立，不得重建，前者狀態不可由此推定。`tblqcmclassbasis`／`tblopbasis` 當時在 YMES 且 app 有 SELECT；未讀業務列或更改權限。既有 DDL 不重索，缺 BYTE/CHAR、charset 及完整 index/constraint/trigger metadata 已列公司 QC407／QC405；Issue/Job 摘要已有但 provider／交易與 callback 細節待補。
- [x] 本機修復 reactive 列的修改／複製開窗及 Apply 後快照；隔離假 API 的 Production 分流 app-browser 驗證修改兩次 Apply／確定、複製通用站及新增，目標 vue-tsc exit 0。詳 [QC407 模組](docs/modules/QC/最後處理群組.md)；未部署，正式 API／schema／權限仍待完成。
- [ ] 閱讀 `docs/modules/QC/最後處理群組.md`、`docs/DATABASE_CONNECTION.md`；公司端已對照 `frmFinalGroup`、`frmFinalGroupDef`、`wsQC`、`clsQCBasis`、`clsBasis_UPD`，完成 QC → 異常設定 → 最後處理群組 Vue DEV 頁與 `/YMES/QC/FinalGroup` 路由。
- [ ] 先比對 YMES PostgreSQL live schema、constraints、indexes、migrations；來源 CREATE 參考 `database/reference/mestest_qc_final_group_create.sql`，只在缺少時做 forward migration並保留 YMES 擴充欄位。
- [ ] Oracle 原始 DDL：`database/reference/mestest_qc_final_group_source_ddl.sql`。`tblqcfinalgroup` 複合 PK `(mclassno, opno)`、只有 PK unique index、無 FK；`issuestate NOT NULL DEFAULT 0`、`datastamp nullable DEFAULT 0`。保留 `opno='*'` 通用作業站鍵。
- [ ] 實作 `GET /api/qc/final-groups?searchFieldName=&searchFieldValue=`，回全部狀態/audit/DataStamp；搜尋欄白名單限 MClassNo、OPNo，四狀態由 UI 篩選。
- [ ] 主分類、作業站、異常處理群組 options 只回 IssueState=2；可重用 QC406 查找實作，但檢查 QC407 FunctionKey 權限。先核對 YMES live schema，不重建已存在的 lookup 表。
- [ ] 實作 POST `/api/qc/final-groups`，body `{mClassNo, operationNos, groupNo, description}`；逐個所選 OP 建列，驗證必填/長度/核准選項/複合鍵唯一；`*` 僅作明確允許的通用 OP。批次以單一交易寫入，Audit/DataStamp 由伺服器設定。
- [ ] 實作 PUT `/api/qc/final-groups/{mClassNo}/{opNo}?dataStamp=`，僅更新 GroupNo/Description；狀態 0/2 可更新，修改者/日期與 DataStamp 由伺服器更新。nullable DataStamp 以 `IS NULL` CAS。
- [ ] 實作 DELETE：0/-1 實體刪除、2 軟停用成 -1、1 拒絕；全部以 DataStamp CAS。UI 多選逐筆、首筆失敗停止並回報部分成功。
- [ ] 實作核准端點，Issue Job Map 原始 key 必須使用 **`Final GROUP`**（注意它和 FunctionNo `FINAL GROUP` 不同）；沒有 Job/Detail 時直接轉 2，有流程時建立 Issue、轉 1、附件處理/通知第一簽核群組，核准 2、退回 0。
- [ ] 所有 API 驗證登入與 FunctionKey `QC407`、SQL 參數化；部署 API/schema 後更新規格與 handoff，push 並通知公司端 pull。公司端未執行 build/test/瀏覽器驗收。

### QC406 第一處理群組（公司端 2026-11-17 交接）

- [x] 本機獨立 QA host 直接引用候選 repository，app-browser 驗 First 4 列、Final 1 列與核准 lookup；狀態選單的 0／1／2／-1 與 99 空結果僅由測試頁客戶端過濾，不代表 repository 或 API 已實作狀態篩選。host／PG 已清理，詳 [QC406 模組](docs/modules/QC/第一處理群組.md)。
- [x] QC406／407 共用未註冊唯讀候選已在隔離 PG14 合成資料測 12/12，並由另一代理靜態複審；候選與測試 SHA、首次 host 依賴失敗及清理證據見 [QC406 模組](docs/modules/QC/第一處理群組.md)。未實作搜尋／寫入或 Function／資料 ACL；其聚合三個 options 的介面與 UI 三支 endpoint 須對齊，授權後限量／分頁、來源缺表與效能仍待完成，不能接線。
- [x] 2026-12-02 建表前正式 PG14 `ymes` 全 schema 唯讀 catalog：當時 `tblqcfirstgroup` 與共用 `tblqcholddispgroupbasis` 不存在；後者已由 0175 建立，不得重建，前者狀態不可由此推定。`tblqcmclassbasis`／`tblopbasis` 當時在 YMES 且 app 有 SELECT；未讀業務列或更改權限。既有 DDL 不重索，缺 BYTE/CHAR、charset 及完整 index/constraint/trigger metadata 已列公司 QC406／QC405；Issue/Job 摘要已有但 provider／交易與 callback 細節待補。
- [x] 本機修復 `QcFirstGroupMaster.vue` 修改／複製及 Apply 後對 reactive row 的 DataCloneError，建立純量 row 快照。隔離 app-browser 以 Production API 分流、記憶體假 API 驗證 QA-CLS／QA-OP 修改及兩次 Apply／確定、複製通用站、新增 QA-CLS2／QA-OP2／QA-GRP2；單元件 vue-tsc 通過，5191 已停止回查。候選未部署、未連正式 API／資料庫，詳 [QC406 模組](docs/modules/QC/第一處理群組.md)。

- [ ] 閱讀 `docs/modules/QC/第一處理群組.md`、`docs/DATABASE_CONNECTION.md` 和本節。公司端已對照 WinForms/Form/Service/Core，完成 Vue DEV 畫面及 QC → 異常設定 → 第一處理群組路由。
- [ ] 先比對 YMES PostgreSQL live schema、constraints、indexes 與 migrations。來源 CREATE 參考 `database/reference/mestest_qc_first_group_create.sql`；缺表/欄位才建 forward migration，不要盲目執行或刪除 YMES 擴充欄位。
- [ ] Oracle 原始 DDL：`database/reference/mestest_qc_first_group_source_ddl.sql`。表 `tblqcfirstgroup` 的 PK 為 `(mclassno, opno)`，只有 PK unique index、沒有 FK；DataStamp nullable DEFAULT 0，IssueState NOT NULL DEFAULT 0。保留 `OPNo='*'` 作為通用作業站 key。
- [ ] 實作 `GET /api/qc/first-groups?searchFieldName=&searchFieldValue=`，回全部狀態欄位與 audit/DataStamp，搜尋欄位白名單限 MClassNo、OPNo；UI 按四狀態本機篩選。
- [ ] 查找器沿用 YMES 已有 endpoint；若不存在，提供只回已核准資料的 options API：主分類 `TBLQCMCLASSBASIS` (MClassNo)、作業站 `TBLOPBASIS` (OPNo/OPName)、異常處理群組 `TBLQCHOLDDISPGROUPBASIS` (GroupNo/GroupName/Description)，均對應 WinForms `IssueState=2`。先比對 live schema；主分類/異常群組缺表時參考 `mestest_qc_first_group_lookups_create.sql`，作業站缺表時參考現有 `mestest_operation_and_system_create.sql`。不要覆蓋既有 YMES 擴充欄位。
- [ ] 實作 `POST /api/qc/first-groups` body `{mClassNo, operationNos, groupNo, description}`；一次對每個已選 OP 建列，驗證主分類/群組已核准、普通 OP 已核准、`*` 僅作為特殊通用 key 放行，檢查長度/必填/複合鍵唯一；API 設 Creator/CreateDate/IssueState=0/DataStamp 初值，多列寫入交易。
- [ ] 實作複合鍵 `PUT /api/qc/first-groups/{mClassNo}/{opNo}?dataStamp=`，只改 GroupNo/Description；依舊 Service 僅接受狀態 0/2。更新 Reviser/ReviseDate 並遞增 DataStamp，nullable DataStamp 用 `dataStamp=0&dataStampIsNull=true` 以 `IS NULL` CAS。
- [ ] 實作複合鍵 DELETE：狀態 0/-1 實體刪除，2 改 -1，1 拒絕；以 DataStamp CAS。UI 多選仍逐筆，第一筆失敗停止並回報部分成功。
- [ ] 實作核准 endpoint，Issue Job Map key 為 `FIRST GROUP`；無 Job/Detail 時直接轉 2，有流程時建立 Issue、轉 1、附件處理/通知第一簽核群組，Issue 核准轉 2、退回轉 0。所有狀態變更需以複合鍵 + DataStamp CAS。
- [ ] 所有 API 驗證登入與 FunctionKey `QC406` 權限，SQL 參數化；不新增 Oracle FK/cascade。部署 schema/API 後更新規格、push，通知公司端 pull Production API。公司端未執行 build/test/瀏覽器驗收。

### QC111 8D 原因基本資料（公司端 2026-11-17 交接）

- [x] 2026-12-03 遠端 0173 以單一交易建立 `"YMES".tblqcreasonbasis_8d`（11 欄／reasonno PK）及 `"YMES".tblqcreasonsubtype_8d`（10 欄／reasonsubtype PK）空表，postcheck 通過、app 未獲表權限、四服務狀態不變；備份 SHA 與還原限制見 [QC111 模組](docs/modules/QC/8D原因基本資料.md)。來源 BYTE/CHAR、charset、trigger／同版及 ValueList、Function／資料授權、API 仍待處理，不可將建表視為完成。

- [x] 0173 套用前的 PPK／SSH 唯讀 catalog：當時 8D ReasonBasis、ReasonSubType、SYSValueList 在全 schema 無同名或去底線別名；兩張 8D 表後續已由 0173 建立，ValueList 現況不可由此推定。非 8D ReasonBasis 當時存在、owner postgres、app SELECT、PK(reasonno)，不得代替 8D 表；未讀業務列或改遠端。兩張 8D 原生 DDL／PG 參考已交，BYTE／CHAR 與原始 metadata、ReasonType provider 沿公司待辦補證，ValueList 沿 QC105／106 共用。

- [ ] 閱讀 docs/modules/QC/8D原因基本資料.md、docs/DATABASE_CONNECTION.md 和本節。公司端已對照 frmReasonBasis_8D、兩個 Def Form、wsQC/clsQCBasis，完成 Vue DEV 雙 Grid 及 QC → 基本資料 → 8D 原因基本資料路由。
- [ ] 以家用端管理連線比對 YMES live schema、constraints、indexes、權限及來源 metadata。兩張 8D 表已由 0173 建立，不得重建；不要盲目執行參考 CREATE 或移除 YMES 擴充欄位。
- [ ] Oracle 原始 DDL 在 database/reference/mestest_qc_8d_reason_source_ddl.sql。兩表為 tblqcreasonbasis_8d、tblqcreasonsubtype_8d；各只有單一 PK unique index、沒有 FK。Subtype 的 ReasonType 為 numeric(1,0)，detail 的 ReasonType 為 varchar(50)；DataStamp nullable DEFAULT 0。維持來源型別，不要把兩表欄位型別強制統一。
- [ ] 實作 GET /api/qc/8d-reason-subtypes?search=，回傳 ReasonSubType 搜尋結果及四狀態資料；GET /api/qc/8d-reasons?reasonSubType= 必須按子類別精確查詢。ReasonType 值已由 Oracle TBLSYSVALUELIST 核實為 1 Men、2 Machine_8D、3 Material、4 Method、5 Environment；API/options 使用同代碼並從 YMES 字典提供繁中顯示名（人員、設備、物料、方法、環境）。
- [ ] 實作 POST/PUT/DELETE 子類別 API：新增 IssueState=0、DataStamp=0 並由伺服器設定 audit；PUT 僅允許 IssueState=0；DELETE 狀態 0/-1 實體刪除、狀態 2 改 -1、狀態 1 拒絕。PUT/DELETE/核准都需以 nullable DataStamp 做 CAS，版本衝突回 409。
- [ ] 實作 POST /api/qc/8d-reason-subtypes/{reasonSubType}/approve：查 Issue Job Map 的 ReasonSubType BASIS；沒有 Job 或 Job 無 Detail 時直接轉 2，有簽核明細則建立 Issue 流程並轉 1、通知第一簽核群組；Issue 核准轉 2、退回轉 0。回傳實際 IssueState/DataStamp；不可假設所有核准都立即 Active。
- [ ] 實作原因明細 POST/PUT/DELETE。只允許父子類別 IssueState=0；ReasonType 從父列取得；ReasonNo/ReasonName 必填，ReasonLevel 0-9；更新需 DataStamp CAS 與伺服器 audit。來源沒有 FK，刪子類別不 cascade 明細；WinForms/Core 實際留下孤兒明細，保持可見相容性並在 API/日誌標示。
- [ ] 驗證登入、QC111 權限、欄位長度、唯一鍵、ReasonType 有效選項、父列狀態與 DataStamp。主/明細批次刪除按舊 WinForms 逐筆執行，第一筆失敗停止並回報已完成筆數；不可宣稱整批交易回滾。
- [ ] API/schema 部署後更新本節與規格狀態、push，通知公司端 pull 接 Production API。公司端尚未執行 build/test/瀏覽器驗收。

### EQP B_EQP AUTOLOADER SETUP 設備 AutoLoader 格式檔設定（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/EQP/設備AutoLoader格式檔設定.md`、`docs/DATABASE_CONNECTION.md` 及本節；WinForms Form/Designer/Service/Core 已查，Oracle DDL 由公司端既有受保護 PowerShell 5.1 + ODP.NET 連線唯讀取得，Vue DEV 頁與三層選單已完成。
- [ ] 先以家用端管理連線比對 YMES PostgreSQL 的 4 張表、索引、現有 migration 及擴充欄位。缺表/欄位才做 forward migration；reference CREATE 檔是空表定義，不能盲目套用或重建資料。
- [ ] Oracle 來源表為 `TBLEQPALSCRIPT`、`TBLEQPALSCRIPT_TESTRECIPE`、`TBLEQPALSCRIPT_UNNUMERICFIELD`、`TBLEQPALSCRIPT_COORDINFO`。主表沒有 PK constraint，唯一索引 `(EquipmentNo,FileNameFormat)`；三個子表的複合 PK 如規格；四表沒有 FK。CLOB 轉 PostgreSQL text；`DataStamp` nullable DEFAULT 0。
- [ ] 若 YMES 缺少來源表，依 `database/reference/mestest_eqp_autoloader_create.sql` 建 migration；來源 Oracle DDL `database/reference/mestest_eqp_autoloader_source_ddl.sql` 僅供比對。不要在 MES Oracle 執行 CREATE。
- [ ] 實作 `GET /api/eqp/auto-loader-scripts?equipmentNo=&equipmentType=`。條件可空，equipmentNo/type 採 WinForms exact match；回主畫面所需設備欄位、格式腳本、稽核/DataStamp 及三類子明細。
- [ ] 實作設備 lookup `GET /api/eqp/auto-loader-scripts/options/equipment?prefix=&equipmentType=&fileNameFormat=`。lookup 沿用設備主檔、依登入者權限過濾；有 fileNameFormat 時回 `hasMatchingFormat` 供預設套用排除已存在設備。
- [ ] 從 WinForms `frmEquipmentAutoLoaderSetupDef`、測試配方 lookup Forms 與 `wsEQP` 追出 TestRecipe/Parameter 候選真正來源，再提供 `/options/test-recipes` 或沿用現有 YMES API。不要把 Vue DEV 選項當正式 ValueList。
- [ ] 實作 POST/PUT/DELETE `/api/eqp/auto-loader-scripts`，所有 main/detail 在同交易寫入；更新/刪除採 DataStamp CAS（舊 NULL 需 `IS NULL` 比較，修改後 `COALESCE(DataStamp,0)+1`），POST/PUT request 不接受 audit/DataStamp，伺服器建立 audit。
- [ ] 主列更新時區分 detail array 未提交與明確空陣列；刪除要在交易中先刪三張 detail，再刪 main。舊 Oracle 沒有 FK，不能依賴 cascade。
- [ ] `POST /api/eqp/auto-loader-scripts/{equipmentNo}/{fileNameFormat}/default?dataStamp=` body 接受多個目標設備，排除已有相同檔名格式的目標、不覆寫，主列/三種明細完整複製，Creator/CreateDate 重設；來源 DataStamp CAS。回 `{ createdEquipmentNos, existingEquipmentNos, invalidEquipmentNos }`，UI 顯示新增/略過筆數。
- [ ] API 必須承接 `ChkAutoLoaderSetup` 與 `ChkAutoLoaderSetup_Raw` 等價邏輯：Header 欄位、座標/IC Ingot 例外、動態參數/核准 Test Recipe、公式與 RawData 對照、NonNumeric DataType；不能信任前端生成的簡化 FormatScript。
- [ ] 實作功能授權、輸入長度/唯一鍵/設備參照驗證及 409 CAS 回應；部署 API/schema/migration 後通知公司端 pull 做 Production 對接。公司端頁未執行 build/test/瀏覽器驗收。

### MTL MLB01 來料 AutoLoader 格式檔設定（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/MTL/來料AutoLoader格式檔設定.md`、`docs/DATABASE_CONNECTION.md` 與本節；公司端已直接查 Oracle DDL、建立 Vue DEV 頁與 API handoff。
- [ ] 先從家用端 SSH/管理連線比對 YMES PostgreSQL live schema、constraints、index 和 migration。新表來源是 `MESTEST.TBLMTLVENDORALSCRIPT`；若缺表，參考 `database/reference/mestest_mtl_autoloader_create.sql` 建 forward migration；不要直接執行 reference SQL 或覆蓋 YMES 擴充欄位。
- [ ] Oracle 結構：PK `MTLFOLDERPATH varchar(400)`；`FORMATSCRIPT`/`RAWDATAFORMATSCRIPT` 是 CLOB；只有 PK index、無 FK。StoreRawData、SendMail NOT NULL DEFAULT 0；DataStamp nullable DEFAULT 0。來源 DDL：`database/reference/mestest_mtl_autoloader_source_ddl.sql`。
- [ ] 實作 `GET /api/material-vendor-autoloader-scripts?mtlFolderPath=&vendorNo=`；兩條件皆精確相等、空白不套條件、依 Folder Path 排序，回傳全部欄位及稽核值。主畫面啟動不自動查詢。
- [ ] 實作 POST/PUT/DELETE `/api/material-vendor-autoloader-scripts`：新增/修改稽核由伺服器設定；StoreRawData 固定為 0；新增/複製的 VendorNo 保持 NULL；Edit 不提供 VendorNo 修改；FormatScript/RawDataFormatScript 使用文字/CLOB 對應型別。
- [ ] PUT/DELETE 加入主鍵及 DataStamp optimistic concurrency；支援舊 nullable `DataStamp`（NULL 與 0 不可混為必然相同），成功修改遞增版本。WinForms Service 傳 DataStamp，但目前檢視的 Core method signature/UPDATE SQL 未看到版本檢查，請核對家用端實際引用的 Industry_Base 版本；規格記有差異。
- [ ] 實作受控 `GET /api/material-vendor-autoloader-scripts/directories` 只回傳伺服器允許目錄，不可讓瀏覽器任意瀏覽 MES Server 檔案系統。供應商選擇沿用 `GET /api/material-vendors`。
- [ ] 實作 Test Item Setup `GET /api/test-recipes?recipeType=MTL_AUTOLOADER`，及 `POST /api/material-vendor-autoloader-scripts/validate`；validate 由 API 承接舊 `Industry_Base.wsSYS.ChkAutoLoaderSetup`。UI DEV 目前僅 CSV/TXT 預覽與簡化檢查；Excel/NPOI、完整欄位轉換/parser 要由 API/後續設定介面補齊。
- [ ] 驗證登入者 `B_MTL AUTOLOADER SETUP` 權限、Folder Path 400、VendorNo 20、Description 255、separators 10、欄位序號、唯一鍵、DataStamp 衝突；逐筆 Delete 應在第一個失敗時停止。此功能無 IssueState/簽核、無 FK，不新增 audit table。
- [ ] 比對並部署 schema/migration/API 後更新規格與本清單，再 push；通知公司端 pull Production API 契約。

### MTL ML104 物料群組資料（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/MTL/物料群組資料.md`、公司端 ML104 區塊及 `docs/DATABASE_CONNECTION.md`。WinForms Form/Service/Core、DEV UI 與兩張表來源已核對。
- [ ] 先比對 PostgreSQL live schema、欄位/constraints/indexes 與 migrations。`tblmtlmaterialgroupbasis`、`tblmtlmaterialgroupdetail` 已出現在既有物料 0013/first-phase reference；若 YMES schema 已有相符結構就沿用。缺主檔才用 `database/reference/mestest_mtl_material_group_create.sql`，缺明細才依 `database/reference/mestest_mtl_master_create.sql` 的 detail 定義建 forward migration；不得盲跑 `IF NOT EXISTS` 或覆蓋 YMES 擴充欄位。來源確認 `materialtype NOT NULL`、`datastamp DEFAULT 0` nullable；既有 schema 差異需用 forward migration 修正。
- [ ] 實作 `GET /api/material-groups?groupNo=`、`POST /api/material-groups`、`PUT /api/material-groups/{groupNo}?dataStamp=...`、`DELETE /api/material-groups/{groupNo}?dataStamp=...`。清單不使用 IssueState；編輯只更新 Description；新增/修改稽核由伺服器設定；DataStamp nullable 必須支援 `dataStampIsNull=true` CAS。
- [ ] 實作 `GET /api/material-groups/{groupNo}/materials` 與 `PUT /api/material-groups/{groupNo}/materials`，body `{materialNos:[...]}` 是整組取代，空陣列清空。以單一交易刪除舊明細、寫入新明細、事件記錄；刪主檔亦須同交易刪明細後刪 header。驗證新增成員存在、MaterialType 相符且 IssueState=2；既有歷史成員若後來不再核准，保持原狀時允許保存，移除後不可重新加入。
- [ ] MaterialType picker 使用 `GET /api/material-types`（不帶 IssueState，對應 WinForms `LoadMaterialType` 全清單）；左側候選物料使用 `GET /api/materials?issueState=2&materialType=` 精確條件。檢查既有 endpoint 的篩選和資料權限。
- [ ] 驗證登入者的 `MTL GROUP` 權限、GroupNo/MaterialType/Description 長度與必填、唯一鍵、DataStamp 衝突；此功能無核准 endpoint。沿用現有伺服器 event log，不建新表。
- [ ] API/schema/migration 部署後更新規格及本清單並 push；通知公司端 pull 最新版接 Production API。公司端 `/YMES/MTL/MaterialGroups` 已完成 DEV 頁。

### MTL ML107 物料標籤對應設定（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/MTL/物料標籤對應設定.md`、公司端 ML107 進度及本節。WinForms Form/Designer、Service/Core、Oracle 結構、Vue DEV 頁與 API 契約已整理。
- [ ] 以家用端 PPK/SSH 比對 YMES live schema 和 migrations。主表 `tblmtllabelmap` 若缺少，依 `database/reference/mestest_mtl_label_map_create.sql` 新增 forward migration；標籤 lookup `tblprdlabelbasis` 若缺少，才依 `database/reference/mestest_prd_label_basis_lookup_create.sql` 建立。若已存在，核對欄位、NULL/default、PK/index 並保留 YMES 擴充欄位；不可盲跑 reference SQL。
- [ ] 實作 `GET /api/material-label-maps?materialType=&materialNo=&labelNo=`，三條件以參數化 contains/LIKE 篩選，主查詢沿用舊 Core 的 `MaterialNo IS NOT NULL`（不加 LabelSource 條件），回傳物料/類別名稱、LabelSource、DataStamp、稽核欄，依 MaterialType/MaterialNo/LabelType 排序。
- [ ] 實作 `GET /api/product-labels?labelSource=5` 讀標籤目錄；LabelSource 必須精確等於 5，回傳 LabelType、LabelNo、FormatFileName、Description、PrinterNo。另沿用 `GET /api/material-types?issueState=2` 及 `GET /api/materials?issueState=2&materialType={exact}` 選擇器；物料 lookup 支援虛擬 `MaterialNo='*'`，不可要求該值存在於物料表。
- [ ] 實作 `POST /api/material-label-maps`：必填 MaterialType/MaterialNo/LabelType/LabelNo、來源固定為 5、長度符合 DDL、API 端設定 Creator/CreateDate、DataStamp 初值 0；複合 PK 衝突回 409。舊 WinForms 可手動輸入 LabelNo，沒有 label-map FK，因此不要要求手打的 LabelNo 必須存在於 label template 表。
- [ ] 實作 `PUT /api/material-label-maps/{materialType}/{materialNo}/{labelType}?dataStamp=`：只更新 LabelNo；WHERE 限定 LabelSource=5 與舊 DataStamp，成功更新 Reviser/ReviseDate 並遞增 DataStamp；nullable DataStamp 需支援 `dataStamp=0&dataStampIsNull=true` 並用 `IS NULL` CAS。版本衝突/不存在回 409/404。實體刪除依複合 UI key 加 LabelSource=5；主 Grid 多筆刪除仍逐筆執行、遇錯停止並回報部分成功。
- [ ] 所有端點檢查登入與 FunctionNo `MTL LABEL MAP BASIS` 權限；不加入 IssueState/核准流程、不新增 Oracle FK 或事件資料表。完成 schema/API 部署後更新規格與 migration index，push 並通知公司端 pull Production API。
- [ ] 公司端頁面 `/YMES/MTL/MaterialLabelMaps` 已建立 DEV UI；Production API 未部署前不得以 localStorage 充當正式資料。

### MTL ML101 物料供應商基本資料（公司端 2026-11-17 交接）

- [x] 2026-12-03 遠端 `"YMES".tblmtlmaterialvendorcontactor` 已以 0170 依來源 DDL 建立空表，postcheck 通過、四服務一致；13 欄、VendorNo／ContactorName 複合 PK、2 NOT NULL、nullable DataStamp DEFAULT 0，不授 app 權限、不匯入業務列。隔離 PG／mock runner 範圍見 [ML101 模組](docs/modules/MTL/物料供應商基本資料.md)。
- [x] schema 備份 `/opt/ymes/backups/ymes-before-ml101-vendor-contactor-0170-Y5ggrWGF.dump` SHA256 `062221beea52883a6f910057e0f14edf7c4f2b9956f221e640fc846c998b1c0e` 已完整解碼並核 hash；尚未還原演練。
- [ ] 既有 `tblmtlmaterialvendor`、vendormap 不重建；原生 BYTE／CHAR、trigger／同版、API、正式 ACL、資料同步與刪除交易仍待核。

- [ ] 閱讀 `docs/modules/MTL/物料供應商基本資料.md`、`docs/DATABASE_CONNECTION.md` 新增段落及本檔公司端進度；WinForms Form/Service、API 契約、Issue 狀態與刪除交易均已記錄。
- [x] 已依 `database/reference/mestest_mtl_material_vendor_source_ddl.sql` 與 `mestest_mtl_material_vendor_create.sql` 唯讀比對；供應商主檔已存在，缺少的連絡人表已由 0170 建立。未對 Oracle 執行 DDL，亦未重建或移除既有 YMES 擴充欄位。
- [ ] 實作 `/api/material-vendors` 及巢狀 `/contactors` API：搜尋/四狀態、CRUD、DataStamp CAS（NULL 版本用 `dataStampIsNull=true`）、批次逐筆刪除、已核准軟刪除、核准 Issue/Job 流程及 contactor 交易；登入及 MTL ML101 權限必須在 API 驗證。
- [ ] 主檔實體刪除須同交易刪除 `TBLMTLMATERIALVENDORCONTACTOR`、`TBLMTLMATERIALVENDORMAP` 對應資料，再刪主檔；正式部署及相關功能仍待完成。
- [x] 2026-12-03 既有物料對應名稱查詢候選已將設備供應商誤用改為物料供應商表；真 controller/repository、隔離 PG 與假認證通過 10 項合成檢查，app-browser 驗同編號、無對應與空清單。此修改尚未正式發行。原 `lower(vendorno)` 若大小寫不同的主檔並存會產生重複列，已請公司端核原生規則，未臆改。
- [ ] 對照規格確認 PostgreSQL 欄位長度、NULL/default、主鍵、API DTO 與 Vue 路徑 `/YMES/MTL/MaterialVendors`；完成後更新規格與 migration/API 部署狀態並 push，通知公司端 pull Production endpoint。

### MTL ML102 物料類別資料（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/MTL/物料類別資料.md`、WinForms Form/Service 規則及現有 MTL API。此功能的 `TBLMTLMATERIALTYPE`、`TBLMTLMATERIALPROPERTY`、`TBLMTLTYPEQCITEM`、`TBLMTLTYPEACCLIMATION` Oracle DDL/空表 CREATE SQL 已在 `mestest_mtl_master_*` reference，並由 0013 建置；先以 PPK/SSH 核對當前 YMES schema/migration，缺表才補 forward migration，不要重建或覆蓋擴充欄位。
- [ ] 實作 `/api/material-types` CRUD/搜尋/四狀態/核准與 DataStamp CAS；新增檢查 `MaterialType` 不可與 `tblmtlmaterialbasis.materialno` 重複；實體刪除在單一交易移除類別屬性、`tblmtltypeqcitem`、`tblmtltypeacclimation` 與主檔，已核准軟刪除為 -1，簽核中拒絕。
- [ ] Property 子功能以 Material=`MaterialType` 操作共用 `tblmtlmaterialproperty`，補 CRUD/MTL PROPERTY Issue 核准及 CAS；不要把 MaterialType 屬性和一般 MaterialNo 記錄混在同一查詢結果。
- [ ] GumHour 以 `tblmtltypeacclimation` 的 `(MaterialType, MaterialNo='*')` 讀寫類別級設定；套用 ACCMin/Max、回冰/ReForzenTimes、再次回溫欄位驗證與 CAS。核准前從系統參數取得 `GumMaterialType`、`MATERIALMULTITIMECTRL`，若屬固晶膠但未設定 GumHour 則拒絕核准；重用 `MTL TYPE` Issue/Job 流程及第一簽核群組通知。
- [ ] 新增 `POST /api/material-types/{sourceMaterialType}/copy`，以單一交易複製類別資料及來源的類別級 GumHour（若存在），重設 IssueState/audit/DataStamp；不複製 Property/QC 明細。GumHour 端點須支援 GET/POST/PUT，新增時 INSERT、更新時 CAS。
- [ ] 完成並部署後更新規格、migration/API 狀態與本待辦，push 後通知公司端 pull。公司端 `/YMES/MTL/MaterialTypes` DEV 頁已建立。

### MTL ML105 物料類別品管項目設定（公司端 2026-11-17 交接）

- [ ] 閱讀 `docs/modules/MTL/物料類別品管項目設定.md`，核對 `TBLMTLTYPEQCITEM`、`TBLMTLQCITEM` 已在 MTL 0013/schema；Oracle DDL/PG CREATE 已在 `mestest_mtl_master_*` reference，沒有新表需建立。
- [ ] 實作 `GET /api/material-types?materialType=`（不帶 IssueState 時回傳全部狀態，MaterialType 前綴搜尋）及 `GET /api/material-types/{materialType}/qc-items`，回傳三種 QC 候選目錄與已指派項目；候選需沿用 QC Attributes、Variables、Group 舊目錄服務。
- [ ] 實作 `PUT /api/material-types/{materialType}/qc-items`，以單次 transaction 取代 Type QC 範本、同步該類別所有物料的 `TBLMTLQCITEM`，依舊程式補齊 `TBLOPQCITEM` 的 `OPNo='IQC'` 項目及異動紀錄；驗證項目存在/唯一性/型別及 MTL ML105 權限。
- [ ] 完成 API 後更新規格與家用待辦、push 並通知公司端接 Production endpoint；公司端 `/YMES/MTL/MaterialTypeQCItems` DEV 頁已建立。

公司端已整理一批可直接接手的來源結構與目錄資料。開始前先 pull 這份清單所在的最新 `main`，並閱讀 `todolist_officepc.md`、`docs/DATABASE_CONNECTION.md`、`docs/MES_MENU_FUNCTION_INVENTORY.md`、OP/MTL 規格及下列 SQL。家用端只負責 DB/API/migration；公司端後續接回 Vue/WinForms 畫面。

1. **系統目錄 migration 0012 已完成**：以 SSH 比對來源 schema，部署可回滾/可重跑 migration，載入 20 Module、601 MES MenuItem、553 Function 並保留 5 筆 YMES 自訂列。模組繁中名稱已核實、API/Web 已部署，瀏覽器已確認三層選單；逐筆自動比較來源與 API 回傳仍待補。
2. **物料 API/schema 主體已完成**：已逐欄核對 8 張表並套用 0013 migration，保留 `tblmtlmaterialbasis` 的 7 個 YMES 欄位、補回 7 個 DEFAULT，建立缺少的 6 張表。Property、QC Item、Vendor Map、GumHour、JSON Import 及主檔交易 API/Vue Production 已部署；app-browser 找到並修正控制器 DI、`tblsysunitbasis`/`tblsyselementbasis` 唯讀授權及投料點 JSON 型別問題，瀏覽器已驗證主檔新增、屬性、QC、GumHour 讀寫。0014 授予必要唯讀權限。公司 Oracle 端仍需核實正式 ValueList、供應商名稱 Join、GumHour 參數來源；CSV/JSON 提交端到端、正式 Excel 範本、`.xls` 預覽及 WinForms 群組寫入規則仍待完成。
   - [ ] 2026-12-04 物料主檔四項寫入 actor 候選 `MasterDataController.cs` SHA `9cdd20868e15bd8004927d11aafa3472e902775f13ce3de7c8ec26c99d6967e8` 要求唯一已認證 identity 的唯一非空 NameIdentifier；真 MVC／假身分／記憶體 repository 42 項與既有 OP104 回歸 23 項通過。app-browser 合成站驗 Name-only 四寫 401、GET 200、合法四寫傳 QA-USER、未認證識別在前仍取已認證身分。尚未驗正式 DB／cookie／Function 與資料範圍授權，尚未部署；其他物料子資料及流程／產品寫入不在本次修正，詳 [物料主檔模組](docs/modules/MTL/物料主檔.md)。
   - [x] 2026-12-03 物料子資料九項寫入的 NameIdentifier 驗證候選完成；真 MVC／真 repository／隔離 PG 假登入 41 項與 app-browser 空匯入 401／200 驗證通過，GET 保持原行為；未部署、不代表其他物料控制器已修。詳 `docs/modules/MTL/物料主檔.md`。
3. **完成作業站延伸 API/schema**：比對 `database/reference/mestest_operation_and_system_create.sql` 內 18 張 OP 表；此批 18 張 OP 表及 3 張系統表的原始 Oracle DDL 在 `mestest_operation_and_system_source_ddl.sql`。YMES 目前作業站僅主檔 CRUD/核准/停用已部署；按 `docs/modules/OP/作業站主檔.md` 實作子表引用、資源、商業規則、參數、QC、Error、SubOP、Import 及交易。
4. **繼續設備功能 API**：設備供應商已完成；設備狀態 GET/options/POST/PUT/DELETE API 與 0016 migration 已部署。公司端已交付兩張來源引用表 DDL、空表 CREATE SQL 與完整繁中 ValueList；家用端需新增 migration、啟用引用檢查並更新 options 標籤。工程群組成員表 TBLUSRUSERGROUP 及設備群組用的兩張 SMD 映射表 Oracle DDL/PG CREATE SQL 已於 2026-11-16 交付；先比對 YMES schema，再完成工程群組與設備群組 API。其他類別、點檢表功能依規格續做。
5. **完成全部第一層模組**：按 `docs/MES_MENU_FUNCTION_INVENTORY.md` 的 ModuleOrder 逐個 FunctionNo/FormName/ExecutionFile，補齊 PostgreSQL 結構、API DTO/驗證/交易及部署。任何來源表缺少 DDL 時，讓公司端透過 PowerShell 直接查 MESTEST 並列出確切表名；不可猜 schema。

每完成一項，更新本檔 checkbox、對應 module spec 與 migration/API 狀態，再 commit/push；不要把連線密碼、Token、SSH 私鑰或 Oracle 連線字串放入文件或 Git。

## SMD SD104 區域基本資料（公司端 2026-11-16 已交接）

- [x] 2026-11-16 家用端比對 YMES：`TBLSMDAREABASIS` 已存在但四項來源 DEFAULT 缺漏；`TBLSMDAREAINVENTORY`、`TBLSMDAREAMAP`、`TBLSMDAREARELATION`、`TBLSMDSMTAREAEQPMAP` 缺表。已透過 `0017_smd_computer_area_api.sql` 補回 DEFAULT 並建立四張空表；未匯入 MES 業務資料。2026-11-27 已完成 SD104 主檔 CRUD/options API 部署；簽核與 layout API 等來源交接，見本檔頂端最新進度。

先讀 `docs/modules/SMD/區域基本資料.md`、`todolist_officepc.md` 的 SD104 區塊及以下 Oracle reference。公司端已有 `/YMES/SMD/Areas` Vue DEV 頁與 SMD 三層 fallback 選單；Production 不使用 localStorage 假資料。

2026-11-27 家用端狀態已更新於本檔頂端：主檔 list/options/CRUD 已部署；下列 API 條目保留來源規格與驗收條件，簽核及 layout 仍待公司端來源交接。依使用者決定，端點只要求登入，暫不做角色／SMD 功能權限檢查。

### Schema / migration

- 新查 Oracle 主表 `TBLSMDAREABASIS`、`TBLSMDAREAINVENTORY`、`TBLSMDAREAMAP` 的 source DDL/PG 空表 SQL：`database/reference/mestest_smd_area_basis_source_ddl.sql`、`mestest_smd_area_basis_create.sql`。
- 區域配置另外使用 `TBLSMDAREARELATION`、`TBLSMDSMTAREAEQPMAP`；其 Oracle DDL/CREATE SQL 在 `database/reference/mestest_equipment_group_smd_source_ddl.sql`、`mestest_equipment_group_smd_create.sql`。先比對 YMES 現況，保留已存在的 YMES 擴充，不重建重複表。
- `TBLSMDAREABASIS` 16 欄、PK AreaNo；AreaType/Class/IssueState/AreaCompose DEFAULT 0 NOT NULL；BackgroundImage BLOB；DataStamp DEFAULT 0 nullable。`TBLSMDAREAINVENTORY` 9 欄、PK `(AreaNo,InventoryNo)`；DefaultInv DEFAULT 0 NOT NULL、DataStamp DEFAULT 0 nullable。`TBLSMDAREAMAP` 6 欄、PK `(BaseAreaNo,ParentAreaNo,ChildAreaNo)`。三表只有 PK unique index，沒有 FK/其他 index。完整欄位見規格與 reference SQL。
- Oracle DATE → PostgreSQL timestamp without time zone；BLOB → bytea。WinForms 表單要求 DepartmentNo 必填，但 Oracle 欄位允許 NULL；資料庫欄位仍照 Oracle，API 做業務驗證。

### API / Service handoff

1. 已部署主檔 API：`GET /api/smd/areas?areaNo=&factoryNo=&issueState=&areaClass=`、`GET /api/smd/area-basis/options`、`POST /api/smd/areas`、`PUT/DELETE /api/smd/areas/{areaNo}`。`POST /{areaNo}/approve` 與 `GET/PUT /{areaNo}/layout`、`GET /{areaNo}/layout-options` 尚待來源 provider／關聯推導交接；實際回應狀態見模組紀錄。JSON camelCase DTO 與 query/body 欄位以 `AreaBasisMaster.vue` 為準。
2. 新增只接受有效的區域類型組合；AreaNo 長度20、AreaName 50、Description 255；編號大寫。AreaNo/AreaName/FactoryNo/Creator/CreateDate 在 DB NOT NULL；DepartmentNo DB nullable 但 UI/API required。一般區域 BaseAreaNo 必填且必須屬於 active Base Area，FactoryNo 從 Base Area 繼承；Base Area 必須選 active Factory。Factory/Department options 不得使用 DEV 假資料。
3. Create 設 IssueState=0、稽核與 DataStamp；Edit 僅 state 0，以 DataStamp compare-and-swap 更新；NULL DataStamp 也要正確 CAS，遞增 `COALESCE(DataStamp,0)+1`。Delete state 0/-1 實體刪除；2 改 -1；1 回 409。實體刪除要 transaction 檢查 `TBLSMDAREARELATION.ContainAreaNo`，若仍有 layout relation 要拒絕。多筆 UI 逐筆請求，錯誤回報完成筆數。
4. Approval 僅接受 state 0，IssueNo=`AREA BASIS`，重用 YMES Issue/Job service：無 Job/Detail 依 WinForms 規則直達 2；有設定轉 1，核准2/退回0。Production 不得照 Vue DEV 直接轉狀態。
5. Layout 必須讀舊 `frmAreaLayout.vb`、`frmNodeDef.vb` 與 `funSaveAreaData`，在 PostgreSQL 同一 transaction 處理 `TBLSMDAREARELATION`、`TBLSMDAREAMAP`、`TBLSMDAREAINVENTORY`、`TBLSMDSMTAREAEQPMAP` 及 `TBLSMDAREABASIS.BackgroundImage`。從節點推導 parent/child area map、top production line、inventory mapping、equipment/equipment group mapping，驗證 ObjectType、唯一鍵、節點尺寸/座標/顏色與 BaseArea 關聯。保存 BaseArea DataStamp 並回傳更新後完整 DTO，前端下一次操作才不會拿舊 stamp。
6. WinForms AddFlow 支援多選/群組、Node Define、完整線型巢狀推導；公司端第一版簡化成可拖曳/數值調整節點與背景圖，尚未聲稱完整 AddFlow 等價。需按來源 Service 完成 API 邏輯並記錄無法逐一等價的部分。`ymes_app` 只授予所需 SELECT/INSERT/UPDATE/DELETE。
7. Schema 比對、migration 0085 權限、主檔 API build/deployment 與正式 app-browser 頁面驗收已完成。公司端 pull 後需在 DEV mock 驗收 UI；approve/layout API 完成前不可標為全功能完成。

## SMD SD105 區域庫房基本設定（公司端 2026-11-16 已交接）

- [x] `TBLSMDAREAINVENTORY` 已由 `0017_smd_computer_area_api.sql` 建立空表，欄位長度/複合 PK 依來源 DDL；SD105 CRUD API 已完成並部署，詳本檔最新 SD105 進度及模組紀錄。

先讀 `docs/modules/SMD/區域庫房基本設定.md` 及上方 SD104 handoff。公司端已有 `/YMES/SMD/AreaInventories` Vue DEV 頁，FunctionNo=`AREA INV MAP`；沒有 IssueState/核准。

- Oracle `TBLSMDAREAINVENTORY` 已由公司端 SD104 直連查 DDL，來源 logical DDL/PG 空表 CREATE 已包含在 `database/reference/mestest_smd_area_basis_source_ddl.sql`、`mestest_smd_area_basis_create.sql`。不要重複建表；先比對 YMES schema/migrations，缺表才新增。
- Table PK 是 `(AreaNo,InventoryNo)`，不是 `(BaseAreaNo,AreaNo,InventoryNo)`；BaseAreaNo 是額外範圍條件。沒有 Oracle FK/其他 index。DefaultINV DEFAULT 0 NOT NULL；DataStamp DEFAULT 0 nullable。完整欄位見來源 SQL。
- 已部署 SMD API：`GET /api/smd/area-inventories?baseAreaNo=`、`POST /api/smd/area-inventories`、`PUT /{areaNo}/{inventoryNo}?dataStamp=`、`DELETE /{areaNo}/{inventoryNo}?baseAreaNo=&dataStamp=`。Base Area 選項沿用並擴充 `GET /api/smd/area-basis/options`；Area/Inventory picker 使用 `GET /api/smd/areas/{baseAreaNo}/layout` 中 ObjectType 0/1 nodes。
- Create 必填 BaseAreaNo/AreaNo/InventoryNo；DefaultINV 僅 0/1；伺服器產生 Creator/CreateDate/DataStamp。Edit 不改 key，只改 DefaultINV，更新 Reviser/ReviseDate 並做 DataStamp CAS（支援 NULL）；Delete 交易內比較 DataStamp 後移除。
- Default=Yes 每一 BaseAreaNo+AreaNo 只能一筆。舊 Edit 曾漏 BaseAreaNo，YMES API 已一致以 Base Area 範圍驗證，避免跨基底區域互相阻擋。
- API 由伺服器產生建立／修改稽核欄位並處理 DataStamp CAS；只要求登入，角色／功能權限依使用者指示暫不實作。`ymes_app` 權限只限必要表級 CRUD。
- DDL 已由公司端 2026-11-16 直查交付，正式表已存在且對齊，不重查、不重建；家用端 API/schema grant/deploy 已完成。等有效 Area 主檔與關聯同步後，再由公司端完成正向 UI 驗收。

## SMD SD106 過帳電腦之區域（公司端 2026-11-16 已交接）

- [x] 2026-11-16 遠端 schema 核對：兩張主明細表已存在且欄位、NULL、型態、PK 符合來源；僅 `DataStamp DEFAULT 0` 漏失。`0017_smd_computer_area_api.sql` 已補 DEFAULT、建立必要 SMD 空表，並授予 `ymes_app` 對 SD106 主明細 CRUD 與 Factory/Area lookup SELECT。備份為 `/opt/ymes/backups/ymes_before_0017_smd_20261116.dump`，mode 600，`pg_restore --list` 驗證可讀。
- [x] SD106 API（查詢、Create、Edit CAS/整組替換明細、Delete、Copy、已簽核工廠與區域 options）已部署至遠端獨立 API 容器；.NET 9 build 成功，`/health/ready` 回 200，未登入 API 路由回 401。登入後 app-browser 讀取與 Production UI 驗收待完成。
- [ ] SMD API 目前僅要求登入；依使用者指示，角色／功能權限暫不實作。PostgreSQL `ymes_app` 的表級權限另按每個端點實際需要最小授權。

先讀 `docs/modules/SMD/過帳電腦之區域.md`。公司端已完成 `/YMES/SMD/ComputerAreas` Vue DEV 頁；Production 僅呼叫 API。

### Schema / migration

- Oracle source logical DDL：`database/reference/mestest_smd_computer_area_source_ddl.sql`；PostgreSQL 空表 CREATE SQL：`database/reference/mestest_smd_computer_area_create.sql`。來源是公司端 PowerShell 5.1 + Oracle.ManagedDataAccess 直連唯讀查詢，不需再問 Oracle 連線資訊，也不要重查。
- `TBLSMDCOMPUTERAREABASIS` 欄位：ComputerNo varchar(20) NOT NULL、FactoryNo varchar(20) NOT NULL、Creator varchar(10)、CreateDate timestamp、Reviser varchar(10)、ReviseDate timestamp、DataStamp numeric(11,0) DEFAULT 0 nullable；PK `(ComputerNo,FactoryNo)`。
- `TBLSMDCOMPUTERAREADETAIL` 欄位 ComputerNo/FactoryNo/AreaNo varchar(20) 均 NOT NULL；PK `(ComputerNo,FactoryNo,AreaNo)`。兩表只有 PK unique index，沒有 Oracle FK/額外 index。不要新增來源不存在的 FK/index。
- 先逐欄比對 YMES schema、migration 及現有 API；表可能已在 first-phase schema，缺表/欄位才新增 forward migration，保留 YMES 擴充欄位。first-phase reference 已按來源補 ComputerArea DataStamp DEFAULT 0；不要把空表 SQL 當作可直接上線 migration。

### API / 業務規則

1. SMD API：`GET /api/smd/computer-areas?computerNo=&factoryNo=` 回傳主檔及 `areas: string[]`；`POST /api/smd/computer-areas` 新增主檔與區域明細；`PUT /api/smd/computer-areas/{computerNo}/{factoryNo}?dataStamp=` 依 CAS 更新稽核並整組替換明細；`DELETE /{computerNo}/{factoryNo}` 同交易先刪明細再刪主檔；`POST /computer-areas/copy` body `{fromComputerNo,fromFactoryNo,toComputerNo}` 以複合鍵複製。
2. 新增/修改至少選一個 Area。Factory 必須為 IssueState=2；Area 必須屬於該 Factory 且 IssueState=2、AreaClass=0。選項可沿用 `GET /api/smd/area-basis/options` 及 `GET /api/smd/areas?factoryNo=&issueState=2&areaClass=0`。其中 `factories` 選項需含 `factoryNo, description`（並保留 SD104 使用的 `factoryName`）；WinForms 查找視窗顯示 FactoryNo/Description。所有端點驗證登入與 SMD 權限及欄位長度。
3. Add/Copy 由 API 設 Creator/CreateDate；Edit 設 Reviser/ReviseDate/DataStamp。DataStamp nullable/default 0，CAS 要處理 NULL 並以 `COALESCE(datastamp,0)+1` 遞增。主檔與全部明細新增/修改/刪除/複製都要 transaction。
4. 舊 Core 的 CopyComputerArea 只按 FromComputerNo 查來源，未指定 FactoryNo；舊資料表是複合 PK。新 API 以 `(fromComputerNo,fromFactoryNo)` 明確鎖定來源，拒絕重複目標鍵。
5. wsSMD Edit 傳入 DataStamp，但本 checkout 的 `clsSMDBasis.EditComputerArea` 簽章沒有此參數，舊 Core SQL 沒有 CAS。新 API 補足 CAS/audit，不照搬舊缺漏。UI Delete 多選逐筆請求，首錯停止並回報已完成筆數。
6. DDL 與 API 規格已交付；家用端完成 schema/migration/API 並部署後通知公司端 pull，對接 Production 驗收。

## SMD SD101 工廠基本資料（公司端 2026-11-16 已交接）

先讀 `docs/modules/SMD/工廠基本資料.md` 及公司端 SD101 區塊。公司端已完成 `/YMES/SMD/Factories` Vue DEV 頁，FunctionNo=`FACTORY BASIS`；Production 只呼叫 API。

- Oracle `TBLSMDFACTORYBASIS` 已由公司端在 2026-11-16 EP303 DDL 查詢中直連查得。Oracle source logical DDL、PostgreSQL 空表 CREATE SQL 已在 `database/reference/mestest_carrier_basis_dependencies_source_ddl.sql`、`mestest_carrier_basis_dependencies_create.sql`，first-phase bootstrap 已含表；不要重查或建立重複 CREATE SQL。
- 欄位：FactoryNo varchar(20) NOT NULL PK、Description varchar(255)、Creator varchar(10) NOT NULL、CreateDate timestamp NOT NULL、IssueState numeric(1,0) DEFAULT 0 NOT NULL、FabCode varchar(10)、FactoryName varchar(50)、Reviser varchar(10)、ReviseDate timestamp、DataStamp numeric(11,0) DEFAULT 0 nullable。只有 PK unique index，沒有 Oracle FK/額外 index。
- 已完成 YMES live catalog/schema 核對；表及欄位已存在且符合來源，不需 CREATE migration。僅 migration 0083 授予 `ymes_app` 本表 CRUD。DATE 對應 timestamp without time zone。
- API：`GET /api/smd/factory-basis?factoryNo=`（大小寫不敏感包含查詢、空值回全部）、`GET /api/smd/factory-basis/options` 回 `{factoryNameEnabled}`、POST `/api/smd/factory-basis`、PUT `/{factoryNo}?issueState=0&dataStamp=`、DELETE `/{factoryNo}?issueState=&dataStamp=`、POST `/{factoryNo}/approve` body `{issueState:0,dataStamp}`。DTO/回應依規格與 `FactoryBasisMaster.vue`。
- 所有端點要求登入；現階段不做角色或 SMD 權限判斷。FactoryNo 必填唯一。只允許 IssueState=0 修改；DataStamp nullable 要 CAS 並以 COALESCE(DataStamp,0)+1 更新。伺服器產生 Creator/CreateDate/Reviser/ReviseDate。Delete 僅狀態 0、2、-1 可實體刪除，狀態 1 回 409。
- Approve IssueNo=`FACTORY BASIS` 目前安全回 503，不改 IssueState。Function Catalog 顯示需要簽核，但 YMES 尚無經核實的 Issue/Job provider 或關聯映射；等公司端提供來源 provider、必要 DDL、核准/退回與通知規則後再完成。Production 不得使用 DEV 直接改狀態。
- `options.factoryNameEnabled` 目前讀取環境設定 `YMES_IC_FT_PKG_ENABLED`，正式值預設 `false`；公司端需補核 `funLoadSysActiveModule("IC_FT_PKG")` 實際設定來源後，再接正式設定。主 Grid 只有啟用時顯示 FactoryName，定義表單仍有欄位。舊 WinForms 清空 FactoryName 不會清除資料，Vue 延續此語意。
- 舊 ws/Core 有不同版本的 DataStamp/audit 方法簽章；實作以規格明確定義的 CAS/登入稽核為準，不沿用舊簽章差異。
- schema、CRUD API 與本次部署已完成；待簽核來源與 IC_FT_PKG lookup 仍請公司端交付。公司端 pull 後可接 Production UI；正式資料列目前 0 筆，不可用正式資料做 CRUD 測試。

## SMD SD103 儲位基本資料（公司端 2026-11-16 已交接）

先讀 docs/modules/SMD/儲位基本資料.md。公司端完成 /YMES/SMD/Locators Vue DEV 頁與 FunctionNo=LOCATOR BASIS。Oracle 原始 DDL 和 PostgreSQL 空表 CREATE SQL 為 database/reference/mestest_smd_locator_basis_source_ddl.sql、mestest_smd_locator_basis_create.sql；first-phase bootstrap 已校正。

- Oracle table 為 TBLINVLOCATORBASIS，複合 PK (InventoryNo, LocatorNo)，無 FK/額外索引。欄位、NULL/default 以 CREATE SQL 為準；IssueState DEFAULT 0 NOT NULL，Capacity NUMBER(12,4) DEFAULT 0 nullable，DataStamp NUMBER(11,0) DEFAULT 0 nullable。
- 已查 YMES live schema：表已存在且符合來源，migration 0017 已修正 IssueState、Capacity、DataStamp 預設值；migration 0084 僅授予 ymes_app 此表 CRUD，不刪資料、不重建表、不加 Oracle 沒有的外鍵。
- API：GET /api/smd/locator-basis?inventoryNo= 以 InventoryNo 完全相等比對，回傳四狀態並按複合鍵排序；GET /api/smd/locator-basis/options 回 { approvedInventories: [{ inventoryNo }] }，由既有 TBLINVInventoryBasis 篩 IssueState=2、distinct InventoryNo。POST /api/smd/locator-basis；PUT /api/smd/locator-basis/item?inventoryNo=&locatorNo=&issueState=0&dataStamp=；DELETE 同路徑並帶實際狀態/DataStamp；POST /api/smd/locator-basis/item/approve?inventoryNo=&locatorNo=&issueState=0&dataStamp=。
- POST 設 Creator/CreateDate、IssueState=0。PUT UI 只允許狀態 0，鍵不可改；空白 LocatorName/Capacity/Description 在舊 WinForms 代表不送欄位，故 Edit 不清除舊值。Capacity 必須 >=0，最大 NUMBER(12,4) 範圍。
- DELETE 狀態 0/-1 實體刪除、狀態 2 轉 -1 並更新 Reviser/ReviseDate/DataStamp、狀態 1 回衝突。Approve IssueNo=INV LOCATOR 目前因缺已核實的 Issue/Job provider 映射而回 503、不改資料；公司端提供來源 provider／DDL 與核准退回規則後再完成。多筆 UI 逐筆請求，第一個失敗即停止。
- 所有 API 驗證登入；目前依使用者決定不檢查角色或 SMD 權限。DataStamp nullable 必須 CAS，以 COALESCE(datastamp,0)+1 遞增。若家用端已擴充 YMES 欄位，保留擴充內容。
- Production API 已完成並部署；正式 app-browser 清單與已核准 Inventory 選項皆為空。未新增正式測試列；待來源資料同步後再驗寫入正向操作。公司端 pull 後需驗 Production 接線並在 DEV mock 完成各按鈕操作。

## 公司電腦目前交付

- Vue 主選單以三層 Module → Menu Group → Function 呈現；正式資料 API 不得把設定分類與主檔功能壓成兩層。
- UI 使用登入 Cookie 呼叫 `GET /YMES/API/api/navigation/menu-tree`。
- 2026-11-14 已套用 0012 migration，YMES 正式目錄匯入 MES 來源 20 個 Module、601 筆 MenuItem、553 筆 Function，保留 5 筆 YMES 既有分類列；全量模組中文名稱 API/Web 已部署，app-browser 已確認三層選單可載入。完整來源目錄見 docs/MES_MENU_FUNCTION_INVENTORY.md。
- 每個選單項目都有對應圖示；側欄收合時僅顯示圖示。
- 選單中尚未遷移的 FunctionNo 會明確標示，避免使用者誤以為功能已可操作。
- Vue 開發用設備設定選單已依 WinForm 補列七個項目；設備設定的 Oracle MenuNo/FunctionNo 已可由完整來源目錄核對，尚待逐功能整合至正式 API。供應商及工程群組 Vue 頁使用 Development 假資料，功能規格入口：docs/MODULE_REPLICATION_SPEC_INDEX.md。
- 公司電腦先以 Development 本地假資料完成 WinForms UI 與互動，不呼叫假 API；假資料頁會顯示提示並存於瀏覽器 localStorage。Production 僅呼叫正式 API，不能啟用假資料。

## MES 資料庫 CREATE SQL

- 已附實際 MES Oracle `MESTEST` 資料字典轉出的 PostgreSQL 建表 SQL：[`database/reference/mestest_first_phase_create_tables.sql`](database/reference/mestest_first_phase_create_tables.sql)。
- 這份 SQL 包含 75 張第一階段主檔相關表，以及 TBLSYSMODULE、TBLSYSMENUITEM、TBLSYSFUNCTION 三張系統選單/功能目錄表；目標 schema 為 YMES，不包含任何 MES 業務資料。
- 三張系統選單/功能目錄表的 MESTEST 原始 DDL 已查；Oracle 目錄清單、ModuleOrder、MenuItem、FunctionNo、FormName、ExecutionFile 見 docs/MES_MENU_FUNCTION_INVENTORY.md。2026-11-14 已透過 0012 migration 載入完整目錄；YMES 另保留 5 筆不屬於 Oracle source seed 的舊選單列。
- 本次另附作業站與系統選單來源 DDL/空表 CREATE SQL（18 張作業站相關表 + 3 張系統表），以及物料 8 張來源 DDL/空表 CREATE SQL，見 database/reference/mestest_operation_and_system_*、mestest_mtl_master_*。
- 另附即時 Oracle MESTEST DDL 轉換的供應商表 SQL：[設備供應商 CREATE SQL](database/reference/mestest_equipment_vendor_create.sql)，只含 tbleqpvendor、tbleqpvendorcontactor 結構，沒有業務資料。這兩表不在既有 75 表 SQL 內。
- [x] 2026-11-12 以家用電腦的 PPK SSH 連線，在遠端 YMES PostgreSQL 以單一交易執行此 SQL。確認原有 75 張主檔表已存在，這次建立 `tblsysmodule`、`tblsysmenuitem`、`tblsysfunction` 三張表；YMES schema 共 80 張表（78 張 MES `tbl*` 表及 2 張登入支援表）。
- 本次沒有匯入 MES 業務資料；`tblusruserbasis.password` 維持 `varchar(255)`，以保留現有 PBKDF2 雜湊，不縮回來源 DDL 的 `varchar(50)`。
- 此 SQL 尚未由自動 migration runner 管理。全新資料庫需先執行本檔，再依序執行 `database/migrations/0001` 至 `0004`。

## 優先一：選單、功能目錄與權限 API

- [x] 已依目前 MES Oracle MESTEST 原生 DDL 完成三張系統表的 PostgreSQL 結構轉換，保留欄位名稱、預設值、NULL 設定與主鍵。
- [x] 建立五個既有主檔 module 和功能項，分別對應 EQP/OP/MTL/PRS/PRD；前兩項由 `0008_initial_navigation_seed.sql` 建立，後三項由 `0009_expand_initial_navigation.sql` 增補並已套用遠端。
- [x] 公司端已由 PowerShell 5.1 直接查 MESTEST 系統目錄：20 Module、601 MenuItem、553 Function；518/519 個 MenuType=0 項目有相符 FunctionNo。完整清單與排序交付於 `docs/MES_MENU_FUNCTION_INVENTORY.md`。
- 公司端另產生 `database/reference/mestest_navigation_catalog_seed.sql`，包含 20 Module、601 MenuItem、553 Function 的來源設定 upsert；不含業務資料、不刪除 YMES 既有列。家用端依實際 schema 與五個既有 Vue 路由整合為 0012 migration，另附 rollback。
- [x] 2026-11-14 以 SSH 核對 YMES 遠端實際為 5 Module/10 MenuItem/5 Function；三張表欄位與來源 DDL 相符。migration 前建立並驗證備份 `/opt/ymes/backups/ymes_before_0012_full_navigation_20261114.dump`。
- [x] 0012 migration 可重跑；在交易中鎖定三張目錄表、快照將被覆寫的來源列、記錄由 migration 新增的來源鍵，保留來源外 YMES 列。`0012_full_navigation_catalog_rollback.sql` 可還原 migration 前列並移除 migration 新增列。
- [x] 2026-11-14 以 PostgreSQL 管理者 SSH 套用 0012；目前 `tblsysmodule=20`、`tblsysmenuitem=606`（MES 來源 601 + 保留的 YMES 既有 5）、`tblsysfunction=553`；來源 MenuType=0/1 分別為 519/82，另有 5 筆保留的 YMES 分類列。
- [x] 2026-11-14 以 SSH 核對物料 8 張來源表：現有主表及群組明細相符，缺少其餘 6 張。先備份 `/opt/ymes/backups/ymes_before_0013_mtl_20261114.dump`，再套用 `0013_material_master_schema.sql`。驗證 8 張來源表齊全；主表 7 個預設值均為 0，原 7 個 YMES 擴充欄位保留。
- [x] 公司端已從 Customer/Production/MESClient/mesresource.zh-cht.resources 核實全部 20 個 ModuleNo + Module 繁中顯示名稱；完整對照見 docs/MES_MENU_FUNCTION_INVENTORY.md。TBLSYSMODULE 本身沒有 ModuleName 欄位。
- [ ] 依來源 FunctionNo 對照完整 FormName/ExecutionFile；逐個遷移後才把對應功能導向 Vue/API，未遷移項目保留「尚未遷移」提示。
- [x] 核對 519 個來源 MenuType=0 項目與同 ModuleNo 的 FunctionNo：518 筆相符、1 筆無對應 Function（`PRD / PD_BatchModifyArea`，來源名稱 `XX_PRDBatchModifyArea_THEIL`）。API 保留此來源識別，UI 以尚未遷移狀態呈現；5 筆 YMES 舊分類沒有來源子項，不會出現在 menu-tree。
- [x] 三張 Oracle DDL 沒有 MenuItem→Function 外鍵；目錄保留 `ActiveModule`、`PrivOption`、`IssueOption`、`ExecutionMode` 等來源值。依使用者指示，menu-tree 目前只要求登入、不套用使用者/角色篩選；migration 不修改既有 `weburl`、`privoption`、`issueoption`，不新增/修改角色或登入資料。
- [x] `tblSYSModule` 沒有 `ModuleName` 欄位；API 依 MES 資源檔對應 20 個 ModuleNo 的繁中名稱，完整 mapping 位於 `NavigationRepository`。
- [x] 新增可重複執行的 `0008_initial_navigation_seed.sql` 與 `0009_expand_initial_navigation.sql`；正式選單包含五個既有主檔頁，0009 已套用 YMES 遠端資料庫。
- [x] 實作登入 Cookie 保護的 `GET /api/navigation/menu-tree`，讀取三張 YMES 系統表並回傳 `modules → menuGroups → items` 結構；目前依使用者指示先不套用角色/使用者權限篩選。
- [x] 新增並套用 `0005_navigation_read_access.sql`，僅授予 `ymes_app` 對三張選單表的 `SELECT` 權限。
- [x] API 以 MenuNo 對應 FunctionNo；五個既有主檔選單項均以 MenuNo 對應 FunctionNo。
- [ ] 以 menu-tree API 逐筆核對各 ModuleNo、MenuNo、FunctionNo、順序與原 MES 完全一致；瀏覽器已確認 20 個模組與三層樹可載入，API 目錄筆數待自動比對。ModuleName 顯示使用已核實的完整翻譯表。
- [x] 2026-11-14 以 app-browser 逐一開啟五個既有 Vue 路由並確認頁面/API 無錯誤：`EQP BASIS`、`OP BASIS`、`MTL BASIS`、`PRS BASIS`、`PRD BASIS`；其他功能依舊顯示尚未遷移。

## 優先二：五個主檔的正式資料庫與 API

正式環境主檔 API 由 PostgreSQL provider 提供，Web 只透過 `/YMES/API` 呼叫。五個主檔 API 已覆蓋目前 Vue 頁面提供的 CRUD、核准/停用與產品流程/BOM 操作；舊系統擴充子表、批次匯入及完整 WinForms 業務規則仍需分批遷移。

- [x] 設備主檔 PostgreSQL repository 已部署：設備/Chamber CRUD、核准、停用、DataStamp 衝突控制；欄位依正式 DDL 對齊，移除不存在的「預設伺服器」輸入。
- [x] `0006_equipment_data_access.sql` 已套用，僅授予 `ymes_app` 對設備表的 CRUD 權限。遠端設備表目前沒有業務資料。
- [x] 作業站 CRUD、核准、停用 API 已部署，對應遠端實際存在的 `YMES.tblopbasis`；使用者先前提到 `tblopno`，但遠端 YMES schema 及提供的 CREATE SQL 都沒有此表。SPC 數量門檻欄位不在 `tblopbasis`，已從作業站頁移除，未新增資料庫欄位。
- [x] `0007_operation_data_access.sql` 已授予 `ymes_app` 作業站表 CRUD 權限；遠端作業站表目前沒有業務資料。

- [x] 設備供應商 API/schema：2026-11-14 依 MESTEST DDL 套用 `0015_equipment_vendor_schema.sql`，migration 前備份 `/opt/ymes/backups/ymes_before_0015_equipment_vendor_20261114.dump`；供應商與聯絡人 CRUD、核准、DataStamp、狀態及引用限制 API 已部署。app-browser 驗證新增/修改供應商與聯絡人、重複編號拒絕及 `ES0001` 預設編號；修正新增後清單未更新，並清除測試資料。
- [ ] 設備：`tbleqpequipmentbasis`、Chamber 關係、設備群/工程群組、設備屬性、參數、QC List；支援清單 CRUD、核准/停用、複製、匯入。
- [ ] 設備群組與 SMD：比對 `TBLSMDAREARELATION`、`TBLSMDSMTAREAEQPMAP` 及設備群組 YMES 結構；缺表才建 migration。依規格在新增/移除設備明細時交易同步 SMD 映射；群組刪除保留舊 Service 僅刪明細與主檔、不清 SMD 映射的行為。
- [ ] 設備工程群組：完成 tbleqpengineergroupbasis API CRUD、DataStamp 衝突檢查、複製與成員清單 API；先比對 `ymes.tblusrusergroup`，缺表才依來源 CREATE SQL 建 migration。成員 API 僅操作 GroupType=2、AgentOf=NA 的直接成員；規格：docs/modules/EQP/設備設定/設備工程群組資料.md。
- [x] 設備狀態設定：Production API 與 `0016_equipment_state_api.sql` 已部署；核對 8 欄 YMES schema、恢復來源 DEFAULT，授予 app role 對主檔 CRUD；migration 前備份並驗證 `/opt/ymes/backups/ymes_before_0016_equipment_state_20261114_admin.dump`。app-browser 驗證 Production 清單/options、Create、Apply Update 與 HEX 色碼保留，測試列已清除；修正數字欄位驗證轉型錯誤。DELETE 缺少兩張 MES 引用表時回 503 fail-closed，待公司端來源 DDL 後驗證完整刪除流程。Vue 路由對應來源 `FunctionNo=EQP STATE`（FunctionKey `EP106`）。
- [x] 設備狀態設定來源交付（2026-11-16）：公司端以 PowerShell 5.1 直接查 MESTEST，已確認 `TBLEQPSTATECONTROL`、`TBLEMSEQUIPMENTSTATE` 物件、欄位、NOT NULL、PK、唯一索引；兩張表無額外索引/FK。空表 PG CREATE SQL、Oracle 原始 DDL 在 `database/reference/mestest_equipment_state_references_create.sql` 與 `mestest_equipment_state_references_source_ddl.sql`。`TBLSYSVALUELIST` 正式值/繁中翻譯：StateType 0 系統、1 使用者定義；UtilizationType 0 非稼動、1 稼動。詳見 `docs/modules/EQP/設備設定/設備狀態設定.md`。
- [ ] 設備狀態設定：核對 YMES 實際 schema 後新增引用表 migration 及最小 SELECT 權限；部署後 DELETE 需精確檢查 `tblemsequipmentstate.equipmentstate`、`tbleqpstatecontrol.equipmentstate`、`tbleqpqclistbasis.unvalidaction`，引用回 409、未引用才 204；API options 保持已確認數值，Vue 依資源翻譯顯示繁中，並驗證 Production。
- [x] 公司端於 2026-11-16 以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接查得 MESTEST.TBLUSRUSERGROUP 原始 DDL；6 欄、PK (UserNo, GroupNo, GroupType, AgentOf)、GroupType DEFAULT 0、AgentOf 由 PK 強制 NOT NULL，僅 PK unique index，無其他 index/FK。Oracle DDL 與 PostgreSQL 空表 CREATE SQL 見 `database/reference/mestest_equipment_engineer_group_member_source_ddl.sql`、`mestest_equipment_engineer_group_member_create.sql`。
- [ ] 成員 GET 回傳可配置使用者及 selected；PUT 以交易方式取代指定 EngineerGroupNo 的 GroupType=2 集合，只寫入 AgentOf='NA' 的直接成員；刪除群組時與刪除成員關聯同交易。
- [ ] 作業站延伸資料：群組、屬性、參數、QC、Error/Abnormal、Resource/Area、Business Rule、SubOP；支援匯入。
- [x] 物料頁面 API：使用 `tblmtlmaterialbasis`，支援清單、明細、新增、修改、核准、停用/刪除與資料版本衝突控制；引用物料群組或產品 BOM 時禁止物理刪除。
- [x] 流程頁面 API：使用 `tblprsprocessbasis`，支援清單、明細、新增、修改、核准、版本複製、目前版本切換、停用/刪除及流程圖讀寫/驗證。因來源 Node 型態代碼尚未釐清，流程圖儲存在 YMES 自有 `ym_prsprocess_node`、`ym_prsprocess_edge`。
- [x] 產品頁面 API：使用 `tblprdproductbasis`，支援清單、明細、新增、修改、核准、版本複製、目前版本切換、停用/刪除、產品流程指派及 BOM 讀寫。來源 DDL 沒有這些 UI 關聯表，YMES 自有 `ym_product_process`、`ym_product_bom` 保存新增資料。
- [x] 物料表結構已比對及套用；Production API 已部署屬性、QC Item、Vendor Map、GumHour、CSV 匯入、核准檢查、QC 類別範本複製與子資料交易清理。2026-11-14 app-browser 驗證物料清單/新增、屬性新增與讀回、QC Item 儲存、GumHour 儲存；QA 物料及子資料已清除。
- [ ] 待公司 Oracle 端交付正式 `CountWay`/`CheckLotNo` ValueList、供應商名稱 Join、GumHour 參數來源；Production 匯入逐列瀏覽器測試、正式 Excel 範本、`.xls` 解析及 WinForms 群組寫入語意仍未完成。
- [ ] **物料 Excel 匯入 API 接手**：先讀 `docs/modules/MTL/物料資料匯入.md`。公司 Vue 已讀 CSV/`.xlsx` 第一工作表、依 9 欄順序解析並按物料編號/名稱分組；Production 範本與 legacy `.xls` 仍需 API。
- [ ] 提供 `GET /api/materials/import/template`，回傳正式模板位元組、檔名與原始副檔名；先查 YMES 是否有舊模板附件，若沒有再用相同欄序產生標準 `.xlsx`。
- [ ] 提供 `POST /api/materials/import/preview` multipart `file`，用伺服器 NPOI/相容套件解析 `.xls` 第一工作表，回傳正規化 `rows`（MaterialType、MaterialNo、MaterialName、PutInPlace、CountWay、CheckLotNo、UnitType、UnitNo、ERPUnitNo）；限制檔案大小/列數，並回覆欄位錯誤。
- [ ] 核對外部 `DataImporter.MaterialDataImport.MaterialDataChecker` 的多列/重複 MaterialNo 語意與交易邊界。現有 `POST /api/materials/import` 每筆呼叫 CreateMaterial，不能直接視為 WinForms 每個 `(MaterialNo, MaterialName)` 群組呼叫一次 checker 的等價行為；按規格調整群組 payload 或回傳逐列結果。
- [ ] 核實 `ERPUnitNo` 在舊 checker 的驗證/儲存用途；目前 `MaterialImportRowRequest` 未接收此欄位，不能默默丟棄。若正式匯入需要存資料，先從公司端取得欄位 DDL 再補 CREATE SQL/migration；若只用於驗證，記錄其去向。
- [ ] Production 匯入 API 目前同步、無法取消；若要求完整保留 WinForms 背景進度/取消，提供工作狀態/取消 API 並確保取消代表尚未執行列不再寫入。若先簡化，Production UI 應顯示伺服器處理中，不顯示可取消按鈕。
- [ ] 遷移流程 APS 等擴充欄位/關聯及匯入功能，並與舊系統 Node 編碼及 XML 規則比對。
- [ ] 遷移產品 OP、屬性及其他舊系統關聯；跨表商業規則仍需對照 WinForms/Service 實作。
- [ ] 所有新增/修改/核准/刪除端點均驗證 IssueState、DataStamp、引用限制與舊系統業務規則；正式環境不得使用 Fake provider。
- [ ] 把五份主檔及產品流程整合的舊表欄位、PK/UK、型態、索引與正式 DDL 對齊；目前精簡資料字典中的推測欄位不可直接當正式 schema。

## 優先三：其餘第一層 Module 與功能

- [ ] 以正式 `tblSYSModule`/`tblSYSFunction` 選單清單作為盤點基準，為每個 FunctionNo 對照舊 WinForms FormName/ExecutionFile、WebService、核心類別、查詢/寫入資料表及權限。
- [ ] 依第一層 Module 分批新增 PostgreSQL schema/migration、Contracts DTO、API、交易/驗證與 Vue 功能頁；公司電腦先以假資料完成每個功能頁的查詢條件、欄位、按鈕、表單與互動；同批交付給家用電腦的 API 契約與依 Oracle 核實的 CREATE SQL 再由家用電腦完成正式 API/schema。
- [ ] 每一批完成後更新遷移清單：ModuleNo、FunctionNo、WinForms Form、API 路徑、Table、UI 狀態（未開始/進行中/完成）及驗收結果。
- [ ] 未完成的功能維持明確的「尚未遷移」狀態；沒有 API 支援的功能不得以靜態假資料回報成功。

## 優先四：整合與部署

- [x] Web/API 分開執行於同一台 Server：Web `/YMES`、API `/YMES/API`。同步修正遠端 Nginx 過期設定，主檔頁不再送到舊 18090 MVC 容器，改由目前 Vue Web 18089 提供。
- [x] Production 已使用 PostgreSQL provider；Development Fake 僅供本機預覽。
- [ ] 完成資料 migration/匯入、備份還原、錯誤紀錄與部署設定；憑證、連線字串、`.env.local`、私鑰不得提交 Git。
- [ ] 部署前確認 API 權限、Cookie、HTTPS、CORS/同源反向代理與正式環境設定。

## 驗收完成條件

- 登入後可從 API 取得與舊 WinForms 一致的全部第一層 Module 及三層選單名稱/順序/權限。
- 每個 FunctionNo 都有明確的遷移狀態；標記完成的項目有對應 Vue 頁面、API 與正式資料表，不使用假成功流程。
- 生產資料操作經 API 完成；Web UI 不直接連資料庫；Production 不使用記憶體 Fake provider。
- 主要 WinForms 業務規則、狀態轉換、跨表交易及引用限制已由 API 實作並記錄。

## 2026-11-12 遠端瀏覽器檢查

- [x] `https://yakuyama.com/YMES/` 登入正常；正式區主選單預設折疊。
- [x] 從選單進入設備主檔及作業站主檔，兩頁查詢 API 均回應正常；目前資料表為空，顯示 0 筆。
- [x] 2026-11-12 已套用 migration 0010、0011，重建 YMES API/Web，正式選單資料回傳三層：模組 → 設定 → 主檔功能。
- [x] 瀏覽器確認五個模組與對應主檔頁均能載入；設備、作業站、物料、流程、產品查詢 API 均回應正常，目前各表 0 筆。
- [x] 側欄收合時只顯示選單圖示；側欄展開後仍是三層結構，模組預設收合。
- [x] 首次線上檢查發現設備路由重複映射而回 500；移除重複映射後重建 API，設備頁重查正常。修正已推送至 GitHub `main`，commit `a080a3b`。
- [x] 五個主檔 Production PostgreSQL API 已部署；流程圖與產品流程/BOM 關聯使用 YMES 自有延伸表。
- [x] 設備與作業站新增表單空白送出都會擋下必填欄位。
- [ ] 正式區沒有業務資料可供修改、核准或刪除；本次未寫入測試資料，因此上述寫入流程尚未做資料庫端到端驗收。
- [x] API readiness、Web route 和遠端容器 health check 均回應正常；Nginx 已由過期的 18090 MVC 路由改為 Vue Web 18089。

## 設備設定：設備類別資料（公司電腦交接）

先閱讀 docs/modules/EQP/設備設定/設備類別資料.md、docs/DATABASE_CONNECTION.md 與下方 CREATE SQL，再開始 API/schema。連線憑證只從家用電腦既有安全設定取得，不寫入 Markdown/Git。

- [ ] 先查 YMES ymes schema 是否已存在下列五表；逐欄比對既有結構，未存在才執行 database/reference/mestest_equipment_type_create.sql：tbleqpequipmenttype、tbleqpequipmenttypeacctype、tbleqpequipmenttype_picture、tbleqpequipmentproperty、tbleqpconsumebasis。
- [ ] 本檔是公司電腦從 MES Oracle MESTEST 原始 DDL 轉換的 PostgreSQL 空表 CREATE SQL，沒有匯入業務資料。IF NOT EXISTS 不會修正已存在表的錯誤欄位。
- [x] 公司端已從 WinForms/Service 確認配件選項來源為 MESTEST.TBLEQPACCESSORYTYPE，並以 PowerShell 5.1 + ODP.NET 取得原始 DDL、9 欄 nullable/default、PK/索引/FK；來源與空表 PostgreSQL CREATE SQL 已交付。
- [x] 家用端核對缺表後以 0158 在遠端建立空的 `YMES.tbleqpaccessorytype`，postverify 通過，四個既有服務身分一致且 API／Web 健康；`ymes_app` 未授本表權限。備份與限制見 [配件類別模組](docs/modules/EQP/配件/配件類別資料.md)，不得重跑 0158。
- [ ] ACC Type options 仍須依舊 Service 篩 IssueState=2、AccessoryType 非空，並確認正式 API 與必要權限；source trigger 清單及 BYTE／CHAR／charset 待公司端補證。
- [ ] 家用端唯讀比對 `tblsyselementbasis` YMES live 結構與公司端 source-confirmed Oracle DDL／first-phase CREATE-only reference（詳 [SS302](docs/modules/SYS/特性設定_SS302.md)）；此處 bootstrap 草稿已改為來源欄位/default，但 Oracle `VARCHAR2` BYTE／CHAR 語意仍待確認。ValueList 實際選項與正式 label 未交付前，不可把 DEV label 用於 `/api/system/elements?elementType=1`。
- [ ] EP103 Vue 工程群組選擇器依賴共用 `GET /api/equipment/engineer-groups`，回傳 `engineerGroupNo`、`engineerGroupName`；與 EP102 群組清單 API 共用，不另建表。
- [ ] 實作設備類別清單/查詢、新增、修改、複製、刪除及核准 API。修改/核准/刪除使用 DataStamp；EDIT 僅 IssueState=0，核准僅 0，刪除只接受 0/-1/2，並沿用舊 Service 的引用檢查。
- [ ] 核實並實作 wsEQP.ApproveEquipmentType 對簽核 Job/Detail 的流程；無待簽工作可直接到 2，有簽核流程先到 1，再依結果到 2 或退回 0。
- [ ] ACC Type API：可選配件目錄查詢、既有關聯查詢、完整集合取代；在交易內同步 tbleqpequipmenttypeacctype。COPY 僅複製舊 clsEQPBasis.AddEquipmentType 明確複製的 ACC 關聯。
- [ ] Consume API：依規格驗證數量、容許量與週期關係，CRUD 以 (EquipmentType, ConsumeNo) 為鍵。
- [ ] Property API：依舊按鈕把設備類別編號映射至共用表 tbleqpequipmentproperty.equipment；預設查 IssueState=0；更新/刪除檢查 DataStamp。回傳屬性定義名稱與舊 ValueList 一致。
- [ ] 圖片庫 API：列舉、預覽（目前 Vue 契約為 { dataUrl }）、新增/更新 multipart pictureBody、刪除；確認被類別引用時拒絕刪除，限制 MIME/檔案大小並授權呼叫者。
- [ ] 設備類別範本 API：GET /api/equipment/types/import/template 回傳正式 .xlsx 範本；POST /api/equipment/types/import/preview 解析舊 .xls 第一工作表並回傳 distinct EquipmentType/EquipmentClass 結果列。
- [ ] 設備類別匯入工作 API：POST /api/equipment/types/import/jobs 接收 .xls/.xlsx multipart，沿用第一工作表固定 8 欄欄序、略過第 1 列標題、使用登入者 UserNo，依 EquipmentType 分組呼叫/重建 EquipmentTypeDataChecker；回傳 jobId/status/progress/results。
- [ ] 實作 GET /api/equipment/types/import/jobs/{jobId} 供進度與每個 EquipmentType/EquipmentClass 的 Message 輪詢；POST /api/equipment/types/import/jobs/{jobId}/cancel 合作式取消，保留已完成的逐類別結果。需把部分成功、失敗原因與是否已寫入正式表說清楚，不可只回 HTTP 成功。
- [ ] 以正式 PostgreSQL migration 管理實際要新增的 schema/索引/權限；授予 ymes_app 最小必要權限，所有多表修改使用交易。Production 禁用 Fake provider。
- [ ] API 完成後由公司電腦連 Development 假資料 UI 做契約對接，再由家用電腦完成 API/資料庫驗證；同步回寫規格與本清單。不要提交連線字串、密碼、Token、私鑰。
## 設備設定：設備群組資料（公司電腦交接）

先閱讀 docs/modules/EQP/設備設定/設備群組資料.md、docs/DATABASE_CONNECTION.md 與 database/reference/mestest_equipment_group_create.sql。此 SQL 建立已由 MES Oracle MESTEST 核實的兩張空表，不含業務資料；執行前先核對 YMES schema 既有結構。

- [ ] 確認 YMES 已有 tbleqpgroupbasis、tbleqpgroupdetail；缺表才執行單表 CREATE SQL。第一階段 bootstrap 也已含兩表，Oracle 核實後的欄位來源註解已校正。
- [x] 公司端已查得 TBLSMDAREARELATION、TBLSMDSMTAREAEQPMAP 原始 DDL、欄位/NULL/PK/索引/FK，交付 `database/reference/mestest_equipment_group_smd_source_ddl.sql` 與 `mestest_equipment_group_smd_create.sql`。
- [x] 公司端已完成 EP105 設備群組 Vue 頁 WinForms Apply/稽核 UI 與 Development preview 隔離；家用端仍只接手本節 schema/API/SMD migration，不需新增表規格。
- [ ] 實作設備群組清單、CRUD、核准/刪除 API：IssueState 0 才可修改；核准只允許 0，依 IssueNo EQP GROUP BASIS 啟動簽核；刪除只接受 0/-1/2，傳 DataStamp。
- [ ] 新增 API 實作 ChkObjectForSMDLayout(EquipmentGroup,4)：歷史 helper 會拒絕已存在於 `tblSMDAreaBasis.AreaNo`、`tblEQPEquipmentBasis.EquipmentNo` 或 `tblINVInventoryBasis.InventoryNo` 的同值編號。此 helper 本體在 `modKC.vb` 是註解版本；若家用端有目前部署的 active helper，先比對錯誤訊息與例外行為。
- [ ] 實作群組明細與可加入設備端點。可加入清單限定 IssueState=2、ChamberFlag=0、尚未出現在任何 group detail；新增前由 API 再次以交易/鎖定檢查設備跨群組唯一性。
- [ ] 明細新增/刪除只允許父群組 IssueState=0；要同步 TBLSMDSMTAREAEQPMAP 的情況依 TBLSMDAREARELATION ObjectType=4 判斷。
- [x] 公司端已從 clsEQPBasis.DelEQPGroupBasis 確認舊行為：同一批刪 group detail 與 group basis，不刪 TBLSMDSMTAREAEQPMAP；API 保留此相容行為。
- [ ] 核對並授予 ymes_app 對設備群組主從表與 SMD 映射表的最小讀寫權限；缺表時以已交付來源 SQL 建 migration。正式 API 不使用 Fake provider。
- [ ] 公司電腦完成 UI/API 契約對接後，回寫遷移規格及本清單；不要提交連線字串、密碼、Token、私鑰。

## 設備設定：設備狀態設定（公司電腦交接）

先閱讀 `docs/modules/EQP/設備設定/設備狀態設定.md`。主表與 CRUD/options API 已由家用端部署；本次公司端只調整 Vue UI/互動，不新增 schema 或 API。

- [x] 設備狀態主表 `ymes.tbleqpstatebasis` 已存在；migration `0016_equipment_state_api.sql` 恢復 Oracle 確認過的 DEFAULT，且 API GET/options/POST/PUT/DELETE 已部署。
- [x] StateType 0/1、UtilizationType 0/1 與繁中標籤已由公司端唯讀核對 MESTEST ValueList/資源檔；API options 保留上述值。
- [x] API DTO/Apply HEX 保留行為、ARBG signed integer、User Define 0–10 限制已記錄於規格；前端改為只在 Development preview 使用假資料。
- [x] 兩張刪除引用表 Oracle 原始 DDL 與 PostgreSQL 空表 CREATE SQL 已交付：`database/reference/mestest_equipment_state_references_source_ddl.sql`、`database/reference/mestest_equipment_state_references_create.sql`。
- [ ] 在 YMES 實際 schema/migrations 比對 `tbleqpstatecontrol`、`tblemsequipmentstate` 與 `tbleqpqclistbasis.unvalidaction`；對已存在資料表保留額外欄位，只有缺少且 API 必須時新增 forward migration。
- [ ] 給 `ymes_app` 對引用來源最小 SELECT 權限；migration/權限完成後移除 DELETE fail-closed 503，精確檢查三個來源，引用回 409、無引用回 204。
- [ ] 部署後驗證引用狀態阻擋及未引用刪除；將結果回寫規格與本待辦。不得提交連線字串、密碼、Token 或私鑰。
## 設備設定：設備點檢表設定（公司電腦 UI 已交付；家用端待 API）

先閱讀 docs/modules/EQP/設備設定/設備點檢表設定.md 與 database/reference/mestest_equipment_qclist_create.sql。SQL 來自 MES Oracle MESTEST 原始 DDL，轉為 PostgreSQL 空表結構，不含 MES 點檢主檔/明細資料。

- [x] 公司端已依 WinForms Form/Designer/Service 補齊 Vue DEV UI：主從清單、Add/Edit/Copy/Delete、明細新增/修改/多選刪除/排序、Confirm/Close/Apply、稽核欄位與作用列刪除行為；本輪無新表或新 DDL。
- [ ] 確認 YMES ymes.tbleqpqclistbasis、ymes.tbleqpqclistdetail 是否已存在；逐欄比對後，缺表才套用參考 SQL。第一階段 bootstrap 已按 Oracle DDL 補上 AFTEREVENTQC DEFAULT 0、DATASTAMP DEFAULT 0、INPUTDATACOUNT DEFAULT 1。
- [ ] 實作 GET /api/equipment/qc-lists（qcListNo 查詢、QCListNo 排序）、GET /api/equipment/qc-lists/{qcListNo}/items（QCOrder 排序）。
- [ ] 實作 GET /api/equipment/qc-lists/options；QCType 只回 0「開始生產時點檢」和 2「手動點檢」（已由公司端唯讀核對 MESTEST ValueList/繁中資源），設備狀態選項依 YMES 設備狀態主檔；-1 顯示「不動作」。
- [ ] POST /api/equipment/qc-lists 新增主檔及完整明細；PUT /api/equipment/qc-lists/{qcListNo} 使用 DataStamp 樂觀並行檢查並完整取代明細；DELETE 同交易刪除明細與主檔。任何多表寫入需由一個 PostgreSQL transaction 保證原子性。
- [ ] 伺服器驗證與 WinForms 一致：編號/名稱必填；編號與名稱長度 100；QCType、UnValidAction 必填；至少一項；QCOrder 依序且不超過 NUMBER(2,0)；CheckItem 不可重複且最多 1000；Type 0 StdValue 數字必填；Type 1 至少一個邊界、各自為數字、雙邊界時最大值大於最小值、空邊界存星號；InputDataCount 1–10；方法/標準最多 100。
- [ ] AfterEventQC 只允許 QCType=0；其他類型強制 0。DataStamp 不符回 409；欄位驗證回 400；不存在回 404。
- [ ] 確認既有 YMES 外鍵/點檢排程使用關係與 legacy delete 的影響；Oracle 原表 DDL 未宣告主從 FK，legacy Service 的 delete 會明確刪主檔和明細。
- [ ] Production API 完成後以公司電腦 DEV UI 對接；同步更新規格與本待辦，不能提交密碼、Token、連線字串或私鑰。

## 設備資料：載具分類資料 EP301（公司端 UI 與 Oracle DDL 已交付）

- [x] 家用端已於 2026-12-02 以 0156 完成遠端 `"YMES".tbleqpcarriercategory` 空表建立及 postverify；未授 app 權限，正式 API 待完成。事前備份 `/opt/ymes/backups/ymes-before-ep301-0156-RUnqEvDt.dump`，SHA-256 `0bb09873c89e67aae571ff016c5cfd0d3665d85b4e98a6a1e6316bf899c0e179`，完整解碼驗證但未還原演練。四個服務身分不變、API／Web healthy；來源 trigger／BYTE-CHAR 語意及字元集仍待確認，勿重建。

先讀 `docs/modules/EQP/載具/載具分類資料.md`、`docs/DATABASE_CONNECTION.md` 及下列 PostgreSQL CREATE SQL。Oracle DDL 由公司電腦以 PowerShell 5.1 + ODP.NET 直接唯讀查得，不含 MES 業務資料。

- [x] 公司端已對照 `frmCarrierCategory` / `frmCarrierCategoryDef`、`wsEQP`、`clsCarrierBasis`；Vue DEV UI、Function route 與逐筆 API 契約已交付。
- [x] 公司端已查得 MESTEST.TBLEQPCARRIERCATEGORY 8 欄、PK、唯一索引、NOT NULL/default；Oracle source DDL 與 PostgreSQL 空表 CREATE SQL 為 `database/reference/mestest_carrier_category_source_ddl.sql`、`database/reference/mestest_carrier_category_create.sql`。IssueState DEFAULT 0 NOT NULL；DataStamp DEFAULT 0 nullable；無 FK/額外索引。
- [ ] 核對 YMES `ymes.tbleqpcarriercategory` 既有欄位/NULL/DEFAULT/PK/index 與 migration；缺表才依 `mestest_carrier_category_create.sql` 新增 migration，保留任何額外 YMES 欄位。
- [ ] 實作 GET `/api/equipment/carrier-categories?issueState=&carrierCategory=`，狀態限 -1/0/1/2、CarrierCategory 部分符合、排序；回傳稽核欄位及 DataStamp。
- [ ] 實作 POST 新增與 PUT 修改；CarrierCategory Trim/ToUpper、必填、最多 50，Description 最多 255；新增設定 IssueState=0/Creator/CreateDate/DataStamp=0；Edit 只允許 IssueState=0 並做 DataStamp 比對。
- [ ] 實作 DELETE：IssueState 0/-1 實體刪除，2 改成 -1 並更新 Reviser/ReviseDate/DataStamp，1 拒絕。舊服務雖只對狀態更新檢查 DataStamp，新 API 建議刪除兩種分支都做並行檢查；API 每筆操作保持原子。
- [ ] 實作 POST `/{carrierCategory}/approve`：只接受狀態 0 並檢查 DataStamp。舊 `wsEQP.ApproveCarrierCategory` 依 EQP Issue/Job 設定，無簽核工作可直接轉 2；有 Job 則建立簽核主檔並轉 1、簽核完成轉 2、退回轉 0，並通知第一簽核群組。Production 不可把 DEV 0→2 的簡化結果當成正式簽核成功。
- [ ] 完成後以公司端 Vue 頁對接、核對 Delete 多筆部分成功、Edit/Approve/Delete 的狀態與並行衝突、API 回傳及稽核欄位，更新規格並部署。

## 設備資料：載具類別資料 EP302（公司端 UI 與 Oracle DDL 已交付）

先讀 `docs/modules/EQP/載具/載具類別資料.md`、`docs/DATABASE_CONNECTION.md` 及下列 PostgreSQL CREATE SQL。Oracle DDL 由公司電腦以 PowerShell 5.1 + ODP.NET 直接唯讀查得，不含 MES 業務資料。

- [x] 公司端已對照 `frmCarrierType` / `frmCarrierTypeDef`、`wsEQP`、`clsCarrierBasis`；Vue DEV UI、Function route 與逐筆 API 契約已交付。
- [x] 公司端已查得 MESTEST.TBLEQPCARRIERTYPE 13 欄、PK、唯一索引、NOT NULL/default；Oracle source DDL 與 PostgreSQL 空表 CREATE SQL 為 `database/reference/mestest_carrier_type_source_ddl.sql`、`database/reference/mestest_carrier_type_create.sql`。CarrierCategory 雖是邏輯關聯，原表沒有 FK 或額外索引。
- [ ] 核對 YMES `ymes.tbleqpcarriertype` 現有欄位/NULL/DEFAULT/PK/index；缺表才依 CREATE SQL 建 migration，保留 YMES 額外欄位。
- [ ] 實作 GET `/api/equipment/carrier-types?carrierType=`，CarrierType 部分符合、排序；回傳全部顯示欄位、IssueState、DataStamp 及稽核欄位。可提供可選 `issueState` 過濾，但 Vue 的 WinForms 狀態列會在前端即時切換。
- [ ] 實作 GET `/api/equipment/carrier-categories?issueState=2` 作為 CarrierCategory 查找選項；只提供已核准分類。
- [ ] 實作 POST 新增與 PUT 修改：CarrierType Trim/ToUpper、必填、最多 50；CarrierCategory 必須存在且 IssueState=2；UseLayer 必須 0/1；UseLayer=0 時 CarrierLayer/CarrierCapacity/StartPosition 寫 1，UseLayer=1 時三者須正整數且符合 NUMBER(3,0)；Description 最長 255。新增設定 IssueState=0/Creator/CreateDate/DataStamp=0；Edit 限 IssueState=0 並做 DataStamp 比對。
- [ ] 實作 DELETE：IssueState 0/-1 實體刪除，2 改成 -1 並更新 Reviser/ReviseDate/DataStamp，1 拒絕。舊服務未對實體刪除做 DataStamp 條件；新 API 建議兩種分支都檢查並行衝突，且每筆操作原子。
- [ ] 實作 POST `/{carrierType}/approve`：只接受狀態 0 並檢查 DataStamp。舊 `wsEQP.ApproveCarrierType` 依 `CARRIER TYPE` Issue/Job 設定直核轉 2，或建立 Issue 主檔並轉 1；簽核完成轉 2、退回轉 0、通知第一簽核群組。不可把 DEV 0→2 簡化結果當正式簽核成功。
- [ ] 完成後以公司端 Vue 頁對接；核對 UseLayer 條件欄位、分類選項、批次 Delete/Approve 部分成功、DataStamp 與稽核欄位，更新規格並部署。

## 設備基本資料 EP104（公司電腦規格交接）

先讀 docs/modules/EQP/設備設定/設備基本資料.md 與 docs/modules/EQP/設備設定/設備參數設定.md。設備主表與參數表原始 DDL 已由使用者提供；單表 PostgreSQL CREATE SQL 已放在 database/reference/。

- [x] 公司端將使用者提供的 TBLEQPEQUIPMENTBASIS 原始 DDL 轉成 database/reference/mestest_equipment_basis_create.sql，並修正第一階段 bootstrap 的 DEFAULT/NOT NULL constraints，移除推測欄位註解。
- [x] 公司端將使用者提供的 TBLEQPPARAMETERBASIS 原始 DDL 轉成 database/reference/mestest_equipment_parameter_basis_create.sql，並修正第一階段 bootstrap 的 NOT NULL constraint names，移除推測欄位註解。
- [ ] 家用電腦比對 "YMES" schema 內 TBLEQPEQUIPMENTBASIS、TBLEQPPARAMETERBASIS 的欄位/NULL/DEFAULT/PK/index；缺表才套用 CREATE SQL，既有表若不符則建立 forward migration。不要在公司電腦連資料庫或執行 migration。
- [ ] 核對設備 CRUD/Approve、Chamber 共表資料、DataStamp、IssueState、刪除轉停用與 Controlled 屬性核准檢查，確保多表更新使用正確交易。
- [ ] 提供 EquipmentClass、設備類別、配件類別、工程群組、供應商、點檢表及訊息佇列 lookup/options API；配件類別取自 ymes.tbleqpaccessorytype 並保留 IssueState=2 篩選。
- [ ] 設備 DTO / write contract 仍需核實 Creator、Reviser 等完整需求並完成正式發行驗收。
- [x] 2026-12-03 已修設備寫入候選：EqpRecipe 明確允許 0–3、拒絕範圍外值；設備與 Chamber 寫入要求非空 NameIdentifier，不使用顯示名或固定 ymes 當稽核帳號。真 MVC／spy fake repository 合成 HTTP 34 項通過，app-browser 已對真 MVC 合成 host 重驗 0–3 回 201、-1／4 回 400；尚未部署，也未驗正式 DB／真登入。詳 `docs/modules/EQP/設備設定/設備基本資料.md`。
- [ ] 屬性、參數、設備點檢關聯、資料匯入分別依 WinForms 子功能規格實作 API，並核實其原始資料表 DDL。
- [ ] 設備屬性表 `TBLEQPEQUIPMENTPROPERTY` 已有 Oracle 來源單表 SQL：`database/reference/mestest_equipment_type_create.sql`；套用前比對 YMES 結構，API 保留 Equipment 可代表設備編號或設備類別編號的舊語意。
- [x] `TBLEQPEQUIPMENTBASIS`、`TBLEQPPARAMETERBASIS` 原始 DDL 已由使用者提供並轉成 PostgreSQL 單表 CREATE SQL；參照上一條核對 YMES schema。
- [x] `TBLEQPQCListSetup` Oracle DDL 已從公司端 `.equipment-settings-ddl.tmp.sql` 轉換至 `database/reference/mestest_equipment_qc_list_setup_create.sql`；套用前比對 YMES 既有表。
- [ ] 依設備參數規格提供全量 GET/PUT 與 options API；單交易取代整份清單，空陣列代表清空，驗證 ParameterName 唯一。
- [ ] 依設備點檢表關聯規格提供 GET/CRUD 及 QCList options；核對舊 Form 傳入 DataStamp 但 Service 編輯方法未接收該參數的併發行為。
- [ ] 依設備匯入規格提供 xls/xlsx 第一工作表解析、欄位/父子 Chamber 驗證及逐組結果 API；明確定義逐筆/整批交易與取消行為。
- [x] 公司端已把參數、設備點檢表關聯及設備匯入 Vue 子畫面接到 EP104；DEV 假資料只存 localStorage，Production 改呼叫 API，不使用 Fake provider。
- [ ] 對照公司電腦 Vue DEV UI 契約實作 API：設備參數 GET/PUT/options；設備點檢表關聯 GET/CRUD/options；設備匯入 POST 建立工作、GET 輪詢、POST 取消、GET xls/xlsx 範本，回傳逐組結果。完成後同步回寫規格與此清單。

## 作業站主檔 OP Basis（公司電腦交接）

先讀 `docs/modules/OP/作業站主檔.md` 與 `docs/DATABASE_CONNECTION.md`。公司端已從 WinForms Form、Designer、`clsOpBasis` 及 MESTEST Oracle 原始 DDL 追出主畫面規則、刪除引用範圍與 18 張作業站相關表結構。

- [x] 公司端已透過 PowerShell 5.1 + ODP.NET 呼叫 `DBMS_METADATA.GET_DDL`，來源及 PostgreSQL 空表 SQL 分別為 `database/reference/mestest_operation_and_system_source_ddl.sql`、`database/reference/mestest_operation_and_system_create.sql`。本批包含 TBLOPBASIS、TBLOPGROUPDETAIL 及服務引用的 16 張子表；同檔另附三張 TBLSYS* 原始 DDL。
- [ ] 家用電腦逐欄比對 YMES schema 的 18 張作業站表與 migration；缺表才套用 CREATE SQL，既有差異以 migration 修正。不要從 `mes_master_schema.sql` 推測欄位。
- [ ] 實作作業站 GET/POST/PUT/DELETE/approve API，驗證 OPNo 不含逗號、不等於 LOTCREATE、不可與 OPType 衝突；StdUnitRunTime/StdQueueTime >= 0、CountOpUnitQty >= 1；DataStamp 樂觀並行；沿用 IssueState=0/1/2/-1 的編輯/刪除/停用規則。
- [ ] Delete 先檢查 `TBLOPGROUPDETAIL` 引用並回 409；交易內照 `clsOpBasis.DelOPBasis` 確認各子表刪除順序與條件，再刪主檔，不能只刪 `tblopbasis`。
- [ ] Approve 實作 CPass 屬性檢查、`LC_CO_MEASURE` 規則限制、`L_SPC_GEN`/`L_SPC_FAI`/`L_SPC_IPQC` 對應 QC Item 提示及舊簽核 Job/Detail 行為；補齊由原始碼/Oracle 確認的測試案例。
- [ ] 依規格為 Resource、Business Rule、Parameter、QC Item、Error、Copy OP Data、SubOP、Import 各建 API/DTO；多表更新使用交易。精確 endpoint 命名可依現有 YMES API 慣例調整並回寫本規格。
- [ ] ValueList 的 MaterialOption、MultiOperatorMode、OSOption 從 MES 原始選項資料確認，不把程式註解中的舊選項清單直接當正式值。
- [ ] Production API 完成後，公司電腦將 OP 子功能 DEV 假資料畫面接到正式 API 契約並回寫規格；Production 不可使用 localStorage Fake provider。

## EP202 配件類別資料（公司端 2026-11-16 已交接）

- [x] 2026-12-03 遠端以 0174 建立共用 `"YMES".tbleqpaccessoryproperty` 12 欄空表（accessory／propertyno／accessoryversion PK），postcheck 通過，未授 app 表權限、四服務狀態不變；備份 SHA、未還原限制及來源待核事項見 [EP202 模組](docs/modules/EQP/配件/配件類別資料.md)。正式 API、Function／資料授權與交易仍待完成，不可將建表視為功能完成。

公司端已依 docs/modules/EQP/配件/配件類別資料.md 完成 Vue Development 假資料頁，並直連 Oracle 查得下列來源表 DDL。請先 pull，再比對 YMES 實際 schema；只有缺表才新增 forward migration，不直接執行 Oracle 原始 DDL。

來源資料：
- database/reference/mestest_equipment_type_accessory_catalog_source_ddl.sql / _create.sql：TBLEQPACCESSORYTYPE。
- database/reference/mestest_accessory_type_dependencies_source_ddl.sql / _create.sql：TBLEQPACCESSORYCATEGORY、TBLEQPACCESSORYPROPERTY、TBLEQPACCESSORYLIFE。

家用端工作：
1. 比對四表實際 YMES 欄位、NULL/default、PK 及既有歷史 migration；保留 YMES 額外欄位，不覆蓋既有表。
2. 實作規格中的 accessory type CRUD、category lookup、property（固定 AccessoryVersion=-1）、life API。
3. 刪除須在單一交易依序清理屬性與壽命後刪主檔；Copy API 僅複製來源壽命列，不複製屬性列。
4. 核准端接原有簽核流程並回傳實際 IssueState；DEV UI 直接轉為 2 只是本地簡化。
5. Import API 支援舊第一工作表欄序 AccessoryType、AccessoryCategory、Description、.xlsx/.xls，保留前兩欄必填與逐組 DataChecker 結果/錯誤訊息。公司端目前只有 CSV 本地假匯入。
6. 部署後更新本節、功能規格與 API 狀態，再由公司端 pull 對接實際 API。

API 路徑與 DTO 詳見 docs/modules/EQP/配件/配件類別資料.md；目前 Production API 尚未完成，不要以 Development 假資料結果回報正式成功。

## EP201 配件分類與 EP204 可用狀態（公司端 2026-11-16 交接）

先讀以下規格與程式，再做 YMES schema/API；公司端已用唯讀 Oracle 連線核實 DDL，並完成 Vue Development 假資料頁。不可把假資料視為 MES 業務資料。

### 來源與 SQL

- EP201 規格：docs/modules/EQP/配件/配件分類資料.md
- EP204 規格：docs/modules/EQP/配件/配件分類狀態定義設定.md
- EP201 主表 TBLEQPACCESSORYCATEGORY 的來源 DDL/PG 空表 SQL：database/reference/mestest_accessory_type_dependencies_source_ddl.sql、database/reference/mestest_accessory_type_dependencies_create.sql。
- EP204 狀態定義表 TBLEQPACCCATEGORYSTATEBASIS：database/reference/mestest_accessory_category_state_source_ddl.sql、database/reference/mestest_accessory_category_state_create.sql。
- EP204 lookup 表 TBLEQPACCSTATEBASIS：database/reference/mestest_accessory_state_source_ddl.sql、database/reference/mestest_accessory_state_create.sql。database/reference/mestest_first_phase_create_tables.sql 中的 lookup 表 block 已用 Oracle 原始 DDL 修正。
- CREATE SQL 只建空結構、不含 MES 資料。開始前查 YMES PostgreSQL 實際 schema；既有表保留額外欄位，缺表才新增 forward migration，欄位/default 差異用 migration，不要在來源 Oracle 執行 SQL。

### 家用端待辦

EP201 更新（2026-12-03）：家用端以 0162 在遠端建立空 `YMES.tbleqpaccessorycategory`，8 欄、單欄 PK，postverify 通過且四服務身分一致；app 未授本表權限。備份與來源缺證見 [配件分類模組](docs/modules/EQP/配件/配件分類資料.md)，不得重跑 0162。EP201／EP204 正式 API、其他相依及來源 trigger／額外索引／BYTE-CHAR 待辦仍保留。

1. 逐欄比對三張表的欄位型別、NULL/default、PK、索引與既有 migration。TBLEQPACCCATEGORYSTATEBASIS 的 PK 為 AccessoryCategory/AccessoryState/OperationName；DATASTAMP default 0 但可 NULL。TBLEQPACCSTATEBASIS 的 STATETYPE default 1 且 NOT NULL；DATASTAMP default 0 但可 NULL。沒有額外 Oracle FK/index。
2. 若缺表，新增可重複/版本化 migration，套用前按既有部署慣例備份；授予 ymes_app 最小必要 CRUD 權限。不要直接改動已部署資料。
3. 建立 EP201 API：GET/POST/PUT accessory-categories、POST approve/delete/import。對齊規格中的 0/1/2/-1 狀態、DataStamp、簽核 Job/Detail 流程；狀態 0/-1 物理刪除、2 改為 -1、1 拒絕。來源刪主分類不會 cascade 狀態子列，API 保留此行為。
4. 建立 EP204 API：GET/POST accessory-category-states、PUT edit、POST approve/delete；GET accessory-states、GET accessory-state-controls?controlType=EMS、GET system/functions?executionMode=0&accessoryStateChangeInterface=true，以及分類 options。
5. EP204 新增/修改需檢查每個 AccessoryCategory 至多一個 InitialFlag=1。Oracle 原表沒有相應 unique index；Production 需以交易/鎖或先確認既有資料後新增安全約束，避免並行同時設定兩個初始狀態。
6. OperationName 不可等於 ControlType=EMS 標準動作的 ControlNo 或翻譯名稱。介面選項只限 EXECUTIONMODE=0 且 ACCStateChangeInterface=1；預設介面 frmACCStateChangeDescription，執行檔 ES_ACCStateChangeDescription.dll。
7. 狀態清單以 AccessoryState join TBLEQPACCSTATEBASIS 取得 StateName/StateColor。EP204 刪除 0/-1 物理刪除、2 改成 -1、1 拒絕；核准走現有 issue workflow。
8. 配合 Vue API DTO 欄位採 camelCase：AccessoryCategory/AccessoryState/OperationName 三欄為 EP204 key，寫入時驗 DataStamp。匯入回傳逐筆 results（accessoryCategory/result/message）；支援舊第一工作表 .xls/.xlsx 欄位 AccessoryCategory/Description 和 DataChecker 分組結果；Vue 以 multipart/form-data 的 file 欄位上傳 Excel，CSV 則傳 JSON。
9. 部署後更新規格與本段待辦，再通知公司端 pull 對接 Production；API 不可讓 Production 回退 localStorage。

Vue 元件與路由已在公司端完成：web/src/components/AccessoryCategoryMaster.vue、AccessoryCategoryStateMaster.vue；路徑為 /YMES/Equipment/AccessoryCategories、/YMES/Equipment/AccessoryCategoryStates。兩頁 Production endpoint 尚未存在。


## EP203 配件基本資料（家用電腦接手）

先讀 docs/modules/EQP/配件/配件基本資料.md 與 docs/DATABASE_CONNECTION.md。公司端以 Windows PowerShell 5.1 + ODP.NET 直接唯讀查 MESTEST DDL；本次沒有查詢或匯出業務資料。

### Oracle 來源檔

- 六張表原始 Oracle DDL、八個 index DDL：database/reference/mestest_accessory_basis_source_ddl.sql
- 六張表 PostgreSQL 空表 CREATE SQL：database/reference/mestest_accessory_basis_create.sql
- EP203 主表區塊已回寫 database/reference/mestest_first_phase_create_tables.sql。
- 新表清單：TBLEQPACCESSORYBASIS、TBLEMSACCESSORYSTATE、TBLEMSACCESSORYSTATELOG、TBLEQPACCSTATECONTROL、TBLEMSEQPACCSTATE、TBLEMSEQPACCSTATELOG。
- 原始 Oracle DDL 沒有 FK。非 PK index 僅主表 GETGROUPNO 與設備配件狀態 EQUIPMENTNO；其他六個 index 為 PK index。
- DDL 僅描述結構；不得在來源 Oracle 執行 CREATE SQL，不得把本機憑證寫入 Git。

### 家用端待辦

1. 逐欄比對 YMES PostgreSQL schema/migrations 的上述六表：欄位型別、長度、NULL、DEFAULT、PK、index；查 TBLEQPACCESSORYPROPERTY、TBLEQPACCESSORYTYPE、TBLEQPACCESSORYCATEGORY、TBLEQPACCSTATEBASIS、TBLEQPACCCATEGORYSTATEBASIS、TBLEQPACCESSORYLIFE、TBLSYSELEMENTBASIS、設備狀態/簽核資料是否已有 YMES 對應。缺表才新增 forward migration；既有額外欄位不可刪。
2. 實作 GET api/equipment/accessory-basis?issueState=all&currentOnly=false，回傳 WinForms Grid 所有非隱藏欄位及 IssueState、CurVersion、AccessoryVersion、DataStamp。排序 AccessoryType、AccessoryNo；保留前端查詢 AccessoryNo。
3. 實作 POST 新增、PUT /{accessoryNo}/{version} 修改，伺服器驗證長度/必填/版本複合鍵；新增狀態 0、版本 01。PUT/Approve/Delete 驗 DataStamp，Creator/Reviser 與時間由登入上下文/server clock 取得。
4. Approve 只接受狀態 0，依配件分類初始狀態、TBLEQPACCSTATECONTROL Initial/EMS、配件壽命 RepairCycle 和既有簽核 Job/Detail 實作。同步目前配件狀態、設備配件映射及歷程資料；回傳真實狀態，不可固定把每筆標成 2。多表更新使用單一 PostgreSQL transaction。
5. Delete 接受 0/-1/2：0/-1 依舊 Service 刪配件現況、設備目前配件、屬性（所有版本）及主檔；2 改為 -1 並更新 DataStamp/Reviser/ReviseDate；1 回 409。多選回逐筆結果，避免部分失敗無法追蹤。
6. Copy API 新增主檔及複製來源已核准的配件屬性至新版本，目標屬性 IssueState=0；必須同交易完成。公司 UI 目前使用新增後呼叫 copy-properties，建議收斂成單一 POST copy endpoint，或讓 API 提供相同原子契約。
7. 子屬性依配件/版本提供 GET/POST/PUT/DELETE/Approve；使用既有 TBLEQPACCESSORYPROPERTY，不得另建重複表。核對 DataStamp、PropertyNo 定義 (PropertyType=1)、元素值 lookup (TBLSYSELEMENTBASIS) 與狀態規則。
8. 提供已核准配件類別及供應商 lookup；舊配件類別清單須取 IssueState=2，AccessoryCategory 由所選類別帶入。API 從 auth context 取操作者，不信任前端 Creator/Reviser。
9. 匯入需支援舊 Excel 第一工作表七欄：AccessoryNo、AccessoryType、AccessoryCategory、VendorNo、ModelNo、AssetNo、Description。前四項必填；重查已存在編號、已核准類別/供應商及分類關係；每組 (AccessoryNo, AccessoryType) 唯一；插入版本 01/狀態 0。實作 multipart /import/preview 回傳 token+逐列結果及 /import/commit 重新驗證後交易寫入；提供 ACC BASIS 範本下載。
10. 完成後更新 API 規格/migration 記錄及本待辦，通知公司端 pull 對接。Production 不得回退 localStorage 假資料。

## EP205 配件狀態設定（公司端 2026-11-16 已交接）

先讀 docs/modules/EQP/配件/配件狀態設定.md。公司端已照 WinForms frmEQPACCStateBasis / Def 建立 Vue Development 假資料頁，使用既有 Oracle 狀態主表，不新增重複 DDL。

- Oracle DDL：database/reference/mestest_accessory_state_source_ddl.sql；PostgreSQL 空表 SQL：database/reference/mestest_accessory_state_create.sql。Oracle 欄位/PK/index 已透過 PowerShell + ODP.NET 唯讀查證。
- 元件與路由：web/src/components/AccessoryStateBasisMaster.vue、/YMES/Equipment/AccessoryStates；FunctionNo EQP ACC STATE / EP205。
- 先比較 YMES tbleqpaccstatebasis 實際 schema 與 migration；若表已存在則保留 YMES 欄位，只針對缺漏差異新增 migration，不重建、不將 Oracle 原始 SQL 套到來源資料庫。
- 實作 GET/POST/PUT/DELETE /api/equipment/accessory-states，與 EP204 共用狀態 lookup DTO；回傳 signed ARGB stateColor，保留可為 NULL 的 DataStamp。
- 新增/修改驗證 AccessoryState -99..99、StateType 0/1、User Define 不可用 0..10、StateName 必填、Description 最長 255；StateName 最長 50。稽核欄位取 auth context/伺服器時間；修改用 DataStamp 並行檢查。
- DELETE 不 cascade；若 TBLEQPACCCATEGORYSTATEBASIS 引用該狀態，回 409，避免舊表無 FK 時留下孤兒狀態定義。舊 WinForms 直接刪除的差異記在 API 文件。
- 確認 ymes_app 最小權限、API DTO/錯誤回應與 EP204 消費端一致；部署後更新規格/本待辦並通知公司端接 API。

## 設備資料：載具基本資料 EP303（公司端 UI、規格與 Oracle DDL 已交付）

先讀 docs/modules/EQP/載具/載具基本資料.md、docs/DATABASE_CONNECTION.md 及下列 SQL。公司端以 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直接唯讀查詢 MESTEST；沒有讀取業務資料，也沒有在 Oracle 執行 DDL。

### 已交付

- [x] Vue DEV 元件 web/src/components/EquipmentCarrierBasisMaster.vue；第三層 FunctionNo CARRIER BASIS，路徑 /YMES/Equipment/CarrierBasis。
- [x] Oracle 原始 DDL：database/reference/mestest_carrier_basis_source_ddl.sql、database/reference/mestest_carrier_basis_dependencies_source_ddl.sql。
- [x] PostgreSQL 空表 CREATE SQL：database/reference/mestest_carrier_basis_create.sql、database/reference/mestest_carrier_basis_dependencies_create.sql。
- [x] 主表 TBLEQPCARRIERBASIS 15 欄，PK CarrierNo；依賴 TBLWIPCarrierState 6 欄、TBLSMDFactoryBasis 10 欄。三表各僅 PK unique index，無 FK；CarrierBasis IssueState DEFAULT 0 NOT NULL、DataStamp DEFAULT 0 nullable。
- [x] first-phase SQL 已補載具在製狀態表，修正 CarrierBasis/FactoryBasis defaults，移除來源未證實的推測欄位註解。

### 家用端待辦

1. 先核對 YMES schema/migrations 中 ymes.tbleqpcarrierbasis、ymes.tblwipcarrierstate、ymes.tblsmdfactorybasis 的欄位型別/長度/NULL/DEFAULT/PK/index；FactoryBasis 已在第一階段 SQL，先確認 YMES 實際表。缺表才新增 forward migration，保留 YMES 額外欄位，不直接在 Oracle 執行 CREATE SQL。
2. 實作 GET /api/equipment/carrier-basis?carrierNo=，回傳全部 IssueState，CarrierNo 部分符合；包含所有非隱藏 grid 欄位、DataStamp、稽核欄位。
3. 實作 POST 新增主表與 WIP CarrierState=0 列，單一交易；CarrierNo 大寫/必填/最多 50，Category/Type 必填最多 50、FactoryNo 必填最多 20、Description 最多 255；Category/Type/Factory 必須是 IssueState=2 且 Type 屬於指定 Category。Creator/CreateDate 取 auth context/server clock，DataStamp 初值 0。
4. 實作 PUT /api/equipment/carrier-basis/{carrierNo}，只允許 IssueState=0、DataStamp compare-and-swap；更新主表 Category/Type/FactoryNo/Description、Reviser/ReviseDate/DataStamp，並在同一交易同步 WIP CarrierCategory/CarrierType。
5. 實作 DELETE /{carrierNo}?issueState=&dataStamp=：0/-1 在同一交易實體刪除主表與 WIP 列；2 僅將主表改為 -1 並更新稽核/DataStamp；1 回 409。舊服務物理刪除未帶 DataStamp 條件，新 API 兩種分支都要比對版本。
6. 實作 POST /{carrierNo}/approve：IssueNo CARRIER BASIS；先確認 Issue/Job/Detail 配置。未配置簽核工作時可直轉 2；有簽核工作時建立工作並轉 1、通知第一簽核群組，核准轉 2、退回轉 0。使用既有 YMES 簽核服務，不把 DEV 直核流程當 Production。
7. 提供 GET /api/master-data/factories?issueState=2，從 ymes.tblsmdfactorybasis 回傳 FactoryNo/FactoryName/Description；檢查 ymes_app 唯讀權限。
8. EP302 的 GET /api/equipment/carrier-types 增加可選 carrierCategory 篩選；EP303 Type picker 傳 issueState=2 和 carrierCategory。現有狀態列仍由 Vue 前端即時切換。
9. 三張表比對/migration、options、CRUD/簽核完成後更新規格/API 文件、本待辦與資料庫紀錄，再部署並通知公司端 pull 對接。公司端尚未做瀏覽器人工驗收。

## 設備參數資料 EP401（公司端 UI、規格與 Oracle DDL 已交付）

先讀 `docs/modules/EQP/設備設定/設備參數資料.md`、`docs/DATABASE_CONNECTION.md` 與兩份 DDL。此功能使用 `TBLEQPRECIPEBASIS`、`TBLEQPRECIPEDETAIL`，Oracle DDL 由公司電腦 PowerShell 5.1 + ODP.NET 直連唯讀取得；未匯出 MES 業務資料。

### Oracle/PG schema

- Oracle 原始 DDL：`database/reference/mestest_equipment_recipe_source_ddl.sql`。
- PostgreSQL 空表 CREATE SQL：`database/reference/mestest_equipment_recipe_create.sql`；`database/reference/mestest_first_phase_create_tables.sql` 已修正相關 bootstrap block。
- 主檔 PK `(recipegroup,recipeversion)`、非唯一索引 `(recipegroup,curversion)`；明細 PK `(recipegroup,recipeversion,recipeno)`、非唯一索引 `(recipegroup,recipeno)`。來源無 FK，主檔刪除須 API 交易刪除明細再刪主檔。
- DEFAULT/NULL、完整欄位與 Type 值說明見功能規格及 CREATE SQL。執行前逐欄比較 YMES 實際 schema/migrations；缺表才新增 forward migration，保留既有 YMES 額外欄位。

### API/schema 待辦

1. 實作 GET/POST/PUT/DELETE `/api/equipment/recipes`、簽核與 copy/version endpoint；欄位驗證、DataStamp compare-and-swap、稽核欄位由登入上下文/伺服器時間取得。
2. 實作每個 `(RecipeGroup,RecipeVersion)` 的 Detail GET/POST/PUT/DELETE。RecipeNo 唯一；只有父主檔 IssueState=0 可維護明細；主檔刪除與明細刪除同交易。
3. 核准 IssueNo=`RECIPE BASIS`：核對 YMES 簽核工作/明細，支援直接核准與 Pending/核准/退回。核准時同一 RecipeGroup 只能有一個 CurVersion=1；Pending 時保持舊版 current，核准 SQL 完成才切換。
4. COPY/VERSION 沿用 wsEQP.CopyRecipe：只複製 RecipeNo、RecipeValue、Sequence、Description；Type、StdValue、Maximum、Minimum、Creator、CreateDate 不複製（NULL）。Version 使用來源選取版本+1，不以「最大版本+1」註解推測。
5. Recipe No picker 使用既有 `TBLSYSELEMENTBASIS`，提供 `GET /api/system/elements?elementType=9` 回傳 ElementNo/Description/DefaultValue/ElementSequence；不要建立重複元素表。
6. Type options 經 MESTEST TBLSYSVALUELIST 查證：-1 NONE、0 TYPEVALUE、1 RANGE；Production DTO/畫面使用明確標籤。
7. 授予 `ymes_app` 最小必要權限，完成 migration/API/簽核/併發驗證後更新規格並部署，再通知公司端 pull 對接 Production。

## ENT ET101 客戶基本資料（公司端 2026-11-16 已交接）

先讀 `docs/modules/ENT/客戶基本資料.md`、`docs/DATABASE_CONNECTION.md` 和以下來源 SQL。公司端已用 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 直連 MESTEST 唯讀取得三表結構；沒有讀取客戶業務資料，沒有在來源 Oracle 執行 DDL。

### DDL / YMES schema

- Oracle source logical DDL：`database/reference/mestest_customer_basis_source_ddl.sql`。
- PostgreSQL 空表 CREATE SQL：`database/reference/mestest_customer_basis_create.sql`。
- 三表：`TBLENTCUSTOMERBASIS`、`TBLENTCUSTOMERCONTACTOR`、`TBLENTCUSTOMERSHIPADDR`；各自只有 PK unique index，Oracle 無 FK/其他索引。
- 先逐欄比較 YMES PostgreSQL schema/migrations 的型別、長度、NULL、DEFAULT、PK/index。缺表才新增 forward migration；保留 YMES 已有額外欄位/索引，不要以 `IF NOT EXISTS` 假設既有表已符合。
- 來源列 CustomerSName VARCHAR2(100 CHAR)，PG 使用 varchar(100)；Oracle DATE 使用 timestamp without time zone；NUMBER(1,0)/NUMBER(11,0) 保留 numeric 型別/DEFAULT/NULL。

### API / Service 待辦

1. 實作 `GET /api/ent/customer-basis`，回傳 WinForms 33 個可見欄位、IssueState、DataStamp、稽核欄位及來源保留欄位；支援 CustomerNo 查詢。IssueState 列表篩選由 Vue 即時處理。
2. 實作 POST 新增及 PUT `/{customerNo}` 修改。CustomerNo、CustomerName、CustomerSName 必填；CustomerNo 大寫，編號唯一；空白選項保存為 NULL/依既有 YMES API 契約處理。以登入上下文/伺服器時間寫 Creator/CreateDate/Reviser/ReviseDate，不信任用戶端稽核資料；修改以 DataStamp compare-and-swap。
3. 對非 IssueState=0 的修改重現 WinForms 可編輯範圍：基本身份/聯絡欄位唯讀；允許交易/發票欄位更新。API 必須伺服器端以欄位 allow-list 強制此限制。來源的欄位清空 sentinel 不可靠，新 API 要能明確保存空值。
4. 實作 DELETE `/{customerNo}?issueState=&dataStamp=`。狀態 0/-1 在一筆 PostgreSQL transaction 內依序刪 `tblentcustomershipaddr`、`tblentcustomercontactor`、`tblentcustomerbasis`；狀態 2 改為 -1 並更新 Reviser/ReviseDate/DataStamp；狀態 1 回 409。所有分支都先比對 DataStamp。不要新增未核實的 FK cascade。
5. 實作 POST `/{customerNo}/approve?dataStamp=`，只接受 IssueState=0；沿用 YMES 簽核服務與 IssueNo `CUSTOMER BASIS`。未設定 Job/Detail 可直接到 2；有簽核 Detail 時轉 1、簽核通過到 2、退回到 0。關聯簽核與稽核更新需交易一致。
6. 實作 multipart POST `/api/ent/customer-basis/import/preview`、POST `/import/commit` 及 GET `/import/template`。讀 Excel 第一工作表前三欄 CustomerNo/CustomerName/CustomerSName，逐列必填，預覽回傳依 CustomerNo 分組的結果列與短期 preview token；token 綁定登入者並於 commit 重新驗證。Commit 使用舊 DataImporter CustomerDataChecker 的等價檢查並回傳逐組 Message/進度。範本需沿用 FunctionNo `ENT BASIS` 的匯入範本格式；DEV CSV 不是正式範本。
7. 設定 `ymes_app` 最小表權限；完成 schema/API、交易、簽核與匯入規格後更新 migration/API 文件和本待辦，部署並通知公司端 pull。公司端 Vue 頁在家用 API 完成後再對接 Production。

## ENT ET102 客戶連絡人資料（公司端 2026-11-16 已交接）

先讀 `docs/modules/ENT/客戶連絡人資料.md`、ET101 規格與 `todolist_officepc.md` ET102 區塊。公司端已核對 WinForms 並完成 Development Vue 假資料頁。

### Schema

- Oracle DDL 與 PostgreSQL 空表 CREATE SQL 已隨 ET101 交付：`database/reference/mestest_customer_basis_source_ddl.sql`、`database/reference/mestest_customer_basis_create.sql`。`TBLENTCUSTOMERCONTACTOR` 欄位為 `CUSTOMERNO varchar(50) NOT NULL`、`CONTACTORNAME varchar(50) NOT NULL`、`TELNO varchar(25)`、`FAXNO varchar(25)`、`EMAIL varchar(50)`、`TITLE varchar(25)`、`DEPTNAME varchar(25)`、`CREATOR varchar(10)`、`CREATEDATE timestamp`、`DESCRIPTION varchar(255)`、`DATASTAMP numeric(11,0) DEFAULT 0` nullable、`REVISER varchar(10)`、`REVISEDATE timestamp`。
- 複合 PK 順序 `(CUSTOMERNO, CONTACTORNAME)`；無 Oracle FK 或額外索引。不要再建立重複 reference Create SQL。
- 核對 YMES migration 是否已建此表；若沒有，沿用上述 PostgreSQL 定義新增 forward migration。保留現存 YMES 擴充欄位/索引，別用 `IF NOT EXISTS` 代替 schema 比對。`ymes_app` 只授予需要的表權限。

### API 待辦

1. 以現有 ENT API controller/repository 的結構新增巢狀端點：`GET /api/ent/customer-basis/{customerNo}/contactors`；按 `ContactorName` 排序。客戶選擇器使用 ET101 的 `GET /api/ent/customer-basis`，需能搜尋全部 IssueState。
2. 新增 `POST /api/ent/customer-basis/{customerNo}/contactors`、`PUT /api/ent/customer-basis/{customerNo}/contactors/{contactorName}`、`DELETE /api/ent/customer-basis/{customerNo}/contactors/{contactorName}?dataStamp=`。Body 對應 `contactorName/telNo/faxNo/email/title/deptName/description/dataStamp`；Update 的 composite key 由 route 指定，ContactorName 不可更名。
3. 寫入時驗證 CustomerNo 存在（來源表沒有 FK）、必填 ContactorName 與唯一複合鍵；長度嚴格依 Oracle DDL，特別是 WinForms Title MaxLength=50、實際資料庫僅 25，回傳 400 欄位錯誤、不截斷。
4. Creator/CreateDate、Reviser/ReviseDate 從登入身分與伺服器時間產生；新資料 DataStamp 設 0，更新/刪除以 DataStamp 條件保護並在更新時遞增。刪除依舊 WinForms 支援多筆逐筆處理；API 單筆刪除回傳 404/409 供 Vue 中止、重載清單。
5. 原始 `wsENT.EditCustomerContactor` 呼叫帶有命名參數 DataStamp/Reviser/ReviseDate，但目前檢視的 `kcENT.clsCustomerBasis.EditCustomerContactor` 宣告未含此參數；請依現代 API 明確實作伺服器稽核/併發邏輯，不照搬此來源不一致處。
6. 更新 API 文件/migration 記錄、部署，通知公司端 pull 並在 Production 環境以正式 API 對接。公司端目前的 `/YMES/Customer/Contactors` 頁 Production 模式不使用假資料。

## ENT ET106 客戶出貨地址資料（公司端 2026-11-16 已交接）

先讀 `docs/modules/ENT/客戶出貨地址資料.md`、ET101/ET102 規格、`database/reference/mestest_customer_basis_source_ddl.sql`、`database/reference/mestest_customer_basis_create.sql` 及 `todolist_officepc.md` ET106 區塊。公司端已完成 Development Vue 雙 Grid 畫面。ET101 客戶基本資料 API 尚未完成時，先合併 ET101/ET102/ET106 的 ENT controller/repository，避免重複路由與 schema 工作。

### Schema / migration

- `TBLENTCUSTOMERSHIPADDR` 已有 Oracle source DDL/PG CREATE SQL（跟 ET101 一起交付）；ET106 新查 `TBLENTCUSTOMERSHIPDECLARATION` 原始 DDL/PG CREATE SQL 已追加在同兩個 reference 檔。
- Schema 比對後只新增缺少的表；報關表必須照來源無 PK、無 unique/index/FK 的結構建立，不可依表名猜 PK。欄位、NOT NULL、DEFAULT 與索引資料字典以 ET106 規格為準；`CREATEDATE DEFAULT SYSDATE`、`DATASTAMP DEFAULT 0` 都 nullable。
- 出貨地址表 PK `(CUSTOMERNO, SHIPADDR)`；報關表八欄 NOT NULL。來源兩表都沒有 Oracle FK。保留 YMES 現存擴充欄/索引。

### API / Service 待辦

1. `GET /api/ent/customer-basis` 支援 ET106 客戶查找；Vue 僅使用 `IssueState=2`。所有 API 都需檢查登入者 ENT 權限。
2. 地址端點：`GET/POST /api/ent/customer-basis/{customerNo}/ship-addresses`、`PUT /{customerNo}/ship-addresses/{oldShipAddr}`、`DELETE /{customerNo}/ship-addresses/{shipAddr}?flow=&shipCustomerName=&declarationFlag=&dataStamp=`。PUT 以舊 ShipAddr 定位，可在 Body 修改 ShipAddr；驗證 CustomerNo/ShipAddr NOT NULL、複合 PK 唯一及 Oracle 欄位長度。新/修改稽核由 server 產生，DataStamp compare-and-swap。
3. 報關端點：`GET/POST /api/ent/customer-basis/{customerNo}/ship-declarations`；`PUT/DELETE /{customerNo}/ship-declarations?shipTo=&flow=&overseaFlag=&declarationFlag=&bondFlag=&handCarryFlag=&dataStamp=`。原始表沒有主鍵且允許重複；自然定位值為七欄 CustomerNo、ShipTo、Flow、OverseaFlag、DeclarationFlag、BondFlag、HandCarryFlag。沿用舊 Core 對完全相同鍵列的多列更新/刪除效果，API 不得虛構 1:1 主鍵。DataStamp 新 API 可作併發檢查，但須處理來源 NULL。
4. 出貨地址刪除/修改在舊 `clsCustomerBasis` 未同步 cascade/update `TBLENTCUSTOMERSHIPDECLARATION`；兩表無 FK，故會有舊 ShipTo 孤兒值。先維持來源可觀察行為並在規格留下記錄，migration 不加 FK/cascade。
5. 表單的 Taker/Forwarder/Broker Lookup 分別依 WinForms `wsENT.LoadTakerBasis`、`LoadForwarderBasis`、`LoadBrokerBasis`，都只顯示 IssueState=2。統一使用 `GET /api/ent/taker-basis?issueState=2`、`/api/ent/forwarder-basis?issueState=2`、`/api/ent/broker-basis?issueState=2`；DTO 名稱欄位為 ContactorName。不要把 DEV picker 假資料回傳 Production。
6. API 驗證與日期/稽核欄位依規格實作，授予 `ymes_app` 最小 SELECT/INSERT/UPDATE/DELETE 權限，部署並通知公司端 pull 對接 Production。WinForms/Core 目前的 Edit 方法宣告不含 wsENT 傳入的 DataStamp/Reviser/ReviseDate 命名參數，依 Modern API 明確實作，不照搬來源版本差異。

## ENT ET103 報關行基本資料（公司端 2026-11-16 已交接）

先讀 `docs/modules/ENT/報關行基本資料.md`、`todolist_officepc.md` ET103 區塊，以及 `database/reference/mestest_customer_basis_source_ddl.sql`、`database/reference/mestest_customer_basis_create.sql`。公司端已核對 WinForms、直連取得 Oracle DDL，並完成 Development Vue 頁 `/YMES/Customer/Brokers`。ET103 與 ET101/102/106 共用 ENT 範圍；若 controller/repository 尚未建立，請合併在同一 ENT API 結構中。

### Schema / migration

- Oracle `MESTEST.TBLENTBROKERBASIS` 已直接查得；Oracle source logical DDL 在 `database/reference/mestest_customer_basis_source_ddl.sql`，PostgreSQL 空表 CREATE SQL 在 `database/reference/mestest_customer_basis_create.sql`。
- 欄位：`BROKERNO varchar(50) NOT NULL PK`、`CONTACTORNAME varchar(50)`、`TELNO varchar(25)`、`FAXNO varchar(25)`、`EMAIL varchar(255)`、`ADDRESS varchar(500)`、`BANKNO varchar(20)`、`ISSUESTATE numeric(1,0) DEFAULT 0` nullable、`CREATOR varchar(10)`、`CREATEDATE timestamp DEFAULT LOCALTIMESTAMP` nullable、`DATASTAMP numeric(11,0) DEFAULT 0` nullable、`REVISER varchar(10)`、`REVISEDATE timestamp`。
- 唯一索引是 PK `BROKERNO`；無 FK/其他索引。`mestest_first_phase_create_tables.sql` 已校正這張表原先漏掉的 DEFAULT。先比對現存 YMES table/migrations，只補 schema 缺項，不覆蓋或刪除現有擴充。

### API /簽核待辦

1. 建立/延伸 ENT controller：`GET /api/ent/broker-basis?brokerNo=&issueState=` 回傳欄位對應前端 `Broker` DTO 的清單。IssueState 選填：主畫面 Vue 在前端篩選，ET104 的 Broker picker 傳 `issueState=2` 僅取已核准報關行；回傳資料須包含 IssueState/DataStamp。WinForms 舊查詢沒有 ORDER BY；API 可以 BrokerNo 穩定排序，作為明確顯示約定。
2. 新增 `POST /api/ent/broker-basis`，BrokerNo 必填且大寫正規化；IssueState=0，Creator/CreateDate/DataStamp 由 server 設定。欄位長度照 Oracle DDL；其餘聯絡資料可空白，空值採明確 NULL 語意。
3. 新增 `PUT /api/ent/broker-basis/{brokerNo}?dataStamp=`，只可修改 ContactorName/TelNo/FaxNo/Email/Address/BankNo，伺服器必須確認 IssueState=0；更新 Reviser/ReviseDate 並遞增 DataStamp。失敗時區分 404 與 409。
4. 新增 `DELETE /api/ent/broker-basis/{brokerNo}?issueState=&dataStamp=`：只接受目前狀態 0、-1、2，需同時驗證資料庫實際狀態。0/-1 在交易中實體刪除；2 改為 -1，並更新 Reviser/ReviseDate/DataStamp；狀態 1 回 409。舊 WinForms 對 0/-1 實體刪除雖傳 DataStamp，但舊 WebMethod 沒有把 stamp 傳入 DELETE SQL；新 API 請仍做 compare-and-swap 避免過期刪除。來源 DataStamp 可為 NULL，要能以 `IS NULL` 比對，更新成 `COALESCE(datastamp,0)+1`。
5. 新增 `POST /api/ent/broker-basis/{brokerNo}/approve?dataStamp=`，只接受狀態 0，需使用 YMES 現有 Issue/Job 簽核服務及 IssueNo `BROKER BASIS`。沒有 JobMap/Detail 時按舊規則直接轉 2；有 Detail 時建立 Issue Master、狀態轉 1、簽核通過到 2、退回到 0，寄送第一簽核群組通知。主檔狀態、簽核單、稽核與通知需使用既有交易/簽核服務，不可將 DEV 直接核准複製到 Production。
6. 所有端點檢查登入者 ENT 權限；設定 `ymes_app` 最小 CRUD 權限。更新 migration/API 文件後部署並通知公司端 pull。公司端 Production Vue 不使用假資料。

## ENT ET104 貨運行基本資料（家用端A1已實作驗收；以下保留原交接來源）

正式query-key／JSON CAS與已測界線見本檔最上方ET104及[模組維護](docs/modules/ENT/貨運行基本資料.md)；下列path-parameter與完整Job建議屬原交接歷史，不能當成正式端點或已交付Job。

先讀 `docs/modules/ENT/貨運行基本資料.md`、ET103 報關行規格及 `todolist_officepc.md` ET104 進度。公司端已依 WinForms 原始碼完成 `/YMES/Customer/Forwarders` Vue DEV 頁，並以 PowerShell 5.1 + Oracle.ManagedDataAccess 直連取得正式 DDL。ET104 與 ET101/102/106/103 共用 ENT API、schema/migration；不要另建重複 Controller。

### Schema / migration

- Oracle 原始 logical DDL：`database/reference/mestest_customer_basis_source_ddl.sql`；PostgreSQL 空表 CREATE SQL：`database/reference/mestest_customer_basis_create.sql`；first-phase reference 已同步修正 DEFAULT/欄位註解。
- `ymes.tblentforwarderbasis` 欄位與長度：ForwarderNo varchar(50) NOT NULL PK、ContactorName varchar(50)、TelNo varchar(25)、FaxNo varchar(25)、Email varchar(255)、Address varchar(500)、BrokerNo varchar(50) NOT NULL、BankNo varchar(20)、IssueState numeric(1,0) DEFAULT 0 nullable、Creator varchar(10)、CreateDate timestamp DEFAULT LOCALTIMESTAMP nullable、ACNo varchar(50)、DataStamp numeric(11,0) DEFAULT 0 nullable、Reviser varchar(10)、ReviseDate timestamp。只有 ForwarderNo PK unique index；沒有 FK/其他 index。
- 先逐欄比對 YMES PostgreSQL schema 和 migration。缺表才新增 forward migration，已存在就保留擴充欄位，只補缺失 schema 差異；不可只依 `IF NOT EXISTS` 判斷已符合。執行 migration 前核對 DDL 不加 FK/index。

### API / 簽核待辦

1. 延伸 ENT API：`GET /api/ent/forwarder-basis?forwarderNo=&issueState=` 清單含完整欄位、IssueState/DataStamp；IssueState 選填供 ET106 lookup 篩選已簽核列；`POST /api/ent/forwarder-basis` 新增；`PUT /{forwarderNo}?dataStamp=` 修改 ContactorName/TelNo/FaxNo/Email/Address/BankNo/ACNo，ForwarderNo/BrokerNo 鎖定。
2. BrokerNo 必填，新增時查 `tblentbrokerbasis` 確認 BrokerNo 存在且 IssueState=2。ET103 `GET /api/ent/broker-basis` 必須支援選填 `issueState` query，讓本頁 picker 呼叫 `?issueState=2`；該 lookup 不可回 DEV 假資料到 Production。Oracle 無 FK，驗證必須在 API。
3. WinForms UI 允許 IssueState 0、2 開啟編輯，但舊 `wsENT.EditForwarderBasis` 對狀態 2 可能只回成功而不更新 Core。新 API 按 UI 意圖支援 0/2 的明細修改，鍵值不可改，1/-1 拒絕；記錄並避免重製此舊服務缺陷。
4. `DELETE /{forwarderNo}?issueState=&dataStamp=`：0/-1 交易中實體刪除；2 改 -1 並更新稽核/DataStamp；1 回 409。DataStamp 原值 NULL 時以 `IS NULL` compare-and-swap，遞增使用 `COALESCE(DataStamp,0)+1`。每筆端點單筆操作，前端多選逐筆送出、首錯停止並重載。
5. `POST /{forwarderNo}/approve?dataStamp=` 僅狀態 0，使用既有 Issue/Job 簽核服務及 IssueNo `FORWARDER BASIS`；無 Job/Detail 直接轉 2，有簽核 Detail 依流程轉 1、核准到 2、退回到 0。Production 不可照抄 DEV 直接核准。
6. 所有 API 驗證 ENT 權限、欄位長度、伺服器身分/時間 audit、DataStamp 併發。更新 migration/API 文件、授予 `ymes_app` 最小權限，完成 API 與既有簽核流程後部署，再通知公司端切 Production 驗收。

## ENT ET105 取貨公司基本資料（公司端已完成 DEV UI/Oracle DDL，待家用端接手）

先讀 `docs/modules/ENT/取貨公司基本資料.md`、`todolist_officepc.md` ET105 區塊與 ET101/ET103/ET104 ENT API 待辦。Vue DEV 頁 `/YMES/Customer/Takers` 已完成；Oracle DDL 是公司端透過 Windows PowerShell 5.1 + ODP.NET 直接唯讀取得。

### Schema / migration

- Oracle source logical DDL：`database/reference/mestest_customer_basis_source_ddl.sql`；PostgreSQL CREATE SQL：`database/reference/mestest_customer_basis_create.sql`；`mestest_first_phase_create_tables.sql` 已補 IssueState/CreateDate/DataStamp defaults 並移除推測註解。
- 欄位：TakerNo varchar(50) NOT NULL PK、ContactorName varchar(50)、TelNo varchar(25)、FaxNo varchar(25)、Email varchar(255)、Address varchar(500)、BankNo varchar(20)、IssueState numeric(1,0) DEFAULT 0 nullable、Creator varchar(10)、CreateDate timestamp DEFAULT LOCALTIMESTAMP nullable、DataStamp numeric(11,0) DEFAULT 0 nullable、Reviser varchar(10)、ReviseDate timestamp。
- 只有 TakerNo PK unique index，無 FK/其他 index。先逐欄比較 YMES schema/migration，缺表/欄位才建立 forward migration，保留已存在的 YMES 擴充，不加入來源沒有的 FK/index。

### API / 簽核待辦

1. 延伸共用 ENT API：`GET /api/ent/taker-basis?takerNo=&issueState=`、`POST /api/ent/taker-basis`、`PUT /api/ent/taker-basis/{takerNo}?dataStamp=`。IssueState 選填供 ET106 lookup 篩選已簽核列。TakerNo 必填、大寫、唯一；只有 IssueState=0 可修改 TakerNo 以外的聯絡資料；所有長度依 Oracle DDL。
2. `DELETE /{takerNo}?issueState=&dataStamp=`：0/-1 交易中實體刪除，2 改 -1，1 回 409。驗證 DB 實際狀態與 DataStamp；來源 DataStamp nullable，以 `IS NULL` 比對並以 `COALESCE(DataStamp,0)+1` 遞增。舊 WebMethod 0/-1 delete 沒有把 DataStamp 傳進 Delete SQL，新 API 必須補上併發檢查。
3. `POST /{takerNo}/approve?dataStamp=` 只接受狀態 0，IssueNo=`TAKER BASIS`，沿用 YMES Issue/Job 簽核服務；無 Job/Detail 時直達 2，有簽核 Detail 時建立簽核、狀態 1、通過 2、退回 0。
4. WinForms/WebService 與本 checkout 的 Core 參數不一致：wsENT Edit/SetIssueState 傳 DataStamp/Reviser/ReviseDate，但 `kcENT.clsCustomerBasis` 宣告沒有這些參數；Core Edit 不寫 audit/DataStamp，IssueState helper 也只更新狀態。Production 新 API 依規格完成稽核/併發，不複製舊缺漏。
5. 所有端點檢查登入者 ENT 權限；server 產生 audit 欄位與時間，使用 PostgreSQL transaction 和 compare-and-swap。更新 API/migration 文件、授予 `ymes_app` 最小權限，部署後通知公司端對接 Production。

## ENT ET201 外包商主檔與連絡人（公司端已完成 DEV UI/Oracle DDL，待家用端接手）

先讀 `docs/modules/ENT/外包商基本資料.md`。Vue DEV 頁為 `/YMES/Customer/Subcontractors`、FunctionNo `SUBCONTRACTOR BASIS`。UI/規格根據 `frmSubcontractor`、兩個 Define Form、wsENT/Core 及 Oracle 來源 DDL。

### Schema / migration

- Oracle source logical DDL：`database/reference/mestest_subcontractor_source_ddl.sql`；PostgreSQL 空表 CREATE SQL：`database/reference/mestest_subcontractor_create.sql`。只供逐欄比對 YMES 現況，不表示 YMES 尚無表。
- `ymes.tblentsubcontractor`: SubcontractorNo varchar(20) NOT NULL PK; SubcontractorName varchar(220) NOT NULL; Description varchar(255); Creator varchar(10); CreateDate timestamp; IssueState numeric(1,0) DEFAULT 0 NOT NULL; ERPNo varchar(50); DataStamp numeric(11,0) DEFAULT 0 nullable; Reviser varchar(10); ReviseDate timestamp。
- `ymes.tblentsubcontractorcont`: SubcontractorNo varchar(20) NOT NULL; ContactorName varchar(50) NOT NULL; TelNo/FaxNo varchar(20); Title varchar(20); Address/Email varchar(50); Description varchar(255); DataStamp numeric(11,0) DEFAULT 0 nullable; Creator varchar(10); CreateDate timestamp; Reviser varchar(10); ReviseDate timestamp; composite PK `(SubcontractorNo, ContactorName)`。
- 兩張 Oracle 表都僅 PK unique index，無 FK/其他 index。先比對實際 YMES schema/migrations；保留 YMES 額外欄位/索引，不自行加 FK。舊 Core 的實體刪除會先刪連絡人，再刪主檔，新的 API 需用同一 PostgreSQL transaction。

### API / 業務規則

1. 新增 ENT API：`GET /api/ent/subcontractor-basis?subcontractorNo=`、`POST /api/ent/subcontractor-basis`、`PUT /{subcontractorNo}?dataStamp=`、`DELETE /{subcontractorNo}?issueState=&dataStamp=`、`POST /{subcontractorNo}/approve?dataStamp=`。
2. 連絡人端點：`GET/POST /{subcontractorNo}/contacts`、`PUT/DELETE /{subcontractorNo}/contacts/{contactorName}?dataStamp=`。回傳完整 DTO 與 DataStamp；主鍵姓名只能在新增/複製時指定，修改時不可更換。
3. 主檔必填 SubcontractorNo/Name；新增狀態 0；只有狀態 0 可修改；編號與連絡人姓名大寫。長度依 Oracle DDL。連絡人必填 ContactorName，另外欄位皆可空。
4. 主檔刪除：狀態 0/-1 在一個交易內比對 DataStamp 後刪除連絡人及主檔；狀態 2 改 -1、更新 audit/DataStamp 且保留明細；狀態 1 回 409。批次是前端逐筆請求，遇錯停止並回報已完成筆數。
5. 核准只接受 IssueState=0，IssueNo=`SUBCONTRACTOR BASIS`。重用 YMES Issue/Job 簽核服務：無 Job/Detail 直達 2；有簽核明細則狀態 1，通過 2、退回 0。Production 不得照 DEV 直接核准。
6. DataStamp nullable/default 0；CAS 同時支援原值 NULL（`IS NULL`）及數值、遞增使用 `COALESCE(DataStamp,0)+1`。所有 API 檢查登入者 ENT 權限、主檔存在、欄位長度/唯一鍵與伺服器 audit。Core/wsENT 此 checkout 的命名參數存在版本差異，依本文件的新 API 契約統一補足 audit/CAS，不照搬未寫 audit 的舊 SQL。
7. 公司端尚未 build/test/瀏覽器驗收。API/schema 完成並部署後，通知公司端 pull 並對接 Production 驗收。

## ENT ET202 外包項目設定（公司端 DEV 完成，家用端接手 API/schema）

先讀 `docs/modules/ENT/外包項目設定.md`、`todolist_officepc.md` 的 ET202 區塊，以及 Oracle 來源 `database/reference/mestest_entositem_source_ddl.sql`、PostgreSQL 空表 `database/reference/mestest_entositem_create.sql`。公司端按 WinForms `frmENTOSItem`/`frmENTOSItemDef` 完成 Vue DEV 頁 `/YMES/Customer/OSItems`。Oracle DDL 是公司端以 PowerShell 5.1 + ODP.NET 直連受保護連線唯讀取得。

### Schema / Migration

- Oracle 主表 `MESTEST.TBLENTOSITEM` 11 欄：OSItemNo varchar(2) NOT NULL PK；OSItemName varchar(50) NOT NULL；PlanDays numeric(3,0) NOT NULL；ProcessNo varchar(30) NOT NULL；ReturnType numeric(1,0) NOT NULL；Description varchar(255)；Creator varchar(10)；CreateDate timestamp；DataStamp numeric(11,0) DEFAULT 0 nullable；Reviser varchar(10)；ReviseDate timestamp。
- Oracle 只有 OSItemNo PK unique index，沒有 FK 或額外索引。Create SQL 是空表定義；先查 YMES 現有 schema、migration 和 API 使用的 schema 大小寫，再只建立缺漏項目，不要盲目執行 IF NOT EXISTS。
- Oracle 沒有 IssueState。PlanDays、ReturnType 不可另加來源不存在的欄位/default；Oracle DATE 對應 PostgreSQL timestamp without time zone。

### API / 業務規則

1. ENT API：`GET /api/ent/os-items?osItemNo=`、`POST /api/ent/os-items`、`PUT /api/ent/os-items/{osItemNo}?dataStamp=`、`DELETE /api/ent/os-items/{osItemNo}?dataStamp=`。GET 空條件列全體，有值依編號查詢。JSON 欄位為 `osItemNo, osItemName, planDays, processNo, returnType, description`；POST/PUT 回傳完整 DTO。
2. 必填與長度依 Oracle DDL；WinForms 輸入上限 OSItemNo 2、OSItemName 50、PlanDays 0–999 整數、ProcessNo 25（DB 上限 30）、Description 255。OSItemNo 儲存前大寫；ReturnType 只接受 0/1，新增預設 0。
3. ProcessNo 必須存在於已簽核 `IssueState=2` 且 `ProcessClass=3` 的流程。查找用既有 `GET /api/processes?issueState=2`，以 DTO ProcessClass 篩選；舊 WinForms LoadProcess 未限制 CurVersion=1，不要額外只留目前版本。
4. DataStamp nullable/default 0；Update/Delete 需 transaction/CAS，支援 NULL 原值和數值，更新 `COALESCE(datastamp,0)+1`。新增/更新的 Creator/CreateDate/Reviser/ReviseDate 由 API 設定，不接受用戶端 audit。
5. 舊 ws Edit 有送 DataStamp，但目前 Core `EditENTOSItem` 簽章沒有 CAS/audit；舊 Core Delete 只按 OSItemNo 實體刪除。新 API 補完整 CAS 與伺服器 audit。多選刪除由前端逐筆呼叫，首個錯誤即停止並回報已完成筆數。
6. 本功能沒有簽核/IssueState；所有端點檢查登入者 ENT 權限、資料庫欄位長度、必填、ReturnType/PlanDays 範圍與流程參照。
7. 公司端 Development 使用 localStorage 假資料；Production 只呼叫 API。API/schema 完成、部署並提供可用環境後，通知公司端 pull 最新版對接驗收。
## SMD SD107 生產線別基本資料（公司端 DEV 已完成，家用端接手 API/schema）

- [x] 2026-11-17 遠端 schema 核對與 migration：`TBLSMDPDLINEBASIS` 已存在，欄位型態、長度、NULL 與 PDLineNo PK 符合來源；只補 PDLineStatus、CreateDate、DataStamp 來源 DEFAULT 與本功能 CRUD 權限，未重建表。Migration 前備份 `/opt/ymes/backups/ymes_before_0018_smd_pdline_20261117.dump`，`pg_restore --list` 驗證通過。
- [x] 完成並部署 GET/POST/PUT/DELETE `/api/smd/pd-line-basis`，全狀態查詢、名稱/說明驗證、伺服器 audit、CAS、狀態 2 停用及舊規則狀態 0/1/-1 實體刪除。
- [ ] 正式 PDLineStatus ValueList 與共用 Issue/Job 核准結構尚未交付；目前 `/options` 與 `/approve` 分別回 503 fail closed。收到公司端核實項目前，不推定正式標籤、不以 0→2 假核准。

先讀 docs/modules/SMD/生產線別基本資料.md。Vue 頁為 /YMES/SMD/ProductionLines，FunctionNo=SMD PDLINE BASIS；公司端以本機假資料完成操作，不代表 Production API 已存在。

### Schema / migration

- Oracle source DDL：database/reference/mestest_smd_pdline_basis_source_ddl.sql；PostgreSQL 空表 CREATE SQL：database/reference/mestest_smd_pdline_basis_create.sql。DDL 是公司端 2026-11-16 以 Windows PowerShell 5.1 + ODP.NET 直連受保護連線唯讀取得；不要重問連線資訊，也不要在 MES Oracle 建表。
- Oracle 表 MESTEST.TBLSMDPDLINEBASIS 欄位：PDLineNo varchar(50) NOT NULL PK；PDLineName varchar(50) NOT NULL；PDLineStatus numeric(1,0) DEFAULT 1 NOT NULL；IssueState numeric(1,0) NOT NULL 且無 default；Description varchar(255)；Creator varchar(10)；CreateDate timestamp DEFAULT LOCALTIMESTAMP nullable；Reviser varchar(10)；ReviseDate timestamp；DataStamp numeric(11,0) DEFAULT 0 nullable。
- Oracle 僅一個 PDLineNo PK unique index，沒有 FK 或其他索引。DATE 對應 timestamp without time zone。此表已出現在 first-phase reference；先查 YMES 實際 schema/migration。缺漏才新增 forward migration，保留既有資料和 YMES 擴充欄位；如 first-phase 曾被套用且 defaults 不符，採 forward migration 修正，不重建表。
- PostgreSQL CREATE 檔是空表定義，不是部署 migration；不要無條件執行 IF NOT EXISTS 取代欄位差異檢查。

### API / 行為

1. 新增 SMD API：GET /api/smd/pd-line-basis?pdLineNo=（回傳所有四種 IssueState，PDLineNo 大小寫不敏感部分查詢，依 PDLineNo 排序）；GET /api/smd/pd-line-basis/options 回傳 { pdLineStatuses: [{ value, label }] }。狀態選項需沿用正式 ValueListProvider，不能把 DEV 標籤當正式文案。
2. POST /api/smd/pd-line-basis 新增 IssueState=0；PDLineNo、PDLineName 必填，長度各 50；PDLineNo 大寫，PDLineStatus 只接受 0/1/2，WinForms 新增預設 1；說明上限 255。Creator/CreateDate/DataStamp 由伺服器建立。
3. PUT /api/smd/pd-line-basis/{pdLineNo}?issueState=0&dataStamp= 只允許 IssueState=0，主鍵不可改；更新名稱/狀態/說明並由伺服器寫 Reviser/ReviseDate/DataStamp。舊 Core 空白 Description 不更新也不清除；需維持相容。
4. DELETE /api/smd/pd-line-basis/{pdLineNo}?issueState=&dataStamp= 按舊 wsSMD 規則：0、1、-1 實體刪除，2 轉為 -1 並寫修改稽核/DataStamp。注意此功能舊 Service 明確接受 IssueState=1 實體刪除；若要改成阻擋簽核中刪除，需在 API 文件標示行為修正。交易/CAS 需檢查傳入與實際狀態。
5. POST /api/smd/pd-line-basis/{pdLineNo}/approve?issueState=0&dataStamp= 僅接受 0，IssueNo=SMD PDLINE BASIS。使用 YMES 共用 Issue/Job 簽核服務：無 Job/Detail 依設定直達 2；有流程時先 1，核准 2、退回 0，通知第一簽核群組。不可照搬 DEV 直接切成 2。
6. 所有端點檢查登入與 SMD 功能權限、唯一鍵/欄位範圍及資料狀態。DataStamp nullable/default 0；NULL 原值需以 IS NULL CAS，更新遞增 COALESCE(datastamp,0)+1。批次 UI 逐筆呼叫，第一個錯誤停止並保留已成功筆數。
7. API/schema/migration 完成並部署後，通知公司端 pull 最新 main 對接 Production；不要把假資料回退用於 Production。

## SMD SD108 設備狀態監控_區域（公司端 UI handoff）

- 公司端已新增 Development Vue 頁與規格：docs/modules/SMD/設備狀態監控_區域.md、web/src/components/AreaShowMaster.vue。Production 不使用 localStorage。
- Oracle 表 DDL/PG 空表 SQL：database/reference/mestest_smd_area_shift_source_ddl.sql、mestest_smd_area_shift_create.sql，表為 TBLSMDAREASHIFT、TBLSMDAREAOPERATOR。先比對 YMES schema；只對缺漏新增 migration。
- 實作班別/人員 API、DataStamp CAS、以 transaction 同步 Operator 明細、複製班別、刪除主從資料、同部門有效人員驗證及舊 ChkAreaShiftLoginState 規則（tblWIPAreaOperatorState 有登入即拒絕修改）。當來源 DataStamp 為 NULL，API 接收 `dataStamp=0&dataStampIsNull=true` 並以 `IS NULL` CAS；有值時則比較該值。
- SD104 layout API 仍未完成；SD108 首頁依既有 GET /api/smd/areas/{areaNo}/layout 讀配置。另需 BaseArea lookup 與 shift-context/shift-options API。完整端點與 DTO 見 SD108 規格。
- WIP 即時狀態與歷史由既有 WP_AreaOperatorState/WP_AreaOperatorLog 提供；補查 YMES WIP API 後沿用或實作 GET /api/wip/areas/{areaNo}/operator-state 與 /operator-log。不要將 DEV 假資料當正式狀態。

## SMD SD109 工位基本資料（公司端 UI handoff）

- 公司端已新增 Development Vue 頁與規格：docs/modules/SMD/工位基本資料.md、web/src/components/PositionBasisMaster.vue。Production 不使用 localStorage。
- Oracle TBLSMDPDLINEPOSITIONBASIS 的來源 DDL/PG 空表 SQL 已加入 reference；先比對實際 YMES schema，缺漏/預設差異才新增 migration。
- 實作複合鍵 (PDLineNo,PositionNo) GET/POST/PUT/DELETE、DataStamp CAS、audit，並驗證 PDLineNo 為已核准一般作業區（AreaClass=0、AreaType=0、IssueState=2）。DataStamp 為 NULL 時按 `dataStamp=0&dataStampIsNull=true` 以 `IS NULL` CAS；API 路徑/DTO 見 SD109 規格。
- eSOP 選項由 Execute_eSOP 系統參數控制；瀏覽器不可直接呼叫 eSOP，請由 API 使用現有 ERP/EAI 設定代理 station.get。
- first-phase CREATE SQL 已修正 CreateDate DEFAULT LOCALTIMESTAMP NOT NULL、DataStamp DEFAULT 0；家用端實際 schema 仍須用 migration 比對與修正，不要重跑 bootstrap。

家用端完成後更新本檔與兩份模組規格，部署 API/schema，再通知公司端 pull 進行 Production 對接。


## MTL ML106 物料品管項目設定（公司端 2026-11-17 交接）

- [x] 2026-11-17 遠端比對：`TBLMTLQCITEM` 欄位/複合 PK 符合 reference；三個 QC catalog、`TBLQCITEMBINDLOG`、`TBLOPQCITEM` 缺表。備份 `/opt/ymes/backups/ymes_before_0019_mtl_qc_20261117.dump` 已由 `pg_restore --list` 驗證；0019 migration 已套用，`ymes_app` 取得目錄 SELECT、IQC mapping INSERT、bind log INSERT 權限。
- [x] 擴充 `GET /api/materials` 的 `materialNoPrefix`，新增 ML106 專用 `GET /api/materials/{no}/qc-item-library`，保留既有 `/qc-items` 類別範本回應。
- [x] PUT 在單一交易驗證已核准 QC 目錄、替換直接綁定、補 `IQC` 虛擬站項目、寫 BindType=2 新增/移除事件及 server audit；依來源 WinForms 行為不限制物料 IssueState。
- [x] .NET 9 API Release build 0 warning/0 error；只重建 `ymes-api`，遠端 readiness 200 且容器 healthy，`ymes-web` 與其他容器未重啟。
- [ ] app-browser 直接開 `/YMES/MTL/MaterialQCItems` 後顯示主選單；尚未確認是否是 Production Web 尚未更新或功能授權/路由狀態，留給公司端核對 UI route。

公司端頁面 `/YMES/MTL/MaterialQCItems` 已完成 Vue DEV UI；WinForms Form/Designer、wsMTL、clsMTLBasis、clsQCBasis 已對照。Production schema/API 已由家用端完成並部署；Production UI route 待公司端查明。

### Schema / DDL

- Oracle DDL 由公司端 Windows PowerShell 5.1 + Oracle.ManagedDataAccess 透過既有受保護連線唯讀查詢 MESTEST，DDL 檔：database/reference/mestest_mtl_qc_item_tables_source_ddl.sql。連線秘密仍存既有保護設定，不複製到 repo；不要再問使用者 IP/帳密，也不要在 Oracle 執行 CREATE。
- PostgreSQL 空表參考檔：database/reference/mestest_mtl_qc_item_tables_create.sql，含 tblqcitemforattributes、tblqcitemforvariables、tblqcitemgroupbasis、tblqcitembindlog。先查 YMES PostgreSQL 實際 schema/table/columns/indexes 和 migration；若符合就沿用，缺表才加 migration，缺欄位/約束才 forward migration。不要盲目套用 IF NOT EXISTS。
- TBLMTLQCITEM 在 mestest_mtl_master_create.sql；TBLOPQCITEM 在 mestest_operation_and_system_create.sql。這兩張先比對現有 schema，不要重建。
- 四張新查 DDL 表各只有 Oracle DDL 列出的 PK，沒有 FK 或其他 index。Oracle DATE 用 timestamp without time zone，NUMBER 精度及 nullable/default 按 source DDL 保留。
- 授予 ymes_app 本功能必要 SELECT/INSERT/UPDATE/DELETE 權限；避免為查目錄或寫 log 開放多餘權限。migration 前照既有家用端流程備份並留下部署紀錄。

### API / Service

1. 擴充物料清單 GET /api/materials 支援選填 materialType 精確條件及 materialNoPrefix 前綴條件。ML106 的查詢不限制 IssueState；materialType/materialNoPrefix 皆空時 API 需回傳完整清單以供 WinForms 等價 MaterialNo 查找視窗使用，Vue 主畫面 Query 按鈕自行要求至少一個條件。保留既有 keyword、issueState 呼叫行為。
2. 新增 GET /api/materials/{no}/qc-item-library，回傳 { available, assigned }：available 以 IssueState=2 分別讀三個 QC catalog，輸出 qcItemNo/qcItemName/qcItemType（0 Attributes、1 Variables、2 Group）；assigned 讀 tblmtlqcitem 並依型別左 Join 正確 catalog 取得名稱，保留無法 Join 的舊綁定供移除，輸出 reviser/reviseDate。
3. 保持既有 GET /api/materials/{no}/qc-items 的 type-template 行為，因 MaterialFeatureDialog.vue 依賴它；不可把其 available 換成 catalog 全表。前端新增的 library GET 路徑已獨立。
4. 既有 PUT /api/materials/{no}/qc-items 接受 {items:[{qcItemNo,qcItemType}]} 並寫同一張 tblmtlqcitem。新增來源目錄驗證、完整交易及舊 WinForms 副作用：替換物料現有綁定；對各新 QC Item 用 INSERT ... SELECT/等價原子方式確保 tblopqcitem 的 opno='IQC'、inline=0、executeorder=0 存在且不重複；寫 tblqcitembindlog，BindType=2，刪除事件 ExecuteStatus=2、新增事件 ExecuteStatus=0，記錄 MTLNo、QCItemType/No、ExecuteDate、Executor。QCItemLogSerial 由伺服器產生唯一值，不建 Oracle sequence。
5. Audit 由登入者與伺服器時間設定；同一 transaction 更新 assignment、IQC 關聯與 bind log。先核對目前 API 的 IssueState=0 寫入限制是否符合舊 WinForms；若為既有 MaterialFeatureDialog 必需，保持既有契約且明確處理兩種 UI 的合法狀態，不可意外禁止舊資料修正。
6. TBLQCITEMBINDLOG 在 YMES 若缺少才使用 reference SQL 建表；如現有 schema 有擴充，保留它並用 forward migration 對齊必要欄位。其複合 PK 順序為 (QCITEMNO, BINDTYPE, QCITEMLOGSERIAL)，不能自行改成其他順序。
7. 完成 migration/API/權限後部署，更新 API 文件、migration index、本待辦；通知公司端 pull。公司端會對照 ML106 頁面核對 response、錯誤、全狀態搜尋與儲存副作用。

## 2026-11-17 ML103 物料基本資料 API 選項交接

- ML103 主資料、屬性、QC、供應商、GumHour 等 Oracle DDL/PG CREATE 已在 database/reference/mestest_mtl_master_* 建立並由 0013 migration 比對/部署；本次公司端沒有發現新表，不新增 SQL 或 migration。
- 公司端 ML103 多選核准/刪除會對每筆資料依序呼叫既有 POST /api/materials/{no}/approve 與 DELETE /api/materials/{no}?issueState=...&dataStamp=...；不需要額外批次 API。請確認現有單筆 API 的簽核檢查、引用檢查、DataStamp、稽核與狀態轉換和 WinForms 相同。已檢視 PostgresMasterDataRepository.ApproveMaterial：目前有 Controlled=1、DataStamp、IssueState 檢查，但缺少 WinForms 的條件式 GumHour 設定檢查；需在服務端補上。
- GET /api/materials/lookups/options 現況由 MaterialFeaturesController.Options() 回傳 countWay=[]、checkLotNo=[]，且沒有 MATERIALMULTITIMECTRL / GumMaterialType。請從公司端 WinForms ValueListProvider.GetValueList("TBLMTLMATERIALBASIS", ...) 與 wsSYS.LoadParameter 核實真實值，不要以 DEV 樣本猜測；將 CountWay、CheckLotNo 顯示選項與 GumHour 參數設定加入 DTO/API response。若參數已有 YMES 系統設定來源，沿用既有結構，不新建設定表。
- 完成後更新 MaterialOptionsDto、API 文件與本待辦。公司端 UI 已能讀取選項；多次回溫參數未提供時 Production 會隱藏 GumHour，避免對非適用物料開啟設定。


## QC203 計數品管項目判別法則對應（公司端 UI / API handoff，2026-11-17）

先讀 docs/modules/QC/計數品管項目判別法則對應.md、docs/DATABASE_CONNECTION.md 與本節。公司端已完成 Vue DEV UI /YMES/QC/AttributeRuleMap；Production API、YMES migration、schema 比對及部署尚未完成。FunctionNo=QCITEM_A RULE MAP，FunctionKey=QC203，IssueNo=QCITEM_A RULE MAP。

### Oracle DDL / PostgreSQL schema

- 公司端以 PowerShell 5.1 + Oracle.ManagedDataAccess，使用本機受保護的 MES Oracle 設定直連 MESTEST，只查 DBMS_METADATA/ALL_TABLES/index metadata，沒有查業務列或執行 Oracle DDL。Oracle source DDL：database/reference/mestest_qc_attribute_rule_map_source_ddl.sql；同一批表亦在 mestest_qc_item_attributes_source_ddl.sql。
- 三張來源表為 TBLSPCQCATTRULEMAPBASIS、TBLSPCQCATTRULEMAPDETAIL、TBLSPCQCATTRULEMAPPARAMETER。來源 PK 分別為 QCAttSPSerial、(QCAttSPSerial,RetestLot)、(QCAttSPSerial,RetestLot,ParameterNo)；主表另有非唯一 QCItemNo index；三表沒有 Oracle FK。
- PostgreSQL 空表 CREATE 參考：database/reference/mestest_qc_attribute_rule_map_create.sql。先比對 YMES live schema、已部署 migration、已存在的共享 ID/sequence service，再決定 forward migration；不可直接執行 reference 取代已有表。
- Oracle 主表使用動態 FactorNo 欄位；CREATE 參考以 factorvalues JSONB 適配。API 只能接受該 QCItem 已核准 FactorOnline=Y 的 FactorNo 白名單，不能將傳入名稱拼成 SQL 欄位。精確重複組合由 (qcitemno,factorvalues) 防重；來源其他非該 QCItem 因子欄語義為 *。
- Oracle 用 TBLSYSSERIALNO 的 QCAttSPSerial 產生 SP 加 8 位數 serial。CREATE reference 內的 qcattspserial_seq 是建議 ID 來源，先確認 live YMES 的共享 serial service 與既有 serial 最大值；禁止不檢查就從 1 使用。來源沒有 DataStamp、Reviser、ReviseDate；不要冒稱為 Oracle 欄位。若 YMES 新增版本欄位，必須另做 schema 適配說明。

### API / transaction

1. 全部端點驗證已登入、QC203 權限、資料狀態、欄位長度、已核准 lookup 來源及 factor whitelist；使用參數化 SQL。因舊服務以多句 SQL 全量替換 Detail/Parameter，新增、修改、刪除必須在同一交易原子完成。
2. GET /api/qc/attribute-rule-maps?qcItemNo=&issueState= 回傳主 Grid rows：qcAttSpSerial、qcItemNo、issueState、creator、createDate、factorValues、canEdit。canEdit 依來源 ExeIssueControl/TBLSYSISSUECONTROL 規則計算，供 Vue 表單決定唯讀狀態。
3. GET /api/qc/attribute-rule-maps/{qcAttSpSerial} 回傳 { basis, details, parameters }；Detail 依 RetestLot 排序，Parameter 按 RetestLot/ParameterNo 排序。
4. GET /api/qc/attribute-rule-maps/options?qcItemNo= 回傳 qcItemRuleNo、componentCollect、已核准屬性法則、一般與元件抽樣計劃、FactorOnline 因子選項與 MES Parameter Reference 值、planParameters 對應表。一般 PlanNo 取已核准 TBLQCSAMPLINGPLAN；ComponentCollect 非 0 取已核准 TBLQCSAMPLINGPLAN_WAFER。法則取已核准 TBLQCATTRULEBASIS，依 ComponentCollect 0/1 分組。每種值的正式來源先核 WinForms/既有 YMES API，不要沿用 DEV 樣本。
5. POST /api/qc/attribute-rule-maps body { qcItemNo, factorValues, details:[{retestLot,planNo,lotRuleNo,comRuleNo}], parameters:[{retestLot,parameterNo,parameterValue}] }。伺服器生成 SP########、IssueState=0；QC Item 必須已核准且 RuleNo 不可空，FactorOnline 至少一項，所有要因值必填；Detail 至少一筆；每筆 Detail 必填 PlanNo 且至少一筆 Parameter。ComponentCollect=0 且 PlanType=2 的 AQL 可以不填 LotRuleNo；其他一般 Plan 必填 LotRuleNo；元件模式至少填 LotRuleNo 或 ComRuleNo。驗證 RetestLot unique、同 RetestLot ParameterNo unique。對全部既有狀態做來源等價重複檢查；資料列/所有因子內容必須有相同語義才算精確 duplicate。序號需安全並行生成。
6. PUT /api/qc/attribute-rule-maps/{qcAttSpSerial} 的 Vue request 僅送 details/parameters；API 不允許改 qcItemNo/factorValues/serial。依 ExeIssueControl：IssueState=0 可編輯；IssueState=1 唯讀；IssueState=2/-1 依 TBLSYSISSUECONTROL，無設定視為唯讀。交易內先驗證狀態，再替換所有 detail/parameter，保留 IssueState。來源 Core 會保留原 Creator 並將 CreateDate 更新為伺服器目前時間；若採正規 Reviser audit 或 CAS 是 YMES 行為改善，須在 API 文件記為適配，不得宣稱來源有這些欄位。
7. DELETE /api/qc/attribute-rule-maps/{qcAttSpSerial}?issueState= 只接受來源允許刪除的 0、-1、2，Pending=1 拒絕。舊 Core 刪 Basis 和 Detail 卻漏刪 Parameter；新 API 應在一個交易刪三表，並以實際資料狀態/CAS 防止競態。Vue 多選逐筆呼叫，首錯停止並回報已完成筆數。
8. POST /api/qc/attribute-rule-maps/{qcAttSpSerial}/approve?issueState=：接共用 Issue/Job，IssueNo=QCITEM_A RULE MAP；沒有 Job/Detail 時直接 2，有流程先 1，核准 2、退回 0，依既有 service 寫事件並通知第一簽核群組。WinForms UI 對 0/-1 都呼叫服務，但舊 wsQC 僅在傳入 0 時執行；-1 實際是成功 no-op。API 應拒絕 -1 或回報未變更，不能表示已核准。
9. UI options/lookup 必須回正式資料：GET /api/qc/attribute-qc-items?issueState=2、GET /api/qc/attribute-qc-items/{qcItemNo}/factors?factorOnline=Y（QC201 已有），以及 QC203 options 提供 MES parameter reference、已核准 plans/rules/plan parameters。任何 API 不可將用戶端檔案路徑或因子名稱當 SQL。
10. 先完成 live schema 比對與有資料備份，再採 forward migration；保留現有擴充欄位和資料。部署 API/schema 後更新 API/migration 文件、本 TODO 並 push，通知公司端 pull 以 Production 驗收主/Detail/Parameter、Issue Job 與錯誤狀態。


## QC202 計數管制內容（公司端 UI handoff，2026-11-17）

- 公司端已依 WinForms frmSPCAttLimit / frmSPCAttLimitDef、wsQC、clsQCBasis / clsBasis_UPD 建立 Vue DEV 頁 /YMES/QC/AttributeControlLimit，三層選單為「品質資料 → 品管設定 → 計數管制內容」。主 Grid 固定載入 IssueState=2 QC Item；管制內容可動態列出 FactorOnline 欄位，支援新增/修改/刪除/複製、規則集、界限、Apply/Confirm、多選刪除。
- Oracle TBLSPCATTLIMIT DDL 已由公司端 PowerShell 5.1 + Oracle.ManagedDataAccess 直接查 MESTEST 後，納入 QC201 DDL 擷取；單表 reference 為 database/reference/mestest_qc_spc_att_limit_source_ddl.sql。PG schema 參考 database/reference/mestest_qc_spc_att_limit_create.sql 以 factorvalues JSONB 取代動態欄位，先核對 YMES live schema/migrations 再決定 migration，不可照 Oracle 動態欄位實作任意 ALTER。
- API：GET api/qc/attribute-control-limits?qcItemNo=、GET .../options?qcItemNo=、POST collection、PUT /{qcItemNo} body 帶 originalFactorValues/dataStamp、DELETE /{qcItemNo} body 帶 factorValues/dataStamp。完整 DTO、FactorOnline 白名單、RuleSet 格式、nullable DataStamp CAS 見 docs/modules/QC/計數管制內容.md。
- 因子沿用既有 QC201 Factor API，查找值沿用 MES parameter reference；法則從 TBLQCRULEBASIS 讀 IssueState=2。API 所有端點需檢查登入與 FunctionKey QC202，SQL 參數化；新增以 QCItemNo + 正規化 factorValues 防重，修改/刪除以 composite key + DataStamp CAS，NULL DataStamp 使用 IS NULL。勿把 FactorNo 直接拼成 PostgreSQL 欄位名。
- TBLSPCATTLIMIT Oracle source 無 PK/FK/唯一鍵，只有 QCITEMNO index；WinForms 客戶端新增時先查重。PG CREATE reference 加入 composite unique constraint 作 server-side 防重，屬 YMES 適配，請在實作前確認與既有架構相容。
- [x] 讀取 QC202 規格、source DDL、PG JSONB 參考及公司端 handoff；家用端 SSH live audit 確認 `tblspcattlimit` 缺表，`tblqcitemforattributes`/`tblqcitemfactor` 已存在，`tblqcrulebasis`/`tblsysmesparameter` 未建立。
- [x] 建立並套用 `database/migrations/0022_qc202_attribute_control_limit.sql`；套用前建立並驗證 `/opt/ymes/backups/ymes_before_0022_qc202_20261117.dump`。只新增 `tblspcattlimit`、JSONB 因子字典、唯一鍵、QCItemNo 索引及 `ymes_app` CRUD 權限；遠端欄位、索引、grant 已核對，未新增 Oracle 動態欄位或匯入業務資料。
- [ ] 本機已新增 QC202 API routes/repository：approved QC Item 限值查詢、FactorOnline 欄位白名單、JSONB 新增/修改/刪除、界限驗證、RuleSet 格式/狀態驗證及 nullable DataStamp CAS；Release build 成功，尚未部署。因 `tblsysmesparameter` 缺少，FactorName/ParameterType/參照選項尚不能完整供應；目前非 ParameterType=2 因子只允許 `*`。因 `tblqcrulebasis` 缺少，法則 options 為空、非空 RuleSet 寫入回 503。
- [ ] 取得/建立正式 MES Parameter reference 與 QC108 Rule lookup 後補齊 options，再部署並用 Production 頁逐項核對新增、修改、複製、多選刪除與 nullable DataStamp 衝突行為。


## QC204 刪除計數型品管項目量測記錄（公司端 UI handoff，2026-11-17）

先讀 `docs/modules/QC/刪除計數型品管項目量測記錄.md`。公司端已完成 Vue DEV 頁 `/YMES/QC/AttributeMeasurementDelete`。FunctionNo=`QCITEM_ADELETE`、FunctionKey=`QC204`；此為刪除量測日誌操作，不是刪除 QC Item 主檔。

### YMES schema / DDL

- QC204 不新增資料表。Oracle reference `database/reference/mestest_qc_item_attributes_source_ddl.sql` 已包含 `TBLQCITEMFORATTRIBUTES`、`TBLSPCATTBASISLOG`、`TBLSPCATTDETAILLOG`、`TBLSPCATTEDITLOG`、`TBLSPCATTDETAILLOG_TAPE` 的來源 DDL/索引。
- 先查 YMES PostgreSQL 現有 schema 和 migration，確認 QC201 日誌 API 所用表名/欄位。保留已部署 schema 與資料；只有確定缺表時才依既有 Oracle source DDL 做 YMES forward migration/Create SQL 並記錄適配，勿在公司端臆造或重複建表。

### API

1. Vue 清單依序讀取 `GET /api/qc/attribute-qc-items?issueState=-1`、`GET /api/qc/attribute-qc-items?issueState=0`，依 WinForms 順序合併；QC201 list DTO 必須包含畫面欄位、`FormName`、`IssueState`。目前 API 專案若尚未實作 QC201 list，需一併完成此依賴。
2. 新增 `POST /api/qc/attribute-qc-items/{qcItemNo}/measurement-log-deletions`，body `{ issueState }`；成功回傳 QCItemNo、刪除表/筆數。端點檢查登入、FunctionKey QC204 權限、QC Item 存在、真實 IssueState 與請求一致且限 0/-1；不得只依賴前端資料。
3. 以資料庫讀到的 FormName 判斷是否為 `frmAtt_OnlineControlMeasureDataForTape`。不得接受用戶端的 FormName/table name/SQL。
4. 先確認 `TBLSPCATTBASISLOG` 有該 QCItemNo 資料；無資料回 404/409、使用者可讀錯誤。存在時，在單一 transaction 刪除 BasisLog、DetailLog、EditLog；Tape Form 另刪 Tape DetailLog。所有條件參數化、整筆 operation rollback on error。
5. 相容舊 Core：`Log=Log` 模式不刪 QC Item/Parameter/Factor/Reason/Group 或其他設定，並略過一般 OP/WIP 使用檢查。業務目標是刪除量測日誌；不得擴大刪除範圍。
6. 舊 Core 在成功刪除後丟 `0000-000001`，舊 WebService 包成失敗。本 API 應回 2xx 成功，不複製此錯誤包裝；無資料回錯誤。多選由 Vue 逐筆依清單順序呼叫，首錯停止並回報已完成筆數。
7. 成功/失敗均記錄目前登入者、QCItemNo、時間、電腦/請求識別與實際刪除表筆數。避免日誌內容或連線設定被寫入應用 log。

### 完成後

- 更新 QC204 API、schema/migration 文件及本 TODO；若需要新增 migration，列出已比對的 live table，保留既有欄位/索引。
- Push 到 GitHub main，通知公司端 pull 後以 DEV UI 接 Production API 驗收：0/-1 狀態、一般日誌、Tape 特例、無記錄、transaction 失敗回復、多選中途錯誤與權限拒絕。
- 公司端已完成 QC205 Vue DEV 頁並交付家用端 API/schema 工作，詳細清單見本檔「QC205 計量品管項目 API/schema handoff」。
## QC205 計量品管項目 API/schema handoff（公司端 2026-11-17）

公司端已完成 `/YMES/QC/VariableQcItem` Vue DEV 畫面、三層選單、WinForms/Service/Core 規格與 Oracle metadata 參考。先 pull 最新 main，再閱讀 `docs/modules/QC/計量品管項目.md`、`docs/DATABASE_CONNECTION.md`、本段與 Create SQL；此段不是部署授權，也不代表 live schema 已確認。

### Schema / Create SQL

- Oracle source DDL 僅供參照：`database/reference/mestest_qc205_theil_custom_source_ddl.sql`、`mestest_qc205_variable_dependencies_source_ddl.sql`。MESTEST 沒有 `TBLSPCQCHARTDETAIL`、`TBLSPCQCHARTDETAILLOG`、`TBLSPCQCHARTRULE`、`TBLSPCQCHARTBASIS` 四表；追查 YMES 等價表/實際程式路徑，勿直接建立四張替代表。
- QC205 主表 `TBLQCITEMFORVARIABLES` 的 Oracle/PG 結構沿用 `mestest_mtl_qc_item_tables_source_ddl.sql`、`mestest_mtl_qc_item_tables_create.sql`；Parameter、Factor、SamplePlanChange 沿用 QC201 `mestest_qc_item_attributes_source_ddl.sql`、`mestest_qc_item_attributes_create.sql`。先檢查 live PostgreSQL schema、已部署 migration 與 API DTO，禁止重複建表或覆蓋既有資料。
- THEIL Memo 的 Oracle 原表是 `XX_TBLQCITEM_MEMO`；PG CREATE 參考在 `database/reference/mestest_qc205_theil_custom_create.sql`，含 YMES composite PK 適配。若 live schema 尚無等價 memo mapping，再新增 forward migration 和 rollback；保留 `qcitemtype=0` 的來源行為。
- `XX_TBLSPC_TEMPDATA_VAR` 與 `TBLSPCVARDETAILLOG` Oracle 欄位含動態 ParameterNo 欄名；不要在 PostgreSQL 動態 ALTER 欄位。依既有量測 log API/schema 以 JSONB 或正規化子表承接；先查目前 schema 再決定需要的遷移。
- 記錄 live schema 對照結果與 migration 使用的既有表/欄位。Create reference 不能未比對就直接當 production migration 執行；備份、部署遵循既有家用端流程。

### API 工作

1. 新增登入保護的 QC205 API controller/service/DTO，路徑與 payload 依 `docs/modules/QC/計量品管項目.md`。Vue 使用的端點包含列表/options、主檔 CRUD/Copy/Delete/Approve、Parameter/Factor/OP/SamplePlanChange/Memo 子資源及 Simulation。
2. 實作 `POST /api/qc/variable-qc-items/copy-preview`，回傳 QCItem Parameter 與目標 Sampling Plan Parameter；若兩者不同，前端以 `parameterSource` 明確選擇，取消不建立資料。Copy 主表與已勾選子資料須同一 transaction；未複製 Parameter 時以新 Plan 初始化參數。
3. 狀態更新須用資料庫真實狀態及 DataStamp/CAS。QCItemNo 跨計數/計量/群組衝突檢查；Validate min/max 同時限制上下界。Approve 先檢查 Factor，IssueNo=`QCITEM_V` 接共用 Issue/Job 流程，依有無 Job/Detail 決定 1 或 2；不得直接把所有核准狀態寫成 2。
4. DELETE：IssueState=2 改成 -1；0/-1 僅在無量測、WIP、材料/OP/產品/群組使用時交易式刪除主檔及相關子資料，另清理 Memo mapping。先追查既有 YMES 正規關聯，不可照搬四張 MESTEST 缺表名稱。
5. Memo GET 需回傳已核准 ParameterClass=1 清單加目前勾選；PUT 接 `{qcItemType:0,parameterNos}`，驗證 Parameter 清單並交易式全量替換 mapping。ParameterNo 僅為資料值，不得拼接成 SQL 欄名或執行動態 ALTER。
6. Simulation 只回預覽結果、不寫量測日誌；所有 SQL parameterized，audit 使用登入者；端點遵循專案目前登入/權限約定。先在 API 文件列出 YMES 與舊 WinForms 行為差異，再實作。
7. 更新 API/schema/migration 文件與本 TODO；commit/push 後通知公司端 pull，以 QC205 Production API 驗收。公司端此頁尚未執行 build、測試或瀏覽器驗收。
## QC209 計量品管項目管制法則對應 API/schema handoff（公司端 2026-11-17）

公司端已完成 Vue DEV 頁與 WinForms 規格。請 pull 最新 main，先讀 `docs/modules/QC/計量品管項目管制法則對應.md`、`docs/DATABASE_CONNECTION.md` 與本段。公司端沒有連 YMES PostgreSQL；本段提供 Create 參考，不表示 live schema 已比對或 migration 已套用。

### Schema / Create SQL

- Oracle `TBLQCITEMRULE` source DDL 已在 `database/reference/mestest_qc205_variable_dependencies_source_ddl.sql`，包含主鍵 `(QCITEMNO,SPCID,RULENO)` 及 `EQUIPMENTSTATE`、`ERFSTATE`、`EMAILSTATE` 三個 nullable 欄位；由公司端前次 PowerShell 5.1 + Oracle.ManagedDataAccess 直連取得。Oracle 無 FK。
- `TBLQCRULEBASIS` Oracle DDL 與 YMES Create 參考已在 QC108 files：`mestest_qc_variable_rule_basis_source_ddl.sql`、`mestest_qc_variable_rule_basis_create.sql`。QC Item variables DDL/CREATE 沿用 QC205。
- `database/reference/mestest_qc209_variable_item_rule_map_create.sql` 是本次新增 PostgreSQL CREATE 參考。先查 live schema/migrations：若 `tblqcitemrule` 已存在，勿重建或覆寫資料；只有確認缺表才設計 forward migration/rollback。保留三個 nullable source 欄位及複合鍵，不新增 Oracle 沒有的 FK。
- 舊 Core `UpdQCItemRule` 以 QCItemNo+SPCID 刪除整組後重插四欄；未寫的 EquipmentState/ERFState/EmailState 會變 NULL。記錄這個 legacy 副作用；migration 不得漏掉來源欄位。

### API 工作

1. `GET /api/qc/variable-qc-items?issueState=2`：沿用 QC205 API 為 lookup 提供 QCItemNo/Name/ChartType/IssueState。
2. `GET /api/qc/rule-bases`：沿用 QC108 法則 API；候選加入清單只允許 IssueState=2。GET mapping 仍須回傳已指派但目前非核准/已刪除的規則，避免使用者儲存其他規則時誤清除既有對應。
3. `GET /api/qc/variable-item-rules/options` 回傳 `{waitEnabled}`；伺服器依企業設定，SPK=false。
4. `GET /api/qc/variable-item-rules/{qcItemNo}` 回傳所有 SPCID 對應及 RuleName。SPCID 顯示 0 Trend、1 Xbar、2 R、3 S、4 Rm；圖表可選組合依 QC Item ChartType，詳功能規格。
5. `PUT /api/qc/variable-item-rules/{qcItemNo}/{spcId}` body `{rules:[{ruleNo,action}]}` 完整替換指定 QCItemNo+SPCID。transaction 內先查 QC Item 為已核准、SPCID 符合 ChartType，再新增所選規則；action 僅 0 Warning、1 Wait、2 Hold、3 Alert，RuleNo 在同組唯一；RULENO 最長 20 字元。SPK 禁止新增/移動 Wait，但保存其他動作時保留既有 Wait 規則，除非明確移出。
6. API 必須以單一 DB transaction 做 set replacement，參數化 SQL；遵循專案現有登入/錯誤格式。部署後更新 API/schema 文件與本 TODO，commit/push 後通知公司端 pull 驗收。

## QC210 刪除計量型品管項目量測記錄 API/schema handoff（公司端 2026-11-17）

公司端已完成 QC210 WinForms 程式核對、Vue DEV 頁、功能規格與 PostgreSQL CREATE 參考。請 pull 最新 main，先讀 docs/modules/QC/刪除計量型品管項目量測記錄.md、docs/modules/QC/計量品管項目.md、docs/DATABASE_CONNECTION.md，再核對本段。公司端未連 YMES PostgreSQL，以下 Create 檔不表示已比對 live schema 或套用 migration。

### Schema / Create SQL

- 本功能查找表沿用 QC205 的 TBLQCITEMFORVARIABLES，沒有新增主檔表。
- QC210 執行會使用 TBLSPCVARSTATISTICLOG、TBLSPCVARLIMITCONTENT、TBLSPCVARVIOLATIONCONTENT、TBLSPCVARDETAILLOG、TBLSPCVARDETAILONLINE、TBLSPCVARFACTORLOG、TBLSPCVARFACTORONLINE、TBLSPCVAREDITLOG、TBLQCSAMPLEPLANCHANGE、TBLSPCLOGFORSPLANCHANGE。
- Oracle DDL 已保存在 database/reference/mestest_qc205_variable_dependencies_source_ddl.sql、mestest_qc205_theil_custom_source_ddl.sql、mestest_qc_item_attributes_source_ddl.sql。PostgreSQL CREATE 參考 database/reference/mestest_qc210_variable_measurement_log_delete_create.sql 覆蓋 9 張變數量測日誌表；TBLQCSAMPLEPLANCHANGE 已在 mestest_qc_item_attributes_create.sql。
- 請先查 YMES live schema、部署 migration 及 QC205 對應資料表。若表已存在，不要重建或覆寫資料；若只有部分欄位/索引缺漏，再做 forward migration。確認缺表才使用 CREATE 參考設計 migration。CREATE IF NOT EXISTS 不會補齊既有表的欄位。
- 不加 Oracle 沒有的 FK。不要在 MES Oracle 執行這些 PostgreSQL CREATE SQL。只查結構，不讀或匯入 MES 量測業務資料。

### API 工作

1. 沿用 QC205 GET /api/qc/variable-qc-items?issueState=-1 與 ?issueState=0。清單 DTO 要包含 QC210 顯示欄位：QCItemNo、QCItemName、ChartType、SpecLineType、ComponentCollect、LotIsValid、PlanNo、ChartControl、CollectType、LimitLotNum、SampleSize、Unit、QCDataType、Creator、CreateDate、Reviser、ReviseDate，以及隱藏使用的 IssueState。
2. 新增登入保護的 POST /api/qc/variable-qc-items/{qcItemNo}/measurement-log-deletions，body 僅接受 { issueState }；FunctionKey 為 QC210。API 從資料庫讀真實 QC Item 和 IssueState，只允許 0、-1。Log 模式由伺服器固定，不接受用戶端傳 table name、SQL 或任意條件。
3. 每個 QCItemNo 在單一 DB transaction 中先確認 TBLSPCVARFACTORLOG 有資料；沒有資料回傳可辨識的 404/409，不刪任何表。有資料時依規格刪統計、管制界限、違規內容、量測明細/即時明細、量測主檔/即時主檔、修改紀錄、SamplePlanChange 與 SPCLogForSPlanChange。
4. 管制界限及違規內容的 SPCSerial 需從尚未刪除的 TBLSPCVARDETAILLOG 取出。先刪兩類 content，再刪 detail log。整個單一項目刪除應可 rollback；勿照抄 Core 在刪除成功後拋出成功例外，應回傳正常成功 JSON，含 QCItemNo 與各表刪除筆數。
5. Vue 多選時逐筆呼叫上述 API；一項失敗不阻止其他項目，結果需回報成功/失敗 QCItemNo，並寫入 YMES 操作稽核。遵循專案既有登入、錯誤、權限與參數化 SQL 規約。
6. 加上缺少的 forward migration 與 rollback、更新 schema/API 規格與 TODO；commit/push 後通知公司端 pull，等待 QC210 Production API 驗收。公司端尚未執行 build、測試或瀏覽器驗收。

## OP101 作業站法則設定（公司端 UI / API handoff，2026-11-18）

請 pull 最新 `main` 後先閱讀 `docs/modules/OP/作業站法則設定.md`、本段及 `docs/DATABASE_CONNECTION.md`。公司端完成 Vue DEV 頁 `/YMES/OP/ControlRules`；Production API、YMES live schema 比對與正式部署尚未完成。資料結構參考：`database/reference/mestest_op101_control_rule_source_ddl.sql`（Oracle 原始 DDL）及 `database/reference/mestest_op101_control_rule_create.sql`（PostgreSQL CREATE-only，禁止未比對就直接當 migration 套用）。

- [ ] 先比對 YMES live schema/既有 migration 的 `tblopcontrolrule`；若已存在就沿用，若缺表才新增 migration，欄位必須遵循 CREATE 參考中的 NULL/default/主鍵。不要在 MES Oracle 執行 CREATE。
- [ ] 實作登入保護、檢查 OP101 FunctionKey/權限的 API：`GET /api/operation-control-rules?ruleClass=0&ruleNo=`、`POST /api/operation-control-rules`、`PUT /api/operation-control-rules/{ruleNo}`、`DELETE /api/operation-control-rules/{ruleNo}`。
- [ ] GET 僅回標準版 RuleClass=0；包含 UI Grid 欄及 DataStamp。保持 `RuleMode`、`RuleModeQty` 和未暴露欄位；RuleClass 1/2 不要出現在 OP101 清單。
- [ ] POST 大小寫正規化 RuleNo、驗證 RuleNo/RuleName/RuleScript 必填與長度（20/50/3000）、RuleType 0 Lot/1 Component；server 設 Creator/CreateDate、RuleClass=0、DataStamp 初值，處理 RuleNo PK 重複。
- [ ] PUT 僅修改允許的定義欄位，使用舊 DataStamp CAS，成功遞增 DataStamp 並由 server 設 Reviser/ReviseDate；不可重設 RuleMode/RuleModeQty。DataStamp 可為 NULL，實作 null-safe version check。
- [ ] 相容 WinForms 儲存 payload：Apply 不帶 SendMail/HoldDispGroup，缺少欄位代表「保持現值」（新增採 DB/legacy 預設）；Confirm 才帶兩欄。不得把省略欄位轉成 null 清空。Legacy 另有新增 Apply 後仍留在新增模式的行為，詳規格。
- [ ] DELETE 沿用 RuleNo 實體刪除；前端多選逐筆 DELETE，部分成功時回報成功/失敗項目。不連帶刪除 `TBLOPRULE`、`TBL_CPOPRULE` 等其他流程法則。
- [ ] Hold Disp Group 選擇器重用 QC405 handoff 的 `GET /api/qc/hold-disposition-groups?searchFieldName=GroupNo&searchFieldValue=`，資料來源 `TBLQCHOLDDISPGROUPBASIS`，相容 WinForms 未傳 IssueState、載入全狀態的行為；不要另建 lookup table/API。SendMail=Yes 必須有群組。
- [ ] 核對 `RuleScript` 僅當字串儲存，不在 API 執行腳本。原生 `OP_Script` 動態編輯器尚未移植，先用公司端純文字編輯器。
- [ ] 先完成 YMES schema/API 實作，補 API 層驗證及 concurrency 驗收後再提交並 push；公司端 DEV localStorage 假資料不能作為正式資料寫入。

## OP102 家用 0169 情境 lookup 建立（2026-12-03）

- [x] 遠端 `"YMES".tblopscenariobasis` 已依 Oracle source DDL 建立空表，`0169_op102_scenario_basis.sql` postcheck 通過、四服務狀態一致；8 欄、ScenarioNo PK、3 NOT NULL、IssueState default 0，沒有授予 app 權限或匯入業務資料。隔離 PG／mock runner 測試與限制詳 [OP102 模組](docs/modules/OP/企業邏輯設定.md)。
- [x] schema 備份 `/opt/ymes/backups/ymes-before-op102-scenario-basis-0169-w77RCMvV.dump` SHA256 `6fddd3d6ff6e95b14475c88e0457ceded0ffa1d755d651a113d7e7e72ccccbd9` 已完整解碼並核 hash；尚未進行還原演練。
- [ ] 後續處理情境 lookup 的資料同步、Function／data ACL、來源 BYTE／CHAR、trigger 等公司待辦及正式 API；空表建立不代表功能可用。

## OP102 家用 0168 主表建立（2026-12-03）

- [x] 遠端 `"YMES".tblopbusinessrulebasis` 已依 Oracle source DDL 建立空表，`0168_op102_business_rule_basis.sql` postcheck 通過、四服務狀態一致；28 欄、BRNo PK、2 NOT NULL、12 個 default 0，沒有授予 app 權限或匯入業務資料。隔離 PG／mock runner 測試與範圍見 [OP102 模組](docs/modules/OP/企業邏輯設定.md)。
- [x] schema 備份 `/opt/ymes/backups/ymes-before-op102-business-rule-basis-0168-aRF2obHD.dump` SHA256 `4d3b31447f6482e337d55330941523f9922de8089e6033a74ed7942a062dba9e` 已解碼並核 hash；尚未進行還原演練。
- [ ] DT 情境 lookup 已由 0169 建立；仍需處理 Function／data ACL、來源欄位 BYTE/CHAR 與 trigger 等公司待辦、正式 API／資料同步；不可把空表建立視為功能完成。

## OP102 企業邏輯設定（公司端 Vue / API handoff，2026-11-18）

請 pull 最新 main，先讀 docs/modules/OP/企業邏輯設定.md、docs/DATABASE_CONNECTION.md 與本段。公司端已完成 /YMES/OP/BusinessRules Vue DEV 頁；主表已由 0168 建立，Production API 與其他依賴仍待實作。Oracle source DDL 與 PostgreSQL CREATE-only 參考：
- database/reference/mestest_op102_business_rule_basis_source_ddl.sql
- database/reference/mestest_op102_business_rule_basis_create.sql
- database/reference/mestest_op102_scenario_basis_lookup_source_ddl.sql
- database/reference/mestest_op102_scenario_basis_lookup_create.sql

資料庫工作：
- [x] `tblopbusinessrulebasis` 已由 0168 建立，`tblopscenariobasis` 已由 0169 建立；不重建現有表。CREATE-only reference 不是 migration，亦不在 MES Oracle 執行 PostgreSQL SQL。
- [ ] 情境表已建立，OP102 DT 下拉應重用此共享 lookup，後續需處理資料同步與受權查詢；OP102 handoff 不要求另外建立情境 CRUD。
- [ ] 企業邏輯主表 Oracle 只有 BRNO PK unique index，無 FK/額外 index；情境表只有 SCENARIONO PK unique index，無 FK/額外 index。

API 工作：
- [ ] 實作登入保護及 OP102 FunctionKey/權限驗證。路由需求：GET /api/operation-business-rules?issueState=all&brNo=、GET /api/operation-business-rules/options、POST /api/operation-business-rules、PUT /api/operation-business-rules/{brNo}、DELETE /api/operation-business-rules/{brNo}、POST /api/operation-business-rules/{brNo}/approve。
- [ ] List 回傳 UI 14 個 Grid 欄位及隱藏 IssueState/DataStamp。Options 回傳已允許的 plugin function/ExecutionFile、FRMBR interface/ExecutionFile、核准 ScenarioNo/Name、BRProdType 與 AllowTimeLimitControl ValueList。前端傳入的 DLL/function 名稱不得被服務端任意載入或執行。
- [ ] POST/PUT 只接受 OP102 畫面欄位，Creator/CreateDate/Reviser/ReviseDate/IssueState/DataStamp 與 Issue Job 權限由 server 控制。修改時保留 KernelModule、KernelFunctionName、ActiveModule 與所有產品線旗標欄位，不得以空 DTO 清空。
- [ ] PUT、已簽核停用、Approve 使用 BRNO + 舊 DataStamp compare-and-swap，成功才遞增 DataStamp；Oracle DataStamp nullable/default 0，實作需有 null-safe CAS 並檢查受影響列數，零列回傳 concurrency conflict。
- [ ] 刪除規則：IssueState 0/-1 實體刪除；2 以 DataStamp CAS 改成 -1 並寫 audit；1 拒絕。多筆刪除是逐筆操作，需回報成功/失敗 BRNo。
- [ ] 核准只接受 IssueState=0，沿用 IssueNo BR BASIS 與共用 Issue Job/Issue Control：沒有簽核設定時直接到 2，有設定則先到 1，callback 核准到 2、退回到 0。多筆需回報逐筆結果與 server EventLog。
- [ ] BRProdType ValueList 來源為 TBLOPBUSINESSRULEBASIS/BRPRODTYPE；AllowTimeLimitControl 清單來源鍵是 TBLOPBUSINESSRULEBASIS/TIMELIMITCONTROL。定義窗會停用兩欄；更新時保留已載入值，沒有提交 null。
- [ ] Manual RuleMethod 可用 FunctionName，或 InterfaceName/InterfaceURL；FunctionName 不可與 Interface/URL 同填。DT 的 ScenarioNo 持久化於 InterfaceName；API options 僅回核准情境。
- [ ] Add/Edit 的 Apply 與 Confirm 使用相同業務欄位；Apply 保持視窗開啟，Confirm 關閉。服務端 audit 一律由登入身分建立。
- [ ] 完成 API、schema、權限與簽核驗收後 commit/push，通知公司端 pull 並接正式 API。公司端本段尚未 build/test/browser 驗收。

# 2026-11-18 公司電腦交接：PRD PD102 產品主檔

先 git pull。詳細來源與欄位規則：docs/modules/PRD/產品主檔.md。Oracle 原始 DDL/字典證據：database/reference/mestest_prd_product_basis_source_ddl.sql；PostgreSQL CREATE-only 結構參照：database/reference/mestest_prd_product_basis_create.sql。ProductProperty DDL 因 DBMS_METADATA 連線 ORA-03135，依 Oracle 字典重建並已標示。Create 檔不是 migration。

本 repo 已有 ProductDto、ProductWriteRequest、MasterDataController、PostgresMasterDataRepository.Products.cs 與 migration 0010 的 ym_product_process/ym_product_bom。這些是 YMES 自有簡化關聯；Oracle DDL 顯示 MES 原生 TBLPRDPRODUCTPROCESS、TBLPRDBOM、TBLPRDBOMMATERIALGROUP、TBLPRDEQPCONSTRAINT、TBLPRDPRODUCTPROPERTY、TBLPRDPRODUCT_PICTURE 也存在。先比對 live PostgreSQL schema/migrations，決定映射或擴充；不要再次建立已存在表，也不可照 CREATE-only 檔直接部署。

待辦：
1. 比對 Product DTO/Request 與 Oracle TBLPRDPRODUCTBASIS 欄位長度、SAP/SOP/ERP、序號、圖片欄位；維持 DataStamp CAS。
2. 保留現有產品列表、CRUD、流程及 BOM API；列表 query keyword 與 ProductDto currentVersion/createdAt 命名需和 Vue 相容。
3. 調整原生產品流程 mapping，核實 MOTypeNo、PSNo/PSOrder、ProcessVersion selector、DefaultProcess、HaveComponent/HaveLevel 與 * 目前版本語意。
4. 實作 Oracle BOM 節點樹、材料群組、指定料、損耗率、遞迴最多五層、投入站及產品/材料節點；比對現有扁平 ym_product_bom，不可直接宣稱等價。
5. 為 TBLPRDPRODUCTPROPERTY、TBLPRDEQPCONSTRAINT、TBLPRDPRODUCT_PICTURE 與圖片 BLOB 補必要 schema/API；先查是否已有 YMES 對應。
6. 依 WinForms 實作 Controlled=1/2 屬性、RulePhase/AttribPhase 的 CPASS 檢查、共用 Issue/Job callback、IssueState/DataStamp；目前 API 的預設流程檢查不等價。
7. 對照 Add/Edit/Copy/Version/Apply；WinForms 讓使用者輸入 ProductVersion，YMES 目前自動加一版，需協調 API 契約與子資料複製。補 ProductType/Unit/serial/SAP_PLNAL lookup 與 ProductMaterialcoexist 檢查。
8. 比對後才新增 migration；執行 migration 前確認 home DB schema/data。正式 API 檢查 PRD BASIS/PD102 權限。
9. API/schema 完成後回報辦公室端，串 integration profile；localStorage 假資料僅供 DEV preview。

產品專用 Vue 頁已從 App.vue 的 product-master 分支載入。DEV 模式有四狀態假資料和主要表單。流程/BOM、Property、Parameter、Business Rule、OPDescription、RecipeGroup 與 Accessory DEV 子視窗已完成；OPDescription/RecipeGroup/Accessory 的 Production API/schema 依本檔 handoff 由家用端處理。Resource、SubOP、Program、Default、RunTime、QC、Packing、eSOP、APS、Bin、GBOM、Import 仍待公司端逐項遷移。

## PRD PD102 產品流程／BOM 子表單 API handoff（2026-11-18 公司端更新）

公司端已依 WinForms 原始碼補上 `ProductProcessEditor.vue` 與 `ProductBomEditor.vue`，並接入產品專用頁。DEV 預覽支援產品流程 ADD/DEL/Apply/Confirm、重複與 Default Process 檢查、Net Flow 檢查；BOM 支援右鍵樹選單、已核准產品查找、假材料查找、節點 Add/Edit/View/Del、Specified、投入點、用量、損耗率、LOTCREATE 限制、替代料群組與五層遞迴樹。所有 DEV 寫入只更新產品專用 localStorage。正式 API 模式兩個子視窗唯讀。

詳細 WinForms 欄位、事件、規則與來源路徑：`docs/modules/PRD/產品主檔子表單.md`。表結構參照仍以 `database/reference/mestest_prd_product_basis_source_ddl.sql` 為準；先核對 YMES migrations/live schema，不可重複建表或直接執行 CREATE-only 參照 SQL。

### 家用端接手

- [ ] 對照 Oracle `TBLPRDPRODUCTPROCESS`，補產品流程查詢/批次儲存契約：MOTypeNo、PSNo、PSOrder、ProcessNo、ProcessVersion (`*` current)、DefaultProcess、HaveComponent、HaveLevel；服務端驗證複合鍵、每一 MOType/PS 唯一 Default 與 Net Flow 單一區段。
- [ ] 對照 `TBLPRDBOM` 及 `TBLPRDBOMMATERIALGROUP`，提供產品/材料/投入 OP lookup、節點新增修改刪除、指定料、投料點 2/3/4、數量、損耗率、材料群組/替代料與最多五層遞迴查詢。
- [ ] 服務端重驗已核准節點、LOTCREATE、企業 TS 批號規則及 BOM 複合鍵；不能只依賴 Vue 欄位檢查。
- [ ] 比較現有 `ym_product_process`/`ym_product_bom` 與 Oracle 原生語意後才決定 mapping / migration；測試完成後回報公司端接正式 API。

公司端此段尚未執行 build、test 或 browser 驗收；DEV 元件採靜態檢閱。Business Rule DEV 已完成，Production API/XML serializer 見本檔後續 handoff；OPDescription DEV 已接入但仍待靜態複核，API/schema 見本檔 OPDescription handoff。RecipeGroup/Accessory/Resource/SubOP/Program/Default/RunTime/QC/Packing/eSOP/APS/Bin/GBOM/Import 仍須依 WinForms 原始碼逐項遷移。Parameter handoff 見本檔前段。

## PRD PD102 產品屬性子表單 API/schema handoff（2026-11-18）

公司端已依 `frmProductProperty.vb`、`frmProductPropertyDef.vb`、`wsPRD`、`clsProduct` 完成 `ProductPropertyMaster.vue` DEV 假資料視窗；正式 API 模式唯讀。詳細欄位、狀態轉移、來源路徑與 API 規格：`docs/modules/PRD/產品主檔產品屬性.md`。既有 Oracle 字典證據在 `database/reference/mestest_prd_product_basis_source_ddl.sql` 的 `TBLPRDPRODUCTPROPERTY`；此表已存在，ProductProperty DDL 為 Oracle 字典重建，勿重建同一表或把 CREATE-only 參照 SQL 當 migration。

### 家用端待辦

- [ ] git pull 後先比對 YMES live PostgreSQL schema/migrations，確認產品屬性表是否已存在及其欄位/PK，避免重複建表。尚缺欄位才新增 migration；Create SQL 僅供 review。
- [ ] 提供 `GET/POST/PUT/DELETE /api/products/{productNo}/versions/{version}/properties`、`POST /api/products/{productNo}/versions/{version}/properties/{propertyNo}/approve`；List 回傳 PK、DefaultValue、PropertySequence、Description、IssueState、DataStamp、Creator/CreateDate/Reviser/ReviseDate。
- [ ] Add/Edit 只接收 ProductNo、Version、PropertyNo、DefaultValue、PropertySequence、Description。Creator/日期/IssueState/DataStamp 由 server 控制；Edit 僅狀態 0，PropertyNo 不可改；Update 用複合鍵+舊 DataStamp CAS。Sequence 限 0..99。
- [ ] SYS Property Basis options 對應 `LoadProductPropertyDefine(PropertyType=5, IssueState=2)`；欄位至少 ElementNo、名稱、DefaultValue、ElementSequence、Controlled。PropertyValue options 對應 `wsSYS.LoadElementValue(ElementNo)`。API 端重用/建立適當 SYS lookup API，不能讓前端提供 Controlled 或有效值清單作為信任資料。
- [ ] Add 與 DefaultValue 更新需服務端驗證 PropertyNo 已核准且值符合 SYS Element/MES Parameter (`ChkElementValueValid`)。
- [ ] Delete：IssueState 0/-1 實體刪除；2 以 DataStamp CAS 設 -1；1 拒絕。多筆逐筆處理，回傳各筆結果，碰到第一筆錯誤即停止後續。
- [ ] Approve 僅接受狀態 0。IssueNo=`PRD PROPERTY` 沒有 Job/Detail 時直接設 2；有簽核 Job 時建 Issue Master、設 1、送第一關通知，callback 再核准/退回。保留 audit/EventLog 並使用 DataStamp。
- [ ] 產品主檔核准由 server 重查 SYS Controlled=1 必填、Controlled=2 空值確認及流程 RulePhase/AttribPhase/CPASS 規則，不接受 Vue 送入的 Controlled 作安全依據。
- [ ] 明確對應 ProductType/無版次屬性的 PRODUCTVERSION sentinel；Oracle 空字串與空白語意需以現有資料/應用層規則定義，避免將 `-1`、`''`、`' '` 混為一談。

公司端未執行 build/test/browser 驗收；Property 的選項只有 DEV 假資料，不連 Oracle/YMES API。Parameter API/schema handoff 見本檔新段落。

## PRD PD102 產品 Parameter Setup API/schema handoff（公司端 2026-11-18）

公司端已依 WinForms `PD_ParameterSetup` Form/Designer、`wsPRD`、`clsProduct` 完成 DEV 樹狀子視窗。請先 pull 最新 `main`。詳細畫面、ContextMenu 權限、欄位、驗證、來源服務與資料表見 `docs/modules/PRD/產品參數設定.md`。Oracle source 結構與 PostgreSQL CREATE-only 參考：

- `database/reference/mestest_prd_parameter_setup_source_ddl.sql`
- `database/reference/mestest_prd_parameter_setup_create.sql`

### 家用端待辦

- [x] 家用端依字典重建來源，以 0157 在遠端建立空 `YMES.tblprdop`，含 `serialno` PK 與 `(productno, productversion, opno)` 非唯一索引；postverify 通過、四服務身分狀態不變，app 未授本表權限。備份及限制詳 [產品參數模組](docs/modules/PRD/產品參數設定.md)，不得重跑 0157。
- [x] 家用端以 0159 在遠端建立空的 `YMES.tblprdoprule`（9 欄、`serialno/ruleno` PK）與 `YMES.tblprdopeqprecipe`（3 欄、無 PK／unique、保留三欄非唯一索引）；postverify 通過、四服務身分一致、app 未授新表權限。備份與限制詳 [產品參數模組](docs/modules/PRD/產品參數設定.md)，不得重跑 0159。
- [ ] 繼續核對產品 Attrib 等其他相依項的 live schema、migration、repository/entity；來源 CREATE-only 只是結構參照，只對確實缺少的項目新增獨立 migration，勿照檔案一口氣建立 8 張表。產品流程正式 API／新表 app 權限尚未開放；兩表原生 trigger、BYTE／CHAR 及來源字元集待公司端補證。
- [ ] 主要 MES 結構為 `TBLPRDOP` (PK SerialNo)、`TBLPRDOPATTRIB` (PK SerialNo/AttribNo/ECNNo/EquipmentType)、`TBLPRDOPRULE` (PK SerialNo/RuleNo)、`TBLPRDOPEQPRECIPE` (無 PK/unique，僅 SerialNo/EquipmentNo/RecipeGroup 非唯一 index)。四表無 DataStamp、IssueState、FK；其中 `TBLPRDOP` 完整原生 trigger inventory 尚未證實，須依公司待辦補查。Oracle 設備關聯表允許資料重複，YMES API 應明確做 duplicate check/交易控制。
- [ ] `TBLPRDOPRULEXML_CLOB`、`TBLPRDOPBUSINESSRULE`、`TBLPRDOPBUSINESSRULERELATION` 已由公司端依實際 service 查明分別供 Rule XML fallback 與 PD102 Business Rule 使用；請沿用該功能 handoff 並先比對 YMES schema。`TBLPRDOPAREA` 是相鄰功能，需追實際 service 後再決定是否納入；不可因參照 SQL 存在就一併建表。
- [ ] 建議讀取產品版本的 Parameter tree；至少回傳 PS/OP、OP SerialNo/NodeID/OPScript、Attrib、Rule、EquipmentNo/RecipeGroup、Recipe Detail。實作 Add OP、Add Condition OP、Attrib/Rule/Equipment 關聯 CRUD；SerialNo 由 server 產生。產品 IssueState!=0 全部唯讀；Server 必須重查產品、PS/OP、權限及 Element/Phase/Rule/Equipment lookup。
- [ ] Attrib API 必須保留 `AttribType` 0 Lot / 1 Component、`AttribSource` 0 KeyIn / 1 Calculate / 2 System / 3 Setup、AttribPhase/Sequence/Value/Script/SaveToLotPropertyNo/QCItemNo 等語意；重做 Element Value、Phase 99、Calculate Script、Setup Default、SaveToProperty/QC Item 驗證。EquipmentType/ECNNo 也是 Oracle Attrib NOT NULL 複合 PK 欄位。
- [ ] **先釐清 Oracle/WinForms 欄位差異再實作 Attrib insert：** MESTEST 字典顯示 TBLPRDOPATTRIB.ECNNO、EQUIPMENTTYPE NOT NULL 且無 Trigger；可讀到的 `wsPRD.AddPRDOPAttrib`/`clsProduct.AddPRDOPAttrib` XML/SQL 路徑未明確帶這兩欄。檢查本機客製 wsPRD、執行時 AdditionalXml、資料庫是否有版本差異；不要塞空字串或假值。
- [ ] 一般 Rule 的 RuleNo/Phase/Script/Type required；CP/FT 專用 Rule 使用不同 service/資料結構，須另核對 RuleClass/CP/FT package API 後再承諾支援。設備候選由產品/OP 可用設備 lookup，Recipe Detail 僅由 RecipeGroup 主檔讀取，產品 OP 只存 RecipeGroup。
- [ ] `DBMS_METADATA.GET_DDL` 本次從 Oracle 連線回 SocketException，但 Windows PowerShell 5.1/ODP.NET 對 ALL_TAB_COLUMNS、ALL_CONSTRAINTS、ALL_CONS_COLUMNS、ALL_INDEXES、ALL_IND_COLUMNS 的唯讀查詢成功；source DDL 因此是 Oracle 字典重建邏輯 CREATE，不含 tablespace/storage。未讀業務資料、未在 Oracle 執行 DDL/DML。連線方式/秘密處理見 `docs/DATABASE_CONNECTION.md`，密碼只留本機受保護設定，不寫入 Git。
- [ ] 實作 API/schema 並 push 後回報公司端；公司端接 API 時保留 `ProductParameterSetup.vue` 的 DEV mode 與 API read-only 行為界線。

公司端未執行 build、test 或 browser 驗收，未連 YMES PostgreSQL，也未部署上述 SQL。

## PRD PD102 Business Rule API/schema handoff（2026-11-18）

- [ ] Pull 最新 main，閱讀 `docs/modules/PRD/產品商業規則.md`、`docs/modules/PRD/產品參數設定.md` 及 `docs/DATABASE_CONNECTION.md` 的 PD102 metadata 紀錄。
- [x] 家用端依 MESTEST 字典重建來源，以 0160 在遠端建立空 `YMES.tblprdopbusinessrulerelation`：7 欄、來源名六欄 PK，postverify 通過、四服務身分一致、app 未授權。備份和限制見 [產品商業規則模組](docs/modules/PRD/產品商業規則.md)，不得重跑 0160。
- [ ] 續比對 `tblprdopbusinessrule` 與 `tblprdoprulexml_clob` 的 live schema／migration，沿用 `database/reference/mestest_prd_parameter_setup_source_ddl.sql`、`mestest_prd_parameter_setup_create.sql`；來源 LONG／CLOB 與 PostgreSQL text 語意仍需核實，勿重建關聯表或原樣執行 CREATE-only。關聯表的原生 trigger、BYTE／CHAR 及來源字元集待公司端補證；正式 API 與 app 權限尚未開放。
- [ ] 實作產品/版次/OP 範圍的 Business Rule 查詢與 ADD/EDIT/DEL/Default API。主表 RuleXmlString 是 Oracle LONG；relation 以 `(ProductNo,ProductVersion,OPNo,FromNode,ToNode,LinkName)` 為 PK；LONG provider fallback 使用既有 CLOB 表。XML 與 relations 同一交易更新/刪除。
- [ ] 保留 `iMESXMLFlow.Serial.FlowToXML/XMLToFlow` 的舊版 XML round-trip，並把 Vue graph DTO 轉譯至 RuleXmlString；不能把 DEV localStorage JSON 直接當正式資料。實作 BR/Phase/Template/Process/OP lookup，NetFlow lookup 需帶 `IsNetFlow`。
- [x] 家用端以 0161 在遠端建立空 `YMES.tblopbusinessrulerelation`，5 欄、來源名四欄 PK，postverify 通過且四服務身分一致，app 未授此表權限；備份與限制見 [作業站主檔模組](docs/modules/OP/作業站主檔.md)，不得重跑 0161。
- [ ] Server 依登入者的 Function/PS 權限與 DB 當前產品 IssueState 驗證；不可接受 client 傳 `PSPrivilege`。依規格實作 Start/End、PASS、輸入/輸出連線與 Phase 驗證，Default 複製 `TBLOPBASIS` XML 及 `TBLOPBUSINESSRULERELATION`，回報錯誤不可吞例外。0161 僅建立空結構，正式 API／必要權限尚未完成；來源 trigger／額外索引／BYTE/CHAR 待公司端補證。
- [ ] 此功能不需要建立新的 Oracle 表；migration 僅在 YMES live schema 比對後確有缺漏才新增。完成 API/schema 後通知公司端 pull，接正式 API 與 serializer。

## PRD PD102 Business Rule DEV UI（2026-11-18）

- [x] 核對真實入口 `btnBusinessRule_Click`、`frmProductOPBusinessRule`/Draw、WinForms Designer、`wsPRD`、`clsProduct`、Service graph validation；排除名稱相近但不同的 `PD_PRDOPRule_THEIL_BU1`。
- [x] 完成產品 OP 清單/圖形預覽及 Default/Close 版面、Add/Edit/多選 Del、圖形節點/連線/Phase 編輯、NetFlow readonly 的 DEV UI，接至 ProductBasisMaster 並只寫專用 localStorage。
- [x] 新增 `docs/modules/PRD/產品商業規則.md`；重用 Parameter 階段已查到的三張 Oracle 表與既有 DDL/PG CREATE 參照，沒有重複 Oracle query、沒有新增表或 CREATE SQL。
- [ ] Production API、OP/Phase/Business Rule/Template lookup、Lassalle XML serializer 尚待家用端完成；Default、樣板及 catalog 現在仍為 DEV 假資料。
- [ ] 公司端未執行 build/test/browser。OPDescription、RecipeGroup、Accessory DEV/DDL handoff 已分別記於本檔後續段落；辦公室端接續 Resource。


## PRD PD102 OPDescription API/schema handoff（2026-11-18 公司端更新）

- [ ] Pull 最新 main，閱讀 `docs/modules/PRD/產品作業站說明.md`、`docs/modules/PRD/產品主檔.md` 及 `docs/DATABASE_CONNECTION.md` 的 OPDescription 查詢紀錄。
- [ ] 比對 YMES PostgreSQL live schema、migration、entity/repository；公司端搜尋目前未找到 OPDescription 專用 API/schema。Oracle source DDL 與 PG CREATE-only 參照為 `database/reference/mestest_prd_op_description_source_ddl.sql`、`mestest_prd_op_description_create.sql`。只在 live schema 確認缺少時建立 forward migration，不照 CREATE-only 直接部署。
- [ ] 表欄位：ProductNo varchar(50)、ProductVersion varchar(5)、OPNo varchar(20) 必填複合 PK；Description varchar(255) nullable；DataStamp numeric(11,0) nullable default 0；Creator/Reviser varchar(10)、CreateDate/ReviseDate nullable。無 FK、trigger、其他 index。
- [ ] 實作產品/版本範圍 OPDescription GET/POST/PUT/DELETE。GET 依登入者 PS 權限過濾並 join OP lookup；POST 驗證產品 IssueState=0、OP 在產品已設定且有權限的流程範圍、同產品版本 OPNo 唯一；PUT 以複合鍵 + DataStamp CAS 原子更新 Description、Reviser/ReviseDate，衝突回 409；DELETE 要求明確 OPNo 並實體刪除。
- [ ] 提供同等 WinForms 查找：產品流程 lookup、指定流程的 Expand Process OP lookup；server 依 session 決定 PS 權限，排除已存在於目前產品/版本的 OPNo，OP 說明初值取 `TBLOPBASIS.Description`。不可信任 client 傳入 PSPrivilege、IssueState 或 audit 欄位。
- [ ] UI 多選 DEL 是逐筆呼叫、遇錯停止且保留前面成功刪除；API 若提供批次 endpoint，需定義並回傳部分成功結果。產品 Copy/Version 需保留 Core `CopyPRDOPDescription` 行為；Product Load Default 的 Description 是另一個功能，不要塞進此子視窗 CRUD。
- [ ] 完成後同步 API contract/schema migration 與文件、push main，通知公司端接正式 API。DEV localStorage 不能寫入正式 DB。

## PRD PD102 RecipeGroup API/schema handoff（2026-11-18 公司端更新）

- [ ] Pull 最新 main，閱讀 `docs/modules/PRD/產品RecipeGroup.md`、`docs/modules/PRD/產品主檔.md` 與 `docs/DATABASE_CONNECTION.md` metadata provenance。
- [ ] Oracle source DDL 與 PostgreSQL CREATE-only 參照為 `database/reference/mestest_prd_recipe_group_source_ddl.sql`、`mestest_prd_recipe_group_create.sql`。先查 YMES live schema、migration、entity/repository；僅當 assignment relation 或必要 lookup 確實不存在時新增 forward migration。`TBLPRDRECIPEBASIS` 是共用 Recipe 主檔，不能重複建表。
- [ ] Oracle `TBLPRDRECIPE` 為 `(ProductNo varchar(50), ProductVersion varchar(5), RecipeGroup varchar(50))` 必填複合 PK，無 audit 欄、無 FK/index/trigger（PK unique index 除外）。`TBLPRDRECIPEBASIS` 為 `(RecipeGroup varchar(50), RecipeVersion numeric(2,0))` 複合 PK；RecipeVersion default 0 NOT NULL、IssueState default 0 nullable、CurVersion default 0 NOT NULL、DataStamp default 0 nullable，其餘 Description/Audit nullable；無 FK/trigger/額外 index。
- [ ] 提供產品版本 RecipeGroup GET、已核准目前版 RecipeGroup lookup、單筆 POST 指派與要求明確 RecipeGroup 的 DELETE；不提供 Edit（WinForms EDIT 隱藏，service 也沒有實際更新）。Lookup 對應 `TBLPRDRECIPEBASIS` 的 `CurVersion=1 AND IssueState=2`，新增時 server 重新檢查，不信任 client。
- [ ] 入口傳入 IssueState，但 `frmProductRecipe` 不用狀態限制 ADD/DEL；新 API 先保留這項 legacy 行為並檢查登入者對產品的權限。若要加狀態限制，需另有業務規則依據。
- [ ] WinForms 多列刪除逐筆呼叫、遇錯停止且保留先前成功結果。API 若做批次需定義 partial result；單筆 DELETE 不可省略 RecipeGroup，避免 Core 預設刪除產品版本全部關聯。
- [ ] 產品 Copy/Version 需保留 `CopyPRDRecipe`：先清除目標版本 RecipeGroup 關聯，再複製來源關聯。Product Recipe Apply/Confirm/Close 綁定原生指派語意；完成 schema/API/文件後 push main，通知公司端接正式 API。DEV localStorage 不寫正式 DB。

## PRD PD102 Accessory API/schema handoff（2026-11-18 公司端更新）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/PRD/產品配件設定.md`、產品主檔規格與 DB connection 的 Oracle metadata provenance。
- [x] 核對 live schema 後，依 `database/reference/mestest_prd_accessory_source_ddl.sql`／`mestest_prd_accessory_create.sql` 用 0155 建立 `YMES.tblprdaccessory`；6 欄／五欄 PK，`ymes_app` 未授權。備份與 postverify 見 [產品配件模組](docs/modules/PRD/產品配件設定.md)；不得重跑 0155。
- [ ] 核實來源 VARCHAR2 BYTE／CHAR 與 source charset；PD102 配件正式 API／必要權限尚未開放。
- [ ] Source `TBLPRDACCESSORY` 欄位：ProductNo varchar(50)、AccessoryType varchar(50)、AccessoryNo varchar(50)、ProductVersion varchar(5)、OPNo varchar(20) DEFAULT `'*'`、OPName varchar(200)；五欄 `(ProductNo,ProductVersion,OPNo,AccessoryType,AccessoryNo)` 複合 PK；OPName nullable；無 FK、trigger、其他 index（PK unique index 除外）。
- [ ] 重用配件功能既有 `tbleqpaccessorytype`、`tbleqpaccessorybasis` lookup/API，不要新增同義表。提供產品/版本配件 GET、PS 權限下的產品流程 OP lookup、AccessoryType 與 AccessoryNo lookup。
- [ ] 實作以單一 ProductNo/ProductVersion/OPNo 更新設定的 API，支援指定多個 AccessoryNo 與 `'*'` 全部模式；定義空 multivalue 是否清空該類別、操作是否以 transaction 原子替換。WinForms client 只證明 Update 帶單一 OPNo/OPName 與 multivalue、DEL 逐筆帶 OPNo/OPName/AccessoryType；`wsPRD`/`clsProduct` 實作不在 client source，需查服務/Core 確認替換範圍及 Copy/Version 行為。
- [ ] Delete 必須明確限定 ProductNo、ProductVersion、OPNo、AccessoryType。UI 多選逐筆處理，遇錯停止並保留先前成功結果；批次 endpoint 若實作需回傳逐筆結果。
- [ ] Server 依登入身分驗證產品、流程/PS 權限及配件 lookup，不接受 client 自傳 PSPrivilege、OPName/audit 身分或 IssueState。完成 API/schema/文件後 push main 通知公司端；DEV localStorage 資料不可送進正式 API。

公司端此段未執行 build/test/browser、未連 YMES PostgreSQL、未部署 SQL。

## PRD PD102 Resource API/schema handoff（2026-11-18 公司端更新）

- [ ] Pull 最新 main，閱讀 docs/modules/PRD/產品作業區域設定.md、docs/modules/PRD/產品主檔.md 和本檔 handoff。
- [ ] 不新增表或 CREATE SQL：Oracle source/PG CREATE 參照已存在。TBLPRDOPAREA：database/reference/mestest_prd_parameter_setup_source_ddl.sql / mestest_prd_parameter_setup_create.sql；TBLOPAREA：mestest_operation_and_system_source_ddl.sql / mestest_operation_and_system_create.sql；TBLSMDAREABASIS：mestest_smd_area_basis_source_ddl.sql / mestest_smd_area_basis_create.sql。仍先核對 YMES live schema/migrations，不可因參考 CREATE 檔重建有資料的表。
- [ ] 核對 TBLPRDOPAREA 五欄與 PK (ProductNo,ProductVersion,OPNo,AreaNo)：前四欄 NOT NULL，DefaultArea numeric(1,0) nullable，無 audit/DataStamp/FK/trigger/額外 index。AreaName、FactoryNo 是 SMD Area lookup 顯示欄，不可存入此表。
- [ ] 實作登入保護 API：GET 產品/版次 OP Area 清單及指定 OP 明細；PUT 以 (ProductNo,ProductVersion,OPNo) 全量取代 areas:[{areaNo,defaultArea}]；DELETE 必須帶完整產品、版次、OP 範圍並刪該 OP 全部區域。WinForms 新增/修改都呼叫同一 UpdEditPRDOPArea，來源註解要求全刪全增；家用端查 Core/Service 確認 transaction/空集合語意，更新需原子執行。
- [ ] 提供產品版次流程 lookup、指定 Process/Version 的 OP NodeType=0 lookup、OP 的 TBLOPAREA 查找、Area Basis lookup。重用 PRS、OP、SMD 的既有 API/table，不新增同義表。新增模式初始區域由 OP Area Map 載入；修改模式載入目前產品 OP Area，兩者選項範圍按 WinForms 原 service 行為查證。
- [ ] Server 從登入者權限決定 PSPrivilege；不接受 client 的 PSPrivilege、IssueState 或 audit identity。對產品當前 IssueState、OP/PS 權限、Area 存在及關聯範圍重新驗證。PUT 要拒絕重複 AreaNo，並要求恰一筆 DefaultArea=1；UI Delete 一次確認後逐 OP 呼叫，遇錯停止並保留先前已成功項目。
- [ ] 查 LoadPRDOPArea 的 DefaultArea 篩選、LoadOPResourceDefine lookup 範圍、DelPRDOPArea 精確刪除條件及 CopyPRDOPArea 產品 Copy/Version 行為。規格記錄來源 client 無法證明之處；核對後更新模組規格。
- [ ] 完成 YMES schema/API/DTO 與文件後 commit/push main，通知公司端接 Production API。公司端 Resource DEV 已完成；未執行 build/test/browser，未連 YMES PostgreSQL、未部署 SQL。

## PRD PD102 SubOP API/schema handoff（2026-11-18 公司端更新）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/PRD/產品子作業設定.md`、`docs/modules/PRD/產品主檔.md` 與本檔 handoff。
- [x] Oracle source DDL：`database/reference/mestest_prd_subop_source_ddl.sql`；PostgreSQL CREATE-only 參照：`database/reference/mestest_prd_subop_create.sql`。家用端核實全 schema 無同名表與索引後，以 `0154_pd102_product_subop.sql` 於遠端建立 `YMES.tblprdopsubop`；postverify 確認 11 欄、四欄 PK，`ymes_app` 無該表權限，四容器 ID／健康不變。備份與驗證見 [PD102 SubOP 模組](docs/modules/PRD/產品子作業設定.md)。
- [ ] 核實 Oracle VARCHAR2 BYTE／CHAR、來源字元集與 PostgreSQL 長度差異，並確認空字串／NULL、數值語意。0154 只建結構，SubOP Production API、必要權限及隔離／正式驗收尚未完成。
- [ ] 專用關聯表 `tblprdopsubop` 欄位：`productno varchar(50)`, `productversion varchar(5)`, `opno varchar(20)`, `subopsequence numeric(4,0)`, `subopno varchar(20)`, `subopname varchar(100)` 全為 NOT NULL；`creator varchar(10)`, `createdate timestamp`, `datastamp numeric(11,0) DEFAULT 0`, `reviser varchar(10)`, `revisedate timestamp` nullable。PK `(productno,productversion,opno,subopsequence)`；Oracle 無 FK、trigger 或非 PK index。不要與共用 OP 主檔 `tblopsubopbasis` 混用，也不要重建已存在的 OP 主檔表。
- [ ] 提供產品/版次 SubOP 清單、尾端新增、指定序號插入、修改、多選/單列刪除與序號整理 API。Insert 的後續序號位移與新增需在同一 transaction；Delete 精確限定產品、版次、OP、Sequence。WinForms 多選是逐筆呼叫、遇錯停止且保留此前成功刪除；若改批次 API，要表達部分成功結果。
- [ ] OP lookup 重用產品流程 OP 查詢及 `PSPrivilege=True` 範圍；由登入者權限在 server 計算 PSPrivilege，不信任 client 傳入的權限、Creator/Reviser、IssueState、OPNo 或 DataStamp 更新值。此子表單未按產品 IssueState 限制，資料表無 IssueState/Approval 欄，維持來源行為。
- [ ] Edit 依舊以 DataStamp 做 optimistic concurrency；欄位 nullable/default 需保留，確認舊資料 DataStamp NULL 的更新語意。Sort 對各 OP 重新編成 1..N，只更新序號。
- [ ] 完成 live schema/API/DTO/migration 與文件後 push `main`，通知公司端接正式 API；公司端目前只有 DEV 假資料，未執行 build/test/browser、未連 YMES PostgreSQL、未部署 SQL。

## PRD PD102 Program API/schema handoff（2026-11-18 公司端更新）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/PRD/產品程式指派.md`、`docs/modules/PRD/產品主檔.md` 與本檔 handoff。
- [ ] Oracle source DDL：`database/reference/mestest_prd_program_source_ddl.sql`；PostgreSQL CREATE-only：`database/reference/mestest_prd_program_create.sql`。先檢查 YMES live schema、migration、entity/repository；`tblprdprogrambasis` 已在 first-phase bootstrap，先核對欄位並修正既有 schema mapping，不要重複建立。只在確認 `tblprdproductprograms` 不存在時新增 forward migration。
- [ ] `tblprdprogrambasis` 欄位：ProgramNo varchar(50) NOT NULL PK；ProgramType varchar(10) nullable；IssueState numeric(1,0) DEFAULT 0 NOT NULL；Creator varchar(10)、CreateDate timestamp、Description varchar(255) nullable。`tblprdproductprograms` 為 ProductNo varchar(50)、ProductVersion varchar(5)、ProgramNo varchar(50) 三欄 NOT NULL，複合 PK `(productno,productversion,programno)`；無 FK、trigger 或 PK 以外 index。
- [ ] 提供登入保護的 Program option GET 與產品版次 assignments GET。WinForms `LoadProgram()` 不傳 IssueState 條件，option lookup 不過濾 Program IssueState；UI 欄位為 ProgramNo/ProgramType/Description。
- [ ] 提供完整替換 API `PUT /api/products/{productNo}/versions/{version}/programs`；同一 transaction 內刪除該版次現有關聯並插入勾選清單。空清單代表清除全部。驗證 ProgramNo 存在、去重、登入者有產品版次設定權限。
- [ ] 只有產品 IssueState=0 時允許儲存。舊畫面在其他狀態仍允許勾選，但 Confirm disabled；API 必須 server-side 再檢查狀態與權限，不信任 client 的 IssueState/identity。
- [ ] 完成 schema/API/DTO/文件後 push main，通知公司端接正式 API。公司端目前只完成 DEV localStorage，Production API 未接線；未執行 build/test/browser、未連 YMES PostgreSQL、未部署 SQL。

## PRD PD102 Default API/schema handoff（2026-11-18 公司端更新）

- [ ] Pull 最新 `main`，閱讀 `docs/modules/PRD/產品預設設定.md`、`docs/modules/PRD/產品主檔.md` 與本段 handoff。
- [ ] Oracle APS product source DDL：`database/reference/mestest_prd_default_aps_source_ddl.sql`；PG CREATE-only：`database/reference/mestest_prd_default_aps_create.sql`。先查 YMES live schema、migrations、first-phase bootstrap；APS bootstrap 有欄位曾標示為推測，不能直接執行 CREATE-only 或重建既有表。
- [ ] `tblprdprsopapssetup` PK `(productno,productversion,motypeno,nodeid)`；`tblprdprsopapssetupdetail` PK `(productno,productversion,motypeno,nodeid,equipmentno)`。兩張 Oracle 表都存在；欄位、nullable/default 與字典證據見功能規格及 SQL reference。流程 APS `tblprsopapsbase/detail` 已由 PS104 提供，先比對 YMES schema，不建立重複表。
- [ ] 實作登入保護的批次 Default API。請求攜帶 ProductNo、ProductVersion、DefaultOP (1=All PS OP、2=Product Process OP)、Parameter/BusinessRule/Description/OPResource/QCItem/SubOP/APS 旗標；API 端從 DB 展開 OP，重新驗證 IssueState=0、產品流程/PS 權限、來源預設已核准。禁止信任 client 的 OP 清單、IssueState 及 audit identity。
- [ ] 對照 `clsProduct.UpdPRDOP_BatchDefault`：此功能可能重建 `TBLPRDOP`、Parameter/Attrib/Rule、BusinessRule/Relation/XML CLOB、Description、OPArea、QCItem、SubOP 及 APS setup/detail。查清空來源時的清除行為、未勾項目的保留範圍、Parameter ECN 例外及實際交易邊界後，才決定 API transaction。
- [ ] 注意 WinForms APS checkbox 在 `ExecuteAPS` 未啟用時隱藏但 Designer 預設 checked；QCItem 預設由 `PRDDefault_QCItemAutoChecked` 決定。核對舊 client 送旗標行為並寫入規格，避免 UI/API 默默改變資料。
- [ ] 只有 live schema 確認缺表/缺欄才新增 migration；完成 API/DTO/錯誤處理後更新規格及 TODO，commit/push `main`。公司端 Default 目前只有 DEV localStorage；Production API 未接線，未部署 SQL。

## PRD PD102 RunTime 家用端 handoff（2026-11-18）

- [ ] 先比對 live schema、first-phase bootstrap 與 migration history。以 [RunTime 規格](docs/modules/PRD/產品標準工時.md)、[Oracle 邏輯 DDL](database/reference/mestest_prd_run_time_source_ddl.sql) 及 [PostgreSQL CREATE-only](database/reference/mestest_prd_run_time_create.sql) 核對 `tblprdruntimesetup` 與六張既有 lookup 表。來源 RunTime 表沒有 PK、unique、FK、索引或 trigger。
- [ ] 實作登入保護的產品版次 RunTime GET／PUT。GET 依產品 OP 區域、設備／群組與設備類型預設展開，再套用已存設定。PUT 拒絕空清單，核對伺服器計算的列身分、精度、權限與同版次並發，全量替換必須在同一 transaction。核對 Fix/Var 工時及 WorkPrice 欄位是否須為其他流程保留。
- [ ] 驗收無設備、設備直掛／群組重複、首次儲存、整批替換、錯誤回滾、並發、Copy／刪除、稽核及權限。公司端 RunTime 已提供 DEV localStorage 操作，正式模式待 API 接線。

## PRD PD102 QC Item 家用端 handoff（2026-11-18）

- [ ] 依 [QC Item 規格](docs/modules/PRD/產品品管項目設定.md) 先比對 live schema 和 migration history。`TBLPRDQCITEM.XX_FREQ` 為目前 MESTEST 已確認的 nullable 欄位。沿用既有 OP、QC 目錄及 BindLog，評估需要的 forward migration。
- [ ] 實作產品版次／OP 範圍 GET/PUT。按伺服器可用目錄驗證項目、PS 權限、LotIsValid、InLine 檢驗旗標和主鍵，以完整清單替換該 OP，支援清空，保留其他 OP，妥善處理 BindLog 與並發。
- [ ] QC Import、QC Chart 檔案解析及檢查／寫入仍待接續，見規格中的 WinForms 與 Service 路徑。公司端目前已完成 DEV 指派表單。

## PRD PD102 Packing Set 家用端 handoff（2026-11-18）

- [ ] 依 [Packing Set 規格](docs/modules/PRD/產品包裝設定.md) 核對 live schema、first-phase、既有 migrations 及七表的 [Oracle 邏輯 DDL](database/reference/mestest_prd_packing_set_source_ddl.sql)／[PostgreSQL CREATE-only](database/reference/mestest_prd_packing_set_create.sql)。產品包裝數量沿用產品主檔，保留序號主表索引與 PK 的差異紀錄。
- [ ] 接三階 Pack Setting、配件 CRUD／整批 Copy 及多階 Rule Map API。以伺服器權限、產品 IssueState、DataStamp、Current／Specified 規則版次和使用中批次作為寫入條件。
- [ ] 公司端已完成 Serial Rule、Label Rule／Multi View 和 DEV 欄位預覽；家用端待核對序號長度 100 與 Oracle 欄位精度、2D 分隔符、標籤引擎、檔案路徑權限與批次寫入。

## PRD PD102 EQPCapItem 家用端 handoff（2026-11-18）

- [ ] 依 [設備能力項目規格](docs/modules/PRD/產品設備能力項目.md) 核對 `tblprdopcapitem`、共用 `tblemseqpcapbasis`、`tblopbasis` 與 live schema／migration history。只補缺漏的表或欄位。
- [ ] 實作產品版次設備能力 CRUD、OP／CapItem lookup、同版次 Copy、新舊 DataStamp 衝突、稽核和多選刪除語意。伺服器驗證 IssueState、權限、主鍵及 CapValue 資料型別與長度。

## PRD PD102 eSOP 家用端 handoff（2026-11-18）

- [ ] 依 [產品電子作業指導書規格](docs/modules/PRD/產品電子作業指導書.md) 核對 `tblprdesopbasis`、first-phase 和 live schema。沿用 OP／SubOP 及參數，依需求補缺漏的 migration。
- [ ] 實作產品版次的 eSOP CRUD、Position／SubOP／文件 lookup 與授權存取。正式 Position／文件模型對照 EAI 的 `station.get`、`sop.get`。DEV 目前只用假資料或檔名，不讀檔案內容。

## PRD PD102 EquipmentSpec 家用端 handoff（2026-11-18）

- [ ] 依 [產品設備參數規格](docs/modules/PRD/產品設備參數規格.md) 核對 `tblprdequipmentspec`、`tbleqpparameterbasis`、live schema 和既有 migrations。
- [ ] 實作依流程與 PS 權限找設備、設備參數目錄與產品規格合併查詢、整批 PUT。驗證四欄順序、精度、可用參數與稽核來源，固化整批交易及並發語意。

## PRD PD102 APS Integration 家用端 handoff（2026-11-18）

- [ ] 依 [產品 APS 規格](docs/modules/PRD/產品APS整合.md)，對照 Default／PS104 的四張既有 APS 表 DDL 與 live schema，沿用共用結構。
- [ ] 實作產品版次／MOType／Node 主設定與設備明細 API。伺服器重新驗證流程、設備、群組與權限，主設定 Update／Delete 及設備明細重建保持同一交易。

## PRD PD102 Bin 家用端 handoff（2026-11-19）

- [ ] 依 [產品 Bin 規格](docs/modules/PRD/產品Bin定義.md) 及兩張表的 [CREATE-only 參考](database/reference/mestest_prd_bin_create.sql) 核對 YMES live schema，確認是否需要 migration。
- [ ] 實作依產品版本載入系統 Bin 目錄與整組定義，並提供交易式整批替換。確認 `IssueState`、空清單清除、Good／OS Bin 檢查與操作者稽核。

## PRD PD102 GBOM 家用端 handoff（2026-11-19）

- [ ] 依 [GBOM 規格](docs/modules/PRD/產品GBOM匯入匯出.md) 核對共用流程表、客製表 CREATE-only 參照與 PP02／PP05 資訊記錄來源。MESTEST 的 `XX_TBLWIPINFORECORD` 為 INVALID。
- [ ] 實作 Excel 驗證、產品流程與 BOM 的交易、檔案備份與原始檔下載，定義備份失敗後的恢復流程。

## PRD PD102 產品 Import 家用端 handoff（2026-11-19）

- [ ] 依 [產品資料匯入規格](docs/modules/PRD/產品資料匯入.md) 核對產品／類別／流程及子表的 live schema，沿用產品和 PS104 參考並檢查 `tblprdtype`。
- [ ] 實作五張工作表預檢、依流程與產品群組匯入、各組結果、取消與 SYS 範本權限。Vue DEV 目前可預覽流程並新增主檔假資料。

## PRD PD102 Expand All 家用端 handoff（2026-11-19）

- [ ] 依 [產品流程展開規格](docs/modules/PRD/產品流程展開.md)，核對共用流程與作業表；按 `IsNetFlow`、產品流程版次和工單類型實作唯讀 API。

## PRD PD101 產品類別資料家用端 handoff（2026-11-19）

- [ ] 依 [產品類別規格](docs/modules/PRD/產品類別資料.md) 核對 `tblprdtype` 和 `ProductVersion='-1'` 共用表，沿用既有 CREATE-only。
- [ ] 實作類別 API、狀態及 DataStamp、區段權限、交易式完整 Copy 和類別範圍的刪除。

## PRD PD103 製程模組資料家用端 handoff（2026-11-19）

- [ ] 依 [製程模組規格](docs/modules/PRD/製程模組資料.md) 核對 live schema、`tblprdmodulebasis` 與共用子表鍵。
- [ ] 實作模組版次、簽核與目前版切換、區段權限、完整複製與匯入，確保共用子表可區別模組及產品。

## PRD PD104 產品內容查詢家用端 handoff（2026-11-19）

- [ ] 依 [產品內容查詢規格](docs/modules/PRD/產品內容查詢.md) 對照既有 PD102 schema，實作候選查找、版次內條件交集、分頁、資料權限及欄位設定。

## PRD PD105 產品參數群組家用端 handoff（2026-11-19）

- [ ] 依 [產品參數群組規格](docs/modules/PRD/產品參數群組.md) 核對群組／明細 schema，實作版次、明細、交易式複製、簽核與目前版切換。

## PRD PD106 生產時間限制家用端 handoff（2026-11-19）

- [ ] 依 [生產時間限制規格](docs/modules/PRD/生產時間限制.md) 核對三張表、Hold 原因的版次長度差異和既有 YMES schema。
- [ ] 實作唯讀候選、複合鍵更新、核准與刪除；交易中保存歷程、限制與 Hold 原因。

## PRD PD107 標籤設定家用端 handoff（2026-11-19）

- [ ] 依 [標籤設定規格](docs/modules/PRD/標籤設定.md) 核對主檔與明細 schema，實作交易式內容更新、權限、具名欄位預覽與正式引擎接入。

## PRD PD108 產品標籤對應設定家用端 handoff（2026-11-19）

- [ ] 依 [產品標籤對應規格](docs/modules/PRD/產品標籤對應設定.md) 核對對應表與作業參數，實作對應 CRUD、候選及批次設定 PrintLabel，處理明確對應優先和逐列交易。

## PRD PD109 產品作業站預設家用端 handoff（2026-11-19）

- [ ] 依 [產品作業站預設規格](docs/modules/PRD/產品作業站預設.md) 沿用 PD102 共用表，實作候選及依作業範圍執行的 Default／Amend、每版交易、進度與取消。

## PRD PD110 產品作業站修正家用端 handoff（2026-11-19）

- [ ] 依 [產品作業站修正規格](docs/modules/PRD/產品作業站修正.md) 沿用 PD109 Amend API、schema 與權限，帶入 PD110 固定六項。

## PRD PD111 產品作業站批次複製家用端 handoff（2026-11-19）

- [ ] 依 [產品作業站批次複製規格](docs/modules/PRD/產品作業站批次複製.md) 沿用共用表，實作版次／ECN 檢查、每版交易、SerialNo 關聯複製與取消。

## PRD PD112 包裝規則設定家用端 handoff（2026-11-19）

- [ ] 依 [包裝規則規格](docs/modules/PRD/包裝規則設定.md) 核對七張表、產品與規則版次鍵及現有遷移，實作主檔、子表、正式用量與標籤引擎。

## PRD PD113 產品包裝規則對應家用端 handoff（2026-11-19）

- [ ] 依 [包裝規則對應規格](docs/modules/PRD/產品包裝規則對應設定.md) 沿用 PD102 對應及 PD112 候選 API，實作 `*` 及 WIP／庫存使用中卡控。

## PRD PD114 自定義流程卡家用端 handoff（2026-11-19）

- [ ] 依 [自定義流程卡](docs/modules/PRD/自定義流程卡.md) 核對主檔與明細 CREATE-only、DataStamp 及 WIP／報表引擎依賴。

## PRD PD115 產品流程卡對應家用端 handoff（2026-11-19）

- [ ] 依 [產品流程卡對應設定](docs/modules/PRD/產品流程卡對應設定.md) 核對 CREATE-only、候選 API、DataStamp、`*` 及正式列印呼叫端。

## PRD PD116 產品品管項目規格匯入家用端 handoff（2026-11-19）

- [ ] 依 [產品品管項目規格匯入](docs/modules/PRD/產品品管項目規格匯入.md) 沿用 PD102／QC302 CREATE，實作業務預檢、整批交易、規格歷史與範本匯出。

## PRD PD117 GBOM 批次匯入家用端 handoff（2026-11-19）

- [ ] 依 [GBOM 批次匯入](docs/modules/PRD/GBOM批次匯入.md) 沿用現有產品、流程與客製表，實作逐檔預檢、每產品版次交易、原檔備份、逐檔結果與 SAP 相依。

## PRD PD202 FT 測試程式家用端 handoff（2026-11-19）

- [ ] 依 [FT 測試程式](docs/modules/PRD/FT測試程式.md) 核對主檔與軟體 Bin CREATE、硬體 Bin、簽核、DataStamp 及檔案管理。

## PRD PD204 電性抽樣規則家用端 handoff（2026-11-19）

- [ ] 依 [電性抽樣規則](docs/modules/PRD/電性抽樣規則.md) 核對主從 CREATE、系統 Bin、DataStamp、簽核和執行函式。

## PRD PD206 產品抽樣頻率規則家用端 handoff（2026-11-19）

- [ ] 依 [產品抽樣頻率規則](docs/modules/PRD/產品抽樣頻率規則.md) 核對 CREATE、萬用範圍鍵、各頻率欄位與 WIP 執行。

## PRD PD901 產品作業站標工維護家用端 handoff（2026-11-19）

- [ ] 依 [產品作業站標工維護](docs/modules/PRD/產品作業站標工維護.md) 核對主表、歷史、SAP_KTEXT 與內部版次、查詢、匯入交易及轉 SAP。

## PRD OVERSTAY 產品作業站 Overstay 家用端 handoff（2026-11-19）

- [ ] 依 [產品作業站 Overstay 維護](docs/modules/PRD/產品作業站Overstay維護.md) 核對主表與歷史、舊匯入三欄範圍和實際六欄主鍵、異常群組及交易。

## PRD OP RULE 產品作業站法則家用端 handoff（2026-11-19）

- [ ] 依 [產品作業站法則維護](docs/modules/PRD/產品作業站法則維護.md) 核對已存在的作業站 DDL、新增的歷史 DDL、CP／FT 條件及批量替換／匯入交易。

## PRD PDP01 晶圓良率與出貨報告家用端 handoff（2026-11-19）

- [ ] 依 [晶圓良率與出貨報告維護](docs/modules/PRD/晶圓良率與出貨報告維護.md) 核對四表 CREATE、候選、ComboSeqNo、停用及報告檢查。

## PRD PDP02 晶圓測試程式定義家用端 handoff（2026-11-19）

- [ ] 依 [晶圓測試程式定義](docs/modules/PRD/晶圓測試程式定義.md) 核對 CP 程式／Bin CREATE、匯入、簽核、DataStamp 與檔案管理。

## PRD PDP03 產品晶圓法則管制家用端 handoff（2026-11-19）

- [ ] 依 [產品晶圓法則管制管理](docs/modules/PRD/產品晶圓法則管制管理.md) 核對摘要／明細 CREATE、合併格、ImportType、原始列欄及正式腳本。

## PRD PDP04 產品晶圓圖疊圖規則家用端 handoff（2026-11-19）

- [ ] 依 [產品晶圓圖疊圖規則設置](docs/modules/PRD/產品晶圓圖疊圖規則設置.md) 核對三表、核准、批次複製、範本及正式疊圖引擎。

## PRD PDB01 挑片規則家用端 handoff（2026-11-19）

- [ ] 依 [挑片規則設定](docs/modules/PRD/挑片規則設定.md) 核對兩張 CREATE、區段欄位、同類倉庫、DataStamp 及條件執行。

## PRD PDB02 產品設定_封測家用端 handoff（2026-11-19）

- [ ] 依 [產品設定_封測](docs/modules/PRD/產品設定封測.md) 核對既有產品主檔、ECN 六表、正式 WIP 清線、SEN 批號及封測 API。

## PRD PDB04 檔案上傳基本資料家用端 handoff（2026-11-19）

- [ ] 依 [檔案上傳基本資料](docs/modules/PRD/檔案上傳基本資料.md) 核對檔案類型 CREATE、DataStamp、正式連線與伺服器端憑證。

## PRD PDB05 測試程式檔案管理家用端 handoff（2026-11-19）

- [ ] 依 [測試程式檔案管理](docs/modules/PRD/測試程式檔案管理.md) 核對檔案／歷程 CREATE、程式版本鍵、核准類型、傳輸與交易一致性。

## WIP WP201 生產批執行家用端 handoff（2026-11-19）

- [ ] 先 pull 最新 main，閱讀 WP201 規格、Oracle source DDL 三檔與 database/reference/mestest_wip_wp201_create.sql。此 CREATE-only 有 39 張來源表，不代表要新增 39 張 schema。
- [ ] 對照 YMES PostgreSQL live schema/migrations，沿用 WP101/WP102、OE、PRS、EQP、QC/SPC、INV 共用物件；只替缺表補 forward migration。Create reference 不含 FK、Check、secondary index 與 Oracle storage/index tablespace clauses。
- [ ] 規劃登入保護的 Lot 查詢、lookup 與 POST ExecuteLot command；不得 GET 修改在製狀態。後端重新驗證 Employee、LotStamp、批次狀態、NetFlow、Wait/Hold、Complete/OS、QTime/LMS、OP Group、Business Rule、設備／元件／SPC/QC 門檻。
- [ ] 交易性接續 wsWIP.ExecuteLot → Core TriggerOP／TransferLot。明確定義 ERF、Future Hold/Wait/OS、StopFlag、Complete+HOLD、狀態 11/12/31/99、Component RunBatchCO、動態 Manual BR DLL 的 YMES 對應與錯誤結果；不要假裝用單純 lot status CRUD 替代。
- [ ] TBLWIPECNLOTBASIS 與 VIEW_TBLWIPPACK_LOT 在公司端 MESTEST/PUBLIC 無表、view 或 synonym；確認 YMES 現況／替代客製物件後再決定是否實作該可選分支，不要建立猜測的 CREATE SQL。
- [ ] 依規格保留 API 錯誤碼、幂等鍵、CAS/LotStamp、operation log 與權限邊界；正式驗收需針對 status、併發、服務中斷／部分成功及自動／手動 BR 做回歸，成功後更新 migration/deploy record。

## WIP WP202 生產批執行_元件家用端 handoff（2026-11-19）

- [ ] Pull 最新 main，閱讀 [WP202 規格](docs/modules/WIP/生產批執行_元件.md)、[WP201 共用執行規格](docs/modules/WIP/生產批執行.md)，以及 `docs/DATABASE_CONNECTION.md` WP202 段落。
- [ ] Component JOIN 查詢使用 WP101 已交付的 `TBLWIPLOTSTATE`、`TBLWIPCOMPONENTSTATE`、`TBLWIPLOTBASIS`；先核對 YMES PostgreSQL live schema 與 migrations，不新增重複表。Oracle source／CREATE-only 參考為 `database/reference/mestest_wip_wp101_source_ddl.sql`、`mestest_wip_wp101_create.sql`。
- [ ] 建立登入保護的 Area／PS／OP Component JOIN 查詢，狀態限定 0／1／4／5，回傳 ComponentNo、OPNo、BRNo、StatusShow、BaseLotNo、LotNo、MoNo，參數化、分頁並依 ComponentNo 排序。OP lookup 可依 PS 限縮。
- [ ] ComponentNo 可對應多個 ComponentState 列／LotNo 時，確認實際唯一性；有歧義時回候選，不可無排序取第一筆。Execute 使用 POST，若 LotNo 有值維持 LotNo 優先，否則伺服器解析 ComponentNo，再接 WP201 共用 ExecuteLot command；重驗登入身份、權限、批次狀態與 LotStamp/CAS。
- [ ] API 必須沿用 WP201 的 TriggerOP、動態 BR、TransferLot、Future Hold／Wait／OS、StopFlag、ERF、幂等鍵及 operation log 決策；WP202 只增加元件選批入口，不建立簡化的獨立 Lot 狀態更新流程。完成後更新 API/schema、部署及驗收紀錄。

## WIP WP204 生產批執行_設備家用端 handoff（2026-11-19）

- [ ] Pull 最新 main，閱讀 docs/modules/WIP/生產批執行_設備.md、WP201 共用執行規格及 docs/DATABASE_CONNECTION.md WP204 段落。
- [ ] Oracle source DDL／CREATE-only：database/reference/mestest_wip_wp204_source_ddl.sql、mestest_wip_wp204_create.sql。先核對 PostgreSQL live schema/migrations；設備、狀態、WIP 與產品流程表沿用既有 WP101/WP201／主檔資源，只對缺表做 forward migration，不得照單全建四張。
- [ ] 建登入者授權的設備收藏／頁面查詢、設備狀態及顏色、LoadPort／在機批次、Lot Info、候選批次／Recommand、EQP／Lot log、QC List API；工作站與設備收藏需定義權限範圍及分頁。
- [ ] Check In／Out、Carrier Check In／Out、設備 Hold、全域 Hold、Eqp Change State 使用 POST command。不可 GET 寫入，也不可接受前端傳入的可派批次結果作為資格；伺服器重驗登入者、Equipment、LoadPort、Lot、LotStamp／狀態及關聯。
- [ ] CI／CO 接 WP201 的共用 ExecuteLot、TriggerOP、Business Rule、TransferLot 交易；保留 QTime/LMS、ERF、SPC/QC、設備／Carrier 與 operation log side effects。定義 CAS/鎖定、冪等、部分失敗與錯誤碼，不用簡化的 LotStatus 更新替代。
- [ ] 四張 CREATE SQL 為原生 Oracle 結構參考；來源中 TBLEQPFAVORITE 及 TBLPRDSTAGESTEPSET、DETAIL 沒有 PK，TBLWIPLOTGPEQUIPMENT 只有 LOTNO/OPNO 非唯一索引。不可自行補猜測 PK/FK。

## WIP WP308 載具管理_元件家用端 handoff（2026-11-20）

- [ ] Pull 最新 main，閱讀 docs/modules/WIP/載具管理_元件.md、docs/modules/WIP/載具現況管理.md 與 docs/DATABASE_CONNECTION.md 的 WP302/WP308 段落。
- [ ] WP308 沒有新增 Oracle 表或 CREATE-only。先核對 YMES PostgreSQL live schema／migration history；重用 Carrier Basis/Type、CarrierState、Detail/DetailLog、LotBasis/State、ComponentState、StockerState。只有實際缺表才新增 forward migration，不要重建 reference 已覆蓋的表。
- [ ] 建登入保護的載具查詢、明細、CarrierType、可用載具、Lot/Component/Stocker 驗證 lookup；遵守查詢權限範圍、參數化、分頁。
- [ ] Carrier In、Carrier Out、Change Carrier 全用 POST command。交易內重新檢查 Carrier IssueState/UseLayer/容量、LotState/status/CarrierNo、Component SlotNo、StockerState 與 Carrier Detail；為兩個載具及 Lot/Component 關聯定義鎖定/CAS，確保歷程、明細、Lot carrier no、Component SlotNo、CarrierState 一致回滾。
- [ ] 保留來源差異：Carrier Out 目前不清 ComponentState.SlotNo；Change Carrier 會清舊值並設新值；Carrier Change 的候選以 IssueState=2、無 Detail 與 UseLayer 過濾，不以 CarrierState 單獨判空；Carrier Change Lot 掃描沒有 Stocker 檢核。若正式端改行為，需明確記為功能修正。
- [ ] 共享 WP302 假資料的 DEV localStorage 不是正式 DTO/schema；正式 API 需從資料庫重讀 serial、component 與 slot，再寫 Detail/DetailLog。完成 API、migration（若確有缺表）、錯誤碼與交易回歸後更新 API/schema/deploy records。

## WIP WP303 設備耗品現況家用端 handoff（2026-11-20）

- [x] 已同步 main 並讀完 WP303 模組文件、資料庫連線紀錄及可信 source DDL／CREATE-only references（2026-11-28）。
- [x] live schema 已核對，依來源執行 0101 建立 Status／Log 空表、0102 建立 Consume Basis 空表；詳見本清單前面的 HOME WP304 進度。沒有覆蓋既有物件或匯入業務資料。
- [x] 完成登入保護列表、IssueState=2 設備與設備類別耗品查找，新增、編輯、原子多選刪除及 ConsumReset API；整體 contract 和來源差異記於 [WP303 模組 MD](docs/modules/WIP/設備耗品現況.md)。
- [x] Reset 使用單一交易、列鎖與 expected-value CAS；採 ConsumeNo 範圍 advisory lock 防止兩設備同時重用歷程序號，不新增 Oracle 未定義的唯一約束。編輯依來源不更新 Revisor／ReviseDate；多選刪除選定 atomic 全成或全回滾策略。
- [x] 0104 最小權限 migration 已套用正式庫：Status CRUD、Log SELECT／INSERT；Log UPDATE／DELETE 與 Basis DML 未授予。套用前備份與 ACL 回讀詳見 `docs/DATABASE_CONNECTION.md`。
- [x] `.NET 9` build 與隔離 API/app-browser 流程驗收通過；正式 API 已部署，Demo session 正式現況清單與設備 lookup 均回 `[]`，未建立正式測試列。
- [ ] 保留並評估來源的重置邊界瑕疵：Period=-1 代表不限；RemainPeriod 不足顯示時用 ToleranceQty（疑似應為 TolerancePeriod）；達用量／週期上限時 Reset 視窗會把 AccQty／AccPeriod 輸入清為 0。若修正，記為產品規則變更並取得辦公室確認。
- [ ] Production API 目前只有一般登入保護，沒有可信 FunctionKey／企業 claim；公司端接 UI 時需對齊 request DTO，正式頁維持 disabled guard，直到公司端完成接線並核對錯誤狀態。

## WIP WP304 設備耗品歷程家用端 handoff（2026-11-20）

- [x] 已同步 main 並讀完 WP304／WP303 規格、資料庫連線紀錄及 source DDL（2026-11-28）。
- [x] 核對 live schema 後用 0101／0102／0103 建缺少的 YMES 結構與查詢索引；依 source DDL，沒有新增 Oracle source table。細節見 `docs/DATABASE_CONNECTION.md`。
- [x] 完成登入保護 `GET /api/wip/equipment-consume-status-logs`；設備／耗品等值條件、台北時間含界日期、穩定排序及有上限分頁均參數化；此頁不提供 ConsumeSeq 條件。
- [x] 為避免無界讀取，API 需要 EquipmentNo／ConsumeNo 其中一個或完整日期區間，最多回傳 100 筆／頁；將條件要求記錄為相對 WinForms 的明確安全／效能調整。
- [x] 完成 Equipment IssueState=2／非 Chamber 與全 Equipment Type Consume Basis lookup；支援 keyword 與有上限分頁；Log DTO 含 EquipmentNo、ConsumeNo、ConsumeSeq、AccQty、AccPeriod、Creator、CreateDate。
- [x] DEV 仍使用 WP303 共用假 log localStorage；Production 不讀 fixture。家用端 app-browser 僅以本機 DEV fixture 驗收，未連正式資料或寫入正式資料。
- [x] WP304 API 已部署；正式 app-browser 以完整台北日期區間查詢回 `[]`，Log／Consume Basis 沒有正式資料，未建立測試列。
- [x] 公司端於 2026-11-30 已將 `/YMES/WIP/EquipmentConsumeStatusLog` Production UI 接上登入保護的唯讀歷程與 lookup API，支援條件、台北時區日期、50 筆分頁／response headers、載入／空結果／錯誤狀態；DEV mock 保留。詳 [公司端待辦](todolist_officepc.md) 與 [WP304 規格](docs/modules/WIP/設備耗品歷程.md)。
- [ ] 正式來源資料同步到位且登入操作時機可用後，再做歷程與 lookup 正向查詢；公司端本輪未連 PostgreSQL、未改 API/schema、未 build／test／browser。

## WIP WP305 設備線上點檢家用端（2026-11-27）

- [x] Pull 最新 `main`，核對 WP305 規格、資料庫紀錄、Oracle source DDL／metadata 與家用、公司待辦；本次基準 `7147112`。在隔離分支 `codex/homepc-wip-20261127` 接續，沒有改寫公司端歷史。
- [x] 透過 PPK／SSH 唯讀核對正式 YMES schema；備份後套用 migration 0105，建立來源空表 `TBLWIPEQPQCTASK`、`TBLEQPQCLISTSETUP`、`TBLWIPTEMP_EQUIPMENT`。核對欄位與 PK，三表均空；`ymes_app` 只有 SELECT，無 INSERT／UPDATE／DELETE。
- [x] 完成登入保護 `.NET 9` API：設備類別／設備 lookup、候檢與補驗、QC List、獨立新增點檢 POST。結果由伺服器重新計算；Header／Detail／Task 與冪等鍵採單一交易、行鎖及狀態 CAS；API Repository 已註冊。具體契約見 [WP305 模組規格](docs/modules/WIP/設備線上點檢.md)。
- [x] 將寫入權限收斂為 Log／Detail INSERT、Task `status` 與 `qcserialno` 欄位 UPDATE、冪等表 SELECT／INSERT；0106 已套用並唯讀回核 grants；無 UPDATE／DELETE 權限。
- [x] Check-in POST 與 NG+UnValidAction 在任何寫入前明確拒絕；亦拒絕仍連結目前在製設備批次的任務。未完整取得 `clsLot.SHR_COEquipment` source／交易邊界，不猜測設備狀態、下機及人員簽退交易。
- [x] 0107 套用前完整備份並驗證後，建立 YMES-only 候檢／補驗部分索引；`TBLWIPEQPQCTASK` 當時估計 0 rows、16 KiB，catalog 回讀索引定義正確。
- [x] API a2 已發佈正式站並以 app-browser 驗證登入狀態、lookups、候檢／補驗錯誤邊界、無效模式／分頁、Check-in 缺少必要上下文及點檢頁 Close；正式資料不足以完成正向獨立點檢新增，未建立正式假資料列。
- [x] 公司端於 2026-11-30 接上 Production 登入保護唯讀 GET：EquipmentType／Equipment lookup、Wait／Re QC candidates、QC List；正式頁不讀 DEV fixture／localStorage，Confirm／POST disabled。詳 [WP305 規格](docs/modules/WIP/設備線上點檢.md)及[公司端待辦](todolist_officepc.md)。
- [ ] Production 獨立點檢 POST／部分存檔 UI 尚未接，需由負責 Production writer 整合的一端接手；公司端本次未呼叫正式 POST 或驗收 API。
- [ ] 補足 `clsLot.SHR_COEquipment` 完整 source 與設備狀態變更呼叫鏈／交易範圍後，再評估 Check-in、NG 下機及多人簽退；API 目前在這些情境 fail closed。
- [ ] 完成本次 GitHub 同步後檢查公司端新提交與下一筆家用待辦；遇新家用事項接續處理。

## WIP WP306 設備點檢歷程家用端 handoff（2026-11-20，進度於 2026-11-27 更新）

本項 live schema、0100 空來源表 migration、兩支登入保護唯讀 API、條件限制、分頁與 EXPLAIN 已完成，權威進度見本檔前面的 HOME WIP WP306 區段。正式部署／app-browser 資料端驗收、細粒度 FunctionKey／廠區授權仍待辦；UI 接線交由公司端 handoff。不可重複建立 WP306 表或以正式假資料做驗收。

## WIP WP307 設備狀態監控_區域家用端 handoff（2026-11-20，進度於 2026-11-27 更新）

本節初始工作已由本檔前面的「HOME WIP WP307 區域作業人員唯讀 API 與 schema」更新：source references、live catalog 比對、0098/0099 migration、空表與唯讀權限、四支登入保護 GET API、唯讀 SQL plan 都完成。尚待 Function ACL／IMESTECH enterprise gate、Login／Logout POST、有效正式資料正向驗證、容量充足後部署；公司端 UI 接線詳 `todolist_officepc.md` 開頭的 WP307 handoff。不可把此舊手把當成未開始或端到端完成。

## WIP WP203 過帳設備設定家用端 handoff（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP203 規格](docs/modules/WIP/過帳設備設定.md)、`docs/DATABASE_CONNECTION.md` 的 WP203/WP204 段落及 `todolist_officepc.md` WP203 段落。
- [ ] WP203 沒有新 Oracle 表。沿用 `TBLEQPFAVORITE` 的 WP204 source DDL/CREATE-only，以及已存在的 EquipmentBasis/EquipmentType references；先核對 YMES live schema/migration history，不重複建表。
- [ ] **先解決 HostId Web 身份對應。** WinForms HostId 是 `gComputerName` 去掉最後一個 `/` 元素所得的 workstation id，不是 UserNo。API 從可信登入 session 或伺服器端 workstation binding 解析；不得接受瀏覽器任意 HostId。若目前登入流程沒有可信 workstation mapping，先記錄需要的架構決策，不能暗中改成 user-scoped favorite。
- [ ] 實作登入保護 API：GET `/api/wip/equipment-favorites` 列該 Host 的 PageNo；GET `/{pageNo}` 讀明細；GET `/options?issueState=2` 同時回已核准 EquipmentType 與 EquipmentBasis。Server 強制 `IssueState=2`，且可選設備必須 `ChamberFlag=0`。
- [ ] POST 根路徑新增/複製 `{pageNo,equipmentNos,replaceExisting}`；UI 取代確認後才傳 true。PUT `/{pageNo}` 編輯並保持 PageNo 不可修改；DELETE `/{pageNo}` 刪單頁。所有寫入參數化並在 server 重驗設備核准狀態、EquipmentType、主設備資格及 1–15 個唯一 EquipmentNo。
- [ ] Favorite source table 無 PK/unique index。不得新增 source 不存在的 unique constraint；用 PostgreSQL transaction-scoped advisory lock（固定 hash(HostId,PageNo)）或同等跨多個 API instance 的序列化，將舊頁刪除與整批設備重建放在同一交易，防止同頁併發 duplicates。
- [ ] Main form 多選 Delete 是逐頁執行，可能部分成功。正式 API可逐頁呼叫並回報已刪/失敗頁；不可假稱來源是整批原子刪除。
- [ ] Vue DEV localStorage `ymes-dev-mock:wip-eqp-favorite:pages:v1`、`ymes-dev-mock:wip-eqp-favorite:equipment:v1` 只供假 UI，Production 不得使用；API、權限、交易、部署完成後更新交接。

## WIP WP205 生產批選用生產設備家用端 handoff（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP205 規格](docs/modules/WIP/生產批選用生產設備.md)、WP101／WP201／WP204 規格與 `docs/DATABASE_CONNECTION.md` WP205 段落。
- [ ] WP205 無新增 Oracle table／CREATE-only；先核對 YMES live schema/migration，重用 LotState／TempLotState、TempEquipment、Equipment/EMS、Area Relation/Group、PRD OP Capability。不可為此頁重複建共用表。
- [ ] 提供登入保護查詢：LotNo + Status=1 的 LotState；以 `LoadAvailableEquipment_All` 同等伺服器規則回傳 Area 全部設備、AllowExecute、Capacity、EQPLoadPort、Description 及原因；設備 LoadPort 查詢需回傳占用 Lot 與空 Port。
- [ ] 提供登入保護的選機 POST command，接受 LotNo、LotStamp、唯一 EquipmentNo 清單與可選 LoadPort。交易內重讀 Lot/Temp LotState，要求 OPStatus=1 且 Lot 尚未上機；重算設備核准／開關／狀態、產品 OP Capability、Capacity（-1 不限）、LoadPort 占用與設備數量，再執行 `SHR_CIEquipment` 與 OperatorState Mode=1/MultiOperatorMode=5 的副作用；透過 LotStamp CAS 防止舊資料，任一步失敗 rollback。
- [ ] 多設備選擇時拒絕 LoadPort；單設備 EQPLoadPort>0 可指定但非必填。不能信任瀏覽器傳回的 AllowExecute、Capacity 或 Port 空位，正式端不得讀取 DEV localStorage `ymes-dev-mock:wip-lot-choice-equipment:assignments:v1`。
- [ ] DEV-only FunctionNo `LOT CHOICE EQP`／FunctionKey `WP205` 的 localStorage 樣本不是正式授權資料。完成 live schema 比對、API、交易、WP205 功能授權與部署紀錄後更新 handoff。

## WIP WP206 計數不良原因收集家用端 handoff（2026-11-28 更新）

- [x] Pull 並閱讀公司端 WP206 references、module spec 及 MESTEST DDL/metadata；確認 `TBLWIPCONT_ABNORMAL` 無 PK/FK/Trigger，只有 LOTSERIAL 非唯一 index，不補造來源鍵。
- [x] 以 PPK／SSH 唯讀核對 live catalog：三張 lookup/source table 與 `TBLOPABNORMAL` 均缺少，建立 migration 0108；既有 `TBLOPABNORMAL` CREATE-only 重用 Operation/System reference。另建 YMES 冪等 ledger；備份、migration hash、欄位／grant／空表結果見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 完成登入保護的有界 OP lookup、OP 關聯異常及 Position lookup，與單一交易 POST；後端驗證 OP、LotState、異常／位置關聯，使用 UUID Idempotency-Key，遵守來源欄位與 default。沒有新增系統角色表或擴張既有 Lot／OP 權限。
- [x] .NET 9 Release build／publish，正式部署 API a2；第一次 app-browser 發現 a1 唯讀 lookup 使用列鎖回 503，修正後重新部署並確認 404 正常邊界。readiness 200、匿名 401、lookup 空陣列、非法分頁 400、正式頁載入及 Close 均已驗證，無正式測試資料列或 POST。image／回復標籤見 [部署紀錄](DEPLOYMENT_PROFILES.md)。
- [ ] 公司端將 `web/src/components/WipIpqc.vue` Production mode 接至正式 API；DEV localStorage 僅保留 DEV，Production 不得 fallback 到 mock。端點與 payload 契約見 [WP206 模組紀錄](docs/modules/WIP/計數不良原因收集.md)。
- [x] 公司端已依 `frmIPQC`／`wsWIP.LoadLotState`／`wsWIP.UpdIPQC`／`clsLot.UpdIPQC` 核實原生不檢查 Lot Status：Form 無條件載入的 LotState 沒用於送出驗證，Core 直接新增異常列。API 以指定 LotNo + OPNo 存在為條件符合來源，無需增加 Status allowlist；證據與檔案位置見 [WP206 規格](docs/modules/WIP/計數不良原因收集.md)。

## WIP WP207 分批處理家用端 handoff（2026-11-20）

- [x] Pull 最新 `main`，閱讀 [WP207 規格](docs/modules/WIP/分批處理.md)、公司端 `web/src/components/WipLotSplit.vue` 與 `docs/DATABASE_CONNECTION.md` WP207 段落；DEV localStorage 不視為正式過帳。
- [x] 讀取六張表的 Oracle source DDL、index DDL、metadata 與 PostgreSQL CREATE-only：`database/reference/mestest_wip_wp207_source_ddl.sql`、`mestest_wip_wp207_source_indexes.sql`、`mestest_wip_wp207_metadata.txt`、`mestest_wip_wp207_create.sql`。Lot/Process/Product/Temp/Inventory/Matrix 共用結構沿用 WP101／WP201 與主檔 references，沒有重複建表。
- [x] 以正式 PostgreSQL live catalog 確認六張 WP207 表原先在所有 schema 都不存在；完成 0109 forward migration、備份及 post-catalog 核對。欄位數 3／3／12／9／23／14、PK/index 與 source 對齊，Employee 表維持無 PK／unique；六表目前全空、無 FK／trigger，`ymes_app` 沒有六表 DML 權限。核對與備份資訊見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 追加對照 WP207/WP208 Core references 和正式 catalog，發現九張共享來源表也確實缺少；已用 0110 建立空表並回讀結構、空表及 ACL。備份與 migration checksum 見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)；未授予新表 app 權限。
- [ ] 實作登入保護的指定 Lot 查詢，要求原 WinForms Status `0|1|4|5`、HaveComponent=0、LotState=1、非 Partial/Stocker、無 GoodBinState、未包裝及使用者可見範圍；查產品／流程節點／單位換算／是否可顯示 Electricbox 的 API。路由和產品候選應由 server 依批次、權限與系統參數提供，不能沿用 Vue 固定選項。
- [ ] 實作分批 POST command，使用 LotNo、LotStamp、IncludeMother、各列 LotQty／SysQty／SAP_PRDQTY／SAP_PCSQTY／Action／NodeID／Product／Version／UnitNo。Server 在交易內重驗正數、四組合計、ReturnType、包裝／GoodBin／委外守門、LotStamp、產品與流程有效性；按來源 `GetSplitLotNo_Multiple` 語意原子保留子批號，拒絕舊預覽號與重複提交。BR／WIP Inventory 宿主模式須由可信內部上下文區分，不接受瀏覽器任意指定。
- [ ] 以 `BR_Manual_LotSplit` 的 Lot/Temp、報工、屬性、流程、庫存、歷程、委外、派工等多表變更為規格，追查 Core helper 的額外共享表。標準拆批成功後 Form 另呼叫 THEIL `UPD_SplitLot` 寫 `TBLWIPLOTBASIS.SAP_PRDQTY/SAP_PCSQTY`、`TBLWIPLOTPROPERTY.WIP_BIGQTY`、`XX_TBLLOTMARITX_THEIL_BU1`；正式端要同一原子交易，或明確可恢復且冪等的二階段流程。失敗回應需區分標準拆批未提交與客製更新失敗，避免重複拆批。
- [ ] 客製 Core 的 `UPDATE ... SAP_PCSQTY = <value>WHERE ...` 字串缺空白，依原始碼字面可能 SQL 無效；請以參數化 SQL 修正，確認 BaseLotNo/OrgLotNo 映射與 Matrix 複製。不複製字串拼接或瀏覽器 localStorage `ymes-dev-mock:wip-lot-split:*`。
- [ ] 待來源 Core/helper 讀寫 trace 與 API／交易安全完成後，再依 endpoint 加最小權限 migration、部署及 app-browser 驗證；不可把 0109 空表結構當作 WP207 正式功能已完成。

## WIP WP208 分批處理_元件家用端 handoff（2026-11-20）

- [x] Pull 最新 `main`，閱讀 [WP208 規格](docs/modules/WIP/分批處理_元件.md)、[WP207 共用拆批規格](docs/modules/WIP/分批處理.md) 與資料庫交接。公司端 `web/src/components/WipLotSplitComponent.vue` 僅 DEV 假資料。
- [x] 檢查公司端提供的 `TBLSYSPARAMETER` MESTEST DDL、metadata 與 CREATE-only。正式 YMES 已有 25 欄、`PARAMETERNO` PK、來源 default 對齊；`ymes_app` 僅 SELECT，不重建共用參數表。
- [x] 以正式 PostgreSQL catalog 核對 WP208 handoff 列出的 26 張直接依賴表；9 張原先在所有 schema 均缺少，完成 0110 空表 migration 與備份／live 回讀。未讀／匯入業務資料，九表無 FK／trigger，未授予 `ymes_app` 新表權限。詳細結果見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 公司端按原始 `BR_Manual_LotSplit_Component` Core literal 確認 27 個直接表名與讀寫用途；另追 `SHR_Split_Inherit`、`udReverse`、`objUnit` 及 `objLotLog` 呼叫點。`TBLWIPCONT_COMPONENT` 不在標準 WP208 Core 或 helper 中，來源不支持把它加入依賴清單；`udReverse` 源碼可讀，`objLotLog` 實作待來源，`BRTransferLot` 不在 WP208 呼叫鏈。主要 SQL collection 與 WIP Inventory 後續第二批的邊界、來源行號見 [WP208 規格](docs/modules/WIP/分批處理_元件.md)。
- [ ] 建登入保護的指定 Lot 與 Component 查詢，限制 Status、HaveComponent、LotState、非 Partial／Stocker、載具／庫存範圍與使用者權限；產品和路由 lookup 依真實 `AllowLotProductChange`、ECN／流程設定回傳。WIP Inventory／BR 宿主模式只由可信 server 上下文設定。
- [ ] 實作拆批 POST command：在交易內重讀／鎖定 LotStamp、ComponentState、Inventory 和序號，驗證每列數量、元件完整／唯一分配、未被其他子批／庫房占用、Action／ReturnType／NodeID、產品／路由；產生並保留批號，執行 `BR_Manual_LotSplit_Component` 對應的 Lot、Component、Temp、報工、庫存、派工及歷程副作用。不要信任 DEV 預覽號、localStorage 或瀏覽器提交的 SplitType=1。
- [ ] 公司端 helper trace 已完成；家用 API 仍須確認實際部署分支、`objLotLog` class 與 `ExecuteSQLNoneQuery_UPD` transaction executor，並重新核對可沿用 references。WP208 標準 Core 不會在 Confirm 後自動呼叫 `BRTransferLot`，也沒有以此分支佐證 BR 模式成功後自動 Transfer；SEMI_Wafer `S_BatchID`／`LC_CI` 特殊轉站仍須依實際 host trace。若不能與拆批同一交易，提供可觀察且冪等的第二階段，避免已拆成功後重按 Confirm。WP208 不呼叫 WP207 的 THEIL `UPD_SplitLot`，不可把兩者誤併成同一輸入／SAP 規格。

## WIP WP209 分批處理_等級家用端 handoff（2026-11-20）

- [x] Pull 最新 `main`，閱讀 [WP209 規格](docs/modules/WIP/分批處理_等級.md) 與資料庫交接。公司端 Vue `web/src/components/WipLotSplitBin.vue` 只供 DEV 假資料，不能把 localStorage 當正式資料。
- [x] 依 MESTEST references 唯讀核對 25 張 direct dependencies 與正式 PostgreSQL catalog；三張有來源但原先缺少的表已完成 0111／0112 migration，另 21 張已存在。新表結構、備份及 grant 回讀見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)；未讀業務列、未授予新表 app 權限。
- [x] `TBLWIPSPLITCONTENT_BIN`：22 欄、PK `TOLOTSERIAL`，20 個 numeric Bin／Pass／Fail 欄來源 default 0、`FROMLOTSERIAL` default `N/A`，無 FK／trigger／非 PK index。來源 reference 在 `database/reference/mestest_wip_wp209_*`。
- [x] `TBLWIPCARRIERSTATE` 與 `TBLWIPCARRIERSTATEDETAIL`：依已交付 source references 建立缺表；State PK `CarrierNo`；Detail 無 PK／unique，保留來源 ComponentNo 非唯一 index。
- [ ] `TBLWIPSORTERBINDATA` 在公司 MESTEST `ALL_TABLES`／`ALL_SYNONYMS`／`ALL_OBJECTS` 查無，repo 亦無 DDL／CREATE-only。Core 的 LED_PKG 使用它；取得可信 schema／環境或 vendor DDL 後才能建表。LED 分支維持明確未交付，不臆造結構。
- [x] app-browser Demo 登入唯讀確認正式 `/YMES/WIP/LotSplitBin` 顯示功能未開放 guard，查詢與交易按鈕均停用；未送出資料或修改正式列。
- [ ] 建登入保護的指定 Lot、GoodBinState、SysBin、Product／Routing 查詢。重現 WinForms Status `0|1|4`、LotState=1、HaveLevel=1、非 Partial／Stocker 與有 GoodBinState 守門。Bin 目錄依 `BinOrder, BinNo` 動態返回，不能固定 DEV 三 Bin。路由、產品及 `IC_FT_PKG`／`AllowLotProductChange` 由可信 server 讀取。
- [ ] 拆批 POST 在交易內鎖定並重讀 LotStamp、GoodBinState、庫存、序號及每個 Bin 餘量。驗證每子批 Qty 等於 Bin 分配、全子批等於 CurQty、每 Bin 不超量且總分配與來源相等、非負及精度、Action／ReturnType／NodeID、產品／流程權限。序號以 server 原子保留，拒絕舊預覽號／重複提交；BR／Inventory／Electricbox 模式只接受可信 server 上下文。
- [ ] 移植 `BR_Manual_LotSplit_Bin` 的 Lot、GoodBin、Temp、庫存、報工、派工、載具／靜電箱與歷程副作用，逐層追查 Core helper 的額外共用表。BR 宿主成功後的 TransferLot、`BindByMLotNo` 複製載具明細須有同交易或可恢復且冪等的階段結果。正式 PostgreSQL/API/部署與驗收仍由家用端負責；公司端未連 PostgreSQL、未建立 migration/API、未執行 build/test/browser。

## WIP WP210 分批處理_載具家用端 handoff（2026-11-20）

- [x] Pull 最新 `main`，閱讀 [WP210 規格](docs/modules/WIP/分批處理_載具.md)。公司端 Vue `web/src/components/WipLotSplitCarrier.vue` 只有 DEV 假資料；正式 Web 不得讀 `ymes-dev-mock:wip-lot-split-carrier:state:v1` 或將 Slot 畫面假結果當正式過帳。
- [x] 以 PPK／SSH 唯讀盤點 YMES PostgreSQL 的 17 張直接依賴表；16 張已存在，僅 `TBLWIPCARRIERSTATEDETAILLOG` 缺少且有可信 WP302/MESTEST source DDL。完成 0113 空表 migration，forward／rollback 均先以正式 PostgreSQL 交易 rollback dry-run，建立套用前完整備份並回讀 live catalog／ACL。資料、checksum、備份與欄位結果見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)；新表無任何 app 權限，未查／搬業務列。
- [x] `TBLWIPCARRIERSTATEDETAILLOG` 18 欄依來源建立：9 欄 NOT NULL、9 欄 nullable；來源未定義鍵、index、default 或 trigger，維持空表。
- [x] app-browser Demo 登入唯讀確認正式 `/YMES/WIP/LotSplitCarrier` 載入 guard，Query／Split／routing／product／Confirm 停用；沒有正式資料操作。
- [ ] 建登入保護的指定 CarrierNo 查詢：先讀 CarrierState／Detail，必須有**唯一** Lot；LotState=1、HaveLevel=0、非 Partial，拒絕 Wait／Hold／Complete，Status=5 時 Confirm 查委外未回件。由 server 決定 HaveComponent，並提供空載具候選與 CarrierLayer×CarrierCapacity 的位置／類別，不能信任瀏覽器回傳的來源 Lot、原 CarrierNo、Status 或 HaveComponent。
- [ ] 無元件拆批支援 Count／Qty、母批 Yes／No、每列 Qty／Carrier／Action／Route／ReturnType。POST 交易內重新鎖定 LotStamp、來源與目標載具、批號序號；驗證 Qty 正數及總量、不同且可用 Carrier、母批只能 Go、Go／Jump OP ReturnType=0、跳站 NodeID 存在。預覽子批號不得由瀏覽器保留或當可信識別。
- [ ] 有元件拆批固定兩批，讀真實 ComponentState、CarrierStateDetail、載具容量與原位置；由 server 核對每顆元件完整、唯一、屬於原批，兩邊均非空，Slot 目標位置未占用、各 Carrier 容量與位置唯一。原元件／新元件、Lot、CarrierState／Detail／DetailLog、Temp／Cont、報工／逆轉／歷程須一致寫入；防重與失敗回復需覆蓋並行載具占用。
- [ ] 原主 Form 的 Change Product 按鈕雖修改暫存列，Confirm XML **未送 ProductNo／Version**，不應直接當成正式已有的產品變更。請決定相容模式停用此按鈕或取得業務確認再擴充 API；不要從 DEV localStorage 推斷來源生效。BR SplitType=1 之後另做 TransferLot，若非同交易，須回可觀察、可重試、冪等的階段結果。公司端未連 PostgreSQL、未建正式 API/migration、未執行 build/test/browser。

## WIP WP211 併批處理家用端 handoff（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP211 規格](docs/modules/WIP/併批處理.md) 與 `docs/DATABASE_CONNECTION.md` WP211 段落。Vue `web/src/components/WipLotMerge.vue` 只供 DEV 假資料；正式路徑須禁用 `ymes-dev-mock:wip-lot-merge:records:v1`，不能把本機模擬結果當 MES 過帳。
- [ ] 核對 YMES PostgreSQL live schema／migration history；Core 直接引用的八張表已在 `database/reference/` 有 Oracle source DDL 和 PostgreSQL CREATE-only，不要重建現存表。逐層追 `BR_Manual_LotMerge` helper 的間接表、索引、更新與資料一致性，確有缺口才建 forward migration。
- [ ] 提供有權限的 Reference Lot／候選 Lot、MO 多選、Routing、未回貨 OS、GoodBin／包裝狀態查詢。原生參考條件 `Status=0|1|4|5`、`HaveComponent=0`、`NotContainGoobinState=True`、`LotState=1`、非 Partial／Stocker；一般候選同 OP／Product／BR／Status／Unit；`SysInfo/AllowDiffMOMerge=0` 才限同工單。Status=5 走同一未回貨外包單，Confirm 再重查。
- [ ] 實作原子併批 POST，server 重讀並鎖定所有選取批及 LotStamp、CurQty、包裝／GoodBin／OS 現況與輸出批號；驗證 Action、Assign 路由／NodeID、數量與版本，完成 LotBasis／State、Reverse／Log、Dispatch／AutoMerge／OS／Inventory／員工副作用。原 Form 的至少兩筆檢查已註解，不能當來源硬規則；若產品需要禁止單批併批，應另外列為 YMES 新規則。相同 OP 不同 NodeID 要明確要求確認。
- [ ] `MergeType`、WIPINV、UserNo、ShiftNo、時間與部署參數從可信 server 上下文取得，不能由瀏覽器任填。BR 宿主 Go 後另做 `BRTransferLot`；若不能同交易，提供可查詢且可冪等重試的部分完成狀態。電箱綁定須串接真權限／服務，不採 DEV 假確認。正式 API、PostgreSQL、部署與驗收均由家用端完成；公司端未連 PostgreSQL、未建 migration／Production API、未執行 build/test/browser。

## ET105程式碼同步紀錄（2026-11-20；main仍待整合）

code `ab0f8269e9778d88811947512e6753e51437703d`已正常推送`refs/heads/codex/homepc-et105-20261120`並直接讀回相同；SQL1／API154／Web224共379份來源綁定通過，receipt SHA `2ac94056c8c82c76eedf698e64fcaa242f388a66f74a0777db1522c9c3690bae`，未允許差異0。後續純文件狀態提交不改本release code或重建產物。

QA完成後已fetch公司端`095b3d267bc102687c32b25c9a3f593cf1ebfda9`，九個新WIP頁及CREATE交接另行整合／建置／驗收。本次224來源保持，mainSyncPending=true；公司端與家用端歷史均保留，沒有force push。完整checkpoint以Root後續實際套用收據為準。

## WIP WP212 併批處理_元件家用端 handoff（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP212 規格](docs/modules/WIP/併批處理_元件.md) 與 `docs/DATABASE_CONNECTION.md` WP212 段落。Vue `web/src/components/WipLotMergeComponent.vue` 只供 DEV 假資料；正式環境禁用 `ymes-dev-mock:wip-lot-merge-component:records:v1` 與本機模擬確認。
- [x] SSH 唯讀確認 WP212 Core 直接引用十表均存在 YMES、已有 Oracle／PG refs，三表無 app SELECT；無需重建，未讀業務列或改庫。詳 [WP212 模組](docs/modules/WIP/併批處理_元件.md)。
- [ ] 追 `SHR_Merge_Inherit`、Reverse、LotLog、`udWIP.clsWIP.BR_Manual_LotMerge_Component` 等 helper/hook 間接表及部署差異；缺少的共用表沿 RT417／WP208 待辦處理。
- [ ] 提供有權限的 Reference Lot／候選／MO／元件明細／Routing 查詢。一般模式參考 `Status=0|1|4`、`HaveComponent=1`、`LotState=1`、非 Partial／Stocker；候選同 OP／Product／BR／Status／CurUnit，`HaveLevel=0`，且 `AllowDiffMOMerge=0` 才限同工單。參考批的 HaveLevel 條件已註解，候選仍要求 0，須清楚處理兩者不一致；WIP Inventory 模式另限同 InventoryNo、BookingFlag=0 並核跨庫房元件。
- [ ] 原 Form 每筆來源的載具檢查迴圈**誤用輸出 `txtLotNo`**。正式 POST 必須對每個選取來源 Lot 分別重查 CarrierState／CarrierStateDetail，任何已在載具的批次都拒絕並引導至 WP214，不能沿用原 bug。至少選兩批且保留參考批；server 鎖並重查 LotStamp、CurQty、ComponentState 全體元件、元件歸屬／數量／唯一性、輸出批號、Action／Assign NodeID、User／Shift／模式與系統參數。
- [ ] 在同一交易完成來源 Lot 關閉、合併 Lot 建立、Reverse／LotLog、ComponentState、派工／AutoMerge／Cont Employee、WIP Inventory Semi／Component 與跨庫房回補；失敗回滾且防重。BR 宿主 Go 的 Form 另呼叫 TransferLot，Core 註解又寫一律手動 Transfer，需按實際宿主模式提供可查、可冪等重試的部分完成結果，避免重按 Confirm。Production API／PostgreSQL／部署驗收由家用端負責；公司端未連 PostgreSQL、未建正式 API/migration、未執行 build/test/browser。

## WIP WP213 併批處理_等級家用端 handoff（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP213 規格](docs/modules/WIP/併批處理_等級.md) 和 `docs/DATABASE_CONNECTION.md` WP213 段落。Vue `web/src/components/WipLotMergeBin.vue` 僅是 DEV 假資料；正式環境不得讀 `ymes-dev-mock:wip-lot-merge-bin:records:v1` 或使用固定三 Bin fixture。
- [x] `TBLWIPMERGECONTENT_BIN` 已由公司端 Oracle MESTEST 唯讀取得 source DDL、index DDL、metadata：`database/reference/mestest_wip_wp213_source_ddl.sql`、`mestest_wip_wp213_source_indexes.sql`、`mestest_wip_wp213_metadata.txt`；PG CREATE-only 為 `mestest_wip_wp213_create.sql`。22 欄、PK `FROMLOTSERIAL`、無 FK／trigger／額外 index；另確認兩個 lot-serial 為 BYTE 55。先核 live schema/migration history；helper 間接表來源與副作用已補在模組規格，包括 Scrap／ComponentScrap／FailBin、SMState／Log、Sum_MaterialState、LotLoginState、Reverse 和 release history。
- [ ] 提供有權限的 Reference Lot／候選、SysBin 動態目錄、GoodBinState、Routing、`IC_FT_PKG` 查詢。參考批 `Status=0|1|4`、`HaveComponent=0`、`HaveContainGoobinState=True`、`LotState=1`、非 Partial／Stocker；候選同 OP／Product／BR／Status／CurUnit、`HaveLevel=1`，`AllowDiffMOMerge=0` 才限同工單。WIP Inventory 宿主另有 `_INV` 查詢與隱藏 Go／Assign，正式規則需依 source/部署核對。
- [ ] 併批 POST 在同一交易鎖定來源 Lot、LotStamp、GoodBinState、SysBin／Bin 餘量、輸出批號、庫房半成品與派工狀態；至少兩批含參考批、CurQty 非零、Action/Assign NodeID 合法。同 OP 不同 NodeID 要明確確認。對每個動態 Bin 的數量、精度與歸屬做 server 重查，合併後 Bin／Pass／Fail 快照寫入 MergeContent；不信任瀏覽器傳來的 Bin、LotSerial、actor、模式或 `AllowDiffMOMerge`。來源 Form 驗證 `CurQty` 非零，但 Core 未找到 Bin 負值、Bin 合計等於 CurQty 或來源歸屬的完整 server 守門；正式 API 需按重查資料定義硬規則。
- [ ] 把 LotBasis／State、Reverse／LotLog、GoodBin、`TBLWIPMERGECONTENT_BIN`、Dispatch／AutoMerge／Cont Employee、helper 間接表及 Inventory 副作用放在一致交易；失敗回滾且防重。BR Go 併批已先返回成功並設新批 Status=4／LinkName，Form 關閉後另呼叫 TransferLot；wrapper 失敗回 -1 但原 Form 丟棄回傳值。若不能同交易，須可查、可重試、冪等並呈現「併批成功、轉站待辦」狀態；Eletricbox 入口須串真服務及權限。Production API／PostgreSQL／部署驗收由家用端負責；公司端未連 PG、未建正式 API/migration、未執行 build/test/browser。

## WIP WP214 併批處理_載具家用端 handoff（2026-11-20）

- [ ] Pull 最新 `main`，閱讀 [WP214 規格](docs/modules/WIP/併批處理_載具.md) 與 `docs/DATABASE_CONNECTION.md` WP214 段落。Vue `web/src/components/WipLotMergeCarrier.vue` 只供 DEV 假資料；正式環境禁用 `ymes-dev-mock:wip-lot-merge-carrier:records:v1`、固定載具／元件 fixture 與本機模擬確認。
- [x] SSH 唯讀確認 WP214 Core 直接引用 11 表均存在 YMES、已有 Oracle／PG refs，六表無 app SELECT；無需重建，未讀業務列或改庫。詳 [WP214 模組](docs/modules/WIP/併批處理_載具.md)。
- [ ] 追 `NewLot_Merge`、`SHR_Merge_Inherit`、Reverse／LotLog／User Define hooks 的間接表與載具類別查找；缺少的共用表沿 RT417／WP208 待辦處理。
- [ ] 實作有權限的 Carrier→Lot／Detail／CarrierType 容量、可用空 Carrier、候選 Lot、MO 多選、路由、同 OS 未回貨及 `AllowDiffMOMerge` 讀取。參考 Carrier 有多筆 Lot 且有元件時拒絕；候選同 OP／Product／BR／Status／CurUnit、同 HaveComponent、HaveLevel=0、非 Stocker；`AllowDiffMOMerge=0` 才限同 MONo。Status=5 應按參考 **LotNo** 判定未回貨 OS 且強制 Go。原 Form 的 `funChkBeforeConfirm` 把 `txtRefCarrierNo` 誤傳給 LotNo helper，不能沿用。
- [ ] 交易式 POST 重讀並鎖所有來源 LotStamp／CurQty／CarrierState／CarrierStateDetail／ComponentState、目標 CarrierState／CarrierType、OS／Route／部署參數；確認至少兩批、參考批固定、來源 CarrierNo 真歸屬、目標空載具可用、各 Slot 在容量內且唯一、每顆元件完整且唯一、每批元件數與 CurQty 一致。原 Core 同 OS 守門使用 `!beSameOSNo && outsorucingLotCount != mergeLotCount`，只有同時成立才拒絕；正式 API 要分別拒絕不同 OS 和未全部屬於同一有效 OS。拒絕瀏覽器自報的 HaveComponent、原 Slot、MergeType、UserNo、ShiftNo、時間與總量。
- [ ] 同交易維護 Lot／Reverse／MergeContent／CarrierState／CarrierStateDetail／DetailLog／ComponentState.SlotNo／OSDetail／Dispatch／AutoMerge／Cont Employee／History 等，失敗回滾並防重。BR 宿主 Go 後另做 TransferLot，須回可查、可冪等重試的部分完成結果；Core 結尾另有手動 Transfer 註解，實際宿主分支請核對。正式 API、PostgreSQL migration、部署與驗收由家用端負責；公司端未連 PG、未建正式 API/migration、未執行 build/test/browser。

## WIP WP215 元件分片處理家用端 handoff（2026-11-20）

- [x] Pull 最新 `main`，閱讀 [WP215 規格](docs/modules/WIP/元件分片處理.md) 與 `docs/DATABASE_CONNECTION.md` WP215 段落。Vue `web/src/components/WipComponentSplit.vue` 僅供 DEV 假資料；正式環境不得讀 `ymes-dev-mock:wip-component-split:state:v1` 或以 A–Z fixture 編號正式過帳。
- [x] 核 YMES PostgreSQL live schema／migration history：14 張直接表中 12 張原已存在，`TBLWIPREVERSEHISTORY` 為 11 欄並有 `(LOTNO, REVERSEID)` 主鍵及 `LOTSERIAL` 非唯一索引；僅 `TBLWIPCOMPONENTBASIS`、`TBLWIPCONT_COMPONENT` 缺少。已用 0114 按 MESTEST／WP201 CREATE-only 建兩張空表；ComponentBasis 32 欄／PK ComponentNo，Cont_Component 27 欄。Forward、rollback 都以交易回滾方式 dry-run；正式表目前 0 列，未授予 `ymes_app` 權限。原生記載 Cont_Component 有 3 個非唯一索引，但未交索引欄位／DDL，尚未猜建，已列公司待辦。
- [ ] 提供登入保護的可執行 Lot／ComponentState、GoodQty／ScrapQty、LotStamp、CarrierState／Detail 與編號預覽查詢。原 Form Lot 候選 Status=0/1/4/5、HaveComponent=1、LotState=1；有載具拒絕。`CarrierNo` 雖在 Form DataTable/Service，Grid 隱藏且 Core 新元件上載具 SQL 已註解，正式先維持無載具分片。
- [ ] 交易式 POST 鎖定 Lot／來源元件／編號命名空間，重讀 LotStamp、元件歸屬、GoodQty／ScrapQty、載具現況；server 產生或原子保留 2–26 個唯一新元件號，逐列驗證非負／非全零、精度／長度，兩種數量合計各自完全等於來源。原 `EXE_SplitComponent` Core 沒有重新算數量守恆，Service 也只有三個欄位同時缺時才報缺欄；不可只靠 Form。分片成功後來源消失，新元件及 Lot CurQty／LotStamp 更新，重試須冪等。
- [ ] 同交易繼承 ComponentState／Property／選用 Basis、站中 Temp/Cont ComponentAttrib 與 Cont Component、SEMI_WAFER／LED_PKG TestSummary、LotState／Temp_LotState、Carrier DetailLog（若部署允許）及 ReverseHistory CommitState；失敗整體回滾。正式 API、PostgreSQL migration、部署及驗收由家用端執行；公司端未連 PG、未建正式 API/migration、未執行 build/test/browser。

## WIP WP914 生產批緊急狀態／優先權調整家用端 handoff（更新 2026-11-28）

- [ ] 2026-12-01：WP914 原始鍵誤選風險的候選修補仍未完成驗證或部署。隔離驗證期間，自動安全審查將內容標記為可能涉及資安風險而中止，回傳訊息沒有指出精確被拒動作；不可推測或繞過審查。正式 WP914 gateway 寫入防護保留；完成安全修復、獲准的隔離驗證及正式確認後才能撤除，並須保留其他模組防護。
- [x] 清理該次可確定的 WP914 隔離資源：核實 QA 叢集 port 15439／system identifier `7710455448214837014`、資源依賴及無活動連線後，刪除專用 QA 資料庫 `ymes_wp914exact_qa` 與兩個專用角色；已依 PID 清單和實際命令列停止 3 個本機測試程序。事後只讀複核專用庫／角色均不存在，QA 叢集仍可連線；未寫入正式資料。細節見 [WP914 模組文件](docs/modules/WIP/生產批緊急狀態與優先權調整.md)。
- [x] 從最新 `main` 接手並核對 WP914 規格、正式 `"YMES"` schema、來源欄位與 app 權限；本功能不建立 MES source table。
- [x] 登入保護的六欄 Lot 查詢與 RO／Product／Area／OP 四種查找 API 已完成，限制分頁與查詢量，固定 `Status=0–5`、`LotState=1`，支援 `LotStamp` 版本與原規格排序；DEV 假資料不進正式 API。
- [x] 原子 Set API 已完成：重驗／鎖定所選 Lot、狀態、BaseLotNo 與 LotStamp，BaseLotNo 去重，參數化更新只限 `TBLWIPLOTBASIS.HotLot/Priority`，支援 UUID `Idempotency-Key`、衝突回應與伺服器端 actor／結果紀錄。
- [x] Migrations `0115` 冪等紀錄／兩欄權限、`0116` 窄權限列鎖 helper、`0117` PL/pgSQL 欄位限定修正均已套用；正式資料仍無 WP914 request／Lot 寫入。`ymes_app` 無 source table 整表 UPDATE，也無 schema CREATE 權限。
- [x] .NET 9 Release API a3 已部署；修正 Lot key 大小寫保留、重複鍵組合判斷及 NUL 檢查。readiness 200、匿名 API 401，正式 Web／master Web 與資料庫 schema 未變。app-browser Demo session 確認正式頁安全 guard、Lot 查詢 sentinel 與 RO lookup sentinel 回 `[]`、缺少條件回 400；a2 已完成四種 lookup、三層選單與 Close 驗收。
- [ ] Set 尚無正式 Lot 可做正向交易驗收；不要建立正式測試批。公司端待接線／驗收事項記於 `todolist_officepc.md` 的 WP914 區段。

## WIP WP501 立即異常設定家用端 handoff（更新 2026-11-28）

- [x] Pull／核對最新 `main`，閱讀 [WP501 規格](docs/modules/WIP/立即異常設定.md)、資料庫紀錄與公司 source handoff。公司端 `/YMES/WIP/ImmediateHoldSet` 是 DEV 假交易，正式環境不可讀 `ymes-dev-mock:wip-immediate-hold:state:v1`、使用本機 ERFNo 或把附件檔名當上傳成功。
- [x] 以 PPK/SSH 核對 YMES live schema 與 app 權限。六張直接 ERF 表中四張已存在且 `ymes_app` 僅 SELECT；缺少的 `TBLWIPERFCREATEDATA`（15欄／RepairNo PK）及 `BKTBLWIPERFCREATEDATA`（15欄／無 PK／LotNo 非唯一索引）已由 0118 建為空表，未套用整份 CREATE-only、未補 Backup PK、未授予新表 DML。前置備份與結構讀回見 `docs/DATABASE_CONNECTION.md`。Live `TBLSYSPARAMETER` 無 `ERFMultipleHold` 相符設定列；先收到公司端確切 ParamType／ParamNo／fallback 才實作狀態模式。
- [ ] 提供有登入/功能權限的六欄 Lot 候選查詢、前五類 lookup、ERF 主次分類/HoldItem/元件/Area/OCAP/EquipmentState 查詢，限制查詢量或分頁。至少一個 filter；按 `ERFMultipleHold` 選 Status 0/1/4 或 0/1/3/4，固定 CurQty>0、LotState<>0；Partial 非 Queue 排除。Set 前與 POST 時重查包裝、批與 OP/Status/LotStamp，拒絕已 Final 處置及未處理 Dummy 衝突。
- [ ] 做單一原子 Immediate Hold POST：server 保留 ERFNo、取登入使用者，驗證 MClass、HoldDescription、原因非空、Qty 四位精度、原因複合鍵唯一、OCAP 全有/全空、Release EQP 狀態及其他 Lot 使用；按原窗有元件時分派 Component+T1–T5，無元件用 N/A。寫 ERFBasis、兩張 HoldReason、LotState/Log/LoginState、Reverse/ReleaseLog、OCAP 及必要附件關聯，依 CreateERF/既有狀態與系統參數處理多重 Hold。重送/版本衝突應有明確回應；參數化 SQL，不能沿用舊 Core 拼字串。
- [ ] WP501 Release EQP 補充：Form `frmBRERFCreate.vb:1300–1314,4784–4832` 呼叫 `wsWIP.LoadWIPTemp_Equipment`；Core `clsLot.cs:183479–183531` 的 SQL **只回獨佔設備**，0 行也可能是沒有在機設備。Form 0 行顯示「其他 Lot」警告卻**沒有中止 Confirm**，不能沿用為安全守門。正式 POST 要在交易內鎖 `TBLWIPTEMP_EQUIPMENT`／設備狀態，確定本 Lot 有在機設備且無其他 Lot 佔用，才可下機；狀態選單來自 `TBLEQPSTATEBASIS` 的整數 EquipmentState/StateName，值要 server 重查。Core 會呼叫 `SHR_COEquipment`。設備關聯／現況兩表的 Oracle DDL／PG CREATE-only 已在 WP201／設備狀態 refs，狀態主檔另有既存 PG CREATE-only，不要重複建表；詳 WP501 規格。公司 DEV 有共用設備拒絕與獨佔設備成功兩種假資料。
- [ ] 附件實際上傳/BLOB、PDF、郵件/訊息與交易內外的失敗補償或 outbox 一起設計。`TBLWIPERFCREATEDATA` 有資料時，原 Core 會複製到 BK 表再刪除；是否需要此流程由 live 狀態與 API 契約確認。完成 migration/API 後才接正式 Vue、做部署與驗收；公司端未連 PostgreSQL、未執行 build/test/browser。

## WIP WP502 立即等待設定家用端 handoff（2026-11-20）

- [x] 已同步並核對最新 `main`，閱讀 [WP502 規格](docs/modules/WIP/立即等待設定.md)。公司 `/YMES/WIP/ImmediateWaitSet` 只用 DEV 假資料；正式環境不得讀 `ymes-dev-mock:wip-immediate-wait:state:v1`、以本機 `DEV-WAIT-*` 作 WaitNo 或回報假成功。
- [x] 以 PPK/SSH 核 live schema、歷史相依、資料列數與最小權限；可信 WaitBasis source DDL／CREATE-only 原已存在，但 live YMES 缺表。套用 0119 後回讀 30 欄、WaitNo PK、0 列，`ymes_app` CRUD 全 false；未讀取或寫入 MES 業務列。備份與校驗值記錄於 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 做授權的七欄唯讀候選查詢與六類 lookup：至少一個 filter、Status 0/1/4、CurQty>0、LotState<>0；排除 PartialMode=1 且 PartialType 0/1 且 Status>1，以及 Complete+LinkName WAIT/HOLD。回傳 LotNo+OPNo、LotStamp、顯示欄與選取所需資料，限制結果量/分頁。開始實作前需公司端確認 `LoadLotBasisJoinState` 的 Partial 欄位 SQL/映射；需先逐表列出精確 join，再授予必要 SELECT。現有 `Temp_LotState`、`ComponentState` app SELECT 為 false，未擴權。
- [x] 公司端已交付 WP502 `LoadLotBasisJoinState`、WaitNo 產生器、Partial／Set 參數及 `CheckLotPackage` 原生呼叫鏈，詳 [WP502 規格來源補件](docs/modules/WIP/立即等待設定.md#wp502-原生來源補件-2026-12-01)。Core 會拆解 CheckLotPackage 的逗號 LotNo；原 Form 的包裝檢查在狀態寫入交易外。Base ReleaseLog handler 實作／部署版本與 executor/plugin 交易仍缺可驗證來源。
- [ ] 已完成僅供 QA 的單一 Lot 唯讀候選及合成資料的隔離 SQL／HTTP／app-browser 測試；QA host/cluster 已清理。它不是正式 Vue，沒有完整七欄、六 lookup 或功能 ACL，不得部署或開啟 Set。剩餘來源契約與工作見 [WP502 模組](docs/modules/WIP/立即等待設定.md#家用端隔離唯讀候選2026-12-01)及 [office 待辦](todolist_officepc.md#wip-wp502-立即等待設定家用端待確認原生來源契約2026-11-28)。
- [ ] 批次 Set API 對**每筆**選取 Lot 在交易內重查包裝、Status、PartialType、LinkName、LotStamp、CurQty、權限和歸屬；server 產各筆 WaitNo、共用第一筆 BatchWaitNo、WaitType=2/WaitSource=0/LotIsValid=1；Description 可空。維護 WaitBasis、LotState/Log、Temp_LotState、Reverse/ReleaseLog 及 plugin SQL。原 Form 逐筆呼叫 Service，某筆失敗只停止後續，前筆可能已成功；API 明定全批原子或逐筆成功結果、冪等/衝突政策，不得假稱前幾筆可回滾。完成其他缺失 helper/transaction 來源核實後再實作正式交易 API。
- [x] `TBLWIPWAITBASIS` 已以 migration 0119 依可信來源建立空表；未授予 app 權限。正式頁面 app-browser 驗證：三層選單可進入、查詢/lookup/Set 維持停用與服務尚未提供訊息、Close 返回首頁；沒有建立正式 Lot 或執行 Wait。

## WIP WP503 批次立即異常設定家用端 handoff（2026-11-20）

- [x] 已同步並閱讀 [WP503 規格](docs/modules/WIP/批次立即異常設定.md)。公司 /YMES/WIP/BatchImmediateHold 只有 DEV 假資料，正式環境不可讀 ymes-dev-mock:wip-batch-immediate-hold:state:v1、使用 DEV-BERF-* 或回報假交易成功。
- [x] PPK/SSH 核對直接關聯 TBLWIPERFBATCHLOT：live YMES 表已有 6 欄、PK (ERFNO,LOTNO,OPNO)，與 Oracle source、PG CREATE-only 及既存 migration 0070 一致；ymes_app 只有 SELECT，INSERT/UPDATE/DELETE=false，schema CREATE=false。此表不需重建或新增 migration；沒有讀取業務列。
- [ ] 建授權且分頁的十欄＋CheckInTime 候選查詢、七類 lookup、元件／主次分類／HoldItem／EquipmentState 資料。至少一個 filter；依 ERFMultipleHold 選 Status 0/1/4 或 0/1/3/4、LotState=1、CurQty>0，排除非 Queue 的 Partial。設備查詢須重建目前 TempEquipment 與 CheckInTime 期間 LotLog_Report/ContEquipment 的 OR 語義，不接受 browser SQL Additional。live TBLSYSPARAMETER 未找到 ERFMultipleHold 相符列，且公司尚未交付精確參數鍵／fallback；查詢實作依賴見 [公司端待辦](todolist_officepc.md)。
- [ ] Batch Hold POST 從 server 讀 ERFBatchHoldGenType：0 一單多批、ERFType=6 並逐批寫 BatchLot；1 每批一 ERF、Core 語意 ERFType=2，不寫 BatchLot，且 Component 原因依該批元件過濾。選批須同 PartialMode，首批依 LotNo 排序作參考；重查每批 LotNo/OPNo/LotStamp/CurQty/狀態、原因、元件、權限、ERFNo、上機與設備釋放條件。OCAPNo 有值拒絕；附件、PDF、通知、Reverse/ReleaseLog 與部署 adapter 的真副作用要納入失敗設計。
- [ ] 模式 0 整張 ERF 原子提交；模式 1 明定全批原子或相容原 Form 逐批部分成功的契約、冪等鍵、逐筆結果及重試。不得把部分成功當全成功。UserNo、時間、ERFNo、Mode 及狀態由 server 決定，SQL 參數化；正式 API 完成後才接正式 Vue／部署與驗收。公司端尚未提供系統參數精確來源、ERF 序號及 ReleaseLog/adapter 部署契約。
- [x] app-browser 由三層選單開啟正式 /YMES/WIP/BatchImmediateHold，確認頁面提示服務尚未提供、查詢/lookup/全選/Hold Set 均 disabled，Close 返回首頁；沒有建立 ERF 或 Lot。

## WIP WP504 預先異常設定家用端 handoff（2026-11-20）

- [x] 已同步最新 `main`，讀 [WP504 規格](docs/modules/WIP/預先異常設定.md)。公司 `/YMES/WIP/FutureHoldSet` 只有 DEV 假資料，正式環境不可讀 `ymes-dev-mock:wip-future-hold-set:state:v1` 或回報本機假 Set 成功。
- [x] 以 PPK/SSH 核 YMES live schema/history；主表 `TBLWIPFUTUREHOLD`、Set 直接寫的 `TBLWIPFUTUREHOLDREASON`、下游 ERFType3 使用的 `TBLWIPFUTUREHOLDLOG` 都在所有使用者 schema 缺少。依 WP201/WP504 Oracle source 與 CREATE-only 建立 migration 0120，主表 13 欄、Reason 8 欄/七鍵 PK、Log 10 欄/僅 LotNo 非唯一 index；三表空白，ymes_app CRUD 全 false，未讀取業務列或授予權限。備份與校驗值記錄於 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 建登入/Function ACL 的六欄候選查詢、五種 lookup、PS→有效 OP、QC M/S Class/Hold Description/HoldItem/FirstGroup 的正式讀取 API，限制結果量；Status `0|1|4`、ShowPartialLot=false、至少一個 filter。Selected Lot 是已勾列過濾，Lot/HoldItem 掃描在當前查詢或分類結果勾選。SClass 是 UI 必填與候選依據，原 Service 只收 MClass，不把 SClass 誤當主表欄。先精確列出查詢所需表／欄及最小 SELECT 後再授權；目前三張新表全無 app 權限。
- [ ] Set POST 對每**一筆**所選 Lot 重查包裝、狀態、Partial、版本與權限。共享 `CheckLotPackage` Core 會拆 Form 傳入的逗號清單；缺口是它只作交易前預檢，未與 ERF 寫入原子化。確認選 PS/OP、MClass/SClass/HoldItem 合法、HoldTime 只能 0/1、說明非空。FirstGroup 缺對應 OP 而無 `*` 時提供可取消確認，不能把它當硬拒或忽略警示。使用參數化 SQL，在 ERF 交易內重查包裝與狀態。
- [ ] 按 Lot×OP 與 `(LotNo,OPNo,HoldTime,ModuleNo,ModuleVersion)` 在同一交易替換 FutureHold/Reason；此入口 ModuleNo/Version=`N/A`，`FutureHoldSerial` default=`N/A`，原刪除鍵**不含 Serial**，會清除同鍵下不同 Serial 的舊資料。Set 不立刻改 Lot/開 ERF；後續 Start/End 命中、ERFType3、FutureHoldLog、Reverse/ReleaseLog 與 WP506 Release 要設計一致。交易使用參數化 SQL、冪等鍵、server Creator/時間與並發衝突處理；API 完成後才接正式 Vue／部署/驗收。
- [x] app-browser 從三層選單開啟正式 `/YMES/WIP/FutureHoldSet`，確認服務尚未提供、查詢/lookup/掃描/Confirm 停用、空 Grid 提示先查詢；Close 返回 `/YMES/`。沒有建立 Lot 或提交 Future Hold。

## WIP WP505 預先等待設定家用端 handoff（2026-11-20）

- [x] 已同步最新 `main`，讀 [WP505 規格](docs/modules/WIP/預先等待設定.md)。公司 `/YMES/WIP/FutureWaitSet` 只用 DEV 假資料，正式環境不可讀 `ymes-dev-mock:wip-future-wait-set:state:v1` 或回報假 Set 成功。
- [x] PPK/SSH 核對所有 user schema 均缺少 `TBLWIPFUTUREWAIT`。依七欄 Oracle source 與 PG CREATE-only 套用 migration 0121；live 回讀欄位型別、長度、nullable、PK `(LOTNO,OPNO,WAITTIME)` 正確，0 rows，ymes_app CRUD 全 false、schema CREATE=false。未讀取業務列；備份與校驗值記錄於 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [ ] 建有登入/Function ACL 的六欄候選查詢、五類 lookup、PS→有效 OP；至少一個 filter、Status `0|1|4`、ShowPartialLot=false、結果分頁/上限。Selected Lot 是檢視過濾，掃描只勾當前查詢列。
- [ ] Set POST 逐批重查包裝、Status、Partial、版本、Lot/OP 和權限；共享 `CheckLotPackage` Core 會拆逗號清單，但原 Form 檢查在 FutureWait 寫入交易外，仍須由 API 交易內重查。WaitTime 只允許 Start=0/End=1，OP 至少一個，Description **可空**且最多 3000 字元。以參數化 SQL 交易按 Lot×OP×WaitTime 刪舊再插新 FutureWait，server 決定 Creator/日期、明確處理併發/冪等；Set 不直接改 LotState/WaitBasis。後續 `ChkFutureWait` 命中、WP502 等待交易及 WP507 Release 需生命週期一致。完成 API 才接正式 Vue/部署驗收；公司端未連 PG、未執行 build/test/browser。
- [x] app-browser 從三層選單開啟正式 `/YMES/WIP/FutureWaitSet`，確認正式環境尚未開放、查詢/lookup/掃描/Confirm 均停用且沒有假資料，Close 返回 `/YMES/`；沒有建立 Lot 或設定 FutureWait。

## WIP WP506 預先異常解除家用端 handoff（2026-11-20）

- [ ] Pull 最新 `main`，讀 [WP506 規格](docs/modules/WIP/預先異常解除.md)。公司 `/YMES/WIP/FutureHoldRelease` 為 DEV 假資料，與 WP504 共用 `ymes-dev-mock:wip-future-hold-set:state:v1`；正式環境不可讀此 key 或回報本機假 Release 成功。
- [ ] 核 YMES PostgreSQL live schema/history、資料與權限。主表 `TBLWIPFUTUREHOLD` Oracle source/PG CREATE-only 在 WP201 refs；原因表 `TBLWIPFUTUREHOLDREASON` 在 WP504 refs。本功能無新直接表；確有缺項才 forward migration，不重建既有結構。
- [ ] 提供有登入與 `WP506` Function ACL 的四種可選條件查詢：LotNo、OPNo、HoldTime 0/1、MClassNo；OP/MClass 查找，九欄結果。來源 Form 可無條件查全部，正式端必須限制筆數／分頁、做可見範圍與參數化 SQL，不在瀏覽器一次載入全表。
- [ ] 先決定 Release 的業務範圍：建議以主表六鍵 `(LotNo,ModuleNo,ModuleVersion,OPNo,HoldTime,FutureHoldSerial)` 精確刪單筆及對應原因；若相容來源三鍵 `(LotNo,OPNo,HoldTime)` 批量刪，須明示影響筆數並鎖定/重查**每筆** LockFlag，任何鎖定均拒絕。來源只檢選取列 LockFlag 而 Core 刪同鍵全部，可能誤刪其他鎖定列；不能照搬。
- [ ] 在交易內刪主/原因、處理並發版本/冪等與審計事件，server 取得 actor/時間；已進入 ERF 處置的設定及 FutureHoldLog 必須遵守完整生命週期，不能把此刪除當成即時解除 ERF。不可相信 browser 的 LockFlag 或拼 SQL；API 完成後接正式 Vue/部署驗收。公司端未連 PG、未執行 build/test/browser。

## WIP WP507 預先等待解除家用端 handoff（更新 2026-11-28）

- [x] 公司端 2026-12-01 已交付 WP507 Service/Core 來源補件：原生 EventLog 欄位／文字和獨立 transaction、重複刪除仍回 success、`Del_TAB_ECNLot` LotNo-only 共用 caller、`ChkFutureWait` 無鎖，以及 WP505 Set／WP507 Release 沒有可見共用 CAS/lock。可見 `ExecuteSQLNoneQuery_UPD` executor source 缺席，不能宣稱其集合 rollback；詳 [WP507 來源補件](docs/modules/WIP/預先等待解除.md#wp507-原生事件與併發來源補件2026-12-01)。
- [x] 已對照 GitHub `main` `32ea6e5` 與 [WP507 規格](docs/modules/WIP/預先等待解除.md)。公司 `/YMES/WIP/FutureWaitRelease` 與 WP505 共用 DEV localStorage；正式環境不得讀假資料或回報假 Release 成功。
- [x] 以 PPK／SSH 核 YMES PostgreSQL 14 catalog 與權限，未讀業務資料列。FutureWait 七欄、PK `(LOTNO,OPNO,WAITTIME)` 已存在；依實際權限缺項建立並套用 0126，只有 `ymes_app` SELECT。備份／hash／readback 見 [WP507 規格](docs/modules/WIP/預先等待解除.md)及 [DB 連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 已完成登入保護、參數化、READ ONLY Repeatable Read 的 LotNo／OPNo／WaitTime 查詢及 OP lookup；每頁預設 50／上限 100，正式頁可查／翻頁，沒有假資料，Release 停用。Release POST／完整生命週期仍未交付。
- [x] 公司端已核實 OP lookup：Form 空參數呼叫 `wsOP.LoadOPBasis`，Service 預設 `IssueState=2`、`PSPrivilege=false`；Core 篩 `OPNo IS NOT NULL AND IssueState=2`，沒有 PS 篩選或 `ORDER BY`。正式 lookup 應只列核准 OP；排序另訂穩定 YMES 規則，不宣稱與來源固定一致。詳 [WP507 來源補件](docs/modules/WIP/預先等待解除.md#wp507-原生事件與併發來源補件2026-12-01)。
- [ ] Release POST 必須完整提供 LotNo/OPNo/WaitTime，WaitTime 僅 0/1；server 以參數化 SQL 交易重查完整 PK 和版本後刪單筆，記 actor、完整三鍵事件及冪等回執，提供不存在／衝突／重送回應。禁止接受 browser 的 stale row；WP505 同鍵重設或 `ChkFutureWait` 查詢後的 WP507 Release 都須有清楚並發政策。原生 EventLog 另 transaction、Description 漏 WaitTime，DELETE executor source 未交，不能推論原生事件和刪除原子。舊 Core 省鍵會擴大刪除，絕不可照搬。Release 只刪未來設定，不解除已生效 WaitBasis/Lot Wait；正式 Release 按鈕維持 disabled。
- [x] 已部署 API/Web `wp507-future-wait-20261128-a1`；readiness 200、匿名 API 401、容器 healthy。app-browser Demo session 驗證空條件提示、Lot／OP sentinel、Wait Time Start／End、OP lookup、空結果、零筆時分頁停用、Release disabled、Close／重進；沒有建立或刪除正式業務列。部署與回復 image ID 見 `DEPLOYMENT_PROFILES.md`。
- [ ] GitHub 同步：重新核對 main `32ea6e5`；將已驗證 WP507 程式、migration、部署與模組文件正常合併到最新 main，保留公司端並發變更，禁止 force push。connector 現在回報 souaix/YMES 有 push 權限；同步結果以實際建立分支／提交／ref 讀回為準。

## WIP WP508 異常單資料家用端 handoff（更新 2026-11-24）

- [x] 已核對 GitHub main `4f5c916` 並閱讀 [WP508 規格](docs/modules/WIP/異常單資料.md)。公司 `/YMES/WIP/ErfBasis` 的 ERF／Info／8D DEV 假資料不可當正式結果。
- [x] PPK SSH 唯讀核對 YMES PostgreSQL schema／權限；migration `0072` 依 live 缺項建立七張空的 ERF Info／附件表，`ymes_app` 僅 SELECT。備份與權限回讀記錄在 [WP508 規格](docs/modules/WIP/異常單資料.md)。沒有讀取或匯入業務列。
- [x] 已完成並部署 `GET /api/wip/erfs/query`：登入保護，固定 `ERFSource=0`，六個文字欄及兩組日期，至少一個有效條件，參數化 SQL、唯讀一致性 snapshot、分頁上限 100、25 欄結果及 batch member Lot／OP／Customer 比對。
- [x] 已建置 `GET /api/wip/erfs/{erfNo}/info?source=0|1|2`：登入保護、Repeatable Read／READ ONLY、HoldReason／HoldReasonDisp／ERF／OCAP Disposition／Lot Disposition 五頁及附件 metadata；NodeID 左聯 NodeBasis、`RECORDQTY=Qty`、OCAP 欄位分支正確。單組明細／附件列表上限 500；缺少的 `tblqcholditembasis` 不猜 HoldItemName。
- [x] 已建置附件分流唯讀下載 API：精確檢查 ERF／Lot／來源與 OCAP 四鍵，清理檔名，最大 20 MiB。正式 SC402、SC401 與 WP508 共用此 API；WP508 附件在正式模式唯讀。
- [x] Web-only release `wp508-query-20261124-a5` 完成正式查詢接線；後續 `wp508-query-20261124-a6` 修正響應式排版，API image 與主站容器均未更動。app-browser 1237px／展開選單驗證沒有水平溢位，Chrome 原生頁面以不存在 ERF No 查詢得到 0 筆，空狀態與停用按鈕正確；正式表無業務列，故仍無法正向驗證選列、Info 明細及附件下載。
- [ ] 附件 Delete API 尚未開放。未來若實作，必須確認、核獨立刪除權限、從 server 重查 ERFNo/LotNo/來源/OCAPNO 與完整 PK，禁止刪除檔名不分大小寫包含 `CreateERFNo + "."` 的產生檔，記 actor/稽核並處理競態。**舊 `wsWIP.DelERFOCAP_AttachFile`／Core 沒傳 OCAPNO，會刪同名多個 OCAP 列；新 API 必須用四鍵精確刪除。**
- [ ] `8D` 有 QRSNo 時查 8D Basis，無結果或 IssueState=-1 不開維護；沒有 QRSNo 時走 WP801 建立並回寫 ERFBasis.QRSNo。WP801 主單 source/API 契約在 [WP801 規格](docs/modules/WIP/廠內8D矯正單.md)，已有 QRSNo 的 WP802 詳見 [WP802 規格](docs/modules/WIP/8D矯正單維護作業.md)；直接入口不受 WP802 主窗 Active 查詢篩選限制。不要從 browser 接受任意 QRSNo、IssueState；正式 API 後接 Vue/部署驗收。

## WIP WP801 廠內 8D 矯正單家用端 handoff（2026-11-20）

- [x] 2026-12-01 公司端以桌機 `D:\iMES\CSiMES` main `02df645b` 補交 WinForms／Service／Core 查詢來源與 `ExeGroupControlPriv` 呼叫鏈。Core 有 `QRSNo IS NOT NULL`、直接 QRSNo／QRSSummary contains、QRSClass IN、狀態條件及無 SQL ORDER BY；Form generic SearchFieldName/Value helper 實作與部署版本對照仍缺。WinForms UI control ACL 不等於 Web API ACL；現有查詢路徑未看到 server Function ACL 或資料範圍限制，詳 [WP801 規格](docs/modules/WIP/廠內8D矯正單.md)。
- [ ] 實作前仍需由家用端定義並以 server-side 強制 WP801 Function ACL／row scope；確認部署端 authentication／權限 policy、live schema/history 後提供受限查詢及隔離 API／app-browser 驗收。不得把一般登入、資料庫 SELECT 或 WinForms 控制項權限直接當成 API 授權；正式頁保持停用防護，不讀 DEV 假資料。
- [ ] Pull 最新 `main`，閱讀 [WP801 規格](docs/modules/WIP/廠內8D矯正單.md)。公司 `/YMES/WIP/8DBasisFactory` 與 WP508→WP801 連動使用 `ymes-dev-mock:wip-8d-basis-factory:state:v1`、`ymes-dev-mock:wip-8d-erf-links:v1`；正式環境禁止讀這些 key，DEV Issue Job 下拉僅測兩個畫面分支，正式由 server 的 Issue Job Map 決定。
- [ ] 先核 YMES PostgreSQL live schema/history。8D 主表 `TBLWIP8DBASIS_FACTORY` Oracle source/PG CREATE-only 沿 WP508；ERF Basis 沿 QC409/WP501。新補 `database/reference/mestest_wip_wp801_serial_source_ddl.sql`、`_source_indexes.sql`、`_metadata.txt` 與 `mestest_wip_wp801_serial_create.sql`。既有 `mestest_first_phase_create_tables.sql` 已建 SerialRuleBasis/Detail 欄位及 PK，但少五個 Oracle default：Basis ENABLE=0、SERIALTYPENO='DEFAULT'、DATASTAMP=0，Detail SERIALTYPENO='DEFAULT'、GETDATA=0。只對 live 缺項做 forward migration；`CREATE IF NOT EXISTS` 不會修現有 default。
- [ ] 提供登入/`WP801` Function ACL 的四狀態＋QRSNo 查詢，分頁/上限與 40 欄清單；單筆詳情、查找（Lot/產品/工序/設備/工廠/區域/部門/經理/ERF）由 server 授權，禁止把 Core 的可拼接 SQL 條件直接帶入。
- [ ] ADD/Copy API 在 transaction 內依 `8DNO_FACTORY` 規則保留真 QRSNo、驗必填/欄長/權限與唯一性；來源 ERF 建立時由 server 查 ERFBasis/狀態/相關 log/Lot/設備/工單/原因，鎖定 ERFNo 與未關聯 QRSNo，原子插入 8D Basis 並回寫 ERFBasis.QRSNo。不可接受 browser 假序號或任意 ERF 派生值；失敗需回滾兩表。Copy 要明確定義是否保留 ERFNo（舊 Form 會帶欄，但未必更新 ERFBasis），避免重複關聯。
- [ ] EDIT 只許 IssueState=0，QRSNo 唯讀，依 DataStamp CAS/可編輯欄位更新、記登入 actor/時間；DELETE 0/-1 實體刪並清 ERFBasis.QRSNo，2 需 CurStage=N/A 才轉 -1，1 禁止。每筆重查版本及狀態；多選可設整批原子，回應明確列出成功/失敗，避免 WinForms 逐筆部分成功的困惑。
- [ ] APPROVE 只許 0，ProjectDepartment/ProjectManager/PlanCloseDate 有值且 CurStage=N/A，DataStamp CAS。Issue Job Map **`8D BASIS FACTORY`** 無 Job 或無 Detail 直接轉 2；有 Job/Detail 建 Issue、轉 1，核准 2、退回 0，第一群組通知採 outbox/補償與冪等。實作後接正式 Vue，驗收 ERF/8D 競態、序號重複、刪除與簽核版本衝突。WP802 維護 source/schema 見下段，WP803 結案流程再追；公司端未連 PG、未 build/test/browser。

## WIP WP802 8D 矯正單維護作業家用端 handoff（2026-11-20）

- [x] Pull 最新 `main` 並閱讀 [WP802 規格](docs/modules/WIP/8D矯正單維護作業.md)。公司 `/YMES/WIP/8DMaintain` 的主查詢、D1–D9、附件及 WP508 直達仍使用 DEV localStorage；正式環境不讀假資料、不回傳假成功。
- [x] 以 PPK／SSH 核對正式 PostgreSQL schema/history、權限及 source DDL。WP802 缺少的九張空子表已由 migration 0093 建立；原 12 表來源確認無 trigger、TeamMember 僅 unique index、ReleaseLog PK 僅 QRSNO。
- [x] 已建立 WP802 登入保護、唯讀、RepeatableRead 明細 API 及十頁唯讀 UI；Attachment 只回 metadata，ymes_app 沒有 BLOB 欄位 SELECT。API/UI 不提供修改動作。
- [ ] 正式同步有效 8D 主單後，正向驗收十頁資料、分頁上限與唯讀附件 metadata；正式目前無 8D 主單，未建立測試資料。
- [ ] 提供登入/`WP802` Function ACL 的 38 欄主查詢：五個可勾文字欄、四個 QRSClass、兩組日期，固定 IssueState=2/CloseDate null，分頁/上限；明細直接入口另以 QRSNo 重查主單，只有不存在/IssueState=-1 拒絕，不套主窗 Active 篩選。依實際群組/資料範圍驗 read/write ACL。
- [ ] D1–D7 分別提供 TeamMember、Question、Action/ActionDetail/Verify、RootCause/FishBone、Disposition、QA、Prevention/Track 的真 API；表單欄長、非空與複合鍵照 Oracle，序號於主單鎖下配置。D1 團隊存在與登入 actor 是否團隊成員需 server 重查；D5 連 D4、D6 連 D5，Action 父刪連動 Detail，其他引用刪除需明確守門。每筆寫入同一交易推進 CurStage、LastUpdateDate，防止舊 Core 多次獨立命令部分成功；所有 SQL 參數化、稽核 actor，必要時 DataStamp CAS。
- [ ] Basis Confirm 只改專案部門/經理/預計結案日。D8 必須 D1 有筆、D3 有筆且每筆已 Verify；D2 原檢核已註解。`SysInfo.8DReportAutoClose` 由 server 讀取：Y 時總結+ReleaseLog+CloseType=1+CloseDate+D9 原子提交；N 時建 Release IssueState=0、保持 D8，交 WP803 簽核結案。需處理重送冪等、併發及 ReleaseLog 的單鍵限制，不以 DEV checkbox 當真設定。
- [ ] 8D 附件以 `(QRSNO,STAGENO,ATTACHFILENAME)` 完整鍵建授權 Upload/View/Delete API，安全下載、內容掃描與尺寸限制；D9/已結案不可增刪。公司 DEV 僅保存檔名、FishBone 僅概覽、單列刪除；真 BLOB/魚骨圖分類及多列結果由家用端補完。WP803/804 另按後續來源實作；公司端未連 PG、未 build/test/browser。

## WIP WP803 8D 矯正單結案作業家用端 handoff（2026-11-20）

- [x] Pull 最新 `main`，閱讀 [WP803 規格](docs/modules/WIP/8D矯正單結案作業.md)。公司 `/YMES/WIP/8DClose` 與 WP802 8DQuery DEV 假資料流程已保留；正式環境不讀 localStorage 假資料，也不把 DEV 模擬簽核當真。
- [x] 核 YMES PostgreSQL live schema/history，依可信來源完成 0087／0088 forward migrations、最小權限及回讀；來源 refs 與 ReleaseLog 單鍵、TeamMember unique index 等限制記於 WP803 MD 與資料庫連線紀錄。
- [x] 實作登入／WP803 ACL 保護的分頁清單、四狀態、QRSNo 包含搜尋、FactoryNo/ProjectDepartment 精確、Release CreateDate/ReleaseDate 起迄、明細、D1 TeamMember lookup 與 expected snapshot 保護的 Release 六欄更新；只更新 Release，不接受 client 狀態／Creator。
- [ ] `8D CLOSE` Issue Job Map、Approve／Reject callback、通知及 ReleaseLog/Basis D9 的正式交易來源尚待公司端交付；正式 Approve API 暫回 503 並不改資料。收到可核實來源後才完成最終核准後原子結案、退回、冪等、多選結果及稽核。
- [x] 8DQuery 已改由登入保護的 API 依 QRSNo 重查 WP802 十頁資料並唯讀；WP803 `8DQuery (Q)` 會帶選取的 QRSNo 開啟該明細。權限在 server 驗證，不依賴前端 `readOnly` prop。正式端匿名 401、不存在 QRSNo 404；真實主單不存在時不造資料。
- [ ] 正式同步有效 8D 主單後，補驗 8DQuery 真實十頁資料；D8→申請→簽核／退回、重送、多選及併發仍依 WP802/WP803 寫入 API 待辦處理。

## WIP WP804 8D 矯正單查詢家用端 handoff（2026-11-20）

- [x] Pull 最新 `main` 並閱讀 [WP804 規格](docs/modules/WIP/8D矯正單查詢.md)。正式查詢保留 WP508 的原始入口，WP804 只承接查詢及唯讀明細。
- [x] 既有 Basis 主表沿用 WP508 DDL，確認沒有新 WP804 table；登入保護的分頁 API 已完成及部署，涵蓋分類、文字、日期、結案狀態、ERFNo 條件，固定 QRSNo 排序並限制分頁。
- [x] WP804 接 WP802 唯讀明細 API；正式站已驗空條件、QRSNo 零結果、日期防呆、匿名拒絕、明細 404 與 Close 返回。
- [ ] 取得正式 8D 來源列後，再驗每一類別／日期尾日／ERFNo 外部入口及真實十頁明細；不在正式庫造資料。

## WIP WP510 等待單資料家用端 handoff（2026-11-20）

- [x] Production UI 候選修復 OP／Customer 查找過期回應；隔離 app-browser 驗查 A 途中改 B、切查找種類、失敗及切使用者後舊 401，不連正式庫；單元件 vue-tsc 與獨立靜態複審通過。僅 lookup 範圍、尚未部署，詳 [WP510 模組](docs/modules/WIP/等待單資料.md)。

- [x] 讀取最新 GitHub `main` 與 [WP510 規格](docs/modules/WIP/等待單資料.md)，保留同一最新 main 上公司端 RT612 交接；WP510 的 DEV mock 只留 DEV 使用。
- [x] 以 SSH 核對 YMES PostgreSQL schema/history 與權限；沿 WP201／PRS104 重用 `TBLWIPWAITBASIS`、`TBLPRSNODEBASIS`，套用 0122 建立來源相符的空 `TBLWIPWAITLOTDISPOSITION` 及 WAITNO 非唯一 index，0123 僅授予兩張 Wait 表 SELECT。未臆造主鍵、未匯入業務資料；備份、hash 與 catalog readback 見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 完成登入保護、參數化、RepeatableRead／READ ONLY 的 waits、OP／Customer lookup、dispositions GET；固定 WaitSource=0、至少一個有效條件、LotNo contains／其餘精確、台灣本地時間含端點、限制分頁與查詢時間。注意：目前只有登入驗證，沒有 WP510 專屬 Function／role ACL。
- [x] 正式 Vue 改接真 API，不讀 localStorage。`.NET 9` Release 與 Web production build 成功，API a1／Web a2 已部署；readiness、匿名 401、靜態資產及正式 app-browser sentinel／日期／lookup／空條件／Close 驗證通過。兩表均空，無法正向驗證有資料列或 Wait Info 明細；來源明細沒有唯一鍵，完全相同列的分頁穩定識別仍有結構限制。
- [ ] 收到正式同步 Wait／Disposition 資料後，再驗有資料列、Status 顯示、分頁及 Wait Info 明細；不在正式庫造資料。

## WIP WP511 等待處置家用端 handoff（2026-11-20）

- [x] 對照目前 GitHub main（32ea6e5）與 WP511 規格，以桌面 PPK／SSH 唯讀核對 PostgreSQL 14.24 live catalog。XX_TBLWAITPRIV、TBLUSRUSERGROUP 原先在所有非系統 schema 均缺少；WaitBasis／WaitLotDisposition／Lot／OP／Process 主要來源表已存在。依 Oracle source、metadata 與 PG CREATE-only 建立並套用 0124；兩表各 0 列，欄位／PK／註解已回讀，沒有 FK／trigger，ymes_app 對新表沒有 SELECT/DML。dry-run、備份、hash 與 readback 詳見 WP511 模組文件和 DB 連線紀錄。migration history table 未找到，不以檔案存在推斷已套用。

- [x] 2026-12-01 已收到公司端原生來源 handoff，詳 [WP511 規格](docs/modules/WIP/等待處置.md)：包含查詢 INNER JOIN／狀態來源、CalWaitTime 和 WaitNo/LotSerial 去重；LoadDispPriv 實際 GroupNo 條件；一般／Partial release 服務分流與逐筆呼叫；七種 Split/Merge 的 Service/Core 對應及輸入列結構。無須再向公司端索取這些來源方法；共用 ExecuteSQLNoneQuery_UPD helper 交易語意仍待其實作來源確認。
- [ ] 由授權端確認並同步有效 TBLUSRUSERGROUP／XX_TBLWAITPRIV 權限資料；目前正式兩表均空、ymes_app 無權讀取，WP511 必須保持 fail closed。公司來源實際只以 UserNo→GroupNo→WaitPrivilege 查旗標，沒有 GroupType、AgentOf 或代理期限條件；不可自行推定代理群組規則。沒有可核對的有效授權資料時不可開放任何 release command。
- [ ] 正式 WaitDisposition 查詢／操作 API 仍未開放，正式頁面需保持 guard；未用空白 guard 冒充查詢驗收。2026-11-28 已用正式 Demo app-browser 完成 WP106 回歸（見使用者登入資訊模組文件）。依最新 main 正常整合本機已驗證變更後再讀取家用待辦，不可覆蓋公司端 RT612 提交。
- [ ] 提供登入/`WP511` ACL 的固定 Status=0、WaitSource=0 分頁查詢與六欄／獨立 CreateDate 起訖篩選；依 source Join WaitBasis/LotState/LotBasis/OPBasis/ProcessBasis，回傳 17 欄 Grid、Wait Description、LotStamp、Partial/ECN/Module/Stocker 守門資料。全表查詢需要安全上限。Customer/OP/Product/MO、目標 PRS Node/Process/Module/Inventory lookup 需依登入權限與選中 Lot 範圍限制，僅回傳可選項。
- [ ] 解除 command 每筆重新從 server 驗 `TBLUSRUSERGROUP` → `XX_TBLWAITPRIV` 的選項權限（Jump Process 01/02 要分開）、Function ACL、Wait Status/Source、LotStamp、PartialMode、ECN、ProcessNo/PSNo、Module/Stocker、目標 route/NodeId、Inventory。不可相信 Vue option/文字/NodeId；不可讓隱藏的 Change ENGNo 或無權限選項從 API 直呼。正式使用參數化 SQL、明確版本衝突與 idempotency key。
- [ ] 移植 `THEIL.wsWIP_Wait.Exe_Wait_LotRelease`／`clsLot_Wait.UpdWait_LotRelease` 的 0/1/2/3/4/6/7/8 分支：WaitLotDisposition insert、WaitBasis Status=21/ReleaseQty/ReleaseDate/Releaser、Lot/Reverse/Log/Inventory/route 一致交易。非 Partial Go 後續 Transfer Lot 或 Product Change；Partial 用 NetFlow 分支，可能產 ReworkLotNo。批次需定逐筆結果或整批原子契約；來源逐筆呼叫可部分成功，不能回單一「全部成功」。驗收權限、多批不同模式/流程、舊 LotStamp、重送、路由/庫存衝突、GO 後續副作用及 rollback。
- [ ] 七個分併批子 Form 按 Bin、Component、Carrier、一般各自 `wsWIP.Exe_Wait_LotSplit_*`／`Exe_Wait_LotMerge_*` 與 Core 逐一移植；只可單 Lot，先驗 Stocker、GoodBin、HaveComponent、CarrierNo，再驗分量、元件/容器、MO/產品/流程與序號分配。公司 DEV 只做簡化對話框，未做這些正式交易；完成後與既有 WP208–WP215 共用可重用的 WIP 拆併批服務。API 接線/PG migration/部署/實測由家用端完成。

## WIP WP509 未解除異常單家用端 handoff（2026-11-20）

- [x] 比對 GitHub main `32ea6e5`，閱讀 [WP509 規格](docs/modules/WIP/未解除異常單.md) 並完成 live catalog audit。WP509 所需 ERF／Hold／Disposition／OCAP／附件、Lot／OP／Product／Customer 及 UserGroup 表都已存在；只有 `XX_TBLQCHOLDPRIV` 缺少。以 source-backed migration `0125_wip_wp509_hold_privilege.sql` 建立空表，dry-run、備份與 live 欄位／PK／索引／權限回讀詳 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)。
- [x] 正式 Demo app-browser 核對 `/YMES/WIP/ErfUnreleased` 仍是受保護 guard：查詢／lookup／ERF Disp／Abort／Create／Info 全停用，服務尚未提供；Close 返回主選單。沒有讀寫正式業務列。
- [ ] `TBLUSRUSERGROUP` 與 `XX_TBLQCHOLDPRIV` 都尚未提供 app SELECT；XX 權限表沒有資料。公司端需確認有效群組／權限同步來源及群組代理語意，之後才授予最小 SELECT 並啟動 context/API；沒有可信授權資料前維持 fail closed，不開放處置或 release command。
- [ ] 實作登入/`WP509` Function ACL 的有上限分頁查詢：固定 `ERFSource=0`、`Status IN (0,1,2,3,11)`，六個可勾條件；LotNo contains，Customer/OP/MClass/CurGroup/ERF exact。Lot/OP/Customer 命中任一 `TBLWIPERFBATCHLOT` 成員也返回主 ERF。Join LotState Status 3/31、LotBasis、OP/Product/Customer，回 23 欄及版本/群組/OCAP/路由守門資料；使用參數化 SQL，不接受 client 指定任意 status/source 或拼 SQL。
- [ ] 處置 context API 每次按 server actor 查 `TBLUSRUSERGROUP` → `XX_TBLQCHOLDPRIV`，多群組任一旗標 1 才開選項；Jump Process 分 `_01`/`_02`。同時核 `LotDispTypeLimit`、狀態 0–3/11、PartialMode、OCAP、Stocker、GoodBin/Component、Module/主流程/版本、`CreateERF`，安全地提供 OP/Process/Module/Inventory/Group lookup。原 Abort/ReCreate 只認 CurGroupNo 精確單值，Disp 支援逗號；正式 policy 要決定多群組一致行為並做權限驗收。所有 command 都重驗，不信 UI disabled 或 client 提供的 NodeId。
- [ ] ERF Disposition command 支援 Next Group、Notice Customer、Final Disposition，驗必填 DispDescription/群組/聯絡人、Hold Reason Disp、附件/OCAP state/節點與最後節點。用 `THEIL.wsWIP_ERF.Exe_ERF_Disposition`、`clsLot_ERF` 源碼核寫入，ERF/OCAP/通知以同一 DB transaction 或可靠 outbox 處理；回傳新的狀態/群組/版本及操作紀錄。Waive 原畫面隱藏，勿開放 API 直呼。
- [ ] Lot Disposition command 僅 Status 11，逐一移植 0/1/2/3/4/6/7/8/98/99 與 Batch ERFType6 的不同 Service/Core。Back=11、Split=12、Merge=13、QtyAdjust=14 走獨立分支；非 `ReleaseType` 一律禁止錯送通用解除。以 row lock/DataStamp 或 LotStamp、idempotency key、權限/庫存/路由/OCAP/ERFType 重驗做 ERF Basis/Batch、LotState、ERFLotDisposition、Reverse/Log/Inventory/Transfer/ProductChange 的原子交易。處理外部 Transfer 失敗與重送，回應明確狀態。
- [ ] ERF Abort：OCAP 禁止；ERFType6 用 Batch，否則單筆加 LotStamp，確認後 server 更新 ERF/Lot 關聯並處理 Complete Lot 的 BRTransferLot；不得只改 Status=12。ERF Create 固定 ERFType5，由 server 走 `WP_BRERFCreate` 規則、流水號、Hold/附件/日誌，不能由 browser 複製一列。ERF Info 重用 WP508 正式五頁查詢及附件安全下載。
- [ ] 七種 Split/Merge 子窗依 GoodBinState、Component、Carrier 分支逐一核 WinForms/Service/Core：分量、料件、Bin、Carrier 容量、Lot/ERF 關聯、序號與庫存均需 transaction；QtyAdjust 的 Bin/Comp/standard 三分支與 `Exe_ERF_QtyAdjustLog` 也要保留。公司 DEV 僅批號與數量簡化示意；完成 API 後與 WP508 Info 的 read model 一起驗收正常/Batch/OCAP/Partial、無權限、重送、舊版本和部分成功。家用端負責 PG migration、API、部署及 build/test/browser。

## WIP WP106 使用者登入（上工）資訊家用端進度（2026-11-27）

- [x] 家用端核對正式 PostgreSQL catalog，確認 WP104／WP106 OperatorState、OperatorLog 與 WP305 LotLoginState 均缺表；依已核實的 Oracle source DDL 建立 migration 0097 三張空表及 rollback。套用前備份、source DDL、欄位／PK／index、權限與 hash 見 [資料庫連線紀錄](docs/DATABASE_CONNECTION.md)；未讀寫操作員或業務資料列。
- [x] 新增登入保護、repeatable-read/read-only、參數化、有界分頁的 `GET /YMES/API/api/wip/operator-online`。OP／Area／Equipment／外部 Lot 條件取 LoginPlaceNo 聯集，預設 50、上限 100，穩定排序；正式 UI 已接查詢、手動條件與前後頁，不使用 DEV localStorage。修正 Boolean prop 缺省值，讓獨立頁顯示 Query、同時正式下工仍停用。
- [x] .NET 9 API Release 隔離輸出建置成功；Web production build 成功。API 預設輸出被既有本機程序鎖住，隔離建置解決；NuGet vulnerability feed 因網路不可達僅產生警告，編譯無錯誤。
- [x] 本機 app-browser 選正式環境、透過 SSH tunnel 連正式復刻 PostgreSQL 驗收：空條件與不存在 OP 條件皆查得 0 筆；51 字元條件回 400 防呆；無資料時前後頁停用，正式 lookup／SignOut 停用，Close 返回主選單。匿名 WP106 API 回 401。未寫入正式業務資料；正式表目前 0 列，無法以正式資料驗證有資料列與下一頁。
- [x]（已過期，2026-11-28 更新）正式 API／Web 已部署且由正式 app-browser 回歸驗證；主機空間也已恢復。請以下方現況為準，不要再依此舊項重做部署。
- [ ] 公司端交付 `ExecuteClockOut`／`funSHR_CO_EMP_ClockOut` 的 SID、WorkTime／RealWorkTime／StdWorkTime／ExceptionTime／Qty／EventTime 計算及寫入、逐筆交易／失敗回傳、多人加工與 LotLoginState 更新條件；並交 `LoadOPBasis`／`LoadAreaBasis`／`LoadEquipmentBasis` 的回傳欄位、有效狀態與多選規則。此項已列公司端待辦；來源未核實前不開放正式 lookup／SignOut 或寫入權限。
- [x] 2026-11-28 重新核正式 WP106：現行 WP510 API a1／Web a2 已包含 WP106；readiness=200、匿名 endpoint=401。正式 app-browser 查空條件／不存在 OP 均為 0 筆，超長條件回 400，lookup／SignOut 與空資料分頁停用，Close 返回主選單；無資料列可做正向選取或下一頁，未寫入正式業務資料。舊「尚未部署」待辦已結清。

## HOME RT612 膠類歷程 live schema audit（2026-11-28）

- [x] 以 PPK／SSH 只讀核對正式 YMES catalog：`TBLINVWIPINVENTORY_RAWLOG` 不存在於 YMES，沒有欄位／鍵／索引可讀回；既有 `TBLINVWIPINVENTORY_RAW`、`TBLINVWIPINVENTORY_SEMI`、`TBLINVINVENTORYBASIS`、`TBLMTLMATERIALBASIS`、`TBLSYSPARAMETER` 存在。未查任何業務資料列、未新增 migration，也未授權資料表。
- [x] 公司端已於 2026-12-01 交付 RawLog MESTEST source DDL／metadata／CREATE-only；含 20 欄、複合 PK、DATE／NUMBER 型別與 AL32UTF8 BYTE 語意。
- [ ] 家用端核對 RawLog live schema／encoding／來源同步後，設計 RT612 登入保護唯讀 API；至少一項有效條件、參數化、日期跨度與筆數限制、穩定 parent 排序及 EventTime 降冪 child 排序。不可從 Core SELECT／JOIN 字串反推正式 DDL。


本版限定GUI的獨立證據peer `c21d7e7e220a09f64d320cc9eff0309e9be8df0a21088cceece0eecbbcc08d52` 無阻擋；Root接受回條 `69b38e831ac1a469bea728665bee2e97c05414a48b13527ab0fcc4f587cfc172`，保留90raw／83通過／7原false及復驗，非全系統驗收。程式提交 X `aa3be9528880d03f74370b22ac979dff4227570d` 已通過461來源綁定 `032ea499e39664af8558b6d148ed25fe74face9b462a9f7af7e8a77f5d88b555`，正常推送功能分支並直接讀回同ref（`30e5dd7e1b5832e3f3c4fbb08cb5956bcab15a26730af6fc164cc35890dca2cb`）。接續本份純文件status提交與main正常快轉；原checkpoint33保持至新metadata真結案，不預填已完成。


### 遠端驗證檔封存待授權（2026-11-21）

- [ ] HOME：71份版本驗證檔整包上傳在程序建立前遭自動核准審查拒絕；原因是缺這批內部程式／部署／驗證資料與指定私有目的地的明確外傳授權。未連線、未上傳、未改checkpoint；已另送精確授權問題，不等待使用者而繼續其他開發。
- [ ] 原CP33及Ready=false計畫保持，9224／f2c1工具均未遠端執行。若後續網站或API版本已前進，禁止直接執行綁舊497／4f runtime的73e結案器；須以新live版本與既有ET202歷史實證重新審查整合結案，不倒退服務或改寫舊證據。


## 公司端交接：IV101 庫房工程群組（2026-11-24）

- 公司端已完成 IV101、IV102、IV103、IV201、IV202、IV207、IV203、IV208、IV205、IV210、IV206、IV211、IV302、IV303、IV304 的 Vue DEV 假資料、WinForms／Service／Core 規格與 API/schema handoff；IV202 見 `docs/modules/INV/開立進料單.md`，IV207 見 `docs/modules/INV/進料單記錄.md`，IV203 見 `docs/modules/INV/開立領料單.md`，IV208 見 `docs/modules/INV/領料單記錄.md`，IV205 見 `docs/modules/INV/開立預訂單.md`，IV210 見 `docs/modules/INV/預訂單記錄.md`，IV211 見 `docs/modules/INV/退料單記錄.md`，IV302 見 `docs/modules/INV/開立退料單_WIP.md`，IV303 見 `docs/modules/INV/退料單記錄_WIP.md`，IV304 見 `docs/modules/INV/退料單確認_WIP.md`。IV310「包裝拆並箱作業」、IV501「成品庫庫房資料」及 IV502「開立成品/半成品入庫單」已完成 DEV／規格交接；目前下一項為 IV503「成品入庫單記錄」。
- 家用端工作：先比對 live `tblinvengineergroupbasis`。公司桌機未取得 `TBLINVENGINEERGROUPBASIS` Oracle DDL/metadata；`database/reference/mestest_first_phase_create_tables.sql` 的同名 CREATE 欄位未核實，請勿視為正式 schema。若無可信 Oracle source DDL，記錄差異與所需欄位後再決定 schema，不要猜。
- `TBLUSRUSERGROUP` 已有可重用的 Oracle source DDL 與 PostgreSQL reference。正式 API 依模組規格提供主檔查詢/Add/Edit/Copy/Delete、active user lookup、GroupType=3 成員查詢及完整集合替換；成員替換須 DataStamp CAS、同步 AgentOf direct/agent rows 並交易回滾。舊 Copy 多次呼叫非原子，正式端需同交易。
- 公司端未連 YMES PostgreSQL、未做正式 API/schema、未執行 build/test/browser。

## 公司端交接：IV102 庫房基本資料（2026-11-24）

- 公司端已完成 IV102 主畫面／Property／Locator DEV 假資料及來源規格，見 `docs/modules/INV/庫房基本資料.md`。其後 IV201、IV202、IV207、IV203、IV208、IV205 亦已交付，目前下一個公司端項目為 IV206「開立退料單」。
- 家用端先比對 live `tblinvinventorybasis`、`tblinvinventoryproperty`。公司桌機受保護 Oracle profile 不存在；repo first-phase Inventory Basis CREATE 不是可核實來源 DDL，Property table 也缺已驗證 CREATE。請按 live schema／正式 metadata 核實欄位、鍵、預設值與 FK，不要推測建表。
- `TBLINVLOCATORBASIS` 已有 Oracle source DDL、metadata、PostgreSQL CREATE-only，直接沿用。主檔狀態 0／-1 依舊 Core 實體刪除主檔、Property、Locator；狀態 2 只軟刪主檔至 -1；狀態 1 拒絕。Property/Locator 也採 0／-1 實體刪除、2 軟刪、1 拒絕。主檔與 Property Approve 分別依 `INV BASIS`、`INV PROPERTY` IssueManagement mapping 決定直接 Active 或 Pending 工作。
- 正式 API 需參數化、授權、DataStamp CAS、批次回應逐筆狀態，並交易保護 cascade／property／locator；部署和整合依家用端待辦既有程序處理。公司端未連 YMES PostgreSQL、未實作正式 API/schema、未執行 build/test/browser。

## 公司端交接：IV103 在製貨架基本資料（2026-11-24）

- 公司端已完成貨架主檔、狀態操作、尺寸配置與 Locator 明細 DEV，來源規格見 `docs/modules/INV/在製貨架基本資料.md`。
- 家用端先比對 live `tblinvstockerbasis`、`tblinvstockerdetail`。桌機受保護 Oracle profile 不存在；first-phase Master CREATE 是推測，Detail 缺可信 Oracle DDL／metadata，不能據此建正式 schema。
- 舊 Service 將主檔和 Locator 明細分別新增；Edit 更新主檔後刪除並逐格重建 Detail，沒有共同交易。正式 API／migration 要先核 live schema，以參數化 SQL、DataStamp CAS 和單一交易保護整組替換、刪除；狀態 0／-1 實體刪除，2 軟刪成 -1 並留明細，1 拒絕。
- 舊 Approve Service 目前直接由 IssueState 0 設為 2；IssueManagement 分支為註解。正式端需確認現行 workflow，不要假設舊註解仍在使用。公司桌機未連 PostgreSQL、未做正式 API/schema、未部署或執行 build/test/browser。

## 公司端前項交接：IV310 包裝拆並箱作業（2026-11-24）

- [x] 公司端已完成 IV310 DEV、Form／Service／Core 規格與手動 static review；規格見 docs/modules/INV/包裝拆並箱作業.md，handoff checkpoint 見 docs/CODEX_HANDOFF_OFFICEPC.md。
- [x] IV310 沿用 WP601 的 19 張共用包裝表 source DDL／metadata／PG CREATE-only references；沒有新增專屬表或新 CREATE。家用端不得複製第二套包裝 schema。
- [ ] 比對 live PostgreSQL schema／migrations 與 WP601 references；確認 L1–L6、Detail、Relation、PackState、PackLog、MergeLog、Config 表與鍵／索引一致，逐一記錄差異。
- [ ] 實作授權的 hierarchy／Pack Rule lookup、Dismantle(mode 0／1／2) 與 Combine command。伺服器重查 FGD／Close／容量／MO／層級／位置／Lot status／現況版本；以單一 transaction 維護 Lx／Detail／Relation／PackState／Log／MergeLog，使用 operation ID／冪等，絕不信任 browser 傳來的階層與 Lot 清單。
- [ ] 單獨裁決 Combine Service 先拆目標再併入造成的跨寫入部分提交，以及舊 Core 未重查 stale state、Form Lot transfer 非同步吞錯、Pack Close 與 CloseFlag 責任落差；正式 API 需可恢復且錯誤可追蹤。
- [ ] Lot BR／Transfer 與 CodeSoft／BarTender 列印透過 outbox／授權 job；不從 browser 任選 server path/printer，不把 DB 成功當作 Lot transfer 或列印成功。
- [x] 公司桌機沒有連 PostgreSQL、未實作正式 API/schema、未 SSH／部署。後續已完成 IV502，目前下一項依選單清冊為 IV503「成品入庫單記錄」。


## HOME 2026-11-29 RT413 正式部署與 EKB live 稽核

- [x] RT413 API-only image 已更新正式 ymes-api，部署 image 為 sha256:0e1094c566837147d55335fe0aeffdca2123ef772ece0d757f86b4bf79f92f32；保留 ymes-api:rollback-before-rt413-20261128-a1。正式 Docker health healthy，/YMES/API/health/ready 回 ready。
- [x] app-browser 驗證 RT413：錯誤月份格式回 400；有效月份查詢安全回 503，原因是正式復刻庫尚無唯一 EQP Break Down / BreakDown 狀態設定。沒有新增或修改正式業務資料。正式 UI 仍顯示尚未開放，交公司端接 Production API，保留 DEV 預覽。詳細紀錄見 RT413 模組 MD 與公司端待辦。
- [x] SSH 唯讀 PostgreSQL catalog 稽核所有 schema：RT904 的 tblEKBBasis、tblEKBDetail、tblEKBKPIDetail、tblEKBLimiteDetail、tblEKBReportMarketIndex，以及 RT905 的 tblEKBKPILog 均不存在（每張 0）。只讀 catalog metadata，未讀業務列，未建表、未變更權限或資料。
- [ ] RT904／RT905 維持待辦，直到公司端交付可信 Oracle source DDL／metadata；不要以 DEV fixture 推測 schema。收到後再建立復刻空表及最小權限。詳見各自模組文件。
- [x] RT413 有效資料正向 API 與 app-browser 驗證已在可丟棄的隔離 PostgreSQL fixture 完成，並清除專用資料庫／角色／服務；正式故障狀態唯一性及歷程同步仍需公司端提供可信來源，見本文件頂端 2026-12-01 紀錄。

## HOME 2026-12-01 WP208 指定批唯讀核對

- [x] 全 repo 搜尋原生查詢／既有 API，並以 PPK／SSH 只讀查核正式 YMES catalog、欄位、PK 與 `ymes_app` SELECT；未讀業務列、改資料庫或擴權。證據及未完成原因見 [WP208 模組文件](docs/modules/WIP/分批處理_元件.md)。
- [x] 公司端已交付 `LoadLotBasisJoinState`、ComponentState、InventoryNo、CarrierState／Detail 的 WinForms／Service／Core 來源條件及功能權限邊界，見 [WP208 指定批查詢與宿主範圍](docs/modules/WIP/分批處理_元件.md#指定批查詢與宿主範圍2026-12-01)。原生 Component／Carrier 查詢沒有排序／分頁；Lot 查詢也沒有固定多 OP／Status 選列規則。
- [ ] 家用端先逐欄比對正式 YMES live schema 與最小 SELECT，依既有登入／功能授權政策定義 Lot／Area／Factory／Inventory 可讀範圍；來源僅證明 Form 控制項權限，未證實資料列授權或 Inventory 宿主信任契約。完成授權前不開放通用 provider；明確處理 Status 4、部分批、貨架、載具與無排序結果，再於隔離資料庫驗證唯讀查詢。

## HOME 2026-12-01 WP602 包裝標籤列印／補印 handoff

- [ ] 先以正式 YMES PostgreSQL catalog 核對 `tblwiplabelprintlog_pkg`、`tblwiplabelreprintlog_pkg` 與 WP601 L1–L6 的 `LabelPrintID` 欄位。公司桌機缺少受保護 Oracle profile，尚未交付兩張歷程表的可信 Oracle DDL／metadata；在收到 DDL 前不按 fixture 或 Core INSERT 欄位臆造 schema。見 [WP602 規格](docs/modules/WIP/包裝工單標籤補印_WP602.md)。
- [ ] 取得可信 DDL 後，比對 live columns／keys／indexes／LOB，僅建立缺少的來源空表並授最小權限；再按 Form／Service／Core 契約評估登入保護讀取及首次列印／補印 log command，將 LabelPrintID、快照與補印稽核置於可追蹤的交易／補償設計中。
- [ ] 實體 CodeSoft／BarTender COM 列印不能由瀏覽器 API 假裝成功；在提供授權的本機列印代理、標籤範本解析、身分／冪等／錯誤補償設計前，不開放 Production 列印寫入。公司端 WP602 頁目前只在 DEV 以假資料模擬。

## HOME 2026-12-01 WP611 不良品入庫至 TipTop handoff

- [ ] 對照 PostgreSQL live schema／migration 與已交付的可信 Oracle DDL；三張 SCR inventory 表的 MESTEST DDL／metadata 及 CREATE-only 在 `database/reference/mestest_wip_wp626_wp627_wp628_*`。先核 live 欄位／PK／migration，再判斷必要的 forward migration。見 [WP611 規格](docs/modules/WIP/不良品入庫至TipTop_WP611.md)。
- [ ] 確認 MO／Source 0、1、2 的 live keys、動態 FailBin、Inventory／Locator／ERPInventoryNo 對照；設計權限保護讀取與具冪等性的 ERP→MES command，伺服器重查完整 LotSerial／Qty／BookingFlag。
- [ ] 明定 ERP Create、MES 庫存／SCRIN／ReverseHistory、ERP Undo 的狀態、timeout unknown outcome 與可恢復補償；避免 Undo 失敗後只釋放 booking，並裁定舊 Core CloseLot 註解與可執行程式碼不一致的正式語義。家用端負責正式 API/schema 與驗收；公司端未連 PostgreSQL 或實作 API。

## HOME 2026-12-01 WP612 工單退料至 TipTop ERP handoff

- [ ] 對照 PostgreSQL live schema／migration 與可信 Oracle DDL；`TBLOEMOMATERIALTOERPLOG` 的桌機 Oracle DDL／metadata 缺失，尚不能確認欄位、鍵、索引及 trigger；取得來源前不按 Core INSERT 或 DEV fixture 臆造 schema。見 [WP612 規格](docs/modules/WIP/工單退料至TipTop_ERP_WP612.md)。
- [ ] 核對 MO Material State 的物料／批號／替代料複合鍵、ERPNo／ERPUnitNo 映射、OPNo 排序、InventoryNo 無實際 Core 用途及 live 權限；伺服器須於交易內重查最新可退 Qty，明訂 ERP 與 MES 共用的唯一退料量與 affected-row 條件。
- [ ] 設計具冪等 ID 的 TipTop→MES 狀態流程：MES 寫入 log 與 Material State 必須原子；ERP 建單成功後 MES 失敗／timeout 要持久化單號及恢復狀態，提供安全 Undo／重試／對帳，不得只清畫面。原生未掛入 MenuItem，Production API／UI 應受 Function ACL 保護並先確認開放策略。
- [ ] 家用端負責 live schema、正式 API、交易／補償及驗收；公司端僅提供 DEV 假資料與來源 handoff，未連 PostgreSQL 或實作正式 API。

## HOME 2026-12-01 WP615 工單退料至 WorkFlow ERP handoff

- [ ] 對照 PostgreSQL live schema／migration 與可信 Oracle DDL；桌機缺 `TBLOEMOMATERIALTOERPLOG`、`TBLERPReThrowTicket` DDL／metadata，無法確認鍵、LOB／RequestXML、trigger 等細節，取得可信來源前不以 Core SQL 或 DEV fixture 猜 schema。詳見 [WP615 規格](docs/modules/WIP/工單退料至WorkFlow_ERP_WP615.md)。
- [ ] 設計具冪等鍵的 MES 預扣與狀態機：Status=2 扣料、ERP 逾時 Status=3／Type=2 ticket、成功 Status=0 綁 ERPNo、明確失敗還原 Status=1。Material State 與退料 log 寫入／補償須原子，於 server 重查複合鍵與最新 Qty；拒絕 0／負數／超額退料。
- [ ] WorkFlow 原始 RequestXML 必須受整合服務專用權限保護，不向一般畫面或日誌輸出；重拋只能使用已保存且核准的票券，不可由使用者任意提交 XML。支援外部 timeout unknown outcome、ERP 已成功但 MES ConfirmState 失敗、Cancel 失敗之人工／自動對帳及可恢復重試。
- [ ] 核實序號器 `TBLSYSSERIALNO` 的 live key／併發唯一性、Type=2 filter、ERP 單別／MO 拆碼／OPNo `****` 契約與 Function ACL；家用端負責正式 API、schema、交易／補償及驗收，公司端未連 PostgreSQL 或實作 API。

## HOME 2026-12-01 WP617 工單退料至 T100 ERP handoff

- [ ] 對照 PostgreSQL live schema／migration 與可信 Oracle DDL；`TBLOEMOMATERIALTOERPLOG` 的 Oracle DDL／metadata 缺失，桌機受保護 Oracle profile 不存在，尚不能確認欄位、鍵、索引及 trigger。取得可信來源前不依 Core INSERT 或 DEV fixture 臆造 schema；見 [WP617 規格](docs/modules/WIP/工單退料至T100_ERP_WP617.md)。
- [ ] 核實 MO／料號／料批複合鍵與替代料多列行為、單別 `asft323`、日期格式、ERPUnitNo null fallback、MaterialNo／ERPNo 映射及 InventoryNo 不被 Core 使用的差異；server 交易內重查最新 Qty，定義冪等 operation ID 並檢查 affected rows。
- [ ] T100 Create 與 MES `MOIssueReturn` 需持久化狀態與外部單號；MES log／Material State 更新原子化。MES fail／timeout 後提供安全取消或對帳流程，避免照舊 Form 清空表單造成 ERP/MES 分歧；正式 API 依 Function ACL 保護，不接受 browser 直接提交 T100 XML。
- [ ] 家用端負責 live schema、正式 API、transaction／compensation 與驗收；公司端只交付 DEV 假資料和規格，未連 PostgreSQL、未建立 schema／migration 或實作 API。

## HOME 2026-12-01 WP618 不良品入庫至 T100 ERP handoff

- [ ] 對照可信 Oracle DDL／metadata 與 PostgreSQL live schema/migration。三張目的 SCR inventory 表的 Oracle DDL／metadata 與 CREATE-only 已交付；其他直接寫入表 `TBLINVSCRINBASIS`、`TBLINVSCRINDETAIL`、`TBLINVSCRINCOMPONENT`、`TBLINVSCRINFAILBIN`、`TBLWIPREVERSEHISTORY` 仍依各自可信 refs／live schema 核對。FailBin `BIN1`–`BIN8` 欄按 `TBLSYSBIN` mapping 解讀，勿從 fixture 猜 mapping。見 [WP618 規格](docs/modules/WIP/不良品入庫至T100_ERP_WP618.md)。
- [ ] Query API 核實 MO、Source 0／1／2、BookingFlag、Error detail、InventoryType=3、ERPInventoryNo 與 Locator。舊 Form 對 `ChkmesStockIn_Lot` 傳 AllIn=True；Core 對找到的三種來源列更新 BookingFlag=1 並以 row-count helper 檢查，但 helper 交易語意未確認。正式 server 仍須對 Source＋InventoryNo＋LotSerial＋Qty 原子預約並確認精確 affected rows。Form 傳入 MES list 不含 Source，Core 依來源表反查；定義同鍵 Component／FailBin 同時存在時的穩定行為。
- [ ] ERP Create → MES 收料 → T100 Cancel 設計 idempotency key 與持久狀態機，覆蓋 ERP／MES timeout unknown outcome、MES exception 未取消、取消失敗、BookingFlag 釋放後重送風險及人工對帳。MES 寫入須參數化、單一交易、伺服器重查最新來源與 Qty。
- [ ] 裁定 C# Core 實際 `CloseLot` 與相鄰註解不一致時的產品規則；確認 `ExecuteSQLNoneQuery_UPD` 原子性與 `warehouse_process_t100` 的 reservation 契約。家用端負責正式 API/schema/migration／整合／驗收；公司端未連 PostgreSQL、未實作 API。

## HOME 2026-12-01 WP624 產品列印歷程查詢及補印 handoff

- [ ] 對照 PostgreSQL live schema／migration 與可信 Oracle DDL／metadata：直接寫入 `TBLWIPLABELPRINTLOG`、`TBLWIPLABELREPRINTLOG`，並讀取 `TBLWIPLOTBASIS`、`TBLPRDLABELMAP` 與產品／標籤定義。桌機受保護 Oracle profile 不存在，尚無可信 CREATE-only；不可按 Core SQL 或 DEV fixture 臆造 schema。詳見 [WP624 規格](docs/modules/WIP/產品列印歷程查詢及補印_WP624.md)。
- [ ] 設計 Function ACL 保護的原列印／補印唯讀查詢，日期必填、穩定排序、有上限分頁；裁定 CustomerNo 正式篩選行為。補印 command 需 server 重查原列／批號／mapping，限制來源列與 `LabelSource=1`，檢查 original PrintLog affected rows，將狀態更新與 RePrintLog insert 放同一交易並採冪等鍵。
- [ ] 不接受 browser 傳入的 LabelContent、mapping、使用者／電腦／軟體或列印結果作為可信資料。為實體列印與 DB 無法原子化的邊界設計持久化 intent／結果、timeout unknown outcome、log 失敗對帳及人工恢復；檢查 `ComponentNo` 與產品／通用 mapping 的真實選擇契約。
- [ ] 原生 Function 未掛入 MenuItem；確認正式開放策略及授權後再設 production API／UI。公司端只交 DEV 假資料與來源規格，未連 PostgreSQL、未做正式 API/schema／migration。

## HOME 2026-12-01 WP625 物料列印歷程查詢及補印 handoff

- [ ] 對照 PostgreSQL live schema／migration 與可信 Oracle metadata。直接查詢／更新 `TBLMTLLABELPRINTLOG`、新增 `TBLMTLLABELREPRINTLOG`；另參照 `TBLMTLLABELMAP`、`TBLMTLMATERIALVENDORMAP`／`TBLMTLMATERIALVENDOR`、`TBLINVWIPINVENTORY_RAW` 與 Label Value 來源。`TBLMTLLABELMAP`／`TBLPRDLABELBASIS` 可信 DDL refs 已有；桌機無受保護 Oracle profile，兩張歷程表等其餘 refs 的 DDL／metadata 未取得，禁止由 Core SQL 猜 CREATE。詳見 [WP625 規格](docs/modules/WIP/物料列印歷程查詢及補印_WP625.md)。
- [ ] 正式 read API 需參數化、日期有界、穩定排序、分頁及 row cap；修正現有 Form／Service 日期參數契約不一致，並保證 MaterialLotNo 條件正確。驗證歷程索引與過濾條件；不得複製舊版日期被忽略的全表讀取及批號 SQL 語法錯誤。
- [ ] 補印只使用經授權的 PrintProgress 原列；server 重查 PrintLog、LabelSource=5、MaterialNo／Lot／Vendor、目前 LabelValue。以冪等鍵、單一 transaction、affected-row 條件更新原列狀態並新增 RePrintLog；勿信任 browser 傳入的 LabelContent／identity。實體列印與 DB 無法原子化，須對帳列印成功後 log 失敗、unknown outcome 及可恢復重試。
- [ ] 原生 Function 未掛入 MenuItem；確認正式開放策略及 Function ACL。家用端負責 live schema／正式 API／migration／整合／驗收；公司端未連 PostgreSQL、未實作正式 API／schema。

## HOME 2026-12-01 WP626 入庫至 TipTopICD ERP handoff

- [ ] 對照 PostgreSQL live schema／migration 與 WP605／WP201 及新 Oracle DDL refs。`TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE` DDL／metadata 已取得；家用端核 live FGD／WIP／Lot／Component 結構、只為缺少物件建立必要 migration，並核實 GoodBin 完整入庫／取消回復副作用。見 [WP626 規格](docs/modules/WIP/入庫至TipTopICD_ERP_WP626.md)。
- [ ] 建立 Function ACL 保護的 MO／Lot／庫存 query 與冪等 stock-in command；server 重查來源 Qty、BookingFlag、Component／Good Bin、packing `SysQty`、產品及目的庫。將 `CreateStockInData`、MES 本地交易、ERP Undo intent／結果做持久化狀態機；涵蓋 timeout unknown outcome、undo 失敗與人工對帳，禁止舊流程釋放預約後無條件重送。
- [ ] 核實 `MOStockIn_TP` 在 Good Bin 完整入庫的實際產品規則及 `TBLSYSBIN` mapping；`TBLINVFGDINBIN` schema 已有可信 reference。裁定 ERP 包裝 Qty=`SysQty` 與 MES Qty=`InInvNum` 差異。家用端負責 live schema、migration、正式 API 與整合驗收；公司端未連 PostgreSQL、未做正式 API/schema。

## HOME 2026-12-01 WP627 不良品入庫至 TipTopICD ERP handoff

- [ ] 對照 PostgreSQL live schema／migration 與 WP201／WP603／WP215、新交付的三張目的 SCR inventory Oracle DDL references。先核 live 表與 PK，再為確實缺少的物件建立 forward migration；`BIN1`–`BIN8` 使用方式依 `TBLSYSBIN`，不從 fixture 猜 mapping。見 [WP627 規格](docs/modules/WIP/不良品入庫至TipTopICD_ERP_WP627.md)。
- [ ] Query API 依 Function ACL 回傳 MO、Source 0/1/2、LotSerial、錯誤原因、Component、FailBin、來源／目的 Inventory 與 Locator／ERP mapping。Command server 重查來源列／數量／BookingFlag，依 Source＋InventoryNo＋LotSerial 精確預約，拒絕任意部分入庫。
- [ ] 對 ERP Create → MES 原子寫入 → ERP Undo 設冪等狀態機與 operation ID；持久化 timeout unknown outcome，Undo 失敗需人工對帳，MES 庫存及 ReverseHistory 需單一交易。裁定 `CloseLot` 舊註解與執行碼衝突及跨 Source 同鍵語義；家用端負責 live schema／正式 API／migration／整合驗收，桌機未連 PostgreSQL 或實作 API。

## HOME 2026-12-01 WP628 取消入庫至 TipTopICD ERP handoff

- [ ] 對照 PostgreSQL live schema／migration 與 WP201／603／605／215／627 refs。FGD 取消會寫 FGD、WIP SEMI、Lot、Component、Good Bin、reservation 與 release log；SCRIN 回補依 Source 0／1／2 分派。`TBLINVFGDINBIN`／`TBLWIPGOODBINSTATE` Oracle DDL／metadata 已交付，家用端先核 live schema 並僅補必要 migration。詳見 [WP628 規格](docs/modules/WIP/取消入庫至TipTopICD_ERP_WP628.md)。
- [ ] Query／command 依 Function ACL 重查單據版本、State=2、ERPNo、可信 ERP source、`INVType`、MOState 及回補前置條件；原始 `LoadFGDInNoUnionSCRInNo` 沒傳 `IsERP=true`，不能只用 ERPNo 將其它來源單送去 TipTopICD。以鎖及 idempotency key 防止重複取消。
- [ ] 持久化 `UndoCreateStockInData` intent／request／response 與 timeout unknown outcome。只有確認 ERP 取消成功後，在單一本地 transaction 回復各庫存／Lot／reservation／release log 並完成 `State=-1`；ERP 成功但 MES 失敗須保留可恢復狀態、提供對帳與安全重試，不能讓 `State=-2` 永久漏出。
- [ ] `UpdINVInfo` 會覆寫 `OrgState`，正式 schema 應另存原始狀態與狀態事件。家用端負責 live schema、migration、正式 API、ERP integration、恢復與整合驗收；公司端只交付 DEV／來源 handoff，未連 PostgreSQL、未實作 API。

## HOME 2026-12-02 UR201 部門基本資料 handoff
- [x] 已新增部門清單真 MVC/Npgsql 唯讀切片，完成隔離 PostgreSQL 真 MVC 23 項測試與獨立靜態複審；未部署、未註冊正式 gate/source，正式功能權限、資料列範圍、UI 接線與查詢契約仍待確認。controller 被既有 MapControllers 自動發現，缺 gate/source 回 503；詳 [UR201 模組](docs/modules/USR/部門基本資料_UR201.md)。
- [x] UR201–UR204 加入 DEV gate 與切換帳號／環境清除合成狀態；四元件 vue-tsc、獨立靜態複審通過。隔離 app-browser 逐頁驗切離 DEV 隱藏假資料，UR201／202／203 的新增視窗切離會關閉；各頁 CRUD 及正式 API／資料庫未完成驗收。
- [x] PPK／SSH 唯讀盤點：Department 已存在，14 欄、4 項 defaults 與 PK 符合來源 CREATE-only，app 有 SELECT、無表級 DML 或欄級 INSERT／UPDATE；未讀業務列或改遠端，詳模組。

- [ ] Pull 最新 `main`，閱讀 [UR201 規格](docs/modules/USR/部門基本資料_UR201.md)。先依當前 live catalog 核對 `"YMES".tblusrdepartmentbasis`；家用端舊待辦已記錄欄位／型別／NULL／PK 一致、0087 已補 source DEFAULT 0，0085 已授予 `ymes_app` SELECT。UR201 無新表／migration，不要重建或覆蓋既有表。
- [ ] 提供 UR201 Function ACL 保護的參數化、分頁 GET；依登入／授權範圍查 DepartmentNo、名稱／簡稱、成本中心及 IssueState，回傳 12 個 Grid 欄位及 DataStamp。不要暴露舊 Core 的可拼接 AdditionalXml，也不要無上限全表載入。
- [ ] 新增／複製驗證欄長、必要欄位、唯一 DepartmentNo；Creator／CreateDate 由 server 設定。編輯僅允許 IssueState=0，使用 DepartmentNo + DataStamp CAS，更新 Reviser／ReviseDate 並遞增版本。不要沿用 WinForms Apply 遺漏 ControlDTConect／DTConectQty 的缺陷。
- [ ] 刪除／停用逐筆重查狀態與版本：0／-1 硬刪須核 `tblusrshiftbasis` 子資料與歷程保留政策，在單一交易處理關聯及部門，並補舊 Service 硬刪路徑未使用 DataStamp 的缺口；2 以 CAS 轉 -1；1 拒絕。明定多筆請求全批原子或部分成功並逐筆回報。
- [ ] 核准由 server 依實際 `DEPARTMENT BASIS` Issue Job Map 接 Issue Management；Direct／Pending、核准／退回、通知需交易安全、冪等。不可由 browser 決定正式路徑或直接更新 IssueState。Work Time 明細另屬 UR_WorkTime，不在 UR201 API 寫入。
- [ ] 公司端只完成 DEV／WinForms／Service／Core 規格與 handoff；未連 PostgreSQL、未實作／驗收 API/schema，家用端自行完成正式 live schema 核對、API 與整合驗收。

## HOME 2026-12-02 UR202 班別基本資料 handoff
- [x] 唯讀盤點：Shift 已存在 13 欄及 PK、無 defaults，app 有 SELECT 但無表級 DML 或欄級 INSERT／UPDATE；原生 DDL 尚缺，不能由推測檔認定一致，已列公司待辦。

- [ ] Pull 最新 main，閱讀 docs/modules/USR/班別基本資料_UR202.md。唯讀核對 YMES.tblusrshiftbasis 完整欄位／型別／長度語意／NULL／default／PK／unique／FK／index／trigger／owner／ymes_app 權限；既有 catalog 已記錄該表存在、PK=(departmentno,shiftno)、app 有 SELECT，不重建或覆蓋。不要套用 database/reference/mestest_first_phase_create_tables.sql 中明確標為推測的 ShiftBasis 欄位。
- [ ] 同一 catalog 範圍查找 tblUSRShiftExceptionTime、Exception Basis 與 TBLUSROperatorLoginExcep 的實際 relation／migration／欄位／keys／FK／index／owner／權限，並取得同源同版 Oracle 原生 DDL／metadata；桌機受保護 profile 不存在，現無可信 Shift／Exception DDL。沒有證據前不新增 CREATE／migration。
- [ ] 建立 Function ACL 保護、參數化、分頁的 ShiftBasis query；回傳 DepartmentNo／ShiftNo／ShiftName／FromTime／ToTime／Description／Creator／CreateDate／ERPNo／Reviser／ReviseDate、IssueState、DataStamp。Add／Copy 由 server 設 audit、驗證複合鍵與長度；Edit 僅接受 IssueState=0 並以複合鍵＋DataStamp CAS。ymes_app 目前 SELECT 不代表可寫，採最小權限正式寫入路徑。
- [ ] Delete／Approve server-side 重查狀態與版本；確認硬刪對異常工時／使用者登入例外／日曆資料與 FK 的影響，修正硬刪未帶 DataStamp、多筆可能部分成功。簽核路徑依 SHIFT BASIS Issue Job Map 決定，direct／pending／approve／reject 不採信 browser 決定。
- [ ] 班別異常時數設唯讀 GET 與完整替換 PUT；檢查 ExceptionItem 有效且唯一、0 < ExcepTime <= 24；單一交易處理 DELETE／INSERT、並發與稽核，空清單明確代表清空。先確認現行 Core helper 的 transaction 行為。
- [ ] Work Time／Shift Exception 只在適用狀態提供入口；Work Time template 的維護 API 不併入 UR202，接續 UR203。家用端負責 live schema／必要 migration／正式 API／整合驗收；公司桌機未連 PostgreSQL、未實作正式 API。

## HOME 2026-12-02 UR203 工作日曆樣板 handoff
- [x] 唯讀盤點：WorkTimeTemplate 全 schema 無同名或去底線 relation；缺原生 DDL 已列公司待辦，未讀業務列或修改遠端。

- [ ] Pull 最新 main，閱讀 docs/modules/USR/工作日曆樣板_UR203.md。唯讀核對 tblUSRWorkTimeTemplate 的 live relation、所有欄位型別／長度語意／NULL／default／PK／unique／FK／index／trigger、owner 與 ymes_app 權限；repo 沒有主表 DDL，navigation seed 的 issuetable 不是 CREATE evidence。取得同源同版 Oracle DBMS_METADATA DDL／dictionary metadata 後才評估 migration。
- [ ] 唯讀核對 WorkTime 日曆表與 TemplateNo 的關聯、既有使用資料、FK／歷史保留及刪除限制；UR204 表單載樣板並將 TemplateNo 寫入日曆記錄。查詢工作只讀 catalog，不讀業務列或修改遠端。
- [ ] 提供 Function ACL 保護、參數化、穩定排序與分頁 GET，按 TemplateNo／IssueState 查詢；回傳 TemplateNo、StartTime、EndTime、ExceptTime、ActualTime、TemplateColor、Description、audit、IssueState、DataStamp。新增由 server 建 Creator/CreateDate 並保證唯一；編輯只允許狀態 0、key 不可改，以 DataStamp CAS 更新 Reviser/ReviseDate。
- [ ] 核准與刪除由 server 重查狀態／版本：0／-1 硬刪前確認日曆引用及 FK；2 依產品政策 CAS 停用為 -1；1 拒絕一般刪除。核准依 WORKTIME TEMPLATE Issue Job Map 接 Issue Management；待簽核 approve／reject 必須同步 DataStamp／audit 並有冪等交易，不複製舊 Core 純改狀態 SQL。多筆刪除需原子或逐筆結果。
- [ ] 由 server 依核定規則重算 ActualTime（分鐘），驗證 ExceptTime、起訖時間、跨午夜與結果範圍；不採信 browser 傳來的 ActualTime。按可信 DDL 決定 PG Time／numeric 型別與 TemplateColor ARGB 映射，不從 Core DML 推 CREATE。
- [ ] 家用端負責 live PostgreSQL schema／必要 migration／正式 API／整合驗收；公司桌機只交 DEV／規格，未連 PostgreSQL、未實作正式 API。

## HOME 2026-12-02 UR204 廠區工作日曆 handoff
- [x] 唯讀盤點：WorkTime 全 schema 無同名或去底線 relation；缺原生 DDL 已列公司待辦，未讀業務列或修改遠端。

- [ ] Pull 最新 main，閱讀 `docs/modules/USR/廠區工作日曆_UR204.md`。唯讀掃描 YMES 所有 schema／migrations，確認 `tblUSRWorkTime` 是否已存在，核 owner、欄位型別／NULL／default／PK／unique／FK／index／trigger、`ymes_app` 權限及 SiteNo／對象 ACL。repo 與 `D:\iMES` 目前只找到 Core DML，沒有原生 Oracle DDL；不可由欄位清單猜建表。
- [ ] 核實 `tblUSRWorkTimeTemplate` 的活躍樣板關聯、`tblUSRWorkTime` 的 ObjType／ObjNo／WorkDate 複合鍵、WorkYear／WorkMonth、Confirm 語意及既有資料；確認 Confirm 更新是否應限定 WorkYear，避免舊 Core `SetWorkTimeConfirm` 擴大到其他年份。
- [ ] 建立按授權 SiteNo、年份、月份查詢的唯讀 API；整月替換需同一交易，驗證月份完整日期集合、每日唯一、樣板仍啟用與權限範圍。server 重算 ActualTime、處理跨午夜規則、寫入 Confirm/audit 並回傳逐日結果；不接受 browser 傳入的確認狀態。
- [ ] 只有取得同版可信 Oracle DDL／metadata 且確認 live table 不存在後，才考慮 PostgreSQL migration。家用端負責 live schema／正式 API／整合驗收；公司桌機只交 Vue DEV／規格，未連 PostgreSQL。
C:\Users\User

## HOME 2026-12-03 SYS SS509 網頁佈告欄 handoff
- [x] 家用端修 SS509 DEV 可見選取、篩選／搜尋草稿、Apply 後轉編輯、確認快照／重驗、背景 inert 與身分／DEV 重置；局部型檢、獨立靜態複審與合成 app-browser 依不同 SHA 的實際範圍見 [SS509 模組](docs/modules/SYS/網頁佈告欄_SS509.md)。未接正式 API／DB、未驗正式簽核及權限。
- [x] tests/isolated/ss509-current-http 公告消費端候選的真 MVC／假身分與假來源 29 項合成測試已由主代理重跑通過，release_audit 靜態複審通過；候選僅在 tests，未接正式 API／DB 或真 ACL。正式來源／scope、時間域與 timezone、同時間平手排序及 HTML 安全呈現仍待核。


- [ ] Pull 最新 main 並閱讀 docs/modules/SYS/網頁佈告欄_SS509.md。公司端已完成 SS509 Vue DEV 與 Form／Service／Core 規格，未連 PostgreSQL、未做正式 API/schema。
- [x] 家用端以 PPK／SSH READ ONLY 核 `ymes`／5432（system ID `7483802566828922547`）：全 schema 按小寫／去底線比對 `tblSYSBulletin`，`pg_class` 各 relation 類型及 `pg_type` 均無等價物件；未讀業務列或改庫。因目標不存在，不能推定現有欄位、鍵、owner 或 ACL；repo database 只見 navigation seed 引用，未見可信原生 DDL。詳 [SS509 模組](docs/modules/SYS/網頁佈告欄_SS509.md)。
- [ ] 取得部署同版 Oracle `tblSYSBulletin` 完整 DDL／dictionary 後逐欄比對型別、長度、BYTE／CHAR、nullable、default、PK／UK／FK、index、trigger 與 DataStamp；不以 Caption＋CreateDate 推定主鍵，將來執行前重新核對 live catalog。缺來源不猜建表。
- [ ] 實作登入保護的 SS509 列表／新增／編輯／刪除／簽核與公告展示 API。伺服器重新驗 FunctionKey、欄位、狀態、使用者授權和有效期間；全部 SQL 使用參數化，前端檢查不能代替 server validation。
- [ ] 編輯與狀態更新需以 DataStamp CAS；核准依正式 IssueJobMap／Issue 流程處理 0→2 或 0→1，核對原碼 Caption='111' placeholder、交易與錯誤補償。硬刪／停用需交易內重查狀態及版次。
- [ ] 裁定狀態 1 刪除的舊 Core no-op／Service success 行為；正式 API 不得回報假成功。批次逐筆回傳成功／失敗或使用全有全無交易，修正舊 Form 多選刪除把作用中列 DataStamp 傳給每個目標的問題。
- [ ] 公告消費 API 只回傳 IssueState=2 且 StartDate／EndDate 覆蓋 server current time 的列，穩定排序並明確定義邊界；不得讓未凍結／簽核中／停用內容出現在一般公告。

## HOME 2026-12-03 SYS SS510 表單控制項設定 handoff

- [x] 2026-12-03 PPK／SSH 唯讀核 `ymes`／5432／system ID `7483802566828922547`：全 schema（含非系統 schema）`pg_class` 各類 relation 與 `pg_type` 的 `tblSYSFunctionControl` 同名／去底線等價名稱均無；因此無欄位／PK／owner／app 權限可核。未讀業務列或更動資料庫，結果不涵蓋其他資料庫；詳 [SS510 模組](docs/modules/SYS/表單控制項設定_SS510.md)。

- [x] DEV 預覽已修篩選後隱藏 Function 的作用目標、切換／Generate 覆蓋草稿前確認，以及非空身份 gate／切身份重建；局部 vue-tsc 與獨立靜態複審通過。保留合成 Generate 對既有 flag 不變、僅更新說明的語意；正式 manifest、ACL、交易與 DB 未驗。
- [x] 55324 app-browser 合成測試（wrapper `636c021c`／DEV `81d4e39e`）：編輯 btnQuery 後切 Function 與 Generate 各出現放棄確認，取消後草稿保留；儲存合成修改後篩選 WIP 得一筆並切換明細；切 QA-B 重置為五筆和原始「查詢」，關 DEV 顯示正式 API 未接。未測 module 切換時 dirty 確認、Generate 實際執行或外部側欄導覽；測試站已停止。
- [x] SS510 DEV 的側欄葉選單與 Home 離開前已加入未儲存草稿確認；55326 真 App／假 session、禁網合成 app-browser 驗側欄與 Home 各取消保留原 URL／草稿、確認後切頁；獨立靜態複審及兩元件局部型檢通過，測試站已停止。固定版本、測試 host 入口修正與未測情境詳 [SS510 模組](docs/modules/SYS/表單控制項設定_SS510.md)；正式 ACL／API 未驗。
- [ ] browser Back／Forward、refresh／關閉分頁及其他程式導覽尚未納入上述 guard；若要擴大範圍須另設計並驗證，不能由側欄測試推論已涵蓋。身份／DEV 切換仍應立即清除，勿沿用舊使用者資料。

- [ ] Pull 最新 main 並閱讀 docs/modules/SYS/表單控制項設定_SS510.md 及更新後 docs/modules/USR/群組權限設定_UR104.md。SS510 Core 已確認實際 relation 為 tblSYSFunctionControl；公司端沒有可信 Oracle DDL／metadata，未連 PostgreSQL、未猜 CREATE。
- [ ] 取得部署同版 Oracle DDL／dictionary 後，依可信來源核對 tblSYSFunctionControl 欄位型別、長度語意、nullable/default、PK／unique／FK／index／trigger，並在可用時重核對象與 app 權限；不得用 Core 欄位清單猜 DDL，也不要另外建立重複 control registry。
- [ ] 實作登入保護、FunctionKey SS510 ACL 的 module/function/control list 與 batch edit API；重用現有 Function／Menu API，檢查每個 ModuleNo、FunctionNo、FormName、ControlName 都在可信 manifest／已登錄資料內。全部 SQL 參數化，log 記錄變更者與差異。
- [ ] UI 依來源管理 ControlType／ControlName 唯讀、UpdateDBFlag／Description 可改；僅 UpdateDBFlag=1 可進 Group Control Privilege 選取清單。核實現有 UR104 PrivType=0 關聯、server-side user/group ACL，避免未授權修改可直接影響多個 MES Form。
- [ ] 不要從 browser/API 任意載入或反射執行 ExecutionFile。若需要 Generate，改用 build pipeline 產出的簽章／allowlist manifest，並決定 manifest 與實際部署 Form version 的同步方式。
- [ ] 核對 source upsert 的 FunctionNo+ControlName existence predicate 與 FunctionNo+FormName+ControlName update predicate 不一致、既存列只更新 Description、無 DataStamp/CAS、CollectionSQL 多列 transaction/partial failure；以 live unique key 決定自然鍵並測試 batch atomicity。不得複製 source SQL 字串串接。

## HOME 2026-12-03 SYS SS511 數據封存 handoff

- [x] 家用端 PPK／SSH 唯讀核 `ymes`／5432、system ID `7483802566828922547`：全 schema（含非系統 schema）的 `pg_class` 各類 relation 與 `pg_type` 中，`TBLSYSARCHIVEBASIS`、`TBLSYSARCHIVERELATION`、`TBLSYSARCHIVECONFIG` 同名／去底線等價名稱均無；故無欄位／PK／owner／`ymes_app` 權限可核。未讀業務列、未修改資料庫；不涵蓋其他資料庫，詳 [SS511 模組](docs/modules/SYS/數據封存_SS511.md)。

- [x] DEV 預覽修正身份／DEV 切換清場、主表與子關聯的可見目標／刪除快照、目的端切換清舊比對、模擬封存日期與目標確認、草稿關閉提示及卸載時 timer／合成密碼清理；局部 vue-tsc 與獨立靜態複審通過。僅合成記憶體，未驗正式 API、ACL 或跨資料庫交易。
- [x] 55325 app-browser（wrapper `17215b03`／DEV `6e3bfe51`）：刪主表確認列出 `DEMO_MO_LOG` 及連帶 `DEMO_MO_LOG_ITEM`，確認後僅剩 `DEMO_LOT_TRACE`、無關聯；模擬封存確認列截止日、目的端與表格；取消後切 QA-B 恢復初始主表與關聯，關 DEV 顯示 API 未接。舊 DEV `acc6cc4e` 另驗勾關聯後新增主表會清選取、回原主表關聯保留。空日期、切換目的端及密碼草稿尚未 browser 測試；測試站已停止。
- [x] 最終 DEV `d0899fe9` 開啟三種新增表單時清除前次提示，局部 vue-tsc 通過；55325 窄測新增主表、關聯、目的端各以空白觸發必填錯誤，取消並重開同表單後均不再顯示舊錯誤；其他行為未在此版重驗。
- [x] SS511 側欄異頁 leaf／Home 草稿保護候選已完成局部型檢、獨立靜態複審及 55330 輕量真 App／假 session 合成 browser 窄測：新增表格輸入草稿，以鍵盤進入背景側欄公告或 Home，取消離頁各保留 URL／草稿，確認各自切頁。其他 App 頁面為替身；55328 的逾時歷史及固定 SHA 詳 [SS511 模組](docs/modules/SYS/數據封存_SS511.md)。55330 已停止；候選未提交，非正式 API／ACL 驗收。
- [ ] 55330 未測另外兩種新增表單、身分／DEV／登出、無草稿／同頁；modal 的頁內 inert 不涵蓋 App 側欄，鍵盤可到背景，並非完整焦點隔離。Back／Forward、refresh／關閉及其他程式導覽仍不在此次 guard 範圍。

- [ ] Pull 最新 main 並閱讀 [SS511 規格](docs/modules/SYS/數據封存_SS511.md)。公司端已核對 Form／Service／Core 並完成五分頁 Vue DEV；封存、刪除、目的端結構修正只是假資料模擬，未連 PostgreSQL、未做正式 API/schema。
- [ ] 公司端未找到 `TBLSYSARCHIVEBASIS`、`TBLSYSARCHIVERELATION`、`TBLSYSARCHIVECONFIG` 的可信 Oracle DDL／metadata；桌機受保護 Oracle profile 不存在。家用端先唯讀核 YMES catalog／migrations／權限；不得從 Core DML 自行推 CREATE，需部署同版 Oracle DDL／dictionary 後才決定是否建缺表。
- [ ] 若確認需要此設定 schema，核對欄位型別／BYTE-CHAR、NULL/default、PK／UK／FK、index、trigger；目的端密碼改用 server-side secret reference，設定 GET 不回密碼。舊 Core 以 Base64 解碼密碼（可逆），Form Confirm 與 Apply 對密碼輸入編碼不一致；不可複製此契約或字串 SQL。
- [ ] FunctionKey `SS511` 授權保護 Archive Config／Basis／Relation API；server 驗證來源表與欄位 allowlist、唯一 Active 目的端、目的端不是 MES source。Archive／Delete 改由 server job 管理日期切片、父子順序、跨 DB 原子性、取消／重試／逐日結果與 event log；browser 不提供連線字串、SQL 或 DDL。
- [ ] Schema compare 先提供唯讀差異；任何 DDL 修正須限制 identifier 與支援差異類型並有核准政策。原 Form 明示型別／長度 mismatch 不會由 Correct 修正；不要接受 browser 任意差異 SQL。

## HOME 2026-12-03 SYS SS512 BASE64 密碼編解譯 handoff

- [x] 已新增 [SS512 可攜式 Node 合成回歸](tests/isolated/ss512-base64/README.md)：解析真 Vue SFC 的 TypeScript AST 並執行兩個轉換函式，23 項通過、root 重跑通過且 github_audit 獨立靜態複審未見阻擋。僅驗合成函式，非瀏覽器互動／身分 gate／正式 ACL 或部署驗收；孤立 surrogate 與 .NET 不同，未宣稱所有異常 UTF-8 相容。

- [x] DEV 預覽以非空登入身分 gate 並切身分／DEV 清場；輸入改變清舊結果，Base64 僅接受四種 ASCII 空白且保留解碼首 BOM；孤立 UTF-16 surrogate 明確拒絕，與 .NET 預設替換有意不同。局部 vue-tsc、12 項合成函式斷言及獨立靜態複審通過；不推定異常 UTF-8 全部相容。
- [x] 55327 app-browser 合成測試（wrapper `a1b4a079`／DEV `9ac6f360`）：中文😀 的 UTF-8 Base64 往返、NBSP 拒絕並清舊輸出、首 BOM 字元碼點 `[65279,65]`、改原文清舊編碼、QA-B 清空四欄及關 DEV 顯示正式頁未啟用。未用真密碼；測試站已停止。正式 Function ACL 及正式啟用仍待核。

- [ ] Pull 最新 main 並閱讀 [SS512 規格](docs/modules/SYS/BASE64密碼編解譯_SS512.md)。公司端已核對 CSiMES／THEIL 同版單檔 Form／inline Designer，完成本機 UTF-8 Base64 Encode／Decode DEV；沒有 Service／Core／資料表，無正式 API／schema handoff。
- [ ] 確認正式 Function `PASSWORD ECODE BASE64` 的選單與 server-side Function ACL。工具本身可完全在瀏覽器執行；不送輸入到 API，不放 local/session storage，不記錄到 analytics、console 或 error log。
- [ ] Base64 可逆而不是密碼學保護。不得將 Base64 當成憑證儲存或傳輸保護；正式系統憑證使用 server-side secret management／適當密碼學機制。

## HOME 2026-12-03 SYS SS513 外部集成測試 handoff
- [x] 家用 DEV 修正與指定隔離驗證：wrapper `4b9f4f13`／DEV `0b01293f` 與 App 該頁身分接線；可見編輯／刪除目標快照重驗、非負安全整數、模擬快照與取消／卸載清理、Request 變更清舊結果及切身分清場，兩元件局部 vue-tsc 通過，release_audit 獨立靜態複審未見本輪阻擋。先前 app-browser `service_info` 逾時；其後 55329 輕量禁網合成 browser 測得編輯 1.5 拒絕、僅選中列可更新、單筆模擬後改 Request 清結果、刪除目標顯示與取消、切 QA-B 清場及關 DEV 提示。browser 未測複製、切列刪除取消、batch cancel、外部側欄及完整 App 接線；另以真 Vue script setup／記憶體 renderer、假 timer 跑 22 項合成程式測試，主代理已重跑通過，並非 DOM／實際鍵盤／App 登入測試；詳模組。頁內 inert 不涵蓋 App 側欄，側欄／Back／refresh 可能繞過草稿確認；正式 API、外部執行與 ACL 未接／未驗。不得執行 SQL 或外部系統測試。

- [ ] Pull 最新 main 並閱讀 [SS513 規格](docs/modules/SYS/外部集成測試_SS513.md)。公司端已核對 CSiMES／THEIL 同 SHA Form／Service／Core，完成只有記憶體假資料的 DEV。頁面沒有連外部 API、執行 SQL、呼叫 wsSYS／wsWIP／COM_ERP 或做 Lot Reverse。
- [ ] 依部署同版唯讀 catalog／既有 migration 核對 `tblSYSIntegratedTesting` 與 `LoadERPSetting` 實際設定 relation 的 schema、PK／UK／FK、index、trigger、欄型與 nullable/default；不要依 Core SQL 推 CREATE。公司桌機缺受保護 Oracle profile，沒有可信來源 DDL／metadata，未提供猜測 CREATE SQL。
- [ ] 舊 Core 以字串拼接查詢與 CRUD；`SelfTestDataInitial`／`SelfTestDataRecovery` 內容會由 server 分號拆句後執行。新 API 要參數化，執行端不得接收 browser SQL、任意 URL、SOAP body 或 MethodName；只允許 server 核准的測試模板與外部 host allowlist，提供 SS513 Function ACL、執行者、逐項結果、timeout、cancel、cleanup／undo 與稽核。真正外部測試須另定環境核准政策，勿從 DEV 模擬開放生產執行。
- [ ] 未實作正式 PostgreSQL schema／migration/API；公司端亦未執行 DB 或外部服務呼叫。

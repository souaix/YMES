# SSB01 測試項目主檔

## 2026-12-04 MESTEST 既有表 metadata 補查

- 唯讀查詢 MESTEST 可見範圍，已補 [TBLSYSTESTRECIPEBASIS](../../../database/reference/mestest_officepc_20261204_supplement/oracle_MESTEST_TBLSYSTESTRECIPEBASIS_metadata.json) 的欄位與長度語意、constraints、索引、trigger 狀態及來源字元集；沿用既有 table DDL，本次 TABLE DDL 標記 SKIPPED。未讀業務列、未執行 DDL／DML；部署版本一致性與其他行為、授權及交易契約仍待核。下方歷史缺件敘述記錄當時狀態。


## 目的與範圍

SSB01 管理 MES 測試參數定義，供來料測試、廠內測試與 EDC 製程使用。公司端交付包含 WinForms 行為核對、Vue 3 DEV 合成資料互動、規格和家用端 API／schema handoff；不連 YMES PostgreSQL、不實作正式 API、不執行 Oracle DDL。

功能清冊：`B_TEST RECIPE BASIS`／`frmTestRecipeBasis`／`SS_B_TESTRECIPEBASIS.DLL`／FunctionKey `SSB01`。

## 家用端資料庫建置（2026-12-03）

0163 已於遠端 YMES 建立空的 `tblsystestrecipebasis`，17 欄及 `(testrecipetype, testrecipeno)` 複合主鍵經 postverify；app 未授表權，四服務身分一致。上線前備份 `/opt/ymes/backups/ymes-before-ssb01-recipe-0163-MNciEIHH.dump` 的 SHA-256 為 `f5dc72db2f05696299d3609d9557680111c3bfff3023229781c43c4358bfd1e2`，已完整解碼但未還原演練。測試叢集 PG14 的原 guard、別名、預設 ACL 回滾、既有 OID 保留、預設值／NULL／複合鍵、postverify 與 fail-closed rollback 已驗證；僅替換測試副本三項叢集識別值，測試資料和憑證已清理。

這次只建立空表，未開正式 API、未授 app 權限，亦未實作 recipe 的 runtime 表／欄位、Raw Data DB、簽核或 callback。來源 trigger、額外索引、BYTE／CHAR、字元集與部署版本仍待公司端核實；不要重跑 0163。發行記錄見家用端 `.tools/ssb01-recipe-0163-release-review/README.md`。

## 家用端唯讀候選隔離 PostgreSQL 驗證（2026-12-03）

`PostgresTestRecipeBasisReadSource` 的來源 SHA-256 `57e6aaf3399997d41888db3e87a9de324b4d8ce6bf8f3f56b05540157644ab38` 已 source-link 至 [隔離測試](../../../tests/isolated/ssb01-read-pg/README.md)，在全新 loopback PG14 與合成資料完成 16 項測試：17 欄映射／nullable／數值／時間、四種狀態、雙鍵 C 排序、字面搜尋與 ASCII 大小寫、500／501 筆邊界、撤 SELECT 後 503。測試前檢查 live 叢集 ID、DB、port、data directory；完成後核身分與路徑，清除測試叢集、資料與一次性憑證。實際結果僅涵蓋 C locale，中文搜尋未驗；不代表正式資料庫、HTTP、授權或 app 權限已完成。on-disk hash 不能單獨證明 DLL 位元組來源。

此候選沒有預設註冊真 gate／source；現有 source 為全資料範圍，只有能授權完整結果的 gate 才可搭配。正式部分資料範圍須另行實作與驗證 server-derived scope，不能依靠客戶端參數。來源 trigger／版本與簽核、runtime schema 等未完成事項維持待辦。

## 原始碼核對

本機來源為 `D:\iMES` Industry Base：

- Form：`CSiMES/Industry_Base/MESWin_Industry_Base/SYS/SS_B_TestRecipeBasis/frmTestRecipeBasis.vb`
- Form／Designer：`.../frmTestRecipeBasisDef.vb`
- Service：`CSiMES/Industry_Base/MESws_Industry_Base/wsSYS/wsSYS_Base.cs`，`LoadTestRecipe`、`AddTestRecipe`、`EditTestRecipe`、`DelTestRecipe`、`ApproveTestRecipe`、`LoadTestRecipeTypeBasis`、`funPsno`
- Core：`CSiMES/Industry_Base/MEStc_Industry_Base/tcSYS/clsSYSMesParameter_Industry_Base.cs`，`ShowTestRecipe`、CRUD、`TestRecipeTypeBasis`、`SetTestRecipeIssueState`
- Core update：`CSiMES/Industry_Base/MEStc_B_Basis_UPD/clsB_Basis_UPD.cs`，`EditTestRecipe`／`SetTestRecipeIssueState`
- Consumers：Industry Base `tcOE/clsOE_Industry_Base.cs`、`tcINV/clsInventory_Industry_Base.cs`、`tcWIP/clsLot_Industry_Base.cs`

未取得桌機受保護 Oracle profile 的本次可用連線，因此沒有 live 查詢 MESTEST metadata。repo 既有 `database/reference/mestest_oe_wafer_test_recipe_source_ddl.sql` 是 MESTEST 邏輯 DDL 參考，`database/reference/mestest_oe_wafer_test_recipe_create.sql` 是 PostgreSQL CREATE-only 參考；兩者都不是本次 live schema 驗證，也不能證明部署端 trigger、完整索引、BYTE／CHAR 語意或版本相同。

## 畫面與互動

- 預設停在 Unfrozen；可切換 Unfrozen（0）、Pending（1）、Active（2）、Unused（-1）。Form 隱藏 grid 原生 IssueState context menu，改由主畫面狀態按鈕過濾。
- 查詢欄位為 TestRecipeType、TestRecipeNo；主 grid 顯示分類、PSNo、Type、No、名稱、DataType、SummaryTableName、建立／修改者與時間。TransferType、DefaultValue、DataStamp、IssueState 在來源 grid 隱藏。
- 新增、編輯、複製、刪除選取與多筆 Approve。編輯只允許 Unfrozen；編輯鎖定 TestRecipeClass、PSNo、TestRecipeType、TestRecipeNo，可改名稱、DataType、TransferType、DefaultValue、Description。
- 複製以來源資料預填 Add dialog；新資料以 Unfrozen 建立。TestRecipeType 從 Active recipe type lookup 提供建議；Core 對 class 1／2 加分類條件，但 class 3 未加分類條件，儲存時另以跨分類一致性檢查把關。PSNo 由 Active PS lookup 提供。廠內測試必須有 PSNo；來料測試、EDC 製程留白時使用 `N/A`。
- 刪除為逐筆處理：Unfrozen／Unused 硬刪；Active 呼叫狀態更新改為 Unused；Pending 不在 Form 的刪除允許集合。多筆處理遇失敗會停止，因此可能部分完成。
- Approve 僅對 Unfrozen 執行。Service 查 `IssueNo = "Test Recipe"`：未設定 Job 或沒有 Job detail 時直接核准為 Active；有簽核明細則啟動 Issue workflow 並轉 Pending，簽核完成轉 Active，退回轉回 Unfrozen。
- DEV 畫面在 [TestRecipeBasisDevPreview.vue](../../../web/src/components/TestRecipeBasisDevPreview.vue)，掛載 FunctionKey `B_TEST RECIPE BASIS`。以明確標記的假資料模擬搜尋、四種狀態、Add／Edit／Copy、欄位驗證、DataStamp 衝突、逐筆刪除、直接核准／Pending／workflow callback；不連 MES、Oracle、PostgreSQL 或 Issue Service。

## 欄位規則與來源邏輯

Recipe class：`1` 來料測試、`2` 廠內測試、`3` EDC 製程。TestRecipeType 大寫、英文字母開頭，只允許英文字母／數字／底線，最多 10 字元；同一 TestRecipeType 不可跨 TestRecipeClass。TestRecipeType lookup 的 Core query 只對 class 1／2 套分類條件，class 3 未套分類條件；儲存時仍以完整 recipe rows 檢查同 type 不可跨類別。TestRecipeNo 大寫、英文字母開頭，只允許英文字母／數字／底線。Type 與 No 以底線組合後長度不可超過 30（來源用途是資料庫動態欄位名稱限制）。名稱必填；Type／No／Name、DefaultValue、Description 需符合參考表欄位長度。

DataType：0 String、1 Numeric、2 DateTime。TransferType：0 Not Change、1 Upper Case、2 Lower Case。非空 DefaultValue 必須與 DataType 相符。新增成功狀態為 0。Edit 與 `SetTestRecipeIssueState` 的初始狀態寫入帶 DataStamp；update SQL 以舊 DataStamp 作條件並遞增。Issue Job 的 callback SQL 只改 IssueState，來源沒有增加 DataStamp／Reviser／ReviseDate。桌機 DEV 在編輯、直接核准及初始 Pending 寫入模擬 DataStamp；callback 僅切狀態，以保留來源行為。

特殊字元／欄名轉換依賴 SSB02 `TBLSYSFIELDCONVERTBASIS`：Core 查詢 `DocumentField = TestRecipeNo`，若有對應但狀態非 Active（2）即拒絕；若沒有對應，recipe number 含來源判定的特殊字元時拒絕。Form 最終亦要求英文、數字、底線格式。不要把轉換欄位直接當未驗證 SQL identifier。

## 資料表參考

來源 DDL 指向 `MESTEST.TBLSYSTESTRECIPEBASIS`，17 欄，複合 PK `(TestRecipeType, TestRecipeNo)`：

| 欄位 | 來源型別／規則 |
|---|---|
| TestRecipeType | VARCHAR2(20)，NOT NULL |
| TestRecipeNo | VARCHAR2(50)，NOT NULL |
| TestRecipeName | VARCHAR2(100)，NOT NULL |
| TestRecipeClass | NUMBER(1)，NOT NULL |
| PSNo | VARCHAR2(50)，NOT NULL |
| Description | VARCHAR2(255) |
| DefaultValue | VARCHAR2(255) |
| TransferType | NUMBER(1)，NOT NULL |
| DataType | NUMBER(1)，NOT NULL |
| SummaryTableName | VARCHAR2(30) |
| Creator／CreateDate | VARCHAR2(10)／DATE，NOT NULL |
| IssueState | NUMBER(1)，NOT NULL；使用 0、1、2、-1 |
| Reviser／ReviseDate | VARCHAR2(10)／DATE |
| ConversionField | VARCHAR2(50)，預設 `N/A`，NOT NULL |
| DataStamp | NUMBER(11)，預設 0 |

此表是定義表。Approve 另會建立或補齊 runtime 結果表／欄位，並非單純更新狀態：

- class 1（來料）與 class 2（廠內測試）使用 `TBLWIPTESTSUM_<TYPE>` 及 `TBLWIPTESTSUMLOG_<TYPE>`。Core 在兩表建立 datatype 對應的 TestRecipeNo／ConversionField 欄位，並把 SummaryTableName 回寫至主檔。
- class 3（EDC）使用 Raw Data DB 的 `TBLWIPEQPEDC_<TYPE>`，建立動態結果欄位；連線和 owner 來自受保護 Raw Data 設定。
- runtime table 的欄型別依 DataType 對應文字、數值或日期。Core 會用 schema metadata 判斷表／欄位是否存在，並動態組出 Create／Alter SQL。
- Active 轉 Unused 不會刪除歷史摘要資料或 runtime 欄位；硬刪除沒有在此 Service 中執行 consumer reference check。

## Consumer 與風險

- OE `clsOE_Industry_Base` 讀取 Active recipes，檢查 SummaryTableName、SSB02 ConversionField 對應及摘要表欄位是否存在。
- INV `clsInventory_Industry_Base` 讀取 class 1 的 Active recipes、PSNo、Type、ConversionField／DataType，再用 Type 決定摘要／log table。
- WIP `clsLot_Industry_Base` 使用測試項目／摘要欄位規則。SSB04 原始測試數據表單亦消費同一 recipe basis family，後續按清冊另行核對，不在此重做。
- Core 動態拼接 table／column identifiers。家用端不得接受前端任意 identifier 或 SQL；recipe type、field name 必須在 server-side 驗證、allowlist 和 catalog 檢查下使用。
- Pending 的 Service delete 分支沒有明確拒絕回應（Form 會跳過 Pending）；新 API 必須明確回 409／validation error，不能仿成成功但不做事。
- 多選 Delete／Approve 來源是逐筆呼叫，非整批交易，可能部分成功。正式 API 應回傳每筆結果、稽核 actor/time，並明定原子性或明確 partial result。Issue callback 的 SQL 僅更新 IssueState、沒有 DataStamp predicate，家用端需確認如何處理重複／過期 callback 及稽核。
- `SetTestRecipeIssueState` 會觸及 MES 與可能獨立的 Raw Data DB。schema 建立、主檔狀態更新、workflow 啟動若分屬不同交易，需設計可重試、補償和部分失敗記錄；不得在 Vue 或一般 CRUD 端點執行任意 DDL。

## 家用端 API／schema handoff

1. Pull 最新 main；先唯讀比對所有 YMES schema、migration、index、constraint、trigger、grant、同名／等價表及 writers。若 `tblsystestrecipebasis` 已存在則沿用；不能只看 migration 未出現就推定未建。
2. 將 Oracle DDL 參考與 `mestest_oe_wafer_test_recipe_create.sql` 對照 live schema，再決定遷移。核對 17 欄、長度／nullability、複合 PK、`ConversionField`／`DataStamp` defaults、IssueState 範圍、timestamp／numeric 映射、索引、trigger、部署版本；migration 使用 CREATE-only、可重跑前檢查與 down／rollback 說明。公司桌機沒有 live 驗證 trigger、BYTE／CHAR、完整 index 的資料。
3. API 建議：分頁／可篩狀態查詢；Create；Update（Composite key + expected DataStamp）；逐筆 Delete；Approve；Issue callback。欄位以 request DTO allowlist 管理，不接受 AdditionalXml、raw SQL、table／column name。每個狀態轉換做 server-side authorization、來源狀態驗證及 audit。
4. 由 server-side service 控管 summary table／column provisioning。僅允許符合 TestRecipeType／TestRecipeNo 規則且已註冊的 identifier；用 catalog 檢查現況，採交易／migration 或受控 schema provisioning 流程，記錄已建立表欄位及失敗補償。不要讓一般使用者的 Create/Edit API 直接跑任意 DDL。
5. 接上 SSB02 Active field-conversion lookup 與現有 Issue workflow。class 3 的 Raw Data DB 是另一個受保護資料來源；家用端確認可用性、交易邊界與部署設定，不把 credentials 帶入 Vue／repo。先處理 runtime schema 無法建立、跨 DB 部分成功、workflow callback 重送／重複核准。
6. Hard delete 前查明 INV／OE／WIP／SSB04 和歷史測試資料依賴；提供可追蹤結果及必要的保留／停用政策。確認 DataStamp 零筆更新能回報 conflict。

## 檢閱界線

本次為靜態來源核對與 DEV 假資料 implementation；未執行 build、test 或 browser，未查 live Oracle／PostgreSQL，未修改正式 API、schema 或 migration，未部署。

## 家用端 DEV 預覽候選（2026-12-03）

### 家用端唯讀 API 候選

`GET /api/system/test-recipe-basis` 候選固定讀取 0163 的 17 欄，以狀態及 Type／No 字面查詢、型別化參數、C 排序並限制最多 500 筆；超過上限回 413，不回傳部分資料。gate 和 source 均未在正式 DI 註冊，缺任一回 503；actor 取登入 principal，權限拒絕回 403。布林 gate 只有在授權完整資料範圍時才能配合未過濾 source；若僅部分資料可讀，需由可信 server-side 權限範圍及 source 實際篩選，不能信任 client 指定。正式 Function／資料範圍、資料庫角色及查詢契約尚未完成。

真 controller／合成身分、gate 和 source 的本機 loopback HTTP／handler／SQL-command 測試 19 項通過，範圍及指令見 `tests/isolated/ssb01-read-http/README.md`。隔離 app-browser `127.0.0.1:5311` 實測 gate 缺省回 503、拒絕回 403、允許回 200，顯示 QA-TYPE/QA-ITEM 的 17 欄合成資料；這是假 gate／source，沒有連正式 DB 或正式 API。該次 HTTP／browser 隔離測試未連 PostgreSQL、正式 cookie／ACL 或部署；後續真 PostgreSQL 合成測試另見前述紀錄，現有 DEV 畫面未接線。此候選沒有寫入、動態 DDL 或 workflow 行為，搜尋與排序仍須核來源語意。

家用端修正勾選單筆時以所勾選資料作編輯目標，編輯／複製檢查來源快照；刪除／核准確認重驗所選資料及核准路徑，彈窗開啟時背景不可互動。新增或複製 Apply 後切為同筆編輯，避免重複新增；切換使用者或離開 DEV 同步清除視窗、草稿與選取並重置合成資料；查詢條件變更時清除選取並停用舊結果操作，點選列與勾選單筆保持一致。元件自身仍以 build DEV 與預覽旗標雙重限定，沒有接 API 或資料庫。

元件局部 `vue-tsc --noEmit` 通過，候選 SHA-256 `9a5ba6cb1ee50dfa8e232819b06f981ea60207b715db8a93486be11e721028c4`。`127.0.0.1:5293` 為禁網合成資料的隔離 app-browser 測試站：最終版先選 FT_ELEC、輸入 MOISTURE 後選取歸零且列勾選停用、顯示重查提示；查詢後顯示 1 筆，選取編輯為 MTL_INCOMING/MOISTURE。

較早候選 `f42010a31f1e5cf142712eb414c268e7253b5fcb0fa08595979bece99e96ce2f` 實測：雙選後取消第二筆、Edit 顯示第一筆 FT_ELEC/LEAKAGE；切身分重置；Copy QA001 後 Apply 轉 Edit、Confirm 後清單只有一筆；Approve 確認列 FT_ELEC/QA001 後取消；查詢 MOISTURE 清選取；切 DEV 關後顯示預覽限制。這些較早版操作尚未全部重測於最終版。其他分支與正式 API、資料庫、workflow 均未驗證或完成。

補測 SSB01 DEV 元件 SHA-256 `0241b0106b9d5f70a8ecfb6188bac0b38b12c7ab993e24701ce1bf7652937203`：有簽核明細時送 Pending 不再提前填入摘要表名，依來源 workflow 模擬僅切狀態；callback 轉 Active 後仍保持原摘要表名。隔離 app-browser 實測 MOISTURE 送 Pending 及 callback 後摘要名均空；重置後直接核准 Active 顯示 `TBLWIPTESTSUM_MTL_INCOMING`，刪除轉 Unused 可見。FT_ELEC 複製 QA_COPY、Apply 鎖鍵並新增 Unfrozen，確認硬刪後消失；新增視窗切離 DEV 後關閉並顯示不可用提示。元件局部 vue-tsc 通過；全部為禁網合成資料，未驗正式 DB／API／簽核。

剩餘多選遇錯部分完成、Unused 硬刪、Job 無明細、callback 退回、其餘欄位邊界和錯誤分支需進一步操作驗證。正式 runtime 表配置與 workflow callback 仍待實作及來源確認。

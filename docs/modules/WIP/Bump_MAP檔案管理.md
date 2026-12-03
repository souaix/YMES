# WPP06 Bump MAP 檔案管理

## 真 MVC 雙 gate 唯讀候選（2026-12-03）

- `src/YMes.Api/Wip/BumpMap/` 的 controller、固定查詢與 Npgsql 來源，分別提供候選 `GET /api/wip/bump-map-files/state` 與 `/history`；固定五個 Grid 欄位、不回 FilePath，參數化字面 WaferLot prefix 或完整且最多 31 日時間區間、分頁與唯讀交易。時間要求無時區且為整秒、含起迄；PG 次秒、來源時間與 JSON 契約仍須核對。
- State 與 History 使用獨立 permission gate；單邊授權不開啟另一邊。缺身分回 401、缺該 gate 或 source 回 503、gate 拒絕回 403。未修改 Program、註冊正式 gate／source、授權或部署；Bool gate 不具逐列 scope，正式整合須確認兩者各自的功能與資料範圍，或在 SQL 強制可信 scope。
- 既有 `MapControllers` 在部署含 controller 的組件時會自動發現新路由；repo 搜尋未見同名 Bump MAP File controller，已登入且缺相應 gate／source 回 503。部署前仍須核全部消費者及正式契約；此 DEV 頁尚未接線。
- 真 MVC／專屬 PG14 合成資料通過 31 項，包括雙 gate 各自缺失／拒絕、雙表分別撤測試角色 SELECT、來源欄位與排序、日期端點／次秒、字面 prefix、分頁、無寫路由與 source 預先取消；15583 叢集核身分後已清理。fixture 手工建立且省略部分來源 byte CHECK；假身分／gate 與 source-link 不代表正式授權、完整 schema 或 DLL byte。
- 0145 建表時兩表 `ymes_app` 無表權限；**本次未重新查驗目前正式權限**，也未授權。不同 locale／Oracle BYTE、實際時間精度、跨頁併發、查詢執行中取消、效能及正式 Cookie／Function／資料 ACL 均未驗。Template、File Service、上傳／下載／報廢與跨系統交易不屬本切片。

## 2026-12-03 隔離 PostgreSQL 來源候選

- `tests/isolated/wpp06-bumpmap-read/PostgresSource.cs` 加入未接正式路由的唯讀交易與五欄映射；舊 handler／command 46 項合成檢查重跑通過。另 `tests/isolated/wpp06-bumpmap-read-pg` 在全新本機 PostgreSQL 14.25／C locale、手工對照 0145 的兩張合成表，以真 Npgsql 查詢通過 13 項：State／History 排序、資料型別、字面 `%_`／Unicode、日期端點與小數秒、分頁、取消及測試角色撤 SELECT 後 fail closed。測試 role／gate 均為假，未使用正式 DB、憑證或權限。
- QA 叢集 ID `7714859351597149320` 核身分、data directory、port／database 與路徑後停止，資料與一次性憑證已清，15575 無 listener。未驗真 HTTP／Function 或資料範圍 ACL、不同 collation、timeout、跨頁併發及效能；日期秒精度與原生相容性仍需確認。來源表已由 0145 建立，不授予 app 任何權限；Upload／Scrap／Download 與 File Service 不在本候選範圍。

## 家用端唯讀查詢隔離候選（2026-12-02）

`tests/isolated/wpp06-bumpmap-read/` 提供未接線的 State／History 查詢 handler、固定五欄 Npgsql command、fake ACL 與記憶體合成測試。兩張表的可信來源 DDL／metadata 與 0145 正式建表紀錄見 [WPP07 模組](Bump_MAP疊圖作業.md)；0145 建表時 app 沒有表權限，此次沒有讀或更動正式資料庫。候選要求非空字面 WaferLot prefix 或完整時間範圍、分頁與 5 秒命令 timeout；時間採秒精度及含起訖，PG 小數秒差異、非 ASCII collation、跨頁一致與效能仍須釐清。

先前該輪只驗合成 handler 與 Npgsql 命令參數；後續隔離 PG 測試見上節。真 HTTP／授權或正式 API 尚未驗，未接 File Service、上傳、報廢或下載。正式 Function／資料範圍 ACL、source 同步、最小 SELECT 和隔離 HTTP 驗證仍未完成；詳細測試與限制見候選 README。

獨立複審後，候選對空 prefix 與字面 prefix 兩邊均明確指定 PostgreSQL `COLLATE "C"`，並在 handler 對 NUL 與未配對 UTF-16 surrogate 回 400；合法補充字元保留。重跑 46 項 handler／command 合成檢查通過；後續 C locale 合成 PG 測試見上節，不能推論所有 collation 或正式資料。

## 來源與入口

- FunctionKey `WPP06`，清冊功能 `P_BUMPMAP FILE MANAGEMENT`，Form `frmBumpMAPFileManage`，分類「芯片測試生產管理」。
- 主 Form／內嵌 Designer：`D:\TP-iMes\iMES_THEIL_TP\IC_CP_PKG\MESWin_IC_CP_PKG\WIP\WP_P_BumpMAPFileManage\frmBumpMAPFileManage.vb`。更新檔視窗及內嵌 Designer：同目錄 `frmFilerSelect_BumpMAP.vb`。專案只編譯這兩個 Form，沒有獨立 `.Designer.vb`。
- 檔案解析 Service library：`iMES_Service\iMESWaferMAPLib\iMESWaferMAPLib\clsMergeMAPHandler.vb`。Web Service：`wsIC_CP_PKG\wsWIP\wsWIP.cs` 的 `LoadBumpMAPFileState`／`LoadBumpMAPFileLog`／`UpdBumpMAPFileState`／`UpdBumpMAPFileLog`／`ScrapBumpMAPFile`；模板另用 `wsSYS.LoadMAPTemplate`／`LoadMAPTemplateDetail`。Core：`MEStc_IC_CP_PKG\tcWIP\clsLot.cs` 與 `tcSYS\clsSYSEng.cs`。
- Vue DEV fallback：`/YMES/WIP/BumpMapFileManage`。DEV 只用本地 fixtures，不讀取本機檔案、不連檔案服務或 legacy Web Service。

## 主畫面與查詢

- Form Load 讀取 File Service／Bump MAP 路徑系統參數並檢查必要設定，再初始化兩個 Grid 與日期。來源未在 Form Load 自動 Query。
- Query 必須勾選 `WaferLot` 或 `UploadTime` 至少一項；可同時勾選。勾 Lot 時以輸入字串作 prefix；勾時間時查 `UploadDate` 起訖，結束日期若只含日期則 Core 擴為當日 `23:59:59`。`LoadBumpMAPFileState` 成功後才呼叫 `LoadBumpMAPFileLog`；第一個失敗即停止第二個查詢。
- Lot checkbox 勾選但輸入為空時，Form 仍讓 Query 通過，只是不送 `WaferLot` 參數；單勾空 Lot 可能形成無 Lot 限制查詢。DEV 保留此行為並提示範圍；正式 API 應拒絕空 prefix，避免無界讀取。
- 目前檔案及歷程都以可編輯 `Select` checkbox 多選。兩個 Grid 可見欄位相同：`WaferLot`、`WaferIDCP`、`FileName`、`UploadUserNo`、`UploadDate`；`BumpCode`、`OrgFileName`、`FilePath`、`FileLength` 等其餘欄位隱藏。
- Core 的 State 與 Log 查詢欄位為 `WaferLot`、`WaferId`、`BumpCode`、`FileName`、`UploadUserNo`、`UploadDate`、`FilePath`、`OrgFileName`、`FileLength`。Form 將 `WaferId` 改名 `WaferIDCP`，並在兩個結果集加 `Select`。

## Update File

- 主畫面的 `Update File` 開啟 `frmFilerSelect_BumpMAP`。按 `Get` 以 MAPType=1 查 `LoadMAPTemplate`，選取後另查該 `MAPTemplateNo` 的 detail；沒有 template 或 detail 時不接受檔案。
- OpenFileDialog 限 `.txt`、允許多選。來源按 template 的 ASCII／Unicode／UTF32／UTF7／UTF8 encoding 讀檔，`clsMergeMAPHandler.RenderTextWaferMAP` 依 `MAPPrefixText`、header split symbol、Lot／Wafer／Notch／X/Y 欄名、die text length 及符號設定解析 header 與 map rows；缺必要 header、WaferID 非數字或 X/Y 尺寸不合會失敗。
- 檔名依 `[WaferLot][BumpCode]-[WaferId].txt` 類格式拆解，部分欄位取自 template 解析的 header；產生 `WaferLot`、`WaferIDCP`、`BumpCode`、原始／正規化檔名、file date、length 及來源路徑。待上傳 Grid 可見 Lot、WaferID、FileName、FileDate，其餘欄位隱藏；同一 Lot／Wafer／檔名會跳過重複列。
- Confirm 逐筆以 File Service 上傳。若目前 state 檔存在，先備份舊檔到 backup，依同名備份的最大 `_NNNN` 續號，移動既有歷程記錄的 FileName／FilePath；再替換 state 檔、以 Lot+Wafer 更新 State，並新增一筆 History。各檔各自 catch error、更新 progress 與結果文字，並非整批原子操作。

## Scrap 與 Download

- `Scrap File` 對勾選的目前檔案逐筆處理：下載至暫存、備份至 backup（同名則遞增 `_NNNN`），更新歷程 FileName／FilePath，刪除 state path 遠端檔案，再刪除 State row。來源沒有 Scrap 確認視窗。
- `Download File`／`Download History` 只處理各自 Grid 已勾選的列，先選本機資料夾、確認遠端檔案存在；若目的地有同名檔，詢問是否覆寫。沒有勾選列或檔案不存在時停止／顯示錯誤。
- 上傳、Scrap、歷程記錄更新、State insert/delete 和 FTP 動作由 UI 依序執行，沒有跨 File Service／資料庫的分散式交易。某步失敗可能留下檔案與資料列不同步；家用端 API 需要有逐檔結果、冪等／對帳及人工復原路徑。

## Service／Core 表與缺項

- `clsLot.LoadBumpMAPFileState`／`LoadBumpMAPFileLog` 直接讀 `tbl_PWIPBumpMAPFileState`／`tbl_PWIPBumpMAPFileLog`；`UpdBumpMAPFileState` 以 Lot+Wafer 刪除舊 State 再新增，`AddBumpMAPFileLog` 追加歷程，`UpdBumpMAPFileLog` 依 Lot+Wafer+FileName+舊 FilePath 更新檔名及路徑，`ScrapBumpMAPFile` 刪除 State。查詢／更新 SQL 為 Core 拼接字串，家用端不可照搬未參數化做法。
- Template Core 讀 `tbl_BSYSMAPTemplateBasis`（MAPType=1）及 `tbl_BSYSMAPTemplateDetail`。File Service 連線設定、正式路徑與 backup path 由既有系統參數供給；不得傳給瀏覽器，也不得由使用者輸入任意 server path。
- 2026-12-01 以 Windows PowerShell 5.1＋ODP.NET 從 Oracle MESTEST 唯讀取得四張來源表 DDL／metadata：`TBL_PWIPBUMPMAPFILESTATE`、`TBL_PWIPBUMPMAPFILELOG`、`TBL_BSYSMAPTEMPLATEBASIS`、`TBL_BSYSMAPTEMPLATEDETAIL`。PostgreSQL CREATE-only 在 `database/reference/mestest_wip_wpp07_bump_map_create.sql`，完整原始 DDL／metadata 在同目錄的 `mestest_wip_wpp07_bump_map_source_ddl.sql`／`mestest_wip_wpp07_bump_map_metadata.txt`。四表只有 PK unique index，未見 FK／trigger。家用端重查目前 live schema／migration 後再處理缺表，不盲目執行 reference。
- 家用端比對四張表的 live schema／migration 及既有查找服務後再規劃 API。服務端從受保護設定取得 file root／憑證，驗證 template 與每份檔案的 MAP 結構、路徑、大小、命名和授權；不可讓 browser 任選遠端路徑。明確規範逐檔成功／失敗、檔案搬移／DB State／Log 原子性、重送防重及 timeout reconciliation。

## DEV 頁面

- fallback `/YMES/WIP/BumpMapFileManage` 提供 Lot／UploadTime 查詢條件、state/history checkbox Grid、MAPType 1 假 template 選取、假 `.txt` file chooser、解析成功／錯誤、逐檔上傳結果、舊檔備份續號、Scrap、state/history 下載目的地及本頁操作紀錄。
- 假 fixture 皆為 `DEV-` 資料。所有 Query、template lookup、Upload、Scrap、Download 僅改 Vue 頁面記憶體狀態；不呼叫 Oracle、legacy `wsWIP`／`wsSYS`、FTP/SFTP、磁碟檔案、MES Core、正式 API 或 PostgreSQL。逾時／檔案與 state 不一致場景只作 DEV 手動對帳示意。
- 未執行 build、test 或 browser。

## 家用端唯讀 schema／API 核對（2026-11-22）

- 經 PPK SSH 隧道只查遠端 YMES catalog：`TBL_PWIPBumpMAPFileState`、`TBL_PWIPBumpMAPFileLog`、`TBL_BSYSMAPTEMPLATEBASIS`、`TBL_BSYSMAPTEMPLATEDETAIL` 均不存在；repo 中未找到這四表的 DDL 或正式 File Service API。未讀業務資料、未執行 DDL／DML。
- 仍需公司端提供同版 Oracle DDL／metadata 並確認正式 File Service 介面後，才能設計 schema 與逐檔交易 API；不可由 DEV fixture 或 WinForms INSERT 欄位推測正式表結構。

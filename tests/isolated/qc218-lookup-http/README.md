# QC218 三項唯讀 lookup：隔離 MVC 測試

本測試直接編入工作樹的 `Qc218Lookup.cs`、`Qc218LookupController.cs`，在 loopback Kestrel 以合成認證、fake full-only gate／source 檢查真 MVC action；不讀正式資料、憑證或資料庫。`dotnet run --project tests/isolated/qc218-lookup-http/Qc218LookupHttp.csproj` 執行。2026-12-03 共 54 項通過；NuGet 漏洞資料服務無法連線時出現 NU1900，並非宣稱已完成漏洞檢查。source-link 與磁碟 SHA 不證明編譯 DLL 的 provenance。

測試三路匿名、已認證缺 NameIdentifier、缺 gate、gate 拒絕或失敗時皆不解析 source factory；缺 source 時解析得到 null 且不讀取。另驗證 gate/source factory 例外回 503，以及兩個合成 actor 和偽造 actor/scope、參數與 null、NUL／surrogate、500／501、寫入路由不存在、SQL 固定文字與型別參數、取消與來源異常。假 header 認證不是正式登入或授權，client 的假 scope 不會改變由 gate 判定的授權。完整 Full 僅代表 gate 聲稱 actor 可以讀該 lookup 的全範圍；它不是部分資料範圍規則，production 註冊前須有可驗證的 Function 與全資料授權，若只能授部分資料則須另外實作 server-derived row scope 並覆蓋測試。

查詢僅提供已核准計數項目、已核准原因與已核准目前版本產品；超過 500 筆時 413 且不傳部分資料。搜尋採固定 SQL 的字面包含比對，`%`、`_` 不作萬用字元；排序以 C collation 的 PK 欄位穩定排序，但 `upper()` 的語言／Unicode 行為仍取決於資料庫，未承諾跨資料庫完全等價。原因 lookup 無縮小條件，超限需由正式契約決定分頁，不能視為空結果。產品按 `(productno, productversion)` 排序，不合併同一產品多個目前版本；若來源有矛盾資料仍需正式寫入方處理。

現有產品選擇器的 Vue key 與 radio 值都只有 `productNo`，並未使用候選回傳的 `productVersion`；若同一 productNo 有多筆核准中且目前版本，會有重複 key 且無法區分版本。未證實正式資料是否存在此情況；在正式接線前必須核實來源唯一性或改寫選擇與歧義拒絕邏輯，不能把目前候選或合成 PG 測試當成該 UI 風險已解決。

這三個 endpoint 以 `[Authorize]` 保護，僅從 `NameIdentifier` 取 actor；真 gate/source 均未註冊（controller 仍可能由 MVC 掃描，依賴缺失時 fail closed 為 503）。未接正式資料庫、未授權或部署。`/api/qc/item-product-reasons` 本體與 mapping 寫入／匯入均尚未提供；既有頁面項目查到後會要求 mapping API，單有 lookup 不代表頁面可用。QC112 原版本對 `tblprdproductbasis.curversion` 使用 PostgreSQL boolean，但 Oracle／PG reference、其他 repository 及 2026-11-20 的既存 catalog 快照（`D:\YMes\.tools\et101-fresh-metadata-root-20261120.json`）均支持 numeric(1,0)；本候選採 numeric。該快照不是本輪 live catalog，不保證之後未變，正式上線前仍須確認。來源 BYTE／CHAR、正式 ACL 與時間／排序語意也仍待核對。

2026-12-03 另由獨立代理只讀查正式 catalog metadata，回報產品 `curversion` 與 `issuestate` 均為 `numeric(1,0)`、app 有表級 SELECT、PK 為 `(productno, productversion)`；未讀業務列或修改遠端。此為當時結構快照，不等於候選已連線或資料權限已驗證。QC112 原版本的 boolean 寫法與快照矛盾；本地另有修正候選，尚未部署，非本切片修改範圍。

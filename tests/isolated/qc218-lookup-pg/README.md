# QC218 lookup 隔離 PostgreSQL 測試

此測試 source-link `src/YMes.Api/Qc/Qc218Lookup.cs` 的真 Npgsql lookup adapter，連線到一次性本機 PostgreSQL 14、合成表／角色與合成資料。Handler 使用假 full gate，不啟動 HTTP、不測正式身分或授權，也不使用產品原因 mapping 表。

2026-12-03 新建專用 cluster，固定 `127.0.0.1:15584`、database `qc218_lookup_qa`、data directory `D:/YMes/.tools/pg14-local-qa-20261202/qc218-lookup-qa/data`。在 DDL／DML 前核 loopback、port、database、data directory、live system identifier 與一次性 ID 檔相同且不等於已知正式 ID。測試用合成 reader 透過 connection role option 使用，僅對三張合成表授予 SELECT；未聲稱該角色在整個資料庫沒有其他寫入權限。執行後另核 live 身分和實際路徑／reparse、停止叢集，15584 無 listener，合成資料及一次性憑證已移除。

從 repository root 執行，先自行建立並確認上述專用隔離 cluster 與一次性 `pgpass.txt`、`cluster-id.txt`；程式不自動建立或清理叢集，也不應對現有或正式叢集執行。若來源檔 SHA 與下列值不符，測試拒絕執行。

```powershell
dotnet build tests/isolated/qc218-lookup-pg/Qc218LookupPg.csproj
dotnet tests/isolated/qc218-lookup-pg/bin/Debug/net9.0/Qc218LookupPg.dll
```

最終版本 29 項通過：三 lookup 核已核准狀態及產品目前版本；Item 的 NULL、numeric 和 timestamp；Reason 的 numeric／NULL；Product 同產品有兩個目前版本時保留並按複合鍵排序；Item／Product 逐一驗證 `%`、`_`、單引號為字面及 ASCII 大小寫搜尋；三種各驗 500 筆成功、501 筆拒絕且不回部分結果，以及撤 SELECT 後 handler 回 503。排序測試只涵蓋合成 ASCII 與 C locale，未測正式 collation／中文或其他 Unicode 規則。

建表欄型採曾保存的 PostgreSQL catalog 型別及來源資訊建置最小 fixture：例如 Product `curversion` 為 numeric(1,0)。這不是完整正式 schema、Oracle BYTE／CHAR 相容、正式 DB ACL、正式 HTTP 或實際資料驗收。Source-link 與磁碟 SHA guard 不能證明編譯 DLL 的逐位元來源。build 成功、0 errors；環境無法取得 NuGet 漏洞索引而出現 NU1900，不能因此宣稱套件漏洞掃描通過。

本次工作樹位元組 SHA-256：

- `src/YMes.Api/Qc/Qc218Lookup.cs`：`b3f2391dceee9321f4c86f2575d3ac68a660654c955ae858e425b3357301b54b`
- `Program.cs`：`32fb1fe0f46bb87edcbd33e4c84f8939bf994dbb7c24b19eefe09210d85463f3`
- `Qc218LookupPg.csproj`：`d8682cfd9eddc42752c140d8b53e9ac9291687ce0cccba70c1d637411e79795d`

非 SQL 檔案未固定 checkout 換行，不同 Git 設定可能改變工作樹位元組 SHA。測試的 source hash guard 不會自動綁定或證明已編譯的 DLL。

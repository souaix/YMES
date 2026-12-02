# ML101 物料供應商名稱隔離測試

此專案以 project reference 編譯目前工作樹的真 YMES API，並以真 `MaterialFeaturesController`、真 PostgreSQL repository、本機合成資料及假認證建立 loopback HTTP host。不是完整正式網站或正式授權測試；QA host 僅允許 GET 是測試中介軟體的限制，不能推定正式 API 寫入政策。工作樹可能有其他未完成變更，build 產物不可直接視為發行版本。

2026-12-03 的 repository 檔案 SHA-256 是 `0649d7eb472e50ddc359e4d91f7672b71ead684eb2a7ac084eb2603136a52c23`；程式檢查磁碟上這份檔案的 hash，這不是已編譯 DLL 來源的獨立證明。

本機 PostgreSQL 14 的一次性合成測試通過 10 項：匿名 401、物料與設備相同編號取物料名稱、回傳欄位、設備獨有及均無匹配的空名稱、既有大小寫不唯一兩筆結果、空對應、找不到物料、合成物料供應商表暫時改名後的 fallback、QA host 非 GET 拒絕。app-browser 也查詢 QA-MAT 和 QA-EMPTY，結果與上述名稱及空清單一致。測試後 host 停止，叢集身分及目錄核實後停止並清除測試資料與一次性憑證；不涉及正式資料。

測試會在指定的空白合成叢集建立 `YMES` schema、角色、資料表與資料，並暫時重命名合成表後改回；錯誤中止可能留下測試物件。程式在建表前核對 loopback、port 15557、資料庫 `ml101_vendor_qa`、固定測試資料目錄、cluster ID，拒絕已知正式 cluster ID。不能使用正式叢集或憑證。建立、確認身分及清理叢集應由操作者獨立處理，此 repo 不包含自動啟停或刪除腳本。

由 repo 根目錄編譯後執行，需事先提供符合程式固定路徑的隔離叢集、一次性 `cluster-id.txt` 與 `pgpass.txt`：

```powershell
dotnet restore tests/isolated/ml101-vendor-directory-pg/Ml101VendorDirectoryPg.csproj
dotnet build tests/isolated/ml101-vendor-directory-pg/Ml101VendorDirectoryPg.csproj --no-restore -m:1
dotnet tests/isolated/ml101-vendor-directory-pg/bin/Debug/net9.0/Ml101VendorDirectoryPg.dll
```

通過後 host 在 `http://127.0.0.1:53629/` 等待瀏覽器，Ctrl+C 停止。大小寫不同的供應商編號因既有 `lower()` 可能展開成多筆，測試如實保留此現象；原生語意仍待公司端確認。

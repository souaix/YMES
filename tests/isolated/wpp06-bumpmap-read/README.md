# WPP06 Bump MAP 查詢隔離候選

此目錄包含未接線的 handler、Npgsql command 和合成測試；不註冊正式 route、不啟動 HTTP listener、不連接 PostgreSQL、檔案服務或任何網路。本機未找到可用獨立 PostgreSQL／Docker，測試資料與 ACL 均為記憶體假物件。假 ACL 僅允許 `SYNTHETIC` actor，拒絕其他使用者／拒絕中的種類；查詢前檢查授權，錯誤 fail-closed。actor 由測試直接傳入，並非真實 cookie、session 或 Function entitlement。401／403／503 只是在 handler 模型中的候選狀態碼，不是已驗收的 HTTP response。

來源與結構依據：[WPP06 模組](../../../docs/modules/WIP/Bump_MAP檔案管理.md)、[WPP07 模組](../../../docs/modules/WIP/Bump_MAP疊圖作業.md)、`database/reference/mestest_wip_wpp07_bump_map_source_ddl.sql`、`_metadata.txt`、`_create.sql`。0145 上線後記錄 8 張共用表已建立、`ymes_app` 當時無表權限；本候選未重新查或變更正式資料。State 主鍵 `(waferlot,waferid)`；History 主鍵 `(waferlot,waferid,uploaddate)`。需重新確認正式 catalog、資料來源同步、最小 SELECT 與 WPP06 Function／資料範圍授權後才可另行設計正式接線；不能把 fake ACL 當正式規則。

候選契約：State 與 History 分開查；至少輸入非空且非空白的 WaferLot literal prefix 或完整的起訖時間，可兩者並用；時間使用 `timestamp without time zone`／`DateTimeKind.Unspecified`、秒精度、起訖均包含，跨度上限 31 天；page 1–100000、pageSize 1–100。這些頁數與範圍上限是候選設計，不是已核實的原生限制。來源當結束值僅有日期時使用當日 23:59:59；候選比較 `<= 23:59:59`，會排除 PG 內同一秒的小數部分。Oracle DATE 通常以秒記錄，但本次沒有核實所有 PG 列或寫入者；正式契約須決定時間精度、時區及既有小數秒資料處理，不能宣稱與來源全部等價。

固定 SELECT 五個 Grid 欄位 `waferlot,waferid,filename,uploaduserno,uploaddate`，不取 `filepath` 或憑證；State 排序 `(waferlot COLLATE "C",waferid)`、History 多加 `uploaddate`。查詢在空 prefix 判斷及 `left(waferlot,char_length(@prefix))` 字面比較的雙方都明確指定 `COLLATE "C"`；設計目標是精確大小寫，`%`／`_`／反斜線不是 wildcard；真實 PostgreSQL 語意仍待隔離整合驗證。輸入 NUL 或未配對 UTF-16 surrogate 時拒絕，合法補充字元保留；其他值以 typed Npgsql parameters 綁定。closed enum 固定選擇兩張表，CommandTimeout 為 5 秒。這些過濾與排序是候選，不宣稱完全復刻 Oracle collation 或原生 Service。結果每頁數量有限、允許取消；並不能保證掃描行數或 CPU／I/O 硬上限，offset 在資料變動時也不保證跨頁快照。

合成測試僅檢查 handler／fake ACL／in-memory source、Npgsql command text 與參數物件，以及 ASCII 等簡單排序；不執行 SQL，不證明 PostgreSQL 解析、型別讀取、BYTE constraints、非 ASCII collation、真 HTTP／middleware／身份／ACL、效能或真實時間資料。正式發行前須在可丟棄隔離 PG 以 0145 結構、合成資料及受控角色做整合測試，覆蓋長度、字元、NULL、時間、排序、跨頁、取消、timeout 及清理，再做真 HTTP／授權測試。Upload／Scrap／Download、File Service 及正式部署皆不在此候選範圍。

在 repository 根目錄以本機已快取 Npgsql 9.0.3／.NET 9 離線執行：

```powershell
New-Item -ItemType Directory -Force tests/isolated/wpp06-bumpmap-read/empty-feed | Out-Null
dotnet restore tests/isolated/wpp06-bumpmap-read/Wpp06BumpMapRead.csproj --source tests/isolated/wpp06-bumpmap-read/empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/wpp06-bumpmap-read/Wpp06BumpMapRead.csproj
```

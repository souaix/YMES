# ES108 設備能力對應唯讀 API 候選

```powershell
dotnet run --project tests/isolated/es108-capability-mapping-read-http/Es108CapabilityMappingReadHttp.csproj --no-restore
```

真 MVC／loopback、合成登入與記憶體 source 共 38 項：左設備精確篩選、CapItem 僅限左側、右側完整設備條件分頁、原始空白／大小寫／特殊字、複合排序、nullable、參數白名單、source 異常與匿名拒絕。SQL 文字形狀檢查沒有執行 PostgreSQL；不得將合成結果解讀為資料庫測試。

獨立複審重編 38 項及完整 API build 通過。app-browser 合成站核左篩保留 ` T/% `、` A/%a `、ONE；右側仍回 ONE／TWO 與空白 CapValue，size=1 分兩頁且 hasMore 依序為 true／false。五項缺失／重複／明細帶左篩／未知條件回 400 且 source 呼叫 +0，匿名兩路回 401／+0。

路由為 `GET /api/ems/equipment-capability-mapping` 及 `GET /api/ems/equipment-capability-mapping/details?equipmentNo=...`。已選 CapItem 只篩設備；明細不得傳入 CapItem，須依 hasMore 讀取各頁才能得到整組。鍵精確保留，包括全空格原鍵；空字串、NUL、無效 Unicode 與超出來源 BYTE 長度拒絕。頁碼上限 10000、每頁上限 100，跨請求 OFFSET 分頁無一致快照。

source 未註冊、表未建立、正式頁未接線，未連 PostgreSQL 或部署。目標來源版、功能及資料範圍授權、表結構／DATE 型別／collation／權限、實際 SQL 及 JOIN 仍須隔離驗證。僅唯讀，不包含整組替換、啟停或刪除。

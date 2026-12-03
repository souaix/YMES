# SS509 公告消費端隔離候選

這是 **tests 目錄中的候選**，沒有修改 `src/YMes.Api/Program.cs`、沒有加入正式 App，沒有註冊真實授權、時鐘或資料來源。測試用 loopback 真 ASP.NET Core MVC、假認證、假 Full-only gate、假時鐘與記憶體 source；沒有 SQL、資料庫、真 Cookie 或正式資料。

```powershell
dotnet run --project tests/isolated/ss509-current-http/Ss509CurrentHttp.csproj -p:NuGetAudit=false
```

2026-12-03 最終版 29 項通過。涵蓋匿名、缺／空 actor、缺或拒絕 gate、各 provider 缺失／例外、先授權再解析 source、由 principal 取 actor 而不採 client actor／時間、每次只讀一次 clock、no-store、狀態／日期範圍與兩個含等號邊界、NULL、同起始時間不去重、空結果、500／501、provider 違約時不輸出資料、無寫入 route、取消傳遞。來源是合成資料，測試的 fake source 模擬了先篩 eligible rows 再取最多 501 筆；它不能證明未來真 provider 的資料權限、過濾或分頁實作。

候選 source contract 必須在 server 授權完整資料範圍後，以同一個服務端時間先篩 `IssueState=2 AND StartDate<=now AND EndDate>=now`、排除任一時間 NULL，再最多取 501 筆；handler 再驗結果符合條件，違反即 503，不回部分資料，超過 500 則 413。輸出只含標題、內容、起迄；依 StartDate 排序，**同時間列順序未定**。由於來源型別、長度、鍵及時間域未核，這不是可直接接資料庫的 projection／SQL 契約。

測試使用 `DateTimeKind.Unspecified` 表示同一個尚待定義的日曆時間域，並拒絕混入其他 Kind；這是隔離測試前提，**不是**認定來源為本地時間、UTC 或任何正式時區，也不保證 JSON 時間格式是正式契約。正式 provider 必須先核來源 DATE 精度、時區／夏令時間、NULL、重複時間排序及完整性；若要分頁須先取得可信唯一鍵。正式消費端可見範圍未核，不能假定等同 SS509 管理者權限；本候選的 Full 是要求真 gate 證明完整來源範圍都可見，不能替代部分資料範圍授權。

目前正式 `src/YMes.Api` 沒有此候選 controller；若未來將 `[ApiController]` 類別納入正式 API assembly，`Program.cs` 的 `MapControllers().RequireAuthorization()` 可能自動發現此 route，使已登入請求由 404 變成缺 provider 的 503。搬入／註冊、route 衝突、真 authorization 與生產部署需另行審核，不得把本測試當成已開啟的正式 API。HTML／文字呈現也需依正式前端契約安全處理，不能將公告內容當可信 HTML。

來源 [SS509 模組](../../../docs/modules/SYS/網頁佈告欄_SS509.md) 記錄 `LoadAnnounceBulletin` 的狀態、起訖與排序；正式 PostgreSQL 全 schema 的 `tblSYSBulletin` 同名／底線等價 relation/type 曾只讀查無，可信同版 DDL／dictionary 尚缺。本次沒有查詢或修改正式資料庫，也沒有猜建表或執行正式 API。

本次工作樹位元組 SHA-256：

- `CurrentAnnouncements.cs`：`ca8873b06c2129c7d73f298da1cebe8dfe8c251fbbd93a4ffa2ae44b2d173e0a`
- `Program.cs`：`c07f1e08a5a86b6cfa870b351a961936ba9e191a301270a3343502648c5eed43`
- `Ss509CurrentHttp.csproj`：`b5ad903c1cd4f746db616fa39a6c75496504a81771f562ef110b53e6a6dad162`

以上是測試當次工作樹 bytes；非 SQL 檔案 checkout 換行可改變 SHA。磁碟 SHA 並非已編譯 DLL 的位元綁定證明。

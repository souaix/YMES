# WP305 真 Calculate 的合成精度觀察

本測試 source-link 真 `Wp305EquipmentOnlineQcRepository.cs` 與 Models，透過 reflection 呼叫私有 `Calculate`；只使用程式內合成資料，不建立 Npgsql data source、不連資料庫、也不啟動 HTTP。先核 source SHA 再執行；source 變更須重新審查並更新 pin。SHA 確認磁碟內容，單獨不能證明執行 DLL 的 bytes；執行時須 Rebuild。

實測 CRLF 的 Repository SHA `70e3c844f0d65bee193ab791dafe6806d5a14ce2428ad811290e49917ca5b996`、Models SHA `7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995`；測試也列入依字元換行計算的 LF hash，但尚未在 LF checkout 執行。

以 `BigInteger` 證明合成字串 `1.00000000000000000000000000001` 在數學上大於 `1`，並確認其長度低於現行 InputValue 50 字元上限。接著觀察 QCType 0 標準值 `1` 的等值判定及 QCType 1 上限 `1` 的範圍判定，並以短數字、空值及訊息選項對照。測試記錄實作目前的結果，**不預先裁定原生系統接受何種精度或應如何捨入**；需要公司端提供同版格式／文化／精度契約後才能設計修正和判斷正式影響。

```powershell
dotnet restore tests/isolated/wp305-calculate-precision/Wp305CalculatePrecision.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet build tests/isolated/wp305-calculate-precision/Wp305CalculatePrecision.csproj --no-restore -t:Rebuild
dotnet tests/isolated/wp305-calculate-precision/bin/Debug/net9.0/Wp305CalculatePrecision.dll
```

離線 restore 需要空 feed 目錄及已快取的 Npgsql 9.0.3；Npgsql 僅為編譯真 Repository 依賴，測試不呼叫資料庫路徑。本測試不代表正式資料、真 HTTP、瀏覽器、資料庫儲存或部署結果。

2026-12-04 另用 app-browser 操作本機合成 HTTP 站的同版真 Calculate，檢查上限、等值與短數字對照，範圍見模組文件；該站不連正式 API／資料庫，並非完整產品畫面驗收。

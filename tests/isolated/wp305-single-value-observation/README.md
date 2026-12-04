# WP305 單值數值判定差異：合成觀察

此為修正前的歷史觀測，固定原 repository SHA；目前工作樹若包含候選修改，執行時會依 SHA 保護停止，需使用核對過原始 SHA 的隔離 checkout 重現。候選驗證見 [單值四位比較候選](../wp305-single-rounding-candidate/README.md)。

```powershell
dotnet run --project tests/isolated/wp305-single-value-observation/Wp305SingleValueObservation.csproj --no-restore
powershell.exe -NoProfile -File tests/isolated/wp305-source-decimal/test.ps1
```

前者 source-link 真 `Calculate`，檢查 repository SHA `70e3c844f0d65bee193ab791dafe6806d5a14ce2428ad811290e49917ca5b996` 與 models SHA `7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995`，10 項合成觀察通過。後者以 Windows PowerShell 5.1／.NET Framework 模擬公司目前可見 WinForms 的操作，14 項通過；不是執行 WinForms 或 Grid。

- 合成輸入 `1.00004` 與標準值 1／上限 1：目前 API 的單值為 NG，來源操作模擬單值以 `0.####` 格式化後為 OK；多值的相同輸入兩者均為 NG。
- `1.00005` 與 `-1.00005`：來源環境的格式化中點分別得到 1.0001、-1.0001；目前 API 與該標準值比較為 NG。
- 現有 API 的 invariant decimal parser 接受 `1e0` 且拒絕 `1,234`；來源模擬中，`1e0` 雖通過 IsNumeric 但字串轉 Decimal 失敗，`1,234` 的意義依文化不同。
- `1.00000000000000000000000000001` 的合成值兩邊在 Decimal 轉換時皆可捨入為 1。不得以此推定任意數值均一致。

窄修方向是只針對數值型單值的比較模擬四位、正負中點遠離零，保留多值及現有格式解析，並分別驗證數值保存及 NG 對應動作；這不是完整來源行為。實際部署版、文化、Grid 事件、D01／InputValue 保存及運作中的資料尚未驗證，單值改判可能使既有 NG 變 OK；不可將此觀察視為正式驗證。此測試沒有修改產品程式、啟動 HTTP 或連資料庫。

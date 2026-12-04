# WP305 來源數值轉換合成測試

在 Windows PowerShell 5.1（.NET Framework）執行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/isolated/wp305-source-decimal/test.ps1
```

測試使用合成字串，重現目前可見的 WinForms 程式中的 VB `IsNumeric`、`Convert.ToDecimal(string)` 與 `ToString("0.####")` 操作，檢查文化、精度、格式與單值／多值的比較差異。14 項斷言通過；不連資料庫、MES Service 或真實畫面。此測試不執行 Infragistics 控制項或原生 Form，也不證明實際部署使用相同程式、CLR、文化或事件順序。

來源位於 `D:\iMES\CSiMES\STD\MESWin\WIP\WP_EQPCheckQCList\frmEQPCheckQCList.vb`：`BeforeCellUpdate` 以 `IsNumeric` 驗證；`BeforeRowUpdate` 對單值將 `InputValue` 轉 Decimal 後格式化至最多四位小數再比較，對多值逐一轉換 `Dxx` 比較；相等的範圍端點可接受，`*` 表示該端不設界限。`STD\MESkc\kcEQP\clsEQPBasis.cs` 的 `ShowEQPQCListDetail` 建立 `Dxx` 為字串欄；Form 自建 `InputValue` 為字串欄。實際服務 XML schema、Grid 編輯與部署版仍需核實。

合成例：zh-TW／en-US 之下，`1.00000000000000000000000000001` 通過 `IsNumeric`，轉 Decimal 已捨入為 1；單值格式化後，與標準值 1 相等且不超過上限 1。`1.00004` 單值格式化成 1，但多值原始 Decimal 不等於 1。`1e0` 可通過 `IsNumeric`，卻在 `Convert.ToDecimal(string)` 得格式錯誤；超過 Decimal 最大值也可通過 `IsNumeric` 而轉換溢位。`1,234` 在 zh-TW 解讀為 1234，在 de-DE 解讀為 1.234。這些是執行環境的觀測，不是部署環境的實測結果或正式 API 規則。

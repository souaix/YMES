# PM_ACCSOPBATCH XML 離線合成測試

在具有同一批 CSiMES source 和本機 x86 Debug `COM_Kit.dll` 的電腦，以 **32 位元** Windows PowerShell 5.1／.NET Framework 執行：

```powershell
& "$env:SystemRoot\SysWOW64\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -ExecutionPolicy Bypass -File tests/isolated/pm_accsopbatch_xml/test.ps1
```

可用 `-SourceRoot` 指定來源根目錄。測試以 SHA-256 固定本機 Form／Service／Core、`COM_Kit.clsKit` source 與 x86 Debug DLL；檔案不同時停止，需先重新核對。只呼叫該 Debug DLL 的三個純字串 XML formatter，以合成識別碼與 .NET XmlDocument 模擬可見 Service 的節點選取；不呼叫 Form、Service、Core、InvokeSrv、EventLog 或資料庫。

原 `eqpsop` wrapper 不會被 Service 的 `accsop` 選取；只改 wrapper 而保留小寫 `pmeqpsopno`，仍不符合區分大小寫的 `PMEQPSOPNo` 直接子節點檢查。測試也記錄空 value、空子節點、重複項與多 wrapper 對目前 parser 選取的結果，這些是 parser 合成行為，不能推論整體操作成功或正式設計應接受空值。

本機可見的 Form 專案引用 Customer Production `MESClient\COM_Kit.dll`，該引用路徑本次不可用；測試用的是 `STD\MESWin\COM\COM_Kit\obj\x86\Debug\COM_Kit.dll`，與部署 DLL／source 是否同版未知。測試不執行 Form 的 `CInput`；實際 Service／Core 版本、連線、EventLog、交易、部分成功及 UI 的輸入處理均未執行或驗證。

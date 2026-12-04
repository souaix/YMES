# IW105 Worker 參數離線核對

在 Windows PowerShell 5.1／.NET Framework、具有同一份來源及 DLL 的電腦上，從專案根目錄執行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/isolated/iw105-bind-source/test.ps1
```

可用 `-SourceRoot` 指定 CSiMES 根目錄。測試先比對本次觀測到的 Worker source、`data_access_service.dll` 與 `Oracle.ManagedDataAccess.dll` SHA-256，若不同即停止等待重新核對；接著離線反射 helper 部分 IL，以空白未開啟連線呼叫其 `CreateCommand` factory，並另建立合成參數，檢查初始 `BindByName`、參數順序與第八個名稱不一致。只在受檢 IL 為字串處理的 `SQLCommandTuning` 呼叫合成 SQL，另依 helper 的字串替換重現 MSSQL `:p58` 成為 `@p58`，與 `p8` 參數不匹配。

測試不連資料庫、不呼叫 Worker 或執行任何 SQL，亦不傳送通知。這只核對指定本機檔案的部分 call path 與 provider 新命令初始狀態；實際部署的 DLL、外部設定、連線、參數型別、資料列寫入與交易結果仍須實際核證。不能由此宣稱 Oracle 一定成功、MSSQL 一定失敗或通知已送達。

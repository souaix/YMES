# SS307 MTC 來源字串處理合成測試

在專案根目錄以 Windows PowerShell 5.1／.NET Framework 執行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/isolated/ss307-mtc-source/test.ps1
```

以合成字串模擬目前可見 `clsSYSEng.InitMONo` 的 `SourceType=MTC` 字串擷取分支：`GetData=0` 從一基位置自左取、`1` 取全碼、`2` 從右側取；`SerialCodeFlag=1` 才加入最終序號，擷取值仍寫入 Value。測試左右取碼、長度不足、空值、無效起點、零長度與 UTF-16 邊界；`ABCDEF`、起點 2、長度 3 的結果分別為 `BCD`、`CDE`。

測試不呼叫原 Core 或 Service、不建立序號、不中途查詢資料庫。它是可見來源的局部 .NET 合成重現，不證明實際部署程式與參數、業務允許值、序號預留／並發、Issue callback 或授權規則；其他 `Init*` 分支必須各自核對。程式的 `.Length`／`.Substring` 依 UTF-16 code unit 運作，可能截斷 surrogate pair，不能依此推論 Oracle 欄位長度語意。

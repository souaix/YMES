# EP104 設備寫入驗證：本機隔離 HTTP 測試

此測試以 project reference 編譯工作樹的真 `EquipmentController` 與 DTO，使用 localhost:53630、假認證及 in-memory `FakeEquipmentRepository`；不讀寫資料庫，也不是完整 Vue、正式授權或正式部署測試。若工作樹含其他未完成變更，build 產物不可視為正式發行版本。

修正前以隔離基線重現：0／1 新增回 201，2／3／-1／4 均回 400；已認證但僅有 display name、缺 NameIdentifier 的新增回 201；該次測試所用的舊程式與候選不同，不能把它視作新版本測試。修正後 34 項檢查通過：四個合法模式、兩個非法新增、合法修改及非法修改不改原資料、各設備／Chamber 寫入缺或空白 NameIdentifier 回 401 且 spy repository 不被呼叫、合法 actor 精確傳遞及 GET 行為保留、匿名身份拒絕。app-browser 已對真 MVC 合成 host 重驗 0–3 回 201、-1／4 回 400。

由 repository 根目錄執行：

```powershell
dotnet restore tests/isolated/ep104-equipment-validation-http/Ep104EquipmentValidationHttp.csproj
dotnet build tests/isolated/ep104-equipment-validation-http/Ep104EquipmentValidationHttp.csproj --no-restore -m:1
dotnet tests/isolated/ep104-equipment-validation-http/bin/Debug/net9.0/Ep104EquipmentValidationHttp.dll
```

測試成功後 host 保持開啟供 app-browser 操作，Ctrl+C 停止。`--baseline` 僅供未修正舊版使用，不適用修正版。測試沒有驗證真實 cookie、業務權限、PostgreSQL 寫入及所有資料欄位規則。

先前曾以未接線 Minimal API 建立另一個 host；該結果不代表正式應用使用的 MVC 控制器，以上 browser 與 34 項結果均來自後續真 MVC host。此測試未涵蓋並發。

# EP101 設備供應商身分檢查：隔離 HTTP 測試

本測試以 source-link 編譯工作樹的真實 `EquipmentVendorsController`、`EquipmentController` 中共用的 `EquipmentActorRequiredAttribute` 與真實 DTO；MVC 與認證流程在 `127.0.0.1:53631` 啟動。測試專用 `PostgresEquipmentVendorRepository` 是記憶體 sentinel，沒有 Npgsql 或正式 repository 依賴、沒有資料庫連線能力。假認證只用來建立測試 principal，不是真實 cookie。Source-link 不獨立保證已編譯 DLL 的 byte provenance。

2026-12-03 本機 31 項合成 HTTP 檢查通過：匿名、已認證但無 NameIdentifier、空白 NameIdentifier，各 7 個設備供應商／聯絡人寫入路徑均 401，sentinel 寫入次數不變；3 個 GET 對已認證但缺識別者仍可讀；7 個寫入使用 NameIdentifier=`ymes` 均可到達合成 repository，5 個有 actor 參數的方法傳入精確識別。正式 Auth／LocalDemo 的主體構造皆包含 NameIdentifier；此測試沒有實際執行真登入。兩個 DELETE 的既有 repository 契約不接 actor，本次僅補身分守衛，不宣稱已新增刪除稽核欄位。

同日 app-browser 操作相同 53631 source-linked MVC／sentinel 合成 host：missing POST 401、blank POST 401、valid POST 200、valid GET 200。這不是對正式網站或資料庫的測試。

```powershell
dotnet build tests/isolated/ep_vendor_actor_http/EpVendorActorHttp.csproj -p:NuGetAudit=false -m:1
dotnet run --no-build --project tests/isolated/ep_vendor_actor_http/EpVendorActorHttp.csproj
# 加 -- --serve 可在測試通過後保留隔離 browser host
```

測試限合成 MVC／fake authentication／sentinel，未驗真 cookie、實際 PostgreSQL、功能／資料範圍權限、正式 API／部署或所有業務規則。修正不等同正式端已更新；未更動任何正式伺服器。

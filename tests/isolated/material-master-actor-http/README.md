# 物料主檔寫入身分：隔離 MVC／HTTP 測試

## 物料主檔核准版本候選

真 MVC／記憶體 spy 修前重現核准 body 缺失及重複版本錯誤放行；候選以專用 body 類型要求單一明確版本，保留共用 `MasterDataCommandRequest`。71 項合成 HTTP 檢查及獨立複審通過，含缺失／null／非法／溢位／重複／跳脫別名／偽造計數、明確 0／1／-1、數字字串和物料既有回歸。app-browser 隔離合成站驗缺失／null／無效／重複／跳脫重複均 400 且寫入 +0，明確 0／1 均 200 且 +1、actor 為 QA-USER。僅驗替身，未驗正式 DB、真認證、外部直接呼叫 controller 的 C# 簽章，候選未部署。

## 物料主檔 PUT 版本候選

同一測試另涵蓋修改 body 的版本檢查：修前漏值、重複及別名放行，修後包含既有身分及 GET 共 57 項通過，獨立複審重跑亦通過；缺值、null、無效、溢位、重複或偽造計數不呼叫記憶體 repository；明確 0／1／-1 及既有數字字串保持傳遞，POST 缺版本仍接受。app-browser 隔離合成站確認 PUT 缺／null／無效／重複／跳脫重複回 400 且寫入 +0，明確 0／1 回 200 且 +1，POST 缺版本回 201。這不驗匯入端點、正式 DB、NULL 與 0 的資料庫區別或其他端點；候選未部署。

在 repository 根目錄執行（需 .NET 9、已快取 Npgsql 9.0.3）：

```powershell
dotnet restore tests/isolated/material-master-actor-http/MaterialMasterActorHttp.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/material-master-actor-http/MaterialMasterActorHttp.csproj
```

以 loopback Kestrel source-link 真 `MasterDataController`、真 DTO／repository interface，搭配合成認證和記憶體 DispatchProxy repository；不連 PostgreSQL、正式 API 或真帳號。修前測試重現四項物料寫入對已認證但缺 UserNo、空白、只有顯示名稱、重複 claim 或多個已認證 identity 仍呼叫替身，且未認證 identity 排前時可能取錯 actor；不推定正式登入曾產生這些異常。

修後 42 項檢查涵蓋材料新增／修改／核准／刪除：匿名、缺失、空白、空字串、顯示名稱、相同或不同的重複 NameIdentifier、多個已認證 identity 均 401 且 repository 無呼叫；合法登入者的 UserNo 原樣到達替身，非認證 identity 前置也不影響。已認證 Name-only 的物料 GET 保持既有行為。既有 `op104-actor-http` 的物料 Name-only 寫入測試已改為 401，整套 23 項仍通過。

app-browser 已在隔離合成站驗 Name-only 四項寫入 401、GET 200、合法四項寫入傳 `QA-USER`，以及未認證識別在前時仍取已認證身分；獨立靜態複審已完成。以上皆非正式環境驗收。本測試不驗真 cookie、正式 Function／資料範圍授權、實際資料庫寫入、版本並行、其他主檔的 fallback 或部署。正常登入來源的 `AuthEndpoints.CreatePrincipal` 建立 NameIdentifier 為 UserNo；正式整合驗證仍待完成。

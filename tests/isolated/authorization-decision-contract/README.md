# 隔離 server-side 授權決策 contract 候選

這是完全獨立的合成模型與 console 測試，不註冊 API、DI、資料庫、cookie 或正式來源，無網路、業務資料或憑證。Endpoint enum 和 `ExampleUnit` 僅是測試用標記，不代表已核實原生 FunctionNo 或 data scope，不是 MES 規則、正式權限或可直接部署的實作。

決策要求唯一已驗證 identity 的唯一 NameIdentifier；空白、格式損壞或模糊身分拒絕。測試邊界由伺服器固定 endpoint／operation，合成 client 帶入的 actor／scope 不參與；未來真 HTTP adapter 必須自行保持這項邊界，此 console 不能證明既有 HTTP middleware。可信伺服器事實來源回傳 Full、Scoped、Deny 或 Unavailable；缺來源、未知 enum、無效或過大的 scope、矛盾結果、來源例外均不放行，取消不轉成成功。Scoped 回傳的值為獨立不可變快照；示例 `ExampleUnit` 並非任何已確認的 MES 範圍。呼叫端不能把 Scoped 當 Full，必須由可信 provider 從身分推導並由 repository 實際套用 scope，否則不可上線。

2026-12-03：28 項合成斷言通過，涵蓋未登入／多身分／缺或重複識別、假 client actor 與 scope、缺依賴／非法 endpoint、拒絕／完整／受限／不一致／空或超量 scope、資料快照、例外和取消。沒有真 cookie、HTTP、DB、正式 Function/data ACL、實際 row 過濾或部署測試。沒有處理跨請求 cache、撤權／停用後既有 session、授權後到查詢前的權限變更與一致性，正式整合前必須決定相關策略並加測試。

依現有來源，登入 claim 為 UserNo，但 UR101 的登入 IssueState=1 與原生 1 Pending／2 Active 存在待核差異；UR104 的 PrivType、三張 GroupPriv 表結構、UserGroup／代理人時間與多群組、管理員例外、功能名稱對照及各端點資料範圍仍需同部署版來源確認。公司缺件沿 `todolist_officepc.md` UR104、UR303/304 及 EP301 清單，不以測試資料猜規則或要求重送已有 DDL。

```powershell
dotnet restore tests/isolated/authorization-decision-contract/AuthorizationDecisionContract.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/authorization-decision-contract/AuthorizationDecisionContract.csproj
```

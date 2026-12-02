# UR101 登入狀態與 Cookie 隔離候選

此資料夾不是正式 API 的專案參考或 migration，不連網、不連資料庫，不使用真實帳號、密碼、雜湊或 Cookie。`CandidatePolicy.IsActive` 僅提供待審查的純函式：只有數值 2 為 active，其餘值（含 null）拒絕。這對應 UR101 Form／Service 文件中的 0 Unfrozen、1 Pending、2 Active、-1 Unused；**不表示原生登入 Core 已核對**，也不表示該策略已接入 YMES。

在 repo 根目錄執行：

```powershell
dotnet run --project tests/isolated/ur101-auth-state/Ur101AuthState.csproj --ignore-failed-sources
```

測試以 ASP.NET Core 真實 cookie handler、記憶體 `HttpContext` 和臨時 Data Protection key 建立合成票證，無 listener、文件 key、資料庫或外部服務。它核對 0／1／2／-1／其他／null 的候選值；無重驗 handler 的模擬 baseline 停用後仍接受已發 Cookie；候選每次以假狀態查詢重驗時對非 2、刪除、查詢失敗拒絕；狀態恢復 2 後，未撤銷的舊 Cookie 仍會再次通過。模擬登出只移除客戶端 Cookie，複製過的票證仍可重播。測試不輸出使用者資料、雜湊或票證；測試的是框架 handler 與簡化候選，不是現有 Repository／Endpoints 的整合驗收。

## 現行程式與影響

- 目前 repo `src/YMes.Api/Data/AuthRepository.cs` 的 `FindByUserNoAsync` 將 `issuestate = 1` 投影為 `AuthAccount.IsActive`；`AuthEndpoints.LoginAsync` 在正確密碼、未鎖定且 `IsActive` 時發 Cookie，`ChangePasswordAsync` 同樣使用 `IsActive`。這與 UR101 的 Pending／Active 表示不一致。正式發行版本需另以可靠方法核對，不能僅因 repo 相同就假定已部署相同行為。
- `Program.cs` 的 Cookie 為 8 小時 sliding expiration，沒有 `OnValidatePrincipal` 重新查帳號狀態；`/auth/me` 從票證 claims 回應，不讀帳號狀態。按目前程式停用或刪除帳號後，已發且未過期的 Cookie 仍可能通過一般 Cookie 驗證；具體受各 endpoint 是否自行重查及部署配置影響。`change-password` 有重新查帳號的獨立檢查。正常登出刪瀏覽器 Cookie，不等於使先前外洩／複製的有效票證失效。
- 即便每次請求重查當前狀態，從 2 改 -1 後會拒絕，但重新設回 2 時舊票證可能重新有效；必須另設具備撤銷或版本驗證的伺服器端 session 機制，才能明確定義停用／重新啟用／重設密碼／登出後舊票證的處置。不能把本隔離測試的 `RejectPrincipal` 宣稱為永久撤銷。

## 導入前置、遷移與回滾

1. 核對現行執行版本、Oracle 原生登入端的完整狀態判斷與 YMES 現有帳號歷史；以受控、最小化方式盤點各狀態及真實必要的登入帳號，避免輸出密碼、雜湊或其他敏感資料。不要假設現有 `1` 全為已核准帳號，也不要直接批次由 1 改成 2；需逐項確認既有登入使用者與待簽核帳號的業務意義。
2. 對齊部署順序和相容窗口，考慮正在使用者、服務帳號、Demo 使用者及公司端持續開發；設計經審核、可稽核且可回復的明確帳號狀態調整與緊急管理存取方案。沒有核實現有資料與授權前，本候選不提供資料 UPDATE 或 schema migration。
3. 先在獨立可丟棄 QA 將真實登入程式、合成帳號及隔離資料庫整合測試：正確／錯誤密碼、0／1／2／-1／缺帳號、鎖定、必要密碼更新、大小寫歧義、登入期間狀態變更、狀態變更後現存 Cookie、查詢失敗與拒絕服務、`/auth/me`、授權 API、登出／重啟／多實例及存取日誌不洩密。登入狀態檢查與 Cookie 發放間有競態，僅改 SELECT 條件不足以消除競態。
4. 依維運目標決定每次重查或短期快取、資料庫讀取權限、失敗時拒絕策略、可用性／延遲及暫時資料庫故障時的使用者體驗。定義 session 版本／撤銷、授權及帳號停用交易的順序和一致性；不可只信任 client 送的使用者狀態。
5. 準備獨立候選、實際發行 artifact 與 hash，驗證授權、備份、健康檢查、版本相容及 app-browser。回滾需同時考慮登入程式、經確認的狀態變更、既有 sessions／金鑰和審計；回退程式至 `=1` 本身會恢復 Pending／Active 的錯誤解讀。保持可還原的狀態前值，但不得在 repo 或日誌放帳號密碼／hash；不得用此參考測試修改正式登入或資料。

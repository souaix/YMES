# RT701 本機純彙總候選（未接線）

範圍僅依 `docs/modules/RPT/產品產能查詢_RT701.md` 的已記錄 Core 聚合：以 ProductNo／ProductName／OPNo 分組，計算 `SUM(GoodQty + FailQty)`，NULL 表達式不列入，該組全 NULL 則回 NULL。此候選未實作 SQL、篩選、PSNo、身份、ACL、資料讀取、API 或 UI，沒有連接正式系統。

呼叫方必須先以伺服器可信規則取得**完整且未截斷**、已過濾及資料範圍已授權的原始列：

- 僅納入 `TBLWIPLOTLOG_REPORT.Status=1`；以 BaseLotNo 連接 Lot Basis／Log Report，並以 Lot Basis 的 ProductNo＋ProductVersion 連 Product Basis、以 OPNo 連 OP Basis。這些 join 只記錄現有模組的來源口徑，本函式不執行或驗證 join。
- 正確套用已核實的 PS、OP、RO／Item、MO、產品／版次、客戶、批號及日期篩選；PSNo 欄位實際歸屬與報表設定仍未核實，不可由本函式推定。還須核實 ReportMode 的資料來源及同步。
- 伺服器先驗證 Function ACL、資料列範圍、Report Principle 與 VisibleField；作業站清單是已完成授權、顯示規則及排序的清單。僅依輸入清單濾除其他 OP 不構成完整 ACL。沒有 VisibleField 時如何從授權結果形成動態欄位尚未定案。
- 上游不可先分頁或截斷後再傳入；候選檢查 input 筆數上限，但無法識別上游已截斷或遺漏的資料，必須由上游保證並回報超限。

實作使用 Ordinal 字串比較，只是本機隔離候選；Oracle／正式 PostgreSQL collation 的鍵值比較仍需核實。此實作將相同 ProductNo 但不同 ProductName 保留為不同列；原生 Core 在 Grid 填入時可能只按 ProductNo 合併，未裁定相容性。缺失的 Report Basis／Principle／VisibleField／TableCondition、ON_PRODUCTION 設定、PSNo 真正欄位歸屬、ReportMode 同步、權限與效能問題沿現有 RT701 公司待辦處理。

候選對空字串及全空白 ProductNo／ProductName／OPNo、空白站名一律拒絕；這是保守的輸入限制，與 Oracle 空字串視為 NULL 及來源對空白字元的實際語意不完全相同。C# `decimal` 在加總超過其範圍時以例外失敗，不代表 Oracle／PostgreSQL 數值精度一致，正式界線與錯誤回應需另訂。沒有資料的產品／站組合不建立字典 key；有來源列但所有 `GoodQty + FailQty` 表達式為 NULL 時建立 key 並回 NULL，兩者不同。欄位展示、NULL 與 0 的 UI 相容性待核，不能將缺 key 偷換成已取得的 NULL 或 0。

在 repo 根目錄執行 `dotnet run --project tests/isolated/rt701-aggregation/Rt701Aggregation.csproj --ignore-failed-sources` 可跑本機合成資料斷言。這不是資料庫／原生 parity、正式 API 或 app-browser 驗證，不代表功能可部署。20,000 筆與 500 站上限是候選護欄，非已核准產品契約；不可把截斷輸入視為完整報表。這是獨立 console 專案，沒有納入正式 API 的專案參考或方案 build。

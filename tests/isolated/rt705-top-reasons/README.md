# RT705 Top 9＋Others 本機候選

此獨立 .NET 9 console 只處理已取得且按 ErrorNo／ReasonType 聚合的假資料；沒有 SQL、資料庫、API、UI、權限或正式專案參考。原生口徑及未決事項見 `docs/modules/RPT/十大不良原因查詢_ONLINE_REASON_TOP_TEN_RT705.md`。

上游必須由可信伺服器完整執行原生 join、篩選與授權，且不可先分頁或截斷。分母為符合條件的 Log Report InputQty 合計且排除 LOTCREATE；分子以 LogGroupSerial 關聯 Error／Log，依 ErrorNo＋ReasonType 彙總，原生分子未排除 LOTCREATE，也未額外限制 Status。兩者資料源及範圍不得自行改成一致；重複 LogGroupSerial、NULL、ReportMode 同步、篩選欄位及資料可見範圍仍待核實。此程式無法驗證上游完整或已授權，不得用前端資料當可信輸入。

已聚合的正數依選定類型排序，前九直接輸出，其餘正數合計大於零時輸出第十列 `-999`／`Others`，每列使用同一分母；原因名稱未知顯示空字串。分母為零時候選比率顯示 0：這是已記載舊 C# 後處理的行為，但舊 SQL 可能在更早階段除零失敗，不代表完整原生 parity。此候選只接受非 NULL 的 decimal 分母／數量；來源 InputQty／ErrorQty 可能為 NULL，SQL SUM 全 NULL、缺少來源、NULL 除法及 UI 顯示如何處理尚未確認，上游不得任意以零取代後宣稱等價。

Legacy 對相同數量未定排序，候選以 ErrorNo 的 .NET Ordinal 比較作穩定 tie-break，可能與 Oracle／PostgreSQL collation 不同。相同代碼與類型重複、空白代碼、類型非 0／1、來源代碼 `-999`、候選輸入超過 20,000 列會拒絕；這是本候選前置限制，不代表原生限制。`-999` 的實際資料碰撞應核實，不能默默把真實原因併為 Others。加總或除法若超出 C# decimal 範圍會失敗，不能推定與資料庫精度或錯誤方式等價。正式 API 不應接收 caller 自行指定分母／原因清單。

在 repo 根目錄執行 `dotnet run --project tests/isolated/rt705-top-reasons/Rt705TopReasons.csproj --ignore-failed-sources` 可跑合成測試；這不是 Oracle／PostgreSQL、正式 API 或 app-browser 驗收。取得可信設定與上游規則後仍需獨立複審與整合測試，不可直接部署。

# 物料子資料寫入使用者身份合成驗證

執行 `dotnet run --project tests/isolated/material-feature-actor-http/MaterialFeatureActorHttp.csproj --no-restore`。使用真正 MVC controller、合成身分與記憶體 repository spy，不連 PostgreSQL。涵蓋屬性新增／刪除／核准、QC 明細、供應商新增／修改／刪除、膠類資料、匯入共九個寫入，以及 GET 回歸。

修前 49 過、27 失敗：合成重複識別、多個已認證身分或未認證識別在前時，舊 actor 行為不符合主檔契約。修後 76/76：缺失／空白／僅名稱、重複識別或多個已認證身分拒絕寫入；合法識別、未認證身分在前時使用唯一已認證 `QA-USER`；已認證 GET 保持可用。

這是合成身份的記憶體呼叫，未驗正式 Cookie、功能／資料範圍授權、資料庫、寫入交易或部署；不表示正式站曾出現異常身分。匯入逐列部分提交與提交回應遺失另有待辦，本測試不驗證或修復其交易風險。

app-browser 合成站驗 anonymous 九寫與 GET 401、name-only／duplicate／multi 九寫 401/+0 且 GET 200、valid／unauth-first 九寫成功/+1、actor QA-USER 且 GET 200。這些是同一合成身份／記憶體替身範圍，未驗正式 Cookie／資料庫。

獨立複審並重跑 76/76 通過。

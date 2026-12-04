# WP305 未完成與 NG 混合的存檔前守門候選

```powershell
dotnet run --project tests/isolated/wp305-partial-ng-guard/Wp305PartialNgGuard.csproj --no-restore
```

合成測試 source-link 真 `Calculate` 及 `CreateAsync` 寫入前所呼叫的實際 `GuardCalculatedResult`；repository SHA `2663d7d76aab63be2b0f8e61e5c4b52d46a24e6c7c8bcd612564a050bca29c88`、models SHA `7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995`。先將原判斷抽成 helper 而未更改行為，修前 7 過／3 失敗：允許部分存檔時未完成列令 overall=-1，掩蓋其他明確 NG，未阻擋尚未接通的 UnValidAction。

候選保留 overall 優先序及未確認部分存檔 400，改在有未接通動作時檢查任一 NG；修後 10／10。包含相反列順序、無動作／-1、純 OK／NG、四位格式化後是否仍 NG。測試沒有建立資料來源、啟動 HTTP 或驗證 PostgreSQL 交易／回滾；相同 RequestId 的已存紀錄在 guard 前回放，候選不追溯修改既存結果。舊版 API 是否曾遇到此資料組合未知，未連正式 DB 或部署。

app-browser 另於合成 loopback 站執行真 Calculate 與 guard：部分未完成含 NG、action 0 回 409；action -1 回 overall -1；部分未完成且另一項正常、action 0 回 overall -1。沒有測試完整 POST 或資料庫寫入。

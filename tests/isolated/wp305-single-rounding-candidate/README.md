# WP305 單值四位比較候選

```powershell
dotnet run --project tests/isolated/wp305-single-rounding-candidate/Wp305SingleRoundingCandidate.csproj --no-restore
powershell.exe -NoProfile -File tests/isolated/wp305-source-decimal/test.ps1
```

測試 source-link 真 `Calculate`，固定 repository SHA `2663d7d76aab63be2b0f8e61e5c4b52d46a24e6c7c8bcd612564a050bca29c88` 與 models SHA `7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995`；必須重新編譯以確保執行候選。修前 13 過／5 失敗，候選 18／18 通過，來源操作模擬 14／14。正負中點、等值與上下限、超界、多值未格式化、輸入文字保存、空值、訊息／文字型、原有解析／overflow 均包含在內。

僅當 QCType 0／1 且 InputDataCount=1 時，已解析 Decimal 的比較值取四位小數、中點遠離零；多值不取整，儲存的輸入字串維持現行行為。此候選可能將部分先前 NG 改為 OK，進而影響整體 QCResult 與 UnValidAction 分支；另有 [部分完成加 NG 的守門候選](../wp305-partial-ng-guard/README.md)。目前測試未驗證完整 POST 或寫入。

app-browser 使用合成 loopback 測試站呼叫相同真 Calculate 與 guard：單值 1.00004 判 OK、多值同輸入判 NG、正負 1.00005 中點依來源例判 OK。部分未完成且含 NG 時 action 0 回 409、action -1 保留 overall -1；部分未完成但另一項正常時 action 0 保留 overall -1。這不是正式畫面或完整 POST。

公司證據是特定 .NET Framework／文化的來源操作合成測試，不是部署 WinForms／Grid 端到端。現行 API 使用 invariant 的數字解析，科學記號、千分位、文化與 Decimal 解析精度仍與來源可能不同；來源 D01／InputValue 實際儲存與本 API 保留原字串的差異、現場版本和其他 writer 也未驗證。候選未連 DB、未部署。

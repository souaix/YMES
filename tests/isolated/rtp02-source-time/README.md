# RTP02 秒數邊界合成測試

以 Windows PowerShell 5.1／.NET Framework 執行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/isolated/rtp02-source-time/test.ps1
```

以合成 DateTime 模擬目前可見來源：Form 將 DateTimePicker 的 Value 格式化至秒，Service 使用 `Convert.ToDateTime`，Core 將值格式化至秒並作含界的 `EndTestTime <=`。在 zh-TW、en-US 下檢查第二次解析與含界秒數：上限 `12:34:00` 包含同秒但排除 `12:34:01`／`:59`；上限 `12:34:59` 包含該秒，排除下一分鐘；預設 `23:59:59` 保留。

這是記憶體內的合成比較，不執行原 Form、DateTimePicker、Service 或 SQL，也不連資料庫。它不證明使用者只修改分鐘時控制項的秒位會如何變化、部署版與 MESTEST 是否相同、實際 Service 的文化，或報表資料庫的欄位精度。MESTEST 結構快照顯示 `TBL_CPWIPWAFERBINSUMMARY.ENDTESTTIME` 是 Oracle DATE；仍需核實實際報表資料庫與部署版。

# 本機瀏覽器控制排查

## 2026-12-03：CUA 控制通道逾時後恢復

app-browser／CUA 的 `service_info` 多次逾時。只讀檢查時，`codex-computer-use-swift` 程序存在且 Windows 回報 Responding；Codex desktop 日誌也曾將 `cua_repl` 標為 ready，但這些只代表程序存在或 MCP 服務已登記，不能證明控制呼叫可回應。當時可取得的 desktop 日誌未指出此次逾時的具體原因；WMI 程序父子查詢拒絕存取。SS513 測試站當時尚未啟動，不能把控制通道問題當作該測試站的故障。

root 隨後執行 `mcp__cua_repl.js_reset`，重新呼叫 `cua.getState()` 後恢復。此 reset 依工具說明會丟棄該 JavaScript session 的 bindings，不關閉瀏覽器分頁或原生程式；仍需重新取得有效的 tab／app 物件。這是本次觀察到的恢復結果，**不代表已確定根因，也不保證相同處置能修復其他逾時**。

再次發生時，先區分測試站 HTTP／listener 與 CUA 控制通道，避免將其中一方成功或失敗視為另一方的證據。官方 computer-use plugin `docs/guidance.md` 的逾時指引建議輕量呼叫逾時後重試一次；若仍逾時，重置 JavaScript session 並重新初始化後再試一次，仍失敗則停止並回報。若有尚待使用者接手的瀏覽器動作，依工具的 takeover 指示等待，不進行 reset 或其他 CUA 呼叫。不要為排查終止或重啟使用者程序，也不要以其他自動化工具繞過控制通道。

可查 Codex desktop 當日日誌中 `cua_repl` 的啟動狀態及錯誤時間；分享日誌前應先移除可能包含的頁面資料與其他敏感資訊。若恢復失敗，保留必要的非敏感診斷資料並交由使用者決定後續處理。

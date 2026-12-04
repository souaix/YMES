# YMES MES

商用 MES 的共用架構基底與第一階段主檔入口。登入、選單、設備與作業站／物料／流程／產品主檔清單及表單採 Vue 3 + TypeScript + Vite；後端 API 與 PostgreSQL 分離。

## 目前開發架構（2026-12-04）

目標是在家用電腦分別執行本機 Web 與 API，API 經家用端 SSH tunnel 連遠端 YMES PostgreSQL 復刻資料庫；Web 只呼叫 API。遠端 YMES 三個運行中及 16 個歷史／QA 容器、305 個專屬映像 tag 已移除，HTTPS `/YMES` 與 `/ymes` 回 404；遠端 PostgreSQL、391 張 YMES 表及抽查的其他網站正常。`releases` 已刪除 916 個核對過的 `dist`／`publish` 編譯資產及另外 35 個確認屬於 YMES 建置的封存（約 65.9 MiB），目錄由約 1008 MiB 降至約 298 MiB；342 個設定檔與 11 個不明／原始碼封存保留。PostgreSQL、391 張表、三個 volume（包含附件／金鑰資料）、`.env`、資料庫備份及 `checkpoints` 保留。家用本機 Web 曾於 `18749` 啟動，但 API、SSH tunnel 與真實 PostgreSQL 的端到端連線尚未接通驗證。

2026-12-04 當次觀察：本機 Web 在 `18749` 執行、SSH tunnel 在 `127.0.0.1:15432` 與 `::1:15432` 監聽（PID 6028）；PostgreSQL SSLRequest 收到單位元組回應，僅確認協定端點可達，未送認證或讀寫資料。啟動完整本機 API 並連接可寫遠端 DB 遭自動審查拒絕，理由為真交易測試尚未完成、可能變更正式資料；API 未啟動，真實登入／交易未驗。port 和 PID 隨重啟可能改變。

公司電腦無法連家用 YMES PostgreSQL 或 SSH，不能假設有共用遠端 YMES API。公司端以本機 Web、明確標示的 DEV 假資料／Fake API 或可用的合成 API 開發及測試 UI 和按鈕；實際支援範圍以程式為準，Fake 不是完整的正式資料庫，也不保證涵蓋所有端點。原生 MES Oracle 是公司端可用的來源（以各電腦實際可用設定為準），與家用端的 YMES PostgreSQL 復刻目標不同。兩端共用 GitHub，保留雙方提交，以正常 merge 同步。現行與歷史部署描述衝突時，以本節及最新兩端待辦為準。

## 專案內容

- web/：Vue 3 登入入口、選單與全部主檔頁面；提供正式／測試／開發環境選擇，正式區預設，並支援首次登入改密碼。
- src/YMes.Api/：登入 API 與主檔 API。主檔 API 可依組態選擇 PostgreSQL 或 Development Fake provider；各模組完成狀態以模組文件與待辦為準。
- src/YMes.Web/：遷移前保留的 MVC 原型，不納入目前 UI 部署；主檔 UI 由 web/ 提供並只透過 API 存取資料。
- src/YMes.Contracts/：Web 與 API 共用的主檔資料契約。
- database/migrations/：YMES 登入帳號與稽核資料表。
- reference/gmail-md-2026-11-07/：使用者提供的主檔資料字典與初始 DDL 參考。
- ARCHITECTURE_BASE.md、SECURITY_BASELINE.md、DEPLOYMENT_PROFILES.md、RELIABILITY_AND_RECOVERY.md：共用架構、安全與部署原則。
- docs/DEVELOPMENT_STYLE.md：兩台電腦共用的開發分工、API 路徑與 KD UI 風格規範。
- docs/AUTHENTICATION.md：登入帳號表、密碼政策與部署設定說明。

## 本機啟動

家用啟動腳本啟動新的 Vite 時設定 `VITE_HOME_API_SAME_ORIGIN=true`，將符合預設 loopback API 的開發區透過 `/YMES/API` 同源代理至本機 API，避免 `127.0.0.1` 網頁跨站呼叫 `localhost` 時的 Lax Cookie 問題。此設定不改正式區、測試區或明確指定的其他開發 API；既有 Vite 行程不會自動套用新環境變數。合成驗證與限制見 [本機 Cookie 測試](tests/isolated/local-cookie-origin/README.md)；真實 PostgreSQL 登入仍待驗證。

使用 .NET 9 SDK、Node.js 22 與 PostgreSQL。前端依賴安裝後，在 web/ 執行 npm run dev；所有 UI 頁面由 Vue/Vite 提供，API 在 src/YMes.Api/ 執行 dotnet run。設定 ConnectionStrings__YMes 後，登入 API 才能連到資料庫；資料庫連線密碼只能由環境變數或 Secret Manager 注入。開發用 Fake repository 只替代主檔資料來源，登入仍使用資料庫帳號；本機畫面預覽可另外明確啟用 `YMES_LOCAL_DEMO_AUTH=true`，僅供 Development 使用。

公司電腦可在本機啟動 Web 與 Development Fake API 進行預覽，或使用頁面明示的 DEV 合成資料；對應 API 尚未實作時須如實標示，不假設可呼叫遠端服務。Vite 的 `VITE_API_PROXY_TARGET` 應指向實際啟動的本機 API；個人 `.env.local` 不提交 GitHub。家用端連接遠端 PostgreSQL 時使用本機 SSH tunnel 及受保護的連線設定；不要將密碼、PPK 或連線字串提交到 repo。

Web 路徑維持 `/YMES`，API 基底路徑維持 `/YMES/API`；正式區預設選中。兩台電腦須依各自啟動的本機服務設定路徑／代理，實際 port 與環境連線以本機設定及驗證為準；測試區未有隔離 API 時保持空白。

## 主選單與功能範圍

所有主檔清單、資料表單及關聯設定畫面由 Vue 3 提供；瀏覽器只呼叫獨立 API，正式 API 路徑為 /YMES/API/api/。Development 可使用記憶體 Fake repository，API 重啟後會重設；PostgreSQL provider 與各功能可用性需依本機組態及模組完成狀態核實。Fake 不是另一個資料庫，也不會寫入 YMES 主檔表。來源版本、資料表和公司端連線方式記錄在 docs/GITHUB_INTEGRATION.md。

- 登入後使用同一套固定側欄與主內容區，版面隨螢幕寬度自適應；首頁主內容先留白。
- 登入頁提供 Demo 登入捷徑，使用 `ymes` 示範帳號。
- 選單以舊系統 Module → Menu Group → Function 三層呈現，預設收合；所有第一層 Module 與底下功能都要由 API 提供，不以五個主檔入口代表整套 MES。
- 目前已建立的 Vue 頁面包含設備、作業站、物料、流程與產品主檔；其餘功能逐項依舊系統 FunctionNo 遷移，完成狀態須如實呈現。
- 選單資料與主檔資料都由獨立 API 提供；Production 不使用 Fake repository。

## 安全狀態

登入帳號以 `"YMES".tblusruserbasis` 的 userno、username、password 為唯一來源；密碼欄位已擴充為 varchar(255)，供 ASP.NET Core Identity IdentityV3 格式的 salted、versioned PBKDF2-HMAC-SHA512 雜湊使用。`ym_auth_login_state` 只保存登入鎖定與最近登入時間，不建立另一套角色或帳號。角色/權限值域未在來源字典中定義，API 不自行指定角色。詳見 docs/AUTHENTICATION.md。

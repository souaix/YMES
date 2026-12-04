# GitHub 主檔原型整合

## 目前架構（2026-12-04）

目標是在家用端本機分開執行 Vue Web 與 .NET API，API 透過 SSH tunnel 存取遠端 YMES PostgreSQL 復刻資料庫。使用者已改為停止遠端 YMES Web／API 部署並保留遠端資料庫；三個運行中及 16 個歷史／QA YMES 容器、305 個專屬映像 tag 已移除，HTTPS `/YMES` 與 `/ymes` 均回 404，PostgreSQL 和抽查的其他網站正常。391 張 YMES 表、附件／金鑰 volume、`.env` 和 DB 備份保留，`releases`／`checkpoints` 因含未辨識資料或設定保留；家用本機 Web 曾於 `18749` 啟動，但本機 API、真實 tunnel／資料庫連線尚未接通驗證。路徑契約仍為 `/YMES`、`/YMES/API`，本機代理和 port 以實際設定驗證為準。

2026-12-04 當次觀察：本機 Web 在 `18749` 執行、SSH tunnel 在 `127.0.0.1:15432` 與 `::1:15432` 監聽（PID 6028）；PostgreSQL SSLRequest 收到單位元組回應，僅確認協定端點可達，未送認證或讀寫資料。啟動完整本機 API 並連接可寫遠端 DB 遭自動審查拒絕，理由為真交易測試尚未完成、可能變更正式資料；API 未啟動，真實登入／交易未驗。port 和 PID 隨重啟可能改變。

公司電腦不能連家用 YMES PostgreSQL、不能 SSH，亦不能假設遠端 YMES API 可用；本機 UI 使用 Development Fake API 或明示的頁面合成資料，按鈕與契約一致，未實作端點如實標示。公司端可用時另唯讀 MES 原生 Oracle 的 DDL 與規則；Oracle 是來源，家用 PostgreSQL 是復刻目標。兩端以 GitHub 為程式來源，正常合併，保留彼此未完成工作。本節取代下列歷史整合紀錄中對現行遠端服務的描述。

## 來源

- Repo：souaix/YMES
- 分支：main
- 匯入版本：6fc2e261790e50c80ddce1b06674b210ec9a6636（2026-11-10）
- 來源功能：設備、作業站、物料、流程、產品主檔頁面與 API 契約。

## 整合方式

- web/ 提供 Vue 登入頁、KD 配色、收合式主選單，以及設備、作業站、物料、流程和產品的清單與表單；資料列選取在 Vue 狀態中更新，不重新載入整頁。
- src/YMes.Web/ 保留遷移前的 MVC 原型，不納入目前 UI 部署；src/YMes.Api/ 提供登入 API 與主檔 API。
- 使用者登入後由 API cookie 驗證；Vue 以同源 credential 呼叫 API，不直接連資料庫。
- 公開 Web 路徑維持 /YMES/；API 維持 /YMES/API/。YMES UI 路徑由 Vue 靜態服務提供 SPA fallback；`/YMES/API/*` 轉送到獨立 API 服務。
- 選單依舊系統 Module → Menu Group → Function 呈現三層，分類預設收合；完整 Module/Function 清單由 API 提供，不能只保留設備、作業站、物料、流程、產品五個主檔入口。
- 當時的分工與部署已由上方「目前架構」取代；目前家用端負責本機 API 與遠端資料庫，公司的 UI 使用本機 Fake／合成 API。
- 兩台電腦都以本 repo 為程式來源，UI 與 API 共用 `src/YMes.Contracts/` 契約；專案目標為 .NET 9。
- KD 色票、自適應版面、精簡登入和主選單規則統一記錄於 [DEVELOPMENT_STYLE.md](DEVELOPMENT_STYLE.md)。

## 資料狀態

一般登入使用 "YMES".tblusruserbasis 與既有登入狀態表。主檔控制器依 `IEquipmentRepository` 和 `IMasterDataRepository` 介面工作。Development 可使用記憶體 Fake provider；Production 使用 PostgreSQL provider，支援設備、作業站、物料、流程、產品主檔頁目前提供的查詢與寫入 API。API 的 launch profile 明確開啟 `YMES_LOCAL_DEMO_AUTH`，讓本機預覽可用 `ymes`／`1234` 登入而不連資料庫；此模式只允許 ASP.NET Development 且不允許 production YMES 環境。

公司電腦的本機 UI 將 `/YMES/API` 代理到實際啟動的本機 Development Fake／合成 API，或使用頁面內 DEV 合成資料；不可假設已存在可連線的遠端 YMES API。`VITE_API_PROXY_TARGET` 可在不提交的 `web/.env.local` 設定，帳號、API DTO 和按鈕契約與家用端維持一致。

Fake repository 只用於 Development API 驗證表單與按鈕流程，不複製 PostgreSQL。公司 UI 日常以本機 Fake／合成資料開發；哪些端點可用須以實際程式為準，不能視為正式 PostgreSQL 行為或宣稱當前遠端 API 可用。

Production PostgreSQL provider 將舊 MES 主檔保留在原表，並以 YMES 自有關聯表支援來源 DDL 尚未提供的流程圖與產品關聯：

- `ym_prsprocess_node`、`ym_prsprocess_edge` 保存 YMES 流程圖，避免猜測 `tblprsnodebasis.nodetype` 的舊代碼語意。
- `ym_product_process`、`ym_product_bom` 保存產品頁的流程指派及 BOM；舊表定義未包含對應關聯。

以下為先前整合時的歷史紀錄，不代表目前遠端 Web／API 仍提供服務。Migration `0010_postgres_master_data_api.sql` 建立上述延伸表並授予 `ymes_app` 所需權限；`0011_three_level_master_navigation.sql` 將現有五個模組的分類與功能名稱修正為三層。兩份 migration 已套用遠端，YMES Web/API 已部署；瀏覽器已確認三層選單、圖示、收合側欄及五個主檔清單 API。擴充子表、批次匯入及舊 WinForms 的全部交易規則仍列為後續遷移範圍。

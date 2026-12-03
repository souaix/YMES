# QC217 精確主鍵與共用明細：隔離 PostgreSQL 回歸方案

狀態：**測試設計，尚無可執行測試程式，也尚未建立、連線或操作任何測試資料庫。** 本文件不提供啟動叢集、取得憑證或對現有伺服器執行 DDL 的指令。正式資料及公司端 Oracle 均不可用於測試。

## 來源語意與本次稽核邊界

- 現有 migration `database/migrations/0023_qc217_equipment_inspection.sql` 定義 parent PK 為 `(opno,equipmentno,insptype,inspweek,inspstarttime)`；detail PK 為 `(opno,equipmentno,insptype,qcitemno)`，其中 `qcitemtype` 不在 PK 內。測試需如實使用此鍵結構，避免造出可存在但正式結構不容許的資料。
- `docs/modules/QC/設備品檢管理設定.md`「儲存、狀態與舊程式行為」指定相同三欄的週別／時間共用 detail；Update 替換整組 detail，狀態 0／-1 硬刪任一 parent 時也清掉整組 detail，其他 parent 即使保留也受影響。這是文件明載來源行為；測試不得自行改成「只刪最後一筆 parent 才刪 detail」。狀態 2 刪除為改標 -1，狀態 1 拒絕；其他行為需與候選及來源一起核對。
- 2026-12-04 靜態查得 `Qc217Repository` 以 `ReadCommitted` 執行：Create 先做 reference/detail 驗證，再 `LockSiblingParents`（已存在的同組 parent `FOR UPDATE`）及 `ReadSharedDetails`；Update／Delete／Approve 先只鎖目標 parent，Update 和硬刪再按三欄替換／刪除共用 detail。**這是舊版事實記錄，非核可的最終鎖順序**；取得快照時 repository SHA-256 為 `68201418d78a68322235c44907ff62a53a73cc3fa05823bfdcc7d89839cd5161`，其後工作樹可能變動。
- 鍵正規化、共用明細的跨 parent 併發契約及空組序列化修正仍在設計；本文件中的目標是「不可錯改別組或產生半套混合結果」。不預設未確認的大小寫商業規則或自創正式資料。不得將原鍵精確識別與新增資料的商業輸入正規化混為一談。

## 安全前置條件

只有在允許安全建立全新專用隔離環境、且下列條件全部落實後，才編寫和執行會寫入測試資料的 harness：

1. 使用與正式伺服器完全分離、一次性的本機 PostgreSQL 叢集與專用資料庫；使用獨立低權限測試帳號／一次性憑證，不讀正式設定、正式憑證、正式備份或真實業務列。若無法建立安全環境，保留此待辦，不改為指向其他既有叢集。
2. 建立者事先記錄該專用叢集實際 system identifier、data directory、loopback 地址、唯一埠與 database 名稱，確認均屬測試工作目錄且不是正式叢集；測試採獨立資料夾及獨立帳號，杜絕重用既有環境的預設值。
3. 任何連線前嚴格拒絕非固定 `127.0.0.1`、非事先固定的專用埠與專用 database；不支援從一般環境變數任意覆寫目標。**任何 DDL／DML 前**對 live 連線核對 system identifier、data directory、database、local address、port、使用者、transaction_read_only；任一不符立刻退出，對後續每個併發連線也驗身分。僅靠 database 名稱、loopback 或空 schema 不足以確認隔離。
4. 以真 Repository／Models source-link；若要測 controller／route 另建合成 HTTP host。測試應固定 baseline 與 candidate 的來源 SHA、使用明確編譯模式並逐一 rebuild，執行前驗證來源與編譯模式一致；SHA 只是磁碟來源識別，不單獨證明 DLL bytes。驗證中禁止來源被另一個工作修改。
5. 建立精簡合成 fixture：QC217 主／明細結構與上列 migration 等價；準備僅足以通過真 repository 驗證的假 OP、設備／類型、狀態和不同 QC Item 類型／已核准狀態。權限、schema 與 collation 亦須刻意列明；測試除資料庫自身外不連網路。不可在測試 fixture 中引入沒有來源依據的 FK 或唯一鍵。
6. 取得可重現的併發同步點：每個測試連線獨立 transaction，使用明確 barrier／可觀察 lock 等待並加有限 timeout，必要時透過**測試專用** hook 或 trigger；不得只靠 sleep 判斷先後，不能修改產品的交易邏輯以強行製造結果。測試前後記錄完整父子列與版本，斷言也要涵蓋未被選取的相鄰組。
7. 完成後由測試環境建立者核對同一 live system ID、data directory、埠與 PID，再停止並清理**本人建立**的測試叢集；清理前重新確認絕對路徑，保留測試紀錄但不保留一次性密碼。本任務不啟動或清理叢集。

## 原鍵及共享範圍測試矩陣

所有測試均需具備無歧義 baseline fixture 與不同組 sentinel，對選取鍵及 sentinel 完整父子列取前後快照；以下假鍵非業務資料。

| 測試情境 | 需要確認的結果 |
| --- | --- |
| 建立 `op-a`／`OP-A`、`eq-b`／`EQ-B` 在同檢查類型／週別／時間的獨立原鍵，使用各自不同的 detail | List 返回原始 bytes；以其中一個原鍵查詳情及執行更新、刪除、核准時，另一原鍵的 parent、detail、state、stamp 完全不變。候選若明確拒絕歧義，則須全部不變；不能把請求默默導向另一鍵。 |
| OP、設備原鍵前後空白、字面 `%2F`／斜線、非 ASCII，以及合法 `N/A` 和 30 分鐘時間 | 依實際支持的格式精確 round-trip；拒絕時不可落到可正規化成的另一筆。query route 原始字串綁定需另以真 MVC／瀏覽器／實際代理驗證；此 PG 測試不證明路由。 |
| Update 的 path/body 原鍵只在大小寫、空白、時間上不同；缺漏／null／明確 0 的版本 | 鍵不一致不得寫入；缺漏／null 不可等同明確 0。明確 0 僅在現存版本匹配時允許；stale 版本不得改任何 parent 或 shared detail。Update／Approve 的缺漏由真 MVC 模型綁定再確認，Delete 測 If-Match。資料庫實際 null 與 0 的對待須依核定 CAS 契約分開測。 |
| 同一三欄共享兩筆不同週期 parent，分別有可重辨識的狀態與版本 | Update 一筆後只有目標 parent 的主檔／版本改變，明細按已核定來源語意整組替換；其他 group 的 sentinel 不變。硬刪明確斷言**整組** detail 清除，另一 sibling parent 仍存在，對應 UI 必須提示影響範圍。 |
| 硬刪、更新、核准的中途錯誤；shared detail 替換／讀回或 parent CAS 故意失敗 | 整個 transaction 回滾，parent、siblings、原 detail 與版本皆不變；但若 commit 回應遺失，狀態是未確認，不能僅由客戶端例外宣稱回滾。 |
| 無 parent 但有合成孤兒 detail，執行 Create | 候選策略必須先核定：建議 fail-closed，禁止悄悄把孤兒列與新 detail 混合。若來源或遷移政策採不同策略，測試應明確記載決策，不自行刪資料。 |
| 缺少來源表、無權讀取 OP／設備／detail、read-only 或鎖定失敗 | fail-closed 且任何 parent／detail 未被部分變更；不可把權限失敗視為空表或不存在。 |

## 併發測試與待確認設計

1. **空組雙 Create**：不同週別／時間對相同三欄，分別提交不同 detail，控制雙方都越過最初空檢查。不得最終兩組意圖被靜默合併；依核定策略，一方成功、另一方確認衝突或共享 detail 完全一致後才可接受。檢查最終父子全量集合、兩邊回應及重試狀態。
2. **雙 Update**：兩筆 sibling 各有合法自己的 parent stamp，先取得同一版 shared snapshot，再分別請求不同 detail。若採 shared fingerprint/version，至少過時的一方須明確衝突且不能覆蓋另一方；僅取得 group lock 而不檢查客戶端先前看過的 shared 快照，不能證明避免 stale 覆寫。
3. **Update／硬刪**：兩筆 sibling 交錯，觀察交易順序和最終父子集合；任何結果須等價某個完整序列，並保留文件中的硬刪清整組語意。若其中一方使用過期 shared 版本，依核定契約拒絕；不能出現混合明細或一半交易。
4. **Create／Update、Create／Delete、Approve／Update**：檢查同組 phantom、狀態與詳細資料一致性，以及有／無 workflow 依賴下的 fail-closed 行為。跨不同 group 可並行但不得彼此改寫；雙向順序與重複迭代要有 timeout、lock wait 與死鎖回應檢查。
5. 建議先核定全系統共用鎖協議：同三欄 group 在任何 parent／detail 修改前取得交易級共享 namespace 鎖（需覆蓋空組），多 group 依相同順序取得；再依固定次序取得 parent／detail 行鎖與 reference 鎖。其他會寫入這些表的 writer 必須遵循同一協議。**此順序尚需和跨模組 reference 鎖審核，不能僅憑本方案宣稱無死鎖。** 外部未遵循協議的 writer 也不在保護範圍，需採資料庫約束或另列限制。

目前沒有已確認可安全啟動的專用測試叢集、可控的真 Repository 交易同步點、完整共用版本 API 契約或跨模組鎖順序，因此不提供可執行 DDL、連線程式或預稱測試通過的結果。取得這些前置條件後再實作 harness，並在測試紀錄區分：舊版重現、候選結果、未驗證部分及實際來源 SHA。

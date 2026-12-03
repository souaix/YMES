# QC218 單表建置審查與 QC215 匯入影響測試

此目錄不是 `database/migrations`，不會作為 migration 掃描目錄。`review-only.sql` 在同一交易的建表之前**無條件拒絕**；`rollback.sql` 無條件拒絕自動回退。兩者不是正式發行腳本，不能直接執行正式建表。若未來需要正式操作，必須另行核對當時資料、依賴、權限、備份並獨立審查完整發行方案。

來源：`database/reference/mestest_qc218_tblqcitemprdreasonmap_source_ddl.sql` SHA-256 `5bda5c38416a1d1df6928cd65c8ba8da253ef5d56b1e90a83f4a56a8d2cba41c`；7 欄、PK `(qcitemno, productno, reasonno)`、前三欄必填、其餘可 NULL，未宣告 default、FK 或額外索引。原生 BYTE／CHAR、charset、完整 trigger 清單、DATE 秒精度差異與部署版本仍待確認。共用 `tblqcitemreasonmap` 及 lookup 表不重建；不得直接執行含兩表的 reference。

固定檔案 SHA-256：

- `review-only.sql`：`371197603ae8c4d1da7e139c4824edbe8ee92403d8bb881be7914980438a4300`
- `rollback.sql`：`c8cd2bb8171dc89da251dee61d97ccaf9a1ec07781f411042bfa1b0ab8ac464a`
- `test_review.py`：`5c3e0989cb84d672dbd632852ddd984bf8202f7db8ada9150a66046e98cfe0b7`
- private cleanup `Program.cs`：`4ac01e35ff588d396975013d2d9ba4d1f5654198c5ab6dec0ca892d193be2590`
- private cleanup project `Qc215Impact.csproj`：`0b49f8866267fb420589760fd658bfe26e92596fcb8a61a2e3b75f410a8512b7`
- `full-process/Program.cs`：`f8aa7c73e3ad741d5e70ccf5ec3060f44c5325c313166c925feae4de55fe2600`
- `full-process/Qc215FullHttp.csproj`：`aba78358901a0fd3129897e74e006dcd19c4970e4609613bf9cd6eb2ac977138`

此目錄的 `.gitattributes` 將 SQL 設為 `text eol=lf`，避免 Windows 自動換行改變固定 hash。以獨立暫存 Git repository、`core.autocrlf=true`，將其 HEAD checkout 至空目錄後，兩個 SQL 的位元組及 SHA 與上述一致；這是隔離 fixture 的 checkout 驗證，不是專案完整 clone 驗證。

上述非 SQL 檔案的 SHA 是測試當次工作樹的位元組紀錄；這些檔案未固定 checkout 換行，不同 Git 設定可能產生不同 SHA，不能僅憑它們推定編譯產物或執行版本相同。SQL 固定 SHA 與測試程式的拒絕檢查仍維持不變。

## 本機隔離驗證

僅對新建、一次性 PostgreSQL 14／UTF8／C locale，限定 `127.0.0.1:15583`、database `ymes`、測試目錄 `D:/YMes/.tools/pg14-local-qa-20261202/qc218-product-reason-qa/data` 執行。測試程式在合成 DDL/DML 前核 system ID、資料目錄、DB、port 和 loopback，拒絕已知正式 ID；必須先人工建立全新隔離叢集及一次性憑證。測後另行核 live 身分及路徑、停止並清理；不要對既有或正式叢集執行。

`test_review.py` 先核 `review-only.sql` SHA，驗原檔在 `psql ON_ERROR_STOP` 開啟與關閉兩種情況均不建表；只在記憶體 QA 副本移除單一固定拒絕行，並且只替換 port、data directory、system ID 三個身分值。驗身分拒絕、跨 schema 表及 PK alias、意外 default ACL 整交易回滾、7 欄／PK／零 default／無 app 表權、重跑保留 OID、disabled rollback 保留表。安全檢查依賴 Python assertions，最終版加入拒絕 `python -O` 並已單獨驗證；此單行 guard 變更後尚未重跑完整 PG，前版 PG 行為已驗。沒有對正式資料庫執行。

`Program.cs` source-link 真 `Qc215Repository.DeleteExistingItem`，在合成表與角色上測：可選表缺失時 cleanup 成功；表存在而未授權時發生 SQLSTATE **42501**，外層測試交易 rollback 保留舊列；僅授測試角色 DELETE 仍 42501；加測試表 `SELECT(qcitemno)` 後成功。此 private 方法測試的 harness transaction 是 READ COMMITTED，並非完整匯入流程。

`full-process/Program.cs` 另 source-link 真 `Qc215Controller`／repository，在 loopback 真 MVC host、假身分與手工建立的最小合成依賴表上，執行完整 `Process` 和其 SERIALIZABLE 交易：

- 目標表無權限：HTTP 200、失敗列含資料庫操作失敗訊息，主資料原值、子資料與對應資料保留。
- 僅授目標表 DELETE：仍 HTTP 200 失敗列，資料保留。
- 僅對**合成測試角色與合成表**加 DELETE 及欄級 `SELECT(qcitemno)`：HTTP 200 成功列，測試主資料完成替換。
- 撤銷兩項測試權限且目標表為空：仍 HTTP 200 失敗列，主子資料保留；空表本身不能避免權限檢查。

兩個測試專案 build 0 warnings／errors，均使用工作樹 source link；on-disk SHA 及 source link 本身不證明 DLL 位元組來源。`Qc215Repository.cs` on-disk SHA `997f00b14cd580091eddcf77ba061dd1b10c814441733ae34b171edf63ddea46`、`Qc215Controller.cs` `54eaa1d61b8e5b382292d5f8a2369d6795271f8a40fd1e1bdeb860807f281d17`；未驗真 Cookie、Function／資料範圍 ACL、代表性實際 schema／其他資料或正式 HTTP。測試後核 ID／DB／data directory／port 與路徑、無 reparse，叢集及一次性憑證已移除，15583 無 listener。

## 正式現況與授權決策待審

2026-12-03 僅 SSH READ ONLY catalog：`ymes`／5432 的 system ID 與既有紀錄一致，目標表及 PK 名稱的同名／去底線等價 relation/type 在全 schema 均未見；`YMES` owner 為 postgres、app 有 schema USAGE、schema-specific table default ACL 記錄數為 0（未以此推論 global defaults）。表不存在，無法查其現有表權限。未讀業務列或修改遠端。

執行中 `ymes-api:current` image `sha256:803e9dd7349f50dbde9b1e82afb8acbf4ad18ce36cf13851da44efbc91334fb9`、`/app/YMes.Api.dll` SHA-256 `cc813300e2d4a5799d44ee953bce7b4f6b764bbd9c8efd2e7b0fe9c33cf59f80`，與既有 RT310 發行紀錄吻合。唯讀取得同 SHA 組件副本，以 PE metadata／IL 檢視 `Qc215Repository.DeleteExistingItem`，可見 `tblqcitemprdreasonmap`、`TableExists`、條件分支與 `DELETE FROM "YMES".`／`ExecuteNonQuery`；本機副本已刪除。這證明部署 DLL 具有該可選表刪除分支，不能證明完整 DLL 與目前源碼逐位元綁定，亦非正式匯入實測。

**建表決策須先解決 QC215。** 即使建立空表，也可能使既有覆寫匯入回失敗列。對此單一 cleanup SQL，合成測試觀察到表級 DELETE 加 `SELECT(qcitemno)` 足以通過；但在共享 app role 上表級 DELETE 可刪除該表任意列，欄級 SELECT 也不是行範圍 ACL，不能將此直接視為可接受的正式授權。建議先由權限 owner 決定是否應以專用受限 DB 角色／服務隔離此交易、如何限制操作範圍，以及舊 QC215 版本與其他 writer 的相容性；任何 grant、程式改造、preflight／備份／postverify 與回退均需獨立審查，未核准前維持 review-only。

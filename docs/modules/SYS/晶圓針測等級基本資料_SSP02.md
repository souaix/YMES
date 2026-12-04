# SYS SSP02 晶圓針測等級基本資料（P_CP BIN BASIS）

## 2026-12-04 共用表結構補查

- 在 `MESTEST` 指定 owner 與目前帳號可見範圍，取得 [TBL_CPSYSBIN](../../../database/reference/mestest_officepc_20261204_spc/oracle_MESTEST_TBL_CPSYSBIN_metadata.json) 的原生 TABLE／INDEX DDL、欄位、約束、索引、trigger 與來源字元集字典；各表可見一個 index、無可見 trigger／FK。未讀業務列、未執行 DDL／DML或連 PostgreSQL。
- 此為測試環境結構快照，實際部署版本、執行連線及目標 catalog／migration／權限仍待核。舊缺件敘述反映當時狀態；不據快照猜建或直接執行正式 schema。


## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 在本次帳號可見範圍取得 Oracle 原生 TABLE DDL 及字典結果：[TBL_CPWIPWAFERBINSUMMARY](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_TBL_CPWIPWAFERBINSUMMARY_metadata.json)。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


更新：2026-12-02。FunctionKey：`function:SYS:P_CP BIN BASIS`；Form：`frmSYSCPBinBasis`；ExecutionFile：`SS_P_CPBINBASIS.DLL`。

## 來源與核對範圍

- Form 與 inline Designer：`D:/iMES/CSiMES/IC_CP_PKG/MESWin_IC_CP_PKG/SYS/SS_P_CPBinBasis/frmSYSCPBinBasis.vb`。
- 新增／編輯定義視窗與 inline Designer：同目錄 `frmSYSCPBinBasis_Def.vb`。
- Service：`D:/iMES/CSiMES/IC_CP_PKG/wsIC_CP_PKG/wsSYS/wsSYS.cs` 的 `AddCPSYSBin`、`LoadCPSYSBin`、`EditCPSYSBin`、`DelCPSYSBin`。
- Core：Load／Delete 由 `D:/iMES/CSiMES/IC_CP_PKG/MEStc_IC_CP_PKG/tcSYS/clsSYSEng.cs` 執行；Add／Edit 由 `D:/iMES/CSiMES/IC_CP_PKG/MEStc_P_Basis_UPD/clsP_Basis_UPD.cs` 執行。
- Runtime consumer：`D:/iMES/CSiMES/IC_CP_PKG/MEStc_IC_CP_PKG/tcWIP/clsLot.cs` 查 `TBL_CPSYSBIN.BinNo`，用它判定 Wafer Bin Summary 哪些動態 Bin 欄位要保留／顯示。
- 業務表為 `TBL_CPSYSBIN`。repo 的 `database/reference/` 與 migration 沒有可核實的同版 DDL；WPP04 規格也將 `tbl_CPSYSBin` DDL 列為缺件。桌機沒有受保護 Oracle profile，本輪未 live 查 MESTEST；不推測欄位長度、constraint、index、trigger 或 CREATE SQL。

## WinForms 操作與欄位

- 主畫面以 BinNo 為搜尋欄位，載入資料後按 `BinOrder` 升冪排序。Grid 顯示 BinNo、BinOrder、Creator、CreateDate、Reviser、ReviseDate；其餘回傳欄位隱藏，包含 DataStamp。
- Add 開空白定義視窗；Edit 對目前 Bin 載入資料並鎖定 BinNo，只能改 BinOrder；Copy 載入目前 BinNo／BinOrder 當範本，但走 Add，可輸入新 BinNo。Confirm 儲存並關閉，Apply 儲存後留在視窗。
- BinNo 儲存前轉大寫，第一碼須為英文字母，第四碼起需可通過 VB `IsNumeric`。按 Enter 時若 suffix 有效，會將第四碼起帶入 BinOrder。來源未設定可見的 BinNo MaxLength；表欄位長度需依原生 DDL 核實。
- BinOrder 使用 NumericUpDown，最大值 99999，未見另設最小值（WinForms 預設為 0）。
- Form 原本有以 IssueState=Unfrozen 限制編輯的檢查，但目前程式已註解該檢查，註解說明是資料表欄位不符；現行 Edit 不會套此限制。
- Delete 可多選，先確認再逐筆呼叫刪除；一筆失敗即停止，先前成功列不會回復，成功過的列會觸發 reload。Delete Core 只按 BinNo 刪除，Form 未檢查歷史／使用中引用。

## Service／Core 行為與風險

- `LoadCPSYSBin` 將選填 BinNo、BinOrder 條件交給 package Core；Form 透過共用查詢條件元件傳入搜尋條件，回傳整張 `TBL_CPSYSBIN` schema／資料，再於前端按 BinOrder 排序。
- Add Core 寫 BinNo、BinOrder，Service 另傳 Creator、CreateDate。Edit Core 只更新 BinOrder、Reviser、ReviseDate，並遞增 DataStamp；WHERE 使用 BinNo 和畫面帶入的預期 DataStamp，呼叫 `ExecuteSQLNoneQuery(..., 1, true)`。helper 對零筆／多筆更新的實際錯誤語意需家用端另核。
- Delete Core 以 `DELETE FROM TBL_CPSYSBIN WHERE BinNo=...` 執行，未使用 DataStamp，也未見引用檢查。Add／Edit／Delete 的 SQL 以字串拼接。Form 只確認第一碼字母及第四碼後可解析數字，未限制中間兩碼字元；來源 SQL 注入／quoted identifier 與資料長度驗證需在新 API 強化。
- Service 成功時記 EventLog、失敗時記 ErrorLog；Add／Edit 經 P_Basis_UPD，Load／Delete 經 package clsSYSEng。批次刪除是多次獨立服務呼叫，不是一個整批原子交易。
- `clsLot` 用 `TBL_CPSYSBIN.BinNo` 對照 `TBL_CPWIPWAFERBINSUMMARY` 的 Bin 欄名。刪除 Bin master 可能令舊摘要欄位不再被識別，家用端需先查部署版引用與歷史保留規則，再決定刪除守門或改為停用。

## Vue DEV 假資料

- `web/src/components/CpSysBinBasisDevPreview.vue` 掛於 `function:SYS:P_CP BIN BASIS`，提供 BinNo 查詢、BinOrder 排序、單筆選取、多選刪除、Add／Edit／Copy、Apply／Confirm、DataStamp 更新展示和本機操作紀錄。
- 合成資料只含 Grid 顯示欄位及 DataStamp。驗證模擬來源的首碼／數字 suffix／BinOrder 限制；為避免 mock row key 衝突，DEV 另將重複 BinNo 擋下，但原生唯一性仍待 DDL 證實。VB `IsNumeric` 的完整地區格式語意未在 JS 精確重現。
- 刪除 mock 逐筆執行並呈現來源非原子提示，不模擬不存在於已讀來源的使用量守門，也不觸碰 `TBL_CPSYSBIN` 或其他 Bin 欄位。無 Service、Oracle、PostgreSQL 或正式 API 連線。
- 公司端交付時未執行 build、test 或 browser；完成靜態檢閱及 `git diff --check`。

## 家用端 API／schema handoff

- 先取得部署同版 `TBL_CPSYSBIN` Oracle 原生 DDL／dictionary：完整欄位型別、VARCHAR2 BYTE／CHAR、nullable／default、PK／UK／FK、索引、trigger（含明確零筆結果）及字元集。再唯讀比對 YMES 全 schema、migration、indexes、grants、writers 和引用端，確認有無同名或等價表；已有即沿用。沒有來源 DDL 時不建立 CREATE-only。
- 建議 API 提供 BinNo／BinOrder 有界查詢、單筆新增、以 BinNo + expected DataStamp 更新 BinOrder、單筆刪除及多筆刪除結果。參數化 SQL、服務端驗證 BinNo 格式／欄長／唯一性，更新須回報 stale DataStamp；批次刪除需明確回傳逐筆成功／失敗，或採全批交易並先確認業務是否允許。
- 在開放刪除前，核對 `TBL_CPSYSBIN` 與 wafer summary／歷史讀取的實際關聯及保留政策；若 BinNo 被歷史資料使用，考慮受控停用或明確的歷史顯示策略，不直接沿用無守門硬刪除。
- 公司端未連 PostgreSQL、未做 schema／migration／正式 API。家用端依同版 DDL 與 live catalog 決定是否需 CREATE-only，並保留權限最小化與部署後驗證。

## 家用 DEV 畫面保護（2026-12-03）

切換帳號或離開開發區時重置合成資料、查詢、選取、草稿、視窗及本機操作紀錄。查詢條件輸入變更時清除選取並暫停列操作；新增或複製結果不符合目前篩選時不選取隱藏列。單筆編輯與複製只使用可見的明確選取列，儲存前重驗合成來源快照。

刪除確認顯示所選 BinNo，固定目標與版本快照並在執行前重驗；modal 開啟時背景 inert。新增／複製 Apply 後轉為同一筆 Edit，以免後續 Apply 重複新增。這是 DEV 記憶體中的保護，不代表正式主鍵、刪除引用或交易語意已確認。

單元件 `vue-tsc --noEmit` 通過；隔離 app-browser 與獨立複審尚待完成。正式 API、資料庫及來源 DDL 未驗證。

## 家用端 app-browser 隔離測試（2026-12-03）

在禁止 API 的合成資料 Vue host 測試元件 SHA-256 `8106c2e4653b3ecae00fefce281168da35e509cb2dfb0935f284f8d4815a65dc`：選 BIN001 後修改查詢條件會清空選擇並停用操作；查詢 BIN001 後新增 GLD123，Apply 轉為編輯且 BinNo 鎖定，再改 BinOrder 並 Apply 時 DataStamp 遞增為 1；關閉後篩選結果仍只顯示 BIN001 且無選取。刪除確認顯示目標 BIN001，取消後切換使用者回復初始 5 筆；關閉 DEV 顯示限制。僅驗以上合成操作，未連正式 API／資料庫，其餘情境仍待測。

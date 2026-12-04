# CUSRECEIVE 收料來源盤點

## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 下可見資料表及欄位查詢均為零筆、GET_DDL 為 ORA-31603：[XX_TBLINVCUSRECEIVE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVCUSRECEIVE_metadata.json)、[XX_TBLINVWAFERBANK_INK](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVWAFERBANK_INK_metadata.json)。此結果不能證明其他 owner 不存在或排除權限限制；仍須確認正確 owner／環境或補足權限。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


## 清冊資訊

- Inventory row: `CUSRECEIVE`／「收料」／原物料倉／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL.dll`；沒有 FunctionKey。

## 本機搜尋結果

- 以 PowerShell 遞迴檔名搜尋 `D:\TP-iMes` 與 `D:\iMES`，沒有找到名稱包含 `CUSReceive` 的原始碼、專案檔或 DLL；因此也沒有可核對的 Form／Designer、Service／Core 或部署 binary。
- 另以來源內容搜尋 `D:\TP-iMes\DEV_SILVA\STD\MESWin`、`MESws_STD`、`MESkc` 的 `.vb`／`.cs`／專案檔，沒有找到 `CUSRECEIVE`／`frmIV_CUSReceive_THEIL`。
- 2026-12-03 Git 路徑複查：在 CSiMES／THEIL 的所有本機 refs 以 `git log --all --full-history --name-only` 查詢 `CUSReceive`／`CUSRECEIVE`／`frmIV_CUSReceive_THEIL`／`IV_CUSReceive_THEIL` 等路徑，沒有精確命中。另在兩份目前 `Customer\Production` 樹以 `XX_TBLINVCUSRECEIVE`、`frm.*CUS.*Receive`、`CustomerReceive` 等符號做窄範圍原始碼搜尋，無結果。通用 `Receive`／`Receipt` 路徑歷史只有無關的外包收料流程及 receiver DLL。另一次針對 `frmIV_CUSReceive_THEIL` 的 `git log -S` 內容搜尋耗時過久而中止，不能據此宣稱所有可能以其他名稱命名的來源都不存在；目前仍未找到可核對的直接 Form／Service／Core 或部署 DLL。
- 因缺少直接來源，沒有以其他「收料」或原物料入庫 Form 推測畫面、欄位、狀態、表名、DDL 或 API，也沒有新增 Vue 假頁。

## 後續

- 如取得 `IV_CUSReceive_THEIL.dll` 或對應同版原始碼，需先確認它是否為獨立收料頁、由何種外部流程呼叫，以及實際 Service／Core 交易後再復刻。
- 本項因沒有可核對來源而暫不仿製；需取得該 Form／DLL 或找到其他命名的同版來源後才能補做。PM099 與 PM `PM_ACCPLAN` 均已完成；全清冊 route／spec 盤點沒有找出其他有來源而缺 DEV 頁面的業務功能。公司端只做來源、DEV 與規格 handoff，不連 PostgreSQL、不做正式 API/schema；整套 YMES 的正式 API/schema／migration／部署仍由家用端依待辦接手。

## 2026-12-03 全庫補充搜尋

- 再以 Form／DLL／功能名稱及 `Receive`／`Receipt` 等變體掃描 CSiMES、THEIL、DEV_SILVA 的來源路徑與程式內容，仍未找到清冊指定的 `frmIV_CUSReceive_THEIL`、`IV_CUSReceive_THEIL.dll` 或可確認同版的替代 Form／Service／Core。
- 搜到的 `Industry_Base/MESWin_Industry_Base/INV/IV_B_WaferReceiving` 對應另一筆清冊功能 IVB01「來料庫房管理」（`frmINVWaferReceiving`／`IV_B_WAFERRECEIVING.DLL`），它管理一般原料庫存、Vendor AutoLoader 匯入與庫存刪除，與 CUSRECEIVE 獨立。既有 [IVB01 規格](來料庫房管理_IVB01.md) 已記錄其來源；不可用它推測 CUSRECEIVE 的畫面或交易。
- 因此公司端目前沒有可安全仿製的 CUSRECEIVE 來源。待同版 Form／DLL／Service／Core 到位後再開發；在此之前不新增假頁或猜測 schema。

## 2026-12-03 全機與額外 clone 搜尋

- 擴大掃描 C:／D: 可讀的程式與使用者目錄、D:\FileHistory、回收桶、隱藏／忽略來源目錄及已知的部署目錄；對 `.vb`／`.cs`／專案檔搜尋 Form 名、FunctionNo、客製表名、英文 Receive／Receipt 與中文「客戶收料／來料」等變體。L:／S: 映射磁碟當時沒有可讀項目。未找到 CUSRECEIVE 的直接 Form／Service／Core 或 DLL。
- 找到額外的 `C:\Users\User\Documents\Codex\2026-11-18\https-gitlab-theil-com-mes-imes\work\CSiMES-clone`，檢查其 22 個本地／遠端 refs、目前內容與路徑歷史。`XX_TBLINVCUSRECEIVE` 僅出現在 `MEStc_THEIL_Acer.clsProduct.LoadCustomerBIN`，與 `XX_TBLINVWAFERBANK_INK` 聯查客戶 DEVICE 的 BIN 選項；沒有 `frmIV_CUSReceive_THEIL`、收料 Form 或對應 Service。這與已完成的 PDCUSTOMERDEVICE 規格一致，不是 CUSRECEIVE 畫面。
- 回收桶另有完整 THEIL clone ZIP；只讀列出檔案並將其中 `.git` 暫解到 Temp，檢查 60 個 refs、目前內容及歷史後，仍沒有指定 Form／DLL／客製表名或其他客戶收料來源。寬鬆搜尋只命中標準 `tblINVWaferReceiving` 的舊註解；Temp 副本已刪除，回收桶原檔未動。
- 經此輪擴大搜尋，先前「可能只是放在其他目錄」的線索已涵蓋到替代 CSiMES clone、回收桶 THEIL clone、Windows File History 及可讀的程式／使用者目錄；目前仍需部署同版 `frmIV_CUSReceive_THEIL`／DLL 或可確認同版的其他 Form／Service／Core 才能實作。不能把 `LoadCustomerBIN` 對歷史收料表的查詢誤當成收料交易功能。

# PDCUSTOMERDEVICE 客戶 DEVICE 維護

## 2026-12-04 MESTEST 結構查核補記

- 指定 owner `MESTEST` 下可見資料表及欄位查詢均為零筆、GET_DDL 為 ORA-31603：[XX_TBLINVCUSRECEIVE](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVCUSRECEIVE_metadata.json)、[XX_TBLINVWAFERBANK_INK](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLINVWAFERBANK_INK_metadata.json)、[XX_TBLPRDCUSDEVICE_BIN](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPRDCUSDEVICE_BIN_metadata.json)、[XX_TBLPRDCUSDEVICE_M](../../../database/reference/mestest_officepc_20261204/oracle_MESTEST_XX_TBLPRDCUSDEVICE_M_metadata.json)。此結果不能證明其他 owner 不存在或排除權限限制；仍須確認正確 owner／環境或補足權限。
- 以上僅為此次 MESTEST 可見範圍之結構快照，尚未證實與實際部署版一致；原文較早的「未取得」敘述反映當時狀態。其餘未涵蓋物件、行為／交易契約及部署版核對仍待處理；不得據此推定正式 schema 或完成整體待辦。


## 家用端 catalog 盤點

- PPK／SSH 在 `ymes`／5432／system ID `7483802566828922547` 唯讀查全 schema：`XX_tblPRDCusDevice_M`、`XX_tblPRDCusDevice_BIN`、`XX_TBLINVCUSRECEIVE` 與 `XX_TBLINVWAFERBANK_INK` 均無同名或去底線等價 relation／type；來源 DDL／metadata 缺件已列公司端待辦。
- `"YMES".tblmtlmaterialbasis`（110 欄，PK materialno）、`tblmtlmaterialproperty`（11 欄，PK material／propertyno）、`tblentcustomerbasis`（41 欄，PK customerno）已存在，owner postgres，app 表級 CRUD 均有；不重建這些表。只核 metadata，未讀業務資料，亦未逐欄比對 Oracle、核 SAP lookup、實際 join 或正式功能／資料權限。

## 家用端 DEV 候選驗證

- 候選 `d6059cae63b480f051eeac6878ceca38b276f047d5edef9bcdff39121dc4779a` 修正複合鍵、身份／環境切換、篩選與多選、主子目標快照、未存草稿與數量轉換。局部 vue-tsc、獨立靜態複審與 [24 項合成 Vue setup 測試](../../../tests/isolated/customer-device-memory/README.md) 通過。
- 2026-12-04 app-browser 於隔離合成站操作：多選停用編輯、取消選擇後目標正確、篩選清除選取、刪除合成 B 保留隱藏 A、BIN 刪除確認可取消、身分切換關閉並清除草稿及關 DEV 停用。另驗合成主檔與 BIN 新增、修改儲存，放棄 BIN 草稿時取消保留編輯，確認放棄後原有數量不變。仍需完整 App 驗證；頁內 inert 不涵蓋 App 側欄，真登入、正式 API、資料庫與功能權限尚未驗證。

## 清冊識別與完成狀態

- FunctionNo：`PDCUSTOMERDEVICE`；功能名稱「客戶DEVICE」；FormName `frmCustomerDevice`；ExecutionFile `PD_CustomerDevice_THEIL_BU1.dll`。
- 清冊標示「未掛入 MenuItem」。Vue DEV 提供獨立預覽路徑 `/YMES/PRD/CustomerDevice`，沒有加入 MES 左側選單。
- 公司端已完成來源核對、DEV 假資料互動與家用端 handoff。未連 YMES PostgreSQL、未實作正式 API/schema/migration。

## WinForms／Service／Core 來源

核對來源為本機 `D:\iMES\CSiMES` Git 歷史提交 `31c529dcf2f232f084a160c51548e8a0a5cb417e`（2026-10-19）：

- Form／Designer：`Customer/Production/MESWin/PRD/PD_CustomerDevice_THEIL_BU1/frmCustomerDevice.vb`、`frmCustomerDeviceDef.vb`、`frmCustomerDeviceBIN.vb` 及各 `.resx`。
- Service：`Customer/Production/wsTHEIL_Acer/wsPRD/wsPRD.cs`，公開 `Add/Edit/Del/LoadCusDevice_M`、`Add/Edit/Del/LoadCusDevice_BIN`、`LoadTHProduct`、`LoadGETSAPS4ZSDT001`、`LoadCustomerBIN`，解析 XML 請求後委派 Core。
- Core：`Customer/Production/MEStc_THEIL_Acer/tcPRD/clsProduct.cs`，實作客戶 DEVICE、BIN 資料讀寫與查詢 SQL。
- 同提交含 `PD_CustomerDevice_THEIL_BU1.vbproj` 和部署 DLL `Customer/Production/MESClient/PD_CustomerDevice_THEIL_BU1.dll`；Form、Service、Core 與清冊 ExecutionFile 對應一致。

先前文件只記錄當時工作樹和另一個 clone 找不到檔案；擴查 `CSiMES` Git 歷史後已找到來源。這份規格取代舊的「來源缺席」結論。

## 原生畫面與操作

主 Form 有上下兩個 UltraGrid。啟動時呼叫 `LoadCusDevice_M`；選取主檔後用 CustomerNo、CusProductNo、CusProductVer、ProductNo 載入對應 BIN 明細。主檔可新增、修改、多選刪除；列上另有 `Query TH Product`，依所選 GroupDevice 查 Material 清單。主檔沒有 Copy 按鈕。BIN 明細可新增、修改、多選刪除及複製；修改時 Bin_No 鎖定。

主檔識別鍵為 `(CustomerNo, CusProductNo, CusProductVer, ProductNo)`。新增／修改必填四鍵；Status 以 `1=啟用`、`0=不啟用` 儲存。Customer 選取呼叫 `wsENT.LoadCustomerBasis`；選取 Customer 後會清空先前客戶產品衍生值。客戶產品選取呼叫 `THEIL_Acer.wsPRD.LoadGETSAPS4ZSDT001(CustomerNo)`，其 Core 經 SAP API 設定查客戶料號；Form 將 `KDMAT`、`ZCUSTVER`、`MATNR` 分別帶入 CusProductNo、CusProductVer、ProductNo，並將 `ZDEVICE` 帶入 GroupDevice 及 Device、`ZFG_CODE` 帶入 FGCode、`ZCUS_DEVICE_PROCESS` 帶入 CusDeviceProcess、`ZCU_DEVICE_WIPPNCODE` 帶入 CU_Device_WIPPNCode。修改模式隱藏兩個 lookup 按鈕並保留識別鍵。

| 原生資料欄位 | DEV 欄位／規則 |
| --- | --- |
| CustomerNo、CusProductNo、CusProductVer、ProductNo | 主檔四鍵，必填 |
| CusDevice_Desc、CusDevice_Spec、Country、Source_Device | 客戶 DEVICE 描述、規格、國別、來源 DEVICE |
| GroupDevice、FGCode、CPCode、Device、CusDeviceProcess、CU_Device_WIPPNCode | 封測／製程相關 DEVICE 屬性 |
| Status | `1` 啟用、`0` 不啟用 |
| Creator、CreateDate | 新增時由登入者與系統時間寫入；修改保留建立資訊 |

BIN 明細識別欄位 `DataSerial` 由 WinForms 新增／複製時以時間字串產生，並沿用主檔四鍵。資料欄位：

| 欄位 | 原生行為 |
| --- | --- |
| Bin_No、Bin_Type | BIN 編號必填；良品／不良品 |
| Lotpack_Type | 必填：好壞品分開整、好壞品一起整、不受限制 |
| Cassette_Color、Pkg_Kind | 選填；顏色為黑色／白色；包裝方式有 CASSETTE、SINGLE BOX、OTHER、SPECIAL DEFINE、TRAY |
| Frame_Qty、Frame_Size | 數量與尺寸；Frame_Size 必填，選項 0、6、8、12 |
| Label_Remark、Special_Label、TargetDevice | 標籤備註、特殊標籤、目標 DEVICE |
| Creator、CreateDate | 新增／複製時由登入者與系統時間產生 |

`LoadCustomerBIN` 以 CustomerNo、CusProductNo、CusProductVer 查詢歷史收料的 BINNUM，另固定附加 `NONE`。來源 SQL 連接 `XX_TBLINVCUSRECEIVE` 與 `XX_TBLINVWAFERBANK_INK`。`LoadTHProduct` 以 `tblMTLMaterialProperty.PropertyNo='MTL_P_GROUPDEVICE'` 和選取的 GroupDevice 篩選物料，回傳 MaterialNo、MaterialType、MaterialName、MaterialSpec、Description。

## Core 資料物件與寫入行為

Core 明確使用以下物件；名稱和欄位由來源 SQL 確認，仍需同版 Oracle metadata 確認資料型別、長度、nullable、default、PK、索引與 owner：

- `XX_tblPRDCusDevice_M`：主檔；四鍵如上，另含 `Status`、描述／規格／Device 屬性、`Creator`、`CreateDate`。
- `XX_tblPRDCusDevice_BIN`：BIN 明細；`DataSerial`、主檔四鍵、BIN／包裝欄位、`Creator`、`CreateDate`。
- `tblMTLMaterialBasis`、`tblMTLMaterialProperty`：TH Product 查詢參照。
- `XX_TBLINVCUSRECEIVE`、`XX_TBLINVWAFERBANK_INK`：BINNUM 查詢參照。

`DelCusDevice_M` 將主檔刪除和該四鍵下 BIN 刪除放入同一個 `CollectionSQL` 呼叫。家用端應以單一交易實作，先驗證主檔鍵並回報 affected rows；不可依前端傳入任意 SQL/XML 條件。來源 Core 以字串拼接 SQL，正式 API 必須改用參數化查詢。表名含 `XX_` 客製前綴；不得以標準同名產品表替代。

來源直接可確認的主檔欄位：

```text
CustomerNo, CusProductNo, CusProductVer, ProductNo, Status,
CusDevice_Desc, CusDevice_Spec, Country, Source_Device, Creator, CreateDate,
GroupDevice, FGCode, Device, CusDeviceProcess, CU_Device_WIPPNCode, CPCode
```

來源直接可確認的 BIN 欄位：

```text
DataSerial, CustomerNo, CusProductNo, CusProductVer, ProductNo, Bin_No,
Bin_Type, LotPack_Type, Cassette_Color, Pkg_Kind, Frame_Qty, Frame_Size,
Label_Remark, Special_Label, Creator, CreateDate, TargetDevice
```

## Vue DEV 預覽

- 元件：`web/src/components/CustomerDeviceMaster.vue`；直接路徑 `/YMES/PRD/CustomerDevice`。原功能未掛入 MenuItem，因此只做獨立 DEV 預覽，不增加正式選單項目。
- 兩個可選取／篩選的 Grid；依主檔選取切換 BIN 明細。支援主檔新增／修改／多筆刪除、BIN 新增／修改／複製／多筆刪除、Customer／客戶料號／BIN／TH Product lookup、必填和數量驗證。
- 預覽資料全部以 `DEV-` 標識並只存目前頁面記憶體；不呼叫 HTTP、Service、Oracle、PostgreSQL 或檔案系統。
- 多選刪除依每個被選取的主檔鍵刪除；來源 WinForms 主檔刪除迴圈重複使用啟動時 ActiveRow 的四鍵，DEV 改用逐筆被選鍵，避免重複送出同一筆。BIN 刪除沿用來源逐筆 DataSerial 模式。

## 家用端 API／schema handoff

建議依 YMES 既有命名與授權模式落地，以下是契約需求，不是已實作端點：

1. 主檔清單：以四鍵、CustomerNo、CusProductNo、Device／GroupDevice、Status 等選填條件查詢；提供穩定排序與分頁。
2. 主檔新增／修改／刪除：DTO 僅允許上列欄位；四鍵不可在一般修改中變更。刪除主檔時以交易一併刪除其 BIN rows；檢查 row version／資料戳若正式表有此欄位。
3. BIN 清單：以主檔四鍵查明細；新增／修改／刪除以 DataSerial 定位。新增／複製由 server 產生唯一 ID，不能以時間字串充當唯一性保證。修改時鎖定 Bin_No 與父鍵。
4. Lookup：CustomerBasis 使用既有客戶服務；SAP 客戶料號需界定 ERP API 授權、timeout、快取與可用欄位；BINNUM lookup 參照既有收料表並保留 `NONE`；TH Product 依 GroupDevice 參照物料主檔／屬性。
5. 驗證：Bin_No、Lotpack_Type、Frame_Qty、Frame_Size 必填；Frame_Qty 為非負整數；Bin_Type 限良品／不良品；Cassette_Color、Pkg_Kind 可空。建立 API 的參數化、資料授權、交易與併發策略。

目前桌機既定受保護 Oracle profile／attachment 不存在，沒有執行 MESTEST 查詢；僅從 Core SQL 得知表名和欄位，未猜測欄位型別或建立 Oracle／PostgreSQL CREATE SQL。家用端先對照既有資料庫 migration/live schema，並取得同版 MESTEST DDL／metadata 後再產生 CREATE-only 差異。公司端不得連 PostgreSQL 或代做正式 API。

## 下一步

- 家用端：核對四張客製／參照表在 live YMES schema 的實際結構與權限，取得 Oracle metadata 後決定是否需要 migration；實作受限 lookup 與交易式主／明細 API。
- 公司端：依 `docs/MES_MENU_FUNCTION_INVENTORY.md` 接續尚未復刻功能；`PDCUSTOMERDEVICE` 已完成，公司端接續盤點 `CUSRECEIVE` 是否也可從 CSiMES Git 歷史找到來源。

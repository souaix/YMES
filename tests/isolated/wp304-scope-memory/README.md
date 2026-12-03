# WP304 身分／環境切換合成測試

在 repo 根目錄，以已安裝的 `web/node_modules` 執行：

```powershell
node tests/isolated/wp304-scope-memory/test.cjs
node web/node_modules/vue-tsc/bin/vue-tsc.js --noEmit -p tests/isolated/wp304-scope-memory/tsconfig.json
```

測試以 Vue SFC compiler 編譯本 checkout 的真元件 setup，以記憶體 renderer、假 localStorage、假 fetch 與合成資料驗證，不連網或資料庫。假 fetch 只接受 `https://wp304.synthetic/`，不是真 HTTP。程式先核元件 bytes SHA-256 `7ebab929094a911498631fa4a9e28d1370f5d7867355f7acae83ffa94e0ba065`，該值不證明編譯資產或部署版本。

修前 CRLF 元件 SHA `65e8d7c288351a8a00b8c70302eed24435fd9934fb9b0257c212a20e99678129` 的 `baseline.cjs` 已執行：DEV 查出假列切正式仍顯示；QA-A 的延遲結果在切 QA-B 後仍回填。baseline 僅在相同來源 bytes 的隔離 checkout 可重跑，不應覆寫現有工作樹。

修後 15 項合成檢查涵蓋 DEV／正式切換清結果與條件、身分／API base 變更及同一微任務的舊成功／錯誤、條件改變清結果及使在途查詢失效、設備編號正規化後正常查詢與 DEV fixture、picker 關閉／身分變動時的遲到結果，以及卸載。單元件型檢通過。此測試未渲染真 DOM 或驗 browser、完整 App／cookie、真 HTTP、正式 DB 與授權；身分 prop 變更是合成注入，不能推定真登入流程已重現。DEV 歷程仍讀 WP303 共用 localStorage，不代表帳號間已儲存假資料具存取隔離。

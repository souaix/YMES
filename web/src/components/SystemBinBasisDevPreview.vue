<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type BinRow = {
  binNo: string
  binOrder: number
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  usedQty: number
  references: string[]
}
type BinForm = { binNo: string; binOrder: number | '' }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEV01')
const fixtureTime = '2026-12-02'

// Synthetic rows stay in browser memory. usedQty/references stand in for source Core delete guards.
const seedRows: BinRow[] = [
  { binNo: 'BIN01', binOrder: 1, creator: 'DEV01', createDate: fixtureTime + ' 08:10:00', reviser: '', reviseDate: '', usedQty: 0, references: [] },
  { binNo: 'GOOD_A', binOrder: 10, creator: 'DEV02', createDate: fixtureTime + ' 08:15:00', reviser: 'DEV03', reviseDate: fixtureTime + ' 09:20:00', usedQty: 0, references: ['DEV-PRD-AUTO-SPLIT'] },
  { binNo: 'FAIL_1', binOrder: 20, creator: 'DEV02', createDate: fixtureTime + ' 08:22:00', reviser: '', reviseDate: '', usedQty: 14, references: [] },
  { binNo: 'SAMPLE', binOrder: 20, creator: 'DEV04', createDate: fixtureTime + ' 08:30:00', reviser: '', reviseDate: '', usedQty: 0, references: [] },
  { binNo: 'SORT_B', binOrder: 99, creator: 'DEV01', createDate: fixtureTime + ' 08:45:00', reviser: '', reviseDate: '', usedQty: 0, references: [] },
]
const rows = ref<BinRow[]>(cloneRows(seedRows))
const searchInput = ref('')
const searchText = ref('')
const selectedNos = ref<string[]>([])
const focusedNo = ref<string | null>(null)
const notice = ref('合成 DEV 假資料；本頁操作只在瀏覽器記憶體模擬。')
const audit = ref<string[]>(['DEV fixture 載入；未呼叫 Service 或資料庫。'])
const modalOpen = ref(false)
const deleteConfirmOpen = ref(false)
const deleteTargets = ref<BinRow[]>([])
const sourceSnapshot = ref<BinRow | null>(null)
const formSaved = ref(false)
const formError = ref('')
const form = reactive<BinForm>({ binNo: '', binOrder: 1 })
const formMode = ref<'add' | 'copy'>('add')

const orderedRows = computed(() => [...rows.value].sort((a, b) => a.binOrder - b.binOrder || a.binNo.localeCompare(b.binNo)))
const visibleRows = computed(() => orderedRows.value.filter((row) => row.binNo.includes(searchText.value)))
const actionRows = computed(() => visibleRows.value.filter((row) => selectedNos.value.includes(row.binNo)))
const focusedRow = computed(() => actionRows.value.length === 1 ? actionRows.value[0] : undefined)
const visibleSelected = computed(() => visibleRows.value.filter((row) => selectedNos.value.includes(row.binNo)).length)

watch([usesDevelopmentPreview, () => props.currentUserNo], resetFixture, { flush: 'sync' })
watch(visibleRows, (visible) => {
  const valid = new Set(visible.map((row) => row.binNo))
  selectedNos.value = selectedNos.value.filter((key) => valid.has(key))
  focusedNo.value = selectedNos.value.length === 1 ? selectedNos.value[0]! : null
}, { flush: 'sync' })

function cloneRows(source: BinRow[]): BinRow[] { return source.map((row) => ({ ...row, references: [...row.references] })) }
function resetFixture(): void {
  rows.value = cloneRows(seedRows)
  searchInput.value = ''
  searchText.value = ''
  selectedNos.value = []
  focusedNo.value = null
  modalOpen.value = false
  deleteConfirmOpen.value = false
  deleteTargets.value = []
  sourceSnapshot.value = null
  formMode.value = 'add'
  formSaved.value = false
  formError.value = ''
  form.binNo = ''
  form.binOrder = 1
  notice.value = '合成 DEV 假資料；本頁操作只在瀏覽器記憶體模擬。'
  audit.value = ['DEV fixture 載入；未呼叫 Service 或資料庫。']
}
function runQuery(): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || deleteConfirmOpen.value) return
  searchText.value = searchInput.value.trim().toUpperCase()
  selectedNos.value = []
  focusedNo.value = null
  notice.value = searchText.value ? '查詢 BinNo 包含「' + searchText.value + '」的 DEV 資料。' : '顯示全部 DEV Bin，依 BinOrder 由小到大排序。'
}
function selectRow(row: BinRow): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || deleteConfirmOpen.value) return
  selectedNos.value = [row.binNo]; focusedNo.value = row.binNo
}
function toggleSelection(binNo: string, event: Event): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || deleteConfirmOpen.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedNos.value = target.checked ? [...new Set([...selectedNos.value, binNo])] : selectedNos.value.filter((item) => item !== binNo)
  focusedNo.value = selectedNos.value.length === 1 ? selectedNos.value[0]! : null
}
function selectAllVisible(event: Event): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || deleteConfirmOpen.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visible = visibleRows.value.map((row) => row.binNo)
  selectedNos.value = target.checked ? [...new Set([...selectedNos.value.filter((key) => !visible.includes(key)), ...visible])] : selectedNos.value.filter((key) => !visible.includes(key))
  focusedNo.value = selectedNos.value.length === 1 ? selectedNos.value[0]! : null
}
function openForm(mode: 'add' | 'copy', row?: BinRow): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || deleteConfirmOpen.value) return
  if (mode === 'copy' && (!row || !focusedRow.value || row.binNo !== focusedRow.value.binNo)) return
  formMode.value = mode
  sourceSnapshot.value = mode === 'copy' && row ? cloneRows([row])[0]! : null
  form.binNo = row?.binNo ?? ''
  form.binOrder = row?.binOrder ?? 1
  formError.value = ''
  formSaved.value = false
  modalOpen.value = true
}
function saveForm(closeAfterSave: boolean): void {
  if (!usesDevelopmentPreview.value || !modalOpen.value || deleteConfirmOpen.value) return
  if (sourceSnapshot.value && (!focusedRow.value || JSON.stringify(focusedRow.value) !== JSON.stringify(sourceSnapshot.value))) {
    modalOpen.value = false; notice.value = '來源 Bin 或選取已變更，請重新選取。'; return
  }
  const binNo = form.binNo.trim().toUpperCase()
  const binOrder = Number(form.binOrder)
  if (!binNo) { formError.value = 'BinNo 為必填。'; return }
  if (binNo === 'N/A') { formError.value = 'BinNo 不可使用 N/A。'; return }
  if (!/^[A-Z][A-Z0-9_]{0,9}$/.test(binNo)) { formError.value = 'BinNo 須以英文字母開頭，最多 10 碼，只能含英文字母、數字與底線。'; return }
  if (form.binOrder === '' || !Number.isInteger(binOrder) || binOrder < 0 || binOrder > 999) { formError.value = 'BinOrder 須為 0–999 的整數。'; return }
  if (rows.value.some((row) => row.binNo === binNo)) { formError.value = 'BinNo 已存在；請使用其他代碼。'; return }

  const now = new Date().toLocaleString('sv-SE', { hour12: false }).replace('T', ' ')
  rows.value.push({ binNo, binOrder, creator: currentUser.value, createDate: now, reviser: '', reviseDate: '', usedQty: 0, references: [] })
  form.binNo = binNo
  const visible = visibleRows.value.some((row) => row.binNo === binNo)
  focusedNo.value = visible ? binNo : null
  selectedNos.value = visible ? [binNo] : []
  formSaved.value = true
  formError.value = ''
  notice.value = 'DEV 已新增 ' + binNo + '；來源會同步新增標準 Bin 數量欄位（19 個資料表，啟用 IC_FT 時 20 個）。'
  audit.value.unshift('新增 ' + binNo + '，BinOrder=' + binOrder + '；只寫入本頁假資料。')
  formMode.value = 'add'
  sourceSnapshot.value = null
  if (!visible) { modalOpen.value = false; notice.value = 'DEV 已新增 ' + binNo + '；此 Bin 不符合目前查詢。'; return }
  if (closeAfterSave) modalOpen.value = false
}
function requestDelete(): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || deleteConfirmOpen.value || !actionRows.value.length) return
  deleteTargets.value = cloneRows(actionRows.value)
  deleteConfirmOpen.value = true
}
function deleteSelected(): void {
  if (!usesDevelopmentPreview.value || !deleteConfirmOpen.value || modalOpen.value) return
  const snapshots = deleteTargets.value
  const same = snapshots.length === actionRows.value.length && snapshots.every((snapshot, index) => JSON.stringify(snapshot) === JSON.stringify(actionRows.value[index]))
  if (!same) { deleteConfirmOpen.value = false; deleteTargets.value = []; notice.value = '選取或 Bin 資料已變更，請重新確認。'; return }
  const targets = snapshots.map((snapshot) => rows.value.find((row) => row.binNo === snapshot.binNo)!)
  let deleted = 0
  let blockedMessage = ''
  for (const row of targets) {
    if (row.usedQty > 0) {
      blockedMessage = row.binNo + ' 在來源 Bin 數量欄位仍有 ' + row.usedQty + '；Core 阻止刪除。'
      break
    }
    if (row.references.length) {
      blockedMessage = row.binNo + ' 仍被 ' + row.references.join('、') + ' 引用；Core 阻止刪除。'
      break
    }
    rows.value = rows.value.filter((item) => item.binNo !== row.binNo)
    selectedNos.value = selectedNos.value.filter((key) => key !== row.binNo)
    deleted += 1
    audit.value.unshift('刪除 ' + row.binNo + '；DEV 模擬 19 個標準表的動態 Bin 欄位清理。')
  }
  deleteConfirmOpen.value = false
  deleteTargets.value = []
  if (blockedMessage) {
    notice.value = (deleted ? '前 ' + deleted + ' 筆已完成；' : '') + blockedMessage + ' 來源 Form 逐筆處理，遇錯即停止，先前成功項目不回復。'
  } else if (deleted) {
    notice.value = '已刪除 ' + deleted + ' 筆 DEV Bin；未執行真實資料庫 DDL。'
  }
  selectedNos.value = []; focusedNo.value = null
}
function close(): void { emit('close') }
</script>

<template>
  <main v-if="usesDevelopmentPreview" class="bin-page">
    <div :inert="modalOpen || deleteConfirmOpen">
    <header class="page-head">
      <div><div class="eyebrow">SYSTEM / ENGINEERING BASIS · SS308</div><h1>Bin 基本資料</h1><p>維護 BinNo 與數量欄位排序；刪除前檢查生產數量及設定引用。</p></div>
      <div class="head-actions"><span class="dev-pill"><i />DEV 假資料</span><button class="btn ghost" @click="close">關閉</button></div>
    </header>

    <div class="summary-grid">
      <article><span>Bin 總數</span><strong>{{ rows.length }}</strong><small>瀏覽器記憶體中的假資料</small></article>
      <article><span>目前查詢</span><strong>{{ visibleRows.length }}</strong><small>BinNo 包含搜尋字串</small></article>
      <article><span>動態欄位連動</span><strong>19 / 20</strong><small>標準資料表 / 啟用 IC_FT</small></article>
    </div>

    <section class="panel">
      <div class="panel-head"><div><span class="eyebrow">BIN CATALOG</span><h2>Bin 清單</h2></div><span class="sort-note">依 BinOrder 遞增</span></div>
      <div class="toolbar">
        <form class="search" @submit.prevent="runQuery"><label for="bin-search">BinNo</label><input id="bin-search" v-model="searchInput" placeholder="輸入 BinNo" /><button class="btn" type="submit">查詢</button></form>
        <div class="actions"><button class="btn primary" @click="openForm('add')">＋ 新增</button><button class="btn" :disabled="!focusedRow" @click="openForm('copy', focusedRow || undefined)">複製</button><button class="btn danger" :disabled="!actionRows.length" @click="requestDelete">刪除<span v-if="actionRows.length > 1" class="count">{{ actionRows.length }}</span></button></div>
      </div>

      <div class="table-wrap"><table>
        <thead><tr><th class="check"><input type="checkbox" :checked="visibleRows.length > 0 && visibleSelected === visibleRows.length" aria-label="全選可見 Bin" @change="selectAllVisible" /></th><th>BinNo</th><th class="num">BinOrder</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead>
        <tbody>
          <tr v-for="row in visibleRows" :key="row.binNo" :class="{ focused: focusedNo === row.binNo }" @click="selectRow(row)">
            <td class="check" @click.stop><input type="checkbox" :checked="selectedNos.includes(row.binNo)" :aria-label="`選取 ${row.binNo}`" @change="toggleSelection(row.binNo, $event)" /></td>
            <td class="code">{{ row.binNo }}</td><td class="num">{{ row.binOrder }}</td><td>{{ row.creator || '—' }}</td><td>{{ row.createDate || '—' }}</td><td>{{ row.reviser || '—' }}</td><td>{{ row.reviseDate || '—' }}</td>
          </tr>
          <tr v-if="!visibleRows.length"><td class="empty" colspan="7">沒有符合條件的 Bin 資料。</td></tr>
        </tbody>
      </table></div>
      <footer class="table-foot"><span>顯示 {{ visibleRows.length }} 筆</span><span>勾選 {{ selectedNos.length }} 筆</span><span>DataStamp 依來源 Grid 設定隱藏</span></footer>
    </section>

    <div class="detail-grid">
      <section class="panel detail-panel"><div class="panel-head"><div><span class="eyebrow">DELETE GUARDS</span><h2>{{ focusedRow?.binNo || '尚未選取 Bin' }}</h2></div><span class="order-chip">Order {{ focusedRow?.binOrder ?? '—' }}</span></div>
        <div v-if="focusedRow" class="guard-list"><div><span class="guard-dot" :class="{ clear: focusedRow.usedQty === 0 }" /><span>生產數量欄位</span><b>{{ focusedRow.usedQty.toLocaleString() }}</b></div><div><span class="guard-dot" :class="{ clear: focusedRow.references.length === 0 }" /><span>設定引用</span><b>{{ focusedRow.references.length ? focusedRow.references.join(', ') : '無' }}</b></div></div>
        <p class="helper">來源 Core 會逐表檢查 Bin quantity 是否大於 0，並檢查產品／抽樣規則等引用；有數量或引用就拒絕刪除。</p>
      </section>
      <section class="panel impact-panel"><div class="panel-head"><div><span class="eyebrow">LEGACY SCHEMA IMPACT</span><h2>新增／刪除的跨表效果</h2></div></div><p>Core 會依 BinNo 組出動態欄位名稱，加入或移除 Bin 數量欄位及欄位字典紀錄。</p><div class="tag-list"><span>WIP Bin</span><span>庫存 Bin</span><span>Split / Merge</span><span>Fail / Sample</span><span>Release Log</span></div><small>本頁不執行任何 DDL；完整資料表清單與正式 API 建議見 SS308 規格。</small></section>
    </div>
    <section class="notice" :class="{ warn: notice.includes('阻止') }"><b>{{ notice.includes('阻止') ? '操作結果' : 'DEV 操作' }}</b><span>{{ notice }}</span></section>
    <section class="audit"><div><span class="eyebrow">DEV ACTIVITY</span><h2>本頁操作記錄</h2></div><div class="audit-list"><p v-for="(item, index) in audit.slice(0, 5)" :key="index"><i />{{ item }}</p></div></section>
    </div>

    <div v-if="modalOpen" class="scrim" @click.self="modalOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-labelledby="bin-dialog-title">
      <header><div><span class="eyebrow">{{ formMode === 'copy' ? 'COPY BIN' : 'NEW BIN' }}</span><h2 id="bin-dialog-title">{{ formMode === 'copy' ? '複製 Bin' : '新增 Bin' }}</h2></div><button class="icon-btn" aria-label="關閉" @click="modalOpen = false">×</button></header>
      <div class="dialog-body"><div v-if="formSaved" class="saved">已將上一筆保存到 DEV 假資料。若要繼續 Apply，請改用尚未存在的 BinNo。</div><label>BinNo <i>*</i><input v-model="form.binNo" maxlength="10" autocomplete="off" placeholder="例如 GOOD_01" @blur="form.binNo = form.binNo.trim().toUpperCase()" /></label><label>BinOrder <i>*</i><input v-model.number="form.binOrder" type="number" min="0" max="999" step="1" /></label><small>BinOrder 來源控制項範圍為 0–999；BinNo 需以英文字母開頭，最多 10 碼。</small><p v-if="formError" class="error">{{ formError }}</p></div>
      <footer><button class="btn ghost" @click="modalOpen = false">取消</button><button class="btn" @click="saveForm(false)">Apply</button><button class="btn primary" @click="saveForm(true)">Confirm</button></footer>
    </section></div>

    <div v-if="deleteConfirmOpen" class="scrim" @click.self="deleteConfirmOpen = false"><section class="dialog confirm-dialog" role="alertdialog" aria-modal="true" aria-label="確認刪除 Bin"><header><div><span class="eyebrow">CONFIRM DELETE</span><h2>刪除選取的 Bin？</h2></div><button class="icon-btn" aria-label="取消" @click="deleteConfirmOpen = false">×</button></header><div class="dialog-body"><p>將依序檢查數量與引用，再清理舊式動態 Bin 欄位。已成功刪除的前項不會在後續項目失敗時回復。</p><ul><li v-for="row in deleteTargets" :key="row.binNo"><b>{{ row.binNo }}</b><span>Order {{ row.binOrder }} · 數量 {{ row.usedQty }} · 引用 {{ row.references.length }}</span></li></ul></div><footer><button class="btn ghost" @click="deleteConfirmOpen = false">取消</button><button class="btn danger" @click="deleteSelected">確認刪除</button></footer></section></div>
  </main>
  <main v-else class="bin-unavailable"><h2>SS308 僅提供 Vue DEV 假資料預覽</h2><p>請由開發預覽進入；此元件不連正式 API 或資料庫。</p></main>
</template>

<style scoped>
.bin-page{height:100%;min-height:0;overflow:auto;padding:24px clamp(18px,3vw,40px) 32px;background:#f4f7fb;color:#182337;font:14px/1.45 "Segoe UI","Noto Sans TC",sans-serif}.page-head,.panel-head,.head-actions,.toolbar,.search,.actions,.table-foot,.detail-grid,.guard-list>div,.audit,.audit>div:first-child,.dialog header,.dialog footer{display:flex;align-items:center}.page-head,.panel-head,.toolbar,.table-foot,.audit{justify-content:space-between}.page-head{gap:20px;margin-bottom:20px}.eyebrow{color:#6b7c95;font-size:10px;font-weight:800;letter-spacing:.12em}.page-head h1{margin:5px 0 4px;font-size:26px;letter-spacing:-.02em}.page-head p,.impact-panel p,.helper{margin:0;color:#66758c}.head-actions,.actions{gap:8px}.dev-pill{display:flex;align-items:center;gap:7px;border:1px solid #b7d3ff;border-radius:99px;padding:6px 10px;background:#eef5ff;color:#2557a7;font-weight:700;font-size:12px}.dev-pill i,.audit-list i{width:7px;height:7px;border-radius:50%;background:#3b82f6}.btn{border:1px solid #d5ddea;border-radius:8px;background:#fff;color:#25344c;padding:8px 12px;font:inherit;font-weight:650;cursor:pointer}.btn:hover:not(:disabled){border-color:#9bb2d3;background:#f8fbff}.btn:disabled{opacity:.48;cursor:not-allowed}.btn.primary{border-color:#255eb4;background:#2865bd;color:#fff}.btn.primary:hover:not(:disabled){background:#1f529e}.btn.danger{border-color:#efc7c7;color:#ad3232}.btn.ghost{background:transparent}.summary-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:12px;margin-bottom:14px}.summary-grid article,.panel,.audit{border:1px solid #e0e7f0;border-radius:12px;background:#fff;box-shadow:0 2px 8px #2038580a}.summary-grid article{padding:14px 16px}.summary-grid span,.summary-grid small{display:block;color:#748198}.summary-grid strong{display:block;margin:3px 0;font-size:23px}.summary-grid small{font-size:11px}.panel{padding:17px 18px;margin-bottom:14px}.panel-head{gap:12px;margin-bottom:14px}.panel-head h2,.audit h2{margin:3px 0 0;font-size:17px}.sort-note,.order-chip{border-radius:99px;background:#f1f5fa;padding:5px 9px;color:#65748a;font-size:11px;font-weight:700}.toolbar{gap:14px;margin-bottom:12px}.search{gap:8px;max-width:430px;flex:1}.search label{color:#65748a;font-size:12px;font-weight:700}.search input,.dialog input{min-width:0;border:1px solid #d7e0eb;border-radius:7px;padding:8px 10px;color:#1e2b40;font:inherit}.search input{flex:1}.table-wrap{overflow:auto;border:1px solid #e3e9f1;border-radius:9px}table{width:100%;border-collapse:collapse;white-space:nowrap}th{background:#f6f8fb;color:#65748a;text-align:left;font-size:11px;font-weight:750}th,td{border-bottom:1px solid #edf1f6;padding:10px 11px}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.focused{background:#edf5ff}.check{width:34px;text-align:center}.check input{accent-color:#2764ba}.num{text-align:right;font-variant-numeric:tabular-nums}.code{font-family:Consolas,monospace;font-weight:750;color:#174d99}.empty{text-align:center;color:#7b8799;padding:28px}.table-foot{padding:10px 2px 0;color:#77849a;font-size:11px}.detail-grid{align-items:stretch;gap:14px}.detail-grid>.panel{flex:1;margin:0}.guard-list{display:grid;gap:8px}.guard-list>div{gap:9px;padding:9px 10px;border-radius:8px;background:#f7f9fc}.guard-list b{margin-left:auto;font-size:12px}.guard-dot{width:8px;height:8px;border-radius:50%;background:#e29c38}.guard-dot.clear{background:#37a575}.helper{margin-top:10px;font-size:11px}.impact-panel p{font-size:12px}.tag-list{display:flex;flex-wrap:wrap;gap:6px;margin:12px 0}.tag-list span{border:1px solid #e0e7ef;border-radius:99px;background:#f8fafc;padding:4px 8px;color:#596980;font-size:10px}.impact-panel small{color:#8792a3;font-size:10px}.notice{display:flex;gap:10px;margin:14px 0;padding:11px 13px;border:1px solid #cfe2d8;border-radius:9px;background:#f0faf4;color:#35664b}.notice b{white-space:nowrap}.notice.warn{border-color:#f0d4a9;background:#fff9ed;color:#805918}.audit{align-items:flex-start;gap:22px;padding:16px 18px}.audit>div:first-child{min-width:145px;display:block}.audit-list{flex:1}.audit-list p{display:flex;align-items:center;gap:8px;margin:0 0 5px;color:#68768b;font-size:11px}.audit-list i{width:6px;height:6px;flex:none;background:#94a9c6}.count{display:inline-grid;place-items:center;min-width:17px;height:17px;margin-left:5px;border-radius:99px;background:#eaf0f8;font-size:10px}.scrim{position:fixed;inset:0;z-index:50;display:grid;place-items:center;padding:20px;background:#18233770}.dialog{width:min(440px,100%);border:1px solid #dce4ee;border-radius:14px;background:#fff;box-shadow:0 22px 60px #15274430}.dialog header{justify-content:space-between;padding:18px 20px;border-bottom:1px solid #edf1f6}.dialog h2{margin:4px 0 0;font-size:19px}.icon-btn{border:0;background:transparent;color:#728096;font-size:24px;cursor:pointer}.dialog-body{display:grid;gap:12px;padding:18px 20px}.dialog-body label{display:grid;gap:6px;color:#53627a;font-size:12px;font-weight:700}.dialog-body label i{color:#c24d4d;font-style:normal}.dialog-body small{color:#78869a;font-size:11px}.dialog footer{justify-content:flex-end;gap:8px;padding:14px 20px;border-top:1px solid #edf1f6}.error{margin:0;color:#b33131;font-size:12px}.saved{padding:8px 10px;border-radius:7px;background:#eff7ff;color:#315d91;font-size:11px}.confirm-dialog .dialog-body p{margin:0;color:#57667c}.confirm-dialog ul{display:grid;gap:7px;margin:0;padding:0;list-style:none}.confirm-dialog li{display:flex;justify-content:space-between;gap:10px;padding:8px 10px;border-radius:7px;background:#f7f9fc}.confirm-dialog li span{color:#718096;font-size:11px}.bin-unavailable{padding:30px;color:#24334a}.bin-unavailable h2{font-size:18px}.bin-unavailable p{color:#66758c}@media(max-width:780px){.bin-page{padding:18px 14px}.summary-grid{grid-template-columns:1fr}.toolbar,.detail-grid,.audit{align-items:stretch;flex-direction:column}.search{max-width:none}.actions{justify-content:flex-end}.page-head{align-items:flex-start}.head-actions{flex-direction:column-reverse;align-items:flex-end}.table-foot{flex-wrap:wrap;gap:7px}}
</style>

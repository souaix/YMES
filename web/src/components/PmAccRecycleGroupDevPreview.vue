<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type Candidate = { accessoryNo: string; getAnsNo: string; getGroupNo: string; canSelect: boolean }
type Fixture = { version: 1; rows: Candidate[] }
type SelectedAccessory = { accessoryNo: string; message: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const storageKey = computed(() => 'ymes.dev.pm.acc-recycle-group.v1:' + encodeURIComponent(currentUser.value))
let storageSnapshot: string | null = null
let storageReady = false
const canonical = (value: string) => value.trim().toLocaleLowerCase()
const eligible = (row: Candidate) => row.canSelect && !row.getAnsNo.trim() && !row.getGroupNo.trim()

function seedFixture(): Fixture {
  return {
    version: 1,
    rows: [
      { accessoryNo: 'ACC-DEV-0101', getAnsNo: '', getGroupNo: '', canSelect: true },
      { accessoryNo: 'ACC-DEV-0102', getAnsNo: '', getGroupNo: '', canSelect: true },
      { accessoryNo: 'ACC-DEV-0103', getAnsNo: '', getGroupNo: '', canSelect: true },
      { accessoryNo: 'ACC-DEV-0104', getAnsNo: 'ANS-DEV-8104', getGroupNo: '', canSelect: false },
      { accessoryNo: 'ACC-DEV-0105', getAnsNo: '', getGroupNo: 'CG-DEV-0105', canSelect: false },
      { accessoryNo: 'ACC-DEV-0106', getAnsNo: '', getGroupNo: '', canSelect: true },
      { accessoryNo: 'ACC-DEV-0107', getAnsNo: 'ANS-DEV-8107', getGroupNo: '', canSelect: false },
    ],
  }
}
function readFixture(): Fixture {
  storageSnapshot = null; storageReady = false
  if (!dev.value) return { version: 1, rows: [] }
  try {
    const raw = window.localStorage.getItem(storageKey.value); storageSnapshot = raw
    if (raw === null) { storageReady = true; return seedFixture() }
    const value = JSON.parse(raw) as Fixture | null
    const valid = (item: unknown): item is Candidate => {
      if (!item || typeof item !== 'object') return false
      const row = item as Record<string, unknown>
      return typeof row.accessoryNo === 'string' && Boolean(row.accessoryNo.trim()) && typeof row.getAnsNo === 'string'
        && typeof row.getGroupNo === 'string' && typeof row.canSelect === 'boolean'
    }
    if (value?.version === 1 && Array.isArray(value.rows) && value.rows.every(valid)
      && new Set(value.rows.map(row => canonical(row.accessoryNo))).size === value.rows.length
      && value.rows.every(row => !row.canSelect || eligible(row))) { storageReady = true; return value }
  } catch { /* Preserve unreadable storage. */ }
  return { version: 1, rows: [] }
}
function writeFixture(next: Fixture) {
  try {
    if (!dev.value || !storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error()
    const raw = JSON.stringify(next); window.localStorage.setItem(storageKey.value, raw); storageSnapshot = raw
    fixture.value = next
    return true
  } catch {
    notice.value = 'DEV 假資料無法保存或已在其他頁面變更，原始內容未覆蓋。'
    noticeKind.value = 'error'
    return false
  }
}

const fixture = ref<Fixture>(readFixture())
const selected = ref<SelectedAccessory[]>([])
const scanValue = ref('')
const notice = ref(dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : '配件候選清單已載入（DEV 假資料）。')
const noticeKind = ref<'success' | 'warning' | 'error'>(dev.value && !storageReady ? 'error' : 'success')
const busy = ref(false)
const confirmOpen = ref(false)
const targetSnapshot = ref('')
const confirmTargets = ref<string[]>([])
const selectableRows = computed(() => fixture.value.rows.filter((row) => row.canSelect))
const selectedNos = computed(() => selected.value.map((row) => row.accessoryNo))

function addAccessory(accessoryNo: string) {
  if (!dev.value || busy.value || confirmOpen.value || !storageReady) return
  const value = accessoryNo.trim()
  if (!value) return
  const row = fixture.value.rows.find((item) => canonical(item.accessoryNo) === canonical(value))
  if (!row) {
    notice.value = '找不到此 ACCESSORYNO。'
    noticeKind.value = 'warning'
    return
  }
  if (!eligible(row)) {
    notice.value = '只有 GETANSNO 與 GETGROUPNO 都空白且 CAN SELECT 為 Y 的配件可加入。'
    noticeKind.value = 'warning'
    return
  }
  if (selectedNos.value.some((item) => canonical(item) === canonical(row.accessoryNo))) {
    scanValue.value = ''
    notice.value = '此配件已在選取清單中，沒有重複加入。'
    noticeKind.value = 'success'
    return
  }
  selected.value = [...selected.value, { accessoryNo: row.accessoryNo, message: 'Ready' }]
  scanValue.value = ''
  notice.value = '已加入配件。'
  noticeKind.value = 'success'
}
function addScanned() { addAccessory(scanValue.value) }
function refresh() {
  if (!dev.value || busy.value || confirmOpen.value) return
  fixture.value = readFixture()
  selected.value = []
  scanValue.value = ''
  if (!storageReady) { notice.value = 'DEV 假資料無法讀取，原始內容未覆蓋。'; noticeKind.value = 'error'; return }
  notice.value = '已重新載入 ' + fixture.value.rows.length + ' 筆候選資料（DEV 假資料），並清除已選配件。'
  noticeKind.value = 'success'
}
function confirmGroup() {
  if (!dev.value || busy.value || confirmOpen.value || !storageReady) return
  if (!selected.value.length) {
    notice.value = '尚未選取 ACCESSORYNO。'
    noticeKind.value = 'warning'
    return
  }
  const picked = selectedNos.value
  if (new Set(picked.map(canonical)).size !== picked.length || picked.some(no => fixture.value.rows.filter(row => canonical(row.accessoryNo) === canonical(no) && eligible(row)).length !== 1)) {
    notice.value = '配件選取已變更或存在重複，請重新查詢。'; noticeKind.value = 'error'; return
  }
  confirmTargets.value = [...picked]
  targetSnapshot.value = JSON.stringify([currentUser.value, selected.value, fixture.value])
  confirmOpen.value = true
}
function applyGroup() {
  if (!dev.value || busy.value || !confirmOpen.value || !storageReady) return
  if (targetSnapshot.value !== JSON.stringify([currentUser.value, selected.value, fixture.value])) { confirmOpen.value = false; notice.value = '配件選取已變更，請重新查詢。'; noticeKind.value = 'error'; return }
  if (confirmTargets.value.some(no => fixture.value.rows.filter(row => canonical(row.accessoryNo) === canonical(no) && eligible(row)).length !== 1)) { confirmOpen.value = false; notice.value = '配件已歸組或狀態已變更，請重新查詢。'; noticeKind.value = 'error'; return }
  busy.value = true
  const groupNo = 'ACC-GET-GRP-DEV-' + Date.now()
  if (fixture.value.rows.some(row => row.getGroupNo === groupNo)) { busy.value = false; confirmOpen.value = false; notice.value = 'DEV 群組編號已存在，請重試。'; noticeKind.value = 'error'; return }
  const picked = new Set(confirmTargets.value)
  const next: Fixture = {
    ...fixture.value,
    rows: fixture.value.rows.map((row) => picked.has(row.accessoryNo)
      ? { ...row, getGroupNo: groupNo, canSelect: false }
      : row),
  }
  if (writeFixture(next)) {
    const count = picked.size
    selected.value = []
    notice.value = 'DEV 模擬已建立 ' + groupNo + '，包含 ' + count + ' 件配件；本地候選資料已重新載入。此效果不代表正式 API 的實際寫入。'
    noticeKind.value = 'success'
  }
  confirmOpen.value = false
  busy.value = false
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  fixture.value = readFixture(); selected.value = []; scanValue.value = ''; busy.value = false; confirmOpen.value = false; targetSnapshot.value = ''; confirmTargets.value = []
  notice.value = dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : '配件候選清單已載入（DEV 假資料）。'
  noticeKind.value = dev.value && !storageReady ? 'error' : 'success'
}, { flush: 'sync' })
</script>

<template>
  <main v-if="dev" class="acc-recycle-page">
    <div :inert="confirmOpen">
    <header class="page-head">
      <div><p class="eyebrow">PM · ACCESSORY RECYCLE GROUP</p><h1>PM_ACC 保養回收功能</h1><p>掃描或選取尚未歸組的配件，模擬建立回收群組。</p></div>
      <div class="head-actions"><span class="dev-tag">DEV MOCK DATA</span><button class="quiet" @click="emit('close')">Close</button></div>
    </header>
    <section class="source-warning"><b>模擬資料</b><span>正式 Form 呼叫 AccessoryApi。API server source 與資料物件尚未取得；此頁只模擬回收群組建立，不呼叫 API、MES Service、SAP 參數或資料庫。</span></section>
    <section class="panel scan-panel">
      <label for="accessory-scan">ACCESSORYNO</label>
      <input id="accessory-scan" v-model="scanValue" autocomplete="off" placeholder="輸入或掃描配件編號" @keydown.enter.prevent="addScanned">
      <button class="primary" :disabled="busy || !storageReady" @click="addScanned">Add</button>
      <button class="quiet" :disabled="busy" @click="refresh">Refresh</button>
    </section>
    <p class="notice" :class="noticeKind" role="status">{{ notice }}</p>
    <section class="grid-layout">
      <div class="panel grid-panel">
        <header class="panel-heading"><div><p class="eyebrow">CANDIDATES</p><h2>可回收配件</h2></div><span class="count-pill">{{ selectableRows.length }} 可選 / {{ fixture.rows.length }} 筆</span></header>
        <div class="table-scroll"><table><thead><tr><th>ACCESSORYNO</th><th>GETANSNO</th><th>GETGROUPNO</th><th>CAN SELECT</th></tr></thead><tbody>
          <tr v-for="row in fixture.rows" :key="row.accessoryNo" :class="{ disabled: !row.canSelect }" @dblclick="addAccessory(row.accessoryNo)">
            <td class="mono">{{ row.accessoryNo }}</td><td class="mono">{{ row.getAnsNo || '—' }}</td><td class="mono">{{ row.getGroupNo || '—' }}</td><td><span class="state" :class="{ yes: row.canSelect }">{{ row.canSelect ? 'Y' : 'N' }}</span></td>
          </tr>
          <tr v-if="!fixture.rows.length"><td colspan="4" class="empty">沒有候選配件。</td></tr>
        </tbody></table></div>
        <footer class="grid-foot">雙擊可選列加入右側；已歸入答案或群組的配件不可選。</footer>
      </div>
      <div class="panel grid-panel">
        <header class="panel-heading"><div><p class="eyebrow">SELECTED ACCESSORYS</p><h2>已選配件</h2></div><span class="count-pill">{{ selected.length }} 件</span></header>
        <div class="table-scroll"><table><thead><tr><th>SELECTED ACCESSORYNO</th><th>MESSAGE</th></tr></thead><tbody>
          <tr v-for="row in selected" :key="row.accessoryNo"><td class="mono">{{ row.accessoryNo }}</td><td>{{ row.message }}</td></tr>
          <tr v-if="!selected.length"><td colspan="2" class="empty">掃描或雙擊可選配件加入清單。</td></tr>
        </tbody></table></div>
        <footer class="grid-foot">重複配件不會重複加入；Refresh 會清除選取。</footer>
      </div>
    </section>
    <section class="panel action-panel">
      <div><p class="eyebrow">CREATE RECYCLE GROUP</p><strong>已選 {{ selected.length }} 件</strong><span>操作使用者 {{ currentUser }} · 正式流程另帶 SAP Mandt／Werks</span></div>
      <button class="primary" :disabled="busy || !selected.length || !storageReady" @click="confirmGroup">Confirm Group</button>
    </section>
    </div>
    <div v-if="confirmOpen" class="qa-overlay">
      <section class="qa-dialog" role="alertdialog" aria-modal="true" aria-label="確認回收配件">
        <h2>確認模擬建立回收群組</h2><p>使用者 {{ currentUser }}；僅影響以下 DEV 假配件：</p><ul><li v-for="no in confirmTargets" :key="no">{{ no }}</li></ul>
        <button class="quiet" @click="confirmOpen = false">取消</button> <button class="primary" @click="applyGroup">確認建立</button>
      </section>
    </div>
  </main>
  <main v-else class="disabled-preview">PM_配件保養回收功能只在 Vite DEV 假資料預覽中開放。</main>
</template>

<style scoped>
.qa-overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;background:#14203499;padding:20px}.qa-dialog{background:#fff;padding:24px;border-radius:10px;max-height:85vh;overflow:auto;min-width:340px;color:#202c3c}
.acc-recycle-page,.disabled-preview{box-sizing:border-box;width:100%;height:100%;min-height:0;overflow:auto;padding:24px 28px 34px;background:#f2f5fa;color:#202c3c;font:14px/1.45 "Segoe UI",Arial,sans-serif}
.page-head,.panel-heading{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-head{max-width:1500px;margin:0 auto 16px}.page-head h1,.panel-heading h2{margin:2px 0 4px}.page-head p{margin:4px 0;color:#65738a}.eyebrow{margin:0;color:#647594;font-size:11px;font-weight:800;letter-spacing:.09em}.head-actions{display:flex;align-items:center;gap:8px}.quiet,.primary{border:1px solid #ccd6e5;border-radius:7px;background:#fff;padding:8px 12px;color:#33435d;cursor:pointer}.primary{border-color:#245bb7;background:#245bb7;color:#fff;font-weight:700}.primary:disabled{opacity:.45;cursor:not-allowed}.dev-tag,.count-pill{border-radius:999px;background:#e8eef9;padding:5px 10px;color:#31568f;font-size:12px;font-weight:700}.source-warning{display:flex;gap:13px;max-width:1500px;margin:0 auto 14px;padding:12px 15px;border:1px solid #ead6a7;border-radius:10px;background:#fff9e9;color:#664e19}.source-warning b{white-space:nowrap}.panel{border:1px solid #dce3ee;border-radius:12px;background:#fff;box-shadow:0 5px 16px #263e5b0d}.scan-panel{display:grid;grid-template-columns:110px minmax(150px,1fr) auto auto;align-items:center;gap:10px;max-width:1500px;margin:0 auto 14px;padding:14px 18px}.scan-panel label{color:#53627b;font-size:12px;font-weight:700;text-align:right}.scan-panel input{min-width:0;border:1px solid #cbd5e2;border-radius:7px;padding:9px 10px;color:#243248}.notice{max-width:1500px;margin:0 auto 14px;padding:10px 14px;border-radius:8px}.notice.success{background:#eaf7ee;color:#236b3c}.notice.warning{background:#fff6df;color:#765918}.notice.error{background:#ffeded;color:#9a3333}.grid-layout{display:grid;grid-template-columns:minmax(0,1.2fr) minmax(0,.8fr);gap:14px;max-width:1500px;margin:0 auto 14px}.grid-panel{min-width:0;padding:15px 17px 0}.panel-heading{padding-bottom:9px}.table-scroll{overflow:auto;margin:0 -17px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:10px 11px;border-top:1px solid #e7ebf2;text-align:left}th{position:sticky;top:0;background:#f5f7fb;color:#596982;font-size:10px}tbody tr{cursor:pointer}tbody tr:hover{background:#f3f7fd}tbody tr.disabled{color:#788497}tbody tr.disabled:hover{background:#fff}.mono{font-family:Consolas,monospace}.state{display:inline-block;min-width:24px;border-radius:999px;background:#f0f1f3;padding:3px 7px;text-align:center;color:#687386;font-weight:700}.state.yes{background:#e8f5ec;color:#287747}.empty{text-align:center;padding:26px;color:#8491a4}.grid-foot{display:flex;justify-content:space-between;gap:10px;padding:11px 0;color:#687792;font-size:12px}.action-panel{display:flex;align-items:center;justify-content:space-between;gap:18px;max-width:1500px;margin:0 auto;padding:15px 18px}.action-panel div{display:grid;gap:3px}.action-panel span{color:#687792;font-size:12px}.disabled-preview{padding:30px;background:#f6f8fb;color:#68768b}
@media(max-width:960px){.acc-recycle-page{padding:16px}.page-head,.panel-heading,.action-panel{align-items:flex-start;flex-direction:column}.head-actions{flex-wrap:wrap}.scan-panel{grid-template-columns:1fr 1fr}.scan-panel label{text-align:left}.scan-panel input{grid-column:1/-1}.grid-layout{grid-template-columns:1fr}.source-warning{align-items:flex-start;flex-direction:column}}
</style>

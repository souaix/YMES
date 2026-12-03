<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type AccessoryGroup = { getGroupNo: string; getAnsNo: string; accessoryCount: number; beGroupMainten: string; maintenanceTime: string | null }
type AccessoryDetail = { accessoryNo: string; getGroupNo: string; getAnsNo: string; beGroupMainten: string; maintenanceTime: string | null; groupKey: string }
type Fixture = { version: 1; groups: AccessoryGroup[]; details: AccessoryDetail[] }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo?.trim()))
const currentUser = computed(() => props.currentUserNo?.trim() ?? '')
const storageKey = computed(() => 'ymes.dev.pm.acc-batch-maintenance.v1:' + encodeURIComponent(currentUser.value))
let storageSnapshot: string | null = null
let storageReady = false
function groupKey(row: AccessoryGroup) { return row.getGroupNo || row.getAnsNo }

function dateAtOffset(dayOffset: number) {
  const value = new Date()
  value.setDate(value.getDate() + dayOffset)
  return value.getFullYear() + '-' + String(value.getMonth() + 1).padStart(2, '0') + '-' + String(value.getDate()).padStart(2, '0')
}
function dateTimeAtOffset(dayOffset: number, time: string) { return dateAtOffset(dayOffset) + ' ' + time }
function nowText() {
  const now = new Date()
  return dateAtOffset(0) + ' ' + now.toTimeString().slice(0, 8)
}
function dateMonthsAgo(months: number) {
  const value = new Date()
  const originalDay = value.getDate()
  value.setDate(1)
  value.setMonth(value.getMonth() - months)
  const lastDay = new Date(value.getFullYear(), value.getMonth() + 1, 0).getDate()
  value.setDate(Math.min(originalDay, lastDay))
  return value.getFullYear() + '-' + String(value.getMonth() + 1).padStart(2, '0') + '-' + String(value.getDate()).padStart(2, '0')
}
function seedFixture(): Fixture {
  const groups: AccessoryGroup[] = [
    { getGroupNo: 'AG-DEV-0101', getAnsNo: 'ANS-DEV-8101', accessoryCount: 3, beGroupMainten: 'Y', maintenanceTime: dateTimeAtOffset(-54, '09:10:00') },
    { getGroupNo: 'AG-DEV-0102', getAnsNo: 'ANS-DEV-8102', accessoryCount: 2, beGroupMainten: 'Y', maintenanceTime: dateTimeAtOffset(-43, '13:20:00') },
    { getGroupNo: 'AG-DEV-0103', getAnsNo: 'ANS-DEV-8103', accessoryCount: 4, beGroupMainten: 'N', maintenanceTime: dateTimeAtOffset(-25, '10:05:00') },
    { getGroupNo: 'AG-DEV-0104', getAnsNo: 'ANS-DEV-8104', accessoryCount: 2, beGroupMainten: 'N', maintenanceTime: dateTimeAtOffset(-9, '15:40:00') },
  ]
  const details = groups.flatMap((group, groupIndex) => Array.from({ length: group.accessoryCount }, (_, itemIndex): AccessoryDetail => ({
    accessoryNo: 'ACC-DEV-' + String((groupIndex + 1) * 100 + itemIndex + 1).padStart(4, '0'),
    getGroupNo: group.getGroupNo, getAnsNo: group.getAnsNo, beGroupMainten: group.beGroupMainten,
    maintenanceTime: group.maintenanceTime, groupKey: group.getGroupNo || group.getAnsNo,
  })))
  return { version: 1, groups, details }
}
function readFixture(): Fixture {
  storageSnapshot = null; storageReady = false
  if (!dev.value) return { version: 1, groups: [], details: [] }
  try {
    const raw = window.localStorage.getItem(storageKey.value); storageSnapshot = raw
    if (raw === null) { storageReady = true; return seedFixture() }
    const value = JSON.parse(raw) as Fixture | null
    const validGroup = (item: unknown): item is AccessoryGroup => {
      if (!item || typeof item !== 'object') return false
      const row = item as Record<string, unknown>
      return typeof row.getGroupNo === 'string' && typeof row.getAnsNo === 'string' && Boolean(row.getGroupNo || row.getAnsNo)
        && typeof row.accessoryCount === 'number' && Number.isSafeInteger(row.accessoryCount) && row.accessoryCount >= 0
        && typeof row.beGroupMainten === 'string' && (row.maintenanceTime === null || typeof row.maintenanceTime === 'string')
    }
    const validDetail = (item: unknown): item is AccessoryDetail => {
      if (!item || typeof item !== 'object') return false
      const row = item as Record<string, unknown>
      return ['accessoryNo','getGroupNo','getAnsNo','beGroupMainten','groupKey'].every(key => typeof row[key] === 'string')
        && (row.maintenanceTime === null || typeof row.maintenanceTime === 'string')
    }
    if (value?.version === 1 && Array.isArray(value.groups) && value.groups.every(validGroup)
      && new Set(value.groups.map(groupKey)).size === value.groups.length && Array.isArray(value.details) && value.details.every(validDetail)
      && value.details.every(detail => value.groups.some(group => groupKey(group) === detail.groupKey && group.getGroupNo === detail.getGroupNo && group.getAnsNo === detail.getAnsNo))) { storageReady = true; return value }
  } catch { /* Preserve unreadable DEV storage. */ }
  return { version: 1, groups: [], details: [] }
}
function writeFixture(next: Fixture) {
  try {
    if (!dev.value || !storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error()
    const raw = JSON.stringify(next); window.localStorage.setItem(storageKey.value, raw); storageSnapshot = raw; fixture.value = next; return true
  } catch { notice.value = 'DEV 假資料無法保存或已在其他頁面變更；原始內容未覆蓋。'; noticeKind.value = 'error'; return false }
}
function timeText(value: string | null) { return value ? value.replace('T', ' ').replaceAll('-', '/') : '—' }
function datePart(value: string | null) { return value?.slice(0, 10) ?? '' }

const fixture = ref<Fixture>(readFixture())
const startDate = ref(dateMonthsAgo(2))
const endDate = ref(dateMonthsAgo(1))
const appliedStartDate = ref(startDate.value)
const appliedEndDate = ref(endDate.value)
const beGroupMaintenY = ref(true)
const appliedBeGroupMaintenY = ref(true)
const selectedGroupNos = ref<string[]>([])
const activeGroupNo = ref('')
const notice = ref(dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : '')
const noticeKind = ref<'success' | 'warning' | 'error'>(dev.value && !storageReady ? 'error' : 'warning')
const dialog = ref<'confirm' | 'reset' | null>(null)
const confirmTargets = ref<string[]>([])
const confirmSnapshot = ref('')
const queryDirty = computed(() => startDate.value !== appliedStartDate.value || endDate.value !== appliedEndDate.value || beGroupMaintenY.value !== appliedBeGroupMaintenY.value)
const rows = computed(() => queryDirty.value ? [] : fixture.value.groups.filter((row) => {
  const date = datePart(row.maintenanceTime)
  return date >= appliedStartDate.value && date <= appliedEndDate.value && (!appliedBeGroupMaintenY.value || row.beGroupMainten === 'Y')
}).sort((a, b) => a.getGroupNo.localeCompare(b.getGroupNo)))
const selectedRows = computed(() => rows.value.filter((row) => selectedGroupNos.value.includes(groupKey(row))))
const details = computed(() => {
  const keys = selectedRows.value.length ? selectedRows.value.map(groupKey) : activeGroupNo.value ? [activeGroupNo.value] : []
  return fixture.value.details.filter((row) => keys.includes(row.groupKey))
})
const visibleAccessories = computed(() => rows.value.reduce((sum, row) => sum + row.accessoryCount, 0))

function refresh() {
  if (!dev.value || dialog.value || !storageReady) return
  if (!startDate.value || !endDate.value || startDate.value > endDate.value) { selectedGroupNos.value = []; activeGroupNo.value = ''; notice.value = '請填寫有效的 Start Date 與 End Date，起日不可晚於迄日。'; noticeKind.value = 'error'; return }
  appliedStartDate.value = startDate.value
  appliedEndDate.value = endDate.value
  appliedBeGroupMaintenY.value = beGroupMaintenY.value
  selectedGroupNos.value = []
  activeGroupNo.value = ''
  if (rows.value.length) activeGroupNo.value = groupKey(rows.value[0])
  notice.value = `已載入 ${rows.value.length} 組、${visibleAccessories.value} 個配件（DEV 假資料）。`
  noticeKind.value = 'success'
}
function chooseGroup(row: AccessoryGroup) {
  if (!dev.value || dialog.value || queryDirty.value || !rows.value.includes(row)) return
  activeGroupNo.value = groupKey(row); selectedGroupNos.value = [groupKey(row)]
}
function toggleGroup(row: AccessoryGroup) {
  if (!dev.value || dialog.value || queryDirty.value || !rows.value.includes(row)) return
  const key = groupKey(row)
  selectedGroupNos.value = selectedGroupNos.value.includes(key) ? selectedGroupNos.value.filter((no) => no !== key) : [...selectedGroupNos.value, key]
  activeGroupNo.value = selectedGroupNos.value.length === 1 ? selectedGroupNos.value[0] : ''
}
function confirmMaintenance() {
  if (!dev.value || dialog.value || queryDirty.value || !storageReady) return
  const groupNos = selectedRows.value.map((row) => row.getGroupNo).filter(Boolean)
  if (!groupNos.length || groupNos.length !== selectedGroupNos.value.length || new Set(groupNos).size !== groupNos.length) { notice.value = '請只選取含唯一 GetGroupNo 的可見群組。'; noticeKind.value = 'error'; return }
  confirmTargets.value = [...groupNos]
  confirmSnapshot.value = JSON.stringify([currentUser.value, selectedGroupNos.value, appliedStartDate.value, appliedEndDate.value, appliedBeGroupMaintenY.value, fixture.value])
  dialog.value = 'confirm'
}
function applyMaintenance() {
  if (!dev.value || dialog.value !== 'confirm' || queryDirty.value) return
  if (confirmSnapshot.value !== JSON.stringify([currentUser.value, selectedGroupNos.value, appliedStartDate.value, appliedEndDate.value, appliedBeGroupMaintenY.value, fixture.value])) { dialog.value = null; notice.value = '群組或查詢條件已變更，請重新選取。'; noticeKind.value = 'error'; return }
  const groupNos = [...confirmTargets.value]
  const next = JSON.parse(JSON.stringify(fixture.value)) as Fixture
  const confirmedAt = nowText()
  next.groups = next.groups.map((row) => groupNos.includes(row.getGroupNo) ? { ...row, beGroupMainten: 'Y', maintenanceTime: confirmedAt } : row)
  next.details = next.details.map((row) => groupNos.includes(row.getGroupNo) ? { ...row, beGroupMainten: 'Y', maintenanceTime: confirmedAt } : row)
  if (!writeFixture(next)) { dialog.value = null; return }
  dialog.value = null
  refresh()
  notice.value = `DEV 已模擬確認 ${groupNos.length} 組配件群組；RowsAffected=${groupNos.length}。假設寫入 BeGroupMainten=Y 與 MaintenanceTime=${confirmedAt}；伺服器端寫入契約尚待確認。`
  noticeKind.value = 'success'
}
function resetDevData() {
  if (!dev.value || dialog.value !== 'reset') return
  try {
    if (!storageReady || window.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error()
    window.localStorage.removeItem(storageKey.value); storageSnapshot = null
  } catch { dialog.value = null; notice.value = 'DEV 假資料無法重設或已在其他頁面變更，原始內容未覆蓋。'; noticeKind.value = 'error'; return }
  fixture.value = seedFixture()
  startDate.value = dateMonthsAgo(2); endDate.value = dateMonthsAgo(1); beGroupMaintenY.value = true
  dialog.value = null
  refresh(); notice.value = '已重設本頁 DEV 假資料。'
}
watch([startDate, endDate, beGroupMaintenY], () => {
  selectedGroupNos.value = []; activeGroupNo.value = ''; if (storageReady) { notice.value = '查詢條件已變更，請按 Refresh。'; noticeKind.value = 'warning' }
}, { flush: 'sync' })
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  fixture.value = readFixture(); startDate.value = dateMonthsAgo(2); endDate.value = dateMonthsAgo(1); beGroupMaintenY.value = true
  selectedGroupNos.value = []; activeGroupNo.value = ''; dialog.value = null; confirmTargets.value = []; confirmSnapshot.value = ''
  notice.value = dev.value && !storageReady ? 'DEV 假資料無法讀取，原始內容未覆蓋。' : ''; noticeKind.value = dev.value && !storageReady ? 'error' : 'warning'
  if (dev.value && storageReady) refresh()
}, { flush: 'sync' })
if (dev.value && storageReady) refresh()
</script>

<template>
  <main v-if="dev" class="acc-batch-page">
    <div :inert="Boolean(dialog)">
    <header class="page-head">
      <div><p class="eyebrow">XX_PMACCBATCHMAINTENANCE_THEIL · DEV PREVIEW</p><h1>PM_配件批次保養</h1><p>依保養時間查詢 GetGroup 群組及所屬配件，選取多組後模擬批次確認。</p></div>
      <div class="head-actions"><span class="dev-tag">隔離 localStorage 假資料</span><button class="quiet" @click="dialog = 'reset'">重設假資料</button><button class="quiet" @click="emit('close')">返回</button></div>
    </header>
    <aside class="source-warning"><b>API 來源待核</b><span>WinForms 透過 HTTP 呼叫 api/AccessoryApi/GetGroupMaintenanceList 與 ConfirmGroupMaintenance；本機未找到這兩支 API 的 Controller／Service／SQL/Core。DEV 假設確認會將 BeGroupMainten 設為 Y 並更新 MaintenanceTime；實際寫入欄位、交易與 RowsAffected 語意尚未證實。</span></aside>
    <section class="panel filters">
      <label>Start Date<input v-model="startDate" type="date"></label><label>End Date<input v-model="endDate" type="date"></label>
      <label class="check-filter"><input v-model="beGroupMaintenY" type="checkbox">BeGroupMainten = Y</label>
      <button class="primary" @click="refresh">Refresh</button><span class="filter-count">{{ rows.length }} groups · {{ visibleAccessories }} accessories</span>
    </section>
    <p v-if="notice" class="notice" :class="noticeKind" role="status">{{ notice }}</p>
    <section class="grid-layout">
      <div class="panel grid-panel">
        <header class="panel-heading"><div><p class="eyebrow">GET GROUP</p><h2>群組清單</h2></div><span class="count-pill">{{ rows.length }} 組</span></header>
        <div class="table-scroll"><table><thead><tr><th>選取</th><th>GetGroupNo</th><th>GetAnsNo</th><th>COUNT</th><th>MAINTAINED</th><th>MAINTENANCE TIME</th></tr></thead><tbody>
          <tr v-for="row in rows" :key="groupKey(row)" :class="{ active: activeGroupNo === groupKey(row), selected: selectedGroupNos.includes(groupKey(row)) }" @click="chooseGroup(row)">
            <td class="check-cell"><input type="checkbox" :checked="selectedGroupNos.includes(groupKey(row))" @click.stop @change="toggleGroup(row)"></td><td class="mono">{{ row.getGroupNo || '—' }}</td><td class="mono">{{ row.getAnsNo }}</td><td class="number">{{ row.accessoryCount }}</td><td><span class="state" :class="{ yes: row.beGroupMainten === 'Y' }">{{ row.beGroupMainten || 'N' }}</span></td><td>{{ timeText(row.maintenanceTime) }}</td>
          </tr><tr v-if="!rows.length"><td colspan="6" class="empty">目前條件沒有配件群組。</td></tr>
        </tbody></table></div>
        <footer class="grid-foot">已選 {{ selectedGroupNos.length }} 組；Confirm 只送出 GetGroupNo。</footer>
      </div>
      <div class="panel grid-panel detail-panel">
        <header class="panel-heading"><div><p class="eyebrow">ACCESSORY DETAILS</p><h2>配件明細</h2></div><span class="count-pill">{{ details.length }} 個</span></header>
        <div class="table-scroll"><table><thead><tr><th>AccessoryNo</th><th>GetGroupNo</th><th>GetAnsNo</th><th>MAINTAINED</th><th>MAINTENANCE TIME</th></tr></thead><tbody>
          <tr v-for="(row, index) in details" :key="JSON.stringify([row.groupKey, row.accessoryNo, index])"><td class="mono">{{ row.accessoryNo }}</td><td class="mono">{{ row.getGroupNo || '—' }}</td><td class="mono">{{ row.getAnsNo || '—' }}</td><td><span class="state" :class="{ yes: row.beGroupMainten === 'Y' }">{{ row.beGroupMainten || 'N' }}</span></td><td>{{ timeText(row.maintenanceTime) }}</td></tr>
          <tr v-if="!details.length"><td colspan="5" class="empty">選取群組後顯示配件明細。</td></tr>
        </tbody></table></div>
        <footer class="grid-foot">多選群組時，明細合併顯示所選群組的配件。</footer>
      </div>
    </section>
    <section class="panel action-panel"><div><p class="eyebrow">BATCH ACTION</p><strong>已選 {{ selectedGroupNos.length }} 組</strong><span>使用者 {{ currentUser || '—' }} · SAP 參數由正式 Service 讀取；DEV 不讀系統參數</span></div><button class="primary" :disabled="!selectedGroupNos.length || !storageReady || queryDirty" @click="confirmMaintenance">Confirm Maintenance</button></section>
    </div>
    <div v-if="dialog" class="qa-overlay">
      <section v-if="dialog === 'confirm'" class="qa-dialog" role="alertdialog" aria-modal="true" aria-label="確認配件群組">
        <h2>確認模擬保養群組</h2><p>使用者 {{ currentUser }}；僅變更以下 DEV 假資料：</p><ul><li v-for="no in confirmTargets" :key="no">{{ no }}</li></ul>
        <button class="quiet" @click="dialog = null">取消</button> <button class="primary" @click="applyMaintenance">確認保養</button>
      </section>
      <section v-else class="qa-dialog" role="alertdialog" aria-modal="true" aria-label="重設 DEV 假資料">
        <h2>重設 DEV 假資料？</h2><p>將移除目前使用者本頁的假資料。</p><button class="quiet" @click="dialog = null">取消</button> <button class="primary" @click="resetDevData">確認重設</button>
      </section>
    </div>
  </main>
  <main v-else class="disabled-preview">PM_配件批次保養只在 Vite DEV 假資料預覽中開放。</main>
</template>

<style scoped>
.qa-overlay{position:fixed;inset:0;z-index:1200;display:grid;place-items:center;background:#14203499;padding:20px}.qa-dialog{background:#fff;padding:24px;border-radius:10px;max-height:85vh;overflow:auto;min-width:340px;color:#202c3c}
.acc-batch-page,.disabled-preview{box-sizing:border-box;width:100%;height:100%;min-height:0;overflow:auto;padding:24px 28px 34px;background:#f2f5fa;color:#202c3c;font:14px/1.45 "Segoe UI",Arial,sans-serif}
.page-head,.panel-heading{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-head{max-width:1500px;margin:0 auto 16px}.page-head h1,.panel-heading h2{margin:2px 0 4px}.page-head p{margin:4px 0;color:#65738a}.eyebrow{margin:0;color:#647594;font-size:11px;font-weight:800;letter-spacing:.09em}.head-actions{display:flex;align-items:center;gap:8px}.quiet,.primary{border:1px solid #ccd6e5;border-radius:7px;background:#fff;padding:8px 12px;color:#33435d;cursor:pointer}.primary{border-color:#245bb7;background:#245bb7;color:#fff;font-weight:700}.primary:disabled{opacity:.45;cursor:not-allowed}.dev-tag,.count-pill{border-radius:999px;background:#e8eef9;padding:5px 10px;color:#31568f;font-size:12px;font-weight:700}.source-warning{display:flex;gap:13px;max-width:1500px;margin:0 auto 14px;padding:12px 15px;border:1px solid #ead6a7;border-radius:10px;background:#fff9e9;color:#664e19}.source-warning b{white-space:nowrap}.panel{border:1px solid #dce3ee;border-radius:12px;background:#fff;box-shadow:0 5px 16px #263e5b0d}.filters{display:flex;align-items:end;gap:14px;max-width:1500px;margin:0 auto 14px;padding:14px 18px}.filters label{display:grid;gap:5px;color:#53627b;font-size:12px;font-weight:700}.filters input[type=date]{min-width:165px;border:1px solid #cbd5e2;border-radius:7px;padding:8px;background:#fff;color:#243248}.filters .check-filter{display:flex;align-items:center;gap:7px;padding:9px 0}.check-filter input{width:16px;height:16px;accent-color:#2764bd}.filter-count{margin-left:auto;color:#687792}.notice{max-width:1500px;margin:0 auto 14px;padding:10px 14px;border-radius:8px}.notice.success{background:#eaf7ee;color:#236b3c}.notice.warning{background:#fff6df;color:#765918}.notice.error{background:#ffeded;color:#9a3333}.grid-layout{display:grid;grid-template-columns:minmax(0,.95fr) minmax(0,1.05fr);gap:14px;max-width:1500px;margin:0 auto 14px}.grid-panel{min-width:0;padding:15px 17px 0}.panel-heading{padding-bottom:9px}.table-scroll{overflow:auto;margin:0 -17px}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th,td{padding:10px 11px;border-top:1px solid #e7ebf2;text-align:left}th{position:sticky;top:0;background:#f5f7fb;color:#596982;font-size:10px}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.active{background:#f3f7fd}tbody tr.selected{background:#eaf2ff}.check-cell{text-align:center;width:40px}.check-cell input{width:16px;height:16px;accent-color:#2764bd}.mono{font-family:Consolas,monospace}.number{text-align:right}.state{display:inline-block;min-width:24px;border-radius:999px;background:#f0f1f3;padding:3px 7px;text-align:center;color:#687386;font-weight:700}.state.yes{background:#e8f5ec;color:#287747}.empty{text-align:center;padding:26px;color:#8491a4}.grid-foot{display:flex;justify-content:space-between;gap:10px;padding:11px 0;color:#687792;font-size:12px}.action-panel{display:flex;align-items:center;justify-content:space-between;gap:18px;max-width:1500px;margin:0 auto;padding:15px 18px}.action-panel div{display:grid;gap:3px}.action-panel span{color:#687792;font-size:12px}.disabled-preview{padding:30px;background:#f6f8fb;color:#68768b}
@media(max-width:960px){.acc-batch-page{padding:16px}.page-head,.panel-heading,.action-panel{align-items:flex-start;flex-direction:column}.head-actions{flex-wrap:wrap}.filters{align-items:stretch;flex-wrap:wrap}.filters label,.filters input[type=date]{width:100%}.filter-count{margin:0}.grid-layout{grid-template-columns:1fr}.source-warning{align-items:flex-start;flex-direction:column}}
</style>

<script setup lang="ts">
import { computed, ref } from 'vue'

type HistoryRow = {
  // UI-only identity for these in-memory fixtures; not a production database key.
  fixtureId: string
  jobNo: string
  status: string
  returnMsg: string
  serverName: string
  startTime: string
  endTime: string
  runTimeSec: number
  memo: string
}

const props = defineProps<{ developmentPreview: boolean }>()
const emit = defineEmits<{ close: [] }>()

function localDateTime(value: Date): string {
  const local = new Date(value.getTime() - value.getTimezoneOffset() * 60_000)
  return local.toISOString().slice(0, 19)
}
function fromInput(value: string): Date | null {
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? null : date
}
function stamp(minutesAgo: number): string {
  return localDateTime(new Date(Date.now() - minutesAgo * 60_000))
}
function makeTodayStart(): string {
  const date = new Date()
  date.setHours(0, 0, 0, 0)
  return localDateTime(date)
}

const collisionStart = stamp(48)
const collisionEnd = stamp(47)
const rows = ref<HistoryRow[]>([
  { fixtureId: 'fixture-1', jobNo: 'DEV-AR-001', status: 'Success', returnMsg: 'DEV 合成排程完成。', serverName: 'DEV-WORKER-AUTO', startTime: collisionStart, endTime: collisionEnd, runTimeSec: 62, memo: '每日自動同步（合成資料）' },
  { fixtureId: 'fixture-6', jobNo: 'DEV-AR-001', status: 'Fail', returnMsg: 'DEV 同時間不同狀態的合成紀錄。', serverName: 'DEV-WORKER-AUTO', startTime: collisionStart, endTime: collisionEnd, runTimeSec: 62, memo: '選取識別測試（合成資料）' },
  { fixtureId: 'fixture-2', jobNo: 'DEV-AR-002', status: 'Fail', returnMsg: 'DEV 合成錯誤：來源暫時不可用。', serverName: 'DEV-WORKER-B', startTime: stamp(115), endTime: stamp(114), runTimeSec: 14, memo: '失敗案例（合成資料）' },
  { fixtureId: 'fixture-3', jobNo: 'DEV-AR-004', status: 'Fail', returnMsg: 'Job not finish, it was system interrupted', serverName: 'DEV-WORKER-AUTO', startTime: stamp(205), endTime: '', runTimeSec: -1, memo: 'Please check system problem' },
  { fixtureId: 'fixture-4', jobNo: 'DEV-AR-001', status: 'Success', returnMsg: 'DEV 合成排程完成。', serverName: 'DEV-WORKER-AUTO', startTime: stamp(29 * 60), endTime: stamp(29 * 60 - 1), runTimeSec: 57, memo: '昨日執行（合成資料）' },
  { fixtureId: 'fixture-5', jobNo: 'DEV-AR-003', status: 'Success', returnMsg: 'DEV 合成排程完成。', serverName: 'DEV-WORKER-B', startTime: stamp(38), endTime: stamp(36), runTimeSec: 119, memo: '手動佇列案例（合成資料）' },
])

const jobNo = ref('')
const serverName = ref('')
const startTime = ref(makeTodayStart())
const endTime = ref(localDateTime(new Date()))
const applied = ref({ jobNo: '', serverName: '', startTime: startTime.value, endTime: endTime.value })
const hasQueried = ref(false)
const activeKey = ref('')
const selectedKeys = ref<string[]>([])
const detailRow = ref<HistoryRow | null>(null)
const notice = ref('設定條件後按查詢。查詢與刪除只在此頁面記憶體中操作。')
const noticeTone = ref<'info' | 'success' | 'warning'>('info')

function rowKey(row: HistoryRow): string { return row.fixtureId }
const visibleRows = computed(() => hasQueried.value ? rows.value.filter((row) => {
  const key = rowKey(row)
  if (applied.value.jobNo && row.jobNo !== applied.value.jobNo) return false
  if (applied.value.serverName && row.serverName !== applied.value.serverName) return false
  const start = fromInput(applied.value.startTime)
  const end = fromInput(applied.value.endTime)
  const rowStart = fromInput(row.startTime)
  const rowEnd = fromInput(row.endTime)
  if (start && (!rowStart || rowStart < start)) return false
  // Legacy Core uses EndTime <= requested EndTime; NULL EndTime rows do not match.
  if (end && (!rowEnd || rowEnd > end)) return false
  return Boolean(key)
}) : [])
const selectedRows = computed(() => visibleRows.value.filter((row) => selectedKeys.value.includes(rowKey(row))))
const allVisibleSelected = computed(() => visibleRows.value.length > 0 && visibleRows.value.every((row) => selectedKeys.value.includes(rowKey(row))))
const jobOptions = computed(() => Array.from(new Set(rows.value.map((row) => row.jobNo))).sort())
const serverOptions = computed(() => Array.from(new Set(rows.value.map((row) => row.serverName))).sort())

function showNotice(message: string, tone: 'info' | 'success' | 'warning' = 'info'): void {
  notice.value = message
  noticeTone.value = tone
}
function queryHistory(): void {
  const start = fromInput(startTime.value)
  const end = fromInput(endTime.value)
  if (!start || !end || start > end) {
    hasQueried.value = false
    selectedKeys.value = []
    activeKey.value = ''
    detailRow.value = null
    showNotice(!start || !end ? '請輸入有效的起始與結束時間。' : '起始時間不可晚於結束時間。', 'warning')
    return
  }
  applied.value = { jobNo: jobNo.value.trim(), serverName: serverName.value.trim(), startTime: startTime.value, endTime: endTime.value }
  selectedKeys.value = []
  activeKey.value = ''
  detailRow.value = null
  hasQueried.value = true
  showNotice(`查詢完成：符合條件 ${visibleRows.value.length} 筆合成紀錄。`, 'success')
}
function toggleRow(row: HistoryRow): void {
  const key = rowKey(row)
  const removing = selectedKeys.value.includes(key)
  selectedKeys.value = removing ? selectedKeys.value.filter((item) => item !== key) : [...selectedKeys.value, key]
  activeKey.value = removing ? (selectedKeys.value.at(-1) ?? '') : key
}
function activateRow(row: HistoryRow): void { activeKey.value = rowKey(row); selectedKeys.value = [activeKey.value] }
function toggleAllVisible(): void {
  if (allVisibleSelected.value) {
    const visible = new Set(visibleRows.value.map(rowKey))
    selectedKeys.value = selectedKeys.value.filter((key) => !visible.has(key))
  } else selectedKeys.value = Array.from(new Set([...selectedKeys.value, ...visibleRows.value.map(rowKey)]))
  if (!selectedKeys.value.includes(activeKey.value)) activeKey.value = selectedKeys.value.at(-1) ?? ''
}
function openDetail(): void {
  detailRow.value = rows.value.find((row) => rowKey(row) === activeKey.value) ?? null
}
function deleteSelected(): void {
  const targets = selectedRows.value
  if (!targets.length) { showNotice('請先選取要刪除的紀錄。', 'warning'); return }
  const names = targets.map((row) => `${row.jobNo} · ${row.status} @ ${row.startTime.replace('T', ' ')}`).join('\n')
  if (!window.confirm(`確定刪除以下 ${targets.length} 筆合成歷史紀錄？\n${names}\n\n只會從目前 DEV 頁面移除。`)) return
  const removed = new Set(targets.map(rowKey))
  rows.value = rows.value.filter((row) => !removed.has(rowKey(row)))
  selectedKeys.value = selectedKeys.value.filter((key) => !removed.has(key))
  if (removed.has(activeKey.value)) activeKey.value = ''
  showNotice(`已從本頁移除 ${targets.length} 筆合成紀錄；沒有呼叫服務或資料庫。`, 'success')
}
function formatTime(value: string): string { return value ? value.replace('T', ' ') : '—' }
</script>

<template>
  <section class="history-page">
    <template v-if="props.developmentPreview">
      <header class="page-header">
        <div><p class="eyebrow">AUTO RUN / AT102 · DEVELOPMENT PREVIEW</p><h1>排程歷史紀錄查詢</h1><p class="page-subtitle">依工作編號、執行伺服器與執行時間查詢 AutoRun 紀錄</p></div>
        <button class="close-button" type="button" @click="emit('close')">返回</button>
      </header>
      <div class="dev-banner" :class="'tone-' + noticeTone" role="status"><span class="banner-mark">DEV</span><span>{{ notice }}</span></div>

      <section class="filter-card" aria-label="查詢條件">
        <label class="filter-field"><span>JobNo</span><input v-model="jobNo" list="autorun-job-options" placeholder="全部工作" /><datalist id="autorun-job-options"><option v-for="value in jobOptions" :key="value" :value="value" /></datalist></label>
        <label class="filter-field"><span>ServerName</span><input v-model="serverName" list="autorun-server-options" placeholder="全部伺服器" /><datalist id="autorun-server-options"><option v-for="value in serverOptions" :key="value" :value="value" /></datalist></label>
        <label class="filter-field"><span>Start Time</span><input v-model="startTime" type="datetime-local" step="1" /></label>
        <label class="filter-field"><span>End Time</span><input v-model="endTime" type="datetime-local" step="1" /></label>
        <button class="button button-primary query-button" type="button" @click="queryHistory">查詢</button>
      </section>

      <section class="results-card">
        <div class="results-toolbar">
          <div><h2>執行紀錄</h2><p>{{ hasQueried ? `${visibleRows.length} 筆符合上次查詢條件` : '尚未查詢' }}<span v-if="selectedRows.length"> · 已選取 {{ selectedRows.length }} 筆</span></p></div>
          <div class="toolbar-actions"><button class="button" type="button" :disabled="!activeKey" @click="openDetail">詳細資料</button><button class="button button-danger" type="button" :disabled="!selectedRows.length" @click="deleteSelected">刪除選取</button></div>
        </div>
        <div class="table-wrap">
          <table>
            <thead><tr><th class="check-cell"><input type="checkbox" aria-label="全選可見紀錄" :checked="allVisibleSelected" @change="toggleAllVisible" /></th><th>JobNo</th><th>Status</th><th>ServiceMessage</th><th>ServerName</th><th>StartTime</th><th>EndTime</th><th class="number-cell">RunTime_Sec</th><th>Memo</th></tr></thead>
            <tbody>
              <tr v-for="row in visibleRows" :key="rowKey(row)" :class="{ active: activeKey === rowKey(row) }" @click="activateRow(row)" @dblclick="openDetail">
                <td class="check-cell" @click.stop><input type="checkbox" :checked="selectedKeys.includes(rowKey(row))" :aria-label="`選取 ${row.jobNo} ${row.status} ${formatTime(row.startTime)}`" @change="toggleRow(row)" /></td>
                <td class="mono job-cell">{{ row.jobNo }}</td><td><span class="status-pill" :class="row.status === 'Success' ? 'status-success' : 'status-fail'">{{ row.status }}</span></td>
                <td class="message-cell" :title="row.returnMsg">{{ row.returnMsg }}</td><td class="mono">{{ row.serverName }}</td><td class="mono time-cell">{{ formatTime(row.startTime) }}</td><td class="mono time-cell">{{ formatTime(row.endTime) }}</td><td class="number-cell mono">{{ row.runTimeSec }}</td><td class="memo-cell" :title="row.memo">{{ row.memo }}</td>
              </tr>
              <tr v-if="!visibleRows.length"><td colspan="9" class="empty-cell">{{ hasQueried ? '沒有符合條件的合成紀錄' : '設定條件後按查詢' }}</td></tr>
            </tbody>
          </table>
        </div>
        <footer class="table-footer"><span>資料來源：本頁合成 AutoRun 歷史資料</span><span>詳細資料為唯讀；刪除只作用於目前頁面記憶體</span></footer>
      </section>

      <div v-if="detailRow" class="modal-backdrop" @click.self="detailRow = null" @keydown.esc="detailRow = null">
        <section class="detail-dialog" role="dialog" aria-modal="true" aria-labelledby="detail-title">
          <header class="dialog-header"><div><p class="eyebrow">READ ONLY · DEV DATA</p><h2 id="detail-title">執行記錄詳細資料</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="detailRow = null">×</button></header>
          <dl class="detail-grid">
            <div><dt>JobNo</dt><dd class="mono">{{ detailRow.jobNo }}</dd></div><div><dt>Status</dt><dd>{{ detailRow.status }}</dd></div><div><dt>ServerName</dt><dd class="mono">{{ detailRow.serverName }}</dd></div><div><dt>RunTime_Sec</dt><dd class="mono">{{ detailRow.runTimeSec }}</dd></div><div><dt>StartTime</dt><dd class="mono">{{ formatTime(detailRow.startTime) }}</dd></div><div><dt>EndTime</dt><dd class="mono">{{ formatTime(detailRow.endTime) }}</dd></div>
            <div class="wide-field"><dt>ServiceMessage</dt><dd class="multiline">{{ detailRow.returnMsg || '—' }}</dd></div><div class="wide-field"><dt>Memo</dt><dd class="multiline">{{ detailRow.memo || '—' }}</dd></div>
          </dl>
          <footer class="dialog-footer"><button class="button button-primary" type="button" @click="detailRow = null">關閉</button></footer>
        </section>
      </div>
    </template>
    <section v-else class="unavailable-card"><p class="eyebrow">AT102</p><h1>排程歷史紀錄查詢</h1><p>此頁目前只提供 DEV 假資料預覽；尚未連接正式服務。</p><button class="button" type="button" @click="emit('close')">返回</button></section>
  </section>
</template>

<style scoped>
.history-page{--ink:#172b3b;--muted:#687b8b;--line:#dbe4eb;--accent:#126b78;display:flex;flex-direction:column;gap:18px;min-height:100%;padding:24px;background:#f4f7f9;color:var(--ink)}
.page-header,.results-toolbar,.dialog-header{display:flex;align-items:center;justify-content:space-between;gap:16px}.page-header h1,.dialog-header h2{margin:3px 0;font-size:25px;letter-spacing:.01em}.eyebrow{margin:0;color:#337c85;font-size:11px;font-weight:800;letter-spacing:.14em}.page-subtitle,.results-toolbar p{margin:5px 0 0;color:var(--muted);font-size:13px}.close-button,.button,.icon-button{border:1px solid #cad6df;border-radius:8px;background:#fff;color:#243b4e;font:inherit;font-weight:650;cursor:pointer}.close-button{padding:9px 16px}.button{padding:9px 13px;font-size:13px}.button:hover,.close-button:hover{border-color:#82aeb5;background:#f5fbfb}.button:disabled{cursor:not-allowed;opacity:.45}.button-primary{border-color:#126b78;background:#126b78;color:#fff}.button-primary:hover{border-color:#0b5864;background:#0b5864}.button-danger{border-color:#e5c5c2;color:#a4473e}.button-danger:hover{border-color:#d99690;background:#fff8f7}.dev-banner{display:flex;align-items:center;gap:12px;border:1px solid #b8d9db;border-radius:10px;padding:12px 15px;background:#eaf6f6;color:#315c63;font-size:13px}.tone-success{border-color:#bbdfca;background:#edf8f0;color:#356347}.tone-warning{border-color:#ead3a8;background:#fff8e8;color:#785b27}.banner-mark{border-radius:5px;padding:4px 7px;background:#d1e9e9;color:#125d68;font-size:10px;font-weight:850;letter-spacing:.1em}.filter-card,.results-card,.unavailable-card{border:1px solid var(--line);border-radius:12px;background:#fff;box-shadow:0 4px 15px #1c34400a}.filter-card{display:grid;grid-template-columns:1fr 1fr 1.2fr 1.2fr auto;align-items:end;gap:12px;padding:16px}.filter-field{display:flex;min-width:0;flex-direction:column;gap:6px;color:#536878;font-size:12px;font-weight:700}.filter-field input{width:100%;min-width:0;height:38px;border:1px solid #d2dde5;border-radius:7px;padding:0 10px;background:#fff;color:#1d3446;font:inherit;font-weight:450}.filter-field input:focus{outline:2px solid #b6dce0;border-color:#72aeb5}.query-button{height:38px;min-width:82px}.results-card{overflow:hidden}.results-toolbar{padding:16px 18px;border-bottom:1px solid var(--line)}.results-toolbar h2{margin:0;font-size:17px}.results-toolbar p{font-size:12px}.toolbar-actions{display:flex;gap:8px}.table-wrap{overflow:auto;max-height:calc(100vh - 345px)}table{width:100%;border-collapse:collapse;font-size:12px;white-space:nowrap}thead{position:sticky;top:0;z-index:1;background:#f2f6f8;color:#536878}th,td{padding:11px 10px;border-bottom:1px solid #e8edf1;text-align:left}th{font-size:11px;font-weight:750}tbody tr{cursor:pointer}tbody tr:hover{background:#f7fbfc}tbody tr.active{background:#edf7f8}.check-cell{width:36px;text-align:center}.check-cell input{accent-color:#126b78}.mono{font-family:Consolas,'SFMono-Regular',monospace;font-size:11px}.job-cell{color:#155f70;font-weight:700}.message-cell,.memo-cell{max-width:220px;overflow:hidden;text-overflow:ellipsis}.time-cell{color:#455b6d}.number-cell{text-align:right;font-variant-numeric:tabular-nums}.status-pill{display:inline-flex;border-radius:999px;padding:4px 8px;font-size:10px;font-weight:750}.status-success{background:#e6f4ea;color:#34724b}.status-fail{background:#fff0ed;color:#a94c40}.empty-cell{padding:40px 12px;text-align:center;color:#8292a0}.table-footer{display:flex;justify-content:space-between;gap:16px;padding:10px 16px;color:#84929d;font-size:10px}.modal-backdrop{position:fixed;inset:0;z-index:50;display:grid;place-items:center;padding:20px;background:#10233288}.detail-dialog{width:min(700px,100%);border-radius:14px;background:#fff;box-shadow:0 20px 65px #10233244}.dialog-header{padding:20px 22px;border-bottom:1px solid var(--line)}.dialog-header h2{font-size:20px}.icon-button{width:34px;height:34px;font-size:22px;line-height:1}.detail-grid{display:grid;grid-template-columns:1fr 1fr;gap:0;margin:0;padding:8px 22px 16px}.detail-grid>div{padding:11px 8px;border-bottom:1px solid #edf1f4}.detail-grid dt{margin-bottom:5px;color:#718291;font-size:11px;font-weight:700}.detail-grid dd{margin:0;color:#263d4e;font-size:13px}.wide-field{grid-column:1/-1}.multiline{min-height:36px;white-space:pre-wrap;overflow-wrap:anywhere}.dialog-footer{display:flex;justify-content:flex-end;padding:14px 22px 20px}.unavailable-card{margin:auto;padding:36px;max-width:520px}.unavailable-card h1{margin:6px 0}.unavailable-card p:not(.eyebrow){color:var(--muted)}
@media(max-width:1050px){.filter-card{grid-template-columns:1fr 1fr}.query-button{grid-column:2}.table-wrap{max-height:none}.table-footer{flex-direction:column;gap:4px}}
@media(max-width:680px){.history-page{padding:14px}.page-header{align-items:flex-start}.page-header h1{font-size:21px}.filter-card{grid-template-columns:1fr}.query-button{grid-column:auto}.results-toolbar{align-items:flex-start;flex-direction:column}.toolbar-actions{width:100%;flex-wrap:wrap}.detail-grid{grid-template-columns:1fr}.wide-field{grid-column:auto}.dialog-header{padding:16px}.detail-grid{padding:6px 14px 12px}}
</style>

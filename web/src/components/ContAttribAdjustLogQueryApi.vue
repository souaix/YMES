<script setup lang="ts">
import { onUnmounted, ref, watch } from 'vue'

type ReportRow = {
  logGroupSerial: string | null
  lotNo: string
  opNo: string | null
  opName: string | null
  inputQty: number | null
  goodQty: number | null
  failQty: number | null
  startTime: string | null
  endTime: string | null
  mono: string | null
}
type AdjustmentRow = {
  componentNo: string | null
  attribNo: string
  attribName: string | null
  attribValueOrg: string | null
  attribValueNew: string | null
  description: string | null
  revisor: string
  reviseDate: string
}
type PageInfo = { page: number; hasMore: boolean }

const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const pageSize = 50
const lotNo = ref('')
const appliedLotNo = ref('')
const reportRows = ref<ReportRow[]>([])
const reportPage = ref(1)
const reportHasMore = ref(false)
const reportSearched = ref(false)
const selectedRow = ref<ReportRow | null>(null)
const reportLoading = ref(false)
const reportError = ref('')
const reportMessage = ref('輸入 Lot No 後查詢。選取一筆報工歷程，再按「載入異動明細」。')

const detailVisible = ref(false)
const detailKind = ref<'lot' | 'component'>('lot')
const detailRows = ref<AdjustmentRow[]>([])
const detailPage = ref(1)
const detailHasMore = ref(false)
const detailLoading = ref(false)
const detailError = ref('')
const detailMessage = ref('選擇報工記錄後載入其異動明細。')
let reportEpoch = 0
let detailEpoch = 0

onUnmounted(() => { reportEpoch += 1; detailEpoch += 1 })
watch(() => props.apiBaseUrl, () => {
  reportEpoch += 1
  detailEpoch += 1
  reportLoading.value = false
  detailLoading.value = false
  reportRows.value = []
  reportSearched.value = false
  selectedRow.value = null
  reportError.value = ''
  detailRows.value = []
  detailVisible.value = false
  detailError.value = ''
  reportMessage.value = 'API 位址已變更，請重新查詢。'
  detailMessage.value = '請重新查詢 Lot 並選取報工記錄。'
})

function apiUrl(path: string, params: Record<string, string | number>): URL {
  const base = props.apiBaseUrl.trim()
  if (!base) throw new Error('目前環境尚未設定 API 位址。')
  const url = new URL(base, window.location.origin)
  if (url.protocol !== 'https:' && url.hostname !== 'localhost' && url.hostname !== '127.0.0.1')
    throw new Error('API 連線必須使用 HTTPS。')
  url.pathname = `${url.pathname.replace(/\/+$/, '')}/api/reports/cont-attrib-adjust-logs${path}`
  url.search = ''
  Object.entries(params).forEach(([key, value]) => url.searchParams.set(key, String(value)))
  return url
}

function pageInfo(response: Response, fallbackPage: number): PageInfo {
  return {
    page: Number(response.headers.get('X-Page')) || fallbackPage,
    hasMore: response.headers.get('X-Has-More')?.toLowerCase() === 'true',
  }
}

async function requestRows<T>(url: URL): Promise<{ rows: T[]; response: Response }> {
  const response = await fetch(url, {
    method: 'GET', credentials: 'include', cache: 'no-store', headers: { Accept: 'application/json' },
  })
  const body = await response.json().catch(() => null) as unknown
  if (!response.ok) {
    const problem = body && typeof body === 'object' ? body as { detail?: string; title?: string } : null
    throw new Error(errorText(response.status, problem?.detail || problem?.title))
  }
  if (!Array.isArray(body)) throw new Error('API 回傳格式不符，請聯絡系統管理員。')
  return { rows: body as T[], response }
}

function errorText(status: number, detail?: string): string {
  if (status === 400) return detail || '查詢條件無效，請確認 Lot No 與分頁條件。'
  if (status === 401) return '登入狀態已失效，請重新登入後再查詢。'
  if (status === 404) return detail || '找不到這筆報工歷程，請重新查詢後再選取。'
  if (status === 409) return detail || '此報工序號對應多個批號，無法安全判定異動歸屬。'
  if (status === 503) return detail || '目前無法查詢製程特性值調整記錄，請稍後重試。'
  return detail || `查詢失敗（HTTP ${status}）。`
}

function resetDetails(message: string): void {
  detailEpoch += 1
  detailVisible.value = false
  detailRows.value = []
  detailPage.value = 1
  detailHasMore.value = false
  detailLoading.value = false
  detailError.value = ''
  detailMessage.value = message
}

async function searchReports(targetPage = 1): Promise<void> {
  const epoch = ++reportEpoch
  reportLoading.value = false
  reportError.value = ''
  detailError.value = ''
  const normalized = lotNo.value.trim().toUpperCase()
  lotNo.value = normalized
  if (!normalized || normalized.length > 50) {
    reportRows.value = []
    reportSearched.value = false
    selectedRow.value = null
    resetDetails('輸入有效 Lot No 後查詢。')
    reportError.value = 'Lot No 必填，去除空白後長度須在 1 至 50 個字元。'
    reportMessage.value = ''
    return
  }
  appliedLotNo.value = normalized
  reportLoading.value = true
  reportRows.value = []
  reportPage.value = targetPage
  reportHasMore.value = false
  reportSearched.value = false
  selectedRow.value = null
  resetDetails('選取一筆報工記錄後載入其異動明細。')
  reportMessage.value = '正在查詢正式報工歷程…'
  try {
    const { rows, response } = await requestRows<ReportRow>(apiUrl('', { lotNo: normalized, page: targetPage, pageSize }))
    if (epoch !== reportEpoch) return
    const info = pageInfo(response, targetPage)
    reportRows.value = rows
    reportPage.value = info.page
    reportHasMore.value = info.hasMore
    reportSearched.value = true
    reportMessage.value = rows.length ? `查詢完成：第 ${info.page} 頁，共 ${rows.length} 筆。` : '查無符合條件的報工歷程。'
  } catch (cause) {
    if (epoch !== reportEpoch) return
    reportError.value = cause instanceof Error ? cause.message : '查詢失敗，請稍後重試。'
    reportMessage.value = ''
  } finally {
    if (epoch === reportEpoch) reportLoading.value = false
  }
}

function selectRow(row: ReportRow): void {
  selectedRow.value = row
  resetDetails(row.logGroupSerial ? '按「載入異動明細」查詢此報工記錄。' : '此報工列沒有 LogGroupSerial，無法查詢異動明細。')
}

async function loadDetails(targetPage = 1): Promise<void> {
  const selected = selectedRow.value
  if (!selected?.logGroupSerial) {
    detailError.value = '請選擇具有 LogGroupSerial 的報工記錄。'
    return
  }
  const epoch = ++detailEpoch
  detailVisible.value = true
  detailLoading.value = true
  detailRows.value = []
  detailPage.value = targetPage
  detailHasMore.value = false
  detailError.value = ''
  detailMessage.value = '正在查詢正式異動明細…'
  try {
    const { rows, response } = await requestRows<AdjustmentRow>(apiUrl('/details', {
      lotNo: appliedLotNo.value,
      logGroupSerial: selected.logGroupSerial,
      kind: detailKind.value,
      page: targetPage,
      pageSize,
    }))
    if (epoch !== detailEpoch) return
    const info = pageInfo(response, targetPage)
    detailRows.value = rows
    detailPage.value = info.page
    detailHasMore.value = info.hasMore
    detailMessage.value = rows.length ? `查詢完成：第 ${info.page} 頁，共 ${rows.length} 筆。` : '此類別沒有符合的異動明細。'
  } catch (cause) {
    if (epoch !== detailEpoch) return
    detailError.value = cause instanceof Error ? cause.message : '查詢失敗，請稍後重試。'
    detailMessage.value = ''
  } finally {
    if (epoch === detailEpoch) detailLoading.value = false
  }
}

function switchKind(kind: 'lot' | 'component'): void {
  if (detailKind.value === kind) return
  detailKind.value = kind
  if (detailVisible.value && selectedRow.value?.logGroupSerial) void loadDetails(1)
}

function formatTime(value: string | null): string {
  if (!value) return '—'
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value
  const pad = (part: number) => String(part).padStart(2, '0')
  return `${date.getFullYear()}/${pad(date.getMonth() + 1)}/${pad(date.getDate())} ${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}
function formatQty(value: number | null): string {
  return value === null ? '—' : Number(value).toLocaleString('zh-TW', { maximumFractionDigits: 4 })
}
</script>

<template>
  <section class="rt801-api" aria-label="生產批作業站製程特性值調整記錄">
    <header class="rt801-api__header">
      <div><p class="rt801-api__eyebrow">RPT · RT801</p><h1>生產批作業站製程特性值調整記錄</h1></div>
      <button type="button" class="rt801-api__button" @click="emit('close')">Close (X)</button>
    </header>
    <p class="rt801-api__notice" role="status" aria-live="polite">{{ reportError || reportMessage }}</p>
    <form class="rt801-api__query" @submit.prevent="searchReports(1)">
      <label for="rt801-lot">Lot No</label>
      <input id="rt801-lot" v-model="lotNo" maxlength="50" autocomplete="off" :disabled="reportLoading">
      <button type="submit" class="rt801-api__button rt801-api__button--primary" :disabled="reportLoading">{{ reportLoading ? '查詢中…' : '查詢' }}</button>
    </form>

    <section class="rt801-api__panel">
      <header class="rt801-api__section-head"><h2>報工歷程</h2><span>第 {{ reportPage }} 頁</span></header>
      <div class="rt801-api__table-wrap"><table class="rt801-api__reports"><thead><tr><th>Lot No</th><th>OP No</th><th>OP Name</th><th>Input Qty</th><th>Good Qty</th><th>Fail Qty</th><th>Start Time</th><th>End Time</th></tr></thead>
        <tbody>
          <tr v-for="(row, index) in reportRows" :key="`${row.logGroupSerial || 'none'}|${row.opNo || ''}|${row.startTime || ''}|${index}`" tabindex="0" :class="{ selected: selectedRow === row }" :aria-selected="selectedRow === row" @click="selectRow(row)" @keydown.enter.space.prevent="selectRow(row)">
            <td>{{ row.lotNo }}</td><td>{{ row.opNo || '—' }}</td><td>{{ row.opName || '—' }}</td><td class="numeric">{{ formatQty(row.inputQty) }}</td><td class="numeric">{{ formatQty(row.goodQty) }}</td><td class="numeric">{{ formatQty(row.failQty) }}</td><td>{{ formatTime(row.startTime) }}</td><td>{{ formatTime(row.endTime) }}</td>
          </tr>
          <tr v-if="reportLoading"><td colspan="8" class="empty">正在讀取正式資料…</td></tr>
          <tr v-else-if="reportSearched && !reportRows.length"><td colspan="8" class="empty">查無符合條件的報工歷程。</td></tr>
          <tr v-else-if="!reportSearched"><td colspan="8" class="empty">輸入 Lot No 後查詢。</td></tr>
        </tbody>
      </table></div>
      <div v-if="reportSearched" class="rt801-api__pager"><span>第 {{ reportPage }} 頁</span><button type="button" :disabled="reportLoading || reportPage <= 1" @click="searchReports(reportPage - 1)">上一頁</button><button type="button" :disabled="reportLoading || !reportHasMore" @click="searchReports(reportPage + 1)">下一頁</button></div>
      <div class="rt801-api__detail-action"><span>{{ selectedRow?.logGroupSerial ? `LogGroupSerial：${selectedRow.logGroupSerial}` : '選取報工列以查看異動明細。' }}</span><button type="button" class="rt801-api__button" :disabled="reportLoading || detailLoading || !selectedRow?.logGroupSerial" @click="loadDetails(1)">載入異動明細</button></div>
    </section>

    <section v-if="detailVisible" class="rt801-api__panel rt801-api__detail">
      <header class="rt801-api__section-head"><h2>異動明細</h2><span>{{ appliedLotNo }} · {{ selectedRow?.logGroupSerial }}</span></header>
      <nav class="rt801-api__tabs" aria-label="異動明細類別"><button type="button" :class="{ active: detailKind === 'lot' }" :disabled="detailLoading" @click="switchKind('lot')">Lot Attrib</button><button type="button" :class="{ active: detailKind === 'component' }" :disabled="detailLoading" @click="switchKind('component')">Component Attrib</button></nav>
      <p class="rt801-api__notice" role="status" aria-live="polite">{{ detailError || detailMessage }}</p>
      <div class="rt801-api__table-wrap"><table><thead><tr><th>Component No</th><th>Attrib No</th><th>Attrib Name</th><th>原值</th><th>新值</th><th>異動原因</th><th>異動人員</th><th>異動時間</th></tr></thead>
        <tbody>
          <tr v-for="(row, index) in detailRows" :key="`${row.componentNo || ''}|${row.attribNo}|${row.reviseDate}|${index}`"><td>{{ row.componentNo || '—' }}</td><td>{{ row.attribNo }}</td><td>{{ row.attribName || '—' }}</td><td>{{ row.attribValueOrg ?? '—' }}</td><td>{{ row.attribValueNew ?? '—' }}</td><td>{{ row.description || '—' }}</td><td>{{ row.revisor }}</td><td>{{ formatTime(row.reviseDate) }}</td></tr>
          <tr v-if="detailLoading"><td colspan="8" class="empty">正在讀取異動明細…</td></tr>
          <tr v-else-if="!detailRows.length && !detailError"><td colspan="8" class="empty">此類別沒有符合的異動明細。</td></tr>
        </tbody>
      </table></div>
      <div class="rt801-api__pager"><span>第 {{ detailPage }} 頁</span><button type="button" :disabled="detailLoading || detailPage <= 1" @click="loadDetails(detailPage - 1)">上一頁</button><button type="button" :disabled="detailLoading || !detailHasMore" @click="loadDetails(detailPage + 1)">下一頁</button></div>
    </section>
    <p class="rt801-api__footnote">正式模式唯讀；資料由登入保護 API 提供，不載入 DEV fixture。</p>
  </section>
</template>

<style scoped>
.rt801-api{box-sizing:border-box;display:flex;min-height:0;height:100%;flex-direction:column;gap:9px;padding:12px;background:#f7f5ee;color:var(--ink,#26251f);font:inherit}.rt801-api__header{display:flex;align-items:center;justify-content:space-between;gap:12px}.rt801-api__header h1{margin:0;font-size:1.2rem}.rt801-api__eyebrow{margin:0 0 3px;color:var(--muted,#777366);font-size:.76rem;letter-spacing:.05em}.rt801-api__notice{min-height:1.4em;margin:0;color:var(--muted,#625f54)}.rt801-api__query{display:flex;flex-wrap:wrap;align-items:center;gap:8px;padding:10px;border:1px solid #cbc7b8;background:#fffefa}.rt801-api__query input{box-sizing:border-box;min-width:min(400px,60vw);min-height:30px;padding:4px 7px;border:1px solid #aaa696;border-radius:2px;font:inherit}.rt801-api__button,.rt801-api__pager button,.rt801-api__tabs button{min-height:29px;padding:4px 10px;border:1px solid #615e52;border-radius:3px;background:#fff;color:inherit;font:inherit;cursor:pointer}.rt801-api__button--primary,.rt801-api__tabs button.active{background:#3b3930;color:#fff}.rt801-api__button:disabled,.rt801-api__pager button:disabled,.rt801-api__tabs button:disabled{cursor:wait;opacity:.55}.rt801-api__panel{display:flex;min-height:0;flex-direction:column;gap:7px;padding:9px;border:1px solid #cbc7b8;background:#fffefa}.rt801-api__section-head{display:flex;align-items:center;justify-content:space-between;gap:10px}.rt801-api__section-head h2{margin:0;font-size:1rem}.rt801-api__section-head span,.rt801-api__footnote{color:var(--muted,#777366);font-size:.78rem}.rt801-api__table-wrap{min-height:100px;max-height:38vh;overflow:auto;border:1px solid #e1ded4}.rt801-api table{width:100%;min-width:1000px;border-collapse:collapse;font-size:.82rem}.rt801-api th,.rt801-api td{padding:6px 8px;border-bottom:1px solid #e1ded4;text-align:left;white-space:nowrap}.rt801-api th{position:sticky;top:0;z-index:1;background:#ece9de}.rt801-api tbody tr[tabindex]{cursor:pointer}.rt801-api tbody tr.selected{background:#e8e4d7}.rt801-api .numeric{text-align:right;font-variant-numeric:tabular-nums}.rt801-api .empty{text-align:center;color:var(--muted,#777366);padding:16px}.rt801-api__pager,.rt801-api__detail-action{display:flex;align-items:center;justify-content:flex-end;gap:7px}.rt801-api__pager span,.rt801-api__detail-action span{margin-right:auto;color:var(--muted,#777366);font-size:.8rem}.rt801-api__tabs{display:flex;gap:6px}.rt801-api__detail{flex:1}.rt801-api__detail .rt801-api__table-wrap{max-height:32vh}.rt801-api__footnote{margin:0}
</style>

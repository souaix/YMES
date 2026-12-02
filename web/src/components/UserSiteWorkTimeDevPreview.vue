<script setup lang="ts">
import { computed, ref, watch } from 'vue'

type WorkTimeTemplate = {
  templateNo: string
  startTime: string
  endTime: string
  exceptTime: number
  color: string
}
type WorkTimeEntry = WorkTimeTemplate & {
  workDate: string
  actualTime: number
}
type CalendarCell = number | null

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const siteNo = 'SITE-DEMO'
const templates: WorkTimeTemplate[] = [
  { templateNo: 'DAY-STD', startTime: '08:00', endTime: '17:00', exceptTime: 60, color: '#DCEBFA' },
  { templateNo: 'DAY-SHORT', startTime: '08:00', endTime: '16:00', exceptTime: 45, color: '#E2F3E9' },
  { templateNo: 'NIGHT-12H', startTime: '20:00', endTime: '08:00', exceptTime: 30, color: '#EEE5FA' },
]

function daysInMonth(year: number, month: number) {
  return new Date(year, month, 0).getDate()
}
function monthKey(year: number, month: number) {
  return `${siteNo}:${year}-${String(month).padStart(2, '0')}`
}
function actualMinutes(template: WorkTimeTemplate) {
  const [startHour, startMinute] = template.startTime.split(':').map(Number)
  const [endHour, endMinute] = template.endTime.split(':').map(Number)
  // WinForms DateDiff does not add a day when EndTime is earlier than StartTime.
  return endHour * 60 + endMinute - startHour * 60 - startMinute - template.exceptTime
}
function entryFor(template: WorkTimeTemplate, year: number, month: number, day: number): WorkTimeEntry {
  return {
    ...template,
    workDate: `${year}-${String(month).padStart(2, '0')}-${String(day).padStart(2, '0')}`,
    actualTime: actualMinutes(template),
  }
}
function blankMonth(year: number, month: number): (WorkTimeEntry | null)[] {
  return Array.from({ length: daysInMonth(year, month) }, () => null)
}
function copyEntries(entries: (WorkTimeEntry | null)[]) {
  return entries.map(entry => entry ? { ...entry } : null)
}

const demoMonth = blankMonth(2026, 12)
for (const [day, template] of [
  [1, templates[0]], [2, templates[1]], [3, templates[0]], [4, templates[0]], [5, templates[1]],
] as const) {
  demoMonth[day - 1] = entryFor(template, 2026, 12, day)
}
const savedMonths = ref<Record<string, (WorkTimeEntry | null)[]>>({
  [monthKey(2026, 12)]: copyEntries(demoMonth),
})

const yearInput = ref('2026')
const monthInput = ref('12')
const year = ref(2026)
const month = ref(12)
const selectedDay = ref(1)
const selectedTemplateNo = ref('')
const entries = ref(copyEntries(demoMonth))
const baseline = ref(copyEntries(demoMonth))
const message = ref('這是 DEV 合成月曆；選啟用樣板後，點選日期即可套用。')
const messageTone = ref<'info' | 'success' | 'error'>('info')
const formError = ref('')
const discardDialog = ref(false)
const pendingMonth = ref<{ year: number; month: number } | null>(null)
const pendingClose = ref(false)

const activeTemplates = computed(() => templates)
const selectedTemplate = computed(() => activeTemplates.value.find(template => template.templateNo === selectedTemplateNo.value))
const monthTitle = computed(() => `${year.value} 年 ${String(month.value).padStart(2, '0')} 月`)
const totalDays = computed(() => daysInMonth(year.value, month.value))
const firstWeekday = computed(() => new Date(year.value, month.value - 1, 1).getDay())
const calendarCells = computed<CalendarCell[]>(() => [
  ...Array.from({ length: firstWeekday.value }, () => null),
  ...Array.from({ length: totalDays.value }, (_, index) => index + 1),
])
const assignedCount = computed(() => entries.value.filter(Boolean).length)
const selectedEntry = computed(() => entries.value[selectedDay.value - 1] ?? null)
const unsavedChanges = computed(() => JSON.stringify(entries.value) !== JSON.stringify(baseline.value))
const negativeEntryCount = computed(() => entries.value.filter(entry => entry && entry.actualTime < 0).length)

function setMessage(text: string, tone: 'info' | 'success' | 'error' = 'info') {
  message.value = text
  messageTone.value = tone
}
function loadMonth(targetYear: number, targetMonth: number) {
  year.value = targetYear
  month.value = targetMonth
  yearInput.value = String(targetYear)
  monthInput.value = String(targetMonth).padStart(2, '0')
  selectedDay.value = 1
  const key = monthKey(targetYear, targetMonth)
  const loaded = savedMonths.value[key] ? copyEntries(savedMonths.value[key]) : blankMonth(targetYear, targetMonth)
  entries.value = loaded
  baseline.value = copyEntries(loaded)
  formError.value = ''
  setMessage(savedMonths.value[key] ? '已載入此月的 DEV 合成資料。' : '此月尚無合成排班；選取樣板後逐日點選日期。')
}
function requestMonth(targetYear: number, targetMonth: number) {
  if (targetYear === year.value && targetMonth === month.value) return
  if (unsavedChanges.value) {
    pendingMonth.value = { year: targetYear, month: targetMonth }
    pendingClose.value = false
    discardDialog.value = true
    return
  }
  loadMonth(targetYear, targetMonth)
}
function queryMonth() {
  const parsedYear = Number(yearInput.value)
  const parsedMonth = Number(monthInput.value)
  if (!Number.isInteger(parsedYear) || parsedYear < 1 || parsedYear > 9999 || !Number.isInteger(parsedMonth) || parsedMonth < 1 || parsedMonth > 12) {
    setMessage('請輸入有效的年份與 1–12 月。', 'error')
    return
  }
  requestMonth(parsedYear, parsedMonth)
}
function shiftMonth(delta: number) {
  const next = new Date(year.value, month.value - 1 + delta, 1)
  requestMonth(next.getFullYear(), next.getMonth() + 1)
}
function chooseDay(day: number) {
  selectedDay.value = day
  if (!selectedTemplate.value) {
    setMessage(`已選取 ${month.value}/${day}；選擇樣板後再點日期即可套用。`)
    return
  }
  entries.value[day - 1] = entryFor(selectedTemplate.value, year.value, month.value, day)
  formError.value = ''
  setMessage(`已將 ${selectedTemplate.value.templateNo} 套用到 ${month.value}/${day}。`, 'success')
}
function resetMonth() {
  entries.value = copyEntries(baseline.value)
  selectedDay.value = 1
  formError.value = ''
  setMessage('已還原為目前載入的月曆資料。')
}
function saveMonth() {
  const missingDay = entries.value.findIndex(entry => !entry)
  if (missingDay >= 0) {
    selectedDay.value = missingDay + 1
    formError.value = `本月尚有 ${totalDays.value - assignedCount.value} 天未排班；請完成 ${month.value}/${missingDay + 1} 及其餘日期。`
    setMessage(formError.value, 'error')
    return
  }
  savedMonths.value[monthKey(year.value, month.value)] = copyEntries(entries.value)
  baseline.value = copyEntries(entries.value)
  formError.value = ''
  setMessage(`已在 DEV 記憶體確認 ${monthTitle.value} 的 ${totalDays.value} 筆排班。`, 'success')
}
function requestClose() {
  if (!unsavedChanges.value) {
    emit('close')
    return
  }
  pendingClose.value = true
  pendingMonth.value = null
  discardDialog.value = true
}
function cancelDiscard() {
  discardDialog.value = false
  pendingMonth.value = null
  pendingClose.value = false
}
function confirmDiscard() {
  discardDialog.value = false
  entries.value = copyEntries(baseline.value)
  const target = pendingMonth.value
  const close = pendingClose.value
  pendingMonth.value = null
  pendingClose.value = false
  if (close) {
    emit('close')
  } else if (target) {
    loadMonth(target.year, target.month)
  }
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  savedMonths.value = { [monthKey(2026, 12)]: copyEntries(demoMonth) }
  yearInput.value = '2026'; monthInput.value = '12'; year.value = 2026; month.value = 12
  selectedDay.value = 1; selectedTemplateNo.value = ''; entries.value = copyEntries(demoMonth); baseline.value = copyEntries(demoMonth)
  message.value = '這是 DEV 合成月曆；選啟用樣板後，點選日期即可套用。'; messageTone.value = 'info'; formError.value = ''
  discardDialog.value = false; pendingMonth.value = null; pendingClose.value = false
}, { flush: 'sync' })
</script>

<template>
  <section class="site-worktime-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div>
        <div class="eyebrow">USR / SITE WORK TIME / UR204</div>
        <h1>廠區工作日曆</h1>
        <p>按月設定廠區每日工時；套用啟用中的工作日曆樣板。</p>
      </div>
      <div class="heading-actions">
        <span class="dev-pill">DEV 合成資料</span>
        <button class="quiet-button" type="button" @click="requestClose">關閉</button>
      </div>
    </header>

    <div class="context-strip">
      <span><b>對象類型</b> Site（ObjType 0）</span>
      <span><b>SiteNo</b> {{ siteNo }}</span>
      <span><b>本月排班</b> {{ assignedCount }} / {{ totalDays }} 日</span>
      <span v-if="unsavedChanges" class="dirty-label">有尚未確認的修改</span>
      <span v-else class="saved-label">目前資料已載入</span>
    </div>

    <div class="workspace">
      <section class="calendar-card" aria-label="月曆排班">
        <div class="calendar-toolbar">
          <button class="month-arrow" type="button" aria-label="上個月" @click="shiftMonth(-1)">‹</button>
          <div class="month-query">
            <label>年 <input v-model="yearInput" inputmode="numeric" maxlength="4" aria-label="年份"></label>
            <label>月 <input v-model="monthInput" inputmode="numeric" maxlength="2" aria-label="月份"></label>
            <button class="secondary-button" type="button" @click="queryMonth">顯示</button>
          </div>
          <h2>{{ monthTitle }}</h2>
          <button class="month-arrow" type="button" aria-label="下個月" @click="shiftMonth(1)">›</button>
        </div>

        <div class="calendar-grid weekday-row" aria-hidden="true">
          <span v-for="weekday in ['日', '一', '二', '三', '四', '五', '六']" :key="weekday">{{ weekday }}</span>
        </div>
        <div class="calendar-grid day-grid">
          <template v-for="(day, index) in calendarCells" :key="day ?? `blank-${index}`">
            <div v-if="day === null" class="empty-cell" aria-hidden="true"></div>
            <button
              v-else
              class="day-cell"
              :class="{ selected: selectedDay === day, assigned: entries[day - 1] }"
              :style="entries[day - 1] ? { '--entry-color': entries[day - 1]?.color } : undefined"
              type="button"
              :aria-label="`${month} 月 ${day} 日${entries[day - 1] ? `，${entries[day - 1]?.templateNo}` : '，未排班'}`"
              :aria-pressed="selectedDay === day"
              @click="chooseDay(day)"
            >
              <span class="day-number">{{ day }}</span>
              <span v-if="entries[day - 1]" class="entry-template">{{ entries[day - 1]?.templateNo }}</span>
              <span v-else class="empty-hint">未排</span>
            </button>
          </template>
        </div>

        <div class="calendar-legend">
          <span><i class="legend-dot assigned-dot"></i>已套用樣板</span>
          <span><i class="legend-dot empty-dot"></i>尚未排班</span>
          <span v-if="negativeEntryCount" class="negative-note">{{ negativeEntryCount }} 天工時為負數</span>
        </div>
      </section>

      <aside class="detail-card">
        <div class="detail-heading">
          <div class="eyebrow">TEMPLATE</div>
          <h2>套用工作時間</h2>
          <p>先選樣板，再點月曆日期套用。</p>
        </div>

        <label class="field-label" for="worktime-template">啟用樣板</label>
        <select id="worktime-template" v-model="selectedTemplateNo">
          <option value="">請選擇樣板</option>
          <option v-for="template in activeTemplates" :key="template.templateNo" :value="template.templateNo">
            {{ template.templateNo }}
          </option>
        </select>

        <div v-if="selectedTemplate" class="template-summary">
          <div class="summary-top"><span class="color-swatch" :style="{ background: selectedTemplate.color }"></span><strong>{{ selectedTemplate.templateNo }}</strong></div>
          <dl>
            <div><dt>開始</dt><dd>{{ selectedTemplate.startTime }}</dd></div>
            <div><dt>結束</dt><dd>{{ selectedTemplate.endTime }}</dd></div>
            <div><dt>休息</dt><dd>{{ selectedTemplate.exceptTime }} 分</dd></div>
            <div><dt>實際工時</dt><dd>{{ actualMinutes(selectedTemplate) }} 分</dd></div>
          </dl>
          <p v-if="actualMinutes(selectedTemplate) < 0" class="inline-warning">舊 Form 以同日 DateDiff 計算，跨午夜樣板會得到負數；DEV 保留此來源結果。</p>
        </div>
        <div v-else class="template-placeholder">選擇樣板後會顯示起訖時間、休息分鐘與色彩。</div>

        <div class="selected-day-card">
          <span>選取日期</span>
          <strong>{{ month }} 月 {{ selectedDay }} 日</strong>
          <template v-if="selectedEntry">
            <span class="selected-entry">{{ selectedEntry.templateNo }} · {{ selectedEntry.startTime }}–{{ selectedEntry.endTime }}</span>
          </template>
          <span v-else class="selected-entry missing">尚未排班</span>
        </div>

        <div class="interaction-note">點擊日期會將目前選取的樣板套用到該日。清空樣板後點擊日期只會選取，不會刪除已排資料。</div>
      </aside>
    </div>

    <footer class="page-footer">
      <div class="status-message" :class="`tone-${messageTone}`" role="status">{{ message }}</div>
      <div class="footer-actions">
        <button class="secondary-button" type="button" :disabled="!unsavedChanges" @click="resetMonth">重設</button>
        <button class="primary-button" type="button" @click="saveMonth">Confirm / 確認月曆</button>
      </div>
    </footer>

    <div v-if="formError" class="form-error" role="alert">{{ formError }}</div>

    <div v-if="discardDialog" class="dialog-backdrop" role="presentation">
      <section class="discard-dialog" role="dialog" aria-modal="true" aria-labelledby="discard-title">
        <h2 id="discard-title">放棄未確認的修改？</h2>
        <p>尚未確認的月曆變更會還原為上次載入或確認的資料。</p>
        <div class="dialog-actions">
          <button class="secondary-button" type="button" @click="cancelDiscard">繼續編輯</button>
          <button class="danger-button" type="button" @click="confirmDiscard">放棄修改</button>
        </div>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.site-worktime-page{--ink:#172b4d;--muted:#66758c;--line:#dce3ec;--blue:#1769aa;display:flex;flex-direction:column;gap:16px;max-width:1280px;margin:0 auto;padding:24px;color:var(--ink);font:14px/1.45 "Segoe UI",Arial,sans-serif}
.page-heading,.heading-actions,.context-strip,.calendar-toolbar,.month-query,.calendar-legend,.page-footer,.footer-actions,.dialog-actions,.summary-top{display:flex;align-items:center}
.page-heading,.page-footer{justify-content:space-between;gap:16px}.page-heading h1{font-size:25px;margin:4px 0}.page-heading p,.detail-heading p{color:var(--muted);margin:0}.eyebrow{font-size:11px;font-weight:750;letter-spacing:.12em;color:#63738a}.heading-actions{gap:10px}.dev-pill{border:1px solid #bdd7f0;border-radius:999px;padding:5px 10px;color:#185d93;background:#eff7ff;font-size:12px;font-weight:700}.quiet-button,.secondary-button,.primary-button,.danger-button,.month-arrow{border:1px solid var(--line);border-radius:8px;background:white;color:var(--ink);font:inherit;cursor:pointer}.quiet-button{padding:8px 12px}.secondary-button{padding:8px 12px}.primary-button{padding:9px 15px;background:var(--blue);border-color:var(--blue);color:white;font-weight:700}.danger-button{padding:8px 12px;border-color:#e5b7b7;color:#a12e2e;background:#fff7f7}.quiet-button:hover,.secondary-button:hover,.month-arrow:hover{background:#f4f7fb}.primary-button:hover{background:#10568e}.secondary-button:disabled{opacity:.45;cursor:not-allowed}
.context-strip{flex-wrap:wrap;gap:10px 22px;border:1px solid var(--line);border-radius:10px;padding:10px 14px;background:#f8fafc;color:#43536b}.context-strip b{margin-right:6px;color:#243b5d}.dirty-label{color:#9a5b00;font-weight:700}.saved-label{color:#34764b}
.workspace{display:grid;grid-template-columns:minmax(0,1.7fr) minmax(270px,.8fr);gap:16px;align-items:start}.calendar-card,.detail-card{border:1px solid var(--line);border-radius:12px;background:white;box-shadow:0 2px 8px #1b36520a}.calendar-card{padding:16px}.calendar-toolbar{justify-content:space-between;gap:10px;margin-bottom:16px}.calendar-toolbar h2{margin:0;font-size:17px;white-space:nowrap}.month-arrow{width:34px;height:34px;font-size:24px;line-height:1}.month-query{gap:7px}.month-query label{display:flex;align-items:center;gap:4px;color:var(--muted);font-size:12px}.month-query input{width:54px;border:1px solid var(--line);border-radius:6px;padding:7px 6px;color:var(--ink);font:inherit;text-align:center}.month-query label:nth-child(2) input{width:42px}.month-query .secondary-button{padding:7px 9px}
.calendar-grid{display:grid;grid-template-columns:repeat(7,minmax(0,1fr));gap:6px}.weekday-row{margin-bottom:6px;color:var(--muted);font-size:12px;text-align:center}.weekday-row span{padding:5px}.day-cell{position:relative;display:flex;min-height:78px;flex-direction:column;align-items:flex-start;gap:7px;border:1px solid var(--line);border-radius:8px;padding:8px;background:#fbfcfe;color:var(--ink);text-align:left;cursor:pointer}.day-cell:hover{border-color:#7ca7cf;box-shadow:0 0 0 2px #1769aa14}.day-cell.assigned{background:var(--entry-color,#eaf3fb);border-color:#a8c4df}.day-cell.selected{outline:2px solid var(--blue);outline-offset:1px}.day-number{font-weight:750}.entry-template{max-width:100%;overflow:hidden;color:#294d73;font-size:11px;font-weight:700;text-overflow:ellipsis;white-space:nowrap}.empty-hint{color:#9aa5b4;font-size:11px}.empty-cell{min-height:78px}.calendar-legend{flex-wrap:wrap;gap:14px;margin-top:12px;color:var(--muted);font-size:12px}.calendar-legend span{display:flex;align-items:center;gap:6px}.legend-dot{width:9px;height:9px;border-radius:50%}.assigned-dot{background:#8fb6dc}.empty-dot{border:1px solid #b9c4d1;background:white}.negative-note{color:#a94442;font-weight:700}
.detail-card{padding:18px}.detail-heading h2{margin:4px 0;font-size:18px}.detail-heading{margin-bottom:18px}.field-label{display:block;margin-bottom:6px;color:#43536b;font-size:12px;font-weight:700}.detail-card select{width:100%;border:1px solid #cbd5e1;border-radius:8px;padding:10px;background:white;color:var(--ink);font:inherit}.template-summary,.template-placeholder{margin-top:13px;border:1px solid var(--line);border-radius:9px;padding:12px;background:#f8fafc}.template-placeholder{color:var(--muted);font-size:13px}.summary-top{gap:8px}.color-swatch{width:15px;height:15px;border:1px solid #afbdcc;border-radius:4px}.template-summary dl{display:grid;grid-template-columns:1fr 1fr;gap:10px;margin:14px 0 0}.template-summary dl div{display:flex;flex-direction:column;gap:2px}.template-summary dt{color:var(--muted);font-size:11px}.template-summary dd{margin:0;font-weight:700}.inline-warning{margin:12px 0 0;color:#9a4d12;font-size:12px}.selected-day-card{display:flex;flex-direction:column;gap:4px;margin-top:14px;border-left:3px solid var(--blue);padding:9px 11px;background:#f5f9fd}.selected-day-card>span:first-child{color:var(--muted);font-size:11px}.selected-day-card strong{font-size:16px}.selected-entry{color:#334b66;font-size:12px}.selected-entry.missing{color:#9aa5b4}.interaction-note{margin-top:14px;color:var(--muted);font-size:12px}
.page-footer{padding-top:2px}.status-message{min-height:20px;color:var(--muted)}.status-message.tone-success{color:#2f7047}.status-message.tone-error{color:#a53737}.footer-actions{gap:9px}.form-error{margin-top:-8px;color:#a53737;font-size:13px}.dialog-backdrop{position:fixed;inset:0;z-index:40;display:grid;place-items:center;padding:20px;background:#10233b66}.discard-dialog{width:min(420px,100%);border-radius:12px;padding:20px;background:white;box-shadow:0 18px 60px #14263b40}.discard-dialog h2{margin:0 0 8px;font-size:18px}.discard-dialog p{color:var(--muted)}.dialog-actions{justify-content:flex-end;gap:8px;margin-top:20px}
@media(max-width:850px){.site-worktime-page{padding:16px}.workspace{grid-template-columns:1fr}.detail-card{order:-1}.calendar-toolbar{flex-wrap:wrap}.calendar-toolbar h2{flex:1;text-align:center}.month-query{order:2;width:100%;justify-content:center}.page-footer{align-items:flex-start;flex-direction:column}.footer-actions{width:100%;justify-content:flex-end}}
@media(max-width:520px){.site-worktime-page{padding:10px}.page-heading{align-items:flex-start;flex-direction:column}.heading-actions{width:100%;justify-content:space-between}.context-strip{gap:8px 12px}.calendar-card{padding:10px}.calendar-grid{gap:3px}.day-cell{min-height:62px;padding:6px 4px}.empty-cell{min-height:62px}.entry-template{font-size:9px}.calendar-toolbar h2{font-size:15px}}
</style>

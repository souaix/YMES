<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

type ReportType = 0 | 1 | 2
type ReportLevel = 0 | 1 | 2
type SubscribeType = 0 | 1
type ReportDbType = 0 | 1
type FormMode = 'add' | 'edit' | 'copy' | null
type SettingMode = 'catch' | 'script' | 'chart' | null

interface ScriptCondition {
  condField: string
  condDesc: string
  condDataType: string
  condOperand: string
  defaultValue: string
  dataSource: string
  necessary: boolean
  hint: string
  insertName?: string
}
interface CatchRelation { fromTable: string; fromField: string; toTable: string; toField: string; relationType: string }
interface ChartSettings {
  chartType: string
  xAxis: string
  yAxis: string
  subYAxis: string
  dataAxis: string
  groupField: string
  markField: string
  title: string
  legendPosition: string
}
interface ReportRow {
  reportId: string
  reportName: string
  reportType: ReportType
  subscribeType: SubscribeType
  reportLevel: ReportLevel
  reportDbType: ReportDbType
  functionName: string
  description: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
  catchTables: string[]
  catchRelations: CatchRelation[]
  script: string
  conditions: ScriptCondition[]
  chart: ChartSettings
}
interface ReportForm {
  reportId: string
  reportName: string
  reportType: ReportType
  subscribeType: SubscribeType
  reportLevel: ReportLevel
  reportDbType: ReportDbType
  functionName: string
  description: string
}

const storageKey = 'ymes.rpt.report-basis.rt102.v1'
const currentUser = 'DEVUSER'
const mockTables = ['tblWIPLotBasis', 'tblWIPLotState', 'tblPRDProductBasis', 'tblSYSOPBasis']
const onlineFunctions = ['funRPTProductionOutput', 'funRPTLotState', 'funRPTYieldSummary']
const seedRows: ReportRow[] = [
  {
    reportId: 'LOTSTATE01', reportName: '生產批現況清單', reportType: 0, subscribeType: 0, reportLevel: 0, reportDbType: 0,
    functionName: '', description: 'Catch Table 範例；DEV 假資料。', creator: 'U1001', createDate: '2026-09-12T08:30:00',
    reviser: 'U1001', reviseDate: '2026-10-03T14:10:00', dataStamp: 4,
    catchTables: ['tblWIPLotBasis', 'tblWIPLotState'],
    catchRelations: [{ fromTable: 'tblWIPLotBasis', fromField: 'LotNo', toTable: 'tblWIPLotState', toField: 'LotNo', relationType: 'JOIN' }],
    script: '', conditions: [], chart: emptyChart(),
  },
  {
    reportId: 'OUTPUTD01', reportName: '每日產出明細', reportType: 1, subscribeType: 1, reportLevel: 1, reportDbType: 1,
    functionName: 'funRPTProductionOutput', description: 'Online 範例；只保存假資料設定。', creator: 'U1022',
    createDate: '2026-08-25T10:00:00', reviser: '', reviseDate: '', dataStamp: 1,
    catchTables: [], catchRelations: [], script: '', conditions: [], chart: emptyChart(),
  },
  {
    reportId: 'YIELD001', reportName: '作業站良率趨勢', reportType: 2, subscribeType: 0, reportLevel: 2, reportDbType: 0,
    functionName: '', description: 'Script 範例；不執行任何報表 SQL。', creator: 'U1001',
    createDate: '2026-07-18T09:15:00', reviser: 'U2030', reviseDate: '2026-08-01T17:00:00', dataStamp: 2,
    catchTables: [], catchRelations: [], script: 'SELECT OPNo, Yield FROM ReportSource WHERE ProductNo = :ProductNo',
    conditions: [{ condField: 'ProductNo', condDesc: '產品編號', condDataType: 'String', condOperand: '=', defaultValue: '', dataSource: 'PRD.ProductNo', necessary: true, hint: '請輸入產品編號' }],
    chart: { ...emptyChart(), chartType: 'Line', xAxis: 'OPNo', yAxis: 'Yield', title: '作業站良率趨勢', legendPosition: 'Bottom' },
  },
]

function emptyChart(): ChartSettings {
  return { chartType: 'Column', xAxis: '', yAxis: '', subYAxis: '', dataAxis: '', groupField: '', markField: '', title: '', legendPosition: 'Bottom' }
}
function blankForm(): ReportForm {
  return { reportId: '', reportName: '', reportType: 0, subscribeType: 0, reportLevel: 0, reportDbType: 0, functionName: '', description: '' }
}
// DEV records contain only JSON-compatible fields; serialization unwraps nested
// Vue proxies as well as the top-level object, matching localStorage persistence.
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function readRows(): ReportRow[] {
  try {
    const saved = window.localStorage.getItem(storageKey)
    return saved ? JSON.parse(saved) as ReportRow[] : clone(seedRows)
  } catch { return clone(seedRows) }
}
function persist(): void { window.localStorage.setItem(storageKey, JSON.stringify(rows.value)) }
function formatDate(value: string): string {
  if (!value) return '—'
  const date = new Date(value)
  return Number.isNaN(date.valueOf()) ? value : date.toLocaleString('zh-TW', { hour12: false })
}
function reportTypeName(value: ReportType): string { return ['Catch', 'Online', 'Script'][value] ?? 'Unknown' }
function reportLevelName(value: ReportLevel): string { return ['Public', 'Private', 'Constricted'][value] ?? 'Unknown' }
function dbTypeName(value: ReportDbType): string { return value === 0 ? 'RealtimeDB' : 'HistoryDB' }

type SubscriptionContext = { launchMode: 'report'; reportId: string; reportName: string; exportChart: boolean; conditions: { itemNo: number; condField: string; condDesc: string; condDataType: number | string; condOperand: string; defaultValue: string; checkNecessary: boolean; checked: boolean; insertName: string }[] }
const emit = defineEmits<{ close: []; openSubscription: [context: SubscriptionContext] }>()
const rows = ref<ReportRow[]>(clone(seedRows))
const searchText = ref('')
const appliedSearch = ref('')
const selectedId = ref('')
const deleteSelection = ref<string[]>([])
const formMode = ref<FormMode>(null)
const form = ref<ReportForm>(blankForm())
const settingMode = ref<SettingMode>(null)
const notice = ref('')
const error = ref('')
const scriptDraft = ref('')
const conditionRows = ref<ScriptCondition[]>([])
const conditionDraft = ref<ScriptCondition>(blankCondition())
const catchTablesDraft = ref<string[]>([])
const catchTableDraft = ref('')
const catchRelationsDraft = ref<CatchRelation[]>([])
const relationDraft = ref<CatchRelation>(blankRelation())
const chartDraft = ref<ChartSettings>(emptyChart())
const visibleRows = computed(() => {
  const needle = appliedSearch.value.trim().toLocaleUpperCase()
  if (!needle) return rows.value
  return rows.value.filter((row) => row.reportId.toLocaleUpperCase().includes(needle))
})
const activeRow = computed(() => rows.value.find((row) => row.reportId === selectedId.value) ?? null)
const formTitle = computed(() => formMode.value === 'add' ? '新增報表' : formMode.value === 'edit' ? '修改報表' : '複製報表')
const isOnline = computed(() => form.value.reportType === 1)

function blankCondition(): ScriptCondition {
  return { condField: '', condDesc: '', condDataType: 'String', condOperand: '=', defaultValue: '', dataSource: '', necessary: false, hint: '' }
}
function blankRelation(): CatchRelation {
  return { fromTable: '', fromField: '', toTable: '', toField: '', relationType: 'JOIN' }
}
function setNotice(message: string): void { error.value = ''; notice.value = message }
function query(): void {
  appliedSearch.value = searchText.value.trim()
  if (!visibleRows.value.some((row) => row.reportId === selectedId.value)) selectedId.value = visibleRows.value[0]?.reportId ?? ''
  setNotice('查詢完成，共 ' + visibleRows.value.length + ' 筆假資料。')
}
function findReport(): void {
  const id = searchText.value.trim().toLocaleUpperCase()
  if (!id) return
  const found = rows.value.find((row) => row.reportId.toLocaleUpperCase() === id)
  if (!found) { error.value = '找不到報表編號 ' + id + '。'; notice.value = ''; return }
  appliedSearch.value = ''
  searchText.value = found.reportId
  selectedId.value = found.reportId
  setNotice('已定位至 ' + found.reportId + '。')
}
function openForm(mode: Exclude<FormMode, null>): void {
  const row = activeRow.value
  if ((mode === 'edit' || mode === 'copy') && !row) return
  formMode.value = mode
  form.value = mode === 'edit' && row
    ? { reportId: row.reportId, reportName: row.reportName, reportType: row.reportType, subscribeType: row.subscribeType, reportLevel: row.reportLevel, reportDbType: row.reportDbType, functionName: row.functionName, description: row.description }
    : mode === 'copy' && row
      ? { reportId: row.reportId, reportName: row.reportName, reportType: row.reportType, subscribeType: row.subscribeType, reportLevel: row.reportLevel, reportDbType: row.reportDbType, functionName: row.functionName, description: row.description }
      : blankForm()
  error.value = ''
}
function saveReport(): void {
  if (!formMode.value) return
  const mode = formMode.value
  const reportId = form.value.reportId.trim().toLocaleUpperCase()
  const reportName = form.value.reportName.trim()
  if (!reportId || !reportName) { error.value = 'ReportId 與 ReportName 不可空白。'; return }
  if (form.value.reportType === 1 && !form.value.functionName) { error.value = 'Online 報表必須選擇 FunctionName。'; return }
  const index = rows.value.findIndex((row) => row.reportId.toLocaleUpperCase() === reportId)
  if (mode !== 'edit' && index >= 0) { error.value = 'ReportId 已存在。'; return }
  const now = new Date().toISOString()
  if (mode === 'edit') {
    if (index < 0) { error.value = '找不到要修改的報表。'; return }
    const original = rows.value[index]
    rows.value[index] = { ...original, ...clone(form.value), reportId, reportName, reviser: currentUser, reviseDate: now, dataStamp: original.dataStamp + 1 }
  } else {
    const newRow: ReportRow = {
      ...clone(form.value), reportId, reportName, creator: currentUser, createDate: now, reviser: '', reviseDate: '',
      dataStamp: 0, catchTables: [], catchRelations: [], script: '', conditions: [], chart: emptyChart(),
    }
    rows.value.push(newRow)
  }
  persist()
  selectedId.value = reportId
  deleteSelection.value = []
  formMode.value = null
  setNotice(mode === 'edit' ? '報表主檔假資料已修改，DataStamp 已遞增。' : mode === 'copy' ? '報表主檔已複製；Catch、Script、Chart 子設定不隨複製。' : '報表主檔假資料已新增。')
}
function toggleDelete(reportId: string): void {
  deleteSelection.value = deleteSelection.value.includes(reportId)
    ? deleteSelection.value.filter((value) => value !== reportId)
    : [...deleteSelection.value, reportId]
}
function deleteReports(): void {
  const targets = deleteSelection.value.length ? deleteSelection.value : activeRow.value ? [activeRow.value.reportId] : []
  if (!targets.length || !window.confirm('確定刪除選取的 ' + targets.length + ' 筆報表假資料及其子設定？')) return
  const removed = new Set(targets)
  rows.value = rows.value.filter((row) => !removed.has(row.reportId))
  deleteSelection.value = []
  if (removed.has(selectedId.value)) selectedId.value = visibleRows.value[0]?.reportId ?? ''
  persist()
  setNotice('已刪除選取的報表及其本機子設定假資料。')
}
function openSetting(mode: Exclude<SettingMode, null>): void {
  const row = activeRow.value
  if (!row) return
  if (mode === 'catch' && row.reportType !== 0) { error.value = 'Catch Table 僅適用 ReportType=Catch。'; return }
  if ((mode === 'script' || mode === 'chart' || mode === 'subscription') && row.reportType !== 2) { error.value = '此項設定僅適用 ReportType=Script。'; return }
  settingMode.value = mode
  error.value = ''
  if (mode === 'catch') {
    catchTablesDraft.value = [...row.catchTables]
    catchRelationsDraft.value = clone(row.catchRelations)
    catchTableDraft.value = ''
    relationDraft.value = blankRelation()
  }
  if (mode === 'script') {
    scriptDraft.value = row.script
    conditionRows.value = clone(row.conditions)
    conditionDraft.value = blankCondition()
  }
  if (mode === 'chart') chartDraft.value = clone(row.chart ?? emptyChart())
}
function addCatchTable(): void {
  const table = catchTableDraft.value.trim()
  if (!table || catchTablesDraft.value.includes(table)) return
  catchTablesDraft.value.push(table)
  catchTableDraft.value = ''
}
function removeCatchTable(table: string): void {
  catchTablesDraft.value = catchTablesDraft.value.filter((value) => value !== table)
  catchRelationsDraft.value = catchRelationsDraft.value.filter((relation) => relation.fromTable !== table && relation.toTable !== table)
}
function addCatchRelation(): void {
  const item = clone(relationDraft.value)
  if (!item.fromTable || !item.fromField || !item.toTable || !item.toField) { error.value = '請完成來源與目標表格、欄位。'; return }
  if (item.fromTable === item.toTable) { error.value = '來源與目標表格不可相同。'; return }
  catchRelationsDraft.value.push(item)
  relationDraft.value = blankRelation()
  error.value = ''
}
function saveCatch(): void {
  if (!activeRow.value) return
  const index = rows.value.findIndex((row) => row.reportId === activeRow.value?.reportId)
  rows.value[index] = { ...rows.value[index], catchTables: [...catchTablesDraft.value], catchRelations: clone(catchRelationsDraft.value) }
  persist()
  settingMode.value = null
  setNotice('Catch Table 結構假資料已儲存；未產生或執行 SQL/XML。')
}
function addCondition(): void {
  const item = clone(conditionDraft.value)
  if (!item.condField.trim() || !item.condDesc.trim() || !item.condDataType) { error.value = 'CondField、CondDesc 與 DataType 不可空白。'; return }
  if (conditionRows.value.some((row) => row.condField.toLocaleUpperCase() === item.condField.trim().toLocaleUpperCase())) { error.value = 'CondField 已存在。'; return }
  item.condField = item.condField.trim()
  item.condDesc = item.condDesc.trim()
  conditionRows.value.push(item)
  conditionDraft.value = blankCondition()
  error.value = ''
}
function removeCondition(index: number): void { conditionRows.value.splice(index, 1) }
function saveScript(): void {
  if (!activeRow.value) return
  const index = rows.value.findIndex((row) => row.reportId === activeRow.value?.reportId)
  rows.value[index] = { ...rows.value[index], script: scriptDraft.value, conditions: clone(conditionRows.value) }
  persist()
  settingMode.value = null
  setNotice('Script 與條件假資料已保存；沒有執行 SQL 或資料來源查詢。')
}
function saveChart(): void {
  if (!activeRow.value) return
  const index = rows.value.findIndex((row) => row.reportId === activeRow.value?.reportId)
  rows.value[index] = { ...rows.value[index], chart: clone(chartDraft.value) }
  persist()
  settingMode.value = null
  setNotice('Chart 設定假資料已保存。')
}
function resetData(): void {
  if (!window.confirm('重設 RT102 本機 DEV 假資料？')) return
  window.localStorage.removeItem(storageKey)
  rows.value = clone(seedRows)
  selectedId.value = rows.value[0]?.reportId ?? ''
  searchText.value = ''
  appliedSearch.value = ''
  deleteSelection.value = []
  formMode.value = null
  settingMode.value = null
  setNotice('RT102 DEV 假資料已重設。')
}
function simulatePrint(): void { setNotice('原生主畫面未見有效列印輸出；此處僅顯示模擬訊息，未呼叫列印。') }
function launchSubscriptionFromReport(): void {
  const row = activeRow.value
  if (!row) return
  if (row.reportType !== 2) {
    setNotice('原生 RT102 只允許 Script 類報表進入訂閱管理。')
    return
  }
  emit('openSubscription', {
    launchMode: 'report',
    reportId: row.reportId,
    reportName: row.reportName,
    exportChart: Boolean(row.chart.title),
    conditions: row.conditions.map((item, index) => ({
      itemNo: index + 1,
      condField: item.condField,
      condDesc: item.condDesc,
      condDataType: item.condDataType,
      condOperand: item.condOperand,
      defaultValue: item.defaultValue,
      checkNecessary: item.necessary,
      checked: item.necessary,
      insertName: item.insertName ?? '',
    })),
  })
  settingMode.value = null
}

onMounted(() => {
  rows.value = readRows()
  selectedId.value = rows.value[0]?.reportId ?? ''
})
</script>

<template>
  <main class="rt102-page">
    <header class="page-heading">
      <div><p class="eyebrow">RPT · RT102 · DEVELOPMENT DATA</p><h1>報表基本資料</h1><p class="subtitle">維護報表主檔、類型、資料庫與可見層級。</p></div>
      <button type="button" class="quiet" @click="emit('close')">Close (X)</button>
    </header>
    <div class="dev-note"><strong>DEV 假資料</strong><span>所有變更只存於此瀏覽器 localStorage；不呼叫 API、資料庫或報表引擎。</span><button type="button" @click="resetData">重設假資料</button></div>
    <section class="panel">
      <div class="panel-heading">
        <div><p class="section-kicker">REPORT BASIS</p><h2>報表主檔</h2></div>
        <div class="toolbar">
          <button class="primary" type="button" @click="openForm('add')">新增</button>
          <button type="button" :disabled="!activeRow" @click="openForm('edit')">修改</button>
          <button type="button" :disabled="!activeRow" @click="openForm('copy')">複製</button>
          <button type="button" class="danger" :disabled="!activeRow && !deleteSelection.length" @click="deleteReports">刪除</button>
          <button type="button" @click="simulatePrint">列印</button>
        </div>
      </div>
      <form class="search-row" @submit.prevent="query">
        <label for="rt102-search">ReportId</label>
        <input id="rt102-search" v-model="searchText" autocomplete="off" placeholder="輸入報表編號" />
        <button type="submit" class="primary">查詢</button>
        <button type="button" :disabled="!searchText.trim()" @click="findReport">Find</button>
        <button type="button" class="quiet-button" @click="searchText = ''; query()">清除</button>
        <span class="row-count">{{ visibleRows.length }} 筆</span>
      </form>
      <div class="table-wrap">
        <table class="data-grid">
          <thead><tr><th class="select-col">刪除</th><th>ReportId</th><th>ReportName</th><th>ReportLevel</th><th>ReportType</th><th>ReportDBType</th><th>FunctionName</th><th>Description</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead>
          <tbody>
            <tr v-for="row in visibleRows" :key="row.reportId" :class="{ active: selectedId === row.reportId }" @click="selectedId = row.reportId; error = ''">
              <td class="select-col"><input type="checkbox" :checked="deleteSelection.includes(row.reportId)" :aria-label="'選取刪除 ' + row.reportId" @click.stop="toggleDelete(row.reportId)" /></td>
              <td class="mono">{{ row.reportId }}</td><td>{{ row.reportName }}</td><td>{{ reportLevelName(row.reportLevel) }}</td><td>{{ reportTypeName(row.reportType) }}</td><td>{{ dbTypeName(row.reportDbType) }}</td>
              <td class="mono">{{ row.functionName || '—' }}</td><td class="description-cell">{{ row.description || '—' }}</td><td class="mono">{{ row.creator || '—' }}</td><td>{{ formatDate(row.createDate) }}</td><td class="mono">{{ row.reviser || '—' }}</td><td>{{ formatDate(row.reviseDate) }}</td>
            </tr>
            <tr v-if="visibleRows.length === 0"><td colspan="12" class="empty">沒有符合條件的報表。</td></tr>
          </tbody>
        </table>
      </div>
      <div class="table-foot"><span>搜尋欄位：ReportId</span><span>DataStamp：{{ activeRow?.dataStamp ?? '—' }}</span></div>
    </section>
    <section class="panel child-panel">
      <div class="panel-heading">
        <div><p class="section-kicker">REPORT CONFIGURATION</p><h2>子設定 <span v-if="activeRow" class="active-chip">{{ activeRow.reportId }} · {{ reportTypeName(activeRow.reportType) }}</span></h2></div>
        <div class="toolbar">
          <button type="button" :disabled="!activeRow || activeRow.reportType !== 0" @click="openSetting('catch')">Catch Table</button>
          <button type="button" :disabled="!activeRow || activeRow.reportType !== 2" @click="openSetting('script')">Set Script</button>
          <button type="button" :disabled="!activeRow || activeRow.reportType !== 2" @click="openSetting('chart')">Chart Setting</button>
          <button type="button" :disabled="!activeRow" @click="launchSubscriptionFromReport">Subscription Management</button>
        </div>
      </div>
      <p class="child-note">Catch Table 僅適用 Type=0；Script、Chart 與訂閱管理僅適用 Type=2。子編輯器是 DEV 假資料互動，與 RT707 訂閱管理分開。</p>
    </section>
    <p v-if="error" class="notice error" role="alert">{{ error }}</p>
    <p v-if="notice" class="notice success" role="status">{{ notice }}</p>

    <div v-if="formMode" class="modal-backdrop" role="presentation">
      <section class="dialog" role="dialog" aria-modal="true" aria-labelledby="report-form-title">
        <header class="dialog-heading"><div><p class="section-kicker">REPORT BASIS DEFINE</p><h2 id="report-form-title">{{ formTitle }}</h2></div><button type="button" class="icon-button" aria-label="關閉" @click="formMode = null">×</button></header>
        <form class="form-grid" @submit.prevent="saveReport">
          <label>ReportId <span class="required">*</span><input v-model="form.reportId" :readonly="formMode === 'edit'" autocomplete="off" @blur="form.reportId = form.reportId.toLocaleUpperCase()" /></label>
          <label>ReportName <span class="required">*</span><input v-model="form.reportName" autocomplete="off" /></label>
          <fieldset><legend>SubscribeType <span class="required">*</span></legend><label class="radio"><input v-model.number="form.subscribeType" type="radio" :value="0" />Pull</label><label class="radio"><input v-model.number="form.subscribeType" type="radio" :value="1" />Push</label></fieldset>
          <fieldset><legend>ReportLevel <span class="required">*</span></legend><label class="radio"><input v-model.number="form.reportLevel" type="radio" :value="0" />Public</label><label class="radio"><input v-model.number="form.reportLevel" type="radio" :value="1" />Private</label><label class="radio"><input v-model.number="form.reportLevel" type="radio" :value="2" />Constricted</label></fieldset>
          <fieldset><legend>ReportType <span class="required">*</span></legend><label class="radio"><input v-model.number="form.reportType" type="radio" :value="0" />Catch</label><label class="radio"><input v-model.number="form.reportType" type="radio" :value="1" />Online</label><label class="radio"><input v-model.number="form.reportType" type="radio" :value="2" />Script</label></fieldset>
          <fieldset><legend>ReportDBType <span class="required">*</span></legend><label class="radio"><input v-model.number="form.reportDbType" type="radio" :value="0" />RealtimeDB</label><label class="radio"><input v-model.number="form.reportDbType" type="radio" :value="1" />HistoryDB</label></fieldset>
          <label v-if="isOnline" class="wide">FunctionName <span class="required">*</span><select v-model="form.functionName"><option value="">請選擇線上報表函式</option><option v-for="fn in onlineFunctions" :key="fn" :value="fn">{{ fn }}</option></select><small>選項來自本頁 DEV fixture；原生清單由 wsRPT.LoadOnlineFunction 反射 FUNRPT 方法取得。</small></label>
          <label v-else class="wide muted-field">FunctionName<input :value="form.reportType === 0 ? 'Catch 類型會清空' : 'Script 類型會清空'" disabled /></label>
          <label class="wide">Description<textarea v-model="form.description" rows="3" /></label>
          <p v-if="error" class="notice error wide" role="alert">{{ error }}</p>
          <footer class="dialog-actions"><button type="button" @click="formMode = null">取消</button><button type="submit" class="primary">確認</button></footer>
        </form>
      </section>
    </div>

    <div v-if="settingMode && activeRow" class="modal-backdrop" role="presentation">
      <section class="dialog settings-dialog" role="dialog" aria-modal="true">
        <header class="dialog-heading"><div><p class="section-kicker">{{ activeRow.reportId }}</p><h2>{{ settingMode === 'catch' ? 'Catch Table 設定' : settingMode === 'script' ? 'Script 條件設定' : settingMode === 'chart' ? 'Chart Setting' : 'Subscription Management' }}</h2></div><button type="button" class="icon-button" aria-label="關閉" @click="settingMode = null">×</button></header>
        <template v-if="settingMode === 'catch'">
          <p class="dev-subnote">原生 frmReportCatchTable 另維護資料表、Relation 與 CatchTableXml。此精簡預覽只存表名與關聯假資料，不產生 XML 或 SQL。</p>
          <div class="inline-add"><select v-model="catchTableDraft"><option value="">選擇假資料表</option><option v-for="table in mockTables" :key="table" :value="table">{{ table }}</option></select><button type="button" @click="addCatchTable">加入表格</button></div>
          <div class="tag-list"><span v-for="table in catchTablesDraft" :key="table" class="tag">{{ table }} <button type="button" :aria-label="'移除 ' + table" @click="removeCatchTable(table)">×</button></span><span v-if="!catchTablesDraft.length" class="muted">尚未選取表格</span></div>
          <div class="relation-grid"><select v-model="relationDraft.fromTable"><option value="">來源表</option><option v-for="table in catchTablesDraft" :key="table" :value="table">{{ table }}</option></select><input v-model="relationDraft.fromField" placeholder="來源欄位" /><select v-model="relationDraft.relationType"><option>JOIN</option><option>DRILLDOWN</option></select><select v-model="relationDraft.toTable"><option value="">目標表</option><option v-for="table in catchTablesDraft" :key="table" :value="table">{{ table }}</option></select><input v-model="relationDraft.toField" placeholder="目標欄位" /><button type="button" @click="addCatchRelation">加入 Relation</button></div>
          <div class="table-wrap compact"><table class="data-grid"><thead><tr><th>來源</th><th>Relation</th><th>目標</th><th></th></tr></thead><tbody><tr v-for="(relation, index) in catchRelationsDraft" :key="index"><td>{{ relation.fromTable }}.{{ relation.fromField }}</td><td>{{ relation.relationType }}</td><td>{{ relation.toTable }}.{{ relation.toField }}</td><td><button type="button" class="text-button" @click="catchRelationsDraft.splice(index, 1)">移除</button></td></tr><tr v-if="!catchRelationsDraft.length"><td colspan="4" class="empty">尚無 Relation 假資料</td></tr></tbody></table></div>
          <p v-if="error" class="notice error" role="alert">{{ error }}</p><footer class="dialog-actions"><button type="button" @click="settingMode = null">取消</button><button type="button" class="primary" @click="saveCatch">儲存假設定</button></footer>
        </template>
        <template v-else-if="settingMode === 'script'">
          <p class="dev-subnote">原生 frmReportScriptCondition 編輯 ReportScript 及條件欄位；資料來源測試不會在此預覽執行。</p>
          <label class="wide">ReportScript<textarea v-model="scriptDraft" class="code-area" rows="5" spellcheck="false" /></label>
          <div class="table-wrap compact"><table class="data-grid"><thead><tr><th>CondField</th><th>CondDesc</th><th>DataType</th><th>Operand</th><th>必要</th><th></th></tr></thead><tbody><tr v-for="(item, index) in conditionRows" :key="item.condField"><td>{{ item.condField }}</td><td>{{ item.condDesc }}</td><td>{{ item.condDataType }}</td><td>{{ item.condOperand }}</td><td>{{ item.necessary ? '是' : '否' }}</td><td><button type="button" class="text-button" @click="removeCondition(index)">移除</button></td></tr><tr v-if="!conditionRows.length"><td colspan="6" class="empty">尚無條件欄位</td></tr></tbody></table></div>
          <div class="condition-form"><label>CondField<input v-model="conditionDraft.condField" /></label><label>CondDesc<input v-model="conditionDraft.condDesc" /></label><label>DataType<select v-model="conditionDraft.condDataType"><option>String</option><option>Integer</option><option>Decimal</option><option>DateTime</option></select></label><label>Operand<select v-model="conditionDraft.condOperand"><option>=</option><option>&lt;&gt;</option><option>&gt;</option><option>&gt;=</option><option>&lt;</option><option>&lt;=</option><option>LIKE</option></select></label><label>DefaultValue<input v-model="conditionDraft.defaultValue" /></label><label>DataSource<input v-model="conditionDraft.dataSource" /></label><label class="check"><input v-model="conditionDraft.necessary" type="checkbox" />必要條件</label><label>Hint<input v-model="conditionDraft.hint" /></label><button type="button" @click="addCondition">加入條件</button></div>
          <p v-if="error" class="notice error" role="alert">{{ error }}</p><footer class="dialog-actions"><button type="button" @click="settingMode = null">取消</button><button type="button" class="primary" @click="saveScript">儲存假設定</button></footer>
        </template>
        <template v-else-if="settingMode === 'chart'">
          <p class="dev-subnote">依 frmReportChartSettingDef 的 X/Y/SubY/Data/Group/Mark 欄位區塊模擬。欄名是 fixture；實際欄位需依報表結果及 chart service 契約解析。</p>
          <div class="form-grid chart-form">
            <label>Chart Type<select v-model="chartDraft.chartType"><option>Column</option><option>Line</option><option>Bar</option><option>Pie</option></select></label>
            <label>X Axis<input v-model="chartDraft.xAxis" placeholder="假資料欄位" /></label>
            <label>Y Axis<input v-model="chartDraft.yAxis" placeholder="假資料欄位" /></label>
            <label>Sub Y Axis<input v-model="chartDraft.subYAxis" placeholder="假資料欄位" /></label>
            <label>Data Axis<input v-model="chartDraft.dataAxis" placeholder="假資料欄位" /></label>
            <label>Group Field<input v-model="chartDraft.groupField" placeholder="假資料欄位" /></label>
            <label>Mark Field<input v-model="chartDraft.markField" placeholder="假資料欄位" /></label>
            <label>Title<input v-model="chartDraft.title" /></label>
            <label>Legend Position<select v-model="chartDraft.legendPosition"><option>Top</option><option>Bottom</option><option>Left</option><option>Right</option></select></label>
          </div>
          <footer class="dialog-actions"><button type="button" @click="settingMode = null">取消</button><button type="button" class="primary" @click="saveChart">儲存假設定</button></footer>
        </template>
      </section>
    </div>
  </main>
</template>

<style scoped>
.rt102-page { display: grid; gap: 1rem; max-width: 1500px; margin: 0 auto; padding: 1.25rem; color: #1f2937; }
.page-heading,.panel-heading,.dialog-heading { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
.page-heading h1 { margin: .25rem 0; font-size: 1.65rem; }.subtitle { margin: .25rem 0 0; color: #617084; }
.eyebrow,.section-kicker { margin: 0; color: #0f766e; font-size: .72rem; font-weight: 800; letter-spacing: .12em; }
.quiet,.quiet-button { background: transparent !important; color: #334155 !important; border: 1px solid #cbd5e1 !important; }
.dev-note { display: flex; align-items: center; gap: .8rem; padding: .75rem 1rem; background: #ecfeff; color: #155e75; border: 1px solid #a5f3fc; border-radius: 10px; }
.dev-note button { margin-left: auto; }.panel { padding: 1rem; background: #fff; border: 1px solid #d9e1eb; border-radius: 14px; box-shadow: 0 4px 16px #0f172a0a; }
.panel-heading h2,.dialog-heading h2 { margin: .2rem 0 0; font-size: 1.18rem; }.toolbar { display: flex; flex-wrap: wrap; gap: .45rem; }
button { padding: .52rem .78rem; border: 1px solid #cbd5e1; border-radius: 7px; color: #27364a; background: #fff; cursor: pointer; font: inherit; }
button:hover:not(:disabled) { border-color: #0f766e; color: #0f766e; }button:disabled { opacity: .45; cursor: not-allowed; }
.primary { color: #fff !important; background: #0f766e !important; border-color: #0f766e !important; }.danger { color: #b42318 !important; border-color: #fecaca !important; background: #fff7f7 !important; }
.search-row { display: flex; align-items: center; gap: .5rem; margin: 1rem 0 .8rem; }.search-row label { font-weight: 700; }.search-row input { min-width: 240px; flex: 1; }
input,select,textarea { width: 100%; min-width: 0; padding: .55rem .65rem; border: 1px solid #cbd5e1; border-radius: 6px; color: #1f2937; background: #fff; font: inherit; }.search-row input { width: auto; }
.row-count { margin-left: auto; color: #64748b; white-space: nowrap; }.table-wrap { overflow: auto; border: 1px solid #e2e8f0; border-radius: 8px; }
.data-grid { width: 100%; border-collapse: collapse; font-size: .84rem; white-space: nowrap; }.data-grid th { position: sticky; top: 0; z-index: 1; background: #f1f5f9; color: #475569; text-align: left; font-weight: 700; }
.data-grid th,.data-grid td { padding: .58rem .65rem; border-bottom: 1px solid #e8edf3; }.data-grid tbody tr { cursor: pointer; }.data-grid tbody tr:hover { background: #f8fafc; }.data-grid tbody tr.active { background: #ecfeff; }
.data-grid td input[type="checkbox"] { width: auto; }.select-col { width: 55px; text-align: center !important; }.mono { font-family: ui-monospace, SFMono-Regular, Menlo, monospace; }.description-cell { min-width: 180px; max-width: 280px; overflow: hidden; text-overflow: ellipsis; }
.empty { padding: 1.5rem !important; text-align: center; color: #64748b; cursor: default; }.table-foot { display: flex; justify-content: space-between; padding: .55rem .1rem 0; color: #64748b; font-size: .78rem; }
.active-chip { display: inline-block; margin-left: .4rem; padding: .2rem .45rem; border-radius: 99px; background: #e0f2fe; color: #075985; font-size: .73rem; vertical-align: middle; }.child-note,.dev-subnote { margin: .8rem 0 0; padding: .65rem .8rem; border-radius: 7px; color: #526176; background: #f8fafc; font-size: .84rem; line-height: 1.55; }
.notice { margin: 0; padding: .7rem .85rem; border-radius: 8px; }.notice.error { color: #991b1b; background: #fef2f2; border: 1px solid #fecaca; }.notice.success { color: #166534; background: #f0fdf4; border: 1px solid #bbf7d0; }
.modal-backdrop { position: fixed; inset: 0; z-index: 1000; display: grid; place-items: center; padding: 1rem; background: #0f172a88; }.dialog { width: min(760px, 96vw); max-height: 92vh; overflow: auto; padding: 1.2rem; background: #fff; border-radius: 14px; box-shadow: 0 24px 80px #0f172a44; }.settings-dialog { width: min(1000px, 96vw); }.dialog-heading { margin-bottom: 1rem; padding-bottom: .8rem; border-bottom: 1px solid #e2e8f0; }.icon-button { width: 2.2rem; height: 2.2rem; padding: 0; font-size: 1.35rem; }
.form-grid { display: grid; grid-template-columns: repeat(2,minmax(0,1fr)); gap: .85rem; }.form-grid > label,.condition-form > label { display: grid; gap: .35rem; font-size: .87rem; font-weight: 650; }.wide { grid-column: 1 / -1; }.required { color: #b42318; }.form-grid fieldset { display: flex; flex-wrap: wrap; gap: .7rem; margin: 0; padding: .45rem .65rem .65rem; border: 1px solid #cbd5e1; border-radius: 7px; }.form-grid legend { padding: 0 .2rem; font-size: .85rem; font-weight: 650; }.radio { display: inline-flex; align-items: center; gap: .35rem; font-size: .83rem; }.radio input,.check input { width: auto; }.muted-field { color: #64748b; }.muted-field input { background: #f8fafc; }.form-grid small { color: #64748b; font-size: .75rem; }.dialog-actions { grid-column: 1 / -1; display: flex; justify-content: flex-end; gap: .55rem; padding-top: .4rem; }
.inline-add { display: flex; gap: .5rem; margin: .8rem 0; }.inline-add select { max-width: 360px; }.tag-list { display: flex; flex-wrap: wrap; gap: .5rem; min-height: 2.2rem; margin: .7rem 0; }.tag { display: inline-flex; align-items: center; gap: .4rem; padding: .3rem .55rem; color: #075985; background: #e0f2fe; border-radius: 99px; font-family: ui-monospace,monospace; font-size: .8rem; }.tag button { width: 1.35rem; height: 1.35rem; padding: 0; border: 0; border-radius: 50%; }.muted { color: #64748b; font-size: .85rem; }.relation-grid { display: grid; grid-template-columns: 1.5fr 1fr .8fr 1.5fr 1fr auto; gap: .4rem; margin: .8rem 0; }.compact { margin: .75rem 0; }.text-button { padding: .2rem .4rem; color: #b42318; border: 0; }.code-area { font-family: ui-monospace, SFMono-Regular, Menlo, monospace; font-size: .82rem; }.condition-form { display: grid; grid-template-columns: repeat(4,minmax(0,1fr)); gap: .55rem; padding: .7rem; background: #f8fafc; border-radius: 8px; }.condition-form label { display: grid; gap: .25rem; font-size: .78rem; }.condition-form button { align-self: end; }.condition-form .check { display: flex; align-items: center; gap: .4rem; }.chart-form { margin-top: .6rem; }.rt707-card { padding: 1rem; background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; }.rt707-card p { line-height: 1.6; color: #526176; }
@media (max-width: 850px) { .page-heading,.panel-heading { align-items: flex-start; flex-direction: column; }.search-row { flex-wrap: wrap; }.search-row input { min-width: 100%; }.toolbar { width: 100%; }.relation-grid { grid-template-columns: 1fr 1fr; }.condition-form { grid-template-columns: 1fr 1fr; } }
</style>

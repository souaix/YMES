<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'

type ReportType = 0 | 1 | 2
type FormMode = 'add' | 'edit' | 'copy' | null
interface VisibleField { tableName: string; fieldName: string; showOrder: number }
interface TableCondition { tableName: string; condition: string }
interface PrincipleRow {
  reportGroupNo: string
  reportId: string
  fileName: string
  reportType: ReportType
  visibleFields: VisibleField[]
  conditions: TableCondition[]
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}
interface ReportBasis { reportId: string; reportName: string; reportType: ReportType }

const storageKey = 'ymes.rpt.report-principle.rt103.v1'
const emit = defineEmits<{ close: [] }>()
const currentUser = 'DEVUSER'
const groups = [
  { reportGroupNo: 'GRP_PROD', reportGroupName: '生產管理報表' },
  { reportGroupNo: 'GRP_QA', reportGroupName: '品質管理報表' },
  { reportGroupNo: 'GRP_MFG', reportGroupName: '製程管理報表' },
]
const reportBases: ReportBasis[] = [
  { reportId: 'LOTSTATE01', reportName: '生產批現況清單', reportType: 0 },
  { reportId: 'LOTTRACE02', reportName: '生產批追蹤明細', reportType: 0 },
  { reportId: 'OUTPUTD01', reportName: '每日產出明細', reportType: 1 },
  { reportId: 'YIELD001', reportName: '作業站良率趨勢', reportType: 2 },
]
const tableFields: Record<string, string[]> = {
  tblWIPLotBasis: ['LotNo', 'ProductNo', 'LotQty', 'LotType', 'CustomerNo', 'CreateDate'],
  tblWIPLotState: ['LotNo', 'LotState', 'OPNo', 'EquipmentNo', 'StateDate', 'HoldCode'],
  tblWIPLotLog: ['LotNo', 'LogType', 'LogDate', 'OPNo', 'UserNo', 'Description'],
  tblOPBasis: ['OPNo', 'OPName', 'OPSeq', 'OPType'],
}
const seedRows: PrincipleRow[] = [
  {
    reportGroupNo: 'GRP_PROD', reportId: 'LOTSTATE01', fileName: 'N/A', reportType: 0,
    visibleFields: [
      { tableName: 'tblWIPLotBasis', fieldName: 'LotNo', showOrder: 1 },
      { tableName: 'tblWIPLotBasis', fieldName: 'ProductNo', showOrder: 2 },
      { tableName: 'tblWIPLotState', fieldName: 'LotState', showOrder: 1 },
      { tableName: 'tblWIPLotState', fieldName: 'OPNo', showOrder: 2 },
    ],
    conditions: [{ tableName: 'tblWIPLotBasis', condition: "tblWIPLotBasis.LotType = 'Production'" }],
    creator: 'U1001', createDate: '2026-08-12T08:35:00', reviser: 'U1001', reviseDate: '2026-10-02T14:12:00', dataStamp: 3,
  },
  {
    reportGroupNo: 'GRP_PROD', reportId: 'OUTPUTD01', fileName: 'N/A', reportType: 1,
    visibleFields: [
      { tableName: '', fieldName: 'OPNo', showOrder: 1 },
      { tableName: '', fieldName: 'GoodQty', showOrder: 2 },
      { tableName: '', fieldName: 'ScrapQty', showOrder: 3 },
    ],
    conditions: [{ tableName: '', condition: "WorkDate >= '2026-10-01' AND WorkDate <= '2026-10-31'" }],
    creator: 'U1022', createDate: '2026-07-25T09:00:00', reviser: '', reviseDate: '', dataStamp: 1,
  },
  {
    reportGroupNo: 'GRP_QA', reportId: 'YIELD001', fileName: 'N/A', reportType: 2,
    visibleFields: [
      { tableName: '', fieldName: 'OPNo', showOrder: 1 },
      { tableName: '', fieldName: 'ProductNo', showOrder: 2 },
      { tableName: '', fieldName: 'Yield', showOrder: 3 },
    ],
    conditions: [{ tableName: '', condition: "ProductNo = 'P-DEMO-01'" }],
    creator: 'U1001', createDate: '2026-06-18T11:20:00', reviser: 'U2030', reviseDate: '2026-09-04T16:10:00', dataStamp: 2,
  },
]

// DEV records contain only JSON-compatible data; serialization also unwraps nested Vue proxies.
function clone<T>(value: T): T { return JSON.parse(JSON.stringify(value)) as T }
function emptyRow(): PrincipleRow {
  return { reportGroupNo: '', reportId: '', fileName: 'N/A', reportType: 0, visibleFields: [], conditions: [], creator: currentUser, createDate: '', reviser: '', reviseDate: '', dataStamp: 0 }
}
function readRows(): PrincipleRow[] {
  try {
    const saved = window.localStorage.getItem(storageKey)
    return saved ? JSON.parse(saved) as PrincipleRow[] : clone(seedRows)
  } catch { return clone(seedRows) }
}
function reportTypeName(type: ReportType): string { return ['Catch', 'Online', 'Script'][type] ?? 'Unknown' }
function groupName(no: string): string { return groups.find((item) => item.reportGroupNo === no)?.reportGroupName ?? '—' }
function reportName(id: string): string { return reportBases.find((item) => item.reportId === id)?.reportName ?? '報表定義未找到' }
function dateLabel(value: string): string {
  if (!value) return '—'
  return new Date(value).toLocaleString('zh-TW', { hour12: false })
}

const rows = ref<PrincipleRow[]>(clone(seedRows))
const searchGroup = ref('')
const searchId = ref('')
const appliedGroup = ref('')
const appliedId = ref('')
const selectedKey = ref('')
const selectedForDelete = ref<string[]>([])
const formMode = ref<FormMode>(null)
const draft = ref<PrincipleRow>(emptyRow())
const activeTable = ref('')
const manualField = ref('')
const notice = ref('')
const error = ref('')
const filteredRows = computed(() => rows.value.filter((row) =>
  (!appliedGroup.value || row.reportGroupNo.toUpperCase().includes(appliedGroup.value.toUpperCase())) &&
  (!appliedId.value || row.reportId.toUpperCase().includes(appliedId.value.toUpperCase())),
))
const activeRow = computed(() => rows.value.find((row) => rowKey(row) === selectedKey.value) ?? null)
const selectedBasis = computed(() => reportBases.find((item) => item.reportId === draft.value.reportId) ?? null)
const isCatch = computed(() => draft.value.reportType === 0)
const currentTableFields = computed(() => tableFields[activeTable.value] ?? ['LotNo', 'OPNo', 'ProductNo', 'EventDate', 'Status'])
const selectedFields = computed(() => draft.value.visibleFields.filter((field) => field.tableName === (isCatch.value ? activeTable.value : '')).sort((a, b) => a.showOrder - b.showOrder))
const availableTables = computed(() => draft.value.reportId === 'LOTTRACE02' ? ['tblWIPLotBasis', 'tblWIPLotLog', 'tblOPBasis'] : ['tblWIPLotBasis', 'tblWIPLotState'])
const modalTitle = computed(() => formMode.value === 'add' ? '新增報表原則' : formMode.value === 'edit' ? '修改報表原則' : '複製報表原則')

function rowKey(row: Pick<PrincipleRow, 'reportGroupNo' | 'reportId'>): string { return `${row.reportGroupNo}::${row.reportId}` }
function setNotice(message: string): void { error.value = ''; notice.value = message }
function persist(): void { window.localStorage.setItem(storageKey, JSON.stringify(rows.value)) }
function query(): void {
  appliedGroup.value = searchGroup.value.trim()
  appliedId.value = searchId.value.trim()
  if (!filteredRows.value.some((row) => rowKey(row) === selectedKey.value)) selectedKey.value = filteredRows.value[0] ? rowKey(filteredRows.value[0]) : ''
  setNotice(`查詢完成，共 ${filteredRows.value.length} 筆 DEV 假資料。`)
}
function findGroup(): void {
  const group = searchGroup.value.trim().toUpperCase()
  if (!group) return
  const match = rows.value.find((row) => row.reportGroupNo.toUpperCase() === group)
  if (!match) { error.value = `找不到群組 ${group}。`; notice.value = ''; return }
  appliedGroup.value = ''
  appliedId.value = ''
  searchGroup.value = match.reportGroupNo
  selectedKey.value = rowKey(match)
  setNotice(`已定位至群組 ${group}。`)
}
function openForm(mode: Exclude<FormMode, null>): void {
  const source = activeRow.value
  if ((mode === 'edit' || mode === 'copy') && !source) return
  formMode.value = mode
  draft.value = source ? clone(source) : emptyRow()
  if (mode === 'add') {
    draft.value = emptyRow()
    draft.value.reportId = reportBases[0].reportId
    draft.value.reportType = reportBases[0].reportType
    activeTable.value = availableTables.value[0]
  } else if (mode === 'copy' && source) {
    draft.value.reportGroupNo = groups.find((item) => item.reportGroupNo !== source.reportGroupNo)?.reportGroupNo ?? source.reportGroupNo
    activeTable.value = source.reportType === 0 ? source.visibleFields[0]?.tableName || 'tblWIPLotBasis' : ''
  } else if (mode === 'edit' && source) {
    activeTable.value = source.reportType === 0 ? source.visibleFields[0]?.tableName || 'tblWIPLotBasis' : ''
  }
  manualField.value = ''
  error.value = ''
}
function chooseReport(id: string): void {
  const basis = reportBases.find((item) => item.reportId === id)
  if (!basis) return
  const priorId = draft.value.reportId
  const priorType = draft.value.reportType
  draft.value.reportId = basis.reportId
  draft.value.reportType = basis.reportType
  if (priorId !== basis.reportId || priorType !== basis.reportType) {
    draft.value.visibleFields = []
    draft.value.conditions = []
  }
  if (basis.reportType === 0 && !availableTables.value.includes(activeTable.value)) activeTable.value = availableTables.value[0]
}
function conditionFor(tableName: string): string {
  return draft.value.conditions.find((item) => item.tableName === tableName)?.condition ?? ''
}
function setCondition(tableName: string, condition: string): void {
  const index = draft.value.conditions.findIndex((item) => item.tableName === tableName)
  if (index < 0) draft.value.conditions.push({ tableName, condition })
  else if (!condition.trim()) draft.value.conditions.splice(index, 1)
  else draft.value.conditions[index].condition = condition
}
function addField(): void {
  const fieldName = manualField.value.trim()
  if (!fieldName || selectedFields.value.some((field) => field.fieldName === fieldName)) return
  draft.value.visibleFields.push({ tableName: isCatch.value ? activeTable.value : '', fieldName, showOrder: selectedFields.value.length + 1 })
  manualField.value = ''
}
function toggleKnownField(fieldName: string, checked: boolean): void {
  const existing = draft.value.visibleFields.findIndex((field) => field.tableName === (isCatch.value ? activeTable.value : '') && field.fieldName === fieldName)
  if (checked && existing < 0) draft.value.visibleFields.push({ tableName: isCatch.value ? activeTable.value : '', fieldName, showOrder: selectedFields.value.length + 1 })
  if (!checked && existing >= 0) draft.value.visibleFields.splice(existing, 1)
  normalizeOrder()
}
function moveField(index: number, offset: number): void {
  const target = index + offset
  if (target < 0 || target >= selectedFields.value.length) return
  const fields = [...selectedFields.value]
  const [item] = fields.splice(index, 1)
  fields.splice(target, 0, item)
  draft.value.visibleFields = draft.value.visibleFields.filter((field) => field.tableName !== (isCatch.value ? activeTable.value : '')).concat(fields.map((field, order) => ({ ...field, showOrder: order + 1 })))
}
function normalizeOrder(): void {
  selectedFields.value.forEach((field, index) => { field.showOrder = index + 1 })
}
function insertConditionToken(token: string): void {
  const tableName = isCatch.value ? activeTable.value : ''
  const value = conditionFor(tableName)
  setCondition(tableName, `${value}${value ? ' ' : ''}${token}`)
}
function save(closeAfter: boolean): void {
  const groupNo = draft.value.reportGroupNo.trim().toUpperCase()
  const reportId = draft.value.reportId.trim().toUpperCase()
  const mode = formMode.value
  if (!groupNo || !reportId) { error.value = '請選擇報表群組和報表編號。'; return }
  if (!groups.some((group) => group.reportGroupNo === groupNo)) { error.value = '報表群組必須來自群組主檔。'; return }
  if (!reportBases.some((basis) => basis.reportId === reportId)) { error.value = '報表編號必須來自 ReportLevel=2 的報表基本資料。'; return }
  if (draft.value.reportType === 0 && !availableTables.value.length) { error.value = 'Catch 報表至少需要一個可用資料表。'; return }
  const key = `${groupNo}::${reportId}`
  const duplicate = rows.value.some((row) => rowKey(row) === key && !(mode === 'edit' && rowKey(row) === selectedKey.value))
  if (duplicate) { error.value = '此群組已存在相同報表編號。'; return }
  draft.value.reportGroupNo = groupNo
  draft.value.reportId = reportId
  draft.value.fileName = 'N/A'
  normalizeOrder()
  const now = new Date().toISOString()
  if (mode === 'edit') {
    const index = rows.value.findIndex((row) => rowKey(row) === selectedKey.value)
    if (index >= 0) {
      const updated = { ...clone(draft.value), reviser: currentUser, reviseDate: now, dataStamp: rows.value[index].dataStamp + 1 }
      rows.value.splice(index, 1, updated)
      draft.value = clone(updated)
    }
  } else {
    const created = { ...clone(draft.value), creator: currentUser, createDate: now, reviser: '', reviseDate: '', dataStamp: 0 }
    rows.value.unshift(created)
    draft.value = clone(created)
    formMode.value = 'edit'
  }
  persist()
  selectedKey.value = key
  searchGroup.value = groupNo
  searchId.value = reportId
  appliedGroup.value = ''
  appliedId.value = ''
  if (closeAfter) formMode.value = null
  setNotice(`DEV 假資料已${mode === 'edit' ? '更新' : '儲存'}。`)
}
function removeSelected(): void {
  const keys = [...selectedForDelete.value]
  if (!keys.length) { error.value = '請先勾選要刪除的報表原則。'; return }
  if (!window.confirm(`刪除所選 ${keys.length} 筆 DEV 假資料？`)) return
  rows.value = rows.value.filter((row) => !keys.includes(rowKey(row)))
  selectedForDelete.value = []
  persist()
  if (!rows.value.some((row) => rowKey(row) === selectedKey.value)) selectedKey.value = filteredRows.value[0] ? rowKey(filteredRows.value[0]) : ''
  setNotice(`已刪除 ${keys.length} 筆本機 DEV 假資料。`)
}
function reset(): void {
  if (!window.confirm('重設 RT103 本機 DEV 假資料？')) return
  rows.value = clone(seedRows)
  selectedKey.value = rows.value[0] ? rowKey(rows.value[0]) : ''
  searchGroup.value = ''
  searchId.value = ''
  appliedGroup.value = ''
  appliedId.value = ''
  selectedForDelete.value = []
  persist()
  setNotice('RT103 DEV 假資料已重設。')
}
function appendOperator(operator: string): void { insertConditionToken(operator) }
watch(() => selectedFields.value.length, () => normalizeOrder())
onMounted(() => {
  rows.value = readRows()
  selectedKey.value = rows.value[0] ? rowKey(rows.value[0]) : ''
})
</script>

<template>
  <main class="rt103-page">
    <header class="page-heading">
      <div><p class="eyebrow">RPT · RT103 · DEVELOPMENT DATA</p><h1>報表原則設定</h1><p class="subtitle">設定報表群組可使用的受限制報表、可見欄位與查詢條件。</p></div>
      <button class="quiet-button" type="button" @click="emit('close')">返回</button>
    </header>
    <div class="dev-banner"><strong>DEV 假資料模式</strong><span>本頁只寫入瀏覽器 localStorage，不連 Oracle／PostgreSQL、不執行報表，也不呼叫正式 API。</span></div>
    <p v-if="notice" class="notice" role="status">{{ notice }}</p><p v-if="error && !formMode" class="error" role="alert">{{ error }}</p>

    <section class="card">
      <div class="card-heading"><div><p class="section-kicker">REPORT PRINCIPLE</p><h2>群組報表原則</h2></div><span>{{ filteredRows.length }} 筆</span></div>
      <form class="filters" @submit.prevent="query">
        <label>報表群組<input v-model="searchGroup" placeholder="群組編號" /></label>
        <label>報表編號<input v-model="searchId" placeholder="Report ID" /></label>
        <div class="filter-actions"><button class="primary-button" type="submit">查詢</button><button type="button" @click="findGroup">找群組</button><button type="button" @click="reset">重設 DEV 資料</button></div>
      </form>
      <div class="toolbar"><div><button class="primary-button" type="button" @click="openForm('add')">新增</button><button type="button" :disabled="!activeRow" @click="openForm('edit')">修改</button><button type="button" :disabled="!activeRow" @click="openForm('copy')">複製</button><button class="danger-button" type="button" @click="removeSelected">刪除勾選</button></div><span>主鍵：ReportGroupNo + ReportId</span></div>
      <div class="table-wrap"><table><thead><tr><th><span class="sr-only">刪除選取</span></th><th>報表群組</th><th>報表編號</th><th>報表名稱</th><th>類型</th><th>檔名</th><th>可見欄位數</th><th>修改人／時間</th></tr></thead>
        <tbody><tr v-for="row in filteredRows" :key="rowKey(row)" :class="{ selected: selectedKey === rowKey(row) }" @click="selectedKey = rowKey(row)"><td><input v-model="selectedForDelete" type="checkbox" :value="rowKey(row)" aria-label="勾選刪除" @click.stop /></td><td><strong>{{ row.reportGroupNo }}</strong><small>{{ groupName(row.reportGroupNo) }}</small></td><td>{{ row.reportId }}</td><td>{{ reportName(row.reportId) }}</td><td><span class="type-pill">{{ reportTypeName(row.reportType) }}</span></td><td>{{ row.fileName || 'N/A' }}</td><td>{{ row.visibleFields.length }}</td><td>{{ row.reviser || row.creator }}<small>{{ dateLabel(row.reviseDate || row.createDate) }}</small></td></tr>
          <tr v-if="!filteredRows.length"><td class="empty" colspan="8">查無報表原則假資料</td></tr>
        </tbody></table></div>
    </section>

    <section v-if="activeRow" class="card detail-card"><div class="card-heading"><div><p class="section-kicker">DEFINITION PREVIEW</p><h2>{{ activeRow.reportGroupNo }} / {{ activeRow.reportId }}</h2></div><span>DataStamp {{ activeRow.dataStamp }}</span></div>
      <div class="detail-grid"><article><h3>可見欄位順序</h3><ol><li v-for="field in [...activeRow.visibleFields].sort((a, b) => a.showOrder - b.showOrder)" :key="`${field.tableName}-${field.fieldName}`"><code v-if="field.tableName">{{ field.tableName }}.</code>{{ field.fieldName }}</li><li v-if="!activeRow.visibleFields.length" class="muted">尚未設定欄位</li></ol></article><article><h3>條件</h3><p v-for="item in activeRow.conditions" :key="item.tableName"><code v-if="item.tableName">{{ item.tableName }} · </code>{{ item.condition }}</p><p v-if="!activeRow.conditions.length" class="muted">無條件</p></article></div>
    </section>

    <div v-if="formMode" class="modal-backdrop" @click.self="formMode = null">
      <section class="editor" role="dialog" aria-modal="true" :aria-label="modalTitle">
        <header class="editor-heading"><div><p class="section-kicker">REPORT PRINCIPLE DEFINE</p><h2>{{ modalTitle }}</h2><p>群組與報表來源分別取自報表群組主檔及 ReportLevel=2 報表基本資料。</p></div><button type="button" class="icon-button" aria-label="關閉" @click="formMode = null">×</button></header>
        <p v-if="error" class="error" role="alert">{{ error }}</p>
        <div class="identity-grid">
          <label>報表群組
            <select v-model="draft.reportGroupNo" :disabled="formMode === 'edit'"><option value="">選擇群組</option><option v-for="group in groups" :key="group.reportGroupNo" :value="group.reportGroupNo">{{ group.reportGroupNo }} · {{ group.reportGroupName }}</option></select>
          </label>
          <label>受限制報表
            <select :value="draft.reportId" :disabled="formMode === 'edit'" @change="chooseReport(($event.target as HTMLSelectElement).value)"><option value="">選擇 ReportLevel=2 報表</option><option v-for="basis in reportBases" :key="basis.reportId" :value="basis.reportId">{{ basis.reportId }} · {{ basis.reportName }} · {{ reportTypeName(basis.reportType) }}</option></select>
          </label>
          <label>檔名<input :value="draft.fileName || 'N/A'" readonly /></label>
          <label>報表類型<input :value="selectedBasis ? reportTypeName(selectedBasis.reportType) : reportTypeName(draft.reportType)" readonly /></label>
        </div>

        <template v-if="isCatch">
          <section class="define-panel"><div class="panel-heading"><div><p class="section-kicker">CATCH REPORT</p><h3>資料表欄位與條件</h3></div><label>Catch Table<select v-model="activeTable"><option v-for="table in availableTables" :key="table" :value="table">{{ table }}</option></select></label></div>
            <div class="catch-layout"><div class="field-picker"><h4>可用欄位</h4><label v-for="field in currentTableFields" :key="field" class="check-field"><input type="checkbox" :checked="selectedFields.some((item) => item.fieldName === field)" @change="toggleKnownField(field, ($event.target as HTMLInputElement).checked)" />{{ field }}</label>
              <form class="manual-field" @submit.prevent="addField"><input v-model="manualField" placeholder="其他欄位名稱" /><button type="submit">加入</button></form></div>
              <div><h4>顯示欄位順序</h4><ol class="ordered-fields"><li v-for="(field, index) in selectedFields" :key="field.fieldName"><span>{{ index + 1 }}. {{ field.fieldName }}</span><span><button type="button" :disabled="index === 0" aria-label="上移" @click="moveField(index, -1)">↑</button><button type="button" :disabled="index === selectedFields.length - 1" aria-label="下移" @click="moveField(index, 1)">↓</button><button type="button" class="remove-field" aria-label="移除" @click="toggleKnownField(field.fieldName, false)">移除</button></span></li><li v-if="!selectedFields.length" class="muted">勾選左側欄位</li></ol>
              </div></div>
            <label class="condition-label">{{ activeTable }} 條件<textarea :value="conditionFor(activeTable)" rows="3" placeholder="輸入 Catch Table 條件式" @input="setCondition(activeTable, ($event.target as HTMLTextAreaElement).value)" /></label>
            <div class="condition-tools"><button v-for="token in [activeTable + '.欄位', 'AND', 'OR', '=']" :key="token" type="button" @click="insertConditionToken(token)">{{ token }}</button><span>欄位與條件分資料表保存；請用欄位清單協助編輯條件。</span></div>
          </section>
        </template>
        <template v-else>
          <section class="define-panel"><div class="panel-heading"><div><p class="section-kicker">{{ reportTypeName(draft.reportType).toUpperCase() }} REPORT</p><h3>可見欄位與條件式</h3></div><span>欄位依顯示順序儲存</span></div>
            <div class="online-layout"><div><h4>可見欄位</h4><form class="manual-field" @submit.prevent="addField"><input v-model="manualField" placeholder="輸入欄位名稱" /><button type="submit">加入</button></form><ol class="ordered-fields"><li v-for="(field, index) in selectedFields" :key="field.fieldName"><span>{{ index + 1 }}. {{ field.fieldName }}</span><span><button type="button" :disabled="index === 0" aria-label="上移" @click="moveField(index, -1)">↑</button><button type="button" :disabled="index === selectedFields.length - 1" aria-label="下移" @click="moveField(index, 1)">↓</button><button type="button" class="remove-field" @click="toggleKnownField(field.fieldName, false)">移除</button></span></li><li v-if="!selectedFields.length" class="muted">尚未加入欄位</li></ol></div>
              <div><label class="condition-label">{{ draft.reportType === 1 ? 'Online' : 'Script' }} 條件<textarea :value="conditionFor('')" rows="7" placeholder="輸入報表條件式" @input="setCondition('', ($event.target as HTMLTextAreaElement).value)" /></label><div class="condition-tools"><button v-for="token in ['AND', 'OR', '=']" :key="token" type="button" @click="appendOperator(token)">{{ token }}</button><span>此處只保存條件文字，不執行 SQL 或報表。</span></div></div></div>
          </section>
        </template>

        <footer class="editor-footer"><span>建立者：{{ formMode === 'edit' ? draft.creator : currentUser }} · DataStamp {{ draft.dataStamp }}</span><div><button type="button" @click="formMode = null">取消</button><button type="button" @click="save(false)">套用</button><button type="button" class="primary-button" @click="save(true)">確認</button></div></footer>
      </section>
    </div>
    <footer class="dev-footer">來源行為：新增／修改／複製、群組查詢、選取多筆刪除；定義依 Catch／Online／Script 類型分流。Creator、ReviseDate 與 DataStamp 僅為本機模擬。</footer>
  </main>
</template>

<style scoped>
.rt103-page { --ink:#182738; --muted:#66788b; --line:#dce4ec; --teal:#087f78; color:var(--ink); max-width:1440px; margin:0 auto; padding:26px clamp(16px,3vw,38px) 34px; }
.page-heading,.card-heading,.toolbar,.panel-heading,.editor-heading,.editor-footer { display:flex; align-items:center; justify-content:space-between; gap:18px; }
.page-heading h1 { margin:.22rem 0 .35rem; font-size:clamp(1.6rem,3vw,2.2rem); }.eyebrow,.section-kicker { margin:0; color:var(--teal); font-size:.72rem; font-weight:800; letter-spacing:.12em; }.subtitle,.editor-heading p:last-child { margin:.2rem 0 0; color:var(--muted); }.quiet-button,.rt103-page button { border:1px solid var(--line); border-radius:8px; padding:.56rem .85rem; background:#fff; color:#26384b; font:inherit; font-weight:650; cursor:pointer; }.rt103-page button:hover { border-color:#90aaa9; }.rt103-page button:disabled { opacity:.45; cursor:not-allowed; }.rt103-page .primary-button { color:#fff; background:var(--teal); border-color:var(--teal); }.rt103-page .danger-button { color:#a63d37; }.dev-banner { display:flex; gap:12px; align-items:center; margin:20px 0 14px; padding:12px 15px; background:#eaf8f4; color:#245f55; border:1px solid #c9e9de; border-radius:11px; }.dev-banner span { color:#426f67; }.notice,.error { padding:10px 13px; border-radius:9px; }.notice { background:#eff6ff; color:#24518a; }.error { background:#fff0ef; color:#a33d37; }.card { margin-top:16px; padding:20px; background:#fff; border:1px solid var(--line); border-radius:14px; box-shadow:0 10px 26px #142c4210; }.card-heading h2 { margin:.2rem 0 0; font-size:1.15rem; }.card-heading>span,.toolbar>span,.panel-heading>span { color:var(--muted); font-size:.86rem; }.filters { display:flex; align-items:end; flex-wrap:wrap; gap:12px; margin:18px 0; }.filters label,.identity-grid label,.panel-heading label { display:grid; gap:6px; color:#485a6c; font-size:.86rem; font-weight:700; }.filters input,.identity-grid input,.identity-grid select,.panel-heading select,.manual-field input { min-width:190px; padding:.65rem .72rem; border:1px solid var(--line); border-radius:8px; background:#fff; font:inherit; }.filter-actions,.toolbar>div { display:flex; flex-wrap:wrap; gap:7px; }.toolbar { padding:12px 0; border-top:1px solid var(--line); }.toolbar>span { white-space:nowrap; }.table-wrap { overflow:auto; border:1px solid var(--line); border-radius:10px; }table { width:100%; border-collapse:collapse; text-align:left; min-width:820px; }th,td { padding:11px 12px; border-bottom:1px solid #e7edf2; vertical-align:middle; }th { color:#526478; font-size:.78rem; background:#f5f8fa; }tbody tr { cursor:pointer; }tbody tr:hover,tbody tr.selected { background:#eff9f7; }td small { display:block; margin-top:3px; color:var(--muted); }.type-pill { padding:3px 8px; color:#34645e; background:#e8f5f1; border-radius:999px; font-size:.76rem; font-weight:750; }.empty { padding:34px; color:var(--muted); text-align:center; }.detail-grid { display:grid; grid-template-columns:1fr 1fr; gap:20px; }.detail-grid h3,.define-panel h3 { margin:.2rem 0 .7rem; font-size:.98rem; }.detail-grid ol { display:flex; flex-wrap:wrap; gap:7px 20px; padding-left:22px; }.detail-grid p { line-height:1.6; }.muted { color:#8190a0; }.detail-card code { color:#236b65; }.modal-backdrop { position:fixed; inset:0; z-index:1000; display:grid; place-items:center; padding:20px; overflow:auto; background:#0a1729a6; }.editor { width:min(1050px,100%); max-height:calc(100vh - 40px); overflow:auto; padding:22px; background:#f9fbfc; border-radius:16px; box-shadow:0 24px 90px #07132655; }.editor-heading { align-items:flex-start; }.editor-heading h2 { margin:.2rem 0 .35rem; }.icon-button { font-size:1.35rem!important; line-height:1; }.identity-grid { display:grid; grid-template-columns:repeat(2,minmax(0,1fr)); gap:13px; margin:19px 0; padding:15px; background:#fff; border:1px solid var(--line); border-radius:11px; }.identity-grid input,.identity-grid select { width:100%; box-sizing:border-box; }.identity-grid input[readonly] { color:#708092; background:#f1f4f6; }.define-panel { padding:16px; background:#fff; border:1px solid var(--line); border-radius:12px; }.panel-heading { align-items:end; margin-bottom:14px; }.panel-heading label select { min-width:240px; }.catch-layout,.online-layout { display:grid; grid-template-columns:minmax(220px,.7fr) 1.3fr; gap:22px; }.field-picker,.catch-layout>div+div,.online-layout>div { padding:12px; background:#f7fafb; border-radius:10px; }.field-picker h4,.catch-layout h4,.online-layout h4 { margin:0 0 9px; }.check-field { display:flex; align-items:center; gap:8px; margin:7px 0; color:#45576a; }.manual-field { display:flex; gap:7px; margin-top:12px; }.manual-field input { min-width:0; width:100%; }.manual-field button { white-space:nowrap; }.ordered-fields { display:grid; gap:5px; padding-left:0; list-style:none; }.ordered-fields li { display:flex; justify-content:space-between; align-items:center; gap:8px; padding:6px 8px; background:#fff; border:1px solid #e4ebf0; border-radius:7px; }.ordered-fields li>span+span { display:flex; gap:4px; }.ordered-fields button { padding:.25rem .48rem!important; }.ordered-fields .remove-field { color:#9b4944; }.condition-label { display:grid; gap:7px; margin-top:15px; color:#485a6c; font-size:.86rem; font-weight:700; }.condition-label textarea { width:100%; box-sizing:border-box; resize:vertical; padding:10px; border:1px solid var(--line); border-radius:8px; font: .9rem/1.5 Consolas,monospace; }.condition-tools { display:flex; align-items:center; flex-wrap:wrap; gap:7px; margin-top:9px; }.condition-tools span { color:var(--muted); font-size:.78rem; }.editor-footer { margin-top:17px; padding-top:14px; border-top:1px solid var(--line); color:var(--muted); font-size:.82rem; }.editor-footer>div { display:flex; gap:8px; }.dev-footer { margin-top:18px; color:var(--muted); font-size:.8rem; line-height:1.55; }.sr-only { position:absolute; width:1px; height:1px; padding:0; margin:-1px; overflow:hidden; clip:rect(0,0,0,0); white-space:nowrap; border:0; }
@media (max-width:760px) { .filters { align-items:stretch; }.filters label,.filters input { width:100%; box-sizing:border-box; }.detail-grid,.identity-grid,.catch-layout,.online-layout { grid-template-columns:1fr; }.panel-heading { align-items:stretch; flex-direction:column; }.toolbar { align-items:flex-start; flex-direction:column; }.editor-footer { align-items:flex-start; flex-direction:column; }.dev-banner { align-items:flex-start; flex-direction:column; } }
</style>

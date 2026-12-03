<script setup lang="ts">
import { computed, onBeforeUnmount, ref, watch } from 'vue'

type TabKey = 'mo' | 'date' | 'delete' | 'check' | 'config'
type BasisType = 'ARCHIVEBYMONO' | 'ARCHIVEBYLOTNO' | 'ARCHIVEBYLOTSERIAL' | 'ARCHIVEBYLOGGROUPSERIAL' | 'ARCHIVEBYDATE' | 'DELETEBYDATE'
type DbType = 'ORACLE' | 'MSSQL'
type RunKind = 'mo' | 'date' | 'delete'
type ArchiveBasis = {
  id: string
  archiveType: BasisType
  archiveTableName: string
  historyTableName: string
  conditionColumn: string
  description: string
  autoArchive: boolean
  executeSelected: boolean
}
type ArchiveRelation = {
  id: string
  relationTableName: string
  archiveTableName: string
  historyTableName: string
  parentColumn1: string
  childColumn1: string
  parentColumn2: string
  childColumn2: string
  parentColumn3: string
  childColumn3: string
}
type ArchiveConfig = {
  id: string
  archiveDatabase: string
  databaseType: DbType
  dataSource: string
  userNo: string
  initialCatalog: string
  description: string
  activeStatus: boolean
  secretConfigured: boolean
}
type CompareRow = {
  id: string
  differenceType: string
  tableName: string
  columnName: string
  sourceType: string
  targetType: string
  selected: boolean
}

const props = withDefaults(defineProps<{ currentUserNo?: string }>(), { currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()

const initialBasis: ArchiveBasis[] = [
  { id: 'DEV-BASIS-01', archiveType: 'ARCHIVEBYMONO', archiveTableName: 'DEMO_MO_LOG', historyTableName: 'DEMO_MO_LOG', conditionColumn: 'MO_NO', description: '合成工單封存主表', autoArchive: false, executeSelected: true },
  { id: 'DEV-BASIS-02', archiveType: 'ARCHIVEBYLOTNO', archiveTableName: 'DEMO_LOT_TRACE', historyTableName: 'DEMO_LOT_TRACE', conditionColumn: 'LOT_NO', description: '合成批號歷程', autoArchive: true, executeSelected: true },
  { id: 'DEV-BASIS-03', archiveType: 'ARCHIVEBYDATE', archiveTableName: 'DEMO_EVENT_LOG', historyTableName: 'DEMO_EVENT_LOG', conditionColumn: 'EVENT_DATE', description: '合成日期封存記錄', autoArchive: false, executeSelected: true },
  { id: 'DEV-BASIS-04', archiveType: 'DELETEBYDATE', archiveTableName: 'DEMO_TEMP_LOG', historyTableName: 'DEMO_TEMP_LOG', conditionColumn: 'CREATE_DATE', description: '合成過期暫存記錄', autoArchive: false, executeSelected: true },
]
const basisRows = ref<ArchiveBasis[]>(initialBasis.map(row => ({ ...row })))
const relationRows = ref<ArchiveRelation[]>([
  { id: 'DEV-REL-01', relationTableName: 'DEMO_MO_LOG', archiveTableName: 'DEMO_MO_LOG_ITEM', historyTableName: 'DEMO_MO_LOG_ITEM', parentColumn1: 'MO_NO', childColumn1: 'MO_NO', parentColumn2: '', childColumn2: '', parentColumn3: '', childColumn3: '' },
  { id: 'DEV-REL-02', relationTableName: 'DEMO_EVENT_LOG', archiveTableName: 'DEMO_EVENT_LOG_DETAIL', historyTableName: 'DEMO_EVENT_LOG_DETAIL', parentColumn1: 'EVENT_ID', childColumn1: 'EVENT_ID', parentColumn2: '', childColumn2: '', parentColumn3: '', childColumn3: '' },
])
const configs = ref<ArchiveConfig[]>([
  { id: 'DEV-DB-01', archiveDatabase: 'DEMO_ARCHIVE', databaseType: 'ORACLE', dataSource: 'demo-archive.invalid:1521/DEMO', userNo: 'DEMO_USER', initialCatalog: '', description: '合成目的端設定', activeStatus: true, secretConfigured: true },
  { id: 'DEV-DB-02', archiveDatabase: 'DEMO_ARCHIVE_MSSQL', databaseType: 'MSSQL', dataSource: 'demo-sql.invalid', userNo: 'DEMO_USER', initialCatalog: 'DEMO_HISTORY', description: '合成 SQL Server 目的端', activeStatus: false, secretConfigured: true },
])

const tabs: { id: TabKey; label: string }[] = [
  { id: 'mo', label: '依工單封存' },
  { id: 'date', label: '依日期封存' },
  { id: 'delete', label: '依日期刪除' },
  { id: 'check', label: '資料庫檢查' },
  { id: 'config', label: '封存資料庫設定' },
]
const archiveTypeLabel: Record<BasisType, string> = {
  ARCHIVEBYMONO: '依工單',
  ARCHIVEBYLOTNO: '依批號',
  ARCHIVEBYLOTSERIAL: '依批號序號',
  ARCHIVEBYLOGGROUPSERIAL: '依群組序號',
  ARCHIVEBYDATE: '依日期封存',
  DELETEBYDATE: '依日期刪除',
}
const moTypes: BasisType[] = ['ARCHIVEBYMONO', 'ARCHIVEBYLOTNO', 'ARCHIVEBYLOTSERIAL', 'ARCHIVEBYLOGGROUPSERIAL']
const activeTab = ref<TabKey>('mo')
const activeBasisId = ref('DEV-BASIS-01')
const selectedBasisIds = ref<string[]>([])
const selectedRelationIds = ref<string[]>([])
const selectedConfigId = ref('DEV-DB-01')
const archiveMoCutoff = ref(dateOffset(-365))
const archiveDateCutoff = ref(dateOffset(-365))
const deleteDateCutoff = ref(dateOffset(-365))
const compareRows = ref<CompareRow[]>([])
const notice = ref('目前資料都是合成樣本；封存、刪除與目的端修正不會執行。')
const progress = ref(0)
const progressDate = ref('')
const runningKind = ref<RunKind | null>(null)
const cancelRequested = ref(false)
type RunSnapshot = { kind: RunKind; cutoff: string; basis: ArchiveBasis[]; destination: ArchiveConfig | null }
const pendingRun = ref<RunSnapshot | null>(null)
const relationParentSnapshot = ref<ArchiveBasis | null>(null)
const draftBaseline = ref('')
const compareConfigId = ref('')
let disposed = false
let progressTimer: number | undefined
let wakeTimer: (() => void) | undefined
onBeforeUnmount(() => {
  disposed = true
  cancelRequested.value = true
  if (progressTimer !== undefined) window.clearTimeout(progressTimer)
  wakeTimer?.()
  configDraft.value.password = ''
})
watch(selectedConfigId, () => { compareRows.value = []; compareConfigId.value = '' }, { flush: 'sync' })
const lastProcessLabel = ref('尚未執行')
const modalKind = ref<'basis' | 'relation' | 'config' | null>(null)
const basisDraft = ref({ archiveType: 'ARCHIVEBYMONO' as BasisType, archiveTableName: '', conditionColumn: '', description: '' })
const relationDraft = ref({ archiveTableName: '', parentColumn1: '', childColumn1: '', parentColumn2: '', childColumn2: '', parentColumn3: '', childColumn3: '' })
const configDraft = ref({ archiveDatabase: '', databaseType: 'ORACLE' as DbType, dataSource: '', userNo: '', initialCatalog: '', description: '', password: '', makeActive: false })
const selectedConfig = computed(() => configs.value.find(row => row.id === selectedConfigId.value) ?? null)
const activeConfig = computed(() => configs.value.find(row => row.activeStatus) ?? null)
const visibleBasis = computed(() => basisRows.value.filter(row => {
  if (activeTab.value === 'mo') return moTypes.includes(row.archiveType)
  if (activeTab.value === 'date') return row.archiveType === 'ARCHIVEBYDATE'
  if (activeTab.value === 'delete') return row.archiveType === 'DELETEBYDATE'
  return false
}))
const activeBasis = computed(() => visibleBasis.value.find(row => row.id === activeBasisId.value) ?? null)
const visibleRelations = computed(() => activeBasis.value ? relationRows.value.filter(row => row.relationTableName === activeBasis.value?.archiveTableName) : [])
const archiveSelectedCount = computed(() => visibleBasis.value.filter(row => row.executeSelected).length)
const selectedDeleteCount = computed(() => selectedBasisIds.value.length)
const selectedRelationCount = computed(() => selectedRelationIds.value.length)
const pendingRunLabel = computed(() => pendingRun.value?.kind === 'mo' ? '依工單封存' : pendingRun.value?.kind === 'date' ? '依日期封存' : '依日期刪除')
const processLabel = computed(() => runningKind.value === 'mo' ? '工單封存模擬' : runningKind.value === 'date' ? '日期封存模擬' : runningKind.value === 'delete' ? '日期刪除模擬' : lastProcessLabel.value)

function dateOffset(days: number): string {
  const date = new Date()
  date.setDate(date.getDate() + days)
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
}

function dateString(date: Date): string { return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}` }

function makeId(prefix: string): string {
  return `${prefix}-${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 6)}`
}

function setTab(tab: TabKey): void {
  activeTab.value = tab
  selectedBasisIds.value = []
  selectedRelationIds.value = []
  activeBasisId.value = visibleBasis.value[0]?.id ?? ''
}

function setActiveBasis(row: ArchiveBasis): void {
  activeBasisId.value = row.id
  selectedRelationIds.value = []
}

function toggleBasisSelection(id: string): void {
  selectedBasisIds.value = selectedBasisIds.value.includes(id)
    ? selectedBasisIds.value.filter(value => value !== id)
    : [...selectedBasisIds.value, id]
}

function toggleRelationSelection(id: string): void {
  selectedRelationIds.value = selectedRelationIds.value.includes(id)
    ? selectedRelationIds.value.filter(value => value !== id)
    : [...selectedRelationIds.value, id]
}

function selectAllForExecution(checked: boolean): void {
  for (const row of visibleBasis.value) row.executeSelected = checked
}

function setExecutionSelection(event: Event): void {
  selectAllForExecution((event.target as HTMLInputElement).checked)
}

function openBasisForm(): void {
  const archiveType = activeTab.value === 'mo' ? 'ARCHIVEBYMONO' : activeTab.value === 'date' ? 'ARCHIVEBYDATE' : 'DELETEBYDATE'
  basisDraft.value = { archiveType, archiveTableName: '', conditionColumn: '', description: '' }
  notice.value = ''
  modalKind.value = 'basis'
  draftBaseline.value = JSON.stringify(basisDraft.value)
}

function saveBasis(): void {
  const tableName = basisDraft.value.archiveTableName.trim().toUpperCase()
  const conditionColumn = basisDraft.value.conditionColumn.trim().toUpperCase()
  if (!tableName || !conditionColumn) {
    notice.value = 'Archive Table Name 與 Condition Column 都必填。'
    return
  }
  if (basisRows.value.some(row => row.archiveTableName === tableName)) {
    notice.value = `合成設定中已存在來源表 ${tableName}。`
    return
  }
  const row: ArchiveBasis = {
    id: makeId('DEV-BASIS'), archiveType: basisDraft.value.archiveType, archiveTableName: tableName,
    historyTableName: tableName,
    conditionColumn, description: basisDraft.value.description.trim(), autoArchive: false, executeSelected: true,
  }
  basisRows.value.push(row)
  activeBasisId.value = row.id
  selectedBasisIds.value = []
  selectedRelationIds.value = []
  modalKind.value = null
  notice.value = `已新增合成封存設定 ${tableName}；沒有呼叫 wsSYS.AddArchiveBasis。`
}

function removeSelectedBasis(): void {
  if (!selectedBasisIds.value.length) {
    notice.value = '先勾選要刪除的設定列。'
    return
  }
  const removed = visibleBasis.value.filter(row => selectedBasisIds.value.includes(row.id)).map(row => ({ ...row }))
  if (removed.length !== selectedBasisIds.value.length) { notice.value = '選取已變更，請重新選取。'; return }
  const related = relationRows.value.filter(row => removed.some(item => item.archiveTableName === row.relationTableName || item.archiveTableName === row.archiveTableName)).map(row => ({ ...row }))
  if (!window.confirm(`移除合成主表：${removed.map(row => row.archiveTableName).join('、')}\n連帶移除關聯：${related.map(row => row.relationTableName + ' → ' + row.archiveTableName).join('、') || '無'}？`)) return
  if (JSON.stringify(removed) !== JSON.stringify(visibleBasis.value.filter(row => selectedBasisIds.value.includes(row.id))) || JSON.stringify(related) !== JSON.stringify(relationRows.value.filter(row => removed.some(item => item.archiveTableName === row.relationTableName || item.archiveTableName === row.archiveTableName)))) { notice.value = '目標已變更，請重新確認。'; return }
  const removedNames = new Set(removed.map(row => row.archiveTableName))
  basisRows.value = basisRows.value.filter(row => !selectedBasisIds.value.includes(row.id))
  relationRows.value = relationRows.value.filter(row => !removedNames.has(row.relationTableName) && !removedNames.has(row.archiveTableName))
  selectedBasisIds.value = []
  selectedRelationIds.value = []
  relationParentSnapshot.value = null
  activeBasisId.value = visibleBasis.value[0]?.id ?? ''
  notice.value = `已在合成清單移除 ${removed.length} 筆設定及其關聯；沒有呼叫 wsSYS.DelArchiveBasis／DelArchiveRelation。`
}

function openRelationForm(): void {
  if (!activeBasis.value) {
    notice.value = '先選取一筆主表設定。'
    return
  }
  relationDraft.value = { archiveTableName: '', parentColumn1: '', childColumn1: '', parentColumn2: '', childColumn2: '', parentColumn3: '', childColumn3: '' }
  relationParentSnapshot.value = { ...activeBasis.value }
  notice.value = ''
  modalKind.value = 'relation'
  draftBaseline.value = JSON.stringify(relationDraft.value)
}

function saveRelation(): void {
  const parent = activeBasis.value
  const childTable = relationDraft.value.archiveTableName.trim().toUpperCase()
  const draft = relationDraft.value
  if (!parent || JSON.stringify(parent) !== JSON.stringify(relationParentSnapshot.value) || !childTable || !draft.parentColumn1.trim() || !draft.childColumn1.trim()) {
    notice.value = '子表名稱與第一組 Parent／Child Column 都必填。'
    return
  }
  if (Boolean(draft.parentColumn2.trim()) !== Boolean(draft.childColumn2.trim()) || Boolean(draft.parentColumn3.trim()) !== Boolean(draft.childColumn3.trim())) {
    notice.value = '第二、三組 Parent／Child Column 必須成對填寫。'
    return
  }
  if (relationRows.value.some(row => row.relationTableName === parent.archiveTableName && row.archiveTableName === childTable)) {
    notice.value = `合成清單已有 ${parent.archiveTableName} → ${childTable} 關聯。`
    return
  }
  relationRows.value.push({
    id: makeId('DEV-REL'), relationTableName: parent.archiveTableName, archiveTableName: childTable,
    historyTableName: childTable, parentColumn1: draft.parentColumn1.trim().toUpperCase(), childColumn1: draft.childColumn1.trim().toUpperCase(),
    parentColumn2: draft.parentColumn2.trim().toUpperCase(), childColumn2: draft.childColumn2.trim().toUpperCase(),
    parentColumn3: draft.parentColumn3.trim().toUpperCase(), childColumn3: draft.childColumn3.trim().toUpperCase(),
  })
  modalKind.value = null
  notice.value = `已新增 ${parent.archiveTableName} → ${childTable} 的合成關聯；沒有呼叫 wsSYS.AddArchiveRelation。`
}

function removeSelectedRelations(): void {
  if (!selectedRelationIds.value.length) {
    notice.value = '先勾選要移除的關聯列。'
    return
  }
  const parent = activeBasis.value && { ...activeBasis.value }
  const selected = visibleRelations.value.filter(row => selectedRelationIds.value.includes(row.id)).map(row => ({ ...row }))
  if (!parent || selected.length !== selectedRelationIds.value.length) { notice.value = '主表或選取已變更，請重新選取。'; return }
  if (!window.confirm(`主表 ${parent.archiveTableName}，移除合成關聯：${selected.map(row => row.archiveTableName).join('、')}？`)) return
  if (JSON.stringify(parent) !== JSON.stringify(activeBasis.value) || JSON.stringify(selected) !== JSON.stringify(visibleRelations.value.filter(row => selectedRelationIds.value.includes(row.id)))) { notice.value = '目標已變更，請重新確認。'; return }
  const count = selected.length
  relationRows.value = relationRows.value.filter(row => !selectedRelationIds.value.includes(row.id))
  selectedRelationIds.value = []
  notice.value = `已從合成清單移除 ${count} 筆關聯；沒有呼叫 wsSYS.DelArchiveRelation。`
}

function requestRun(kind: RunKind): void {
  if (runningKind.value || pendingRun.value || activeTab.value !== kind) return
  if (kind !== 'delete' && !activeConfig.value) {
    notice.value = '沒有啟用的合成封存資料庫，模擬封存無法開始。'
    return
  }
  if (!visibleBasis.value.some(row => row.executeSelected)) {
    notice.value = '至少勾選一個要處理的合成表格。'
    return
  }
  const cutoff = kind === 'mo' ? archiveMoCutoff.value : kind === 'date' ? archiveDateCutoff.value : deleteDateCutoff.value
  if (!/^\d{4}-\d{2}-\d{2}$/.test(cutoff) || Number.isNaN(Date.parse(cutoff + 'T00:00:00')) || new Date(cutoff + 'T00:00:00').getFullYear() !== Number(cutoff.slice(0, 4)) || dateString(new Date(cutoff + 'T00:00:00')) !== cutoff) { notice.value = '請輸入有效的截止日期。'; return }
  pendingRun.value = { kind, cutoff, basis: visibleBasis.value.filter(row => row.executeSelected).map(row => ({ ...row })), destination: kind === 'delete' ? null : { ...activeConfig.value! } }
}

function requestCurrentTabRun(): void {
  if (activeTab.value === 'mo' || activeTab.value === 'date' || activeTab.value === 'delete') requestRun(activeTab.value)
}

async function confirmRun(): Promise<void> {
  const snapshot = pendingRun.value
  if (!snapshot || runningKind.value) return
  const { kind, cutoff } = snapshot
  if (activeTab.value !== kind || cutoff !== (kind === 'mo' ? archiveMoCutoff.value : kind === 'date' ? archiveDateCutoff.value : deleteDateCutoff.value) || JSON.stringify(snapshot.basis) !== JSON.stringify(visibleBasis.value.filter(row => row.executeSelected)) || (kind !== 'delete' && JSON.stringify(snapshot.destination) !== JSON.stringify(activeConfig.value))) { pendingRun.value = null; notice.value = '目標已變更，請重新確認。'; return }
  const label = kind === 'mo' ? '依工單封存' : kind === 'date' ? '依日期封存' : '依日期刪除'
  pendingRun.value = null
  runningKind.value = kind
  cancelRequested.value = false
  progress.value = 0
  progressDate.value = cutoff
  notice.value = `開始模擬 ${label}；不會搬移或刪除資料。`
  const steps = 12
  for (let step = 1; step <= steps; step += 1) {
    await new Promise<void>(resolve => { wakeTimer = resolve; progressTimer = window.setTimeout(resolve, 90) })
    wakeTimer = undefined; progressTimer = undefined
    if (disposed) return
    if (cancelRequested.value) break
    progress.value = Math.round((step / steps) * 100)
    progressDate.value = `${cutoff} · 樣本步驟 ${step}/${steps}`
  }
  const finished = !cancelRequested.value
  lastProcessLabel.value = `${finished ? '已完成' : '已停止'} ${kind === 'mo' ? '工單封存' : kind === 'date' ? '日期封存' : '日期刪除'}模擬`
  runningKind.value = null
  notice.value = finished
    ? `已完成 ${label} 的合成進度演示；沒有呼叫 wsSYS.ExeArchiveByMO／ExeArchiveByDate／DelLogData，也沒有寫入 EventLog。`
    : '已停止合成進度演示；沒有呼叫 Service，也沒有封存或刪除資料。'
  if (!finished) progress.value = 0
}

function stopRun(): void {
  cancelRequested.value = true
}

function openConfigForm(): void {
  configDraft.value = { archiveDatabase: '', databaseType: 'ORACLE', dataSource: '', userNo: '', initialCatalog: '', description: '', password: '', makeActive: configs.value.length === 0 }
  notice.value = ''
  modalKind.value = 'config'
  draftBaseline.value = JSON.stringify(configDraft.value)
}

function confirmLeave(): boolean {
  const draft = modalKind.value === 'basis' ? basisDraft.value : modalKind.value === 'relation' ? relationDraft.value : modalKind.value === 'config' ? configDraft.value : null
  return !draft || JSON.stringify(draft) === draftBaseline.value || window.confirm('表單尚有未保存的內容，是否放棄？')
}
defineExpose({ confirmLeave })

function closeModal(): void {
  if (!confirmLeave()) return
  configDraft.value.password = ''
  modalKind.value = null
  pendingRun.value = null
}

function saveConfig(): void {
  const draft = configDraft.value
  const archiveDatabase = draft.archiveDatabase.trim().toUpperCase()
  if (!archiveDatabase || !draft.dataSource.trim() || !draft.userNo.trim() || !draft.password.trim()) {
    notice.value = '目的端名稱、資料來源、使用者與合成密碼欄位都必填。'
    return
  }
  if (draft.databaseType === 'MSSQL' && !draft.initialCatalog.trim()) {
    notice.value = 'SQL Server 設定需填寫 Initial Catalog。'
    return
  }
  if (configs.value.some(row => row.archiveDatabase === archiveDatabase)) {
    notice.value = `合成清單已存在 ${archiveDatabase}。`
    return
  }
  const makeActive = configs.value.length === 0 || draft.makeActive
  if (makeActive) configs.value = configs.value.map(row => ({ ...row, activeStatus: false }))
  const row: ArchiveConfig = {
    id: makeId('DEV-DB'), archiveDatabase, databaseType: draft.databaseType,
    dataSource: draft.dataSource.trim(), userNo: draft.userNo.trim(), initialCatalog: draft.databaseType === 'MSSQL' ? draft.initialCatalog.trim() : '',
    description: draft.description.trim(), activeStatus: makeActive, secretConfigured: true,
  }
  configs.value.push(row)
  selectedConfigId.value = row.id
  configDraft.value.password = ''
  modalKind.value = null
  notice.value = `已新增合成目的端 ${archiveDatabase}。密碼欄位不會保留或顯示；沒有呼叫 wsSYS.AddArchiveConfig。`
}

function enableConfig(): void {
  const row = selectedConfig.value
  if (!row) {
    notice.value = '先選取一筆目的端設定。'
    return
  }
  if (row.activeStatus) {
    notice.value = `${row.archiveDatabase} 已是合成啟用目的端。`
    return
  }
  const snapshot = { ...row }
  if (!window.confirm(`將合成目的端 ${snapshot.archiveDatabase} 設為唯一啟用？`)) return
  if (JSON.stringify(snapshot) !== JSON.stringify(selectedConfig.value)) { notice.value = '目的端已變更，請重新確認。'; return }
  configs.value = configs.value.map(item => ({ ...item, activeStatus: item.id === row.id }))
  notice.value = `已在合成清單將 ${row.archiveDatabase} 設為唯一啟用目的端；沒有呼叫 wsSYS.EditArchiveConfig。`
}

function startCompare(): void {
  if (!selectedConfig.value) {
    notice.value = '先選取合成目的端。'
    return
  }
  compareConfigId.value = selectedConfigId.value
  compareRows.value = [
    { id: 'DEV-DIFF-01', differenceType: 'Table Not Existed in Destination', tableName: 'DEMO_MO_LOG_HIS', columnName: '', sourceType: '', targetType: '', selected: false },
    { id: 'DEV-DIFF-02', differenceType: 'Column Not Existed in Destination', tableName: 'DEMO_EVENT_LOG_HIS', columnName: 'ARCHIVE_DATE', sourceType: 'DATE', targetType: '', selected: false },
    { id: 'DEV-DIFF-03', differenceType: 'Column Type Mismatch', tableName: 'DEMO_LOT_TRACE_HIS', columnName: 'LOT_NO', sourceType: 'VARCHAR2(40)', targetType: 'VARCHAR2(30)', selected: false },
  ]
  notice.value = `已產生 ${selectedConfig.value.archiveDatabase} 的合成結構差異；沒有呼叫 wsSYS.CompareArchiveDestSchema。`
}

function selectAllDifferences(checked: boolean): void {
  compareRows.value = compareRows.value.map(row => ({ ...row, selected: checked }))
}

function simulateCorrection(): void {
  const selected = compareRows.value.filter(row => row.selected)
  if (!selected.length) {
    notice.value = '先勾選要演示的差異列。'
    return
  }
  const config = selectedConfig.value && { ...selectedConfig.value }
  const snapshot = selected.map(row => ({ ...row }))
  if (!config || compareConfigId.value !== config.id) { notice.value = '目的端已變更，請重新比對。'; return }
  if (!window.confirm(`目的端 ${config.archiveDatabase}，模擬修正：${snapshot.map(row => row.tableName + (row.columnName ? '.' + row.columnName : '')).join('、')}？`)) return
  if (JSON.stringify(config) !== JSON.stringify(selectedConfig.value) || compareConfigId.value !== config.id || JSON.stringify(snapshot) !== JSON.stringify(compareRows.value.filter(row => row.selected))) { notice.value = '目標已變更，請重新比對。'; return }
  const mismatches = selected.filter(row => row.differenceType.includes('Mismatch'))
  compareRows.value = compareRows.value.filter(row => !row.selected || row.differenceType.includes('Mismatch'))
  notice.value = mismatches.length
    ? `合成演示已移除可修正的表／欄差異；${mismatches.length} 筆型別或長度不一致保留。實際目的端沒有變更。`
    : '合成演示已移除選取的表／欄差異；實際目的端沒有變更。'
}

function resetPreview(): void {
  if (!window.confirm('還原將放棄本頁所有合成修改，是否繼續？')) return
  basisRows.value = initialBasis.map(row => ({ ...row }))
  relationRows.value = [
    { id: 'DEV-REL-01', relationTableName: 'DEMO_MO_LOG', archiveTableName: 'DEMO_MO_LOG_ITEM', historyTableName: 'DEMO_MO_LOG_ITEM', parentColumn1: 'MO_NO', childColumn1: 'MO_NO', parentColumn2: '', childColumn2: '', parentColumn3: '', childColumn3: '' },
    { id: 'DEV-REL-02', relationTableName: 'DEMO_EVENT_LOG', archiveTableName: 'DEMO_EVENT_LOG_DETAIL', historyTableName: 'DEMO_EVENT_LOG_DETAIL', parentColumn1: 'EVENT_ID', childColumn1: 'EVENT_ID', parentColumn2: '', childColumn2: '', parentColumn3: '', childColumn3: '' },
  ]
  configs.value = [
    { id: 'DEV-DB-01', archiveDatabase: 'DEMO_ARCHIVE', databaseType: 'ORACLE', dataSource: 'demo-archive.invalid:1521/DEMO', userNo: 'DEMO_USER', initialCatalog: '', description: '合成目的端設定', activeStatus: true, secretConfigured: true },
    { id: 'DEV-DB-02', archiveDatabase: 'DEMO_ARCHIVE_MSSQL', databaseType: 'MSSQL', dataSource: 'demo-sql.invalid', userNo: 'DEMO_USER', initialCatalog: 'DEMO_HISTORY', description: '合成 SQL Server 目的端', activeStatus: false, secretConfigured: true },
  ]
  selectedConfigId.value = 'DEV-DB-01'
  compareRows.value = []
  selectedBasisIds.value = []
  selectedRelationIds.value = []
  activeBasisId.value = activeTab.value === 'date' ? 'DEV-BASIS-03' : activeTab.value === 'delete' ? 'DEV-BASIS-04' : 'DEV-BASIS-01'
  progress.value = 0
  notice.value = '已還原合成樣本；沒有讀寫正式資料。'
}
</script>

<template>
  <main class="archive-page">
    <div :inert="Boolean(modalKind || pendingRun)" style="display: contents">
    <header class="page-heading">
      <div>
        <p class="eyebrow">SYS / SS511 · DEV MOCK DATA</p>
        <h1>數據封存</h1>
        <p class="subhead">管理封存條件、表格關聯、目的端及結構檢查；所有清單皆為合成資料。</p>
      </div>
      <div class="header-actions">
        <span class="dev-badge">正式 API 未接</span>
        <button class="button" type="button" :disabled="Boolean(runningKind)" @click="resetPreview">還原合成樣本</button>
        <button class="button" type="button" @click="emit('close')">返回</button>
      </div>
    </header>

    <aside class="notice" role="status"><strong>DEV 模擬</strong><span>{{ notice }}</span></aside>

    <nav class="tabs" aria-label="數據封存功能">
      <button v-for="tab in tabs" :key="tab.id" type="button" :class="{ active: activeTab === tab.id }" @click="setTab(tab.id)">{{ tab.label }}</button>
    </nav>

    <section v-if="activeTab === 'mo' || activeTab === 'date' || activeTab === 'delete'" class="workspace">
      <div class="panel main-panel">
        <div class="panel-heading">
          <div><h2>{{ activeTab === 'mo' ? '依工單封存設定' : activeTab === 'date' ? '依日期封存設定' : '依日期刪除設定' }}</h2><p>{{ visibleBasis.length }} 個合成主表設定 · {{ archiveSelectedCount }} 個執行勾選</p></div>
          <div class="toolbar-actions">
            <button class="button" type="button" @click="openBasisForm">新增表格</button>
            <button class="button button-danger" type="button" :disabled="!selectedDeleteCount" @click="removeSelectedBasis">刪除勾選</button>
          </div>
        </div>
        <div class="date-row">
          <label v-if="activeTab === 'mo'" class="field"><span>工單結案日期</span><input v-model="archiveMoCutoff" type="date"></label>
          <label v-else-if="activeTab === 'date'" class="field"><span>封存日期</span><input v-model="archiveDateCutoff" type="date"></label>
          <label v-else class="field"><span>刪除日期</span><input v-model="deleteDateCutoff" type="date"></label>
          <label class="execution-select"><input type="checkbox" :checked="visibleBasis.length > 0 && visibleBasis.every(row => row.executeSelected)" @change="setExecutionSelection"><span>全選／取消執行表格</span></label>
          <span v-if="activeTab !== 'delete'" class="active-config">啟用目的端：<strong>{{ activeConfig?.archiveDatabase || '未設定' }}</strong></span>
        </div>
        <div class="table-wrap">
          <table>
            <thead><tr><th>執行</th><th>刪除選取</th><th>類型</th><th>Archive Table</th><th>History Table</th><th>Condition Column</th><th>Auto Archive</th><th>Description</th></tr></thead>
            <tbody>
              <tr v-for="row in visibleBasis" :key="row.id" :class="{ active: activeBasisId === row.id }" @click="setActiveBasis(row)">
                <td><input v-model="row.executeSelected" type="checkbox" aria-label="執行封存"></td>
                <td><input type="checkbox" :checked="selectedBasisIds.includes(row.id)" aria-label="選取刪除" @click.stop="toggleBasisSelection(row.id)"></td>
                <td><span class="type-chip">{{ archiveTypeLabel[row.archiveType] }}</span></td>
                <td class="mono">{{ row.archiveTableName }}</td><td class="mono">{{ row.historyTableName }}</td><td class="mono">{{ row.conditionColumn }}</td>
                <td><select v-model="row.autoArchive" aria-label="自動封存"><option :value="false">No</option><option :value="true">Yes</option></select></td>
                <td>{{ row.description || '—' }}</td>
              </tr>
              <tr v-if="visibleBasis.length === 0"><td colspan="8" class="empty">沒有符合此分頁的合成封存設定。</td></tr>
            </tbody>
          </table>
        </div>
        <template v-if="activeTab !== 'delete'">
          <div class="panel-heading relation-heading">
            <div><h3>子表關聯</h3><p>{{ activeBasis?.archiveTableName || '未選主表' }} · {{ visibleRelations.length }} 筆合成關聯</p></div>
            <div class="toolbar-actions">
              <button class="button" type="button" :disabled="!activeBasis" @click="openRelationForm">新增關聯</button>
              <button class="button button-danger" type="button" :disabled="!selectedRelationCount" @click="removeSelectedRelations">刪除關聯</button>
            </div>
          </div>
          <div class="table-wrap relation-table">
            <table>
              <thead><tr><th>選取</th><th>Relation Table</th><th>Child Archive Table</th><th>Child History Table</th><th>欄位配對</th></tr></thead>
              <tbody>
                <tr v-for="row in visibleRelations" :key="row.id">
                  <td><input type="checkbox" :checked="selectedRelationIds.includes(row.id)" @change="toggleRelationSelection(row.id)"></td>
                  <td class="mono">{{ row.relationTableName }}</td><td class="mono">{{ row.archiveTableName }}</td><td class="mono">{{ row.historyTableName }}</td>
                  <td class="mono">{{ row.parentColumn1 }} → {{ row.childColumn1 }}<span v-if="row.parentColumn2">；{{ row.parentColumn2 }} → {{ row.childColumn2 }}</span><span v-if="row.parentColumn3">；{{ row.parentColumn3 }} → {{ row.childColumn3 }}</span></td>
                </tr>
                <tr v-if="visibleRelations.length === 0"><td colspan="5" class="empty">此合成主表沒有子表關聯。</td></tr>
              </tbody>
            </table>
          </div>
        </template>
      </div>

      <aside class="panel process-panel">
        <div class="panel-heading"><div><h2>執行控制</h2><p>來源會按最早日期逐日呼叫 Service。</p></div></div>
        <dl class="process-summary"><div><dt>工作</dt><dd>{{ processLabel }}</dd></div><div><dt>目前日期</dt><dd>{{ progressDate || '—' }}</dd></div><div><dt>進度</dt><dd>{{ progress }}%</dd></div></dl>
        <div class="progress-track" aria-label="模擬進度"><span :style="{ width: `${progress}%` }"></span></div>
        <button v-if="!runningKind" class="button button-primary run-button" type="button" @click="requestCurrentTabRun">{{ activeTab === 'delete' ? '模擬刪除' : '模擬封存' }}</button>
        <button v-else class="button button-danger run-button" type="button" @click="stopRun">停止模擬</button>
        <ul class="guard-list"><li>按鈕只演示日期進度，不呼叫 `wsSYS`。</li><li>不會連接 Source／Archive Database。</li><li>不會搬移、建立或刪除任何資料。</li><li>不會寫入 SYS EventLog。</li></ul>
        <div class="audit-card"><strong>模擬操作者</strong><span>{{ props.currentUserNo }}</span><small>畫面上的身份只作展示，不作授權判斷。</small></div>
      </aside>
    </section>

    <section v-else-if="activeTab === 'check'" class="panel">
      <div class="panel-heading"><div><h2>資料庫結構檢查</h2><p>來源會比對選取目的端的封存表格與欄位；欄位型別／長度差異需人工處理。</p></div></div>
      <div class="compare-toolbar">
        <label class="field"><span>目的端</span><select v-model="selectedConfigId"><option v-for="row in configs" :key="row.id" :value="row.id">{{ row.archiveDatabase }}（{{ row.databaseType }}）</option></select></label>
        <button class="button button-primary" type="button" @click="startCompare">開始合成比對</button>
      </div>
      <div class="inline-note">「修正」在原程式會呼叫 ExeCorrectColumnSQLCommand 修改目的端結構。此 DEV 僅移除可修正差異的合成列，型別／長度不一致會保留，沒有執行 DDL。</div>
      <div class="panel-heading table-subheading"><div><h3>比對結果</h3><p>{{ compareRows.length }} 筆合成差異</p></div><div class="toolbar-actions"><button class="button" type="button" :disabled="!compareRows.length" @click="selectAllDifferences(true)">全選</button><button class="button" type="button" :disabled="!compareRows.length" @click="selectAllDifferences(false)">取消全選</button><button class="button button-warning" type="button" :disabled="!compareRows.some(row => row.selected)" @click="simulateCorrection">模擬修正</button></div></div>
      <div class="table-wrap">
        <table><thead><tr><th>選取</th><th>差異類型</th><th>資料表</th><th>欄位</th><th>來源型別</th><th>目的端型別</th></tr></thead>
          <tbody><tr v-for="row in compareRows" :key="row.id"><td><input v-model="row.selected" type="checkbox"></td><td><span class="type-chip" :class="{ mismatch: row.differenceType.includes('Mismatch') }">{{ row.differenceType }}</span></td><td class="mono">{{ row.tableName }}</td><td class="mono">{{ row.columnName || '—' }}</td><td class="mono">{{ row.sourceType || '—' }}</td><td class="mono">{{ row.targetType || '—' }}</td></tr><tr v-if="!compareRows.length"><td colspan="6" class="empty">尚未執行合成結構比對。</td></tr></tbody>
        </table>
      </div>
    </section>

    <section v-else class="panel">
      <div class="panel-heading"><div><h2>封存資料庫設定</h2><p>原系統儲存目的端資料庫連線資訊；DEV 使用合成設定且不保存密碼。</p></div><div class="toolbar-actions"><button class="button" type="button" @click="openConfigForm">新增目的端</button><button class="button button-primary" type="button" :disabled="!selectedConfig" @click="enableConfig">啟用選取列</button></div></div>
      <div class="table-wrap">
        <table><thead><tr><th>選取</th><th>目的端代號</th><th>類型</th><th>Data Source</th><th>Initial Catalog</th><th>使用者</th><th>密碼</th><th>啟用</th><th>說明</th></tr></thead>
          <tbody><tr v-for="row in configs" :key="row.id" :class="{ active: selectedConfigId === row.id }" @click="selectedConfigId = row.id"><td><input type="radio" name="archive-config" :checked="selectedConfigId === row.id" @click.stop="selectedConfigId = row.id"></td><td class="mono">{{ row.archiveDatabase }}</td><td>{{ row.databaseType }}</td><td class="mono">{{ row.dataSource }}</td><td class="mono">{{ row.initialCatalog || '—' }}</td><td class="mono">{{ row.userNo }}</td><td>••••••（合成）</td><td><span class="status-chip" :class="row.activeStatus ? 'enabled' : 'disabled'">{{ row.activeStatus ? '啟用' : '停用' }}</span></td><td>{{ row.description || '—' }}</td></tr><tr v-if="!configs.length"><td colspan="9" class="empty">沒有合成目的端設定。</td></tr></tbody>
        </table>
      </div>
      <p class="hint">原來源在第一筆設定時預設啟用；啟用其他目的端會先停用目前項目。DEV 僅在頁面記憶體模擬此單一啟用狀態。</p>
    </section>

    </div>
    <div v-if="modalKind || pendingRun" class="modal-backdrop" @click.self="closeModal">
      <section v-if="pendingRun" class="modal confirm-modal" role="dialog" aria-modal="true" aria-labelledby="confirm-title">
        <p class="eyebrow">DEV SIMULATION</p><h2 id="confirm-title">{{ pendingRunLabel }}</h2>
        <p>截止日：{{ pendingRun.cutoff }}；目的端：{{ pendingRun.destination?.archiveDatabase || "不適用" }}；表格：{{ pendingRun.basis.map(row => row.archiveTableName).join("、") }}</p><p>原 WinForms 會對資料執行不可逆的封存或刪除。此按鈕只顯示合成進度，不連資料庫，也不修改資料。</p>
        <div class="modal-actions"><button class="button" type="button" @click="pendingRun = null">取消</button><button class="button button-primary" type="button" @click="confirmRun">開始合成演示</button></div>
      </section>
      <section v-else-if="modalKind === 'basis'" class="modal" role="dialog" aria-modal="true" aria-labelledby="basis-title">
        <div class="modal-heading"><div><p class="eyebrow">SS511 · SYNTHETIC BASIS</p><h2 id="basis-title">新增封存表格設定</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeModal">×</button></div>
        <div class="form-grid">
          <label v-if="activeTab === 'mo'" class="field wide"><span>Archive Type</span><select v-model="basisDraft.archiveType"><option v-for="type in moTypes" :key="type" :value="type">{{ archiveTypeLabel[type] }}</option></select></label>
          <label class="field"><span>Archive Table Name *</span><input v-model="basisDraft.archiveTableName" maxlength="64" autocomplete="off"></label>
          <label class="field"><span>Condition Column *</span><input v-model="basisDraft.conditionColumn" maxlength="64" autocomplete="off"></label>
          <label class="field wide"><span>Description</span><input v-model="basisDraft.description" maxlength="200"></label>
          <p class="form-help wide">History Table Name 依原表單規則由 Archive Table Name 衍生；此資料只保存在 DEV 記憶體。</p>
        </div>
        <p class="form-help" role="status">{{ notice }}</p><div class="modal-actions"><button class="button" type="button" @click="closeModal">取消</button><button class="button button-primary" type="button" @click="saveBasis">新增合成設定</button></div>
      </section>
      <section v-else-if="modalKind === 'relation'" class="modal" role="dialog" aria-modal="true" aria-labelledby="relation-title">
        <div class="modal-heading"><div><p class="eyebrow">SS511 · SYNTHETIC RELATION</p><h2 id="relation-title">新增子表關聯</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeModal">×</button></div>
        <div class="form-grid">
          <label class="field wide"><span>Relation Table（主表）</span><input :value="activeBasis?.archiveTableName" readonly></label>
          <label class="field wide"><span>Archive Table（子表）*</span><input v-model="relationDraft.archiveTableName" maxlength="64"></label>
          <label class="field"><span>Parent Column 1 *</span><input v-model="relationDraft.parentColumn1"></label><label class="field"><span>Child Column 1 *</span><input v-model="relationDraft.childColumn1"></label>
          <label class="field"><span>Parent Column 2</span><input v-model="relationDraft.parentColumn2"></label><label class="field"><span>Child Column 2</span><input v-model="relationDraft.childColumn2"></label>
          <label class="field"><span>Parent Column 3</span><input v-model="relationDraft.parentColumn3"></label><label class="field"><span>Child Column 3</span><input v-model="relationDraft.childColumn3"></label>
          <p class="form-help wide">第二、三組欄位必須成對填寫；欄位是否存在只由正式 Service／Core 驗證。</p>
        </div>
        <p class="form-help" role="status">{{ notice }}</p><div class="modal-actions"><button class="button" type="button" @click="closeModal">取消</button><button class="button button-primary" type="button" @click="saveRelation">新增合成關聯</button></div>
      </section>
      <section v-else-if="modalKind === 'config'" class="modal" role="dialog" aria-modal="true" aria-labelledby="config-title">
        <div class="modal-heading"><div><p class="eyebrow">SS511 · SYNTHETIC TARGET</p><h2 id="config-title">新增封存資料庫</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeModal">×</button></div>
        <div class="form-grid">
          <label class="field"><span>Archive Database *</span><input v-model="configDraft.archiveDatabase" maxlength="64" autocomplete="off"></label>
          <label class="field"><span>Database Type *</span><select v-model="configDraft.databaseType"><option value="ORACLE">Oracle</option><option value="MSSQL">SQL Server</option></select></label>
          <label class="field wide"><span>Data Source *</span><input v-model="configDraft.dataSource" autocomplete="off" placeholder="合成主機或服務名稱"></label>
          <label class="field"><span>User No *</span><input v-model="configDraft.userNo" autocomplete="off"></label>
          <label v-if="configDraft.databaseType === 'MSSQL'" class="field"><span>Initial Catalog *</span><input v-model="configDraft.initialCatalog" autocomplete="off"></label>
          <label class="field"><span>Password（合成值）*</span><input v-model="configDraft.password" type="password" autocomplete="new-password"></label>
          <label class="field"><span>Description</span><input v-model="configDraft.description"></label>
          <label class="execution-select wide"><input v-model="configDraft.makeActive" type="checkbox"><span>新增後設為唯一啟用目的端</span></label>
          <p class="form-help wide">密碼僅作必填互動演示；送出後清除，不呼叫 Service、不寫檔、不記錄至日誌。</p>
        </div>
        <p class="form-help" role="status">{{ notice }}</p><div class="modal-actions"><button class="button" type="button" @click="closeModal">取消</button><button class="button button-primary" type="button" @click="saveConfig">新增合成目的端</button></div>
      </section>
    </div>
  </main>
</template>

<style scoped>
.archive-page{display:grid;gap:14px;padding:18px;color:#203246}.page-heading,.panel-heading,.toolbar-actions,.header-actions,.date-row,.compare-toolbar,.modal-heading,.modal-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-heading{align-items:flex-start}.page-heading h1{margin:3px 0;font-size:26px}.eyebrow{margin:0;color:#337c85;font-size:11px;font-weight:800;letter-spacing:.14em}.subhead,.panel-heading p{margin:5px 0 0;color:#718196;font-size:12px}.header-actions,.toolbar-actions{flex-wrap:wrap}.dev-badge{border-radius:999px;padding:6px 10px;background:#fff4dc;color:#876424;font-size:11px;font-weight:800}.notice{display:flex;gap:10px;align-items:flex-start;border:1px solid #b8d9db;border-radius:9px;padding:11px 14px;background:#eaf6f6;color:#315c63;font-size:12px}.notice strong{white-space:nowrap}.tabs{display:flex;gap:4px;overflow:auto;border-bottom:1px solid #dce4eb}.tabs button{flex:none;border:0;border-bottom:3px solid transparent;padding:10px 14px;background:transparent;color:#687a8f;font:inherit;font-size:12px;font-weight:750;cursor:pointer}.tabs button.active{border-color:#126b78;color:#126b78}.workspace{display:grid;grid-template-columns:minmax(0,1fr) 275px;gap:14px;align-items:start}.panel{min-width:0;border:1px solid #dce4eb;border-radius:11px;background:#fff;box-shadow:0 4px 15px #1c34400a;padding:15px}.main-panel{padding:0;overflow:hidden}.panel-heading{padding:15px 16px}.panel-heading h2,.panel-heading h3{margin:0;font-size:16px}.panel-heading h3{font-size:14px}.panel-heading p{font-size:11px}.date-row{justify-content:flex-start;flex-wrap:wrap;padding:12px 16px;border-top:1px solid #edf1f4;border-bottom:1px solid #edf1f4}.field{display:flex;min-width:0;flex-direction:column;gap:5px;color:#596d80;font-size:11px;font-weight:750}.field input,.field select{height:35px;min-width:155px;border:1px solid #ced9e2;border-radius:7px;padding:0 9px;background:#fff;color:#203246;font:inherit;font-weight:450}.field input:focus,.field select:focus{outline:2px solid #b6dce0;border-color:#72aeb5}.execution-select{display:flex;align-items:center;gap:7px;color:#506578;font-size:11px;font-weight:700}.execution-select input{accent-color:#126b78}.active-config{margin-left:auto;color:#64768a;font-size:11px}.active-config strong{color:#126b78}.table-wrap{max-height:330px;overflow:auto}table{width:100%;border-collapse:collapse;font-size:11px;white-space:nowrap}th,td{padding:9px 10px;border-bottom:1px solid #edf0f4;text-align:left}th{position:sticky;top:0;z-index:1;background:#f6f8fb;color:#61718a;font-size:10px;font-weight:800;letter-spacing:.035em}tbody tr{cursor:pointer}tbody tr:hover{background:#f8fbff}tbody tr.active{background:#eaf3ff}tbody tr:last-child td{border-bottom:0}td input[type=checkbox],td input[type=radio]{accent-color:#126b78}.mono{font-family:Consolas,'Courier New',monospace;font-size:10px}.type-chip,.status-chip{display:inline-block;border-radius:999px;padding:4px 8px;background:#edf3f8;color:#526b80;font-size:10px;font-weight:750}.type-chip.mismatch{background:#fff0ed;color:#a94c40}.status-chip.enabled{background:#e6f4ea;color:#34724b}.status-chip.disabled{background:#edf0f4;color:#6d7887}td select{border:1px solid #d4dee6;border-radius:5px;padding:4px;background:#fff;color:#40566b;font-size:10px}.empty{text-align:center;color:#8793a4;padding:24px}.relation-heading{padding-top:12px;border-top:1px solid #edf1f4}.relation-table{max-height:220px}.process-panel{display:grid;gap:12px}.process-panel .panel-heading{padding:0}.process-summary{display:grid;gap:8px;margin:0}.process-summary div{display:flex;justify-content:space-between;gap:10px;padding-bottom:7px;border-bottom:1px solid #edf1f4}.process-summary dt{color:#75869a;font-size:10px}.process-summary dd{margin:0;color:#344d63;font-size:10px;font-weight:700;text-align:right}.progress-track{height:9px;overflow:hidden;border-radius:999px;background:#eaf0f4}.progress-track span{display:block;height:100%;border-radius:inherit;background:#168090;transition:width .12s ease}.button{border:1px solid #cad6df;border-radius:7px;padding:8px 11px;background:#fff;color:#294459;font:inherit;font-size:11px;font-weight:700;cursor:pointer}.button:hover{border-color:#82aeb5;background:#f5fbfb}.button:disabled{cursor:not-allowed;opacity:.45}.button-primary{border-color:#126b78;background:#126b78;color:#fff}.button-primary:hover{border-color:#0b5864;background:#0b5864}.button-danger{border-color:#e5c5c2;color:#a4473e}.button-danger:hover{border-color:#d99690;background:#fff8f7}.button-warning{border-color:#ead3a8;background:#fff8e8;color:#785b27}.run-button{width:100%;padding:10px}.guard-list{display:grid;gap:7px;margin:0;padding-left:18px;color:#687b8e;font-size:10px;line-height:1.45}.audit-card{display:grid;gap:4px;border:1px solid #e1e8ed;border-radius:8px;padding:10px;background:#f8fafc;font-size:10px}.audit-card span{font-family:Consolas,monospace;color:#31586a}.audit-card small{color:#8492a1}.compare-toolbar{justify-content:flex-start;flex-wrap:wrap;padding:8px 0 14px}.compare-toolbar .field select{min-width:260px}.inline-note{margin:0 0 13px;border:1px solid #ead3a8;border-radius:8px;padding:10px 12px;background:#fff8e8;color:#785b27;font-size:11px;line-height:1.5}.table-subheading{padding:12px 0;border-top:1px solid #edf1f4}.hint,.form-help{margin:10px 0 0;color:#7a8999;font-size:10px;line-height:1.5}.modal-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:18px;background:#12233e80}.modal{width:min(680px,100%);max-height:calc(100vh - 36px);overflow:auto;border-radius:13px;background:#fff;padding:20px;box-shadow:0 22px 70px #0d1d3780}.modal-heading{align-items:flex-start;margin-bottom:15px}.modal-heading h2,.confirm-modal h2{margin:3px 0;font-size:19px}.icon-button{border:0;border-radius:6px;padding:0 7px;background:#f1f4f7;color:#42576b;font-size:22px;cursor:pointer}.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:12px}.form-grid .wide{grid-column:1/-1}.form-grid .field input,.form-grid .field select{width:100%;min-width:0}.form-help{margin:0}.modal-actions{justify-content:flex-end;margin-top:17px;padding-top:13px;border-top:1px solid #e8edf4}.confirm-modal{width:min(470px,100%)}.confirm-modal>p:not(.eyebrow){color:#5f7184;font-size:12px;line-height:1.6}.confirm-modal .modal-actions{margin-top:18px}@media(max-width:1050px){.workspace{grid-template-columns:1fr}.process-panel{grid-template-columns:1fr 1fr}.process-panel .panel-heading{grid-column:1/-1}.run-button{align-self:end}.page-heading{flex-direction:column}.header-actions{width:100%}}@media(max-width:680px){.archive-page{padding:12px}.panel-heading,.date-row{align-items:flex-start;flex-direction:column}.toolbar-actions{width:100%}.form-grid{grid-template-columns:1fr}.form-grid .wide{grid-column:auto}.process-panel{grid-template-columns:1fr}.process-panel .panel-heading{grid-column:auto}.active-config{margin-left:0}.tabs button{padding:9px 10px}}
</style>

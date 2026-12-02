<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'

type EquipmentRelease = {
  equipmentClass: string
  customerNo: string
  deviceNo: string
  opNo: string
  equipmentType: string
  equipmentNo: string
  creator: string
  createDate: string
}
type AccessoryRelease = {
  customerNo: string
  deviceNo: string
  opNo: string
  equipmentType: string
  equipmentNo: string
  accessoryType: string
  qty: number
  accessoryNo: string
  issueState: number
  accLevel: number
  accGroupNo?: string
  creator: string
  createDate: string
}
type EquipmentLog = EquipmentRelease & { reviser: string; reviseDate: string; state: number }
type AccessoryLog = AccessoryRelease & { reviser: string; reviseDate: string; state: number }

const props = defineProps<{ developmentPreview: boolean; currentUserNo?: string }>()
const emit = defineEmits<{ close: [] }>()
const win = globalThis.window
const storageKey = computed(() => 'ymes:dev:prd-equipment-release:v1:' + encodeURIComponent(props.currentUserNo?.trim() ?? ''))
const equipmentClasses = ['DEV-FT-CLASS', 'DEV-QA-CLASS']
const equipmentTypes = ['DEV-TESTER', 'DEV-PROBER', 'DEV-INSPECTOR']
const accessoryTypes = ['DEV-PROBE-CARD', 'DEV-LOAD-BOARD', 'DEV-CONTACTOR']
const equipmentChoices = [
  { equipmentType: 'DEV-TESTER', equipmentNo: 'DEV-FT-TESTER-01' },
  { equipmentType: 'DEV-TESTER', equipmentNo: 'DEV-FT-TESTER-02' },
  { equipmentType: 'DEV-PROBER', equipmentNo: 'DEV-PROBER-01' },
  { equipmentType: 'DEV-PROBER', equipmentNo: 'DEV-PROBER-02' },
  { equipmentType: 'DEV-INSPECTOR', equipmentNo: 'DEV-QA-INSPECT-01' },
]
const accessoryChoices: Record<string, string[]> = {
  'DEV-PROBE-CARD': ['DEV-PC-001', 'DEV-PC-002', 'DEV-PC-003'],
  'DEV-LOAD-BOARD': ['DEV-LB-101', 'DEV-LB-102'],
  'DEV-CONTACTOR': ['DEV-CT-201', 'DEV-CT-202'],
}

function stamp(daysAgo = 0): string {
  const value = new Date(Date.now() - daysAgo * 86400000)
  return value.toISOString().slice(0, 19).replace('T', ' ')
}
function seedEquipment(): EquipmentRelease[] {
  return [
    { equipmentClass: 'DEV-FT-CLASS', customerNo: 'DEV-CUST-A', deviceNo: 'DEV-DEVICE-A', opNo: 'DEV-OP-FT10', equipmentType: 'DEV-TESTER', equipmentNo: 'DEV-FT-TESTER-01', creator: 'DEV', createDate: stamp(4) },
    { equipmentClass: 'DEV-FT-CLASS', customerNo: 'DEV-CUST-A', deviceNo: 'DEV-DEVICE-A', opNo: 'DEV-OP-FT10', equipmentType: 'DEV-TESTER', equipmentNo: 'DEV-FT-TESTER-02', creator: 'DEV', createDate: stamp(4) },
    { equipmentClass: 'DEV-FT-CLASS', customerNo: 'DEV-CUST-A', deviceNo: 'DEV-DEVICE-A', opNo: 'DEV-OP-FT20', equipmentType: 'DEV-PROBER', equipmentNo: 'DEV-PROBER-01', creator: 'DEV', createDate: stamp(3) },
    { equipmentClass: 'DEV-QA-CLASS', customerNo: 'DEV-CUST-B', deviceNo: 'DEV-DEVICE-B', opNo: 'DEV-OP-QA10', equipmentType: 'DEV-INSPECTOR', equipmentNo: 'DEV-QA-INSPECT-01', creator: 'DEV', createDate: stamp(2) },
  ]
}
function seedAccessories(): AccessoryRelease[] {
  const parent = seedEquipment()[0]
  return [
    { ...parent, accessoryType: 'DEV-PROBE-CARD', qty: 1, accessoryNo: '*', issueState: 2, accLevel: 0, creator: 'DEV', createDate: stamp(4) },
    { ...parent, equipmentNo: 'DEV-FT-TESTER-02', accessoryType: 'DEV-LOAD-BOARD', qty: 1, accessoryNo: 'DEV-LB-101', issueState: 0, accLevel: 0, creator: 'DEV', createDate: stamp(4) },
    { ...seedEquipment()[2], accessoryType: 'DEV-CONTACTOR', qty: 2, accessoryNo: '*', issueState: 2, accLevel: 1, creator: 'DEV', createDate: stamp(3) },
  ]
}
function seedEquipmentLogs(): EquipmentLog[] {
  const row = seedEquipment()[3]
  return [{ ...row, reviser: 'DEV', reviseDate: stamp(1), state: 2 }]
}
function seedAccessoryLogs(): AccessoryLog[] {
  const row = seedAccessories()[1]
  return [{ ...row, reviser: 'DEV', reviseDate: stamp(1), state: 2 }]
}

const equipmentRows = ref<EquipmentRelease[]>([])
const accessoryRows = ref<AccessoryRelease[]>([])
const equipmentLogs = ref<EquipmentLog[]>([])
const accessoryLogs = ref<AccessoryLog[]>([])
const readOnly = computed(() => !import.meta.env.DEV || !props.developmentPreview || !props.currentUserNo?.trim())
const activeTab = ref<'current' | 'history'>('current')
const queryDraft = ref({
  equipmentClassOn: true, equipmentClass: '', customerNoOn: true, customerNo: '', deviceNoOn: true, deviceNo: '',
  opNoOn: false, opNo: '', equipmentTypeOn: false, equipmentType: '', equipmentNoOn: false, equipmentNo: '',
})
const appliedQuery = ref({ ...queryDraft.value })
const selectedTreeKey = ref('')
const activeEquipmentKey = ref('')
const selectedEquipmentKeys = ref<string[]>([])
const selectedAccessoryKeys = ref<string[]>([])
const equipmentDialog = ref(false)
const accessoryDialog = ref(false)
const accessoryFormOpen = ref(false)
const equipmentMode = ref<'add' | 'edit'>('add')
const accessoryMode = ref<'add' | 'edit'>('add')
const editingOwnerKey = ref('')
const editingEquipmentType = ref('')
const editingAccessoryKey = ref('')
const editingParentKey = ref('')
const editingSnapshot = ref('')
const draftEquipment = ref({ equipmentClass: '', customerNo: '', deviceNo: '', opNo: '', equipmentType: '', equipmentNos: [] as string[] })
const draftAccessory = ref({ accessoryType: '', qty: 1, assignAccessoryNo: false, accessoryNos: [] as string[], accGroupNo: '', accLevel: 0 })
const notice = ref('')
const error = ref('')
let storageSnapshot: string | null = null
let storageReady = false

function loadData(): void {
  if (!win) {
    equipmentRows.value = seedEquipment(); accessoryRows.value = seedAccessories(); equipmentLogs.value = seedEquipmentLogs(); accessoryLogs.value = seedAccessoryLogs(); return
  }
  try {
    const stored = win.localStorage.getItem(storageKey.value)
    storageSnapshot = stored
    if (stored !== null) {
      const parsed = JSON.parse(stored) as { equipment?: EquipmentRelease[]; accessories?: AccessoryRelease[]; equipmentLogs?: EquipmentLog[]; accessoryLogs?: AccessoryLog[] }
      const isEquipment = (row: EquipmentRelease) => row && ['equipmentClass', 'customerNo', 'deviceNo', 'opNo', 'equipmentType', 'equipmentNo', 'creator', 'createDate'].every(key => typeof (row as unknown as Record<string, unknown>)[key] === 'string')
      const isAccessory = (row: AccessoryRelease) => row && ['customerNo', 'deviceNo', 'opNo', 'equipmentType', 'equipmentNo', 'accessoryType', 'accessoryNo', 'creator', 'createDate'].every(key => typeof (row as unknown as Record<string, unknown>)[key] === 'string') && [row.qty, row.issueState, row.accLevel].every(value => typeof value === 'number' && Number.isFinite(value)) && (row.accGroupNo === undefined || typeof row.accGroupNo === 'string')
      const isLog = (row: EquipmentLog | AccessoryLog) => typeof row.reviser === 'string' && typeof row.reviseDate === 'string' && typeof row.state === 'number' && Number.isFinite(row.state)
      if (!parsed || !Array.isArray(parsed.equipment) || !parsed.equipment.every(isEquipment) || !Array.isArray(parsed.accessories) || !parsed.accessories.every(isAccessory) || !Array.isArray(parsed.equipmentLogs) || !parsed.equipmentLogs.every(row => isEquipment(row) && isLog(row)) || !Array.isArray(parsed.accessoryLogs) || !parsed.accessoryLogs.every(row => isAccessory(row) && isLog(row))) throw new Error('Invalid DEV fixture')
      equipmentRows.value = parsed.equipment
      accessoryRows.value = parsed.accessories
      equipmentLogs.value = parsed.equipmentLogs
      accessoryLogs.value = parsed.accessoryLogs
      storageReady = true
      return
    }
  } catch { equipmentRows.value = []; accessoryRows.value = []; equipmentLogs.value = []; accessoryLogs.value = []; error.value = '無法讀取 DEV 假資料，請重新整理。'; return }
  equipmentRows.value = seedEquipment(); accessoryRows.value = seedAccessories(); equipmentLogs.value = seedEquipmentLogs(); accessoryLogs.value = seedAccessoryLogs()
  storageReady = true
}
function snapshotStore(): string {
  return JSON.stringify({ equipment: equipmentRows.value, accessories: accessoryRows.value, equipmentLogs: equipmentLogs.value, accessoryLogs: accessoryLogs.value })
}
function persist(message: string, before: string): boolean {
  if (readOnly.value) return false
  try {
    if (!storageReady) throw new Error('DEV 假資料尚未讀取。')
    if (win.localStorage.getItem(storageKey.value) !== storageSnapshot) throw new Error('DEV 假資料已在其他頁面變更，請重新整理。')
    const next = snapshotStore()
    win.localStorage.setItem(storageKey.value, next)
    storageSnapshot = next
  }
  catch {
    const old = JSON.parse(before)
    equipmentRows.value = old.equipment; accessoryRows.value = old.accessories; equipmentLogs.value = old.equipmentLogs; accessoryLogs.value = old.accessoryLogs
    error.value = '瀏覽器儲存失敗或資料已在其他頁面變更，變更未保存；請重新整理。'; notice.value = ''
    return false
  }
  notice.value = message; error.value = ''
  return true
}
function resetContext(): void {
  equipmentRows.value = []; accessoryRows.value = []; equipmentLogs.value = []; accessoryLogs.value = []
  selectedTreeKey.value = ''; activeEquipmentKey.value = ''; selectedEquipmentKeys.value = []; selectedAccessoryKeys.value = []
  equipmentDialog.value = false; accessoryDialog.value = false; accessoryFormOpen.value = false
  editingOwnerKey.value = ''; editingEquipmentType.value = ''; editingAccessoryKey.value = ''; editingParentKey.value = ''; editingSnapshot.value = ''
  storageSnapshot = null
  storageReady = false
  draftEquipment.value = { equipmentClass: '', customerNo: '', deviceNo: '', opNo: '', equipmentType: '', equipmentNos: [] }
  draftAccessory.value = { accessoryType: '', qty: 1, assignAccessoryNo: false, accessoryNos: [], accGroupNo: '', accLevel: 0 }
  queryDraft.value = { equipmentClassOn: true, equipmentClass: '', customerNoOn: true, customerNo: '', deviceNoOn: true, deviceNo: '', opNoOn: false, opNo: '', equipmentTypeOn: false, equipmentType: '', equipmentNoOn: false, equipmentNo: '' }
  appliedQuery.value = { ...queryDraft.value }; activeTab.value = 'current'; notice.value = ''; error.value = ''
  if (!readOnly.value) loadData()
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, resetContext, { flush: 'sync' })
onMounted(resetContext)

function equipmentKey(row: EquipmentRelease): string { return [row.customerNo, row.deviceNo, row.opNo, row.equipmentType, row.equipmentNo].join('\u0000') }
function ownerKey(row: Pick<EquipmentRelease, 'customerNo' | 'deviceNo' | 'opNo'>): string { return [row.customerNo, row.deviceNo, row.opNo].join('\u0000') }
function accessoryKey(row: AccessoryRelease): string { return [row.customerNo, row.deviceNo, row.opNo, row.equipmentType, row.equipmentNo, row.accLevel, row.accessoryType, row.accessoryNo].join('\u0000') }
const filteredEquipment = computed(() => equipmentRows.value.filter(row => {
  const q = appliedQuery.value
  if (q.equipmentClassOn && q.equipmentClass && row.equipmentClass !== q.equipmentClass) return false
  if (q.customerNoOn && q.customerNo && row.customerNo !== q.customerNo) return false
  if (q.deviceNoOn && q.deviceNo && !row.deviceNo.toLowerCase().includes(q.deviceNo.toLowerCase())) return false
  if (q.opNoOn && q.opNo && row.opNo !== q.opNo) return false
  if (q.equipmentTypeOn && q.equipmentType && row.equipmentType !== q.equipmentType) return false
  if (q.equipmentNoOn && q.equipmentNo && !row.equipmentNo.toLowerCase().includes(q.equipmentNo.toLowerCase())) return false
  return true
}).sort((a, b) => a.customerNo.localeCompare(b.customerNo) || a.deviceNo.localeCompare(b.deviceNo) || a.opNo.localeCompare(b.opNo) || a.equipmentNo.localeCompare(b.equipmentNo)))
const treeKeys = computed(() => [...new Set(filteredEquipment.value.map(row => `${row.customerNo}\u0000${row.deviceNo}`))])
const selectedTreeRows = computed(() => filteredEquipment.value.filter(row => `${row.customerNo}\u0000${row.deviceNo}` === selectedTreeKey.value))
const activeEquipment = computed(() => selectedEquipmentKeys.value.length === 1 ? selectedTreeRows.value.find(row => equipmentKey(row) === selectedEquipmentKeys.value[0]) ?? null : null)
const accessoryDetails = computed(() => activeEquipment.value ? accessoryRows.value.filter(row => ownerKey(row) === ownerKey(activeEquipment.value!) && row.equipmentNo === activeEquipment.value!.equipmentNo && row.equipmentType === activeEquipment.value!.equipmentType) : [])
const selectableEquipment = computed(() => equipmentChoices.filter(item => item.equipmentType === draftEquipment.value.equipmentType))
const selectableAccessories = computed(() => accessoryChoices[draftAccessory.value.accessoryType] ?? [])
const groupRows = computed(() => selectedTreeRows.value)
const selectedEquipmentRows = computed(() => filteredEquipment.value.filter(row => selectedEquipmentKeys.value.includes(equipmentKey(row))))
const selectedAccessoryRows = computed(() => accessoryDetails.value.filter(row => selectedAccessoryKeys.value.includes(accessoryKey(row))))
watch(treeKeys, keys => { if (!keys.includes(selectedTreeKey.value)) selectedTreeKey.value = keys[0] ?? '' }, { immediate: true })
watch(selectedTreeRows, rows => {
  selectedEquipmentKeys.value = selectedEquipmentKeys.value.filter(key => rows.some(row => equipmentKey(row) === key))
  activeEquipmentKey.value = selectedEquipmentKeys.value.length === 1 ? selectedEquipmentKeys.value[0] : ''
}, { flush: 'sync' })

function runQuery(): void {
  appliedQuery.value = { ...queryDraft.value }
  activeEquipmentKey.value = ''; selectedEquipmentKeys.value = []; selectedAccessoryKeys.value = []; notice.value = ''
}
function chooseTree(key: string): void { selectedTreeKey.value = key; activeEquipmentKey.value = ''; selectedEquipmentKeys.value = []; selectedAccessoryKeys.value = [] }
function chooseEquipment(row: EquipmentRelease, event: MouseEvent): void {
  if (readOnly.value || equipmentDialog.value || accessoryDialog.value || accessoryFormOpen.value) return
  const key = equipmentKey(row)
  if (event.ctrlKey || event.metaKey) selectedEquipmentKeys.value = selectedEquipmentKeys.value.includes(key) ? selectedEquipmentKeys.value.filter(item => item !== key) : [...selectedEquipmentKeys.value, key]
  else selectedEquipmentKeys.value = [key]
  activeEquipmentKey.value = selectedEquipmentKeys.value.length === 1 ? selectedEquipmentKeys.value[0] : ''
  selectedAccessoryKeys.value = []
}
function applyFilters(): void { runQuery() }

function openEquipmentAdd(): void {
  if (readOnly.value || equipmentDialog.value || accessoryDialog.value || accessoryFormOpen.value) return
  equipmentMode.value = 'add'; editingOwnerKey.value = ''; editingEquipmentType.value = ''; error.value = ''; notice.value = ''
  draftEquipment.value = { equipmentClass: equipmentClasses[0], customerNo: activeEquipment.value?.customerNo ?? '', deviceNo: activeEquipment.value?.deviceNo ?? '', opNo: activeEquipment.value?.opNo ?? '', equipmentType: equipmentTypes[0], equipmentNos: [] }
  equipmentDialog.value = true
}
function openEquipmentEdit(): void {
  const row = activeEquipment.value
  if (!row || readOnly.value || equipmentDialog.value || accessoryDialog.value || accessoryFormOpen.value) return
  equipmentMode.value = 'edit'; editingOwnerKey.value = ownerKey(row); editingEquipmentType.value = row.equipmentType; error.value = ''; notice.value = ''
  const sameOwner = equipmentRows.value.filter(item => ownerKey(item) === ownerKey(row))
  editingSnapshot.value = JSON.stringify(sameOwner.filter(item => item.equipmentType === row.equipmentType))
  draftEquipment.value = { equipmentClass: row.equipmentClass, customerNo: row.customerNo, deviceNo: row.deviceNo, opNo: row.opNo, equipmentType: row.equipmentType, equipmentNos: sameOwner.filter(item => item.equipmentType === row.equipmentType).map(item => item.equipmentNo) }
  equipmentDialog.value = true
}
function toggleEquipment(no: string): void { draftEquipment.value.equipmentNos = draftEquipment.value.equipmentNos.includes(no) ? draftEquipment.value.equipmentNos.filter(item => item !== no) : [...draftEquipment.value.equipmentNos, no] }
function saveEquipment(): void {
  if (readOnly.value || !equipmentDialog.value) return
  if (equipmentMode.value === 'edit' && (!activeEquipment.value || ownerKey(activeEquipment.value) !== editingOwnerKey.value || activeEquipment.value.equipmentType !== editingEquipmentType.value || JSON.stringify(equipmentRows.value.filter(row => ownerKey(row) === editingOwnerKey.value && row.equipmentType === editingEquipmentType.value)) !== editingSnapshot.value)) { error.value = '原設備群組已變更，請重新選取。'; return }
  const d = draftEquipment.value
  if (!d.customerNo.trim() || !d.deviceNo.trim() || !d.opNo.trim()) { error.value = '請輸入 Customer、Device 與 OP。'; return }
  if (!d.equipmentClass || !d.equipmentType) { error.value = '請選擇 Equipment Class 與 Equipment Type。'; return }
  if (!d.equipmentNos.length) { error.value = '請至少選取一項設備。'; return }
  const targetOwner = [d.customerNo.trim(), d.deviceNo.trim(), d.opNo.trim()].join('\u0000')
  const duplicate = equipmentRows.value.some(row => ownerKey(row) === targetOwner && d.equipmentNos.includes(row.equipmentNo) && !(equipmentMode.value === 'edit' && ownerKey(row) === editingOwnerKey.value && row.equipmentType === editingEquipmentType.value))
  if (duplicate) { error.value = '此 Customer／Device／OP 下已有相同設備限制。'; return }
  if (equipmentMode.value === 'edit' && equipmentRows.value.some(row => ownerKey(row) === editingOwnerKey.value && row.equipmentType === editingEquipmentType.value && (targetOwner !== editingOwnerKey.value || d.equipmentType !== editingEquipmentType.value || !d.equipmentNos.includes(row.equipmentNo)) && accessoryRows.value.some(item => ownerKey(item) === ownerKey(row) && item.equipmentType === row.equipmentType && item.equipmentNo === row.equipmentNo))) { error.value = '仍有配件限制的設備無法從群組移除；請先處理配件。'; return }
  const before = snapshotStore(); const now = stamp()
  const retained = equipmentMode.value === 'edit' ? equipmentRows.value.filter(row => !(ownerKey(row) === editingOwnerKey.value && row.equipmentType === editingEquipmentType.value)) : equipmentRows.value
  const next = d.equipmentNos.map(equipmentNo => ({ equipmentClass: d.equipmentClass, customerNo: d.customerNo.trim(), deviceNo: d.deviceNo.trim(), opNo: d.opNo.trim(), equipmentType: d.equipmentType, equipmentNo, creator: 'DEV', createDate: now }))
  if (equipmentMode.value === 'add') equipmentLogs.value.unshift(...next.map(row => ({ ...row, reviser: 'DEV', reviseDate: now, state: 0 })))
  equipmentRows.value = [...retained, ...next]
  if (!persist(equipmentMode.value === 'edit' ? 'DEV 設備限制群組已重建。' : 'DEV 設備限制假資料已新增。', before)) return
  equipmentDialog.value = false
  selectedTreeKey.value = `${d.customerNo.trim()}\u0000${d.deviceNo.trim()}`
  const visible = next.find(row => selectedTreeRows.value.some(item => equipmentKey(item) === equipmentKey(row)))
  selectedEquipmentKeys.value = visible ? [equipmentKey(visible)] : []; activeEquipmentKey.value = selectedEquipmentKeys.value[0] ?? ''
}
function deleteEquipment(): void {
  const targets = selectedEquipmentRows.value.map(row => ({ ...row }))
  if (readOnly.value || equipmentDialog.value || accessoryDialog.value || accessoryFormOpen.value || !targets.length) return
  const keys = new Set(targets.map(equipmentKey))
  if (!win?.confirm(`確定刪除以下設備限制？其配件限制也會一併移除。\n${targets.map(row => [row.customerNo, row.deviceNo, row.opNo, row.equipmentType, row.equipmentNo].join(' / ')).join('\n')}`)) return
  if (readOnly.value || JSON.stringify(selectedEquipmentRows.value) !== JSON.stringify(targets)) { error.value = '選取資料已變更，請重新確認。'; return }
  const before = snapshotStore(); const now = stamp()
  for (const row of targets) {
    equipmentLogs.value.unshift({ ...row, reviser: 'DEV', reviseDate: now, state: 2 })
    for (const accessory of accessoryRows.value.filter(item => ownerKey(item) === ownerKey(row) && item.equipmentType === row.equipmentType && item.equipmentNo === row.equipmentNo)) accessoryLogs.value.unshift({ ...accessory, reviser: 'DEV', reviseDate: now, state: 2 })
  }
  equipmentRows.value = equipmentRows.value.filter(row => !keys.has(equipmentKey(row)))
  accessoryRows.value = accessoryRows.value.filter(row => !targets.some(target => ownerKey(target) === ownerKey(row) && target.equipmentType === row.equipmentType && target.equipmentNo === row.equipmentNo))
  if (!persist('DEV 設備限制與其配件限制已刪除，歷程已加入合成資料。', before)) return
  selectedEquipmentKeys.value = []; activeEquipmentKey.value = ''
}

function openAccessoryAdd(): void {
  if (readOnly.value || !activeEquipment.value || equipmentDialog.value || accessoryFormOpen.value) return
  editingParentKey.value = equipmentKey(activeEquipment.value); editingSnapshot.value = JSON.stringify(activeEquipment.value)
  accessoryMode.value = 'add'; editingAccessoryKey.value = ''; error.value = ''; notice.value = ''
  draftAccessory.value = { accessoryType: accessoryTypes[0], qty: 1, assignAccessoryNo: false, accessoryNos: [], accGroupNo: '', accLevel: 0 }
  accessoryDialog.value = true; accessoryFormOpen.value = true
}
function openAccessoryEdit(): void {
  const row = selectedAccessoryRows.value.length === 1 ? selectedAccessoryRows.value[0] : null
  if (!row || readOnly.value || !activeEquipment.value || equipmentDialog.value || accessoryFormOpen.value) return
  editingParentKey.value = equipmentKey(activeEquipment.value); editingSnapshot.value = JSON.stringify([activeEquipment.value, row])
  accessoryMode.value = 'edit'; editingAccessoryKey.value = accessoryKey(row); error.value = ''; notice.value = ''
  draftAccessory.value = { accessoryType: row.accessoryType, qty: row.qty, assignAccessoryNo: row.accessoryNo !== '*', accessoryNos: row.accessoryNo === '*' ? [] : [row.accessoryNo], accGroupNo: row.accGroupNo ?? '', accLevel: row.accLevel }
  accessoryDialog.value = true; accessoryFormOpen.value = true
}
function changeAccessoryType(): void { draftAccessory.value.accessoryNos = []; draftAccessory.value.accGroupNo = '' }
function toggleAccessoryNo(no: string): void { draftAccessory.value.accessoryNos = draftAccessory.value.accessoryNos.includes(no) ? draftAccessory.value.accessoryNos.filter(item => item !== no) : [...draftAccessory.value.accessoryNos, no] }
function saveAccessory(): void {
  const parent = activeEquipment.value
  if (readOnly.value || !parent || !accessoryFormOpen.value || equipmentKey(parent) !== editingParentKey.value) return
  const original = accessoryDetails.value.find(row => accessoryKey(row) === editingAccessoryKey.value)
  if (JSON.stringify(accessoryMode.value === 'edit' ? [parent, original] : parent) !== editingSnapshot.value) { error.value = '原設備或配件已變更，請重新選取。'; return }
  const d = draftAccessory.value
  if (!d.accessoryType || !Number.isFinite(d.qty) || d.qty <= 0 || !Number.isSafeInteger(d.accLevel) || d.accLevel < 0) { error.value = '請選擇配件類型、輸入大於 0 的數量及非負整數 ACCLevel。'; return }
  if (d.assignAccessoryNo && !d.accessoryNos.length) { error.value = '請選取至少一個配件編號，或取消指定配件編號。'; return }
  const originalKey = editingAccessoryKey.value
  const nos = d.assignAccessoryNo ? [...new Set(d.accessoryNos)] : ['*']
  const before = snapshotStore(); const now = stamp()
  const next = nos.map(accessoryNo => ({ customerNo: parent.customerNo, deviceNo: parent.deviceNo, opNo: parent.opNo, equipmentType: parent.equipmentType, equipmentNo: parent.equipmentNo, accessoryType: d.accessoryType, qty: d.qty, accessoryNo, issueState: accessoryMode.value === 'add' ? 2 : (original?.issueState ?? 2), accLevel: d.accLevel, accGroupNo: d.accGroupNo, creator: 'DEV', createDate: now }))
  const retained = accessoryMode.value === 'edit' ? accessoryRows.value.filter(row => accessoryKey(row) !== originalKey) : accessoryRows.value
  if (next.some(row => retained.some(item => accessoryKey(item) === accessoryKey(row)))) { error.value = '配件限制已存在，請重新選擇。'; return }
  accessoryRows.value = [...retained, ...next]
  if (!persist(accessoryMode.value === 'edit' ? 'DEV 配件限制假資料已修改。' : 'DEV 配件限制假資料已新增；IssueState 保留來源原始數值示意。', before)) return
  accessoryFormOpen.value = false
  selectedAccessoryKeys.value = []
}
function deleteAccessory(): void {
  const rows = selectedAccessoryRows.value.map(row => ({ ...row })); const parent = activeEquipment.value ? { ...activeEquipment.value } : null
  if (readOnly.value || !parent || equipmentDialog.value || accessoryFormOpen.value || !rows.length) return
  if (!win?.confirm(`確定刪除以下配件限制？\n${rows.map(row => [row.equipmentNo, row.accessoryType, row.accessoryNo, row.accLevel].join(' / ')).join('\n')}`)) return
  if (readOnly.value || JSON.stringify(activeEquipment.value) !== JSON.stringify(parent) || JSON.stringify(selectedAccessoryRows.value) !== JSON.stringify(rows)) { error.value = '選取資料已變更，請重新確認。'; return }
  const before = snapshotStore(); const keys = new Set(rows.map(accessoryKey)); const now = stamp()
  accessoryLogs.value.unshift(...rows.map(row => ({ ...row, reviser: 'DEV', reviseDate: now, state: 2 })))
  accessoryRows.value = accessoryRows.value.filter(row => !keys.has(accessoryKey(row)))
  if (!persist('DEV 配件限制已刪除，歷程已加入合成資料。', before)) return
  selectedAccessoryKeys.value = []
}
function selectAccessory(row: AccessoryRelease, event: MouseEvent): void {
  if (readOnly.value || equipmentDialog.value || accessoryFormOpen.value) return
  const key = accessoryKey(row)
  selectedAccessoryKeys.value = event.ctrlKey || event.metaKey
    ? selectedAccessoryKeys.value.includes(key) ? selectedAccessoryKeys.value.filter(item => item !== key) : [...selectedAccessoryKeys.value, key]
    : [key]
}
function closeDialogs(): void { equipmentDialog.value = false; accessoryDialog.value = false; accessoryFormOpen.value = false; error.value = '' }
</script>

<template>
  <section class="pdi01-page">
    <p v-if="readOnly" class="pdi01-banner">目前僅提供開發區預覽，正式 API 尚未接線。</p>
    <template v-else>
    <div :inert="equipmentDialog || accessoryDialog || accessoryFormOpen">
    <header class="pdi01-header"><div><h1>產品設備限制維護</h1><small>I_EQUIPMENT RELEASE · PDI01</small></div><button type="button" @click="emit('close')">關閉</button></header>
    <p class="pdi01-banner">{{ readOnly ? '目前僅有 DEV 示意資料；正式 API 尚未接線。' : 'DEV 假資料模式：所有變更只保存在此瀏覽器。' }}</p>
    <p v-if="notice" class="pdi01-notice">{{ notice }}</p><p v-if="error && !equipmentDialog && !accessoryDialog" class="pdi01-error">{{ error }}</p>
    <nav class="pdi01-tabs"><button type="button" :class="{ active: activeTab === 'current' }" @click="activeTab = 'current'">目前設定</button><button type="button" :class="{ active: activeTab === 'history' }" @click="activeTab = 'history'">歷程查詢</button></nav>

    <template v-if="activeTab === 'current'">
      <section class="pdi01-query">
        <label><input v-model="queryDraft.equipmentClassOn" type="checkbox"> Equipment Class<select v-model="queryDraft.equipmentClass" :disabled="!queryDraft.equipmentClassOn"><option value="">全部</option><option v-for="item in equipmentClasses" :key="item">{{ item }}</option></select></label>
        <label><input v-model="queryDraft.customerNoOn" type="checkbox"> Customer No<input v-model.trim="queryDraft.customerNo" :disabled="!queryDraft.customerNoOn"></label>
        <label><input v-model="queryDraft.deviceNoOn" type="checkbox"> Device No<input v-model.trim="queryDraft.deviceNo" :disabled="!queryDraft.deviceNoOn"></label>
        <label><input v-model="queryDraft.opNoOn" type="checkbox"> OP No<input v-model.trim="queryDraft.opNo" :disabled="!queryDraft.opNoOn"></label>
        <label><input v-model="queryDraft.equipmentTypeOn" type="checkbox"> Equipment Type<select v-model="queryDraft.equipmentType" :disabled="!queryDraft.equipmentTypeOn"><option value="">全部</option><option v-for="item in equipmentTypes" :key="item">{{ item }}</option></select></label>
        <label><input v-model="queryDraft.equipmentNoOn" type="checkbox"> Equipment No<input v-model.trim="queryDraft.equipmentNo" :disabled="!queryDraft.equipmentNoOn"></label>
        <button class="pdi01-primary" type="button" @click="applyFilters">查詢</button>
      </section>
      <div class="pdi01-layout">
        <aside class="pdi01-tree"><h2>客戶／Device</h2><button v-for="key in treeKeys" :key="key" type="button" :class="{ active: selectedTreeKey === key }" @click="chooseTree(key)">{{ key.split('\u0000')[0] }}<strong>{{ key.split('\u0000')[1] }}</strong></button><p v-if="!treeKeys.length" class="pdi01-empty">沒有符合的設定。</p></aside>
        <section class="pdi01-grid-block"><header><h2>設備限制</h2><small>Ctrl 可多選；選取一列查看配件限制</small></header><div class="pdi01-table-wrap"><table><thead><tr><th>Equipment Class</th><th>Customer</th><th>Device</th><th>OP</th><th>Equipment Type</th><th>Equipment No</th><th>Creator</th><th>Create Date</th></tr></thead><tbody>
          <tr v-for="row in groupRows" :key="equipmentKey(row)" :class="{ selected: activeEquipmentKey === equipmentKey(row), checked: selectedEquipmentKeys.includes(equipmentKey(row)) }" @click="chooseEquipment(row, $event)" @dblclick="!readOnly && openEquipmentEdit()"><td>{{ row.equipmentClass }}</td><td>{{ row.customerNo }}</td><td>{{ row.deviceNo }}</td><td>{{ row.opNo }}</td><td>{{ row.equipmentType }}</td><td>{{ row.equipmentNo }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td></tr><tr v-if="!groupRows.length"><td colspan="8" class="pdi01-empty">請查詢或選擇 Customer／Device。</td></tr>
        </tbody></table></div>
          <section class="pdi01-accessories"><header><div><h3>設備配件限制</h3><small v-if="activeEquipment">{{ activeEquipment.customerNo }} / {{ activeEquipment.deviceNo }} / {{ activeEquipment.equipmentNo }}</small></div><div class="pdi01-inline-actions"><button type="button" :disabled="readOnly || !activeEquipment" @click="openAccessoryAdd">新增配件</button><button type="button" :disabled="readOnly || selectedAccessoryRows.length !== 1" @click="openAccessoryEdit">修改配件</button><button class="pdi01-danger" type="button" :disabled="readOnly || !selectedAccessoryRows.length" @click="deleteAccessory">刪除配件</button></div></header>
            <div class="pdi01-table-wrap pdi01-child-table"><table><thead><tr><th>Accessory Type</th><th>Qty</th><th>Accessory No</th><th>IssueState</th><th>ACCLevel*</th><th>Creator</th><th>Create Date</th></tr></thead><tbody>
              <tr v-for="row in accessoryDetails" :key="accessoryKey(row)" :class="{ checked: selectedAccessoryKeys.includes(accessoryKey(row)) }" @click="selectAccessory(row, $event)" @dblclick="!readOnly && openAccessoryEdit()"><td>{{ row.accessoryType }}</td><td>{{ row.qty }}</td><td>{{ row.accessoryNo === '*' ? '全部配件 (*)' : row.accessoryNo }}</td><td>{{ row.issueState }}</td><td>{{ row.accLevel }}</td><td>{{ row.creator }}</td><td>{{ row.createDate }}</td></tr><tr v-if="!accessoryDetails.length"><td colspan="7" class="pdi01-empty">此設備尚無 DEV 配件限制。</td></tr>
            </tbody></table></div><small class="pdi01-muted">* ACCLevel 僅為 Core DLL 相容欄位示意；正式欄位是否存在依資料庫版本而定。</small>
          </section>
        </section>
        <aside class="pdi01-actions"><button class="pdi01-primary" type="button" :disabled="readOnly" @click="openEquipmentAdd">新增限制</button><button type="button" :disabled="readOnly || !activeEquipment" @click="openEquipmentEdit">修改限制</button><button class="pdi01-danger" type="button" :disabled="readOnly || !selectedEquipmentRows.length" @click="deleteEquipment">刪除／取消</button><button type="button" :disabled="!activeEquipment" @click="accessoryDialog = true">配件 Release</button></aside>
      </div>
    </template>

    <section v-else class="pdi01-history">
      <header><h2>設備限制異動歷程</h2><small>DEV 合成資料；只顯示本機建立的歷程</small></header>
      <div class="pdi01-table-wrap"><table><thead><tr><th>客戶</th><th>Device</th><th>OP</th><th>Equipment Type</th><th>Equipment No</th><th>Class</th><th>Reviser</th><th>Revise Date</th><th>State</th></tr></thead><tbody><tr v-for="(row, index) in equipmentLogs" :key="`${equipmentKey(row)}-${row.reviseDate}-${index}`"><td>{{ row.customerNo }}</td><td>{{ row.deviceNo }}</td><td>{{ row.opNo }}</td><td>{{ row.equipmentType }}</td><td>{{ row.equipmentNo }}</td><td>{{ row.equipmentClass }}</td><td>{{ row.reviser }}</td><td>{{ row.reviseDate }}</td><td>{{ row.state }}</td></tr><tr v-if="!equipmentLogs.length"><td colspan="9" class="pdi01-empty">沒有設備異動歷程。</td></tr></tbody></table></div>
      <header class="pdi01-history-sub"><h2>設備配件限制異動歷程</h2></header>
      <div class="pdi01-table-wrap"><table><thead><tr><th>客戶</th><th>Device</th><th>OP</th><th>Equipment</th><th>Accessory Type</th><th>Qty</th><th>Accessory No</th><th>IssueState</th><th>Reviser</th><th>Revise Date</th><th>State</th></tr></thead><tbody><tr v-for="(row, index) in accessoryLogs" :key="`${accessoryKey(row)}-${row.reviseDate}-${index}`"><td>{{ row.customerNo }}</td><td>{{ row.deviceNo }}</td><td>{{ row.opNo }}</td><td>{{ row.equipmentNo }}</td><td>{{ row.accessoryType }}</td><td>{{ row.qty }}</td><td>{{ row.accessoryNo }}</td><td>{{ row.issueState }}</td><td>{{ row.reviser }}</td><td>{{ row.reviseDate }}</td><td>{{ row.state }}</td></tr><tr v-if="!accessoryLogs.length"><td colspan="11" class="pdi01-empty">沒有配件異動歷程。</td></tr></tbody></table></div>
    </section>

    </div>
    <div v-if="equipmentDialog" class="pdi01-backdrop" @click.self="closeDialogs"><section class="pdi01-dialog" role="dialog" aria-modal="true" aria-label="設備限制編輯"><header><h2>{{ equipmentMode === 'add' ? '新增設備限制' : '修改設備限制' }}</h2><button type="button" @click="closeDialogs">×</button></header>
      <div class="pdi01-fields"><label>Equipment Class<select v-model="draftEquipment.equipmentClass"><option value="">請選擇</option><option v-for="item in equipmentClasses" :key="item">{{ item }}</option></select></label><label>Customer No<input v-model.trim="draftEquipment.customerNo"></label><label>Device No<input v-model.trim="draftEquipment.deviceNo"></label><label>OP No<input v-model.trim="draftEquipment.opNo"></label><label>Equipment Type<select v-model="draftEquipment.equipmentType" @change="draftEquipment.equipmentNos = []"><option value="">請選擇</option><option v-for="item in equipmentTypes" :key="item">{{ item }}</option></select></label></div>
      <h3>選取設備（可多選）</h3><div class="pdi01-options"><label v-for="item in selectableEquipment" :key="item.equipmentNo"><input v-model="draftEquipment.equipmentNos" type="checkbox" :value="item.equipmentNo"><span>{{ item.equipmentNo }}</span></label><p v-if="!draftEquipment.equipmentType" class="pdi01-empty">請先選取 Equipment Type。</p><p v-else-if="!selectableEquipment.length" class="pdi01-empty">沒有此類 DEV 設備。</p></div><p v-if="error" class="pdi01-error">{{ error }}</p><footer><button type="button" @click="closeDialogs">取消</button><button class="pdi01-primary" type="button" @click="saveEquipment">確認</button></footer>
    </section></div>

    <div v-if="accessoryDialog" class="pdi01-backdrop" :inert="accessoryFormOpen" @click.self="closeDialogs"><section class="pdi01-dialog pdi01-accessory-dialog" role="dialog" aria-modal="true" aria-label="設備配件 Release"><header><h2>設備配件 Release</h2><button type="button" @click="closeDialogs">×</button></header>
      <p v-if="error && !accessoryFormOpen" class="pdi01-error">{{ error }}</p>
      <p v-if="activeEquipment" class="pdi01-banner">{{ activeEquipment.customerNo }} / {{ activeEquipment.deviceNo }} / {{ activeEquipment.opNo }} / {{ activeEquipment.equipmentType }} / {{ activeEquipment.equipmentNo }}</p>
      <div class="pdi01-inline-actions pdi01-accessory-toolbar"><button class="pdi01-primary" type="button" :disabled="readOnly" @click="openAccessoryAdd">新增</button><button type="button" :disabled="readOnly || selectedAccessoryRows.length !== 1" @click="openAccessoryEdit">修改</button><button class="pdi01-danger" type="button" :disabled="readOnly || !selectedAccessoryRows.length" @click="deleteAccessory">刪除</button></div>
      <div class="pdi01-table-wrap"><table><thead><tr><th>Accessory Type</th><th>Qty</th><th>Accessory No</th><th>IssueState</th><th>ACCLevel</th></tr></thead><tbody><tr v-for="row in accessoryDetails" :key="accessoryKey(row)" :class="{ checked: selectedAccessoryKeys.includes(accessoryKey(row)) }" @click="selectAccessory(row, $event)" @dblclick="!readOnly && openAccessoryEdit()"><td>{{ row.accessoryType }}</td><td>{{ row.qty }}</td><td>{{ row.accessoryNo }}</td><td>{{ row.issueState }}</td><td>{{ row.accLevel }}</td></tr><tr v-if="!accessoryDetails.length"><td colspan="5" class="pdi01-empty">尚無配件 Release。</td></tr></tbody></table></div>
      <p class="pdi01-muted">正式簽核由既有 Issue workflow 處理；此 DEV 畫面只顯示 IssueState 數值。</p>
    </section></div>

    <div v-if="accessoryFormOpen" class="pdi01-backdrop pdi01-form-backdrop" @click.self="accessoryFormOpen = false"><section class="pdi01-dialog" role="dialog" aria-modal="true" aria-label="設備配件限制編輯"><header><h2>{{ accessoryMode === 'add' ? '新增設備配件限制' : '修改設備配件限制' }}</h2><button type="button" @click="accessoryFormOpen = false">×</button></header>
      <div class="pdi01-fields"><label>Accessory Type<select v-model="draftAccessory.accessoryType" @change="changeAccessoryType"><option value="">請選擇</option><option v-for="item in accessoryTypes" :key="item">{{ item }}</option></select></label><label>Qty<input v-model.number="draftAccessory.qty" type="number" min="0.01" step="0.01"></label><label>Accessory Group No<input v-model.trim="draftAccessory.accGroupNo" placeholder="可留空"></label><label>ACCLevel<input v-model.number="draftAccessory.accLevel" type="number" min="0"></label></div>
      <label class="pdi01-checkline"><input v-model="draftAccessory.assignAccessoryNo" type="checkbox" @change="!draftAccessory.assignAccessoryNo && (draftAccessory.accessoryNos = [])"> 指定配件編號</label>
      <div class="pdi01-options"><label v-for="item in selectableAccessories" :key="item"><input type="checkbox" :checked="draftAccessory.accessoryNos.includes(item)" :disabled="!draftAccessory.assignAccessoryNo" @change="toggleAccessoryNo(item)"><span>{{ item }}</span></label><p v-if="draftAccessory.assignAccessoryNo && !selectableAccessories.length" class="pdi01-empty">目前類型沒有 DEV 配件編號。</p><p v-if="!draftAccessory.assignAccessoryNo" class="pdi01-empty">未指定配件編號時以 * 作為全部配件示意。</p></div>
      <p v-if="error" class="pdi01-error">{{ error }}</p><footer><button type="button" @click="accessoryFormOpen = false">取消</button><button class="pdi01-primary" type="button" @click="saveAccessory">確認</button></footer>
    </section></div>
    </template>
  </section>
</template>

<style scoped>
.pdi01-page{min-height:100%;padding:18px 22px;background:#f4f6f9;color:#253448;font:14px/1.45 "Segoe UI",sans-serif}.pdi01-header,.pdi01-grid-block>header,.pdi01-accessories>header,.pdi01-history>header,.pdi01-dialog header,.pdi01-dialog footer{display:flex;align-items:center;justify-content:space-between;gap:12px}.pdi01-header h1{margin:0;font-size:22px}.pdi01-page small,.pdi01-muted{color:#6f7e91}.pdi01-page button,.pdi01-page input,.pdi01-page select{font:inherit}.pdi01-page button{border:1px solid #aeb9c7;border-radius:4px;background:#fff;color:#26394e;padding:7px 11px;cursor:pointer}.pdi01-page button:disabled{opacity:.5;cursor:not-allowed}.pdi01-banner,.pdi01-notice,.pdi01-error{margin:12px 0;padding:9px 12px;border-radius:4px;background:#e9f2fc;color:#234e77}.pdi01-notice{background:#e8f5ed;color:#225b37}.pdi01-error{background:#fff0ee;color:#982c22}.pdi01-tabs{display:flex;gap:6px;margin:12px 0}.pdi01-tabs button.active{background:#1769aa;color:white;border-color:#1769aa}.pdi01-query{display:grid;grid-template-columns:repeat(3,minmax(190px,1fr)) auto;gap:9px;padding:12px;background:#fff;border:1px solid #d5dce5;border-radius:6px}.pdi01-query label{display:grid;grid-template-columns:auto 1fr;align-items:center;gap:5px 7px;color:#516175;font-size:12px}.pdi01-query input:not([type=checkbox]),.pdi01-query select{grid-column:1/-1;height:32px;min-width:0;padding:5px 8px;border:1px solid #bac5d2;border-radius:4px}.pdi01-layout{display:grid;grid-template-columns:190px minmax(0,1fr) 140px;gap:13px;margin-top:13px;align-items:start}.pdi01-tree,.pdi01-grid-block,.pdi01-actions,.pdi01-history{padding:12px;background:#fff;border:1px solid #d5dce5;border-radius:6px}.pdi01-tree h2,.pdi01-grid-block h2,.pdi01-history h2{margin:0;font-size:15px}.pdi01-tree button{display:flex;flex-direction:column;align-items:flex-start;width:100%;margin-top:7px;text-align:left}.pdi01-tree button.active{border-color:#2674b6;background:#edf5ff}.pdi01-tree button strong{font-weight:500;color:#65768a}.pdi01-actions{display:grid;gap:8px}.pdi01-primary{background:#1769aa!important;border-color:#1769aa!important;color:#fff!important}.pdi01-danger{color:#a12d27!important}.pdi01-table-wrap{overflow:auto;margin-top:9px;border:1px solid #d9e0e8;border-radius:4px;max-height:47vh}.pdi01-table-wrap table{width:100%;border-collapse:collapse;white-space:nowrap}.pdi01-table-wrap th,.pdi01-table-wrap td{padding:7px 9px;border-bottom:1px solid #e6eaf0;text-align:left}.pdi01-table-wrap th{position:sticky;top:0;background:#f1f4f8;color:#4c5c6f}.pdi01-table-wrap tbody tr{cursor:pointer}.pdi01-table-wrap tbody tr:hover,.pdi01-table-wrap tbody tr.selected,.pdi01-table-wrap tbody tr.checked{background:#eaf3ff}.pdi01-empty{text-align:center;color:#7b8998;padding:15px}.pdi01-accessories{margin-top:16px;padding-top:12px;border-top:1px solid #dbe1e8}.pdi01-accessories h3{margin:0;font-size:15px}.pdi01-inline-actions{display:flex;gap:6px;flex-wrap:wrap}.pdi01-child-table{max-height:30vh}.pdi01-history{margin-top:12px}.pdi01-history-sub{margin-top:18px}.pdi01-backdrop{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:18px;background:#1d2a3c77}.pdi01-form-backdrop{z-index:1010}.pdi01-dialog{width:min(720px,96vw);max-height:90vh;overflow:auto;padding:18px;background:#fff;border-radius:8px;box-shadow:0 15px 55px #16263a55}.pdi01-dialog header h2{margin:0;font-size:18px}.pdi01-dialog header button{font-size:20px;padding:2px 9px}.pdi01-fields{display:grid;grid-template-columns:1fr 1fr;gap:11px}.pdi01-fields label{display:grid;gap:5px;color:#526277;font-size:12px}.pdi01-fields input,.pdi01-fields select{height:33px;padding:5px 8px;border:1px solid #bac5d2;border-radius:4px}.pdi01-dialog h3{font-size:14px}.pdi01-options{display:grid;grid-template-columns:1fr 1fr;gap:6px;max-height:230px;overflow:auto;padding:10px;border:1px solid #dce2e9;border-radius:5px}.pdi01-options label{display:flex;align-items:center;gap:8px;padding:5px}.pdi01-checkline{display:flex;gap:8px;align-items:center;margin:13px 0}.pdi01-dialog footer{justify-content:flex-end;margin-top:14px}.pdi01-accessory-toolbar{margin:12px 0}@media(max-width:1000px){.pdi01-query{grid-template-columns:1fr 1fr}.pdi01-layout{grid-template-columns:160px minmax(0,1fr)}.pdi01-actions{grid-column:1/-1;grid-template-columns:repeat(4,1fr)}}@media(max-width:650px){.pdi01-page{padding:12px}.pdi01-query{grid-template-columns:1fr}.pdi01-layout{grid-template-columns:1fr}.pdi01-tree{display:grid;grid-template-columns:1fr 1fr}.pdi01-tree h2{grid-column:1/-1}.pdi01-actions{grid-template-columns:1fr 1fr}.pdi01-fields,.pdi01-options{grid-template-columns:1fr}}
</style>

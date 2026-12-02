<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type Detail = { itemNo: number; sourceType: string; length: number; searchStart: number; getData: number; userDefine: string; functionName: string; decimalType: number; padLeft: boolean; description: string }
type Rule = { serialType: string; serialTypeNo: string; enabled: boolean; description: string; creator: string; createDate: string; reviser: string; reviseDate: string; dataStamp: number; details: Detail[] }
type RuleForm = { serialType: string; serialTypeNo: string; enabled: boolean; description: string; details: Detail[] }
type Config = { serialType: string; mode: number; typeNo: string }

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUser = computed(() => props.currentUserNo?.trim() || 'DEV01')
const categories = [
  { key: 'MONO', label: 'MONO' }, { key: 'QCSERIAL', label: 'QCSerial' }, { key: 'LOTNO', label: 'LOTNO' }, { key: 'COMPONENTNO', label: 'COMPONENTNO' }, { key: 'ERFNO', label: 'ERFNO' },
  { key: 'MATERIALINNO', label: 'MATERIALINNO' }, { key: 'MATERIALOUTNO', label: 'MATERIALOUTNO' }, { key: 'MATERIALADJUSTNO', label: 'MATERIALADJUSTNO' }, { key: 'PREORDERNO', label: 'PREORDERNO' }, { key: 'MATERIALRETURNNO', label: 'MATERIALRETURNNO' },
  { key: 'INCOMINGQCFORMNO', label: 'INCOMINGQCFORMNO' }, { key: 'INCOMINGQCFORMCOMPONENT', label: 'INCOMINGQCFORMCOMPONENT' }, { key: 'FQCFORMNO', label: 'FQCFORMNO' }, { key: 'IPQCFORMNO', label: 'IPQCFORMNO' }, { key: 'OQCFORMNO', label: 'OQCFORMNO' },
  { key: 'SEMIINNO', label: 'SEMIINNO' }, { key: 'SEMIOUTNO', label: 'SEMIOUTNO' }, { key: 'FGDINNO', label: 'FGDINNO' }, { key: 'SCRINNO', label: 'SCRINNO' }, { key: 'ACCESSORYREPAIRNO', label: 'ACCESSORYREPAIRNO' },
  { key: 'ECNNO1', label: 'ECNNO1' }, { key: '8DNO', label: '8DNO' }, { key: 'MATERIALRETURNNOWIP', label: 'MATERIALRETURNNOWIP' }, { key: 'BATCH_ECNNO', label: 'BATCH_ECNNO' }, { key: 'MOCVD_RUNNO', label: 'MOCVD_RUNNO' }, { key: 'INGOTNO', label: 'INGOTNO' },
]
const dateTag = '2026-12-02'
const baseRule = (serialType: string, serialTypeNo: string, enabled: boolean, description: string, details: Detail[], i = 1): Rule => ({ serialType, serialTypeNo, enabled, description, creator: i % 2 ? 'DEV01' : 'DEV02', createDate: `${dateTag} 08:${String(10 + i).padStart(2, '0')}:00`, reviser: i % 2 ? '' : 'DEV03', reviseDate: i % 2 ? '' : `${dateTag} 09:20:00`, dataStamp: i, details })
const makeDetail = (itemNo: number, sourceType: string, length: number, extra: Partial<Detail> = {}): Detail => ({ itemNo, sourceType, length, searchStart: 1, getData: 0, userDefine: '', functionName: '', decimalType: 1, padLeft: true, description: '', ...extra })
const rules = ref<Rule[]>([
  baseRule('LOTNO', 'DEFAULT', true, '標準批號', [makeDetail(1, 'Y2', 2), makeDetail(2, 'M1', 1), makeDetail(3, 'SN', 6)], 1),
  baseRule('LOTNO', 'BY_PRODUCT', false, '依產品區分批號', [makeDetail(1, 'PC', 2, { getData: 2, searchStart: 1 }), makeDetail(2, 'SN', 5)], 2),
  baseRule('COMPONENTNO', 'DEFAULT', true, '元件序號', [makeDetail(1, 'FC', 2, { getData: 1 }), makeDetail(2, 'SN', 8)], 3),
  baseRule('MONO', 'DEFAULT', true, '工單序號', [makeDetail(1, 'Y2', 2), makeDetail(2, 'SN', 6)], 4),
  baseRule('ERFNO', 'DEFAULT', false, '電子記錄表單序號', [makeDetail(1, 'Y2', 2), makeDetail(2, 'SN', 5)], 5),
  baseRule('QCSerial', 'DEFAULT', true, 'FQC 檢驗序號', [makeDetail(1, 'BU', 2, { getData: 1 }), makeDetail(2, 'M-1-H', 1), makeDetail(3, 'SN', 5)], 6),
  baseRule('FQCFORMNO', 'DEFAULT', true, '出貨檢驗表單序號', [makeDetail(1, 'Y2', 2), makeDetail(2, 'SN', 5)], 7),
  baseRule('ECNNO_A', 'ECNNO_A', true, '工程變更序號', [makeDetail(1, 'Y2', 2), makeDetail(2, 'SN', 4)], 8),
])
const categoryKey = ref('LOTNO')
const selectedKey = ref('LOTNO|DEFAULT')
const notice = ref('DEV 合成資料；只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。')
const filterText = ref('')
const modalOpen = ref(false)
const factoryOpen = ref(false)
const deleteTarget = ref<Rule | null>(null)
const factoryDeleteTarget = ref<{ bu: string; code: string; creator: string; createDate: string } | null>(null)
const sourceSnapshot = ref<Rule | null>(null)
const factoryEditSnapshot = ref<{ bu: string; code: string; creator: string; createDate: string } | null>(null)
const configDirty = ref(false)
const saveError = ref('')
const formMode = ref<'add' | 'edit' | 'copy'>('add')
const form = reactive<RuleForm>(emptyForm())
const detailDraft = reactive<Detail>(makeDetail(1, 'SN', 6))
const selectedDetailIndex = ref(-1)
const serialSample = ref(10021)
const factoryRows = ref([{ bu: 'BU1', code: 'A', creator: 'DEV01', createDate: `${dateTag} 08:30:00` }, { bu: 'BU2', code: 'B', creator: 'DEV02', createDate: `${dateTag} 08:35:00` }])
const factoryDraft = reactive({ bu: '', code: '' })
const factoryEditingBu = ref('')
const functionFixtures = ['DEV_SYNTHETIC_SERIAL_FUNCTION']
const configs = ref<Config[]>([
  { serialType: 'MONO', mode: 1, typeNo: 'DEFAULT' }, { serialType: 'LOTNO', mode: 2, typeNo: 'BY_PRODUCT' }, { serialType: 'ERFNO', mode: 1, typeNo: 'DEFAULT' }, { serialType: 'COMPONENTNO', mode: 3, typeNo: 'DEFAULT' },
])
const seedRules = rules.value.map((row) => cloneRule(row))
const seedFactoryRows = factoryRows.value.map((row) => ({ ...row }))
const seedConfigs = configs.value.map((row) => ({ ...row }))
const mainBlocked = computed(() => modalOpen.value || factoryOpen.value || deleteTarget.value !== null)

watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  modalOpen.value = false; factoryOpen.value = false; deleteTarget.value = null; factoryDeleteTarget.value = null
  rules.value = seedRules.map((row) => cloneRule(row)); factoryRows.value = seedFactoryRows.map((row) => ({ ...row })); configs.value = seedConfigs.map((row) => ({ ...row }))
  categoryKey.value = 'LOTNO'; filterText.value = ''; selectedKey.value = 'LOTNO|DEFAULT'; configDirty.value = false
  sourceSnapshot.value = null; factoryEditSnapshot.value = null; formMode.value = 'add'; Object.assign(form, emptyForm()); resetDetailDraft()
  Object.assign(factoryDraft, { bu: '', code: '' }); factoryEditingBu.value = ''; serialSample.value = 10021; saveError.value = ''
  notice.value = 'DEV 合成資料；只在瀏覽器記憶體模擬，不呼叫 Service 或資料庫。'
}, { flush: 'sync' })

function emptyForm(): RuleForm { return { serialType: '', serialTypeNo: '', enabled: false, description: '', details: [] } }
const categoryRules = computed(() => {
  const list = categoryKey.value === 'ECNNO1'
    ? rules.value.filter((row) => /^(ECNNO_|TECNNO_|SENNO_)/i.test(row.serialType))
    : categoryKey.value === '8DNO'
      ? rules.value.filter((row) => row.serialType.startsWith('8DNO_'))
      : rules.value.filter((row) => row.serialType.toUpperCase() === categoryKey.value)
  const search = filterText.value.trim().toUpperCase()
  return list.filter((row) => !search || `${row.serialType} ${row.serialTypeNo} ${row.description}`.toUpperCase().includes(search))
})
const selectedRule = computed(() => categoryRules.value.find((row) => `${row.serialType}|${row.serialTypeNo}` === selectedKey.value) ?? null)
watch(categoryRules, (visible) => {
  if (!visible.some((row) => `${row.serialType}|${row.serialTypeNo}` === selectedKey.value)) selectedKey.value = ''
}, { flush: 'sync' })
const isFixedRuleCategory = computed(() => !['MONO', 'LOTNO', 'COMPONENTNO', 'ERFNO', 'QCSERIAL'].includes(categoryKey.value))
const categoryRuleCount = computed(() => categoryKey.value === 'ECNNO1'
  ? rules.value.filter((row) => /^(ECNNO_|TECNNO_|SENNO_)/i.test(row.serialType)).length
  : categoryKey.value === '8DNO'
    ? rules.value.filter((row) => row.serialType.startsWith('8DNO_')).length
    : rules.value.filter((row) => row.serialType.toUpperCase() === categoryKey.value).length)
const canAdd = computed(() => !isFixedRuleCategory.value && !(['MONO', 'ERFNO', 'QCSERIAL'].includes(categoryKey.value) && categoryRuleCount.value > 0))
const canCopy = computed(() => ['LOTNO', 'COMPONENTNO'].includes(categoryKey.value) && !!selectedRule.value)
const canDelete = computed(() => ['MONO', 'ERFNO', 'LOTNO', 'COMPONENTNO'].includes(categoryKey.value) && !!selectedRule.value)
const availableSources = computed(() => {
  if (categoryKey.value === 'MONO') return ['Custom', 'Sequence Number', 'Year-1', 'Year-2', 'Year-4', 'Month-1', 'Month-2', 'Month-3', 'Day-1', 'Day-2', 'Week', 'Product No', 'Product Code', 'Product Type Code', 'Function']
  if (categoryKey.value === 'QCSERIAL') return ['BU', 'Custom', 'Sequence Number', 'Year-1', 'Year-2', 'Year-4', 'Month-1', 'Month-1-hex', 'Month-2', 'Month-3', 'Day-1', 'Day-2', 'Week', 'MO No', 'Fab Code', 'MO Type Code', 'Product No', 'Product Code', 'Product Type Code', 'Function']
  return ['Custom', 'Sequence Number', 'Year-1', 'Year-2', 'Year-4', 'Month-1', 'Month-2', 'Month-3', 'Day-1', 'Day-2', 'Week', 'MO No', 'Fab Code', 'MO Type Code', 'Product No', 'Product Code', 'Product Type Code', 'Function']
})
function sourceName(value: string): string {
  const names: Record<string, string> = { Y1: 'Year-1', Y2: 'Year-2', Y4: 'Year-4', M1: 'Month-1', 'M-1-H': 'Month-1-hex', M2: 'Month-2', M3: 'Month-3', D1: 'Day-1', D2: 'Day-2', W2: 'Week', SN: 'Sequence Number', UD: 'Custom', FC: 'Fab Code', PN: 'Product No', PC: 'Product Code', PTC: 'Product Type Code', MTC: 'MO Type Code', MO: 'MO No', EQP: 'EQP No', FUN: 'Function' }
  return names[value] ?? value
}
const normalizedDetailSource = computed(() => sourceName(detailDraft.sourceType))
const detailSourceOptions = computed(() => {
  const selected = detailDraft.sourceType
  return selected && !availableSources.value.includes(selected) ? [selected, ...availableSources.value] : availableSources.value
})
const samplePreview = computed(() => [...form.details].sort((a, b) => a.itemNo - b.itemNo).map((detail) => previewPart(detail)).join(''))

function chooseCategory(key: string): void {
  if (!usesDevelopmentPreview.value || mainBlocked.value) return
  categoryKey.value = key
  const first = categoryRules.value[0]
  selectedKey.value = first ? `${first.serialType}|${first.serialTypeNo}` : ''
  notice.value = `切換至 ${key} 序號規則。`
}
function chooseRule(row: Rule): void { if (!usesDevelopmentPreview.value || mainBlocked.value) return; selectedKey.value = `${row.serialType}|${row.serialTypeNo}` }
function openRule(mode: 'add' | 'edit' | 'copy'): void {
  if (!usesDevelopmentPreview.value || mainBlocked.value) return
  const source = mode === 'add' ? null : selectedRule.value
  if (mode !== 'add' && !source) return
  if (mode === 'add' && !canAdd.value || mode === 'copy' && !canCopy.value) return
  sourceSnapshot.value = source ? cloneRule(source) : null
  formMode.value = mode
  saveError.value = ''
  form.serialType = source?.serialType ?? (categoryKey.value === 'QCSERIAL' ? 'QCSerial' : categoryKey.value === 'ECNNO1' ? 'ECNNO_' : categoryKey.value === '8DNO' ? '8DNO_' : categoryKey.value)
  form.serialTypeNo = mode === 'copy' ? `${source?.serialTypeNo ?? ''}_COPY` : source?.serialTypeNo ?? ''
  form.enabled = source?.enabled ?? false
  form.description = source?.description ?? ''
  form.details = mode === 'add' ? [] : cloneDetails(source?.details ?? [])
  selectedDetailIndex.value = -1
  resetDetailDraft()
  modalOpen.value = true
}
function cloneDetails(source: Detail[]): Detail[] { return source.map((detail) => ({ ...detail })) }
function cloneRule(row: Rule): Rule { return { ...row, details: cloneDetails(row.details) } }
function resetDetailDraft(): void { Object.assign(detailDraft, makeDetail(form.details.length + 1, 'SN', 6)); selectedDetailIndex.value = -1 }
function editDetail(index: number): void { Object.assign(detailDraft, form.details[index]); selectedDetailIndex.value = index }
function saveDetail(): void {
  const type = normalizedDetailSource.value
  if (!type) { saveError.value = '請選擇資料來源。'; return }
  const yearSources = ['Year-1', 'Year-2', 'Year-4', 'Y1', 'Y2', 'Y4']
  const monthSources = ['Month-1', 'Month-1-hex', 'Month-2', 'Month-3', 'M1', 'M-1-H', 'M2', 'M3']
  const blockedSymbols = ['~', '`', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '_', '+', '=', '{', '}', '[', ']', '|', '\\', ':', ';', '"', "'", '<', '>', ',', '?', '/', 'enter']
  if (yearSources.includes(type) && form.details.some((item, index) => index !== selectedDetailIndex.value && yearSources.includes(item.sourceType))) { saveError.value = '年份來源只能設定一項。'; return }
  if (monthSources.includes(type) && form.details.some((item, index) => index !== selectedDetailIndex.value && monthSources.includes(item.sourceType))) { saveError.value = '月份來源只能設定一項。'; return }
  if (['Sequence Number', 'SN'].includes(type) && form.details.some((item, index) => index !== selectedDetailIndex.value && ['Sequence Number', 'SN'].includes(item.sourceType))) { saveError.value = '流水號只能設定一項。'; return }
  if (type === 'Sequence Number' && (!Number.isInteger(detailDraft.length) || detailDraft.length < 1 || detailDraft.length > 99)) { saveError.value = '流水號長度須為 1–99 的整數。'; return }
  if (type === 'Custom' && (!detailDraft.userDefine.trim() || blockedSymbols.some((symbol) => detailDraft.userDefine.includes(symbol)))) { saveError.value = '自訂文字為必填；不可包含來源程式列出的特殊符號。'; return }
  if (['Fab Code', 'Product No', 'Product Code', 'Product Type Code', 'MO Type Code', 'MO No', 'EQP No', 'Function'].includes(type) && detailDraft.getData !== 1 && (!Number.isInteger(detailDraft.searchStart) || detailDraft.searchStart < 1 || detailDraft.searchStart > 99 || !Number.isInteger(detailDraft.length) || detailDraft.length < 1 || detailDraft.length > 99)) { saveError.value = '擷取資料時，起始位置及長度必須為 1–99 的整數。'; return }
  if (type === 'Function' && !detailDraft.functionName.trim()) { saveError.value = 'Function 名稱為必填。'; return }
  const value = { ...detailDraft, itemNo: selectedDetailIndex.value < 0 ? form.details.length + 1 : form.details[selectedDetailIndex.value].itemNo }
  if (selectedDetailIndex.value < 0) form.details.push(value)
  else form.details.splice(selectedDetailIndex.value, 1, value)
  form.details.sort((a, b) => a.itemNo - b.itemNo)
  saveError.value = ''
  resetDetailDraft()
}
function removeDetail(index: number): void {
  form.details.splice(index, 1)
  form.details.forEach((detail, itemIndex) => { detail.itemNo = itemIndex + 1 })
  resetDetailDraft()
}
function moveDetail(index: number, delta: number): void {
  const next = index + delta
  if (next < 0 || next >= form.details.length) return
  const [item] = form.details.splice(index, 1)
  form.details.splice(next, 0, item)
  if (selectedDetailIndex.value === index) selectedDetailIndex.value = next
  else if (selectedDetailIndex.value === next) selectedDetailIndex.value = index
  form.details.forEach((detail, itemIndex) => { detail.itemNo = itemIndex + 1 })
}
function saveRule(): void {
  if (!usesDevelopmentPreview.value || !modalOpen.value || factoryOpen.value || deleteTarget.value) return
  const source = selectedRule.value
  if (formMode.value !== 'add' && (!source || !sourceSnapshot.value || JSON.stringify(source) !== JSON.stringify(sourceSnapshot.value))) {
    modalOpen.value = false; notice.value = '來源規則或選取已變更，請重新選取。'; return
  }
  if (formMode.value === 'edit' && (form.serialType !== source?.serialType || form.serialTypeNo !== source?.serialTypeNo)) { saveError.value = '修改時不可變更原始規則鍵。'; return }
  const serialType = form.serialType.trim().toUpperCase()
  const serialTypeNo = form.serialTypeNo.trim().toUpperCase()
  if (!serialTypeNo) { saveError.value = '序號規則編號為必填。'; return }
  if (rules.value.some((row) => row.serialType.toUpperCase() === serialType && row.serialTypeNo.toUpperCase() === serialTypeNo && !(formMode.value === 'edit' && row === source))) { saveError.value = '同一序號類型下，規則編號不可重複。'; return }
  if (!form.details.length) { saveError.value = '至少新增一個序號內容項目。'; return }
  if (form.enabled && !form.details.some((item) => ['Sequence Number', 'SN'].includes(item.sourceType))) { saveError.value = '啟用規則必須包含流水號。'; return }
  if (form.details.length === 1 && ['Sequence Number', 'SN'].includes(form.details[0].sourceType)) { saveError.value = '序號內容不可只有流水號。'; return }
  const previous = formMode.value === 'edit' ? source : null
  const saved: Rule = { serialType: previous?.serialType ?? serialType, serialTypeNo: previous?.serialTypeNo ?? serialTypeNo, enabled: form.enabled, description: form.description.trim(), creator: previous?.creator ?? currentUser.value, createDate: previous?.createDate ?? `${dateTag} 10:00:00`, reviser: previous ? currentUser.value : '', reviseDate: previous ? `${dateTag} 10:05:00` : '', dataStamp: previous ? previous.dataStamp + 1 : 0, details: cloneDetails(form.details) }
  if (previous) rules.value.splice(rules.value.indexOf(previous), 1, saved)
  else rules.value.push(saved)
  selectedKey.value = categoryRules.value.some((row) => row.serialType === saved.serialType && row.serialTypeNo === saved.serialTypeNo) ? `${saved.serialType}|${saved.serialTypeNo}` : ''
  modalOpen.value = false
  notice.value = 'DEV 假資料已保存。舊程式分別呼叫主檔與明細 Service，失敗可能留下部分更新；本頁只模擬完成狀態。'
}
function requestDelete(): void {
  if (!usesDevelopmentPreview.value || mainBlocked.value || !selectedRule.value || !canDelete.value) return
  deleteTarget.value = cloneRule(selectedRule.value)
}
function deleteSelected(): void {
  if (!usesDevelopmentPreview.value || modalOpen.value || factoryOpen.value || !deleteTarget.value) return
  if (!selectedRule.value || JSON.stringify(selectedRule.value) !== JSON.stringify(deleteTarget.value) || !canDelete.value) {
    deleteTarget.value = null; notice.value = '選取或規則資料已變更，請重新確認。'; return
  }
  const key = `${deleteTarget.value.serialType}|${deleteTarget.value.serialTypeNo}`
  deleteTarget.value = null
  rules.value = rules.value.filter((row) => `${row.serialType}|${row.serialTypeNo}` !== key)
  selectedKey.value = categoryRules.value[0] ? `${categoryRules.value[0].serialType}|${categoryRules.value[0].serialTypeNo}` : ''
  notice.value = 'DEV 假資料已刪除。舊程式逐筆刪除明細及主檔，不跨列回復。'
}
function copySelected(): void { openRule('copy') }
function updateConfig(serialType: string, field: 'mode' | 'typeNo', value: string | number): void {
  if (!usesDevelopmentPreview.value || mainBlocked.value) return
  const item = configs.value.find((entry) => entry.serialType === serialType)
  if (!item) return
  if (field === 'mode') item.mode = Number(value)
  else item.typeNo = String(value).trim()
  configDirty.value = true
}
function saveConfig(): void { if (!usesDevelopmentPreview.value || mainBlocked.value) return; configDirty.value = false; notice.value = '四類序號設定以 DEV 假資料保存；WinForms 逐類呼叫 EditSerialConfig，非單一交易。' }
function previewPart(detail: Detail): string {
  const codes: Record<string, string> = { 'Year-1': 'Y1', 'Year-2': 'Y2', 'Year-4': 'Y4', 'Month-1': 'M1', 'Month-1-hex': 'M-1-H', 'Month-2': 'M2', 'Month-3': 'M3', 'Day-1': 'D1', 'Day-2': 'D2', Week: 'W2', 'Sequence Number': 'SN', Custom: 'UD', 'Fab Code': 'FC', 'Product No': 'PN', 'Product Code': 'PC', 'Product Type Code': 'PTC', 'MO Type Code': 'MTC', 'MO No': 'MO', 'EQP No': 'EQP', Function: 'FUN' }
  const code = codes[detail.sourceType] ?? detail.sourceType
  const samples: Record<string, string> = { Y1: '6', Y2: '26', Y4: '2026', M1: 'C', 'M-1-H': 'C', M2: '12', M3: 'DEC', D1: 'V', D2: '02', W2: '49', SN: String(serialSample.value).slice(-detail.length).padStart(detail.length, '0'), UD: detail.userDefine, BU: 'BU', FUN: 'F', FC: 'FC', PC: 'PC', PN: 'PN', PTC: 'PTC', MTC: 'MT', MO: 'MO', EQP: 'EQ' }
  const sample = samples[code] ?? code
  return detail.getData === 1 ? sample : sample.slice(0, detail.length).padEnd(detail.length, 'X')
}
function nextSample(): void { if (!usesDevelopmentPreview.value || mainBlocked.value) return; serialSample.value += 1 }
function openFactory(): void { if (!usesDevelopmentPreview.value || mainBlocked.value || categoryKey.value !== 'QCSERIAL') return; factoryOpen.value = true }
function closeFactory(): void {
  if (factoryDeleteTarget.value) return
  factoryOpen.value = false; factoryEditingBu.value = ''; factoryEditSnapshot.value = null
  Object.assign(factoryDraft, { bu: '', code: '' })
}
function editFactory(row: { bu: string; code: string; creator: string; createDate: string }): void { if (!usesDevelopmentPreview.value || !factoryOpen.value || factoryDeleteTarget.value) return; factoryEditSnapshot.value = { ...row }; factoryEditingBu.value = row.bu; factoryDraft.bu = row.bu; factoryDraft.code = row.code }
function addFactory(): void {
  if (!usesDevelopmentPreview.value || !factoryOpen.value || factoryDeleteTarget.value) return
  const bu = factoryDraft.bu.trim().toUpperCase(); const code = factoryDraft.code.trim().toUpperCase()
  if (!bu || !code) { notice.value = 'BU 與 Code 都是必填。'; return }
  const editing = !!factoryEditingBu.value
  if (editing) {
    const row = factoryRows.value.find((item) => item.bu === factoryEditingBu.value)
    if (!row || !factoryEditSnapshot.value || factoryDraft.bu !== row.bu || JSON.stringify(row) !== JSON.stringify(factoryEditSnapshot.value)) { notice.value = '廠別資料已變更，請重新選取。'; factoryEditingBu.value = ''; factoryEditSnapshot.value = null; return }
    row.code = code; row.creator = currentUser.value; row.createDate = `${dateTag} 10:10:00`
    factoryEditingBu.value = ''
  } else {
    if (factoryRows.value.some((row) => row.bu === bu)) { notice.value = 'BU 不可重複。'; return }
    factoryRows.value.push({ bu, code, creator: currentUser.value, createDate: `${dateTag} 10:10:00` })
  }
  factoryEditSnapshot.value = null; factoryDraft.bu = ''; factoryDraft.code = ''; notice.value = editing ? 'THEIL 廠別 Code 已在 DEV 記憶體更新。' : 'THEIL 廠別對照已在 DEV 記憶體新增。'
}
function requestFactoryDelete(row: { bu: string; code: string; creator: string; createDate: string }): void { if (!usesDevelopmentPreview.value || !factoryOpen.value || factoryDeleteTarget.value) return; factoryDeleteTarget.value = { ...row } }
function deleteFactory(): void {
  if (!usesDevelopmentPreview.value || !factoryOpen.value || !factoryDeleteTarget.value) return
  const snapshot = factoryDeleteTarget.value; const row = factoryRows.value.find((item) => item.bu === snapshot.bu)
  factoryDeleteTarget.value = null
  if (!row || JSON.stringify(row) !== JSON.stringify(snapshot)) { notice.value = '廠別資料已變更，請重新確認。'; return }
  factoryRows.value = factoryRows.value.filter((item) => item.bu !== snapshot.bu)
  if (factoryEditingBu.value === snapshot.bu) { factoryEditingBu.value = ''; factoryEditSnapshot.value = null; Object.assign(factoryDraft, { bu: '', code: '' }) }
  notice.value = 'THEIL 廠別對照已在 DEV 記憶體刪除。'
}
</script>

<template>
  <main v-if="usesDevelopmentPreview" class="serial-page">
    <div :inert="mainBlocked">
    <header class="page-head"><div><p class="eyebrow">SYS · SS309 · ENGINEERING SETUP</p><h1>序號規則設定</h1><p>設定各序號類型的組成項目、啟用規則與預設模式。</p></div><button class="quiet" @click="emit('close')">關閉</button></header>
    <div class="dev-note">DEV 假資料預覽 · {{ notice }}</div>
    <nav class="category-tabs" aria-label="序號類型">
      <button v-for="category in categories" :key="category.key" :class="{ active: categoryKey === category.key }" @click="chooseCategory(category.key)">{{ category.label }}</button>
    </nav>
    <section class="toolbar"><label>快速篩選 <input v-model="filterText" placeholder="序號類型 / 規則編號 / 說明" /></label><div class="actions"><button :disabled="!canAdd" @click="openRule('add')">新增</button><button :disabled="!selectedRule" @click="openRule('edit')">編輯</button><button :disabled="!canCopy" @click="copySelected">複製</button><button class="danger" :disabled="!canDelete" @click="requestDelete">刪除</button><button v-if="categoryKey === 'QCSERIAL'" @click="openFactory">廠別清單</button></div></section>
    <section class="layout-grid">
      <div class="panel rules-panel"><div class="panel-title"><div><h2>序號規則</h2><small>{{ categoryRules.length }} 筆 · 按規則編號選取</small></div></div><div class="table-wrap"><table><thead><tr><th>類型</th><th>規則編號</th><th>啟用</th><th>說明</th><th>建立者 / 日期</th></tr></thead><tbody><tr v-for="row in categoryRules" :key="row.serialType + row.serialTypeNo" :class="{ selected: selectedKey === `${row.serialType}|${row.serialTypeNo}` }" @click="chooseRule(row)"><td>{{ row.serialType }}</td><td class="mono">{{ row.serialTypeNo }}</td><td><span :class="['state', row.enabled ? 'on' : 'off']">{{ row.enabled ? '啟用' : '停用' }}</span></td><td>{{ row.description || '—' }}</td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td></tr><tr v-if="!categoryRules.length"><td colspan="5" class="empty">此類型目前沒有 DEV 規則。</td></tr></tbody></table></div></div>
      <div class="panel details-panel"><div class="panel-title"><div><h2>序號內容明細</h2><small>{{ selectedRule ? `${selectedRule.serialType} / ${selectedRule.serialTypeNo}` : '請先選取規則' }}</small></div><button class="quiet" :disabled="!selectedRule" @click="nextSample">取下一個樣本</button></div><div v-if="selectedRule" class="sample"><span>組合樣本</span><strong>{{ selectedRule.details.map(previewPart).join('') }}</strong></div><div class="table-wrap"><table><thead><tr><th>順序</th><th>來源</th><th>長度</th><th>起始</th><th>來源設定</th><th>說明</th></tr></thead><tbody><tr v-for="detail in selectedRule?.details ?? []" :key="detail.itemNo"><td>{{ detail.itemNo }}</td><td>{{ detail.sourceType }}</td><td>{{ detail.length }}</td><td>{{ detail.searchStart }}</td><td>{{ detail.userDefine || detail.functionName || (detail.getData === 1 ? '完整來源' : '截取') }}</td><td>{{ detail.description || '—' }}</td></tr><tr v-if="!selectedRule"><td colspan="6" class="empty">選取左側規則查看組成順序。</td></tr></tbody></table></div></div>
    </section>
    <section class="panel config-panel"><div class="panel-title"><div><h2>進階序號設定</h2><small>WinForms 對 MONO、LOTNO、ERFNO、COMPONENTNO 分別保存預設規則與模式</small></div><button :disabled="!configDirty" @click="saveConfig">套用進階設定</button></div><div class="config-grid"><div v-for="config in configs" :key="config.serialType" class="config-card"><strong>{{ config.serialType }}</strong><label>模式<select :value="config.mode" @change="updateConfig(config.serialType, 'mode', ($event.target as HTMLSelectElement).value)"><option :value="0">停用 (0)</option><option :value="1">標準 (1)</option><option v-if="config.serialType === 'LOTNO' || config.serialType === 'COMPONENTNO'" :value="2">依產品 (2)</option><option v-if="config.serialType === 'LOTNO' || config.serialType === 'COMPONENTNO'" :value="3">依 PS (3)</option><option v-if="config.serialType === 'LOTNO'" :value="4">依 MO (4)</option></select></label><label>預設規則編號<input :value="config.typeNo" @input="updateConfig(config.serialType, 'typeNo', ($event.target as HTMLInputElement).value)" /></label></div></div></section>
    <footer class="source-foot">來源：THEIL Customer Production SS_SerialRuleConfig_THEIL_BU1 Form／Def、wsSYS、clsSYSEng／clsBasis_UPD，以及 THEIL wsSPC／clsSPC。此 DEV 頁不連 API、Oracle 或 PostgreSQL。</footer>
    </div>

    <div v-if="modalOpen" class="overlay" @click.self="modalOpen = false"><section class="dialog rule-dialog" role="dialog" aria-modal="true" aria-label="序號規則編輯"><header><div><p class="eyebrow">{{ formMode === 'add' ? 'NEW RULE' : formMode === 'edit' ? 'EDIT RULE' : 'COPY RULE' }}</p><h2>{{ formMode === 'add' ? '新增序號規則' : formMode === 'edit' ? '編輯序號規則' : '複製序號規則' }}</h2></div><button class="quiet" @click="modalOpen = false">✕</button></header><div class="form-grid"><label>SerialType<input v-model="form.serialType" :readonly="formMode === 'edit' || !['ECNNO1', '8DNO'].includes(categoryKey)" /></label><label>SerialTypeNo<input v-model="form.serialTypeNo" maxlength="50" :readonly="formMode === 'edit'" /></label><label>規則狀態<select v-model="form.enabled"><option :value="false">停用</option><option :value="true">啟用</option></select></label><label>說明<input v-model="form.description" maxlength="255" /></label></div><div class="detail-editor"><div class="panel-title"><div><h3>規則項目（依 ItemNo 組合）</h3><small>啟用規則必須含一個 Sequence Number，且不能只由流水號構成。</small></div></div><div class="table-wrap"><table><thead><tr><th>順序</th><th>來源</th><th>長度</th><th>起始</th><th>自訂 / Function</th><th>操作</th></tr></thead><tbody><tr v-for="(detail, index) in form.details" :key="detail.itemNo"><td>{{ detail.itemNo }}</td><td>{{ detail.sourceType }}</td><td>{{ detail.length }}</td><td>{{ detail.searchStart }}</td><td>{{ detail.userDefine || detail.functionName || '—' }}</td><td><button class="link" @click="editDetail(index)">載入</button><button class="link" @click="moveDetail(index, -1)">↑</button><button class="link" @click="moveDetail(index, 1)">↓</button><button class="link danger-text" @click="removeDetail(index)">移除</button></td></tr><tr v-if="!form.details.length"><td colspan="6" class="empty">尚未新增項目</td></tr></tbody></table></div><div class="detail-form"><label>資料來源<select v-model="detailDraft.sourceType"><option value="">選擇來源</option><option v-for="source in detailSourceOptions" :key="source" :value="source">{{ sourceName(source) === source ? source : sourceName(source) + ' (' + source + ')' }}</option></select></label><label>長度<input v-model.number="detailDraft.length" type="number" min="1" max="99" /></label><label>起始位置<input v-model.number="detailDraft.searchStart" type="number" min="1" max="99" /></label><label>資料擷取<select v-model.number="detailDraft.getData"><option :value="0">部分 / 依長度</option><option :value="1">完整來源</option><option v-if="['Fab Code','Product No','Product Code','Product Type Code','MO Type Code','MO No','EQP No'].includes(normalizedDetailSource)" :value="2">右側部分</option></select></label><label v-if="normalizedDetailSource === 'Custom'">自訂文字<input v-model="detailDraft.userDefine" maxlength="50" /></label><label v-if="normalizedDetailSource === 'Function'">Function 名稱<input v-model="detailDraft.functionName" placeholder="由 LoadSerialNoFunctionName 提供" /></label><label v-if="normalizedDetailSource === 'Sequence Number'">進位<select v-model.number="detailDraft.decimalType" disabled><option :value="1">十進位</option><option :value="2">十六進位</option><option :value="3">36 進位</option><option :value="4">34 進位</option></select></label><label v-if="normalizedDetailSource === 'Sequence Number'" class="check-label"><input v-model="detailDraft.padLeft" type="checkbox" /> 流水號左側補零</label><button class="add-detail" @click="saveDetail">{{ selectedDetailIndex < 0 ? '加入項目' : '更新項目' }}</button></div><div class="sample"><span>目前預覽</span><strong>{{ samplePreview || '—' }}</strong></div></div><p v-if="saveError" class="error">{{ saveError }}</p><footer class="dialog-actions"><button class="quiet" @click="modalOpen = false">取消</button><button @click="saveRule">確認保存</button></footer></section></div>
    <div v-if="factoryOpen" class="overlay" @click.self="closeFactory"><section class="dialog factory-dialog" role="dialog" aria-modal="true" aria-label="廠別清單" :inert="factoryDeleteTarget !== null"><header><div><p class="eyebrow">THEIL · QCSERIAL</p><h2>廠別清單</h2><p>來源為 XX_TBLSPCBULIST_THEIL；此表的原生 DDL 尚未取得。</p></div><button class="quiet" @click="closeFactory">✕</button></header><div class="detail-form"><label>BU<input v-model="factoryDraft.bu" maxlength="50" :readonly="!!factoryEditingBu" /></label><label>Code<input v-model="factoryDraft.code" maxlength="50" /></label><button @click="addFactory">{{ factoryEditingBu ? '更新' : '新增' }}</button><button class="quiet" @click="factoryEditingBu = ''; factoryEditSnapshot = null; factoryDraft.bu = ''; factoryDraft.code = ''">清除</button></div><div class="table-wrap"><table><thead><tr><th>BU</th><th>Code</th><th>建立者 / 日期</th><th></th></tr></thead><tbody><tr v-for="row in factoryRows" :key="row.bu"><td>{{ row.bu }}</td><td>{{ row.code }}</td><td>{{ row.creator }}<small>{{ row.createDate }}</small></td><td><button class="link" @click="editFactory(row)">編輯</button><button class="link danger-text" @click="requestFactoryDelete(row)">刪除</button></td></tr></tbody></table></div><footer class="dialog-actions"><button class="quiet" @click="closeFactory">關閉</button></footer></section></div>
    <div v-if="deleteTarget" class="overlay"><section class="dialog factory-dialog" role="dialog" aria-modal="true" aria-label="確認刪除序號規則"><header><h2>確認刪除序號規則</h2></header><p>{{ deleteTarget.serialType }} / {{ deleteTarget.serialTypeNo }}</p><footer class="dialog-actions"><button class="quiet" @click="deleteTarget = null">取消</button><button @click="deleteSelected">確認刪除</button></footer></section></div>
    <div v-if="factoryOpen && factoryDeleteTarget" class="overlay"><section class="dialog factory-dialog" role="dialog" aria-modal="true" aria-label="確認刪除廠別"><header><h2>確認刪除廠別</h2></header><p>{{ factoryDeleteTarget.bu }} / {{ factoryDeleteTarget.code }}</p><footer class="dialog-actions"><button class="quiet" @click="factoryDeleteTarget = null">取消</button><button @click="deleteFactory">確認刪除</button></footer></section></div>
  </main>
  <main v-else class="preview-off">此模組只提供 DEV 假資料預覽。</main>
</template>

<style scoped>
.serial-page{height:100%;overflow:auto;padding:22px 26px 26px;background:#f4f7fb;color:#17243a;font:14px/1.45 "Segoe UI",Arial,sans-serif}.page-head,.panel-title,.toolbar,.actions,.dialog header,.dialog-actions{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-head{margin-bottom:14px}.page-head h1{margin:2px 0;font-size:26px}.page-head p{margin:3px 0;color:#64748b}.eyebrow{margin:0;color:#587399;font-size:11px;font-weight:700;letter-spacing:.11em}.dev-note{padding:10px 12px;border:1px solid #c9d9eb;border-radius:8px;background:#edf5ff;color:#31557b}.category-tabs{display:flex;gap:6px;overflow:auto;padding:12px 0}.category-tabs button{white-space:nowrap;border:1px solid #d5deea;background:#fff;color:#465b75;padding:7px 10px;border-radius:7px}.category-tabs button.active{background:#225d9b;color:#fff;border-color:#225d9b}.toolbar{margin:4px 0 12px}.toolbar label,.config-card label,.form-grid label,.detail-form label{display:flex;flex-direction:column;gap:5px;color:#55677d;font-size:12px}.toolbar input{width:min(420px,60vw)}input,select{border:1px solid #ccd6e2;border-radius:6px;padding:8px;background:#fff;color:#1d2d43;font:inherit}.actions button,button{border:1px solid #c7d2df;border-radius:6px;background:#fff;color:#24415e;padding:8px 12px;cursor:pointer;font:inherit}.actions button:hover,button:hover:not(:disabled){border-color:#7e9bb9;background:#f5f9fd}.actions .danger{color:#a32e31}.actions button:disabled,button:disabled{opacity:.45;cursor:not-allowed}.layout-grid{display:grid;grid-template-columns:minmax(390px,1fr) minmax(420px,1.2fr);gap:14px}.panel{border:1px solid #d9e1eb;border-radius:9px;background:#fff;box-shadow:0 2px 8px #21354a0a}.panel-title{padding:13px 14px;border-bottom:1px solid #edf0f4}.panel-title h2,.panel-title h3{margin:0;font-size:16px}.panel-title small,.table-wrap small{display:block;color:#718096;font-size:11px}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:12px}th{text-align:left;background:#f7f9fc;color:#68798e;font-weight:600}td,th{padding:9px 10px;border-bottom:1px solid #edf0f4}tbody tr{cursor:pointer}tbody tr.selected{background:#eaf3ff}tbody tr:hover{background:#f5f9fe}.mono{font-family:Consolas,monospace}.state{padding:3px 7px;border-radius:20px;font-size:10px}.state.on{color:#1d6d49;background:#e6f5ed}.state.off{color:#6b7280;background:#eef0f3}.empty{text-align:center;color:#8996a5;padding:24px}.sample{display:flex;align-items:center;gap:12px;margin:12px 14px;padding:10px 12px;border-radius:7px;background:#f3f7fb;color:#5f7085}.sample strong{color:#1f4e7c;font:600 16px Consolas,monospace;word-break:break-all}.config-panel{margin-top:14px}.config-grid{display:grid;grid-template-columns:repeat(4,minmax(180px,1fr));gap:10px;padding:13px}.config-card{display:grid;gap:9px;padding:12px;border:1px solid #e0e6ee;border-radius:7px}.config-card strong{color:#274d75}.source-foot{padding-top:12px;color:#8290a1;font-size:11px}.overlay{position:fixed;inset:0;z-index:1000;display:grid;place-items:center;padding:22px;background:#14223788}.dialog{max-height:92vh;overflow:auto;width:min(980px,96vw);padding:20px;border-radius:12px;background:#fff;box-shadow:0 18px 55px #10243d44}.dialog header{align-items:flex-start;margin-bottom:15px}.dialog h2{margin:2px 0;font-size:21px}.dialog header p:not(.eyebrow){margin:4px 0;color:#6b7b8e}.form-grid{display:grid;grid-template-columns:repeat(2,minmax(200px,1fr));gap:12px}.detail-editor{margin-top:18px;border:1px solid #e0e6ee;border-radius:8px;overflow:hidden}.detail-editor .panel-title{padding:10px 12px}.detail-form{display:flex;align-items:end;gap:9px;flex-wrap:wrap;padding:12px}.detail-form label{min-width:112px;flex:1}.detail-form input,.detail-form select{width:100%}.detail-form .check-label{flex-direction:row;align-items:center}.detail-form .check-label input{width:auto}.add-detail{align-self:end}.link{border:0;background:transparent;padding:4px;color:#2d669e}.danger-text{color:#a32e31}.error{margin:10px 0;color:#a32e31}.dialog-actions{justify-content:flex-end;margin-top:16px;padding-top:12px;border-top:1px solid #edf0f4}.factory-dialog{width:min(740px,94vw)}@media(max-width:900px){.layout-grid{grid-template-columns:1fr}.config-grid{grid-template-columns:repeat(2,minmax(160px,1fr))}.toolbar{align-items:flex-start;flex-direction:column}}@media(max-width:560px){.serial-page{padding:14px}.config-grid,.form-grid{grid-template-columns:1fr}.actions{flex-wrap:wrap}}
</style>

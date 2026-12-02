<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type YesNo = 0 | 1
type EditMode = 'add' | 'edit' | 'copy'
type LookupField = 'inventory' | 'vendor' | 'ps' | 'table'
type ChooseWaferRow = {
  functionNo: string
  assingInventoryNo: string
  assingVendorNo: string
  assingTableName: string
  psNo: string
  mustChooseWafer: YesNo
  mustSameCassette: YesNo
  useDoubleUnit: 'Y' | 'N'
  moClass: string
  description: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
  dataStamp: number
}
type EditorForm = {
  functionNo: string
  assingInventoryNo: string
  assingVendorNo: string
  assingTableName: string
  psNo: string
  mustChooseWafer: number | null
  mustSameCassette: number | null
  useDoubleUnit: 'Y' | 'N' | null
  moClass: string
  description: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const isDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const currentUserNo = computed(() => props.currentUserNo.trim() || 'DEV01')
const fixtureDate = '2026-12-03'
const functionOptions = ['B_MO BASIS PKG', 'DEV_FN_123_MOCLASS_A', 'DEV_FN_123_MOCLASS_B']
const menuFunctionRows = [
  { functionNo: 'B_MO BASIS PKG', menuOrder: 10, description: '來源特殊選項：雙單位預設為是' },
  { functionNo: 'DEV_FN_123_MOCLASS_A', menuOrder: 20, description: 'DEV 合成功能項目' },
  { functionNo: 'DEV_FN_123_MOCLASS_B', menuOrder: 30, description: 'DEV 合成功能項目' },
]

function deriveMoClass(functionNo: string): string {
  return functionNo.substring(11, 25)
}

function makeRow(functionNo: string, assingInventoryNo: string, assingVendorNo: string, assingTableName: string, psNo: string, mustChooseWafer: YesNo, mustSameCassette: YesNo, useDoubleUnit: 'Y' | 'N', description: string, dataStamp: number, creator: string, createTime: string, reviser = '', reviseTime = ''): ChooseWaferRow {
  return {
    functionNo, assingInventoryNo, assingVendorNo, assingTableName, psNo,
    mustChooseWafer, mustSameCassette, useDoubleUnit, moClass: deriveMoClass(functionNo), description,
    creator, createDate: fixtureDate + ' ' + createTime, reviser,
    reviseDate: reviser ? fixtureDate + ' ' + reviseTime : '', dataStamp,
  }
}

function makeSeed(): ChooseWaferRow[] { return [
  makeRow('B_MO BASIS PKG', 'DEV_RAW_001,DEV_SEMI_002', 'DEV_VENDOR_A', 'DEV_TEST_SUMMARY_COW,DEV_TEST_SUMMARY_EPI', 'DEV_PS_COW', 1, 1, 'Y', 'DEV 合成資料：封裝工單挑片來源', 3, 'DEV02', '08:10:00', 'DEV01', '09:02:00'),
  makeRow('DEV_FN_123_MOCLASS_A', 'DEV_RAW_004', '', 'DEV_TEST_SUMMARY_CP', 'DEV_PS_CP', 1, 0, 'N', 'DEV 合成資料：晶圓測試來源', 1, 'DEV03', '08:35:00'),
  makeRow('DEV_FN_123_MOCLASS_B', 'DEV_SEMI_008', 'DEV_VENDOR_B', 'DEV_TEST_SUMMARY_FT', 'DEV_PS_FT', 0, 1, 'N', 'DEV 合成資料：成品測試來源', 6, 'DEV04', '09:20:00', 'DEV02', '10:05:00'),
] }
const rows = ref<ChooseWaferRow[]>(makeSeed())

const searchDraft = ref('')
const searchApplied = ref('')
const queryDirty = computed(() => searchDraft.value.trim() !== searchApplied.value)
const selectedKeys = ref<string[]>([])
const activeKey = ref('')
const notice = ref('DEV 假資料；不連資料庫、不執行工單開立或挑片。')
const audit = ref<string[]>(['載入 3 筆合成工單挑片來源設定。'])
const filteredRows = computed(() => rows.value
  .filter((row) => !searchApplied.value || row.functionNo.toUpperCase().includes(searchApplied.value.toUpperCase()))
  .sort((a, b) => a.functionNo.localeCompare(b.functionNo)))
const selectedRows = computed(() => selectedKeys.value.map((key) => rows.value.find((row) => row.functionNo === key)).filter((row): row is ChooseWaferRow => Boolean(row)))
const activeRow = computed(() => rows.value.find((row) => row.functionNo === activeKey.value) ?? null)
const allVisibleSelected = computed(() => filteredRows.value.length > 0 && filteredRows.value.every((row) => selectedKeys.value.includes(row.functionNo)))

const editorOpen = ref(false)
const deleteConfirmOpen = ref(false)
const editMode = ref<EditMode>('add')
const editSnapshot = ref<ChooseWaferRow | null>(null)
const editorError = ref('')
const deleteSnapshot = ref<ChooseWaferRow[]>([])
const form = reactive<EditorForm>({
  functionNo: '', assingInventoryNo: '', assingVendorNo: '', assingTableName: '', psNo: '',
  mustChooseWafer: 1, mustSameCassette: 0, useDoubleUnit: 'N', moClass: '', description: '',
})
const editorTitle = computed(() => ({ add: '新增挑片資料來源', edit: '編輯挑片資料來源', copy: '複製挑片資料來源' })[editMode.value])

const lookupOpen = ref(false)
const lookupField = ref<LookupField>('inventory')
const lookupSearch = ref('')
const lookupSelection = ref<string[]>([])
const lookupDefinitions: Record<LookupField, { title: string; multi: boolean; rows: { value: string; label: string; detail: string }[] }> = {
  inventory: {
    title: '選擇庫存料號（DEV 假資料；僅模擬 IssueState=2、InventoryType=0|2）', multi: true,
    rows: [
      { value: 'DEV_RAW_001', label: 'DEV_RAW_001', detail: 'DEV 原料 / Active' },
      { value: 'DEV_RAW_004', label: 'DEV_RAW_004', detail: 'DEV 原料 / Active' },
      { value: 'DEV_SEMI_002', label: 'DEV_SEMI_002', detail: 'DEV 半成品 / Active' },
      { value: 'DEV_SEMI_008', label: 'DEV_SEMI_008', detail: 'DEV 半成品 / Active' },
    ],
  },
  vendor: {
    title: '選擇供應商（DEV 假資料；僅模擬 IssueState=2）', multi: true,
    rows: [
      { value: 'DEV_VENDOR_A', label: 'DEV_VENDOR_A', detail: 'DEV 晶圓供應商 / Active' },
      { value: 'DEV_VENDOR_B', label: 'DEV_VENDOR_B', detail: 'DEV 測試供應商 / Active' },
      { value: 'DEV_VENDOR_C', label: 'DEV_VENDOR_C', detail: 'DEV 封裝供應商 / Active' },
    ],
  },
  ps: {
    title: '選擇生產區段（DEV 假資料；僅模擬 IssueState=2）', multi: false,
    rows: [
      { value: 'DEV_PS_COW', label: 'DEV_PS_COW', detail: 'DEV 晶圓切割' },
      { value: 'DEV_PS_CP', label: 'DEV_PS_CP', detail: 'DEV 晶圓針測' },
      { value: 'DEV_PS_FT', label: 'DEV_PS_FT', detail: 'DEV 成品測試' },
      { value: 'DEV_PS_EPI', label: 'DEV_PS_EPI', detail: 'DEV 磊晶' },
    ],
  },
  table: {
    title: '選擇測試摘要資料表（DEV 假資料；來源不依 PSNo 篩選）', multi: true,
    rows: [
      { value: 'DEV_TEST_SUMMARY_COW', label: 'DEV_TEST_SUMMARY_COW', detail: 'DEV 摘要表 / COW' },
      { value: 'DEV_TEST_SUMMARY_EPI', label: 'DEV_TEST_SUMMARY_EPI', detail: 'DEV 摘要表 / EPI' },
      { value: 'DEV_TEST_SUMMARY_CP', label: 'DEV_TEST_SUMMARY_CP', detail: 'DEV 摘要表 / CP' },
      { value: 'DEV_TEST_SUMMARY_FT', label: 'DEV_TEST_SUMMARY_FT', detail: 'DEV 摘要表 / FT' },
    ],
  },
}
const currentLookup = computed(() => lookupDefinitions[lookupField.value])
const visibleLookupRows = computed(() => currentLookup.value.rows.filter((row) => {
  const keyword = lookupSearch.value.trim().toUpperCase()
  return !keyword || row.value.toUpperCase().includes(keyword) || row.detail.toUpperCase().includes(keyword)
}))

function recordAction(message: string): void {
  notice.value = message
  audit.value.unshift(message)
  audit.value = audit.value.slice(0, 6)
}

function runQuery(): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value) return
  searchApplied.value = searchDraft.value.trim()
  selectedKeys.value = []
  activeKey.value = filteredRows.value[0]?.functionNo ?? ''
  recordAction('依 FunctionNo 查詢，DEV 顯示 ' + filteredRows.value.length + ' 筆。')
}

function resetQuery(): void {
  if (!isDevelopmentPreview.value || editorOpen.value || deleteConfirmOpen.value) return
  searchDraft.value = ''
  searchApplied.value = ''
  selectedKeys.value = []
  activeKey.value = filteredRows.value[0]?.functionNo ?? ''
  notice.value = '已清除 FunctionNo 查詢條件。'
}

function selectRow(row: ChooseWaferRow): void {
  if (!isDevelopmentPreview.value || queryDirty.value || editorOpen.value || deleteConfirmOpen.value || !filteredRows.value.includes(row)) return
  activeKey.value = row.functionNo
  selectedKeys.value = [row.functionNo]
}

function toggleRow(row: ChooseWaferRow, event: Event): void {
  if (!isDevelopmentPreview.value || queryDirty.value || editorOpen.value || deleteConfirmOpen.value || !filteredRows.value.includes(row)) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  selectedKeys.value = target.checked
    ? [...new Set([...selectedKeys.value, row.functionNo])]
    : selectedKeys.value.filter((key) => key !== row.functionNo)
  activeKey.value = target.checked ? row.functionNo : selectedKeys.value[0] ?? ''
}

function toggleVisible(event: Event): void {
  if (!isDevelopmentPreview.value || queryDirty.value || editorOpen.value || deleteConfirmOpen.value) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  const visibleKeys = filteredRows.value.map((row) => row.functionNo)
  selectedKeys.value = target.checked
    ? [...new Set([...selectedKeys.value.filter((key) => !visibleKeys.includes(key)), ...visibleKeys])]
    : selectedKeys.value.filter((key) => !visibleKeys.includes(key))
  activeKey.value = selectedKeys.value[0] ?? ''
}

function defaultDoubleUnit(functionNo: string): 'Y' | 'N' {
  return functionNo === 'B_MO BASIS PKG' ? 'Y' : 'N'
}

function onFunctionNoChanged(): void {
  form.moClass = deriveMoClass(form.functionNo)
  form.useDoubleUnit = defaultDoubleUnit(form.functionNo)
}

function openEditor(mode: EditMode, source: ChooseWaferRow | null = null): void {
  if (!isDevelopmentPreview.value || queryDirty.value || editorOpen.value || deleteConfirmOpen.value || ((mode === 'edit' || mode === 'copy') && (!source || selectedRows.value.length !== 1 || selectedRows.value[0] !== source || !filteredRows.value.includes(source)))) return
  editMode.value = mode
  editSnapshot.value = source ? { ...source } : null
  form.functionNo = source?.functionNo ?? functionOptions[0] ?? ''
  form.assingInventoryNo = source?.assingInventoryNo ?? ''
  form.assingVendorNo = source?.assingVendorNo ?? ''
  form.assingTableName = source?.assingTableName ?? ''
  form.psNo = source?.psNo ?? ''
  form.mustChooseWafer = source?.mustChooseWafer ?? 1
  form.mustSameCassette = source?.mustSameCassette ?? 0
  form.useDoubleUnit = source?.useDoubleUnit ?? defaultDoubleUnit(form.functionNo)
  form.moClass = source?.moClass ?? deriveMoClass(form.functionNo)
  form.description = source?.description ?? ''
  editorError.value = ''
  editorOpen.value = true
}

function validateForm(): string {
  if (!form.functionNo.trim()) return 'FunctionNo 為必填。'
  if (editMode.value !== 'edit' && rows.value.some((row) => row.functionNo.toUpperCase() === form.functionNo.trim().toUpperCase())) return 'FunctionNo 已存在，請選擇其他功能項目。'
  if (!form.assingInventoryNo.trim()) return 'AssingInventoryNo 為必填，請選擇庫存料號。'
  if (!form.psNo.trim()) return 'PSNo 為必填，請選擇生產區段。'
  if (!form.assingTableName.trim()) return 'AssingTableName 為必填，請選擇測試摘要資料表。'
  if (form.mustChooseWafer === null) return 'MustChooseWafer 必須選擇是或否。'
  if (form.mustSameCassette === null) return 'MustSameCassette 必須選擇是或否。'
  if (form.useDoubleUnit === null) return 'UseDoubleUnit 必須選擇是或否。'
  if (!form.moClass.trim()) return 'MOClass 為必填；來源依 FunctionNo 第 12 個字元起帶入。'
  return ''
}

function saveEditor(closeAfterSave: boolean): void {
  if (!isDevelopmentPreview.value || !editorOpen.value || lookupOpen.value || deleteConfirmOpen.value) return
  if (editMode.value !== 'add') {
    const snapshot = editSnapshot.value
    const source = snapshot && rows.value.find((row) => row.functionNo === snapshot.functionNo)
    if (!snapshot || !source || JSON.stringify(source) !== JSON.stringify(snapshot) || selectedKeys.value.length !== 1 || selectedKeys.value[0] !== snapshot.functionNo || !filteredRows.value.includes(source)) {
      editorError.value = '來源或選取已變更，請關閉後重新選取。'
      return
    }
  }
  editorError.value = validateForm()
  if (editorError.value) return
  const now = new Date().toLocaleString('sv-SE', { hour12: false }).replace('T', ' ')
  const functionNo = editMode.value === 'edit' && editSnapshot.value ? editSnapshot.value.functionNo : form.functionNo.trim().toUpperCase()
  const values = {
    functionNo,
    assingInventoryNo: form.assingInventoryNo.trim().toUpperCase(),
    assingVendorNo: form.assingVendorNo.trim().toUpperCase(),
    assingTableName: form.assingTableName.trim().toUpperCase(),
    psNo: form.psNo.trim().toUpperCase(),
    mustChooseWafer: Number(form.mustChooseWafer) as YesNo,
    mustSameCassette: Number(form.mustSameCassette) as YesNo,
    useDoubleUnit: form.useDoubleUnit as 'Y' | 'N',
    moClass: form.moClass.trim().toUpperCase(),
    description: form.description.trim(),
  }
  if (editMode.value === 'edit' && editSnapshot.value) {
    const row = rows.value.find((item) => item.functionNo === editSnapshot.value?.functionNo)
    if (!row || row.dataStamp !== editSnapshot.value.dataStamp) {
      editorError.value = '資料版本已變更（DataStamp 不符），請重新載入後再編輯。'
      return
    }
    Object.assign(row, values, { reviser: currentUserNo.value, reviseDate: now, dataStamp: row.dataStamp + 1 })
    editSnapshot.value = { ...row }
    activeKey.value = row.functionNo
    recordAction('已模擬編輯 ' + row.functionNo + '；DataStamp 遞增。')
  } else {
    const row = makeRow(values.functionNo, values.assingInventoryNo, values.assingVendorNo, values.assingTableName, values.psNo, values.mustChooseWafer, values.mustSameCassette, values.useDoubleUnit, values.description, 0, currentUserNo.value, now.slice(11), currentUserNo.value, now.slice(11))
    row.moClass = values.moClass
    row.reviser = ''
    row.reviseDate = ''
    rows.value.unshift(row)
    searchDraft.value = ''
    searchApplied.value = ''
    activeKey.value = row.functionNo
    recordAction((editMode.value === 'copy' ? '已模擬複製 ' : '已模擬新增 ') + row.functionNo + '。')
    editSnapshot.value = { ...row }
    editMode.value = 'edit'
  }
  selectedKeys.value = editSnapshot.value ? [editSnapshot.value.functionNo] : []
  if (closeAfterSave) editorOpen.value = false
  editorError.value = ''
}

function requestDelete(): void {
  if (!isDevelopmentPreview.value || queryDirty.value || editorOpen.value || deleteConfirmOpen.value || selectedRows.value.length === 0 || selectedRows.value.some((row) => !filteredRows.value.includes(row))) return
  deleteSnapshot.value = selectedRows.value.map((row) => ({ ...row }))
  deleteConfirmOpen.value = true
}

function confirmDelete(): void {
  if (!isDevelopmentPreview.value || !deleteConfirmOpen.value || editorOpen.value) return
  if (deleteSnapshot.value.length !== selectedKeys.value.length || deleteSnapshot.value.some((snapshot, index) => {
    const row = rows.value.find((item) => item.functionNo === snapshot.functionNo)
    return selectedKeys.value[index] !== snapshot.functionNo || !row || !filteredRows.value.includes(row) || JSON.stringify(row) !== JSON.stringify(snapshot)
  })) { deleteConfirmOpen.value = false; notice.value = '刪除目標已變更，請重新選取。'; return }
  const deleting = new Set(deleteSnapshot.value.map((row) => row.functionNo))
  rows.value = rows.value.filter((row) => !deleting.has(row.functionNo))
  selectedKeys.value = []
  activeKey.value = filteredRows.value[0]?.functionNo ?? ''
  deleteConfirmOpen.value = false
  recordAction('已模擬硬刪 ' + deleting.size + ' 筆；WinForms 逐筆呼叫 DelMOChooseWaferTable。')
}

function openLookup(field: LookupField): void {
  if (!isDevelopmentPreview.value || !editorOpen.value || lookupOpen.value) return
  lookupField.value = field
  lookupSearch.value = ''
  const currentValue = field === 'inventory' ? form.assingInventoryNo : field === 'vendor' ? form.assingVendorNo : field === 'ps' ? form.psNo : form.assingTableName
  lookupSelection.value = currentValue ? currentValue.split(',').map((value) => value.trim()).filter(Boolean) : []
  lookupOpen.value = true
}

function toggleLookup(value: string, event: Event): void {
  if (!isDevelopmentPreview.value || !editorOpen.value || !lookupOpen.value || !visibleLookupRows.value.some((row) => row.value === value)) return
  const target = event.target
  if (!(target instanceof HTMLInputElement)) return
  if (!currentLookup.value.multi) {
    lookupSelection.value = target.checked ? [value] : []
    return
  }
  lookupSelection.value = target.checked
    ? [...new Set([...lookupSelection.value, value])]
    : lookupSelection.value.filter((item) => item !== value)
}

function applyLookup(): void {
  if (!isDevelopmentPreview.value || !editorOpen.value || !lookupOpen.value) return
  const value = lookupSelection.value.join(',')
  if (lookupField.value === 'inventory') form.assingInventoryNo = value
  else if (lookupField.value === 'vendor') form.assingVendorNo = value
  else if (lookupField.value === 'ps') form.psNo = lookupSelection.value[0] ?? ''
  else form.assingTableName = value
  lookupOpen.value = false
}
watch(() => [props.developmentPreview, props.currentUserNo] as const, () => {
  rows.value = makeSeed(); searchDraft.value = ''; searchApplied.value = ''; selectedKeys.value = []; activeKey.value = ''
  editorOpen.value = false; deleteConfirmOpen.value = false; lookupOpen.value = false; editMode.value = 'add'; editSnapshot.value = null; deleteSnapshot.value = []
  Object.assign(form, { functionNo: '', assingInventoryNo: '', assingVendorNo: '', assingTableName: '', psNo: '', mustChooseWafer: 1, mustSameCassette: 0, useDoubleUnit: 'N', moClass: '', description: '' })
  editorError.value = ''; lookupSearch.value = ''; lookupSelection.value = []; lookupField.value = 'inventory'
  notice.value = 'DEV 假資料；不連資料庫、不執行工單開立或挑片。'; audit.value = ['載入 3 筆合成工單挑片來源設定。']
}, { flush: 'sync' })
watch(searchDraft, () => { selectedKeys.value = []; activeKey.value = '' }, { flush: 'sync' })
</script>

<template>
  <main class="wafer-source-page">
    <template v-if="isDevelopmentPreview">
    <div :inert="editorOpen || deleteConfirmOpen">
    <header class="page-heading">
      <div>
        <p class="eyebrow">SYS · SSB03</p>
        <h1>工單挑片資料來源維護表主檔</h1>
        <p class="subtitle">依 FunctionNo 維護工單挑片所需的料號、區段、測試摘要表與挑片規則。</p>
      </div>
      <button class="button quiet" type="button" @click="emit('close')">關閉</button>
    </header>

    <section class="preview-note" :class="{ 'preview-note--readonly': !isDevelopmentPreview }">
      <strong>{{ isDevelopmentPreview ? 'DEV 假資料預覽' : '唯讀預覽' }}</strong>
      <span>{{ notice }}</span>
    </section>

    <section class="query-panel">
      <label class="query-field">
        <span>FunctionNo</span>
        <input v-model="searchDraft" type="search" placeholder="輸入功能代號" @keyup.enter="runQuery">
      </label>
      <div class="button-row">
        <button class="button primary" type="button" :disabled="!isDevelopmentPreview" @click="runQuery">查詢</button>
        <button class="button quiet" type="button" @click="resetQuery">清除</button>
      </div>
    </section>
    <p v-if="queryDirty" role="status">查詢條件已變更，請重新查詢後操作。</p>

    <section class="workbench">
      <div class="list-panel">
        <div class="panel-heading">
          <div>
            <h2>挑片來源設定</h2>
            <p>{{ filteredRows.length }} 筆資料 · 多選 {{ selectedRows.length }} 筆</p>
          </div>
          <div class="button-row">
            <button class="button primary" type="button" :disabled="!isDevelopmentPreview || queryDirty" @click="openEditor('add')">新增</button>
            <button class="button" type="button" :disabled="!isDevelopmentPreview || queryDirty || selectedRows.length !== 1" @click="openEditor('edit', selectedRows[0] ?? null)">編輯</button>
            <button class="button" type="button" :disabled="!isDevelopmentPreview || queryDirty || selectedRows.length !== 1" @click="openEditor('copy', selectedRows[0] ?? null)">複製</button>
            <button class="button danger" type="button" :disabled="!isDevelopmentPreview || queryDirty || selectedRows.length === 0" @click="requestDelete">刪除</button>
          </div>
        </div>
        <div class="table-scroll">
          <table>
            <thead>
              <tr>
                <th><input type="checkbox" :checked="allVisibleSelected" :disabled="queryDirty" aria-label="選取目前清單" @change="toggleVisible"></th>
                <th>FunctionNo</th>
                <th>AssingInventoryNo</th>
                <th>AssingVendorNo</th>
                <th>AssingTableName</th>
                <th>PSNo</th>
                <th>MustChooseWafer</th>
                <th>MustSameCassette</th>
                <th>UseDoubleUnit</th>
                <th>MOClass</th>
                <th>Description</th>
                <th>Creator / CreateDate</th>
                <th>Reviser / ReviseDate</th>
                <th>DataStamp</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="row in filteredRows" :key="row.functionNo" :class="{ 'row-active': activeKey === row.functionNo }" @click="selectRow(row)">
                <td><input type="checkbox" :checked="selectedKeys.includes(row.functionNo)" :disabled="queryDirty" :aria-label="'選取 ' + row.functionNo" @click.stop @change="toggleRow(row, $event)"></td>
                <td class="key-cell">{{ row.functionNo }}</td>
                <td>{{ row.assingInventoryNo }}</td>
                <td>{{ row.assingVendorNo || '—' }}</td>
                <td>{{ row.assingTableName }}</td>
                <td>{{ row.psNo }}</td>
                <td><span class="flag" :class="row.mustChooseWafer === 1 ? 'flag--yes' : 'flag--no'">{{ row.mustChooseWafer === 1 ? '是（1）' : '否（0）' }}</span></td>
                <td><span class="flag" :class="row.mustSameCassette === 1 ? 'flag--yes' : 'flag--no'">{{ row.mustSameCassette === 1 ? '是（1）' : '否（0）' }}</span></td>
                <td><span class="flag" :class="row.useDoubleUnit === 'Y' ? 'flag--yes' : 'flag--no'">{{ row.useDoubleUnit }}</span></td>
                <td>{{ row.moClass }}</td>
                <td>{{ row.description || '—' }}</td>
                <td>{{ row.creator }}<small>{{ row.createDate }}</small></td>
                <td>{{ row.reviser || '—' }}<small>{{ row.reviseDate || '—' }}</small></td>
                <td>{{ row.dataStamp }}</td>
              </tr>
              <tr v-if="filteredRows.length === 0"><td class="empty-state" colspan="14">沒有符合條件的 DEV 假資料。</td></tr>
            </tbody>
          </table>
        </div>
        <div class="list-footnote">來源以 FunctionNo 識別；表格中的所有資料均為 DEV 合成資料。</div>
      </div>

      <aside class="detail-panel">
        <template v-if="activeRow">
          <div class="panel-heading">
            <div><p class="eyebrow">選取資料</p><h2>{{ activeRow.functionNo }}</h2></div>
            <span class="stamp">DataStamp {{ activeRow.dataStamp }}</span>
          </div>
          <dl class="detail-list">
            <div><dt>AssingInventoryNo</dt><dd>{{ activeRow.assingInventoryNo }}</dd></div>
            <div><dt>AssingVendorNo</dt><dd>{{ activeRow.assingVendorNo || '未設定' }}</dd></div>
            <div><dt>AssingTableName</dt><dd>{{ activeRow.assingTableName }}</dd></div>
            <div><dt>PSNo</dt><dd>{{ activeRow.psNo }}</dd></div>
            <div><dt>MOClass</dt><dd>{{ activeRow.moClass }}</dd></div>
            <div><dt>挑片規則</dt><dd>必須挑片：{{ activeRow.mustChooseWafer === 1 ? '是' : '否' }}；同 Cassette：{{ activeRow.mustSameCassette === 1 ? '是' : '否' }}</dd></div>
            <div><dt>雙單位</dt><dd>{{ activeRow.useDoubleUnit === 'Y' ? '是' : '否' }}</dd></div>
            <div><dt>Description</dt><dd>{{ activeRow.description || '未填寫' }}</dd></div>
          </dl>
          <p class="consumer-note">生產端會依 PSNo 載入設定，並可用 AssingTableName 查測試摘要欄位；此頁不執行工單或挑片。</p>
        </template>
        <p v-else class="empty-detail">選取一筆資料以檢視設定摘要。</p>
      </aside>
    </section>

    <section class="audit-panel">
      <h2>操作紀錄（DEV）</h2>
      <ul><li v-for="(item, index) in audit" :key="index">{{ item }}</li></ul>
    </section>
    </div>

    <div v-if="editorOpen" class="modal-backdrop" @click.self="editorOpen = false">
      <section class="editor-modal" role="dialog" aria-modal="true" aria-labelledby="editor-title" :inert="lookupOpen">
        <header class="modal-heading"><div><p class="eyebrow">{{ editMode.toUpperCase() }}</p><h2 id="editor-title">{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="editorOpen = false">×</button></header>
        <p class="modal-help">必填欄位以 * 標示；選取按鈕只使用本頁 DEV lookup fixtures。</p>
        <div v-if="editorError" class="form-error" role="alert">{{ editorError }}</div>
        <div class="form-grid">
          <label><span>FunctionNo *</span><select v-model="form.functionNo" :disabled="editMode === 'edit'" @change="onFunctionNoChanged"><option v-for="item in functionOptions" :key="item" :value="item">{{ item }}</option></select><small>清單由 WinForms LoadMOChooseWaferMenuItem 取得，依 MenuOrder 排序。</small></label>
          <label><span>MOClass *</span><input v-model="form.moClass" readonly><small>來源按 FunctionNo 第 12 個字元起帶入。</small></label>
          <label class="lookup-field"><span>AssingInventoryNo *</span><div><input v-model="form.assingInventoryNo" @blur="form.assingInventoryNo = form.assingInventoryNo.toUpperCase()"><button class="button" type="button" @click="openLookup('inventory')">選擇…</button></div><small>來源只載入 Active 且 InventoryType 為 0 或 2 的料號，可多選。</small></label>
          <label class="lookup-field"><span>AssingVendorNo</span><div><input v-model="form.assingVendorNo" @blur="form.assingVendorNo = form.assingVendorNo.toUpperCase()"><button class="button" type="button" @click="openLookup('vendor')">選擇…</button></div><small>來源只載入 Active 供應商，可多選；欄位可留白。</small></label>
          <label class="lookup-field"><span>PSNo *</span><div><input v-model="form.psNo" @blur="form.psNo = form.psNo.toUpperCase()"><button class="button" type="button" @click="openLookup('ps')">選擇…</button></div><small>來源只載入 Active 生產區段，單選。</small></label>
          <label class="lookup-field"><span>AssingTableName *</span><div><input v-model="form.assingTableName" @blur="form.assingTableName = form.assingTableName.toUpperCase()"><button class="button" type="button" @click="openLookup('table')">選擇…</button></div><small>來源載入 Active 測試摘要表，允許多選；查詢不依 PSNo 篩選。</small></label>
          <fieldset><legend>MustChooseWafer *</legend><label><input v-model.number="form.mustChooseWafer" type="radio" :value="1"> 是（來源送 1）</label><label><input v-model.number="form.mustChooseWafer" type="radio" :value="0"> 否（來源送 0）</label></fieldset>
          <fieldset><legend>MustSameCassette *</legend><label><input v-model.number="form.mustSameCassette" type="radio" :value="1"> 是（來源送 1）</label><label><input v-model.number="form.mustSameCassette" type="radio" :value="0"> 否（來源送 0）</label></fieldset>
          <fieldset><legend>UseDoubleUnit *</legend><label><input v-model="form.useDoubleUnit" type="radio" value="Y"> 是（Y）</label><label><input v-model="form.useDoubleUnit" type="radio" value="N"> 否（N）</label><small>B_MO BASIS PKG 選取時來源預設 Y，其餘功能預設 N。</small></fieldset>
          <label class="description-field"><span>Description</span><textarea v-model="form.description" rows="3" maxlength="500"></textarea></label>
        </div>
        <footer class="modal-actions"><button class="button quiet" type="button" @click="editorOpen = false">取消</button><button class="button" type="button" :disabled="!isDevelopmentPreview" @click="saveEditor(false)">套用</button><button class="button primary" type="button" :disabled="!isDevelopmentPreview" @click="saveEditor(true)">確認</button></footer>
      </section>
    </div>

    <div v-if="lookupOpen" class="modal-backdrop lookup-backdrop" @click.self="lookupOpen = false">
      <section class="lookup-modal" role="dialog" aria-modal="true" aria-labelledby="lookup-title">
        <header class="modal-heading"><div><p class="eyebrow">DEV LOOKUP</p><h2 id="lookup-title">{{ currentLookup.title }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="lookupOpen = false">×</button></header>
        <input v-model="lookupSearch" class="lookup-search" type="search" placeholder="搜尋選項">
        <div class="lookup-options">
          <label v-for="item in visibleLookupRows" :key="item.value" class="lookup-option">
            <input :type="currentLookup.multi ? 'checkbox' : 'radio'" :name="'lookup-' + lookupField" :checked="lookupSelection.includes(item.value)" @change="toggleLookup(item.value, $event)">
            <span><strong>{{ item.label }}</strong><small>{{ item.detail }}</small></span>
          </label>
          <p v-if="visibleLookupRows.length === 0" class="empty-state">沒有符合的選項。</p>
        </div>
        <footer class="modal-actions"><button class="button quiet" type="button" @click="lookupOpen = false">取消</button><button class="button primary" type="button" @click="applyLookup">帶入選取值</button></footer>
      </section>
    </div>

    <div v-if="deleteConfirmOpen" class="modal-backdrop" @click.self="deleteConfirmOpen = false">
      <section class="confirm-modal" role="dialog" aria-modal="true" aria-labelledby="delete-title">
        <p class="eyebrow">確認刪除</p><h2 id="delete-title">硬刪除 {{ deleteSnapshot.length }} 筆挑片設定？</h2>
        <p>WinForms 會逐筆呼叫 DelMOChooseWaferTable 並直接刪除資料。刪除前沒有引用檢查；正式 API 需先查消費端及歷史工單影響。</p>
        <ul><li v-for="row in deleteSnapshot" :key="row.functionNo">{{ row.functionNo }}</li></ul>
        <footer class="modal-actions"><button class="button quiet" type="button" @click="deleteConfirmOpen = false">取消</button><button class="button danger" type="button" @click="confirmDelete">確認硬刪（DEV）</button></footer>
      </section>
    </div>
    </template>
    <section v-else class="preview-note preview-note--readonly">此功能尚未接入正式 API，僅可在本機開發區使用 DEV 假資料預覽。<button class="button quiet" type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.wafer-source-page { --ink: #193047; --muted: #607486; --line: #d7e0e8; --soft: #f4f7fa; --blue: #1769aa; display: flex; flex-direction: column; gap: 16px; min-height: 100%; padding: 24px; color: var(--ink); background: #f7f9fb; }
.page-heading, .panel-heading, .modal-heading { display: flex; align-items: center; justify-content: space-between; gap: 16px; }
.page-heading h1 { margin: 2px 0 4px; font-size: 24px; }
.eyebrow { margin: 0; color: #55718a; font-size: 11px; font-weight: 800; letter-spacing: .11em; text-transform: uppercase; }
.subtitle, .panel-heading p, .modal-help { margin: 0; color: var(--muted); font-size: 13px; }
.button-row { display: flex; flex-wrap: wrap; gap: 8px; }
.button, .icon-button { min-height: 34px; padding: 7px 12px; border: 1px solid #bdcbd7; border-radius: 6px; color: #25445e; background: #fff; font: inherit; font-size: 13px; font-weight: 650; cursor: pointer; }
.button:hover:not(:disabled) { border-color: #7ca6c8; background: #f2f8fd; }
.button:disabled { opacity: .45; cursor: not-allowed; }
.button.primary { border-color: var(--blue); color: #fff; background: var(--blue); }
.button.danger { border-color: #d3a3a3; color: #8c3232; }
.button.quiet { color: #526b7e; background: transparent; }
.preview-note { display: flex; gap: 10px; align-items: center; padding: 11px 14px; border: 1px solid #b6d5ec; border-radius: 8px; color: #174d73; background: #eef7fd; font-size: 13px; }
.preview-note--readonly { border-color: #e5d3a7; color: #70571b; background: #fff9e9; }
.query-panel, .list-panel, .detail-panel, .audit-panel { border: 1px solid var(--line); border-radius: 9px; background: #fff; }
.query-panel { display: flex; align-items: end; justify-content: space-between; gap: 16px; padding: 14px; }
.query-field { display: flex; flex: 1; max-width: 520px; flex-direction: column; gap: 6px; color: #3e596f; font-size: 12px; font-weight: 700; }
input, select, textarea { min-width: 0; border: 1px solid #c7d3dc; border-radius: 5px; padding: 8px 9px; color: var(--ink); background: #fff; font: inherit; font-size: 13px; }
input:focus, select:focus, textarea:focus { outline: 2px solid #b8daf5; border-color: #5a9bd0; }
.workbench { display: grid; grid-template-columns: minmax(0, 1fr) 310px; gap: 14px; align-items: start; }
.list-panel { min-width: 0; overflow: hidden; }
.panel-heading { padding: 14px; }
.panel-heading h2, .audit-panel h2 { margin: 0; font-size: 16px; }
.panel-heading p { margin-top: 4px; }
.table-scroll { max-height: 520px; overflow: auto; border-top: 1px solid var(--line); }
table { width: 100%; border-collapse: collapse; font-size: 12px; white-space: nowrap; }
th, td { padding: 9px 10px; border-bottom: 1px solid #e7edf2; text-align: left; vertical-align: top; }
th { position: sticky; top: 0; z-index: 1; color: #405d73; background: #f1f5f8; font-size: 11px; }
tbody tr { cursor: pointer; }
tbody tr:hover { background: #f6faff; }
tbody tr.row-active { background: #eaf4fc; }
td small { display: block; margin-top: 3px; color: #718495; }
.key-cell { color: #155c91; font-weight: 750; }
.flag { display: inline-block; min-width: 38px; padding: 3px 6px; border-radius: 999px; text-align: center; font-size: 11px; font-weight: 700; }
.flag--yes { color: #176144; background: #e6f5ed; }
.flag--no { color: #667989; background: #edf1f4; }
.empty-state, .empty-detail { padding: 24px; color: #778a99; text-align: center; }
.list-footnote { padding: 9px 14px; color: #6a7f90; font-size: 11px; }
.detail-panel { padding: 4px 14px 14px; }
.detail-panel .panel-heading { padding: 12px 0; border-bottom: 1px solid #e7edf2; }
.detail-panel h2 { margin: 4px 0 0; font-size: 15px; overflow-wrap: anywhere; }
.stamp { color: #617b8f; font-size: 11px; }
.detail-list { display: grid; gap: 0; margin: 4px 0 0; }
.detail-list div { padding: 10px 0; border-bottom: 1px solid #edf1f4; }
.detail-list dt { margin-bottom: 4px; color: #6c8293; font-size: 11px; font-weight: 700; }
.detail-list dd { margin: 0; font-size: 12px; overflow-wrap: anywhere; }
.consumer-note { margin: 12px 0 0; padding: 10px; border-radius: 6px; color: #536b7f; background: var(--soft); font-size: 11px; line-height: 1.6; }
.audit-panel { padding: 12px 14px; }
.audit-panel ul { display: flex; flex-wrap: wrap; gap: 8px 24px; margin: 9px 0 0; padding-left: 18px; color: #5e7486; font-size: 11px; }
.modal-backdrop { position: fixed; inset: 0; z-index: 1000; display: grid; place-items: center; padding: 24px; background: #10283c88; }
.editor-modal, .lookup-modal, .confirm-modal { width: min(860px, 100%); max-height: min(90vh, 900px); overflow: auto; padding: 20px; border-radius: 12px; background: #fff; box-shadow: 0 20px 60px #10283c40; }
.lookup-modal { width: min(600px, 100%); }
.confirm-modal { width: min(480px, 100%); }
.modal-heading { margin-bottom: 12px; }
.modal-heading h2, .confirm-modal h2 { margin: 3px 0 0; font-size: 19px; }
.icon-button { width: 34px; padding: 0; font-size: 22px; }
.modal-help { margin-bottom: 14px; }
.form-error { margin-bottom: 12px; padding: 9px 12px; border-radius: 6px; color: #8a2b2b; background: #fff0f0; font-size: 12px; }
.form-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 13px; }
.form-grid > label { display: flex; min-width: 0; flex-direction: column; gap: 6px; color: #3e596f; font-size: 12px; font-weight: 700; }
.form-grid label small, fieldset small { color: #718596; font-size: 10px; font-weight: 400; line-height: 1.4; }
.form-grid input[readonly] { color: #607486; background: #f2f5f7; }
.lookup-field > div { display: flex; gap: 6px; }
.lookup-field > div input { flex: 1; }
fieldset { display: flex; flex-wrap: wrap; gap: 9px 14px; min-width: 0; margin: 0; padding: 10px 12px; border: 1px solid var(--line); border-radius: 6px; }
fieldset legend { padding: 0 4px; color: #3e596f; font-size: 12px; font-weight: 700; }
fieldset label { display: inline-flex; align-items: center; gap: 5px; color: #526b7e; font-size: 12px; }
fieldset input { accent-color: var(--blue); }
.description-field { grid-column: 1 / -1; }
.modal-actions { display: flex; justify-content: flex-end; gap: 8px; margin-top: 18px; }
.lookup-search { width: 100%; margin: 2px 0 12px; }
.lookup-options { max-height: 340px; overflow: auto; border: 1px solid #e0e7ed; border-radius: 7px; }
.lookup-option { display: flex; align-items: center; gap: 10px; padding: 10px 12px; border-bottom: 1px solid #edf1f4; cursor: pointer; }
.lookup-option:last-child { border-bottom: 0; }
.lookup-option span { display: grid; gap: 3px; }
.lookup-option strong { font-size: 12px; }
.lookup-option small { color: #748899; font-size: 11px; }
.lookup-option input { accent-color: var(--blue); }
.confirm-modal > p:not(.eyebrow) { color: #5d7384; font-size: 13px; line-height: 1.6; }
@media (max-width: 1100px) { .workbench { grid-template-columns: 1fr; } .detail-panel { order: -1; } }
@media (max-width: 720px) { .wafer-source-page { padding: 14px; } .page-heading, .query-panel, .panel-heading { align-items: stretch; flex-direction: column; } .form-grid { grid-template-columns: 1fr; } .description-field { grid-column: auto; } .modal-backdrop { padding: 10px; } }
</style>

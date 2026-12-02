<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'

type EditorMode = 'add' | 'edit' | 'copy'

interface ExceptionItem {
  exceptionItemNo: string
  excepReason: string
  creator: string
  createDate: string
  reviser: string
  reviseDate: string
}

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ (event: 'close'): void }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)

const records = ref<ExceptionItem[]>([
  { exceptionItemNo: '1', excepReason: '例行設備保養', creator: 'DEV.SEED', createDate: '2026/12/02 08:00:00', reviser: 'DEV.SEED', reviseDate: '2026/12/02 08:00:00' },
  { exceptionItemNo: '2', excepReason: '跨部門支援', creator: 'DEV.SEED', createDate: '2026/12/02 08:10:00', reviser: 'DEV.ADMIN', reviseDate: '2026/12/02 08:15:00' },
  { exceptionItemNo: '5', excepReason: '教育訓練', creator: 'DEV.ADMIN', createDate: '2026/12/02 08:20:00', reviser: 'DEV.ADMIN', reviseDate: '2026/12/02 08:20:00' },
  { exceptionItemNo: '9', excepReason: '廠務停電處理', creator: 'DEV.SEED', createDate: '2026/12/02 08:30:00', reviser: 'DEV.SEED', reviseDate: '2026/12/02 08:30:00' },
])
const seedRecords = records.value.map((row) => ({ ...row }))

const simulatedActor = 'DEV.ADMIN'
const selectedItemNo = ref('1')
const checkedItemNos = ref<string[]>([])
const editorOpen = ref(false)
const editorMode = ref<EditorMode>('add')
const editorError = ref('')
const applyEnabled = ref(false)
const deleteOpen = ref(false)
const editorTarget = ref<ExceptionItem | null>(null)
const deleteTargets = ref<ExceptionItem[]>([])
const pageMessage = ref('資料來自本機 DEV 合成範例；所有變更只保留於目前頁面記憶體。')
const editor = reactive<ExceptionItem>({
  exceptionItemNo: '', excepReason: '', creator: simulatedActor, createDate: '', reviser: simulatedActor, reviseDate: '',
})

const visibleRecords = computed(() => [...records.value].sort((a, b) => a.exceptionItemNo.localeCompare(b.exceptionItemNo)))
const selectedItem = computed(() => visibleRecords.value.find((record) => record.exceptionItemNo === selectedItemNo.value) ?? null)
const selectedTargetNos = computed(() => checkedItemNos.value.length
  ? checkedItemNos.value.filter((no) => visibleRecords.value.some((record) => record.exceptionItemNo === no))
  : (selectedItem.value ? [selectedItem.value.exceptionItemNo] : []))
const allVisibleChecked = computed(() => visibleRecords.value.length > 0
  && visibleRecords.value.every((record) => checkedItemNos.value.includes(record.exceptionItemNo)))
const editorTitle = computed(() => ({ add: '新增除外工時項目', edit: '修改除外工時項目', copy: '複製除外工時項目' })[editorMode.value])
const modalOpen = computed(() => editorOpen.value || deleteOpen.value)
const singleTarget = computed(() => checkedItemNos.value.length > 1 ? null
  : checkedItemNos.value.length === 1 ? visibleRecords.value.find((record) => record.exceptionItemNo === checkedItemNos.value[0]) ?? null
    : selectedItem.value)
const sameSnapshot = (left: ExceptionItem, right: ExceptionItem) => left.exceptionItemNo === right.exceptionItemNo && left.excepReason === right.excepReason && left.creator === right.creator && left.createDate === right.createDate && left.reviser === right.reviser && left.reviseDate === right.reviseDate

watch(visibleRecords, (visible) => {
  const ids = new Set(visible.map((record) => record.exceptionItemNo))
  if (!ids.has(selectedItemNo.value)) selectedItemNo.value = ''
  checkedItemNos.value = checkedItemNos.value.filter((no) => ids.has(no))
}, { flush: 'sync' })

function nowText() {
  return new Date().toLocaleString('zh-TW', { hour12: false })
}

function selectRecord(record: ExceptionItem) {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  checkedItemNos.value = []
  selectedItemNo.value = record.exceptionItemNo
}

function toggleChecked(exceptionItemNo: string) {
  if (!usesDevelopmentPreview.value || modalOpen.value || !visibleRecords.value.some((item) => item.exceptionItemNo === exceptionItemNo)) return
  checkedItemNos.value = checkedItemNos.value.includes(exceptionItemNo)
    ? checkedItemNos.value.filter((no) => no !== exceptionItemNo)
    : [...checkedItemNos.value, exceptionItemNo]
  selectedItemNo.value = checkedItemNos.value.at(-1) ?? ''
}

function toggleAllVisible() {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  checkedItemNos.value = allVisibleChecked.value ? [] : visibleRecords.value.map((record) => record.exceptionItemNo)
  selectedItemNo.value = checkedItemNos.value.length === 1 ? checkedItemNos.value[0] : ''
}

function emptyDraft(): ExceptionItem {
  const now = nowText()
  return { exceptionItemNo: '', excepReason: '', creator: simulatedActor, createDate: now, reviser: simulatedActor, reviseDate: now }
}

function beginEditor(mode: EditorMode) {
  if (!usesDevelopmentPreview.value || modalOpen.value) return
  const source = mode === 'add' ? null : singleTarget.value
  if ((mode === 'edit' || mode === 'copy') && !source) return
  editorMode.value = mode
  editorTarget.value = source ? { ...source } : null
  editorError.value = ''
  applyEnabled.value = false
  Object.assign(editor, emptyDraft(), source ? {
    exceptionItemNo: source.exceptionItemNo,
    excepReason: source.excepReason,
    creator: mode === 'edit' ? source.creator : simulatedActor,
    createDate: mode === 'edit' ? source.createDate : nowText(),
    reviser: mode === 'edit' ? simulatedActor : simulatedActor,
    reviseDate: nowText(),
  } : {})
  editorOpen.value = true
}

function markDirty() {
  applyEnabled.value = true
  editorError.value = ''
}

function validateEditor() {
  const exceptionItemNo = editor.exceptionItemNo.trim()
  const excepReason = editor.excepReason.trim()
  if (!exceptionItemNo) return '請輸入 ExceptionItemNo。'
  if (exceptionItemNo.length !== 1 || !/^\d$/.test(exceptionItemNo)) return 'ExceptionItemNo 必須是一個數字字元。'
  if (!excepReason) return '請輸入 ExceptionReason。'
  if (excepReason.length > 50) return 'ExceptionReason 最長 50 個字元。'
  if (records.value.some((record) => record.exceptionItemNo === exceptionItemNo
    && !(editorMode.value === 'edit' && record.exceptionItemNo === selectedItemNo.value))) return 'ExceptionItemNo 已存在。'
  return ''
}

function saveDefinition(closeAfterSave: boolean) {
  if (!usesDevelopmentPreview.value || !editorOpen.value) return
  if (editorMode.value !== 'add' && (!editorTarget.value || !singleTarget.value || !sameSnapshot(editorTarget.value, singleTarget.value))) {
    editorError.value = '操作目標已變更，請重新選取。'; return
  }
  editorError.value = validateEditor()
  if (editorError.value) return
  const exceptionItemNo = editor.exceptionItemNo.trim()
  const excepReason = editor.excepReason.trim()
  const timestamp = nowText()

  if (editorMode.value === 'edit') {
    const record = visibleRecords.value.find((item) => item.exceptionItemNo === editorTarget.value?.exceptionItemNo)
    if (!record) {
      editorError.value = '找不到目前選取項目，請重新載入。'
      return
    }
    record.excepReason = excepReason
    record.reviser = simulatedActor
    record.reviseDate = timestamp
    pageMessage.value = `已模擬修改代碼 ${record.exceptionItemNo} 的說明。`
  } else {
    const newRecord: ExceptionItem = {
      exceptionItemNo, excepReason, creator: simulatedActor, createDate: timestamp,
      reviser: simulatedActor, reviseDate: timestamp,
    }
    records.value.push(newRecord)
    pageMessage.value = `${editorMode.value === 'copy' ? '已模擬複製' : '已模擬新增'}除外工時項目 ${exceptionItemNo}。`
  }

  selectedItemNo.value = exceptionItemNo
  checkedItemNos.value = []
  const saved = visibleRecords.value.find((record) => record.exceptionItemNo === exceptionItemNo)
  editorTarget.value = saved ? { ...saved } : null
  if (!closeAfterSave) editorMode.value = 'edit'
  applyEnabled.value = false
  if (closeAfterSave) closeEditor()
}

function openDelete() {
  if (!usesDevelopmentPreview.value || modalOpen.value || !selectedTargetNos.value.length) return
  deleteTargets.value = visibleRecords.value.filter((row) => selectedTargetNos.value.includes(row.exceptionItemNo)).map((row) => ({ ...row }))
  if (deleteTargets.value.length) deleteOpen.value = true
}

function deleteSelected() {
  if (!usesDevelopmentPreview.value || !deleteOpen.value || !deleteTargets.value.length) return
  const expected = deleteTargets.value.map((row) => row.exceptionItemNo).sort()
  const selected = [...selectedTargetNos.value].sort()
  if (JSON.stringify(expected) !== JSON.stringify(selected) || deleteTargets.value.some((snapshot) => !visibleRecords.value.some((row) => sameSnapshot(row, snapshot)))) {
    deleteOpen.value = false; deleteTargets.value = []; pageMessage.value = '操作目標已變更，請重新選取。'; return
  }
  const deleting = expected
  records.value = records.value.filter((record) => !deleting.includes(record.exceptionItemNo))
  checkedItemNos.value = []
  selectedItemNo.value = ''
  pageMessage.value = `已模擬刪除 ${deleting.length} 筆除外工時項目。來源 Form 逐筆呼叫刪除服務，遇首筆失敗即停止；本 DEV 樣例不連正式資料。`
  deleteOpen.value = false
  deleteTargets.value = []
}

function closeEditor() {
  editorOpen.value = false
  editorTarget.value = null
  editorError.value = ''
  applyEnabled.value = false
}
watch(usesDevelopmentPreview, (enabled) => {
  if (!enabled) {
    records.value = seedRecords.map((row) => ({ ...row })); selectedItemNo.value = '1'; checkedItemNos.value = []
    editorOpen.value = false; deleteOpen.value = false; editorError.value = ''; applyEnabled.value = false
    editorTarget.value = null; deleteTargets.value = []
    editorMode.value = 'add'; Object.assign(editor, emptyDraft())
    pageMessage.value = '資料來自本機 DEV 合成範例；所有變更只保留於目前頁面記憶體。'
  }
}, { flush: 'sync' })
</script>

<template>
  <main class="exception-page">
    <template v-if="usesDevelopmentPreview">
    <div :inert="modalOpen">
    <header class="page-header">
      <div><p class="eyebrow">USR / UR103</p><h1>除外工時項目基本資料 <span>USER EXCEPTION ITEM</span></h1><p class="subtitle">管理工時例外項目代碼與說明</p></div>
      <button class="close-button" type="button" @click="emit('close')">關閉</button>
    </header>

    <div class="dev-banner"><strong>DEV 假資料</strong><span>本頁不呼叫 API；建立、修改、複製及刪除只作用於目前頁面記憶體。</span></div>

    <section class="toolbar">
      <p class="list-caption">除外工時代碼定義</p>
      <div class="toolbar-actions">
        <button class="primary" type="button" @click="beginEditor('add')">新增</button>
        <button type="button" :disabled="!singleTarget" @click="beginEditor('edit')">修改</button>
        <button type="button" :disabled="!singleTarget" @click="beginEditor('copy')">複製</button>
        <button class="danger" type="button" :disabled="!selectedTargetNos.length" @click="openDelete">刪除</button>
      </div>
    </section>

    <p class="page-message" role="status">{{ pageMessage }}</p>

    <section class="workspace">
      <div class="table-card">
        <div class="table-heading"><h2>項目清單</h2><span>{{ visibleRecords.length }} 筆</span></div>
        <div class="table-scroll">
          <table>
            <thead><tr><th class="check-cell"><input type="checkbox" :checked="allVisibleChecked" aria-label="全選目前清單" @change="toggleAllVisible" /></th><th>ExceptionItemNo</th><th>ExceptionReason</th><th>Creator</th><th>CreateDate</th><th>Reviser</th><th>ReviseDate</th></tr></thead>
            <tbody>
              <tr v-for="record in visibleRecords" :key="record.exceptionItemNo" :class="{ selected: selectedItemNo === record.exceptionItemNo }" @click="selectRecord(record)">
                <td class="check-cell" @click.stop><input type="checkbox" :checked="checkedItemNos.includes(record.exceptionItemNo)" :aria-label="`選取代碼 ${record.exceptionItemNo}`" @change="toggleChecked(record.exceptionItemNo)" /></td>
                <td class="code-cell">{{ record.exceptionItemNo }}</td><td>{{ record.excepReason }}</td><td>{{ record.creator }}</td><td>{{ record.createDate }}</td><td>{{ record.reviser }}</td><td>{{ record.reviseDate }}</td>
              </tr>
              <tr v-if="visibleRecords.length === 0"><td colspan="7" class="empty-cell">沒有符合的項目。</td></tr>
            </tbody>
          </table>
        </div>
      </div>

      <aside v-if="selectedItem" class="detail-card">
        <div class="detail-heading"><div><p class="eyebrow">項目明細</p><h2>{{ selectedItem.excepReason }}</h2></div><span class="code-badge">{{ selectedItem.exceptionItemNo }}</span></div>
        <dl>
          <div><dt>ExceptionItemNo</dt><dd>{{ selectedItem.exceptionItemNo }}</dd></div>
          <div><dt>ExceptionReason</dt><dd>{{ selectedItem.excepReason }}</dd></div>
          <div><dt>Creator / CreateDate</dt><dd>{{ selectedItem.creator }}<small>{{ selectedItem.createDate }}</small></dd></div>
          <div><dt>Reviser / ReviseDate</dt><dd>{{ selectedItem.reviser }}<small>{{ selectedItem.reviseDate }}</small></dd></div>
        </dl>
        <p class="detail-note">WinForms 顯示建立與修改資訊；目前所見程式碼未提供狀態核准欄位。</p>
      </aside>
      <aside v-else class="detail-card empty-detail">選取項目以檢視明細。</aside>
    </section>

    </div>
    <div v-if="editorOpen" class="overlay" @click.self="closeEditor">
      <section class="dialog" role="dialog" aria-modal="true" :aria-label="editorTitle">
        <header class="dialog-header"><div><p class="eyebrow">UR103</p><h2>{{ editorTitle }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="closeEditor">×</button></header>
        <fieldset class="form-fieldset"><legend>ExceptionItem</legend>
          <label>ExceptionItemNo <input v-model="editor.exceptionItemNo" :readonly="editorMode === 'edit'" maxlength="1" inputmode="numeric" autocomplete="off" @input="markDirty" @blur="editor.exceptionItemNo = editor.exceptionItemNo.trim().toLocaleUpperCase()" /></label>
          <label>ExceptionReason <input v-model="editor.excepReason" maxlength="50" @input="markDirty" @blur="editor.excepReason = editor.excepReason.trim()" /></label>
          <div class="audit-grid"><label>Creator <input :value="editor.creator" readonly /></label><label>CreateDate <input :value="editor.createDate" readonly /></label><label>Reviser <input :value="editor.reviser" readonly /></label><label>ReviseDate <input :value="editor.reviseDate" readonly /></label></div>
        </fieldset>
        <p v-if="editorError" class="error-message">{{ editorError }}</p>
        <footer class="dialog-footer"><button type="button" @click="closeEditor">關閉</button><button type="button" :disabled="!applyEnabled" @click="saveDefinition(false)">Apply</button><button class="primary" type="button" @click="saveDefinition(true)">Confirm</button></footer>
      </section>
    </div>

    <div v-if="deleteOpen" class="overlay" @click.self="deleteOpen = false">
      <section class="dialog compact-dialog" role="alertdialog" aria-modal="true" aria-label="確認刪除除外工時項目">
        <header class="dialog-header"><div><p class="eyebrow">刪除確認</p><h2>刪除選取項目？</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="deleteOpen = false">×</button></header>
        <p>選取 {{ deleteTargets.length }} 筆：{{ deleteTargets.map((row) => `${row.exceptionItemNo} ${row.excepReason}`).join('、') }}。來源會逐筆呼叫刪除 Service，第一筆失敗後停止；已成功的項目不會回復。</p>
        <footer class="dialog-footer"><button type="button" @click="deleteOpen = false">取消</button><button class="danger" type="button" @click="deleteSelected">確認刪除</button></footer>
      </section>
    </div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </main>
</template>

<style scoped>
.exception-page{height:100%;min-height:0;overflow:auto;padding:24px 28px 32px;background:#f4f6f9;color:#1e293b;font-family:inherit}.page-header,.toolbar,.toolbar-actions,.table-heading,.detail-heading,.dialog-header,.dialog-footer{display:flex;align-items:center;justify-content:space-between;gap:12px}.page-header{margin-bottom:16px}.eyebrow{margin:0 0 5px;color:#64748b;font-size:11px;font-weight:700;letter-spacing:.1em;text-transform:uppercase}.page-header h1{margin:0;font-size:24px}.page-header h1 span{margin-left:8px;color:#64748b;font-size:13px;font-weight:600}.subtitle{margin:5px 0 0;color:#64748b;font-size:13px}.close-button,.toolbar button,.dialog button{border:1px solid #cbd5e1;border-radius:6px;background:#fff;color:#334155;padding:8px 12px;font:inherit;font-size:13px;cursor:pointer}.toolbar button:disabled,.dialog button:disabled{cursor:not-allowed;opacity:.45}.close-button:hover,.toolbar button:hover:not(:disabled),.dialog button:hover:not(:disabled){background:#f1f5f9}.dev-banner{display:flex;align-items:center;gap:10px;margin-bottom:16px;padding:10px 13px;border:1px solid #f6d27d;border-radius:7px;background:#fffbeb;color:#765311;font-size:12px}.dev-banner strong{padding:3px 7px;border-radius:4px;background:#fef0c2}.toolbar{align-items:flex-end;margin-bottom:9px}.search-field{display:grid;gap:5px;min-width:280px;color:#475569;font-size:12px;font-weight:600}.search-field input,.form-fieldset input{width:100%;box-sizing:border-box;border:1px solid #cbd5e1;border-radius:5px;background:#fff;padding:8px 9px;color:#1e293b;font:inherit;font-size:13px}.toolbar-actions{justify-content:flex-end;flex-wrap:wrap}.toolbar .primary,.dialog .primary{border-color:#2563eb;background:#2563eb;color:#fff}.toolbar .primary:hover,.dialog .primary:hover{background:#1d4ed8}.toolbar .danger,.dialog .danger{border-color:#dc2626;background:#fff;color:#b91c1c}.page-message{min-height:18px;margin:0 0 12px;color:#64748b;font-size:12px}.workspace{display:grid;grid-template-columns:minmax(0,1.5fr) minmax(300px,.8fr);gap:16px;align-items:start}.table-card,.detail-card{overflow:hidden;border:1px solid #dbe2ea;border-radius:8px;background:#fff;box-shadow:0 1px 2px #0f172a0a}.table-heading{padding:13px 15px;border-bottom:1px solid #e2e8f0}.table-heading h2,.detail-heading h2{margin:0;font-size:15px}.table-heading span{color:#64748b;font-size:12px}.table-scroll{overflow:auto}table{width:100%;border-collapse:collapse;font-size:12px}th,td{padding:10px 9px;border-bottom:1px solid #eef2f6;text-align:left;white-space:nowrap}th{background:#f8fafc;color:#64748b;font-size:11px;font-weight:700}tbody tr{cursor:pointer}tbody tr:hover,tbody tr.selected{background:#eff6ff}.check-cell{width:30px;text-align:center}input[type=checkbox]{accent-color:#2563eb}.code-cell{font-weight:700;color:#1d4ed8}.empty-cell{text-align:center;color:#94a3b8;padding:30px}.detail-card{padding:15px}.detail-heading{align-items:flex-start;margin-bottom:12px}.detail-heading h2{font-size:17px}.code-badge{border-radius:6px;background:#dbeafe;color:#1d4ed8;padding:5px 9px;font-size:12px;font-weight:700}.detail-card dl{display:grid;margin:0}.detail-card dl>div{display:grid;grid-template-columns:125px 1fr;gap:8px;padding:9px 0;border-bottom:1px solid #f1f5f9;font-size:12px}.detail-card dt{color:#64748b}.detail-card dd{margin:0;font-weight:600}.detail-card small{display:block;margin-top:3px;color:#94a3b8;font-size:10px;font-weight:400}.detail-note{margin:13px 0 0;color:#64748b;font-size:11px;line-height:1.5}.empty-detail{display:grid;min-height:160px;place-items:center;color:#94a3b8;font-size:13px}.overlay{position:fixed;z-index:1000;inset:0;display:grid;place-items:center;overflow:auto;padding:20px;background:#0f172a70}.dialog{width:min(100%,560px);max-height:92vh;overflow:auto;border-radius:10px;background:#fff;padding:20px;box-shadow:0 20px 60px #0f172a40}.compact-dialog{width:min(100%,460px)}.dialog-header{margin-bottom:15px}.dialog-header h2{margin:0;font-size:19px}.icon-button{width:32px;height:32px;padding:0!important;font-size:22px!important}.form-fieldset{display:grid;gap:13px;margin:0;padding:15px;border:1px solid #dbe2ea;border-radius:7px}.form-fieldset legend{padding:0 6px;color:#475569;font-size:12px;font-weight:700}.form-fieldset>label,.audit-grid label{display:grid;gap:6px;color:#475569;font-size:12px;font-weight:600}.form-fieldset input[readonly]{background:#f8fafc;color:#64748b}.audit-grid{display:grid;grid-template-columns:1fr 1fr;gap:10px}.dialog-footer{justify-content:flex-end;margin-top:17px;padding-top:13px;border-top:1px solid #eef2f6}.error-message{margin:12px 0 0;color:#b91c1c;font-size:12px}.compact-dialog>p{color:#64748b;font-size:12px;line-height:1.6}
.list-caption{margin:0;color:#475569;font-size:13px;font-weight:600}
@media(max-width:950px){.workspace{grid-template-columns:1fr}.toolbar{align-items:stretch;flex-direction:column}.toolbar-actions{justify-content:flex-start}}
@media(max-width:620px){.exception-page{padding:16px}.page-header h1{font-size:20px}.toolbar-actions{display:grid;grid-template-columns:repeat(2,minmax(0,1fr))}.toolbar-actions button{width:100%}.search-field{min-width:0}.audit-grid{grid-template-columns:1fr}.detail-card dl>div{grid-template-columns:110px 1fr}}
</style>

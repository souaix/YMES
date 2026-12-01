<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

type Mode = 'lot' | 'packing'
type PackLevel = { no: string; name: string; opNo: string; packType: number }
type PackRecord = { mo: string; lotNo: string; pkgQty: number; levels: PackLevel[]; createDate: Date; reviseDate: Date }
type RuleLevel = { level: number; name: string; qty: number; unit: string }
type MutableNode = { key: string; packingNo: string; mo: string; level: number; levelName: string; packQty: number; lotQty: number; packType: number; position: string; childKeys: Set<string>; children: Map<string, MutableNode> }
type TreeNode = Omit<MutableNode, 'childKeys' | 'children'> & { children: TreeNode[] }
type FlatRow = TreeNode & { depth: number; hasChildren: boolean }

const emit = defineEmits<{ close: [] }>()
const p = (value: number) => String(value).padStart(2, '0')
function dateAt(dayOffset: number, hour: number, minute: number) {
  const date = new Date()
  date.setDate(date.getDate() + dayOffset)
  date.setHours(hour, minute, 0, 0)
  return date
}
function toLocalInput(date: Date) { return `${date.getFullYear()}-${p(date.getMonth() + 1)}-${p(date.getDate())}T${p(date.getHours())}:${p(date.getMinutes())}:${p(date.getSeconds())}` }
const initialStart = dateAt(-7, 0, 0)
const initialEnd = dateAt(0, 23, 59)
initialEnd.setSeconds(59)
const filters = reactive({ moNo: '', mode: 'lot' as Mode, level: 0, lotPrefix: '', packingPrefix: '', useLotPrefix: false, usePackingPrefix: false, useDate: false, startDate: toLocalInput(initialStart), endDate: toLocalInput(initialEnd) })

const rulesByMo: Record<string, RuleLevel[]> = {
  'MO-2612018': [
    { level: 1, name: '內盒', qty: 24, unit: 'PCS' }, { level: 2, name: '外箱', qty: 3, unit: 'BOX' }, { level: 3, name: '棧板', qty: 8, unit: 'CTN' },
  ],
  'MO-2612019': [
    { level: 1, name: '防靜電袋', qty: 50, unit: 'PCS' }, { level: 2, name: '紙箱', qty: 10, unit: 'BAG' },
  ],
}
const packRecords: PackRecord[] = [
  { mo: 'MO-2612018', lotNo: 'LOT-AX-0101', pkgQty: 24, levels: [{ no: 'BX-AX-001', name: '內盒', opNo: 'OP-PK1', packType: 1 }, { no: 'CT-AX-001', name: '外箱', opNo: 'OP-PK2', packType: 0 }, { no: 'PL-AX-001', name: '棧板', opNo: 'OP-PK3', packType: 0 }], createDate: dateAt(-5, 9, 10), reviseDate: dateAt(-1, 13, 20) },
  { mo: 'MO-2612018', lotNo: 'LOT-AX-0102', pkgQty: 26, levels: [{ no: 'BX-AX-001', name: '內盒', opNo: 'OP-PK1', packType: 1 }, { no: 'CT-AX-001', name: '外箱', opNo: 'OP-PK2', packType: 0 }, { no: 'PL-AX-001', name: '棧板', opNo: 'OP-PK3', packType: 0 }], createDate: dateAt(-5, 9, 25), reviseDate: dateAt(-1, 13, 22) },
  { mo: 'MO-2612018', lotNo: 'LOT-AX-0103', pkgQty: 40, levels: [{ no: 'BX-AX-002', name: '內盒', opNo: 'OP-PK1', packType: 1 }, { no: 'CT-AX-001', name: '外箱', opNo: 'OP-PK2', packType: 0 }, { no: 'PL-AX-001', name: '棧板', opNo: 'OP-PK3', packType: 0 }], createDate: dateAt(-4, 10, 5), reviseDate: dateAt(-1, 14, 2) },
  { mo: 'MO-2612018', lotNo: 'LOT-AX-0104', pkgQty: 20, levels: [{ no: 'BX-AX-003', name: '內盒', opNo: 'OP-PK1', packType: 1 }, { no: 'CT-AX-002', name: '外箱', opNo: 'OP-PK2', packType: 0 }, { no: 'PL-AX-002', name: '棧板', opNo: 'OP-PK3', packType: 0 }], createDate: dateAt(-3, 10, 20), reviseDate: dateAt(0, 8, 45) },
  { mo: 'MO-2612018', lotNo: 'LOT-AX-0105', pkgQty: 22, levels: [{ no: 'BX-AX-004', name: '內盒', opNo: 'OP-PK1', packType: 1 }, { no: 'CT-AX-002', name: '外箱', opNo: 'OP-PK2', packType: 0 }, { no: 'PL-AX-002', name: '棧板', opNo: 'OP-PK3', packType: 0 }], createDate: dateAt(-3, 10, 35), reviseDate: dateAt(0, 8, 55) },
  { mo: 'MO-2612019', lotNo: 'LOT-BX-0201', pkgQty: 45, levels: [{ no: 'BG-BX-001', name: '防靜電袋', opNo: 'OP-PK4', packType: 1 }, { no: 'CT-BX-001', name: '紙箱', opNo: 'OP-PK5', packType: 0 }], createDate: dateAt(-2, 11, 15), reviseDate: dateAt(0, 9, 5) },
  { mo: 'MO-2612019', lotNo: 'LOT-BX-0202', pkgQty: 48, levels: [{ no: 'BG-BX-002', name: '防靜電袋', opNo: 'OP-PK4', packType: 1 }, { no: 'CT-BX-001', name: '紙箱', opNo: 'OP-PK5', packType: 0 }], createDate: dateAt(-2, 11, 30), reviseDate: dateAt(0, 9, 10) },
]

const hasQueried = ref(false)
const resultTitle = ref('')
const resultMoNo = ref('')
const error = ref('')
const notice = ref('請輸入工單；Lot 模式直接依批號查詢，包裝號模式可先載入該工單的包裝層級。')
const availableLevels = ref<RuleLevel[]>([])
const roots = ref<TreeNode[]>([])
const expanded = ref(new Set<string>())
const showLevelDialog = ref(false)
const activeMoNo = computed(() => filters.moNo.trim().toUpperCase())
const flattenedRows = computed(() => {
  const result: FlatRow[] = []
  const visit = (nodes: TreeNode[], depth: number) => {
    for (const node of nodes) {
      result.push({ ...node, depth, hasChildren: node.children.length > 0 })
      if (node.children.length && expanded.value.has(node.key)) visit(node.children, depth + 1)
    }
  }
  visit(roots.value, 0)
  return result
})
const selectedLevel = computed(() => availableLevels.value.find((item) => item.level === filters.level))
const sampleMoNos = Object.keys(rulesByMo)

function openLevelPicker() {
  error.value = ''
  if (!activeMoNo.value) { error.value = '請先輸入工單，再載入包裝層級。'; return }
  availableLevels.value = rulesByMo[activeMoNo.value] ?? []
  if (!availableLevels.value.length) { error.value = '此工單沒有可用的包裝規則層級（DEV 合成資料）。'; return }
  showLevelDialog.value = true
}
function selectLevel(level: RuleLevel) {
  filters.level = level.level
  showLevelDialog.value = false
}
function newMutableNode(level: PackLevel, levelNo: number, moNo: string): MutableNode {
  return { key: `${moNo}:${levelNo}:${level.no}`, packingNo: level.no, mo: moNo, level: levelNo, levelName: level.name, packQty: 0, lotQty: 0, packType: level.packType, position: level.opNo, childKeys: new Set(), children: new Map() }
}
function freezeNode(node: MutableNode): TreeNode {
  return { key: node.key, packingNo: node.packingNo, mo: node.mo, level: node.level, levelName: node.levelName, packQty: node.children.size || 1, lotQty: node.lotQty, packType: node.packType, position: node.position, children: [...node.children.values()].map(freezeNode) }
}
function addPackRecord(rootsByKey: Map<string, MutableNode>, record: PackRecord, mode: Mode, selectedLevel: number) {
  const maxFound = record.levels.reduce((highest, level, index) => level.no ? index + 1 : highest, 0)
  const rootLevel = mode === 'lot' ? maxFound : selectedLevel
  if (rootLevel < 1 || !record.levels[rootLevel - 1]?.no) return
  let parent: MutableNode | undefined
  for (let levelNo = rootLevel; levelNo >= 1; levelNo--) {
    const level = record.levels[levelNo - 1]
    if (!level?.no) continue
    const nodeKey = `${record.mo}:${levelNo}:${level.no}`
    let node: MutableNode | undefined
    if (!parent) {
      node = rootsByKey.get(nodeKey)
      if (!node) { node = newMutableNode(level, levelNo, record.mo); rootsByKey.set(nodeKey, node) }
    } else {
      node = parent.children.get(nodeKey)
      if (!node) { node = newMutableNode(level, levelNo, record.mo); parent.children.set(nodeKey, node) }
    }
    node.lotQty += record.pkgQty
    parent = node
  }
  if (!parent) return
  const lotKey = `${record.mo}:0:${record.lotNo}`
  let lot = parent.children.get(lotKey)
  if (!lot) {
    lot = { key: lotKey, packingNo: record.lotNo, mo: record.mo, level: 0, levelName: '生產批', packQty: 1, lotQty: record.pkgQty, packType: -1, position: 'N/A', childKeys: new Set(), children: new Map() }
    parent.children.set(lotKey, lot)
  }
}
function runQuery() {
  error.value = ''
  const moNo = activeMoNo.value
  if (!moNo) { error.value = '工單不可空白。'; return }
  if (filters.mode === 'packing') {
    availableLevels.value = rulesByMo[moNo] ?? []
    if (!filters.level || !availableLevels.value.some((level) => level.level === filters.level)) { error.value = '依包裝號查詢時，請先載入並選擇包裝層級。'; return }
  }
  const start = new Date(filters.startDate)
  const end = new Date(filters.endDate)
  const sourceRows = packRecords.filter((record) => {
    if (record.mo !== moNo) return false
    if (filters.mode === 'lot' && filters.useLotPrefix && filters.lotPrefix && !record.lotNo.toUpperCase().startsWith(filters.lotPrefix.trim().toUpperCase())) return false
    if (filters.mode === 'packing') {
      const levelNo = record.levels[filters.level - 1]?.no ?? ''
      if (!levelNo) return false
      if (filters.usePackingPrefix && filters.packingPrefix && !levelNo.toUpperCase().startsWith(filters.packingPrefix.trim().toUpperCase())) return false
    }
    if (filters.useDate) {
      const dateToCheck = filters.mode === 'lot' ? record.createDate : record.reviseDate
      if (dateToCheck < start || dateToCheck > end) return false
    }
    return true
  })
  const rootsByKey = new Map<string, MutableNode>()
  for (const record of sourceRows) addPackRecord(rootsByKey, record, filters.mode, filters.level)
  roots.value = [...rootsByKey.values()].map(freezeNode)
  const nextExpanded = new Set<string>()
  if (filters.mode === 'lot') {
    const visit = (nodes: TreeNode[]) => nodes.forEach((node) => { if (node.children.length) { nextExpanded.add(node.key); visit(node.children) } })
    visit(roots.value)
  }
  expanded.value = nextExpanded
  resultTitle.value = filters.mode === 'lot' ? '工單包裝階層' : `L${filters.level} ${selectedLevel.value?.name ?? ''} 起始階層`
  resultMoNo.value = moNo
  hasQueried.value = true
  notice.value = `${filters.mode === 'lot' ? '依批號查詢' : `依 L${filters.level} ${selectedLevel.value?.name ?? '包裝層級'}查詢`}：${roots.value.length} 個起始包裝節點，${sourceRows.length} 筆合成批次。`
}
function toggleExpanded(key: string) {
  const next = new Set(expanded.value)
  if (next.has(key)) next.delete(key)
  else next.add(key)
  expanded.value = next
}
function toggleAll(expand: boolean) {
  const next = new Set<string>()
  if (expand) {
    const visit = (nodes: TreeNode[]) => nodes.forEach((node) => { if (node.children.length) { next.add(node.key); visit(node.children) } })
    visit(roots.value)
  }
  expanded.value = next
}
function updatePrefix(kind: 'lot' | 'packing', value: string) {
  if (kind === 'lot') { filters.lotPrefix = value; filters.useLotPrefix = Boolean(value) }
  else { filters.packingPrefix = value; filters.usePackingPrefix = Boolean(value) }
}
function clearPrefix(kind: 'lot' | 'packing') {
  if (kind === 'lot') { filters.lotPrefix = ''; filters.useLotPrefix = false }
  else { filters.packingPrefix = ''; filters.usePackingPrefix = false }
}
function formatQty(value: number) { return new Intl.NumberFormat('zh-TW', { maximumFractionDigits: 4 }).format(value) }
function formatDate(value: Date) { return value.toLocaleString('zh-TW', { hour12: false }) }
</script>

<template>
  <main class="rt308-page">
    <header class="page-header"><div><p class="eyebrow">RPT / RT308 · DEV PREVIEW</p><h1>包裝現況查詢</h1><p>依工單查看包裝階層、包裝數與所含生產批數量。</p></div><button class="quiet-button" type="button" @click="emit('close')">返回選單</button></header>

    <section class="filter-card" aria-label="查詢條件">
      <div class="filter-grid">
        <label class="field mo-field"><span>工單 MONo <b>*</b></span><input v-model="filters.moNo" list="rt308-mo-options" placeholder="輸入工單編號" autocomplete="off" @input="filters.level = 0" /><datalist id="rt308-mo-options"><option v-for="mo in sampleMoNos" :key="mo" :value="mo" /></datalist></label>
        <fieldset class="mode-field"><legend>查詢方式</legend><label><input v-model="filters.mode" type="radio" value="lot" @change="filters.level = 0" /> 依生產批號</label><label><input v-model="filters.mode" type="radio" value="packing" @change="filters.level = 0" /> 依包裝號</label></fieldset>
        <div v-if="filters.mode === 'packing'" class="field"><span>包裝層級 <b>*</b></span><div class="input-pair"><input :value="selectedLevel ? `L${selectedLevel.level} · ${selectedLevel.name}` : ''" readonly placeholder="載入後選擇" /><button type="button" @click="openLevelPicker">載入／選擇</button></div></div>
        <label v-if="filters.mode === 'lot'" class="field"><span><input v-model="filters.useLotPrefix" type="checkbox" @change="!filters.useLotPrefix ? clearPrefix('lot') : null" /> 批號前綴</span><input :value="filters.lotPrefix" placeholder="例如 LOT-AX" @input="updatePrefix('lot', ($event.target as HTMLInputElement).value)" /></label>
        <label v-else class="field"><span><input v-model="filters.usePackingPrefix" type="checkbox" @change="!filters.usePackingPrefix ? clearPrefix('packing') : null" /> 包裝號前綴</span><input :value="filters.packingPrefix" placeholder="例如 CT-AX" @input="updatePrefix('packing', ($event.target as HTMLInputElement).value)" /></label>
        <label class="field"><span><input v-model="filters.useDate" type="checkbox" /> 包裝日期</span><div class="date-pair"><input v-model="filters.startDate" type="datetime-local" step="1" :disabled="!filters.useDate" /><input v-model="filters.endDate" type="datetime-local" step="1" :disabled="!filters.useDate" /></div></label>
      </div>
      <div class="filter-footer"><p v-if="filters.mode === 'lot'">批號模式：批號前綴及日期（CreateDate）篩選；起始列自動展開全部層級。</p><p v-else>包裝號模式：依選定層級前綴及日期（ReviseDate）篩選；結果可手動展開。</p><button class="primary-button" type="button" @click="runQuery">查詢</button></div>
      <p v-if="error" class="error-message" role="alert">{{ error }}</p>
    </section>

    <div class="source-notice"><strong>DEV 合成資料</strong><span>所有工單、包裝編號、批號及數量皆為本機假資料；不連 Service 或資料庫。</span></div>
    <p class="status-line" aria-live="polite">{{ notice }}</p>

    <section v-if="hasQueried" class="result-card">
      <div class="result-header"><div><p class="eyebrow">PACKING HIERARCHY</p><h2>{{ resultTitle }}</h2><p>上次查詢結果 · 工單 {{ resultMoNo }}</p><p>包裝數量為直接子包裝／批號的 distinct 數；批次數量為 PkgQty 加總。</p></div><div class="tree-tools"><button type="button" @click="toggleAll(true)">全部展開</button><button type="button" @click="toggleAll(false)">全部收合</button></div></div>
      <div class="table-scroll"><table><thead><tr><th>包裝號／批號</th><th>工單</th><th>層級</th><th>層級名稱</th><th>包裝數 Cur_PackQty</th><th>批次數量 Cur_PackLotQty</th><th>包裝型態</th><th>作業站</th></tr></thead><tbody>
        <tr v-for="row in flattenedRows" :key="row.key" :class="{ 'lot-row': row.level === 0, 'root-row': row.depth === 0 }">
          <td><div class="tree-cell" :style="{ paddingLeft: `${row.depth * 1.15}rem` }"><button v-if="row.hasChildren" class="expand-button" type="button" :aria-label="expanded.has(row.key) ? '收合' : '展開'" @click="toggleExpanded(row.key)">{{ expanded.has(row.key) ? '▾' : '▸' }}</button><span v-else class="expand-spacer"></span><strong>{{ row.packingNo }}</strong></div></td>
          <td>{{ row.mo }}</td><td>{{ row.level === 0 ? 'Lot' : `L${row.level}` }}</td><td>{{ row.levelName }}</td><td class="number-cell">{{ formatQty(row.packQty) }}</td><td class="number-cell">{{ formatQty(row.lotQty) }}</td><td>{{ row.packType === -1 ? '生產批 (-1)' : row.packType }}</td><td>{{ row.position }}</td>
        </tr><tr v-if="!roots.length"><td colspan="8" class="empty-cell">沒有符合條件的包裝資料</td></tr></tbody></table></div>
      <footer class="result-footer"><span>{{ roots.length }} 個起始包裝，展開列 {{ flattenedRows.length }} 筆</span><span>Pack Type 沿來源值顯示，生產批固定為 -1</span></footer>
    </section>

    <div v-if="showLevelDialog" class="overlay" @click.self="showLevelDialog = false"><section class="dialog" role="dialog" aria-modal="true" aria-label="包裝層級"><header><div><p class="eyebrow">PACKING RULE</p><h2>{{ activeMoNo }} 可用包裝層級</h2><p>由工單產品包裝規則取得的 DEV 合成選項。</p></div><button class="icon-button" type="button" aria-label="關閉" @click="showLevelDialog = false">×</button></header><div class="level-list"><button v-for="level in availableLevels" :key="level.level" type="button" @click="selectLevel(level)"><strong>L{{ level.level }} · {{ level.name }}</strong><span>規則包裝數 {{ formatQty(level.qty) }} {{ level.unit }}</span></button></div><footer><button class="quiet-button" type="button" @click="showLevelDialog = false">取消</button></footer></section></div>
  </main>
</template>

<style scoped>
.rt308-page { --ink: #1c2a3a; --muted: #617287; --line: #dce5ee; --teal: #087e8b; max-width: 1500px; margin: 0 auto; padding: 1.25rem; color: var(--ink); }
.page-header, .result-header, .filter-footer, .dialog header, .dialog footer, .result-footer { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
.page-header { margin-bottom: 1rem; } .page-header h1 { margin: .2rem 0 .35rem; font-size: clamp(1.4rem, 2.2vw, 2rem); } .page-header p:not(.eyebrow), .result-header p:not(.eyebrow), .dialog header p:not(.eyebrow) { margin: .2rem 0; color: var(--muted); }
.eyebrow { margin: 0; color: var(--teal); font-size: .7rem; font-weight: 800; letter-spacing: .13em; }
.filter-card, .result-card { margin-bottom: 1rem; padding: 1rem; border: 1px solid var(--line); border-radius: 14px; background: #fff; box-shadow: 0 8px 24px #26374a0a; }
.filter-grid { display: grid; grid-template-columns: repeat(3, minmax(210px, 1fr)); gap: .9rem 1rem; } .field { display: grid; gap: .4rem; color: #33465c; font-size: .85rem; font-weight: 700; } .field > span { display: flex; align-items: center; gap: .4rem; } .field b { color: #c2413b; }
.field input:not([type=checkbox]), .date-pair input { width: 100%; min-width: 0; height: 38px; padding: .45rem .6rem; border: 1px solid #cbd6e1; border-radius: 7px; color: var(--ink); background: #fff; font: inherit; font-weight: 500; } .field input:disabled { color: #9ba9b8; background: #f4f6f8; }
.field input[type=checkbox], .mode-field input { accent-color: var(--teal); } .input-pair, .date-pair { display: flex; gap: .4rem; } .input-pair input { flex: 1; } .input-pair button, .tree-tools button { padding: 0 .7rem; border: 1px solid #cbd6e1; border-radius: 7px; background: #f6f9fb; color: #33465c; cursor: pointer; }
.mode-field { display: flex; align-items: center; gap: .9rem; min-width: 0; margin: 0; padding: .55rem .75rem .65rem; border: 1px solid var(--line); border-radius: 8px; color: #33465c; } .mode-field legend { padding: 0 .2rem; font-size: .8rem; font-weight: 700; } .mode-field label { display: flex; align-items: center; gap: .3rem; white-space: nowrap; font-size: .84rem; }
.filter-footer { margin-top: .95rem; padding-top: .8rem; border-top: 1px solid #edf1f5; } .filter-footer p, .status-line, .result-header p:not(.eyebrow), .result-footer { color: var(--muted); font-size: .82rem; } .primary-button, .quiet-button { min-height: 38px; padding: .55rem .9rem; border-radius: 8px; font: inherit; font-weight: 700; cursor: pointer; } .primary-button { border: 0; color: white; background: #087e8b; } .quiet-button { border: 1px solid var(--line); color: #41546a; background: white; } .error-message { margin: .7rem 0 0; color: #b42318; font-size: .86rem; } .status-line { margin: .2rem 0 .8rem; }
.source-notice { display: flex; gap: .7rem; align-items: baseline; margin: .7rem 0; padding: .65rem .8rem; border-left: 3px solid #d6a239; border-radius: 5px; background: #fff8e8; color: #70551e; font-size: .82rem; } .source-notice strong { flex: 0 0 auto; }
.result-header { align-items: center; margin-bottom: .8rem; } .result-header h2 { margin: .2rem 0; font-size: 1.1rem; } .tree-tools { display: flex; gap: .4rem; } .tree-tools button { min-height: 34px; }
.table-scroll { width: 100%; overflow: auto; border: 1px solid var(--line); border-radius: 8px; } table { width: 100%; border-collapse: separate; border-spacing: 0; white-space: nowrap; font-size: .82rem; } th { position: sticky; top: 0; z-index: 1; padding: .7rem .6rem; background: #edf3f7; color: #42566b; text-align: left; } td { padding: .55rem .6rem; border-top: 1px solid #e8edf2; } tbody tr:hover { background: #f6fafb; } .root-row { background: #f2f8f9; font-weight: 700; } .lot-row td { color: #526b80; } .number-cell { text-align: right; font-variant-numeric: tabular-nums; } .tree-cell { display: flex; align-items: center; gap: .35rem; } .expand-button, .icon-button { width: 26px; height: 26px; border: 1px solid #d4dfe8; border-radius: 6px; color: #456078; background: white; cursor: pointer; } .expand-spacer { width: 26px; height: 1px; flex: 0 0 auto; } .empty-cell { padding: 1.2rem; color: var(--muted); text-align: center; } .result-footer { justify-content: flex-start; gap: 1.2rem; margin-top: .65rem; }
.overlay { position: fixed; inset: 0; z-index: 50; display: grid; place-items: center; padding: 1rem; background: #14243580; } .dialog { display: flex; flex-direction: column; width: min(560px, 100%); max-height: min(82vh, 680px); padding: 1rem; border-radius: 14px; background: #fff; box-shadow: 0 24px 70px #14243540; } .dialog h2 { margin: .2rem 0; font-size: 1.2rem; } .icon-button { width: 34px; height: 34px; border-radius: 50%; font-size: 1.2rem; } .level-list { display: grid; gap: .45rem; margin: .8rem 0; overflow: auto; } .level-list button { display: flex; justify-content: space-between; gap: .8rem; padding: .8rem; border: 1px solid var(--line); border-radius: 8px; background: white; color: #33465c; text-align: left; cursor: pointer; } .level-list button:hover { border-color: #7db5bc; background: #f2fafb; } .level-list span { color: var(--muted); } .dialog footer { justify-content: flex-end; margin-top: .6rem; padding-top: .6rem; border-top: 1px solid #edf1f5; }
@media (max-width: 850px) { .filter-grid { grid-template-columns: repeat(2, minmax(190px, 1fr)); } }
@media (max-width: 560px) { .rt308-page { padding: .75rem; } .filter-grid { grid-template-columns: 1fr; } .page-header, .filter-footer, .result-header { align-items: flex-start; flex-direction: column; } .page-header .quiet-button { align-self: flex-end; } .date-pair { flex-direction: column; } }
</style>

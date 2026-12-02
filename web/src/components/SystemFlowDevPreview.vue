<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'

type Language = 'CHT' | 'EN' | 'CHS'
type NodeKind = 'function' | 'flow' | 'br'
type LinkRoute = 'Straight' | 'VH' | 'HV' | 'VHV' | 'HVH'
type ToolMode = 'select' | 'function' | 'flow' | 'br' | 'link'
type Mode = 'add' | 'edit' | 'copy'
type Labels = Record<Language, string>
type FlowNode = {
  id: string; kind: NodeKind; code: string; flowNo?: string; opNo?: string; brNo?: string
  labels: Labels; x: number; y: number; width: number; height: number
  fill: string; border: string; text: string; transparent: boolean
}
type FlowLink = { id: string; from: string; to: string; action: string; route: LinkRoute; color: string }
type FlowGroup = { id: string; label: string; members: string[]; color: string }
type FlowGraph = { nodes: FlowNode[]; links: FlowLink[]; groups: FlowGroup[] }
type FlowRow = {
  id: string; flowNo: string; flowName: string; flowOrder: number; description: string
  creator: string; createDate: string; reviser: string; reviseDate: string; dataStamp: number; graph: FlowGraph
}

const props = withDefaults(defineProps<{ currentUserNo?: string; developmentPreview?: boolean }>(), { developmentPreview: false })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const canvasWidth = 1000
const canvasHeight = 560
let serial = 0
const id = (prefix: string) => `${prefix}-${Date.now()}-${++serial}`
const clone = <T,>(value: T): T => JSON.parse(JSON.stringify(value)) as T
const labels = (cht: string, en: string, chs: string): Labels => ({ CHT: cht, EN: en, CHS: chs })

const functionCatalog = [
  { code: 'DEV-FUNC-01', name: labels('投入資料檢查', 'Input Validation', '投入资料检查') },
  { code: 'DEV-FUNC-02', name: labels('工單確認', 'Work Order Check', '工单确认') },
  { code: 'DEV-FUNC-03', name: labels('完成批次', 'Complete Lot', '完成批次') },
  { code: 'DEV-FUNC-04', name: labels('產生報表', 'Generate Report', '生成报表') },
]
const opCatalog = [
  { code: 'DEV-OP-10', name: '組裝站' },
  { code: 'DEV-OP-20', name: '包裝站' },
  { code: 'DEV-OP-30', name: '檢驗站' },
]
const businessRuleCatalog = [
  { code: 'DEV-BR-A', name: '批號狀態檢查' },
  { code: 'DEV-BR-B', name: '數量不得為零' },
  { code: 'DEV-BR-C', name: '檢驗結果合格' },
]

function functionNode(nodeId: string, code: string, x: number, y: number): FlowNode {
  const item = functionCatalog.find(value => value.code === code) ?? functionCatalog[0]
  return { id: nodeId, kind: 'function', code, labels: clone(item.name), x, y, width: 154, height: 76, fill: '#e7f2fb', border: '#3478a7', text: '#263d54', transparent: false }
}
function brNode(nodeId: string, opNo: string, brNo: string, x: number, y: number): FlowNode {
  const op = opCatalog.find(value => value.code === opNo)?.name ?? opNo
  return { id: nodeId, kind: 'br', code: brNo, opNo, brNo, labels: labels(`${op}\n${brNo}`, `${opNo}\n${brNo}`, `${op}\n${brNo}`), x, y, width: 170, height: 78, fill: '#fff3bd', border: '#967219', text: '#463714', transparent: false }
}
function flowNode(nodeId: string, flowNo: string, flowName: string, x: number, y: number): FlowNode {
  return { id: nodeId, kind: 'flow', code: flowNo, flowNo, labels: labels(flowName, flowNo, flowName), x, y, width: 158, height: 76, fill: '#ffead0', border: '#a35f17', text: '#533819', transparent: false }
}
const makeGraph = (nodes: FlowNode[] = [], links: FlowLink[] = [], groups: FlowGroup[] = []): FlowGraph => ({ nodes, links, groups })
const initialFlows: FlowRow[] = [
  {
    id: 'flow-demo-a', flowNo: 'FLOW-DEMO-A', flowName: 'DEV 樣例：組裝入站流程', flowOrder: 10,
    description: '合成流程圖，展示 Function、Business Rule、子流程與 AND 群組。', creator: 'DEV', createDate: '2026-12-01 09:10', reviser: 'DEV', reviseDate: '', dataStamp: 2,
    graph: makeGraph([
      functionNode('node-a1', 'DEV-FUNC-01', 76, 152),
      brNode('node-a2', 'DEV-OP-10', 'DEV-BR-A', 302, 152),
      functionNode('node-a3', 'DEV-FUNC-02', 544, 152),
      flowNode('node-a4', 'FLOW-DEMO-C', 'DEV 樣例：檢驗子流程', 544, 348),
      functionNode('node-a5', 'DEV-FUNC-03', 786, 348),
    ], [
      { id: 'edge-a1', from: 'node-a1', to: 'node-a2', action: 'ready', route: 'HV', color: '#53718c' },
      { id: 'edge-a2', from: 'node-a2', to: 'node-a3', action: 'pass', route: 'Straight', color: '#53718c' },
      { id: 'edge-a3', from: 'node-a3', to: 'node-a4', action: 'inspect', route: 'VH', color: '#53718c' },
      { id: 'edge-a4', from: 'node-a4', to: 'node-a5', action: 'done', route: 'Straight', color: '#53718c' },
    ], [{ id: 'group-a1', label: 'AND GROUP', members: ['node-a1', 'node-a2'], color: '#6b8eae' }]),
  },
  {
    id: 'flow-demo-b', flowNo: 'FLOW-DEMO-B', flowName: 'DEV 樣例：包裝流程', flowOrder: 20,
    description: '此筆資料只用於畫面互動預覽。', creator: 'DEV', createDate: '2026-12-01 10:30', reviser: '', reviseDate: '', dataStamp: 1,
    graph: makeGraph([
      functionNode('node-b1', 'DEV-FUNC-02', 100, 220),
      brNode('node-b2', 'DEV-OP-20', 'DEV-BR-B', 405, 220),
    ], [{ id: 'edge-b1', from: 'node-b1', to: 'node-b2', action: 'checked', route: 'VHV', color: '#53718c' }]),
  },
  {
    id: 'flow-demo-c', flowNo: 'FLOW-DEMO-C', flowName: 'DEV 樣例：檢驗子流程', flowOrder: 30,
    description: '由上層流程呼叫的合成子流程。', creator: 'DEV', createDate: '2026-12-01 11:45', reviser: '', reviseDate: '', dataStamp: 1,
    graph: makeGraph([
      brNode('node-c1', 'DEV-OP-30', 'DEV-BR-C', 160, 220),
      functionNode('node-c2', 'DEV-FUNC-04', 485, 220),
    ], [{ id: 'edge-c1', from: 'node-c1', to: 'node-c2', action: 'qualified', route: 'Straight', color: '#53718c' }]),
  },
]

const flows = ref<FlowRow[]>(clone(initialFlows))
const activeFlowId = ref('flow-demo-a')
const flowSearch = ref('')
const selectedFlowIds = ref<string[]>([])
const notice = ref('畫面只使用 DEV 合成資料；不呼叫 Service 或資料庫。')
const language = ref<Language>('CHT')
const flowDialogOpen = ref(false)
const flowDialogMode = ref<Mode>('add')
const flowDialogError = ref('')
const flowDraft = reactive({ fromFlowNo: '', flowNo: '', flowName: '', flowOrder: 99, description: '' })
const editingFlowId = ref('')
const deleteFlowOpen = ref(false)
const nestedFlowNo = ref('')

const visibleFlows = computed(() => flows.value
  .filter(row => !flowSearch.value.trim() || `${row.flowNo} ${row.flowName} ${row.description}`.toLocaleUpperCase().includes(flowSearch.value.trim().toLocaleUpperCase()))
  .sort((a, b) => a.flowNo.localeCompare(b.flowNo)))
const activeFlow = computed(() => flows.value.find(row => row.id === activeFlowId.value))
const currentFlowTargets = computed(() => {
  if (selectedFlowIds.value.length) return flows.value.filter(row => selectedFlowIds.value.includes(row.id))
  return flows.value.filter(row => row.id === activeFlowId.value)
})
const nestedFlow = computed(() => flows.value.find(row => row.flowNo === nestedFlowNo.value))

watch(flowSearch, () => {
  if (!visibleFlows.value.some(row => row.id === activeFlowId.value)) activeFlowId.value = visibleFlows.value[0]?.id ?? ''
  selectedFlowIds.value = []
}, { flush: 'sync' })

function selectFlow(row: FlowRow) { activeFlowId.value = row.id }
function toggleFlow(row: FlowRow) {
  activeFlowId.value = row.id
  selectedFlowIds.value = selectedFlowIds.value.includes(row.id) ? selectedFlowIds.value.filter(value => value !== row.id) : [...selectedFlowIds.value, row.id]
}
function openFlowDialog(mode: Mode, row?: FlowRow) {
  flowDialogMode.value = mode
  flowDialogError.value = ''
  editingFlowId.value = mode === 'edit' ? row?.id ?? '' : ''
  flowDraft.fromFlowNo = row?.flowNo ?? ''
  flowDraft.flowNo = mode === 'copy' && row ? `${row.flowNo}-COPY` : row?.flowNo ?? ''
  flowDraft.flowName = mode === 'copy' && row ? `${row.flowName} 複本` : row?.flowName ?? ''
  flowDraft.flowOrder = row?.flowOrder ?? 99
  flowDraft.description = row?.description ?? ''
  flowDialogOpen.value = true
}
function saveFlow() {
  const flowNo = flowDraft.flowNo.trim().toLocaleUpperCase()
  const flowName = flowDraft.flowName.trim()
  const flowOrder = Number(flowDraft.flowOrder)
  if (!flowNo || !flowName) { flowDialogError.value = 'FlowNo 與 FlowName 為必填。'; return }
  if (flowNo.includes(',')) { flowDialogError.value = 'FlowNo 不可包含逗號。'; return }
  if (!Number.isInteger(flowOrder) || flowOrder > 99) { flowDialogError.value = 'FlowOrder 必須是小於或等於 99 的整數。'; return }
  const duplicate = flows.value.some(row => row.flowNo === flowNo && row.id !== editingFlowId.value)
  if (duplicate) { flowDialogError.value = 'FlowNo 已存在。'; return }
  const now = '2026-12-02 DEV'
  if (flowDialogMode.value === 'edit') {
    const current = flows.value.find(row => row.id === editingFlowId.value)
    if (!current) return
    current.flowName = flowName; current.flowOrder = flowOrder; current.description = flowDraft.description.trim()
    current.reviser = 'DEV'; current.reviseDate = now; current.dataStamp += 1
    activeFlowId.value = current.id
    notice.value = `${flowNo} 的流程基本資料已在 DEV fixture 更新。`
  } else {
    const source = flowDialogMode.value === 'copy' ? flows.value.find(row => row.flowNo === flowDraft.fromFlowNo) : undefined
    const next: FlowRow = {
      id: id('flow'), flowNo, flowName, flowOrder, description: flowDraft.description.trim(), creator: 'DEV', createDate: now,
      reviser: '', reviseDate: '', dataStamp: 1,
      graph: source ? copyGraphForFlow(source.graph) : emptyGraph(),
    }
    flows.value = [...flows.value, next]
    activeFlowId.value = next.id
    notice.value = source ? `${flowNo} 已複製基本資料與節點圖至 DEV fixture。` : `${flowNo} 已新增至 DEV fixture。`
  }
  selectedFlowIds.value = []
  flowDialogOpen.value = false
}
function emptyGraph(): FlowGraph { return makeGraph() }
function copyGraphForFlow(source: FlowGraph): FlowGraph {
  const next = clone(source)
  const nodeIds = new Map(next.nodes.map(node => [node.id, id('node')]))
  const groupIds = new Map(next.groups.map(group => [group.id, id('group')]))
  next.nodes.forEach(node => { node.id = nodeIds.get(node.id) ?? id('node') })
  next.links.forEach(link => { link.id = id('edge'); link.from = nodeIds.get(link.from) ?? link.from; link.to = nodeIds.get(link.to) ?? link.to })
  next.groups.forEach(group => { group.id = groupIds.get(group.id) ?? id('group'); group.members = group.members.map(member => nodeIds.get(member) ?? member) })
  return next
}
function requestDeleteFlow() { if (currentFlowTargets.value.length) deleteFlowOpen.value = true }
function confirmDeleteFlow() {
  const targetIds = new Set(currentFlowTargets.value.map(row => row.id))
  const targetNos = new Set(currentFlowTargets.value.map(row => row.flowNo))
  flows.value = flows.value.filter(row => !targetIds.has(row.id))
  selectedFlowIds.value = []; deleteFlowOpen.value = false
  activeFlowId.value = visibleFlows.value.find(row => !targetIds.has(row.id))?.id ?? flows.value[0]?.id ?? ''
  const references = flows.value.reduce((count, row) => count + row.graph.nodes.filter(node => node.kind === 'flow' && targetNos.has(node.flowNo ?? '')).length, 0)
  notice.value = `已從 DEV fixture 刪除 ${targetNos.size} 個流程；${references ? `仍有 ${references} 個合成節點指向已刪流程。` : '沒有留存的子流程引用。'}`
}
function openNestedFlow(node: FlowNode) { if (node.kind === 'flow' && node.flowNo) nestedFlowNo.value = node.flowNo }

const graphEditorOpen = ref(false)
const graphFlowId = ref('')
const graphFlowNo = computed(() => flows.value.find(row => row.id === graphFlowId.value)?.flowNo ?? '')
const graph = ref<FlowGraph>(emptyGraph())
const toolMode = ref<ToolMode>('select')
const selectedNodeIds = ref<string[]>([])
const selectedGroupId = ref('')
const selectedLinkId = ref('')
const linkOriginId = ref('')
const newLinkRoute = ref<LinkRoute>('Straight')
const linkDraft = reactive({ action: '', route: 'Straight' as LinkRoute, color: '#53718c' })
const nodeDialogOpen = ref(false)
const nodeDialogMode = ref<Mode>('add')
const nodeDialogError = ref('')
const editingNodeId = ref('')
const selectedFunctionCodes = ref<string[]>([])
const selectedOpCodes = ref<string[]>([])
const selectedRuleCodes = ref<string[]>([])
const selectedFlowCodes = ref<string[]>([])
const nodeDraft = reactive({
  kind: 'function' as NodeKind, labels: labels('', '', ''), x: 300, y: 160,
  fill: '#e7f2fb', border: '#3478a7', text: '#263d54', transparent: false,
})
const editorSvg = ref<SVGSVGElement | null>(null)
const dragState = ref<{ startX: number; startY: number; base: Map<string, { x: number; y: number }> } | null>(null)

const selectedLink = computed(() => graph.value.links.find(link => link.id === selectedLinkId.value))
const availableFlowChoices = computed(() => flows.value.filter(row => row.flowNo !== graphFlowNo.value))
const selectedFlowLabel = computed(() => activeFlow.value ? `${activeFlow.value.flowNo} · ${activeFlow.value.flowName}` : '請選擇流程')

watch(selectedLink, link => {
  linkDraft.action = link?.action ?? ''; linkDraft.route = link?.route ?? 'Straight'; linkDraft.color = link?.color ?? '#53718c'
})
watch(selectedFunctionCodes, codes => {
  if (nodeDialogOpen.value && nodeDialogMode.value === 'add' && nodeDraft.kind === 'function' && codes.length) {
    const item = functionCatalog.find(value => value.code === codes[0])
    if (item) nodeDraft.labels = clone(item.name)
  }
})
watch([selectedOpCodes, selectedRuleCodes], () => {
  if (!nodeDialogOpen.value || nodeDialogMode.value !== 'add' || nodeDraft.kind !== 'br') return
  const op = opCatalog.find(value => value.code === selectedOpCodes.value[0])
  const rule = businessRuleCatalog.find(value => value.code === selectedRuleCodes.value[0])
  if (op && rule) nodeDraft.labels = labels(`${op.name}\n${rule.code}`, `${op.code}\n${rule.code}`, `${op.name}\n${rule.code}`)
})
watch(selectedFlowCodes, codes => {
  if (nodeDialogOpen.value && nodeDialogMode.value === 'add' && nodeDraft.kind === 'flow' && codes.length) {
    const item = flows.value.find(value => value.flowNo === codes[0])
    if (item) nodeDraft.labels = labels(item.flowName, item.flowNo, item.flowName)
  }
})

function openGraphEditor(row?: FlowRow) {
  const target = row ?? activeFlow.value
  if (!target) return
  graphFlowId.value = target.id
  graph.value = clone(target.graph)
  toolMode.value = 'select'; selectedNodeIds.value = []; selectedGroupId.value = ''; selectedLinkId.value = ''; linkOriginId.value = ''
  graphEditorOpen.value = true
}
function saveGraph() {
  const target = flows.value.find(row => row.id === graphFlowId.value)
  if (!target) return
  target.graph = clone(graph.value); target.reviser = 'DEV'; target.reviseDate = '2026-12-02 DEV'; target.dataStamp += 1
  graphEditorOpen.value = false; clearGraphSelection()
  notice.value = `${target.flowNo} 的節點、連線與版面已存入本頁 DEV fixture。`
}
function cancelGraphEditor() { graphEditorOpen.value = false; clearGraphSelection() }
function clearGraphSelection() { selectedNodeIds.value = []; selectedGroupId.value = ''; selectedLinkId.value = ''; linkOriginId.value = ''; dragState.value = null }
function setTool(mode: ToolMode) { toolMode.value = mode; linkOriginId.value = ''; if (mode !== 'link') selectedLinkId.value = '' }
function canvasPoint(event: PointerEvent | MouseEvent) {
  const svg = editorSvg.value
  const transform = svg?.getScreenCTM()?.inverse()
  if (!svg || !transform) return { x: 350, y: 170 }
  const point = svg.createSVGPoint()
  point.x = event.clientX; point.y = event.clientY
  const local = point.matrixTransform(transform)
  return { x: Math.max(12, Math.min(canvasWidth - 180, local.x)), y: Math.max(12, Math.min(canvasHeight - 100, local.y)) }
}
function handleCanvasClick(event: MouseEvent) {
  if (toolMode.value === 'function' || toolMode.value === 'flow' || toolMode.value === 'br') {
    const point = canvasPoint(event)
    openNodeDialog('add', toolMode.value, point.x, point.y)
    return
  }
  if (toolMode.value === 'select') clearGraphSelection()
}
function handleNodePointerDown(event: PointerEvent, node: FlowNode) {
  if (toolMode.value === 'link') {
    if (!linkOriginId.value) { linkOriginId.value = node.id; selectedNodeIds.value = [node.id]; notice.value = `已選連線起點 ${node.labels[language.value]}，再選一個節點。` }
    else if (linkOriginId.value === node.id) { linkOriginId.value = ''; selectedNodeIds.value = [] }
    else {
      graph.value.links.push({ id: id('edge'), from: linkOriginId.value, to: node.id, action: '', route: newLinkRoute.value, color: '#53718c' })
      notice.value = '已新增 DEV 合成連線；可選取連線設定 Action、路徑與顏色。'
      linkOriginId.value = ''; selectedNodeIds.value = []; selectedLinkId.value = graph.value.links.at(-1)?.id ?? ''
    }
    return
  }
  if (toolMode.value !== 'select') return
  if (event.ctrlKey || event.metaKey) {
    selectedNodeIds.value = selectedNodeIds.value.includes(node.id) ? selectedNodeIds.value.filter(value => value !== node.id) : [...selectedNodeIds.value, node.id]
  } else if (!selectedNodeIds.value.includes(node.id)) selectedNodeIds.value = [node.id]
  selectedGroupId.value = ''; selectedLinkId.value = ''
  const point = canvasPoint(event)
  const movingIds = selectedNodeIds.value.length ? selectedNodeIds.value : [node.id]
  dragState.value = { startX: point.x, startY: point.y, base: new Map(graph.value.nodes.filter(item => movingIds.includes(item.id)).map(item => [item.id, { x: item.x, y: item.y }])) }
}
function handleGroupPointerDown(event: PointerEvent, group: FlowGroup) {
  if (toolMode.value !== 'select') return
  selectedGroupId.value = group.id; selectedNodeIds.value = []; selectedLinkId.value = ''
  const point = canvasPoint(event)
  dragState.value = { startX: point.x, startY: point.y, base: new Map(graph.value.nodes.filter(node => group.members.includes(node.id)).map(node => [node.id, { x: node.x, y: node.y }])) }
}
function handlePointerMove(event: PointerEvent) {
  if (!usesDevelopmentPreview.value || !graphEditorOpen.value || !dragState.value) return
  const point = canvasPoint(event)
  const dx = point.x - dragState.value.startX; const dy = point.y - dragState.value.startY
  graph.value.nodes.forEach(node => {
    const base = dragState.value?.base.get(node.id)
    if (base) { node.x = Math.max(0, Math.min(canvasWidth - node.width, base.x + dx)); node.y = Math.max(0, Math.min(canvasHeight - node.height, base.y + dy)) }
  })
}
function handlePointerUp() { dragState.value = null }
onMounted(() => { window.addEventListener('pointermove', handlePointerMove); window.addEventListener('pointerup', handlePointerUp) })
onBeforeUnmount(() => { window.removeEventListener('pointermove', handlePointerMove); window.removeEventListener('pointerup', handlePointerUp) })

function openNodeDialog(mode: Mode, kind: NodeKind, x = 300, y = 160, node?: FlowNode) {
  nodeDialogMode.value = mode; nodeDialogError.value = ''; editingNodeId.value = mode === 'edit' ? node?.id ?? '' : ''
  nodeDraft.kind = kind; nodeDraft.x = node?.x ?? x; nodeDraft.y = node?.y ?? y
  nodeDraft.fill = node?.fill ?? (kind === 'br' ? '#fff3bd' : kind === 'flow' ? '#ffead0' : '#e7f2fb')
  nodeDraft.border = node?.border ?? (kind === 'br' ? '#967219' : kind === 'flow' ? '#a35f17' : '#3478a7')
  nodeDraft.text = node?.text ?? '#263d54'; nodeDraft.transparent = node?.transparent ?? false
  nodeDraft.labels = clone(node?.labels ?? labels('', '', ''))
  selectedFunctionCodes.value = node?.kind === 'function' ? [node.code] : []
  selectedOpCodes.value = node?.kind === 'br' && node.opNo ? [node.opNo] : []
  selectedRuleCodes.value = node?.kind === 'br' && node.brNo ? [node.brNo] : []
  selectedFlowCodes.value = node?.kind === 'flow' && node.flowNo ? [node.flowNo] : []
  nodeDialogOpen.value = true
}
function applyNodeDialog() {
  if (nodeDialogMode.value === 'edit') {
    const current = graph.value.nodes.find(node => node.id === editingNodeId.value)
    if (!current) return
    if (!nodeDraft.labels.CHT.trim()) { nodeDialogError.value = '繁體中文節點名稱不可空白。'; return }
    current.labels = clone(nodeDraft.labels); current.fill = nodeDraft.fill; current.border = nodeDraft.border; current.text = nodeDraft.text; current.transparent = nodeDraft.transparent
  } else {
    let items: FlowNode[] = []
    const codes = nodeDraft.kind === 'function' ? selectedFunctionCodes.value : nodeDraft.kind === 'flow' ? selectedFlowCodes.value : []
    if (nodeDraft.kind === 'function' && !codes.length) { nodeDialogError.value = '請選擇至少一個 Function。'; return }
    if (nodeDraft.kind === 'flow' && !codes.length) { nodeDialogError.value = '請選擇至少一個子流程。'; return }
    if (nodeDraft.kind === 'br' && (!selectedOpCodes.value.length || !selectedRuleCodes.value.length)) { nodeDialogError.value = '請選擇至少一個 OP 與 Business Rule。'; return }
    const offset = (index: number) => ({ x: Math.min(canvasWidth - 180, nodeDraft.x + (index % 3) * 176), y: Math.min(canvasHeight - 100, nodeDraft.y + Math.floor(index / 3) * 100) })
    if (nodeDraft.kind === 'function') {
      items = codes.map((code, index) => {
        const point = offset(index); const item = functionNode(id('node'), code, point.x, point.y)
        item.fill = nodeDraft.fill; item.border = nodeDraft.border; item.text = nodeDraft.text; item.transparent = nodeDraft.transparent
        return item
      })
    } else if (nodeDraft.kind === 'flow') {
      items = codes.map((flowNo, index) => {
        const point = offset(index); const item = flowNode(id('node'), flowNo, flows.value.find(row => row.flowNo === flowNo)?.flowName ?? flowNo, point.x, point.y)
        item.fill = nodeDraft.fill; item.border = nodeDraft.border; item.text = nodeDraft.text; item.transparent = nodeDraft.transparent
        return item
      })
    } else {
      let index = 0
      for (const opNo of selectedOpCodes.value) for (const brNo of selectedRuleCodes.value) {
        const point = offset(index++); const item = brNode(id('node'), opNo, brNo, point.x, point.y)
        item.fill = nodeDraft.fill; item.border = nodeDraft.border; item.text = nodeDraft.text; item.transparent = nodeDraft.transparent
        items.push(item)
      }
    }
    graph.value.nodes.push(...items)
    selectedNodeIds.value = items.map(node => node.id); selectedGroupId.value = ''; selectedLinkId.value = ''
    notice.value = `已新增 ${items.length} 個 DEV 合成 ${nodeDraft.kind === 'function' ? 'Function' : nodeDraft.kind === 'flow' ? 'Flow' : 'Business Rule'} 節點。`
  }
  nodeDialogOpen.value = false; nodeDialogError.value = ''; toolMode.value = 'select'
}
function createGroup() {
  if (selectedNodeIds.value.length < 2) { notice.value = 'AND 群組至少需要選取兩個節點。'; return }
  const alreadyGrouped = graph.value.groups.some(group => group.members.some(member => selectedNodeIds.value.includes(member)))
  if (alreadyGrouped) { notice.value = '已在群組中的節點需先移出或解除原群組。'; return }
  graph.value.groups.push({ id: id('group'), label: `AND GROUP ${graph.value.groups.length + 1}`, members: [...selectedNodeIds.value], color: '#6b8eae' })
  selectedGroupId.value = graph.value.groups.at(-1)?.id ?? ''; selectedNodeIds.value = []
  notice.value = '已建立 DEV 合成 AND 群組；拖曳群組框可一併移動成員。'
}
function deleteGraphSelection() {
  if (selectedLinkId.value) graph.value.links = graph.value.links.filter(link => link.id !== selectedLinkId.value)
  if (selectedNodeIds.value.length) {
    const removing = new Set(selectedNodeIds.value)
    graph.value.nodes = graph.value.nodes.filter(node => !removing.has(node.id))
    graph.value.links = graph.value.links.filter(link => !removing.has(link.from) && !removing.has(link.to))
    graph.value.groups = graph.value.groups.map(group => ({ ...group, members: group.members.filter(member => !removing.has(member)) })).filter(group => group.members.length > 1)
  }
  if (selectedGroupId.value) graph.value.groups = graph.value.groups.filter(group => group.id !== selectedGroupId.value)
  clearGraphSelection(); notice.value = '已移除所選 DEV 節點／連線／群組。'
}
function applyLinkDraft() {
  const link = selectedLink.value
  if (!link) return
  link.action = linkDraft.action.trim().toLocaleLowerCase(); link.route = linkDraft.route; link.color = linkDraft.color
  notice.value = '已更新所選 DEV 連線的 Action 與繪製樣式。'
}
function alignSelected(axis: 'x' | 'y') {
  const nodes = graph.value.nodes.filter(node => selectedNodeIds.value.includes(node.id))
  if (nodes.length < 2) { notice.value = '請至少選取兩個節點再對齊。'; return }
  const target = axis === 'x' ? Math.min(...nodes.map(node => node.x)) : Math.min(...nodes.map(node => node.y))
  nodes.forEach(node => { if (axis === 'x') node.x = target; else node.y = target })
}
function groupBounds(target: FlowGraph, group: FlowGroup) {
  const members = target.nodes.filter(node => group.members.includes(node.id))
  if (!members.length) return { x: 16, y: 16, width: 110, height: 80 }
  const left = Math.min(...members.map(node => node.x)); const top = Math.min(...members.map(node => node.y))
  const right = Math.max(...members.map(node => node.x + node.width)); const bottom = Math.max(...members.map(node => node.y + node.height))
  return { x: Math.max(4, left - 20), y: Math.max(4, top - 28), width: right - left + 40, height: bottom - top + 44 }
}
function nodeLabelLines(node: FlowNode) { return (node.labels[language.value] || node.code).split(/\r?\n/).slice(0, 3) }
function nodeClass(kind: NodeKind) { return `node-${kind}` }
function linkPath(target: FlowGraph, link: FlowLink) {
  const from = target.nodes.find(node => node.id === link.from); const to = target.nodes.find(node => node.id === link.to)
  if (!from || !to) return ''
  const x1 = from.x + from.width; const y1 = from.y + from.height / 2; const x2 = to.x; const y2 = to.y + to.height / 2
  const mx = (x1 + x2) / 2; const my = (y1 + y2) / 2
  if (link.route === 'VH') return `M ${x1} ${y1} L ${x1} ${my} L ${x2} ${my} L ${x2} ${y2}`
  if (link.route === 'HV') return `M ${x1} ${y1} L ${mx} ${y1} L ${mx} ${y2} L ${x2} ${y2}`
  if (link.route === 'VHV') return `M ${x1} ${y1} L ${x1} ${y1 + (y2 - y1) * 0.65} L ${x2} ${y1 + (y2 - y1) * 0.65} L ${x2} ${y2}`
  if (link.route === 'HVH') return `M ${x1} ${y1} L ${x1 + (x2 - x1) * 0.65} ${y1} L ${x1 + (x2 - x1) * 0.65} ${y2} L ${x2} ${y2}`
  return `M ${x1} ${y1} L ${x2} ${y2}`
}
function linkLabelPoint(target: FlowGraph, link: FlowLink) {
  const from = target.nodes.find(node => node.id === link.from); const to = target.nodes.find(node => node.id === link.to)
  return { x: from && to ? (from.x + from.width + to.x) / 2 : 0, y: from && to ? (from.y + from.height / 2 + to.y + to.height / 2) / 2 - 7 : 0 }
}
function openEditNode(node: FlowNode) { if (toolMode.value === 'select') openNodeDialog('edit', node.kind, node.x, node.y, node) }
function openLinkSettings(link: FlowLink) { selectedLinkId.value = link.id; selectedNodeIds.value = []; selectedGroupId.value = '' }
function resetPreview() {
  flows.value = clone(initialFlows); activeFlowId.value = 'flow-demo-a'; flowSearch.value = ''; selectedFlowIds.value = []
  language.value = 'CHT'; notice.value = '已還原 DEV 合成流程。'
}
watch([usesDevelopmentPreview, () => props.currentUserNo], () => {
  flowDialogOpen.value = false; deleteFlowOpen.value = false; graphEditorOpen.value = false; nodeDialogOpen.value = false; dragState.value = null
  flows.value = clone(initialFlows); serial = 0; flowSearch.value = ''; activeFlowId.value = ''; selectedFlowIds.value = []
  notice.value = '畫面只使用 DEV 合成資料；不呼叫 Service 或資料庫。'; language.value = 'CHT'
  flowDialogMode.value = 'add'; flowDialogError.value = ''; editingFlowId.value = ''; nestedFlowNo.value = ''
  Object.assign(flowDraft, { fromFlowNo: '', flowNo: '', flowName: '', flowOrder: 99, description: '' })
  graphFlowId.value = ''; graph.value = emptyGraph(); toolMode.value = 'select'; selectedNodeIds.value = []; selectedGroupId.value = ''; selectedLinkId.value = ''; linkOriginId.value = ''; newLinkRoute.value = 'Straight'
  Object.assign(linkDraft, { action: '', route: 'Straight', color: '#53718c' })
  nodeDialogMode.value = 'add'; nodeDialogError.value = ''; editingNodeId.value = ''; selectedFunctionCodes.value = []; selectedOpCodes.value = []; selectedRuleCodes.value = []; selectedFlowCodes.value = []
  Object.assign(nodeDraft, { kind: 'function', labels: labels('', '', ''), x: 300, y: 160, fill: '#e7f2fb', border: '#3478a7', text: '#263d54', transparent: false })
}, { flush: 'sync' })
</script>

<template>
  <section class="system-flow-page">
    <template v-if="usesDevelopmentPreview">
    <header class="page-heading">
      <div><div class="eyebrow">SYS / SYS FLOW / SS104</div><h1>系統建模</h1><p>維護流程主檔、節點、連線與巢狀子流程。</p></div>
      <div class="heading-actions"><span class="dev-pill">DEV 合成流程</span><button class="quiet-button" type="button" @click="emit('close')">關閉</button></div>
    </header>

    <section class="work-card">
      <div class="flow-toolbar">
        <label class="search-field">FlowNo／名稱<input v-model="flowSearch" class="text-input" type="search" placeholder="搜尋合成流程"></label>
        <label class="filter-field">預覽語系<select v-model="language" class="text-input"><option value="CHT">繁體中文</option><option value="EN">English</option><option value="CHS">简体中文</option></select></label>
        <div class="actions"><button class="primary-button" type="button" @click="openFlowDialog('add')">Add</button><button class="secondary-button" type="button" :disabled="!activeFlow" @click="openFlowDialog('edit', activeFlow)">Edit</button><button class="secondary-button" type="button" :disabled="!activeFlow" @click="openFlowDialog('copy', activeFlow)">Copy</button><button class="danger-button" type="button" :disabled="!currentFlowTargets.length" @click="requestDeleteFlow">Delete {{ selectedFlowIds.length || '' }}</button><button class="primary-button" type="button" :disabled="!activeFlow" @click="openGraphEditor()">Draw Flow</button></div>
      </div>

      <div class="flow-layout">
        <div class="list-panel">
          <div class="panel-title"><b>Flow Basis</b><span>{{ visibleFlows.length }} 筆・選取 {{ selectedFlowIds.length }} 筆</span></div>
          <div class="table-wrap"><table><thead><tr><th class="check-col"></th><th>FlowNo</th><th>FlowName</th><th>Order</th></tr></thead><tbody>
            <tr v-for="row in visibleFlows" :key="row.id" :class="{ active: row.id === activeFlowId }" @click="selectFlow(row)"><td class="check-col"><input :checked="selectedFlowIds.includes(row.id)" type="checkbox" :aria-label="`選取 ${row.flowNo}`" @click.stop="toggleFlow(row)"></td><td class="mono">{{ row.flowNo }}</td><td>{{ row.flowName }}</td><td>{{ row.flowOrder }}</td></tr>
            <tr v-if="!visibleFlows.length"><td colspan="4" class="empty-state">沒有符合的 DEV Flow。</td></tr>
          </tbody></table></div>
          <p class="scope-note">主檔欄位沿用 WinForms FlowNo、FlowName、FlowOrder、Description 與 audit；FlowNo 搜尋及 CRUD 都只讀寫本頁 fixture。</p>
        </div>

        <div class="detail-panel">
          <template v-if="activeFlow">
            <div class="panel-title"><div><b>{{ selectedFlowLabel }}</b><p>{{ activeFlow.description || '（無說明）' }}</p></div><span class="data-stamp">DataStamp {{ activeFlow.dataStamp }}</span></div>
            <div class="graph-preview">
              <svg viewBox="0 0 1000 560" role="img" :aria-label="`${activeFlow.flowNo} 合成流程圖`">
                <defs><marker id="flow-preview-arrow" markerWidth="8" markerHeight="8" refX="7" refY="3" orient="auto"><path d="M0,0 L0,6 L8,3 z" fill="#53718c" /></marker></defs>
                <g v-for="group in activeFlow.graph.groups" :key="group.id"><rect v-bind="groupBounds(activeFlow.graph, group)" rx="12" fill="#eaf1f766" :stroke="group.color" stroke-dasharray="7 5" stroke-width="2"/><text :x="groupBounds(activeFlow.graph, group).x + 9" :y="groupBounds(activeFlow.graph, group).y + 17" class="group-label">{{ group.label }}</text></g>
                <g v-for="link in activeFlow.graph.links" :key="link.id"><path :d="linkPath(activeFlow.graph, link)" fill="none" :stroke="link.color" stroke-width="2.5" marker-end="url(#flow-preview-arrow)"/><text v-if="link.action" v-bind="linkLabelPoint(activeFlow.graph, link)" class="link-label">{{ link.action }}</text></g>
                <g v-for="node in activeFlow.graph.nodes" :key="node.id" :class="nodeClass(node.kind)" @click.stop="openNestedFlow(node)">
                  <rect :x="node.x" :y="node.y" :width="node.width" :height="node.height" :rx="node.kind === 'br' ? 18 : 9" :fill="node.transparent ? 'transparent' : node.fill" :stroke="node.border" stroke-width="2" />
                  <text :x="node.x + node.width / 2" :y="node.y + node.height / 2 - (nodeLabelLines(node).length - 1) * 8" text-anchor="middle" :fill="node.text"><tspan v-for="(line, index) in nodeLabelLines(node)" :key="index" :x="node.x + node.width / 2" :dy="index ? '1.25em' : 0">{{ line }}</tspan></text>
                </g>
              </svg>
              <p v-if="!activeFlow.graph.nodes.length" class="empty-graph">目前流程沒有節點。</p>
            </div>
            <div class="audit-line"><span>建立：{{ activeFlow.creator }} · {{ activeFlow.createDate }}</span><span>修改：{{ activeFlow.reviser || '—' }} · {{ activeFlow.reviseDate || '—' }}</span><span>點選子流程節點可預覽其 fixture。</span></div>
          </template>
          <div v-else class="empty-detail">請選擇一個 Flow。</div>
        </div>
      </div>
      <div class="feedback" role="status">{{ notice }}</div>
      <div class="footer-actions"><button class="quiet-button" type="button" @click="resetPreview">還原 DEV 假資料</button><span>不載入 Oracle metadata、不寫入資料庫、不執行流程或 Service。</span></div>
    </section>

    <div v-if="flowDialogOpen" class="modal-backdrop" @click.self="flowDialogOpen = false"><section class="dialog" role="dialog" aria-modal="true" aria-labelledby="flow-editor-title">
      <header class="dialog-heading"><div><span class="section-kicker">FLOW BASIS</span><h2 id="flow-editor-title">{{ flowDialogMode === 'add' ? '新增流程' : flowDialogMode === 'edit' ? '修改流程' : '複製流程' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="flowDialogOpen = false">×</button></header>
      <div class="form-grid">
        <label v-if="flowDialogMode === 'copy'" class="field-label">來源 FlowNo<input class="text-input" :value="flowDraft.fromFlowNo" readonly></label>
        <label class="field-label">FlowNo<input v-model="flowDraft.flowNo" class="text-input" :readonly="flowDialogMode === 'edit'"></label>
        <label class="field-label">FlowName<input v-model="flowDraft.flowName" class="text-input"></label>
        <label class="field-label">FlowOrder<input v-model.number="flowDraft.flowOrder" class="text-input" type="number"></label>
        <label class="field-label full-width">Description<textarea v-model="flowDraft.description" class="text-input textarea" rows="3"></textarea></label>
      </div>
      <p v-if="flowDialogError" class="form-error" role="alert">{{ flowDialogError }}</p><p v-else class="form-hint">新增與複製只在 DEV fixture 建立；舊 Form 的 FlowOrder 檢查上限為 99。</p>
      <footer class="dialog-actions"><button class="quiet-button" type="button" @click="flowDialogOpen = false">取消</button><button class="secondary-button" type="button" @click="saveFlow">套用</button><button class="primary-button" type="button" @click="saveFlow">確認</button></footer>
    </section></div>

    <div v-if="deleteFlowOpen" class="modal-backdrop" @click.self="deleteFlowOpen = false"><section class="dialog" role="dialog" aria-modal="true"><span class="section-kicker">DELETE FLOW</span><h2>確認刪除 {{ currentFlowTargets.length }} 個流程？</h2><p class="form-hint">舊 WinForms 逐筆刪除；若中途失敗，先前刪除不會回復。DEV 以一次移除模擬。被其他流程引用時，舊來源沒有明確防護。</p><footer class="dialog-actions"><button class="quiet-button" type="button" @click="deleteFlowOpen = false">取消</button><button class="danger-button" type="button" @click="confirmDeleteFlow">確認刪除</button></footer></section></div>

    <div v-if="nestedFlow" class="modal-backdrop" @click.self="nestedFlowNo = ''"><section class="dialog nested-dialog" role="dialog" aria-modal="true"><header class="dialog-heading"><div><span class="section-kicker">SUB FLOW PREVIEW</span><h2>{{ nestedFlow.flowNo }} · {{ nestedFlow.flowName }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="nestedFlowNo = ''">×</button></header><div class="nested-info">{{ nestedFlow.description || '（無說明）' }}</div><div class="nested-nodes"><span v-for="node in nestedFlow.graph.nodes" :key="node.id" :class="`node-chip node-chip-${node.kind}`">{{ node.labels[language] }}</span><span v-if="!nestedFlow.graph.nodes.length" class="empty-state">目前沒有節點。</span></div><footer class="dialog-actions"><button class="quiet-button" type="button" @click="nestedFlowNo = ''">關閉</button><button class="secondary-button" type="button" @click="openGraphEditor(nestedFlow); nestedFlowNo = ''">編輯子流程 fixture</button></footer></section></div>

    <div v-if="graphEditorOpen" class="modal-backdrop graph-backdrop"><section class="graph-dialog" role="dialog" aria-modal="true" aria-labelledby="graph-title">
      <header class="dialog-heading graph-heading"><div><span class="section-kicker">FLOW DRAW / DEV</span><h2 id="graph-title">{{ graphFlowNo }} 流程圖編輯器</h2></div><div class="heading-actions"><label class="filter-field compact-field">節點語系<select v-model="language" class="text-input"><option value="CHT">繁中</option><option value="EN">EN</option><option value="CHS">簡中</option></select></label><button class="quiet-button" type="button" @click="cancelGraphEditor">取消</button><button class="primary-button" type="button" @click="saveGraph">儲存 DEV 圖形</button></div></header>
      <div class="draw-toolbar">
        <button type="button" :class="{ active: toolMode === 'select' }" @click="setTool('select')">選取／移動</button>
        <button type="button" :class="{ active: toolMode === 'function' }" @click="setTool('function')">新增 Function</button>
        <button type="button" :class="{ active: toolMode === 'br' }" @click="setTool('br')">新增 Business Rule</button>
        <button type="button" :class="{ active: toolMode === 'flow' }" @click="setTool('flow')">新增子流程</button>
        <button type="button" :class="{ active: toolMode === 'link' }" @click="setTool('link')">新增連線</button>
        <label class="compact-field">連線路徑<select v-model="newLinkRoute" class="text-input"><option value="Straight">Straight</option><option value="VH">VH</option><option value="HV">HV</option><option value="VHV">VHV</option><option value="HVH">HVH</option></select></label>
        <button class="secondary-button" type="button" :disabled="selectedNodeIds.length < 2" @click="createGroup">建立 AND 群組</button>
        <button class="quiet-button" type="button" :disabled="selectedNodeIds.length < 2" @click="alignSelected('y')">頂端對齊</button>
        <button class="quiet-button" type="button" :disabled="selectedNodeIds.length < 2" @click="alignSelected('x')">左側對齊</button>
        <button class="danger-button" type="button" :disabled="!selectedNodeIds.length && !selectedGroupId && !selectedLinkId" @click="deleteGraphSelection">刪除所選</button>
      </div>
      <div class="editor-hint">{{ toolMode === 'link' ? (linkOriginId ? '已選連線起點，請點第二個節點。' : '依序點兩個節點建立連線。') : toolMode === 'select' ? '拖曳節點或群組移動；Ctrl／⌘ 點選多個節點，雙擊節點可編輯。' : '先選取節點種類，再點畫布指定位置。' }}</div>
      <div class="graph-editor-body">
        <svg ref="editorSvg" class="graph-canvas" viewBox="0 0 1000 560" role="application" aria-label="DEV 流程圖編輯畫布" @click="handleCanvasClick">
          <defs><pattern id="flow-grid" width="24" height="24" patternUnits="userSpaceOnUse"><path d="M 24 0 L 0 0 0 24" fill="none" stroke="#e9eff5" stroke-width="1"/></pattern><marker id="flow-editor-arrow" markerWidth="8" markerHeight="8" refX="7" refY="3" orient="auto"><path d="M0,0 L0,6 L8,3 z" fill="#53718c" /></marker></defs>
          <rect x="0" y="0" width="1000" height="560" fill="url(#flow-grid)" />
          <g v-for="group in graph.groups" :key="group.id" @pointerdown.stop="handleGroupPointerDown($event, group)" @click.stop><rect v-bind="groupBounds(graph, group)" rx="12" fill="#eaf1f766" :stroke="group.color" stroke-dasharray="7 5" stroke-width="2" :class="{ selected: selectedGroupId === group.id }"/><text :x="groupBounds(graph, group).x + 9" :y="groupBounds(graph, group).y + 17" class="group-label">{{ group.label }}</text></g>
          <g v-for="link in graph.links" :key="link.id" @click.stop="openLinkSettings(link)"><path :d="linkPath(graph, link)" fill="none" :stroke="selectedLinkId === link.id ? '#e66b4e' : link.color" :stroke-width="selectedLinkId === link.id ? 4 : 2.5" marker-end="url(#flow-editor-arrow)" class="edge-hit"/><text v-if="link.action" v-bind="linkLabelPoint(graph, link)" class="link-label">{{ link.action }}</text></g>
          <g v-for="node in graph.nodes" :key="node.id" :transform="`translate(${node.x},${node.y})`" :class="['flow-node', nodeClass(node.kind), { selected: selectedNodeIds.includes(node.id), 'link-origin': linkOriginId === node.id }]" @pointerdown.stop="handleNodePointerDown($event, node)" @click.stop @dblclick.stop="openEditNode(node)">
            <rect :width="node.width" :height="node.height" :rx="node.kind === 'br' ? 18 : 9" :fill="node.transparent ? 'transparent' : node.fill" :stroke="node.border" stroke-width="2" />
            <text :x="node.width / 2" :y="node.height / 2 - (nodeLabelLines(node).length - 1) * 8" text-anchor="middle" :fill="node.text"><tspan v-for="(line, index) in nodeLabelLines(node)" :key="index" :x="node.width / 2" :dy="index ? '1.25em' : 0">{{ line }}</tspan></text>
          </g>
          <rect class="canvas-hit-area" x="0" y="0" width="1000" height="560" fill="transparent" pointer-events="none" />
        </svg>
        <aside class="graph-side-panel">
          <section v-if="selectedLink" class="side-section"><h3>連線設定</h3><label class="field-label">Action<input v-model="linkDraft.action" class="text-input" @blur="linkDraft.action = linkDraft.action.trim().toLocaleLowerCase()"></label><label class="field-label">路徑<select v-model="linkDraft.route" class="text-input"><option value="Straight">Straight</option><option value="VH">VH</option><option value="HV">HV</option><option value="VHV">VHV</option><option value="HVH">HVH</option></select></label><label class="field-label">顏色<input v-model="linkDraft.color" class="color-input" type="color"></label><button class="secondary-button" type="button" @click="applyLinkDraft">套用連線設定</button></section>
          <section v-else-if="selectedGroupId" class="side-section"><h3>AND 群組</h3><p>群組成員 {{ graph.groups.find(group => group.id === selectedGroupId)?.members.length ?? 0 }} 個；拖曳框線移動成員。</p><button class="quiet-button" type="button" @click="graph.groups = graph.groups.filter(group => group.id !== selectedGroupId); clearGraphSelection()">解除群組</button></section>
          <section v-else class="side-section"><h3>節點與連線</h3><div class="summary-item"><span>Function</span><b>{{ graph.nodes.filter(node => node.kind === 'function').length }}</b></div><div class="summary-item"><span>Business Rule</span><b>{{ graph.nodes.filter(node => node.kind === 'br').length }}</b></div><div class="summary-item"><span>子流程</span><b>{{ graph.nodes.filter(node => node.kind === 'flow').length }}</b></div><div class="summary-item"><span>連線／群組</span><b>{{ graph.links.length }} / {{ graph.groups.length }}</b></div><p>節點及圖形只保存在本次頁面狀態。</p></section>
          <section class="side-section"><h3>圖例</h3><span class="legend-item"><i class="legend-function"></i>Function</span><span class="legend-item"><i class="legend-br"></i>Business Rule</span><span class="legend-item"><i class="legend-flow"></i>子流程</span><span class="legend-item"><i class="legend-group"></i>AND 群組</span></section>
        </aside>
      </div>
      <footer class="graph-footer"><span>舊 Form 以 XML 儲存位置、連線與多語節點資訊；本 DEV 僅模擬圖形操作，不產生 XML／NodeBasis。</span><button class="quiet-button" type="button" @click="cancelGraphEditor">關閉</button></footer>
    </section></div>

    <div v-if="nodeDialogOpen" class="modal-backdrop node-backdrop" @click.self="nodeDialogOpen = false"><section class="dialog node-dialog" role="dialog" aria-modal="true" aria-labelledby="node-editor-title">
      <header class="dialog-heading"><div><span class="section-kicker">FLOW NODE / DEV</span><h2 id="node-editor-title">{{ nodeDialogMode === 'edit' ? '編輯節點' : '新增節點' }} · {{ nodeDraft.kind === 'function' ? 'Function' : nodeDraft.kind === 'flow' ? '子流程' : 'Business Rule' }}</h2></div><button class="icon-button" type="button" aria-label="關閉" @click="nodeDialogOpen = false">×</button></header>
      <div v-if="nodeDialogMode === 'add' && nodeDraft.kind === 'function'" class="choice-list"><label v-for="item in functionCatalog" :key="item.code"><input v-model="selectedFunctionCodes" type="checkbox" :value="item.code"><span>{{ item.code }} · {{ item.name.CHT }}</span></label></div>
      <div v-if="nodeDialogMode === 'add' && nodeDraft.kind === 'flow'" class="choice-list"><label v-for="item in availableFlowChoices" :key="item.id"><input v-model="selectedFlowCodes" type="checkbox" :value="item.flowNo"><span>{{ item.flowNo }} · {{ item.flowName }}</span></label><p v-if="!availableFlowChoices.length" class="empty-state">沒有可用的 DEV 子流程。</p></div>
      <div v-if="nodeDialogMode === 'add' && nodeDraft.kind === 'br'" class="form-grid"><label class="field-label">OP（可複選）<select v-model="selectedOpCodes" class="text-input multi-select" multiple><option v-for="item in opCatalog" :key="item.code" :value="item.code">{{ item.code }} · {{ item.name }}</option></select></label><label class="field-label">Business Rule（可複選）<select v-model="selectedRuleCodes" class="text-input multi-select" multiple><option v-for="item in businessRuleCatalog" :key="item.code" :value="item.code">{{ item.code }} · {{ item.name }}</option></select></label><p class="form-hint full-width">新增會依選取 OP × Rule 建立節點組合，對齊舊 Form 的多選流程。</p></div>
      <div v-if="nodeDialogMode === 'edit'" class="form-grid label-grid"><label class="field-label">繁體中文節點名稱<input v-model="nodeDraft.labels.CHT" class="text-input"></label><label class="field-label">English node label<input v-model="nodeDraft.labels.EN" class="text-input"></label><label class="field-label">简体中文节点名称<input v-model="nodeDraft.labels.CHS" class="text-input"></label></div>
      <div class="form-grid style-grid"><label class="field-label">填色<input v-model="nodeDraft.fill" class="color-input" type="color"></label><label class="field-label">框線<input v-model="nodeDraft.border" class="color-input" type="color"></label><label class="field-label">文字<input v-model="nodeDraft.text" class="color-input" type="color"></label><label class="checkbox-field"><input v-model="nodeDraft.transparent" type="checkbox">透明填色</label></div>
      <p v-if="nodeDialogError" class="form-error" role="alert">{{ nodeDialogError }}</p><p v-else class="form-hint">節點名稱從目前 DEV Function／Flow／OP／Rule fixture 帶入；按確認後才加入本地畫布。</p>
      <footer class="dialog-actions"><button class="quiet-button" type="button" @click="nodeDialogOpen = false">取消</button><button class="primary-button" type="button" @click="applyNodeDialog">確認</button></footer>
    </section></div>
    </template>
    <section v-else>此功能目前僅提供開發預覽。 <button type="button" @click="emit('close')">關閉</button></section>
  </section>
</template>

<style scoped>
.system-flow-page { min-height: 100%; padding: 28px clamp(18px, 3vw, 42px) 40px; color: #25384c; background: #f4f7fb; }
.page-heading, .heading-actions, .flow-toolbar, .actions, .dialog-heading, .dialog-actions, .footer-actions, .graph-footer { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
.page-heading { margin-bottom: 20px; }.eyebrow, .section-kicker { color: #5b748d; font-size: 11px; font-weight: 800; letter-spacing: .12em; }h1, h2, h3, p { margin: 0; }h1 { margin-top: 7px; font-size: clamp(24px, 3vw, 32px); }h2 { margin-top: 5px; font-size: 19px; }.page-heading p { margin-top: 7px; color: #738396; }
.dev-pill { padding: 6px 10px; border-radius: 999px; color: #22664c; background: #e4f4eb; font-size: 12px; font-weight: 700; }.work-card { border: 1px solid #dce5ef; border-radius: 14px; padding: 18px; background: white; box-shadow: 0 8px 24px #2132470a; }
.quiet-button, .secondary-button, .primary-button, .danger-button, .icon-button { border: 1px solid #cbd6e2; border-radius: 8px; padding: 9px 13px; color: #36506a; background: white; font: inherit; cursor: pointer; white-space: nowrap; }.primary-button { border-color: #22699f; color: white; background: #22699f; }.danger-button { border-color: #edcfcd; color: #9d3834; background: #fff8f7; }button:disabled { opacity: .48; cursor: default; }
.flow-toolbar { align-items: flex-end; flex-wrap: wrap; margin-bottom: 16px; }.search-field, .filter-field, .field-label { display: grid; gap: 7px; color: #50667d; font-size: 12px; font-weight: 700; }.search-field { flex: 1 1 240px; }.filter-field { min-width: 135px; }.text-input { width: 100%; min-width: 0; box-sizing: border-box; border: 1px solid #cbd6e2; border-radius: 7px; padding: 9px 10px; color: #263d54; background: white; font: inherit; }.textarea { resize: vertical; }.actions { justify-content: flex-end; flex-wrap: wrap; }.flow-layout { display: grid; grid-template-columns: minmax(300px, 36%) minmax(0, 1fr); gap: 16px; }.list-panel, .detail-panel { min-width: 0; border: 1px solid #e0e8f0; border-radius: 10px; padding: 13px; }.panel-title { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; min-height: 34px; margin-bottom: 11px; color: #324c65; font-size: 13px; }.panel-title p { margin-top: 5px; color: #75879a; font-size: 12px; font-weight: 400; }.panel-title span, .data-stamp { color: #7a8998; font-size: 11px; font-weight: 500; white-space: nowrap; }
.table-wrap { overflow: auto; max-height: 50vh; border: 1px solid #e3eaf1; border-radius: 8px; }table { width: 100%; min-width: 410px; border-collapse: collapse; font-size: 12px; }th, td { padding: 9px 8px; border-bottom: 1px solid #eaf0f5; text-align: left; white-space: nowrap; }th { position: sticky; top: 0; color: #526b84; background: #f7f9fc; font-size: 11px; }tbody tr { cursor: pointer; }tbody tr.active { background: #e8f3fb; }tbody tr:hover { background: #f5f9fd; }.check-col { width: 28px; text-align: center; }.mono { font-family: Consolas, 'SFMono-Regular', monospace; }.empty-state, .empty-detail { padding: 28px; color: #8291a1; text-align: center; }.scope-note, .audit-line { margin-top: 10px; color: #748497; font-size: 11px; line-height: 1.6; }.graph-preview { position: relative; overflow: auto; min-height: 310px; border: 1px solid #e2eaf1; border-radius: 8px; background: #fbfdff; }.graph-preview svg { display: block; width: 100%; min-width: 580px; height: 340px; }.group-label { fill: #69829a; font: 700 11px Arial, sans-serif; }.link-label { fill: #526b84; font: 11px Arial, sans-serif; }.graph-preview text, .graph-canvas text { font-family: Arial, sans-serif; font-size: 12px; pointer-events: none; }.empty-graph { padding: 14px; color: #8291a1; font-size: 12px; }.audit-line { display: flex; flex-wrap: wrap; justify-content: space-between; gap: 8px; }.feedback { margin-top: 14px; padding: 10px 12px; border-radius: 7px; color: #285e4a; background: #edf7f1; font-size: 12px; }.footer-actions { margin-top: 12px; color: #7b8997; font-size: 11px; }.footer-actions span { text-align: right; }
.modal-backdrop { position: fixed; z-index: 3000; inset: 0; display: grid; place-items: center; padding: 20px; background: #17283b66; }.dialog { width: min(640px, 100%); max-height: 88vh; overflow: auto; border: 1px solid #d8e2ec; border-radius: 14px; padding: 22px; background: white; box-shadow: 0 20px 70px #10243b35; }.dialog-heading { margin-bottom: 18px; }.form-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 14px; }.full-width { grid-column: 1 / -1; }.form-hint { margin-top: 12px; color: #78899a; font-size: 11px; line-height: 1.55; }.form-error { margin-top: 12px; color: #a33e3b; font-size: 12px; }.dialog-actions { justify-content: flex-end; margin-top: 18px; }.icon-button { width: 36px; height: 36px; padding: 0; font-size: 20px; }.nested-dialog { width: min(760px, 100%); }.nested-info { color: #728398; font-size: 12px; }.nested-nodes { display: flex; flex-wrap: wrap; gap: 9px; margin-top: 20px; }.node-chip { border: 1px solid #d4e0eb; border-radius: 8px; padding: 10px 13px; color: #324c65; background: #f6f9fc; font-size: 12px; }.node-chip-br { background: #fff8de; }.node-chip-flow { background: #fff0df; }
.graph-backdrop { z-index: 3100; padding: 16px; }.graph-dialog { display: flex; flex-direction: column; width: min(1500px, 100%); height: min(94vh, 920px); overflow: hidden; border: 1px solid #d8e2ec; border-radius: 14px; background: #fff; box-shadow: 0 20px 70px #10243b35; }.graph-heading { flex: 0 0 auto; padding: 16px 20px 12px; border-bottom: 1px solid #e5ebf1; }.graph-heading .heading-actions { align-items: flex-end; }.compact-field { min-width: 110px; }.compact-field .text-input { padding: 7px 8px; }.draw-toolbar { display: flex; align-items: center; flex-wrap: wrap; gap: 7px; padding: 10px 18px; border-bottom: 1px solid #e5ebf1; }.draw-toolbar button { border: 1px solid #d2dde8; border-radius: 7px; padding: 8px 10px; color: #456079; background: white; font: inherit; font-size: 11px; cursor: pointer; }.draw-toolbar button.active { border-color: #2877ad; color: #176697; background: #eaf5fc; font-weight: 700; }.editor-hint { flex: 0 0 auto; padding: 8px 20px; color: #73869a; background: #f8fafc; font-size: 11px; }.graph-editor-body { display: grid; grid-template-columns: minmax(0, 1fr) 220px; flex: 1 1 auto; min-height: 0; }.graph-canvas { width: 100%; height: 100%; min-height: 320px; touch-action: none; background: #fff; }.graph-canvas .flow-node { cursor: grab; }.graph-canvas .flow-node:active { cursor: grabbing; }.graph-canvas .flow-node.selected rect { stroke: #e66b4e; stroke-width: 3; }.graph-canvas .flow-node.link-origin rect { stroke: #23774f; stroke-width: 4; }.graph-canvas .edge-hit { cursor: pointer; pointer-events: stroke; }.graph-canvas .selected { filter: drop-shadow(0 0 2px #e66b4e); }.graph-side-panel { overflow-y: auto; border-left: 1px solid #e1e9f0; padding: 14px; background: #fbfcfe; }.side-section { display: grid; gap: 12px; color: #64788c; font-size: 11px; }.side-section + .side-section { margin-top: 22px; padding-top: 18px; border-top: 1px solid #e4ebf2; }.side-section h3 { color: #35516b; font-size: 13px; }.summary-item { display: flex; justify-content: space-between; padding-bottom: 8px; border-bottom: 1px solid #edf1f5; }.summary-item b { color: #35516b; }.color-input { width: 52px; height: 34px; border: 1px solid #cbd6e2; border-radius: 6px; padding: 2px; background: #fff; }.legend-item { display: flex; align-items: center; gap: 8px; }.legend-item i { width: 13px; height: 13px; border: 1px solid #3478a7; border-radius: 3px; background: #e7f2fb; }.legend-item .legend-br { border-color: #967219; border-radius: 8px; background: #fff3bd; }.legend-item .legend-flow { border-color: #a35f17; background: #ffead0; }.legend-item .legend-group { border-color: #6b8eae; border-style: dashed; background: #f2f7fb; }.graph-footer { flex: 0 0 auto; padding: 10px 18px; border-top: 1px solid #e5ebf1; color: #73869a; font-size: 10px; }.node-backdrop { z-index: 3200; }.node-dialog { width: min(760px, 100%); }.choice-list { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 7px; max-height: 170px; overflow: auto; margin-bottom: 16px; }.choice-list label { display: flex; align-items: center; gap: 8px; border: 1px solid #e0e8ef; border-radius: 7px; padding: 9px; color: #415a72; font-size: 11px; cursor: pointer; }.multi-select { height: 150px; }.style-grid { grid-template-columns: repeat(4, 1fr); align-items: end; margin-top: 14px; }.checkbox-field { display: flex; align-items: center; gap: 7px; min-height: 36px; color: #50667d; font-size: 11px; }
@media (max-width: 1050px) { .flow-layout { grid-template-columns: 1fr; }.graph-editor-body { grid-template-columns: minmax(0, 1fr) 190px; }.graph-canvas { min-height: 430px; } }
@media (max-width: 720px) { .page-heading, .graph-heading { align-items: flex-start; flex-direction: column; }.flow-toolbar, .heading-actions { align-items: stretch; flex-direction: column; }.actions { justify-content: flex-start; }.graph-dialog { height: 96vh; }.graph-editor-body { grid-template-columns: 1fr; grid-template-rows: minmax(300px, 1fr) auto; }.graph-canvas { min-height: 340px; }.graph-side-panel { max-height: 180px; border-top: 1px solid #e1e9f0; border-left: 0; }.form-grid, .choice-list, .style-grid { grid-template-columns: 1fr; }.full-width { grid-column: auto; }.graph-footer { align-items: flex-start; flex-direction: column; } }
</style>

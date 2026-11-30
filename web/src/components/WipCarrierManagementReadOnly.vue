<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref, watch } from 'vue'

type Carrier = { carrierNo: string; carrierType: string; carrierState: number | null }
type CarrierPage = { page: number; hasMore: boolean; limitReached: boolean; carrierTypeFilter: string | null; carrierNoPrefixFilter: string | null; items: Carrier[] }
type Detail = { carrierPosition: number; lotNo: string; componentNo: string }
type CarrierDetails = { carrierNo: string; carrierType: string; carrierTypeFound: boolean; carrierLayer: number | null; carrierCapacity: number | null; startPosition: number | null; totalCapacity: number | null; items: Detail[] }
const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const carrierType = ref(''), carrierNoPrefix = ref('')
const applied = ref({ carrierType: '', carrierNoPrefix: '' })
const dirty = computed(() => carrierType.value !== applied.value.carrierType || carrierNoPrefix.value !== applied.value.carrierNoPrefix)
const carriers = ref<Carrier[]>([]), detail = ref<CarrierDetails | null>(null)
const selected = ref(''), page = ref(1), hasMore = ref(false), limitReached = ref(false)
const listBusy = ref(false), detailBusy = ref(false), listError = ref(''), detailError = ref('')
let listEpoch = 0, detailEpoch = 0
const duplicatePositions = computed(() => {
  const positions = detail.value?.items.map(item => item.carrierPosition) ?? []
  return new Set(positions).size !== positions.length
})
const positionsNeedReview = computed(() => {
  const current = detail.value
  return current !== null && current.items.some(item => item.carrierPosition <= 0 ||
    (current.totalCapacity !== null && item.carrierPosition > current.totalCapacity))
})
function url(path: string, params: Record<string, string | number> = {}) {
  if (!props.apiBaseUrl.trim()) throw new Error('尚未設定 API 位址。')
  const result = new URL(props.apiBaseUrl.replace(/\/+$/, '') + path, window.location.origin)
  for (const [key, value] of Object.entries(params)) if (value !== '') result.searchParams.set(key, String(value))
  return result
}
async function getJson<T>(target: URL): Promise<T> {
  const response = await fetch(target, { credentials: 'include', cache: 'no-store' })
  if (!response.ok) {
    if (response.status === 401) throw new Error('登入已逾時，請重新登入。')
    if (response.status === 404) throw new Error('載具管理服務尚未提供或指定載具不存在。')
    const problem = await response.json().catch(() => null) as { detail?: string } | null
    throw new Error(problem?.detail || `查詢失敗（HTTP ${response.status}）。`)
  }
  return response.json() as Promise<T>
}
async function query(targetPage: number, applyFilters = false) {
  if (!applyFilters && dirty.value) return
  if (applyFilters) applied.value = { carrierType: carrierType.value, carrierNoPrefix: carrierNoPrefix.value }
  const epoch = ++listEpoch; ++detailEpoch
  listBusy.value = true; detailBusy.value = false; selected.value = ''; detail.value = null
  listError.value = ''; detailError.value = ''; carriers.value = []; hasMore.value = false; limitReached.value = false
  try {
    const result = await getJson<CarrierPage>(url('/api/wip/carrier-state', { page: targetPage, pageSize: 50, ...applied.value }))
    if (epoch !== listEpoch) return
    if (!Array.isArray(result.items) || result.page !== targetPage || typeof result.hasMore !== 'boolean' ||
        result.carrierTypeFilter !== (applied.value.carrierType || null) || result.carrierNoPrefixFilter !== (applied.value.carrierNoPrefix || null))
      throw new Error('載具清單服務未正確套用查詢條件。')
    carriers.value = result.items; page.value = result.page; hasMore.value = result.hasMore; limitReached.value = result.limitReached
  } catch (error) { if (epoch === listEpoch) listError.value = error instanceof Error ? error.message : '載具清單查詢失敗。' }
  finally { if (epoch === listEpoch) listBusy.value = false }
}
async function selectCarrier(number: string) {
  if (dirty.value || listBusy.value) return
  const epoch = ++detailEpoch
  selected.value = number; detail.value = null; detailError.value = ''; detailBusy.value = true
  try {
    const result = await getJson<CarrierDetails>(url('/api/wip/carrier-management/details', { carrierNo: number }))
    if (epoch !== detailEpoch) return
    if (result.carrierNo !== number || !Array.isArray(result.items)) throw new Error('載具明細服務回傳格式不正確。')
    detail.value = result
  } catch (error) { if (epoch === detailEpoch) detailError.value = error instanceof Error ? error.message : '載具明細查詢失敗。' }
  finally { if (epoch === detailEpoch) detailBusy.value = false }
}
function stateText(value: number | null) { return value === 0 ? 'Empty' : value === 1 ? 'In Use' : value === null ? '—' : String(value) }
watch([carrierType, carrierNoPrefix], () => { ++detailEpoch; selected.value = ''; detail.value = null; detailError.value = ''; detailBusy.value = false })
watch(() => props.apiBaseUrl, () => { void query(1, true) })
onMounted(() => { void query(1, true) })
onUnmounted(() => { ++listEpoch; ++detailEpoch })
</script>

<template>
  <section class="wp308-read">
    <header><span></span><button type="button" @click="emit('close')">關閉 (Close)</button></header>
    <form class="filters" @submit.prevent="query(1, true)">
      <label>CarrierType <input v-model="carrierType" autocomplete="off"></label>
      <label>CarrierNo 前綴 <input v-model="carrierNoPrefix" autocomplete="off"></label>
      <button type="submit" :disabled="listBusy">查詢 (Query)</button>
      <button type="button" disabled>Carrier In</button><button type="button" disabled>Carrier Out</button><button type="button" disabled>Change Carrier</button>
    </form>
    <p class="notice">目前提供載具現況與實際明細查詢；載具異動尚未開放。</p>
    <p v-if="dirty" role="status" class="notice">查詢條件已變更，請重新查詢。</p>
    <div class="grids">
      <section class="panel" aria-label="載具現況">
        <div class="panel-title"><strong>CarrierState</strong></div><p v-if="listError" role="alert" class="error">{{ listError }}</p>
        <p v-if="limitReached" role="status" class="notice">已達查詢頁數上限，後續資料未顯示，請縮小條件。</p>
        <div class="table-wrap"><table><thead><tr><th>CarrierType</th><th>CarrierNo</th><th>Carrier Status</th></tr></thead>
          <tbody><tr v-for="item in carriers" :key="item.carrierNo" tabindex="0" :class="{ selected: selected === item.carrierNo }" @click="selectCarrier(item.carrierNo)" @keydown.enter.prevent="selectCarrier(item.carrierNo)"><td>{{ item.carrierType }}</td><td>{{ item.carrierNo }}</td><td>{{ stateText(item.carrierState) }}</td></tr>
            <tr v-if="!listBusy && !listError && !carriers.length"><td colspan="3" class="empty">查無載具現況。</td></tr></tbody>
        </table></div><footer><span>{{ listBusy ? '載入中…' : listError ? '無法取得資料筆數。' : `第 ${page} 頁，本頁 ${carriers.length} 筆` }}</span><div><button type="button" :disabled="listBusy || dirty || page <= 1" @click="query(page - 1)">上一頁</button><button type="button" :disabled="listBusy || dirty || !hasMore" @click="query(page + 1)">下一頁</button></div></footer>
      </section>
      <section class="panel" aria-label="載具內容明細">
        <div class="panel-title"><strong>CarrierState Detail</strong><span>{{ selected || '未選取載具' }}</span></div>
        <p v-if="detailError" role="alert" class="error">{{ detailError }}</p>
        <template v-if="detail">
          <p v-if="!detail.carrierTypeFound" class="notice">找不到載具類別設定，無法取得容量。</p>
          <p v-else-if="detail.totalCapacity === null" class="notice">載具層數或容量未完整設定，無法計算容量。</p>
          <p v-else class="notice">層數 {{ detail.carrierLayer }} × 每層容量 {{ detail.carrierCapacity }} = {{ detail.totalCapacity }}；起始位置 {{ detail.startPosition ?? '未設定' }}。</p>
          <p v-if="duplicatePositions" class="notice">同一位置有多筆紀錄，已完整列出。</p>
          <p v-if="positionsNeedReview" class="notice">有非正或大於容量總數的位置編號，請核對起始位置與位置規則。</p>
          <p class="notice">以下顯示實際明細；空位置編號規則待確認。</p>
        </template>
        <div class="table-wrap"><table><thead><tr><th>CarrierPosition</th><th>LotNo</th><th>ComponentNo</th></tr></thead>
          <tbody><tr v-for="(item, index) in detail?.items ?? []" :key="index"><td>{{ item.carrierPosition }}</td><td>{{ item.lotNo }}</td><td>{{ item.componentNo }}</td></tr>
            <tr v-if="!detailBusy && !detailError && !detail?.items.length"><td colspan="3" class="empty">{{ selected ? '此載具目前沒有內容。' : '請先選取載具。' }}</td></tr></tbody>
        </table></div><footer>{{ detailBusy ? '載入中…' : detailError ? '無法取得內容筆數。' : detail ? `內容 ${detail.items.length} 筆` : '未選取載具。' }}</footer>
      </section>
    </div>
  </section>
</template>

<style scoped>
.wp308-read{min-height:0;height:100%;box-sizing:border-box;display:flex;flex-direction:column;gap:8px;padding:12px;background:#f7f5ee;color:#292820;overflow:auto;font:inherit}.wp308-read header,.panel-title,footer,.filters{display:flex;align-items:center;justify-content:space-between;gap:8px}.wp308-read button,.wp308-read input{min-height:29px;border:1px solid #aaa696;border-radius:3px;padding:3px 8px;background:#fff;font:inherit}.wp308-read button:disabled{color:#999;background:#eee;cursor:not-allowed}.filters{justify-content:flex-start;flex-wrap:wrap}.filters label{display:flex;align-items:center;gap:5px}.notice,.error{margin:0;padding:7px 9px;background:#fff9df;color:#61572f}.error{background:#fff0f0;color:#812c2c}.grids{display:flex;flex:1;min-height:0;gap:8px}.panel{min-width:0;min-height:180px;flex:1;display:flex;flex-direction:column;border:1px solid #cbc7b8;background:#fff}.panel-title,footer{padding:6px 9px;background:#ece9de}footer{font-size:.8rem}footer div{display:flex;gap:5px}.table-wrap{flex:1;min-height:80px;overflow:auto}table{width:100%;border-collapse:collapse;font-size:.85rem}th,td{padding:6px 8px;text-align:left;border-bottom:1px solid #e0ddd1;white-space:nowrap}th{position:sticky;top:0;background:#f0eee8}tbody tr[tabindex]{cursor:pointer}tr.selected{background:#fff5d4}.empty{text-align:center;color:#777}@media(max-width:850px){.grids{flex-direction:column}}
</style>

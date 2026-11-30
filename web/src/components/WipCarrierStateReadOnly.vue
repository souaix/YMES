<script setup lang="ts">
import { onMounted, onUnmounted, ref, watch } from 'vue'

type Carrier = { carrierNo: string; carrierCategory: string; carrierType: string; carrierState: number | null; description: string | null }
type Detail = { carrierPosition: number; contentId: string; bcip: string; componentNo: string }
type CarrierPage = { page: number; pageSize: number; hasMore: boolean; limitReached: boolean; items: Carrier[] }
type Details = { carrierNo: string; items: Detail[] }
const props = defineProps<{ apiBaseUrl: string }>()
const emit = defineEmits<{ close: [] }>()
const carriers = ref<Carrier[]>([])
const details = ref<Detail[]>([])
const selected = ref('')
const page = ref(1)
const hasMore = ref(false)
const limitReached = ref(false)
const listBusy = ref(false)
const detailBusy = ref(false)
const listError = ref('')
const detailError = ref('')
let listEpoch = 0
let detailEpoch = 0

function url(path: string, params: Record<string, string | number> = {}): URL {
  if (!props.apiBaseUrl.trim()) throw new Error('尚未設定 API 位址。')
  const base = props.apiBaseUrl.replace(/\/+$/, '')
  const result = new URL(base + path, window.location.origin)
  for (const [key, value] of Object.entries(params)) result.searchParams.set(key, String(value))
  return result
}
async function getJson<T>(target: URL): Promise<T> {
  const response = await fetch(target, { credentials: 'include', cache: 'no-store' })
  if (!response.ok) {
    if (response.status === 401) throw new Error('登入已逾時，請重新登入。')
    if (response.status === 404) throw new Error('載具現況服務尚未提供或指定載具不存在。')
    const problem = await response.json().catch(() => null) as { detail?: string } | null
    throw new Error(problem?.detail || `載具現況查詢失敗（HTTP ${response.status}）。`)
  }
  return response.json() as Promise<T>
}
async function loadPage(targetPage: number) {
  const epoch = ++listEpoch
  ++detailEpoch
  listBusy.value = true; detailBusy.value = false
  listError.value = ''; detailError.value = ''; selected.value = ''; details.value = []; carriers.value = []; hasMore.value = false; limitReached.value = false
  try {
    const result = await getJson<CarrierPage>(url('/api/wip/carrier-state', { page: targetPage, pageSize: 50 }))
    if (epoch !== listEpoch) return
    if (!Array.isArray(result.items) || typeof result.hasMore !== 'boolean' || result.page !== targetPage) throw new Error('載具現況服務回傳格式不正確。')
    carriers.value = result.items; page.value = result.page; hasMore.value = result.hasMore; limitReached.value = result.limitReached
  } catch (error) {
    if (epoch === listEpoch) listError.value = error instanceof Error ? error.message : '載具現況查詢失敗。'
  } finally { if (epoch === listEpoch) listBusy.value = false }
}
async function selectCarrier(number: string) {
  const epoch = ++detailEpoch
  selected.value = number; details.value = []; detailError.value = ''; detailBusy.value = true
  try {
    const result = await getJson<Details>(url('/api/wip/carrier-state/details', { carrierNo: number }))
    if (epoch !== detailEpoch) return
    if (result.carrierNo !== number || !Array.isArray(result.items)) throw new Error('載具明細服務回傳格式不正確。')
    details.value = result.items
  } catch (error) {
    if (epoch === detailEpoch) detailError.value = error instanceof Error ? error.message : '載具內容查詢失敗。'
  } finally { if (epoch === detailEpoch) detailBusy.value = false }
}
function stateText(value: number | null) {
  return value === 0 ? '空載' : value === 1 ? '使用中' : value === null ? '—' : String(value)
}
watch(() => props.apiBaseUrl, () => { void loadPage(1) })
onMounted(() => { void loadPage(1) })
onUnmounted(() => { ++listEpoch; ++detailEpoch })
</script>

<template>
  <section class="wp302-read">
    <header><span></span><button type="button" @click="emit('close')">關閉 (Close)</button></header>
    <div class="toolbar">
      <label>LotNo <input disabled></label><label>Position <input disabled></label>
      <button type="button" disabled>放入 (Put In)</button><button type="button" disabled>取出 (Takes Out)</button><button type="button" disabled>清空載具</button>
    </div>
    <p class="notice">載具現況為唯讀，放入與取出功能尚未開放。</p>
    <section class="panel" aria-label="載具現況">
      <div class="panel-title"><strong>CarrierState</strong><button type="button" :disabled="listBusy" @click="loadPage(page)">重新整理</button></div>
      <p v-if="listError" role="alert" class="error">{{ listError }}</p>
      <p v-if="limitReached" role="status" class="notice">已達查詢頁數上限，後續資料未顯示。</p>
      <div class="table-wrap"><table><thead><tr><th>載具編號</th><th>載具分類</th><th>載具類別</th><th>載具狀態</th><th>說明</th></tr></thead>
        <tbody><tr v-for="carrier in carriers" :key="carrier.carrierNo" tabindex="0" :class="{ selected: selected === carrier.carrierNo }" @click="selectCarrier(carrier.carrierNo)" @keydown.enter.prevent="selectCarrier(carrier.carrierNo)">
          <td>{{ carrier.carrierNo }}</td><td>{{ carrier.carrierCategory }}</td><td>{{ carrier.carrierType }}</td><td>{{ stateText(carrier.carrierState) }}</td><td>{{ carrier.description ?? '—' }}</td>
        </tr><tr v-if="!listBusy && !listError && !carriers.length"><td colspan="5" class="empty">查無載具現況。</td></tr></tbody>
      </table></div>
      <footer><span>{{ listBusy ? '載入中…' : listError ? '無法取得資料筆數。' : `第 ${page} 頁，本頁 ${carriers.length} 筆` }}</span><div><button type="button" :disabled="listBusy || page <= 1" @click="loadPage(page - 1)">上一頁</button><button type="button" :disabled="listBusy || !hasMore" @click="loadPage(page + 1)">下一頁</button></div></footer>
    </section>
    <section class="panel" aria-label="載具內容明細">
      <div class="panel-title"><strong>CarrierState Detail</strong><span>{{ selected || '未選取載具' }}</span></div>
      <p v-if="detailError" role="alert" class="error">{{ detailError }}</p>
      <div class="table-wrap"><table><thead><tr><th>Position</th><th>LotNo</th><th>UserNo</th><th>ComponentNo</th></tr></thead>
        <tbody><tr v-for="(detail, index) in details" :key="index"><td>{{ detail.carrierPosition }}</td><td>{{ detail.contentId }}</td><td>{{ detail.bcip }}</td><td>{{ detail.componentNo }}</td></tr>
          <tr v-if="!detailBusy && !detailError && !details.length"><td colspan="4" class="empty">{{ selected ? '此載具目前沒有內容。' : '請先選取載具。' }}</td></tr></tbody>
      </table></div><footer>{{ detailBusy ? '載入中…' : detailError ? '無法取得內容筆數。' : selected ? `內容 ${details.length} 筆` : '未選取載具。' }}</footer>
    </section>
  </section>
</template>

<style scoped>
.wp302-read{min-height:0;height:100%;box-sizing:border-box;display:flex;flex-direction:column;gap:8px;padding:12px;background:#f7f5ee;color:#292820;overflow:auto;font:inherit}.wp302-read header,.panel-title,footer,.toolbar{display:flex;align-items:center;justify-content:space-between;gap:8px}.wp302-read h1{margin:0;font-size:1.15rem}.wp302-read button,.wp302-read input{min-height:29px;border:1px solid #aaa696;border-radius:3px;padding:3px 8px;background:#fff;font:inherit}.wp302-read button:disabled,.wp302-read input:disabled{color:#999;background:#eee;cursor:not-allowed}.toolbar{justify-content:flex-start;flex-wrap:wrap}.toolbar label{display:flex;align-items:center;gap:5px}.toolbar input{width:105px}.notice,.error{margin:0;padding:7px 9px;background:#fff9df;color:#61572f}.error{background:#fff0f0;color:#812c2c}.panel{min-height:150px;flex:1;display:flex;flex-direction:column;border:1px solid #cbc7b8;background:#fff}.panel-title,footer{padding:6px 9px;background:#ece9de}footer{font-size:.8rem}footer div{display:flex;gap:5px}.table-wrap{flex:1;min-height:80px;overflow:auto}table{width:100%;border-collapse:collapse;font-size:.85rem}th,td{padding:6px 8px;text-align:left;border-bottom:1px solid #e0ddd1;white-space:nowrap}th{position:sticky;top:0;background:#f0eee8}tbody tr[tabindex]{cursor:pointer}tr.selected{background:#fff5d4}.empty{text-align:center;color:#777}
</style>

<script setup lang="ts">
import { computed, defineAsyncComponent } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean }>(), { developmentPreview: false })
type SubscriptionContext = { launchMode: 'report'; reportId: string; reportName: string; exportChart: boolean; conditions: unknown[] }
const emit = defineEmits<{ close: []; openSubscription: [context: SubscriptionContext] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview)
const DevelopmentPreview = import.meta.env.DEV
  ? defineAsyncComponent(() => import('./RptReportBasisDevPreview.vue'))
  : null
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" @close="emit('close')" @open-subscription="emit('openSubscription', $event)" />
  <section v-else class="rpt-report-basis-unavailable">
    <p class="eyebrow">RPT / RT102</p>
    <h1>報表基本資料</h1>
    <p>正式 API 尚未完成。此頁只在 Vue DEV 預覽中提供假資料互動。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.rpt-report-basis-unavailable { max-width: 720px; margin: 3rem auto; padding: 2rem; color: #1f2937; background: #fff; border: 1px solid #d7dee8; border-radius: 16px; }
.eyebrow { color: #0f766e; font-size: .75rem; font-weight: 800; letter-spacing: .12em; }
h1 { margin: .45rem 0 .8rem; font-size: 1.6rem; }
p { line-height: 1.6; }
button { padding: .6rem 1rem; color: #fff; background: #0f766e; border: 0; border-radius: 8px; cursor: pointer; }
</style>

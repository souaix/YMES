<script setup lang="ts">
import { computed, defineAsyncComponent } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo.trim()))
const DevelopmentPreview = import.meta.env.DEV ? defineAsyncComponent(() => import('./RptWaferDefectChartDevPreview.vue')) : null
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" :key="props.currentUserNo" @close="emit('close')" />
  <section v-else class="rtp03-unavailable">
    <p class="eyebrow">RPT / RTP03</p>
    <h1>晶圓缺陷報表</h1>
    <p>正式唯讀 API 尚未完成。DEV 預覽使用元件內的合成資料。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.rtp03-unavailable { max-width: 720px; margin: 3rem auto; padding: 2rem; color: #1f2937; background: #fff; border: 1px solid #d7dee8; border-radius: 16px; }
.eyebrow { color: #0f766e; font-size: .75rem; font-weight: 800; letter-spacing: .12em; }
h1 { margin: .45rem 0 .8rem; font-size: 1.6rem; }
p { line-height: 1.6; }
button { padding: .6rem 1rem; color: #fff; background: #0f766e; border: 0; border-radius: 8px; cursor: pointer; }
</style>

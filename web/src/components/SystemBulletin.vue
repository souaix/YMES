<script setup lang="ts">
import { computed, defineAsyncComponent } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), {
  developmentPreview: false,
  currentUserNo: '',
})
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview && Boolean(props.currentUserNo.trim()))
const DevelopmentPreview = import.meta.env.DEV ? defineAsyncComponent(() => import('./SystemBulletinDevPreview.vue')) : null
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" :key="props.currentUserNo" :current-user-no="props.currentUserNo" @close="emit('close')" />
  <section v-else class="bulletin-unavailable">
    <p class="eyebrow">SYS / SS509</p>
    <h1>網頁佈告欄</h1>
    <p>正式公告 API 尚未接入。DEV 預覽只操作瀏覽器內的合成公告，不會呼叫舊 Service 或寫入資料庫。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.bulletin-unavailable { max-width: 720px; margin: 3rem auto; padding: 2rem; color: #1f2937; background: #fff; border: 1px solid #d7dee8; border-radius: 16px; }
.eyebrow { color: #0f766e; font-size: .75rem; font-weight: 800; letter-spacing: .12em; }
h1 { margin: .45rem 0 .8rem; font-size: 1.6rem; }
p { line-height: 1.6; }
button { padding: .6rem 1rem; color: #fff; background: #0f766e; border: 0; border-radius: 8px; cursor: pointer; }
</style>

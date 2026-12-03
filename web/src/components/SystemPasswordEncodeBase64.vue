<script setup lang="ts">
import { computed, defineAsyncComponent } from 'vue'

const props = withDefaults(defineProps<{ developmentPreview?: boolean; currentUserNo?: string }>(), { developmentPreview: false, currentUserNo: '' })
const emit = defineEmits<{ close: [] }>()
const usesDevelopmentPreview = computed(() => import.meta.env.DEV && props.developmentPreview && !!props.currentUserNo.trim())
const DevelopmentPreview = import.meta.env.DEV ? defineAsyncComponent(() => import('./SystemPasswordEncodeBase64DevPreview.vue')) : null
</script>

<template>
  <component :is="DevelopmentPreview" v-if="usesDevelopmentPreview && DevelopmentPreview" :key="props.currentUserNo.trim()" @close="emit('close')" />
  <section v-else class="password-tool-unavailable">
    <p class="eyebrow">SYS / SS512</p>
    <h1>BASE64 密碼編解譯</h1>
    <p>此工具不需要正式 API 或資料庫。正式頁面尚未啟用；DEV 預覽只在瀏覽器本機轉換 UTF-8 Base64，不儲存或傳送輸入內容。</p>
    <button type="button" @click="emit('close')">返回</button>
  </section>
</template>

<style scoped>
.password-tool-unavailable { max-width: 720px; margin: 3rem auto; padding: 2rem; color: #1f2937; background: #fff; border: 1px solid #d7dee8; border-radius: 12px; }
.eyebrow { color: #337c85; font-size: 11px; font-weight: 800; letter-spacing: .14em; }
.password-tool-unavailable button { margin-top: 14px; border: 1px solid #cad6df; border-radius: 8px; padding: 9px 16px; background: #fff; cursor: pointer; }
</style>

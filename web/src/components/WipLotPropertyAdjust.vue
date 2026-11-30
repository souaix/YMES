<script setup lang="ts">
import { computed, defineAsyncComponent } from 'vue'
const props = withDefaults(defineProps<{ developmentPreview?: boolean; apiBaseUrl?: string }>(), { developmentPreview: false, apiBaseUrl: '' })
const emit = defineEmits<{ close: [] }>()
const dev = computed(() => import.meta.env.DEV && props.developmentPreview === true)
// A formal render cannot import or instantiate the Office prototype.
const Preview = import.meta.env.DEV ? defineAsyncComponent(() => import('./WipLotPropertyAdjustDevPreview.vue')) : null
const ApiView = defineAsyncComponent(() => import('./WipLotPropertyAdjustApi.vue'))
function closePage(): void { emit('close') }
</script>

<template>
  <component :is="Preview" v-if="dev && Preview" :development-preview="true" @close="emit('close')" />
  <component :is="ApiView" v-else-if="props.apiBaseUrl.trim()" :api-base-url="props.apiBaseUrl" @close="emit('close')" />
  <section v-else class="office-pending-page" aria-label="生產批屬性調整">
    <p role="status">目前環境尚未設定 WP913 API 位址；Production 不會回退為 DEV 假資料。</p>
    <button type="button" class="button" @click="closePage">Close (X)</button>
  </section>
</template>

<style scoped>
.office-pending-page { padding: 12px; min-height: 0; box-sizing: border-box; background: #f7f5ee; color: var(--ink, #26251f); font: inherit; }
.office-pending-page p { margin: 0 0 10px; color: var(--muted, #777366); }
.office-pending-page .button { min-height: 26px; padding: 3px 10px; border: 1px solid #3b3930; border-radius: 3px; background: #3b3930; color: white; font: inherit; cursor: pointer; }
.office-pending-page .button:focus-visible { outline: 2px solid var(--yellow, #e7c600); outline-offset: 2px; }
</style>

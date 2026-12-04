/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_LOCAL_DEMO_API?: string
  readonly VITE_HOME_API_SAME_ORIGIN?: string
}

declare module '*.vue' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<object, object, unknown>
  export default component
}

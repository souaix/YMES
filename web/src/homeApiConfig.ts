/** Use the Vite proxy only for the explicitly enabled home-PC loopback setup. */
export function homeDevelopmentApiBase(
  configured: string,
  enabled: boolean,
  viteDevelopment: boolean,
  pageHostname: string,
): string {
  if (!enabled || !viteDevelopment || !['127.0.0.1', 'localhost', '[::1]'].includes(pageHostname)) return configured
  try {
    const url = new URL(configured)
    if (url.protocol !== 'http:' || !['127.0.0.1', 'localhost', '[::1]'].includes(url.hostname) ||
        url.port !== '5080' || url.username || url.password || url.pathname !== '/' || url.search || url.hash) return configured
    return '/YMES/API'
  } catch {
    return configured
  }
}

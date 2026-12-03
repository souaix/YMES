// Test the actual served script with a minimal DOM and a synthetic cookie jar.
// This supplements, rather than replaces, the real browser check.
const vm = require('node:vm');
const base = process.argv[2];
if (!/^http:\/\/127\.0\.0\.1:\d+\/$/.test(base || '')) throw Error('Provide the loopback browser host URL');
class Element {
  constructor() { this.value = ''; this.textContent = ''; this.className = ''; this.disabled = false; this.children = []; }
  add(option) { this.children.push(option); if (this.children.length === 1 && this.value === '') this.value = String(option.value); }
  replaceChildren() { this.children = []; this.value = ''; }
}
const elements = Object.fromEntries(['module','identity','action','run','runAll','clear','summary','log'].map(id => [id, new Element()]));
elements.identity.value = 'valid';
let cookie = '';
async function syntheticFetch(path, options = {}) {
  const headers = {...options.headers};
  if (cookie) headers.Cookie = cookie;
  const res = await fetch(new URL(path, base), {...options, headers});
  const setCookie = res.headers.get('set-cookie');
  if (setCookie) { const pair = setCookie.split(';')[0]; cookie = pair.endsWith('=') ? '' : pair; }
  return res;
}
(async () => {
  const html = await (await fetch(base)).text();
  const script = html.match(/<script>([\s\S]*?)<\/script>/)?.[1];
  if (!script) throw Error('script missing');
  const context = {document:{getElementById:id => elements[id]}, Option:class {constructor(text,value){this.text=text;this.value=value;}}, fetch:syntheticFetch, console};
  vm.runInNewContext(script, context, {timeout:1000});
  elements.runAll.onclick();
  for (let i = 0; elements.runAll.disabled && i < 600; i++) await new Promise(resolve => setTimeout(resolve, 100));
  if (elements.runAll.disabled || elements.summary.textContent !== '通過 75，失敗 0') throw Error(elements.summary.textContent + '\n' + elements.log.textContent);
  console.log('PASS served script ' + elements.summary.textContent);
})().catch(e => { console.error(e); process.exitCode = 1; });

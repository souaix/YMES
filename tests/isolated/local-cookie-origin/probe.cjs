// Isolated browser test: both servers listen on loopback and never contact a database.
const http = require('node:http')
const port = 55389
const page = `<!doctype html><html lang="zh-Hant"><meta charset="utf-8"><title>Cookie 來源隔離驗證</title>
<h1>Cookie 來源隔離驗證</h1><p>僅本機合成登入，不連資料庫。</p>
<button id="cross">跨站登入並查狀態</button><button id="same">同源登入並查狀態</button><pre id="result">尚未測試</pre>
<script>
const out=document.getElementById('result');
async function run(base) {
  try {
    const login=await fetch(base+'/login',{method:'POST',credentials:'include'});
    const me=await fetch(base+'/me',{credentials:'include',cache:'no-store'});
    out.textContent=JSON.stringify({base,login:login.status,me:me.status,body:await me.text()},null,2);
  } catch(e) { out.textContent='連線失敗：'+e.message }
}
document.getElementById('cross').onclick=()=>run('http://localhost:${port}');
document.getElementById('same').onclick=()=>run('');
</script></html>`
function handler(req,res) {
  if (req.headers.origin === `http://127.0.0.1:${port}`) {
    res.setHeader('Access-Control-Allow-Origin', req.headers.origin)
    res.setHeader('Access-Control-Allow-Credentials', 'true')
    res.setHeader('Vary', 'Origin')
  }
  res.setHeader('Cache-Control','no-store')
  if (req.url === '/' && req.method === 'GET') { res.writeHead(200,{'Content-Type':'text/html; charset=utf-8'}); return res.end(page) }
  if (req.url === '/login' && req.method === 'POST') { res.writeHead(200,{'Set-Cookie':'ymes_cookie_probe=1; Path=/; HttpOnly; SameSite=Lax','Content-Type':'text/plain'}); return res.end('fake login') }
  if (req.url === '/me' && req.method === 'GET') { const ok=/(?:^|;\s*)ymes_cookie_probe=1(?:;|$)/.test(req.headers.cookie||''); res.writeHead(ok?200:401,{'Content-Type':'text/plain'}); return res.end(ok?'cookie present':'cookie absent') }
  res.writeHead(404).end()
}
const v4=http.createServer(handler), v6=http.createServer(handler)
v4.listen(port,'127.0.0.1',()=>console.log(`http://127.0.0.1:${port}/`))
v6.on('error', e=>{ if(e.code!=='EADDRNOTAVAIL') { console.error(e); process.exitCode=1; v4.close() } })
v6.listen({port,host:'::1',ipv6Only:true})

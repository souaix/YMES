// Synthetic API for a real Vite/App.vue browser check. It listens only on loopback.
const http = require('node:http')
const user = {userNo:'QA-USER', displayName:'合成使用者', mustChangePassword:false}
const server = http.createServer((req,res) => {
  res.setHeader('Cache-Control','no-store')
  res.setHeader('Content-Type','application/json; charset=utf-8')
  const cookie = /(?:^|;\s*)ymes_vue_cookie_probe=1(?:;|$)/.test(req.headers.cookie||'')
  if (req.url === '/auth/login' && req.method === 'POST') {
    let text=''
    req.on('data', c=>{ text+=c; if(text.length>4096) req.destroy() })
    return req.on('end',()=>{
      let payload; try { payload=JSON.parse(text) } catch { res.writeHead(400).end('{}'); return }
      if(payload.username!=='QA' || payload.password!=='QA') { res.writeHead(401).end('{}'); return }
      res.setHeader('Set-Cookie','ymes_vue_cookie_probe=1; Path=/; HttpOnly; SameSite=Lax')
      res.writeHead(200).end(JSON.stringify(user))
    })
  }
  if (req.url === '/auth/me' && req.method === 'GET') { res.writeHead(cookie?200:401).end(cookie?JSON.stringify(user):'{}'); return }
  if (req.url === '/api/navigation/menu-tree' && req.method === 'GET') { res.writeHead(cookie?200:401).end(cookie?'{"modules":[]}':'{}'); return }
  if (req.url === '/auth/logout' && req.method === 'POST') { res.setHeader('Set-Cookie','ymes_vue_cookie_probe=; Path=/; HttpOnly; SameSite=Lax; Max-Age=0'); res.writeHead(204).end(); return }
  res.writeHead(404).end('{}')
})
server.listen(55390,'127.0.0.1',()=>console.log('Synthetic API on 127.0.0.1:55390'))

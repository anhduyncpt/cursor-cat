import {spawn} from 'node:child_process';
import {mkdtempSync,writeFileSync} from 'node:fs';
import {tmpdir} from 'node:os';
import {join} from 'node:path';
import {setTimeout as delay} from 'node:timers/promises';
const profile=mkdtempSync(join(tmpdir(),'pounce-demo-'));
const chrome=spawn('C:/Program Files/Google/Chrome/Application/chrome.exe',['--headless=new','--mute-audio','--no-first-run','--no-default-browser-check','--disable-background-networking','--user-data-dir='+profile,'--remote-debugging-port=0','--window-size=1200,900','about:blank'],{stdio:['ignore','ignore','pipe']});
let sock;
try {
 const port=await new Promise((ok,fail)=>{chrome.stderr.on('data',data=>{let m=data.toString().match(/DevTools listening on ws:\/\/127.0.0.1:(\d+)/);if(m)ok(m[1])});chrome.on('error',fail);setTimeout(()=>fail(Error('browser')),8000).unref()});
 const tabs=await (await fetch('http://127.0.0.1:'+port+'/json/list')).json();
 sock=new WebSocket(tabs.find(t=>t.type==='page').webSocketDebuggerUrl);
 await new Promise(ok=>sock.onopen=ok);
 let seq=0;const q=new Map();sock.onmessage=e=>{let m=JSON.parse(e.data);if(m.id)q.get(m.id)(m.result)};
 function call(method,params={}){return new Promise(ok=>{q.set(++seq,ok);sock.send(JSON.stringify({id:seq,method,params}))})}
 async function dom(expression){return (await call('Runtime.evaluate',{expression,returnByValue:true})).result.value}
 await call('Page.navigate',{url:'https://play.catcursor.space/#sheet'});
 for(let i=0;i<60;i++){await delay(200);if(await dom('document.body?.innerText.includes("Roll")'))break}
 for(const clip of ['loading','stretch']){
  await dom(`document.querySelector('button.b[data-clip="${clip}"]').click()`);await delay(900);
  const shot=await call('Page.captureScreenshot',{format:'png',clip:{x:80,y:90,width:575,height:450,scale:1}});writeFileSync(join(profile,clip+'.png'),Buffer.from(shot.data,'base64'));console.log(join(profile,clip+'.png'));
 }
} finally {if(sock)sock.close();chrome.kill()}

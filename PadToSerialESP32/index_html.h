#pragma once
#include <pgmspace.h>
const char INDEX_HTML[] PROGMEM = R"rawliteral(<!doctype html>
<html lang="ja"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>PadToSerial32</title>
<style>
:root{--bg:#edf0f3;--card:#fff;--ink:#1b2430;--mute:#5b6675;--line:#c9d0d9;--acc:#0a6fd8;--hot:#d9480f;color-scheme:light}
@media(prefers-color-scheme:dark){:root{--bg:#14181d;--card:#1d232b;--ink:#e6eaef;--mute:#9aa5b4;--line:#35404d;--acc:#5aa8ff;--hot:#ff9150;color-scheme:dark}}
*{box-sizing:border-box}
body{margin:0;background:var(--bg);color:var(--ink);font:15px/1.5 system-ui,-apple-system,"Hiragino Sans","Yu Gothic UI",Meiryo,sans-serif}
main{max-width:860px;margin:0 auto;padding:12px}
header{display:flex;align-items:center;gap:12px;margin:4px 0 12px}
h1{font-size:20px;margin:0}h2{font-size:15px;margin:0 0 8px}
section{background:var(--card);border:1px solid var(--line);border-radius:6px;padding:12px;margin-bottom:12px}
.pads{display:grid;grid-template-columns:1fr 1fr;gap:12px}
@media(max-width:640px){.pads{grid-template-columns:1fr}}
.pads section{margin:0}
.row{display:flex;flex-wrap:wrap;gap:8px 16px;align-items:center;margin-bottom:8px}
.mute{color:var(--mute);font-weight:400}.note{color:var(--mute);font-size:13px;margin:6px 0 0}
button,input,select{font:inherit;color:inherit}
button{background:var(--card);border:1px solid var(--line);border-radius:4px;padding:6px 12px;cursor:pointer;min-height:36px}
button.pri{background:var(--acc);border-color:var(--acc);color:#fff}
button:focus-visible,input:focus-visible,select:focus-visible{outline:2px solid var(--acc);outline-offset:1px}
input[type=number],select{background:var(--card);border:1px solid var(--line);border-radius:4px;padding:5px 8px;width:7em}
table{width:100%;border-collapse:collapse;margin-bottom:8px}
th{font-weight:400;color:var(--mute);text-align:left;padding:2px 4px}
td{padding:3px 4px}
.cell{width:100%}select{width:auto;min-width:7em}
.cell.wait{border-color:var(--hot);color:var(--hot);border-width:2px}
.tests{display:flex;flex-wrap:wrap;gap:4px}.tests button{min-width:38px;padding:4px 8px;touch-action:none}
.live{min-height:1.5em;color:var(--hot);font-weight:600}
body.snes .bt,body:not(.snes) .sf{display:none}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(230px,1fr));gap:8px 16px}
.grid label{display:flex;justify-content:space-between;align-items:center;gap:8px}
#st{font-weight:600;margin-left:auto}#lang{flex:none;white-space:nowrap}#st.on{color:var(--acc)}
</style></head><body><main>
<header><h1>PadToSerial32</h1><span id="st"></span><button id="lang">English</button></header>

<section><h2 data-en="Output">出力</h2>
<div class="row"><b data-en="Mode">送り方</b>
<label><input type="radio" name="md" value="0"> <span data-en="2 players, 3 buttons (all but SNES)">2人3ボタン(SNES以外)</span></label>
<label><input type="radio" name="md" value="1"> <span data-en="1 player, 4 buttons (Mega Drive / PC Engine)">1人4ボタン(メガドライブ・PCエンジン)</span></label>
<label><input type="radio" name="md" value="2"> <span data-en="SNES (2 players)">SNES(2人)</span></label></div>
<div class="row"><button id="sb" class="pri"></button><span id="sst"></span></div>
<p class="note" data-en="2 players, 3 buttons: 2 bytes from GPIO25 (1P, then 2P). 1 player, 4 buttons: GPIO25 = 1P, GPIO26 = 2P (1 byte each). SNES: 2 bytes for 1P, then 2 bytes for 2P, from GPIO25. Button assignments for SNES are kept apart from those of the other modes. A mode chosen here returns to “Mode at power-on” after a power cycle. Holding two controller buttons (set below) for 1 second also steps through the modes. The blinking of the LED on the board shows the mode: slow = 2 players, 3 buttons, medium = 1 player, 4 buttons, fast = SNES.">2人3ボタン: GPIO25 から 1P→2P の順に2バイト送ります。1人4ボタン: GPIO25=1P、GPIO26=2P(各1バイト)。SNES: GPIO25 から 1P→2P の順に2バイトずつ送ります。ボタンの割り当ては、SNESとそれ以外で別です。ここで変えた送り方は電源を切ると「起動時のモード」に戻ります。コントローラの2ボタン(下の設定)を1秒同時に押しても、順に切り替わります。いまの送り方は本体のLEDの点滅で分かります(遅い=2人3ボタン、中くらい=1人4ボタン、速い=SNES)。</p></section>

<div class="pads" id="pads"></div>

<section style="margin-top:12px"><h2 data-en="Settings">設定</h2>
<div class="grid">
<label><span data-en="Mode at power-on">起動時のモード</span><select id="boot"><option value="0" data-en="2 players, 3 buttons">2人3ボタン</option><option value="1" data-en="1 player, 4 buttons">1人4ボタン</option><option value="2">SNES</option></select></label>
<label><span data-en="Start sending at power-on">起動したらすぐ送る</span><input type="checkbox" id="auto"></label>
<label><span data-en="Swap 1P and 2P">1Pと2Pを入れ替える</span><input type="checkbox" id="swap"></label>
<label><span data-en="Left stick also controls direction">左スティックでも方向を入れる</span><input type="checkbox" id="ls"></label>
<label><span data-en="Stick dead zone (%)">スティックのデッドゾーン(%)</span><input type="number" id="dead" min="0" max="100"></label>
<label><span data-en="Remap PS3-compatible pads">PS3互換パッドのボタンを並べ替える</span><input type="checkbox" id="ps3"></label>
<label><span data-en="Send interval (ms)">送信間隔(ms)</span><input type="number" id="per" min="4" max="100"></label>
<label><span data-en="Baud rate (bps)">ボーレート(bps)</span><input type="number" id="baud" min="300" max="2000000"></label>
<label><span data-en="Enable Wi-Fi at power-on">起動時にWi-Fiを有効にする</span><input type="checkbox" id="ap"></label>
</div>
<div class="row" style="margin-top:12px"><b data-en="Mode switch (hold two controller buttons for 1 second)">モード切替(コントローラの2ボタンを1秒同時押し)</b>
<button class="cell" data-p="x" data-k="c" data-b="0" style="width:8em"></button><span>+</span>
<button class="cell" data-p="x" data-k="c" data-b="1" style="width:8em"></button></div>
<div class="row"><button id="save" class="pri" data-en="Save">保存</button><button id="forget" data-en="Forget paired controllers">ペアリングを削除</button><span id="msg" class="mute"></span></div>
<p class="note" data-en="Rapid fire is about 12.5 shots/s. Wi-Fi can delay or disconnect Bluetooth, so hold the BOOT button for 1 second to turn it off when you have finished. To assign a button, click a box and press a button on the controller (in the SNES mode, the D-pad works too). Click again or right-click to clear, Esc to cancel.">連射は約12.5回/秒です。Wi-FiはBluetoothの遅延や切断の原因になるため、設定が終わったら本体のBOOTボタンを1秒押して切ってください。ボタンの割り当ては枠をクリックしてからコントローラのボタン(SNESでは十字キーも)を押します。もう一度クリックか右クリックで消去、Escで中止します。</p></section>

<script>
const N=['A','B','X','Y','L1','R1','L2','R2','L3','R3','SYSTEM','SELECT','START','CAPTURE'],D={16:'↑',17:'↓',18:'←',19:'→'};
// SNES: [送る順の番号, 表の名前, テストのボタンの名前, 英語の名前]。番号 6 からは連射もできる
const S=[[0,'上','↑','Up'],[1,'下','↓','Down'],[2,'左','←','Left'],[3,'右','→','Right'],[6,'① (A)','①'],[7,'② (B)','②'],[8,'X','X'],[9,'Y','Y'],[5,'SELECT','SELECT'],[4,'START','START'],[10,'SL','SL'],[11,'SR','SR']];
const nm=b=>D[b]||N[b]||'';
const $=s=>document.querySelector(s),$$=s=>document.querySelectorAll(s);
// 表示の言語: ブラウザの言語に合わせる。右上のボタンで切り替えて、ブラウザに覚える。英語は data-en に書く
let en;try{en=localStorage.getItem('lang')}catch(e){}
en=en?en=='en':!/^ja/i.test(navigator.language||'ja');
const L=(j,e)=>en?e:j;
let H=[[-1,-1,-1,-1],[-1,-1,-1,-1]],T=[[-1,-1,-1,-1],[-1,-1,-1,-1]],SH=[[],[]],ST=[[],[]],C=[-1,-1],last=[0,0],learn=null,busy=false,sending=false,snesUi=false,tm=null;

$('#pads').innerHTML=[0,1].map(p=>`<section><h2>${p+1}P <span class="mute" id="pn${p}"></span></h2>
<div class="bt"><table><tr><th></th><th data-en="While held">押している間</th><th data-en="Rapid fire">連射</th></tr>
${[0,1,2,3].map(b=>`<tr><th data-en="Button ${b+1}">ボタン${b+1}</th>
<td><button class="cell" data-p="${p}" data-k="h" data-b="${b}"></button></td>
<td><button class="cell" data-p="${p}" data-k="t" data-b="${b}"></button></td></tr>`).join('')}</table>
<div class="tests">${[['u','↑'],['d','↓'],['l','←'],['r','→'],['0','1'],['1','2'],['2','3'],['3','4']].map(([v,t])=>`<button data-p="${p}" data-v="${v}">${t}</button>`).join('')}</div>
<p class="note" data-en="The input is sent while you hold the button. Button 4 is sent only in the 1-player, 4-button mode.">ボタンを押している間、その入力を送ります。ボタン4は1人4ボタンのときだけ送ります。</p></div>
<div class="sf"><table><tr><th></th><th data-en="While held">押している間</th><th data-en="Rapid fire">連射</th></tr>
${S.map(([i,n,,e])=>`<tr><th data-en="${e||n}">${n}</th>
<td><button class="cell" data-p="${p}" data-k="sh" data-b="${i}"></button></td>
<td>${i>5?`<button class="cell" data-p="${p}" data-k="st" data-b="${i}"></button>`:''}</td></tr>`).join('')}</table>
<div class="tests">${S.map(([i,,t])=>`<button data-p="${p}" data-v="s${i}">${t}</button>`).join('')}</div>
<p class="note" data-en="The input is sent while you hold the button. ① ② X Y are the SNES A B X Y; SL / SR are L / R.">ボタンを押している間、その入力を送ります。① ② X Y は SNES の A B X Y、SL・SR は L・R です。</p></div>
<div class="live" id="lv${p}"></div></section>`).join('');

function render(){$$('.cell').forEach(e=>{const a=arr(e)[e.dataset.b];
e.classList.toggle('wait',learn===e);e.textContent=learn===e?L('ボタンを押す…','Press a button…'):(a>=0?nm(a):'-')})}
const arr=e=>e.dataset.k=='c'?C:{h:H,t:T,sh:SH,st:ST}[e.dataset.k][e.dataset.p];
function setCell(e,v){const a=arr(e),b=+e.dataset.b;if(e.dataset.k=='c'&&v>=0&&a[1-b]==v)a[1-b]=-1;a[b]=v}
document.addEventListener('click',e=>{const c=e.target.closest('.cell');if(!c)return;
if(learn===c){setCell(c,-1);learn=null}else learn=c;render()});
document.addEventListener('contextmenu',e=>{const c=e.target.closest('.cell');if(!c)return;e.preventDefault();setCell(c,-1);learn=null;render()});
document.addEventListener('keydown',e=>{if(e.key=='Escape'){learn=null;render()}});

function lang(){document.documentElement.lang=L('ja','en');
$$('[data-en]').forEach(e=>{if(!e.dataset.ja)e.dataset.ja=e.textContent;e.textContent=L(e.dataset.ja,e.dataset.en)});
$('#lang').textContent=L('English','日本語');$('#st').textContent=L('接続中…','Connecting…');$('#msg').textContent='';render()}
$('#lang').onclick=()=>{en=!en;try{localStorage.setItem('lang',en?'en':'ja')}catch(e){}lang()};
lang();

const stopTest=()=>{clearInterval(tm);tm=null};
document.addEventListener('pointerdown',e=>{const t=e.target.closest('[data-v]');if(!t)return;
const p=+t.dataset.p,v=t.dataset.v,bit=v[0]=='s'?SH[p][+v.slice(1)]:/\d/.test(v)?H[p][+v]:{u:16,d:17,l:18,r:19}[v];
if(!(bit>=0))return;const go=()=>fetch(`/api/test?p=${p}&v=${2**bit}`).catch(()=>{});go();tm=setInterval(go,100)});
['pointerup','pointercancel','pointerleave'].forEach(n=>document.addEventListener(n,stopTest,true));

async function poll(){if(busy)return;busy=true;
try{const s=await(await fetch('/api/state')).json();sending=!!s.send;
$('#st').textContent=sending?L('送信中','Sending'):L('止まっています','Stopped');$('#st').classList.toggle('on',sending);
$('#sb').textContent=sending?L('止める','Stop sending'):L('送る','Start sending');$('#sst').textContent=sending?L('送信しています','Sending'):L('止まっています','Stopped');
$$('input[name=md]').forEach(r=>r.checked=(+r.value==s.mode));
if(document.body.classList.toggle('snes',s.mode==2)!=snesUi){snesUi=!snesUi;if(learn&&learn.dataset.p!='x'){learn=null;render()}}
s.pads.forEach((d,p)=>{$('#pn'+p).textContent=d.c?d.n||L('接続中','Connected'):L('未接続','Not connected');
const on=[];for(let b=0;b<20;b++)if(d.m>>>b&1)on.push(nm(b));$('#lv'+p).textContent=on.join(' ');
if(learn&&(learn.dataset.p=='x'||+learn.dataset.p==p)){const r=(d.m&~last[p])&(learn.dataset.k[0]=='s'?0xF3FFF:0x3FFF);
if(r){const b=31-Math.clz32(r&-r);setCell(learn,b);learn=null;render()}}last[p]=d.m})
}catch(e){$('#st').textContent=L('接続が切れました','Connection lost');$('#st').classList.remove('on')}busy=false}
setInterval(poll,100);

$$('input[name=md]').forEach(r=>r.onchange=()=>fetch('/api/mode?m='+r.value));
$('#sb').onclick=()=>fetch('/api/send?on='+(sending?0:1));
$('#forget').onclick=async()=>{if(confirm(L('登録済みのコントローラをすべて忘れます。よろしいですか？','Forget all paired controllers?'))){await fetch('/api/forget');$('#msg').textContent=L('削除しました。コントローラを再接続してください','Done. Connect the controllers again.')}};
$('#save').onclick=async()=>{const q=new URLSearchParams({boot:$('#boot').value,ap:+$('#ap').checked,auto:+$('#auto').checked,
swap:+$('#swap').checked,ls:+$('#ls').checked,ps3:+$('#ps3').checked,dead:$('#dead').value,per:$('#per').value,baud:$('#baud').value,h:H.flat().join(),t:T.flat().join(),sh:SH.flat().join(),st:ST.flat().join(),cb:C.join()});
try{await fetch('/api/cfg',{method:'POST',headers:{'Content-Type':'application/x-www-form-urlencoded'},body:q});$('#msg').textContent=L('保存しました','Saved')}
catch(e){$('#msg').textContent=L('保存できませんでした。接続を確認してください','Could not save. Check the connection.')}};
(async()=>{const c=await(await fetch('/api/cfg')).json();
$('#boot').value=c.boot;$('#ap').checked=!!c.ap;$('#auto').checked=!!c.auto;$('#swap').checked=!!c.swap;$('#ls').checked=!!c.ls;$('#ps3').checked=!!c.ps3;
$('#dead').value=c.dead;$('#per').value=c.per;$('#baud').value=c.baud;
for(let i=0;i<8;i++){H[i>>2][i&3]=c.h[i];T[i>>2][i&3]=c.t[i]}
SH=[c.sh.slice(0,12),c.sh.slice(12)];ST=[c.st.slice(0,12),c.st.slice(12)];C=c.cb;render()})();
</script></main></body></html>)rawliteral";

// Reuse the approved SVG characters; redraw only eyes, eyebrows and mouth.
const fs=require('node:fs'),path=require('node:path');
const {chromium}=require(process.env.BLOOM_PLAYWRIGHT_PATH||'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const project=path.resolve(__dirname,'..'), source=path.resolve(project,'../../../02_Playable_Preview/Validation_12/art');
const out=path.resolve(process.argv[2]||path.join(project,'Logs/Expressions'));
const eyes='<ellipse cx="-18" cy="-5" rx="7" ry="10" fill="#263D37"/><ellipse cx="18" cy="-5" rx="7" ry="10" fill="#263D37"/>';
const shine='<circle cx="-20" cy="-9" r="2.3" fill="#FFFDF4"/><circle cx="16" cy="-9" r="2.3" fill="#FFFDF4"/>';
const mouth='M-7 11 Q0 19 7 11';
(async()=>{
 fs.mkdirSync(out,{recursive:true});
 const browser=await chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH||'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});
 try {
  const page=await browser.newPage({viewport:{width:512,height:512}});
  const variants=[];
  for(const friend of ['pip','nori'])for(const sad of [false,true])for(const lid of ['','-half','-blink']){
   if(!sad&&!lid)continue;
   let svg=fs.readFileSync(path.join(source,friend+'.svg'),'utf8');
   if(!svg.includes(eyes)||!svg.includes(shine)||!svg.includes(mouth))throw Error('Character source changed');
   let eye=eyes;
   if(lid==='-half')eye='<ellipse cx="-18" cy="-3" rx="7" ry="3.5" fill="#263D37"/><ellipse cx="18" cy="-3" rx="7" ry="3.5" fill="#263D37"/>';
   if(lid==='-blink')eye='<path d="M-25 -5 Q-18 1 -11 -5 M11 -5 Q18 1 25 -5" stroke="#263D37" stroke-width="3.2" stroke-linecap="round"/>';
   if(sad){
    if(!lid)eye=eyes.replaceAll('cy="-5"','cy="-2"').replaceAll('ry="10"','ry="7.5"');
    eye+='<path d="M-26 -17 Q-18 -14 -11 -20 M11 -20 Q18 -14 26 -17" stroke="#795735" stroke-width="2.5" stroke-linecap="round"/>';
    svg=svg.replace(mouth,'M-7 17 Q0 9 7 17');
   }
   svg=svg.replace(eyes,eye).replace(shine,lid?'':sad?shine.replaceAll('cy="-9"','cy="-5"'):shine);
   const name=friend+(sad?'-sad':'')+lid;
   fs.writeFileSync(path.join(out,name+'.svg'),svg);
   await page.setContent('<style>html,body{margin:0;background:transparent}img{width:512px;height:512px;object-fit:contain}</style><img src="data:image/svg+xml;base64,'+Buffer.from(svg).toString('base64')+'">');
   await page.locator('img').evaluate(n=>n.decode());
   const png=await page.screenshot({omitBackground:true});
   fs.writeFileSync(path.join(out,name+'.png'),png);fs.writeFileSync(path.join(out,name+'.txt'),png.toString('base64')+'\n');
   variants.push({name,svg});
  }
  await page.setViewportSize({width:780,height:400});
  const cards=['pip-half','pip-blink','pip-sad','nori-half','nori-blink','nori-sad'];
  await page.setContent('<style>body{margin:0;padding:20px;background:#fbf8ed;font:16px sans-serif;color:#315b3a;display:grid;grid-template-columns:repeat(3,1fr);gap:8px}.card{text-align:center}svg{height:145px;display:block;margin:auto}</style>'+cards.map(name=>'<div class="card">'+variants.find(v=>v.name===name).svg+'<span>'+name.replaceAll('-',' ')+'</span></div>').join(''));
  fs.writeFileSync(path.join(out,'expressions-preview.png'),await page.screenshot());
  console.log('Exported '+variants.length+' expression textures.');
 }finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});

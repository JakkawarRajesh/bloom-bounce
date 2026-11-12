// Deterministic sprite poses from the same editable SVG, matching the existing character pipeline.
const fs=require('node:fs'),path=require('node:path');
const {chromium}=require(process.env.BLOOM_PLAYWRIGHT_PATH||'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const project=path.resolve(__dirname,'..'),original=path.resolve(project,'../../../02_Playable_Preview/Validation_12/art');
const source=path.join(__dirname,'Art'),out=path.join(project,'Assets/Resources/Art'),preview=path.join(project,'Logs/MallowArt');
(async()=>{
 fs.mkdirSync(preview,{recursive:true});
 const browser=await chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH||'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});
 try{
  const page=await browser.newPage({viewport:{width:512,height:512},deviceScaleFactor:1});const assets={};
  const base=fs.readFileSync(path.join(source,'mallow.svg'),'utf8');
  for(const sad of [false,true])for(const lid of ['','-half','-blink']){
   let svg=base;
   if(lid){const eyes=lid==='-half'?'<ellipse cx="-17" cy="-2" rx="7" ry="3.5" fill="#3C3842"/><ellipse cx="17" cy="-2" rx="7" ry="3.5" fill="#3C3842"/>':'<path d="M-24 -4 Q-17 2 -10 -4 M10 -4 Q17 2 24 -4" stroke="#3C3842" stroke-width="2.8" stroke-linecap="round"/>';
    svg=svg.replace(/<g id="eyes">.*?<\/g>/,'<g id="eyes">'+eyes+'</g>');}
   if(sad){svg=svg.replace(/<g id="mouth">.*?<\/g>/,'<g id="mouth"><path d="M-6 16 Q0 10 6 16" stroke="#624D57" stroke-width="2.2" stroke-linecap="round"/></g>');
    svg=svg.replace('</svg>','<path d="M-24 -18 Q-17 -14 -11 -20 M11 -20 Q17 -14 24 -18" stroke="#827298" stroke-width="2.2" stroke-linecap="round"/></svg>');}
   assets['mallow'+(sad?'-sad':'')+lid]=svg;
  }
  assets['mallow-home']=fs.readFileSync(path.join(original,'nori-home.svg'),'utf8').replaceAll('#98D8C8','#C7B6E8').replaceAll('#638E78','#827298').replaceAll('#F0FFF0','#F3E9FF').replaceAll('#587968','#81708F');
  fs.writeFileSync(path.join(source,'mallow-home.svg'),assets['mallow-home']);
  for(const [name,svg]of Object.entries(assets)){
   fs.writeFileSync(path.join(preview,name+'.svg'),svg);
   await page.setContent('<style>html,body{margin:0;background:transparent}img{width:512px;height:512px;object-fit:contain}</style><img src="data:image/svg+xml;base64,'+Buffer.from(svg).toString('base64')+'">');
   await page.locator('img').evaluate(n=>n.decode());const png=await page.screenshot({omitBackground:true});
   fs.writeFileSync(path.join(preview,name+'.png'),png);fs.writeFileSync(path.join(out,name+'.txt'),png.toString('base64')+'\n');
  }
  await page.setViewportSize({width:900,height:520});
  const tile=(name,svg,small=false)=>'<div class="card '+(small?'small':'')+'">'+svg+'<span>'+name+'</span></div>';
  await page.setContent('<style>body{margin:0;background:#fff9ed;color:#385946;font:16px "Trebuchet MS",sans-serif;padding:20px;box-sizing:border-box}h1{margin:0 0 12px;font-size:22px}.row{display:flex;gap:16px}.card{background:#e6eecf;border-radius:22px;display:flex;align-items:center;justify-content:center;flex-direction:column;width:200px;height:230px}.card svg{height:180px;width:180px}.small{margin-top:18px;height:110px;width:126px}.small svg{width:64px;height:64px}.small span{font-size:12px;margin-top:6px}</style><h1>Mallow · a new friend from Level 13</h1><div class="row">'+tile('Pip · all levels',fs.readFileSync(path.join(original,'pip.svg'),'utf8'))+tile('Nori · levels 1–12',fs.readFileSync(path.join(original,'nori.svg'),'utf8'))+tile('Mallow · levels 13–24',assets.mallow)+tile('Mallow’s home',assets['mallow-home'])+'</div><div class="row">'+['mallow','mallow-half','mallow-blink','mallow-sad','mallow-sad-half','mallow-sad-blink'].map(n=>tile(n.replaceAll('mallow','').replaceAll('-',' ').trim()||'Happy',assets[n],true)).join('')+'</div>');
  fs.writeFileSync(path.join(preview,'mallow-preview.png'),await page.screenshot());
  console.log('Exported 6 Mallow poses, matching home and preview. Original character assets untouched.');
 }finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});

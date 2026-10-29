const fs=require('node:fs'),path=require('node:path');
const {chromium}=require(process.env.BLOOM_PLAYWRIGHT_PATH||'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const project=path.resolve(__dirname,'..'),source=path.resolve(project,'../../../02_Playable_Preview/Validation_12');
(async()=>{
 const browser=await chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH||'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});
 try{
 const page=await browser.newPage({viewport:{width:512,height:512},colorScheme:'light',reducedMotion:'reduce'}),files={};
 for(const name of ['pip','nori','pip-home','nori-home','rock','pond','lily']){
  const svg=fs.readFileSync(path.join(source,'art',name+'.svg'),'utf8');
  await page.setContent('<style>html,body{margin:0;background:transparent}img{width:512px;height:512px;object-fit:contain}</style><img src="data:image/svg+xml;base64,'+Buffer.from(svg).toString('base64')+'">');
  await page.locator('img').evaluate(n=>n.decode());files[name]=(await page.screenshot({omitBackground:true})).toString('base64');
 }
 const template=fs.readFileSync(path.join(source,'play-template.html'),'utf8'),css=template.match(/<style>([\s\S]*?)<\/style>/)[1];
 const js=fs.readFileSync(path.join(source,'play-ui.js'),'utf8'),flower=new Function('return '+js.match(/const flower=\(\)=>(.*?);\r?\n/)[1])();
 for(const [name,cls]of [['bud',''],['flower','used'],['thirsty','dry']]){
  await page.setContent('<style>'+css+'</style><style>html,body{margin:0;background:transparent}#bloom-validation{padding:0;width:512px;height:512px;background:transparent}#bloom-validation .garden{position:relative;width:512px;height:512px;max-width:none;padding:0;margin:0;background:transparent}#bloom-validation .bud{width:512px;height:512px;left:0;top:0;background:transparent;border:0}</style><div id="bloom-validation"><div class="garden"><div class="bud '+cls+'">'+flower+'</div></div></div>');
  files[name]=(await page.screenshot({omitBackground:true})).toString('base64');
 }
 if(process.argv.includes('--stdout'))process.stdout.write(JSON.stringify(files));
 else{const out=path.join(project,'Assets/Resources/Art');fs.mkdirSync(out,{recursive:true});for(const [name,data]of Object.entries(files))fs.writeFileSync(path.join(out,name+'.txt'),data+'\n');console.log('Exported '+Object.keys(files).length+' embedded PNG textures.');}
 }finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});

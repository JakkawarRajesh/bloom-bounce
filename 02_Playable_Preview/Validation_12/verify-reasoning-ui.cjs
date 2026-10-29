const assert=require('node:assert/strict'),{execFileSync}=require('node:child_process'),path=require('node:path');
const {chromium}=require(process.env.BLOOM_PLAYWRIGHT_PATH||'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const R=require('./rules.js'),{audit}=require('./reasoning-audit.cjs'),levels=require('./levels.json');
const html=execFileSync(process.execPath,[path.join(__dirname,'build.cjs'),'all','--standalone'],{encoding:'utf8'});
(async()=>{const browser=await chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH||'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});try{
 const records=[];
 for(const width of [320,736])for(const colorScheme of ['light','dark']){
  const page=await browser.newPage({viewport:{width,height:1100},colorScheme,reducedMotion:'reduce'}),errors=[];page.on('pageerror',e=>errors.push(e.message));await page.setContent(html);
  const click=id=>page.locator('[data-bud="'+id+'"]').click(),picker=page.locator('[data-ui="level-select"]');
  const b=levels[0],a=audit(b),choice=a.decisions.find(d=>d.traps.some(t=>t.outcome==='playing'&&t.runway>=1)),wrong=choice.traps.find(t=>t.outcome==='playing'&&t.runway>=1);
  for(const id of [...choice.used,wrong.bud])await click(id);await page.locator('[data-ui="check"]').click();assert.match(await page.locator('[data-ui="status"]').textContent(),/Undo 1 bloom to return/);await page.locator('[data-ui="undo"]').click();await page.locator('[data-ui="check"]').click();assert.match(await page.locator('[data-ui="status"]').textContent(),/route home still exists/);
  await picker.selectOption('v3-11');const route=R.solver(levels[10]).solve(R.initial(levels[10])).path;
  for(const id of route.slice(0,4))await click(id);
  const pet=await page.locator('.pet.nori .pet-art').boundingBox();const arrow=await page.locator('.current .arrow').evaluateAll(nodes=>nodes.map(n=>{const r=n.getBoundingClientRect();return {x:r.x,y:r.y,w:r.width,h:r.height};}));
  assert.equal(await page.locator('.pet.nori').evaluate(n=>n.classList.contains('on-current')),true);
  for(const r of arrow)assert.ok(r.y+r.h<=pet.y||pet.y+pet.height<=r.y||r.x+r.w<=pet.x||pet.x+pet.width<=r.x,'A current arrow remains readable beside its occupant');
  assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
  if(process.argv.includes('--preview')&&width===320&&colorScheme==='light')console.log(JSON.stringify({png:(await page.locator('.garden').screenshot()).toString('base64')}));
  for(const id of route.slice(4))await click(id);assert.match(await page.locator('[data-ui="status"]').textContent(),/Everyone home/);assert.deepEqual(errors,[]);records.push({width,colorScheme,passed:true});await page.close();
 }
 if(!process.argv.includes('--preview'))console.log(JSON.stringify({passed:true,puzzleRevision:4,routeRecovery:true,occupiedCurrentArrows:true,records},null,2));
}finally{await browser.close();}})().catch(e=>{console.error(e);process.exitCode=1;});

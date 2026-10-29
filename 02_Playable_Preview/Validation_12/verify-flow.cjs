const assert=require('node:assert/strict'),path=require('node:path'),{execFileSync}=require('node:child_process');
const {chromium}=require(process.env.BLOOM_PLAYWRIGHT_PATH||'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const R=require('./rules.js'),S=require('./session.js'),C=require('./campaign.js'),levels=require('./levels.json');
const solution=b=>R.solver(b).solve(R.initial(b)).path;
const html=execFileSync(process.execPath,[path.join(__dirname,'build.cjs'),'all','--standalone'],{encoding:'utf8'});
const launch=()=>chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH||'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});
const legacy={version:'bb-campaign-v3',active:'v3-04',earned:levels.map(b=>b.id),progress:{'v3-01':{moves:['A'],hint:0},'v3-04':{moves:['E','B','A','C'],hint:0}}};
const migrated=C.restore(legacy,levels);assert.equal(migrated.earned.length,12);assert.deepEqual(migrated.progress,{});assert.deepEqual(migrated.updated,levels.map(b=>b.id));
function wrongPath(b,s=R.initial(b),prefix=[]){for(const bud of b.buds){const n=R.step(b,s,bud.id);if(n===s)continue;const p=[...prefix,bud.id];if(n.bad.some(v=>/cannot enter/.test(v.reason)))return p;if(n.outcome==='playing'){const found=wrongPath(b,n,p);if(found)return found;}}return null;}
const badPath=wrongPath(levels[11]);assert.ok(badPath);
(async()=>{const browser=await launch();try{
 const page=await browser.newPage({viewport:{width:390,height:1100},reducedMotion:'no-preference'}),errors=[];page.on('pageerror',e=>errors.push(e.message));
 async function load(value=null){await page.goto('about:blank');await page.evaluate(v=>{window.__writes=[];window.openai={widgetState:v,setWidgetState:async x=>{window.__writes.push(x);window.openai.widgetState=x;}};},value);await page.setContent(html);}
 const select=id=>page.locator('[data-ui="level-select"]').selectOption(id),click=id=>page.locator('[data-bud="'+id+'"]').click(),ready=()=>page.waitForFunction(()=>document.querySelector('[id^="bloom-campaign-"]').dataset.phase==='ready');
 await load({privateContent:legacy});assert.match(await page.locator('[data-ui="status"]').textContent(),/Updated garden/);assert.equal(await page.locator('[data-ui="collection"]').textContent(),'12 / 12 charms');assert.equal(await page.evaluate(()=>window.__writes.length),0);
 await load();for(const id of solution(levels[0]).slice(0,-1)){await click(id);await ready();}
 await page.evaluate(()=>{window.__phases=[];new MutationObserver(()=>window.__phases.push(document.querySelector('[id^="bloom-campaign-"]').dataset.phase)).observe(document.querySelector('[id^="bloom-campaign-"]'),{attributes:true,attributeFilter:['data-phase']});});
 await click(solution(levels[0]).at(-1));assert.equal(await page.locator('.pet.pip').evaluate(n=>getComputedStyle(n).opacity),'1');assert.equal(await page.locator('[data-ui="counter"]').textContent(),'0 / 1 home');assert.equal(await page.locator('[data-ui="next"]').isVisible(),false);await ready();assert.match(await page.locator('[data-ui="status"]').textContent(),/Everyone home/);
 assert.ok(await page.evaluate(()=>window.__phases.includes('bloom')&&window.__phases.includes('push')&&!window.__phases.includes('current')));
 await select('v3-11');await page.evaluate(()=>window.__phases=[]);for(const id of solution(levels[10])){await click(id);await ready();}assert.ok(await page.evaluate(()=>window.__phases.includes('current')&&window.__phases.indexOf('push')<window.__phases.indexOf('current')));
 await select('v3-02');await click(solution(levels[1])[0]);await page.locator('[data-ui="undo"]').click();await page.waitForTimeout(1200);assert.equal(await page.locator('[data-ui="taps"]').textContent(),'0 blooms · No timer');await click(solution(levels[1])[0]);await page.locator('[data-ui="retry"]').click();await page.waitForTimeout(1200);assert.equal(await page.locator('[data-ui="taps"]').textContent(),'0 blooms · No timer');
 await page.emulateMedia({reducedMotion:'reduce'});await load();await select('v3-12');for(const id of badPath)await click(id);assert.match(await page.locator('[data-ui="status"]').textContent(),/cannot enter/);assert.equal(await page.locator('[data-ui="next"]').isVisible(),false);assert.ok(await page.locator('.cell.danger:has(.home)').count());
 const s=R.replay(levels[11],badPath),bad=s.bad.find(v=>/cannot enter/.test(v.reason)),previous=bad.phase==='drift'?s.frames[0]:R.replay(levels[11],badPath.slice(0,-1)),safe=previous.pets.find(v=>v.id===bad.id);assert.equal(await page.locator('.pet.'+bad.id.toLowerCase()).evaluate(n=>parseFloat(n.style.left)),(safe.x+.5)*100/5);
 await page.locator('[data-ui="undo"]').click();assert.equal(await page.locator('.cell.danger').count(),0);assert.deepEqual(errors,[]);
 console.log(JSON.stringify({passed:true,rulesVersion:5,puzzleRevision:4,legacyCharmsPreserved:12,resetBoards:levels.map(b=>b.number),wrongHomePath:badPath,flowerPushCurrentOrder:true,delayedArrival:true,interruptibleUndoRetry:true},null,2));
}finally{await browser.close();}})().catch(e=>{console.error(e);process.exitCode=1;});

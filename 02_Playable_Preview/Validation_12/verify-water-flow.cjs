const assert=require('node:assert/strict'),path=require('node:path'),{execFileSync}=require('node:child_process');
const {chromium}=require(process.env.BLOOM_PLAYWRIGHT_PATH||'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const html=execFileSync(process.execPath,[path.join(__dirname,'build.cjs'),'4','--standalone'],{encoding:'utf8'});
(async()=>{const browser=await chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH||'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});try{
 const page=await browser.newPage({viewport:{width:320,height:1000},reducedMotion:'no-preference'}),errors=[];page.on('pageerror',e=>errors.push(e.message));await page.setContent(html);
 const ready=()=>page.waitForFunction(()=>document.querySelector('[id^="bloom-campaign-"]').dataset.phase==='ready');
 assert.equal(await page.locator('.bud.dry').count(),1);
 await page.locator('[data-bud="A"]').click();assert.match(await page.locator('[data-ui="status"]').textContent(),/thirsty/);assert.equal(await page.locator('[data-ui="taps"]').textContent(),'0 blooms · No timer');
 await page.locator('[data-bud="D"]').click();await page.waitForFunction(()=>!!document.querySelector('.water-drop'));assert.equal(await page.locator('[data-bud="A"]').evaluate(n=>n.classList.contains('dry')),true,'Bud stays dry while its water travels');
 await ready();assert.equal(await page.locator('.water-drop').count(),0);assert.equal(await page.locator('.bud.dry').count(),0);assert.match(await page.locator('[data-bud="A"]').textContent(),/Watered/);
 await page.locator('[data-ui="undo"]').click();assert.equal(await page.locator('.bud.dry').count(),1,'Undo restores dryness and movement together');
 await page.locator('[data-bud="D"]').click();await page.waitForFunction(()=>!!document.querySelector('.water-drop'));await page.locator('[data-ui="undo"]').click();await page.waitForTimeout(1150);assert.equal(await page.locator('.water-drop').count(),0);assert.equal(await page.locator('.bud.dry').count(),1,'An interrupted ripple cannot water a restored board');
 await page.locator('[data-ui="level-select"]').selectOption('v3-08');
 for(const id of ['G','F','A','C']){await page.locator('[data-bud="'+id+'"]').click();await ready();}
 assert.equal(await page.locator('[data-bud="B"]').evaluate(n=>n.classList.contains('dry')),true);
 await page.locator('[data-bud="D"]').click();await page.waitForFunction(()=>!!document.querySelector('.water-drop'));assert.equal(await page.locator('[data-bud="B"]').evaluate(n=>n.classList.contains('dry')),true);await ready();
 assert.equal(await page.locator('[data-bud="B"]').evaluate(n=>n.classList.contains('dry')),false);assert.equal(await page.locator('.lily').count(),1);
 // The named pond stays identifiable when a friend stands on its leaf.
 const label=await page.locator('.pond-label').boundingBox(),petLabel=await page.locator('.pet.pip .pet-name').boundingBox();
 assert.ok(label.y+label.height<=petLabel.y||petLabel.y+petLabel.height<=label.y||label.x+label.width<=petLabel.x||petLabel.x+petLabel.width<=label.x,'Pond and creature labels do not overlap');
 await page.locator('[data-bud="B"]').click();await ready();assert.match(await page.locator('[data-ui="status"]').textContent(),/Everyone home/);assert.equal(await page.locator('.lily').count(),0);
 await page.locator('[data-ui="undo"]').click();assert.equal(await page.locator('.lily').count(),1);assert.equal(await page.locator('.bud.dry').count(),0);
 await page.locator('[data-ui="undo"]').click();assert.equal(await page.locator('.bud.dry').count(),1);assert.deepEqual(errors,[]);
 console.log(JSON.stringify({passed:true,rulesVersion:5,checks:['dry tap feedback without spending a turn','shore bloom watering','visible droplet and delayed waking','undo restores dryness','interrupted ripple cleanup','lily arrival watering','lily departure and undo','pond label separation']},null,2));
}finally{await browser.close();}})().catch(e=>{console.error(e);process.exitCode=1;});

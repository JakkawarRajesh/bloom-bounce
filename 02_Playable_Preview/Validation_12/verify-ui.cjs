const assert=require('node:assert/strict');
const {execFileSync}=require('node:child_process');
const path=require('node:path');
const {chromium}=require(process.env.BLOOM_PLAYWRIGHT_PATH||'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const R=require('./rules.js');
const levels=require('./levels.json').sort((a,b)=>a.number-b.number);
const html=b=>execFileSync(process.execPath,[path.join(__dirname,'build.cjs'),String(b.number),'--standalone'],{encoding:'utf8'});
async function load(page,b){await page.setContent(html(b));await page.locator('.pet-art,.home-art,.terrain-art,.lily-art').evaluateAll(imgs=>Promise.all(imgs.map(img=>img.decode())));}
(async()=>{
  const browser=await chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH||'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});
  try{
    if(process.argv.includes('--preview')){
      const page=await browser.newPage({viewport:{width:Number(process.env.BLOOM_PREVIEW_WIDTH)||320,height:950},colorScheme:process.argv.includes('--dark')?'dark':'light',reducedMotion:'reduce'});
      const b=levels.find(b=>b.number===Number(process.env.BLOOM_PREVIEW_LEVEL))||levels.at(-1);await load(page,b);
      if(process.argv.includes('--won'))for(const id of R.solver(b).solve(R.initial(b)).path)await page.locator('[data-bud="'+id+'"]').click();
      if(process.env.BLOOM_PREVIEW_MOVES)for(const id of process.env.BLOOM_PREVIEW_MOVES.split(','))await page.locator('[data-bud="'+id+'"]').click();
      console.log(JSON.stringify({png:(await page.locator('.garden').screenshot()).toString('base64')}));return;
    }
    const reports=[];let writes=0;
    const selected=process.argv.includes('--quick')?levels.filter(b=>[1,5,12].includes(b.number)):levels;
    for(const width of [320,736])for(const colorScheme of ['light','dark'])for(const b of selected){
      const page=await browser.newPage({viewport:{width,height:1000},colorScheme,reducedMotion:'reduce'});
      const errors=[];page.on('pageerror',e=>errors.push(e.message));
      await page.evaluate(()=>{window.__writes=[];window.openai={widgetState:null,setWidgetState:async x=>{window.__writes.push(x);window.openai.widgetState=x;}};});
      await load(page,b);
      assert.equal(await page.locator('[data-ui="name"]').textContent(),b.name);
      assert.equal(await page.evaluate(()=>window.__writes.length),0,'Loading must not save');
      assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true,'No horizontal overflow');
      assert.equal(await page.locator('.bud > .bud-label').count(),b.buds.length,'Letters stay outside flower art');
      assert.equal(await page.locator('.home-art').count(),b.pets.length,'Every home has cottage artwork');
      assert.equal(await page.locator('.pet-art,.home-art,.terrain-art,.lily-art').evaluateAll(imgs=>imgs.every(img=>img.complete&&img.naturalWidth>0)),true,'All character and home illustrations load');
      assert.equal(await page.locator('.bud.dry').count(),b.buds.filter(v=>v.thirsty).length,'Only thirsty buds look dry');
      const thirsty=b.buds.find(v=>v.thirsty);if(thirsty&&!b.pets.some(p=>R.same(p,thirsty))){await page.locator('[data-bud="'+thirsty.id+'"]').click();assert.match(await page.locator('[data-ui="status"]').textContent(),/thirsty/);assert.equal(await page.locator('[data-ui="taps"]').textContent(),'0 blooms · No timer');}
      assert.equal(await page.locator('[data-ui="level-select"] option').count(),12);
      assert.equal(await page.locator('[data-ui="next"]').isVisible(),false);
      for(const rect of await page.locator('[data-bud]').evaluateAll(nodes=>nodes.map(n=>({w:n.getBoundingClientRect().width,h:n.getBoundingClientRect().height}))))assert.ok(rect.w>=44&&rect.h>=44,'Touch target at least 44px');
      await page.locator('[data-ui="rules-toggle"]').click();assert.equal(await page.locator('[data-ui="rules"]').isVisible(),true);
      await page.locator('[data-ui="check"]').click();assert.match(await page.locator('[data-ui="status"]').textContent(),/route home still exists/);
      for(let i=0;i<3;i++)await page.locator('[data-ui="hint"]').click();
      assert.match(await page.locator('[data-ui="status"]').textContent(),/Try bud/);
      const solution=R.solver(b).solve(R.initial(b)).path;
      for(const id of solution)await page.locator('[data-bud="'+id+'"]').click();
      assert.match(await page.locator('[data-ui="status"]').textContent(),/Everyone home/);
      assert.equal(await page.locator('[data-ui="reward-state"]').textContent(),'Collected');
      assert.equal(await page.locator('[data-ui="next"]').isVisible(),b.number<12);
      assert.equal(await page.locator('.home-saved:not([hidden])').count(),b.pets.length);
      const saved=await page.evaluate(()=>window.openai.widgetState);
      assert.equal(saved.modelContent.outcome,'won');
      await page.locator('[data-ui="undo"]').click();assert.equal(await page.locator('[data-ui="reward-state"]').textContent(),'Collected');
      await page.locator('[data-bud="'+solution.at(-1)+'"]').click();
      assert.equal(await page.evaluate(()=>window.openai.widgetState.privateContent.earned.length),1);
      await page.locator('[data-ui="retry"]').click();assert.equal(await page.locator('[data-ui="taps"]').textContent(),'0 blooms · No timer');
      const snapshots=await page.evaluate(()=>window.__writes.length);writes+=snapshots;
      assert.deepEqual(errors,[]);
      // Fresh browsing document exercises initial host-state restoration.
      await page.goto('about:blank');await page.evaluate(value=>{window.__writes=[];window.openai={widgetState:value,setWidgetState:async x=>window.__writes.push(x)};},saved);
      await load(page,b);assert.match(await page.locator('[data-ui="status"]').textContent(),/Everyone home/);assert.equal(await page.evaluate(()=>window.__writes.length),0,'Restore must not save');
      reports.push({number:b.number,width,colorScheme,passed:true});await page.close();
    }
    // Real animation path, then failure and undo on the same level.
    const page=await browser.newPage({viewport:{width:390,height:950},reducedMotion:'no-preference'});
    await page.setContent(html(levels[3]));await page.locator('[data-bud="C"]').click();await page.waitForFunction(()=>document.querySelector('[id^="bloom-campaign-"]').dataset.phase==='ready');await page.locator('[data-bud="B"]').click();
    await page.waitForFunction(()=>document.querySelector('[id^="bloom-campaign-"]').dataset.phase==='ready');
    assert.match(await page.locator('[data-ui="status"]').textContent(),/No usable/);await page.locator('[data-ui="undo"]').click();assert.equal(await page.locator('[data-ui="counter"]').textContent(),'0 / 2 home');
    console.log(JSON.stringify({passed:true,browser:'Chromium',cases:reports.length,viewports:[320,736],themes:['light','dark'],stateWrites:writes,animationAndFailureUndo:true,reports},null,2));
  }finally{await browser.close();}
})().catch(error=>{console.error(error);process.exitCode=1;});

const fs=require('fs'),path=require('path'),vm=require('vm'),assert=require('assert/strict'),crypto=require('crypto');
const root=path.resolve(__dirname,'../..');
const sourcePath=path.join(root,'outputs/Bloom_Bounce_Film/src/rules.ts');
const esbuild=require('D:/youTube_for_hostorical_political/node_modules/esbuild');
const m={exports:{}};
new Function('module','exports',esbuild.transformSync(fs.readFileSync(sourcePath,'utf8'),{loader:'ts',format:'cjs'}).code)(m,m.exports);
const {initial,move,after,solutions,LEVEL,DUO}=m.exports;
const report={auditDate:'2026-10-15',sourceSha256:crypto.createHash('sha256').update(fs.readFileSync(sourcePath)).digest('hex'),checks:[],findings:[],levels:[],solver:[]};
function check(name,f){try{const detail=f();report.checks.push({name,status:'pass',detail:detail??null});}catch(e){report.checks.push({name,status:'fail',error:e.message});}}
const pet=(id,x,y,hx=4,hy=4)=>({id,x,y,home:{x:hx,y:hy},color:'#FFC45B'});
const board=(pets,buds=[{id:'A',x:2,y:2}],extra={})=>({size:5,pets,buds,ponds:[],rocks:[],...extra});
const clone=v=>JSON.parse(JSON.stringify(v));
check('Orthogonal pushes are exactly one square',()=>{for(const [x,y,ex,ey] of [[1,2,0,2],[3,2,4,2],[2,1,2,0],[2,3,2,4]]){const b=board([pet('P',x,y)]);const n=move(b,initial(b),'A');assert.deepEqual([n.pets[0].x,n.pets[0].y],[ex,ey]);}});
check('Diagonal and distant buds do not move pets but are spent',()=>{for(const [x,y] of [[1,1],[0,0]]){const b=board([pet('P',x,y)]),n=move(b,initial(b),'A');assert.deepEqual([n.pets[0].x,n.pets[0].y],[x,y]);assert.deepEqual(n.used,['A']);}});
check('Unknown, occupied and already-used buds have no effect',()=>{const b=board([pet('P',2,2)]),s=initial(b);assert.equal(move(b,s,'missing'),s);assert.equal(move(b,s,'A'),s);const b2=board([pet('P',0,0)]),s2=move(b2,initial(b2),'A');assert.equal(move(b2,s2,'A'),s2);});
check('Unopened buds are legal landing squares',()=>{const b=board([pet('P',1,2)],[{id:'A',x:2,y:2},{id:'B',x:0,y:2}]),s=after(b,['A']);assert.equal(s.outcome,'playing');assert.equal(s.pets[0].x,0);assert.equal(move(b,s,'B'),s);});
check('Pond landing fails',()=>{const b=board([pet('P',1,2)],undefined,{ponds:[{x:0,y:2}]});assert.match(after(b,['A']).reason,/pond/);});
check('Out-of-bounds landing fails',()=>{const b=board([pet('P',0,2)],[{id:'A',x:1,y:2}]);assert.match(after(b,['A']).reason,/left/);});
check('Stone landing fails',()=>{const b=board([pet('P',1,2)],undefined,{rocks:[{x:0,y:2}]});assert.equal(after(b,['A']).outcome,'failed');});
check('Grown flower landing fails',()=>{const b=board([pet('P',1,2)],[{id:'A',x:2,y:2},{id:'B',x:0,y:2}],{grown:['B']});assert.equal(after(b,['A']).outcome,'failed');});
check('Stationary active creature blocks a landing',()=>{const b=board([pet('P',1,2),pet('Q',0,2,4,0)]);assert.equal(after(b,['A']).outcome,'failed');});
check('Four adjacent creatures move simultaneously',()=>{const b=board([pet('W',1,2),pet('E',3,2),pet('N',2,1),pet('S',2,3)]);assert.deepEqual(after(b,['A']).pets.map(p=>[p.x,p.y]),[[0,2],[4,2],[2,0],[2,4]]);});
check('Saved creatures are no longer pushed',()=>{const b=board([pet('P',0,2,0,2),pet('Q',3,2)],[{id:'A',x:1,y:2}]),s=initial(b);s.saved=['P'];assert.equal(move(b,s,'A').pets[0].x,0);});
check('Only the matching home rescues a creature',()=>{const b=board([pet('P',1,2,4,4),pet('Q',4,0,0,2)]);const n=after(b,['A']);assert.equal(n.pets[0].x,0);assert(!n.saved.includes('P'));});
check('Win requires all creatures safe; moves stop after terminal states',()=>{const win=after(DUO,['B','C','A']);assert.equal(win.outcome,'won');assert.equal(move(DUO,win,'B'),win);const fail=after(LEVEL,['D']);assert.equal(move(LEVEL,fail,'A'),fail);});
check('Transitions do not mutate board or prior state',()=>{const b=clone(DUO),s=initial(b),before=JSON.stringify({b,s});move(b,s,'A');assert.equal(JSON.stringify({b,s}),before);});

// A separately written physical rule oracle, used only for small valid fixtures.
function oracle(b,s,id){
 const bud=b.buds.find(v=>v.id===id),done=new Set(s.saved),used=new Set(s.used);
 if(!bud||s.outcome!=='playing'||used.has(id)||s.pets.some(p=>!done.has(p.id)&&p.x===bud.x&&p.y===bud.y))return s;
 used.add(id);
 const pets=s.pets.map(p=>{let dx=p.x-bud.x,dy=p.y-bud.y;return !done.has(p.id)&&Math.abs(dx)+Math.abs(dy)===1?{...p,x:p.x+dx,y:p.y+dy}:{...p};});
 const eq=(a,p)=>a.x===p.x&&a.y===p.y;
 const active=pets.filter(p=>!done.has(p.id));
 const failed=active.some(p=>p.x<0||p.y<0||p.x>=b.size||p.y>=b.size||b.ponds.some(q=>eq(q,p))||b.rocks.some(q=>eq(q,p))||b.buds.some(q=>used.has(q.id)&&eq(q,p))||active.some(q=>q.id!==p.id&&eq(q,p)));
 if(!failed)for(const p of active)if(eq(p.home,p))done.add(p.id);
 return {pets,used:[...used],saved:[...done],outcome:failed?'failed':done.size===pets.length?'won':'playing',reason:''};
}
const key=s=>JSON.stringify({pets:s.pets.map(p=>[p.id,p.x,p.y]).sort(),used:[...s.used].sort(),saved:[...s.saved].sort(),outcome:s.outcome});
function graph(b){const todo=[{s:initial(b),route:[]}],seen=new Map(),stats={states:0,edges:0,playing:0,won:0,failed:0,deadPlaying:0},dead=[];while(todo.length){const {s,route}=todo.shift(),k=key(s);if(seen.has(k))continue;seen.set(k,s);stats.states++;stats[s.outcome==='playing'?'playing':s.outcome==='won'?'won':'failed']++;if(s.outcome==='playing'&&!solutions(b,s).length){stats.deadPlaying++;dead.push(route);}for(const bud of b.buds){const n=move(b,s,bud.id);if(n===s)continue;stats.edges++;todo.push({s:n,route:[...route,bud.id]});}}return {stats,dead,states:[...seen.values()]};}
for(const [name,b] of [['beginner',LEVEL],['duo',DUO]]){
 const g=graph(b),routes=solutions(b),shortest=Math.min(...routes.map(v=>v.length));
 report.levels.push({name,...g.stats,solutions:routes,shortest,shortestSolutions:routes.filter(v=>v.length===shortest),deadRoutes:g.dead});
 check(name+' reachable transitions agree with independent physical oracle',()=>{let tested=0;for(const s of g.states)for(const bud of b.buds){const a=move(b,s,bud.id),o=oracle(b,s,bud.id);assert.deepEqual(a.pets.map(p=>[p.id,p.x,p.y]),o.pets.map(p=>[p.id,p.x,p.y]));assert.deepEqual(a.used,o.used);assert.equal(a.outcome,o.outcome);if(a.outcome!=='failed')assert.deepEqual([...a.saved].sort(),[...o.saved].sort());tested++;}return {comparisons:tested,scope:'Saved counts on failed turns audited separately'};});
}
const orderA=after(DUO,['A']),orderB=after({...DUO,pets:[...DUO.pets].reverse()},['A']);
report.findings.push({id:'F01',name:'Saved count on a failed simultaneous move depends on pet array order',forwardSaved:orderA.saved,reverseSaved:orderB.saved,forwardOutcome:orderA.outcome,reverseOutcome:orderB.outcome});
const sHome=board([pet('P',0,2,0,2),pet('Q',1,2,4,4)]),atHome=initial(sHome);atHome.saved=['P'];const overlap=move(sHome,atHome,'A');
report.findings.push({id:'F02',name:'Saved pets remain in the model but their tiles stop blocking',outcome:overlap.outcome,petPositions:overlap.pets.map(p=>({id:p.id,x:p.x,y:p.y})),saved:overlap.saved});
report.findings.push({id:'F03',name:'A creature initially at home is not initially saved',state:initial(board([pet('P',0,0,0,0)],[]))});
const malformed=board([pet('P',1,2)],[{id:'A',x:2,y:2},{id:'A',x:4,y:4}]);
report.findings.push({id:'F04',name:'Duplicate bud IDs are accepted and share one used flag',budIds:malformed.buds.map(b=>b.id),used:after(malformed,['A']).used});

class Element{constructor(){this.children=[];this.handlers={};this.attrs={};this.textContent='';this.disabled=false;}append(...n){this.children.push(...n);}replaceChildren(...n){this.children=n;}setAttribute(k,v){this.attrs[k]=v;}addEventListener(k,f){this.handlers[k]=f;}click(){assert(!this.disabled);this.handlers.click();}}
function demo(saved){const nodes=Object.fromEntries(['board','status','moves','undo','retry','hint','collection'].map(k=>[k,new Element()]));let latest;const ctx={document:{getElementById:()=>({querySelector:q=>nodes[q.match(/"(.*?)"/)[1]]}),createElement:()=>new Element()},window:{addEventListener(){},openai:{widgetState:saved,setWidgetState(v){latest=clone(v);return Promise.resolve();}}}};vm.runInNewContext(fs.readFileSync(path.join(root,'work/bloom-bounce-script.js'),'utf8'),ctx);return {nodes,get latest(){return latest;},tap(id){const btn=nodes.board.children.flatMap(c=>c.children).find(c=>c.attrs['aria-label']==='Bloom bud '+id);assert(btn);btn.click();}};}
check('Demo undo restores prior moves, used buds and failure state',()=>{const d=demo();d.tap('D');assert.equal(d.latest.modelContent.outcome,'failed');d.nodes.undo.click();assert.equal(d.latest.modelContent.moves,0);assert.equal(d.latest.modelContent.outcome,'playing');assert.deepEqual(d.latest.privateContent.state.used,[]);});
check('Demo reward survives undo and retry within the session',()=>{const d=demo();for(const id of ['A','B','C'])d.tap(id);d.nodes.undo.click();assert(d.latest.modelContent.charmCollected);d.nodes.retry.click();assert(d.latest.modelContent.charmCollected);});
check('Demo restores reward and board when host supplies widgetState',()=>{const d=demo();for(const id of ['A','B','C'])d.tap(id);const restored=demo(d.latest);assert.match(restored.nodes.collection.textContent,/yours to keep/);assert.match(restored.nodes.status.textContent,/Home!/);});
const fresh=demo();report.findings.push({id:'F05',name:'Fresh launch without host state has no persistent reward',collection:fresh.nodes.collection.textContent});
const deadDemo=demo();deadDemo.tap('B');report.findings.push({id:'F06',name:'Demo detects dead ends but film rule engine leaves them playing',tap:'B',demo:deadDemo.latest.modelContent.outcome,film:after(LEVEL,['B']).outcome,remainingSolutions:solutions(LEVEL,after(LEVEL,['B'])).length});
const invalidSave={privateContent:{version:1,state:{x:99,y:-3,used:['UNKNOWN'],moves:-5,outcome:'playing',message:'Malformed save accepted'},history:[],collected:true}};
const restoredBad=demo(invalidSave);report.findings.push({id:'F07',name:'Malformed host save is accepted without semantic validation',movesDisplayed:restoredBad.nodes.moves.textContent,statusDisplayed:restoredBad.nodes.status.textContent});
check('Demo hint after A explains why B is useful',()=>{const d=demo();d.tap('A');d.nodes.hint.click();assert.match(d.nodes.status.textContent,/below Pip/);assert.match(d.nodes.status.textContent,/pushes Pip up/);});
for(const n of [4,6,8]){
 const b={size:6,pets:[pet('P',0,0,5,5)],buds:Array.from({length:n},(_,i)=>({id:'B'+i,x:2+i%4,y:2+Math.floor(i/4)})),ponds:[],rocks:[]};
 const started=performance.now();const answer=solutions(b);const ms=performance.now()-started;
 let paths=1,term=1;for(let k=1;k<=n;k++){term*=n-k+1;paths+=term;}
 report.solver.push({buds:n,solutionCount:answer.length,elapsedMs:Number(ms.toFixed(2)),recursiveStatesForThisFixture:paths,uniqueUsedSubsets:2**n});
}
fs.writeFileSync(path.join(__dirname,'readiness-evidence.json'),JSON.stringify(report,null,2));
console.log(JSON.stringify(report,null,2));
if(report.checks.some(c=>c.status==='fail'))process.exitCode=1;

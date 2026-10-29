const assert=require('node:assert/strict');
const R=require('./rules.js');
const levels=require('./levels.json');
const S=require('./session.js');
const {audit}=require('./reasoning-audit.cjs'),historical=require('./design/levels-v5.json');
levels.sort((a,b)=>a.number-b.number);
assert.deepEqual(levels.map(b=>b.number),Array.from({length:12},(_,i)=>i+1),'All twelve levels exactly once');
const canonical=s=>JSON.stringify({pets:[...s.pets].sort((a,b)=>a.id.localeCompare(b.id)),used:[...s.used].sort(),watered:[...s.watered].sort(),saved:s.saved,sunk:s.sunk,outcome:s.outcome,reason:s.reason,bad:s.bad});
const reports=[];let transitions=0;
for(const b of levels){
  assert.deepEqual(R.validate(b),[],`Level ${b.number} validation`);
  const sol=R.solver(b);const result=sol.solve(R.initial(b));assert.ok(result.count>0,`Level ${b.number} solvable`);
  const seen=new Set();let choices=0,softDeadEnds=0;
  function visit(s){
    const k=R.key(s);if(seen.has(k)||s.outcome!=='playing')return;seen.add(k);
    const alternatives=[];
    assert.equal(R.step(b,s,'nonexistent'),s);
    for(const bud of b.buds){
      const frozen=JSON.stringify(s),n=R.step(b,s,bud.id);assert.equal(JSON.stringify(s),frozen,'No mutation');
      const rev={...s,pets:[...s.pets].reverse()};
      assert.equal(canonical(n),canonical(R.step({...b,pets:[...b.pets].reverse()},rev,bud.id)),'Order independence');
      if(n===s)continue;transitions++;alternatives.push(n);
      assert.equal(n.used.length,s.used.length+1);assert.equal(new Set(n.used).size,n.used.length);
      if(n.outcome==='won')assert.equal(n.saved.length,b.pets.length);
      if(n.outcome==='playing'&&!sol.solve(n).count)softDeadEnds++;
      visit(n);
    }
    if(sol.solve(s).count&&alternatives.filter(n=>n.outcome!=='failed').length>1)choices++;
  }
  visit(R.initial(b));
  let events=[];for(let i=1;i<=result.path.length;i++){const s=R.replay(b,result.path.slice(0,i));events.push(...s.events);assert.ok(s);}
  assert.equal(R.replay(b,result.path).outcome,'won');assert.equal(R.replay(b,['?']),null);
  let session=S.fresh(b);const history=[session];
  for(const id of result.path){session=S.play(b,session,id);history.push(session);const restored=S.restore(b,JSON.parse(JSON.stringify(session)),levels.map(l=>l.id));assert.deepEqual(restored,session,'Save and restore exact progress');}
  assert.equal(session.earned.filter(id=>id===b.id).length,1);
  let undone=S.undo(session);assert.deepEqual(undone.moves,result.path.slice(0,-1));assert.ok(undone.earned.includes(b.id));
  assert.equal(R.key(R.replay(b,undone.moves)),R.key(R.replay(b,history.at(-2).moves)),'Undo restores the complete previous board');
  session=S.play(b,undone,result.path.at(-1));assert.equal(session.earned.filter(id=>id===b.id).length,1,'No duplicate charm');
  const retry=S.retry(b,session);assert.equal(retry.moves.length,0);assert.ok(retry.earned.includes(b.id));
  let walkBack=session;for(let i=result.path.length;i>0;i--){walkBack=S.undo(walkBack);assert.equal(R.key(R.replay(b,walkBack.moves)),R.key(R.replay(b,result.path.slice(0,i-1))),'Every undo restores both movement phases');assert.ok(walkBack.earned.includes(b.id));}
  assert.equal(S.restore(b,{...session,moves:['?']},levels.map(l=>l.id)),null,'Reject corrupt progress');
  const ablations={};
  const reasoning=audit(b);assert.ok(reasoning.stats.minDecisions>=2,`Level ${b.number}: every winning route needs real choices`);assert.ok(reasoning.stats.minDelayed>=1,`Level ${b.number}: include a consequence beyond an immediate hazard`);
  b.ponds.forEach((p,i)=>assert.equal(R.solver({...b,ponds:b.ponds.map((v,j)=>i===j?{x:v.x,y:v.y}:v)}).solve(R.initial(b)).count,0,`Level ${b.number}: each watering link is necessary`));
  assert.equal(b.ponds.length>0,b.number>=2,'Ponds persist after their introduction');
  assert.equal(b.rocks.length>0,b.number>=4,'Rocks persist after their introduction');
  assert.equal(b.lilies.length>0,b.number>=7,'Lilies persist after their introduction');
  assert.equal(b.currents.length>0,b.number>=10,'Currents persist after their introduction');
  if(b.ponds.length){ablations.withoutWatering=R.solver({...b,ponds:b.ponds.map(p=>({x:p.x,y:p.y}))}).solve(R.initial(b)).count;ablations.withoutPond=R.solver({...b,ponds:[],lilies:[]}).solve(R.initial(b)).count;assert.ok(events.some(e=>e.type==='water'));}
  if(b.rocks.length){ablations.withoutRock=R.solver({...b,rocks:[]}).solve(R.initial(b)).count;assert.ok(events.some(e=>e.type==='stop'));}
  if(b.lilies.length)ablations.withoutLily=R.solver({...b,lilies:[]}).solve(R.initial(b)).count;
  if(b.currents.length)ablations.withoutCurrent=R.solver({...b,currents:[]}).solve(R.initial(b)).count;
  for(const [type,count] of Object.entries(ablations))assert.equal(count,0,`Level ${b.number}: ${type} must affect solvability`);
  b.currents.forEach((c,i)=>assert.notEqual(R.solver({...b,currents:b.currents.filter((_,j)=>j!==i)}).solve(R.initial(b)).count,result.count,`Level ${b.number}: removing each arrow must change the valid plans`));
  reports.push({number:b.number,name:b.name,solution:result.path,winningSequences:result.count,shortest:result.min,longest:result.max,reachablePlayingStates:seen.size,viableChoiceStates:choices,softDeadEndTransitions:softDeadEnds,reasoning:reasoning.stats,mechanicEvents:[...new Set(events.map(v=>v.type))],ablations});
}
const base={size:5,buds:[{id:'A',x:1,y:2},{id:'B',x:0,y:0}],pets:[{id:'Pip',x:2,y:2,home:{x:4,y:0}}],rocks:[],ponds:[],lilies:[],currents:[]};
let b={...base,currents:[{x:3,y:2,dir:'up'},{x:3,y:1,dir:'right'}]};
let s=R.initial(b),n=R.step(b,s,'A');
assert.deepEqual([n.pets[0].x,n.pets[0].y],[3,1],'One drift only');
assert.equal(R.step(b,s,'B'),s,'Distant tap cannot advance current');
b={...base,ponds:[{x:3,y:2}],lilies:[{x:3,y:2}],buds:[...base.buds,{id:'C',x:2,y:2}]};
s=R.step(b,R.initial(b),'A');assert.equal(s.sunk.length,0);
n=R.step(b,s,'C');assert.deepEqual(n.sunk,['3,2']);assert.equal(s.sunk.length,0,'Prior snapshot preserves lily for undo');
b={...base,rocks:[{x:3,y:2}],ponds:[{x:1,y:4}],pets:[...base.pets,{id:'Nori',x:1,y:3,home:{x:4,y:4}}]};
n=R.step(b,R.initial(b),'A');assert.equal(n.outcome,'failed');assert.deepEqual([n.pets[0].x,n.pets[0].y],[2,2]);assert.match(n.reason,/pond/);
b={...base,pets:[{id:'Pip',x:1,y:1,home:{x:4,y:0}},{id:'Nori',x:2,y:1,home:{x:4,y:4}}],buds:[{id:'A',x:1,y:0}],rocks:[{x:1,y:2}],currents:[{x:1,y:1,dir:'right'},{x:2,y:1,dir:'left'}]};
n=R.step(b,R.initial(b),'A');assert.equal(n.outcome,'failed');assert.match(n.reason,/head-on/);
assert.ok(R.validate({...base,pets:[{id:'Pip',x:1,y:1}]}).length,'Reject missing home without crashing');
assert.equal(R.solver(levels[3]).solve(R.initial(levels[3])).min,4,'Level 4 requires preparation, holding and release');
assert.equal(R.solver(levels[3]).solve(R.step(levels[3],R.initial(levels[3]),'C')).count,0,'Moving the wrong friend first loses the route');
const oldFour=require('./design/levels-v4.json')[3];const bothHomeAndFailure=R.step(oldFour,R.initial(oldFour),'B');assert.ok(bothHomeAndFailure.saved.includes('Nori'));assert.equal(bothHomeAndFailure.outcome,'failed');assert.equal(S.play(oldFour,S.fresh(oldFour),'B').earned.length,0,'A rescue in a failed turn awards no charm');
b={...base,pets:[{id:'Pip',x:2,y:2,home:{x:4,y:0}},{id:'Nori',x:4,y:4,home:{x:3,y:2}}]};
n=R.step(b,R.initial(b),'A');assert.equal(n.outcome,'failed');assert.match(n.reason,/Pip cannot enter Nori's home/);assert.equal(n.saved.includes('Pip'),false);
s=R.initial(b);s.saved=['Nori'];n=R.step(b,s,'A');assert.equal(n.outcome,'failed','A completed home still rejects the wrong friend');
b={...b,pets:[b.pets[0],{...b.pets[1],home:{x:3,y:1}}],currents:[{x:3,y:2,dir:'up'}]};n=R.step(b,R.initial(b),'A');assert.equal(n.outcome,'failed');assert.equal(n.bad[0].phase,'drift','Wrong-home rule also applies after a current');
assert.ok(R.validate({...b,pets:[{...b.pets[0],x:3,y:1},b.pets[1]]}).includes('A creature cannot start in another home.'));
// Water is explicit puzzle state: dry taps are free, undo restores dryness, and a lily landing also waters.
b=historical[1];s=R.initial(b);assert.equal(R.step(b,s,'B'),s);n=R.step(b,s,'A');assert.deepEqual(n.watered,['B']);assert.deepEqual(s.watered,[]);assert.ok(n.events.some(e=>e.type==='water'&&e.phase==='bloom'));
b=historical[7];s=R.replay(b,['A','F','E','B']);assert.deepEqual(s.watered,[]);n=R.step(b,s,'C');assert.deepEqual(n.watered,['G']);assert.ok(n.events.some(e=>e.type==='water'&&e.phase==='push'));
assert.notEqual(R.key(n),R.key({...n,watered:[]}),'Search distinguishes wet and dry buds');
assert.equal(R.step(b,{...n,watered:[]},'G').used.includes('G'),false);
console.log(JSON.stringify({passed:true,rulesVersion:5,puzzleRevision:4,levels:levels.length,transitions,reports},null,2));

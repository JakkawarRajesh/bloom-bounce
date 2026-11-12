const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict'),A=require('./author-levels.cjs'),R=require('./rules.js');
const clone=v=>JSON.parse(JSON.stringify(v)),root=path.resolve(__dirname,'../..'),old=require('../Validation_12/levels.json');
const families=[1,2,3].map(n=>JSON.parse(fs.readFileSync(path.join(__dirname,'search-'+n+'.json'))).archive);
const valid=e=>Object.values(e.need).every(Boolean);
for(const e of families[2].filter(e=>e.s.min>=17).slice(0,12)){
 for(let i=0;i<e.b.buds.length;i++){if(e.b.buds[i].thirsty)continue;let b=clone(e.b);b.buds.splice(i,1);let q=A.evaluate(b,3);if(q&&valid(q))families[2].push(q);}
}
const target=[[11,8,7],[12,8,8],[13,8,8],[13,9,8],[14,9,8],[14,10,9],[14,11,10],[14,12,12]];
const chosen=[];const signature=e=>JSON.stringify([e.b.buds,e.b.pets,e.b.currents,e.b.ponds,e.b.gates,e.b.plates]);
for(let i=0;i<8;i++){let t=target[i],available=families[Math.floor(i/4)].filter(e=>valid(e)&&e.s.min===t[0]&&e.s.dec===t[1]&&e.s.delayed===t[2]);
 available.sort((a,b)=>a.b.buds.length-b.b.buds.length||a.states-b.states);
 assert(available.length,'Missing tier '+t);chosen.push(available[0]);}
let last=chosen[7].s;
for(let k=0;k<4;k++){
 const candidates=families[2].filter(e=>valid(e)&&e.s.dec>=last.dec&&e.s.delayed>=last.delayed&&(k!==3||e.s.min>=18)&&(e.s.min>last.min||e.s.min===last.min&&(e.s.dec>last.dec||e.s.dec===last.dec&&e.s.delayed>last.delayed)));
 candidates.sort((a,b)=>a.s.min-b.s.min||a.s.dec-b.s.dec||a.s.delayed-b.s.delayed||a.b.buds.length-b.b.buds.length||a.states-b.states);
 assert(candidates.length,'Need another echo difficulty tier after '+JSON.stringify(last));
 chosen.push(candidates[0]);last=candidates[0].s;
}
const names=['A bell across the garden','Ripple before the ring','A flower kept for later','Two paths, one chime','Hold the leaf','Between push and drift','After you, little friend','The patient gatekeeper','An echo for the journey','Once more, little flower','Hold, echo, then home','The garden symphony'];
const charms=['Bluebell listener','Ripple composer','Careful keeper','Chime conductor','Leaf helper','Phase thinker','Patient partner','Vine guardian','Echo discoverer','Bloom planner','Together again','Garden maestro'];
const intros=['Blue bells pull from two squares away. Bring both friends home.','Plan the pull after the ripple. A dry bud cannot help yet.','Keep a landing flower closed until its visitor has passed.','Watch both friends: one pull can change two routes.','One friend holds Leaf 1 while the other passes Gate 1.','A gate checks its leaf before each push and each current step.','Hold the leaf until your friend has crossed, then plan your own exit.','Check the gate, the current and both landings before you bloom.','Echo buds bloom twice. Keep their second bloom for the return journey.','An echo bud stays safe after its first bloom, but not its second.','Time the echo so one friend holds the gate while the other leaves.','Two friends, one final plan. Every kind of flower and terrain matters.'];
const lessons=['Find a safe landing halfway to a blue bell. Adjacent friends do not move when it rings.','Water the thirsty flower before committing to its part of the route.','An opened flower blocks a landing, so a useful bloom may need to wait.','Track every affected friend, including the friend who is waiting.','A friend at home stops holding leaves. Cross the gate before saying goodbye.','A leaf arrival affects the next phase. It cannot open a gate for the same simultaneous push.','Standing on a closed bud is allowed; opening it too early can cut off your partner.','A closed gate stops entry safely. A friend already inside can still leave.','The counter shows blooms remaining. Save one for a later visit.','The second bloom stays open. Check who still needs to land on that square.','Plan the gate crossing while keeping the return bloom available.','Work backward from both homes, then connect the water, pull, gate and echo steps.'];
function transform(b,n){
 const turn=n%4,flip=n%3===1,N=b.size;
 const points=[...b.buds,...b.pets,...b.pets.map(p=>p.home),...b.rocks,...b.ponds,...b.lilies,...b.currents,...(b.gates||[]),...(b.plates||[])];
 for(const p of points){if(flip)p.x=N-1-p.x;for(let i=0;i<turn;i++){let x=p.x;p.x=N-1-p.y;p.y=x;}}
 const dirs=['up','right','down','left'];for(const c of b.currents){let d=dirs.indexOf(c.dir);if(flip&&d%2)d=4-d;c.dir=dirs[(d+turn)%4];}
 b.buds.sort((a,b)=>a.y-b.y||a.x-b.x);let ids={};b.buds.forEach((v,i)=>ids[v.id]=String.fromCharCode(65+i));b.buds.forEach(v=>{v.id=ids[v.id];for(const k of ['thirsty','bell','echo'])if(!v[k])delete v[k];});b.ponds.forEach(v=>v.waters=ids[v.waters]);
 return b;
}
const expanded=chosen.map((e,i)=>Object.assign(transform(clone(e.b),i),{id:'garden-'+(13+i),number:13+i,revision:1,name:names[i],charm:charms[i],intro:intros[i],lesson:lessons[i],hints:[lessons[i]]}));
const result=[...old,...expanded],report=[];
for(const b of expanded){
 const e=A.evaluate(b,b.number<17?1:b.number<21?2:3),solver=R.solver(b),sol=solver.solve(R.initial(b));assert(e&&valid(e));assert.equal(sol.count,e.s.count);assert.equal(sol.min,e.s.min);assert.equal(R.replay(b,sol.path).outcome,'won');
 let s=R.initial(b),trace=[];for(const id of sol.path){s=R.step(b,s,id);trace.push({bud:id,pets:s.pets.map(p=>({id:p.id,x:p.x,y:p.y})),saved:s.saved,events:s.events});}
 report.push({number:b.number,name:b.name,min:sol.min,minDecisions:e.s.dec,minDelayed:e.s.delayed,winningSequences:sol.count,states:solver.memo.size,necessary:e.need,solution:sol.path,trace});
}
for(let i=1;i<report.length;i++){let a=report[i-1],b=report[i];assert(b.min>=a.min);assert(b.min>a.min||b.minDecisions>a.minDecisions||b.minDecisions===a.minDecisions&&b.minDelayed>a.minDelayed,'Non-increasing tier');}
assert.deepEqual(result.slice(0,12),old);
fs.writeFileSync(path.join(__dirname,'levels.json'),JSON.stringify(result,null,2)+'\n');
fs.writeFileSync(path.join(__dirname,'reasoning-report.json'),JSON.stringify(report,null,2)+'\n');
console.log(JSON.stringify(report.map(({number,min,minDecisions,minDelayed,winningSequences,states})=>({number,min,minDecisions,minDelayed,winningSequences,states}))));

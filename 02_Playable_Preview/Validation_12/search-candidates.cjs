// Deterministic exploration aid. Candidates are reviewed and authored before inclusion.
const R=require('./rules.js');
const mode=process.argv[2]||'rock';
let seed=Number(process.argv[3]||12345)>>>0;
const rand=()=>{seed=(Math.imul(seed,1664525)+1013904223)>>>0;return seed/4294967296;};
const pick=a=>a[Math.floor(rand()*a.length)];
const shuffle=a=>{for(let i=a.length-1;i>0;i--){const j=Math.floor(rand()*(i+1));[a[i],a[j]]=[a[j],a[i]];}return a;};
const target=mode==='rock'?5:mode==='mix'?7:6;
const best=[];
for(let trial=0;trial<Number(process.argv[4]||10000);trial++) {
  const size=5;
  const cells=shuffle(Array.from({length:size*size},(_,i)=>({x:i%size,y:Math.floor(i/size)})));
  const rocks=mode==='river'?[]:cells.splice(0,2);
  const lilies=mode==='rock'||mode==='river'?[]:cells.splice(0,1);
  const currents=mode==='rock'||mode==='lily'?[]:cells.splice(0,3).map(p=>({...p,dir:pick(['up','right','down','left'])}));
  const ponds=[...lilies];
  const ground=[...cells];
  const buds=cells.slice(0,9).map((p,i)=>({...p,id:String.fromCharCode(65+i)}));
  const starts=shuffle([...ground]).slice(0,2);
  const b={size,buds,rocks,ponds,lilies,currents,pets:starts.map((p,i)=>({...p,id:i?'Nori':'Pip',home:{x:-10,y:-10}}))};
  let s=R.initial(b),path=[],events=[];
  for(let depth=0;depth<target+3;depth++) {
    const options=buds.map(v=>({id:v.id,s:R.step(b,s,v.id)})).filter(o=>o.s!==s&&(o.s.outcome!=='failed'||o.s.reason.startsWith('No usable')));
    if(!options.length)break;
    const o=pick(options);s=o.s;path.push(o.id);events.push(...s.events);
    if(path.length<target||s.pets.some(p=>!ground.some(v=>R.same(p,v))||buds.some(v=>R.same(p,v))||R.same(p,b.pets.find(q=>q.id===p.id))))continue;
    const candidate=R.copy(b);candidate.pets.forEach(p=>{const end=s.pets.find(q=>q.id===p.id);p.home={x:end.x,y:end.y};});
    if(R.validate(candidate).length)continue;
    let solution=R.solver(candidate).solve(R.initial(candidate));
    if(solution.min<target||!solution.count||solution.count>30)continue;
    const full=R.replay(candidate,solution.path),actual=[];let state=R.initial(candidate);
    for(const id of solution.path){state=R.step(candidate,state,id);actual.push(...state.events);}
    if(mode!=='river'&&!actual.some(e=>e.type==='stop'))continue;
    if(lilies.length&&!actual.some(e=>e.type==='sink'))continue;
    if(currents.length&&!actual.some(e=>e.type==='drift'))continue;
    if(rocks.length&&R.solver({...candidate,rocks:[],ponds:[...ponds,...rocks]}).solve(R.initial(candidate)).count)continue;
    if(lilies.length&&R.solver({...candidate,lilies:[]}).solve(R.initial(candidate)).count)continue;
    if(currents.length&&R.solver({...candidate,currents:[]}).solve(R.initial(candidate)).count)continue;
    const solver=R.solver(candidate);let traps=0,branches=0;state=R.initial(candidate);
    for(const id of solution.path){const options=buds.map(v=>R.step(candidate,state,v.id)).filter(n=>n!==state&&n.outcome==='playing');if(options.length>1)branches++;traps+=options.filter(n=>!solver.solve(n).count).length;state=R.step(candidate,state,id);}
    const score=branches*4+traps+solution.min-solution.count/5;
    if(best.length<4||score>best.at(-1).score){best.push({score,trial,solution,traps,branches,board:candidate,events:actual});best.sort((a,b)=>b.score-a.score);best.length=Math.min(4,best.length);}
    break;
  }
}
console.log(JSON.stringify(best,null,2));

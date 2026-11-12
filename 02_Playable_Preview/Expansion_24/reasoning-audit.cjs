const R=require('./rules.js');
function audit(b){
 const solver=R.solver(b),start=R.initial(b),solution=solver.solve(start),memo=new Map(),depthMemo=new Map();
 function safe(s){return b.buds.map(v=>({id:v.id,state:R.step(b,s,v.id)})).filter(v=>v.state!==s&&!v.state.bad.length);}
 function runway(s){if(s.outcome!=='playing')return 0;const k=R.key(s);if(depthMemo.has(k))return depthMemo.get(k);const children=safe(s);const value=children.length?1+Math.max(...children.map(v=>runway(v.state))):0;depthMemo.set(k,value);return value;}
 function visit(s){
  if(s.outcome==='won')return {minDecisions:0,minDelayed:0,maxTrapDepth:0,witness:[]};
  const key=R.key(s);if(memo.has(key))return memo.get(key);
  const options=safe(s),good=options.filter(o=>solver.solve(o.state).count),bad=options.filter(o=>!solver.solve(o.state).count);
  const traps=bad.map(o=>({bud:o.id,runway:runway(o.state),outcome:o.state.outcome})),decision=good.length>0&&bad.length>0,delayed=traps.some(t=>t.runway>=1);
  const children=good.map(o=>({bud:o.id,...visit(o.state)}));
  const value={minDecisions:(decision?1:0)+(children.length?Math.min(...children.map(v=>v.minDecisions)):0),minDelayed:(delayed?1:0)+(children.length?Math.min(...children.map(v=>v.minDelayed)):0),maxTrapDepth:Math.max(0,...traps.map(v=>v.runway+1),...children.map(v=>v.maxTrapDepth)),witness:decision?[{used:[...s.used],winning:good.map(o=>o.id),traps}]:[]};
  memo.set(key,value);return value;
 }
 const stats=solution.count?visit(start):null;
 const decisions=[...memo.values()].flatMap(v=>v.witness);
 return {solution,stats:stats&&{minDecisions:stats.minDecisions,minDelayed:stats.minDelayed,maxTrapDepth:stats.maxTrapDepth},states:solver.memo.size,decisions};
}
function ablate(b){const solve=v=>R.solver(v).solve(R.initial(v)).count,r={};
 if(b.ponds.length)r.water=solve({...b,ponds:b.ponds.map(p=>({x:p.x,y:p.y}))});
 if(b.rocks.length)r.rock=solve({...b,rocks:[]});
 if(b.lilies.length)r.lily=solve({...b,lilies:[]});
 if(b.currents.length)r.current=solve({...b,currents:[]});
 return r;
}
module.exports={audit,ablate};
if(require.main===module)console.log(JSON.stringify(require('./levels.json').map(b=>({number:b.number,name:b.name,...audit(b),ablations:ablate(b)})),null,2));

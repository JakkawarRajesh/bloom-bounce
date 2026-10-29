// Audit the proposed inline board using the current preview's actual rule functions.
// Usage: node 05_Research/audit-level12.cjs <inline-fragment.html>
const fs = require('node:fs');
const vm = require('node:vm');
const crypto = require('node:crypto');
const sourcePath = process.argv[2];
if (!sourcePath) throw new Error('Provide the proposed level 12 fragment path.');
const html = fs.readFileSync(sourcePath, 'utf8');
const script = html.match(/<script>([\s\S]*?)<\/script>/)?.[1];
if (!script) throw new Error('Missing inline script.');
const start = script.indexOf('  const levels=');
const stop = script.indexOf('  let index=');
if (start < 0 || stop < start) throw new Error('Rule boundaries changed; review extraction.');
const context = {};
vm.createContext(context);
vm.runInContext(script.slice(start, stop) + '\nglobalThis.rules={levels,initial,usable,step,route};', context);
const {levels, initial, usable, step, route} = context.rules;
if (levels.length !== 1 || levels[0].id !== 'level12-concept') throw new Error('Unexpected board.');
const b = levels[0];
const key = s => JSON.stringify([s.pets.map(p=>[p.id,p.x,p.y]).sort(), [...s.used].sort(), [...s.saved].sort(),s.outcome]);
const seen = new Set();
const positions = [];
const winningSequences = [];
let transitions = 0;
let terrainSwapEquivalentTransitions = 0;
const terrainSwapped = {...b, ponds:b.rocks, rocks:b.ponds};
const semantic = s => JSON.stringify({pets:s.pets,used:s.used,saved:s.saved,outcome:s.outcome,bad:s.bad.map(({id,x,y})=>({id,x,y}))});
function inspect(s, history) {
  if (s.outcome === 'won') { winningSequences.push(history); return; }
  if (s.outcome === 'failed') return;
  const edges = b.buds.filter(v => usable(b,s,v.id)).map(v => {
    const next = step(b,s,v.id);
    return {id:v.id,next,immediateFailure:next.outcome==='failed',winnable:route(b,next)!==null};
  });
  if (!seen.has(key(s))) {
    seen.add(key(s));
    transitions += edges.length;
    for (const edge of edges) {
      if (semantic(edge.next) !== semantic(step(terrainSwapped,s,edge.id))) throw new Error('Terrain swap changed gameplay.');
      terrainSwapEquivalentTransitions++;
    }
    positions.push({exampleHistory:history,winnable:route(b,s)!==null,choices:edges.map(({id,immediateFailure,winnable})=>({id,immediateFailure,winnable}))});
  }
  // Each bud works once, so exhaustive path traversal terminates.
  for (const edge of edges) inspect(edge.next,[...history,edge.id]);
}
inspect(initial(b),[]);
const winningStates=positions.filter(p=>p.winnable);
const result={
  date:'2026-10-17',
  sourcePath,
  sourceSha256:crypto.createHash('sha256').update(html).digest('hex'),
  scope:'Exhaustive paths using raw step; the UI stops earlier when resolved detects an unwinnable state. No human difficulty rating is inferred from counts alone.',
  board:b,
  uniqueNonterminalStates:positions.length,
  uniqueStateTransitions:transitions,
  terrainSwapEquivalentTransitions,
  terrainSwapMeaning:'Swap every pond and rock. Positions, consumed buds, saved creatures, win/fail outcomes and failed landing locations stay identical; explanation wording is excluded.',
  winningSequences,
  shortestSolution:Math.min(...winningSequences.map(p=>p.length)),
  longestSolution:Math.max(...winningSequences.map(p=>p.length)),
  viableStates:winningStates,
  allStates:positions
};
console.log(JSON.stringify(process.argv.includes('--json') ? result : {uniqueNonterminalStates:result.uniqueNonterminalStates,uniqueStateTransitions:transitions,winningSequences,viableStates:winningStates},null,2));

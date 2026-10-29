const R=require('./rules.js'),{audit,ablate}=require('./reasoning-audit.cjs'),old=require('./design/levels-v5.json'),selected=require('./design/reasoning-selected.json'),manual=require('./design/reasoning-layouts.cjs');
const levels=R.copy(old);for(const [number,b]of Object.entries(selected))levels[Number(number)-1]=R.copy(b);for(const b of Object.values(manual))levels[b.number-1]=R.copy(b);
for(const b of levels){
 let a=audit(b);
 // Remove distractions that contribute neither a winning route nor an extra decision.
 for(const bud of [...b.buds]){if(bud.thirsty||a.solution.path.includes(bud.id))continue;const variant={...b,buds:b.buds.filter(v=>v.id!==bud.id)};const v=audit(variant);
  if(v.solution.count===a.solution.count&&v.stats.minDecisions>=a.stats.minDecisions&&v.stats.minDelayed>=a.stats.minDelayed&&Object.values(ablate(variant)).every(n=>!n)){b.buds=variant.buds;a=v;}
 }
 // Letters identify positions, never encode the answer order.
 const ids={};b.buds.sort((a,b)=>a.y-b.y||a.x-b.x).forEach((v,i)=>{ids[v.id]=String.fromCharCode(65+i);v.id=ids[v.id];});b.ponds.forEach(p=>{if(p.waters)p.waters=ids[p.waters];});b.revision=4;
}
module.exports=levels;
const descriptions=[
 ['A flower for later','Tap a bud beside Pip. Each bloom pushes away from itself.','Work backward from home: preserve the last pushing flower while changing direction.','Which flower will push Pip into home on the last step?'],
 ['The useful detour','New: a bloom beside a pond waters the bud named on it.','Move away from home to approach the thirsty flower from its useful side; do not spend the landing flower.','Which side of the thirsty flower must Pip reach to use it?'],
 ['Make room for two','Pip and Nori react to the same bloom. Check both landings.','Move Pip clear, water Nori’s first push, then uncover the shared flower so it can send both friends home.','Which unopened flower will both friends need near the end?'],
 ['A place to pause','New: a stone stops a push; that friend stays safely in place.','Prepare both friends before the shared push; hold Nori at the rock until Pip is home.','Can the same bloom move one friend and leave the other safe?'],
 ['A reason to stay','Bring both friends home. An occupied flower can matter later.','Uncover the shore flower; use the rock to hold Pip while watering the flower beneath Pip; leave it only after it is ready.','Before Pip moves away, what can a safely blocked push accomplish?'],
 ['Help before goodbye','Bring both friends home, keeping a route for the friend who waits.','Hold Pip while Nori reaches the watering flower, then release Pip toward the newly available exit.','What does Nori’s route make possible for Pip?'],
 ['Wait on the water','New: a lily supports a landing and makes a ripple. It sinks after departure.','Keep Nori on the leaf while moving Pip sideways into position; only then use the shared departure.','Which friend needs to stay on the leaf while the other gets into position?'],
 ['Two different routes','Find a route for each friend using the same garden.','Use the rock to hold Pip during Nori’s ground route; save the leaf crossing and its watered exit for Pip.','Does every friend need the water crossing?'],
 ['One ripple leads to another','Two ponds water different buds. Match each water label to its flower.','A rock-held shore bloom unlocks Nori’s preparation; route Pip above the garden and preserve the shared push and watered final exit.','Which thirsty flower must wake first, and what does that let the other friend do?'],
 ['Around the river bend','New: currents move a friend one arrow step after every bloom.','Prepare the lily and rock before lifting Pip onto the current; keep the shared flower closed for the river landing and the later two-way release.','Where will the current leave Pip, and which flower must still be closed there?'],
 ['Ready for the current','The current moves again after another bloom. Plan both friends’ positions.','Water both exits, using a rock-held splash on the lily; finish Pip’s preparation before sending Nori onto the two-arrow current.','Once Nori reaches the second arrow, is Pip ready for the shared flower?'],
 ['Both paths home','Bring both friends home. Watch what each bloom changes for both paths.','Prepare both central positions, use a shared river-and-lily departure, then preserve the occupied landing flowers for the two final exits.','What must still be available after the shared departure?']
];
for(const [i,b]of levels.entries()){const[name,intro,lesson,hint]=descriptions[i];Object.assign(b,{name,intro,lesson,hints:[hint],revision:4});}
if(require.main===module){if(process.argv.includes('--json'))process.stdout.write(JSON.stringify(levels,null,2));else console.log(JSON.stringify(levels.map(b=>{const a=audit(b);let s=R.initial(b);return {number:b.number,errors:R.validate(b),buds:b.buds,ponds:b.ponds,solution:a.solution,stats:a.stats,ablations:ablate(b),individualWater:b.ponds.map((p,i)=>R.solver({...b,ponds:b.ponds.map((v,j)=>i===j?{x:v.x,y:v.y}:v)}).solve(R.initial(b)).count),trace:a.solution.path.map(id=>{s=R.step(b,s,id);return {id,events:s.events,pets:s.pets.map(p=>[p.id,p.x,p.y])};})};}),null,2));}

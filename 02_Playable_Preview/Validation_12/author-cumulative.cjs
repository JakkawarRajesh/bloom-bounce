// Authored progression. Every retained mechanic is checked by removal in verify.cjs.
const fs=require('node:fs'),path=require('node:path'),R=require('./rules.js'),old=require('./design/levels-v4.json');
const boards=R.copy(old),bud=(id,x,y)=>({id,x,y});
function layout(n,source){const meta=boards[n-1];boards[n-1]={...R.copy(source),id:meta.id,number:n,charm:meta.charm};return boards[n-1];}
function text(n,name,intro,lesson,hints){Object.assign(boards[n-1],{name,intro,lesson,hints});}
function water(n,id){const b=boards[n-1];b.ponds[0].waters=id;b.buds.find(v=>v.id===id).thirsty=true;}
boards[1].ponds=[{x:1,y:1}];water(2,'B');
text(2,'Wake a thirsty bud','New: bloom beside the pond to water its marked bud B.','Pond water awakens a required flower; an unopened flower remains safe to stand on.',['Find a flower beside the pond. The matching droplet marks the bud it waters.','Water B while moving Pip right; then use B to move up.']);
water(3,'A');
text(3,'A ripple for two','Wake the thirsty middle bud, then bring both friends home.','Nori must move around the pond before the ripple unlocks the shared bloom.',['Move Nori upward first.','A bloom beside the pond waters A, which both friends will need.']);
const four=layout(4,{...old[3],buds:[bud('A',2,2),bud('B',2,3),bud('C',3,1),bud('D',4,3),bud('E',3,4)],ponds:[{x:4,y:4}],pets:[{id:'Pip',x:3,y:3,home:{x:4,y:2}},{id:'Nori',x:2,y:2,home:{x:1,y:1}}]});water(4,'C');
text(4,'A place to pause','New: rocks hold a friend safely. Prepare both friends before the shared bloom.','Water C while positioning Pip; uncover A; let the rock hold Nori as Pip goes home; then release Nori.',['Watch both friends: a bloom beside one can move the other too.','Prepare Pip first, uncover the middle flower, then use the rock to hold Nori.']);
const five=layout(5,four);five.buds.push(bud('F',2,1));five.pets[1].home={x:0,y:1};
// The final release flower begins under the waiting friend, so it cannot be spent early.
text(5,'Leave a flower behind','The waiting place hides a flower you will need on the way home.','Use the pond and rock together, then step away from the waiting bud to make the final push possible.',['The bud underneath Nori becomes useful after Nori leaves it.','Bring Pip home before releasing Nori; keep the waiting-place bud for the last push.']);
boards[5].ponds=[{x:3,y:0}];water(6,'E');
text(6,'Hold then release','Water the last flower while keeping Pip safely beside the rock.','A shared push uses the rock, and a later shore bloom waters the only exit flower.',['Sending Nori left too early loses the route home.','First uncover the shared bud, move Nori upward, then water the release flower.']);
const seven=layout(7,old[8]);seven.pets[1].home={x:2,y:4};seven.buds=seven.buds.filter(v=>v.id!=='E');water(7,'F');
text(7,'A leaf and a ripple','New: landing on a lily also makes a watering ripple. The leaf sinks when you leave.','Nori lands on the lily to water F, waits safely against the rock during the shared bloom, then leaves the pond.',['The lily is a safe landing and can wake the thirsty flower.','Set Pip beside the shared flower and Nori on the leaf before opening it.']);
const eight=boards[7];eight.rocks=[{x:2,y:3}];eight.pets[1].home={x:0,y:0};water(8,'G');
text(8,'Save the crossing','Use the rock to hold Pip while Nori clears the route.','Two upward pushes prepare Nori; the rock blocks Pip during a shared release; Pip then crosses the lily and waters the exit flower.',['Pip needs the lily; Nori needs the ground route above.','Prepare Nori above the shared flower. The rock holds Pip while Nori moves left.']);
water(9,'E');
text(9,'A sheltered crossing','Water the final exit, then choose when to leave the lily.','The lily waters E; the rock holds Nori while Pip is lifted; preserve the dry-land exit for after Nori leaves.',['Waiting on the leaf does not sink it. Leaving does.','Use the rock during the shared bloom, then guide Nori off the leaf toward the watered exit.']);
const ten=layout(10,boards[8]);ten.currents=[{x:2,y:1,dir:'left'}];ten.pets[0].home={x:1,y:1};
text(10,'A river after the bloom','New: after a push, a current carries a friend one arrow step.','Keep the pond, rock and lily plan, then account for Pip’s extra current step into the matching home.',['Pip needs a push upward followed by a current step left.','Hold Nori on the lily while the shared flower lifts Pip onto the river.']);
const eleven=layout(11,old[11]);eleven.pets[0].home={x:2,y:1};eleven.buds=eleven.buds.filter(v=>!['G','I'].includes(v.id));water(11,'H');
text(11,'Two routes through water','Hold one friend on the lily while the other reaches the current.','Use the river to bring Pip home, then release Nori from the rock and spend the watered flower on the final ground step.',['Pip must reach the river before Nori leaves the leaf.','Keep the central bud until Pip is above it and Nori is below it.']);
water(12,'G');
text(12,'The two departures','Combine the pond, rock, lily and current to bring both friends home.','The pond unlocks G; the rock protects Nori while Pip reaches the current; the shared flower releases both friends, each with a final exit.',['Watering the upper exit is only the beginning. Plan both departures.','Keep the central bud for Pip above it and Nori below it; preserve both final exit flowers.']);
for(const b of boards){if(b.number>1)b.revision=3;const errors=R.validate(b),s=R.solver(b).solve(R.initial(b));if(errors.length||!s.count)throw Error(JSON.stringify({n:b.number,errors,s}));if(!process.argv.includes('--json'))console.log(JSON.stringify({level:b.number,...s,noRock:R.solver({...b,rocks:[]}).solve(R.initial(b)).count,noWater:R.solver({...b,ponds:b.ponds.map(p=>({x:p.x,y:p.y}))}).solve(R.initial(b)).count,noLily:R.solver({...b,lilies:[]}).solve(R.initial(b)).count,noCurrent:R.solver({...b,currents:[]}).solve(R.initial(b)).count}));}
if(process.argv.includes('--json'))process.stdout.write(JSON.stringify(boards,null,2)+'\n');

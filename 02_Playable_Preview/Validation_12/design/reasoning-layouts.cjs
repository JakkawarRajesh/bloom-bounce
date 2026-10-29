const R=require('../rules.js'),old=require('./levels-v5.json'),{audit,ablate}=require('../reasoning-audit.cjs');
const bud=(id,x,y,thirsty=false)=>({id,x,y,...thirsty?{thirsty:true}:{}}),pet=(id,x,y,hx,hy)=>({id,x,y,home:{x:hx,y:hy}});
const five={...R.copy(old[4]),buds:[bud('A',1,2),bud('B',2,3),bud('C',2,4),bud('E',0,3),bud('F',2,2,true),bud('G',1,1)],ponds:[{x:0,y:2,waters:'F'}],rocks:[{x:3,y:2}],pets:[pet('Pip',2,2,2,0),pet('Nori',1,2,0,4)]};
const nine={...R.copy(old[8]),buds:[bud('A',1,4,true),bud('B',0,2),bud('C',1,2),bud('D',2,2),bud('E',2,1),bud('F',1,3),bud('G',3,1),bud('H',2,3),bud('I',0,0,true)],ponds:[{x:3,y:2,waters:'I'},{x:3,y:3,waters:'A'}],rocks:[{x:0,y:3}],lilies:[{x:3,y:2}],pets:[pet('Pip',2,2,2,0),pet('Nori',1,3,4,2)]};
const ten={...R.copy(old[11]),number:10,id:'v3-10',charm:old[9].charm};ten.buds=ten.buds.filter(v=>!['A','H','I'].includes(v.id));ten.pets[0].x=2;ten.pets[1].home={x:1,y:4};
// The detour above the garden is required; a direct shared push would strand Pip on the exit bud.
nine.pets[0].home={x:0,y:0};nine.buds.find(v=>v.id==='I').x=2;
nine.buds=nine.buds.filter(v=>v.id!=='E');
const eleven={...R.copy(old[10]),buds:[bud('A',1,4,true),bud('B',3,4),bud('C',3,3,true),bud('D',2,1),bud('E',4,2),bud('F',2,3),bud('G',0,2)],ponds:[{x:3,y:2,waters:'A'},{x:4,y:3,waters:'C'}],lilies:[{x:3,y:2}],rocks:[{x:2,y:2}],currents:[{x:1,y:2,dir:'up'},{x:1,y:1,dir:'right'}],pets:[pet('Pip',3,3,4,1),pet('Nori',1,3,0,0)]};
module.exports={five,nine,ten,eleven};
if(require.main===module)for(const b of Object.values(module.exports)){let state=R.initial(b);const a=audit(b);console.log(JSON.stringify({number:b.number,errors:R.validate(b),...a,ablations:ablate(b),individualCurrents:b.currents.map((c,i)=>R.solver({...b,currents:b.currents.filter((_,j)=>i!==j)}).solve(R.initial(b)).count),trace:a.solution.path?.map(id=>{state=R.step(b,state,id);return {id,pets:state.pets.map(p=>[p.id,p.x,p.y]),events:state.events};})}));}

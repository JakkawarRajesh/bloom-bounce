const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const project=path.resolve(__dirname,'..'),source=path.resolve(project,'../../../02_Playable_Preview/Expansion_24');
const R=require(path.join(source,'rules.js')),levels=require(path.join(source,'levels.json'));
const pos=p=>p?p.x+','+p.y:'';
function signature(s){
 const pets=p=>p.slice().sort((a,b)=>a.id.localeCompare(b.id)).map(p=>p.id+':'+pos(p)).join(';');
 const list=a=>a.slice().sort().join(',');
 const bad=a=>a.map(v=>[v.id,v.x,v.y,v.phase,v.reason].join('~')).join(';');
 return [pets(s.pets),list(s.used),list(s.watered),list(s.saved),list(s.sunk),s.outcome,s.reason,bad(s.bad),
 s.events.map(e=>[e.type,e.phase||'',e.id||'',pos(e.from),pos(e.to),e.x||0,e.y||0].join('~')).join(';'),
 s.frames.map(f=>[f.phase,pets(f.pets),list(f.saved),list(f.sunk),bad(f.bad)].join('^')).join(';')].join('|');
}
const cases=[],solutions=[];
for(const b of levels){
 const seen=new Set();
 function visit(s,moves){if(s.outcome!=='playing'||seen.has(R.key(s)))return;seen.add(R.key(s));
 for(const bud of b.buds){const n=R.step(b,s,bud.id);cases.push({level:b.number,moves,bud:bud.id,changed:n!==s,hash:crypto.createHash('sha256').update(signature(n)).digest('hex')});if(n!==s)visit(n,moves.concat(bud.id));}}
 visit(R.initial(b),[]);const sol=R.solver(b).solve(R.initial(b));solutions.push({level:b.number,count:sol.count,path:sol.path,min:sol.min});
}
const files={
 'Assets/Resources/Levels.json':JSON.stringify({levels:levels.map((level,i)=>({optimalMoves:solutions[i].min,...level}))},null,2),
 'Assets/Editor/Fixtures/reference.json':JSON.stringify({rulesVersion:7,revision:4,cases,solutions})
};
if(process.argv.includes('--stdout'))process.stdout.write(JSON.stringify(files));
else{for(const [name,text]of Object.entries(files)){const file=path.join(project,name);fs.mkdirSync(path.dirname(file),{recursive:true});fs.writeFileSync(file,text+'\n');}console.log(JSON.stringify({levels:levels.length,cases:cases.length,changed:cases.filter(c=>c.changed).length}));}

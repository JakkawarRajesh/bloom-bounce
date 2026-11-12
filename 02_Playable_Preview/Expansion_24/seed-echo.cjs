const fs=require('node:fs'),path=require('node:path'),A=require('./author-levels.cjs'),R=require('./rules.js');
const clone=v=>JSON.parse(JSON.stringify(v)),same=(a,b)=>a.x===b.x&&a.y===b.y;
let data=JSON.parse(fs.readFileSync(path.join(__dirname,'search-2.json'))),out=[],seen=new Set(),tested=0,repeats=0;
for(const e of data.pool.slice(0,18)){
 for(let i=0;i<e.b.buds.length;i++){
 if(e.b.buds[i].bell)continue;
 let base=clone(e.b);base.buds[i].echo=true;
 let probe=clone(base);probe.pets.forEach(p=>p.home={x:-4,y:-4});let f=A.fast(probe,12000),visited=new Set();
 function walk(s,depth){
  if(s[7]||depth>23||visited.size>5000)return;let key=s.join(',');if(visited.has(key))return;visited.add(key);
  if(s[3]&&depth>=12){repeats++;let ps=s.slice(0,2).map(c=>({x:c%base.size,y:Math.floor(c/base.size)}));
   if(!ps.some(p=>[...base.rocks,...base.ponds,...base.currents,...(base.gates||[]),...(base.plates||[]),...base.pets].some(v=>same(v,p)))){
    let c=clone(base);c.pets.forEach((p,j)=>p.home=ps[j]);c.buds=c.buds.filter(v=>!ps.some(p=>same(v,p)));let k=JSON.stringify(c);
    if(!seen.has(k)){seen.add(k);tested++;let q=A.evaluate(c,3);if(q&&q.need.echo){out.push(q);console.log(JSON.stringify({found:out.length,min:q.s.min,dec:q.s.dec,need:q.need}));}}
   }
  }
  for(let a=0;a<base.buds.length;a++){let n=f.step(s,a);if(n)walk(n,depth+1)}
 }walk(f.initial,0);
 }
}
out.sort((a,b)=>b.score-a.score);if(out.length)fs.writeFileSync(path.join(__dirname,'search-3.json'),JSON.stringify({pool:out.slice(0,180),archive:out.filter(e=>Object.values(e.need).every(Boolean)),seed:20310722,tries:0}));
console.log(JSON.stringify({tested,repeats,echoSeeds:out.length}));

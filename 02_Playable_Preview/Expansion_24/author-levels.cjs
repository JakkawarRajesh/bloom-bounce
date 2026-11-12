const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..'),old=require('../Validation_12/levels.json');
const R=require('./rules.js'),clone=v=>JSON.parse(JSON.stringify(v)),same=(a,b)=>a.x===b.x&&a.y===b.y;
function fast(b,limit=15000){
 const N=b.size,P=p=>p.y*N+p.x,coords=c=>[c%N,Math.floor(c/N)],buds=b.buds.map(P),homes=b.pets.map(p=>P(p.home)),rocks=new Set(b.rocks.map(P)),water=new Set(b.ponds.map(P)),lilies=b.lilies.map(P),curr=new Map(b.currents.map(v=>[P(v),{up:[0,-1],right:[1,0],down:[0,1],left:[-1,0]}[v.dir]])),thirst=b.buds.map(v=>v.thirsty),target=new Map(b.ponds.filter(v=>v.waters).map(v=>[P(v),b.buds.findIndex(q=>q.id===v.waters)])),pondnear=buds.map(c=>{let [x,y]=coords(c);return b.ponds.filter(p=>Math.abs(p.x-x)+Math.abs(p.y-y)===1).map(p=>target.get(P(p))).filter(i=>i>=0)}),gates=new Map((b.gates||[]).map(v=>[P(v),v.link])),plates=(b.plates||[]).map(v=>[P(v),v.link]);
 const initial=[...b.pets.map(P),0,0,0,0,0,0];
 const spent=(s,i)=>(b.buds[i].echo?s[3]:s[2])&(1<<i);
 function step(s,i){
  if(s[7]||spent(s,i)||thirst[i]&&!(s[4]&(1<<i)))return null;
  let [x,y]=coords(buds[i]),aff=s.slice(0,2).map((c,j)=>{let[a,z]=coords(c);return !(s[5]&(1<<j))&&(b.buds[i].bell? (a===x||z===y)&&Math.abs(a-x)+Math.abs(z-y)===2:Math.abs(a-x)+Math.abs(z-y)===1)});
  if(!aff.some(Boolean)||s.slice(0,2).some((c,j)=>!(s[5]&(1<<j))&&c===buds[i]))return null;
  let n=s.slice();if(n[2]&(1<<i))n[3]|=1<<i;else n[2]|=1<<i;pondnear[i].forEach(t=>n[4]|=1<<t);
  for(let phase=0;phase<2;phase++){
   let before=n.slice(0,2),gateOpen=link=>plates.some(([c,l])=>l===link&&before.some((p,j)=>p===c&&!(n[5]&(1<<j))));
   for(let j=0;j<2;j++){if(n[5]&(1<<j))continue;let[a,z]=coords(before[j]),d=phase?curr.get(before[j]):aff[j]?(b.buds[i].bell?[(x-a)/2,(y-z)/2]:[a-x,z-y]):null;if(!d)continue;
    let tx=a+d[0],ty=z+d[1],t=ty*N+tx;if(tx<0||ty<0||tx>=N||ty>=N){n[7]=-1;continue}
    if(rocks.has(t)||gates.has(t)&&!gateOpen(gates.get(t)))continue;n[j]=t;
    let li=lilies.indexOf(before[j]);if(li>=0)n[6]|=1<<li;
   }
   for(let j=0;j<2;j++){if(n[5]&(1<<j))continue;let c=n[j],li=lilies.indexOf(c);if(water.has(c)&&(li<0||n[6]&(1<<li))||buds.some((v,i)=>v===c&&spent(n,i))||homes[1-j]===c||!(n[5]&(1<<(1-j)))&&(n[1-j]===c||c===before[1-j]&&n[1-j]===before[j]))n[7]=-1}
   if(n[7])return n;
   for(let j=0;j<2;j++)if(!(n[5]&(1<<j))){if(n[j]!==before[j]&&target.has(n[j]))n[4]|=1<<target.get(n[j]);if(n[j]===homes[j])n[5]|=1<<j}
  }return n;
 }
 const memo=new Map();function solve(s){if(s[7])return{count:0,min:0,dec:0,delayed:0,depth:0,path:[]};if(s[5]===3)return{count:1,min:0,dec:0,delayed:0,depth:0,path:[]};let k=s.join(',');if(memo.has(k))return memo.get(k);if(memo.size>limit)throw Error('budget');let r={count:0,min:999,dec:999,delayed:999,depth:0,path:[]};memo.set(k,r);let opts=[];
 for(let i=0;i<buds.length;i++){let n=step(s,i);if(!n)continue;let t=solve(n);if(!n[7]){r.depth=Math.max(r.depth,1+t.depth);opts.push([i,t])}}
 let trap=opts.some(([i,t])=>!t.count),delay=opts.some(([i,t])=>!t.count&&t.depth>0);
 for(let[i,t]of opts)if(t.count){r.count+=t.count;if(t.min+1<r.min){r.min=t.min+1;r.path=[b.buds[i].id,...t.path]}r.dec=Math.min(r.dec,t.dec+Number(trap));r.delayed=Math.min(r.delayed,t.delayed+Number(delay))}
 if(!r.count)r.min=r.dec=r.delayed=0;return r;}
 return{initial,step,solve,memo}
}
let seed=20261101;const rand=()=>((seed=(Math.imul(seed,1664525)+1013904223)>>>0)/4294967296),pick=a=>a[Math.floor(rand()*a.length)];
function free(b,except){let a=[];for(let y=0;y<b.size;y++)for(let x=0;x<b.size;x++){let p={x,y};if(![...b.buds,...b.rocks,...b.ponds,...b.currents,...b.pets.map(v=>v.home),...(b.gates||[]),...(b.plates||[])].some(v=>v!==except&&same(v,p)))a.push(p)}return a}
function mutate(src,stage=1){
 let b=clone(src),kind=Math.floor(rand()*14),v,p;
 if(kind===0&&b.buds.length<23){p=pick(free(b));if(p)b.buds.push({...p,id:'Z'+Math.floor(rand()*1e8),bell:rand()<.25})}
 if(kind===1&&b.buds.length>9){v=pick(b.buds.filter(v=>!v.thirsty));if(v)b.buds=b.buds.filter(q=>q!==v)}
 if(kind===2){v=pick(b.buds);p=pick(free(b,v));if(p)Object.assign(v,p)}
 if(kind===3){v=pick(b.buds);v.bell=!v.bell;v.echo=false}
 if(kind===4){v=pick(b.pets);let cells=[];for(let y=0;y<b.size;y++)for(let x=0;x<b.size;x++){p={x,y};if(![...b.rocks,...b.ponds,...(b.gates||[]),...b.pets.filter(q=>q!==v),...b.pets.map(q=>q.home)].some(q=>same(p,q)))cells.push(p)}p=pick(cells);if(p)Object.assign(v,p)}
 if(kind===5){v=pick(b.pets).home;p=pick(free(b,v).filter(p=>!b.pets.some(q=>same(p,q))));if(p)Object.assign(v,p)}
 if(kind===6){v=pick(b.currents);if(rand()<.4)v.dir=pick(['up','down','right','left']);else{p=pick(free(b,v));if(p)Object.assign(v,p)}}
 if(kind===7){v=pick(b.rocks);p=pick(free(b,v).filter(p=>!b.pets.some(q=>same(p,q))));if(p)Object.assign(v,p)}
 if(kind===8){v=pick(b.ponds);p=pick(free(b,v).filter(p=>!b.pets.some(q=>same(p,q))));if(p){b.lilies.filter(l=>same(l,v)).forEach(l=>Object.assign(l,p));Object.assign(v,p)}}
 if(kind===9){let[a,c]=[pick(b.buds),pick(b.buds)];p={x:a.x,y:a.y};a.x=c.x;a.y=c.y;Object.assign(c,p)}
 if(kind===10){v=pick(b.ponds);p=pick(b.buds);b.buds.find(q=>q.id===v.waters).thirsty=false;p.thirsty=true;v.waters=p.id}
 if(kind===11&&stage>=2){b.gates=b.gates||[];b.plates=b.plates||[];if(!b.gates.length){p=pick(free(b));if(p)b.gates.push({...p,link:'1'});p=pick(free(b));if(p)b.plates.push({...p,link:'1'})}else{v=pick([...b.gates,...b.plates]);p=pick(free(b,v));if(p)Object.assign(v,p)}}
 if(kind===12&&stage>=3){v=pick(b.buds);v.echo=!v.echo;v.bell=false}
 if(kind===13&&b.size===5){b.size=6;let dx=rand()<.5?1:0,dy=rand()<.5?1:0;[...b.buds,...b.pets,...b.pets.map(p=>p.home),...b.rocks,...b.ponds,...b.lilies,...b.currents,...(b.gates||[]),...(b.plates||[])].forEach(p=>{p.x+=dx;p.y+=dy})}
 return b;
}
function evaluate(b,stage=1){
 if(R.validate(b).length)return null;
 try{
 let f=fast(b,7000),s=f.solve(f.initial);if(!s.count||s.min<8||s.count>1e7)return null;
 let wins=m=>{let q=fast(m,7000);return q.solve(q.initial).count>0};
 let need={water:!wins({...b,ponds:b.ponds.map(p=>({...p,waters:null}))}),rock:!wins({...b,rocks:[]}),lily:!wins({...b,lilies:[]}),current:!wins({...b,currents:[]}),bell:b.buds.some(v=>v.bell)&&!wins({...b,buds:b.buds.map(v=>({...v,bell:false}))})};
 if(stage>=2)need.gate=!!b.gates?.length&&!wins({...b,plates:[]});
 if(stage>=3)need.echo=b.buds.some(v=>v.echo)&&!wins({...b,buds:b.buds.map(v=>({...v,echo:false}))});
 let score=s.min*22+s.dec*6+s.delayed*2-b.buds.length*.2+Object.values(need).filter(Boolean).length*55+(need.bell?200:0)+(need.gate?160:0)+(need.echo?200:0);
 return{b,s,need,score,states:f.memo.size};
 }catch(e){if(e.message==='budget')return null;throw e}
}
function gateSeeds(b){
 let f=fast(b),s=R.initial(b),out=[];
 for(let id of f.solve(f.initial).path){let n=R.step(b,s,id),before=s;
 for(let frame of n.frames){for(let j=0;j<2;j++){let p=frame.pets[j],q=before.pets[1-j];if(same(p,before.pets[j])||before.saved.includes(q.id))continue;
 let fixed=[...b.rocks,...b.ponds,...b.currents,...b.pets.map(v=>v.home)];
 if(fixed.some(v=>same(v,p)||same(v,q))||same(p,q))continue;
 let c=clone(b);c.buds=c.buds.filter(v=>!same(v,p));c.gates=[{x:p.x,y:p.y,link:'1'}];c.plates=[{x:q.x,y:q.y,link:'1'}];out.push(c)
 }before={...before,pets:frame.pets,saved:frame.saved}}s=n;
 }return out;
}
module.exports={fast,evaluate,mutate,gateSeeds};
if(require.main===module){
 const stage=Number(process.argv[2]||1),iterations=Number(process.argv[3]||3000),file=path.join(__dirname,'search-'+stage+'.json');
 let data=fs.existsSync(file)?JSON.parse(fs.readFileSync(file)):null;
 if(!data){let seeds=stage===1?[require('./seed.json')]:JSON.parse(fs.readFileSync(path.join(__dirname,'search-'+(stage-1)+'.json'))).pool.slice(0,40).flatMap(e=>stage===2?gateSeeds(e.b):e.b.buds.map((v,i)=>{let b=clone(e.b);if(!v.bell)b.buds[i].echo=true;return b}));
 data={pool:seeds.map(b=>evaluate(b,stage)).filter(Boolean),archive:[],seed:seed,tries:0};}
 seed=data.seed;const seen=new Set(data.pool.map(e=>JSON.stringify(e.b)));data.pool.sort((a,b)=>b.score-a.score);
 for(let z=0;z<iterations;z++){data.tries++;let parent=pick(data.pool.slice(0,rand()<.75?70:150));if(!parent)throw Error('No seeds');let b=mutate(parent.b,stage);if(rand()<.2)b=mutate(b,stage);let key=JSON.stringify(b);if(seen.has(key))continue;seen.add(key);let e=evaluate(b,stage);if(!e)continue;data.pool.push(e);data.pool.sort((a,b)=>b.score-a.score);if(data.pool.length>180)data.pool.splice(100+Math.floor(rand()*80),1);
 if(Object.values(e.need).every(Boolean)&&e.s.min>=10){data.archive.push(e);if(data.archive.length>4000){data.archive.sort((a,b)=>b.score-a.score);data.archive.length=4000}}}
 data.seed=seed;fs.writeFileSync(file,JSON.stringify(data));
 console.log(JSON.stringify({stage,tries:data.tries,archive:data.archive.length,range:data.archive.reduce((a,e)=>(a[e.s.min]=(a[e.s.min]||0)+1,a),{}),best:data.pool.slice(0,2).map(e=>({min:e.s.min,dec:e.s.dec,delayed:e.s.delayed,need:e.need,states:e.states}))}));
}
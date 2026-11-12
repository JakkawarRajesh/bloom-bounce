/* Bloom Bounce rules v7: ponds water plants, never honey pots; echo flags represent two-stage roses. */
const BloomRules = (() => {
  const copy = value => JSON.parse(JSON.stringify(value));
  const xy = p => `${p.x},${p.y}`;
  const same = (a,b) => a.x===b.x && a.y===b.y;
  const dirs = {up:[0,-1],right:[1,0],down:[0,1],left:[-1,0]};
  const active = (s,p) => !s.saved.includes(p.id);
  const initial = b => ({pets:copy(b.pets),used:[],watered:[],saved:[],sunk:[],outcome:'playing',reason:'',bad:[],events:[],frames:[]});
  const charges=v=>v.echo?2:1;
  const needsWater=v=>v.thirsty&&!v.bell;
  const spent=(s,v)=>s.used.filter(id=>id===v.id).length>=charges(v);
  const affects=(v,p)=>v.bell?(v.x===p.x||v.y===p.y)&&Math.abs(v.x-p.x)+Math.abs(v.y-p.y)===2:Math.abs(v.x-p.x)+Math.abs(v.y-p.y)===1;
  const gateOpen=(b,s,g)=>(b.plates||[]).some(l=>l.link===g.link&&s.pets.some(p=>active(s,p)&&same(p,l)));
  function usable(b,s,id) {
    const bud=b.buds.find(v=>v.id===id);
    return !!bud && (!needsWater(bud)||s.watered.includes(id)) && s.outcome==='playing' && !spent(s,bud) && !s.pets.some(p=>active(s,p)&&same(p,bud)) && s.pets.some(p=>active(s,p)&&affects(bud,p));
  }
  function water(s,b,pond,phase){
    if(pond?.waters&&!s.watered.includes(pond.waters)){
      const plant=b.buds.find(v=>v.id===pond.waters&&needsWater(v));
      if(!plant)return;
      s.watered.push(pond.waters);s.watered.sort();
      s.events.push({type:'water',phase,id:pond.waters,from:{x:pond.x,y:pond.y},to:copy(plant)});
    }
  }
  function phase(b,s,delta,kind) {
    const before=copy(s.pets);
    s.pets=s.pets.map(p=>{
      if(!active(s,p))return p;
      const d=delta(p);if(!d)return p;
      const to={...p,x:p.x+d[0],y:p.y+d[1]};
      if((b.gates||[]).some(g=>same(g,to)&&!gateOpen(b,s,g))){s.events.push({type:'gate-stop',phase:kind,id:p.id,x:to.x,y:to.y});return p;}
      if(b.rocks.some(r=>same(r,to))) {s.events.push({type:'stop',phase:kind,id:p.id,x:to.x,y:to.y});return p;}
      s.events.push({type:kind,id:p.id,from:{x:p.x,y:p.y},to:{x:to.x,y:to.y}});
      return to;
    });
    for(const p of before.filter(p=>active(s,p))) {
      const now=s.pets.find(q=>q.id===p.id);
      if(!same(p,now)&&b.lilies.some(l=>same(l,p))&&!s.sunk.includes(xy(p))) {
        s.sunk.push(xy(p));s.events.push({type:'sink',x:p.x,y:p.y});
      }
    }
    for(const p of s.pets.filter(p=>active(s,p))) {
      let reason='';
      if(p.x<0||p.y<0||p.x>=b.size||p.y>=b.size) reason=`${p.id} would leave the garden.`;
      else if(b.ponds.some(v=>same(v,p))&&(!b.lilies.some(v=>same(v,p))||s.sunk.includes(xy(p)))) reason=`${p.id} landed in uncovered pond water.`;
      else if(b.buds.some(v=>spent(s,v)&&same(v,p))) reason=`${p.id} landed on an open flower.`;
      else if(b.pets.some(q=>q.id!==p.id&&same(q.home,p))) reason=`${p.id} cannot enter ${b.pets.find(q=>q.id!==p.id&&same(q.home,p)).id}'s home. Match each friend to their own home.`;
      else if(s.pets.some(q=>q.id!==p.id&&active(s,q)&&same(q,p))) reason=`${p.id} collided with a friend.`;
      else if(s.pets.some(q=>q.id!==p.id&&active(s,q)&&same(p,before.find(v=>v.id===q.id))&&same(q,before.find(v=>v.id===p.id)))) reason=`${p.id} crossed head-on with a friend.`;
      if(reason)s.bad.push({id:p.id,x:p.x,y:p.y,phase:kind,reason});
    }
    if(!s.bad.length)for(const p of s.pets.filter(p=>active(s,p)))if(!same(p,before.find(q=>q.id===p.id)))water(s,b,b.ponds.find(v=>same(v,p)),kind);
    for(const p of s.pets.filter(p=>active(s,p))) if(same(p,p.home)&&!s.bad.some(v=>v.id===p.id)) {s.saved.push(p.id);s.events.push({type:'rescue',id:p.id});}
    s.saved.sort();s.sunk.sort();s.bad.sort((a,b)=>a.id.localeCompare(b.id));
    if(s.bad.length){s.outcome='failed';s.reason=s.bad.map(v=>v.reason).join(' ');}
    s.frames.push({phase:kind,pets:copy(s.pets),saved:[...s.saved],sunk:[...s.sunk],bad:copy(s.bad)});
  }
  function step(b,s,id) {
    if(!usable(b,s,id))return s;
    const bud=b.buds.find(v=>v.id===id),n=copy(s);
    n.used.push(id);n.events=[];n.frames=[];n.bad=[];n.reason='';
    for(const pond of b.ponds)if(Math.abs(pond.x-bud.x)+Math.abs(pond.y-bud.y)===1)water(n,b,pond,'bloom');
    phase(b,n,p=>affects(bud,p)?(bud.bell?[(bud.x-p.x)/2,(bud.y-p.y)/2]:[p.x-bud.x,p.y-bud.y]):null,'push');
    if(n.outcome!=='failed') phase(b,n,p=>{const c=b.currents.find(v=>same(v,p));return c?dirs[c.dir]:null;},'drift');
    if(n.outcome!=='failed') {
      if(n.saved.length===b.pets.length)n.outcome='won';
      else if(!b.buds.some(v=>usable(b,n,v.id))) {n.outcome='failed';n.reason='No usable buds remain. Undo or retry.';}
    }
    return n;
  }
  function key(s) {return JSON.stringify([s.pets.map(p=>[p.id,p.x,p.y]).sort(),[...s.used].sort(),[...s.watered].sort(),[...s.saved].sort(),[...s.sunk].sort(),s.outcome]);}
  function solver(b) {
    const memo=new Map();
    function solve(s) {
      if(s.outcome==='won')return {count:1,min:0,max:0,path:[]};
      if(s.outcome==='failed')return {count:0,min:null,max:null,path:null};
      const k=key(s);if(memo.has(k))return memo.get(k);
      if(memo.size>100000)throw Error('Search exceeded validation budget.');
      const r={count:0,min:null,max:null,path:null};
      // Mark early: each usable bud is consumed, so this graph is acyclic.
      memo.set(k,r);
      for(const bud of b.buds) {
        const n=step(b,s,bud.id);if(n===s)continue;
        const tail=solve(n);if(!tail.count)continue;
        r.count+=tail.count;
        if(r.min===null||tail.min+1<r.min){r.min=tail.min+1;r.path=[bud.id,...tail.path];}
        r.max=Math.max(r.max||0,tail.max+1);
      }
      return r;
    }
    return {solve,memo};
  }
  function replay(b,ids) {
    if(!Array.isArray(ids)||ids.length>b.buds.reduce((n,v)=>n+charges(v),0))return null;
    let s=initial(b);
    for(const id of ids){const n=step(b,s,id);if(n===s)return null;s=n;}
    return s;
  }
  function validate(b) {
    const errors=[];
    if(!Number.isInteger(b.size)||b.size<3||b.size>6)errors.push('Board size must be 3-6.');
    for(const name of ['buds','pets','rocks','ponds','lilies','currents'])if(!Array.isArray(b[name]))errors.push(`Missing ${name}.`);
    if(errors.length)return errors;
    for(const name of ['gates','plates'])if(b[name]!=null&&!Array.isArray(b[name]))errors.push('Invalid '+name);
    if(errors.length)return errors;
    const bounds=p=>Number.isInteger(p.x)&&Number.isInteger(p.y)&&p.x>=0&&p.y>=0&&p.x<b.size&&p.y<b.size;
    for(const name of ['buds','pets','rocks','ponds','lilies','currents']){
      if(b[name].some(v=>!bounds(v)))errors.push(`${name}: out of bounds.`);
      if(new Set(b[name].map(xy)).size!==b[name].length)errors.push(`${name}: duplicate positions.`);
    }
    for(const name of ['buds','pets'])if(new Set(b[name].map(v=>v.id)).size!==b[name].length||b[name].some(v=>typeof v.id!=='string'||!v.id))errors.push(`${name}: invalid IDs.`);
    if(!b.pets.length||!b.buds.length)errors.push('Need creatures and buds.');
    if(b.currents.some(v=>!dirs[v.dir]))errors.push('Invalid current direction.');
    const water=[...b.ponds,...b.currents],solid=[...b.rocks,...water,...(b.gates||[])];
    if(new Set(solid.map(xy)).size!==solid.length)errors.push('Overlapping terrain.');
    if(b.lilies.some(v=>!b.ponds.some(p=>same(p,v))))errors.push('Lily needs pond beneath it.');
    if(b.ponds.some(p=>p.waters&&!b.buds.some(v=>v.id===p.waters&&needsWater(v))))errors.push('A pond must water a thirsty plant.');
    if(b.buds.some(v=>needsWater(v)&&!b.ponds.some(p=>p.waters===v.id)))errors.push('Each thirsty bud needs a watering pond.');
    if(b.buds.some(v=>v.bell&&v.thirsty))errors.push('Honey pots cannot require water.');
    if(b.buds.some(v=>solid.some(p=>same(p,v))))errors.push('Bud must be on ordinary ground.');
    if(b.pets.some(v=>!v.home||!bounds(v.home)||solid.some(p=>same(p,v.home))||b.buds.some(p=>same(p,v.home))))errors.push('Home must be on free ordinary ground.');
    if(b.pets.some(v=>b.rocks.some(p=>same(p,v))||(b.ponds.some(p=>same(p,v))&&!b.lilies.some(p=>same(p,v)))||(v.home&&same(v,v.home))))errors.push('Invalid creature start.');
    if(b.pets.some(v=>b.pets.some(q=>q.id!==v.id&&q.home&&same(v,q.home))))errors.push('A creature cannot start in another home.');
    if(b.pets.every(v=>v.home)&&new Set(b.pets.map(v=>xy(v.home))).size!==b.pets.length)errors.push('Homes must be distinct.');
    for(const name of ['gates','plates'])if(Array.isArray(b[name])){
      if(b[name].some(v=>!bounds(v)||typeof v.link!=='string'||!v.link))errors.push('Invalid '+name+' position or link');
      if(new Set(b[name].map(xy)).size!==b[name].length)errors.push('Duplicate '+name);
    }
    if((b.plates||[]).some(v=>solid.some(p=>same(p,v))||b.pets.some(p=>same(p.home,v))))errors.push('Plate needs ground');
    if((b.gates||[]).some(g=>!(b.plates||[]).some(p=>p.link===g.link)))errors.push('Gate needs matching plate');
    if((b.plates||[]).some(p=>!(b.gates||[]).some(g=>p.link===g.link)))errors.push('Plate needs matching gate');
    if(b.pets.some(p=>(b.gates||[]).some(g=>same(p,g))))errors.push('Start inside gate');
    if(b.buds.some(v=>v.bell&&v.echo))errors.push('A bud cannot be bell and echo');
    return errors;
  }
  return {charges,needsWater,spent,affects,gateOpen,initial,usable,step,key,solver,replay,validate,same,copy};
})();
if(typeof module!=='undefined')module.exports=BloomRules;


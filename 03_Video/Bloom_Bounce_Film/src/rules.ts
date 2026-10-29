export type Pt={x:number;y:number};
export type Bud=Pt&{id:string};
export type Pet=Pt&{id:string;home:Pt;color:string};
export type Board={size:number;buds:Bud[];ponds:Pt[];rocks:Pt[];pets:Pet[];grown?:string[]};
export type State={pets:Pet[];used:string[];saved:string[];outcome:'playing'|'won'|'failed';reason:string};
export const same=(a:Pt,b:Pt)=>a.x===b.x&&a.y===b.y;
export const LEVEL:Board={size:4,buds:[{id:'A',x:1,y:2},{id:'B',x:3,y:3},{id:'C',x:3,y:2},{id:'D',x:2,y:3}],ponds:[{x:2,y:1}],rocks:[],pets:[{id:'Pip',x:2,y:2,home:{x:3,y:0},color:'#FFC45B'}]};
export const DUO:Board={size:5,buds:[{id:'A',x:2,y:2},{id:'B',x:3,y:3},{id:'C',x:4,y:1}],ponds:[{x:4,y:2}],rocks:[],pets:[{id:'Pip',x:1,y:2,home:{x:0,y:2},color:'#FFC45B'},{id:'Nori',x:3,y:2,home:{x:2,y:0},color:'#74D2BA'}]};
export function initial(b:Board):State{return {pets:b.pets.map(p=>({...p})),used:[...(b.grown||[])],saved:[],outcome:'playing',reason:''};}
export function move(b:Board,s:State,id:string):State {
 const bud=b.buds.find(v=>v.id===id);
 if(!bud||s.outcome!=='playing'||s.used.includes(id)||s.pets.some(p=>!s.saved.includes(p.id)&&same(p,bud)))return s;
 const next:State={...s,used:[...s.used,id],saved:[...s.saved],pets:s.pets.map(p=>({...p})),reason:''};
 next.pets=next.pets.map(p=>{if(s.saved.includes(p.id))return p;if(Math.abs(p.x-bud.x)+Math.abs(p.y-bud.y)!==1)return p;return {...p,x:p.x+(p.x-bud.x),y:p.y+(p.y-bud.y)};});
 for(const p of next.pets){
  if(next.saved.includes(p.id))continue;
  if(p.x<0||p.y<0||p.x>=b.size||p.y>=b.size){next.outcome='failed';next.reason=p.id+' left the garden.';break;}
  if(b.ponds.some(v=>same(v,p))){next.outcome='failed';next.reason=p.id+' landed in the pond.';break;}
  if(b.rocks.some(v=>same(v,p))||b.buds.some(v=>next.used.includes(v.id)&&same(v,p))||next.pets.some(q=>q.id!==p.id&&!next.saved.includes(q.id)&&same(p,q))){next.outcome='failed';next.reason='The landing square is blocked.';break;}
  if(same(p,p.home))next.saved.push(p.id);
 }
 if(next.outcome!=='failed'&&next.saved.length===b.pets.length)next.outcome='won';
 return next;
}
export function after(b:Board,ids:string[]):State{return ids.reduce((s,id)=>move(b,s,id),initial(b));}
export function solutions(b:Board,s=initial(b)):string[][]{
 if(s.outcome==='won')return [[]];if(s.outcome==='failed')return [];
 const routes:string[][]=[];
 for(const bud of b.buds){const n=move(b,s,bud.id);if(n===s)continue;for(const tail of solutions(b,n))routes.push([bud.id,...tail]);}
 return routes;
}

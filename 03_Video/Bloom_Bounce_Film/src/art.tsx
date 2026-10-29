import React from 'react';
import {useCurrentFrame,useVideoConfig,interpolate} from 'remotion';
import {Board as BoardData,State,initial,move,same} from './rules';
export const C={cream:'#FFF8E9',ink:'#263D37',muted:'#63736A',green:'#477C55',lime:'#DFF295',pink:'#F48D9C',red:'#C6474D',teal:'#5AB9B2',paper:'#FFFFFF',soil:'#99B57E'};
export const clamp=(x:number)=>Math.max(0,Math.min(1,x));
export const ease=(x:number)=>{const a=clamp(x);return a*a*(3-2*a);};
export const useTime=()=>useCurrentFrame()/useVideoConfig().fps;
export function Pip({x=0,y=0,size=100,color='#FFC45B',happy=false,worried=false,blink=false}:{x?:number;y?:number;size?:number;color?:string;happy?:boolean;worried?:boolean;blink?:boolean}){
 return <g transform={`translate(${x},${y}) scale(${size/110})`}>
  <ellipse cy="43" rx="40" ry="11" fill="#173D29" opacity=".15"/>
  <ellipse cx="-23" cy="36" rx="15" ry="7" fill="#D98947"/><ellipse cx="23" cy="36" rx="15" ry="7" fill="#D98947"/>
  <path d="M-41 20 Q-55 4 -44 -7 Q-29 -12 -29 9Z" fill={color}/><path d="M41 20 Q55 4 44 -7 Q29 -12 29 9Z" fill={color}/>
  <path d="M-39 18 Q-49 -15 -26 -35 Q-18 -43 -13 -48 Q-3 -59 5 -43 Q16 -51 26 -40 Q47 -25 43 11 Q42 42 0 42 Q-35 44 -39 18" fill={color} stroke="#664B30" strokeWidth="2.5"/>
  <ellipse cx="-16" cy="-22" rx="15" ry="8" fill="#FFFFFF" opacity=".27"/>
  {happy?<><path d="M-26 -3 Q-19 -12 -12 -3 M12 -3 Q19 -12 26 -3" fill="none" stroke={C.ink} strokeWidth="5" strokeLinecap="round"/><path d="M-8 11 Q0 22 8 11" fill="#8C4B46" stroke={C.ink} strokeWidth="2"/></>:<>
   <ellipse cx="-18" cy="-5" rx="7" ry={blink?1.5:10} fill={C.ink}/><ellipse cx="18" cy="-5" rx="7" ry={blink?1.5:10} fill={C.ink}/>
   {!blink&&<><circle cx="-20" cy="-9" r="2.2" fill="#FFF"/><circle cx="16" cy="-9" r="2.2" fill="#FFF"/></>}
   {worried?<path d="M-7 16 Q0 8 7 16 M-27 -24 L-14 -20 M14 -20 L27 -24" fill="none" stroke={C.ink} strokeWidth="3" strokeLinecap="round"/>:<path d="M-7 11 Q0 18 7 11" fill="none" stroke={C.ink} strokeWidth="3" strokeLinecap="round"/>}
  </>}
  <ellipse cx="-30" cy="10" rx="8" ry="4" fill="#F18089" opacity=".65"/><ellipse cx="30" cy="10" rx="8" ry="4" fill="#F18089" opacity=".65"/>
 </g>;
}
export function Flower({x=0,y=0,size=90,open=0,label}:{x?:number;y?:number;size?:number;open?:number;label?:string}){
 const p=clamp(open);
 return <g transform={`translate(${x},${y}) scale(${size/100})`}>
  <ellipse cy="34" rx="35" ry="9" fill="#315B3A" opacity=".14"/>
  <path d="M0 30 Q-4 8 0 -10" stroke="#3E8350" strokeWidth="9" fill="none" strokeLinecap="round"/>
  <path d="M-1 20 Q-37 24 -28 1 Q-12 1 -1 20 M2 16 Q31 16 29 -6 Q7 -4 2 16" fill="#5B9E60"/>
  <g transform={`translate(0,-15) scale(${.8+p*.2})`}>
   {Array.from({length:6},(_,i)=><ellipse key={i} cx="0" cy={-12-10*p} rx={12+4*p} ry={20+2*p} transform={`rotate(${i*60*p})`} fill={i%2?'#F597A6':'#F9B2BC'} stroke="#D56F88" strokeWidth="1.7"/>)}
   {p<.6&&<path d="M-18 8 Q0 -4 18 8 Q11 26 0 25 Q-13 24 -18 8" fill="#6FAD67" opacity={1-p}/>}
   <circle r={14*p} fill="#FFD370" stroke="#D59942" strokeWidth={p*2}/>
   {p>.8&&<><circle cx="-5" cy="-2" r="1.6" fill="#835D38"/><circle cx="5" cy="-2" r="1.6" fill="#835D38"/><path d="M-4 4 Q0 8 4 4" fill="none" stroke="#835D38" strokeWidth="1.5"/></>}
  </g>
  {label&&<g transform="translate(-37,-34)"><circle r="15" fill={C.cream} stroke={C.green} strokeWidth="2"/><text y="5.5" textAnchor="middle" fontSize="18" fontWeight="800" fill={C.ink}>{label}</text></g>}
 </g>;
}
export function House({x,y,size=115,color='#FFC45B',name='Pip',open=false}:{x:number;y:number;size?:number;color?:string;name?:string;open?:boolean}){
 return <g transform={`translate(${x},${y}) scale(${size/120})`}>
  <ellipse cy="39" rx="47" ry="10" fill="#315B3A" opacity=".17"/>
  <path d="M-43 -9 L-39 37 Q0 49 39 37 L43 -9Z" fill="#FFF4D3" stroke="#CFA977" strokeWidth="2"/>
  <path d="M-53 -11 Q-54 -43 -10 -48 Q-2 -64 12 -48 Q51 -42 54 -11 Q1 8 -53 -11Z" fill={color} stroke="#A28159" strokeWidth="2"/>
  <ellipse cx="-24" cy="-33" rx="12" ry="5" fill="#FFFFFF" opacity=".4"/>
  <path d="M-16 39 V13 A16 16 0 0 1 16 13 V39Z" fill={open?'#EEC76E':'#6E7651'}/>
  <circle cx="26" cy="10" r="7" fill="#BCE5DC" stroke="#9BBAB1" strokeWidth="2"/>
  <rect x="-43" y="44" width="86" height="23" rx="9" fill={C.cream}/><text y="60" textAnchor="middle" fill={C.ink} fontSize="16" fontWeight="800">{name.toUpperCase()}'S HOME</text>
 </g>;
}
export function Arrow({from,to,color=C.green,opacity=1}:{from:{x:number;y:number};to:{x:number;y:number};color?:string;opacity?:number}){
 const a=Math.atan2(to.y-from.y,to.x-from.x),dx=Math.cos(a),dy=Math.sin(a);return <g opacity={opacity}>
 <line x1={from.x+dx*25} y1={from.y+dy*25} x2={to.x-dx*23} y2={to.y-dy*23} stroke={color} strokeWidth="6" strokeLinecap="round" strokeDasharray="8 9"/>
 <path d="M-15 -11 L0 0 L-15 11" transform={`translate(${to.x-dx*12},${to.y-dy*12}) rotate(${a*180/Math.PI})`} stroke={color} fill="none" strokeWidth="6" strokeLinecap="round" strokeLinejoin="round"/>
 </g>;
}
export type Action={at:number;id:string};
export function animatedState(board:BoardData,actions:Action[],t:number){
 let state=initial(board),before=state,active:Action|undefined,progress=1;
 for(const act of actions){if(t<act.at)break;before=state;state=move(board,state,act.id);active=act;progress=ease((t-act.at)/.65);}
 return {state,before,active,progress};
}
export const GameBoard:React.FC<{board:BoardData;t:number;actions?:Action[];highlight?:string;ghost?:string;route?:{x:number;y:number}[];title?:string;left?:number;top?:number;width?:number;showResult?:boolean}>=({board,t,actions=[],highlight,ghost,route,title='GET EVERYONE HOME',left=850,top=116,width=950,showResult=true})=>{
 const {state,before,active,progress}=animatedState(board,actions,t);const n=board.size,pitch=640/n;
 const xy=(p:{x:number;y:number})=>({x:100+(p.x+.5)*pitch,y:78+(p.y+.5)*pitch});
 const ghostState=ghost?move(board,state,ghost):null;
 const r=pitch*.45;
 return <div style={{position:'absolute',left,top,width,height:width*780/840}}>
 <svg width="100%" height="100%" viewBox="0 0 840 780" style={{overflow:'visible',fontFamily:'Trebuchet MS, Arial, sans-serif'}}>
  <rect x="50" y="57" width="740" height="685" rx="40" fill="#94AF7B"/>
  <rect x="50" y="42" width="740" height="685" rx="40" fill="#CFE1B3" stroke="#B0C591" strokeWidth="3"/>
  <rect x="84" y="0" width="672" height="50" rx="25" fill={C.paper}/>
  <text x="118" y="33" fontSize="20" fontWeight="800" fill={C.ink}>{title}</text>
  <text x="714" y="33" fontSize="20" textAnchor="end" fontWeight="800" fill={C.green}>{state.saved.length} / {board.pets.length} HOME</text>
  {Array.from({length:n*n},(_,i)=>{const cell={x:i%n,y:Math.floor(i/n)},p=xy(cell);const pond=board.ponds.some(v=>same(v,cell)),rock=board.rocks.some(v=>same(v,cell));return <g key={i}>
   <rect x={p.x-pitch/2+4} y={p.y-pitch/2+11} width={pitch-8} height={pitch-12} rx="17" fill={pond?'#5DADAA':'#ACC28E'}/>
   <rect x={p.x-pitch/2+4} y={p.y-pitch/2+4} width={pitch-8} height={pitch-12} rx="17" fill={pond?'#94DAD2':(i+Math.floor(i/n))%2?'#E8ECCE':'#E1E8C5'}/>
   {pond?<><path d={`M${p.x-r*.7} ${p.y} Q${p.x-r*.35} ${p.y-12} ${p.x} ${p.y} T${p.x+r*.7} ${p.y}`} fill="none" stroke="#DDF7EA" strokeWidth="5"/><path d={`M${p.x-r*.45} ${p.y+20} Q${p.x} ${p.y+9} ${p.x+r*.5} ${p.y+20}`} fill="none" stroke="#DDF7EA" strokeWidth="4"/><text x={p.x} y={p.y+r*.85} textAnchor="middle" fontSize="17" fontWeight="700" fill="#326D70">POND</text></>:rock?<path d={`M${p.x-38} ${p.y+26} L${p.x-43} ${p.y-6} L${p.x-15} ${p.y-30} L${p.x+24} ${p.y-25} L${p.x+43} ${p.y+14} L${p.x+24} ${p.y+34}Z`} fill="#9CA79A" stroke="#7C897D" strokeWidth="3"/>:<path d={`M${p.x-35} ${p.y+42} l-3 -6 m3 6 l4 -6`} stroke="#B2C593" strokeWidth="2"/>}
  </g>;})}
  {route?.slice(1).map((p,i)=><Arrow key={i} from={xy(route[i])} to={xy(p)} opacity={.4}/>)}
  {board.pets.map(p=><House key={p.id} {...xy(p.home)} size={pitch*.78} color={p.color} name={p.id} open={state.saved.includes(p.id)}/>)}
  {board.buds.map(b=>{const p=xy(b),isUsed=state.used.includes(b.id),isActive=active?.id===b.id;const selected=highlight===b.id;return <g key={b.id}>
   {selected&&<rect x={p.x-pitch/2+6} y={p.y-pitch/2+6} width={pitch-12} height={pitch-16} rx="20" fill="#FFE197" opacity=".65" stroke="#D59942" strokeWidth="4"/>}
   <Flower {...p} size={pitch*.65} open={isUsed?(isActive?progress:1):0} label={b.id}/>
   {isActive&&t-active.at<.65&&<circle cx={p.x} cy={p.y-8} r={20+80*progress} fill="none" stroke="#FCEAB5" strokeWidth="9" opacity={1-progress}/>}
  </g>;})}
  {ghostState&&ghostState.pets.map((p,i)=>same(p,state.pets[i])?null:<Arrow key={p.id} from={xy(state.pets[i])} to={xy(p)} color={board.ponds.some(v=>same(v,p))?C.red:C.green} opacity={.85}/>)}
  {state.pets.map((pet,i)=>{
   const a=xy(before.pets[i]),b=xy(pet),moved=!same(before.pets[i],pet);const blocked=state.outcome==='failed'&&state.reason==='The landing square is blocked.';const travel=blocked?Math.sin(progress*Math.PI)*.55:progress;const x=a.x+(b.x-a.x)*travel,y=a.y+(b.y-a.y)*travel-(moved?Math.sin(progress*Math.PI)*45:0);
   const saved=state.saved.includes(pet.id),failed=state.outcome==='failed';
   return <g key={pet.id} opacity={saved&&progress===1?.96:1}><Pip x={x} y={y-10} size={pitch*.69} color={pet.color} happy={saved} worried={failed} blink={Math.floor(t*30)%117>112}/>
   {board.pets.length>1&&!saved&&!board.ponds.some(v=>same(v,pet))&&<text x={x} y={y+pitch*.36} textAnchor="middle" fontSize="17" fontWeight="800" fill={C.ink}>{pet.id.toUpperCase()}</text>}
   </g>;
  })}
  {highlight&&(()=>{const b=board.buds.find(v=>v.id===highlight);if(!b)return null;const p=xy(b);return <g transform={`translate(${p.x+43},${p.y+20}) rotate(-15)`}><path d="M0 0 L0 43 L11 33 L21 54 L32 48 L21 27 L37 27Z" fill="#FFFFFF" stroke={C.ink} strokeWidth="3" strokeLinejoin="round"/></g>})()}
  {showResult&&state.outcome==='won'&&progress>.7&&<g><rect x="231" y="696" width="378" height="63" rx="30" fill={C.green}/><text x="420" y="737" textAnchor="middle" fontSize="26" fontWeight="800" fill="#FFF">EVERYONE IS HOME!</text></g>}
  {showResult&&state.outcome==='failed'&&progress>.7&&<g><rect x="135" y="696" width="570" height="63" rx="28" fill="#FFF1E5" stroke={C.red} strokeWidth="3"/><text x="420" y="736" textAnchor="middle" fontSize="22" fontWeight="800" fill={C.red}>{state.reason}</text></g>}
 </svg></div>;
};
export const Stage:React.FC<{chapter:string;title:React.ReactNode;body?:string;tag?:string;children:React.ReactNode;tone?:'normal'|'fail'}>=({chapter,title,body,tag,children,tone='normal'})=>{
 const frame=useCurrentFrame(),{fps}=useVideoConfig();
 return <div style={{position:'absolute',inset:0,overflow:'hidden',background:C.cream,color:C.ink,fontFamily:'Trebuchet MS, Arial, sans-serif'}}>
  <svg width="1920" height="1080" style={{position:'absolute',inset:0}}><ellipse cx="1770" cy="-30" rx="590" ry="300" fill="#E9EBCF"/><ellipse cx="-150" cy="1000" rx="530" ry="300" fill="#FBE9CE"/><path d="M0 916 Q450 870 890 931 T1920 900 V1080 H0Z" fill="#F1EFD9"/>
  {Array.from({length:12},(_,i)=><g key={i} opacity=".24" transform={`translate(${70+i*170},${1020+(i%2)*16})`}><path d="M0 8 L-6 -8 M0 8 L7 -4" stroke="#879D72" strokeWidth="3"/></g>)}</svg>
  <div style={{position:'absolute',left:94,top:49,display:'flex',alignItems:'center',gap:13,fontSize:26,fontWeight:900,letterSpacing:1}}><span style={{display:'inline-block',width:12,height:12,borderRadius:'50%',background:C.pink}}/>BLOOM BOUNCE</div>
  <div style={{position:'absolute',right:96,top:56,fontSize:17,letterSpacing:2,color:C.muted}}>GAMEPLAY CONCEPT · ILLUSTRATED WALKTHROUGH</div>
  <div style={{position:'absolute',left:100,top:183,width:660,transform:`translateY(${interpolate(frame,[0,.4*fps],[8,0],{extrapolateRight:'clamp'})}px)`}}>
   <div style={{fontSize:20,fontWeight:800,letterSpacing:2.5,color:C.green,marginBottom:26}}>{chapter}</div>
   <div style={{fontSize:76,lineHeight:1.06,fontWeight:900,letterSpacing:-3,color:tone==='fail'?C.red:C.ink}}>{title}</div>
   {body&&<div style={{fontSize:30,lineHeight:1.4,color:C.muted,marginTop:30,maxWidth:605}}>{body}</div>}
   {tag&&<div style={{display:'inline-block',background:tone==='fail'?'#FCE0D5':C.lime,color:C.ink,borderRadius:15,padding:'15px 22px',fontSize:22,fontWeight:800,marginTop:30}}>{tag}</div>}
  </div>
  {children}
 </div>;
};
export function Steps({items,active=0,top=620}:{items:string[];active?:number;top?:number}){
 return <div style={{position:'absolute',left:104,top,width:635,display:'flex',flexDirection:'column',gap:15}}>{items.map((text,i)=><div key={text} style={{display:'flex',alignItems:'center',gap:17,opacity:i>active?.43:1,fontSize:27,fontWeight:700}}><span style={{width:41,height:41,flexShrink:0,display:'flex',alignItems:'center',justifyContent:'center',borderRadius:'50%',background:i===active?C.green:'#E5E8D2',color:i===active?'#FFF':C.ink}}>{i+1}</span><span>{text}</span></div>)}</div>;
}
export function Pills({items,top=807}:{items:string[];top?:number}){return <div style={{position:'absolute',left:102,top,display:'flex',gap:15}}>{items.map(t=><div key={t} style={{background:'#FFF',border:'2px solid #DDE2CC',padding:'15px 22px',borderRadius:18,fontSize:24,fontWeight:800}}>{t}</div>)}</div>;}

import React from 'react';
import {Stage,Pip,Flower,House,Steps,useTime,C,ease} from './art';
export const Rewards=()=>{const t=useTime(),garden=t>=14;return <Stage chapter="07 / THE PERMANENT REWARD" title={garden?<>Your puzzles.<br/>Your little world.</>:<>You saved Pip.<br/>Keep the memory.</>} body={garden?'Display earned charms in a living miniature garden. Finish a set to unlock a new setting.':'Every new board adds one garden charm to your collection. Earn it through solving.'} tag={garden?'COLLECT · DECORATE · SHARE':'EARNED ONCE · YOURS TO KEEP'}>
 <svg style={{position:'absolute',left:860,top:143,width:890,height:773}} viewBox="0 0 900 780">
  <ellipse cx="450" cy="701" rx="300" ry="31" fill="#315B3A" opacity=".12"/>
  <path d="M201 123 Q165 228 152 437 Q138 644 248 670 Q445 728 651 670 Q767 633 747 437 Q731 222 698 123Z" fill="#F8FFF5" opacity=".85" stroke="#AEC6B7" strokeWidth="8"/>
  <ellipse cx="450" cy="125" rx="249" ry="54" fill="#D9E5D4" stroke="#AAC1AF" strokeWidth="6"/>
  <ellipse cx="450" cy="123" rx="219" ry="34" fill="#F9FFF0"/>
  <path d="M165 530 Q450 453 739 530 L732 627 Q450 731 169 627Z" fill="#B4CD93"/>
  <ellipse cx="450" cy="531" rx="286" ry="70" fill="#DFE8B8"/>
  <House x={574} y={416} size={180} name="Pip"/>
  <Flower x={315} y={490} size={160} open={1}/>
  <Pip x={447} y={532-Math.sin(t*2)*3} size={170} happy/>
  {garden&&<><Flower x={609} y={560} size={90} open={1}/><Flower x={247} y={558} size={74} open={1}/><path d="M364 590 Q469 641 606 598" fill="none" stroke="#EECBAD" strokeWidth="20" strokeLinecap="round"/></>}
  <path d="M218 233 Q192 333 199 406" fill="none" stroke="#FFFFFF" strokeWidth="18" strokeLinecap="round" opacity=".9"/>
  <g transform={`translate(450,${garden?735:302+(1-ease((t-2)/1))*20})`}>
   <rect x="-196" y="-51" width="392" height="99" rx="26" fill={garden?C.green:'#FFF4D8'} stroke={garden?C.green:'#D4B77B'} strokeWidth="3"/>
   <text y="-9" textAnchor="middle" fontSize="19" fontWeight="800" letterSpacing="2" fill={garden?'#FFFFFF':C.green}>{garden?'GARDEN SET / 1 OF 6':'NEW CHARM COLLECTED'}</text>
   <text y="24" textAnchor="middle" fontSize="30" fontWeight="800" fill={garden?'#FFFFFF':C.ink}>{garden?'Pip’s first garden':'The first bloom'}</text>
  </g>
 </svg>
 <Steps items={garden?['Complete boards to earn charms.','Finish sets to unlock settings.','Keep and share your garden.']:['Retries never remove earned charms.','Replays do not duplicate rewards.','No random reward purchase needed.']} active={Math.min(2,Math.floor(t/6))} top={671}/>
 </Stage>;};

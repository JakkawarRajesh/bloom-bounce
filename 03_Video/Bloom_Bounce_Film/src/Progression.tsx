import React from 'react';
import {Stage,Pip,Flower,House,GameBoard,Steps,useTime,C} from './art';
import {DUO} from './rules';
export const Progression=()=>{const t=useTime(),daily=t>=13;return <Stage chapter="08 / MORE PUZZLES, SAME SIMPLE MOVE" title={daily?<>A daily garden.<br/>A shared challenge.</>:<>Easy to start.<br/>More to plan.</>} body={daily?'Friends get the same board. Compare solutions and share the garden you have earned.':'More creatures, obstacles and shared buds create new routes to work out.'} tag={daily?'NO COUNTDOWN · NO PAID LIVES':'THE TAP NEVER CHANGES'}>
 {daily?<GameBoard board={DUO} t={t} title="DAILY GARDEN · THE SAME BOARD FOR FRIENDS"/>:<svg style={{position:'absolute',left:882,top:182,width:865,height:725}} viewBox="0 0 865 725">
 {[0,1,2].map((k)=><g key={k} transform={`translate(${k%2?125:0},${k*224})`}>
  <rect x="18" y="20" width="690" height="182" rx="32" fill={k===Math.min(2,Math.floor(t/4))?'#E5EEC8':'#FFF'} stroke="#D2DEBA" strokeWidth="3"/>
  <text x="46" y="59" fill={C.green} fontSize="18" fontWeight="800">{['LEARN THE PUSH','PLAN FOR TWO','PROTECT THE WHOLE GROUP'][k]}</text>
  {Array.from({length:k+1},(_,j)=><Pip key={j} x={94+j*84} y={135} size={72} color={j%2?'#74D2BA':'#FFC45B'}/>)}
  <Flower x={407} y={131} size={83} open={1}/><House x={577} y={122} size={104}/>
 </g>)}
 </svg>}
 <Steps items={daily?['A new puzzle to discuss together.','A replay worth sharing.','A collection that keeps growing.']:['Start with one creature.','Share buds between two creatures.','Plan routes around ponds and stones.']} active={2} top={665}/>
 </Stage>;};

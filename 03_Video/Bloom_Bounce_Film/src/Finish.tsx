import React from 'react';
import {Stage,Pip,Flower,House,Steps,useTime,C} from './art';
export const Finish=()=>{const t=useTime(),recap=t>=12;return <Stage chapter={recap?'09 / THE COMPLETE LOOP':'09 / PROPOSED FAIR-PLAY MODEL'} title={recap?<>Think. Tap.<br/>Bounce. Collect.</>:<>Make it fun.<br/>Keep retrying free.</>} body={recap?'Bring every creature home, then keep a little piece of the garden.':'Optional decorations and rewarded hints can support the game. Basic undo and retry stay free.'} tag={recap?'BLOOM BOUNCE':'OPTIONAL EXTRAS · NO FORCED PURCHASE'}>
 <svg style={{position:'absolute',left:875,top:190,width:865,height:706}} viewBox="0 0 865 706">
  <ellipse cx="429" cy="552" rx="348" ry="53" fill="#B7CE94"/><ellipse cx="429" cy="534" rx="348" ry="53" fill="#E1E8BC"/>
  <House x={625} y={346} size={215} open/>
  <Flower x={247} y={444} size={173} open={1}/>
  <Pip x={413} y={486-Math.abs(Math.sin(t*1.5))*9} size={237} happy/>
  <Flower x={652} y={527} size={94} open={1}/><Flower x={158} y={516} size={75} open={1}/>
  <rect x="93" y="47" width="675" height="92" rx="30" fill="#FFFFFF" stroke="#D2DEBA" strokeWidth="3"/>
  <text x="430" y="102" fill={C.ink} textAnchor="middle" fontSize="31" fontWeight="800">{recap?'A simple move. A thoughtful little puzzle.':'FREE UNDO  +  FREE RETRY'}</text>
  <text x="430" y="650" textAnchor="middle" fill={C.green} fontSize="23" fontWeight="800">{recap?'GET EVERYONE HOME. GROW YOUR COLLECTION.':'DECORATION PACKS · OPTIONAL REWARDED HINTS'}</text>
 </svg>
 <Steps items={recap?['Read the board. Choose the order.','Tap and see the consequence.','Finish, collect, and play again.']:['The full puzzle comes first.','Cosmetics are optional.','A hint can explain the next move.']} active={2} top={668}/>
 </Stage>;};

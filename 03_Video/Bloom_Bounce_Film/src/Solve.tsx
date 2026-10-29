import React from 'react';
import {Stage,GameBoard,Steps,useTime} from './art';
import {LEVEL} from './rules';
export const Solve=()=>{const t=useTime(),step=t<10?0:t<22?1:t<34?2:3;return <Stage chapter="04 / A COMPLETE LEVEL" title={step===0?<>Look at<br/>the route.</>:step===1?<>A sends<br/>Pip right.</>:step===2?<>B sends<br/>Pip up.</>:<>C sends<br/>Pip home.</>} body={step===0?'The pond is directly above Pip. Start by moving to the right.':step===1?'A is used. Pip can stand on C because C has not bloomed yet.':step===2?'Keep C unopened until Pip is above it. Then it can provide the last push.':'The goal is reached. The planned order is A, then B, then C.'} tag={step===3?'LEVEL COMPLETE · CHARM EARNED':'GARDEN 01 · NO TIMER'}>
 <GameBoard board={LEVEL} t={t} actions={[{at:10,id:'A'},{at:22,id:'B'},{at:34,id:'C'}]} highlight={t<11?'A':t>=20&&t<23?'B':t>=32&&t<35?'C':undefined} title="GET PIP HOME" route={t<8?[{x:2,y:2},{x:3,y:2},{x:3,y:1},{x:3,y:0}]:undefined}/>
 <Steps items={['A: move right, past the pond.','B: move up, alongside the pond.','C: move up, through the door.']} active={Math.max(0,step-1)} top={664}/>
 </Stage>;};

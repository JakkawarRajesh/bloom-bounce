import React from 'react';
import {Stage,GameBoard,Steps,Pills,useTime} from './art';
import {LEVEL} from './rules';
export const Rules=()=>{const t=useTime(),p=t<10?0:t<16?1:2;return <Stage chapter="03 / THE RULES" title={p===0?<>One bloom.<br/>Then a barrier.</>:p===1?<>A bud can be<br/>a stepping stone.</>:<>Too far away?<br/>A wasted bloom.</>} body={p===0?'A used flower cannot push again. Its square now blocks a landing.':p===1?'Pip may stand on an unopened bud. Move Pip off it before tapping it.':'Tapping a distant bud still uses it up, even when no creature moves.'} tag={p===0?'AVOID FLOWERS, STONES & CREATURES':p===1?'OCCUPIED BUD = CANNOT TAP':'PLAN FIRST. THERE IS NO TIMER.'}>
 <GameBoard key={p} board={p===0?{...LEVEL,grown:['A']}:LEVEL} t={t} actions={p===0?[{at:6,id:'C'}]:p===1?[{at:-2,id:'A'}]:[{at:18,id:'B'}]} highlight={p===0&&t<7?'C':p===1?'C':p===2&&t<19?'B':undefined} title={p===0?'DEMONSTRATION: A HAS ALREADY BLOOMED':p===1?'PIP IS STANDING ON BUD C':'B IS TOO FAR FROM PIP'}/>
 <Steps items={p===0?['Only unopened buds can bloom.','No chain-pushing through obstacles.','A blocked landing needs a retry.']:p===1?['Unopened buds are safe to stand on.','Occupied buds cannot be activated.','A creature in its home is safe.']:['No diagonal pushes.','Every tap spends that bud.','Take as long as you need.']} active={2} top={668}/>
 </Stage>;};

import React from 'react';
import {Stage,GameBoard,Steps,useTime} from './art';
import {DUO} from './rules';
export const Duo=()=>{const t=useTime(),bad=t>=7&&t<13,step=t<13?0:t<26?1:t<36?2:3;return <Stage chapter="06 / WHY LATER LEVELS NEED THINKING" title={step===0?<>One bud.<br/>Both move.</>:step===1?<>Move Nori<br/>first.</>:step===2?<>Line them up<br/>safely.</>:<>One bloom.<br/>Two homes.</>} body={step===0?'A pushes every creature beside it. Pip goes home, but Nori lands in the pond.':step===1?'Reset the board. B pushes Nori upward while Pip stays in place.':step===2?'C pushes Nori left, into position directly above A.':'A now pushes Pip left and Nori up, into their own homes at the same time.'} tag={step===0?'HELPING ONE IS NOT ENOUGH':step===3?'EVERYONE HOME · LEVEL COMPLETE':'SAFE ORDER: B → C → A'} tone={bad?'fail':'normal'}>
 <GameBoard key={t<13?'wrong':'right'} board={DUO} t={t} actions={t<13?[{at:7,id:'A'}]:[{at:15,id:'B'},{at:26,id:'C'},{at:36,id:'A'}]} ghost={t<7?'A':undefined} highlight={t<8?'A':t>=13&&t<16?'B':t>=24&&t<27?'C':t>=34&&t<37?'A':undefined} title={t<13?'LOOK AT BOTH LANDING SQUARES':'RETRY: BRING BOTH CREATURES HOME'}/>
 <Steps items={['B: move Nori away from the pond.','C: position Nori above A.','A: send both creatures home.']} active={Math.max(0,step-1)} top={656}/>
 </Stage>;};

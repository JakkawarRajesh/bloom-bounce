import React from 'react';
import {Stage,GameBoard,Steps,Pills,useTime,C} from './art';
import {LEVEL} from './rules';
export const Mistakes=()=>{const t=useTime(),p=t<11.5?0:t<24?1:2;return <Stage chapter="05 / FAILURE IS EASY TO UNDERSTAND" title={p===0?<>Wrong direction.<br/>Splash.</>:p===1?<>Wrong moment.<br/>Bud wasted.</>:<>Undo.<br/>Or try again.</>} body={p===0?'D sits below Pip. It pushes upward, directly into the pond.':p===1?'B blooms while Pip is too far away. Later, its upward push is missing.':'Undo restores the last board state. Retry gives you the same puzzle from the start.'} tag={p===2?'FREE RETRIES · NO LOST COLLECTIBLES':'THE GAME EXPLAINS WHAT WENT WRONG'} tone={p<2?'fail':'normal'}>
 <GameBoard key={p} board={LEVEL} t={t} actions={p===0?[{at:5,id:'D'}]:p===1?[{at:17,id:'B'}]:[]} highlight={p===0&&t<6?'D':p===1&&t<18?'B':undefined} title={p===0?'REPLAY: TRYING D FIRST':p===1?'UNDO: NOW TRYING B FIRST':'RETRY: THE ORIGINAL BOARD'}/>
 <Pills items={['↶  UNDO · FREE','↻  RETRY · FREE']} top={685}/>
 {p===1&&t>17.7&&<div style={{position:'absolute',left:104,top:804,fontSize:25,color:C.red,fontWeight:800}}>Pip did not move. B is already used.</div>}
 {p===2&&<Steps items={['No lives to buy.','No countdown pressure.']} active={1} top={785}/>}
 </Stage>;};

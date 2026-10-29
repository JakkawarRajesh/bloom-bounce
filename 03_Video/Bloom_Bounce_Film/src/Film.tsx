import React from 'react';
import {Sequence,useCurrentFrame,useVideoConfig,staticFile} from 'remotion';
import {Audio} from '@remotion/media';
import {Goal} from './Goal';import {Controls} from './Controls';import {Rules} from './RulesScene';import {Solve} from './Solve';import {Mistakes} from './Mistakes';import {Duo} from './Duo';import {Rewards} from './Rewards';import {Progression} from './Progression';import {Finish} from './Finish';
import captions from './captions.json';
export const Film=()=>{const frame=useCurrentFrame(),{fps,durationInFrames}=useVideoConfig(),t=frame/fps,cue=captions.find(c=>t>=c.start&&t<c.end);const words=cue?.text.split(' ')||[],groups=Math.ceil(words.length/11),group=cue?Math.min(groups-1,Math.floor((t-cue.start)/(cue.end-cue.start)*groups)):0;return <div style={{position:'absolute',inset:0,background:'#FFF8E9'}}>
 <Sequence name="01 The goal" from={0} durationInFrames={14*fps} premountFor={fps}><Goal/></Sequence>
 <Sequence name="02 One tap one push" from={14*fps} durationInFrames={22*fps} premountFor={fps}><Controls/></Sequence>
 <Sequence name="03 All the rules" from={36*fps} durationInFrames={22*fps} premountFor={fps}><Rules/></Sequence>
 <Sequence name="04 Complete beginner solution" from={58*fps} durationInFrames={42*fps} premountFor={fps}><Solve/></Sequence>
 <Sequence name="05 Failure undo and retry" from={100*fps} durationInFrames={30*fps} premountFor={fps}><Mistakes/></Sequence>
 <Sequence name="06 Two-creature reasoning" from={130*fps} durationInFrames={42*fps} premountFor={fps}><Duo/></Sequence>
 <Sequence name="07 Permanent collection" from={172*fps} durationInFrames={28*fps} premountFor={fps}><Rewards/></Sequence>
 <Sequence name="08 Levels and daily gardens" from={200*fps} durationInFrames={24*fps} premountFor={fps}><Progression/></Sequence>
 <Sequence name="09 Fair play and recap" from={224*fps} durationInFrames={22*fps} premountFor={fps}><Finish/></Sequence>
 <Audio src={staticFile('audio/mix.wav')} premountFor={fps}/>
 {cue&&<div style={{position:'absolute',bottom:39,left:110,right:110,display:'flex',justifyContent:'center',fontFamily:'Arial, sans-serif'}}><div style={{fontSize:29,lineHeight:1.25,color:'#FFF',background:'#263D37',padding:'12px 24px',borderRadius:12,maxWidth:1640,textAlign:'center'}}>{words.slice(group*11,(group+1)*11).join(' ')}</div></div>}
 <div style={{position:'absolute',bottom:0,left:0,right:0,height:6,background:'#DDE5CA'}}><div style={{width:`${100*frame/durationInFrames}%`,height:6,background:'#477C55'}}/></div>
 </div>;};

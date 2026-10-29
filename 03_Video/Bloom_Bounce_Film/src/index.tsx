import React from 'react';
import {registerRoot,Composition,Folder} from 'remotion';
import {Film} from './Film';import {Goal} from './Goal';import {Controls} from './Controls';import {Rules} from './RulesScene';import {Solve} from './Solve';import {Mistakes} from './Mistakes';import {Duo} from './Duo';import {Rewards} from './Rewards';import {Progression} from './Progression';import {Finish} from './Finish';
const Root=()=> <>
 <Composition id="BloomBounce" component={Film} width={1920} height={1080} fps={30} durationInFrames={7380}/>
 <Folder name="Chapters">
  <Composition id="TheGoal" component={Goal} width={1920} height={1080} fps={30} durationInFrames={420}/>
  <Composition id="Controls" component={Controls} width={1920} height={1080} fps={30} durationInFrames={660}/>
  <Composition id="Rules" component={Rules} width={1920} height={1080} fps={30} durationInFrames={660}/>
  <Composition id="BeginnerSolution" component={Solve} width={1920} height={1080} fps={30} durationInFrames={1260}/>
  <Composition id="FailureAndRetry" component={Mistakes} width={1920} height={1080} fps={30} durationInFrames={900}/>
  <Composition id="TwoCreatureReasoning" component={Duo} width={1920} height={1080} fps={30} durationInFrames={1260}/>
  <Composition id="PermanentCollection" component={Rewards} width={1920} height={1080} fps={30} durationInFrames={840}/>
  <Composition id="Progression" component={Progression} width={1920} height={1080} fps={30} durationInFrames={720}/>
  <Composition id="FairPlayAndRecap" component={Finish} width={1920} height={1080} fps={30} durationInFrames={660}/>
 </Folder>
</>;
registerRoot(Root);

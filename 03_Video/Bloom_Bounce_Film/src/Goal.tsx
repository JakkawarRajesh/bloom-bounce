import React from 'react';
import {Stage,GameBoard,Steps,useTime} from './art';
import {LEVEL} from './rules';
export const Goal=()=>{const t=useTime();return <Stage chapter="01 / THE GOAL" title={<>Bring Pip<br/>home.</>} body="Open flowers in the right order to guide a tiny creature to its door." tag="THINK → TAP → BOUNCE → COLLECT"><GameBoard board={LEVEL} t={t} title="PIP NEEDS YOUR HELP" route={t>7?[{x:2,y:2},{x:3,y:2},{x:3,y:1},{x:3,y:0}]:undefined}/><Steps items={['Pip is the little yellow creature.','The door is your destination.','The pond is not a safe landing.']} active={Math.min(2,Math.floor(t/4))} top={655}/></Stage>;};

const SessionRules=typeof BloomRules!=='undefined'?BloomRules:require('./rules.js');
const BloomSession = (()=>{
  const version='bb-validation-v6';
  function fresh(b,earned=[]) {return {version,level:b.id,moves:[],earned:[...new Set(earned)],hint:0,rulesOpen:false};}
  function restore(b,value,knownIds){
    if(!value||value.version!==version||value.level!==b.id||!Array.isArray(value.moves)||value.moves.length>b.buds.length||!Array.isArray(value.earned))return null;
    const state=SessionRules.replay(b,value.moves);if(!state)return null;
    const earned=[...new Set(value.earned.filter(id=>knownIds.includes(id)))];
    if(state.outcome==='won'&&!earned.includes(b.id))earned.push(b.id);
    return {version,level:b.id,moves:[...value.moves],earned,hint:Number.isInteger(value.hint)?Math.max(0,Math.min(3,value.hint)):0,rulesOpen:value.rulesOpen===true};
  }
  function play(b,session,id){
    const before=SessionRules.replay(b,session.moves),next=SessionRules.step(b,before,id);
    if(before===next)return session;
    return {...session,moves:[...session.moves,id],hint:0,earned:next.outcome==='won'?[...new Set([...session.earned,b.id])]:[...session.earned]};
  }
  function undo(session){return {...session,moves:session.moves.slice(0,-1),hint:0};}
  function retry(b,session){return {...fresh(b,session.earned),rulesOpen:session.rulesOpen};}
  return {version,fresh,restore,play,undo,retry};
})();
if(typeof module!=='undefined')module.exports=BloomSession;

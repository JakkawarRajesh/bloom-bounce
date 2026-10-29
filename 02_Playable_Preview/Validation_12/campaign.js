const CampaignSession=typeof BloomSession!=='undefined'?BloomSession:require('./session.js');
const BloomCampaign=(()=>{
  const version='bb-campaign-v4';
  function fresh(levels,start=1){return {version,active:levels.find(b=>b.number===start)?.id||levels[0].id,earned:[],progress:{},updated:[]};}
  function read(campaign,b){const p=campaign.progress[b.id];return {...CampaignSession.fresh(b,campaign.earned),...p,earned:[...campaign.earned]};}
  function capture(campaign,session){return {...campaign,updated:campaign.updated.filter(id=>id!==session.level||!session.moves.length),earned:[...new Set([...campaign.earned,...session.earned])],progress:{...campaign.progress,[session.level]:{moves:[...session.moves],hint:session.hint,rulesOpen:session.rulesOpen}}};}
  function select(campaign,id,levels){return levels.some(b=>b.id===id)?{...campaign,active:id}:campaign;}
  function restore(value,levels){
    if(!value||typeof value!=='object')return null;
    const ids=levels.map(b=>b.id);
    if([CampaignSession.version,'bb-validation-v3','bb-validation-v4','bb-validation-v5'].includes(value.version)){
      const b=levels.find(b=>b.id===value.level);
      if(b?.revision===4&&value.version!==CampaignSession.version)return {...fresh(levels,b.number),earned:[...new Set((Array.isArray(value.earned)?value.earned:[]).filter(id=>ids.includes(id)))],updated:[b.id]};
      const s=b&&CampaignSession.restore(b,{...value,version:CampaignSession.version},ids);
      return s?{...capture(fresh(levels,b.number),s),active:b.id}:null;
    }
    if(![version,'bb-campaign-v1','bb-campaign-v2','bb-campaign-v3'].includes(value.version)||!ids.includes(value.active)||!Array.isArray(value.earned)||!value.progress||typeof value.progress!=='object'||Array.isArray(value.progress))return null;
    const legacy=value.version!==version;
    let result={...fresh(levels),active:value.active,earned:[...new Set(value.earned.filter(id=>ids.includes(id)))],updated:legacy?levels.filter(b=>b.revision===4).map(b=>b.id):[...new Set((Array.isArray(value.updated)?value.updated:[]).filter(id=>ids.includes(id)))]};
    for(const b of levels){
      const p=value.progress[b.id];if(!p)continue;
      if(legacy&&b.revision===4)continue;
      const s=CampaignSession.restore(b,{version:CampaignSession.version,level:b.id,moves:p.moves,hint:p.hint,rulesOpen:p.rulesOpen,earned:result.earned},ids);
      if(s)result=capture(result,s);
    }
    return result;
  }
  return {version,fresh,read,capture,select,restore};
})();
if(typeof module!=='undefined')module.exports=BloomCampaign;

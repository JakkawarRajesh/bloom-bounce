(()=>{
  const root=document.getElementById('bloom-validation');
  const el=k=>root.querySelector('[data-ui="'+k+'"]');
  const levels=BLOOM_LEVELS,own=new Set();
  let campaign=BloomCampaign.fresh(levels,BLOOM_START);
  let b,session,state,message,busy=false,timers=[],animations=[],turn=0,hintId=null,nodes,solver,earnedBefore=false,shownWatered=[];
  const reduced=window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  const flower=()=>'<span class="bloom-wave" aria-hidden="true"></span><span class="flower"><span class="stem"></span><span class="leaf"></span><span class="leaf leaf-right"></span><span class="petals">'+Array.from({length:6},(_,i)=>'<span class="petal" style="--p:'+i+'"></span>').join('')+'<span class="center"></span></span><span class="calyx"></span></span>';
  const make=(tag,cls)=>{const e=document.createElement(tag);e.className=cls;return e;};
  const same=BloomRules.same;
  const place=(node,p)=>{node.style.left=(Math.max(0,Math.min(b.size-1,p.x))+.5)*100/b.size+'%';node.style.top=(Math.max(0,Math.min(b.size-1,p.y))+.48)*100/b.size+'%';};
  for(const level of levels){const option=document.createElement('option');option.value=level.id;option.textContent=level.number+' · '+level.name;el('level-select').append(option);}
  function cancelTurn(){turn++;timers.forEach(clearTimeout);timers=[];animations.forEach(a=>a.cancel());animations=[];busy=false;root.dataset.phase='ready';root.querySelectorAll('.blooming,.arriving,.flowing,.rippling,.watered').forEach(n=>n.classList.remove('blooming','arriving','flowing','rippling','watered'));root.querySelectorAll('.water-drop').forEach(n=>n.remove());}
  function animate(node,frames,options){if(!reduced)animations.push(node.animate(frames,options));}
  function mount(){
  cancelTurn();hintId=null;root.classList.add('instant');
  b=levels.find(level=>level.id===campaign.active);session=BloomCampaign.read(campaign,b);state=BloomRules.replay(b,session.moves);solver=BloomRules.solver(b);
  message=session.moves.length?(state.outcome==='playing'?'Your garden is ready to continue.':outcomeMessage()):b.intro;
  if(campaign.updated.includes(b.id)&&!session.moves.length)message='Updated garden · '+b.intro+' Your charms are kept.';
  nodes={pets:new Map(),buds:new Map(),cells:[],homes:new Map()};
  for(const key of ['board','legend','rules'])el(key).replaceChildren();
  el('level-select').value=b.id;
  el('name').textContent=b.name;el('level').textContent='Level '+b.number+' of 12';el('reward-name').textContent=b.charm;el('charm').innerHTML=flower();
  el('board').setAttribute('aria-label',b.name+'. '+b.size+' by '+b.size+'. '+b.pets.map(p=>p.id+' starts row '+(p.y+1)+', column '+(p.x+1)+'. Matching home row '+(p.home.y+1)+', column '+(p.home.x+1)+'.').join(' '));
  for(let y=0;y<b.size;y++)for(let x=0;x<b.size;x++){
    const p={x,y},c=make('div','cell');c.style.cssText='left:calc('+x*100/b.size+'% + 2px);top:calc('+y*100/b.size+'% + 2px);width:calc('+100/b.size+'% - 4px);height:calc('+100/b.size+'% - 4px)';
    let kind='Ground';
    const pond=b.ponds.find(v=>same(v,p));if(pond){c.classList.add('pond');c.innerHTML='<img class="terrain-art" src="'+BLOOM_ART.pond+'" alt="" draggable="false">'+(pond.waters?'<span class="pond-label">Water '+pond.waters+'</span>':'');kind='Pond'+(pond.waters?': a ripple waters bud '+pond.waters:'');}
    if(b.rocks.some(v=>same(v,p))){c.classList.add('stone');c.innerHTML='<img class="terrain-art" src="'+BLOOM_ART.rock+'" alt="" draggable="false">';kind='Rock: stops pushes';}
    const current=b.currents.find(v=>same(v,p));if(current){c.classList.add('current');const a=make('span','arrow');a.textContent={up:'↑',right:'→',down:'↓',left:'←'}[current.dir];c.append(a);kind='Current: '+current.dir;}
    if(b.lilies.some(v=>same(v,p))){c.classList.add('lily');const leaf=make('img','lily-art');leaf.src=BLOOM_ART.lily;leaf.alt='';leaf.draggable=false;c.append(leaf);kind+='; lily: safe landing makes a ripple; sinks after departure';}
    const pet=b.pets.find(v=>same(v.home,p));if(pet){const h=make('div','home '+pet.id.toLowerCase());h.innerHTML='<img class="home-art" src="'+BLOOM_ART[pet.id.toLowerCase()+'-home']+'" alt="" draggable="false"><span class="home-label">'+pet.id+' home</span><span class="home-saved" hidden aria-hidden="true">✓</span>';c.append(h);nodes.homes.set(pet.id,h);kind=pet.id+' home';}
    c.setAttribute('aria-label',kind+', row '+(y+1)+', column '+(x+1));el('board').append(c);nodes.cells.push({node:c,x,y});
  }
  for(const bud of b.buds){const button=make('button','bud cursor-interaction');button.type='button';button.style.cssText='left:'+bud.x*100/b.size+'%;top:'+bud.y*100/b.size+'%;width:'+100/b.size+'%;height:'+100/b.size+'%';button.innerHTML=flower()+'<span class="bud-label">'+bud.id+'</span>'+(bud.thirsty?'<span class="bud-state">Thirsty</span>':'');button.dataset.bud=bud.id;button.addEventListener('click',()=>play(bud.id));el('board').append(button);nodes.buds.set(bud.id,button);}
  for(const p of b.pets){const n=make('div','pet '+p.id.toLowerCase());n.style.width=88/b.size+'%';n.innerHTML='<img class="pet-art" src="'+BLOOM_ART[p.id.toLowerCase()]+'" alt="" draggable="false"><span class="pet-name">'+p.id+'</span>';n.setAttribute('aria-hidden','true');place(n,p);el('board').append(n);nodes.pets.set(p.id,n);}
  const legend=[];
  if(b.rocks.length)legend.push('Rock · stops a push');
  if(b.ponds.length)legend.push('Pond · ripple waters its marked bud');
  if(b.lilies.length)legend.push('Lily · sinks after leaving');
  if(b.currents.length)legend.push('Arrow · one step each bloom');
  for(const label of legend){const s=make('span','');s.textContent=label;el('legend').append(s);}
  const rules=['Tap an unused, unoccupied bud beside a creature. Every adjacent creature moves one square away.','The bud opens once and blocks future landings. You can stand on an unopened bud.','Each home accepts only its matching friend. Trying to enter another home fails the turn, even after its owner has arrived.','Distant taps do nothing. Pip and Nori follow the same movement rules.'];
  if(b.rocks.length)rules.push('A rock stops that creature in place; the bud is still spent. Other creatures can move.');
  if(b.ponds.length)rules.push('Thirsty buds cannot bloom until watered. Bloom directly beside a pond to send a ripple to its marked bud. The pond label names that bud. Open water is unsafe to land in.');
  if(b.lilies.length)rules.push('Landing on a lily also makes a watering ripple. A lily is safe until its occupant leaves; then it sinks. Waiting does not sink it, and the pond can still water flowers after the lily sinks.');
  if(b.currents.length)rules.push('After the pushes, every creature still on a current moves one arrow step. A second arrow waits for the next bloom.');
  rules.push('Edges, open flowers and creature collisions fail the turn. Undo and retry are free.','Check route gives optional help if you are unsure whether a solution remains.');
  const ul=document.createElement('ul');for(const rule of rules){const li=document.createElement('li');li.textContent=rule;ul.append(li);}el('rules').append(ul);
  paint();controls();root.getBoundingClientRect();root.classList.remove('instant');
  }
  function paint(frame=state,shownSaved=frame.saved){
    for(const p of frame.pets){const node=nodes.pets.get(p.id);const bad=frame.bad.find(v=>v.id===p.id);let pos=p;
      if(bad&&/collided|open flower|head-on|cannot enter/.test(bad.reason)){const previous=bad.phase==='drift'?state.frames[0]:BloomRules.replay(b,session.moves.slice(0,-1));pos=previous?.pets.find(v=>v.id===p.id)||p;}
      place(node,pos);node.classList.toggle('on-pond',b.ponds.some(v=>same(v,pos)));node.classList.toggle('on-current',b.currents.some(v=>same(v,pos)));node.classList.toggle('saved',shownSaved.includes(p.id));node.classList.toggle('entering',same(pos,p.home));const home=nodes.homes.get(p.id);home.querySelector('.home-saved').hidden=!shownSaved.includes(p.id);home.parentElement.setAttribute('aria-label',p.id+' home'+(shownSaved.includes(p.id)?', arrived':'')+', row '+(p.home.y+1)+', column '+(p.home.x+1));
    }
    for(const c of nodes.cells){c.node.classList.toggle('lily',b.lilies.some(v=>same(v,c))&&!frame.sunk.includes(c.x+','+c.y));c.node.classList.toggle('danger',frame.bad.some(v=>same(v,c)));}
    el('counter').textContent=shownSaved.length+' / '+b.pets.length+' home';
    el('board').setAttribute('aria-label',b.name+'. '+frame.pets.map(p=>shownSaved.includes(p.id)?p.id+' is home.':p.id+' at row '+(p.y+1)+', column '+(p.x+1)+'.').join(' '));
  }
  function controls(){
    if(!busy)shownWatered=[...state.watered];
    for(const bud of b.buds){const n=nodes.buds.get(bud.id),occupied=state.pets.some(p=>!state.saved.includes(p.id)&&same(p,bud)),dry=!!bud.thirsty&&!shownWatered.includes(bud.id),used=state.used.includes(bud.id);n.disabled=busy||state.outcome!=='playing'||used||occupied;n.classList.toggle('used',used);n.classList.toggle('dry',dry);n.classList.toggle('occupied',occupied);n.classList.toggle('hinted',hintId===bud.id);n.setAttribute('aria-label',(occupied?'Occupied':used?'Used':dry?'Thirsty':'Bloom')+' bud '+bud.id+(dry?'; needs water from its marked pond':''));const label=n.querySelector('.bud-state');if(label){label.hidden=used;label.textContent=dry?'Thirsty':'Watered';}}
    el('undo').disabled=!session.moves.length;el('retry').disabled=false;el('hint').disabled=busy||state.outcome!=='playing';el('check').disabled=busy||state.outcome!=='playing';
    el('status').textContent=message;el('status').className='status '+(busy?'':state.outcome);
    el('taps').textContent=session.moves.length+' '+(session.moves.length===1?'bloom':'blooms')+' · No timer';
    const displayedEarned=session.earned.filter(id=>id!==b.id||!busy||earnedBefore);
    const earned=displayedEarned.includes(b.id);el('charm').classList.toggle('earned',earned);el('reward-state').textContent=earned?'Collected':'Bring everyone home to collect';
    el('rules').hidden=!session.rulesOpen;el('rules-toggle').setAttribute('aria-expanded',String(session.rulesOpen));
    el('collection').textContent=displayedEarned.length+' / 12 charms';
    for(const option of el('level-select').options){const level=levels.find(v=>v.id===option.value);option.textContent=level.number+' · '+level.name+(displayedEarned.includes(level.id)?' ✓':'');}
    el('next').hidden=busy||state.outcome!=='won'||b.number===levels.length;
    el('next').textContent='Play next level · '+Math.min(levels.length,b.number+1);
    el('finish').hidden=busy||state.outcome!=='won'||b.number!==levels.length;
    el('finish').textContent=session.earned.length===levels.length?'All 12 levels complete! Choose any level to play again.':'Level 12 complete! Use the dropdown to explore the remaining levels.';
  }
  function save(){campaign=BloomCampaign.capture(campaign,session);const value=JSON.stringify(campaign);own.add(value);if(own.size>30)own.delete(own.values().next().value);window.openai?.setWidgetState?.({modelContent:{game:'Bloom Bounce',rulesVersion:5,puzzleRevision:b.revision,level:b.number,garden:b.name,moves:session.moves.length,outcome:state.outcome,wateredBuds:state.watered,hintTier:session.hint,charm:session.earned.includes(b.id)?b.charm:null,completedLevels:levels.filter(v=>campaign.earned.includes(v.id)).map(v=>v.number)},privateContent:campaign})?.catch(()=>{});}
  function outcomeMessage(){
    if(state.outcome==='won')return 'Everyone home! '+b.charm+' collected.';
    if(state.outcome==='failed')return state.reason+' Undo or retry.';
    const watered=state.events.filter(e=>e.type==='water');if(watered.length)return 'The pond watered '+watered.map(e=>e.id).join(' and ')+'. '+(state.events.some(e=>e.type==='stop')?'The rock kept a friend safely in place.':'The thirsty flower can now bloom.');
    const stops=state.events.filter(e=>e.type==='stop').map(e=>e.id),rescues=state.events.filter(e=>e.type==='rescue').map(e=>e.id);
    if(rescues.length)return rescues.join(' and ')+' home. Guide the other friend.';
    if(stops.length)return stops.join(' and ')+' stayed safely beside the rock.';
    if(state.events.some(e=>e.type==='sink'))return 'The lily sank after departure. Plan the next landing.';
    if(state.events.some(e=>e.type==='drift'))return 'The current carried a friend one square.';
    return 'The flower bloomed. Plan the next landing.';
  }
  function play(id){
    if(busy)return;const bud=b.buds.find(v=>v.id===id);if(bud.thirsty&&!state.watered.includes(id)){message='Bud '+id+' is thirsty. Bloom beside the pond marked Water '+id+(b.lilies.length?', or land on its lily.':'.');controls();return;}const next=BloomSession.play(b,session,id);hintId=null;
    if(next===session){message='No friend beside that bud. It stays available.';controls();return;}
    const before=state;earnedBefore=session.earned.includes(b.id);cancelTurn();session=next;state=BloomRules.replay(b,session.moves);shownWatered=[...before.watered];busy=!reduced;message=busy?'Bloom · petals opening…':outcomeMessage();root.dataset.phase=busy?'bloom':'ready';controls();save();
    if(reduced){paint();return;}
    const thisTurn=turn,schedule=(fn,ms)=>timers.push(setTimeout(()=>{if(turn===thisTurn)fn();},ms));
    nodes.buds.get(id).classList.add('blooming');
    const push=state.frames[0],drift=state.frames[1],hasCurrent=!!drift&&state.events.some(e=>e.type==='drift'||e.type==='stop'&&e.phase==='drift');
    let waterEnd=0;
    for(const event of state.events.filter(e=>e.type==='water')){
      const start={bloom:90,push:580,drift:1040}[event.phase];waterEnd=Math.max(waterEnd,start+500);
      schedule(()=>{const pond=nodes.cells.find(c=>same(c,event.from)).node;pond.classList.add('rippling');const drop=make('span','water-drop');drop.setAttribute('aria-hidden','true');place(drop,event.from);el('board').append(drop);const width=el('board').getBoundingClientRect().width,dx=(event.to.x-event.from.x)*width/b.size,dy=(event.to.y-event.from.y)*width/b.size;animate(drop,[{transform:'translate(0,0)',opacity:0},{transform:'translate('+dx*.45+'px,'+(dy*.45-18)+'px)',opacity:1,offset:.45},{transform:'translate('+dx+'px,'+dy+'px)',opacity:1}],{duration:430,easing:'ease-in-out',fill:'forwards'});schedule(()=>drop.remove(),440);},start);
      schedule(()=>{shownWatered.push(event.id);nodes.buds.get(event.id).classList.add('watered');message='Pond ripple · '+event.id+' is watered and ready.';controls();},start+440);
    }
    function move(frame,previous){
      root.dataset.phase=frame.phase==='push'?'push':'current';paint(frame,previous.saved);
      message=frame.bad.length?frame.bad.map(v=>v.reason).join(' '):frame.phase==='push'?'Push · one square away from the flower.':'Current · follow the arrow one square.';controls();
      for(const p of frame.pets){const prior=previous.pets.find(v=>v.id===p.id),bad=frame.bad.find(v=>v.id===p.id),moving=!same(prior,p),stopped=state.events.some(v=>v.type==='stop'&&v.phase===frame.phase&&v.id===p.id);
        if(moving||stopped){const art=nodes.pets.get(p.id).querySelector('.pet-art');const denied=stopped||bad&&/cannot enter|collided|open flower|head-on/.test(bad.reason);animate(art,denied?[{transform:'translateX(0)'},{transform:'translateX(-6%)',offset:.3},{transform:'translateX(5%)',offset:.6},{transform:'translateX(0)'}]:[{transform:'translateY(0) scale(1)'},{transform:'translateY(-15%) scale(1.04,.96)',offset:.45},{transform:'translateY(0) scale(1)'}],{duration:360,easing:'ease-in-out'});}
      }
      if(frame.phase==='drift')for(const cell of nodes.cells)if(b.currents.some(v=>same(v,cell)))cell.node.classList.add('flowing');
    }
    function arrived(frame,previous){paint(frame);for(const id of frame.saved.filter(id=>!previous.saved.includes(id))){const home=nodes.homes.get(id);home.classList.add('arriving');}}
    schedule(()=>move(push,before),200);
    schedule(()=>arrived(push,before),580);
    if(hasCurrent){schedule(()=>move(drift,push),660);schedule(()=>arrived(drift,push),1040);}
    schedule(()=>{busy=false;root.dataset.phase='ready';paint();message=outcomeMessage();controls();nodes.buds.get(id).classList.remove('blooming');root.querySelectorAll('.flowing,.rippling').forEach(n=>n.classList.remove('flowing','rippling'));root.querySelectorAll('.water-drop').forEach(n=>n.remove());},Math.max(hasCurrent?1120:660,waterEnd));
  }
  function restore(snapshot){const value=snapshot?.privateContent;if(own.has(JSON.stringify(value)))return;const v=BloomCampaign.restore(value,levels);if(!v)return;campaign=v;mount();}
  function selectLevel(id){if(id===b.id)return;campaign=BloomCampaign.select(BloomCampaign.capture(campaign,session),id,levels);mount();save();}
  el('level-select').addEventListener('change',()=>selectLevel(el('level-select').value));
  el('next').addEventListener('click',()=>{if(!busy&&state.outcome==='won'&&b.number<levels.length)selectLevel(levels[b.number].id);});
  el('undo').addEventListener('click',()=>{if(!session.moves.length)return;cancelTurn();session=BloomSession.undo(session);state=BloomRules.replay(b,session.moves);hintId=null;message='Move undone. Try another bloom.';paint();controls();save();});
  el('retry').addEventListener('click',()=>{cancelTurn();session=BloomSession.retry(b,session);state=BloomRules.initial(b);hintId=null;message=b.intro;paint();controls();save();});
  function routeFeedback(){
    if(solver.solve(state).count)return 'A route home still exists.';
    let lastGood=0;for(let i=0;i<session.moves.length;i++)if(solver.solve(BloomRules.replay(b,session.moves.slice(0,i))).count)lastGood=i;
    const count=session.moves.length-lastGood;
    return 'No route remains after bloom '+session.moves[lastGood]+'. Undo '+count+' '+(count===1?'bloom':'blooms')+' to return to a position with a route home.';
  }
  el('check').addEventListener('click',()=>{if(busy)return;message=routeFeedback();controls();});
  el('hint').addEventListener('click',()=>{
    if(busy)return;const path=solver.solve(state).path;
    if(!path){message=routeFeedback();controls();return;}
    session={...session,hint:Math.min(3,session.hint+1)};
    if(session.hint===1)message=b.hints[0];
    else if(session.hint===2){const next=BloomRules.step(b,state,path[0]);const moves=next.events.filter(v=>v.type==='push').map(v=>v.id+' '+(v.to.x>v.from.x?'right':v.to.x<v.from.x?'left':v.to.y>v.from.y?'down':'up'));message=moves.length?'Look for a bloom that moves '+moves.join(' and ')+'.'+(next.events.some(v=>v.type==='drift')?' Then follow the current.':''):'Look for a bloom beside the friend waiting at the rock.';}
    else {hintId=path[0];message='Try bud '+hintId+'.';}
    controls();save();
  });
  el('rules-toggle').addEventListener('click',()=>{session={...session,rulesOpen:!session.rulesOpen};controls();save();});
  const restored=BloomCampaign.restore(window.openai?.widgetState?.privateContent,levels);if(restored)campaign=restored;mount();
  window.addEventListener('openai:set_globals',e=>{if(e.detail?.globals?.widgetState)restore(e.detail.globals.widgetState);});
})();

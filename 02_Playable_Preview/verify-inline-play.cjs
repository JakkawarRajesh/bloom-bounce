const fs = require('node:fs');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const path = require('node:path').join(__dirname, 'bloom-bounce-play.html');
const html = fs.readFileSync(path, 'utf8');
const script = html.match(/<script>([\s\S]*?)<\/script>/)[1];
new vm.Script(script);
assert.ok(Buffer.byteLength(html) < 1e6);
assert.ok(!/<!doctype|<html|<head|<body/i.test(html));
const context = vm.createContext({});
vm.runInContext(script.slice(script.indexOf('  const levels='), script.indexOf('  let index=')) + '\nthis.game={levels,initial,step,route,resolved};', context);
const {levels,initial,step,route,resolved} = context.game;
const canonical = s => JSON.stringify({...s,pets:[...s.pets].sort((a,b)=>a.id.localeCompare(b.id)),used:[...s.used].sort()});
const expected = ['A','ABC','BAC','BCA'];
let states = 0, transitions = 0;
for (let i=0;i<levels.length;i++) {
  const b=levels[i], seen=new Set();
  assert.equal(route(b,initial(b)).join(''),expected[i]);
  function visit(s) {
    const key=canonical(s); if(seen.has(key))return; seen.add(key); states++;
    assert.equal(step(b,s,'missing'),s);
    for(const bud of b.buds) {
      const before=canonical(s), n=step(b,s,bud.id);
      assert.equal(canonical(s),before,'Step must not mutate its input');
      const reverse={...s,pets:[...s.pets].reverse()};
      assert.equal(canonical(n),canonical(step({...b,pets:[...b.pets].reverse()},reverse,bud.id)), 'Creature order must not affect results');
      if(n===s)continue;
      transitions++;
      assert.equal(n.used.length,s.used.length+1);
      assert.equal(new Set(n.saved).size,n.saved.length);
      if(n.outcome==='won')assert.equal(n.saved.length,b.pets.length);
      if(n.outcome==='playing')visit(n);
    }
  }
  visit(initial(b));
  let s=initial(b);for(const id of expected[i])s=resolved(b,step(b,s,id));assert.equal(s.outcome,'won');
}
const pond=levels[1], p0=initial(pond);
assert.equal(step(pond,p0,'B'),p0,'Distant tap is harmless');
assert.match(step(pond,p0,'D').reason,/pond/);
assert.match(resolved(pond,step(pond,p0,'C')).reason,/No route/);
assert.match(step(levels[2],initial(levels[2]),'A').reason,/another creature/);
const both=step(levels[3],initial(levels[3]),'A');
assert.equal(both.outcome,'failed');assert.equal(both.saved.join(''),'Pip');
console.log(JSON.stringify({passed:true,levels:levels.length,solutions:expected,states,transitions,bytes:Buffer.byteLength(html)},null,2));

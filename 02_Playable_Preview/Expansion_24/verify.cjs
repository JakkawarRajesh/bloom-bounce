const fs=require('node:fs'),assert=require('node:assert/strict'),R=require('./rules.js'),A=require('./author-levels.cjs'),audit=require('./reasoning-audit.cjs').audit,levels=require('./levels.json'),old=require('../Validation_12/levels.json');
assert.equal(levels.length,24);assert.deepEqual(levels.slice(0,12),old);assert.equal(new Set(levels.map(b=>b.id)).size,24);
const results=[];
for(const b of levels.slice(12)){
 assert.deepEqual(R.validate(b),[]);
 const f=A.evaluate(b,b.number<17?1:b.number<21?2:3);assert(f&&Object.values(f.need).every(Boolean),'Every feature required: '+b.number);
 const independent=audit(b);assert.equal(independent.solution.min,f.s.min);assert.equal(independent.solution.count,f.s.count);
 assert.equal(independent.stats.minDecisions,f.s.dec);assert.equal(independent.stats.minDelayed,f.s.delayed);
 assert.equal(R.replay(b,independent.solution.path).outcome,'won');
 results.push({number:b.number,min:f.s.min,decisions:f.s.dec,delayed:f.s.delayed,states:independent.states});
}
let before={min:9,decisions:7,delayed:6};
for(const after of results){assert(after.min>=before.min&&after.decisions>=before.decisions&&after.delayed>=before.delayed,'No metric declines at '+after.number);assert(after.min>before.min||after.decisions>before.decisions||after.delayed>before.delayed,'Strict increase at '+after.number);before=after;}
console.log(JSON.stringify({passed:true,legacyUnchanged:true,levels:24,progression:results},null,2));

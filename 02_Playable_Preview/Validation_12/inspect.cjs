const R=require('./rules.js');
const levels=require('./levels.json');
for(const b of levels){const solver=R.solver(b),r=solver.solve(R.initial(b));console.log(JSON.stringify({level:b.number,name:b.name,errors:R.validate(b),...r,states:solver.memo.size}));}

// Prepare all twelve levels, with an optional starting level.
const fs=require('node:fs'),path=require('node:path');
const levels=require('./levels.json').sort((a,b)=>a.number-b.number);
const number=Number(process.argv[2]==='all'?1:process.argv[2]||1),b=levels.find(v=>v.number===number);
if(!b)throw Error('Choose a level from 1 to 12.');
const read=name=>fs.readFileSync(path.join(__dirname,name),'utf8');
const art=Object.fromEntries(['pip','nori','pip-home','nori-home','rock','pond','lily'].map(name=>[name,'data:image/svg+xml;base64,'+Buffer.from(read('art/'+name+'.svg')).toString('base64')]));
let html=read('play-template.html').replace('/* BB_ENGINE */',()=>read('rules.js')).replace('/* BB_SESSION */',()=>read('session.js')+'\n'+read('campaign.js')).replace('/* BB_DATA */',()=>`const BLOOM_LEVELS=${JSON.stringify(levels)};const BLOOM_START=${number};const BLOOM_ART=${JSON.stringify(art)};`).replace('/* BB_UI */',()=>read('play-ui.js'));
html=html.replaceAll('bloom-validation','bloom-campaign-'+String(number).padStart(2,'0'));
if(process.argv.includes('--standalone'))html='<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Bloom Bounce review</title><style>body{margin:0;background:light-dark(#f2f2ed,#17201c);color-scheme:light dark;font-family:system-ui}.cursor-interaction{cursor:pointer}</style><body>'+html+'</body></html>';
process.stdout.write(html);

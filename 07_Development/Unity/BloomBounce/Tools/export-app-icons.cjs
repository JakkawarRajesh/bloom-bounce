// Original Pip vector, three local-time scenes and a gentle away face. Gameplay art is unchanged.
const fs = require('node:fs');
const path = require('node:path');
const {chromium} = require(process.env.BLOOM_PLAYWRIGHT_PATH || 'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const project = path.resolve(__dirname, '..');
const output = path.join(project, 'Assets/Branding');
const preview = path.join(project, 'Logs/AppIcon');
const wrap = (body, defs = '') => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 108 108"><defs>${defs}</defs>${body}</svg>`;
const pip = fs.readFileSync(path.join(__dirname,'AppIcon/pip.svg'),'utf8').replace(/<svg[^>]*>/,'').replace('</svg>','');
const sleeping = pip.replace(/<ellipse cx="-18" cy="-5".*\n/, '<path d="M-25-7Q-18 1-11-7 M11-7Q18 1 25-7" stroke="#263D37" stroke-width="3.4" stroke-linecap="round"/>\n').replace(/<circle cx="-20" cy="-9".*\n/,'');
const missing = pip.replace('M-7 11 Q0 19 7 11', 'M-7 17 Q0 9 7 17') + '<path d="M-25-20Q-18-19-12-25 M12-25Q18-19 25-20" stroke="#795735" stroke-width="2.8" stroke-linecap="round"/>';
const petals = Array.from({length:6},(_,i)=>`<ellipse cx="0" cy="-5.3" rx="4.2" ry="5.2" transform="rotate(${i*60})"/>`).join('');
const flower = `<g transform="translate(74 67)"><path d="M0 4Q-2 10-1 15" fill="none" stroke="#477F4E" stroke-width="2.5" stroke-linecap="round"/><path d="M-1 12Q-9 13-10 6Q-3 5-1 12M-1 11Q5 4 9 6Q8 12-1 12" fill="#5C995B"/><g fill="#F397B7" stroke="#CE708F" stroke-width=".45">${petals}</g><circle r="4" fill="#FFDE79"/></g>`;
const scenes = {
 morning:{top:'#FADCB2',bottom:'#FFF1D2',hill:'#B5D3A1',far:'#D3DFB2',sky:`<circle cx="72" cy="34" r="9" fill="#FFD17B"/><path d="M24 42Q32 36 40 42M73 47Q80 43 87 47" fill="none" stroke="#FFF8E9" stroke-width="3.8" stroke-linecap="round"/>`},
 afternoon:{top:'#8CD7DD',bottom:'#DCF1D3',hill:'#87BC91',far:'#B2D59E',sky:`<g stroke="#FFF3AF" stroke-width="1.8" stroke-linecap="round"><path d="M73 20V23M73 41V44M61 32H64M82 32H85M64 23L66 25M80 39L82 41M64 41L66 39M80 25L82 23"/></g><circle cx="73" cy="32" r="6.5" fill="#FFE49A"/><path d="M22 39Q28 34 34 39" fill="none" stroke="#F2FCF5" stroke-width="4" stroke-linecap="round"/>`},
 night:{top:'#2F4169',bottom:'#657A96',hill:'#4C777A',far:'#5F828C',sky:`<path d="M78 24A9 9 0 1 0 81 39A10 10 0 0 1 78 24Z" fill="#FFF0BA"/><g fill="#F9EDC6"><path d="M33 29l1.3 3.7 3.7 1.3-3.7 1.3L33 39l-1.3-3.7-3.7-1.3 3.7-1.3Z"/><circle cx="57" cy="25" r="1.2"/><circle cx="83" cy="49" r="1.2"/><circle cx="25" cy="55" r="1"/></g>`}
};
function art(name) {
 const c=name==='missing'?{top:'#B7BBCF',bottom:'#E7DFDC',hill:'#A9B99D',far:'#C8CEBA',sky:'<path d="M61 39Q54 39 56 33Q57 29 62 30Q65 21 72 28Q80 26 82 33Q88 36 82 39Z" fill="#F7F3EF"/>'}:scenes[name];
 const defs=`<linearGradient id="sky" x2="0" y2="1"><stop stop-color="${c.top}"/><stop offset="1" stop-color="${c.bottom}"/></linearGradient>`;
 const bg=`<rect width="108" height="108" fill="url(#sky)"/><path d="M0 73Q24 52 57 73T108 65V108H0Z" fill="${c.far}"/><path d="M0 84Q43 62 108 79V108H0Z" fill="${c.hill}"/>`;
 const fg=`${c.sky}<g transform="translate(49 57) scale(.49)" fill="none">${name==='night'?sleeping:name==='missing'?missing:pip}</g>${flower}`;
 const eyes=name==='night'?'<path d="M-25-7Q-18 1-11-7M11-7Q18 1 25-7" fill="none" stroke="black" stroke-width="4" stroke-linecap="round"/>':'<ellipse cx="-18" cy="-5" rx="7" ry="10" fill="black"/><ellipse cx="18" cy="-5" rx="7" ry="10" fill="black"/>';
 const silhouette=`<g transform="translate(49 57) scale(.49)" fill="white"><path d="M-41 20Q-55 4-44-7Q-29-12-29 9Z M41 20Q55 4 44-7Q29-12 29 9Z"/><path d="M-39 18Q-49-15-26-35Q-18-43-13-48Q-3-59 5-43Q16-51 26-40Q47-25 43 11Q42 42 0 42Q-35 44-39 18Z"/>${eyes}<path d="M-7 11Q0 19 7 11" fill="none" stroke="black" stroke-width="3" stroke-linecap="round"/></g><g transform="translate(74 67)" fill="white">${petals}<circle r="3" fill="black"/><path d="M0 6V15" stroke="white" stroke-width="3"/></g>`;
 const mark=name==='missing'?silhouette.replace('M-7 11Q0 19 7 11','M-7 17Q0 9 7 17'):silhouette;
 const mask=`<mask id="mark"><rect width="108" height="108" fill="black"/>${mark}</mask>`;
 return {background:wrap(bg,defs),foreground:wrap(fg),icon:wrap(bg+`<g transform="translate(54 54) scale(1.36) translate(-54 -54)">${fg}</g>`,defs),monochrome:wrap('<rect width="108" height="108" fill="white" mask="url(#mark)"/>',mask), crop:shape=>wrap(`<g clip-path="url(#clip)">${bg}${fg}</g>`,defs+`<clipPath id="clip">${shape}</clipPath>`)};
}
async function main() {
 fs.mkdirSync(output,{recursive:true});fs.mkdirSync(preview,{recursive:true});
 const browser=await chromium.launch({headless:true,executablePath:process.env.BLOOM_CHROMIUM_PATH || 'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});
 try {
  const page=await browser.newPage({viewport:{width:1024,height:1024},deviceScaleFactor:1});
  async function render(svg,size,file) { await page.setViewportSize({width:size,height:size}); await page.setContent(`<style>html,body{margin:0;background:transparent}svg{display:block;width:${size}px;height:${size}px}</style>${svg}`);fs.writeFileSync(file,await page.screenshot({omitBackground:true})); }
  const names=[...Object.keys(scenes),'missing'];
  for(const name of names) {
   const a=art(name);const folder=path.join(output,'TimeOfDay',name);fs.mkdirSync(folder,{recursive:true});
   for(const type of ['background','foreground','icon','monochrome']) {
    fs.writeFileSync(path.join(__dirname,`AppIcon/${name}-${type}.svg`),a[type]+'\n');
    await render(a[type],1024,path.join(folder,type+'.png'));
    if(name==='morning') { fs.copyFileSync(path.join(folder,type+'.png'),path.join(output,'BloomBounce-'+type+'.png'));fs.writeFileSync(path.join(__dirname,'AppIcon/BloomBounce-'+type+'.svg'),a[type]+'\n'); }
   }
   if(name==='missing') continue; // iOS cannot switch icons while the app is inactive.
   const catalog=path.join(__dirname,'AppIcon/iOS',`Bloom${name[0].toUpperCase()+name.slice(1)}.appiconset`);fs.mkdirSync(catalog,{recursive:true});
   const slots=[['iphone',20,[2,3]],['iphone',29,[2,3]],['iphone',40,[2,3]],['iphone',60,[2,3]],['ipad',20,[1,2]],['ipad',29,[1,2]],['ipad',40,[1,2]],['ipad',76,[1,2]],['ipad',83.5,[2]],['ios-marketing',1024,[1]]];const images=[];
   for(const [idiom,sz,scales] of slots) for(const scale of scales) { const filename=`icon-${sz*scale}.png`;if(!fs.existsSync(path.join(catalog,filename)))await render(a.icon,sz*scale,path.join(catalog,filename));images.push({idiom,size:`${sz}x${sz}`,scale:scale+'x',filename}); }
   // Always regenerate existing catalog files when the art changes.
   for(const pixels of new Set(images.map(i=>parseFloat(i.size)*parseInt(i.scale)))) await render(a.icon,pixels,path.join(catalog,`icon-${pixels}.png`));
   fs.writeFileSync(path.join(catalog,'Contents.json'),JSON.stringify({images,info:{author:'Bloom Bounce',version:1}},null,2)+'\n');
  }
  const data=svg=>'data:image/svg+xml;base64,'+Buffer.from(svg).toString('base64');
  await page.setViewportSize({width:1320,height:610});
  await page.setContent(`<style>*{box-sizing:border-box}body{margin:0;background:#FFF9ED;color:#31483D;font-family:Arial}main{padding:34px}h1{font-size:27px;margin:0 0 8px}p{margin:0;color:#6B7B70}section{display:flex;gap:32px;margin-top:24px}article{width:296px;text-align:center;background:#FFFDF6;border-radius:24px;padding:20px}img.hero{width:216px;height:216px;border-radius:48px}h2{font-size:21px;margin:16px 0 6px}.small{display:flex;align-items:center;justify-content:center;gap:12px;margin-top:22px}.small img{width:72px;height:72px}.small img:last-child{width:48px;height:48px}footer{margin-top:24px;font-size:13px;color:#7A857A}</style><main><h1>Pip, through the day</h1><p>Local-time skies, sleepy nights, and a gentle sad face after two days away.</p><section>${names.map((name,i)=>{const a=art(name);return `<article><img class="hero" src="${data(a.icon)}"><h2>${['Morning','Afternoon','Good night','Misses you'][i]}</h2><p>${['6 am - noon','Noon - 7 pm','7 pm - 6 am','Away for more than 48 hours'][i]}</p><div class="small"><img src="${data(a.crop('<circle cx="54" cy="54" r="36"/>'))}"><img src="${data(a.crop('<rect x="18" y="18" width="72" height="72" rx="15"/>'))}"><img src="${data(a.icon)}" style="border-radius:11px"></div></article>`}).join('')}</section><footer>Phone local time &bull; Launcher mask and small-size checks</footer></main>`);
  await page.locator('img').evaluateAll(images=>Promise.all(images.map(i=>i.decode())));
  fs.writeFileSync(path.join(preview,'time-of-day-preview.png'),await page.screenshot());
  console.log('Rendered morning, afternoon, night and away icons, iOS catalogs and time-of-day-preview.png');
 } finally { await browser.close(); }
}
module.exports={main,art};if(require.main===module)main().catch(e=>{console.error(e);process.exitCode=1;});

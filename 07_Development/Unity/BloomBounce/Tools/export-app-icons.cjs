// Render the game's original vector Pip artwork into native launcher assets.
const fs = require('node:fs');
const path = require('node:path');
const {chromium} = require(process.env.BLOOM_PLAYWRIGHT_PATH || 'C:/Users/jakka/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const project = path.resolve(__dirname, '..');
const source = path.join(__dirname, 'AppIcon', 'pip.svg');
const output = path.join(project, 'Assets', 'Branding');
const preview = path.join(project, 'Logs', 'AppIcon');
const wrap = (body, defs = '') => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 108 108"><defs>${defs}</defs>${body}</svg>`;
const pip = fs.readFileSync(source, 'utf8').replace(/<svg[^>]*>/, '').replace('</svg>', '');
const background = `<rect width="108" height="108" fill="url(#mint)"/><circle cx="48" cy="40" r="37" fill="#FFFBE1" opacity=".17"/>`;
const gradient = `<linearGradient id="mint" x2=".7" y2="1"><stop stop-color="#BFE3BC"/><stop offset="1" stop-color="#70BAA8"/></linearGradient>`;
const petals = Array.from({length: 6}, (_, i) => `<ellipse cx="0" cy="-5.3" rx="4.2" ry="5.2" transform="rotate(${i * 60})"/>`).join('');
const blossom = `<g transform="translate(74 65)"><path d="M0 4Q-2 10-1 15" fill="none" stroke="#477F4E" stroke-width="2.5" stroke-linecap="round"/><path d="M-1 12Q-9 13-10 6Q-3 5-1 12M-1 11Q5 4 9 6Q8 12-1 12" fill="#5C995B"/><g fill="#F397B7" stroke="#CE708F" stroke-width=".45">${petals}</g><circle r="4" fill="#FFDE79"/><ellipse cy="-1" rx="2.5" ry="1.5" fill="#FFF0A9"/></g>`;
const foreground = `<g transform="translate(49 54) scale(.49)" fill="none">${pip}</g>${blossom}`;
const monoPip = `<g transform="translate(49 54) scale(.49)"><path d="M-41 20Q-55 4-44-7Q-29-12-29 9Z M41 20Q55 4 44-7Q29-12 29 9Z" fill="white"/><path d="M-39 18Q-49-15-26-35Q-18-43-13-48Q-3-59 5-43Q16-51 26-40Q47-25 43 11Q42 42 0 42Q-35 44-39 18Z" fill="white"/><ellipse cx="-18" cy="-5" rx="7" ry="10" fill="black"/><ellipse cx="18" cy="-5" rx="7" ry="10" fill="black"/><path d="M-7 11Q0 19 7 11" fill="none" stroke="black" stroke-width="3" stroke-linecap="round"/></g>`;
const monoFlower = `<g transform="translate(74 65)" fill="white"><path d="M0 4Q-2 10-1 15" fill="none" stroke="white" stroke-width="2.5" stroke-linecap="round"/><path d="M-1 12Q-9 13-10 6Q-3 5-1 12M-1 11Q5 4 9 6Q8 12-1 12"/>${petals}<circle r="3.3" fill="black"/></g>`;
const mono = wrap('<rect width="108" height="108" fill="white" mask="url(#mark)"/>', `<mask id="mark"><rect width="108" height="108" fill="black"/>${monoPip}${monoFlower}</mask>`);
const flat = wrap(`${background}<g transform="translate(54 54) scale(1.36) translate(-54 -54)">${foreground}</g>`, gradient);

async function main({writeFile = fs.writeFileSync, mkdir = fs.mkdirSync} = {}) {
  await mkdir(output, {recursive:true});
  await mkdir(preview, {recursive:true});
  const browser = await chromium.launch({headless:true, executablePath:process.env.BLOOM_CHROMIUM_PATH || 'C:/Users/jakka/AppData/Local/ms-playwright/chromium-1228/chrome-win64/chrome.exe'});
  try {
    const page = await browser.newPage({viewport:{width:1024,height:1024}, deviceScaleFactor:1});
    const assets = {'BloomBounce-icon':flat, 'BloomBounce-background':wrap(background,gradient), 'BloomBounce-foreground':wrap(foreground), 'BloomBounce-monochrome':mono};
    for (const [name,svg] of Object.entries(assets)) {
      await writeFile(path.join(__dirname, 'AppIcon', name + '.svg'), svg + '\n');
      await page.setContent(`<style>html,body{margin:0;background:transparent}svg{display:block;width:1024px;height:1024px}</style>${svg}`);
      await writeFile(path.join(output,name + '.png'), await page.screenshot({omitBackground:true}));
    }
    const crop = (mask, themed = false) => wrap(`<g clip-path="url(#crop)">${themed ? '<rect width="108" height="108" fill="#D8E8C8"/><rect width="108" height="108" fill="#365E48" mask="url(#mark)"/>' : background + foreground}</g>`, gradient + `<clipPath id="crop">${mask}</clipPath>` + (themed ? `<mask id="mark"><rect width="108" height="108" fill="black"/>${monoPip}${monoFlower}</mask>` : ''));
    const circle = crop('<circle cx="54" cy="54" r="36"/>');
    const square = crop('<rect x="18" y="18" width="72" height="72" rx="15"/>');
    const themed = crop('<circle cx="54" cy="54" r="36"/>', true);
    const img = svg => 'data:image/svg+xml;base64,' + Buffer.from(svg).toString('base64');
    await page.setViewportSize({width:1040,height:460});
    await page.setContent(`<style>body{margin:0;background:#FFF9EE;font-family:Arial,sans-serif;color:#29493D}main{padding:28px 38px}h1{margin:0 0 4px;font-size:26px}p{margin:0;color:#68786C}section{display:flex;gap:32px;margin-top:12px}article{width:216px;text-align:center}img{display:block;width:216px;height:216px}strong{font-size:15px}small{display:block;font-size:12px;margin-top:6px;color:#68786C}.tiny{width:48px;height:48px;margin:14px auto 0}</style><main><h1>Bloom Bounce</h1><p>Pip and a little bloom · phone app icon</p><section>${[['App artwork',flat],['Round launcher',circle],['Square launcher',square],['Themed launcher',themed]].map(([label,svg])=>`<article><img src="${img(svg)}"><strong>${label}</strong><img class="tiny" src="${img(svg)}"><small>Small-size check</small></article>`).join('')}</section></main>`);
    await page.locator('img').evaluateAll(images => Promise.all(images.map(image => image.decode())));
    await writeFile(path.join(preview,'launcher-preview.png'), await page.screenshot());
    console.log('Rendered four 1024px launcher assets and launcher-preview.png');
  } finally { await browser.close(); }
}
module.exports = {main};
if (require.main === module) main().catch(error => {console.error(error);process.exitCode = 1;});

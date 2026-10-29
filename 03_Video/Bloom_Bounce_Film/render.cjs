const path=require('path'),fs=require('fs');
const dependencies=process.env.BLOOM_DEPENDENCIES||'D:/youTube_for_hostorical_political/node_modules';
const {bundle}=require(path.join(dependencies,'@remotion/bundler'));
const {selectComposition,renderStill,renderMedia,openBrowser}=require(path.join(dependencies,'@remotion/renderer'));
const root=__dirname;
const scratch=process.env.BLOOM_WORK_DIR||path.join(root,'.cache');
const browserExecutable=process.env.BLOOM_CHROME||'C:/Users/jakka/AppData/Local/ms-playwright/chromium_headless_shell-1228/chrome-headless-shell-win64/chrome-headless-shell.exe';
fs.mkdirSync(scratch,{recursive:true});
const statusFile=path.join(scratch,'status.json');
function status(v){fs.writeFileSync(statusFile,JSON.stringify({...v,updatedAt:new Date().toISOString()},null,2));}
async function main(){
 const mode=process.argv[2]||'stills';
 status({stage:'building',mode});
 const serveUrl=await bundle({entryPoint:path.join(root,'src/index.tsx'),rootDir:root,publicDir:path.join(root,'public'),outDir:path.join(scratch,'bundle'),enableCaching:false,webpackOverride:c=>({...c,resolve:{...c.resolve,modules:[dependencies,'node_modules']},resolveLoader:{...c.resolveLoader,modules:[dependencies,'node_modules']}})});
 console.log('Bundle ready');
 const browser=await openBrowser('chrome',{browserExecutable});
 try{
  const composition=await selectComposition({serveUrl,id:'BloomBounce',puppeteerInstance:browser,browserExecutable});
  if(mode==='video'){
   const outputLocation=path.join(root,'Bloom_Bounce_Explained.mp4');
   let last=-1;
   await renderMedia({serveUrl,composition,outputLocation,codec:'h264',audioCodec:'aac',audioBitrate:'192k',crf:19,pixelFormat:'yuv420p',puppeteerInstance:browser,browserExecutable,concurrency:4,overwrite:true,onProgress:({progress,renderedFrames,encodedFrames})=>{const p=Math.floor(progress*100);if(p>last){last=p;status({stage:'rendering',percent:p,renderedFrames,encodedFrames,output:outputLocation});if(p%5===0)console.log('Render '+p+'%');}}});
   status({stage:'rendered-awaiting-QA',percent:100,output:outputLocation});console.log('Video rendered: '+outputLocation);
  }else{
   const list=process.argv[3]?process.argv[3].split(',').map(Number):[4,21,30,34,44,50,55,62,70,83,95,107,118,125,134,139,149,159,169,178,195,208,219,230,242];
   fs.mkdirSync(path.join(scratch,'frames'),{recursive:true});
   for(const sec of list){await renderStill({serveUrl,composition,frame:Math.round(sec*30),output:path.join(scratch,'frames',`frame-${sec}.png`),imageFormat:'png',puppeteerInstance:browser,browserExecutable,scale:.67,overwrite:true});console.log('Still '+sec);}
   status({stage:'stills-ready',frames:list});
  }
 }finally{await browser.close({silent:true});}
}
main().catch(e=>{status({stage:'error',message:e.message});console.error(e);process.exitCode=1;});

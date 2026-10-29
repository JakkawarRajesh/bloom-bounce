"""Offline English speech and original music/SFX for the Bloom Bounce concept film."""
import os
os.environ['HF_HUB_OFFLINE']='1'
os.environ['TRANSFORMERS_OFFLINE']='1'
import json, hashlib
from pathlib import Path
import numpy as np
import soundfile as sf
from scipy.signal import resample_poly
from kokoro import KPipeline
import torch
torch.set_num_threads(4)
ROOT=Path(__file__).resolve().parent
OUT=ROOT/'public'/'audio'; OUT.mkdir(parents=True,exist_ok=True)
(ROOT/'src').mkdir(exist_ok=True)
script=json.loads((ROOT/'script.json').read_text(encoding='utf-8'))
SR=24000
voice=np.zeros(round(script['duration']*SR),dtype=np.float32)
pipe=KPipeline(lang_code='a',repo_id='hexgrad/Kokoro-82M',device='cpu')
captions=[]
for i,cue in enumerate(script['cues']):
    tag=hashlib.sha256((cue['text']+script['voice']).encode()).hexdigest()[:10]
    dest=OUT/f'line_{i:02d}_{tag}.wav'
    if dest.exists(): a,sr=sf.read(dest,dtype='float32')
    else:
        a=np.concatenate([np.asarray(r.audio,dtype=np.float32) for r in pipe(cue['text'],voice=script['voice'],speed=1.02)])
        active=np.flatnonzero(np.abs(a)>.006)
        if len(active): a=a[max(0,active[0]-700):min(len(a),active[-1]+1700)]
        sf.write(dest,a,SR)
    window=cue['until']-cue['at']-.08
    if len(a)/SR>window:
        ratio=len(a)/SR/window
        if ratio>1.24: raise ValueError(f'Cue {i} too long: {len(a)/SR:.2f}s for {window:.2f}s')
        a=resample_poly(a,round(window*SR),len(a)).astype(np.float32)
    a=a/(np.max(np.abs(a))+1e-9)*.70
    start=round(cue['at']*SR);voice[start:start+len(a)]+=a
    captions.append({'start':cue['at'],'end':round(cue['at']+len(a)/SR,3),'text':cue['text']})
    print(f'Cue {i:02d}: {len(a)/SR:.2f}s / {window:.2f}s',flush=True)
def add(dst,at,a):
    j=round(at*SR);n=min(len(a),len(dst)-j)
    if n>0:dst[j:j+n]+=a[:n]
def pluck(f,d=.7,a=.07):
    t=np.arange(round(SR*d))/SR
    return a*(1-np.exp(-t*280))*np.exp(-t*5)*(np.sin(2*np.pi*f*t)+.18*np.sin(2*np.pi*2.002*f*t))
bed=np.zeros_like(voice)
notes=[261.63,329.63,392,523.25,293.66,349.23,440,392]
for k,at in enumerate(np.arange(0,script['duration'],.9)):
    add(bed,float(at),pluck(notes[k%8],1.8,.024))
    if k%4==0:add(bed,float(at),pluck(130.813 if k%16<8 else 146.832,2.8,.02))
for c in captions:bed[max(0,round((c['start']-.15)*SR)):round((c['end']+.2)*SR)]*=.42
sfx=np.zeros_like(voice);rng=np.random.default_rng(18)
for at in script['pops']:
    t=np.arange(round(SR*.25))/SR
    a=.13*np.sin(2*np.pi*(280*t+130*t*t))*np.exp(-t*13)
    add(sfx,at,a);add(sfx,at+.23,pluck(784,.5,.055))
for at in script['wins']:
    for k,f in enumerate([523.25,659.25,783.99,1046.5]):add(sfx,at+k*.13,pluck(f,1,.075))
for at in script['splashes']:
    t=np.arange(round(SR*.55))/SR
    add(sfx,at,rng.normal(0,.028,len(t))*np.exp(-t*7)+pluck(147,.55,.065))
mix=voice+bed+sfx
fade=np.minimum(np.arange(len(mix))/SR/.3,1)*np.minimum((len(mix)-np.arange(len(mix)))/SR/1.2,1)
mix*=fade
peak=float(np.max(np.abs(mix)))
if peak>.95:mix*=.95/peak
sf.write(OUT/'narration.wav',voice,SR,subtype='PCM_16')
sf.write(OUT/'mix.wav',mix,SR,subtype='PCM_16')
(ROOT/'src'/'captions.json').write_text(json.dumps(captions,indent=2),encoding='utf-8')
def stamp(t):
    ms=round(t*1000);return f'{ms//3600000:02d}:{ms//60000%60:02d}:{ms//1000%60:02d},{ms%1000:03d}'
(ROOT/'Bloom_Bounce_English.srt').write_text('\n\n'.join(f"{i+1}\n{stamp(c['start'])} --> {stamp(c['end'])}\n{c['text']}" for i,c in enumerate(captions))+'\n',encoding='utf-8')
print(f'Finished local audio: {len(mix)/SR}s; peak {peak:.3f}',flush=True)

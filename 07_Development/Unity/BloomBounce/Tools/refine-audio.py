"""Piano-only revision and original one-second bloom / droplet UI design.
Usage: python refine-audio.py SOURCE_FOLDER PREPARED_FOLDER
Requires numpy + soundfile. JRPG-Piano.mp3 is Joth's CC0 soft-piano loop.
Run after prepare-audio.py for an entirely fresh output folder.
"""
import hashlib, json, pathlib, sys
import numpy as np
import soundfile as sf

source, output = map(pathlib.Path, sys.argv[1:3])
output.mkdir(parents=True, exist_ok=True)
rate = 44100
report = json.loads((output/'audio-processing.json').read_text())

def fade(x, start=.004, end=.012):
    for reverse, duration in [(False, start), (True, end)]:
        n = round(duration*rate)
        ramp = np.linspace(0,1,n)
        if x.ndim == 2: ramp = ramp[:,None]
        if reverse: x[-n:] *= ramp[::-1]
        else: x[:n] *= ramp
    return x

def write(name, x, origin, peak=.48, rms=.10):
    x -= np.mean(x,axis=0)
    x *= min(peak/max(np.max(np.abs(x)),1e-9),rms/max(np.sqrt(np.mean(x*x)),1e-9))
    x = fade(x)
    path=output/(name+'.wav'); sf.write(path,x,rate,subtype='PCM_16')
    # Measure the stored waveform, including PCM rounding, not an intermediate.
    actual,_=sf.read(path)
    row=dict(name=name,file=path.name,seconds=len(x)/rate,
        peak=float(np.max(np.abs(actual))),rmsDb=float(20*np.log10(np.sqrt(np.mean(actual*actual))+1e-12)),
        sources=origin,sha256=hashlib.sha256(path.read_bytes()).hexdigest())
    report[:]=[old for old in report if old['name']!=name];report.append(row)
    return actual

piano,sr=sf.read(source/'JRPG-Piano.mp3',always_2d=True)
if sr!=rate:
    piano=np.stack([np.interp(np.arange(round(len(piano)*rate/sr))/rate,np.arange(len(piano))/sr,c) for c in piano.T],axis=1)
if piano.shape[1]==1:piano=np.repeat(piano,2,axis=1)
music=write('garden-music',piano,[dict(file='JRPG-Piano.mp3',sha256=hashlib.sha256((source/'JRPG-Piano.mp3').read_bytes()).hexdigest())],peak=.65,rms=.12)

# A single second: soft rising air under four bright, gently ringing sparkles.
t=np.arange(rate)/rate
rng=np.random.default_rng(1212)
air=np.convolve(rng.normal(size=rate),np.ones(13)/13,mode='same')
air-=np.convolve(air,np.ones(145)/145,mode='same')
bloom=air*.12*(np.sin(np.pi*t)**2)*np.exp(-((t-.30)/.30)**2)
for onset,hz,amp in [(.08,1046.50,.15),(.23,1318.51,.125),(.40,1567.98,.105),(.58,2093,.08)]:
    u=np.maximum(0,t-onset)
    env=(1-np.exp(-u/.006))*np.exp(-u/.135)*(t>=onset)
    bell=np.sin(2*np.pi*hz*u)+.19*np.sin(2*np.pi*hz*2.756*u)+.065*np.sin(2*np.pi*hz*4.01*u)
    bloom+=bell*amp*env
write('bloom',fade(bloom,end=.075),[dict(file='original DSP design in Tools/refine-audio.py',description='1-second magical synth twinkle and soft airy whoosh')])

def droplet(length, pitch):
    t=np.arange(round(rate*length))/rate
    # A rounded upward liquid chirp, with a tiny second resonance and no click transient.
    hz=pitch+pitch*.9*(1-np.exp(-t/.018))
    phase=2*np.pi*np.cumsum(hz)/rate
    envelope=(1-np.exp(-t/.006))*np.exp(-t/.030)
    return (np.sin(phase)+.12*np.sin(phase*1.98))*envelope
write('ui',droplet(.16,680),[dict(file='original DSP design in Tools/refine-audio.py',description='soft droplet-like UI plip')],peak=.42,rms=.10)
write('undo',droplet(.19,570),[dict(file='original DSP design in Tools/refine-audio.py',description='slightly lower droplet for undo')],peak=.42,rms=.10)

preview=music[:rate*18].copy()*.045
preview[:round(rate*1.4)]*=np.linspace(0,1,round(rate*1.4))[:,None]
for name,at,gain in [('ui',2,.16),('bloom',4,.24),('jump',4.30,.30),('water',8,.23),('undo',10,.16),('bloom',12,.24),('home',15,.25)]:
    x,_=sf.read(output/(name+'.wav'));start=round(at*rate)
    preview[start:start+len(x)]+=x[:,None]*gain
sf.write(output/'mix-preview.wav',fade(preview,end=.15),rate,subtype='PCM_16')
(output/'audio-processing.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps([r for r in report if r['name'] in ['garden-music','bloom','ui','undo']],indent=2))

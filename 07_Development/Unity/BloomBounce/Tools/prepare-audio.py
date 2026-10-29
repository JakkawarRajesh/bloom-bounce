"""Prepare licensed sources for Bloom Bounce. Requires numpy and soundfile.
Usage: python prepare-audio.py SOURCE_FOLDER OUTPUT_FOLDER
Sources: GoodMorning.ogg, bloop.mp3, plup.mp3, extracted Kenney interface/impact.
The output is staged outside Assets, then imported through Unity.
"""
import hashlib
import json
import pathlib
import sys
import numpy as np
import soundfile as sf

source, output = map(pathlib.Path, sys.argv[1:3])
output.mkdir(parents=True, exist_ok=True)
rate = 44100
report = []

def read(name, mono=True):
    data, sr = sf.read(source / name, always_2d=True)
    if sr != rate:
        old = np.arange(len(data)) / sr
        new = np.arange(round(len(data) * rate / sr)) / rate
        data = np.stack([np.interp(new, old, c) for c in data.T], axis=1)
    return data.mean(axis=1) if mono else data

def edge_fade(x, seconds=.004):
    n = min(round(seconds * rate), len(x) // 3)
    ramp = np.linspace(0, 1, n)
    if x.ndim == 2: ramp = ramp[:, None]
    x[:n] *= ramp
    x[-n:] *= ramp[::-1]
    return x

def soft(x):
    # Short smoothing kernel gently removes brittle top-end without a long tail.
    return np.convolve(x, [1/16, 4/16, 6/16, 4/16, 1/16], mode='same')

def fx(name, files, layers):
    parts = [(soft(read(f)) * gain, round(delay * rate)) for f, gain, delay in layers]
    x = np.zeros(max(len(a) + offset for a, offset in parts))
    for a, offset in parts: x[offset:offset+len(a)] += a
    active = np.flatnonzero(np.abs(x) > .0003)
    if len(active): x = x[max(0, active[0]-220):min(len(x), active[-1]+442)]
    x -= np.mean(x)
    x *= min(.55 / max(np.max(np.abs(x)), 1e-6), .12 / max(np.sqrt(np.mean(x*x)), 1e-6), 12)
    x = edge_fade(x)
    write(name, x, files, 'PCM_16')

def write(name, x, files, subtype):
    path = output / (name + ('.ogg' if subtype == 'VORBIS' else '.wav'))
    sf.write(path, x, rate, subtype=subtype)
    report.append(dict(name=name, file=path.name, seconds=round(len(x)/rate, 4),
        peak=round(float(np.max(np.abs(x))), 5), rmsDb=round(float(20*np.log10(np.sqrt(np.mean(x*x))+1e-12)), 2),
        sources=[dict(file=f, sha256=hashlib.sha256((source/f).read_bytes()).hexdigest()) for f in files],
        sha256=hashlib.sha256(path.read_bytes()).hexdigest()))

music = read('GoodMorning.ogg', False)
music *= min(.7 / np.max(np.abs(music)), .1 / np.sqrt(np.mean(music*music)))
music = edge_fade(music, .003)
write('garden-music', music, ['GoodMorning.ogg'], 'PCM_16')

fx('bloom', ['interface/Audio/pluck_001.ogg','interface/Audio/glass_006.ogg'], [('interface/Audio/pluck_001.ogg',1,0),('interface/Audio/glass_006.ogg',.28,.035)])
fx('jump', ['bloop.mp3'], [('bloop.mp3',1,0)])
fx('land', ['impact/Audio/footstep_grass_000.ogg'], [('impact/Audio/footstep_grass_000.ogg',1,0)])
fx('water', ['plup.mp3','interface/Audio/drop_002.ogg'], [('plup.mp3',1,0),('interface/Audio/drop_002.ogg',.25,.06)])
fx('stone', ['impact/Audio/impactWood_light_002.ogg'], [('impact/Audio/impactWood_light_002.ogg',1,0)])
fx('home', ['interface/Audio/confirmation_002.ogg'], [('interface/Audio/confirmation_002.ogg',1,0)])
fx('complete', ['interface/Audio/confirmation_004.ogg'], [('interface/Audio/confirmation_004.ogg',1,0)])
fx('ui', ['interface/Audio/click_003.ogg'], [('interface/Audio/click_003.ogg',1,0)])
fx('undo', ['interface/Audio/back_001.ogg'], [('interface/Audio/back_001.ogg',1,0)])
fx('unavailable', ['interface/Audio/question_001.ogg'], [('interface/Audio/question_001.ogg',1,0)])

# A preview at the actual game's nominal music/effects gains, not full source volume.
preview = music[:rate*18].copy() * .055
preview[:rate] *= np.linspace(0,1,rate)[:,None]
for name, second, gain in [('bloom',3,.24),('jump',3.3,.30),('land',3.65,.12),('water',6,.23),('stone',8,.14),('home',11,.25),('complete',14,.30)]:
    x,_ = sf.read(output/(name+'.wav')); start=round(second*rate)
    preview[start:start+len(x)] += x[:,None]*gain
edge_fade(preview,.1)
sf.write(output/'mix-preview.wav', preview, rate, subtype='PCM_16')
(output/'audio-processing.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf8')
print(json.dumps(report,indent=2))

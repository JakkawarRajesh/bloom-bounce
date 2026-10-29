# Bloom Bounce audio credits and cue map

All downloaded recordings below are supplied under **CC0 1.0** by their publishers. They are bundled locally; the game makes no audio downloads or streaming-service requests. License: https://creativecommons.org/publicdomain/zero/1.0/

## Music

**JRPG Piano** by **Joth**, CC0.
Source: https://opengameart.org/content/jrpg-piano
Original file: `JRPG Piano.mp3`, preserved as `Sources/JRPG-Piano.mp3`.
The publisher describes a slow loop using soft piano. It is the only background recording: no added percussion, pads, synth melody or vocals. The previous Good Morning source is archived but is no longer used in the runtime music asset.

The piano loop is 24.895 seconds. Its prepared waveform peaks at approximately 0.65 with -19.67 dBFS RMS. Runtime music gain is **0.045** (about -26.94 dB), giving approximately **-46.6 dBFS RMS** before further ducking. This is a digital mix level, not a prediction of loudness on a particular phone. Music fades in gently and ducks to 55% of its already-low level during effects/reactions. Muting pauses rather than restarting the track. Unity encodes the music to Vorbis and streams it from the local application data.

## Effects

- **Kenney — Interface Sounds**, CC0: https://kenney.nl/assets/interface-sounds
- **Kenney — Impact Sounds**, CC0: https://kenney.nl/assets/impact-sounds
- **EZduzziteh — Silly Sound Effects**, CC0: https://opengameart.org/content/silly-sound-effects

The active sources and SHA256 hashes are recorded in `Logs/Audio/audio-processing.json`; source recordings are retained in `Sources`. Kenney's original license notices are preserved beside the source folders. `Tools/prepare-audio.py` prepares the original downloaded set; run `Tools/refine-audio.py` afterwards for the current piano and effects revision. The latter creates original synthesized audio: an exactly one-second flower bloom with four rising bright twinkles and soft filtered airy noise, a 160 ms rounded droplet-like button cue, and a 190 ms lower droplet for undo. These three effects contain no downloaded samples. Effects are authored as mono WAV files; Unity's force-to-mono normalization is disabled to preserve the prepared peak levels.

| Game moment | Prepared recording | Source | Timing / mix gain |
|---|---|---|---|
| Flower opens, including intro | bloom | Original synth twinkle + airy whoosh | Start of bloom, 1 second, 0.24 |
| One or both friends hop | jump | EZduzziteh bloop.mp3 | Takeoff, one cue per phase, 0.30 |
| Safe ground landing | land | Kenney footstep_grass_000 | End of hop, 0.12 |
| Pond waters a bud | water | EZduzziteh plup.mp3 + Kenney drop_002 | Ripple animation, 0.23 |
| River drift | water, lower pitch | Same water sources | Start of drift, 0.14 |
| Lily sinks | water, slightly lower pitch | Same water sources | Departure, 0.14 |
| Stone holds a friend | stone | Kenney impactWood_light_002 | Blocked movement phase, 0.14 |
| Friend reaches own home | home | Kenney confirmation_002 | Arrival, 0.25 |
| Both/all friends home | complete | Kenney confirmation_004 | Completion, 0.30 |
| Buttons, close controls, settings toggles and level choice | ui | Original rounded droplet-like plip | Activation, 160 ms, 0.16 |
| Undo | undo | Original lower droplet | Successful undo, 190 ms, 0.16 |
| Thirsty / unavailable bud | unavailable | Kenney question_001 | Gentle cue, at most once per 0.45 seconds, 0.12 |

At most two effect channels play at once. The one-second bloom is protected from movement-cue stealing; a soft landing is omitted when both channels are occupied. Shared pushes use one hop cue, not one per character. Undo, retry, level navigation and pause cancel stale turn audio. Reduced motion keeps a compact nonblocking cue sequence. Sound, Music and Voice retain independent saved switches. The existing original synthesized Pip/Nori vowel reactions remain controlled by Voice and have been reduced to 65% gain.

Unity runtime checks passed all twelve solutions and verified the one-second bloom duration, droplet menu/close cues, real hop/water/stone/lily/current/completion cues, a bounded quiet music gain, throttled invalid-tap audio, immediate independent muting, and component lifecycle. The same run checked independent blinking, sad faces for actual invalid landings by both characters, and expression recovery on undo/retry. Imported PCM peak levels were checked after Unity conversion. Short effects preload; music streams locally. No APK was built for this audio review. Hardware speaker balance remains subject to the user's phone playtest.

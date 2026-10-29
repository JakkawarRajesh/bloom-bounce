BLOOM BOUNCE — EXPLAINED

Finished video: Bloom_Bounce_Explained.mp4
English captions: Bloom_Bounce_English.srt
Resolution: 1920 x 1080, 30 fps
Duration: 4 minutes 6 seconds
Audio: English synthetic narration, original synthesized music and effects.

Double-click the MP4 to watch. It is an ordinary video file and does not require Remotion.

CHAPTERS
00:00  The goal: bring Pip home
00:14  Controls: one tap, one push
00:36  Rules: one use, blocked landings, occupied and distant buds
00:58  Full beginner level: A, B, C
01:40  Mistakes, undo and retry
02:10  Two-creature reasoning: B, C, A
02:52  Permanent collectibles and the miniature garden
03:20  Progression and daily puzzles
03:44  Proposed fair-play model and recap

This is a proposed game concept and an illustrated gameplay walkthrough, not footage of a released mobile game. Collection, progression and monetization screens show the proposed direction. The two demonstrated board solutions are validated against the implemented deterministic rules.

EDITABLE SOURCE
src/: Remotion scene components and the game-rule model
script.json: Narration, chapters and sound cue timing
make_audio.py: Offline Kokoro English narration and synthesized soundtrack
render.cjs: Render the full film or sample frames

The source uses existing resources in D:/youTube_for_hostorical_political/node_modules and the offline Kokoro Python environment in that project. Override BLOOM_DEPENDENCIES and BLOOM_CHROME in render.cjs through environment variables if moving machines.

Commands from this directory:
node render.cjs stills
node render.cjs video

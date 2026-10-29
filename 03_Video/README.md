# Concept film

> Historical concept material, not current gameplay. Git includes editable source/captions for provenance; rendered MP4s, review images and narration outputs remain local and excluded. Unity uses standalone SVGs from `02_Playable_Preview/Validation_12/art` and does not require this film pipeline.

Open [Bloom Bounce Explained](Bloom_Bounce_Film/Bloom_Bounce_Explained.mp4) to watch the completed English film. Captions, narration audio, the timing script and editable Remotion scenes are together in `Bloom_Bounce_Film`.

The video illustrates an earlier rule version. Use the current playable preview for development decisions, particularly distant bud taps and dead-end handling. No new render was needed to organize this project.

## Editing later

See [the original video instructions](Bloom_Bounce_Film/README.txt). Dependencies currently come from `D:/youTube_for_hostorical_political/node_modules`. The packaged render helper writes working files inside its own `.cache` directory, so it does not alter the old Codex render workspace. `BLOOM_WORK_DIR` can override that location; existing `BLOOM_DEPENDENCIES` and `BLOOM_CHROME` overrides remain supported.

Rendering commands belong in `Bloom_Bounce_Film`. The `video` command overwrites the MP4 in that folder, so retain a versioned copy when revising the film. Source and finished media are included; large dependency folders and browser profiles are not part of the project.

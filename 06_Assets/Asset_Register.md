# Asset register

## Current Unity assets

| Asset | Editable source / runtime location | Provenance |
|---|---|---|
| Characters, homes and terrain | `Validation_12/art` SVGs → Unity `Assets/Resources/Art` TextAssets | See [art lineage](../02_Playable_Preview/Validation_12/art/README.md) |
| Flowers | Browser markup in `play-ui.js` / `play-template.html` → same Unity Art folder | Project compositions |
| Faces | Unity `Tools/export-expressions.cjs` → Art TextAssets | Derived from approved Pip/Nori |
| Launcher | Unity `Tools/AppIcon` → `Assets/Branding` | Existing Pip plus project vector composition |
| Music and effects | Unity `Tools/Audio/Sources` / audio scripts → `Assets/Resources/Audio` | [Sources, licenses and cue map](../07_Development/Unity/BloomBounce/Tools/Audio/CREDITS.md); Kenney notices retained |
| Cute voices | Unity `GardenFeedback.cs` | Procedural character reactions |

The following is the earlier concept-media inventory. Rendered films, narration outputs and reference screenshots stay local, outside the Git handoff and shipping Unity assets.

Existing media stays beside the source that uses it, avoiding duplicate copies.

| Asset group | Location | Current status |
|---|---|---|
| Playable creatures, flowers, homes and board | `02_Playable_Preview/bloom-bounce-play.html` | CSS/markup artwork in the demonstration |
| Film illustrations and animated scenes | `03_Video/Bloom_Bounce_Film/src` | Editable concept-film source |
| English narration and soundtrack | `03_Video/Bloom_Bounce_Film/public/audio` | Existing generated audio; provenance described in the film README |
| Narration text and timing | `03_Video/Bloom_Bounce_Film/script.json` | Editable film script |
| Captions | `03_Video/Bloom_Bounce_Film/Bloom_Bounce_English.srt` | Finished English subtitles |
| Finished film | `03_Video/Bloom_Bounce_Film/Bloom_Bounce_Explained.mp4` | Review and sharing copy |
| Film review frames | `03_Video/Review_Frames` | Existing scene samples and frames from the finished export |
| User-provided reference screenshots | `06_Assets/Reference_Images` | Bird/thread example, cat reasoning example and earlier playback issue; design references, not shipping artwork |

Before shipping, record the creator/source, license, permitted use, attribution and modifications for each production asset, font, sound and dependency. Inclusion in this project is not evidence of completed license clearance.

Place future standalone artwork, sprites and sound effects in subfolders here and update this register. Keep source files as well as optimized exports.

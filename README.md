# Bloom Bounce

**A mobile garden puzzle: bloom flowers in the right order to bring Pip and Nori to their own homes.**

Developed by **Rajesh Jakkawar**. The same credit appears at the bottom of the in-game Settings panel.

This repository contains the native Unity game, all 12 gardens, editable artwork and audio sources, an independent JavaScript rules reference, and design history. It is a source handoff for another developer, not an Android release download.

| Project fact | Current value |
|---|---|
| Engine | Unity **6000.3.25f1**; see `ProjectVersion.txt` |
| Unity folder to open | `07_Development/Unity/BloomBounce` |
| Main scene | `Assets/Scenes/BloomGarden.unity` inside the Unity folder |
| Runtime | C#, Unity UI Toolkit; portrait, touch-first, offline gameplay |
| Content | 12 gardens; rules v5; puzzle revision 4 |
| Mobile targets | Android ARM64 / IL2CPP, Android 8+; iOS 15+ / IL2CPP |
| Package ID | `com.bloombounce.garden` (provisional) |
| Configured version | 0.1.2, Android version code 3 |
| Release status | An earlier Android development APK exists locally. Latest source changes are **not packaged**. iOS and physical-device verification remain outstanding. |
| Services | No game account, cloud save, ads, purchases or analytics integration |

## Contents

- [Open and play](#open-and-play)
- [Source of truth](#source-of-truth)
- [Repository and Unity folder maps](#folder-structure)
- [Rules and level progression](#game-rules)
- [Architecture and turn lifecycle](#architecture)
- [Saved progress and replay](#saved-progress-and-replay)
- [How to modify the game](#how-to-change-the-game)
- [Assets and authoring tools](#assets-and-audio)
- [Verification](#verification)
- [Android and iOS builds](#mobile-builds)
- [Optional Unity MCP](#optional-unity-mcp)
- [Troubleshooting and handoff boundaries](#troubleshooting)

## Open and play

1. Clone the **whole repository**. Keep its relative folder structure: Unity authoring tools read the sibling browser reference and SVG sources.
2. Install Unity Hub and Unity **6000.3.25f1**. For Android builds install that Editor's **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** modules. Git must be available for the pinned Editor package.
3. In Unity Hub choose **Add → Add project from disk**, selecting `07_Development/Unity/BloomBounce`, not the repository root.
4. Let import and compilation finish. First import needs network access for Unity packages and the pinned MCP package.
5. Open `Assets/Scenes/BloomGarden.unity`. If setup is needed, stop Play mode and run **Bloom Bounce → 1. Prepare mobile project**.
6. Select a portrait Game view such as **390 × 844**, use **Fit**, and press Play. Tap a usable flower next to a friend.
7. Gear opens Settings, the centered level number opens the level chooser, and the info button explains the level. Undo, Hint and Retry are below the board.

Node.js, Python, an MCP server and a browser are optional authoring/Editor automation tools, not game runtime requirements. Generated textures, audio, levels and verification fixtures are included.

**Prepare reapplies project settings:** `MobileBuild.Prepare()` sets version, identifiers, orientation, icons, splash, platforms and the scene list. Change that method when changing those values permanently; a later prepare/build overwrites Inspector-only edits.

## Source of truth

| Area | Authoritative files |
|---|---|
| Mobile rules and saves | Unity `Assets/Scripts/Core` and `Assets/Scripts/Runtime` |
| Mobile UI and animation | `BloomGame.cs`, presentation classes and `Assets/Resources/Game.uss` |
| Current board authoring | `02_Playable_Preview/Validation_12/levels.json` |
| Shipped board data | Unity `Assets/Resources/Levels.json`, generated from the browser catalog |
| Independent rules reference | `02_Playable_Preview/Validation_12/rules.js`; C# rules must match it |
| Level design rationale | [12-level rules and reasoning](01_Game_Design/Validation_12_Rules_and_Level_Review.md) |
| Developer entry point | This README, then [Unity operational notes](07_Development/Unity/BloomBounce/README.md) |

The four-garden preview, concept film, original audit and 17 October development plan are **historical**. They do not override the current native game. Browser saves and older completion cards are not the specification for current mobile progression.

## Folder structure

```text
Bloom-Bounce/
├── README.md                         Developer guide
├── .gitignore / .gitattributes       Source boundaries and file handling
├── Bloom_Bounce.code-workspace       Optional editor workspace
├── 01_Game_Design/                   Rules, level reasoning, earlier proposals
├── 02_Playable_Preview/
│   ├── index.html / bloom-bounce-play.html   Historical four-garden prototype
│   └── Validation_12/
│       ├── levels.json / rules.js    Current boards and independent rules engine
│       ├── campaign.js / session.js Browser-only progress management
│       ├── play-ui.js / play-template.html / build.cjs
│       ├── art/                     Editable character, home and terrain SVGs
│       ├── design/                  Selected layouts and old board revisions
│       ├── verify*.cjs              Rule, UI, flow and campaign checks
│       └── reasoning-audit.cjs       Reasoning and terrain-dependency analysis
├── 03_Video/                        Historical concept-film source and captions
├── 04_Development_Checklist/         Earlier audits; check each document's date
├── 05_Research/                     Design comparisons and exploration
├── 06_Assets/Asset_Register.md       Asset locations and provenance
├── 07_Development/
│   ├── Developer_Handoff.md / Development_Plan.md   Historical context
│   └── Unity/BloomBounce/           Actual Unity project; detailed map below
└── 08_Project_Notes/                 Decisions and project history
```

Excluded from Git: Unity caches, `Logs`, `UserSettings`, `.utmp`, generated builds, player saves, signing credentials, recovery scenes, dependency caches, private reference screenshots, archived prototypes and rendered film/audio outputs. These may remain on the original workstation. Concept-film source remains for artwork provenance; its old rendering pipeline and omitted media are not required by Unity.

```text
07_Development/Unity/BloomBounce/
├── Assets/
│   ├── Branding/                    Generated launcher PNGs and monochrome mask
│   ├── Editor/
│   │   ├── Fixtures/reference.json   Browser oracle: state/event hashes and solutions
│   │   ├── MobileBuild.cs           Preparation, verification and build menus
│   │   ├── NativeVerification.cs    Core, campaign, save, art and regression checks
│   │   ├── MobileIcons.cs           Icon slots and adaptive/monochrome resources
│   │   ├── MobileLaunchTheme.cs     Native Android startup branding
│   │   ├── GardenAudioImport.cs     Audio import settings
│   │   └── LocalMcpConnection.cs    Editor-only bridge connection
│   ├── Resources/
│   │   ├── Levels.json              Level catalog used by the player
│   │   ├── Game.uss / BloomTheme.tss UI Toolkit styling and theme
│   │   ├── Art/*.txt                Base64 PNG TextAssets, including face variants
│   │   └── Audio/*.wav              Prepared local music and effects
│   ├── Scenes/BloomGarden.unity     Camera, AudioListener and BloomGame component
│   └── Scripts/
│       ├── Core/                    Models.cs, Rules.cs (also Solver), Campaign.cs
│       └── Runtime/                 UI, animation, audio, saves and runtime checks
├── Packages/                        manifest.json and packages-lock.json
├── ProjectSettings/                 Unity settings and Editor version
├── Tools/
│   ├── export-reference.cjs          Levels and independent expected-result fixture
│   ├── export-art.cjs               SVG/flower rendering to base64 PNG assets
│   ├── export-expressions.cjs       Blink and sad face variants
│   ├── export-app-icons.cjs         Launcher PNGs from vector artwork
│   ├── AppIcon/                     Editable SVGs and icon notes
│   ├── prepare-audio.py / refine-audio.py
│   └── Audio/                       Credits, original recordings and license notices
├── Build-Mobile.ps1 / Build-iOS.sh  Batch entry points
├── Start-UnityMcp.ps1               Optional pinned local server launcher
└── README.md                        Platform and preview operational notes
```

Commit **every asset's `.meta` file** with its asset. Unity uses the GUID to retain references. The gameplay UI is constructed in C#; there is no board prefab, UXML layout or Canvas hierarchy to edit.

## Game rules

Coordinates are zero-based: `(0,0)` is top-left; x increases right, y increases down. Adjacency means one orthogonal tile, never diagonal.

| Piece | Behavior and purpose |
|---|---|
| Pip and Nori | Same movement rules, different named homes and art. One cannot enter the other's home. Rescued friends stop moving. |
| Bud / flower | An unused, unoccupied bud blooms only beside an active friend. It pushes every adjacent active friend one tile directly away, simultaneously, then becomes an impassable open flower. Distant taps do not consume it. |
| Thirsty bud | Requires watering from its named pond. Letters identify buds for water links, hints, moves and debugging; they are not a required alphabetical order. |
| Pond | Uncovered water is unsafe. Blooming next to it waters its named thirsty bud, even if a rock stops movement. Safely entering its lily also waters that link. Watering persists for the attempt. |
| Rock | Stops movement into its tile and holds the friend in place. The bloom still happens, allowing useful watering while staying put. |
| Lily | Makes its pond tile safe while intact. It sinks when a friend leaves, so the crossing cannot be reused. |
| Current | After the push, each active friend on an arrow drifts one tile. One drift phase per valid bloom; a second arrow does not immediately chain. |
| Home | Accepts only its matching friend. Bringing everyone home awards the level's charm once. |

Leaving the garden, uncovered water, open flowers, a foreign home, collisions or head-on crossings fail the attempt. No usable buds also means failure. Some physically safe choices leave no winning route without immediately failing: **Check my route** uses the solver to explain recovery. Undo/Retry are free and there is no timer.

### Level progression

Ponds begin at 2, the second friend at 3, rocks at 4, lilies at 7, currents at 10. Introduced terrain remains in later gardens. Tests check required terrain and each pond link affect solvability; actual difficulty still needs human playtesting.

| Level | Garden | Main reasoning focus | Board | Shortest solution |
|---|---|---|---|---|
| 1 | A flower for later | Preserve a later push while changing direction | 4×4 | 3 blooms |
| 2 | The useful detour | Water access and a useful detour | 4×4 | 4 |
| 3 | Make room for two | Clear space and coordinate a shared push | 5×5 | 4 |
| 4 | A place to pause | Hold one friend during preparation | 5×5 | 4 |
| 5 | A reason to stay | A rock-blocked push can still water a bud | 5×5 | 5 |
| 6 | Help before goodbye | Prepare the other friend's exit before leaving | 5×5 | 5 |
| 7 | Wait on the water | Time a one-use lily departure | 5×5 | 5 |
| 8 | Two different routes | Coordinate ground and lily routes | 5×5 | 6 |
| 9 | One ripple leads to another | Chain two separate pond dependencies | 5×5 | 7 |
| 10 | Around the river bend | Prepare a landing before current drift | 5×5 | 6 |
| 11 | Ready for the current | Two water links and two-arrow timing | 5×5 | 6 |
| 12 | Both paths home | Combine shared pushes, river and lily planning | 5×5 | 9 |

These are developer metrics, not difficulty promises. Solution paths live in the verification fixture/design review; keep them out of the player's initial explanation.

## Architecture

```text
Resources/Levels.json + SaveStore.Load()
                 ↓
             Campaign
     move history + permanent rewards
                 ↓
       Rules.Replay / Rules.Step ← Solver
                 ↓
     GameState + TurnEvent[] + Frame[]
                 ↓
   BloomGame → save → presentation + audio
                 ↓
       celebration → automatic next level
```

| File | Responsibility / usual reasons to edit |
|---|---|
| `Core/Models.cs` | Serializable levels, points, buds, ponds, currents, pets, states, events, phase snapshots and solutions. |
| `Core/Rules.cs` | Pure validation, usability, movement, watering, failure, replay and state keys. Contains the memoized `Solver` too. |
| `Core/Campaign.cs` | Histories, hints, completion records, selection, cold-launch resume, settings migrations and route recovery. |
| `Runtime/BloomGame.cs` | Entry MonoBehaviour; loads data, builds UI, handles input, saves committed moves, animates turns, dialogs and app lifecycle. `ShowOptions()` contains the developer credit. |
| `Runtime/SaveStore.cs` | Alternating checksummed JSON files and recovery. |
| `Runtime/ArtBank.cs` | Decodes base64 PNGs once and caches Unity textures. |
| `Runtime/PetFace.cs` | Independent blinks, sad expressions and reduced-motion handling. |
| `Runtime/BloomIntro.cs` | Branded Pip/flower welcome, about 2.8 seconds, tap to skip. |
| `Runtime/BloomCelebration.cs` | Original Pip's happy hops and sparkles behind him, no card. |
| `Runtime/GardenFeedback.cs` | Quiet piano, effects, synthesized voices, switches and haptics. |
| `Runtime/GardenIcon.cs` | Vector navigation/settings icons. |
| `Runtime/LevelGuide.cs` | Level-specific learning focus and rule cards. |
| `Runtime/RuntimeSmoke.cs` | Opt-in integration checks, screenshots and layout probes; not normal gameplay. |

### One turn, in order

1. `Rules.Usable` rejects unavailable taps without recording them.
2. `Rules.Step` clones the state, marks the bud used, and waters links next to the bloom.
3. It resolves simultaneous pushes, rock stops, lily departures, landing failures, safe pond-entry watering and own-home arrivals.
4. If successful, it resolves one current drift with the same landing checks.
5. It decides won/playing/failed and returns events/phase snapshots. The input remains unchanged.
6. `Campaign.Play` records the bud ID and permanent charm. `BloomGame` saves **before** animation, then presents the committed result and audio.

Keep rules out of animation callbacks. Undo, Retry, navigation and pause can interrupt presentation without corrupting the committed move. The solver uses the same C# rules; verification compares them with an independent JavaScript oracle. Search is bounded at 100,000 memoized states; larger content needs performance review.

### Screen and completion flow

The UI uses a 390×844 reference, width scaling, safe-area insets, fixed header/controls and a board sized from **both** available width and height. Gameplay has no scroll container. Long rules/settings dialogs can scroll internally on short screens.

After a win, Pip hops twice over the dimmed garden with sparkles behind him. After **2.3 seconds of foreground celebration time**, levels 1–11 advance automatically. Level 12 stays complete and offers All levels. Next advances immediately; Undo, Retry or choosing a level cancels the pending transition. Dialogs, backgrounding and focus loss pause the countdown. Less motion shows a still Pip/star display for the same interval. Preserve the approved Pip, Nori and home illustrations when changing layout.

## Saved progress and replay

`SaveStore` writes to `Application.persistentDataPath`, outside the repository. Alternating `progress-0.json` / `progress-1.json` envelopes contain a sequence, serialized payload and SHA-256 checksum. Writes flush to disk; loading selects the newest valid supported slot. A damaged newest slot can fall back to the prior one. Checksums detect corruption; they are not encryption or anti-cheat.

| Saved field | Meaning |
|---|---|
| `schema` | Format version, currently 1 |
| `active` | Selected level's zero-based index |
| `earned` | Permanent completed level IDs / charms |
| `progress[]` | Level ID, puzzle revision, move IDs and hint stage |
| `settingsVersion` | Settings migration marker, currently 1 after normalization |
| `music`, `sound`, `voice`, `vibration`, `reducedMotion` | Independent preferences |

- Saves occur after moves, settings/navigation changes and pause/focus/exit. Wins save before celebration.
- Cold launch opens the **first unfinished level**. Completing 1–3 then closing during the third celebration reopens at 4 with three charms retained. Existing moves on that unfinished level resume.
- Selecting a completed level starts its original board with zero moves/reset hints. Its badge/charm remain. Undo and Retry never revoke earned charms.
- The chooser shows completion count, Completed labels, Play/Continue/Replay and Continue journey when relevant. All levels are selectable for playtesting; no unlock gate exists.
- With all 12 complete, cold launch starts a fresh replay of the last selected garden, preserving all completions.
- Changing a puzzle's `revision` resets its incompatible history while retaining completion. Invalid histories/unknown IDs are normalized. Unsupported schemas currently start fresh: future format changes need explicit migration.
- Editor/Android/iOS saves are separate; no account sync or uninstall recovery feature exists. Package/company changes can affect update identity or save location. Test with isolated copies, never by editing a player's live save.

## How to change the game

### Edit a level or add content

1. Edit `02_Playable_Preview/Validation_12/levels.json`. Preserve IDs; increment that level's `revision` when geometry, rules or bud IDs change.
2. Update corresponding inputs in `design/reasoning-selected.json`, `design/reasoning-layouts.cjs` or `review-reasoning.cjs` if regenerating boards. The generator can overwrite hand edits.
3. From the repository root run `node 02_Playable_Preview/Validation_12/verify.cjs` and `node 02_Playable_Preview/Validation_12/reasoning-audit.cjs`.
4. Run `node 07_Development/Unity/BloomBounce/Tools/export-reference.cjs`. Commit **both** regenerated native `Levels.json` and `Fixtures/reference.json`.
5. Update `LevelGuide.cs`, introductions/hints, the design review and level table. Run native/runtime checks. Current fixtures/checks and some help text assume 12 levels; review them when expanding content.

Level fields: `id` (stable string), `number`, `revision`, `name`, `size` (3–6), `intro`, `lesson`, `charm`, `hints`, and arrays `buds`, `pets`, `rocks`, `ponds`, `lilies`, `currents`. Bud: `{id,x,y,thirsty}`. Pet: `{id,x,y,home:{x,y}}`. Pond: `{x,y,waters:<bud ID>}`. Current: `{x,y,dir}` where dir is `up/right/down/left`. Rocks/lilies: `{x,y}`. Keep empty arrays present. Native JSON wraps the catalog as `{ "levels": [...] }`.

Validation checks bounds, distinct IDs/positions, homes on free ground, water targets, lilies on ponds and legal starts. Also prove a solution exists, inspect tempting wrong choices and remove each required feature in a test to ensure it matters.

### Change rules

Update `Core/Rules.cs` and independent `Validation_12/rules.js` deliberately, then regenerate fixtures. Add regression scenarios for actual behavior changes. Update revisions, help and compatibility as needed. Do not alter expected hashes merely to conceal mismatches. Review simultaneous movement, foreign homes, watering, lily departure, current timing and undo.

### Change UI, effects or settings

- Layout/text: `BloomGame.cs` plus `Game.uss`; icons: `GardenIcon.cs`; info cards: `LevelGuide.cs`.
- Completion: `BloomCelebration.cs` plus `BloomGame` progression/cancellation. Preserve no-card flow and pause handling.
- Intro: `BloomIntro.cs`; native startup: `MobileLaunchTheme.cs`; launcher icons: `Tools/AppIcon`, `export-app-icons.cjs`, `MobileIcons.cs`.
- Attribution: `BloomGame.ShowOptions()`, element `developer-credit`, stylesheet class `settings-credit`.
- New settings: update `SaveData`, migrate preferences in `Campaign`, add the control and apply it to the subsystem. Keep muting immediate and independent.

## Assets and audio

Editable illustrations are in `Validation_12/art`. Rendered 512px PNGs are base64 TextAssets in `Resources/Art`, decoded/cached by `ArtBank`. Do not change resource keys without changing callers. Exporters render existing vectors; no image-generation service is needed.

**Approved presentation:** preserve Pip, Nori and their homes; quiet piano-only music; one-second magical bloom; soft droplet buttons; cute reactions; blinking/sad faces; no scrolling to reach gameplay controls.

Music is **JRPG Piano by Joth (CC0)** at **0.045 gain**, fading in and ducking to 55% during cues. Bloom is an original one-second synth twinkle/airy whoosh; UI/undo are original 160/190ms droplet cues. Effects cover jump, landing, water, stone, lily, current, home and completion. Voice uses synthesized Pip/Nori reactions. Music, Sound, Voice and Vibration are separate switches. Less motion reduces decoration while retaining useful state feedback.

See [audio sources, licenses and cue map](07_Development/Unity/BloomBounce/Tools/Audio/CREDITS.md), [art provenance](02_Playable_Preview/Validation_12/art/README.md), [asset register](06_Assets/Asset_Register.md) and [launcher notes](07_Development/Unity/BloomBounce/Tools/AppIcon/README.md). Original recordings and Kenney license notices are retained. No open-source license for the game's own code/art has been selected; the developer credit does not replace third-party licenses.

### Optional authoring dependencies

Core JS checks/export need only Node.js built-ins. Raster export and browser UI tests also need Playwright/Chromium. Scripts accept `BLOOM_PLAYWRIGHT_PATH` and `BLOOM_CHROMIUM_PATH`; legacy defaults refer to the original workstation, so **set both on another machine**. From repository root in PowerShell:

```powershell
npm install --prefix .authoring --no-save playwright@1.62.1
node .authoring/node_modules/playwright/cli.js install chromium
$env:BLOOM_PLAYWRIGHT_PATH = (Resolve-Path '.authoring/node_modules/playwright').Path
$env:BLOOM_CHROMIUM_PATH = (node -p "require(process.env.BLOOM_PLAYWRIGHT_PATH).chromium.executablePath()").Trim()
node 07_Development/Unity/BloomBounce/Tools/export-art.cjs
node 07_Development/Unity/BloomBounce/Tools/export-expressions.cjs
node 07_Development/Unity/BloomBounce/Tools/export-app-icons.cjs
```

On Mac/Linux use the same Node commands and `export` variables with absolute paths. Import and visually review outputs before committing. Expressions also produce previews in `Logs/Expressions`.

Audio preparation needs Python 3, NumPy and SoundFile. From the Unity folder, using an appropriate Python environment:

```text
python -m pip install numpy soundfile
python Tools/prepare-audio.py Tools/Audio/Sources Logs/Audio
python Tools/refine-audio.py Tools/Audio/Sources Logs/Audio
```

Run **both in that order**: the second replaces old music/effects with current piano/bloom/droplets. They stage WAVs and metadata in the output folder. Review, then copy intended WAVs into `Assets/Resources/Audio`, preserving `.meta` files. `GardenAudioImport.cs` applies import settings. Regeneration is optional; committed WAVs suffice to play/build.

## Verification

Stop Play mode before prepare/build/runtime-check menus. Do not press Play/Stop or edit scripts during automated checks.

| Check | Run | Establishes |
|---|---|---|
| Browser rules/boards | `node 02_Playable_Preview/Validation_12/verify.cjs` | Reachable states, solutions, terrain necessity and regressions |
| Reasoning | `node 02_Playable_Preview/Validation_12/reasoning-audit.cjs` | Choice/dead-end and dependency analysis |
| Native parity | **Bloom Bounce → 2. Verify native gameplay** | 2,216 reference inputs, 496 changed transitions, 12 solutions, own homes, order independence, required terrain, saves/recovery |
| Editor gameplay | **Bloom Bounce → 6. Run isolated runtime checks** | 12 solutions, controls, layout, audio, intro, celebration, transitions, save/reopen/replay and lifecycle |

Outputs are `Logs/native-verification.json` and `Logs/RuntimeSmoke/runtime-report.json` plus screenshots. Runtime checks use an isolated temporary save, preserve normal player progress and stop Play on completion. Test-only foreground simulation keeps the harness reliable when another app has focus. The optional Windows verification player accepts `--bloom-smoke --bloom-output <absolute-folder>` in an Editor/development build.

Full gameplay baseline **29 October 2026**: native passed at 11:45:41 UTC (2,216 inputs / 496 transitions); 12-level runtime passed at 11:52:37 UTC with no console errors/warnings. Checks cover **360×640, 390×844, 430×932**, simulated safe insets, picking, reduced motion, pause/focus, audio, expressions, completion/replay and disk-backed resume after three levels. Local logs are regenerated evidence, not committed artifacts. Settings attribution is a later presentation-only change checked in the live Editor.

Run focused checks for the changed subsystem; rules, content, progression or lifecycle changes require native and full runtime verification. Editor success does not establish physical phone audio, haptics, touch accuracy, thermal performance or iOS signing.

## Mobile builds

No new APK is part of this repository setup. The original workstation's 0.1.2 APK predates recent UI/audio/save-flow changes. Build explicitly when a new playtest is requested; do not present the old APK as current source.

### Android

With Android modules installed, stop Play and choose **Bloom Bounce → 3. Build Android playtest APK**. It prepares the project and verifies native rules before producing `Builds/Android/BloomBounce.apk`.

Or **close this Unity project** before batch invocation from its folder:

```powershell
.\Build-Mobile.ps1 -Target Verify
.\Build-Mobile.ps1 -Target Android
# If the Editor lives elsewhere:
.\Build-Mobile.ps1 -Target Android -UnityEditor 'C:\path\to\Unity.exe'
```

Targets accepted: `Prepare`, `Verify`, `Android`, `iOS`, `DesktopVerification`. Android uses ARM64, IL2CPP, low stripping, minimum API 26 and configured target API 36. Clean builds may download Gradle/package dependencies. Current commands create a **development APK**, not a store-ready signed AAB, and do not install it on a device.

For a store release, choose the release-owned identifier, bump version/code in `MobileBuild.cs`, configure signing outside Git, select release settings/AAB and verify the store's then-current requirements. Keep signing keys/passwords out of source control.

### iOS

Use a Mac with this Unity version, iOS Build Support and Xcode. Run `sh Build-iOS.sh` or **Bloom Bounce → 4. Export iOS Xcode project**. Set `UNITY_EDITOR` for a custom Editor location. Open `Builds/iOS/Unity-iPhone.xcodeproj`, select a team/device and compile/sign in Xcode. Current minimum is iOS 15. This workflow is **not yet verified** on Mac/iPhone.

### Identity and launch assets

`MobileBuild.cs` centralizes versions, IDs, platform settings, orientation, scene list and splash. `MobileIcons.cs` assigns custom legacy/adaptive/round icons and monochrome resources. `MobileLaunchTheme.cs` handles native Android launch colors/art; `BloomIntro.cs` starts with Unity's first UI. Attribution is a UI label: changing company/product merely to add it could relocate desktop save data.

## Optional Unity MCP

The manifest pins [CoplayDev MCP for Unity](https://github.com/CoplayDev/unity-mcp) **v10.3.0**. Matching optional Python server: `mcpforunityserver==10.3.0`. Editor integration is excluded from mobile players.

1. Install `uv`/`uvx` and Python 3.10+ if using the bridge.
2. Run `./Start-UnityMcp.ps1` in the Unity folder on Windows. It binds to **127.0.0.1:8080**, reuses/launches a hidden local server and logs to `Logs/McpServer`.
3. In this Unity Editor choose **Bloom Bounce → Connect local Unity MCP**, or **Window → MCP for Unity → Toggle MCP Window**.
4. Point the client at `http://127.0.0.1:8080/mcp` and verify the project path before edits.

The Editor attempts one connection per session but never launches a server itself. Offline MCP does not prevent gameplay. To remove it entirely, remove both its manifest dependency **and** `Assets/Editor/LocalMcpConnection.cs`/`.meta`, which reference it, then let Unity resolve the lockfile. Keep the automation endpoint local.

## Troubleshooting

| Symptom | Check |
|---|---|
| Missing Bloom Bounce menu | Open the nested Unity folder, wait for compilation and inspect Console errors. |
| Git package fails to import | Git on PATH, network access and pinned package availability. Avoid upgrading unrelated packages during a fix. |
| MCP offline warning | Start optional server or remove integration as above; separate from player gameplay. |
| Editor game looks huge | Set portrait Game view and Fit; Editor zoom differs from phone layout. |
| Board/controls overflow | `ResizeBoard`, `ApplySafeArea`, USS flex sizing at 360×640 with insets. Do not add page scrolling. |
| Art exporter cannot find Playwright | Set both environment variables and preserve repository hierarchy. |
| Native level changes missing | Run `export-reference.cjs` and commit catalog plus fixture. |
| Replay starts solved | Route selection through `Campaign.Select`; completion is separate from the current attempt. |
| Save does not resume | Check persistent path, identity, schema and revision; inspect copies of both slots. |
| Batch project lock | Close the Editor project first or use its menu. |
| Music unexpectedly changed | Check `garden-music.wav`, gain and second audio pass; do not restore archived GoodMorning. |

### Handoff boundaries

This is a working 12-level development project, not a completed commercial release. Remaining work includes physical Android/iOS checks, phone audio/haptics/safe areas, signing/distribution, profiling and human difficulty feedback. No CI pipeline is configured; run the documented local checks. Text lives in C#/JSON, not a localization system. More characters/levels, cloud saves, analytics or monetization need separate design and implementation.

For a change: locate the authoritative source, preserve approved art/flow, keep rules deterministic, update explanations and revisions, run relevant checks, inspect the mobile layout and record remaining device limitations. Keep generated builds and credentials out of commits.

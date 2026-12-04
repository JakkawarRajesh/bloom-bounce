# Archived README snapshot

Historical context only. Current implementation guidance is in the [repository README](../README.md). Statements about old builds and missing features below describe their original dates.

# Bloom Bounce

**A mobile garden puzzle: bloom flowers in the right order to bring Pip and friends to their own homes.**

Developed by **Rajesh Jakkawar**. The same credit appears at the bottom of the in-game Settings panel.

**4 December source audit — icons and Garden IQ:** Android gains sad Pip after more than 48 hours away, restores the local-time scene on return, refreshes during long sessions and removes the fixed round-icon override. Garden IQ keeps its first-attempt 0–100 gameplay rubric, excludes damaged statistics and checkpoints active time locally. It is not a measured personal IQ. All 24 core levels, ten runtime suites and local cloud/security tests passed. See the [feature audit](../../07_Development/Unity/BloomBounce/FEATURE_AUDIT_2026-12-04.md) for verification and device limits. No APK is created by this work.

**4 December source update — simpler sign-in:** After the intro, players can continue with Google, Facebook or as a guest. The entry screen has no email/password fields. Google is configured in Firebase for the Android playtest certificate; returning account holders skip sign-in, while guest saves remain local and can be imported by choice. These source changes are not in APK 0.1.9. See [authentication setup](../../07_Development/Backend/AUTHENTICATION_LAUNCH.md) for native-phone and Meta launch limitations.

**19 November — Android playtest 0.1.9:** The latest APK includes account controls, per-account offline saves, conflict-aware cloud syncing, player-ID challenges, the recent mobile UI fixes and screen-awake behavior. Firebase rules/indexes are deployed and Meta Android registration is saved for the current test-signing certificate. Email and cloud-save flows passed emulator checks; physical-phone authentication and restoration remain pending. Facebook is limited to app-role testers while the Meta app is unpublished. See the [backend handoff](../../07_Development/Backend/README.md).

**Current source, 12 November 2026.** Tap the arrow beside the level number to choose a garden. On short phones, the list scrolls while Replay, Challenge a friend and Continue journey stay in view when available. The flower and charm count share a vertical center. Settings has clearer On/Off labels and a visible scroll indicator, and dialogs keep their controls inside the phone’s safe area. These changes follow Android playtest 0.1.8.

The Unity Editor portrait audit passed all 24 boards at **320×568, 360×640, 390×844 and 430×932**. It checked touch targets, board text, the charm counter, the earned-card flip, Settings, the level chooser, Garden IQ, level info, friend challenges and reminders with simulated cutouts. Physical-phone verification is pending. [Run the portrait audit](../../07_Development/Unity/BloomBounce/README.md#portrait-ui-audit)

**Character cards and Garden IQ.** The Cards button beside Settings opens the earned collection. Each character’s first arrival at their own home awards a pocket-sized, two-sided illustrated card. The reveal pauses play until dismissed. Friends and memories appear in the album as they are earned. The Garden IQ badge beside level info opens a short explanation of the local, first-try puzzle rating. The earlier Puzzle Mastery reports in `Logs/MasteryVerification` cover the previous design.

The 11 November 2026 Unity playtest passed all 24 gardens and checked the card collection and rating at 360×640, 390×844 and 430×932. On Level 13, Mallow’s reveal appeared with one of two friends home. Restarting there recorded 50, which survived the subsequent win. Local reports and screenshots are in `07_Development/Unity/BloomBounce/Logs/GardenIQVerification`. Physical Android testing is pending.

This repository contains the native Unity game, all 24 gardens, editable artwork and audio sources, an independent JavaScript rules reference, and design history. It is a source handoff for another developer, not an Android release download.

**9 November source update — full Unity testing passed:** honey jars no longer need water, and roses open halfway then fully. The approved full pass found and corrected a level-17 difficulty dip by linking its pond to flower I. See [rose and pond change notes](../../01_Game_Design/Rose_and_Pond_Update.md) for affected levels, save compatibility and verification. All 24 levels passed at three phone sizes; 135,803 native inputs matched the reference. No new APK was built. Collect future changes before asking about another full testing pass, as Rajesh requested. Older reports below describe earlier source.

| Project fact | Current value |
|---|---|
| Engine | Unity **6000.3.25f1**; see `ProjectVersion.txt` |
| Unity folder to open | `07_Development/Unity/BloomBounce` |
| Main scene | `Assets/Scenes/BloomGarden.unity` inside the Unity folder |
| Runtime | C#, Unity UI Toolkit; portrait, touch-first, offline gameplay |
| Content | 24 gardens; source rules v7; levels 1-12 revision 4; levels 17 and 21-24 revision 2; remaining chapter-two gardens revision 1 |
| Mobile targets | Android ARM64 / IL2CPP, Android 8+; iOS 15+ / IL2CPP |
| Package ID | `com.bloombounce.garden` (provisional) |
| Configured version | 0.1.9, Android version code 10 |
| Expansion build | All 24 levels included in Android 0.1.9. |
| Latest local APK | `Builds/Android/BloomBounce-0.1.9.apk` inside the Unity project, 34,811,379 bytes. Verified on 19 November 2026 with the same signing certificate as 0.1.8. [Build an APK from this checkout](#android) |
| Packaged UI fixes | Animated title, locked vertical picker, direct lightbulb hints, time-based Pip icons, larger pieces and short hold explanations |
| Recent game artwork | Honey pots, visible occupied/thirsty buds, clearer leaf switches/gates, detailed flower unfurling, Nori through level 12 and Mallow from level 13 |
| Included in APK 0.1.8 | Homecoming character cards, first-attempt Garden IQ, Noto Sans, water-independent honey pots and two-stage roses. |
| Services | Email accounts/cloud saves and Android Facebook test integration; no ads or purchases; SDK analytics collection disabled |

APK 0.1.9 SHA-256: `259e8f1d24317370de7093d1435b92c04187c70b63da46220efd45081ac53b42`. Native verification passed 135,803 inputs and 19,393 transitions across all 24 gardens, plus expansion, progression and social checks. Package checks passed signature/update compatibility, ARM64/IL2CPP, API levels, ZIP alignment, native Firebase libraries, production client configuration, disabled debugging/analytics, absent advertising permissions, launcher aliases and exclusion of Editor emulator code. Reports are in `07_Development/Unity/BloomBounce/Logs/Android019Verification`; phone testing is still required. Install over the existing app to preserve its local data.

## Previous Android build - 8 November 2026

The local 8 November build was `Builds/Android/BloomBounce-0.1.7.apk`. It included the Mallow and flower updates and supported installing over 0.1.6 with existing progress.

Build and package verification passed: zero build errors, two Editor MCP connection warnings during the long build, signature, ZIP alignment, ARM64/IL2CPP, exact 24-level catalog, all seven Mallow art payloads, new runtime code markers and time-of-day launcher resources. Fresh native checks covered 139,909 inputs and 19,921 transitions, with expansion, progression, social and icon checks passing. The immediately preceding Unity UI run passed all 24 routes at three phone sizes plus animation, holds, watering, gates and save/replay checks. All 143 recorded build-source hashes remained unchanged. Reports: `07_Development/Unity/BloomBounce/Logs/Android017Verification` and `Logs/MallowFlowerVerification` inside the Unity project. No physical-phone test is claimed.

## Development review - 6 November 2026

Unity MCP responded to live Editor commands from the correct BloomBounce project and BloomGarden scene. The Editor was stopped and not compiling. All 24 loaded level definitions passed `Rules.Validate`. The console still retained earlier MCP startup failures and an Input Manager deprecation warning; the current bridge worked. This was a read-only health check, not a new full Play-mode run.

The latest complete UI/hint suite passed on 2 November across 24 gardens at 360x640, 390x844 and 430x932. Its recorded source hashes still match the rule engine, campaign, intro, picker, guide and label-related helpers. The subsequent bulb-only changes match the isolated copy used for the successful bulb preview. Reports remain under `Logs/UIPolishVerification`, `Logs/HintVerification` and `Logs/ChapterTwoValidation/Logs/RuntimeSmoke/hint-bulb-preview.json` in the Unity project. Historical reports retain their original dates and wording.

A live level-24 hint probe returned D in 280 ms on this computer, with the repeated query below the millisecond timer resolution. This is one Editor measurement, not phone performance evidence. The first hint still runs synchronously and needs device profiling.

After this review, Rajesh authorized a new APK. Version **0.1.6 (code 7)** was built on 6 November with zero build errors/warnings and includes the current UI fixes. The file is 23,562,696 bytes; SHA-256 `89ab53434d8b68bdc732e152f6e77402e08e89ea0278d5be37dfa5cc730465c4`. Signature, update certificate compatibility with 0.1.5, ZIP alignment, ARM64/IL2CPP, API levels, exact 24-level catalog, launcher resources and updated UI metadata markers passed. Source hashes did not change during the build. The existing versioned 0.1.5 APK is preserved; `BloomBounce.apk` now matches 0.1.6. Fresh native/expansion/social/progression checks passed; this build did not rerun the historical full UI suite. Evidence: `Logs/Android016Verification` and `Logs/android-016-verification.json`.

Physical Android release checks cover touch, audio, haptics, safe areas, notification delivery, sharing between installs, launcher icon timing, cold launch, resume and hint latency. iOS still needs a Mac/Xcode build and device checks. Ads and purchases are design proposals.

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
7. Gear opens Settings, the centered level number opens the level chooser, and the info button explains the level. Undo, a lightbulb hint icon and Retry are below the board. Tap the lightbulb icon once for a direct instruction such as “Bloom C next.” and a gold highlight on the suggested flower.

Node.js, Python, an MCP server and a browser are optional authoring/Editor automation tools, not game runtime requirements. Generated textures, audio, levels and verification fixtures are included.

**Prepare reapplies project settings:** `MobileBuild.Prepare()` sets version, identifiers, orientation, icons, splash, platforms and the scene list. Change that method when changing those values permanently; a later prepare/build overwrites Inspector-only edits.

## Source of truth

| Area | Authoritative files |
|---|---|
| Mobile rules and saves | Unity `Assets/Scripts/Core` and `Assets/Scripts/Runtime` |
| Mobile UI and animation | `BloomGame.cs`, presentation classes and `Assets/Resources/Game.uss` |
| Current board authoring | `02_Playable_Preview/Expansion_24/levels.json` |
| Shipped board data | Unity `Assets/Resources/Levels.json`, generated from the browser catalog |
| Independent rules reference | `02_Playable_Preview/Expansion_24/rules.js`; C# rules must match it |
| Level design rationale | [New levels 13-24](../../01_Game_Design/Expansion_24_Level_Review.md); [original 12](../../01_Game_Design/Validation_12_Rules_and_Level_Review.md) |
| Developer entry point | This README, then [Unity operational notes](../../07_Development/Unity/BloomBounce/README.md) |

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
│   ├── Expansion_24/                Current 24-level catalog, independent rules and audits
│   └── Validation_12/
│       ├── levels.json / rules.js    Legacy boards and independent rules engine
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
│   │   ├── Fonts/                    Runtime typefaces and their licenses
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
| `Runtime/LevelDropdown.cs` | Selects unlocked levels, scrolls the current choice into view and sizes the list around the dialog actions. |
| `Runtime/BloomGame.Album.cs`, `Runtime/CardLandscape.cs` | Homecoming card reveals, card faces, and the earned collection. |
| `Core/PuzzleMastery.cs`, `Runtime/BloomGame.Mastery.cs` | First-attempt scoring and the Garden IQ explanation. |
| `Runtime/SaveStore.cs` | Alternating checksummed JSON files and recovery. |
| `Runtime/ArtBank.cs` | Decodes base64 PNGs once and caches Unity textures. |
| `Runtime/PetFace.cs` | Independent blinks, sad expressions and reduced-motion handling. |
| `Runtime/PieceInspector.cs` | Safe short-tap/hold gestures, pointer capture, cancellation and connected text annotations. |
| `Runtime/PieceHelp.cs` | Brief explanations for each piece and its current state. |
| `Runtime/BloomIntro.cs` | Branded Pip/flower welcome with a staggered title pop and soft bounce; about 2.8 seconds, with automatic handoff and no skip action. Less motion keeps the title still. |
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

Keep rules out of animation callbacks. Undo, Retry, navigation and pause can interrupt presentation without corrupting the committed move. The solver uses the same C# rules; verification compares them with an independent JavaScript oracle. The exhaustive solver checks a 100,000-state memoization budget. The separate direct-hint search stops at its first winning continuation and has no explicit state/time budget; it currently runs on the main thread. Profile larger content and first-use hint latency on phones.

### Screen and completion flow

The UI uses a 390×844 reference, width scaling, safe-area insets, fixed header/controls and a board sized from **both** available width and height. Gameplay has no scroll container. Long rules/settings dialogs can scroll internally on short screens.

After a win, Pip hops twice over the dimmed garden with sparkles behind him. After **2.3 seconds of foreground celebration time**, levels 1–23 advance automatically. Level 24 stays complete and offers All levels. Next advances immediately; Undo, Retry or choosing a level cancels the pending transition. Dialogs, backgrounding and focus loss pause the countdown. Less motion shows a still Pip/star display for the same interval. Preserve the approved Pip, Nori and home illustrations when changing layout.

## Saved progress and replay

`SaveStore` writes to `Application.persistentDataPath`, outside the repository. Alternating `progress-0.json` / `progress-1.json` envelopes contain a sequence, serialized payload and SHA-256 checksum. Writes flush to disk; loading selects the newest valid supported slot. A damaged newest slot can fall back to the prior one. Checksums detect corruption; they are not encryption or anti-cheat.

| Saved field | Meaning |
|---|---|
| `schema` | Format version, currently 1 |
| `active` | Selected level's zero-based index |
| `earned` | Permanent completed level IDs / charms |
| `progress[]` | Level ID, puzzle revision, move IDs and hint stage |
| `progress[].attempt`, `firstTry`, `gardenRating` | Recorded first-try moves, hints, undos and active seconds, plus a permanent recorded rating or unavailable status |
| `masteryEnabled`, `journalVersion`, `cards`, `unopenedCards` | Local rating preference, migration marker, owned friend names and the durable queue of homecoming reveals |
| `settingsVersion` | Settings migration marker, currently 2 after normalization |
| `music`, `sound`, `voice`, `vibration`, `reducedMotion` | Independent preferences |
| `gardenReminders`, `reminderHour` | Opt-in local reminders and preferred device-local hour |

- Saves occur after moves, settings/navigation changes and pause/focus/exit. Wins save before celebration.
- Character cards are granted in `Campaign.Play` when an individual friend joins the saved-home list. The stable puzzle ID maps to the displayed companion for that chapter. The pending reveal is saved with the move and acknowledged on dismissal. Friendship tiers use distinct completed gardens. Old earned gardens and recoverable partial homecomings are credited on migration.
- Garden IQ is a Bloom Bounce rating from 0 to 100. The first win, terminal loss, or restart after a move or hint freezes each garden’s result. Effective route length, unique hint reveals, undos and foreground solving time determine the route quality in `PuzzleMastery.cs`. The fraction of friends already home scales credit on an unfinished attempt. Each recorded garden contributes equally. Retries and post-loss undo cannot rewrite a recorded rating. Fresh installations enable the local rating. Existing preferences survive migration. Older saves cannot prove earlier first attempts, so previously accessible gardens stay practice-only.
- Cold launch opens the **first unfinished level**. Completing 1–3 then closing during the third celebration reopens at 4 with three charms retained. Existing moves on that unfinished level resume.
- Selecting a completed level starts its original board with zero moves/reset hints. Its badge/charm remain. Undo and Retry never revoke earned charms.
- The vertical chooser shows short names, Done/Play/Locked states, and fresh replay for completed gardens. Only earned gardens and the first unfinished garden are playable; gameplay and friend challenges enforce the same lock. Legacy nonsequential earned gardens remain replayable. Continue journey returns to the first unfinished garden.
- With all 24 complete, cold launch starts a fresh replay of the last selected garden, preserving all completions.
- Changing a puzzle's `revision` resets its incompatible history while retaining completion. Invalid histories/unknown IDs are normalized. Unsupported schemas currently start fresh: future format changes need explicit migration.
- Editor/Android/iOS saves are separate; no account sync or uninstall recovery feature exists. Package/company changes can affect update identity or save location. Test with isolated copies, never by editing a player's live save.

## How to change the game

### Edit a level or add content

1. Edit `02_Playable_Preview/Expansion_24/levels.json`. Preserve IDs; increment that level's `revision` when geometry, rules or bud IDs change.
2. Update corresponding inputs in `design/reasoning-selected.json`, `design/reasoning-layouts.cjs` or `review-reasoning.cjs` if regenerating boards. The generator can overwrite hand edits.
3. From the repository root run `node 02_Playable_Preview/Expansion_24/verify.cjs` and `node 02_Playable_Preview/Expansion_24/reasoning-audit.cjs`.
4. Run `node 07_Development/Unity/BloomBounce/Tools/export-reference.cjs`. Commit **both** regenerated native `Levels.json` and `Fixtures/reference.json`.
5. Update `LevelGuide.cs`, introductions/hints, the design review and level table. Run native/runtime checks. Current fixtures and runtime checks cover 24 levels. See the chapter-two handoff for new mechanics.

Level fields: `id` (stable string), `number`, `revision`, `name`, `size` (3–6), `intro`, `lesson`, `charm`, `hints`, and arrays `buds`, `pets`, `rocks`, `ponds`, `lilies`, `currents`, `gates`, `plates`. Bud: `{id,x,y,thirsty,bell,echo}`; `bell` and `echo` are mutually exclusive. Pet: `{id,x,y,home:{x,y}}`. Pond: `{x,y,waters:<bud ID>}`. Current: `{x,y,dir}` where dir is `up/right/down/left`. Rocks/lilies: `{x,y}`. Gates/leaf switches: `{x,y,link}`, using matching link IDs. Keep empty arrays present. Native JSON wraps the catalog as `{ "levels": [...] }`.

Validation checks bounds, distinct IDs/positions, homes on free ground, water targets, lilies on ponds and legal starts. Also prove a solution exists, inspect tempting wrong choices and remove each required feature in a test to ensure it matters.

### Change rules

Update `Core/Rules.cs` and independent `Expansion_24/rules.js` deliberately, then regenerate fixtures. Add regression scenarios for actual behavior changes. Update revisions, help and compatibility as needed. Do not alter expected hashes merely to conceal mismatches. Review simultaneous movement, foreign homes, watering, lily departure, current timing and undo.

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

See [audio sources, licenses and cue map](../../07_Development/Unity/BloomBounce/Tools/Audio/CREDITS.md), [art provenance](../../02_Playable_Preview/Validation_12/art/README.md), [asset register](../../06_Assets/Asset_Register.md) and [launcher notes](../../07_Development/Unity/BloomBounce/Tools/AppIcon/README.md). Original recordings and Kenney license notices are retained. No open-source license for the game's own code/art has been selected; the developer credit does not replace third-party licenses.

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
| Browser rules/boards | `node 02_Playable_Preview/Expansion_24/verify.cjs` | Reachable states, solutions, terrain necessity and regressions |
| Reasoning | `node 02_Playable_Preview/Expansion_24/reasoning-audit.cjs` | Choice/dead-end and dependency analysis |
| Native parity | **Bloom Bounce → 2. Verify native gameplay** | 135,803 reference inputs and 19,393 changed transitions in the 11 November run, plus all 24 solutions, homes, move ordering, terrain and save recovery |
| Portrait UI | [Unity audit instructions](../../07_Development/Unity/BloomBounce/README.md#portrait-ui-audit) | All 24 boards at four phone sizes, simulated cutouts and reachable dialog controls |
| Editor gameplay | **Bloom Bounce → 6. Run isolated runtime checks** | 24 solutions, controls, layout, audio, intro, celebration, transitions, save/reopen/replay and lifecycle |

Outputs are `Logs/native-verification.json` and `Logs/RuntimeSmoke/runtime-report.json` plus screenshots. Runtime checks use an isolated temporary save, preserve normal player progress and stop Play on completion. Test-only foreground simulation keeps the harness reliable when another app has focus. The optional Windows verification player accepts `--bloom-smoke --bloom-output <absolute-folder>` in an Editor/development build.

Historical validation **29 October 2026** (12-level build, before skip removal and the later UI corrections): native gameplay baseline passed at 11:45:41 UTC (2,216 inputs / 496 transitions). The full 12-level runtime suite passed after the intro fix at **14:08:51 UTC**, with no console errors/warnings. The actual cold-launch intro rendered 38 moving Bloom frames and 53 moving Bounce frames while surviving an injected 180 ms startup stall. Checks cover **360×640, 390×844, 430×932**, intro fit in a short **844×390** viewport, simulated safe insets, picking, tap/keyboard skip, reduced motion, pause/focus, audio, expressions, completion/replay and disk-backed resume after three levels. Local logs are regenerated evidence, not committed artifacts. Settings attribution was also checked visually in the live Editor.

Run focused checks for the changed subsystem; rules, content, progression or lifecycle changes require native and full runtime verification. Editor success does not establish physical phone audio, haptics, touch accuracy, thermal performance or iOS signing.

## Mobile builds

The latest approved playtest is `Builds/Android/BloomBounce-0.1.6.apk` (23,562,696 bytes), also copied to `Builds/Android/BloomBounce.apk`. The non-development ARM64/IL2CPP build succeeded on 2026-11-06 at 12:21:30 UTC with zero build errors and warnings. Version 0.1.6 (code 7) keeps the application ID and signing certificate from 0.1.5, allowing an in-place update without uninstalling. Package checks verified the exact 24-level catalog, updated intro/picker/hint metadata, three launcher looks, receiver, a single default launcher, signature and ZIP alignment. No debuggable flag or exact-alarm permission is present. See `Logs/android-016-verification.json`. Physical-phone behavior remains to be tested. Earlier versioned APKs are preserved; builds and logs remain ignored by Git.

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

The current source intro shows the animated **Bloom Bounce** name, Pip, a flower opening and a small petal burst. Extra captions and skip controls remain removed; taps and keys are consumed until automatic handoff. It waits for UI layout and caps advancement at 50 ms per rendered frame so startup stalls do not swallow the animation. Normal playback takes about 2.8 seconds; Less motion shows a brief static scene. It fits the safe-area height and width and preserves progress. The title restoration is a 2 November source correction after APK 0.1.5; that existing APK retains the earlier text-free intro.

Launcher icons now follow phone local time on Android: morning 06:00-11:59, afternoon 12:00-18:59, sleeping Pip 19:00-05:59. `LauncherIcons.cs` bridges to `Tools/AndroidIcons/`; `TimeOfDayIcons.cs` packages aliases, resources, receiver and keep rules. Background updates are inexact/non-wakeup, so battery saving or launcher caching may delay them; app resume reconciles them. First install uses morning. iOS uses explicit choices via `BloomGame.Icons.cs`, `BloomLauncherIcon.mm` and `IosTimeOfDayIcons.cs`, because the system presents an icon-change confirmation. Source art, platform limits and test procedures are in [launcher notes](../../07_Development/Unity/BloomBounce/Tools/AppIcon/README.md). The Windows environment cannot compile or device-test iOS. This update is packaged in the approved 0.1.5 APK.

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

This is a working 24-level development project, not a completed commercial release. Remaining work includes physical Android/iOS checks, phone audio/haptics/safe areas, signing/distribution, profiling and human difficulty feedback. No CI pipeline is configured; run the documented local checks. Text lives in C#/JSON, not a localization system. Accounts/cloud saves are in verification; more characters/levels, analytics or monetization need separate design and implementation.

For a change: locate the authoritative source, preserve approved art/flow, keep rules deterministic, update explanations and revisions, run relevant checks, inspect the mobile layout and record remaining device limitations. Keep generated builds and credentials out of commits.

## Friend challenges and garden reminders

The game adds **Settings > Play with friends** and **Settings > Garden reminders**. The level chooser shares its selected garden without changing the current attempt. These features are included in the local **0.1.4 APK**. Both friends need an updated compatible install.

- **Invite:** share an invitation using the native Android/iOS sharing sheet, or explicitly copy it. The player chooses the recipient and sends it. Desktop/Editor uses copy instead of a native share sheet.
- **Join:** enter a code, preview the garden and confirm a fresh attempt. The garden must already be unlocked; a friend code cannot bypass progression. Starting replaces only the target garden's move history; collected charms and other gardens remain. Normal hints, undo, celebration and automatic progression still apply.
- **Codes:** `BB1-{level}-{puzzle revision}-{six-character check}`. They locate a garden in the installed catalog and reject typos or mismatched revisions. They are not personal invitations, verified scores or leaderboard submissions. Both friends need a compatible installed game; there is no public store/download link yet.
- **Reminders:** opt-in and off for existing saves. Players choose around 9 AM, 1 PM, 6 PM (default), or 8 PM in device-local time. Two non-repeating notifications are planned when the app backgrounds: the first at least 24 hours later, the second two days after that. They refer to the first unfinished garden. All-complete campaigns schedule none.
- **Return/disable:** clear this feature's pending and displayed notifications. Tapping one opens the next currently unfinished garden, so stale notifications do not restart a completed level. OS permission denial leaves reminders off; phone notification settings remain available. Timing is approximate and depends on device power/notification settings.
- **Privacy and scope:** no accounts, contact access, backend, remote pushes, automatic friend messages, or share-completion tracking. WhatsApp or the selected messaging app delivers the invitation; local garden reminders are a separate feature.

Implementation: `Core/FriendChallenges.cs` (versioned codes), `Core/GardenReminderPlan.cs` (pure scheduling policy), `Runtime/BloomSocialUI.cs` (partial BloomGame dialogs), `Runtime/FriendShare.cs` and `Plugins/iOS/BloomFriendShare.mm` (native share bridges), `Runtime/GardenReminders.cs` (permission/lifecycle handling). `SaveData.settingsVersion=2` adds `gardenReminders` and `reminderHour` without changing the save envelope schema.

Unity Mobile Notifications is pinned to **2.4.3**. `Editor/MobileEngagementSettings.cs` configures approximate Android alarms, restart rescheduling and the existing monochrome branding as notification artwork. iOS does not ask permission at launch or register for remote push; consent is requested only through Enable reminders. Notifications are quiet by default.

Run **Bloom Bounce > 7. Verify challenges and reminders**, plus the existing native and isolated runtime checks. The runtime suite exercises the real code-entry/preview/start flow and captures reminder UI at 360x640 and 390x844. Phone validation must cover grant/deny/revoke, foreground/background, force-close/reopen, a notification tap, changing the time, disabling reminders, sharing/cancelling in WhatsApp, and importing the code on a second install. iOS native compilation and presentation require Xcode/macOS; Editor checks alone do not verify them.

API references: [Unity Android notifications](https://docs.unity3d.com/Packages/com.unity.mobile.notifications@2.4/manual/Android.html), [Unity iOS notifications](https://docs.unity3d.com/Packages/com.unity.mobile.notifications@2.4/manual/iOS.html), [Android sharing](https://developer.android.com/training/sharing/send).

Verification on 2026-11-01: native checks passed for all 12 gardens (2,216 inputs / 496 transitions); challenge/reminder policy checks passed; Android non-development player assemblies compiled successfully. The full isolated runtime suite passed at 07:32:44 UTC, including rendered challenge/reminder UI and existing intro, gameplay, audio, save and progression checks. Android permission/delivery and native share sheets still require a physical phone; iOS Build Support is not installed on this Windows Editor.


## Chapter two: 24 levels

The [chapter-two handoff](../../01_Game_Design/Expansion_24_Level_Review.md) explains every new level, measured difficulty, example solution, rule timing and developer workflow. The current complete catalog and rules live in 02_Playable_Preview/Expansion_24. Validation_12 remains the legacy browser preview and artwork source.

Run from the repository root:

    node 02_Playable_Preview/Expansion_24/verify.cjs
    node 07_Development/Unity/BloomBounce/Tools/export-reference.cjs

In Unity run the native gameplay checks, Verify chapter two, challenges/reminders checks, and isolated runtime checks. ExpansionVerification.cs covers bell range, rock stops, echo recharge/landing/replay, gate phase timing, original-save resume at 13 and new challenge codes. GardenGlyph.cs supplies new feature art. Bud bell/echo flags are mutually exclusive; linked gates/leaves share a link ID.

Original level IDs/revisions and saves remain compatible. An old completed campaign resumes at 13; completing 24 stops automatic progression. The 0.1.4 APK and older validation reports above predate this expansion. Rajesh approved the APK build on 1 November 2026; all 24 levels are now packaged in 0.1.5.


## Verified expansion status - 1 November 2026

- Independent JavaScript audit passed: original 12 boards unchanged; all new mechanic-removal checks leave zero solutions; all three difficulty measures never decrease and at least one increases each level.
- Unity native parity passed for all 24 levels: 139,909 inputs and 19,921 changed transitions.
- Targeted expansion checks passed: original completed saves resume at 13, old replays stay fresh, new share codes work, bell range and stops, echo recharge/landing/replay, and gate phase timing.
- Full isolated Unity Play-mode suite passed at 2026-11-01T12:06:00.0100750Z: all 24 solutions and automatic transitions, intro, audio, expressions, completion effects, save/reopen/replay, settings, challenges and reminders.
- Final focused visual checks passed at 2026-11-01T12:09:08.8115670Z: new mechanics at 360x640, 390x844 and 430x932; 44-unit touch targets; no gameplay scrolling; simulated safe insets; echo counters remain accurate and do not cover friends.
- Local reports and four final previews: Unity project Logs/ChapterTwoVerification. Tests ran in an isolated Unity project copy because the live MCP session was unstable. Normal player saves were not used.
- After approval, APK 0.1.5 was built and verified on 2026-11-01. The existing 0.1.4 APK remains unchanged; phone testing can use the new versioned APK.

To play, let Unity import/recompile, press Play and tap the centered level number. The chooser lists all gardens, but only earned gardens and the first unfinished garden can be played. Complete level 12 to reach level 13; existing saved completions are preserved.

## UI corrections after APK 0.1.5

Source update, 2 November 2026: the animated Bloom Bounce title is restored. A custom `LevelDropdown` uses short names and a vertical-only list with visible locks. `Campaign.IsUnlocked` is enforced by selection, gameplay and friend challenges; completed levels replay fresh, and the next unfinished level opens after completion. Existing nonsequential earned charms remain replayable. This is a UI/access-policy change: no puzzle layouts, revisions or character/home textures were changed.

Character captions now occupy a separate row, and tile labels are suppressed beneath visible characters and along animated hops. Leaf switches look like raised square plates; shared flower/switch tiles in levels 17 and 18 have one integrated drawing and one badge. See the [Unity handoff](../../07_Development/Unity/BloomBounce/README.md#source-ui-corrections---2-november-2026) for source files and checks. These corrections are included in APK 0.1.6, built on 6 November 2026.

Verification completed on 2 November 2026: all 24 levels at three phone sizes, sequential unlock/save/replay checks, intro, animated movement and failed-landing label checks passed. The Unity console was clear at that verification. Reports and previews are in `07_Development/Unity/BloomBounce/Logs/UIPolishVerification`; the APK remains 0.1.5.

## Direct flower hints - 2 November 2026

The Hint text button is replaced by a rounded lightbulb icon. Its first tap names the next bloom and highlights that flower; it never plays the move. Suggestions follow the current board and use a per-garden cache. All 24 hint-guided playthroughs passed at three phone sizes, with every suggested move checked against the exhaustive solver. The updated source and checks are documented in the Unity README; local evidence is in `07_Development/Unity/BloomBounce/Logs/HintVerification`. These source changes are included in APK 0.1.6.

The hint icon was revised to a rounded yellow lightbulb with a sage-green base on request. The direct next-bloom instruction, gold flower highlight and hint logic are unchanged.

## Hold explanations after APK 0.1.6

Source update, 6 November 2026: bottom character/home names and descriptive piece captions are removed so the original artwork can fill more of each tile. Hold a character or piece to see a short, state-aware explanation connected by a thin line; release to read, then tap once to dismiss without making a move. Flower letters, water-link badges, switch/gate numbers and echo counts remain as compact gameplay markers. The info button explains the gesture and the level focus without a long rules list.

Focused real-UI pointer tests and all 24 hint-guided routes passed at three phone sizes, including animated movement, locks, replay and failed landings. Later states (sunk lily, occupied current and one-use echo) were checked too. Reports/previews are in the Unity project's `Logs/HoldExplanationVerification`. See the [Unity implementation notes](../../07_Development/Unity/BloomBounce/README.md#hold-to-explain---6-november-2026) for classes, timing, cancellation and test menus. Rules/catalog and player saves are unchanged. These changes are not in the existing 0.1.6 APK; no new APK was built for this request.

Typography refinement, 7 November 2026: explanations now sit directly beside the selected piece with a short connector. Names (including **Pip**) use bundled Nunito Bold; shorter body copy uses Nunito Regular. The focused explanation checks passed at three phone sizes; evidence is in `Logs/CompactExplanationVerification`. See the [implementation and font notes](../../07_Development/Unity/BloomBounce/README.md#compact-hold-explanations---7-november-2026). This remains a source update after APK 0.1.6.


## Honey-pot presentation update

The Unity source now presents pull pieces as golden honey pots: sweet scent invites friends closer, and used pots leave sticky spills. Some lids require a linked pond splash before opening. See the [Unity honey-pot implementation notes](../../07_Development/Unity/BloomBounce/README.md#honey-pots-replace-blue-pull-flowers---7-november-2026) for state rendering, animation, sound, wording and verification. `HoneyPot.cs` supplies the new art; the existing serialized `bell` field still supplies the movement rule. Puzzle data, revisions, save compatibility and challenge codes are preserved. This update is not in APK 0.1.6.

Honey-pot verification passed on 7 November: all 24 hint-guided routes at three phone sizes, hold interactions, animation/audio, water-gated lids, sticky landings, Undo/Retry and save/reopen. Evidence: Unity `Logs/HoneyPotVerification/honey-report.json`.

## Visible buds beneath friends

Level 5's thirsty C now remains visible beside Pip's feet from the start. Water lands on that bud, its art changes to fresh, and short state-aware copy explains that Pip must leave before C can bloom. The same occupied-piece view applies across the gardens without shrinking the character artwork or restoring bottom names. See the [Unity implementation and test notes](../../07_Development/Unity/BloomBounce/README.md#visible-occupied-buds---7-november-2026). This source update preserves the existing puzzles and saves; it is not included in APK 0.1.6.

## Thirsty flowers and leaf pressure switches

The thirsty flower now droops with a small water cue and lifts when watered. Leaf switches have a visible raised/pressed platform, matching gate markers, clearer open/closed doors, and state-aware explanations. Shared flower/switch squares retain one base even while occupied. The switch is required to win every level from 17 through 24; movement rules and player saves are unchanged. See the [Unity artwork and verification notes](../../07_Development/Unity/BloomBounce/README.md#thirsty-flower-and-leaf-switch-artwork---7-november-2026). These changes remain after APK 0.1.6 in source only.

## Mallow and flower animation

Nori remains in levels 1–12; **Mallow**, a lavender garden puff with a matching home, joins Pip from level 13. Replaying earlier levels brings Nori back. Ordinary flowers retain their pink petals and golden centres with finer artwork and a gentle unfurl animation. Holds, expressions and saved moves follow the correct chapter. The internal `Nori` identifier remains unchanged for save and challenge compatibility. See the [art sources, regeneration steps and Unity implementation notes](../../07_Development/Unity/BloomBounce/README.md#mallow-and-flower-detail---8-november-2026). This source update is not included in APK 0.1.6.

## Readable typography and coloured names

Current source uses Noto Sans throughout the game. Hold explanations have coloured bold names, neutral regular descriptions and a matching short connector: Pip is amber, Nori teal and Mallow purple. Small Level/footer text has stronger contrast, while arrows and home checkmarks render independently of the font. See the [implementation and font-source notes](../../07_Development/Unity/BloomBounce/README.md#clearer-text-and-coloured-names---8-november-2026). This change is not yet included in APK 0.1.7.

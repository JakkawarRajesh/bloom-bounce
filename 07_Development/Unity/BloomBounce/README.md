# Bloom Bounce — Unity mobile gameplay

The 12 November source includes the mobile header, level chooser, Settings and safe-area corrections. The latest local Android playtest, `Builds/Android/BloomBounce-0.1.8.apk`, was built on 11 November. It includes all 24 gardens, character cards and first-attempt Garden IQ. Its version code is 9 and its signing certificate matches 0.1.7. [Build the current source for Android](#android-playtest)

The header’s Cards button opens the earned collection. First homecomings reveal a two-sided character card. The Garden IQ badge, Settings and level info open the first-attempt rating. On 11 November 2026 the campaign and focused Unity runs passed all 24 gardens. The focused run covered Mallow’s mid-level reveal, disk-backed rewards, immutable first results, tap-to-turn and three phone-size previews. The development-only scenario runs with `--bloom-smoke --bloom-mastery-only`. See `Logs/GardenIQVerification` for the local reports and screenshots.

For the complete folder map, gameplay classes, level-data workflow, save format and handoff, start with the [repository README](../../../README.md). Settings now includes **Developed by Rajesh Jakkawar** below Choose level; attribution does not change application identity or save location.

Native Android/iOS project for Unity **6000.3.25f1**, with **24 gardens** and source **rules v7**. The complete approved Editor pass finished on 9 November 2026: independent difficulty/required-mechanic audit, native parity, save migration, all-level play/hints at three portrait sizes, UI/audio/interaction regression, persistent rose stages and typography. Reports and screenshots are in `Logs/RosePondVerification`. APK 0.1.7 still contains the older rules and artwork. Physical Android checks and an iOS build/device test remain outstanding.

## Open and play

Current gameplay: the large title/dropdown header has been replaced by a gear button, centered level number, and info button. Tap the level number or Settings → Choose level to open the level selector. Hold a board piece for a short connected explanation; the info button teaches this gesture. The info panel shows the selected garden's focus without a scrolling list of piece rules.

Settings has independent Music, Sound, Voice and Vibration switches plus reduced motion. Music uses only the locally bundled CC0 **JRPG Piano** recording by Joth, with a low 0.045 gain, gentle fade-in and further ducking during effects. The bloom sound is an original one-second bright synth twinkle with an airy whoosh. Buttons use a soft droplet-like plip, with a lower variation for undo. Downloaded CC0 effects accompany jumps, landings, pond ripples, stone stops, sinking lilies, currents, home arrivals and level completion. Voice retains Pip and Nori's synthesized character reactions at reduced gain. Sources, licenses, preparation and cue timing are documented in [Tools/Audio/CREDITS.md](Tools/Audio/CREDITS.md); `Logs/Audio/mix-preview.wav` is an 18-second preview at the nominal game mix levels.

Pip and Nori blink independently through half-closed and closed eye poses. An invalid landing gives the affected character a sad face; an exhausted board makes the remaining friends sad. Undo, retry and level navigation restore the expressions from the current game state. Reduced motion disables blinking while preserving the meaningful sad expression. `Tools/export-expressions.cjs` renders face variants from the approved vector characters; the preview is `Logs/Expressions/expressions-preview.png`.

Android haptics use a brief pulse when supported, and iOS uses the system vibration. Each preference saves independently; existing muted saves remain muted for music and voice. Restart level retains earned charms. Physical device audio/haptics and safe-area behavior still need hardware testing. The audio/settings features and later intro, picker, label and hint corrections are included in APK 0.1.6.

1. In Unity Hub choose **Add project from disk** and select this folder.
2. Open it with Unity 6000.3.25f1. Let Unity import the packages.
3. Choose **Bloom Bounce → 1. Prepare mobile project**. This creates `Assets/Scenes/BloomGarden.unity` and configures portrait Android/iOS settings.
4. Open that scene and press Play. Tap/click a flower beside a friend. Undo and retry are free.
5. Choose **Bloom Bounce → 2. Verify native gameplay** before building.
6. For an automated Editor playtest, stop Play mode and choose **Bloom Bounce → 6. Run isolated runtime checks**. It uses a temporary save, checks all 24 levels, writes screenshots and its report to `Logs/RuntimeSmoke`, then stops Play mode. The normal player's progress is preserved.

The mobile game starts with a fresh local collection. Conversation-preview saves are separate; they are not silently copied to devices.

## Local Unity MCP connection

The project pins the third-party [MCP for Unity](https://github.com/CoplayDev/unity-mcp) Editor package and Python server to **10.3.0**. The server listens only on `127.0.0.1:8080`; Codex's configured MCP endpoint is `http://127.0.0.1:8080/mcp`. This Editor integration is excluded from mobile players.

To restart the server after closing it, run `./Start-UnityMcp.ps1` from PowerShell. It reuses an existing server or launches one in a hidden window, with logs under `Logs/McpServer`. It requires the installed `uvx` and Python 3.10+; the first run may download pinned server dependencies. Open this Unity project, then choose **Bloom Bounce → Connect local Unity MCP**. The project also makes one connection attempt when the Editor session first imports its scripts. It does not automatically launch a server.

In Codex, keep the `unityMCP` server enabled. If newly connected tools are not visible, restart that MCP connection in Settings. MCP was verified by reading the live project path, preparing the scene, running verification, entering/exiting Play mode, and capturing the actual Game view.

## Android playtest

With the project open in Unity, stop Play mode and choose **Bloom Bounce → 3. Build Android playtest APK**. This first runs the native gameplay checks and then builds the APK.

Alternatively, close this project in the Unity Editor before running a batch build:

```powershell
.\Build-Mobile.ps1 -Target Android
```

The build script uses installed Android support, SDK, NDK and Java. A successful build creates `Builds/Android/BloomBounce.apk`. This is an ARM64 IL2CPP non-development APK for local playtesting, signed with the existing playtest key; production signing and store distribution remain separate work. The project targets Android 8 or newer and API 36. Unity/Gradle may require network access on the first build to populate dependency caches.

Copy `Builds/Android/BloomBounce.apk` to the phone's Downloads folder, open it in the phone's Files app, and tap **Install**. If Android asks, enable **Allow from this source** for that Files app, return to the APK, and continue installing. This is Android's per-source installation permission; no USB debugging is required for this method. See the [Android installation guidance](https://developer.android.com/studio/publish#unknown-sources).

Open **Bloom Bounce** from the phone's app list. Check readability, flower taps, animation, the level selector, next-level flow, background/resume and force-close/reopen on hardware. Phone saves start independently of Editor saves. ADB is an alternative only with an explicitly connected, authorized device; these build scripts do not install onto devices automatically.

## App icon

Pip now has morning, afternoon and sleeping-at-night launcher scenes. Android follows phone local time (06:00, 12:00, 19:00); background delivery and launcher caching can delay changes, with reconciliation on app launch/resume. The first install uses morning until opened. iOS exposes the three looks in Settings because native changes show a system confirmation. See `Tools/AppIcon/README.md` for source files, platform behavior and regeneration. Preview: `Logs/AppIcon/time-of-day-preview.png`. These icons are included in the approved 0.1.5 APK.

## Launch intro

The welcome shows the animated **Bloom Bounce** title above Pip, a blooming flower and a petal burst. There are no extra captions, loading labels, Skip buttons or tap/keyboard skip actions. It lasts about 2.8 seconds with its fade and automatically opens the level. It respects sound and reduced-motion preferences, preserves progress, blocks game input during playback and does not replay on foreground return.

`Assets/Scripts/Runtime/BloomIntro.cs` waits for the first UI layout and caps animation advancement at 50 ms per rendered frame. `MobileLaunchTheme.cs` configures Android's initial system launch window; the animation starts when Unity can render. `MobileBuild.Prepare` disables the Unity splash/logo. Focused runtime checks cover animation through a startup hitch, brand-only title animation, absence of extra text/buttons, input shielding, automatic handoff, reduced motion and fit at 360x640, 390x844, 430x932 and 844x390. Evidence for the restored title: `Logs/UIPolishVerification/ui-polish-report.json` and its intro preview frames. The older `Logs/IntroIconVerification` report describes the earlier text-free intro.

## iPhone / iPad

Use the same project and Unity version with **iOS Build Support** on a Mac. Run `sh Build-iOS.sh` or choose **Bloom Bounce → 4. Export iOS Xcode project**. Open `Builds/iOS/Unity-iPhone.xcodeproj` in Xcode, choose your signing team and a connected device, then build and run. Signing identity and store credentials are intentionally not embedded. iOS compilation/signing and physical-device behavior are unverified until tested on that setup.

The provisional bundle identifier is `com.bloombounce.garden`; replace it with the identifier belonging to the release account before distribution. iOS minimum target is 15.0. Safe-area padding and portrait layout are shared across platforms.

## Source and behavior

The mobile gameplay screen uses a fixed header, a board sized from both available width and height, and a bottom control area above the system safe inset. Gameplay has no scroll container. Detailed rules, the charm description, and route checking live behind the info button; the centered level number still opens the level chooser. Permanent bottom captions are removed; compact markers hide while a friend occupies that tile. Hold the piece for its explanation.

Every completed level gives Pip two happy hops with a burst of four-point sparkles behind him, directly over the garden. There is no completion card. The original Pip image is reused; Pip, Nori, their expression textures, and both home icons are unchanged. After 2.3 seconds, levels 1–23 automatically advance to the next garden. A completed next garden opens for replay while keeping its earned charm; unfinished next-level progress is resumed. Level 24 finishes the animation, stays on the solved garden, and offers All levels.

Next level remains available during the celebration to advance immediately. Undo, Retry, or choosing a different level cancels pending progression. Settings, info, and app background/focus loss pause the celebration countdown. Less motion shows still Pip and sparkles for the same brief interval, then advances. Opening a previously completed level through the chooser does not replay the celebration or automatically move away. These UI changes are included in APK 0.1.5.

Progress is saved locally on the device after every committed move, including the winning move before the celebration starts, and again on pause/focus loss/exit. A cold launch opens the first unfinished level: completing levels 1–3 and closing during level 3's celebration reopens at level 4. An unfinished attempt on that level retains its moves. Replaying an old completed garden does not move the main journey backward.

The level chooser is available by tapping the centered level number or Settings → Choose level. It displays the completion count, marks completed levels, and offers Replay level, Play level, or Continue level. Every selection of a completed level starts from its original board with zero moves and reset hints; completion records and charms remain earned. Continue journey returns from an old replay to the first unfinished garden. The picker uses short names and a vertical-only list; future levels show Locked and cannot be started, including through friend codes. Earned levels remain replayable and the first unfinished garden is available. Once all 24 levels are completed, a cold launch starts a fresh replay of the last selected level, with all completions retained. Existing save files remain compatible; no account or cloud service is used.

Historical 12-level save/resume/replay verification passed on 2026-10-29: native checks at 11:45:41 UTC (2,216 reference inputs plus save/replay cases), and the full twelve-level runtime run at 11:52:37 UTC. The runtime test actually reloads its isolated on-disk save after levels 1–3, confirms level 4 and three completion records, reloads a partial level 4, then exercises the Replay and Continue journey buttons. Final console: no errors or warnings. Preview evidence: `Logs/RuntimeSmoke/resume-after-three-levels.png` and `completed-level-chooser.png`.

Runtime checks cover the full 24-level catalog and automatic transitions; 360×640, 390×844 and 430×932 gameplay and victory layouts; simulated top/bottom safe insets; readable status text and touch targets; reduced motion; background/settings suspension; cancellation of delayed navigation; and audio/lifecycle regressions. The latest result is in `Logs/RuntimeSmoke/runtime-report.json`, with previews in `mobile-board-*.png`, `mobile-victory-*.png`, and `animated-victory.png`. Physical-device verification awaits the next authorized mobile build.

The Pip sparkle/automatic-progression run passed on 2026-10-29 at 06:36:31 UTC, with all 12 levels and no Unity console errors or warnings. The countdown uses foreground elapsed time and discards the first resumed frame so background time cannot skip the celebration.

- `Assets/Scripts/Core`: deterministic C# rules, solver, campaign, validator and save-data model; movement is independent of animation timing.
- `Assets/Resources/Levels.json`: all 24 approved boards and reasoning hints, synchronized from the browser reference.
- `Assets/Scripts/Runtime/BloomGame.cs`: UI Toolkit touch game, separate bloom/push/current/water phases, optional guidance, level selection, rewards and settings.
- `SaveStore.cs`: two alternating, checksummed local save slots. A committed turn is saved before animation, and progress is saved on pause/focus loss. An interrupted write can fall back to the previous complete slot.
- `Assets/Resources/Art`: embedded PNG textures generated from the approved prototype art. They are base64 TextAssets decoded once and cached; no runtime network or third-party image loader is needed.
- `Assets/Editor/MobileBuild.cs`: scene setup and Android/iOS/desktop-verification build commands.
- `Assets/Editor/NativeVerification.cs`: browser parity, all solutions, terrain dependencies, order independence, save recovery and regression checks.
- `RuntimeSmoke.cs`: opt-in development-player control/layout checks, using a separate temporary save. It does not certify physical touchscreen or iOS behavior.

The project uses Unity built-in modules and Unity Mobile Notifications 2.4.3. The third-party MCP package is Editor-only. There are no ads, purchases, analytics SDKs or cloud saves. Music and effects are bundled recordings; character reactions are synthesized. Audio settings are independent and animation can be reduced. Original artwork provenance remains in the browser candidate's art README and the project asset register.

## Portrait UI audit

The 12 November 2026 Unity Game view run passed all 24 boards at 320×568, 360×640, 390×844 and 430×932. It checked board and text bounds, touch targets, the level arrow and charm alignment, the last Settings row, the expanded level list and replay actions, a card earned by bringing Pip home, Garden IQ, level info, sharing and reminder dialogs. The test changes simulated safe insets while Settings is open. Real-device cutouts and touch still need a phone check.

1. Close the Unity instance using this checkout. Launch the Editor executable with `-projectPath "<absolute path to BloomBounce>" --bloom-portrait-audit`.
2. When the project opens, choose **Bloom Bounce → 6. Run isolated runtime checks**. Unity opens the game scene and enters Play mode using a temporary player save.
3. When Play mode ends, open `Logs/RuntimeSmoke/runtime-report.json`. Check `passed`, `checkedUtc` and the four resolution entries. The `audit-*.png` screenshots are in the same directory.

For layout changes, start with [BloomGame.cs](Assets/Scripts/Runtime/BloomGame.cs) for the header and dialog insets, [LevelDropdown.cs](Assets/Scripts/Runtime/LevelDropdown.cs) for list sizing, and [Game.uss](Assets/Resources/Game.uss) for alignment and typography. The assertions live in [RuntimeSmoke.Portrait.cs](Assets/Scripts/Runtime/RuntimeSmoke.Portrait.cs).

## Reproducible evidence

`Tools/export-reference.cjs` copies the approved level data and records every bud input at each reachable playing state as an independent browser-rule oracle. `Tools/export-art.cjs` renders the approved art through installed Chromium. Both are authoring tools, not mobile runtime dependencies; paths can be overridden with the documented Playwright/Chromium environment variables in the prototype README.

Successful native verification writes `Logs/native-verification.json`. Successful builds write `Logs/build-Android.txt` or the corresponding platform result. The optional desktop verification player accepts `--bloom-smoke --bloom-output <absolute folder>` and writes `runtime-report.json` and portrait screenshots. Do not interpret source files, generated fixtures or a zero-error editor import alone as proof that an APK was built or a device was tested.

Unity's documented runtime input handling and iOS workflow:
- https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-event-system
- https://docs.unity3d.com/cn/2023.2/Manual/iphone-BuildProcess.html

## Source UI corrections - 2 November 2026

These changes follow APK 0.1.5 and are included in APK 0.1.6, built on 6 November 2026.

- `BloomIntro.cs` restores the two animated brand words without restoring captions or skipping. Less motion keeps the title still and retains the short automatic handoff.
- `LevelDropdown.cs` replaces the native popup with a width-contained vertical list. `LevelGuide.ShortName` supplies short display names; catalog names, IDs, revisions and challenge codes stay unchanged. Locked rows show a lock and cannot be chosen. The selector offers a fresh replay for completed gardens.
- `Campaign.IsUnlocked` permits completed gardens and the first unfinished garden. `Select`, `Play`, `StartChallenge`, level-picker actions and friend-code preview enforce that boundary. Legacy nonsequential completions remain replayable; incomplete future attempts are preserved but must be reached in order. No save schema change is required.
- `BloomGame.Paint` uses displayed character positions, including failed landings, to suppress underlying terrain/flower labels. Names have a separate caption row below the unchanged character texture. Home captions also have reserved space below their artwork. Names hide briefly during simultaneous hops and return on landing, so one friend's caption cannot cross the other friend's face. Movement hides labels on the departure, arrival and hop-adjacent cells until the frame is committed. An occupied current shows its direction beside the character name.
- The leaf switch uses a raised square plate with a leaf imprint. It is distinct from a water lily. Levels 17 and 18 intentionally combine a flower and switch in one cell; that cell now draws one flower-on-switch composition and one leaf/number badge. Info explains that the friend holds the switch, not the flower. Puzzle positions and movement rules are unchanged.

`ProgressionVerification.RunAll` checks sequential access across all 24 levels, challenge locks, reload and replay. `RuntimeSmoke.Polish.cs` checks the new picker, intro and character-label bounds across all solved routes at three phone sizes, plus selected animated routes and failed landings. Like the other runtime checks, it uses an isolated save. Render fixtures explicitly mark preceding levels complete only in the test save; production code has no unlock bypass.

Run the focused check from **Bloom Bounce > 7. Verify mobile UI and level locks** while the Editor is stopped. It uses an isolated temporary save, enters Play mode, and writes `Logs/RuntimeSmoke/ui-polish-report.json` and screenshots. **Verify sequential level access** runs the core progression check alone. Future build validation also includes this progression check.

Verified on 2 November 2026: all 24 solved routes at 360x640, 390x844 and 430x932; sequential unlock, friend-code restrictions, saved progress, replay, intro motion, character/home caption spacing, shared-switch artwork, animated routes (1, 11, 17, 18, 24) and failed Pip/Nori landings passed. Native rule parity also passed 139,909 inputs and 19,921 transitions. Unity console: zero errors or warnings after the final refresh. Reports, source hashes and screenshots are in `Logs/UIPolishVerification`. Verification ran in an isolated project/save, not on a phone; no new APK was built.

## Direct next-bloom hints - 2 November 2026

The middle footer control is now a rounded lightbulb vector icon (`GardenIcon`, kind `hint-bulb`) with a 48px or larger touch target and the tooltip “Show the next bloom.” One tap displays **Bloom C next.** (using the actual suggested flower ID) and outlines that flower in gold. The player still taps the flower to make the move. Repeated hints leave moves and charms intact; playing, undoing or retrying clears the old highlight.

`BloomGame.Hint` uses `Solver.NextBloom`, which stops after finding a winning continuation and caches results for the current garden. `Mount` replaces the cache on retry/level changes. The full `Solver.Solve` remains unchanged for exhaustive validation. A hint guarantees a winning continuation, not the fewest possible blooms. If no winning continuation remains, existing route-recovery advice asks for Undo instead of suggesting a losing flower. The old three-tap hint tiers are no longer shown; the saved `Progress.hint` field remains compatible and records 3 when a direct hint is revealed.

The focused UI check now plays all 24 gardens using only hinted moves at 360x640, 390x844 and 430x932. Each move is independently checked against the exhaustive solver; tests also check first/repeated taps, no autoplay, highlight clearing, readable labels and touch-target sizes. These checks passed on 2 November 2026, together with the intro, unlock, replay and movement-layout regressions. The Unity console had no errors or warnings at that verification. Reports, source hashes and previews are in `Logs/HintVerification`. No new APK was built.

The hint icon was revised to a rounded yellow lightbulb with a sage-green base on request. The direct next-bloom instruction, gold flower highlight and hint logic are unchanged.

The bulb-only visual preview passed on 2 November at 360x640; its report is `Logs/ChapterTwoValidation/Logs/RuntimeSmoke/hint-bulb-preview.json`. On 6 November, the relevant current files matched that preview copy. The larger hint report retains the earlier flower-icon wording because it records the full behavior test before the cosmetic bulb revision. No full suite was rerun for this documentation review.

## Android 0.1.6 - 6 November 2026

The requested APK is `Builds/Android/BloomBounce-0.1.6.apk`, with an identical canonical `BloomBounce.apk`. Build 7, Android ARM64/IL2CPP, non-development, Android 8+, API 36. Unity reported zero build errors/warnings. Fresh native checks passed 139,909 inputs and 19,921 transitions; expansion, social and sequential progression checks also passed. Signature, same signing certificate as 0.1.5, ZIP alignment, exact level catalog, launcher resources and current intro/picker/hint metadata were verified. Source fingerprints remained unchanged during the build. The 0.1.5 APK is preserved. Full UI/hint evidence remains the 2 November suite plus bulb preview; no new full UI suite or physical-phone test is claimed. Reports are in `Logs/Android016Verification` and `Logs/android-016-verification.json`.

## Hold to explain - 6 November 2026

This source update follows APK 0.1.6 and is not packaged in that APK. Pip/Nori, homes and flowers use more of their tile; permanent character/home captions and descriptive bottom labels are removed. Artwork textures, level data, rules, saves and rewards are unchanged. Compact flower IDs, pond droplet/letter links, gate/leaf numbers, echo counts and current arrows remain because they communicate playable relationships and direct hints.

Hold a character or garden piece for 450 ms to reveal one short explanation with a thin leader line. It uses plain text, without a popup card, and keeps the selected piece visible while fading the surrounding board. Text sits immediately beside the piece, or directly above/below when there is not enough side space. The text block is at most 190 panel units wide, with a 28-unit gap (a roughly 20-unit visible connector). Release keeps the explanation visible. The next tap only dismisses it; that tap never blooms a flower. Ordinary short taps still bloom on release. Moving more than 12 panel units, pointer cancellation, a second touch, losing focus, resizing, retrying or navigating cancels the gesture. Inspecting never spends a move. Existing keyboard/controller flower submission remains supported.

The info button now teaches this gesture and shows the current level's focus and route check. The long scrolling list of piece rules is removed. Explanations follow the actual state: occupied flowers/switches, a character on a current, a sunk lily, closed/open gates and the echo's remaining bloom count.

Implementation: `Runtime/PieceInspector.cs` owns board pointer capture, tap/hold arbitration, dismissal and the connected annotation. `Runtime/PieceHelp.cs` contains the brief state-aware copy. `BloomGame.cs` registers terrain, flower and character targets and cancels inspection at lifecycle boundaries. `Game.uss` enlarges artwork and styles annotations/compact markers. Names remain stable internal identifiers; they are no longer rendered as bottom captions.

Verification passed on 6 November: targeted hold/tap/cancel/multi-pointer/focus/dismissal tests at 360x640, 390x844 and 430x932; explanations after a lily sinks, on an occupied current and after one echo use; all 24 hint-guided routes at those three sizes; intro, locks, replay, selected animated routes and invalid landings. These were isolated Unity Play-mode checks with synthetic pointer events through the real UI, not a physical-phone test. Normal player saves were not used. Reports, previews and source hashes: `Logs/HoldExplanationVerification`. The final production files match the tested copy. The existing 0.1.6 APK and its signature/hash are unchanged.

Run **Bloom Bounce > 8. Verify hold explanations** for focused interaction checks, and **7. Verify mobile UI and level locks** for the full UI routes. `RuntimeSmoke.Inspection.cs` tests the gestures; `RuntimeSmoke.Polish.cs` verifies enlarged art and caption-free layouts. Pointer lifecycle reference: [Unity pointer events](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-events/reference/uie-pointer-events) and [pointer capture events](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-events/reference/uie-capture-events).


## Compact hold explanations - 7 November 2026

Hold explanations now place the name on its own bold line, followed by shorter regular-weight copy. Pip reads **Pip** / "Bring me to the yellow home." Nori and garden-piece names use the same hierarchy. Names use the bundled Nunito Bold face (700), and explanations use Nunito Regular (400), at 16/15 panel-unit sizes. Only these explanations change font; artwork and the rest of the game UI stay as before. Font source, reproduction details and the included SIL OFL license are in `Assets/Resources/Fonts`.

`PieceInspector.Position` chooses an adjacent side with enough text width, otherwise above/below the selected piece, and keeps the text inside the board. The leader is short and straight; no popup background is added. `PieceHelp` keeps descriptions brief while preserving directions, bell range, watering links, one-use lilies and remaining echo blooms. Leaf/gate instructions explicitly refer to a friend standing there, to distinguish that action from the hold-to-inspect gesture.

Verified on 7 November 2026: the focused hold-explanation suite passed at 360x640, 390x844 and 430x932, including actual bundled font selection, short connector distance, no overlap with the selected piece, no text clipping, state-aware copy and tap/hold/cancel regressions. The final tested files match production. Report, previews and source hashes: `Logs/CompactExplanationVerification`. The main Unity Editor imported both fonts and reported no errors or warnings. These were isolated Editor checks, not a physical-device test; no APK was built.


## Honey pots replace blue pull flowers - 7 November 2026

The approved honey-pot concept is implemented in the Unity source for levels 13-24. A sealed golden pot with a leaf-topped lid opens with a quiet pop, sends scent wisps toward affected friends, and invites them one square closer. Its used state is an open, tilted pot with a sticky spill. Pip, Nori and the home textures are unchanged.

The existing pull rule is preserved: every active friend exactly two squares away in the same row or column attempts one square toward the pot. Adjacent/diagonal friends stay still; stones and closed gates stop entry safely. Pots open once, cannot open while occupied, and used pots are unsafe landing cells. Water-gated pull pieces now have a visibly stuck lid; the linked pond/lily splash loosens it. Pot openings continue to trigger adjacent ponds and the current phase. Hints say `Open pot A next.` for pots and `Bloom C next.` for flowers. The move counter now counts moves, covering both actions.

Implementation:

- `HoneyPot.cs` draws ready, stuck, opening and sticky-spill states with UI Toolkit vector paths. `HoneyScent` draws a short-lived, non-interactive effect. No new image downloads or character artwork are used.
- `BloomGame.cs` runs the lid/scent sequence before the existing hop phases and restores the final spill afterward. Undo, Retry, navigation and background transitions cancel transient art. Reduced motion renders the final state immediately.
- `GardenFeedback.HoneyOpen` reuses the bundled water-droplet UI clip at a lower pitch and low gain, respecting Sound. The piano and voice settings remain independent.
- `PieceHelp.cs` explains pot range, stuck lids, linked watering and spills. It translates the legacy core failure text for a used pull piece into a sticky-honey message.
- `LevelGuide.cs` supplies the honey-themed display titles, introductory text and charm names; `BloomSocialUI.cs` uses those names in share text. Internal `bell` flags, catalog metadata, level IDs/revisions, save format and challenge-code calculation stay intact. Keep `bell` in serialized data unless a future migration explicitly changes it.
- **Bloom Bounce > 9. Verify honey pots** runs the existing mobile route/lock and hold-gesture suites plus pot-specific opening, water, failure, save/reopen and cancellation checks in an isolated save. Implementation lives in `RuntimeSmoke.Honey.cs`.

This source change follows APK 0.1.6; that existing APK does not include honey pots.

Verified on 7 November 2026: all 24 hint-guided routes at 360x640, 390x844 and 430x932; locks, replay and intro; selected animated routes; hold/tap/cancel behavior; pot lid/scent/spill rendering and audio; water releasing stuck lids; sticky failure wording; mid-animation Undo/Retry; and reopening a used-pot save. The combined report, screenshots and source hashes are in `Logs/HoneyPotVerification`. All 13 implementation/test files match the tested copy; all six original catalog/core files remain byte-identical. These were isolated Editor checks, not a physical-phone test. No APK was built.

## Visible occupied buds - 7 November 2026

Level 5 starts with Pip on thirsty bud C and Nori on B. Previously both flowers and their letters disappeared beneath the friends; the splash travelled to Pip's centre. This concealed information the player needed to reason about the puzzle.

`OccupiedBud.cs` renders the same bud beside the friend's feet, using the existing thirsty/fresh/spent artwork or honey-pot state. Its compact letter stays at the top-left, clear of the face even in six-column gardens. Pip and Nori retain their original textures and full-size images. This view is not a second flower or an extra move target: the character still occupies the square. Holding that friend explains the bud and its water state. Bottom names are not restored.

`BloomGame.WaterDrops` targets the exposed bud, refreshes its art and plays a small water ring before movement continues. The result message names the watered bud and explains when a friend must leave it. The occupied view is hidden during travel so it cannot ride along with the character; after departure, the ordinary full-size bud reappears in its original square. Undo, Retry and reduced-motion rendering derive the art from the real state. `LevelGuide` explains C in Level 5 before the first move and in its info view.

Level data and rules are unchanged. A valid Level 5 route remains A → B → E → C → F: B waters C while the stone holds Pip, E frees C, then C sends Pip home. Save and challenge-code formats are unchanged. This is a source update after APK 0.1.6; no APK is produced by this fix.

`RuntimeSmoke.Occupied.cs` adds actual Level 5 UI checks at 360x640, 390x844 and 430x932 for the initial view, holds, occupied taps, animated water destination, fresh state, explanatory result, Undo, reduced motion, departure, winning route and fresh replay. **Bloom Bounce > 8. Verify hold explanations** includes these checks. The general board-label check also verifies occupied-bud identity/state and face clearance throughout the full route suite; **9. Verify honey pots** runs that combined suite.

Verified on 7 November 2026: the combined suite passed all 24 routes at all three sizes, the focused Level 5 sequence, animated routes, hold interactions, honey states, intro and progression/save regressions. Report and final screenshots: `Logs/OccupiedBudVerification/verification-report.json`. Eleven implementation/test files match the isolated tested copy; the six original catalog/core hashes are unchanged. The main Editor compiled the new view successfully. Testing used isolated Editor saves, not a physical phone; no APK was built.

## Thirsty flower and leaf-switch artwork - 7 November 2026

`ThirstyBud.cs` replaces the faded thirsty texture in gameplay with a pink, drooping bud, curved stem, resting leaves, warm soil and a small outlined water drop. Water removes the cue and raises the flower into a fresh upright pose. The same vector element works full-size or beside a friend; its water-drop placement keeps the functional flower letter and the character's face clear. `BloomGame.WaterDrops` targets the actual head, animates recovery, and preserves reduced motion and Undo. Watered unused thirsty flowers retain their fresh pose; spent flowers still use the established open-flower artwork. Honey pots retain their separate stuck-lid treatment.

`GardenGlyph.cs` now draws leaf switches as rounded, raised pressure platforms with a curved leaf imprint. A shared flower uses one platform base; the base stays visible under a friend and gains a lowered, gold-rimmed pressed state. The matching leaf-and-number marker remains visible above the friend and on its gate. Gate doors separate to expose the path when open, then close when pressure is released. Marker decorations are hidden during hops so they do not appear to travel with a friend. Pip, Nori, home art and lily pads are unchanged.

The switch rule is unchanged: **a friend standing on Leaf 1 opens Gate 1; blooming a flower on that square does not press the switch.** Gate state is still checked at the start of each push/current phase. Hold explanations and the post-move status describe opening and release. The native solver confirmed zero solutions in each of levels 17–24 when its leaf switch is disabled, so the mechanic is necessary throughout those levels. No level IDs, layouts, revisions, save data or challenge-code formats were changed.

`RuntimeSmoke.GardenFeatures.cs` extends the existing verification menus with dry/fresh rendering, animated recovery, Undo, actual winning switch/gate routes, occupied markers, matching gate state, short hold copy, and the disabled-switch solver audit. It is included in menu **8. Verify hold explanations**, and the full combined menu **9. Verify honey pots**. The general board checks also validate these states on every tested route. This source update is not in APK 0.1.6.

Interaction follow-up, 8 November: once a hold explanation appears, `PieceInspector` now keeps it visible through pointer movement and release; the next tap dismisses it without spending a move. Movement before the hold threshold still cancels, and explicit cancellation/focus loss still dismisses. Hold-release regression checks include deliberate movement after the explanation appears. The development test runner now catches assertions in nested test iterators too, writes the failure report, and exits instead of leaving a stalled batch process. `LastDismissal` records the caller for diagnostics.

Final verification: all 24 hint-guided routes at three mobile sizes passed before the interaction follow-up. An intermittent legacy hold-release assertion then failed in the combined run; the exact triggering event was not captured. The post-hold movement weakness was corrected and the complete focused interaction suite passed on 8 November, including deliberate finger drift, watering, shared switches/gates, Undo, Level 5, hold/release, drag cancellation, multitouch and focus loss. Evidence is kept separately in `Logs/GardenFeatureVerification`: `interaction-report.json` is the final passing report, while `routes-and-earlier-hold-failure.log` preserves the route pass and earlier failure. Fifteen source/test files match the tested copy, and all six baseline catalog/core hashes are unchanged. These were isolated Editor checks; no physical-phone test or APK build was performed.

## Mallow and flower detail - 8 November 2026

Pip stays throughout the game. The original Nori and teal-roof cottage remain in levels 1–12. From level 13, the second friend is **Mallow**, a lavender garden puff with a cream face, small paws, rosy cheeks and a leaf sprig. Mallow's home uses the established cottage shape with a matching lavender roof. Happy, half-blink, closed-eye and three sad poses come from one vector body; Undo restores the appropriate expression. The voice setting also controls Mallow's quiet character reaction. Level 13 introduces the friend briefly, and replaying an earlier level restores Nori automatically.

**Keep `Nori` as the internal identifier.** `CompanionLook.cs` translates the second friend's display name, art, home palette and text at the UI boundary using `Level.number`. Rules, save files, `Levels.json`, catalog revisions and challenge codes intentionally retain their existing identifiers. Do not rename serialized pets to `Mallow`: that would break compatibility without improving presentation. `PetFace` exposes `DisplayName` and `ArtKey` but keeps existing `face-nori` node names for stable UI logic. `BloomGame`, hold explanations, level guidance and friend invitations apply the chapter-aware presentation mapping.

The editable artwork lives in `Tools/Art/mallow.svg`. Run `node Tools/export-mallow.cjs` from this Unity project to regenerate the six expression resources and matching home in `Assets/Resources/Art/mallow*.txt`; the exporter also writes SVG/PNG previews and a contact sheet under `Logs/MallowArt`. It defaults to the locally installed Codex Playwright package and Chromium; set `BLOOM_PLAYWRIGHT_PATH` and `BLOOM_CHROMIUM_PATH` to those installations on another workstation. These resources use the project's existing base64 PNG/`ArtBank` pipeline. Original Pip/Nori and cottage source art is untouched.

`BloomFlower.cs` refines ordinary flowers using native UI Toolkit vector drawing: six pink petals, the familiar golden centre, fine leaf veins, restrained highlights and a soft shadow. Petals unfurl over half a second with a slight stagger, a gentle stem sway and a brief few sparkles. The animation preserves the push timing and does not create an extra move. Unused buds stay closed, spent flowers stay open, and an echo flower returns to a bud while a charge remains. A watered thirsty bud transitions from its existing raised head position into this bloom. `OccupiedBud` uses the same settled art beside a friend without shrinking the character or restoring bottom captions.

`BloomGame.openingFlowerId` is a transient presentation marker, never saved. It preserves an open pose across the movement/water repaints and is cleared at the end of a turn or by `CancelTurn`. Reduced motion renders the final state immediately. Undo, Retry and level changes cancel the transient pose. Thirsty unused buds continue to use `ThirstyBud`, and honey pots keep their own lid/scent/spill animation.

`RuntimeSmoke.Mallow.cs` is available through the existing isolated runtime harness with `--bloom-mallow-only`. It checks actual chapter transitions and replay, matching homes and hold headings, three phone sizes, every expression, a real bad landing and Undo, disk reopen, intermediate flower frames, cancellation, reduced motion and both echo charges on a real winning route. The general board checks now validate chapter art and settled flower states throughout all 24 routes. Evidence and previews are stored in `Logs/MallowFlowerVerification`. This is a source update after APK 0.1.6; no APK is produced by this change.

Verification passed on 8 November 2026. `mallow-report.json` records the focused companion/flower checks (00:56:33 UTC). `full-regression-report.json` records all 24 winning routes at 360x640, 390x844 and 430x932, animated routes, intro/progression, hold/touch behaviour, thirsty/occupied flowers, switches/gates and honey-pot regressions (01:06:48 UTC). The real early/middle/open flower frames and chapter 12/13/24 previews were visually inspected. Thirty-eight runtime/art/style files match the isolated tested copy; the six baseline catalog/core hashes are unchanged. The main Unity Editor compiled successfully. These are Editor phone-size checks, not physical-device testing, and no APK was built.

## Android 0.1.7 - 8 November 2026

After the artwork checks, Rajesh approved creating the APK. `Builds/Android/BloomBounce-0.1.7.apk` and the identical `BloomBounce.apk` now contain all updates through Mallow and flower detail, including the earlier honey-pot, thirsty-bud, leaf-switch and hold-explanation work. This is build 8, ARM64 IL2CPP, non-development, Android 8+, target API 36, package `com.bloombounce.garden`. Older versioned APKs are preserved. The signing certificate matches 0.1.6, allowing an update installation with existing local progress.

Unity build `build-580832173a` succeeded at 01:18:38 UTC in 309.3 seconds with zero errors. Its two warnings were Editor MCP WebSocket disconnections during the long native/Gradle build; the connection recovered. The APK itself is **24,022,462 bytes**, SHA-256 `79468a51b8b5beb7b5878dcc27cb286d65408ff49606d39929fd32dae83eeabe`. The larger MCP build-summary size includes companion build outputs and is not the APK download size.

Fresh preflight checks passed 139,909 native inputs, 19,921 transitions, all 24 levels, required mechanics, save/replay/progression, challenge/reminder and launcher configuration checks. Package inspection verified signature/update-certificate compatibility, 16 KB ZIP alignment, ARM64 IL2CPP, non-development flags, API levels, the exact level catalog, all seven Mallow expression/home payloads, new flower/hold/honey/thirsty runtime metadata, and all three time-of-day icons and launcher Java classes. All 143 recorded source/package/settings hashes remained unchanged during the build. Reports and fingerprints are in `Logs/Android017Verification`; the main package report is `Logs/android-017-verification.json`. The preceding UI/animation checks remain in `Logs/MallowFlowerVerification`. This APK has not yet been played on a physical phone.

## Clearer text and coloured names - 8 November 2026

This source update follows APK 0.1.7. The existing APK remains unchanged and does not include these typography changes.

The game now uses one bundled **Noto Sans** family: Regular for ordinary text, actual Bold for names and headings. `BloomGame` sets the root font; `Game.uss` selects the bold face for headings, important controls and counters. This applies to the intro title, board, menus, settings, level picker and help. The small Level/footer text is slightly larger and darker, and flower-letter badges have explicit zero padding so the new face stays centred. The intro animation, characters and homes are preserved.

`GardenTypography.cs` owns the font resources and semantic accent palette. `PieceInspector.Target` carries an explicit accent, independent of its written explanation. Pip and Pip's home use dark amber, Nori teal, Mallow purple, flowers pink, water blue, honey amber, and stone/leaf pieces muted grey/green. Names are 17px Bold; explanations remain 15px Regular with a 4px gap. The short connector shares the heading colour. Text remains plain text, with no markup parsing, popup card or permanent bottom name. Colour reinforces each written name and is not needed to understand the rule.

Noto Sans does not contain the board's direction-arrow and checkmark glyphs. `BoardSymbol.cs` draws these marks as vectors, preserving direction, occupied-current markers and completed-home checks without depending on font fallback. Travel hides them using the same lifecycle as the previous labels. The Next level control uses a plain text label. Movement rules, level data, saves and challenge codes are unchanged.

Editable preparation steps, pinned upstream source, fontTools requirements and included OFL notices are documented in `Assets/Resources/Fonts/README.md`; run `Tools/prepare-noto-fonts.py` to prepare the two static faces. There are no runtime font downloads. The older Nunito files remain available for source history but are not selected by current UI code.

`RuntimeSmoke.Typography.cs` runs through the isolated runtime harness with `--bloom-type-only`. It checks the actual font on text controls, constrained text boxes, all 24 initial boards at three phone sizes, settings/info/picker/challenge entry, coloured Pip/Nori/Mallow holds, heading contrast, the intro, animated current routes and the existing complete hold/interaction suite. Automatic-height labels use tight glyph bounds, so the check deliberately does not compare those bounds to a full-font line box. Real screenshots are also inspected for layout and readability.

Verification passed on 8 November at 10:49:13 UTC: all 24 initial layouts at 360x640, 390x844 and 430x932, actual menus/holds, intro, animated level 11/24 routes, watering/occupied buds, gates, Undo and pointer/focus regressions. The small flower-label padding was corrected during preview review. The final report, screenshots and source hashes are in `Logs/TypographyVerification`. Thirty-seven runtime/font/style files match the tested copy; all six baseline catalog/core files and APK 0.1.7 remain unchanged. Heading colours passed the 4.5:1 contrast check against the board background. Unity compiled successfully. These were Editor checks, not a phone test; no new APK was built.

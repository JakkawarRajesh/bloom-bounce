# Bloom Bounce — Unity mobile gameplay

For the complete folder map, gameplay classes, level-data workflow, save format and handoff, start with the [repository README](../../../README.md). Settings now includes **Developed by Rajesh Jakkawar** below Choose level; attribution does not change application identity or save location.

Native Android/iOS project for Unity **6000.3.25f1**. It uses the approved rules v5 and all twelve puzzle-revision-4 gardens. On 27 October 2026, verification passed 2,216 reference input comparisons and save recovery. The latest downloaded-audio revision also passed all 12 runtime solutions, event-triggered audio, the quiet music ceiling, independent mute settings, lifecycle checks, and portrait layout/picking at 390x844, 360x640 and 430x932. See `Logs/RuntimeSmoke/runtime-report.json` and `Logs/Audio/source-verification.json`. The earlier Android development APK built with zero build errors, and its signature and manifest were verified; see `Logs/build-Android.txt` and `Logs/android-apk-verification.json`. Physical Android/iOS device testing remains to be done.

## Open and play

Current source changes (not yet packaged into an APK): the large title/dropdown header has been replaced by a gear button, centered level number, and info button. Tap the level number or Settings → Choose level to open the level selector. The info panel explains the selected garden's new mechanic or challenge and only includes mechanics present there, without revealing a solution.

Settings has independent Music, Sound, Voice and Vibration switches plus reduced motion. Music uses only the locally bundled CC0 **JRPG Piano** recording by Joth, with a low 0.045 gain, gentle fade-in and further ducking during effects. The bloom sound is an original one-second bright synth twinkle with an airy whoosh. Buttons use a soft droplet-like plip, with a lower variation for undo. Downloaded CC0 effects accompany jumps, landings, pond ripples, stone stops, sinking lilies, currents, home arrivals and level completion. Voice retains Pip and Nori's synthesized character reactions at reduced gain. Sources, licenses, preparation and cue timing are documented in [Tools/Audio/CREDITS.md](Tools/Audio/CREDITS.md); `Logs/Audio/mix-preview.wav` is an 18-second preview at the nominal game mix levels.

Pip and Nori blink independently through half-closed and closed eye poses. An invalid landing gives the affected character a sad face; an exhausted board makes the remaining friends sad. Undo, retry and level navigation restore the expressions from the current game state. Reduced motion disables blinking while preserving the meaningful sad expression. `Tools/export-expressions.cjs` renders face variants from the approved vector characters; the preview is `Logs/Expressions/expressions-preview.png`.

Android haptics use a brief pulse when supported, and iOS uses the system vibration. Each preference saves independently; existing muted saves remain muted for music and voice. Restart level retains earned charms. Physical device audio/haptics and safe-area behavior still need hardware testing. The existing 0.1.2 APK predates these header/settings/audio changes. Packaging remains on hold at the user's request.

1. In Unity Hub choose **Add project from disk** and select this folder.
2. Open it with Unity 6000.3.25f1. Let Unity import the packages.
3. Choose **Bloom Bounce → 1. Prepare mobile project**. This creates `Assets/Scenes/BloomGarden.unity` and configures portrait Android/iOS settings.
4. Open that scene and press Play. Tap/click a flower beside a friend. Undo and retry are free.
5. Choose **Bloom Bounce → 2. Verify native gameplay** before building.
6. For an automated Editor playtest, stop Play mode and choose **Bloom Bounce → 6. Run isolated runtime checks**. It uses a temporary save, checks all twelve levels, writes screenshots and its report to `Logs/RuntimeSmoke`, then stops Play mode. The normal player's progress is preserved.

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

The build script uses installed Android support, SDK, NDK and Java. A successful build creates `Builds/Android/BloomBounce.apk`. This is an ARM64 development APK for local playtesting, not a signed store release. The project targets Android 8 or newer and API 36. Unity/Gradle may require network access on the first build to populate dependency caches.

Copy `Builds/Android/BloomBounce.apk` to the phone's Downloads folder, open it in the phone's Files app, and tap **Install**. If Android asks, enable **Allow from this source** for that Files app, return to the APK, and continue installing. This is Android's per-source installation permission; no USB debugging is required for this method. See the [Android installation guidance](https://developer.android.com/studio/publish#unknown-sources).

Open **Bloom Bounce** from the phone's app list. Check readability, flower taps, animation, the level selector, next-level flow, background/resume and force-close/reopen on hardware. Phone saves start independently of Editor saves. ADB is an alternative only with an explicitly connected, authorized device; these build scripts do not install onto devices automatically.

## App icon

The app icon uses Pip and a pink bloom on a mint background. The Android APK includes custom adaptive, round, legacy and monochrome launcher artwork. Artwork sources and regeneration instructions are in `Tools/AppIcon/README.md`. The packaged icon preview is `Logs/AppIcon/apk-icon-preview.png`.

## Launch intro

Version **0.1.2** replaces the Unity splash with Bloom Bounce branding. Android's initial system launch window uses a cream background and the game artwork; once Unity renders, Pip hops toward a sleeping bud, nudges it, and jumps in surprise as it blooms. The welcome lasts about 2.8 seconds including its fade. Tap anywhere to skip. It respects mute and reduced-motion preferences, preserves the selected level and progress, and does not replay when returning from the background.

`Assets/Scripts/Runtime/BloomIntro.cs` builds and animates the welcome using the existing game art. `Assets/Editor/MobileLaunchTheme.cs` configures the generated Android launch theme for both older phones and Android 12+. `MobileBuild.Prepare` disables the Unity splash and logo. Android still controls its initial launch window; the custom animation begins with the first rendered game UI.

The versioned update is `Builds/Android/BloomBounce-0.1.2.apk`. Install it over the existing app, without uninstalling, to retain local progress. Runtime verification includes automatic handoff, blocked game input during the intro, tap to skip, reduced motion and resume. Preview frames are saved in `Logs/RuntimeSmoke/intro-sleepy.png` and `intro-bloom.png`. Physical phone launch timing still needs a device playtest.

## iPhone / iPad

Use the same project and Unity version with **iOS Build Support** on a Mac. Run `sh Build-iOS.sh` or choose **Bloom Bounce → 4. Export iOS Xcode project**. Open `Builds/iOS/Unity-iPhone.xcodeproj` in Xcode, choose your signing team and a connected device, then build and run. Signing identity and store credentials are intentionally not embedded. iOS compilation/signing and physical-device behavior are unverified until tested on that setup.

The provisional bundle identifier is `com.bloombounce.garden`; replace it with the identifier belonging to the release account before distribution. iOS minimum target is 15.0. Safe-area padding and portrait layout are shared across platforms.

## Source and behavior

The mobile gameplay screen uses a fixed header, a board sized from both available width and height, and a bottom control area above the system safe inset. Gameplay has no scroll container. Detailed rules, the charm description, and route checking live behind the info button; the centered level number still opens the level chooser. Flower labels are hidden while a friend occupies that tile so they do not overlap the character.

Every completed level gives Pip two happy hops with a burst of four-point sparkles behind him, directly over the garden. There is no completion card. The original Pip image is reused; Pip, Nori, their expression textures, and both home icons are unchanged. After 2.3 seconds, levels 1–11 automatically advance to the next garden. A completed next garden opens for replay while keeping its earned charm; unfinished next-level progress is resumed. Level 12 finishes the animation, stays on the solved garden, and offers All levels.

Next level remains available during the celebration to advance immediately. Undo, Retry, or choosing a different level cancels pending progression. Settings, info, and app background/focus loss pause the celebration countdown. Less motion shows still Pip and sparkles for the same brief interval, then advances. Opening a previously completed level through the chooser does not replay the celebration or automatically move away. These UI changes are in the Unity project; no new APK has been built for them.

Progress is saved locally on the device after every committed move, including the winning move before the celebration starts, and again on pause/focus loss/exit. A cold launch opens the first unfinished level: completing levels 1–3 and closing during level 3's celebration reopens at level 4. An unfinished attempt on that level retains its moves. Replaying an old completed garden does not move the main journey backward.

The level chooser is available by tapping the centered level number or Settings → Choose level. It displays the completion count, marks completed levels, and offers Replay level, Play level, or Continue level. Every selection of a completed level starts from its original board with zero moves and reset hints; completion records and charms remain earned. Continue journey returns from an old replay to the first unfinished garden. Once all twelve levels are completed, a cold launch starts a fresh replay of the last selected level, with all twelve completions retained. Existing save files remain compatible; no account or cloud service is used.

Save/resume/replay verification passed on 2026-10-29: native checks at 11:45:41 UTC (2,216 reference inputs plus save/replay cases), and the full twelve-level runtime run at 11:52:37 UTC. The runtime test actually reloads its isolated on-disk save after levels 1–3, confirms level 4 and three completion records, reloads a partial level 4, then exercises the Replay and Continue journey buttons. Final console: no errors or warnings. Preview evidence: `Logs/RuntimeSmoke/resume-after-three-levels.png` and `completed-level-chooser.png`.

Runtime checks cover all 12 solutions and automatic transitions; 360×640, 390×844 and 430×932 gameplay and victory layouts; simulated top/bottom safe insets; readable status text and touch targets; reduced motion; background/settings suspension; cancellation of delayed navigation; and audio/lifecycle regressions. The latest result is in `Logs/RuntimeSmoke/runtime-report.json`, with previews in `mobile-board-*.png`, `mobile-victory-*.png`, and `animated-victory.png`. Physical-device verification awaits the next authorized mobile build.

The Pip sparkle/automatic-progression run passed on 2026-10-29 at 06:36:31 UTC, with all 12 levels and no Unity console errors or warnings. The countdown uses foreground elapsed time and discards the first resumed frame so background time cannot skip the celebration.

- `Assets/Scripts/Core`: deterministic C# rules, solver, campaign, validator and save-data model; movement is independent of animation timing.
- `Assets/Resources/Levels.json`: the twelve approved boards and reasoning hints, synchronized from the browser reference.
- `Assets/Scripts/Runtime/BloomGame.cs`: UI Toolkit touch game, separate bloom/push/current/water phases, optional guidance, level selection, rewards and settings.
- `SaveStore.cs`: two alternating, checksummed local save slots. A committed turn is saved before animation, and progress is saved on pause/focus loss. An interrupted write can fall back to the previous complete slot.
- `Assets/Resources/Art`: embedded PNG textures generated from the approved prototype art. They are base64 TextAssets decoded once and cached; no runtime network or third-party image loader is needed.
- `Assets/Editor/MobileBuild.cs`: scene setup and Android/iOS/desktop-verification build commands.
- `Assets/Editor/NativeVerification.cs`: browser parity, all solutions, terrain dependencies, order independence, save recovery and regression checks.
- `RuntimeSmoke.cs`: opt-in development-player control/layout checks, using a separate temporary save. It does not certify physical touchscreen or iOS behavior.

The project uses Unity built-in modules, with no ads, purchases, analytics SDK, cloud save or third-party runtime packages. Music and effects are bundled recordings; character reactions are synthesized. Audio settings are independent and animation can be reduced. Original artwork provenance remains in the browser candidate's art README and the project asset register.

## Reproducible evidence

`Tools/export-reference.cjs` copies the approved level data and records every bud input at each reachable playing state as an independent browser-rule oracle. `Tools/export-art.cjs` renders the approved art through installed Chromium. Both are authoring tools, not mobile runtime dependencies; paths can be overridden with the documented Playwright/Chromium environment variables in the prototype README.

Successful native verification writes `Logs/native-verification.json`. Successful builds write `Logs/build-Android.txt` or the corresponding platform result. The optional desktop verification player accepts `--bloom-smoke --bloom-output <absolute folder>` and writes `runtime-report.json` and portrait screenshots. Do not interpret source files, generated fixtures or a zero-error editor import alone as proof that an APK was built or a device was tested.

Unity's documented runtime input handling and iOS workflow:
- https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-event-system
- https://docs.unity3d.com/cn/2023.2/Manual/iphone-BuildProcess.html

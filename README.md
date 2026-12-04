# Bloom Bounce

A portrait puzzle game by **Rajesh Jakkawar**, built in Unity for Android first, with an iOS target. Tap flowers to guide Pip and a companion home using water, rocks, lilies, currents, gates, honey pots and two-stage roses.

## Start here — developers and AI agents

This README describes the **current source as of 4 December 2026**. Read it before changing the project. It replaces the old chronology at the top of the README; that snapshot is retained in [project history](08_Project_Notes/README_History_2026-12-04.md) and is not current implementation guidance.

1. Open **07_Development/Unity/BloomBounce** in **Unity 6000.3.25f1**. The repository root is not the Unity project.
2. Read the [Unity operations guide](07_Development/Unity/BloomBounce/README.md), [latest feature audit](07_Development/Unity/BloomBounce/FEATURE_AUDIT_2026-12-04.md) and [authentication launch status](07_Development/Backend/AUTHENTICATION_LAUNCH.md).
3. Inspect the files in the responsibility map below. The gameplay screen is generated in C# using UI Toolkit; there is no board prefab, UXML screen or Canvas hierarchy to edit.
4. Preserve stable level IDs, save migrations, asset GUIDs and the approved Pip/Nori/home artwork. Mallow replaces Nori visually after level 12; the internal puzzle ID remains Nori.
5. Keep experiments and tests in an isolated project/save. Never replace a player's real save with test data. Check current user instructions before launching a full test pass or distributing a build.

## Current delivery status

| Item | Current state |
| --- | --- |
| Source version | **0.1.10**, Android version code **11** |
| Android build | **0.1.10 verified on 4 December**, 35,470,498 bytes; [build record and checksum](07_Development/Unity/BloomBounce/BUILD_0.1.10.md) |
| Previous verified APK | 0.1.9 / code 10, retained locally for comparison |
| Game | 24 gardens; deterministic rules, offline guest play and persistent progression |
| Accounts | Google, Facebook or guest after the intro; no email/password entry fields |
| Cloud | Firebase Auth/Firestore; optional account saves and player-ID challenges |
| Android icons | Morning 06:00–12:00; afternoon 12:00–19:00; sleeping at night; gently sad Pip after more than 48 hours away |
| Garden IQ | First-attempt, 0–100 game-performance rating; **not a validated human IQ test** |
| Validation | All 24 core levels, 10 runtime suites / 52 check groups, 6 security tests, emulator SDK integration, Android C#/Java/resource compilation passed |
| Distribution limits | Native Google/Facebook sign-in and real launcher/notification delivery still need phone testing; Facebook is limited to eligible app-role testers |
| iOS | Gameplay target exists; native provider integration, Xcode compilation and device verification remain outstanding |
| Monetization | No ads, purchases, subscriptions or economy SDK implemented |

The current source includes the provider-only chooser, cloud account support, screen-awake handling, first-attempt validation/checkpoint fixes, four Android icon looks and the hold-explanation layout correction. An installed older APK does not receive source changes automatically.

## Repository map

~~~text
Bloom_Bounce folder/
├── README.md                         Current entry point and developer handoff
├── .gitignore / .gitattributes       Generated/private exclusions and file handling
├── Bloom_Bounce.code-workspace       Optional editor workspace
├── 01_Game_Design/                   Rules, level reasoning and design decisions
├── 02_Playable_Preview/
│   ├── Expansion_24/                Authoritative editable level catalog + JS rules oracle
│   └── Validation_12/               Earlier playable UI, shared editable SVG art and history
├── 03_Video/                        Historical concept-film source
├── 04_Development_Checklist/         Dated audit notes
├── 05_Research/                     Design research
├── 06_Assets/                       Asset register and provenance
├── 07_Development/
│   ├── Backend/                     Firebase rules, tests, setup docs and unpublished web pages
│   └── Unity/BloomBounce/           Actual mobile project
│       ├── Assets/
│       │   ├── Branding/            Launcher PNGs, including four Android day/away looks
│       │   ├── Editor/              Build tools, platform hooks and verification fixtures
│       │   ├── FacebookSDK/         Vendored Meta Unity SDK and license
│       │   ├── Plugins/Android/     Google native bridge and Gradle templates
│       │   ├── Resources/           Levels, styles, fonts, audio, art and public client config
│       │   ├── Scenes/              BloomGarden.unity
│       │   └── Scripts/
│       │       ├── Core/            Pure rules, solver, campaign, rating and cloud merge
│       │       └── Runtime/         UI, presentation, input, local storage and services
│       ├── GooglePackages/          Pinned Firebase/EDM package archives for fresh checkouts
│       ├── Packages/                Unity dependency manifest and lockfile
│       ├── ProjectSettings/         Unity version and player configuration
│       ├── Tools/                   Art/audio/reference/icon exporters and editable sources
│       ├── Build-Mobile.ps1         Windows build entry point
│       ├── Build-iOS.sh             macOS export entry point
│       └── Start-UnityMcp.ps1       Optional local Editor MCP server
└── 08_Project_Notes/                 Decisions and historical README snapshot
~~~

Commit assets together with their .meta files. The pinned SDK archives are intentionally versioned; generated Firebase Maven artifacts are recreated by CloudSetup.PrepareAndroidLibraries. Unity Library/Temp/Logs/Builds, node_modules, player saves, Firebase CLI caches, signing keys and credentials are excluded. Ignored local audit screenshots and APKs are not available from a fresh clone.

## Run the game

Install Unity **6000.3.25f1** with Android Build Support, SDK, NDK and OpenJDK. Open the Unity folder, allow package import, then open **Assets/Scenes/BloomGarden.unity** and press Play. **Bloom Bounce → 1. Prepare mobile project** configures the project and creates the scene only if it is missing.

Git/network access is needed for the pinned MCP package and first Android dependency resolution. Firebase 14.1.0 and External Dependency Manager 1.2.190 are loaded from the checked-in GooglePackages archives. Meta Unity SDK 19.0.0 is under Assets/FacebookSDK. Mobile Notifications is pinned to 2.4.3. No external server is needed for guest gameplay.

Node.js is used for the independent JavaScript reference and backend tests. Java is also required for Firebase emulators. Python and browser rendering dependencies are authoring tools; they are not required for normal Unity play. Audio attribution and preparation are in [audio credits](07_Development/Unity/BloomBounce/Tools/Audio/CREDITS.md).

## Where to make changes

Paths in this table are relative to **07_Development/Unity/BloomBounce/Assets**.

| Area | Main files | Responsibility |
| --- | --- | --- |
| Puzzle behavior | Scripts/Core/Models.cs, Rules.cs | State model, simultaneous movement, watering, collisions, replay, validation; Rules.cs also contains Solver |
| Progress and scoring | Scripts/Core/Campaign.cs, PuzzleMastery.cs | Locks, completion, cards, immutable first attempts, settings and migrations |
| Cloud merge | Scripts/Core/CloudProgress.cs | Reward union, first-result preservation, IDs and conflict-safe merge |
| Game controller | Scripts/Runtime/BloomGame.cs | Startup, screen, input, commit/save, animated turns, dialogs, focus and screen-awake handling |
| Styling | Resources/Game.uss, BloomTheme.tss; Runtime/GardenTypography.cs | Responsive layout, readable type and colored bold names |
| Level picker | Runtime/LevelDropdown.cs | Short names, vertical-only scrolling, locked/replay states |
| Cards and IQ UI | Runtime/BloomGame.Album.cs, CardLandscape.cs, BloomGame.Mastery.cs | Earned-only collection, reveal/flip and scoring explanation |
| Piece inspection | Runtime/PieceInspector.cs, PieceHelp.cs | Hold gesture, pointer capture, short connected explanation and current-state copy |
| Characters and pieces | Runtime/PetFace.cs, CompanionLook.cs, OccupiedBud.cs, ThirstyBud.cs, HoneyPot.cs, RoseBloom.cs, BloomFlower.cs, GardenGlyph.cs | Expressions, chapter art, visible shared tiles and stateful visuals |
| Intro and victory | Runtime/BloomIntro.cs, BloomCelebration.cs | Animated brand/Pip/flower intro; Pip hops/sparkles and automatic next garden |
| Audio | Runtime/GardenFeedback.cs | Piano gain 0.045, independent music/effects/voice switches, bloom/droplet cues and haptics |
| Local persistence | Runtime/SaveStore.cs | Alternating checksummed save files and interrupted-write recovery |
| Accounts and sync | Runtime/BloomAccountUI.cs, GardenCloud.cs | Provider chooser, explicit guest import, per-account caches, transactions, inbox, sign-out/deletion |
| Native authorization | Runtime/GardenGoogle.cs, GardenFacebook.cs; Plugins/Android/BloomGoogleSignIn.java | Provider picker, nonce/cancellation, credential exchange and native sign-out |
| Sharing/reminders | Core/FriendChallenges.cs, GardenReminderPlan.cs; Runtime/BloomSocialUI.cs, FriendShare.cs, GardenReminders.cs | Offline challenge codes, share sheet, local opt-in notifications |
| App icon | Runtime/LauncherIcons.cs; Editor/TimeOfDayIcons.cs, IosTimeOfDayIcons.cs; ../Tools/AndroidIcons/ | Android aliases/receiver/clock; explicit iOS choices |
| Build hooks | Editor/MobileBuild.cs, CloudSetup.cs, MobileIcons.cs, MobileLaunchTheme.cs | Version/platform settings, Firebase Maven staging, manifest and launch branding |
| Tests | Editor/*Verification.cs; Runtime/RuntimeSmoke*.cs | Rule parity, saves, platform compilation and isolated runtime/account checks |

Runtime rows abbreviate Scripts/Runtime. The level authoring source is **02_Playable_Preview/Expansion_24/levels.json**. The player loads **Assets/Resources/Levels.json**, generated with **Tools/export-reference.cjs**, together with **Assets/Editor/Fixtures/reference.json**. Do not independently hand-edit these generated copies.

## Rules and progression invariants

Coordinates start at the upper left; adjacency is orthogonal. A valid flower activation acts on all adjacent active friends simultaneously. No arbitrary character dragging or direct movement is implemented.

| Piece | Rule |
| --- | --- |
| Ordinary flower | One use; pushes adjacent friends one tile away; a spent flower is unsafe |
| Thirsty flower | Needs water from its linked pond before use |
| Rock | Stops a push while the flower can still water a linked bud |
| Pond/lily | Bare water is unsafe; an intact lily supports a friend, waters its link on entry and sinks after departure |
| Current | One drift step after a valid activation; arrows do not chain indefinitely |
| Leaf switch/gate | Matching link IDs connect pressure switches and gates; follow Rules.cs for phase timing |
| Honey pot | Pulls friends toward it, requires no water; used honey is unsafe |
| Rose | First action opens halfway, second fully; the state persists and supports undo |
| Home | Accepts only its matching character; rescued friends no longer move |

Pip stays throughout. Nori appears through level 12; Mallow is displayed from level 13. Keep the internal Nori ID in existing levels/saves and map it through CompanionLook/Pet.GardenName.

Ponds begin at level 2, a companion at 3, rocks at 4, lilies at 7, currents at 10, honey pots at 13, switches/gates at 17 and roses at 21. Previously introduced mechanics remain meaningful in later boards. Terrain-removal and solution checks support the reasoning; perceived difficulty still needs player feedback.

Leaving the board, wrong homes, unsafe terrain and collisions can fail an attempt. Safe moves can also lead to an unsolvable state. Hints name a solver-verified next action and never autoplay. Undo and retry are free. There is no countdown timer, energy limit or paid hint system.

The fixed gameplay screen fits phone height without scrolling. The level chooser/dialog contents can scroll vertically. Keep >=44-unit touch targets and safe-area padding. Completed gardens replay from the start; future gardens are locked. Cards are awarded immediately on a character's first homecoming and only earned cards appear. The card reveal pauses play; victory uses Pip's sparkles rather than a completion card, then advances automatically.

## Saves, first attempts and accounts

SaveStore writes two alternating checksummed JSON slots beneath Unity's persistentDataPath. Guest progress stays in the base directory; authenticated caches use **accounts/{uid}**, with **account-id.txt** binding the active cache. Signing out returns to the separate guest save.

- SaveData schema is 1; settingsVersion normalizes to 2; journalVersion is 1. Fields include active, earned, progress, cards, unopenedCards, preferences, reminder settings and cloudSequence.
- Each progress row preserves its stable level ID/revision, move history, hints, attempt metrics, firstTry state and gardenRating.
- Cold launch chooses the first unfinished garden; partial moves resume. All-complete campaigns replay the last selected garden fresh.
- A win is saved before its animation. Moves, settings, pause/focus/quit save; active first-attempt time also checkpoints locally every 30 seconds without a cloud upload every checkpoint.
- Garden IQ uses route quality, counted hints, undo and active thinking time. First win/loss/restart seals the score; replay cannot replace it. Invalid/missing history stays unrated instead of inventing a fresh rated attempt. Pauses, dialogs, animations and hold-reading do not count as solving time. See the [exact rubric and validation](07_Development/Unity/BloomBounce/FEATURE_AUDIT_2026-12-04.md).
- Preserve schema/revision migration behavior. Unsupported save schemas currently start fresh, so any schema change needs an explicit migration. Checksums are corruption detection, not encryption or anti-cheat.

Google/Facebook authorization is optional. After the intro, signed-out players choose one provider or guest. Guest import into an account is explicit. The previous email/password service methods remain for earlier accounts, but are not exposed in the new entry UI.

Firebase project **bloom-bounce-6d3f0** uses Spark and Firestore asia-south1. Profile documents live at players/{uid}; private saves at players/{uid}/private/save; invitations at invitations/{senderUid}. Shared IDs are BB- followed by the Firebase UID. Cloud writes use a versioned transaction; stale devices cannot silently overwrite newer progress. Inspect CloudProgress.cs before modifying first-result merges.

Firebase client config, OAuth client IDs and the Meta client token are distributable app configuration. They are not admin credentials. Never commit Meta App Secrets, service-account keys, user tokens, signing keys or CLI credentials. Rules enforce authenticated ownership; tests must use **demo-bloom-bounce** on loopback. See [backend architecture and operations](07_Development/Backend/README.md).

## Change a level or mechanic

1. Edit Expansion_24/levels.json and its independent rules.js when behavior changes. Preserve IDs; increment affected level revisions for incompatible board changes.
2. Run the reference checks from the repository root:
~~~powershell
node 02_Playable_Preview/Expansion_24/verify.cjs
node 02_Playable_Preview/Expansion_24/reasoning-audit.cjs
node 07_Development/Unity/BloomBounce/Tools/export-reference.cjs
~~~
3. Review regenerated Levels.json and Fixtures/reference.json, then update Rules.cs, LevelGuide/PieceHelp and design notes as appropriate.
4. Verify actual solution paths, required terrain, wrong-home/collision behavior, undo and save migration. Never change expected hashes merely to suppress a mismatch.
5. For presentation changes, change the relevant Runtime class/Game.uss and preserve the approved characters/homes unless the user requests new artwork.

Generated raster art comes from Tools exporters and editable SVGs in Validation_12/art or Tools/AppIcon. Do not manually edit base64 image text. Preserve licenses and credit files. The early four/12-level browser prototypes and concept video are historical references, not the mobile runtime.

## Verification and evidence

The 4 December full audit passed **135,803 inputs / 19,393 transitions across 24 levels**, **10 runtime suites / 52 check groups**, **6 Firestore security tests**, native Firebase SDK integration and Android C#/Java/resources. Screenshots covered 320×568, 360×640, 390×844 and 430×932. [Audit scope, score formula and device limits](07_Development/Unity/BloomBounce/FEATURE_AUDIT_2026-12-04.md).

| Check | Entry point |
| --- | --- |
| Core parity | Unity: Bloom Bounce → 2. Verify native gameplay; Editor.NativeVerification.RunAll |
| Progress/rating | Editor.ProgressionVerification.RunAll |
| Runtime play | Unity: Bloom Bounce → 6. Run isolated runtime checks |
| Full audit | Editor.FeatureAuditVerification.RunAndExit, isolated Logs/AndroidBuild project |
| Android scripts/cloud SDK | Editor.FeatureAuditVerification.PlatformAndCloud |
| Launcher assets | Editor.LauncherIconVerification.RunAll; Tools/AndroidIcons/Tests/IconClockTest.java |
| Backend rules | From 07_Development/Backend: npm ci, then npm test |
| Provider/account UI | Editor.CloudUiVerification.RunAndExit --bloom-account-ui, local Auth/Firestore emulators |

Editor entry points above use namespace **BloomBounce.Editor**. The full audit requires its explicitly isolated checkout and uses temporary BloomSmoke saves. Start backend Auth/Firestore emulators before account suites: **npx firebase emulators:start --only auth,firestore --project demo-bloom-bounce** (ports 19099/18085). Use graphics-enabled batch mode for UI tests, not -nographics. These tests do not operate production users.

Local evidence is in Unity **Logs/FeatureAuditDecember04/**, including final-results.json, suite reports, screenshots, core reports, Java tests and Gradle logs. This directory is deliberately ignored. Test harness repairs and successful reruns are documented; a failed historical log is not the final result. Run checks relevant to a change and the requested release validation; avoid repeating an unchanged full pass unnecessarily.

## Build and deliver Android

From the Unity project, with that exact project closed in other Editor processes:
~~~powershell
.\Build-Mobile.ps1 -Target Android
~~~

Or use **Bloom Bounce → 3. Build Android playtest APK** in the Editor. MobileBuild.Prepare is the authoritative version/platform setup: **0.1.10/code 11**, package **com.bloombounce.garden**, ARM64 IL2CPP, minimum Android 8/API 26, target API 36, portrait. It runs core checks before packaging. Output: **Builds/Android/BloomBounce.apk** and **BloomBounce-0.1.10.apk**. Never label a build successful until the log, output and signature checks agree.

The current workstation has an isolated short-path build checkout at **Logs/AndroidBuild** (junction to a validation project under Unity Logs). It is not tracked. Sync reviewed source there before reuse; copying only scripts can miss metadata, assets or SDK templates. Do not start two Editors on the same physical project, including through different junction paths.

Build hooks stage Firebase's installed Maven artifacts, encode local repository URIs containing spaces, remove duplicate loose-AAR imports, disable development/debugging and unused analytics/advertising collection, and install four launcher aliases. A missing Firebase POM in an isolated copy is repaired by CloudSetup.PrepareAndroidLibraries, not by downgrading SDKs or disabling ownership rules.

Validate the APK with Android apksigner and zipalign, inspect package/version/ABI/min-target SDK, manifest privacy flags, all four launcher aliases, production Firebase project and release exclusion of Editor/test code. Record size, SHA-256 and signer certificate. The existing playtest SHA-1 is **ed1a55171a016911676a169c751814fccf5ad0cc**; preserving it allows update installation and matches the registered provider certificate. A fresh machine's debug key will differ—obtain the owner's existing key securely or register a separate test certificate. Never commit the key.

APKs are local artifacts, not Git source. Installing on a phone, publishing a GitHub release/store build, public hosting, billing changes and production migration are separate actions. iOS requires a Mac, iOS Build Support, Xcode and signing; Android automatic background icon switching does not apply to iOS's three explicit choices.

## Known limits and next checks

- On the phone: Google account picker/cancellation, Facebook app-role login, guest import, second-device restore/conflicts, deletion, launcher updates, opt-in notification delivery, sound/haptics, cutouts and screen-awake behavior.
- Android cosmetic alarms are inexact. Doze, force-stop and launcher caches can delay the day/away icon; reopening reconciles it. Time changes use local time, while inactivity uses monotonic time/boot tracking. Themed icons use launcher tint instead of colored skies.
- Meta app **2092738188336871** is unpublished. Public Facebook login requires its remaining review/setup; do not report it ready for everyone.
- Draft privacy/deletion pages under Backend/public are **not published or approved for publication**. Google consent support-email approval did not approve publishing those pages.
- iOS native providers and Sign in with Apple compliance/implementation are unfinished.
- No App Check enforcement, server-verified competitive scoring, comprehensive abuse prevention, backend-led provider revocation, paid backups or production SLA has been implemented. Spark is quota-limited.
- MCP is optional Editor tooling: Start-UnityMcp.ps1 and Bloom Bounce → Connect local Unity MCP use pinned v10.3.0 at 127.0.0.1:8080/mcp. Check actual tool availability; a running server alone does not prove the assistant is connected.

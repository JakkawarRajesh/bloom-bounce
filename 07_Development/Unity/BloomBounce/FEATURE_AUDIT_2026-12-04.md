# Feature audit — 4 December 2026

Scope: verify Garden IQ, repair time-based Android icons, add sad Pip after two days away, and check the current feature set. No APK was produced during this audit. The owner subsequently approved packaging: see the separate [verified 0.1.10 build record](BUILD_0.1.10.md).

## Changes

- Android has Morning, Afternoon, Night and Missing launcher aliases. Missing shows a cloudy sky and a gentle sad face after **more than 48 hours** without foreground activity. Opening the app restores the current local-time scene.
- Active sessions refresh once per minute and record foreground exit. The alarm window is ten minutes instead of thirty; it targets the earlier of a day-part boundary and the inactivity threshold. No daily alarms continue while Missing is displayed.
- Monotonic time and a boot counter protect against same-boot clock edits. Reboots use the saved UTC age, then re-anchor. A receiver never counts as a visit. Foreground and receiver updates are serialized so an older alarm cannot overwrite a new visit. The fixed application round icon is removed during export so the selected alias supplies adaptive artwork.
- Negative/non-finite first-attempt statistics and out-of-range saved ratings are excluded without granting another first try. Invalid clock samples are ignored. A local 30-second checkpoint limits lost thinking time after abrupt termination; moves, pauses and exits also save.
- Gameplay character and home artwork are unchanged.
- A redundant safe-area layout refresh no longer dismisses a held piece explanation. Actual size/inset changes still cancel stale touch targets safely.

## Garden IQ rubric

This is a **0–100 Bloom Bounce gameplay rating**, not a validated intelligence test or a clinical IQ number. The UI explains that distinction. It cannot account for age, accessibility needs, interruptions or prior puzzle experience.

For a verified shortest solution of `n` blooms:

| Component | Calculation | Maximum |
| --- | --- | --- |
| Route | `60 × n / max(n, moves − undos)` | 60 |
| Hints | `20 × n / (n + hints)` | 20 |
| Undo | `10 × n / (n + undos)` | 10 |
| Active time | `10 × (30n) / max(30n, active seconds)` | 10 |

The rounded total is multiplied by the fraction of characters already home and rounded again. The displayed rating is the equally weighted rounded mean of recorded first attempts. An optimal unassisted solution within its time allowance earns 100; taking twice that time earns 95. A failed attempt with nobody home earns zero.

A win, loss or restart after a move/hint seals that first attempt. Replays can earn missing cards but cannot replace the score. Repeated taps on an already displayed hint do not add hints. Pauses, lost focus, animations, dialogs and hold explanations do not accrue thinking time. Legacy attempts with unknown history remain unrated. The first result accepted in the cloud takes precedence; divergent concurrent unfinished branches are excluded. These are client-calculated saves, not a server-verified competitive anti-cheat system.

## Verification

The existing isolated project at `D:\Rajesh\Bloom_Bounce folder\Logs\AndroidBuild` uses fresh temporary player saves. `FeatureAuditVerification.RunAndExit` runs core checks and ten runtime suites. Inspection includes the thirsty-flower/gate and occupied-bud sub-suites. Reports/screenshots are archived under `Logs/FeatureAuditDecember04`. Firebase tests use loopback emulators, not real player accounts. The fixtures use touch IDs and controlled focus so desktop mouse movement or task switching does not impersonate mobile input; explicit focus-loss tests still exercise the normal cancellation path.

**Result: all ten runtime suites passed, comprising 52 check groups.** The 24-level core comparison passed 135,803 inputs and 19,393 transitions. The final progression/IQ regression run passed, including missing/invalid metrics and legacy save migration. All six Firestore security tests passed, including Google owner isolation and rejected unverified uploads. Actual Firebase Unity SDK transactions passed against local emulators: second-device restore, stale-write rejection, player-ID challenges, sign-out and disposable-account deletion. The provider UI also passed a Google emulator fixture, cancellation and explicit guest import at four portrait sizes; this does not certify the native Google/Facebook picker.

Android non-development C# and the launcher Java sources compiled successfully. The Java clock tests passed 2,304 timezone/DST assertions, all 24 hours and 72 inactivity transitions. The four-scene adaptive/themed packaging checks passed. Detailed reports and screenshots are in `Logs/FeatureAuditDecember04`; `summary.txt` preserves the initial failures and successful reruns. The long-running interactive Editor was restarted in graphics batch mode to finish the remaining suites without repeating completed routes. A stale rose-counter assertion was corrected to expect the existing `0/2` completed-step display.

Gradle's native Java compilation and Android resource/manifest processing passed against the cached export, without running APK packaging tasks. The first offline attempt needed uncached provider dependencies; the next attempt exposed missing Firebase POM files in the isolated generated repository. Restaging the installed SDK metadata, as the normal `MobileBuild` path already does, resolved it. The audit entry point now stages that metadata too. The existing 0.1.9 APK hash remains `259e8f1d24317370de7093d1435b92c04187c70b63da46220efd45081ac53b42`.

| Feature | Coverage |
| --- | --- |
| 24 levels | Reference input/transition parity, complete solutions and required mechanics |
| Progress | Sequential locks, next unfinished level, fresh replay, damaged-save recovery and migrations |
| Garden IQ/cards | Known numerical results, immutable first attempts, timing exclusions, invalid metrics, ownership/reveal/flip and reload |
| Mobile UI | Four portrait sizes from 320×568 to 430×932, insets, charm alignment, text/touch bounds, chooser and dialogs |
| Presentation | Intro, bloom/jump/celebration, blink/sad expressions, Mallow, occupied tiles, hold explanations, hints and reduced motion |
| Audio/settings | Low-gain piano configuration, event triggers, independent mute and saved preferences |
| Social | Challenge codes, locks, fresh attempts, opt-in reminders/time/two-reminder cap, player-ID inbox |
| Accounts/cloud | Provider/guest UI, guest import, logout/delete, owner isolation, second-device restore and stale-write rejection |
| Android icons | 2,304 time-zone/DST assertions, 24 hours, 72 inactivity transitions, clock edits/reboot/upgrade, Java and packaging |

## Platform/device limits

- Battery saving, Doze, force-stop and launcher caches may delay icon changes. The ten-minute window is not a universal delivery guarantee. Reopening reconciles it. Themed launchers intentionally tint monochrome artwork instead of showing full-color skies.
- First install defaults to Morning. An upgrade without a timestamp starts a new inactivity interval instead of guessing past activity.
- iOS retains three explicit icon choices; Android's automatic background switching does not apply. Windows cannot validate Xcode/iOS binaries.
- Native Google/Facebook login, real notification delivery, launcher switching, hardware audio/haptics and native cutouts need phone acceptance testing. Meta remains unpublished, restricting Facebook to app-role testers.
- At audit completion the existing APK was unchanged. These fixes were subsequently packaged in the approved 0.1.10 build; physical-phone acceptance remains pending.

References: [Android alarm timing](https://developer.android.com/develop/background-work/services/alarms), [launcher notes](Tools/AppIcon/README.md), [authentication launch checklist](../../Backend/AUTHENTICATION_LAUNCH.md).

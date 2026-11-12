# Chapter two: levels 13-24

> Historical design and verification record. The 9 November [rose and pond update](Rose_and_Pond_Update.md) supersedes the water-gated jars and resetting echo flowers below. Levels 17 and 21-24 now have revision 2. The newly approved audit passed after linking level 17's pond to flower I; consult that update for current results. Old solution counts and traces below remain historical.

Source update, 1 November 2026. After Rajesh approved the build, all 24 levels were packaged and verified in Android APK 0.1.5.

## New mechanics

- Levels 13-16 introduce blue bellflowers. A bell pulls every active friend exactly two squares away in the same row or column one square closer. Adjacent or diagonal friends stay still. Stones and closed gates safely block the pull. The bell rings once and waters adjacent ponds.
- Levels 17-20 introduce matching leaf switches and vine gates. Gate state uses friend positions at the START of each push/current phase. Arriving on a leaf opens the NEXT phase; leaving closes the NEXT phase. A closed gate blocks entry safely, but an occupant may leave. A rescued friend no longer holds switches. Leaves may share a closed bud's tile, indicated by L1.
- Levels 21-24 introduce echo buds. The counter shows 2/2, 1/2 or 0/2 blooms remaining. The first use closes again, leaving a standable bud; the second stays open and blocks landings. Both blooms trigger pond ripples and one current step. A bud cannot be both echo and bell.

All later levels retain every earlier mechanic. For each new board, removing water links, rocks, lilies or currents yields zero winning sequences. Replacing bells with ordinary push buds yields zero. From level 17, removing leaves while gates stay closed yields zero; from 21, making echo buds single-use yields zero.

## Difficulty contract

The selected levels are ordered by three structural measures. None decreases from one level to the next, and at least one strictly increases. Level 12's baseline is 9 blooms, 7 meaningful decisions and 6 delayed decisions.

Minimum blooms measures planning depth, not a move limit or timer. A meaningful decision has a winning option and a physically safe but ultimately losing option. An immediately fatal tap does not count. A delayed decision has a losing option that still permits at least one more physically safe move. Decision counts are the MINIMUM across ALL winning routes, not just a hand-picked solution.

The independent full-state rules engine cross-checks the fast authoring solver. These are structural difficulty checks, not a guarantee of human-perceived difficulty. Player feedback is still needed for pacing and discoverability. Multiple valid action orders are deliberate; the goal is reasoning rather than memorizing one hidden sequence.

| Level | Garden | Minimum blooms | Meaningful decisions | Delayed decisions |
|---|---|---:|---:|---:|
| 13 | A bell across the garden | 11 | 8 | 7 |
| 14 | Ripple before the ring | 12 | 8 | 8 |
| 15 | A flower kept for later | 13 | 8 | 8 |
| 16 | Two paths, one chime | 13 | 9 | 8 |
| 17 | Hold the leaf | 14 | 9 | 8 |
| 18 | Between push and drift | 14 | 10 | 9 |
| 19 | After you, little friend | 14 | 11 | 10 |
| 20 | The patient gatekeeper | 14 | 12 | 12 |
| 21 | An echo for the journey | 15 | 13 | 13 |
| 22 | Once more, little flower | 17 | 13 | 13 |
| 23 | Hold, echo, then home | 17 | 14 | 13 |
| 24 | The garden symphony | 18 | 16 | 16 |

## Player reasoning and example solutions

These walkthroughs are developer spoilers. In-game help reveals assistance progressively.

### 13. A bell across the garden

Blue bells pull from two squares away. Bring both friends home. Find a safe landing halfway to a blue bell. Adjacent friends do not move when it rings.

Example winning route: H J L K E D A I P O N. There are 210 winning action sequences and 215 reachable playing states.

- Bloom J: bell pulls from range two; waters E.
- Bloom K: stone holds Nori; lily sinks on departure.
- Bloom A: bell pulls from range two; Pip arrives home.
- Bloom N: Nori arrives home.

### 14. Ripple before the ring

Plan the pull after the ripple. A dry bud cannot help yet. Water the thirsty flower before committing to its part of the route.

Example winning route: A M B E C F H D G I J N. There are 350 winning action sequences and 262 reachable playing states.

- Bloom A: waters M.
- Bloom B: bell pulls from range two.
- Bloom E: stone holds Nori.
- Bloom H: lily sinks on departure.
- Bloom J: Nori arrives home.
- Bloom N: Pip arrives home.

### 15. A flower kept for later

Keep a landing flower closed until its visitor has passed. An opened flower blocks a landing, so a useful bloom may need to wait.

Example winning route: D H F E K L M G A B C N J. There are 90 winning action sequences and 358 reachable playing states.

- Bloom F: bell pulls from range two.
- Bloom E: stone holds Nori.
- Bloom M: waters G.
- Bloom C: Nori arrives home.
- Bloom N: lily sinks on departure.
- Bloom J: Pip arrives home.

### 16. Two paths, one chime

Watch both friends: one pull can change two routes. Track every affected friend, including the friend who is waiting.

Example winning route: C L B E A D G H F I J K O. There are 333 winning action sequences and 154 reachable playing states.

- Bloom B: bell pulls from range two.
- Bloom E: stone holds Nori.
- Bloom G: waters K.
- Bloom J: lily sinks on departure.
- Bloom K: Nori arrives home.
- Bloom O: Pip arrives home.

### 17. Hold the leaf

One friend holds Leaf 1 while the other passes Gate 1. A friend at home stops holding leaves. Cross the gate before saying goodbye.

Example winning route: I J G K H L M B C D E F A N. There are 14 winning action sequences and 167 reachable playing states.

- Bloom J: waters G.
- Bloom G: bell pulls from range two.
- Bloom K: stone holds Nori.
- Bloom H: lily sinks on departure.
- Bloom A: bell pulls from range two; Pip arrives home.
- Bloom N: Nori arrives home.

### 18. Between push and drift

A gate checks its leaf before each push and each current step. A leaf arrival affects the next phase. It cannot open a gate for the same simultaneous push.

Example winning route: M C N K H J G E A O L I F B. There are 16 winning action sequences and 418 reachable playing states.

- Bloom M: waters C.
- Bloom N: bell pulls from range two.
- Bloom K: stone holds Nori.
- Bloom H: lily sinks on departure.
- Bloom A: bell pulls from range two; Nori arrives home.
- Bloom B: Pip arrives home.

### 19. After you, little friend

Hold the leaf until your friend has crossed, then plan your own exit. Standing on a closed bud is allowed; opening it too early can cut off your partner.

Example winning route: E I G F H B L M N C D P K J. There are 120 winning action sequences and 296 reachable playing states.

- Bloom E: waters H.
- Bloom G: bell pulls from range two.
- Bloom F: stone holds Nori.
- Bloom H: lily sinks on departure.
- Bloom D: Nori arrives home.
- Bloom J: Pip arrives home.

### 20. The patient gatekeeper

Check the gate, the current and both landings before you bloom. A closed gate stops entry safely. A friend already inside can still leave.

Example winning route: D N O K H L M J G B A I C F. There are 126 winning action sequences and 282 reachable playing states.

- Bloom N: bell pulls from range two.
- Bloom O: waters J.
- Bloom K: stone holds Nori.
- Bloom H: lily sinks on departure.
- Bloom C: Pip arrives home.
- Bloom F: Nori arrives home.

### 21. An echo for the journey

Echo buds bloom twice. Keep their second bloom for the return journey. The counter shows blooms remaining. Save one for a later visit.

Example winning route: O N Q J N E D I G C A F H G P. There are 68 winning action sequences and 514 reachable playing states.

- Bloom N: echo activation; waters J; stone holds Nori.
- Bloom J: bell pulls from range two.
- Bloom N: echo activation; lily sinks on departure.
- Bloom G: echo activation.
- Bloom F: echo activation.
- Bloom G: echo activation; Nori arrives home.
- Bloom P: Pip arrives home.

### 22. Once more, little flower

An echo bud stays safe after its first bloom, but not its second. The second bloom stays open. Check who still needs to land on that square.

Example winning route: B G O L H P L J D Q M K E B C D F. There are 1428 winning action sequences and 555 reachable playing states.

- Bloom B: echo activation.
- Bloom G: echo activation.
- Bloom L: echo activation; waters P; stone holds Nori.
- Bloom P: bell pulls from range two.
- Bloom L: echo activation; lily sinks on departure.
- Bloom D: echo activation.
- Bloom B: echo activation.
- Bloom D: echo activation; Nori arrives home.
- Bloom F: Pip arrives home.

### 23. Hold, echo, then home

Time the echo so one friend holds the gate while the other leaves. Plan the gate crossing while keeping the return bloom available.

Example winning route: H G B L G M O K N R Q P I A S M N. There are 1848 winning action sequences and 1758 reachable playing states.

- Bloom G: echo activation; waters L; stone holds Nori.
- Bloom L: bell pulls from range two.
- Bloom G: echo activation; lily sinks on departure.
- Bloom M: echo activation.
- Bloom O: echo activation.
- Bloom N: echo activation.
- Bloom A: Pip arrives home.
- Bloom M: echo activation.
- Bloom N: echo activation; Nori arrives home.

### 24. The garden symphony

Two friends, one final plan. Every kind of flower and terrain matters. Work backward from both homes, then connect the water, pull, gate and echo steps.

Example winning route: D G J C G N S K B F I P H N S Q M P. There are 672 winning action sequences and 2618 reachable playing states.

- Bloom D: echo activation.
- Bloom G: echo activation; waters C; stone holds Nori.
- Bloom C: bell pulls from range two.
- Bloom G: echo activation; lily sinks on departure.
- Bloom N: echo activation.
- Bloom S: echo activation.
- Bloom K: echo activation.
- Bloom P: echo activation.
- Bloom N: echo activation.
- Bloom S: echo activation.
- Bloom M: Pip arrives home.
- Bloom P: echo activation; Nori arrives home.

## Save and UI contract

Original level IDs, layouts and revision 4 remain unchanged; garden-13 through garden-24 use revision 1. An old completed twelve-level save resumes at 13. Completed replays start fresh and retain charms. Progress, friend challenges and reminders use the full catalog. Completing 24 stops auto-progression without wrapping.

Pip, Nori, their expressions and cottage artwork are unchanged. New features use GardenGlyph vector art and counters/text as well as color. Six-by-six boards use a compact layout; gameplay must fit without scrolling and retain 44-unit touch targets. The existing Pip sparkle celebration and automatic next-level flow remain.

## Developer handoff

- Complete authoring catalog and independent rules: 02_Playable_Preview/Expansion_24/levels.json and rules.js.
- Validation_12 remains the frozen legacy browser preview and art source; its HTML does not render chapter two.
- reasoning-report.json records measured metrics, routes, dependencies and exact turn traces.
- verify.cjs independently checks both solvers and the monotone difficulty contract. reasoning-audit.cjs counts choices on all winning routes.
- author-levels.cjs, seed-echo.cjs and finalize.cjs are optional offline authoring tools, not runtime dependencies. Their local search-*.json scratch files are ignored. Do not blindly regenerate the approved catalog; change revisions and review every changed puzzle.
- Core/Models.cs adds bell/echo flags and linked gate/leaf arrays. Core/Rules.cs remains pure. Echo counts derive from repeated IDs in used history; gates derive from active positions. Undo/replay has no hidden timer.
- Runtime/GardenGlyph.cs supplies new art; BloomGame.cs paints movement frames; LevelGuide.cs supplies rules; Resources/Game.uss supplies the compact layout.
- Tools/export-reference.cjs exports all 24 levels and exhaustive input parity fixtures.
- Run native gameplay, expansion, social and isolated runtime checks. Runtime checks use a separate save folder.
- Physical Android/iOS behavior, performance and perceived difficulty require device feedback after an approved build.


## Verified expansion status - 1 November 2026

- Independent JavaScript audit passed: original 12 boards unchanged; all new mechanic-removal checks leave zero solutions; all three difficulty measures never decrease and at least one increases each level.
- Unity native parity passed for all 24 levels: 139,909 inputs and 19,921 changed transitions.
- Targeted expansion checks passed: original completed saves resume at 13, old replays stay fresh, new share codes work, bell range and stops, echo recharge/landing/replay, and gate phase timing.
- Full isolated Unity Play-mode suite passed at 2026-11-01T12:06:00.0100750Z: all 24 solutions and automatic transitions, intro, audio, expressions, completion effects, save/reopen/replay, settings, challenges and reminders.
- Final focused visual checks passed at 2026-11-01T12:09:08.8115670Z: new mechanics at 360x640, 390x844 and 430x932; 44-unit touch targets; no gameplay scrolling; simulated safe insets; echo counters remain accurate and do not cover friends.
- Local reports and four final previews: Unity project Logs/ChapterTwoVerification. Tests ran in an isolated Unity project copy because the live MCP session was unstable. Normal player saves were not used.
- Approved APK 0.1.5 now includes this expansion. The existing 0.1.4 APK remains unchanged; phone playtesting is the next validation step.

To play, let Unity import/recompile, press Play, tap the centered level number and choose 13. The chooser exposes every level for review.

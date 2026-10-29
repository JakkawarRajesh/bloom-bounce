# Bloom Bounce development readiness checklist

Audit date: 15 October 2026. Scope: the Bloom Bounce concept film, illustrated rules, existing interactive demonstration, puzzle logic, rewards, player experience, commercial assumptions, and mobile development readiness.

**Readiness decision: the concept supports a small validation prototype, but full production is premature.** The demonstrated puzzles work. Rule consistency, durable saves, content depth and the working name need attention before committing to a larger build.

All 40 items below have been reviewed: **12 Pass, 12 Gap, 8 Decision, 8 Unverified**. Pass applies only to the stated scope. Decision means a concrete proposal is documented, not that it has been approved or implemented. Unverified items need players, devices, a finished build or commercial evidence.

The existing game demonstration and film have not been modified. Audit scripts and this checklist are the only new work. The proposed changes below would become the specification for a subsequent development task.

| ID | Check | Status | Evidence or required action |
|---|---|---|---|
| 01 | Goal and win condition are clear | Pass | Every creature must reach its own home; any valid solution counts. |
| 02 | Thinking, doing, immediate reward, permanent reward, retry all exist | Pass | All five are represented in the concept. Permanent storage remains a separate gap in item 23. |
| 03 | One tap has a predictable direction and distance | Pass | Four directions tested; movement is exactly one grid cell away. |
| 04 | Orthogonal and diagonal adjacency are consistent | Pass | Diagonal and distant creatures stay still. |
| 05 | Used, occupied, invalid and distant bud taps are defined | Pass | Current behavior tested. Distant taps are spent; proposed refinement R3 changes this. |
| 06 | Landing on an unopened bud is defined | Pass | It is legal; the occupied bud cannot activate. |
| 07 | Water, edges, stones and grown flowers are handled | Pass | Each hazard was exercised in a small test fixture. |
| 08 | Simultaneous moves and creature collisions are defined | Pass | Four creatures move away together; an active stationary creature blocks a landing. Rescue bookkeeping is a separate defect. |
| 09 | Saved creatures and another creature's home have clear rules | Gap | Saved creatures remain visible but no longer block cells. Define their departure into the home. |
| 10 | Win, failure and undo resolve consistently across every creature | Gap | Reordering creatures changes the rescue count on the same failed turn. |
| 11 | Invalid level data is rejected before play | Gap | Duplicate IDs are accepted; starting at home does not initialize as rescued. No level validator exists. |
| 12 | Beginner board is solvable and its alternatives are understood | Pass | ABC is the shortest solution; ABDC and ADBC also win under current rules. |
| 13 | Two-creature board is solvable and requires planning | Pass | BCA is its only winning sequence under current rules. |
| 14 | Unwinnable states are detected and explained consistently | Gap | Demo marks dead ends failed; film engine leaves 12 reachable but unwinnable states across its two boards marked playing. |
| 15 | Solver and hints remain responsive as levels grow | Gap | Solver repeats equivalent states and enumerates every winning route. See measured growth below. |
| 16 | Hint content explains a reason instead of only giving a move | Pass | The existing single-board hint explains why a bud pushes Pip in the useful direction. General hints still need implementation. |
| 17 | Learning sequence introduces rules without ambiguity | Decision | Proposed six-step learning sequence below; not yet authored as six playable levels. |
| 18 | Later levels have reasoning variety, not only larger grids | Gap | Only two full puzzles exist. More creatures alone does not establish depth. |
| 19 | Level authoring, validation and difficulty criteria are defined | Gap | Authoring acceptance criteria are proposed below; no content pipeline exists. |
| 20 | Film, demonstration and proposed product agree | Gap | Separate rule implementations, different dead-end handling and proposed distant-tap change need reconciliation. |
| 21 | Undo and retry preserve the correct state | Pass | Existing demo restores moves and buds; earned charm survives session undo and retry. |
| 22 | Collectibles are awarded once per newly solved level | Gap | One boolean covers one demo reward. A per-level award ledger and duplicate-event protection are missing. |
| 23 | Rewards survive reload, restart, save failure and replay | Gap | Restoration works when host widget state is supplied. Standalone durable saving is absent and malformed saves are accepted. |
| 24 | Garden sets and collection economy are feasible | Decision | Proposed 30-board validation MVP, five sets of six charms, modular art and no duplicate farming. |
| 25 | Daily puzzles and sharing have precise rules | Decision | Defer daily mode; proposed fixed board IDs and spoiler-free sharing below. |
| 26 | Touch targets, small screens and one-handed use are planned | Unverified | No native mobile interface or device testing. Portrait acceptance criteria supplied below. |
| 27 | Color, motion, sound and accessibility options are planned | Unverified | Existing demo has text labels and reduced-motion CSS. Product accessibility requires implementation and device checks. |
| 28 | Feedback distinguishes a harmless tap, a useful move and a mistake | Decision | Separate neutral invalid-tap feedback, bloom feedback, rescue feedback and explained failure. |
| 29 | Gen Z appeal and comprehension are tested with people | Unverified | No target-player study. Cute visuals alone do not establish Gen Z appeal. |
| 30 | Originality and closest competitors are checked honestly | Gap | Related mechanics and similar published names exist. World-first novelty and name clearance are not established. |
| 31 | Retention and market success claims have evidence | Unverified | No player cohort or revenue data. Proposed measurements below. |
| 32 | Rewarded ads preserve free undo, retry and core play | Decision | Keep the prototype ad-free; later offer explicitly optional hints and cosmetics. |
| 33 | Revenue assumptions and economy can be measured | Unverified | No price tests, ad fill, eCPM, payer conversion or acquisition costs. |
| 34 | Mobile store, privacy and purchase requirements are accounted for | Unverified | Current official requirements reviewed; compliance depends on the actual SDKs, age audience, regions and release build. |
| 35 | MVP, later features and out-of-scope features are separated | Decision | Prototype first; 30-board MVP second; daily content and commercial integrations later. |
| 36 | Engine, authoritative rules and source ownership are specified | Decision | Proposed Godot 2D candidate and one deterministic rules module. Engine/device export remains to be validated. |
| 37 | Performance, offline play and interruption handling are planned | Unverified | No mobile build; proposed budgets and interruption tests below. |
| 38 | Test coverage includes edge cases and regressions | Gap | Existing checks plus 20 focused audit checks pass within scope; reproduced defects and production gaps remain. |
| 39 | Asset and dependency licensing is checked before shipping | Unverified | Film assets exist, but there is no shipping asset manifest, font audit or engine/SDK license inventory. |
| 40 | Clear gates determine whether to prototype, build or release | Decision | Concrete gates below; production and release gates are not yet met. |

## Evidence and boundaries

The two existing verification scripts pass. The additional audit contains 20 passing checks, including 97 state/action comparisons against a separately written physical rule model across all 27 reachable states of the two supplied boards. These comparisons verify positions, consumed buds and terminal outcome; rescue counts on failed turns were checked separately and expose a defect. This is exhaustive for these small boards, not for all possible future levels.

The script embedded in the visible interactive demonstration matches the local script tested. The film is a concept walkthrough, not a mobile application. Its successful export does not validate touch input, purchases, mobile performance or retention.

Reproducible files:

- `work/bloom-bounce/readiness-audit.cjs` — audit harness; run with `node work/bloom-bounce/readiness-audit.cjs` from the workspace.
- `work/bloom-bounce/readiness-evidence.json` — state counts, findings and solver measurements.
- `outputs/Bloom_Bounce_Audit_Evidence.json` — saved copy of the audit results for review.
- `work/verify-bloom-film.cjs` and `work/verify-bloom-bounce.cjs` — existing checks.
- `outputs/Bloom_Bounce_Film/src/rules.ts` — film rule model reviewed.
- `work/bloom-bounce-script.js` — interactive demonstration reviewed.

### Verified puzzle results

| Board | Reachable states | Valid winning sequences | Meaning |
|---|---:|---|---|
| Beginner | 16 | ABC; ABDC; ADBC | ABC is the unique shortest solution. D is unnecessary in the other two. |
| Two creatures | 11 | BCA | Moving Nori into position before using the shared bud is necessary. |

Never reject a win because it differs from a recorded solution. Evaluate the board state. Do not penalize players for a valid longer solution in the core mode.

Both examples take three useful taps. They demonstrate the mechanic, not a complete difficulty curve. Future puzzles need different numbers of buds, useful moves, dependencies and solutions.

## Findings that affect development

| Finding | Reproduction and consequence | Required resolution |
|---|---|---|
| F01 Rescue count depends on data order | On the two-creature board, tap A first. Ordering pets Pip then Nori saves Pip before failure; reversing the array reports nobody saved. Both fail, but the counter differs. | Calculate all destinations and per-creature results before deciding the overall outcome. A data-array reorder must not alter play. |
| F02 Saved creature occupancy is ambiguous | A moving creature can occupy the same coordinates as a saved creature. The model ignores the saved one, while the illustration leaves it outside its door. | Animate a rescued creature entering its house and remove it from board occupancy. Explain that the doorway tile remains traversable. |
| F03 Initial home state is unsupported | A creature beginning on its own home has an empty saved list. | For the first version, reject levels that start a creature at its own home. If later supported, initialize rescue consistently. |
| F04 Invalid level IDs are accepted | Two buds with the same ID share one used flag. | Validate unique IDs, unique positions, bounds, legal terrain overlaps and home ownership before loading. |
| F05 Standalone reward persistence is missing | A fresh demo without supplied host state begins with no charm. Host restoration does work when state is supplied. | Use durable local storage with schema version, level completion IDs, charm IDs, backup/recovery and explicit save-failure handling. |
| F06 Dead-end handling differs | Tap B first on the beginner board. The demo says failed; the film model says playing even though no winning continuation exists. | One shared rules and solvability service must drive gameplay, hints, demonstrations and future content validation. |
| F07 Corrupted saves are trusted | A supplied save with position (99, -3), an unknown bud and -5 moves is accepted. | Validate restored state against the level version; recover safely without inventing or deleting earned progress. |

The current solver has a separate scaling risk. On synthetic boards with a distant, immobile creature and no winning route, these were the results on this computer:

| Buds | Recursive state visits implied by the search | Distinct used-bud subsets | Observed time |
|---|---:|---:|---:|
| 4 | 65 | 16 | 0.15 ms |
| 6 | 1,957 | 64 | 7.43 ms |
| 8 | 109,601 | 256 | 167.41 ms |

These are desktop observations, not mobile performance guarantees. They expose repeated searches through different orders of the same ineffective taps. Use a cache keyed by creature positions, saved creatures and used buds; find one valid continuation for a hint instead of enumerating all solutions. Use a separate bounded search for shortest paths and content analysis. If a search reaches a time/state budget, report an unknown result internally; never tell the player a solvable board is impossible because a search timed out.

## Proposed rules for the first playable version

These recommendations preserve the main idea. R3 deliberately changes the distant-bud behavior shown in the current video.

1. **R1 Goal and movement.** Bring every creature to its own labeled home. Tap one bud to push every active creature touching one of its four sides exactly one square away, at the same time. Diagonal creatures stay still. This is a deterministic grid puzzle; bounce animation does not introduce physical randomness, force or timing.
2. **R2 Occupancy.** A bud works once and becomes a blocking flower. An unopened bud can be stood on, but cannot activate while occupied. Water, board edges, stones, grown flowers and another active creature make a landing fail. There is no chain-pushing. A different creature's home is safe floor, but does not rescue the visitor. Homes cannot overlap hazards or buds in level data.
3. **R3 Ignore taps that cannot move anyone.** Used, occupied, unknown and distant buds do not consume a move or a flower. Give a small neutral message such as “A creature must be beside this bud.” Retain one-tap activation for usable buds. This removes a mistake that adds little reasoning.
4. **R4 Rescue and failure.** Resolve all creatures from the same starting state. Every creature reaching its matching home enters it and stops occupying the board. If any creature hits a hazard, the turn fails even when another reaches home; show all outcomes consistently. No completion reward is granted on a failed turn. Undo restores the entire pre-turn state, including that turn's rescues and flowers.
5. **R5 Dead ends and explanations.** A proved unsolvable position shows “No route remains” with free Undo and Retry. Explain a concrete lost resource when the system can prove it: “The middle flower was needed to move Nori home.” Do not fabricate a specific cause from a generic solver result. Never auto-play the solution. Every authored puzzle must also have an understandable human explanation.
6. **R6 Win and ownership.** All active creatures rescued means success. Award the level's charm once, regardless of hints, retries or extra legal moves. Replay and undo do not remove earned charms; completing the same level again grants no duplicate. Save completion and reward together. Retry resets only the current attempt.
7. **R7 Pace and controls.** No timer, paid lives or mandatory ads. Undo, Retry, sound, music and motion settings are easy to reach. Accept one move at a time and prevent repeated taps from queuing accidental actions during the bounce.

Why R3 is justified: a distant bloom changes no creature's position, removes a usable bud and adds a blocker. It cannot improve the possibility of reaching the homes under these rules. Removing that ineffective tap from a winning sequence leaves at least the same useful options. The beginner's longer solutions illustrate this directly.

**Video consequence:** the distant-bud explanation around 00:52 and the B-first mistake around 01:57 would need revision if R3 is adopted. The ABC and BCA demonstrations still illustrate valid useful moves. The final rule implementation must revalidate them; the existing film remains the record of the earlier rule version.

R5 creates a design risk worth testing: instant dead-end feedback plus free undo can make trial and error more attractive than planning. Do not fix that by charging for mistakes. Ask testers to predict outcomes before tapping; author levels around understandable dependencies. If players mainly guess until the solver says yes, revise the puzzles and feedback before adding content.

## Learning and level quality

The proposed first six learning steps are: one useful push into home; two directional pushes; a bud occupied by a creature; a used flower blocking a later landing; a pond with a visible safe route and Undo; two creatures sharing a bud. Teach one new consequence per board. Show a short demonstration only when necessary, then remove the hand/arrow so the player acts independently.

After learning, vary the reasoning rather than only the board size:

- Preserve a shared bud until two creatures are aligned.
- Clear a landing square before another creature needs it.
- Move temporarily away from home to gain the necessary approach.
- Choose the order in which creatures leave a narrow route.
- Coordinate two safe destinations from one final bloom.

These are level-design requirements, not claims that those boards already exist. The current two examples demonstrate only part of this range.

Each level needs a stable ID, content version, valid board data, a solver-verified route, shortest useful route length, a human explanation, intended lesson, and a record of reasonable alternatives. Review misleading visual overlap and accidental trivial solutions. Test failure, undo and restart from intermediate states. Difficulty should consider dependency depth, plausible choices and player errors; move count alone is insufficient. Allow multiple valid solutions unless uniqueness serves a specific lesson.

Proposed pacing for testing: early boards about 15–45 seconds; normal boards roughly 1–3 minutes. These are design targets, not measured outcomes. A player should be able to stop after one puzzle or continue without a session timer.

## Rewards and continued play

The concept's immediate reward is the bloom, bounce, rescue expression and home counter. The lasting reward is a charm placed in the player's garden. A bloom does not promise the move was strategically correct; reserve the strongest celebration for a rescue or completion.

For a 30-board validation MVP, use five themed sets of six charms. Create charms from a planned modular art system so each new board can grant a recognizable collectible without requiring 30 elaborate bespoke scenes. Completing a set unlocks one garden setting. Keep earned puzzle rewards separate from optional paid decoration. Show a collection gallery as well as a few display slots so ownership does not depend on placing every charm at once.

Store a set of completed level IDs and granted charm IDs, not a single collected boolean. Make reward grants repeat-safe: reopening the win screen, replaying an animation, receiving a callback twice, undoing, retrying or restoring after a crash must not grant extra items. Persist before presenting the reward as permanently secured; keep a pending grant recoverable if saving fails. Restoring a damaged attempt must preserve valid collection records. Cross-device progress and reinstall recovery need backup/cloud design and must not be promised by a local-only MVP.

Daily mode comes later. Use an authored, validated puzzle selected by a fixed date key and content version, the same for all players. An opened puzzle stays available if the date changes mid-play. Show the next reset in local time, retain an archive, and do not remove collections for a missed day. Start with a share image or board code; no chat, account system or live multiplayer. Share results without revealing the solution unless the player chooses to share the replay. No sharing is required to earn the ordinary completion reward.

Thirty short boards alone cannot demonstrate D30 retention. Longer-term return needs evidence that players want more puzzles and a sustainable supply of tested content.

## Mobile experience and verification targets

The film is landscape presentation material. The game should first be tested as a portrait interface: objective and rescue count above the board, board in the middle, Undo and Hint within comfortable reach, and Retry separated from the main tap area. Use a minimum 48 logical-unit touch-target design target and verify it after device scaling. Start with 4×4 and 5×5 grids; approve 6×6 only after confirming that narrow phones retain readable cells and reliable taps.

Pair each creature and house with a name or unique symbol as well as color. Preserve distinct silhouettes for a bud, grown flower, stone and pond. Support reduced motion, independent sound/music controls, optional haptics, readable text, labeled controls and focus navigation where the platform permits it. Instruction text must not depend on hearing narration. The existing interactive demo includes basic accessibility labels and respects reduced motion, but that is not a native-game accessibility audit.

Current film color pairs have approximately 11.00:1 dark-text contrast against cream, 4.74:1 muted text against cream, and 4.90:1 white against green. Failure red against cream is near 4.50:1 and should be darkened to leave margin. These calculations do not validate all opacity states, fonts or device screens.

Prototype acceptance targets: visible tap response within 100 ms; a short, interrupt-safe bounce; aim for 60 fps on the chosen representative phone and stable 30 fps on the minimum supported device. Exact supported devices and OS versions remain to be selected. Run offline, pause/resume, background/foreground, audio interruption, rapid tapping, low-storage and forced-close tests. Commit a turn once, then animate it; a restart during animation must restore a coherent before/after state without duplicate rewards.

## Originality and naming

The defensible concept is a grid puzzle combining single-use radial pushes, simultaneous creature routing, flowers that become obstacles and a collectible garden. The audit does not establish that this combination is absent from every store or that it will be commercially successful.

Published overlaps found on 15 October 2026:

| Source | What overlaps | What differs |
|---|---|---|
| [Mochi Puff publisher catalogue](https://animemochi.com/) | Taps produce a push away from the tap; cute creature/seed presentation. | The publisher describes a sky-flying arcade game, rather than this discrete single-use grid puzzle. |
| [Bloom and Bounce on itch.io](https://minhdarkmaster.itch.io/bloom-bounce) | A very similar name, garden theme and puzzle positioning. | The developer describes aimed fruit launching and destructible structures. |
| [Halo Gummy Bloom Bounce on Google Play](https://play.google.com/store/apps/details?id=com.prismgrove.halogummybloom) | Similar title words and casual positioning. | The listing describes paddle-and-ball brick breaking. |

Treat **Bloom Bounce as a working title**. Search candidate release names across intended storefronts and relevant trademark registers before branding, icons and store submission. These findings identify naming overlap, not a legal infringement conclusion. The attempted direct App Store lookup for an exact-name lead was unavailable, so an exact current iOS listing is not asserted here. This is a targeted differentiation check, not a completed top-50 market study.

## Monetization and measurements

Keep the first prototype free of ads and purchases. Once the puzzle is understood and enjoyable, test optional decoration packs and a clearly labeled rewarded hint. Basic Undo, Retry, earned charms and the main puzzle route remain free. A failed, unavailable or declined ad must not consume a hint or block normal play. Reward callbacks must grant the promised benefit once and recover correctly after interruption. [AdMob rewarded-ad policy](https://support.google.com/admob/answer/7313578?hl=en) requires clear reward disclosure, affirmative opt-in for ordinary rewarded ads, continued normal use when declined, and delivery of promised rewards.

Use a small free hint allowance or a free first reasoning clue before experimenting with an optional extra reveal. A useful hint explains a dependency, then optionally highlights the next useful bud. No rewarded ads after every mistake, no forced interstitials in the first version, and no subscription or battle pass without evidence of a continuing content service. Cosmetic appeal and willingness to pay remain hypotheses.

Track level start/completion, meaningful move, failure reason, undo, retry, hint request, reward grant and session start. Later, record ad offer/accept/completion and verified purchase/restore separately. Avoid personal information in event payloads; determine consent and retention requirements from the chosen SDKs and markets.

Measure comprehension, independent solve rate, hints and retries per level, time to first win, voluntary continuation, D1/D7/D30 return and whether players reach the end of available content. Define return metrics in advance: for example, D7 is the fraction of the installation cohort active on calendar day 7 in one declared reporting timezone. Do not silently change an exact-day metric into a seven-day window.

Revenue cannot be forecast from the animation. A planning model is: net ad revenue per active user-day = served impressions × net eCPM / 1,000; net purchase revenue per active user-day = verified net purchase receipts / active users. Lifetime contribution also depends on retention, store deductions, refunds, operating costs and content costs. Compare measured lifetime contribution with acquisition cost before buying traffic at scale. No numerical revenue forecast is justified yet.

### Store and privacy checks before release

Use native store billing for optional digital goods as the baseline; account for applicable regional exceptions rather than assuming one worldwide rule. Match privacy disclosures to actual analytics and advertising SDK behavior. Apple requires tracking permission when its tracking definition applies; the ATT prompt is not automatically required merely because a game has ads. Google Play requires accurate Data safety information and an applicable privacy policy. Set the target age audience honestly and review child-audience requirements if children are included. These remain release checks, not completed compliance.

Sources: [Apple App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/), [Apple privacy and tracking guidance](https://developer.apple.com/app-store/user-privacy-and-data-use/), [Google Play payments](https://support.google.com/googleplay/android-developer/answer/9858738?hl=en), [Google Play Data safety](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en-GB).

Use actual gameplay capture for the future App Store preview. Apple section 2.3.4 requires previews to show the app itself; the illustrated concept film should remain an explanation until a real build can be recorded. [Apple preview requirements](https://developer.apple.com/app-store/review/guidelines/#accurate-metadata).

## Development scope and gates

**Proposed stack:** evaluate stable Godot 4 with GDScript for a small 2D mobile build. Use one pure grid-rules module shared by gameplay, the solver and tests, plus versioned authored level data. Keep animation separate from logic. The current Remotion project produces a film and is not a game engine. Pin the engine and SDK versions after a basic device export succeeds. No installation or project creation was done during this audit.

An Android-first validation build fits the current Windows setup. Godot's Android export needs the Android SDK and Java toolchain. An iOS build requires access to macOS with Xcode; that access has not been established here. [Godot Android export](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_android.html), [Godot iOS export](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_ios.html).

Keep an asset manifest covering original/generated art, source models and voices where reused, fonts, music, sound effects, engine and SDK licenses. Do not assume availability in the video resource folder grants mobile redistribution rights. Store signing, package IDs, SDK selection and commercial asset rights belong to the actual build plan.

| Gate | Required evidence | Current position |
|---|---|---|
| Before prototype implementation | Adopt the rule decisions, including R3 and rescued-creature occupancy; choose platform/engine candidate; turn findings F01–F07 into acceptance cases. | Decisions documented for review; not implemented. |
| Before expanding into a full MVP | A 12-board prototype with real input, six learning boards and six reasoning boards; independent players understand the move and can explain dependencies; robust local saves and free undo/retry. | Two example puzzles exist; no target-player study. |
| Before monetization and content expansion | Roughly 30 authored boards with varied reasoning, usable portrait UI, verified persistent collection, responsive solver and no progression-breaking defects. | Not built. |
| Before public release | Device matrix passed; purchase/ad recovery tested if included; name and asset review complete; store disclosures accurate; support/backup strategy established; real retention/content evidence. | Not ready. |

Suggested first player check: recruit ten adult target players, including casual players and logic-puzzle players. Without explaining aloud, observe whether at least eight can describe the push rule after onboarding and complete the first three learning boards; ask them to predict and explain one move in a new two-creature puzzle. Record whether they choose another board after the task ends. These are proposed local acceptance criteria, not industry benchmarks or proof from a statistically representative study. No participants have been recruited or contacted.

The 12-board prototype should include ordinary tap input, deterministic rules, fail explanations, undo/retry, a basic collection, local saves and an authoring validator. The next 30-board validation MVP can add themed sets and settings. Defer daily content, cloud saves, leaderboards, user-created boards, live multiplayer and a large decoration economy until the base puzzle has evidence of appeal.

**Immediate recommendation:** resolve the rule choices and saving design, then validate the mechanic in a small playable build. The audit supports that limited next step. It does not support claiming the game is production-ready, globally original or already proven to retain and monetize players.

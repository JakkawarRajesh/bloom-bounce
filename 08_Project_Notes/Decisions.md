# Project decisions and history

## Current working decisions

| Decision | Status |
|---|---|
| Maintain the project in `D:\Rajesh\Bloom_Bounce folder` | Folder attached to the user's new local project; supersedes the earlier D:\Bloom_Bounce destination |
| Keep design, preview, video, checklist, research, assets, development and project notes separate | Folder organization chosen for maintainability |
| Use the twelve-level rules v5, puzzle revision 4 candidate for the active playtest | Four-garden baseline and earlier twelve-level boards remain historical references |
| Keep the film and 15 October audit as dated evidence | Preserved unchanged, apart from the copied render helper's working-directory setting |
| Keep free undo/retry and reasoning before monetization | Current prototype direction |
| Native engine, public title and commercial release plan | Still open |

## History

### 17 October 2026 difficulty direction

The user solved the inline proposed level 12 and reported that it lacked difficulty. They require a meaningful new discovery every 2–4 levels and a distinct gameplay purpose for each new object. This is a design requirement for the next prototype.

The [difficulty proposal](../01_Game_Design/Difficulty_and_Mechanics_Proposal.md) recommends rock stopping, temporary lily crossings, directional currents and increasingly interdependent puzzles. These specific rules and the suggested change to automatic dead-end detection remain proposals to test. The four-garden preview remains the implemented rules reference. The inline six-move concept is not an accepted difficulty benchmark for level 12.

The user's follow-up requested analysis and checks of all twelve levels before beginning a sequential Visualize playthrough. A separate rules-version-3 candidate now implements those proposed mechanics with one shared rule model, twelve authored boards, undo, hints, optional route checks and replay-based state. [The level review](../01_Game_Design/Validation_12_Rules_and_Level_Review.md) is the reference for this playtest. The next user-facing step is readiness confirmation, followed by level 1 when the user starts. The four-garden baseline and earlier evidence remain preserved.

Earlier Bloom Tug and Glance Gang explorations led to Bloom Bounce. Their available deliverables, source materials and screenshots are copied into the History archive; they are not active game specifications. Original files also remain in the Codex workspace. The completed Bloom Bounce film explains the concept, while the later playable preview refines the rules and provides four teaching gardens.

The 15 October audit identified production gaps. The 17 October project package organizes that evidence with the refined preview. Packaging is not a new market validation, game release or full readiness audit.

### 17 October 2026 continuous playtest

The user clarified that all twelve levels must be playable in one inline game, with a Play next level action after winning and a dropdown for inspecting any board. This supersedes the earlier one-level-per-conversation delivery. The candidate now preserves each board's move history, shares earned charms across levels, and supports direct review without unlocking restrictions. Named house symbols replace the earlier rounded home marker. Rule version 3 and the authored boards are unchanged. Campaign navigation and state tests are in `02_Playable_Preview/Validation_12/verify-campaign.cjs`.

### 18 October 2026 illustrated characters and homes

The user rejected the simplified characters and house symbols, supplying a reference of the earlier golden Pip and rounded cottage. The twelve-level candidate now uses illustrated game sprites derived from the existing film artwork: glossy eyes, rosy cheeks, soft shapes and matching cottage roofs. Nori uses the same facial style with mint coloring and rounded ears. These visual changes preserve the authored boards, campaign state format, level dropdown and next-level flow. The illustrated cottage direction supersedes the 17 October Lucide house treatment.

### 18 October 2026 home entry and turn flow

The user reported Pip standing inside Nori's completed home in level 11. The earlier rule intentionally allowed other homes as transit squares, and the board relied on it; that behavior conflicted with the player's expectation. Rules version 4 now rejects entry to another friend's home during pushes and currents, even after its owner is saved. Levels 8 and 11 were revised because their old layouts started on or crossed another home. Migration restarts those revised boards while retaining earned charms. Flower opening, push, drift and arrival now appear in order; Undo/Retry interrupt safely. The rules review, shared engine and regression checks document the final behavior.

### 18 October 2026 cumulative mechanics and useful ponds

The user found Level 4 too easy and requested that earlier mechanics continue in every later level, with every special feature necessary to complete its puzzle. In response to the explicit choice between hazard-only water and a useful interaction, the user chose a helpful water interaction required to win.

Rules version 5 adds thirsty buds and pond watering. A bloom beside a pond waters its named bud; landing on a lily also creates that ripple. Ponds retain their uncovered-water hazard. Level 4 now requires four ordered blooms, including setup, rock holding and release. Ponds persist from 2, rocks from 4, lilies from 7 and currents from 10. For every applicable level, removing each mechanic or disabling watering leaves zero solutions. Rounded mossy rocks, illustrated ponds/lilies, water delivery and dry/watered labels explain these roles visually.

The revision resets changed boards 2–12 while retaining all earned charms and the selected level. Level 1 progress remains compatible. Rule checks cover 218 playing states and 383 transitions; browser checks cover 48 cases plus campaign, home-entry, watering and interruption regressions. The current source, reports and reasoning are in `02_Playable_Preview/Validation_12` and its linked rules review. Human difficulty remains for the user's next playthrough.

### 26 October 2026 reasoning review across all twelve levels

The user approved the stone, pond, lily and thirsty-flower features, then asked for each level to challenge the player through understandable reasoning. The approved rules and illustrations remain. Puzzle revision 4 replaces forced early paths and repeated later sequences with distinct decisions: preserving a final flower, approaching a watered flower from the useful side, holding a friend to water the occupied flower underneath, keeping a lily available, coordinating two required ponds, and preparing both friends before another current step.

All twelve levels were examined. Levels 4, 6 and 8 retain their core geometry because they already have useful dependencies; flower labels and guidance are updated throughout. Every winning route now includes at least two choices between a winning move and a physically safe losing move, including one with a delayed consequence. Each applicable mechanic remains necessary, each pond link is independently required, and every arrow affects the valid plans. Level 11's second arrow constrains timing: removing it permits three winning sequences instead of one. These checks measure puzzle structure, not human difficulty; Levels 5 and 11 intentionally trade some branches for a different interaction.

Introductions no longer disclose the move order. Optional Check route identifies how far to undo a lost plan. River arrows remain readable beside an occupying friend. Campaign version 4/session version 6 keep the selected level and earned charms, while restarting old board histories because layouts or spatial labels changed.

The shared-engine audit covers 280 playing states and 496 transitions. All 48 browser cases, full sequential campaign play, migration, water/home/animation regressions and four focused route-recovery/arrow cases passed. Current reports and reproducible authoring are in `02_Playable_Preview/Validation_12`; `design/levels-v5.json` preserves the previous boards. The [level review](../01_Game_Design/Validation_12_Rules_and_Level_Review.md) documents each puzzle and verified solutions. The user's next playthrough must judge whether the intended challenge and clarity are actually felt.

## How to record future decisions

Add the date, decision, reason, affected files and supporting evidence. If a rule changes, update the game rules, preview, tests and current checklist together. Keep superseded media labeled by version so it does not silently redefine the game.

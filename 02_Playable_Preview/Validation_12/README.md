# Twelve-level validation candidate

> This folder is the independent rules/board reference and browser review UI. A native Unity game now exists: see the [developer README](../../README.md). Mobile saves, completion animation and Settings follow Unity; browser status notes below describe its earlier review.

Updated 26 October 2026 for the user’s reasoning review. All twelve levels run in one game with Play next level and unrestricted selection. **Rules version 5, puzzle revision 4** retain the approved stones, ponds, lilies and thirsty flowers. The revision adds early planning choices, a useful blocked-watering interaction, separate pond dependencies and current timing. The four-garden preview remains a historical reference.

Read [rules and level reasoning](../../01_Game_Design/Validation_12_Rules_and_Level_Review.md) for the specification, limitations and solution spoilers.

## Sources

- `rules.js`: deterministic rules, validation, replay and solver shared by play and verification.
- `levels.json`: current twelve boards, introductions, reasoning goals and charms.
- `review-reasoning.cjs`: reproducible revision-4 board authoring; `--json` prints current level data. It combines selected layouts with deliberately authored dependencies, removes redundant distractions, and labels buds in spatial order.
- `design/reasoning-selected.json` and `design/reasoning-layouts.cjs`: selected and manually authored revision-4 layouts.
- `reasoning-audit.cjs`: exhaustive winning/losing choice analysis and mechanic ablation helper.
- `session.js`: version-6 progress, undo, retry, rewards and restoration.
- `campaign.js`: version-4 active level, independent histories, shared charms and legacy migration.
- `play-template.html`, `play-ui.js`, `art/`: responsive display, approved embedded illustrations, bloom/push/drift/watering animation and optional route recovery guidance.
- `build.cjs`: assembles all twelve levels; its argument selects the starting level.
- `verify.cjs`: exhaustive board checks, reasoning criteria, per-pond necessity, current constraints, and interaction/session regressions.
- `verify-ui.cjs`: 48 Chromium cases covering layout, play, images and restored sessions.
- `verify-campaign.cjs`: complete sequential play, navigation, persistence and interrupted movement.
- `verify-flow.cjs`: home rejection, migration, phase ordering, arrival timing and interruption.
- `verify-water-flow.cjs`: thirsty feedback, watering, lily state, undo and label placement.
- `verify-reasoning-ui.cjs`: recovery from a safe dead end and readable arrows while occupied, in both themes and widths.
- `validation-report.json`, `browser-report.json`, `campaign-report.json`, `flow-report.json`, `water-flow-report.json`, `reasoning-report.json`, `reasoning-ui-report.json`: current checked evidence.
- `review.html`: regenerated standalone review starting at Level 12.
- `design/levels-v4.json`, `design/levels-v5.json`: historical boards before cumulative mechanics and before this reasoning revision respectively.
- `author-cumulative.cjs`: historical generator for the previous cumulative-mechanics boards; use `review-reasoning.cjs` for current data.
- `search-candidates.cjs`: earlier exploration aid; candidate output is not shipped data.
- `art-review-report.json`, `campaign-ui-report.json`: historical visual/navigation evidence; current behavior is covered by the reports above.

## Commands

From the project root:

```powershell
node '.\02_Playable_Preview\Validation_12\verify.cjs'
node '.\02_Playable_Preview\Validation_12\reasoning-audit.cjs'
node '.\02_Playable_Preview\Validation_12\review-reasoning.cjs' --json
node '.\02_Playable_Preview\Validation_12\build.cjs' all
```

The builder prints literal HTML; the caller writes it to the authorized inline visualization directory. A numeric argument selects a starting level; `all` starts at 1. Add `--standalone` for a local review document. All art is embedded, with readable HTML names.

The browser harness uses installed Playwright and Chromium. Set `BLOOM_PLAYWRIGHT_PATH` and `BLOOM_CHROMIUM_PATH` for another machine. No packages are downloaded.

```powershell
node '.\02_Playable_Preview\Validation_12\verify-ui.cjs'
node '.\02_Playable_Preview\Validation_12\verify-campaign.cjs'
node '.\02_Playable_Preview\Validation_12\verify-flow.cjs'
node '.\02_Playable_Preview\Validation_12\verify-water-flow.cjs'
node '.\02_Playable_Preview\Validation_12\verify-reasoning-ui.cjs'
```

For `verify-ui.cjs`, `--quick` selects Levels 1, 5 and 12; `--preview` prints PNG base64 JSON. Add `--dark` or `--won` for those states. `BLOOM_PREVIEW_LEVEL`, `BLOOM_PREVIEW_WIDTH` and comma-separated `BLOOM_PREVIEW_MOVES` select the board, size and intermediate position.

## Reasoning and playtest boundaries

Ponds persist from 2, rocks from 4, lilies from 7 and currents from 10. Each introduced mechanic is required in all subsequent boards. Each pond’s water link is separately necessary. Each arrow changes the valid plans: Level 11’s second arrow imposes timing; removing all currents removes every solution.

Every winning route includes at least two choices between a winning action and a physically safe losing action, including one with a delayed consequence. This is structural evidence, not a human difficulty score. Levels 5 and 11 emphasize new dependencies even though their branch counts decrease. The user’s playthrough must judge clarity, challenge and enjoyment.

Migration retains charms and the selected level but restarts all old board histories, because puzzle data or flower labels changed. New histories persist across navigation and host restoration; Retry affects only the selected board. Undo/retry never remove or duplicate charms. Level 12 offers completion feedback without Level 13. Standalone review runs without host persistence. Production saves, native/mobile implementation and physical-device testing remain future work.

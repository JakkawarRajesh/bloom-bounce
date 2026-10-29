# Current development checklist

> This checklist records the browser reasoning review. For the later Unity implementation, verified save/replay flow and remaining device work, use the [current developer README](../README.md). Statements below about native development being future work are historical.

Updated for the reasoning review on 26 October 2026. This is the active checklist; the dated 15 October audit and its evidence remain historical records.

## Ready for review

- [x] Goal, controls, win condition and failure rules are documented.
- [x] Four playable teaching gardens are included.
- [x] Automated checks cover their solution paths and representative failures.
- [x] Current preview treats distant taps as harmless and resolves creature movement independently of array order.
- [x] Hint, undo, retry and per-garden collectible feedback are demonstrated.
- [x] Completed English video, captions and editable source are included.
- [x] Current rules are distinguished from the earlier film and audit.

## Before expanding development

The twelve-level candidate is mechanically verified and prepared for the user's next playthrough. Its [review](../01_Game_Design/Validation_12_Rules_and_Level_Review.md) and verification reports cover the authored boards; audience difficulty, enjoyment and production readiness remain open.

- [ ] Reconcile one authoritative rules module for the future game, editor, solver and demonstrations.
- [ ] Add a level validator: unique IDs, legal bounds, valid starting states and reachable goals.
- [x] Author and mechanically validate a 12-board browser candidate with varied reasoning, including distinct rock, lily and current interactions.
- [x] Apply cumulative mechanics to the 12-level candidate: watering from 2, rocks from 4, lilies from 7 and currents from 10. Solver checks prove every introduced feature is required thereafter. Difficulty and enjoyment still await player feedback.
- [x] Redesign Level 4 with four required blooms and route choices; add illustrated terrain and watering feedback.
- [x] Review all twelve boards for safe-looking choices with later consequences; revise early forced paths and add distinct watering, waiting and current-timing dependencies. Rules remain version 5; puzzle revision is 4.
- [x] Verify at least two consequential choices on every winning route, separately necessary pond links, and meaningful current arrows. These are structural checks, not player difficulty ratings.
- [x] Check 48 browser cases, sequential completion of all 12 levels, every available Next transition, legacy charm migration, water/undo state and interrupted animation in the local preview.
- [x] Recheck full campaign completion and four focused cases for route-recovery guidance and occupied-arrow visibility after the reasoning revision. Keep earned charms; restart old board histories whose layouts or labels changed.
- [ ] Test onboarding and enjoyment with people unfamiliar with the concept.
- [ ] Choose the engine and target devices after checking a small playable export.
- [ ] Test durable saves, reload, interruptions, invalid data and repeated reward events.
- [ ] Check touch targets, small screens, accessibility and performance on real devices.
- [ ] Establish ownership and licenses for every shipping asset and dependency.
- [ ] Resolve the working title and review close competitors.

## Before production and release

- [ ] Define difficulty and level-authoring acceptance criteria from prototype results.
- [ ] Validate the collection loop and replay motivation with player evidence.
- [ ] Decide monetization only after the core game works; preserve free core undo/retry.
- [ ] Review current store, privacy and purchasing requirements against the actual build.
- [ ] Complete device testing, release checks and a supported save/recovery plan.

The earlier audit reported 12 Pass, 12 Gap, 8 Decision and 8 Unverified across 40 items. Those counts describe the earlier scope, not this updated preview. Several issues are improved in the demonstration, but this packaging task does not certify production readiness or close the full audit.

Historical files:

- [Original checklist](Bloom_Bounce_Development_Checklist.md)
- [Original evidence](Bloom_Bounce_Audit_Evidence.json)

Paths inside those historical documents refer to the original Codex workspace listed in the project provenance file. Current portable rule checks are in `02_Playable_Preview`.

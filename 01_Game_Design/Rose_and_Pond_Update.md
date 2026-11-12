# Roses and plant-only watering — 9 November 2026

Implemented and **tested in Unity on 9 November 2026**, after Rajesh explicitly requested the full pass. No APK was built. Future changes should still be collected before asking about another full test pass; do not automatically run tests after every feature.

## Player behaviour

- Honey pots open without water when their normal movement conditions are met: the pot is unused and unoccupied, with a friend exactly two squares away in its row or column. The lid seal and all water-unlocking instructions are removed. The scent still brings friends one square closer; used pots leave unsafe sticky honey.
- Ponds water thirsty flowers. Five former jar-water links now point to ordinary flowers, retaining a clear use for water.
- A mauve-pink rose replaces the old two-use echo flower. It is one opening process: closed bud (0/2), half-open outer petals (1/2), fully unfurled rose (2/2). The first action leaves it visibly half-open. The second opens the inner petals. It never returns to a closed bud between actions.
- Each rose opening step retains the existing push, nearby-pond ripple and current behaviour. A half-open rose remains a safe landing; the fully open rose does not. Friends must leave its square before it can open further.
- Holding a rose explains its current stage. Hints say which rose to open halfway or fully. Level names and introductions use roses rather than echoes. Ordinary flowers retain their single opening and existing artwork.

## Botanical inspiration

Rose opening progresses from an unopened bud through a partially opened flower to a fully opened flower. See Cheng et al., [Ethylene-regulated asymmetric growth of the petal base promotes flower opening in rose (Rosa hybrida)](https://academic.oup.com/plcell/article/33/4/1229/6126472), *The Plant Cell* 33 (2021), 1229–1251. The game compresses gradual petal unfurling into two player actions; it does not claim a rose biologically blooms twice or opens in exactly two discrete bursts. Layered petals and a curled centre distinguish the rose from the ordinary six-petal garden flower.

## Changed pond links

| Level | Previous jar target | New thirsty flower | Reasoning from the stored, pre-change route |
|---|---|---|---|
| 17 | G | I | The lily landing must water I before Pip can move toward the leaf. |
| 21 | J | Q | Rose N's first opening ripples the pond; Q then moves the friend into the honey route. |
| 22 | P | H | Rose L's first opening provides water before H's sideways push. |
| 23 | L | B | Rose G's first opening waters B before B lines up the friend with the honey pot. |
| 24 | C | J | Rose G's first opening waters J before J pushes the friend toward the pond crossing. |

The first level-17 proposal watered H, which reduced meaningful decisions from 9 to 8 and delayed decisions from 8 to 7. The approved test pass found this regression. Watering I instead makes the lily landing precede Pip's first push and restores 14 minimum moves, 9 meaningful decisions and 8 delayed decisions. All later levels again satisfy the existing progression contract. Both independent solvers agree; removing required mechanics prevents winning. These are structural measures of difficulty, not a substitute for player feedback.

## Source map and compatibility

- `Assets/Scripts/Core/Rules.cs`: rules v7; `NeedsWater` excludes honey pots, water events only target thirsty plants, catalog validation rejects thirsty honey pots. The independent `02_Playable_Preview/Expansion_24/rules.js` follows the same rule.
- `Assets/Resources/Levels.json` and `02_Playable_Preview/Expansion_24/levels.json`: matching pond targets, player-facing descriptions and revised levels. Legacy `bell` and `echo` serialized flags remain honey pot and rose respectively.
- `RoseBloom.cs`: vector rose with saved stage 0/1/2. `Pose` interpolates within the current step (0 to half, or half to full). It does not animate from a closed bud on the second action.
- `BloomGame.cs` and `OccupiedBud.cs`: stage derives from the count of the rose ID in `GameState.used`, including the bud beside a standing character. Paint, reduced motion, Undo and reload use the same state rather than a separate animation-only counter.
- `HoneyPot.cs`, `PieceHelp.cs`, `LevelGuide.cs`: simplified pot art and updated concise help; no water-dependent lid state. Character and home artwork is unchanged.
- Levels 17 and 21–24 advance from revision 1 to revision 2. Existing `Campaign` migration discards their old attempts/hints, preserving earned completion IDs and unlocked progression. Challenges tied to the old revision are rejected by the existing revision check. Other level revisions remain unchanged.

## Verification — 9 November 2026

`verify.cjs` passed after the level-17 correction. The v7 reference fixture was regenerated. Unity's native comparison passed **135,803 inputs and 19,393 changed transitions** across all 24 levels, including state/event parity, immutable input, simultaneous movement, required mechanics, save recovery and wrong-home/current regressions. Expansion checks include revision-1 challenge rejection and retention of earned completions when revised attempts reset. Progression, social and launcher checks also passed.

The actual Unity runtime passed all 24 solved routes and hint-guided routes at **360x640, 390x844 and 430x932**, plus intro, no-scroll board layout, locked picker, automatic progression, completion sparkle sequence, settings, save/reopen, replays, audio events/mute, hold/release/drag/focus handling, visible occupied thirsty buds, leaf/gate timing, honey scent/spills and plant-only watering. Font/contrast checks and animated current routes passed. The main Editor compiled and its console was clear at the final check.

`RuntimeSmoke.Roses.cs` additionally passed closed/half/full animation continuity, exact next-stage hints, cold reopening of a half-open rose, Undo during the second opening, reduced motion, Retry and a half-open occupied rose along a real winning route. Screenshots were inspected. All three stages remain distinct; ordinary flowers and character/home artwork are unchanged.

Evidence is in `07_Development/Unity/BloomBounce/Logs/RosePondVerification`: `core-runtime`, `roses`, `honey-ui-final`, `typography`, native/expansion/progression/social reports and `verified-source-sha256.json`. All **93 compared runtime, resource and verification files** match the tested isolated copy. Historical failed attempts remain in `core-runtime.log` (a corrected test-only type-name ambiguity) and `honey-ui` (an old hint expectation updated for rose-stage wording). The final runs passed without weakening legal-move or winning-route checks.

These are Editor checks with phone-sized viewports, not physical Android/iOS tests. The quiet piano gain and sound event routing were checked programmatically; device speaker loudness and haptics still require hardware. No new APK was built; the existing 0.1.7 package is unchanged.

The old `reasoning-report.json`, authoring seeds and expansion review are historical v6 records. Do not overwrite current catalogs using the legacy `finalize.cjs`/seed pipeline: those inputs still represent the previous water/echo design and require migration before reuse. The editable current catalogs and regenerated v7 reference fixture are the source of truth for this change. APK 0.1.7 and earlier archived verification results remain unchanged.

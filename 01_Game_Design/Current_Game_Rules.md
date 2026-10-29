# Current game rules

> Historical four-garden specification (17 October 2026). For active 12-level rules use [Validation 12](Validation_12_Rules_and_Level_Review.md); for native implementation use the [developer README](../README.md).

Reference: the four-garden playable preview packaged on 17 October 2026.

The separate [twelve-level playtest candidate](Validation_12_Rules_and_Level_Review.md) uses rules version 5 and puzzle revision 4, reviewed on 26 October 2026. It includes required pond watering, cumulative rock/lily/current mechanics, matching-home-only entry and revised planning dependencies across all twelve levels. Use that specification for the active twelve-level playtest. The rules below describe the preserved four-garden baseline.

## Goal and player experience

Bring every creature to its matching home. The puzzle comes from choosing the order of flower activations: a useful push now can block a necessary move later.

| Player need | Current demonstration |
|---|---|
| Thinking | Predict pushes, blocked landings and consequences for every creature |
| Doing | Tap a labeled flower bud |
| Immediate reward | A flower blooms, creatures hop and rescued creatures enter their homes |
| Completion reward | Earn one named charm for each newly solved garden |
| Failure and retry | See the failed landing or dead end, then use free undo or retry |

## Rules

1. Tap an unused, unoccupied bud beside an active creature. Beside means immediately above, below, left or right; diagonals do not count.
2. Each adjacent active creature moves exactly one square away from that bud. All affected creatures move on the same turn.
3. The activated bud grows into a flower. It cannot be used again and blocks future landings.
4. A distant bud does nothing and stays available. An occupied bud cannot activate. Landing on an unopened bud is allowed.
5. Landing outside the board, in a pond, on a rock, on an open flower or on another active creature causes failure.
6. A creature reaching its own home is saved and leaves board occupancy. A home tile does not itself block passage; entering another creature's home does not rescue the visitor.
7. If any creature makes a bad landing, the turn fails even if another creature reached home. A charm is awarded only when every creature is saved.
8. If no winning sequence remains, the preview explains that the board is stuck. Undo or retry is free. There is no timer.

Moves are deterministic: replaying the same moves from the same board produces the same outcome. Any valid winning sequence counts.

## Current gardens

Solutions are included for design review; players can discover them themselves.

| Garden | Board | Intended lesson | Verified solution | Charm |
|---|---|---|---|---|
| First bloom | 4 by 4 | A bud pushes away from itself | A | First bloom |
| Around the pond | 4 by 4 | Choose a safe route and preserve useful buds | A, B, C | Pond lily |
| Clear the path | 4 by 4 | Move the blocking creature before helping the other | B, A, C | Helping hand |
| Together safely | 5 by 5 | A shared push can help one creature and endanger another | B, C, A | Better together |

There are not always three moves or three points. These four teaching examples establish a small mechanic vocabulary; later levels need different dependencies, lengths and valid solutions.

## Rewards and persistence

The preview records one charm per completed garden and retains earned charms when undoing or retrying. The exported wrapper supplies browser state storage when available. This is demonstration persistence, not a validated mobile save system. A shipping game needs tested saves, recovery and duplicate-award protection.

## Design boundaries

Keep undo and retry free. Do not add a timer or mandatory ads to the validation prototype. Daily puzzles, expanded collections, customization and monetization remain proposals to test after the core puzzle is understood and enjoyed.

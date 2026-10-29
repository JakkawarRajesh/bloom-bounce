# Twelve-level playtest rules and reasoning

Updated 26 October 2026. The active candidate uses **rules version 5 and puzzle revision 4** in `02_Playable_Preview/Validation_12`. The user approved the stones, ponds, lilies and thirsty flowers, then asked for meaningful reasoning and challenge in every level. This revision changes the puzzles and their guidance while retaining those movement rules and illustrated objects.

The audit found that the old Levels 1 and 3 had no choice between a winning move and a physically safe but losing move; Level 2 had only one, with an immediate dead end. Several later gardens repeated a similar preparation sequence. The revision adds planning choices to the early levels and distinct dependencies to later ones. Levels 4, 6 and 8 already had useful dependencies, so their core geometry remains; labels and guidance are consistent with the revised campaign.

## Goal and characters

Bring Pip and Nori into their own named cottages. Pip is golden with a tuft; Nori is mint with rounded ears. Both follow the same explicit movement rules. Their positions, destinations and shared pushes create different puzzle roles; neither has a hidden ability. A rescued friend leaves board occupancy.

## Rules

1. Tap an unused, unoccupied bud directly beside an active friend. Every adjacent friend attempts one square away from that bud, simultaneously. Diagonals do not count.
2. A thirsty bud cannot bloom until watered. Tapping one explains the missing water and consumes no turn. Distant taps also consume nothing and do not advance currents.
3. A successful activation beside a pond creates a ripple. It waters the thirsty bud named on that pond, even if the friend is held by a rock. A later tap is needed to bloom the newly watered bud. Watering does not move friends or open flowers by itself.
4. Each bloom opens permanently and blocks future landings. An unopened bud, including a thirsty one, is safe to stand on. An occupied bud cannot activate.
5. A rock holds a friend in place when a push or current would enter the rock. The flower is still spent; other friends can move normally.
6. Bare pond water is unsafe. A lily makes its pond safe to land on. A successful landing also creates the pond’s watering ripple. Waiting does not sink the lily; leaving it does, even during a current. A sunk lily never returns except through Undo/Retry. Its pond can still respond to nearby blooms.
7. After pushes resolve, each active friend standing on a current moves one arrow step. A second current waits for the next bloom. There is at most one current step per friend per turn.
8. Moving off the board, into uncovered water, onto an open flower, into another friend, head-on across another friend, or into another friend’s home fails the turn. The foreign-home rule applies even after its owner has arrived and during either movement phase. The display holds a rejected visitor at its last safe position and marks the destination.
9. Entering the matching home rescues a friend at the end of that phase. Any failure still makes the whole turn fail, even if another friend arrived. Award a charm only when the entire turn succeeds with everyone home.
10. A board with no usable buds and someone outside home is stuck. A safe but unsolvable board with available buds remains playable; Check route is optional guidance.
11. Undo restores movement, open flowers, watered buds, lily state and rescues for the whole previous turn. Retry restarts the current level. Both are free and unlimited; earned charms stay collected.
12. Any valid solution counts. There is no timer, move quota or paid retry. The dropdown opens any of the 12 levels; winning exposes Play next level, except after Level 12.

Ponds, rocks and currents occupy separate terrain cells. Lilies overlay ponds. Homes and buds occupy ordinary ground. Validation checks bounds, positions, IDs, terrain overlap, matching starts and watering links. A pond cannot target a nonexistent or non-thirsty bud, and every thirsty bud needs a linked pond.

## Why each feature matters

| Feature | Characteristic | Verified dependency |
|---|---|---|
| Pond, from Level 2 | A ripple wakes its named thirsty flower; uncovered water remains unsafe | Disabling watering, or removing ponds and their lilies, leaves zero winning routes in Levels 2–12. Each individual pond’s watering link is also required. |
| Rock, from Level 4 | Holds one friend safely while a bloom still moves or helps another | Replacing the rock with ordinary ground leaves zero routes in Levels 4–12. |
| Lily, from Level 7 | Supports a landing, creates a ripple, and disappears on departure | Removing the leaf while retaining water and watering leaves zero routes in Levels 7–12. |
| Current, from Level 10 | Moves a friend one arrow step after the push phase | Removing currents leaves zero routes in Levels 10–12. Removing each individual arrow changes the valid plans. |
| Named home | Accepts only its own friend | Pushes and currents reject foreign entry, including at completed homes. |
| Unopened flower | Pushes once; can support a landing before it blooms | The route must preserve flowers needed for later landings or pushes. Spatial labels identify buds without spelling out the answer. |

Levels 9 and 11 each use two ponds with separately necessary watering links. Level 11’s second arrow enforces timing: removing it increases valid sequences from one to three. It is a constraint that prevents an early departure; the first arrow supplies required transport. Removing all currents makes the level impossible. These are different, visible reasons for terrain to exist.

## Level reasoning — solution spoilers

“Decision points” below means the minimum across all winning routes of states with both a winning option and a physically safe but ultimately losing option. A safe losing option may only reveal its consequence later. This is an audit of authored choices, not a human difficulty rating.

| Level | Name | Player reasoning | One valid solution | Winning sequences | Decision points |
|---|---|---|---|---|---|
| 1 | A flower for later | Work backward from Pip’s home and preserve the final pushing flower while turning. Taking another safe direction spends the space or flower needed later. | C E B | 1 | 3 |
| 2 | The useful detour | Moving toward home immediately loses the plan. Take the watering detour, approach the thirsty flower from its useful side, and leave the landing flower unopened. | E G D C | 1 | 4 |
| 3 | Make room for two | Prepare Pip and Nori together. Water Nori’s first push, vacate the shared flower, and use it only when both landings are ready. | A B D E | 1 | 4 |
| 4 | A place to pause | Prepare both friends, hold Nori against the rock while Pip goes home, then release Nori. The rock is a planned waiting place. | D C B A | 1 | 3 |
| 5 | A reason to stay | Uncover the shore flower. Its push holds Pip against the rock while watering the flower beneath Pip. Moving Pip away too soon loses that preparation. | A B E C F | 3 | 2 |
| 6 | Help before goodbye | Use Nori’s route to water Pip’s exit while the rock holds Pip. Bringing one friend home must leave the other a usable route. | C D A B E | 2 | 3 |
| 7 | Wait on the water | Keep Nori on the lily while positioning Pip for the shared departure. Leaving the leaf too early removes the waiting place permanently. | C F E B D | 2 | 5 |
| 8 | Two different routes | Give the two friends different routes: Nori uses ground; Pip waits against the rock, then uses the saved lily crossing and watered exit. | G F A C D B | 3 | 4 |
| 9 | One ripple leads to another | Connect two different watering dependencies. One pond unlocks Nori’s preparation; the other unlocks Pip’s final push. Keep the shared flower available. | G B H C D A E | 6 | 4 |
| 10 | Around the river bend | Predict Pip’s river landing and preserve the unopened flower there. The current creates a later shared release rather than delivering an automatic win. | B E D C A F | 4 | 3 |
| 11 | Ready for the current | Prepare Pip before starting Nori’s river trip. After the first drift, the next bloom will move Nori again unless the shared push gets Nori off the current. | F C D E A B | 1 | 3 |
| 12 | Both paths home | Combine the central setup, rock hold, lily departure and river landing, then finish two separate exits. Safe-looking pushes from the landing flowers can spoil those exits. | D E H G F C B K J | 18 | 7 |

Every winning route in every level now includes at least two such decisions and at least one decision with a losing branch that admits a further safe move. That rejects puzzles consisting only of an obvious forced chain. It does not prove that a player will find the alternatives plausible or difficult.

Level 1 grows from one bloom to three. Level 2 requires four; Level 12 requires nine. Move counts are consequences of the layouts, never quotas. Multiple winning sequences are accepted; independent exits can be completed in different orders.

Levels 5 and 11 deliberately change the kind of reasoning rather than maximizing branch counts. Level 5 makes a blocked push useful for watering an occupied flower. Level 11 makes river timing depend on preparing the other friend. Their decision counts are lower than their old layouts, so the audit does not claim a monotonic numerical difficulty increase. The intended progression alternates introducing a rule with combining it in a new way.

## Presentation, guidance and persistence

The approved character, cottage, mossy rock, pond and lily illustrations remain. Pond labels identify their linked flower. Thirsty flowers droop; watering delivers a visible drop before they wake. Current arrows remain visible beside an occupying friend, including at 320 pixels.

Flower opening precedes the push; a current moves in a separate phase; cottage arrival waits for movement. Water delivery finishes before another bloom is accepted. Undo, Retry, level changes and external state restoration cancel pending animations. Reduced-motion mode immediately presents the completed turn.

Introductions teach the applicable rule without giving the solution order. Hints progress from a reasoning cue to the next movement to an exact bud. Check route uses the gameplay engine. If the player has lost the route, it identifies the first damaging bloom in the current history and how many blooms to undo to return to a solvable position. This guidance is optional.

Campaign version 4 and session version 6 retain earned charms and the selected level. All twelve board histories restart when migrating from the older campaign because layouts or spatial flower labels changed. Subsequent navigation and reload preserve revised histories normally. Stable level IDs keep their historical v3 prefix. This is inline preview storage, not a production mobile save guarantee.

## Verification and playtest limits

The current rule report covers **280 distinct playing states and 496 usable transitions** across all 12 boards. Checks include input immutability, simultaneous-move order independence, solutions, undo, replay, rewards, thirsty taps, watering triggers, water-sensitive state keys, wrong-home entry, current ordering, collisions and failures containing a rescue. Mechanic removals and the reasoning audit are exhaustive for these finite boards.

Browser verification covers all 12 levels at 320 and 736 pixels in both themes: 48 cases. Separate campaign, flow and watering checks cover sequential completion, all available Next transitions, direct selection, migration, interrupted animation, wrong-home feedback, ripple timing and undo. Four focused cases verify dead-end recovery guidance and readable occupied current arrows after the final CSS adjustment.

`reasoning-report.json` records before/after structural evidence and each pond/arrow check. `validation-report.json`, `browser-report.json`, `campaign-report.json`, `flow-report.json`, `water-flow-report.json` and `reasoning-ui-report.json` contain the current results.

These checks establish solvability, rule consistency and meaningful mechanical dependencies. Human challenge and enjoyment remain for the user’s playthrough. Collect where the first wrong assumption occurs, whether its cause is understandable, whether a hint was needed, and whether the next level feels like a new problem. Native development, production saves and physical-device testing remain open.

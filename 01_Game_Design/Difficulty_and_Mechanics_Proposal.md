# Bloom Bounce difficulty and mechanics proposal

17 October 2026. Design proposal following the user's playthrough of the inline level 12 concept.

Bloom Bounce needs more decisions about timing, shared movement and preserving a route. The user found the proposed level 12 easy and wants something meaningfully new every 2–4 levels. Every gameplay object must change a decision the player makes and communicate its behavior clearly.

The recommendation is a new discovery every 2–4 levels, usually in a three-level sequence: introduce a behavior, practise it, then combine it with something already learned. The next prototype should test rocks as stops, temporary lily crossings and directional currents. These are proposed rule changes; the four-garden preview and Current_Game_Rules.md remain the implemented reference until the rules, preview and checks are updated together.

## Why the current level 12 is easy to extend but weak as a challenge

The inline concept has three winning sequences: B C A D E F, B C A E D F, and B C A E F D. All take six blooms. Their first three moves, B C A, reproduce the solution and central idea of the existing fourth garden. After that, Nori's final push D is independent of Pip's E then F finish. Additional taps mostly extend a lesson already taught.

The exhaustive audit traversed 28 distinct nonterminal states and 55 transitions under the raw movement rules. Swapping every pond with a rock, and every rock with a pond, preserved all 55 transitions' creature positions, used buds, rescues, outcomes and failed landing locations. Only the failure descriptions changed. They currently have the same gameplay role.

The preview also announces a dead end immediately whenever the solver finds no winning continuation. This gives the player a fast way to reject every wrong but physically safe move. Its hint button names the next correct bud immediately. Both help teaching; together they can make a later puzzle easy to solve by elimination.

The user's report is direct feedback from one player. The structural audit explains weaknesses in this particular board; counts alone do not establish difficulty for an audience. See [audit evidence](../05_Research/Level_12_Structural_Audit.json) and [audit script](../05_Research/audit-level12.cjs).

## What the research contributes

Patrick Traynor describes choosing rules that produce interesting puzzles while remaining intuitive and easy to reason about. His approach to introductory levels is to make the central idea clear, then revisit it in subsequent puzzles. For Bloom Bounce, the implication is to make a new object's first use easy to understand, and place the difficulty in its later interactions. [Developer interview about Patrick's Parabox](https://www.gamedeveloper.com/design/patrick-s-parabox-)

Traynor also describes short sequences that focus on an idea, and playtests that led him to add, change or remove levels when players were unprepared. Bloom Bounce's proposed 2–4 level cadence comes from the user's preference; this research supports teaching in small groups, not a universal numerical interval. [Developer interview on level design and playtesting](https://www.gamedeveloper.com/business/road-to-the-igf-patrick-traynor-s-i-patrick-s-parabox-i-)

Kristensen, Valdivia and Burelli's study models puzzle difficulty through player actions as well as completion. It uses Lily's Garden data, so it does not supply a difficulty formula for Bloom Bounce. It supports measuring what players do during a level rather than recording only whether they finish. [Statistical Modelling of Level Difficulty in Puzzle Games](https://arxiv.org/abs/2107.03305)

## Proposed object characteristics

| Object | Exact proposed behavior | Decision it creates | Visual explanation |
|---|---|---|---|
| Ordinary bud | An unoccupied bud beside an active creature pushes every adjacent creature one square away, then stays as a blocking flower. | Which movement is useful now, and which bud or landing square must remain available? | Bud opens; affected creatures hop; the open flower remains visibly rooted. |
| Rock | Stops an attempted hop into its square. That creature stays where it was, while other affected creatures can move. The bud is still spent. | Can I hold one creature still while the same bloom moves another? | Solid stone with a flat blocking face; the creature leans and settles back. Intro label: “Stops a push.” |
| Bare pond | An unsafe landing. Entering it fails the turn, even if another creature reaches home. | Which route needs a crossing, and which landing must be avoided? | Still water and ripples; highlight the failed landing. Intro label: “Needs a crossing.” |
| Lily pad over pond | A safe square while the pad exists. The pad sinks after its occupant successfully leaves, exposing the pond. It never sinks just because time passes. | Who should use the crossing, and when is it safe to give it up? | Leaf visibly depresses under a creature, then sinks on departure. Intro label: “Sinks after you leave.” |
| Current | A safe water tile with a fixed arrow. After each activated bloom's ordinary pushes, every unsaved creature on a current moves one square along its arrow. Each creature receives at most one current movement per bloom. | Where will a creature end after both movements, and will a later bloom carry it again? | Fixed directional arrow; show hop, then drift as separate motions. Intro label: “Carries one step each bloom.” |
| Matching home | Rescues its creature and removes it from occupancy. Other creatures can pass through without being rescued. | Is the creature still needed elsewhere before going home? | Matching name and shape as well as color; a visible arrival mark. |

Rock stopping is a change from the present collision-failure rule. Open flowers and occupied landing squares still cause failure in this proposal. The rock's flat, solid form and stopping animation must make this distinction understandable in playtests. If players consistently expect all solid objects to behave alike, revise the collision family before adding more levels.

Pond and current are now different decisions: one requires a safe crossing, while the other transports a creature predictably. Rock and pond are also different: the rock can protect a creature by holding it still; bare pond remains unsafe. A lily changes the pond's traversability, so it also has a role beyond appearance.

## Rules needed for consistent interactions

Keep the current tap-to-bloom control and deterministic movement. A distant or occupied bud does nothing and advances no other object. A legal bloom still consumes its bud if a rock prevents all adjacent movement.

Resolve ordinary pushes simultaneously from the starting positions. A rock cancels only the affected creature's movement. Check resulting occupancy for collisions, account for lily departures, then check unsafe landings and rescues. If a lily's occupant leaves during that phase, the exposed pond is unsafe for another creature arriving there in the same phase. A rock-blocked creature has not departed, so its lily remains intact.

If the push phase has no failure, resolve one simultaneous current phase from the resulting positions. Apply the same stopping, occupancy, lily and landing rules. Landing on another current does not trigger an extra drift that turn; that creature can drift again after the next activated bloom. A bad landing in either phase fails the turn, and success is awarded only after the complete turn is safe.

For the first prototype, homes and buds occupy ordinary ground; a lily may overlay a pond; currents, rocks and ordinary ground are separate terrain types. Level validation must reject ambiguous overlaps. Undo restores the entire turn, including sunk pads, consumed buds and rescues. Animation timing must not affect the result.

## Proposed first twelve levels

These are level briefs to author and verify, not twelve completed boards. The first four existing gardens are useful teaching examples, but their placement may change.

| Level | Main idea | What the player must understand |
|---|---|---|
| 1 | Push away | A flower pushes away from itself; match a creature to its home. |
| 2 | Save a useful bud | An unused bud can be a landing square. Blooming it too early closes that route. |
| 3 | Shared bloom | A single action affects both creatures; prepare both landings. |
| 4 | Introduce the rock stop | One creature stays against a rock while its companion moves from the same bloom. |
| 5 | Position before pushing | Move a creature beside the rock before using the shared bloom. |
| 6 | Release the waiting creature | A safe holding position must still allow that creature to get home later. |
| 7 | Introduce the lily crossing | Stand safely on the pad, then watch it disappear after leaving. |
| 8 | Reserve the crossing | One creature has an alternate route; the other needs the lily. Assign routes accordingly. |
| 9 | Combine rock and lily | Hold one creature while setting up the other's crossing; preserve a bud needed afterward. |
| 10 | Introduce the current | Predict the ordinary hop followed by the arrow's one-square drift. |
| 11 | Plan the next bloom | Another useful flower also advances a creature waiting on a current. Prepare both consequences. |
| 12 | Combine known behaviors | Reserve the lily, use a rock to control a shared push, and time the river route. |

Introductions at levels 4, 7 and 10 create a new behavior after every three completed levels. Each introduction can ease the immediate difficulty before its combination level increases it. New scenery or a larger grid does not count as the promised new discovery.

After level 12, continue the 2–4 level rhythm with a mix of new interactions and carefully tested objects. A pressure plate and linked vine gate is one candidate: the plate holds the gate open only while occupied, so one friend must help the other before returning home. It should be introduced only after the first three additions demonstrate enough understandable, enjoyable puzzles. Do not commit the proposed 30-level release to a long list of untested rules.

## Replacement level 12 design brief

The central insight should be: “Pip has another way home, so save the fragile crossing for Nori.” Design a compact board where a nearby home makes Pip's lily shortcut tempting, but taking it uses the only crossing Nori can reach. Pip's viable route initially leads away from home and uses the current. A shared bloom advances Pip while the rock holds Nori in a useful waiting position. Later movement releases Nori onto the reserved crossing.

This is a scenario to construct, not a claimed solution. Author multiple candidate layouts and keep one only when a solver proves the required interactions and human play explains why the choices matter.

The board should contain at least two moments with physically safe alternatives whose later consequences differ. Every required object must participate in the reasoning. Finishing one creature should not leave a long, obvious sequence for the other. A longer solution is acceptable when its moves support these dependencies; an arbitrary tap target is not an acceptance criterion.

## Feedback and help that preserve reasoning

Keep immediate bloom, hop, stop, drift and rescue feedback. Explain physical failures immediately and show the exact tile or collision. Keep undo and retry unlimited and free, with earned charms retained.

For the redesigned prototype, test replacing automatic solver-dead-end failure with an optional “Check route” action. A visible exhausted board with no usable bud can still report that it is stuck. If moves remain, let the player reason about them until they request the check. This changes current rule 8 and needs to be tested and documented with the new rules. The player should always be able to request a clear solvability answer.

Make hints progressively specific: first point to the dependency, then identify the relevant object, then offer the next bud on request. For example: “Who has another way across?”, then “Keep this lily for Nori”, then the next legal move from the current state. All tiers remain freely available. Never penalize a player for using them.

Each solved level still awards one named charm. A collection can reflect the lesson, such as a stone flower, lily or current spiral. Rewards mark completion; they should not be necessary purchases or power boosts for solving the next puzzle.

## Acceptance before calling a later level difficult

For every new mechanic, create a simple introduction and at least two distinct puzzles that depend on its behavior. Use an object-removal or substitution check: if changing it to ordinary ground or a generic obstacle preserves the same reasoning, revise its placement or remove it. Explain its rule in one sentence and verify that a player can predict it after seeing the introduction.

For every authored board, verify solvability, all valid winning paths, deterministic simultaneous outcomes, complete undo, repeated reward safety, and invalid level data. Record solution length, available choices, immediately safe choices and recoverability as structural evidence. These are diagnostic measures, not a numeric rating of fun or human difficulty.

Start with a small formative group of 5–8 people, including puzzle newcomers and experienced players; this is a practical first round, not a statistically validated sample size. Ask players to explain the next landing and the main solution insight. Record active solving time excluding interruptions, undo use, hint tiers, abandonment, and whether failures arose from a forgotten rule or a mistaken plan. Do not put a timer on the player-facing game.

Compare each person's experience across introduction and combination levels. If a later level solves itself once the next usable bud is noticed, deepen its dependencies. If players cannot explain an object's behavior, improve its teaching or visual cues before increasing complexity. Keep optional expert variants for players who understand the system quickly, without making newcomers pay for help.

The next implementation step is three small mechanic demonstrations, followed by several replacement level 12 candidates. Integrate them into the main preview only after the shared rule model and interaction checks pass. Native mobile production still follows prototype validation.

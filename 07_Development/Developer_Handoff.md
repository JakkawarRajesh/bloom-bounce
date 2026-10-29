# Developer handoff

> Historical planning handoff. Native Unity development has since been implemented. Start with the [current developer README](../README.md) and [Unity notes](Unity/BloomBounce/README.md). Older status and next steps below are preserved as history.

Prepared on 17 October 2026 for `D:\Rajesh\Bloom_Bounce folder`.

## What the user wants

A mobile puzzle that is immediately understandable but requires real reasoning. Every level should involve thinking, a simple action, visible feedback, a collectible completion reward, and a clear failure with free correction or retry. Visual explanations matter: the user wants to see the actual goal, rules and consequences rather than imagine them from an abstract pitch.

The desired audience includes Gen Z, and commercial success is a goal. Neither audience fit nor monetization is validated. Do not describe the concept as proven commercially successful or wholly unprecedented. The user wants a complete checklist review before mobile development begins.

## Current implementation

A twelve-level validation candidate has now been prepared in `02_Playable_Preview/Validation_12`. Its [rule and level review](../01_Game_Design/Validation_12_Rules_and_Level_Review.md) records character behavior, each level's reasoning, verification and the sequential feedback process. The user asked to be told when preparation was ready, then to begin Visualize play one level at a time. Start with level 1 when they request it; do not reveal the solution in the introduction. The following section documents the preserved four-garden baseline.

The editable demonstration is `02_Playable_Preview/bloom-bounce-play.html`. Its standalone export is `02_Playable_Preview/index.html`. It contains four boards, CSS creatures and scenery, a level picker, reasoning hints, undo/retry, explained failure and one collectible per completed level.

The fragment contains its own board definitions and deterministic JavaScript rule functions:

- `initial`: creates the starting state.
- `usable`: checks whether an unoccupied unused bud has an adjacent active creature.
- `step`: computes the push and all creature outcomes before deciding success or failure.
- `route`: searches for a winning continuation with memoization.
- `resolved`: marks a playing state failed when no winning route remains.
- `replay` and restoration logic: reconstruct play from the recorded moves.

State includes creature positions, used buds, saved creatures, outcome and failed landing details. The interface remembers a move sequence and awarded charm IDs. Host state is used in the conversation; the standalone export supplies fallback browser storage where available. This is not yet a native game or a production save system.

Current source of truth: [current rules](../01_Game_Design/Current_Game_Rules.md). Do not silently replace them with the film's earlier rule implementation.

## Verification

From the project root:

```powershell
node '.\02_Playable_Preview\verify-inline-play.cjs'
```

The packaged check covers four solutions (A, ABC, BAC, BCA), 13 explored playing states and 16 transitions, plus targeted checks. It checks input immutability, creature-order independence and representative harmless or losing moves. These counts cover these small demonstrations, not future arbitrary levels.

The original 15 October audit has a different scope: the earlier demonstration and two film boards. Preserve its dated findings as evidence. Its scripts are archived with the original path assumptions documented in [the evidence notes](../04_Development_Checklist/Historical_Evidence/README.md).

## Completed deliverables

1. English concept film: 1920 by 1080, 30 fps, about 4:06, with captions and editable Remotion source.
2. Four-garden interactive preview with a portable Node verification harness.
3. Forty-item historical development-readiness audit and current follow-up checklist.
4. Rule summary, research notes, asset register and proposed prototype scope.
5. Earlier concept films/previews, source material, user reference screenshots and review frames in the archive.

The historical render status records that the finished film was decoded, inspected at selected frames and checked for audio signal/clipping. Copy verification does not replace those checks or constitute a new render review.

## Work that remains

Start with the active [development checklist](../04_Development_Checklist/Current_Status.md), not the historical audit counts. Resolve a shared rules module, level-data validation, a varied 12-board prototype, reliable saving and player comprehension before expanding production. Test real devices before promising touch quality or performance. Engine choice remains open; Godot 2D was a candidate, not an approved or completed implementation.

The 30-board MVP, five charm sets, daily puzzles, sharing, optional ads and paid cosmetics are proposals. No ad SDK, purchase system, cloud save or store release has been implemented here. Free undo and retry remain part of the design direction.

## Working practices

- Preserve original evidence and label superseded concepts clearly.
- Keep rule changes, preview behavior, tests and documentation consistent.
- Accept any valid winning path; do not hard-code an expected solution as the only success condition.
- Record completion rewards by level and make repeated completion safe.
- Keep generated build folders separate from editable source.
- Update the asset register before adding production art, fonts or sound.
- Record a test result only for the actual scope exercised.

## Dependencies

Playing the exported HTML uses a browser. Its wrapper includes external interface-helper references; offline behavior still needs validation. Running the current puzzle verification needs Node.js without npm installation. Watching the MP4 needs a normal video player.

Film source uses the existing Remotion dependencies under `D:\youTube_for_hostorical_political`, an existing Chromium executable and, for narration regeneration, the existing Python/Kokoro setup. They were not duplicated into this project. The film README documents environment overrides. Rendering is optional maintenance work and was not started by this migration.

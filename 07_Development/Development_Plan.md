# Development plan

> Historical pre-Unity plan. The native 12-level game is now in `Unity/BloomBounce`. Use the [current developer README](../README.md) for implementation status and handoff instructions.

Status: concept and four-board browser demonstration. A native mobile game has not been created.

## Next milestone: validation prototype

Build toward 12 authored boards: six to teach the rules and six to test reasoning variety. Use the current four boards as reference examples, not proof of a complete difficulty curve.

The prototype should include one deterministic rule model, validated level data, replayable moves, explainable failure, hints, free undo/retry, one collectible per completed level and dependable local saving. Keep ads and purchases out of this validation milestone.

## Engine decision

The original audit proposed Godot 2D and Android first as a candidate, not an approved implementation choice. Decide after validating the target export, touch behavior and development workflow. No engine or mobile SDK was installed as part of project organization.

## Acceptance evidence

- New players understand the goal and explain a legal move.
- Every authored board is solvable and accepts all valid solutions.
- Movement and outcomes do not depend on data ordering or animation timing.
- Save/reload, app interruption, undo and retry preserve correct progress.
- Real devices support readable labels, comfortable touch and stable performance.
- Player sessions show that the puzzle itself is enjoyable before expanding content.

If the validation prototype succeeds, review the earlier proposal for a 30-board MVP and five collectible sets. Daily puzzles, sharing and commercial integrations follow evidence, not an assumed schedule.

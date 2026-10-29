# Research notes

This section preserves findings from the 15 October 2026 readiness audit and links to later design research. It is not a verified ranking of the top 50 games.

## Difficulty research on 17 October 2026

The user found the proposed inline level 12 too easy and requested meaningful new gameplay every 2–4 levels. The [difficulty and mechanics proposal](../01_Game_Design/Difficulty_and_Mechanics_Proposal.md) connects developer interviews and puzzle-difficulty research to a proposed twelve-level progression, distinct object behaviors, help design and player testing.

The [structural audit](Level_12_Structural_Audit.json) finds three six-bloom solutions, all beginning B C A, the same sequence and shared-push idea as the fourth garden. Across 55 transitions from 28 nonterminal states under the raw rules, interchanging ponds and rocks preserves gameplay outcomes. The proposed behaviors are not implemented in the four-garden reference preview.

Run the audit against the inline level 12 fragment with `node 05_Research/audit-level12.cjs <fragment-path>`. Add `--json` for full evidence including the board and source hash. Raw-state traversal includes branches that the interface's automatic dead-end check would stop earlier.

## Existing findings

The game combines deterministic spatial reasoning, one-tap actions, visible consequences and a collectible reward. These are design hypotheses worth testing; there are no player-retention, revenue or audience-fit results yet.

The original audit identified adjacent mechanics and similar names:

- [Anime Mochi catalogue](https://animemochi.com/) — referenced in the audit for Mochi Puff and adjacent push/arcade interactions.
- [Bloom and Bounce](https://minhdarkmaster.itch.io/bloom-bounce) — related title and garden theme; the audit describes different aimed-fruit gameplay.
- [Halo Gummy Bloom Bounce](https://play.google.com/store/apps/details?id=com.prismgrove.halogummybloom) — another similar published name recorded in the audit.

These references do not establish legal name clearance or prove that the proposed mechanic is unique worldwide. Recheck availability before naming or publishing a product.

## Questions to answer

1. Can a new player explain why a bud is the right move after a short introduction?
2. Do later boards create different reasoning problems, rather than repeating the same solution?
3. Does collecting a garden charm motivate another board?
4. Do intended players like the visual tone and want to share a puzzle?
5. Can the game retain players before ads or paid content are introduced?

Record future research with its date, source, method and practical design consequence. Keep observations separate from predictions. Official store and platform references from the original review remain in the development checklist; recheck them for the actual release build.

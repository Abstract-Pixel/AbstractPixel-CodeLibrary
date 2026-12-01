# Mega A: the save back end

**Milestone:** when this is done, the save system writes each changed file once, upgrades old files safely through a
migration chain, has a small daily API, finds its config through Preloaded Assets, and the hierarchy labels can be
switched off. No input from the owner is needed.

Estimate: 17 weekly points (stages 4 + 6 + 4 + 3). Run rules: [BRIEF.md](BRIEF.md) "Run rules".

## Stages (in order; one at a time, one agent drives the Lab Editor)

| Stage | Ticket | Builder | Checker | Estimate |
|---|---|---|---|---|
| A1 | [Write once, one address module, readable files setting](tickets/A1-write-path.md) | Opus medium (batch 1), Sonnet medium (batch 2) | Sonnet high, 1 session | 4 |
| A2 | [Migration chain: format and data versions](tickets/A2-migration-chain.md) | Opus medium (batch 1, rows 1-4), Sonnet high (batch 2) | Sonnet high, 1 session | 6 |
| A3 | [Smaller daily API, cut list, error pattern, old lint](tickets/A3-api-trim.md) | Opus low (batch 1, API shape, owner pick), Sonnet medium (batch 2) | Sonnet high, 1 session | 4 |
| A4 | [Config through Preloaded Assets, label switches](tickets/A4-preloaded-and-labels.md) | Sonnet medium | Sonnet high, 1 session | 3 |

A1 also starts with one small step: `lint_gm.sh` learns `--module <Name>` (default folders of that module), so every
later lint call is one argument. At most 30 lines in the script.

## Exit rows (the last checker runs these on the final mega A commit)

| Id | Row | Verify by | Evidence |
|---|---|---|---|
| AX1 | Save module EditMode, PlayMode and sample tests all pass in the Lab | TEST | test run summary |
| AX2 | Lab (Unity 7) compile clean; Unity 6.7 compile clean; lint `--module SaveSystem --all` returns 0 | TEST | console excerpt, lint output |
| AX3 | In Play mode, sample 01 "Save A Field" and sample 03 "Save Slots And Continue" (game profiles) save, quit Play, enter Play, and restore every value, with the config living outside `Resources` | PLAY | stills before and after, log lines |
| AX4 | A Lab **development player** (Mono, one sample scene) saves, quits, relaunches and restores; its save files are compact; the config is found through Preloaded Assets | BUILD | Player.log excerpt, one file's first line |
| AX5 | A file written in the old (pre-chain) v2 layout and a test data class at data version 1 both load, upgraded, in Play mode, with the before-upgrade copy in `Backups/` | PLAY | log lines, folder listing |
| AX6 | Save module Console warnings in the Lab: count before mega A, count after (must not grow; every warning in a touched file is gone) | TEST | two counts |

Rally is not touched in mega A. One Haiku hand-off for the whole mega, at the end, at most 60 lines.

# Workflow inbox (append only)

Any role adds one line when something cost time or went wrong: what happened, what it cost, the change you suggest, the
file it affects. Rules never change mid-ticket. At a mega ticket close the retro lists each line as promote to a rule,
turn into a script, or drop, and the owner approves the list once. Lessons for every project go to
`~/.claude/skills/feature-run/IMPROVEMENTS.md`.

| Date | Line |
|---|---|
| 2026-12-01 | Planner: estimates are in **weekly points**, sized from the Game Management mega tickets 13 and 14 (a builder session about 1 to 2 points, a checker about 1). After stage A1 closes, compare the real points with the header and re-size the rest. Affects every ticket header. |
| 2026-12-01 | Planner: the owner says effort is not capped across models (a Sonnet high checker under an Opus medium orchestrator). The feature-run SKILL.md says it is (observed once, not tested for Opus). The orchestrator records the effort each child actually ran at in RUN-LOG.tsv; the retro settles it. Affects `~/.claude/skills/feature-run/SKILL.md` "Models". |
| 2026-12-01 | Owner: a builder got stuck on a Unity "reload scene" dialog; the read/press scripts existed but children only had one table line. Added PIPELINE.md "Unity pop-ups" and a line in every child prompt. Suggest the same section in the GM PIPELINE and in feature-run BUILDER/CHECKER. |
| 2026-12-01 | A1 checker: no agent tool presses the save samples' IMGUI buttons (Pipeline simulate_pointer and Windows mouse clicks both failed), so every PLAY row on a sample falls back to OWNER. Cost: row 6 unproven; AX3 will hit the same wall. Suggest: a small Editor-only probe that clicks an IMGUI button by its label through the sample's own OnGUI, or give samples a keyboard shortcut per button. Affects T/EditorProbe.cs or Samples/Shared. |
- 2026-12-01 owner: stranger agents have reported steps as "not tested" before. Cost: a stranger run that proves less than asked. Change: every stranger prompt says in its first lines that every goal step is done or reported BLOCKED with what was tried; untested is a fail. File: STRANGER-PROMPT.md (GM and save).
- 2026-12-01 B1: unfiltered run_tests in Rally ran 2400+ library tests and froze the Editor CLI 45+ min. Suggest: PIPELINE.md Rally test command must name --filter Assembly-CSharp-Editor. File: PIPELINE.md Commands.
- 2026-12-02 B3: dev player runs with Steam open let Steam Auto-Cloud upload test saves and RestartAppIfNecessary start the store build. Suggest: PIPELINE/RALLY-DOGFOOD: player runs only with Steam CLOSED and the exe started with -WorkingDirectory of its folder (steam_appid.txt); BX4 tested with Steam Cloud off for the app or on a test Steam account. File: PIPELINE.md Rally safety, RALLY-DOGFOOD.md.

# 23 Final audit: use everything a developer can use or see (Opus, high)

Type: audit      Blocked by: every other Settings ticket except 16 (runs last, before the owner walk)
Why (owner, 2026-12-07): the owner kept finding small broken things the checkers missed: a dead sample link, a see-through tooltip, a history panel that barely resizes, code colours. Not core systems, but things a developer sees. One last careful pass finds them before the owner does.
Model: a NEW session, claude-opus-5-5 at high effort (not a pool session; never raise a running session's effort).

## The audit: try every item, don't just read it
The auditor finds problems. It doesn't fix them.
1. **Docs window:**
   - every page in the contents tree, every link and button (Select / locate, "Learn more", "?", glossary hovers, history, search, back and forward);
   - every code block compiles and does what the page says.
2. **Every Editor tool:**
   - the Settings Page (list, filters, every column, opened Setting, preset table, "+ Add Setting", drag and drop, Undo);
   - onboarding from scratch, scene setup and the toolbar button, Make a Copy, Fill Rows, the Menus card's "Fix navigation";
   - every tooltip, every menu item under Tools.
3. **The code a developer writes:** follow each guide page literally in a clean scene (make your own Setting, an Applier, the daily API, the menu without game management, moving the menu to game management). Each must work exactly as written.
4. **Sample 01 and the built-in Settings in Play mode:**
   - each built-in Setting really changes the game and is kept after a restart;
   - mouse, keyboard and controller (virtual input) on every row;
   - Back everywhere.
5. **Look:**
   - Editor-window stills of every tool at a narrow and a wide size;
   - anything cut off, overlapping, see-through, misaligned or unreadable is a finding.
6. **Unity 6.7 (newest) and Unity 7:** compile clean, tests green, no console errors or warnings while doing all of the above.

## Output
`Sessions/23-final-audit/AUDIT.md`: one row per item tried, PASS or FAIL, with evidence (a still or a log line). Each FAIL row says how to see it, what was expected and what happened.

## After the audit
The orchestrator groups the FAILs into fix batches. Each batch goes to a builder, then a separate checker (as normal tickets, 23a, 23b, …). The auditor re-tries only the FAIL rows at the end.

## Buyer view (owner, 2026-12-07)
Read `Wayfinder/BUYER-VIEW.md` first. Its questions set the page order, the Home page and what each page must answer.

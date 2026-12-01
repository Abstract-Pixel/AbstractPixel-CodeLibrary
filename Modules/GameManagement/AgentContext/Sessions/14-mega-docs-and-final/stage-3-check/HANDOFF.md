# Ticket 14 stages 1 to 3 handoff
## Result
Stages 1 to 3 (docs wiring, seven guide pages, API section) are built and checked. Checker verdict: passes, with one open bug (B1) and two items the checker could not do (see below). Commits are on library main, not pushed.
## What was built
- Stage 1: Help buttons and "Learn more" links now open topic pages in the docs window. Find-a-problem page (11 problem kinds). Home, contents, terms. Tests for links, anchors and wording.
- Stage 2: Seven guide pages (get started, concepts, set up a game, requesters, reactors, debugger, troubleshooting). Three pictures with numbered marks.
- Stage 3: One API page per public type (50 pages), plus the daily API page. A generator writes missing pages. A test fails when a public type has no page. Empty `///` comments filled in (comments only, no behaviour change).
- Checker fixes (14-3c): API pages added to the contents tree, five Refused reasons added to troubleshooting, three wrong comments fixed, Unity 7 warnings fixed on two new files.
## Tests and lint
- Module EditMode tests: 573 of 573 (checker run; the stage 3 builder said 574).
- Scene docs guard: 31 of 31. Docs engine: 72 of 72.
- Lint on 70 files since 4c5fc9d: 0 errors, 0 warnings.
## Commits (library main, base 4c5fc9d, not pushed)
- db7e281 (stage 1), da0cac4 (stage 2), db68448 (stage 3)
- b949e31..d7fefdd (checker fixes)
## What the developer sees differently
- Every "?" and "Learn more" button opens the new page, not the old readme.
- Tools > External Project Tools > Game Management > Open Game Management Documentation opens the docs.
- Tools > External Project Tools > Game Management > Write Missing API Pages writes pages for new types.
- The state inspector has a help row at the top.
- The docs window toolbar is crowded at 760 px (B1).
## Not verified (UNVERIFIED and NOT POSSIBLE UNATTENDED rows)
- Stage 1 CHECKS rows 9 to 11: the five clicks and the reload and size checks were done by the stage 3 checker (its rows 7 to 9). Still open: Rally 6.3 compile, and the docked window. Carried to stage 5 and OWNER-WALK.md (ticket 13).
- Stage 2 CHECKS rows 4 and 5: debugger, requesters, reactors and get-started not looked at in the window; 480 and 1200 px stills. Carried to stage 4 and stage 5.
- Stage 3 CHECKS row 7 (Preferences "?" by call only), row 10 (window docked: NOT POSSIBLE UNATTENDED, the dock layout changed by hand), row 11 (Preferences button is IMGUI: NOT POSSIBLE UNATTENDED), row 16 (full module run not repeated, see B3), row 17 (Rally 6.3 compile). Carried to stage 5 and OWNER-WALK.md (ticket 13).
## Open bugs
- B1: At 760 px the history text draws on top of the breadcrumb in the docs toolbar. It is in the shared engine, so the Scene docs window probably shows it too. Owner decides, because the Scene docs must not change.
- B2: Unity 7 static-field warnings (UAL0010, UAL0013) already exist in GameManagement in five files, and one CS0108 in StateInputMapsPanel. They predate this ticket. Stage 5 must write the real count, not "none".
- B3: The full module run was not repeated after the last checker edits. The Lab Editor showed a "Scene(s) Have Been Modified" dialog for Minimal Game. Stage 5 reruns it. Do not pick Save or Don't Save without the owner.
## Traps found
- A compile while Windows was short on memory crashed the Lab Editor once. Check memory before a compile.
- Pages edited outside Unity show stale text until another page is opened first.
- The shell tool refuses heredocs with apostrophes. Write script files with the Write tool.
## Next session
Stage 5 first: versions (full EditMode runs on Rally 6.3, a 6.7 Editor and the Lab), code review (`/code-review high`), housekeeping, then the final hand-off. Then stage 4 (cold read and review pack) if budget remains.
First things to do:
1. Fix the open items in order: B3 (rerun the full module run; answer the Minimal Game dialog with the owner's choice), B2 (write the real Unity 7 warning count), then Rally 6.3 compile.
2. Do not redo the stage 1 to 3 checks. They passed.
3. B1 needs the owner's yes before any change to the shared toolbar.
Files and commits needed: library main at d7fefdd or later, base 4c5fc9d. Nothing is pushed yet.

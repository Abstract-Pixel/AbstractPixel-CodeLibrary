# S3 verify part A progress (verifier)

## Steps
- [x] 0 State: repo_status; Rally owner hashes OK at start (fonts, catalog, MainMenu); Lab ProjectSettings.asset has a dead preload line from test run (remove at end)
- [x] 1 Clean compile (0 err 0 warn), module tests 252/252, Sample 01 flow 1/1 (rows v1-v3 in CHECKS.md)
- [ ] 2 Passes (below)
- [ ] 3 Fixes
- [ ] End: remove dead preload line, re-hash Rally owner files, restore Editors idle

## Pass plan (5 passes: the must-have list has 4 groups plus the 2 owner feedback points; each pass is a different angle)
1. Window lifecycle: menu entry, dock, open before/during/after Play, recompile with it open, domain reload off x2 Play (must-have 1, C5, C6)
2. Live journal: full journal at configured size and minimum 8, live update, selection kept, no lag, stills 480/760/1200 (must-have 2, 3, C7, C8)
3. Owner feedback: long and similar requester names, narrow and wide, overlay too, toggle-input hint in applied detail (must-have, C12)
4. Navigation and breakage: click to state asset and requester, destroyed / non-object / unloaded scene greyed, deleted/renamed state assets, spam, time scale 0, real input (C2, C3, C8, C10, C11)
5. Rally: window in Edit mode, parity scenarios R1 R6 R7 R8 where Play is not needed; Play-dependent ones recorded NOT POSSIBLE UNATTENDED

## Findings
none yet

## Handover
(not needed yet)

## Log (pass 1, Lab, Unity 7a16)
- Tools: scratchpad probe v3/V3.cs + v3/v.sh (not saved in repo). Sample backup at scratchpad v3/sample-backup (+ sample-hashes.txt) because Chk.Prep writes the sample settings asset; Chk.Restore at end.
- p1: menu entry opens window (1 instance), hint line visible, stills read. Docked next to Console via DockArea.AddTab: docked=True, live in Play (7 entries), real queued Esc key -> Pause row appears, real mouse click on State link selects row+StateSO, footer right.
- Observed: after Play stops the window keeps showing the last session's journal (GameStates keeps the machine). Not a bug by spec so far; note for report.
- Pass 1 done (v4-v10). Note: project already has domain reload OFF (EnterPlayModeOptions=DisableDomainReload), so every Lab Play so far ran that way.
- Console during pass 1: 2x "Failed to create folder" = expected output of an existing S2 test (AFailedRun_..., Assert.Throws), not S3. 4x NRE in HostView.GetExtraButtonsWidth = my probe's second dock method (GetWindow with dock-next-to; window then has no panel), not library code.
- Full recompile prints ~400 UAL0010/UAL0013 warnings library-wide (static fields). New in S3: RequesterLabel.cs static Origins cache (2 more of the same kind). Low; Part B decides.
- Sample settings asset is modified by Chk.Prep (toggle action). Backup: scratchpad v3/sample-backup. MUST run Chk.Restore and compare hashes at end.
- Pass 2 (rows v11-v14) done except re-run after fix. Journal size set back: Sample settings JournalSize currently 128 (original value must be checked against backup hash at the end).
## Findings
- F1 (open, fixing): journal column headers do not scroll with the rows. At 480 px the rows are 643 px wide and scroll sideways but the header stays, so "Requester" sits over the Reason column. Fix plan: header min-width 640 + translate with the list's horizontal scroller (DebuggerWindowView.SetUpList), test first.
- F1 FIXED (021f7ee on gmr, merged to main 7c85b99): headers follow the sideways scroll; Reason column flex-basis 0 so a long reason no longer stretches the row (it was 783 px wide); test DebuggerWindowViewTests (2). Full tests 254/254.
- F2 FIXED (same commit): a requester destroyed (or state renamed) while the window shows its row left the link blue and the click did nothing. Rows are now rebound every 0.5 s while idle. Verified live (v15).
- Pass 3 (owner feedback): requester names long/similar at 480/760/1200 + overlay done. Note: two names that differ only after ~28 characters ("...Name 1" vs "... Name 2") look the same in the list row and the overlay; the window gives the full text in the tooltip and the footer, the overlay cannot (no input). By design, recorded as observation.
- Worktree for gmr commits: scratchpad wt-gmr (remove with `git worktree remove` at end).
- NEXT: pass 4 rest (spam clicks C8, time scale 0 C10 done implicitly in Pause, deleted/renamed state C2), pass 5 Rally, hash checks, restore sample settings (Chk.Restore) + JournalSize back, remove dead preload line in Lab ProjectSettings.asset.

## Continuation 2 (2026-11-29)
- Cleanup done: Lab Play stopped, sample settings assets restored to HEAD, ZZ_Trial removed, preload line reverted, wt-gmr already gone, icons stash dropped, ledger stash kept (LEDGER.md has all 56 lines). Lab Assets/GameManagement/States/New State.asset (untracked, dated 2026-11-28 12:58) is not from S3: left alone.
- Pass 4 done (v17-v19), pass 5 done as far as possible (v20-v22). Rally owner hashes OK. Rally GameManagment.prefab UniqueId churn reverted by hand.
- Decision: two requester names differing only after ~28 characters look alike in the list row and overlay. Window: tooltip and footer give the full text. Overlay: cannot (no input). Kept as designed by the spec ("cut with …"); left for the owner as an open note, not a defect.
- Observation, not S3: Lab console had NRE in StateMenuReactor.OnEnable/OnDisable (S1 code) at code reload and Play stop, 07:51 on 2026-11-29, before my first Play this session. Not reproduced in my Plays.
- Part A closed: STATUS TESTED.

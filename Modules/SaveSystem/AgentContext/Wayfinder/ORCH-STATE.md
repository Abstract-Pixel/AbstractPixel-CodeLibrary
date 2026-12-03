# Orchestrator state: mega A (save back end)

Run start: 2026-12-01. Orchestrator: Opus 5.5 (this session). Weekly meter at start: 7%. 5-hour at start: 41%.
Points spent this run (weekly): 9 (after A2 close: A1 4, A2 5). Forecast: A3 4-5 + A4 3 + exit/hand-off ~2 -> mega A ~19 of the 60-point line.
Order: A1 -> A2 -> A3 -> A4 -> exit check (AX1-AX6) -> Haiku hand-off. Push library main at each stage close.
Current: mega A CLOSED (AX1-AX6 PASS, library main c615a790+hand-off, pushed). Next: mega B waits for the owner's go on BRIEF.md; 70% wait rule applies again.
Sessions: A1 builder 1 = local_d73b2d46-7056-4953-8e0b-b7bc2c4e1719 (opus-5.5 medium), started at 5h 41%, weekly 7%; A1 builder 2 = local_0f29c643-5f82-4766-a623-e3f16a77487c (sonnet-5.5 medium), started at 5h 51%, weekly 9%; A1 checker = local_a79fe818-cd68-441d-a1f8-178ebe9b4803 (sonnet-5.5 high), started at 5h 58%, weekly 10%; A2 builder 1 = local_d73b2d46 (cleared and reused, opus-5.5 medium), started at 5h 64%, weekly 11%; A2 builder 2 = local_a79fe818 (cleared and reused, sonnet-5.5 high), started 11:41 UTC just after the 5h reset (meter still showed a stale 83%), weekly 14%

## Decided without you
- Exit check BUG-1 (statics warning in `SceneManagement/Editor/Settings/SceneSystemSettingsAssets.cs`): 3 lines in one file, inside SMALL_BUG, so I fixed it myself instead of a builder round (cheaper, same guarded attribute as the save files). The scene module's other editor files still warn; mega A did not touch them: follow-up.
- A3 row 8 (novice read) failed on names. Fixed without asking, per the owner's novice rule: the save file class `SaveFiles.GameProfile` becomes `SaveFiles.GameProfileData`; public "slot" names become "game profile"; `SaveFileReference` string constructor internal; new configs default to Auto Set Up plus a clear error when saving with no game profile open. Saved JSON keys and file names unchanged. Owner may reverse.
- Owner (2026-12-01 10:44): the A3 API must be extremely easy, so a novice engineer can understand and use it. Added "The owner's rule" to the A3 ticket (Quick start in 10 lines or fewer, plain names, plain XML summaries, advanced reached from daily calls, wrong use names the right call) and must-have row 8 (a LOOK novice check by the checker). A3 batch 1 moved from Sonnet medium to Opus medium because the API shape is what every future game learns first.
- Owner (2026-12-01): A3 builder batch 1 runs on **Opus low**, with a tightly scoped prompt (`Sessions/A3/PROMPT-builder-1.md`: one goal, the five novice checks as pass/fail, allowed files, order of work, report format). Checker stays Sonnet high. The module has no README.md, so batch 1 writes one with the Quick start (ticket rule 1 now names that path). Callers and doc pages that name a changed call are in scope (name-only edits), because a rename that breaks them would fail row 1.
- A2 BUG-1: a failed data upgrade step resets only that object, not the whole file (DECISIONS.md says "that file starts from defaults"). Kept as built: every safety promise holds (old file untouched, never saved over, log names file, step and backup) and less player data is lost. Same for data-upgrade backup folders named `before-<Class>-v<old>-to-v<new>` (two classes upgrading 1->2 would otherwise share a folder). On OWNER-WALK for the owner to confirm or reverse (reverse = one fix builder, rerun rows 2 and 4).
- A3 gate fail (3 Hierarchy badge tests) sent to the batch 2 builder, not back to batch 1: batch 1 ended at 224k context, near WRAP_AT 250k.
- Owner (2026-12-01 ~12:45): skeptical about `[DataVersion]` ease of setup. C5 (stranger) goal now includes a data shape change the stranger must solve unaided (goal does not name DataVersion), a "versions" report section, row 6, and a no-excuses rule (every step done or BLOCKED with what was tried; untested = fail, sent back once). After C5, write a PROPOSED.md entry: DataVersion as built vs an automatic save file version in Project Settings (owner idea), with the stranger evidence and a cost. Not built in this run.
- The owner's `/feature-run run mega-A.md` counts as the go: A1-A4 set `approved: yes`, status `todo` in TICKETS.md.
- The planner's uncommitted files (AgentContext/, the five new GLOSSARY.md terms) committed as `plan:` before A1 so the
  builder starts on a clean tree.

- Owner, 2026-12-01 mid-run: Opus (medium or high) only when really needed. A1 builder 1 stays on Opus (already
  near its wrap point); A1 batch 2 and A2 builder go to Sonnet medium; Opus medium only if a Sonnet fix round fails.
- Owner, 2026-12-01: use Sonnet high too, above all for checking. Ladder: Sonnet medium (plain builders) -> Sonnet
  high (hard logic builders such as A2, every checker and re-checker, fix rounds) -> Opus medium only after Sonnet high fails.
- Owner, 2026-12-01 (then away, run autonomous): judge the model per ticket; use Opus when it is really required.
  Picks: A1 b2 Sonnet medium (a setting, a Play check, timing). A2 b1 Opus medium (chain design, backups, failing
  steps: a wrong design corrupts every future game's saves); A2 b2 Sonnet high. A3 Sonnet medium (cuts, renames, lint).
  A4 Sonnet medium. Every checker Sonnet high. Fix rounds Sonnet high; Opus medium if the fix is in the A2 chain.
- No "Together" sample exists: A1 row 6 and exit row AX3 now name sample 01 "Save A Field" and sample 03 "Save Slots
  And Continue".
- Owner: a builder got stuck on a Unity reload-scene dialog. PIPELINE.md gained "Unity pop-ups" (when to look, read,
  press, which button) and every child prompt now points at it.
- A2 b1 made a failed data step reset only that object, not the whole file (ticket said the file): less player data
  lost. Accepted; the checker judges it against DECISIONS.md.

## Ledger (role | model | 5h before-after | weekly before-after | ctx start-end k | outcome)
- A1 builder 1 | opus-5.5 medium | 41-51 | 7-9 | 100-260 | CONTINUE, rows 1-4 done (3eb087b, f931822); gate ok after orchestrator regenerated glossary-data.js; lint 3 old findings left for A3
- A1 builder 2 | sonnet-5.5 medium | 51-58 | 9-10 | ?-182 | BUILT rows 5-7 (5aba36a, 24374cd, 460da81); gate ok; row 6 sample name wrong in ticket, fixed
- A1 checker | sonnet-5.5 high | 58-64 | 10-11 | ?-190 | DONE PASS, 1 fix (6db9e1a); row 6 OWNER (IMGUI clicks impossible); push denied to child, orchestrator pushes
- A2 builder 1 | opus-5.5 medium | 64-79 | 11-14 | ?-260 | BUILT rows 1-4 (917580d); lint clean on its changes; scene churn reverted
- A2 builder 2 | sonnet-5.5 high | 0-6 (just after reset) | 14-15 | 101-173 | BUILT rows 5-7 (4b26128, f1797e3); row 7 PLAY by code only; gate: lint 0, 438 save tests pass, 0 fail; one "Scenes Have Been Modified" dialog met by my own test run, already gone
- A2 checker | sonnet-5.5 high | 6-9 | 15-16 | ?-137 | TESTED rows 1-6 PASS, row 7 OWNER; BUG-1 decided by orchestrator (kept per-object)
- A2 CLOSED | actual 5 weekly points (11->16) against estimate 6 | bug rounds 0 | BUG-1 decided, row 7 OWNER
- A3 builder 1 | opus-5.5 low | 9-20 | 16-17 | ?-224 | BUILT batch 1 (6a488d3): API trim, README Quick start 8 lines; gate: lint only old findings (row 6), 3 NEW failing HierarchyBadgeRowsTests -> batch 2 first item
- A1 CLOSED. Real cost 4 weekly points (7->11) against estimate 4.

## Usage wait exception (owner, 2026-12-01, mega A only)
For the rest of mega A (A4 builder, A4 checker, any fix round, exit checker AX1-AX6, hand-off) do NOT wait at USAGE_WAIT_5H 70: keep starting children up to the 5-hour limit to finish and confirm mega A. Only if the limit is actually hit, wait for the reset and resume. Mega B and later: back to 70.
UPDATE (owner, 2026-12-01 ~15:45 UTC): let the running A4 fix round finish (then gate and close A4). Do NOT start the exit checker unless the 5-hour window has room for it (a Sonnet high checker costs about 10-15 points): otherwise wait for the reset (16:40 UTC) with a background sleep, then start it.

## Child effort (owner, 2026-12-01, FINAL)
NEVER call set_session_effort or set_session_model. The app still asked the owner even after the allow rule, so changing effort is banned for this run.
Fixed children, effort never changed again:
- local_a79fe818 = Sonnet high: every checker, re-checker and exit checker (re-checks run at high, not one step lower).
- local_0f29c643 = Sonnet medium: every builder and fix builder (a fix that needs high goes to local_a79fe818 instead).
- local_d73b2d46 = Opus low: only where a ticket names Opus low.
Only clear_session + send_message to reuse them.

## NEXT-PROMPT

Standing notes for every new builder, fix builder, checker and re-checker prompt (add as lines, after the Numbers line):
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs.
- Warnings (owner, 2026-12-01): follow PIPELINE.md Save rule 6, "Warnings, fixed as you go": fix warnings in the scripts you write, edit or review, then and there; no extra files; list any you leave, with the reason.
- Names (owner, 2026-12-01): every new or renamed name is as specific as possible (`ProfileNumber`, never a bare `Number`); checkers list bare names as findings.
- Never end your turn to wait for tests: wait in a background Bash loop that polls `unity command test status` until done, then carry on.
After A2 closes, the A3 builder batch 1 prompt (Opus low) is ready: `Sessions/A3/PROMPT-builder-1.md`. Send: "Read <that path> and follow it." to a cleared idle session set to opus-5.5 low.

# Mega B (started 2026-12-01 18:20Z, owner go; 5h 16%, weekly 31%)
Rules: wait at 5h 70% (no exception). B4 only if every B3 exit row PASS.
## Decided without you (mega B)
- Steam was running at start; closed it with steam.exe -shutdown (run rule: Steam stays closed).
- Mega A children (local_0f29c643, local_a79fe818, local_d73b2d46) were started by the old orchestrator, so clear_session refuses them. Started new fixed children once each: builder Sonnet medium = local_13a7af09-d808-418c-a1f9-c0a7d4905852 (b-builder-sonnet-med). Checker Sonnet high and Opus medium to start once when first needed.
## Ledger (mega B)
- B1 builder 1 | sonnet-5.5 medium | 5h 16- | weekly 31- | rows 1-3 | running
## NEXT
After B1 builder 1: gate (files, Rally compile, grep), then builder batch 2 rows 4-6 via clear+send to local_13a7af09.
- Owner (2026-12-01 ~18:40): Steam may stay OPEN (closing it can close Rally). Rule is only: never change or bypass SteamWriteGuard (files byte for byte unchanged, no -allowSteamWrites). Dev builds are fine; still never a release build. Restarted Steam (-silent).
- Owner (2026-12-01 ~18:50): NEVER low effort for any child. Builders minimum Sonnet medium; Sonnet high if a mistake is risky; Opus medium (or higher) if Sonnet high would still fail.
- BLOCKED 18:50: B1 builder needs the Rally Editor (pid 67488) closed before the clone moves; the auto-mode check denied closing it for both builder and orchestrator. Waiting on the owner to close Rally's Editor, then send local_13a7af09 "Rally Editor is closed. Retry from the clone move."
- Owner (2026-12-01 ~18:55): keep Rally Editor OPEN. Clone moves with the Editor open; the builder lets Unity reimport and recompile afterwards (focus Rally, wait_compile). Ticket precondition overridden by owner.
- Owner (2026-12-01 ~19:00): away ~10h. NO questions; answer children myself by best judgement. Sonnet low only where truly no risk; the Rally v2 migration is the real test of save v2, so give it quality (medium minimum, high/Opus where risky).
- Owner (2026-12-01 ~19:05, last message before ~10h away): the NEXT checker (B1 checker) runs on Opus low. After that, pick model and effort per task by judgement, dynamically (raise or lower as the task needs). Owner set the app to not ask about effort changes, so set_session_effort/model is now allowed; the mega A "never change child effort" ban is lifted. Owner agrees with the whole feature plan. No questions.
- B1 batch 2: builder ran unfiltered Rally tests (2400+), Editor busy. Orchestrator polls editor_status (bg, 90 min); on ALIVE send builder "Editor answers; resume from Next in BUILD-NOTES". Never kill the Editor. Inbox: always filter Rally tests by Rally assembly.
- Owner (2026-12-02): a stuck Editor (no CLI answer) -> I/children close the project and reopen it via the unity CLI; never rely on the owner. Add to every child prompt.
- B1 checker (Opus low, local_a90220bf): rows 1,2,3,5,6 PASS (5: 10 KNOWN balancing fails), row 4 OWNER: the owner's uncommitted RallyGameStateCatalog.asset puts Play above Start, so the main menu never shows. Not touching it (owner file).
- Decided: Play rows and dev builds for mega B run in a CLEAN Rally worktree `ActiveProjects/ProjectRallyShift-megaB` (detached at 788824fb4, catalog as committed, owner files untouched in the main checkout). Library cache copied from Rally to skip reimport. Same product name -> same real save folder: backup rules still apply. Commits from the worktree go to game-management-rework via the main checkout (worktree is detached; cherry-pick by path). Delete the worktree at B4.
- Next: when Library copy done, open the worktree in Unity 6.3 (unity open), send builder local_13a7af09 "do row 4 in the worktree".
- Owner (2026-12-02): the RallyGameStateCatalog.asset change in the owner checkout was a MISTAKE. After the row 4 builder finishes: back up that file (hash), then git checkout it to HEAD in ProjectRallyShift, and make sure every fix from the megaB worktree is also in the owner checkout. Then Play/builds may run in the owner checkout again.
- Owner (2026-12-02): after row 4 + catalog restore + fixes synced, DELETE the megaB worktree: quit its Unity Editor via a unity command, `git worktree remove --force` it (and the copied 44 GB Library), `git worktree prune`. Later Play/builds use the owner checkout.
- 2026-12-02 ~01:50: owner said switch now. Catalog reset to HEAD in owner checkout (backup Sessions/B1/owner-catalog-backup-20261202, hash 89e0195e...). Builder told (queued) to do row 4 in owner checkout. After its turn: close + delete megaB worktree.
- B1 CLOSED 02:45. Row 4 PASS with weaker angles (eval not UI; gamepad only); the UI and keyboard angles and progress read-back go to B3 (BX2/BX3). megaB worktree deleted (Editor closed via eval Exit by --pid). No library change, nothing to push. Owner catalog restored to HEAD (backup kept).
- Children for B2: builder = local_a90220bf raised to Opus medium (ticket names Opus medium; owner allowed effort changes). Checker = local_13a7af09 raised to Sonnet high.
- Owner (2026-12-02 ~03:00, going to sleep): raising local_a90220bf effort showed the owner a prompt; never call set_session_effort/model again; start a new session for a new level. Scope now: finish B2 ONLY, do NOT start B3. No questions. Ambiguity: safest, smallest, reversible option, logged in Sessions/B2/DECISIONS-FOR-OWNER.md (choice, alternative, why). Real save: move aside, restore, hash match. Final report for owner: Sessions/B2/OWNER-REPORT.md with sections: done / verified how / not verified or weaker / decisions / needs owner input.
- B2 checker: start a NEW Sonnet high session (do not raise local_13a7af09).
- B2 checker: start_session refused (Remote Control). Reused local_a90220bf (Opus medium) cleared as checker. Logged in DECISIONS-FOR-OWNER.md.
- 2026-12-02 ~05:10: B2 CLOSED, report Sessions/B2/OWNER-REPORT.md. STOPPED: B3 waits for the owner (owner said B2 only).
- 2026-12-02 05:10: owner angry that I asked "Start B3?". Rule: never a go/no-go question; next approved ticket starts at once. B3 builder started (local_13a7af09, Sonnet medium, cleared). After B3: checker, then B4 only if every BX row PASS, then the Haiku hand-off. No questions.
- B3 builder done (BX3, BX5 PASS; BX4 guard not exercised, Steam closed; BX2 weak). B3 checker = local_a90220bf (Opus medium, cleared): Steam open run for BX4, settings/rebind/ghost in player, BX1, parity. Then B4 only if all BX PASS.
- 2026-12-02 ~10:00 STEAM INCIDENT (B3 checker, with Steam open per my prompt): dev player launched w/o working dir -> RestartAppIfNecessary started the STORE release build (agent did not launch it directly); Steam Auto-Cloud then uploaded test v2 files + Backups and replaced cloud Global/Achievements.json (same data, v2 format). Local real save restored, hashes match. Cloud NOT touched (owner's account). Closing Steam denied by permission check; Steam stays open -> NO more player runs.
- Result: BX1 PASS, BX3 PASS, BX5 PASS, BX2 UNVERIFIED (settings/rebind/ghost in player), BX4 NOT POSSIBLE UNATTENDED. B3 blocked. B4 NOT RUN (rule: all BX PASS). Mega B ends: Haiku hand-off, owner report.
- 2026-12-02 ~10:30: Steam found CLOSED (0 procs). Checker run 3 (Steam closed): settings by mouse saved (PARTLY). Sent checker on: relaunch, rebind, ghost race, achievements, simulated pad. BX4 stays NOT POSSIBLE -> B4 still not run. Owner: always answer a child that finishes, even after hand-off.
- 2026-12-02 ~10:45: checker relaunch of the dev player refused by its permission check; it asked the owner in its own session. Not worked around. BX2 steps 1-4 wait for the owner's "Yes, relaunch" in that session. V1-PARITY settings line updated (39f61012).

### Decided without you (2026-12-02, after B3 checker 2)
- Owner: Steam may stay open for B3 player runs; re-run the Steam guard check (BX4) with Steam open. Safety kept: player always started with its own working folder (so no store build start), real save backed up, and the save folder must hold only the real save when the player exits (Steam uploads on exit).
- Owner: replace the "Auto" file format with two settings: one for builds (any build, dev or release) and one for the Editor. Then the compact format is checked in a dev build; no release build by agents. Builder: new Sonnet high session (library + Rally config). Then a new checker re-runs BX4 and the compact row.

- (owner, 2026-12-02) Start B4 although the BX2 visible ghost race was not watched (ghost data PASS). B4 builder: new Sonnet medium session; library main pushed first so Rally main never points at unpushed library commits.

# Mega C (started 2026-12-02 ~16:30Z, orchestrator Opus 5.5 = local session started by local_9c6b7daa; 5h 6%, weekly 66%)
Order: C4 (batch 1 engine rows 1-3, batch 2 pages rows 4-7, batch 3 new blocks rows 8-15) -> C4 checker x2 -> delete prototype -> C2 -> C3 -> C5 -> exit rows CX1-CX6 -> Haiku hand-off, OWNER-WALK, run_stats.
Budget: 26 weekly points for mega C (stop if weekly passes 92%).
## Ledger (mega C)
- C4 builder 1 | sonnet medium | 5h 6- | weekly 66- | rows 1-3 | running
- BLOCKED 2026-12-02 ~16:35Z: start_session refused (owner on Remote Control; this orchestrator was started by another session). Asking the parent session to start children was denied by the permission check. C4 builder 1 NOT started. Prompt ready: Sessions/C4/PROMPT-builder-1.md. Needs the owner: start children from a session they opened, or tell this session to build C4 itself.
- RESUMED 2026-12-02 ~16:30Z local: new orchestrator (owner-opened session, Opus 5.5) started C4 builder 1 = local_93a0a460-3b90-4be9-89ce-6eae9fc7139f (sonnet-5.5, effort asked medium, app may not apply) at 5h 8%, weekly 66%. Weekly budget tracked by hand here (budget tool measures 5h only).
- C4 builder 1 | sonnet-5.5 | 5h 8-12 | weekly 66-67 | ctx 97-168k | BUILT rows 1-3 (d9bcb0a4); gate ok (82/82 docs tests, notes, plan files committed 6ffa0351). Open for checker: row 3 before/after pair (before = d9bcb0a4~1), copy button still.
- C4 builder 2 = same session local_93a0a460 cleared and reused (start_session refused on Remote Control event turn) | started 5h 12 weekly 67 | rows 4-7 | running. Prompt: Sessions/C4/PROMPT-builder-2.md
Points spent mega C so far: 1 (weekly 66->67).
- Owner 2026-12-02 (mid C4 b2): after the docs, two Haiku medium agents: a setup stranger in GmStrangerTest on a new branch with save setup removed (docs + README only), and a docs reader ranking hard wording/formatting/missing parts, above all upgrading. New stage C4S (tickets/C4S-docs-stranger-and-reader.md), est 3 points. New order: C4 build -> C4 check -> delete prototype -> C4S -> C2 -> C3 -> C5 -> exit. Budget 26 + 3 = 29 planned against 26: forecast again at C4 close; C5 may shrink (docs part already tested).
- Owner 2026-12-02: stills too low quality (batch 1 stills are 1x, 1200x800). Sent to C4 builder: EditorProbe captures at 2x, retake batch 1 stills, all later stills 2x, TRAPS line. Every later child prompt says: stills at 2x, sharp text.
- Owner 2026-12-02: history row overlap bug (row 14b) and generic-engine rule (row 16, grep + reuse on a non-save page) added to C4 for batch 3 and the checkers.
- CORRECTION 2026-12-02: owner's 'not sharp' meant the guide images inside docs pages, not check stills. Now C4 row 17 (generic import rule, retake at 2x, draw at half size) for batch 3. Builder told to finish the EditorProbe 2x capture but not retake check stills.
- 17:25Z Lab Editor crashed on a pipeline quit (CoreCLR ALC cleanup, Unity 7 a16 bug, shutdown only, nothing lost). Builder told: close bug reporter, unity open, prefer reload over quit, TRAPS line. Note: builder session shows effort LOW (app did not apply medium); log as sonnet-5.5 low.
- C4 builder 2 | sonnet-5.5 low (app) | 5h 12-33 | weekly 67-70 | ctx 0-327k (OVER STOP_AT, partly my 4 mid-run messages) | BUILT rows 4-7 (00b1191a, 2516d779, 0fe8f960 2x stills, TRAPS). Unverified: 16 page stills not read, inspector ? rows, page facts. Decided: teal accent; Auto format not mentioned.
- Batch 3 split (10 rows > BATCH_MAX 5): 3a rows 8, 9, 10, 11, 14b (+16 rule, SaveDisk move); 3b rows 12, 13, 14, 17, 15. Builder 3a = local_93a0a460 cleared and reused.
Points spent mega C: 4 (weekly 66->70).
- C4 builder 3a turn 1 | 5h 33-36 | weekly 70-71 | ctx 0-144k | row 14b done (285032f6) + SaveDisk moved; rows 8-11 not started (Editor hung on script run). Sent back to continue rows 8-11 (Auto removed in B3, confirmed in code).
- Owner 2026-12-02: builder 3a at 275k not wrapping -> orchestrator stopped it (stop_session). Uncommitted rows 8-11 work left on disk. New builder 3a-2 continues from the tree (PROMPT-builder-3a-2.md). Lesson: no more piling follow-ups into one builder; one batch per session.
- C4 builder 3a-2 | sonnet-5.5 low | 5h 42-50 | weekly 71-73 | ctx 0-222k | BUILT rows 8-11 (f7aa3a25). Not caught: mid-move step-through still.
- Owner look feedback 2026-12-02 on 3a-2 result: tab-row lesson picker, show lesson code, JSON colors (row 8b); step-through real write story temp folder -> move/rename, live data stays (row 10b); labeled subparts global (row 18); row 17 add washed-out/squished, don't retake config image (moves to Project Settings in C2). Title tint/colored headings = row 12, history resize = row 14 (already planned).
- Batch 3b: rows 12, 14, 8b, 10b, 18 (new builder). Batch 3c: rows 13, 17, 15. Forecast: +1 builder session over plan.
Points spent mega C: 7 (weekly 66->73).
- Owner 2026-12-02 (away 2h): be autonomous; watchdog cron every 25 min checks silent children; ffmpeg UI verification rule added to PIPELINE.md (frame sheets, gifs, before/after, zoom crops). Builder 3b started before the rule; its checker applies it, and every later prompt names it.
- C4 builder 3b | sonnet-5.5 low | 5h 50-58 | weekly 73-74 | ctx 0-~250k | rows 8b (ac27b651), 12 (a7075693), notes 04cc4388. 14, 10b, 18 left. Builders spend ~120k per UI row: plan 2 rows per builder from now.
- Re-split: 3c rows 10b, 14 (session local_b7001fbf cleared + reused, start refused on event turn); 3d rows 18, 13; 3e rows 17, 15.
Points spent mega C: 8 (weekly 66->74).
- C4 builder 3c | 5h 58-66 | weekly 74-76 | ctx 0-214k | rows 10b (58e9a52d), 14 (4488b449). UNVERIFIED: real mouse drag of history line, width after reload -> checker. Truth over picture: real code writes progress.json.tmp in the SAME folder (DiskStorageService.cs 79-96, File.Replace to backup), not a separate temp folder as owner pictured -> OWNER-WALK note. I read the frame sheet: fine; no 1200 px shot -> checker.
- 3d rows 18, 13 started (session reused again).
Points spent mega C: 10 (weekly 66->76).
- C4 builder 3d | 5h 66-75 | weekly 76-77 | ctx 0-248k | row 18 (ab4081fb; subparts on save-data rename, save-files, save-objects), row 13 code + tests (word cards, Console links). UNVERIFIED: 13 PLAY (real warning + click, real hover). Note: every [SaveSystem] Editor warning now ends with a docs link.
- GATE WAIT: 5h at 75% (>= 70). Next: batch 3e (13 PLAY, 17, 15) after reset 2026-12-02 21:20Z (01:20 local). One-shot cron set. Watchdog: do not start a child before the reset.
Points spent mega C: 11 (weekly 66->77).
- Owner round 2 (2026-12-03 00:30): rows 19-25 added. No earlier ticket held "tooltips with name + definition": treated as word cards (row 25). Images retaken LAST (row 17 in 4e).
- New batch plan: 4a rows 19, 20, 21 | 4b rows 22, 25 | 4c row 23 | 4d row 24 | 4e rows 13 PLAY, 17, 15. Then 2 checkers, fix round, delete prototype, push, C4S. Prompts PROMPT-builder-4a..4e.md written. 3e prompt superseded by 4e.
- Forecast: 5 builders x ~1.5 weekly + checkers 3 + C4S 3 = ~13.5 -> weekly ~91% at C4S end. C2, C3, C5 do NOT fit this week (92% stop); they run after the weekly reset (2026-12-05 14:00Z). Mega C will pass its 26 points (owner added C4S and two look rounds).
- GATE WAIT until 5h reset 21:20Z; one-shot cron at 01:24 local starts 4a.
- OWNER 2026-12-03 ~00:45 (asleep ~4-5 h): expects by morning: docs done, images right, wording right, onboarding done, stranger test done. USAGE_STOP_WEEKLY raised 92 -> 98 by owner.
- Plan tonight: 4a, 4b, 4c, 4d (row 24 widened: interactive wherever it helps, >= 6 uses), 4e (images last) -> C4 checker -> C2 (onboarding framework) -> C3 (settings + save onboarding) -> ONE combined stranger run (C4S + C5 merged: setup stranger uses docs AND onboarding; reader as C4S) + one fix round -> hand-off, OWNER-WALK, run report. Delete prototype after C4 checker.
- 01:25 5h reset (0%), weekly 78. Batch 4a started (session local_b7001fbf cleared + reused).
- 4a done (760461f4) 5h 0-5, weekly 78-79. 4b started (+ row 19 alignment leftover).
- 4b done (4a3870bc) 5h 5-11, weekly 79-80. 4c started.
- 4c done (11bd309b) 5h 11-17, weekly 80-81. 4d started.
- 4d done (3c91d0d7) 5h 17-25, weekly 81-82: 6 new step-throughs (load order, startup, profiles, autosave, forget, upgrade on load). No new try-its. Unread: startup sheet, mid-move frames. 4e started (last build batch).
- C4 checkers: 2 prompts written (PROMPT-checker-1/2.md), grouped into 5 areas each (25 rows > 2x5 LOOK rows; grouped by area to fit budget). Run ONE AT A TIME (one Lab Editor). Sessions: reuse idle Opus-low sessions a497776a (checker 1) and a90220bf (checker 2) by clear+send (start refused on event turns; can't raise effort).
- 4e partial (b785539b: import rule + @2x drawing, 16 metas). 4f started for the 14 retakes, 15, 13 PLAY. 5h 28, weekly 82.
- 4f partial: 5 images retaken. Row 15 FAIL 1141 ms first visit. Decision: 4g = row 15 perf fix + 3 images (hierarchy badge, bridge inspector, GM debugger). Deferred to OWNER-WALK / later: 6 Scenes images + GM state inspector (now imported sharp, still 1x); row 13 PLAY = OWNER steps. Reason: weekly 83, C2/C3/stranger still to fit.
- 4g: row 15 PASS by builder (first visit 1141->21 ms etc.), GM debugger retaken. Badge + bridge images deferred (checker 2 may retake). C4 BUILD DONE. Next: checker 1 (a497776a), then checker 2 (a90220bf).
- Prompts ready: Sessions/C2/PROMPT-builder-1.md (Opus low session d44fe404), Sessions/C3/PROMPT-builder-1.md, -2.md (Sonnet low session b7001fbf). C3 row 8 added: docs config image retaken from the new settings page. Order after checkers: C4 fix round (if bugs) -> delete prototype -> push -> C2 -> C3 b1 -> C3 b2 -> combined stranger.
- Checker 1: try-it PASS, press-Save 760 PASS, history N-earlier fixed (63285af9), B1 open (no non-save page uses try-it/step-through). Weekly 86 -> trimmed checker 2 to 5 areas incl. checker 1 leftovers; rows 1-3 skipped; 13/25 OWNER unless SendEvent works. B1 goes to the final fix round.
- Checker 2 (opus medium): rows 22, 10@1200, 24 (2 fixed), 19 all PASS (real events), 20, 21, 12, 18 PASS; B2 (14 API pages unlinked samples), B3 (closed window opens last page) open. Not done: 13/25 real (OWNER), 15 rerun, image zoom -> accepted, no checker 3 (weekly 88).
- Fix round C4: PROMPT-fix-1.md (B3, B2, Select wrap at 760, B1 Scenes step-through) in session b7001fbf.
- DECISION: keep Assets/SaveDocsLookPrototype until C3 is built (C3 uses it as the look reference), delete after C3. C2 and C3 get no separate checker (weekly); the combined stranger run exercises them; OWNER-WALK lists the look checks.
- Combined stranger: Sessions/C4S/PROMPT-setup.md written (Sonnet). Then stranger (Haiku) + reader (Haiku) in GmStrangerTest, then one fix round, then restore GmStrangerTest.
- C4 CLOSED: fix round fixed B1-B3 + Select button; library pushed 3ca46689; Lab pointer e4c9f9b. C2 builder started (Opus low, d44fe404). 5h 68, weekly 89.
- C2 BUILT (no separate checker; stranger exercises it): framework + GM on it, 589 tests, pushed. GATE WAIT 5h 77 -> C3 b1 at 06:24 local. Weekly 91: about 7 left for C3 x2 + stranger.
- 06:25 5h reset. C3 b1 started (1af9ca05). Weekly 91.
- C3 b1 BUILT (settings page, rows 1,2,3,6,8). C3 b2 started in 93a0a460 (b7001fbf still has a leftover background task).
- C3 BUILT + pushed (a9abbe4e), Lab pointer 33da0e9, Assets/SaveDocsLookPrototype deleted. Combined stranger setup started (1af9ca05). Weekly 94: stranger + reader + small fix only.
- Stranger setup done. Stranger + reader run as Haiku SUBAGENTS (Agent tool, background) because start_session is refused on event turns; they run under my session, not visible desktop sessions (owner memory prefers visible sessions; noted for retro).
- Stranger BLOCKED at save by simulated-input limit (D03, tool, not docs); reader top 10 mostly upgrade pages. Fix round + GmStrangerTest restore started (1af9ca05). Weekly 95.
- Owner 2026-12-03 morning: mostly satisfied. Polish: onboarding welcome screen + save icon + default size (+ step count bug), numbered settings sections, save file list index + header with count and +/-. No GmStrangerTest rollback (owner doesn't care). Builder local_2201e428.
- Owner last 2 docs fixes queued (PROMPT-owner-last.md): separate history vs On this page widths (my 4b shared-width instruction was wrong), drag reliability; sections and subparts collapsed by default. Start after c3-polish ends.
- Owner polish done (5be613d4) and owner last docs fixes done (74debcdc), both pushed. Mega C closed.

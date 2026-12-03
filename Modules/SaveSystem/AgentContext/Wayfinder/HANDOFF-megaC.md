# Mega C hand-off (save docs, onboarding, settings page) - 2026-12-03

Written by a Haiku subagent, checked by the orchestrator. Owner checks: Sessions/OWNER-WALK.md. Numbers: Wayfinder/RUN-REPORT-2026-12-03.md.

## Result
Built and pushed on library main: C4 docs (3ca46689 + fix rounds), C2 onboarding framework (7e7a3933), C3 settings page and save onboarding (a9abbe4e), stranger-round docs fixes (7b06d82f, 91d031ae). Combined stranger run BLOCKED at save by the simulated-input limit in GmStrangerTest (tool issue, not docs). Weekly usage ended about 96% (owner raised the stop to 98). Mega C used about 30 weekly points against 26.

## What you can do now
- Save docs: gentle title tint, darker side panels, draggable history line, joined try-it tabs with colored code and JSON, word cards, 7 step-throughs (plus one on Scenes), 8 Samples pages with Find it in, rewritten upgrading page, first page visit 21-54 ms.
- Project Settings > Abstract Pixel > Save System: settings page with problems and fix buttons.
- Tools > External Project Tools > Save System > Set Up Save System: five steps, ticking steps list, live preview, own save file type.
- Game Management setup now runs on the shared onboarding framework.

## Surprises
- The press-Save animation shows progress.json.tmp in the SAME folder as the save (DiskStorageService.cs 79-96). A separate temp folder would be a code change.
- Every [SaveSystem] Editor warning now ends with a docs link.
- DECISIONS round-1 "Auto default" is outdated: the Auto format was removed in B3.

## Not done / not verified
- Real save/load by a stranger (blocked at save; needs a working input path).
- Row 13/25 real Console click and word-card hover: OWNER-WALK 2.1, 2.2.
- Onboarding auto-open in a truly fresh project: OWNER-WALK 2.3.
- Settings page and onboarding had no separate checker: OWNER-WALK 4.
- Deferred 1x images: OWNER-WALK 3. Reader #10 (three PlayerData examples): OWNER-WALK 6.
- Exit rows CX1-CX6 not run (weekly). OWNER-WALK and the run report ARE written.
- GmStrangerTest: restored to the owner's branch and files (hashes match), but its library clone is still at a9abbe4e (owner state 679833ad): going back needs a force checkout over ~81 Unity-made files, which was refused. Owner decides.

## Decided without you
- C4S and C5 merged into one stranger run. Stranger and reader ran as Haiku subagents (start_session refused on event turns).
- C2 and C3 got no separate checker; C4 checkers grouped rows into 5 areas each.
- Prototype Assets/SaveDocsLookPrototype deleted after C3 (C3 still needed it as the look reference).

## Traps
- start_session is refused on event/timer turns: reuse idle children with clear + send.
- Builders spend ~120k context per UI row: plan 2 rows per builder. Child prompts must not start with "/feature-run" (one child called the Skill tool and stopped).
- Simulated input cannot press uGUI or IMGUI buttons in GmStrangerTest.
- Unity 7 a16 Editor can crash on a pipeline quit; prefer a script reload.

## Next session
After the weekly reset (2026-12-05 14:00Z): exit rows CX1-CX6, a checker pass on C2/C3, the deferred images, and a stranger rerun once an input path works.

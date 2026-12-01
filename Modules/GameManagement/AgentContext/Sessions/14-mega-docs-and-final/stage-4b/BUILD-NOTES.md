# Build notes: ticket 14 stage 4b (docs round 2, COLD-READ-2)

## Built
Pages changed: guide get-started, requesters, set-up-a-game, concepts, troubleshooting, api/daily-api. No code, no topic id, no Scene docs, no engine change.
Items (A applied, P partly, D declined):
1 A four steps "Add a state the window did not offer" in set-up-a-game; Game Win said to be offered (unticked). 2 A whole class (real lines of sample 01, using line named in text because a hand-written line would fail the source check). 3 A Play always made, in States next to settings, `t:StateSO Play`. 4 A note near the top of get-started, step 3 of what to do after setup. 5 A one table in requesters, default = StateRequesterBase + Fire; get-started links it. 6 A "Who decides what" in concepts, "Win and lose screens" heading in get-started. 7 P asker name in daily-api and requesters, "requester = component" said; debugger column label unchanged (UI). 8 A "Nothing happens and the Console is quiet" in troubleshooting. 9 A cause and fix for the key messages, SkipDelay explained under the message. 10 A no-code first, "one of the two, not both", copied-menu hint. 11 P copies are prefabs, drag into scene, which buttons are removed not listed (not clear in code). 12 P note added in Rank, sections not reordered. 13 A "turned down for now and kept", Game Over then Play example. 14 A Poll marked, short section for Event, Back, Next State. 15 P Menu paths moved to top, window page renamed in text only; heading "Setup paths" stays (topic id). 16 P three hand-written lines inline in prose (code blocks must be real source), Changed for refusals. 17 P "key actions" now "key presses"; Leave label D (UI). 18 P small word table in concepts line; Console wording D (code). 19 A all six small ones except the debugger "stack" page (defined in concepts).

## Picture
Requesters, first section: a `text` flow block (like the rank picture) plus a numbered list, drawn by the engine as numbered circles, one explanation per mark. The engine has no diagram directive for this. 760 px still: stage-4b/still-requesters-760.png, read by me: all lines fit, marks 1 to 4 explained.

## Commits
see git log (14-4b).

## My one check
Full module EditMode 573/573 pass (docs quality, wiring, Scene docs 103 docs tests). Two wording failures fixed on the way (old word "condition"; heading "Setup paths" kept for a topic id). Lint --since: no scripts changed, clean.

## Known gaps
set-up-a-game is 107 lines (was 99; asked about 80). No page split (topic ids). Debugger page not edited.

## Decisions made without you
Declined what needs code, UI labels or topic ids.

## Repo and editor state
Only the six pages and stage-4b files are mine. Other uncommitted paths (Assets/GameManagementUIPrototype deletions) are the owner's.

## Traps found
Docs window shows old text until a page is opened a second time; take stills after reopening.

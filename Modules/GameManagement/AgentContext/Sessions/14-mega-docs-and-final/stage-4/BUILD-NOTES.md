# Build notes: ticket 14 stage 4 (cold-read fixes)

## Built
Items 1 to 8 and the owner request applied; others by reading order. Page files: guide get-started, concepts, requesters, set-up-a-game, troubleshooting, api/daily-api, module GLOSSARY.md.

Item lines (A applied, D declined, P partly):
1 A steps + namespace. 2 A path and scene name. 3 A "Which one for a key?" in requesters. 4 A Settings out of rank list, note added.
5 A pending rule in concepts and troubleshooting. 6 A "What happens to a state" in concepts, glossary entry, link from get-started.
7 A four-word intro on get-started. 8 A asker name in daily-api; requester kept for the component. 9 P key added under the first message (messages stay word for word; test needs them). 10 A folds opened, only "machine stopped" folded.
11 A causes now have a plain sentence. 12 A one line per wizard page. 13 P "what to do after" added, page not split (stays one topic id). 14 A no-code recipe in get-started.
15 P state list = catalog said once; Console messages not changed (code). 16 P Leave for maps explained in place, UI label unchanged. 17 D UI and tests use these words. 18 P described as key actions. 19 P Input card wording, glossary now uses the Input card names. 20 D "Software Effects" is the real UI label. 21 D needs a picture. 22 A top state and covered. 23 to 25 D rename touches topic ids or UI. 26 A fields open. 27 P seconds and reason; SkipDelay not on API pages (left). 28 A. 29 A state machine, step. 30 A. 31 P sentence added, heading is a UI label. 32 D. 33 to 36 D (low priority, budget). 37 D (tests read first line). 38 to 40 D, except glossary developer note removed. 
Owner request: section "Trigger a state from your game rules (win, lose, bonus)" at top of requesters with PollRequester source fence, choice list, higher-state rule, game keeps the rule; pointers from get-started and concepts.

## Commits
see git log (one commit, 14-4).

## My one check
Docs quality tests pass after fixing two wording failures (long sentence, old word "condition").

## Known gaps
Set-up-a-game is about 99 lines (over 80); no test fails. No stills taken, no layout change. No clean game-over example exists in the Samples; the Poll Requester source is used.

## Decisions made without you
Declined items that need code, UI label or topic id changes.

## Repo and editor state
Only the docs pages and GLOSSARY.md changed by me; other uncommitted paths are the owner's or other sessions'.

## Traps found
Scene test run shows 10 SaveSystem sample failures (LibrarySamplesReferenceOnlyTheLibraryTests), not related to docs.

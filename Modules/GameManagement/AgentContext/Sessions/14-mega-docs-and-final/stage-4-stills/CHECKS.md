# CHECKS: docs layout stills (ticket 14, stage 4)

Method: Lab Editor in front, docs window opened with `GameManagementDocs.Open`, one still per page at 480 and 1200 px wide (1000 px high), read by me. A throwaway probe in the scratchpad did open, scroll and grab (screen pixels, not `capture editor_window`). Long pages also got scrolled stills (`-b`, `-c`, `-900` ... in the name). The bottom 40 px of every still shows the Windows taskbar: that is the screen edge, not a docs problem.

Opening a page takes a few seconds (the page changes on the next Editor update), so a still taken right after `Open` can show the previous page. All stills here were taken after a 4 s wait and show the right page.

| Page | Width | Result | Changed |
|---|---|---|---|
| home | 1200 | PASS | |
| home | 480 | PASS for the page. Engine only: the "Next" button text overlaps its box | |
| guide/get-started | 1200 | PASS | |
| guide/get-started | 480 | PASS (also `-b`) | |
| guide/set-up-a-game | 1200 | PASS | |
| guide/set-up-a-game | 480 | PASS (also `-900`, `-1800`, `-2700`). The state inspector image is small, its text is hard to read, but the numbered marks and the Tool Anatomy table below it carry the meaning | |
| guide/requesters | 1200 | FIXED. Two list labels showed literal backticks (`**Derive from \`StateRequesterBase\`:**`) | Removed the backticks inside the bold labels (2 lines). Rechecked: `still-requesters-1200-b.png` |
| guide/requesters | 480 | FIXED. The 4-column table broke words mid-word ("Compon ent", "Requeste r") | Table is now 3 columns (last two merged: "What it asks for, and what the player sees"). Rechecked: `still-requesters-480.png`, `-b`, `-c` |
| guide/concepts | 1200 | PASS | |
| guide/concepts | 480 | PASS (also `-b`) | |
| guide/troubleshooting | 1200 | PASS (foldouts collapsed, headings fine) | |
| guide/troubleshooting | 480 | PASS | |
| api/daily-api | 1200 | PASS (one long test line scrolls inside its code block, scrollbar visible) | |
| api/daily-api | 480 | PASS (code lines scroll sideways, scrollbar visible; the code comes from real sample files, so I left it) | |
| api/StateSO | 1200 | PASS | |
| api/StateSO | 480 | PASS for the page. Engine only: Previous and Next buttons overlap their own text | |

## Engine problems seen (not touched, per the task)

1. Toolbar history text at 480 px: it overlaps the breadcrumb and is unreadable ("Histor 5 earlier Daily API ... Rec"). It is worse than at 760 px, where only the history label overlapped.
2. Previous and Next footer buttons at 480 px: the title text of the neighbouring page is drawn on top of the "Previous" and "Next" labels (seen on home, StateSO, requesters bottom).
3. Not a page issue but worth one look by the owner: `guide/reactors.md` has the same 4-column "What the player sees" table style as requesters did; I did not check it (not in my page list).

## Tests (run once after the last edit)

- `AbstractPixel.GameManagement.Tests` (EditMode, includes the docs quality tests): 573 passed, 0 failed.
- `AbstractPixel.SceneManagement.Documentation.Tests.Editor` (Scene docs): 31 passed, 0 failed.

## Files changed

- `Modules/GameManagement/Editor/Documentation/Pages/guide/requesters.md` (table and two list labels).
- Stills in this folder: 16 required (`still-<page>-<width>.png`) plus the scrolled extras.

# 17d Duplicate Setting rows in the menu

Type: debug      Blocked by: none (runs beside 17)
Models: builder claude-sonnet-5-5, high

## Why (owner, 2026-12-06)
In Rally's development build (Sessions/17d-duplicate-rows/rally-dev-build.webp) every Display row shows twice: the real
row, then a greyed copy under it (Screen Mode Type, Monitor Display Output, Field Of View, Game Brightness, Master
Volume, Frame Rate). Master Volume (an Audio Setting) also shows on the Display tab. The Console also says UIScaleSetting
and FpsCounterSetting are not in the Registry and "Could not bind" their rows. The owner's worry: the same can happen in
the placeholder menus a developer copies (ticket 18), so the cause must be fixed in the library, not only in Rally.

## Must-haves
- Find the root cause: rows saved in the prefab plus rows spawned at runtime, two builders running, a tab panel showing
  another tab's rows, or something else. Write it as numbered steps in BUILD-NOTES.md.
- Each Setting shows exactly once, on its own tab, in the library's base menu, in a copied menu, and in Rally.
- A row whose Setting is not in the Registry: one clear warning per Setting (not repeated per open), and the row hidden.
- An automatic test for "menu builds once: no duplicate rows" if it can run without drawing.
- Stills: Play-mode Game view of the Display tab in the library sample and in GmStrangerTest. Rally is checked by the
  ticket 17 Rally walk (another session owns the Rally Editor).

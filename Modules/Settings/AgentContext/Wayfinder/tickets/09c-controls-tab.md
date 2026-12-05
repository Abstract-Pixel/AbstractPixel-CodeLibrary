# 09c An empty Controls tab, fully set up, ready for a game's rebinding UI

Type: implement      Blocked by: 09
Risk: small (prefab and Create Settings; no saved data)
Models: builder claude-sonnet-5-5, low · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 120000 · checker 120000 · fix reserve 40000
Owner request (2026-12-05): every game will have rebinding controls. Rebinding itself is out of this module's scope
(the library has its own InputRebinding module), but the Settings menu must already have a Controls tab with its
panel and everything wired, left empty, so the owner can drop the rebinding UI in later.

## Must-have rows
1. The library Settings menu prefab has a Controls tab button after Gameplay, with its own panel inside the same
   scroll view setup as the other tabs (ScrollRect, Scrollbar, content with layout group), shown and hidden by the
   same tab code as Display, Graphics, Audio and Gameplay. LOOK + PLAY.
2. The panel has a clearly named empty content object (e.g. "Controls Content - put your rebinding UI here") and a
   short placeholder line the game can delete. No Settings Rows, no InputRebinding references (Settings must not
   depend on that module). TEST (no asmdef reference) + LOOK.
3. Create Settings and Game Copy include the Controls tab; Fill Rows skips it and leaves it empty without warnings.
   TEST + PLAY.
4. Keyboard and controller: the Controls tab button is reachable and opens its panel like the other tabs; with an
   empty panel, selection stays on the tab button (no lost selection). Back from it works. PLAY with real input.
   (The general tab keyboard bug B5 belongs to ticket 17; do not fix it here, only do not make it worse.)
5. Fits 1280x800 and 1920x1080 under the game's Canvas, as ticket 09's menu does. LOOK.
6. README and the Create Settings last page say in one line where to put rebinding UI. LOOK.
7. Clip: low-res, the menu switching to the Controls tab and back, finished UI only.

# A3 check report (checker, Sonnet high, 2026-12-01)

## Passes
Rows 1, 2, 3, 5, 6 PASS (TEST). Row 4 PASS (console empty after opening 9 samples and the config). Row 7 OWNER. Row 8 FAIL (public names, see below). Details and evidence: CHECKS.md.

## Row 8, the novice read (README and public API only, read first)
Quick start: 8 lines of game code (`[Save] int coins;` and `SaveActions.SaveAll()`), daily calls only. Every step it names is real (menu path, Startup Policy, auto-added Savable Bridge).

Confusing or missing, in the order I found it:
1. FIXED (README): no daily way to do Continue, New Game or delete a save. Added one bullet naming `SaveActions.GameProfiles` (`LastOpened?.Open()`, `CreateNew().Open()`, `Current.Delete()`).
2. FIXED (summary): `SaveEventBus.OnSaveFailed` quoted a reason text ("Saved failed") that the code never sends. Now it quotes the real text.
3. FIXED (summaries, were missing): `SaveStartupPolicy` (enum), `SaveDestroyed.DestroyAndForget`, `DataVersionAttribute.Version` and its constructor.
4. FIXED (wording): `SavedScriptExtensions` summary was hard to read.
5. BUG-1: two things named `GameProfile`; "slot" and "game profile" both used.
6. BUG-2: `SaveFileReference` has a public string constructor next to `To<TFile>()`.
7. BUG-3: the default Startup Policy is Manual, so the Quick start's one config step is easy to skip.
8. Left alone, small: `ISavable<TData>` has no example in its summary and its parameter is named `_loadedData`; `SaveFileFormat` values are explained by `//` comments, not summaries; `FileExtension` has a gap (`txt = 3`). Not bugs for a novice.
9. Note: `SaveStorage` has 5 methods, not the ticket's 4. The builder added `EditSavedObject` because row 3 needs a public call. Fine, but the ticket text and the test (`SaveStorage_HasOneCallPerJob`) now say 5.

Internal types have public members with no summaries (about 150 lines); they are `internal`, so not part of the public API.

## Found and fixed by me (docs only, no behaviour)
README.md (Continue/New Game/delete bullet), `SaveEventBus.cs` (OnSaveFailed text), `SaveStartupPolicy.cs`, `SaveDestroyed.cs`, `DataVersionAttribute.cs`, `SavedScriptExtensions.cs` (summaries). Compile clean and lint 0 after the edits.

## Surprises
- `SaveAll` stays silent (no "Saved") when nothing changed; `Save<TFile>()` still fires. This is the ticket's rule, but a Save All button with a "Saved" label shows nothing on a second press with no changes. (Builder listed it too.)
- The Samples assembly now references `AbstractPixel.Core` (builder noted, needed for `SaveStorage`'s optional scene argument).
- Lab config asset still carries old `EncryptFile: 0` lines; Unity ignores them. Not touched (Lab file).

## Still open
BUG-1, BUG-2, BUG-3 (public API or default, owner decides), BUG-4 (stray test objects in samples 03 and 08, follow-up), BUG-5 (warnings left, reasons in BUG-LIST.md).

## OWNER steps (row 7)
1. Open `Samples/02 Buttons With No Code/Buttons With No Code.unity`, press Play.
2. Press the crate/lamp/coin buttons to change something, then press **Save All** with the mouse. The Saved label should show.
3. Stop and press Play again: the state should be back.

VERDICT: FAIL (row 8 only: public names BUG-1 and BUG-2 and the default BUG-3 need an owner decision; every other row PASS or OWNER)

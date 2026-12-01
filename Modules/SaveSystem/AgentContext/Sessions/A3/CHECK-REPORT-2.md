# A3 re-check (rows 4 and 8, fix commit 3d902993)

Not repeated (orchestrator): lint 0, EditMode 452/452, PlayMode + sample tests 47/47.

## BUG-1 CLOSED
Public names read plainly: `GameProfile` (the handle), `SaveFiles.GameProfileData` (the file marker), `ProfileNumber`,
`GameProfileList.Get(profileNumber)`, `MonoSaveActions.OpenGameProfile(int profileNumber)`. No public "slot" name left.
## BUG-2 CLOSED
`SaveFileReference` has only `To<TFile>()` public; the string constructor is internal.
## BUG-3 CLOSED
New config default is `AutoSetUp` (SaveSystemConfigSO.cs:25). The error text names "Startup Policy" / "Auto Set Up" and the menu
path "Tools > External Project Tools > Save System > Create Config" (NoGameProfileOpenError.cs). Covered by the 5 tests in
`SaveWithoutGameProfileTests`. NOT seen live in the Console by me (needs a Play run on a Manual config); the test covers the text.
## BUG-4 CLOSED
Samples 03 and 08 opened in the Lab: hierarchies hold only real objects, no missing scripts, grep finds 0 test-script
references in both scene files, Console 0 errors / 0 warnings / 0 logs. No scene churn (isDirty false, git shows no sample change).

## Row 4: old asset text
`Assets/Resources/SaveSystemConfig.asset` still has `ClassFullName: ...SaveFiles+GameProfile`. The Lab loaded it with an
empty Console. `OldNamesStillLoadTests` (3 tests, in the passed 452) covers the old-name mapping.

## Row 8: novice read
README Quick start is 12 lines, 1 daily call (`SaveAll`), no game profile knowledge needed. Public names are plain.

## Findings (small, none block)
1. Leftover "slot" words in user-visible or doc text: Tooltip in `SaveSystemConfigSO.cs:21` ("followed by its slot number") shows in the Inspector; summaries in `SaveProfileManager.cs:44,45,106`, `LowestFreeNumber.cs:5`. Glossary says avoid "save slot". Suggest "game profile number".
2. `GameProfileManifest.SlotNumber` / local `slotNumber` stay (internal, saved JSON key; chosen on purpose, saved data).
3. Bare-name check: no bare `Number`/`Id` in new names.
4. Warnings: BUG-5 stays a follow-up (listed by the builder with reasons).

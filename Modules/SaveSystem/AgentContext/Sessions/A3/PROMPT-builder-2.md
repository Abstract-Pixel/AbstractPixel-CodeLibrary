You are the builder (batch 2 of 2: rows 5, 6 and 7) for ticket A3 (mega A, stage A3). Model: Sonnet medium.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A3-api-trim.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`).
Read nothing else until the ticket says so. Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A3/`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Continues: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A3/BUILD-NOTES.md` (batch 1, commit 6a488d3: the API trim is done; do not change public API names or the README Quick start).

## Your scope
- FIRST, the failed gate from batch 1: three EditMode tests fail since 6a488d3 and passed at 03c7cda (the A2 close): `HierarchyBadgeRowsTests.ASetUpGameObject_ShowsASetUpBadgeOnItsRow`, `ARowOnScreen_GetsItsBadgeWhenASavedScriptIsAdded`, `AParentRowOnScreen_GetsADotWhenASavedChildMovesUnderIt_AndLosesItWhenTheChildIsDeleted` ("Chest has no row in the Hierarchy window"). They fail when run alone too. Find out whether batch 1's change caused it (read the diff `03c7cda..6a488d3` for anything the Hierarchy badge code or its test setup uses) or whether it is the Editor's window state (the Hierarchy window not open or not showing rows). Fix the cause; never weaken the tests. Write the answer in your notes.
- Row 5: write `Sessions/A3/MESSAGES.md` (every save warning and error string, old and new, one line each), make each follow the error pattern (what went wrong, which object or file, how to fix it), and add the test for messages built by `SaveLog`.
- Row 6: `bash LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Tools/lint_gm.sh --module SaveSystem --all` returns 0. At the start of batch 2 it reports:
  - one-line control statements in `Runtime/SavedObjects/SavableBridge.cs` (about 10 lines),
  - `Tests/EditMode/Core/SaveSystemTests.cs` at 417 lines (limit 400),
  - folders over 8 scripts: `Editor/Config` (9), `Runtime/Core` (18), `Runtime/PublicAPI` (17), `Tests/EditMode/Core` (19),
  - a warning: two types in `Runtime/PublicAPI/ISavable.cs`,
  - plus any `var` the `--all` run finds.
  Split folders by responsibility with `git mv` (move each `.meta` with its file, so GUIDs stay). Keep the public API names exactly as batch 1 left them. A namespace does not change when a file moves.
- Row 7: the "Buttons With No Code" sample's Save All button still works (no agent tool presses IMGUI buttons: drive it by code, say so, and mark the button press OWNER).
Nothing else is in scope.

## Standing notes
- Owner, 2026-12-01: Unity dialogs (for example "Scene(s) Have Been Modified") block every `unity command`. Follow PIPELINE.md "Unity pop-ups" whenever a command hangs, and after tests or scene changes. After any test or Play run, revert churn in `Samples/01 Save A Field/Save A Field.unity` with git checkout.
- Never weaken or delete a test to make it pass.

Forget anything from earlier conversations in this session: this is a new task.

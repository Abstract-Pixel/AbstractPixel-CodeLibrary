# 08a handoff: Settings Page setup card and Settings list

## Result
Ticket 08a is done and closed on the map (checker B VERDICT PASS, commit 7cbe0abe). The Settings Page is in
Project Settings at Abstract Pixel > Settings: setup card, search, tabs, rows with tick box and drag order, and
greyed cards 3 to 5. One owner item is open: a real-mouse walk (see below).

## What you can do now
See OWNER-SUMMARY.md, section "What you can do now".

## Surprises
- Saving Rally's Registry from the page also drops old fields that tickets 02 and 05 removed from the code
  (`IsActive`, `isDefaultValuesPreGenerated`, post-exposure fields): 67 lines. No live data lost.
- The All tab's numbers restart at 1 for each Category. Matches "place in its Category"; can look broken.
- Card 1 shows a second green line when a Registry exists and which one is used (also when one is preloaded).
- Cards 4 and 5 show "Comes in a later ticket" only on hover; card 3 shows it as text.
- The page loads game management's `GameManagementSettingsPage.uss` by file path. This breaks the ticket's rule
  "Settings never references game management's assembly" (it is a path, not an assembly reference). Works; fix later.

## Verification
- Verdict: PASS (checker B). Verified code commit: 0295d36c (the code after it changed only the close notes).
  Earlier code: fe5532c0, 69aeb1d4.
- Counts: PASS 10 (rows 1-9 and the 6.7 compile), UNVERIFIED 0, NEEDS BUILD 0, OWNER 1 (row 6b).
- Tests: EditMode 88/88 (checker A), 89/89 after checker B's fixes. PlayMode 6/6 (checker A). PlayMode was not rerun
  after checker B; the command returned no output twice (CHECK-REPORT, checker B).
- Compile: Lab (Unity 7) fresh; Rally (6.3) fresh at bc68c0f2; GmStrangerTest (6.7) clean at fe5532c0. Not recorded
  at 6.7 for 0295d36c (it changed one call inside a method, no new API).
- Lint: 21 files, 0 errors, 0 warnings.
- Bugs B1 to B7 found and fixed (BUG-LIST.md). No open bug.

## What changed
- Code: `Modules/Settings/Editor/SettingsPage/` (page provider, setup card and status lines, list with search, tabs,
  rows, drag order, later cards, `.uss`), `SettingsSearch.cs`, `SetupStatus` and registry lookup split into
  `FindPreloaded` and `RegistryPathsInAssets`, `SettingsListCard` has `[NoAutoStaticsCleanup]` (6.7 guard).
- Commits in the library, in order: 4988431b, 210a94be, 279c6357, bc68c0f2, cda59c86 (checker A), fe5532c0, 69aeb1d4,
  0295d36c, 7cbe0abe (close).
- Developer effect: a Setting's tick box writes `IsEnabled` on the Registry; drag writes the Registry order, which is
  also the menu's Row order. Both use Undo and mark the asset dirty.
- Tests added: SettingsSearchTests, SettingsListOrderTests, SetupStatusTests, MissingSettingNotCounted.

## Repo and editor state
- Library (`LocalPackages/AbstractPixelLibrary`): branch main, HEAD b76ea9b0 (08b prompt, not 08a). Ahead of origin by
  2 commits (5ad0bafd, b76ea9b0, both 08b prompts): this hand-off push sends them too.
  About 560 other modified or untracked entries (mostly `.meta` files from other sessions, and
  `Samples/01 Minimal Game/Scenes/Minimal Game.unity`, `06-upscaler-fps-reset/PROMPT-checker.md`,
  `Wayfinder/RUN-LOG.tsv`). Not 08a. Not committed here.
- Lab (`Abstract_Pixel_Lab`): branch main, HEAD 542b5d3. Modified before 08a: `LabSettingsRegistry.asset`,
  `ProjectSettings.asset`, `QualitySettings.asset`, untracked `Assets/_Recovery/`. Not 08a. Not committed here.
- Rally (`ProjectRallyShift`): branch main, HEAD b6b60aba6. Its library clone is at 0295d36c, not committed in Rally
  (Rally commits only the pointer). Rally's Registry is restored to its committed state (checker B: byte for byte).
  Rally's `MainMenu.unity` and other owner files show as modified from earlier work; not 08a.
- Editor state: a Windows Security (firewall) pop-up for `Builds/SettingsDogfood/rallyshift.exe` was open at the
  end of checker A. Not recorded as answered. The owner may still need to answer it.

## Decided without you
- `SetupStatusLine` in its own file (lint: one type per file). Test names shortened to the lint limit.
- Tab labels: one joined bar kept at 480 px (tooltip added, no wrap, no padding change). Look choice; owner can change.
- `PageParts.LeftButton` kept as named (matches game management's `gm-left-button`).
- Checker B renamed `filledPart` to `tabsAndRows`.
- Checker B fixed B5 to B7 (found while reading and replaying): missing Settings not counted; `:last-child` replaced by
  a class; redraw through the page's own scheduler.

## Not done / not verified
- OWNER, row 6b: tick box and drag handle with the real mouse. Checks used Unity's own mouse and key events, not the
  OS mouse. Reason: the Unity click permission timed out while the owner was away. Carried in this folder
  (OWNER-SUMMARY.md, "Owner item"; CHECK-REPORT.md, "Owner walk"). Steps:
  1. Open Rally in the Unity Editor (no game build). Keep the Editor in front.
  2. Edit > Project Settings > Abstract Pixel > Settings. Click the Display tab.
  3. Drag row 1 by its ≡ handle onto row 2 with the left button. Expect the numbers to swap at once. Ctrl+Z.
  4. Click row 2's tick box once. Expect the row to fade at once. Ctrl+Z.
  5. Optional: hover a greyed button in card 5. Expect "Comes in a later ticket."
- Not looked at: cards 3 to 5 at 480 px (builder notes). Cards were looked at at 760 only.
- Not rerun: PlayMode after checker B's fixes.
- Not a 08a item, not carried: the `GameManagementSettingsPage.uss` move into `Core/Editor/UI/` (checker B follow-up).
  Needs game management's page edited too.
- No UNVERIFIED or NEEDS BUILD rows, so nothing appended to the hardening list. Appended count: 0.

## Traps found
- Rally's first Registry save from any page edit drops the old fields listed above; expect it in Rally's diff.
- With the Editor in the background, `EditorApplication.delayCall` never runs, so the list did not redraw. Fixed by
  the page's own scheduler. Any new UI code should not rely on `delayCall`.
- Rally's Editor commands use `unity command eval_file --timeout 30000 --file`; the Lab uses
  `unity command script eval --file`.
- Editor stills without the screen: `EditorWindow.m_Parent.GrabPixels(renderTexture, rect)` by reflection, with a
  `RenderTextureReadWrite.Linear` target and rows flipped. Works behind a pop-up.
- Do not launch a Rally player with Steam open (Steam Cloud took test saves before).
- Library commits: stage by path only. The library has about 560 unrelated changes.

## Next session
- Next ticket: 08b (The opened Setting, Add Setting and the Preset table), blocked by 08a, now unblocked; open on the
  map. It is part of mega group M4 (Wayfinder/mega/M4-editor.md).
- State: its builder prompt (batch 1 rows 1-5) exists, committed in 5ad0bafd and b76ea9b0. No 08b builder run is
  recorded in what this hand-off read.
- First: the owner's real-mouse walk for 08a (above), if it has not been done. Do not block 08b on it; tell the owner.
- Do not redo: the setup card, the list, search, tabs, drag and tick (08a code). 08b reuses them.
- Half set up: 08b prompt only.

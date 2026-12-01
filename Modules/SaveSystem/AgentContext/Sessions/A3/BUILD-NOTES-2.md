# A3 batch 2 build notes (gate, rows 5, 6, 7)
START-READ: 96k (the fixed system prompt, tools and memory are ~62k of that; over START_MAX before any read).

## Built
- Gate: the 3 Hierarchy badge tests failed because the Lab's Hierarchy window was open but empty (0 rows) after a long Editor session. Not batch 1: the badge code and its tests did not change in 03c7cda..6a488d3. Closing and reopening the window fixed it; the tests pass unchanged. If it comes back: reopen the Hierarchy window.
- Row 5: MESSAGES.md (56 messages, 12 reworded). `SaveLogMessageTests` reads every `SaveLog.Error/Warning` call and checks: starts with [SaveSystem], names the object or file, says what to do. Context objects added to 3 more messages.
- Row 6: `lint_gm.sh --module SaveSystem --all` = 0 errors, 0 warnings. Fixed: ~24 one-line `if`s, 20 `var`, 9 multi-type files (one file per type), 442-line SavedObjectCard (partial file for the data foldout), SaveSystemTests (now a shared fixture + 2 test classes), 9 folders over 8 scripts (git mv with .meta; docs file paths updated).
- Row 7: removed 2 stray test-made objects (Lamp, Chest with a missing script) from `02 Buttons With No Code.unity`.

## Commits
See repo state below (one library commit, A3: ...).

## Checked
- Row 5 TEST: `SaveLogMessageTests` (2 tests) failed first on 14 messages, then passed.
- Row 6 TEST: lint 0/0. Compile clean (0 errors). EditMode 444/444, PlayMode 34/34, sample tests 13/13.
- Row 7 PLAY, by code: sample test `TheCrateLampAndCoin_KeepTheirState_AfterSavingWithAButton` invokes the Save button's onClick (SaveAll), the Saved label turns on, state survives a reload. 13/13 pass.

## Not checked
- OWNER: pressing the real Save All button with the mouse in Play mode (no agent tool presses IMGUI/UI buttons).
- Unity 6.3 and 6.7 compile not run. UNVERIFIED.
- Unity console still shows 12 old warnings (UAL0010/13 static fields in tests, obsolete FindObjectsByType in sample tests). Not from this ticket.

## Surprises
- Sample 02 was failing (lamp came back on) because a stray `Lamp` made by an old EditMode test sat in the scene; the test found it by luck of order. Samples 03 and 08 hold the same kind of stray (`Tests::` script entries). Not fixed: out of scope. Follow-up.
- Folder moves changed no namespace. New `Tests/EditMode/Fixtures`, `Messages`; `ISavable<TData,TFile>` moved to its own file `ISavableInFile.cs`.

## Decided without you
- Message test reads source text, because messages are written inline at each call; messages built from a helper variable are accepted when the helper text carries the fix.

## Repo state
Uncommitted (not mine): Wayfinder/ORCH-STATE.md, RUN-LOG.tsv, WORKFLOW-INBOX.md, OWNER-SUMMARY.md.meta.

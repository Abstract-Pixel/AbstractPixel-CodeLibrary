# Ticket 13 stage 3 handoff
## Result
Stage 3 (shared docs engine) is built and checked. Checker verdict: TESTED. Commits on library main 5fe8a96 to df07c48. Not pushed yet (the orchestrator pushes).
Owner rule followed: the engine already existed (EditorModules/Documentation). INVENTORY.md lists what it had. Only Scene-only pieces were moved. No duplicate was left (checker found one, DocsSections.SelectFolder, and it now uses DocsActions.SelectAsset).
Moved to the engine: services and reflection (12a), DocsWindowBase (exactly 400 lines, at the lint limit), DocsHostBase, DocsActionChips, DocsActions, DocsCoreDirectives, DocsHelpOpener, DocsHelpEditor, and DocsModuleSettings (title, prefs and view key prefixes, accent, reporter name, type namespaces). Scene words removed from engine strings; a boundary test scans strings. SceneDocumentationWindow keeps its class name, namespace and serialized fields.
## Verification
- Checker: high effort, rows C1 to C9 in CHECKS.md. Rows: 14 PASS, 2 FAIL (C1 builder guard tool, C6b old bug), 3 UNVERIFIED.
- The builders picture guard was invalid. pixdiff.ps1 said IDENTICAL for any two files, and all six stills showed the same page. The checker fixed the tool and re-proved with a UI-tree dump of 9 Scene docs pages, old library vs new library, both in Unity 6.7: 9 of 9 identical. Six real final stills are in stills/after-check.
- Lesson: check that a guard tool can fail before you trust it.
## Checks run
- Scene docs 31 of 31 (no assertion changed). Engine 72 of 72. Game Management module 552 of 552.
- Lab compile 0 errors. Unity 6.7.0b4 compile 0 errors (GmBreakTest). Scene runtime code diff empty.
- Lint --since 3396038: 4 old findings only (Diagram line 183 false hit; folder counts Rendering 35, Scene Content 16, HelpEditors 9), 1 warning (2 types in a test file).
## Open bugs
- B1 (OLD bug, not stage 3; needs the owner's yes because Scene docs must not change): with the docs window closed, "?" / Learn more / menu show the right page for about 1 second, then jump to the last page chosen in the contents tree (TreeView restores the selection). With the window open, "?" is right in 5 of 5 places. Suggested fix: about 20 lines in DocsContentsTree.
- B2: Rendering folder has 35 scripts (lint limit 8). The split needs many git mv; goes to ticket 14 or later.
- B3: guard tool notes. pixdiff.ps1 is fixed. Use the UI-tree dump in CHECKS C1b.
## Decisions made without the owner
- Skipped 12b item 6, the USS rule move and the EDITOR-DOCS-UI-GUIDE fixes (the ticket says so).
- Builders got a written prompt, because the Skill tool refuses feature-run build inside builder sessions.
## Repo and editor state
- Library main has the stage 3 commits, not pushed.
- Lab ProjectSettings files show churn from test runs (GraphicsSettings.asset, MultiplayerManager.asset). Never commit them.
- Untracked stage-3/stills/after2 is evidence from the invalid guard. It is not committed.
## Not done / not verified
- UNVERIFIED (3, in CHECKS.md): Rally compile, full Editor close and reopen with the saved layout (a saved layout file loaded back fine), and the "Open script in IDE" chip.
## Traps found
- A compile while Windows was short on memory crashed the Lab Editor. editor_recover.sh relaunched it.
- unity command test run needs the Lab in front for the whole run. Keep a focus loop going.
## Next session
Next: stage 4 (owner walk file, no hand-off), then mega ticket 14.
First three things for the next session:
1. Read the stage 4 plan in the ticket (Wayfinder/tickets/13-mega-hardening-and-engine.md).
2. Do not redo the stage 3 checks.
3. B1 needs the owner's yes.
End of stage 3 handoff.

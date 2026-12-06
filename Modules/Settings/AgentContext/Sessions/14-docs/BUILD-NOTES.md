# Ticket 14 build notes

## Built
- Docs window for Settings: `Editor/Documentation/` (asmdef, `SettingsDocsModule`, `SettingsDocsHost`, `SettingsDocsWindow`), menu **Tools > External Project Tools > Settings > Open Settings Documentation**. Default engine styling, no extra styling.
- 11 guide pages + Home + Contents tree (13 entries with Home and the sample), 21 glossary terms: `Editor/Documentation/Pages/`.
- README links to every page and the sample.
- Sample `Samples/01 Settings Menu/` (editor-only assembly, scene, 6 scripts, README). Old `Runtime/SettingsTestScene.unity` deleted (the sample replaces it; it held a Rally component).
- Lint allowlist: two asmdef lines added to `GameManagement/AgentContext/Tools/asmdef-allowlist.txt`.

## Commits
See "Repo state".

## Checked
- LINT: `lint_gm.sh --since 1a8aa143 --module Settings`: 0 errors, 0 warnings.
- BUILD: compile clean in the Lab Editor (consoleErrors 0, consoleWarnings 0 after the new code).
- PAGE CHECK: `pagecheck.py` (scratchpad): every page in Contents exists, every link and anchor resolves, every term is in `GLOSSARY.md` and has a target. 0 problems. README links resolve.
- PLAY: sample scene in the Lab Editor (Unity 7): Settings button opens the menu with 27 Rows (still `menu-open.png`), real Escape key event closes it and the focus returns to the Settings button (still `menu-closed.png`).
- LOOK: docs window opened in the Lab, pages Home, Daily API, Menu without game management, Picture Settings, Settings Page and Troubleshooting rendered, Console 0 errors.
- Code blocks: each of the 6 code blocks is a sample script in the compiled sample assembly (same text, copied).

## Not checked
- UNVERIFIED: no still of the docs window (Editor-window capture is not used in the Lab). Open it from the menu to look.
- UNVERIFIED: the sample on Unity 6.7 (only the Lab, Unity 7).
- UNVERIFIED: the sample's Settings button was pressed by script (`onClick.Invoke`), not by a mouse click.
- OWNER: read the pages for tone.

## Surprises
- Deleted `Runtime/SettingsTestScene.unity` (and its meta).
- Playing the sample logs one Scene system message that the scene is in no scene group. It is not from Settings.
- The sample scene's FOV starts at the Lab's saved value (120%).

## Decided without you
- Home and 11 pages follow the ticket's list; "Settings Page and Create Settings" is one page with the setup, Fill Rows, scene setup, toolbar and navigation. "Make a copy" is its own page.
- No guide images (no new tools to picture beyond what the Settings Page docs already show); Settings pages use text only.
- The sample scene has no Registry of its own: it uses the project's, like the real game.

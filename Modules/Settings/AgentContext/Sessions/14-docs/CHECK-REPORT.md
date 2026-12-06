# Check report: ticket 14 (Docs pages and the sample)

Checked commit 93e32afd (HEAD of library main). Nothing committed or pushed by the checker. No files changed.

## Result: FAIL (one row)

Closing the menu with Escape was **not seen** in this session. Everything else passed.

## Rows

| Row | Result | Evidence |
|---|---|---|
| Every page in the contents tree exists | PASS | 13 files: Contents, Home, 11 guide pages. Script: `pagecheck14.py` (this folder) |
| Every link and anchor resolves | PASS | Same script: 0 problems (file links, `#anchor` links, the sample link with `%20`) |
| Glossary words are in GLOSSARY.md | PASS | 21 term keys used; all 21 match a bold term in `Modules/Settings/GLOSSARY.md` |
| Code blocks compile | PASS | 6 blocks; each matches a sample script exactly (ignoring whitespace). Lab Editor: compilation failed = false, console errors 0 |
| Default docs styling only | PASS | Docs window showed the engine's default look (screenshot below). No extra styling in the code |
| Sample 01 opens and loads | PASS | Scene `Settings Menu` already open and loaded in the Lab (Play mode) |
| Settings button opens the menu | PASS (with a caveat) | Menu opened with 27 Rows (`game-open.png`). The click was made by script (`onClick.Invoke`), not by a real mouse click: simulated pointer input did not reach the Game view |
| Menu closes with Escape (real input) | **FAIL / not seen** | Attempts: simulated Escape key (press and held), Escape injected through the Input System, and one real OS Escape sent to the focused Lab Editor. The menu stayed open in all four. The sample's `CloseSettingsOnCancel` has its fields set and is enabled, and the Console shows no errors. So the cause is the input path here, not a visible code error; it is still unproven |
| Lint `lint_gm.sh --since 1a8aa143 --module Settings` | PASS | `3 files, 0 errors, 0 warnings` |
| Sample is editor-only and not in builds | PASS | Asmdef has `UNITY_EDITOR` define constraint and `autoReferenced: false`. Old `Runtime/SettingsTestScene.unity` is gone |

## Novice read (two pages, no agent)

- **Start here:** clear. The steps follow each other. The menu step is one line and links to the two menu pages.
- **Daily API:** clear. The five calls are numbered in the code and explained after it. Terms (Loaded, Save, Reset to Defaults) are defined in plain words.

## Notes (not fixed; no change needed for this ticket)

- The docs sidebar cuts some long page names short ("Settings Page and Settings setu...", "Menu without game managemen..."). That is the engine's default sidebar width, and the owner asked for default styling only.
- The Settings Menu scene is marked dirty in the Lab (from before this check). It was not saved.
- The Console shows one warning from my own probe scripts (obsolete `FindObjectsSortMode`). The probe scripts are deleted.

## Stills

- `game-closed.png`: sample before opening (Settings button on the plain scene)
- `game-open.png`: sample with the menu open (27 Rows)
- `game-closed-after-escape.png`, `game-closed.png`: after Escape attempts (menu still open; these are the evidence of the FAIL)
- `docs-home.png`: docs window, Home page (taken with the Pipeline's `capture editor_window` command, not `AgentScripts/CaptureEditorWindow.cs`)

All in `Modules/Settings/AgentContext/Sessions/14-docs/`.

## Owner steps (to close the FAIL row)

1. Open the Lab, press Play in **Settings Menu**.
2. Click the **Settings** button with the mouse.
3. Press **Escape**. The menu should close and the Settings button should be selected again.
4. Press gamepad **B** too. It should close the same way.

If Escape does not close the menu when a person presses it, that is a real bug in `CloseSettingsOnCancel.cs` (sample `Scripts/`) and needs a fix before close.

## Stills of the docs window and sample are attached in the folder above.

VERDICT: FAIL (Escape close not seen; all other rows PASS)

## Escape fix

Result: **not a code bug, a test-input limit.** Real OS keys never reached the Game view, so Escape looked dead.
Proof with virtual input (Input System, Play mode, Lab, Unity 7):

- Settings button opened the menu (Content active, Dropdown selected).
- Virtual Escape: menu closed, selection went back to the Settings button.
- Menu opened again, virtual gamepad B (East): menu closed, selection back on the Settings button.

Stills: `game-closed-after-escape-virtual.png`, `game-closed-after-b-virtual.png`.
`CloseSettingsOnCancel.cs` already handles Escape and gamepad B, and the docs page (menu-without-game-management) describes the same script. No change needed.

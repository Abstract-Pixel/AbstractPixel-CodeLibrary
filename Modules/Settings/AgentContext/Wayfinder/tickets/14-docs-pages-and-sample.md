# 14 Docs pages and the sample

Type: docs      Blocked by: 13
Risk: small
Models: builder claude-sonnet-5-5, medium (the owner reads these pages to work without an agent, so not Haiku) · checker claude-haiku-5-5, high (links, code samples compile, every page listed) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 220000 ≤ BUILDER_CAP · checker 100000 ≤ CHECKER_CAP · orchestrator 30000 ≤ ORCHESTRATOR_CAP · fix reserve 60000
Estimate basis: about 10 pages and one sample scene. The README was written in ticket 10 and fixed in ticket 13.
Usage guide: about 12% of a 5-hour window.

## Read first

- `AC/DESIGN.md` sections 10, 11 and 12, `AC/DECISIONS.md` Q1, Q24, Q37, Q38. The Settings `GLOSSARY.md`.
- `Modules/Settings/README.md` and the hardening hand-offs (`AC/Sessions/11-code-read/`, `12-stranger-test/`,
  `13-hardening-fixes/`): the pages start from what strangers got stuck on.
- The docs engine page format: `LIB/EditorModules/Documentation/` and two Scene pages as examples
  (`LIB/Modules/SceneManagement/Editor/Documentation/Pages/`), its contents tree, and `LIB/EditorModules/Documentation/EDITOR-DOCS-UI-GUIDE.md`.
- `GMAC/DOCS-QUALITY-BAR.md` (the bar these pages meet).
- Library sample rule: `LIB/CLAUDE.md` "Layout rules".

## Must-haves

1. Pages in the engine's format under `Modules/Settings/Editor/Documentation/Pages/` with a contents tree: Start here,
   Daily API, Make your own Setting, Appliers, Picture Settings (Settings Volume, Brightness Offset), Upscaler,
   Settings Page and Create Settings, Menu without game management (DESIGN.md 11.1 and 11.2), Moving the menu to game
   management (11.3), Troubleshooting. Each page uses glossary words, shows the smallest code, and
   names the file to open.
2. `Modules/Settings/README.md` gets links to the pages; its text stays as ticket 13 left it unless a page proves it wrong.
3. One sample, `Modules/Settings/Samples/01 Settings Menu/`, editor-only assembly, a scene with the plain menu opened
   and closed the standalone way (DESIGN.md 11.2), a camera with a FOV Applier and a custom Setting class. The old `Runtime/SettingsTestScene.unity` moves there (it
   must not ship in builds) or is deleted if the sample replaces it.
4. Every code block in the pages compiles (copied into the sample or a test).

## Done and verified

- Lint clean; sample compiles and runs in the Lab (still of the menu).
- A page check: every page in the contents tree exists, every link resolves, every glossary word used is in the glossary.

## Stale if

LIB/Modules/Settings/Editor/Documentation LIB/Modules/Settings/Samples

## From ticket NN

## From planning 2026-12-03

- Pages are written for the library's Documentation editor module (`LIB/EditorModules/Documentation`), with its
  **default styling and no extra styling** (owner). The violet accent belongs to the Settings Page only.
- Add pages for the new tools: the Settings Page, scene setup and the toolbar button, keyboard and controller
  navigation, and making copies. Guide images: taken at 2x, imported uncompressed with no mipmaps, drawn at half size.

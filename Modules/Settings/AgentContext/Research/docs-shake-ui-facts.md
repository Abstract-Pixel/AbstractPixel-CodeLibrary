# Docs engine, Rally camera shake and Rally UI scaling: facts for the Settings plan

Found 2026-11-29 by a read-only helper.

## In-Editor docs engine

- `EditorModules/Documentation` holds only the renderer (MarkdownParser, DocsRenderer, `IDocsHost`), file helpers and styles. No window, no page registry.
- The Scene docs wrote all their glue in `Modules/SceneManagement/Editor/Documentation/`: about 25 `SceneDocs*` files (3,400 lines), a 693-line window, help buttons, 65 pages.
- Game management tickets 12a (services: page cache, search, glossary and contents parsers, topic lookup) and 12b (window shell, host base, help buttons) make these shared. Both are open; 12a waits for 11h.
- Without them, Settings docs would mean copying about 6 Scene glue files: a second version of the same code, which the library CLAUDE.md forbids.

## Rally camera shake

- Cinemachine Impulse only. Three `CinemachineImpulseListener`s (Gain 1): `FreeLook Camera.prefab` (car camera), `GameBootScene.unity` (boot camera), `MainMenu.unity`.
- Sources: car death, finish gate, monsters, main menu repeating impulse. Two `CinemachineBasicMultiChannelPerlin` in the main menu (ambient noise). No Feel camera shake.
- Every shake passes through a listener, so the listeners' Gain is the one place a strength multiplier works.

## Rally UI scaling

- 21 CanvasScalers (10 prefabs, 11 in scenes), all Scale With Screen Size at 1920x1080; match values differ (0, 0.5, 1, Expand on `SettingsMenu.prefab`).
- 25 canvases: 11 Overlay, 13 Screen Space Camera, 1 World Space (level select; its scaler is ignored).
- A global UI size works by dividing each scaler's reference resolution by the multiplier; skip World Space; also reach canvases spawned after a scene loads. Different match values mean the size change looks slightly different per canvas.

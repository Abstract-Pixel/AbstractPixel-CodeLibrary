# 13 hardening: checker report

Checker: Sonnet, 2026-12-07. Scope: library commits d8acf1da..7213b91f. Not repeated (done by others): 6.7 compile, 225 tests on 6.7, BroAudio volume and preset-after-restart in SettingsStrangerTest.

| Row | Kind | Result | Evidence |
|---|---|---|---|
| State: compile, lint, suite | TEST | PASS | Settings 225/225 and Core 23/23 on Unity 7; console 0 compile errors; lint --since d8acf1da: 0 errors, 1 old warning (BaseSetting has 22 public members) |
| + Add Setting with a real mouse | PLAY | PASS | Real mouse click on the button (Project Settings > Abstract Pixel > Settings), arrow keys and Enter on the menu: Lab Registry 27 -> 28, row "Adaptive Triggers Set..." in Graphics (10). Undo group "Add Setting" took it back to 27. Still: `stills/add-setting-after-mouse.png`. The menu itself is a native pop-up and cannot be captured. |
| Domain-reload-off statics | review | PASS | New statics: `SettingsVolume` lists (cleared in ResetStatics), `TabController.OpenMenus` (reset by hand, NoAutoStaticsCleanup), `GameCopyMaker.SearchFolders`, `MenusCard.prefabMenus` (editor only). No new static in Runtime without a reset. |
| Null and Undo paths | review | PASS | `Find(null)` returns null; Row with no target hides itself with the Row path; `SettingsRegistryEditing.Add` refuses null, non-Setting, abstract, None category, duplicate, and records Undo; BroAudioDefine leaves package projects untouched (Lab ProjectSettings has no new define). |

## Found and fixed (small)
- `OptionsSetting.MakeAllowed` silently replaced a bad option index with the Default. Now logs one warning naming the Setting, the index and the valid range (`OptionsSetting.cs`). Suite still 225/225.

## Surprises and notes (not defects)
- Per-frame Volume read (C10) uses a list filled on scene load/unload, so a global Volume created in code after the scene loaded is not seen until the next scene change. Fading or switching existing Volumes still works. Builder wrote this down. Decision for the owner if a game spawns exposure Volumes at runtime.
- Reset to Defaults asks for one save, but a Preset's own push to the Upscaler Quality Setting still goes through the normal Set path, so a Preset reset can ask for one or two more saves. Harmless (saves are delayed and merged).
- The Settings test assembly now references URP Core and Universal (allowlist updated).
- The new BroAudioDefine lives in the Settings Editor, so Rumble and SceneTransition get the define only in projects that also have Settings.

## Still open
Nothing blocking.

VERDICT: PASS

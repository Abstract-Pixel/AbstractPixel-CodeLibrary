# Ticket 19 progress (builder)

| Row | State | Notes | ctx |
|---|---|---|---|
| 1 Toolbar dropdown (LOOK) | BUILT, still BLOCKED | `SettingsToolbar.cs`, guarded by UNITY_6000_3_OR_NEWER, three items. Still not taken: screen read hit another Editor window | 150k |
| 2 Setup adds parts, Undo, one line (TEST+PLAY) | PASS (TEST), PLAY open | 8 new EditMode tests pass on 7 and 6.7 (189/189). Console line text written, not yet seen in a real click | 150k |
| 3 Tick on/off on save (TEST+PLAY) | PASS | Probe used the real SceneSaving path in the Lab: tick off, no Applier; tick on, FOV Applier added | 155k |
| 4 Tick in ProjectSettings file (TEST) | PASS | `ProjectSettings/AbstractPixelSettingsSceneSetup.json`; test SwitchDefaultOff_AndKept; card 4 reads the same file | 150k |
| 5 Needs column and In scenes (LOOK) | BUILT, still BLOCKED | `NeedsInOpenScene` adds "(OK in X)" or "(missing in X)" | 155k |
| 6 Code quality (REVIEW) | lint 0 errors | one warning: 2 types in a test file | 158k |

## Handover
Commit a53f8b01 (library main). Compiles on Unity 7 (Lab) and 6.7 (GmStrangerTest), tests 189/189 on both.
Left: (1) stills of the toolbar dropdown and card 4: my Editor-pixel read landed on a Save System docs window,
close other floating windows in GmStrangerTest first (`AgentScripts/Still19.cs` there); (2) a real click on
"Set up this scene now" and on the toolbar item in Play/Edit mode; (3) angles: no camera and two cameras are
covered by tests, Prefab Mode only by code (skips with a log); (4) Core and PlayMode tests not re-run.
Status: CONTINUE.

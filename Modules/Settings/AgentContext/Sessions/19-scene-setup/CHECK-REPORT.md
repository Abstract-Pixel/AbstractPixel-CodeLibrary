# Check report, ticket 19 scene setup (Lab Editor, Unity 7 alpha)

Stills (taken with CaptureEditorWindow on MainToolbarWindow and ProjectSettingsWindow): `check-toolbar3.png`,
`check-page.png`, `check-card4.png`. `check-toolbar.png` and `check-toolbar2.png` show the toolbar before the element was turned on.

| Row | Result | Evidence |
|---|---|---|
| 1 Toolbar dropdown after Play/Pause/Step | PASS with a finding (F1) | `check-toolbar3.png`: "Settings" sits right after Step. It was hidden until I turned it on. The three items are in code; the open native menu cannot be captured (UNVERIFIED by still). |
| 2 Set up now: adds, Undo, one line, second press adds nothing | PASS | Scratch scene with a MainCamera: press 1 added the FOV Applier, Console "Settings added: FOV Setting Applier on Main Camera", scene dirty. Press 2 added nothing and printed "nothing missing". One Undo removed it. Real call of `SceneSetupRunner.SetUpOpenScene`, not a click. |
| 3 Save hook | PASS | Tick off: save added nothing. Tick on: save added the Applier and printed the line. Second save: nothing missing. Tick default is off (no file, then false). |
| 4 Tick in ProjectSettings file, card 4 same state | PASS | File `ProjectSettings/AbstractPixelSettingsSceneSetup.json` written by the tick. `check-card4.png` shows the tick off, the status line and the button. Card follows the same switch (code). |
| 5 Needs column / In scenes foldout | PASS for the column | `check-page.png`, `check-card4.png`: FOV row names its Applier and says OK. In scenes foldout not opened (UNVERIFIED). |
| 6 Code quality | see below | |

## Readability: PASS
Eight small files, longest 109 lines. Names are plain (SceneSetupPlan, SceneSetupRunner, SceneSetupSwitch). One rule
source (`[NeedsApplier]`). The save hook catches errors and says how to fix them. Lint 0 errors (one warning: two types in
the test file, old). No new compile warnings.

## Fixed here (small)
- A scene with no Terrain or Input Axis Controller got a warning for those Appliers on every save with the tick on
  ("nothing to put it on"). That is not a problem, so the warning is gone; only "no MainCamera" still warns.
  Now "nothing missing" prints in such scenes. (`SceneSetupPlan.cs`)
- An unsaved scene printed "nothing missing in " with no name. It now says "this unsaved scene". (`SceneSetupRunner.cs`)

## Findings for the owner (not fixed)
- F1: On a toolbar layout that already exists, Unity adds a new element as hidden. In the Lab "Settings" was not
  displayed until turned on (right-click the toolbar and pick it, or use the toolbar picker). The only code route is an
  internal Unity call, so I did not add it. Decide: tell users in the docs, or find a public way.
- F2: Card 4 tick sits far to the right of its label. Looks fine, just wide.
- The Lab's open scene is a scratch scene named `_ProbeSaveOn` left by the builder: close it or delete it.

## Not checked
- Click on the open toolbar menu and its three items on screen. Prefab Mode (code only). Two cameras (builder's tests).
- Core and PlayMode tests.

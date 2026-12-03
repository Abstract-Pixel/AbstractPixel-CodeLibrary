# Stranger report (Haiku subagent; saved by the orchestrator because subagents may not write report files)

Result: BLOCKED at save (step 2). Setup ran (config created through the Create Config menu item because no CLI command presses the wizard's buttons). In Play, neither the game's uGUI menu nor the stranger's own IMGUI panel reacted to `runtime simulate_pointer` or `simulate_key` (6 ways tried). So save, load, profiles, settings and versions never ran. This is a test-tool limit in GmStrangerTest, not a docs fault.

Stranger's game code (to remove at restore): GmStrangerTest/Assets/RollABall/SaveDemo/ (GameProgress.cs, VolumeSetting.cs, DemoSavePanel.cs), an edit in Assets/RollABall/LevelController.cs, a SavableBridge added by hand on the Game object, the created config at Assets/Settings/SaveSystem/, Stills/stranger/.

Difficulties (docs-related ones marked *):
- D01* setup, slowed: the wizard has no keyboard/CLI path; no page says the Create Config menu item does step 1.
- D02 play input, slowed: simulate_pointer origin bottom-left vs screenshot top-left.
- D03 play input, BLOCKED: uGUI and IMGUI ignore simulated input (tool limit).
- D04* confused: docs say the Editor adds a Savable Bridge for a [Save] script; unclear for components added by script/CLI.
- D05* confused: AutoSetUp created "Game Profile 1" on first Play; docs only say it opens the last profile.
- D06* confused: API SaveFiles ISavable example has an empty body.
- D07 confused: stale CS0246 until a recompile.
- D08 confused: Git Bash rewrote "/Game" (MSYS path conversion).
Docs notes*: wizard steps 2-5 not explained in docs; SaveActions Register/Unregister listed without detail, Forget link missing; Migration and UpgradeStep samples use JObject without `using Newtonsoft.Json.Linq;` and differ (ToString(Formatting.None) vs ToString()); DataVersion sample `public int Coins;` has no old-name hint.
Onboarding: step 1 explains what it changes (helped); needs a note on how to advance without a mouse and what steps 2-5 change.

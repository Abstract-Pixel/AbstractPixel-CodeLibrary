# 28 build progress

Start: context 119k (system prompt + tool lists, BUILDER/VERIFY, tickets 27+28). Library base ab6a278d. Test project: GmStrangerTest (6000.7.0f1, its Editor is open, auto-tick on).

| # | Row | State | ctx |
|---|---|---|---|
| 1 | 6.7 project ready | done: both clones were at ab6a278d | 125k |
| 2 | List warnings (Scene, Transitions, Save) | done: 0 from these modules after a clean compile (7 UAC0009 are Game Management) | 180k |
| 3 | Fix warnings for real | nothing to fix | |
| 4 | 6.3 still compiles | no code changed yet; sample YAML edit only | |
| 5 | Adopt 6.7 APIs | found 1: toolbar picker guard (see Handover) | |
| 6 | Save samples URP parts | done, 192/193 guard tests (11th is test-project churn, restored) | 221k |
| 7 | Tests + samples in Play | NOT STARTED | |
| 8 | Lint / code quality | n/a so far (no C# changed) | |

## Handover (stopped at 221k, STOP_AT 250k)

Done: rows 1, 2, 3, 6 (committed, "28:" commit). Next, in order:
1. `ScenePickerToolbarHint.cs`: guards `UNITY_7000_0_OR_NEWER` -> `UNITY_6000_7_OR_NEWER` (3 places) and the doc comments/hint tooltip that say "Unity 7"; `OpenMainToolbarPicker` compiles on 6.7 (checked by `script eval --dry-run`). LOOK on 6.7: setup window last page + Scene System page show the button; click it opens Unity's toolbar picker filtered to "Scene picker". The empty `#if UNITY_7000_0_OR_NEWER` placeholders in `ScenePickerPopup.cs:73` and `ScenePickerToolbar.cs:52` hold nothing; leave or delete.
2. Row 7: Scene + Save EditMode and PlayMode tests on GmStrangerTest (`AgentScripts/E27/asm.sh GmStrangerTest <out> <assemblies>`), then samples in Play with keyboard + gamepad; dump runtime console warnings with `AgentScripts/E28/Warn28.cs` (`DumpAll`/`Dump`, via `E27/run.sh`). Known before: sample 10 logged "Unloading the last loaded scene ... Sample 10 Splash.unity is not supported" in this project's console (seen once, from an earlier session's run; not traced).
3. Ticket step 9 (owner request): NON-development build test for Scene + Save (ticket step 9 has the full list: warnings word for word, no Samples/Editor DLLs in Managed, efb3f569 included), test scene in GmStrangerTest `Assets`, save -> quit -> relaunch -> load, read Player.log, stills via `ScreenCapture.CaptureScreenshot`. Never tick Development Build. Do not touch Rally.
4. Fast-forward both clones after each commit.

Helpers (Lab, not library): `AgentScripts/E28/Warn28.cs` (clean compile + console dump), `clean_samples.py` (YAML cleaner), `sync.sh` (copy Lab library files into GmStrangerTest's clone).
Uncommitted: none of mine. The library's other modified/untracked paths belong to other sessions.

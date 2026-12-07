# Checker A report, ticket 21 (stability)

Library at b67ceb7e. Lab Editor (Unity 7). Probes: Lab `AgentScripts/CheckA21*.cs`. Save and scene files restored after the run.

| Row | Result | Evidence |
|---|---|---|
| Settings EditMode suite | PASS | 254 of 254 |
| Lint (since 65230ee7, Settings) | PASS | 0 errors, 0 warnings |
| Save deleted | PASS | all Defaults, no error |
| Save cut in half / garbage text | PASS | one clear SaveSystem error naming the Unreadable copy; all Defaults; no exception |
| Wrong value types | PASS | one warning naming the path `IntegerSettings.ScreenModeSetting`; Defaults; the file is not overwritten until it restores |
| Huge numbers | PASS | volume 1e38 clamped to 2, FOV -99999 clamped to 40, texture option 2147483647 gives one warning and the Default |
| Section set to null | PASS | no exception, loads what it can (see note 1) |
| Unknown extra key | PASS | loads, other values kept |
| Setting renamed between sessions | PASS | new name starts at Default; after a save the old key and value are still in the file |
| Template: own mixer parameter per volume | PASS | template asset lists Master, Music, SFX, Ambience, UI; a volume moved only its own mixer parameter (Dominator1 stayed -12.04 dB when a different parameter was set) |
| Mixer without the parameter | PASS | one warning naming parameter, mixer and fix, even after three slider moves (see note 2) |
| Lighting Ultra above High | PASS | code 8 vs 6; ShipDefaults and UltraOption tests pass |
| Borderless default | PASS | DefaultValue 1 is "Borderless Window"; test passes. First launch in a build: NEEDS BUILD |
| Registry put back in Preloaded Assets | PASS | removed it, ran the build step: it added the Lab Registry back with one warning |
| Slider steps, virtual gamepad left stick (Sample 01 menu, Play mode) | PASS | see below |
| Runtime allocations | PASS in Editor | median 11,970 B per frame with the menu open and closed (all Editor); no steady rise. A build check stays NEEDS BUILD |

Slider taps (three left-stick pushes right):
- Initial Step 0 moves 10% of the range: Brightness (-2..2) 0 to 1.2; RenderScale (0.1..1.5) 0.5 to 0.92.
- Saved steps kept: Music and Master +0.075 (0.025 each); UI +0.15 (0.05 each).

## Notes (no FAIL)
1. A null section in a real file gives no "missing parts" warning. The save reader seems to keep an empty section, so that warning is never hit through a real file. It is only reached by a test. The result is still safe (Defaults, no exception).
2. Unity itself logs "Exposed name does not exist" on every slider move. Our warning is once, but Unity's repeats. Not ours to fix.
3. The Lab's own `LabSettingsRegistry` still has every volume on parameter "Master" and no mixer groups. It is a copy older than the template fix. Lab only.
4. Pre-existing and left alone: the two IndividualPrefabs prefabs (line endings). I reverted the `Settings Menu.unity` churn (URP camera data added by the Editor).

## Readability
Changed code reads plainly: short methods, names from the glossary, comments say why. No needless coupling. `SettingsDataRepair` is small and has one job.

VERDICT: PASS

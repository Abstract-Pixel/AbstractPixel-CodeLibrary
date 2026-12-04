# 07 Optional packages and Unity 6.7

Type: implement      Blocked by: 06
Risk: medium (assemblies and a scratch project)
Models: builder claude-sonnet-5-5, medium · checker claude-sonnet-5-5, medium (compile runs plus the Rally build walk, which is more than mechanical) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 150000 ≤ BUILDER_CAP · checker 160000 ≤ CHECKER_CAP · orchestrator 30000 ≤ ORCHESTRATOR_CAP · fix reserve 60000
Estimate basis: asmdef split, a few `#if` blocks, compile runs in a scratch project and on 6.7. Cheaper if game
management ticket 11b-C has closed (copy its method).
Usage guide: about 13% of a 5-hour window (3% is the Rally build walk).

## Read first

- `AC/DESIGN.md` section 8, `AC/DECISIONS.md` Q12.
- `Runtime/AbstractPixel.Settings.asmdef` and every script that uses Cinemachine (`Unity.Cinemachine`) or BroAudio (`Ami.BroAudio`).
- Game management ticket 11b-C and its hand-off if closed: `GMAC/Wayfinder/tickets/11b-C-broaudio-package.md`,
  `GMAC/Sessions/11b-C-broaudio-package/HANDOFF.md`.
- Unity 6.7 compile method: `GMAC/Sessions/04-stability-gate/HANDOFF.md`.

## Must-haves

1. The Settings core compiles with URP, Core and SaveSystem only. Cinemachine parts (FOV on a Cinemachine camera,
   camera axis, Camera Shake) and BroAudio parts (volume Settings) switch on through versionDefines.
2. A Setting whose package is missing reports one clear error on load naming the package (or is simply not
   offered by "Add Setting"; choose one and write why in BUILD-NOTES).
3. Prefer keeping every Setting class in the `AbstractPixel.Settings` assembly (drop the `defineConstraints`, wrap the
   package-using files in the versionDefine symbols), because the Registry stores each class with its assembly name.
   If a class must move to another assembly, it gets `[MovedFrom]`. Either way Rally's Registry loads with no missing type.
4. Compiles clean on Unity 6.7 (the method above) and in a scratch project outside every repo with only URP
   (no Cinemachine, no BroAudio). The scratch project is deleted after.
5. Lab and Rally behave exactly as before (the Rally settings walk).

## Done and verified

- **Rally build walk** (PIPELINE.md) passes: the player builds with Cinemachine and BroAudio present (the package
  guards are right in a player, not only in the Editor), and volume and camera Settings still work in it.
- Scratch project: 0 errors with URP only; 0 errors after adding Cinemachine; 0 errors after adding BroAudio.
- Unity 6.7: 0 errors in the Settings assemblies.
- Rally settings walk passes; Rally's Registry shows no missing type.

## Stale if

LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor

## From ticket NN

## From ticket 06

Checks to add (not done in 06; details in `Sessions/06-upscaler-fps-reset/BUG-LIST.md` and `CHECK-REPORT.md`):
- B2 (older than 06): Render Scale shows "1%" in Rally. The display range 0.0-1.5 is in code and saved in 3 Registry
  assets (Rally, Template, Lab copy). Fix: display 10 to 150 everywhere; test that 1.0 shows 100%.
- Lint ERRORs in old `Runtime/BackEnd/BaseSetting.cs` code: lines 126 and 134 are explicit interface members (C# allows
  no access word there: a lint false positive, fix the lint rule); `ApplySettingLogicInstantly`,
  `LoadFromDataTransferObject`, `RemoveFromDataTransferObject` are over 25 characters and are `ISettingBackend` names
  used in 6 files (rename as a planned API change).
- FSR 2/3/4 on NVIDIA are listed but do nothing (owner choice A or B in 06 CHECK-REPORT). Pass 5 (6.7 Play in
  GmStrangerTest) stays with the owner.

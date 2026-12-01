# A4 fix round notes

Built: A4-N1 renames (save module + Core/Editor/PreloadedAssetsList.cs); AX6 / BUG-5: NoAutoStaticsCleanup (inside #if UNITY_6000_7_OR_NEWER) on 20 more types (runtime, editor, samples, tests).
Commit: `A4: fix round: ...` (library, not pushed).

## Checked
- Compile (Lab): clean, 0 errors. lint_gm.sh --module SaveSystem --all: 0 errors, 0 warnings.
- EditMode AbstractPixel.SaveSystem.Tests: 469 passed, 0 failed.
- PlayMode AbstractPixel.SaveSystem (async): 47/47. Sample tests (Samples.Tests, PlayMode async): 13/13.
- Console warnings coming from save module scripts, before -> after: 74 -> 13 (61 UAL0010/UAL0013 -> 0).

## Left, with reason
- UAC1001/UAC1015 on JSON-saved data classes (SaveFileData, SaveFileEntry, GameProfileManifest, SavableTarget): a fix could change saved data.
- CS0618 (obsolete IProcessSceneWithReport) in SavableBridgeSceneBuildGuard.cs, SamplesBuildGuard.cs and two sample test files: replacing the Unity interface is an API change.

## Surprises
- SceneManagement/Editor/Settings/SceneSystemSettingsAssets.cs also called PreloadedAssetsList.WithOnly: updated the one call (compile error otherwise).
- The test name IsShown_FollowsBothSwitches was left as is (name only).

## Follow-up (other modules, not done)
- Scene and Game Management config sources also have a bare `Find()`; rename in their own tickets.

## Decided without you
- Attribute goes on the type (as the earlier Hierarchy fix did), one per type that the warning named.

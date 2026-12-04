# 07 checker progress (builder code 9180d1bd, notes 7d9efdca)

Passes:
1. State: repos, owner hashes (check/), Lab compile, lint once, EditMode + PlayMode suite once.
2. Rally settings walk (PIPELINE.md), Rally Play mode, real keys + virtual pad.
3. Rally build walk (dev Mono build, PIPELINE.md), with Cinemachine and BroAudio present: volume and camera Settings work in the player.
4. Unity 6.7 compile in GmStrangerTest itself (6000.7.0b4): 0 errors in the Settings assemblies.
5. Review (names, duplication, null/destroyed, events, tests that pass without code).
6. Close: owner hashes, map row 07 done, commit, push.

Nothing visible changed except Render Scale 10-150: no clips (prompt).

## Checker A
- [x] 1 State: PASS; fixed UAL warnings in MissingPackageReport (48ebc754). ctx 164k
- [~] 2 Rally settings walk: steps 1 and 3 (load) PASS; step 2 script out of step, 3-5 not run. ctx ~205k
- Stopped here: the rest (walk fix + steps 2-5, build walk, 6.7, review) will not fit before WRAP_AT 250k.
  Handover in CHECK-REPORT.md. Lab and Rally owner files match; owner save 20/20 restored.

## Checker B
- [x] 2 Rally settings walk: steps 2, 3, 4 PASS; found and fixed gamepad selection on Reset to Defaults (aa4480ee). Step 5 not run. ctx ~200k
- [x] 4 Unity 6.7 in GmStrangerTest: PASS (0 errors). ctx 223k
- [~] 5 Review: read the 07 diff, notes in CHECK-REPORT; not finished.
- Stopped at ctx ~235k (WRAP_AT 250k): build walk, walk step 5, review finish and close left. Handover in CHECK-REPORT.md.

## Checker C
- [x] 2 Rally settings walk step 5 (throwaway save, no settings file): PASS. ctx 125k
- [x] 3 Rally build walk: PASS (BUILD-WALK.md); found older bug B1 (BroAudio volume at start). ctx 200k
- [x] 5 Review: finished, no new finding. ctx 205k
- [x] 6 Close: Lab compile FRESH 0 errors, EditMode 61/61, PlayMode 6/6, owner files Lab and Rally match, owner save 20/20. ctx 225k


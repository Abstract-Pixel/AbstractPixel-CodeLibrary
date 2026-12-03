# 04 Settings Volume: check report (part A, not finished)

## Passes
- Lab compile, Rally compile (on 389d1a57), lint 0/0, EditMode 37/37, PlayMode 6/6.
- Tunnel with the camera inside (level 10, autopilot drive): exposure -2/-1/0 at brightness -1/0/+1; stills show the gorge darker than the road at every value.
- Level 9 motion blur at speed: sharp at 0% (128 km/h), clearly blurred after setting 83% in the pause menu (162 km/h). Owner clip made.
- No level or menu scene has a missing script.

## Review question: SettingsLog
Acceptable for now, not a duplicate in the strict sense: GameLogger (Core) only prints opted-in debug logs and has no always-on error path, and SaveLog already set this pattern. But it is the second module-level copy of "always print an error" (SaveLog, SettingsLog), and it calls Debug.unityLogger.Log mainly to step around the lint rule. Better: add one always-on `GameLogger.Error` (or a shared Core error log) and have both modules use it. Part B to decide; not a bug.

## Surprises (checked against the ticket)
- Exposure is re-read every frame, not only after scene load (builder's note; needed for death/win fades). Not in the ticket.
- URP asset values are put back after Play in the Editor (ticket allowed it).
- Software AA stays unavailable while hardware MSAA is on (old rule).
- Picking a motion blur value turns the Graphics preset to "Custom" (seen in check-a/stills/level9_blur_full.png). Expected from ticket 03's preset rules, written here so it is known.

## Found and fixed
- none

## Still open
- B1 gamepad stuck on the Graphics tab top row from the pause menu (likely older than this ticket).
- B2 local Volume twins do not follow later enable/disable/weight changes (by reading; Rally does not do this today).
- UNVERIFIED: Rally settings walk, software AA on every camera, Rally build walk, Unity 6.7 compile, source of 3 runtime missing-script warnings.

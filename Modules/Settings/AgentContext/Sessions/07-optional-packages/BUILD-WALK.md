# 07 Optional packages: Rally build walk (checker C, 2026-12-04)

Dev player (Mono, development) built from library `aa4480ee` with Cinemachine and BroAudio present, using
`../06-upscaler-fps-reset/scenarios/checker-c/BuildSettingsDogfood06C.cs.txt` (ticket 06's script; level 2 in this
build's scene list only). Build Finished, Result: Success. Rally's build settings and `ProjectSettings/` untouched,
Pipeline runtime config removed after. Steam closed. Owner save copied with hashes (scratchpad + Lab
`Logs/mega-07-09/save-backup/s07chkC-20261204-113042`), moved aside, restored after: 20/20 match. The build rewrote
4 owner TMP fonts and `MainMenuSkyboxMat.mat`; restored from my backup, all 31 owner files match.

Driven with `unity command --runtime-path <Dev folder> eval|simulate_pointer`. Values read inside the player by
reflection; changes with `SettingsActions.Set` (the call every menu row makes); Settings opened and the game quit with
real mouse clicks. Stills in `stills/build-walk/`.

| Step | Check | Result |
|---|---|---|
| 1 | First launch, no save: Settings loaded, defaults (master 1, FOV 70, Camera Shake 1, preset High, 90 FPS, VSync Off). Settings opens from the main menu by mouse | PASS (`b1_settings_open.png`) |
| 1 | Package guards in the player: `AudioVolumeSetting.targetBroAudioType` and `CameraShakeSetting.listenerGains` exist in the built DLL, so `ABSTRACTPIXEL_BROAUDIO` and `ABSTRACTPIXEL_CINEMACHINE` were on in the player build | PASS |
| 2 | Resolution 1280 x 720 + Windowed: Screen 1280x720 Windowed | PASS (`b2_1280x720_windowed.png`) |
| 2 | Preset Low: quality Low, 30 FPS. VSync Every V Blank: vSyncCount 1. Back to 1920 x 1080 + Borderless Window: Screen 1920x1080 FullScreenWindow | PASS (`b2_after_changes_borderless.png`) |
| 3 | Master volume 0.5 (BroAudio part): BroAudio mixer Master -6.02 dB right after the change | PASS |
| 3 | Camera Settings (Cinemachine part), level 2 + GameBootScene loaded additively by me: FOV 90 on the FreeLook Cinemachine Camera through `FOVSettingApplier`; Camera Shake 0.5 = `CinemachineImpulseListener.Gain` 0.5 on both listeners | PASS |
| 4 | Quit with the game's Quit icon, launch again: 1920x1080 Borderless, VSync Every V Blank, 30 FPS, master 0.5, FOV 90, Camera Shake 0.5 all back from the player's save | PASS |
| 4 | After the restart, BroAudio's mixer Master is 0 dB while Master Volume is 0.5 (the Settings' own mixer groups are at -6.02 dB). Older than 07: see below | FAIL, older bug (B1) |
| 5 | Player.log run 1: only `[Settings]` line is my own probe's wrong-type call (the library named the fix); run 2: no `[Settings]` line, no exception, no Steam write. Owner save restored 20/20 | PASS |

## B1: saved master volume does not reach BroAudio after a restart (older than 07)
1. The player starts; Settings load and apply the saved volumes before any sound has played.
2. `AudioVolumeSetting` calls `BroAudio.SetVolume`, which is `Manager?.SetVolume(...)`: BroAudio's `SoundManager` does
   not exist yet, so the call is dropped with no message.
3. The first sound creates the `SoundManager` at its own default, 0 dB. Proven in the player: `SoundManager.HasInstance`
   True later, BroAudio mixer Master 0 dB, Master Volume Setting 0.5.
4. The player hears BroAudio sounds (music, SFX) at full volume until they touch a volume slider, though the menu says 50%.
The line comes from the first audio Settings commit (`5fbdc121`); ticket 07 only wrapped it in its package guard.
Fix needs a design choice (re-apply when BroAudio's manager appears, or create it first), so it goes to a later
ticket, not a checker fix. Not checked: whether the earlier Play-mode walks hid it (the Editor may create BroAudio's
manager earlier).

## Surprises
- The Display tab showed 1920 x 1080 Exclusive Fullscreen while my launch arguments had opened the window at
  1280x800 windowed: on a first launch with no save, Settings show their Defaults without forcing them on the screen.
- Changing VSync after preset Low switched the Graphics Preset to Custom and the quality level from Low to "Meduim"
  (Rally's own spelling of Medium). Preset code from an older ticket.
- `SettingsActions.Set` with a wrong value type logs one clear `[Settings]` error naming the right type (good).

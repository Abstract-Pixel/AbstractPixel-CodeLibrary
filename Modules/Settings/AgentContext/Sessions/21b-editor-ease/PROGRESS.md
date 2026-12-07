# 21b progress

- 1 Preset cell "−" clears to "+": DONE 0c0e93e9 (TEST 2/2, LOOK stills/preset-a.png)
- 5 List items "[1] Low": DONE 9024206f (TEST 9/9, LOOK stills/names-a.png)
- 2 Fill Rows findable (+ stranger D04/D05 wizard Next): DONE (LOOK stills/fillrows-add-a.png, fillrows-menus-a.png; real mouse: both buttons clicked, right Console line; Lab has no menu copy so the success path is UNVERIFIED)
- 3 Toolbar: "Set up this scene now" greys out when set up: DONE (menu entry, not whole button; see notes)
- 4 Current value row: DONE (PLAY probe: running FOV 90 after unlock+type; still current-edit-a.png)
- 6 Range-slider drag smooth: OWNER (feel; my real-mouse drag landed but the page moved under it on the second screen, so no verdict)
- 7 Own Setting without [Serializable]: DONE (TEST 8/8, all Settings 257 pass; samples and docs got the attribute)
- 8 Scene-system "no settings asset" log quiet: DONE (TEST: scene module 229 pass; Scene System page still shows the missing asset)
- 9 Row text readable: DONE (menu Content gets a 55% black panel, clicks pass through; LOOK stills menu-backdrop-a (with) vs -b (without))
- 10 TMP Essentials check + import: DONE (shared Core/Editor TextMeshProEssentials; NEEDS 6.3/6.7 check: Unity 7 never shows it)
- r3 D03 missing-package message: DONE (once per Play, now a warning not an error)
- r3 D06 "Add Ultra": DONE (button only while missing, else a green line; "set up" branch UNVERIFIED: Lab has no Ultra)
- r3 D08 Reset button: DONE (kept per-tab, renamed "Reset this tab"; docs say how to reset all)

## Handover
Done: every row (6 is OWNER). Notes: BUILD-NOTES.md. Next: the checker.
Helpers (Lab AgentScripts, copies here as .txt): Still21b.cs, ButtonSpot.cs (screen spot of a button; after raising the
floating Project Settings window it may sit on the second screen, x + 1920), click22.ps1 / drag22c.ps1 for real mouse.

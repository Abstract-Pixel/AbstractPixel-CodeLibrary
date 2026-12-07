# 21b progress

- 1 Preset cell "−" clears to "+": DONE 0c0e93e9 (TEST 2/2, LOOK stills/preset-a.png)
- 5 List items "[1] Low": DONE 9024206f (TEST 9/9, LOOK stills/names-a.png)
- 2 Fill Rows findable (+ stranger D04/D05 wizard Next): DONE (LOOK stills/fillrows-add-a.png, fillrows-menus-a.png; real mouse click UNVERIFIED)
- 3 Toolbar button greys out when scene set up: TODO
- 4 Current value row (ReadOnly look, Play-mode Set): TODO
- 6 Range-slider drag smooth: TODO (OWNER/feel)
- 7 Own Setting without [Serializable] named clearly: TODO
- 8 Scene-system "no settings asset" log quiet: TODO (library, outside Settings)
- 9 Row text readable on bright sky: TODO
- 10 TMP Essentials check + import button: TODO
- r3 D03 Camera Shake error without Cinemachine: TODO
- r3 D06 "Add Ultra" still shown after wizard: TODO
- r3 D08 Reset to Defaults tab vs all: TODO

## Handover
Done: items 1 and 5 (above). Next row: 2 (Fill Rows), then 4, 3, 10, 7, the rest.
Open findings: none. Uncommitted: none of mine. The Lab still helper is AgentScripts/Still21b.cs (copy here as
Still21b.cs.txt): Show(typeName, scroll), Expand, ExpandList(pathEnd), Scroll; capture with
AgentScripts/CaptureEditorWindow.cs Run("ProjectSettingsWindow", path).
Editor commands that work here: `unity command script recompile`, `unity command console status` (wait for
"compiling":false), `unity command test run --mode editor --filter <Full.Class.Name>`.

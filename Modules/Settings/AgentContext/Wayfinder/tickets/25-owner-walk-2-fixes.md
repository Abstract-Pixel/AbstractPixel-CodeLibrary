# 25: owner walk 2 fixes (2026-12-08)

Items 49-64 in `OWNER-WALK-NOTES.md`. Same rules as ticket 24 (real input in Play, Unity-only stills, 6.3 and 6.7 compile, zero new warnings, commit by path, no pushing by builders; Orchestrator pushes after the checker's PASS).

## G. Setup windows (Sonnet medium): items 49-58
Done means: wiped SettingsStrangerTest copy (Quality reset, Preloaded Assets cleared), run Settings setup with Game Management "Yes": the chain Settings → Save System → Game Management runs in order without restarting at any script reload; paths show in full with the right slashes; picker sections collapsed with counts; Install button adds Cinemachine; stills of all three windows narrow and wide, resize bar idle/hover/drag.

## H. Menu, Opener and docs (Sonnet low): items 59-64
Done means: Play stills of every tab at 1280x720 and 1920x1080: rows visible, sliders and dropdowns share one column, subheadings orange and bigger; Reset this tab changes on hover and press (mouse and controller, real input); Opener's three choices work; docs Play/Stop row lines up with the step text.

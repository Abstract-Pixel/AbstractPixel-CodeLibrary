START-READ: 138688

# Stage 3 progress (builder 1)

## Guard tools (tools/)
- `DocsStill.cs.txt`: copy to a .cs outside Assets. Entries `Show(topic,w,h)` (closes and reopens the Scene docs window, so history is clean), `Search(text)`, `Grab(path)`, `Close()`. Works by reflection, so it compiles before and after the move.
- `stills.sh <before|after>`: needs env `DOCSSTILL_CS`; writes six stills to `stills/<name>/`. Run from Git Bash.
- `pixdiff.ps1 A B`: prints IDENTICAL or the number and box of different pixels. Always use it (PNG bytes can differ with equal pixels).
- Taken twice before any move: pixel-identical, so the capture is deterministic.

## Done
- BEFORE stills (home, get-started, change-scene, find-a-problem, SceneActions, search-preload) at 760x900: `stills/before/`.

## Handover
(filled at the end)

# Verify S3 (debugger window), final commit 021f7ee (gmr), main 7c85b99
## Passes
5 passes (one per must-have group plus the owner feedback): window lifecycle; live journal at size 8 and 128 with stills at 480/760/1200; long and similar requester names; navigation and breakage (destroyed, renamed, deleted, spam, time scale 0); Rally Edit mode.
## Checks
CHECKS.md: PASS v1-v9, v11-v21 (and builder b1-b8); NOT POSSIBLE UNATTENDED v10 (dock kept over reload), v22 (Rally Play, R7/R8, parity); b9 superseded by v4-v21.
## Found and fixed
| Id | What | How reproduced | Fix commit | Rechecked |
|---|---|---|---|---|
| F1 | Column headers did not scroll with rows at 480 px; long reason stretched the row | still at 480 px, scrolled sideways | 021f7ee | v14 |
| F2 | Destroyed requester left a blue link that did nothing | destroyed object while row shown | 021f7ee | v15 |
## Code review
Part B.
## Still open
- Requester names that differ only after ~28 characters look alike in the list row and overlay (full text in window tooltip and footer; overlay cannot show it). Owner to accept or ask for middle-cut names.
- Rally Play checks (R7, R8, parity) not possible until the owner settles Start/Play order.
- Full recompile prints UAL0010/UAL0013 static-field warnings, two new from RequesterLabel.cs (Part B to decide).
- Unrelated: StateMenuReactor NRE in OnEnable/OnDisable seen once in the Lab console (S1 code).
VERDICT: (Part B)

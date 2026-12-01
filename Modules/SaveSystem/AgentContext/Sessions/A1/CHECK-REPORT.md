# A1 check report
Passes: state, lint, compile, EditMode 419/419, PlayMode 34/34, samples 13/13, sample 01 Play twice, storage code read.
Found and fixed (1): A1-1 `SaveFileAccess.FromConfig` built `new SaveJson()` (always readable), so SaveStorage used with no running session (editor tools, early start) ignored "Save file format". Now passes `config.FileFormat`. Test first (seen failing). Commit 6db9e1a.
Still open: none in the bug list. Row 6 is OWNER (no way found to make real clicks on IMGUI buttons unattended). Release-build compact output and Web path: NEEDS BUILD.
Surprises: see last message / BUILD-NOTES "Surprises"; all match what the builder wrote. Extra: Play and test runs re-save the sample 01 scene with Unity 7 changes (323-line diff); I reverted it with git checkout each time.
VERDICT: PASS (rows 1-5, 7 PASS; 6 OWNER; builds NEEDS BUILD)

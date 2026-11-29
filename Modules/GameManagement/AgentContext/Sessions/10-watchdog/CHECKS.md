# Ticket 10 checks (builder, one pass)

| Id | Check | Result | Commit | Unity | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| b1 | Module test assembly (rule, watchdog, world reader, toggle tests included) | PASS | 12fe3bd | 7.0 | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests | 292/293; the one failure is `OnboardingBuilderTests.Find_PrefersTheProjectsSettingsOverAPackageSample`, caused by the untracked `Assets/GameManagement/GameManagementSettings.asset` made in the Lab at 15:30, before this ticket (see BUILD-NOTES) |
| b2 | Scene editor tests for the Scenes Preferences toggle | PASS | 12fe3bd | 7.0 | none | Modules/SceneManagement/Editor | 2/2 new; the 10 other failures in that assembly are all `LibrarySamplesReferenceOnlyTheLibraryTests` (SaveSystem samples), not this ticket |
| b3 | Play, Sample 01: Esc Pause, Esc Resume, Pause then Settings then Back, no warning | PASS | 12fe3bd | 7.0 | real keys (queued Esc) | Modules/GameManagement/Runtime | console had no `[Game management]` warning |
| b4 | Pad Start | UNVERIFIED | - | 7.0 | simulated pad | - | did not pause Sample 01 (not bound to Start); no warning |
| b5 | (a) script sets time 0 while Play is on top: one warning, right words | PASS | 12fe3bd | 7.0 | probe call | Modules/GameManagement/Runtime | one warning after 3 s: "...differs from state 'Play'... time scale is 0 but the state wants 1. Fix: ..."; still one after 13 s |
| b6 | (b) script shows the cursor while Play hides it | PASS | 12fe3bd | 7.0 | probe call | Modules/GameManagement/Runtime | one warning "cursor is visible and free but the state wants hidden and locked" |
| b7 | (c) script turns off a map the state wants | UNVERIFIED | - | - | - | - | Sample 01 has input source None, so maps are not watched there. The reader is covered by `UnityWatchdogWorldTests` and the rule by `RuleACursorHudAndMapsAreEachWatched` |
| b8 | (d) no state active, time left at 0 | PASS | 12fe3bd | 7.0 | probe call | Modules/GameManagement/Runtime | one warning "Time looks stuck for more than 3 s: time scale is 0 and no state is active" |
| b9 | Second Play session, domain reload off | PASS | 12fe3bd | 7.0 | probe call | Modules/GameManagement/Runtime | the second session warned again once |
| b10 | Script recompile during Play throws nothing | UNVERIFIED | 12fe3bd | 7.0 | - | - | a touched file gave no new code load (codeLoadCount 9 before and after); no errors. A real reload during Play was not forced. `ReactorCodeReloadTests`-style null rebuild is by field design (watchdog null = no Step) |
| b11 | Preferences page from the real Edit > Preferences menu, flip, reopen, setup window checkbox matches (GM and Scenes) | UNVERIFIED | - | - | - | - | not opened by hand; covered by tests that put the page in a real window, flip the toggle and read the stored value, and that the page follows a change from the welcome page |
| b12 | Clean compile Lab | PASS | 2343161 | 7.0 | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | DLLs newer than source, no console errors |
| b13 | Clean compile Rally (Rally library on f48c739) | PASS | f48c739 | 6000.3 | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | DLLs newer than source, compilationFailed false; Rally owner file hashes OK (6/6) |
| b14 | Project Settings Debugger card shows "Warn when effects differ"; the Lab asset written before the field reads it as on | PASS | f48c739 | 7.0 | none | Modules/GameManagement/Editor | toggle tree read from the open page: on |

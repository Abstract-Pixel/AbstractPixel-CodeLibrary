# 28 build notes (partial: stopped at the context limit)

Built: Save System samples cleaned of URP parts and 4 stray EmptyPrefab objects (10 files, YAML edit).
Commits: see `git log --grep "^28:"` in the library.
Checked:
- Compile warnings on 6000.7.0f1: TEST-like scan. 0 from Scene/Transitions/Save (40 assemblies). Evidence: Bee `tundra.log.json` holds only 7 x UAC0009 (Game Management).
- Sample guard: `LibrarySamplesReferenceOnlyTheLibraryTests` 192/193 on 6.7; the 1 fail is the test project's re-saved copy of the Settings sample (restored).
Not checked: UNVERIFIED - Scene/Save EditMode + PlayMode suites, samples in Play with keyboard + gamepad, toolbar picker port. Steps in PROGRESS.md Handover.
Surprises: the 4 removed EmptyPrefab objects each had a SavableBridge + SaveTransform; nothing referenced them. Sample scenes now have no URP camera/light data, so a URP project adds it again in memory when the scene renders (same as the scene system samples).
Decided without you: YAML edit instead of a 6.7 re-save, so 6.3 opens the files unchanged and no 6.7-only fields land in them.

## Builder 2
Built: scene picker toolbar button now shows on Unity 6.7 (`f8526991`); 2 empty Unity 7 placeholders deleted.
Checked: compile 6.7 clean (0 warnings, DLL newer than source). LOOK setup Done page shows the button: `Wayfinder/tickets/28-stills/setup-done-6-7.png`. EditMode tests: PROGRESS.md "Handover 2".
Not checked: UNVERIFIED Scene System page button row (needs a set-up project); 1 new-looking failure `PlaceScenesOf_NewScenesGoToAddressables...`; PlayMode sample tests; samples with keyboard + gamepad; step 9 BUILD (scripts ready in GmStrangerTest `Assets/Ticket28`, NOT RUN). Steps in PROGRESS.md.
Surprises: on 6.7 the setup window's last page and the Scene System page now show a button instead of the "right-click the toolbar" tip (same as Unity 7). 6.3 unchanged.
Decided without you: deleted the empty `#if UNITY_7000_0_OR_NEWER` placeholder blocks (they held only a comment).

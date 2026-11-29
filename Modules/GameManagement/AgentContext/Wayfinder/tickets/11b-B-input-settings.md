# 11b-B Input, settings, undo and speed (stage B)

Type: implement (stage 2 of mega ticket 11b)      Blocked by: 11b-A-state-machine
Risk: big (input decides what the player can press; saved settings; Editor writes to assets)
Models: builder claude-sonnet-5-5 high · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (owner's rule, 2026-11-29: Sonnet on high; LIMITS.md default for builders is medium)
Budgets (tokens): builder 250000 ≤ BUILDER_CAP · checker 300000 ≤ CHECKER_CAP (2 sessions, CHECKER_MAX_SESSIONS) · orchestrator 100000 ≤ ORCHESTRATOR_CAP · fix reserve 100000 (FIX_RESERVE)
Batches: 2 (added by the orchestrator, 2026-11-29, by the BATCH_MAX_ROWS rule). Batch 1 = rows 1 to 5 (F06, F10, F11, ticket 07, F16). Batch 2 = rows 6 to 10 (F17, F18, F19, F20, F21), continues batch 1 handover, then the Lab Editor checks and the ticket 07 keyboard check go to the checker.
Estimate basis: planner guess, no history: 9 rows at about 15000 each (about 135000), plus the Lab Editor checks (onboarding, settings page, Problems list), one real-input Play check and the ticket 07 keyboard check.

## Read first

- `../../PIPELINE.md` ("Lint", "Commands": Play tests need the Lab in the foreground; "The owner's files"; "Edge-case table": large catalogs).
- `../../Sessions/11b-A-state-machine/HANDOFF.md` ("Repo and editor state", "Traps found").
- `../../Sessions/11a-code-read/FAILURE-SCENARIOS.md`: rows F06, F10, F11, F16, F17, F18, F19, F20, F21. Low rows F28 and F29 stay `OPEN`.
- `../../Sessions/11a-code-read/VERIFY-1.md`: rows F11, F16, F17, F19 and F21 were read, never run.
- Input: `Runtime/Machine/Effects/StateEffectResolver.cs` (`MapsOf`, about line 52); `Runtime/Unity/Input/InputActionAssetSource.cs` (`EnableOnly`, about 34); `Runtime/Requesters/BackRequester.cs` (lines 21 and 43); `Runtime/Requesters/InputToggleRequester.cs` (about 25); `Runtime/Requesters/Shared/StateRequestRules.cs` (`IsGateOpen`, about 73); `Runtime/State/GameCursorController.cs`; `Tools/EditorProbe.cs` (queued keys; the simulated pad does not reach Sample 01's actions, see the hand-off of ticket 10).
- Settings and Problems: `Editor/Problems/StateListEdits.cs` (`Insert(0, ...)` about line 21; lines 32 and 44); `Editor/Problems/StateListValidator.cs` (`RemoveAt(_problem.Slot)` about 94; about 263); `Runtime/Machine/Settings/GameStateCatalog.cs` (`Outranks`, about 19); `Tests/Editor/StateListValidatorTests.cs` (about 160); `Editor/GameManagementSettingsAssets.cs` (about 38); `Runtime/Machine/Settings/GameManagementSettingsSource.cs` (about 33); `Editor/Onboarding/Build/OnboardingStateMaker.cs` (about 38); `Editor/Onboarding/Build/OnboardingBuilder.cs` (about 112, 124, 143).
- Watchdog and inspector: `Runtime/Watchdog/GameWatchdog.cs` (`ReadCursor` about 92; `ReadMaps` 127 to 147); `Runtime/Watchdog/UnityWatchdogWorld.cs` (about 120); `Runtime/Unity/Driver/GameStateDriver.cs` (`Step`, about 115); `Editor/Inspector/StateAssetWatcher.cs` (about 38); `Editor/Settings/GameManagementSettingsProvider.cs` (about 50 and 302); `Editor/Inspector/StateInspectorView.cs` (about 67 and 72).
- Tests that must keep passing: `OnboardingBuilderTests.Find_PrefersTheProjectsSettingsOverAPackageSample`.
- Copied Main Menu prefab in Sample 01 and the library's Samples folder. This stage does not touch Rally.

## Rows and must-haves

1. **F06 (high), one unbound or deleted input action turns every input map off.** Assumed: only valid references count. The problem is named in a Problems row (state and slot). If no reference is valid, the maps stay as they were and one warning is logged. An empty result never means "enable none". Test `F06_...`: a state with one good and one deleted reference enables the good map; a state with only deleted references leaves the maps alone and logs once.
2. **F10 (high), `BackRequester` and `InputToggleRequester` throw in `OnEnable` on a reference with no action.** Fix: read the resolved action null-safely before using it. A warning names the object and says to assign an action, like the null-field warning already there. Test `F10_...`: a reference whose action was removed; enabling the object logs the warning and throws nothing.
3. **F11 (medium), Back and Pause on the same key close both Settings and Pause in one press.** Assumed: one press goes back one step, as the design says (Settings closes, Pause stays). A press handled by a Back in this frame is not used by a toggle in the same frame. Test `F11_...`: Escape bound to a Back requester (Settings) and a Pause toggle; Pause then Settings open; one press leaves only Settings open.
4. **Ticket 07 (S1): arrow keys on a copied Main Menu pick the second button first.** Decide whether it is a bug in the copied menu prefab (no explicit first selection). If it is, set the first selected button in the prefab. The hand-off says yes or no and why. Check: the arrow keys in Sample 01's copied menu select the first button.
5. **F16 (medium), "Add to list" inserts at the top, though the text says bottom.** Assumed: the tooltip, the validator text and the test comment are right. Index 0 is the highest rank (`Outranks`), so the new state goes to the bottom (last index, lowest rank). The builder changes `Insert(0, ...)` to append. Test `F16_...`: a fix on a list of three states adds the state last; the ranks of the others are unchanged.
6. **F17 (medium), fix buttons and edits use a stale index.** Assumed: a fix finds its state by reference (or checks the slot and the state's identity) before it acts, and logs a refusal if the state is gone. The list refreshes at once after an edit, not on the next frame. Test `F17_...`: build a Problems list, remove a state by hand, press the old fix; nothing else is removed and one message says the list changed. Undo: a fix is one undo step (existing behaviour; the test confirms it is not broken).
7. **F18 (medium), two project settings assets: one is chosen by chance.** Assumed: the preloaded asset wins, in the Editor and in builds. If another asset exists, a Problems row names both paths and says which one is used. Editor and build must pick the same asset. Test `F18_...`: two assets; the preloaded one is chosen in both code paths; the Problems row names the other.
8. **F19 (medium), a locked or missing menu state gives Settings an empty parent.** Assumed: the onboarding builder refuses the step with one message that names the missing state and how to fix it (add it to the list, or untick the parent). Null never goes into `Parents`. Test `F19_...`: a missing Pause state; the builder refuses and creates no half-made asset.
9. **F20 (medium), the watchdog allocates strings and arrays every frame.** Assumed: the watchdog compares values without building text on a matching frame. Text (`Observed`, `Wanted`, the maps and cursor descriptions) is built only when a warning fires. Test `F20_...`: a fake world with matching effects; run 600 steps; the text builder is called zero times. A second test: a mismatch builds the text once per episode.
10. **F21 (medium), the settings page and inspector build a `SerializedObject` per state on every rebuild, and rebuild on every project change.** Assumed: one asset watcher per page, rebuilt only when the state list changes. Serialized objects are disposed. Test (Editor) `F21_...`: a 100-state catalog; save an asset 20 times; the watchers created stay at one and no serialized object is left undisposed.
11. Each row is fixed with its test seen failing first. Test names start with the row Id.
12. Existing module tests pass with no change of meaning. `Find_PrefersTheProjectsSettingsOverAPackageSample` still passes.
13. The owner's untracked `Assets/GameManagement/` is not changed. Its hashes before and after go in `CHECKS.md`.
14. Low rows stay `OPEN`: F28 (the overlay in Development Builds; a note for ticket 11e) and F29 (Editor messages; a note for ticket 11e).

## Checks (builder once each; the verifier repeats them thoroughly)

- Sample 01 in the Lab Play mode, with keys: Pause opens and closes on Escape; Settings opens from Pause and Back closes it. Record the input column as "keys (queued through EditorProbe)" or "real", whichever was used.
- Row 4: the arrow keys in the copied menu select the first button (Play check).
- Row 6 (Editor): in the Lab, open the Problems list, remove a state, press a fix from before the removal, then Undo. Note the result in `CHECKS.md` and take one still of the list.
- Rows 5, 7 and 8 (Editor): the onboarding window's "Add Pause" fix and the settings page list, checked by eye; stills go in the session folder.
- Row 10 (Editor): open the settings page with a 100-state catalog (a test asset set, outside the owner's files) and drag one state; the page stays responsive. One still.
- Row 9 (Play): Sample 01 with the watchdog on; no warning in the normal flow.
- Physical gamepad checks are `NOT POSSIBLE UNATTENDED` (PIPELINE.md, "Unattended limits") and go to ticket 11h.

## Done and verified

- Rows F06, F10, F11, F16, F17, F18, F19, F20, F21 read `FIXED <commit>`; row 4 has a decision in the hand-off. The verifier re-runs the F11, F16, F17 and F20 tests against the parent commit and sees each one fail.
- Module EditMode tests in the Lab pass, or every failure is `KNOWN`. Lint clean on the changed files.
- Clean compile in the Lab (Unity 7) and in Rally (Unity 6.3), because runtime code changed.
- The hand-off `Sessions/11b-B-input-settings/HANDOFF.md` has: the row 4 decision; the owner-file hashes; the low rows still `OPEN`.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests Modules/GameManagement/Samples

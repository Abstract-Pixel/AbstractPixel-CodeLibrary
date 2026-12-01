You are the fix builder for ticket A3 (mega A, stage A3; the one bug round). Model: Sonnet high (public renames that touch saved data).
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A3-api-trim.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`), then `Sessions/A3/BUG-LIST.md` and `Sessions/A3/CHECK-REPORT.md` (row 8 section).
Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A3/`. Notes: `BUILD-NOTES-fix.md`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs.
- Warnings (owner, 2026-12-01): follow PIPELINE.md Save rule 6, "Warnings, fixed as you go": fix warnings in the scripts you write or edit; no extra files; list any you leave, with the reason.

## Decided by the orchestrator (the owner's novice rule beats keeping names; record these under "Decided without you")
- BUG-1: one plain name per thing, and "game profile" everywhere instead of "slot" in public names.
  - Rename the save file class `SaveFiles.GameProfile` to `SaveFiles.GameProfileData` (the handle class `GameProfile` keeps its name).
  - Public "slot" names: `GameProfile.SlotNumber` -> `GameProfile.ProfileNumber`, `GameProfileList.Get(slotNumber)` parameter -> `profileNumber` (owner: as specific as possible), `MonoSaveActions.OpenSlot` -> `OpenGameProfile` (keep the old method as `[Obsolete("Use OpenGameProfile")]` only if a sample scene's UnityEvent calls it by name; otherwise rename the persistent call in the scene too).
  - Saved data must not change: JSON keys stay as they are (`GameProfileManifest.SlotNumber` is a saved field; keep it or keep its key with `[JsonProperty("SlotNumber")]`), and the file name on disk must not change if it comes from the class name. Use `[MovedFrom]` / `FormerlySerializedAs` where Unity serializes the type or field.
  - Add a test: a save written under the old names (a fixed JSON text in the test) loads with the right values after the rename.
- BUG-2: `SaveFileReference` keeps only `To<TFile>()` as the public way in; make the string constructor internal (the inspector field still works through serialization). Fix callers.
- BUG-3: new config assets default to `AutoSetUp` (the field initializer; the Lab's existing config asset keeps its saved value, do not edit it). Also: when game code saves while no game profile is open, log one error that names the setting and the menu path to it (error pattern: what, where, how to fix). Test it.
- BUG-4: remove the stray test-made objects from `Samples/03 Save Slots And Continue/Save Slots And Continue.unity` and `Samples/08 ScriptableObject/ScriptableObject.unity`, then find the test (`SavableBridgeAdderTests`) that leaves objects in an open scene and make it clean up (never weaken what it checks).
- BUG-5 is NOT in scope (follow-up).
- Update README, XML summaries, docs pages and samples for every renamed name. Fix the ticket/test text note: `SaveStorage` is 5 methods (row 1), not 4.

## Done when
Compile clean; `lint_gm.sh --module SaveSystem --all` returns 0; save EditMode assembly all pass (run it in the background into a file, it can pass 10 minutes); the Settings module still compiles; one library commit `A3: fix round: ...` staged by path. Do not push.

Forget anything from earlier conversations in this session: this is a new task.

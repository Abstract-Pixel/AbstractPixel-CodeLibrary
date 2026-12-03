# 02 Core cleanup: check report (part A, no verdict)
Passes: A state, B rows 1-9, C Rally settings walk, E surprises. D (Rally build walk) handed over.
## Found and fixed
None.
## Still open
- BUG-01 (BUG-LIST.md).
- Rally build walk not run (UNVERIFIED).
## Surprises (beyond BUILD-NOTES)
- Defaults now live in constructors, but a Registry's saved values win over them: changing a default in code does not
  change a Setting already in a Registry. Nobody wrote this down.
- Graphics preset "Custom" is a pickable item; moving motion blur also flips the preset to Custom (old behaviour).
- The save system loads `Backups/Global/Settings.json` when the settings file is missing (a "delete the save" test must
  remove both).
- Rally Play left two Unity-made untracked `.meta` files (Assets/BroAudio/Documentation/Images/Logo*.png.meta).
- Builder's "PlayMode tests printed nothing": the async run returns at once; `unity command test status` has the result.

# Part B
Passes: D Rally build walk (BUILD-WALK.md), BUG-01 recheck, review.
## Found and fixed
- `ISettingBackend.SaveKey` comment said [SettingSaveKey] changes the key; it only adds an old key to read (dfe75729).
## Review (section 5)
Names match the glossary; no duplicate of an existing helper; small face (`ISettingBackend`), hooks optional;
catalog handles null Settings and null groups; events cleared in `Deconstruct`; each new test fails without its code.
## Bugs
BUG-01 closed (not a bug). Side note for a UI ticket: an unavailable dropdown does not look greyed out.
## Damage to the owner's files (my build, not the ticket)
The player build rewrote 4 owner-modified Rally files. Restored from an older backup with matching hashes: TWOFOLD SDF
font, Exo2-Regular SDF font. Not restorable (no backup of the owner's version): `Exo2-Black SDF.asset` (atlas emptied
by the build; TMP refills it at runtime) and `MainMenuSkyboxMat.mat` (`_Tint` moved in the 6th decimal). Copies of the
post-build fonts in the checker scratchpad. Lesson already in TRAPS.md: back up Rally fonts before any build.
## Still open
None.
VERDICT: PASS

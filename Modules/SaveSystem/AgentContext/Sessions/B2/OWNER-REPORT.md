# B2 report: Rally's v1 to v2 save converter

B2 is done and checked. When Rally starts on a computer that has old v1 saves, it now converts them to v2 once, keeps a
full copy of the originals, and the player sees their progress as before. B3 was not started, as you asked.

## What was done
- **Library hook** (library `main` 880cadce): a new event, `SaveEventBus.OnSaveSystemStarted`. It fires once, after the
  save system starts and before any game profile opens. A game needs it because the library clears every other listener
  at start, so before this there was no moment to import old files. Two tests, and the API docs page lists it.
- **Rally converter** (Rally `game-management-rework` f69e8140d, fix 1daf52f1b): three scripts in
  `Assets/[1]Project/ProjectServices/SaveSystem/V1Converter/`, 10 EditMode tests, test files trimmed from your real v1 save.
  1. On first start it finds the v1 files (`GameSaves/...` and `Global/...`).
  2. It copies them whole to `Backups/v1-original/`.
  3. It writes the v2 files into a new game profile and opens it.
  4. It writes a marker file `v1-converted.txt`, and logs one line: what was converted and where the backup is.
- **Checker fixes** (1daf52f1b, one file, 23 lines):
  1. The converted profile file had the wrong name inside it ("GameProfileData" instead of "GameProfile") and no profile ID.
  2. If the marker file was deleted, a second start converted again: it made a second profile and rewrote Settings with
     no backup. Now it does nothing when a game profile file already exists.
- Library `main` pushed (81e4108d, with the run notes). Lab pointer committed (6f3d3dd). Rally commits **not pushed**
  (they stay on `game-management-rework` until B4).

## What was verified, and how
- Lab save tests: `unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly`
  -> 471 of 471 pass.
- Rally tests: `unity command run_tests --mode editor --filter Assembly-CSharp-Editor --filter_type assembly` -> 192 of
  202 pass. The 10 failures are the old `RunTimeRulesTests` (they still expect the level 1 rank times from before your
  2026-11-09 balancing); not save related. The converter tests: 10 of 10.
- Rows 1-5 (tests): each of the six data kinds converts with every value equal (progress, ghosts, leaderboard,
  achievements, settings, input); runs only once; originals copied whole; one unreadable file is skipped and named in
  the message while the rest convert; no v1 files means nothing happens and nothing is logged.
- Row 6 (Play, done twice, by the builder and again by the checker):
  1. New backup of your real save with hashes; real save moved aside; a copy put in its place.
  2. Play. Log: "Converted 4 v1 save files to v2 (0 unreadable)".
  3. Level select shows Stage 2 open, Level 8 best 00:35.1 with S rank, same as v1 (stills `b2-04-level-select.png`,
     `check-01-level-select.png`). My Runs board shows the run (`b2-05-boards.png`).
  4. Settings and the Level 7 ghost read in Play equal the v1 file.
  5. Second Play: the converter does nothing; still one profile; 12 achievements.
  6. Real save put back: 6 of 6 hashes match (`check-real-save-after-restore.txt`).
- `SteamWriteGuard.cs` and `RallyGameStateCatalog.asset`: unchanged by B2 (git diff).

## Not verified, or weaker than the ticket asked
- Input bindings in Play: your real save has no `Input.json`, so input is checked only by a test with a hand-made file.
- Ghosts and settings were not checked by playing a ghost race or opening the settings menu: they were read in code.
- Not checked in a development player build. That is B3's job.
- "Old folders untouched" holds for `GameSaves/` and most `Global/` files. But `Global/Input.json` and
  `Global/Achievements.json` have the same path in v1 and v2, so those two are overwritten in place, after the backup copy.
- The v1 profile's creation date and last scene are not carried over (the v2 profile is new).

## Decisions I made for you
All are in `DECISIONS-FOR-OWNER.md` next to this file (choice / other option / why). The main ones:
- One small library event instead of a bigger "importer" system: least code, any game can use it.
- Did not use the A2 upgrade chain: it only reaches files at the same path, and most v1 files live elsewhere.
- v1 data goes into a new game profile, so the library numbers it itself.
- Only the one v1 profile Rally ever had is converted. Any others stay in the backup.
- The checker ran on the Opus medium session after clearing it, because the app refused to start a new Sonnet high session
  (Remote Control was on). The cleared session had no memory of building B2.
- The checker's second guard: skip when a game profile file already exists.
- Play mode rewrote your three Exo2 fonts and the main menu skybox tint again; they were already changed the same way
  before, so I left them (your files).

## Needs your input when you are back
1. **Your real save data is now in the library repo.** I committed the B1 session folder, which holds a backup copy of
   your real v1 save (`Sessions/B1/save-backup-b2-20261201-223351/`), and pushed it with library `main` 81e4108d. It is game
   progress, no passwords. If the library repo is public and you don't want that, it needs a history rewrite to remove:
   I did not do that while you were away.
2. The Lab has a new untracked `Assets/_Recovery/` folder: Unity's scene backup, made when the B2 builder force-closed the
   Lab Editor while it was stuck on a "Scenes Have Been Modified" dialog (sample scene "Save A Field"). Delete it, or
   keep it if you had scene edits there.
3. Confirm or reverse: Input and Achievements v1 files are overwritten in place (a full copy is in `Backups/v1-original/`).
4. Rally test failures: 10 `RunTimeRulesTests` still expect the old rank times. Update the test or the times.
5. Say go for B3 (development build check) when you want it.

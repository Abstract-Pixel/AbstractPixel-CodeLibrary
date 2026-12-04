# 09 Create Settings, Game Copy, Fill Rows and the game management hook

Type: implement      Blocked by: 08b
Risk: big (touches game management's onboarding; makes assets in a game's project)
Models: builder claude-sonnet-5-5, high · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 260000 ≤ BUILDER_CAP · checker 250000 ≤ CHECKER_CAP (1 session) · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve 100000
Estimate basis: an asset-copy builder like game management's onboarding builder, one inspector button, a small
interface in Core.Editor, a cold setup in a scratch project.
Usage guide: about 24% of a 5-hour window.

## Read first

- `AC/DESIGN.md` sections 9, 10 and 11, `AC/DECISIONS.md` Q16, Q37, Q40.
- Game management's onboarding builder: `LIB/Modules/GameManagement/Editor/Onboarding/Build/OnboardingBuilder.cs`
  (lines 160-190: the Settings screen copy), `OnboardingMenuInfo.cs` (`LibrarySettingsPrefabPath`), `OnboardingMenuPrefab.cs`
  (`WireSettingsMenu`), and its placeholder `LIB/Modules/GameManagement/Runtime/MenuPrefabs/Settings Menu.prefab`.
- `Runtime/Prefabs/` (menu, Rows, description panel), `Runtime/UI/`.
- `AC/PIPELINE.md` "Branches": game management code changes also go on `game-management-rework`, then `main`.

## Must-haves

1. **Create Settings** (button on the Settings Page when there is no Registry): asks for a folder, then makes the
   Game Copy there: a Registry copied from the Template, the plain menu, the Rows (slider for float and int, dropdown,
   toggle), the description panel. Copies point at each other (the menu's Row slots hold the copied Rows). It adds
   the Registry to Preloaded Assets. Records Undo; a second press does not duplicate.
2. An int slider Row works (whole numbers) for `IntSliderSetting`.
2b. **Menu prefab shape** (DESIGN.md 11.1): the root stays on and holds one child, `Content`, with everything visible
   (tabs, Rows, description panel, Back and Reset buttons). `Content` carries Core's `AutoSpatialNavigation`, so the
   first Row is selected when it turns on. The menu has one Row slot per Row type. **No open/close script and no new
   open/close component** (Q37): a game without game management switches `Content` on and off itself.
3. **Fill Rows:** an inspector button on each tab panel of the menu makes one Row per Enabled Setting of that
   Category, using the Row prefabs in the menu copy's Row slots, in Registry order, with navigation
   rebuilt. Running it again adds only missing Rows and never removes the developer's own.
4. **Game management hook, no reference either way:** a small editor interface in `Core.Editor` ("can make a
   Settings screen into a folder, returns the menu prefab"). Settings implements it with Create Settings. Game
   management's onboarding step 4 uses an implementation when one exists (found by `TypeCache`), else copies its
   placeholder as today, then wires the Back button as today. Game management's onboarding tests still pass.
5. A cold setup works: in a scratch project (outside every repo) with the library, following DESIGN.md section 10
   from step 1, a working settings menu with Rows for every Category is reached without editing any script, opened
   and closed by `GameObject.SetActive` entries in On Click lists (the standalone path, DESIGN.md 11.2).
6. The hand-over path (DESIGN.md 11.3) works once in the scratch project: game management's onboarding with "use my
   own menu" on the menu copy shows the right part (`Content`). Record each manual step it needed; do not change
   game management's own-menu path (its gaps are the owner's call, map "Not yet specified").

## Two onboardings, no clash (owner, 2026-12-04)
There are two onboardings. **Settings onboarding** (Create Settings on the Settings Page) copies the Settings menu,
Rows and Registry into the game; it never makes a game management state. **Game management onboarding** ("add a
Settings menu for Start and Pause") copies the Settings module's menu through the ticket-09 hook and makes it a
sub-state (ticket 09b). Either can run first:
7. Settings first, then game management: game management finds the existing Game Copy (through the hook) and asks
   "Use your existing Settings menu as the Settings sub-state?" instead of making a second copy.
8. Game management first, then Settings: Create Settings finds the copy game management made and says so ("Settings
   is already set up, by game management onboarding: <path>"), offering Select, never a duplicate.
9. Each window says in one plain line what it did and what the other one will still do. TEST + PLAY both orders in a
   scratch project; owner clip of both orders once they work (checked frames first).

## Done and verified

- Tests pass (Settings and game management EditMode), lint clean, Lab and Rally compile clean.
- Scratch project: DESIGN.md section 10 steps 1-9 done; stills of the Settings Page, the menu in Play mode, and the
  game management onboarding result with the real settings menu. Scratch project deleted after.
- Rally untouched except what this ticket names (git status).

## Stale if

LIB/Modules/Settings/Editor LIB/Modules/Settings/Runtime/Prefabs LIB/Modules/Settings/Runtime/UI LIB/Modules/GameManagement/Editor/Onboarding LIB/Core/Editor

## From ticket NN

## From planning 2026-12-03 (owner's settings ease-of-use plan)

- Create Settings is the button on card 1 of the approved page (`AC/SETTINGS-PAGE-STYLE.md`); Fill Rows on every tab
  is also a button on card 5. Wire both; their look is in the style file.
- The menu copy carries `AutoSpatialNavigation` on `Content` (already row 2b), so a new menu works with keyboard and
  controller from the start. Fill Rows rebuilds navigation after adding Rows. Ticket 17 then fixes and proves it.
- Save system v2 only: the old v1 branch rule is gone (DECISIONS round 6). Code goes on library `main`.
- Owner's three priorities in every review: beginner-readable names; easy to use; stable.

## From ticket 08b
- Checker: a Setting whose class was deleted (null in the Registry) gets no row on the Settings Page and no warning, so a developer cannot see or remove it (`SettingsListCard.AddRowsOfGroup` skips null). Show a "Missing script" row with Remove, like the Preset table does.
- Checker: 08a row 6b (tick box and ≡ drag with the real OS mouse in Rally) and a real-mouse Add Setting / Remove / Undo run are still owner items: a Windows Firewall prompt covered the screen during 08b's check.

## Ultra quality level (owner, 2026-12-05)
- Create Settings (the Settings onboarding) checks for an "Ultra" Unity quality level and, if missing, adds it with `UltraQualityLevel.AddWhereMissing` and says so on its last page. Game management's setup must NOT ask or add Ultra (owner: it belongs to Settings onboarding). PLAY: fresh GmStrangerTest, run Create Settings, Quality shows Ultra, last page names it.

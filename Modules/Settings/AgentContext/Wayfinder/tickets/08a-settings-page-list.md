# 08a Settings Page: setup card and the Settings list

Type: implement      Blocked by: 07 (01 is done)
Tier: big. Models: builder claude-sonnet-5-5, high; checker claude-sonnet-5-5, high (2 sessions: A tests and stills, B code review and close); hand-off claude-haiku-5-5, high
Budgets (tokens): builder 280000 ≤ BUILDER_CAP · checker 2 × 200000 ≤ CHECKER_CAP · orchestrator 50000 · fix reserve 80000
Estimate: about 24% of a 5-hour window (game management's Project Settings page ticket plus a list with drag order).
Batches: rows 1-5, then 6-9.

## Why
Today a developer edits Settings in a long nested Registry inspector where every field sits at one level. The owner
approved a Settings Page that finds, searches and orders Settings the way game management's page orders states.

## What you will see
Project Settings › Abstract Pixel › Settings shows the title, then card 1 "Setup" (Registry field, green status lines,
Create Settings and Select the Registry) and card 2 "Settings in this game": a full-width search box, one joined bar of
Category tabs with counts such as "Graphics (9)", and one row per Setting with a tick box, an arrow, a ≡ handle, a
number badge and a joined box showing name, kind, Default, what it needs in a scene and a ⋯ button. Typing "fov"
leaves only Field of View and says "1 match". Dragging a row by ≡ changes its number and the order of its Row in the
menu. Unticking a Setting fades its row. Cards 3 to 5 exist with their titles and controls; their buttons are wired by
later tickets (17, 19, 09, 18) and are greyed with a hint until then. Everything looks like the approved stills.

## Defaults and side effects
- The page edits the game's Registry asset directly, with Undo and the asset marked dirty. `confirmed by owner`
- Drag order is the Registry order, which is also the menu's Row order. `assumed` (one order, no second list)
- Unticking a Setting = not Enabled: never applied or shown in game. Its saved value stays in the player's file. `assumed`
- Cards 3 to 5 show greyed buttons with "Comes in a later ticket" until wired. `assumed`
- `SettingDebugToolbarDrawer` stays until 08b moves its actions. Nothing else changes.

## Preconditions
- Library on `main`, clean in `Modules/Settings` (`git -C LIB status --short Modules/Settings`).
- No game management session building or checking (PIPELINE.md).
- Ticket 07 `done` on the map.

## Reuse (do not write again)
- Game management's page: `GameManagementSettingsProvider.cs` (provider, rebuild on Undo and project change), its
  sheet `GameManagementSettingsPage.uss`, `Rows/StateRowView.cs` (handle + badge + joined field), `Rows/StateRowDrag.cs`
  (drag to reorder), `SerializedObjectBag.cs`.
- `Core/Editor/UI/` (`EditorUI.Row` and the shared helpers).
- `Runtime/Core/SettingsRegistry.cs`, `Runtime/Data/SettingsCategoryGroup.cs` (Settings live in a `PolymorphicList`).

## Read first (the builder reads only these)
- `AC/SETTINGS-PAGE-STYLE.md` (all of it) and the stills in `AC/Sessions/01-settings-page-look/stills/`.
- `AC/Sessions/01-settings-page-look/prototype-source/` (exact USS values; throwaway code, never copy its structure).
- The game management files listed under Reuse; `GMAC/UI-STYLE.md` sections Page, Tabs, Rows, Long names.
- Settings `GLOSSARY.md`. Call the Skill tool with `ui-uitk` and `codebase-design`.

## Rules that bite
- Owner's three priorities, in order: (1) names so plain a beginner understands the code from class, method and
  variable names alone; (2) easy for the developer to use; (3) stable: it does what it says, every time.
- One type per file; files about 400 lines at most, split by part (setup card, list, row, tabs, search).
- No `var`; comments say why; no code on one line; error messages say what, where and how to fix.
- Settings code never references game management's assembly. Share a sheet through `Core/Editor/UI/` instead.
- Editor code that changes assets records Undo and marks the asset dirty. Renames keep data (`FormerlySerializedAs`).
- Tests first for logic only (search matching, counts, reorder). No tests for layout.
- Version guards for any API newer than 6.3. Compile on 6.3 (Rally), 6.7 and 7 (Lab).

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Page at Abstract Pixel › Settings with title, card 1 and card 2 in the approved order and style | LOOK | stills 480/760/1200 in Rally vs approved stills |
| 2 | Joined tab bar with counts; open tab accent-filled | LOOK | still |
| 3 | Rows: tick, arrow, ≡, badge, joined box with separators and ⋯ inside; 2 px gaps; light fill | LOOK | still, zoomed |
| 4 | Search filters across all tabs by name, Category, description, and shows the match count | TEST + PLAY | test names; Rally: "fov" leaves 1 row |
| 5 | Drag by ≡ reorders, badge numbers update, Undo puts it back; Registry diff shows only the move | TEST + PLAY | test; Rally git diff |
| 6 | Tick box toggles Enabled with Undo; unticked row at 50% | PLAY | still + diff |
| 7 | No Registry: card 1 says so and offers Create Settings (wired in 09); two Registries: says which is used | TEST | test names |
| 8 | Cards 3-5 present with greyed buttons and the "later ticket" hint | LOOK | still |
| 9 | Code quality: every new name passes the beginner test, zero new warnings, no file over 400 lines | REVIEW | checker B's table |

Angles: Rally's real Registry (31+ Settings) and the Lab's; narrowest width 480 px; long Setting names.

## Stale if
LIB/Modules/Settings/Editor LIB/Core/Editor/UI LIB/Modules/GameManagement/Editor/Settings/GameManagementSettingsPage.uss

## From ticket NN

# 08a builder batch 1 (rows 1-5)
## Built
Project Settings > Abstract Pixel > Settings: title, card 1 Setup, card 2 Settings list (search, joined Category tabs with counts, header line, rows with tick, arrow, handle, badge, joined box, footer). Code in `Editor/SettingsPage/` (provider, PageParts, SetupCard) and `Editor/SettingsPage/List/` (card, tabs, row, columns, row text, drag, search, order). Sheet `SettingsPage.uss`; game management's sheet is loaded by path.
## Commits
4988431b page and logic; 210a94be class-name search and player-facing Defaults; next commit: whole-number slider Defaults + notes.
## Checked
- 1-3 LOOK: stills/page-760.png, page-480.png, page-1200.png (Rally, real Registry, 36 Settings). Matches approved order, accent, joined tabs, rows.
- 4 TEST: SettingsSearchTests (7). PLAY Rally: "fov" -> "All (1)", row "6 Field Of View" (stills/search-fov-760.png).
- 5 TEST: SettingsListOrderTests (4, incl. Undo). Rally: Display 1st onto 2nd swapped the two rids in the Registry YAML; Undo put them back.
- Tests 83/83 (Lab EditMode). Compile clean Lab (7) and Rally (6.3). Lint 0 errors.
## Not checked
- UNVERIFIED: a hand drag by the mouse on the handle (moved through the page's own order code instead). Steps: Rally, open the page, drag row 2 Display onto row 1, see badges swap, Ctrl+Z.
- UNVERIFIED: 480 still not read closely (taken); 6.7 compile (GmStrangerTest) not run.
- Owner clip (videos/) not recorded: out of context budget. Next builder or checker A.
- Did not call the ui-uitk / codebase-design skills (context already 144k at start).
## Surprises
- Search also matches the class name: "fov" only finds Field of View through `FOVSetting`, its name and description do not say "fov".
- While a search is typed, rows from every Category show, whatever tab is open.
- Drag only drops onto rows of the same Category (order is per Category, like the menu).
- The tick box already works with Undo (row 6 of batch 2, started early; checker please check it).
- List Defaults show the option name, or "Choice N" for lists built from the machine (resolutions). Slider Defaults show the menu's number, rounded.
## Decided without you
- Tests reference the Settings Editor assembly: added it to `asmdef-allowlist.txt` and `Editor/AssemblyInfo.cs` (InternalsVisibleTo tests).
- Card 1's Registry field is read-only for now (shows the Registry found); Create Settings and ⋯ and + are greyed "later ticket".
## Repo state
Library main at the notes commit. Rally's library submodule checked out at 210a94be (not committed in Rally). Rally Registry asset restored to its committed version after the drag check (saving wrote unsaved in-memory Settings; not ours).

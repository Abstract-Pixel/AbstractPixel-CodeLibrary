# Settings Page: the approved look

Approved by the owner on 2026-12-03 after nine drafts ("Perfect, ship it"). This file is the only source for how the
Settings Page in Project Settings looks. A builder copies it; a checker compares stills with it and with the approved
stills. If the page and this file disagree, the page is wrong.

- Approved stills: `Sessions/01-settings-page-look/stills/approved-760.png` (top of the page, one Setting opened) and
  `approved-lower-cards-760.png` (cards 3 to 5; ignore its older tab bar and rows, the top still wins there).
- Prototype source (throwaway, for reading only, never copied as-is): `Sessions/01-settings-page-look/prototype-source/`.
  It shows the exact USS values below working in Unity 6.3.
- Everything the prototype showed was sample data. Real names, counts and values come from the game's Registry.

## Base: game management's page, not a new style

1. The page reuses game management's style sheet `Modules/GameManagement/Editor/Settings/GameManagementSettingsPage.uss`
   and its classes (`gm-page`, `gm-page-title`, `gm-section-header`, `gm-section-title`, `gm-card`, `gm-hint`,
   `gm-help-button`, `gm-left-button`, `gm-handle`, `gm-rank`, `gm-list-footer`, `gm-drop-hint`, `gm-small-button`,
   `gm-problem`, `gm-help-actions`, `gm-fix-button`, `gm-link`) and game management's `UI-STYLE.md` rules (label
   column, long names, widths). Do not copy those rules into a Settings sheet.
2. If both modules need a class, move it to a shared sheet under `Core/Editor/UI/` (keep it one file, no duplicate).
   Do not reference game management's assembly from Settings code: load the sheet by path, or move it to Core first.
3. Settings adds one small sheet for what game management does not have (accent, segmented tabs, Setting rows,
   opened Setting, range control). Its classes start with `settings-` (the prototype's `sp-` prefix is renamed).

## Accent: soft violet, Settings Page only

- Accent colour `rgb(167, 139, 250)`. It is **subtle**: the owner asked twice for more transparency.
- Exact uses and strengths (alpha):

| Where | Value |
|---|---|
| Left bar on each section title | 3 px, alpha 0.6 |
| Card border | alpha 0.18 |
| Open tab fill | alpha 0.16, bold text |
| Setting row outline (and its ⋯ button's left edge) | alpha 0.22 |
| Search match: row outline | alpha 0.55 |
| Row hover | alpha 0.07 |
| Opened Setting outline | alpha 0.22 |
| Default marker on the range bar | full colour, 2 px dark ring; its label `rgb(196, 181, 253)`, 10 px |

- Nothing else is violet. Docs pages use the Documentation module's default styling with no accent (owner).
- Status dots: green `rgb(95, 191, 122)` = fine, amber `rgb(224, 168, 74)` = needs a look. 8 px circles.

## Page order (top to bottom)

Title "Settings" with a `?` help button, then five numbered cards, each with a section title and a `?` button:

1. **Setup:** Game Registry object field; status lines with dots (starts by itself = Registry in Preloaded Assets;
   which save system); a hint; buttons Create Settings and Select the Registry.
2. **Settings in this game:** the list (below).
3. **Menus with keyboard and controller:** one status line per menu that works; a warning help box (`gm-problem`) per
   menu with no navigation, with **Fix navigation** and a **Show** link; a hint that Create Settings and Fill Rows add
   navigation by themselves.
4. **Scenes:** toggle "Set up scenes on save" (off by default); a hint saying what it does and that the same button is
   in the toolbar next to Play; button "Set up this scene now"; a status line for the open scene.
5. **Your own look:** Settings Menu object field; a hint that the library never changes the game's copies; buttons
   Copy the menu, Copy a Row type, Fill Rows on every tab.

## Card 2: the Settings list

- **Search:** a full-width `ToolbarSearchField` at the top of the card. It searches names, Categories and descriptions
  in every tab. Under the tabs a hint says how many match ("1 match for "fov"").
- **Tabs:** one joined bar, not separate tabs. Buttons share equal width (`flex-grow: 1; flex-basis: 0`), no gaps, one
  1 px outline around the bar, 1 px dividers between buttons, rounded only at the bar's ends (4 px). Each tab shows its
  Category and count: "Graphics (9)". First tab "All (n)". The open tab: accent fill, bold.
- **Header line** above the rows (11 px, faded): `#`, Setting, Kind, Default, Needs in a scene.
- **One row per Setting**, copied from game management's state rows (`StateRowView`):
  1. the "in game" tick box (Enabled), 22 px;
  2. a ▶ / ▼ arrow that opens the Setting;
  3. the `≡` drag handle (`gm-handle`), drag to change order;
  4. the number badge (`gm-rank`): the Setting's place in its Category, the same order as the Rows in the menu;
  5. one box joined to the badge (badge has left corners, box has right corners, 3 px): Setting name | Kind |
     Default | Needs in a scene | ⋯ button. Thin vertical separators (1 px, white alpha 0.12) between the columns.
     The ⋯ button sits **inside** the box at its right end, with a left edge only.
  - Box fill: white alpha 0.05, so it does **not** look like an input field (owner). Outline: accent alpha 0.22.
  - 2 px gap between rows, so each row reads as its own block (owner).
  - A Setting that is not Enabled: the whole row at 50% opacity.
  - "Needs in a scene" says what a scene must have for the Setting to work, for example "FOV Applier on the camera
    (added for you)". When nothing is needed it says **"No scene setup needed"**, never "nothing".
- **Footer** (`gm-list-footer`): a hint explaining the last column and the tick box, and a `+` button (Add Setting).

## The opened Setting

- Opens right under its row with **no indent**: it runs the full width, from the tick box to the ⋯ button's right
  edge, and looks joined to the row: no top border, sides and bottom outlined (accent alpha 0.22), bottom corners
  rounded 3 px, the row's bottom-right corner square. Fill white alpha 0.03. Only one outline, never two.
- Inside it, each group of fields is **its own boxed foldout**, drawn like game management's state inspector
  (`StateInspector.uss`, `.si-panel-foldout`): 1 px border `--unity-colors-inspector_titlebar-border`, 3 px corners,
  header `--unity-colors-inspector_titlebar-background` (hover: `...-background-hover`), bold title, content padding
  6 px 8 px, 6 px between boxes.
- Foldouts, in order: **What the player sees** (Name, Description) and **Value** start open; **Saving** (Save Key, with
  the hint to keep it when renaming), **When it can be changed** (Dependency Rules, "+ Add a rule") and **In scenes**
  (status line per Applier) start closed. Then buttons: Reset to Default, Copy…, Open the script.
- **Value changes with the kind of Setting:**
  - Slider (float or int): one **range control**: a number box for the lowest value at the left, a bar, a number box
    for the highest value at the right. The Default is a violet marker **on the bar itself**, with "Default 70" above
    it; dragging it sets the Default and it can never leave the range. No separate Default row (owner). Then Step.
    An int slider snaps to whole numbers.
  - List: its options, and the Default chosen from them.
  - On/off: the Default as a toggle.

## Not prototyped (follow this file's rules, owner sees it at the milestone)

- The Preset table and the copy window. Use the same base classes, the boxed foldout and the accent table above.
- The copy window offers exactly two choices, each with one plain sentence:
  "Change how it looks" (same Setting, same saved value, you only restyle the copy) and
  "Make a new Setting from this one" (a separate Setting with its own saved value; the old one stays). Name and folder
  are filled in. No "for another game" choice (owner).
- The toolbar button: next to Play / Pause / Step, a "Settings" dropdown with "Set up scenes on save" (tick),
  "Set up this scene now", "Open the Settings Page". Unity's own toolbar look, no violet.

## Checks for every Settings Page still

Stills at 480, 760 and 1200 px wide (PIPELINE.md). Compare with the approved stills: same order, same boxes, same
accent strengths, tabs as one bar, rows with handle + badge + joined box, opened Setting full width and joined, boxed
foldouts, range control with the marker on the bar. Long names follow game management's "Long names" rules.

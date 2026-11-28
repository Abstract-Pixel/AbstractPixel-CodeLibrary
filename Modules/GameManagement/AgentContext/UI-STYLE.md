# Game Management UI style

The look the owner approved for Game Management editor UI. Every later UI piece (6B onward) follows it unless the
owner changes it. Approved 2026-11-27 in Session 6A on the Project Settings page (stills:
`Sessions/Session6A/stills/`). The source of truth for exact values is the prototype USS in the Lab project:
`Assets/GameManagementUIPrototype/UI/SettingsPage.uss` and `GameManagementPrototype.uss`.

## Page

- Numbered cards (`1. Setup`, `2. States`…), each with a `?` help button on the right of its title.
- One shared label column on the whole page: label width 40%, 110-180 px. Every field starts at the same x.
- The page scrolls only up and down (`ScrollView mode="Vertical"`). Nothing may scroll sideways at 480 px.
- The page-wide field rule (`.gm-page .unity-base-field { margin-top: 2px; flex-grow: 1 }`) must not reach
  in-row fields or foldout toggles. Override with a selector at least as specific (`.gm-page .gm-state-field`).
- Notes under a card start with `NOTE:` in capitals, then the sentence as written.
- Order in the States card: "Check states before a build", then a full-width Catalog field, then 8 px, then the list.

## Tabs

- Tabs keep their own width. Each tab header has a light background (`rgba(255,255,255,0.1)`, top corners 3 px).
  A 4 px page-colour gap separates them. No border line between them.
- A short hint may follow the tabs in the tab bar (muted 11 px text, ellipsized).
  Known issue: at 480 px the tab bar has no room and Unity shows a scroll arrow over the hint.

## List container

- One container, no double border: a shaded box (`rgba(0,0,0,0.12)`) right under the tabs, and the list itself
  has no border.
- 6 px of space above the first row and below the last.
- The list is as tall as its rows (no empty band, no inner scroll). A collapsed group takes one line.
- Footer: shaded like the tab bar (`rgba(255,255,255,0.1)`). The drop hint "Drag State assets here to add them" is on
  the left; `+` and `−` are on the right. The `+` menu ("Add existing state…", "New state…") opens up from the right edge.
- Dragging assets over the list shows a blue overlay, "Add to the end of the list".

## Rows

- Each row is: reorder handle `≡` (12 px) → index badge → object field → hover `+` (main rows only).
- The handle, index badge, field and hover `+` are all 18 px tall and share one top edge.
  The badge touches the field with no gap: badge corners rounded on the left, field corners square on the left.
- 4 px between rows, split as 2 px above and 2 px below. This keeps the tree's foldout arrow on the same vertical
  centre as the row content (measured within 0.5 px). A gap only below the row puts the arrow off-centre.
- Main-row badge: grey (`rgba(255,255,255,0.08)`), the rank number.
- Tree indent is 0. Sub-state boxes line up with the main row's rank badge on the left, not its handle (owner,
  2026-11-28; replaces the Session 6A look), and on the right with the end of the main-row field (26 px kept for the
  hover `+`).
- Group header rows (for example "Sub-states with no listed parent"): bold muted 11 px text, 18 px line, centred
  on the foldout arrow.

## Sub-states (in the Main states tree)

- The sub-states of one parent sit in **one** teal outline (`rgba(70,140,150,0.7)`, 1 px, 3 px corners, faint teal
  fill, 3 px padding). With several sub-states, only the first draws the top edge and only the last the bottom
  edge, so they read as one box.
- A muted bold "Sub-states" header sits inside the box, at the top.
- Sub-state badge: teal (`rgba(70,140,150,0.55)`, white text), numbered `<parent rank>.<n>` (`2.1`, `3.2`).
  A sub-state with no listed parent shows `?.1`.
- Under the field: a calm muted 10 px line, "Opens over: Main Menu, Pause". No fill, no capitals.
- In the Sub-states tab the rows are plain: no outline, no fill, no group header.

## Problems (warnings and errors)

- No severity icon on the row. The problem shows once, in a help box under the row.
- The help box starts at the index badge's left edge (13 px in from the handle) and ends 4 px inside the box's right edge.
- The fix button ("Add Pause") and "Learn more" sit inside the help box and wrap below the text when narrow.
- Warning vs error: a sub-state with some parents missing is a Warning ("…It still opens over Main Menu."); with all
  parents missing it is an Error ("…so Credits can never open.").

## State inspector (`StateSO`)

Approved in Session 6B (stills: `Sessions/Session6B/stills/`). Exact values: the Lab prototype's
`Assets/GameManagementUIPrototype/UI/StateInspector.uss` and `.uxml`.

- It sits under Unity's own ScriptableObject header. No custom header. A sub-state has a 4 px teal line
  (`rgb(70,140,150)`) as the first thing under that header, edge to edge.
- Order: general info, then **Problems**, **Software Effects**, **Advanced**. All foldouts start collapsed.
- General info: a type tag (teal "Sub-state" or grey "Main state") with an **Open in Project Settings** button at the
  top right; "Opens over" (small muted caption, then one teal-outlined chip per parent, or muted "nothing" /
  "no parent yet"); the "Is sub-state" checkbox; then, for sub-states only, two panels 8 px apart: **Parents** and
  **What this state does over each parent**.
- Problems, Software Effects, Advanced and the two panels use component-style header bars with a foldout. Panel
  contents have 12 px above and below.
- Parent rows: handle, index pill joined to the object field (grey, as main rows), 18 px tall, 6 px apart.
- Over-each-parent panel: a `NOTE:` line (NOTE in bold capitals), then a bordered table with a shaded head,
  alternating rows, 1 px column separators and numbered pills joined to the parent names.
- A table value is a teal tag only when what this state uses differs from what that parent uses. Being set to Own is
  not enough. Compare the real values, never the displayed text.
- Until the developer has chosen an Own value, switching to Own starts from parent 1's value.
- Each effect's value shows only on Own (Input: its "Input actions" panel). On "Same as parent" (main states:
  "Keep last") the muted inherited line sits in a foldout, "What it uses over each parent" ("What this means"), closed
  by default and opened when the developer switches away from Own (owner, 2026-11-28).
- Input actions is a panel like Parents. Each numbered entry has an "Action" line (the object field, showing only the
  action's name) and a "Map" line (the full map name, wrapping). The number is centred on the whole entry. No chip and
  no letter codes (owner, 2026-11-28).
- Sub-states use teal for selected and clicked colours. Main states keep Unity's own.

## Long names (required in the build)

Real names can be far longer than the prototype's samples. **The real state inspector must handle them everywhere in
the view.** Added at the owner's request when the 6B design was approved. The owner asked for the requirement; the
handling below was written by the agent, and **no screen has been checked with long names**. The prototype was left
unchanged on purpose.

General rules:

1. From 275 px to 1200 px wide: no sideways scrolling, no overlap, and no button, checkbox, picker, handle, pill or
   count field pushed off, covered or squeezed.
2. A **name** stays on one line and is cut at the end with "…". Whenever it can be cut, hovering shows all of it.
3. A **sentence** (notes, inherited lines, problem messages, section and panel titles) wraps. It is never cut.
4. Layout never changes data: compare, save and match on object references and real values, never on shown text.

| Place | Handling |
|---|---|
| "Opens over" chips | Chips wrap onto new lines. One chip is never wider than the line; its name is cut, with a tooltip. |
| Parent rows (object fields) | The field shrinks. Handle, pill and picker button keep their size. Tooltip: the full state name. |
| Table, Parent column | The widest column. The name is cut with a tooltip; the pill never shrinks. |
| Table, value cells | Cut inside the cell, teal tag included. Column lines stay aligned. Tooltip: the full value. A changed cell's tooltip gives both full values (this state's and the parent's) and the parent's full name. |
| Table, Input column | Up to 12 characters: map names joined with ", ". Longer: "4 maps", with every map listed once, numbered and in full, under the table. Teal is decided by which maps are on, so name length and order make no difference. |
| Input action entries | Action and map are named once each. The map name wraps and is never cut; a long action name is cut with a tooltip. |
| Table column widths | Each value column (Time, Cursor, HUD, Input) is exactly as wide as its longest content, measured with the teal tag's bold and padding. Parent takes all the rest, so widening never feeds Parent while a value is cut (owner, 2026-11-28). |
| Narrow inspector | The table stacks, two values per line and wrapping, when the values would leave Parent under 120 px (or less than its longest name, if shorter). Under 340 px inspector width, "Action" and "Map" captions move above their values and the longer switch choice takes more of the switch. |
| Empty Parents or Input actions | One line: muted text ("No parents added yet." / "No actions listed, so every action map is turned off.") with + and − beside it. Never Unity's "List is empty" (owner, 2026-11-28). |
| No parents, over-each-parent panel | A warning box instead of the note and table: "No parents have been added, so there is no real difference between this sub-state and a parent." (owner, 2026-11-28). |
| Inherited lines, `NOTE:` line | Wrap. With many parents they grow downward. |
| Section and panel titles | Wrap. A title never runs under the Parents count field. |
| Problem box | The message wraps. A fix button with a long name ("Add …") is cut with a tooltip and moves to its own line when narrow. "Learn more" stays visible. |

Test before calling the build done, at 275, 480, 760 and 1200 px, reading every still: a parent name of 60 or more
characters with spaces; one of 40 or more without spaces; an input action map name of 40 or more; three or more maps
in one table cell; six or more parents; and a problem message and fix button that name a long state.

## Onboarding window

Approved 2026-11-28 in Session 7A-look, owner review in the live combined prototype window (not a formal
stills-and-grill round; see that session's handoff for what this means for ticket 07). Exact values: the Lab
prototype's `Assets/GameManagementUIPrototype/UI/Onboarding.uss` and the seven `Onboarding*.uxml` files.

- **Seven pages**, Back/Next, matching GRILL-RESULTS §4 exactly: Welcome, Settings folder, Which menus?, How to set
  up each menu, Input, Ready, All set. Step label reads "Step N of 7" on every page, including the two that carry no
  box index (see below).
- **Page body is capped at 640 px and centered**, with 6% side padding inside that cap. This never changes with
  window width; only the two separators (below) break out of it.
- **Both separators (the one under the pill, and the footer's top border line) span the full window width**, however
  wide the window is resized, in a dimmed white (`rgba(255,255,255,0.35)`, not solid white or the default border
  colour). The footer's own buttons row stays capped at 640 px inside that full-width line — implemented as an outer
  full-width `.gm-footer` (border + padding) holding an inner capped `.gm-footer-inner` (the actual row).
- **Footer**: `padding-top: 22px` above the button row, so the buttons never crowd the line above them.
- **Welcome page reads much larger than the rest**: logo 325×75 (vs the normal 160×36), pill padding 5px 20/14px with
  16 px text (vs the normal 10 px), header 30 px (vs 20 px). The four terms (state, sub-state, Requester, Reactor)
  sit in a **Foldout titled "Terminology", collapsed by default**.
- **The "Game Management" pill**: a capsule with a 1 px tinted-blue outline, a tinted-blue fill, tinted-blue bold
  text, and a small flat white gear icon on the left. The icon is drawn procedurally at runtime
  (`GameManagementOnboardingPillIcon.cs`, an 18×18 texture, cached) — there is no image asset. An earlier round tried
  combining the gear with a tiny controller glyph; the owner asked for the gear alone, since the controller reads as
  noise at that size.
- **Box indexing**: every choice card gets a small numbered badge in its top-left corner (`gm-box-index`, absolute
  position, the card's padding-left makes room for it) — *except* a page with only one box on it (Settings folder,
  Input), which carries no index and keeps the card's normal padding (`gm-card-flat`). The Ready page also carries no
  per-card index; its points are numbered individually instead (see below).
- **Settings folder page**: one un-indexed card, a `Folder` text field next to a **Choose...** button
  (`EditorUtility.OpenFolderPanel`, converted to an Assets-relative path), and a live green/red status row ("Looks
  good." / "Must be inside Assets/.") that re-checks as the field is edited or browsed to.
- **How to set up each menu**: each menu's card keeps its existing Copy/Use-my-own radio row, and the Main Menu and
  Pause cards additionally carry an **"Include a Settings screen" toggle** with a note hint under it. This is new
  since the original GRILL spec (which had Pause always bring Settings with no choice) — the owner asked for it as a
  real per-menu choice, decided it belongs on this page (not "Which menus?") because this is already where every
  other per-menu setup decision lives. A subtext under any settings control on this page is prefixed **`NOTE:`** in
  bold, then the sentence — the only page this convention has been applied to so far.
- **Ready page**: numbered points (`1.`, `2.`, ...) in bold green instead of a per-row dot, roomier spacing between
  points (9 px) than within a point's own wrapped text, generated from the owner's actual choices (which menus,
  which path, which have a Settings screen) rather than static sample text.
- **All set page**: a green circle with a check mark sits beside the "All set" header. Each menu still needing setup
  (the ones set to "Use my own") gets its own card with a 3 px amber left border and a small bold amber "TO DO" tag
  above its name — so the page reads as a checklist of what is still left, not a report of what is already done. If
  every chosen menu is "copy the library's menu", one plain card says so instead.

**Built in S1 (ticket 07), where the real window differs from the prototype:**
- The pages are the library's `Editor/Onboarding/Window/Pages/*.uxml` and `Onboarding.uss` (prototype values copied; the
  gear pill is the shared `SystemPill` in `AbstractPixel.Core.Editor.UI`, also used by the scene setup window).
- A project that already has settings sees four pages (Which menus?, How to set up each menu, Ready, All set), "Step N of 4".
  Existing menus are ticked, greyed and locked; only new menus get a card.
- "How to set up each menu" lists exactly the ticked new menus, Game Win included, plus one **Settings** card (same
  Copy / Use my own row, no Include toggle) while a new menu asks for a Settings screen.
- Ready lists a yellow note for every name that is already taken ("... will be saved as 'Pause 1.asset'") and for an own
  prefab that already has a State Menu Reactor. All set repeats what was renamed or skipped, since only then is it known.
- Narrow windows (330 px): the Folder row wraps its Choose... button under the field and prints the full path below;
  radio choices, the NOTE line and card descriptions wrap instead of being cut; the prefab field keeps ellipsis.
- Own-prefab object fields accept prefab assets only; anything else shows a red line and is cleared.
- "Don't show again" sits on the Welcome page; the Project Settings Setup card has the matching switch and "Set up states...".

## Debugger overlay

Approved 2026-11-28 in Session 8A-look, owner review in chat on captured stills (not a formal grill round, like
7A-look). Exact values: the Lab prototype's `Assets/GameManagementUIPrototype/UI/DebuggerOverlay.uxml` and
`Debugger.uss`.

- Fixed-width panel, top-right, semi-opaque dark background, independent of Game view size: `GAME STATE`, `EFFECTS`,
  `LAST REFUSAL` (shown only when there is one), `JOURNAL`, matching GRILL-RESULTS §5.
- **Per-state colour dot**: a small 7 px dot, shared between the stack row and the journal, so the same state reads
  the same colour everywhere on the overlay. The colour comes from a small fixed palette (`gm-state-dot-0` through
  `gm-state-dot-5`); nothing about the palette or the mechanism names a game or a specific state. A real build picks
  the class deterministically from the state's identity, so any game's states get stable, consistent colours with no
  per-game configuration.
- **Journal, grouped and indexed**: lines that share one timestamp (for example Entered + Applied from the same
  request) collapse into one numbered group instead of repeating the time on separate rows. Each group has:
  - a small numbered index badge (1 = most recent, counting down), grey, in the same style as the state-list row
    badges;
  - the time, shown once;
  - one line per state involved in that transition, each with its colour dot, the state name, and its event icon(s).
  - A `newest first` label sits at the top right of the `JOURNAL` title, matching the Game State Debugger window's
    own wording, since both order newest first.
- **Event icons**, shared with the Game State Debugger window (`gm-event-icon` plus `-entered` / `-applied` /
  `-left` / `-refused`): ▶ entered (green), ◆ applied (blue), ◀ left (grey), ! refused (yellow, bold). A refusal in
  the journal shows only the icon and "Refused"; its full reason stays in the `LAST REFUSAL` block above it, so it is
  never shown twice.
- Unchanged from GRILL-RESULTS §5: the stack with suspended states dimmed, `EFFECTS` as stacked key/value rows,
  `LAST REFUSAL` as an icon plus one sentence, the `F8 hide` key hint, unscaled time, top-right placement.

## Game State Debugger window

Approved 2026-11-28 in Session 8B-look, owner review in chat on captured stills (not a formal grill round, like
7A-look and 8A-look). This session also built a working proof of concept, not just a look, at the owner's explicit
request, overriding the ticket's own "no product code" / look-only scope — see that session's handoff. Exact values:
the Lab prototype's `Assets/GameManagementUIPrototype/UI/DebuggerWindow.uss` and `.uxml`, plus the shared
`Debugger.uss` (also used by the overlay).

- **Journal list**: columns Index, Time, Event, State, Requester, Reason, fixed pixel widths (not percentage) so
  columns don't drift when the index column was added. `gm-c-time` 48px, `gm-c-event` 80px, `gm-c-state` 96px,
  `gm-c-req` 104px, 10px gaps between columns.
- **Row index**: reuses the overlay's own `gm-j-index` badge (flat grey, `rgba(255,255,255,0.1)`) unchanged — a
  second, different-looking badge for the same information was tried and rejected by the owner as not reading as
  native Unity UI. The badge shows the row's position in the full, unfiltered journal (1 = most recent), stable
  across filtering and sorting, so a row keeps its number regardless of what's currently shown.
- **Outcome filter**: a multi-select `EnumFlagsField` (`[Flags] enum` of Entered/Applied/Refused/Left), not a
  single-choice dropdown — any combination can be shown at once. Its reserved label area is hidden
  (`.gm-flags-filter > .unity-base-field__label { display: none; }`) so it sits flush with the rest of the toolbar,
  since `BaseField` reserves label width even with an empty label string.
- **Sort order**: a two-segment toggle button group (`gm-sort-group` / `gm-sort-option` / `gm-sort-option-active`),
  styled after this module's own Tab headers (`SettingsPage.uxml`'s `gm-tabs`) and Unity's own toolbar button groups
  (the Game view's top-right bar) rather than a single cycling button.
- **Footer is resizable**: a vertical `TwoPaneSplitView`, the footer as its fixed pane (initial height 110px, drag
  handle between the journal list and the footer). Replaces a fixed-height footer.
- **Footer "Input" line**: the Input effect (`IInputSource.EnableOnly(IReadOnlyList<InputActionMap>)` — an Input
  Action Map, not an Action or the whole Asset) shown as two pill chips joined by an arrow, reading
  "Player map off → UI map on" (`gm-chip`, `gm-chip-add` green, `gm-chip-remove` red). A tooltip on the row spells out
  `EnableOnly`'s actual behaviour (only the named map(s) turn on; every other map that was on turns off). The arrow
  between the two chips uses a tighter, dedicated margin (`gm-chip-arrow`, 3px each side) matching the plain-text
  arrow spacing on the Time/Cursor lines above it, not the wider `gm-sep` spacing used by the Stack breadcrumb.
- **Footer "Stack" line**: state-chip rows reusing the overlay's own `gm-state-chip` / `gm-state-dot-N` classes
  (coloured dot + name) instead of a plain arrow-joined string, so a state reads the same colour here as everywhere
  else on the module's debug UI.
- **Footer vertical rhythm**: `gm-d-line` is `align-items: center` (previously unset, default `stretch`, which put the
  key label out of vertical line with a pill-chip or dot-chip value) and `margin-top: 2.3px` between rows (the
  owner's 15% increase over the original 2px).
- **Click-to-navigate** (state and requester columns): a proof of concept, not real data. It routes to the
  GameManagement sample's own assets — `FindSampleState` looks up a `StateSO` by name under
  `Packages/com.abstractpixel.library/Modules/GameManagement/Samples/01 Minimal Game/States`; `FindRequesterGameObject`
  searches the currently loaded scene(s) by name. A match pings/selects it (`Selection.activeObject` +
  `EditorGUIUtility.PingObject`); no match disables the link (`gm-j-link:disabled`, 0.5 opacity) and logs a warning,
  rather than doing nothing silently. Hover feedback on both links: `gm-j-link:hover` (blue, bold).

**Built in ticket 09 (settled; owner feedback of 2026-11-29 included)**
- Click-to-navigate goes to the record's own state asset and requester object. A requester that is destroyed, not an object, or in an
  unloaded scene is greyed (`gm-j-link-off`), and its tooltip says why. The journal holds the object weakly, only in the Editor.
- The filter, the order and the footer read the real journal. The footer shows only the effects the record changed, then the stack
  before and after; nothing selected or nothing changed says so in words.
- **Requester column** (replaces the 104 px cut-off column): 230 px wide. The name comes first and is never cut by the origin; the origin
  (what kind of component asked, for example "State Button", "Next State", "Scene Start") follows in small dim text and is the part that
  gives way. One shared rule, `RequesterLabel`, writes it for the window and the overlay. Full text "Name (Origin)" is in the tooltip and
  on the footer's **Requester** line. A plain name (no object) has no origin.
- **Overlay**: each journal group shows the same requester after the time (name, then origin), 150 px at most for the name.
- **Footer** also has a **Reason** line (a refusal's reason; left out when it only repeats "No effect changed.").
- **Debug input**: a muted line at the bottom of the window says what shows and hides the in-game debugger: the Editor key (F8) and the
  configured action with its binding, or "no action set" with where to set it. The overlay keeps its `F8 hide` hint. The debugger's own
  input never requests a state (it only shows or hides the overlay), so no transition is ever caused by it and none names it.

## How a look gets approved

Capture the window at 480, 760 and 1200 px with `Sessions/Session5/capture-tools/` (never `capture editor_window`),
read every still, measure alignment in pixels when it matters, close other windows that could cover the grab
(window 02, the Start menu), then show the owner. Interactions a still cannot show are listed for the owner to try.

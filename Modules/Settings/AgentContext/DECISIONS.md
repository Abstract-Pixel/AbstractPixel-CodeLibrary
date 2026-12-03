# Settings plan: owner decisions

Written during the `/feature-plan` grilling. Each line is the owner's answer; later rounds may refine an earlier one
(the later line wins and says so). Tickets follow this file; they never re-ask what is settled here.

## Round 1 (2026-11-29)

| # | Question | Decision |
|---|---|---|
| Q1 | What "done" means | For our own games, not the Asset Store. Rally Shift is the dogfood project: when a ticket changes the back end (as little and as non-intrusively as possible), the same ticket migrates Rally, fixes migration bugs and checks a Rally development build. **In-Editor docs are wanted** (like the Scene system's). No debugger window. |
| Q2 | Usage size | 40% of one 5-hour window per mega ticket, 2 tickets per mega (3 only if small), whole plan well under one week. **Models per ticket:** cheapest model that will do the job well (Haiku for small fixes and light checks; Sonnet medium or high for what matters; Opus low may build where it is better; Opus medium for checks that must be right; Opus high only where a mistake would be disastrous, kept as rare as possible). |
| Q3 | Where apply code lives | A Setting applies only to global things (QualitySettings, the URP asset, BroAudio, the Settings Volume). Anything needing a scene object gets an Applier that applies to its own object and knows its Setting. Settings keep no lists of scene objects. *Shape: round 2, Q13.* |
| Q4 | Picture settings | One Settings Volume, owned by the Settings Manager, highest priority. Brightness is a Brightness Offset on the level's own exposure, also inside local volumes. Motion blur and other on/off picture options are plain overrides that win everywhere. Rally's 27 per-level components are removed. |
| Q5 | Upscaler | One Upscaler Setting listing what the running Unity and installed packages support: Off, FSR 1, STP on 6.3; plus DLSS 4 and FSR 2/3/4 on 6.7 and later. Render scale is unavailable when it does nothing. Rally keeps the 6.3 list until it upgrades. Tested on 6.3 (Rally) and 7 (Lab, RTX 5070 Ti). |
| Q6 | New settings | Add: Upscaler, Reset to Defaults per Category, camera shake strength, UI or text size, **FPS counter (accurate; for players without the NVIDIA overlay)**. Camera shake and text size must be easy and not intrusive (no script on every text). **Not added:** the 15-second display-change confirm. |
| Q7 | Registry ownership | Each game owns its Registry in its own `Assets`; the library ships a Template Registry; Rally's list moves into Rally with every value kept. *Rally's list moves in ticket 02.* |
| Q8 | Daily API | `Get<T>()`, `Set<T>(value)`, a Setting's `Changed`, `AnySettingChanged`, `ResetToDefaults(category)`, plus **a way to know when Settings are Loaded** (used a lot). |
| Q8b | Save system v1 and v2 | Rally is on save v1, the Lab on v2. Check whether Settings (and Rally) can move to v2 while keeping v1's public API, and whether it blocks anything. *Decided in round 2, Q23.* |
| Q9 | Who saves | Only the Settings Manager saves, about 1 second after the last change and on quit. Rows never save. |
| Q10 | Setup tools | Wanted: a **Project Settings** page (or a custom window, planner decides which is better) to add, configure and find Settings per Category. One asset with 30 to 50 Settings in the polymorphic drawer is at its limit, and configuring the Graphics Preset is painful. A multi-asset Registry is acceptable if one editor tool unifies it. *Decided in round 2, Q14 and Q15.* |
| Q11 | Names | Keep `IsEnabled`. Rename `IsActive` to `IsAvailable`. |
| Q12 | Packages | Settings compiles with URP alone; Cinemachine and BroAudio parts switch on when those packages exist. Use game management's BroAudio method (ticket 11b-C) if it has closed. |

## Round 2 (2026-11-29)

| # | Question | Decision |
|---|---|---|
| Q13 | Applier shape | One small MonoBehaviour per kind (FOV, camera sensitivity, terrain). Its class line names its Setting; no inspector dropdown. |
| Q14 | Settings page | Project Settings > Abstract Pixel > Settings, in game management's look: Categories and Settings on the left with search, one Setting's fields on the right, "Add Setting" offers only types not yet in the Registry. One Registry asset per game stays the store. Look prototyped and approved first (ticket 01). |
| Q15 | Preset editing | A table on the page: one row per Setting the Preset controls, one column per tier, each cell uses that Setting's own control, a header row picks Unity's quality level. Custom is automatic. |
| Q16 | Menu and row prefabs | The library ships one plain settings menu prefab plus plain rows (slider for float and int, dropdown, toggle) and the description panel. "Create Settings" copies all of them into a folder the developer picks, so the game restyles its copies. Game management's onboarding (step 4, "include a Settings screen") calls the same copy, without game management depending on Settings. |
| Q17 | FPS counter | A Display Setting: Off / FPS / FPS and frame time. Drawn by the Settings Manager in a corner, zero setup; corner and size on the settings page. Counts real frames over the last half second. Owner walk compares it with the NVIDIA overlay. |
| Q18 | Loaded | Keep `OnSettingsLoaded` and `HasLoaded`; add the sticky `WhenLoaded(callback)`. |
| Q19 | Custom Settings | One small class per Setting, writing only what differs (Rally's "Show Run Timer" toggle becomes about 4 lines). Every extra behaviour (apply, after load, availability change) is an optional method to override, easy to find from the base class. No string-keyed Settings. |
| Q20 | Categories | Keep the fixed five. |
| Q21 | Rally dogfood | Each runtime ticket migrates Rally, runs the Rally settings walk and loads a copy of a real shipped settings save. A Rally development build check once per mega group. |
| Q22 | Models | Builder Sonnet medium (Haiku high for docs and one-file fixes, Sonnet high for saved data or Rally migration). Checker Sonnet high (Haiku high for small tickets; Opus medium only for the ticket that moves players' saved values, started by the owner from a printed line). Hand-off Haiku high. Orchestrator Sonnet high. No Opus high. |
| Q23 | Save v1 and v2 | (a): Settings supports both. One save adapter file with `#if ABSTRACTPIXEL_SAVE_V2`; `main` bumps the package version to 2.0.0 and a versionDefine sets the symbol. Rally's own move to save v2 (importer for players' files, about 50 call sites) is a separate plan, not this one. When Rally is on v2, removing the `#if` is one small ticket. |
| Q24 | In-Editor docs | Write the Settings pages now in the docs engine's page format (Markdown pages plus contents), using what `EditorModules/Documentation` already offers. The window hookup is a separate ticket, blocked until game management tickets 12a and 12b make the engine's window and services shared. |
| Q25 | Camera shake | Camera Shake Setting (0 to 100%). The Settings Manager multiplies the designer's Gain on every Cinemachine Impulse Listener, on scene load and when a camera turns on. Zero components. Lives in the optional Cinemachine part. |
| Q26 | UI Scale | UI Scale Setting (80 to 130%). The Settings Manager scales every screen-space Canvas Scaler (on scene load, on change, and for canvases spawned later); World Space canvases skipped; an "Ignore UI Scale" opt-out component. Whole UI, not text only. |
| Budget | Weekly limit | The whole plan must finish within 1.5 weekly usage windows at most (one week, then up to half of the next). |

## Round 3 (2026-11-29): no singleton, and hardening

Why (owner): the scene-object singleton causes race conditions ("Settings not initialized", "Settings not loaded yet").
Save v2, the scene system and game management already start themselves in code; Settings should too. The tickets
before hardening make the tool production ready; hardening checks the whole system as a stranger would meet it.

| # | Question | Decision |
|---|---|---|
| Q27 | No singleton | The Settings Manager starts itself in code before the first scene loads (like save v2 and the scene system): builds every Setting, applies defaults, reads the save. A hidden helper object made in code does the per-frame work (save delay, FPS counter, Settings Volume). No Settings Manager in the boot scene; setup drops one step. Settings makes sure the save system has started first; a test covers the order. |
| Q28 | Finding the Registry | Through Unity's Preloaded Assets, like the scene system and game management. Create Settings adds it; the Settings Page warns when it is missing. |
| Q29 | Loaded per game | Lab (save v2): Loaded before the first scene. Rally (save v1 loads over several frames): Settings exist at once with defaults, saved values arrive a few frames later; `WhenLoaded` covers it. The gap closes with Rally's save v2 move. |
| Q30 | Where it is built | Ticket 03 (it owns loading, saving and `WhenLoaded`). It also removes the Settings Manager from Rally's boot scene and adds Rally's Registry to Rally's Preloaded Assets. Ticket 03 grows to about 28%; M1 to about 58% of a window. |
| Q31 | Menu without game management | *Decided in round 4, Q37.* |
| Q32 | Stranger test project | A fresh URP project on Unity 6.7 in `ActiveProjects/SettingsStrangerTest`, the library as a git submodule at library `main`, game management not set up. The stranger is Haiku high, started in that folder (no Lab notes or memory). It may read **only the Settings README and the public API scripts**, not the docs pages (owner: most new developers use docs only as a last resort). Any other library file it opens is a finding. It sets up the save system from the README too. |
| Q33 | Stranger's game | Main menu (Play, Settings, Quit) and a pause menu on Escape with Settings. Passes when: Settings opens from both and Back closes it (keyboard and gamepad); brightness, master volume, resolution and the graphics preset visibly change things; values return after leaving and entering Play; its own "Show Timer" Setting is read with `Get` and `Changed`; its own FOV Applier works; Reset to Defaults works. Report in game management's stranger format. |
| Q34 | Code read | Opus medium (owner starts it), changes nothing. Bugs, simpler code, slower code, worked through PIPELINE's edge-case table. Each finding: severity (high/medium/low), kind (bug/simpler/faster) and a concrete input-to-wrong-result scenario. |
| Q35 | Fix ticket | One ticket fixes both reports: every high and medium finding and every stranger item marked blocked or slowed, each with a failing test first. Low items listed for the owner. Checked by a second Haiku stranger in a fresh project plus a Sonnet high re-check of the code findings. One more round allowed, then the owner. Over 15 such items in total: stop and ask the owner (the fix splits). |
| Q36 | Order and cost | Code read (single, Opus), stranger test and fixes (one mega group), then the owner walk last. About +75% of a 5-hour window: plan total about 285%, roughly 60% of a week, 75% with fixes. *Order with the docs ticket: round 4, Q38.* |

## Round 4 (2026-11-29)

| # | Question | Decision |
|---|---|---|
| Q37 | Menu without game management | **No `SettingsMenu` script and no other open/close component** (owner rejected it). Game management's menu states already open, close, focus and navigate menus. "Without game management" means a game that chooses not to use that module: the library still works, and the game opens and closes the menu its own way. The docs give a standalone path (copies of the Row prefabs and the menu prefab) and a path to hand an existing menu over to game management later (DESIGN.md section 11). |
| Q38 | Order with the docs | Hardening runs before the docs pages (owner, round 3 Q6: "we are doing this before the documentation task"). The README is split out of the docs ticket and written before hardening, because the stranger may read only the README and the public API. The docs pages and the sample come after the fixes, so they describe the fixed version. *Planner's reading of the owner's remark; the owner may say otherwise.* |
| Q39 | What the stranger measures | Besides the six rules (Q33), the stranger reports how much code it wrote by hand for the standalone menu (open, close, Back, focus): files and lines. That number shows how raw the no-game-management path is. It is a measurement, not a pass/fail rule. |
| Q40 | Game management adopting an existing menu | Documentation only (planner's recommendation; owner asked). Game management's onboarding can already take "your own Settings menu" as a prefab and adds a State Menu Reactor. Gaps are flagged, not built: the own-menu path adds no Back Requester, accepts prefabs only, and shows the first child. The one gap worth code (Back Requester for an own Settings menu, about 10 lines in onboarding) waits for the owner (map, "Not yet specified"). |

## Round 5 (2026-11-29)

| # | Question | Decision |
|---|---|---|
| Q41 | Rally development builds | Whenever a checker dogfoods in Rally (every ticket that changed runtime code: 02 to 07 and 13), it makes a Rally development build and runs the Rally build walk (PIPELINE.md), because many Settings do not work in the Editor. This replaces Q21's "once per mega group". Never a release build; Steam closed; the owner's save backed up and restored. |

## Round 6 (2026-12-03): ease of use, setup, finding, scenes, navigation, copies

| # | Question | Decision |
|---|---|---|
| Q42 | New plan or fold in | Fold into the existing map (one route). 08 splits into 08a and 08b; new tickets 17, 19, 18. |
| Q43 | "Scene-specific settings" | Scene objects that react to a Setting (Appliers). Setup should add them automatically. Keep ticket 05's zero-setup aim too ("have both"). |
| Q44 | Finding settings | A search box on the Settings Page in the Editor only (not in the player's menu). |
| Q45 | Navigation | Create Settings and Fill Rows add `AutoSpatialNavigation`; a Fix navigation button for older menus. Fix `AutoSpatialNavigation` until it works, then it replaces `AutoVerticalNavigation`, which moves to a new `Deprecated` folder. Test with keyboard and a virtual gamepad (no pad connected). |
| Q46 | Copies | Real copies, not prefab variants. Menu, Row type, Setting and Registry. The copy window has two choices only: "Change how it looks" and "Make a new Setting from this one" (no "another game" choice: hard to understand and not needed). |
| Q47 | Polymorphic drawer | Use or change it only where it helps. |
| Q48 | Scene setup | Fully automatic when the developer turns it on: "Set up scenes on save", off by default, in a Settings dropdown next to Play / Pause in the toolbar, and on the page. |
| Q49 | Rally and strangers | Rally dogfoods the new architecture; the stranger projects test onboarding. |
| Q50 | Docs | Documentation editor module, its default styling, no extra styling. Ticket 15 no longer waits for game management. |
| Q51 | Page look | Approved after nine drafts: game management's page style plus a subtle violet accent. Full rules in `SETTINGS-PAGE-STYLE.md`. |
| Q52 | Save system | Migration done: Rally and the Lab both on save v2. Drop v1 support and the `game-management-rework` step for Settings. |
| Q53 | Code quality | The owner's three priorities, in every ticket and checker: names a beginner understands from the names alone; easy to use; stable. |

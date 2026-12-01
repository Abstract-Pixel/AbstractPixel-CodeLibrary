# Set up a game <!-- level 0 -->

<!-- layout new -->

First setup: you need a Unity project and the Input System package. You do not need a settings asset or a state, the setup window makes them.

## The setup window

It opens by itself once per Editor session while the project has no settings of its own. It never opens in batch mode, in Play mode or in tests.

![The setup window at its Welcome page](../../Images/game-management-setup-window.png)
<!-- marks 1@0.73,0.27 "Page title: what this page is about, here the welcome page"; 2@0.3,0.365 "Terminology: opens the words this tool uses"; 3@0.4,0.415 "Don't show again: turns the window off for this project"; 4@0.62,0.955 "Progress: which of the seven steps you are on"; 5@0.96,0.955 "Next: goes to the following page, on Ready it reads Set up" -->

- **Pages:** Welcome, Settings folder, Which menus, Input, Setup paths, Ready, All set. **Back** and **Next** move between them.
- **Don't show again:** turns the window off for this project. Preferences can turn it back on.
- **Safe to run twice:** nothing existing is written over. A taken name gets a new name, and the Ready page says so.

## Setup paths

Each menu you tick has two paths. **Copy the library's menu** copies a ready menu with a State Menu, wired buttons and gamepad selection. **Use my own** puts a State Menu on your own prefab.

- **Copied menus:** Restart and Main Menu leave the end state first. Buttons that need your scenes are removed.
- **Your key:** the window cannot choose your pause key. Add it in the Pause state under Open and close.

## Menu paths

- **Set up:** Tools > External Project Tools > Game Management > Set Up Game Management.
- **Game State Debugger:** Tools > External Project Tools > Game Management > Game State Debugger.
- **Documentation:** Tools > External Project Tools > Game Management > Open Game Management Documentation.
- **Settings:** Project Settings > Abstract Pixel > Game Management. Preferences has its own page of the same name.

## The Project Settings page

The page has five cards. Each card has a help button that opens its section below.

### Setup card

Shows whether the settings asset exists. **Create settings** makes it. **Fix now** adds it to Preloaded Assets, the list a build loads before its first scene. A settings asset inside a package is shown read-only.

### States card

The state list. The order is the rank. Use **New state...** to make a state and **Add existing state** to list one you have. Problems show as rows with a fix button. [Find a problem](../reference/find-a-problem.md) explains each.

### Between scenes card

**When no state is active** says what time does with no state, for example between scenes. **Set time to 1** makes time run. **Keep last time scale** leaves it as it was.

### Input card

**Input source** is None, Project-wide actions or Chosen asset. None leaves input alone. Project-wide actions uses the actions in Project Settings > Input System Package. Chosen asset uses an input actions asset you pick, and a generated input class needs this one.

### Debugger card

**Show or hide debugger** turns the [overlay](debugger.md) on in any build. **Include the debugger in release builds** is the release opt-in. **Journal size** sets how many records are kept. **Warn when effects differ** turns the [watchdog](debugger.md#the-watchdog) warnings on or off.

## The state inspector

Select a state asset to edit it. A help row at the top opens this section.

<details><summary>The fields and the "over each parent" table</summary>

- **Is sub-state:** a state with parents opens over them. With none, it stays a main state.
- **Execution delay:** how long the state waits before its effects apply.
- **Leave on scene change:** the state leaves when a scene changes.
- **Open and close:** the actions that toggle or only close the state.
- **Input maps:** each map is Leave, On or Off while the state is on top.
- **Software Effects:** Time Scale, Cursor, HUD and Input. Each is Own, or Same as parent.

The table "What this state does over each parent" has one numbered row per parent. Each row shows the time, cursor, HUD and input values while the state is open over that parent. Teal values are changed by this state.

</details>

![The state inspector of the Pause state](../../Images/game-management-state-inspector.png)
<!-- marks 1@0.5,0.04 "Help row: opens this section of the docs"; 2@0.5,0.355 "Over each parent: one row per parent, with the values the game uses"; 3@0.08,0.51 "Problems: setup mistakes with a fix button, closed when none"; 4@0.5,0.62 "Software Effects: what the state does to time, the cursor, the HUD and input" -->

## Preferences

Preferences > Abstract Pixel > Game Management holds the per-user switches.

- **Show help boxes:** shows or hides the small help boxes.
- **Show closed help boxes again:** brings back every help box you closed.
- **Show the setup window in a new project:** turns the setup window back on after Don't show again.

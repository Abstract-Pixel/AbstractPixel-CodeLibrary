# Set up a game <!-- level 0 -->

<!-- layout new -->

First setup: you need a Unity project and the Input System package. You do not need a settings asset or a state, the setup window makes them.

## Menu paths

- **Set up:** Tools > External Project Tools > Game Management > Set Up Game Management.
- **Game State Debugger:** Tools > External Project Tools > Game Management > Game State Debugger.
- **Documentation:** Tools > External Project Tools > Game Management > Open Game Management Documentation.
- **Settings:** Project Settings > Abstract Pixel > Game Management. Preferences has its own page of the same name.

## The setup window

It opens by itself once per Editor session while the project has no settings of its own. 

![The setup window at its Welcome page](../../Images/game-management-setup-window@2x.png)
<!-- marks 1@0.73,0.27 "Page title: what this page is about, here the welcome page"; 2@0.3,0.365 "Terminology: opens the words this tool uses"; 3@0.4,0.415 "Don't show again: turns the window off for this project"; 4@0.62,0.955 "Progress: which of the seven steps you are on"; 5@0.96,0.955 "Next: goes to the following page, on Ready it reads Set up" -->

- **Pages:** Welcome, Settings folder, Which menus, Input, Setup paths, Ready, All set. **Back** and **Next** move between them.
  - **Settings folder:** keep the suggested folder inside Assets.
  - **Which menus:** tick the menus your game has. Main Menu, Pause and Game Over are the usual three. The window also offers Game Win, unticked at first: tick it for a win screen.
  - **Input:** keep Project-wide actions unless your code uses a generated input class.
  - **Setup paths:** see the next section.
  - **Ready:** press **Set up**. All set shows what was made.
- **Don't show again:** turns the window off for this project. Preferences can turn it back on.
- **Safe to run twice:** nothing existing is written over. A taken name gets a new name, and the Ready page says so.

## Setup paths

Menus: copy the library's or use my own. This page of the window chooses copy or own for each menu.

Each menu you tick has two paths. **Copy the library's menu** copies a ready menu prefab with a State Menu, wired buttons and gamepad selection. Its Start, Restart and Main Menu buttons already ask for your states. Drag each copy into your scene. **Use my own** puts a State Menu on your own prefab.

- **Copied menus:** Restart and Main Menu leave the end state first. Buttons that need your own scenes are removed. Wire those by hand with a State Button Requester or your own On Click.
- **Your key:** the window cannot choose your pause key. See step 3 below.

## What to do after the setup

1. Add a Scene Start Requester to an object in your first scene and pick your first state.
2. Check that each menu has a State Menu reactor with its state.
3. Add your pause key: open the Pause state, find Open and close, and add your action. Without it the pause key does nothing and the Console stays quiet. [Other ways](requesters.md#which-one-for-a-key).
4. Press Play and open the Game State Debugger to see the rows.

### Add a state the window did not offer (for example Win)

1. In Project Settings > Abstract Pixel > Game Management, open the States card and press **New state...**. Name the asset (for example Game Win). It is made in the States folder next to your settings and added to the state list.
2. Drag it in the list. Put a win state above Game Over, so nothing can cover the win screen.
3. Give it a menu: add a State Menu to a menu object and pick the state.
4. Open it from your game rules: see [Trigger a state](requesters.md#trigger-a-state-from-your-game-rules-win-lose-bonus).

The sections below are reference: look up a card or a field when you need it.

## The Project Settings page

The page has five cards. Each card has a help button that opens its section below.

### Setup card

Shows whether the settings asset exists. **Create settings** makes it. **Fix now** adds it to Preloaded Assets, the list a build loads before its first scene. A settings asset inside a package is shown read-only.

### States card

The state list. The order is the rank. Use **New state...** to make a state and **Add existing state** to list one you have. Problems show as rows with a fix button. [Find a problem](../reference/find-a-problem.md) explains each.

### Between scenes card

This card is about what time does when no state is active, for example between scenes.

**When no state is active** says what time does with no state, for example between scenes. **Set time to 1** makes time run. **Keep last time scale** leaves it as it was.

### Input card

**Input source** is None, Project-wide actions or Chosen asset. None leaves input alone. Project-wide actions uses the actions in Project Settings > Input System Package. Chosen asset uses an input actions asset you pick. Use it if your code uses the C# class made from your Input Actions asset.

### Debugger card

**Show or hide debugger** makes the [overlay](debugger.md) start shown in all builds. **Include the debugger in release builds**: tick it to put the debugger in your shipped game. Off keeps it out. **Journal size** sets how many records are kept. **Warn when effects differ** turns the [watchdog](debugger.md#the-watchdog) warnings on or off.

## The state inspector

Select a state asset to edit it. A help row at the top opens this section.

- **Is sub-state:** tick it, then add at least one parent. The state then opens over its parents. Left unticked, it is a main state.
- **Execution delay:** seconds the state waits (for example for a fade) before its effects apply.
- **Leave on scene change:** the state leaves when a scene changes.
- **Open and close:** the key presses: the ones that toggle the state and the ones that only close it.
- **Input maps:** which Input Actions asset the state uses. Each of its maps is Leave (do not touch it), On or Off while the state is on top. Here Leave means leave the map as it is. It does not close the state.
- **Software Effects:** the effects of the state: Time Scale, Cursor, HUD and Input. Each is Own, or Same as parent.

<details><summary>The "over each parent" table</summary>

The table "What this state does over each parent" has one numbered row per parent. Each row shows the time, cursor, HUD and input values while the state is open over that parent. Teal values are changed by this state.

</details>

![The state inspector of the Pause state](../../Images/game-management-state-inspector.png)
<!-- marks 1@0.5,0.04 "Help row: opens this section of the docs"; 2@0.5,0.355 "Over each parent: one row per parent, with the values the game uses"; 3@0.08,0.51 "Problems: setup mistakes with a fix button, closed when none"; 4@0.5,0.62 "Software Effects: what the state does to time, the cursor, the HUD and input" -->

## Preferences

Preferences > Abstract Pixel > Game Management holds the per-user switches.

- **Show help boxes:** shows or hides the small help boxes.
- **Show closed help boxes again:** brings back every help box you closed.
- **Show the setup window in a new project:** turns the setup window back on after Don't show again.

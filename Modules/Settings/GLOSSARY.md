# Settings

The player options a game offers (picture, sound, controls, gameplay), how they are kept between launches, and how
a developer sets them up. One meaning per word. If code and this file disagree, fix one of them.

## Language

### What a game has

**Setting**:
One player option with one value, such as field of view or master volume.
_Avoid_: option, preference, config

**Registry**:
The list of every Setting one game offers, grouped by Category. Each game owns its own Registry.
_Avoid_: settings list, settings database

**Template Registry**:
The starting Registry the library ships. A new game copies it and changes its copy.
_Avoid_: default registry

**Category**:
The group a Setting belongs to, shown as one tab in the menu: Display, Graphics, Audio, Gameplay or Controls.
_Avoid_: tab (a tab is only how a Category looks), section, group

**Default**:
The value a Setting has before the player changes it.
_Avoid_: initial value, factory value

**Preset**:
The Graphics Preset Setting. Choosing Low, Medium or High sets several other Settings at once; changing one of those
by hand makes the Preset read Custom.
_Avoid_: quality level (that is Unity's own word)

### What a Setting can be

**Enabled**:
The developer keeps this Setting in this game. A Setting that is not Enabled is never applied or shown.
_Avoid_: active, included

**Available**:
The player can change this Setting right now. A Dependency Rule makes it unavailable (greyed out), for example
render scale while no upscaler is chosen.
_Avoid_: active, interactable

**Dependency Rule**:
A rule that makes one Setting unavailable while another Setting has a certain value.
_Avoid_: condition, requirement

### What happens to a value

**Apply**:
Make the game use a Setting's value now: the picture, the sound or the controls change.
_Avoid_: set, commit

**Save**:
Write every Setting's value to the player's settings file. Only the Settings Manager saves.
_Avoid_: apply, persist

**Loaded**:
The moment every Setting has its player's value back (or its Default on first launch) and has been applied. Game
code that reads Settings waits for this.
_Avoid_: ready, initialized

**Save Key**:
The name a Setting's value is stored under in the settings file. It stays the same when the Setting is renamed, so
the player keeps their value.
_Avoid_: id

**Reset to Defaults**:
Put every Setting of one Category (or all of them) back to its Default, apply and save.
_Avoid_: restore, revert

### Who does it

**Settings Manager**:
The part of the module that starts by itself before the first scene, finds the Registry, restores the player's
values, applies them and saves after changes. Nobody places it in a scene.
_Avoid_: settings controller, settings service

**Settings Volume**:
The one post-processing volume the Settings Manager owns. Picture Settings (brightness, motion blur) write only here,
so they reach every scene without per-level setup.
_Avoid_: overlay volume, settings profile

**Brightness Offset**:
What the player's brightness adds to the exposure the level was designed with. A dark level stays darker than a
bright one at every brightness.
_Avoid_: exposure (that is the level's own value)

**Applier**:
A component on a scene object that a Setting cannot reach on its own, such as a Cinemachine camera or a Terrain. It
follows exactly one kind of Setting.
_Avoid_: binder, listener, handler

**Row**:
One line in the settings menu: a name plus a slider, dropdown or toggle, showing and changing one Setting.
_Avoid_: setting UI, widget, element

### Where a developer works

**Settings Page**:
The page in Project Settings where a developer adds, finds and configures the Settings of their game's Registry,
including the Preset table.
_Avoid_: settings window, registry editor

**Settings setup**:
The onboarding window (Tools > External Project Tools > Settings > Set Up Settings) that makes the Game Copy, adds
Ultra and walks Fill Rows. Built on the shared onboarding window, like the save and game management setups.
_Avoid_: Settings wizard, Create Settings dialog

**Game Copy**:
The game's own copies of the library's plain settings menu, Rows and description panel, made by the Settings setup
window ("Create Settings", its first step) into a folder the developer picks, or by hand (plain copies or Prefab Variants). The game restyles its Game Copy; the
library's originals never change.
_Avoid_: template prefabs

# What is saved where <!-- level 0 -->

<!-- layout new -->

Every saved value lives in one of exactly three places. By the end of this page you can say which place a value belongs in.

## The three save locations <!-- level 0 -->

| Save location | Belongs to | Example file | Example data |
|---|---|---|---|
| Global | The player's machine. Every game profile shares it. | `SaveFiles/Global/Settings.json` | Volume, key bindings. |
| Game Profile | One playthrough. | `SaveFiles/GameProfiles/1/GameProfile.json` | Health, inventory. |
| Scene | One scene of one playthrough. | `SaveFiles/GameProfiles/1/Scenes/Forest.json` | Which chests are open. |

Game Profile is the default. Pick another with `ISaveIn` (see [Save objects](save-objects.md)).

## How to choose <!-- level 0 -->

1. Does the value belong to the player, not to a playthrough? Use Global.
2. Does it describe the playthrough? Use Game Profile.
3. Does it only make sense inside one scene? Use Scene.

Backups of every file go in a `Backups/` folder next to them.

## What happens when you press Save <!-- level 1 -->

A save never writes into the real file. Step through it to see why a crash in the middle cannot ruin your data.

<!-- save-steps -->

Next: [Save data](save-data.md).

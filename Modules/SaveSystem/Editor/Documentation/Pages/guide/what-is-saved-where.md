# What is saved where <!-- level 0 -->

<!-- layout new -->

Every saved value lives in one of exactly three places. By the end of this page you can say which place a value belongs in.

## The three save locations <!-- level 0 -->

| Save location | Belongs to | Example file | Example data |
|---|---|---|---|
| Global | The player's machine. Every game profile shares it. | `SaveFiles/Global/Settings.json` | Volume, key bindings. |
| Game Profile | One playthrough. | `SaveFiles/GameProfiles/32690a/GameProfile.json` | Health, inventory. |
| Scene | One scene of one playthrough. | `SaveFiles/GameProfiles/32690a/Scenes/Forest/Scene.json` | Which chests are open. |

Game Profile is the default. Pick another with `ISaveIn` (see [Choose where data goes](save-files.md)). `32690a` stands for the game profile's folder name: a short random ID, not its number.

## How to choose <!-- level 0 -->

1. Does the value belong to the player, not to a playthrough? Use Global.
2. Does it describe the playthrough? Use Game Profile.
3. Does it only make sense inside one scene? Use Scene.

Backups of every file go in one `Backups/` folder at the top of the save folder, laid out the same way, such as `SaveFiles/Backups/Global/Settings.json`.

## What happens when you press Save <!-- level 1 -->

A save never writes into the real file. Step through it to see why a crash in the middle cannot ruin your data.

<!-- save-steps -->

Next: [Save data](save-data.md).

# Set up a project <!-- level 0 -->

<!-- layout new -->

By the end of this page the save system has its config asset, and the game reads it before the first scene loads.

## Create the config <!-- level 0 -->

1. Choose **Tools > External Project Tools > Save System > Create Config**. Nothing goes in a scene. This menu item does the whole create step, so you do not need the setup wizard for it.
2. Add the config asset to **Preloaded Assets** in Player Settings. The save system reads it from there before the first scene loads.

<details><summary>Show the result</summary>

- The menu item creates the config asset, shown in the `SaveSystemConfigSO` inspector. It goes in `Assets/Settings/SaveSystem` by default.
- The save system finds the config through Preloaded Assets.

</details>

Here is what the game does with the config before your first scene:

<!-- steps "startup" -->

> [!WARNING]
> With no config, the save system logs one error naming the menu item. Save calls do nothing, and the game keeps running.

<details><summary>If it goes wrong</summary>

- **"Can't find the save system config" in the Console:** Run Create Config. The error names the exact menu path.
- **Two configs after a merge:** Delete the one you don't want. Only the config in Preloaded Assets is read.

</details>

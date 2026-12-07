# 21 Production-ready pass (single-player games)

Type: harden      Blocked by: 20 (builds), stranger round 2
Goal (owner, 2026-12-07): as close to production ready as possible for any single-player project. Not Asset Store / commercial-redistribution polish.

## Bar: a single-player game can ship with it
1. **Never breaks a player's game.**
   - A missing, empty or corrupt save file loads defaults with one warning.
   - A Setting added, removed or renamed in a game update keeps the other values.
   - Out-of-range values are clamped.
2. **Works in real builds.**
   - Windows release and development builds run clean: no exceptions in Player.log.
   - The first launch picks sensible defaults: native resolution, a preset from the hardware.
   - Resolution and display edge cases work: a saved resolution the monitor no longer has, a second monitor unplugged, windowed, fullscreen and borderless.
   - Steam Deck resolution (1280x800) works.
3. **Every input.**
   - Mouse, keyboard and controller each reach every row.
   - Back works everywhere.
   - Device rows switch on the fly.
4. **Cheap at runtime.** No per-frame allocations from Settings, Appliers or the menu (Profiler check in a build).
5. **A stranger can set it up alone** from README, docs and onboarding (stranger round 2 passes, its findings fixed).
6. **Upgrade-safe for the game.** The public API is small and documented. Breaking changes from here on get a note in CHANGELOG.

## Out of scope
Asset Store packaging, render pipelines other than URP, console platforms, localization of the library's own Editor UI.

## Done and verified
Each bar row has a test (logic) or a build check (player) with evidence in Sessions/21-production/.

## 7. Upscalers on Unity 6.7 (owner, 2026-12-07)
6.7 brings new URP upscalers (DLSS, FSR) that older URP did not have. Our code was written against the 6.7 beta 4 API. Check it on the newest 6.7 (beta 11 now; the LTS when it ships):
- What the upscaler API is now: IDs, how upscalers register, quality modes, and which ones need an extra package or vendor plug-in. Our hard-coded IDs in `UpscalerChoices.cs` ("amd.fsr1" … "nvidia.dlss4") must match what Unity reports. Prefer reading the list from Unity over a hard-coded one.
- Each upscaler on this PC's GPU in a release build: picked in the menu, applied (the frame visibly changes, and Unity reports it active), saved and restored after a restart. The ones the hardware can't run are hidden or greyed out with a reason, never selectable and silently ignored.
- The preset table, render scale, MSAA rule (no MSAA with a temporal upscaler), and the "Unity: no quality level" cases still line up.
- Unity 6.3 still compiles (no 6.7-only API outside the guards).

## Found 2026-12-07 (builds and catalog), fix in this ticket
- **Template Registry:** all five Volume Settings use the mixer parameter `Master`, so Music, SFX, UI and Ambience all move the master volume. Give each its own parameter. A game made from the template must work out of the box. (catalog notes, 22b)
- **Lighting Quality:** High and Ultra are the same (8 lights). Make Ultra really higher, or drop it. (22b)
- **Default Screen Mode:** Exclusive Fullscreen fails on Windows ("Failed to change display to ExclusiveFullscreen, reverting to FullscreenWindow"). Pick a default that works, or fall back without a log error. (GM release build)
- **Rally:** the build shows the library's placeholder Game management menus, not Rally's own menu with Settings. Diagnosing now. (RALLY-BUILD.md)
b11 notes for 21: on 6.7 beta 11 URP core has new upscaler types (IUpscaler, AbstractUpscaler, UpscalerOptions, Upscaling, ReactiveMaskSource): Sessions/20-builds/UNITY-6.7-B11.md. A broken compile during upgrade dropped the Settings Registry out of Preloaded Assets, giving a menu with no rows ("No Settings Registry was found"): make that self-heal or give a clear Editor fix button.
- **Owner, 2026-12-07: the scene "Settings" toolbar button greys out when the scene is fully set up**, so it's obvious at a glance. While anything is missing it stays active (maybe with a count of what's missing). The tooltip says why it's grey: "This scene is set up for Settings". Clicking it while grey still opens the setup to review. Still: one scene set up, one not.
- **Owner, 2026-12-07: a preset cell can't be cleared.** In the Settings Page preset table (`Editor/SettingsPage/Opened/Preset/PresetTableView.cs`), pressing "+" in a cell (for example Ultra) adds a value, but there's no way to take it back: the cell stays a number field (0.5) forever. Put a small "−" button inside the field, on its right edge. Pressing it removes the value for that preset, and the cell goes back to the "+" button ("nothing set for this preset"). It records Undo and marks the asset dirty. Its tooltip says "Remove this value: the preset leaves this Setting as it is." Test the data side (clearing a cell removes the entry, and the preset then doesn't touch that Setting). Stills: a cell with "−", the same cell after clearing.
- **Owner, 2026-12-07: "Fill Rows" can't be found.** The docs say "press Fill Rows on that Category's tab of the menu", but the button only appears in the Inspector of a tab's panel object inside the menu (for example `DisplaySettingsPanel` in your menu copy; `Editor/Menu/TabPanelInspector.cs`). The owner looked on the Settings Page and didn't find it. Fix the tool first:
  1. After "+ Add Setting" adds a Setting, the Settings Page offers **"Add its Row to your menus"**. It runs Fill Rows on the right tab of every menu it finds (the Menus card already knows them; the MenusCard pattern uses Prefab Mode for prefab files). It shows what it changed.
  2. The Menus card gets a **"Fill Rows on every tab"** button for each menu.
  3. The Inspector button stays for people who work by hand.
  Then fix the docs (`catalog/add-and-remove.md`, `guide/make-your-own-setting.md`, `guide/settings-page.md#fill-rows`, `guide/make-a-copy.md`): say where the button is in plain words, add a `select` action that selects the tab panel, and a 2x still of the Inspector with the Fill Rows button.
- **Owner, 2026-12-07: see and try a Setting's current value.** An opened Setting (Settings Page and the Inspector) shows its options and its Default, but not the value the game uses right now. Add a **Current value** row:
  - It is read-only by default, like the library's `[ReadOnly(true)]` attribute (`Core/Runtime/CustomAttributes/ReadOnlyAttribute/`): there is a lock/edit toggle, and the value only becomes editable when the developer unlocks it on purpose. Reuse that drawer's look and behaviour; don't make a second version.
  - In Play mode, an edit goes through the normal `SettingsActions.Set` path, so it's applied right away (Appliers, URP and so on react live) and saved the normal way, as the player's change would be. It is clamped and checked like any other change.
  - In Edit mode it shows the saved value read-only, with a note: "Press Play to try values live."
  - It refreshes when the value changes from anywhere (the menu, code).
  - Never break the Setting: no write to the Default, the options or the Registry asset.
  - Test the data side. Stills: locked, unlocked, and the game changing in Play mode.
- **Owner, 2026-12-07: name list items, not "Element 0".** In option lists with several fields per item (Shadow Quality's Option Values: Max Shadow Distance, Cascades, Bias…, and every similar list: Lighting, Terrain, Texture, Anti-aliasing, the preset table data), each item's label is "[1] Low", "[2] Medium", "[3] High", "[4] Ultra". The number is the position and the name is the option's own name; fall back to "[n]" when there is no name. Do it once in a shared drawer or attribute (look first for a library one in `Core/` to extend) and use it on every such list. No data change.

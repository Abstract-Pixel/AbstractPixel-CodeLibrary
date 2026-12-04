# 07c owner summary: the Ultra Graphics Preset

## The short story
The Graphics Preset now has four tiers: Low, Medium, High and Ultra (then Custom). Ultra is the top quality. It raises
shadows, lighting, terrain, anti-aliasing, render scale and the upscaler. The Settings page has an "Add Ultra" button in
the Setup card. It adds the Ultra quality level and its settings to a project that lacks them, and Undo takes that back.
Checker B passed the ticket. Two things are left for you: watch the clip, and one Rally build walk still needs a run.
Onboarding's Ultra step was removed from game management's setup, as you asked; it moves to ticket 09.

## What you can do now
- Open Graphics Preset in a game and choose Ultra. Play, and the Ultra values apply. Rally checked this in Play.
- Open the Preset table and read the Ultra column. Each row shows the value Ultra uses for that Setting.
- In the Setup card, press "Add Ultra" on a game that lacks it. It adds an Ultra quality level (copied from the highest one),
  a URP asset copy named "<name> Ultra.asset", and the Ultra tier. A second press says it is already there.
- Old saves keep their meaning. A save on High stays High; a save on Custom stays Custom.
- The Preset is saved by name now, so the list order can change later without breaking saves.
- Slider defaults for volumes and Render Scale show the number the player sees (100), not the stored 1.

## Surprises
- "Add Ultra" writes a new URP asset file. Undo removes the quality level and the tier, but the file stays. Delete it by hand
  if you want Ultra gone.
- High's Upscaler Quality now reads "Quality"; Ultra takes "Native". It was "Native" when High was the top tier.
- Ultra costs more GPU than High: bigger shadows (4096, 250 m), more shadow cascades, a bigger terrain.
- Lighting on Ultra is the same as High (8 lights per object is the URP limit). The player sees "Ultra" with no visible change.
- A build from before this ticket reads the new name save as missing and uses its Default preset. Downgrades only.
- Rally's Render Scale shows "1" on the page. Rally's display range is 0 to 1.5; the library template uses 10 to 150.
  That is Rally's own data. You can change Rally's range on the opened Render Scale Setting.
- Rally's Settings menu logs 8 errors in Play: four Settings are in its menu but missing from its Registry. This was there
  before this ticket (see Owner items).

## Owner items
1. Watch the clip: `videos/graphics_preset_low_to_ultra.mp4` (854x480, 17.7 seconds, 1.49 MB). It shows Low, then Medium,
   High, Ultra, then the rows scroll. Check that every driven row changes.
2. Rally build walk (NEEDS BUILD). Steps: PIPELINE.md, "The Rally build walk". In the built Rally player, pick Ultra, read the
   quality level "Ultra" and the main shadow map 4096; quit and relaunch: Ultra is still there. It is also listed in
   `Wayfinder/tickets/13-hardening-fixes.md` under "Carried from 07c".
3. Real mouse on Add Ultra and the Graphics Preset in Rally. Answer the Windows Firewall prompt for
   `ProjectRallyShift/Builds/SettingsDogfood/dev/rallyshift.exe` yourself first (Private networks only). Checks used Unity's
   own mouse events and a virtual gamepad, because that prompt blocked real clicks.
4. Decide Rally's Render Scale display range (0 to 1.5 now; the template is 10 to 150). Optional.
5. Rally's four missing Settings (B2): add them to Rally's Registry with "+ Add Setting", or remove the rows from the menu
   prefab. Rally data, not part of this ticket.

## Still open for you
- Rally's Registry, QualitySettings and the new "PC_RPAsset Ultra.asset" are uncommitted in Rally. Keep them if you want Ultra
  in Rally; they belong to Rally's commit, not the library's.
- The library's 07c notes and some metas are not committed yet.

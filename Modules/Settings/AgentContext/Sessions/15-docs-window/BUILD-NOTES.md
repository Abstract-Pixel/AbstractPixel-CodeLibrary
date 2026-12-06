# Ticket 15 build notes

## Built
- `Editor/Help/`: `SettingsDocs` (opener), `SettingsDocTopics` (topic ids, `ForSetting(Type)`, `AllTopics()`), `SettingsHelp` (engine "?" and "Learn more" buttons).
- `Editor/Documentation/SettingsDocsRegistration.cs`: sets the opener when the Editor loads, so Settings Editor code never references the docs window.
- "?" buttons on the Settings Page now open the shared docs window: title bar -> Start here; cards 1-5 -> Settings setup, The Settings Page, Keyboard and controller navigation, Scenes, Make a copy.
- An opened Setting shows a "Learn more" link when it has a page: Graphics Preset, Brightness, Upscaler (both), volume Settings, FOV (Appliers). Others show none.
- asmdefs: `Settings.Editor` references the docs engine; the Documentation asmdef references `Settings.Editor` and mirrors its URP constraint. Allowlist lines updated.
- Test: `Tests/EditMode/Documentation/SettingsDocTopicTests.cs` (mapping + every topic points at a real page and heading).

## Checked
- LINT: `lint_gm.sh --since 0cba08eb --module Settings`: 0 errors, 0 warnings.
- BUILD: compile clean in the Lab Editor.
- TEST: Settings EditMode assembly: 234 passed, 0 failed (includes the 10 new cases). The test was written before the code.
- PLAY (real mouse): OS mouse click on the title "?" opened "Start here"; click on card 1 "?" opened "Settings Page and Settings setup".
- PLAY (real mouse, follow-up): opened Game Brightness on the Settings Page; the "Learn more" link was there all along (below the Value box, only far down the long list). A real OS click opened Picture Settings. Stills `learn-more-link.png`, `learn-more-opened-page.png`. No code change needed.
- LOOK: stills `docs-settings-page.png`, `docs-graphics-preset.png` (Editor-window grab of the docs window).

## Not checked
- UNVERIFIED: the "?" on cards 2 to 5 were not clicked; they use the same code as card 1.
- UNVERIFIED: Unity 6.7 compile (Lab is Unity 7 only).

## Surprises
- Console shows red errors after the test run: they come from the Settings tests that throw on purpose.
- The Editor wrote the first stills to a stray `C:\c\Users\...` folder (a bash-style path). I moved the files; the empty `C:\c` folder is left for you to delete.

## Decided without you
- FOV Setting links to the Appliers page; Settings with no page get no link.
- Probe scripts: `AgentScripts/Check15Help.cs`, `Check15Open.cs` (not staged).

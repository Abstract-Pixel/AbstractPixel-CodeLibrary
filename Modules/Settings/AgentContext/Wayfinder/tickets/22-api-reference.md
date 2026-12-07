# 22 API reference pages

Type: docs      Blocked by: 15
Why (owner, 2026-12-07): the Settings docs only have guides and the sample. There is no API section like the other modules have: one page per important script with its job, code blocks and examples.
Models: builder claude-sonnet-5-5 medium · checker claude-haiku-5-5 high (every page opens, every code block compiles, every listed type has a page).

## Follow the existing pattern
Game management already does this. Copy its pattern and use the shared docs engine only:
- `Modules/GameManagement/Editor/Documentation/Pages/api/` (one page per type)
- `Modules/GameManagement/Editor/Documentation/Api/` (the page writer and type list)
- `Modules/GameManagement/Tests/Documentation/GameManagementApiCoverageTests.cs` (a test that fails when an important type has no page)
- The Save System's `Pages/api/` folder too.

## Must-haves
1. An "API" section in the Settings contents tree, next to the guides. Its overview page groups the types: Daily, Making your own, Menu and UI, Editor tools, Good to know (internal).
2. One page per important type. Each page has:
   - its job in one or two sentences;
   - when you use it;
   - its main public members, each with a one-line purpose;
   - a short code example that compiles;
   - links to related types and guide pages.

   At least:
   - Daily: `SettingsActions`, `SettingsRegistry`, `BaseSetting`, the value Setting bases (`BoolSetting`, `FloatSliderSetting`, `OptionsSetting`, …), `SettingApplier`, the `Changed` event.
   - Built-in Settings: graphics preset, Upscaler and Upscaler quality, render scale, resolution, display mode, brightness / `SettingsVolume`, volume (BroAudio and plain), FPS counter, UI scale.
   - Menu and UI: Rows, `TabController` / `TabPanel`, `DeviceFamilyVisibilityToggler`, the Back handling.
   - Editor tools: the Settings Page, `SettingsRegistryEditing.Add`, scene setup, Make a Copy.
   - Good to know (internal): dependency rules, saving and save forms, startup (`SettingsStartup`), `UrpAssetGuard`. Mark these as internal: read to understand, don't call.
3. A coverage test like Game management's: it fails when a public type in the list has no page.
4. Every code block compiles (copy it into a test or the sample).
5. Glossary words only. Plain English for a beginner.

## Done and verified
Lint clean; coverage test green; page check (every page in the tree exists, links resolve); stills of the API overview and one type page.

## Also fix (owner, 2026-12-07): glossary tooltip is see-through
In the docs window, hovering a glossary word (e.g. "Settings Volume") shows a tooltip whose background is semi-transparent, so the page text behind shows through and both are hard to read. Make the tooltip background fully opaque, in Unity's own dark/light Editor colours. The fix goes in the shared docs engine (`EditorModules/Documentation`), so every module's docs get it. Still: the same hover before and after.

## Also fix (owner, 2026-12-07): code colouring of method calls
In docs code blocks, a called method (e.g. `SettingsActions.Set<...>(...)`, `.Apply()`) must be yellow, like method names where they are declared. Properties and fields used without `(` stay the normal white. The fix goes in the shared docs engine's code colourer (`EditorModules/Documentation`), with a test: a name followed by `(` or by generic `<...>(` is a method. Still: a code block before and after.

## Also fix (owner, 2026-12-07): purple accent in the Settings onboarding window
The violet accent stands for Settings (Settings Page: `SettingsPage.uss` `.settings-accent-title`, rgba(167,139,250); docs accent in `SettingsDocsModule.cs`). The Settings onboarding window (`Editor/Onboarding/SettingsOnboardingWindow.cs` and `Pages/`) must use the same accent: titles, step markers, the main buttons' highlight. Use one shared colour source (no copied numbers). If the onboarding framework is shared with other modules, add an accent option there so each module passes its own colour; other modules' windows must look unchanged. Stills: onboarding before and after, and one other module's onboarding unchanged.

## Bring the Settings docs up to the other modules (owner, 2026-12-07)
The owner feels the Settings docs are the bare minimum, and the numbers agree. Across all their pages, the Save System and Game management docs use:
- `action` buttons 92 times;
- `members` tables 81 times;
- `type-header` 78 times;
- `locate` 9 times;
- `steps` 6 times;
- `try-it`, `marks`, `save-steps`, `format-preview`, and tip / warning / why / decision boxes.

The Settings docs use only `layout`, `level` and one `locate`.

Go through every Settings page and use the engine's interactive blocks wherever they make a step simpler or clearer:
- `action` buttons that open the Settings Page, run scene setup, select the Registry, or open a sample;
- `locate` / `select` / `ping` for every "File to open" line;
- `play` / `stop` and `try-it` for anything shown in Play mode;
- `steps` for numbered set-up;
- `members` / `type-header` on the API pages;
- tip, warning and why boxes for gotchas (the MSAA and temporal-upscaler rule, Preloaded Assets, BroAudio define);
- diagrams (`DocsGraphView`) where they explain a flow: Setting -> Changed event -> Applier, save and load, the preset driving other Settings.

Don't add a block where plain text is already clear. Where a page can be simpler or explain better, rewrite it. Read two Save System and two Game management pages first as the quality bar. Stills: three pages before and after.

## Buyer view (owner, 2026-12-07)
Read `Wayfinder/BUYER-VIEW.md` first. Its questions set the page order, the Home page and what each page must answer.

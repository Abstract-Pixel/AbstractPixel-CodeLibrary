# Check report: ticket 10 (Settings README)

Checked: `Modules/Settings/README.md` against the Editor code and Runtime code in the library.

## Result

**PASS with one fix made.** The README named "use my own menu" for the Game Management choice. The real button text is **Use my own**, so the README now says that (section 4, step 2). No other FAILs.

## Steps (section 2 and sections 3, 4, 7, 8)

| Step | Names | Result | Where it is in the code |
|---|---|---|---|
| 1.1 | Tools > External Project Tools > Settings > Set Up Settings; "Create Settings" on step 1 | PASS | `SettingsOnboardingWindow.cs` (menu path); `SettingsFolderPage.cs` (NextText "Create Settings") |
| 1.1 | Ultra quality level added | PASS | `CreateSettings.cs` (`UltraQualityLevel.AddWhereMissing`) |
| 1.1 | Open once per Editor session | PASS | `SettingsOnboardingAutoOpen.cs` (`[InitializeOnLoad]`) |
| 2 | Project Settings > Abstract Pixel > Settings; "Add Setting" | PASS | `SettingsPageProvider.cs` (`Project/Abstract Pixel/Settings`); `AddSettingPicker.cs` |
| 5 | Fill Rows (per tab) | PASS | `TabPanelInspector.cs` (button text) |
| 7 | Card "5. Your own look"; "Copy the menu"; "Copy a Row type" | PASS | `OwnLookCard.cs` |
| 8 | Card "4. Scenes"; "Set up scenes on save"; "Set up this scene now" | PASS | `SceneSetupCard.cs` |
| 8 | Toolbar "Settings" drop-down | PASS | `SettingsToolbar.cs` (`Abstract Pixel/Settings`, "Settings", menu items) |
| 8 | "Right-click the toolbar and turn on Settings" | PASS (Unity's own toolbar menu; the element is registered in `SettingsToolbar.cs`) | - |
| 2 | Settings Page: Category, Add Setting, search, range Min/Max and Display Min/Max | PASS | `FloatSliderSetting.cs` (`MinValue`, `MaxValue`, `DisplayMinValue`, `DisplayMaxValue`) |
| 2 | "Open Settings setup" (no Registry) | PASS | `SetupCard.cs` |
| 8 | "Fix navigation" on card 3 "Menus with keyboard and controller" | PASS | `MenusCard.cs` |
| 8 | "Copy…" button on an opened Setting | PASS | `OpenedSettingButtons.cs` |
| 8 | "Make copy" button; "Change how it looks"; "Make a new Setting from this one" | PASS | `MakeCopyWindow.cs` |
| 8 | Right-click a Registry > Settings > Make a copy of this Registry | PASS | `RegistryCopyMenuItem.cs` (`Assets/Settings/Make a copy of this Registry`) |
| 8 | "Controls" tab text: "Controls Content - put your rebinding UI here" | PASS | `Runtime/Prefabs/BaseSettingsMenu.prefab` (exact text) |
| 3 | Menu's root with child Content; Back Button; "Settings" button | PASS | `BaseSettingsMenu.prefab` |
| 3 | Row prefabs in `IndividualPrefabs` and `BaseSettingsMenu` | PASS | Folders exist under `Runtime/Prefabs/` |
| 4.1 | Prefab inside Assets | PASS (general guidance) | - |
| 4.2 | Game Management setup, Settings screen step, "Use my own" | FIXED (wording) | `OnboardingPathsPage.cs` (radio choice "Use my own"; card for the Settings screen) |
| 4.2 | Adds a State Menu Reactor on the first child (Content) | PASS | `StateMenuReactor.cs` |
| 4.4 | State Button Requester | PASS | `StateButtonRequester.cs` |
| 4.5 | Back Requester; Back Button On Click at `BackRequester.Back` | PASS | `BackRequester.cs` (`state` field, `public void Back()`) |
| 7 | "found no Settings Registry" | PASS | `TabPanelInspector.cs` (Fill Rows message) |
| 7 | "none is in Preloaded Assets" | PASS | `SetupStatus.cs` (line with "none is in Preloaded Assets") |
| 7 | Console error from Get naming the Registry | PASS | `SettingsActions.cs` (Get docs: "Null, with an error naming the Registry") |
| 1 | Save System: Tools > External Project Tools > Save System > Create Config | PASS | `SaveSystemConfigCreator.cs` (menu path) |
| 1 | "Quick start" section in the Save System README | PASS | `Modules/SaveSystem/README.md` line 6 |
| 5 | "saves about a second later" | PASS | `SettingsSaveDelay.cs` (`DelaySeconds = 1.0`) |

## Code blocks

| Block | What it uses | Result |
|---|---|---|
| Section 3: `CloseSettingsOnCancel` | `MonoBehaviour`, `EventSystem`, Input System `Keyboard`, `Gamepad`, `escapeKey`, `buttonEast` | PASS (standard Unity and Input System API) |
| Section 5: `Example` | `SettingsActions.Get<T>()`, `CurrentValue`, `Set<T>(object)`, `OnValueChanged` (`event Action<TValue>`), `WhenLoaded(Action)`, `ResetToDefaults(SettingCategory)`, `SettingCategory.Audio`, `MasterVolumeSetting` | PASS (all public static/instance, namespace `AbstractPixel.Settings`) |
| Section 6: `RunTimerSetting : BoolSetting` | `BoolSetting` (public abstract, no abstract members to override), `Metadata` (protected set), `DefaultValue` (protected set), `SettingMetadata` struct with `DisplayName` and `Description` | PASS |
| Section 6: `MyVSyncSetting : OptionsSetting<int>` | `OptionsSetting<TOption>` (public abstract), `SetOptions(TOption[], string[])` (protected), `SelectedOption` (public), `protected override void Apply()` (`BaseSetting.Apply` is `protected virtual`) | PASS |
| Section 6: `HudScaleApplier : SettingApplier<HudScaleSetting>` | `SettingApplier<TSetting>` (public abstract MonoBehaviour), `protected abstract void Apply(TSetting)` | PASS |
| Section 6: `HudScaleSetting : FloatSliderSetting` | `MinValue`, `MaxValue` (protected set), `DefaultValue` (protected set) | PASS |

## Notes (not FAILs)

- Ticket 10 lists "Changed" among the five daily calls. The library has no `SettingsActions.Changed`. The README uses `OnValueChanged` on the Setting (call 3) and `AnySettingChanged` in the "More" line. The README is correct. The ticket text is out of date.
- The ticket's "Done and verified" asks for code blocks to compile in an EditMode test. Not done here: this check reads the code only. A compile check is still open.
- The ticket's must-have 2 (XML doc comments on every public member of `SettingsActions`, the Setting base classes and `SettingApplier<TSetting>`) was not checked. It is outside this README check.

## Fixes needed in code

None.

## Wording fixes made

- `Modules/Settings/README.md`, section 4 step 2: "use my own menu" → "Use my own" (the real button text).

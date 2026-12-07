# Dependency Rules

<!-- layout new -->

A Dependency Rule decides whether a Setting is Available, from other Settings' values. Upscaler Quality, for example, is only Available while an upscaler is on.

> [!NOTE]
> Internal: read this to understand how Settings work. Game code does not call it.

<!-- type-header AbstractPixel.Settings.ISettingDependencyRule -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/DependencyRules/ISettingDependencyRule.cs" "Select the script" -->

## When you use it

Read this to understand why a Row is greyed out. You set rules on the Settings Page.

## Main parts

- `Evaluate()`: true when the Setting should be Available.

## Related

- [BaseSetting](BaseSetting.md)
- [Settings Page guide](../guide/settings-page.md#the-settings-page)

<!-- members AbstractPixel.Settings.ISettingDependencyRule -->

<!-- members AbstractPixel.Settings.DependencyRule_IntComparison -->

<!-- members AbstractPixel.Settings.DependencyRule_UpscalerOn -->

<!-- members AbstractPixel.Settings.DependencyRule_NoTemporalUpscaler -->

<!-- members AbstractPixel.Settings.ComparisonOperator -->

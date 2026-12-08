using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Step 4: the Ultra quality level. Only Graphics Preset needs it, so the page adds it when that Setting is picked
    /// and otherwise says it is not needed. (The shared window cannot hide a step by choice, so the page stays, short.)
    /// </summary>
    internal sealed class SettingsUltraPage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "Ultra quality level"; }
        }

        protected override string Intro
        {
            get { return "The Graphics Preset setting goes up to Ultra, so the project needs an Ultra quality level (copied from your highest one)."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            if (!SettingsPicker.NeedsUltra(context.Choices))
            {
                body.Add(Line("Not needed: you did not pick Graphics Preset, so your quality levels stay as they are."));
                return;
            }
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(context.Result.Copy.RegistryPath);
            string ultra = registry == null ? null : UltraQualityLevel.AddWhereMissing(registry);
            AssetDatabase.SaveAssets();
            body.Add(Line(ultra ?? "Ultra was already a quality level. Nothing changed."));
            body.Add(Line("See it in Project Settings > Quality."));
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            if (!SettingsPicker.NeedsUltra(context.Choices))
            {
                PreviewLine(preview, "Nothing: Graphics Preset is not picked.", false);
                return;
            }
            PreviewLine(preview, "Project Settings > Quality:", false);
            PreviewLine(preview, "Ultra", true);
        }
    }
}

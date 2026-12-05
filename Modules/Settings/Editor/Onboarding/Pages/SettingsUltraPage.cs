using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 3: the Ultra quality level. Create Settings added it on step 1; a run again checks it here.</summary>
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
            if (context.RunAgain && context.Result.UltraLine == null)
            {
                // Same as ticket 09's Create Settings on a found copy: add Ultra if missing.
                SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(context.Result.Copy.RegistryPath);
                string ultra = registry == null ? null : UltraQualityLevel.AddWhereMissing(registry);
                AssetDatabase.SaveAssets();
                context.Result = new CreateSettingsResult(context.Result.Copy, ultra);
            }
            body.Add(Note(context.Result.UltraLine ?? "Ultra was already a quality level. Nothing changed."));
            body.Add(Note("See it in Project Settings > Quality."));
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Project Settings > Quality:", false);
            PreviewLine(preview, "Ultra", true);
        }
    }
}

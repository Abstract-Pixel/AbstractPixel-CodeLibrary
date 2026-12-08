using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Step 3: when the game saves by itself.</summary>
    internal sealed class SaveAutosavePage : SaveOnboardingPage
    {
        public override string Title
        {
            get { return "Autosave"; }
        }

        protected override string Heading
        {
            get { return "Autosave"; }
        }

        protected override string Intro
        {
            get { return "Choose when the game saves by itself. You can still save any time from code."; }
        }

        protected override void BuildBody(VisualElement body, SaveOnboardingContext context)
        {
            body.Add(SettingField(context, "SaveOnQuit", "Save on quit"));
            body.Add(SettingField(context, "SaveOnFocusLoss", "Save on focus loss"));
            body.Add(SettingField(context, "SaveOnSceneUnload", "Save on scene unload"));
            VisualElement minutes = SettingField(context, "AutosaveIntervalMinutes", "Autosave minutes");
            minutes.tooltip = "0 means no timer.";
            body.Add(minutes);
        }

        public override void BuildPreview(VisualElement preview, SaveOnboardingContext context)
        {
            SaveSystemConfigSO config = context.Config;
            bool savesAtAll = config.SaveOnQuit || config.SaveOnFocusLoss || config.SaveOnSceneUnload || config.AutosaveIntervalMinutes > 0f;
            PreviewLine(preview, savesAtAll ? "The game saves:" : "The game saves only when your code asks.", false);
            if (config.SaveOnQuit)
            {
                PreviewLine(preview, "when it quits", false);
            }
            if (config.SaveOnFocusLoss)
            {
                PreviewLine(preview, "when the window loses focus", false);
            }
            if (config.SaveOnSceneUnload)
            {
                PreviewLine(preview, "when a scene unloads", false);
            }
            if (config.AutosaveIntervalMinutes > 0f)
            {
                PreviewLine(preview, "every " + config.AutosaveIntervalMinutes + " minutes", false);
            }
        }
    }
}

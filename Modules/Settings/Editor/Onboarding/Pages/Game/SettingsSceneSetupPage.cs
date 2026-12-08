using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Step 7: the scene needs a few parts for the Settings to work (the camera and the Volume). This page says what that is,
    /// where the button lives, offers to do the open scene now and asks the rule for future scenes.
    /// </summary>
    internal sealed class SettingsSceneSetupPage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "Set up your scene"; }
        }

        protected override string Intro
        {
            get { return "Settings such as Brightness and Motion Blur need a few parts in each scene: Post Processing on the camera and a Settings Volume. Scene setup adds them. It only adds, it never removes or moves anything."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            body.Add(Subheading("Now"));
            body.Add(Line("The Settings button in the Scene view toolbar does this for any scene, any time. You can also do the open scene right here."));
            Label result = new Label();
            result.AddToClassList("settings-ob-note");
            Button setUp = new Button(() => result.text = SetUpOpenScene());
            setUp.text = "Set up the open scene now";
            setUp.tooltip = "Adds the missing Settings parts to the scene that is open in the Editor, with Undo.";
            body.Add(setUp);
            body.Add(result);
            body.Add(Subheading("From now on"));
            RadioButtonGroup rule = new RadioButtonGroup(string.Empty, new System.Collections.Generic.List<string> { "Set up scenes automatically when I save them", "I will press the button myself" });
            rule.value = context.SetUpScenesOnSave ? 0 : 1;
            rule.tooltip = "The first adds the Settings parts every time you save a scene. You can change this later in the Scene view toolbar.";
            rule.RegisterValueChangedCallback(change =>
            {
                context.SetUpScenesOnSave = change.newValue == 0;
                context.Changed?.Invoke();
            });
            body.Add(rule);
        }

        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            SceneSetupSwitch.SetUpOnSave = context.SetUpScenesOnSave;
            return true;
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Scene setup:", false);
            PreviewLine(preview, context.SetUpScenesOnSave ? "Automatic on save" : "By the toolbar button", false);
        }

        private static string SetUpOpenScene()
        {
            int missing = SceneSetupRunner.MissingInOpenScene();
            if (missing == 0)
            {
                return "Nothing missing: the open scene is already set up.";
            }
            SceneSetupRunner.SetUpOpenScene();
            return "Done. The Console lists what was added. Save the scene to keep it.";
        }
    }
}

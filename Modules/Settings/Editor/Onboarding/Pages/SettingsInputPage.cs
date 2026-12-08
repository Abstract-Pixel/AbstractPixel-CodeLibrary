using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 6: which inputs the menu supports. Next writes the choice onto the menu copy.</summary>
    internal sealed class SettingsInputPage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "How players move in the menu"; }
        }

        protected override string Intro
        {
            get { return "Pick the inputs your menu supports. All three are on by default."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            body.Add(InputToggle("Keyboard", "Arrow keys move, Enter picks, Escape closes the menu.", context.KeyboardInput, context, value => context.KeyboardInput = value));
            body.Add(InputToggle("Controller", "D-pad or stick moves, A / Cross picks, B / Circle or Start closes the menu.", context.ControllerInput, context, value => context.ControllerInput = value));
            body.Add(InputToggle("Mouse", "Clicking works on every Row and button. Off turns the menu's click detection off.", context.MouseInput, context, value => context.MouseInput = value));
            body.Add(Note("Whatever you pick, the scene still needs an EventSystem for the menu to get input. The last page repeats this."));
        }

        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            bool found = SettingsMenuChoices.ApplyToPrefab(context.Result.Copy.MenuPath, context.GameManagementOpensMenu, context.KeyboardInput, context.ControllerInput, context.MouseInput);
            if (!found)
            {
                UnityEngine.Debug.LogError("[Settings] " + context.Result.Copy.MenuPath + " has no Settings Menu Opener, so the input choice was not saved. Add the Settings Menu Opener component to the menu, or run step 1 again.");
            }
            return true;
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Menu inputs:", false);
            PreviewLine(preview, "Keyboard: " + OnOff(context.KeyboardInput), false);
            PreviewLine(preview, "Controller: " + OnOff(context.ControllerInput), false);
            PreviewLine(preview, "Mouse: " + OnOff(context.MouseInput), false);
        }

        private static string OnOff(bool isOn)
        {
            return isOn ? "on" : "off";
        }

        private static Toggle InputToggle(string label, string tooltip, bool value, SettingsOnboardingContext context, System.Action<bool> set)
        {
            Toggle toggle = new Toggle(label);
            toggle.tooltip = tooltip;
            toggle.value = value;
            toggle.RegisterValueChangedCallback(change =>
            {
                set(change.newValue);
                context.CanContinue = context.KeyboardInput || context.ControllerInput || context.MouseInput;
                context.Changed?.Invoke();
            });
            return toggle;
        }
    }
}

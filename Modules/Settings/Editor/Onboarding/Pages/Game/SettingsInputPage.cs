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
            body.Add(InputToggle("Keyboard", "Arrow keys move, Enter picks, Escape closes the menu.", context.Menu.Keyboard, value => ChangeInput(context, () => context.Menu.Keyboard = value)));
            body.Add(InputToggle("Controller", "D-pad or stick moves, A / Cross picks, B / Circle or Start closes the menu.", context.Menu.Controller, value => ChangeInput(context, () => context.Menu.Controller = value)));
            body.Add(InputToggle("Mouse", "Clicking works on every Row and button. Off turns the menu's click detection off.", context.Menu.Mouse, value => ChangeInput(context, () => context.Menu.Mouse = value)));
            body.Add(Note("Whatever you pick, the scene still needs an EventSystem for the menu to get input. The last page repeats this."));
        }

        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            bool found = SettingsMenuChoices.ApplyToPrefab(context.Result.Copy.MenuPath, context.Menu);
            if (!found)
            {
                UnityEngine.Debug.LogError("[Settings] " + context.Result.Copy.MenuPath + " has no Settings Menu Opener, so the input choice was not saved. Add the Settings Menu Opener component to the menu, or run step 1 again.");
            }
            return true;
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Menu inputs:", false);
            PreviewLine(preview, "Keyboard: " + OnOff(context.Menu.Keyboard), false);
            PreviewLine(preview, "Controller: " + OnOff(context.Menu.Controller), false);
            PreviewLine(preview, "Mouse: " + OnOff(context.Menu.Mouse), false);
        }

        private static string OnOff(bool isOn)
        {
            return isOn ? "on" : "off";
        }

        // One change to the choice: Next stays off while every input is off, and the steps list shows the new state.
        private static void ChangeInput(SettingsOnboardingContext context, System.Action change)
        {
            change();
            context.CanContinue = context.Menu.AnyInput;
            context.Changed?.Invoke();
        }

        private static Toggle InputToggle(string label, string tooltip, bool value, System.Action<bool> changed)
        {
            Toggle toggle = new Toggle(label);
            toggle.tooltip = tooltip;
            toggle.value = value;
            toggle.RegisterValueChangedCallback(change => changed(change.newValue));
            return toggle;
        }
    }
}

using System;
using AbstractPixel.Core.Editor.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>Builds the welcome screen: logo, the module pill, one line and a Start button.</summary>
    internal static class OnboardingWelcomeScreen
    {
        internal static VisualElement Build(OnboardingWelcome _welcome, string _moduleName, VisualElement _pillIcon, Color? _pillAccent, OnboardingOpenOnce _openOnce, Action _start)
        {
            VisualElement screen = new VisualElement();
            screen.name = "welcomeScreen";
            screen.style.flexGrow = 1;
            screen.style.alignItems = Align.Center;
            screen.style.justifyContent = Justify.Center;
            screen.style.paddingLeft = 40;
            screen.style.paddingRight = 40;

            Image logo = new Image();
            logo.name = "logo";
            logo.image = Resources.Load<Texture2D>("AbstractPixelLogo");
            logo.scaleMode = ScaleMode.ScaleToFit;
            logo.style.width = 260;
            logo.style.height = 100;
            logo.style.marginBottom = 12;
            screen.Add(logo);

            screen.Add(SystemPill.Create(_moduleName, true, _pillIcon, _pillAccent));

            Label line = new Label(_welcome.Line);
            line.style.fontSize = 15;
            line.style.whiteSpace = WhiteSpace.Normal;
            line.style.unityTextAlign = TextAnchor.MiddleCenter;
            line.style.marginTop = 26;
            line.style.marginBottom = 26;
            line.style.maxWidth = 460;
            screen.Add(line);

            Button start = new Button(_start);
            start.name = "startButton";
            start.text = "Start";
            start.style.width = 140;
            start.style.height = 30;
            start.style.fontSize = 13;
            screen.Add(start);

            if (_openOnce != null)
            {
                screen.Add(DoNotShowAgain(_openOnce, _moduleName));
            }

            // Focus needs the panel, so it waits until the screen is shown. Then Enter presses Start.
            screen.RegisterCallback<AttachToPanelEvent>(_attachEvent =>
            {
                start.schedule.Execute(() => start.Focus());
            });
            return screen;
        }

        private static Toggle DoNotShowAgain(OnboardingOpenOnce _openOnce, string _moduleName)
        {
            Toggle toggle = new Toggle("Do not show again");
            toggle.AddToClassList("ob-welcome-option");
            toggle.tooltip = "Ticked: this window never opens by itself again, even if " + _moduleName + " is not set up. You can still open it from the menu.";
            toggle.SetValueWithoutNotify(_openOnce.IsTurnedOff);
            toggle.RegisterValueChangedCallback(_change => _openOnce.IsTurnedOff = _change.newValue);
            return toggle;
        }
    }
}

using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Preferences &gt; Abstract Pixel &gt; Game Management: tools for you, in this project.</summary>
    public static class GameManagementPreferencesProvider
    {
        public const string PagePath = "Preferences/Abstract Pixel/Game Management";
        internal const string AutoOpenToggleName = "autoOpenToggle";

        [SettingsProvider]
        public static SettingsProvider Create()
        {
            SettingsProvider provider = new SettingsProvider(PagePath, SettingsScope.User);
            provider.label = "Game Management";
            provider.keywords = new HashSet<string> { "game management", "state", "setup window", "onboarding", "welcome", "new project" };
            provider.activateHandler = (_search, _root) => _root.Add(BuildPage());
            return provider;
        }

        internal static VisualElement BuildPage()
        {
            VisualElement page = new VisualElement();
            page.style.paddingLeft = 10;
            page.style.paddingTop = 6;
            page.Add(AutoOpenToggle());
            return page;
        }

        // Writes the per-project value the welcome page's "Don't show again" also writes, and follows it.
        private static Toggle AutoOpenToggle()
        {
            Toggle toggle = new Toggle("Show the setup window in a new project");
            toggle.name = AutoOpenToggleName;
            toggle.tooltip = "For this project: opens the setup window once per Editor session while the project has no settings of its own.";
            toggle.labelElement.style.minWidth = 320;
            toggle.SetValueWithoutNotify(!OnboardingAutoOpen.IsTurnedOff);
            toggle.RegisterValueChangedCallback(_change => OnboardingAutoOpen.IsTurnedOff = !_change.newValue);
            System.Action refresh = () => toggle.SetValueWithoutNotify(!OnboardingAutoOpen.IsTurnedOff);
            toggle.RegisterCallback<AttachToPanelEvent>(_event => OnboardingAutoOpen.TurnedOffChanged += refresh);
            toggle.RegisterCallback<DetachFromPanelEvent>(_event => OnboardingAutoOpen.TurnedOffChanged -= refresh);
            return toggle;
        }
    }
}

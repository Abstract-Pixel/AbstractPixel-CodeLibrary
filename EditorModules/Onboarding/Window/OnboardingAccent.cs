using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>Colours a page's title, step count and main button with the module's accent.</summary>
    internal static class OnboardingAccent
    {
        internal static void Apply(VisualElement _root, Color? _accent)
        {
            if (!_accent.HasValue)
            {
                return;
            }
            Color accent = _accent.Value;
            Label title = _root.Q<Label>("pageTitle");
            if (title != null)
            {
                title.style.color = accent;
            }
            Label step = _root.Q<Label>("stepLabel");
            if (step != null)
            {
                step.style.color = accent;
            }
            Button main = _root.Q<Button>("nextButton") ?? _root.Q<Button>("startButton");
            if (main != null)
            {
                main.style.backgroundColor = accent;
                main.style.color = Color.white;
            }
        }
    }
}

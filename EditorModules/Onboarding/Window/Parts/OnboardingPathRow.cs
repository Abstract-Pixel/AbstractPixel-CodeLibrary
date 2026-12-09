using System;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>A small label, the path in a chip (never cut, wraps at "/") and a Select button that finds the asset in the Project window.</summary>
    public static class OnboardingPathRow
    {
        public static VisualElement Create(string _label, string _path, Action _select)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("ob-path-row");
            Label label = new Label(_label);
            label.AddToClassList("ob-path-row__label");
            row.Add(label);

            VisualElement line = new VisualElement();
            line.AddToClassList("ob-path-row__line");
            VisualElement chipHost = new VisualElement();
            chipHost.AddToClassList("ob-path-row__chip");
            OnboardingPreview.PathChip(chipHost, _path);
            line.Add(chipHost);

            Button select = new Button(_select);
            select.text = "Select";
            select.tooltip = "Selects " + _path + " in the Project window";
            select.AddToClassList("ob-path-row__select");
            line.Add(select);
            row.Add(line);
            return row;
        }
    }
}

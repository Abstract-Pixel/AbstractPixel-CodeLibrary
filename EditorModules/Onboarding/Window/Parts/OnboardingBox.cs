using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// The card every setup window's last page puts one topic in ("What was set up", "These Settings need a package"): a dark
    /// bordered box with an optional bold heading. Add the content to the returned box.
    /// </summary>
    public static class OnboardingBox
    {
        public static VisualElement Create(string _heading)
        {
            VisualElement box = new VisualElement();
            box.AddToClassList("ob-box");
            if (!string.IsNullOrEmpty(_heading))
            {
                Label heading = new Label(_heading);
                heading.AddToClassList("ob-box__heading");
                box.Add(heading);
            }
            return box;
        }

        /// <summary>A thin line to put between two boxes or two numbered blocks.</summary>
        public static VisualElement Separator()
        {
            VisualElement line = new VisualElement();
            line.AddToClassList("ob-box__separator");
            return line;
        }
    }
}

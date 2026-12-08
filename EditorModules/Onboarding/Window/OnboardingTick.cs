using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>The "All set" mark for the last page: a green circle with a tick that pops in, and an optional title under it.</summary>
    public static class OnboardingTick
    {
        public static VisualElement Create(string _title)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("ob-tick-row");

            VisualElement circle = new VisualElement();
            circle.AddToClassList("ob-tick");
            Label mark = new Label("✓");
            mark.AddToClassList("ob-tick__mark");
            circle.Add(mark);
            row.Add(circle);

            if (!string.IsNullOrEmpty(_title))
            {
                Label title = new Label(_title);
                title.AddToClassList("ob-tick__label");
                row.Add(title);
            }

            circle.RegisterCallback<AttachToPanelEvent>(_event => circle.schedule.Execute(() => circle.AddToClassList("ob-tick--shown")).ExecuteLater(40));
            return row;
        }
    }
}

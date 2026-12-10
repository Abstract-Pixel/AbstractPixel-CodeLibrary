using System;
using AbstractPixel.EditorModules.Onboarding;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// Step 6: the two scene opening preferences, written as soon as they change; they are per user, not project settings.
    /// The one step a run again shows, so the preferences are easy to find again.
    /// </summary>
    internal sealed class SceneOpeningScenesPage : SceneOnboardingPage
    {
        private const string ChangeLaterText = "Change them later: run setup again (Tools > External Project Tools > Scene System > Set Up Scene System), Edit > Preferences > Abstract Pixel > Scenes, or the scene picker's footer.";

        protected override string Heading
        {
            get { return "Opening Scenes"; }
        }

        protected override string Intro
        {
            get { return "What else opens when you open a scene in the Editor."; }
        }

        protected override string Topic
        {
            get { return SceneSystemDocTopics.SetupOpeningScenes; }
        }

        protected override string[] NewWords
        {
            get { return SceneSystemTerms.WordsPerStep[6]; }
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            _body.Add(OpeningToggle(SceneOpeningPreferences.MainSceneWithGroupLabel,
                SceneSystemTerms.WithTerms(SceneOpeningPreferences.MainSceneWithGroupTooltip, SceneSystemTerms.SceneGroup, SceneSystemTerms.StartSceneGroup),
                SceneOpeningPreferences.MainSceneWithGroup, _value => SceneOpeningPreferences.MainSceneWithGroup = _value));
            _body.Add(OpeningToggle(SceneOpeningPreferences.NoGroupSceneWithDefaultSetLabel,
                SceneSystemTerms.WithTerms(SceneOpeningPreferences.NoGroupSceneWithDefaultSetTooltip, SceneSystemTerms.SceneSet),
                SceneOpeningPreferences.NoGroupSceneWithDefaultSet, _value => SceneOpeningPreferences.NoGroupSceneWithDefaultSet = _value));
            _body.Add(Note(SceneOpeningPreferencesProvider.PlayNote));
            _body.Add(Note(ChangeLaterText));
        }

        private VisualElement OpeningToggle(string _label, string _tooltip, bool _value, Action<bool> _changed)
        {
            Toggle toggle = new Toggle();
            toggle.text = _label;
            toggle.tooltip = _tooltip;
            toggle.style.marginBottom = 4;
            toggle.SetValueWithoutNotify(_value);
            toggle.RegisterValueChangedCallback(_change =>
            {
                _changed(_change.newValue);
                AnswerChanged();
            });
            return toggle;
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, "Opening a main scene: " + OnOff(SceneOpeningPreferences.MainSceneWithGroup));
            OnboardingPreview.Text(_preview, "Opening a scene in no scene group: " + OnOff(SceneOpeningPreferences.NoGroupSceneWithDefaultSet));
            OnboardingPreview.Text(_preview, "Saved for you only, not for the project.");
        }

        private static string OnOff(bool _on)
        {
            return _on ? "opens more scenes" : "opens only that scene";
        }
    }
}

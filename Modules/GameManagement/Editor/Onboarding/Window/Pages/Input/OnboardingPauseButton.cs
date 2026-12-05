using System;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The one button that adds a Pause action to the input asset. It sits on the Input page and on the last page, only while the asset
    /// has no Pause action, and nothing in the asset changes until it is clicked.
    /// </summary>
    internal static class OnboardingPauseButton
    {
        /// <summary>
        /// A warning-style row with the button, or an empty element when the asset is null, not a project file or already has a Pause action.
        /// <paramref name="_added"/> runs after a click with the new reference (the row then says what was done).
        /// </summary>
        internal static VisualElement Create(InputActionAsset _asset, Action<InputActionReference> _added)
        {
            VisualElement host = new VisualElement();
            if (!CanOffer(_asset))
            {
                return host;
            }
            VisualElement body;
            VisualElement row = OnboardingWarningRow.Create(out body);
            Label text = new Label("The input asset " + _asset.name + " has no Pause action, so no key opens Pause.");
            text.AddToClassList("gm-note-text");
            body.Add(text);
            Button button = new Button();
            button.text = OnboardingPauseAction.ButtonText(_asset);
            button.AddToClassList("gm-primary-button");
            button.style.alignSelf = Align.FlexStart;
            button.style.whiteSpace = WhiteSpace.Normal;
            button.style.marginLeft = 0;
            button.style.marginTop = 6;
            button.style.paddingTop = 4;
            button.style.paddingBottom = 4;
            button.clicked += () =>
            {
                InputActionReference added = OnboardingPauseAction.AddTo(_asset);
                if (added == null)
                {
                    text.text = "The Pause action could not be added to " + _asset.name + ". Add one by hand in the Input Actions window.";
                    return;
                }
                button.style.display = DisplayStyle.None;
                text.text = "Added a Pause action (Esc and gamepad Start) to " + _asset.name + " in the map " + OnboardingPauseAction.MAP_NAME + ". Undo (Ctrl+Z) removes it.";
                _added?.Invoke(added);
            };
            body.Add(button);
            host.Add(row);
            return host;
        }

        private static bool CanOffer(InputActionAsset _asset)
        {
            if (_asset == null)
            {
                return false;
            }
            string path = UnityEditor.AssetDatabase.GetAssetPath(_asset);
            return path.StartsWith("Assets/", StringComparison.Ordinal) && OnboardingPauseAction.IsMissing(OnboardingInputDefaults.ReferencesOf(_asset));
        }
    }
}

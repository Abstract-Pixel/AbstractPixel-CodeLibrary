using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// A long help text in a small box with a close button. Closing hides it for good (per user) and the "Show help" switch brings
    /// it back. Every long help text in the Game Management windows is one of these. Short hints and problems that name a fix are not:
    /// they stay visible. The root element has no size of its own, so a caller may hide it too.
    /// </summary>
    internal class ClosableHelpBox : VisualElement
    {
        private readonly string key;

        public ClosableHelpBox(string _key, string _text)
        {
            key = _key;
            Content = new VisualElement();
            Content.style.flexDirection = FlexDirection.Row;
            Content.style.alignItems = Align.FlexStart;
            Content.style.marginTop = 4;
            Content.style.marginBottom = 4;
            Content.style.paddingLeft = 8;
            Content.style.paddingRight = 2;
            Content.style.paddingTop = 4;
            Content.style.paddingBottom = 4;
            Content.style.backgroundColor = new Color(1f, 1f, 1f, 0.06f);
            Content.style.borderLeftWidth = 3;
            Content.style.borderLeftColor = new Color(0.27f, 0.55f, 0.59f, 0.9f);
            Content.style.borderTopRightRadius = 3;
            Content.style.borderBottomRightRadius = 3;

            Label label = new Label(_text);
            label.enableRichText = true;
            label.style.flexGrow = 1;
            label.style.flexShrink = 1;
            label.style.flexBasis = 0;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.fontSize = 11;
            label.style.color = new Color(0.78f, 0.78f, 0.78f, 1f);
            Content.Add(label);

            Button close = new Button(Close) { text = "\u00D7", tooltip = "Hide this help. Turn on Show help to see it again (Edit > Preferences > Abstract Pixel > Game Management, or the Show help switch at the top of the state inspector)." };
            close.style.flexShrink = 0;
            close.style.width = 18;
            close.style.height = 18;
            close.style.marginLeft = 4;
            close.style.marginRight = 2;
            close.style.marginTop = 0;
            close.style.marginBottom = 0;
            close.style.paddingLeft = 0;
            close.style.paddingRight = 0;
            close.style.paddingTop = 0;
            close.style.paddingBottom = 0;
            close.style.unityTextAlign = TextAnchor.MiddleCenter;
            Content.Add(close);
            Add(Content);

            Refresh();
            HelpBoxPreferences.Changed += Refresh;
            RegisterCallback<AttachToPanelEvent>(_event =>
            {
                HelpBoxPreferences.Changed -= Refresh;
                HelpBoxPreferences.Changed += Refresh;
                Refresh();
            });
            RegisterCallback<DetachFromPanelEvent>(_event => HelpBoxPreferences.Changed -= Refresh);
        }

        /// <summary>The box itself. Hidden when the box is closed or the switch is off.</summary>
        internal VisualElement Content { get; }

        internal bool IsShowing
        {
            get { return Content.style.display != DisplayStyle.None; }
        }

        internal void Close()
        {
            HelpBoxPreferences.Close(key);
        }

        private void Refresh()
        {
            Content.style.display = HelpBoxPreferences.IsVisible(key) ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}

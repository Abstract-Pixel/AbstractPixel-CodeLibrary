using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// One numbered item of a list on a setup window's last page: a round number on the left, the title in bold, and a column
    /// the caller fills (a line of text, a warning, a button). Game Management's "Still yours to do" and the Settings "These
    /// Settings need a package" list are made of these, so both read the same.
    /// </summary>
    public static class OnboardingNumberedBlock
    {
        /// <summary>Makes the block. Add the rest of the item to <paramref name="_words"/>.</summary>
        public static VisualElement Create(int _number, string _title, out VisualElement _words)
        {
            VisualElement block = new VisualElement();
            block.AddToClassList("ob-numbered");

            Label number = new Label(_number.ToString());
            number.AddToClassList("ob-numbered__badge");
            block.Add(number);

            _words = new VisualElement();
            _words.AddToClassList("ob-numbered__words");
            Label title = new Label(_title);
            title.AddToClassList("ob-numbered__title");
            _words.Add(title);
            block.Add(_words);
            return block;
        }

        /// <summary>The common case: a number, a title and one line under it.</summary>
        public static VisualElement Create(int _number, string _title, string _text)
        {
            VisualElement words;
            VisualElement block = Create(_number, _title, out words);
            Label text = new Label(_text);
            text.AddToClassList("ob-numbered__text");
            words.Add(text);
            return block;
        }
    }
}

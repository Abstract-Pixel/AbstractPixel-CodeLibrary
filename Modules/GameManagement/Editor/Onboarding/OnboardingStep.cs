namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>One short step for the developer on the last Setup page: a name shown in bold and one short line.</summary>
    public class OnboardingStep
    {
        public string Name;
        public string Text;

        public OnboardingStep(string _name, string _text)
        {
            Name = _name;
            Text = _text;
        }
    }
}

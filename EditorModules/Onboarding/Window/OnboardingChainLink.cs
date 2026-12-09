namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>One setup in the chain a window shows above its steps, for example "Save System". A chain joins setups that must all be done.</summary>
    public sealed class OnboardingChainLink
    {
        public readonly string Name;
        public readonly bool IsDone;

        public OnboardingChainLink(string _name, bool _isDone)
        {
            Name = _name;
            IsDone = _isDone;
        }
    }
}

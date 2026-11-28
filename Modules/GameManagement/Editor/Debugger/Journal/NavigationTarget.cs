namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Where a click on a journal row goes: an object to select, or the reason there is none.</summary>
    internal struct NavigationTarget
    {
        public UnityEngine.Object Target;

        /// <summary>The plain sentence for the tooltip when the link is greyed. Empty when the link works.</summary>
        public string WhyNot;

        public bool CanGo
        {
            get { return Target != null; }
        }

        public static NavigationTarget To(UnityEngine.Object _target)
        {
            return new NavigationTarget { Target = _target, WhyNot = string.Empty };
        }

        public static NavigationTarget Cannot(string _why)
        {
            return new NavigationTarget { WhyNot = _why };
        }
    }
}

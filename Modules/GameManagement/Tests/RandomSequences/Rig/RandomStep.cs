namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>One thing the generator asks of the machine.</summary>
    public struct RandomStep
    {
        public RandomStepKind Kind;
        public StateSO State;
        public double Seconds;

        public override string ToString()
        {
            string stateName = State == null ? "null" : State.name;
            switch (Kind)
            {
                case RandomStepKind.Request:
                case RandomStepKind.Leave:
                    return $"{Kind}({stateName})";
                case RandomStepKind.AdvanceClock:
                    return $"AdvanceClock({Seconds:0.00}s)";
                default:
                    return Kind.ToString();
            }
        }
    }

    /// <summary>The kinds of step the generator picks from. Back leaves the top state, like a Back requester.</summary>
    public enum RandomStepKind
    {
        Request,
        Leave,
        Back,
        SkipDelay,
        SceneChange,
        AdvanceClock
    }
}

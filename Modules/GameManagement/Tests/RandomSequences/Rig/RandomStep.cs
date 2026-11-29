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
}

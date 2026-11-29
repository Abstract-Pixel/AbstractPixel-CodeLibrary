namespace AbstractPixel.GameManagement
{
    /// <summary>One thing the machine was asked to do. Waits in the queue until the steps before it are done.</summary>
    internal struct MachineStep
    {
        public MachineStepKind Kind;
        public StateSO State;
        public string Requester;
        public UnityEngine.Object RequesterObject;

        public override string ToString()
        {
            string stateName = State == null ? "no state" : State.name;
            return $"{Kind} {stateName} by '{Requester}'";
        }
    }

    internal enum MachineStepKind
    {
        Request,
        Leave,
        LeaveOnSceneChange,
        SkipDelay,
    }
}

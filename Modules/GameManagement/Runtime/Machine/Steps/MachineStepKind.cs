namespace AbstractPixel.GameManagement
{
    /// <summary>What a queued machine step does.</summary>
    internal enum MachineStepKind
    {
        Request,
        Leave,
        LeaveOnSceneChange,
        SkipDelay,
    }
}

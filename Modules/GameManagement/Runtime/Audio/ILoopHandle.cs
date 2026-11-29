namespace AbstractPixel.GameManagement
{
    /// <summary>A sound that keeps playing until stopped. The audio trigger wraps its BroAudio player in one, so the loop rules can be tested without audio.</summary>
    internal interface ILoopHandle
    {
        bool IsActive { get; }

        void Stop();
    }
}

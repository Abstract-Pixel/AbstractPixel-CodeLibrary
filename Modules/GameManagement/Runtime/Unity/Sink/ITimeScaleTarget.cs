namespace AbstractPixel.GameManagement
{
    /// <summary>Where the time scale is written. Unity's is <see cref="UnityTimeScaleTarget"/>; tests use a field.</summary>
    public interface ITimeScaleTarget
    {
        /// <summary>The time scale to read and set.</summary>
        float TimeScale { get; set; }
    }
}

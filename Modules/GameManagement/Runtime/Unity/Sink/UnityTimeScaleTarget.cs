using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Writes <see cref="Time.timeScale"/>.</summary>
    public class UnityTimeScaleTarget : ITimeScaleTarget
    {
        /// <summary>Reads and sets Unity's Time.timeScale.</summary>
        public float TimeScale
        {
            get { return Time.timeScale; }
            set { Time.timeScale = value; }
        }
    }
}

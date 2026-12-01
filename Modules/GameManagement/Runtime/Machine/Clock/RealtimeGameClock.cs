using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Unscaled realtime since startup.</summary>
    public class RealtimeGameClock : IGameClock
    {
        /// <summary>Real time in seconds, not changed by the time scale.</summary>
        public double Now
        {
            get { return Time.realtimeSinceStartupAsDouble; }
        }
    }
}

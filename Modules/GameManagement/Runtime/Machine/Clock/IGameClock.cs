using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Realtime seconds for execution delays.</summary>
    public interface IGameClock
    {
        /// <summary>The current time in seconds.</summary>
        double Now { get; }
    }
}

using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Sends its request when <see cref="Raise"/> is called from a UnityEvent, an animation event or a script.</summary>
    [AddComponentMenu("Abstract Pixel/Game Management/Event Requester")]
    public class EventRequester : StateRequesterBase
    {
        /// <summary>Asks for the state now. Call it from a UnityEvent or from your own code.</summary>
        public void Raise()
        {
            Fire();
        }
    }
}

namespace AbstractPixel.GameManagement
{
    /// <summary>Checks a yes-or-no question each frame and sends its request once each time the answer turns to yes.</summary>
    /// <remarks>Derive from it and write <see cref="IsMet"/>, for example "the car's health is zero".</remarks>
    public abstract class PollRequester : StateRequesterBase
    {
        private readonly PollBecameTrueCheck edge = new PollBecameTrueCheck();

        /// <summary>Return true while the requester should ask for its state.</summary>
        protected abstract bool IsMet();

        /// <summary>Checks every frame and asks for the state when IsMet turns true.</summary>
        protected virtual void Update()
        {
            if (edge.Check(IsMet()))
            {
                Fire();
            }
        }
    }
}

namespace AbstractPixel.GameManagement
{
    /// <summary>True once when a value turns from false to true, so a poll does not send a request every frame.</summary>
    public class PollBecameTrueCheck
    {
        private bool wasMet;

        /// <summary>True once, on the call where the value changes from false to true.</summary>
        public bool Check(bool _isMet)
        {
            bool isNewlyMet = _isMet && !wasMet;
            wasMet = _isMet;
            return isNewlyMet;
        }
    }
}

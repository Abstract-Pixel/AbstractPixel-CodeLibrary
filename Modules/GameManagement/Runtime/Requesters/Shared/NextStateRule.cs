namespace AbstractPixel.GameManagement
{
    /// <summary>When one state leaves, request another, for example "when Intro leaves, go to Play". Plain C#, so it is testable.</summary>
    public class NextStateRule
    {
        private readonly StateSO whenLeaves;
        private readonly StateSO goTo;
        private readonly string requester;
        private readonly UnityEngine.Object requesterObject;

        public NextStateRule(StateSO _whenLeaves, StateSO _goTo, string _requester)
        {
            whenLeaves = _whenLeaves;
            goTo = _goTo;
            requester = _requester;
        }

        /// <summary>The component's name goes in the journal and the debugger window can select it.</summary>
        public NextStateRule(StateSO _whenLeaves, StateSO _goTo, UnityEngine.Component _requester)
            : this(_whenLeaves, _goTo, _requester.name)
        {
            requesterObject = _requester;
        }

        /// <summary>Starts listening for the event that opens the next state.</summary>
        public void Bind()
        {
            GameStates.Changed -= HandleChanged;
            GameStates.Changed += HandleChanged;
        }

        /// <summary>Stops listening.</summary>
        public void Unbind()
        {
            GameStates.Changed -= HandleChanged;
        }

        private void HandleChanged(TransitionRecord _record)
        {
            if (_record.Kind == TransitionKind.Left && _record.State == whenLeaves && goTo != null)
            {
                GameStates.Request(goTo, requester, requesterObject);
            }
        }
    }
}

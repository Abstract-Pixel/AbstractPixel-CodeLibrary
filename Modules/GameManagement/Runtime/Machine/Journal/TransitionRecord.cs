using System;
using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>One step of the machine: what was asked, by whom, the result and why, the stack and effects around it.</summary>
    public class TransitionRecord
    {
        public TransitionKind Kind;
        public StateSO State;
        public string Requester;
        public string Reason;
        public double Time;
        public StateSO[] StackBefore = new StateSO[0];
        public StateSO[] StackAfter = new StateSO[0];
        public GameEffects EffectsBefore;
        public GameEffects EffectsAfter;

        private WeakReference requesterObject;

        /// <summary>The kind of component that asked (for example a back requester), or null. A type, so it costs nothing and keeps nothing alive.</summary>
        public Type RequesterType;

        /// <summary>The object that asked, or null when none was given or it is gone. Held weakly, so the journal never keeps it alive.</summary>
        public UnityEngine.Object RequesterObject
        {
            get
            {
                UnityEngine.Object target = requesterObject != null ? requesterObject.Target as UnityEngine.Object : null;
                return target != null ? target : null;
            }
        }

        /// <summary>True when an object was given with the request, even if it has been destroyed since.</summary>
        public bool HadRequesterObject
        {
            get { return requesterObject != null; }
        }

        internal void RememberRequesterObject(UnityEngine.Object _object)
        {
            requesterObject = _object != null ? new WeakReference(_object) : null;
        }

        public bool Accepted
        {
            get { return Kind != TransitionKind.Refused; }
        }

        public override string ToString()
        {
            string name = State != null ? State.name : "(none)";
            string reason = string.IsNullOrEmpty(Reason) ? string.Empty : ": " + Reason;
            return $"{Time:0.00}s {Kind} {name} by {Requester}{reason}";
        }
    }
}

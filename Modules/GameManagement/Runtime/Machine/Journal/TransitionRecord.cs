using System;
using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>One step of the machine: what was asked, by whom, the result and why, the stack and effects around it.</summary>
    public class TransitionRecord
    {
        /// <summary>What happened: entered, left, refused and so on.</summary>
        public TransitionKind Kind;
        /// <summary>The state the step was about.</summary>
        public StateSO State;
        /// <summary>The name of whoever asked.</summary>
        public string Requester;
        /// <summary>Why a step was refused. Empty when it was accepted.</summary>
        public string Reason;
        /// <summary>When the step happened, in seconds since the game started. The time scale does not change it.</summary>
        public double Time;
        /// <summary>The stack before the step, bottom first.</summary>
        public StateSO[] StackBefore = new StateSO[0];
        /// <summary>The stack after the step, bottom first.</summary>
        public StateSO[] StackAfter = new StateSO[0];
        /// <summary>The effects before the step.</summary>
        public GameEffects EffectsBefore;
        /// <summary>The effects after the step.</summary>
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

        /// <summary>Builds the record of one step. The requester object is stored only in the Editor, where the debugger window selects it.</summary>
        internal static TransitionRecord Create(TransitionKind _kind, StateSO _state, string _requester, string _reason, double _time, StateSO[] _before, StateSO[] _after, GameEffects _effectsBefore, GameEffects _effectsAfter, UnityEngine.Object _requesterObject)
        {
            TransitionRecord record = new TransitionRecord
            {
                Kind = _kind,
                State = _state,
                Requester = _requester,
                Reason = _reason,
                Time = _time,
                StackBefore = _before,
                StackAfter = _after,
                EffectsBefore = _effectsBefore,
                EffectsAfter = _effectsAfter,
            };
            // A reference check, not Unity's null check: a destroyed requester still says what kind it was.
            record.RequesterType = (object)_requesterObject != null ? _requesterObject.GetType() : null;
#if UNITY_EDITOR
            record.RememberRequesterObject(_requesterObject);
#endif
            return record;
        }

        internal void RememberRequesterObject(UnityEngine.Object _object)
        {
            requesterObject = _object != null ? new WeakReference(_object) : null;
        }

        /// <summary>True unless the step was refused.</summary>
        public bool Accepted
        {
            get { return Kind != TransitionKind.Refused; }
        }

        /// <summary>The step as one line of text.</summary>
        public override string ToString()
        {
            string name = State != null ? State.name : "(none)";
            string reason = string.IsNullOrEmpty(Reason) ? string.Empty : ": " + Reason;
            return $"{Time:0.00}s {Kind} {name} by {Requester}{reason}";
        }
    }
}

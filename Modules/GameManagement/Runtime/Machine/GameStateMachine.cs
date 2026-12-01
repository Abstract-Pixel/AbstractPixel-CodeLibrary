using System;
using System.Collections.Generic;
using System.Linq;

namespace AbstractPixel.GameManagement
{
    /// <summary>Decides which states are active and what effects apply. Plain C#: build it with a catalog, a clock and an effect sink.</summary>
    /// <remarks>
    /// - The stack holds at most one main state at the bottom and its open sub-states above it. The last one is the top state.
    /// - Requests and leaves made while a step runs (for example from a Changed handler) wait in a queue and run in order.
    /// - A call runs at most <see cref="MaxStepsPerCall"/> steps. Past that the machine stops, logs the loop and clears the queue.
    /// - A request refused because a higher main state is active becomes a pending request, tried again when that state is gone.
    /// - A handler or an effect step that throws is logged. The machine carries on.
    /// - Effects are worked out from the stack each time, never saved and restored.
    /// </remarks>
    public class GameStateMachine
    {
        /// <summary>The most steps one call may run. A normal call runs a handful, so only a loop reaches it.</summary>
        internal const int MaxStepsPerCall = 200;

        private readonly GameManagementSettings settings;
        private readonly IGameClock clock;
        private readonly IGameEffectSink sink;
        private readonly List<StateSO> stack = new List<StateSO>();
        private readonly Queue<MachineStep> queue = new Queue<MachineStep>();
        private readonly PendingRequests pending = new PendingRequests();
        private readonly HandlerGuard handlerGuard = new HandlerGuard();
        private bool isRunningSteps;
        private double delayEndsAt = -1;
        private GameEffects lastApplied;
        private UnityEngine.Object stepRequesterObject;

        /// <summary>Every step: entered, left, applied or refused (with the reason). Repeats and leaves of inactive states raise nothing.</summary>
        public event Action<TransitionRecord> Changed;

        /// <summary>The top state's effects were applied: its delay ended, or a sub-state above it closed.</summary>
        public event Action<StateSO> Applied;

        /// <summary>The record of every step this machine took, refusals included.</summary>
        public TransitionJournal Journal { get; }

        public GameStateMachine(GameManagementSettings _settings, IGameClock _clock, IGameEffectSink _sink)
        {
            settings = _settings;
            clock = _clock;
            sink = _sink;
            Journal = new TransitionJournal(Math.Max(8, _settings.JournalSize));
        }

        /// <summary>The state in control, or null when none is active.</summary>
        public StateSO Top
        {
            get { return stack.Count == 0 ? null : stack[stack.Count - 1]; }
        }

        /// <summary>The active states, bottom (main state) to top.</summary>
        public IReadOnlyList<StateSO> Stack
        {
            get { return stack; }
        }

        /// <summary>The effects in force now. A null field was never set.</summary>
        internal GameEffects AppliedEffects
        {
            get { return lastApplied; }
        }

        /// <summary>The settings this machine was built from.</summary>
        internal GameManagementSettings Settings
        {
            get { return settings; }
        }

        /// <summary>The effect sink this machine applies through.</summary>
        internal IGameEffectSink Sink
        {
            get { return sink; }
        }

        /// <summary>True while the top state waits for its execution delay before applying effects.</summary>
        public bool IsInDelay
        {
            get { return delayEndsAt >= 0; }
        }

        /// <summary>True when this machine was built from the given settings asset.</summary>
        public bool UsesSettings(GameManagementSettings _settings)
        {
            return settings == _settings;
        }

        /// <summary>True when the state is anywhere in the stack, not only on top.</summary>
        public bool IsActive(StateSO _state)
        {
            return stack.Contains(_state);
        }

        /// <summary>Asks to open the state. It is refused with a reason in the journal when the rules say no.</summary>
        /// <param name="_requester">A name for the journal.</param>
        /// <param name="_requesterObject">Optional. The object that asked, so the debugger window can select it. Never kept alive by the journal.</param>
        public void Request(StateSO _state, string _requester = "", UnityEngine.Object _requesterObject = null)
        {
            Enqueue(new MachineStep { Kind = MachineStepKind.Request, State = _state, Requester = _requester, RequesterObject = _requesterObject });
        }

        /// <summary>Asks to close the state. It is refused with a reason in the journal when the rules say no.</summary>
        public void Leave(StateSO _state, string _requester = "", UnityEngine.Object _requesterObject = null)
        {
            Enqueue(new MachineStep { Kind = MachineStepKind.Leave, State = _state, Requester = _requester, RequesterObject = _requesterObject });
        }

        /// <summary>Called on a scene change: states marked to leave on scene change leave, and a pending delay is cancelled with them.</summary>
        public void LeaveOnSceneChange()
        {
            Enqueue(new MachineStep { Kind = MachineStepKind.LeaveOnSceneChange, Requester = "Scene change" });
        }

        /// <summary>Ends the top state's execution delay now.</summary>
        public void SkipDelay()
        {
            Enqueue(new MachineStep { Kind = MachineStepKind.SkipDelay, Requester = "Skip delay" });
        }

        /// <summary>Call every frame: applies the top state's effects once its delay is over.</summary>
        public void Tick()
        {
            if (IsInDelay && clock.Now >= delayEndsAt)
            {
                SkipDelay();
            }
        }

        private void Enqueue(MachineStep _step)
        {
            queue.Enqueue(_step);
            if (isRunningSteps)
            {
                return;
            }

            isRunningSteps = true;
            handlerGuard.StartRun();
            try
            {
                RunQueuedSteps();
            }
            finally
            {
                isRunningSteps = false;
            }
        }

        private void RunQueuedSteps()
        {
            int stepsRun = 0;
            MachineStep lastStep = default(MachineStep);
            while (queue.Count > 0)
            {
                if (stepsRun >= MaxStepsPerCall)
                {
                    StopRunaway(lastStep);
                    return;
                }
                stepsRun++;
                lastStep = queue.Dequeue();
                RunGuarded(lastStep);
            }
        }

        private void RunGuarded(MachineStep _step)
        {
            try
            {
                Run(_step);
            }
            catch (Exception exception)
            {
                stepRequesterObject = null;
                UnityEngine.Debug.LogError($"[Game management] The step '{_step}' threw an exception inside the machine. The machine carried on with the next step. Please report it. {exception}");
            }
        }

        private void StopRunaway(MachineStep _lastStep)
        {
            UnityEngine.Debug.LogError($"[Game management] Stopped after {MaxStepsPerCall} steps in one call (step limit). The last step was '{_lastStep}'. A Changed handler or a Next State rule keeps asking again, for example by answering a refusal with another Request. Fix that handler. The {queue.Count} waiting steps were dropped.");
            queue.Clear();
            pending.Clear();
        }

        private void Run(MachineStep _step)
        {
            stepRequesterObject = _step.RequesterObject;
            switch (_step.Kind)
            {
                case MachineStepKind.Request:
                    RunRequest(_step);
                    break;
                case MachineStepKind.Leave:
                    RunLeave(_step.State, _step.Requester);
                    break;
                case MachineStepKind.LeaveOnSceneChange:
                    RunLeaveOnSceneChange(_step.Requester);
                    break;
                case MachineStepKind.SkipDelay:
                    if (IsInDelay)
                    {
                        delayEndsAt = -1;
                        ApplyEffects(_step.Requester);
                    }
                    break;
            }

            RetryPendingRequests();

            // Only the step being run may hold its requester, or the machine would keep the last one alive for the whole session.
            stepRequesterObject = null;
        }

        private void RetryPendingRequests()
        {
            foreach (MachineStep step in pending.TakeReady(IsActive))
            {
                queue.Enqueue(step);
            }
        }

        private void RunRequest(MachineStep _step)
        {
            StateSO state = _step.State;
            string requester = _step.Requester;
            if (state == null)
            {
                RefuseSetupMistake(null, requester, RefusalText.NoState());
                return;
            }
            if (IsActive(state))
            {
                return;
            }
            if (settings.Catalog == null)
            {
                RefuseSetupMistake(state, requester, RefusalText.NoCatalog());
                return;
            }
            if (!settings.Catalog.Contains(state))
            {
                RefuseSetupMistake(state, requester, RefusalText.NotInCatalog(state));
                return;
            }
            if (IsInDelay)
            {
                Refuse(state, requester, RefusalText.InDelay(Top));
                return;
            }

            bool isSubState = state.Parents.Count > 0;
            if (isSubState)
            {
                if (Top == null || !state.Parents.Contains(Top))
                {
                    Refuse(state, requester, RefusalText.NeedsParentOnTop(state));
                    return;
                }
            }
            else if (stack.Count > 0)
            {
                StateSO main = stack[0];
                if (settings.Catalog.Outranks(main, state))
                {
                    Refuse(state, requester, RefusalText.LowerThanActive(state, main));
                    pending.Keep(_step, main);
                    return;
                }
                CloseFrom(0, requester);
            }

            Enter(state, requester);
        }

        private void RunLeave(StateSO _state, string _requester)
        {
            int index = stack.IndexOf(_state);
            if (index < 0)
            {
                return;
            }
            CloseFrom(index, _requester);
            ApplyEffects(_requester);
        }

        private void RunLeaveOnSceneChange(string _requester)
        {
            int firstToLeave = stack.FindIndex(_state => _state.DisableStateOnSceneChange);
            if (firstToLeave < 0)
            {
                return;
            }
            CloseFrom(firstToLeave, _requester);
            ApplyEffects(_requester);
        }

        /// <summary>Closes the stack from the given index up, top down, one journaled step each.</summary>
        private void CloseFrom(int _index, string _requester)
        {
            while (stack.Count > _index)
            {
                StateSO leaving = Top;
                StateSO[] before = stack.ToArray();
                stack.RemoveAt(stack.Count - 1);
                delayEndsAt = -1;
                Record(TransitionKind.Left, leaving, _requester, string.Empty, before, lastApplied, lastApplied);
            }
        }

        private void Enter(StateSO _state, string _requester)
        {
            StateSO[] before = stack.ToArray();
            stack.Add(_state);
            Record(TransitionKind.Entered, _state, _requester, string.Empty, before, lastApplied, lastApplied);

            if (_state.StateExecutionDelay > 0f)
            {
                delayEndsAt = clock.Now + _state.StateExecutionDelay;
                return;
            }
            ApplyEffects(_requester);
        }

        private void ApplyEffects(string _requester)
        {
            if (IsInDelay)
            {
                return;
            }

            // "Keep" fields take the last applied value, so a state that keeps everything sends nothing to the sink,
            // but it is still applied: menus that wait for Applied must open.
            GameEffects wanted = StateEffectResolver.Resolve(stack, settings.NoStateTimeScale, InputSourceFactory.ProjectAssetOf(settings));
            GameEffects result = StateEffectResolver.WithKeptValues(wanted, lastApplied);
            if (result.Equals(lastApplied))
            {
                if (Top != null)
                {
                    Record(TransitionKind.Applied, Top, _requester, "no effect changed", stack.ToArray(), lastApplied, lastApplied);
                    handlerGuard.Raise(Applied, Top, "Applied");
                }
                return;
            }

            GameEffects before = lastApplied;
            lastApplied = EffectSinkCall.TryApply(sink, wanted, Top) ? result : default(GameEffects);
            Record(TransitionKind.Applied, Top, _requester, string.Empty, stack.ToArray(), before, result);
            if (Top != null)
            {
                handlerGuard.Raise(Applied, Top, "Applied");
            }
        }

        private readonly SetupMistakeWarnings setupMistakes = new SetupMistakeWarnings();

        private void RefuseSetupMistake(StateSO _state, string _requester, string _reason)
        {
            Refuse(_state, _requester, _reason);
            setupMistakes.Warn(_state, _requester, _reason);
        }

        private void Refuse(StateSO _state, string _requester, string _reason)
        {
            Record(TransitionKind.Refused, _state, _requester, _reason, stack.ToArray(), lastApplied, lastApplied);
        }

        private void Record(TransitionKind _kind, StateSO _state, string _requester, string _reason, StateSO[] _before, GameEffects _effectsBefore, GameEffects _effectsAfter)
        {
            TransitionRecord record = new TransitionRecord
            {
                Kind = _kind,
                State = _state,
                Requester = _requester,
                Reason = _reason,
                Time = clock.Now,
                StackBefore = _before,
                StackAfter = stack.ToArray(),
                EffectsBefore = _effectsBefore,
                EffectsAfter = _effectsAfter,
            };
            // A reference check, not Unity's null check: a destroyed requester still says what kind it was.
            record.RequesterType = (object)stepRequesterObject != null ? stepRequesterObject.GetType() : null;
#if UNITY_EDITOR
            // Only the Editor's debugger window selects requesters, so a player build neither stores nor allocates this.
            record.RememberRequesterObject(stepRequesterObject);
#endif
            Journal.Add(record);
            handlerGuard.Raise(Changed, record, "Changed");
        }
    }
}

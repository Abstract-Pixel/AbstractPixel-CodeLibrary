using System;
using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>Raises an event so that one throwing handler cannot stop the machine or the handlers after it.</summary>
    /// <remarks>A handler that throws is logged once for each run of steps, however many records it throws on.</remarks>
    internal class HandlerGuard
    {
        private readonly HashSet<Delegate> alreadyLogged = new HashSet<Delegate>();

        /// <summary>Call when a new run of steps starts, so a handler that keeps throwing is logged again for the new run.</summary>
        public void StartRun()
        {
            alreadyLogged.Clear();
        }

        public void Raise<T>(Action<T> _event, T _argument, string _eventName)
        {
            if (_event == null)
            {
                return;
            }
            foreach (Delegate handler in _event.GetInvocationList())
            {
                try
                {
                    ((Action<T>)handler)(_argument);
                }
                catch (Exception exception)
                {
                    LogOnce(handler, _eventName, exception);
                }
            }
        }

        private void LogOnce(Delegate _handler, string _eventName, Exception _exception)
        {
            if (!alreadyLogged.Add(_handler))
            {
                return;
            }
            string owner = _handler.Method.DeclaringType == null ? "unknown" : _handler.Method.DeclaringType.Name;
            UnityEngine.Debug.LogError($"[Game management] A {_eventName} handler ({owner}.{_handler.Method.Name}) threw an exception. The machine and the other handlers carried on. Fix that handler. {_exception}");
        }
    }
}

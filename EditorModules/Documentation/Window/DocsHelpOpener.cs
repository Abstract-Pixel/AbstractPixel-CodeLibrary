using System;
using UnityEngine;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The one way a module's editor code opens its documentation window at a topic. The window lives in an assembly
    /// that references the code asking for help, so it sets <see cref="Handler"/> when the Editor loads.
    /// </summary>
    public class DocsHelpOpener
    {
        private readonly string logPrefix;

        /// <summary>Opens the documentation at a topic id. Set by the assembly that owns the docs window, at load.</summary>
        public Action<string> Handler { get; set; }

        /// <param name="_logPrefix">Starts the warning logged when no window is loaded, for example "[Scene documentation]".</param>
        public DocsHelpOpener(string _logPrefix)
        {
            logPrefix = _logPrefix;
        }

        /// <summary>Opens the documentation at this topic (a page path, then "#" and a heading id).</summary>
        public void Open(string _topicId)
        {
            if (Handler == null)
            {
                Debug.LogWarning(logPrefix + " The docs window is not loaded, so topic '" + _topicId + "' cannot open. Check the Console for compile errors.");
                return;
            }
            Handler(_topicId);
        }
    }
}

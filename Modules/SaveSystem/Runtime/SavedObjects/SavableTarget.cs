using System;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    [Serializable]
    internal class SavableTarget
    {
        [HideInInspector][SerializeField] public string InspectorName;
        public MonoBehaviour Script;
        public SavableIdentification Identification;

        // Runtime Only
        [NonSerialized] public MethodInfo CaptureDataMethod;
        [NonSerialized] public MethodInfo RestoreDataMethod;
        [NonSerialized] public Type DataToSaveType;

        // Runtime Only. Set instead of the three fields above when the script has [Save] fields and no ISavable.
        [NonSerialized] public SavedFieldSet Fields;

        public SavableTarget(MonoBehaviour _script, SavableIdentification _identification)
        {
            Script = _script;
            Identification = _identification;
            InspectorName = _identification.ClassName;
        }

    }
}

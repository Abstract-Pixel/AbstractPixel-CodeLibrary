using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The normal Inspector plus a warning box when the requester would re-open the state it just left.</summary>
    [CustomEditor(typeof(NextStateRequester))]
    internal class NextStateRequesterEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            HelpBox box = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            box.AddToClassList("gm-problem");
            root.Add(box);

            SerializedProperty whenLeaves = serializedObject.FindProperty("whenLeaves");
            SerializedProperty goTo = serializedObject.FindProperty("goTo");
            box.TrackPropertyValue(whenLeaves, _property => Refresh(box, whenLeaves, goTo));
            box.TrackPropertyValue(goTo, _property => Refresh(box, whenLeaves, goTo));
            Refresh(box, whenLeaves, goTo);
            return root;
        }

        private static void Refresh(HelpBox _box, SerializedProperty _whenLeaves, SerializedProperty _goTo)
        {
            string message = NextStateRuleProblems.Find(_whenLeaves.objectReferenceValue as StateSO, _goTo.objectReferenceValue as StateSO);
            _box.text = message;
            _box.style.display = message == null ? DisplayStyle.None : DisplayStyle.Flex;
        }
    }
}

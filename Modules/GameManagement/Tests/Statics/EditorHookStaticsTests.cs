using System.Reflection;
using AbstractPixel.GameManagement.Debugging;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The Editor sets these hooks once, when it loads. With domain reload off, Unity 7 would empty them at the start of
    /// every Play session unless they are marked as surviving, and Play would then lose the Editor's settings and debugger assets.</summary>
    public class EditorHookStaticsTests
    {
#if UNITY_7000_0_OR_NEWER
        [TestCase(typeof(DebuggerOverlay), "EditorAssets")]
        [TestCase(typeof(DebuggerOverlay), "EditorKey")]
        [TestCase(typeof(DebuggerOverlay), "EditorKeyPressed")]
        [TestCase(typeof(GameManagementSettingsSource), "EditorLookup")]
        public void EditorHookSurvivesAStaticsCleanup(System.Type _owner, string _fieldName)
        {
            FieldInfo field = _owner.GetField(_fieldName, BindingFlags.Public | BindingFlags.Static);

            Assert.IsNotNull(field, _fieldName + " is gone: update this test with the new name of the hook.");
            Assert.IsTrue(field.IsDefined(typeof(Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanupAttribute), false),
                _owner.Name + "." + _fieldName + " needs [NoAutoStaticsCleanup] behind #if UNITY_7000_0_OR_NEWER, or Play with domain reload off loses the Editor's hook.");
        }
#endif
    }
}

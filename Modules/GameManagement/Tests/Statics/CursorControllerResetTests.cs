using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F26: with domain reload off, the cursor controller's statics must be cleared at SubsystemRegistration like the machine's,
    /// or a second Play session starts with the first session's cursor request and device state.</summary>
    public class CursorControllerResetTests
    {
        [Test]
        public void F26_CursorControllerClearsItsStaticsAtSubsystemRegistration()
        {
            bool hasReset = FindResetMethod() != null;

            Assert.IsTrue(hasReset, "GameCursorController needs a [RuntimeInitializeOnLoadMethod(SubsystemRegistration)] method that clears machineCursor and hasMouseBeenPickedUp.");
        }

        [TearDown]
        public void TearDown()
        {
            GameCursorController.StopUsingMachineCursor();
        }

        [Test]
        public void F26_TheResetForgetsTheRequestedCursor()
        {
            GameCursorController.UseMachineCursor(GameCursorMode.Free);
            MethodInfo reset = FindResetMethod();
            Assert.IsNotNull(reset, "No SubsystemRegistration reset method found.");

            reset.Invoke(null, null);

            Assert.IsNull(GameCursorController.MachineCursor);
        }

        private static MethodInfo FindResetMethod()
        {
            foreach (MethodInfo method in typeof(GameCursorController).GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
            {
                RuntimeInitializeOnLoadMethodAttribute attribute = method.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
                if (attribute != null && attribute.loadType == RuntimeInitializeLoadType.SubsystemRegistration)
                {
                    return method;
                }
            }
            return null;
        }
    }
}

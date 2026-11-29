using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>A script reload without a domain reload runs OnEnable again on a reactor whose plain C# watch was lost.</summary>
    public class ReactorCodeReloadTests
    {
        private GameObject host;

        [TearDown]
        public void TearDown()
        {
            if (host != null)
            {
                Object.DestroyImmediate(host);
            }
        }

        [TestCase(typeof(StateMenuReactor))]
        [TestCase(typeof(StateAudioReactor))]
        public void OnEnableAfterTheWatchWasLostDoesNotThrow(System.Type _reactorType)
        {
            host = new GameObject("Reactor Reload Probe");
            host.SetActive(false);
            Component reactor = host.AddComponent(_reactorType);

            Assert.DoesNotThrow(() => Call(reactor, "OnEnable"));
            Assert.DoesNotThrow(() => Call(reactor, "OnDisable"));
        }

        [TestCase(typeof(StateMenuReactor))]
        [TestCase(typeof(StateAudioReactor))]
        public void OnDisableBeforeAnyOnEnableDoesNotThrow(System.Type _reactorType)
        {
            host = new GameObject("Reactor Reload Probe");
            host.SetActive(false);
            Component reactor = host.AddComponent(_reactorType);

            Assert.DoesNotThrow(() => Call(reactor, "OnDisable"));
        }

        private static void Call(Component _target, string _method)
        {
            MethodInfo method = _target.GetType().GetMethod(_method, BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(_target, null);
        }
    }
}

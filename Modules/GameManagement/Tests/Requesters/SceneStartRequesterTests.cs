using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-A F30: the option "fire on every scene change" (off by default).</summary>
    public class SceneStartRequesterTests
    {
        private MachineTestRig rig;
        private GameObject host;
        private SceneStartRequester requester;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            GameStates.Use(rig.Machine);
            host = new GameObject("Scene start requester");
            requester = host.AddComponent<SceneStartRequester>();
            SerializedObject serialized = new SerializedObject(requester);
            serialized.FindProperty("state").objectReferenceValue = rig.Play;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            GameStates.ResetForNewPlaySession();
            rig.Dispose();
        }

        [Test]
        public void F30_OptionIsOffByDefault()
        {
            Assert.IsFalse(requester.FireOnEverySceneChange);
        }

        [Test]
        public void F30_WithTheOptionOnEverySceneChangeFires()
        {
            requester.FireOnEverySceneChange = true;

            requester.FireOnSceneChange();
            Assert.IsTrue(rig.Machine.IsActive(rig.Play));

            rig.Machine.Leave(rig.Play);
            requester.FireOnSceneChange();
            Assert.IsTrue(rig.Machine.IsActive(rig.Play), "The second scene change fires again.");
        }

        [Test]
        public void F30_WithTheOptionOffASceneChangeDoesNotFireAndStartFiresOnce()
        {
            requester.FireOnSceneChange();
            Assert.IsFalse(rig.Machine.IsActive(rig.Play));

            requester.FireAtStart();
            Assert.IsTrue(rig.Machine.IsActive(rig.Play));
        }
    }
}

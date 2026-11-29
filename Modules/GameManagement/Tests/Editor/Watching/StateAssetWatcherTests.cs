using System.Collections.Generic;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    public class StateAssetWatcherTests
    {
        private const int StateCount = 100;

        private readonly List<Object> made = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object item in made)
            {
                Object.DestroyImmediate(item);
            }
            made.Clear();
        }

        private List<Object> Assets(int _count)
        {
            List<Object> assets = new List<Object>();
            for (int i = 0; i < _count; i++)
            {
                StateSO state = ScriptableObject.CreateInstance<StateSO>();
                state.name = "State " + i;
                made.Add(state);
                assets.Add(state);
            }
            return assets;
        }

        [Test]
        public void F21_SavingTwentyTimes_OpensNoNewSerializedObject()
        {
            StateAssetWatcher watcher = new StateAssetWatcher(() => { });
            List<Object> assets = Assets(StateCount);
            watcher.Watch(assets);
            Assert.AreEqual(StateCount, watcher.OpenObjects);

            for (int save = 0; save < 20; save++)
            {
                watcher.Watch(assets);
            }

            Assert.AreEqual(StateCount, watcher.OpenObjects, "The same list must not open its serialized objects again.");
        }

        [Test]
        public void F21_ChangingTheList_DisposesTheOldSerializedObjects()
        {
            StateAssetWatcher watcher = new StateAssetWatcher(() => { });
            watcher.Watch(Assets(StateCount));

            watcher.Watch(Assets(StateCount - 1));

            Assert.AreEqual(StateCount - 1, watcher.OpenObjects, "The first list's serialized objects were left open.");
        }

        [Test]
        public void F21_Releasing_DisposesEverything()
        {
            StateAssetWatcher watcher = new StateAssetWatcher(() => { });
            watcher.Watch(Assets(StateCount));

            watcher.Release();

            Assert.AreEqual(0, watcher.OpenObjects);
        }

        [Test]
        public void F21_PageDataBag_DisposesAllItOpened()
        {
            SerializedObjectBag bag = new SerializedObjectBag();
            foreach (Object asset in Assets(StateCount))
            {
                bag.Open(asset);
            }
            Assert.AreEqual(StateCount, bag.Count);

            bag.DisposeAll();

            Assert.AreEqual(0, bag.Count);
        }
    }
}

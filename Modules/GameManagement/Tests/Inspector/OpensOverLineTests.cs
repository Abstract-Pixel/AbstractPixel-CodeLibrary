using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>A main state opens over nothing. The line reads as one sentence, with no extra gap between the words.</summary>
    public class OpensOverLineTests
    {
        private StateSO state;
        private StateInfoSection section;

        [SetUp]
        public void SetUp()
        {
            state = ScriptableObject.CreateInstance<StateSO>();
            section = new StateInfoSection(new SerializedObject(state), _ticked => { });
            section.Refresh(false);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(state);
        }

        [Test]
        public void AMainStateShowsOneLineThatReadsOpensOverNothing()
        {
            Label line = section.Query<Label>(className: "si-opens-none").First();

            Assert.IsNotNull(line, "A state with no parents must show the 'opens over nothing' line.");
            Assert.AreEqual("Opens over nothing", line.text);
        }

        [Test]
        public void TheLineIsNotSplitIntoACaptionAndAWord()
        {
            // Two labels side by side leave a double space between "over" and "nothing".
            Label caption = section.Query<Label>(className: "si-opens-caption").First();

            Assert.IsNull(caption, "A state with no parents shows no separate caption.");
        }
    }
}

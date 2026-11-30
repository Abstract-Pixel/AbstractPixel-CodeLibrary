using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    public class StateInputActionNoteTests
    {
        [Test]
        public void TheNoteSaysTheListDoesNotOpenOrCloseTheState()
        {
            StringAssert.Contains("does not open or close", StateInputActionList.Note);
        }

        [Test]
        public void TheNoteNamesTheRequesterThatDoesOpenAState()
        {
            StringAssert.Contains("Input Toggle Requester", StateInputActionList.Note);
        }

        [Test]
        public void TheNoteWarnsThatAKeyOnlyWorksWhileItsMapIsOn()
        {
            StringAssert.Contains("map is on", StateInputActionList.Note);
        }
    }
}

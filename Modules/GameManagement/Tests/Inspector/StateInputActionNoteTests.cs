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
        public void TheNoteNamesTheSettingThatDoesOpenAState()
        {
            StringAssert.Contains("Toggle with these actions", StateInputActionList.Note);
        }
    }
}

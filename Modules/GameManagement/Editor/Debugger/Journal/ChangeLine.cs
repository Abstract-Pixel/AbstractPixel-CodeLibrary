using System.Collections.Generic;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>One effect that a record changed: its name and the value before and after.</summary>
    internal class ChangeLine
    {
        public string Name;
        public string Before;
        public string After;

        /// <summary>For the Input line: the Input Action Maps this record turned off and turned on.</summary>
        public List<string> MapsOff = new List<string>();
        public List<string> MapsOn = new List<string>();

        public bool IsInput
        {
            get { return Name == RowDetails.InputName; }
        }
    }
}

using System;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Which kinds of journal records the debugger window shows. Any mix; Refused alone shows only refusals.</summary>
    [Flags]
    internal enum JournalOutcomes
    {
        None = 0,
        Entered = 1,
        Applied = 2,
        Refused = 4,
        Left = 8,
        All = Entered | Applied | Refused | Left,
    }
}

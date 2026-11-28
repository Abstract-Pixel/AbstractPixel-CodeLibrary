using System.Collections.Generic;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Turns the journal's records (oldest first) into the rows the window lists.</summary>
    internal static class JournalRows
    {
        public static List<JournalRow> Build(IList<TransitionRecord> _recordsOldestFirst, JournalOutcomes _shown, bool _newestFirst)
        {
            List<JournalRow> rows = new List<JournalRow>();
            int count = _recordsOldestFirst.Count;
            for (int i = 0; i < count; i++)
            {
                TransitionRecord record = _recordsOldestFirst[i];
                if ((_shown & OutcomeOf(record.Kind)) == JournalOutcomes.None)
                {
                    continue;
                }
                rows.Add(new JournalRow { Number = count - i, Record = record });
            }

            // The rows were found oldest first, so newest first is the reverse.
            if (_newestFirst)
            {
                rows.Reverse();
            }
            return rows;
        }

        public static JournalOutcomes OutcomeOf(TransitionKind _kind)
        {
            switch (_kind)
            {
                case TransitionKind.Entered:
                    return JournalOutcomes.Entered;
                case TransitionKind.Applied:
                    return JournalOutcomes.Applied;
                case TransitionKind.Left:
                    return JournalOutcomes.Left;
                default:
                    return JournalOutcomes.Refused;
            }
        }
    }
}

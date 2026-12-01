using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The heading each problem kind has on the Find a problem page. Learn more links to these headings.</summary>
    internal static class ProblemHeadings
    {
        public static string TitleOf(StateProblemKind _kind)
        {
            switch (_kind)
            {
                case StateProblemKind.EmptySlot: return "Empty slot in the state list";
                case StateProblemKind.Duplicate: return "State listed twice";
                case StateProblemKind.ParentLoop: return "Parents in a loop";
                case StateProblemKind.EmptyParentSlot: return "Empty parent slot";
                case StateProblemKind.SameParentTwice: return "Same parent twice";
                case StateProblemKind.MissingParents: return "Parent not in the state list";
                case StateProblemKind.NotInList: return "State not in the state list";
                case StateProblemKind.BrokenInputAction: return "Broken input action";
                case StateProblemKind.ExtraSettingsAsset: return "More than one settings asset";
                case StateProblemKind.NoInputAsset: return "Input map rules without an input asset";
                case StateProblemKind.TimeStopsForever: return "Time stops with no way out";
                default: return "Find a problem";
            }
        }

        public static string SlugOf(StateProblemKind _kind)
        {
            return DocsSlug.From(TitleOf(_kind));
        }
    }
}

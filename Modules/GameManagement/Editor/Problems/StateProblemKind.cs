namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The kinds of thing that can be wrong in the state list. Each kind has its own words and fix.</summary>
    internal enum StateProblemKind
    {
        EmptySlot,
        Duplicate,
        ParentLoop,
        EmptyParentSlot,
        SameParentTwice,
        MissingParents,
        NotInList,
        BrokenInputAction,
        ExtraSettingsAsset,
        NoInputAsset,
        TimeStopsForever
    }
}

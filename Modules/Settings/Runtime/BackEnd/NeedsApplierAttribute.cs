using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Marks a Setting that changes scene objects only through an Applier component. Scene setup and the Settings
    /// Page read it to tell the developer which component goes where.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class NeedsApplierAttribute : Attribute
    {
        public NeedsApplierAttribute(Type applierType, string placeOnWhat)
        {
            ApplierType = applierType;
            PlaceOnWhat = placeOnWhat;
        }

        /// <summary>The Applier component to add.</summary>
        public Type ApplierType { get; }

        /// <summary>Which objects get it, in plain words, for example "each Terrain".</summary>
        public string PlaceOnWhat { get; }

        /// <summary>
        /// True: scene setup adds the Applier to the camera tagged MainCamera only.
        /// False: it adds it to every object that has the component the Applier requires (its RequireComponent).
        /// </summary>
        public bool OnMainCamera { get; set; }
    }
}

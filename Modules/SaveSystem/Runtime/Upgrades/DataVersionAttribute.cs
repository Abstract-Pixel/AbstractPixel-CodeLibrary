using System;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Sets the data version of a saved data class: the TData of ISavable&lt;TData&gt;, or a script with [Save] fields.
    /// A class without it is at data version 1. When you change the shape of the class, raise the number by one and add
    /// one <see cref="UpgradeStep{TData}"/> that turns the old saved JSON into the new shape.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    public sealed class DataVersionAttribute : Attribute
    {
        /// <summary>The data version of the class, starting at 1.</summary>
        public int Version { get; }

        /// <summary>Sets the data version. Example: <c>[DataVersion(2)] public class PlayerData { }</c></summary>
        public DataVersionAttribute(int version)
        {
            Version = version;
        }
    }
}

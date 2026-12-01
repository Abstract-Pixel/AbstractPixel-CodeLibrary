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
        public int Version { get; }

        public DataVersionAttribute(int version)
        {
            Version = version;
        }
    }
}

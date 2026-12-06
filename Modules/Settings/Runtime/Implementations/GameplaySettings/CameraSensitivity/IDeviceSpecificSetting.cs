namespace AbstractPixel.Settings
{
    /// <summary>
    /// A Setting that only matters for one kind of input device (mouse sensitivity, controller sensitivity).
    /// Fill Rows shows its Row, under a header, only while that kind of device is the one in use.
    /// </summary>
    public interface IDeviceSpecificSetting
    {
        /// <summary>True for a controller Setting, false for a keyboard and mouse Setting.</summary>
        bool ForGamepad { get; }

        /// <summary>Header over the Rows of this kind of device, for example "Mouse".</summary>
        string DeviceHeader { get; }
    }
}

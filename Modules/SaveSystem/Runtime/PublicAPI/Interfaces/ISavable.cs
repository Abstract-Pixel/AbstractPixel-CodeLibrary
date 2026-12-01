namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// A saved object that hands its data to the save system and takes it back. With no save file class,
    /// its data lives in the GameProfile save file. Use <see cref="ISavable{TData, TFile}"/> to pick another file.
    /// </summary>
    public interface ISavable<TData>
    {
        /// <summary>Hands the save system this object's data to save.</summary>
        public TData CaptureData();

        /// <summary>Takes saved data back after a load.</summary>
        public void RestoreData(TData _loadedData);
    }
}

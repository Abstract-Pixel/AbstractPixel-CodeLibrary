using System;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// The one class game code calls to save and load. Register a saved object once, and it gets its data back
    /// as soon as both the object and its data exist, whichever comes second.
    /// Until the save system has started (it needs a save system config), every call safely does nothing.
    /// <example><code>
    /// SaveActions.Register(this);   // once, for example in a constructor
    /// SaveActions.SaveAll();        // whenever the game should save
    /// </code></example>
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class SaveActions
    {
        static SaveSession session;

        /// <summary>
        /// The game profiles: CreateNew, Current and Get(profileNumber). Optional: with none open, the save
        /// system makes or opens one as the config's startup setting says. Never null.
        /// </summary>
        public static GameProfileList GameProfiles
        {
            get
            {
                if (session == null)
                {
                    return GameProfileList.Empty;
                }
                return session.GameProfiles;
            }
        }

        internal static SaveSession Session => session;

        /// <summary>
        /// Registers a plain class that hands over its own data through <see cref="ISavable{TData}"/>. If its data is
        /// already loaded, it is restored inside this call, so call Register last, after setting new-game values.
        /// <example><c>SaveActions.Register(this);</c> or, with your own save ID, <c>SaveActions.Register(this, "player-inventory");</c></example>
        /// </summary>
        /// <param name="saveId">Optional. Leave it out to use the class name ("Inventory", then "Inventory 2"...).
        /// Give one when several copies can register in a different order between runs.</param>
        public static void Register<T>(ISavable<T> savedObject, string saveId = null) => session?.Register(savedObject, saveId);

        /// <summary>
        /// Registers a plain class whose data is its <see cref="SaveAttribute"/> fields. If its data is already
        /// loaded, it is restored inside this call. MonoBehaviours don't call this: a Savable Bridge registers them.
        /// <example><c>class Wallet { [Save] int coins; public Wallet() { SaveActions.Register(this); } }</c></example>
        /// </summary>
        /// <param name="saveId">Optional. Leave it out to use the class name, or the name <see cref="SaveIdAttribute"/> gives.</param>
        public static void Register(object savedObject, string saveId = null) => session?.Register(savedObject, saveId);

        /// <summary>
        /// Stops saving a registered object, for example when it is thrown away. Its last data is kept and written
        /// on the next save. To throw its data away too, use <see cref="Forget"/>.
        /// </summary>
        public static void Unregister(object savedObject) => session?.SavedObjects.Untrack(savedObject);

        /// <summary>
        /// Saves everything: every registered object's data goes into its save file, and every file that changed is
        /// written to disk.
        /// <example><c>SaveActions.SaveAll();</c></example>
        /// </summary>
        public static void SaveAll()
        {
            if (session == null)
            {
                return;
            }
            NoGameProfileOpenError.LogIfSaveAllHasGameProfileDataButNoneIsOpen(session);
            session.SaveAll();
        }

        /// <summary>
        /// Like SaveAll, for one save file only.
        /// <example><c>SaveActions.Save&lt;SaveFiles.Settings&gt;();</c></example>
        /// </summary>
        public static void Save<TFile>() where TFile : ISaveFile => session?.Save(typeof(TFile));

        // MonoSaveActions' path: the save file picked in its inspector.
        internal static void Save(SaveFileReference saveFile) => session?.Save(saveFile);

        /// <summary>
        /// Reads one save file from disk again and gives every saved object in it its saved data back, throwing away
        /// changes that weren't saved. Use it when something outside the save system changed the file.
        /// <example><c>SaveActions.Reload&lt;SaveFiles.Input&gt;();</c></example>
        /// </summary>
        public static void Reload<TFile>() where TFile : ISaveFile => session?.Reload(typeof(TFile));

        // MonoSaveActions' path: the save file picked in its inspector.
        internal static void Reload(SaveFileReference saveFile) => session?.Reload(saveFile);

        /// <summary>
        /// Throws away one saved object's data on purpose, so a picked-up coin doesn't come back. An object placed in
        /// a scene stays switched off from then on. Pass a plain class, a saved script or its GameObject, before Destroy.
        /// <example><c>SaveActions.Forget(gameObject); Destroy(gameObject);</c></example>
        /// </summary>
        public static void Forget(object savedObject) => session?.SavedObjects.Forget(savedObject);

        internal static void Start(SaveSession newSession)
        {
            Stop();
            session = newSession;
        }

        // Lets go of the session and every event handler, so nothing from this play session outlives it.
        internal static void Stop()
        {
            session?.Dispose();
            session = null;
            SaveEventBus.Clear();
            SaveActivity.Reset();
        }
    }
}

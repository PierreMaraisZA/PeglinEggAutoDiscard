using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace PeglinEggAutoDiscard
{
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        // BepInEx names the config file after the GUID, so this gives BepInEx/config/PeglinEggAutoDiscard.cfg.
        public const string Guid = "PeglinEggAutoDiscard";
        public const string Name = "PeglinEggAutoDiscard";
        public const string Version = "1.0.0";

        /// <summary>The Peglin version this mod was built and tested against (Unity's Application.version).</summary>
        public const string SupportedGameVersion = "2.0.19";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;

        internal static bool Active => Enabled.Value;

        private void Awake()
        {
            Log = Logger;
            CheckGameVersion();

            Enabled = Config.Bind("General", "Enabled", true,
                "When an Egg is drawn in battle, spend a discard on it automatically so it isn't shot and broken. " +
                "If no discards are left, the Egg stays loaded.");

            // The plugin's GameObject lives for the whole session, so the watcher sees every battle.
            gameObject.AddComponent<EggWatcher>();
            Log.LogInfo($"{Name} {Version} loaded.");
        }

        /// <summary>Warns when Peglin isn't the version this mod was built for; a game update can break it quietly.</summary>
        private void CheckGameVersion()
        {
            string gameVersion = Application.version;
            if (gameVersion == SupportedGameVersion)
            {
                return;
            }
            Log.LogWarning($"{Name} {Version} was built for Peglin v{SupportedGameVersion}, but this is Peglin v{gameVersion}. " +
                "Eggs may not be discarded until the mod is updated for this game version.");
        }
    }
}

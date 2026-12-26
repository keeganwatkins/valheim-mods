using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace FeatherEater
{
    /// <summary>
    /// One DLL for both client and server.
    ///
    /// Client: lets the local player "eat" Feathers (no damage, no nutrition, just consumed)
    ///         and grants the starter feathers the server asks for.
    /// Server: owns the starter-feather config and hands it to clients that say hello.
    ///
    /// Compatibility: the mod never requires a matching version on the other side
    /// (no NetworkVersion / version-check hooks), and the server only ever talks to
    /// peers that introduced themselves first. Vanilla clients are never sent anything.
    /// </summary>
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.keeganwatkins.feathereater";
        public const string Name = "FeatherEater";
        public const string Version = "1.0.0";

        internal const string FeatherSharedName = "$item_feathers";
        internal const string FeatherPrefab = "Feathers";

        internal static ManualLogSource Log;
        internal static ConfigEntry<int> StarterFeathers;

        private void Awake()
        {
            Log = Logger;

            StarterFeathers = Config.Bind(
                "Server",
                "StarterFeathers",
                5,
                "Feathers given to a player the first time they join this world, if they carry none. " +
                "0 disables. Read on the server (or the host); ignored on remote clients.");

            new Harmony(Guid).PatchAll();
            Log.LogInfo($"{Name} {Version} loaded");
        }
    }
}

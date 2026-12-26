using HarmonyLib;
using UnityEngine;

namespace FeatherEater
{
    internal static class Feathers
    {
        internal static bool IsFeather(ItemDrop.ItemData item) =>
            item != null && item.m_shared != null && item.m_shared.m_name == Plugin.FeatherSharedName;

        // ---- state for the join-time top-up ------------------------------------------------
        private static bool _toppedUp;      // already topped up for this join
        private static bool _spawned;       // local player has spawned this session
        private static bool _haveConfig;    // we know how many to give (from server / host)
        private static int _starterCount;
        private static string _world = "";

        /// <summary>New world session (Game.Awake): allow one top-up again.</summary>
        internal static void ResetSession()
        {
            _toppedUp = false;
            _spawned = false;
        }

        internal static void Reset()
        {
            _spawned = false;
            _haveConfig = false;
            _starterCount = 0;
            _world = "";
        }

        internal static void OnConfig(int count, string world)
        {
            _haveConfig = true;
            _starterCount = count;
            _world = world;
            TryGrant();
        }

        internal static void OnSpawned()
        {
            _spawned = true;

            // We are the world host (single player / listen server): no RPC round trip needed.
            var znet = ZNet.instance;
            if (znet != null && znet.IsServer())
            {
                OnConfig(Plugin.StarterFeathers.Value, znet.GetWorldName());
                return;
            }
            TryGrant();
        }

        private static void TryGrant()
        {
            if (!_spawned || !_haveConfig || _starterCount <= 0) return;

            var player = Player.m_localPlayer;
            if (player == null || ObjectDB.instance == null) return;

            // Once per join (not per respawn).
            if (_toppedUp) return;
            _toppedUp = true;

            var inv = player.GetInventory();
            var missing = _starterCount - inv.CountItems(Plugin.FeatherSharedName);
            if (missing <= 0) return; // already at or above the target

            inv.AddItem(Plugin.FeatherPrefab, missing, 1, 0, 0L, "", false);
            Plugin.Log.LogInfo($"Topped up feathers by {missing} (target {_starterCount})");
        }
    }

    // ---- eating -----------------------------------------------------------------------------

    /// <summary>
    /// Double-click in inventory / hotbar use. Feathers are a Material, so vanilla does nothing;
    /// we consume one without touching food slots, health or stamina.
    /// </summary>
    [HarmonyPatch(typeof(Humanoid), nameof(Humanoid.UseItem))]
    internal static class UseItemPatch
    {
        private static bool Prefix(Humanoid __instance, Inventory inventory, ItemDrop.ItemData item)
        {
            if (!Feathers.IsFeather(item)) return true;
            if (!(__instance is Player player) || player != Player.m_localPlayer) return true;

            inventory = inventory ?? player.GetInventory();
            if (!inventory.ContainsItem(item)) return false;

            inventory.RemoveItem(item, 1);
            player.GetComponent<ZSyncAnimation>()?.SetTrigger("eat");
            player.Message(MessageHud.MessageType.Center, "You ate a feather");
            return false; // skip vanilla
        }
    }

    // ---- networking -------------------------------------------------------------------------

    [HarmonyPatch(typeof(ZNet), "OnNewConnection")]
    internal static class ConnectionPatch
    {
        private const string Hello = "FeatherEater_Hello";
        private const string Config = "FeatherEater_Config";

        private static void Postfix(ZNet __instance, ZNetPeer peer)
        {
            if (peer?.m_rpc == null) return;

            if (__instance.IsServer())
            {
                // Server side: only answer peers that said hello (i.e. have the mod).
                peer.m_rpc.Register<ZPackage>(Hello, (rpc, _) =>
                {
                    var pkg = new ZPackage();
                    pkg.Write(Plugin.StarterFeathers.Value);
                    pkg.Write(__instance.GetWorldName());
                    rpc.Invoke(Config, pkg);
                });
            }
            else
            {
                // Client side. A vanilla server just ignores the unknown RPC.
                peer.m_rpc.Register<ZPackage>(Config, (rpc, pkg) =>
                {
                    var count = pkg.ReadInt();
                    var world = pkg.ReadString();
                    Feathers.OnConfig(count, world);
                });
                Feathers.Reset();
                peer.m_rpc.Invoke(Hello, new ZPackage());
            }
        }
    }

    [HarmonyPatch(typeof(Game), "Awake")]
    internal static class GameAwakePatch
    {
        private static void Postfix() => Feathers.ResetSession();
    }

    [HarmonyPatch(typeof(Player), nameof(Player.OnSpawned))]
    internal static class SpawnPatch
    {
        private static void Postfix(Player __instance)
        {
            if (__instance == Player.m_localPlayer) Feathers.OnSpawned();
        }
    }
}

using AmongUs.InnerNet;

using HarmonyLib;
using InnerNet;
using UnityEngine;
using Reactor.Utilities;

namespace BetterHostTools.Patches;

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerJoined))]
internal static class LevelGateJoinPatch
{
    private static void Postfix(AmongUsClient __instance, [HarmonyArgument(0)] ClientData client)
    {
        if (!__instance.AmHost) return;

        var minlevel = PluginSingleton<BetterHostToolsPlugin>.Instance.MinLevel.Value;
        if (minlevel == null) return;

        uint playerLevel = client.PlayerLevel;

        if (playerLevel < minlevel)
        {
            AmongUsClient.Instance.KickPlayer(client.Id, false);
        }
    }
}



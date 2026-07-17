using HarmonyLib;
using UnityEngine;
using BetterHostTools.Commands;
namespace BetterHostTools.Patches
{
    [HarmonyPatch]
    internal static class ChatPatch
    {
        [HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
        [HarmonyPostfix]
        private static void ChatController_AddChat_Postfix(ChatController __instance, PlayerControl sourcePlayer, string chatText)
        {
            if (!sourcePlayer.AmOwner) return;
            if (!AmongUsClient.Instance.AmHost) return;
            CommandManager.TryHandle(sourcePlayer, chatText);

        }
    }
}

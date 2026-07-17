using BetterHostTools.Helpers;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BetterHostTools.Commands;
using HarmonyLib;
using Reactor;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using System.Reflection;
using UnityEngine;
namespace BetterHostTools.Commands.Impl;

public static class SetLevelCommand
{
    [Command("setlevel", "Sets the minimum level required to join", hostOnly: true, aliases: "sl")]
    public static void Execute(PlayerControl sender, string[] args)
    {
        if (args.Length == 0)
        {
            // swap for however you show private/system messages
            Utils.AddChatPrivate("Usage: /setlevel <level>");
            return;
        }

        if (!int.TryParse(args[0], out int level) || level < 0)
        {
            Utils.AddChatPrivate("Level must be a positive whole number.");
            return;
        }

        PluginSingleton<BetterHostToolsPlugin>.Instance.MinLevel.Value = level;
        Utils.AddChatPrivate($"Minimum join level set to {level}. (0 disables it)");
    }
}
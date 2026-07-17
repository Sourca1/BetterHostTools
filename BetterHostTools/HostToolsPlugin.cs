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

namespace BetterHostTools;

[BepInPlugin("sourca.BetterHostTools", "BetterHostTools", "1.0.0")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[ReactorModFlags(Reactor.Networking.ModFlags.RequireOnHost)]
public partial class BetterHostToolsPlugin : BasePlugin
{
    public Harmony Harmony { get; } = new("sourca.BetterHostTools");
    public ConfigEntry<int> MinLevel { get; private set; }
    public override void Load()
    {
        Harmony.PatchAll();
        ReactorCredits.Register("BetterHostTools", "1.0.0", false, ReactorCredits.AlwaysShow);
        CommandManager.RegisterAll(Assembly.GetExecutingAssembly());
        Debug.Log("BetterHostTools loaded!");

        MinLevel = Config.Bind("Lobby","MinLevel", 0, "Minimum level required to join the lobby.");
    }
}
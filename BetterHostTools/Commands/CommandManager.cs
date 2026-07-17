using System.Reflection;

namespace BetterHostTools.Commands;
public static class CommandManager
{
    public delegate void CommandHandler(PlayerControl sender, string[] args);

    private class CommandEntry
    {
        public CommandAttribute Meta = null!;
        public CommandHandler Handler = null!;
    }

    private static readonly Dictionary<string, CommandEntry> _commands = new(StringComparer.OrdinalIgnoreCase);

    public static void RegisterAll(Assembly assembly)
    {
        foreach (var type in assembly.GetTypes())
        {
            foreach (var method in type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
            {
                var attr = method.GetCustomAttribute<CommandAttribute>();
                if (attr == null) continue;

                var handler = (CommandHandler)Delegate.CreateDelegate(typeof(CommandHandler), method);
                var entry = new CommandEntry { Meta = attr, Handler = handler };

                _commands[attr.Name] = entry;
                foreach (var alias in attr.Aliases)
                    _commands[alias] = entry;
            }
        }
    }

    // Call this from your chat message patch
    public static bool TryHandle(PlayerControl sender, string message, string prefix = "/")
    {
        if (!message.StartsWith(prefix)) return false;

        var parts = message[prefix.Length..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return false;

        if (!_commands.TryGetValue(parts[0], out var entry)) return false;

        if (entry.Meta.HostOnly && !AmongUsClient.Instance.AmHost)
            return true; // consumed, but silently ignored (or send a "host only" message)

        entry.Handler(sender, parts.Skip(1).ToArray());
        return true;
    }
}
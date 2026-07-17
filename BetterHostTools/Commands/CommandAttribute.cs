namespace BetterHostTools.Commands;

[AttributeUsage(AttributeTargets.Method)]
public class CommandAttribute : Attribute
{
    public string Name { get; }
    public string[] Aliases { get; }
    public string Description { get; }
    public bool HostOnly { get; }

    public CommandAttribute(string name, string description = "", bool hostOnly = true, params string[] aliases)
    {
        Name = name;
        Description = description;
        HostOnly = hostOnly;
        Aliases = aliases;
    }
}
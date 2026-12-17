namespace BlossomTales2Randomizer.Models;

// Name of the group in settings.json for a settings class, when it must differ from the
// class name. The panel title in the UI still comes from the class name.
[AttributeUsage(AttributeTargets.Class)]
public sealed class JsonGroupAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

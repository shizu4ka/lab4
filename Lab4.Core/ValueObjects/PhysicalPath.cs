namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

public readonly record struct PhysicalPath
{
    public string Value { get; }

    public PhysicalPath(string value)
    {
        Value = Path.GetFullPath(value);
    }
}
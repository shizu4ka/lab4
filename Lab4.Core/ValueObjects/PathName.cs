namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

public readonly record struct PathName
{
    public string Value { get; }

    public PathName(string name)
    {
        Value = name;
    }

    public static bool TryCreate(string name, out PathName result)
    {
        if (!IsValid(name))
        {
            result = default;
            return false;
        }

        result = new PathName(name);
        return true;
    }

    private static bool IsValid(string name)
    {
        return !string.IsNullOrEmpty(name) && !name.Contains('\0', StringComparison.Ordinal) && !name.Contains('\\', StringComparison.Ordinal) && !name.Contains(':', StringComparison.Ordinal);
    }
}
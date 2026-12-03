namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

public readonly record struct FileName
{
    public string Value { get; }

    public FileName(string name)
    {
        Value = name;
    }

    public static bool TryCreate(string name, out FileName result)
    {
        if (!IsValid(name))
        {
            result = default;
            return false;
        }

        result = new FileName(name);
        return true;
    }

    private static bool IsValid(string name)
    {
        return !string.IsNullOrEmpty(name) && name != "." && name != ".." && !name.Contains('/', StringComparison.Ordinal) && !name.Contains('\\', StringComparison.Ordinal) && !name.Contains('\0', StringComparison.Ordinal) && !name.Contains(':', StringComparison.Ordinal);
    }
}
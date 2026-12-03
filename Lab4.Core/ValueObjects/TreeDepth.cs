namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

public readonly record struct TreeDepth
{
    public int Value { get; }

    public TreeDepth(int value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);

        Value = value;
    }

    public static bool TryCreate(int value, out TreeDepth result)
    {
        if (!IsValid(value))
        {
            result = default;
            return false;
        }

        result = new TreeDepth(value);
        return true;
    }

    private static bool IsValid(int value)
    {
        return value >= 1;
    }
}
namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandName
{
    private readonly string[] _parts;

    public CommandName(params string[] parts)
    {
        if (parts.Length == 0)
        {
            throw new ArgumentException("Command name cannot be empty", nameof(parts));
        }

        _parts = parts.ToArray();
    }

    public int Length => _parts.Length;

    public bool Matches(IEnumerable<string> tokens)
    {
        return tokens.Take(Length).SequenceEqual(_parts);
    }

    public bool Matches(CommandName name)
    {
        return _parts.SequenceEqual(name._parts);
    }
}

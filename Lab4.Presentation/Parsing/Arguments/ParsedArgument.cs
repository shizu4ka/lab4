namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;

public sealed record ParsedArgument
{
    public string Name { get; }

    public string Value { get; }

    public ParsedArgument(string name, string value)
    {
        Name = name;
        Value = value;
    }
}
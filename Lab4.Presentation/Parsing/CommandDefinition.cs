using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public record CommandDefinition
{
    public CommandName Name { get; }

    public ArgumentDefinition Arguments { get; }

    public CommandDefinition(CommandName name, ArgumentDefinition arguments)
    {
        Name = name;
        Arguments = arguments;
    }
}

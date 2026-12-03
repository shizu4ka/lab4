using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public record ParsedCommand
{
    public CommandName Name { get; }

    public ParsedArgument[] Arguments { get; }

    public ParsedCommand(CommandName name, ParsedArgument[] arguments)
    {
        Name = name;
        Arguments = arguments;
    }
}

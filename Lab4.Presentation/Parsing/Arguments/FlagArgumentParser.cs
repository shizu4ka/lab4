using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;

public sealed class FlagArgumentParser
{
    public CommandParsingResult<ParsedArgument> Parse(string name, TokenReader reader, ArgumentDefinition definition)
    {
        if (definition.Flags.All(flag => flag.Name != name))
        {
            return new CommandParsingResult<ParsedArgument>.Failure(new ParsingError.UnknownFlag(name));
        }

        string? value = reader.Read();
        if (value is null)
        {
            return new CommandParsingResult<ParsedArgument>.Failure(new ParsingError.MissingFlagValue(name));
        }

        return new CommandParsingResult<ParsedArgument>.Success(new ParsedArgument(name, value));
    }
}

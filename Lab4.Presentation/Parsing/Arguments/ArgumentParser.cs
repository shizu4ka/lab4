using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;

public class ArgumentParser
{
    private readonly FlagArgumentParser _flagParser;
    private readonly PositionalArgumentParser _positionalParser;

    public ArgumentParser(FlagArgumentParser flagParser, PositionalArgumentParser positionalParser)
    {
        _flagParser = flagParser;
        _positionalParser = positionalParser;
    }

    public CommandParsingResult<ParsedArgument[]> Parse(IEnumerable<string> parts, ArgumentDefinition definition)
    {
        var reader = new TokenReader(parts);
        var positionalArguments = new List<string>();
        var flags = new List<ParsedArgument>();
        while (reader.Read() is string part)
        {
            if (!part.StartsWith('-'))
            {
                positionalArguments.Add(part);
                continue;
            }

            CommandParsingResult<ParsedArgument> flagResult = _flagParser.Parse(part, reader, definition);

            if (!flagResult.TryGetValue(out ParsedArgument? flag))
            {
                return new CommandParsingResult<ParsedArgument[]>.Failure(flagResult.ParsingError);
            }

            flags.Add(flag);
        }

        if (!_positionalParser.TryParse(positionalArguments, definition.Positionals, out IReadOnlyCollection<ParsedArgument>? arguments))
        {
            return new CommandParsingResult<ParsedArgument[]>.Failure(new ParsingError.InvalidArgumentCount());
        }

        return new CommandParsingResult<ParsedArgument[]>.Success(arguments.Concat(flags).ToArray());
    }
}

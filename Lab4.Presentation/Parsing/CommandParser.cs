using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public class CommandParser
{
    private readonly Splitter _splitter;
    private readonly ArgumentParser _argumentParser;
    private readonly IReadOnlyCollection<CommandDefinition> _definitions;

    public CommandParser(Splitter splitter, ArgumentParser argumentParser, IEnumerable<CommandDefinition> definitions)
    {
        _splitter = splitter;
        _argumentParser = argumentParser;
        _definitions = definitions.ToArray();
    }

    public CommandParsingResult<ParsedCommand> Parse(string input)
    {
        if (!_splitter.TrySplit(input, out IReadOnlyList<string>? parts))
        {
            return new CommandParsingResult<ParsedCommand>.Failure(new ParsingError.UnclosedQuote());
        }

        if (parts.Count == 0)
        {
            return new CommandParsingResult<ParsedCommand>.Failure(new ParsingError.EmptyInput());
        }

        CommandDefinition? definition = _definitions.FirstOrDefault(candidate => candidate.Name.Matches(parts));
        if (definition is null)
        {
            return new CommandParsingResult<ParsedCommand>.Failure(new ParsingError.UnknownCommand());
        }

        CommandParsingResult<ParsedArgument[]> argumentsResult = _argumentParser.Parse(parts.Skip(definition.Name.Length), definition.Arguments);

        if (!argumentsResult.TryGetValue(out ParsedArgument[]? arguments))
        {
            return new CommandParsingResult<ParsedCommand>.Failure(argumentsResult.ParsingError);
        }

        return new CommandParsingResult<ParsedCommand>.Success(new ParsedCommand(definition.Name, arguments));
    }
}

using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class CommandFactory
{
    private readonly IReadOnlyCollection<ICommandFactory> _factories;

    public CommandFactory(IEnumerable<ICommandFactory> factories)
    {
        _factories = factories.ToArray();
    }

    public CommandParsingResult<ICommand> Create(ParsedCommand command)
    {
        ICommandFactory? factory = _factories.FirstOrDefault(candidate => candidate.Definition.Name.Matches(command.Name));
        if (factory is null)
        {
            return new CommandParsingResult<ICommand>.Failure(new ParsingError.UnknownCommand());
        }

        return factory.Create(command.Arguments);
    }
}

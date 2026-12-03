using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectionCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class DisconnectCommandFactory : ICommandFactory
{
    public DisconnectCommandFactory()
    {
        Definition = new CommandDefinition(
            new CommandName("disconnect"),
            new ArgumentDefinition(Array.Empty<IParameterSpecification>()));
    }

    public CommandDefinition Definition { get; }

    public CommandParsingResult<ICommand> Create(ParsedArgument[] arguments)
    {
        return new CommandParsingResult<ICommand>.Success(new DisconnectCommand());
    }
}

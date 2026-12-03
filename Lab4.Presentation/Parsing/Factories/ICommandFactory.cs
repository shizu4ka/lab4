using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public interface ICommandFactory
{
    CommandDefinition Definition { get; }

    CommandParsingResult<ICommand> Create(ParsedArgument[] arguments);
}

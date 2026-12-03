using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class FileMoveCommandFactory : ICommandFactory
{
    private readonly ArgumentBinder _binder;
    private readonly ParameterSpecification<PathName> _sourceSpecification;
    private readonly ParameterSpecification<PathName> _destinationSpecification;

    public FileMoveCommandFactory(ArgumentBinder binder, IValueParser<PathName> pathParser)
    {
        _binder = binder;
        _sourceSpecification = new ParameterSpecification<PathName>("source", pathParser);
        _destinationSpecification = new ParameterSpecification<PathName>("destination", pathParser);
        Definition = new CommandDefinition(new CommandName("file", "move"), new ArgumentDefinition(new IParameterSpecification[] { _sourceSpecification, _destinationSpecification }));
    }

    public CommandDefinition Definition { get; }

    public CommandParsingResult<ICommand> Create(ParsedArgument[] arguments)
    {
        CommandParsingResult<PathName> sourceResult = _binder.Bind(arguments, _sourceSpecification);

        if (!sourceResult.TryGetValue(out PathName source))
        {
            return new CommandParsingResult<ICommand>.Failure(sourceResult.ParsingError);
        }

        CommandParsingResult<PathName> destinationResult = _binder.Bind(arguments, _destinationSpecification);

        if (!destinationResult.TryGetValue(out PathName destination))
        {
            return new CommandParsingResult<ICommand>.Failure(destinationResult.ParsingError);
        }

        return new CommandParsingResult<ICommand>.Success(new FileMoveCommand(source, destination));
    }
}

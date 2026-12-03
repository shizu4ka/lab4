using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class FileCopyCommandFactory : ICommandFactory
{
    private readonly ArgumentBinder _binder;
    private readonly ParameterSpecification<PathName> _sourceSpecification;
    private readonly ParameterSpecification<PathName> _destinationSpecification;
    private readonly ParameterSpecification<FileName?> _nameSpecification;

    public FileCopyCommandFactory(ArgumentBinder binder, IValueParser<PathName> pathParser, IValueParser<FileName?> nameParser)
    {
        _binder = binder;
        _sourceSpecification = new ParameterSpecification<PathName>("source", pathParser);
        _destinationSpecification = new ParameterSpecification<PathName>("destination", pathParser);
        _nameSpecification = new ParameterSpecification<FileName?>("-n", nameParser, isFlag: true, defaultValue: null);
        Definition = new CommandDefinition(new CommandName("file", "copy"), new ArgumentDefinition(new IParameterSpecification[] { _sourceSpecification, _destinationSpecification, _nameSpecification }));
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

        CommandParsingResult<FileName?> nameResult = _binder.Bind(arguments, _nameSpecification);
        if (!nameResult.TryGetValue(out FileName? name))
        {
            return new CommandParsingResult<ICommand>.Failure(nameResult.ParsingError);
        }

        return new CommandParsingResult<ICommand>.Success(new FileCopyCommand(source, destination, name));
    }
}

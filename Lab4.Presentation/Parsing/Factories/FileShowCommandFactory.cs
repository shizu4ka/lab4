using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class FileShowCommandFactory : ICommandFactory
{
    private readonly ArgumentBinder _binder;
    private readonly IOutputWriter _writer;
    private readonly ParameterSpecification<PathName> _pathSpecification;
    private readonly ParameterSpecification<string> _modeSpecification;

    public FileShowCommandFactory(ArgumentBinder binder, IValueParser<PathName> pathParser, IValueParser<string> stringParser, IOutputWriter writer)
    {
        _binder = binder;
        _writer = writer;
        _pathSpecification = new ParameterSpecification<PathName>("path", pathParser);
        _modeSpecification = new ParameterSpecification<string>("-m", stringParser, isFlag: true);
        Definition = new CommandDefinition(new CommandName("file", "show"), new ArgumentDefinition(new IParameterSpecification[] { _pathSpecification, _modeSpecification }));
    }

    public CommandDefinition Definition { get; }

    public CommandParsingResult<ICommand> Create(ParsedArgument[] arguments)
    {
        CommandParsingResult<PathName> pathResult = _binder.Bind(arguments, _pathSpecification);

        if (!pathResult.TryGetValue(out PathName path))
        {
            return new CommandParsingResult<ICommand>.Failure(pathResult.ParsingError);
        }

        CommandParsingResult<string> modeResult = _binder.Bind(arguments, _modeSpecification);

        if (!modeResult.TryGetValue(out string? mode))
        {
            return new CommandParsingResult<ICommand>.Failure(modeResult.ParsingError);
        }

        if (mode != "console")
        {
            return new CommandParsingResult<ICommand>.Failure(new ParsingError.InvalidValue(_modeSpecification.Name));
        }

        return new CommandParsingResult<ICommand>.Success(new FileShowCommand(path, _writer));
    }
}

using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class FileRenameCommandFactory : ICommandFactory
{
    private readonly ArgumentBinder _binder;
    private readonly ParameterSpecification<PathName> _pathSpecification;
    private readonly ParameterSpecification<FileName> _nameSpecification;

    public FileRenameCommandFactory(ArgumentBinder binder, IValueParser<PathName> pathParser, IValueParser<FileName> nameParser)
    {
        _binder = binder;
        _pathSpecification = new ParameterSpecification<PathName>("path", pathParser);
        _nameSpecification = new ParameterSpecification<FileName>("name", nameParser);
        Definition = new CommandDefinition(new CommandName("file", "rename"), new ArgumentDefinition(new IParameterSpecification[] { _pathSpecification, _nameSpecification }));
    }

    public CommandDefinition Definition { get; }

    public CommandParsingResult<ICommand> Create(ParsedArgument[] arguments)
    {
        CommandParsingResult<PathName> pathResult = _binder.Bind(arguments, _pathSpecification);

        if (!pathResult.TryGetValue(out PathName path))
        {
            return new CommandParsingResult<ICommand>.Failure(pathResult.ParsingError);
        }

        CommandParsingResult<FileName> nameResult = _binder.Bind(arguments, _nameSpecification);

        if (!nameResult.TryGetValue(out FileName name))
        {
            return new CommandParsingResult<ICommand>.Failure(nameResult.ParsingError);
        }

        return new CommandParsingResult<ICommand>.Success(new FileRenameCommand(path, name));
    }
}

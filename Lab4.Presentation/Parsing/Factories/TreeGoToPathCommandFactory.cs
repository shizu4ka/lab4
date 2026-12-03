using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeComands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class TreeGoToPathCommandFactory : ICommandFactory
{
    private readonly ArgumentBinder _binder;
    private readonly ParameterSpecification<PathName> _pathSpecification;

    public TreeGoToPathCommandFactory(ArgumentBinder binder, IValueParser<PathName> pathParser)
    {
        _binder = binder;
        _pathSpecification = new ParameterSpecification<PathName>("path", pathParser);
        Definition = new CommandDefinition(new CommandName("tree", "goto"), new ArgumentDefinition(new IParameterSpecification[] { _pathSpecification }));
    }

    public CommandDefinition Definition { get; }

    public CommandParsingResult<ICommand> Create(ParsedArgument[] arguments)
    {
        CommandParsingResult<PathName> pathResult = _binder.Bind(arguments, _pathSpecification);

        if (!pathResult.TryGetValue(out PathName path))
        {
            return new CommandParsingResult<ICommand>.Failure(pathResult.ParsingError);
        }

        return new CommandParsingResult<ICommand>.Success(new TreeGoToPathCommand(path));
    }
}

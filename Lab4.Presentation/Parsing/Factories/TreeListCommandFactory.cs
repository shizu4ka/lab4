using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeComands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class TreeListCommandFactory : ICommandFactory
{
    private readonly ArgumentBinder _binder;
    private readonly TreeOutput _treeOutput;
    private readonly ParameterSpecification<TreeDepth> _depthSpecification;

    public TreeListCommandFactory(ArgumentBinder binder, IValueParser<TreeDepth> depthParser, TreeOutput treeOutput)
    {
        _binder = binder;
        _treeOutput = treeOutput;
        _depthSpecification = new ParameterSpecification<TreeDepth>("-d", depthParser, isFlag: true, defaultValue: new TreeDepth(1));
        Definition = new CommandDefinition(new CommandName("tree", "list"), new ArgumentDefinition(new IParameterSpecification[] { _depthSpecification }));
    }

    public CommandDefinition Definition { get; }

    public CommandParsingResult<ICommand> Create(ParsedArgument[] arguments)
    {
        CommandParsingResult<TreeDepth> depthResult = _binder.Bind(arguments, _depthSpecification);

        if (!depthResult.TryGetValue(out TreeDepth depth))
        {
            return new CommandParsingResult<ICommand>.Failure(depthResult.ParsingError);
        }

        return new CommandParsingResult<ICommand>.Success(new TreeListCommand(depth, _treeOutput));
    }
}

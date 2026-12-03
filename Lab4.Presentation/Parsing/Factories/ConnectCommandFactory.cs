using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectionCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;

public sealed class ConnectCommandFactory : ICommandFactory
{
    private readonly ArgumentBinder _binder;
    private readonly IFileSystemFactory _factory;
    private readonly ParameterSpecification<string> _addressSpecification;
    private readonly ParameterSpecification<string> _modeSpecification;

    public ConnectCommandFactory(ArgumentBinder binder, IValueParser<string> stringParser, IFileSystemFactory factory)
    {
        _binder = binder;
        _factory = factory;
        _addressSpecification = new ParameterSpecification<string>("address", stringParser);
        _modeSpecification = new ParameterSpecification<string>("-m", stringParser, isFlag: true, defaultValue: "local");
        Definition = new CommandDefinition(new CommandName("connect"), new ArgumentDefinition(new IParameterSpecification[] { _addressSpecification, _modeSpecification }));
    }

    public CommandDefinition Definition { get; }

    public CommandParsingResult<ICommand> Create(ParsedArgument[] arguments)
    {
        CommandParsingResult<string> addressResult = _binder.Bind(arguments, _addressSpecification);
        if (!addressResult.TryGetValue(out string? address))
        {
            return new CommandParsingResult<ICommand>.Failure(addressResult.ParsingError);
        }

        CommandParsingResult<string> modeResult = _binder.Bind(arguments, _modeSpecification);
        if (!modeResult.TryGetValue(out string? mode))
        {
            return new CommandParsingResult<ICommand>.Failure(modeResult.ParsingError);
        }

        if (mode != "local")
        {
            return new CommandParsingResult<ICommand>.Failure(new ParsingError.InvalidValue(_modeSpecification.Name));
        }

        return new CommandParsingResult<ICommand>.Success(new ConnectCommand(address, _factory));
    }
}

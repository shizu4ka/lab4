namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;

public abstract record ParsingError
{
    private ParsingError(string message)
    {
        Message = message;
    }

    public string Message { get; }

    public sealed record EmptyInput : ParsingError
    {
        public EmptyInput() : base("Command cannot be empty.") { }
    }

    public sealed record UnclosedQuote : ParsingError
    {
        public UnclosedQuote() : base("Unclosed quotation mark.") { }
    }

    public sealed record UnknownCommand : ParsingError
    {
        public UnknownCommand() : base("Unknown command.") { }
    }

    public sealed record InvalidArgumentCount : ParsingError
    {
        public InvalidArgumentCount() : base("Invalid number of positional arguments.") { }
    }

    public sealed record MissingArgument : ParsingError
    {
        public string Name { get; }

        public MissingArgument(string name) : base($"Missing argument: {name}.")
        {
            Name = name;
        }
    }

    public sealed record UnknownFlag : ParsingError
    {
        public string Name { get; }

        public UnknownFlag(string name) : base($"Unknown flag: {name}.")
        {
            Name = name;
        }
    }

    public sealed record MissingFlagValue : ParsingError
    {
        public string Name { get; }

        public MissingFlagValue(string name) : base($"Missing value for flag: {name}.")
        {
            Name = name;
        }
    }

    public sealed record InvalidValue : ParsingError
    {
        public string Name { get; }

        public InvalidValue(string name) : base($"Invalid value for parameter: {name}.")
        {
            Name = name;
        }
    }
}

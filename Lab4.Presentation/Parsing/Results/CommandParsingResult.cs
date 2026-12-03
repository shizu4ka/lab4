using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;

public abstract record CommandParsingResult<T>
{
    public ParsingError? ParsingError { get; }

    private CommandParsingResult(ParsingError? parsingError)
    {
        ParsingError = parsingError;
    }

    [MemberNotNullWhen(false, nameof(ParsingError))]
    public abstract bool TryGetValue([MaybeNullWhen(false)] out T value);

    public record Success : CommandParsingResult<T>
    {
        private readonly T _value;

        public Success(T value) : base(parsingError: null)
        {
            _value = value;
        }

        public override bool TryGetValue([MaybeNullWhen(false)] out T value)
        {
            value = _value;
            return true;
        }
    }

    public record Failure : CommandParsingResult<T>
    {
        public Failure(ParsingError parsingError) : base(parsingError)
        {
            ArgumentNullException.ThrowIfNull(parsingError);
        }

        public override bool TryGetValue([MaybeNullWhen(false)] out T value)
        {
            value = default;
            return ParsingError is null;
        }
    }
}

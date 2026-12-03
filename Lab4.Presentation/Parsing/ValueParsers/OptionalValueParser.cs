namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

public class OptionalValueParser<T> : IValueParser<T?> where T : struct
{
    private readonly IValueParser<T> _parser;

    public OptionalValueParser(IValueParser<T> parser)
    {
        _parser = parser;
    }

    public bool TryParse(string value, out T? result)
    {
        if (!_parser.TryParse(value, out T parsed))
        {
            result = null;
            return false;
        }

        result = parsed;
        return true;
    }
}

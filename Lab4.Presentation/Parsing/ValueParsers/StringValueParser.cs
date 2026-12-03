namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

public class StringValueParser : IValueParser<string>
{
    public bool TryParse(string value, out string result)
    {
        result = value;
        return true;
    }
}
